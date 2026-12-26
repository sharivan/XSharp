# X2 — Four moving supports summoned by the stage $0A controller

X2 USA family zero has no direct $17 placement. Stage $0A record 69 is type 3 $61, parameter zero, (2624,368). Its bank $03 setup requests four family zero slots, gives them $17 with parameters 0,2,4,6 and a common Y of 384, and separately creates $63. All four target X coordinates are 128 pixels left of their corresponding starts. Initialization falls through to the first of 128 unobstructed approach calls. They carry the player by integer displacement, pin both requested horizontal camera limits on middle-phase support contact, oscillate in alternating directions when the companion enables mode two, and fall when the shared X comparison turns negative. The two $17 creation sites $08:F563 and $08:F5A0 use $00DB1C and the $1318 projectile pool. Their matching numeric ID is independent. Event-only import misses this family zero controller.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Family zero slot, stride $30 | +$00 | 1 | Nonzero means occupied. Under restricted updates only negative active bytes still dispatch. | `80:CFA9`, `80:CFCF`, `00:DB5E` |
| Family zero slot, stride $30 | +$01 | 1 | Even lifecycle offset zero, two or four. | `02:E0E5`, `02:E164`, `02:E1BD` |
| Family zero slot, stride $30 | +$02 | 1 | Nested byte offset. First phase uses zero and two. Middle phase uses zero, two, four and six. | `02:E0F1`, `02:E0FC`, `02:E166`, `02:E175`, `02:E181`, `02:E18F`, `02:E223`, `02:E241` |
| Family zero slot, stride $30 | +$05 | 2 | Integer X above fraction +$04. One pixel left per approach call. | `80:CFF3`, `02:E159`, `02:E1B5`, `08:CD31` |
| Family zero slot, stride $30 | +$08 | 2 | Integer Y above fraction +$07. Only the integer bytes are clamped on reversal. | `80:CFF7`, `02:E119`, `02:E20E`, `02:E212`, `02:E230`, `02:E234`, `02:E24D` |
| Family zero slot, stride $30 | +$0A | 1 | Local selector $17 of the $F59A pool. | `80:D001` |
| Family zero slot, stride $30 | +$0B | 1 | Even byte offset zero, two, four or six. Bit 1 selects the starting arc. Divide by two only for the acceleration table. | `02:E128`, `02:E157`, `02:E1E6`, `02:E1EF`, `02:E214`, `02:E236` |
| Family zero slot, stride $30 | +$0E | 1 | Activity flag whose high bit is cleared at dispatch and tested during restricted updates. | `80:CFFF`, `80:CFD6`, `00:DB62` |
| Family zero slot, stride $30 | +$10 | 1 | Record selector $93. | `02:E110` |
| Family zero slot, stride $30 | +$11 | 1 | Initial flag byte from $7F:8393. | `02:E108` |
| Family zero slot, stride $30 | +$12 | 1 | Set to four before entering the common finishing path. | `02:E10C` |
| Family zero slot, stride $30 | +$16 | 1 | Sequence group $8C for the initialization request. | `02:E133` |
| Family zero slot, stride $30 | +$18 | 1 | Initial state copied from $7F:8293. | `02:E102` |
| Family zero slot, stride $30 | +$1A | 2 | Signed horizontal speed in 8.8 pixels per movement update, -1 until target equality, then zero. | `02:E120`, `02:E168`, `02:E16A` |
| Family zero slot, stride $30 | +$1C | 2 | Signed 8.8 vertical speed subtracted from position, reset on release. | `02:E122`, `02:E1EB`, `02:E201`, `02:E21D`, `02:E23B`, `02:E1BF` |
| Family zero slot, stride $30 | +$1E | 1 | Unsigned vertical acceleration in 1/256 pixel units per update squared. Changes from four or eight to $40 on release. | `02:E12F`, `02:E1C5` |
| Family zero slot, stride $30 | +$20 | 2 | Collision descriptor pointer $E714 relative to the active data bank. | `02:E117` |
| Family zero slot, stride $30 | +$22 | 4 | Previous integer X and Y used to carry the player. | `80:CFF5`, `80:CFF9`, `08:CD34`, `08:CD40` |
| Family zero slot, stride $30 | +$26 | 2 | Initial integer Y baseline retained across both arcs. | `02:E11B`, `02:E20C`, `02:E22E` |
| Family zero slot, stride $30 | +$2C | 1 | Contact mask seeded with $80. Negative vertical separation sets bit zero. Only bits zero through six trigger player displacement. | `02:E13D`, `02:E14B`, `02:E185`, `02:E194` |
| Data bank $06 | $E71E | 8 | Four little-endian target X words $0AA0, $0AC0, $0AE0, $0B00. | `02:E15B` |
| Data bank $06 | $E726 | 8 | Four initial 8.8 magnitudes $016C, $016C, $0204, $0204. | `02:E1E8`, `02:E216`, `02:E238` |
| Data bank $06 | $E72E | 4 | Four acceleration bytes four, four, eight and eight. | `02:E12C` |
| Low WRAM | $1F28 | 1 | Pass selector rechecked after processing each candidate. | `80:CFB0`, `80:CFDE` |
| Low WRAM | $1E6E | 4 | Requested horizontal camera minimum and maximum forced to $0A80 only when the middle-phase contact mask has a low bit set. | `02:E1A3`, `02:E1A6` |
| Low WRAM | $09DD | 2 | Player integer X adjusted by the platform's delta. | `08:CD37`, `08:CD3A` |
| Low WRAM | $09E0 | 2 | Player integer Y adjusted by the platform's delta. | `08:CD43`, `08:CD46` |
| Low WRAM | $0A04 | 1 | Overlap flag bits 7 and 6 updated by the independent contact helper. | `08:D65F`, `08:D664`, `08:D66E` |
| WRAM $7F | $CD90 | 2 | Shared parent X. Release when the subtraction of 56 and support X has bit 15 set. | `03:D175`, `03:D26F`, `02:E1AD` |
| WRAM $7F | $CD94 | 1 | Setup clears this mode. Creator writes one after moving. Companion writes two to enable the arcs. | `03:D13D`, `03:D289`, `02:CD68`, `02:E1D8` |
| WRAM $7F | $CD9E | 1 | Companion's complete +$27 byte. Zero forces active oscillators to the hold state. | `02:CC95`, `02:E179` |
| Data bank $06 | $DB90 | 8 | Starting integer X words $0B20, $0B40, $0B60, $0B80. | `03:D1AA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5C8` | `3F F6` | `80` | `80:F63F` | `80:D005` | Word at $F59A plus twice selector $17 points inside bank $80. |
| `80:F640` | `E5 E0 02` | encoded | `02:E0E5` | `80:F63F` | Long operand linking this bridge to its handler. |
| `02:E0EB` | `F1 E0` | `02` | `02:E0F1` | `02:E0E7` | Offset $00 selects approach. |
| `02:E0ED` | `75 E1` | `02` | `02:E175` | `02:E0E7` | Offset $02 selects oscillation and release. |
| `02:E0EF` | `47 E2` | `02` | `02:E247` | `02:E0E7` | Offset $04 selects fall and cleanup. |
| `02:E0F6` | `FA E0` | `02` | `02:E0FA` | `02:E0F3` | Offset $00 selects initialization. |
| `02:E0F8` | `3B E1` | `02` | `02:E13B` | `02:E0F3` | Offset $02 selects approach update. |
| `02:E1D0` | `D8 E1` | `02` | `02:E1D8` | `02:E191` | Offset $00 selects shared mode check. |
| `02:E1D2` | `06 E2` | `02` | `02:E206` | `02:E191` | Offset $02 selects first arc. |
| `02:E1D4` | `28 E2` | `02` | `02:E228` | `02:E191` | Offset $04 selects second arc. |
| `02:E1D6` | `46 E2` | `02` | `02:E246` | `02:E191` | Offset $06 selects hold. |
| `03:D199` | `7D DA 00` | encoded | `00:DA7D` | `03:D198` | The creator explicitly allocates from the family zero pool, unlike the same numeric ID at $08:F563 and $08:F5A0 using $00DB1C. |
| `80:FE37` | `CE D0 03` | encoded | `03:D0CE` | `80:FE36` | Long operand calling the stage $0A type 3 parent. |
| `80:FE41` | `84 CC 02` | encoded | `02:CC84` | `80:FE40` | Long operand for the companion actor. |
| `03:D0D4` | `DC D0` | `03` | `03:D0DC` | `03:D0D0` | First parent parameter word for subtype zero. |
| `03:D0E1` | `E7 D0` | `03` | `03:D0E7` | `03:D0DE` | Initial parent lifecycle word. |
| `03:D0EE` | `14 D1` | `03` | `03:D114` | `03:D0E9` | Parent setup substate two. |
| `02:CC8A` | `8E CC` | `02` | `02:CC8E` | `02:CC86` | Companion parameter zero selects the status publisher. |
| `02:E148` | `AF D9 00` | encoded | `00:D9AF` | `02:E147` | Position integration with unmodified speed, PHP and PLP preserve widths. |
| `02:E207` | `8D D9 00` | encoded | `00:D98D` | `02:E206` | Subtract acceleration and integrate for state two and release. |
| `02:E229` | `A0 D9 00` | encoded | `00:D9A0` | `02:E228` | Add acceleration and integrate for state four. |
| `02:E144` | `51 D6 08` | encoded | `08:D651` | `02:E143` | Update player overlap bits independently of standing contact. |
| `02:E152` | `2E CD 08` | encoded | `08:CD2E` | `02:E151` | Transfer the integer movement to a supported player. |
| `02:E25B` | `5C DB 00` | encoded | `00:DB5C` | `02:E25A` | Clear the record after requesting the terminal effect. |
| `80:FC50` | `36 FE` | `80` | `80:FE36` | `80:D225` | Actor $61 creator word. |
| `80:FC54` | `40 FE` | `80` | `80:FE40` | `80:D225` | Actor $63 companion word. |
| `03:D0EC` | `F4 D0` | `03` | `03:D0F4` | `03:D0E9` | Initial setup request. |
| `03:D0F0` | `40 D2` | `03` | `03:D240` | `03:D0E9` | Wait on the new camera limit. |
| `03:D0F2` | `63 D2` | `03` | `03:D263` | `03:D0E9` | Timed parent movement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D001

