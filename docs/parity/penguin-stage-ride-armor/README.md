# Penguin Stage (ride armor)

Use the matching BSNESv115+ movie state (BizHawk 2.11, X1 USA Rev 1).
The first 8 KiB of WRAM match the end of the post-capsule movie byte for
byte. Play the three clips together to retain vehicle physics and inputs.
The reference has 604 inputs. Counter $0B9C repeats at 145, 151, 156,
177 and 188. As in the preceding comparison, cadence assistance supplies
the original update schedule. It cannot establish independent timing.

From the repository root after building tools/XSharp.X1MovieParity,
set MOVIES to the movie directory and OUT to a new temporary directory.

```powershell
$player = 'tools/XSharp.X1MovieParity/bin/Debug/net9.0-windows7.0/XSharp.X1MovieParity.exe'
python tools/parity/chain_x1_movies.py --segment "$MOVIES/Penguin Stage (capsule).bk2" docs/parity/penguin-stage-capsule/native --segment "$MOVIES/Penguin Stage (post capsule).bk2" docs/parity/penguin-stage-post-capsule/native --segment "$MOVIES/Penguin Stage (ride armor).bk2" docs/parity/penguin-stage-ride-armor/native --output "$OUT/join"
& $player "$OUT/join/inputs.bk2" "$OUT/join" XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel "$OUT/assisted" --initial-camera-bounds --trace-actors --native-cadence
python tools/parity/audit_x1_penguin_ride.py "$OUT/join" "$OUT/assisted"
```

## Independent mounted start

The partial BizHawk importer can also begin at this boundary. Load the
matching X1 stage with strict player physics, original object slots and
the X1 objects module. The level must provide a single unambiguous native
vehicle placement. The importer restores the body in its fixed slot and
binds X to it before the first input. It never reads later trace rows.

The [vehicle review](../native-code/x1/x1-ride-armor.md) and
[controller evidence](../../objects/x1-ride-armor-source.json) cover the
USA image with SHA-1 beginning 449A0063. This recording uses USA Rev 1
(C6521676). The following fields agree at the boundary. Code addresses
refer to the reviewed image.

- X at $0BA8 has action $2C and substate $01. The vehicle at $0E18
  has active routine $02, standing action $02 and substate $01.
  The occupied flag is $40, ground contact includes $04, the vehicle
  is stationary and its speed word at +$34 is $0178.
- The integer centers and facing agree, as in $83:8747. X retains
  fractions (39, 69) and stored horizontal speed 376 in subpixels.
  The vehicle has zero fractions and speed. Reapplying the placement
  offset would shift both actors away from (4640, 910).
- The pilot cursor $D167 has four updates left. The body holds $C30A
  with eight left. The pilot continues cycling during idle. Player
  words $0BDE and $0BE0 supply held and previous buttons.
- The [import tests](../../../XSharp.Tests/X1RideArmorImportTests.cs)
  compare both positions, velocities and clocks across the first 36
  inputs, including the turn into walking. They translate the floor and
  actor coordinates by whole tiles to fit a device-free scene.

Boarding, movement, ejection, damage, overheating and active camera
shake are outside the supported starting state. A missing or ambiguous
vehicle owner also prevents import. The earlier chained comparison
remains useful for checking the approach and boarding transition.

## The occupied item slot with no pickup

Both reviewed X1 revisions have one type-0 placement with selector $00
in their 16 [stage event streams](../native-placements/README.md).
Stage 08, entry 41 at $85:9B57, has coordinates (3008, 640), subtype
zero and match zero. The native event table gives each placement five
bytes, including placements belonging to the other dispatch families.
The occupancy byte for entry 41 therefore lives at $7E:FA02 + 5 × 41,
or $7E:FACF. The active slot points back to $FACF at +$0C.

