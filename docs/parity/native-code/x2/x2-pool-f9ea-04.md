# X2 — Player effect $04 from the action-four weapon branch

The $F9EA dispatcher selects ID $04 from twelve $20-byte records beginning at $0B48. A weapon using $01:9181 can enter action four and emit after moving on ticks divisible by four. Successful allocation draws separate X and Y offsets. Initialization draws the downward speed and immediately decrements the 60-call lifetime. Without interference, 59 calls move the effect and only odd ticks request camera admission. Call 60 decrements the shared count and clears the slot.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect slot $0B48 + $20*i | +$00 | 1 | Activity. Successful creation increments the low byte of a free leading word. | `01:9539`, `80:D10F`, `80:D12C`, `80:DB5E` |
| Effect slot $0B48 + $20*i | +$01 | 1 | Zero enters initialization. A nonzero value bypasses setup. | `01:84E7`, `01:84EB` |
| Effect slot $0B48 + $20*i | +$04 | 3 | Fraction, X low and X high. The emitter writes only the two integer bytes. | `01:9552`, `80:D9B6`, `80:D9C3` |
| Effect slot $0B48 + $20*i | +$07 | 3 | Fraction, Y low and Y high. Movement subtracts signed upward velocity. | `01:955F`, `80:D9CC`, `80:D9DF` |
| Effect slot $0B48 + $20*i | +$0A | 1 | Pool-local ID four, doubled to byte offset eight. | `01:953E`, `80:D153` |
| Effect slot $0B48 + $20*i | +$0E | 1 | High admission bit cleared before dispatch. Rejection clears the whole byte. | `80:D151`, `80:D137`, `80:D87B`, `80:D882` |
| Effect slot $0B48 + $20*i | +$10 | 1 | Lifetime loaded with 60 and decremented immediately. | `01:850F`, `01:851B` |
| Effect slot $0B48 + $20*i | +$11 | 1 | Flags copied from the producer at allocation. | `01:9543` |
| Effect slot $0B48 + $20*i | +$12 | 1 | Queue selector offset four. | `01:84F4`, `80:D886` |
| Effect slot $0B48 + $20*i | +$16 | 1 | Sequence group $48, paired with selector $11. | `01:8513`, `01:8517` |
| Effect slot $0B48 + $20*i | +$18 | 1 | Local byte explicitly cleared on initial entry. | `01:84F0` |
| Effect slot $0B48 + $20*i | +$1A | 2 | Signed horizontal velocity remains zero under the local path. | `01:84F8`, `80:D9B4` |
| Effect slot $0B48 + $20*i | +$1C | 2 | Constant negative upward velocity. In 8.8 units Y increases by 1 through 511/256 pixels per movement call. | `01:8509`, `80:D9CA` |
| Producer weapon slot $10D8 + $40*i | +$01 | 1 | Lifecycle selected when the parameter is zero. | `01:9188`, `01:91C2`, `01:9271` |
| Producer weapon slot $10D8 + $40*i | +$02 | 1 | Stage selector three selects four unless the later global override replaces it with six. | `01:9232`, `01:9257`, `01:9274` |
| Producer weapon slot $10D8 + $40*i | +$03 | 1 | Action four substate byte. Two is the active emission window. | `01:9314`, `01:9321`, `01:9349` |
| Producer weapon slot $10D8 + $40*i | +$0A | 1 | One of five aliases with a common bridge. | `80:D100`, `01:91E8` |
| Producer weapon slot $10D8 + $40*i | +$0B | 1 | Parameter zero is the branch traced to the emitter. | `01:9181` |
| Producer weapon slot $10D8 + $40*i | +$0E | 1 | Remaining admission bits gate the active action. | `80:D0FE`, `01:926B` |
| Producer weapon slot $10D8 + $40*i | +$11 | 1 | Bit six chooses the acceleration branch. Copied into the effect. | `01:9359`, `01:9541` |
| Producer weapon slot $10D8 + $40*i | +$1E | 2 | Vertical and horizontal acceleration bytes $20 and $40. | `01:933A`, `80:D95B`, `80:D965` |
| Producer weapon slot $10D8 + $40*i | +$2B | 1 | Nonzero contact byte cancels the emission window. | `01:91EE`, `01:933F` |
| Producer weapon slot $10D8 + $40*i | +$37 | 1 | Window countdown set to 20 and tested after decrement. | `01:9325`, `01:9343` |
| Producer weapon slot $10D8 + $40*i | +$38 | 1 | Stored stage selector used to index the alternate IDs. | `01:91D3`, `01:91E3` |
| Global WRAM | $09CC | 1 | Tick low bits gate creation every fourth tick and visibility on odd ticks. | `01:952C`, `01:852E` |
| Global WRAM | $09D6 | 2 | Random state updated twice by successful emission and once at effect initialization. | `08:CB45`, `08:CB50`, `08:CB57` |
| Global WRAM | $0A0D | 1 | Shared counter used by both the weapon and its effects. Effect creation increments it on initialization, expiry decrements it. | `01:84ED`, `01:851F`, `01:93C6` |
| Global WRAM | $1F1B | 1 | Selector three reaches the action-four setup. | `01:91D0`, `01:9229` |
| Global WRAM | $1FAD | 1 | Value $0E overrides the initial action with six. | `01:924E` |
| Global WRAM | $1F25 | 1 | Normal versus restricted pass selection, reread between producer and effect groups. | `80:CEB0`, `80:CEBD`, `80:CEF6`, `80:CF03` |
| Global WRAM | $1F35 | 1 | Controls early or late scheduling of the pair. | `80:CEAB`, `80:CEF1` |
| Global WRAM | $00EB | 1 | Queue count used with selector offset four. | `80:D8DA`, `80:D8EB` |
| Global WRAM | $07C0 | 64 | Up to 32 direct-page words in the selected queue. | `80:D8E6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9F2` | `14 FA` | `80` | `80:FA14` | `80:D157` | Player effect $04 dispatch word. |
| `80:FA15` | `E7 84 01` | encoded | `01:84E7` | `80:FA14` | Player effect $04 JSL operand including the target bank. |
| `80:F91F` | `86 F9` | `80` | `80:F986` | `80:D104` | Weapon producer dispatch word. |
| `80:F987` | `81 91 01` | encoded | `01:9181` | `80:F986` | Weapon producer JSL operand including the target bank. |
| `80:F93D` | `86 F9` | `80` | `80:F986` | `80:D104` | Weapon ID $18 shares the producer bridge. |
| `80:F943` | `86 F9` | `80` | `80:F986` | `80:D104` | Weapon ID $1B shares the producer bridge. |
| `80:F945` | `86 F9` | `80` | `80:F986` | `80:D104` | Weapon ID $1C shares the producer bridge. |
| `80:F949` | `86 F9` | `80` | `80:F986` | `80:D104` | Weapon ID $1E shares the producer bridge. |
| `01:918D` | `99 91` | `01` | `01:9199` | `01:918A` | Parameter zero weapon lifecycle $00. |
| `01:918F` | `6B 92` | `01` | `01:926B` | `01:918A` | Parameter zero weapon lifecycle $02. |
| `01:9191` | `BC 93` | `01` | `01:93BC` | `01:918A` | Parameter zero weapon lifecycle $04. |
| `01:9193` | `BC 93` | `01` | `01:93BC` | `01:918A` | Parameter zero weapon lifecycle $06. |
| `01:9195` | `BC 93` | `01` | `01:93BC` | `01:918A` | Parameter zero weapon lifecycle $08. |
| `01:9197` | `C6 93` | `01` | `01:93C6` | `01:918A` | Parameter zero weapon lifecycle $0A. |
| `01:9281` | `89 92` | `01` | `01:9289` | `01:9276` | Weapon action $00. |
| `01:9283` | `D1 92` | `01` | `01:92D1` | `01:9276` | Weapon action $02. |
| `01:9285` | `14 93` | `01` | `01:9314` | `01:9276` | Weapon action $04. |
| `01:9287` | `83 93` | `01` | `01:9383` | `01:9276` | Weapon action $06. |
| `01:9319` | `1F 93` | `01` | `01:931F` | `01:9316` | Action four subaction $00. |
| `01:931B` | `3F 93` | `01` | `01:933F` | `01:9316` | Action four subaction $02. |
| `01:931D` | `72 93` | `01` | `01:9372` | `01:9316` | Action four subaction $04. |
| `80:D893` | `DA D8` | `80` | `80:D8DA` | `80:D88C` | Queue word selected by the effect byte +$12 = $04. |
| `01:84FB` | `42 CB 08` | encoded | `08:CB42` | `01:84FA` | Velocity random draw including the encoded bank. |
| `01:8518` | `90 C6 08` | encoded | `08:C690` | `01:8517` | Initial sequence selection including the encoded bank. |
| `01:8523` | `5C DB 00` | encoded | `00:DB5C` | `01:8522` | Terminal cleanup tail transfer including the encoded bank. |
| `01:8527` | `73 C6 08` | encoded | `08:C673` | `01:8526` | Sequence step including the encoded bank. |
| `01:852B` | `AF D9 00` | encoded | `00:D9AF` | `01:852A` | Constant velocity integrator including the encoded bank. |
| `01:8535` | `59 D8 00` | encoded | `00:D859` | `01:8534` | Odd-tick visibility tail transfer including the encoded bank. |
| `01:935E` | `57 D9 00` | encoded | `00:D957` | `01:935D` | Positive horizontal acceleration including the encoded bank. |
| `01:9364` | `74 D9 00` | encoded | `00:D974` | `01:9363` | Negative horizontal acceleration including the encoded bank. |
| `01:9534` | `B1 DA 00` | encoded | `00:DAB1` | `01:9533` | Effect slot request including the encoded bank. |
| `01:9549` | `42 CB 08` | encoded | `08:CB42` | `01:9548` | X displacement draw including the encoded bank. |
| `01:9556` | `42 CB 08` | encoded | `08:CB42` | `01:9555` | Y displacement draw including the encoded bank. |
| `80:D13C` | `59 D8 00` | encoded | `00:D859` | `80:D13B` | Alternate marker refresh including the encoded bank. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D153

