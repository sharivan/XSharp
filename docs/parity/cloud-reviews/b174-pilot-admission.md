# R26 / B174 · Where the Buffalo pilot enters

X3 USA · ENG-20261229-11

**The camera can admit a pilot directly.** Both camera paths copy
the row's own form before the first enemy pass. Neither needs a
previous vehicle. A separate path reuses an already occupied
vehicle slot after a break. Retiring the vehicle does not launch
a pilot.

## First field to compare

Run $00:DD75 for stage 02. Cross each row independently from the
left and right, then from above and below in separate trials.
At $00:DE87 the horizontal scan calls $00:DED3 once. At $00:DEC0
the vertical scan calls it ten times. In the [common reader](../native-code/x3/x3-proximity.md),
$00:DF5F and $00:DF65 copy source +3 and +4 into slot +$0A and
+$0B with an 8-bit accumulator and 16-bit indices. The low byte
is $23 in every case. The high byte is already determined before
$00:DCC0. Repeating the same edge leaves one live holder of the
marker in each of the 28 trials.

| Row | Bus | ROM offset | X,Y | Word at +$0A | Marker in $7E |
|---:|---|---|---|---|---|
| 81 | $3C:D76E | $1E576E | 4184,878 | $0223 | $FB97 |
| 82 | $3C:D776 | $1E5776 | 4232,798 | $0223 | $FB9C |
| 83 | $3C:D77E | $1E577E | 4456,910 | $0223 | $FBA1 |
| 84 | $3C:D786 | $1E5786 | 4736,686 | $0023 | $FBA6 |
| 85 | $3C:D78E | $1E578E | 4784,798 | $0223 | $FBAB |
| 88 | $3C:D7A5 | $1E57A5 | 4992,862 | $0223 | $FBBA |
| 91 | $3C:D7BC | $1E57BC | 5168,910 | $0023 | $FBC9 |

The rightward crossings also run the first enemy pass with X to
the left of the actor. Both forms start with 9 HP. At
[$07:DEAF](../native-code/x3/x3-actor-snow-rider.md) the direct
pilot selects $07:DEF9, secondary state $0A and descriptor $C1AA.
Horizontal speed is zero. Upward speed $0560 is stored, but +$2F
and +$3A are zero. Do not infer a jump from this stored word.
The mounted pair selects $07:DEC9, state 0, descriptor $C1A0
and signed velocity (−640,0) in 1/256 pixels per update.

## Same marker, different cause

After each rightward initialization, supply only the pending exit
state and reason. On break (4,0), $07:DFCA writes $80 at +$0B
for rows 84 and 91. The marker remains 1, coordinates and link
stay in the same slot and the next pass needs no allocation.
$07:DEB5 saves $80 in +$3A, then $07:DEB9 sets +$0B to two.
This pilot has state 6, +$2F=1 and velocity $0560, then $0520
on the next pass. Breaking a direct pilot or requesting retirement
(4,2) for any row reaches $02:D917 and clears occupancy and marker.

The four directions are supplied camera edges, not a claim that
all of them are reachable in a single bridge traversal. These
checks distinguish native admission and inheritance. They do not
identify which stage row the reported host reached or simulate
the hit preceding a break.

Run `python tools/parity/test_x3_snow_rider_admission.py` with
`XSHARP_TEST_ROM_X3` pointing to the pinned private image.

## Where the class first changes in XSharp

The packaged `X3/02.xlevel` at `b278f85d` retains all seven forms
in both `events/native.json` and `entities/entities.json`. These
seven `original_object` entries have no per-object game override.
The prepared actions retain the same positions and subtypes. Run
just those actions against a test engine loaded with the package
and the registered X3 enemy roster.

| Registry in the test | Rows with 2 | Rows with 0 | Subtypes preserved | Ejected pilots |
|---|---|---|---:|---:|
| Standard | 5 SnowRider | 2 SnowRider | 7 | 0 |
| Exact subtype 2 probe | 5 SnowRiderPilot | 2 SnowRider | 7 | 0 |

