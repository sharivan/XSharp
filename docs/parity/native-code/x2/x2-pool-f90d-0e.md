# X2 — Speed Burner shot $0E, ground child and underwater alias $23

Speed Burner weapon IDs $0E and $23 share a single bridge at $80:F99F. A zero parameter starts the primary shot. A nonzero parameter starts a timed moving child. The primary shot can also rewrite its own ID to $23 and enter major offset $0E in the same record. This third path uses a pair of linked effects from the separate $0B48 pool. The $F90D pool has no direct stage-event family.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon record | +$00 | 2 | The allocator tests a zero word. Successful allocation increments its low byte. | `00:DB07`, `02:AF94`, `00:DB69` |
| Weapon record | +$01 | 1 | Even major offset. The three paths use $02, $0C and $0E, and all may schedule $0A release. | `02:ADB5`, `02:ADCC`, `02:ADE2`, `02:B041`, `02:AF49` |
| Weapon record | +$02 | 1 | Unscaled action displacement within the current major state. The in-place alias change resets this byte. | `02:AE5E`, `02:AE9A`, `02:B043`, `02:AF4C` |
| Weapon record | +$0A | 1 | Weapon ID $0E for the primary and timed child. Conversion writes $23, which shares the same bridge. | `80:D100`, `02:AF99`, `02:B049` |
| Weapon record | +$0B | 1 | Zero selects the primary setup. Ground children receive one. The alias rewrite stores $0E after initialization. | `02:ADDC`, `02:AF9E`, `02:B045`, `02:AF16` |
| Weapon record | +$0E | 1 | Visibility byte. The scan clears bit 7 before the controller tests for zero. | `80:D0FE`, `02:AE55`, `02:AEF8` |
| Weapon record | +$0F | 1 | The sign bit gates sequence changes, while the low nibble indexes a four-byte table. | `02:AE78`, `02:AF01`, `02:AF26`, `02:AF6C` |
| Weapon record | +$11 | 1 | Attributes include direction bit $40, sampled as V by BIT on the word at +$10. | `02:AE18`, `02:AFAE`, `02:AFA3` |
| Weapon record | +$1A | 2 | Signed horizontal velocity. Magnitudes are $0500 primary, $0100 child before contact and $0200 child after contact. | `02:AE22`, `02:ADF3`, `02:AEC8`, `02:AFB6` |
| Weapon record | +$1C | 2 | Zero on the primary, $FC00 on the ground child. The two-axis service subtracts this word from Y. | `02:AE28`, `02:ADFC`, `02:AED2` |
| Weapon record | +$20 | 2 | Table reference initialized to $B7B4 for the shot and $B7C4 for the child. Primary action zero adds four times the low nibble of +$0F. | `02:AE01`, `02:AE2D`, `02:AF76` |
| Weapon record | +$29 | 2 | Horizontal and vertical probe offsets. The child check sets the vertical byte to $18, then the primary clears it for conversion. | `02:AF84`, `02:AE63`, `02:B01D` |
| Weapon record | +$2B | 1 | Bit $04 allows the ground transition. In the second action either low contact bit ends travel. | `02:AE05`, `02:AEB6`, `02:AEE6`, `02:AEEC` |
| Weapon record | +$37 | 1 | Two consecutive countdowns of up to 60 calls each. A pre-contact timeout schedules release. The later timeout starts the final sequence. | `02:ADE8`, `02:AEA9`, `02:AEC4`, `02:AED7` |
| Weapon record | +$38 | 1 | Prevents repeated sequence-eight initialization while waiting for the primary termination flag. | `02:ADD6`, `02:AF1A`, `02:AF1E` |
| Effect record | +$0B | 1 | ID $06 uses zero for a trail or $81 and $80 for the linked pair. | `02:AFD3`, `02:AFF4`, `02:AAA4` |
| Effect record | +$0C | 2 | Low-RAM address of the rewritten weapon record, copied from D. | `02:B001`, `02:B002`, `02:AB75`, `02:AB77` |
| Low WRAM | $09CC | 1 | The low two bits must both be zero to attempt a ground child or trail. | `02:AF7B`, `02:AF7E`, `02:AFB9`, `02:AFBC` |
| Low WRAM | $0A0D | 1 | Active count incremented during child setup and decremented on release. A conversion reuses the existing record. | `02:ADEE`, `02:AF3A` |
| Low WRAM | $0A48 | 1 | Nonzero forces the initial water conversion. Later primary calls start after this test. | `02:B018`, `02:B01B`, `02:AE65` |
| Low WRAM | $1F40 | 2 | Unsigned waterline. Zero disables this comparison. A strictly larger integer Y converts the current record. | `02:B02F`, `02:B034`, `02:B03A` |
| Player | +$33 | 1 | Even selection $10 resolves to ordinal eight. Request $04 uses another actor. | `08:B749`, `08:B904`, `08:B906` |
| Low WRAM | $0004 | 2 | Actor row displacement zero or eleven. Only the low byte participates in the final addition. | `08:B8C9`, `08:B8FF`, `08:B908` |
| ROM with DBR $06 | $AF61 | 22 | Two rows of eleven actor IDs. Selection $10 maps to $0E on the ordinary row and $17 on the charged row. | `08:B90C` |
| Effect record | +$1E | 2 | Motion byte cursor and row countdown. Rows contain duration, +$12 value and two signed velocity words. | `02:AB4C`, `02:AB50`, `02:AB9A`, `02:ABA3`, `02:ABC2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F929` | `9F F9` | `80` | `80:F99F` | `80:D104` | Word at $F90D + 2 * $0E. |
| `80:F953` | `9F F9` | `80` | `80:F99F` | `80:D104` | Word at $F90D + 2 * $23, selected after the in-place rewrite. |
| `80:F9A0` | `B5 AD 02` | encoded | `02:ADB5` | `80:F99F` | Shared three-byte operand for the two weapon IDs. |
| `02:ADBA` | `CA AD` | `02` | `02:ADCA` | `02:ADB7` | Initialize and test the parameter. |
| `02:ADBC` | `55 AE` | `02` | `02:AE55` | `02:ADB7` | Primary shot update. |
| `02:ADBE` | `16 AF` | `02` | `02:AF16` | `02:ADB7` | First shared termination entry. |
| `02:ADC0` | `16 AF` | `02` | `02:AF16` | `02:ADB7` | Second shared termination entry. |
| `02:ADC2` | `16 AF` | `02` | `02:AF16` | `02:ADB7` | Third shared termination entry. |
| `02:ADC4` | `3A AF` | `02` | `02:AF3A` | `02:ADB7` | Release at offset $0A. |
| `02:ADC6` | `9A AE` | `02` | `02:AE9A` | `02:ADB7` | Timed child action at $0C. |
| `02:ADC8` | `41 AF` | `02` | `02:AF41` | `02:ADB7` | Rewritten ID $23 starts at $0E. |
| `02:ADF7` | `AE AF` | `02` | `02:AFAE` | `02:ADF6` | Child initial horizontal speed. |
| `02:AE26` | `AE AF` | `02` | `02:AFAE` | `02:AE25` | Primary horizontal speed. |
| `02:AE74` | `78 AE` | `02` | `02:AE78` | `02:AE60` | First primary action. |
| `02:AE76` | `90 AE` | `02` | `02:AE90` | `02:AE60` | Second primary action. |
| `02:AE39` | `18 B0` | `02` | `02:B018` | `02:AE38` | First environment check. |
| `02:AE66` | `1D B0` | `02` | `02:B01D` | `02:AE65` | Repeated check skips the first two instructions. |
| `02:AEA3` | `A9 AE` | `02` | `02:AEA9` | `02:AE9C` | First $3C countdown. |
| `02:AEA5` | `D7 AE` | `02` | `02:AED7` | `02:AE9C` | Renewed $3C countdown. |
| `02:AEA7` | `01 AF` | `02` | `02:AF01` | `02:AE9C` | Final sequence wait. |
| `02:AECC` | `AE AF` | `02` | `02:AFAE` | `02:AECB` | Change horizontal speed on contact. |
| `02:AF3E` | `67 DB 00` | encoded | `00:DB67` | `02:AF3D` | Release without clearing every byte in the record. |
| `02:AF51` | `55 AF` | `02` | `02:AF55` | `02:AF4E` | Create linked effects once. |
| `02:AF53` | `66 AF` | `02` | `02:AF66` | `02:AF4E` | Then move horizontally. |
| `02:AF8F` | `02 DB 00` | encoded | `00:DB02` | `02:AF8E` | Find another weapon slot. |
| `02:AFC1` | `B1 DA 00` | encoded | `00:DAB1` | `02:AFC0` | Single trail effect search. |
| `02:AFE4` | `B1 DA 00` | encoded | `00:DAB1` | `02:AFE3` | Linked pair effect search. |
| `80:FA1F` | `A4 AA 02` | encoded | `02:AAA4` | `80:FA1E` | Shared effect handler. |
| `02:AE1B` | `2B 89 01` | encoded | `01:892B` | `02:AE1A` | Compute the primary muzzle position. |
| `02:AEA0` | `5E CD 08` | encoded | `08:CD5E` | `02:AE9F` | Refresh contact results after the child action. |
| `02:AF42` | `13 D8 00` | encoded | `00:D813` | `02:AF41` | Range test before the underwater action. |
| `02:AFA9` | `0D B0` | `02` | `02:B00D` | `02:AFA8` | Ground child coordinates. |
| `02:AFD9` | `0D B0` | `02` | `02:B00D` | `02:AFD8` | Trail effect coordinates. |
| `02:AFFF` | `0D B0` | `02` | `02:B00D` | `02:AFFE` | Underwater effect coordinates. |
| `02:AF5A` | `DE AF` | `02` | `02:AFDE` | `02:AF59` | Linked pair creation. |
| `02:AAA9` | `37 AB` | `02` | `02:AB37` | `02:AAA8` | Branch for negative effect parameters. |
| `80:F9F6` | `1E FA` | `80` | `80:FA1E` | `80:D157` | Separate $F9EA effect table word for ID $06. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | The primary and its ground child use the same physical pool. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Descriptor entry containing the selected-actor lookup. |
| `02:AB8A` | `9A AB` | `02` | `02:AB9A` | `02:AB89` | Linked effect motion row update. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D0A0

