# X2 — Two entry points for 32-way aim and three uses of a supplied target

On the X2 USA image $08:DD85 reads four caller-supplied coordinate words. $08:DD6A fills those words from the current slot and player, then branches into the same calculation. The low accumulator byte returns a clockwise code from 0 north to 8 east, 16 south and 24 west. P and D are restored. The linked piece, scanner and Slidame calls use different width combinations and velocity tables. Their common direction calculation matches the wrapping integer operations in NativeAim32.Select.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM, D zero | $0000 | 2 | Source integer X. The direct entry takes it from the caller. The player variant copies it from the current slot. | `08:DD6F`, `08:DD94`, `07:E566`, `01:B0B9`, `03:C59A` |
| Low WRAM, D zero | $0002 | 2 | Source screen Y. This is the minuend for upward-positive displacement. | `08:DD74`, `08:DDA6`, `07:E56B`, `01:B0BE`, `03:C59F` |
| Low WRAM, D zero | $0004 | 2 | Target X, from a linked slot, stored anchor, sampled position or the live player. | `08:DD7A`, `08:DD91`, `07:E573`, `01:B0C3`, `03:C5A4` |
| Low WRAM, D zero | $0006 | 2 | Target screen Y. Higher screen coordinates produce negative upward displacement. | `08:DD80`, `08:DDA9`, `07:E579`, `01:B0C8`, `03:C5A9` |
| Low WRAM, D zero | $0008 | 2 | Horizontal magnitude, then the smaller magnitude multiplied by eight. A diagonal with both positive components $2000 wraps this comparison word to zero and selects heading zero. | `08:DD96`, `08:DD9E`, `08:DDC7`, `08:DDD4`, `08:DDDF` |
| Low WRAM, D zero | $000A | 2 | Vertical magnitude, then the running odd multiple of the larger axis. Its high byte survives in a word return. A target 300 pixels directly above leaves $012C here, so A16 returns $0100 with heading zero. | `08:DDAB`, `08:DDB3`, `08:DDC4`, `08:DDDD`, `08:DDE8`, `08:DDF1` |
| Low WRAM, D zero | $000C | 2 | Twice the larger magnitude modulo 65536. It is zero for an axis magnitude of $8000. | `08:DDD6`, `08:DDD8`, `08:DDD9`, `08:DDE6` |
| ROM bank $06 | $B04F | 64 | Eight groups of eight bytes. Offset bits 5, 4 and 3 encode negative X, negative upward Y and horizontal-major respectively. Only displacements 0 through 4 within each group are used. These 40 cells cover all 32 heading codes. | `08:DDA2`, `08:DDB7`, `08:DDCB`, `08:DDEA`, `08:DDF1` |
| Current slot at D | +$05 | 2 | Integer X, omitting the fractional byte at +$04 when choosing a direction. | `08:DD6D`, `07:E564`, `01:B0B7`, `03:C598` |
| Current slot at D | +$08 | 2 | Integer Y, omitting the fractional byte at +$07. | `08:DD72`, `07:E569`, `01:B0BC`, `03:C59D` |
| Player WRAM | $09DD | 2 | Live integer X read by the alternate entry. Scanner state zero samples the same address separately. | `08:DD77`, `03:C344`, `03:C3A5` |
| Player WRAM | $09E0 | 2 | Live integer Y used by the alternate entry and sampled by the scanner. | `08:DD7D`, `03:C349` |
| Garakuta piece | +$37 | 2 | Absolute owner base in low WRAM. The second load is needed because the heading helper replaces X with its lookup offset. | `07:E56E`, `07:E570`, `07:E576`, `07:E59C` |
| Garakuta piece | +$39 | 1 | Arrival count incremented after integration on a two-axis match. GarakutaPieceMotion.Advance uses this same ordering. | `07:E596`, `07:E5AD`, `07:E5C0`, `07:E5C2` |
| ROM bank $06 | $F2A4 | 128 | Thirty-two signed 8.8 X and upward Y pairs. GarakutaPieceMotion reads both words at the same addresses and negates the upward term for screen movement. Only the eight codes divisible by four match $F324 exactly. | `07:E58A`, `07:E590`, `04:CCAA`, `04:CCB0` |
| Slidame body | +$33 | 2 | Anchor X used for heading, tolerance and the final snap. | `01:B0C1`, `01:B0DA`, `01:AF6D`, `01:AF71` |
| Slidame body | +$35 | 2 | Anchor Y in integer pixels. | `01:B0C6`, `01:B0EA`, `01:AF77`, `01:AF7B` |
| Slidame body | +$38 | 2 | Rounded row word written on admission and again during movement. Its high byte at +$39 is zero here. | `01:AF26`, `01:AF44`, `01:B0D0`, `01:B0D3` |
| ROM bank $06 | $BB59 | 64 | Sixteen velocity pairs. A target two pixels right and eight above gives heading one, row one and signed subpixels (336,580 upward). An aligned target above gives row zero and (0,672 upward), the case represented by Slidame.cs during a rise. | `01:AF47`, `01:AF4B`, `01:AF50` |
| Scanner at D | +$03 | 1 | Even byte offset selecting sample, pursuit, short hold, pause or departure. | `03:C310`, `03:C352`, `03:C382`, `03:C395`, `03:C3A1`, `03:C3B9` |
| Scanner at D | +$34 | 1 | Five movement visits during the short hold followed by fifteen pause visits unless another action intervenes. | `03:C37E`, `03:C38B`, `03:C391`, `03:C39D` |
| Scanner at D | +$38 | 2 | Saved player integer X. The pursuit and short hold share this sample. | `03:C347`, `03:C5A2`, `03:C35D` |
| Scanner at D | +$3A | 2 | Saved player integer Y, used for both direction and the strict 24-pixel arrival test. | `03:C34C`, `03:C5A7`, `03:C36D` |
| Scanner at D | +$3C | 2 | Separate threshold against current player X which may override the next substate. | `03:C3A5`, `03:C3A8`, `03:C3AC` |
| ROM bank $06 | $F324 | 128 | Thirty-two signed X and upward Y pairs. Heading one yields (99,501) subpixels here and (124,496) at $F2A4. The latter table therefore cannot stand in for this one at 24 non-cardinal, non-diagonal codes. | `03:C5B3`, `03:C5B7`, `03:C5BC` |
| Moving slot at D | +$1A | 2 | Signed 8.8 horizontal speed loaded from the consumer's own vector table. | `07:E58E`, `01:AF4E`, `03:C5BA`, `04:CCAE` |
| Moving slot at D | +$1C | 2 | Signed 8.8 upward speed subtracted from the screen Y coordinate by $00:D9AF. | `07:E594`, `01:AF53`, `03:C5BF`, `04:CCB4` |
| Cannon Driver light projectile | +$39 | 2 | Accumulator for heading in 1/256 code units. Its high byte at +$3A is subtracted from the new desired direction before turning. | `04:CC88`, `04:CC90`, `04:CC93`, `04:CC98`, `04:CC9B`, `04:CC9E`, `04:CCA2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:E57D` | `85 DD 08` | encoded | `08:DD85` | `07:E57C` | Owner-target call. M16 X16 at call and return. |
| `01:B0CC` | `85 DD 08` | encoded | `08:DD85` | `01:B0CB` | Anchor-target call. M16 X8 at call and return. |
| `03:C338` | `42 C3` | `03` | `03:C342` | `03:C312` | Sample the player once. |
| `03:C33A` | `55 C3` | `03` | `03:C355` | `03:C312` | Move toward the saved point and test arrival. |
| `03:C33C` | `88 C3` | `03` | `03:C388` | `03:C312` | Continue moving for the short hold. |
| `03:C33E` | `99 C3` | `03` | `03:C399` | `03:C312` | Pause before resampling. |
| `03:C340` | `BC C3` | `03` | `03:C3BC` | `03:C312` | Departure preparation. |
| `03:C5AF` | `85 DD 08` | encoded | `08:DD85` | `03:C5AE` | Scanner's saved-target call. M8 X8 on both sides. |
| `04:CC84` | `6A DD 08` | encoded | `08:DD6A` | `04:CC83` | Live-player variant. It branches over the direct entry prologue. |
| `08:DDF2` | `4F B0` | `06` | `06:B04F` | `08:DDF1` | Heading lookup base in gameplay DB $06. |
| `03:C5B8` | `24 F3` | `06` | `06:F324` | `03:C5B7` | Base of the scanner velocity pairs. DB $06 supplies the bank. |
| `03:C5BD` | `26 F3` | `06` | `06:F326` | `03:C5BC` | Second component of each scanner pair. |
| `01:AF4C` | `59 BB` | `06` | `06:BB59` | `01:AF4B` | Base of the rounded anchor velocity rows in DB $06. |
| `01:AF51` | `5B BB` | `06` | `06:BB5B` | `01:AF50` | Second word of each anchor row. |
| `07:E58B` | `A4 F2 06` | encoded | `06:F2A4` | `07:E58A` | Long horizontal velocity base for the owner-directed shot. |
| `07:E591` | `A6 F2 06` | encoded | `06:F2A6` | `07:E590` | Long upward velocity base for the owner-directed shot. |
| `04:CCAB` | `A4 F2 06` | encoded | `06:F2A4` | `04:CCAA` | Long horizontal base selected after a limited turn. |
| `04:CCB1` | `A6 F2 06` | encoded | `06:F2A6` | `04:CCB0` | Long upward base selected after a limited turn. |
| `07:E597` | `AF D9 00` | encoded | `00:D9AF` | `07:E596` | Integrate with the original status restored by the motion service. |
| `07:E5C5` | `52 D7 08` | encoded | `08:D752` | `07:E5C4` | The Y path enters M8 X16. The horizontal rejection arrives M16 X16. The long call has the same length on both paths. |
| `01:AF24` | `B5 B0` | `01` | `01:B0B5` | `01:AF23` | This call enters the local helper with A already wide. |
| `01:AF2D` | `90 C6 08` | encoded | `08:C690` | `01:AF2C` | Start the motion sequence. |
| `01:AF3B` | `73 C6 08` | encoded | `08:C673` | `01:AF3A` | Step the control timer on both branch outcomes. |
| `01:AF3F` | `1B B0` | `01` | `01:B01B` | `01:AF3E` | Continue outside the direction selection. |
| `01:AF42` | `B5 B0` | `01` | `01:B0B5` | `01:AF41` | The local helper widens A and leaves it wide. |
| `01:AF5C` | `AF D9 00` | encoded | `00:D9AF` | `01:AF5B` | Integrate the chosen velocity. |
| `01:AF60` | `73 C6 08` | encoded | `08:C673` | `01:AF5F` | Advance control. |
| `01:AF64` | `D5 B0` | `01` | `01:B0D5` | `01:AF63` | Test the post-movement integer distances. |
| `01:AF69` | `1B B0` | `01` | `01:B01B` | `01:AF68` | Otherwise continue without snapping. |
| `01:AF84` | `1B B0` | `01` | `01:B01B` | `01:AF83` | Continue to the common body path. |
| `03:C327` | `65 D8 08` | encoded | `08:D865` | `03:C326` | Query overlap with the player slot in X16. |
| `03:C335` | `59 D8 00` | encoded | `00:D859` | `03:C334` | Present after dispatch. |
| `03:C356` | `96 C5` | `03` | `03:C596` | `03:C355` | The helper returns byte registers. |
| `03:C389` | `96 C5` | `03` | `03:C596` | `03:C388` | Recompute heading from the new source without reading a fresh player position. |
| `03:C39A` | `73 C6 08` | encoded | `08:C673` | `03:C399` | Advance control while paused. |
| `03:C3B4` | `90 C6 08` | encoded | `08:C690` | `03:C3B3` | Initialize the departure sequence. |
| `03:C5C4` | `AF D9 00` | encoded | `00:D9AF` | `03:C5C3` | Integrate first. |
| `03:C5C8` | `73 C6 08` | encoded | `08:C673` | `03:C5C7` | Advance control afterward. |
| `04:CC7E` | `13 D8 00` | encoded | `00:D813` | `04:CC7D` | The proximity helper returns byte A and carry. |
| `04:CCB9` | `AF D9 00` | encoded | `00:D9AF` | `04:CCB8` | Integrate the limited turn. CannonDriverLightMotion.Advance uses the same bit test and step. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:DD6A

