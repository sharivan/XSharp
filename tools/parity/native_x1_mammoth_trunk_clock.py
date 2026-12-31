"""B345. Detached Mammoth trunk under the two adjacent lethal timings."""
import argparse
from hashlib import sha256
import os
from typing import NamedTuple

import annotated_routines as asm
import managed_x1_mammoth_trunk_clock as host
from native_x1_factory_chute import sites
import native_x1_sigma3_defeat as sigma
from native_x1_sigma3_defeat import B, T, require

PAGE = asm.ROOT / "docs/parity/cloud-reviews/b345-mammoth-trunk-clock.md"
STAGES = (4, 11)
AGES = (421, 422)
NEUTRAL = {253: 0, 344: 1, 373: 30}
# Post-step anchors in 1/256 pixel units. Include fractional controls at both host and native limits.
EDGES = (
    (-32 * 256 - 1, 0), (-32 * 256, 0), (288 * 256 - 1, 0), (288 * 256, 0),
    (0, -16 * 256 - 1), (0, -16 * 256), (0, 240 * 256 - 1), (0, 240 * 256),
    (0, 256 * 256), (0, 256 * 256 + 1),
)


class Visit(NamedTuple):
    y: int
    speed: int
    frame: int
    draw: bool
    owned: bool


def edges(base, cx, cy):
    """Only change the post-step anchor and the logical counter of an active copy."""
    require(base.word(T + 28) == 0xFCA0, "Wrong pre-step speed")
    observed = {}
    for parity in (0, 1):
        for x, y in EDGES:
            p = sigma.Passage(base)
            p.put(T + 4, cx * 256 + x, 3)
            p.put(T + 7, cy * 256 + y - 880, 3)
            sigma._actors(p, 518 + parity)
            require(((p.word(T + 5) - cx) * 256 + p.byte(T + 4),
                     (p.word(T + 8) - cy) * 256 + p.byte(T + 7)) == (x, y), "Unexpected falling step")
            inside = -32 <= x // 256 < 288 and -16 <= y // 256 < 240
            draw = T in sigma._queued(p, 3)
            owned = bool(p.byte(T))
            require((draw, owned) == (bool(parity) and inside, not parity or inside), "Native edge")
            require((0x829638 in p.trace) == (not owned), "Release branch")
            observed[parity, x, y] = draw, owned
    return observed


def position(p, cx, cy):
    require(p.word(T + 5) == cx + 122, "Horizontal drift")
    speed = (-p.word(T + 28)) & 0xFFFF
    return Visit((p.word(T + 8) - cy) * 256 + p.byte(T + 7), speed,
                 p.byte(T + 23) & 127, T in sigma._queued(p, 3), bool(p.byte(T)))


def attached(before):
    p = sigma.Passage(before)
    sigma._strike(p, 4, 420, 13, True)
    require(0x87936D not in p.trace and (p.byte(B + 54), p.byte(T + 1)) == (1, 6), "Lethal cut")
    rows = {}
    for u in range(505):
        pcs = sigma._advance(p, 420, u)
        present = u < 374
        body = B in sigma._queued(p, 4)
        draw = T in sigma._queued(p, 3)
        require(body == (0 < u < 374) and draw == present, "Body and child queues")
        require(bool(p.byte(T)) == present and bool(p.byte(B)) == (u < 504), "Attached lifetime")
        require((0x829607 in pcs) == (u == 374), "Attached removal")
        if u in NEUTRAL:
            q, packed = sigma._pack(p)
            for owner in (B, T):
                require({part.palette for part in packed.parts(owner)} == {4}, "Expected OBJ 4 on both actors")
            colors = {q.word(0x480 + 2 * i) & 0x7FFF for i in range(1, 16)}
            require(colors == {NEUTRAL[u] * 0x421}, "Unexpected resident OBJ 4 channels")
        if u <= 374:
            rows[u] = body, draw, p.byte(T + 23) & 127
    return rows


