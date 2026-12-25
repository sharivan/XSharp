# X1 — Foreground camera follow, player clipping and four delayed scroll limits

Static review of X1 SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. At $80:DDF1 the foreground controller selects a phase, applies optional pulses, updates effective bounds and publishes the scroll. Phase 2 follows the integer player coordinates outside configurable screen bands, limits each displacement to eight pixels by default, then clips against the old effective rectangle. Limit changes use an independent two-pixel step plus directional player movement when opening away from focus. The carry from the focus subtraction narrows the ordinary immediate-release interval to offsets -2 through 0. Camera.cs models this interval for pinned horizontal releases. The addresses below belong to this specific image and differ from some source comments.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Foreground camera DP $1E48 | +$00 | 1 | Nonzero enables the additional foreground call before publication. | `80:DE15` |
| Foreground camera DP $1E48 | +$01 | 1 | Unscaled even byte offset into the phase table. Observed entries are 0 for setup, 2 for follow and 4 for an immediate return. | `80:DDF9`, `80:DE53` |
| Foreground camera DP $1E48 | +$05 | 2 | World X of the left edge in whole pixels at $1E4D. Used first as a tentative target, then a bounded origin and finally a pulsed origin. | `80:DE56`, `80:DECF`, `80:DEA4`, `80:E0FA`, `80:E11E`, `80:E190`, `80:DE1C` |
| Foreground camera DP $1E48 | +$08 | 2 | World Y of the top edge in whole pixels at $1E50. A positive pulse can be carried into the next follow. | `80:DE5A`, `80:DEEE`, `80:DE85`, `80:E13A`, `80:E166`, `80:E1C1`, `80:DE21` |
| Foreground camera DP $1E48 | +$0A | 2 | Step for moving effective limits toward requests. Defaults to 2 pixels per update. | `80:DE4A`, `80:E1D8`, `80:E218`, `80:E258`, `80:E29B` |
| Foreground camera DP $1E48 | +$0C | 2 | Positive per-axis cap on the change in tentative scroll, initially 8 pixels. World clipping and pulses execute later. | `80:DE4F`, `80:DE5E`, `80:DE7C`, `80:DE9B` |
| Foreground camera DP $1E48 | +$0E | 2 | Effective minimum origin X at $1E56. | `80:E118`, `80:E209` |
| Foreground camera DP $1E48 | +$10 | 2 | Effective maximum origin X at $1E58. | `80:E0F4`, `80:E249` |
| Foreground camera DP $1E48 | +$12 | 2 | Effective minimum origin Y at $1E5A. | `80:E160`, `80:E28C` |
| Foreground camera DP $1E48 | +$14 | 2 | Effective maximum origin Y at $1E5C. | `80:E134`, `80:E2CF` |
| Foreground camera DP $1E48 | +$16 | 2 | Requested minimum X at $1E5E. | `80:DE3D`, `80:E1CB`, `80:E207` |
| Foreground camera DP $1E48 | +$18 | 2 | Requested maximum X at $1E60. | `80:DE39`, `80:E20B`, `80:E247` |
| Foreground camera DP $1E48 | +$1A | 2 | Negative scroll cap, recomputed each normal update. | `80:DE64`, `80:DE88`, `80:DEA7` |
| Foreground camera DP $1E48 | +$20 | 2 | Requested minimum Y at $1E68. | `80:DE45`, `80:E24B`, `80:E28A` |
| Foreground camera DP $1E48 | +$22 | 2 | Saved left edge before resolving the current X target. | `80:DE58`, `80:DE97`, `80:DEAE` |
| Foreground camera DP $1E48 | +$24 | 2 | Saved top edge before resolving the current Y target. | `80:DE5C`, `80:DE78`, `80:DE8F` |
| Foreground camera DP $1E48 | +$26 | 2 | Requested maximum Y at $1E6E. | `80:DE41`, `80:E28E`, `80:E2CD` |
| Foreground camera DP $1E48 | +$28 | 2 | Top focus threshold in screen pixels at $1E70. Setup writes 96. | `81:820B`, `80:DED9`, `80:E267` |
| Foreground camera DP $1E48 | +$2A | 2 | Bottom focus threshold at $1E72. Setup writes 128. | `81:8211`, `80:DEE4`, `80:E2AA` |
| Foreground camera DP $1E48 | +$2C | 2 | Left focus threshold at $1E74. Setup writes 128. | `81:8217`, `80:DEBA`, `80:E1E7` |
| Foreground camera DP $1E48 | +$2E | 2 | Right focus threshold at $1E76. Setup writes 128. | `81:821D`, `80:DEC5`, `80:E227` |
| Foreground camera DP $1E48 | +$30 | 1 | Pulse enables at $1E78. Bit 0 controls X and bit 1 controls Y. The dispatcher reads a word but tests only these two low bits. | `80:DDFE`, `80:DE08`, `80:E195`, `80:E1C6` |
| Foreground camera DP $1E48 | +$31 | 2 | Two byte timers, X then Y. Each decrements before the active pulse is applied. Reaching zero clears the corresponding enable. | `80:E16B`, `80:E19C` |
| Foreground camera DP $1E48 | +$36 | 2 | Two byte reload periods, X then Y. | `80:E179`, `80:E1AA` |
| Foreground camera DP $1E48 | +$38 | 2 | Two byte countdowns, X then Y. Reaching zero toggles the phase sign bit and reloads the relevant period. | `80:E16F`, `80:E17B`, `80:E1A0`, `80:E1AC` |
| Foreground camera DP $1E48 | +$3A | 2 | Two unsigned byte amplitudes, X then Y, measured in pixels. | `80:E181`, `80:E1B2` |
| Foreground camera DP $1E48 | +$3C | 2 | Two phase bytes, X then Y. Bit 7 set suppresses addition for that axis. | `80:E177`, `80:E17D`, `80:E1A8`, `80:E1AE` |
| Low WRAM | $0BAD | 2 | Integer player X used for follow and corrected on horizontal overflow. These stores leave the adjacent fraction byte untouched. | `80:DEB3`, `80:E115`, `80:E131`, `80:E231` |
| Low WRAM | $0BB0 | 2 | Integer player Y used for vertical follow and the fall threshold. | `80:DED2`, `80:E143`, `80:E2B7` |
| Low WRAM | $0BCA | 2 | Reference X subtracted from current player X to obtain signed horizontal displacement. | `80:E1F5`, `80:E235` |
| Low WRAM | $0BCC | 2 | Reference Y subtracted from current player Y to obtain signed vertical displacement. | `80:E278`, `80:E2BB` |
| Low WRAM | $0BCE | 1 | Damage amount byte set to 127 for the fall path. | `80:E159` |
| Low WRAM | $0BCF | 1 | Health byte. The fall gate tests only the low seven bits of the accumulator word. | `80:E14F`, `80:E152` |
| Low WRAM | $00B4 | 4 | Published foreground scroll words, X followed by Y. The consumer and display timing are independent questions. | `80:DE1E`, `80:DE23` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DE29` | `2F DE` | `80` | `80:DE2F` | `80:DDFB` | Phase offset 0 initializes the camera record. The table stride is two bytes in the current program bank. |
| `80:DE2B` | `56 DE` | `80` | `80:DE56` | `80:DDFB` | Phase offset 2 selects normal follow. Setup writes this offset directly. |
| `80:DE2D` | `55 DE` | `80` | `80:DE55` | `80:DDFB` | Phase offset 4 selects the shared RTS at the end of setup. |
| `80:DE06` | `69 E1` | `80` | `80:E169` | `80:DE05` | Apply the enabled X pulse after phase dispatch. |
| `80:DE10` | `9A E1` | `80` | `80:E19A` | `80:DE0F` | Apply the enabled Y pulse after phase dispatch. |
| `80:DE13` | `CB E1` | `80` | `80:E1CB` | `80:DE12` | Advance the four scroll limits after pulse processing. |
| `80:DE1A` | `E6 B5` | `80` | `80:B5E6` | `80:DE19` | Optional processing guarded by camera byte zero. |
| `80:DE67` | `D2 DE` | `80` | `80:DED2` | `80:DE66` | Vertical focus calculation. |
| `80:DE6A` | `B3 DE` | `80` | `80:DEB3` | `80:DE69` | Horizontal focus calculation. |
| `80:DE6D` | `94 DE` | `80` | `80:DE94` | `80:DE6C` | Horizontal step limiter. |
| `80:DE70` | `75 DE` | `80` | `80:DE75` | `80:DE6F` | Vertical step limiter. |
| `80:DE73` | `F4 E0` | `80` | `80:E0F4` | `80:DE72` | Tail jump into world limits. The common return uses the phase call's return address. |
| `80:E15D` | `2A 9F 84` | encoded | `84:9F2A` | `80:E15C` | Long call to the player damage routine after the off-screen test. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8208

Player-side setup of the four screen-space thresholds. The preceding REP #$20 at $81:81EE and the subsequent SEP #$20 frame word stores. Index width does not affect these eight instructions.

```asm
; Source    M   X   Instruction       Interpretation
81:8208  16   8   LDA #$0060
81:820B  16   8   STA $1E70         ; Set the upper Y follow threshold to 96 pixels.
81:820E  16   8   LDA #$0080
81:8211  16   8   STA $1E72         ; Set the lower Y threshold to 128 pixels.
81:8214  16   8   LDA #$0080
81:8217  16   8   STA $1E74         ; Set the left X threshold to 128 pixels.
81:821A  16   8   LDA #$0080
81:821D  16   8   STA $1E76         ; Set the right X threshold to the same value, giving a single horizontal focus point.
```

### 80:DDF1

Foreground camera entry. PHP and PHD protect the caller. REP forces 16-bit calculations. The phase initializer consumes a single-byte index immediate, establishing 8-bit indexes for this path.

```asm
; Source    M   X   Instruction       Interpretation
80:DDF1   8   8   PHP
80:DDF2   8   8   PHD
80:DDF3   8   8   REP #$20          ; Use a word accumulator while retaining the incoming index width.
80:DDF5  16   8   LDA #$1E48
80:DDF8  16   8   TCD               ; Direct-page offsets now refer to the record at $1E48.
80:DDF9  16   8   LDX $01           ; Use the phase byte as an unscaled offset.
80:DDFB  16   8   JSR ($DE29,X)     ; Dispatch through three consecutive little-endian words before the first handler. No range check here.
80:DDFE  16   8   LDA $30
80:DE00  16   8   BIT #$0001
80:DE03  16   8   BEQ $80:DE08      ; Skip horizontal pulse when bit 0 is clear.
80:DE05  16   8   JSR $E169         ; Apply horizontal pulse after the phase returns.
80:DE08  16   8   LDA $30
80:DE0A  16   8   BIT #$0002
80:DE0D  16   8   BEQ $80:DE12      ; Skip vertical pulse when bit 1 is clear.
80:DE0F  16   8   JSR $E19A         ; Apply vertical pulse to the clamped Y coordinate.
80:DE12  16   8   JSR $E1CB         ; Advance the four effective limits using the resulting scroll for the next follow.
80:DE15  16   8   LDX $00
80:DE17  16   8   BEQ $80:DE1C      ; A zero control byte bypasses the extra call.
80:DE19  16   8   JSR $B5E6         ; Optional foreground processing precedes publication. Its effects are outside this trace.
80:DE1C  16   8   LDA $05
80:DE1E  16   8   STA $00B4         ; Publish current X at $00B4.
80:DE21  16   8   LDA $08
80:DE23  16   8   STA $00B6         ; Publish current Y at $00B6.
80:DE26  16   8   PLD
80:DE27  16   8   PLP               ; Restore caller widths and flags.
```

### 80:DE28

Return with caller status restored.

```asm
; Source    M   X   Instruction       Interpretation
80:DE28   8   8   RTS               ; RTS does not depend on the restored widths.
```

### 80:DE2F

Phase zero seeds the position history and copies effective limits into the request words.

```asm
; Source    M   X   Instruction       Interpretation
80:DE2F  16   8   LDA $05
80:DE31  16   8   STA $22           ; Snapshot X.
80:DE33  16   8   LDA $08
80:DE35  16   8   STA $24           ; Snapshot Y.
80:DE37  16   8   LDA $10
80:DE39  16   8   STA $18           ; Seed the right request.
80:DE3B  16   8   LDA $0E
80:DE3D  16   8   STA $16           ; Seed the left request.
80:DE3F  16   8   LDA $14
80:DE41  16   8   STA $26           ; Seed the bottom request.
80:DE43  16   8   LDA $12
80:DE45  16   8   STA $20           ; Seed the top request.
80:DE47  16   8   LDA #$0002
80:DE4A  16   8   STA $0A           ; Set the bound convergence step to 2.
80:DE4C  16   8   LDA #$0008
80:DE4F  16   8   STA $0C           ; Set the per-axis follow cap to 8.
80:DE51  16   8   LDX #$02          ; The following STX opcode establishes the end of this one-byte immediate.
80:DE53  16   8   STX $01           ; Select phase 2 on the next call.
```

### 80:DE55

Shared return and phase 4 target.

```asm
; Source    M   X   Instruction       Interpretation
80:DE55  16   8   RTS               ; Phase 4 skips follow. Pulse, bound and publication code still runs in the caller.
```

### 80:DE56

Phase 2 saves the previous scroll, computes targets, then limits displacement before the world bounds test.

```asm
; Source    M   X   Instruction       Interpretation
80:DE56  16   8   LDA $05
80:DE58  16   8   STA $22           ; Store starting X, including any pulse carried from the previous update.
80:DE5A  16   8   LDA $08
80:DE5C  16   8   STA $24           ; Store starting Y.
80:DE5E  16   8   LDA $0C
80:DE60  16   8   EOR #$FFFF
80:DE63  16   8   INC A
80:DE64  16   8   STA $1A           ; Store the two's complement of the positive step cap.
80:DE66  16   8   JSR $DED2         ; Resolve vertical focus.
80:DE69  16   8   JSR $DEB3         ; Resolve horizontal focus.
80:DE6C  16   8   JSR $DE94         ; Limit horizontal displacement.
80:DE6F  16   8   JSR $DE75         ; Limit vertical displacement.
80:DE72  16   8   JMP $E0F4         ; Tail jump to world limits and player clipping. RTS there returns to $80:DDFE.
```

### 80:DE75

Nonnegative Y displacement.

```asm
; Source    M   X   Instruction       Interpretation
80:DE75  16   8   LDA $08
80:DE77  16   8   SEC
80:DE78  16   8   SBC $24
80:DE7A  16   8   BMI $80:DE88      ; Use the negative cap when target Y is above saved Y.
80:DE7C  16   8   CMP $0C
80:DE7E  16   8   BMI $80:DE82      ; Keep smaller positive deltas.
80:DE80  16   8   LDA $0C
80:DE82  16   8   CLC
80:DE83  16   8   ADC $24
80:DE85  16   8   STA $08           ; Commit saved Y plus at most the cap.
80:DE87  16   8   RTS
```

### 80:DE88

Negative Y displacement.

```asm
; Source    M   X   Instruction       Interpretation
80:DE88  16   8   CMP $1A
80:DE8A  16   8   BPL $80:DE8E      ; A delta at least as large as the negative cap survives.
80:DE8C  16   8   LDA $1A
80:DE8E  16   8   CLC
80:DE8F  16   8   ADC $24
80:DE91  16   8   STA $08           ; Reconstruct Y from the saved position and bounded delta.
80:DE93  16   8   RTS
```

### 80:DE94

Nonnegative X displacement.

```asm
; Source    M   X   Instruction       Interpretation
80:DE94  16   8   LDA $05
80:DE96  16   8   SEC
80:DE97  16   8   SBC $22
80:DE99  16   8   BMI $80:DEA7      ; Use the negative cap for leftward motion.
80:DE9B  16   8   CMP $0C
80:DE9D  16   8   BMI $80:DEA1      ; Keep smaller positive deltas.
80:DE9F  16   8   LDA $0C
80:DEA1  16   8   CLC
80:DEA2  16   8   ADC $22
80:DEA4  16   8   STA $05           ; Commit saved X plus at most the cap.
80:DEA6  16   8   RTS
```

### 80:DEA7

Negative X displacement.

```asm
; Source    M   X   Instruction       Interpretation
80:DEA7  16   8   CMP $1A
80:DEA9  16   8   BPL $80:DEAD      ; Retain a delta no more negative than the cap.
80:DEAB  16   8   LDA $1A
80:DEAD  16   8   CLC
80:DEAE  16   8   ADC $22
80:DEB0  16   8   STA $05           ; Reconstruct X from the saved position and bounded delta.
80:DEB2  16   8   RTS
```

### 80:DEB3

Horizontal band test in integer pixels.

```asm
; Source    M   X   Instruction       Interpretation
80:DEB3  16   8   LDA $0BAD         ; Read player X.
80:DEB6  16   8   SEC
80:DEB7  16   8   SBC $05
80:DEB9  16   8   SEC
80:DEBA  16   8   SBC $2C
80:DEBC  16   8   BMI $80:DECC      ; A negative left-edge excess moves the view left.
80:DEBE  16   8   LDA $0BAD
80:DEC1  16   8   SEC
80:DEC2  16   8   SBC $05
80:DEC4  16   8   SEC
80:DEC5  16   8   SBC $2E
80:DEC7  16   8   BEQ $80:DECB      ; Exact equality at the right threshold leaves the view unchanged.
80:DEC9  16   8   BPL $80:DECC      ; A positive right-edge excess moves the view right.
80:DECB  16   8   RTS
```

### 80:DECC

Move the tentative X origin.

```asm
; Source    M   X   Instruction       Interpretation
80:DECC  16   8   CLC
80:DECD  16   8   ADC $05
80:DECF  16   8   STA $05           ; Adding the signed excess makes target X equal player X minus the crossed threshold.
80:DED1  16   8   RTS
```

### 80:DED2

Vertical band test in integer pixels.

```asm
; Source    M   X   Instruction       Interpretation
80:DED2  16   8   LDA $0BB0         ; Read player Y.
80:DED5  16   8   SEC
80:DED6  16   8   SBC $08
80:DED8  16   8   SEC
80:DED9  16   8   SBC $28
80:DEDB  16   8   BMI $80:DEEB      ; Move up for a negative excess over the upper threshold.
80:DEDD  16   8   LDA $0BB0
80:DEE0  16   8   SEC
80:DEE1  16   8   SBC $08
80:DEE3  16   8   SEC
80:DEE4  16   8   SBC $2A
80:DEE6  16   8   BEQ $80:DEEA      ; Equality at the lower threshold is still inside.
80:DEE8  16   8   BPL $80:DEEB      ; Move down for a positive excess over the lower threshold.
80:DEEA  16   8   RTS
```

### 80:DEEB

Move the tentative Y origin.

```asm
; Source    M   X   Instruction       Interpretation
80:DEEB  16   8   CLC
80:DEEC  16   8   ADC $08
80:DEEE  16   8   STA $08           ; Write player Y minus the crossed threshold before the step cap.
80:DEF0  16   8   RTS
```

### 80:E0F4

Right limit and right-side player clipping.

```asm
; Source    M   X   Instruction       Interpretation
80:E0F4  16   8   LDA $10
80:E0F6  16   8   CMP $05
80:E0F8  16   8   BPL $80:E118      ; Skip when maximum X is greater than or equal to the tentative origin. Equality alone does not enter right clipping.
80:E0FA  16   8   STA $05           ; Clamp the foreground origin to maximum X.
80:E0FC  16   8   CLC
80:E0FD  16   8   ADC #$0100
80:E100  16   8   STA $0000         ; Save the exclusive right edge, maximum X plus 256.
80:E103  16   8   LDA $0BAD
80:E106  16   8   CLC
80:E107  16   8   ADC #$0008
80:E10A  16   8   CMP $0000
80:E10D  16   8   BMI $80:E118      ; Skip player clipping when player X plus 8 remains inside.
80:E10F  16   8   LDA $10
80:E111  16   8   CLC
80:E112  16   8   ADC #$00F8
80:E115  16   8   STA $0BAD         ; Write only the integer X word as maximum X plus 248. Fraction and speed are untouched here.
```

### 80:E118

Left limit and left-side player clipping.

```asm
; Source    M   X   Instruction       Interpretation
80:E118  16   8   LDA $0E
80:E11A  16   8   CMP $05
80:E11C  16   8   BMI $80:E134      ; Skip only when the minimum is strictly smaller than the current origin. This path includes equality.
80:E11E  16   8   STA $05           ; Set origin X to minimum X.
80:E120  16   8   LDA $0BAD
80:E123  16   8   SEC
80:E124  16   8   SBC #$0008
80:E127  16   8   CMP $0E
80:E129  16   8   BPL $80:E134      ; Skip the correction when player X minus 8 is at or beyond the minimum.
80:E12B  16   8   LDA $0E
80:E12D  16   8   CLC
80:E12E  16   8   ADC #$0008
80:E131  16   8   STA $0BAD         ; Write only the integer X word as minimum X plus 8.
```

### 80:E134

Bottom scroll clamp and off-screen damage gate.

```asm
; Source    M   X   Instruction       Interpretation
80:E134  16   8   LDA $14
80:E136  16   8   CMP $08
80:E138  16   8   BPL $80:E160      ; If maximum Y is at least the tentative origin, continue with the top limit.
80:E13A  16   8   STA $08           ; Clamp to maximum origin Y.
80:E13C  16   8   CLC
80:E13D  16   8   ADC #$00E0
80:E140  16   8   STA $0000         ; The lower viewport edge is maximum Y plus 224.
80:E143  16   8   LDA $0BB0
80:E146  16   8   CLC
80:E147  16   8   ADC #$FFE0
80:E14A  16   8   CMP $0000
80:E14D  16   8   BMI $80:E168      ; When player Y minus 32 is below that numeric threshold, return directly. The damage threshold is maximum Y plus 256.
80:E14F  16   8   LDA $0BCF
80:E152  16   8   AND #$007F
80:E155  16   8   BEQ $80:E168      ; Return without damage if the low seven health bits are zero.
80:E157  16   8   LDX #$7F
80:E159  16   8   STX $0BCE         ; Supply damage amount $7F as one byte.
80:E15C  16   8   JSL $849F2A       ; The damage helper saves and restores status around its 8-bit operations.
```

### 80:E160

Top limit and common return.

```asm
; Source    M   X   Instruction       Interpretation
80:E160  16   8   LDA $12
80:E162  16   8   CMP $08
80:E164  16   8   BMI $80:E168      ; A smaller minimum leaves the scroll alone.
80:E166  16   8   STA $08           ; Otherwise raise the numeric Y origin to the minimum.
80:E168  16   8   RTS               ; Return from the phase-2 tail jump.
```

### 80:E169

Post-follow X pulse.

```asm
; Source    M   X   Instruction       Interpretation
80:E169  16   8   SEP #$20          ; Use byte counters and phase flags.
80:E16B   8   8   DEC $31
80:E16D   8   8   BEQ $80:E193      ; A decrement to zero disables horizontal pulses.
80:E16F   8   8   DEC $38
80:E171   8   8   BNE $80:E17D      ; A nonzero countdown keeps the current phase.
80:E173   8   8   LDA $3C
80:E175   8   8   EOR #$80
80:E177   8   8   STA $3C           ; Toggle bit 7 of the phase byte.
80:E179   8   8   LDA $36
80:E17B   8   8   STA $38           ; Reload the countdown from its period.
80:E17D   8   8   LDA $3C
80:E17F   8   8   BMI $80:E197      ; Skip the addition during the negative-sign phase.
80:E181   8   8   LDA $3A
80:E183   8   8   STA $0000         ; Stage the unsigned amplitude.
80:E186   8   8   STZ $0001
80:E189   8   8   REP #$21          ; Return to word arithmetic and clear carry.
80:E18B  16   8   LDA $05
80:E18D  16   8   ADC $0000
80:E190  16   8   STA $05           ; Increase X after world clipping.
80:E192  16   8   RTS
```

### 80:E193

End or bypass the X pulse.

```asm
; Source    M   X   Instruction       Interpretation
80:E193   8   8   LDA #$01
80:E195   8   8   TRB $30           ; Clear only bit 0 on expiry.
80:E197   8   8   REP #$20          ; Restore word mode for both exits.
80:E199  16   8   RTS
```

### 80:E19A

Post-follow Y pulse.

```asm
; Source    M   X   Instruction       Interpretation
80:E19A  16   8   SEP #$20          ; Use byte counters and phase flags.
80:E19C   8   8   DEC $32
80:E19E   8   8   BEQ $80:E1C4      ; A decrement to zero disables vertical pulses.
80:E1A0   8   8   DEC $39
80:E1A2   8   8   BNE $80:E1AE      ; A nonzero countdown keeps the current phase.
80:E1A4   8   8   LDA $3D
80:E1A6   8   8   EOR #$80
80:E1A8   8   8   STA $3D           ; Toggle bit 7 of the phase byte.
80:E1AA   8   8   LDA $37
80:E1AC   8   8   STA $39           ; Reload the countdown from its period.
80:E1AE   8   8   LDA $3D
80:E1B0   8   8   BMI $80:E1C8      ; Skip the addition during the negative-sign phase.
80:E1B2   8   8   LDA $3B
80:E1B4   8   8   STA $0000         ; Stage the unsigned amplitude.
80:E1B7   8   8   STZ $0001
80:E1BA   8   8   REP #$21          ; Return to word arithmetic and clear carry.
80:E1BC  16   8   LDA $08
80:E1BE  16   8   ADC $0000
80:E1C1  16   8   STA $08           ; The next update snapshots this pulse as part of its origin if no other writer intervenes.
80:E1C3  16   8   RTS
```

### 80:E1C4

End or bypass the Y pulse.

```asm
; Source    M   X   Instruction       Interpretation
80:E1C4   8   8   LDA #$02
80:E1C6   8   8   TRB $30           ; Clear only bit 1 on expiry.
80:E1C8   8   8   REP #$20          ; Restore word mode for both exits.
80:E1CA  16   8   RTS
```

### 80:E1CB

Left request at or to the right of the current scroll.

```asm
; Source    M   X   Instruction       Interpretation
80:E1CB  16   8   LDA $16
80:E1CD  16   8   CMP $0E
80:E1CF  16   8   BEQ $80:E20B      ; An unchanged left bound needs no update.
80:E1D1  16   8   CMP $05
80:E1D3  16   8   BMI $80:E1E0      ; A request to the left of the view uses the focus test.
80:E1D5  16   8   LDA $05
80:E1D7  16   8   CLC
80:E1D8  16   8   ADC $0A
80:E1DA  16   8   CMP $16
80:E1DC  16   8   BMI $80:E209      ; Keep current X plus step if still short of the request.
80:E1DE  16   8   BRA $80:E207      ; Otherwise use the request.
```

### 80:E1E0

Left request beyond the visible origin.

```asm
; Source    M   X   Instruction       Interpretation
80:E1E0  16   8   LDA $0BAD
80:E1E3  16   8   SEC
80:E1E4  16   8   SBC $05
80:E1E6  16   8   SEC
80:E1E7  16   8   SBC $2C           ; Subtract the left focus threshold from player screen X. This subtraction also supplies carry to ADC.
80:E1E9  16   8   ADC #$0002        ; For ordinary nonnegative screen X, a negative excess gets +2 and a nonnegative excess gets +3.
80:E1EC  16   8   CMP #$0004
80:E1EF  16   8   BCC $80:E207      ; Unsigned result below 4 selects the full request. Excess -2, -1 and 0 qualify. Excess +1 does not.
80:E1F1  16   8   LDA $0BAD
80:E1F4  16   8   SEC
80:E1F5  16   8   SBC $0BCA         ; Compute integer X movement using the earlier player sample.
80:E1F8  16   8   BMI $80:E1FD      ; Keep only leftward movement.
80:E1FA  16   8   LDA #$0000
80:E1FD  16   8   CLC
80:E1FE  16   8   ADC $05
80:E200  16   8   SEC
80:E201  16   8   SBC $0A
80:E203  16   8   CMP $16
80:E205  16   8   BPL $80:E209      ; Keep current X plus negative movement minus step when at least the requested minimum.
80:E207  16   8   LDA $16           ; Select requested left directly.
80:E209  16   8   STA $0E           ; Publish the effective left for the next update.
```

### 80:E20B

Right request to the left of the current scroll.

```asm
; Source    M   X   Instruction       Interpretation
80:E20B  16   8   LDA $18
80:E20D  16   8   CMP $10
80:E20F  16   8   BEQ $80:E24B      ; An unchanged right bound needs no update.
80:E211  16   8   CMP $05
80:E213  16   8   BPL $80:E220      ; A request at or beyond the view uses the focus test.
80:E215  16   8   LDA $05
80:E217  16   8   SEC
80:E218  16   8   SBC $0A
80:E21A  16   8   CMP $18
80:E21C  16   8   BPL $80:E249      ; Keep X minus step when still at or beyond the request.
80:E21E  16   8   BRA $80:E247      ; Otherwise select the request.
```

### 80:E220

Right request at or beyond the visible origin.

```asm
; Source    M   X   Instruction       Interpretation
80:E220  16   8   LDA $0BAD
80:E223  16   8   SEC
80:E224  16   8   SBC $05
80:E226  16   8   SEC
80:E227  16   8   SBC $2E           ; Subtract the right focus threshold. Carry feeds ADC as on the left.
80:E229  16   8   ADC #$0002
80:E22C  16   8   CMP #$0004
80:E22F  16   8   BCC $80:E247      ; A result below 4 selects the requested maximum immediately.
80:E231  16   8   LDA $0BAD
80:E234  16   8   SEC
80:E235  16   8   SBC $0BCA         ; Compute integer X movement after clipping.
80:E238  16   8   BPL $80:E23D      ; Retain only nonnegative movement.
80:E23A  16   8   LDA #$0000
80:E23D  16   8   CLC
80:E23E  16   8   ADC $05
80:E240  16   8   CLC
80:E241  16   8   ADC $0A
80:E243  16   8   CMP $18
80:E245  16   8   BMI $80:E249      ; Keep X plus positive movement plus step if below the request.
80:E247  16   8   LDA $18           ; Select requested right directly.
80:E249  16   8   STA $10           ; Publish the effective right.
```

### 80:E24B

Top request at or below the current view in world space.

```asm
; Source    M   X   Instruction       Interpretation
80:E24B  16   8   LDA $20
80:E24D  16   8   CMP $12
80:E24F  16   8   BEQ $80:E28E      ; An unchanged top needs no update.
80:E251  16   8   CMP $08
80:E253  16   8   BMI $80:E260      ; A request above the view uses the focus test.
80:E255  16   8   LDA $08
80:E257  16   8   CLC
80:E258  16   8   ADC $0A
80:E25A  16   8   CMP $20
80:E25C  16   8   BMI $80:E28C      ; Keep Y plus step if below the requested numeric minimum.
80:E25E  16   8   BRA $80:E28A      ; Otherwise use the requested top.
```

### 80:E260

Top request above the visible origin.

```asm
; Source    M   X   Instruction       Interpretation
80:E260  16   8   LDA $0BB0
80:E263  16   8   SEC
80:E264  16   8   SBC $08
80:E266  16   8   SEC
80:E267  16   8   SBC $28           ; Compute screen Y excess relative to the upper threshold.
80:E269  16   8   STA $0000         ; Save the signed excess without changing carry.
80:E26C  16   8   ADC #$0002
80:E26F  16   8   CMP #$0004
80:E272  16   8   BCC $80:E28A      ; A carry-adjusted result below 4 immediately accepts the request.
80:E274  16   8   LDA $0BB0
80:E277  16   8   SEC
80:E278  16   8   SBC $0BCC         ; Read the earlier player Y sample.
80:E27B  16   8   BMI $80:E280      ; Keep only upward movement.
80:E27D  16   8   LDA #$0000
80:E280  16   8   CLC
80:E281  16   8   ADC $08
80:E283  16   8   SEC
80:E284  16   8   SBC $0A
80:E286  16   8   CMP $20
80:E288  16   8   BPL $80:E28C      ; Keep Y plus negative movement minus step when at least the requested minimum.
80:E28A  16   8   LDA $20           ; Select requested top directly.
80:E28C  16   8   STA $12           ; Publish the effective top.
```

### 80:E28E

Bottom request numerically smaller than the current scroll.

```asm
; Source    M   X   Instruction       Interpretation
80:E28E  16   8   LDA $26
80:E290  16   8   CMP $14
80:E292  16   8   BEQ $80:E2D1      ; An unchanged bottom needs no update.
80:E294  16   8   CMP $08
80:E296  16   8   BPL $80:E2A3      ; A request at or beyond the origin uses the lower focus threshold.
80:E298  16   8   LDA $08
80:E29A  16   8   SEC
80:E29B  16   8   SBC $0A
80:E29D  16   8   CMP $26
80:E29F  16   8   BPL $80:E2CF      ; Keep Y minus step while at least the requested maximum.
80:E2A1  16   8   BRA $80:E2CD      ; Otherwise select the request.
```

### 80:E2A3

Bottom request at or beyond the visible origin.

```asm
; Source    M   X   Instruction       Interpretation
80:E2A3  16   8   LDA $0BB0
80:E2A6  16   8   SEC
80:E2A7  16   8   SBC $08
80:E2A9  16   8   SEC
80:E2AA  16   8   SBC $2A           ; Compute screen Y excess relative to the lower threshold.
80:E2AC  16   8   STA $0000         ; The scratch write preserves carry for ADC.
80:E2AF  16   8   ADC #$0002
80:E2B2  16   8   CMP #$0004
80:E2B5  16   8   BCC $80:E2CD      ; Accept the full request when the adjusted result is below 4.
80:E2B7  16   8   LDA $0BB0
80:E2BA  16   8   SEC
80:E2BB  16   8   SBC $0BCC         ; Compute integer Y movement.
80:E2BE  16   8   BPL $80:E2C3      ; Keep only nonnegative movement.
80:E2C0  16   8   LDA #$0000
80:E2C3  16   8   CLC
80:E2C4  16   8   ADC $08
80:E2C6  16   8   CLC
80:E2C7  16   8   ADC $0A
80:E2C9  16   8   CMP $26
80:E2CB  16   8   BMI $80:E2CF      ; Keep Y plus positive movement plus step when short of the request.
80:E2CD  16   8   LDA $26           ; Select requested bottom directly.
80:E2CF  16   8   STA $14           ; Publish the effective bottom.
80:E2D1  16   8   RTS               ; Return to the optional processing and publication path.
```

## Sources

- `XSharp/Engine/Entities/Camera.cs`
- `XSharp.Tests/X1HorizontalCameraTests.cs`
- `docs/parity/x1-intro/camera-locks.md`

## Open questions

- This static analysis does not establish which lock requests or camera phases are reached on a given frame. The Intro lock notes identify a different SHA-1. Verify addresses before reusing their traces.
- The player initialization stores describe one setup. Other sequences can change the screen bands or skip normal follow. The optional $80:B5E6 call, lock-event writers and hardware display timing are outside this review.
- Signed comparisons use the 16-bit result sign without overflow correction. The simplified formulas assume ordinary stage coordinates, ordered bounds, positive focus thresholds and no wrapping. Previous player samples are interpreted from the subtraction and the managed controller. Their upstream capture timing was not traced.
