# B52 • X3 defeat layers and the two Sigma schedules

**A newly initialized Kaiser burst takes the upper layer on the CPU
even with the ordinary player on the lower layer.** In the `999a448e`
control, fresh and pending bursts both stay with the player. An
already active burst restored from its saved attributes keeps the
upper layer. All three paths select OBJ palette 2. This separates
the overlap issue from the reported color.

## Obtaining the player layer

The [CPU controls](../../../tools/parity/test_x3_sigma_priority.py)
use the [stage reader](../native-code/x3/x3-service-04b645.md)
at $04:815F with D=$09D8, DBR=$06, M=8 and X=8. The branch at
$04:8162 reaches its own fallthrough either way. The routine sets
+$11 to $02 and overwrites +$A2 from $06:B3A2 indexed by stage.
Each index from $00 through $0E gives $20. The [exit merge](../native-code/x3/x3-shared-049c1e.md)
at $04:80B2 retains the low nibble of +$11 and combines +$A2 and
+$69. The two facing controls give $22 and $62. Neither changes
the priority.

At stage $0D the test executes these two fragments in the late-fight
setup to keep the player at (1856, 2743). It runs a complete player
visit before each enemy and small-effect pass after lethal contact.
All 252 visits retain $09E9=$22 and $0A7A=$20 without reseeding
the layer. Time zero is the contact. The low two clock bits start
at zero.

| Actor | Player requests seen on entry | Palette post | Burst visit and attribute | Smoke visit and attribute |
|---|---|---:|---|---|
| $5E Cap Sigma | 1, 35, 95 | 95 | 96, $24 | 96, $24 |
| $5F Kaiser Sigma | 1, 94, 154 | 154 | 155, $34 | 156, $24 |

The Kaiser bit becomes set at $05:9DEB on visit 2. Only the burst
takes $01:F329. The CPU records are checked through the ordered
list submissions as in the [lethal-hit survey](../native-x3-defeat-priority/README.md).
These controls supply the floor, camera and palette-task states.
The command count read is pinned to zero. No stage traversal or
hardware rendering enters the comparison.

## Managed controls

The [optional test](../../../tools/parity/test_x3_defeat_managed.py)
runs the existing X3 player and effect classes with empty animation
cells. It repeats the CPU allocation and initialization at stages
$04 and $0D, with $1F5D at $28 or $29 and the player at $22 or $32.
It then compares each pair with both slot policies in the .NET
fixture.

* Newly spawned smoke and bursts take the current player layer.
  Switching the player afterward leaves both in place.
* `RestoreX3SmallEffects` receives the flag and two synthetic burst
  slots. The pending one has the opposite priority on entry. Its
  first `AdvanceBurst` takes the current player layer and the next
  visit retains that choice across another player change.
* The active import keeps bit 4 of its submitted attribute on both
  observations. The released queues are $FF for smoke and $00 for
  bursts. All four effects retain palette 2.

In four of the 16 controls, with $1F5D=$29 and $09E9=$22, the
new and pending bursts differ from native priority three. This
occurs on both stages with and without original slots. A check
against stage $0D alone would also move Cap Sigma's bursts.

## First scheduled requests

The same probe queries `Boss.X3Defeat` for 13 types and
`X3RoomDefeat.Schedule` for Hotareeca. It calls `NextBurst` with
an initial delay of one and counts smoke opportunities while
`Phase` is below three and the common clock is divisible by four.
Blast Hornet first advances the fall controller with grounded
contact. That hands off on visit 32 to a worker starting at zero.
The other schedules start directly at the contact boundary.

| Controllers | Native burst, smoke | Scheduled burst, smoke |
|---|---|---|
| Blast Hornet, Press Disposer, Volt Kurageil, Hotareeca | 94, 96 | 94, 96 |
| Godkarmachine | 95, 96 | 95, 96 |
| Cap Sigma | 96, 96 | 124, 124 |
| Blizzard Buffalo | 123, 124 | 123, 124 |
| Crush Crawfish, Tunnel Rhino, Neon Tiger, Toxic Seahorse, Volt Catfish | 124, 124 | 124, 124 |
| Gravity Beetle | 133, 136 | 133, 136 |
| Kaiser Sigma | 155, 156 | 124, 124 |

The two Sigma classes inherit worker visit 62, palette post 123
and hide 612. Relative to native contact, this puts the first
periodic burst 28 visits late for Cap and 31 early for Kaiser.
All 14 schedules produce 43 periodic opportunities and 61 or 62
smoke opportunities before hide. Those totals describe the
managed schedule in isolation. The controls omit Maoh and do
not exercise full fights, caller delays outside the selected
controllers, pool exhaustion or the displayed flame colors.

## Reproduction

Set `XSHARP_TEST_ROM_X3` to the reviewed USA image. For the
managed controls also set `XSHARP_TEST_X3_WALL_MANAGED` to a
trusted local .NET 9 test build of `999a448e`, including the X3
boss and enemy assemblies. The screenless control uses no stage
assets and runs with sound disabled.

```sh
cd tools/parity
python3 -B -m unittest test_x3_sigma_priority test_x3_defeat_priority_survey
python3 -B -m unittest test_x3_defeat_managed
```
