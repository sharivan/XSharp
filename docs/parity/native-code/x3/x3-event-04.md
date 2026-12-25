# X3 — Player crossings change the background offsets after the follow pass

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 2 ID $04 records a side, checks it on each active pass and calls a direction-specific setter on a change. Equality belongs to the forward side. The ordinary background pass precedes type 2, so a crossing cannot alter that earlier sample. It can still write on the update that retires the marker. Parsing the ROM event streams at $3C:CE4B independently reproduced all 39 source placements in stages 0 through 12 and 14, with 23 X tests and 16 Y tests. Stage 14 supplies the alternate route for stage 11. Both use selector $2B at (1664,1920). Selector $2C at (4288,384) occurs only on the alternate route. Across the 39 records, 24 backward actions and 20 forward actions keep the prior mode. The other actions write a new mode.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 controller at D | +$00 | 1 | Activity byte in a 16-byte slot. Ordinary dispatch accepts any nonzero value. Restricted dispatch requires bit 7. | `80:DF75`, `80:DB65`, `80:DB86`, `02:D92A` |
| Type 2 controller at D | +$01 | 1 | Even phase displacement. Zero seeds the side, 2 monitors it. | `03:C478`, `03:C48F`, `02:D92A` |
| Type 2 controller at D | +$02 | 1 | Prior side. Zero denotes forward or equality, 2 denotes backward. Initialization can fall through without writing zero. | `03:C498`, `03:C49A`, `03:C4AA`, `03:C4B9` |
| Type 2 controller at D | +$03 | 1 | Adjacent byte cleared by word-sized STZ on forward crossings and cleanup. The reverse STX only changes +$02. | `03:C4B9`, `02:D92C` |
| Type 2 controller at D | +$05 | 2 | Integer event X in pixels, loaded from the low 13 bits of the source coordinate. Also used for camera clipping. | `80:DF6B`, `80:DF70`, `80:DF72`, `03:C4CC`, `02:D58D` |
| Type 2 controller at D | +$08 | 2 | Integer event Y in pixels, also used for camera clipping. | `80:DF53`, `80:DF59`, `03:C4CC`, `02:D59C` |
| Type 2 controller at D | +$0A | 1 | Controller ID $04 selects the veneer through twice this value. | `80:DF5F`, `80:DB69`, `80:DB8A` |
| Type 2 controller at D | +$0B | 1 | Selector $00 through $2C in the reviewed tables. It indexes the axis by byte and the action tables by word. | `80:DF65`, `03:C4C3`, `03:C4AC`, `03:C4BB` |
| Type 2 controller at D | +$0C | 2 | WRAM bank $7E offset of the source marker. The high byte fetched with the selector at +$0B does not influence the byte-sized action index. | `80:DF7C`, `02:D91B`, `02:D924`, `03:C4AF`, `03:C4BE` |
| Low WRAM | $09DD | 2 | Player integer X selected by offset $05 from $09D8. | `03:C4C8`, `03:C4C9` |
| Low WRAM | $09E0 | 2 | Player integer Y selected by offset $08 from $09D8. | `03:C4C8`, `03:C4C9` |
| Low WRAM | $1E5D | 2 | Horizontal camera sample in pixels used for retirement. | `02:D58F` |
| Low WRAM | $1E60 | 2 | Vertical camera sample in pixels used for retirement. | `02:D59E` |
| Low WRAM | $1F2A | 1 | Nonzero selects the pass that requires activity bit 7. | `80:DA23`, `80:DA26` |
| Low WRAM | $1F2B | 1 | Nonzero skips the background call on the scheduler path shown here. | `80:DA08`, `80:DA0B` |
| $06:DFBE | +selector | 1 | Axis bytes for 45 rows. $05 compares X against a vertical line and $08 compares Y against a horizontal line. | `03:C4C5`, `03:C4C8` |
| $03:F50C | +2 * selector | 2 | Backward program-bank word. Exactly 45 entries precede the forward directory. | `03:C4AF`, `03:C4B0` |
| $03:F566 | +2 * selector | 2 | Forward program-bank word. The last row starts at $03:F5BE and the first setter starts at $03:F5C0. | `03:C4BE`, `03:C4BF` |
| Low WRAM | $1E99 | 1 | Mode byte indexing the background dispatch table by even offset. A setter without this store leaves it unchanged. | `80:E0DA`, `03:F5D0`, `03:F5E4`, `03:F5F8`, `03:F60C`, `03:F67B`, `03:F68F`, `03:F6F1`, `03:F6F9`, `03:F71A`, `03:F72E`, `03:F742`, `03:F756`, `03:F7DF`, `03:F800`, `03:F814`, `03:F828`, `03:F83C`, `03:F850`, `03:F864`, `03:F878`, `03:F88C`, `03:F8A0`, `03:F8B4`, `03:F8C8`, `03:F903`, `03:F917` |
| Low WRAM | $1EA2 | 2 | Signed horizontal pixel offset shared by the background controller. A later setter overwrites the previous value. | `03:F5C3`, `03:F5D7`, `03:F5EB`, `03:F5FF`, `03:F613`, `03:F620`, `03:F62D`, `03:F63A`, `03:F647`, `03:F654`, `03:F661`, `03:F66E`, `03:F682`, `03:F696`, `03:F6A3`, `03:F6B0`, `03:F6BD`, `03:F6CA`, `03:F6D7`, `03:F6E4`, `03:F700`, `03:F70D`, `03:F721`, `03:F735`, `03:F749`, `03:F75D`, `03:F76A`, `03:F777`, `03:F784`, `03:F791`, `03:F79E`, `03:F7AB`, `03:F7B8`, `03:F7C5`, `03:F7D2`, `03:F7E6`, `03:F7F3`, `03:F807`, `03:F81B`, `03:F82F`, `03:F843`, `03:F857`, `03:F86B`, `03:F87F`, `03:F893`, `03:F8A7`, `03:F8BB`, `03:F8CF`, `03:F8DC`, `03:F8E9`, `03:F8F6`, `03:F90A`, `03:F91E`, `03:F92B`, `03:F938`, `03:F945`, `03:F952` |
| Low WRAM | $1EA4 | 2 | Signed vertical pixel offset. All placed actions set both offsets, even when the mode stays unchanged. | `03:F5C9`, `03:F5DD`, `03:F5F1`, `03:F605`, `03:F619`, `03:F626`, `03:F633`, `03:F640`, `03:F64D`, `03:F65A`, `03:F667`, `03:F674`, `03:F688`, `03:F69C`, `03:F6A9`, `03:F6B6`, `03:F6C3`, `03:F6D0`, `03:F6DD`, `03:F6EA`, `03:F706`, `03:F713`, `03:F727`, `03:F73B`, `03:F74F`, `03:F763`, `03:F770`, `03:F77D`, `03:F78A`, `03:F797`, `03:F7A4`, `03:F7B1`, `03:F7BE`, `03:F7CB`, `03:F7D8`, `03:F7EC`, `03:F7F9`, `03:F80D`, `03:F821`, `03:F835`, `03:F849`, `03:F85D`, `03:F871`, `03:F885`, `03:F899`, `03:F8AD`, `03:F8C1`, `03:F8D5`, `03:F8E2`, `03:F8EF`, `03:F8FC`, `03:F910`, `03:F924`, `03:F931`, `03:F93E`, `03:F94B`, `03:F958` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DA14` | `C6 E0` | `80` | `80:E0C6` | `80:DA13` | Current background calculation precedes the controller pass. |
| `80:DA29` | `7E DB` | `80` | `80:DB7E` | `80:DA28` | Restricted type 2 dispatch. |
| `80:DA2E` | `5D DB` | `80` | `80:DB5D` | `80:DA2D` | Ordinary type 2 dispatch. |
| `80:F6D7` | `29 F7` | `80` | `80:F729` | `80:DB6D` | ID $04 at byte offset $08 into $80:F6CF. The restricted pass reads the same word. |
| `80:F72A` | `73 C4 03` | encoded | `03:C473` | `80:F729` | Type 2 ID $04 enters the player crossing controller. |
| `03:C489` | `8D C4` | `03` | `03:C48D` | `03:C47A` | Phase 0 sets up the side observation. |
| `03:C48B` | `9A C4` | `03` | `03:C49A` | `03:C47A` | Phase 2 tests transitions directly. |
| `03:C49F` | `A3 C4` | `03` | `03:C4A3` | `03:C49C` | Side 0 waits for a negative difference. |
| `03:C4A1` | `B4 C4` | `03` | `03:C4B4` | `03:C49C` | Side 2 waits for equality or a positive difference. |
| `03:C492` | `C3 C4` | `03` | `03:C4C3` | `03:C491` | Sample the initial side. |
| `03:C4A4` | `C3 C4` | `03` | `03:C4C3` | `03:C4A3` | Test for backward motion across the line. |
| `03:C4B5` | `C3 C4` | `03` | `03:C4C3` | `03:C4B4` | Test for forward motion across the line. |
| `03:C47E` | `8A D5 02` | encoded | `02:D58A` | `03:C47D` | Evaluate the camera-relative window only after the action. |
| `03:C484` | `17 D9 02` | encoded | `02:D917` | `03:C483` | Rearm and retire when the gate sets carry. |
| `03:F50C` | `C0 F5` | `03` | `03:F5C0` | `03:C4B0` | Selector $00 on X, backward crossing. Source stage 4. |
| `03:F566` | `D4 F5` | `03` | `03:F5D4` | `03:C4BF` | Selector $00 on X, forward crossing. Source stage 4. |
| `03:F50E` | `E8 F5` | `03` | `03:F5E8` | `03:C4B0` | Selector $01 on Y, backward crossing. Source stage 4. |
| `03:F568` | `D4 F5` | `03` | `03:F5D4` | `03:C4BF` | Selector $01 on Y, forward crossing. Source stage 4. |
| `03:F510` | `E8 F5` | `03` | `03:F5E8` | `03:C4B0` | Selector $02 on Y, backward crossing. Source stage 4. |
| `03:F56A` | `FC F5` | `03` | `03:F5FC` | `03:C4BF` | Selector $02 on Y, forward crossing. Source stage 4. |
| `03:F512` | `10 F6` | `03` | `03:F610` | `03:C4B0` | Selector $03 on Y, backward crossing. No source placement found. |
| `03:F56C` | `1D F6` | `03` | `03:F61D` | `03:C4BF` | Selector $03 on Y, forward crossing. No source placement found. |
| `03:F514` | `1D F6` | `03` | `03:F61D` | `03:C4B0` | Selector $04 on Y, backward crossing. Source stage 2. |
| `03:F56E` | `2A F6` | `03` | `03:F62A` | `03:C4BF` | Selector $04 on Y, forward crossing. Source stage 2. |
| `03:F516` | `37 F6` | `03` | `03:F637` | `03:C4B0` | Selector $05 on Y, backward crossing. Source stage 2. |
| `03:F570` | `2A F6` | `03` | `03:F62A` | `03:C4BF` | Selector $05 on Y, forward crossing. Source stage 2. |
| `03:F518` | `37 F6` | `03` | `03:F637` | `03:C4B0` | Selector $06 on X, backward crossing. Source stage 2. |
| `03:F572` | `44 F6` | `03` | `03:F644` | `03:C4BF` | Selector $06 on X, forward crossing. Source stage 2. |
| `03:F51A` | `51 F6` | `03` | `03:F651` | `03:C4B0` | Selector $07 on Y, backward crossing. Source stage 0. |
| `03:F574` | `5E F6` | `03` | `03:F65E` | `03:C4BF` | Selector $07 on Y, forward crossing. Source stage 0. |
| `03:F51C` | `5E F6` | `03` | `03:F65E` | `03:C4B0` | Selector $08 on Y, backward crossing. Source stage 0. |
| `03:F576` | `6B F6` | `03` | `03:F66B` | `03:C4BF` | Selector $08 on Y, forward crossing. Source stage 0. |
| `03:F51E` | `7F F6` | `03` | `03:F67F` | `03:C4B0` | Selector $09 on Y, backward crossing. Source stage 0. |
| `03:F578` | `6B F6` | `03` | `03:F66B` | `03:C4BF` | Selector $09 on Y, forward crossing. Source stage 0. |
| `03:F520` | `7F F6` | `03` | `03:F67F` | `03:C4B0` | Selector $0A on X, backward crossing. Source stage 0. |
| `03:F57A` | `93 F6` | `03` | `03:F693` | `03:C4BF` | Selector $0A on X, forward crossing. Source stage 0. |
| `03:F522` | `A0 F6` | `03` | `03:F6A0` | `03:C4B0` | Selector $0B on X, backward crossing. Source stage 1. |
| `03:F57C` | `AD F6` | `03` | `03:F6AD` | `03:C4BF` | Selector $0B on X, forward crossing. Source stage 1. |
| `03:F524` | `AD F6` | `03` | `03:F6AD` | `03:C4B0` | Selector $0C on X, backward crossing. Source stage 1. |
| `03:F57E` | `BA F6` | `03` | `03:F6BA` | `03:C4BF` | Selector $0C on X, forward crossing. Source stage 1. |
| `03:F526` | `BA F6` | `03` | `03:F6BA` | `03:C4B0` | Selector $0D on X, backward crossing. Source stage 1. |
| `03:F580` | `C7 F6` | `03` | `03:F6C7` | `03:C4BF` | Selector $0D on X, forward crossing. Source stage 1. |
| `03:F528` | `D4 F6` | `03` | `03:F6D4` | `03:C4B0` | Selector $0E on X, backward crossing. Source stage 3. |
| `03:F582` | `E1 F6` | `03` | `03:F6E1` | `03:C4BF` | Selector $0E on X, forward crossing. Source stage 3. |
| `03:F52A` | `E1 F6` | `03` | `03:F6E1` | `03:C4B0` | Selector $0F on X, backward crossing. No source placement found. |
| `03:F584` | `F5 F6` | `03` | `03:F6F5` | `03:C4BF` | Selector $0F on X, forward crossing. No source placement found. |
| `03:F52C` | `FD F6` | `03` | `03:F6FD` | `03:C4B0` | Selector $10 on X, backward crossing. Source stage 5. |
| `03:F586` | `0A F7` | `03` | `03:F70A` | `03:C4BF` | Selector $10 on X, forward crossing. Source stage 5. |
| `03:F52E` | `0A F7` | `03` | `03:F70A` | `03:C4B0` | Selector $11 on X, backward crossing. Source stage 5. |
| `03:F588` | `1E F7` | `03` | `03:F71E` | `03:C4BF` | Selector $11 on X, forward crossing. Source stage 5. |
| `03:F530` | `1E F7` | `03` | `03:F71E` | `03:C4B0` | Selector $12 on X, backward crossing. No source placement found. |
| `03:F58A` | `32 F7` | `03` | `03:F732` | `03:C4BF` | Selector $12 on X, forward crossing. No source placement found. |
| `03:F532` | `32 F7` | `03` | `03:F732` | `03:C4B0` | Selector $13 on X, backward crossing. No source placement found. |
| `03:F58C` | `46 F7` | `03` | `03:F746` | `03:C4BF` | Selector $13 on X, forward crossing. No source placement found. |
| `03:F534` | `5A F7` | `03` | `03:F75A` | `03:C4B0` | Selector $14 on Y, backward crossing. Source stage 6. |
| `03:F58E` | `67 F7` | `03` | `03:F767` | `03:C4BF` | Selector $14 on Y, forward crossing. Source stage 6. |
| `03:F536` | `67 F7` | `03` | `03:F767` | `03:C4B0` | Selector $15 on Y, backward crossing. Source stage 6. |
| `03:F590` | `74 F7` | `03` | `03:F774` | `03:C4BF` | Selector $15 on Y, forward crossing. Source stage 6. |
| `03:F538` | `74 F7` | `03` | `03:F774` | `03:C4B0` | Selector $16 on X, backward crossing. Source stage 6. |
| `03:F592` | `81 F7` | `03` | `03:F781` | `03:C4BF` | Selector $16 on X, forward crossing. Source stage 6. |
| `03:F53A` | `8E F7` | `03` | `03:F78E` | `03:C4B0` | Selector $17 on X, backward crossing. Source stage 8. |
| `03:F594` | `9B F7` | `03` | `03:F79B` | `03:C4BF` | Selector $17 on X, forward crossing. Source stage 8. |
| `03:F53C` | `9B F7` | `03` | `03:F79B` | `03:C4B0` | Selector $18 on Y, backward crossing. Source stage 8. |
| `03:F596` | `A8 F7` | `03` | `03:F7A8` | `03:C4BF` | Selector $18 on Y, forward crossing. Source stage 8. |
| `03:F53E` | `A8 F7` | `03` | `03:F7A8` | `03:C4B0` | Selector $19 on X, backward crossing. No source placement found. |
| `03:F598` | `B5 F7` | `03` | `03:F7B5` | `03:C4BF` | Selector $19 on X, forward crossing. No source placement found. |
| `03:F540` | `B5 F7` | `03` | `03:F7B5` | `03:C4B0` | Selector $1A on X, backward crossing. No source placement found. |
| `03:F59A` | `C2 F7` | `03` | `03:F7C2` | `03:C4BF` | Selector $1A on X, forward crossing. No source placement found. |
| `03:F542` | `CF F7` | `03` | `03:F7CF` | `03:C4B0` | Selector $1B on X, backward crossing. Source stage 7. |
| `03:F59C` | `E3 F7` | `03` | `03:F7E3` | `03:C4BF` | Selector $1B on X, forward crossing. Source stage 7. |
| `03:F544` | `04 F8` | `03` | `03:F804` | `03:C4B0` | Selector $1C on Y, backward crossing. Source stage 7. |
| `03:F59E` | `F0 F7` | `03` | `03:F7F0` | `03:C4BF` | Selector $1C on Y, forward crossing. Source stage 7. |
| `03:F546` | `18 F8` | `03` | `03:F818` | `03:C4B0` | Selector $1D on X, backward crossing. Source stage 7. |
| `03:F5A0` | `2C F8` | `03` | `03:F82C` | `03:C4BF` | Selector $1D on X, forward crossing. Source stage 7. |
| `03:F548` | `2C F8` | `03` | `03:F82C` | `03:C4B0` | Selector $1E on X, backward crossing. No source placement found. |
| `03:F5A2` | `40 F8` | `03` | `03:F840` | `03:C4BF` | Selector $1E on X, forward crossing. No source placement found. |
| `03:F54A` | `54 F8` | `03` | `03:F854` | `03:C4B0` | Selector $1F on Y, backward crossing. Source stage 9. |
| `03:F5A4` | `68 F8` | `03` | `03:F868` | `03:C4BF` | Selector $1F on Y, forward crossing. Source stage 9. |
| `03:F54C` | `68 F8` | `03` | `03:F868` | `03:C4B0` | Selector $20 on X, backward crossing. Source stage 9. |
| `03:F5A6` | `7C F8` | `03` | `03:F87C` | `03:C4BF` | Selector $20 on X, forward crossing. Source stage 9. |
| `03:F54E` | `7C F8` | `03` | `03:F87C` | `03:C4B0` | Selector $21 on X, backward crossing. Source stage 9. |
| `03:F5A8` | `90 F8` | `03` | `03:F890` | `03:C4BF` | Selector $21 on X, forward crossing. Source stage 9. |
| `03:F550` | `90 F8` | `03` | `03:F890` | `03:C4B0` | Selector $22 on X, backward crossing. Source stage 9. |
| `03:F5AA` | `A4 F8` | `03` | `03:F8A4` | `03:C4BF` | Selector $22 on X, forward crossing. Source stage 9. |
| `03:F552` | `CC F8` | `03` | `03:F8CC` | `03:C4B0` | Selector $23 on X, backward crossing. Source stage 10. |
| `03:F5AC` | `D9 F8` | `03` | `03:F8D9` | `03:C4BF` | Selector $23 on X, forward crossing. Source stage 10. |
| `03:F554` | `D9 F8` | `03` | `03:F8D9` | `03:C4B0` | Selector $24 on X, backward crossing. Source stage 10. |
| `03:F5AE` | `E6 F8` | `03` | `03:F8E6` | `03:C4BF` | Selector $24 on X, forward crossing. Source stage 10. |
| `03:F556` | `E6 F8` | `03` | `03:F8E6` | `03:C4B0` | Selector $25 on X, backward crossing. Source stage 10. |
| `03:F5B0` | `F3 F8` | `03` | `03:F8F3` | `03:C4BF` | Selector $25 on X, forward crossing. Source stage 10. |
| `03:F558` | `E6 F8` | `03` | `03:F8E6` | `03:C4B0` | Selector $26 on X, backward crossing. Source stage 10. |
| `03:F5B2` | `07 F9` | `03` | `03:F907` | `03:C4BF` | Selector $26 on X, forward crossing. Source stage 10. |
| `03:F55A` | `1B F9` | `03` | `03:F91B` | `03:C4B0` | Selector $27 on Y, backward crossing. Source stage 12. |
| `03:F5B4` | `28 F9` | `03` | `03:F928` | `03:C4BF` | Selector $27 on Y, forward crossing. Source stage 12. |
| `03:F55C` | `A4 F8` | `03` | `03:F8A4` | `03:C4B0` | Selector $28 on X, backward crossing. Source stage 9. |
| `03:F5B6` | `B8 F8` | `03` | `03:F8B8` | `03:C4BF` | Selector $28 on X, forward crossing. Source stage 9. |
| `03:F55E` | `04 F8` | `03` | `03:F804` | `03:C4B0` | Selector $29 on X, backward crossing. Source stage 7. |
| `03:F5B8` | `18 F8` | `03` | `03:F818` | `03:C4BF` | Selector $29 on X, forward crossing. Source stage 7. |
| `03:F560` | `E3 F7` | `03` | `03:F7E3` | `03:C4B0` | Selector $2A on Y, backward crossing. Source stage 7. |
| `03:F5BA` | `F0 F7` | `03` | `03:F7F0` | `03:C4BF` | Selector $2A on Y, forward crossing. Source stage 7. |
| `03:F562` | `35 F9` | `03` | `03:F935` | `03:C4B0` | Selector $2B on Y, backward crossing. Source stages 11, 14. |
| `03:F5BC` | `42 F9` | `03` | `03:F942` | `03:C4BF` | Selector $2B on Y, forward crossing. Source stages 11, 14. |
| `03:F564` | `42 F9` | `03` | `03:F942` | `03:C4B0` | Selector $2C on X, backward crossing. Source stage 14. |
| `03:F5BE` | `4F F9` | `03` | `03:F94F` | `03:C4BF` | Selector $2C on X, forward crossing. Source stage 14. |
| `80:E0F5` | `12 E1` | `80` | `80:E112` | `80:E0DC` | Mode $02 selects Half in the earlier background pass. |
| `80:E0F7` | `A3 E1` | `80` | `80:E1A3` | `80:E0DC` | Mode $04 selects Full in the earlier background pass. |
| `80:E0FF` | `11 E1` | `80` | `80:E111` | `80:E0DC` | Mode $0C selects Hold in the earlier background pass. |
| `80:E101` | `B6 E1` | `80` | `80:E1B6` | `80:E0DC` | Mode $0E selects HalfX in the earlier background pass. |
| `80:E103` | `BB E1` | `80` | `80:E1BB` | `80:E0DC` | Mode $10 selects HalfY in the earlier background pass. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DA08

Identify the background pass that can run before controller dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DA08   8   8   LDX $1F2B         ; Read the gate for the camera and background calls.
80:DA0B   8   8   BNE $80:DA16      ; When nonzero skip the three calls and continue with small effects.
80:DA0D   8   8   JSR $DFC6         ; Run the first camera-related call.
80:DA10   8   8   JSR $DD27         ; Run the next scheduled helper.
80:DA13   8   8   JSR $E0C6         ; Dispatch the current background mode before the later type 2 pass.
```

