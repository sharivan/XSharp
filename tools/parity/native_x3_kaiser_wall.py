"""B195. X3 USA wall kick, charged shot and Kaiser Sigma's first landing.

These are independent CPU runs with 32 boss HP, normal weapons and no
contact injections. The supplied opening has a fixed camera and actor slots.
"""
import argparse
from copy import deepcopy
from dataclasses import dataclass
from struct import unpack

import annotated_routines as asm
from native_probe import C
from test_x3_kaiser_attacks import room_start
from test_x3_sigma_hits import BODY, LINKS, armed, inputs

DEST = asm.ROOT / "docs/parity/cloud-reviews/b195-kaiser-wall.md"
BUSTER = 0x10D8
EDGES = range(183, 210)
TARGETS = (BODY, *LINKS)


def controls(t, release):
    """Start charging on visit one. B is jump, Y is shot."""
    if type(t) is not int or t < 1 or type(release) is not int or release not in EDGES:
        raise ValueError("Invalid visit or release")
    mask = 0x4000 if t < release else 0
    if t <= 171:
        mask |= 0x0200
    if 176 <= t <= 186:
        mask |= 0x0100
    if 146 <= t <= 165 or 170 <= t <= 201:
        mask |= 0x8000
    return mask


def start(image):
    """Reuse the admission grants and copy the floor setup, without the upgrades."""
    p = armed(room_start(image))
    for a in (0x1FB2, 0x1FD1, 0x0A8E, 0x0A8F):
        p.put(a, 0)
    p.put(0x09FF, 11)
    for a in (0x09DD, 0x09FA):
        p.put(a, 1857, 2)
    return p


def box(p, slot):
    """Use the two signed center displacements and unsigned half extents in bank $06."""
    ptr = p.word(slot + 32)
    if not ptr or p.db != 6:
        raise ValueError("Missing collision descriptor")
    dx, dy, rx, ry = unpack("<bbBB", asm.read(p.image, 0x060000 | ptr, 4))
    flags = p.byte(slot + 17)
    return (p.word(slot + 5) + (-dx if flags & 64 else dx),
            p.word(slot + 8) + (-dy if flags & 128 else dy), rx, ry)


def gaps(a, b):
    """Signed edge separation. Zero still touches on that axis."""
    return tuple(abs(a[i]-b[i])-a[i+2]-b[i+2] for i in (0, 1))


@dataclass(frozen=True)
class Check:
    visit: int
    owner: int
    x: int
    y: int
    hitbox: int
    dx: int
    dy: int
    carry: bool


@dataclass(frozen=True)
class Shot:
    edge: int
    facing: int
    checks: tuple
    response: tuple
    hp: int
    flash: int
    state: int

    @property
    def accepted(self):
        return next((c for c in self.checks if c.carry), None)


class Observe:
    """Stop only at the end of the room pass. Record the live registers before execution."""
    def __init__(self, p):
        self.p = p
        self.checks = []
        self.response = []

    def __contains__(self, pc):
        if pc not in (0x04CBAE, 0x04CF0E):
            return pc == 0x009C54
        p = self.p
        if p.d not in TARGETS or p.x != BUSTER:
            return False
        if (p.m, p.ix, p.db, p.byte(BUSTER+10), p.word(BUSTER+32)) != (8, 16, 6, 3, 0xB867):
            raise ValueError("Unexpected widths or projectile descriptor")
        if pc == 0x04CBAE:
            dx, dy = gaps(box(p, p.d), box(p, p.x))
            carry = bool(p.p & C)
            if carry != (max(dx, dy) <= 0):
                raise ValueError("Box calculation disagrees with CPU carry")
            self.checks.append(Check(self.t, p.d, p.word(p.x+5), p.word(p.x+8),
                                     p.word(p.d+32), dx, dy, carry))
        else:
            self.response.append((p.d, p.y, p.byte(0x06E4A5+p.y)))
        return False

    def trial(self, edge):
        p = self.p
        for t in range(edge, edge+15):
            self.t = t
            inputs(p, t, controls(t, edge))
            p.run(0x009C40, stop=self, limit=35000)
            if p.word(BODY+5) != 1888 or p.word(BODY+8) != 2688 or p.byte(0x09FF) != 11:
                raise ValueError("Expected a stationary landing and no contact damage")
            if t == edge:
                facing = p.byte(BUSTER+17) & 64
            if self.response:
                if self.response[0][0] == BODY:
                    if 0x04CF44 not in p.trace or 0x04CF5C in p.trace:
                        raise ValueError("Expected full-health subtraction")
                elif 0x04CFEC not in p.trace:
                    raise ValueError("Expected linked-part reflection")
                break
        accepted = [c.owner for c in self.checks if c.carry]
        if len(accepted) > 1 or accepted != [a for a, _, _ in self.response]:
            raise ValueError("Unexpected receiver or column dispatch")
        return Shot(edge, facing, tuple(self.checks), tuple(self.response),
                    p.byte(BODY+39), p.byte(BODY+55), p.byte(BUSTER+1))


