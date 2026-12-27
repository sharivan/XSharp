# X2 Wire Sponge opening weather and Croaker Hopper

The [Basic Movements receipt](../../XSharp.Tests/Fixtures/X2/basic-weather-source.json)
pins the original BK2, X2 USA revision, BizHawk 2.11 BSNESv115+ capture, raw
player CSV and 6,843 low-WRAM observations. The CSV includes frame zero and
all 6,842 inputs. The earlier [player capture](../../XSharp.Tests/Fixtures/X2/movie-captures.json)
has identical post-input rows.

## First unassisted player difference before the correction

The original volley in slot $0D18 starts at (656,884). In the earlier
managed run this enemy hopped into X at (593,911) on update 1949. X had
13 HP and entered damage recoil. The original retained 16 HP and continued
walking. Stored velocity changed before the first position and camera
coordinate differences on 1950.

| Update | Original observation |
| --- | --- |
| 1846–1849 | Admit event $17, initialize, allocate event $18 and select the volley ($0A) under weather 1. |
| 1890 | X first reaches 577. The queue selects a successor. Weather is still 1. |
| 1891 | Publish weather 0 and start the transition. |
| 1933–1934 | Observe the volley marker, then request the shots. |
| 1949 | Body still at (656,884) in action $0A, step 6, pose image 25. |
| 1954 | X returns to the first band. The outgoing phase must wait for three remaining hold updates and the head check. |
| 1958 | Start restoring the previous weather. |
| 1983–1984 | End the volley, then choose departure ($0E) under weather 0. |
| 2006 | The logic counter first repeats after teleport. |
| 2007–2008 | Finish the outgoing phase, then publish weather 1. |

The next unassisted Basic Movements run kept the body at (656,884)
and X at 16 HP on 1949. Position and the projected weather bytes first
differed on update 2006. The original logic counter and the random seed
both hold on that update. No schedule of recorded holds is used in gameplay.

## READY and the first player images

The READY path at $00:98B9 dispatches the small pool through $00:D008.
An already active weather object $19 still visits $07:F782 and $07:FF03.
Outdoors $07:FF29 calls $08:CB42 once. The selector uses the existing
owner and current position. An absent or ambiguous owner contributes
no opening draw. In the capture the first 142 updates advance the
generator once each. The first two teleport updates advance it twice
each, once for the stage and once for the selector. The opening test
checks a digest of all 145 seeds starting at state zero.

The beam uses image $3C with timer $FF. During updates 167–174 the eight
visible cells select $3D, $3D, $42, $41, $40, $3F, $3E and $3E. The
idle request keeps $3E/$FF on 175 before $2F:A4D1 starts with all 80
ticks on 176. A later stop request retains $2F:A625 on 805. Its first
idle dispatch on 806 has already spent one tick and the first blink
begins on 885. The teleport and dash-stop tests exercise these two
different transitions with the existing atlas.

## Implemented subset

The [stage queue](native-code/x2/x2-pool-f653-19.md) refreshes a candidate
every ordinary update. In the opening bands all four random results agree.
A change of band replaces the pending tail and duplicate commands cannot
extend the queue. This permits one active action and one successor here.
The original RNG draw remains in the selector. The controller restores a
steady low-band state from the initial small slot and applies the outgoing,
incoming and holding phases with a two-bit logic-clock test. It stops
publishing when the queue history cannot be reconstructed. The bridge,
high-weather actions, weapon requests and graphical effects are outside this
subset.

### Timing inputs from the low-band history

[The controller](../../XSharp.Gameplay.X2/WeatherSelectionController.cs)
can supply the [weather timing entry](x2-graphics-interrupt-clock.md#outgoing-weather-fade-and-clear-successor)
from the active owner before its next ordinary visit. A new owner seeds
the refresh word with one at `$F73F`. A steady low-WRAM import has no such
word. Unknown time stays unknown until a region change reaches `$FD9B`.
This stores 600 even for a duplicate request. The next ordinary visits
decrement once each, reloading at expiry. Named snapshots retain this
history. The positional format keeps its existing fields and cannot
supply the added timing evidence.

For low codes the selected head changes before the outgoing phase.
A new request during a busy transition can replace the pending tail.
It leaves the selected head in place. The gate is two on entry, one
on exit and zero after either unlock. Action two starts its
[row timer](native-code/x2/x2-service-07fe93.md) at three and spends
one tick on the loading visit. It reloads five at expiry and flips
the page on each row update. Disabling preserves both controls. Loading
the clear successor resets the page.

The [body dispatcher](native-code/x2/x2-actor-croaker-hopper.md) samples the
scene byte at admission and at later decisions. Explicit scenario overrides
take precedence. The hopper keeps its current attack through a weather change.
The opening route sees only volley and departure decisions. The single hop
and both parts of the double hop have separate source-based marker tests.

X2WeatherTransitionTests checks all six recorded weather bytes and a
second digest of the page and both row timer bytes at every observation,
including the original repeated samples. This isolated
check supplies the initial phase, logic cadence and region changes. The
controller in gameplay receives no future recording observations.
BasicMovementsCroakerFinishesTheVolleyBeforeTakingTheNewWeatherDecision
checks the isolated actor sequence through the first departure request.
Neither component test certifies autonomous timing or whole-scene parity.

## Rechecking a local source capture

Run the following from the repository root with the movie and its
`frames.csv` and `scene-memory.bin` capture directory.

~~~powershell
python -B tools/parity/verify_x2_sponge_weather.py --movie "$env:ProgramFiles/BizHawk/Movies/Basic Movements.bk2" --capture "<capture directory>"
~~~

The verifier checks the movie identity, both file digests, the steady
initial state, clock and region changes, both projections and the body
decisions. It expects 6,843 states, nine region observations including
the initial one, seven held logic updates and 13 decisions. The two
surrounding weather samples must agree for each decision. A change in both
pools on the same update would require finer evidence.
