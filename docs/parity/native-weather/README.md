# B90 · Weather orbs in the Wire Sponge stage

The first missing behavior in XSharp 999a448e is the reservation of
a type 3 `$20` actor on the pedestal column. The automatic weather
controller is a separate type 1 `$19` object.

## Placement and dispatch

[Four stage 02 rows](../native-placements/x2.md) select the same actor
with subtype zero. In the [CPU tests](../../../tools/parity/test_x2_weather_orbs.py),
the camera crosses the owner and orb columns in separate steps. Visits
start at zero after admission. Both rows in each pair use the owner
at (128,944) or (2688,384) listed below. These are controlled crossings,
without continuous play between them.

| Orb event | Address | Origin | Owner event | Flag address |
| ---: | --- | --- | ---: | --- |
| 8 | `$29:DB0C` | (720,848) | 3 | `$7E:FA2A` |
| 22 | `$29:DB76` | (1456,864) | 3 | `$7E:FA70` |
| 72 | `$29:DCEE` | (3136,336) | 61 | `$7E:FB6A` |
| 82 | `$29:DD3D` | (4304,336) | 61 | `$7E:FB9C` |

At event 72 the same crossing also admits a type 1 `$21` and a type 3
`$2B` at (3136,336). The `$20` record gets the first enemy slot, the
`$2B` the second. With the actor pool full at event 8, its placement
flag remains clear. Freeing one slot permits admission on the next crossing.

[Initialization](../native-code/x2/x2-shared-0498c5.md#0498d3) uses
`$06:A38B` to select sheet `$31` and resource key `$3C`. Two synthetic
values at the keyed publication addresses distinguish the tile index
from attributes. The pose pointer comes from `$2F:A093`. Selection zero
leaves `$2F:E73F` and the first advance leaves 15 on its countdown.
The actor uses queue four. Its initial live visit stages two transfers
of 16 words to the same buffer at `$04A0`. These checks establish which
slots, keys and timing to inspect. They do not establish visible output.

The orb has 64 HP and zero contact damage. At event 8 a standing player
at (720,824) with previous Y 822 is corrected to (720,822) and receives
the top flag. Move only the starting height and previous height down
four pixels and the player is pushed left six pixels instead. Both
leave HP at 16.

## What the first shot changes

The player stands 25 pixels left and six below the orb. On visit 2,
a prepared firing request runs through the weapon, actor and small-slot
scans. On every pedestal ordinary Crystal Hunter leaves the orb at 63 HP,
requests code 10, stages offset 96 and sets the local timer to 60. The
weather owner in the same visit decrements the new 600-count timer to 599.
The applied climate has yet to change.

| Weapon | Ordinary / charged IDs | Damage in the contact controls | Requested code | Feedback byte offset from `$05:B820` |
| --- | --- | --- | ---: | ---: |
| Crystal Hunter | `$07` / `$10` | 1 / 3 with fixed overlap | 10 | 96 |
| Bubble Splash | `$08` / `$11` | 2 / 5 | 8 | 128 |
| Strike Chain | `$0C` / `$15` | 20 / 5 | 0 | 64 |
| Speed Burner | `$0E` / `$17` | 5 / 1 | 2 | 32 |

Two controls separate weapon geometry from the damage row.

- All 35 ordinary columns and the first excluded column use the same
  admitted buster overlap. Eight columns request a climate. An unmapped
  hit can still remove HP. Code zero is a valid request.
- Eighteen actual launch requests at event 8 cover the buster and eight
  special selections at two charge levels. Seventeen hit on visits 2 or 3.
  Charged Crystal Hunter allocates ID `$10` but leaves the orb at 64 HP
  through visit 23. The table's three damage for that ID comes from the
  fixed overlap only.

Speed Burner at event 8 requests the same code already at the tail.
The duplicate keeps the queue unchanged and still renews both timers.
When player HP is zero, a Bubble Splash hit still issues its request and
sets the timer, but there is no feedback transfer.

## Reuse after damage

| Control | First difference | On a later crossing |
| --- | --- | --- |
| Live | The outer range rejects relative X −65 or 320. The inner submission already stops at −33 or 288. | Live retirement clears the placement, allowing another orb. |
| Ordinary Crystal Hunter, 64 HP | The next weapon visit writes mode 6 through its stored pointer. The live timer stays at 60. | Move the camera 65 pixels past the orb on 4. Weapon cleanup clears both records and the marker on 21. |
| Same shot, one HP | The hit still queues code 10, but selects mode 4. On 3 the orb attempts two groups of five effects, then a drop. | Moving past the orb on 4 clears the spent record and preserves the marker. It stays absent. |

The [weapon writer](../native-code/x2/x2-shared-0498c5.md#018e38)
explains how the draw-only mode is reached despite having no local
writer in the [orb controller](../native-code/x2/x2-actor-20.md).
Without a capture, Bubble Splash decrements the last count to zero
on 62. The default indication returns on 63. With ordinary Crystal
Hunter and the camera held in place it is still 60 on 63.

## XSharp comparison

The [compiled admission test](admission.md) follows all four prepared
actions. The X2/$20 lookup fails in eight module and option combinations,
including all four runs with the full Sandbox module set.

This is a source comparison at `999a448e`. The X2 enemy roster registers
actors by their event IDs. I found no corresponding orb in
`XSharp.Enemies.X2/Roster.cs` lines 9–73. The explicit `$20` fallback
in `XSharp/Engine/BaseEngine.cs` line 5067 is restricted to X1.
`XSharp.Gameplay.X2/Module.cs` lines 29–30 register an automatic level
controller. Its `WeatherSelectionController.cs` lines 93–103 feed the
position and random candidate into the transition. This does not provide
the four independent shot receivers, their 64 HP, the weapon column or
the placement-specific retirement path.