Bank $80 Player effect $04 dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D153   8   8   LDA $0A           ; Read the live slot ID from direct page, double into X and index the program-bank word table.
80:D155   8   8   ASL A
80:D156   8   8   TAX
80:D157   8   8   JMP ($F9EA,X)     ; ID $04 uses the word at $80F9F2.
```

### 80:FA14

Player effect $04 long-call bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FA14   8   8   JSL $0184E7       ; Call the original controller, retaining the current direct page.
80:FA18   8   8   RTS               ; The controller uses RTL and this bridge returns locally.
```

### 01:84E7

Initialization falls through into the first timer decrement

```asm
; Source    M   X   Instruction       Interpretation
01:84E7   8   8   LDX $01
01:84E9   8   8   BNE $01:851B      ; Any nonzero +$01 skips setup.
01:84EB   8   8   INC $01           ; The ordinary entry changes zero to one.
01:84ED   8   8   INC $0A0D         ; Increment the shared counter once on initialization.
01:84F0   8   8   STZ $18           ; Clear local +$18.
01:84F2   8   8   LDA #$04
01:84F4   8   8   STA $12           ; Use queue offset four.
01:84F6   8   8   REP #$20
01:84F8  16   8   STZ $1A           ; Clear both bytes of horizontal velocity.
01:84FA  16   8   JSL $08CB42       ; Draw a random value with M16. The subroutine restores P.
01:84FE  16   8   AND #$00FF
01:8501  16   8   CLC
01:8502  16   8   ADC #$0100        ; Add $0100 to the low random byte.
01:8505  16   8   EOR #$FFFF
01:8508  16   8   INC A
01:8509  16   8   STA $1C           ; Negate the sum, giving upward velocity -256 through -511 in raw units.
01:850B  16   8   SEP #$20
01:850D   8   8   LDA #$3C
01:850F   8   8   STA $10           ; Set the lifetime to decimal 60.
01:8511   8   8   LDA #$48
01:8513   8   8   STA $16           ; Install sequence group $48.
01:8515   8   8   LDA #$11
01:8517   8   8   JSL $08C690       ; Select sequence $11. Its first advance occurs on this same update.
01:851B   8   8   DEC $10           ; Predecrement on every execution, including initialization.
01:851D   8   8   BNE $01:8526      ; Only a nonzero remainder moves or attempts admission.
01:851F   8   8   DEC $0A0D         ; Balance the shared count on update 60.
01:8522   8   8   JML $00DB5C       ; Transfer directly to slot cleanup. Its RTL returns to the bridge.
```

