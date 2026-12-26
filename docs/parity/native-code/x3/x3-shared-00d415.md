# X3 — Reserve label queue and the four pause-menu callers

X3 USA revision 00, SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. Three active callers and a fourth setup caller use the same bank-zero JSR. The label contributes one fourteen-byte inline record. Weapons to tanks appends the label before the selected slot, while exit to tanks appends the slot first. Leaving the tank page restores the former slot before appending the inactive label. A change between two tanks omits the label. Counting only the related queue writes, tank-to-tank costs 32 bytes. Tank to or from exit costs 58 bytes, including 28 for the exit label and icon. Tank to or from a weapon costs 72 + 2N bytes, where N is that weapon label length. For cursors zero through nine the measured lengths are six through eight, giving 84 to 88 bytes. The opening routine requests the inactive attribute before installing the equipped cursor. PauseMenuExtractor takes the fixed position and five entries from bank $06. X3PauseMenuRaster uses $3000 for cursors 11 through 14 and $3C00 otherwise, consistent with those high bytes. X3PauseMenuController represents each even ROM offset as half its value. A separate branch calculation agreed with the destination cursors of all 270 stored navigation rows. It predicts 20 calls at $C7BB, 36 at $C881 and four at $C963. The inferred counts include synthetic starting cursors. The fixture contains no queue writes.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Data bank $06 | $A07D | 2 | VRAM word destination $5A72. Five words end at $5A76 inclusive. | `00:D422`, `00:D425` |
| Data bank $06 | $A07F | 6 | Fixed reserve label descriptor sequence, five single-byte inputs followed by a zero. The writer supplies the second byte of each word from A. | `00:D435`, `00:D438` |
| Absolute low WRAM | $0001 | 1 | Attribute scratch. The active menu D is $1ED8, so this is distinct from D+$01. Low A returns unchanged. | `00:D415`, `00:D43D`, `00:D44D` |
| Absolute low WRAM | $00A5 | 1 | Byte end of committed inline records, including headers. Label adds fourteen. NMI reads the same byte through page zero and clears it only at the end of a nonempty drain. | `00:D418`, `00:D44A`, `08:827F`, `08:82C6`, `08:82CA` |
| Record at $0600 + prior end | +$00 | 1 | VMAIN $80. Increment the address after each high-byte write. | `00:D41D`, `08:8290`, `08:8293` |
| Record at $0600 + prior end | +$01 | 2 | Little-endian destination word. The reader sends its bytes to $2116 and $2117. | `00:D425`, `08:8296`, `08:829C` |
| Record at $0600 + prior end | +$03 | 1 | Ten payload bytes, independent of the terminator search. The reader obtains the next header from this length. | `00:D42C`, `08:82A2`, `08:82C0` |
| Record at $0600 + prior end | +$04 | 10 | Five words with identical high byte, $30 when entering reserves or $3C when leaving and on setup. | `00:D43A`, `00:D440`, `00:C7B9`, `00:C87F`, `00:C961`, `00:CC7C` |
| Menu D = $1ED8 | +$01 | 1 | Even lifecycle offset. Active input is two. | `00:C5D6`, `00:C6B7` |
| Menu D = $1ED8 | +$02 | 1 | Even page offset in active mode. Weapons zero, tanks two, exit four. | `00:C710`, `00:C7D8`, `00:C878`, `00:C968` |
| Menu D = $1ED8 | +$03 | 1 | Nested reserve action. Navigation zero, transfer two. | `00:C830`, `00:C8CE`, `00:C934` |
| Menu D = $1ED8 | +$0A | 1 | Even cursor. $16 through $1C identify reserve slots, $1E is exit. Divide by two for XSharp cursor IDs. | `00:C651`, `00:C7C0`, `00:C83C`, `00:C890`, `00:C95C` |
| Menu D = $1ED8 | +$28 | 1 | Stored return weapon. Written before entering either the tank or exit section from a weapon. | `00:C7B7`, `00:C7CD`, `00:C85B`, `00:C946` |
| Menu D = $1ED8 | +$36 | 1 | Former selection used to remove a highlight independently of the new cursor. | `00:C760`, `00:C83E`, `00:C8D1` |
| Menu D = $1ED8 | +$34 | 1 | Start lock. A nonzero value still permits active dispatch. | `00:C6DC`, `00:C8CA`, `00:C932` |
| Menu D = $1ED8 | +$2A | 1 | Transfer countdown decremented before testing zero and reloaded with two. | `00:C8C8`, `00:C901`, `00:C907` |
| Menu D = $1ED8 | +$2B | 1 | Step budget. Fourteen stored units yield twenty-eight steps, ordinary positive counts yield one step per unit. | `00:C8C4`, `00:C91B` |
| Absolute low WRAM | $0A13 | 1 | Mapped pressed high byte. Masks one, two, four and eight govern right, left, down and up. Mask $10 selects Start and $40 requests use. | `00:C6E0`, `00:C762`, `00:C845`, `00:C93F` |
| Absolute low WRAM | $1FB7 | 4 | Four contiguous tank records. Bit 7 marks ownership even if empty. The display masks the low nibble and clamps fifteen to fourteen. Transfer admission uses the low five bits. | `00:C7B2`, `00:C886`, `00:C8B4`, `00:C8F0`, `00:C955`, `00:D487` |
| Data bank $06 | $9FA2 | 8 | Four destination words for individual tank records. These have independent selected and inactive attributes and do not share the label destination. | `00:D4C5`, `00:D4CC` |
| Data bank $06 | $A010 | 24 | Twelve label pointers at stride two for weapons and exit. Even row $16 addresses the four-entry exit label. Unlike the reserve label, its length is calculated at runtime. | `00:D38E`, `00:D39D`, `00:D3BF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D423` | `7D A0` | `06` | `06:A07D` | `00:D422` | Absolute word load under DBR $06. The resulting value is a VRAM word address. |
| `00:D436` | `7F A0` | `06` | `06:A07F` | `00:D435` | Byte lookup base in the same bank. The first zero is at offset five. |
| `00:8DDF` | `CE C5` | `00` | `00:C5CE` | `00:8DDE` | Near pause dispatcher in bank zero. |
| `00:9CDC` | `CE C5` | `00` | `00:C5CE` | `00:9CDB` | Near pause dispatcher in bank zero. |
| `00:C5E0` | `E6 C5` | `00` | `00:C5E6` | `00:C5D8` | Opening at offset $00 of the bank-zero word table. |
| `00:C5E2` | `D6 C6` | `00` | `00:C6D6` | `00:C5D8` | Active loop at offset $02 of the bank-zero word table. |
| `00:C5E4` | `D1 CA` | `00` | `00:CAD1` | `00:C5D8` | Closing at offset $04 of the bank-zero word table. |
| `00:C5EB` | `EF C5` | `00` | `00:C5EF` | `00:C5E8` | Prepare at offset $00 of the bank-zero word table. |
| `00:C5ED` | `A8 C6` | `00` | `00:C6A8` | `00:C5E8` | Activate at offset $02 of the bank-zero word table. |
| `00:C715` | `5E C7` | `00` | `00:C75E` | `00:C712` | Weapons at offset $00 of the bank-zero word table. |
| `00:C717` | `30 C8` | `00` | `00:C830` | `00:C712` | Tanks at offset $02 of the bank-zero word table. |
| `00:C719` | `3F C9` | `00` | `00:C93F` | `00:C712` | Exit at offset $04 of the bank-zero word table. |
| `00:C71B` | `96 C9` | `00` | `00:C996` | `00:C712` | Leave equipment at offset $06 of the bank-zero word table. |
| `00:C71D` | `EF C9` | `00` | `00:C9EF` | `00:C712` | Secondary input at offset $08 of the bank-zero word table. |
| `00:C71F` | `3F CA` | `00` | `00:CA3F` | `00:C712` | Wait at offset $0A of the bank-zero word table. |
| `00:C721` | `61 CA` | `00` | `00:CA61` | `00:C712` | Complete at offset $0C of the bank-zero word table. |
| `00:C723` | `C6 C9` | `00` | `00:C9C6` | `00:C712` | Return slide at offset $0E of the bank-zero word table. |
| `00:C725` | `2E CA` | `00` | `00:CA2E` | `00:C712` | Opening wait at offset $10 of the bank-zero word table. |
| `00:C727` | `3F CA` | `00` | `00:CA3F` | `00:C712` | Reuse wait at offset $12 of the bank-zero word table. |
| `00:C729` | `61 CA` | `00` | `00:CA61` | `00:C712` | Reuse completion at offset $14 of the bank-zero word table. |
| `00:C838` | `3C C8` | `00` | `00:C83C` | `00:C832` | Tank navigation at offset $00 of the bank-zero word table. |
| `00:C83A` | `01 C9` | `00` | `00:C901` | `00:C832` | Health transfer at offset $02 of the bank-zero word table. |
| `00:C64C` | `7B CB` | `00` | `00:CB7B` | `00:C64B` | Setup containing the initial reserve-label request. |
| `00:CC82` | `62 81` | `00` | `00:8162` | `00:CC81` | Scheduler yield after queuing the inactive label. |
| `00:C6DA` | `2B C7` | `00` | `00:C72B` | `00:C6D9` | Native page-selection gate. |
| `00:C7BC` | `15 D4` | `00` | `00:D415` | `00:C7BB` | Weapons to first tank, active label before slot. Near JSR uses program bank $00. |
| `00:C882` | `15 D4` | `00` | `00:D415` | `00:C881` | Leaving the tanks, inactive label after old slot. Near JSR uses program bank $00. |
| `00:C964` | `15 D4` | `00` | `00:D415` | `00:C963` | Exit to first tank, active label after slot. Near JSR uses program bank $00. |
| `00:CC7F` | `15 D4` | `00` | `00:D415` | `00:CC7E` | Opening initialization, unconditional inactive label. Near JSR uses program bank $00. |
| `00:D389` | `D8 9F` | `06` | `06:9FD8` | `00:D388` | Adjacent routine uses the row-indexed label destination table. |
| `00:D38F` | `10 A0` | `06` | `06:A010` | `00:D38E` | Bank $06 table of twelve word pointers addressed by even offset. |
| `06:A026` | `78 A0` | `06` | `06:A078` | `00:D38E` | Offset $16 resolves the exit row pointer. The first zero occurs after four items. |
| `00:D3E5` | `C0 9F` | `06` | `06:9FC0` | `00:D3E4` | Icon destination table, two-byte row stride. |
| `00:D4C6` | `A2 9F` | `06` | `06:9FA2` | `00:D4C5` | Four slot destination words, each followed at run time by a second row $20 words lower. |
| `00:C7FA` | `65 9F` | `06` | `06:9F65` | `00:C7F9` | Cursor divided by two indexes a byte remap into even row offsets. |
| `00:C81E` | `65 9F` | `06` | `06:9F65` | `00:C81D` | The restored weapon uses the same remap. |
| `08:8025` | `E0 22` | `7E` | `7E:22E0` | `08:8024` | NMI display logic. Short operand in the relocated program bank $7E. |
| `08:830C` | `43 20` | `7E` | `7E:2043` | `08:830B` | Preceding display service. Short operand in the relocated program bank $7E. |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Gated transfer entry. Short operand in the relocated program bank $7E. |
| `08:8312` | `88 23` | `7E` | `7E:2388` | `08:8311` | Service after the gated transfer. Short operand in the relocated program bank $7E. |
| `08:8340` | `43 20` | `7E` | `7E:2043` | `08:833F` | Forced display helper. Short operand in the relocated program bank $7E. |
| `08:8343` | `9D 21` | `7E` | `7E:219D` | `08:8342` | Forced transfer entry. Short operand in the relocated program bank $7E. |
| `08:81A2` | `36 22` | `7E` | `7E:2236` | `08:81A1` | Skip empty fills. Short operand in the relocated program bank $7E. |
| `08:8237` | `D6 25` | `7E` | `7E:25D6` | `08:8236` | Probe before descriptor test. Short operand in the relocated program bank $7E. |
| `08:82CD` | `4E 24` | `7E` | `7E:244E` | `08:82CC` | Next buffer. Short operand in the relocated program bank $7E. |
| `08:82F2` | `F8 22` | `7E` | `7E:22F8` | `08:82EF` | Display path at even offset $00. This table is also copied to bank $7E. |
| `08:82F4` | `32 23` | `7E` | `7E:2332` | `08:82EF` | Display path at even offset $02. This table is also copied to bank $7E. |
| `08:82F6` | `3F 23` | `7E` | `7E:233F` | `08:82EF` | Display path at even offset $04. This table is also copied to bank $7E. |
| `00:C634` | `92 CF` | `00` | `00:CF92` | `00:C633` | Bank-zero call in Opening setup excerpt. |
| `00:C637` | `EA CF` | `00` | `00:CFEA` | `00:C636` | Bank-zero call in Opening setup excerpt. |
| `00:C65C` | `1D CF` | `00` | `00:CF1D` | `00:C65B` | Bank-zero call in Opening setup excerpt. |
| `00:C65F` | `2E CF` | `00` | `00:CF2E` | `00:C65E` | Bank-zero call in Opening setup excerpt. |
| `00:CB8E` | `B9 D5` | `00` | `00:D5B9` | `00:CB8D` | Bank-zero call in Page-zero setup entry. |
| `00:CB98` | `62 81` | `00` | `00:8162` | `00:CB97` | Bank-zero call in Page-zero setup entry. |
| `00:CC2F` | `5B 80 01` | encoded | `01:805B` | `00:CC2E` | Long call in Width changes before final setup. |
| `00:CC3B` | `D0 B6 04` | encoded | `04:B6D0` | `00:CC3A` | Long call in Width changes before final setup. |
| `00:CC42` | `5B 80 01` | encoded | `01:805B` | `00:CC41` | Long call in Width changes before final setup. |
| `00:CC4A` | `3B 87` | `00` | `00:873B` | `00:CC49` | Bank-zero call in Opening label request. |
| `00:CC4D` | `62 81` | `00` | `00:8162` | `00:CC4C` | Bank-zero call in Opening label request. |
| `00:CC55` | `74 DA 04` | encoded | `04:DA74` | `00:CC54` | Long call in Opening label request. |
| `00:CC5C` | `13 D1` | `00` | `00:D113` | `00:CC5B` | Bank-zero call in Opening label request. |
| `00:CC5F` | `EB D1` | `00` | `00:D1EB` | `00:CC5E` | Bank-zero call in Opening label request. |
| `00:CC62` | `51 D4` | `00` | `00:D451` | `00:CC61` | Bank-zero call in Opening label request. |
| `00:CC65` | `3C D2` | `00` | `00:D23C` | `00:CC64` | Bank-zero call in Opening label request. |
| `00:CC68` | `60 D1` | `00` | `00:D160` | `00:CC67` | Bank-zero call in Opening label request. |
| `00:CC6B` | `6B DA 04` | encoded | `04:DA6B` | `00:CC6A` | Long call in Opening label request. |
| `00:CC6F` | `85 D4` | `00` | `00:D485` | `00:CC6E` | Bank-zero call in Opening label request. |
| `00:CC72` | `62 81` | `00` | `00:8162` | `00:CC71` | Bank-zero call in Opening label request. |
| `00:CC77` | `21 D5` | `00` | `00:D521` | `00:CC76` | Bank-zero call in Opening label request. |
| `00:CC7A` | `62 81` | `00` | `00:8162` | `00:CC79` | Bank-zero call in Opening label request. |
| `00:C6B2` | `25 86` | `00` | `00:8625` | `00:C6B1` | Bank-zero call in Activate the equipment page. |
| `00:C6C3` | `6E CD` | `00` | `00:CD6E` | `00:C6C2` | Bank-zero tail in Activate the equipment page. |
| `00:C6D7` | `6E CD` | `00` | `00:CD6E` | `00:C6D6` | Bank-zero call in Active input and Start priority. |
| `00:C6F4` | `F4 CE` | `00` | `00:CEF4` | `00:C6F3` | Bank-zero call in Active input and Start priority. |
| `00:C6FD` | `2B 80 01` | encoded | `01:802B` | `00:C6FC` | Long call in Active input and Start priority. |
| `00:C708` | `6E 81` | `00` | `00:816E` | `00:C707` | Bank-zero call in Active input and Start priority. |
| `00:C776` | `E5 C7` | `00` | `00:C7E5` | `00:C775` | Bank-zero tail in Weapon cursor and downward search. |
| `00:C792` | `E5 C7` | `00` | `00:C7E5` | `00:C791` | Bank-zero tail in Upward search. |
| `00:C7A1` | `C3 B6 04` | encoded | `04:B6C3` | `00:C7A0` | Long call in Commit an eligible weapon. |
| `00:C7A7` | `E8 C7` | `00` | `00:C7E8` | `00:C7A6` | Bank-zero call in Commit an eligible weapon. |
| `00:C7AA` | `0C C8` | `00` | `00:C80C` | `00:C7A9` | Bank-zero call in Commit an eligible weapon. |
| `00:C7C3` | `E9 C8` | `00` | `00:C8E9` | `00:C7C2` | Bank-zero call in Weapons to reserves. |
| `00:C7D4` | `87 C9` | `00` | `00:C987` | `00:C7D3` | Bank-zero call in Weapon transition join. |
| `00:C7DD` | `E8 C7` | `00` | `00:C7E8` | `00:C7DC` | Bank-zero call in Weapon transition join. |
| `00:C7E2` | `2B 80 01` | encoded | `01:802B` | `00:C7E1` | Long call in Weapon transition join. |
| `00:C7E6` | `2E CF` | `00` | `00:CF2E` | `00:C7E5` | Bank-zero tail in Weapon transition join. |
| `00:C800` | `D7 D2` | `00` | `00:D2D7` | `00:C7FF` | Bank-zero call in Former weapon row. |
| `00:C805` | `73 D3` | `00` | `00:D373` | `00:C804` | Bank-zero call in Former weapon row. |
| `00:C80A` | `C9 D3` | `00` | `00:D3C9` | `00:C809` | Bank-zero tail in Former weapon row. |
| `00:C824` | `D7 D2` | `00` | `00:D2D7` | `00:C823` | Bank-zero call in Restored weapon row. |
| `00:C829` | `73 D3` | `00` | `00:D373` | `00:C828` | Bank-zero call in Restored weapon row. |
| `00:C82E` | `C9 D3` | `00` | `00:D3C9` | `00:C82D` | Bank-zero tail in Restored weapon row. |
| `00:C836` | `2E CF` | `00` | `00:CF2E` | `00:C835` | Bank-zero tail in Reserve action dispatch. |
| `00:C860` | `0C C8` | `00` | `00:C80C` | `00:C85F` | Bank-zero call in Reserve left movement. |
| `00:C874` | `87 C9` | `00` | `00:C987` | `00:C873` | Bank-zero call in Leaving reserve navigation. |
| `00:C87D` | `D1 C8` | `00` | `00:C8D1` | `00:C87C` | Bank-zero call in Leaving reserve navigation. |
| `00:C893` | `D1 C8` | `00` | `00:C8D1` | `00:C892` | Bank-zero call in Tank-to-tank movement. |
| `00:C896` | `E9 C8` | `00` | `00:C8E9` | `00:C895` | Bank-zero call in Tank-to-tank movement. |
| `00:C89B` | `2B 80 01` | encoded | `01:802B` | `00:C89A` | Long call in Tank-to-tank movement. |
| `00:C8E7` | `AF D4` | `00` | `00:D4AF` | `00:C8E6` | Bank-zero tail in Old tank preparation. |
| `00:C8FF` | `AF D4` | `00` | `00:D4AF` | `00:C8FE` | Bank-zero tail in Selected tank preparation. |
| `00:C90C` | `2B 80 01` | encoded | `01:802B` | `00:C90B` | Long call in Transfer action avoids the label writer. |
| `00:C930` | `AC CE` | `00` | `00:CEAC` | `00:C92F` | Bank-zero call in Transfer action avoids the label writer. |
| `00:C939` | `21 D5` | `00` | `00:D521` | `00:C938` | Bank-zero call in Transfer action avoids the label writer. |
| `00:C93C` | `85 D4` | `00` | `00:D485` | `00:C93B` | Bank-zero call in Transfer action avoids the label writer. |
| `00:C94B` | `0C C8` | `00` | `00:C80C` | `00:C94A` | Bank-zero call in Exit to weapons. |
| `00:C95F` | `E9 C8` | `00` | `00:C8E9` | `00:C95E` | Bank-zero call in Exit to reserves. |
| `00:C96D` | `78 C9` | `00` | `00:C978` | `00:C96C` | Bank-zero call in Exit to reserves. |
| `00:C972` | `2B 80 01` | encoded | `01:802B` | `00:C971` | Long call in Exit to reserves. |
| `00:C976` | `2E CF` | `00` | `00:CF2E` | `00:C975` | Bank-zero tail in Exit to reserves. |
| `00:C97D` | `73 D3` | `00` | `00:D373` | `00:C97C` | Bank-zero call in Deactivate exit. |
| `00:C982` | `C9 D3` | `00` | `00:D3C9` | `00:C981` | Bank-zero call in Deactivate exit. |
| `00:C98C` | `73 D3` | `00` | `00:D373` | `00:C98B` | Bank-zero call in Activate exit. |
| `00:C991` | `C9 D3` | `00` | `00:D3C9` | `00:C990` | Bank-zero call in Activate exit. |
| `00:D4A6` | `AF D4` | `00` | `00:D4AF` | `00:D4A5` | Bank-zero call in Batch slot loop. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D415