| Operation | USA 449A0063 | USA Rev 1 C6521676 |
| --- | --- | --- |
| Build the placement links | $80:DBA7–DC19 | $80:DB91–DC03 |
| Read the flag, allocate and write the event | $80:DD3C–DDA7 | $80:DD26–DD91 |
| Search for a zero first word in sixteen 48-byte slots | $82:82B9 | $82:82B9 |
| Visit active slots from $1628 to below $1928 | $80:D2F4 | $80:D2DE |
| Copy X/Y to +$22/+$24, clear bit 7 of +$0E and dispatch | $80:D344 | $80:D32E |
| Selector table and entry $00 | $80:F336 → $80:F364 | $80:F320 → $80:F34E |

Entry $00 returns immediately. It never checks for collection, releases
the slot or rearms the camera event. The
[logical placement](../../../XSharp/Engine/Entities/Logical/X1StageSlotMarker.cs)
uses the existing item pool without a sprite or collision. Its scope is
the reviewed zero selector, subtype and match in a native X1 package
with original object slots enabled. Import also checks the placement
link, both coordinates and all four lifecycle bytes.

The [regression](../../../XSharp.Tests/X1StageSlotMarkerTests.cs) uses
post-capsule rows 81–83. At admission the old +$22/+$24 still refer to
the previous occupant and +$07 retains 71 subpixels. The next dispatch
copies the integer position. All 48 bytes then remain unchanged through
ride input 604. The next placed pickup (selector $0B) takes $1658 at
ride input 223 and retains that slot's own fractions.

## First terrain mismatch at ed4d3e6a

The separate rider and vehicle coordinates, velocities, health, rider
visibility, camera and RNG agree through local input 67. At 64..67 the
vehicle contact mask is 1. At 68 it clears and native X advances 1024
subpixels while XSharp advances 768. Both still store VX 1024. At 74 the
vehicle is five pixels too high in XSharp. The first RNG mismatch is 83.
These precede the first counter repeat. The audit reports first differences
and writes ride-lifetimes.json for all 604 inputs, but asserts only the
verified prefix. Actor lifetimes after divergence remain under review.

## Igloo terrain, landing effects and contact

This capture is the 604-input revision (SHA256 beginning E74B9B39), not
the older 1,695-input recording with the same name used in the isolated
[controller tests](../../../XSharp.Tests/RideArmorMovieTests.cs).

The igloo starts at X 4768. Its first roof row at Y 864 has materials
01, 02, 3B. Side probes must ignore the incline at 68 and the rising
foot must not follow it at 74. The solid column still blocks X at 76.
The descending probe settles at 79. Contact byte $0E43 goes from 05 to
00 on the transition to Fall at 80, then 04 on the next update. The
first Fall sweep reaches (4788 + 88/256, 836 + 94/256). The stationary
transition into Land at 82 settles on the solid edge at Y 830 + 94/256.
The center slope sample takes over again at 86. The depth limits used
for this transition are inferred from this passage. They are vehicle
specific and have not been established for every slope or water mode.

At 83, Rev 1 $83:82D9 enters Land. $84:A341 receives A=10, X=2, Y=1.
The vertical shake toggles every update, with duration at $1E7A, strength
at $1E83 and phase at $1E85. $83:CD41 allocates effect 10/0B and
$83:CD6C requests two 09/00 particles, checking mud via $83:CDEA. Each
successful particle allocation consumes a draw at $84:9086. The X offsets
are +(8 + (draw & 7)) and -(8 + (draw & 7)). The particles start at
(4799,862) and (4779,862) and both clear at 107. The shared smoke
animation reproduces their lifetime. Pixel identity is unverified.
The 09/01 buster impact uses a different subtype. Dash dust and the
separate 10/0B effect are not covered by this landing-particle check.

The comparison CSV records the tracking camera in `xsharp_camera_x/y`
and the foreground origin after the pulse in `render_camera_x/y`. The
ride audit checks the oscillator against the shake registers independently
of the final origin. The joined report counts these as `exactCamera` and
`exactRenderCamera`, respectively. Neither counter compares pixels.

Rev 1 $80:DDDC sets direct page $1E48. $80:DE40 copies the previous
$1E50 into $1E6C, $80:DEBC applies the vertical focus band and $80:DE5F
limits the step. Then $80:E184 decrements the shake timer and adds the
current pulse directly to $1E50. The following update therefore starts
from the scroll including the preceding pulse. X1 strict follow consumes
the prior Ride Armor pulse once. Ordinary presentation effects and other
profiles keep their existing behavior.

