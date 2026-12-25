# X2 — Six acceleration variants share signed two-axis displacement

Static X2 USA bank 00 ROM routines, with no WRAM relocation required at these call sites. The $00D98D entry subtracts unsigned +$1E from upward velocity and leaves horizontal velocity unchanged. Five adjacent entries vary the signs and axes of acceleration. All six branch past the PHP at the velocity-only $00D9AF entry, carrying one saved status to a single PLP. Under binary arithmetic each velocity update wraps at 16 bits, then the shared tail adds signed X velocity and subtracts signed upward velocity at 24-bit position precision. Limits, collision probes and phase changes belong to individual callers after motion. The shown callers use byte A and indexes outside explicit width changes. Wrapper PHP and REP force word arithmetic independent of incoming M, X is untouched, and PLP restores caller flags including widths. The instruction after PLP is decoded for the byte callers shown.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$04 | 3 | Horizontal position, little-endian 16.8 fixed point. Fraction at +$04, integer bytes at +$05 and +$06. X increases with positive horizontal velocity. | `00:D9B2`, `00:D9B6`, `00:D9C1`, `00:D9C3` |
| Actor direct page | +$07 | 3 | Vertical position, little-endian 16.8 fixed point. Fraction at +$07, integer bytes at +$08 and +$09. Y decreases with positive upward velocity. | `00:D9C8`, `00:D9CC`, `00:D9DA`, `00:D9DF` |
| Actor direct page | +$1A | 2 | Signed 8.8 horizontal velocity in pixels per update. Four wrappers modify it, two vertical-only wrappers and the plain entry leave it unchanged. | `00:D936`, `00:D953`, `00:D970`, `00:D989`, `00:D9B4`, `00:D9BC`, `01:85D5`, `01:9333` |
| Actor direct page | +$1C | 2 | Signed 8.8 upward velocity in pixels per update. The six acceleration entries write before integrating. The high byte alone at +$1D carries its sign. | `00:D928`, `00:D949`, `00:D962`, `00:D97F`, `00:D99C`, `00:D9AB`, `00:D9CA`, `00:D9D3`, `01:936D`, `04:C204`, `08:EE3F`, `08:EF57` |
| Actor direct page | +$1E | 1 | Unsigned vertical acceleration magnitude from 0 through 255 subpixels per update squared. The operation chosen by the caller controls its sign. | `00:D91D`, `00:D93E`, `00:D95B`, `00:D978`, `00:D991`, `00:D9A4`, `04:C1F5`, `04:CD70`, `01:85E6`, `01:933A` |
| Actor direct page | +$1F | 1 | Unsigned horizontal acceleration magnitude with the same units. The word read includes +$20, but AND #$00FF discards that byte. | `00:D92B`, `00:D94C`, `00:D965`, `00:D982`, `01:85E4`, `01:933A`, `01:9356` |
| Data bank absolute scratch | $0000 | 1 | The common integrator writes $00 or $FF as the sign extension of upward velocity. The caller must permit this scratch write. The address uses DBR, independent of DP. | `00:D9D0`, `00:D9D7`, `00:D9DC` |
| Bank 01 directional callers | +$11 | 1 | Bit 6 chooses the initial X sign and one of the two acceleration paths. Word BIT at +$10 and byte BIT at +$11 test this same V bit. | `01:85CE`, `01:85F7`, `01:932C`, `01:9359` |
| Bank 01 upward-acceleration caller | +$03 | 1 | Even step byte. The reviewed table uses 0, 2 and 4 for initialization, gated motion and the next phase. | `01:9314`, `01:9321`, `01:9349` |
| Bank 01 upward-acceleration caller | +$37 | 1 | Countdown initialized to 20. Without early contact, the first 19 decrements allow motion and the twentieth takes the step-4 exit. | `01:9325`, `01:9343` |
| Bank 01 upward-acceleration caller | +$2B | 1 | Any nonzero value short-circuits the countdown and ends this phase before movement. | `01:933F` |
| Data bank absolute | $1F53 | 1 | One bank 04 caller selects upward acceleration for value 1, gravity for 2 and constant velocity otherwise. | `04:CD76` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C1F8` | `8D D9 00` | encoded | `00:D98D` | `04:C1F7` | Flame Stag recoil integrates before the stored-rate limit and terrain service. |
| `04:CD80` | `AF D9 00` | encoded | `00:D9AF` | `04:CD7F` | Default selector path calls the entry with its own PHP. |
| `04:CD86` | `A0 D9 00` | encoded | `00:D9A0` | `04:CD85` | Selector 1 adds vertical acceleration only. |
| `04:CD8C` | `8D D9 00` | encoded | `00:D98D` | `04:CD8B` | Selector 2 subtracts vertical acceleration only. |
| `08:EE3A` | `8D D9 00` | encoded | `00:D98D` | `08:EE39` | Single-shot ascent, before the three-pixel threshold. |
| `08:EE57` | `8D D9 00` | encoded | `00:D98D` | `08:EE56` | Single-shot release still advances both coordinates. |
| `08:EF52` | `8D D9 00` | encoded | `00:D98D` | `08:EF51` | Volley ascent, before the sign test. |
| `01:85BC` | `C6 85` | `01` | `01:85C6` | `01:85B8` | First bank 01 word for mode zero, setting initial direction and acceleration. |
| `01:85BE` | `F7 85` | `01` | `01:85F7` | `01:85B8` | Second local word for mode 2. Indexed by an even byte offset, without a local range check. |
| `01:85C7` | `CD 88` | `01` | `01:88CD` | `01:85C6` | Local setup helper writes mode 2 and initializes the direction attribute. |
| `01:85FC` | `19 D9 00` | encoded | `00:D919` | `01:85FB` | Direction bit clear, subtract both accelerations. |
| `01:860F` | `3A D9 00` | encoded | `00:D93A` | `01:860E` | Direction bit set, add the horizontal magnitude and subtract the vertical one. |
| `01:9319` | `1F 93` | `01` | `01:931F` | `01:9316` | Bank 01 local table, step 0 initializes both magnitudes. |
| `01:931B` | `3F 93` | `01` | `01:933F` | `01:9316` | Second word, step 2 checks contact and the countdown. |
| `01:931D` | `72 93` | `01` | `01:9372` | `01:9316` | Third word, step 4 continues outside this motion phase. No local bounds check. |
| `01:935E` | `57 D9 00` | encoded | `00:D957` | `01:935D` | Add the vertical magnitude and subtract the horizontal one. |
| `01:9364` | `74 D9 00` | encoded | `00:D974` | `01:9363` | Add both magnitudes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D919

Subtract both acceleration magnitudes.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP               ; Save one caller status before switching to word arithmetic.
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Keep only the unsigned acceleration at +$1E.
00:D922  16   8   SBC $1C           ; SEC makes the intermediate word acceleration minus upward velocity.
00:D924  16   8   EOR #$FFFF        ; Complement and increment to reverse the subtraction modulo 65536.
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Store upward velocity minus vertical acceleration.
00:D92A  16   8   SEC               ; Reset carry independently for the second axis.
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF        ; Discard +$20 from the word loaded at +$1F.
00:D930  16   8   SBC $1A           ; Subtract horizontal velocity from the X magnitude, then negate.
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Store horizontal velocity minus horizontal acceleration.
00:D938  16   8   BRA $00:D9B0      ; Enter the common tail after its standalone PHP.
```

