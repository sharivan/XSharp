"""P04. Distinguish current state from old task-stack words on X3 USA Catfish."""
import argparse
import csv
import json
from pathlib import Path

import annotated_routines as asm
import linux_field_interrupts as live
from linux_movie_audit import require
from native_x3_poll_clock import Phase, beam, held

CASES = ("CB", "CC")
BOOK = live.DEST.parent / "x23-movies/task-boundaries.csv"
DEST = live.DEST / "p04-catfish-interrupts"
VECTOR, RTI, MAIN, ACK = 0x7E2000, 0x7E2042, 0x9987, 0x812E
# Stack pointer on entry to the NMI body, four bytes below the interrupted S.
BETWEEN = {
    0x038F2C: "Before testing the final queue",
    0x038F67: "Testing the draw byte of $0AE8",
    0x038F6C: "About to submit $0AE8",
}
DIRECTORY = (0x038FB7, 0x038FBD)
NEXT_INDEX = 0x038F19


def previous(case):
    name = Path(live.MOVIES[case][1]).stem
    with BOOK.open(encoding="utf-8", newline="") as stream:
        return {int(t["sample"])+1: t for t in csv.DictReader(stream) if t["movie"] == name}


def calibration(points):
    require([e["pc"] for e in points] == [VECTOR, RTI, MAIN, 0x9C54], "Missing initial task callbacks")
    first = points[0]
    require(first["v"] == 225 and first["h"] < 100 and
            all(t["frame"] == first["frame"] for t in points), "Expected the first displayed task")
    candidates = [Phase(first["frame"], first["cycles"]-4*first["h"]-half, odd)
                  for half in (0, 2) for odd in (False, True)]
    valid = [c for c in candidates if all(c.matches(e) for e in points)]
    require(len(valid) == 1, "Counter cannot distinguish field parity and phase")
    return valid[0]


def word(memory, address):
    require(0 <= address < len(memory)-1, "Not a complete word")
    return int.from_bytes(memory[address:address+2], "little")


def widths(status):
    return 8 if status & 0x20 else 16, 8 if status & 0x10 else 16


def inside_stack(after_vector, address, length=2):
    """Only the interrupted task stack. The four bytes just pushed belong to the interrupt."""
    return 0 < length and after_vector+4 < address and address+length <= 0x140


def owner(nmi, before, old, image):
    pc, x, y, p = (nmi[k] for k in ("stacked", "x", "y", "status"))
    prior = int(old["slot"], 16)
    require(nmi["sp"] in (0x12B, 0x12D, 0x12F) and x < 0x1FE0, "Unexpected list context")
    inner = inside_stack(nmi["sp"], 0x132)
    require(inside_stack(nmi["sp"], 0x134) and word(before, 0x134) == int(old["callerReturn"], 16)
            and word(before, 0x132) == int(old["emitReturn"], 16), "Different list stack")
    extra = {}
    if pc == NEXT_INDEX:
        index = before[0xE]
        count = before[0xEC]
        require(0 < index < count <= 32 and nmi["a"] == index and p & 0x83 == 0x80 and
                word(before, 0x800+2*index) == prior and word(before, 0x800+2*(index-1)) == x,
                "Queue test has not selected the next slot")
        extra.update(index=index, count=count)
    elif pc in DIRECTORY:
        group = before[prior+0x16]
        require(nmi["sp"] == 0x12B and inside_stack(nmi["sp"], 0x130) and
                word(before, 0x130) == prior and x == 3*group, "Different saved slot or group")
        index = 0 if pc == DIRECTORY[0] else 2
        require(nmi["a"] == word(asm.read(image, 0x0D8000+x+index, 2), 0), "Wrong directory load")
        extra.update(group=group)
    elif pc == 0x038F2C:
        # Queue 4 is finished. $0E has already been cleared for queue 5.
        count = before[0xEC]
        require(0 < count <= 32 and word(before, 0x800+2*(count-1)) == x and before[0xED] == 0
                and not before[0xE] and word(before, 0x800) == prior, "Unexpected queue transition")
    elif pc in (0x038F67, 0x038F6C):
        require(before[0xAE8] and before[0xAF6] and before[0xB28] and before[0xB36]
                and prior == 0xB28 and x == (prior if pc == 0x038F67 else 0xAE8)
                and not p & 2, "Different fixed-slot selection")
    else:
        require(x == prior and widths(p)[1] == 16, "Different active emitter")
    require(inner == (pc not in BETWEEN and pc != NEXT_INDEX), "Stale emitter return classified as live")
    a = nmi["a"]
    if pc in (0x038F9C, 0x038FA1):
        require(a == word(before, x+(5 if pc == 0x038F9C else 8)), "Different integer position")
    elif pc == 0x038F95:
        require(a & 255 == before[x+0x18], "Different attribute byte")
    elif pc in (0x038FCD, 0x038FDC):
        # Resolve only the pointer directory. No pointed-to graphics are read.
        group, selector = before[x+0x16], before[x+0x17] & 0x7F
        table = int.from_bytes(asm.read(image, 0x0D8000+group*3, 3), "little")
        target = asm.read(image, table+selector*3, 3)
        require(a == word(target, int(pc == 0x038FDC)), "Different pointer word")
        if pc == 0x038FCD:
            require(y == selector*3, "Expected the pointer index before restoring Y")
    return dict(old=prior, live=inner, id=before[(prior if pc in DIRECTORY else x)+10], **extra)


