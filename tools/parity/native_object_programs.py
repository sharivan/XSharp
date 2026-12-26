"""Follow object resource directories to staging, scatter queues and palette writes."""
import argparse
from dataclasses import dataclass
from hashlib import sha1
import json
from struct import pack, unpack

import annotated_routines as asm
import native_resource_streams as streams
from native_probe import Probe

DEST = asm.ROOT / "docs/parity/native-object-programs"


@dataclass(frozen=True)
class Profile:
    root: int
    stage: int
    selector: int
    task: int
    launch: int
    suspend: int
    scatter: int
    scripts: int
    budget: int
    cursor: int
    limit: int
    palette: int
    programs: int
    data_bank: int
    lists: int
    review: str
    palette_review: str


PROFILES = {
    "X1": Profile(0x86ACEE, 0x1F7A, 0x1F08, 0x80B0A7, 0x80B252, 0x808100, 0x80B171,
                  0x86F1B7, 0x1F25, 0xA3, 0x20, 0x828000, 0x868133, 0x85, 13,
                  "x1-service-80b087", "x1-service-828011"),
    "X2": Profile(0x2AB2D4, 0x1FAD, 0x1F18, 0x00AD38, 0x00B23F, 0x00ADC9, 0x00AE17,
                  0x2AFB02, 0x1F38, 0xA4, 0x40, 0x018000, 0x06817A, 0x05, 13,
                  "x2-service-00da22", "x2-service-018011"),
    "X3": Profile(0x088623, 0x1FAE, 0x1F18, 0x00B1FC, 0x00B711, 0x00B28D, 0x00B2DB,
                  0x08D7C9, 0x1F38, 0xA4, 0x40, 0x01804A, 0x068180, 0x0C, 15,
                  "x3-service-00b1dc", "x3-service-00b1dc"),
}


def word(image, addr):
    return int.from_bytes(asm.read(image, addr, 2), "little")


def snes(label):
    return asm.address(label.replace(":", ""))


def step(base, offset):
    if not 0 <= offset < 0x10000-(base & 0xFFFF):
        raise ValueError(f"Offset leaves directory bank at {asm.label(base)}")
    return base+offset


def intervals(image, occupied):
    """Join only adjacent or overlapping ranges within the same bank."""
    runs = []
    for addr, length in sorted(occupied):
        asm.read(image, addr, length)
        end = addr+length
        if runs and addr >> 16 == runs[-1][0] >> 16 and addr <= runs[-1][1]:
            runs[-1][1] = max(end, runs[-1][1])
        else:
            runs.append([addr, end])
    return [dict(asm.receipt(image, addr, end-addr), fileOffset=f"{asm.offset(addr):06X}")
            for addr, end in runs]


