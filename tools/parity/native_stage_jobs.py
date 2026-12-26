"""Verify the paired staging list readers, DMA descriptors and decompressor boundaries."""
import argparse
from dataclasses import dataclass
from hashlib import sha1
import json
from struct import pack

import annotated_routines as asm
import native_object_programs as objects
from native_object_programs import intervals, snes, word
import native_resource_streams as streams
from native_probe import Probe


DEST = asm.ROOT/"docs/parity/native-stage-jobs"


@dataclass(frozen=True)
class Profile:
    root: int
    direct: int
    deferred: int
    suspend: int
    review: str
    task_review: str


PROFILES = {
    "X1": Profile(0x86F56F, 0x80B301, 0x80B3A3, 0x808100, "x1-shared-80b301", "x1-shared-80b301"),
    "X2": Profile(0x06F831, 0x00AFB6, 0x00B058, 0x00815F, "x2-service-00afde", "x2-service-00b058"),
    "X3": Profile(0x06F3C3, 0x00B47A, 0x00B51C, 0x008162, "x3-shared-00a52b", "x3-event-11"),
}


def directory(image, root, stop):
    """Indexed by an even byte displacement in Y8. Near pointers use the current DB."""
    if root >> 16 != stop >> 16 or not (root & 32768 and root < stop):
        raise ValueError("Unexpected directory bank")
    cursor = root
    boundary = stop
    slots = []
    while cursor < boundary:
        addr = (root & 0xFF0000) | word(image, cursor)
        if not cursor+2 <= addr < stop or len(slots) == 128:
            raise ValueError("Invalid staging list pointer")
        boundary = min(boundary, addr)
        slots.append(addr)
        cursor += 2
    if cursor != boundary:
        raise ValueError("Misaligned stage pointer table")
    return slots


def parse(image, start, end):
    """The bounded images have either an empty list or one resource followed by one or more transfers."""
    if not 0 < end-start <= 255 or start >> 16 != end >> 16:
        raise ValueError("Bad directory interval")
    data = asm.read(image, start, end-start)
    asm.read(image, end-1, 2)  # Terminator is read with M16, high byte discarded.
    if data == b"\xFF":
        return None, []
    if len(data) < 6 or (len(data)-2) % 4 or data[-1] != 0xFF or data[0] == 0xFF:
        raise ValueError("Unrecognized resource list")
    chunks = []
    consumed = 0
    for i in range(1, len(data)-1, 4):
        size = word(image, start+i)
        dest = word(image, start+i+2)
        if not size or size % 2 or size+consumed > 0x10000:
            raise ValueError("Invalid DMA length")
        if bool(dest & 32768) != (i+5 == len(data)):
            raise ValueError("Invalid final descriptor marker")
        chunks.append(dict(address=asm.label(start+i), bytes=size, destinationWord=f"{dest & 32767:04X}",
                           deferredSource=asm.label(0x7F0000+consumed), last=bool(dest & 32768)))
        consumed += size
    return data[0], chunks


def editor_counts(game, image, source, requested):
    """Count the original LoadGFXs method's input and output extent, without materializing pixels."""
    start = cur = asm.offset(source)
    if not 0 < requested <= 0x8000:
        raise ValueError("Invalid level request")

    def fetch():
        nonlocal cur
        if cur >= len(image):
            raise ValueError("Level read leaves image")
        cur += 1
        return image[cur-1]

    written = 0
    if game == "X1":
        for _ in range(requested >> 3):
            count = fetch().bit_count()
            for _ in range(1+count):
                fetch()
            written += 8
    else:
        control = fetch()
        bit = 7
        while written < requested:
            field = fetch()
            if (control >> bit) & 1:
                n = field >> 2
                distance = (field & 3) << 8 | fetch()
                if n and distance > written:
                    raise ValueError("Reader relies on memory preceding the level")
                written += n
            else:
                written += 1
            if bit == 0:
                control = fetch()
                bit = 7
            else:
                bit -= 1
    return cur-start, written


