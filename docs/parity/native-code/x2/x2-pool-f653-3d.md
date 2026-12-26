# X2 — Family 1 ID $3D and the three Hunter position flags

X2 USA has no family 1 placement for $3D. The constructor at $00:BECB calls the $1818 allocator, unlike the unrelated type 3 creation at $03:C417. The same three bytes used for Hunter stage selection at $04:BE69 also index this controller's coordinate table. ID $3D has two paths selected by parameter bit 7. A three-byte handshake at $1F54 synchronizes their progress with a caller in bank $00. This supports a map-marker interpretation. It does not establish visible output.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $1F29 | 1 | Nonzero selects the restricted update. | `80:CF2F`, `80:CF32` |
| Family 1 slot D | +$00 | 1 | Nonzero dispatches normally. Only bit 7 enables restricted dispatch. | `80:D010`, `80:D035`, `80:D039`, `00:BED6` |
| Family 1 slot D | +$0A | 1 | Family-local selector doubled modulo 256 for the word lookup. | `80:D018`, `80:D03F`, `00:BEE4` |
| Family 1 slot D | +$0E | 1 | Bit 7 clears before local dispatch and controls the restricted visibility-only path. | `80:D016`, `80:D03D`, `80:D048` |
| Family 1 slot D | +$01 | 1 | Phase 0 initializes, 2 runs the chosen path and 4 retires. | `00:BED9`, `01:F25A`, `01:F27D`, `01:F2D1`, `01:F426`, `01:F484` |
| Family 1 slot D | +$02 | 1 | Path 0 descends. Path 2 departs. | `01:F283`, `01:F28A`, `01:F28F` |
| Family 1 slot D | +$03 | 1 | Step in the chosen path. All writes use even byte offsets. | `01:F285`, `01:F28C`, `01:F29C`, `01:F2F5`, `01:F39C`, `01:F407` |
| Family 1 slot D | +$05 | 2 | Integer X from the stage-indexed coordinate table. | `01:F2DD`, `01:F3B5`, `01:F3F1` |
| Family 1 slot D | +$08 | 2 | Integer Y. Both paths integrate the fractional byte at +$07 through $00:DA02. | `01:F2DF`, `01:F2FE`, `01:F3F6`, `01:F45B`, `01:F46F` |
| Family 1 slot D | +$0B | 1 | Bit 7 selects departure. The caller passes low ordinals 0, 1 and 2. | `00:BEE8`, `01:F269`, `01:F27F`, `01:F281`, `01:F3D5` |
| Family 1 slot D | +$0F | 1 | Bit 7 gates animation transitions. | `01:F315`, `01:F330`, `01:F42E`, `01:F448` |
| Family 1 slot D | +$11 | 1 | Attribute selected by ordinal, overwritten on common release. | `01:F271`, `01:F366` |
| Family 1 slot D | +$12 | 1 | Bounds queue index 6. $00:D88C uses a word table, selecting $00:D8EF. | `01:F279`, `01:F310` |
| Family 1 slot D | +$16 | 1 | Animation set $91. | `01:F275` |
| Family 1 slot D | +$18 | 1 | Initial value $30. | `01:F267` |
| Family 1 slot D | +$1A | 2 | Descent Y threshold. No snap to a nonmultiple of four. | `01:F2E4`, `01:F300` |
| Family 1 slot D | +$1C | 2 | Signed 8.8 vertical velocity, subtracted from Y. | `01:F2E9`, `01:F3FB`, `01:F460`, `01:F469` |
| Family 1 slot D | +$1F | 1 | Counter capped at 30 on the final clear-bit path. | `01:F37C`, `01:F389`, `01:F390` |
| Caller D | +$02 | 1 | Caller step advanced twice by successful allocation. The first batch clears it explicitly. | `00:BEED`, `00:BEEF`, `00:BD5D`, `00:BE7A` |
| Caller D | +$26 | 1 | Delay of 1 or 30 updates after the three readiness replies. | `00:BE91`, `00:BE9B`, `00:BEA4` |
| Caller D | +$27 | 1 | Index of the marker being requested or tested. | `00:BEB9`, `00:BE34`, `00:BE49`, `00:BE85`, `00:BEF6`, `00:BF01` |
| WRAM | $1F54 | 3 | One byte per ordinal. Clear-bit path posts 1 or $FF. Set-bit path waits for 1 then clears the byte. | `00:BE38`, `00:BE42`, `00:BEF8`, `01:F2CC`, `01:F34C`, `01:F40F`, `01:F421`, `01:F47F` |
| WRAM | $1F57 | 1 | Common release, cleared before processing the group. | `00:BEC3`, `00:BEAA`, `01:F35F` |
| WRAM | $1FD6 | 3 | The low nibbles also drive Hunter selection at $04:BE69. Ordinals 0, 1 and 2 correspond to Agile, Serges and Violen in the boss notes. The two marker paths handle bits 6 and 7 differently. The inventory maps bit 7 to a recovered part. | `00:BE56`, `01:F2C1`, `01:F3DA`, `01:F3E1`, `01:F415`, `01:F41C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6CD` | `08 F8` | `80` | `80:F808` | `80:D01C` | Ordinary loop. ID $3D indexes $F653 + twice the ID. |
| `80:F6CD` | `08 F8` | `80` | `80:F808` | `80:D043` | Restricted loop. Same word, conditional dispatch. |
| `80:F809` | `5A F2 01` | encoded | `01:F25A` | `80:F808` | Long operand of the family 1 bridge. |
| `80:CF35` | `2D D0` | `80` | `80:D02D` | `80:CF34` | Restricted pass in the mirrored code bank. |
| `80:CF3A` | `08 D0` | `80` | `80:D008` | `80:CF39` | Ordinary pass in the mirrored code bank. |
| `01:F25F` | `65 F2` | `01` | `01:F265` | `01:F25C` | Initialize. Offset 0. |
| `01:F261` | `8F F2` | `01` | `01:F28F` | `01:F25C` | Active. Offset 2. |
| `01:F263` | `87 F4` | `01` | `01:F487` | `01:F25C` | Release. Offset 4. |
| `01:F298` | `9C F2` | `01` | `01:F29C` | `01:F291` | Arrival. Offset 0. |
| `01:F29A` | `9C F3` | `01` | `01:F39C` | `01:F291` | Departure. Offset 2. |
| `01:F2A1` | `AD F2` | `01` | `01:F2AD` | `01:F29E` | Choose target. Offset 0. |
| `01:F2A3` | `F8 F2` | `01` | `01:F2F8` | `01:F29E` | Descend. Offset 2. |
| `01:F2A5` | `15 F3` | `01` | `01:F315` | `01:F29E` | Wait on animation. Offset 4. |
| `01:F2A7` | `2E F3` | `01` | `01:F32E` | `01:F29E` | Signal readiness. Offset 6. |
| `01:F2A9` | `5F F3` | `01` | `01:F35F` | `01:F29E` | Wait on release. Offset 8. |
| `01:F2AB` | `87 F3` | `01` | `01:F387` | `01:F29E` | Alternate bounds check. Offset 10. |
| `01:F295` | `73 C6 08` | encoded | `08:C673` | `01:F294` | Common animation update via tail transfer. |
| `01:F488` | `5C DB 00` | encoded | `00:DB5C` | `01:F487` | Final slot release. |
| `01:F2B5` | `8B F4` | `01` | `01:F48B` | `01:F2B4` | Prepare the shared ordinal-based service. |
| `01:F341` | `8B F4` | `01` | `01:F48B` | `01:F340` | Prepare the indexed second transfer. |
| `01:F498` | `00 80 01` | encoded | `01:8000` | `01:F497` | Call the common service. |
| `01:F3A6` | `B0 F3` | `01` | `01:F3B0` | `01:F39E` | Set-bit path step 0. |
| `01:F3A8` | `0A F4` | `01` | `01:F40A` | `01:F39E` | Set-bit path step 2. |
| `01:F3AA` | `2E F4` | `01` | `01:F42E` | `01:F39E` | Set-bit path step 4. |
| `01:F3AC` | `48 F4` | `01` | `01:F448` | `01:F39E` | Set-bit path step 6. |
| `01:F3AE` | `69 F4` | `01` | `01:F469` | `01:F39E` | Set-bit path step 8. |
| `01:F3C5` | `8B F4` | `01` | `01:F48B` | `01:F3C4` | Set-bit ordinal service on entry. |
| `01:F439` | `8B F4` | `01` | `01:F48B` | `01:F438` | Set-bit service before animation 9. |
| `00:BED1` | `97 DA 00` | encoded | `00:DA97` | `00:BED0` | Family 1 allocation service. |
| `00:BE88` | `CB BE` | `00` | `00:BECB` | `00:BE87` | Shared constructor with clear parameter bit 7. |
| `00:BE8B` | `F6 BE` | `00` | `00:BEF6` | `00:BE8A` | Readiness test. |
| `00:BE7D` | `B9 BE` | `00` | `00:BEB9` | `00:BE7A` | Caller step 0. |
| `00:BE7F` | `85 BE` | `00` | `00:BE85` | `00:BE7A` | Caller step 2. |
| `00:BE81` | `8A BE` | `00` | `00:BE8A` | `00:BE7A` | Caller step 4. |
| `00:BE83` | `A4 BE` | `00` | `00:BEA4` | `00:BE7A` | Caller step 6. |
| `00:BD52` | `CB BE` | `00` | `00:BECB` | `00:BD51` | Constructor call with sign bit set. |
| `00:BE2E` | `B9 BE` | `00` | `00:BEB9` | `00:BE2B` | Set-bit caller step 0. |
| `00:BE30` | `34 BE` | `00` | `00:BE34` | `00:BE2B` | Set-bit caller step 2. |
| `00:BE32` | `40 BE` | `00` | `00:BE40` | `00:BE2B` | Set-bit caller step 4. |
| `00:BC8E` | `9C BC` | `00` | `00:BC9C` | `00:BC70` | Coordinator phase 0. |
| `00:BC90` | `62 BD` | `00` | `00:BD62` | `00:BC70` | Coordinator phase 2. |
| `00:BC92` | `DE BD` | `00` | `00:BDDE` | `00:BC70` | Coordinator phase 4. |
| `00:BC94` | `25 BE` | `00` | `00:BE25` | `00:BC70` | Coordinator phase 6. |
| `00:BC96` | `74 BE` | `00` | `00:BE74` | `00:BC70` | Coordinator phase 8. |
| `00:BC98` | `11 BF` | `00` | `00:BF11` | `00:BC70` | Coordinator phase 10. |
| `00:BC9A` | `E4 BF` | `00` | `00:BFE4` | `00:BC70` | Coordinator phase 12. |
| `00:BC88` | `08 D0` | `00` | `00:D008` | `00:BC87` | Ordinary family 1 pass, mirrored at $80:D008. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CF2F