The results repeat with `UseOriginalObjectSlots` off and on.
The first wrong value is the class at placement. The subtype
survives on the wrong class. Waiting for the camera to allocate
a slot would miss this earlier decision.

1. `LevelEntityLoader.Prepare` invokes `BaseEngine.AddObjectEvent`
   with ID 35 and the original subtype. The latter delegates to
   `EnemyContentRegistry.TryCreate`.
2. `X3EnemyRoster.Register` includes the vehicle in the ordinary
   definitions. The pilot is a variant. The generic
   `ContentEnemyRegistration.Register` factory has already selected
   the vehicle definition when it forwards the subtype.
3. In the diagnostic registry only, bind the exact key
   `(X3,35,2)` to `ContentEnemyRegistration.Create` with
   `SnowRiderPilot.Data`. The default actor type stays `SnowRider`
   and the five directly placed pilots have `Ejected=false`.
   Keep `SnowRider.OnBroke` and its slot transfer separate.

Run `python tools/parity/test_x3_snow_rider_loader.py`. The
catalog check needs only the packaged stage. For the four
compiled controls set `XSHARP_TEST_B2_BUILD` to the private test
output of `b278f85d130287be3f85d863e2b8356148211937`. The build
excluded `X3GravityWellLightTests.cs` due to CS0103. The test
checks PE/PDB identity and source digests. It uses in-memory
fixture graphics, stops before activation, and does not establish
which bridge placement the user saw.

## The ledge beside the broken overpass

The [terrain check](../../../tools/parity/test_x3_snow_rider_admission.py)
locates the R26 view using the uploaded screenshot, the first foreground
tile bank for stage 2 and its collision map. The client image is scaled
four times. The coordinates below are relative to the 256 × 224 playfield.
The marks were read by hand. They avoid X and the mounted rider.

Assume the ice ledge starts at cell (134, 144) on screen. For every
nonzero material cell that permits a whole viewport here, compare
selected foreground pixels. The test expands the initial sixteen tiles
and the stage transfer from resource `$0C` in memory.

| Check | Remaining camera positions |
| --- | ---: |
| Whole viewport with the ledge aligned to a map cell | 7,318 |
| Platform begins at X 134 on row 160 | 198 |
| Wall begins at X 246 on row 96 | 4 |
| Lamp post covers X 72 through 76 on row 160 | 1 |
| Broken upper beam on row 42 and gap in the lower deck on row 207 | 1 |

That gives (3962, 752) for the camera and (4096, 896) for the first
ledge cell. **Row 81 is the only Snow Rider placement in this view.**
Its origin is (4184, 878) and the original reader supplies `$0223`.
Row 82 on the higher ledge is beyond the right edge. This identifies
the likely source placement. A screenshot alone cannot establish the
live actor's history.

The CPU test advances the camera from X 3904 to 3962, then holds it.
The test supplies player and camera coordinates and runs the camera
reader and enemy passes. At update zero the pilot enters state `$0A`.
At update one it enters `$0C`. The flags request shots at updates
77 and 178, one update after the flags become visible. Both shots
start at the pilot origin before the separate projectile routine
offsets them to (4162, 874). The first movement reaches (4159, 874).
The two calls for each bullet leave the first slot busy. Giving the
second slot an initial X fraction of 192/256 preserves that fraction
through the first movement. This checks the treatment of a supplied
fraction independently of the slot history.

The [packaged test](../../../XSharp.Tests/X3SnowRiderBridgeTests.cs)
places X west of the admission column, then walks, jumps and wall kicks.
The player is protected and the camera can follow outside the checkpoint.
The pilot stays at the marker and never takes the ejected branch. The
test aligns the camera after the jump and checks the first moving
pixel of both bullets with each allocation mode. The full playthrough
from the checkpoint and a pixel comparison against a live capture
remain separate checks.
