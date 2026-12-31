# P02. Frost Shield terrain service inputs

The [live pool check](p02-x3-live-pools.md) used captured character
pages at the entry to `$04:C0F7`. Replacing their heights with the
post-update values would erase the corrections confirmed by
`test_x3_live_terrain` on the US CPU.

| Update | Page | At entry | At return | Mask |
| ---: | --- | ---: | ---: | ---: |
| 104 | X | 1168 | 1167 | 4 |
| 324 | Health | 1182 | 1179 | 4 |
| 325 | Health | 1183 | 1179 | 4 |
| 326 | Health | 1179 | 1179 | 4 |
| 342 | Frost | 1175 | 1178 | 4 |
| 498 | X | 1152 | 1154 | 8 |
| 499 | X | 1154 | 1154 | 0 |

`X3FrostTerrainContacts` reconstructs the inputs from the two ends of
each game update, the prior support state and the controller before
movement. It applies the US descriptors to the Catfish package's material
map, compares the actor return and every lookup in order, then supplies
the regenerated records to the task calculation. The first contact of
a spawned recovery uses its initial support flag. During recovery the
actor pools stop one visit later than X and resume one visit later.
The three common reads continue throughout.

The direct probes include turns using the old facing direction,
two mud checks per new dash cloud on this dry route, jump clearance,
shield initialization, windup and moving Crablaster sparks.
The US CPU selected different callers for the first two shield visits
at 168 and 169. Both used zero offsets before the retained corner at 170.

The continuous Release check from 13 through 733 matched 1,410 contacts,
4,765 indexed reads and 2,673 direct reads. They account for 25,841,226
master clocks, including 78,714 on update 733. The focused suite passed
119 Python and 242 Release tests. The earlier export passed 241 Release
tests and skipped the optional destruction-cost sensitivity check.

This replaces one source of timing inputs in the mixed calculation.
Ordinary playback still advances one update early at 734. Other
services including motion and visibility still consume CPU rows.
