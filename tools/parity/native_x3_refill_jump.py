"""B99. X3 USA ordinary health collection on the rising branch of a ground jump."""
import argparse
from copy import deepcopy
from dataclasses import dataclass

import annotated_routines as asm
from test_x3_bank01_pickups import ITEM, foreground
from test_x3_player_actions import D, available, player

DEST = asm.ROOT / "docs/parity/cloud-reviews/b99-x3-rising-refill.md"
SIZES = {2: 0x81, 8: 0x80}
POLICIES = ("hold", "early", "release", "fresh", "later")
WATCH = (0x048213, 0x04822B, 0x048238, 0x048467, 0x04847C, 0x0484B0, 0x0484CE, 0x0484DA,
         0x01D82D, 0x04D115, 0x01D8ED, 0x01D91C, 0x04D155, 0x04D15C, 0x04B58A)


@dataclass(frozen=True)
class Visit:
    t: int
    y: int
    vy: int
    move: int
    pose: tuple
    hp: int
    bias: int
    mapped: tuple
    pending: int
    saved: tuple
    frozen: int
    item: tuple
    order: tuple
    action_writes: tuple
    images: tuple


def room(image):
    """Use the stage and camera of the quarter-HP idle control."""
    p = player(image, x=6290, y=1711, stage=6, base=foreground(image, 6, 6))
    for a in (0x1E5D, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 6144, 2)
    for a in (0x1E60, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 1536, 2)
    for a, v in ((0x1F18, 6), (D+43, 4), (D+0x67, 3), (D+39, 4), (0x7EFFC2, 32)):
        p.put(a, v)
    p.put(0x7EFFC0, 0x8040, 2)
    return p


def button(t, policy, contact, release):
    if policy not in POLICIES:
        raise ValueError("Unknown pad control")
    if t < 0:
        return 0
    if policy in ("early", "fresh") and contact is not None:
        if policy == "early" or release is None:
            return 0
    if release is not None and (policy == "release" or policy == "later" and t > release+1):
        return 0
    return 0x8000


def observe(p, t):
    if (p.word(D+5), p.byte(D+4), p.word(D+26)) != (6290, 0, 0):
        raise ValueError("Unexpected steering")
    pose = p.word(D+20), p.byte(D+23) & 127, p.byte(D+19)
    saved = p.byte(0x0A42), p.byte(0x0A7E), p.byte(0x0A7D) & 128
    item = p.word(ITEM), p.word(ITEM+2), p.byte(ITEM+38), p.byte(ITEM+39), p.word(ITEM+8)
    return Visit(t, p.word(D+8)*256+p.byte(D+7), p.word(D+28), p.word(D+2), pose,
                 p.byte(D+39) & 127, p.byte(D+0x73), (p.word(D+54), p.word(D+58)),
                 p.byte(0x0A7B), saved, p.byte(0x1F28), item,
                 tuple(pc for pc in p.trace if pc in WATCH),
                 tuple(v for addr, v in p.writes if addr & 65535 == D+2),
                 tuple(v & 127 for addr, v in p.writes if addr & 65535 == D+23))


def route(base, gain, policy):
    """Supply only a falling item, a pad and ordinary queue grants. Leave contact to the CPU."""
    if gain not in (0, *SIZES) or policy not in POLICIES:
        raise ValueError("Bad item or control")
    p = deepcopy(base)
    steps = {}
    contact = release = None
    for t in range(-10, 52):
        if t == 0 and gain:
            if p.byte(ITEM):
                raise ValueError("Item slot occupied")
            p.put(ITEM, 1)
            p.put(ITEM+10, 2 | SIZES[gain] << 8, 2)
            p.put(ITEM+5, 6290, 2)
            p.put(ITEM+8, 1666, 2)
        available(p)
        p.put(0x09CB, t+10)
        p.put(0x09CC, t+10)
        p.put(0xA8, button(t, policy, contact, release), 2)
        p.run(0x009C40, stop=(0x009C54,), limit=33000)
        if 0x01D82D in p.trace:
            if contact is not None or 0x04CC5C not in p.trace:
                raise ValueError("Unexpected item contact")
            contact = t
        if 0x01D91C in p.trace:
            if release is not None or contact is None:
                raise ValueError("Unexpected release order")
            release = t
        steps[t] = observe(p, t)
        if (release is not None and t == release+4) or (gain == 0 and t == 12):
            return contact, release, steps
    raise ValueError("Expected pickup and release")


def measure(image):
    base = room(image)
    control = route(base, 0, "hold")[2]
    data = {(gain, policy): route(base, gain, policy) for gain in SIZES for policy in POLICIES}
    return control, data