Ordinary pass over nine $40-byte weapon slots

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8
80:D0A5  16   8   TCD               ; Select each record as direct page.
80:D0A6  16   8   SEP #$30
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF
80:D0AC   8   8   JSR $D0F0         ; Update any nonzero header.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; Switch scan path if the mode changed.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040
80:D0BA  16   8   CMP #$1318        ; Limit $1318 is exclusive. The last record starts at $12D8.
80:D0BD  16   8   BCC $80:D0A5
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted pass

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD
80:D0CE   8   8   BPL $80:D0D5      ; Only a negative active header updates.
80:D0D0   8   8   JSR $D0FA         ; Enter after the coordinate snapshot.
80:D0D3   8   8   BRA $80:D0DD
```

### 80:D0D5

Visibility-only alternative and loop advance

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; A positive active header reaches the service only with bit 7 of +$0E set.
80:D0D9   8   8   JSL $00D859
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; If the mode cleared, return to the ordinary advance.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Select a weapon bridge by doubled byte ID

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Snapshot integer X at +$22.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Snapshot integer Y at +$24.
80:D0FA  16   8   SEP #$20
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:D100   8   8   LDA $0A
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; The tail jump keeps the short return address of the scan caller.
```

### 80:F99F

Single bridge shared by two indexed words

```asm
; Source    M   X   Instruction       Interpretation
80:F99F   8   8   JSL $02ADB5       ; Both IDs enter the same long routine. RTS then returns to the scan caller.
80:F9A3   8   8   RTS
```

