# X1 — Flamer from the stage 05 crossing to the fourth link

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Static analysis connects the stage 05 type 2 event $04 to type 0 carrier $0F and enemy $38. No type 0 $0F or type 3 $38 record appeared in the thirteen stage lists. Parameters 05 and 06 select complementary crossings. A returning carrier consumes a one-shot opportunity to allocate a mounted body. Any occupied enemy $38, including a fading link, vetoes that attempt. New bodies receive a slot address but no initial position from this producer. The attack test uses the previous position. The first carrier read occurs in the common body path on a later dispatch. XSharp models the attack and delayed follow, while the optional Carrier reference in Flamer.cs does not by itself establish this producer or the admission check. In test_x1_flamer_handoff, X=1599→1600 at stage 05 event 41 creates twelve carriers. After ten hidden ordinary sweeps, camera X=1728 admits $1838 first, while X=1729 lets $1808 win earlier in slot order. A pre-existing $38 link alone vetoes the request. A full pool of other IDs reaches allocation but fails. Either consumes the opportunity. At X=1728, Y=640 and player (1900,695), t0 is the first admitted sweep, including body initialization. The four link slots first initialize at t4,5,21,37 and reach hold at t5,21,37,53. All fade at t83, the body reloads 60 at t84 and all four slots are clear at t94. test_x1_platform_contacts executes the two calls beginning at $83:F186 with a standing player box installed by the idle initializer. Platform +$20 selects $86:DAFB then $86:DAFF (file $035AFB..035B02, four bytes per descriptor). At the upper inclusive edge, $84:AB77 can establish support at player Y=-23 relative to the platform and horizontal separation up to 30. The independent $84:AB4C can publish $0BD4.7 at horizontal separation up to 38 inside its own vertical interval. The earlier check resolves equal penetrations vertically and limits correction to eight integer pixels. A saved rider first receives the integer displacement unless $0BD3 or $0BD4 has bit two set. The default airport_lifts deck in PathPlatformPoint has half width 24, half height 5 and Y offset −5. It matches only the primary dimensions. The second check shifts down by five pixels.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 trigger $04 | +$02 | 1 | Previous sign latch. Negative is encoded as 2, nonnegative as 0. The latter reset also clears +$03. | `81:F93F`, `81:F941`, `81:F951`, `81:F960` |
| Type 2 trigger $04 | +$0B | 1 | Crossing action selector. Stage 05 records $85:92DF, $92E6 and $92ED carry 05 at X=1600. Records $85:9349 and $9357 carry 06 at X=3424. The first set admits on N clear, the second on N set. | `81:F953`, `81:F962`, `81:F96A` |
| Low WRAM | $1628 | 768 | Sixteen type 0 records of $30 bytes. A free record needs both leading bytes zero. Group removal clears four bytes. | `80:D2F6`, `80:D30B`, `81:FB48`, `81:FB4B`, `82:82BE` |
| Low WRAM | $0E68 | 960 | Fifteen regular records of $40 bytes. The same allocation budget covers the body, all links and other enemies. | `80:D502`, `80:D512`, `82:8326`, `84:A1D8` |
| Carrier $0F direct page | +$01 | 1 | Even byte offset 00..0A. Initial phase selected by the subtype. Phases 4 and 8 share a routine. | `83:F137`, `83:F1C5`, `83:F226`, `83:F26F`, `83:F278` |
| Carrier $0F direct page | +$02 | 1 | Entry latch for movement and pause states. | `83:F1FF`, `83:F203`, `83:F258`, `83:F273` |
| Carrier $0F direct page | +$0A | 1 | The carrier changes its ID to $38 only across the scan, then restores $0F. | `81:FB28`, `83:F15B`, `83:F163` |
| Carrier $0F direct page | +$0B | 1 | Position and phase selector. The producer can attempt all values from eleven down to zero. | `81:FB2C`, `83:F1C0` |
| Carrier $0F direct page | +$1C | 2 | Signed 8.8 vertical speed subtracted from position. One pixel per moving update. | `83:F210`, `83:F23E`, `82:8263` |
| Carrier $0F direct page | +$1E | 1 | Thirty-dispatch pause counter. | `83:F263`, `83:F26B` |
| Carrier $0F direct page | +$1F | 1 | Outside counter. It saturates at 128 from reset and clears before the admission test. | `83:F1AE`, `83:F146`, `83:F14C`, `83:F14F`, `83:F153` |
| Carrier $0F direct page | +$29 | 2 | Vertical center. The two turning points are center minus and plus 64. | `83:F1E3`, `83:F220`, `83:F24E` |
| ROM bank $86 | $DB03 | 22 | Eleven distinct X words precede the center table. Index eleven aliases $DB19 and yields X=$02D8. | `83:F1DB` |
| ROM bank $86 | $DB19 | 22 | Eleven center words precede the offset table. At index eleven the read begins at $DB2F and yields zero. | `83:F1E0` |
| ROM bank $86 | $DB2F | 11 | The eleven zero offsets are followed by phase data. The twelfth offset aliases the first phase byte 2. | `83:F1C7` |
| ROM bank $86 | $DB3A | 12 | For the twelve producer indices the bytes alternate 2 and 6. Subtype eleven therefore starts in descent at Y=2. | `83:F1C2` |
| Enemy $38 direct page | +$00 | 1 | Activity. Separate tests read the entire activity and state word when searching for a free slot. | `83:F16F`, `83:E04F`, `83:E0FF`, `82:8326` |
| Enemy $38 direct page | +$01 | 1 | Even byte offset into six handlers. Body uses 0, 2, 4. A newly created link also enters at 0, then uses 6, 8, 10. | `83:DF83`, `82:827F`, `83:DFF9`, `83:E05E`, `83:E07C`, `83:E130`, `83:E157` |
| Enemy $38 direct page | +$05 | 2 | Integer X. Carrier follow and link placement leave +$04 untouched. | `83:E027`, `83:E093`, `83:E1A4` |
| Enemy $38 direct page | +$08 | 2 | Integer Y. Initial history precedes the first carrier read. | `83:DFB3`, `83:E038`, `83:E09C`, `83:E0AC`, `83:E1B8` |
| Enemy $38 direct page | +$0A | 1 | Enemy class ID $38 for body and all links. | `83:F174`, `83:E054`, `83:E104`, `80:D556` |
| Enemy $38 direct page | +$0B | 1 | Bit 7 indicates a mounted body when the low seven bits are zero. Produced links use exact subtypes 1 through 4. | `83:F179`, `83:DFA2`, `83:E059`, `83:E088`, `83:E0F3`, `83:E10A` |
| Enemy $38 direct page | +$0C | 2 | On a mounted body, raw carrier address. On links, the original body address. The ordinary removal path treats this word as a placement claim instead. | `83:F17F`, `83:DFCD`, `83:E067`, `83:E08E`, `83:E10F`, `83:E114`, `83:E13B`, `83:E18E`, `83:E1B2`, `82:838B` |
| Enemy $38 direct page | +$0F | 1 | Negative animation status ends the fade on the current update. | `83:E16F` |
| Enemy $38 direct page | +$11 | 1 | Bit 6 selects the sign of horizontal displacement. The body recomputes it while waiting. Links merge it once at creation. | `83:DF81`, `83:E001`, `83:E0DA`, `83:E188`, `84:ACB0` |
| Enemy $38 direct page | +$20 | 2 | Bounds pointer in the normal data bank. Body record is (3,0,12,11) and link record is (0,0,5,5). | `83:DFB1`, `83:E015` |
| Enemy $38 direct page | +$26 | 1 | Contact value 3 for the body or 2 for a link. | `83:DFC1`, `83:DFEB` |
| Enemy $38 direct page | +$27 | 1 | Initial health 6 for body and 1 for a link. Link validity does not test this field in the owner. | `83:DFC5`, `83:DFE5` |
| Enemy $38 direct page | +$30 | 1 | Cleared by shared setup and set to one on a valid link. | `82:829F`, `83:DFE7` |
| Enemy $38 direct page | +$33 | 8 | Four integer Y samples ordered newest first. Part n reads sample n minus one and subtracts three pixels. | `83:DFB5`, `83:DFBB`, `83:E0A2`, `83:E0A6`, `83:E0AA`, `83:E0AE`, `83:E1AE`, `83:E1B2` |
| Enemy $38 direct page | +$3B | 1 | Body wait, firing time, link extension or hold duration depending on state. Wait tests before decrement, the other three decrement first. | `83:DFAA`, `83:DFEF`, `83:E00A`, `83:E01C`, `83:E062`, `83:E076`, `83:E086`, `83:E0EF`, `83:E12C`, `83:E137` |
| Enemy $38 direct page | +$3C | 1 | Extension in pixels. The intended chain finishes at 16, 32, 48 and 64 before the fixed eight-pixel offset. | `83:E00E`, `83:E0EA`, `83:E119`, `83:E180` |
| Enemy $38 direct page | +$3E | 1 | Saved mask from the initial flags, reapplied on every dispatch. | `83:DF7F`, `83:DF9C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `85:82CC` | `A8 91` | `85` | `85:91A8` | `80:DB9D` | Stage 05 source stream in bank $85. |
| `80:F5B8` | `0A F6` | `80` | `80:F60A` | `80:D3C1` | Type 2 ID $04. |
| `80:F354` | `A7 F3` | `80` | `80:F3A7` | `80:D358` | Type 0 ID $0F. |
| `80:F963` | `DF FA` | `80` | `80:FADF` | `80:D55A` | Type 3 ID $38. |
| `81:F930` | `34 F9` | `81` | `81:F934` | `81:F921` | Initialize the sign latch. |
| `81:F932` | `41 F9` | `81` | `81:F941` | `81:F921` | Run with the current latch. |
| `81:F946` | `4A F9` | `81` | `81:F94A` | `81:F943` | Watch for negative. |
| `81:F948` | `5B F9` | `81` | `81:F95B` | `81:F943` | Watch for nonnegative. |
| `81:F980` | `33 FB` | `81` | `81:FB33` | `81:F957` | Parameter 05 removes the group on N set. |
| `81:F982` | `F7 FA` | `81` | `81:FAF7` | `81:F957` | Parameter 06 creates on N set. |
| `81:F998` | `F7 FA` | `81` | `81:FAF7` | `81:F966` | Parameter 05 creates the group on N clear. |
| `81:F99A` | `33 FB` | `81` | `81:FB33` | `81:F966` | Parameter 06 removes on N clear. |
| `83:F19E` | `AA F1` | `83` | `83:F1AA` | `83:F139` | Carrier setup. |
| `83:F1A0` | `FF F1` | `83` | `83:F1FF` | `83:F139` | Upper travel. |
| `83:F1A2` | `5B F2` | `83` | `83:F25B` | `83:F139` | Pause above center. |
| `83:F1A4` | `2D F2` | `83` | `83:F22D` | `83:F139` | Lower travel. |
| `83:F1A6` | `5B F2` | `83` | `83:F25B` | `83:F139` | Pause below center. |
| `83:F1A8` | `76 F2` | `83` | `83:F276` | `83:F139` | Restart the cycle. |
| `83:DF88` | `94 DF` | `83` | `83:DF94` | `83:DF85` | Initialize a body or link. |
| `83:DF8A` | `18 E0` | `83` | `83:E018` | `83:DF85` | Wait and test range. |
| `83:DF8C` | `76 E0` | `83` | `83:E076` | `83:DF85` | Firing countdown. |
| `83:DF8E` | `EA E0` | `83` | `83:E0EA` | `83:DF85` | Extend a link. |
| `83:DF90` | `34 E1` | `83` | `83:E134` | `83:DF85` | Hold a link. |
| `83:DF92` | `6B E1` | `83` | `83:E16B` | `83:DF85` | Finish the fade. |
| `83:DFAF` | `4E D1` | `86` | `86:D14E` | `83:DFAE` | Body bounds word stored at +$20. |
| `83:E013` | `52 D1` | `86` | `86:D152` | `83:E012` | Link bounds word stored at +$20. |
| `83:F187` | `FB DA` | `86` | `86:DAFB` | `83:F186` | First carrier bounds word. |
| `83:F190` | `FF DA` | `86` | `86:DAFF` | `83:F18F` | Second carrier bounds word. |
| `80:F60B` | `1A F9 81` | encoded | `81:F91A` | `80:F60A` | Type 2 crossing handler. |
| `81:FB1E` | `B9 82 82` | encoded | `82:82B9` | `81:FB1D` | Find a type 0 slot. |
| `80:F3A8` | `37 F1 83` | encoded | `83:F137` | `80:F3A7` | Run a carrier. |
| `83:F15E` | `D0 A1 84` | encoded | `84:A1D0` | `83:F15D` | Count regular enemy IDs. |
| `83:F16A` | `21 83 82` | encoded | `82:8321` | `83:F169` | Find a slot for the mounted body. |
| `80:FAE0` | `7F DF 83` | encoded | `83:DF7F` | `80:FADF` | Run a body or link. |
| `83:DF95` | `7D 82 82` | encoded | `82:827D` | `83:DF94` | Initialize regular enemy defaults. |
| `83:DFE0` | `98 83 82` | encoded | `82:8398` | `83:DFDF` | Reject an invalid link. |
| `83:E019` | `9B AC 84` | encoded | `84:AC9B` | `83:E018` | Update facing. |
| `83:E04A` | `21 83 82` | encoded | `82:8321` | `83:E049` | Find a slot for part one. |
| `83:E0D1` | `87 83 82` | encoded | `82:8387` | `83:E0D0` | Release a normal body. |
| `83:E0D5` | `98 83 82` | encoded | `82:8398` | `83:E0D4` | Release a mounted body. |
| `83:E0FA` | `21 83 82` | encoded | `82:8321` | `83:E0F9` | Find a slot for the successor. |
| `83:E0ED` | `7B E1` | `83` | `83:E17B` | `83:E0EC` | Position an extending link. |
| `83:E135` | `7B E1` | `83` | `83:E17B` | `83:E134` | Position a holding link. |
| `83:E174` | `98 83 82` | encoded | `82:8398` | `83:E173` | Release a faded link. |
| `83:F141` | `6E 80 82` | encoded | `82:806E` | `83:F140` | Evaluate the carrier window. |
| `83:E0DD` | `6E 80 82` | encoded | `82:806E` | `83:E0DC` | Evaluate the body window. |
| `83:F215` | `5D 82 82` | encoded | `82:825D` | `83:F214` | Subtract a positive speed. |
| `83:F243` | `5D 82 82` | encoded | `82:825D` | `83:F242` | Subtract a negative speed. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DB03` | `035B03` | `83:F1DB` | 11 | 2 | 2 | 22 | Eleven distinct X coordinates. Carrier ordinal 11 actually reads the next column’s first word at $DB19, already credited below. |
| `86:DB19` | `035B19` | `83:F1E0` | 11 | 2 | 2 | 22 | Y anchors copied to +$29. The twelfth word overlaps the first two Y offsets at $DB2F. It is zero. |
| `86:DB2F` | `035B2F` | `83:F1C7` | 11 | 1 | 1 | 11 | Eleven offsets from the Y anchor. Ordinal 11 takes offset 2 from $DB3A. |
| `86:DB3A` | `035B3A` | `83:F1C2` | 12 | 1 | 1 | 12 | Initial phases 2 and 6 alternate. The actual producer includes ordinal 11 at $DB45. It starts at (728,2) and moves downward for 62 visits toward anchor +64. |
| `86:DAFB` | `035AFB` | `84:9C80`, `84:9C4E`, `84:9C59` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `86:0000`, first byte index 56059. Center offsets (0, -5), half extents (24, 5). Used by $84:AB77 for displacement and support. M16 reads both offsets. The second byte is also read separately at $84:9CCE. |
| `86:DAFF` | `035AFF` | `84:9C80`, `84:9C4E`, `84:9C59` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `86:0000`, first byte index 56063. Center offsets (0, 0), half extents (32, 4). Used by $84:AB4C for the second status check. M16 reads both offsets. The second byte is also read separately at $84:9CCE. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Default DBR for absolute data.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Reset path installs $86 in the data bank register.
```

### 80:D25A

Choose the carrier pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D25A   8   8   LDX $1F16
80:D25D   8   8   BEQ $80:D264      ; Zero selects the full type 0 sweep.
80:D25F   8   8   JSR $D316         ; Alternate path bypasses that full sweep.
80:D262   8   8   BRA $80:D267
```

