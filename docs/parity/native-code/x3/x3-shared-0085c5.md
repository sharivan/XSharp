# X3 — Transition display reset, caller ordering and buffered register updates

Static X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. All seven assigned sites and five additional decoded bank-zero JSRs use $00:85C5 for its side effects. The short call stays in PBR $00. With D=0, DB=$06 and byte registers, the routine widens A only for six scroll words. It returns M8 with A=$0A, N and Z clear, carry and overflow preserved, and indexes untouched. Eleven calls next clear $09D8-$1F75 through $8841. The first game-over call at $A18D skips that clear and goes directly to $8824. The later call at $A1AE performs both clears. The saved-player route stages six bytes before $9F6B. These differences separate the display reset from checkpoint and player initialization. The immediate $2105 and $2106 writes leave their software shadows $CF and $1FAD untouched. A later admitted NMI can replace either value. Ordinary NMI still applies $C1 and $C2 when its transfer gate suppresses scroll and color updates. XSharp and HunterBaseStudio can distinguish immediate writes, buffered writes and independent clears when comparing transitions.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM, D=$0000 | +$B5 | 2 | BG1 horizontal scroll. Cleared as a word. The NMI writes low then high to the same port $210D. | `00:85CF`, `08:80BE`, `08:80C0`, `08:80C3`, `08:80C5` |
| Low WRAM, D=$0000 | +$B7 | 2 | BG1 vertical scroll. Cleared as a word. The NMI writes low then high to the same port $210E. | `00:85D1`, `08:80C8`, `08:80CA`, `08:80CD`, `08:80CF` |
| Low WRAM, D=$0000 | +$B9 | 2 | BG2 horizontal scroll. Cleared as a word. The NMI writes low then high to the same port $210F. | `00:85D3`, `08:80D2`, `08:80D4`, `08:80D7`, `08:80D9` |
| Low WRAM, D=$0000 | +$BB | 2 | BG2 vertical scroll. Cleared as a word. The NMI writes low then high to the same port $2110. | `00:85D5`, `08:80DC`, `08:80DE`, `08:80E1`, `08:80E3` |
| Low WRAM, D=$0000 | +$BD | 2 | BG3 horizontal scroll. Cleared as a word. The NMI writes low then high to the same port $2111. | `00:85D7`, `08:80E6`, `08:80E8`, `08:80EB`, `08:80ED` |
| Low WRAM, D=$0000 | +$BF | 2 | BG3 vertical scroll. Cleared as a word. The NMI writes low then high to the same port $2112. | `00:85D9`, `08:80F0`, `08:80F2`, `08:80F5`, `08:80F7` |
| Low WRAM, D=$0000 | +$C1 | 1 | Main screen mask. The reset writes $17 both here and at $212C. The ordinary NMI applies this shadow even when the transfer gate fails. | `00:860D`, `00:8610`, `00:A18A`, `08:8334`, `08:8336` |
| Low WRAM, D=$0000 | +$C2 | 1 | Sub screen mask. Direct-page and absolute byte clears coincide under D=0. Ordinary NMI writes the result to $212D. | `00:85E9`, `00:8613`, `00:8616`, `08:8339`, `08:833B` |
| Low WRAM, D=$0000 | +$C4 | 1 | HDMA enable shadow. Script setup clears this independently. The ordinary transfer path can republish it to $420C. | `00:88F4`, `00:88F6`, `08:8314`, `08:8316` |
| Low WRAM, D=$0000 | +$C5 | 1 | BG1/BG2 window selector mirrored at $2123. | `00:85DD`, `00:85E0`, `08:8109`, `08:810B` |
| Low WRAM, D=$0000 | +$C6 | 1 | BG3/BG4 window selector mirrored at $2124. | `00:85E3`, `00:85E6`, `08:810E`, `08:8110` |
| Low WRAM, D=$0000 | +$C7 | 1 | $210C shadow seeded by the companion at $8590. Untouched in $85C5. | `00:85C1`, `08:8132`, `08:8134` |
| Low WRAM, D=$0000 | +$C8 | 1 | Independent $2125 shadow. Remains outside the BG window selector reset. | `08:8113`, `08:8115` |
| Low WRAM, D=$0000 | +$C9 | 1 | Buffered $2130 control. Cleared here, committed later on an admitted path. | `00:85F7`, `08:80FF`, `08:8101` |
| Low WRAM, D=$0000 | +$CA | 1 | Buffered $2131 control. Cleared here, committed later on an admitted path. | `00:85FA`, `08:8104`, `08:8106` |
| Low WRAM, D=$0000 | +$CB | 3 | Fixed color values. Initialized to $E0 in each byte and subsequently ORed with $20, $40, $80 before three writes to $2132. | `00:85FF`, `00:8602`, `00:8605`, `00:8608`, `08:8118`, `08:811F`, `08:8126` |
| Low WRAM, D=$0000 | +$CE | 1 | BG3 map control shadow. $85C5 stores $0A to RAM. $8590 also writes $2109 directly. | `00:861B`, `00:85B1`, `00:85B4`, `08:812D`, `08:812F` |
| Low WRAM, D=$0000 | +$CF | 1 | Display mode shadow for $2105. $8590 and $9A85 explicitly set it. The immediate $85C5 hardware write leaves this RAM byte alone. | `00:85A2`, `00:9A87`, `00:85C7`, `08:80FA`, `08:80FC` |
| Low WRAM, D=$0000 | +$1FA9 | 2 | Main and sub screen window masks in separate bytes, each cleared with its hardware counterpart at $212E or $212F. | `00:85EB`, `00:85EE`, `00:85F1`, `00:85F4` |
| Low WRAM, D=$0000 | +$1FAD | 1 | Mosaic shadow used by the display transfer. Neither $85C5 nor the following $8841 loop clears this byte. | `00:85CA`, `08:8137`, `08:813A` |
| Low WRAM, D=$0000 | +$09CE | 1 | Ordinary display transfer gate. Nonzero skips the common commit. | `08:8303`, `08:8309` |
| Low WRAM, D=$0000 | +$09D0 | 1 | Additional ordinary transfer inhibit ORed with $09CE. | `08:8306`, `08:8309` |
| Low WRAM, D=$0000 | +$09D1 | 1 | NMI dispatch displacement unless $09D5 overrides it. Several callers separately choose zero. | `00:88F1`, `00:8E32`, `00:A17F`, `08:82EC`, `08:82EF` |
| Low WRAM, D=$0000 | +$09D5 | 1 | Nonzero selects the alternate path, displacement 04, regardless of $09D1. | `08:82E0`, `08:82E2`, `08:82E5` |
| Low WRAM, D=$0000 | +$08D1 | 1 | First of seven single-byte transfer controls with stride seven. $8824 clears only these seven offsets and $420C. | `00:8824`, `00:8827`, `00:882A`, `00:882D`, `00:8830`, `00:8833`, `00:8836` |
| Low WRAM, D=$0000 | +$09D8 | 5534 | $8841 bulk-clear region ending at $1F75 inclusive. The game-over caller delays this clear until the second display reset. | `00:884B`, `00:884E`, `00:8851`, `00:A18D`, `00:A1B1` |
| Low WRAM, D=$0000 | +$A3 | 1 | Transfer request flags. The shared $86F5 tail sets mask $07 before saving the task. | `00:86FA` |
| Low WRAM, D=$0000 | +$D0 | 1 | Main route displacement. Zero initializes, 02 dispatches by $D1. | `00:9987`, `00:9989`, `00:99DD` |
| Low WRAM, D=$0000 | +$D1 | 1 | Program-bank table displacement for stage setup, lifecycle and game over. Separate from the NMI selector at $09D1. | `00:99F9`, `00:99FB`, `00:9A29`, `00:9ACF`, `00:9D58`, `00:A1C2` |
| Low WRAM, D=$0000 | +$D2 | 1 | Context-dependent substate. The $9A0A entry tests it for zero. Later dispatches use even offsets. | `00:9A0A`, `00:9A0E`, `00:9A40`, `00:9AD6`, `00:9D16` |
| Low WRAM, D=$0000 | +$D3 | 1 | Nested route offset for the saved-player path. Set to two before the first yield. | `00:9F1B`, `00:9F1D`, `00:9F28` |
| Low WRAM, D=$0000 | +$1FB4 | 1 | Reserve lives. Checked before decrement on the retry branch. Game over refills two after its second setup sequence. | `00:9D1C`, `00:9D21`, `00:A1BF` |
| Low WRAM, D=$0000 | +$1FB5 | 1 | Checkpoint selector. Stage $0C normal retry maps a nonzero selector to 01 before the display reset. | `00:9D36`, `00:9D3D`, `00:8BFE`, `00:A172` |
| WRAM bank $7F | +$BE00 | 6 | Snapshot of $09FF, $0A0B, $0A66, $0A67, $0A8F and $0A96. The last byte gates partial restoration when the second byte is $12. | `00:9F44`, `00:9F4B`, `00:9F52`, `00:9F59`, `00:9F60`, `00:9F67`, `00:9FA9`, `00:9FAF`, `00:9FC8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:886E` | `BB 88` | `00` | `00:88BB` | `00:8866` | Displacement $00. First script family. |
| `00:8870` | `14 8E` | `00` | `00:8E14` | `00:8866` | Displacement $02. Second script family. |
| `00:8872` | `74 88` | `00` | `00:8874` | `00:8866` | Displacement $04. Third branch. |
| `00:88E1` | `E9 88` | `00` | `00:88E9` | `00:88BD` | Displacement $00. Initial reset. |
| `00:88E3` | `0E 89` | `00` | `00:890E` | `00:88BD` | Displacement $02. Next phase. |
| `00:88E5` | `13 89` | `00` | `00:8913` | `00:88BD` | Displacement $04. Follow-up dispatch. |
| `00:88E7` | `E1 8B` | `00` | `00:8BE1` | `00:88BD` | Displacement $06. Restore saved checkpoint on first entry. |
| `00:8E19` | `1F 8E` | `00` | `00:8E1F` | `00:8E16` | Displacement $00. Setup including both display helpers. |
| `00:8E1B` | `36 8F` | `00` | `00:8F36` | `00:8E16` | Displacement $02. Middle phase. |
| `00:8E1D` | `A4 8F` | `00` | `00:8FA4` | `00:8E16` | Displacement $04. Later phase. |
| `00:8FEC` | `F2 8F` | `00` | `00:8FF2` | `00:8FE9` | Displacement $00. Initial main transition. |
| `00:8FEE` | `FE 8F` | `00` | `00:8FFE` | `00:8FE9` | Displacement $02. Reset then check $7F:CFE0. |
| `00:8FF0` | `31 90` | `00` | `00:9031` | `00:8FE9` | Displacement $04. Third route. |
| `00:9991` | `95 99` | `00` | `00:9995` | `00:9989` | Displacement $00. Initialize progression. |
| `00:9993` | `F9 99` | `00` | `00:99F9` | `00:9989` | Displacement $02. Route by $D1. |
| `00:99FE` | `0A 9A` | `00` | `00:9A0A` | `00:99FB` | Displacement $00. One-time entry gate. |
| `00:9A00` | `40 9A` | `00` | `00:9A40` | `00:99FB` | Displacement $02. Choose the stage initialization path. |
| `00:9A02` | `D6 9A` | `00` | `00:9AD6` | `00:99FB` | Displacement $04. Dispatch stage lifecycle. |
| `00:9A04` | `78 A1` | `00` | `00:A178` | `00:99FB` | Displacement $06. Alternate jump. |
| `00:9A06` | `7B A1` | `00` | `00:A17B` | `00:99FB` | Displacement $08. Immediate return. |
| `00:9A08` | `7C A1` | `00` | `00:A17C` | `00:99FB` | Displacement $0A. Two-part game-over reset. |
| `00:9A45` | `4B 9A` | `00` | `00:9A4B` | `00:9A42` | Displacement $00. Choose a path. |
| `00:9A47` | `72 9A` | `00` | `00:9A72` | `00:9A42` | Displacement $02. Transfer. |
| `00:9A49` | `75 9A` | `00` | `00:9A75` | `00:9A42` | Displacement $04. Prepare the checkpoint and mode. |
| `00:9ADB` | `ED 9A` | `00` | `00:9AED` | `00:9AD8` | Displacement $00. Initial stage preparation. |
| `00:9ADD` | `A1 9B` | `00` | `00:9BA1` | `00:9AD8` | Displacement $02. Second handler. |
| `00:9ADF` | `28 9C` | `00` | `00:9C28` | `00:9AD8` | Displacement $04. Third handler. |
| `00:9AE1` | `DE 9C` | `00` | `00:9CDE` | `00:9AD8` | Displacement $06. Retry or game-over decision. |
| `00:9AE3` | `5F 9D` | `00` | `00:9D5F` | `00:9AD8` | Displacement $08. Fifth handler. |
| `00:9AE5` | `79 9D` | `00` | `00:9D79` | `00:9AD8` | Displacement $0A. Sixth handler. |
| `00:9AE7` | `7B A1` | `00` | `00:A17B` | `00:9AD8` | Displacement $0C. Immediate return. |
| `00:9AE9` | `1B 9F` | `00` | `00:9F1B` | `00:9AD8` | Displacement $0E. Dispatch the saved-player route. |
| `00:9AEB` | `A5 A0` | `00` | `00:A0A5` | `00:9AD8` | Displacement $10. Final handler. |
| `00:9F20` | `26 9F` | `00` | `00:9F26` | `00:9F1D` | Displacement $00. Save the player subset and reset. |
| `00:9F22` | `13 A0` | `00` | `00:A013` | `00:9F1D` | Displacement $02. Second phase. |
| `00:9F24` | `7E A0` | `00` | `00:A07E` | `00:9F1D` | Displacement $04. Third phase. |
| `00:803F` | `75 80` | `06` | `06:8075` | `00:803E` | Source of the three interrupt stubs. |
| `06:8076` | `00 20 7E` | encoded | `7E:2000` | `06:8075` | Three-byte destination following the JML opcode copied to $1FF3. Native NMI vector points there. |
| `08:82F2` | `F8 22` | `7E` | `7E:22F8` | `08:82EF` | Ordinary path with IRQ setup. |
| `08:82F4` | `32 23` | `7E` | `7E:2332` | `08:82EF` | Join the ordinary transfer gate. |
| `08:82F6` | `3F 23` | `7E` | `7E:233F` | `08:82EF` | Alternate path skips the gate. |
| `08:8025` | `E0 22` | `7E` | `7E:22E0` | `08:8024` | Short call in the WRAM copy. Original target bytes at $08:82E0. |
| `08:830C` | `43 20` | `7E` | `7E:2043` | `08:830B` | Short call in the WRAM copy. Original target bytes at $08:8043. |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Short call in the WRAM copy. Original target bytes at $08:819D. |
| `08:8312` | `88 23` | `7E` | `7E:2388` | `08:8311` | Short call in the WRAM copy. Original target bytes at $08:8388. |
| `08:8340` | `43 20` | `7E` | `7E:2043` | `08:833F` | Short call in the WRAM copy. Original target bytes at $08:8043. |
| `08:8343` | `9D 21` | `7E` | `7E:219D` | `08:8342` | Short call in the WRAM copy. Original target bytes at $08:819D. |
| `00:86F6` | `03 87` | `00` | `00:8703` | `00:86F5` | Program-bank call. |
| `00:86FD` | `62 81` | `00` | `00:8162` | `00:86FC` | Save context and yield the current task. |
| `00:88FB` | `D7 87` | `00` | `00:87D7` | `00:88FA` | Run the indexed preparation pass. |
| `00:8900` | `D7 87` | `00` | `00:87D7` | `00:88FF` | Run the indexed preparation pass. |
| `00:8903` | `C5 85` | `00` | `00:85C5` | `00:8902` | Reset hardware and shadows. The separate word clear follows. |
| `00:8906` | `41 88` | `00` | `00:8841` | `00:8905` | Clear $09D8-$1F75. |
| `00:8909` | `24 88` | `00` | `00:8824` | `00:8908` | Clear transfer controls. |
| `00:890C` | `F5 86` | `00` | `00:86F5` | `00:890B` | Stage the reset and suspend. |
| `00:8C04` | `D7 87` | `00` | `00:87D7` | `00:8C03` | Run the indexed preparation pass. |
| `00:8C09` | `D7 87` | `00` | `00:87D7` | `00:8C08` | Run the indexed preparation pass. |
| `00:8C0C` | `90 85` | `00` | `00:8590` | `00:8C0B` | Set additional shadows before the display reset. |
| `00:8C0F` | `C5 85` | `00` | `00:85C5` | `00:8C0E` | Reset hardware and shadows. The separate word clear follows. |
| `00:8C12` | `41 88` | `00` | `00:8841` | `00:8C11` | Clear $09D8-$1F75. |
| `00:8C15` | `24 88` | `00` | `00:8824` | `00:8C14` | Clear transfer controls. |
| `00:8C18` | `F5 86` | `00` | `00:86F5` | `00:8C17` | Stage the reset and suspend. |
| `00:8E28` | `C0 81` | `00` | `00:81C0` | `00:8E27` | Program-bank call. |
| `00:8E2B` | `41 86` | `00` | `00:8641` | `00:8E2A` | Fade out before setup. |
| `00:8E30` | `61 85` | `00` | `00:8561` | `00:8E2F` | Program-bank call. |
| `00:8E38` | `D7 87` | `00` | `00:87D7` | `00:8E37` | Run the indexed preparation pass. |
| `00:8E3D` | `D7 87` | `00` | `00:87D7` | `00:8E3C` | Run the indexed preparation pass. |
| `00:8E40` | `90 85` | `00` | `00:8590` | `00:8E3F` | Set additional shadows before the display reset. |
| `00:8E43` | `C5 85` | `00` | `00:85C5` | `00:8E42` | Reset hardware and shadows. The separate word clear follows. |
| `00:8E46` | `41 88` | `00` | `00:8841` | `00:8E45` | Clear $09D8-$1F75. |
| `00:8E49` | `24 88` | `00` | `00:8824` | `00:8E48` | Clear transfer controls. |
| `00:8E4C` | `F5 86` | `00` | `00:86F5` | `00:8E4B` | Stage the reset and suspend. |
| `00:9001` | `D7 87` | `00` | `00:87D7` | `00:9000` | Run the indexed preparation pass. |
| `00:9006` | `D7 87` | `00` | `00:87D7` | `00:9005` | Run the indexed preparation pass. |
| `00:9009` | `C5 85` | `00` | `00:85C5` | `00:9008` | Reset hardware and shadows. The separate word clear follows. |
| `00:900C` | `41 88` | `00` | `00:8841` | `00:900B` | Clear $09D8-$1F75. |
| `00:900F` | `24 88` | `00` | `00:8824` | `00:900E` | Clear transfer controls. |
| `00:9012` | `F5 86` | `00` | `00:86F5` | `00:9011` | Stage the reset and suspend. |
| `00:9015` | `42 ED` | `00` | `00:ED42` | `00:9014` | Program-bank call. |
| `00:9026` | `87 99` | `00` | `00:9987` | `00:9025` | Program-bank tail transfer. |
| `00:99D4` | `AE A3` | `00` | `00:A3AE` | `00:99D3` | Program-bank call. |
| `00:99E6` | `D7 87` | `00` | `00:87D7` | `00:99E5` | Run the indexed preparation pass. |
| `00:99EB` | `D7 87` | `00` | `00:87D7` | `00:99EA` | Run the indexed preparation pass. |
| `00:99EE` | `C5 85` | `00` | `00:85C5` | `00:99ED` | Reset hardware and shadows. The separate word clear follows. |
| `00:99F1` | `41 88` | `00` | `00:8841` | `00:99F0` | Clear $09D8-$1F75. |
| `00:99F4` | `24 88` | `00` | `00:8824` | `00:99F3` | Clear transfer controls. |
| `00:99F7` | `F5 86` | `00` | `00:86F5` | `00:99F6` | Stage the reset and suspend. |
| `00:9A11` | `C5 85` | `00` | `00:85C5` | `00:9A10` | Reset hardware and shadows. The separate word clear follows. |
| `00:9A14` | `41 88` | `00` | `00:8841` | `00:9A13` | Clear $09D8-$1F75. |
| `00:9A17` | `24 88` | `00` | `00:8824` | `00:9A16` | Clear transfer controls. |
| `00:9A1A` | `F5 86` | `00` | `00:86F5` | `00:9A19` | Stage the reset and suspend. |
| `00:9A3E` | `03 C2` | `00` | `00:C203` | `00:9A3D` | Program-bank tail transfer. |
| `00:9A83` | `BC A3` | `00` | `00:A3BC` | `00:9A82` | Program-bank call. |
| `00:9A93` | `D7 87` | `00` | `00:87D7` | `00:9A92` | Run the indexed preparation pass. |
| `00:9A98` | `D7 87` | `00` | `00:87D7` | `00:9A97` | Run the indexed preparation pass. |
| `00:9A9B` | `C5 85` | `00` | `00:85C5` | `00:9A9A` | Reset hardware and shadows. The separate word clear follows. |
| `00:9A9E` | `41 88` | `00` | `00:8841` | `00:9A9D` | Clear $09D8-$1F75. |
| `00:9AA1` | `24 88` | `00` | `00:8824` | `00:9AA0` | Clear transfer controls. |
| `00:9AA4` | `F5 86` | `00` | `00:86F5` | `00:9AA3` | Stage the reset and suspend. |
| `00:9AAD` | `62 81` | `00` | `00:8162` | `00:9AAC` | Save context and yield the current task. |
| `00:9AB2` | `D7 87` | `00` | `00:87D7` | `00:9AB1` | Run the indexed preparation pass. |
| `00:9AB7` | `7A B4` | `00` | `00:B47A` | `00:9AB6` | Program-bank call. |
| `00:9ABA` | `62 81` | `00` | `00:8162` | `00:9AB9` | Save context and yield the current task. |
| `00:9ACB` | `7A B4` | `00` | `00:B47A` | `00:9ACA` | Program-bank call. |
| `00:9CE6` | `57 D9` | `00` | `00:D957` | `00:9CE5` | Program-bank call. |
| `00:9CE9` | `3A DE` | `00` | `00:DE3A` | `00:9CE8` | Program-bank call. |
| `00:9CEC` | `59 DD` | `00` | `00:DD59` | `00:9CEB` | Program-bank call. |
| `00:9CF6` | `61 85` | `00` | `00:8561` | `00:9CF5` | Program-bank call. |
| `00:9CFB` | `79 85` | `00` | `00:8579` | `00:9CFA` | Program-bank call. |
| `00:9D00` | `C0 81` | `00` | `00:81C0` | `00:9CFF` | Program-bank call. |
| `00:9D08` | `41 86` | `00` | `00:8641` | `00:9D07` | Fade out before setup. |
| `00:9D2D` | `41 86` | `00` | `00:8641` | `00:9D2C` | Fade out before setup. |
| `00:9D43` | `D7 87` | `00` | `00:87D7` | `00:9D42` | Run the indexed preparation pass. |
| `00:9D48` | `D7 87` | `00` | `00:87D7` | `00:9D47` | Run the indexed preparation pass. |
| `00:9D4B` | `C5 85` | `00` | `00:85C5` | `00:9D4A` | Reset hardware and shadows. The separate word clear follows. |
| `00:9D4E` | `41 88` | `00` | `00:8841` | `00:9D4D` | Clear $09D8-$1F75. |
| `00:9D51` | `24 88` | `00` | `00:8824` | `00:9D50` | Clear transfer controls. |
| `00:9D54` | `F5 86` | `00` | `00:86F5` | `00:9D53` | Stage the reset and suspend. |
| `00:9F2B` | `41 86` | `00` | `00:8641` | `00:9F2A` | Fade out before setup. |
| `00:9F30` | `79 85` | `00` | `00:8579` | `00:9F2F` | Program-bank call. |
| `00:9F35` | `C0 81` | `00` | `00:81C0` | `00:9F34` | Program-bank call. |
| `00:9F3A` | `D7 87` | `00` | `00:87D7` | `00:9F39` | Run the indexed preparation pass. |
| `00:9F3F` | `D7 87` | `00` | `00:87D7` | `00:9F3E` | Run the indexed preparation pass. |
| `00:9F6C` | `C5 85` | `00` | `00:85C5` | `00:9F6B` | Reset hardware and shadows. The separate word clear follows. |
| `00:9F6F` | `41 88` | `00` | `00:8841` | `00:9F6E` | Clear $09D8-$1F75. |
| `00:9F72` | `24 88` | `00` | `00:8824` | `00:9F71` | Clear transfer controls. |
| `00:9F77` | `7A B4` | `00` | `00:B47A` | `00:9F76` | Program-bank call. |
| `00:9F7A` | `F5 86` | `00` | `00:86F5` | `00:9F79` | Stage the reset and suspend. |
| `00:9F7D` | `62 81` | `00` | `00:8162` | `00:9F7C` | Save context and yield the current task. |
| `00:9F91` | `5E DD` | `00` | `00:DD5E` | `00:9F90` | Program-bank call. |
| `00:9F94` | `D0 A1` | `00` | `00:A1D0` | `00:9F93` | Program-bank call. |
| `00:A164` | `41 86` | `00` | `00:8641` | `00:A163` | Fade out before setup. |
| `00:A176` | `85 9A` | `00` | `00:9A85` | `00:A175` | Program-bank tail transfer. |
| `00:A17D` | `41 86` | `00` | `00:8641` | `00:A17C` | Fade out before setup. |
| `00:A18E` | `C5 85` | `00` | `00:85C5` | `00:A18D` | Reset hardware and shadows. Directly clear transfer controls next. |
| `00:A191` | `24 88` | `00` | `00:8824` | `00:A190` | Clear transfer controls. |
| `00:A1A2` | `62 81` | `00` | `00:8162` | `00:A1A1` | Save context and yield the current task. |
| `00:A1A7` | `D7 87` | `00` | `00:87D7` | `00:A1A6` | Run the indexed preparation pass. |
| `00:A1AC` | `D7 87` | `00` | `00:87D7` | `00:A1AB` | Run the indexed preparation pass. |
| `00:A1AF` | `C5 85` | `00` | `00:85C5` | `00:A1AE` | Reset hardware and shadows. The separate word clear follows. |
| `00:A1B2` | `41 88` | `00` | `00:8841` | `00:A1B1` | Clear $09D8-$1F75. |
| `00:A1B5` | `24 88` | `00` | `00:8824` | `00:A1B4` | Clear transfer controls. |
| `00:A1B8` | `F5 86` | `00` | `00:86F5` | `00:A1B7` | Stage the reset and suspend. |
| `00:A1BB` | `EE EE` | `00` | `00:EEEE` | `00:A1BA` | Program-bank call. |
| `00:A52E` | `D7 87` | `00` | `00:87D7` | `00:A52D` | Run the indexed preparation pass. |
| `00:A533` | `D7 87` | `00` | `00:87D7` | `00:A532` | Run the indexed preparation pass. |
| `00:A536` | `C5 85` | `00` | `00:85C5` | `00:A535` | Reset hardware and shadows. The separate word clear follows. |
| `00:A539` | `41 88` | `00` | `00:8841` | `00:A538` | Clear $09D8-$1F75. |
| `00:A53C` | `24 88` | `00` | `00:8824` | `00:A53B` | Clear transfer controls. |
| `00:A53F` | `F5 86` | `00` | `00:86F5` | `00:A53E` | Stage the reset and suspend. |
| `00:A54A` | `7A B4` | `00` | `00:B47A` | `00:A549` | Program-bank call. |
| `00:A54D` | `62 81` | `00` | `00:8162` | `00:A54C` | Save context and yield the current task. |
| `00:9AA9` | `5B 80 01` | encoded | `01:805B` | `00:9AA8` | Long call using the bank encoded in the instruction. |
| `00:A198` | `4A 80 01` | encoded | `01:804A` | `00:A197` | Long call using the bank encoded in the instruction. |
| `00:A19E` | `5B 80 01` | encoded | `01:805B` | `00:A19D` | Long call using the bank encoded in the instruction. |
| `00:A544` | `5B 80 01` | encoded | `01:805B` | `00:A543` | Long call using the bank encoded in the instruction. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:85C5