def render(control, data):
    table = []
    for size in SIZES:
        c, r, held = data[size, "hold"]
        dropped = data[size, "release"][2]
        for label, row in (("Contact", held[c]), ("Release", held[r]),
                           ("Keep B", held[r+1]), ("Let go", dropped[r+1]),
                           ("No pickup", control[c+1])):
            script, index, left = row.pose
            table.append(f"| {size} | {label} | {row.t} | {row.hp} | `{row.move:04X}` | "
                         f"{row.y//256}+{row.y%256}/256 | `{row.vy:04X}` | "
                         f"`{script:04X}` | {index},{left} |")
    return f"""# B99 · X3 ascending jump after an ordinary health refill

**The ascent resumes at its saved speed with a fresh animation.**
Holding B gives image 23 with three ticks remaining after the first
free player update. Releasing B for that update gives image 25 with
three ticks remaining. In both cases the CPU first selects the jump
entry. This control covers a regular ground jump with an ordinary
small or large health item and no weapon in use.

## Two contacts on the same jump

Use stage 6 with X at 6290,1711, HP 4/16 and the camera at 6144,1536,
as in the [standing control](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/tools/parity/test_x3_health_stance.py).
Supply ten neutral updates. Visit 0 presses B and admits item `$02`
at 6290,1666 in `$1518` with parameter `$81` or `$80`. Neither
actor is repositioned after admission. The larger item passes
the overlap test one visit sooner. The four-visit awards run
from 10 to 14 for the smaller item and 9 to 37 for the larger.

Read action and step as one word at `$09DA`, Y at `$09DF–E1`,
and the upward-positive speed at `$09F4`. The image comes from
the low seven bits of `$09EF`, the countdown from `$09EB` and
the active script from `$09EC` in bank `$3F`. The no-pickup
control samples the next motion after the matching contact visit.

| Gain | Sample | Visit | HP | Action | Y | Speed | Script | Image,ticks |
| ---: | --- | ---: | ---: | --- | --- | --- | --- | --- |
{chr(10).join(table)}

The control without a pickup matches the resumed position and
velocity when B stays down. Its image is still 24, one cell farther
along. In both pickup runs the existing image and timer stay fixed
through the final award **and** release. The quarter-HP bias at
`$0A4B` clears during the hold. It cannot explain the new air cell.

## Which input matters

The player precedes the item in the room pass at `$00:9C40`
(file `$001C40`). At contact, `$01:D8C2` (file `$00D8C2`)
calls [the hold writer](../native-code/x3/x3-boss-door.md#04d10f).
It saves action 6 at `$0A42` and step 2 at `$0A7E`, then queues
`$98` at `$0A7B`. The next player visit consumes the request.
The [award path](../native-code/x3/x3-sub-tanks.md#01d8c7)
uses the item countdown at `$153E` and remaining budget at `$153F`.

On release, `$01:D91C` calls `$04:D130` (file `$025130`).
That queues `$86` and `$04:D15C` keeps bit 7 of `$0A7D` clear.
The saved 2 stays in memory. The player consumes the pending action
one visit later with step **zero**. At `$04:845E` X indexes words
at `$04:8461` (file `$020461`) using the step as a byte offset.
The first word selects `$04:8467`. Offset 2 would skip the restart.

```asm
; D = $09D8, DBR = $06, A and index registers eight bits
04:8467  LDA #$02
04:8469  STA $03        ; ongoing jump for the following update
; ... sheet setup and steering ...
04:8477  LDA #$01
04:8479  CLC
04:847A  ADC $6F        ; $50 here, giving selector $51
04:847C  JSR $B8F4      ; install the first rise cell
; ... no ceiling, stored upward speed is positive ...
04:84AA  LDA $37        ; mapped held buttons
04:84AC  BIT #$80       ; Z is set if B is up
04:84AE  BNE $04:84B6   ; keep rising when B is down
04:84B0  JSR $A75B      ; otherwise install action $08
04:84B3  JMP $84DA      ; enter fall in this same visit
```

The first free update gives the same rise for B held throughout and
for B pressed again only on that update. Letting go one visit after
contact or on the first free update gives the same fall. The latter
writes both 6 and 8 at `$09DA` and both 23 and 25 at `$09EF`
after masking. Only the last pair remains at the end of the pass.
Delaying release by one more update yields one motion upward first.
See [jump release](../native-code/x3/x3-air-dash.md#0484aa).

## Engine handoff and limits

XSharp `8a7af9301`
[handles the standing and falling resets](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/PlayerX3HeartTank.cs#L14-L33).
The normal rising case returns at the falling test. Its
[air presentation](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/PlayerX1AirPresentation.cs#L81-L104)
uses [JumpScriptAge](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Player.cs#L427-L435).
Check whether the old age survives and continues to image 24 when
the original has returned to 23. The prediction comes from source.
No managed run or image comparison is claimed. This control uses
a static floor. Moving platforms, other jump types and the field
route remain open. [The X2 idle result](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/ordinary-health-recovery.md)
retains its active step. No X1 or X2 airborne rule follows from X3.

Run `python -B tools/parity/native_x3_refill_jump.py` with the pinned
X3 USA image in `XSHARP_TEST_ROM_X3`. Add `--write` to regenerate.
SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    text = render(*measure(asm.load_game("X3")))
    if args.write:
        DEST.write_text(text, encoding="utf-8")
    elif text != DEST.read_text(encoding="utf-8"):
        raise SystemExit("The X3 rising refill report is stale")
    print("Verified the control and both item sizes across five input variants")


if __name__ == "__main__":
    main()