Resolve the local ID in the active slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D001   8   8   LDA $0A
80:D003   8   8   ASL A
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; Use the $F59A table with twice ID $17, independent of other object pools.
```

### 80:F63F

Cross the bank boundary and return to the local caller.

```asm
; Source    M   X   Instruction       Interpretation
80:F63F   8   8   JSL $02E0E5       ; Call the selected handler with the active direct page.
80:F643   8   8   RTS
```

### 80:CFF1

Prepare each regular family zero dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Save the previous integer X and Y words at +$22 and +$24.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24
80:CFFB  16   8   SEP #$20
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Clear bit 7 before reading the local selector.
```

### 02:E0E5

Run one phase and return to the bridge.

```asm
; Source    M   X   Instruction       Interpretation
02:E0E5   8   8   LDX $01           ; Load an even lifecycle offset.
02:E0E7   8   8   JSR ($E0EB,X)     ; Indexed JSR selects a bank $02 word at $E0EB.
02:E0EA   8   8   RTL
```

### 02:E0F1

Select the first phase's substate.

```asm
; Source    M   X   Instruction       Interpretation
02:E0F1   8   8   LDX $02
02:E0F3   8   8   JMP ($E0F6,X)     ; Offset zero or two selects the word starting at $E0F6.
```

### 02:E0FA