### 02:ADB5

Dispatch major offsets without scaling

```asm
; Source    M   X   Instruction       Interpretation
02:ADB5   8   8   LDX $01           ; The stored byte is already an even table offset.
02:ADB7   8   8   JMP ($ADBA,X)     ; Eight bank-$02 words cover offsets $00 through $0E. No local bounds check.
```

### 02:ADCA

Default to the primary path

```asm
; Source    M   X   Instruction       Interpretation
02:ADCA   8   8   LDA #$02
02:ADCC   8   8   STA $01           ; Start at major offset $02.
02:ADCE   8   8   LDA #$FF
02:ADD0   8   8   STA $10
02:ADD2   8   8   STZ $30
02:ADD4   8   8   STZ $12
02:ADD6   8   8   STZ $38           ; Reset the termination latch.
02:ADD8   8   8   LDA #$25
02:ADDA   8   8   STA $16           ; Set sequence group $25.
02:ADDC   8   8   LDA $0B
02:ADDE   8   8   BEQ $02:AE0D      ; Zero parameter branches to primary setup.
```

### 02:ADE0

Nonzero parameter selects the timed child

```asm
; Source    M   X   Instruction       Interpretation
02:ADE0   8   8   LDA #$0C
02:ADE2   8   8   STA $01           ; Set the major offset and +$30 to $0C.
02:ADE4   8   8   STA $30
02:ADE6   8   8   LDA #$3C
02:ADE8   8   8   STA $37           ; Set the first timer to $3C.
02:ADEA   8   8   LDA #$0A
02:ADEC   8   8   STA $18
02:ADEE   8   8   INC $0A0D         ; Account for the child here.
02:ADF1   8   8   REP #$20
02:ADF3  16   8   LDA #$0100
02:ADF6  16   8   JSR $AFAE         ; Set signed horizontal speed of magnitude $0100.
02:ADF9  16   8   LDA #$FC00
02:ADFC  16   8   STA $1C           ; Store $FC00 for downward movement under the subtraction service.
02:ADFE  16   8   LDA #$B7C4
02:AE01  16   8   STA $20
02:AE03  16   8   SEP #$20
02:AE05   8   8   STZ $2B           ; Clear contact flags.
02:AE07   8   8   LDA #$01
02:AE09   8   8   JML $08C690       ; Initialize sequence one.
```

### 02:AE0D

Primary shot setup and first environment check

```asm
; Source    M   X   Instruction       Interpretation
02:AE0D   8   8   LDA #$02
02:AE0F   8   8   STA $18
02:AE11   8   8   LDA $09E9
02:AE14   8   8   AND #$70
02:AE16   8   8   ORA #$06
02:AE18   8   8   STA $11           ; Adopt bits $70 of player attributes and set $06.
02:AE1A   8   8   JSL $01892B       ; Place using the player and the +$3C offset index.
02:AE1E   8   8   STZ $29
02:AE20   8   8   REP #$20
02:AE22  16   8   LDA #$0500
02:AE25  16   8   JSR $AFAE         ; Set signed horizontal speed of magnitude $0500.
02:AE28  16   8   STZ $1C
02:AE2A  16   8   LDA #$B7B4
02:AE2D  16   8   STA $20           ; Set the initial table reference to $B7B4.
02:AE2F  16   8   LDA #$A139
02:AE32  16   8   STA $31
02:AE34  16   8   SEP #$20
02:AE36   8   8   STZ $2A
02:AE38   8   8   JSR $B018         ; This initial check also tests $0A48.
02:AE3B   8   8   BEQ $02:AE41
02:AE3D   8   8   LDA #$39          ; Select request $39 after a rewrite.
02:AE3F   8   8   BRA $02:AE43
```

### 02:AE41

Finish initialization even if the ID changed

```asm
; Source    M   X   Instruction       Interpretation
02:AE41   8   8   LDA #$38          ; Choose request $38 for the ordinary result.
02:AE43   8   8   JSL $008549       ; Submit the chosen request.
02:AE47   8   8   LDA #$06
02:AE49   8   8   JSL $08C690       ; Both outcomes initialize sequence six.
02:AE4D   8   8   JSL $08C9B8
02:AE51   8   8   JML $00D859       ; Transfer to the visibility service.
```

### 02:AFAE

Horizontal sign from a word BIT

```asm
; Source    M   X   Instruction       Interpretation
02:AFAE  16   8   BIT $10           ; With M16, V samples bit 6 of +$11.
02:AFB0  16   8   BVS $02:AFB6      ; Set means keep the positive magnitude. Otherwise negate it.
02:AFB2  16   8   EOR #$FFFF
02:AFB5  16   8   INC A
02:AFB6  16   8   STA $1A           ; Store the signed velocity word.
02:AFB8  16   8   RTS
```

### 02:AE55

Primary visibility gate

```asm
; Source    M   X   Instruction       Interpretation
02:AE55   8   8   LDA $0E
02:AE57   8   8   BNE $02:AE5E      ; Continue only for nonzero +$0E.
02:AE59   8   8   LDA #$0A
02:AE5B   8   8   STA $01           ; Otherwise schedule release for the next update.
02:AE5D   8   8   RTL
```

### 02:AE5E

Update the primary action and recheck the environment

```asm
; Source    M   X   Instruction       Interpretation
02:AE5E   8   8   LDX $02
02:AE60   8   8   JSR ($AE74,X)     ; Two local action words.
02:AE63   8   8   STZ $2A           ; Clear the probe offset after the action.
02:AE65   8   8   JSR $B01D         ; The repeated check bypasses the initial $0A48 test.
02:AE68   8   8   JSL $08C9B8
02:AE6C   8   8   JSL $00D9E3       ; Move horizontally even on an ID rewrite.
02:AE70   8   8   JML $00D859
```

### 02:AE78

First primary action

