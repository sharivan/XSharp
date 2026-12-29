# X2 — B61. Morgun at six stage 04 markers and the two vents

Entry $02:B982 at file $013982. M8/X8 and DBR=$06, with D at the type 3 record. This OR of saved flags into live flags matters after a direction change. The walk then uses either one forward sample or a terrain sweep. The return uses neither. Visit zero means actor setup. On both camera approaches the two vents at (2662,295) and (2666,343) accompany marker 76, which has a zero parameter. The two placements with bit six set have a different return path.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Morgun | +$11 | 1 | Working direction is bit six. | `02:B95E`, `02:B984`, `02:BA65`, `02:BACE` |
| Morgun | +$33 | 1 | Saved flags. A set bit returns after a turn. | `02:B95C`, `02:B982` |
| Morgun | +$1A | 4 | Signed VX and upward VY in 1/256 pixels per movement. | `02:B9CF`, `02:BC50`, `02:BC55`, `02:BADE` |
| Morgun | +$22 | 4 | Previous integer X and Y before dispatch. | `00:D215`, `00:D219` |
| Morgun | +$34 | 2 | Integer takeoff Y. | `02:BA8C`, `02:BAEF` |
| Morgun | +$37 | 1 | Jump preparation visits remaining. | `02:BA9E`, `02:BAA9` |
| Morgun | +$2B | 1 | Bits zero and one mark sides, bit two marks the floor. | `02:BA14`, `02:BAC4`, `02:BAD0` |
| Morgun | +$20 | 2 | Current descriptor offset in bank $06. | `02:BC80`, `08:CDFB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:B94A` | `52 B9` | `02` | `02:B952` | `02:B947` | First visit. |
| `02:B94C` | `77 B9` | `02` | `02:B977` | `02:B947` | Active. |
| `02:B950` | `09 BC` | `02` | `02:BC09` | `02:B947` | Release. |
| `02:B9BC` | `C4 B9` | `02` | `02:B9C4` | `02:B98B` | Initial walk. |
| `02:B9BE` | `D6 B9` | `02` | `02:B9D6` | `02:B98B` | Walk dispatch. |
| `02:B9C0` | `6A BA` | `02` | `02:BA6A` | `02:B98B` | Jump dispatch. |
| `02:B9DB` | `E3 B9` | `02` | `02:B9E3` | `02:B9D8` | Single point. |
| `02:B9DD` | `0D BA` | `02` | `02:BA0D` | `02:B9D8` | Terrain sweep. |
| `02:B9DF` | `36 BA` | `02` | `02:BA36` | `02:B9D8` | Wait. |
| `02:B9E1` | `5A BA` | `02` | `02:BA5A` | `02:B9D8` | Return. |
| `02:BA6F` | `77 BA` | `02` | `02:BA77` | `02:BA6C` | Setup. |
| `02:BA71` | `A5 BA` | `02` | `02:BAA5` | `02:BA6C` | Countdown. |
| `02:BA73` | `B8 BA` | `02` | `02:BAB8` | `02:BA6C` | Jump. |
| `02:BA75` | `05 BB` | `02` | `02:BB05` | `02:BA6C` | Landing. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C7F7` | `0347F7` | `02:BC69` | 14 | 1 | 1 | 14 | Low nibble indexes seven distinct ten-byte body records. Selectors 14 and 15 would overlap the first descriptor. |
| `06:C80A` | `03480A` | `08:CE06`, `08:CDFD`, `08:CE2A`, `08:CE01` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:0005`, first byte index 51205. Body 0. Terrain displacement and radii in the downward control. |
| `06:C814` | `034814` | `08:CE06`, `08:CDFD`, `08:CE2A`, `08:CE01` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:0005`, first byte index 51215. Body 1. Terrain displacement and radii in the downward control. |
| `06:C81E` | `03481E` | `08:CE06`, `08:CDFD`, `08:CE2A`, `08:CE01` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:0005`, first byte index 51225. Body 2. Terrain displacement and radii in the downward control. |
| `06:C828` | `034828` | `08:CE06`, `08:CDFD`, `08:CE2A`, `08:CE01` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:0005`, first byte index 51235. Body 3. Terrain displacement and radii in the downward control. |
| `06:C832` | `034832` | `08:CE06`, `08:CDFD`, `08:CE2A`, `08:CE01` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:0005`, first byte index 51245. Body 4. Terrain displacement and radii in the downward control. |
| `06:C83C` | `03483C` | `08:CE06`, `08:CDFD`, `08:CE2A`, `08:CE01` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:0005`, first byte index 51255. Body 5. Terrain displacement and radii in the downward control. |
| `06:C846` | `034846` | `08:CE06`, `08:CDFD`, `08:CE2A`, `08:CE01` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:0005`, first byte index 51265. Body 6. Terrain displacement and radii in the downward control. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D211