Set the display mode and disable mosaic.

```asm
; Source    M   X   Instruction       Interpretation
00:85C5   8   8   LDA #$09          ; All reviewed calls arrive with M8. X and Y are unused.
00:85C7   8   8   STA $2105         ; $09 selects mode 1 with the BG3 priority bit set.
00:85CA   8   8   STZ $2106         ; Clear mosaic immediately.
00:85CD   8   8   REP #$20          ; Widen only A for the contiguous software reset.
```

### 00:85CF

Clear six consecutive scroll words in direct-page memory.

```asm
; Source    M   X   Instruction       Interpretation
00:85CF  16   8   STZ $B5           ; D=$0000 on the reviewed control paths. Each STZ spans two bytes.
00:85D1  16   8   STZ $B7
00:85D3  16   8   STZ $B9           ; Second pair begins at $B9.
00:85D5  16   8   STZ $BB
00:85D7  16   8   STZ $BD           ; Third pair begins at $BD.
00:85D9  16   8   STZ $BF           ; Last word ends at $C0, preserving the following screen mask.
00:85DB  16   8   SEP #$20          ; Restore byte stores before accessing individual registers.
```

### 00:85DD

Reset window selection, mask and color state. Publish main and sub screen defaults.

```asm
; Source    M   X   Instruction       Interpretation
00:85DD   8   8   STZ $2123         ; Clear BG1/BG2 window selection and its shadow at $00C5.
00:85E0   8   8   STZ $00C5
00:85E3   8   8   STZ $2124         ; Clear BG3/BG4 window selection and its shadow at $00C6.
00:85E6   8   8   STZ $00C6
00:85E9   8   8   STZ $C2           ; Clear direct-page $C2 now. The later absolute store aliases it for D=0.
00:85EB   8   8   STZ $212E         ; Clear the main screen window mask.
00:85EE   8   8   STZ $1FA9         ; Keep the corresponding $1FA9 byte zero.
00:85F1   8   8   STZ $212F         ; Clear the sub screen window mask.
00:85F4   8   8   STZ $1FAA         ; Keep the corresponding $1FAA byte zero.
00:85F7   8   8   STZ $00C9         ; Clear the software control bytes. This routine does not directly write $2130 or $2131.
00:85FA   8   8   STZ $00CA
00:85FD   8   8   LDA #$E0          ; $E0 selects all three fixed color components with value zero.
00:85FF   8   8   STA $2132         ; Update the hardware fixed color register once.
00:8602   8   8   STA $00CB         ; Initialize all three buffered component writes to $E0.
00:8605   8   8   STA $00CC
00:8608   8   8   STA $00CD
00:860B   8   8   LDA #$17
00:860D   8   8   STA $212C         ; Main screen $17 enables BG1, BG2, BG3 and OBJ.
00:8610   8   8   STA $00C1         ; Mirror the main screen byte.
00:8613   8   8   STZ $212D         ; Disable all sub screen layers.
00:8616   8   8   STZ $00C2         ; Clear the same software byte again by absolute address.
00:8619   8   8   LDA #$0A          ; Final A=$0A leaves N=Z=0. Carry, overflow and index width are unchanged.
00:861B   8   8   STA $00CE         ; Store the BG3 map control shadow only.
00:861E   8   8   RTS               ; Short return. No caller branches on the returned flags or consumes A as a result.
```