Select the family 1 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CF2F   8   8   LDX $1F29         ; Read the byte at $1F29 after the preceding controller passes.
80:CF32   8   8   BEQ $80:CF39      ; Zero selects the ordinary loop at $80:D008.
80:CF34   8   8   JSR $D02D         ; Nonzero selects the restricted loop. Both return with byte widths.
80:CF37   8   8   BRA $80:CF3C
```

### 80:CF39

Ordinary pass call.

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; The two calls rejoin at $80:CF3C.
```

### 80:D008

Ordinary update for forty $20-byte slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; Set D to the record, starting at $1818.
80:D00E  16   8   SEP #$30          ; Normalize M and X before examining each slot.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip a zero activity byte.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear bit 7 of +$0E before dispatch.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Double the local ID in A8 and use that byte offset in the program-bank word table at $F653.
```

### 80:D01F

Advance the ordinary scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D01F   8   8   REP #$21          ; REP fixes A and carry before the next record even when a service changed the exit widths.
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; Loop up to but excluding $1D18. The next slot normalizes both widths.
80:D02A  16   8   SEP #$30          ; Leave M8/X8 on return.
80:D02C   8   8   RTS
```

### 80:D02D

Restricted update for the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30          ; Use M8/X8 before each test.
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Zero bypasses this slot.
80:D039   8   8   BPL $80:D048      ; A nonzero positive byte bypasses dispatch for the visibility test. Only negative activity dispatches.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Clear bit 7 of +$0E first, then call the same program-bank word.
```

### 80:D046

Restricted dispatch return.

```asm
; Source    M   X   Instruction       Interpretation
80:D046   8   8   BRA $80:D050      ; Skip the visibility check after a full update.
```

### 80:D048

Restricted visibility path.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; A positive activity byte only reaches $00:D859 when +$0E bit 7 is set.
80:D04C   8   8   JSL $00D859       ; Call the common screen-bounds service without running the local controller.
```

