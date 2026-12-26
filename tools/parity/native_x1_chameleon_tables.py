"""Trace X1 Sting Chameleon data consumers and the CPU side of the BG2 transfer."""
import argparse
from copy import deepcopy
from functools import lru_cache
from hashlib import sha1
import json

import annotated_routines as asm
import native_animation_graph as animation
import native_placements as placements
import native_x1_stage_composition as layers
from native_probe import Probe
import test_x1_boss_victory as boss
import test_x1_stage_admission as entry
from test_x1_bank83_riders import level
from test_x1_bee_capacity import Reads


DEST = asm.ROOT / "docs/parity/native-x1-chameleon-tables"
B, W = boss.B, boss.W
MARKERS = {2: (74, 0x858A03, 8144), 11: (23, 0x85A36D, 976)}
STOP = (*entry.STOP, 0x849D07, 0x81816B, 0x8087A2)
CHANNEL = (0x42, 0x0F, 0x0AD2, 0x86)
SHAPES, BODY, TERRAIN, GROUND, AIM, WAVE = 0x86C71F, 0x86C751, 0x86C771, 0x86C77B, 0x86C79F, 0x86C7AF


def _require(test, reason):
    if not test:
        raise ValueError(reason)


def _range(image, kind, start, end):
    return dict(kind=kind, fileOffset=f"{asm.offset(start):06X}", **asm.receipt(image, start, end-start))


def _verify_image(image):
    _require(sha1(image).hexdigest() == asm.REVISIONS["X1"], "Unrecognized X1 revision")


@lru_cache(maxsize=2)
def _initial(image, stage):
    _verify_image(image)
    index, address, x = MARKERS[stage]
    rows = placements.decode_directory(image, placements.DIRECTORIES["X1"])[stage][2]
    row = rows[index]
    _require((row.address, row.kind, row.selector, row.parameter, row.x, row.y) ==
             (address, 3, 10, 0, x, 320), "Unexpected Chameleon marker")
    p = level(image, stage)
    p.put(0xBC8, 0xA552, 2)
    p.put(0xC32, 0)
    p.put(0xBA6, 0x1234, 2)
    p.run(0x80DB70, limit=4000)
    p.run(0x80DB87, limit=30000)
    p.run(0x80E60D, limit=2000)
    claims = entry._right(p, rows, (row.column-8)*32, 256, x-152)
    _require(claims == [(index, B)], "Marker did not acquire the first actor slot")
    # Sample a fixed interior camera after the crossing. Only the indexed
    # boss slot runs. There is no player tick or intervening room stream.
    layers._camera(p, x-208, 256, x-152)
    p.put(0xBB0, 399, 2)
    p.put(0x1F26, 0)
    return p


def start(image, stage):
    return deepcopy(_initial(image, stage))


def _header(p, phase):
    """Validate the source list after the ROM display routine has copied it."""
    phases = []
    for k in range(7):
        addr = 0xAD2 + 3*k
        _require(p.byte(addr) == 0xA0, "Missing 32-line indirect header")
        phases.append(p.word(addr+1))
    _require(p.byte(0xAD2+21) == 0, "Missing terminator")
    _require(phases == [0xC7AF+2*phase]*7, "Unmatched indirect address")
    return 0x860000 | phases[0]


def _publish(p, phase):
    layers._publish(p)
    _require(layers._port(p, 0x420C) == [128] and layers._channels(p) == {7: CHANNEL},
             "Unexpected channel, port, bank or table")
    return _header(p, phase)