Reserve label writer, header start

```asm
; Source    M   X   Instruction       Interpretation
00:D415   8   8   STA $0001         ; Input is the low A byte, $30 or $3C. The three active callers and opening path all use M8 and X8. Store to absolute $0001, independent of the menu direct page.
00:D418   8   8   LDY $00A5         ; Read the current byte end offset, not an entry count.
00:D41B   8   8   LDA #$80
00:D41D   8   8   STA $0600,Y       ; Store VMAIN $80 at the next header.
```

### 00:D420

Word destination

```asm
; Source    M   X   Instruction       Interpretation
00:D420   8   8   REP #$20          ; Widen A only. DBR $06 gives the word $5A72 at $06:A07D. Store it little-endian after the mode byte.
00:D422  16   8   LDA $A07D
00:D425  16   8   STA $0601,Y
```

### 00:D428

Fixed payload length

```asm
; Source    M   X   Instruction       Interpretation
00:D428  16   8   SEP #$20
00:D42A   8   8   LDA #$0A
00:D42C   8   8   STA $0603,Y       ; Header byte three is the constant ten. This length is not recomputed from the terminator.
00:D42F   8   8   LDX #$00          ; Reset the source index. Four INY instructions skip the header.
00:D431   8   8   INY
00:D432   8   8   INY
00:D433   8   8   INY
00:D434   8   8   INY
```

