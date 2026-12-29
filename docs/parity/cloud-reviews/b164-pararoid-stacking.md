# B164 and B165 · X2 USA, the S-38 settling timer also gates the parasite

**The first skipped request in the aligned opening is visit 2476.**
The seven main parts retain their order through both directions of a
turn. The parasite changes lists as it attaches, then changes facing
one visit later than the moving chassis.

## Coordinates and scope

The [CPU control](../../../tools/parity/test_x2_pararoid_stacking.py)
uses the [aligned fixtures](../../../tools/parity/test_x2_pararoid_tube.py).
Stage 01 event 62 at `$29:D7FB` starts with camera (2816, 256).
Event 118 at `$29:D998` starts with camera (3840, 1792). Both begin
at test visit 2197. The first uses the existing two jump checks and
the second uses neutral input. Each visit executes the player and
actor pass before a separate command check on a copy of low WRAM.
The two turn and omission controls use isolated enemy passes.

For the **first** fixture from visit 2198, subtract 2132 to compare
opening milestones with the [synthetic continuation](b94-moth-approach.md)
after the end of Slope Jumps. The earlier continuous approach admits
the marker on +17, allocates on +18 and first queues the nine children
on +26. The aligned control starts directly in the room. Its position,
clock and resource setup differ. Its visit numbers cannot identify a
private screenshot. Use the active logic counter at the queue decision
when checking a particular display. [B95](b95-moth-parts.md) separates
the camera on entry from the one used to pack each command.

## The first omission and the small attached pose

The parasite is `$0D18`. At `$01:C8F5` a probe of material `$3B`
moves substep 6 to 8. `$01:C903` sets +`$2C` to 60. On subsequent
visits `$01:C906` decrements it before testing for zero.
[`$01:C347..356`](../native-code/x2/x2-actor-pararoid-s38.md)
also uses this byte to bypass `$00:D859` on odd `$09CC`. The pool
already cleared the high bit of +`$0E` before calling the actor.

| Visit | Aligned step | Parasite change | List and cursor result |
|---:|---:|---|---|
| 2197 | | Chassis and children initialized | Only the nine children enter |
| 2198 / 2270 / 2343 | +66 / +138 / +211 | Tube poses B9 / BA / BB | Selector 00, 1 / 8 / 19 committed objects |
| 2416 | +284 | Replacement and rising pose AD | Selector 00, 16 objects |
| 2438 | +306 | Falling substep 6 | Still 16 |
| 2475 | +343 | (3017, 443), wait 60, tick 122 | +0E=81, 16 |
| 2476 | +344 | Same integer position, wait 59, tick 123 | +0E=01, no list write |
| 2477 | +345 | Wait 58, tick 124 | +0E=81, 16 |
| 2534 / 2535 | +402 / +403 | Wait 1 / 0, release on zero | Omitted / last large submission |
| 2536 | +404 | (3022, 444), attached pose C7 | Selector 06, two objects after the seven |
| 2541 / 2548 | +409 / +416 | C8 / C9 | Still two, facing bit set |
| 2549 | +417 | First left-facing C9 | Same list and pose, facing bit clears |

This yields 30 omissions on alternate visits from 2476 through 2534.
Forking the same post-2475 state with consecutive clock seeds produces
wait 59 and (3017, 443) in both branches. Only the even tick reaches
the parasite admission routine. The aligned CSV tick is supplied before
the complete scheduler pass. Its 2198 value 100 becomes 101 by the actor
pass. The independent `$D1C1` controls enter without that increment.

Two additional pieces use selector 02. Count H=0 at 2536 for marker
62 and 2199 for marker 118. `$0F58` (14/06) moves from pose 86 to 87
at H+5 and 88 at H+11. `$0F98` (15/0C) moves from B2 to B3 at H+7
and B4 at H+15. On H+19 and H+25 respectively `$00:DB5C` clears
the corresponding header. In room one the same visits 2555 and 2561
still pass the admission tail. The command loses those entries on
2556 and 2562. In room two they retire at 2218 and 2224 before either
passes the vertical test.

## Which arm is on which side of the center in the command

The [probe](../../../tools/parity/native_x2_pararoid_stacking.py) compares
writes, the six lists at `$00:D291`, every X register at `$00:D42A`,
the split attribute fields of the packed record and successful CX4
cursor increments. `$00:D88F` dispatches selectors 0A, 00, 02, 04, 06,
08 to lists 0700, 0740, 0780, 07C0, 0800, 0840 in consumption order.
Three lists precede the fixed group and player. The other three follow.
Actor addresses enter each list in dispatch order. The selector and
the two groups of bits copied from +`$11` are separate controls.

On 2197 the seven writes at `$00:D8E6` precede the two at `$00:D8D1`.
The packer consumes the latter two first. After attachment the
parasite's `$00:D8FB` write precedes the seven but is packed after them.
The chassis `$0D58` (14/00 or 14/02) supplies history and motion and
has no direct submission. The following offsets count committed objects
from the first of the seven in the initial fully admitted pose.