Initialize a moving slot and fall through to its first approach update.

```asm
; Source    M   X   Instruction       Interpretation
02:E0FA   8   8   LDA #$02
02:E0FC   8   8   STA $02           ; Select substate two before the first motion.
02:E0FE   8   8   LDA $7F8293
02:E102   8   8   STA $18
02:E104   8   8   LDA $7F8393
02:E108   8   8   STA $11           ; Copy the shared $93 record's flags.
02:E10A   8   8   LDA #$04
02:E10C   8   8   STA $12
02:E10E   8   8   LDA #$93
02:E110   8   8   STA $10
02:E112   8   8   REP #$20
02:E114  16   8   LDA #$E714
02:E117  16   8   STA $20           ; Install the data-bank-relative $E714 descriptor.
02:E119  16   8   LDA $08
02:E11B  16   8   STA $26           ; Remember integer Y.
02:E11D  16   8   LDA #$FF00
02:E120  16   8   STA $1A           ; Start at signed 8.8 speed -1 horizontally with zero vertical speed.
02:E122  16   8   STZ $1C
02:E124  16   8   SEP #$20
02:E126   8   8   STZ $1F
02:E128   8   8   LDA $0B
02:E12A   8   8   LSR A             ; Divide the even parameter by two for a byte lookup.
02:E12B   8   8   TAX
02:E12C   8   8   LDA $E72E,X
02:E12F   8   8   STA $1E           ; Store the selected acceleration.
02:E131   8   8   LDA #$8C
02:E133   8   8   STA $16
02:E135   8   8   LDA #$0A
02:E137   8   8   JSL $08C690       ; Start sequence $0A.
```

### 02:E13B

Approach the target with contact checks active.

```asm
; Source    M   X   Instruction       Interpretation
02:E13B   8   8   LDA #$80
02:E13D   8   8   STA $2C           ; Seed +$2C with bit 7 only.
02:E13F   8   8   JSL $08CC7F
02:E143   8   8   JSL $08D651       ; Run the second contact helper before moving.
02:E147   8   8   JSL $00D9AF
02:E14B   8   8   LDA $2C
02:E14D   8   8   AND #$7F
02:E14F   8   8   BEQ $02:E155      ; Skip the contact response if no low bit remains.
02:E151   8   8   JSL $08CD2E
02:E155   8   8   REP #$20
02:E157  16   8   LDX $0B
02:E159  16   8   LDA $05
02:E15B  16   8   CMP $E71E,X       ; Compare integer X against the word at $E71E plus the unscaled even parameter.
02:E15E  16   8   SEP #$20
02:E160   8   8   BNE $02:E16C      ; Equality alone ends the approach.
02:E162   8   8   LDA #$02
02:E164   8   8   STA $01           ; Enter phase two, clear nested state and both horizontal speed bytes.
02:E166   8   8   STZ $02
02:E168   8   8   STZ $1A
02:E16A   8   8   STZ $1B
02:E16C   8   8   JSL $08C673       ; Update the sequence, then run the common camera-relative finish.
02:E170   8   8   JSL $00D859
02:E174   8   8   RTS
```

### 02:E175

Run the middle phase and test the shared release coordinate.