### 80:DA23

Choose a type 2 pass after the intervening small effects.

```asm
; Source    M   X   Instruction       Interpretation
80:DA23   8   8   LDX $1F2A         ; Test the type 2 restriction byte.
80:DA26   8   8   BEQ $80:DA2D      ; Zero selects the ordinary pass.
80:DA28   8   8   JSR $DB7E         ; Restricted dispatch requires activity bit 7.
80:DA2B   8   8   BRA $80:DA30      ; Skip the ordinary pass after the restricted one.
```

### 80:DA2D

Use ordinary controller dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DA2D   8   8   JSR $DB5D         ; Visit every type 2 slot with a nonzero activity byte.
```

### 80:DB5D

Select a type 2 item by ID and restore eight-bit widths at the end of the slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DB5D   8   8   REP #$20
80:DB5F  16   8   LDA #$1D18        ; The first of 16 slots starts at $1D18.
80:DB62  16   8   TCD               ; Move the slot base into D.
80:DB63  16   8   SEP #$30          ; Force 8-bit A and indexes before each handler.
80:DB65   8   8   LDA $00
80:DB67   8   8   BEQ $80:DB70      ; Skip an inactive slot.
80:DB69   8   8   LDA $0A           ; Read the ID byte, then double it for a near pointer.
80:DB6B   8   8   ASL A
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; ID $04 selects the word at $80:F6D7.
80:DB70   8   8   REP #$21          ; Widen A and clear carry before stepping.
80:DB72  16   8   TDC
80:DB73  16   8   ADC #$0010        ; Advance by 16 bytes.
80:DB76  16   8   CMP #$1E18
80:DB79  16   8   BCC $80:DB62      ; Repeat while the next base is below $1E18.
80:DB7B  16   8   SEP #$30
80:DB7D   8   8   RTS
```