```asm
; Source    M   X   Instruction       Interpretation
02:AE78   8   8   LDA $0F
02:AE7A   8   8   BPL $02:AE86      ; Negative +$0F selects action two and sequence seven.
02:AE7C   8   8   LDA #$02
02:AE7E   8   8   STA $02
02:AE80   8   8   LDA #$07
02:AE82   8   8   JSL $08C690
02:AE86   8   8   JSL $08C673
02:AE8A   8   8   JSR $AF7B         ; Try the timed child before refreshing the table reference.
02:AE8D   8   8   JMP $AF6A         ; Tail jump to the low-nibble lookup.
```

### 02:AE90

Second primary action

```asm
; Source    M   X   Instruction       Interpretation
02:AE90   8   8   JSL $08C673
02:AE94   8   8   JSR $AFB9         ; Attempt a separate effect first.
02:AE97   8   8   JMP $AF7B         ; Then attempt the same timed child.
```

### 02:AF6A

Update the primary reference

```asm
; Source    M   X   Instruction       Interpretation
02:AF6A   8   8   REP #$20
02:AF6C  16   8   LDA $0F
02:AF6E  16   8   AND #$000F        ; Only the low nibble of +$0F participates.
02:AF71  16   8   ASL A
02:AF72  16   8   ASL A
02:AF73  16   8   ADC #$B7B4        ; The shifts give a four-byte stride and clear carry.
02:AF76  16   8   STA $20           ; Store $B7B4 + 4 * nibble.
02:AF78  16   8   SEP #$20
02:AF7A   8   8   RTS
```

### 02:B018

Decide whether to rewrite this record

```asm
; Source    M   X   Instruction       Interpretation
02:B018   8   8   LDA $0A48
02:B01B   8   8   BNE $02:B03F      ; Only setup includes the $0A48 shortcut.
02:B01D   8   8   STZ $29
02:B01F   8   8   JSL $08CB5C
02:B023   8   8   AND #$3F          ; Mask the probe result to six bits.
02:B025   8   8   CMP #$0E
02:B027   8   8   BEQ $02:B03F
02:B029   8   8   CMP #$0D
02:B02B   8   8   BEQ $02:B03F      ; Codes $0E and $0D both select the rewrite.
02:B02D   8   8   REP #$20
02:B02F  16   8   LDA $1F40
02:B032  16   8   BEQ $02:B036      ; A zero height reference disables this comparison.
02:B034  16   8   CMP $08
02:B036  16   8   SEP #$20
02:B038   8   8   BEQ $02:B03C      ; Equality also leaves the ID alone.
02:B03A   8   8   BCC $02:B03F      ; Rewrite if the nonzero reference is strictly less than unsigned integer Y.
02:B03C   8   8   LDA #$00          ; Return zero otherwise.
02:B03E   8   8   RTS
```

### 02:B03F

Reclassify the existing shot in place

```asm
; Source    M   X   Instruction       Interpretation
02:B03F   8   8   LDA #$0E
02:B041   8   8   STA $01           ; Set major offset $0E.
02:B043   8   8   STZ $02           ; Restart its local action at zero.
02:B045   8   8   STA $0B           ; Set the parameter to $0E.
02:B047   8   8   LDA #$23
02:B049   8   8   STA $0A           ; Set ID $23 and return with A=$23. No allocation occurs.
02:B04B   8   8   RTS
```

### 02:AE9A

Timed child dispatcher

```asm
; Source    M   X   Instruction       Interpretation
02:AE9A   8   8   LDX $02
02:AE9C   8   8   JSR ($AEA3,X)     ; Select the three child actions.
02:AE9F   8   8   JML $08CD5E       ; Every local return reaches the contact service, even when scheduling release.
```

### 02:AEA9

Expire before testing contact

```asm
; Source    M   X   Instruction       Interpretation
02:AEA9   8   8   DEC $37
02:AEAB   8   8   BNE $02:AEB2      ; The call reducing the first timer to zero bypasses the contact test.
02:AEAD   8   8   LDA #$0A
02:AEAF   8   8   STA $01           ; Schedule release directly.
02:AEB1   8   8   RTS
```

### 02:AEB2

Handle contact during the first countdown

```asm
; Source    M   X   Instruction       Interpretation
02:AEB2   8   8   LDA #$01
02:AEB4   8   8   STA $2F           ; Default +$2F to one.
02:AEB6   8   8   LDA $2B
02:AEB8   8   8   BIT #$04
02:AEBA   8   8   BEQ $02:AED2      ; Bit $04 clear skips the transition and keeps moving.
02:AEBC   8   8   LDA #$02
02:AEBE   8   8   STA $02           ; Bit set enters action two.
02:AEC0   8   8   STZ $30
02:AEC2   8   8   LDA #$3C
02:AEC4   8   8   STA $37           ; Restart at $3C.
02:AEC6   8   8   REP #$20
02:AEC8  16   8   LDA #$0200
02:AECB  16   8   JSR $AFAE         ; Set horizontal magnitude $0200.
02:AECE  16   8   SEP #$20
02:AED0   8   8   STZ $2F
02:AED2   8   8   JSL $00D9AF       ; Update both axes after either outcome.
02:AED6   8   8   RTS
```

### 02:AED7

Second timeout starts the final sequence

```asm
; Source    M   X   Instruction       Interpretation
02:AED7   8   8   DEC $37
02:AED9   8   8   BNE $02:AEE6      ; Nonzero remaining time still requires the continuation tests.
02:AEDB   8   8   LDA #$04
02:AEDD   8   8   STA $02           ; Select action four.
02:AEDF   8   8   LDA #$02
02:AEE1   8   8   JSL $08C690       ; Initialize sequence two.
02:AEE5   8   8   RTS
```

### 02:AEE6

Continue only with contact and visibility