### 80:D050

Advance the restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D050   8   8   REP #$21          ; Force A16 and clear carry regardless of the path.
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032      ; Use the same stride and exclusive limit as the ordinary scan.
80:D05B  16   8   SEP #$30          ; Always restore M8/X8.
80:D05D   8   8   RTS
```

### 80:F808

Family 1 ID $3D long call.

```asm
; Source    M   X   Instruction       Interpretation
80:F808   8   8   JSL $01F25A       ; Enter bank $01 with D at the slot and M8/X8. The $80 addresses here mirror bank $00.
80:F80C   8   8   RTS               ; Both long return paths restore the M8/X8 contract.
```

### 01:F25A

Family 1 ID $3D phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:F25A   8   8   LDX $01           ; Read the unscaled phase byte with X8.
01:F25C   8   8   JMP ($F25F,X)     ; Jump via a PB $01 word. The table has offsets 0, 2 and 4.
```

### 01:F28F

Dispatch the selected path and update animation.

```asm
; Source    M   X   Instruction       Interpretation
01:F28F   8   8   LDX $02           ; Select one of two paths via +$02.
01:F291   8   8   JSR ($F298,X)     ; Use the unscaled byte index. Each path returns with RTS.
01:F294   8   8   JML $08C673       ; Tail-call the animation update. Its PLP/RTL at $08:C6D9 returns M8/X8 to the pool bridge, even if a step scheduled release.
```

### 01:F29C

Clear-bit parameter path.

```asm
; Source    M   X   Instruction       Interpretation
01:F29C   8   8   LDX $03
01:F29E   8   8   JMP ($F2A1,X)     ; Dispatch on +$03 using six bank $01 words.
```

### 01:F265

Initialize the slot and select the clear-bit path.

```asm
; Source    M   X   Instruction       Interpretation
01:F265   8   8   LDA #$30
01:F267   8   8   STA $18           ; Set +$18 to $30.
01:F269   8   8   LDA $0B
01:F26B   8   8   AND #$7F
01:F26D   8   8   ASL A
01:F26E   8   8   CLC
01:F26F   8   8   ADC #$20
01:F271   8   8   STA $11           ; Attribute byte = $20 + 2 * (parameter & $7F).
01:F273   8   8   LDA #$91
01:F275   8   8   STA $16           ; Initialize +$16 to $91 and +$12 to 6.
01:F277   8   8   LDA #$06
01:F279   8   8   STA $12
01:F27B   8   8   LDA #$02
01:F27D   8   8   STA $01           ; Advance phase to 2.
01:F27F   8   8   LDA $0B
01:F281   8   8   BMI $01:F288      ; A set sign bit selects the second path.
01:F283   8   8   STZ $02           ; Otherwise clear both nested offsets and return without running the step.
01:F285   8   8   STZ $03
01:F287   8   8   RTL
```

### 01:F288

Select the set-bit path.

```asm
; Source    M   X   Instruction       Interpretation
01:F288   8   8   LDA #$02
01:F28A   8   8   STA $02           ; Use path offset 2 and clear its step.
01:F28C   8   8   STZ $03
01:F28E   8   8   RTL
```

### 01:F2AD

Clear-bit step 0 prepares a shared transfer.

```asm
; Source    M   X   Instruction       Interpretation
01:F2AD   8   8   SEP #$20
01:F2AF   8   8   REP #$10
01:F2B1   8  16   LDY #$0150        ; Set Y to $0150 with the accumulator still narrow.
01:F2B4   8  16   JSR $F48B         ; $01:F48B returns M8/X8 regardless of its input widths.
```