### 80:DB7E

The restricted pass uses the same slot range and dispatch table.

```asm
; Source    M   X   Instruction       Interpretation
80:DB7E   8   8   REP #$20
80:DB80  16   8   LDA #$1D18        ; Start at the same controller pool.
80:DB83  16   8   TCD
80:DB84  16   8   SEP #$30          ; Set eight-bit widths before sampling activity.
80:DB86   8   8   LDA $00
80:DB88   8   8   BPL $80:DB91      ; Skip any activity value with bit 7 clear, including $01.
80:DB8A   8   8   LDA $0A
80:DB8C   8   8   ASL A
80:DB8D   8   8   TAX
80:DB8E   8   8   JSR ($F6CF,X)     ; Dispatch through the same program-bank table.
80:DB91   8   8   REP #$21
80:DB93  16   8   TDC
80:DB94  16   8   ADC #$0010        ; Add the 16-byte stride.
80:DB97  16   8   CMP #$1E18
80:DB9A  16   8   BCC $80:DB83      ; Loop below the same exclusive limit.
80:DB9C  16   8   SEP #$30
80:DB9E   8   8   RTS
```

### 80:F729

Enter the crossing handler through the program-bank veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F729   8   8   JSL $03C473       ; The long call inherits D at this slot and M=X=8 from either pass.
80:F72D   8   8   RTS               ; Return to the slot scan after the handler restores its status.
```

### 03:C473

Dispatch one controller phase with word comparisons and byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
03:C473   8   8   PHP               ; Save the caller's status across all paths, including cleanup.
03:C474   8   8   REP #$20          ; Select 16-bit A for comparing integer coordinates.
03:C476  16   8   SEP #$10          ; Force X and Y to eight bits for state and selector indexing.
03:C478  16   8   LDX $01           ; Use the phase byte directly as a two-byte table displacement.
03:C47A  16   8   JSR ($C489,X)     ; Call initialization or the side monitor. Some setters return with 8-bit A.
```