### 00:8590

Distinct companion that seeds additional shadows before two calls to $85C5.

```asm
; Source    M   X   Instruction       Interpretation
00:8590   8   8   REP #$20
00:8592  16   8   STZ $B5           ; Zero the same six words.
00:8594  16   8   STZ $B7
00:8596  16   8   STZ $B9
00:8598  16   8   STZ $BB
00:859A  16   8   STZ $BD
00:859C  16   8   STZ $BF
00:859E  16   8   SEP #$30          ; Set M8 and X8.
00:85A0   8   8   LDA #$09
00:85A2   8   8   STA $00CF         ; Seed $CF with $09. The reviewed $85C5 itself never writes this byte.
00:85A5   8   8   LDA #$51
00:85A7   8   8   STA $2107
00:85AA   8   8   LDA #$59
00:85AC   8   8   STA $2108
00:85AF   8   8   LDA #$0A
00:85B1   8   8   STA $2109         ; Write $2109 immediately in this companion.
00:85B4   8   8   STA $00CE         ; Keep the $CE mirror in agreement.
00:85B7   8   8   LDA #$11
00:85B9   8   8   STA $210B
00:85BC   8   8   LDA #$00
00:85BE   8   8   STA $210C
00:85C1   8   8   STA $00C7         ; The companion also initializes $C7.
00:85C4   8   8   RTS
```