def admission(image, stage):
    """Return distinct CPU observations and requested address spans for one room."""
    p = start(image, stage)
    changes, fills, seen, phases, terrain, contacts = [], [], set(), [], {}, []
    previous = None
    for t in range(1, 534):
        with Reads(p, TERRAIN, GROUND) as probes:
            boss._scan(p, t, stop=STOP)
        _require(p.pc == 0x80D50F and 0x88853E in p.trace, "Unexpected boss return")
        for op, addr in probes:
            terrain.setdefault(addr, set()).add(op)
        state = p.byte(B+1), p.byte(B+2)
        if state != previous:
            previous = state
            changes.append(dict(visit=t, phase=state[0], step=state[1], timer=p.byte(B+52),
                                y=p.word(B+8), hp=p.byte(B+39) & 127))
        if 0x8886C6 in p.trace:
            fills.append(t)
        if 0x849B43 in p.trace:
            contacts.append(t)
        if 0x888D2F in p.trace:
            phase = p.byte(B+54)
            phases.append((t, phase))
            _require(t >= 60 and phase == (t-59) % 32, "Unexpected scroll phase")
            _require(p.word(0xB38) == 0xC7AF+2*phase, "Missing write beyond the terminator")
            if t < 92 or t in (240, 531):
                seen.add(_publish(p, phase))
        elif t == 532:
            _require(_publish(p, 24) == 0x86C7DF, "Final phase did not persist on first combat tick")
    _require([t for t, _ in phases] == list(range(60, 532)), "Missing distortion update")
    _require(seen == set(range(WAVE, WAVE+64, 2)), "Not all scroll starts were published")
    _require(contacts == [532, 533], "Early or missing weapon scan")
    _require(set(terrain) == set(range(TERRAIN+5, GROUND)), "Unexpected terrain footprint")
    _require(fills == list(range(452, 515, 2)), "Unexpected countdown during health fill")
    index, pc, x = MARKERS[stage]
    return dict(stage=f"{stage:02X}", marker=index, address=asm.label(pc), fileOffset=f"{asm.offset(pc):06X}",
                x=x, y=320, camera=[x-208, 256], player=[x-152, 399], layerY=p.word(0x1E90),
                changes=changes, firstHP=fills[0], lastHP=fills[-1], firstScan=contacts[0],
                updates=len(phases), publishedStarts=[asm.label(a) for a in sorted(seen)],
                terrainReaders={asm.label(a): sorted(asm.label(pc) for pc in readers)
                                for a, readers in sorted(terrain.items())})


def _actor(image, face=0):
    p = Probe(image, d=B, db=0x86)
    for offset, value in ((0, 1), (1, 4), (14, 0x81), (17, face), (22, 0x23), (38, 6), (39, 32)):
        p.put(B+offset, value)
    p.put(B+5, 128, 2)
    p.put(B+8, 112, 2)
    p.put(0xBCF, 16)
    return p


def _poses(image):
    """Select the 22 group-$23 programs and tick through each first cycle in the ROM."""
    groups, tables = animation.directory(image, animation.PROFILES["X1"].root)
    table = groups[0x23]
    _require(table == 0xAFB44B and len(tables[table]) == 22, "Unexpected script directory")
    first = {}
    for selector, address in enumerate(tables[table]):
        p = _actor(image)
        p.a = selector
        p.run(0x848F07)
        _require(p.word(B+20) == address & 65535, "Incorrect initial animation pointer")
        visited = set()
        while p.word(B+20) not in visited:
            ptr = p.word(B+20)
            _require(0xB477 <= ptr <= 0xB638 and len(visited) < 64, "Unexpected animation successor")
            visited.add(ptr)
            pose = p.byte(B+23) & 127
            if pose not in first:
                first[pose] = (selector, deepcopy(p))
            for _ in range(p.byte(B+19) or 256):
                p.run(0x848EEA)
    _require(set(first) == set(range(50)), "Missing or unexpected pose")
    return first


def _rectangle(log, addr):
    expected = [(0x849C4E, addr+2), (0x849C59, addr+3), (0x849C80, addr), (0x849C80, addr+1),
                (0x849CCE, addr+1), (0x849CCE, addr+2)]
    _require(log == expected, "Missing or partial comparison at " + asm.label(addr))


def _body_case(base, pose, face, pending):
    p = deepcopy(base)
    p.put(B+17, face)
    if not pending:
        p.put(B+23, pose)
    _require(p.byte(B+23) == (pose | (128 if pending else 0)), "Unexpected marker state")
    # Stand a common pellet on the same horizontal band as the body. Its
    # Y deliberately misses so the comparator reaches both axes without
    # a response path changing the contact record.
    dx = -8 if pose == 12 else 8 if pose in (13, 14) else 0
    p.put(0xC32, 1)
    p.put(W, 1)
    p.put(W+5, 128-dx if face else 128+dx, 2)
    p.put(W+8, 196, 2)
    p.put(W+32, 0xBE1D, 2)
    with Reads(p, SHAPES, TERRAIN) as log:
        p.run(0x88871A, stop=(0x8280B4, *STOP), limit=3000)
    _require(p.pc == 0x8280B4 and 0x849B6A not in p.trace and p.s == 0x1FF, "Unexpected contact response")
    _require(log[:1] == [(0x88871F, SHAPES+pose)], "Unexpected shape read")
    box = 0x860000 | p.word(B+32)
    _require(box == BODY+4*p.byte(SHAPES+pose) and box < TERRAIN, "Unexpected shape pointer")
    _rectangle(log[1:], box)
    return box