### 00:D93A

Subtract vertical acceleration and add horizontal acceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D93A   8   8   PHP               ; Save caller status for the shared return.
00:D93B   8   8   REP #$20
00:D93D  16   8   SEC
00:D93E  16   8   LDA $1E
00:D940  16   8   AND #$00FF        ; Isolate unsigned +$1E.
00:D943  16   8   SBC $1C           ; Build the reversed difference with no initial borrow.
00:D945  16   8   EOR #$FFFF
00:D948  16   8   INC A
00:D949  16   8   STA $1C           ; Store its negation as the new upward velocity.
00:D94B  16   8   CLC               ; Prevent the vertical subtraction from contributing carry.
00:D94C  16   8   LDA $1F
00:D94E  16   8   AND #$00FF        ; Isolate unsigned +$1F.
00:D951  16   8   ADC $1A
00:D953  16   8   STA $1A           ; Store horizontal velocity plus its magnitude.
00:D955  16   8   BRA $00:D9B0      ; Integrate both updated rates now.
```

### 00:D957

Add vertical acceleration and subtract horizontal acceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D957   8   8   PHP               ; Push status once for the common return.
00:D958   8   8   REP #$20
00:D95A  16   8   CLC               ; Begin addition without an incoming carry.
00:D95B  16   8   LDA $1E
00:D95D  16   8   AND #$00FF        ; Use zero-extended +$1E, even when its high bit is set.
00:D960  16   8   ADC $1C
00:D962  16   8   STA $1C           ; Store increased upward velocity.
00:D964  16   8   SEC               ; Remove any borrow input for horizontal subtraction.
00:D965  16   8   LDA $1F
00:D967  16   8   AND #$00FF        ; Discard the adjacent byte at +$20.
00:D96A  16   8   SBC $1A           ; Compute acceleration minus velocity, then take the two-byte negation.
00:D96C  16   8   EOR #$FFFF
00:D96F  16   8   INC A
00:D970  16   8   STA $1A           ; Store decreased horizontal velocity.
00:D972  16   8   BRA $00:D9B0      ; Branch to common displacement with word A.
```