### 01:8526

Surviving effect update

```asm
; Source    M   X   Instruction       Interpretation
01:8526   8   8   JSL $08C673       ; Step the sequence first.
01:852A   8   8   JSL $00D9AF       ; Apply signed velocity with no acceleration. Negative upward velocity increases Y.
01:852E   8   8   LDA $09CC
01:8531   8   8   LSR A             ; Move the global tick low bit into carry.
01:8532   8   8   BCC $01:8538      ; Even ticks return with no visibility call.
01:8534   8   8   JML $00D859       ; Odd ticks transfer to the common camera test after movement.
```

### 01:8538

Surviving effect update

```asm
; Source    M   X   Instruction       Interpretation
01:8538   8   8   RTL               ; Return to the bridge.
```

### 80:CEAB

Early scheduler position

```asm
; Source    M   X   Instruction       Interpretation
80:CEAB   8   8   LDA $1F35
80:CEAE   8   8   BNE $80:CECA      ; A nonzero $1F35 skips this early pair of passes.
80:CEB0   8   8   LDA $1F25
80:CEB3   8   8   BEQ $80:CEBA      ; Choose the normal or restricted weapon pass first.
80:CEB5   8   8   JSR $D0C2
80:CEB8   8   8   BRA $80:CEBD
```

### 80:CEBA

Early scheduler position

```asm
; Source    M   X   Instruction       Interpretation
80:CEBA   8   8   JSR $D0A0
80:CEBD   8   8   LDA $1F25
80:CEC0   8   8   BEQ $80:CEC7      ; Read $1F25 again before selecting the effect pass.
80:CEC2   8   8   JSR $D124         ; Restricted effects.
80:CEC5   8   8   BRA $80:CECA
```

### 80:CEC7

Early scheduler position

```asm
; Source    M   X   Instruction       Interpretation
80:CEC7   8   8   JSR $D107         ; Ordinary effects.
```

### 80:CEF1

Late scheduler position

```asm
; Source    M   X   Instruction       Interpretation
80:CEF1   8   8   LDA $1F35
80:CEF4   8   8   BEQ $80:CF10      ; Read $1F35 again after the intervening groups. Zero skips the late pair.
80:CEF6   8   8   LDA $1F25
80:CEF9   8   8   BEQ $80:CF00      ; Schedule the weapon group before its effects.
80:CEFB   8   8   JSR $D0C2
80:CEFE   8   8   BRA $80:CF03
```