### 80:D264

Carrier processing precedes the regular pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4         ; A successful allocation here can be encountered in the following enemy pass.
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; The regular pool has its own gate.
80:D26C   8   8   JSR $D51D
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Run the ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The normal update scans ascending slot addresses.
```

### 80:D2F4

Enumerate sixteen type 0 records.

```asm
; Source    M   X   Instruction       Interpretation
80:D2F4   8   8   REP #$20
80:D2F6  16   8   LDA #$1628
80:D2F9  16   8   TCD
80:D2FA  16   8   SEP #$30          ; Force both registers narrow before testing activity.
80:D2FC   8   8   LDA $00
80:D2FE   8   8   BEQ $80:D303
80:D300   8   8   JSR $D344         ; Dispatch a live carrier by type 0 ID.
80:D303   8   8   LDA $1F16
80:D306   8   8   BNE $80:D331      ; Recheck the global after a call.
80:D308   8   8   REP #$21
80:D30A  16   8   TDC
80:D30B  16   8   ADC #$0030        ; Advance by 48 bytes to an exclusive limit of $1928.
80:D30E  16   8   CMP #$1928
80:D311  16   8   BCC $80:D2F9
80:D313  16   8   SEP #$30
80:D315   8   8   RTS
```

### 80:D344

Select a type 0 controller.

```asm
; Source    M   X   Instruction       Interpretation
80:D344   8   8   REP #$20
80:D346  16   8   LDA $05
80:D348  16   8   STA $22
80:D34A  16   8   LDA $08           ; Snapshot X then Y before processing the slot.
80:D34C  16   8   STA $24
80:D34E  16   8   SEP #$20
80:D350   8   8   LDA #$80
80:D352   8   8   TRB $0E
80:D354   8   8   LDA $0A           ; Double the ID to address a program-bank word.
80:D356   8   8   ASL A
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; For $0F use $80:F354. Class 3 has a separate ID table.
```

### 80:D3B1

Enumerate type 2 events.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08
80:D3B6  16   8   TCD
80:D3B7  16   8   SEP #$30
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; The doubled event ID selects a word in the program bank. ID 4 reaches $80:F60A.
80:D3C4   8   8   REP #$21
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Advance to the next sixteen-byte slot.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6
80:D3CF  16   8   SEP #$30
80:D3D1   8   8   RTS
```

