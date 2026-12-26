# X2 — Dialogue task registration, ten request sites and thirteen command handlers

X2 USA. All ten direct calls replace task slot three without checking its state. A supplies a selector and two flags. The caller resumes before the worker starts and can still override its controls. The window route waits for $0060 to clear before closing. Stage Select exit starts an independent eight-cycle sequence. Stage $07 requests $61 with a one-unit increment and an eight-phase gate. Starting aligned, this needs eight eligible additions per row. The $E0 request uses the same increment without the gate. The ordinary capsule rate needs four additions. A structural command scan found 27 scroll commands requesting 84 rows at index $21 and 187 requesting 540 at $20.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM mirror | $0060 | 1 | Task slot three. 0 idle, 1 fresh, 2 suspended, 3 running. | `00:EA28`, `00:81A8`, `00:813D`, `00:8177`, `00:E843`, `00:A533`, `02:E638` |
| Low WRAM mirror | $0061 | 1 | Suspension delay in ordinary admissions. | `00:8114`, `00:8177` |
| Low WRAM mirror | $0062 | 2 | Fresh entry in program bank zero. | `00:81A3`, `00:8145` |
| Low WRAM mirror | $0064 | 2 | Saved stack top. | `00:817A`, `00:8150` |
| Low WRAM mirror | $0066 | 2 | Initial stack top. | `00:813F`, `00:8142` |
| Low WRAM mirror | $0068 | 2 | Worker stream pointer, DBR $27 during fetch. Y is a byte offset. | `00:E6DA`, `00:E812`, `00:E9B1` |
| Low WRAM mirror | $006A | 2 | Destination base. No unconditional reset on fresh task entry. | `00:E80B`, `00:E989` |
| Low WRAM mirror | $006C | 2 | Column index. | `00:E6DC`, `00:E72A`, `00:E85B` |
| Low WRAM mirror | $006E | 1 | Current attribute byte. | `00:E6DE`, `00:E7F9` |
| Low WRAM mirror | $006F | 1 | Item delay. Zero suppresses suspension. | `00:E6F4`, `00:E783`, `00:E96E` |
| Low WRAM mirror | $00A5 | 1 | Queue byte cursor, advanced by 6, 12 or 68. | `00:E737`, `00:E8B7`, `00:E931` |
| Low WRAM mirror | $0600 | 6 | Ordinary queue entry. Type byte, little-endian destination, length byte, payload word. | `00:E714`, `00:E727`, `00:E730`, `00:E70A` |
| Low WRAM mirror | $00BF | 2 | Vertical scroll offset. | `00:E6E7`, `00:E8DC`, `00:E97F` |
| Low WRAM mirror | $1F38 | 1 | Setup gate. Window lock release requires zero, worker permits $00..$3F. | `02:E663`, `00:E9F1` |
| Low WRAM mirror | $1F3F | 1 | Window lock in bit 7. Independent of the task state. | `02:E7EA`, `02:E66E` |
| Low WRAM mirror | $1F46 | 1 | Bits 0..5 directory index, 6 attribute priority, 7 skip optional setup. | `00:EA0D`, `00:E6BB`, `00:E6D0`, `00:E7F6` |
| Low WRAM mirror | $1F47 | 1 | Default batch size, initialized to one. | `00:EA18`, `00:E6F8`, `00:E962` |
| Low WRAM mirror | $1F48 | 1 | Scroll increment. Default two, overridden to one on two paths. | `00:EA1D`, `00:A528`, `08:AB60`, `00:E8D4` |
| Low WRAM mirror | $1F49 | 1 | Secondary output gate reset to zero. | `00:EA10`, `00:E739` |
| Low WRAM mirror | $1F4A | 1 | Remaining ordinary items in this batch. | `00:E6FB`, `00:E77B`, `00:E7C0` |
| Low WRAM mirror | $1F4B | 1 | If nonzero, scroll only when $09CC & 7 is zero. | `00:EA13`, `00:A52B`, `00:E8C7` |
| Low WRAM mirror | $1F4C | 2 | Scroll at previous crossing. | `00:E6E9`, `00:E8E3`, `00:E8F4` |
| Low WRAM mirror | $1F4E | 1 | Remaining rows. | `00:E8C2`, `00:E936` |
| Low WRAM mirror | $1F50 | 1 | Progress signal corresponding to host Visible. | `00:E992`, `00:E99E`, `00:E846` |
| Low WRAM mirror | $1F51 | 1 | Wait indicator corresponding to host Mouth. Ends at one. | `00:E81B`, `00:E83A`, `00:E84B` |
| Low WRAM mirror | $1F75 | 2 | Nonzero preserves scroll words across startup. | `00:E6E0` |
| Current slot direct page | +$06 | 1 | Window selector copied from absolute scratch at allocation. | `02:E808`, `02:E62A` |
| Current slot direct page | +$07 | 2 | Window target extents, width then height in bytes. | `02:E7FC`, `02:E802` |
| Current slot direct page | +$1A | 2 | Current extent bytes. A fresh (0,0) opening submits on call 89. | `02:E618`, `02:E623` |
| ROM bank $06 | $9915 | 1 | Last byte of a nine-byte record at $06:990D. Entries 2 and 7 hold $80 and $FF respectively. | `2A:B255` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:EA2F` | `A0 81` | `00` | `00:81A0` | `00:EA2E` | Install that address at $0062 and write $0101 at $0060. No availability test. |
| `00:EA2C` | `B3 E6` | `00` | `00:E6B3` | `00:EA2B` | Near entry copied through $81A0 to $0062. The scheduler dispatches it in bank $00. |
| `00:E6B6` | `F1 E9` | `00` | `00:E9F1` | `00:E6B5` | Yield until the unsigned setup gate is below $40. |
| `00:E6C0` | `13 87` | `00` | `00:8713` | `00:E6BF` | Submit setup entry at byte offset $0E. |
| `00:E6C3` | `5F 81` | `00` | `00:815F` | `00:E6C2` | Always suspend once before applying the sequence, including when bit 7 was set. |
| `00:E6FF` | `AD E9` | `00` | `00:E9AD` | `00:E6FE` | Read one byte and advance the eight-bit cursor. |
| `00:E706` | `C6 E7` | `00` | `00:E7C6` | `00:E705` | Bit 7 set enters command decoding. |
| `00:E6D7` | `00 D8 27` | encoded | `27:D800` | `00:E6D6` | Long directory operand. Entries are near addresses in bank $27. |
| `00:E781` | `FE E6` | `00` | `00:E6FE` | `00:E780` | Continue fetching without a scheduler yield. |
| `00:E797` | `42 CB 08` | encoded | `08:CB42` | `00:E796` | Choose a control value in 1..4 when secondary output is enabled. |
| `00:E7A4` | `07 85` | `00` | `00:8507` | `00:E7A3` | Submit the auxiliary request, preserving the stream index around this path. |
| `00:E7AA` | `FE E9` | `00` | `00:E9FE` | `00:E7A9` | Test the upper nibble of either input byte. |
| `00:E7B2` | `6B 81` | `00` | `00:816B` | `00:E7B1` | Suspend for the selected delay, saving both indexes. |
| `00:E7C4` | `FE E6` | `00` | `00:E6FE` | `00:E7C3` | Return to the fetch loop. |
| `00:E7FC` | `FE E6` | `00` | `00:E6FE` | `00:E7FB` | This consumes no batch count. |
| `00:E9F9` | `5F 81` | `00` | `00:815F` | `00:E9F8` | Otherwise suspend once before the next check. |
| `00:E7D1` | `FE E7` | `00` | `00:E7FE` | `00:E7CE` | Bank $00 word at byte offset $00. Rebase for next row. |
| `00:E7D3` | `1B E8` | `00` | `00:E81B` | `00:E7CE` | Bank $00 word at byte offset $02. Wait for input. |
| `00:E7D5` | `43 E8` | `00` | `00:E843` | `00:E7CE` | Bank $00 word at byte offset $04. Terminate task. |
| `00:E7D7` | `51 E8` | `00` | `00:E851` | `00:E7CE` | Bank $00 word at byte offset $06. Add unsigned operand to item index. |
| `00:E7D9` | `62 E8` | `00` | `00:E862` | `00:E7CE` | Bank $00 word at byte offset $08. Paired record variant A. |
| `00:E7DB` | `68 E8` | `00` | `00:E868` | `00:E7CE` | Bank $00 word at byte offset $0A. Paired record variant B. |
| `00:E7DD` | `BC E8` | `00` | `00:E8BC` | `00:E7CE` | Bank $00 word at byte offset $0C. Scroll and clear rows. |
| `00:E7DF` | `49 E9` | `00` | `00:E949` | `00:E7CE` | Bank $00 word at byte offset $0E. Timed or skipped wait. |
| `00:E7E1` | `6B E9` | `00` | `00:E96B` | `00:E7CE` | Bank $00 word at byte offset $10. Set nonzero or zero item delay. |
| `00:E7E3` | `73 E9` | `00` | `00:E973` | `00:E7CE` | Bank $00 word at byte offset $12. Set base position. |
| `00:E7E5` | `92 E9` | `00` | `00:E992` | `00:E7CE` | Bank $00 word at byte offset $14. Increment signal. |
| `00:E7E7` | `9B E9` | `00` | `00:E99B` | `00:E7CE` | Bank $00 word at byte offset $16. Replace signal. |
| `00:E7E9` | `A7 E9` | `00` | `00:E9A7` | `00:E7CE` | Bank $00 word at byte offset $18. Quote the next byte. |
| `00:E819` | `FE E6` | `00` | `00:E6FE` | `00:E818` | Continue decoding. |
| `00:E81F` | `5F 81` | `00` | `00:815F` | `00:E81E` | Suspend even if input is already active. |
| `00:E822` | `FE E9` | `00` | `00:E9FE` | `00:E821` | Read the union of upper input nibbles. |
| `00:E82E` | `BC E9` | `00` | `00:E9BC` | `00:E82D` | Write the set-phase entry. |
| `00:E833` | `B6 E9` | `00` | `00:E9B6` | `00:E832` | Write the other phase. |
| `00:E836` | `5F 81` | `00` | `00:815F` | `00:E835` | Yield before polling again. |
| `00:E83E` | `B6 E9` | `00` | `00:E9B6` | `00:E83D` | Leave the clear-phase entry in the queue. |
| `00:E841` | `FE E6` | `00` | `00:E6FE` | `00:E840` | Resume the stream in this admission. |
| `00:E84F` | `57 81` | `00` | `00:8157` | `00:E84E` | End the active task and continue the scheduler, without returning through $EA07. |
| `00:E855` | `AD E9` | `00` | `00:E9AD` | `00:E854` | Consume the step. |
| `00:E860` | `FE E6` | `00` | `00:E6FE` | `00:E85F` | No ordinary output or delay. |
| `00:E8A9` | `AD E9` | `00` | `00:E9AD` | `00:E8A8` | Fetch the second low byte from the stream. |
| `00:E8BA` | `FE E6` | `00` | `00:E6FE` | `00:E8B9` | Skip the ordinary batch counter path. |
| `00:E8C0` | `AD E9` | `00` | `00:E9AD` | `00:E8BF` | Fetch a byte row count. |
| `00:E8EE` | `5F 81` | `00` | `00:815F` | `00:E8ED` | Suspend for one scan on a closed gate or unchanged row. |
| `00:E934` | `5F 81` | `00` | `00:815F` | `00:E933` | Yield once for each submitted row. |
| `00:E944` | `5F 81` | `00` | `00:815F` | `00:E943` | Optional final suspension. |
| `00:E947` | `FE E6` | `00` | `00:E6FE` | `00:E946` | Return to the stream. |
| `00:E94D` | `5F 81` | `00` | `00:815F` | `00:E94C` | First suspend once. |
| `00:E950` | `FE E9` | `00` | `00:E9FE` | `00:E94F` | Determine whether to skip the requested duration. |
| `00:E955` | `AD E9` | `00` | `00:E9AD` | `00:E954` | Active input still consumes the operand. |
| `00:E95A` | `AD E9` | `00` | `00:E9AD` | `00:E959` | Read delay, including a possible zero. |
| `00:E95D` | `6B 81` | `00` | `00:816B` | `00:E95C` | Zero becomes 256 ordinary scheduler admissions through predecrement. |
| `00:E969` | `FE E6` | `00` | `00:E6FE` | `00:E968` | Resume the stream. |
| `00:E96C` | `AD E9` | `00` | `00:E9AD` | `00:E96B` | Read one byte. |
| `00:E971` | `FE E6` | `00` | `00:E6FE` | `00:E970` | Zero here bypasses suspension at $E785. |
| `00:E974` | `AD E9` | `00` | `00:E9AD` | `00:E973` | Fetch the low byte. |
| `00:E979` | `AD E9` | `00` | `00:E9AD` | `00:E978` | Fetch the high byte. |
| `00:E990` | `FE E6` | `00` | `00:E6FE` | `00:E98F` | Continue decoding. |
| `00:E996` | `5F 81` | `00` | `00:815F` | `00:E995` | Yield once after incrementing. |
| `00:E999` | `FE E6` | `00` | `00:E6FE` | `00:E998` | Continue decoding. |
| `00:E99C` | `AD E9` | `00` | `00:E9AD` | `00:E99B` | Read its new value. |
| `00:E9A2` | `5F 81` | `00` | `00:815F` | `00:E9A1` | Yield once after storing. |
| `00:E9A5` | `FE E6` | `00` | `00:E6FE` | `00:E9A4` | Continue decoding. |
| `00:E9A8` | `AD E9` | `00` | `00:E9AD` | `00:E9A7` | Read one byte. |
| `00:E9AB` | `08 E7` | `00` | `00:E708` | `00:E9AA` | Enter the ordinary writer even when bit 7 is set. |
| `00:8129` | `F8 80` | `00` | `00:80F8` | `00:8128` | Return to the scheduler poll. |
| `02:E604` | `0C E6` | `02` | `02:E60C` | `02:E601` | Bank $02 word at byte offset $00. Open. |
| `02:E606` | `38 E6` | `02` | `02:E638` | `02:E601` | Bank $02 word at byte offset $02. Wait for task completion. |
| `02:E608` | `42 E6` | `02` | `02:E642` | `02:E601` | Bank $02 word at byte offset $04. Close or continue. |
| `02:E60A` | `B6 E6` | `02` | `02:E6B6` | `02:E601` | Bank $02 word at byte offset $06. Final cleanup. |
| `02:E62D` | `07 EA 00` | encoded | `00:EA07` | `02:E62C` | Use the message selector byte at window +$06, with D preserved by the request. |
| `02:E635` | `E0 E6` | `02` | `02:E6E0` | `02:E634` | Update the window using the same direct page. |
| `00:A4F3` | `FB A4` | `00` | `00:A4FB` | `00:A4F0` | Bank $00 word at byte offset $00. Initial wait. |
| `00:A4F5` | `08 A5` | `00` | `00:A508` | `00:A4F0` | Bank $00 word at byte offset $02. Wait for bit 2. |
| `00:A4F7` | `1C A5` | `00` | `00:A51C` | `00:A4F0` | Bank $00 word at byte offset $04. Timed request. |
| `00:A4F9` | `33 A5` | `00` | `00:A533` | `00:A4F0` | Bank $00 word at byte offset $06. Poll the task. |
| `00:A514` | `79 F9 15` | encoded | `15:F979` | `00:A513` | Run the route helper before selecting phase four. |
| `00:A523` | `07 EA 00` | encoded | `00:EA07` | `00:A522` | Request directory index $21 with flag 6 set. |
| `00:A543` | `EF 84` | `00` | `00:84EF` | `00:A542` | Issue the next transition request. |
| `00:A546` | `19 86` | `00` | `00:8619` | `00:A545` | Enter the brightness descent service. |
| `00:BFFD` | `05 C0` | `00` | `00:C005` | `00:BFFA` | Bank $00 word at byte offset $00. Submit once. |
| `00:BFFF` | `2D C0` | `00` | `00:C02D` | `00:BFFA` | Bank $00 word at byte offset $02. First half-cycle. |
| `00:C001` | `3D C0` | `00` | `00:C03D` | `00:BFFA` | Bank $00 word at byte offset $04. Second half-cycle. |
| `00:C003` | `5F C0` | `00` | `00:C05F` | `00:BFFA` | Bank $00 word at byte offset $06. Subsequent countdown. |
| `00:C012` | `07 EA 00` | encoded | `00:EA07` | `00:C011` | Request $A3. Index $23 skips the optional setup through bit 7. |
| `00:C058` | `EF 84` | `00` | `00:84EF` | `00:C057` | Request the next transition. |
| `00:AADB` | `07 EA 00` | encoded | `00:EA07` | `00:AADA` | $C2 selects word 2 with both flags and then enters phase four. |
| `00:AB7C` | `07 EA 00` | encoded | `00:EA07` | `00:AB7B` | Submit the computed value. Restore D to $0D18 afterward. |
| `00:AB97` | `FF AC` | `00` | `00:ACFF` | `00:AB96` | Continue the scene. |
| `02:D5A8` | `07 EA 00` | encoded | `00:EA07` | `02:D5A7` | Selector $95 after advancing the state twice. |
| `08:AB5B` | `07 EA 00` | encoded | `00:EA07` | `08:AB5A` | Request selector $E0. |
| `08:AB66` | `5A C6` | `08` | `08:C65A` | `08:AB65` | Continue through the local selector service. |
| `2A:B1F6` | `FE B1` | `2A` | `2A:B1FE` | `2A:B1F1` | Bank $2A word at byte offset $00. Initialize selection. |
| `2A:B1F8` | `09 B2` | `2A` | `2A:B209` | `2A:B1F1` | Bank $2A word at byte offset $02. Detect change. |
| `2A:B1FA` | `21 B2` | `2A` | `2A:B221` | `2A:B1F1` | Bank $2A word at byte offset $04. Update counter. |
| `2A:B1FC` | `39 B2` | `2A` | `2A:B239` | `2A:B1F1` | Bank $2A word at byte offset $06. Inspect selection. |
| `2A:B215` | `07 EA 00` | encoded | `00:EA07` | `2A:B214` | $E3 shares the $A3 stream. Its bit 6 additionally selects attribute bit 5. |
| `2A:B22C` | `65 86 00` | encoded | `00:8665` | `2A:B22B` | Submit with D zero. |
| `2A:B266` | `07 EA 00` | encoded | `00:EA07` | `2A:B265` | Add $23 and set both flags. The $FF case becomes $EC. |
| `2A:B256` | `15 99` | `06` | `06:9915` | `2A:B255` | Absolute selection table under the normal data bank $06. |
| `2A:B271` | `07 EA 00` | encoded | `00:EA07` | `2A:B270` | The entry has no local task-state guard. |
| `02:E7CC` | `97 DA 00` | encoded | `00:DA97` | `02:E7CB` | Allocate a $20-byte type 1 record. Return M8/X16. |
| `80:F6A7` | `A9 F7` | `80` | `80:F7A9` | `80:D01C` | Type 1 ID $2A. Bank $80 mirrors $00 here. |
| `80:F7AA` | `0F E5 02` | encoded | `02:E50F` | `80:F7A9` | Call with D at the window record. |
| `02:E514` | `FF E5` | `02` | `02:E5FF` | `02:E513` | Nonzero main phase enters the active table. |
| `02:E51B` | `21 E5` | `02` | `02:E521` | `02:E518` | Bank $02 word at byte offset $00. Wait for setup. |
| `02:E51D` | `31 E5` | `02` | `02:E531` | `02:E518` | Bank $02 word at byte offset $02. Wait before backup. |
| `02:E51F` | `52 E5` | `02` | `02:E552` | `02:E518` | Bank $02 word at byte offset $04. Prepare extents. |
| `02:E5CE` | `13 E8` | `02` | `02:E813` | `02:E5CD` | Test the two continuation cases. |
| `02:E643` | `13 E8` | `02` | `02:E813` | `02:E642` | Retest the stage and checkpoint. |
| `02:E6B3` | `E0 E6` | `02` | `02:E6E0` | `02:E6B2` | Refresh the current extents. |
| `27:D804` | `61 DA` | `27` | `27:DA61` | `00:E6D6` | Directory index $02. The worker supplies data bank $27 during the indirect read. |
| `27:D816` | `14 DB` | `27` | `27:DB14` | `00:E6D6` | Directory index $0B. The worker supplies data bank $27 during the indirect read. |
| `27:D818` | `E4 DB` | `27` | `27:DBE4` | `00:E6D6` | Directory index $0C. The worker supplies data bank $27 during the indirect read. |
| `27:D81A` | `D9 DC` | `27` | `27:DCD9` | `00:E6D6` | Directory index $0D. The worker supplies data bank $27 during the indirect read. |
| `27:D81C` | `9D DD` | `27` | `27:DD9D` | `00:E6D6` | Directory index $0E. The worker supplies data bank $27 during the indirect read. |
| `27:D82A` | `A6 E4` | `27` | `27:E4A6` | `00:E6D6` | Directory index $15. The worker supplies data bank $27 during the indirect read. |
| `27:D832` | `DD E6` | `27` | `27:E6DD` | `00:E6D6` | Directory index $19. The worker supplies data bank $27 during the indirect read. |
| `27:D840` | `3F E9` | `27` | `27:E93F` | `00:E6D6` | Directory index $20. The worker supplies data bank $27 during the indirect read. |
| `27:D842` | `8F F1` | `27` | `27:F18F` | `00:E6D6` | Directory index $21. The worker supplies data bank $27 during the indirect read. |
| `27:D846` | `BD F3` | `27` | `27:F3BD` | `00:E6D6` | Directory index $23. The worker supplies data bank $27 during the indirect read. |
| `27:D858` | `56 F5` | `27` | `27:F556` | `00:E6D6` | Directory index $2C. The worker supplies data bank $27 during the indirect read. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:EA07

Submit one selector to the fixed task slot and reset its defaults.

```asm
; Source    M   X   Instruction       Interpretation
00:EA07   8   8   PHX               ; Save X and Y at the incoming index width. The sampled callers use byte indexes.
00:EA08   8   8   PHY
00:EA09   8   8   PHP               ; Save caller status before changing widths.
00:EA0A   8   8   PHD               ; Caller D can identify a different record. Save it before using the scheduler page.
00:EA0B   8   8   SEP #$30
00:EA0D   8   8   STA $1F46         ; Store only low A. The worker later separates flags and a six-bit table index.
00:EA10   8   8   STZ $1F49         ; Clear the secondary emission control.
00:EA13   8   8   STZ $1F4B         ; Clear a caller-overridable byte.
00:EA16   8   8   LDA #$01
00:EA18   8   8   STA $1F47         ; Initial per-item limit is one.
00:EA1B   8   8   LDA #$02
00:EA1D   8   8   STA $1F48         ; Initial mode is two.
00:EA20   8   8   REP #$20
00:EA22  16   8   LDA #$0000
00:EA25  16   8   TCD               ; Set D to zero for task registration.
00:EA26  16   8   LDX #$30          ; X is a byte displacement, three records of $10 bytes.
00:EA28  16   8   STX $0060         ; The provisional $30 is transient. The word store in $81A8 overwrites this byte.
00:EA2B  16   8   LDA #$E6B3        ; Load a near task entry in bank $00.
00:EA2E  16   8   JSR $81A0         ; Install that address at $0062 and write $0101 at $0060. No availability test.
00:EA31  16   8   PLD               ; Restore the caller's direct page before its next record access.
00:EA32  16   8   PLP               ; Restore carry and the original register widths. The next pulls change N and Z.
```

### 00:EA33

Finish the long request and return directly to the issuing controller.

```asm
; Source    M   X   Instruction       Interpretation
00:EA33   8   8   PLY               ; Restore Y at caller width.
00:EA34   8   8   PLX               ; Final N and Z reflect restored X. The saved carry does not report success.
00:EA35   8   8   RTL               ; A retains $0101 from registration, visible as $01 in byte mode.
```

### 00:81A0

Common task registration, A16 and X8 on this call.

```asm
; Source    M   X   Instruction       Interpretation
00:81A0  16   8   PHP
00:81A1  16   8   REP #$20
00:81A3  16   8   STA $32,X         ; Write the entry word at record offset two.
00:81A5  16   8   LDA #$0101
00:81A8  16   8   STA $30,X         ; Write state one and delay one as a little-endian word. No other record fields are initialized here.
00:81AA  16   8   PLP               ; Restore the registration caller's M16 and X8.
```

### 00:81AB

Registration return.

```asm
; Source    M   X   Instruction       Interpretation
00:81AB  16   8   RTS               ; Resume at $00:EA31.
```

### 00:E6B3

Fresh task initialization and first control-byte test.

```asm
; Source    M   X   Instruction       Interpretation
00:E6B3   8   8   SEP #$30
00:E6B5   8   8   JSR $E9F1         ; Yield until the unsigned setup gate is below $40.
00:E6B8   8   8   LDA $1F46
00:E6BB   8   8   BMI $00:E6C2      ; Bit 7 set skips the setup request.
00:E6BD   8   8   LDY #$0E
00:E6BF   8   8   JSR $8713         ; Submit setup entry at byte offset $0E.
00:E6C2   8   8   JSR $815F         ; Always suspend once before applying the sequence, including when bit 7 was set.
00:E6C5   8   8   LDA #$04
00:E6C7   8   8   TSB $C1           ; Set bit 2 in the global control shadow.
00:E6C9   8   8   LDA #$0A
00:E6CB   8   8   STA $CE
00:E6CD   8   8   LDA $1F46         ; Reread the selector after suspension.
00:E6D0   8   8   AND #$3F          ; Low six bits select one of 64 word positions. Neither flag selects another pointer.
00:E6D2   8   8   ASL A
00:E6D3   8   8   TAX
00:E6D4   8   8   REP #$20
00:E6D6  16   8   LDA $27D800,X     ; Long indexed read at $27:D800 + 2 * (selector & $3F).
00:E6DA  16   8   STA $68           ; Store the bank-$27 base word at +8 within task slot three.
00:E6DC  16   8   STZ $6C           ; Clear the two-byte item index.
00:E6DE  16   8   STZ $6E           ; Clear both attribute and delay.
00:E6E0  16   8   LDA $1F75
00:E6E3  16   8   BNE $00:E6EC      ; A nonzero word at $1F75 preserves three existing words.
00:E6E5  16   8   STZ $BD
00:E6E7  16   8   STZ $BF
00:E6E9  16   8   STZ $1F4C
00:E6EC  16   8   SEP #$20
00:E6EE   8   8   STZ $1F50
00:E6F1   8   8   STZ $1F51
00:E6F4   8   8   INC $6F           ; Initial delay one. Y starts at zero.
00:E6F6   8   8   LDY #$00
00:E6F8   8   8   LDA $1F47
00:E6FB   8   8   STA $1F4A         ; Initialize the batch counter from its reset value.
00:E6FE   8   8   JSR $E9AD         ; Read one byte and advance the eight-bit cursor.
00:E701   8   8   BIT #$80
00:E703   8   8   BEQ $00:E708      ; Codes below $80 enqueue an ordinary item.
00:E705   8   8   JMP $E7C6         ; Bit 7 set enters command decoding.
```

### 00:E708

Queue the ordinary item and optionally a secondary entry.

```asm
; Source    M   X   Instruction       Interpretation
00:E708   8   8   LDX $A5
00:E70A   8   8   STA $0604,X       ; Store the low payload byte alongside the current attribute.
00:E70D   8   8   LDA $6E
00:E70F   8   8   STA $0605,X
00:E712   8   8   LDA #$80
00:E714   8   8   STA $0600,X       ; Header $80.
00:E717   8   8   REP #$21
00:E719  16   8   LDA $6A
00:E71B  16   8   ADC $6C
00:E71D  16   8   CLC
00:E71E  16   8   ADC #$0020
00:E721  16   8   AND #$07FF
00:E724  16   8   ORA #$0800
00:E727  16   8   STA $0601,X       ; Word destination = $0800 | ((base + index + $20) & $07FF).
00:E72A  16   8   INC $6C           ; Only this primary entry advances the index.
00:E72C  16   8   SEP #$20
00:E72E   8   8   LDA #$02
00:E730   8   8   STA $0603,X       ; Payload length two.
00:E733   8   8   TXA
00:E734   8   8   CLC
00:E735   8   8   ADC #$06
00:E737   8   8   STA $A5           ; Move the byte cursor past this six-byte record.
00:E739   8   8   LDA $1F49
00:E73C   8   8   BEQ $00:E776      ; Default zero omits the secondary entry.
00:E73E   8   8   LDX $A5
00:E740   8   8   LDA $05FE,X       ; Read the preceding payload byte using the advanced cursor.
00:E743   8   8   CMP #$20
00:E745   8   8   BEQ $00:E776      ; The $20 code also suppresses secondary output.
00:E747   8   8   LDA #$2B
00:E749   8   8   STA $0604,X
00:E74C   8   8   LDA $6E
00:E74E   8   8   STA $0605,X
00:E751   8   8   LDA #$80
00:E753   8   8   STA $0600,X
00:E756   8   8   REP #$21
00:E758  16   8   LDA $6A
00:E75A  16   8   ADC $6C
00:E75C  16   8   CLC
00:E75D  16   8   ADC #$0020
00:E760  16   8   AND #$07FF
00:E763  16   8   ORA #$0800
00:E766  16   8   STA $0601,X       ; Target the next item position without incrementing its index a second time.
00:E769  16   8   SEP #$20
00:E76B   8   8   LDA #$02
00:E76D   8   8   STA $0603,X
00:E770   8   8   TXA
00:E771   8   8   CLC
00:E772   8   8   ADC #$06
00:E774   8   8   STA $A5
00:E776   8   8   LDA $1F4A
00:E779   8   8   BMI $00:E783      ; A negative batch counter ends the batch immediately.
00:E77B   8   8   DEC $1F4A
00:E77E   8   8   BEQ $00:E783      ; Otherwise decrement. Zero after decrement ends the batch.
```

### 00:E780

More items remain.

```asm
; Source    M   X   Instruction       Interpretation
00:E780   8   8   JMP $E6FE         ; Continue fetching without a scheduler yield.
```

### 00:E783

Decide whether to suspend.

```asm
; Source    M   X   Instruction       Interpretation
00:E783   8   8   LDX $6F
00:E785   8   8   BEQ $00:E7B4      ; Delay zero skips the entire wait, including input reduction.
00:E787   8   8   CPX #$01
00:E789   8   8   BEQ $00:E7A7      ; Delay one bypasses the auxiliary request.
00:E78B   8   8   LDA $1FB2
00:E78E   8   8   BNE $00:E7A7      ; The inhibit byte also bypasses that request.
00:E790   8   8   PHY
00:E791   8   8   LDA $1F49
00:E794   8   8   BEQ $00:E7A1      ; Zero uses the fixed request.
00:E796   8   8   JSL $08CB42       ; Choose a control value in 1..4 when secondary output is enabled.
00:E79A   8   8   AND #$03
00:E79C   8   8   CLC
00:E79D   8   8   ADC #$01
00:E79F   8   8   BRA $00:E7A3
```

### 00:E7A1

Auxiliary request and input-shortened suspension.

```asm
; Source    M   X   Instruction       Interpretation
00:E7A1   8   8   LDA #$1E
00:E7A3   8   8   JSR $8507         ; Submit the auxiliary request, preserving the stream index around this path.
00:E7A6   8   8   PLY
00:E7A7   8   8   LDX $6F
00:E7A9   8   8   JSR $E9FE         ; Test the upper nibble of either input byte.
00:E7AC   8   8   BEQ $00:E7B0      ; Keep the configured delay if both high nibbles were clear.
00:E7AE   8   8   LDX #$01          ; Otherwise shorten the nonzero delay to one.
00:E7B0   8   8   TXA
00:E7B1   8   8   JSR $816B         ; Suspend for the selected delay, saving both indexes.
```

### 00:E7B4

Reload the next batch after a wait or a zero-delay bypass.

```asm
; Source    M   X   Instruction       Interpretation
00:E7B4   8   8   LDX $1F47
00:E7B7   8   8   LDA $0A0F
00:E7BA   8   8   BIT #$10
00:E7BC   8   8   BEQ $00:E7C0      ; Absent bit 4 use $1F47.
00:E7BE   8   8   LDX #$08          ; Bit 4 of $0A0F overrides the next batch to eight.
00:E7C0   8   8   STX $1F4A
00:E7C3   8   8   JMP $E6FE         ; Return to the fetch loop.
```

### 00:E7C6

Split command class and subcommand.

```asm
; Source    M   X   Instruction       Interpretation
00:E7C6   8   8   BIT #$40
00:E7C8   8   8   BNE $00:E7EB      ; Bits 7 and 6 both set select the attribute update.
00:E7CA   8   8   AND #$0F          ; Otherwise double the low nibble for a near word in bank zero.
00:E7CC   8   8   ASL A
00:E7CD   8   8   TAX
00:E7CE   8   8   JMP ($E7D1,X)     ; Only thirteen contiguous words are established before the next code block.
```

### 00:E7EB

Attribute update takes two independent bitfields.

```asm
; Source    M   X   Instruction       Interpretation
00:E7EB   8   8   AND #$0F
00:E7ED   8   8   ASL A
00:E7EE   8   8   ASL A
00:E7EF   8   8   AND #$1C
00:E7F1   8   8   STA $6E           ; Set attribute bits 2..4 from the low three command bits.
00:E7F3   8   8   LDA $1F46
00:E7F6   8   8   AND #$40
00:E7F8   8   8   LSR A
00:E7F9   8   8   TSB $6E           ; Set attribute bit 5 from request bit 6.
00:E7FB   8   8   JMP $E6FE         ; This consumes no batch count.
```

### 00:E9AD

Read one command or operand from a fixed bank.

```asm
; Source    M   X   Instruction       Interpretation
00:E9AD   8   8   PEA $0627         ; Push $06 then $27. The helper does not preserve an arbitrary incoming DBR.
00:E9B0   8   8   PLB
00:E9B1   8   8   LDA ($68),Y       ; Read DBR $27 at the word in $68 plus unsigned Y.
00:E9B3   8   8   INY               ; Y wraps as a byte unless another command rebases the pointer.
00:E9B4   8   8   PLB               ; Return with DBR $06. The caller explicitly tests A.
00:E9B5   8   8   RTS
```

### 00:E9F1

Poll the setup gate with a scheduler yield.

```asm
; Source    M   X   Instruction       Interpretation
00:E9F1   8   8   LDA $1F38
00:E9F4   8   8   CMP #$40
00:E9F6   8   8   BCC $00:E9FD      ; Values $00..$3F return.
00:E9F8   8   8   JSR $815F         ; Otherwise suspend once before the next check.
00:E9FB   8   8   BRA $00:E9F1
```

### 00:E9FD

Setup gate passed.

```asm
; Source    M   X   Instruction       Interpretation
00:E9FD   8   8   RTS               ; Return to the bit-7 test.
```

### 00:E9FE

Input reduction test.

```asm
; Source    M   X   Instruction       Interpretation
00:E9FE   8   8   LDA $0A0E
00:EA01   8   8   ORA $0A0F
00:EA04   8   8   AND #$F0          ; Z set if neither upper nibble is active. No carry change.
00:EA06   8   8   RTS
```

### 00:E7FE

0. Advance by one row and rebase the byte cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:E7FE   8   8   REP #$21
00:E800  16   8   LDA $6A
00:E802  16   8   ADC #$0020
00:E805  16   8   AND #$07FF
00:E808  16   8   ORA #$0800
00:E80B  16   8   STA $6A           ; Normalize the next base into $0800..$0FFF.
00:E80D  16   8   STZ $6C           ; Clear the column word.
00:E80F  16   8   TYA
00:E810  16   8   ADC $68           ; Add unsigned Y to the stream base. The earlier addition of $20 supplies carry, clear for normalized bases.
00:E812  16   8   STA $68
00:E814  16   8   SEP #$20
00:E816   8   8   LDY #$00          ; Restart Y at zero to make the next segment independently addressable.
00:E818   8   8   JMP $E6FE         ; Continue decoding.
```