### 03:C47D

Test retirement after the selected action. M=16 is the no-change path. A mode write can instead leave M=8 and the callee immediately widens it.

```asm
; Source    M   X   Instruction       Interpretation
03:C47D  16   8   JSL $02D58A       ; Use the event location on both axes regardless of which player coordinate triggered the action.
03:C481  16   8   BCC $03:C487      ; Carry clear keeps this slot active without any further write.
03:C483  16   8   JSL $02D917       ; Outside the two-axis window, release the source marker and clear the local state.
```

### 03:C487

Rejoin with eight-bit A. Retirement can leave X at 16 bits, which PLP also restores.

```asm
; Source    M   X   Instruction       Interpretation
03:C487   8   8   PLP               ; Recover the saved status on both exits.
```

### 03:C488

Return to the ID veneer.

```asm
; Source    M   X   Instruction       Interpretation
03:C488   8   8   RTL               ; The caller resumes in 8-bit A and index mode.
```

### 03:C48D

Set the phase to monitoring and seed the previous side.

```asm
; Source    M   X   Instruction       Interpretation
03:C48D  16   8   LDX #$02
03:C48F  16   8   STX $01           ; Store phase 2 as a single byte.
03:C491  16   8   JSR $C4C3         ; Sample the selected axis before falling through to the monitor.
03:C494  16   8   BPL $03:C49A      ; A clear N flag leaves the side byte alone. It is zero in a cleared slot.
03:C496  16   8   LDX #$02
03:C498  16   8   STX $02           ; A negative difference sets the prior side to 2 using byte-sized STX.
```

### 03:C49A

Dispatch the last observed side, including on the first update.

```asm
; Source    M   X   Instruction       Interpretation
03:C49A  16   8   LDX $02           ; Read the previous side as an even displacement.
03:C49C  16   8   JMP ($C49F,X)     ; Tail-jump to the opposite-side detector. Its RTS returns to the main phase caller.
```

### 03:C4A3

A previously forward player must move to the negative side for a backward crossing.

```asm
; Source    M   X   Instruction       Interpretation
03:C4A3  16   8   JSR $C4C3         ; Repeat the coordinate test. A freshly seeded slot sees the same coordinate twice.
03:C4A6  16   8   BPL $03:C4B3      ; A nonnegative result, including zero, preserves the previous state.
03:C4A8  16   8   LDX #$02
03:C4AA  16   8   STX $02           ; Commit side 2 before running any action. This STX changes one byte.
03:C4AC  16   8   LDA $0B           ; Load the selector and the adjacent byte as a word.
03:C4AE  16   8   ASL A
03:C4AF  16   8   TAX               ; After doubling, eight-bit X discards the contribution of +$0C.
03:C4B0  16   8   JSR ($F50C,X)     ; Call the backward word table in the program bank, indexed by twice the selector.
```

### 03:C4B3

Return from the backward detector.

```asm
; Source    M   X   Instruction       Interpretation
03:C4B3  16   8   RTS               ; RTS is independent of the M flag. Setters that changed mode return here with M=8.
```

### 03:C4B4

A previously backward player crosses forward on equality or a positive difference.

```asm
; Source    M   X   Instruction       Interpretation
03:C4B4  16   8   JSR $C4C3         ; Compare the current player coordinate against the same marker.
03:C4B7  16   8   BMI $03:C4C2      ; Remain on side 2 while N is set.
03:C4B9  16   8   STZ $02           ; Word-sized STZ resets both side +$02 and adjacent +$03.
03:C4BB  16   8   LDA $0B           ; Load the parameter together with the adjacent marker byte.
03:C4BD  16   8   ASL A
03:C4BE  16   8   TAX               ; Transfer only the low byte of the doubled value to X.
03:C4BF  16   8   JSR ($F566,X)     ; Call the forward action from the second program-bank table.
```

