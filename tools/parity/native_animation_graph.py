"""Index timed actor scripts and verify the native selector and countdown transitions."""
import argparse
from collections import deque
from dataclasses import dataclass
from hashlib import sha1
import json

import annotated_routines as asm
from native_object_programs import intervals, snes, word
from native_probe import Probe

DEST = asm.ROOT/"docs/parity/native-animation-graph"


@dataclass(frozen=True)
class Profile:
    root: int
    advance: int
    select: int
    review: str


PROFILES = {
    "X1": Profile(0xAFA000, 0x848EEA, 0x848F07, "x1-pool-f6a5-04"),
    "X2": Profile(0x2FA000, 0x08C673, 0x08C690, "x2-service-08c690"),
    "X3": Profile(0x3F8000, 0x04B94A, 0x04B967, "x3-service-04b497"),
}


def relative(origin, offset):
    return origin & 0xFF0000 | (origin+offset) & 0xFFFF


def directory(image, root):
    """Three-byte groups followed by contiguous word tables, including paired X3 directories."""
    groups = []
    first = root+3*256
    cursor = root
    while cursor < first:
        t = int.from_bytes(asm.read(image, cursor, 3), "little")
        if t <= cursor or t >> 16 != root >> 16:
            raise ValueError("Bad group pointer")
        groups.append(t)
        first = min(first, t)
        cursor += 3
    if first != cursor or first not in groups:
        raise ValueError("No group boundary")
    unique = sorted(set(groups))
    tables, known = {}, set()
    for index, t in enumerate(unique):
        # Some tables precede a second directory and share its script area.
        boundary = min([t+512]+unique[index+1:index+2]+[pc for pc in known if pc > t])
        j = t
        entries = []
        while j < boundary:
            pc = relative(t, word(image, j))
            if pc <= t or pc < j+2:
                raise ValueError("Selector points outside the forward script pool")
            entries.append(pc)
            boundary = min(pc, boundary)
            j += 2
        if j != boundary or not entries or len(entries) > 256:
            raise ValueError("Unaligned selector directory")
        if len(entries) == 256 and boundary not in unique and boundary not in known | set(entries):
            raise ValueError("No selector boundary within byte domain")
        tables[t] = entries
        known.update(entries)
    return groups, tables


def walk(image, root, groups, tables):
    """Prioritize explicit selector starts. Stop before ambiguous or unmapped successor reads."""
    covered = {}
    nodes = {}
    work = deque()

    def occupy(addr, length):
        for i in range(addr, addr+length):
            if i in covered:
                raise ValueError(f"Overlapping structure at {asm.label(i)}")
            covered[i] = addr

    def read_frame(pc):
        duration, flags, frame = asm.read(image, pc, 3)
        occupy(pc, 3)
        nodes[pc] = dict(duration=duration, flags=f"{flags:02X}", pose=f"{frame & 127:02X}")
        work.append(pc)

    occupy(root, 3*len(groups))
    for t, slots in tables.items():
        occupy(t, 2*len(slots))
    for pc in sorted({p for slots in tables.values() for p in slots}):
        read_frame(pc)
    while work:
        pc = work.popleft()
        row = nodes[pc]
        after = pc+3
        target = after
        if int(row["flags"], 16) & 128:
            target = relative(after, word(image, after))
            if after in covered or after+1 in covered:
                row["stop"] = "displacement overlaps another entry"
            else:
                occupy(after, 2)
        row["target"] = asm.label(target)
        if row.get("stop"):
            continue
        if target >> 16 != root >> 16 or target & 65535 < 0x8000:
            row["stop"] = "target outside ROM window"
        elif target not in nodes:
            if any(j in covered for j in range(target, target+3)):
                row["stop"] = "target inside another field"
            else:
                read_frame(target)
    return nodes, covered


def path(nodes, start):
    trail = {}
    ticks = 0
    pc = start
    while pc not in trail:
        trail[pc] = (len(trail), ticks)
        row = nodes[pc]
        ticks += row["duration"] or 256
        if "stop" in row:
            return dict(visited=len(trail), ticks=ticks, boundary=asm.label(pc), stop=row["stop"])
        pc = snes(row["target"])
    initial, delay = trail[pc]
    return dict(visited=len(trail), ticks=ticks, loop=asm.label(pc), prefix=initial,
                period=len(trail)-initial, periodTicks=ticks-delay)