Save whole coordinates before dispatch, even for a visit without movement.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; A direct call to the actor would skip this copy.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Vertical correction also needs the old integer coordinate.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; ID $1F uses byte offset $3E.
```

### 02:B945

Select by lifecycle byte offset.

```asm
; Source    M   X   Instruction       Interpretation
02:B945   8   8   LDX $01
02:B947   8   8   JMP ($B94A,X)     ; Zero sets up, two updates, six clears the camera or death-plane result.
```

### 02:B952

Setup and return on visit zero.

```asm
; Source    M   X   Instruction       Interpretation
02:B952   8   8   JSL $00DA22
02:B956   8   8   LDA $11
02:B958   8   8   AND #$BF          ; Clear inherited direction.
02:B95A   8   8   ORA $0B           ; Markers 70 and 71 have $40. The two-vent marker 76 has zero.
02:B95C   8   8   STA $33           ; Save the result before any direction changes.
02:B95E   8   8   STA $11
02:B960   8   8   LDA #$01
02:B962   8   8   STA $27           ; One HP.
02:B964   8   8   LDA #$01
02:B966   8   8   STA $26           ; One contact damage.
02:B968   8   8   LDA #$03
02:B96A   8   8   STA $28
02:B96C   8   8   STZ $12
02:B96E   8   8   LDA #$01
02:B970   8   8   STA $2F
02:B972   8   8   STZ $02
02:B974   8   8   STZ $03
02:B976   8   8   RTL               ; The action draw, movement and body tests are still pending.
```

### 02:B977

Screen range takes priority over the death plane.

```asm
; Source    M   X   Instruction       Interpretation
02:B977   8   8   JSL $00D813
02:B97B   8   8   BCS $02:B9A9      ; The distant Y 1264 control skips even the death-plane comparison.
02:B97D   8   8   JSR $BCAD
02:B980   8   8   BCS $02:B9A5      ; Within range, Y 1263 proceeds. Y 1264 selects the request before phase six.
```

### 02:B982

Restore set bits before the action.

```asm
; Source    M   X   Instruction       Interpretation
02:B982   8   8   LDA $33           ; The live face bit was cleared by the preceding turn at marker 71.
02:B984   8   8   TSB $11           ; TSB reasserts bit six on visit 86 there. The zero parameter cannot clear a right turn.
02:B986   8   8   JSR $BC62         ; Read the incoming marker before movement or animation advance.
02:B989   8   8   LDX $02
02:B98B   8   8   JSR ($B9BC,X)     ; Use a byte offset in the four-word table.
```

### 02:B9A5

Request effect before phase-six removal on the near death plane.

```asm
; Source    M   X   Instruction       Interpretation
02:B9A5   8   8   JSL $08E0F0
02:B9A9   8   8   LDA #$06          ; Camera departure joins here without that request.
02:B9AB   8   8   BRA $02:B9B9
```

### 02:B9B9

The next visit handles removal.

```asm
; Source    M   X   Instruction       Interpretation
02:B9B9   8   8   STA $01           ; Phase six in both Y 1264 controls.
02:B9BB   8   8   RTL
```

### 02:BC09

Release after phase six.

```asm
; Source    M   X   Instruction       Interpretation
02:BC09   8   8   JML $00DB4B       ; Clear the active marker.
```

### 02:BCAD

Compare whole Y as an unsigned word.

```asm
; Source    M   X   Instruction       Interpretation
02:BCAD   8   8   REP #$20
02:BCAF  16   8   LDA $08
02:BCB1  16   8   CMP #$04F0        ; Include equality at 1264.
02:BCB4  16   8   BCC $02:BCB9
02:BCB6  16   8   SEP #$21          ; Narrow A and return carry set.
02:BCB8   8   8   RTS
```

### 02:BCB9

Allow another update below the threshold.

```asm
; Source    M   X   Instruction       Interpretation
02:BCB9  16   8   SEP #$20
02:BCBB   8   8   CLC               ; Clear carry.
02:BCBC   8   8   RTS
```

### 02:B9C4

Reverse only the initial horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
02:B9C4   8   8   JSR $BC44         ; Start with retreat speeds.
02:B9C7   8   8   REP #$20
02:B9C9  16   8   LDA $1A
02:B9CB  16   8   EOR #$FFFF
02:B9CE  16   8   INC A
02:B9CF  16   8   STA $1A           ; After negation, -128 at the two vents and +128 for parameter $40.
02:B9D1  16   8   SEP #$20
02:B9D3   8   8   JMP $BC0D         ; No displacement on this visit.
```

