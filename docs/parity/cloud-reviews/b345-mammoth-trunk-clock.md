# B345 · Flame Mammoth's trunk in both player profiles

**The ordinary X1 profile can leave the intact trunk opaque after
the body becomes transparent.** In the compiled control, the body's
local alpha reaches zero on u445. The child keeps alpha 255 and owns
its slot on all 158 visits through u602. With strict physics, both
visibility flags clear on u374, matching the cartridge. The strict
child still misses the body's color change before that cutoff.

These observations give [R198](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r198-flame-mammoth-rematch-trunk-retirement-b345) a concrete profile and fade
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
[CombatContact](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Controllers/FlameMammothControl.cs#L420-L450)
and calls the resulting [child update and defeat entry](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Mammoth.cs#L206-L250).
The fixture seeds the impact visibility rule, holds the camera
fixed and omits unrelated AI, map changes and weapon acquisition.
It invokes the actual host freeze callback, child dispatcher,
motion and event-based pool release.

## Intact trunk · timing and color

On the lethal cut the host requests selector 21 and calls `Die`.
The native child receives one ordinary update on u1 before the
restricted sweep at u2–61. Its image changes on u64. The host
[freeze gate](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/X1TransferTiming.cs#L319-L340) suppresses
the child on the hit and through u60, leaving it one update short.
Both profiles first bind image 49 on u65. The strict
[retirement predicate](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Mammoth.cs#L38-L43) sees the updated
counter 314 on u374. The actor's `DeathEvent` releases the child
slot within that visit. The native owner itself lasts until u504.

| u | Native body / child queues | Child image | Strict flags | Strict image | Ordinary flags |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 0 / 1 | 48 | 0 / 1 | 48 | 1 / 1 |
| 1 | 1 / 1 | 48 | 1 / 1 | 48 | 1 / 1 |
| 61 | 1 / 1 | 48 | 1 / 1 | 48 | 1 / 1 |
| 63 | 1 / 1 | 48 | 1 / 1 | 48 | 1 / 1 |
| 64 | 1 / 1 | 49 | 1 / 1 | 48 | 1 / 1 |
| 65 | 1 / 1 | 49 | 1 / 1 | 49 | 1 / 1 |
| 193 | 1 / 1 | 49 | 1 / 1 | 49 | 1 / 1 |
| 253 | 1 / 1 | 49 | 1 / 1 | 49 | 1 / 1 |
| 344 | 1 / 1 | 49 | 1 / 1 | 49 | 1 / 1 |
| 373 | 1 / 1 | 49 | 1 / 1 | 49 | 1 / 1 |
| 374 | 0 / 0 | — | 0 / 0 | — | 1 / 1 |

The [attached copy](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/MammothShot.cs#L196-L217) transfers
the palette name. The [animation draw path](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Graphics/Animation.cs#L354-L384)
passes each sprite's own fade control. The table samples
[FadingControl.Apply](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/FadingControl.cs#L24-L44) on an opaque
neutral input of 128. Values are local to the two sprites. Each pair
gives body first, then child. A dash in the OBJ column means that
no uniform palette assertion is made for that visit.

| u | Native common channel × 8 | Strict gray | Ordinary gray | Ordinary alpha |
| ---: | ---: | ---: | ---: | ---: |
| 61 | — | 128 / 128 | 128 / 128 | 255 / 255 |
| 193 | — | 124 / 128 | 128 / 128 | 255 / 255 |
| 253 | 0 | 0 / 128 | 69 / 128 | 255 / 255 |
| 344 | 8 | 8 / 128 | 0 / 128 | 255 / 255 |
| 373 | 240 | 240 / 128 | 0 / 128 | 255 / 255 |
| 374 | — | — | 0 / 128 | 255 / 255 |
| 416 | — | — | 0 / 128 | 255 / 255 |
| 417 | — | — | 0 / 128 | 246 / 255 |
| 430 | — | — | 0 / 128 | 132 / 255 |
| 444 | — | — | 0 / 128 | 9 / 255 |
| 445 | — | — | 0 / 128 | 0 / 255 |
| 602 | — | — | 0 / 128 | 0 / 255 |

At u253, u344 and u373 the packed body and trunk pieces all use
OBJ 4. Every nontransparent entry in the native shadow at `$0480`
has equal channels of 0, 1 and 30 respectively on those visits.
The strict body reaches those values on the host scale. The
trunk stays at 128. Under the ordinary profile, the
[body fade](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L452-L510)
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
| 421 | 420 | -1 | 40704 / 1 / 1 | 40976 / 0 / 1 | 1 |
| 421 | 421 | 0 | 40976 / 1 / 1 | 40976 / 0 / 1 | 1 |
| 421 | 422 | 1 | 41264 / 0 / 1 | 40976 / 0 / 1 | 1 |
| 421 | 481 | 60 | 41264 / 0 / 1 | 40976 / 0 / 1 | 1 |
| 421 | 482 | 61 | 41264 / 0 / 1 | 41264 / 0 / 1 | 1 |
| 421 | 483 | 62 | 41568 / 1 / 1 | 41568 / 1 / 1 | 0 |
| 421 | 517 | 96 | 61424 / 1 / 1 | 61424 / 1 / 1 | 0 |
| 421 | 518 | 97 | 62288 / 0 / 1 | 62288 / 0 / 1 | 1 |
| 421 | 519 | 98 | 63168 / 0 / 0 | 63168 / 1 / 1 | 0 |
| 421 | 521 | 100 | — | 64976 / 1 / 1 | 0 |
| 421 | 522 | 101 | — | 65904 / 0 / 0 | 1 |
| 422 | 420 | -2 | 40704 / 1 / 1 | 40976 / 0 / 1 | 1 |
| 422 | 422 | 0 | 41264 / 0 / 1 | 41264 / 1 / 1 | 0 |
| 422 | 423 | 1 | 41568 / 1 / 1 | 41264 / 1 / 1 | 0 |
| 422 | 482 | 60 | 41568 / 1 / 1 | 41264 / 1 / 1 | 0 |
| 422 | 483 | 61 | 41568 / 1 / 1 | 41568 / 1 / 1 | 0 |
| 422 | 484 | 62 | 41888 / 0 / 1 | 41888 / 0 / 1 | 1 |
| 422 | 517 | 95 | 61424 / 1 / 1 | 61424 / 1 / 1 | 0 |
| 422 | 518 | 96 | 62288 / 0 / 1 | 62288 / 0 / 1 | 1 |
| 422 | 519 | 97 | 63168 / 0 / 0 | 63168 / 1 / 1 | 0 |
| 422 | 521 | 99 | — | 64976 / 1 / 1 | 0 |
| 422 | 522 | 100 | — | 65904 / 0 / 0 | 1 |

- On t420 the ROM schedules phase `$0A` but finishes image 13 at
  Y 159. Selector 18, image 63 and the first 272-subpixel fall wait
  until t421. The compiled [Follow and OnThink](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/MammothShot.cs#L196-L241)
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
| -8193 | 0 | 1 | 0 | 1 | 1 |
| -8192 | 0 | 1 | 1 | 1 | 1 |
| 73727 | 0 | 1 | 1 | 1 | 1 |
| 73728 | 0 | 1 | 0 | 1 | 1 |
| 0 | -4097 | 1 | 0 | 1 | 1 |
| 0 | -4096 | 1 | 1 | 1 | 1 |
| 0 | 61439 | 1 | 1 | 1 | 1 |
| 0 | 61440 | 1 | 0 | 1 | 1 |
| 0 | 65536 | 1 | 0 | 1 | 1 |
| 0 | 65537 | 1 | 0 | 0 | 0 |

## Evidence and reproduction

[The trunk routine](../native-code/x1/x1-actor-0e.md) uses D at the
child. The contact tail uses D at the body. A and index widths are
in bits. DBR is `$86` on the actor path. Child `+$07` is a 24-bit
Y position, `+$1C` a signed 16-bit upward velocity and `+$1E`
the one-byte gravity. The repeated sweep tests the previous marker
at `+$0E`. This comparison is specific to X1.

| Bus / headerless offset | A / index bits | Instruction | Effect |
| --- | --- | --- | --- |
| `87:934F` / `03934F` | 8/8 | `RTL ` | Lethal path returns without a body submission or strength decrement. |
| `87:936D` / `03936D` | 8/8 | `DEC $36` | A surviving cut consumes one strength unit. |
| `82:963F` / `01163F` | 8/16 | `LDX $0C` | Follow the child +$0C word to the body. |
| `82:9644` / `011644` | 8/16 | `BNE $82:964F` | Z clear on parent +$36 enters the attached copy. |
| `82:9648` / `011648` | 8/16 | `STA $01` | Zero strength schedules $0A for the next visit. |
| `82:9661` / `011661` | 8/16 | `STA $11` | Attached child takes the parent attribute byte. |
| `82:9601` / `011601` | 8/8 | `BCS $82:9607` | C set from the $14 comparison releases the attached child. |
| `82:9618` / `011618` | 16/8 | `STA $1C` | Store $FF00 as signed upward velocity. |
| `82:961E` / `01161E` | 8/8 | `STA $1E` | Store gravity $10. |
| `82:9626` / `011626` | 8/8 | `JSL $8281E8` | Update velocity before moving in 1/256 pixel units. |
| `82:962E` / `01162E` | 8/8 | `BCC $82:963C` | C clear after LSR of $0B9C skips submission and removal. |
| `82:80C0` / `0100C0` | 16/8 | `CMP #$0140` | Compare biased camera X against 320 unsigned. |
| `82:80CF` / `0100CF` | 16/8 | `CMP #$0100` | Compare biased camera Y against 256 unsigned. |
| `82:9638` / `011638` | 8/8 | `JML $828398` | Zero draw marker releases the detached slot. |

The late native branch uses the earlier zero-player-HP control
from u61. The host keeps a stationary player, fills the small
effect pool for the attached run and uses empty animation rectangles.
Neither scene measures the GPU, composited bursts or a live player's
release from the hold. The detached run isolates the child after
the owner starts defeat. It checks the receiver independently of
whether that hit is available in a particular playthrough.

The private image has SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`.
The .NET 9 Release build is `ce0f310a6cdcdf87e155493f6df2f85840e8997f`, with assembly identifiers
and 32 portable-symbol documents verified. The relevant code
was compared with `8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b`, including player capture and
clock fragments and allowing the later X3 palette property on the
base boss. The 56 host cases produced 3228 LF-terminated rows
with SHA-256 `bc11244670ee702f2b2e9ca8e7003e216e1ff0c4e32c842421901dfb03c5dcd0`.

Set `XSHARP_TEST_ROM_X1` to the [private image](../native-code/README.md)
and `XSHARP_TEST_MAMMOTH_BUILD` to the trusted test output directory.

```sh
python -B tools/parity/native_x1_mammoth_trunk_clock.py --write
python -B tools/parity/test_x1_mammoth_trunk_clock.py -v
```