def catalogue(game, image):
    p = PROFILES[game]
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Unexpected revision")
    groups, tables = directory(image, p.root)
    nodes, covered = walk(image, p.root, groups, tables)
    starts = {entry for entries in tables.values() for entry in entries}
    paths = {addr: path(nodes, addr) for addr in sorted(starts)}
    gaps, spans = [], []
    first = last = p.root
    for addr in sorted(covered):
        if addr > last+1:
            spans.append((first, last-first+1))
            gaps.append(dict(start=asm.label(last+1), fileOffset=f"{asm.offset(last+1):06X}", size=addr-last-1))
            first = addr
        last = addr
    spans.append((first, last-first+1))
    unresolved = []
    directories = []
    for t, slots in tables.items():
        keys = [f"{i:02X}" for i, base in enumerate(groups) if base == t]
        directories.append(dict(table=asm.label(t), fileOffset=f"{asm.offset(t):06X}",
                                groups=keys, entries=[asm.label(pc) for pc in slots]))
        for i, entry in enumerate(slots):
            if "stop" in paths[entry]:
                unresolved.append(dict(table=asm.label(t), groups=keys, selector=f"{i:02X}",
                                       entry=asm.label(entry), **paths[entry]))
    result = dict(game=game, romSha1=asm.REVISIONS[game], root=asm.label(p.root),
                selector=asm.label(p.select), advance=asm.label(p.advance), groups=len(groups),
                uniqueSlots=sum(map(len, tables.values())), pairs=sum(len(tables[t]) for t in groups),
                bytesCovered=len(covered), ticks=sum(r["duration"] or 256 for r in nodes.values()),
                zeroDelays=[asm.label(pc) for pc, r in nodes.items() if r["duration"] == 0],
                directories=directories, paths={asm.label(pc): r for pc, r in paths.items()},
                frames={asm.label(pc): r for pc, r in sorted(nodes.items())}, unresolved=unresolved,
                gaps=gaps, spans=intervals(image, spans))
    result["assemblies"] = assembly_edges(game, image, result)
    return result


def probe_context(game, image):
    return Probe(image, db=0x86 if game == "X1" else 6, d=0xC00, p=0xC1, s=0x2FF)


def state(cpu):
    return (cpu.word(cpu.d+0x14), cpu.byte(cpu.d+0x13), cpu.byte(cpu.d+0x0F), cpu.byte(cpu.d+0x17))


def check(cpu, pc, row, *, remaining=None, pending=True):
    expect = (pc & 65535, row["duration"] if remaining is None else remaining,
              int(row["flags"], 16), int(row["pose"], 16) | (128 if pending else 0))
    if state(cpu) != expect:
        raise ValueError(f"State mismatch at {asm.label(pc)}")
    if (cpu.s, cpu.p, cpu.d) != (0x2FF, 0xF1, 0xC00):
        raise ValueError("Unexpected stack, flags or direct page")


def select(cpu, report, table, group, index):
    p = PROFILES[report["game"]]
    cpu.put(cpu.d+0x16, int(group, 16))
    cpu.a = 0xDE00 | index
    cpu.run(p.select)
    pc = table["entries"][index]
    check(cpu, snes(pc), report["frames"][pc])
    if cpu.db != (0x86 if report["game"] == "X1" else 6):
        raise ValueError("Selector failed to restore DB")


def advance(cpu, report, label, *, complete=False, consume=False):
    """Seed one exact row and tick it. At a boundary, inspect A before reading an unsafe address."""
    p = PROFILES[report["game"]]
    row = dict(report["frames"][label])
    pc = snes(label)
    cpu.put(cpu.d+0x14, pc, 2)
    flags = int(row["flags"], 16) & (128 if consume else 255)
    row["flags"] = f"{flags:02X}"
    cpu.put(cpu.d+0x0F, flags)
    cpu.put(cpu.d+0x17, int(row["pose"], 16))
    ticks = (row["duration"] or 256) if complete else 1
    cpu.put(cpu.d+0x13, ticks & 255)
    for remaining in range(ticks-1, 0, -1):
        cpu.run(p.advance)
        check(cpu, pc, row, remaining=remaining, pending=False)
    target = snes(row["target"])
    if "stop" in row:
        # The first instruction shared with the setter stores A at actor +14.
        stop = p.select+0x31
        cpu.run(p.advance, stop={stop})
        if cpu.pc != stop or cpu.a != (target & 65535) or cpu.db != p.root >> 16:
            raise ValueError(f"Unexpected unresolved destination at {label}")
        return
    cpu.run(p.advance)
    check(cpu, target, report["frames"][row["target"]])
    if cpu.db != (0x86 if report["game"] == "X1" else 6):
        raise ValueError("Clock failed to restore DB")