def body(image):
    poses = _poses(image)
    rows, bases = [], set()
    for pose, (sel, state) in sorted(poses.items()):
        ptrs = {_body_case(state, pose, face, pending) for face in (0, 64) for pending in (False, True)}
        _require(len(ptrs) == 1, "Pose marker or facing changed descriptor selection")
        base = ptrs.pop()
        bases.add(base)
        rows.append(dict(pose=pose, selector=sel, scriptRow=asm.label(0xAF0000 | state.word(B+20)),
                         read=asm.label(SHAPES+pose), descriptor=asm.label(base)))
    _require(bases == set(range(BODY, TERRAIN, 4)), "Not all eight body rectangles reached the comparator")
    return rows


def tongue(image, direction, face):
    """Invoke the action through the last positive marker with a controlled aim."""
    _require(direction in range(5) and face in (0, 64), "Unexpected direction or face")
    p = _actor(image, face)
    dx = (46, 30, 45, 56, 60)[direction]
    p.put(B+2, 10)
    p.put(B+47, int(direction != 0))
    p.put(B+57, direction)
    p.put(0xBC8, 0xA552, 2)
    p.put(0xBAD, 128+dx if face else 128-dx, 2)
    p.put(0xBB0, 208, 2)
    p.put(0xBB6, 0x81)
    rows = []
    for t in range(1, 22 if not direction else 15):
        with Reads(p, GROUND, AIM) as log:
            p.run(0x888BCF, stop=STOP, limit=5000)
        _require(p.pc not in STOP and p.s == 0x1FF, "Unexpected tongue contact return")
        marker = p.byte(B+15)
        if not marker:
            _require(not log, "Unexpected contact outside a marker")
            continue
        _require(marker < 128, "Premature end of the contact cycle")
        addr = 0x860000 | p.word(B+32)
        expected = GROUND + (4*marker if direction else 0)
        _require(addr == expected and addr < AIM, "Wrong tongue pointer")
        _rectangle(log, addr)
        rows.append(dict(visit=t, marker=marker, descriptor=asm.label(addr)))
    return rows


def report(image):
    _verify_image(image)
    rooms = [admission(image, stage) for stage in MARKERS]
    poses = body(image)
    probes, consumed = [], set()
    for d in range(5):
        one, two = (tongue(image, d, face) for face in (0, 64))
        _require(one == two, "Mirroring altered the active marker")
        probes.append(dict(aim=d, selector=11+d if d else 7, rows=one))
        consumed.update(r["descriptor"] for r in one)
    _require(consumed == {asm.label(a) for a in range(GROUND, AIM, 4)}, "Incomplete tongue coverage")
    spans = [_range(image, "poseSelector", SHAPES, BODY), _range(image, "body", BODY, TERRAIN),
             _range(image, "terrain", TERRAIN+5, GROUND), _range(image, "tongue", GROUND, AIM)]
    # Keep the predicted HDMA reads separate from the spans credited by
    # audit_research_symbols. No coprocessor reads are synthesized by Probe.
    wave = [_range(image, "indirectRequest", WAVE, WAVE+126)]
    return dict(game="X1", romSha1=asm.REVISIONS["X1"], ranges=spans, hdmaRanges=wave,
                cpuBytes=sum(s["length"] for s in spans), rooms=rooms, poses=poses, tongue=probes)