### 01:F2B7

Test the Hunter position byte.

```asm
; Source    M   X   Instruction       Interpretation
01:F2B7   8   8   SEP #$10
01:F2B9   8   8   LDA #$04
01:F2BB   8   8   JSL $08C690       ; Select animation 4 before examining the position.
01:F2BF   8   8   LDX $0B           ; The parameter already has bit 7 clear.
01:F2C1   8   8   LDA $1FD6,X
01:F2C4   8   8   AND #$8F          ; Keep the sign bit and the low nibble.
01:F2C6   8   8   BEQ $01:F2CA
01:F2C8   8   8   BPL $01:F2D4      ; Only a positive nonzero masked value proceeds to the coordinate lookup.
01:F2CA   8   8   LDA #$FF
01:F2CC   8   8   STA $1F54,X       ; Write $FF to the indexed handshake for zero or negative input.
01:F2CF   8   8   LDA #$04
01:F2D1   8   8   STA $01           ; Schedule phase 4 for the following call.
01:F2D3   8   8   RTS
```

### 01:F2F8

Clear-bit step 2 moves downward.

```asm
; Source    M   X   Instruction       Interpretation
01:F2F8   8   8   JSL $00DA02       ; $00:DA02 subtracts signed 8.8 velocity from Y and restores P. Here $FC00 adds four pixels.
01:F2FC   8   8   REP #$20
01:F2FE  16   8   LDA $08
01:F300  16   8   CMP $1A
01:F302  16   8   SEP #$20
01:F304   8   8   BCC $01:F310      ; Stay in step 2 while integer Y is below the target. Equality and overshoot both advance, without snapping.
01:F306   8   8   LDA #$05
01:F308   8   8   JSL $08C690       ; Select animation 5.
01:F30C   8   8   LDA #$04
01:F30E   8   8   STA $03           ; Advance to step 4.
01:F310   8   8   JSL $00D859       ; Call the common bounds service in either case.
01:F314   8   8   RTS
```

### 01:F315

Clear-bit step 4 waits for animation status.

```asm
; Source    M   X   Instruction       Interpretation
01:F315   8   8   LDA $0F
01:F317   8   8   BPL $01:F329      ; Wait for bit 7 of +$0F.
01:F319   8   8   LDA $0B
01:F31B   8   8   AND #$7F
01:F31D   8   8   TAX
01:F31E   8   8   LDA $F0C3,X       ; Read the indexed selector at $06:F0C3, values 7, 6 and 8.
01:F321   8   8   JSL $08C690       ; Select that animation and advance to step 6.
01:F325   8   8   LDA #$06
01:F327   8   8   STA $03
01:F329   8   8   JSL $00D859       ; Run the bounds service while waiting and on the transition.
01:F32D   8   8   RTS
```

### 01:F32E

Clear-bit step 6 waits for a second status bit.

```asm
; Source    M   X   Instruction       Interpretation
01:F32E   8   8   SEP #$30
01:F330   8   8   LDA $0F
01:F332   8   8   BPL $01:F35A      ; When clear go straight to the bounds service.
01:F334   8   8   REP #$30
01:F336  16  16   LDA $0B
01:F338  16  16   AND #$007F
01:F33B  16  16   ASL A
01:F33C  16  16   TAX
01:F33D  16  16   LDY $F0C9,X       ; Word lookup at $06:F0C9 indexed by twice the ordinal gives $005A, $0130 and $0120.
01:F340  16  16   JSR $F48B         ; Call the shared helper with both registers wide. It returns both narrow.
```

### 01:F343

Publish the clear-bit path's readiness.

```asm
; Source    M   X   Instruction       Interpretation
01:F343   8   8   SEP #$30
01:F345   8   8   LDA $0B
01:F347   8   8   AND #$7F
01:F349   8   8   TAX
01:F34A   8   8   LDA #$01
01:F34C   8   8   STA $1F54,X       ; Set the indexed handshake to 1.
01:F34F   8   8   LDA $F0C6,X       ; Select from $06:F0C6, values 2, 1 and 3.
01:F352   8   8   JSL $08C690
01:F356   8   8   LDA #$08
01:F358   8   8   STA $03           ; Advance to step 8.
01:F35A   8   8   JSL $00D859       ; Both paths rejoin at the bounds check.
01:F35E   8   8   RTS
```

### 01:F35F

Clear-bit step 8 waits for global release.

```asm
; Source    M   X   Instruction       Interpretation
01:F35F   8   8   LDA $1F57
01:F362   8   8   BEQ $01:F382      ; Stay here while $1F57 is zero.
01:F364   8   8   LDA #$2E
01:F366   8   8   STA $11           ; Override the ordinal-specific attribute with $2E.
01:F368   8   8   REP #$10
01:F36A   8  16   LDX #$0070
01:F36D   8  16   LDY #$0150
01:F370   8  16   JSL $018000       ; Request X = $70, Y = $0150. $01:8000 preserves P and D via $01:806B..6D.
01:F374   8  16   SEP #$10
01:F376   8   8   LDA #$00
01:F378   8   8   JSL $08C690       ; Select animation 0.
01:F37C   8   8   STZ $1F           ; Restart the visibility counter and enter step $0A.
01:F37E   8   8   LDA #$0A
01:F380   8   8   STA $03
01:F382   8   8   JSL $00D859       ; Call the bounds service.
01:F386   8   8   RTS
```

### 01:F387