### 00:D974

Add both acceleration magnitudes.

```asm
; Source    M   X   Instruction       Interpretation
00:D974   8   8   PHP               ; Save incoming flags before REP.
00:D975   8   8   REP #$20
00:D977  16   8   CLC
00:D978  16   8   LDA $1E
00:D97A  16   8   AND #$00FF        ; Zero-extend vertical acceleration.
00:D97D  16   8   ADC $1C
00:D97F  16   8   STA $1C           ; Store upward velocity plus +$1E.
00:D981  16   8   CLC               ; Reset carry between axes.
00:D982  16   8   LDA $1F
00:D984  16   8   AND #$00FF        ; Zero-extend horizontal acceleration.
00:D987  16   8   ADC $1A
00:D989  16   8   STA $1A           ; Store horizontal velocity plus +$1F.
00:D98B  16   8   BRA $00:D9B0      ; Displace using both new rates.
```

### 00:D98D

Apply gravity only, then integrate both axes.

```asm
; Source    M   X   Instruction       Interpretation
00:D98D   8   8   PHP               ; Save status for the final PLP in the shared tail.
00:D98E   8   8   REP #$20          ; Force a word accumulator. No index register is used.
00:D990  16   8   SEC               ; Start with no borrow.
00:D991  16   8   LDA $1E
00:D993  16   8   AND #$00FF        ; Mask out horizontal acceleration. Gravity is an unsigned byte.
00:D996  16   8   SBC $1C           ; First calculate gravity minus upward velocity.
00:D998  16   8   EOR #$FFFF        ; Complement then increment to obtain upward velocity minus gravity.
00:D99B  16   8   INC A
00:D99C  16   8   STA $1C           ; Store the wrapped 16-bit rate before moving. There is no terminal speed here.
00:D99E  16   8   BRA $00:D9B0      ; Skip the second PHP and use the current horizontal velocity unchanged.
```

### 00:D9A0

Apply upward acceleration only.