### 80:CF00

Late scheduler position

```asm
; Source    M   X   Instruction       Interpretation
80:CF00   8   8   JSR $D0A0
80:CF03   8   8   LDA $1F25
80:CF06   8   8   BEQ $80:CF0D      ; Use the current $1F25 value for the second group.
80:CF08   8   8   JSR $D124         ; Restricted effects.
80:CF0B   8   8   BRA $80:CF10
```

### 80:CF0D

Late scheduler position

```asm
; Source    M   X   Instruction       Interpretation
80:CF0D   8   8   JSR $D107         ; Ordinary effects.
```

### 80:D107

Ordinary effect pool iteration

```asm
; Source    M   X   Instruction       Interpretation
80:D107   8   8   REP #$20
80:D109  16   8   LDA #$0B48        ; Start at $0B48, selecting each address as direct page.
80:D10C  16   8   TCD
80:D10D  16   8   SEP #$30          ; Restore byte A and indexes before every slot.
80:D10F   8   8   LDA $00
80:D111   8   8   BEQ $80:D116      ; Any nonzero status reaches the local dispatcher.
80:D113   8   8   JSR $D14D
80:D116   8   8   REP #$21
80:D118  16   8   TDC
80:D119  16   8   ADC #$0020        ; Step by $20 bytes.
80:D11C  16   8   CMP #$0CC8        ; The exclusive limit $0CC8 yields twelve slots.
80:D11F  16   8   BCC $80:D10C
80:D121  16   8   SEP #$30
80:D123   8   8   RTS
```

### 80:D124

Restricted effect iteration

```asm
; Source    M   X   Instruction       Interpretation
80:D124   8   8   REP #$20
80:D126  16   8   LDA #$0B48
80:D129  16   8   TCD
80:D12A  16   8   SEP #$30
80:D12C   8   8   LDA $00
80:D12E   8   8   BEQ $80:D13F      ; Zero status skips the slot.
80:D130   8   8   BPL $80:D137      ; Positive status bypasses the lifecycle. Negative status still executes.
80:D132   8   8   JSR $D14D
80:D135   8   8   BRA $80:D13F
```

### 80:D137

Restricted effect iteration

```asm
; Source    M   X   Instruction       Interpretation
80:D137   8   8   LDA $0E
80:D139   8   8   BPL $80:D13F      ; Refresh positive slots only for a previously set admission bit.
80:D13B   8   8   JSL $00D859       ; This path can recheck visibility without decrementing the lifetime.
80:D13F   8   8   REP #$21
80:D141  16   8   TDC
80:D142  16   8   ADC #$0020
80:D145  16   8   CMP #$0CC8        ; Same exclusive end and stride.
80:D148  16   8   BCC $80:D129
80:D14A  16   8   SEP #$30
80:D14C   8   8   RTS
```

### 80:D14D

Effect preamble

```asm
; Source    M   X   Instruction       Interpretation
80:D14D   8   8   SEP #$20
80:D14F   8   8   LDA #$80
80:D151   8   8   TRB $0E           ; Clear only the marker high bit before entering the controller.
```

### 80:DAB1

Effect allocation search

```asm
; Source    M   X   Instruction       Interpretation
80:DAB1   8   8   REP #$30
80:DAB3  16  16   LDX #$0B48        ; Examine the same twelve slots in ascending order.
80:DAB6  16  16   LDA $0000,X
80:DAB9  16  16   BEQ $80:DAFF      ; A free slot has a zero leading word.
80:DABB  16  16   TXA
80:DABC  16  16   CLC
80:DABD  16  16   ADC #$0020
80:DAC0  16  16   TAX
80:DAC1  16  16   CPX #$0CC8        ; Stop before $0CC8.
80:DAC4  16  16   BCC $80:DAB6
80:DAC6  16  16   SEP #$20
80:DAC8   8  16   LDA #$01          ; Failure returns one, Z clear, M8 and X16.
80:DACA   8  16   RTL
```

### 80:DAFF

Effect allocation success

```asm
; Source    M   X   Instruction       Interpretation
80:DAFF  16  16   SEP #$22          ; Force M8 and Z set, retaining X16 as the free slot address.
80:DB01   8  16   RTL
```

### 80:DB5C

Effect expiry

```asm
; Source    M   X   Instruction       Interpretation
80:DB5C   8   8   REP #$20
80:DB5E  16   8   STZ $00           ; Clear activity and lifecycle.
80:DB60  16   8   STZ $02           ; Clear both action bytes.
80:DB62  16   8   STZ $0E           ; Clear marker and sequence flags. Position and velocity survive slot cleanup.
80:DB64  16   8   SEP #$20
80:DB66   8   8   RTL               ; RTL resumes the local RTS at $80:FA18.
```

### 80:D0A0