Player-target variant, shown for the M8 X8 caller at $04:CC83.

```asm
; Source    M   X   Instruction       Interpretation
08:DD6A   8   8   PHP               ; Save the caller flags before widening A.
08:DD6B   8   8   REP #$20
08:DD6D  16   8   LDA $05           ; Read integer X using the current actor direct page.
08:DD6F  16   8   STA $0000         ; Store the source in absolute low WRAM.
08:DD72  16   8   LDA $08
08:DD74  16   8   STA $0002         ; Store source Y.
08:DD77  16   8   LDA $09DD
08:DD7A  16   8   STA $0004         ; Copy player integer X.
08:DD7D  16   8   LDA $09E0
08:DD80  16   8   STA $0006         ; Copy player integer Y.
08:DD83  16   8   BRA $08:DD88      ; Join at $DD88 after the second entry's PHP and REP. There is exactly one status byte to pop.
```

### 08:DD85

Direct scratch-input entry, shown with the scanner's byte registers.

```asm
; Source    M   X   Instruction       Interpretation
08:DD85   8   8   PHP               ; Save P. Other verified calls enter M16 X8 or M16 X16 with the same opcode boundaries.
08:DD86   8   8   REP #$20          ; Force word A without changing the incoming index width.
```

### 08:DD88

Normalize the register widths, then obtain signed horizontal displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:DD88  16   8   SEP #$10          ; Force byte indices, truncating any incoming high halves. All paths now use M16 X8.
08:DD8A  16   8   PHD               ; Save the slot direct page.
08:DD8B  16   8   LDA #$0000
08:DD8E  16   8   TCD               ; Set D to zero for the shared scratch words.
08:DD8F  16   8   LDX #$00          ; Clear the lookup offset.
08:DD91  16   8   LDA $04
08:DD93  16   8   SEC
08:DD94  16   8   SBC $00           ; Form target X minus source X after setting carry.
08:DD96  16   8   STA $08           ; Keep the wrapped difference.
08:DD98  16   8   BPL $08:DDA6      ; Branch on its high bit. Overflow does not correct the sign.
08:DD9A  16   8   EOR #$FFFF
08:DD9D  16   8   INC A             ; Negate modulo 65536.
08:DD9E  16   8   STA $08           ; Save horizontal magnitude, including $8000 unchanged.
08:DDA0  16   8   TXA
08:DDA1  16   8   CLC
08:DDA2  16   8   ADC #$0020        ; Add $20 to X for leftward displacement.
08:DDA5  16   8   TAX
```

### 08:DDA6

Use upward-positive Y for the vertical sign.

```asm
; Source    M   X   Instruction       Interpretation
08:DDA6  16   8   LDA $02
08:DDA8  16   8   SEC
08:DDA9  16   8   SBC $06           ; Subtract target screen Y from source screen Y.
08:DDAB  16   8   STA $0A           ; Store the word difference.
08:DDAD  16   8   BPL $08:DDBB      ; Nonnegative keeps the current index.
08:DDAF  16   8   EOR #$FFFF
08:DDB2  16   8   INC A             ; Negate a downward difference.
08:DDB3  16   8   STA $0A           ; Save its magnitude.
08:DDB5  16   8   TXA
08:DDB6  16   8   CLC
08:DDB7  16   8   ADC #$0010        ; Add $10 to the lookup index for downward movement.
08:DDBA  16   8   TAX
```

### 08:DDBB

Order unsigned magnitudes for the slope comparison.

```asm
; Source    M   X   Instruction       Interpretation
08:DDBB  16   8   LDA $0A
08:DDBD  16   8   CMP $08           ; Compare vertical against horizontal magnitude.
08:DDBF  16   8   BCS $08:DDCF      ; Equal magnitudes stay in the vertical-major group. Coincident points leave both words zero.
08:DDC1  16   8   PHA               ; Preserve the smaller Y word.
08:DDC2  16   8   LDA $08
08:DDC4  16   8   STA $0A           ; Move the larger X word to +$0A.
08:DDC6  16   8   PLA
08:DDC7  16   8   STA $08           ; Move Y to +$08.
08:DDC9  16   8   TXA
08:DDCA  16   8   CLC
08:DDCB  16   8   ADC #$0008        ; Add eight for a strictly larger horizontal component.
08:DDCE  16   8   TAX
```

### 08:DDCF

Prepare the ratio thresholds with word wrapping.

```asm
; Source    M   X   Instruction       Interpretation
08:DDCF  16   8   LDA $08
08:DDD1  16   8   ASL A
08:DDD2  16   8   ASL A
08:DDD3  16   8   ASL A             ; Three shifts multiply the smaller magnitude by eight modulo 65536.
08:DDD4  16   8   STA $08           ; Store this fixed comparison value.
08:DDD6  16   8   LDA $0A
08:DDD8  16   8   ASL A             ; Double the larger magnitude modulo 65536.
08:DDD9  16   8   STA $0C           ; Save the step between odd multiples.
08:DDDB  16   8   LDY #$04          ; Allow at most four index increments.
```

### 08:DDDD

Stop on equality or when all four thresholds have been passed.

```asm
; Source    M   X   Instruction       Interpretation
08:DDDD  16   8   LDA $0A           ; Reload the running major word.
08:DDDF  16   8   CMP $08           ; Compare as unsigned words with eight times the minor axis.
08:DDE1  16   8   BCS $08:DDEE      ; The first greater or equal threshold wins. Without wrap the ties at 1/8, 3/8, 5/8 and 7/8 stay in the earlier bin.
08:DDE3  16   8   LDA $0A
08:DDE5  16   8   CLC
08:DDE6  16   8   ADC $0C           ; Add the fixed doubled magnitude with carry cleared.
08:DDE8  16   8   STA $0A           ; Save the new word modulo 65536.
08:DDEA  16   8   INX               ; Move to the next cell in the same group.
08:DDEB  16   8   DEY
08:DDEC  16   8   BNE $08:DDDD      ; Four failed comparisons still leave the last addition in +$0A. There is no fifth test.
```

### 08:DDEE

Restore D and read one heading byte through DB $06.

```asm
; Source    M   X   Instruction       Interpretation
08:DDEE  16   8   PLD               ; Recover the caller's direct page. This changes N and Z transiently.
08:DDEF  16   8   SEP #$20          ; Switch to byte A with the high byte of the running major still held in B.
08:DDF1   8   8   LDA $B04F,X       ; Load only A low. X is the lookup offset. Y is four minus the number of increments.
08:DDF4   8   8   PLP               ; Restore the original flags, including carry, zero, M and X. No comparison result is returned in P.
```

### 08:DDF5

Long return after restoring P.

```asm
; Source    M   X   Instruction       Interpretation
08:DDF5   8   8   RTL               ; The shown scanner uses M8 X8. Slidame resumes M16 X8 and the linked piece resumes M16 X16. X and Y retain the helper's values.
```

### 07:E562

Garakuta linked piece builds an explicit target with word registers.

```asm
; Source    M   X   Instruction       Interpretation
07:E562   8   8   REP #$30          ; Widen accumulator and indices.
07:E564  16  16   LDA $05
07:E566  16  16   STA $0000         ; Write piece X.
07:E569  16  16   LDA $08
07:E56B  16  16   STA $0002         ; Write piece Y.
07:E56E  16  16   LDX $37           ; Read the owner address with X16.
07:E570  16  16   LDA $0005,X
07:E573  16  16   STA $0004         ; Take integer X from the owner slot.
07:E576  16  16   LDA $0008,X
07:E579  16  16   STA $0006         ; Take integer Y from that same slot.
07:E57C  16  16   JSL $08DD85       ; Enter the scratch variant M16 X16. The original pointer in X is lost.
```

### 07:E580

Convert the low five bits into a four-byte velocity offset.

```asm
; Source    M   X   Instruction       Interpretation
07:E580  16  16   REP #$20
07:E582  16  16   SEP #$10          ; Restore byte indices explicitly.
07:E584  16   8   AND #$001F        ; Discard the high accumulator byte and retain the 32-way heading.
07:E587  16   8   ASL A
07:E588  16   8   ASL A             ; Multiply by four.
07:E589  16   8   TAX
07:E58A  16   8   LDA $06F2A4,X     ; Read signed X from a long address independent of DB.
07:E58E  16   8   STA $1A
07:E590  16   8   LDA $06F2A6,X     ; Read signed upward velocity from the second word.
07:E594  16   8   STA $1C
07:E596  16   8   JSL $00D9AF       ; Integrate with the original status restored by the motion service.
```

### 07:E59A

Reacquire the linked target after motion.

```asm
; Source    M   X   Instruction       Interpretation
07:E59A  16   8   REP #$30
07:E59C  16  16   LDX $37           ; Reload the owner base in wide X.
07:E59E  16  16   LDA $0005,X
07:E5A1  16  16   SEC
07:E5A2  16  16   SBC $05
07:E5A4  16  16   BPL $07:E5AA      ; Compute absolute integer X difference by word negation when needed.
07:E5A6  16  16   EOR #$FFFF
07:E5A9  16  16   INC A
07:E5AA  16  16   CMP #$0002
07:E5AD  16  16   BCS $07:E5C4      ; Two or more skips the Y check and the later SEP.
07:E5AF  16  16   LDA $0008,X
07:E5B2  16  16   SEC
07:E5B3  16  16   SBC $08
07:E5B5  16  16   BPL $07:E5BB      ; Use the same signed magnitude rule for Y.
07:E5B7  16  16   EOR #$FFFF
07:E5BA  16  16   INC A
07:E5BB  16  16   CMP #$0002
07:E5BE  16  16   SEP #$20          ; Narrow A while preserving carry from the Y comparison.
07:E5C0   8  16   BCS $07:E5C4      ; Reject a Y magnitude of two or more.
07:E5C2   8  16   INC $39           ; Increment the arrival byte only if both post-motion distances are below two.
```

### 07:E5C4

Reconverge at the contact call.

```asm
; Source    M   X   Instruction       Interpretation
07:E5C4   8  16   JSL $08D752       ; The Y path enters M8 X16. The horizontal rejection arrives M16 X16. The long call has the same length on both paths.
```

### 01:AEFA

Slidame measures player proximity before choosing its anchor direction.

```asm
; Source    M   X   Instruction       Interpretation
01:AEFA   8   8   REP #$20          ; Widen only A.
01:AEFC  16   8   LDA $09DD
01:AEFF  16   8   SEC
01:AF00  16   8   SBC $05
01:AF02  16   8   BPL $01:AF08      ; Negate a negative horizontal difference.
01:AF04  16   8   EOR #$FFFF
01:AF07  16   8   INC A
01:AF08  16   8   CMP #$0060
01:AF0B  16   8   BCS $01:AF38      ; Reject distances of 96 or more.
01:AF0D  16   8   LDA $09E0
01:AF10  16   8   SEC
01:AF11  16   8   SBC $08
01:AF13  16   8   BPL $01:AF19      ; Take the vertical magnitude.
01:AF15  16   8   EOR #$FFFF
01:AF18  16   8   INC A
01:AF19  16   8   CMP #$0040
01:AF1C  16   8   BCS $01:AF38      ; Reject distances of 64 or more.
01:AF1E  16   8   LDA #$0001
01:AF21  16   8   STA $37           ; Store the initial word spanning +$37 and +$38.
01:AF23  16   8   JSR $B0B5         ; This call enters the local helper with A already wide.
01:AF26  16   8   STA $38           ; Store the returned word at +$38.
01:AF28  16   8   SEP #$20
01:AF2A   8   8   LDA #$02
01:AF2C   8   8   JSL $08C690       ; Start the motion sequence.
01:AF30   8   8   LDA #$4F
01:AF32   8   8   STA $20
01:AF34   8   8   LDA #$04
01:AF36   8   8   STA $01           ; Select the approach phase.
01:AF38   8   8   SEP #$20
01:AF3A   8   8   JSL $08C673       ; Step the control timer on both branch outcomes.
01:AF3E   8   8   JMP $B01B         ; Continue outside the direction selection.
```

### 01:B0B5

Slidame selects a saved anchor and rounds the code to 16 rows.

```asm
; Source    M   X   Instruction       Interpretation
01:B0B5   8   8   REP #$20          ; The movement caller enters M8 X8. $01:AF23 enters M16 X8. REP makes the payload identical.
01:B0B7  16   8   LDA $05
01:B0B9  16   8   STA $0000         ; Store body X.
01:B0BC  16   8   LDA $08
01:B0BE  16   8   STA $0002         ; Store body Y.
01:B0C1  16   8   LDA $33
01:B0C3  16   8   STA $0004         ; Target the saved anchor X.
01:B0C6  16   8   LDA $35
01:B0C8  16   8   STA $0006         ; Target the saved anchor Y.
01:B0CB  16   8   JSL $08DD85       ; The direct service restores M16 X8.
01:B0CF  16   8   INC A             ; Increment the entire word.
01:B0D0  16   8   AND #$001F        ; Keep five bits so heading 31 wraps to zero.
01:B0D3  16   8   LSR A             ; Divide by two, producing 0..15. Carry now reflects the discarded bit.
01:B0D4  16   8   RTS               ; Return M16 X8 to either caller.
```

### 01:AF41

Recompute direction during each movement visit.

```asm
; Source    M   X   Instruction       Interpretation
01:AF41   8   8   JSR $B0B5         ; The local helper widens A and leaves it wide.
```

### 01:AF44

Apply the rounded direction then check for arrival.

```asm
; Source    M   X   Instruction       Interpretation
01:AF44  16   8   STA $38           ; Store the rounded row as a word.
01:AF46  16   8   ASL A
01:AF47  16   8   ASL A             ; Multiply by four.
01:AF48  16   8   TAX
01:AF49  16   8   REP #$20
01:AF4B  16   8   LDA $BB59,X       ; Read signed X from $06:BB59.
01:AF4E  16   8   STA $1A
01:AF50  16   8   LDA $BB5B,X       ; Read upward Y from $06:BB5B.
01:AF53  16   8   STA $1C
01:AF55  16   8   SEP #$20
01:AF57   8   8   LDA #$1E
01:AF59   8   8   STA $37           ; Refresh the byte at +$37.
01:AF5B   8   8   JSL $00D9AF       ; Integrate the chosen velocity.
01:AF5F   8   8   JSL $08C673       ; Advance control.
01:AF63   8   8   JSR $B0D5         ; Test the post-movement integer distances.
01:AF66   8   8   BEQ $01:AF6B      ; Z set means both are below four.
01:AF68   8   8   JMP $B01B         ; Otherwise continue without snapping.
```

### 01:B0D5

The anchor check returns a new zero flag independently of the heading helper.

```asm
; Source    M   X   Instruction       Interpretation
01:B0D5   8   8   REP #$20
01:B0D7  16   8   LDA $05
01:B0D9  16   8   SEC
01:B0DA  16   8   SBC $33
01:B0DC  16   8   BPL $01:B0E2      ; Negate if the new X is left of the target.
01:B0DE  16   8   EOR #$FFFF
01:B0E1  16   8   INC A
01:B0E2  16   8   AND #$FFFC        ; Suppress the two low bits.
01:B0E5  16   8   BNE $01:B0F5      ; Return Z clear if the magnitude is at least four.
01:B0E7  16   8   LDA $08
01:B0E9  16   8   SEC
01:B0EA  16   8   SBC $35
01:B0EC  16   8   BPL $01:B0F2      ; Repeat for Y.
01:B0EE  16   8   EOR #$FFFF
01:B0F1  16   8   INC A
01:B0F2  16   8   AND #$FFFC        ; Both axes below four leave Z set.
01:B0F5  16   8   SEP #$20          ; Narrow A while preserving the test result.
01:B0F7   8   8   RTS
```

### 01:AF6B

Snap after a two-axis match.

```asm
; Source    M   X   Instruction       Interpretation
01:AF6B   8   8   STZ $04           ; Clear the horizontal fraction.
01:AF6D   8   8   LDA $33
01:AF6F   8   8   STA $05
01:AF71   8   8   LDA $34
01:AF73   8   8   STA $06           ; Finish copying integer X.
01:AF75   8   8   STZ $07           ; Clear the vertical fraction.
01:AF77   8   8   LDA $35
01:AF79   8   8   STA $08
01:AF7B   8   8   LDA $36
01:AF7D   8   8   STA $09           ; Finish copying integer Y.
01:AF7F   8   8   LDA #$06
01:AF81   8   8   STA $01           ; Enter the anchored phase.
01:AF83   8   8   JMP $B01B         ; Continue to the common body path.
```

### 03:C310

Scanner actor $3D selects the sampling, chase or follow-up substate.

```asm
; Source    M   X   Instruction       Interpretation
03:C310   8   8   LDX $03           ; Use the even substate byte as a word offset.
03:C312   8   8   JSR ($C338,X)     ; The first three handlers below sample or consume the saved target.
03:C315   8   8   LDA $1F1D
03:C318   8   8   BNE $03:C334      ; A global gate bypasses contact.
03:C31A   8   8   LDA $09FF
03:C31D   8   8   AND #$7F
03:C31F   8   8   BEQ $03:C334      ; Ignore an inactive player.
03:C321   8   8   REP #$10
03:C323   8  16   LDX #$09D8
03:C326   8  16   JSL $08D865       ; Query overlap with the player slot in X16.
03:C32A   8  16   SEP #$10
03:C32C   8   8   BCC $03:C334      ; Carry clear preserves the previous action.
03:C32E   8   8   LDA #$06
03:C330   8   8   STA $02           ; Select capture on overlap.
03:C332   8   8   STZ $03           ; Reset its substate.
03:C334   8   8   JML $00D859       ; Present after dispatch.
```

### 03:C342

Capture integer player coordinates with a word accumulator.

```asm
; Source    M   X   Instruction       Interpretation
03:C342   8   8   REP #$20
03:C344  16   8   LDA $09DD
03:C347  16   8   STA $38           ; Save X.
03:C349  16   8   LDA $09E0
03:C34C  16   8   STA $3A           ; Save Y.
03:C34E  16   8   SEP #$20          ; Revert to byte A.
03:C350   8   8   LDA #$02
03:C352   8   8   STA $03           ; Select chase substate two.
03:C354   8   8   RTS
```

### 03:C355

Chase compares against the saved point after integration.

```asm
; Source    M   X   Instruction       Interpretation
03:C355   8   8   JSR $C596         ; The helper returns byte registers.
03:C358   8   8   REP #$20
03:C35A  16   8   LDA $05
03:C35C  16   8   SEC
03:C35D  16   8   SBC $38
03:C35F  16   8   BPL $03:C365      ; Negate negative X displacement.
03:C361  16   8   EOR #$FFFF
03:C364  16   8   INC A
03:C365  16   8   CMP #$0018
03:C368  16   8   BCS $03:C384      ; Reject integer X magnitudes of 24 or more.
03:C36A  16   8   LDA $08
03:C36C  16   8   SEC
03:C36D  16   8   SBC $3A
03:C36F  16   8   BPL $03:C375      ; Repeat for Y.
03:C371  16   8   EOR #$FFFF
03:C374  16   8   INC A
03:C375  16   8   CMP #$0018
03:C378  16   8   BCS $03:C384      ; The same strict bound applies.
03:C37A  16   8   SEP #$20
03:C37C   8   8   LDA #$05
03:C37E   8   8   STA $34           ; Set a five-visit hold.
03:C380   8   8   LDA #$04
03:C382   8   8   STA $03           ; Enter substate four.
03:C384   8   8   SEP #$20          ; Normalize A for the shared exit.
03:C386   8   8   BRA $03:C3A3      ; Test the live player threshold separately.
```

### 03:C388

Keep the same target during the short hold.

```asm
; Source    M   X   Instruction       Interpretation
03:C388   8   8   JSR $C596         ; Recompute heading from the new source without reading a fresh player position.
03:C38B   8   8   DEC $34
03:C38D   8   8   BNE $03:C397      ; Continue the hold for nonzero remaining visits.
03:C38F   8   8   LDA #$0F
03:C391   8   8   STA $34           ; Load fifteen for the pause.
03:C393   8   8   LDA #$06
03:C395   8   8   STA $03           ; Enter substate six.
03:C397   8   8   BRA $03:C3A3      ; Rejoin the threshold check.
```

### 03:C399

Deferred resampling and separate live-player threshold.

```asm
; Source    M   X   Instruction       Interpretation
03:C399   8   8   JSL $08C673       ; Advance control while paused.
03:C39D   8   8   DEC $34
03:C39F   8   8   BNE $03:C3A3      ; Continue while the timer is nonzero.
03:C3A1   8   8   STZ $03           ; Permit a new sample on the next dispatch.
03:C3A3   8   8   REP #$20
03:C3A5  16   8   LDA $09DD
03:C3A8  16   8   CMP $3C           ; Compare live player X with +$3C independently of the movement target.
03:C3AA  16   8   SEP #$20
03:C3AC   8   8   BCC $03:C3BB      ; Lower values leave the chosen substate intact.
03:C3AE   8   8   LDA $33
03:C3B0   8   8   CLC
03:C3B1   8   8   ADC #$13
03:C3B3   8   8   JSL $08C690       ; Initialize the departure sequence.
03:C3B7   8   8   LDA #$08
03:C3B9   8   8   STA $03           ; Override the substate with eight.
03:C3BB   8   8   RTS
```

### 03:C596

Prepare a direct aim query with byte registers at the call site.

```asm
; Source    M   X   Instruction       Interpretation
03:C596   8   8   REP #$20          ; Widen A only for the four integer words.
03:C598  16   8   LDA $05
03:C59A  16   8   STA $0000         ; Current X.
03:C59D  16   8   LDA $08
03:C59F  16   8   STA $0002         ; Current Y.
03:C5A2  16   8   LDA $38
03:C5A4  16   8   STA $0004         ; Copy previously sampled player X.
03:C5A7  16   8   LDA $3A
03:C5A9  16   8   STA $0006         ; Copy previously sampled player Y.
03:C5AC  16   8   SEP #$20          ; Narrow A before the JSL.
03:C5AE   8   8   JSL $08DD85       ; Enter M8 X8. The trailing JSL byte selects bank $08.
```

### 03:C5B2

Use the byte heading directly.

```asm
; Source    M   X   Instruction       Interpretation
03:C5B2   8   8   ASL A
03:C5B3   8   8   ASL A             ; Twice-shifted heading fits the byte range $00..$7C.
03:C5B4   8   8   TAX
03:C5B5   8   8   REP #$20          ; Widen A after constructing the byte index.
03:C5B7  16   8   LDA $F324,X       ; Read the horizontal word at $06:F324 plus four times the heading.
03:C5BA  16   8   STA $1A
03:C5BC  16   8   LDA $F326,X       ; Read the upward word two bytes later.
03:C5BF  16   8   STA $1C
03:C5C1  16   8   SEP #$20          ; Restore byte A.
03:C5C3   8   8   JSL $00D9AF       ; Integrate first.
03:C5C7   8   8   JSL $08C673       ; Advance control afterward.
03:C5CB   8   8   RTS               ; Both chase substates resume with byte widths.
```

### 04:CC7D

An adjacent entry supplies a live player target for the Cannon Driver light shot.

```asm
; Source    M   X   Instruction       Interpretation
04:CC7D   8   8   JSL $00D813       ; The proximity helper returns byte A and carry.
04:CC81   8   8   BCS $04:CCD6      ; Offscreen skips aiming.
04:CC83   8   8   JSL $08DD6A       ; Use $08:DD6A to build the four scratch words locally.
04:CC87   8   8   SEC               ; Set carry for subtraction regardless of the preserved incoming flags.
04:CC88   8   8   SBC $3A           ; Subtract the current whole heading.
04:CC8A   8   8   AND #$10          ; Select the sign of the turn from bit four.
04:CC8C   8   8   REP #$20
04:CC8E  16   8   BNE $04:CC98      ; REP preserves Z. A set bit selects subtraction.
04:CC90  16   8   LDA $39
04:CC92  16   8   CLC
04:CC93  16   8   ADC #$0040        ; Otherwise add a quarter code step.
04:CC96  16   8   BRA $04:CC9E      ; Merge at the stored heading.
```

### 04:CC98

Turn by one quarter of a heading unit and select velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:CC98  16   8   LDA $39
04:CC9A  16   8   SEC
04:CC9B  16   8   SBC #$0040        ; Subtract $0040 for the opposite turn.
04:CC9E  16   8   STA $39           ; Store the updated heading with eight fractional bits.
04:CCA0  16   8   SEP #$20
04:CCA2   8   8   XBA               ; Select the high byte using XBA.
04:CCA3   8   8   AND #$1F          ; Retain five bits.
04:CCA5   8   8   ASL A
04:CCA6   8   8   ASL A             ; Multiply the current heading by four.
04:CCA7   8   8   TAX
04:CCA8   8   8   REP #$20
04:CCAA  16   8   LDA $06F2A4,X     ; Use the same long X table as the Garakuta piece.
04:CCAE  16   8   STA $1A
04:CCB0  16   8   LDA $06F2A6,X     ; Use its upward Y word.
04:CCB4  16   8   STA $1C
04:CCB6  16   8   SEP #$20
04:CCB8   8   8   JSL $00D9AF       ; Integrate the limited turn. CannonDriverLightMotion.Advance uses the same bit test and step.
```