### 00:8841

Separate bulk clear used after eleven of the twelve reviewed calls.

```asm
; Source    M   X   Instruction       Interpretation
00:8841   8   8   PHB               ; Save the prior bank.
00:8842   8   8   PHP
00:8843   8   8   SEP #$30
00:8845   8   8   LDA #$00
00:8847   8   8   PHA
00:8848   8   8   PLB               ; Use bank zero for this clear.
00:8849   8   8   REP #$30
00:884B  16  16   LDX #$09D8        ; Start at $09D8.
00:884E  16  16   LDY #$0ACF        ; Clear $0ACF words.
00:8851  16  16   STZ $0000,X       ; The last store spans $1F74-$1F75. The low shadows and $1FA9-$1FAA lie outside.
00:8854  16  16   INX
00:8855  16  16   INX
00:8856  16  16   DEY
00:8857  16  16   BNE $00:8851      ; Stop when the word count is exhausted.
00:8859  16  16   PLP               ; Restore caller status.
```

### 00:885A

Restore the data bank and return.

```asm
; Source    M   X   Instruction       Interpretation
00:885A   8   8   PLB               ; These callers restore byte widths.
00:885B   8   8   RTS
```

### 00:8824

Clear the transfer enables separately from the mode reset.

```asm
; Source    M   X   Instruction       Interpretation
00:8824   8   8   STZ $08D1         ; First of seven one-byte controls with stride 7.
00:8827   8   8   STZ $08D8
00:882A   8   8   STZ $08DF
00:882D   8   8   STZ $08E6
00:8830   8   8   STZ $08ED
00:8833   8   8   STZ $08F4
00:8836   8   8   STZ $08FB         ; Final control at $08FB.
00:8839   8   8   STZ $420C         ; Disable HDMA at $420C.
00:883C   8   8   RTS
```