def documents(data):
    text = [
        "# X1 Sting Chameleon data consumers", "",
        f"X1 USA 1.0, SHA-1 `{data['romSha1']}`. The controlled runs start at the camera scanner with the "
        "original placement and foreground. They hold the player and camera fixed inside the room, set "
        "`$1F26=0` and use one-based boss visits as the low-byte clock. There is no input replay or PPU simulation.",
        "",
        "## Entrance and the first weapon check", "",
        "| Stage | Marker | Address | File | Camera | Player | $1E90 | HDMA updates | First scan |",
        "| --- | ---: | --- | --- | --- | --- | --- | ---: | ---: |",
    ]
    for r in data["rooms"]:
        text.append(f"| `{r['stage']}` | {r['marker']} | `{r['address']}` | `{r['fileOffset']}` | "
                    f"{tuple(r['camera'])} | {tuple(r['player'])} | `${r['layerY']:04X}` | "
                    f"{r['updates']} | {r['firstScan']} |")
    text += [
        "",
        "Both entrances use slot `$0E68`. The first decrement occurs on admission. The requested player lock "
        "is released on visit 531 when the new delay of 30 becomes 29. The next call selects a contact "
        "descriptor after the action step. The [boss handoff test](../../../tools/parity/test_x1_boss_victory.py) "
        "also reaches that first check under a different fixed camera.", "",
        "| Visit | Main / step | Timer | Y | HP | Change |",
        "| ---: | --- | ---: | ---: | ---: | --- |",
    ]
    labels = ("Admission", "Hover", "Descend", "Appear", "Fall", "Landing", "Pose", "Health fill",
              "Resume pose", "Combat")
    a, b = data["rooms"]
    _require(a["changes"] == b["changes"] and len(a["changes"]) == len(labels), "Room clocks differ")
    for r, label in zip(a["changes"], labels):
        text.append(f"| {r['visit']} | `{r['phase']:02X}/{r['step']:02X}` | {r['timer']} | {r['y']} | "
                    f"{r['hp']} | {label} |")
    text += [
        "",
        "The pose pauses at marker 1 on visit 451. HP advances on odd **local** fill counts, "
        "beginning on visit 452 and reaching 32 on visit 514. The marker then runs to completion on 530.",
        "",
        "## CPU reads", "",
        "| Source | File | Bytes | Evidence |",
        "| --- | --- | ---: | --- |",
    ]
    reasons = {
        "poseSelector": "All 50 pose codes at $88:871F, pending bit set and cleared",
        "body": "Eight rectangles selected by $88:872A and fetched by $84:9C0E",
        "terrain": "Five bytes consumed from the falling and moving actor’s terrain descriptor",
        "tongue": "Ground and eight airborne marker rectangles passed to $84:9B03",
    }
    for r in data["ranges"]:
        text.append(f"| `{r['address']}` | `{r['fileOffset']}` | {r['length']} | {reasons[r['kind']]} |")
    text += [
        "",
        f"These {data['cpuBytes']} bytes overlap other investigations. The [contact receipts]"
        "(../native-x1-contact-boxes/README.md) already document the first body and ground contact records, "
        "plus the separate aiming probes. Count each physical offset only once. The pointer `$86:C771` "
        "does not establish a read of its first five bytes. Only `$86:C776..C77A` entered the terrain receipts.",
        "",
        "The test selects all 22 scripts in group `$23` through `$84:8F07` and advances each through its "
        "first cycle. It enters the visible body check at `$88:871A` once per orientation and marker state "
        "for each distinct pose. A positioned weapon passes the horizontal comparison and misses vertically. "
        "This establishes the lookup and full descriptor fetch, without assuming all poses are naturally "
        "exposed to weapon damage. `XSharp.Tests/X1ChameleonAtlasTests.cs` already compares the numeric "
        "arrays. The [machine-readable observations](x1.json) link each first script row to its CPU reads.",
        "",
        "The tongue test starts with an explicit aim and an off-target player. The first call selects the "
        "animation. Ground selector 7 tests marker 1 on calls 18–21. Air selectors 12–15 test their "
        "odd marker on calls 9–10 and the next even marker on calls 11–14. The two orientations use the same "
        "descriptor addresses. The separate aim selector at `$88:8E4F` runs before an airborne attack.",
        "",
        "## Published BG2 scroll requests", "",
        "The publisher at `$80:83D9` writes channel 7 with mode `$42`, port `$210F`, table "
        "`$00:0AD2` and indirect bank `$86`. The first 32 consecutive publications exercise every phase. "
        "Seven headers each specify 32 lines and restart at the same pointer. Phase zero starts at "
        "`$86:C7AF`, phase 31 at `$86:C7ED`. The terminator at `$0B37` precedes an extra pointer write. "
        "Only the seven preceding headers request reads. Visit 532 retains phase 24 from visit 531.",
        "",
        "Under normal transfer semantics the union of those requests spans 63 words, "
        "`$86:C7AF..C82C`. The final word of a nominal 64-word table is outside every request. "
        "These 126 bytes are stored under `hdmaRanges` separately from the audited CPU ranges. "
        "No running device was observed fetching them. The display effect, scanline timing and contention "
        "remain open. A separate artificial pressure test fills all seven descriptors. The search then "
        "uses `$0AD2` as an eighth slot. The publisher overwrites this temporary record with table data.",
        "",
        "## Reproduction", "",
        "Use the approved image via `XSHARP_TEST_ROM_X1`.", "",
        "```sh",
        "python -B tools/parity/native_x1_chameleon_tables.py --write",
        "python -B tools/parity/native_x1_chameleon_tables.py",
        "python -B -m unittest discover -s tools/parity -p test_x1_chameleon_tables.py",
        "```", "",
    ]
    return {"README.md": "\n".join(text), "x1.json": json.dumps(data, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Refresh the table report and its CPU receipts")
    args = parser.parse_args()
    data = report(asm.load_game("X1"))
    asm.verify(documents(data), DEST, args.write)
    print(f"Verified {data['cpuBytes']} bytes of CPU reads and {len(data['poses'])} pose codes.")


if __name__ == "__main__":
    main()