### 00:D435

One entry per nonzero source byte

```asm
; Source    M   X   Instruction       Interpretation
00:D435   8   8   LDA $A07F,X       ; Read a byte at DB:$A07F plus X. This revision has five nonzero bytes before the first zero.
00:D438   8   8   BEQ $00:D448      ; Exit before writing the sentinel.
00:D43A   8   8   STA $0600,Y       ; Write the low byte of the next word.
00:D43D   8   8   LDA $0001
00:D440   8   8   STA $0601,Y       ; Always supply the caller attribute in the high byte.
00:D443   8   8   INX               ; Advance X once and Y twice. There is no capacity check.
00:D444   8   8   INY
00:D445   8   8   INY
00:D446   8   8   BRA $00:D435
```

### 00:D448

Publish and return

```asm
; Source    M   X   Instruction       Interpretation
00:D448   8   8   SEP #$20
00:D44A   8   8   STY $00A5         ; Publish the end only after completing the writes. X = 5 and Y = (old end + 14) modulo 256.
00:D44D   8   8   LDA $0001         ; Restore low A. N and Z reflect the input byte. The hidden high accumulator byte was replaced by $5A.
00:D450   8   8   RTS               ; Near return with M8 and X8. C, V, decimal mode, direct page and DBR are unchanged.
```

### 00:8DDE

First pause route

```asm
; Source    M   X   Instruction       Interpretation
00:8DDE   8   8   JMP $C5CE         ; Bank-local tail into the common menu controller.
```

### 00:9CDB

Second pause route

```asm
; Source    M   X   Instruction       Interpretation
00:9CDB   8   8   JMP $C5CE         ; Both routes use the same direct page setup.
```

### 00:C5CE

Pause dispatch

```asm
; Source    M   X   Instruction       Interpretation
00:C5CE   8   8   PHP
00:C5CF   8   8   PHD
00:C5D0   8   8   SEP #$30          ; Select byte accumulator and index widths before reading the lifecycle.
00:C5D2   8   8   PEA $1ED8
00:C5D5   8   8   PLD               ; Install D = $1ED8. The queue end used by the writer remains absolute.
00:C5D6   8   8   LDX $01
00:C5D8   8   8   JSR ($C5E0,X)     ; Use the even lifecycle byte as a word-table displacement, then restore D and P.
00:C5DB   8   8   PLD
00:C5DC   8   8   PLP
```

### 00:C5E6

Opening dispatch

```asm
; Source    M   X   Instruction       Interpretation
00:C5E6   8   8   LDX $02           ; Offset zero prepares the screen, offset two activates the page.
00:C5E8   8   8   JMP ($C5EB,X)
```

### 00:C627

Opening setup excerpt

```asm
; Source    M   X   Instruction       Interpretation
00:C627  16  16   SEP #$30          ; Narrow registers before the setup calls.
00:C629   8   8   LDA $00C1
00:C62C   8   8   STA $3C
00:C62E   8   8   LDA $00CE
00:C631   8   8   STA $3E
00:C633   8   8   JSR $CF92
00:C636   8   8   JSR $CFEA
00:C639   8   8   LDA $1F22
00:C63C   8   8   STA $3A
00:C63E   8   8   LDA #$04
00:C640   8   8   STA $1F22
00:C643   8   8   STA $1F23
00:C646   8   8   LDA #$06
00:C648   8   8   STA $1F21
00:C64B   8   8   JSR $CB7B         ; Run the routine containing the fourth reserve-label call.
00:C64E   8   8   LDA $0A0B         ; Read the equipped weapon only after the setup returns.
00:C651   8   8   STA $0A           ; Store the initial cursor and its saved copy.
00:C653   8   8   STA $35
00:C655   8   8   STZ $34
00:C657   8   8   STZ $38
00:C659   8   8   STZ $2E
00:C65B   8   8   JSR $CF1D
00:C65E   8   8   JSR $CF2E
```