### 00:86F5

Finish the common transition.

```asm
; Source    M   X   Instruction       Interpretation
00:86F5   8   8   JSR $8703         ; Run the separate staging reset.
00:86F8   8   8   LDA #$07
00:86FA   8   8   TSB $A3           ; Set bits 0 through 2 without disturbing the other request bits.
00:86FC   8   8   JMP $8162         ; Tail jump into the task yield.
```

### 00:8162

Suspend the caller through the scheduler.

```asm
; Source    M   X   Instruction       Interpretation
00:8162   8   8   PHX               ; Save the current indexes and flags.
00:8163   8   8   PHY
00:8164   8   8   PHP
00:8165   8   8   REP #$20
00:8167  16   8   SEP #$10
00:8169  16   8   LDA #$0102        ; Use the scheduler word $0102.
00:816C  16   8   BRA $00:8178      ; Join the common record update.
```

### 00:8178

Record the wait and the saved stack position.

```asm
; Source    M   X   Instruction       Interpretation
00:8178  16   8   LDX $A0           ; Read the current task displacement.
00:817A  16   8   STA $30,X         ; Low byte 02 and high byte 01.
00:817C  16   8   TSC
00:817D  16   8   STA $34,X         ; Save the stack pointer in this task.
00:817F  16   8   SEP #$30
00:8181   8   8   BRA $00:811B      ; Continue the scheduler instead of returning immediately.
```

### 00:885C

Script dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:885C   8   8   STZ $38
00:885E   8   8   STZ $39           ; Reset the nested phase.
00:8860   8   8   STZ $3A
00:8862   8   8   STZ $3C
00:8864   8   8   LDX $38
00:8866   8   8   JSR ($886E,X)     ; Read a program-bank word at the displacement in $38.
```

### 00:88BB

First script family.

```asm
; Source    M   X   Instruction       Interpretation
00:88BB   8   8   LDX $39
00:88BD   8   8   JSR ($88E1,X)     ; Use $39 directly as an even displacement.
```

### 00:88E9

Initial scripted transition.

```asm
; Source    M   X   Instruction       Interpretation
00:88E9   8   8   LDA #$02
00:88EB   8   8   STA $39           ; Advance the selector to 02.
00:88ED   8   8   LDA #$3C
00:88EF   8   8   STA $D6           ; Seed a $3C byte delay.
00:88F1   8   8   STZ $09D1         ; Clear the ordinary display selector.
00:88F4   8   8   STZ $C4
00:88F6   8   8   STZ $C4
00:88F8   8   8   LDX #$00
00:88FA   8   8   JSR $87D7
00:88FD   8   8   LDX #$01
00:88FF   8   8   JSR $87D7         ; Second preparation pass with X=1.
00:8902   8   8   JSR $85C5         ; Reset display state before the two independent clears.
00:8905   8   8   JSR $8841
00:8908   8   8   JSR $8824
00:890B   8   8   JMP $86F5         ; Tail into the yielding service.
```

### 00:8BE1

First pass of the alternate scripted phase.

```asm
; Source    M   X   Instruction       Interpretation
00:8BE1   8   8   LDX $3A
00:8BE3   8   8   BNE $00:8C1A      ; When already entered, skip setup.
00:8BE5   8   8   LDA #$02
00:8BE7   8   8   STA $3A           ; Advance nested state.
00:8BE9   8   8   STZ $1FD1
00:8BEC   8   8   STZ $1FD7
00:8BEF   8   8   LDA #$10
00:8BF1   8   8   STA $1FD2
00:8BF4   8   8   LDA #$00
00:8BF6   8   8   STA $7F8400
00:8BFA   8   8   LDA $7F840C
00:8BFE   8   8   STA $1FB5         ; Recover the checkpoint byte from $7F:840C.
00:8C01   8   8   LDX #$00
00:8C03   8   8   JSR $87D7
00:8C06   8   8   LDX #$01
00:8C08   8   8   JSR $87D7
00:8C0B   8   8   JSR $8590         ; Seed additional mode shadows first.
00:8C0E   8   8   JSR $85C5         ; The second call repeats the scroll reset.
00:8C11   8   8   JSR $8841
00:8C14   8   8   JSR $8824
00:8C17   8   8   JMP $86F5         ; End with the common yield.
```

### 00:8E14

Second script family.

```asm
; Source    M   X   Instruction       Interpretation
00:8E14   8   8   LDX $39
00:8E16   8   8   JMP ($8E19,X)     ; Another independent $39 word directory.
```

### 00:8E1F

Second script setup.

```asm
; Source    M   X   Instruction       Interpretation
00:8E1F   8   8   LDA #$02
00:8E21   8   8   STA $39           ; Advance the phase.
00:8E23   8   8   STZ $3C
00:8E25   8   8   LDA #$1E
00:8E27   8   8   JSR $81C0
00:8E2A   8   8   JSR $8641
00:8E2D   8   8   LDY #$02
00:8E2F   8   8   JSR $8561
00:8E32   8   8   STZ $09D1         ; Select the ordinary display path.
00:8E35   8   8   LDX #$00
00:8E37   8   8   JSR $87D7
00:8E3A   8   8   LDX #$01
00:8E3C   8   8   JSR $87D7
00:8E3F   8   8   JSR $8590         ; Set $CF, $CE and $C7 in the companion.
00:8E42   8   8   JSR $85C5         ; Then set the window, layer and color defaults.
00:8E45   8   8   JSR $8841
00:8E48   8   8   JSR $8824
00:8E4B   8   8   JSR $86F5         ; This caller resumes after yielding.
00:8E4E   8   8   STZ $1FD1         ; Continue with separate state clears.
00:8E51   8   8   STZ $1FD7
```

### 00:8FE5

Select a later transition by ordinal.

```asm
; Source    M   X   Instruction       Interpretation
00:8FE5   8   8   LDA $3C
00:8FE7   8   8   ASL A             ; Double the raw $3C value once.
00:8FE8   8   8   TAX
00:8FE9   8   8   JMP ($8FEC,X)     ; Read the resulting word.
```

### 00:8FFE

Conditional return to the main dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:8FFE   8   8   LDX #$00
00:9000   8   8   JSR $87D7
00:9003   8   8   LDX #$01
00:9005   8   8   JSR $87D7
00:9008   8   8   JSR $85C5         ; Restore display defaults before the clear sequence.
00:900B   8   8   JSR $8841
00:900E   8   8   JSR $8824
00:9011   8   8   JSR $86F5
00:9014   8   8   JSR $ED42         ; Another service follows resumption.
00:9017   8   8   LDA $7FCFE0
00:901B   8   8   BNE $00:9028      ; Nonzero bypasses the main dispatcher jump.
00:901D   8   8   LDA #$02
00:901F   8   8   STA $D0           ; Select main displacement 02.
00:9021   8   8   STZ $D1
00:9023   8   8   STZ $D2
00:9025   8   8   JMP $9987         ; Enter the dispatcher with $D1 and $D2 cleared.
```

### 00:9987

Dispatch by main byte $D0.

```asm
; Source    M   X   Instruction       Interpretation
00:9987   8   8   LDX $D0
00:9989   8   8   JSR ($9991,X)     ; Call through the two-word program-bank directory.
```

### 00:9995

Initialize a new progression record.

```asm
; Source    M   X   Instruction       Interpretation
00:9995   8   8   STZ $1FAE         ; Clear the selected stage.
00:9998   8   8   STZ $1FAF
00:999B   8   8   STZ $1FB0
00:999E   8   8   STZ $1FB1
00:99A1   8   8   STZ $1FB2
00:99A4   8   8   STZ $1FB3
00:99A7   8   8   STZ $1FD6
00:99AA   8   8   STZ $1FD7
00:99AD   8   8   STZ $1FDA
00:99B0   8   8   LDA #$02
00:99B2   8   8   STA $1FB4         ; Initialize reserve lives to two.
00:99B5   8   8   LDA #$10
00:99B7   8   8   STA $1FD2         ; Set capacity to sixteen.
00:99BA   8   8   STZ $1FD1
00:99BD   8   8   STZ $1FD3
00:99C0   8   8   STZ $1FB6
00:99C3   8   8   STZ $1FD4
00:99C6   8   8   STZ $1FD7
00:99C9   8   8   REP #$20
00:99CB  16   8   STZ $1FB7         ; The two STZ operations here use word width.
00:99CE  16   8   STZ $1FB9
00:99D1  16   8   SEP #$20
00:99D3   8   8   JSR $A3AE
00:99D6   8   8   LDA #$40
00:99D8   8   8   STA $1FD0
00:99DB   8   8   LDA #$02
00:99DD   8   8   STA $D0           ; Change the next main dispatch to 02.
00:99DF   8   8   STZ $D1
00:99E1   8   8   STZ $D2
00:99E3   8   8   LDX #$00
00:99E5   8   8   JSR $87D7
00:99E8   8   8   LDX #$01
00:99EA   8   8   JSR $87D7
00:99ED   8   8   JSR $85C5         ; Display reset is independent of progression initialization.
00:99F0   8   8   JSR $8841
00:99F3   8   8   JSR $8824
00:99F6   8   8   JMP $86F5         ; Yield through the tail service.
```

