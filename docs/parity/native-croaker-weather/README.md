# X2 Croaker Hopper and the applied weather

A one-update change in admission can switch [actor $17](../native-code/x2/x2-actor-croaker-hopper.md)
from a volley to retreat or a double hop. The same candidate can also lead to removal.
XSharp's stage selector agrees at these coordinates. The host leaves Condition at Active
unless an external caller sets it. The first three actor visits differ in 7 of ten
trials with that default. Replaying the applied values at entry and choice reduces this
to 1 trial. The table gives the final state on visit three. Earlier differences are
in the [individual measurements](comparison.json).

| Path | Entry tick | Candidate | Applied at entry / allocation / choice | CPU | Default | Replayed |
|---|---:|---:|---|---|---|---|
| Entry | 0 | 0 | 0 / 1 / 1 | volley | double hop | volley |
| Buster | 19 | 2 | 1 / 1 / 1 | volley | double hop | volley |
| Buster | 20 | 2 | 1 / 1 / 0 | retreat | double hop | retreat |
| Buster | 223 | 2 | 0 / 0 / 0 | retreat | double hop | retreat |
| East | 104 | 8 | 1 / 1 / 1 | volley | double hop | volley |
| East | 105 | 8 | 1 / 1 / 3 | double hop | double hop | double hop |
| Crystal | 220 | 2 | 1 / 1 / 1 | volley | double hop | volley |
| Crystal | 221 | 2 | 1 / 1 / 2 | double hop | double hop | double hop |
| Crystal | 222 | 2 | 1 / 2 / 2 | double hop | double hop | double hop |
| Crystal | 223 | 2 | 2 / 2 / 2 | removed | double hop | removed |

## What the actor reads

Tick zero starts the first type 1 event $19 of stage 02 in $1818. The body takes $0D18
on the indicated tick and requests a companion in $0D58 on the next. The read at $07:A65E
rejects exactly 2. After successful allocation, $07:A74B reads the scene afresh. All twelve
mobile stage placements can choose retreat for 0, volley for 1 or a distance check for 2 and 3.
The player is within 64 by 48 pixels on both axes in these trials.

The weapon and enemy passes run through $00:CEAB up to $00:CF10. The following $00:D008
pass computes a candidate at $07:FF37 and runs the [weather queue](../native-code/x2/x2-pool-f653-19.md).
A write to $1F53 here can first affect a body in the next enemy pass. At (432,948)
the initial scene is zero and becomes 1 that same tick. At (1416,900) candidate 8 queues
4 and 8, reaching scene 3 on tick 106. An actor admitted on 104 chooses volley on 106.
Admission on 105 reaches double hop on 107.

## A weapon changes the result at the same coordinates

The second body marker is (656,884). The player is held at (695,854). The [type 3 device
$20](../native-code/x2/x2-actor-20.md) at (720,848) starts in $0D98 on tick zero.
On tick 2 the pose-4 caller at $08:98CD takes a fresh Shot edge with the player facing right.
Use selection 0 and request 2 for Buster, selection 2 and request 0 for Crystal Hunter.
The game allocates the weapon, selects ID 1 or 7 and checks overlap at (720,846).
Both reduce HP from 64. Buster leaves 59 and Crystal Hunter leaves 63. Only the latter
requests mode 10 here. After that hit the queue reads 0, 2, 4, 10 and the indication
timer reads 60. The global clock is already down to 599 after the small-object pass.

Both paths reach scene 0 on tick 21. Crystal Hunter also reaches 1 on 138 and 2 on 222.
A body admitted on tick 222 survives and chooses double hop. Entry one tick later immediately
releases it through $00:DB4B. At 223 the Buster control admits the body and leads to retreat.

## Managed control and handoff

The fixture runs WeatherSelectionController.OnThink after each actor visit, imports parameter 1
through ContentEnemyRegistration and uses the existing TickCroaker helper. OnSpawn is aligned
to native initialization. The next update attempts allocation. Mode 0 leaves Condition alone.
Mode 1 supplies Retreat, FireOnly, Suppressed or Active for applied bytes 0, 1, 2 or 3.
It preserves the entry value until allocation and refreshes it before the choice. Suppressed
takes effect only during allocation, so even this control retains the body for one extra update
at entry 223. Mode 2 deliberately resamples at allocation on the 222 path. It removes a body
that survives in the CPU. Check admission at placement and keep that decision independent
of later scene changes. A live body seeing 2 during a choice can still take the distance path.

The CPU uses the original stage foreground, seed 1, fixed camera centered on the marker,
a prepared player position and request, and controlled admissions. Branches share the full
state before the body is introduced. This covers the response to those timings. A continuous
player approach, placement streaming, camera motion, other late pools and graphics remain open.
The managed trial measures selector and actor interfaces. It skips weapon and device simulation
and supplies the two applied inputs explicitly for the controls. Columns in managed.csv after
the case ID are visit, candidate, region, live, doubled action index (-1 when removed), companion.

Use `python -B tools/parity/native_croaker_weather.py` with the pinned X2 USA image.
Add `--compare-managed` to run the temporary assembly. The owner and companion slot-order tests
are in `tools/parity/test_x2_croaker_weather.py`.
