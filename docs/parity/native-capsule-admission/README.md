# X1 stage 09 capsule and encounter admission

The request decision differs in 6 of 15 controlled crossings.
The regular slot address differs in 8 of 15. The two counts overlap.
An empty address can mean either rejection or a managed request without
a regular slot. Check both columns before counting agreement.

## Loader

Each single-row case uses the actual `original_object` properties from the
stage 09 package after validating the native directory and both export views.
`JsonLevelLoader.ApplyEntities` runs in an in-memory stage 09 fixture with
the normal sandbox modules. The table shows the empty-pool run before the
camera scan. Direct and registry calls run separately after that scan.

| Event | SNES | File | ID/subtype | Origin | CPU entry | Gate | Registered | Loaded type | Near/column | Direct type | TryCreate |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | --- | --- | --- | ---: |
| 32 | `$85:9DE1` | `$029DE1` | `$27/$80` | (2130,1728) | `$82:D1DE` | 1 | 1 | BallDeVoux | 1/1 | BallDeVoux | 1 |
| 45 | `$85:9E43` | `$029E43` | `$66/$06` | (2432,1424) | `$88:D1B1` | 1 | 0 | Vile | 0/0 | Vile | 0 |
| 48 | `$85:9E5B` | `$029E5B` | `$67/$00` | (2864,1422) | `$83:E7E1` | 1 | 0 | RideArmorVile | 0/0 | RideArmorVile | 0 |
| 49 | `$85:9E63` | `$029E63` | `$64/$00` | (2911,1419) | `$87:ED8D` | 1 | 0 | PrisionCapsule | 1/1 | PrisionCapsule | 0 |
| 54 | `$85:9E89` | `$029E89` | `$64/$00` | (3215,1419) | `$87:ED8D` | 1 | 0 | PrisionCapsule | 1/1 | PrisionCapsule | 0 |

The combined test retains only rows 45, 48, 49 and 54 in package order.
The final `BaseEngine.Boss` reference is **RideArmorVile**. Reversing those
four rows gives **Vile**. This checks assignment after applying the
package subset. It does not say which encounter starts in gameplay.
Managed type names describe the loader. They do not identify the native
character. The dynamically requested $66/08 has no additional package row.

## One horizontal crossing

| Event | Occupied | Camera | CPU admitted | CPU slot | CPU child | Eligible | Scanners | Spawning | Managed slot | Free |
| ---: | ---: | --- | ---: | --- | --- | ---: | ---: | ---: | --- | ---: |
| 32 | 0 | (1856,1590) | 1 | `$0E68` | `$0000` | 1 | 1 | 1 | `$0E68` | 14 |
| 32 | 14 | (1856,1590) | 1 | `$11E8` | `$0000` | 1 | 1 | 1 | `$11E8` | 0 |
| 32 | 15 | (1856,1590) | 0 | `$0000` | `$0000` | 1 | 1 | 0 | `$0000` | 0 |
| 45 | 0 | (2176,1280) | 1 | `$0E68` | `$0000` | 0 | 0 | 0 | `$0000` | 15 |
| 45 | 14 | (2176,1280) | 1 | `$11E8` | `$0000` | 0 | 0 | 0 | `$0000` | 1 |
| 45 | 15 | (2176,1280) | 0 | `$0000` | `$0000` | 0 | 0 | 0 | `$0000` | 0 |
| 48 | 0 | (2592,1280) | 1 | `$0E68` | `$0EA8` | 0 | 0 | 0 | `$0000` | 15 |
| 48 | 14 | (2592,1280) | 1 | `$11E8` | `$0000` | 0 | 0 | 0 | `$0000` | 1 |
| 48 | 15 | (2592,1280) | 0 | `$0000` | `$0000` | 0 | 0 | 0 | `$0000` | 0 |
| 49 | 0 | (2624,1280) | 1 | `$0E68` | `$1928` | 0 | 1 | 1 | `$0000` | 15 |
| 49 | 14 | (2624,1280) | 1 | `$11E8` | `$1928` | 0 | 1 | 1 | `$0000` | 1 |
| 49 | 15 | (2624,1280) | 0 | `$0000` | `$0000` | 0 | 1 | 1 | `$0000` | 0 |
| 54 | 0 | (2944,1280) | 1 | `$0E68` | `$1928` | 0 | 1 | 1 | `$0000` | 15 |
| 54 | 14 | (2944,1280) | 1 | `$11E8` | `$1928` | 0 | 1 | 1 | `$0000` | 1 |
| 54 | 15 | (2944,1280) | 0 | `$0000` | `$0000` | 0 | 1 | 1 | `$0000` | 0 |

The probes fill 0, 14 or 15 regular slots artificially, then move the left
edge one pixel to the listed value at fixed Y. The CPU enters $80:DC4C with
M8/X8, DBR $86 and D=0. The fixture supplies the original foreground,
object set 4 metadata and $1F7D=0 for rows 32 and 45 or 1 for the others.
It visits only the newly allocated regular record via $80:D546. The event
pool also admits marker 44 alongside 45. No synthetic occupant executes.
Row 48 can request $66/08 in a second regular slot when space remains.
Rows 49 and 54 each request $10/2E at $1928 in a separate small pool.
See [the capsule controller](../native-code/x1/x1-actor-64.md) for the
subsequent signal, delay, effect cleanup and map writes.

The managed probe enables `UseOriginalObjectSlots`, checks
`Entity.UseX1CameraEventSlot` and runs the resulting camera observers once.
Spawning records the pending request before completion. Free refers to the
15 regular slots after the scan. Inspect `BaseEngine.AddObjectEvent`,
the $64, $66 and $67 fallback methods, and the eligibility condition in
`Entity` independently. A placed Sprite can request a spawn on a camera
column without using a regular slot. The $27 Ball de Voux control must use
the first and last free slots and refuse the full pool.

The in-memory host marks resource preparation complete for Vile,
RideArmorVile and BossHealthHUD. No graphics or audio device is needed.
The tests do not cover subsequent boss triggers, the full package, active
simulation, live pool occupancy or parity after the first request.

## Reproduction

Run `python -B tools/parity/native_capsule_admission.py` with the pinned X1
image for the CPU checks and recorded .NET rows. Use `--compare-managed`
for a fresh .NET 9 run and add `--write` to replace the report.
[comparison.json](comparison.json) records the source hashes and outcomes.
[native.csv](native.csv) contains single-row probes. [managed.csv](managed.csv)
has columns `case index id subtype x y enabled registered created recognized matches type alive near column respawn boss selected direct registry actor busy eligible observers spawning address free left top`. Combined cases use −1 in the
unmeasured scan and direct-call fields. Type codes follow the table IDs,
with 0 for none and −1 for an unclassified type.