```asm
; Source    M   X   Instruction       Interpretation
02:E175   8   8   LDA $02
02:E177   8   8   BEQ $02:E183      ; State zero bypasses the override.
02:E179   8   8   LDA $7FCD9E
02:E17D   8   8   BNE $02:E183      ; If already active and $7F:CD9E falls to zero, force substate six.
02:E17F   8   8   LDA #$06
02:E181   8   8   STA $02
02:E183   8   8   LDA #$80
02:E185   8   8   STA $2C           ; Restart the contact mask before both helpers.
02:E187   8   8   JSL $08CC7F
02:E18B   8   8   JSL $08D651
02:E18F   8   8   LDX $02
02:E191   8   8   JSR ($E1D0,X)     ; Call one of four nested states.
02:E194   8   8   LDA $2C
02:E196   8   8   AND #$7F
02:E198   8   8   BEQ $02:E1AB      ; Only low contact bits trigger the response and two word writes.
02:E19A   8   8   JSL $08CD2E
02:E19E   8   8   REP #$20
02:E1A0  16   8   LDA #$0A80
02:E1A3  16   8   STA $1E6E         ; Set both requested horizontal camera limits to $0A80.
02:E1A6  16   8   STA $1E70
02:E1A9  16   8   SEP #$20
02:E1AB   8   8   REP #$20
02:E1AD  16   8   LDA $7FCD90
02:E1B1  16   8   SEC
02:E1B2  16   8   SBC #$0038
02:E1B5  16   8   CMP $05
02:E1B7  16   8   SEP #$20
02:E1B9   8   8   BPL $02:E1C7      ; BPL holds when bit 15 of ($7F:CD90 minus 56 minus slot X) is clear.
02:E1BB   8   8   LDA #$04
02:E1BD   8   8   STA $01           ; Otherwise enter phase four, clear vertical speed and use acceleration $40.
02:E1BF   8   8   STZ $1C
02:E1C1   8   8   STZ $1D
02:E1C3   8   8   LDA #$40
02:E1C5   8   8   STA $1E
02:E1C7   8   8   JSL $08C673
02:E1CB   8   8   JSL $00D859
02:E1CF   8   8   RTS
```

### 02:E1D8

Start oscillation on the shared mode value two.

```asm
; Source    M   X   Instruction       Interpretation
02:E1D8   8   8   LDA $7FCD94
02:E1DC   8   8   CMP #$02
02:E1DE   8   8   BNE $02:E205      ; Other values leave the substate at zero.
02:E1E0   8   8   LDA #$02
02:E1E2   8   8   STA $02
02:E1E4   8   8   REP #$20
02:E1E6  16   8   LDX $0B
02:E1E8  16   8   LDA $E726,X       ; Load a word at the raw parameter offset into $E726.
02:E1EB  16   8   STA $1C
02:E1ED  16   8   SEP #$20
02:E1EF   8   8   LDA $0B
02:E1F1   8   8   LSR A
02:E1F2   8   8   LSR A
02:E1F3   8   8   BCS $02:E205      ; Bit 1 set keeps state two and the loaded sign.
02:E1F5   8   8   LDA #$04
02:E1F7   8   8   STA $02
02:E1F9   8   8   REP #$20
02:E1FB  16   8   LDA $1C
02:E1FD  16   8   EOR #$FFFF
02:E200  16   8   INC A
02:E201  16   8   STA $1C           ; Bit 1 clear selects state four and negates the speed.
02:E203  16   8   SEP #$20
02:E205   8   8   RTS
```

### 02:E247

Apply downward acceleration and test the cleanup threshold.

```asm
; Source    M   X   Instruction       Interpretation
02:E247   8   8   JSL $00D98D
02:E24B   8   8   REP #$20
02:E24D  16   8   LDA $08           ; Read integer Y after integration.
02:E24F  16   8   CMP #$01B6
02:E252  16   8   SEP #$20
02:E254   8   8   BMI $02:E25F      ; Hold while bit 15 of Y minus $01B6 is set.
02:E256   8   8   JSL $08E0F0       ; Call the pre-release helper before clearing the slot.
02:E25A   8   8   JSL $00DB5C
02:E25E   8   8   RTS
```

### 02:E25F

Continue the fall while below the cleanup threshold.

```asm
; Source    M   X   Instruction       Interpretation
02:E25F   8   8   JSL $08C673       ; Advance sequence before camera handling.
02:E263   8   8   JSL $00D859
02:E267   8   8   RTS
```

### 80:CFA1