### 00:CB7B

Page-zero setup entry

```asm
; Source    M   X   Instruction       Interpretation
00:CB7B   8   8   PHB
00:CB7C   8   8   PHD
00:CB7D   8   8   PHP               ; Save DBR, D and P on entry.
00:CB7E   8   8   REP #$20
00:CB80  16   8   LDA #$0000
00:CB83  16   8   TCD               ; Temporarily use D = 0. The active menu cursor at $1EE2 is not direct-page +$0A during this setup.
00:CB84  16   8   SEP #$20
00:CB86   8   8   LDA #$80
00:CB88   8   8   STA $2100
00:CB8B   8   8   STA $B4
00:CB8D   8   8   JSR $D5B9
00:CB90   8   8   LDA #$07
00:CB92   8   8   TSB $00A3
00:CB95   8   8   STZ $B4
00:CB97   8   8   JSR $8162         ; Yield through the task scheduler. Later setup branches reconverge before the final label request.
```

### 00:CC2A

Width changes before final setup

```asm
; Source    M   X   Instruction       Interpretation
00:CC2A  16   8   SEP #$30          ; The final LDY in this block is a word. The next SEP restores byte indices.
00:CC2C   8   8   LDY #$F8
00:CC2E   8   8   JSL $01805B
00:CC32   8   8   REP #$30
00:CC34  16  16   LDA $0324
00:CC37  16  16   STA $0300
00:CC3A  16  16   JSL $04B6D0
00:CC3E  16  16   LDY #$0000
00:CC41  16  16   JSL $01805B
```

### 00:CC45

Opening label request

```asm
; Source    M   X   Instruction       Interpretation
00:CC45  16  16   SEP #$30          ; Force byte widths for the final setup sequence.
00:CC47   8   8   LDY #$92
00:CC49   8   8   JSR $873B
00:CC4C   8   8   JSR $8162
00:CC4F   8   8   LDA #$80
00:CC51   8   8   STA $2100
00:CC54   8   8   JSL $04DA74
00:CC58   8   8   STZ $420C
00:CC5B   8   8   JSR $D113
00:CC5E   8   8   JSR $D1EB
00:CC61   8   8   JSR $D451
00:CC64   8   8   JSR $D23C
00:CC67   8   8   JSR $D160
00:CC6A   8   8   JSL $04DA6B
00:CC6E   8   8   JSR $D485         ; The full slot scan is separate from the reserve label.
00:CC71   8   8   JSR $8162         ; Yield between the slot scan, the health update and the label.
00:CC74   8   8   LDA #$30
00:CC76   8   8   JSR $D521
00:CC79   8   8   JSR $8162
00:CC7C   8   8   LDA #$3C          ; Use the inactive attribute unconditionally.
00:CC7E   8   8   JSR $D415         ; Fourth confirmed near caller, outside the three active navigation sites.
00:CC81   8   8   JSR $8162         ; Yield again. There is no result test.
00:CC84   8   8   PLP
```

### 00:CC85

Restore opening context

```asm
; Source    M   X   Instruction       Interpretation
00:CC85   8   8   PLD               ; PLP at $CC84 restored the byte widths from $CB7D. Return with the original menu D and DBR.
00:CC86   8   8   PLB
00:CC87   8   8   RTS
```

### 00:8162

Opening scheduler yield

```asm
; Source    M   X   Instruction       Interpretation
00:8162   8   8   PHX               ; Save X, Y and P, then prepare status two with countdown one.
00:8163   8   8   PHY
00:8164   8   8   PHP
00:8165   8   8   REP #$20
00:8167  16   8   SEP #$10
00:8169  16   8   LDA #$0102
00:816C  16   8   BRA $00:8178
```

### 00:8178

Save suspended task

```asm
; Source    M   X   Instruction       Interpretation
00:8178  16   8   LDX $A0
00:817A  16   8   STA $30,X         ; Write the status and countdown pair.
00:817C  16   8   TSC
00:817D  16   8   STA $34,X         ; Save the stack and resume scheduler traversal.
00:817F  16   8   SEP #$30
00:8181   8   8   BRA $00:811B
```

### 00:810D

Ordinary scheduler slot

```asm
; Source    M   X   Instruction       Interpretation
00:810D   8   8   LDA $30,X         ; For status two, predecrement the countdown. Zero selects the stack restore path.
00:810F   8   8   CMP #$01
00:8111   8   8   BEQ $00:813C
00:8113   8   8   CMP #$02
00:8115   8   8   BNE $00:811B
00:8117   8   8   DEC $31,X
00:8119   8   8   BEQ $00:814B
```

### 00:814B

Restore suspended task

```asm
; Source    M   X   Instruction       Interpretation
00:814B   8   8   STX $A0           ; Select the saved stack and pop the original P before pulling the indices.
00:814D   8   8   LDA #$03
00:814F   8   8   STA $30,X
00:8151   8   8   REP #$30
00:8153  16  16   LDA $34,X
00:8155  16  16   TCS
00:8156  16  16   PLP
```

### 00:8157

Resume a byte-width setup caller

```asm
; Source    M   X   Instruction       Interpretation
00:8157   8   8   PLY               ; The saved P fixes the widths of both index pulls.
00:8158   8   8   PLX
00:8159   8   8   RTS
```

### 00:C6A8

Activate the equipment page

```asm
; Source    M   X   Instruction       Interpretation
00:C6A8   8   8   PHD
00:C6A9   8   8   PEA $0000
00:C6AC   8   8   PLD
00:C6AD   8   8   LDX #$01
00:C6AF   8   8   LDY #$02
00:C6B1   8   8   JSR $8625
00:C6B4   8   8   PLD               ; Restore the pause direct page after the page-zero setup helper.
00:C6B5   8   8   LDA #$02
00:C6B7   8   8   STA $01           ; Lifecycle two selects the active loop. Reset the nested action.
00:C6B9   8   8   STZ $03
00:C6BB   8   8   BIT $1F5D
00:C6BE   8   8   BVS $00:C6C5      ; A set V from bit 6 of $1F5D routes to a different page. Otherwise start on weapons.
00:C6C0   8   8   STZ $02
00:C6C2   8   8   JMP $CD6E
```

### 00:C6D6

Active input and Start priority

```asm
; Source    M   X   Instruction       Interpretation
00:C6D6   8   8   JSR $CD6E
00:C6D9   8   8   JSR $C72B         ; Evaluate the native page buttons before checking Start.
00:C6DC   8   8   LDA $34
00:C6DE   8   8   BNE $00:C710      ; A nonzero lock bypasses Start and reaches active dispatch.
00:C6E0   8   8   LDA $0A13
00:C6E3   8   8   BIT #$10
00:C6E5   8   8   BEQ $00:C710      ; With Start clear dispatch the current page.
00:C6E7   8   8   LDA $02
00:C6E9   8   8   CMP #$06
00:C6EB   8   8   BPL $00:C710      ; Test the sign of page minus six. Valid even offsets below six are the equipment states.
00:C6ED   8   8   LDA $02
00:C6EF   8   8   CMP #$04
00:C6F1   8   8   BNE $00:C70B      ; Start closes the menu from weapons or tanks. Exit has a separate permission gate.
00:C6F3   8   8   JSR $CEF4
00:C6F6   8   8   BEQ $00:C70F      ; A denied exit returns without navigating.
00:C6F8   8   8   INC $27
00:C6FA   8   8   LDA #$1D
00:C6FC   8   8   JSL $01802B
00:C700   8   8   PHD
00:C701   8   8   PEA $0000
00:C704   8   8   PLD
00:C705   8   8   LDA #$3C
00:C707   8   8   JSR $816E
00:C70A   8   8   PLD
00:C70B   8   8   LDA #$04
00:C70D   8   8   STA $01           ; Commit closing lifecycle four.
00:C70F   8   8   RTS
```

### 00:C710

Active page selection

```asm
; Source    M   X   Instruction       Interpretation
00:C710   8   8   LDX $02           ; The byte is already scaled by two. Only offsets zero, two and four select the navigation states reviewed here.
00:C712   8   8   JMP ($C715,X)
```

### 00:C72B

Native page override

```asm
; Source    M   X   Instruction       Interpretation
00:C72B   8   8   LDA $02           ; The low mapped input byte can move from equipment to page six before the high-byte navigation checks.
00:C72D   8   8   CMP #$06
00:C72F   8   8   BPL $00:C74A
00:C731   8   8   LDA $0A12
00:C734   8   8   BIT #$10
00:C736   8   8   BEQ $00:C74A
00:C738   8   8   LDA $02
00:C73A   8   8   STA $37
00:C73C   8   8   LDA $03
00:C73E   8   8   STA $38
00:C740   8   8   INC $34
00:C742   8   8   LDA #$06
00:C744   8   8   STA $02
00:C746   8   8   STZ $03
00:C748   8   8   BRA $00:C75D
```