Ordinary weapon producer pool

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; The producer uses the separate weapon pool at $10D8.
80:D0A5  16   8   TCD
80:D0A6  16   8   SEP #$30
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF
80:D0AC   8   8   JSR $D0F0         ; Visit the live slot before scanning the effects.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A change of $1F25 can switch passes during iteration.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040
80:D0BA  16   8   CMP #$1318        ; Nine slots at stride $40.
80:D0BD  16   8   BCC $80:D0A5
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0F0

Weapon preamble

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Save the integer origin for the active pass.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24
80:D0FA  16   8   SEP #$20
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear the marker high bit before weapon dispatch.
```

### 80:D100

Bank $80 Weapon producer dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D100   8   8   LDA $0A           ; Read the live slot ID from direct page, double into X and index the program-bank word table.
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; ID $09 uses the word at $80F91F.
```

### 80:F986

Weapon producer long-call bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F986   8   8   JSL $019181       ; Call the original controller, retaining the current direct page.
80:F98A   8   8   RTS               ; The controller uses RTL and this bridge returns locally.
```

### 01:9181

Weapon producer branch

```asm
; Source    M   X   Instruction       Interpretation
01:9181   8   8   LDA $0B
01:9183   8   8   BEQ $01:9188      ; Parameter zero uses the lifecycle described here.
01:9185   8   8   JMP $93CD         ; A nonzero parameter selects a different path.
```

### 01:9188

Weapon producer branch

```asm
; Source    M   X   Instruction       Interpretation
01:9188   8   8   LDX $01
01:918A   8   8   JMP ($918D,X)     ; Use the lifecycle byte as a word offset.
```

### 01:9199

Producer early rejection

```asm
; Source    M   X   Instruction       Interpretation
01:9199   8   8   LDA $0A61
01:919C   8   8   BEQ $01:91C0      ; Only a zero global byte continues initialization.
01:919E   8   8   DEC $0A0D         ; Balance the shared count on this exit and on rejected stage selectors.
01:91A1   8   8   REP #$20
01:91A3  16   8   LDA $AF2E
01:91A6  16   8   STA $0000
01:91A9  16   8   JSL $08E2BA
01:91AD  16   8   LDA $1FBE
01:91B0  16   8   CLC
01:91B1  16   8   ADC $0000
01:91B4  16   8   ORA #$C000
01:91B7  16   8   STA $1FBE
01:91BA  16   8   SEP #$20
01:91BC   8   8   JML $00DB67       ; Use the larger record cleanup.
```

### 01:91C0

Weapon origin for the effect-emitting state

```asm
; Source    M   X   Instruction       Interpretation
01:91C0   8   8   LDA #$02
01:91C2   8   8   STA $01           ; Set lifecycle two.
01:91C4   8   8   LDA #$FF
01:91C6   8   8   STA $10
01:91C8   8   8   STZ $30
01:91CA   8   8   LDA #$48
01:91CC   8   8   JSL $008549       ; Request code $48 from the service.
01:91D0   8   8   LDA $1F1B
01:91D3   8   8   STA $38           ; Remember the stage selector.
01:91D5   8   8   CMP #$05
01:91D7   8   8   BEQ $01:919E      ; Selectors five and six take the rejection path.
01:91D9   8   8   CMP #$06
01:91DB   8   8   BEQ $01:919E
01:91DD   8   8   TAX
01:91DE   8   8   LDA $B735,X
01:91E1   8   8   STA $37           ; Read a stage-specific timer.
01:91E3   8   8   LDX $38
01:91E5   8   8   LDA $B74E,X
01:91E8   8   8   STA $0A           ; DB $06 table maps selectors zero through four to IDs $09,$18,$1B,$1C,$1E. Each uses $80:F986.
01:91EA   8   8   STZ $18
01:91EC   8   8   STZ $12
01:91EE   8   8   STZ $2B           ; Clear the collision byte.
01:91F0   8   8   LDA $09E9
01:91F3   8   8   AND #$70
01:91F5   8   8   ORA #$06
01:91F7   8   8   STA $11
01:91F9   8   8   JSL $01892B
01:91FD   8   8   REP #$20
01:91FF  16   8   LDA #$0200
01:9202  16   8   BIT $10
01:9204  16   8   BVS $01:9209
01:9206  16   8   LDA #$FE00
01:9209  16   8   STA $1A           ; Install an initial signed horizontal velocity.
01:920B  16   8   LDA #$0300
01:920E  16   8   STA $1C
01:9210  16   8   LDA #$B6CD
01:9213  16   8   STA $20
01:9215  16   8   LDA #$9FEF
01:9218  16   8   STA $31
01:921A  16   8   SEP #$20
01:921C   8   8   LDA #$48
01:921E   8   8   STA $16
01:9220   8   8   JSL $08CB42       ; Draw one random bit for the sequence selector.
01:9224   8   8   AND #$01
01:9226   8   8   STA $0000
01:9229   8   8   LDA $1F1B
01:922C   8   8   CMP #$03
01:922E   8   8   BNE $01:9234      ; Only stage selector three takes this action-four setup path.
01:9230   8   8   LDA #$04
01:9232   8   8   STA $02           ; Choose the later producer action.
01:9234   8   8   LDA $1F1B
01:9237   8   8   ASL A
01:9238   8   8   CLC
01:9239   8   8   ADC $0000
01:923C   8   8   TAX
01:923D   8   8   LDA $B6DB,X
01:9240   8   8   JSL $08C690
01:9244   8   8   LDX $1F1B
01:9247   8   8   LDA $B6E9,X
01:924A   8   8   STA $1E
01:924C   8   8   STZ $1F
01:924E   8   8   LDA $1FAD
01:9251   8   8   CMP #$0E
01:9253   8   8   BNE $01:9259      ; If $1FAD equals $0E, overwrite the selected action with six.
01:9255   8   8   LDA #$06
01:9257   8   8   STA $02
01:9259   8   8   LDA $B6F0,X
01:925C   8   8   TAY
01:925D   8   8   LDX #$30
01:925F   8   8   JSL $018000
01:9263   8   8   JSL $08C9B8
01:9267   8   8   JML $00D859       ; Initial camera admission request.
```

### 01:926B

Weapon active action selection

```asm
; Source    M   X   Instruction       Interpretation
01:926B   8   8   LDA $0E
01:926D   8   8   BNE $01:9274      ; A zero remaining marker schedules lifecycle $0A.
01:926F   8   8   LDA #$0A
01:9271   8   8   STA $01
01:9273   8   8   RTL
```

### 01:9274

Weapon active action selection

```asm
; Source    M   X   Instruction       Interpretation
01:9274   8   8   LDX $02
01:9276   8   8   JSR ($9281,X)     ; Select the current action by even byte offset.
01:9279   8   8   JSL $08CD5E       ; The common continuation runs after the emission attempt.
01:927D   8   8   JML $00D859       ; Then test the weapon for camera admission.
```

### 01:9314

Action four subdispatch

```asm
; Source    M   X   Instruction       Interpretation
01:9314   8   8   LDX $03
01:9316   8   8   JMP ($9319,X)     ; Index by +$03, with emission in subaction two.
```

### 01:931F

Initialize the emission window

```asm
; Source    M   X   Instruction       Interpretation
01:931F   8   8   LDA #$02
01:9321   8   8   STA $03           ; Next subaction two.
01:9323   8   8   LDA #$14
01:9325   8   8   STA $37           ; Load 20, with no decrement on this setup visit.
01:9327   8   8   REP #$20
01:9329  16   8   LDA #$0500
01:932C  16   8   BIT $10
01:932E  16   8   BVS $01:9333
01:9330  16   8   LDA #$FB00
01:9333  16   8   STA $1A           ; Facing determines initial X velocity of plus or minus $0500.
01:9335  16   8   STZ $1C
01:9337  16   8   LDA #$4020
01:933A  16   8   STA $1E           ; Set vertical and horizontal acceleration magnitudes $20 and $40.
01:933C  16   8   SEP #$20
01:933E   8   8   RTS
```

### 01:933F

Accelerate the weapon before checking eligibility

```asm
; Source    M   X   Instruction       Interpretation
01:933F   8   8   LDA $2B
01:9341   8   8   BNE $01:9347      ; A nonzero collision byte immediately closes the window.
01:9343   8   8   DEC $37
01:9345   8   8   BNE $01:9359      ; Only nonzero results after decrement reach movement. At most 19 eligible updates.
01:9347   8   8   LDA #$04
01:9349   8   8   STA $03           ; Enter subaction four and bypass emission.
01:934B   8   8   REP #$20
01:934D  16   8   STZ $1A
01:934F  16   8   LDA #$0100
01:9352  16   8   STA $1C
01:9354  16   8   SEP #$20
01:9356   8   8   STZ $1F
01:9358   8   8   RTS
```

### 01:9359

Accelerate the weapon before checking eligibility

```asm
; Source    M   X   Instruction       Interpretation
01:9359   8   8   BIT $11
01:935B   8   8   BVC $01:9363      ; Choose the sign of the horizontal acceleration from bit six.
01:935D   8   8   JSL $00D957       ; Increase X and upward velocity and move.
01:9361   8   8   BRA $01:9367
```

### 01:9363

Accelerate the weapon before checking eligibility

```asm
; Source    M   X   Instruction       Interpretation
01:9363   8   8   JSL $00D974       ; Decrease X velocity, increase upward velocity and move.
01:9367   8   8   LDA #$03
01:9369   8   8   CMP $1D
01:936B   8   8   BPL $01:936F      ; Use the N flag of the high-byte comparison to skip or apply the $03 store.
01:936D   8   8   STA $1D
01:936F   8   8   JMP $952C         ; Tail-call the emitter. Its RTS returns to $01:9279.
```

### 01:9372

Producer leaves the window

```asm
; Source    M   X   Instruction       Interpretation
01:9372   8   8   LDA $2B
01:9374   8   8   BNE $01:937E      ; A collision switches to action two.
01:9376   8   8   JSL $00D919
01:937A   8   8   LDA $1D
01:937C   8   8   BPL $01:9382      ; Otherwise remain here while the upward velocity high byte is nonnegative.
01:937E   8   8   LDA #$02
01:9380   8   8   STA $02
01:9382   8   8   RTS
```

### 01:93C6

Separate weapon cleanup

```asm
; Source    M   X   Instruction       Interpretation
01:93C6   8   8   DEC $0A0D         ; The producer also uses the shared count. Its cleanup is independent of effect expiry.
01:93C9   8   8   JML $00DB67
```

### 01:952C

Eligibility and allocation

```asm
; Source    M   X   Instruction       Interpretation
01:952C   8   8   LDA $09CC
01:952F   8   8   AND #$03
01:9531   8   8   BNE $01:9564      ; Require both low tick bits to be zero. A skipped visit consumes no random draws.
01:9533   8   8   JSL $00DAB1       ; Allocate one $20-byte effect. Both outcomes return M8 and X16.
```

### 01:9537

Initialize the new effect slot

```asm
; Source    M   X   Instruction       Interpretation
01:9537   8  16   BNE $01:9562      ; No free slot skips creation and both random calls.
01:9539   8  16   INC $0000,X       ; Activate an initially zero header. Lifecycle remains zero.
01:953C   8  16   LDA #$04
01:953E   8  16   STA $000A,X       ; Set ID $04 in the $0B48 pool.
01:9541   8  16   LDA $11
01:9543   8  16   STA $0011,X       ; Copy the weapon flags.
01:9546   8  16   REP #$20
01:9548  16  16   JSL $08CB42       ; First random draw supplies low three bits for X.
01:954C  16  16   AND #$0007
01:954F  16  16   CLC
01:9550  16  16   ADC $05
01:9552  16  16   STA $0005,X       ; Set integer X to the post-movement weapon X plus zero through seven.
01:9555  16  16   JSL $08CB42       ; Second draw supplies a separate displacement for Y.
01:9559  16  16   AND #$0007
01:955C  16  16   CLC
01:955D  16  16   ADC $08
01:955F  16  16   STA $0008,X       ; Set integer Y likewise. Fractional bytes are not written here.
01:9562  16  16   SEP #$30          ; Return A and indexes to byte width.
01:9564   8   8   RTS
```

### 08:CB42

Random draw used by the producer and effect

```asm
; Source    M   X   Instruction       Interpretation
08:CB42  16   8   PHP               ; Save caller status. The velocity draw enters with M16/X8 and coordinate draws with M16/X16.
08:CB43  16   8   REP #$20
08:CB45  16   8   LDA $09D6
08:CB48  16   8   ASL A
08:CB49  16   8   CLC
08:CB4A  16   8   ADC $09D6         ; Form three times the seed word modulo 65536.
08:CB4D  16   8   XBA
08:CB4E  16   8   SEP #$20
08:CB50   8   8   STA $09D7         ; Write the high product byte into the high seed byte.
08:CB53   8   8   CLC
08:CB54   8   8   ADC $09D6
08:CB57   8   8   STA $09D6         ; Update the low seed byte with its previous value plus that high product byte.
08:CB5A   8   8   PLP               ; Restore the caller widths. The drawn low byte is what both callers mask.
```

### 08:CB5B

Return to the effect velocity draw

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B  16   8   RTL               ; For the coordinate draws, this same return executes with X16.
```