```asm
; Source    M   X   Instruction       Interpretation
00:D9A0   8   8   PHP               ; Save status and use word A.
00:D9A1   8   8   REP #$20
00:D9A3  16   8   CLC               ; Ignore the incoming carry.
00:D9A4  16   8   LDA $1E
00:D9A6  16   8   AND #$00FF        ; Mask out +$1F.
00:D9A9  16   8   ADC $1C
00:D9AB  16   8   STA $1C           ; Store upward velocity plus unsigned +$1E.
00:D9AD  16   8   BRA $00:D9B0      ; Skip one byte, the standalone status push.
```

### 00:D9AF

Constant-velocity entry.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; Callers entering here need their own status push. All six acceleration paths already performed it.
```

### 00:D9B0

Integrate X and Y, shown with the word-A entry from the acceleration paths.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21          ; Clear carry and select word A. The standalone byte-A path converges here as well.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add horizontal velocity to the X fraction and low pixel byte.
00:D9B6  16   8   STA $04           ; Store the low 16 position bits. The carry is needed by the high byte.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B           ; Read the sign bit of the X rate without changing carry.
00:D9BE   8   8   BPL $00:D9C1      ; Nonnegative velocity keeps extension $00.
00:D9C0   8   8   DEC A             ; Negative velocity uses $FF. DEC preserves carry.
00:D9C1   8   8   ADC $06           ; Add the extension and low-word carry to the high X byte.
00:D9C3   8   8   STA $06           ; Complete the 24-bit X update.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC               ; Set carry independently so Y subtraction begins without borrow.
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward velocity from the Y fraction and low pixel byte.
00:D9CC  16   8   STA $07           ; Store the low word and retain its borrow.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000         ; Absolute scratch $0000 receives the default sign extension. This is outside actor DP.
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Nonnegative upward velocity uses extension $00.
00:D9D7   8   8   DEC $0000         ; Negative velocity changes scratch to $FF. DEC leaves carry unchanged.
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Subtract the extension and the low-word borrow from high Y.
00:D9DF   8   8   STA $09           ; Finish the 24-bit Y update.
00:D9E1   8   8   PLP               ; Restore the status saved by the selected entry. Callers must explicitly test the new rate.
```

### 00:D9E2

Common long return.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Return with caller widths and flags. No index register was changed.
```

### 04:C1F3

Flame Stag recoil applies a limit after displacement and before the terrain test.

```asm
; Source    M   X   Instruction       Interpretation
04:C1F3   8   8   LDA #$40
04:C1F5   8   8   STA $1E           ; Set vertical acceleration to $40, a quarter pixel per update squared.
04:C1F7   8   8   JSL $00D98D       ; Update the upward rate and integrate both coordinates before the cap.
04:C1FB   8   8   REP #$20
04:C1FD  16   8   LDA #$F800
04:C200  16   8   CMP $1C           ; Compare $F800 against the stored word rate.
04:C202  16   8   BMI $04:C206      ; Skip the store when bit 15 of $F800 minus the rate is set.
04:C204  16   8   STA $1C           ; Otherwise store minus eight pixels per update. The displacement already occurred.
04:C206  16   8   SEP #$20
04:C208   8   8   JSL $08CD5E       ; Invoke terrain processing after returning A to byte width.
04:C20C   8   8   LDA $2B
04:C20E   8   8   AND #$04
04:C210   8   8   BEQ $04:C222      ; A clear bit 2 takes the non-floor path outside this excerpt.
04:C212   8   8   STZ $1C           ; Clear both velocity bytes on floor contact.
04:C214   8   8   STZ $1D
04:C216   8   8   LDA #$04
04:C218   8   8   STA $03           ; Advance to recoil landing step 4.
04:C21A   8   8   LDA #$00
04:C21C   8   8   JSL $08C690       ; Select the landing script.
04:C220   8   8   BRA $04:C22C      ; Skip the other surface response.
```

### 04:CD6E

One caller selects constant velocity or either sign of vertical acceleration.

```asm
; Source    M   X   Instruction       Interpretation
04:CD6E   8   8   LDA #$10
04:CD70   8   8   STA $1E           ; Set +$1E to $10, one sixteenth pixel per update squared.
04:CD72   8   8   LDA #$02
04:CD74   8   8   STA $01           ; Set mode 2 before evaluating the selector.
04:CD76   8   8   LDA $1F53
04:CD79   8   8   DEC A
04:CD7A   8   8   BEQ $04:CD85      ; Original selector 1 takes the upward acceleration path.
04:CD7C   8   8   DEC A
04:CD7D   8   8   BEQ $04:CD8B      ; Original selector 2 takes the gravity path.
04:CD7F   8   8   JSL $00D9AF       ; All other values integrate without modifying either rate.
04:CD83   8   8   BRA $04:CD91      ; Converge at the script update.
```

### 04:CD85

Selector 1.

```asm
; Source    M   X   Instruction       Interpretation
04:CD85   8   8   JSL $00D9A0       ; Add +$1E to the upward rate, then displace.
04:CD89   8   8   BRA $04:CD91      ; Rejoin after both alternatives.
```

### 04:CD8B

Selector 2.

```asm
; Source    M   X   Instruction       Interpretation
04:CD8B   8   8   JSL $00D98D       ; Subtract +$1E from upward velocity, then displace.
04:CD8F   8   8   BRA $04:CD91      ; A zero-distance branch also reaches the common continuation.
```

### 04:CD91

Common continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:CD91   8   8   JSL $08C673       ; All three paths advance the script after motion.
```