```asm
; Source    M   X   Instruction       Interpretation
02:AEE6   8   8   LDA $2B
02:AEE8   8   8   BIT #$04
02:AEEA   8   8   BEQ $02:AEDB      ; Loss of bit $04 also starts action four.
02:AEEC   8   8   BIT #$03
02:AEEE   8   8   BNE $02:AEDB      ; Either low contact bit terminates this action.
02:AEF0   8   8   JSL $08C673
02:AEF4   8   8   JSL $00D859
02:AEF8   8   8   LDA $0E
02:AEFA   8   8   BEQ $02:AEDB      ; A zero visibility result does likewise.
02:AEFC   8   8   JSL $00D9E3       ; Only the continuing path moves horizontally here.
02:AF00   8   8   RTS
```

### 02:AF01

Wait for sequence flag bit 7

```asm
; Source    M   X   Instruction       Interpretation
02:AF01   8   8   LDA $0F
02:AF03   8   8   BPL $02:AF09      ; Skip scheduling release while bit 7 is clear.
02:AF05   8   8   LDA #$0A
02:AF07   8   8   STA $01           ; Write major offset $0A.
02:AF09   8   8   JSL $08C673
02:AF0D   8   8   JSL $00D859
02:AF11   8   8   JSL $00D9E3       ; Still move on the transition update.
02:AF15   8   8   RTS
```

### 02:AF16

Three major offsets share this termination handler

```asm
; Source    M   X   Instruction       Interpretation
02:AF16   8   8   LDA $0B
02:AF18   8   8   BNE $02:AF3A      ; A nonzero parameter branches directly to release.
02:AF1A   8   8   LDX $38
02:AF1C   8   8   BNE $02:AF26
02:AF1E   8   8   INC $38           ; For parameter zero set the one-time latch.
02:AF20   8   8   LDA #$08
02:AF22   8   8   JSL $08C690       ; Initialize sequence eight just once.
02:AF26   8   8   LDA $0F
02:AF28   8   8   BPL $02:AF2E
02:AF2A   8   8   LDA #$0A
02:AF2C   8   8   STA $01           ; Negative +$0F schedules release.
02:AF2E   8   8   JSL $08C673
02:AF32   8   8   JSL $08C9B8
02:AF36   8   8   JML $00D859
```

### 02:AF3A

Common release

```asm
; Source    M   X   Instruction       Interpretation
02:AF3A   8   8   DEC $0A0D         ; Decrement the shared active count.
02:AF3D   8   8   JML $00DB67       ; Tail-call the record clear service.
```

### 00:DB67

Clear the weapon record

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Zero the header and action words.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E           ; Also zero the words at +$0E and +$2C.
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 02:AF41

Range gate for major offset $0E

```asm
; Source    M   X   Instruction       Interpretation
02:AF41   8   8   JSL $00D813
02:AF45   8   8   BCC $02:AF4C      ; Carry clear permits the action dispatch.
02:AF47   8   8   LDA #$0A
02:AF49   8   8   STA $01           ; Outside the expanded window schedule release.
02:AF4B   8   8   RTL
```

### 02:AF4C

Select the rewritten record action

```asm
; Source    M   X   Instruction       Interpretation
02:AF4C   8   8   LDX $02
02:AF4E   8   8   JMP ($AF51,X)     ; Tail dispatch by +$02 through two words.
```

### 02:AF55

First action of the rewritten shot

```asm
; Source    M   X   Instruction       Interpretation
02:AF55   8   8   LDA #$02
02:AF57   8   8   STA $02           ; Advance before attempting either effect, preventing automatic retry.
02:AF59   8   8   JSR $AFDE         ; Request up to two linked effects.
02:AF5C   8   8   LDA #$05
02:AF5E   8   8   JSL $08C690       ; Select sequence five.
02:AF62   8   8   JML $08C9B8
```

### 02:AF66

Later action of the rewritten shot

```asm
; Source    M   X   Instruction       Interpretation
02:AF66   8   8   JML $00D9E3       ; Horizontal motion only after passing the range gate.
```

### 02:AF7B

Check before requesting a ground child

```asm
; Source    M   X   Instruction       Interpretation
02:AF7B   8   8   LDA $09CC
02:AF7E   8   8   AND #$03
02:AF80   8   8   BNE $02:AFAD      ; Only updates with $09CC modulo four equal to zero attempt the probe.
02:AF82   8   8   LDA #$18
02:AF84   8   8   STA $2A           ; Set vertical offset $18 before the terrain service.
02:AF86   8   8   JSL $08CB5C
02:AF8A   8   8   CMP #$33
02:AF8C   8   8   BCC $02:AFAD      ; Use the unmasked result. Values below $33 skip the allocation.
02:AF8E   8   8   JSL $00DB02       ; Request another weapon slot.
```

### 02:AF92

Configure the child only when allocation succeeds

```asm
; Source    M   X   Instruction       Interpretation
02:AF92   8  16   BNE $02:AFAB      ; Exhaustion skips initialization. The primary remains active.
02:AF94   8  16   INC $0000,X
02:AF97   8  16   LDA #$0E
02:AF99   8  16   STA $000A,X       ; Write ID $0E into this distinct weapon slot.
02:AF9C   8  16   LDA #$01
02:AF9E   8  16   STA $000B,X       ; Parameter one selects the ground path.
02:AFA1   8  16   LDA $11
02:AFA3   8  16   STA $0011,X       ; Copy attributes including the direction bit.
02:AFA6   8  16   REP #$20
02:AFA8  16  16   JSR $B00D         ; Copy the two integer coordinates only.
02:AFAB  16  16   SEP #$30
02:AFAD   8   8   RTS
```

### 00:DB02

Scan the nine weapon slots

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30
00:DB04  16  16   LDX #$10D8
00:DB07  16  16   LDA $0000,X       ; Test for a zero word.
00:DB0A  16  16   BEQ $00:DAFF      ; Select the first match.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318        ; A full search ends with X=$1318 and Z clear.
00:DB15  16  16   BCC $00:DB07
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01
00:DB1B   8  16   RTL
```

### 00:DAFF

Return from a successful allocation

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M8 and Z, leaving X16.
00:DB01   8  16   RTL
```