### 80:D957

Producer motion with positive X acceleration

```asm
; Source    M   X   Instruction       Interpretation
80:D957   8   8   PHP
80:D958   8   8   REP #$20
80:D95A  16   8   CLC
80:D95B  16   8   LDA $1E
80:D95D  16   8   AND #$00FF
80:D960  16   8   ADC $1C
80:D962  16   8   STA $1C           ; Add unsigned +$1E to upward velocity.
80:D964  16   8   SEC
80:D965  16   8   LDA $1F
80:D967  16   8   AND #$00FF
80:D96A  16   8   SBC $1A
80:D96C  16   8   EOR #$FFFF
80:D96F  16   8   INC A
80:D970  16   8   STA $1A           ; Add unsigned +$1F to horizontal velocity.
80:D972  16   8   BRA $80:D9B0      ; Enter the common integrator with status saved.
```

### 80:D974

Producer motion with negative X acceleration

```asm
; Source    M   X   Instruction       Interpretation
80:D974   8   8   PHP
80:D975   8   8   REP #$20
80:D977  16   8   CLC
80:D978  16   8   LDA $1E
80:D97A  16   8   AND #$00FF
80:D97D  16   8   ADC $1C
80:D97F  16   8   STA $1C           ; Same Y change for the opposite facing.
80:D981  16   8   CLC
80:D982  16   8   LDA $1F
80:D984  16   8   AND #$00FF
80:D987  16   8   ADC $1A
80:D989  16   8   STA $1A           ; Subtract unsigned +$1F from horizontal velocity.
80:D98B  16   8   BRA $80:D9B0      ; Enter the shared integration path.
```