### 80:D500

Enumerate fifteen ordinary enemy records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Reset both widths per slot.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip an inactive leading byte.
80:D50C   8   8   JSR $D546
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Stride $40 through the range ending before $1228.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Dispatch an enemy with current D as its base.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the pre-update integer position.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 before dispatch.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $38 doubles to $70 and reads $80:F963.
```

### 80:DB90

Resolve the source stage stream.

```asm
; Source    M   X   Instruction       Interpretation
80:DB90   8   8   SEP #$30
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; The stage directory uses bank $85 explicitly.
80:DB96   8   8   LDA $1F7A
80:DB99   8   8   ASL A             ; Stage five doubles to ten.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Read the source pointer at $85:82CC.
80:DBA0  16   8   STA $10
80:DBA2  16   8   LDA #$F800
80:DBA5  16   8   STA $14
80:DBA7  16   8   LDA #$FA02
80:DBAA  16   8   STA $18
80:DBAC  16   8   STZ $00
80:DBAE  16   8   DEC $00
80:DBB0  16   8   REP #$30
80:DBB2  16  16   LDA ($10)
80:DBB4  16  16   AND #$00FF
80:DBB7  16  16   STA $02
80:DBB9  16  16   INC $10
80:DBBB  16  16   CMP $00
80:DBBD  16  16   BEQ $80:DC2D      ; Repeating the current column terminates the stream.
```

### 80:F3A7

Call the carrier controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F3A7   8   8   JSL $83F137       ; Type 0 ID $0F enters bank $83.
80:F3AB   8   8   RTS
```

### 80:F60A

