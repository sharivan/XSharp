# B79 · X, armor and the Ride Chaser in Overdrive Ostrich

X2 USA · R18 · ENG-20261229-10

Boarding keeps X and his equipment as separate actors. The first mounted
request already carries every equipped part. The vehicle supplies motion,
facing and an animation selector. It also submits its own hull. Changing
only that hull cannot reproduce the native result.

The local comparison used engine `b278f85d130287be3f85d863e2b8356148211937`.
The Windows report names `eb7122e48a4f6be8a81b9d64335e7650db784166`.
The latter was unavailable for this check. All engine observations below
refer to the first revision.

## First affected visit

T0 initializes ID $35 at $0CC8 after a free-slot request from event 15,
$29:ED49 at (824,5520). T1 submits the empty vehicle. T2 boards at
(824,5523), still stationary. T4 has horizontal speed 32/256 px per visit.
At event 68, $29:EEE2 at (3544,4944), the same first mounted pose appears
at (3544,4947). These are local actor visits without a movie frame offset.

* The player setup at $08:C335 reads $1FD0 at $08:C339 with A8 and
  X/Y16. Bit 0 changes the player's own group from $00 to $18 at $08:C344.
  The loop at $08:C34C consumes bits 1, 2 and 3 for arms, body and legs.
  The test starts each loadout with fresh slots. The loop skips absent
  parts without clearing previously initialized ones.
* $02:A43E requests $AC in $0A7B. $02:A484 installs descriptor $B2F8.
  The mounted gate at $02:A431 writes the selector to $0A53 at $02:A435
  and clears the entry latch $09DB. $02:A491 copies integer hull
  coordinates, leaving both player fractions intact. $02:A49F..A4A5
  computes facing using the hull flag and turn mask and writes $0A41.
* The player consumes the request as action $2C. Its $08:B3A4 handler
  reads +$7B at $08:B3AA on entry, then advances the script on later
  visits. $08:C6D2 publishes the pose in +$17. $08:C9C1 acknowledges the
  high request bit. The stage 07 contribution $20 from $06:AF7F combines
  with facing and the player's palette at $08:94BD..94C1.
* $00:CF80 visits the followers through $01:82FA. The packer checks the
  three fixed slots at $00:D3F9, then the pilot and vehicle. $00:D42A
  emits a separate record per accepted actor. Each layer follows X's
  center. The full T2 submission has this order.

| Earlier first | Slot | Group | Pose | Attribute | Tile bias |
| --- | --- | --- | ---: | --- | --- |
| Body | $0B08 | $5E | 104 | $62 | $00 |
| Legs | $0B28 | $5F | 104 | $62 | $00 |
| Arms | $0AE8 | $5D | 104 | $62 | $00 |
| X with helmet | $09D8 | $18 | 104 | $62 | $00 |
| Hull | $0CC8 | $22 | 0 | $6F | $60 |

Without upgrades the first three records disappear and the fourth uses
group $00. The hull remains identical. All six equipment cases, including
each individual upgrade, were compared on the drive, turn and release.
Across them the same script selectors, transfers, hull movement and hull
poses recur. Follow a pilot pose independently of a change in hull cell.

## Two ramps and two independent clocks

The drive holds Right from T2. Decimal poses are the low seven bits of
the request. The selector is a script number. A grade change on T45,
T62, T113 or T132 takes effect on the following vehicle visit.

| Drive | Selector and first visit | X pose and first visit | Hull pose and first visit |
| --- | --- | --- | --- |
| Mount and accelerate | $7E T2 | 104 T2 | 0 before boarding |
| Downhill, grade 1 | $7B T46 | 106 T53, 105 T61 | 1 T53, 2 T61 |
| Return to level | $7F T63 | 106 T70, 104 T78 | 1 T71, 0 T79 |
| Uphill, grade 0 | $7B T114 | 106 T121, 105 T129 | 1 T121, 2 T129 |
| Leave crest | $7F T133 | 106 T140, 104 T148 | 1 T140, 0 T148 |

