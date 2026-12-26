"""Cross-check X2 CF-0 groups with the relocated table and reader in the X3 image."""
import argparse
from dataclasses import dataclass
from hashlib import sha1, sha256
import json

import annotated_routines as asm
from native_object_programs import intervals, snes, word
from native_probe import C, V, Probe


DEST = asm.ROOT/"docs/parity/native-linked-roles"


@dataclass(frozen=True)
class Profile:
    directory: int
    setter: int
    update: int
    review: str


PROFILES = {
    "X2": Profile(0x0885DD, 0x08C705, 0x08C6DB, "x2-shared-08c705"),
    "X3": Profile(0x02C73F, 0x04B9DC, 0x04B9B2, "x3-service-04b9b2"),
}


@dataclass(frozen=True)
class Role:
    entry: int
    command: int
    bit: int
    adjustment: int
    slots: int
    children: int


# Mode, command register, acknowledgement bit, base byte, branch table length and child count.
ROLES = {
    2: Role(0x079A68, 0x1F56, 4, 0, 10, 4),
    4: Role(0x079B8D, 0x1F57, 8, 4, 10, 4),
    6: Role(0x079CB5, 0x1F54, 1, 0, 12, 5),
    8: Role(0x079E01, 0x1F55, 2, 4, 12, 5),
    12: Role(0x07A20E, 0x1F59, 32, 4, 12, 2),
}


def walk_program(image, start, limit, final):
    cursor = start
    frames = []
    while cursor+3 <= limit:
        duration, count, tag = asm.read(image, cursor, 3)
        if not duration:
            break
        size = 3+8*count
        if not 1 <= count <= 5 or cursor+size+4 > limit:
            raise ValueError("Invalid number of linked rows or missing redirect")
        if frames and frames[-1]["rows"] != count:
            raise ValueError("A group changed link count within a cycle")
        rows = [asm.read(image, cursor+3+i*8, 8) for i in range(count)]
        frames.append(dict(address=asm.label(cursor), duration=duration, rows=count, tag=tag,
                           preserve=sum(row[1] == 255 for row in rows),
                           nonzeroAdjustment=sum(bool(row[2]) for row in rows)))
        cursor += size
    end = cursor+4
    if not frames or end > limit or not final and end != limit or word(image, cursor) != 0:
        raise ValueError("Bad loop delimiter")
    jump = word(image, cursor+2)
    if jump == 0 or (cursor+2+jump) & 65535 != start & 65535:
        raise ValueError("Loop does not return to its own first header")
    return dict(start=asm.label(start), fileOffset=f"{asm.offset(start):06X}", marker=asm.label(cursor),
                length=end-start, period=sum(r["duration"] for r in frames), groups=frames)