### 80:D9AF

Velocity-only integration used by the effect

```asm
; Source    M   X   Instruction       Interpretation
80:D9AF   8   8   PHP               ; Save P once for this entry. The producer variants enter at the next instruction.
80:D9B0   8   8   REP #$21
80:D9B2  16   8   LDA $04
80:D9B4  16   8   ADC $1A
80:D9B6  16   8   STA $04           ; Add X velocity at fractional precision.
80:D9B8  16   8   SEP #$20
80:D9BA   8   8   LDA #$00
80:D9BC   8   8   BIT $1B
80:D9BE   8   8   BPL $80:D9C1
80:D9C0   8   8   DEC A
80:D9C1   8   8   ADC $06           ; Propagate carry with a sign extension.
80:D9C3   8   8   STA $06
80:D9C5   8   8   REP #$20
80:D9C7  16   8   SEC
80:D9C8  16   8   LDA $07
80:D9CA  16   8   SBC $1C           ; Subtract the signed upward velocity from Y.
80:D9CC  16   8   STA $07
80:D9CE  16   8   SEP #$20
80:D9D0   8   8   STZ $0000
80:D9D3   8   8   BIT $1D
80:D9D5   8   8   BPL $80:D9DA
80:D9D7   8   8   DEC $0000         ; Use $FF as the extension for negative upward velocity.
80:D9DA   8   8   LDA $09
80:D9DC   8   8   SBC $0000
80:D9DF   8   8   STA $09           ; Propagate the subtraction into the top coordinate byte.
80:D9E1   8   8   PLP               ; Restore the original widths.
```