Scan the item pool in the regular pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20
80:CFA3  16   8   LDA #$1518
80:CFA6  16   8   TCD               ; Set D to each occupied candidate with M8 and X8 after SEP.
80:CFA7  16   8   SEP #$30
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0
80:CFAD   8   8   JSR $CFF1         ; Call the coordinate-saving path.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE      ; The global flag can switch modes within the pass.
80:CFB5   8   8   REP #$21
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030        ; Advance $30 until $1818 exclusive.
80:CFBB  16   8   CMP #$1818
80:CFBE  16   8   BCC $80:CFA6
80:CFC0  16   8   SEP #$30
80:CFC2   8   8   RTS
```

### 80:CFC3

Handle restricted updates.

```asm
; Source    M   X   Instruction       Interpretation
80:CFC3   8   8   REP #$20
80:CFC5  16   8   LDA #$1518
80:CFC8  16   8   TCD
80:CFC9  16   8   SEP #$30
80:CFCB   8   8   LDA $00
80:CFCD   8   8   BEQ $80:CFDE
80:CFCF   8   8   BPL $80:CFD6      ; Nonnegative occupied slots skip the handler.
80:CFD1   8   8   JSR $CFFB         ; Negative slots enter at $CFFB without saving X and Y.
80:CFD4   8   8   BRA $80:CFDE
```

### 80:CFD6

Finish restricted stepping.

```asm
; Source    M   X   Instruction       Interpretation
80:CFD6   8   8   LDA $0E
80:CFD8   8   8   BPL $80:CFDE
80:CFDA   8   8   JSL $00D834       ; Only slots with bit 7 of +$0E set call this helper.
80:CFDE   8   8   LDA $1F28
80:CFE1   8   8   BEQ $80:CFB0      ; Recheck the flag before advancing.
80:CFE3   8   8   REP #$21
80:CFE5  16   8   TDC
80:CFE6  16   8   ADC #$0030
80:CFE9  16   8   CMP #$1818
80:CFEC  16   8   BCC $80:CFC8
80:CFEE  16   8   SEP #$30
80:CFF0   8   8   RTS
```

### 02:E206

Subtract acceleration and integrate before testing the first arc.

```asm
; Source    M   X   Instruction       Interpretation
02:E206   8   8   JSL $00D98D       ; $00D98D subtracts the unsigned low byte +$1E from signed speed +$1C. Motion subtracts that speed from Y.
02:E20A   8   8   REP #$20
02:E20C  16   8   LDA $26
02:E20E  16   8   CMP $08
02:E210  16   8   BPL $02:E225      ; Equality holds this arc. Change on a negative baseline minus current integer Y.
02:E212  16   8   STA $08           ; Clamp just the integer Y word.
02:E214  16   8   LDX $0B
02:E216  16   8   LDA $E726,X
02:E219  16   8   EOR #$FFFF
02:E21C  16   8   INC A
02:E21D  16   8   STA $1C           ; Negate the parameter's original speed, leaving the fractional position unchanged.
02:E21F  16   8   SEP #$20
02:E221   8   8   LDA #$04
02:E223   8   8   STA $02           ; Enter state four.
02:E225   8   8   SEP #$20
02:E227   8   8   RTS
```

### 02:E228

Add acceleration to the vertical speed and integrate the opposite arc.

```asm
; Source    M   X   Instruction       Interpretation
02:E228   8   8   JSL $00D9A0       ; $00D9A0 adds +$1E before the common two-axis update.
02:E22C   8   8   REP #$20
02:E22E  16   8   LDA $26
02:E230  16   8   CMP $08
02:E232  16   8   BMI $02:E243      ; This direction holds only while baseline minus integer Y is negative.
02:E234  16   8   STA $08           ; Equality already clamps and reverses here.
02:E236  16   8   LDX $0B
02:E238  16   8   LDA $E726,X
02:E23B  16   8   STA $1C           ; Restore positive speed.
02:E23D  16   8   SEP #$20
02:E23F   8   8   LDA #$02
02:E241   8   8   STA $02           ; Return to state two.
02:E243   8   8   SEP #$20
02:E245   8   8   RTS
```

### 02:E246

Hold the vertical position.

```asm
; Source    M   X   Instruction       Interpretation
02:E246   8   8   RTS               ; Still return to the contact and release tests of the outer phase.
```

### 00:DA7D

Check the caller's slot allocator and exhaustion path.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8  16   REP #$30
00:DA7F  16  16   LDX #$1518
00:DA82  16  16   LDA $0000,X       ; Test the full active and phase word in each record.
00:DA85  16  16   BEQ $00:DAFF      ; The shared success tail selects M8 and sets Z.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818        ; On exhaustion X equals $1818, one stride beyond the last slot.
00:DA90  16  16   BCC $00:DA82
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; Return one with Z clear.
00:DA96   8  16   RTL
```

### 00:DAFF

