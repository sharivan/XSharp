# Bubble Crab terrain and water

These findings use X2 USA SHA-1 `637079014421563283CDED6AEAA0604597B2E33C` and the X2 packages in LevelSandbox. Addresses and material codes are hexadecimal. Positions, durations and counts are decimal.

## Body and children

The type 3 event $1E activates the encounter. Its authored point does not determine the body's initial position. At `$07:C143` the camera coordinates are masked with $1F00, then X gains 208 and Y gains 64 only in the rematch. Position fractions survive initialization.

| Package | Event | Camera page | Spawn | Landing | Upper limit of body origin |
|---|---|---|---|---|---|
| 03 | #155 at (3968,663) | (3840,512) | (4048,512) | Y 687 | Y 544 |
| 12 | #7 at (384,1175) | (256,1024) | (464,1088) | Y 1199 | Y 1088 |

Both rooms have 16-pixel side walls and a floor at page Y + 192. Stage 03 has a closed $3D entrance at X 3840–3855 and Y 640–687. The rematch has two ceiling rows of $3B followed by the $3F strip at X 272–495 and Y 1056–1071. The strip stops upward movement. There are no water tiles inside either room.

The terrain halves at `$06:C649` and `$06:C653` are identical. The horizontal center is −2 facing left and +2 facing right. Both radii are 16 and the side inset is 12. The larger guard contact area does not change wall, floor or ceiling distances. `$08:CD5E` tests horizontal motion first and preserves the low position byte on correction. The four contact bits are right, left, floor and ceiling. A child can receive two independent bits in one update.

The ordinary drop and walking states get four extra pixels of downward reach. Airborne motion uses +$2F to disable it. `$07:C60D` sets this flag on every falling jump turn. Flat floor contact clears it. Starting with Y fraction 32/256, gravity 96/256 and zero initial speed, the body lands after 30 movement updates in 03 and 24 in 12. The resulting fractions are 128/256 and 160/256 respectively.

## Small actor $1C, subtype $04

`$07:C19F` requests one small actor. Its dispatch at `$04:D924` selects `$04:D971`. The actor initializes its private Y to live camera top + 240 and immediately arms record zero. Movement writes the integer part of its 16.8 position to $1F40. The controller exposes its initial line before the first write, when the line is still offscreen.

Each record in `$06:EA09` holds a target index, speed byte offset and a little-endian hold count. Targets are camera-relative heights in `$06:EA49`. Speeds are 8.8 words in `$06:EA53`. A smaller target index than the last one reverses the sign for downward motion. The sequence repeats after 16 records. These values count updates of this actor, independent of render rate.

| Index | Height | Upward speed × 256 | Hold | First arrival update |
|---|---|---|---|---|
| 0 | 112 | 256 | 180 | 128 |
| 1 | 144 | −64 | 150 | 437 |
| 2 | 48 | 512 | 130 | 636 |
| 3 | 80 | −256 | 80 | 799 |
| 4 | 64 | 64 | 90 | 941 |
| 5 | 96 | −512 | 120 | 1048 |
| 6 | 80 | 64 | 180 | 1233 |
| 7 | 128 | −256 | 120 | 1462 |
| 8 | 48 | 64 | 220 | 1903 |
| 9 | 72 | −512 | 50 | 2136 |
| 10 | 112 | −64 | 300 | 2344 |
| 11 | 88 | 256 | 100 | 2669 |
| 12 | 128 | −64 | 480 | 2930 |
| 13 | 64 | 512 | 120 | 3443 |
| 14 | 48 | 64 | 200 | 3625 |
| 15 | 160 | −256 | 240 | 3938 |

`$04:D9E4` compares the low byte of the current line minus camera top before moving. The update after arrival enters the hold. The last countdown update arms the next motion. For example, record 4 stops at 64.75, retaining the fraction through subsequent records. For a fixed camera and no skipped actor updates, the first wrap arms record zero on update 4179 with the line at 160.75.

`$07:C2A8` selects next-turn body gravity after movement. An integer position strictly below the line gets 48/256, equality and positions above it get 96/256. The player's water comparison at `$08:C01D` also checks for an inactive zero line. `$08:C029` compares previous and current Y for crossing effects. Summons compare their origins at `$04:AAA3` and copy the line at `$04:AAE5`.

At `$08:9448` the tile marker and spray countdown run before player dispatch.
The call at `$08:947E` then tests the current integer waterline against both
the old and new player Y. Equality is dry. A stationary player does not splash
when the water rises. A downward crossing arms 32 spray ticks even before the
allocation at `$08:C0B2`. A successful allocation copies the line, requests
sound $14 and uses animation 0 on entry or 1 on exit. The following updates
at `$01:EBBE` track the line without changing the fractional Y byte.
For rising bubbles, `$01:EBFE` probes tile water at Y minus three, while
`$01:EBE2` tests the bubble origin against the moving line. The breath timer
at `$08:C12D` tests tile flag $70 and clears only after allocation.
The device-free player tests cover both crossing directions, exact equality,
submersion without player movement and a rising bubble. They do not certify
the room's palette or scanline composition.

At the lethal hit `$07:C350` writes $FF to $7F:CD91. `$04:D9DA` tests its sign only on motion turns. Defeat during a hold leaves the actor waiting until that hold ends. Retirement leaves the last line unchanged. The positive summon-clear signal $01 has no effect on water movement.

`X2BubbleCrabTerrainTests` uses the shipped rooms for entry, mirrored wall limits, the rematch ceiling strip and gravity around the waterline. `X2BubbleCrabWaterTests` covers the full first sequence, the next target, fractional position, defeat during movement and a save during the final wait before retirement. Set `XSHARP_TEST_ROM_X2` to verify the source routine, records and descriptors against the supplied image. These tests do not establish visual parity, slot availability or end-to-end replay timing.
