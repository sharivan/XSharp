"""Trace per-stage dynamic tile lists, chunked DMA publications and staging candidates."""
import argparse
from dataclasses import dataclass
from hashlib import sha1
import json
from struct import pack

import annotated_routines as asm
from native_object_programs import directory, intervals, snes, word
import native_object_programs as obj
from native_probe import Probe


DEST = asm.ROOT/"docs/parity/native-tile-programs"


@dataclass(frozen=True)
class Profile:
    root: int
    entry: int
    suspend: int
    retire: int
    palette: int
    review: str


PROFILES = {
    "X1": Profile(0x86A1D5, 0x80B44C, 0x808100, 0x8080F8, 0x828011, "x1-service-80b42c"),
    "X2": Profile(0x069D6A, 0x00B101, 0x00815F, 0x008157, 0x018011, "x2-service-00b110"),
    "X3": Profile(0x06A085, 0x00B5CC, 0x008162, 0x00815A, 0x01805B, "x3-event-09"),
}


def chunks(command):
    """Header words use a destination measured in VRAM words, and a source in bytes."""
    size = command["bytes"]
    base = int(command["destinationWord"], 16)
    source = snes(command["source"])
    if not 0 < size <= 0x8000 or (source & 65535)+size > 65536 or size % 2:
        raise ValueError("Unsupported tile transfer size or bank crossing")
    if base+size//2 > 0x8000:
        raise ValueError("Destination outside VRAM")
    for delta in range(0, size, 0x400):
        yield pack("<BHHHB", 0x80, base+delta//2, min(size-delta, 0x400),
                   (source+delta) & 65535, source >> 16)


def commands(image, pc):
    start = pc
    rows = []
    for _ in range(257):
        n = word(image, pc)
        if pc >> 16 != start >> 16:
            raise ValueError("Transfer list leaves directory bank")
        if n == 0:
            return rows, pc
        raw = asm.read(image, pc, 9)
        source = int.from_bytes(raw[4:7], "little")
        if source >> 16 in (0x7E, 0x7F):
            kind = "staged"
        else:
            kind = "ROM"
            asm.read(image, source, n)
        row = dict(address=asm.label(pc), fileOffset=f"{asm.offset(pc):06X}", bytes=n,
                   destinationWord=f"{word(image, pc+2):04X}", source=asm.label(source),
                   sourceType=kind, paletteOffset=f"{word(image, pc+7):04X}")
        row["publications"] = len(list(chunks(row)))
        rows.append(row)
        pc += 9
    raise ValueError("Unbounded transfer list")


def staged_candidates(image, game, stage, row):
    """Cross-reference standalone object records that bypass scatter and leave output at 7F:0000."""
    if row["source"] != "7F:0000":
        return []
    data = asm.read_note(obj.DEST/(game.lower()+".json"))
    if data["romSha1"] != asm.REVISIONS[game]:
        raise ValueError("Object revision mismatch")
    loads = {s["address"]: s for s in data["loadSets"]}
    candidates = []
    for bank, address in enumerate(data["stages"][stage]["selectors"]):
        records = loads[address]["records"]
        if len(records) != 1:
            continue
        item, = records
        if item["bypass"] and not item["stagingOffset"] and item["outputBytes"] == row["bytes"]:
            identifier = int(item["resource"], 16)
            if (asm.read(image, snes(address), 1)[0] != identifier or word(image, snes(address)+1) != 0x8000
                    or obj.streams.descriptor(game, image, identifier)[2] != row["bytes"]):
                raise ValueError("Stale staging link")
            candidates.append(dict(selector=f"{bank:02X}", address=address, resource=item["resource"]))
    return candidates


