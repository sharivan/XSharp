"""B407. X2 USA. Resolve order for the projection of Sigma and the two appearances of Zero."""

from collections import Counter
from dataclasses import dataclass
from hashlib import sha256
from struct import unpack

import annotated_routines as asm
from linux_movie_audit import require
from native_obj_order import row_budget
import native_object_programs as objects
from native_x2_beetron_pieces import command, game
from native_x3_object_pixels import opaque_points
from test_x2_bank29_fortress import FIRST, fortress_scene
from test_x2_slidame_contact import fork


DEST = asm.ROOT/"docs/parity/cloud-reviews/b407-zero-sigma-order.md"
HOST = "12d90e3ea87b48a14846a9298e24379a6834dbf2"
ZERO, PLAYER, SIGMA = FIRST, 0x09D8, 0x1318
PAIR = (ZERO, SIGMA)
POINT = (184, 154)


def binding(image):
    """Run the three workers and scatter into private arrays in publication order."""
    data = asm.read_note(objects.DEST/"x2.json")
    path = data["stages"][5]["selectors"][4]
    require(path == "2A:B8D6", "Wrong stage selector")
    table = next(k for k in data["loadSets"] if k["address"] == path)["records"]
    task, publications = objects.probe_set("X2", image, data, 5, 4)
    staging = bytearray(11200)
    require(tuple(int(r["resource"], 16) for r in table) == (0x85, 0x9B, 0x39), "Wrong resources")
    for spec in table:
        code, origin = int(spec["resource"], 16), spec["stagingOffset"]
        worker, _ = objects.streams.probe("X2", image, code, base=origin)
        require(worker.x == origin+spec["outputBytes"] <= len(staging), "Different stage load")
        staging[origin:worker.x] = bytes(worker.byte(0x7F0000+j) for j in range(origin, worker.x))
    vram, valid = bytearray(65536), bytearray(65536)
    for _, batch in publications:
        for desc in batch:
            mode, dest, size, src, bank = unpack("<BHHHB", desc)
            require((mode, bank) == (128, 127) and src+size <= len(staging), "Different publication")
            start, end = 2*dest, 2*dest+size
            require(0xC000 <= start < end <= len(vram), "Non-OBJ transfer")
            vram[start:end] = staging[src:src+size]
            valid[start:end] = b"\1"*size
    require(vram[0xE000:0xF000] == staging[448:4544] and
            vram[0xF000:] == staging[7104:], "Different overlap order")
    fields = {a: v for a, v in task.writes if 0x7F8200 <= a < 0x7F8400}
    require([fields[a] for a in (0x7F829B, 0x7F839B, 0x7F8239, 0x7F8339)] == [0, 41, 128, 43],
            "Different actor fields")
    return vram, valid, fields


@dataclass(frozen=True)
class Layer:
    ranges: tuple
    overlap: int
    bounds: tuple
    point: tuple
    slots: tuple
    silhouette: str


def measure(p, ready, banks, reverse):
    if reverse:
        # Change only the two pending words. Neither actor has to run again.
        p = fork(p)
        p.put(0x0780, SIGMA, 2)
        p.put(0x07C0, ZERO, 2)
    actors, placements = command(p, ready)
    order = (SIGMA, PLAYER, ZERO) if reverse else (ZERO, PLAYER, SIGMA)
    require(tuple(a.owner for a in actors) == order, "Unexpected packed actors")
    ranges = []
    for d in order:
        block = [a.entry for a in placements if a.owner == d]
        require(block and len(block) == block[-1].slot-block[0].slot+1, "Discontinuous slot group")
        ranges.append((block[0].slot, block[-1].slot))
    entries = [a.entry for a in placements]
    require(all(n <= 32 and slots <= 34 for n, slots in (row_budget(entries, y) for y in range(224))),
            "Extra scanline analysis required")
    pair = [a for a in placements if a.owner in PAIR]
    require(all(a.entry.priority == 2 for a in pair), "Unexpected map priority")
    dots = opaque_points(pair, *banks)
    common = {pt: hits for pt, hits in dots.items() if len({a.owner for a, _ in hits}) == 2}
    digest = sha256()
    for (x, y), hits in sorted(common.items()):
        require(hits[0][0].owner == order[0], "Second actor masks first")
        require(all(not (a.entry.x <= x < a.entry.x+a.entry.side and
                         ((y-a.entry.y) & 255) < a.entry.side) for a in placements if a.owner == PLAYER),
                "Player enters overlap rectangle")
        # Normalize to actor identity, independent of which actor was submitted first.
        colors = [next(i for a, i in hits if a.owner == d) for d in PAIR]
        digest.update(bytes((x, y, *colors)))
    bounds = tuple(op(v) for v in zip(*common) for op in (min, max))
    point = tuple((a.entry.slot, a.part, i) for a, i in common.get(POINT, ()))
    return Layer(tuple(ranges), len(common), bounds, point, order, digest.hexdigest())