def directory(image, root):
    """Both layers are relative to the same root. The first physical list need not be selector zero."""
    first = word(image, root)
    if not 2 <= first <= 0x200 or first % 2:
        raise ValueError("Invalid stage directory size")
    bases = [word(image, root+i) for i in range(0, first, 2)]
    if any(base < first or base % 2 for base in bases):
        raise ValueError("Invalid set table")
    limit = 0x10000 - (root & 0xFFFF)
    cursor = first
    while cursor < limit:
        value = word(image, step(root, cursor))
        step(root, value)
        limit = min(limit, value)
        cursor += 2
    if cursor != limit or max(bases) >= limit:
        raise ValueError("Overlapping record and pointer regions")
    ordered = sorted(set(bases)) + [limit]
    sizes = {a: (b-a)//2 for a, b in zip(ordered, ordered[1:])}
    if max(sizes.values()) > 256:
        raise ValueError("Set directory exceeds byte selector")
    stages = []
    for i, base in enumerate(bases):
        targets = [step(root, word(image, root+base+j*2)) for j in range(sizes[base])]
        stages.append(dict(stage=f"{i:02X}", entry=asm.label(root+2*i), table=asm.label(root+base),
                           selectors=[asm.label(addr) for addr in targets]))
    return stages, limit


def palette_rows(image, profile, start):
    rows = []
    at = start
    for _ in range(256):
        n = asm.read(image, at, 1)[0]
        if not n:
            return rows, at+1-start
        source = profile.data_bank << 16 | word(image, at+1)
        destination = asm.read(image, at+3, 1)[0]
        asm.read(image, source, 2*n)
        # The word read at +3 includes the first byte of the next row.
        asm.read(image, at+3, 2)
        rows.append(dict(address=asm.label(at), source=asm.label(source),
                         count=n, firstColor=destination))
        at += 4
    raise ValueError("Unterminated color program")


def palette_directory(game, image, occupied):
    p = PROFILES[game]
    table = p.programs
    if word(image, table) != (table+512) & 0xFFFF:
        raise ValueError("Expected 256 near words before the first palette program")
    occupied.add((table, 512))
    programs = []
    for index in range(256):
        address = (table & 0xFF0000) | word(image, table+2*index)
        entry = dict(index=f"{index:02X}", selector=f"{2*index:04X}", entry=asm.label(table+2*index),
                     program=asm.label(address))
        if game == "X1" and index == 255:
            if address != 0x868875:
                raise ValueError("X1 final word no longer points at the reviewed menu values")
            programs.append(dict(entry, excluded="menu coordinates"))
            continue
        rows, length = palette_rows(image, p, address)
        if game == "X1" and address+length > 0x868875:
            raise ValueError("Palette program entered menu bytes")
        occupied.add((address, length))
        for row in rows:
            occupied.add((snes(row["source"]), 2*row["count"]))
        programs.append(dict(entry, rows=rows, length=length))
    return programs


def scatter_rows(image, address):
    if not asm.read(image, address, 1)[0]:
        return [], 1
    cursor = address
    rows = []
    for _ in range(256):
        marker = asm.read(image, cursor, 1)[0] == 0xFF
        if marker:
            cursor += 1
        units, dest = asm.read(image, cursor, 2)
        if units in (0, 255):
            raise ValueError("Unexpected transfer length")
        rows.append(dict(address=asm.label(cursor), yieldFirst=marker, units=units, page=dest & 127))
        cursor += 2
        if dest & 128:
            return rows, cursor-address
    raise ValueError("Missing last-row flag")


def scripts(game, image, occupied):
    p = PROFILES[game]
    base = p.scripts
    length = word(image, base)
    if not 2 <= length <= 512 or length & 1:
        raise ValueError("Invalid scatter table size")
    occupied.add((base, length))
    entries = []
    for i in range(length//2):
        offset = word(image, base+i*2)
        if offset < length:
            raise ValueError("Script points into the displacement directory")
        addr = step(base, offset)
        rows, size = scatter_rows(image, addr)
        occupied.add((addr, size))
        output = streams.descriptor(game, image, i)[2] if i < streams.WORKERS[game].count else None
        entries.append(dict(id=f"{i:02X}", entry=asm.label(base+2*i), script=asm.label(addr), length=size,
                            outputBytes=output, requestedBytes=sum(16*r["units"] for r in rows), rows=rows))
    return entries


def load_set(game, image, address, scatter, programs):
    at, records, staged = address, [], 0
    while len(records) < 256:
        if asm.read(image, at, 1)[0] == 255:
            return dict(address=asm.label(address), length=at-address+1, records=records, stagedBytes=staged)
        index, dest, selector, adjust = unpack("<BHHB", asm.read(image, at, 6))
        if index >= streams.WORKERS[game].count or index >= len(scatter):
            raise ValueError(f"Unknown resource in set at {asm.label(at)}")
        if selector & 1 or selector//2 >= len(programs) or "excluded" in programs[selector//2]:
            raise ValueError(f"Unknown palette selector at {asm.label(at)}")
        script = scatter[index]
        bypass = game != "X1" and dest == 0x8000
        request = 0 if bypass else script["requestedBytes"]
        length = script["outputBytes"]
        records.append(dict(address=asm.label(at), resource=script["id"], destinationWord=f"{dest:04X}",
                            paletteOffset=f"{selector:04X}", adjustment=adjust, stagingOffset=staged,
                            outputBytes=length, requestedBytes=request, bypass=bypass))
        staged += length
        at += 6
    raise ValueError("Unterminated resource list")


def catalogue(game, image):
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Wrong object program revision")
    p = PROFILES[game]
    stages, length = directory(image, p.root)
    occupied = {(p.root, length)}
    programs = palette_directory(game, image, occupied)
    scatter = scripts(game, image, occupied)
    targets = sorted(set(snes(v) for stage in stages for v in stage["selectors"]))
    sets, gaps, suffixes = [], [], []
    end = p.root+length
    for addr in targets:
        item = load_set(game, image, addr, scatter, programs)
        if addr > end:
            gaps.append(dict(address=asm.label(end), length=addr-end))
        if addr < end:
            if end != addr+item["length"]:
                raise ValueError("Inconsistent shared list suffix")
            suffixes.append(dict(address=asm.label(addr), length=end-addr))
        end = addr+item["length"]
        occupied.add((addr, item["length"]))
        sets.append(item)
    return dict(game=game, romSha1=asm.REVISIONS[game], directory=asm.label(p.root),
                stages=stages, loadSets=sets, gaps=gaps, sharedSuffixes=suffixes,
                scatter=scatter, palettePrograms=programs, spans=intervals(image, occupied))



def color_writes(image, program, adjustment):
    for row in program["rows"]:
        offset = 2*row["firstColor"] + ((adjustment*2) & 255)
        raw = asm.read(image, snes(row["source"]), row["count"]*2)
        for i, value in enumerate(raw):
            yield 0x300+offset+i, value


def probe_palette(game, image, program, adjust=0):
    p = PROFILES[game]
    if "excluded" in program:
        raise ValueError("Not a bounded color program")
    cpu = Probe(image, db=p.programs >> 16, d=0x400, ix=16,
                x=0xAA00 | adjust, y=int(program["selector"], 16))
    cpu.run(p.palette, limit=20000)
    writes = [(a & 65535, v) for a, v in cpu.writes if 0x300 <= a & 65535 < 0x600]
    if writes != list(color_writes(image, program, adjust)):
        raise ValueError(f"Palette word order mismatch for {game} {program['index']}")
    if (cpu.m, cpu.ix, cpu.d, cpu.byte(0xA1), cpu.s) != (8, 16, 0x400, 1, 0x1FF):
        raise ValueError("Palette did not restore widths, D, stack or pending flag")
    return cpu


def batches(g, record, script, *, initial=0):
    """Construct expected (budget, records) publications for a queue emptied at each yield."""
    p = PROFILES[g]
    budget, rows, start = initial, [], record["stagingOffset"]
    dest = int(record["destinationWord"], 16)
    for item in ([] if record["bypass"] else script["rows"]):
        if budget >= p.limit:
            yield budget, rows
            budget, rows = 0, []
        if item["yieldFirst"]:
            yield budget, rows
            budget, rows = 0, []
        n = item["units"] << 4
        budget = (budget+(item["units"] >> 1)) & 255
        target = (dest+(item["page"] << 8)) & 65535
        rows.append(pack("<BHHHB", 128, target, n, start, 127))
        start += n
    yield budget, rows


def probe_set(game, image, data, stage, selector, *, wait=1):
    """Run both tables, actual scatter/palette services and outer task with two boundary hooks."""
    p = PROFILES[game]
    task = streams.WORKERS[game]
    if wait < 1 or not 0 <= stage < len(data["stages"]):
        raise ValueError("Bad fixture stage or wait")
    paths = data["stages"][stage]["selectors"]
    if not 0 <= selector < len(paths):
        raise ValueError("Selector outside this stage table")
    listing, = [v for v in data["loadSets"] if v["address"] == paths[selector]]
    records = listing["records"]
    expected, colors, metadata = [], [], []
    for row in records:
        key = int(row["resource"], 16)
        program = data["palettePrograms"][int(row["paletteOffset"], 16)//2]
        colors.extend(color_writes(image, program, row["adjustment"]))
        expected.extend([(0, [])]*wait)
        expected.extend(batches(game, row, data["scatter"][key]))
        tile = int(row["destinationWord"], 16) >> 4
        metadata.extend([(0x7F8200+key, tile & 255), (0x7F8300+key, tile >> 8 | row["adjustment"] >> 3 | 32)])
    metadata.append((0x7F830A, 4))
    cpu = Probe(image, db=task.directory >> 16, d=0x300, s=0x2FF)
    cpu.put(p.stage, stage | 0xA500, 2)
    cpu.put(p.selector, selector | 0x5A00, 2)
    cpu.put(0x40, 2)
    worker_ids = []
    publications = []
    busy = task.cursor-4
    polls = 0

    def start(c):
        nonlocal polls
        index = c.byte(0x98)
        row = records[len(worker_ids)]
        if (row["resource"] != f"{index:02X}" or c.word(task.cursor) != row["stagingOffset"]
                or c.x != snes(row["address"])-p.root or polls or c.byte(busy)):
            raise ValueError("Unexpected staging request")
        worker_ids.append(index)
        polls = wait
        c.put(busy, 1)

    def suspend(c):
        nonlocal polls
        length = c.byte(p.cursor)
        if length % 8:
            raise ValueError("Partial scatter descriptor at suspension")
        rows = [bytes(c.byte(0x500+i+k) for k in range(8)) for i in range(0, length, 8)]
        publications.append((c.byte(p.budget), rows))
        c.put(p.cursor, 0)
        c.put(p.budget, 0)
        if polls:
            polls -= 1
            if not polls:
                base = c.word(task.cursor)
                key = worker_ids[-1]
                size = streams.descriptor(game, image, key)[2]
                c.put(0x7F8000+2*key, base, 2)
                c.put(task.cursor, base+size, 2)
                c.put(busy, 0)

    cpu.run(p.task, hooks={p.launch: start, p.suspend: suspend}, stop=(task.retire,), limit=250000)
    key = f"{game} {stage:02X}/{selector:02X}"
    if (cpu.pc, cpu.db, cpu.s, cpu.byte(0x40), cpu.word(task.cursor), len(worker_ids)) != (
            task.retire, task.directory >> 16, 0x2FF, 0, listing["stagedBytes"], len(records)):
        raise ValueError(f"{key} did not retire with the expected cursor")
    if publications != expected:
        raise ValueError(f"{key} queue or yield mismatch")
    if [(a & 65535, b) for a, b in cpu.writes if 0x300 <= a & 65535 < 0x500] != colors:
        raise ValueError(f"{key} color order mismatch")
    if [(a, b) for a, b in cpu.writes if 0x7F8200 <= a < 0x7F8400] != metadata:
        raise ValueError(f"{key} resource metadata mismatch")
    return cpu, publications


def verify_all(game, image, data):
    tasks = programs = 0
    for program in data["palettePrograms"]:
        if "excluded" in program:
            continue
        probe_palette(game, image, program)
        programs += 1
    for i, stage in enumerate(data["stages"]):
        for j in range(len(stage["selectors"])):
            probe_set(game, image, data, i, j)
            tasks += 1
    print(f"{game} checked {tasks} tasks and {programs} palette programs.", flush=True)


def probe_script(game, image, script, *, dest=0x6000, base=0x100, budget=0):
    """Use a controlled work cursor. No assumption of a decoded job for extra slots."""
    p = PROFILES[game]
    key = int(script["id"], 16)
    cpu = Probe(image, db=p.root >> 16, ix=16, x=0x370, y=0x41F)
    cpu.put(0x98, key, 2)
    cpu.put(0x48, dest, 2)
    cpu.put(0x7F8000+key*2, base, 2)
    cpu.put(p.budget, budget)
    record = dict(stagingOffset=base, destinationWord=f"{dest:04X}", bypass=game != "X1" and dest == 0x8000)
    expected = list(batches(game, record, script, initial=budget))
    visits = []

    def drain(c):
        length = c.byte(p.cursor)
        if length % 8:
            raise ValueError("Unexpected carry into the final queue cursor")
        visits.append((c.byte(p.budget), [bytes(c.byte(0x500+i+k) for k in range(8))
                                         for i in range(0, length, 8)]))
        c.put(p.cursor, 0)
        c.put(p.budget, 0)

    cpu.run(p.scatter, hooks={p.suspend: drain}, limit=10000)
    drain(cpu)
    if visits != expected:
        raise ValueError(f"{game} {key:02X} standalone scatter differs")
    if ((cpu.m, cpu.ix, cpu.x, cpu.y, cpu.d, cpu.byte(0x4A), cpu.byte(0x7F8200+key))
            != (8, 16, 0x370, 0x41F, 0, dest >> 12, (dest >> 4) & 255)):
        raise ValueError("Incorrect tile page, register or destination")
    return cpu, visits


def request_cases(d):
    """Index transfer outliers by first native set occurrence. Exclude staging-only records."""
    sets = {s["address"]: s for s in d["loadSets"]}
    seen = {}
    for stage in d["stages"]:
        for selector, address in enumerate(stage["selectors"]):
            for row in sets[address]["records"]:
                if not row["bypass"] and row["requestedBytes"] != row["outputBytes"]:
                    seen.setdefault(row["resource"], (stage["stage"], selector, row))
    return [seen[key] for key in sorted(seen)]


def render_game(d):
    game = d["game"]
    spec = PROFILES[game]
    source = f"../native-code/{game.lower()}"
    lines = [
        f"# {game} object loading and queue plans", "",
        f"USA SHA-1 `{d['romSha1']}`. See the [object task]({source}/{spec.review}.md), "
        f"[palette loop]({source}/{spec.palette_review}.md), [stream sizes]"
        f"(../native-resource-streams/{game.lower()}.md) and [exact indexed metadata]"
        f"({game.lower()}.json). [Common contract and limitations](README.md).", "",
        "| Role | SNES | Headerless file offset |",
        "| --- | --- | --- |",
    ]
    for role, bus in [("Task entry", spec.task), ("Relative stage directory", spec.root),
                      ("Scatter producer", spec.scatter), ("Relative scatter table", spec.scripts),
                      ("Palette entry with X adjustment", spec.palette), ("Near palette table", spec.programs)]:
        lines.append(f"| {role} | `{asm.label(bus)}` | `{asm.offset(bus):06X}` |")
    lines += ["", "## Stage bytes and second-level tables", "",
              "The stage byte is a directory selector. Extra slots do not imply extra playable "
              "levels. Multiple slots can share a table or an individual load set. A record "
              "holds the resource ID, VRAM destination word, palette directory byte offset "
              "and adjustment. The FF terminator is one byte. Empty lists count as selectors.", "",
              "| Stage | Offset word at | Selector table | Selectors | Empty | Record visits |",
              "| --- | --- | --- | ---: | ---: | ---: |"]
    sets = {s["address"]: s for s in d["loadSets"]}
    for stage in d["stages"]:
        counts = [len(sets[addr]["records"]) for addr in stage["selectors"]]
        lines.append(f"| `{stage['stage']}` | `{stage['entry']}` | `{stage['table']}` | "
                     f"{len(counts)} | {counts.count(0)} | {sum(counts)} |")
    lines.append("")
    for gap in d["gaps"]:
        lines += [f"The {gap['length']} bytes at `{gap['address']}` between lists have no "
                  "receipt in this audit. Their use remains open.", ""]
    for tail in d["sharedSuffixes"]:
        lines += [f"`{tail['address']}` begins a shared suffix of {tail['length']} bytes. The "
                  "physical coverage includes it once.", ""]
    if game == "X1":
        lines += [
            "The near word for offset 01FE points at `86:8875`, the first byte after "
            "the last bounded program. The [menu study](../native-code/x1/x1-shared-8089e1.md) "
            "already verifies three Y coordinates here. The word itself is recorded. No "
            "palette execution, color data or sentinel semantics are credited for this target.", ""]
    lines += [
        "## Transfer counts differing from the resource output", "",
        "Each row is the first observed set reference for an ID with unequal sizes. The "
        "example is a structural selector, without a claim of scene reachability. A positive "
        "difference means transfer commands reference staging bytes beyond this job’s output. "
        "A negative one leaves a suffix unused by this script. Explicit 8000h queue bypasses "
        "are excluded. A zero request here means the selected script begins with zero.", "",
        "| ID | Stage / selector | Record | VRAM word | Staged | Requested | Difference |",
        "| --- | --- | --- | --- | ---: | ---: | ---: |"]
    for stage, index, row in request_cases(d):
        delta = row["requestedBytes"]-row["outputBytes"]
        lines.append(f"| `{row['resource']}` | `{stage}/{index:02X}` | `{row['address']}` | "
                     f"`{row['destinationWord']}` | {row['outputBytes']:,} | {row['requestedBytes']:,} | "
                     f"{delta:+,} |")
    lines += ["", "## Open evidence", "",
              "For a positive difference, capture the WRAM suffix and exact NMI/DMA order "
              "before attributing an on-screen effect. The current probe observes CPU queue "
              "requests, including their lengths. It neither reads those data bytes via DMA "
              "nor assumes the suffix was initialized by any particular task.", ""]
    return "\n".join(lines)


def documents(reports):
    files = {}
    lines = [
        "# Object load sets, scatter transfers and palette programs", "",
        "The [resource workers](../native-resource-streams/README.md) determine the extent "
        "of each staged output. This audit connects them to the two relative directories, "
        "six-byte requests and consumers. The [coverage report](../../reverse-engineering-coverage.md) "
        "counts the physical union of pointer words, records, terminators, transfer scripts, "
        "palette programs and their referenced value spans. No color or tile content is exported.", "",
        "| Game | Stage slots | Selector visits | Distinct sets | Record visits | Scatter slots | Bounded palette slots |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for game, d in reports.items():
        sets = {s["address"]: s for s in d["loadSets"]}
        visits = [sets[v] for group in d["stages"] for v in group["selectors"]]
        colors = sum("rows" in program for program in d["palettePrograms"])
        lines.append(f"| [{game}]({game.lower()}.md) | {len(d['stages'])} | {len(visits)} | "
                     f"{len(sets)} | {sum(len(s['records']) for s in visits):,} | "
                     f"{len(d['scatter'])} | {colors} |")
        files[game.lower()+".md"] = render_game(d)
        files[game.lower()+".json"] = json.dumps(d, indent=2)+"\n"
    lines += [
        "", "## Directory bounds and reader differences", "",
        "The first word is the displacement of the first stage table. Every following "
        "selector word is relative to the same origin. The first physical record bounds "
        "the second-level pointer region. Sort the stage table addresses to find their "
        "lengths. X2 places the table for stage 02 before 01. X1 reuses entire tables. "
        "The CPU does not enforce these bounds. They are inferred from the pointer layout "
        "and verified on every in-range selection.", "",
        "`EnemyExtractor/SpriteExtractor.cs` uses the stage prefix from `RomImage.cs`. "
        "Its final profiled table extends across later selector arrays. With the full "
        "directory those extra selectors belong to other stage slots. Compare these "
        "counts when choosing a load set in the editor.", "",
        "| Game | Last profiled stage | Extractor count | Full-directory count |",
        "| --- | --- | ---: | ---: |"]
    for game, d in reports.items():
        profile = PROFILES[game]
        last = d["stages"][profile.lists-1]
        first = min(snes(r["address"]) for r in d["loadSets"])
        limit = (first-snes(last["table"]))//2
        lines.append(f"| {game} | `{last['stage']}` | {limit} | {len(last['selectors'])} |")
    lines += [
        "", "The separate X2 reader `X2ObjectGraphicsMetadata` agrees on all 15 stage "
        "directories and the records selected by the 170 stage/set pairs. For those pairs "
        "`X2ObjectGraphicsTransferTask` also matches the ordered descriptor fields and "
        "per-batch charges with an empty queue after each suspension. This comparison "
        "does not model shared work that remains pending in an actual frame.", "",
        "## Queue and palette contracts", "",
        "A scatter script starts with zero for no work. Otherwise each row has a count "
        "and a destination byte. FF before a row requests a suspension. Bit seven of the "
        "destination ends the script. Its low seven bits add to the VRAM high byte. "
        "The queue descriptor holds control 80h, the word destination, 16 times the count "
        "in bytes, an advancing staging cursor and bank 7F. The charge is count shifted "
        "right once. The pre-row threshold is 20h on X1 and 40h on X2/X3. A threshold "
        "wait can be followed immediately by a marker wait. Only X2/X3 skip scatter for "
        "an exact destination word of 8000h. Higher destinations still enter the lookup.", "",
        "The X2 and X3 scatter tables extend past the corresponding worker directories by "
        "four and three slots. Their script bytes and standalone queue behavior are recorded. "
        "They have no verified worker descriptor here. No staged input is inferred.", "",
        "A palette selector is an even byte displacement into a table of near words in "
        "bank 86 or 06. Each program row has a word count byte, source word and starting "
        "color index. A zero byte ends the program and sets `00A1` even on an empty list. "
        "Source banks are 85, 05 and 0C respectively. Only the low byte of X contributes. "
        "Doubling it in M8 discards bit seven before adding twice the color index. Ordered "
        "stores land in the RAM buffer beginning at `0300`. Palette adjustment shifted "
        "right three and bit 5 are also combined with the destination page for the "
        "`7F:8300` cache. ID 0A is overwritten with 04 at list termination.", "",
        "## Scope and reproduction", "",
        "Run `python -B tools/parity/native_object_programs.py` for the structural check or "
        "add `--execute-all` for all stage/selector pairs, all bounded palette slots and "
        "standalone scatter slots. `--compare-managed` includes these and the temporary "
        ".NET 9 check against the real C# files. Add `--write` to refresh the reports. "
        "Stage new evidence before regenerating the global coverage report.", "",
        "The CPU runs the original object task, scatter routine and palette program. "
        "Two hooks isolate its dependencies. The launch hook records the resource and "
        "sets busy. The suspension hook collects the descriptors, drains the queue and "
        "publishes a completed worker cursor after a configured number of visits. The "
        "worker itself has separate exhaustive probes. These isolated runs establish "
        "field layouts, ordering, boundaries and the possible excess or shortfall in "
        "queued bytes. They leave actual scheduler timing, DMA, display and whole-scene "
        "comparison open.", "",
    ]
    files["README.md"] = "\n".join(lines)
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--execute-all", action="store_true")
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    images = {g: asm.load_game(g) for g in PROFILES}
    reports = {g: catalogue(g, image) for g, image in images.items()}
    if args.execute_all or args.compare_managed:
        for game, data in reports.items():
            verify_all(game, images[game], data)
            for script in data["scatter"]:
                probe_script(game, images[game], script, budget=PROFILES[game].limit)
            print(f"{game} checked {len(data['scatter'])} standalone scatter slots.")
    if args.compare_managed:
        import native_object_comparison
        native_object_comparison.compare(reports)
    asm.verify(documents(reports), DEST, args.write)
    print("Checked object loading directories in three revisions.")


if __name__ == "__main__":
    main()