### 02:BC0D

Pick the next action once at startup or after a turn.

```asm
; Source    M   X   Instruction       Interpretation
02:BC0D   8   8   STZ $36
02:BC0F   8   8   JSL $08CB42       ; Visit one after setup. At marker 76 the second draw is visit 47.
02:BC13   8   8   AND #$0F
02:BC15   8   8   CMP #$04
02:BC17   8   8   BCS $02:BC1B      ; Low nibble four through fifteen keeps the non-firing route.
02:BC19   8   8   INC $36
02:BC1B   8   8   LDA #$02
02:BC1D   8   8   STA $02
02:BC1F   8   8   STZ $03
02:BC21   8   8   LDA #$08
02:BC23   8   8   JSL $08C690       ; Program eight sets frame zero with three visits and marker nine.
02:BC27   8   8   RTS
```

### 02:BC44

Write the retreat velocity and both acceleration magnitudes.

```asm
; Source    M   X   Instruction       Interpretation
02:BC44   8   8   REP #$10
02:BC46   8  16   LDX #$0080
02:BC49   8  16   BIT $11           ; Choose horizontal speed opposite to the current face.
02:BC4B   8  16   BVC $02:BC50
02:BC4D   8  16   LDX #$FF80
02:BC50   8  16   STX $1A
02:BC52   8  16   LDX #$FE00        ; Upward velocity -512 gives downward motion.
02:BC55   8  16   STX $1C
02:BC57   8  16   SEP #$10
02:BC59   8   8   LDA #$10
02:BC5B   8   8   STA $1F           ; Horizontal change 16.
02:BC5D   8   8   LDA #$08
02:BC5F   8   8   STA $1E           ; Vertical change eight.
02:BC61   8   8   RTS
```

### 02:B9D6

Walk table indexed by step.

```asm
; Source    M   X   Instruction       Interpretation
02:B9D6   8   8   LDX $03
02:B9D8   8   8   JMP ($B9DB,X)     ; The four offsets are zero, two, four and six.
```

### 02:B9E3

Advance, then sample a single point in front.

```asm
; Source    M   X   Instruction       Interpretation
02:B9E3   8   8   JSR $BC28         ; This call contains no terrain correction.
02:B9E6   8   8   LDA #$20
02:B9E8   8   8   BIT $11
02:B9EA   8   8   BVS $02:B9EE
02:B9EC   8   8   LDA #$E0
02:B9EE   8   8   STA $29           ; Signed offset -32 or +32.
02:B9F0   8   8   LDA #$18
02:B9F2   8   8   STA $2A           ; Vertical offset +24.
02:B9F4   8   8   JSL $08CB5C
02:B9F8   8   8   CMP #$3B          ; $3B at marker 76 on the first movement, visit two.
02:B9FA   8   8   BNE $02:BA0C
02:B9FC   8   8   LDA #$09
02:B9FE   8   8   LDX $36
02:BA00   8   8   BEQ $02:BA04
02:BA02   8   8   LDA #$0A
02:BA04   8   8   JSL $08C690       ; Program nine for the non-firing branch.
02:BA08   8   8   LDA #$02
02:BA0A   8   8   STA $03           ; Delay the first sweep until the next visit.
02:BA0C   8   8   RTS
```