def stage_use(game, image, slots, lists):
    result = []
    for stage in range(15 if game == "X3" else 13):
        index = stage+2
        pc = slots[index]
        data = lists[asm.label(pc)]
        row, = data["transfers"]
        source = snes(data["compressed"])
        native = streams.scan(game, image, source, data["outputBytes"])
        count = native["inputBytes"]
        consumed, written = editor_counts(game, image, source, row["bytes"])
        dest = (2*int(row["destinationWord"], 16)-0x2000) & 0xFFFF
        if dest+written > 65536:
            raise ValueError("Editor writes beyond the buffer")
        result.append(dict(stage=f"{stage:02X}", selector=f"{index*2:02X}", list=asm.label(pc),
                           resource=data["resource"], compressed=data["compressed"],
                           fileOffset=f"{asm.offset(source):06X}", outputBytes=data["outputBytes"],
                           request=row["bytes"], editorDestination=f"{dest:04X}", workerInput=count,
                           workerEnd=asm.label(streams.advance(source, count)),
                           editorInput=consumed, editorEnd=asm.label(streams.advance(source, consumed)),
                           editorWrites=written, extraInput=consumed-count, extraOutput=written-row["bytes"],
                           lookahead=int(game != "X1" and native["finalSlot"] == 8)))
    return result


def catalogue(game, image):
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Wrong staging list revision")
    p = PROFILES[game]
    stop = streams.WORKERS[game].directory
    slots = directory(image, p.root, stop)
    ordered = sorted(set(slots))
    lists = {}
    for start, end in zip(ordered, ordered[1:]+[stop]):
        index, rows = parse(image, start, end)
        offsets = [f"{i*2:02X}" for i, target in enumerate(slots) if target == start]
        item = dict(fileOffset=f"{asm.offset(start):06X}", selectors=offsets, terminator=asm.label(end-1),
                    transfers=rows)
        if index is not None:
            entry, source, size = streams.descriptor(game, image, index)
            for r in rows:
                r["directSource"] = r["deferredSource"] if game == "X1" else "7F:0000"
            total = sum(row["bytes"] for row in rows)
            extent = max((snes(r["directSource"]) & 65535)+r["bytes"] for r in rows)
            item.update(resource=f"{index:02X}", directoryEntry=asm.label(entry), compressed=asm.label(source),
                        outputBytes=size, transferBytes=total, directExtent=extent,
                        directDelta=extent-size, deferredDelta=total-size)
        lists[asm.label(start)] = item
    return dict(game=game, romSha1=asm.REVISIONS[game], root=asm.label(p.root),
                slots=[asm.label(addr) for addr in slots], lists=lists, stages=stage_use(game, image, slots, lists),
                controlBytes=stop-p.root, spans=intervals(image, [(p.root, stop-p.root)]))


