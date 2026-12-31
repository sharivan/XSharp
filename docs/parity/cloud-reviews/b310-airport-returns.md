# B310 and B312 · Airport rail edges and passenger replacement

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`.
Stage 05 has two independent crossing groups. The small paired rails
are item `$0E`. The later lifts are `$0F`. **Only the latter try to
admit a Flamer**. A clear lift can miss its opportunity while the old
passenger's last links are disappearing.

The existing [gate and route tests](../../../tools/parity/test_x1_crossing_platforms.py)
cover all opening columns and paths. This study adds movement through
both live rail edges, terrain and opaque bounds, two-sided returns for
each lift, and the item/enemy order after a lethal hit. It uses the
native CPU and the authored [stage points](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/tools/levels/hooks/x1_crossings.py#L21-L43).
Coordinates are integer pixels. No input recording is required.

## B310 · Where the player is supported

Type 2 event #5 at `$85:91CE` (file `0291CE`), selector `$04`, argument
03, activates the [ten circuits](../native-code/x1/x1-pool-f336-0e.md).
The control crosses X255→256 and fixes the camera at (464,1040) for
the item sweep. Slot `$1778` starts at (560,1120) and moves up by one.
`$1718` starts at (624,1184) and moves down by one. These are the two
vertical legs near the middle of the pair.

* The stage foreground query `$84:90A0` returns material zero across
  68 distinct 16-pixel cells around the probes. This rules out a
  local solid cell at those samples. Player movement and scenery
  collision resolution are outside the item sweep.
* The first movement pose in both cases uses resource `$5A`, assembly
  `$5B` and OBJ 4 at priority 2. The CPU OAM writer emits 10 pieces.
  The 308 opaque pixels span X -15 through 14 and Y -16 through -1
  relative to the pivot. The first opaque row is 30 pixels wide.
* The primary descriptor `$86:DAAD` (file `035AAD`) centers on (0,−13)
  with half sizes (15,6). Its top is −19. The standing receiver
  `$86:A552` has half sizes (6,14) centered on (0,−1). Thus center
  separation **21** is inclusive at Y −32. At X 22 the top latch is clear.
* The second descriptor `$86:DAB1` (file `035AB1`) has half sizes
  (23,5) at (0,−13). Its flags extend to X 29 at Y −31. Only the
  primary test sets the rider. Keep the two rectangles separate.

The table gives player offsets from the translated deck immediately
before and after the two checks, initially with no rider. Both motion
directions agree after accounting for that first movement. Each
sample executes all ten items from `$80:D2F4` with the player box from
`$81:82F6`. The [descriptor controls](../../../tools/parity/test_x1_platform_contacts.py)
explain the vertical tie rule and the second flag.

| Before X, Y | After X, Y | $0BD4 | New +$2C |
| --- | --- | --- | ---: |
| -21, -32 | -21, -32 | `$04` | 1 |
| 21, -32 | 21, -32 | `$04` | 1 |
| 22, -32 | 22, -32 | `$00` | 0 |
| 20, -31 | 20, -32 | `$04` | 1 |
| 20, -30 | 21, -30 | `$C2` | 0 |
| -21, -31 | -21, -31 | `$81` | 0 |
| 21, -31 | 21, -31 | `$C2` | 0 |
| 22, -31 | 22, -31 | `$C0` | 0 |
| 24, -31 | 24, -31 | `$C0` | 0 |
| 29, -31 | 29, -31 | `$C0` | 0 |
| 30, -31 | 30, -31 | `$00` | 0 |
| 0, 8 | 0, 8 | `$08` | 0 |
| 0, 9 | 0, 9 | `$00` | 0 |

### One last carry on departure

Begin on either inclusive edge. Move the player one pixel outward on
the next visit. Reset the two player contact bytes before each pass,
retaining the actual rider latch, player Y and fractions `$40/$C0`.
[The transfer](../native-code/x1/x1-shared-84ab9f.md) still applies the
old deck displacement on the exit visit. The pass then clears the
latch. The following visit has no carry. On the rising deck the second
flag can reappear with no new support.

| Slot | Relative X | Exit Δ player Y | Exit relative Y | Next relative Y | Next $0BD4 |
| --- | --- | ---: | ---: | ---: | --- |
| `$1778` | -21 → -22 | -1 | -32 | -31 | `$80` |
| `$1778` | 21 → 22 | -1 | -32 | -31 | `$C0` |
| `$1718` | -21 → -22 | +1 | -32 | -33 | `$00` |
| `$1718` | 21 → 22 | +1 | -32 | -33 | `$00` |

In [PathPlatform at 79557df3a](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Objects/PathPlatform.cs#L128-L160) the circuit uses the
airport sheet but `GetHitbox` still spans ±24 horizontally. Its authored
offset is −13 and default half height 5, placing the top at −18. That
box extends nine pixels beyond the native primary half width. Check
the actual player resolver at offsets 21, 22 and 29 before and after
motion. Preserve the different primary size (24,5) for the later lifts.

## B312 · Who gets a passenger

The [crossings](../native-code/x1/x1-actor-flamer.md) at X1600 and X3424
use event selector `$04` with arguments 05 and 06. The controls use
#41 at `$85:92DF` (file `0292DF`) and #57 at `$85:9357` (file `029357`).
These create twelve item records in descending parameter order. The
parameter chooses motion. Passenger admission depends on the return
counter at `+$1F` and enemy pool state.

Start a fresh group per row and per direction. Hold the target outside
for ten item/enemy passes. Move the camera one pixel to change the
horizontal offset from 320 to 319 or from −65 to −64. The vertical
camera is 640 except for the off-route row 11, tested at zero. Both
directions admit the same target slot with an otherwise empty pool.
These are independent eligibility checks. They do not imply twelve
simultaneous enemies or natural camera access to row 11.

| Parameter | Item | Origin | Next lift Y | Next Flamer Y |
| ---: | --- | --- | ---: | ---: |
| 0 | `$1838` | 1968, 728 | 717 | 698 |
| 1 | `$1808` | 2048, 768 | 779 | 760 |
| 2 | `$17D8` | 2128, 864 | 853 | 834 |
| 3 | `$17A8` | 2224, 848 | 859 | 840 |
| 4 | `$1778` | 2304, 832 | 821 | 802 |
| 5 | `$1748` | 2624, 800 | 811 | 792 |
| 6 | `$1718` | 2720, 800 | 789 | 770 |
| 7 | `$16E8` | 2816, 832 | 843 | 824 |
| 8 | `$16B8` | 2912, 800 | 789 | 770 |
| 9 | `$1688` | 3024, 800 | 811 | 792 |
| 10 | `$1658` | 3120, 848 | 837 | 818 |
| 11 | `$1628` | 728, 2 | 13 | -6 |

The body is enemy `$38`, subtype `$80`, with the item address at `+$0C`.
Only its next pass copies X and Y−19. The wrapped signed Y of −6 in
the last synthetic control follows from the same subtraction. All
12 packaged lift points have origin, route, target name, segment and
initial duration, without passenger properties. [PathPlatformPoint](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Objects/PathPlatform.cs#L27-L39)
starts a platform. [Flamer](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X1/Enemies/Functional/Flamer.cs#L23-L57)
can follow a carrier. Neither reviewed method supplies the dynamic
return gate. Check spawning and binding in the packaged stage.

### When a vacancy is enough

Extend [the original handoff](../../../tools/parity/test_x1_flamer_handoff.py)
until two flame links exist. A centered normal pellet reduces six HP
to five in the control. With one HP supplied, it retires the mounted
body at u0. The first lift `$1838` stays active. The destruction request
uses a full small-effect bank and skips the standalone pickup path.

The camera starts one pixel farther left in the late branch. Both
branches move right one pixel per visit until X1729, when lift `$1808`
enters the margin. The item scan executes before the enemy scan. The
table records the return counter after that visit, calls to `$84:A1D0`
and `$82:8321`, and the remaining fading links **after** both scans.
Body X and Y are slot values, including stale coordinates on allocation.

| Branch | u | Camera X | +$1F | Searches | Allocations tried | Fading links | Body X, Y |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| early | 0 | 1718 | 20 | 0 | 0 | 2 | — |
| early | 10 | 1728 | 30 | 0 | 0 | 2 | — |
| early | 11 | 1729 | 0 | 1 | 0 | 0 | — |
| early | 12 | 1729 | 0 | 0 | 0 | 0 | — |
| early | 13 | 1728 | 1 | 0 | 0 | 0 | — |
| early | 22 | 1728 | 10 | 0 | 0 | 0 | — |
| early | 23 | 1729 | 0 | 1 | 1 | 0 | 1968, 690 |
| early | 24 | 1729 | 0 | 0 | 0 | 0 | 2048, 792 |
| late | 10 | 1727 | 30 | 0 | 0 | 2 | — |
| late | 11 | 1728 | 31 | 0 | 0 | 0 | — |
| late | 12 | 1729 | 0 | 1 | 1 | 0 | 1968, 690 |
| late | 13 | 1729 | 0 | 0 | 0 | 0 | 2048, 781 |

At u11 the search still sees the two links. Both disappear later that
same visit. The earlier branch has already consumed the opportunity.
Remaining in range on u12 gives no retry. Going one pixel outside for
ten visits and returning at u23 succeeds. The later branch enters at
u12 with no surviving link and allocates immediately. In both cases
the reused body slot retains (1968,690) for its initialization, then
follows the new carrier on the next dispatch.

A separate capacity control fills all 15 enemy slots with a different
ID. The first return calls the allocator and fails. Vacating slot
`$0FE8` on the next item sweep gives no retry until ten
outside visits and a fresh return. The successful request stores
`$1838` as the owner. The synthetic occupants never execute.

## Source checks and reproduction

The table gives accumulator/index widths in bits at each instruction.
DBR is `$86`. D names the current item or body. The link test is by ID,
independent of its health or fading state.

| Bus | Headerless offset | A/index | Instruction | Effect |
| --- | --- | --- | --- | --- |
| `83:F120` | `01F120` | 16/8 | `JSL $84AB77` | Test primary support after movement with D at the deck. |
| `83:F129` | `01F129` | 16/8 | `JSL $84AB4C` | Use the second box on the corrected player position. |
| `84:AB9F` | `022B9F` | 16/8 | `STA $0BB0` | Store the carried integer Y before clearing the old rider. |
| `84:ABF0` | `022BF0` | 8/16 | `STA $2C` | Set the next rider latch on top contact. |
| `83:F153` | `01F153` | 8/8 | `STZ $1F` | Consume this return before the counter and slot tests. |
| `83:F155` | `01F155` | 8/8 | `CMP #$0A` | Require at least ten outside visits. |
| `83:F15D` | `01F15D` | 8/8 | `JSL $84A1D0` | Find every occupied enemy $38, including fading links. |
| `83:F167` | `01F167` | 8/8 | `BCS $83:F184` | Carry set for Y ≥ 2 skips allocation. |
| `83:F169` | `01F169` | 8/8 | `JSL $828321` | Try the first free enemy slot. |
| `83:E099` | `01E099` | 16/16 | `SBC #$0013` | Subtract 19 from the attached lift Y, carry set at entry. |
| `83:E0D4` | `01E0D4` | 8/8 | `JML $828398` | Retire the mounted body while leaving the lift alive. |

Use the [private X1 image](../native-code/README.md). Run
`python -B tools/parity/native_x1_airport_returns.py --write` to
regenerate, omit `--write` to verify and run
`python -B tools/parity/test_x1_airport_returns.py` for regression checks.
This study compares native behavior with source and package fields.
A packaged host run, the exact reported camera path and final visual
parity remain open. No X2 or X3 behavior is inferred.
