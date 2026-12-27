# Penguin Stage (ending)

The 838-input BizHawk 2.11 BSNESv115+ Rev 1 movie starts with the same
8192 low WRAM bytes as the last Ride Armor sample. The original capture
is read-only. Counter $0B9C repeats at 72, 286, 290, 292, 316, 371, 382
and 527. The diagnostic supplies this schedule and initial camera bounds.
It does not establish independent timing or animation parity.

## Reproduction

Build tools/XSharp.X1MovieParity. Set MOVIES to the original movie folder
and OUT to an empty temporary folder. Run from the repository root.

```powershell
$player = 'tools/XSharp.X1MovieParity/bin/Debug/net9.0-windows7.0/XSharp.X1MovieParity.exe'
python tools/parity/chain_x1_movies.py --segment "$MOVIES/Penguin Stage (capsule).bk2" docs/parity/penguin-stage-capsule/native --segment "$MOVIES/Penguin Stage (post capsule).bk2" docs/parity/penguin-stage-post-capsule/native --segment "$MOVIES/Penguin Stage (ride armor).bk2" docs/parity/penguin-stage-ride-armor/native --segment "$MOVIES/Penguin Stage (ending).bk2" docs/parity/penguin-stage-ending/native --output "$OUT/join"
& $player "$OUT/join/inputs.bk2" "$OUT/join" XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel "$OUT/engine" --initial-camera-bounds --trace-actors --native-cadence
python tools/parity/audit_x1_penguin_ending.py "$OUT/join" "$OUT/engine"
```

## Stationary impacts and interrupted work

Rev 1 $80:D439 samples the previous pixel words (+$22 and +$24) on
each admitted weapon visit. The semi-charge impact at $81:A3D9 holds
the contact point while its timer runs. The first contact keeps the
incoming position. Subsequent responses copy the contact point to the
previous position even when no movement is requested. The transition at
282–283 and the two-axis impact at 677–678 in Penguin Fight expose this
distinction. Run the managed filter `FullyQualifiedName~X1LiveBusterStationaryImpact`.

`test_x1_penguin_ending.py` checks the retained slot and the OBJ
builder return words ($9AA5 and $D58D) at the six interruptions from
286 through 382. The decoder at 72 and the yield at 527 follow separate
paths. The retained words explain why the shot does not receive another
visit on the interrupted pass. They do not determine the work cost of
the enemies before the builder or predict the next interruption.

## Ledge jump

Rev 1 dash checks the Jump edge and head clearance ($84:9958) before
jumping to $81:95EC at $81:896E. The alternative at $81:8971 tests bit
04 of $5E for support. Pre-walk and full walk have the same ordering at
$81:83D5 and $81:8445. Full walk also dispatches initialization immediately.
The check belongs to the outgoing ground state, with no extra fall timer.

At local input 96 X reaches (1575331,143354) in 1/256 units. Jump on 97
prepares (0,+1363) without moving. At 98 the native displacement is
(+885,-1299) in screen coordinates. For a negative control, copy the movie,
replace input 97 by input 96 (only P1 B changes), keep inputs through 105,
then replay on the same core. The retained delayed-jump.csv shows state
08/00 at 97 and 08/02 at 98. Jump on 98 is too late.

Before the fix the first Snowball appeared at 161 instead of 141. The
audit now protects all five Snowball spawn times, the first lifetime,
and the first Snow Shooter spawn. Its report includes unresolved events.
The initial three igloos now retain their native slots offscreen and clear
at door entry (556). Rev 1 $87:E354..E38C dispatches the generator, tests
damage and draws without an offscreen retirement call. Previously, generic
offscreen removal freed slots $0F28, $0F68 and $0FA8. Later Snowballs inherited
other fractions, leading to earlier terrain contacts and retirement at 497
instead of 498. The audit now checks every Snowball's allocated XY including
subpixels through 555, plus all five activation and retirement times.
The first Snow Shooter originally retired at 222 instead of 221.
Rev 1 $87:DE93 dispatches the controller, tests shots at $84:9B43 and
on lethal damage moves the origin down 32, calls $84:A4B5 and requests
row 1 from $84:A384. Running the collision pass after shot movement
and using this row restores all five shooter lifetimes and RNG through
607, including the Snowball retirement at 498. The next RNG difference
is 608 during door crossing.

Slot $0FE8 contains an initialized Snow Shooter at (6750,573) on 364.
On 365 the same ID occupies the same slot, uninitialized at (7085,429).
It activates on 366. The audit splits the lifetimes at this replacement.
Before the door, all 32 mapped spawns agree. The old projectile path
also initialized its first shot on the allocation update.

The [reviewed Snow Shooter](../../enemies/native/snow-shooter-controller.md)
reserves projectile $23 at $87:DFCD (USA 1.0). Its own entry at
$87:8968 initializes the actor and requests sound $34. The Rev 1
capture shows slot $1428 allocated with phase zero and no submission
at 302. Position (6750,589) and VX=-1024/256 are already present.
At 303 phase $02 and the submission bit appear without displacement.
The shot first moves at 304. The counter holds at 316. From 326 to
327 the shot moves from X=6662 to X=6658 against camera X=6693,
crossing the -32 margin. The cleared slot retains the last coordinate.
The audit checks pending and active motion, slot, facing, submission,
active HP and retirement. Other small effects remain outside this check.

Position, stored velocity, both camera coordinates and HP match all 838
ending inputs with the recorded cadence. The 3,783-input chain matches
position and velocity throughout. Camera coordinates agree on 3,774
inputs. The nine remaining differences occur earlier in the ride.
The audit checks the RNG through the entire ending. Native player states 24, 28 and 30
are still represented by the separate door controller while the XSharp
player trace reports FALL. Animation parity remains unverified.

## Door RNG observation

Reproduce with capture_x1_ride_armor_movie.py using the ending movie and
`--rng-window 605 611` on the recorded BSNES core. The read-only execution
callback at $84:9086 recorded two entries at 608. The frame update with
D=$0000 reads seed $E0B8. The second call with D=$1688 (door slot) reads
$A25A. Its stack starts BE 9F 84 9B E7 81. The next update reads $E741.
The other six frames in the window each show only the frame update.
The resulting rng.csv SHA256 is
41000D7281C88F8EB5EB8045CBC5DE9D93406D16F26E71FC8E9630AB4E9DE030.

In X1 USA Rev 1 the door calls $84:9FB2 at $81:E798. The helper restores
the player state, calls the generator at $84:9FBB and uses the result to
index a ROM comparison. The next call at $81:E79C selects state $1C.
Advance the seed on the first crossing tick, when VX changes. Entering
the open animation is one sample too early. No equivalent call has been
established here for X2 or X3.

## Door transition

Rev 1 $81:E728 saves the incoming player VX ($0BC2) in the door's $1C.
$81:E7A3 sets VX to $0074 and the camera goal $1E60/$1E5E to the door's
$1A + 8. $81:E7BE advances the player through the common motion helper.
$81:E7C9 compares camera $1E4D with $1E60. Equality requests closing, calls
$84:9FE1 (player state $1E), and updates door X to $1A + 16. Completion
of the closing animation calls $84:A003 (idle), restores the saved VX and
unlocks input. The host now checks arrival at the scroll destination. The original capture keeps the incoming
VY throughout this sequence, including the first idle update at 810.
