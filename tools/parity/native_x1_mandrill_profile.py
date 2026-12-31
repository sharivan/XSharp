"""B321–323. Compare the two X1 Mandrill rooms to both compiled player profiles."""
import argparse
from copy import deepcopy
from hashlib import sha1, sha256
import os
from typing import NamedTuple

import annotated_routines as asm
import managed_x1_mandrill_profile as host
from native_x1_factory_chute import sites
import native_x1_mandrill_planes as planes
from native_x1_mandrill_planes import B, LEFT, RIGHT, STAGES, require

PAGE = asm.ROOT / "docs/parity/cloud-reviews/b321-mandrill-profile.md"


class Intro(NamedTuple):
    mask: int
    level: int
    frame: int
    queued: bool


class Spark(NamedTuple):
    vertical: bool
    x: int
    y: int
    frame: int


class Room(NamedTuple):
    entrance: dict
    terrain: tuple
    sparks: dict
    defeat: dict
    color_hash: str


def terrain(base, stage):
    p = deepcopy(base)
    cx, cy = STAGES[stage][-2:]
    cells = []
    for y in range(0, 208, 16):
        for x in range(0, 256, 16):
            planes.select(p, LEFT)
            p.put(LEFT + 5, cx + x, 2)
            p.put(LEFT + 8, cy + y, 2)
            p.put(LEFT + 0x29, 0)
            p.run(0x8490A0)
            if p.a & 255:
                cells.append((x, y, p.a & 255))
    return tuple(cells)


def discharge(base, stage):
    p = planes._start(base, 0)
    cx, cy = STAGES[stage][-2:]
    for t in range(430, 441):
        planes._scan(p, t)
        require(all(p.byte(slot) == int(t == 440) for slot in (LEFT, RIGHT)), "Spark spawn time")
    require((p.word(B + 5) - cx, p.word(B + 8) - cy, p.byte(B + 17)) == (208, 162, 0x2F), "Body")
    rows = {}
    for t in range(441, 562):
        planes.select(p, 0)
        planes._queue_reset(p, t)
        p.put(0xE7, 0)
        p.put(0xBD4, 0)
        p.run(0x80D24D, stop=(0x80D25A,), limit=30000)
        require(p.pc == 0x80D25A and p.byte(0xE8) == (2 if t < 561 else 0), "Shot dispatch count")
        for i, slot in enumerate((LEFT, RIGHT)):
            if t == 561:
                require(p.byte(slot) == 0, "Spark survived")
                continue
            require((p.byte(slot + 17), p.byte(slot + 22)) == (0x2D, 0x91), "Shot attributes")
            phase = p.byte(slot + 1)
            require(phase in (2, 4), f"Unknown motion {phase}")
            rows[t, i] = Spark(phase == 4, p.word(slot + 5) - cx, p.word(slot + 8) - cy, p.byte(slot + 23) & 127)
    return rows


def impact(base, stage):
    cx, cy = STAGES[stage][-2:]
    rows = {}
    for hp in (1, 2):
        p, state = planes._impact(base, 2, hp)
        require(state == ("Wall impact", 477, 22, 0xCFA0, cx + 64, cy + 162, 3 if hp == 1 else 22, 0x80 + hp - 1),
                "Unexpected wall attack")
        require((p.word(0xBAD) - cx, p.word(0xBB0) - cy) == (35, 166), "Check aim")
        require((p.word(planes.W + 5) - cx, p.word(planes.W + 8) - cy) == (51, 163), "Pellet origin")
        p.put(0xBAA, 6)
        for u in range(375 if hp == 1 else 1):
            if u == 61:
                # Same zero-player-HP and full pool control as the published plane study.
                p.put(0xBCF, 0x80)
                for slot in range(0x1928, 0x1D08, 32):
                    p.put(slot, 1)
            if u:
                planes._scan(p, 477 + u)
                require(p.pc == (0x80D538 if 2 <= u <= 61 else 0x80D50F) and 0x88A353 in p.trace, "Defeat clock")
            require((p.word(B + 5) - cx, p.word(B + 8) - cy, p.byte(0xEA)) == (64, 162, int(u < 374)), "Body submission")
            if hp == 1:
                require((p.byte(B + 17) & 0x3F) == 0x29, "Defeat palette")
            rows[hp, u] = p.byte(B + 23) & 127
    return rows