Stage trigger veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F60A   8   8   JSL $81F91A       ; Type 2 event $04 invokes a side-change detector.
80:F60E   8   8   RTS
```

### 80:FADF

Call Flamer with both register widths narrow.

```asm
; Source    M   X   Instruction       Interpretation
80:FADF   8   8   JSL $83DF7F       ; Shared entry for bodies and links.
80:FAE3   8   8   RTS
```

### 81:F91A

Begin the side-change detector.

```asm
; Source    M   X   Instruction       Interpretation
81:F91A   8   8   PHP
81:F91B   8   8   REP #$20
81:F91D  16   8   SEP #$10
81:F91F  16   8   LDX $01           ; The two state offsets are zero and two. The accumulator is wide and X is narrow.
81:F921  16   8   JSR ($F930,X)     ; A selected action may return with different widths. The next camera helper immediately forces A16.
```

### 81:F924

Check whether the trigger remains in range.

```asm
; Source    M   X   Instruction       Interpretation
81:F924  16   8   JSL $82806E       ; Callee forces A16 on entry, then returns A8. Incoming widths vary with the chosen crossing action.
```

### 81:F928

Release out-of-range triggers.

```asm
; Source    M   X   Instruction       Interpretation
81:F928   8   8   BCC $81:F92E      ; Carry clear skips release.
81:F92A   8   8   JSL $828387       ; Clear a placement claim through the standard path.
```

### 81:F92E

Restore trigger caller status.

```asm
; Source    M   X   Instruction       Interpretation
81:F92E   8  16   PLP               ; Saved caller widths supersede the incoming widths.
```

### 81:F92F

Return to the event veneer.

```asm
; Source    M   X   Instruction       Interpretation
81:F92F   8   8   RTL               ; The normal event dispatcher uses byte registers.
```

### 81:F934

Seed the prior side before watching for a change.

```asm
; Source    M   X   Instruction       Interpretation
81:F934  16   8   LDX #$02
81:F936  16   8   STX $01           ; Set state 2.
81:F938  16   8   JSR $F96A
81:F93B  16   8   BPL $81:F941      ; Use the subtraction sign. Initial sampling suppresses an artificial crossing.
81:F93D  16   8   LDX #$02
81:F93F  16   8   STX $02
81:F941  16   8   LDX $02
81:F943  16   8   JMP ($F946,X)     ; Dispatch on the previous sign latch.
```

### 81:F94A

Act when the difference turns negative.

```asm
; Source    M   X   Instruction       Interpretation
81:F94A  16   8   JSR $F96A
81:F94D  16   8   BPL $81:F95A      ; Remain idle while N is clear.
81:F94F  16   8   LDX #$02
81:F951  16   8   STX $02           ; Use an eight-bit index write for the side latch.
81:F953  16   8   LDA $0B
81:F955  16   8   ASL A             ; A16 includes the adjacent byte. TAX retains only the low byte.
81:F956  16   8   TAX
81:F957  16   8   JSR ($F976,X)     ; Parameter 06 creates carriers. Parameter 05 clears them.
81:F95A  16   8   RTS               ; This return accepts varying widths. The caller next runs the camera helper.
```

### 81:F95B

Act when the difference becomes nonnegative.

```asm
; Source    M   X   Instruction       Interpretation
81:F95B  16   8   JSR $F96A
81:F95E  16   8   BMI $81:F969      ; Repeat without action while N is set.
81:F960  16   8   STZ $02           ; This zero store is a word at +$02, unlike the opposite latch write.
81:F962  16   8   LDA $0B
81:F964  16   8   ASL A
81:F965  16   8   TAX
81:F966  16   8   JSR ($F98E,X)     ; Parameter 05 creates carriers. Parameter 06 clears them.
81:F969  16   8   RTS               ; The selected action may also have changed M and X.
```

### 81:F96A

Select the comparison axis from the parameter.

```asm
; Source    M   X   Instruction       Interpretation
81:F96A  16   8   LDX $0B
81:F96C  16   8   LDA $E45B,X       ; Low byte at $86:E45B plus either 05 or 06 is 5. TAX truncates the word.
81:F96F  16   8   TAX
81:F970  16   8   LDA $0BA8,X
81:F973  16   8   CMP $00,X         ; For these two parameters, N is bit 15 of player X minus trigger X.
81:F975  16   8   RTS
```

### 81:FAF7

Skip creation while any carrier is present.

```asm
; Source    M   X   Instruction       Interpretation
81:FAF7  16   8   REP #$30
81:FAF9  16  16   LDX #$1628
81:FAFC  16  16   LDA $0000,X       ; Test both leading bytes.
81:FAFF  16  16   BEQ $81:FB0D
81:FB01  16  16   LDA $000A,X
81:FB04  16  16   AND #$00FF
81:FB07  16  16   CMP #$000F        ; Only the ID is compared. The high subtype byte has been masked out.
81:FB0A  16  16   BNE $81:FB0D
81:FB0C  16  16   RTS               ; Even a partial existing group suppresses a refill.
```

### 81:FB0D

Begin a descending batch after the full scan.

```asm
; Source    M   X   Instruction       Interpretation
81:FB0D  16  16   TXA
81:FB0E  16  16   CLC
81:FB0F  16  16   ADC #$0030
81:FB12  16  16   TAX
81:FB13  16  16   CMP #$1928        ; Stop before $1928.
81:FB16  16  16   BCC $81:FAFC
81:FB18  16  16   LDY #$000B        ; Start at subtype eleven. The first iteration does not predecrement.
81:FB1B  16  16   SEP #$30
81:FB1D   8   8   JSL $8282B9       ; First call has X8. Later calls have X16. The allocator forces both wide and returns A8 X16, preserving Y.
```

### 81:FB21

Create up to twelve carriers in descending subtype order.

```asm
; Source    M   X   Instruction       Interpretation
81:FB21   8  16   BNE $81:FB32      ; Stop at the first allocation failure.
81:FB23   8  16   INC $0000,X
81:FB26   8  16   LDA #$0F
81:FB28   8  16   STA $000A,X       ; Record type 0 ID $0F.
81:FB2B   8  16   TYA
81:FB2C   8  16   STA $000B,X       ; Write subtypes $0B down through zero while slots remain.
81:FB2F   8  16   DEY
81:FB30   8  16   BPL $81:FB1D      ; Y is now 16 bits. The decrement from zero sets N.
81:FB32   8  16   RTS
```

### 81:FB33

Remove the carrier group on the opposite crossing.

```asm
; Source    M   X   Instruction       Interpretation
81:FB33  16   8   REP #$30
81:FB35  16  16   LDX #$1628
81:FB38  16  16   LDA $0000,X
81:FB3B  16  16   BEQ $81:FB4E
81:FB3D  16  16   LDA $000A,X
81:FB40  16  16   AND #$00FF
81:FB43  16  16   CMP #$000F        ; Check type 0 ID $0F only.
81:FB46  16  16   BNE $81:FB4E
81:FB48  16  16   STZ $0000,X       ; Clear both leading words for every match. This scan does not directly release mounted enemy slots.
81:FB4B  16  16   STZ $0002,X
81:FB4E  16  16   TXA
81:FB4F  16  16   CLC
81:FB50  16  16   ADC #$0030
81:FB53  16  16   TAX
81:FB54  16  16   CMP #$1928
81:FB57  16  16   BCC $81:FB38      ; Continue across the full type 0 pool.
81:FB59  16  16   RTS
```

### 82:806E

Compute the shared camera window.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; The wrapped horizontal difference plus 64 must be below 384.
82:807D  16   8   BCS $82:808C      ; Return carry set immediately on failure.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; The vertical difference plus 64 must be below 352.
82:808C  16   8   SEP #$20          ; Narrow the accumulator while preserving carry.
82:808E   8   8   RTL
```

### 82:825D

Subtract the signed vertical velocity from the fraction and low pixel.

```asm
; Source    M   X   Instruction       Interpretation
82:825D   8   8   PHP
82:825E   8   8   REP #$20
82:8260  16   8   LDA $07
82:8262  16   8   SEC
82:8263  16   8   SBC $1C           ; Keep the borrow for the top byte.
82:8265  16   8   STA $07
82:8267  16   8   SEP #$20
82:8269   8   8   BIT $1D
82:826B   8   8   BMI $82:8275      ; Select the sign extension with the high velocity byte.
82:826D   8   8   LDA $09
82:826F   8   8   SBC #$00          ; Positive velocity extends with zero.
82:8271   8   8   STA $09
82:8273   8   8   PLP
```

### 82:8275

Propagate a negative vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:8275   8   8   LDA $09
82:8277   8   8   SBC #$FF          ; Extend the signed subtraction with $FF and the existing borrow.
82:8279   8   8   STA $09
82:827B   8   8   PLP
```

### 82:827D

Install defaults for body and links.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Both start in state 2 until a link overrides it.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; ID $38 indexes $86:A652, whose first byte is $5A.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; The adjacent $59 indexes both WRAM lookups.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11
82:829F   8   8   STZ $30           ; Clear the link-specific byte before subtype setup.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Reset three consecutive words.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 82:82B9

Find a free carrier slot.

```asm
; Source    M   X   Instruction       Interpretation
82:82B9   8   8   REP #$30
82:82BB  16  16   LDX #$1628
82:82BE  16  16   LDA $0000,X       ; Scan occupancy as a word in the $30-byte pool.
82:82C1  16  16   BEQ $82:833B      ; The success return is shared with the regular allocator.
82:82C3  16  16   TXA
82:82C4  16  16   CLC
82:82C5  16  16   ADC #$0030
82:82C8  16  16   TAX
82:82C9  16  16   CPX #$1928
82:82CC  16  16   BCC $82:82BE
82:82CE  16  16   SEP #$20
82:82D0   8  16   LDA #$01          ; Failure returns A8 equal to one with a wide index.
82:82D2   8  16   RTL
```

### 82:8321

Find a free regular enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X       ; Activity and state must both be zero.
82:8329  16  16   BEQ $82:833B      ; Reuse the common success return.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Exclusive limit after fifteen slots.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Report exhaustion with Z clear.
82:833A   8  16   RTL
```

### 82:833B

Return the selected slot in X16.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force A8 and set Z on success. X remains wide.
82:833D   8  16   RTL
```

### 82:8387

Release a placement claim if present.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Treat +$0C as a WRAM claim address only on the ordinary release path.
82:838D   8  16   BEQ $82:8398
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB
82:8394   8  16   STZ $0000,X       ; Zero the claim in bank $7E before restoring DBR.
82:8397   8  16   PLB
```

