# X1 Sea Attacker, from the first overlap to the damage request

The [direct box test](../native-sea-attacker-contact/README.md) asks whether the shapes overlap **after** each movement. Here the real managed entity pass also gathers candidates, checks contact, dispatches callbacks and moves the enemy. The two probes use the same starting visit and compare the low swimming body. All times are actor visits in a bounded trial at stage 01 marker 14.

| Right through | Integer X gap | CPU contact | XSharp after movement | Candidate before movement | Exact test before movement | StartTouch | Touching | Damage request | Delay |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 33 | 12 | 147 | 147 | 148 | 148 | 148 | 149 | 149 | 2 |
| 34 | 14 | 146 | 147 | 147 | 148 | 148 | 149 | 149 | 3 |
| 35 | 13 | 146 | 146 | 147 | 147 | 147 | 148 | 148 | 2 |

## What the intervening visits do

Start with the CPU setup in the [stage admission test](../../../tools/parity/test_x1_sea_attackers.py). Hold Right through the named visit and then release it. The player is stationary by visit 55 when the bodies start. Slot $0EA8 uses $86:CB29 after the transition at visit 84. The standing player at $0BA8 uses $86:A552. The [reader](../native-code/x1/x1-drop-motion.md) accepts equality at $84:9CAB. On the middle route the centers have integer X coordinates 1819 and 1805. The horizontal half-widths are 8 and 6.

The managed test runs `PreThink` and `DoFrame` on the real [Sea Attacker](../../../XSharp.Enemies.X1/Enemies/Functional/SeaAttacker.cs). Before each frame it runs a separate [partition query](../../../XSharp/Engine/Partition.cs) with the same bounds, a fresh result set and no child exclusions. The isolated body has no children. [Sprite.GetTouchingBox](../../../XSharp/Engine/Entities/Sprite.cs) extends each side by one pixel. The exact test uses `IntersectsHitboxes`. The two event columns come from the entity itself. The damage column records the argument to the receiver before any armor calculation.

| Middle route | X before | X after | Candidate | Exact before | Exact after | Event | Request |
| ---: | ---: | ---: | ---: | ---: | ---: | --- | ---: |
| 145 | 1827 | 1823 | 0 | 0 | 0 | — | 0 |
| 146 | 1823 | 1819 | 0 | 0 | 0 | — | 0 |
| 147 | 1819 | 1815 | 1 | 0 | 1 | — | 0 |
| 148 | 1815 | 1811 | 1 | 1 | 1 | StartTouch | 0 |
| 149 | 1811 | 1807 | 1 | 1 | 1 | Touching | 2 |

In [Entity.OnFrame](../../../XSharp/Engine/Entities/Entity.cs) the existing contacts and new contacts are processed before `OnThink`. New contact raises `StartTouch`. On the next persistent contact, [Enemy.OnTouching](../../../XSharp/Engine/Entities/Enemies/Enemy.cs) calls `OnContactDamage` when this actor participates in the generic player pass. Retain both neighboring routes when checking a change to edge handling. They isolate the order of the callbacks even when the post-move test already agrees.

## CPU damage and controls

The route stops at $84:9D07 before the cartridge access. A separate [damage step](../native-code/x1/x1-service-849b03.md) starts at $84:9D23 (file $021D23) with the same WRAM and actor, M8/X16, D=$0EA8 and DBR=$86. No result from the cartridge access is assumed. `LDA $26` reads nominal damage. Positive damage increments $0BD8 and $0C32, then selects action $0E. Bit 2 of $1F99 shifts the debit and rounds up. The step subtracts from the low seven bits at $0BCF, sets the high bit and writes $40 to $0C11. It returns at $84:9D7D with M8/X8 and A low equal to 1.

| Right through | CPU nominal | HP from 16 | HP with supplied Body | Managed amount | Changed positions | Same after translation | Withdrawal start | End | Request |
| ---: | ---: | ---: | ---: | ---: | ---: | --- | ---: | ---: | ---: |
| 33 | 2 | 14 | 15 | 2 | 0 | yes | 148 | 149 | — |
| 34 | 2 | 14 | 15 | 2 | 0 | yes | 148 | 149 | — |
| 35 | 2 | 14 | 15 | 2 | 0 | yes | 147 | 148 | — |

Position checks cover visits 55 through the first CPU overlap, using enemy integer X/Y and player X in 1/256 units. The managed player starts at the supplied resting position. The translated control subtracts 1536 from both X positions and the camera for the integration host's 1024-pixel partition. The normal control uses the original positions in a 2048-pixel partition. The withdrawal control moves the receiver 48 pixels right after `StartTouch`. A dash means the event did not occur through visit 157.

The receiver records each request and declines it. Later requests are independent observations with no recoil or invulnerability. The supplied player, single actor, camera and isolated damage step cannot establish complete scene timing or resulting managed HP. This study adds no new ROM range.

## Reproduction

Use the pinned X1 USA image, Python 3.14 and .NET 9. In `managed.csv` the case key precedes `visit xBefore xAfter yAfter before after events request candidate playerX256`. Event values are 1 for start, 2 for ongoing, 4 for end and 0 otherwise. `native.csv` records HP after the separate debit at the first contact. The controls reuse the same CPU route.

```sh
python -B tools/parity/native_sea_contact_timing.py --compare-managed --write
python -B tools/parity/native_sea_contact_timing.py
```