### 80:D9E2

Motion return

```asm
; Source    M   X   Instruction       Interpretation
80:D9E2   8   8   RTL               ; Both the active effect and producer call sites shown resume in byte widths.
```

### 80:D859

Odd-tick camera admission

```asm
; Source    M   X   Instruction       Interpretation
80:D859   8   8   REP #$20
80:D85B  16   8   SEC
80:D85C  16   8   LDA $05
80:D85E  16   8   SBC $1E5D
80:D861  16   8   CLC
80:D862  16   8   ADC #$0020
80:D865  16   8   CMP #$0140        ; Unsigned comparison of X minus camera X plus 32 against 320.
80:D868  16   8   BCS $80:D879
80:D86A  16   8   SEC
80:D86B  16   8   LDA $08
80:D86D  16   8   SBC $1E60
80:D870  16   8   CLC
80:D871  16   8   ADC #$0010
80:D874  16   8   CMP #$0100        ; Unsigned comparison of Y minus camera Y plus 16 against 256.
80:D877  16   8   BCC $80:D87E
80:D879  16   8   SEP #$20
80:D87B   8   8   STZ $0E           ; Clear the marker on rejection. No retirement occurs here.
80:D87D   8   8   RTL
```

### 80:D87E

Odd-tick camera admission

```asm
; Source    M   X   Instruction       Interpretation
80:D87E   8   8   SEP #$20
80:D880   8   8   LDA #$81
80:D882   8   8   STA $0E           ; Set $81 before checking list capacity.
80:D884   8   8   SEP #$30
80:D886   8   8   LDX $12           ; The effect selected offset four.
80:D888   8   8   BPL $80:D88C
80:D88A   8   8   LDX #$0A
80:D88C   8   8   JMP ($D88F,X)     ; Use the bank-local queue word.
```

### 80:D8DA

Queue selected by effect $04

```asm
; Source    M   X   Instruction       Interpretation
80:D8DA   8   8   LDA $00EB
80:D8DD   8   8   CMP #$20
80:D8DF   8   8   BCS $80:D8EE      ; At or above 32 entries, return without appending. The marker stays set.
80:D8E1   8   8   ASL A
80:D8E2   8   8   TAX
80:D8E3   8   8   REP #$20
80:D8E5  16   8   TDC
80:D8E6  16   8   STA $07C0,X       ; Append the current direct page as a word at $07C0 plus twice the count.
80:D8E9  16   8   SEP #$20
80:D8EB   8   8   INC $00EB         ; Increment only for a successful append.
80:D8EE   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `XSharp/Engine/Entities/Weapons/X2SpecialWeapon.cs`
- `XSharp/Engine/Entities/Effects/X2SpinWheelDust.cs`

## Open questions

- The emitter has 19 movement opportunities before its normal countdown closes. With consecutive ticks and no interruption this gives four or five possible attempts. Contact, marker loss, restricted passes and pool pressure can reduce or reschedule them. A newly allocated effect can initialize on the same scheduler pass when ordinary processing reaches the effect group.
- The slot allocator checks only the leading word. The integer position writes and cleanup preserve fractional bytes. Exact positions require the inherited fractions and the ordered RNG stream. A queue marker cannot establish rendered output.
- The producer path is identified by dispatch aliases and state transitions. Other weapon branches and other indirect producers are untraced. The $F9EA pool has no direct stage-family key. Stage ID $04 in another pool cannot identify this effect.
- The Crystal Snail metadata corroborates the restricted effect pass. X2SpecialWeapon describes separate weapon-slot handling, while X2SpinWheelDust identifies a different small actor at $01:8589. No equivalent ID $04 implementation or runtime parity was established in XSharp or HunterBaseStudio.