At ride inputs 86..88 (joined 2427..2429), player Y floors to 833, 832,
830. The pulse is +2, 0, +2. At 87 the previous view Y 736 still places
the rider at screen Y 96, so the view stays there. At 88 the focus pushes
the tracking top back to 734 before the next +2. All three visible origins
are 736. The former comparison exception for input 87 has been removed.

## Tombot, dismount and retirement

At input 126 the Tombot overlaps the destination of the jump. The vehicle
HP byte goes from 16 to $8E (14 HP plus the damage bit). Knockback starts
at 127 without displacement. On the final recoil update at 135, the slot
contains VX 1024, but horizontal displacement is zero. Keep the motion
already applied separate from the restored velocity.

The dismount request at 140 takes effect before player motion at 141.
$83:8535 checks the mounted flag and calls $83:8673 before the grounded
animation selector. That helper sets jump speed $0553 and chooses $0375
for the dash launch. X keeps both coordinate fractions. His first sweep
advances 885 subpixels horizontally and 1299 upward after gravity. The
empty vehicle stays in pose 12 when the routine branches directly to Fall.

There are two separate retirement checks. $83:8948 checks integer origin
against the scrolling rectangle with a 128-pixel margin on all four sides.
$83:87F3 compares the top of the body (Y - 32) to the lower camera lock
($1E5C + 224), which stays at 992 through this section. Treating the
visible bottom as the lock removed the vehicle at 244. The native slot
clears at 250 after horizontal separation instead.

## Regression boundary

The cadence-assisted audit checks the approach (2,341 updates), then
player motion and horizontal camera through ride input 604, health and
RNG through 604. It checks vehicle coordinates, stored speeds, animation
frame, state, health, shake phase and rider visibility from the initial
snapshot through 249 and removal at 250. Vehicle HP comparisons mask the
native damage bit. Visual camera Y has the documented two-pixel exception
at 87. This is not a comparison of every entity or rendered pixel.

At 372 X is already outside the vehicle. Gravity reverses stored VY
from +19 to -45 while the controller is still in state 06. The side
probe overlaps an incline before the center reaches the surface. Applying
ground following at this point gave Y 146369/256 instead of 146113/256.
Strict X1 now waits for the center during the downward sweep. Opening
input 641 provides the opposite case. The shallow uphill step lifts the
collider above the surface but the feet started below it, so vertical
resolution must still correct that overlap. Both cases are covered by
SlopePhysicsTests using translated terrain from the imported map.

At ride input 373
the reference reports state 08 while XSharp still shows GOING_UP. The
motion agrees and both enter WALK at 374. The audit protects the motion
through 604 and the state at 372 and 374. It does not establish full
animation parity or independent scheduling of the repeated inputs.

## Checkpoint 1 regression in the XSharp demo

The local 3,939-input recording (SHA-256
`59923AE456A2F7F090C86B9D426AF87A459592049F8CD2DB9EA7BE4216B52CD0`)
starts with a respawn. These observations compare two XSharp builds,
independently of the SNES movie above. Frame zero is the restored state.

* Boarding during pre-dash ended the player animation without releasing
  its spark. It should appear on frames 600 and 601 only.
* The neighboring locks at X 4544 and 4576 select different top bounds.
  Boarding removes X from combat queries. Camera locks still need his
  synchronized origin and the usual entry, repeat and exit handling.
  At 1800 camera top changed from 768 to 576. X stands on the upper
  route at 1857 and the igloo at X 5264 is active by 1839.
* The lower igloo at X 4816 took its lethal hit at 721. Its placement
  used to return at 940 and emit a new Tombot at 1096. Destruction now
  retires the placement immediately, preserving the next-tick map change.
  An intact generator can still return after ordinary offscreen removal.
  Reloading the stage on death recreates the placement and the intact map.

The corrected path diverges from the original inputs' intended route.
Continuing the same inputs leads to falls, so the end of this recording
is not a successful traversal check.