### 02:BA0D

Resolve terrain and prioritize the floor.

```asm
; Source    M   X   Instruction       Interpretation
02:BA0D   8   8   JSR $BC28
02:BA10   8   8   JSL $08CD5E       ; Marker 76 on visit 21 moves from X 2648 to 2649. Fraction 224 survives.
02:BA14   8   8   LDA $2B
02:BA16   8   8   BIT #$04          ; Marker 71 on 87 instead gets four and corrects Y 804 to 803.
02:BA18   8   8   BEQ $02:BA21
02:BA1A   8   8   LDA #$04
02:BA1C   8   8   STA $02           ; Jump setup runs on the next visit.
02:BA1E   8   8   STZ $03
02:BA20   8   8   RTS
```

### 02:BA21

Select the stationary animation on a lateral contact.

```asm
; Source    M   X   Instruction       Interpretation
02:BA21   8   8   BIT #$03          ; Mask one at the right wall and two at the left.
02:BA23   8   8   BEQ $02:BA35
02:BA25   8   8   LDA #$00
02:BA27   8   8   LDX $36
02:BA29   8   8   BEQ $02:BA2D
02:BA2B   8   8   LDA #$01
02:BA2D   8   8   JSL $08C690       ; Marker 76 starts frame 16 with a three-visit timer.
02:BA31   8   8   LDA #$04
02:BA33   8   8   STA $03           ; No velocity reset until bit six clears.
02:BA35   8   8   RTS
```

### 02:BA36

Wait for the marker before choosing the response.

```asm
; Source    M   X   Instruction       Interpretation
02:BA36   8   8   JSL $08C673
02:BA3A   8   8   BIT $0F           ; At marker 76, bit six stays set through visit 36.
02:BA3C   8   8   BVS $02:BA35
02:BA3E   8   8   LDA $36
02:BA40   8   8   BEQ $02:BA53      ; The non-firing run enters retreat on 37.
```

### 02:BA53

The transition to retreat does not move.

```asm
; Source    M   X   Instruction       Interpretation
02:BA53   8   8   LDA #$06
02:BA55   8   8   STA $03
02:BA57   8   8   JMP $BC44         ; Reset to +128 and -512 at the left wall.
```

### 02:BA5A

Turn only after the last retreat displacement.

```asm
; Source    M   X   Instruction       Interpretation
02:BA5A   8   8   JSR $BC28         ; No terrain sweep and no forward sample on this route.
02:BA5D   8   8   LDA $0F
02:BA5F   8   8   BPL $02:BA35      ; The tenth move observes $82.
02:BA61   8   8   LDA $11
02:BA63   8   8   EOR #$40
02:BA65   8   8   STA $11           ; Only working flags change here.
02:BA67   8   8   JMP $BC0D         ; The next action is selected immediately, retaining the velocity.
```

### 02:BC28

Select an acceleration direction after advancing the animation.

```asm
; Source    M   X   Instruction       Interpretation
02:BC28   8   8   JSL $08C673
02:BC2C   8   8   LDA $11
02:BC2E   8   8   LDX $03
02:BC30   8   8   CPX #$06
02:BC32   8   8   BNE $02:BC36      ; Step six alone complements the face for this calculation.
02:BC34   8   8   EOR #$40          ; The complemented bit is local to A.
02:BC36   8   8   ASL A
02:BC37   8   8   ASL A
02:BC38   8   8   BCC $02:BC3F      ; Carry now holds effective direction.
02:BC3A   8   8   JSL $00D974       ; Add 16 to VX and eight to VY.
02:BC3E   8   8   RTS
```