def room(image, stage):
    p, _, _ = planes._room(image, stage)
    intro = {}
    for t in range(1, 429):
        planes._scan(p, t)
        require(p.pc == 0x80D50F, "Entrance dispatch")
        if 2 <= t <= 212:
            level = p.byte(0xCB)
            require((p.byte(0xC9), p.byte(0xCC), p.byte(0xCD), p.byte(0xEA)) ==
                    (0, level, level, int(t > 60)), "Color shadow or queue")
            intro[t] = Intro(p.byte(0xCA), level, p.byte(B + 23) & 127 if t >= 60 else -1, t > 60)
    return Room(intro, terrain(p, stage), discharge(p, stage), impact(p, stage),
                sha256(asm.read(image, 0x85C840, 64)).hexdigest())


class Compare(NamedTuple):
    ramps: dict
    holds: dict
    digest: str


def compare(rooms, lines):
    """Consume every emitted row in visit order, including the negative and crossed controls."""
    stream = iter(lines)
    ramps, holds = {}, {}
    palette = "X1.SparkMandrill"

    def take(*values):
        row = next(stream, "").split()
        expected = list(map(str, (stage, profile, mode, *values)))
        if row[:len(expected)] != expected:
            raise ValueError(f"Expected {' '.join(expected)}, observed {' '.join(row)}")
        return row[len(expected):]

    def exact(*values):
        require(not take(*values), "Unexpected host columns")

    for stage, result in rooms.items():
        for profile in (0, 1):
            for mode in range(5):
                if mode == 0:
                    for t, state in result.entrance.items():
                        phase = "FadeIn" if t < 60 else "Reveal" if t < 180 else "FadeOut" if t < 212 else "ArrivalFall"
                        ramp, = take(t, phase, state.level, state.level, t >= 60, max(state.frame, 0),
                                     state.frame, palette)
                        components = bytes.fromhex(ramp)
                        require(components == bytes(round(v + (255 - v) * state.level / 31)
                                                    for v in range(0, 256, 8)), "CPU fade arithmetic")
                        ramps[stage, profile, t] = components
                elif mode == 2:
                    exact("P", result.color_hash.upper(), palette, 2)
                    for (t, i), shot in result.sparks.items():
                        exact(t, i, "Vertical" if shot.vertical else "Horizontal", shot.x, shot.y,
                              shot.frame, palette, True, False)
                    for i in (0, 1):
                        last = result.sparks[560, i]
                        exact(561, i, "Retired", last.x, last.y, last.frame, palette, True, True)
                else:
                    exact("B", 51, 163, 22)
                    hp = 2 if mode == 3 else 1
                    strict = bool(profile) ^ (mode == 4)
                    for u in range(1 if hp == 2 else 375):
                        frame = result.defeat[hp, u if strict else 0]
                        submit = not strict or u < 374
                        exact(u, strict, "Impact" if hp == 2 else "Defeat", hp - 1, frame, frame,
                              submit, min(u, 60), max(0, u - 60), u > 60, 64, 162)
                        holds[stage, profile, mode, u] = frame, submit
    require(next(stream, None) is None, "Extra rows")
    return Compare(ramps, holds, sha256(("\n".join(lines) + "\n").encode()).hexdigest())


def subtract(state, bit, value):
    return 8 * max(0, value - (state.level if state.mask & bit else 0))


def changes(rooms, observation, stage, profile, bit):
    return sum(sample != subtract(state, bit, i)
               for t, state in rooms[stage].entrance.items()
               for i, sample in enumerate(observation.ramps[stage, profile, t]))