def inspect_boundary(blocks, i, old, image, before, anchor):
    block = blocks[i]
    nmi = live.single(block, i, VECTOR)
    rti = live.single(block, i, RTI)
    pc, post = nmi["stacked"], nmi["post"]
    require(nmi["d"] == 0 and nmi["db"] == 6 and post == 255*int(old["nextHeld"]) and
            nmi["sp"] == rti["sp"], "Wrong direct page, bank, post or return frame")
    op = asm.decode(image, pc, *widths(nmi["status"]))
    record = dict(display=i, pc=pc, offset=asm.offset(pc), op=op.mnemonic+" "+op.operand,
                  **{k: nmi[k] for k in ("v", "h", "cycles", "post", "sp", "status", "x", "y", "meters")})
    record["rti"] = rti["cycles"]
    if not post:
        ack = live.single(blocks[i-1], i-1, ACK)
        require(pc == 0x8131 and live.elapsed(ack, nmi) == 126, "Different acknowledged interrupt")
        returns = live.at(block, i, pc)
        require(len(returns) == 2 and live.elapsed(rti, returns[0]) == 52 and
                [e["post"] for e in returns] == [255, 0], "Wrong first or second $8131 visit")
        return record
    require(before[0x9D1] == before[0x1F63] == 0 and before[0x9CE] == 255,
            "Expected an ordinary blocked post")
    require(rti["post"] == 255 and rti["cycles"] < live.single(block, i, ACK)["cycles"],
            "Missing late clear")
    x, _ = anchor.clock(nmi)
    accept = (nmi["v"]-225)*1324+x-40*int(x >= 578)-94
    require(x < 530 or x >= 578, "Ambiguous beam")
    origin = anchor.at(i)
    cost, retries = held(origin, accept)
    require(beam(origin, accept+cost-52)[2] == rti["cycles"], "Incorrect blocked handler duration")
    record.update(accepted=accept, cost=cost, retries=retries)
    if pc == 0x038DF0:
        require(old["path"] == "wram" and live.elapsed(live.single(block, i, 0x7E26F4), nmi) == 138
                and nmi["sp"] == 0x130, "Missing masked command return")
    elif pc == 0x817F:
        require(old["path"] == "yielded" and nmi["sp"] == 0x134 and nmi["task"] == 2 and
                nmi["wait"] == 1 and nmi["x"] == 0 and nmi["a"] == 0x138 and
                live.elapsed(rti, live.single(block, i, ACK)) == 1372, "Different suspended task")
    else:
        require(old["path"] in ("fixed", "list") and
                live.single(block, i, 0x038DEC)["cycles"] > rti["cycles"] and
                not live.at(blocks[i-1], i-1, 0x038DEC), "Different split list")
        record.update(owner(nmi, before, old, image))
    if pc in live.SITES["CB"]:
        target = next(e for e in block if e["pc"] == pc and e["cycles"] > rti["cycles"])
        require(target["p"] == nmi["status"] and target["sp"] == nmi["sp"]+4 and
                live.elapsed(rti, target) == 52, "Unmatched RTI frame")
    return record