def catalogue(game, image):
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Unrecognized tile revision")
    p = PROFILES[game]
    stages, n = directory(image, p.root)
    rows, lists, bindings = {}, {}, []
    occupied = {(p.root, n)}
    fields = {}
    for addr in sorted({label for stage in stages for label in stage["selectors"]}):
        start = snes(addr)
        values, end = commands(image, start)
        occupied.add((start, end+2-start))
        lists[addr] = dict(records=[v["address"] for v in values], end=asm.label(end))
        for pc, length in [(snes(v["address"]), 9) for v in values]+[(end, 2)]:
            for i in range(pc, pc+length):
                if fields.setdefault(i, (pc, length)) != (pc, length):
                    raise ValueError("Conflicting descriptor boundaries")
        for v in values:
            rows[v["address"]] = v
            if v["sourceType"] == "ROM":
                occupied.add((snes(v["source"]), v["bytes"]))
            if v["paletteOffset"] != "000C":
                raise ValueError("Recheck post-transfer palette request")
    program = asm.read_note(obj.DEST/(game.lower()+".json"))["palettePrograms"][6]
    if (program["selector"] != "000C" or program["rows"]
            or asm.read(image, snes(program["program"]), 1) != bytes(1)):
        raise ValueError("Expected empty palette list at offset 000C")
    for stage in stages:
        previous = set()
        stage["inheritedBytes"] = []
        for i, addr in enumerate(stage["selectors"]):
            written = set()
            for label in lists[addr]["records"]:
                row = rows[label]
                dest = 2*int(row["destinationWord"], 16)
                written.update(range(dest, dest+row["bytes"]))
                if row["sourceType"] == "staged":
                    bindings.append(dict(stage=stage["stage"], selector=f"{i:02X}", record=label,
                                         candidates=staged_candidates(image, game, int(stage["stage"], 16), row)))
            stage["inheritedBytes"].append(len(previous-written))
            previous |= written
    spans = intervals(image, occupied)
    return dict(game=game, romSha1=asm.REVISIONS[game], root=asm.label(p.root), entry=asm.label(p.entry),
                stages=stages, lists=lists, commands=rows, staged=bindings, palette=program["program"],
                controlBytes=n+len(fields), verifiedBytes=sum(r["length"] for r in spans), spans=spans)


def probe(image, data, stage, selector, *, delay=0, cursor=0):
    """Drain each publication at the scheduler boundary and run the real post-copy palette call."""
    game = data["game"]
    p = PROFILES[game]
    queue = obj.PROFILES[game]
    if not 0 <= stage < len(data["stages"]) or not 0 <= selector < len(data["stages"][stage]["selectors"]):
        raise ValueError("Selector is outside the bounded directory")
    if cursor not in range(0, 256, 8) or not 0 <= delay <= 10:
        raise ValueError("Bad initial cursor or blocked visit count")
    addr = data["stages"][stage]["selectors"][selector]
    listing = data["lists"][addr]
    expected = [row for name in listing["records"] for row in chunks(data["commands"][name])]
    cpu = Probe(image, db=p.root >> 16, d=0x0C00, s=0x2FF)
    cpu.put(queue.stage, 0xAF00 | stage, 2)
    cpu.put(queue.selector+1, 0x7B00 | selector, 2)
    cpu.put(queue.cursor, cursor, 2)
    cpu.put(queue.budget, 0x7D00 | (queue.limit if delay else queue.limit-1), 2)
    cpu.put(0x1F5D, 0xFF)
    observed = []
    blocked = 0

    def suspend(c):
        nonlocal blocked
        if c.byte(queue.budget) >= queue.limit:
            if c.word(queue.cursor) != cursor:
                raise ValueError("Blocked queue changed its cursor")
            blocked += 1
            if blocked == delay:
                c.put(queue.budget, queue.limit-1)
            return
        if c.word(queue.cursor) != ((cursor+8) & 255):
            raise ValueError("Unexpected queue length")
        observed.append(bytes(c.byte(0x500+cursor+i) for i in range(8)))
        c.put(queue.cursor, cursor)

    cpu.run(p.entry, hooks={p.suspend: suspend}, stop={p.retire}, limit=10000)
    if (cpu.pc, cpu.s, cpu.d, cpu.db, cpu.ix) != (p.retire, 0x2FF, 0, p.root >> 16, 16):
        raise ValueError("Bad exit context")
    if observed != expected or blocked != (delay if expected else 0):
        raise ValueError("Publication order or delay mismatch")
    if (cpu.x != snes(listing["end"])-p.root or cpu.trace.count(p.palette) != len(listing["records"])
            or cpu.byte(0xA1) != int(bool(expected)) or cpu.byte(0x1F5D) != (0xFB if game == "X3" else 0xFF)
            or cpu.m != (8 if game == "X3" else 16)):
        raise ValueError("Terminal state mismatch")
    if any(0x300 <= (a & 65535) < 0x500 for a, _ in cpu.writes):
        raise ValueError("Unexpected color write")
    return cpu, observed


def replay(image, data):
    visits = chunks_seen = 0
    for stage, record in enumerate(data["stages"]):
        for selector in range(len(record["selectors"])):
            for delay, cursor in ((0, 0), (2, 0xF8)):
                cpu, rows = probe(image, data, stage, selector, delay=delay, cursor=cursor)
                visits += 1
                chunks_seen += len(rows)
    return visits, chunks_seen


