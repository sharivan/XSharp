# Nonlethal spike contacts by game and direction

From 16 HP, the final health values differ in 30 of 60 comparisons. Each native row uses a specific foreground in a pinned image. Multiple stages share the managed control for the same profile, direction, body and immunity. The [per-contact table](contacts.csv) retains all native positions and flags.

## Damage by surface

Pairs are remaining HP without and with body armor, in that order. The immunity column uses the same pair for the native and managed probes. Dashes mean no native trial in this set. A direction describes how the player approaches the surface.

| Game | Direction | Native stages | Request | Native HP | Managed HP | Immune native / managed |
| --- | --- | --- | ---: | --- | --- | --- |
| X1 | up | 02, 0B | 8 | 8, 12 | 12, 14 | 16, 16 / 16, 16 |
| X1 | right | 07 | 8 | 8, 12 | 12, 14 | 16, 16 / 16, 16 |
| X1 | down | 02, 0B | 8 | 8, 12 | 12, 14 | 16, 16 / 16, 16 |
| X1 | left | 07 | 8 | 8, 12 | 12, 14 | 16, 16 / 16, 16 |
| X2 | up | 09 | 2 | 14, 15 | 16, 16 | 16, 16 / 16, 16 |
| X2 | right | 09 | 2 | 14, 15 | 12, 13 | 16, 16 / 16, 16 |
| X2 | down | 00, 01, 04, 09 | 2 | 14, 15 | 12, 13 | 16, 16 / 16, 16 |
| X2 | left | 09 | 2 | 14, 15 | 12, 13 | 16, 16 / 16, 16 |
| X3 | up | – | – | – | 12, 14 | – / 16, 16 |
| X3 | right | 04 | 2 | 14, 15 | 12, 14 | 16, 16 / 16, 16 |
| X3 | down | 08 | 2 | 14, 15 | 12, 14 | 16, 16 / 16, 16 |
| X3 | left | – | – | – | 12, 14 | – / 16, 16 |

## Isolating the X2 ceiling

Use two fresh fixtures with identical setup. One runs ordinary physics. The other calls `Player.OnBlockedUp` once immediately after its first tick, while the upper spike sensor is active. The direct call tests the damage callback in isolation. It does not describe an additional hit from gameplay.

| Armor | Immune | Sensor | Previous ceiling latch | Deferred | Ordinary final HP | Before callback | After callback |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| None | No | 1 | 1 | 1 | 16 | 16 | 12 |
| None | Yes | 1 | 1 | 1 | 16 | 16 | 16 |
| Body | No | 1 | 1 | 1 | 16 | 16 | 13 |
| Body | Yes | 1 | 1 | 1 | 16 | 16 | 16 |

Check the ordering of `ResolveWorldCeilingPenetration`, `BlockedUp`, `WasBlockedUp` and `ConsumeCeilingContact`. In the deferred world-only path, `BlockedUp` can require the latch while the transition in `Sprite` expects it to be clear to call `OnBlockedUp`. The direct control separates that admission question from the amount passed to `Hurt`. A full room replay would still be needed to extend the finding.

## What the probes exercise

- [X1 ceiling and material checks](../native-code/x1/x1-shared-849495.md), [X2 hazard requests](../native-code/x2/x2-shared-08d509.md) and [X3 contacts](../native-code/x3/x3-shared-04c8e4.md) execute the original tile checks at supplied player positions. The request byte alone cannot prove damage. The contact flags and low seven HP bits are recorded separately. The X3 positions repeat the [two verified layouts](../native-spike-damage/README.md), which also cover enhanced armor.
- The managed tests create a single nonlethal spike tile at (128,96) and run four Player ticks on a fresh device-free host with the named physics profile. The ceiling case starts with top 112 and vertical speed −3. The floor case uses bottom 95 and speed 1. For left and right motion use the near horizontal edge at 144 and 127 respectively, with speed 1 toward the tile. Body equipment belongs to the corresponding game. Immunity is a 60-tick protection, independent of equipment.
- Compare base requests, contact admission and armor reduction before changing the shared `NON_LETHAN_SPIKE_DAMAGE` constant. The profiles run on translated, synthetic geometry. No wall kick, lethal material, chip, second hit or complete level is part of this comparison.

## Raw observations

The [managed records](managed.csv) start with a case key. Mode 0 means no body, 1 means no body with immunity, 2 means body, 3 means body with immunity. The next fields give visit, HP, taking damage, floor sensor, right sensor, raw X/Y in 1/65536 pixels, immunity, upper sensor, left sensor, pre-callback HP, previous ceiling latch and deferred ceiling status. The latch and deferred status are sampled after the ordinary tick and before any direct callback. Native stage and coordinates in the CSV use decimal notation.

Use `python -B tools/parity/native_spike_profiles.py` with all three revisions. Use `--compare-managed` for a clean .NET 9 run of all 52 cases. Use `--compare-managed --write` to record reviewed observations.
