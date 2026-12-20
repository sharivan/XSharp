# X3 intermediate room doors

The eight Maverick maps contain 25 type 0 event `$11` placements in addition to 16 regular `$07` doors. The other seven packaged X3 maps contain no `$11` door. Each Maverick map places a Byte event (type 3, `$47`) and a Bit event (type 3, `$46`) at the same location between two of these doors. The event list alone does not prove which actor runs in a given playthrough.

## Paired rooms

Door cells give the decimal native event index, hexadecimal opening pattern and decimal world coordinates. Bounds are the containing 256×256 map scene in half-open intervals, derived from the entrance boundary at X + 8. They describe geometry, not the runtime camera lock. Actor indices refer to the same map's `events/native.json`.

| Stage | Entrance | Exit | Scene X | Scene Y | Actor events |
|---|---|---|---|---|---|
| 01 | #38 $00 (2552,1431) | #42 $01 (2808,1431) | [2560,2816) | [1280,1536) | #41 Genjibo |
| 01 | #88 $01 (5880,1431) | #91 $01 (6136,1431) | [5888,6144) | [1280,1536) | #89 Byte, #90 Bit |
| 02 | #41 $02 (2808,1447) | #44 $02 (3064,1447) | [2816,3072) | [1280,1536) | #42 Byte, #43 Bit |
| 03 | #30 $03 (2296,2887) | #33 $03 (2552,2983) | [2304,2560) | [2816,3072) | #31 Byte, #32 Bit |
| 04 | #34 $09 (2040,615) | #38 $08 (2296,679) | [2048,2304) | [512,768) | #36 Byte, #37 Bit |
| 04 | #94 $0F (4344,1383) | #98 $0A (4600,1447) | [4352,4608) | [1280,1536) | #96 Hotareeca |
| 05 | #81 $04 (2552,1191) | #95 $04 (2808,1191) | [2560,2816) | [1024,1280) | #91 Byte, #92 Bit |
| 06 | #38 $05 (2296,1687) | #43 $05 (2552,1687) | [2304,2560) | [1536,1792) | #41 Byte, #42 Bit |
| 07 | #50 $07 (2296,1703) | #54 $0D (2552,1703) | [2304,2560) | [1536,1792) | #52 Byte, #53 Bit |
| 08 | #43 $0C (2552,935) | #50 $0C (2808,935) | [2560,2816) | [768,1024) | #49 Worm Seeker-R |
| 08 | #74 $0B (5368,679) | #78 $0B (5624,679) | [5376,5632) | [512,768) | #76 Byte, #77 Bit |

Three other placements have no matching `$11` exit one scene later. Preserve these independent events instead of inferring a pair from the actor list.

| Stage | Door | Scene X | Scene Y | Nearby event |
|---|---|---|---|---|
| 03 | #81 $03 (4600,1447) | [4608,4864) | [1280,1536) | Checkpoint 1 |
| 06 | #103 $06 (5368,2727) | [5376,5632) | [2560,2816) | #108 type 3 ID $2A |
| 07 | #97 $0E (4088,1447) | [4096,4352) | [1280,1536) | #101 Hell Crusher |

## Foreground writes and clearance

For both vertical door families the closed rectangle starts at (event X − 8, event Y − 23) and spans two columns of three 16×16 blocks of collision material `$3D`. The X3 room close handler at `$01:E269` reads three stage-specific little-endian words from `$06:D5F9 + 6 × stage` and repeats the column. In stage order 01 through 08 the triples in hex are `0F/1F/2F`, `0E/0F/10`, `B4/B5/B6`, `06/05/04`, `04/05/06`, `0E/1E/2E`, `01/02/03` and `04/05/06`.

The opening handler at `$01:E317` reads six words from `$06:D737 + 12 × (parameter & $3F)` in column order. Regular X3 doors read `$06:D59F` and `$06:D653` for closing and opening respectively. Each room event exports `boss_door` with `Style = Room` and `secondDoor = false`. The Hotareeca exit in stage 04 uses pattern `$0A` and a 255-frame post-close hold.

* The immediate rows above and below the closed panels are solid `$3B`. The side cells and restored panels use air `$00`, except for water `$0D` on both sides and both columns of stage 04 #94 and on the left side and left column of #98.
* At 03 #30, 04 #34 and 04 #94 the first cell beyond the right edge lacks support at the door's base height. The exit is lower by 96, 64 and 64 pixels respectively. Do not assume a continuous floor through these rooms.

Evidence is static. Compare the ROM tables with each package's `events/native.json`, `layouts/layouts.json`, `scenes/scenes.json`, `blocks/blocks.json` and `tilemaps/ForegroundTilemap.json` using `tools/levels/test_native_boss_doors.py`. The tests check placement, foreground associations and editable project properties. They do not establish whole-scene movie parity.