Successful allocation return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M8 and the zero flag, leaving the slot address in X16.
00:DB01   8  16   RTL
```

### 08:CD2E

Transfer the slot's integer displacement to the player.

```asm
; Source    M   X   Instruction       Interpretation
08:CD2E   8   8   PHP
08:CD2F   8   8   REP #$20
08:CD31  16   8   LDA $05
08:CD33  16   8   SEC
08:CD34  16   8   SBC $22           ; Subtract the previous X.
08:CD36  16   8   CLC
08:CD37  16   8   ADC $09DD
08:CD3A  16   8   STA $09DD         ; Add the delta to player integer X.
08:CD3D  16   8   LDA $08
08:CD3F  16   8   SEC
08:CD40  16   8   SBC $24
08:CD42  16   8   CLC
08:CD43  16   8   ADC $09E0
08:CD46  16   8   STA $09E0         ; Do the same for player Y.
08:CD49  16   8   SEP #$20
08:CD4B   8   8   PLP               ; Restore caller widths.
```

### 08:CD4C

End the displacement helper.

```asm
; Source    M   X   Instruction       Interpretation
08:CD4C   8   8   RTL               ; Return to the caller after restoring status.
```

### 08:D651

Mark player contact using the common overlap service.

```asm
; Source    M   X   Instruction       Interpretation
08:D651   8   8   PHP
08:D652   8   8   REP #$10
08:D654   8  16   LDX #$09D8        ; X16 selects player $09D8.
08:D657   8  16   JSL $08D865
08:D65B   8  16   BCC $08:D671      ; No carry means no update.
08:D65D   8  16   LDA #$80
08:D65F   8  16   TSB $0A04         ; Set player flags $80 and $40 on overlap.
08:D662   8  16   LDA #$40
08:D664   8  16   TSB $0A04
08:D667   8  16   LDY $0000
08:D66A   8  16   BPL $08:D671
08:D66C   8  16   LDA #$40
08:D66E   8  16   TRB $0A04         ; If the horizontal correction at $0000 is negative, clear bit 6.
08:D671   8  16   PLP
```

### 00:DB5C

Clear the slot after terminal effect request.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear active and phase bytes.
00:DB60  16   8   STZ $02           ; Reset both substate bytes.
00:DB62  16   8   STZ $0E           ; Clear activity and marker.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 03:D193

Create four family zero slots from the actor's setup loop.

```asm
; Source    M   X   Instruction       Interpretation
03:D193   8   8   REP #$10          ; Widen the index registers. Y is an even offset, initially zero.
03:D195   8  16   LDY #$0000
03:D198   8  16   JSL $00DA7D       ; Request a free record. There is no success test before the next write.
03:D19C   8  16   INC $0000,X       ; Activate the returned address even if X reached the pool limit.
03:D19F   8  16   LDA #$17
03:D1A1   8  16   STA $000A,X       ; Write local ID $17.
03:D1A4   8  16   TYA
03:D1A5   8  16   STA $000B,X       ; Copy the even Y into the child's parameter.
03:D1A8   8  16   REP #$20
03:D1AA  16  16   LDA $DB90,Y       ; Read a word at $06:DB90 plus Y.
03:D1AD  16  16   STA $0005,X
03:D1B0  16  16   LDA #$0180
03:D1B3  16  16   STA $0008,X       ; All four start at integer Y=$0180.
03:D1B6  16  16   SEP #$20
03:D1B8   8  16   INY
03:D1B9   8  16   INY
03:D1BA   8  16   CPY #$0008
03:D1BD   8  16   BNE $03:D198      ; Repeat for Y=0,2,4,6.
```

### 03:D0CE

Dispatch the creator by parameter.

```asm
; Source    M   X   Instruction       Interpretation
03:D0CE   8   8   LDX $0B
03:D0D0   8   8   JSR ($D0D4,X)     ; The stage placement supplies zero.
03:D0D3   8   8   RTL
```

### 03:D0DC

Select the creator lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
03:D0DC   8   8   LDX $01
03:D0DE   8   8   JMP ($D0E1,X)     ; Initial state uses the first word.
```

### 03:D0E7

Select the setup step.

```asm
; Source    M   X   Instruction       Interpretation
03:D0E7   8   8   LDX $02
03:D0E9   8   8   JMP ($D0EC,X)     ; Offset two leads to the gated spawn path.
```

### 80:FE36

