"""Index source bounds of the byte-offset DMA lists and inline VRAM packet streams."""
import argparse
from dataclasses import dataclass
from hashlib import sha1
import json
from struct import pack

import annotated_routines as asm
from native_object_programs import intervals, snes, word
from native_probe import Probe

DEST = asm.ROOT/"docs/parity/native-screen-transfers"


@dataclass(frozen=True)
class Profile:
    packet_directory: int
    packet_worker: int
    directory: int
    worker: int
    end: int
    cursor: int
    packet_review: str
    review: str


PROFILES = {
    "X1": Profile(0x86910B, 0x8089E1, 0x8698C5, 0x808A7B, 0x869AB4, 0xA3,
                  "x1-shared-8089e1", "x1-shared-808aea"),
    "X2": Profile(0x068C6F, 0x008669, 0x069664, 0x008707, 0x06987B, 0xA4,
                  "x2-service-7e219d", "x2-shared-008707"),
    "X3": Profile(0x068D9A, 0x008691, 0x0697AD, 0x00872F, 0x069B2A, 0xA4,
                  "x3-shared-03807d", "x3-service-00872f"),
}


def pointers(image, directory, boundary):
    """Stop at the first list. Aliases of boundary have no local stream."""
    first = boundary
    pos = directory
    entries = []
    while pos < first:
        target = (directory & 0xFF0000) | word(image, pos)
        if not pos < target <= boundary or len(entries) >= 128:
            raise ValueError("Invalid directory entry")
        first = min(first, target)
        entries.append(asm.label(target) if target != boundary else None)
        pos += 2
    if first != pos or first == boundary:
        raise ValueError("Inferred directory extent is invalid")
    return entries, pos


def packets(image, start, limit):
    rows = []
    at = start
    size = 0
    while at < limit:
        count = asm.read(image, at, 1)[0]
        if not count:
            return rows, at
        size += 4+count*2
        if at+4+count-start > 255 or size > 255 or at+4+count >= limit:
            raise ValueError("Inline packet leaves its bounded stream or queue")
        rows.append(dict(header=asm.label(at), words=count, destination=f"{word(image, at+2):04X}"))
        at += 4+count
    raise ValueError("Unterminated packet stream")


def direct(image, start, limit):
    rows = []
    at = start
    while at < limit:
        count = asm.read(image, at, 2)
        if count[0] & 1:
            return rows, at
        length = int.from_bytes(count, "little")
        if not length or at+7 >= limit or len(rows) >= 32:
            raise ValueError("Invalid direct list")
        dest = word(image, at+2)
        src = int.from_bytes(asm.read(image, at+4, 3), "little")
        end = (src & 65535)+length
        if end > 65536:
            raise ValueError("Strict crossing requires a separate split review")
        if src >> 16 == 0x7F:
            role = "WRAM"
        elif src == 0x006000:
            role = "Cx4 window"
        else:
            asm.read(image, src, length)
            role = "ROM"
        rows.append(dict(header=asm.label(at), size=length, destination=f"{dest:04X}",
                         source=asm.label(src), role=role, exactEnd=end == 65536))
        at += 7
    raise ValueError("Missing odd terminator")


def programs(image, root, end, parse):
    entries, first = pointers(image, root, end)
    visited = {}
    streams = {}
    for start in sorted(snes(e) for e in set(entries) if e is not None):
        rows, stop = parse(image, start, end)
        records = [(snes(row["header"]), 7 if parse is direct else row["words"]+4) for row in rows]
        for j, length in records + [(stop, 1)]:
            for k in range(j, j+length):
                if visited.setdefault(k, j) != j:
                    raise ValueError("Overlapping nonidentical rows")
        streams[asm.label(start)] = dict(records=rows, terminator=asm.label(stop))
    if set(visited) != set(range(first, end)):
        raise ValueError("Unexplained gap in list data")
    commands = {row["header"]: row for stream in streams.values() for row in stream["records"]}
    return dict(directory=asm.label(root), first=asm.label(first), end=asm.label(end), slots=entries,
                commands=len(commands), streams=streams)