### 00:C74A

Reverse-page gate

```asm
; Source    M   X   Instruction       Interpretation
00:C74A   8   8   CMP #$08          ; Only the equality and bit-$20 path changes page here.
00:C74C   8   8   BNE $00:C75D
00:C74E   8   8   LDA $0A12
00:C751   8   8   BIT #$20
00:C753   8   8   BEQ $00:C75D
00:C755   8   8   INC $34
00:C757   8   8   LDA #$0E
00:C759   8   8   STA $02
00:C75B   8   8   STZ $03
00:C75D   8   8   RTS
```

### 00:C75E

Weapon cursor and downward search

```asm
; Source    M   X   Instruction       Interpretation
00:C75E   8   8   LDX $0A
00:C760   8   8   STX $36           ; Preserve the current even weapon offset before any navigation.
00:C762   8   8   LDA $0A13
00:C765   8   8   BIT #$04
00:C767   8   8   BEQ $00:C783      ; With Down clear, test Up. Horizontal choices come after both.
00:C769   8   8   INX
00:C76A   8   8   INX
00:C76B   8   8   CPX #$16          ; Wrap candidate $16 to zero.
00:C76D   8   8   BNE $00:C771
00:C76F   8   8   LDX #$00
00:C771   8   8   CPX $0A
00:C773   8   8   BNE $00:C778
00:C775   8   8   JMP $C7E5         ; Returning to the original cursor suppresses the change.
```

### 00:C778

Downward eligibility

```asm
; Source    M   X   Instruction       Interpretation
00:C778   8   8   CPX #$00          ; Offset zero always qualifies. Otherwise require flag bit 6 in the indexed inventory byte.
00:C77A   8   8   BEQ $00:C79D
00:C77C   8   8   BIT $1FBA,X
00:C77F   8   8   BVS $00:C79D
00:C781   8   8   BRA $00:C769
```

### 00:C783

Upward search

```asm
; Source    M   X   Instruction       Interpretation
00:C783   8   8   BIT #$08          ; With Up clear go directly to the horizontal checks. Otherwise decrement twice and wrap a negative result to $14.
00:C785   8   8   BEQ $00:C7AE
00:C787   8   8   DEX
00:C788   8   8   DEX
00:C789   8   8   BPL $00:C78D
00:C78B   8   8   LDX #$14
00:C78D   8   8   CPX $0A
00:C78F   8   8   BNE $00:C794
00:C791   8   8   JMP $C7E5
```

### 00:C794

Commit an eligible weapon

```asm
; Source    M   X   Instruction       Interpretation
00:C794   8   8   CPX #$00          ; The vertical path redraws the old and new rows. It bypasses the reserve label.
00:C796   8   8   BEQ $00:C79D
00:C798   8   8   BIT $1FBA,X
00:C79B   8   8   BVC $00:C787
00:C79D   8   8   STX $0A
00:C79F   8   8   TXA
00:C7A0   8   8   JSL $04B6C3
00:C7A4   8   8   SEP #$30
00:C7A6   8   8   JSR $C7E8
00:C7A9   8   8   JSR $C80C
00:C7AC   8   8   BRA $00:C7DF
```

### 00:C7AE

Weapons to reserves

```asm
; Source    M   X   Instruction       Interpretation
00:C7AE   8   8   BIT #$01
00:C7B0   8   8   BEQ $00:C7C9      ; Check Right before Left at this point in the branch order.
00:C7B2   8   8   LDA $1FB7
00:C7B5   8   8   BPL $00:C7CD      ; Absent first slot routes to exit. No check for a later owned slot.
00:C7B7   8   8   STX $28           ; Remember the weapon before the label writer replaces X.
00:C7B9   8   8   LDA #$30
00:C7BB   8   8   JSR $D415         ; Queue the active reserve label before the first selected tank.
00:C7BE   8   8   LDX #$16          ; Replace X with $16, the first reserve cursor.
00:C7C0   8   8   STX $0A
00:C7C2   8   8   JSR $C8E9         ; Append the selected tank pair.
00:C7C5   8   8   LDA #$02          ; Commit page two via the shared tail.
00:C7C7   8   8   BRA $00:C7D8
```

### 00:C7C9

Weapon transition join

```asm
; Source    M   X   Instruction       Interpretation
00:C7C9   8   8   BIT #$02
00:C7CB   8   8   BEQ $00:C7E5      ; With neither horizontal bit set skip the change request.
00:C7CD   8   8   STX $28
00:C7CF   8   8   LDX #$1E
00:C7D1   8   8   STX $0A
00:C7D3   8   8   JSR $C987         ; The exit alternative highlights exit and does not change the reserve label.
00:C7D6   8   8   LDA #$04
00:C7D8   8   8   STA $02           ; Commit page two or four and clear nested state.
00:C7DA   8   8   STZ $03
00:C7DC   8   8   JSR $C7E8         ; Only now append the former weapon row.
00:C7DF   8   8   LDA #$1C
00:C7E1   8   8   JSL $01802B       ; Issue control request $1C after a change.
00:C7E5   8   8   JMP $CF2E
```

### 00:C7E8

Former weapon lookup

```asm
; Source    M   X   Instruction       Interpretation
00:C7E8   8   8   LDA $36           ; Index by the saved cursor divided by two. Cursor zero substitutes energy 28.
00:C7EA   8   8   TAY
00:C7EB   8   8   LSR A
00:C7EC   8   8   TAX
00:C7ED   8   8   BNE $00:C7F3
00:C7EF   8   8   LDY #$1C
00:C7F1   8   8   BRA $00:C7F9
```

### 00:C7F3

Former weapon row

```asm
; Source    M   X   Instruction       Interpretation
00:C7F3   8   8   LDA $1FBA,Y       ; Resolve the row offset, then queue its bar, variable-length label and paired icon records with inactive attributes.
00:C7F6   8   8   AND #$1F
00:C7F8   8   8   TAY
00:C7F9   8   8   LDA $9F65,X
00:C7FC   8   8   TAX
00:C7FD   8   8   LDA #$3C
00:C7FF   8   8   JSR $D2D7
00:C802   8   8   LDA #$3C
00:C804   8   8   JSR $D373
00:C807   8   8   LDA #$34
00:C809   8   8   JMP $D3C9
```

### 00:C80C

Restored weapon lookup

```asm
; Source    M   X   Instruction       Interpretation
00:C80C   8   8   LDA $0A           ; The active version uses the new cursor and also special-cases zero.
00:C80E   8   8   TAY
00:C80F   8   8   LSR A
00:C810   8   8   TAX
00:C811   8   8   BNE $00:C817
00:C813   8   8   LDY #$1C
00:C815   8   8   BRA $00:C81D
```

### 00:C817

Restored weapon row

```asm
; Source    M   X   Instruction       Interpretation
00:C817   8   8   LDA $1FBA,Y       ; Choose the new row and emit the same three components using active attributes.
00:C81A   8   8   AND #$1F
00:C81C   8   8   TAY
00:C81D   8   8   LDA $9F65,X
00:C820   8   8   TAX
00:C821   8   8   LDA #$30
00:C823   8   8   JSR $D2D7
00:C826   8   8   LDA #$30
00:C828   8   8   JSR $D373
00:C82B   8   8   LDA #$28
00:C82D   8   8   JMP $D3C9
```

### 00:C830

Reserve action dispatch

```asm
; Source    M   X   Instruction       Interpretation
00:C830   8   8   LDX $03           ; Choose navigation or transfer by nested offset. Both return to the common update.
00:C832   8   8   JSR ($C838,X)
00:C835   8   8   JMP $CF2E
```

### 00:C83C

Reserve navigation and row switch

```asm
; Source    M   X   Instruction       Interpretation
00:C83C   8   8   LDA $0A
00:C83E   8   8   STA $36           ; Keep the old cursor for the pending unselected tank redraw.
00:C840   8   8   SEC
00:C841   8   8   SBC #$16
00:C843   8   8   LSR A             ; Subtract $16 and shift once to obtain slot zero through three.
00:C844   8   8   TAX
00:C845   8   8   LDA $0A13
00:C848   8   8   BIT #$0C
00:C84A   8   8   BEQ $00:C852      ; Either vertical bit has priority over the horizontal tests.
00:C84C   8   8   TXA
00:C84D   8   8   EOR #$02          ; Toggle row by XOR two, preserving the column.
00:C84F   8   8   TAX
00:C850   8   8   BRA $00:C886
```

### 00:C852

Reserve left movement