def analyze(case, events, proof, memory, image):
    anchor = calibration(events[:4])
    require(all(anchor.matches(e) for e in events), "Beam drift")
    groups = {i: [] for i in live.selected(case)}
    for e in events:
        groups[e["frame"]].append(e)
    old = previous(case)
    output = []
    for i, block in groups.items():
        nmi = live.single(block, i, VECTOR)
        starts = live.at(block, i, MAIN)
        busy = bool(nmi["post"])
        require(len(starts) == int(not busy) and (not busy or i in old), "Unaccounted scheduler decision")
        before, after = memory[(i-1)*8192:i*8192], memory[i*8192:(i+1)*8192]
        for key, pos in (("passes", 0x9CB), ("logic", 0x9CC), ("nmi", 0x9CF)):
            require(nmi[key] == before[pos] and after[pos] == (before[pos]+int(key == "nmi" or not busy))%256,
                    f"Counter changed at {case} {i} {key}")
        if i in old:
            output.append(inspect_boundary(groups, i, old[i], image, before, anchor))
    require([e["display"] for e in output] == list(old), "Missing a registered decision")
    setup = [{k: e[k] for k in ("frame", "pc", "v", "h", "cycles")} for e in events[:4]]
    ref = live.reference(case)
    return dict(movie=ref["movie_sha256"], memory=ref["scene_sha256"], proof=proof,
                anchors=setup, decisions=output)


def verify(case, data, image=None):
    ref = live.reference(case)
    proof = data["proof"]
    require(data["movie"] == ref["movie_sha256"] and data["memory"] == ref["scene_sha256"],
            "Different input or memory trace")
    require((proof["samples"], proof["images"], proof["callbacks"]) ==
            (live.selected(case)[-1]+1, len(live.selected(case)), {"CB": 7272, "CC": 6549, "CF": 31377}[case]),
            "Incomplete paired trace")
    require(proof["domains"] == ["WRAM", "VRAM", "CGRAM", "OAM", "APURAM"] and
            len(proof["warnings"]) == 2 and
            all(len(proof[key]) == 64 and int(proof[key], 16) for key in ("module", "emulator")),
            "Incomplete playback evidence")
    origin = calibration(data["anchors"])
    registered = previous(case)
    require([e["display"] for e in data["decisions"]] == list(registered), "Incomplete decision table")
    for row in data["decisions"]:
        display, pc = row["display"], row["pc"]
        old = registered[display]
        event = dict(frame=display, **{k: row[k] for k in ("v", "h", "cycles")})
        require(row["offset"] == asm.offset(pc) and origin.matches(event), "Invalid ROM location or beam")
        require(0 <= row["status"] <= 255 and widths(row["status"])[1] ==
                (8 if pc in (0x8131, 0x817F, 0x038DF0) else 16), "Different index width")
        if image is not None:
            opcode = asm.decode(image, pc, *widths(row["status"]))
            require(row["op"] == opcode.mnemonic+" "+opcode.operand, "Saved instruction differs from ROM")
        require(row["post"] == int(old["nextHeld"])*255 and row["rti"] > row["cycles"],
                "Mislabelled post or RTI")
        if not row["post"]:
            require(pc == 0x8131 and old["path"] == "yielded" and row["sp"] == 0x134,
                    "Incorrect acknowledged control")
            continue
        start = origin.at(display)
        accepted = row["accepted"]
        duration, retries = held(start, accepted)
        require((duration, retries) == (row["cost"], row["retries"]) and
                beam(start, accepted+94)[2] == row["cycles"] and
                beam(start, accepted+duration-52)[2] == row["rti"], "Incorrect auto-read or RTI")
        if old["path"] == "wram":
            require(pc == 0x038DF0 and row["sp"] == 0x130 and row["x"] == 1,
                    "Unexpected command continuation")
        elif old["path"] == "yielded":
            require(pc == 0x817F and row["sp"] == 0x134 and row["x"] == 0 and
                    row["status"] == 0x14, "Unexpected task continuation")
        else:
            require(row["sp"] in (0x12B, 0x12D, 0x12F) and row["old"] == int(old["slot"], 16) and
                    row["live"] == inside_stack(row["sp"], 0x132) == (pc not in BETWEEN and pc != NEXT_INDEX),
                    "Wrong emitter attribution")
            if pc in DIRECTORY:
                require(row["sp"] == 0x12B and row["group"] in range(256) and
                        row["x"] == 3*row["group"] and row["id"] == int(old["id"], 16),
                        "Confused directory index with saved slot")
            elif pc == NEXT_INDEX:
                require((row["index"], row["count"], row["x"], row["old"]) == (1, 4, 0x1318, 0x1358)
                        and row["status"] & 0x83 == 0x80, "Incorrect queue branch")
            elif row["live"]:
                require(row["x"] == row["old"] and row["id"] == int(old["id"], 16),
                        "Different active emitter")
            else:
                require(row["x"] == {0x038F2C: 0xD98, 0x038F67: 0xB28, 0x038F6C: 0xAE8}[pc],
                        "Different retained X")