### 02:BC3F

Use the negative horizontal acceleration.

```asm
; Source    M   X   Instruction       Interpretation
02:BC3F   8   8   JSL $00D957       ; Subtract 16 from VX and add eight to VY.
02:BC43   8   8   RTS
```

### 00:D957

Integrate leftward acceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D957   8   8   PHP
00:D958   8   8   REP #$20
00:D95A  16   8   CLC
00:D95B  16   8   LDA $1E
00:D95D  16   8   AND #$00FF
00:D960  16   8   ADC $1C           ; Add the zero-extended vertical magnitude.
00:D962  16   8   STA $1C
00:D964  16   8   SEC
00:D965  16   8   LDA $1F
00:D967  16   8   AND #$00FF
00:D96A  16   8   SBC $1A
00:D96C  16   8   EOR #$FFFF
00:D96F  16   8   INC A
00:D970  16   8   STA $1A           ; Negating 16 minus VX yields VX minus 16.
00:D972  16   8   BRA $00:D9B0      ; Continue at the signed coordinate integrator.
```

### 00:D974

Integrate rightward acceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D974   8   8   PHP
00:D975   8   8   REP #$20
00:D977  16   8   CLC
00:D978  16   8   LDA $1E
00:D97A  16   8   AND #$00FF
00:D97D  16   8   ADC $1C           ; The same vertical term as the opposite direction.
00:D97F  16   8   STA $1C
00:D981  16   8   CLC
00:D982  16   8   LDA $1F
00:D984  16   8   AND #$00FF
00:D987  16   8   ADC $1A           ; After a forced right turn the still-negative speed moves toward zero.
00:D989  16   8   STA $1A
00:D98B  16   8   BRA $00:D9B0
```

### 02:BA6A

Jump step table.

```asm
; Source    M   X   Instruction       Interpretation
02:BA6A   8   8   LDX $03
02:BA6C   8   8   JMP ($BA6F,X)     ; The ordinary landing and descent reset are distinct paths.
```

### 02:BA77

Set jump velocity, height and preparation timer.

```asm
; Source    M   X   Instruction       Interpretation
02:BA77   8   8   REP #$10
02:BA79   8  16   LDX #$0200
02:BA7C   8  16   BIT $11
02:BA7E   8  16   BVC $02:BA83
02:BA80   8  16   LDX #$FE00        ; At marker 71 on 88 use -512 horizontally.
02:BA83   8  16   STX $1A
02:BA85   8  16   LDX #$0380        ; Upward velocity 896.
02:BA88   8  16   STX $1C
02:BA8A   8  16   LDX $08
02:BA8C   8  16   STX $34           ; Save whole Y 803, omitting fraction 24.
02:BA8E   8  16   SEP #$10
02:BA90   8   8   STZ $1F
02:BA92   8   8   LDA #$40
02:BA94   8   8   STA $1E           ; Replace the walking magnitudes with 64 vertically and zero horizontally.
02:BA96   8   8   LDA #$06
02:BA98   8   8   JSL $08C690
02:BA9C   8   8   LDA #$1E
02:BA9E   8   8   STA $37           ; Thirty remaining. This visit does not decrement.
02:BAA0   8   8   LDA #$02
02:BAA2   8   8   STA $03
02:BAA4   8   8   RTS
```

### 02:BAA5