### 02:AFB9

Try an independent trail effect during primary action two

```asm
; Source    M   X   Instruction       Interpretation
02:AFB9   8   8   LDA $09CC
02:AFBC   8   8   AND #$03
02:AFBE   8   8   BNE $02:AFDD      ; Only every fourth shared tick qualifies.
02:AFC0   8   8   JSL $00DAB1       ; Use the $20-byte effect pool.
```

### 02:AFC4

Set up a trail effect

```asm
; Source    M   X   Instruction       Interpretation
02:AFC4   8  16   BNE $02:AFDB      ; An unsuccessful search skips the stores.
02:AFC6   8  16   INC $0000,X
02:AFC9   8  16   LDA #$06
02:AFCB   8  16   STA $000A,X       ; Assign effect ID $06.
02:AFCE   8  16   LDA $11
02:AFD0   8  16   STA $0011,X
02:AFD3   8  16   STZ $000B,X       ; Parameter zero selects the unlinked variant.
02:AFD6   8  16   REP #$20
02:AFD8  16  16   JSR $B00D
02:AFDB  16  16   SEP #$30
02:AFDD   8   8   RTS
```

### 02:AFDE

Request up to two linked underwater effects

```asm
; Source    M   X   Instruction       Interpretation
02:AFDE   8   8   REP #$10
02:AFE0   8  16   LDY #$0001        ; Start with Y=1 and repeat for Y=0.
02:AFE3   8  16   JSL $00DAB1
02:AFE7   8  16   BNE $02:B00A      ; Stop on the first failure. An earlier success is retained.
02:AFE9   8  16   INC $0000,X
02:AFEC   8  16   LDA #$06
02:AFEE   8  16   STA $000A,X
02:AFF1   8  16   TYA
02:AFF2   8  16   ORA #$80
02:AFF4   8  16   STA $000B,X       ; The variants are $81 then $80.
02:AFF7   8  16   LDA $11
02:AFF9   8  16   STA $0011,X
02:AFFC   8  16   REP #$20
02:AFFE  16  16   JSR $B00D
02:B001  16  16   TDC               ; Transfer the parent direct page into A16.
02:B002  16  16   STA $000C,X       ; Store it as the two-byte parent link.
02:B005  16  16   SEP #$20
02:B007   8  16   DEY
02:B008   8  16   BPL $02:AFE3      ; After the second success Y wraps to $FFFF and terminates the loop.
02:B00A   8  16   SEP #$10
02:B00C   8   8   RTS
```

### 02:B00D

Share the integer position copy

```asm
; Source    M   X   Instruction       Interpretation
02:B00D  16  16   LDA $05
02:B00F  16  16   STA $0005,X       ; Copy X at +$05 to the allocated slot.
02:B012  16  16   LDA $08
02:B014  16  16   STA $0008,X       ; Copy Y at +$08. Fraction bytes are untouched.
02:B017  16  16   RTS
```

### 00:DAB1

Locate an effect record

```asm
; Source    M   X   Instruction       Interpretation
00:DAB1   8  16   REP #$30
00:DAB3  16  16   LDX #$0B48
00:DAB6  16  16   LDA $0000,X       ; Read a word header in the effect pool.
00:DAB9  16  16   BEQ $00:DAFF
00:DABB  16  16   TXA
00:DABC  16  16   CLC
00:DABD  16  16   ADC #$0020
00:DAC0  16  16   TAX
00:DAC1  16  16   CPX #$0CC8        ; There are twelve $20-byte slots below $0CC8.
00:DAC4  16  16   BCC $00:DAB6
00:DAC6  16  16   SEP #$20
00:DAC8   8  16   LDA #$01
00:DACA   8  16   RTL
```

### 80:D14D

Dispatch the separate effects

```asm
; Source    M   X   Instruction       Interpretation
80:D14D   8   8   SEP #$20
80:D14F   8   8   LDA #$80
80:D151   8   8   TRB $0E
80:D153   8   8   LDA $0A           ; ID $06 selects a $0C displacement.
80:D155   8   8   ASL A
80:D156   8   8   TAX
80:D157   8   8   JMP ($F9EA,X)     ; Read a bank-$80 word from the effect table.
```

### 80:FA1E

Effect bridge used by the two producer paths

```asm
; Source    M   X   Instruction       Interpretation
80:FA1E   8   8   JSL $02AAA4       ; ID $06 in the effect pool reaches $02:AAA4.
80:FA22   8   8   RTS
```

### 02:AAA4

Separate the two parameter classes

```asm
; Source    M   X   Instruction       Interpretation
02:AAA4   8   8   LDA $0B
02:AAA6   8   8   BPL $02:AAAB      ; The zero-parameter trail uses $02:AAAB.
02:AAA8   8   8   JMP $AB37         ; Negative parameters $81 and $80 enter $02:AB37.
```

### 08:B6EA

Player admission and weapon search

```asm
; Source    M   X   Instruction       Interpretation
08:B6EA   8   8   LDA $35
08:B6EC   8   8   CMP $67
08:B6EE   8   8   BCS $08:B6E2      ; Require the active count below the selected limit.
08:B6F0   8   8   LDA $1F1E
08:B6F3   8   8   BNE $08:B6E2      ; A pending $1F1E blocks admission.
08:B6F5   8   8   LDA $33
08:B6F7   8   8   BEQ $08:B711
08:B6F9   8   8   LDA $A5
08:B6FB   8   8   BIT #$04
08:B6FD   8   8   BNE $08:B6E2
08:B6FF   8   8   LDA $33
08:B701   8   8   CMP #$02
08:B703   8   8   BEQ $08:B711
08:B705   8   8   CMP #$06
08:B707   8   8   BEQ $08:B711
08:B709   8   8   CMP #$0C
08:B70B   8   8   BEQ $08:B711
08:B70D   8   8   LDA $7D
08:B70F   8   8   BNE $08:B6E2      ; Selection $10 also passes through this state gate.
08:B711   8   8   JSL $00DB02       ; Request a free weapon slot before resolving the selected ID.
```