def render(image, rooms, observed):
    url = f"https://github.com/sharivan/XSharp/blob/{host.REVISION}"
    field = url + "/docs/parity/cloud-reviews/field-reports-2026-12-29.md"
    actor = url + "/XSharp.Bosses.X1"
    engine = url + "/XSharp/Engine"
    plant = rooms[6]
    require(plant._replace(terrain=rooms[11].terrain) == rooms[11], "Room results diverged")
    levels = []
    for t in (2, 16, 31, 60, 61, 68, 179, 180, 181, 195, 210, 211, 212):
        state = plant.entrance[t]
        pixel = observed.ramps[6, 1, t][16]
        picture = str(state.frame) if state.frame >= 0 else "—"
        levels.append(f"| {t} | `${state.mask:02X}` | {state.level} | {picture} | "
                      f"{int(state.queued)} / {int(t >= 60)} | {subtract(state, 1, 16)} | "
                      f"{subtract(state, 16, 16)} | {subtract(state, 32, 16)} | {pixel} |")
    turns = []
    for (t, index), shot in plant.sparks.items():
        if t != 441 and plant.sparks[t - 1, index].vertical == shot.vertical:
            continue
        turns.append(f"| {t} | `${(LEFT, RIGHT)[index]:04X}` | {'Y' if shot.vertical else 'X'} | "
                     f"{shot.x}, {shot.y} | {shot.frame} |")
    bodies = []
    for u in (0, 1, 2, 4, 6, 8, 10, 12, 14, 16, 60, 61, 193, 373, 374):
        strict, visible = observed.holds[6, 1, 1, u]
        common, other = observed.holds[6, 0, 1, u]
        bodies.append(f"| {u} | {plant.defeat[1, u]} / {int(u < 374)} | {strict} / {int(visible)} | "
                      f"{common} / {int(other)} |")
    checks = sites(image, (
        (0x889C24, 8, 8, "Z set after the decrement enters the reveal setup."),
        (0x889C53, 8, 8, "Initialize sequence 6. The return at $9C5B precedes any queue call."),
        (0x889C75, 8, 8, "Z set on +$0F preserves the $AF mask."),
        (0x889C7D, 8, 8, "Write $9F to the color math shadow before queuing."),
        (0x889C8A, 8, 8, "N clear continues the decreasing ramp. N set clears the mask."),
        (0x88803E, 8, 8, "Read owner +$27 through the spark pointer at +$0C."),
        (0x88805F, 8, 8, "Write $2D to the shot attribute, selecting OBJ 6."),
        (0x888067, 8, 8, "Initialize selector 12 in group $91."),
        (0x889DB7, 8, 8, "Replace the wall pose with selector 17 on a lethal hit."),
        (0x889DC9, 8, 8, "Submit after the facing update in the same visit."),
        (0x88A353, 8, 8, "Advance the pose after each nonterminal shared defeat return."),
        (0x88A359, 8, 8, "Compare the updated phase with $14."),
        (0x88A35B, 8, 8, "C set skips the queue call while the internal clock continues."),
    ))
    return f"""# B321–323 · Spark Mandrill on the compiled X1 actor path

X1 USA 1.0, SHA-1 `{sha1(image).hexdigest()}`. Both stage 6 and the
stage 11 rematch give the same verdict in the controlled rooms.

| Report | Observed boundary | Check in the engine |
| --- | --- | --- |
| [B321]({field}#r174-mandrill-entrance-fade-color-b321) | The fade timer agrees. The host blends toward white. The ROM subtracts a fixed level from selected planes. | Separate color math from actor visibility. Check the first submission on t61 and the mask change on t180. |
| [B322]({field}#r175-mandrill-spark-palette-b322) | The two shots match every measured position, axis and image. Both request the body palette, including at each turn. | Select OBJ 6 for the moving pair, independently of the discharging body on OBJ 7 and the ice fragments. |
| [B323]({field}#r176-mandrill-defeat-pose-b323) | A lethal pellet selects image 3 immediately in both profiles. The captured player physics determines whether the pose advances during the hold and explosions. | Record `Player.Physics`, `UseX1DefeatSequence` and the freeze owner. Check image 4 at u2, image 5 at u16 and visibility at u374. |

[The cartridge study](b321-mandrill-planes.md) identifies the visible
parts and indexed colors. This follow-up tests actual actor updates,
sprite frame selection, palette names, the CPU fade helper and the
freeze callback. It uses empty frame rectangles and muted sound sinks.
The GPU, atlas pixels, scanout and the original field captures do not
participate in these comparisons.

## B321 · First visible pose and per-plane subtraction

The first control visit takes admission with the target at room X 152.
The probe skips the presentation services of that visit. It invokes
[Mandrill.OnThink]({actor}/Mandrill.cs#L108-L203) on t2–212, before
the fall moves the actor. The timer and all selected frame IDs agree
throughout. On t60 the native actor returns with image 14 selected.
The first queue call follows one visit later. The host already sets
`Visible` and binds image 14 at t60. A frame capture must establish
whether the renderer presents this earlier.

Each row uses a neutral input of 16 on the SNES 5-bit scale, expressed
below as 128 on the host scale. The CPU column calls
[FadingControl.Apply]({engine}/FadingControl.cs#L24-L44) with the
actor's actual engine fade. The plane columns independently apply
`8 × max(0, 16 − level)` to each enabled channel. The OBJ column
describes an eligible object color even when this actor is absent.

| t | Mask | Level | Image | Queue / Visible | BG | OBJ 4–7 | Backdrop | Host CPU |
| ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(levels)}

Across 211 visits and 32 synthetic gray levels per visit, the CPU
output differs from BG1 on {changes(rooms, observed, 6, 1, 1)} of 6752 samples,
from eligible OBJ on {changes(rooms, observed, 6, 1, 16)} and from the backdrop on
{changes(rooms, observed, 6, 1, 32)} in each room and profile. A uniform fade to
black would also obscure the three image-14 pulses while `$AF` exempts
OBJ. At t180 `$9F` includes eligible OBJ and exempts the backdrop.
Level zero returns at t211. The mask clears at t212.

## B322 · Replay the arcs with the two actual room layouts

A fork reads 208 material cells per room via `$84:90A0` (offset
`0210A0`) and supplies the 54 occupied cells to the host foreground.
In the power plant the left wall uses `$3D` at Y 80, 96 and 112.
The rematch moves these cells to 144, 160 and 176. The remaining
occupied cells are `$3B`. No stage graphics are needed.

The native draw uses seed zero at t429. The compiled control starts
the discharge at t430 with Mandrill at (208, 162), facing left. It
allocates both shots at t440. Both launch on t441. Each visit calls
[MandrillShot.OnThink]({actor}/MandrillShot.cs#L135-L180), including
its terrain queries and the bound animation. The sweep holds the owner
alive. The table lists every change of motion axis. Values are shared
by both rooms. Coordinates are relative to the camera.

| t | Slot | Axis | X, Y | Image |
| ---: | --- | --- | --- | ---: |
{chr(10).join(turns)}

All 960 active host samples (two rooms × two profiles × two shots ×
120 visits) match the native sequence. The native slots empty on
t561. Both host shots enter `Retired` and request removal then.
Their last `Visible` value is still true at that call boundary.

The native body uses attribute `$2F` on allocation. Every native
shot sample uses `$2D`, with OBJ 6 from `$85:C880` (offset `02C880`).
The compiled launch body and both projectiles request
`X1.SparkMandrill`. The compiled palette metadata hashes to the
same value as the 64 bytes at `$85:C840` (offset `02C840`).
[Registration]({actor}/MandrillAtlas.cs#L22-L44) associates the
sheet name with row 0 (OBJ 4) and the ice name with row 1 (OBJ 5).
The [spark actor]({actor}/MandrillShot.cs#L81-L104) keeps the sheet
name on the non-ice path. A dedicated arc palette can preserve both
existing rows. Validate the final color binding in the renderer.

## B323 · Change only the player's captured physics

The native attack draw uses seed two. The host starts wall impact
at (64, 162), timer 2, facing left, image 22. On t477, called u0,
[the normal pellet]({engine}/Entities/Weapons/BusterLemon.cs) from
(35, 166) reaches (51, 163) in both implementations, centered on
descriptor `$86:CFA0` (offset `034FA0`). With two HP the hit leaves
one HP and image 22. With one HP the same action reaches the lethal
tail and immediately selects image 3. The ROM retains `$80` in the
masked HP field. The host reports zero.

The test configures `PlayerProfile.X1` or `X1Strict`, fixes
`BusterProfile.X1Strict` and repeats each lethal run with the opposite
physics passed to `CapturePhysics`. The crossed runs are deliberate
fixture controls. The outcome follows the physics captured on X in
all eight runs, even when the configured bundle name differs.
The [base predicate]({engine}/Entities/Enemies/Bosses/Boss.cs#L643-L647)
tests that live profile. The [freeze callback]({engine}/BaseEngine.cs#L2068-L2085)
uses its saved owner to invoke the strict body path. The
[Mandrill override]({actor}/Mandrill.cs#L98-L106) advances the selector
and updates the bound image when submission is enabled.

| u | ROM image / queue | Strict image / Visible | X1 image / Visible |
| ---: | ---: | ---: | ---: |
{chr(10).join(bodies)}

u1–60 invoke the real `HandleScreenEffects` freeze path with the
hit-selected owner. At u61 the saved callback starts `Explode`.
Subsequent samples advance the base and Mandrill actor methods in
order. The [strict base clock]({engine}/Entities/Enemies/Bosses/Boss.cs#L398-L428)
hides the body after processing effect tick 313 on u374. The ordinary
profile still binds image 3 and keeps `Visible` true at that boundary.

For u61–374 both sides hold the 31 small effect slots full. The
native branch uses the earlier study's zero-player-HP control from
u61, while the host keeps a live stationary player. These late rows
compare the isolated body clock and submission flags. They leave
live release, burst placement, overlapping explosions and final
display timing open. The captured profile in R176 is unknown.

## Native checks and reproduction

A and index widths are in bits. D selects the current boss or shot
record. DBR is `$86`. The HUD and stage lightning are outside the
entrance fixture. No behavior is inferred for X2 or X3.

| Bus / headerless offset | A / index | Instruction | Effect |
| --- | --- | --- | --- |
{checks}

The private .NET 9 Release test build is `{host.BUILD}`.
Assembly identifiers and {len(host.SOURCES)} source documents are checked
against its portable symbols. The comparison revision is
`{host.REVISION}`. Source checks cover the actor and terrain
paths, the selected player firing and capture code and the boss
methods. The later base class adds an X3 palette property. This
test did not rebuild the later revision. The digest of the 4832
host output rows, each terminated by LF, is
`{observed.digest}`.

Set `XSHARP_TEST_ROM_X1` to the private [X1 image](../native-code/README.md)
and `XSHARP_TEST_MANDRILL_BUILD` to the trusted test output directory.

```sh
python -B tools/parity/native_x1_mandrill_profile.py --write
python -B tools/parity/test_x1_mandrill_profile.py -v
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--build", default=os.environ.get("XSHARP_TEST_MANDRILL_BUILD"))
    args = parser.parse_args()
    if not args.build:
        parser.error("Specify --build with the trusted Release test directory")
    image = asm.load_game("X1")
    rooms = {stage: room(image, stage) for stage in STAGES}
    observed = compare(rooms, host.commands(args.build, rooms))
    page = render(image, rooms, observed)
    if args.write:
        PAGE.write_text(page, encoding="utf-8", newline="\n")
    require(PAGE.read_text(encoding="utf-8") == page, "Regenerate B321–323 with --write")


if __name__ == "__main__":
    main()