### 00:E81B

1. Suspend once before testing input.

```asm
; Source    M   X   Instruction       Interpretation
00:E81B   8   8   INC $1F51         ; Increment the wait indicator.
00:E81E   8   8   JSR $815F         ; Suspend even if input is already active.
00:E821   8   8   JSR $E9FE         ; Read the union of upper input nibbles.
00:E824   8   8   BNE $00:E83A      ; Any accepted bit exits the wait.
00:E826   8   8   LDA $09CC
00:E829   8   8   AND #$10
00:E82B   8   8   BEQ $00:E832      ; Use the global phase bit to alternate a single record.
00:E82D   8   8   JSR $E9BC         ; Write the set-phase entry.
00:E830   8   8   BRA $00:E835
```

### 00:E832

Keep waiting.

```asm
; Source    M   X   Instruction       Interpretation
00:E832   8   8   JSR $E9B6         ; Write the other phase.
00:E835   8   8   JSR $815F         ; Yield before polling again.
00:E838   8   8   BRA $00:E821
```

### 00:E83A

Finish the input wait.

```asm
; Source    M   X   Instruction       Interpretation
00:E83A   8   8   STZ $1F51         ; Clear the wait indicator.
00:E83D   8   8   JSR $E9B6         ; Leave the clear-phase entry in the queue.
00:E840   8   8   JMP $E6FE         ; Resume the stream in this admission.
```