def direct_calls(image, pc):
    """Scan explicit JSL encodings, including the mirrored bank. Indirect calls remain open."""
    sites = []
    for target in (pc, pc ^ 0x800000):
        pattern = b"\x22"+target.to_bytes(3, "little")
        index = image.find(pattern)
        while index >= 0:
            if index % 32768 <= 32764:
                sites.append(asm.label(index//32768 << 16 | 32768 | index % 32768))
            index = image.find(pattern, index+1)
    return sorted(sites)


def catalogue(game, image):
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Unrecognized linked-role revision")
    p = PROFILES[game]
    base = p.directory+2
    if word(image, p.directory) != base & 65535:
        raise ValueError("Unexpected family zero base")
    count = word(image, base)//2
    if count != 38:
        raise ValueError("Check the family zero selector count")
    slots = [base+word(image, base+i*2) for i in range(count)]
    ordered = sorted(set(slots))
    limit = (base & 0xFF0000)+65536
    if len(ordered) != count or ordered[0] != base+2*count or ordered[-1] >= limit:
        raise ValueError("Unexpected family zero displacement")
    rows = {addr: walk_program(image, addr, end, addr == ordered[-1])
            for addr, end in zip(ordered, ordered[1:]+[limit])}
    length = ordered[-1]+rows[ordered[-1]]["length"]-base
    return dict(game=game, romSha1=asm.REVISIONS[game], directory=asm.label(p.directory), base=asm.label(base),
                bytes=length, sha256=sha256(asm.read(image, base, length)).hexdigest(),
                startCalls=direct_calls(image, p.setter), advanceCalls=direct_calls(image, p.update),
                programs=[rows[addr] for addr in slots], spans=intervals(image, [(p.directory, length+2)]))


def verify_pair(images, reports):
    p, q = PROFILES.values()
    left = asm.read(images["X2"], p.directory+2, reports["X2"]["bytes"])
    right = asm.read(images["X3"], q.directory+2, reports["X3"]["bytes"])
    if left != right or left in images["X1"]:
        raise ValueError("Check family zero identity and X1 cross-reference")
    code2 = asm.read(images["X2"], p.update, 214)
    code3 = asm.read(images["X3"], q.update, 214)
    if [i for i, pair in enumerate(zip(code2, code3)) if pair[0] != pair[1]] != [11, 68, 69, 70, 76]:
        raise ValueError("Unexpected differences in group readers")


def slot(i):
    return 0x1818+32*i


def controller(image, selector, shift=8, adjustment=0xFE):
    """Use separate scratch records. The list displacement need not start at zero."""
    c = Probe(image, db=6, d=0xD58, a=0xA500 | selector, p=C | V)
    c.put(c.d+0x10, shift)
    c.put(c.d+0x12, adjustment)
    c.put(c.d+0x17, 0xCC)
    for i in range(5):
        c.put(0x7FBE00+shift+i*2, slot(i), 2)
        c.put(slot(i)+0x17, 0xD0+i)
    return c


def advance(c, pc):
    initial = c.d, c.db, c.s, c.p
    c.run(pc, limit=1600)
    if (c.d, c.db, c.s, c.p) != initial:
        raise ValueError("Reader failed to restore its caller")


def check_group(c, group, kept):
    start, rows = snes(group["address"]), group["rows"]
    if (c.byte(c.d+0x13), c.word(c.d+0x14), c.byte(c.d+0x19)) != (
            group["duration"], (start+3+8*rows) & 65535, group["tag"]):
        raise ValueError("Header or next cursor mismatch")
    if c.word(12) != c.byte(c.d+0x10)+2*rows or c.word(0) != 0:
        raise ValueError("Bad address-list cursor or remaining count")
    for i in range(rows):
        source = start+3+8*i
        raw = asm.read(c.image, source, 8)
        child = slot(i)
        if raw[1] != 255:
            kept[i] = raw[1]
        actual = (c.byte(child+0x10), c.byte(child+0x17), c.byte(child+0x12), c.byte(child+0x11),
                  c.word(child+0x1A), c.word(child+0x1C), c.byte(child+0x19))
        expected = (raw[0], kept[i], (raw[2]+c.byte(c.d+0x12)) & 255, raw[3],
                    word(c.image, source+4), word(c.image, source+6), group["tag"])
        if actual != expected:
            raise ValueError(f"Child {i} differs at {asm.label(source)}")
    if any(slot(rows) <= addr & 65535 < slot(5) for addr, _ in c.writes):
        raise ValueError("Unexpected write beyond last link")


def cycle(image, report, selector):
    p = PROFILES[report["game"]]
    if not 0 <= selector < len(report["programs"]):
        raise ValueError("Unreviewed selector")
    rec = report["programs"][selector]
    groups = rec["groups"]
    c = controller(image, selector)
    kept = [0xD0+i for i in range(5)]
    advance(c, p.setter)
    check_group(c, groups[0], kept)
    matches = [None, None]
    ticks = 0
    for j, current in enumerate(groups):
        for count in range(current["duration"]-1, -1, -1):
            advance(c, p.update)
            ticks += 1
            if count:
                if c.byte(c.d+0x13) != count or any(slot(0) <= a & 65535 < slot(5) for a, _ in c.writes):
                    raise ValueError("Nonexpired timer rewrote a link")
            else:
                check_group(c, groups[(j+1) % len(groups)], kept)
            for k, mask in enumerate((255, 15)):
                if matches[k] is None and c.byte(c.d+0x13) == c.byte(c.d+0x19) & mask:
                    matches[k] = ticks
    if ticks != rec["period"]:
        raise ValueError("Cycle length mismatch")
    return matches


def dispatch(image, report, role, offset):
    """Enter an active X2 role and observe a complete period or the first acknowledgement."""
    if report["game"] != "X2" or role not in ROLES:
        raise ValueError("Only the X2 callers are established")
    r = ROLES[role]
    if offset & 1 or not 0 <= offset < 2*r.slots:
        raise ValueError("Unreviewed command offset")
    cpu = controller(image, 0, adjustment=r.adjustment)
    cpu.put(cpu.d+1, 2)
    cpu.put(cpu.d+11, role)
    cpu.put(cpu.d+12, 0xD18, 2)
    cpu.put(r.command, 0x80 | offset)
    # Stop before the later role-to-child translation. No owner motion or gameplay scheduler.
    cpu.run(r.entry, stop={0x08C8F6}, limit=3500)
    if cpu.pc != 0x08C8F6 or cpu.byte(r.command) != offset or cpu.byte(cpu.d+2) != offset:
        raise ValueError("Command consumption mismatch")
    if 0x08C705 not in cpu.trace:
        if 0x08C6DB in cpu.trace:
            raise ValueError("Unexpected wait instead of a new command")
        return None
    caller = cpu.trace[cpu.trace.index(0x08C705)-1]
    if asm.label(caller) not in report["startCalls"]:
        raise ValueError("Unlisted setter call site")
    position = cpu.word(cpu.d+0x14)-3-r.children*8
    indices = [i for i, row in enumerate(report["programs"]) if snes(row["start"]) & 65535 == position]
    index, = indices
    program = report["programs"][index]
    if program["groups"][0]["rows"] != r.children:
        raise ValueError("Wrong role size")
    row = dict(role=role, offset=offset, selector=index, call=asm.label(caller), bit=r.bit,
               refresh=0x08C861 in cpu.trace, acknowledgement=None)
    for tick in range(1, program["period"]+1):
        cpu.run(r.entry, stop={0x08C8F6}, limit=3500)
        site = cpu.trace[cpu.trace.index(0x08C6DB)-1]
        if asm.label(site) not in report["advanceCalls"]:
            raise ValueError("Unlisted update")
        wait = asm.label(site)
        if row.setdefault("wait", wait) != wait:
            raise ValueError("Role changed its completion test")
        mask = 15 if site == 0x079ED7 else 255
        row["mask"] = mask
        done = cpu.byte(cpu.d+0x13) == cpu.byte(cpu.d+0x19) & mask
        if cpu.byte(0x1F53) != (r.bit if done else 0):
            raise ValueError("Unexpected role acknowledgement")
        if done:
            if cpu.word(cpu.d+2) or cpu.byte(r.command):
                raise ValueError("The acknowledgement must clear the action and command")
            row["acknowledgement"] = tick
            break
    return row


def probe_roles(image, report):
    result = []
    for role, r in ROLES.items():
        for offset in range(0, r.slots*2, 2):
            record = dispatch(image, report, role, offset)
            if record is not None:
                result.append(record)
    if ({r["call"] for r in result} != set(report["startCalls"])
            or {r["wait"] for r in result} != set(report["advanceCalls"])):
        raise ValueError("Incomplete caller coverage")
    return result


def locate(report, image, position):
    start = asm.offset(snes(report["directory"]))
    rel = position-start
    if 0 <= rel < 2:
        return dict(kind="base", target=report["base"])
    if 2 <= rel < 2+2*len(report["programs"]):
        index = (rel-2)//2
        return dict(kind="displacement", selector=index, target=report["programs"][index]["start"])
    for i, prog in enumerate(report["programs"]):
        if not 0 <= position-int(prog["fileOffset"], 16) < prog["length"]:
            continue
        selected = dict(selector=i, period=prog["period"])
        marker = asm.offset(snes(prog["marker"]))
        if marker <= position:
            return dict(selected, kind="redirect" if position >= marker+2 else "delimiter")
        for j, group in enumerate(prog["groups"]):
            relative = position-asm.offset(snes(group["address"]))
            if 0 <= relative < 3:
                return dict(selected, group=j, kind=("duration", "rowCount", "tag")[relative])
            if 3 <= relative < 3+group["rows"]*8:
                row, field = divmod(relative-3, 8)
                return dict(selected, group=j, row=row,
                            kind=("child10", "conditional17", "adjusted12", "child11",
                                  "word1A", "word1A", "word1C", "word1C")[field])
    raise ValueError("Outside the reviewed family")


def paired(image):
    """Use the owner's $90 command in an isolated pair of real role scans."""
    c = Probe(image, db=6, d=0xD18)
    c.run(0x07970B)
    if c.word(0x1F54) != 0x9090 or c.byte(0x1F53):
        raise ValueError("The paired command was not issued")
    records = [(6, 0xD58), (8, 0xD98)]
    for i, (role, base) in enumerate(records):
        c.put(base+1, 2)
        c.put(base+11, role)
        c.put(base+12, 0xD18, 2)
        c.put(base+16, i*10)
        c.put(base+18, ROLES[role].adjustment)
        for j in range(5):
            c.put(0x7FBE00+i*10+j*2, slot(i*5+j), 2)
    for tick in range(112):
        for role, base in records:
            c.d = base
            c.run(ROLES[role].entry, stop={0x08C8F6}, limit=3500)
            if c.byte(0x1F53) != (0 if tick < 111 else 1 if role == 6 else 3):
                raise ValueError("Unexpected paired acknowledgement")
        c.d = 0xD18
        c.run(0x07970B)
        if c.word(c.d+2) != (0x100 if tick < 111 else 0x0C):
            raise ValueError("Unexpected owner state")
    return c


def documents(images, reports):
    """Verify CPU schedules before publishing or checking the paired report."""
    verify_pair(images, reports)
    files = {}
    rows = probe_roles(images["X2"], reports["X2"])
    roles = {record["selector"]: record for record in rows}
    files["commands.json"] = json.dumps(rows, indent=2)+"\n"
    left = reports["X2"]
    right = reports["X3"]
    lines = [
        "# Linked part schedules in X2 and X3", "",
        "In [X2 CF-0](../native-code/x2/x2-actor-0e.md), five roles consume 35 different selectors. "
        "The existing [command study](../native-code/x2/x2-shared-08c705.md) and "
        "[countdown study](../native-code/x2/x2-shared-08c6db.md) predict the timing. "
        "This check runs the original role branches and verifies when each acknowledgement occurs. "
        "An [X3 routine](../native-code/x3/x3-service-04b9b2.md) has the same local behavior under the "
        "supplied WRAM conditions. No direct JSL to its two entry points was found in either mirror. "
        "Its use in a live X3 scene is unknown.", "",
        "| Game | Family word | File | Base | Setter | Advance | Direct JSL encodings |",
        "| --- | --- | --- | --- | --- | --- | ---: |",
    ]
    for game, d in reports.items():
        p = PROFILES[game]
        files[game.lower()+".json"] = json.dumps(d, indent=2)+"\n"
        lines.append(f"| [{game}]({game.lower()}.json) | `{d['directory']}` | `{asm.offset(p.directory):06X}` | "
                     f"`{d['base']}` | `{asm.label(p.setter)}` | `{asm.label(p.update)}` | "
                     f"{len(d['startCalls'])} + {len(d['advanceCalls'])} |")
    parts = left["programs"]
    groups = [r for p in parts for r in p["groups"]]
    lines += [
        "", f"Each table has {left['bytes']:,} identical bytes after the near family word. "
        f"Their SHA-256 is `{left['sha256']}`. X1 lacks this exact contiguous byte string. "
        "The 214 reader bytes starting at each advance entry differ at five operands only, "
        "covering the two bank constants and three address bytes of the directory. "
        "The JSL counts are pattern searches. In X2 the CPU also reaches every reported call site.", "",
        "## Field layout and boundaries", "",
        f"The 38 near displacements are relative to the base. Program order differs from selector order. "
        f"The headers contain duration, row count and tag, each one byte. There are {len(groups)} headers "
        f"and {sum(r['rows'] for r in groups)} rows per image. A row occupies eight bytes. "
        "Its first byte goes to child +$10. Its second writes +$17 unless it equals $FF. The third adds "
        "controller +$12 modulo 256, targeting child +$12. The fourth writes child +$11. The final "
        "two words go to +$1A and +$1C. Each child also receives the header tag at +$19. "
        f"The preserve rule applies to {sum(r['preserve'] for r in groups)} rows. "
        f"{sum(r['nonzeroAdjustment'] for r in groups)} rows add a nonzero value.", "",
        "Each final zero duration has a padding byte, then a signed displacement relative to the "
        "address of the displacement itself. All 38 return to the first header of their own program. "
        "The code tests the zero duration, skips the padding and adds the word modulo 65536. "
        "The low WRAM links come from $7F:BE00 plus controller +$10, then advance by two per row.", "",
        "## Timing by selector", "",
        "The setter loads the first group immediately. Period counts subsequent advance calls through "
        "the first reload. Full and Low are the first advance on which the countdown equals the tag or "
        "its low nibble. A dash means no match over a complete cycle. The final column gives the "
        "observed X2 result from the [caller records](commands.json). It includes the high request bit "
        "in the command value. Signals specify the bit mask ORed into $1F53.", "",
        "| ID | X2 start | X3 start | Rows per group | Durations | Period | Full | Low | X2 role / command / signal / visit |",
        "| --- | --- | --- | ---: | --- | ---: | ---: | ---: | --- |",
    ]
    for i, (x2, x3) in enumerate(zip(parts, right["programs"])):
        results = [cycle(images[g], reports[g], i) for g in PROFILES]
        if results[0] != results[1]:
            raise ValueError("Reader mismatch")
        full, low = results[0]
        role = roles.get(i)
        result = "No known selection"
        if role:
            when = role["acknowledgement"]
            if when != (low if role["mask"] == 15 else full):
                raise ValueError("Caller diverged from the tested tag comparison")
            result = f"`{role['role']:02X} / {role['offset']+128:02X} / {role['bit']:02X}` / {when or '—'}"
        lengths = ", ".join(str(row["duration"]) for row in x2["groups"])
        lines.append(f"| `{i:02X}` | `{x2['start']}` | `{x3['start']}` | {x2['groups'][0]['rows']} | "
                     f"{lengths} | {x2['period']} | {full or '—'} | {low or '—'} | {result} |")
    paired(images["X2"])
    lines += [
        "", "## What to check in XSharp", "",
        "The X2 owner writes $90 to both command bytes at $07:970B. In the paired fixture role $06 "
        "uses selector $19, role $08 uses $1A and masks the tag. Neither bit arrives on visit 110. "
        "On visit 111 the first sets bit zero, the second adds bit one and the owner changes to action "
        "$0C. The role $06 alternatives $1C and $1E do not acknowledge before looping. Retain the "
        "ability to replace an in-flight command. The X2 boss module lacks an explicit $0E registration. "
        "Check the active role order and the [refresh routine](../native-code/x2/x2-shared-08c861.md) "
        "when adding coverage. The existence of the X3 bytes alone does not indicate an X3 actor.", "",
        "## Reproduction boundary", "",
        f"Run `python -B tools/parity/native_linked_roles.py` with all three pinned images. "
        "Add `--write` to refresh. Both readers execute "
        f"{sum(p['period'] for p in parts):,} advance calls per image, with a deliberately large "
        "adjustment to verify byte wrap. X2 also executes the 56 even command positions from active "
        "roles. They use preassigned, nonoverlapping test links and a stationary owner. The role probes "
        "stop before $08:C8F6 translates the group. The count omits actor scheduling, collision, "
        "slot allocation and room transitions. Neither probe establishes scene parity.", ""]
    files["README.md"] = "\n".join(lines)
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    images = {g: asm.load_game(g) for g in asm.REVISIONS}
    reports = {g: catalogue(g, images[g]) for g in PROFILES}
    asm.verify(documents(images, reports), DEST, args.write)
    print("Verified all linked-part cycles, role commands and the paired owner.")


if __name__ == "__main__":
    main()