### 03:C4C2

Return from the forward detector.

```asm
; Source    M   X   Instruction       Interpretation
03:C4C2  16   8   RTS               ; A mode-changing action can return with M=8. The next long call normalizes it.
```

### 03:C4C3

Compare the selected integer coordinate, with the normal gameplay data bank assumed to be $06.

```asm
; Source    M   X   Instruction       Interpretation
03:C4C3  16   8   LDX $0B           ; Read the raw selector byte.
03:C4C5  16   8   LDA $DFBE,X       ; Fetch a word beginning at $06:DFBE plus the selector. Entries have a one-byte stride.
03:C4C8  16   8   TAX               ; Keep only its low byte, $05 for X or $08 for Y.
03:C4C9  16   8   LDA $09D8,X       ; Read the player integer at $09DD or $09E0.
03:C4CC  16   8   CMP $00,X         ; Compare against the same offset in the slot. Callers test the sign bit of the 16-bit subtraction, not carry.
03:C4CE  16   8   RTS               ; Return with comparison flags intact.
```

### 02:D58A

Test the slot relative to the camera. REP makes the result independent of the incoming accumulator width.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A  16   8   REP #$20          ; Widen A even if a setter just used SEP to write the mode byte.
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D         ; Subtract horizontal camera position from the event X.
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040        ; Bias the wrapped result by 64 pixels.
02:D596  16   8   CMP #$0180
02:D599  16   8   BCS $02:D5A8      ; Unsigned biased X at least 384 rejects the event immediately. The ordinary interval is [-64,320).
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60         ; Subtract vertical camera position from the event Y.
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040        ; Use the same 64-pixel bias.
02:D5A5  16   8   CMP #$0160        ; Carry clear accepts biased Y below 352. This corresponds to [-64,288).
02:D5A8  16   8   SEP #$20          ; Narrow A without disturbing the rejection carry.
02:D5AA   8   8   RTL
```

### 02:D917

Release a distant controller without restoring the previous background settings.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10          ; Use a word index for the event marker address.
02:D91B   8  16   LDX $0C           ; Read the optional source row pointer.
02:D91D   8  16   BEQ $02:D928      ; Skip the marker write for a null offset.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Switch DB to WRAM bank $7E.
02:D924   8  16   STZ $0000,X       ; Write a zero byte to the source marker, permitting another claim.
02:D927   8  16   PLB               ; Restore the previous DB.
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear the activity and phase bytes.
02:D92C  16  16   STZ $02           ; Clear the side and its adjacent byte.
02:D92E  16  16   STZ $0E           ; Clear the final word of the 16-byte record.
02:D930  16  16   SEP #$20
02:D932   8  16   RTL               ; The main routine restores the index width with PLP.
```

### 80:DF4D

On a successful camera claim, copy the source event into the chosen slot. DB is $3C here.

```asm
; Source    M   X   Instruction       Interpretation
80:DF4D   8  16   LDY #$0001        ; Y starts at source byte 1 after the event header.
80:DF50   8  16   LDA ($18),Y
80:DF52   8  16   INY
80:DF53   8  16   STA $0008,X       ; Copy the Y low byte to +$08.
80:DF56   8  16   LDA ($18),Y
80:DF58   8  16   INY
80:DF59   8  16   STA $0009,X       ; Copy its high byte to +$09.
80:DF5C   8  16   LDA ($18),Y
80:DF5E   8  16   INY
80:DF5F   8  16   STA $000A,X       ; Store event ID $04 for these placements.
80:DF62   8  16   LDA ($18),Y
80:DF64   8  16   INY
80:DF65   8  16   STA $000B,X       ; Copy the parameter byte unchanged to +$0B.
80:DF68   8  16   LDA ($18),Y
80:DF6A   8  16   INY
80:DF6B   8  16   STA $0005,X       ; Store integer X low.
80:DF6E   8  16   LDA ($18),Y
80:DF70   8  16   AND #$1F          ; Keep only five high X bits after removing the source flags.
80:DF72   8  16   STA $0006,X       ; Store the integer X high byte.
80:DF75   8  16   INC $0000,X       ; A free first word becomes activity 1 and phase 0. This path does not set the side byte.
80:DF78   8  16   REP #$20
80:DF7A  16  16   LDA $14
80:DF7C  16  16   STA $000C,X       ; Retain the two-byte WRAM event marker offset for later rearming.
```

### 80:E0C6

Identify the background mode consumer before type 2 processing.

```asm
; Source    M   X   Instruction       Interpretation
80:E0C6   8   8   PHP
80:E0C7   8   8   PHD
80:E0C8   8   8   REP #$20          ; Prepare word-sized background coordinate accesses.
80:E0CA  16   8   LDA #$1E98
80:E0CD  16   8   TCD               ; Use $1E98 as the background direct page.
80:E0CE  16   8   LDX $12
80:E0D0  16   8   BNE $80:E0DA      ; Skip the coordinate backup when +$12 is nonzero.
80:E0D2  16   8   LDA $05
80:E0D4  16   8   STA $22           ; Save current background X.
80:E0D6  16   8   LDA $08
80:E0D8  16   8   STA $24           ; Save current background Y.
80:E0DA  16   8   LDX $01           ; Load $1E99 as a byte offset using the eight-bit index.
80:E0DC  16   8   JSR ($E0F3,X)     ; Call the mode through the program-bank word table at $80:E0F3.
```

### 03:F5C0

Set background offsets for $00 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F5C0  16   8   LDA #$0080
03:F5C3  16   8   STA $1EA2         ; Set the X offset to 128 pixels.
03:F5C6  16   8   LDA #$0180
03:F5C9  16   8   STA $1EA4         ; Set the Y offset to 384 pixels.
03:F5CC  16   8   SEP #$20
03:F5CE   8   8   LDA #$02
03:F5D0   8   8   STA $1E99         ; Set mode $02 (Half) and return with M=8.
03:F5D3   8   8   RTS
```

### 03:F5D4

Set background offsets for $00 forward and $01 forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F5D4  16   8   LDA #$0200
03:F5D7  16   8   STA $1EA2         ; Set the X offset to 512 pixels.
03:F5DA  16   8   LDA #$FF00
03:F5DD  16   8   STA $1EA4         ; Set the Y offset to -256 pixels.
03:F5E0  16   8   SEP #$20
03:F5E2   8   8   LDA #$0E
03:F5E4   8   8   STA $1E99         ; Set mode $0E (HalfX) and return with M=8.
03:F5E7   8   8   RTS
```

### 03:F5E8

Set background offsets for $01 backward and $02 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F5E8  16   8   LDA #$FE00
03:F5EB  16   8   STA $1EA2         ; Set the X offset to -512 pixels.
03:F5EE  16   8   LDA #$0500
03:F5F1  16   8   STA $1EA4         ; Set the Y offset to 1280 pixels.
03:F5F4  16   8   SEP #$20
03:F5F6   8   8   LDA #$0E
03:F5F8   8   8   STA $1E99         ; Set mode $0E (HalfX) and return with M=8.
03:F5FB   8   8   RTS
```

### 03:F5FC

Set background offsets for $02 forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F5FC  16   8   LDA #$0100
03:F5FF  16   8   STA $1EA2         ; Set the X offset to 256 pixels.
03:F602  16   8   LDA #$FF00
03:F605  16   8   STA $1EA4         ; Set the Y offset to -256 pixels.
03:F608  16   8   SEP #$20
03:F60A   8   8   LDA #$02
03:F60C   8   8   STA $1E99         ; Set mode $02 (Half) and return with M=8.
03:F60F   8   8   RTS
```

### 03:F610