### 00:E843

2. Complete the request.

```asm
; Source    M   X   Instruction       Interpretation
00:E843   8   8   STZ $0060         ; Explicitly clear slot-three state. This is what the waiting callers poll.
00:E846   8   8   STZ $1F50         ; Clear the progress signal.
00:E849   8   8   LDA #$01
00:E84B   8   8   STA $1F51         ; Leave the wait indicator at one even after termination.
00:E84E   8   8   JMP $8157         ; End the active task and continue the scheduler, without returning through $EA07.
```

### 00:E851

3. Advance the item index.

```asm
; Source    M   X   Instruction       Interpretation
00:E851   8   8   LDA #$00
00:E853   8   8   XBA               ; Zero hidden B before loading the unsigned operand.
00:E854   8   8   JSR $E9AD         ; Consume the step.
00:E857   8   8   REP #$21
00:E859  16   8   ADC $6C
00:E85B  16   8   STA $6C           ; Save the 16-bit sum.
00:E85D  16   8   SEP #$20
00:E85F   8   8   JMP $E6FE         ; No ordinary output or delay.
```

### 00:E862

4. Choose the first paired-record variant.

```asm
; Source    M   X   Instruction       Interpretation
00:E862   8   8   LDA #$49
00:E864   8   8   STA $00           ; Save one fixed control byte and join the common pair writer.
00:E866   8   8   BRA $00:E86C
```

