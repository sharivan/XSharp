# X2 — Stage Select preview motion, cursor changes and three-part projection

Entry `$2A:AF38` at file offset `$152F38` in the unheadered image. Both long calls follow the map update, with D=$1E58, DBR $06 and byte registers. This controller saves D and uses the fixed $0D98 record. Map motion forces phase two and skips rendering. Otherwise all four handlers lead to a projection, including waits, rejected selectors and cursor changes. The input pass updates +$33 only after the active call. Eight ordinary marker positions choose script and palette indices, six stationary visits precede travel, and a strict two-axis test snaps the integer position. Three 512-byte copies build six separate 256-byte transfer requests.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Preview D=$0D98 | +$01 | 1 | Phase offset 0,2,4,6. Map motion overwrites it with two. | `2A:AF46`, `2A:AF4A`, `2A:AF84`, `2A:B087`, `2A:B0F4`, `2A:B114` |
| Preview D=$0D98 | +$04 | 3 | X fraction then integer word. Start and snap replace only the latter. | `2A:B06A`, `2A:B093`, `2A:B0E1` |
| Preview D=$0D98 | +$07 | 3 | Y fraction then integer word, with the same retention. | `2A:B06F`, `2A:B093`, `2A:B0E5` |
| Preview D=$0D98 | +$13 | 5 | Duration, script cursor, sheet $57 and pose. Phase four advances a one-record script of duration 16 with a relative loop of minus three. | `2A:AF76`, `2A:AFB3`, `2A:B0C7`, `2A:B170` |
| Preview D=$0D98 | +$1A | 4 | Two signed 8.8 components supplied by command $0D. The movement service subtracts the second. | `2A:B060`, `2A:B065`, `2A:B093` |
| Preview D=$0D98 | +$27 | 4 | Two strict unsigned word tolerances of four and one. | `2A:B0D1`, `2A:B0D5`, `2A:B128`, `2A:B137` |
| Preview D=$0D98 | +$31 | 2 | Relative directory word under temporary DBR $05. | `2A:AF6B`, `2A:B170` |
| Preview D=$0D98 | +$33 | 2 | Input cursor displacement and cached displacement. The two special entries do not replace the cache on lookup. | `00:BF6B`, `2A:AF7E`, `2A:AF80`, `2A:AFA9`, `2A:B09D`, `2A:B100` |
| Preview D=$0D98 | +$35 | 4 | Target X=48 or 208, Y=112. | `2A:AFE6`, `2A:AFFE`, `2A:B003`, `2A:B120`, `2A:B12F` |
| Preview D=$0D98 | +$39 | 4 | Current scale and step $0740. The step runs on slice zero of phase four. | `2A:B074`, `2A:B079`, `2A:B0B9`, `2A:B0C3`, `2A:B1A7` |
| Preview D=$0D98 | +$3D | 1 | Wait counter. Counts up in phase two and down in phases four and six. | `2A:AF7C`, `2A:AF9A`, `2A:B08F`, `2A:B0FC` |
| Preview D=$0D98 | +$3E | 1 | Projection slice before the current call. Reset at initialization, ordinary cancellation or completion of slice two. | `2A:AF78`, `2A:B0A9`, `2A:B110`, `2A:B1BC`, `2A:B1DE`, `2A:B1E7` |
| Low WRAM | $1EC1 | 1 | Map motion gate before all handlers. | `00:BF1B`, `2A:AF3F`, `2A:AF42` |
| Low WRAM | $1E83 | 1 | Upper middle toggle. Freezes only the selection wait. | `2A:AF87`, `2A:AF8A` |
| Low WRAM | $04A0 | 32 | Palette mirror for the selected script index. | `2A:AFD3`, `2A:AFDE` |
| Bank $06 | $990D | 90 | Ten rows, grid X/Y then marker X/Y as words and final selector. Offsets $12 and $3F hold selectors $80 and $FF. | `2A:AFA3`, `2A:AFEA`, `2A:AFF0` |
| Bank $06 | $996F | 8 | Map of ordinary selector minus one to script and palette index. In grid order the eight mapped values are 0,2,7,6,3,1,5,4. | `2A:AFAD`, `2A:AFB3`, `2A:AFCF` |
| Bank $2F | $D42B | 16 | Eight relative script offsets $10 through $33 in steps of five. The first rows begin at $D43B through $D45E. | `08:C6A5`, `2A:AFB3`, `2A:B0C7` |
| Cx4 | $7F80 | 24 | Shared commands $15, $0D and projection inputs. The first two use opposing Y conventions. | `2A:B009`, `2A:B012`, `2A:B027`, `2A:B033`, `2A:B045`, `2A:B057`, `2A:B1CA` |
| Bank $06 | $B200 | 24 | Three eight-byte move records, two words of addresses and one word of length minus one used per row. | `2A:B1D3`, `08:E3A5`, `08:E3A9`, `08:E3AC` |
| Bank $06 | $B178 | 8 | Count six, source $7F:C040, length and stride $0100. VRAM word targets $7000..7500 in increments of $0100. | `2A:B1E2`, `08:E31C`, `08:E322` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:AF54` | `5C AF` | `2A` | `2A:AF5C` | `2A:AF4C` | Initialization. |
| `2A:AF56` | `87 AF` | `2A` | `2A:AF87` | `2A:AF4C` | Wait and resolve a marker. |
| `2A:AF58` | `8A B0` | `2A` | `2A:B08A` | `2A:AF4C` | Travel or cancel. |
| `2A:AF5A` | `F7 B0` | `2A` | `2A:B0F7` | `2A:AF4C` | Hold the final position. |
| `2A:AF69` | `D9 A6` | `05` | `05:A6D9` | `2A:AF68` | Eight relative pose entries in bank $05, enumerated in x2-shared-08ca5c. |
| `2A:AFA4` | `15 99` | `06` | `06:9915` | `2A:AFA3` | Last byte in each nine-byte grid record. |
| `2A:AFAE` | `6F 99` | `06` | `06:996F` | `2A:AFAD` | Index map beginning with stage ID one. |
| `2A:AFD0` | `00 BE 05` | encoded | `05:BE00` | `2A:AFCF` | Base of eight palette rows selected by the script index. |
| `2F:A105` | `2B D4 2F` | encoded | `2F:D42B` | `08:C6A5` | Eight relative script words for sheet $57. |
| `2A:AFEB` | `13 99` | `06` | `06:9913` | `2A:AFEA` | Y coordinate of the secondary marker. |
| `2A:AFF1` | `11 99` | `06` | `06:9911` | `2A:AFF0` | X coordinate of the secondary marker. |
| `2A:B1BF` | `7F 99` | `06` | `06:997F` | `2A:B1BE` | Three start rows in the normal data bank. |
| `06:B200` | `00 60` | `00` | `00:6000` | `08:E3A5` | Slice 0 output port base in bank zero. |
| `06:B202` | `40 C0` | `7F` | `7F:C040` | `08:E3A9` | Slice 0 WRAM destination. |
| `06:B208` | `00 62` | `00` | `00:6200` | `08:E3A5` | Slice 1 output port base in bank zero. |
| `06:B20A` | `40 C2` | `7F` | `7F:C240` | `08:E3A9` | Slice 1 WRAM destination. |
| `06:B210` | `00 64` | `00` | `00:6400` | `08:E3A5` | Slice 2 output port base in bank zero. |
| `06:B212` | `40 C4` | `7F` | `7F:C440` | `08:E3A9` | Slice 2 WRAM destination. |
| `06:B179` | `40 C0 7F` | encoded | `7F:C040` | `08:E322` | Initial source of six successive $0100-byte transfers. |
| `00:BF14` | `62 AD 2A` | encoded | `2A:AD62` | `00:BF13` | Update the grid cursor. |
| `00:BF18` | `A5 AD 2A` | encoded | `2A:ADA5` | `00:BF17` | Update the secondary marker. |
| `00:BF1C` | `F2 AD 2A` | encoded | `2A:ADF2` | `00:BF1B` | Run the map transition before checking its motion byte. |
| `00:BF20` | `38 AF 2A` | encoded | `2A:AF38` | `00:BF1F` | Run this preview controller with the preceding cursor offset. |
| `00:BF24` | `EA B1 2A` | encoded | `2A:B1EA` | `00:BF23` | Use the separate $0DD8 record. |
| `00:BF28` | `75 B2 2A` | encoded | `2A:B275` | `00:BF27` | Update $0E18. |
| `00:BF2C` | `3F AB 2A` | encoded | `2A:AB3F` | `00:BF2B` | Read input after all of these calls. |
| `00:BFED` | `F2 AD 2A` | encoded | `2A:ADF2` | `00:BFEC` | Map update. |
| `00:BFF1` | `38 AF 2A` | encoded | `2A:AF38` | `00:BFF0` | Same long preview entry. |
| `00:BFF5` | `75 B2 2A` | encoded | `2A:B275` | `00:BFF4` | Continue to the $0E18 component. |
| `2A:AF50` | `70 B1` | `2A` | `2A:B170` | `2A:AF4F` | Project after any local return, even one that did no work. |
| `2A:AFB4` | `90 C6 08` | encoded | `08:C690` | `2A:AFB3` | Install sheet $57 script and its pending pose. |
| `2A:B022` | `83 26 7E` | encoded | `7E:2683` | `2A:B021` | Request command $15 via the program-two bridge. |
| `2A:B058` | `83 26 7E` | encoded | `7E:2683` | `2A:B057` | Request command $0D through the same bridge. |
| `2A:B094` | `AF D9 00` | encoded | `00:D9AF` | `2A:B093` | Add signed horizontal and subtract signed vertical velocity with eight fractional bits. |
| `2A:B098` | `59 D8 00` | encoded | `00:D859` | `2A:B097` | Submit the current position before any snap or cancellation. |
| `2A:B0C8` | `73 C6 08` | encoded | `08:C673` | `2A:B0C7` | Advance the script even during the six stationary visits. |
| `2A:B0D8` | `1B B1` | `2A` | `2A:B11B` | `2A:B0D7` | Check the wrapped absolute differences. |
| `2A:B117` | `59 D8 00` | encoded | `00:D859` | `2A:B116` | Submit the held preview. |
| `2A:B171` | `5C CA 08` | encoded | `08:CA5C` | `2A:B170` | Upload from the relative directory even if the pose pending bit was clear. |
| `2A:B1CB` | `80 26 7E` | encoded | `7E:2680` | `2A:B1CA` | Request program three with X=1 and Y=0. |
| `2A:B1D4` | `9B E3 08` | encoded | `08:E39B` | `2A:B1D3` | Copy selector $0C, $0D or $0E with the common MVN service. |
| `2A:B1E3` | `03 E3 08` | encoded | `08:E303` | `2A:B1E2` | Template $28 emits six records and adds 48 to both the cursor and pending tile count. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:BF11

Active Stage Select phase $0A, detailed in x2-stage-select.

```asm
; Source    M   X   Instruction       Interpretation
00:BF11   8   8   SEP #$20
00:BF13   8   8   JSL $2AAD62       ; Update the grid cursor.
00:BF17   8   8   JSL $2AADA5       ; Update the secondary marker.
00:BF1B   8   8   JSL $2AADF2       ; Run the map transition before checking its motion byte.
00:BF1F   8   8   JSL $2AAF38       ; Run this preview controller with the preceding cursor offset.
00:BF23   8   8   JSL $2AB1EA       ; Use the separate $0DD8 record.
00:BF27   8   8   JSL $2AB275       ; Update $0E18.
00:BF2B   8   8   JSL $2AAB3F       ; Read input after all of these calls.
```

### 00:BF67

Publish the accepted offset after input.

```asm
; Source    M   X   Instruction       Interpretation
00:BF67   8   8   LDA $29
00:BF69   8   8   STA $2A           ; Update the previous offset.
00:BF6B   8   8   STA $0DCB         ; Write preview +$33.
00:BF6E   8   8   STA $0E0D         ; The other consumer gets the same byte at +$35.
00:BF71   8   8   RTS
```

### 00:BFEC

Exit phase $0C retains the map and preview calls.

```asm
; Source    M   X   Instruction       Interpretation
00:BFEC   8   8   JSL $2AADF2       ; Map update.
00:BFF0   8   8   JSL $2AAF38       ; Same long preview entry.
00:BFF4   8   8   JSL $2AB275       ; Continue to the $0E18 component.
```

### 2A:AF38

Long entry. Map motion has priority over initialization, selection and projection.

```asm
; Source    M   X   Instruction       Interpretation
2A:AF38   8   8   SEP #$30          ; Force both widths to eight bits. A wide caller would lose the high halves of X and Y.
2A:AF3A   8   8   PHD               ; Save the surrounding selector direct page.
2A:AF3B   8   8   PEA $0D98         ; Install the fixed large-record address.
2A:AF3E   8   8   PLD
2A:AF3F   8   8   LDA $1EC1
2A:AF42   8   8   BEQ $2A:AF4A      ; Zero permits all four handlers.
2A:AF44   8   8   LDA #$02
2A:AF46   8   8   STA $01           ; Otherwise force phase two without clearing the local timer or slice.
2A:AF48   8   8   BRA $2A:AF52      ; Restore D and return before projection.
```

### 2A:AF4A

No map motion.

```asm
; Source    M   X   Instruction       Interpretation
2A:AF4A   8   8   LDX $01
2A:AF4C   8   8   JSR ($AF54,X)     ; Use the phase byte as a program-bank displacement.
2A:AF4F   8   8   JSR $B170         ; Project after any local return, even one that did no work.
2A:AF52   8   8   PLD               ; Restore D. Its word sets N and Z, normally both clear.
2A:AF53   8   8   RTL               ; Byte widths and DBR $06 on these paths. No general A, X, Y, C or V preservation.
```

### 2A:AF5C

Phase zero, without a script selection or a clear of the fractional coordinates.

```asm
; Source    M   X   Instruction       Interpretation
2A:AF5C   8   8   STZ $18           ; Reset the graphics key.
2A:AF5E   8   8   LDA #$3B
2A:AF60   8   8   STA $11           ; Set attributes $3B.
2A:AF62   8   8   STZ $12           ; Use the first submission category.
2A:AF64   8   8   STZ $3D
2A:AF66   8   8   REP #$20
2A:AF68  16   8   LDA #$A6D9        ; Give $08:CA5C its bank $05 relative directory.
2A:AF6B  16   8   STA $31
2A:AF6D  16   8   LDA #$7FFF
2A:AF70  16   8   STA $39           ; Initialize the projection scale.
2A:AF72  16   8   SEP #$20
2A:AF74   8   8   LDA #$57
2A:AF76   8   8   STA $16           ; Sheet $57.
2A:AF78   8   8   STZ $3E           ; The immediate projection will use slice zero.
2A:AF7A   8   8   LDA #$02
2A:AF7C   8   8   STA $3D           ; Initial wait value two.
2A:AF7E   8   8   LDA $33
2A:AF80   8   8   STA $34           ; Copy the current offset as the comparison value.
2A:AF82   8   8   LDA #$02
2A:AF84   8   8   STA $01           ; Enter phase two.
2A:AF86   8   8   RTS
```

### 2A:AF87

Phase two top gate.

```asm
; Source    M   X   Instruction       Interpretation
2A:AF87   8   8   LDA $1E83         ; The upper middle toggle freezes this handler only.
2A:AF8A   8   8   BEQ $2A:AF8D
2A:AF8C   8   8   RTS               ; The outer projection still runs.
```

### 2A:AF8D

Wait while the cursor is unchanged.

```asm
; Source    M   X   Instruction       Interpretation
2A:AF8D   8   8   LDA $33
2A:AF8F   8   8   CMP $34
2A:AF91   8   8   BNE $2A:AF9D      ; An offset change bypasses the timer.
2A:AF93   8   8   LDA $3D
2A:AF95   8   8   CMP #$10
2A:AF97   8   8   BCS $2A:AF9D      ; A byte already at least 16 proceeds now.
2A:AF99   8   8   INC A
2A:AF9A   8   8   STA $3D           ; Starting at two, fourteen increments complete before the next visit tests 16.
2A:AF9C   8   8   RTS
```

### 2A:AF9D

Resolve the grid selector.

```asm
; Source    M   X   Instruction       Interpretation
2A:AF9D   8   8   SEP #$30
2A:AF9F   8   8   STZ $3D           ; Restart the wait before checking the record.
2A:AFA1   8   8   LDX $33
2A:AFA3   8   8   LDA $9915,X       ; Read byte eight of a nine-byte entry under DBR $06.
2A:AFA6   8   8   BPL $2A:AFA9      ; Only ordinary selectors one through eight take this branch.
2A:AFA8   8   8   RTS               ; Selectors $80 and $FF do not replace the cached offset.
```

### 2A:AFA9

Ordinary selector. Palette and script use the same mapped index.

```asm
; Source    M   X   Instruction       Interpretation
2A:AFA9   8   8   STX $34           ; Remember the cursor byte offset.
2A:AFAB   8   8   DEC A             ; Convert the one-based selector to zero-based.
2A:AFAC   8   8   TAX
2A:AFAD   8   8   LDA $996F,X       ; Translate stage IDs 1..8 to indices 2,0,1,7,6,4,3,5.
2A:AFB0   8   8   STA $0000         ; Save the index outside the script reader scratch at $0C..0F.
2A:AFB3   8   8   JSL $08C690       ; Install sheet $57 script and its pending pose.
2A:AFB7   8   8   LDA $0000
2A:AFBA   8   8   REP #$30
2A:AFBC  16  16   LDA $0000
2A:AFBF  16  16   AND #$00FF        ; Remove the neighboring byte before multiplying by 32.
2A:AFC2  16  16   ASL A
2A:AFC3  16  16   ASL A
2A:AFC4  16  16   ASL A
2A:AFC5  16  16   ASL A
2A:AFC6  16  16   ASL A
2A:AFC7  16  16   CLC
2A:AFC8  16  16   ADC #$001E        ; Start at the final word in the selected palette.
2A:AFCB  16  16   TAX
2A:AFCC  16  16   LDY #$001E
2A:AFCF  16  16   LDA $05BE00,X     ; Long source bank $05.
2A:AFD3  16  16   STA $04A0,Y       ; Write sixteen words into $04A0..BF in descending address order.
2A:AFD6  16  16   DEX
2A:AFD7  16  16   DEX
2A:AFD8  16  16   DEY
2A:AFD9  16  16   DEY
2A:AFDA  16  16   BPL $2A:AFCF
2A:AFDC  16  16   SEP #$30
2A:AFDE   8   8   INC $00A1         ; Increment the pending palette byte once.
```

### 08:C6A5

Sheet lookup in x2-service-08c690.

```asm
; Source    M   X   Instruction       Interpretation
08:C6A5  16  16   LDA $2FA000,X     ; Three times $57 gives directory offset $0105. The bank byte follows the low word.
08:C6A9  16  16   STA $14
```

### 2A:AFE1

Resolve start and target X.

```asm
; Source    M   X   Instruction       Interpretation
2A:AFE1   8   8   REP #$20
2A:AFE3  16   8   LDA #$0030
2A:AFE6  16   8   STA $35           ; Default destination X=48.
2A:AFE8  16   8   LDX $33
2A:AFEA  16   8   LDA $9913,X       ; Second marker Y, record offset six.
2A:AFED  16   8   STA $0002
2A:AFF0  16   8   LDA $9911,X       ; Second marker X, record offset four.
2A:AFF3  16   8   STA $0000
2A:AFF6  16   8   CMP #$0080
2A:AFF9  16   8   BCS $2A:B000      ; X at least 128 keeps destination 48.
2A:AFFB  16   8   LDA #$00D0
2A:AFFE  16   8   STA $35           ; Lower X chooses destination 208.
```

### 2A:B000

Build two distinct Cx4 requests. Each high parameter byte is cleared explicitly.

```asm
; Source    M   X   Instruction       Interpretation
2A:B000  16   8   LDA #$0070
2A:B003  16   8   STA $37           ; Target Y=112.
2A:B005  16   8   SEC
2A:B006  16   8   SBC $0002
2A:B009  16   8   STA $7F83         ; First Y displacement is target minus source.
2A:B00C  16   8   LDA $35
2A:B00E  16   8   SEC
2A:B00F  16   8   SBC $0000
2A:B012  16   8   STA $7F80         ; X displacement is target minus source for both requests.
2A:B015  16   8   SEP #$20
2A:B017   8   8   STZ $7F82
2A:B01A   8   8   STZ $7F85
2A:B01D   8   8   LDA #$02
2A:B01F   8   8   LDY #$15
2A:B021   8   8   JSL $7E2683       ; Request command $15 via the program-two bridge.
2A:B025   8   8   REP #$20
2A:B027  16   8   LDA $7F80         ; Read its low result word.
2A:B02A  16   8   ASL A
2A:B02B  16   8   STA $0004         ; Save twice that word.
2A:B02E  16   8   ASL A
2A:B02F  16   8   CLC
2A:B030  16   8   ADC $0004
2A:B033  16   8   STA $7F86         ; Store four times plus twice, modulo 65536, as the new magnitude.
2A:B036  16   8   LDA $35
2A:B038  16   8   SEC
2A:B039  16   8   SBC $0000
2A:B03C  16   8   STA $7F80
2A:B03F  16   8   LDA $0002
2A:B042  16   8   SEC
2A:B043  16   8   SBC $37           ; Reverse only Y to source minus target.
2A:B045  16   8   STA $7F83
2A:B048  16   8   SEP #$20
2A:B04A   8   8   STZ $7F82
2A:B04D   8   8   STZ $7F85
2A:B050   8   8   STZ $7F88         ; Clear the high magnitude byte as well.
2A:B053   8   8   LDA #$02
2A:B055   8   8   LDY #$0D
2A:B057   8   8   JSL $7E2683       ; Request command $0D through the same bridge.
```

### 2A:B05B

Enter phase four without resetting the slice or fractional position.

```asm
; Source    M   X   Instruction       Interpretation
2A:B05B   8   8   REP #$20
2A:B05D  16   8   LDA $7F89
2A:B060  16   8   STA $1A           ; Store horizontal result for addition.
2A:B062  16   8   LDA $7F8C
2A:B065  16   8   STA $1C           ; Store vertical result for subtraction.
2A:B067  16   8   LDA $0000
2A:B06A  16   8   STA $05           ; Replace integer X only.
2A:B06C  16   8   LDA $0002
2A:B06F  16   8   STA $08           ; Replace integer Y only.
2A:B071  16   8   LDA #$0740
2A:B074  16   8   STA $3B           ; Install the scale decrement $0740.
2A:B076  16   8   LDA #$7FFF
2A:B079  16   8   STA $39           ; Reset scale to $7FFF.
2A:B07B  16   8   SEP #$20
2A:B07D   8   8   LDA $33
2A:B07F   8   8   STA $34
2A:B081   8   8   LDA #$06
2A:B083   8   8   STA $3D           ; Hold motion for six visits.
2A:B085   8   8   LDA #$04
2A:B087   8   8   STA $01           ; Set phase four.
2A:B089   8   8   RTS
```

### 2A:B08A

Phase four, pre-movement hold.

```asm
; Source    M   X   Instruction       Interpretation
2A:B08A   8   8   LDA $3D
2A:B08C   8   8   BEQ $2A:B093      ; Move only on an already zero byte.
2A:B08E   8   8   DEC A
2A:B08F   8   8   STA $3D
2A:B091   8   8   BRA $2A:B09B      ; All six decrements still reach the cursor, scale and arrival checks.
```

### 2A:B093

Motion precedes a possible cancellation.

```asm
; Source    M   X   Instruction       Interpretation
2A:B093   8   8   JSL $00D9AF       ; Add signed horizontal and subtract signed vertical velocity with eight fractional bits.
2A:B097   8   8   JSL $00D859       ; Submit the current position before any snap or cancellation.
2A:B09B   8   8   LDA $33
2A:B09D   8   8   CMP $34
2A:B09F   8   8   BEQ $2A:B0B0      ; An unchanged cursor goes to the scale gate.
2A:B0A1   8   8   LDA #$02
2A:B0A3   8   8   STA $39           ; A change writes $1002 in two byte stores.
2A:B0A5   8   8   LDA #$10
2A:B0A7   8   8   STA $3A
2A:B0A9   8   8   STZ $3E           ; Reset the slice immediately. Projection still runs with the outgoing pose.
2A:B0AB   8   8   LDA #$02
2A:B0AD   8   8   STA $01           ; Return to the lookup phase.
2A:B0AF   8   8   RTS
```

### 2A:B0B0

Unchanged cursor, scale update.

```asm
; Source    M   X   Instruction       Interpretation
2A:B0B0   8   8   LDA $3E
2A:B0B2   8   8   BNE $2A:B0C5      ; Only slice zero subtracts the scale step.
2A:B0B4   8   8   REP #$20
2A:B0B6  16   8   LDA $39
2A:B0B8  16   8   SEC
2A:B0B9  16   8   SBC $3B           ; Subtract the configured word.
2A:B0BB  16   8   CMP #$1002
2A:B0BE  16   8   BCS $2A:B0C3      ; Unsigned result at least $1002 survives.
2A:B0C0  16   8   LDA #$1002        ; Otherwise clamp to $1002.
2A:B0C3  16   8   STA $39
```

### 2A:B0C5

Both arrivals normalize A here. The nonzero slice branch already has byte A.

```asm
; Source    M   X   Instruction       Interpretation
2A:B0C5  16   8   SEP #$20
2A:B0C7   8   8   JSL $08C673       ; Advance the script even during the six stationary visits.
2A:B0CB   8   8   STZ $28           ; Clear both tolerance high bytes.
2A:B0CD   8   8   STZ $2A
2A:B0CF   8   8   LDA #$04
2A:B0D1   8   8   STA $27           ; Require absolute integer X error below four.
2A:B0D3   8   8   LDA #$01
2A:B0D5   8   8   STA $29           ; Require exact integer Y.
2A:B0D7   8   8   JSR $B11B         ; Check the wrapped absolute differences.
2A:B0DA   8   8   BEQ $2A:B0DD      ; The helper synthesizes Z=1 for success.
2A:B0DC   8   8   RTS
```

### 2A:B0DD

Arrival affects the subsequent projection. Sprite submission already ran if motion occurred.

```asm
; Source    M   X   Instruction       Interpretation
2A:B0DD   8   8   REP #$20
2A:B0DF  16   8   LDA $35
2A:B0E1  16   8   STA $05           ; Snap integer X.
2A:B0E3  16   8   LDA $37
2A:B0E5  16   8   STA $08           ; Snap integer Y.
2A:B0E7  16   8   LDA #$1002
2A:B0EA  16   8   STA $39           ; Use the minimum scale regardless of slice.
2A:B0EC  16   8   SEP #$20
2A:B0EE   8   8   LDA #$06
2A:B0F0   8   8   STA $3D           ; Reload six.
2A:B0F2   8   8   LDA #$06
2A:B0F4   8   8   STA $01           ; Enter the stationary phase.
2A:B0F6   8   8   RTS
```

### 2A:B0F7

Phase six, with no script advance.

```asm
; Source    M   X   Instruction       Interpretation
2A:B0F7   8   8   LDA $3D
2A:B0F9   8   8   BEQ $2A:B0FE
2A:B0FB   8   8   DEC A             ; Decrement a positive timer. Submission does not wait for it.
2A:B0FC   8   8   STA $3D
2A:B0FE   8   8   LDA $33
2A:B100   8   8   CMP $34
2A:B102   8   8   BEQ $2A:B116      ; No cursor change always submits.
2A:B104   8   8   LDA $33
2A:B106   8   8   BMI $2A:B11A      ; Only a changed negative cursor offset skips submission.
2A:B108   8   8   LDA #$02
2A:B10A   8   8   STA $39
2A:B10C   8   8   LDA #$10
2A:B10E   8   8   STA $3A
2A:B110   8   8   STZ $3E           ; A new ordinary offset resets the slice.
2A:B112   8   8   LDA #$02
2A:B114   8   8   STA $01           ; Return to phase two before the last submission.
2A:B116   8   8   JSL $00D859       ; Submit the held preview.
2A:B11A   8   8   RTS
```

### 2A:B11B

Word distance gate.

```asm
; Source    M   X   Instruction       Interpretation
2A:B11B   8   8   REP #$20
2A:B11D  16   8   LDA $05
2A:B11F  16   8   SEC
2A:B120  16   8   SBC $35           ; Subtract target X.
2A:B122  16   8   BPL $2A:B128
2A:B124  16   8   EOR #$FFFF        ; Form the absolute difference on the negative branch.
2A:B127  16   8   INC A
2A:B128  16   8   CMP $27
2A:B12A  16   8   BCS $2A:B13B      ; Equal X tolerance already fails and skips Y.
2A:B12C  16   8   LDA $08
2A:B12E  16   8   SEC
2A:B12F  16   8   SBC $37           ; Subtract target Y.
2A:B131  16   8   BPL $2A:B137
2A:B133  16   8   EOR #$FFFF
2A:B136  16   8   INC A
2A:B137  16   8   CMP $29
2A:B139  16   8   BCC $2A:B140      ; Only a strictly smaller difference succeeds.
2A:B13B  16   8   SEP #$20
2A:B13D   8   8   REP #$02          ; Clear Z explicitly on either failure.
2A:B13F   8   8   RTS
```

### 2A:B140

Successful gate.

```asm
; Source    M   X   Instruction       Interpretation
2A:B140  16   8   SEP #$22          ; Set M and Z. C is clear from the final compare.
2A:B142   8   8   RTS
```

### 2A:B170

Projection after every handler return. The call can reuse an older pose and an incomplete slice group.

```asm
; Source    M   X   Instruction       Interpretation
2A:B170   8   8   JSL $08CA5C       ; Upload from the relative directory even if the pose pending bit was clear.
2A:B174   8   8   REP #$20
2A:B176  16   8   STZ $7F81         ; Clear upper bytes of the five scalar arguments.
2A:B179  16   8   STZ $7F84
2A:B17C  16   8   STZ $7F87
2A:B17F  16   8   STZ $7F8A
2A:B182  16   8   STZ $7F8D
2A:B185  16   8   SEP #$20
2A:B187   8   8   STZ $7F91         ; Clear the two high scale bytes and the final high byte.
2A:B18A   8   8   STZ $7F94
2A:B18D   8   8   STZ $7F97
2A:B190   8   8   STZ $7F80         ; Scalar zero.
2A:B193   8   8   LDA #$20
2A:B195   8   8   STA $7F83         ; Horizontal center 32.
2A:B198   8   8   LDA #$18
2A:B19A   8   8   STA $7F86         ; Vertical center 24.
2A:B19D   8   8   LDA #$40
2A:B19F   8   8   STA $7F89         ; Width 64.
2A:B1A2   8   8   LDA #$30
2A:B1A4   8   8   STA $7F8C         ; Height 48.
2A:B1A7   8   8   LDA $39
2A:B1A9   8   8   STA $7F8F         ; Use the same scale word in both slots.
2A:B1AC   8   8   STA $7F92
2A:B1AF   8   8   LDA $3A
2A:B1B1   8   8   STA $7F90
2A:B1B4   8   8   STA $7F93
2A:B1B7   8   8   LDA #$10
2A:B1B9   8   8   STA $7F96         ; Each slice spans sixteen rows.
2A:B1BC   8   8   LDX $3E
2A:B1BE   8   8   LDA $997F,X       ; Read row offsets 0,16,32.
2A:B1C1   8   8   STA $7F95
2A:B1C4   8   8   LDA #$03
2A:B1C6   8   8   LDX #$01
2A:B1C8   8   8   LDY #$00
2A:B1CA   8   8   JSL $7E2680       ; Request program three with X=1 and Y=0.
2A:B1CE   8   8   LDA $3E
2A:B1D0   8   8   CLC
2A:B1D1   8   8   ADC #$0C
2A:B1D3   8   8   JSL $08E39B       ; Copy selector $0C, $0D or $0E with the common MVN service.
2A:B1D7   8   8   LDA $3E
2A:B1D9   8   8   INC A
2A:B1DA   8   8   CMP #$03
2A:B1DC   8   8   BNE $2A:B1E7      ; Append transfers only on the third slice.
2A:B1DE   8   8   STZ $3E           ; Reset to slice zero.
2A:B1E0   8   8   LDX #$28
2A:B1E2   8   8   JSL $08E303       ; Template $28 emits six records and adds 48 to both the cursor and pending tile count.
2A:B1E6   8   8   RTS
```

### 2A:B1E7

Intermediate slice.

```asm
; Source    M   X   Instruction       Interpretation
2A:B1E7   8   8   STA $3E           ; Remember the next index without queuing any transfer.
2A:B1E9   8   8   RTS
```

### 08:E3A5

Copy metadata under DBR $06 in x2-service-07bdc6.

```asm
; Source    M   X   Instruction       Interpretation
08:E3A5  16  16   LDA $B1A0,X       ; Selectors $0C..0E read bank-zero source words $6000,$6200,$6400.
08:E3A8  16  16   PHA
08:E3A9  16  16   LDY $B1A2,X       ; Destination words $C040,$C240,$C440 in bank $7F.
08:E3AC  16  16   LDA $B1A4,X       ; Each length field is $01FF.
08:E3AF  16  16   PLX
08:E3B0  16  16   MVN $00,$7F       ; Copy 512 bytes per slice.
```

### 08:E31C

Queue metadata for X=$28.

```asm
; Source    M   X   Instruction       Interpretation
08:E31C   8   8   LDA $B150,X       ; The template starts with count six.
08:E31F   8   8   STA $0002
08:E322   8   8   LDA $B151,X       ; The following three bytes give the first source address.
```

## Sources

- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-pool-f653-25.md`
- `docs/parity/native-code/x2/x2-shared-00ea07.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-item-tracer.md`
- `docs/parity/native-code/x2/x2-actor-disk-boy08.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `tools/parity/native_notes/x2-shared-08ca5c.json`
- `tools/parity/native_notes/x2-shared-03b364.json`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharpShared/Engine/Players/X2/X2ItemTracerControl.cs`
- `docs/native-pause-menus.md`
- `tools/parity/test_x2_shared_services.py`