def measure(image):
    """Fork before the first release, preserving every earlier pad and actor update."""
    p = start(image)
    shots, poses = {}, {}
    for t in range(1, EDGES.stop):
        if t in EDGES:
            shots[t] = Observe(deepcopy(p)).trial(t)
        if t == EDGES.stop - 1:
            break
        inputs(p, t, controls(t, EDGES.stop-1))
        p.run(0x009C40, stop=(0x009C54,), limit=35000)
        poses[t] = (p.word(0x09DD), p.word(0x09E0), p.word(0x09DA), p.byte(0x09E9) & 64,
                    p.word(0x09F2), p.word(0x09F4))
        if p.byte(BODY+39) & 127 != 32 or p.byte(0x09FF) != 11:
            raise ValueError("Unexpected health change on shared approach")
    return shots, poses


def render(shots, poses):
    ascending = [n for n, row in shots.items() if row.accepted and row.accepted.owner == BODY and n < 195]
    descending = [n for n, row in shots.items() if row.accepted and row.accepted.owner == BODY and n >= 195]
    if ascending != list(range(184, 188)) or descending != list(range(201, 209)):
        raise ValueError("Recheck the two contact intervals")
    samples = []
    for edge in (184, 185, 186, 187, 188, 200, 201, 208, 209):
        row = shots[edge]
        hit = row.accepted
        dot = hit or next(c for c in row.checks if c.visit == edge + 5 and c.owner == BODY)
        result = ("Miss" if not hit else "Body" if dot.owner == BODY else "Part 2")
        samples.append(f"| {edge} | {dot.visit} | {dot.x},{dot.y} | {dot.dx},{dot.dy} | "
                       f"{result} | `${row.hp:02X}` |")
    approach = []
    for n in (145, 146, 165, 166, 170, 175, 182, 183, 184, 201):
        x, y, action, facing, vx, vy = poses[n]
        approach.append(f"| {n} | {x},{y} | `{action:04X}` | `{facing:02X}` | `{vx:04X},{vy:04X}` |")
    return f"""# B195 · Two release windows for a full charge against Kaiser

The right-facing shot can reach the body at 1888,2688 on the first
landing. In this X3 USA control, release Y on visits **184–187**
or **201–208** to take two HP. One visit after the second interval,
part `$44/02` reflects the shot. X starts grounded. The wall kick,
weapon flight and all rectangle tests run through the room update.
The boss has 32 HP and keeps the three linked actors.

## Ground to wall

Use the [opening control](../native-code/x3/x3-shared-059948.md)
with the stage 13 foreground and its three original allocations.
Follow [the attack](../native-code/x3/x3-shared-059c9d.md) from the first
combat update after opening visit 827. Supply X at 1857,2735 with 11 HP,
no upgrades and no stored shot. Set `$09CB` to the visit number modulo
256 and `$09CC` to the preceding count. Clear the transfer count,
six list counts, `$09D3` and `$1F38` before each pass. Run from
`$00:9C40` (file `$001C40`) to `$00:9C54` exclusive.

Hold left from 1 through 171, jump on 146–165 and 170–201,
and hold right on 176–186. Hold Y from 1 until the visit before
the chosen release. Release all other buttons. Only the Y release
changes between trials. The table follows the shared charge or
the still-held branch. Coordinates are integer positions at
`$09DD,$09E0`. The action is the little-endian word at `$09DA`,
facing is bit 6 of `$09E9` and speed words are the raw values
at `$09F2,$09F4`.

| Visit | X,Y | Action | Facing | Speeds |
| ---: | --- | --- | --- | --- |
{chr(10).join(approach)}

## Contact boundaries

Sweep all 27 releases from 183 through 209. For each, stop after
its first response or 15 room updates including release. Release 183 still sends
the shot left. All {sum(len(s.checks) for s in shots.values())} rectangle returns agree with the independent
box calculation. The gap is
the absolute center separation minus the sum of half extents in each
axis. A positive value misses. Zero still touches. The two misses
shown below use the body check five visits after release. The other
rows record the actual first response. Positions come from the
weapon slot `$10D8` before impact processing.

| Release | Check | Shot X,Y | Gaps X,Y | Receiver | Boss HP byte |
| ---: | ---: | --- | --- | --- | --- |
{chr(10).join(samples)}

The upward boundary is vertical. At release 187 the shot's lower
edge reaches 2640 exactly. At 188 it stays two pixels above. The
descending shot first reaches 2640 again at release 201.

At release 209, on visit 212, the shot's integer X is 1852.
Its center is 1847. The head is centered at 1876, so the separation
is 29 against a half-width sum of 28. The last part is centered at
1852,2684. Its vertical separation is 38 against a sum of 38.
That part accepts the overlap while the shot is still following
the muzzle. Release 208 holds the shot at Y 2643 before the first
eight-pixel advance. The part misses by three pixels and the next
X position, 1860, reaches the head.

## What the CPU reads

D selects the current receiver. X is `$10D8` at the weapon checks,
DBR is `$06`, and `+$20` on each actor is a 16-bit bank-relative
box pointer. The four bytes give signed displacements and unsigned
half extents. Bit 6 of the right-facing shot negates the stored +5.

| Source | Bus / headerless file | Raw displacement | Half extents |
| --- | --- | --- | --- |
| Full charge `$03` | `06:B867 / 033867` | +5,0 | 20,16 |
| Body `$0D18` | `06:EDA8 / 036DA8` | −12,−32 | 8,16 |
| Last part `$0DD8` | `06:EA3D / 036A3D` | −36,−4 | 16,22 |

The [rectangle routine](../native-code/x3/x3-buster-hit.md#04cc5c)
at `$04:CC5C` (file `$024C5C`) returns carry to
`$04:CBAE` (file `$024BAE`). The vertical comparison uses
16-bit A, X and Y, with D temporarily zero.

```asm
04:CD4D  LDA $02      ; sum of vertical half extents
04:CD4F  SEC
04:CD50  SBC $06      ; carry survives equality
04:CD52  INC A        ; count the touching pixel without changing carry
04:CD53  STA $06      ; inclusive vertical overlap
```

At `$04:CF0E` (file `$024F0E`) A is eight bits and X/Y are sixteen.
The [row reader](../native-code/x3/x3-shared-05953b.md) uses
`$06:E4A5,Y`. The body supplies Y `$04BD`. Column 3 at
`$06:E962` (file `$036962`) subtracts 2, leaving 30 HP with
the dirty bit and a 60-visit flash. The last part supplies Y
`$01C5`. Its `$06:E66A` (file `$03666A`) value `$80`
selects offset zero at `$04:CFE4` and the `$04:CFEC`
reflection handler. Weapon mode becomes 4. Body HP stays at 32.

## Engine comparison and limits

In XSharp `8a7af9301` the
[stage test](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Tests/DopplerSigmaStageTests.cs#L90-L122)
checks the four exposed responses and supplies both defeats.
The [head](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X3/DopplerSigma.cs#L134-L138),
[part 2](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X3/DopplerSigmaPart.cs#L75-L82)
and [inclusive comparison](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Players/X3BusterControl.cs#L99-L105)
agree with these box checks in source. The facing change, the last muzzle
Y and the first receiver at 187/188 and 208/209 still need a
managed test. PPU timing and complete battle parity remain open. X1 and
X2 use different final encounters and are outside this control.

Run `python -B tools/parity/native_x3_kaiser_wall.py` with the pinned
USA image in `XSHARP_TEST_ROM_X3`. Add `--write` to regenerate.
SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    report = render(*measure(asm.load_game("X3")))
    if args.write:
        DEST.write_text(report, encoding="utf-8")
    elif report != DEST.read_text(encoding="utf-8"):
        raise SystemExit("Kaiser wall contact report is stale")
    print("Verified 27 full-charge releases in the isolated room")


if __name__ == "__main__":
    main()