### 00:E868

5. Second variant and common paired-record writer.

```asm
; Source    M   X   Instruction       Interpretation
00:E868   8   8   LDA #$47
00:E86A   8   8   STA $00
00:E86C   8   8   LDX $A5           ; Both variants use this queue cursor.
00:E86E   8   8   LDA #$81
00:E870   8   8   STA $0600,X       ; Write two headers six bytes apart.
00:E873   8   8   STA $0606,X
00:E876   8   8   REP #$21
00:E878  16   8   LDA $6A
00:E87A  16   8   ADC $6C
00:E87C  16   8   AND #$07FF
00:E87F  16   8   ORA #$0800
00:E882  16   8   STA $0601,X       ; First destination uses current base plus index.
00:E885  16   8   CLC
00:E886  16   8   ADC #$0020
00:E889  16   8   AND #$07FF
00:E88C  16   8   ORA #$0800
00:E88F  16   8   STA $0607,X       ; Second destination is one row later.
00:E892  16   8   INC $6C           ; Increment the column once for both.
00:E894  16   8   SEP #$20
00:E896   8   8   LDA #$02
00:E898   8   8   STA $0603,X
00:E89B   8   8   STA $0609,X
00:E89E   8   8   LDA $00
00:E8A0   8   8   STA $0604,X
00:E8A3   8   8   LDA $6E
00:E8A5   8   8   STA $0605,X
00:E8A8   8   8   JSR $E9AD         ; Fetch the second low byte from the stream.
00:E8AB   8   8   STA $060A,X
00:E8AE   8   8   LDA $6E
00:E8B0   8   8   STA $060B,X
00:E8B3   8   8   TXA
00:E8B4   8   8   CLC
00:E8B5   8   8   ADC #$0C
00:E8B7   8   8   STA $A5           ; Commit twelve bytes as one pair.
00:E8B9   8   8   JMP $E6FE         ; Skip the ordinary batch counter path.
```