def room(image, stage):
    base, _, _, _ = sigma._room(image, 4, stage)
    age = sigma._opening(base, 4)
    cx, cy = sigma.ROOMS[4, stage][-2:]
    for t in range(age, 420):
        if t in (300, 360):
            sigma._strike(base, 4, t, 13, False)
        else:
            sigma._actors(base, t)
    require((base.byte(B + 54), base.byte(B + 39) & 127, base.byte(B + 57)) == (1, 30, 0), "Third cut setup")
    attached_rows = attached(base)
    sigma._strike(base, 4, 420, 13, False)
    require(0x829648 in base.trace and 0x82960B not in base.trace, "Detached phase entered too early")
    start = position(base, cx, cy)
    require(start == Visit(159 * 256, 0, 13, True, True), "Cut tail")
    states, thresholds = {}, {}
    for lethal in AGES:
        p = sigma.Passage(base)
        states[lethal, 420] = start
        if lethal == 422:
            sigma._actors(p, 421)
            states[lethal, 421] = position(p, cx, cy)
        sigma._strike(p, 4, lethal, 27, True)
        for t in range(lethal, 520):
            if lethal == 421 and t == 519:
                thresholds = edges(p, cx, cy)
            u = t - lethal
            pcs = sigma._advance(p, lethal, u)
            state = position(p, cx, cy)
            require(state.owned == (t != 519) and (0x829638 in pcs) == (t == 519), "Slot lifetime")
            if 2 <= u <= 61:
                require(0x82960B not in pcs and state == states[lethal, lethal + 1], "Frozen child changed")
            else:
                require(0x82960B in pcs and state.draw == bool(t & 1 and state.owned), "Active child clock")
            states[lethal, t] = state
    return states, thresholds, attached_rows


class Attached(NamedTuple):
    body: bool
    body_gray: int
    body_alpha: int
    frame: int
    child: bool
    child_gray: int
    child_alpha: int
    slot: int


class Result(NamedTuple):
    detached: dict
    edges: dict
    attached: dict
    digest: str


def cases():
    for stage in STAGES:
        for lethal in AGES:
            for bias, mode in ((0, 0), (1, 0), (0, 1)):
                yield stage, lethal, bias, mode
    for stage in STAGES:
        for t in (518, 519):
            for x, y in EDGES:
                yield stage, t, 0, 2, x, y
    for stage in STAGES:
        for mode in (3, 4):
            yield stage, 420, 0, mode


def compare(data, lines):
    stream = iter(lines)
    falls, border, intact = {}, {}, {}

    def take(*fields):
        row = next(stream, "").split()
        expected = list(map(str, (*case, *fields)))
        require(row[:len(expected)] == expected, f"Expected {expected}, got {row}")
        return row[len(expected):]

    def flag(value):
        require(value in ("True", "False"), "Unexpected flag")
        return value == "True"

    for case in cases():
        stage, lethal, bias, mode, *position = case
        if mode == 2:
            x, y = position
            draw, marked, address = take()
            owned = not flag(marked)
            require(int(address) == (T if owned else 0), "Release did not return the slot")
            require(owned == (y <= 256 * 256) and flag(draw) == bool(lethal & 1), "Host edge")
            border[stage, lethal & 1, x, y] = flag(draw) and owned, owned
        elif mode in (3, 4):
            strict = mode == 3
            for u in range(375 if strict else 603):
                body, color, alpha, image, visible, child, opacity, marked, slot = take(u, strict, max(0, u - 60))
                row = Attached(flag(body), int(color), int(alpha), int(image), flag(visible),
                               int(child), int(opacity), int(slot))
                require(flag(marked) == (row.slot == 0) and row.slot == (T if row.child else 0), "Child slot")
                require(row.body == (not strict or 0 < u < 374) and row.child == (not strict or u < 374),
                        "Attached visibility")
                require((row.frame, row.child_gray, row.child_alpha) == (48 if u < 65 else 49, 128, 255),
                        "Child image or color")
                if strict:
                    require((row.body, row.child) == data[stage][2][u][:2], "Strict gating")
                    if u in NEUTRAL:
                        require(row.body_gray == 8 * NEUTRAL[u], "Unexpected strict body channel")
                intact[stage, strict, u] = row
        else:
            for t in range(420 + mode, 523):
                y, speed, image, draw, marked, address = take(t, lethal <= t <= lethal + 60)
                item = Visit(int(y), int(speed), int(image), flag(draw), not flag(marked))
                require(item.owned == (t < 522) and int(address) == (T if item.owned else 0), "Host release")
                if mode == 1 and t < 519:
                    require(item == data[stage][0][lethal, t], "Cadence control diverged before release")
                falls[stage, lethal, bias, mode, t] = item
    require(next(stream, None) is None, "Unexpected host row")
    return Result(falls, border, intact, sha256(("\n".join(lines) + "\n").encode()).hexdigest())