## Open questions

- With command $0D outputs supplied as six times the signed displacement in the two input axes and fractions initially zero, the CPU tests reach the gate after 42 movement steps at offsets $00,$09,$36,$48,$51 and 43 at $1B,$24,$2D. At offset $24, initial Y fraction $A0 gives 41 instead of 43. The command $15 result is supplied separately to check the multiplication. None of these results measures Cx4 rounding or elapsed display frames.
- The three-slice test intercepts both Cx4 bridges, supplies synthetic output bytes and executes the actual MVN and queue loops. An independent run of the loader at $00:CE41 executes the copied code with ready status and verifies the order $7E:2683 twice, $7E:2689, $7E:2680 and four restore writes to $4200. A map pause after slice zero preserves +$3E=1. Phase two resumes with that slice. A changed ordinary offset during motion instead resets the index, and the outgoing pose can still produce slice zero before a new script loads. Verify the cursor, source pose and scale at each command and when the queue drains before assigning visual meaning.
- CampaignGameManager.StageSelectionLevelId loads an authored destination. That path has no corresponding $0D98 state or projection. X2ItemTracerControl is an example of integer command normalization, but its fixed length 1024 and distance threshold 12 differ from the sixfold length and independent strict gates here. Avoid a shared radial arrival rule.
- The post-arrival negative-offset branch checks the sign of the cursor displacement itself. All ten normal displacements are nonnegative, including the two whose record selector is negative. The nearby routine at $2A:B143 is outside the four-word table and no direct call was found. No return flight has been assigned to it.