### 00:E8BC

6. Scroll until the next aligned row changes.

```asm
; Source    M   X   Instruction       Interpretation
00:E8BC   8   8   INC $1F51
00:E8BF   8   8   JSR $E9AD         ; Fetch a byte row count.
00:E8C2   8   8   STA $1F4E
00:E8C5   8   8   REP #$21          ; First entry has byte A. The retry from $E8F0 has word A. Both clear carry and use M16.
00:E8C7  16   8   LDX $1F4B         ; X remains byte-sized, so the gate is one byte.
00:E8CA  16   8   BEQ $00:E8D4      ; Gate zero allows every visit.
00:E8CC  16   8   LDA $09CC
00:E8CF  16   8   AND #$0007
00:E8D2  16   8   BNE $00:E8ED      ; A nonzero gate defers updates while the low three bits of $09CC are nonzero.
00:E8D4  16   8   LDA $1F48
00:E8D7  16   8   AND #$00FF        ; Keep only the one-byte scroll rate.
00:E8DA  16   8   ADC $BF
00:E8DC  16   8   STA $BF           ; Advance the scroll word, even when the next comparison has not crossed a row.
00:E8DE  16   8   AND #$FFF8
00:E8E1  16   8   STA $00
00:E8E3  16   8   LDA $1F4C
00:E8E6  16   8   AND #$FFF8
00:E8E9  16   8   CMP $00
00:E8EB  16   8   BNE $00:E8F2      ; Compare eight-aligned positions, using the stored previous crossing as reference.
00:E8ED  16   8   JSR $815F         ; Suspend for one scan on a closed gate or unchanged row.
00:E8F0  16   8   BRA $00:E8C5
```

### 00:E8F2

Crossed one row. Queue a clear, then count completed crossings.

```asm
; Source    M   X   Instruction       Interpretation
00:E8F2  16   8   LDA $BF
00:E8F4  16   8   STA $1F4C         ; Save the exact unrounded scroll word.
00:E8F7  16   8   LDX $A5
00:E8F9  16   8   CLC
00:E8FA  16   8   ADC #$00E0
00:E8FD  16   8   AND #$FFF8
00:E900  16   8   ASL A
00:E901  16   8   ASL A
00:E902  16   8   AND #$07FF
00:E905  16   8   ORA #$0800
00:E908  16   8   STA $0601,X       ; Destination = $0800 | ((((scroll + $E0) & $FFF8) << 2) & $07FF).
00:E90B  16   8   SEP #$20
00:E90D   8   8   LDA #$80
00:E90F   8   8   STA $0600,X
00:E912   8   8   LDA #$40
00:E914   8   8   STA $0603,X       ; Payload length $40.
00:E917   8   8   PHX
00:E918   8   8   REP #$20
00:E91A  16   8   LDA #$0020
00:E91D  16   8   STA $04           ; Set a word loop counter of 32.
00:E91F  16   8   LDA #$0000
00:E922  16   8   STA $0604,X
00:E925  16   8   INX
00:E926  16   8   INX
00:E927  16   8   DEC $04
00:E929  16   8   BNE $00:E91F      ; Clear one full row of words.
00:E92B  16   8   SEP #$20
00:E92D   8   8   PLA               ; Recover the original byte X in A.
00:E92E   8   8   CLC
00:E92F   8   8   ADC #$44
00:E931   8   8   STA $A5           ; Advance by four header bytes plus 64 payload bytes.
00:E933   8   8   JSR $815F         ; Yield once for each submitted row.
00:E936   8   8   DEC $1F4E
00:E939   8   8   BNE $00:E8C5      ; Retry until the byte count becomes zero. An initial zero needs 256 crossings.
00:E93B   8   8   STZ $1F51
00:E93E   8   8   LDA $1FB2
00:E941   8   8   BNE $00:E946      ; A nonzero inhibit byte skips the extra suspension.
00:E943   8   8   JSR $815F         ; Optional final suspension.
00:E946   8   8   JMP $E6FE         ; Return to the stream.
```

### 00:E949

7. Read a wait operand on either branch.

```asm
; Source    M   X   Instruction       Interpretation
00:E949   8   8   INC $1F51
00:E94C   8   8   JSR $815F         ; First suspend once.
00:E94F   8   8   JSR $E9FE         ; Determine whether to skip the requested duration.
00:E952   8   8   BEQ $00:E959      ; No upper input bits means wait for the operand's duration.
00:E954   8   8   JSR $E9AD         ; Active input still consumes the operand.
00:E957   8   8   BRA $00:E95F
```

### 00:E959

Timed wait and common reload.

```asm
; Source    M   X   Instruction       Interpretation
00:E959   8   8   JSR $E9AD         ; Read delay, including a possible zero.
00:E95C   8   8   JSR $816B         ; Zero becomes 256 ordinary scheduler admissions through predecrement.
00:E95F   8   8   STZ $1F51         ; Clear the wait indicator on either path.
00:E962   8   8   LDA $1F47
00:E965   8   8   STA $1F4A         ; Reload the default batch size directly.
00:E968   8   8   JMP $E6FE         ; Resume the stream.
```

### 00:E96B

8. Replace item delay.

```asm
; Source    M   X   Instruction       Interpretation
00:E96B   8   8   JSR $E9AD         ; Read one byte.
00:E96E   8   8   STA $6F
00:E970   8   8   JMP $E6FE         ; Zero here bypasses suspension at $E785.
```

### 00:E973

9. Construct a new base from the stream and current scroll.