### 08:EE39

Overdrive Ostrich single-shot ascent.

```asm
; Source    M   X   Instruction       Interpretation
08:EE39   8   8   JSL $00D98D       ; Apply gravity before evaluating the release threshold.
08:EE3D   8   8   REP #$20
08:EE3F  16   8   LDA $1C
08:EE41  16   8   CMP #$0300        ; Subtract $0300 for the comparison, three pixels per update.
08:EE44  16   8   SEP #$20
08:EE46   8   8   BPL $08:EE52      ; SEP retained N. Keep the current step when the difference has bit 15 clear.
08:EE48   8   8   LDA #$08
08:EE4A   8   8   STA $03           ; Otherwise select release step 8.
08:EE4C   8   8   LDA #$09
08:EE4E   8   8   JSL $08C690       ; Select script 9.
08:EE52   8   8   JSR $F6C9         ; Continue with the shared local update on both paths.
08:EE55   8   8   RTS
```

### 08:EE56

Overdrive Ostrich single-shot release.

```asm
; Source    M   X   Instruction       Interpretation
08:EE56   8   8   JSL $00D98D       ; Gravity and displacement still occur in this step, before the marker test.
08:EE5A   8   8   BIT $0F
08:EE5C   8   8   BVC $08:EE67      ; Bit 6 clear bypasses the emission call.
```

### 08:EF51

Overdrive Ostrich volley ascent.

```asm
; Source    M   X   Instruction       Interpretation
08:EF51   8   8   JSL $00D98D       ; The same gravity entry precedes a different threshold.
08:EF55   8   8   REP #$20
08:EF57  16   8   LDA $1C           ; Read the sign of the updated word rate.
08:EF59  16   8   SEP #$20
08:EF5B   8   8   BPL $08:EF69      ; SEP leaves N intact. Zero and positive upward velocity defer this transition.
08:EF5D   8   8   STZ $35           ; Clear the timer on the first negative result.
08:EF5F   8   8   LDA #$08
08:EF61   8   8   STA $03           ; Enter step 8.
08:EF63   8   8   LDA #$10
08:EF65   8   8   JSL $08C690       ; Select script $10.
08:EF69   8   8   JSR $F6C9         ; Run the common local update.
08:EF6C   8   8   RTS
```

### 01:85B6

Directional caller mode table.