```asm
; Source    M   X   Instruction       Interpretation
00:C852   8   8   BIT #$02
00:C854   8   8   BEQ $00:C866
00:C856   8   8   DEX
00:C857   8   8   TXA
00:C858   8   8   LSR A
00:C859   8   8   BCC $00:C886      ; After decrement, an even candidate was reached from a right column. Test its ownership.
00:C85B   8   8   LDA $28           ; An odd candidate, including wrapped $FF, leaves for the saved weapon.
00:C85D   8   8   STA $0A
00:C85F   8   8   JSR $C80C         ; Append the active weapon first.
00:C862   8   8   LDA #$00
00:C864   8   8   BRA $00:C878      ; Join the inactive label path with page zero.
```

### 00:C866

Leaving reserve navigation

```asm
; Source    M   X   Instruction       Interpretation
00:C866   8   8   BIT #$01
00:C868   8   8   BEQ $00:C89F
00:C86A   8   8   INX
00:C86B   8   8   TXA
00:C86C   8   8   LSR A
00:C86D   8   8   BCS $00:C886      ; An odd incremented candidate stays in this row and needs an ownership test.
00:C86F   8   8   LDA #$1E          ; Leaving the right column or targeting an unowned slot selects the exit cursor.
00:C871   8   8   STA $0A
00:C873   8   8   JSR $C987         ; Append exit updates first on this path.
00:C876   8   8   LDA #$04
00:C878   8   8   STA $02           ; Commit either weapons zero or exit four before the label update.
00:C87A   8   8   STZ $03
00:C87C   8   8   JSR $C8D1         ; Restore the old tank appearance using the saved cursor.
00:C87F   8   8   LDA #$3C
00:C881   8   8   JSR $D415         ; Append inactive label $3C last. No return flag controls the following BRA.
00:C884   8   8   BRA $00:C898
```

### 00:C886

Tank-to-tank movement

```asm
; Source    M   X   Instruction       Interpretation
00:C886   8   8   LDA $1FB7,X
00:C889   8   8   BPL $00:C86F      ; An absent target enters the exit branch even on vertical movement.
00:C88B   8   8   TXA
00:C88C   8   8   ASL A
00:C88D   8   8   CLC
00:C88E   8   8   ADC #$16          ; Convert a valid candidate back to $16 plus twice the slot.
00:C890   8   8   STA $0A
00:C892   8   8   JSR $C8D1         ; Redraw old and new tank records only. No reserve-label append when staying on this page.
00:C895   8   8   JSR $C8E9
00:C898   8   8   LDA #$1C          ; All movement routes replace A with $1C before feedback.
00:C89A   8   8   JSL $01802B
00:C89E   8   8   RTS
```

### 00:C89F

No movement and optional transfer

```asm
; Source    M   X   Instruction       Interpretation
00:C89F   8   8   BIT #$40
00:C8A1   8   8   BEQ $00:C8D0      ; Require the use button.
00:C8A3   8   8   LDA $0A8E
00:C8A6   8   8   BNE $00:C8D0      ; Require zero at $0A8E.
00:C8A8   8   8   LDA $09FF
00:C8AB   8   8   AND #$7F
00:C8AD   8   8   CMP $1FD2
00:C8B0   8   8   BEQ $00:C8D0      ; Equal masked health and capacity rejects use.
00:C8B2   8   8   STZ $2D
00:C8B4   8   8   LDA $1FB7,X
00:C8B7   8   8   AND #$1F          ; Transfer reads five bits. Display helpers read four.
00:C8B9   8   8   BEQ $00:C8D0
00:C8BB   8   8   STX $2C
00:C8BD   8   8   CMP #$0E
00:C8BF   8   8   BNE $00:C8C4      ; Only exactly fourteen doubles the step budget.
00:C8C1   8   8   INC $2D
00:C8C3   8   8   ASL A
00:C8C4   8   8   STA $2B
00:C8C6   8   8   LDA #$02
00:C8C8   8   8   STA $2A           ; Set cadence two, lock Start and select the transfer action.
00:C8CA   8   8   STA $34
00:C8CC   8   8   LDA #$02
00:C8CE   8   8   STA $03
00:C8D0   8   8   RTS
```

### 00:C8D1

Old tank preparation

```asm
; Source    M   X   Instruction       Interpretation
00:C8D1   8   8   LDA $36           ; Use the previous cursor +$36.
00:C8D3   8   8   SEC
00:C8D4   8   8   SBC #$16
00:C8D6   8   8   LSR A
00:C8D7   8   8   TAX
00:C8D8   8   8   LDA $1FB7,X
00:C8DB   8   8   AND #$0F
00:C8DD   8   8   TAY
00:C8DE   8   8   CMP #$0F
00:C8E0   8   8   BCC $00:C8E4      ; Clamp a low nibble of fifteen to fourteen.
00:C8E2   8   8   LDY #$0E
00:C8E4   8   8   LDA #$38
00:C8E6   8   8   JMP $D4AF         ; Tail into the paired writer with inactive attribute $38.
```

### 00:C8E9

Selected tank preparation

```asm
; Source    M   X   Instruction       Interpretation
00:C8E9   8   8   LDA $0A           ; Use the new cursor +$0A.
00:C8EB   8   8   SEC
00:C8EC   8   8   SBC #$16
00:C8EE   8   8   LSR A
00:C8EF   8   8   TAX
00:C8F0   8   8   LDA $1FB7,X
00:C8F3   8   8   AND #$0F
00:C8F5   8   8   TAY
00:C8F6   8   8   CMP #$0F
00:C8F8   8   8   BCC $00:C8FC      ; Same low-nibble cap.
00:C8FA   8   8   LDY #$0E
00:C8FC   8   8   LDA #$2C
00:C8FE   8   8   JMP $D4AF         ; Use selected attribute $2C for the slot. This differs from the label attribute.
```

### 00:C901

Transfer action avoids the label writer

```asm
; Source    M   X   Instruction       Interpretation
00:C901   8   8   DEC $2A
00:C903   8   8   BNE $00:C936      ; Count down from two. Intervening calls still refresh health and slot displays.
00:C905   8   8   LDA #$02
00:C907   8   8   STA $2A
00:C909   8   8   LDA #$15
00:C90B   8   8   JSL $01802B
00:C90F   8   8   LDA $09FF
00:C912   8   8   CMP $1FD2
00:C915   8   8   BEQ $00:C91B      ; At capacity bypass the health increment but still decrement the remaining budget.
00:C917   8   8   INC A
00:C918   8   8   STA $09FF
00:C91B   8   8   DEC $2B
00:C91D   8   8   LDA $2D
00:C91F   8   8   BEQ $00:C926
00:C921   8   8   LDA $2B
00:C923   8   8   LSR A
00:C924   8   8   BCC $00:C92B      ; A full tank spends energy only on odd remaining counts.
00:C926   8   8   LDX $2C
00:C928   8   8   DEC $1FB7,X
00:C92B   8   8   LDA $2B
00:C92D   8   8   BNE $00:C936      ; Only the final step repacks and unlocks.
00:C92F   8   8   JSR $CEAC
00:C932   8   8   STZ $34
00:C934   8   8   STZ $03
00:C936   8   8   LDA #$30
00:C938   8   8   JSR $D521
00:C93B   8   8   JSR $D485         ; The slot scan is called instead of the shared label writer.
00:C93E   8   8   RTS
```

### 00:C93F

Exit to weapons

```asm
; Source    M   X   Instruction       Interpretation
00:C93F   8   8   LDA $0A13         ; Right restores the saved weapon before Left can be tested. This route leaves the label inactive.
00:C942   8   8   BIT #$01
00:C944   8   8   BEQ $00:C951
00:C946   8   8   LDA $28
00:C948   8   8   STA $0A
00:C94A   8   8   JSR $C80C
00:C94D   8   8   LDA #$00
00:C94F   8   8   BRA $00:C968
```

### 00:C951

Exit to reserves

```asm
; Source    M   X   Instruction       Interpretation
00:C951   8   8   BIT #$02
00:C953   8   8   BEQ $00:C975      ; Without Left, tail into the common update.
00:C955   8   8   LDA $1FB7
00:C958   8   8   BPL $00:C946      ; Missing first slot falls back to the saved weapon.
00:C95A   8   8   LDA #$16
00:C95C   8   8   STA $0A
00:C95E   8   8   JSR $C8E9         ; Append the selected first slot before the label. This reverses their order at $C7BB.
00:C961   8   8   LDA #$30
00:C963   8   8   JSR $D415         ; Append the active label $30.
00:C966   8   8   LDA #$02          ; Replace A with page two. The weapon path supplied zero.
00:C968   8   8   STA $02
00:C96A   8   8   STZ $03
00:C96C   8   8   JSR $C978         ; Clear the old exit highlight after committing the page.
00:C96F   8   8   LDA #$1C
00:C971   8   8   JSL $01802B       ; Change feedback follows both destinations.
00:C975   8   8   JMP $CF2E
```

### 00:C978

