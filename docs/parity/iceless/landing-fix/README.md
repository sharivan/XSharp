# Strict X1 floor contact, landing and a separate native platform carry

The [heart acquisition correction](../heart-fix/README.md) matched motion through
318. After restoration, position differed by one horizontal pixel at319; stored
vertical speed differed at323. These have different causes.

## Falling and landing evidence

`../landing-source.json` retains reviewed raw USA1.0/Rev1 bytes. Native floor
sampling at`$84:9242` tests the current integer center, left and right. The dispatch
at`$84:95C4` records contact; flat-floor pushout at`$84:96B5` writes only integer Y.
The existing fractional byte and stored fall velocity survive that correction.
The falling controller at`$81:8561` consumes that preceding contact next update.
Landing at`$81:85FF` initializes four updates, consumes the first immediately,
and returns idle at zero. Idle initialization subsequently clears stored speed.

Strict X1 now selects the existing deferred flat/top-ladder floor policies,
inclusive integer floor probes and controller-owned landing countdown. General
X1, X2 and X3 defaults remain unchanged. The30-state native319..348 fixture tests
falling, contact, fraction-preserving pushout, stationary landing and idle.
The existing dash-jump clip111..120 now imports its native initial floor latch04
in addition to its pose and velocity; this is one-time fixture initialization.

## The horizontal pixel belongs to a native actor

A new narrow read-only CPU write trace identifies the writer at319. The player's
own integration preserves X416968/256. The platform rider helper then writes
integer X1629 instead of1628, retaining fraction200/256. Its reported post-write
PC is`84ABA0`, direct page`0EA8`, through mirrored WRAM address`860BAD`.

The retained original states establish the chain:

1. At228, slot`0EA8` is inactive but retains contact byte`2C=80` from actor3F.
2. At229 it is reused for Hover Platform16, variant01. The old contact remains.
3. Heart acquisition freezes its initialization until318. The initializer sets
   speed0180 but does not clear2C; its old integer X becomes1462.
4. At319 it moves1462 to1463 before the rider helper consumes2C. The helper adds
   that one-pixel delta to X, although X is nowhere near the platform.
5. The helper then refreshes contact and clears2C, so this false carry occurs once.

USA1.0`$87:97B0` retains the initializer, `$87:97F7` the move/helper order and
`$84:AB77` the old-contact carry; the corresponding Rev1 helper starts`84AB81`.
This is not a jump acceleration or a reason to offset every falling player.
The original aligned host lacked the saved slot contents. The current
saved-state path below imports the retired slot bytes and checks this
case independently of ordinary movement.

`position-writes.csv` and`position-write-metadata.json` retain the direct trace.
The tooling option`--position-write-window FIRST LAST` registers CPU write callbacks
only in the requested interval. It does not replace input or write memory.
The repeated complete player trace and low-WRAM dump hashes match the previously
retained capture exactly. BSNESv115+ was necessary to replay this existing movie's
embedded BSNES state; new independent X1 investigations still use Snes9x. The
emulator ran muted on the existing private non-input desktop launcher.

See the [cross-game review](../../../physics-cross-game-calibration.md) before
promoting physics defaults. Slot-residue compatibility is separate from ordinary
movement and must not become the general engine behavior by accident.

## Saved-state playback, December 24

The [production regression](../../../../tools/parity/run_x1_validated_replay.py)
now starts from the embedded state through `playdemo ... partial`. The host
uses the strict X1 profiles, original object slots, muted channels and the
imported stage. Neither the reference clock nor per-frame state corrections
drive gameplay. The retained [capture](../native/metadata.json) supplies
expectations only. The test checks frame zero and all 418 inputs.

The earlier one-pixel discrepancy came from the timing of the platform.
The strict path now grants it a slot as the camera exposes the column,
including the contact update that starts the heart acquisition. It keeps
the previous owner's fractions, velocity and contact byte until each one
is overwritten by the corresponding controller.

| Reference frames | Behavior checked |
| --- | --- |
| 0..418 | X position and velocity including fractions, life, capacity, RNG, logical and render cameras, elevator presence and position |
| 83..128 | Six rising dash puffs use separate effect slots. The dash spark occupies another slot during 84..98. |
| 130..132, 152..154, 176..178, 207..209 | The wall kick uses the contact probe selected before the camera update. |
| 159..318 | The heart occupies item slot 1628 through the release dispatch. Compare position, velocity, draw bit, pickup, hitbox and animation clock. |
| 229..317 | The six dispatch holds are active. Slot 0EA8 is allocated and the platform waits for initialization. |
| 318..418 | The platform and mobile cannon have separate positions and slots. The retained contact causes the single displacement on 319. |
| 336, 367..369 | Wall reversal, cannon transition and suspension of platform travel |
| 399..418 | Both effects start on the firing update. The two projectiles start pending and leave at different margins in time. |