def replay(image, report):
    cpu = probe_context(report["game"], image)
    for table in report["directories"]:
        for group in table["groups"]:
            for index in range(len(table["entries"])):
                select(cpu, report, table, group, index)
    for address, row in report["frames"].items():
        advance(cpu, report, address, complete=True)
        if "stop" in row:
            cpu = probe_context(report["game"], image)
        else:
            advance(cpu, report, address, consume=True)


def assembly_edges(game, image, report):
    """Compare the same-group pose to independently bounded sprite lists.

    Do not treat an adjacent pointer or a group with no frame list as a live
    drawing request. The caller can still switch groups or suppress the draw.
    """
    import native_sprite_assemblies as sprites
    lists = sprites.catalogue(game, image)["frameLists"]
    owner = {}
    for row in lists:
        for i, address in enumerate(row["pointers"]):
            owner[snes(row["table"])+3*i] = (row["group"], i, address)
    within = 0
    beyond, absent = [], []
    for t in report["directories"]:
        poses, seen = {}, set()
        for selector, start in enumerate(t["entries"]):
            label = start
            while label not in seen:
                seen.add(label)
                r = report["frames"][label]
                poses.setdefault(int(r["pose"], 16), (selector, label))
                if "stop" in r:
                    break
                label = r["target"]
        for group in t["groups"]:
            index = int(group, 16)
            if index >= len(lists):
                absent.append(dict(group=group, table=t["table"], poses=len(poses)))
                continue
            data = lists[index]
            for pose, (selector, origin) in sorted(poses.items()):
                if pose < data["frames"]:
                    within += 1
                    continue
                pointer = snes(data["table"])+3*pose
                if pointer not in owner:
                    raise ValueError("Unresolved assembly crossing")
                foreign, i, address = owner[pointer]
                beyond.append(dict(group=group, selector=f"{selector:02X}", frame=origin, pose=f"{pose:02X}",
                                   extent=data["frames"], pointer=asm.label(pointer), owner=foreign,
                                   ownerPose=f"{i:02X}", address=address))
    return dict(inRange=within, otherLists=beyond, withoutList=absent)


def replay_crossings(image, report):
    import native_sprite_assemblies as sprites
    for row in report["assemblies"]["otherLists"]:
        for bit in (0, 128):
            sprites.probe(report["game"], image, int(row["group"], 16),
                          int(row["pose"], 16) | bit, snes(row["address"]))