def rectangles(image):
    # Twenty valid selectors, followed by twelve aliases of the following data region.
    root, end = 0x869AB4, 0x869B79
    entries, first = pointers(image, root, end)
    targets = sorted(snes(e) for e in set(entries) if e)
    if targets != list(range(first, end, 7)) or first+7*len(targets) != end:
        raise ValueError("Unexpected rectangle directory")
    records = {}
    for start in targets:
        row = asm.read(image, start, 7)
        width, height = row[:2]
        if not width or not 1 <= height <= 32:
            raise ValueError("Invalid rectangle dimensions")
        addr = int.from_bytes(row[4:], "little")
        count = width*height*2
        asm.read(image, addr, count)
        records[asm.label(start)] = dict(width=width, height=height, source=asm.label(addr),
                                         destination=f"{word(image, start+2):04X}", size=count)
    return dict(directory=asm.label(root), end=asm.label(end), slots=entries, records=records)


def catalogue(game, image):
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Wrong revision")
    p = PROFILES[game]
    inline = programs(image, p.packet_directory, p.directory, packets)
    dma = programs(image, p.directory, p.end, direct)
    rect = rectangles(image) if game == "X1" else None
    commands = {row["header"]: row for s in dma["streams"].values() for row in s["records"]}
    inputs = [(snes(r["source"]), r["size"]) for r in commands.values() if r["role"] == "ROM"]
    if rect:
        inputs.extend((snes(r["source"]), r["size"]) for r in rect["records"].values())
    spans = [dict(r, role="opaque ROM input") for r in intervals(image, inputs)]
    bounds = [(p.packet_directory, p.directory), (p.directory, p.end)]
    if rect:
        bounds.append((p.end, snes(rect["end"])))
    structures = [dict(asm.receipt(image, lo, hi-lo), fileOffset=f"{asm.offset(lo):06X}", role="structure")
                  for lo, hi in bounds]
    inline_data = sum(r["words"]+1 for r in {r["header"]: r for s in inline["streams"].values()
                                             for r in s["records"]}.values())
    return dict(game=game, romSha1=asm.REVISIONS[game], inline=inline, direct=dma, rectangles=rect,
                controlBytes=sum(r["length"] for r in structures)-inline_data, inlineBytes=inline_data,
                opaqueBytes=sum(r["length"] for r in spans), spans=structures+spans)


def probe(image, report, mode, index, *, fill=False, cursor=0):
    p = PROFILES[report["game"]]
    data = report[mode]
    if not data or not 0 <= index < len(data["slots"]) or not (target := data["slots"][index]):
        raise ValueError("Selector has no bounded program")
    inline = mode == "inline"
    addr, write_end = (0x600, p.cursor+1) if inline else (0x500, p.cursor)
    cpu = Probe(image, db=p.directory >> 16, d=0 if inline else 0x1234, y=index*2,
                a=index | (128 if fill else 0), p=0x41)
    cpu.put(write_end, cursor)
    queue = bytearray()
    if inline:
        for r in data["streams"][target]["records"]:
            at = snes(r["header"])
            count = r["words"]
            queue.extend(pack("<BHB", 128, int(r["destination"], 16), 2*count))
            attribute = asm.read(image, at+1, 1)[0]
            for value in asm.read(image, at+4, count):
                queue.extend((0, 0) if fill else (value, attribute))
        start = p.packet_worker
    else:
        if mode == "direct":
            rows = data["streams"][target]["records"]
            start = p.worker
        else:
            r = data["records"][target]
            src, dest = snes(r["source"]), int(r["destination"], 16)
            n = r["width"]*2
            rows = [dict(size=n, destination=f"{dest+32*i:04X}", source=asm.label(src+i*n))
                    for i in range(r["height"])]
            start = 0x808BE4
        for r in rows:
            queue.extend(pack("<BHH", 128, int(r["destination"], 16), r["size"]))
            queue.extend(snes(r["source"]).to_bytes(3, "little"))
    if not 0 <= cursor < 256 or cursor+len(queue) > 256:
        raise ValueError("Probe would exceed queue page")
    cpu.run(start, limit=4000)
    found = bytes(cpu.byte(addr+cursor+i) for i in range(len(queue)))
    touched = {a & 65535 for a, v in cpu.writes if addr <= (a & 65535) < addr+256}
    if (found != queue or touched != set(range(addr+cursor, addr+cursor+len(queue))) or
            cpu.byte(write_end) != (cursor+len(queue)) & 255 or
            (cpu.m, cpu.ix, cpu.d) != (8, 8, 0 if inline else 0x1234)):
        raise ValueError(f"Queue mismatch at {report['game']} {mode} {index:02X}")
    return cpu