Deactivate exit

```asm
; Source    M   X   Instruction       Interpretation
00:C978   8   8   LDX #$16          ; Offset $16 here denotes display row eleven, separate from the reserve cursor offset with the same number.
00:C97A   8   8   LDA #$3C
00:C97C   8   8   JSR $D373
00:C97F   8   8   LDA #$34
00:C981   8   8   JSR $D3C9
00:C984   8   8   SEP #$20
00:C986   8   8   RTS
```

### 00:C987

Activate exit

```asm
; Source    M   X   Instruction       Interpretation
00:C987   8   8   LDX #$16          ; Same row, active label and icon attributes.
00:C989   8   8   LDA #$30
00:C98B   8   8   JSR $D373
00:C98E   8   8   LDA #$28
00:C990   8   8   JSR $D3C9
00:C993   8   8   SEP #$20
00:C995   8   8   RTS
```

### 00:D2D7

Weapon meter record size

```asm
; Source    M   X   Instruction       Interpretation
00:D2D7   8   8   PHX               ; Preserve the row offset, start an inline record and specify eighteen payload bytes.
00:D2D8   8   8   STA $0004
00:D2DB   8   8   STY $0000
00:D2DE   8   8   LDY $00A5
00:D2E1   8   8   LDA #$80
00:D2E3   8   8   STA $0600,Y
00:D2E6   8   8   LDA #$12
00:D2E8   8   8   STA $0603,Y
```

### 00:D365

Weapon meter publication

```asm
; Source    M   X   Instruction       Interpretation
00:D365   8   8   LDA $00A5         ; The meter adds $16 bytes to the end and restores the row offset.
00:D368   8   8   CLC
00:D369   8   8   ADC #$16
00:D36B   8   8   STA $00A5
00:D36E   8   8   PLX
00:D36F   8   8   LDA $0004
00:D372   8   8   RTS
```

### 00:D373

Configurable label header

```asm
; Source    M   X   Instruction       Interpretation
00:D373   8   8   PHX               ; Unlike the reserve writer, save the caller row offset on the stack.
00:D374   8   8   STA $0001
00:D377   8   8   TXY
00:D378   8   8   LDX $00A5
00:D37B   8   8   STX $0002         ; Remember the original queue offset and zero a byte counter.
00:D37E   8   8   STZ $0003
00:D381   8   8   LDA #$80
00:D383   8   8   STA $0600,X
00:D386   8   8   REP #$20
00:D388  16   8   LDA $9FD8,Y       ; Look up the destination by even row offset.
00:D38B  16   8   STA $0601,X
00:D38E  16   8   LDA $A010,Y       ; Read a bank-local source pointer from a second word table.
00:D391  16   8   STA $0010
00:D394  16   8   PHD
00:D395  16   8   LDA #$0000
00:D398  16   8   TCD               ; Use D zero so ($10),Y reads the temporary pointer, then select byte A.
00:D399  16   8   SEP #$20
00:D39B   8   8   LDY #$00
```

### 00:D39D

Variable label loop

```asm
; Source    M   X   Instruction       Interpretation
00:D39D   8   8   LDA ($10),Y       ; Count each nonzero source byte, appending two bytes per item beyond the header.
00:D39F   8   8   BEQ $00:D3B2
00:D3A1   8   8   STA $0604,X
00:D3A4   8   8   LDA $0001
00:D3A7   8   8   STA $0605,X
00:D3AA   8   8   INY
00:D3AB   8   8   INX
00:D3AC   8   8   INX
00:D3AD   8   8   INC $0003
00:D3B0   8   8   BRA $00:D39D
```

### 00:D3B2

Variable label completion

```asm
; Source    M   X   Instruction       Interpretation
00:D3B2   8   8   TXA
00:D3B3   8   8   CLC
00:D3B4   8   8   ADC #$04
00:D3B6   8   8   STA $00A5         ; Publish the end including the four-byte header.
00:D3B9   8   8   LDX $0002
00:D3BC   8   8   LDA $0003
00:D3BF   8   8   ASL A
00:D3C0   8   8   STA $0603,X       ; Backfill the actual payload length as twice the count. The reserve routine instead writes a fixed ten before its loop.
00:D3C3   8   8   PLD
00:D3C4   8   8   PLX               ; Restore X and return the low attribute byte.
00:D3C5   8   8   LDA $0001
00:D3C8   8   8   RTS
```

### 00:D3C9

Paired icon headers

```asm
; Source    M   X   Instruction       Interpretation
00:D3C9   8   8   STA $0001         ; Place two four-byte payload descriptors at the start and eight bytes later.
00:D3CC   8   8   STZ $0000
00:D3CF   8   8   LDY $00A5
00:D3D2   8   8   LDA #$80
00:D3D4   8   8   STA $0600,Y
00:D3D7   8   8   STA $0608,Y
00:D3DA   8   8   LDA #$04
00:D3DC   8   8   STA $0603,Y
00:D3DF   8   8   STA $060B,Y
```

### 00:D3E2

Paired icon destinations

```asm
; Source    M   X   Instruction       Interpretation
00:D3E2   8   8   REP #$20          ; Use an even row displacement to read the destination. Add $20 words for the second header.
00:D3E4  16   8   LDA $9FC0,X
00:D3E7  16   8   STA $0601,Y
00:D3EA  16   8   CLC
00:D3EB  16   8   ADC #$0020
00:D3EE  16   8   STA $0609,Y
```

### 00:D408

Paired icon publication

```asm
; Source    M   X   Instruction       Interpretation
00:D408  16   8   SEP #$20          ; Publish a total of sixteen bytes, restore low A and return before $D415. There is no fallthrough.
00:D40A   8   8   TYA
00:D40B   8   8   CLC
00:D40C   8   8   ADC #$10
00:D40E   8   8   STA $00A5
00:D411   8   8   LDA $0001
00:D414   8   8   RTS
```

### 00:D485

Batch tank scan

```asm
; Source    M   X   Instruction       Interpretation
00:D485   8   8   LDX #$00
00:D487   8   8   LDA $1FB7,X
00:D48A   8   8   BPL $00:D4AE      ; Stop at the first byte without bit 7. This scan assumes an owned prefix.
00:D48C   8   8   AND #$0F
00:D48E   8   8   TAY
00:D48F   8   8   CMP #$0F
00:D491   8   8   BCC $00:D495      ; Use the same four-bit cap as the individual slot preparation.
00:D493   8   8   LDY #$0E
00:D495   8   8   PHX
00:D496   8   8   TXA
00:D497   8   8   ASL A
00:D498   8   8   CLC
00:D499   8   8   ADC #$16
00:D49B   8   8   CMP $0A           ; Compare the candidate cursor with direct-page +$0A. Which physical byte this denotes depends on D.
00:D49D   8   8   BNE $00:D4A3
00:D49F   8   8   LDA #$2C          ; Select the current slot.
00:D4A1   8   8   BRA $00:D4A5
```

### 00:D4A3

Batch slot loop

```asm
; Source    M   X   Instruction       Interpretation
00:D4A3   8   8   LDA #$38          ; Use inactive attribute for a noncurrent slot.
00:D4A5   8   8   JSR $D4AF
00:D4A8   8   8   PLX               ; Recover the slot index preserved at $D495.
00:D4A9   8   8   INX
00:D4AA   8   8   CPX #$04          ; Limit the batch to four slots.
00:D4AC   8   8   BNE $00:D487
00:D4AE   8   8   RTS
```

### 00:D4AF

Single slot header pair

```asm
; Source    M   X   Instruction       Interpretation
00:D4AF   8   8   STA $0006         ; Inputs A = attribute, Y = capped count, X = slot ordinal.
00:D4B2   8   8   STY $0000
00:D4B5   8   8   TXA
00:D4B6   8   8   ASL A             ; Double the slot to address four destination words.
00:D4B7   8   8   TAX
00:D4B8   8   8   LDY $00A5
00:D4BB   8   8   LDA #$80
00:D4BD   8   8   STA $0600,Y
00:D4C0   8   8   STA $0608,Y       ; Place the second header eight bytes after the first.
00:D4C3   8   8   REP #$20
00:D4C5  16   8   LDA $9FA2,X
00:D4C8  16   8   STA $0601,Y
00:D4CB  16   8   CLC
00:D4CC  16   8   ADC #$0020        ; Advance one row, $20 VRAM words.
00:D4CF  16   8   STA $0609,Y
00:D4D2  16   8   SEP #$20
00:D4D4   8   8   LDA #$04
00:D4D6   8   8   STA $0603,Y
00:D4D9   8   8   STA $060B,Y       ; Each record contains four payload bytes.
```

### 00:D519

Single slot publication

```asm
; Source    M   X   Instruction       Interpretation
00:D519   8   8   TYA               ; Add sixteen bytes for the pair. A returns the resulting cursor. X holds the doubled slot.
00:D51A   8   8   CLC
00:D51B   8   8   ADC #$10
00:D51D   8   8   STA $00A5
00:D520   8   8   RTS
```

