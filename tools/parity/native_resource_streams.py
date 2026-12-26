"""Measure the native staged graphics streams. Only structural metadata leaves the process."""
import argparse
from collections import Counter
from dataclasses import dataclass
from hashlib import sha1, sha256
import json

import annotated_routines as asm
from native_probe import C, Probe

DEST = asm.ROOT / "docs/parity/native-resource-streams"


@dataclass(frozen=True)
class Worker:
    directory: int
    count: int
    entry: int
    poll: int
    retire: int
    guard: int
    cursor: int
    review: str


WORKERS = {
    "X1": Worker(0x86F6F7, 169, 0x80B271, 0x808121, 0x8080F8, 0x80B2F8, 0xF8, "x1-shared-80b301"),
    "X2": Worker(0x06FA01, 165, 0x00B25E, 0x008184, 0x008157, 0x00B33E, 0xF9, "x2-resource-worker"),
    "X3": Worker(0x06F732, 221, 0x00B730, 0x008187, 0x00815A, 0x00B810, 0xF9, "x3-resource-worker"),
}


def advance(source, length):
    """At FFFF, Y advances to 8000 and increments the bank byte."""
    banks, low = divmod((source & 0x7FFF) + length, 0x8000)
    return (((source >> 16) + banks) << 16) | 0x8000 | low


def fragments(image, source, length):
    """Hash bank-local regions separately, without including the low half of a bank."""
    if length <= 0:
        raise ValueError("Empty stream or directory")
    while length:
        n = min(length, 0x10000 - (source & 0xFFFF))
        data = asm.read(image, source, n)
        yield dict(address=asm.label(source), fileOffset=f"{asm.offset(source):06X}",
                   length=n, sha256=sha256(data).hexdigest())
        source = advance(source, n)
        length -= n


def descriptor(game, image, index):
    worker = WORKERS[game]
    if not 0 <= index < worker.count:
        raise ValueError("Resource ID outside the verified directory")
    entry = worker.directory + index * 5
    data = asm.read(image, entry, 5)
    if game == "X1":
        source, size = data[2:], data[:2]
    else:
        source, size = data[:3], data[3:]
    source = int.from_bytes(source, "little")
    size = int.from_bytes(size, "little")
    asm.read(image, source, 1)
    if not 0 < size <= 0x8000 or (game == "X1" and (size >= 0x8000 or size % 8)):
        raise ValueError(f"Unexpected output size at {asm.label(entry)}")
    return entry, source, size