Verify the type 3 creator bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE36   8   8   JSL $03D0CE       ; Enter the parameter dispatcher.
80:FE3A   8   8   RTS
```

### 80:FE40

Identify the writer of the shared status.

```asm
; Source    M   X   Instruction       Interpretation
80:FE40   8   8   JSL $02CC84       ; Enter the $63 controller.
80:FE44   8   8   RTS
```

### 02:CC84

Dispatch the status publisher.

```asm
; Source    M   X   Instruction       Interpretation
02:CC84   8   8   LDX $0B
02:CC86   8   8   JSR ($CC8A,X)     ; Parameter zero selects the publishing path.
02:CC89   8   8   RTL
```

### 02:CC8E

Observe the independent status publication.

```asm
; Source    M   X   Instruction       Interpretation
02:CC8E   8   8   LDA #$10
02:CC90   8   8   TSB $09E9
02:CC93   8   8   LDA $27
02:CC95   8   8   STA $7FCD9E       ; Copy this actor's +$27 byte into $7F:CD9E before dispatching its state.
02:CC99   8   8   LDX $01
02:CC9B   8   8   JMP ($CC9E,X)
```

### 08:D672

End the player flag helper.

```asm
; Source    M   X   Instruction       Interpretation
08:D672   8   8   RTL               ; Return with restored processor status.
```

### 03:D0F4

Reach the setup gate.

```asm
; Source    M   X   Instruction       Interpretation
03:D0F4   8   8   LDA #$02
03:D0F6   8   8   STA $02           ; Select substate two.
03:D0F8   8   8   LDA #$61
03:D0FA   8   8   JSL $00849D
03:D0FE   8   8   LDA $001F39
03:D102   8   8   BEQ $03:D10A
03:D104   8   8   LDA #$26
03:D106   8   8   JSL $008457
03:D10A   8   8   LDA #$01
03:D10C   8   8   STA $1F18         ; Raise the global request latch.
03:D10F   8   8   JSL $00AD18
03:D113   8   8   RTS
```

### 03:D114

Initialize the controller before creating the platforms.

```asm
; Source    M   X   Instruction       Interpretation
03:D114   8   8   LDA $0040
03:D117   8   8   BNE $03:D113      ; Wait for $0040 zero.
03:D119   8   8   LDA #$02
03:D11B   8   8   TRB $00C1
03:D11E   8   8   LDA #$02
03:D120   8   8   TRB $00C2
03:D123   8   8   LDA #$7F
03:D125   8   8   STA $27
03:D127   8   8   LDA #$04
03:D129   8   8   STA $26
03:D12B   8   8   STZ $28
03:D12D   8   8   STZ $30
03:D12F   8   8   LDA #$01
03:D131   8   8   STA $0E
03:D133   8   8   LDA #$0A
03:D135   8   8   STA $1E99
03:D138   8   8   STA $1EAA
03:D13B   8   8   LDA #$00
03:D13D   8   8   STA $7FCD94       ; Clear the shared activation mode.
03:D141   8   8   STA $7FCD97
03:D145   8   8   STA $7FCD98
03:D149   8   8   STA $7FCD99
03:D14D   8   8   STA $7FCD9A
03:D151   8   8   STA $7FCD9B
03:D155   8   8   STA $7FCD9C
03:D159   8   8   LDA #$FF
03:D15B   8   8   STA $7FCD95
03:D15F   8   8   REP #$20
03:D161  16   8   LDA #$DB5B
03:D164  16   8   STA $20
03:D166  16   8   LDA #$0280
03:D169  16   8   STA $12
03:D16B  16   8   LDA #$0480
03:D16E  16   8   STA $14
03:D170  16   8   LDA #$0BE0
03:D173  16   8   STA $05
03:D175  16   8   STA $7FCD90       ; Publish the controller X of $0BE0.
03:D179  16   8   LDA #$0160
03:D17C  16   8   STA $08
03:D17E  16   8   STA $7FCD92       ; Publish Y $0160.
03:D182  16   8   LDA #$0004
03:D185  16   8   STA $1F53
03:D188  16   8   STA $34
03:D18A  16   8   LDA #$FF80
03:D18D  16   8   STA $1A           ; Horizontal speed is initially minus one half.
03:D18F  16   8   STZ $1C
03:D191  16   8   SEP #$20
```

### 03:D218

Request the companion after the intervening $61 children.

```asm
; Source    M   X   Instruction       Interpretation
03:D218   8  16   JSL $00DAE5
03:D21C   8  16   INC $0000,X
03:D21F   8  16   LDA #$63
03:D221   8  16   STA $000A,X       ; The next actor uses selector $63.
03:D224   8  16   STZ $000B,X       ; Clear its subtype.
03:D227   8  16   REP #$20
03:D229  16  16   LDA #$00F0
03:D22C  16  16   STA $35           ; Set the creator's 240-count word timer.
03:D22E  16  16   LDA #$0A00
03:D231  16  16   STA $1E6E         ; Initial requested camera limits are $0A00 and $0A80.
03:D234  16  16   LDA #$0A80
03:D237  16  16   STA $1E70
03:D23A  16  16   SEP #$30
03:D23C   8   8   LDA #$04
03:D23E   8   8   STA $02
```

### 03:D240

Wait until camera X equals $0A80.

```asm
; Source    M   X   Instruction       Interpretation
03:D240   8   8   REP #$20
03:D242  16   8   LDA $1E5D
03:D245  16   8   CMP #$0A80
03:D248  16   8   SEP #$20
03:D24A   8   8   BNE $03:D25E      ; Until then bypass the state change.
03:D24C   8   8   LDA #$02
03:D24E   8   8   TSB $00C1
03:D251   8   8   LDA #$02
03:D253   8   8   TSB $00C2
03:D256   8   8   LDA #$06
03:D258   8   8   STA $02           ; Advance to the timed movement.
03:D25A   8   8   JSL $08DCDD
03:D25E   8   8   JSL $00E26D
03:D262   8   8   RTS
```

### 03:D263

Publish moving parent coordinates.

```asm
; Source    M   X   Instruction       Interpretation
03:D263   8   8   JSL $00D9AF
03:D267   8   8   JSL $00E26D
03:D26B   8   8   REP #$20
03:D26D  16   8   LDA $05
03:D26F  16   8   STA $7FCD90       ; The child release comparison uses this X word.
03:D273  16   8   LDA $08
03:D275  16   8   STA $7FCD92
03:D279  16   8   DEC $35           ; Count down the full timer.
03:D27B  16   8   SEP #$20
03:D27D   8   8   BNE $03:D28D
03:D27F   8   8   LDA #$02
03:D281   8   8   STA $01
03:D283   8   8   STZ $02
03:D285   8   8   STZ $03
03:D287   8   8   LDA #$01
03:D289   8   8   STA $7FCD94       ; Publish mode one on expiration.
03:D28D   8   8   RTS
```

### 02:CD0E

Begin companion fill once the mode is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
02:CD0E   8   8   LDA $7FCD94
02:CD12   8   8   BEQ $02:CD2A      ; Zero bypasses initial delay setup.
02:CD14   8   8   REP #$20
02:CD16  16   8   TDC
02:CD17  16   8   STA $1F1F
02:CD1A  16   8   SEP #$20
02:CD1C   8   8   LDA #$04
02:CD1E   8   8   STA $02
02:CD20   8   8   LDA #$3C
02:CD22   8   8   STA $33           ; Wait sixty.
02:CD24   8   8   LDA #$06
02:CD26   8   8   JSL $08C690
02:CD2A   8   8   REP #$20
02:CD2C  16   8   LDA $7FCD90
02:CD30  16   8   SEC
02:CD31  16   8   SBC #$0008
02:CD34  16   8   STA $05           ; Track the shared X minus eight.
02:CD36  16   8   LDA #$0157
02:CD39  16   8   STA $08
02:CD3B  16   8   SEP #$20
02:CD3D   8   8   JSL $08C673
02:CD41   8   8   RTS
```