def render(receipt):
    require(receipt["schema"] == 1 and receipt["rom"] == live.audit.REVISIONS["X3"],
            "Wrong ROM revision")
    lines = []
    times = []
    for case in CASES:
        data = receipt[case]
        verify(case, data)
        title = {"CB": "Opening", "CC": "Climb"}[case]
        for row in data["decisions"]:
            pc = row["pc"]
            x = f"${row['x']:04X}"
            a, b = widths(row["status"])
            label = BETWEEN.get(pc)
            if not label:
                if pc == 0x038DF0:
                    label = "After command zero"
                elif pc == 0x8131:
                    label = "Post cleared"
                else:
                    label = f"Emitter ID ${row['id']:02X}"
            lines.append(f"| {title} | {row['display']} | ${row['offset']:06X} | "
                         f"${pc >> 16:02X}:{pc & 65535:04X} | `{row['op']}` | {a} / {b} "
                         f"| ${row['sp']:04X} | {x} | {label} |")
            if row["post"]:
                times.append(f"| {title} | {row['display']} | {row['v']} / {row['h']} "
                             f"| ${row['status']:02X} | ${row['y']:04X} | {row['accepted']:,} "
                             f"| {row['retries']} | {row['cost']:,} |")
    return f"""# P04 · Catfish interrupts on X3 USA

The [stack survey](../x23-movies/task-boundaries.csv) identifies 16
pending Catfish observations after player dispatch. Two new passes per
recording confirm **15 holds and one advance**. Three old return words
lie outside the live task stack. Use the interrupted S and PC before
interpreting a saved emitter address.

## Which slot is current

The survey names the earlier sample. The tables here name the following
display. S is observed at $7E:2000 after the CPU pushes bank, PC and P.
The interrupted task has S four bytes higher. In this part of the
[sprite builder](../native-code/x3/x3-shared-00dd55.md), $0134–0135
contains the caller's return. The inner return at $0132–0133 is active
only while both bytes remain above the interrupted S.

| Earlier → display | Earlier row | New observation |
| --- | --- | --- |
| Opening 880 → 881 | $8F22 and $0D18 | The $0800 list contains $0D18, $0D98. X retains the latter. $0E is already zero for the next list at $0840. Its count $ED is zero. |
| Climb 238 → 239 | $8F5E and $0B28 | X still holds $0B28. Z is clear after the draw-byte load from $0AF6, so the branch testing the next fixed slot falls through. |
| Climb 241 → 242 | $8F5E and $0B28 | X has changed to $0AE8. The JSR at $03:8F6C has yet to push $8F6E. |

At these three points S is $0133 before the interrupt, $012F after.
The old inner word occupies storage just reused by the interrupt
frame. The survey preserves the original bytes. Its slot column is a
candidate for these rows. At the nine other list or fixed-slot stops,
the live inner return, X and record ID agree with the earlier reading.

## Interrupted instructions

File offsets refer to the headerless USA image. M and X in the widths
column are operand sizes decoded from the stacked P before the saved
instruction runs. DBR is $06 and D is zero. X is a slot pointer only
on the appropriate list paths. At the command return it is the page
number. At the acknowledgement it is the scheduler offset.

| Recording | Display | File | Saved PC | Next instruction | Widths | S | X | Position |
| --- | ---: | --- | --- | --- | --- | --- | --- | --- |
{chr(10).join(lines)}

At 538 the accumulator contains the X coordinate about to be written
to $6220,Y. At 887 the analogous word comes from the Y position. The
writes at 884 and 237 use different portions of a 24-bit pointer.
The test checks the group byte at +$16, the low seven bits of +$17
and three-byte entries in the directory at $0D:8000. It reads the
pointer values only.

## Post and return timing

Each held NMI finds $09CE=FF. It increments $09CF and returns to a
late acknowledgement at $00:812E. No fresh $00:9987 starts on that
display and counters $09CB and $09CC hold. The 12 list cases finish
the existing list after RTI. At opening 878 and climb 155 and 161 the
command has already reached $7E:26F4, 138 master clocks before the
vector callback. All three have finished the automatic controller read.

The control at opening **833** enters with $09CE=00. The STZ at
$00:812E began 126 clocks before $7E:2000. After RTI the first $00:8131
sees a new post. Its second visit sees zero after the admitted task.
The live count of two visits is essential to distinguish the two uses.

V and H are the emulator's scanline and dot. Acceptance counts usable
CPU master clocks since V225 H0, excluding refresh. The last column
includes vector entry, handler and RTI, also excluding refresh. The
[P02 handler model](p02-frost-clock.md) takes the accepted phase and
predicts the controller retries and the $7E:2042 RTI clock in all 15
cases. The accepted phase here is measured. Predicting all interrupted
list PCs from the preceding scene remains open.

| Recording | Display | V / H | Saved P | Y | Acceptance | $4212 retries | Handler |
| --- | ---: | --- | --- | --- | ---: | ---: | ---: |
{chr(10).join(times)}

## Evidence and reproduction

Four muted BizHawk 2.11 Linux processes on Xvfb used the original core
BSNESv115+ and CX4, read-only movies and individual display advances
or normal playback. Opening matches 898 consecutive low-WRAM states,
7,272 callbacks and 49 image pairs. Climb matches 252 states, 6,549
callbacks and 42 image pairs. Low WRAM also matches each independent
registered trace. The recordings agree on image bytes, RGBA pixels
and the selected WRAM, VRAM, CGRAM, OAM and APURAM hashes. The
[receipt](p04-catfish-interrupts.json) includes the four phase anchors
and warning counts. Each process reported one Waterbox hash mismatch
and two X11 BadMatch messages. A separate Windows comparison is open.

Run `python3 -B tools/parity/native_x3_catfish_interrupts.py` for the
public checks. Supply `--private DIR --reference-dir ROOT` for the two
private pairs. DIR holds CB and CC, each containing `normal` and
`paused-a`. ROOT holds each registered movie subdirectory with
`scene-memory.bin`. With a fresh DIR, `--capture --emulator EXE
--movies FOLDER --rom SFC --cx4 FIRMWARE` records those pairs.
Only a verified private comparison can regenerate the report with
`--write`.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("private", "reference-dir", "emulator", "movies", "rom", "cx4"):
        parser.add_argument("--"+key, type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--timeout", type=int, default=1800)
    args = parser.parse_args()
    source, doc = (DEST.with_suffix(s) for s in (".json", ".md"))
    if args.private is None:
        require(not (args.reference_dir or args.capture or args.write), "Supply both private pairs")
        data = json.loads(source.read_bytes())
    else:
        base = args.private.resolve()
        require(not any((p/".git").exists() for p in (base, *base.parents)), "Use a private non-Git location")
        require(args.reference_dir is not None, "Supply the registered low-WRAM traces")
        if args.capture:
            require(args.movies and args.movies.is_dir() and all(p and p.is_file()
                    for p in (args.emulator, args.rom, args.cx4)), "Missing private inputs")
            base.mkdir(mode=0o700, parents=True, exist_ok=False)
        data = dict(schema=1, rom=live.audit.REVISIONS["X3"])
        for case in CASES:
            name = live.MOVIES[case][1]
            registered = args.reference_dir / Path(name).stem / "scene-memory.bin"
            root = base/case
            if args.capture:
                root.mkdir(mode=0o700)
                for mode in live.MODES:
                    live.collect(root/mode, case, mode, args.emulator, args.movies/name,
                                 args.rom, args.cx4, args.timeout)
            normal, stepped = (root/m for m in live.MODES)
            rows, proof = live.paired(case, normal, stepped, registered)
            image = (normal/"source.sfc").read_bytes()
            data[case] = analyze(case, rows, proof, registered.read_bytes(), image)
            verify(case, data[case], image)
    for path, text in ((source, json.dumps(data, indent=2)+"\n"), (doc, render(data))):
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        require(path.read_text(encoding="utf-8") == text, f"Stale {path.name}")
    print("Verified 15 Catfish holds and the acknowledged control.")


if __name__ == "__main__":
    main()