A second route holds Left from T20. Selector $80 begins at T23. X goes
104 → 107 T29 → 108 T37 → 107 T52 → 104 T60. The hull goes
0 → 14 T23 → 15 T29 → 16 T37 → 17 T46 → 18 T52 → 0 T70.
At T46 the pilot and followers change $62 to $22. Only at T70 does
the hull change $6F to $2F.

A third route presses Jump with Up held at T22. The release path
$02:A3D6..A42B requests $86, attempts a linked projectile at $02:A77F,
restores descriptor $A153 and clears mounted bit 6. The player pass
ends in action $08 with pose 25. The equipped layers remain with X at
(845,5523), while the hull requests pose 2 at (847,5517). Subsequent
player movement is outside the paired vehicle-only .NET control.

## Transfer and coverage checks

$08:C9DF..C9E3 resolves the pose relative to the table at $05:9609.
The probe reads the actual eight-byte queue records from $0500 through
the length in $00A4. All requests below use mode $80. Destinations are
VRAM word addresses. The same pose may reissue a transfer, including
on T46 and T114. Each route checks the entire request cadence.

| Pose | $6000 source and bytes | $6100 source and bytes | $6200 source and bytes | Frontmost opaque counts for body, legs, arms, helmeted X |
| ---: | --- | --- | --- | --- |
| 104 | $2C:A600 384 | $2C:A780 320 | | 102, 109, 44, 158 |
| 106 | $2C:AB80 480 | $2C:AD60 256 | | 121, 110, 48, 137 |
| 105 | $2C:A8C0 448 | $2C:AA80 256 | | 125, 110, 32, 139 |
| 107 | $2C:AE60 320 | $2C:AFA0 256 | | 30, 43, 74, 174 |
| 108 | $2E:FDE0 256 | $2E:FEE0 256 | | 56, 0, 74, 165 |
| 25 | $2D:D680 512 | $2D:D880 512 | $2D:DA80 32 | 148, 176, 70, 84 |

Counts use the first opaque OBJ at each relative coordinate within these
four actors. Pose 108 still submits the legs. Their one 8×8 part, tile 5
at local Y −64, is transparent. Replaying the queue over previously
loaded tiles gives the same projected support as the individual poses.
The hull uses stage resource $23, whose placement header comes from
stage 07 selector 2. It follows these layers. The counts exclude the
hull, unrelated objects, scanline limits and background composition.

## Measured engine behavior

The first difference is already present at T2 in `Player.MountVehicle`
and `RideChaser.Show`. Player visibility becomes false. The one vehicle
draw changes from unoccupied cell 0 to occupied cell 11 at offset
(−23,−29) on the same anchor. `RideChaserVisuals.Image` adds eleven to
the pose when occupied. The test equips by name because the engine's
arm and body bits are exchanged relative to the native byte. All six
loadouts have identical indexed cell hashes, submissions and transforms
through the slopes. The turn, release and second marker also have paired
fully equipped controls.

The observer replaces the motion fixture's dimension-only sheet with
the actual indexed cells produced by `RideChaserVisuals.Precache`.
It checks the two embedded resources, captures `RenderSprite` calls and
compares cropped opacity in memory. The eight corresponding unoccupied
cells match the eight native hull masks. Seven of the eight mounted
cells match the union of that hull and **unequipped** X. Cell 12 has
one more opaque point than the native 106 union, 1131 instead of 1130.
All eight differ from the helmeted controls. These are tests of coverage
and alignment only. They do not identify displayed RGB values.

Three independent issues affect a proposed repair.

* **Turn.** The engine flips player direction at T46 and hull direction
  at T70, matching both native changes. Cell 21 lasts from T52 to T69.
  Its 988 opaque positions match hull 18 plus pose 104. The native
  combination from T52 through T59 is hull 18 plus pose 107 with 941
  opaque positions. Pose 104 only returns at T60.
* **Release.** At T22 the engine restores player visibility and submits
  unoccupied cell 0, although the native hull already requests pose 2.
  Vehicle coordinates and velocities agree through the three release
  visits. The comparison stops at the vehicle pass for engine X.