```asm
; Source    M   X   Instruction       Interpretation
01:85B6   8   8   LDX $01           ; Read byte mode from +$01.
01:85B8   8   8   JSR ($85BC,X)     ; Call the local word at $85BC plus the even mode offset.
01:85BB   8   8   RTL
```

### 01:85C6

Initialize direction-dependent X velocity and acceleration.

```asm
; Source    M   X   Instruction       Interpretation
01:85C6   8   8   JSR $88CD         ; The setup helper selects mode 2 and writes the direction attribute.
01:85C9   8   8   REP #$20
01:85CB  16   8   LDA #$0400
01:85CE  16   8   BIT $10           ; Word BIT at +$10 reads V from bit 6 of +$11.
01:85D0  16   8   BVS $01:85D5      ; Set bit keeps +$0400. Otherwise load -$0400.
01:85D2  16   8   LDA #$FC00
01:85D5  16   8   STA $1A           ; Write the horizontal rate of four pixels per update in the chosen direction.
01:85D7  16   8   STZ $1C           ; Start at zero upward rate.
01:85D9  16   8   LDA #$B5DA
01:85DC  16   8   STA $20           ; Write the descriptor word. Its low byte will be masked out when reading +$1F.
01:85DE  16   8   SEP #$20          ; Use byte stores for separate acceleration magnitudes.
01:85E0   8   8   STZ $2F           ; Clear the local flag byte.
01:85E2   8   8   LDA #$40
01:85E4   8   8   STA $1F           ; Set horizontal acceleration to 64 subpixels per update squared.
01:85E6   8   8   STZ $1E           ; Clear gravity. The subtract-vertical wrappers now leave upward velocity unchanged.
01:85E8   8   8   JSL $00D859       ; Update visibility.
01:85EC   8   8   LDA #$08
01:85EE   8   8   STA $16           ; Select assembly index 8.
01:85F0   8   8   LDA #$04
01:85F2   8   8   JSL $08C690       ; Select script 4.
01:85F6   8   8   RTS
```

### 01:85F7

Mode 2 with direction bit clear.

```asm
; Source    M   X   Instruction       Interpretation
01:85F7   8   8   BIT $11
01:85F9   8   8   BVS $01:860E      ; Set direction bit branches to the positive-X alternative.
01:85FB   8   8   JSL $00D919       ; Subtract both magnitudes and integrate first.
01:85FF   8   8   REP #$20
01:8601  16   8   LDA #$FA00
01:8604  16   8   CMP $1A
01:8606  16   8   BMI $01:860A      ; Test N of minus six pixels per update minus the new X rate.
01:8608  16   8   STA $1A           ; Replace the rate with $FA00 on a nonnegative result. Position is already advanced.
01:860A  16   8   SEP #$20
01:860C   8   8   BRA $01:861F      ; Rejoin at the visibility update.
```

### 01:860E

Mode 2 with direction bit set.

```asm
; Source    M   X   Instruction       Interpretation
01:860E   8   8   JSL $00D93A       ; Add the X magnitude and subtract the vertical magnitude before movement.
01:8612   8   8   REP #$20
01:8614  16   8   LDA #$0600
01:8617  16   8   CMP $1A
01:8619  16   8   BPL $01:861D      ; Skip the limit when $0600 minus X velocity has bit 15 clear.
01:861B  16   8   STA $1A           ; Otherwise store the six-pixel positive limit after integration.
01:861D  16   8   SEP #$20
01:861F   8   8   JSL $00D859       ; Both direction paths reach the visibility update.
```

### 01:9314