### 00:801A

Copy NMI code and select the gameplay data bank

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08
00:801C   8   8   PHA
00:801D   8   8   PLB               ; Set DBR to $08 for the source copy.
00:801E   8   8   REP #$30
00:8020  16  16   LDA #$8623
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000
00:8027  16  16   AND #$FFFE
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X       ; Read source words in descending order.
00:802E  16  16   STA $7E2000,X     ; Copy into $7E:2000. The inline reader stored at $08:827F runs at $7E:227F.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B
00:8036  16  16   SEP #$30
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install data bank $06. Bank-zero code operands still use the program bank.
```

### 08:8000

NMI source for runtime $7E:2000

Executed from `7E:2000` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8000  7E:2000   8   8   REP #$38          ; Normalize both widths and clear decimal mode irrespective of interrupted status.
08:8002  7E:2002  16  16   PHA
08:8003  7E:2003  16  16   PHX
08:8004  7E:2004  16  16   PHY
08:8005  7E:2005  16  16   PHD
08:8006  7E:2006  16  16   PHB
08:8007  7E:2007  16  16   LDA #$0000
08:800A  7E:200A  16  16   TCD               ; Set D = 0 so direct-page $A5 is the same byte as the producer absolute $00A5.
08:800B  7E:200B  16  16   SEP #$30
08:800D  7E:200D   8   8   LDA #$06
08:800F  7E:200F   8   8   PHA
08:8010  7E:2010   8   8   PLB               ; Set DBR $06.
08:8011  7E:2011   8   8   STZ $1E18
08:8014  7E:2014   8   8   INC $09CF
08:8017  7E:2017   8   8   LDA $4210
08:801A  7E:201A   8   8   LDA #$01
08:801C  7E:201C   8   8   STA $4200
08:801F  7E:201F   8   8   LDA #$80
08:8021  7E:2021   8   8   STA $2100
08:8024  7E:2024   8   8   JSR $22E0         ; Use a short call in runtime bank $7E.
```

### 08:82E0

Relocated display selection

Executed from `7E:22E0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82E0  7E:22E0   8   8   LDX #$04
08:82E2  7E:22E2   8   8   LDA $09D5
08:82E5  7E:22E5   8   8   BNE $08:82EF      ; Nonzero $09D5 forces offset four. Otherwise read $09D1.
08:82E7  7E:22E7   8   8   LDA $C3
08:82E9  7E:22E9   8   8   STA $4200
08:82EC  7E:22EC   8   8   LDX $09D1
08:82EF  7E:22EF   8   8   JMP ($22F2,X)     ; Use a runtime word table at $7E:22F2.
```

### 08:82F8

Normal interrupt path

Executed from `7E:22F8` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82F8  7E:22F8   8   8   STZ $09D2
08:82FB  7E:22FB   8   8   LDA #$60
08:82FD  7E:22FD   8   8   STA $4207
08:8300  7E:2300   8   8   STA $4209
08:8303  7E:2303   8   8   LDA $09CE
08:8306  7E:2306   8   8   ORA $09D0
08:8309  7E:2309   8   8   BNE $08:832B      ; Either pending flag skips this normal queue service.
08:830B  7E:230B   8   8   JSR $2043
08:830E  7E:230E   8   8   JSR $219D         ; Run the transfer handler in WRAM.
08:8311  7E:2311   8   8   JSR $2388
```

### 08:8332

Alternate gated entry

Executed from `7E:2332` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8332  7E:2332   8   8   BRA $08:8303      ; Go directly to the same two-flag test.
```

### 08:833F

Forced display path

Executed from `7E:233F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:833F  7E:233F   8   8   JSR $2043         ; This alternative calls the same transfer handler without that preceding two-flag branch.
08:8342  7E:2342   8   8   JSR $219D
```

### 08:819D

Beginning of transfer handler

Executed from `7E:219D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:819D  7E:219D   8   8   LDA $A3           ; A zero fill mask jumps ahead to the descriptor check. The fill path also joins there.
08:819F  7E:219F   8   8   BNE $08:81A4
08:81A1  7E:21A1   8   8   JMP $2236
```

### 08:8234

Width normalization after fills

Executed from `7E:2234` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8234  7E:2234   8  16   SEP #$30          ; Use byte indices again before the small buffers.
```

### 08:8236

Previous queue gate

Executed from `7E:2236` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8236  7E:2236   8   8   JSR $25D6         ; The external-source queue precedes the inline one. When empty it jumps straight to $7E:227F.
08:8239  7E:2239   8   8   LDA $A4
08:823B  7E:223B   8   8   BEQ $08:827F
```

### 08:827A

Join after a nonempty descriptor drain

Executed from `7E:227A` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:827A  7E:227A   8   8   STZ $A4           ; Only this predecessor clears the descriptor end and companion byte.
08:827C  7E:227C   8   8   STZ $1F38
```

### 08:827F

Inline queue start, runtime $7E:227F

Executed from `7E:227F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:827F  7E:227F   8   8   LDA $A5
08:8281  7E:2281   8   8   BEQ $08:82CC      ; End zero bypasses the entire inline queue.
08:8283  7E:2283   8   8   LDA #$01
08:8285  7E:2285   8   8   STA $4300         ; Select mode one on channel zero.
08:8288  7E:2288   8   8   LDA #$18
08:828A  7E:228A   8   8   STA $4301         ; Start at the low data port $2118.
08:828D  7E:228D   8   8   CLC               ; Clear carry once before the first record.
08:828E  7E:228E   8   8   LDX #$00
```

### 08:8290

Drain inline records in order

Executed from `7E:2290` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8290  7E:2290   8   8   LDA $0600,X
08:8293  7E:2293   8   8   STA $2115         ; Use the mode byte from the producer.
08:8296  7E:2296   8   8   LDA $0601,X
08:8299  7E:2299   8   8   STA $2116         ; Set the two destination address bytes from header offsets one and two.
08:829C  7E:229C   8   8   LDA $0602,X
08:829F  7E:229F   8   8   STA $2117
08:82A2  7E:22A2   8   8   LDA $0603,X
08:82A5  7E:22A5   8   8   STA $4305         ; Read the payload byte count and clear its high byte.
08:82A8  7E:22A8   8   8   STZ $4306
08:82AB  7E:22AB   8   8   INX
08:82AC  7E:22AC   8   8   INX
08:82AD  7E:22AD   8   8   INX
08:82AE  7E:22AE   8   8   INX
08:82AF  7E:22AF   8   8   STX $4302         ; Four increments place X on the data immediately following the header.
08:82B2  7E:22B2   8   8   LDA #$06
08:82B4  7E:22B4   8   8   STA $4303
08:82B7  7E:22B7   8   8   STZ $4304         ; A1B0 is zero, so A1T0H = $06 selects the page at $00:0600.
08:82BA  7E:22BA   8   8   LDA #$01
08:82BC  7E:22BC   8   8   STA $420B         ; Start channel zero before advancing the cursor.
08:82BF  7E:22BF   8   8   TXA
08:82C0  7E:22C0   8   8   ADC $05FF,X       ; Read the prior length at payload offset minus one. For the reserve label this adds ten after the four-byte header.
08:82C3  7E:22C3   8   8   BCS $08:82C3      ; A carry holds on this branch. Normal in-range records reach the comparison.
08:82C5  7E:22C5   8   8   TAX
08:82C6  7E:22C6   8   8   CPX $A5
08:82C8  7E:22C8   8   8   BNE $08:8290      ; Continue on inequality. A below-end CPX leaves carry clear for the next ADC.
08:82CA  7E:22CA   8   8   STZ $A5           ; Clear the published end on equality.
08:82CC  7E:22CC   8   8   JMP $244E         ; Tail into the separate large inline queue at $7E:244E.
```

## Sources

- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-sub-tanks.md`
- `docs/parity/native-code/x3/x3-service-7e219d.md`
- `docs/parity/pause-menus/x3-navigation.csv`
- `tools/PauseMenuExtractor/Program.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuController.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuRaster.cs`
- `XSharp.Tests/X3PauseMenuTests.cs`

## Open questions

- Static CPU review and cursor comparison only. No new gameplay trace, build, display comparison or test execution. The CSV contains mapped input and cursor results, not NMI timing. XSharp composes from current state, so agreement on the attribute does not establish the original write order or frame timing.
- The byte cursor must have room for the next record. A starting offset through $F1 can accommodate fourteen bytes with a representable end. The producer does not check this. The NMI path requires exact end equality. No occurrence of overflow was established.
- The opening service uses D zero and has separate scheduler yields. Its batch slot scan reads D+$0A in that context. The actual value of that scratch byte was not tracked. Normal table reads assume DBR $06. Near calls in an $80 program-bank mirror would retain that mirror, while NMI short operands are explicitly resolved in $7E.