Clear-bit step $0A alternates the bounds call for thirty updates.

```asm
; Source    M   X   Instruction       Interpretation
01:F387   8   8   SEP #$20
01:F389   8   8   LDA $1F
01:F38B   8   8   CMP #$1E
01:F38D   8   8   BCS $01:F397      ; Once the counter already holds 30 or more, call the bounds service every time.
01:F38F   8   8   INC A
01:F390   8   8   STA $1F           ; Increment only below 30.
01:F392   8   8   BIT #$01
01:F394   8   8   BNE $01:F397      ; Odd post-increment counts call the bounds service. Even counts skip it, including 30.
01:F396   8   8   RTS               ; Return to the animation tail even on a skipped call.
```

### 01:F397

Run the clear-bit visibility check.

```asm
; Source    M   X   Instruction       Interpretation
01:F397   8   8   JSL $00D859       ; Use the common screen bounds check without changing the phase.
01:F39B   8   8   RTS
```

### 01:F39C

Set-bit path dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
01:F39C   8   8   LDX $03
01:F39E   8   8   JSR ($F3A6,X)     ; Call one of five substeps using an unscaled byte offset.
01:F3A1   8   8   JSL $00D859       ; Every substep returns through this check, including one that schedules retirement.
01:F3A5   8   8   RTS
```

### 01:F487

Retire on the next phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:F487   8   8   JML $00DB5C       ; Tail-call $00:DB5C to clear local words at +$00, +$02 and +$0E. This exit ignores the event link and returns M8/X8.
```

### 01:F48B

Prepare the shared indexed service.

```asm
; Source    M   X   Instruction       Interpretation
01:F48B   8  16   REP #$30          ; Normalize both registers to 16 bits. Callers can also enter M16/X16.
01:F48D  16  16   LDA $0B
01:F48F  16  16   AND #$007F        ; Keep the seven-bit ordinal and multiply by 16 for X.
01:F492  16  16   ASL A
01:F493  16  16   ASL A
01:F494  16  16   ASL A
01:F495  16  16   ASL A
01:F496  16  16   TAX
01:F497  16  16   JSL $018000       ; Forward Y from the caller.
01:F49B  16  16   SEP #$30          ; Force M8/X8 before RTS.
01:F49D   8   8   RTS
```

### 01:F2D4

Place the descending marker above its selected destination.

```asm
; Source    M   X   Instruction       Interpretation
01:F2D4   8   8   DEC A             ; Use four times (stage - 1) as the byte offset.
01:F2D5   8   8   ASL A
01:F2D6   8   8   ASL A
01:F2D7   8   8   TAX
01:F2D8   8   8   REP #$20
01:F2DA  16   8   LDA $F0CF,X       ; DBR $06 supplies X and Y at $F0CF + offset. The eight stage pairs are (176,118), (152,112), (224,128), (198,86), (131,86), (72,128), (36,100) and (104,128).
01:F2DD  16   8   STA $05
01:F2DF  16   8   STZ $08           ; Start at integer Y = 0.
01:F2E1  16   8   LDA $F0D1,X
01:F2E4  16   8   STA $1A           ; Keep the paired Y word in +$1A as a threshold.
01:F2E6  16   8   LDA #$FC00
01:F2E9  16   8   STA $1C           ; Set signed velocity to -$0400.
01:F2EB  16   8   SEP #$20
01:F2ED   8   8   LDA #$10
01:F2EF   8   8   JSL $00851E
01:F2F3   8   8   LDA #$02
01:F2F5   8   8   STA $03           ; Advance to step 2.
01:F2F7   8   8   RTS
```

### 01:F3B0

Set-bit step 0 starts outside the visible area.

```asm
; Source    M   X   Instruction       Interpretation
01:F3B0   8   8   REP #$30
01:F3B2  16  16   LDA #$01FF
01:F3B5  16  16   STA $05           ; Set integer X and Y to $01FF before testing the position flag.
01:F3B7  16  16   STA $08
01:F3B9  16  16   LDA $0B
01:F3BB  16  16   AND #$007F
01:F3BE  16  16   ASL A
01:F3BF  16  16   TAY
01:F3C0  16  16   LDA $F0C9,Y       ; Load the ordinal-specific word from $06:F0C9.
01:F3C3  16  16   TAY
01:F3C4  16  16   JSR $F48B         ; Enter the indexed helper with M16/X16 and return M8/X8.
```

### 01:F3C7

Test both high bits before applying an initial position.

```asm
; Source    M   X   Instruction       Interpretation
01:F3C7   8   8   SEP #$30
01:F3C9   8   8   LDA $0B
01:F3CB   8   8   AND #$7F
01:F3CD   8   8   TAX
01:F3CE   8   8   LDA $F0C6,X
01:F3D1   8   8   JSL $08C690       ; Select the ordinal-specific animation from $06:F0C6.
01:F3D5   8   8   LDA $0B
01:F3D7   8   8   AND #$7F
01:F3D9   8   8   TAX
01:F3DA   8   8   LDA $1FD6,X
01:F3DD   8   8   BEQ $01:F405      ; Zero skips placement.
01:F3DF   8   8   BPL $01:F3E6      ; Positive nonzero values place the marker.
01:F3E1   8   8   BIT $1FD6,X
01:F3E4   8   8   BVC $01:F405      ; For a negative value, BIT takes V from bit 6. Clear skips placement, set allows it.
01:F3E6   8   8   AND #$0F          ; The low nibble is a one-based stage. The guard did not separately test the nibble.
01:F3E8   8   8   DEC A
01:F3E9   8   8   ASL A
01:F3EA   8   8   ASL A
01:F3EB   8   8   TAX
01:F3EC   8   8   REP #$20
01:F3EE  16   8   LDA $F0CF,X       ; Read both target words from $06:F0CF + 4 * (stage - 1).
01:F3F1  16   8   STA $05
01:F3F3  16   8   LDA $F0D1,X
01:F3F6  16   8   STA $08
01:F3F8  16   8   LDA #$0400
01:F3FB  16   8   STA $1C           ; Set signed velocity +$0400 for upward motion.
01:F3FD  16   8   SEP #$20
01:F3FF   8   8   LDA #$11
01:F401   8   8   JSL $00851E
01:F405   8   8   LDA #$02
01:F407   8   8   STA $03           ; Even a skipped placement enters step 2.
01:F409   8   8   RTS
```