def probe(image, report, selector, *, deferred, busy=1, cursor=0):
    game = report["game"]
    p, queue, worker = PROFILES[game], objects.PROFILES[game], streams.WORKERS[game]
    if (not 0 <= selector//2 < len(report["slots"]) or selector % 2
            or not 1 <= busy <= 10 or cursor not in range(0, 256, 8)):
        raise ValueError("Invalid staging fixture")
    addr = report["slots"][selector//2]
    listing = report["lists"][addr]
    pointer = worker.cursor-6 if deferred else 0x10
    start = p.deferred if deferred else p.direct
    requested = worker.cursor-4
    cpu = Probe(image, db=p.root >> 16, y=0xEE if deferred else selector, s=0x2FF)
    cpu.put(queue.cursor, cursor)
    cpu.put(worker.cursor, 0xCAFE, 2)
    cpu.put(worker.cursor-7, selector if deferred else 0xAA)
    calls = []

    def launch(c):
        if c.word(worker.cursor) or c.byte(0x98) != int(listing["resource"], 16) or calls:
            raise ValueError("Unexpected resource or initial staging address")
        c.put(requested, 1, 2)
        calls.append("start")

    def suspend(c):
        if not calls or c.byte(queue.cursor) != cursor:
            raise ValueError("Unexpected publication before worker completion")
        calls.append("wait")
        if len(calls) == busy+1:
            c.put(0x7F8000+2*c.byte(0x98), 0, 2)
            c.put(worker.cursor, listing["outputBytes"], 2)
            c.put(requested, 0, 2)

    cpu.run(start, stop={worker.retire} if deferred else (),
            hooks={queue.launch: launch, p.suspend: suspend}, limit=3000)
    rows = listing["transfers"]
    length = snes(listing["terminator"])-snes(addr)+1
    expected = (cursor+8*len(rows)) & 255
    if (cpu.m, cpu.ix, cpu.db, cpu.d, cpu.s, cpu.x, cpu.y, cpu.byte(queue.cursor)) != (
            8, 8, p.root >> 16, 0, 0x2FF, expected, length, expected):
        raise ValueError(f"{game} {addr} bad final register or queue")
    if deferred and cpu.pc != worker.retire:
        raise ValueError("Wrong task boundary")
    if cpu.word(pointer) != snes(addr) & 65535:
        raise ValueError("Wrong list address")
    if calls != (["start"]+["wait"]*busy if rows else []):
        raise ValueError("Wrong poll count")
    if cpu.word(worker.cursor) != (listing.get("outputBytes", 0) if deferred else 0):
        raise ValueError("Wrong final staging base")
    result = []
    for i, row in enumerate(rows):
        pos = (cursor+i*8) & 255
        raw = bytes(cpu.byte(0x500+pos+j) for j in range(8))
        source = row["deferredSource" if deferred else "directSource"]
        if raw != pack("<BHHHB", 128, int(row["destinationWord"], 16), row["bytes"], snes(source) & 65535, 127):
            raise ValueError(f"Bad staging descriptor {game} {selector:02X}")
        result.append(raw)
    if sum(0x500 <= addr & 65535 < 0x600 for addr, _ in cpu.writes) != 8*len(rows):
        raise ValueError("Unexpected queue writes")
    return cpu, result


def replay(image, report):
    visits = published = 0
    for selector in range(0, len(report["slots"])*2, 2):
        for task in (False, True):
            for wait, cursor in ((1, 0), (3, 248)):
                _, rows = probe(image, report, selector, deferred=task, busy=wait, cursor=cursor)
                visits += 1
                published += len(rows)
    return visits, published


def locate(report, image, position):
    delta = position-asm.offset(snes(report["root"]))
    if 0 <= delta < 2*len(report["slots"]):
        return dict(role="list pointer", selector=f"{delta & ~1:02X}", byte=delta % 2,
                    target=report["slots"][delta//2])
    for name, item in report["lists"].items():
        start = int(item["fileOffset"], 16)
        end = asm.offset(snes(item["terminator"]))
        if not start <= position <= end:
            continue
        result = dict(address=name, selectors=item["selectors"])
        if position == end:
            return dict(**result, role="terminator")
        if position == start:
            return dict(**result, role="resource", resource=item["resource"])
        index, byte = divmod(position-start-1, 4)
        return dict(**result, role="size" if byte < 2 else "packed destination", byte=byte % 2,
                    transfer=item["transfers"][index])
    raise ValueError("Outside the staging lists")


def render_game(d):
    g = d["game"]
    p = PROFILES[g]
    worker = streams.WORKERS[g]
    lines = [
        f"# {g} staging lists and background requests", "",
        f"Image `{d['romSha1']}`. The word table begins at `{d['root']}`, "
        f"file `{asm.offset(p.root):06X}`. [Machine-readable paths]({g.lower()}.json). "
        "Bus labels, file offsets, IDs and selectors are hexadecimal. Sizes are decimal.", "",
        "| Reader | Bus | File | Input |",
        "| --- | --- | --- | --- |",
        f"| [Direct](../native-code/{g.lower()}/{p.review}.md) | `{asm.label(p.direct)}` | "
        f"`{asm.offset(p.direct):06X}` | Y low |",
        f"| [Task](../native-code/{g.lower()}/{p.task_review}.md) | `{asm.label(p.deferred)}` | "
        f"`{asm.offset(p.deferred):06X}` | `{worker.cursor-7:04X}` at dispatch |", "",
        f"The near list pointer is stored in word 0010h for a direct request or "
        f"`{worker.cursor-6:04X}` for a task. Both yield at `{asm.label(p.suspend)}` while word "
        f"`{worker.cursor-4:04X}` is nonzero. The worker publishes the resource start in "
        f"`7F:8000` plus twice the resource ID and advances word `{worker.cursor:04X}`. "
        "The direct path replaces that end with the published start. The task retains the end.", "",
        "## Source addresses for multi-transfer resources", "",
        "| Selector | Resource | Destination word | Size | Direct | Task |",
        "| --- | --- | --- | ---: | --- | --- |",
    ]
    for item in d["lists"].values():
        if len(item["transfers"]) < 2:
            continue
        for r in item["transfers"]:
            lines.append(f"| `{', '.join(item['selectors'])}` | `{item['resource']}` | "
                         f"`{r['destinationWord']}` | {r['bytes']:,} | `{r['directSource']}` | `{r['deferredSource']}` |")
    lines += ["", "## Every physical list", "",
              "The direct and task columns show the highest source offset reached plus one. "
              "A positive difference from worker output leaves part of the transfer dependent on "
              "previous WRAM contents. A negative difference leaves produced bytes unused here.", "",
              "| List | File | Selectors | Resource | Output | Direct | Task | Direct delta | Task delta |",
              "| --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |"]
    for label, item in d["lists"].items():
        prefix = f"| `{label}` | `{item['fileOffset']}` | `{', '.join(item['selectors'])}` |"
        if item["transfers"]:
            lines.append(prefix+f" `{item['resource']}` | {item['outputBytes']:,} | {item['directExtent']:,} | "
                         f"{item['transferBytes']:,} | {item['directDelta']:+,} | {item['deferredDelta']:+,} |")
        else:
            lines.append(prefix+" Empty | 0 | 0 | 0 | 0 | 0 |")
    lines += ["", "## LoadGFXs comparison", "",
              "The input ends are exclusive. When the final slot in a control group is consumed, "
              "the X2 and X3 editor reader can fetch one more control byte without using it. "
              "A transfer that exceeds worker output can cause a much longer read. The "
              "[resource worker](../native-resource-streams/README.md) defines the verified stream extent.", "",
              "| Stage | Selector | Resource | Worker end | Editor end | Extra input | Output | Requested | Written |",
              "| --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: |"]
    for s in d["stages"]:
        lines.append(f"| `{s['stage']}` | `{s['selector']}` | `{s['resource']}` | `{s['workerEnd']}` | "
                     f"`{s['editorEnd']}` | {s['extraInput']} | {s['outputBytes']:,} | "
                     f"{s['request']:,} | {s['editorWrites']:,} |")
    lines += ["", "Inspect the state of 7F WRAM immediately before and after each worker. Follow the "
              "actual DMA reads for any requested tail, then check for later screen or level writes "
              "before drawing conclusions about what appears in a frame.", ""]
    return "\n".join(lines)


def documents(reports):
    files = {}
    lines = [
        "# Background staging and queue boundaries", "",
        "The three USA games have near-pointer directories before the "
        "[resource tables](../native-resource-streams/README.md). These initial transfers are separate "
        "from the [later dynamic tile jobs](../native-tile-programs/README.md). The inventory counts "
        "each selector, including aliases, then deduplicates physical lists for size comparisons.", "",
        "| Game | Selectors | Lists | Empty lists | Direct beyond output | Task beyond output | "
        "Shorter on both paths | Directory and list bytes |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for g, d in reports.items():
        k = g.lower()
        files[k+".json"] = json.dumps(d, indent=2)+"\n"
        files[k+".md"] = render_game(d)
        rows = d["lists"].values()
        lines.append(f"| [{g}]({k}.md) | {len(d['slots'])} | {len(rows)} | "
                     f"{sum(not v['transfers'] for v in rows)} | {sum(v.get('directDelta', 0)>0 for v in rows)} | "
                     f"{sum(v.get('deferredDelta', 0)>0 for v in rows)} | "
                     f"{sum(v.get('deferredDelta', 0)<0 for v in rows)} | {d['controlBytes']:,} |")
    lines += [
        "", "## Reading the same list two ways", "",
        "The direct service starts with D zero, M8, X8, decimal clear and DBR 86h in X1 or 06h in "
        "X2 and X3. Y supplies an even byte displacement. The deferred service uses a low WRAM "
        "selector and explicitly sets X8. A word pointer in DBR addresses the list. Its first "
        "byte is the resource ID or FFh for an empty list. Each pair contains the byte count and "
        "the packed VRAM word. Bit 15 ends the current resource, followed here by the FFh list "
        "terminator. M16 reads that terminator with its neighbor and masks off the high byte.", "",
        "X keeps an unpublished byte cursor in the 0500h queue. Each entry is eight bytes long. "
        "The service waits for worker completion before filling mode 80h, the VRAM word, count and "
        "long source. The word at direct offset 02h holds the displacement. At the terminator the "
        "reader publishes X with M8 and X8. The byte addition can wrap. The tests supply space for "
        "every transfer. A live caller must provide its own admission and draining conditions.", "",
        "| Game | Direct continuation | Deferred continuation |",
        "| --- | --- | --- |",
        "| X1 | 80:B37D to 80:B340, retain displacement | 80:B421 to 80:B3E4, retain |",
        "| X2 | 00:B032 to 00:AFF3, clear displacement | 00:B0D6 to 00:B099, retain |",
        "| X3 | 00:B4F6 to 00:B4B7, clear displacement | 00:B59A to 00:B55D, retain |", "",
        "For X2 selectors 3Ch and 76h the direct routine reads the same 2,048 bytes twice. "
        "The deferred routine would start the second request at 7F:0800, beyond the verified worker "
        "output. X3 selector 76h also reuses the direct source, though even the first transfer "
        "asks for more than the worker produced. Executability of a selector does not establish "
        "which caller or task uses it.", "",
        "## Two cases for the editor", "",
        "`MegaEDXCore/MegaEDX/MMXCore.cs` uses 4 plus twice the stage byte as the selector. "
        "`LoadGFXs` gives `CompressionCore.GFXRLE` the requested transfer length. The native worker "
        "uses the resource output length. A managed copy run finishes the full final token even when "
        "the requested length has already been reached partway through that token.", "",
        "- X2 stage 03 requests 25,600 bytes after a 25,376-byte output. The editor consumes 49 more "
        "source bytes and writes 25,613 bytes, 13 beyond the requested length.",
        "- X3 stage 00 requests 32,256 bytes after a 32,160-byte output. The editor consumes 31 more "
        "source bytes and writes 32,317 bytes, 61 beyond the requested length.", "",
        "Stage 04 in X2 and X3 adds just one control-byte prefetch and no extra output. All 41 shared "
        "output prefixes match. Preserve the distinction between decompression length and transfer "
        "length when testing the engine. The extra reads receive no new ROM coverage in this study. "
        "The two unknown WRAM tails require a trace of the preceding owner. Later writes may also "
        "replace them before display.", "",
        "## Reproduction", "",
        "Run `python -B tools/parity/native_stage_jobs.py` to verify, or add `--write` to regenerate. "
        "`--execute-all` runs the direct and task entries for every even selector, once with an empty "
        "queue and once at F8h, waiting one or three times. Hooks implement the request and suspension "
        "boundary. `--compare-managed` also runs each stage worker on the original image and builds "
        "the existing LoadGFXs method, source readers and decompressor in an isolated .NET 9 fixture. "
        "Two different buffer fills identify the output extent. The comparison checks input position, "
        "size, origin, number of writes and a SHA-256 digest of the common output. No tiles are exported.", "",
    ]
    files["README.md"] = "\n".join(lines)
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--execute-all", action="store_true")
    parser.add_argument("--compare-managed", action="store_true")
    args = parser.parse_args()
    images = {g: asm.load_game(g) for g in PROFILES}
    reports = {g: catalogue(g, im) for g, im in images.items()}
    if args.execute_all or args.compare_managed:
        for game, d in reports.items():
            print(game, replay(images[game], d))
    if args.compare_managed:
        from native_stage_comparison import compare
        compare(images, reports)
    asm.verify(documents(reports), DEST, args.write)
    print("Verified stage requests in all three revisions.")


if __name__ == "__main__":
    main()