### 04:CCD6

Offscreen branch of the live-target caller.

```asm
; Source    M   X   Instruction       Interpretation
04:CCD6   8   8   LDA #$04
04:CCD8   8   8   STA $02           ; Set substate four.
04:CCDA   8   8   LDA #$04
04:CCDC   8   8   STA $01           ; Set primary state four.
04:CCDE   8   8   RTL               ; Return without a new heading.
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-actor-garakuta-robot.md`
- `docs/parity/native-code/x2/x2-actor-slidame.md`
- `docs/parity/native-code/x2/x2-actor-cannon-driver.md`
- `docs/parity/native-code/x2/x2-actor-disk-boy08.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `XSharpShared/Engine/Enemies/Native/NativeAim32.cs`
- `XSharp.Tests/NativeAim32Tests.cs`
- `XSharp.Enemies.X2/Enemies/Functional/GarakutaPieceMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/Slidame.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverLightMotion.cs`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- The comparisons use local code, ROM words and integer arithmetic. No live trace, test execution or host build was performed. NativeAim32Tests supplies an X1 lookup callback. The heading bytes used for this X2 comparison were checked separately at $06:B04F.
- Slidame.cs rises vertically at 672 subpixels per visit and tests only vertical arrival. The native controller recomputes both axes. Its documented placements have matching anchor X, so the off-axis difference below does not establish a discrepancy during an ordinary encounter.
- The direct entry assumes binary arithmetic and the engine's usual data bank $06. The supplied sites and one player-target consumer are covered. Other player-target callers and the downstream contact routine's full width-dependent behavior are outside the scope.