### 01:F40A

Set-bit step 2 awaits the caller's signal.

```asm
; Source    M   X   Instruction       Interpretation
01:F40A   8   8   LDA $0B
01:F40C   8   8   AND #$7F
01:F40E   8   8   TAX
01:F40F   8   8   LDA $1F54,X       ; Read the indexed byte at $1F54.
01:F412   8   8   BNE $01:F415      ; Nonzero releases the wait. Zero returns to the common bounds service.
01:F414   8   8   RTS
```

### 01:F42E

Set-bit step 4 waits on animation status.

```asm
; Source    M   X   Instruction       Interpretation
01:F42E   8   8   LDA $0F
01:F430   8   8   BMI $01:F433      ; Only a negative +$0F begins the change.
01:F432   8   8   RTS
```

### 01:F433

Prepare the ordinal service once.

```asm
; Source    M   X   Instruction       Interpretation
01:F433   8   8   REP #$10
01:F435   8  16   LDY #$0150
01:F438   8  16   JSR $F48B         ; Y = $0150. The helper leaves X8 despite an X16 call.
```

### 01:F43B

Select animation 9.

```asm
; Source    M   X   Instruction       Interpretation
01:F43B   8   8   SEP #$10
01:F43D   8   8   LDA #$09
01:F43F   8   8   JSL $08C690       ; Select animation 9 before entering step 6.
01:F443   8   8   LDA #$06
01:F445   8   8   STA $03           ; The next animation gate runs on the following update.
01:F447   8   8   RTS
```

### 01:F448

Set-bit step 6 has a second animation gate.

```asm
; Source    M   X   Instruction       Interpretation
01:F448   8   8   LDA $0F
01:F44A   8   8   BMI $01:F44D      ; Wait for bit 7 of +$0F again.
01:F44C   8   8   RTS
```

### 01:F44D

Prepare departure.

```asm
; Source    M   X   Instruction       Interpretation
01:F44D   8   8   LDA #$04
01:F44F   8   8   JSL $08C690       ; Select animation 4.
01:F453   8   8   REP #$20
01:F455  16   8   LDA $08
01:F457  16   8   SEC
01:F458  16   8   SBC #$0008
01:F45B  16   8   STA $08           ; Move Y upward by 8 pixels before integration begins.
01:F45D  16   8   LDA #$0400
01:F460  16   8   STA $1C           ; Set positive $0400 for the subtracting integrator.
01:F462  16   8   SEP #$20
01:F464   8   8   LDA #$08
01:F466   8   8   STA $03           ; Select step 8.
01:F468   8   8   RTS
```

### 01:F469

Set-bit step 8 rises and tests the top edge.

```asm
; Source    M   X   Instruction       Interpretation
01:F469   8   8   JSL $00DA02       ; $00:DA02 subtracts four pixels per eligible call.
01:F46D   8   8   REP #$20
01:F46F  16   8   LDA $08
01:F471  16   8   CLC
01:F472  16   8   ADC #$0020        ; Add 32 to the current Y for the sign test without storing the sum.
01:F475  16   8   SEP #$20
01:F477   8   8   BMI $01:F47A      ; A negative 16-bit sum releases the wait. Y = -32 still waits, Y = -33 exits.
01:F479   8   8   RTS
```

### 01:F47A

Notify completion and schedule release.

```asm
; Source    M   X   Instruction       Interpretation
01:F47A   8   8   LDA $0B           ; Mask the sign bit out of the ordinal.
01:F47C   8   8   AND #$7F
01:F47E   8   8   TAX
01:F47F   8   8   STZ $1F54,X       ; Clear the corresponding byte of $1F54.
01:F482   8   8   LDA #$04
01:F484   8   8   STA $01           ; Select phase 4. Bounds and animation still run this update.
01:F486   8   8   RTS
```

### 00:BECB

Create a family 1 ID $3D slot.

```asm
; Source    M   X   Instruction       Interpretation
00:BECB   8   8   SEP #$20
00:BECD   8   8   REP #$10
00:BECF   8  16   PHA               ; Save the one-byte parameter on the stack.
00:BED0   8  16   JSL $00DA97       ; $00:DA97 searches $1818 to below $1D18 in $20-byte steps. Both exits leave M8/X16.
00:BED4   8  16   BNE $00:BEF2      ; Failure returns A = 1. Success via $00:DAFF sets Z.
00:BED6   8  16   INC $0000,X       ; Activate the free record, then clear three state bytes.
00:BED9   8  16   STZ $0001,X
00:BEDC   8  16   STZ $0002,X
00:BEDF   8  16   STZ $0003,X
00:BEE2   8  16   LDA #$3D
00:BEE4   8  16   STA $000A,X       ; Assign ID $3D.
00:BEE7   8  16   PLA
00:BEE8   8  16   STA $000B,X       ; Use the restored parameter intact. No event status link is assigned.
00:BEEB   8  16   SEP #$10
00:BEED   8   8   INC $02           ; Increment the caller's step twice on success only.
00:BEEF   8   8   INC $02
00:BEF1   8   8   RTS
```