### 82:8398

Release only the current record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear the leading two words and status word, leaving the position fields untouched.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E
82:83A0  16   8   SEP #$20          ; Return with a byte accumulator.
82:83A2   8   8   RTL
```

### 83:DF7F

Dispatch the regular enemy with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
83:DF7F   8   8   LDA $3E
83:DF81   8   8   TSB $11           ; Merge the saved mask before reading state.
83:DF83   8   8   LDX $01
83:DF85   8   8   JMP ($DF88,X)     ; Use the byte offset directly. Six consecutive words occupy $DF88..$DF93.
```

### 83:DF94

Initialize the shared slot, then the body.

```asm
; Source    M   X   Instruction       Interpretation
83:DF94   8   8   JSL $82827D       ; Common regular-enemy initialization installs state 2.
83:DF98   8   8   LDA $11
83:DF9A   8   8   AND #$0E
83:DF9C   8   8   STA $3E           ; Remember bits 1 through 3 for subsequent entries.
83:DF9E   8   8   LDA #$04
83:DFA0   8   8   STA $12
83:DFA2   8   8   LDA $0B
83:DFA4   8   8   AND #$7F
83:DFA6   8   8   BNE $83:DFCD      ; Ignore the carrier flag. A nonzero low part selects a link.
83:DFA8   8   8   LDA #$03
83:DFAA   8   8   STA $3B           ; Three decrements must precede the first eligible shot.
83:DFAC   8   8   REP #$20
83:DFAE  16   8   LDA #$D14E
83:DFB1  16   8   STA $20           ; Select the body bounds at $86:D14E.
83:DFB3  16   8   LDA $08
83:DFB5  16   8   STA $33           ; Seed all four history words from current integer Y, before reading any carrier.
83:DFB7  16   8   STA $35
83:DFB9  16   8   STA $37
83:DFBB  16   8   STA $39
83:DFBD  16   8   SEP #$20
83:DFBF   8   8   LDA #$03
83:DFC1   8   8   STA $26
83:DFC3   8   8   LDA #$06
83:DFC5   8   8   STA $27           ; Body contact value 3, initial health 6.
83:DFC7   8   8   LDA #$00
83:DFC9   8   8   JML $848F07       ; Start script zero and return through the shared routine.
```

### 83:DFCD

Reject an uninitialized or nested owner.

```asm
; Source    M   X   Instruction       Interpretation
83:DFCD   8   8   LDA ($0C)         ; Read the leading owner byte through the slot word.
83:DFCF   8   8   BEQ $83:DFDF
83:DFD1   8   8   LDY #$01
83:DFD3   8   8   LDA ($0C),Y
83:DFD5   8   8   BEQ $83:DFDF      ; Reject a zero owner state. This test does not compare the owner ID.
83:DFD7   8   8   LDY #$0B
83:DFD9   8   8   LDA ($0C),Y
83:DFDB   8   8   AND #$7F
83:DFDD   8   8   BEQ $83:DFE3      ; Only a body subtype passes, including $80.
83:DFDF   8   8   JML $828398       ; Release this link without interpreting its owner as a placement claim.
```

### 83:DFE3

Initialize a link and latch facing.

```asm
; Source    M   X   Instruction       Interpretation
83:DFE3   8   8   LDA #$01
83:DFE5   8   8   STA $27
83:DFE7   8   8   STA $30           ; Set the link flag alongside one health and contact value two.
83:DFE9   8   8   LDA #$02
83:DFEB   8   8   STA $26
83:DFED   8   8   LDA #$10
83:DFEF   8   8   STA $3B           ; Later parts start with sixteen updates.
83:DFF1   8   8   LDA #$02
83:DFF3   8   8   JSL $848F07
83:DFF7   8   8   LDA #$06
83:DFF9   8   8   STA $01           ; Select the extension state.
83:DFFB   8   8   LDY #$11
83:DFFD   8   8   LDA ($0C),Y
83:DFFF   8   8   AND #$40
83:E001   8   8   TSB $11           ; OR owner bit 6 into the link flags. This does not explicitly clear a preexisting bit.
83:E003   8   8   LDA $0B
83:E005   8   8   DEC A
83:E006   8   8   BNE $83:E010      ; Only subtype 1 replaces the inherited distance and duration.
83:E008   8   8   LDA #$01
83:E00A   8   8   STA $3B
83:E00C   8   8   LDA #$0F
83:E00E   8   8   STA $3C           ; First link starts at 15 and increments to 16 on its first extension.
83:E010   8   8   REP #$20
83:E012  16   8   LDA #$D152
83:E015  16   8   STA $20           ; Link bounds at $86:D152. RTL leaves A wide.
83:E017  16   8   RTL
```

### 83:E018

Turn even while waiting.

```asm
; Source    M   X   Instruction       Interpretation
83:E018   8   8   JSL $84AC9B       ; Use the unsigned player X comparison on every wait dispatch.
83:E01C   8   8   LDA $3B
83:E01E   8   8   BEQ $83:E025      ; Test before decrement. Reaching zero here postpones the attack test.
83:E020   8   8   DEC $3B
83:E022   8   8   JMP $E088         ; Continue into follow and hit handling.
```

### 83:E025

Check both unsigned distances before allocation.

```asm
; Source    M   X   Instruction       Interpretation
83:E025   8   8   REP #$20
83:E027  16   8   LDA $05
83:E029  16   8   SEC
83:E02A  16   8   SBC $0BAD
83:E02D  16   8   BCS $83:E033      ; When borrow occurred, complement and increment the word to get magnitude.
83:E02F  16   8   EOR #$FFFF
83:E032  16   8   INC A
83:E033  16   8   CMP #$0060
83:E036  16   8   BCS $83:E072      ; Reject horizontal separation at least 96, including the equality case.
83:E038  16   8   LDA $08
83:E03A  16   8   SEC
83:E03B  16   8   SBC $0BB0
83:E03E  16   8   BCS $83:E044      ; Repeat the borrow test vertically.
83:E040  16   8   EOR #$FFFF
83:E043  16   8   INC A
83:E044  16   8   CMP #$0020
83:E047  16   8   BCS $83:E072      ; Reject vertical separation at least 32.
83:E049  16   8   JSL $828321       ; First free enemy slot. The callee returns A8 and X16.
```

### 83:E04D