@dataclass
class Result:
    frames: dict
    counts: Counter
    cases: dict
    jobs: dict


def key(p):
    return tuple((p.word(d+5), p.word(d+8), p.byte(d+17), p.byte(d+22),
                  p.byte(d+23) & 127, p.byte(d+24)) for d in (ZERO, PLAYER, SIGMA))


def replay(image):
    vram, valid, fields = binding(image)
    ready = game.cx.Ready(image)
    result = Result({}, Counter(), {}, {})
    for parts, until in ((0, 735), (7, 1360)):
        for t, p, trace, job in fortress_scene(image, parts, until, player_from=4):
            if t == 3:
                require(p.byte(0x1F18) == 4 and not p.byte(SIGMA), "Different load boundary")
                for a, value in fields.items():
                    p.put(a, value)
            if job:
                result.jobs[parts, t] = job
            if t == until:
                require(not p.byte(SIGMA), "Projection did not leave")
            first = 384 <= t <= 695
            second = parts and 895 <= t <= 1320
            if not (first or second):
                continue
            require(p.byte(0x1F3F) == (128 if t not in (695, 1320) else 0), "Unexpected window release")
            require(tuple(p.byte(0xE8+k) for k in range(6)) == (0, 0, 1, 1, 0, 0) and
                    (p.word(0x0780), p.word(0x07C0)) == PAIR, "Unexpected queue words")
            require((p.word(0x1E5D), p.word(0x1E60), p.word(ZERO+10), p.word(SIGMA+10)) ==
                    (3584, 272, 0x0068, 0x082E), "Different camera or role")
            require((p.byte(ZERO+18), p.byte(SIGMA+18), p.word(SIGMA+5), p.word(SIGMA+8)) ==
                    (2, 4, 3784, 431), "Projection moved")
            k = key(p)
            require(k[0][:4] == ((3760, 441, 0x2D if parts else 0x2B, 58) if first else
                                 (3698, 442, 0x6B, 58)), "Zero left the dialogue mark")
            require((k[0][-1], k[2][2], k[2][3], k[2][-1]) == (128, 41, 148, 0), "Attributes changed")
            if k not in result.cases:
                original, swapped = (measure(p, ready, (vram, valid), flag) for flag in (False, True))
                require((original.overlap, original.bounds, original.silhouette) ==
                        (swapped.overlap, swapped.bounds, swapped.silhouette), "Control changed the input shapes")
                result.cases[k] = original, swapped
            result.frames[parts, t] = k
            result.counts[parts, first, k[0][4], k[2][4]] += 1
    return result


def instructions(image):
    rows = []
    for pc, note in (
        (0x29BB3B, "Select list 02 for Zero."),
        (0x29BB3D, "Store the submission selector at D+$12."),
        (0x2AE8CF, "Read Sigma's resource bias, stored at D+$18."),
        (0x2AE8D5, "Read Sigma's attributes."),
        (0x2AE8D9, "Store the flags, including map priority."),
        (0x2AE8DB, "Select list 04 for the projection."),
        (0x2AE8DD, "Keep that selector separate from the attributes."),
        (0x00D3A8, "With cursor below $EA, fetch the actor from list 02."),
        (0x00D3AB, "Append Zero's packet."),
        (0x00D4A3, "Append the player if +$0E is nonzero."),
        (0x00D3C0, "With cursor below $EB, fetch the actor from list 04."),
        (0x00D3C3, "Append Sigma's packet.")):
        x = 16 if pc < 0x10000 else 8
        ins = asm.decode(image, pc, 8, x)
        rows.append(f"| `{asm.label(pc)}` | `{asm.offset(pc):06X}` | 8/{x} | "
                    f"`{ins.mnemonic} {ins.operand}` | {note} |")
    return "\n".join(rows)


