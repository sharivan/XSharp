# Flame Stag contact, impact and defeat

Static review of the supplied headerless X2 USA image, SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. Addresses use SNES LoROM
notation. This covers event $38's body. Timings below count scheduler
updates without stalls. A live fight and whole-scene parity remain unverified.

## Contact after movement

$04:C08C runs the behavior and updates recovery before selecting the damage
receiver. $04:C0B4 clears +$3A and stores the result of $08:D752. An
offscreen body (+$0E zero) or a locked player ($1F1D) bypasses this test.
$0A62 and $0A60 route unavailable players to the vehicle check. A mounted
vehicle can take an impact independently of the player's capture eligibility.

$08:D865 compares integer centers and accepts equality at the sum of both
half extents on each axis. $06:D044 holds four pairs of five-byte descriptors.
The first is for contact, the second for terrain. All horizontal offsets are zero.

| Selector | Address | Vertical offset | Half width | Half height |
| --- | --- | ---: | ---: | ---: |
| Standing | $06:D044 | 5 | 17 | 22 |
| Air | $06:D04E | -3 | 13 | 12 |
| Dash | $06:D058 | 8 | 13 | 12 |
| Carry | $06:D062 | -2 | 25 | 29 |
| Terrain, all four | each +5 | 5 | 10 | 19 |

Terrain uses an inset of 6. $04:C785 moves the rushing body, checks the
**previous** +$3A, then calls $08:F625. A right-facing body needs X strictly
to its right. Equal X coordinates pass only when facing left. The transition
writes $FF to contact damage at $04:C79D. $08:D963 returns success for zero
and negative damage before touching HP. The swing marker calls $08:DBAC at
$04:C7C5. Requiring a second damaging hit would incorrectly block capture.
The host also enforces GodMode, NoClip and capture ownership.

Both the +40 pixel impact probe ($04:C860) and the later body landing
($04:C8A2) send duration 32, amplitude 2 and interval 1 to $08:DFB2. This
sets bit 1 at $1E88. $00:DDF3/$00:E135 decrement the vertical counter
first and toggle phase before adding 0 or 2 to camera Y. The second request
restarts that counter. Only the earlier impact releases the player,
requests 5 damage before armor and queues cue $22.

## Weapon arbitration

$04:C0BE tests the raw player HP byte $09FF. A newly lethal contact still
has bit 7 set by $08:D9FD, so the scan may finish on that update. $08:D79A
masks +$27 on the boss and rejects zero HP, disabled receivers (+$30) and
offscreen actors before scanning slots $10D8 through $12D8 in $40 steps.
The first active, enabled overlapping shot reaches $08:DA9B.

$06:F3A4 contains relative offsets to 38-column rows. Flash is sampled
before $04:CAC1 decrements it. A one-tick remainder therefore still uses
row 5. The first volley may clear the counter before that choice.

| X2 columns | Ordinary row 14 at $06:F61D | Flash row 5 at $06:F430 |
| --- | ---: | ---: |
| $00 normal, $01 semi | 1 | 0 |
| $03 charged, $06 dash | 2 | 0 |
| $04 | 8 | 8 |
| $1D purple | 2 | 1 |
| $07 Crystal Hunter | reflect | reflect |
| $08, $11 Bubble Splash | 2 and recoil | 0 |

$08:DB7D reflects $07 with cue $2A. An ordinary zero response consumes
the contact without calling the boss damage branch. $08:DB3D uses negative
shot velocity to face right, positive to face left and stationary shot X
greater than or equal to body X to face right. $04:C0D2 masks bit 7 on
remaining HP before checking recoil. Lethal damage takes precedence over
weakness and releases a held player. X3 saber compatibility is an XSharp
policy. Its melee, beam and attached hits use the common boss values 16, 8
and 4 when vulnerable. Their identifiers do not refer to X2 weapon columns.

$04:BED6 uploads overlay $59 through $00:849D on both routes before the
music gate. It supplies rush, volley and carry cues $74, $73 and $75.
For a positive nonlethal hit $08:DB0B queues $20 before the separate boss
cue $21 at $04:C0CE. A lethal hit skips $20 and retains $21.

## Defeat task

The common boss program at $2A:BFCB first waits 60 updates. $2A:C016 then
starts task $20 at $00:93A8. The normal $1F72 = 0 path writes $0058 at
the following elapsed times, measured from the first execution of this task.

| Elapsed ticks | Status | Additional waits |
| ---: | ---: | --- |
| 0 | 0 | Task initialization |
| 62 | 1 | 31 × 2 |
| 154 | 2 | $00:95FA runs 3 × (8 + 2), then 31 × 2 |
| 246 | 3 | Same as the previous interval |
| 368 | 4 | 60 + 31 × 2 |
| 488 | 5 | 120, allowing $2A:C02C to request $29 |
| 520 | $FF | 32 waits of one, stepping from $7FFF by -$0421 through zero |

The task dispatcher at $00:8108 visits slot 0 before slot $20. A body
polling once per update sees the new statuses on the following update.
$2A:C055 waits for bit 7 before the final 60-tick countdown. The path
with $1F72 set exits early and must not inherit this timing.

## Regression scope

`X2FlameStagContactTests` covers integer edges, capture gates, facing,
receiver selection, reflection and the cross-game saber. With
`XSHARP_TEST_ROM_X2` set, it checks the source descriptors, all 76
responses, key instructions, both shake requests and the task wait totals.
These checks do not measure live slot contention, rendering, music or the
exact scheduler phase in a replay.