### 00:BEF2

Return after allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
00:BEF2   8  16   SEP #$10          ; Restore byte indexes and pop the parameter. Leave the caller's +$02 unchanged.
00:BEF4   8   8   PLA
00:BEF5   8   8   RTS
```

### 00:BE74

Select a step for the clear-bit group.

```asm
; Source    M   X   Instruction       Interpretation
00:BE74   8   8   JSL $2AB275
00:BE78   8   8   LDX $02
00:BE7A   8   8   JMP ($BE7D,X)     ; Use +$02 as an even offset in the four-word table.
```

### 00:BE85

Create a marker with a clear sign bit.

```asm
; Source    M   X   Instruction       Interpretation
00:BE85   8   8   LDA $27           ; Use the current ordinal from caller +$27.
00:BE87   8   8   JMP $BECB         ; Jump to the common constructor. A full pool leaves this step available to retry.
```

### 00:BE8A

After each creation, test its readiness.

```asm
; Source    M   X   Instruction       Interpretation
00:BE8A   8   8   JSR $BEF6
00:BE8D   8   8   BNE $00:BEA3      ; The helper explicitly sets Z only when all three have reported.
00:BE8F   8   8   LDA #$1E
00:BE91   8   8   STA $26           ; Default delay is 30 updates.
00:BE93   8   8   LDA $2C
00:BE95   8   8   CMP #$02
00:BE97   8   8   BCS $00:BE9D      ; Use a single update when +$2C is below 2.
00:BE99   8   8   LDA #$01
00:BE9B   8   8   STA $26
00:BE9D   8   8   LDA #$06
00:BE9F   8   8   STA $02           ; Enter countdown step 6.
00:BEA1   8   8   STZ $03
00:BEA3   8   8   RTS
```

### 00:BEA4

Release the group at timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
00:BEA4   8   8   DEC $26
00:BEA6   8   8   BNE $00:BEB8      ; Wait for the countdown to reach zero.
00:BEA8   8   8   LDA #$01
00:BEAA   8   8   STA $1F57         ; Set $1F57 and $1F58 to 1.
00:BEAD   8   8   STA $1F58
00:BEB0   8   8   LDA #$0A
00:BEB2   8   8   STA $01           ; Advance the caller to phase $0A.
00:BEB4   8   8   STZ $02
00:BEB6   8   8   STZ $03
00:BEB8   8   8   RTS
```

### 00:BEB9

Reset the three flags and ordinal.

```asm
; Source    M   X   Instruction       Interpretation
00:BEB9   8   8   STZ $27           ; Reset the caller's ordinal.
00:BEBB   8   8   LDX #$02
00:BEBD   8   8   STZ $1F54,X       ; Clear all three handshake bytes in descending order.
00:BEC0   8   8   DEX
00:BEC1   8   8   BPL $00:BEBD
00:BEC3   8   8   STZ $1F57         ; Reset the common release signal before advancing to step 2.
00:BEC6   8   8   LDA #$02
00:BEC8   8   8   STA $02
00:BECA   8   8   RTS
```

### 00:BEF6

Test a single readiness byte.

```asm
; Source    M   X   Instruction       Interpretation
00:BEF6   8   8   LDX $27
00:BEF8   8   8   LDA $1F54,X
00:BEFB   8   8   BNE $00:BF00      ; Both $01 and $FF count as ready.
00:BEFD   8   8   REP #$02          ; Clear Z explicitly on a pending zero byte.
00:BEFF   8   8   RTS
```

### 01:F415

Resolve the set-bit release request.

```asm
; Source    M   X   Instruction       Interpretation
01:F415   8   8   LDA $1FD6,X
01:F418   8   8   BEQ $01:F41C      ; For zero, BIT leaves V clear and the marker retires.
01:F41A   8   8   BPL $01:F429      ; Positive values start the animated exit.
01:F41C   8   8   BIT $1FD6,X
01:F41F   8   8   BVS $01:F429      ; Negative values start it only with bit 6 set.
01:F421   8   8   STZ $1F54,X       ; Otherwise acknowledge immediately by writing zero.
01:F424   8   8   LDA #$04
01:F426   8   8   STA $01           ; Schedule phase 4 without upward motion.
01:F428   8   8   RTS
```

### 01:F429

Schedule the animated exit.

```asm
; Source    M   X   Instruction       Interpretation
01:F429   8   8   LDA #$04
01:F42B   8   8   STA $03           ; Wait at step 4 on the next update.
01:F42D   8   8   RTS
```

### 00:BD4F