### 00:99F9

Stage route by even $D1 displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:99F9   8   8   LDX $D1
00:99FB   8   8   JMP ($99FE,X)     ; Six separate handler words.
```

### 00:9A0A

One-time stage route setup.

```asm
; Source    M   X   Instruction       Interpretation
00:9A0A   8   8   LDX $D2
00:9A0C   8   8   BNE $00:9A3D      ; A nonzero $D2 skips the reset and jumps to the alternate route.
00:9A0E   8   8   INC $D2           ; Latch entry before setup.
00:9A10   8   8   JSR $85C5         ; No preceding X=0 and X=1 preparation pair on this path.
00:9A13   8   8   JSR $8841
00:9A16   8   8   JSR $8824
00:9A19   8   8   JSR $86F5         ; Yield after the bulk and transfer clears.
00:9A1C   8   8   LDA $1FD3
00:9A1F   8   8   BNE $00:9A3D      ; A nonzero $1FD3 takes the same alternate route after resumption.
00:9A21   8   8   STZ $1FAE
00:9A24   8   8   STZ $1FD1
00:9A27   8   8   LDA #$02
00:9A29   8   8   STA $D1           ; Otherwise advance $D1 and clear the nested state.
00:9A2B   8   8   STZ $D2
00:9A2D   8   8   STZ $D3
00:9A2F   8   8   STZ $D4
00:9A31   8   8   STZ $D5
00:9A33   8   8   STZ $1E59
00:9A36   8   8   STZ $1E5A
00:9A39   8   8   STZ $1E5B
00:9A3C   8   8   RTS
```

### 00:9A3D

Alternate route.

```asm
; Source    M   X   Instruction       Interpretation
00:9A3D   8   8   JMP $C203         ; Transfer control directly.
```

### 00:9A40

Choose the stage initialization subphase.

```asm
; Source    M   X   Instruction       Interpretation
00:9A40   8   8   LDX $D2
00:9A42   8   8   JMP ($9A45,X)     ; Use an even $D2 offset.
```

### 00:9A75

Set up the selected stage.

```asm
; Source    M   X   Instruction       Interpretation
00:9A75   8   8   STZ $1FB5
00:9A78   8   8   LDA $1FB3
00:9A7B   8   8   BEQ $00:9A82      ; Default checkpoint remains zero if $1FB3 is zero.
00:9A7D   8   8   LDA #$04
00:9A7F   8   8   STA $1FB5         ; Otherwise write 04.
00:9A82   8   8   JSR $A3BC
00:9A85   8   8   LDA #$09
00:9A87   8   8   STA $00CF         ; Explicitly seed $CF so a later display update also selects mode $09.
00:9A8A   8   8   LDA #$01
00:9A8C   8   8   STA $7EFFC6
00:9A90   8   8   LDX #$00
00:9A92   8   8   JSR $87D7
00:9A95   8   8   LDX #$01
00:9A97   8   8   JSR $87D7
00:9A9A   8   8   JSR $85C5         ; The same value is written to $2105 immediately.
00:9A9D   8   8   JSR $8841
00:9AA0   8   8   JSR $8824
00:9AA3   8   8   JSR $86F5         ; Resume into an additional service sequence.
00:9AA6   8   8   LDY #$12
00:9AA8   8   8   JSL $01805B
00:9AAC   8   8   JSR $8162
00:9AAF   8   8   LDX #$01
00:9AB1   8   8   JSR $87D7
00:9AB4   8   8   LDY #$20
00:9AB6   8   8   JSR $B47A
00:9AB9   8   8   JSR $8162
00:9ABC   8   8   LDA $1FAE
00:9ABF   8   8   CMP #$0E
00:9AC1   8   8   BNE $00:9AC5      ; Remap stage $0E to $0B only for this calculation.
00:9AC3   8   8   LDA #$0B
00:9AC5   8   8   ASL A
00:9AC6   8   8   CLC
00:9AC7   8   8   ADC #$04          ; Compute the byte selector 2 * stage + 4.
00:9AC9   8   8   TAY
00:9ACA   8   8   JSR $B47A
00:9ACD   8   8   LDA #$04
00:9ACF   8   8   STA $D1           ; Advance to lifecycle displacement 04.
00:9AD1   8   8   STZ $D2
00:9AD3   8   8   STZ $D3
00:9AD5   8   8   RTS
```

### 00:9AD6

Stage lifecycle dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:9AD6   8   8   LDX $D2
00:9AD8   8   8   JMP ($9ADB,X)     ; Nine words indexed directly by $D2. Offsets 06 and 0E lead to two reset contexts.
```

### 00:9CDE

Retry decision and alternate exit.

```asm
; Source    M   X   Instruction       Interpretation
00:9CDE   8   8   DEC $D6
00:9CE0   8   8   BEQ $00:9CF3      ; A post-decrement zero moves directly into transition preparation.
00:9CE2   8   8   INC $09CC
00:9CE5   8   8   JSR $D957
00:9CE8   8   8   JSR $DE3A
00:9CEB   8   8   JSR $DD59
00:9CEE   8   8   LDA $1F1C
00:9CF1   8   8   BEQ $00:9D5E      ; A zero state byte on the intervening pass returns without the reset.
00:9CF3   8   8   LDY #$04
00:9CF5   8   8   JSR $8561
00:9CF8   8   8   LDA #$F1
00:9CFA   8   8   JSR $8579
00:9CFD   8   8   LDA #$04
00:9CFF   8   8   JSR $81C0
00:9D02   8   8   LDA $1F1C
00:9D05   8   8   BPL $00:9D1C      ; N clear selects the reserve-life test.
00:9D07   8   8   JSR $8641
00:9D0A   8   8   LDA $1FAE
00:9D0D   8   8   BEQ $00:9D56      ; Negative state with stage zero goes to $9D56.
00:9D0F   8   8   LDA #$40
00:9D11   8   8   TSB $1FB2
00:9D14   8   8   LDA #$10
00:9D16   8   8   STA $D2           ; Otherwise set displacement $10 and bypass the life decrement.
00:9D18   8   8   STZ $D3
00:9D1A   8   8   BRA $00:9D40      ; Join the two preparation calls before $9D4A.
```

### 00:9D1C

Retry with a reserve or join from the negative-state route.

```asm
; Source    M   X   Instruction       Interpretation
00:9D1C   8   8   LDA $1FB4
00:9D1F   8   8   BEQ $00:9D56      ; No reserves selects game over.
00:9D21   8   8   DEC $1FB4         ; Only the reserve path decrements lives.
00:9D24   8   8   LDA #$04
00:9D26   8   8   STA $D1
00:9D28   8   8   STZ $D2
00:9D2A   8   8   STZ $D3
00:9D2C   8   8   JSR $8641
00:9D2F   8   8   LDA $1FAE
00:9D32   8   8   CMP #$0C
00:9D34   8   8   BNE $00:9D40      ; The checkpoint rewrite applies to stage $0C alone.
00:9D36   8   8   LDA $1FB5
00:9D39   8   8   BEQ $00:9D40      ; Preserve checkpoint zero.
00:9D3B   8   8   LDA #$01
00:9D3D   8   8   STA $1FB5         ; Collapse nonzero checkpoints to one.
00:9D40   8   8   LDX #$00          ; Alternate entry bypasses the above checks.
00:9D42   8   8   JSR $87D7
00:9D45   8   8   LDX #$01
00:9D47   8   8   JSR $87D7
00:9D4A   8   8   JSR $85C5         ; Both paths reset the display here.
00:9D4D   8   8   JSR $8841
00:9D50   8   8   JSR $8824
00:9D53   8   8   JMP $86F5         ; Tail into the common yield.
```

### 00:9D56

Defer the two-part reset.

```asm
; Source    M   X   Instruction       Interpretation
00:9D56   8   8   LDA #$0A
00:9D58   8   8   STA $D1           ; $D1=$0A later reaches $A17C via $99FE.
00:9D5A   8   8   STZ $D2
00:9D5C   8   8   STZ $D3
00:9D5E   8   8   RTS               ; No direct display call in this block.
```

### 00:9F1B

Dispatch the saved-player route.