Set background offsets for $03 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F610  16   8   LDA #$0300
03:F613  16   8   STA $1EA2         ; Set the X offset to 768 pixels.
03:F616  16   8   LDA #$0000
03:F619  16   8   STA $1EA4         ; Set the Y offset to 0 pixels.
03:F61C  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F61D

Set background offsets for $03 forward and $04 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F61D  16   8   LDA #$0180
03:F620  16   8   STA $1EA2         ; Set the X offset to 384 pixels.
03:F623  16   8   LDA #$0080
03:F626  16   8   STA $1EA4         ; Set the Y offset to 128 pixels.
03:F629  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F62A

Set background offsets for $04 forward and $05 forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F62A  16   8   LDA #$FC00
03:F62D  16   8   STA $1EA2         ; Set the X offset to -1024 pixels.
03:F630  16   8   LDA #$0180
03:F633  16   8   STA $1EA4         ; Set the Y offset to 384 pixels.
03:F636  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F637

Set background offsets for $05 backward and $06 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F637  16   8   LDA #$0080
03:F63A  16   8   STA $1EA2         ; Set the X offset to 128 pixels.
03:F63D  16   8   LDA #$0380
03:F640  16   8   STA $1EA4         ; Set the Y offset to 896 pixels.
03:F643  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F644

Set background offsets for $06 forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F644  16   8   LDA #$F580
03:F647  16   8   STA $1EA2         ; Set the X offset to -2688 pixels.
03:F64A  16   8   LDA #$0580
03:F64D  16   8   STA $1EA4         ; Set the Y offset to 1408 pixels.
03:F650  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F651

Set background offsets for $07 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F651  16   8   LDA #$FE00
03:F654  16   8   STA $1EA2         ; Set the X offset to -512 pixels.
03:F657  16   8   LDA #$0000
03:F65A  16   8   STA $1EA4         ; Set the Y offset to 0 pixels.
03:F65D  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F65E

Set background offsets for $07 forward and $08 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F65E  16   8   LDA #$FF00
03:F661  16   8   STA $1EA2         ; Set the X offset to -256 pixels.
03:F664  16   8   LDA #$FD00
03:F667  16   8   STA $1EA4         ; Set the Y offset to -768 pixels.
03:F66A  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F66B

Set background offsets for $08 forward and $09 forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F66B  16   8   LDA #$FE00
03:F66E  16   8   STA $1EA2         ; Set the X offset to -512 pixels.
03:F671  16   8   LDA #$FE00
03:F674  16   8   STA $1EA4         ; Set the Y offset to -512 pixels.
03:F677  16   8   SEP #$20
03:F679   8   8   LDA #$0E
03:F67B   8   8   STA $1E99         ; Set mode $0E (HalfX) and return with M=8.
03:F67E   8   8   RTS
```

### 03:F67F

Set background offsets for $09 backward and $0A backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F67F  16   8   LDA #$FF80
03:F682  16   8   STA $1EA2         ; Set the X offset to -128 pixels.
03:F685  16   8   LDA #$0180
03:F688  16   8   STA $1EA4         ; Set the Y offset to 384 pixels.
03:F68B  16   8   SEP #$20
03:F68D   8   8   LDA #$02
03:F68F   8   8   STA $1E99         ; Set mode $02 (Half) and return with M=8.
03:F692   8   8   RTS
```

### 03:F693

Set background offsets for $0A forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F693  16   8   LDA #$0080
03:F696  16   8   STA $1EA2         ; Set the X offset to 128 pixels.
03:F699  16   8   LDA #$0180
03:F69C  16   8   STA $1EA4         ; Set the Y offset to 384 pixels.
03:F69F  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F6A0

Set background offsets for $0B backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F6A0  16   8   LDA #$FD80
03:F6A3  16   8   STA $1EA2         ; Set the X offset to -640 pixels.
03:F6A6  16   8   LDA #$0000
03:F6A9  16   8   STA $1EA4         ; Set the Y offset to 0 pixels.
03:F6AC  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F6AD

Set background offsets for $0B forward and $0C backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F6AD  16   8   LDA #$FE00
03:F6B0  16   8   STA $1EA2         ; Set the X offset to -512 pixels.
03:F6B3  16   8   LDA #$FFE0
03:F6B6  16   8   STA $1EA4         ; Set the Y offset to -32 pixels.
03:F6B9  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F6BA

Set background offsets for $0C forward and $0D backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F6BA  16   8   LDA #$F480
03:F6BD  16   8   STA $1EA2         ; Set the X offset to -2944 pixels.
03:F6C0  16   8   LDA #$FE80
03:F6C3  16   8   STA $1EA4         ; Set the Y offset to -384 pixels.
03:F6C6  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F6C7

Set background offsets for $0D forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F6C7  16   8   LDA #$F200
03:F6CA  16   8   STA $1EA2         ; Set the X offset to -3584 pixels.
03:F6CD  16   8   LDA #$FDA0
03:F6D0  16   8   STA $1EA4         ; Set the Y offset to -608 pixels.
03:F6D3  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F6D4

Set background offsets for $0E backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F6D4  16   8   LDA #$0080
03:F6D7  16   8   STA $1EA2         ; Set the X offset to 128 pixels.
03:F6DA  16   8   LDA #$FB80
03:F6DD  16   8   STA $1EA4         ; Set the Y offset to -1152 pixels.
03:F6E0  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F6E1

Set background offsets for $0E forward and $0F backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F6E1  16   8   LDA #$0100
03:F6E4  16   8   STA $1EA2         ; Set the X offset to 256 pixels.
03:F6E7  16   8   LDA #$FB80
03:F6EA  16   8   STA $1EA4         ; Set the Y offset to -1152 pixels.
03:F6ED  16   8   SEP #$20
03:F6EF   8   8   LDA #$02
03:F6F1   8   8   STA $1E99         ; Set mode $02 (Half) and return with M=8.
03:F6F4   8   8   RTS
```

### 03:F6F5

Change mode without touching either offset for $0F forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F6F5  16   8   SEP #$20          ; Select byte-sized A immediately. This path is absent from the 39 source records.
03:F6F7   8   8   LDA #$0C
03:F6F9   8   8   STA $1E99         ; Set mode $0C (Hold) and return with M=8.
03:F6FC   8   8   RTS
```

### 03:F6FD

Set background offsets for $10 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F6FD  16   8   LDA #$FF80
03:F700  16   8   STA $1EA2         ; Set the X offset to -128 pixels.
03:F703  16   8   LDA #$FC00
03:F706  16   8   STA $1EA4         ; Set the Y offset to -1024 pixels.
03:F709  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F70A

Set background offsets for $10 forward and $11 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F70A  16   8   LDA #$0280
03:F70D  16   8   STA $1EA2         ; Set the X offset to 640 pixels.
03:F710  16   8   LDA #$FD00
03:F713  16   8   STA $1EA4         ; Set the Y offset to -768 pixels.
03:F716  16   8   SEP #$20
03:F718   8   8   LDA #$0E
03:F71A   8   8   STA $1E99         ; Set mode $0E (HalfX) and return with M=8.
03:F71D   8   8   RTS
```

### 03:F71E

Set background offsets for $11 forward and $12 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F71E  16   8   LDA #$0480
03:F721  16   8   STA $1EA2         ; Set the X offset to 1152 pixels.
03:F724  16   8   LDA #$0000
03:F727  16   8   STA $1EA4         ; Set the Y offset to 0 pixels.
03:F72A  16   8   SEP #$20
03:F72C   8   8   LDA #$02
03:F72E   8   8   STA $1E99         ; Set mode $02 (Half) and return with M=8.
03:F731   8   8   RTS
```

### 03:F732