def locate(report, image, position):
    matches = []
    for stage in report["stages"]:
        at = asm.offset(snes(stage["entry"]))
        if at <= position < at+2:
            return dict(role="stage pointer", stage=stage["stage"], table=stage["table"], byte=position-at)
        start = asm.offset(snes(stage["table"]))
        delta = position-start
        if 0 <= delta < len(stage["selectors"])*2:
            matches.append(dict(role="selector", stage=stage["stage"], selector=f"{delta//2:02X}",
                                byte=delta % 2, target=stage["selectors"][delta//2]))
    for label, listing in report["lists"].items():
        at = asm.offset(snes(listing["end"]))
        if at <= position < at+2:
            matches.append(dict(role="terminator", start=label, byte=position-at))
    for label, row in report["commands"].items():
        index = position-int(row["fileOffset"], 16)
        if 0 <= index < 9:
            role = ("length" if index < 2 else "destination word" if index < 4 else
                    "long source" if index < 7 else "palette offset")
            matches.append(dict(role=role, address=label, byte=index))
        if row["sourceType"] == "ROM":
            delta = position-asm.offset(snes(row["source"]))
            if 0 <= delta < row["bytes"]:
                matches.append(dict(role="transfer source", address=label, byte=delta, chunk=delta//1024))
    if not matches:
        raise ValueError("Outside the dynamic transfer ranges")
    return dict(matches=matches)


def render_game(d):
    game = d["game"]
    p = PROFILES[game]
    task = obj.PROFILES[game]
    lines = [f"# {game} dynamic background transfers", "",
             f"USA SHA-1 `{d['romSha1']}`. [Annotated worker](../native-code/{game.lower()}/{p.review}.md) "
             f"and [stage and descriptor inventory]({game.lower()}.json). Directory `{d['root']}`, "
             f"file `{asm.offset(p.root):06X}`. The worker enters at `{d['entry']}`, "
             f"file `{asm.offset(p.entry):06X}`.", "",
             f"The job reads the low bytes at `{task.stage:04X}` for the stage and "
             f"`{task.selector+1:04X}` for the list. It tests the unsigned budget byte "
             f"`{task.budget:04X}` against {task.limit}. The queue cursor at `{task.cursor:04X}` "
             f"is read as a word and updated as a byte. All suspension calls go to `{asm.label(p.suspend)}`. "
             f"The final jump to `{asm.label(p.retire)}` is the test boundary.", "",
             f"All nonempty records request palette offset `000C` through `{asm.label(p.palette)}`. "
             f"The program at `{d['palette']}` begins with count zero. The real helper sets the "
             "pending flag at `00A1` without writing any background or object colors.", "",
             "## Stage and selector paths", "",
             "The last column counts bytes covered by earlier selectors and untouched by the current "
             "one. It describes the cumulative editor projection. An empty entry has no publications.", "",
             "| Stage | Entry | Table | Selector | List | Count | Queue entries | Earlier bytes |",
             "| --- | --- | --- | --- | --- | ---: | ---: | ---: |"]
    for stage in d["stages"]:
        for index, address in enumerate(stage["selectors"]):
            names = d["lists"][address]["records"]
            count = sum(d["commands"][r]["publications"] for r in names)
            lines.append(f"| `{stage['stage']}` | `{stage['entry']}` | `{stage['table']}` | `{index:02X}` | "
                         f"`{address}` | {len(names)} | {count} | {stage['inheritedBytes'][index]:,} |")
    lines += ["", "## Physical descriptors", "",
              "| SNES | File | Source | File or staging | VRAM word | Bytes | Chunks | Last chunk |",
              "| --- | --- | --- | --- | --- | ---: | ---: | ---: |"]
    for name, row in d["commands"].items():
        source = (f"`{asm.offset(snes(row['source'])):06X}`" if row["sourceType"] == "ROM" else "WRAM")
        lines.append(f"| `{name}` | `{row['fileOffset']}` | `{row['source']}` | {source} | "
                     f"`{row['destinationWord']}` | {row['bytes']:,} | {row['publications']} | "
                     f"{row['bytes'] % 1024 or 1024:,} |")
    if d["staged"]:
        lines += ["", "## Candidate staging jobs", "",
                  "Each WRAM descriptor has one matching object request in that stage. The list contains "
                  "one record with destination `8000`, which skips the scatter worker. Output starts at "
                  "`7F:0000` and matches the requested byte count. The comparison runs the corresponding "
                  "resource worker. Follow the scheduling order before assigning this staging output to a "
                  "live transition. The final jump also clears bit 2 of `1F5D` on X3, with M8 and X16.", "",
                  "| Stage | Tile selector | Record | Object selector | Object entry | Resource |",
                  "| --- | --- | --- | --- | --- | --- |"]
        for r in d["staged"]:
            for match in r["candidates"]:
                lines.append(f"| `{r['stage']}` | `{r['selector']}` | `{r['record']}` | "
                             f"`{match['selector']}` | `{match['address']}` | `{match['resource']}` |")
    lines += ["", "The addresses use hexadecimal notation. Counts and byte lengths are decimal.", ""]
    return "\n".join(lines)


def documents(reports):
    files = {}
    lines = [
        "# Dynamic background tile selectors", "",
        "The [level package inventory](../native-layouts/README.md) identifies the layouts. This "
        "study follows later transfer lists, including the [object loader](../native-object-programs/README.md) "
        "and [resource worker](../native-resource-streams/README.md) that can supply staged data. "
        "The reports store pointers, counts and hashes. The [global audit](../../reverse-engineering-coverage.md) "
        "counts each physical byte once.", "",
        "| Game | Stages | Selector pairs | Lists | Records | Control bytes | ROM input bytes | Earlier data needed |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for g, d in reports.items():
        k = g.lower()
        files[k+".md"] = render_game(d)
        files[k+".json"] = json.dumps(d, indent=2)+"\n"
        sizes = [n for stage in d["stages"] for n in stage["inheritedBytes"]]
        lines.append(f"| [{g}]({k}.md) | {len(d['stages'])} | {len(sizes)} | {len(d['lists'])} | "
                     f"{len(d['commands'])} | {d['controlBytes']:,} | "
                     f"{d['verifiedBytes']-d['controlBytes']:,} | {sum(v > 0 for v in sizes)} |")
    lines += [
        "", "## Pointer and queue contract", "",
        "The first relative word bounds the array of stage offsets. Each stage table contains relative "
        "words using the same origin. Tables end at the next distinct table or the first physical list. "
        "The games trust the two low-byte selectors. Repeated pointers can share a list or a whole table. "
        "A zero length ends the job with no transfer. Each nonzero descriptor takes nine bytes.", "",
        "| Offset | Bytes | Meaning |", "| --- | ---: | --- |",
        "| 0 | 2 | Transfer size in bytes, little endian |",
        "| 2 | 2 | Starting VRAM destination in words |",
        "| 4 | 3 | CPU source, low word followed by fixed bank |",
        "| 7 | 2 | Palette table byte offset, requested after all chunks |", "",
        "The scheduler enters with byte registers and DB set to the directory bank. REP sets M16 and X16. "
        "The worker sets D to zero, doubles both indices and reads its list. At or above the budget "
        "threshold the worker yields and retries. On admission it appends mode 80h, destination word, "
        "actual byte count and long source to the eight-byte queue at 0500h. Each chunk advances the "
        "source by 0400h bytes within the bank and the destination by 0200h words. SEP switches to M8 "
        "for the bank byte and cursor addition. The tests keep the high cursor byte zero.", "",
        "After subtracting 0400h, carry selects a full block or the old short count. The subtraction "
        "result is stored even on borrow. The worker yields once per publication. On resumption a "
        "positive signed remainder continues, zero or a negative value finishes the descriptor. "
        "The worker calls the palette helper, restores X and advances by nine. X1 and X2 reach the "
        "retirement boundary with M16, X16, A zero and Z set. X3 clears a separate completion bit.", "",
        "## Checkpoint comparison", "",
        "`MegaEDXCore/MegaEDX/MMXCore.cs` reads all selectors through the requested one for a checkpoint. "
        "A native job dispatches one selector. The last column counts checkpoint selectors where earlier "
        "transfers occupy addresses outside the last selection. For X3 stage 00 selector 04 the earlier "
        "footprint is 12,280 bytes. This is a property of the address sets, independent of their contents.", "",
        "The managed comparison compiles the checkout's `ReadTileSnapshot`, `LoadTiles` and "
        "`LoadX3StagedTiles` methods with the original LoROM conversion, primitive readers and "
        "`CompressionCore`. A fixture supplies the input stream, level, game and initially blank buffer. "
        "The independent projection uses queue headers read from CPU memory, runs the five X3 staging "
        "workers and rotates destination bytes by subtracting 2000h modulo 65536. Both cache and "
        "snapshot paths agree on all bounded pairs. Remaining checks include the actual sequence of "
        "events, interference from other tasks, mid-stage memory, NMI draining and visible output.", "",
        "## Reproduce", "",
        "Run `python -B tools/parity/native_tile_programs.py` with the pinned images. "
        "`--execute-all` checks every pair twice. The first pass starts below the threshold. The "
        "second stalls twice before the first nonempty publication and uses a wrapping cursor at F8h. "
        "The suspension hook drains a slot and releases the budget. The palette worker runs directly. "
        "`--compare-managed` adds the checkpoint comparison using .NET 9. `--write` refreshes these files.", "",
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
    reports = {g: catalogue(g, image) for g, image in images.items()}
    if args.execute_all or args.compare_managed:
        for g, report in reports.items():
            print(g, replay(images[g], report))
    if args.compare_managed:
        from native_tile_comparison import compare
        compare(images, reports)
    asm.verify(documents(reports), DEST, args.write)
    print("Verified dynamic background transfer directories in the three pinned images.")


if __name__ == "__main__":
    main()