def scan(game, image, source, size, *, focus=None):
    """Walk the flag and length grammar only. Literal payloads are opaque."""
    if game not in WORKERS or not 0 < size <= 0x8000 or (game == "X1" and size % 8):
        raise ValueError("Invalid game or output size")
    start = p = asm.offset(source)
    written = groups = literals = copies = overlap = distance_max = length_max = 0
    adjacent = 0
    field = None
    while written < size:
        if p >= len(image):
            raise ValueError("Truncated control")
        flags = image[p]
        if focus == p:
            field = dict(role="control", group=groups, outputStart=written)
        p += 1
        groups += 1
        if game == "X1":
            amount = flags.bit_count()
            if focus is not None and p <= focus <= p+amount:
                field = dict(role="shared byte" if focus == p else "literal", group=groups,
                             outputStart=written)
            p += 1 + amount
            if p > len(image):
                raise ValueError("Truncated shared byte or literal")
            literals += amount
            written += 8
            continue
        for slot in range(1, 9):
            copied = bool(flags & (0x100 >> slot))
            if focus == p or (copied and focus == p+1):
                role = ("copy length and distance high bits" if focus == p else "copy distance low byte")
                field = dict(role=role if copied else "literal", group=groups-1, slot=slot,
                             outputStart=written)
            p += 2 if copied else 1
            if p > len(image):
                raise ValueError("Truncated token")
            if copied:
                count = image[p-2] >> 2
                distance = ((image[p-2] & 3) << 8) | image[p-1]
                if not (count and 0 < distance <= written and written + count <= size):
                    raise ValueError(f"Invalid back-reference at file offset {p-2:06X}")
                copies += 1
                written += count
                overlap += count > distance
                length_max = max(length_max, count)
                distance_max = max(distance_max, distance)
                adjacent += slot == 8 and written < size
            else:
                literals += 1
                written += 1
            if written == size:
                break
    result = dict(inputBytes=p-start, outputBytes=written, controlBytes=groups, literalBytes=literals)
    if game == "X1":
        result.update(sharedBytes=groups, sharedUses=written-literals, polls=groups//32)
    else:
        result.update(references=copies, overlapped=overlap, maxLength=length_max,
                      maxDistance=distance_max, finalSlot=slot, finalCopy=copied,
                      consecutivePollPairs=adjacent, polls=groups+copies-int(copied))
    if focus is not None:
        result["field"] = field
    return result


def locate(report, image, position):
    """Return input roles and selector aliases. OutputStart for X1 is the group base."""
    game = report["game"]
    start = asm.offset(WORKERS[game].directory)
    if start <= position < start + report["entriesCount"]*5:
        index, field = divmod(position-start, 5)
        row = report["resources"][index]
        is_size = field < 2 if game == "X1" else field >= 3
        return dict(role="output size" if is_size else "stream pointer", id=row["id"],
                    entryByte=field, source=row["source"])
    rows = [row for row in report["resources"]
            if 0 <= position-int(row["sourceOffset"], 16) < row["inputBytes"]]
    if not rows:
        return None
    row = rows[0]
    source = asm.address(row["source"].replace(":", ""))
    result = scan(game, image, source, row["outputBytes"], focus=position)
    return dict(result["field"], selectors=[r["id"] for r in rows], source=row["source"],
                inputOffset=position-asm.offset(source))


class WorkerProbe(Probe):
    """Observe the status reads inside the real scheduling helper."""

    def __init__(self, game, image):
        worker = WORKERS[game]
        super().__init__(image, db=worker.directory >> 16, d=0x500, s=0x2BF)
        self.status_address = (worker.directory & 0xFF0000) | (0x0B9D if game == "X1" else 0x09CE)
        self.status_site = worker.poll + (0 if game == "X1" else 2)
        self.polls = []

    def byte(self, addr):
        if addr == self.status_address and self.trace and self.trace[-1] == self.status_site:
            self.polls.append(self.x)
        return super().byte(addr)


def probe(game, image, index, *, base=0, match=True):
    """Execute the worker and scheduling polls without raising a pending interrupt."""
    worker = WORKERS[game]
    _, source, size = descriptor(game, image, index)
    stats = scan(game, image, source, size)
    if base < 0 or base + size > 0x8000 - (game == "X1"):
        raise ValueError("Staging would exceed the worker guard")
    cpu = WorkerProbe(game, image)
    cpu.put(0x98, index, 2)
    cpu.put(worker.cursor-4, 1)
    cpu.put(worker.cursor, base, 2)
    cpu.put(0x7FD000, size if match else size ^ 1, 2)
    cpu.run(worker.entry, stop=(worker.retire,), limit=90*size+256)
    polls = cpu.polls
    # Verify the entire traversal independent of the sizes in the report.
    last = advance(source, stats["inputBytes"])
    observed = cpu.byte(worker.cursor-1) << 16 | cpu.y
    if cpu.pc != worker.retire or observed != last or cpu.x != base + size:
        raise ValueError("Wrong retirement, input or output boundary")
    if ((cpu.m, cpu.ix, cpu.d, cpu.db, cpu.s) != (8, 16, 0, worker.directory >> 16, 0x2BF)
            or cpu.p & C or cpu.word(worker.cursor+2) or cpu.byte(worker.cursor-4)
            or cpu.word(worker.cursor) != base+size or cpu.word(0x7F8000+2*index) != base):
        raise ValueError("Incorrect cursor, status, count, stack or publication")
    if len(polls) != stats["polls"]:
        raise ValueError("Different number of scheduling calls")
    if game == "X1":
        if polls != [base+size-8*(remaining-1) for remaining in range(32*len(polls), 0, -32)]:
            raise ValueError("Unexpected X1 polling phase")
    elif (polls[0] != base or polls[-1] >= base + size or
          sum(a == b for a, b in zip(polls, polls[1:])) != stats["consecutivePollPairs"]):
        raise ValueError("Unexpected X2/X3 polling phase")
    writes = (dest for dest, _ in cpu.writes if 0x7F0000 <= dest < 0x7F8000)
    if list(writes) != list(range(0x7F0000+base, 0x7F0000+base+size)):
        raise ValueError("Non-contiguous output writes")
    return cpu, polls


def catalogue(game, image):
    worker = WORKERS[game]
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Wrong revision")
    end = worker.directory+5*worker.count
    if asm.read(image, end, 5) != b"\xff"*5:
        raise ValueError("Directory boundary changed")
    spans = list(fragments(image, worker.directory, 5*worker.count))
    seen = {}
    entries = []
    totals = Counter()
    expected = None
    for i in range(worker.count):
        pointer, source, size = descriptor(game, image, i)
        stats = scan(game, image, source, size)
        last = advance(source, stats["inputBytes"])
        owner = seen.get(source)
        item = dict(id=f"{i:02X}", entry=asm.label(pointer), fileOffset=f"{asm.offset(pointer):06X}",
                    source=asm.label(source), sourceOffset=f"{asm.offset(source):06X}",
                    nextInput=asm.label(last), **stats)
        if owner is not None:
            if size != entries[owner]["outputBytes"]:
                raise ValueError("Alias has a different output size")
            item["aliasOf"] = f"{owner:02X}"
        else:
            if expected is not None and source != expected:
                raise ValueError("Unexpected gap or overlap between distinct streams")
            seen[source] = i
            expected = last
            parts = list(fragments(image, source, stats["inputBytes"]))
            spans.extend(parts)
            totals["crossings"] += len(parts)-1
            totals.update({key: value for key, value in stats.items()
                           if key not in ("finalSlot", "finalCopy", "maxDistance", "maxLength")})
        entries.append(item)
    return dict(game=game, romSha1=asm.REVISIONS[game], worker=asm.label(worker.entry),
                directory=asm.label(worker.directory), entriesCount=worker.count, distinct=len(seen),
                uniqueTotals=dict(totals), resources=entries, spans=spans)


def verify_workers(reports, images, *, compare=False):
    """One independent worker per selector. Interrupted timing is outside the contract."""
    if compare:
        import native_stream_comparison as managed
        checks = managed.readers(reports)
    for game, report in reports.items():
        for index in range(report["entriesCount"]):
            cpu, polls = probe(game, images[game], index)
            if compare:
                managed.check_native(game, cpu, polls, checks[game, index])
        print(f"{game} checked {report['entriesCount']} native workers", flush=True)


def render_game(d):
    game = d["game"]
    worker = WORKERS[game]
    name = game.lower()
    rows = d["resources"]
    total = d["uniqueTotals"]
    lines = [
        f"# {game} staging directory", "",
        f"USA SHA-1 `{d['romSha1']}`. The [worker](../native-code/{name}/{worker.review}.md) "
        f"starts at `{d['worker']}`. The directory starts at `{d['directory']}`, "
        f"file `{asm.offset(worker.directory):06X}`. See the [grammar and test contract](README.md) "
        f"and [verified source spans]({name}.json).", "",
        f"{len(rows)} entries describe {d['distinct']} distinct streams. Unique input "
        f"occupies {total['inputBytes']:,} bytes, with {total['crossings']} bank transitions "
        f"within streams. The directory adds {5*len(rows):,} bytes. Counts of controls, "
        "output and polls include each distinct stream once in the totals. The rows below "
        "show what each selector would do, including aliases.", "",
        "Entry and source columns show SNES bus addresses and headerless file offsets in hex. "
        "Next is the first unread byte. Counts are decimal. The staging destination starts at "
        "zero for the per-entry probe.", "",
    ]
    if game == "X1":
        lines += [
            "The leading word counts output bytes. The long input pointer follows. "
            "The worker rounds up in eight-byte groups. Every size here is already divisible "
            "by eight. Shared uses counts output positions, including repetitions.", "",
            "| ID | Entry / file | Source / file | Next | Input | Output | Groups | Literals | Shared uses | Polls |",
            "| --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |"]
    else:
        full = ", ".join(f"`{v['id']}`" for v in rows if v["finalSlot"] == 8)
        alias = ", ".join(f"`{v['id']}` → `{v['aliasOf']}`" for v in rows if "aliasOf" in v)
        if alias:
            lines += [f"The following IDs reuse an earlier source and size. {alias}. "
                      "Their offset cache slots remain independent.", ""]
        lines += [
            "The long input pointer comes before the size word. Copies count references. "
            "Overlap counts copies with length greater than distance. Slot counts from one. "
            "C marks a final copy, L a final literal. Pairs counts nonfinal eighth-slot "
            "copies that cause two successive polls at the same output position.", "",
            "The following entries end on slot eight. The MegaEDX return value exceeds the "
            f"native input length by one for each. {full}.", "",
            "| ID | Entry / file | Source / file | Next | Input | Output | Groups | Literals | Copies | Overlap | Last | Polls | Pairs |",
            "| --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | --- | ---: | ---: |"]
    for r in rows:
        prefix = (f"| `{r['id']}` | `{r['entry']}` / `{r['fileOffset']}` | `{r['source']}` / "
                  f"`{r['sourceOffset']}` | `{r['nextInput']}` | {r['inputBytes']:,} | "
                  f"{r['outputBytes']:,} | {r['controlBytes']:,} | {r['literalBytes']:,} |")
        if game == "X1":
            suffix = f" {r['sharedUses']:,} | {r['polls']:,} |"
        else:
            suffix = (f" {r['references']:,} | {r['overlapped']:,} | "
                      f"{r['finalSlot']}{'C' if r['finalCopy'] else 'L'} | {r['polls']:,} | "
                      f"{r['consecutivePollPairs']:,} |")
        lines.append(prefix + suffix)
    return "\n".join(lines) + "\n"


def overview(reports):
    lines = [
        "# Staged graphics stream boundaries", "",
        "These are resource IDs for the staging worker. Upload lists can use subsets of the "
        "output and different destinations. The inventory records addresses, counts and "
        "source digests. No image or decoded payload is written. The [coverage audit]"
        "(../../reverse-engineering-coverage.md) folds identical file offsets within a revision.", "",
        "| Game | Entries | Streams | Directory | Flags and copy descriptors | Opaque input values | Total stream input | Staging output | Polls |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for game, d in reports.items():
        counts = d["uniqueTotals"]
        metadata = counts["controlBytes"] + 2*counts.get("references", 0)
        opaque = counts["literalBytes"] + counts.get("sharedBytes", 0)
        if metadata+opaque != counts["inputBytes"]:
            raise ValueError("Unclassified stream bytes")
        lines.append(f"| [{game}]({game.lower()}.md) | {d['entriesCount']} | {d['distinct']} | "
                     f"{5*d['entriesCount']:,} | {metadata:,} | {opaque:,} | {counts['inputBytes']:,} | "
                     f"{counts['outputBytes']:,} | {counts['polls']:,} |")
    lines += [
        "", "## What the bounds establish", "",
        "Each five-byte descriptor is read at the displacement selected by the worker. "
        "A valid ID has a mapped source and nonzero output length. For each distinct stream, "
        "the flag grammar ends exactly where the next distinct pointer starts. The last "
        "stream stops by its own output count. The five bytes following each directory are "
        "all FF and are excluded. This is an observed boundary for these revisions. The "
        "worker itself has no sentinel or selector check here. The last three X3 IDs are "
        "aliases. Every bank crossing splits the source receipts at FFFF and resumes at "
        "8000 in the next bank. No low-bank holes, gaps or trailing padding are credited.", "",
        "The table separates interpreted control bytes and reference words from the literal "
        "and shared values that pass through the worker. The latter have verified boundaries "
        "and output positions. Identifying the drawing, palette, VRAM use, timing or scene "
        "associated with each value is a separate investigation. Output and poll totals "
        "assume one uninterrupted run per distinct input and add no bytes to ROM coverage.", "",
        "## Worker contracts", "",
        "- **X1** reads a size word and a pointer. Each group starts with one control byte "
        "and one shared value. For each of eight high bits in order, carry set consumes "
        "one more literal and carry clear uses the shared value. The poll comes after "
        "writing the group when the remaining group count before decrement is a multiple "
        "of 32. An end cursor of 8000 enters the guard loop.", "",
        "- **X2 and X3** read a long pointer and a size word. A clear bit takes a literal. "
        "For a set bit, the high six bits of the first byte give length and its low two "
        "bits form the high distance bits with the following byte. A forward copy may "
        "reuse bytes already written by that copy. Valid streams have positive lengths, "
        "positive distances within preceding output, and no overrun. The audit rejects "
        "malformed input. These checks are not all present in the 65C816 loops. The "
        "native loops accept an end cursor of 8000.", "",
        "- **Scheduling** starts before the first group on X2/X3. Nonfinal copies also "
        "poll before spending a control slot. A copy in slot eight followed by another "
        "group therefore produces two polls with identical X. Both final paths leave "
        "without an extra poll or control read. The task starts at D=0500 in the probe "
        "to check the reset to zero. DB=86 on X1 and 06 on X2/X3. The real status test "
        "sees no pending event. The worker stops at the tail jump to retirement.", "",
        "## Managed comparison and open work", "",
        "For these revisions the original CPU, `EnemyExtractor/GraphicsDecoder.cs` and "
        "`MegaEDXCore/MegaEDX/CompressionCore.cs` agree on output bytes for every ID. "
        "The X2 comparison additionally verifies `X2GraphicsDecodeCpuTask` on the exact "
        "compressed slice, including the ordered X positions at every checkpoint. "
        "The comparison builds the checked-out C# files in a temporary .NET 9 project, "
        "uses in-memory digests for the comparison and discards staging data.", "",
        "When the final token is number eight, `CompressionCore.GFXRLE` prefetches another "
        "control byte before testing the output count. That inflates its reported length "
        "by one in 23 X2 entries and 22 X3 entries. The per-game tables identify them. "
        "Bounded readers and the workers stop at the last token. A caller advancing a "
        "stream by the returned length would skip one byte. Test a real caller before "
        "attributing any gameplay discrepancy to this count.", "",
        "A clean worker run leaves open the scheduling latency after a pending interrupt, "
        "the set of callers reaching each ID, the transfer list and any consumer of partial "
        "output. No CPU cycle, screen or full-scene parity follows from these comparisons.", "",
        "## Reproduction", "",
        "Set the three `XSHARP_TEST_ROM_X1` through `XSHARP_TEST_ROM_X3` paths to the "
        "XSharp revisions. From XSharp run `python -B tools/parity/native_resource_streams.py` "
        "to verify the metadata, `--execute-all` for all 555 native jobs, or "
        "`--compare-managed` for those jobs plus the .NET 9 comparison. Add `--write` to "
        "regenerate after a successful check. Stage new source receipts before running "
        "`python -B tools/parity/native_review_queue.py --write`. The default test suite "
        "checks the full structural inventory and selected CPU paths. The exhaustive "
        "native and managed comparison is a separate command.", "",
    ]
    return "\n".join(lines)


def documents(reports):
    files = {"README.md": overview(reports)}
    for game, report in reports.items():
        files[game.lower()+".md"] = render_game(report)
        files[game.lower()+".json"] = json.dumps(report, indent=2) + "\n"
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--execute-all", action="store_true", help="Run all native workers in scratch WRAM")
    parser.add_argument("--compare-managed", action="store_true", help="Compare all workers to the .NET 9 readers")
    parser.add_argument("--write", action="store_true", help="Rebuild metadata and documentation")
    args = parser.parse_args()
    images = {g: asm.load_game(g) for g in WORKERS}
    reports = {g: catalogue(g, im) for g, im in images.items()}
    if args.execute_all or args.compare_managed:
        verify_workers(reports, images, compare=args.compare_managed)
    asm.verify(documents(reports), DEST, args.write)
    print("Checked resource stream grammar and boundaries in three images.")


if __name__ == "__main__":
    main()