```asm
; Source    M   X   Instruction       Interpretation
00:9F1B   8   8   LDX $D3
00:9F1D   8   8   JMP ($9F20,X)     ; $D3 is already a word displacement.
```

### 00:9F26

Save six bytes around the bulk clear.

```asm
; Source    M   X   Instruction       Interpretation
00:9F26   8   8   LDA #$02
00:9F28   8   8   STA $D3           ; Set $D3 to the next displacement before suspending.
00:9F2A   8   8   JSR $8641
00:9F2D   8   8   LDA #$F1
00:9F2F   8   8   JSR $8579
00:9F32   8   8   LDA #$20
00:9F34   8   8   JSR $81C0
00:9F37   8   8   LDX #$00
00:9F39   8   8   JSR $87D7
00:9F3C   8   8   LDX #$01
00:9F3E   8   8   JSR $87D7
00:9F41   8   8   LDA $09FF         ; Begin copying individual player bytes out of the soon-to-be-cleared range.
00:9F44   8   8   STA $7FBE00
00:9F48   8   8   LDA $0A0B
00:9F4B   8   8   STA $7FBE01
00:9F4F   8   8   LDA $0A66
00:9F52   8   8   STA $7FBE02
00:9F56   8   8   LDA $0A67
00:9F59   8   8   STA $7FBE03
00:9F5D   8   8   LDA $0A8F
00:9F60   8   8   STA $7FBE04
00:9F64   8   8   LDA $0A96
00:9F67   8   8   STA $7FBE05       ; Finish the six-byte scratch copy.
00:9F6B   8   8   JSR $85C5         ; Reset display defaults. The following $8841 clears the player record.
00:9F6E   8   8   JSR $8841
00:9F71   8   8   JSR $8824
00:9F74   8   8   LDY #$20
00:9F76   8   8   JSR $B47A         ; This path inserts a separate request before yielding.
00:9F79   8   8   JSR $86F5
00:9F7C   8   8   JSR $8162
00:9F7F   8   8   LDA #$00
00:9F81   8   8   STA $7F8400
00:9F85   8   8   REP #$20
00:9F87  16   8   LDA $09D6         ; $09D6 is the word immediately below the bulk-clear range.
00:9F8A  16   8   STA $7F8406
00:9F8E  16   8   SEP #$20
00:9F90   8   8   JSR $DD5E
00:9F93   8   8   JSR $A1D0
00:9F96   8   8   LDA $7FBE00       ; Restore $09FF and $0A0B unconditionally after setup.
00:9F9A   8   8   STA $09FF
00:9F9D   8   8   LDA $7FBE01
00:9FA1   8   8   STA $0A0B
00:9FA4   8   8   LDA $0A0B
00:9FA7   8   8   CMP #$12
00:9FA9   8   8   BNE $00:9FCB      ; Skip additional restoration unless the second byte is $12.
00:9FAB   8   8   LDA $7FBE05
00:9FAF   8   8   BEQ $00:9FCB      ; Also require a nonzero saved sixth byte.
00:9FB1   8   8   LDA $7FBE02
00:9FB5   8   8   STA $0A66
00:9FB8   8   8   LDA $7FBE03
00:9FBC   8   8   STA $0A67
00:9FBF   8   8   LDA $7FBE04
00:9FC3   8   8   STA $0A8F
00:9FC6   8   8   LDA #$06
00:9FC8   8   8   STA $0A96         ; Write constant 6 instead of restoring that byte verbatim.
00:9FCB   8   8   SEP #$30          ; Resume with M8 and X8.
```

### 00:A163

Another route into $9A9A.

```asm
; Source    M   X   Instruction       Interpretation
00:A163   8   8   JSR $8641
00:A166   8   8   STZ $09D1
00:A169   8   8   LDA $00E0
00:A16C   8   8   STA $1FAE         ; Recover the saved stage.
00:A16F   8   8   LDA $00E1
00:A172   8   8   STA $1FB5         ; Recover the saved checkpoint.
00:A175   8   8   JMP $9A85         ; Join the $CF store path after the normal checkpoint selection.
```

### 00:A17C

Two separate display resets in the game-over state.

```asm
; Source    M   X   Instruction       Interpretation
00:A17C   8   8   JSR $8641
00:A17F   8   8   STZ $09D1         ; Clear the ordinary display selector.
00:A182   8   8   STZ $1FB6
00:A185   8   8   STZ $1FDA
00:A188   8   8   LDA #$17
00:A18A   8   8   STA $00C1         ; Preload the very same $17 mask that the helper writes.
00:A18D   8   8   JSR $85C5         ; First pass. Go directly to $8824, retaining the bulk region.
00:A190   8   8   JSR $8824
00:A193   8   8   LDX #$10
00:A195   8   8   LDY #$00
00:A197   8   8   JSL $01804A       ; Issue the first external service request.
00:A19B   8   8   LDY #$12
00:A19D   8   8   JSL $01805B
00:A1A1   8   8   JSR $8162         ; Suspend before the two preparation passes.
00:A1A4   8   8   LDX #$00
00:A1A6   8   8   JSR $87D7
00:A1A9   8   8   LDX #$01
00:A1AB   8   8   JSR $87D7
00:A1AE   8   8   JSR $85C5         ; Second pass. This time $8841 clears $09D8-$1F75.
00:A1B1   8   8   JSR $8841
00:A1B4   8   8   JSR $8824
00:A1B7   8   8   JSR $86F5         ; Yield through the common service.
00:A1BA   8   8   JSR $EEEE
00:A1BD   8   8   LDA #$02
00:A1BF   8   8   STA $1FB4         ; Restore two reserves after the nested service returns.
00:A1C2   8   8   STZ $D1           ; Reset route and nested state.
00:A1C4   8   8   STZ $D2
00:A1C6   8   8   STZ $D3
00:A1C8   8   8   RTS
```

### 00:A52B

Additional shared transition wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:A52B   8   8   LDX #$00
00:A52D   8   8   JSR $87D7
00:A530   8   8   LDX #$01
00:A532   8   8   JSR $87D7
00:A535   8   8   JSR $85C5         ; Same hardware and shadow reset.
00:A538   8   8   JSR $8841
00:A53B   8   8   JSR $8824
00:A53E   8   8   JSR $86F5         ; Resume after common cleanup.
00:A541   8   8   LDY #$12
00:A543   8   8   JSL $01805B
00:A547   8   8   LDY #$20
00:A549   8   8   JSR $B47A
00:A54C   8   8   JMP $8162         ; Yield once more by tail jump.
```

### 00:801A

Boot establishes the relocated display code and data-bank context.

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08
00:801C   8   8   PHA
00:801D   8   8   PLB               ; Use $08 for this source read.
00:801E   8   8   REP #$30
00:8020  16  16   LDA #$8623        ; The transfer iterates downward from offset $0622.
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000
00:8027  16  16   AND #$FFFE
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X
00:802E  16  16   STA $7E2000,X     ; Physical source $08:8000 becomes $7E:2000, preserving relative offsets.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B
00:8036  16  16   SEP #$30
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Restore DB=$06 for I/O and low RAM mirrors.
00:803C   8   8   LDX #$0B
00:803E   8   8   LDA $8075,X       ; Read twelve stub bytes from $06:8075.
00:8041   8   8   STA $1FF3,X       ; The first four install the long jump at $1FF3.
00:8044   8   8   DEX
00:8045   8   8   BPL $00:803E
```

### 06:8075

NMI stub copied to low RAM and executed via the native vector.

Executed from `00:1FF3` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
06:8075  00:1FF3   8   8   JML $7E2000       ; JML is independent of interrupted M and X. The copy at $00:1FF3 enters the relocated code.
```

### 08:8000

NMI entry copied to $7E:2000. ROM addresses identify the original instruction bytes.

Executed from `7E:2000` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8000  7E:2000   8   8   REP #$38          ; Interrupted widths may differ. REP normalizes A and indexes and clears decimal mode.
08:8002  7E:2002  16  16   PHA
08:8003  7E:2003  16  16   PHX
08:8004  7E:2004  16  16   PHY
08:8005  7E:2005  16  16   PHD
08:8006  7E:2006  16  16   PHB
08:8007  7E:2007  16  16   LDA #$0000
08:800A  7E:200A  16  16   TCD               ; Establish D=0.
08:800B  7E:200B  16  16   SEP #$30
08:800D  7E:200D   8   8   LDA #$06
08:800F  7E:200F   8   8   PHA
08:8010  7E:2010   8   8   PLB               ; Use DB=$06 with PBR=$7E.
08:8011  7E:2011   8   8   STZ $1E18
08:8014  7E:2014   8   8   INC $09CF
08:8017  7E:2017   8   8   LDA $4210
08:801A  7E:201A   8   8   LDA #$01
08:801C  7E:201C   8   8   STA $4200
08:801F  7E:201F   8   8   LDA #$80
08:8021  7E:2021   8   8   STA $2100         ; Force blank before the selector.
08:8024  7E:2024   8   8   JSR $22E0         ; Short call executes in $7E, targeting the copy of $08:82E0.
```