Set background offsets for $12 forward and $13 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F732  16   8   LDA #$0680
03:F735  16   8   STA $1EA2         ; Set the X offset to 1664 pixels.
03:F738  16   8   LDA #$F600
03:F73B  16   8   STA $1EA4         ; Set the Y offset to -2560 pixels.
03:F73E  16   8   SEP #$20
03:F740   8   8   LDA #$0E
03:F742   8   8   STA $1E99         ; Set mode $0E (HalfX) and return with M=8.
03:F745   8   8   RTS
```

### 03:F746

Set background offsets for $13 forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F746  16   8   LDA #$0680
03:F749  16   8   STA $1EA2         ; Set the X offset to 1664 pixels.
03:F74C  16   8   LDA #$F900
03:F74F  16   8   STA $1EA4         ; Set the Y offset to -1792 pixels.
03:F752  16   8   SEP #$20
03:F754   8   8   LDA #$0E
03:F756   8   8   STA $1E99         ; Set mode $0E (HalfX) and return with M=8.
03:F759   8   8   RTS
```

### 03:F75A

Set background offsets for $14 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F75A  16   8   LDA #$0080
03:F75D  16   8   STA $1EA2         ; Set the X offset to 128 pixels.
03:F760  16   8   LDA #$0000
03:F763  16   8   STA $1EA4         ; Set the Y offset to 0 pixels.
03:F766  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F767

Set background offsets for $14 forward and $15 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F767  16   8   LDA #$0280
03:F76A  16   8   STA $1EA2         ; Set the X offset to 640 pixels.
03:F76D  16   8   LDA #$FD00
03:F770  16   8   STA $1EA4         ; Set the Y offset to -768 pixels.
03:F773  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F774

Set background offsets for $15 forward and $16 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F774  16   8   LDA #$0080
03:F777  16   8   STA $1EA2         ; Set the X offset to 128 pixels.
03:F77A  16   8   LDA #$0000
03:F77D  16   8   STA $1EA4         ; Set the Y offset to 0 pixels.
03:F780  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F781

Set background offsets for $16 forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F781  16   8   LDA #$F600
03:F784  16   8   STA $1EA2         ; Set the X offset to -2560 pixels.
03:F787  16   8   LDA #$0200
03:F78A  16   8   STA $1EA4         ; Set the Y offset to 512 pixels.
03:F78D  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F78E

Set background offsets for $17 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F78E  16   8   LDA #$0080
03:F791  16   8   STA $1EA2         ; Set the X offset to 128 pixels.
03:F794  16   8   LDA #$0180
03:F797  16   8   STA $1EA4         ; Set the Y offset to 384 pixels.
03:F79A  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F79B

Set background offsets for $17 forward and $18 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F79B  16   8   LDA #$0100
03:F79E  16   8   STA $1EA2         ; Set the X offset to 256 pixels.
03:F7A1  16   8   LDA #$0100
03:F7A4  16   8   STA $1EA4         ; Set the Y offset to 256 pixels.
03:F7A7  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F7A8

Set background offsets for $18 forward and $19 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F7A8  16   8   LDA #$FD00
03:F7AB  16   8   STA $1EA2         ; Set the X offset to -768 pixels.
03:F7AE  16   8   LDA #$0300
03:F7B1  16   8   STA $1EA4         ; Set the Y offset to 768 pixels.
03:F7B4  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F7B5

Set background offsets for $19 forward and $1A backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F7B5  16   8   LDA #$FC80
03:F7B8  16   8   STA $1EA2         ; Set the X offset to -896 pixels.
03:F7BB  16   8   LDA #$0280
03:F7BE  16   8   STA $1EA4         ; Set the Y offset to 640 pixels.
03:F7C1  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F7C2

Set background offsets for $1A forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F7C2  16   8   LDA #$FD80
03:F7C5  16   8   STA $1EA2         ; Set the X offset to -640 pixels.
03:F7C8  16   8   LDA #$FC00
03:F7CB  16   8   STA $1EA4         ; Set the Y offset to -1024 pixels.
03:F7CE  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F7CF

Set background offsets for $1B backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F7CF  16   8   LDA #$0180
03:F7D2  16   8   STA $1EA2         ; Set the X offset to 384 pixels.
03:F7D5  16   8   LDA #$FA00
03:F7D8  16   8   STA $1EA4         ; Set the Y offset to -1536 pixels.
03:F7DB  16   8   SEP #$20
03:F7DD   8   8   LDA #$0E
03:F7DF   8   8   STA $1E99         ; Set mode $0E (HalfX) and return with M=8.
03:F7E2   8   8   RTS
```

### 03:F7E3

Set background offsets for $1B forward and $2A backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F7E3  16   8   LDA #$0280
03:F7E6  16   8   STA $1EA2         ; Set the X offset to 640 pixels.
03:F7E9  16   8   LDA #$FD00
03:F7EC  16   8   STA $1EA4         ; Set the Y offset to -768 pixels.
03:F7EF  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F7F0

Set background offsets for $1C forward and $2A forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F7F0  16   8   LDA #$0080
03:F7F3  16   8   STA $1EA2         ; Set the X offset to 128 pixels.
03:F7F6  16   8   LDA #$FC00
03:F7F9  16   8   STA $1EA4         ; Set the Y offset to -1024 pixels.
03:F7FC  16   8   SEP #$20
03:F7FE   8   8   LDA #$0E
03:F800   8   8   STA $1E99         ; Set mode $0E (HalfX) and return with M=8.
03:F803   8   8   RTS
```

### 03:F804

Set background offsets for $1C backward and $29 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F804  16   8   LDA #$0280
03:F807  16   8   STA $1EA2         ; Set the X offset to 640 pixels.
03:F80A  16   8   LDA #$0000
03:F80D  16   8   STA $1EA4         ; Set the Y offset to 0 pixels.
03:F810  16   8   SEP #$20
03:F812   8   8   LDA #$02
03:F814   8   8   STA $1E99         ; Set mode $02 (Half) and return with M=8.
03:F817   8   8   RTS
```

### 03:F818

Set background offsets for $1D backward and $29 forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F818  16   8   LDA #$FA00
03:F81B  16   8   STA $1EA2         ; Set the X offset to -1536 pixels.
03:F81E  16   8   LDA #$FF80
03:F821  16   8   STA $1EA4         ; Set the Y offset to -128 pixels.
03:F824  16   8   SEP #$20
03:F826   8   8   LDA #$10
03:F828   8   8   STA $1E99         ; Set mode $10 (HalfY) and return with M=8.
03:F82B   8   8   RTS
```

### 03:F82C

Set background offsets for $1D forward and $1E backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F82C  16   8   LDA #$0180
03:F82F  16   8   STA $1EA2         ; Set the X offset to 384 pixels.
03:F832  16   8   LDA #$0000
03:F835  16   8   STA $1EA4         ; Set the Y offset to 0 pixels.
03:F838  16   8   SEP #$20
03:F83A   8   8   LDA #$0E
03:F83C   8   8   STA $1E99         ; Set mode $0E (HalfX) and return with M=8.
03:F83F   8   8   RTS
```

### 03:F840

Set background offsets for $1E forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F840  16   8   LDA #$F300
03:F843  16   8   STA $1EA2         ; Set the X offset to -3328 pixels.
03:F846  16   8   LDA #$0000
03:F849  16   8   STA $1EA4         ; Set the Y offset to 0 pixels.
03:F84C  16   8   SEP #$20
03:F84E   8   8   LDA #$04
03:F850   8   8   STA $1E99         ; Set mode $04 (Full) and return with M=8.
03:F853   8   8   RTS
```

### 03:F854

Set background offsets for $1F backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F854  16   8   LDA #$0080
03:F857  16   8   STA $1EA2         ; Set the X offset to 128 pixels.
03:F85A  16   8   LDA #$0380
03:F85D  16   8   STA $1EA4         ; Set the Y offset to 896 pixels.
03:F860  16   8   SEP #$20
03:F862   8   8   LDA #$02
03:F864   8   8   STA $1E99         ; Set mode $02 (Half) and return with M=8.
03:F867   8   8   RTS
```

### 03:F868

Set background offsets for $1F forward and $20 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F868  16   8   LDA #$FD00
03:F86B  16   8   STA $1EA2         ; Set the X offset to -768 pixels.
03:F86E  16   8   LDA #$0100
03:F871  16   8   STA $1EA4         ; Set the Y offset to 256 pixels.
03:F874  16   8   SEP #$20
03:F876   8   8   LDA #$10
03:F878   8   8   STA $1E99         ; Set mode $10 (HalfY) and return with M=8.
03:F87B   8   8   RTS
```