### 08:B715

Activate an accepted candidate

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; Pool exhaustion exits without calling the descriptor helper.
08:B717   8  16   JSR $B837         ; The descriptor writes the selected actor byte.
08:B71A   8  16   BEQ $08:B795
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E
08:B720   8  16   JSR $C4E9
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731
08:B727   8  16   LDA #$40
08:B729   8  16   TRB $87
08:B72B   8  16   LDA #$03
08:B72D   8  16   JSL $008549
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795      ; A nonzero +$3D can still prevent activation.
08:B735   8  16   INC $35           ; Count the primary shot in the player record.
08:B737   8  16   INC $0000,X       ; Set the low header byte.
08:B73A   8  16   STZ $0018,X
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X
08:B746   8  16   LDY #$0000
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A      ; Selection $10 leaves Y at zero.
08:B74F   8  16   LDA $1F35
08:B752   8  16   BEQ $08:B75A
08:B754   8  16   STA $0030,X
08:B757   8  16   LDY #$0001
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X       ; Primary Speed Burner starts with parameter zero.
```

### 08:B8C9

Select the default actor row after the resource gate

```asm
; Source    M   X   Instruction       Interpretation
08:B8C9  16  16   STZ $0004         ; Start with row displacement zero.
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF
08:B8D1  16  16   CMP #$0004
08:B8D4  16  16   BNE $08:B902      ; Only request four takes the surcharge path.
```

### 08:B8FC

Resolve selection $10 to a weapon actor

```asm
; Source    M   X   Instruction       Interpretation
08:B8FC  16  16   LDA #$000B        ; The surcharge path sets the second row offset to eleven.
08:B8FF  16  16   STA $0004
08:B902  16  16   SEP #$20          ; Ordinary requests enter here.
08:B904   8  16   LDA $33
08:B906   8  16   LSR A             ; Selection $10 halves to ordinal eight.
08:B907   8  16   CLC
08:B908   8  16   ADC $0004
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; With DBR=$06, $AF69 holds $0E. The second row at $AF74 holds $17.
08:B90F   8  16   BMI $08:B92D
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; Both results branch to the ordinary descriptor write.
```

### 08:B923

Commit the selected ID to the candidate in Y

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Store the selected actor in +$0A.
08:B926   8  16   STZ $0012,X       ; X still holds the row index here.
08:B929   8  16   LDA $000A,Y
08:B92C   8  16   TYX               ; Recover the candidate address for the caller.
08:B92D   8  16   SEP #$20
08:B92F   8  16   RTS
```

### 80:CEF1

One scheduler path into the two record scans

```asm
; Source    M   X   Instruction       Interpretation
80:CEF1   8   8   LDA $1F35
80:CEF4   8   8   BEQ $80:CF10      ; On this path zero $1F35 skips both calls.
80:CEF6   8   8   LDA $1F25
80:CEF9   8   8   BEQ $80:CF00      ; A clear $1F25 selects the ordinary weapon scan.
80:CEFB   8   8   JSR $D0C2         ; Otherwise use the restricted scan.
80:CEFE   8   8   BRA $80:CF03
```

### 80:CF00

Ordinary weapon scan and selection of the effect pass

```asm
; Source    M   X   Instruction       Interpretation
80:CF00   8   8   JSR $D0A0         ; Process weapon records.
80:CF03   8   8   LDA $1F25
80:CF06   8   8   BEQ $80:CF0D      ; With $1F25 clear the ordinary effect scan follows.
80:CF08   8   8   JSR $D124
80:CF0B   8   8   BRA $80:CF10
```

### 80:CF0D

Ordinary effect scan

```asm
; Source    M   X   Instruction       Interpretation
80:CF0D   8   8   JSR $D107         ; Call the $0B48 record loop.
```

### 80:D107

Match the effect dispatcher to the effect allocator

```asm
; Source    M   X   Instruction       Interpretation
80:D107   8   8   REP #$20
80:D109  16   8   LDA #$0B48        ; The first record begins at $0B48.
80:D10C  16   8   TCD
80:D10D  16   8   SEP #$30
80:D10F   8   8   LDA $00
80:D111   8   8   BEQ $80:D116
80:D113   8   8   JSR $D14D         ; Process every occupied header.
80:D116   8   8   REP #$21
80:D118  16   8   TDC
80:D119  16   8   ADC #$0020
80:D11C  16   8   CMP #$0CC8        ; The exclusive $0CC8 endpoint matches the allocator.
80:D11F  16   8   BCC $80:D10C
80:D121  16   8   SEP #$30
80:D123   8   8   RTS
```

### 02:AB37

Initialize the two linked effects

```asm
; Source    M   X   Instruction       Interpretation
02:AB37   8   8   LDX $01
02:AB39   8   8   BNE $02:AB73      ; Subsequent calls go straight to the parent check.
02:AB3B   8   8   INC $01
02:AB3D   8   8   INC $0A0D         ; Each initialized effect contributes to the shared active count.
02:AB40   8   8   LDA #$02
02:AB42   8   8   STA $18
02:AB44   8   8   LDA $0B
02:AB46   8   8   AND #$7F
02:AB48   8   8   TAX
02:AB49   8   8   LDA $B5D8,X       ; Use the low seven parameter bits to select a starting offset.
02:AB4C   8   8   STA $1E
02:AB4E   8   8   LDA #$01
02:AB50   8   8   STA $1F
02:AB52   8   8   STA $0E
02:AB54   8   8   REP #$30
02:AB56  16  16   LDX #$0003
02:AB59  16  16   LDA $0B
02:AB5B  16  16   LSR A
02:AB5C  16  16   BCC $02:AB61      ; Even $80 adds three pixels to Y. Odd $81 selects minus three.
02:AB5E  16  16   LDX #$FFFD
02:AB61  16  16   TXA
02:AB62  16  16   CLC
02:AB63  16  16   ADC $08
02:AB65  16  16   STA $08           ; Store the displaced integer Y.
02:AB67  16  16   SEP #$30
02:AB69   8   8   LDA #$25
02:AB6B   8   8   STA $16
02:AB6D   8   8   LDA #$06
02:AB6F   8   8   JSL $08C690
```

