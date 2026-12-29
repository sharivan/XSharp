# X2 Hunter assignments across stage selection

[The stage selector](../native-code/x2/x2-hunter-rotation.md) already counts weapon flags and rotates the three positions in reverse slot order. Stage selection put the correct bytes into its handoff. Campaign creation previously copied only the recovered-part flags into Zero's inventory. With a fresh two-weapon route the handoff selected stages 1, 4 and 7, but the campaign save had no assignment for the door to read.

The campaign now keeps the lower seven bits of the three records in selection order. The high bit is still derived from the matching Zero part. Restoring an older save preserves its existing equipment and leaves the three rooms unassigned. The selected stage handoff remains unchanged as the campaign progresses.

| Slot | Hunter | Part | Record |
| ---: | --- | --- | --- |
| 0 | Agile | Head | $1FD6 |
| 1 | Serges | Body | $1FD7 |
| 2 | Violen | Legs | $1FD8 |

$04:BE69 searches the three low nibbles in ascending order. The first match determines the Hunter. The type 0 ID $11 door then tests that record's high bit at $01:DF88. If the part was recovered, even a subsequent duplicate for an undefeated Hunter cannot admit the player. The type 0 ID $07 door checks $1FDD independently.

`test_x2_hunter_doors.py` checks all eight stages, each possible matching slot, no match, high-bit combinations and the ordinary door. `X2HunterCampaignTests` checks the selected route, all eight recovery masks, duplicate assignments, missing legacy data and invalid slots. These checks cover the campaign state and admission rule. The door placement, room actors, rewards and live rendering need their own checks. Seven stages contain a direct type 3 ID $36 placement. Stage three uses the [type 1 camera event](../native-code/x2/x2-pool-f653-36.md) to allocate the type 3 body after the camera converges. It has no ID $11 door.