### 08:82E0

NMI display table at runtime $7E:22F2.

Executed from `7E:22E0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82E0  7E:22E0   8   8   LDX #$04
08:82E2  7E:22E2   8   8   LDA $09D5
08:82E5  7E:22E5   8   8   BNE $08:82EF      ; A nonzero override forces displacement 04.
08:82E7  7E:22E7   8   8   LDA $C3
08:82E9  7E:22E9   8   8   STA $4200
08:82EC  7E:22EC   8   8   LDX $09D1         ; Otherwise use $09D1.
08:82EF  7E:22EF   8   8   JMP ($22F2,X)     ; The pointer table was copied alongside this indexed jump.
```

### 08:82F8

Ordinary path. The hardware mode shadow is conditional, while the final layer masks are unconditional here.

Executed from `7E:22F8` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82F8  7E:22F8   8   8   STZ $09D2
08:82FB  7E:22FB   8   8   LDA #$60
08:82FD  7E:22FD   8   8   STA $4207
08:8300  7E:2300   8   8   STA $4209
08:8303  7E:2303   8   8   LDA $09CE         ; Offset two rejoins here.
08:8306  7E:2306   8   8   ORA $09D0
08:8309  7E:2309   8   8   BNE $08:832B      ; When $09CE OR $09D0 is nonzero, skip the scroll and color commit.
08:830B  7E:230B   8   8   JSR $2043         ; Commit the register shadows through the copy of $08:8043.
08:830E  7E:230E   8   8   JSR $219D
08:8311  7E:2311   8   8   JSR $2388
08:8314  7E:2314   8   8   LDA $C4
08:8316  7E:2316   8   8   STA $420C         ; Publish the channel mask.
08:8319  7E:2319   8   8   BEQ $08:832B      ; Zero skips the block move.
08:831B  7E:231B   8   8   REP #$30
08:831D  7E:231D  16  16   LDX #$0952
08:8320  7E:2320  16  16   LDY #$0902
08:8323  7E:2323  16  16   LDA #$004F
08:8326  7E:2326  16  16   MVN $00,$00       ; The move uses bank zero. I/O and the low shadows remain reachable.
08:8329  7E:2329  16  16   SEP #$30
08:832B  7E:232B   8   8   LDA $B4           ; Even the inhibited path applies brightness.
08:832D  7E:232D   8   8   STA $2100
08:8330  7E:2330   8   8   BRA $08:8334      ; Always continue to the layer masks.
```

### 08:8332

Second directory entry.

Executed from `7E:2332` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8332  7E:2332   8   8   BRA $08:8303      ; Join the gate without programming the IRQ registers.
```

### 08:8334

Commit the ordinary main and sub screen shadows.

Executed from `7E:2334` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8334  7E:2334   8   8   LDA $C1
08:8336  7E:2336   8   8   STA $212C         ; Use $C1 even when the earlier transfer was skipped.
08:8339  7E:2339   8   8   LDA $C2
08:833B  7E:233B   8   8   STA $212D         ; Use $C2 for the sub screen.
08:833E  7E:233E   8   8   RTS
```

### 08:833F

Alternate selection bypasses the ordinary transfer gate.

Executed from `7E:233F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:833F  7E:233F   8   8   JSR $2043         ; The same display helper still consumes the scroll and color shadows.
08:8342  7E:2342   8   8   JSR $219D
08:8345  7E:2345   8   8   LDA #$B1
08:8347  7E:2347   8   8   STA $4200
08:834A  7E:234A   8   8   LDA #$0F
08:834C  7E:234C   8   8   STA $2100
08:834F  7E:234F   8   8   LDA #$04
08:8351  7E:2351   8   8   STA $212C         ; The alternate path initially uses constant $04 for the main screen.
```

### 08:8043

Width setup for the shared display helper.

Executed from `7E:2043` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8043  7E:2043   8   8   REP #$10          ; Widen only X and Y. A stays byte sized across the subsequent control writes.
08:8045  7E:2045   8  16   STZ $4300
08:8048  7E:2048   8  16   STZ $4304
```

### 08:80BB

Commit software state to display registers. Runtime $7E:20BB-$7E:213A.

Executed from `7E:20BB` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:80BB  7E:20BB   8  16   STZ $420C         ; M8 and X16 from the $2043 helper. Disable HDMA during setup.
08:80BE  7E:20BE   8  16   LDA $B5           ; Begin six pairs of low-then-high writes to $210D-$2112.
08:80C0  7E:20C0   8  16   STA $210D
08:80C3  7E:20C3   8  16   LDA $B6
08:80C5  7E:20C5   8  16   STA $210D         ; Both bytes of the first word go to the same port.
08:80C8  7E:20C8   8  16   LDA $B7
08:80CA  7E:20CA   8  16   STA $210E
08:80CD  7E:20CD   8  16   LDA $B8
08:80CF  7E:20CF   8  16   STA $210E
08:80D2  7E:20D2   8  16   LDA $B9           ; Second layer starts at $B9.
08:80D4  7E:20D4   8  16   STA $210F
08:80D7  7E:20D7   8  16   LDA $BA
08:80D9  7E:20D9   8  16   STA $210F
08:80DC  7E:20DC   8  16   LDA $BB
08:80DE  7E:20DE   8  16   STA $2110
08:80E1  7E:20E1   8  16   LDA $BC
08:80E3  7E:20E3   8  16   STA $2110
08:80E6  7E:20E6   8  16   LDA $BD           ; Third starts at $BD.
08:80E8  7E:20E8   8  16   STA $2111
08:80EB  7E:20EB   8  16   LDA $BE
08:80ED  7E:20ED   8  16   STA $2111
08:80F0  7E:20F0   8  16   LDA $BF
08:80F2  7E:20F2   8  16   STA $2112
08:80F5  7E:20F5   8  16   LDA $C0
08:80F7  7E:20F7   8  16   STA $2112         ; Last byte comes from $C0.
08:80FA  7E:20FA   8  16   LDA $CF           ; Use $CF, which $85C5 did not set.
08:80FC  7E:20FC   8  16   STA $2105
08:80FF  7E:20FF   8  16   LDA $C9
08:8101  7E:2101   8  16   STA $2130         ; $C9 reaches $2130 only here in the reviewed pair of routines.
08:8104  7E:2104   8  16   LDA $CA
08:8106  7E:2106   8  16   STA $2131         ; Likewise for $CA and $2131.
08:8109  7E:2109   8  16   LDA $C5
08:810B  7E:210B   8  16   STA $2123         ; Reapply window selection bytes.
08:810E  7E:210E   8  16   LDA $C6
08:8110  7E:2110   8  16   STA $2124
08:8113  7E:2113   8  16   LDA $C8
08:8115  7E:2115   8  16   STA $2125         ; $C8 controls $2125 independently of the reset.
08:8118  7E:2118   8  16   LDA $CB
08:811A  7E:211A   8  16   ORA #$20          ; OR the component bit without clearing any already set upper bits.
08:811C  7E:211C   8  16   STA $2132
08:811F  7E:211F   8  16   LDA $CC
08:8121  7E:2121   8  16   ORA #$40
08:8123  7E:2123   8  16   STA $2132
08:8126  7E:2126   8  16   LDA $CD
08:8128  7E:2128   8  16   ORA #$80
08:812A  7E:212A   8  16   STA $2132         ; When $CB-$CD remain $E0, all three writes select all components at zero.
08:812D  7E:212D   8  16   LDA $CE
08:812F  7E:212F   8  16   STA $2109         ; Commit the $CE shadow set at $00:861B.
08:8132  7E:2132   8  16   LDA $C7
08:8134  7E:2134   8  16   STA $210C         ; Separate $C7 shadow.
08:8137  7E:2137   8  16   LDA $1FAD
08:813A  7E:213A   8  16   STA $2106         ; Restore $2106 from $1FAD, independent of its immediate hardware clear.
```

## Sources

- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-12.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-interrupts.md`

## Open questions

- Static analysis covers the twelve verified direct JSR sites in ROM bank $00. Indirect entries and calls from other banks or execution mirrors were not exhaustively traced.
- The relocated interrupt code is labeled by its physical ROM source in bank $08. Its short operands and jump words are resolved in runtime bank $7E. Bank-zero scheduler and reset code remain in their own program bank.
- No runtime evidence establishes the values of retained shadows at each interrupt, the number of intervening task passes or any visible difference. The DMA payloads and external service contents are outside this control-flow review.