def render(image, result):
    def spans(ranges):
        return ", ".join(f"{i}–{j}" for i, j in ranges)

    rows = []
    for (parts, first, z, s), count in sorted(result.counts.items(), key=lambda pair: (
            not pair[0][1], pair[0][0], pair[0][2:])):
        key = result.frames[parts, 475 if first else 986]
        k = next(k for k in result.cases if k[0][2] == key[0][2] and (k[0][4], k[2][4]) == (z, s))
        a, b = result.cases[k]
        sample = "–" if not a.point else f"{a.point[0][0]} vs {a.point[1][0]}"
        rows.append(f"| {parts} | {1 if first else 2} | {z:02X}/{s:02X} | {count} | {spans(a.ranges)} | "
                    f"{a.overlap} | {sample} | {spans(b.ranges)} |")
    hashes = [result.cases[result.frames[parts, 475]][0].silhouette for parts in (0, 7)]
    return f"""# B407. Zero covers Sigma's hand during the first speech in X2

Zero wins all 130 common opaque points in the two-actor comparison.
Swapping only the two pending list words puts Sigma in front at all
130 points. This holds for both paths and every observed mouth pose.
During the reunion's second speech there are **no** common opaque
points. The hand is a piece of the projection, with no independent
actor or separate priority field in this path.

## From the actor lists to OBJ slots

The controlled room has camera (3584,272). Zero at `$0D18`, ID `$68`,
stands at (3760,441) and Sigma at `$1318`, ID/subtype `$2E/08`,
stands at (3784,431). Actor fields `+$05/08` are integer X/Y.
Zero uses group `$3A`, bias `$80`, attributes `$2B` on the duel path
and `$2D` with all parts. Sigma uses group `$94`, bias zero and
attributes `$29`. Both have map priority 2. The actor list selector
at `+$12` orders them. The palette bits in `+$11` do not break the tie.
For the second speech Zero stands at (3698,442) with attributes `$6B`.

The selected steps below use headerless X2 USA ROM offsets. Widths
are accumulator/index bits. The object handlers use the actor as D.
The packer uses D = 0 and X for the actor. It consumes the count bytes
and list words in low WRAM. The linked [projection](../native-code/x2/x2-pool-fa37-2e.md)
and [packer](../native-code/x2/x2-service-00d25a.md) document the full dispatch.

| SNES | ROM | M/X | Instruction | Effect |
|---|---|---|---|---|
{instructions(image)}

## Controlled CPU and CX4 comparison

The fortress fixture starts the player on tick 4, acknowledges the
loader after the actor scan and uses the separate Start-held text
worker. Ticks are actor visits in that fixture. The first window
runs from 384 through the release at 695. Task `$31` starts on 475
and takes 171 text steps. The second window runs from 895 through
the release at 1320, with task `$32` starting on 986 for 285 steps.
The projection slot is free on 735 in the duel and 1360 in the reunion.

All {len(result.frames)} window samples have `$0780=$0D18` and `$07C0=$1318`.
Each distinct combination of origin, attributes, group, frame
and bias for Zero, X and Sigma runs the CPU packer and resident
CX4 program twice. The second run changes the pointer words to
`$1318` and `$0D18` with the same counts and actor records.
Ranges are inclusive OAM slot numbers in decimal. Poses are the
low seven bits of `+$17` in hex. The sample column gives the
two original slots at screen (184,154), Zero first.

| Parts | Speech | Zero/Sigma pose | Visits | Zero, X, Sigma | Common points | Sample slots | Control Sigma, X, Zero |
|---|---|---|---:|---|---:|---|---|
{chr(10).join(rows)}

The common area fits inside x = 178–189 and y = 154–190.
At (184,154) with both poses zero, slot 16, piece 0 of Zero,
has palette index 223 or 239. Sigma's slot 59, piece 16,
has index 198. In the reversed control Sigma's slot 32 covers
Zero's slot 56. X's pieces miss every common point. The three
actors together stay within 32 objects and 34 tile columns per
scanline even before horizontal clipping.

The stage 5, variant 4 loader at `$2A:B8D6` supplies resources
`$85/$9B/$39`. The probe runs the workers and applies their
transfers in publication order. In byte-addressed VRAM the final
`$F000–FFFF` range comes from `$39`, overwriting the tail of
`$9B`. Only bytes covered by the transfers can supply candidate
pixels. The sorted common points have these SHA-256 values for
one byte each of x, y, Zero index and Sigma index.

* Duel `{hashes[0]}`
* All parts `{hashes[1]}`

## Engine handoff

At `{HOST}` the X2 versions of
`X2FinalZero` and `X2FinalProjection` inherit the default null
`OriginalObjectQueue` for this game. `Sprite.ObjectDrawGroup`
already maps selectors 2 and 4 to groups 2 and 4 around the
player in group 3. `X2FinalProjection.ControllerPriority` orders
its updates. Check the drawing groups separately at insertion,
including the palette change on the reunion path.

This result concerns the two OBJ owners. It assumes the ordinary
low-slot winner, with the initial 16 HUD entries reserved. It does
not measure their pixels, background occlusion, a full NMI or
the final XSharp display. Only the X2 USA scene is exercised.

From `tools/parity` set `XSHARP_TEST_ROM_X2` to the private
headerless ROM and run `python -B -m unittest test_x2_final_projection`.
Regenerate with `python -B native_x2_final_projection.py --write`.
"""


def main():
    import argparse

    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    image = asm.load_game("X2")
    output = render(image, replay(image))
    if args.write:
        DEST.write_text(output, encoding="utf-8", newline="\n")
    elif output != DEST.read_text(encoding="utf-8"):
        raise SystemExit("Different projection order")


if __name__ == "__main__":
    main()