```asm
; Source    M   X   Instruction       Interpretation
00:E973   8   8   JSR $E9AD         ; Fetch the low byte.
00:E976   8   8   STA $6A
00:E978   8   8   JSR $E9AD         ; Fetch the high byte.
00:E97B   8   8   STA $6B
00:E97D   8   8   REP #$20
00:E97F  16   8   LDA $BF
00:E981  16   8   AND #$01F8
00:E984  16   8   ASL A
00:E985  16   8   ASL A
00:E986  16   8   CLC
00:E987  16   8   ADC $6A           ; Add four times (scroll & $01F8).
00:E989  16   8   STA $6A
00:E98B  16   8   STZ $6C           ; Restart the item index.
00:E98D  16   8   SEP #$20
00:E98F   8   8   JMP $E6FE         ; Continue decoding.
```

### 00:E992

$A. Increment the progress byte.

```asm
; Source    M   X   Instruction       Interpretation
00:E992   8   8   INC $1F50
00:E995   8   8   JSR $815F         ; Yield once after incrementing.
00:E998   8   8   JMP $E6FE         ; Continue decoding.
```

### 00:E99B

$B. Set the progress byte.

```asm
; Source    M   X   Instruction       Interpretation
00:E99B   8   8   JSR $E9AD         ; Read its new value.
00:E99E   8   8   STA $1F50
00:E9A1   8   8   JSR $815F         ; Yield once after storing.
00:E9A4   8   8   JMP $E6FE         ; Continue decoding.
```

### 00:E9A7

$C. Treat a byte literally.

```asm
; Source    M   X   Instruction       Interpretation
00:E9A7   8   8   JSR $E9AD         ; Read one byte.
00:E9AA   8   8   JMP $E708         ; Enter the ordinary writer even when bit 7 is set.
```

### 00:E9B6

Wait helper with zero low byte.

```asm
; Source    M   X   Instruction       Interpretation
00:E9B6   8   8   LDA #$00
00:E9B8   8   8   STA $00
00:E9BA   8   8   BRA $00:E9C0      ; Join the single-record writer.
```

### 00:E9BC

Alternate wait phase and shared writer.

```asm
; Source    M   X   Instruction       Interpretation
00:E9BC   8   8   LDA #$25
00:E9BE   8   8   STA $00
00:E9C0   8   8   LDA #$20
00:E9C2   8   8   STA $01           ; Both variants set the same high byte.
00:E9C4   8   8   LDX $A5
00:E9C6   8   8   LDA #$80
00:E9C8   8   8   STA $0600,X
00:E9CB   8   8   LDA #$02
00:E9CD   8   8   STA $0603,X
00:E9D0   8   8   REP #$21
00:E9D2  16   8   LDA $6A
00:E9D4  16   8   ADC $6C
00:E9D6  16   8   CLC
00:E9D7  16   8   ADC #$0020
00:E9DA  16   8   AND #$07FF
00:E9DD  16   8   ORA #$0800
00:E9E0  16   8   STA $0601,X       ; Use the ordinary destination calculation, leaving the index untouched.
00:E9E3  16   8   LDA $00
00:E9E5  16   8   STA $0604,X
00:E9E8  16   8   SEP #$20
00:E9EA   8   8   TXA
00:E9EB   8   8   CLC
00:E9EC   8   8   ADC #$06
00:E9EE   8   8   STA $A5           ; Advance the six-byte queue cursor.
00:E9F0   8   8   RTS
```

### 00:8108

Ordinary scanner, including task slot three.

```asm
; Source    M   X   Instruction       Interpretation
00:8108   8   8   LDX #$00
00:810A   8   8   LDA $30,X
00:810C   8   8   CMP #$01
00:810E   8   8   BEQ $00:8139      ; State one uses the fresh entry without consuming the delay.
00:8110   8   8   CMP #$02
00:8112   8   8   BNE $00:8118      ; Only state two tests a delay.
00:8114   8   8   DEC $31,X         ; Byte predecrement. Zero at entry becomes $FF.
00:8116   8   8   BEQ $00:8148      ; Resume on the decrement to zero.
00:8118   8   8   TXA
00:8119   8   8   CLC
00:811A   8   8   ADC #$10          ; Advance one $10-byte record.
00:811C   8   8   TAX
00:811D   8   8   CPX #$60
00:811F   8   8   BEQ $00:812B      ; Offset $60, distinct from state address $0060, selects the special last slot.
00:8121   8   8   CPX #$70
00:8123   8   8   BNE $00:810A
00:8125   8   8   STZ $09CE
00:8128   8   8   JMP $80F8         ; Return to the scheduler poll.
```

### 00:8139

Fresh entry uses the initial stack.

```asm
; Source    M   X   Instruction       Interpretation
00:8139   8   8   STX $A0           ; Save the current slot offset, $30 here.
00:813B   8   8   LDA #$03
00:813D   8   8   STA $30,X         ; Running state three.
00:813F   8   8   LDA $37,X
00:8141   8   8   XBA
00:8142   8   8   LDA $36,X
00:8144   8   8   TCS               ; Set S from $0066 for slot three.
00:8145   8   8   JMP ($0032,X)     ; Jump within bank $00 via the program-bank word at $0062 for this slot.
```

### 00:8148

Resume a saved task.

```asm
; Source    M   X   Instruction       Interpretation
00:8148   8   8   STX $A0
00:814A   8   8   LDA #$03
00:814C   8   8   STA $30,X         ; State three again.
00:814E   8   8   REP #$30
00:8150  16  16   LDA $34,X
00:8152  16  16   TCS               ; Install the suspended stack pointer.
00:8153  16  16   PLP               ; Restore the saved status, including index width.
```

### 00:8154

Resume with the task's index width.

```asm
; Source    M   X   Instruction       Interpretation
00:8154   8   8   PLY               ; Restore the byte stream cursor. Shown for an M8/X8 suspension. M16/X8 at $E8ED uses the same pulls.
00:8155   8   8   PLX
00:8156   8   8   RTS               ; Resume immediately after the suspension JSR.
```

### 00:8157

Common task completion.

```asm
; Source    M   X   Instruction       Interpretation
00:8157   8   8   SEP #$30
00:8159   8   8   LDX $A0
00:815B   8   8   STZ $30,X         ; Clear the running slot and skip to the next scan position.
00:815D   8   8   BRA $00:8118
```

### 00:815F

One-scan suspension.

```asm
; Source    M   X   Instruction       Interpretation
00:815F   8   8   PHX               ; Preserve both indexes. M may be 16 on the scroll retry, with X still 8.
00:8160   8   8   PHY
00:8161   8   8   PHP
00:8162   8   8   REP #$20
00:8164  16   8   SEP #$10
00:8166  16   8   LDA #$0102        ; State two, delay one.
00:8169  16   8   BRA $00:8175
```

### 00:816B

Variable suspension and shared save.

```asm
; Source    M   X   Instruction       Interpretation
00:816B   8   8   PHX
00:816C   8   8   PHY
00:816D   8   8   PHP
00:816E   8   8   SEP #$30
00:8170   8   8   XBA               ; Move the requested delay from low A into hidden B.
00:8171   8   8   LDA #$02          ; State two occupies the low byte.
00:8173   8   8   REP #$20
00:8175  16   8   LDX $A0
00:8177  16   8   STA $30,X         ; Store both bytes. One-scan suspension also reaches this path.
00:8179  16   8   TSC
00:817A  16   8   STA $34,X         ; Save S pointing below the saved flags.
00:817C  16   8   SEP #$30
00:817E   8   8   BRA $00:8118      ; Continue scanning later slots without returning to the task yet.
```

### 02:E5FF

Window state lookup.

```asm
; Source    M   X   Instruction       Interpretation
02:E5FF   8   8   LDX $02
02:E601   8   8   JMP ($E604,X)     ; Use the current +$02 as an even byte offset.
```

### 02:E60C

Open each unequal extent by one before considering submission.

```asm
; Source    M   X   Instruction       Interpretation
02:E60C   8   8   STZ $0000         ; Clear the changed-extent counter.
02:E60F   8   8   LDA $07
02:E611   8   8   CMP $1A
02:E613   8   8   BEQ $02:E61A      ; Skip width change if already at target.
02:E615   8   8   INC $0000
02:E618   8   8   INC $1A
02:E61A   8   8   LDA $08
02:E61C   8   8   CMP $1B
02:E61E   8   8   BEQ $02:E625      ; Skip height change if already at target.
02:E620   8   8   INC $0000
02:E623   8   8   INC $1B
02:E625   8   8   LDA $0000
02:E628   8   8   BNE $02:E634      ; Even a last increment delays submission until a call with no changes.
02:E62A   8   8   LDA $06
02:E62C   8   8   JSL $00EA07       ; Use the message selector byte at window +$06, with D preserved by the request.
02:E630   8   8   LDA #$02
02:E632   8   8   STA $02           ; Enter the wait state on the submitting call.
02:E634   8   8   JSR $E6E0         ; Update the window using the same direct page.
02:E637   8   8   RTL
```

### 02:E638

Poll task state, independent of the progress indicators.

```asm
; Source    M   X   Instruction       Interpretation
02:E638   8   8   LDA $0060
02:E63B   8   8   BNE $02:E641      ; Wait for actual state zero.
02:E63D   8   8   LDA #$04
02:E63F   8   8   STA $02           ; Schedule closing without running its first decrement here.
02:E641   8   8   RTL
```

### 00:A4EE

Stage $07 checkpoint route.