def locate(report, image, pos):
    root = asm.offset(snes(report["root"]))
    if 0 <= pos-root < report["groups"]*3:
        i, j = divmod(pos-root, 3)
        group = f"{i:02X}"
        t, = [t for t in report["directories"] if group in t["groups"]]
        return dict(role="group pointer", group=group, table=t["table"], byte=j)
    matches = []
    for t in report["directories"]:
        delta = pos-int(t["fileOffset"], 16)
        if 0 <= delta < 2*len(t["entries"]):
            return dict(role="selector", groups=t["groups"], table=t["table"], selector=f"{delta//2:02X}",
                        byte=delta % 2, target=t["entries"][delta//2])
    for name, row in report["frames"].items():
        index = pos-asm.offset(snes(name))
        if 0 <= index < (5 if int(row["flags"], 16) & 128 else 3):
            role = ["duration", "events and branch", "pose", "relative low", "relative high"][index]
            matches.append(dict(role=role, entry=name, **row))
    if not matches:
        raise ValueError("Outside the script ranges")
    return dict(matches=matches)


def render_game(d):
    game = d["game"]
    p = PROFILES[game]
    lines = [
        f"# {game} timed actor scripts", "",
        f"Image `{d['romSha1']}`. [Annotated selector and countdown]"
        f"(../native-code/{game.lower()}/{p.review}.md). The group directory starts at "
        f"`{d['root']}`, file `{asm.offset(p.root):06X}`. "
        f"See the [JSON graph]({game.lower()}.json) for entry lists, row durations, event bits, "
        "pose IDs, links, prefix lengths and cycle periods. Numeric counts are decimal.", "",
        "| Routine | SNES | File |",
        "| --- | --- | --- |",
        f"| Select | `{d['selector']}` | `{asm.offset(p.select):06X}` |",
        f"| Advance | `{d['advance']}` | `{asm.offset(p.advance):06X}` |", "",
        "## Boundaries requiring caller evidence", "",
        "The CPU tests execute the countdown and address calculation up to the common store at "
        f"`{asm.label(p.select+0x31)}`. They stop before the successor read. An actor may have "
        "changed or retired by then. Tick counts start with the first decrement after selection.", "",
        "| Group | Table | Selector | Start | Ticks | Last row | Calculated target | Reason |",
        "| --- | --- | --- | --- | ---: | --- | --- | --- |",
    ]
    for row in d["unresolved"]:
        last = row["boundary"]
        lines.append(f"| `{', '.join(row['groups'])}` | `{row['table']}` | `{row['selector']}` | "
                     f"`{row['entry']}` | {row['ticks']} | `{last}` | `{d['frames'][last]['target']}` | "
                     f"{row['stop']} |")
    if game == "X1":
        lines.extend(["", "The displacement after AF:C8AC occupies AF:C8AF and AF:C8B0. The next "
                      "selector starts at AF:C8AF. The sum points one byte into that other entry. "
                      "Do not merge the two paths into a single linear script."])
    if game == "X2":
        lines.extend(["", "The duration at 2F:C111 is zero. Its countdown visits FFh on the first "
                      "advance and reloads zero on the 256th. The pointer returns to the same row. "
                      "Test the pending bit to distinguish a reload from the initial state."])
    lines += ["", "## Selector tables", "",
              "A group byte selects one three-byte pointer. Aliases share the same near-pointer table. "
              "Slots count two-byte words in its bounded interval. Ticks cover the path up to its "
              "first repeated row or its open boundary. A repeated initial row still has a full period.", "",
              "| Groups | Table | File | Slots | Starts | Min ticks | Max ticks |",
              "| --- | --- | --- | ---: | ---: | ---: | ---: |"]
    for t in d["directories"]:
        entries = t["entries"]
        ticks = [d["paths"][k]["ticks"] for k in entries]
        lines.append(f"| `{', '.join(t['groups'])}` | `{t['table']}` | `{t['fileOffset']}` | "
                     f"{len(entries)} | {len(set(entries))} | {min(ticks)} | {max(ticks)} |")
    lines.extend(["", "## Same-group poses beyond the local assembly list", "",
                  "The script-to-draw link below assumes the actor retains its group and pose until "
                  "the drawing call. Each example names one selector and row that supply that pose. "
                  "The isolated drawing probe verifies the pointer used at the original group. "
                  "Review the controller before classifying a slot as used at runtime.", "",
                  "| Group | Selector | Row | Pose | List size | Pointer read | Other group / pose | Record |",
                  "| --- | --- | --- | --- | ---: | --- | --- | --- |"])
    for r in d["assemblies"]["otherLists"]:
        lines.append(f"| `{r['group']}` | `{r['selector']}` | `{r['frame']}` | `{r['pose']}` | "
                     f"{r['extent']} | `{r['pointer']}` | `{r['owner']}/{r['ownerPose']}` | `{r['address']}` |")
    absent = d["assemblies"]["withoutList"]
    if absent:
        lines.extend(["", "No local assembly directory was established for the following groups. "
                      "The clock uses its own table. No draw probe is issued for these group bytes.", "",
                      ", ".join("`"+r["group"]+"`" for r in absent)])
    lines += ["", "## Unclaimed regions between reached structures", "",
              "The following intervals were skipped when building the receipts. Their purpose is unresolved.", "",
              "| Start | File | Bytes |", "| --- | --- | ---: |"]
    for gap in d["gaps"]:
        lines.append(f"| `{gap['start']}` | `{gap['fileOffset']}` | {gap['size']} |")
    return "\n".join(lines+[""])


def documents(reports):
    lines = [
        "# Timed actor scripts and relative branches", "",
        "The three games use a one-byte group, a one-byte selector and a countdown. A group "
        "addresses a directory of relative words. These select the scripts whose current pose "
        "can feed [pose transfers](../native-pose-programs/README.md) and the "
        "[sprite assembly readers](../native-sprite-assemblies/README.md). No frame images or "
        "tile data are included.", "",
        "| Game | Groups | Tables | Group and selector pairs | Row starts | Timed rows | "
        "Full countdown calls | Open paths | Verified bytes |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    files = {}
    for g, d in reports.items():
        k = g.lower()
        lines.append(f"| [{g}]({k}.md) | {d['groups']} | {len(d['directories'])} | {d['pairs']:,} | "
                     f"{len(d['paths']):,} | {len(d['frames']):,} | {d['ticks']:,} | "
                     f"{len(d['unresolved'])} | {d['bytesCovered']:,} |")
        files[k+".md"] = render_game(d)
        files[k+".json"] = json.dumps(d, indent=2)+"\n"
    lines += [
        "", "## Directory and clock contract", "",
        "The earliest group pointer ends the long-pointer array. Each selector table is bounded by "
        "the next table or the first known script start, whichever comes first. X3 has adjacent "
        "tables sharing later script space at 3F:CB64 and 3F:CC74, and again at 3F:D09E and 3F:D0E8. "
        "Slot counts are structural. Some groups share a whole directory. Unique row starts in the "
        "table above count distinct selector targets. Timed rows also include successors.", "",
        "The selector enters with a valid actor direct page and the selector in A low. PHP and PHB "
        "save status and DB. REP #30 widens the accumulator and index registers. Actor +16 selects "
        "the long pointer at three times the group. The selector is masked to eight bits before "
        "doubling. Its relative word adds to the table within the supplied bank. The result becomes "
        "actor +14 as a 16-bit word. Loading a row writes duration to +13, flags to +0F and the "
        "image with pending bit set to +17. PLB and PLP restore DB and status before RTL.", "",
        "The advance routine saves status and DB, forces M8 and X8 and decrements +13 first. A nonzero "
        "result leaves the pointer, flags and current image unchanged. At zero it uses a fixed script "
        "bank, AFh, 2Fh or 3Fh, with a 16-bit accumulator. The next address is three bytes past the "
        "current row. If bit seven of +0F is set, add the word stored there to that address. Lower "
        "event bits can be consumed without changing this branch. A zero duration takes 256 calls. "
        "Ticks here count visits to the routine, independent of pauses, culling or controller resets.", "",
        "## Frame list boundaries", "",
        "| Game | Distinct in-list group and pose pairs | Pairs using a different list | "
        "Clock groups without a bounded sprite list |",
        "| --- | ---: | ---: | ---: |",
    ]
    for g, d in reports.items():
        r = d["assemblies"]
        lines.append(f"| {g} | {r['inRange']:,} | {len(r['otherLists'])} | {len(r['withoutList'])} |")
    lines += [
        "", "The controlled draw probes leave the group unchanged. All listed crossovers use a "
        "pointer in another bounded list, with both values of the pending bit. The actual actor can "
        "change +16 or +17, suppress drawing or never invoke that selector. No automatic reassignment "
        "of a sprite or activation of an idle actor follows from this inventory.", "",
        "## XSharp comparison", "",
        "`NativeSpriteAnimation` in XSharpShared agrees on the projected address, remaining duration, "
        "flags and masked frame for every stepped path. It exposes a seven-bit image. The 65C816 also "
        "sets bit seven as a request to the graphics code. The graph records that separate side effect "
        "in the CPU checks. No rendering or elapsed frame count is inferred.", "",
        "`EnemyExtractor/NativeAnimationExtractor.cs` accepts at most 128 selectors in one extraction. "
        "Five X2 groups use the 133-word table at 2F:A222. Six X3 groups use the 136-word tables "
        "at 3F:CB64 and 3F:CC74. The CPU selector handles all these offsets. The .NET test verifies "
        "the argument rejection on these eleven complete requests and compares every entry on the "
        "other fully bounded groups. One group per game with an open path is excluded from that "
        "extractor comparison. A separate step-by-step check stops at the last verified row.", "",
        "## Reproduction", "",
        "Run `python -B tools/parity/native_animation_graph.py` to verify the documents. Add "
        "`--execute-all` for all selector pairs, a full countdown for every distinct row, "
        "a second step with event bits cleared at each resolved transition, and the assembly "
        "crossovers. Add `--compare-managed` to include the actual C# implementations via a "
        "temporary .NET 9 project. Use `--write` to refresh. Only the smaller regression suite "
        "contributes to the [isolated execution ledger](../cloud-reviews/execution.md).", "",
    ]
    files["README.md"] = "\n".join(lines)
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--execute-all", action="store_true", help="Execute all selectors and timed transitions")
    parser.add_argument("--compare-managed", action="store_true", help="Include .NET 9 reader and clock checks")
    parser.add_argument("--write", action="store_true", help="Regenerate the graphs and reports")
    args = parser.parse_args()
    images = {g: asm.load_game(g) for g in PROFILES}
    reports = {g: catalogue(g, image) for g, image in images.items()}
    if args.execute_all or args.compare_managed:
        for game, d in reports.items():
            replay(images[game], d)
            replay_crossings(images[game], d)
    if args.compare_managed:
        from native_animation_comparison import compare
        for counts in compare(reports):
            print(counts)
    asm.verify(documents(reports), DEST, args.write)
    print("Verified timed script directories and transition edges in all three USA images.")


if __name__ == "__main__":
    main()