### Source checks

The X1 heart uses descriptor `86:DAA3` with a 6 by 8 half extent. The
falling branch at `81:EA3D` tests visibility before correcting the floor
height. At 163 the center is just inside the upper margin before contact
and outside it after correction. The supported branch at `81:EA8A`
resolves terrain first. Positions keep their fractional bytes. The
stored velocity survives landing. Acquisition at `81:EAC6` keeps the
last pose for the pickup update and defers removal through `81:EB62`.
Life increases on 313 and 317. The last update restores the dispatchers
and the RNG advances once.

The platform initialization at `87:97B0` and cannon attachment at
`87:98E5` use two different records. The movement branch at `87:97F7`
retains the target fraction even when contact blocks part of a step.
On 336 the integer correction and the new fraction change 1487.B6 to
1487.36 in whole pixels and hexadecimal fractions. The controller
selects the cannon pose once per update. The firing paths around
`87:9A28` and `87:9A5B` allocate a projectile, then smoke, before
trying the other barrel. Exhaustion retains earlier allocations.

The dash checks the logic counter, water and the original Y+34 and Y+16
cells at `81:9C4D`. Wall kicks use Y+8, Y-1 and Y-18 at `84:9A24`.
Both index the native grid directly. The tests check the 31 small-effect
slots and 217 occupied effect samples, including empty slots around them.

The type-2 bank at 1D08 has 16 slots. The replay checks every slot on
each of the 419 samples. The vertical object tile trigger at (1534, 920)
is pending on update 122 and active from update 123 to the end. These
297 occupied samples include the heart collection freeze. The player
remains to the right of the line. This clip does not exercise the reverse
switch to 8.

The earlier player pose check covered 286 samples. The replay now
requires an image or matching atlas cell at all 419 samples. The expected
counts are 54 ladder, 13 top climb, 96 standing, 5 outgoing requests,
4 pre-walk, 2 walking, 32 dash, 6 wall slide, 204 airborne and 3 landing.
Airborne includes the wall-kick script. Standing, walking, airborne
and landing samples also check the remaining timer. The landing check
includes the script cursor. An image ID or atlas index does not establish
pixel composition, facing of every layer or the video buffer's timing.

The [ladder receipt](../ladder-source.json) shows the Rev 1 branch at
`81:8DAA` requesting idle after testing the end marker. On 53 the request
still shows the ladder's first image `47`. Updates 54–61 show `48`, then
62–66 show `49`. The request at 67 changes the state to `00/00` while
retaining image `49`, timer `FF` and cursor `A319`. Idle initializes at
68. The renderer uses the second top-climb cell during the request.

The [landing receipt](../landing-source.json) starts the countdown at
`81:8609` in Rev 1. The [script graph](../../native-animation-graph/x1.md)
and the recorded player slot show three ticks per cell. Updates 324–326
read image/timer pairs `1C/02`, `1C/01`, `1D/03`. The shared atlas has
two ticks per cell. The strict X1 renderer selects the image from the
controller countdown so the atlas cannot advance it early. On 327 the
idle request still shows `1D`.

On updates 142, 164, 188 and 219 the wall kick enters the rising pose
without moving. X1 USA Rev 1 `81:8806` (USA 1.0 `81:87FC`) decrements
`+4E` to zero and tests bit 7 of `+37`. With jump held it switches
`+02/+03` from `10/04` to `06/02` and calls `84:8F07` with
`03 + [+6F]`, then returns. For these exits the table index is `25`.
The word `01B4` at `AF:A25A` selects `AF:A3C4`. The loader at
`84:8F3C` copies `04 82 19` into duration, flags and image. The first
decrement comes one update later. At update 146 the fall script at
`AF:A3D1` uses the same image with three ticks remaining. Checking
movement alone missed the first rising cell and the timer difference.

The initial state and all 418 subsequent updates check the object,
background and palette selectors at $1F08 through $1F0A. The saved
triple is (7, 0, 1). The previous replay kept checkpoint one's (4, 0, 0).
Changing only the object selector would retain the wrong palette.

X1 movie import binds one matching resource key before admitting actors
during active gameplay. A restore never queues a new transfer or fires
a crossing. In the [cave capture](../../penguin-stage-cave/native/) the
object selector changes at update 156. $90 and $F4 are clear at 157,
while $40 is still busy. The importer keeps the existing selection during
loading, exit, pending work or a missing key. Matching a completed key
does not establish the timing of a partial upload or final pixels.

Full scene certification still requires independent proof of the other
controllers, all player presentations, resource changes and final draw
order. Hidden cannon poses are controller evidence only.