Start a shot only on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
83:E04D   8  16   BNE $83:E072      ; A full pool leaves wait zero for a later retry.
83:E04F   8  16   INC $0000,X       ; Claim the slot by incrementing its inactive byte.
83:E052   8  16   LDA #$38
83:E054   8  16   STA $000A,X
83:E057   8  16   LDA #$01
83:E059   8  16   STA $000B,X       ; Create part 1 with the same ID.
83:E05C   8  16   LDA #$04
83:E05E   8  16   STA $01
83:E060   8  16   LDA #$50
83:E062   8  16   STA $3B           ; State 4 lasts 80 firing updates.
83:E064   8  16   REP #$20
83:E066  16  16   TDC
83:E067  16  16   STA $000C,X       ; Save the body direct page as a word in the child.
83:E06A  16  16   SEP #$20
83:E06C   8  16   LDA #$01
83:E06E   8  16   JSL $848F07       ; Request script 1.
83:E072   8  16   SEP #$30          ; Converge with A16 distance failures by forcing both widths to eight.
83:E074   8   8   BRA $83:E088
```

### 83:E076

Complete the firing countdown without rechecking range.

```asm
; Source    M   X   Instruction       Interpretation
83:E076   8   8   DEC $3B
83:E078   8   8   BNE $83:E088      ; While nonzero, keep the established facing.
83:E07A   8   8   LDA #$02
83:E07C   8   8   STA $01
83:E07E   8   8   LDA #$00
83:E080   8   8   JSL $848F07       ; Return to idle script and state 2.
83:E084   8   8   LDA #$3C
83:E086   8   8   STA $3B           ; Delay the next attempt by sixty decrements.
```

### 83:E088

Follow, shift history and process hits.

```asm
; Source    M   X   Instruction       Interpretation
83:E088   8   8   LDA $0B
83:E08A   8   8   BPL $83:E09E      ; Only negative subtypes read the carrier address.
83:E08C   8   8   REP #$30
83:E08E  16  16   LDX $0C           ; Read the raw slot without an active, ID or state check.
83:E090  16  16   LDA $0005,X
83:E093  16  16   STA $05
83:E095  16  16   LDA $0008,X
83:E098  16  16   SEC
83:E099  16  16   SBC #$0013        ; Subtract 19 from carrier Y. Both integer stores leave fraction bytes alone.
83:E09C  16  16   STA $08
83:E09E  16  16   REP #$20
83:E0A0  16  16   LDA $37
83:E0A2  16  16   STA $39           ; Shift descending to preserve all three older samples.
83:E0A4  16  16   LDA $35
83:E0A6  16  16   STA $37
83:E0A8  16  16   LDA $33
83:E0AA  16  16   STA $35
83:E0AC  16  16   LDA $08
83:E0AE  16  16   STA $33           ; Capture the new Y at history index zero.
83:E0B0  16  16   SEP #$30
83:E0B2   8   8   JSL $849B03       ; Check player contact, then weapon results.
83:E0B6   8   8   JSL $849B43
83:E0BA   8   8   BEQ $83:E0DC      ; Zero continues to the camera gate.
83:E0BC   8   8   BPL $83:E0D8      ; Positive nonzero selects transient mask clearing.
83:E0BE   8   8   LDA $0B
83:E0C0   8   8   BMI $83:E0C8      ; On the negative path, mounted bodies skip the pickup call.
83:E0C2   8   8   LDA #$00
83:E0C4   8   8   JSL $84A37F
83:E0C8   8   8   JSL $84A4AB       ; Both body variants request the destruction effect.
83:E0CC   8   8   LDA $0B
83:E0CE   8   8   BMI $83:E0D4      ; Mounted bodies skip clearing the address in +$0C.
83:E0D0   8   8   JML $828387       ; For an ordinary body, release any placement claim.
```

### 83:E0D4

Release the mounted slot.

```asm
; Source    M   X   Instruction       Interpretation
83:E0D4   8   8   JML $828398       ; Bypass the placement release so the carrier is not cleared.
```

### 83:E0D8

Finish surviving or offscreen bodies.

```asm
; Source    M   X   Instruction       Interpretation
83:E0D8   8   8   LDA #$0E
83:E0DA   8   8   TRB $11           ; Temporarily clear bits 1..3. The next entry merges the saved value.
83:E0DC   8   8   JSL $82806E
83:E0E0   8   8   BCS $83:E0CC      ; Outside the camera window, rejoin subtype-specific removal without the destruction call.
83:E0E2   8   8   JSL $848EEA
83:E0E6   8   8   JML $8280B4       ; Submit only after advancing the animation.
```

### 83:E0EA

Extend before testing the owner.

```asm
; Source    M   X   Instruction       Interpretation
83:E0EA   8   8   INC $3C           ; Increment distance before positioning.
83:E0EC   8   8   JSR $E17B
83:E0EF   8   8   DEC $3B
83:E0F1   8   8   BNE $83:E13B      ; Proceed to owner checks unless the counter just expired.
83:E0F3   8   8   LDA $0B
83:E0F5   8   8   CMP #$04
83:E0F7   8   8   BEQ $83:E11C      ; Only exact part 4 skips the successor request on this branch.
83:E0F9   8   8   JSL $828321       ; Try to allocate before this update tests owner liveness. Returns A8 X16.
```

### 83:E0FD

Hand the original owner and current distance to the next link.

```asm
; Source    M   X   Instruction       Interpretation
83:E0FD   8  16   BNE $83:E11C      ; A failed request still enters hold. There is no second request here.
83:E0FF   8  16   INC $0000,X
83:E102   8  16   LDA #$38
83:E104   8  16   STA $000A,X
83:E107   8  16   LDA $0B
83:E109   8  16   INC A
83:E10A   8  16   STA $000B,X       ; Pass part plus one.
83:E10D   8  16   LDA $0C
83:E10F   8  16   STA $000C,X       ; Copy the body address byte by byte, bypassing the previous link.
83:E112   8  16   LDA $0D
83:E114   8  16   STA $000D,X
83:E117   8  16   LDA $3C
83:E119   8  16   STA $003C,X       ; Seed the next distance with the current value.
83:E11C   8  16   SEP #$30          ; Also entered with byte indices from part 4.
83:E11E   8   8   LDA $3B
83:E120   8   8   LDA #$04
83:E122   8   8   SEC
83:E123   8   8   SBC $0B
83:E125   8   8   ASL A
83:E126   8   8   ASL A
83:E127   8   8   ASL A
83:E128   8   8   ASL A
83:E129   8   8   CLC
83:E12A   8   8   ADC #$1E          ; Hold duration is 30 + 16 times (4 minus part), giving 78, 62, 46, 30.
83:E12C   8   8   STA $3B
83:E12E   8   8   LDA #$08
83:E130   8   8   STA $01           ; State 8 begins before the common validity test.
83:E132   8   8   BRA $83:E13B
```

### 83:E134

Keep the link anchored, then expire or invalidate it.

```asm
; Source    M   X   Instruction       Interpretation
83:E134   8   8   JSR $E17B         ; Hold still recomputes position from the original body.
83:E137   8   8   DEC $3B
83:E139   8   8   BEQ $83:E155      ; An expired timer bypasses all owner tests.
83:E13B   8   8   LDA ($0C)
83:E13D   8   8   BEQ $83:E155      ; Require a nonzero activity byte.
83:E13F   8   8   LDY #$0A
83:E141   8   8   LDA ($0C),Y
83:E143   8   8   CMP #$38
83:E145   8   8   BNE $83:E155      ; Require enemy $38 here, a stricter test than at creation.
83:E147   8   8   LDY #$01
83:E149   8   8   LDA ($0C),Y
83:E14B   8   8   BEQ $83:E155      ; Reject an uninitialized body.
83:E14D   8   8   LDY #$0B
83:E14F   8   8   LDA ($0C),Y
83:E151   8   8   AND #$7F
83:E153   8   8   BEQ $83:E15F      ; Accept only low seven bits zero. There is no owner HP test.
83:E155   8   8   LDA #$0A
83:E157   8   8   STA $01           ; Invalid or expired links switch to state $0A.
83:E159   8   8   LDA #$03
83:E15B   8   8   JSL $848F07
83:E15F   8   8   JSL $849B03       ; Player contact still executes on the transition into fade.
83:E163   8   8   JSL $848EEA
83:E167   8   8   JML $8280B4       ; Submit after the animation update.
```

### 83:E16B

Wait for animation completion without contact.

```asm
; Source    M   X   Instruction       Interpretation
83:E16B   8   8   JSL $848EEA
83:E16F   8   8   LDA $0F           ; Read the animation status after its update.
83:E171   8   8   BPL $83:E177
83:E173   8   8   JML $828398       ; Negative status releases this slot alone.
```

### 83:E177

Submit an unfinished fade.

```asm
; Source    M   X   Instruction       Interpretation
83:E177   8   8   JML $8280B4       ; No owner read or repositioning occurs in this state.
```

### 83:E17B

Build the positive horizontal displacement.

```asm
; Source    M   X   Instruction       Interpretation
83:E17B   8   8   PHP
83:E17C   8   8   SEP #$30
83:E17E   8   8   LDY #$05
83:E180   8   8   LDA $3C
83:E182   8   8   STA $0000         ; Zero-extend the distance into the absolute scratch word.
83:E185   8   8   STZ $0001
83:E188   8   8   LDA $11
83:E18A   8   8   ASL A
83:E18B   8   8   ASL A             ; The second shift places facing bit 6 in carry.
83:E18C   8   8   REP #$20
83:E18E  16   8   LDA ($0C),Y
83:E190  16   8   BCC $83:E19C      ; Branch left on clear carry.
83:E192  16   8   CLC
83:E193  16   8   ADC $0000
83:E196  16   8   CLC
83:E197  16   8   ADC #$0008        ; Right branch adds eight after the distance, with a fresh carry clear.
83:E19A  16   8   BRA $83:E1A4
```

### 83:E19C

Apply horizontal displacement and select delayed Y.

```asm
; Source    M   X   Instruction       Interpretation
83:E19C  16   8   SEC
83:E19D  16   8   SBC $0000         ; Subtract zero-extended distance and then eight for left facing.
83:E1A0  16   8   SEC
83:E1A1  16   8   SBC #$0008
83:E1A4  16   8   STA $05           ; Both paths store the integer X word.
83:E1A6  16   8   LDA $0B
83:E1A8  16   8   AND #$000F        ; Keep only the low nibble of the part.
83:E1AB  16   8   DEC A
83:E1AC  16   8   ASL A
83:E1AD  16   8   CLC
83:E1AE  16   8   ADC #$0033        ; Use +$33 plus twice (part minus one).
83:E1B1  16   8   TAY
83:E1B2  16   8   LDA ($0C),Y       ; Read a history word through the original body pointer.
83:E1B4  16   8   SEC
83:E1B5  16   8   SBC #$0003        ; Subtract three pixels from that sample.
83:E1B8  16   8   STA $08
83:E1BA  16   8   PLP               ; Restore caller flags, including register widths.
```

### 83:E1BB

Return to extension or hold.

```asm
; Source    M   X   Instruction       Interpretation
83:E1BB   8   8   RTS               ; Both reviewed callers enter with byte registers.
```

### 83:F137

Move the carrier and accumulate time outside the camera window.

```asm
; Source    M   X   Instruction       Interpretation
83:F137   8   8   LDX $01
83:F139   8   8   JSR ($F19E,X)     ; State already holds an even offset into six program-bank words.
83:F13C   8   8   JSL $848EEA
83:F140   8   8   JSL $82806E
83:F144   8   8   BCC $83:F14F      ; Carry clear selects the visible path.
83:F146   8   8   INC $1F           ; Increment only while outside. Normal accumulation saturates at $80.
83:F148   8   8   BPL $83:F14E
83:F14A   8   8   LDA #$80
83:F14C   8   8   STA $1F
83:F14E   8   8   RTL               ; Do not try allocating offscreen.
```

### 83:F14F

Consume the return opportunity before testing the enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
83:F14F   8   8   LDA $1F
83:F151   8   8   BEQ $83:F184      ; Zero skips admission.
83:F153   8   8   STZ $1F           ; Clear first. Too little time, an existing $38 or exhaustion all consume the opportunity.
83:F155   8   8   CMP #$0A
83:F157   8   8   BCC $83:F184      ; Require at least ten outside updates. An unsuccessful attempt needs a new outside interval.
83:F159   8   8   LDA #$38
83:F15B   8   8   STA $0A           ; Temporarily present ID $38 to the regular enemy search.
83:F15D   8   8   JSL $84A1D0
83:F161   8   8   LDA #$0F
83:F163   8   8   STA $0A           ; Restore carrier ID $0F before testing the result.
83:F165   8   8   CPY #$02
83:F167   8   8   BCS $83:F184      ; One match contributes two bytes. The scan has no subtype or fade filter.
83:F169   8   8   JSL $828321       ; Only now request the first free enemy slot.
```