```asm
; Source    M   X   Instruction       Interpretation
00:A4EE   8   8   LDX $D5
00:A4F0   8   8   JMP ($A4F3,X)     ; Dispatch by the phase byte itself.
```

### 00:A508

Arm a sixty-visit delay.

```asm
; Source    M   X   Instruction       Interpretation
00:A508   8   8   LDA $0A03
00:A50B   8   8   BIT #$04
00:A50D   8   8   BEQ $00:A51B      ; Bit 2 clear leaves this phase pending.
00:A50F   8   8   LDA #$3C
00:A511   8   8   STA $E0           ; Load 60.
00:A513   8   8   JSL $15F979       ; Run the route helper before selecting phase four.
00:A517   8   8   LDA #$04
00:A519   8   8   STA $D5
00:A51B   8   8   RTS
```

### 00:A51C

Submit selector $61 on countdown zero.

```asm
; Source    M   X   Instruction       Interpretation
00:A51C   8   8   DEC $E0
00:A51E   8   8   BNE $00:A532      ; Wait on any nonzero result.
00:A520   8   8   LDA #$61
00:A522   8   8   JSL $00EA07       ; Request directory index $21 with flag 6 set.
00:A526   8   8   LDA #$01
00:A528   8   8   STA $1F48         ; Override the default scroll increment with one.
00:A52B   8   8   STA $1F4B         ; Enable the one-in-eight gate as well, before the task starts.
00:A52E   8   8   LDA #$06
00:A530   8   8   STA $D5           ; Phase six polls completion.
00:A532   8   8   RTS
```

### 00:A533

Finish only after slot three becomes idle.

```asm
; Source    M   X   Instruction       Interpretation
00:A533   8   8   LDA $0060
00:A536   8   8   BNE $00:A532      ; Nonzero branches to the previous RTS.
00:A538   8   8   LDA #$04
00:A53A   8   8   STA $D3           ; Advance the outer state.
00:A53C   8   8   STZ $D4
00:A53E   8   8   STZ $D5
00:A540   8   8   LDY #$02
00:A542   8   8   JSR $84EF         ; Issue the next transition request.
00:A545   8   8   JMP $8619         ; Enter the brightness descent service.
```

### 00:BFF8

Stage Select exit phases.

```asm
; Source    M   X   Instruction       Interpretation
00:BFF8   8   8   LDX $02
00:BFFA   8   8   JMP ($BFFD,X)     ; Use the state byte as a direct offset.
```

### 00:C005

Stage Select exit starts its own sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:C005   8   8   SEP #$30
00:C007   8   8   LDA #$02
00:C009   8   8   STA $26
00:C00B   8   8   LDA #$0E
00:C00D   8   8   STA $28
00:C00F   8   8   LDA #$A3
00:C011   8   8   JSL $00EA07       ; Request $A3. Index $23 skips the optional setup through bit 7.
00:C015   8   8   LDA #$08
00:C017   8   8   STA $27           ; Initialize eight cycles independently of task completion.
00:C019   8   8   LDA #$17
00:C01B   8   8   STA $00C1
00:C01E   8   8   STZ $00C9
00:C021   8   8   LDA #$3F
00:C023   8   8   STA $00CA
00:C026   8   8   LDA #$02
00:C028   8   8   STA $02           ; Advance to phase two.
00:C02A   8   8   STZ $03
00:C02C   8   8   RTS
```

### 00:C02D

First half-cycle.

```asm
; Source    M   X   Instruction       Interpretation
00:C02D   8   8   LDA #$1F
00:C02F   8   8   STA $00CB
00:C032   8   8   STA $00CC
00:C035   8   8   STA $00CD
00:C038   8   8   LDA #$04
00:C03A   8   8   STA $02           ; Schedule phase four.
00:C03C   8   8   RTS
```

### 00:C03D

Second half-cycle.

```asm
; Source    M   X   Instruction       Interpretation
00:C03D   8   8   STZ $00CB
00:C040   8   8   STZ $00CC
00:C043   8   8   STZ $00CD
00:C046   8   8   DEC $27
00:C048   8   8   BEQ $00:C04F      ; After eight cycles take the exit without a local $0060 poll.
00:C04A   8   8   LDA #$02
00:C04C   8   8   STA $02
00:C04E   8   8   RTS
```

### 00:C04F

Exit after the final cycle.

```asm
; Source    M   X   Instruction       Interpretation
00:C04F   8   8   STZ $00C9
00:C052   8   8   STZ $00CA
00:C055   8   8   LDY #$04
00:C057   8   8   JSR $84EF         ; Request the next transition.
00:C05A   8   8   LDA #$06
00:C05C   8   8   STA $02           ; Schedule the countdown.
00:C05E   8   8   RTS
```

### 00:AAD8

Fixed high-priority request.

```asm
; Source    M   X   Instruction       Interpretation
00:AAD8   8   8   LDA #$C2
00:AADA   8   8   JSL $00EA07       ; $C2 selects word 2 with both flags and then enters phase four.
00:AADE   8   8   LDA #$04
00:AAE0   8   8   STA $02
00:AAE2   8   8   RTS
```

### 00:AB72

Computed request temporarily using D zero.

```asm
; Source    M   X   Instruction       Interpretation
00:AB72   8   8   LDA $36
00:AB74   8   8   CLC
00:AB75   8   8   ADC #$C2          ; Add $C2 to the record's +$36 as a byte.
00:AB77   8   8   PEA $0000
00:AB7A   8   8   PLD
00:AB7B   8   8   JSL $00EA07       ; Submit the computed value. Restore D to $0D18 afterward.
00:AB7F   8   8   PEA $0D18
00:AB82   8   8   PLD
00:AB83   8   8   LDA $0A0B
00:AB86   8   8   CMP #$04
00:AB88   8   8   BEQ $00:AB8E      ; State four selects the longer timer.
00:AB8A   8   8   LDA #$3C
00:AB8C   8   8   BRA $00:AB90
```

### 00:AB8E

Common request continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:AB8E   8   8   LDA #$78
00:AB90   8   8   STA $34           ; Store 60 or 120, then select phase six.
00:AB92   8   8   LDA #$06
00:AB94   8   8   STA $02
00:AB96   8   8   JMP $ACFF         ; Continue the scene.
```

### 02:D59D