Attempt three initial records with parameter bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
00:BD4F   8   8   LDA #$80
00:BD51   8   8   JSR $BECB         ; The constructor restores A on both outcomes.
00:BD54   8   8   INC A             ; Advance the parameter even on allocation failure.
00:BD55   8   8   CMP #$83
00:BD57   8   8   BNE $00:BD51      ; Attempt $80, $81 and $82 once each. The loop never retries a missed ordinal.
00:BD59   8   8   LDA #$02
00:BD5B   8   8   STA $01
00:BD5D   8   8   STZ $02           ; Reset the caller's nested offsets after all attempts.
00:BD5F   8   8   STZ $03
00:BD61   8   8   RTS
```

### 00:BE25

Select the next set-bit group operation.

```asm
; Source    M   X   Instruction       Interpretation
00:BE25   8   8   JSL $2AB275
00:BE29   8   8   LDX $02
00:BE2B   8   8   JMP ($BE2E,X)     ; Use +$02 to dispatch initialization, request or wait.
```

### 00:BE34

Request exit for a single marker.

```asm
; Source    M   X   Instruction       Interpretation
00:BE34   8   8   LDX $27
00:BE36   8   8   LDA #$01
00:BE38   8   8   STA $1F54,X       ; Write 1 to the handshake selected by +$27.
00:BE3B   8   8   LDA #$04
00:BE3D   8   8   STA $02           ; Wait in caller step 4.
00:BE3F   8   8   RTS
```

### 00:BE40

Wait for acknowledgment.

```asm
; Source    M   X   Instruction       Interpretation
00:BE40   8   8   LDX $27
00:BE42   8   8   LDA $1F54,X
00:BE45   8   8   BEQ $00:BE48      ; Only zero advances the caller. A missed allocation in the earlier batch leaves no matching local acknowledgment. This wait has no timeout.
00:BE47   8   8   RTS
```

### 00:BE48

Advance to the next ordinal.

```asm
; Source    M   X   Instruction       Interpretation
00:BE48   8   8   INX
00:BE49   8   8   STX $27
00:BE4B   8   8   CPX #$03
00:BE4D   8   8   BCS $00:BE54      ; After three acknowledgments reset position flags.
00:BE4F   8   8   LDA #$02
00:BE51   8   8   STA $02           ; Otherwise request the next marker.
00:BE53   8   8   RTS
```

### 00:BE54

Reduce the three position flags in reverse order.

```asm
; Source    M   X   Instruction       Interpretation
00:BE54   8   8   LDX #$02
00:BE56   8   8   LDA $1FD6,X
00:BE59   8   8   BMI $00:BE5F      ; Negative records take the $80 replacement branch.
00:BE5B   8   8   AND #$0F          ; Keep the stage nibble for nonnegative records.
00:BE5D   8   8   BRA $00:BE61
```

### 00:BF00

Continue constructing the clear-bit group.

```asm
; Source    M   X   Instruction       Interpretation
00:BF00   8   8   INX
00:BF01   8   8   STX $27
00:BF03   8   8   CPX #$03
00:BF05   8   8   BCS $00:BF0E      ; Only the third acknowledgment reaches the Z-set return.
00:BF07   8   8   LDA #$02
00:BF09   8   8   STA $02           ; Select step 2 for the next creation and return Z clear.
00:BF0B   8   8   REP #$02
00:BF0D   8   8   RTS
```

### 00:BF0E

Report all three ready.

```asm
; Source    M   X   Instruction       Interpretation
00:BF0E   8   8   SEP #$02          ; Set Z explicitly for the caller's test.
00:BF10   8   8   RTS
```

### 80:8036

Normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:8036  16  16   SEP #$30
80:8038   8   8   LDA #$06
80:803A   8   8   PHA
80:803B   8   8   PLB               ; Install DBR $06 for the absolute table reads. Indirect jumps still use the program bank.
```

### 00:BE5F

Commit normalized Hunter flags.

```asm
; Source    M   X   Instruction       Interpretation
00:BE5F   8   8   LDA #$80          ; Replace negative values with $80.
00:BE61   8   8   STA $1FD6,X       ; Store the normalized value and process the previous ordinal.
00:BE64   8   8   DEX
00:BE65   8   8   BPL $00:BE56
00:BE67   8   8   JSL $2AABEB
00:BE6B   8   8   LDA #$08
00:BE6D   8   8   STA $01           ; Select phase 8 and clear both nested offsets.
00:BE6F   8   8   STZ $02
00:BE71   8   8   STZ $03
00:BE73   8   8   RTS
```

### 00:BC6A

Coordinate the phases before the ordinary pool update.

```asm
; Source    M   X   Instruction       Interpretation
00:BC6A   8   8   PEA $1E58
00:BC6D   8   8   PLD               ; Use $1E58 as the caller direct page.
00:BC6E   8   8   LDX $01
00:BC70   8   8   JSR ($BC8E,X)     ; Select a phase by +$01. Phases 6 and 8 coordinate the two groups.
00:BC73   8   8   PLD
00:BC74   8   8   LDA #$08
00:BC76   8   8   STA $1F22
00:BC79   8   8   STZ $00E4
00:BC7C   8   8   STZ $00E5
00:BC7F   8   8   STZ $00E6
00:BC82   8   8   PHD
00:BC83   8   8   PEA $0000
00:BC86   8   8   PLD
00:BC87   8   8   JSR $D008         ; Call the ordinary family 1 loop after the coordinator. Its slots can see requests written in this invocation.
00:BC8A   8   8   PLD
00:BC8B   8   8   JMP $D25A
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/native-spatial-triggers.md`
- `docs/bosses/X2.md`
- `docs/native-pause-menus.md`

## Open questions

- No playthrough, visible effect, exact role of every caller mode or full set of possible dynamic producers was established.
- The parameter's low seven bits index three-element tables without a local bound check. Coordinate selection similarly relies on valid nonzero stage values in the caller's records. No data outside those observed ranges is interpreted here.