### 83:F16D

Install a mounted body and process carrier bounds.

```asm
; Source    M   X   Instruction       Interpretation
83:F16D   8  16   BNE $83:F182      ; Failure also rejoins processing without a retry.
83:F16F   8  16   INC $0000,X
83:F172   8  16   LDA #$38
83:F174   8  16   STA $000A,X       ; Activate a regular enemy $38.
83:F177   8  16   LDA #$80
83:F179   8  16   STA $000B,X       ; Subtype $80 means body with carrier following.
83:F17C   8  16   REP #$20
83:F17E  16  16   TDC
83:F17F  16  16   STA $000C,X       ; Save this carrier direct page. There are no coordinate stores in this allocation path.
83:F182  16  16   SEP #$10
83:F184  16   8   REP #$20          ; All admission outcomes force A16 with narrow indices.
83:F186  16   8   LDA #$DAFB
83:F189  16   8   STA $20           ; Select $DAFB for the first interaction call.
83:F18B  16   8   JSL $84AB77
83:F18F  16   8   LDA #$DAFF
83:F192  16   8   STA $20           ; Use the adjacent bounds at $DAFF for the second.
83:F194  16   8   JSL $84AB4C
83:F198  16   8   SEP #$20
83:F19A   8   8   JML $8280B4
```

### 83:F1AA

Initialize the indexed carrier and its vertical center.

```asm
; Source    M   X   Instruction       Interpretation
83:F1AA   8   8   LDA #$5C
83:F1AC   8   8   STA $16
83:F1AE   8   8   STZ $1F           ; Clear the return counter.
83:F1B0   8   8   LDA $7F825B
83:F1B4   8   8   STA $18
83:F1B6   8   8   LDA $7F835B
83:F1BA   8   8   STA $11
83:F1BC   8   8   LDA #$04
83:F1BE   8   8   STA $12
83:F1C0   8   8   LDX $0B
83:F1C2   8   8   LDA $DB3A,X       ; Index the initial state by the unscaled subtype.
83:F1C5   8   8   STA $01
83:F1C7   8   8   LDA $DB2F,X       ; Read the unsigned initial Y offset. The write at $F1D4 would affect X high before X is replaced.
83:F1CA   8   8   STA $08
83:F1CC   8   8   STZ $09
83:F1CE   8   8   BIT #$40
83:F1D0   8   8   BEQ $83:F1D6
83:F1D2   8   8   LDA #$FF
83:F1D4   8   8   STA $06
83:F1D6   8   8   TXA
83:F1D7   8   8   ASL A
83:F1D8   8   8   TAX
83:F1D9   8   8   REP #$20
83:F1DB  16   8   LDA $DB03,X       ; Scale by two for X. Subtype $0B reads the first Y center as X.
83:F1DE  16   8   STA $05
83:F1E0  16   8   LDA $DB19,X       ; The same subtype reads the first two offset bytes as its center.
83:F1E3  16   8   STA $29
83:F1E5  16   8   CLC
83:F1E6  16   8   ADC $08           ; Add the zero-extended offset to the center.
83:F1E8  16   8   STA $08
83:F1EA  16   8   SEP #$20
83:F1EC   8   8   LDA #$00
83:F1EE   8   8   JSL $848F07
83:F1F2   8   8   JSL $849086       ; The call still runs even though the subsequent conditional branch lands at the next instruction.
83:F1F6   8   8   AND #$0F
83:F1F8   8   8   CMP #$04
83:F1FA   8   8   BCC $83:F1FC      ; Either outcome reaches $F1FC.
83:F1FC   8   8   SEP #$30
83:F1FE   8   8   RTS
```

### 83:F1FF

Ascend toward center minus 64.