def replay(image, report):
    for mode in ("inline", "direct", "rectangles"):
        if data := report[mode]:
            for i, label in enumerate(data["slots"]):
                if label:
                    probe(image, report, mode, i)
                    if mode == "inline":
                        probe(image, report, mode, i, fill=True)


def locate(report, image, pos):
    hits = []
    for mode in ("inline", "direct", "rectangles"):
        if not (data := report[mode]):
            continue
        delta = pos-asm.offset(snes(data["directory"]))
        if 0 <= delta < 2*len(data["slots"]):
            return dict(role=mode+" pointer", index=delta//2, byte=delta % 2, target=data["slots"][delta//2])
        for index, start in enumerate(data["slots"]):
            if start is None:
                continue
            if mode == "rectangles":
                rows = [dict(data["records"][start], header=start)]
            else:
                stream = data["streams"][start]
                if asm.offset(snes(stream["terminator"])) == pos:
                    hits.append(dict(mode=mode, slot=index, role="terminator"))
                rows = stream["records"]
            for r in rows:
                j = pos-asm.offset(snes(r["header"]))
                if 0 <= j < (4+r["words"] if mode == "inline" else 7):
                    hits.append(dict(mode=mode, slot=index, role="record", header=r["header"], byte=j))
                if mode != "inline" and r.get("role", "ROM") == "ROM":
                    j = pos-asm.offset(snes(r["source"]))
                    if 0 <= j < r["size"]:
                        hits.append(dict(mode=mode, slot=index, role="opaque source", header=r["header"], byte=j))
    if not hits:
        raise ValueError("Outside the screen transfer inventory")
    return dict(matches=hits)


def render_game(d):
    g = d["game"]
    p = PROFILES[g]
    lines = [
        f"# {g} screen transfers", "",
        f"Revision `{d['romSha1']}`. See the [inline worker](../native-code/{g.lower()}/{p.packet_review}.md) "
        f"and the [direct worker](../native-code/{g.lower()}/{p.review}.md) for the assembly. "
        f"The [JSON companion]({g.lower()}.json) lists all selectors, including excluded pointers, "
        "and the distinct headers. Offsets are hexadecimal. Sizes and counts are decimal.", "",
    ]
    for kind, label in (("inline", "Inline streams"), ("direct", "Source-address lists"),
                        ("rectangles", "Stage Select rectangles")):
        if not (data := d[kind]):
            continue
        scale = 1 if kind == "inline" else 2
        base = data["directory"]
        lines.extend([f"## {label}", "",
                      f"Directory `{base}`, file `{asm.offset(snes(base)):06X}`. "
                      "Each row groups inputs with the same first record. The byte at the "
                      "queue end advances by the amount in the last column when the queue starts empty.", "",
                      "| Input A | Start | File | Records | Queued bytes |" if scale == 1 else
                      "| Input Y | Start | File | Records or rows | Queued bytes |",
                      "| --- | --- | --- | ---: | ---: |"])
        for key in sorted(k for k in set(data["slots"]) if k):
            selectors = [f"{i*scale:02X}" for i, name in enumerate(data["slots"]) if name == key]
            if kind == "rectangles":
                count = data["records"][key]["height"]
                size = 8*count
            else:
                rows = data["streams"][key]["records"]
                count = len(rows)
                size = sum(4+2*r["words"] for r in rows) if scale == 1 else 8*count
            lines.append(f"| `{', '.join(selectors)}` | `{key}` | `{asm.offset(snes(key)):06X}` | "
                         f"{count} | {size} |")
        skipped = [f"{i*scale:02X}" for i, key in enumerate(data["slots"]) if key is None]
        lines.append("")
        if skipped:
            lines.extend([f"Pointers to the next region at `{data['end']}` are excluded. Their "
                          f"selectors are `{', '.join(skipped)}`.", ""])
    return "\n".join(lines)


def documents(reports):
    files = {}
    lines = [
        "# Screen request directories and queue writes", "",
        "This ledger extends the reviewed queue writers with a reproducible inventory of their "
        "input streams and opaque ROM source ranges. The [object set scripts](../native-object-programs/README.md) "
        "and [pose transfers](../native-pose-programs/README.md) have separate producers. No payload "
        "values, rendered graphics or DMA output are exported.", "",
        "| Game | Inline selectors | Distinct packets | Direct selectors | Distinct commands | "
        "Control bytes | Inline values | Opaque source bytes |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for g, d in reports.items():
        k = g.lower()
        inline, direct_data = d["inline"], d["direct"]
        lines.append(f"| [{g}]({k}.md) | {sum(map(bool, inline['slots']))} | {inline['commands']} | "
                     f"{sum(map(bool, direct_data['slots']))} | {direct_data['commands']} | "
                     f"{d['controlBytes']:,} | {d['inlineBytes']:,} | {d['opaqueBytes']:,} |")
        files[k+".md"] = render_game(d)
        files[k+".json"] = json.dumps(d, indent=2)+"\n"
    lines += [
        "", "## Input and termination", "",
        "The first pointer after each directory bounds its word slots. A pointer to the start of the "
        "next region is excluded. This is especially important on X1, where the final sixteen direct "
        "pointers lead to the Stage Select rectangle directory. Each stream is parsed from its own "
        "start. Shared suffixes must line up on a complete record or terminator. The bounds describe "
        "the data layout. No in-game selector guard or reachable path follows from them.", "",
        "The inline worker receives the slot in the low seven bits of A. Bit seven substitutes zero "
        "words without changing packet lengths. A zero count terminates immediately. Each nonempty "
        "packet has a word count byte, a shared attribute, a destination word and one low byte per "
        "word. Starting at 0600h, the worker queues mode 80h, destination, doubled byte count and "
        "the expanded words. The end byte is 00A4h on X1 and 00A5h on X2 and X3.", "",
        "The direct wrapper saves D, clears it, and uses X8 and an even byte displacement in Y. "
        "Each record supplies an even byte count, a VRAM word and a 24-bit source. The CPU reads "
        "a word to test bit zero, but an odd terminator owns only one byte. The next byte can be "
        "the first byte of another structure. A request ending exactly at 10000h needs one record. "
        "Strict bank overruns require the split path and do not occur in this directory set. "
        "The queue at 0500h holds eight-byte descriptors. The cursor is 00A3h or 00A4h. The wrapper "
        "restores D after publishing it.", "",
        "The [X1 rectangle routine](../native-code/x1/x1-shared-808be4.md) uses twenty bounded slots. "
        "Its nineteen seven-byte headers contain width, height, VRAM word and source. Each row consumes "
        "twice the width in bytes and advances the VRAM destination by 32 words. Selectors 0Eh and 10h "
        "share a header. A valid header alone does not establish which selector a player can reach.", "",
        "## Scope of the evidence", "",
        "The first five numeric columns count the directory structures and control bytes, including "
        "all pointer slots. The two value columns separate inline bytes and external ROM inputs. "
        "A packet’s shared attribute counts as a value. External intervals are merged per image, "
        "including X1 rectangle inputs. WRAM and the Cx4 window never count as ROM input. "
        "The [global audit](../../reverse-engineering-coverage.md) unions overlapping studies.", "",
        "The checked X1 and X2 capsule readers and X3 technique readers consume seven-byte transfer "
        "records for selected graphics. The native end condition is an odd low bit and a queue can "
        "wrap. Preserve these rules when comparing an exporter with the live producer. Check "
        "occupancy and the NMI drain independently before inferring a displayed result.", "",
        "Run `python -B tools/parity/native_screen_transfers.py` with the three pinned images. Add "
        "`--execute-all` to compare every assigned selection at an empty cursor and both inline modes "
        "against CPU memory writes. Add `--write` to regenerate. The replay never executes DMA.", "",
    ]
    files["README.md"] = "\n".join(lines)
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Regenerate reports")
    parser.add_argument("--execute-all", action="store_true", help="Verify all bounded selections")
    args = parser.parse_args()
    images = {g: asm.load_game(g) for g in PROFILES}
    reports = {g: catalogue(g, image) for g, image in images.items()}
    if args.execute_all:
        for game, report in reports.items():
            replay(images[game], report)
    asm.verify(documents(reports), DEST, args.write)
    print("Verified screen request directories in three USA revisions.")


if __name__ == "__main__":
    main()