### 02:AB73

Check parent and visibility before updating an effect

```asm
; Source    M   X   Instruction       Interpretation
02:AB73   8   8   REP #$10
02:AB75   8  16   LDX $0C           ; Use the two-byte link as a low-RAM address.
02:AB77   8  16   LDA $0000,X
02:AB7A   8  16   SEP #$10
02:AB7C   8   8   BEQ $02:AB82      ; Zero parent header releases the effect. There is no ID comparison.
02:AB7E   8   8   LDA $0E
02:AB80   8   8   BNE $02:AB89      ; A live parent and nonzero local visibility continue at $02:AB89.
02:AB82   8   8   DEC $0A0D         ; Otherwise undo the active count and release.
02:AB85   8   8   JML $00DB5C
```

### 02:AB89

Update a live linked effect

```asm
; Source    M   X   Instruction       Interpretation
02:AB89   8   8   JSR $AB9A         ; Renew the motion row if its timer expired.
02:AB8C   8   8   JSL $00D9AF       ; Apply the two velocity components.
02:AB90   8   8   JSR $ABC5
02:AB93   8   8   JSR $ABD8
02:AB96   8   8   JML $00D859       ; Finish with the visibility test.
```

### 02:AB9A

Eight-row linked-effect motion cycle

```asm
; Source    M   X   Instruction       Interpretation
02:AB9A   8   8   DEC $1F
02:AB9C   8   8   BNE $02:ABC4      ; Keep the existing velocities until the timer reaches zero.
02:AB9E   8   8   LDX $1E
02:ABA0   8   8   LDA $B5A7,X       ; Load a new duration at the byte cursor.
02:ABA3   8   8   STA $1F
02:ABA5   8   8   LDA $B5A8,X
02:ABA8   8   8   STA $12
02:ABAA   8   8   REP #$20
02:ABAC  16   8   LDA $B5A9,X       ; Read the horizontal word from row offset two.
02:ABAF  16   8   STA $1A
02:ABB1  16   8   LDA $B5AB,X       ; Read the vertical word at offset four.
02:ABB4  16   8   STA $1C
02:ABB6  16   8   SEP #$20
02:ABB8   8   8   TXA
02:ABB9   8   8   CLC
02:ABBA   8   8   ADC #$06          ; Advance by six bytes and wrap at $30.
02:ABBC   8   8   CMP #$30
02:ABBE   8   8   BCC $02:ABC2
02:ABC0   8   8   LDA #$00
02:ABC2   8   8   STA $1E
02:ABC4   8   8   RTS
```

### 08:CB76

Construct the terrain sample using signed offsets

```asm
; Source    M   X   Instruction       Interpretation
08:CB76   8  16   STZ $01
08:CB78   8  16   LDA $29,X         ; X indexes the calling record while the direct page is zero.
08:CB7A   8  16   BPL $08:CB7E
08:CB7C   8  16   DEC $01
08:CB7E   8  16   CLC
08:CB7F   8  16   ADC $05,X         ; Add the sign-extended horizontal offset to integer X.
08:CB81   8  16   STA $00
08:CB83   8  16   LDA $06,X
08:CB85   8  16   ADC $01
08:CB87   8  16   STA $01
08:CB89   8  16   STZ $03
08:CB8B   8  16   LDA $2A,X         ; Read the vertical offset.
08:CB8D   8  16   BPL $08:CB91
08:CB8F   8  16   DEC $03
08:CB91   8  16   CLC
08:CB92   8  16   ADC $08,X         ; Use integer Y plus that signed byte.
08:CB94   8  16   STA $02
08:CB96   8  16   AND #$F0
08:CB98   8  16   STA $0A
08:CB9A   8  16   LDA $09,X
08:CB9C   8  16   ADC $03
08:CB9E   8  16   STA $03
```

### 00:D9AF

Integrate the falling child coordinates

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add horizontal speed to the low position word.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Use the horizontal sign and carry for the high byte.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract vertical velocity from the low Y word.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Complete the high byte using sign extension and borrow.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP
```

### 08:CD5E

Refresh contact flags after the child action

```asm
; Source    M   X   Instruction       Interpretation
08:CD5E   8   8   PHP
08:CD5F   8   8   PHD
08:CD60   8   8   REP #$30
08:CD62  16  16   LDA $20
08:CD64  16  16   BEQ $08:CD7B      ; A zero +$20 pointer bypasses contact work.
08:CD66  16  16   TDC
08:CD67  16  16   TAX
08:CD68  16  16   LDA #$0000
08:CD6B  16  16   TCD
08:CD6C  16  16   STZ $14
08:CD6E  16  16   LDA $2B,X
08:CD70  16  16   AND #$FF00        ; Clear the contact byte while retaining the adjacent byte.
08:CD73  16  16   STA $2B,X
08:CD75  16  16   JSR $CE4C         ; Run both contact helpers after the action has consumed the previous flags.
08:CD78  16  16   JSR $CD8D
08:CD7B  16  16   PLD
08:CD7C  16  16   PLP
```

## Sources

- `docs/parity/x2-speed-burner/README.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-service-01892b.md`
- `docs/parity/native-code/x2/x2-service-08ba64.md`

## Open questions

- Static control flow establishes the local tests and writes. No new runtime trace verifies terrain outcomes, slot availability or the timing of sequence flags.
- The linked effects test only the header at the saved parent address. Slot reuse before the effect pass could keep a stale link alive. A concrete occurrence has not been observed here.
- The XSharp Speed Burner review identifies a material-only adapter. A native comparison must also account for setup-only $0A48 and the strict nonzero waterline check on later updates.