```asm
; Source    M   X   Instruction       Interpretation
83:F1FF   8   8   LDA $02
83:F201   8   8   BNE $83:F214
83:F203   8   8   INC $02
83:F205   8   8   LDA #$00
83:F207   8   8   JSL $848F07
83:F20B   8   8   REP #$20
83:F20D  16   8   LDA #$0100
83:F210  16   8   STA $1C           ; Install +$0100 for the subtractive vertical mover.
83:F212  16   8   SEP #$20
83:F214   8   8   JSL $82825D
83:F218   8   8   REP #$20
83:F21A  16   8   LDA $08
83:F21C  16   8   CLC
83:F21D  16   8   ADC #$0040
83:F220  16   8   CMP $29           ; Require exact equality after adding 64.
83:F222  16   8   SEP #$20
83:F224   8   8   BNE $83:F22C
83:F226   8   8   INC $01
83:F228   8   8   INC $01
83:F22A   8   8   STZ $02           ; Reset the entry latch after advancing by two.
83:F22C   8   8   RTS
```

### 83:F22D

Descend toward center plus 64.

```asm
; Source    M   X   Instruction       Interpretation
83:F22D   8   8   LDA $02
83:F22F   8   8   BNE $83:F242
83:F231   8   8   INC $02
83:F233   8   8   LDA #$02
83:F235   8   8   JSL $848F07
83:F239   8   8   REP #$20
83:F23B  16   8   LDA #$FF00
83:F23E  16   8   STA $1C           ; Use $FF00, the negative of one fixed-point pixel.
83:F240  16   8   SEP #$20
83:F242   8   8   JSL $82825D
83:F246   8   8   REP #$20
83:F248  16   8   LDA $08
83:F24A  16   8   SEC
83:F24B  16   8   SBC #$0040
83:F24E  16   8   CMP $29           ; Require exact equality after subtracting 64.
83:F250  16   8   SEP #$20
83:F252   8   8   BNE $83:F25A
83:F254   8   8   INC $01
83:F256   8   8   INC $01
83:F258   8   8   STZ $02           ; Enter the lower pause with a clear latch.
83:F25A   8   8   RTS
```

### 83:F25B

Share the two endpoint pauses.

```asm
; Source    M   X   Instruction       Interpretation
83:F25B   8   8   LDA $02
83:F25D   8   8   BNE $83:F26B
83:F25F   8   8   INC $02
83:F261   8   8   LDA #$1E
83:F263   8   8   STA $1E           ; Both pauses load 30 on entry.
83:F265   8   8   LDA #$01
83:F267   8   8   JSL $848F07
83:F26B   8   8   DEC $1E           ; Decrement immediately, including that first dispatch.
83:F26D   8   8   BNE $83:F275
83:F26F   8   8   INC $01
83:F271   8   8   INC $01
83:F273   8   8   STZ $02           ; The next offset chooses descent or cycle restart.
83:F275   8   8   RTS
```

### 83:F276

Restart ascent.

```asm
; Source    M   X   Instruction       Interpretation
83:F276   8   8   LDA #$02
83:F278   8   8   STA $01
83:F27A   8   8   JMP $F1FF         ; State two starts in this same dispatch.
```

### 84:A1D0

Count other regular slots with the requested ID.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30
84:A1D2  16  16   LDY #$0000
84:A1D5  16  16   LDX #$0E68
84:A1D8  16  16   LDA $0000,X
84:A1DB  16  16   BEQ $84:A1F7      ; Skip a zero occupancy word.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare only the low ID byte.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Write a word to scratch before testing self.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; Do not advance Y for the caller. A type 0 carrier lies outside this pool.
84:A1F5  16  16   INY
84:A1F6  16  16   INY               ; Each counted record increments Y twice.
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8
84:A202  16  16   SEP #$30          ; Return byte widths and the accumulated byte length.
84:A204   8   8   RTL
```

### 84:AC9B

Face according to unsigned X comparison.

```asm
; Source    M   X   Instruction       Interpretation
84:AC9B   8   8   PHP
84:AC9C   8   8   SEP #$20
84:AC9E   8   8   LDA #$40
84:ACA0   8   8   TRB $11           ; Clear bit 6 first.
84:ACA2   8   8   REP #$20
84:ACA4  16   8   LDA $0BAD
84:ACA7  16   8   SEC
84:ACA8  16   8   SBC $05           ; Player X at or to the right gives no borrow.
84:ACAA  16   8   SEP #$20
84:ACAC   8   8   LDA #$00
84:ACAE   8   8   ROR A             ; Carry becomes bit 7 and shifts to bit 6.
84:ACAF   8   8   LSR A
84:ACB0   8   8   TSB $11
84:ACB2   8   8   PLP               ; Restore original widths.
```

### 84:9C4E

Primary and secondary extents at D=0 with X and Y holding the two descriptor offsets.

```asm
; Source    M   X   Instruction       Interpretation
84:9C4E   8  16   LDA $0002,X       ; Local half width, byte two of the selected bank-$86 row.
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Add the player extent. The sum wraps as a byte.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X       ; Local half height.
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Add the other half height before zero extension.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
```

### 84:9C80

Local X origin in x1-drop-motion, used by both contact helpers.

```asm
; Source    M   X   Instruction       Interpretation
84:9C80  16  16   LDA $0000,X       ; M16 fetches both offset bytes. The low byte is zero in these two rows.
84:9C83  16  16   AND #$00FF        ; Retain only the horizontal offset.
```

### 84:9CCE

If horizontal contact succeeded, read the second center byte separately.

```asm
; Source    M   X   Instruction       Interpretation
84:9CCE  16  16   LDA $0001,X       ; Fetch the vertical offset and half width as a word.
84:9CD1  16  16   AND #$00FF        ; Retain only the offset for signed extension.
```

## Sources

- `docs/enemies/native/review/X1-Flamer.md`
- `docs/enemies/native/flamer-source.json`
- `docs/levels/native-event-handlers-source.json`
- `XSharp.Enemies.X1/Enemies/Functional/Flamer.cs`
- `XSharp.Enemies.X1/Enemies/Functional/FlamerFlame.cs`
- `XSharp.Enemies.X1/Enemies/Functional/FlamerMotion.cs`
- `XSharp.Tests/FlamerTests.cs`
- `XSharp.Tests/FlamerSourceTests.cs`
- `XSharp.Tests/X1FlamerReviewTests.cs`
- `tools/parity/test_x1_crossing_platforms.py`
- `tools/parity/test_x1_flamer_handoff.py`
- `tools/parity/test_x1_platform_contacts.py`
- `tools/levels/hooks/x1_crossings.py`
- `XSharp/Engine/Entities/Objects/PathPlatform.cs`
- `docs/parity/native-code/x1/x1-drop-motion.md`

## Open questions

- test_x1_crossing_platforms checks 3,792 post-initialization positions against airport_lifts. test_x1_flamer_handoff holds a synthetic camera at (1648,640), then changes X only. It follows $80:D25A through the ordinary enemy pass with zero hold flags. The first body preserves the free slot’s X,Y and seeds all four Y words there. The next pass follows the carrier, shifting in its current Y minus 19. The shot distance test sees the previous Y. With X=1873, player Y=727 fires at t4 and Y=664 first qualifies at t5. The tests do not establish natural camera timing, graphics or operator input.
- The subtype $0B reads overlap neighboring data. Their effective values follow the unguarded index. Intent and on-screen reachability of this extra carrier remain open.
- FlamerFlame.cs checks a typed owner and gates emission on Alive and MarkedToRemove. Its motion receives an additional health test. The native link can attempt a successor before testing the raw owner slot, then fade if invalid. A trace is needed to determine whether this distinction changes play.
- The absolute data reads use the reset DBR of $86. Program-bank indirect dispatch uses the executing bank independently. No proof here of DBR on every alternate caller or of all possible producers.
- The direct boundary probe exercises 66 edge and corner samples per entry plus transfer and flag controls. A separate test follows the first placed route slot through the item pass. Compare the final player correction in a moving room, including other solids. Deck dimensions alone do not prove the managed collision outcome.
