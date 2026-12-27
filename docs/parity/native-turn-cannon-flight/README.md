# X1 Turn Cannon projectile lifetimes

Two empty projectile slots and a fixed 256 by 224 viewport isolate lifetime from launch pressure. The cannon center is (128, 112) relative to the camera. X and Y increase rightward and downward. One visit means one dispatch of each live projectile. Initialization is visit one. The sample window ends after visit 100.

| Mode | Control | Side | Native removal | Managed removal | Native slot free | Managed slot free | Differing rows |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| flat | ordinary | left | 74 | 90 | 74 | 90 | 16 |
| flat | ordinary | right | 73 | 89 | 73 | 89 | 16 |
| flat | restored | left | 74 | 90 | 74 | 90 | 16 |
| flat | restored | right | 73 | 89 | 73 | 89 | 16 |
| up | ordinary | left | 97 | held at 100 | 97 | held at 100 | 4 |
| up | ordinary | right | 97 | held at 100 | 97 | held at 100 | 4 |
| up | restored | left | 97 | held at 100 | 97 | held at 100 | 4 |
| up | restored | right | 97 | held at 100 | 97 | held at 100 | 4 |
| down | ordinary | left | 97 | held at 100 | 97 | held at 100 | 4 |
| down | ordinary | right | 97 | held at 100 | 97 | held at 100 | 4 |
| down | restored | left | 97 | held at 100 | 97 | held at 100 | 4 |
| down | restored | right | 97 | held at 100 | 97 | held at 100 | 4 |

6 of 6 cases agree on the smoke origins, launch, spawn completion and first visit. There are 0 differing position or velocity samples while both sides report an active shot. Reapplying launch velocity immediately after spawn completion leaves 3 of the three managed traces unchanged.

## Native paths

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The [platform and cannon probes](../native-x1-platform-tables/README.md) establish the firing markers. Here a controlled camera step admits a fixed stage 06 cannon at marker 52 for flat or upward shots and marker 50 for downward shots. The test centers the camera, initializes the actor and invokes either `$87:9A26` (file `039A26`) or `$87:9A5B` (file `039A5B`) without waiting for the firing pose. It dispatches both resulting slot handlers in address order with DBR `$86` and byte A and indices. In a separate mounted check starting at `$80:D24D`, the smoke runs in the firing pass, the shot initializes on the next pass and the first movement follows one pass later. Contact is suppressed via `$0C32=1` with no vehicle.

* Horizontal ID `$13` enters `$83:A652` (file `01A652`). On a live countdown its movement precedes `$82:80B4`. The surviving interval is X [−32, 288) and Y [−16, 240). With 2 pixels per move the right shot reaches X=288 on visit 73. The left shot remains at X=−32 on that visit and reaches X=−34 on visit 74.
* Diagonal ID `$27` enters `$83:AE3F` (file `01AE3F`). Both components have magnitude 368/256 pixels per move. The post-motion cull at `$82:806E` uses X [−64, 320) and Y [−64, 288). After 95 moves both sides remain in that region. The countdown from 96 reaches zero on visit 97 before the next displacement. A tracked-camera test exercises the same expiry for horizontal shots otherwise lost to the smaller rectangle.

## Managed controls

The isolated .NET 9 fixture uses X1 with original slots, a stationary camera and no contact target on the flight path. It invokes the actual `TurnCannon.ShootHorizontally` or `ShootDiagonally` method, calls `CompleteGameplaySpawns` and steps the two shot instances through PreThink, DoFrame and PostThink. It completes any marked removal before sampling slot ownership. Only the restored control writes velocity after spawn completion. The placeholders supply animation cells without loading graphics. The cannon cycle, later smoke updates, camera scroll, world contact and the full game scheduler are outside this comparison.

The historical [TurnCannonShot](../../../XSharp/Engine/Entities/Enemies/TurnCannon/TurnCannonShot.cs) uses a 64-pixel margin for both slot-backed directions. The isolated instance provides a check of that margin and the missing 96-count expiry. Retest with live pool pressure before assigning a level-wide consequence.

## Records and regeneration

[Native](native.csv) and [managed](managed.csv) row fields follow the header in the native file. Side zero is left and one is right. Row −2 records the smoke X/Y and camera width/height in pixels. Row −1 records the shot after creation. Row zero records spawn completion, represented by the unchanged constructor state on the native side. Remaining rows use subpixels of 1/256 and zero the motion fields after removal. A zero slot indicates no owner. The [comparison](comparison.json) includes input fingerprints and the first differing rows.

Set `XSHARP_TEST_ROM_X1` to the approved image. The ordinary check replays the ROM against the recorded managed rows. A fresh comparison uses a temporary .NET 9 test project.

```sh
python -B tools/parity/native_turn_cannon_flight.py
python -B tools/parity/native_turn_cannon_flight.py --compare-managed
python -B -m unittest discover -s tools/parity -p test_native_turn_cannon_flight.py
```