### 02:CD42

Refill on a two-visit cadence.

```asm
; Source    M   X   Instruction       Interpretation
02:CD42   8   8   DEC $33
02:CD44   8   8   BNE $02:CD7C
02:CD46   8   8   LDA #$02
02:CD48   8   8   STA $33           ; Reload two on expiration.
02:CD4A   8   8   LDA $27
02:CD4C   8   8   AND #$7F
02:CD4E   8   8   CMP #$20
02:CD50   8   8   BEQ $02:CD5E      ; Test the low seven health bits for 32 before incrementing.
02:CD52   8   8   INC A
02:CD53   8   8   ORA #$80
02:CD55   8   8   STA $27           ; Set bit 7 with the newly incremented count.
02:CD57   8   8   LDA #$15
02:CD59   8   8   JSL $00851E
02:CD5D   8   8   RTS
```

### 02:CD5E

Enable movement for the family zero group.

```asm
; Source    M   X   Instruction       Interpretation
02:CD5E   8   8   LDA #$02
02:CD60   8   8   STA $01
02:CD62   8   8   STZ $02
02:CD64   8   8   STZ $03
02:CD66   8   8   LDA #$02
02:CD68   8   8   STA $7FCD94       ; Publish shared mode two after the health test.
02:CD6C   8   8   JSL $08DD02
02:CD70   8   8   LDA $001F39
02:CD74   8   8   BEQ $02:CD7C
02:CD76   8   8   LDA #$1B
02:CD78   8   8   JSL $008457
02:CD7C   8   8   JSL $08C673
02:CD80   8   8   RTS
```

### 08:CCDC

Distinguish the supporting side in the common solver.

```asm
; Source    M   X   Instruction       Interpretation
08:CCDC  16  16   LDX #$0008
08:CCDF  16  16   LDY $0002
08:CCE2  16  16   BPL $08:CCFE      ; Nonnegative vertical correction skips support.
08:CCE4  16  16   LDA #$0001
08:CCE7  16  16   TSB $2C           ; A negative correction adds bit zero to actor +$2C.
08:CCE9  16  16   LDX #$0004        ; The player accumulates bit two in this branch.
08:CCEC  16  16   LDA $0006
08:CCEF  16  16   CMP #$0004
08:CCF2  16  16   BCC $08:CCF7
08:CCF4  16  16   LDA #$0003
08:CCF7  16  16   DEC A
08:CCF8  16  16   EOR #$FFFF
08:CCFB  16  16   INC A
08:CCFC  16  16   BRA $08:CD21
```

### 80:D221

Resolve the separate type 3 table for the creator and companion.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Use the doubled actor ID with $FB8E.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/parity/native-code/x2/x2-event-dispatch.md`
- `docs/parity/native-code/x2/x2-actor-barrier-attacker.md`
- `docs/parity/native-code/x2/x2-service-08cc7f.md`
- `docs/parity/native-code/x2/x2-service-08d651.md`
- `docs/parity/native-code/x2/x2-event-00.md`
- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`

## Open questions

- The caller writes the returned slot without testing allocation status. Exhaustion would leave X at $1818, immediately after the item pool. Static analysis does not establish that this occurs during the encounter.
- No live ordering, player contact timing or support occupancy was measured. Velocity data assumes the regular data bank $06. The four observed parameters have no local bounds check.
- The parent and companion excerpts establish the linkage. The later controller behavior and ultimate encounter outcome are outside this trace.