Wait with fixed coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:BAA5   8   8   JSL $08C673
02:BAA9   8   8   DEC $37           ; Visits 89 through 118 inclusive.
02:BAAB   8   8   BNE $02:BAB7
02:BAAD   8   8   LDA #$0B
02:BAAF   8   8   JSL $08C690       ; Program eleven begins on expiry, still at (2764,803).
02:BAB3   8   8   LDA #$04
02:BAB5   8   8   STA $03
02:BAB7   8   8   RTS
```

### 02:BAB8

Move and test sides before the floor during the jump.

```asm
; Source    M   X   Instruction       Interpretation
02:BAB8   8   8   JSL $08C673
02:BABC   8   8   JSL $00D919       ; First jump movement on 119 reaches (2762,799).
02:BAC0   8   8   JSL $08CD5E
02:BAC4   8   8   LDA $2B
02:BAC6   8   8   BIT #$03
02:BAC8   8   8   BEQ $02:BAE3      ; No sides branches to the floor and descent tests.
02:BACA   8   8   LDA $11
02:BACC   8   8   EOR #$40
02:BACE   8   8   STA $11           ; The side and combined controls clear direction.
02:BAD0   8   8   LDA $2B
02:BAD2   8   8   BIT #$04
02:BAD4   8   8   BNE $02:BAFA      ; The combined control lands without a speed reversal.
02:BAD6   8   8   REP #$20
02:BAD8  16   8   LDA $1A
02:BADA  16   8   EOR #$FFFF
02:BADD  16   8   INC A
02:BADE  16   8   STA $1A           ; The side-only control changes VX from -512 to +512.
02:BAE0  16   8   SEP #$20
02:BAE2   8   8   RTS
```

### 00:D919

Subtract the jump magnitudes before integration.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; VY 832 on first movement and zero on 132.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; VX stays -512 in the free arc.
00:D938  16   8   BRA $00:D9B0
```

### 02:BAE3

Check descending whole Y only when clear of the floor.

```asm
; Source    M   X   Instruction       Interpretation
02:BAE3   8   8   BIT #$04
02:BAE5   8   8   BNE $02:BAFA      ; A floor alone selects landing.
02:BAE7   8   8   LDA $1D
02:BAE9   8   8   BPL $02:BB04      ; Zero velocity at the apex still skips the height comparison.
02:BAEB   8   8   REP #$20
02:BAED  16   8   LDA $08
02:BAEF  16   8   CMP $34           ; Y 799 on visit 144. Equality at 803 on 145 passes.
02:BAF1  16   8   SEP #$20
02:BAF3   8   8   BCC $02:BB04
02:BAF5   8   8   STZ $02           ; Reset both mode and step. The new walk starts without movement on 146.
02:BAF7   8   8   STZ $03
02:BAF9   8   8   RTS
```

### 02:BAFA

Landing response.

```asm
; Source    M   X   Instruction       Interpretation
02:BAFA   8   8   LDA #$07
02:BAFC   8   8   JSL $08C690       ; Program seven in the forced floor and combined controls.
02:BB00   8   8   LDA #$06
02:BB02   8   8   STA $03           ; Remain in jump mode.
02:BB04   8   8   RTS
```

### 02:BB05

Finish landing before arming another jump.

```asm
; Source    M   X   Instruction       Interpretation
02:BB05   8   8   JSL $08C673
02:BB09   8   8   LDA $0F
02:BB0B   8   8   BPL $02:BB0F      ; In the combined control the high bit first appears 26 visits after landing.
02:BB0D   8   8   STZ $03           ; Clear step only. The next visit sets up another jump.
02:BB0F   8   8   RTS
```

### 02:BC62

Use the incoming selector for the terrain descriptor.

```asm
; Source    M   X   Instruction       Interpretation
02:BC62   8   8   STZ $3B
02:BC64   8   8   LDA $0F
02:BC66   8   8   AND #$0F
02:BC68   8   8   TAX
02:BC69   8   8   LDA $C7F7,X       ; DBR $06. Direct controls select marker zero through thirteen.
02:BC6C   8   8   AND #$0F
02:BC6E   8   8   STA $0000
02:BC71   8   8   ASL A
02:BC72   8   8   ASL A
02:BC73   8   8   CLC
02:BC74   8   8   ADC $0000
02:BC77   8   8   ASL A             ; Ten times the low nibble.
02:BC78   8   8   REP #$21
02:BC7A  16   8   AND #$00FF
02:BC7D  16   8   ADC #$C805
02:BC80  16   8   STA $20           ; Body base. Terrain accesses begin five bytes farther.
02:BC82  16   8   SEP #$20
02:BC84   8   8   RTS
```

### 08:CDFB

