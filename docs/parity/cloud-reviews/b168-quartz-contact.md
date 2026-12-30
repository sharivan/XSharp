# B168 · Magna Quartz, inset and satellite order

ENG-20261229-09, X2 USA. This extends the [parent](../native-code/x2/x2-actor-53.md)
and [satellite](../native-code/x2/x2-actor-4c.md) studies with actual
weapon calls. The user did not identify a weapon or missed update.
These are controlled reproductions, independent of B19 and B70.

**First reproduced difference.** With a stationary player at (2953,908)
firing right, the first ordinary bullet is at (2978,900) on its allocation
pass. Its right edge touches the core's left edge at X=2982. The ROM
returns 1 damage immediately, HP $93 (19 plus the hit bit), timer 59 and
weapon state 8 with +$30 set. A compiled `StartQuartz` receiver probe
using that bullet rectangle and position returns no notification, HP 20
and timer zero. Moving inside the rectangle succeeds. The same failure
occurs on exact right, upper and lower edges. Both implementations agree
on the origin and the tested damage table entries.

## Positions and shot limits

The package and the stage 06 event stream place type 3 ID $53 at (2992,908),
index 80, `$29:EB73`. There is no direct $4C marker. The fixture supplies
the stage terrain, clear resource flag, player X=2864 and camera
(2816,784). Tick 0 requests the room lock, tick 1 accepts camera equality,
tick 2 begins combat and allocates $4C into $0D58. The parent stays
at $0D18. The newly allocated satellite is already visited at tick 2.
Its integer positions at the ends of ticks 2 and 3 are (2994,910)
and (2998,913). The CPU calls the cartridge page-two vector routine
with the shared mathematical sine input. Busy timing is outside this test.

* `$06:D85C` is centered at (2992,908), radii 24 and 40. Its world
  interval is X=2968..3016 and Y=868..948.
* `$06:D866` is centered at (2992,904), radii 10 and 12.
  The inset is X=2982..3002 and Y=892..916. Both horizontal offsets are
  zero. Toggling the parent's +$11 bit 6 leaves both intervals unchanged.
* `$06:D870` is the **ID list** after those two descriptors. It has
  19 entries and a negative terminator. Listed IDs use the wide area and
  row $18. All other IDs restart the test against the inset with row $08.
  `$08:D902` and `$08:D949` accept exact equality of integer center
  distance and summed radii. These limits are inclusive.

The following offsets are weapon *origins* relative to (2992,908),
after the pose-dependent signed center adjustment. Left and right refer
to firing direction. The controls use the first eligible pose and the
separate flight pose where applicable.

| Weapon and descriptor | Left dx | Right dx | Either dy | HP debit | Timer after hit |
| --- | --- | --- | --- | ---: | ---: |
| $00 ordinary $B5DA | −14..14 | −14..14 | −20..12 | 1 | 59 |
| $03 charging $B688 | −20..26 | −26..20 | −25..17 | 2 | 59 |
| $03 flight $B68C | −43..25 | −25..43 | −34..26 | 2 | 59 |
| $0A ordinary wheel $B754 | −33..33 | −33..33 | −49..49 | 1 | 29 |

The tests sample edges, corners and one pixel beyond, using the actual
descriptors produced by the weapon iterator. For the stationary tests
$1F25=1 holds the status-one weapon in place while receivers run.
The separate continuous tests leave that flag clear. They use a pose-6
request at `$08:B711`, age zero on tick 3, normal weapon and actor passes,
the late weapon branch and effect service. Player position is fixed.
This is a controlled launch after room activation. It does not test
terrain legality of the supplied player positions.

| Player position, facing | ID | First outer overlap | First receiver and age | Weapon origin |
| --- | --- | --- | --- | --- |
| (2953,908) right | $00 | 0 | parent 0 | (2978,900) |
| (3031,908) left | $00 | 0 | parent 0 | (3006,900) |
| (2954,896) right | $00 | 0 | parent 0 | (2979,888) |
| (3030,928) left | $00 | 0 | parent 0 | (3005,920) |
| (2864,908) right | $00 | 14 | parent 16 | (2980,900) |
| (3070,908) left | $00 | 6 | parent 8 | (3004,900) |
| (2864,908) right | $03 | 14 | parent 16 | (2969,900) |
| (3070,908) left | $03 | none | drone 7 | (3037,900) |
| (3070,908) left, drone removed | $03 | 8 | parent 10 | (3013,900) |
| (3070,908) left | $0A | none | drone 13 | (3045,900) |

## First slot, second scan and resistance

`$2A:CE5B → $2A:D001` checks active, uninhibited weapons in ascending
$40-byte steps from $10D8, using the wide rectangle. The first overlap
writes its ID into $1F2F. `$2A:CE6E` or `$2A:CEAA` then **restarts**
`$08:D79A`. With controlled simultaneous shots the second scan can
choose a different slot. An ordinary bullet at dx=−17,dy=0 in $10D8
selects the inset, misses there, and leaves a wheel at (0,0) in $1118
to take row $08, `$06:F544` = 3, timer 59. Move the wheel to dx=30
and neither hits. Put the centered wheel first and it takes row $18,
`$06:F70B` = 1, timer 29. This exchange tests arbitration. It makes
no claim about simultaneously equipping the two weapons.