### 03:F87C

Set background offsets for $20 forward and $21 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F87C  16   8   LDA #$FF80
03:F87F  16   8   STA $1EA2         ; Set the X offset to -128 pixels.
03:F882  16   8   LDA #$0000
03:F885  16   8   STA $1EA4         ; Set the Y offset to 0 pixels.
03:F888  16   8   SEP #$20
03:F88A   8   8   LDA #$02
03:F88C   8   8   STA $1E99         ; Set mode $02 (Half) and return with M=8.
03:F88F   8   8   RTS
```

### 03:F890

Set background offsets for $21 forward and $22 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F890  16   8   LDA #$0100
03:F893  16   8   STA $1EA2         ; Set the X offset to 256 pixels.
03:F896  16   8   LDA #$0000
03:F899  16   8   STA $1EA4         ; Set the Y offset to 0 pixels.
03:F89C  16   8   SEP #$20
03:F89E   8   8   LDA #$02
03:F8A0   8   8   STA $1E99         ; Set mode $02 (Half) and return with M=8.
03:F8A3   8   8   RTS
```

### 03:F8A4

Set background offsets for $22 forward and $28 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F8A4  16   8   LDA #$FD00
03:F8A7  16   8   STA $1EA2         ; Set the X offset to -768 pixels.
03:F8AA  16   8   LDA #$0200
03:F8AD  16   8   STA $1EA4         ; Set the Y offset to 512 pixels.
03:F8B0  16   8   SEP #$20
03:F8B2   8   8   LDA #$10
03:F8B4   8   8   STA $1E99         ; Set mode $10 (HalfY) and return with M=8.
03:F8B7   8   8   RTS
```

### 03:F8B8

Set background offsets for $28 forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F8B8  16   8   LDA #$0480
03:F8BB  16   8   STA $1EA2         ; Set the X offset to 1152 pixels.
03:F8BE  16   8   LDA #$0200
03:F8C1  16   8   STA $1EA4         ; Set the Y offset to 512 pixels.
03:F8C4  16   8   SEP #$20
03:F8C6   8   8   LDA #$02
03:F8C8   8   8   STA $1E99         ; Set mode $02 (Half) and return with M=8.
03:F8CB   8   8   RTS
```

### 03:F8CC

Set background offsets for $23 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F8CC  16   8   LDA #$0080
03:F8CF  16   8   STA $1EA2         ; Set the X offset to 128 pixels.
03:F8D2  16   8   LDA #$0400
03:F8D5  16   8   STA $1EA4         ; Set the Y offset to 1024 pixels.
03:F8D8  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F8D9

Set background offsets for $23 forward and $24 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F8D9  16   8   LDA #$0180
03:F8DC  16   8   STA $1EA2         ; Set the X offset to 384 pixels.
03:F8DF  16   8   LDA #$0300
03:F8E2  16   8   STA $1EA4         ; Set the Y offset to 768 pixels.
03:F8E5  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F8E6

Set background offsets for $24 forward and $25 backward and $26 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F8E6  16   8   LDA #$0180
03:F8E9  16   8   STA $1EA2         ; Set the X offset to 384 pixels.
03:F8EC  16   8   LDA #$0380
03:F8EF  16   8   STA $1EA4         ; Set the Y offset to 896 pixels.
03:F8F2  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F8F3

Set background offsets for $25 forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F8F3  16   8   LDA #$F900
03:F8F6  16   8   STA $1EA2         ; Set the X offset to -1792 pixels.
03:F8F9  16   8   LDA #$0380
03:F8FC  16   8   STA $1EA4         ; Set the Y offset to 896 pixels.
03:F8FF  16   8   SEP #$20
03:F901   8   8   LDA #$10
03:F903   8   8   STA $1E99         ; Set mode $10 (HalfY) and return with M=8.
03:F906   8   8   RTS
```

### 03:F907

Set background offsets for $26 forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F907  16   8   LDA #$F900
03:F90A  16   8   STA $1EA2         ; Set the X offset to -1792 pixels.
03:F90D  16   8   LDA #$0200
03:F910  16   8   STA $1EA4         ; Set the Y offset to 512 pixels.
03:F913  16   8   SEP #$20
03:F915   8   8   LDA #$10
03:F917   8   8   STA $1E99         ; Set mode $10 (HalfY) and return with M=8.
03:F91A   8   8   RTS
```

### 03:F91B

Set background offsets for $27 backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F91B  16   8   LDA #$0080
03:F91E  16   8   STA $1EA2         ; Set the X offset to 128 pixels.
03:F921  16   8   LDA #$FF00
03:F924  16   8   STA $1EA4         ; Set the Y offset to -256 pixels.
03:F927  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F928

Set background offsets for $27 forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F928  16   8   LDA #$0180
03:F92B  16   8   STA $1EA2         ; Set the X offset to 384 pixels.
03:F92E  16   8   LDA #$FF80
03:F931  16   8   STA $1EA4         ; Set the Y offset to -128 pixels.
03:F934  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F935

Set background offsets for $2B backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F935  16   8   LDA #$0180
03:F938  16   8   STA $1EA2         ; Set the X offset to 384 pixels.
03:F93B  16   8   LDA #$FF00
03:F93E  16   8   STA $1EA4         ; Set the Y offset to -256 pixels.
03:F941  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F942

Set background offsets for $2B forward and $2C backward.

```asm
; Source    M   X   Instruction       Interpretation
03:F942  16   8   LDA #$0180
03:F945  16   8   STA $1EA2         ; Set the X offset to 384 pixels.
03:F948  16   8   LDA #$0000
03:F94B  16   8   STA $1EA4         ; Set the Y offset to 0 pixels.
03:F94E  16   8   RTS               ; Keep the previous mode and return with M=16.
```

### 03:F94F

Set background offsets for $2C forward.

```asm
; Source    M   X   Instruction       Interpretation
03:F94F  16   8   LDA #$0080
03:F952  16   8   STA $1EA2         ; Set the X offset to 128 pixels.
03:F955  16   8   LDA #$0000
03:F958  16   8   STA $1EA4         ; Set the Y offset to 0 pixels.
03:F95B  16   8   RTS               ; Keep the previous mode and return with M=16.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/Triggers/PlayerCrossingTrigger.cs`
- `XSharp/Engine/Entities/Triggers/SplitterTrigger.cs`
- `XSharp/Engine/Entities/Triggers/BackgroundScrollTrigger.cs`
- `docs/parity/native-code/x3/x3-proximity.md`

## Open questions

- Static CPU analysis and raw placement comparison only. Live slot contention, repeated column admission, camera timing, other background writers and the first visible change were not measured.
- The ordinary axis lookup assumes DB=$06, consistent with the exporter's $86 mirror. The indexed program calls use bank $03 regardless of DB. Neither table index has a local range check.
- The initialization path stores side 2 only for a negative comparison. A nonnegative first sample relies on an existing zero side byte. Normal retirement clears that byte, but an independently prefilled slot could behave differently. No such anomalous spawn was established.
- The 45 rows include seven selectors without source placements, $03, $0F, $12, $13, $19, $1A and $1E. The forward action for $0F writes only mode $0C. ReadBackgroundCrossing requires a pair of offset stores and would reject that form. This is not an observed defect for any placed row.
- XSharp uses a tracked side per activator, strict less-than on the floored point, and updates matching BackgroundFollow entities. The ROM uses the N flag after a 16-bit subtraction and writes shared RAM. No discrepancy on the reviewed levels is inferred from these implementation differences.