Upward-acceleration example step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:9314   8   8   LDX $03           ; Use the byte at +$03 as a local word-table offset.
01:9316   8   8   JMP ($9319,X)     ; Offsets 0 and 2 select initialization and active motion. Offset 4 exits this phase.
```

### 01:931F

Initialize both acceleration magnitudes with a single word.

```asm
; Source    M   X   Instruction       Interpretation
01:931F   8   8   LDA #$02
01:9321   8   8   STA $03           ; Select the step-2 handler.
01:9323   8   8   LDA #$14
01:9325   8   8   STA $37           ; Initialize the countdown to 20.
01:9327   8   8   REP #$20
01:9329  16   8   LDA #$0500
01:932C  16   8   BIT $10
01:932E  16   8   BVS $01:9333      ; Word BIT reads bit 6 of +$11. Keep positive X when set.
01:9330  16   8   LDA #$FB00
01:9333  16   8   STA $1A           ; Store the initial X rate of plus or minus five pixels per update.
01:9335  16   8   STZ $1C           ; Start upward velocity at zero.
01:9337  16   8   LDA #$4020
01:933A  16   8   STA $1E           ; Little-endian $4020 installs +$1E = $20 and +$1F = $40.
01:933C  16   8   SEP #$20          ; Resume byte A before return.
01:933E   8   8   RTS
```

### 01:933F

Contact and countdown gate the acceleration update.

```asm
; Source    M   X   Instruction       Interpretation
01:933F   8   8   LDA $2B
01:9341   8   8   BNE $01:9347      ; Nonzero +$2B ends the phase without decrementing the timer.
01:9343   8   8   DEC $37
01:9345   8   8   BNE $01:9359      ; A remaining nonzero count permits another acceleration and movement update.
01:9347   8   8   LDA #$04
01:9349   8   8   STA $03           ; Otherwise switch to step 4 before any displacement here.
01:934B   8   8   REP #$20
01:934D  16   8   STZ $1A           ; Zero the horizontal velocity.
01:934F  16   8   LDA #$0100
01:9352  16   8   STA $1C           ; Set upward velocity to one pixel per update.
01:9354  16   8   SEP #$20
01:9356   8   8   STZ $1F           ; Clear only the horizontal acceleration.
01:9358   8   8   RTS
```

### 01:9359

Accelerate upward and reduce X velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:9359   8   8   BIT $11
01:935B   8   8   BVC $01:9363      ; Direction bit clear selects the opposite X acceleration.
01:935D   8   8   JSL $00D957       ; Bit set starts with positive X and subtracts the X magnitude each visit.
01:9361   8   8   BRA $01:9367      ; Rejoin after the other direction call.
```

### 01:9363

Accelerate upward and increase X velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:9363   8   8   JSL $00D974       ; Bit clear starts with negative X and adds the X magnitude each visit.
01:9367   8   8   LDA #$03
01:9369   8   8   CMP $1D           ; Both paths compare only the high byte of the updated upward rate against three.
01:936B   8   8   BPL $01:936F      ; Skip the write if the byte subtraction result is nonnegative.
01:936D   8   8   STA $1D           ; Replace only the high byte. Fractional velocity survives this limit.
01:936F   8   8   JMP $952C         ; Continue through the bank 01 common tail.
```

## Sources

- `MegaEDXCore/Research/mmx2-flame-stag.json`
- `MegaEDXCore/Research/mmx2-wire-sponge.json`
- `docs/parity/x2-arm-buster-source.json`
- `docs/parity/x2-giga-crush-source.json`
- `docs/bosses/review/X2-FlameStag.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`

## Open questions

- Static comparison only. FlameStagControl.Integrate and OverdriveOstrichControl.Move use signed short rate updates and int position accumulators. These methods alone do not impose native 24-bit coordinate wrap. Whether any tested actor crosses such a boundary is unresolved.
- OverdriveOstrichControl.Move subtracts a fixed 64. The shared ROM entry reads +$1E on every call. This review does not establish the acceleration byte on all attack paths or a mismatch in observed play.
- The native rate caps use the subtraction sign without overflow correction. Signed comparisons in the managed controllers agree within the ordinary motion range. Extreme input equivalence and live terrain outcomes remain untested. The meaning of the selector at $1F53 is not inferred from its arithmetic.