| Order in 07C0 | Slot | ID/subtype | Role | Integer history delay | Cursor offsets | First moving pose age |
|---:|---|---|---|---:|---|---:|
| 1 | 0D98 | 15/00 | Upper guard | 1 | 0–3 | 12 |
| 2 | 0DD8 | 15/02 | Side before center | 1 | 4–7 | 12 |
| 3 | 0E18 | 15/06 | Arm with contact descriptor C411 | 2 | 8–9 | 13 |
| 4 | 0E58 | 14/04 | Center | 0 | 10–21 | 11 |
| 5 | 0E98 | 15/04 | Side after center | 1 | 22–27 | 12 |
| 6 | 0ED8 | 15/08 | Arm with contact descriptor C407 | 2 | 28–29 | 13 |
| 7 | 0F18 | 15/0A | Feet | 0 | 30–40 | 12 |

Age zero is the chassis switch to action 06 at 2799 or 2566.
At ages 3 and 19 the chassis changes pose. The parts select sequences
at 4 and 20. The first frame changes are staggered as above. At age
20 all seven reach the rising poses. The parasite changes C9 to CC
at age 12 and to CD at 21. These are neutral controls. In the
[full fight](b96-moth-finish.md) the center has already taken fire.

The [room-two control](b95-moth-underground.md) separates the same
parts at the vertical edge. On 2388 the center and feet enter.
They commit six and zero respectively. Three one-step followers
and the parasite enter on 2389. Both arms enter on 2390 with zero
commits. The first positive counts are 2406 for 15/06 and 2422 for
15/08. The feet first commit at 2424.

## Turn and omission controls

* One pixel changes the first turn in each room. Set player X to
  chassis X minus one or to exact equality. The latter changes bit
  six of the chassis and all seven packed records on age 1. The
  parasite's record follows on age 2. Horizontal speed is zero on
  age 1 and becomes −140 or +140 subpixels per visit on age 2.
* After the right turn in room two, hold X at the starting chassis
  X minus 89 from age 3. The seven turn back at 279 and the parasite
  at 280. List offsets and relative order survive both turns. The
  integer position histories of the arms do not delay their direction.
* Set only +`$37` of 15/06 to one. On an odd actor tick that arm
  skips `$00:D859`. Every later command ordinal falls by one and
  every later cursor by two. Both packets match on an even tick.
  Instead changing only its selector to 06 places it after the
  parasite, without moving its actor dispatch.
* For a controlled recycled record, switch an initialized 15/06
  to falling and run its own controller until it retires on visit 28.
  Place the resulting free record into one child slot at a time
  before the same first-room allocation. The six main 15 variants
  clear +`$37`. Both 14 variants retain its value one and still
  enter on both parities. **Only 15/0C loses the odd request.**
  [`$04:914E`](../native-code/x2/x2-actor-15.md) reads its inherited
  byte. The second word of the old list still contains the slot while
  its length has fallen to one. This is a synthetic reuse case.

## Compiled comparison and limits

At [ca446c28](https://github.com/sharivan/XSharp/tree/ca446c283199bf107b5a92f8aff9a1259dec39bd) the [managed control](../../../tools/parity/test_x2_pararoid_stacking_managed.py)
compares 338 calls to `PararoidS38Opening.Advance` with the recorded
substeps, coordinates and pose indices. It also checks the wait
counter. The caller `PararoidS38.UpdateController` supplies a literal
true to `Sprite.Visible` after advancing the opening. The native
first omitted request at 2476 has matching motion and timer state.
The compiled check observes the actor setter only. A renderer or
another pass may still affect visibility.

On the [independent display path](b164-pararoid-display.md) the
first omitted command at +344 leaves no D18 points on display
913. At +404 the new pose still occupies two OAM slots. E58
and D98 together cover 48 of its 68 opaque points.

A faithful ordering test should tag 15/06 and 15/08 by subtype in
both directions. Controller priority and creation order alone do not
establish the final pixel winner. In particular, the room fixture
does not reproduce all six low attribute bits of the stage route.
A clipped object, an omitted request, a smaller pose and a covered
pixel require independent evidence. This check stops at command
construction and cursor movement. It cannot identify the first
visible scanline, background coverage, OAM upload or displayed
picture.

Run `python -m unittest test_x2_pararoid_stacking test_x2_pararoid_stacking_managed`
in `tools/parity`. Supply the approved USA image in `XSHARP_TEST_ROM_X2`
and, for the compiled comparison only, .NET 9 and the `ca446c28`
test output directory in `XSHARP_TEST_CA_BUILD`. The check reads
the DLL and portable PDB pair and verifies five source hashes from
the pinned Git revision. The [packing controls](../../../tools/parity/test_native_obj_order.py)
also exercise priority, transparency, clipping and both mirror bits
on synthetic poses in X1, X2 and X3.