The parent loads 60 for accepted inset damage or 30 for wide damage.
`$2A:D07C` consumes one immediately. With a fresh eligible shot supplied
on each later actor visit, row $05 consumes the subsequent 59 or 29
visits. The last one still uses row $05 before decrementation to zero.
The first normal hit is at +60 or +30. For the $00 repeated control,
the animation has already resumed action 2 at +32. For $0A the first
repeat precedes that return. The resistance clock is independent of the
animation marker.

All 38 ID columns were tested at the center by changing the column on
a compact shot. This isolates table selection from individual motion.
The ordinary bases are `$06:F53A` and `$06:F701`. Protected row $05 at
`$06:F430` gives 8 for $04, 1 for $1D, reflection for $07 and zero
otherwise. A zero response still sets the HP marker and runs numerical
impact (A=0, Z=1, V=0). It does not refresh the timer. A positive response
during resistance can restart it. At zero HP the lethal response selects
weapon state 6 without setting +$30.

## Drone and shared-projectile order

`$29:900C` calls the same scanner after movement. The drone has HP 127,
row zero, descriptor `$06:D664` with radii 6 and 6. Its center is one
pixel left of its origin with bit 6 set, one right with it clear. The
controls at ticks 19 and 23 test both directions at the exact combined
bullet radius 10 and at 11. All 38 entries at `$06:F456` are $80.
An eligible overlap produces A=0, Z=1 and V=1 without reducing drone HP.
For $00, $03 and $0A it writes weapon 4 and +$30=1. Cleared receiver
+$0E, only its previous draw bit $80, or a set +$30 prevents reflection.

In the shared overlap at (2992,909) on tick 3 the lower-slot parent
takes 1, 2 or 1 respectively. The weapon is then inhibited and the drone
gets no table read. With parent HP reduced to one the lethal hit leaves
the shot eligible and the drone reflects it in the same pass. Swapping
only the two 64-byte actor records lets the drone reflect first and
blocks parent preselection. This is a forced order control.

The piercing exception is $0F Giga Crush. The test starts from a
deferred main-zero allocation. `$01:9C8B` supplies (2944,896) and
`$06:B7CE`. `$08:DB21` and `$08:DB91` bypass inhibition for that ID.
The initial pulse hits both in either order, with 1 on the parent
and $80 on the drone. The last write leaves routine 4 for drone last
or 8 for parent last. Both reach the same `$01:9CB0` toggle. Age 1
skips both, ages 2 and 4 get zero on the parent and $80 on the drone.
A reflection response can therefore coexist with damage to the core.

There is an additional first-submission gate. Setting the parent's
+$37 countdown to one requests a second drone at $0D98. During this
pass its +$0E still reads zero at the scanner. Only the first drone
reflects the blast. The new drone ends that pass at (2994,910) with
+$0E=$81. Both drones have +$0E=1 at the next scan. At the next open
pulse, age 2, the three returns are 0, $80 and $80 in address order.
This forces the countdown condition and leaves allocation and the
subsequent motion intact.

## Managed boundary and reproduction

The compiled control checks assembly and source symbols for `ca446c28`.
The ten compared source files are unchanged at `18b2d013` and `b278f85d`.
`MagnaQuartz.UsesOuterArea` and `Response` agree for each isolated ID
with and without protection. The managed inset calls
`Entity.IntersectsHitbox` with the ordinary half-open
`Box.IsOverlaping` convention. Four tangent edges fail for each facing
of $00 and each tested pose of $03. The wider test via
`X2BusterControl.Intersects` is inclusive. The direct receiver checks
supply exact weapon rectangles and call `Hit` in the existing room
fixture. The full engine's object traversal and mix of live weapons
are separate from those direct calls. Reproduce selector behavior with
an actor-level preselection followed by the appropriate inclusive scan.

Run in `tools/parity` with XSHARP_TEST_ROM_X2 and XSHARP_TEST_CA_BUILD
set to the approved image and the test build with matching symbols.
The compiled fixture uses its original stage package path.

```sh
python -m unittest -v test_x2_quartz_contact test_x2_quartz_managed
dotnet vstest "$XSHARP_TEST_CA_BUILD/XSharp.Tests.dll" \
    --TestCaseFilter:FullyQualifiedName~MagnaQuartz --ResultsDirectory:"${TMPDIR:-/tmp}/quartz-results"
```

The projection without graphics banks passed the eight logical fixture
cases. Both `MagnaQuartzDrawsAndTakesDamageAtTheMovingCore` variants
stopped at `AssertRoomDraw` before firing in that projection.
Use the build with private actor banks to repeat those draw checks.
The collision measurements alone cannot locate the red pixels in a
composited screenshot.