* **Descent and crest.** The descent already separates the two
  controllers before the uphill request. At T61 the engine still draws
  cell 12, while native X and hull have reached 105 and 2. The uphill
  change to 106/1 and 105/2 at T121 and T129 aligns with the engine's
  cells 12 and 13. The return to cells 12 and 11 is one visit early
  at T139 and T147.

### Why the descent separates

At T59 the same (994,5554) entry to terrain resolution follows
(989,5554). `RideChaserDrive.ResolveTerrain` checks the side at X=1006
and accepts material $3F at (994,5570) as floor, producing grade 4.
The CPU reads that same center material at $08:D15D. For this actor
$08:D52A compares 3−4=$FF with 2 and takes the rejection path.
The left probe finds material $3A at (982,5570). Its upper retry at
$08:D451 reads $03 at (982,5554). Thus $08:D6FA still reports grade 1.
The level package contains those same three materials. The position
after resolution is still (994,5555) on both sides.

T60 and T61 repeat this difference with 4−4=0. At T62 all three
native probes reject $3F, the contact bit clears and the grade becomes
4. The first differing speed at T60 is 1184 native versus 1024 managed.
The first differing horizontal position at T61 is 256832/256 native
versus 256736/256 managed.

At T133 the original crest path $02:A381 requests HG51B page 2,
operation 5 with operands (864 × 256, 236). The bounded local processor
runs 503 instructions and returns 937 to vehicle +$1C. The engine has
already reached its crest at T132 with incoming speed 896. Isolating
the same arguments on both sides exposes a separate rounding difference.

| Input speed magnitude | Divisor | Native command 05 | Engine CrestSpeed |
| ---: | ---: | ---: | ---: |
| 864 | 236 | 937 | 934 |
| 896 | 236 | 971 | 969 |
| 960 | 251 | 979 | 978 |

For the 60 controlled calls the native result equals integer division
of the scaled numerator. The managed method truncates the reciprocal
before multiplication. No bus request, asynchronous timing or change to
the global math helper is required for this comparison.

## Repeat locally

```sh
python tools/parity/test_x2_ride_chaser_gear.py --replay
python tools/parity/test_x2_ride_chaser_gear.py --managed
```

* `--replay` requires the headerless USA revision in XSHARP_TEST_ROM_X2
  and the pinned CX4 data ROM in XSHARP_TEST_CX4. It uses the existing
  stage 07 foreground and two original type-one placements, player HP
  16, descriptor $A153, dynamic table $9609, fractions (128,64)/256
  and explicit equipment masks. The harness dispatches $00:CE92,
  the player wrapper at $00:CE9F from T2, then $00:CF80 and the command
  packer at $00:D25A. It keeps the camera on the actors, drains queues
  and excludes other actors, full stage progression and display timing.
  No native recording, private save or user frame number is implied.
* `--managed` adds .NET 9 and a local Git object for the pinned revision.
  Point XSHARP_TEST_CLOCK_BUILD to the previously compiled test directory
  with dependencies and portable symbols. Keep X2/07.xlevel available
  at the location read by `LevelReaderTests.ImportedResourceLevels`.
  The local projection omitted unrelated `X3GravityWellLightTests.cs`.
  In XSharp.Objects.X2.dll, the two resources
  `XSharp.Objects.X2.Assets.Objects.Cheval.png` and
  `XSharp.Objects.X2.Assets.Objects.RideChaser.png` must match the
  pinned vehicle sources. The optional control checks these inputs and
  the assembly source documents, then uses `ChaserArena` and
  `VisitChaser` with a temporary observer. There is no framebuffer,
  stage-wide render or player update after the vehicle in this fixture.

Related controls cover [the Game Start rider](b160-x2-intro-first.md),
[fixed equipment slots](../native-code/x2/x2-service-08b97c.md),
[vehicle synchronization](../native-code/x2/x2-shared-02a0b1.md)
and [the crest request](../native-code/x2/x2-shared-02a381.md).