Read the downward center and left foot offsets.

```asm
; Source    M   X   Instruction       Interpretation
08:CDFB   8  16   LDY $20,X         ; D zero, X at the actor. Y receives the descriptor offset.
08:CDFD   8  16   LDA $0006,Y
08:CE00   8  16   CLC
08:CE01   8  16   ADC $0008,Y       ; Add signed vertical displacement and radius.
08:CE04   8  16   STA $2A,X
08:CE06   8  16   LDA $0005,Y
08:CE09   8  16   BIT $11,X
08:CE0B   8  16   BVC $08:CE10
08:CE0D   8  16   EOR #$FF          ; Negate horizontal displacement for right-facing bodies.
08:CE0F   8  16   INC A
08:CE10   8  16   STA $29,X
08:CE12   8  16   JSR $D14E
08:CE15   8  16   BNE $08:CE49      ; On a miss, test the edge.
08:CE17   8  16   LDA $08
08:CE19   8  16   AND #$7F
08:CE1B   8  16   STA $08
08:CE1D   8  16   LDY $20,X
08:CE1F   8  16   LDA $0005,Y
08:CE22   8  16   BIT $11,X
08:CE24   8  16   BVC $08:CE29
08:CE26   8  16   EOR #$FF
08:CE28   8  16   INC A
08:CE29   8  16   SEC
08:CE2A   8  16   SBC $0007,Y       ; Subtract horizontal radius. All seven descriptor controls reach this load.
08:CE2D   8  16   STA $29,X
08:CE2F   8  16   JSR $D14E
08:CE32   8  16   BNE $08:CE49
```

## Sources

- `docs/parity/native-code/x2/x2-actor-morgun.md`
- `docs/parity/native-code/x2/x2-event-dispatch.md`
- `docs/parity/native-code/x2/x2-service-08ceb5.md`
- `docs/enemies/native/review/X2-Morgun.md`
- `XSharp.Enemies.X2/Enemies/Functional/Morgun.cs`
- `XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp.Tests/X2MorgunReviewTests.cs`
- `tools/parity/test_x2_morgun_path.py`

## Open questions

- At marker 76 visit one sets program eight, VX -128 and upward VY -512. Visit two moves by (-144,+504) subpixels and selects program nine. The first terrain sweep is visit three. The left contact on 21 corrects X from 2648 to 2649 while retaining fraction 224. The actor waits there through 37 and retreats for ten moves. The two neighboring actors reach ignition requests on 37 and 43. The right turn on 47 persists, the opposite wall stops movement on 61 and the next turn is 87. Both one-pixel camera crossings give this sequence with the player 80 pixels on the approach side and 50 above.
- Compare matched state after the turn at marker 71 on visit 85. With saved bit six, visit 86 sets facing right before selecting acceleration. VX becomes -272 and the sample to the right sees $3B. Clearing just that saved bit leaves VX -304 and walking step zero. The 32-subpixel difference precedes the next floor test. In XSharp 999a448e Morgun.cs:42-54 and 91-149, StartsRight initializes direction and the return reverses it. No saved flags are reapplied there. Marker 70 has the same difference at 82. The four zero-parameter cases keep their turn in both CPU controls.
- At (2649,297), using the same selector nine and speeds on visit two, walking step zero reaches (2648,298). Forcing just step two resolves a left contact and restores integer X 2649. OriginalAnimatedEnemy.MoveOriginal calls physics for both cases with world collision enabled by ContentEnemy. The source also sets program eight on spawn, while the CPU publishes it on visit one. The arithmetic of the first displacements agrees. These are source comparisons and a controlled sweep difference. The first displaced XSharp pixel at the two vents still requires a live run.
- The marker and first action draw use the ordinary passes. Single-body runs then call $00:D211 to retain the integer coordinate history. The marker 76 cluster uses the complete early and small-object passes through both turns. The jump branch controls move the takeoff state near real terrain and supply downward velocity. Selector controls directly choose all fourteen packed rows. Camera, player and random seed are fixed inputs, with no display timing or player input replay.