Request on local timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
02:D59D   8   8   DEC $3C
02:D59F   8   8   BNE $02:D5AB      ; Skip while the decremented byte is nonzero.
02:D5A1   8   8   INC $02
02:D5A3   8   8   INC $02
02:D5A5   8   8   LDA #$95
02:D5A7   8   8   JSL $00EA07       ; Selector $95 after advancing the state twice.
02:D5AB   8   8   RTS
```

### 08:AB58

Override only the rate.

```asm
; Source    M   X   Instruction       Interpretation
08:AB58   8   8   LDA #$E0
08:AB5A   8   8   JSL $00EA07       ; Request selector $E0.
08:AB5E   8   8   LDA #$01
08:AB60   8   8   STA $1F48         ; Set the rate to one while leaving the one-in-eight gate disabled.
08:AB63   8   8   LDA #$7B
08:AB65   8   8   JMP $C65A         ; Continue through the local selector service.
```

### 2A:B1EA

Dispatch a fixed record at $0DD8.

```asm
; Source    M   X   Instruction       Interpretation
2A:B1EA   8   8   PHD
2A:B1EB   8   8   PEA $0DD8
2A:B1EE   8   8   PLD
2A:B1EF   8   8   LDX $01
2A:B1F1   8   8   JSR ($B1F6,X)     ; Offset in +$01. The service restores D before the next record write.
2A:B1F4   8   8   PLD
2A:B1F5   8   8   RTL
```

### 2A:B1FE

Start with unequal selections.

```asm
; Source    M   X   Instruction       Interpretation
2A:B1FE   8   8   STZ $35
2A:B200   8   8   LDA #$FF
2A:B202   8   8   STA $36           ; Previous selection $FF differs from the initial zero.
2A:B204   8   8   LDA #$02
2A:B206   8   8   STA $01
2A:B208   8   8   RTS
```

### 2A:B209

Compare selection bytes.

```asm
; Source    M   X   Instruction       Interpretation
2A:B209   8   8   LDA $35
2A:B20B   8   8   CMP $36
2A:B20D   8   8   BNE $2A:B210      ; A change reaches the request.
2A:B20F   8   8   RTS
```

### 2A:B210

Initial change request.

```asm
; Source    M   X   Instruction       Interpretation
2A:B210   8   8   STA $36
2A:B212   8   8   LDA #$E3
2A:B214   8   8   JSL $00EA07       ; $E3 shares the $A3 stream. Its bit 6 additionally selects attribute bit 5.
2A:B218   8   8   LDA #$03
2A:B21A   8   8   STA $27
2A:B21C   8   8   LDA #$04
2A:B21E   8   8   STA $01           ; Continue in phase four.
2A:B220   8   8   RTS
```

### 2A:B221

Process four counter values before phase six.

```asm
; Source    M   X   Instruction       Interpretation
2A:B221   8   8   LDA $27
2A:B223   8   8   PHD
2A:B224   8   8   PEA $0000
2A:B227   8   8   PLD
2A:B228   8   8   CLC
2A:B229   8   8   ADC #$44
2A:B22B   8   8   JSL $008665       ; Submit with D zero.
2A:B22F   8   8   PLD
2A:B230   8   8   DEC $27
2A:B232   8   8   BPL $2A:B238      ; Count three down to zero, then advance.
2A:B234   8   8   LDA #$06
2A:B236   8   8   STA $01
2A:B238   8   8   RTS
```

### 2A:B239

Phase-six gates and change detection.

```asm
; Source    M   X   Instruction       Interpretation
2A:B239   8   8   LDA $1EC1
2A:B23C   8   8   BNE $2A:B26E      ; Either nonzero gate selects $E3.
2A:B23E   8   8   LDA $1E83
2A:B241   8   8   BNE $2A:B26E
2A:B243   8   8   LDX $35
2A:B245   8   8   CPX $36
2A:B247   8   8   BEQ $2A:B255      ; A stable selection permits the indexed lookup.
2A:B249   8   8   STX $36
2A:B24B   8   8   LDA #$03
2A:B24D   8   8   STA $27
2A:B24F   8   8   LDA #$04
2A:B251   8   8   STA $01
2A:B253   8   8   BRA $2A:B26E      ; A changed selection also submits $E3 after scheduling phase four.
```

### 2A:B255

Stable selection maps to a computed request.

```asm
; Source    M   X   Instruction       Interpretation
2A:B255   8   8   LDA $9915,X
2A:B258   8   8   BPL $2A:B260      ; A nonnegative mapping is used directly.
2A:B25A   8   8   CMP #$FF
2A:B25C   8   8   BNE $2A:B26E      ; Other negative entries use $E3. $FF maps to nine.
2A:B25E   8   8   LDA #$09
2A:B260   8   8   CLC
2A:B261   8   8   ADC #$23
2A:B263   8   8   ORA #$C0
2A:B265   8   8   JSL $00EA07       ; Add $23 and set both flags. The $FF case becomes $EC.
2A:B269   8   8   LDA #$02
2A:B26B   8   8   STA $01           ; Return to phase two.
2A:B26D   8   8   RTS
```

### 2A:B26E

Alternative selection request.

```asm
; Source    M   X   Instruction       Interpretation
2A:B26E   8   8   LDA #$E3
2A:B270   8   8   JSL $00EA07       ; The entry has no local task-state guard.
2A:B274   8   8   RTS
```

### 02:E7B4

Construct a window record before dispatching the selector.

```asm
; Source    M   X   Instruction       Interpretation
02:E7B4   8   8   STA $0008         ; Preserve the selector in absolute scratch.
02:E7B7   8   8   LDA #$80
02:E7B9   8   8   STA $0000
02:E7BC   8   8   LDA #$50
02:E7BE   8   8   STA $0002
02:E7C1   8   8   LDA #$58
02:E7C3   8   8   STA $0004         ; Horizontal target $58 and vertical target $30.
02:E7C6   8   8   LDA #$30
02:E7C8   8   8   STA $0006
02:E7CB   8   8   JSL $00DA97       ; Allocate a $20-byte type 1 record. Return M8/X16.
```

### 02:E7CF

A slot is required for this route, distinct from direct requests.

```asm
; Source    M   X   Instruction       Interpretation
02:E7CF   8  16   BNE $02:E80B      ; On exhaustion skip the record and lock writes.
02:E7D1   8  16   INC $0000,X
02:E7D4   8  16   LDA #$2A
02:E7D6   8  16   STA $000A,X       ; Type 1 ID $2A.
02:E7D9   8  16   STA $1F4F
02:E7DC   8  16   LDA $00C1
02:E7DF   8  16   STA $7FCD4B
02:E7E3   8  16   LDA #$04
02:E7E5   8  16   TRB $00C1
02:E7E8   8  16   LDA #$80
02:E7EA   8  16   TSB $1F3F         ; Raise bit 7 while the window is active.
02:E7ED   8  16   LDA $0000
02:E7F0   8  16   STA $0004,X
02:E7F3   8  16   LDA $0002
02:E7F6   8  16   STA $0005,X
02:E7F9   8  16   LDA $0004
02:E7FC   8  16   STA $0007,X       ; Store the horizontal extent target.
02:E7FF   8  16   LDA $0006
02:E802   8  16   STA $0008,X       ; Store the vertical extent target.
02:E805   8  16   LDA $0008
02:E808   8  16   STA $0006,X       ; Write the original selector to window +$06.
02:E80B   8  16   SEP #$10
02:E80D   8   8   LDA #$01
02:E80F   8   8   TRB $1F3F         ; Clear bit zero even after failure.
02:E812   8   8   RTL
```

### 00:DA97

Forty slots from $1818 to $1CF8.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; A zero header word returns through the shared success exit.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; $1D18 is exclusive.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return A=1 and Z clear.
00:DAB0   8  16   RTL
```

### 00:DAFF

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z. Keep X16.
00:DB01   8  16   RTL
```

### 80:D008

Ordinary type 1 scan in the $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; Install this record as D.
80:D00E  16   8   SEP #$30
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Twice ID $2A selects offset $54.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:F7A9

Window bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7A9   8   8   JSL $02E50F       ; Call with D at the window record.
80:F7AD   8   8   RTS
```

### 02:E50F

Separate setup and active phases.

```asm
; Source    M   X   Instruction       Interpretation
02:E50F   8   8   LDX $01
02:E511   8   8   BEQ $02:E516
02:E513   8   8   JMP $E5FF         ; Nonzero main phase enters the active table.
```

### 02:E516

Select an initialization step.

```asm
; Source    M   X   Instruction       Interpretation
02:E516   8   8   LDX $02
02:E518   8   8   JMP ($E51B,X)     ; Initial table uses the same +$02 byte.
```

### 02:E5CD

Select initial extents.

```asm
; Source    M   X   Instruction       Interpretation
02:E5CD   8   8   JSR $E813         ; Test the two continuation cases.
02:E5D0   8   8   BNE $02:E5DC      ; On an ordinary route clear both extents.
02:E5D2   8   8   LDA $07
02:E5D4   8   8   STA $1A
02:E5D6   8   8   LDA $08
02:E5D8   8   8   STA $1B           ; A continuation begins at target size.
02:E5DA   8   8   BRA $02:E5E0
```

### 02:E5DC

Ordinary window.

```asm
; Source    M   X   Instruction       Interpretation
02:E5DC   8   8   STZ $1A           ; Start from zero.
02:E5DE   8   8   STZ $1B
```

### 02:E642

Window closing and lock release.

```asm
; Source    M   X   Instruction       Interpretation
02:E642   8   8   JSR $E813         ; Retest the stage and checkpoint.
02:E645   8   8   BEQ $02:E663      ; Continuation bypasses both decrements.
02:E647   8   8   STZ $0000
02:E64A   8   8   LDA $1A
02:E64C   8   8   BEQ $02:E653
02:E64E   8   8   INC $0000
02:E651   8   8   DEC $1A           ; Shrink width only when nonzero.
02:E653   8   8   LDA $1B
02:E655   8   8   BEQ $02:E65C
02:E657   8   8   INC $0000
02:E65A   8   8   DEC $1B           ; Shrink height independently.
02:E65C   8   8   LDA $0000
02:E65F   8   8   CMP #$01
02:E661   8   8   BNE $02:E6B2      ; Exactly one changed extent permits progression. From (88,48) this first occurs on closing visit 49.
02:E663   8   8   LDA $1F38
02:E666   8   8   BNE $02:E6B5      ; Wait for zero here, stricter than the worker's below-$40 gate.
02:E668   8   8   LDA #$06
02:E66A   8   8   STA $02
02:E66C   8   8   LDA #$80
02:E66E   8   8   TRB $1F3F         ; Clear the window lock after the text slot is already idle.
```

### 02:E6B2

Keep shrinking or return from a resource wait.

```asm
; Source    M   X   Instruction       Interpretation
02:E6B2   8   8   JSR $E6E0         ; Refresh the current extents.
02:E6B5   8   8   RTL
```

### 02:E813

Continuation test.

```asm
; Source    M   X   Instruction       Interpretation
02:E813   8   8   LDA $1FAD
02:E816   8   8   BEQ $02:E821      ; Stage zero returns Z set.
02:E818   8   8   CMP #$05
02:E81A   8   8   BNE $02:E821      ; Other stages except five return Z clear.
02:E81C   8   8   LDA $1FB4
02:E81F   8   8   CMP #$06          ; Stage five also requires checkpoint six.
02:E821   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-stage-route.md`
- `docs/parity/native-code/x2/x2-stage-select.md`
- `XSharp/Engine/Players/X3CapsuleDialogueTextControl.cs`
- `XSharp/Engine/Players/X3CapsuleDialogueWindowControl.cs`
- `XSharp/Engine/Players/X2CapsuleHologramData.g.cs`
- `XSharp/Engine/Entities/HUD/X2CapsuleDialogueHUD.cs`
- `XSharp.Tests/X2CapsuleDialogueTests.cs`

## Open questions

- The X2 HUD reuses the X3 capsule controls. The opening and closing tests, zero-delay distinctions and terminal signals agree on the ordinary path. The HUD prevents concurrent instances and the text control always adds two, even with SlowScroll. General requests can overwrite the task or change the increment.
- All five capsule indices $0B..$0E and $19 use the supported command subset. The parser rejects command $8B found twice at index $20 and $83 found once at $2C. These are outside the tested capsule scope.
- Static control flow only. Timing assumes admitted updates. Live input, repeated submissions, resource contention and actual scene reachability remain unverified. No message contents were extracted.