def render(image, data, result):
    url = f"https://github.com/sharivan/XSharp/blob/{host.REVISION}"
    field = url + "/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r198-flame-mammoth-rematch-trunk-retirement-b345"
    actors = url + "/XSharp.Bosses.X1"
    engine = url + "/XSharp/Engine"
    require(data[4] == data[11], "Native results differ by stage")
    for table in result:
        if isinstance(table, dict):
            require(all(value == table[(11, *key[1:])] for key, value in table.items() if key[0] == 4),
                    "Host results differ by stage")
    falls, border, attached_rows = data[11]
    gates, colors, cuts, bounds = [], [], [], []
    for u in (0, 1, 61, 63, 64, 65, 193, 253, 344, 373, 374):
        body, child, frame = attached_rows[u]
        strict = result.attached[11, True, u]
        normal = result.attached[11, False, u]
        gates.append(f"| {u} | {int(body)} / {int(child)} | {frame if child else '—'} | "
                     f"{int(strict.body)} / {int(strict.child)} | {strict.frame if strict.child else '—'} | "
                     f"{int(normal.body)} / {int(normal.child)} |")
    for u in (61, 193, 253, 344, 373, 374, 416, 417, 430, 444, 445, 602):
        strict = result.attached.get((11, True, u))
        normal = result.attached[11, False, u]
        pair = f"{strict.body_gray} / {strict.child_gray}" if strict and strict.body else "—"
        channel = 8 * NEUTRAL[u] if u in NEUTRAL else "—"
        colors.append(f"| {u} | {channel} | {pair} | {normal.body_gray} / {normal.child_gray} | "
                      f"{normal.body_alpha} / {normal.child_alpha} |")
    for lethal in AGES:
        for t in (420, lethal, lethal + 1, lethal + 60, lethal + 61, lethal + 62, 517, 518, 519, 521, 522):
            rom = falls.get((lethal, t))
            native_reading = f"{rom.y} / {int(rom.draw)} / {int(rom.owned)}" if rom else "—"
            raw = result.detached[11, lethal, 0, 0, t]
            shifted = result.detached[11, lethal, 1, 0, t]
            cuts.append(f"| {lethal} | {t} | {t - lethal} | {native_reading} | "
                        f"{raw.y} / {int(raw.draw)} / {int(raw.owned)} | {int(shifted.draw)} |")
    for x, y in EDGES:
        flags = [int(border[parity, x, y][1]) for parity in (0, 1)]
        flags += [int(result.edges[11, parity, x, y][1]) for parity in (0, 1)]
        bounds.append(f"| {x} | {y} | " + " | ".join(map(str, flags)) + " |")
    checks = sites(image, (
        (0x87934F, 8, 8, "Lethal path returns without a body submission or strength decrement."),
        (0x87936D, 8, 8, "A surviving cut consumes one strength unit."),
        (0x82963F, 8, 16, "Follow the child +$0C word to the body."),
        (0x829644, 8, 16, "Z clear on parent +$36 enters the attached copy."),
        (0x829648, 8, 16, "Zero strength schedules $0A for the next visit."),
        (0x829661, 8, 16, "Attached child takes the parent attribute byte."),
        (0x829601, 8, 8, "C set from the $14 comparison releases the attached child."),
        (0x829618, 16, 8, "Store $FF00 as signed upward velocity."),
        (0x82961E, 8, 8, "Store gravity $10."),
        (0x829626, 8, 8, "Update velocity before moving in 1/256 pixel units."),
        (0x82962E, 8, 8, "C clear after LSR of $0B9C skips submission and removal."),
        (0x8280C0, 16, 8, "Compare biased camera X against 320 unsigned."),
        (0x8280CF, 16, 8, "Compare biased camera Y against 256 unsigned."),
        (0x829638, 8, 8, "Zero draw marker releases the detached slot."),
    ))
    return f"""# B345 · Flame Mammoth's trunk in both player profiles

**The ordinary X1 profile can leave the intact trunk opaque after
the body becomes transparent.** In the compiled control, the body's
local alpha reaches zero on u445. The child keeps alpha 255 and owns
its slot on all 158 visits through u602. With strict physics, both
visibility flags clear on u374, matching the cartridge. The strict
child still misses the body's color change before that cutoff.

These observations give [R198]({field}) a concrete profile and fade
check. The field session's profile and final pixels remain unknown.
A severed trunk follows a separate path and does not require a
visible parent. [The previous study](b344-sigma3-defeat.md) gives
piece counts and the original attached cutoff.

## One health change distinguishes the two branches

Both stage 4 and the Sigma III refight use the body at `$0E68` and
its child at `$0EA8`. A 16-bit link at child `+$0C` points to the
body. On X1 USA 1.0 the first two cutters hit on t300 and t360.
At t419 the body has 30 HP, strength one at `+$36` and a zero hit
timer. A third cutter (column `$0D`) hits at t420. Give the body one
HP immediately before that strike to take the lethal branch. This
preserves strength one and the attached child. Leave 30 HP to
detach the trunk. The survivor has 29 HP. Both rooms agree on the
timings below. u0 always denotes the fatal contact.

The host starts at the third contact, anchored at (122,159) in a
256×224 viewport. It supplies the measured columns to
[CombatContact]({actors}/Controllers/FlameMammothControl.cs#L420-L450)
and calls the resulting [child update and defeat entry]({actors}/Mammoth.cs#L206-L250).
The fixture seeds the impact visibility rule, holds the camera
fixed and omits unrelated AI, map changes and weapon acquisition.
It invokes the actual host freeze callback, child dispatcher,
motion and event-based pool release.

## Intact trunk · timing and color

On the lethal cut the host requests selector 21 and calls `Die`.
The native child receives one ordinary update on u1 before the
restricted sweep at u2–61. Its image changes on u64. The host
[freeze gate]({engine}/X1TransferTiming.cs#L319-L340) suppresses
the child on the hit and through u60, leaving it one update short.
Both profiles first bind image 49 on u65. The strict
[retirement predicate]({actors}/Mammoth.cs#L38-L43) sees the updated
counter 314 on u374. The actor's `DeathEvent` releases the child
slot within that visit. The native owner itself lasts until u504.

| u | Native body / child queues | Child image | Strict flags | Strict image | Ordinary flags |
| ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(gates)}

The [attached copy]({actors}/MammothShot.cs#L196-L217) transfers
the palette name. The [animation draw path]({engine}/Graphics/Animation.cs#L354-L384)
passes each sprite's own fade control. The table samples
[FadingControl.Apply]({engine}/FadingControl.cs#L24-L44) on an opaque
neutral input of 128. Values are local to the two sprites. Each pair
gives body first, then child. A dash in the OBJ column means that
no uniform palette assertion is made for that visit.

| u | Native common channel × 8 | Strict gray | Ordinary gray | Ordinary alpha |
| ---: | ---: | ---: | ---: | ---: |
{chr(10).join(colors)}

At u253, u344 and u373 the packed body and trunk pieces all use
OBJ 4. Every nontransparent entry in the native shadow at `$0480`
has equal channels of 0, 1 and 30 respectively on those visits.
The strict body reaches those values on the host scale. The
trunk stays at 128. Under the ordinary profile, the
[body fade]({engine}/Entities/Enemies/Bosses/Boss.cs#L452-L510)
sets alpha to zero while `Visible` stays true. Check both the
child fade and the child retirement gate. The late host run
stops before the final callback.

## Detached trunk · adjacent impacts and the freeze clock

The survivor takes the same overlapping column `$1B` receiver
control as the earlier study, on t421 or t422. The table measures
camera-relative Y in 1/256 pixel units. Each triple gives Y, queue
or `Visible`, and slot ownership. The last column gives the host
flag after advancing raw `FrameCounter` by one while realigning
`Player.X1LogicCounter` to the same logical t. Raw flags alone
cannot establish a displayed pixel.

| Fatal t | t | u | Native | Host | Shifted flag |
| ---: | ---: | ---: | --- | --- | ---: |
{chr(10).join(cuts)}

- On t420 the ROM schedules phase `$0A` but finishes image 13 at
  Y 159. Selector 18, image 63 and the first 272-subpixel fall wait
  until t421. The compiled [Follow and OnThink]({actors}/MammothShot.cs#L196-L241)
  already take that step on t420.
- The host suspends the child when the body starts the freeze. At
  u0 the Y coordinate agrees by coincidence. The flag still reflects
  the previous visit. On u1–60 the host is one gravity step behind.
  Movement agrees again on u61. The raw-clock offset reverses the
  host strobe without changing its positions or release.
- A separate scheduling control defers the child's first falling
  update to t421 and runs it on u0 and u1, then from u62. The
  same compiled child now matches every native position, speed,
  image, flag and reservation from t421 through t518 in all four
  room and impact combinations. Its exit still differs.
- The native child releases on t519 at Y 246 + 192/256. The
  compiled child releases on t522 at Y 257 + 112/256, three visits
  later. Both native and host measurements track actual slot
  ownership. These anchors already lie below the visible region.

## Single-step camera edges

From an upward velocity of −864/256 the next downward step is
880/256. Each control varies only the final anchor and parity.
The table lists signed coordinates in 1/256 pixel units. A one
means the actor keeps the slot. The native even pass skips the
camera test. The odd pass accepts integer X −32 through 287 and
Y −16 through 239. The compiled release condition tests only
whether the unrounded Y exceeds 256 on either parity.

| X | Y | Native even | Native odd | Host even | Host odd |
| ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(bounds)}

## Evidence and reproduction

[The trunk routine](../native-code/x1/x1-actor-0e.md) uses D at the
child. The contact tail uses D at the body. A and index widths are
in bits. DBR is `$86` on the actor path. Child `+$07` is a 24-bit
Y position, `+$1C` a signed 16-bit upward velocity and `+$1E`
the one-byte gravity. The repeated sweep tests the previous marker
at `+$0E`. This comparison is specific to X1.

| Bus / headerless offset | A / index bits | Instruction | Effect |
| --- | --- | --- | --- |
{checks}

The late native branch uses the earlier zero-player-HP control
from u61. The host keeps a stationary player, fills the small
effect pool for the attached run and uses empty animation rectangles.
Neither scene measures the GPU, composited bursts or a live player's
release from the hold. The detached run isolates the child after
the owner starts defeat. It checks the receiver independently of
whether that hit is available in a particular playthrough.

The private image has SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`.
The .NET 9 Release build is `{host.BUILD}`, with assembly identifiers
and {len(host.SOURCES)} portable-symbol documents verified. The relevant code
was compared with `{host.REVISION}`, including player capture and
clock fragments and allowing the later X3 palette property on the
base boss. The {len(list(cases()))} host cases produced 3228 LF-terminated rows
with SHA-256 `{result.digest}`.

Set `XSHARP_TEST_ROM_X1` to the [private image](../native-code/README.md)
and `XSHARP_TEST_MAMMOTH_BUILD` to the trusted test output directory.

```sh
python -B tools/parity/native_x1_mammoth_trunk_clock.py --write
python -B tools/parity/test_x1_mammoth_trunk_clock.py -v
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--build", default=os.environ.get("XSHARP_TEST_MAMMOTH_BUILD"))
    args = parser.parse_args()
    if not args.build:
        parser.error("Supply the trusted Release test directory")
    image = asm.load_game("X1")
    data = {stage: room(image, stage) for stage in STAGES}
    observed = compare(data, host.commands(args.build, cases()))
    page = render(image, data, observed)
    if args.write:
        PAGE.write_text(page, encoding="utf-8", newline="\n")
    require(PAGE.read_text(encoding="utf-8") == page, "Regenerate B345 with --write")


if __name__ == "__main__":
    main()
