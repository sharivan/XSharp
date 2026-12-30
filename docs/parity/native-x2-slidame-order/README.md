# B37 and B38 • Wall jumps under the moving ledge

Use the [event 40 closure](../native-x2-slidame-closure/README.md)
at X2 stage 09. Start X on the left at the same falling position and
with the same 16 HP. Visit zero below is **280** in the owner clock,
the first one-sided contact. The scripts replay the full prefix.
Positive Y points down. Coordinate tables use 1/256 pixel.

## Input and outcome

Hold Left from visit 1 through 80. Press Jump at 1 and release it only
on visits 25, 46, 58 and 70. The first slide starts at 24. The fresh
edges at 26, 47, 59 and 71 reach $08:BA47, each selecting a wall
jump. Each kick spends five visits in preparation and selects its
speed on the sixth. At the first upward movement of the fourth kick,
the CPU applies the lethal pair at 77. In the device-free packaged
test at `999a448e642383ac27becbd99b747a622864db12`, X is still alive
at 77 and survives until 80.

A second run changes only the release schedule. Release Jump once
at 45 and hold again from 46. X remains lower in the shaft, returns
to a slide at 75 and reaches the pinch at 80 in both runs. Through
that contact, positions and speeds agree on every visit.

## Which operation moves X first

The [field routine](../native-code/x2/x2-pool-f59a-03.md) checks
the active segments after player integration. The CPU test observes
$01:D822 and $08:D651 with 8-bit A and index registers. The two world
probes at $08:CE4C and $08:CD8D then receive the final position with
16-bit registers. The following rows track the two active left slots
and the last right slot. The preceding right slot leaves X unchanged.

| Visit | Integrated | After $15A8 | After $15D8 | After $16C8 | Contact byte +$2C |
|---:|---|---|---|---|---:|
| 43 | 224160, 733133 | 223136, 733901 | 224160, 733901 | 224160, 733901 | $CA |
| 53 | 226208, 732666 | 227232, 733946 | 227232, 733946 | 227232, 733946 | $0A |
| 77 | 229312, 732884 | 230336, 733908 | 230336, 733908 | 229824, 733908 | $8B |

At 43 the upper left segment moves X four pixels left and three
down. Its neighbor moves X four pixels back. At 53 the upper segment
moves X four right and five down. At 77 the opposing pushes reach
$01:ADEF before the final vertical world probe.

In each of two separate one-visit CPU branches, set the integer
part of Y to 2866 at the first $01:D782. This preserves the fractional
part, buttons, all X words and all fields. The upper segment now misses.
At 43 the next segment moves X **two pixels right** to 224672, contact
$C2. At 53 the player stays at 226208, contact zero. Those are precisely
the two XSharp positions at the start of each disagreement.

## Managed controls

The stock test calls `StepSlidamePlayer` in
`X2SlidameEncounterTests.cs` lines 51–56. Each visit completes player
physics and then advances the encounter. The observer branch uses the
same frame, refresh, player tick and one encounter advance. An empty
entity implementing `IX2PlayerTerrainField` participates in the
normal contact scan from input 1. The observer sees the integrated
position at `Player.cs` line 4740. When passive at 43 and 53 it sees
exactly the CPU inputs. By the time the actor receives X, the
world ceiling correction on lines 4796–4817 has increased integer Y to
2866. This explains the premature change tested above.

In `Slidame.cs` lines 82 and 183–197 the body reports
`ActiveBeforeTerrain` only while retaining its finished sides. While
the banks move, two distinct operations are missing from this path.

* On the current visit, `ApplyX2TerrainFields` in
  `PlayerX2FieldTerrain.cs` lines 46–61 runs between player displacement
  and the final ceiling correction. The early control invokes the
  real encounter here and omits its usual later call.
* On the next visit, `X2FieldCeilingRequest` in the same file
  requires an active provider reporting `BlocksRise`. The latch
  control forwards that property from the actual Slidame. The
  ordinary flag from the real field remains required. The observer
  adds no contact of its own.

| Run | Advance before ceiling | Forward head flag | First different input | Differing visits | Zero HP |
|---|---|---|---:|---:|---:|
| Four kicks, stock | No | No | 43 | 29 | 80 |
| Four kicks, passive observer | No | No | 43 | 29 | 80 |
| Four kicks, latch only | No | Yes | 43 | 29 | 80 |
| Four kicks, order only | Yes | No | 44 | 34 | 77 |
| Four kicks, both | Yes | Yes | None | 0 | 77 |
| One later kick, stock | No | No | None | 0 | 80 |

The order-only run recovers the first position at 43. At 44 it still
moves to X 224808, clears vertical speed and remains in ascent. When
the head flag is also forwarded, the controller at `Player.cs` line
1227 consumes the merged contact on the next visit. Its fall request
retains VY −659, the fields move X to 224928 and the visit matches
the original. The two controls together reproduce each position,
velocity, action and HP sample through the lethal pair. The latch
alone affects 66–76, after the original discrepancy at 53.

The comparison treats `GOING_UP` as CPU action $06 alongside `JUMP`.
It samples zero HP in `HealthChangedEvent` before `Break`, checking
immediate `DYING` and zero velocity separately. Each managed run
ends at its own first death, including the three later inputs for
the stock route. The CPU records the held position through 80.
These checks isolate two timing dependencies for moving Slidame
fields. They do not evaluate other enemies, rendered seams, the full
world dispatcher or all possible survival routes.

## Reproduction

Use the [approved X2 image and encounter setup](../native-x2-slidame-closure/README.md)
and [verified .NET 9 build](../native-x2-slidame-ladder/README.md#reproduction).
The [CPU test](../../../tools/parity/test_x2_slidame_order.py) executes
419 scheduler visits including two one-visit branches and shared prefixes.
The [managed test](../../../tools/parity/test_x2_slidame_order_managed.py)
executes 2160 player visits in six independent starts. The empty
observer and wall-effect duration exist only inside the test fixture.

```sh
python tools/parity/test_x2_slidame_order.py --replay
python tools/parity/test_x2_slidame_order_managed.py
```
