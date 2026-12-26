# X1 — Three-choice title menu, idle expiry and confirmation wait

X1 USA v1.0, $80:92A2 at headerless file offset $0012A2. The common Start test follows navigation, so a direction and Start can commit the new choice together. The setup return at $80:91DC (file $0011DC), the timed confirmation and the second destination at $80:9344 (file $001344) belong to this same state machine. Setup writes only one word in the $9434 clear despite a large initial index. Confirmation hands off to a fresh campaign, a password session or the options routine.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0038 | 5 | Outer phase, submenu phase, fade latch, countdown and zero-based choice. | `80:8C56`, `80:91AA`, `80:92A0`, `80:92AA`, `80:92AE`, `80:92BD`, `80:9300`, `80:9312` |
| Low WRAM | $0070 | 4 | Fade task state and entry. | `80:89D1`, `80:89D8`, `80:9305` |
| Low WRAM | $00AC | 1 | Sampled edge byte. | `80:9271`, `80:92A2`, `80:92F0` |
| Low WRAM | $00D1 | 4 | Campaign state. | `80:9346`, `80:9348`, `80:934A`, `80:94D1`, `80:94D9` |
| Low WRAM | $0BA8 | 144 | Player record. | `80:921A`, `80:921F`, `80:9238`, `80:923E`, `80:9293`, `80:92B2`, `80:9386` |
| WRAM bank $7E | $A5FE | 2 | Only the final word implied by the initial index. | `80:943A`, `80:943D`, `80:9442` |
| WRAM bank $7E | $E800 | 1024 | Full descending clear. | `80:9451`, `80:9456` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:8C60` | `64 8C` | `80` | `80:8C64` | `80:8C58` | Offset $00. Earlier sequence. |
| `80:8C62` | `AA 91` | `80` | `80:91AA` | `80:8C58` | Offset $02. Choice controller. |
| `80:91AF` | `B5 91` | `80` | `80:91B5` | `80:91AC` | Offset $00. Setup. |
| `80:91B1` | `71 92` | `80` | `80:9271` | `80:91AC` | Offset $02. Navigation. |
| `80:91B3` | `D4 92` | `80` | `80:92D4` | `80:91AC` | Offset $04. Confirmation. |
| `80:9319` | `1F 93` | `80` | `80:931F` | `80:9316` | Offset $00. New session. |
| `80:931B` | `2B 93` | `80` | `80:932B` | `80:9316` | Offset $02. Password. |
| `80:931D` | `4F 93` | `80` | `80:934F` | `80:9316` | Offset $04. Options. |
| `80:94E3` | `E7 94` | `80` | `80:94E7` | `80:94DB` | Offset $00. New session. |
| `80:94E5` | `3F 95` | `80` | `80:953F` | `80:94DB` | Offset $02. Campaign mode. |
| `80:8C5C` | `00 81` | `80` | `80:8100` | `80:8C5B` | Suspend until next visit. |
| `80:8C76` | `8B 88` | `80` | `80:888B` | `80:8C75` | Queue command $F1. |
| `80:91BE` | `4E 81` | `80` | `80:814E` | `80:91BD` | Release tasks selected by $1E. |
| `80:91C1` | `95 89` | `80` | `80:8995` | `80:91C0` | Fade and request blanking. |
| `80:91C9` | `90 8B` | `80` | `80:8B90` | `80:91C8` | Reset window zero. |
| `80:91CE` | `90 8B` | `80` | `80:8B90` | `80:91CD` | Reset window one. |
| `80:91D1` | `1B 89` | `80` | `80:891B` | `80:91D0` | Display reset. |
| `80:91D4` | `55 DB` | `80` | `80:DB55` | `80:91D3` | Clear gameplay work area. |
| `80:91D7` | `CB 8B` | `80` | `80:8BCB` | `80:91D6` | Reset HDMA. |
| `80:91DA` | `45 8A` | `80` | `80:8A45` | `80:91D9` | Hide sprites and wait. |
| `80:91E0` | `2D B1` | `80` | `80:B12D` | `80:91DF` | Clear $7F:8000..83FF. |
| `80:91E3` | `48 94` | `80` | `80:9448` | `80:91E2` | Clear $7E:E800..EBFF. |
| `80:91E6` | `34 94` | `80` | `80:9434` | `80:91E5` | Clear only $7E:A5FE..A5FF. |
| `80:91ED` | `00 80 82` | encoded | `82:8000` | `80:91EC` | Request X=$10, Y=0. |
| `80:91F3` | `11 80 82` | encoded | `82:8011` | `80:91F2` | Palette selector $12. |
| `80:91FB` | `00 80 82` | encoded | `82:8000` | `80:91FA` | Request X=$30, Y=$40. |
| `80:9201` | `01 B3` | `80` | `80:B301` | `80:9200` | Staged transfer selector $20. |
| `80:9204` | `00 81` | `80` | `80:8100` | `80:9203` | Wait before player setup. |
| `80:920F` | `2E 81 81` | encoded | `81:812E` | `80:920E` | First player update. |
| `80:9223` | `2E 81 81` | encoded | `81:812E` | `80:9222` | Second player update. |
| `80:925A` | `85 D5` | `80` | `80:D585` | `80:9259` | Prepare the display. |
| `80:925F` | `E1 89` | `80` | `80:89E1` | `80:925E` | Append inline selector four. |
| `80:9264` | `E1 89` | `80` | `80:89E1` | `80:9263` | Append selector $10 for choice zero. |
| `80:9267` | `5D 93` | `80` | `80:935D` | `80:9266` | Submit the palette and transfer sequence with waits. |
| `80:926A` | `73 89` | `80` | `80:8973` | `80:9269` | Raise brightness. |
| `80:929C` | `E1 89` | `80` | `80:89E1` | `80:929B` | Append selector $10 plus choice. |
| `80:92B7` | `85 D5` | `80` | `80:D585` | `80:92B6` | Prepare display. |
| `80:92BA` | `86 90 84` | encoded | `84:9086` | `80:92B9` | Advance the random state. |
| `80:92CF` | `73 88` | `80` | `80:8873` | `80:92CE` | Queue $F6 with parameter four. |
| `80:92D2` | `95 89` | `80` | `80:8995` | `80:92D1` | Fade back to blanking through the wait helper. |
| `80:92DA` | `2E 81 81` | encoded | `81:812E` | `80:92D9` | Player update. |
| `80:92E0` | `F3 D3` | `80` | `80:D3F3` | `80:92DF` | Update the eight $40-byte slots starting at $1228. |
| `80:92E3` | `50 D4` | `80` | `80:D450` | `80:92E2` | Update the twelve $20-byte slots starting at $0C98. |
| `80:92E8` | `85 D5` | `80` | `80:D585` | `80:92E7` | Prepare display even while waiting. |
| `80:9303` | `CF 89` | `80` | `80:89CF` | `80:9302` | Install fade worker at slot $70. |
| `80:89D9` | `3B 81` | `80` | `80:813B` | `80:89D8` | Register entry $89DB. |
| `80:89DC` | `95 89` | `80` | `80:8995` | `80:89DB` | Request blanking. |
| `80:89DF` | `F8 80` | `80` | `80:80F8` | `80:89DE` | Finish the worker. |
| `80:930B` | `81 93` | `80` | `80:9381` | `80:930A` | Clear the player record. |
| `80:9310` | `73 88` | `80` | `80:8873` | `80:930F` | Queue $F6 with parameter two. |
| `80:9329` | `D1 94` | `80` | `80:94D1` | `80:9328` | Enter campaign initialization at the complete reset. |
| `80:932E` | `90 8B` | `80` | `80:8B90` | `80:932D` | Reset window zero. |
| `80:9333` | `90 8B` | `80` | `80:8B90` | `80:9332` | Reset window one. |
| `80:9336` | `1B 89` | `80` | `80:891B` | `80:9335` | Display reset. |
| `80:9339` | `55 DB` | `80` | `80:DB55` | `80:9338` | Clear gameplay work area. |
| `80:933C` | `CB 8B` | `80` | `80:8BCB` | `80:933B` | Reset HDMA. |
| `80:933F` | `45 8A` | `80` | `80:8A45` | `80:933E` | Hide sprites and wait. |
| `80:9342` | `9B EE` | `80` | `80:EE9B` | `80:9341` | Run the password screen until it returns. |
| `80:934D` | `D9 94` | `80` | `80:94D9` | `80:934C` | Jump past initialization, preserving the value of $D4 at editor return. |
| `80:9350` | `1D EA` | `80` | `80:EA1D` | `80:934F` | Run options. |
| `80:94DF` | `00 81` | `80` | `80:8100` | `80:94DE` | Wait for the next visit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:8C4E

Task D zero, DBR $86, M8/X8, binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
80:8C4E   8   8   STZ $38           ; Reset the first three phase bytes and choice. This prefix leaves $3B alone.
80:8C50   8   8   STZ $39
80:8C52   8   8   STZ $3A
80:8C54   8   8   STZ $3C
80:8C56   8   8   LDX $38
80:8C58   8   8   JSR ($8C60,X)     ; Call by even byte offset.
80:8C5B   8   8   JSR $8100         ; Suspend until next visit.
80:8C5E   8   8   BRA $80:8C56      ; Re-read the outer state.
```

### 80:8C64

Earlier sequence.

```asm
; Source    M   X   Instruction       Interpretation
80:8C64   8   8   LDX $39
80:8C66   8   8   JSR ($8C85,X)     ; Dispatch a scene by $39.
80:8C69   8   8   LDX $39
80:8C6B   8   8   BEQ $80:8C84      ; Only a nonzero resulting scene checks for Start.
80:8C6D   8   8   LDA $AC
80:8C6F   8   8   BIT #$10
80:8C71   8   8   BEQ $80:8C84      ; No edge leaves these phase bytes intact.
80:8C73   8   8   LDA #$F1
80:8C75   8   8   JSR $888B         ; Queue command $F1.
80:8C78   8   8   LDA #$02
80:8C7A   8   8   STA $38           ; Change to the three-choice state for the next outer visit.
80:8C7C   8   8   STZ $39           ; Clear offsets $39 through $3C.
80:8C7E   8   8   STZ $3A
80:8C80   8   8   STZ $3B
80:8C82   8   8   STZ $3C
80:8C84   8   8   RTS
```

### 80:91AA

Choice controller.

```asm
; Source    M   X   Instruction       Interpretation
80:91AA   8   8   LDX $39
80:91AC   8   8   JMP ($91AF,X)     ; Tail dispatch by $39.
```

### 80:91B5

Setup through the reset calls in x1-shared-808b90.

```asm
; Source    M   X   Instruction       Interpretation
80:91B5   8   8   LDA #$02
80:91B7   8   8   STA $39           ; Select navigation for later visits.
80:91B9   8   8   STZ $3C           ; Initial choice zero.
80:91BB   8   8   LDA #$1E
80:91BD   8   8   JSR $814E         ; Release tasks selected by $1E.
80:91C0   8   8   JSR $8995         ; Fade and request blanking.
80:91C3   8   8   STZ $0BA1
80:91C6   8   8   LDX #$00
80:91C8   8   8   JSR $8B90         ; Reset window zero.
80:91CB   8   8   LDX #$01
80:91CD   8   8   JSR $8B90         ; Reset window one.
80:91D0   8   8   JSR $891B         ; Display reset.
80:91D3   8   8   JSR $DB55         ; Clear gameplay work area.
80:91D6   8   8   JSR $8BCB         ; Reset HDMA.
80:91D9   8   8   JSR $8A45         ; Hide sprites and wait.
```

### 80:91DC

Setup continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:91DC   8   8   STZ $1F99         ; Clear global $1F99.
80:91DF   8   8   JSR $B12D         ; Clear $7F:8000..83FF.
80:91E2   8   8   JSR $9448         ; Clear $7E:E800..EBFF.
80:91E5   8   8   JSR $9434         ; Clear only $7E:A5FE..A5FF.
80:91E8   8   8   LDX #$10
80:91EA   8   8   LDY #$00
80:91EC   8   8   JSL $828000       ; Request X=$10, Y=0.
80:91F0   8   8   LDY #$12
80:91F2   8   8   JSL $828011       ; Palette selector $12.
80:91F6   8   8   LDX #$30
80:91F8   8   8   LDY #$40
80:91FA   8   8   JSL $828000       ; Request X=$30, Y=$40.
80:91FE   8   8   LDY #$20
80:9200   8   8   JSR $B301         ; Staged transfer selector $20.
80:9203   8   8   JSR $8100         ; Wait before player setup.
80:9206   8   8   STZ $0BA9
80:9209   8   8   LDA #$10
80:920B   8   8   TSB $0C26         ; Set bit four.
80:920E   8   8   JSL $81812E       ; First player update.
80:9212   8   8   STZ $0BAA         ; Clear the two subordinate player states.
80:9215   8   8   STZ $0BAB
80:9218   8   8   LDA #$04
80:921A   8   8   STA $0BD3         ; Set player +$2B to four.
80:921D   8   8   LDA #$1E
80:921F   8   8   STA $0BCF         ; Set +$27 to 30.
80:9222   8   8   JSL $81812E       ; Second player update.
80:9226   8   8   LDA #$40
80:9228   8   8   STA $0C11
80:922B   8   8   ORA #$32
80:922D   8   8   STA $0BB9         ; The OR produces $72.
80:9230   8   8   STZ $0BD7
80:9233   8   8   REP #$20
80:9235  16   8   LDA #$0020
80:9238  16   8   STA $0BAD         ; Player X = 32.
80:923B  16   8   LDA #$00A6
80:923E  16   8   STA $0BB0         ; Player Y = 166.
80:9241  16   8   STZ $0BDE
80:9244  16   8   STZ $0BDF         ; Overlapping word clears at $0BDE and $0BDF zero three bytes.
80:9247  16   8   STZ $1E4D         ; Zero both foreground coordinate words.
80:924A  16   8   STZ $1E50
80:924D  16   8   SEP #$20
80:924F   8   8   LDA #$06
80:9251   8   8   STA $1F11
80:9254   8   8   LDA #$04
80:9256   8   8   STA $1F12
80:9259   8   8   JSR $D585         ; Prepare the display.
80:925C   8   8   LDA #$04
80:925E   8   8   JSR $89E1         ; Append inline selector four.
80:9261   8   8   LDA #$10
80:9263   8   8   JSR $89E1         ; Append selector $10 for choice zero.
80:9266   8   8   JSR $935D         ; Submit the palette and transfer sequence with waits.
80:9269   8   8   JSR $8973         ; Raise brightness.
80:926C   8   8   LDA #$FF
80:926E   8   8   STA $3B           ; First idle countdown is 255.
80:9270   8   8   RTS
```

### 80:9448

First local clear.

```asm
; Source    M   X   Instruction       Interpretation
80:9448   8   8   REP #$30
80:944A  16  16   PEA $867E         ; Pop $7E now and $86 later.
80:944D  16  16   PLB
80:944E  16  16   LDX #$03FE
80:9451  16  16   STZ $E800,X       ; 512 word stores in descending order.
80:9454  16  16   DEX
80:9455  16  16   DEX
80:9456  16  16   BPL $80:9451      ; Continue through X zero.
80:9458  16  16   PLB               ; Set DBR to $86 regardless of its incoming value.
80:9459  16  16   SEP #$30
80:945B   8   8   RTS
```

### 80:9434

Second local clear.

```asm
; Source    M   X   Instruction       Interpretation
80:9434   8   8   REP #$30
80:9436  16  16   PEA $867E         ; Same DBR pair.
80:9439  16  16   PLB
80:943A  16  16   LDX #$85FE        ; X starts at $85FE with N set.
80:943D  16  16   STZ $2000,X       ; $2000 + $85FE = $A5FE.
80:9440  16  16   DEX
80:9441  16  16   DEX
80:9442  16  16   BPL $80:943D      ; After two decrements X is $85FC, still negative. BPL falls through immediately.
80:9444  16  16   PLB               ; Restore expected DBR $86. SEP narrows X to $FC.
80:9445  16  16   SEP #$30
80:9447   8   8   RTS
```

### 80:9271

Previous, also in x1-shared-8089e1.

```asm
; Source    M   X   Instruction       Interpretation
80:9271   8   8   LDA $AC
80:9273   8   8   BIT #$08          ; Bit three has priority.
80:9275   8   8   BEQ $80:9280
80:9277   8   8   LDA $3C
80:9279   8   8   DEC A
80:927A   8   8   BPL $80:928D      ; Wrap negative to two.
80:927C   8   8   LDA #$02
80:927E   8   8   BRA $80:928D      ; Use the new value.
```

### 80:9280

Next and confirm.

```asm
; Source    M   X   Instruction       Interpretation
80:9280   8   8   BIT #$24
80:9282   8   8   BEQ $80:92A2      ; Neither bit present goes directly to the Start test.
80:9284   8   8   LDA $3C
80:9286   8   8   INC A
80:9287   8   8   CMP #$03
80:9289   8   8   BNE $80:928D      ; Wrap three to zero.
80:928B   8   8   LDA #$00
80:928D   8   8   STA $3C
80:928F   8   8   TAX
80:9290   8   8   LDA $8875,X       ; Use $86:8875 + choice. Replace only low Y.
80:9293   8   8   STA $0BB0
80:9296   8   8   LDA $3C
80:9298   8   8   CLC
80:9299   8   8   ADC #$10
80:929B   8   8   JSR $89E1         ; Append selector $10 plus choice.
80:929E   8   8   LDA #$F0
80:92A0   8   8   STA $3B           ; Reset idle to 240.
80:92A2   8   8   LDA $AC           ; Both incoming paths read the same sampled edge byte again.
80:92A4   8   8   BIT #$10
80:92A6   8   8   BEQ $80:92B6      ; Start clear enters the idle update.
80:92A8   8   8   LDA #$04
80:92AA   8   8   STA $39           ; Start selects phase four.
80:92AC   8   8   LDA #$3C
80:92AE   8   8   STA $3B           ; Load 60 even on a simultaneous direction edge.
80:92B0   8   8   LDA #$02
80:92B2   8   8   STA $0C01         ; Set player +$59 to two. Return before idle display, draw or decrement.
80:92B5   8   8   RTS
```

### 80:92B6

Idle update.

```asm
; Source    M   X   Instruction       Interpretation
80:92B6   8   8   JSR $D585         ; Prepare display.
80:92B9   8   8   JSL $849086       ; Advance the random state.
80:92BD   8   8   DEC $3B           ; A navigation tick already spends one count, leaving 239. Old zero wraps to 255.
80:92BF   8   8   BEQ $80:92C2      ; Expire on a one-to-zero transition.
80:92C1   8   8   RTS
```

### 80:92C2

Expiry.

```asm
; Source    M   X   Instruction       Interpretation
80:92C2   8   8   STZ $38           ; Clear all five state bytes.
80:92C4   8   8   STZ $39
80:92C6   8   8   STZ $3A
80:92C8   8   8   STZ $3B
80:92CA   8   8   STZ $3C
80:92CC   8   8   LDY #$04
80:92CE   8   8   JSR $8873         ; Queue $F6 with parameter four.
80:92D1   8   8   JMP $8995         ; Fade back to blanking through the wait helper.
```

### 80:92D4

Confirmation loop.

```asm
; Source    M   X   Instruction       Interpretation
80:92D4   8   8   LDA #$04
80:92D6   8   8   STA $0BD3         ; Set player +$2B to four.
80:92D9   8   8   JSL $81812E       ; Player update.
80:92DD   8   8   PHP               ; Save P and D across slot visits.
80:92DE   8   8   PHD
80:92DF   8   8   JSR $D3F3         ; Update the eight $40-byte slots starting at $1228.
80:92E2   8   8   JSR $D450         ; Update the twelve $20-byte slots starting at $0C98.
80:92E5   8   8   PLD               ; Restore D zero before the countdown.
80:92E6   8   8   PLP
```

### 80:92E7

Countdown.

```asm
; Source    M   X   Instruction       Interpretation
80:92E7   8   8   JSR $D585         ; Prepare display even while waiting.
80:92EA   8   8   LDA $3B
80:92EC   8   8   BEQ $80:92FA      ; Only an old zero advances.
80:92EE   8   8   DEC $3B           ; Spend one visit.
80:92F0   8   8   LDA $00AC
80:92F3   8   8   BIT #$10
80:92F5   8   8   BEQ $80:92F9
80:92F7   8   8   STZ $3B           ; An additional Start clears the remaining delay but still returns this visit.
80:92F9   8   8   RTS
```

### 80:92FA

Wait latch.

```asm
; Source    M   X   Instruction       Interpretation
80:92FA   8   8   LDX $3A
80:92FC   8   8   BNE $80:9305      ; Nonzero already armed the fade.
80:92FE   8   8   BRA $80:9300
```

### 80:9300

Registration.

```asm
; Source    M   X   Instruction       Interpretation
80:9300   8   8   INC $3A           ; Arm once.
80:9302   8   8   JMP $89CF         ; Install fade worker at slot $70.
```

### 80:89CF

Fade wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:89CF   8   8   SEP #$30
80:89D1   8   8   LDX #$40          ; Slot offset $40.
80:89D3   8   8   LDA #$89
80:89D5   8   8   XBA
80:89D6   8   8   LDA #$DB
80:89D8   8   8   JMP $813B         ; Register entry $89DB.
```

### 80:89DB

Fade task, separate stack.

```asm
; Source    M   X   Instruction       Interpretation
80:89DB   8   8   JSR $8995         ; Request blanking.
80:89DE   8   8   JMP $80F8         ; Finish the worker.
```

### 80:9305

Await fade.

```asm
; Source    M   X   Instruction       Interpretation
80:9305   8   8   LDA $70
80:9307   8   8   BEQ $80:930A      ; Read just the low task byte. Busy returns immediately.
80:9309   8   8   RTS
```

### 80:930A

Completed fade.

```asm
; Source    M   X   Instruction       Interpretation
80:930A   8   8   JSR $9381         ; Clear the player record.
80:930D   8   8   LDY #$02
80:930F   8   8   JSR $8873         ; Queue $F6 with parameter two.
80:9312   8   8   LDA $3C
80:9314   8   8   ASL A             ; Scale choice to a byte offset.
80:9315   8   8   TAX
80:9316   8   8   JMP ($9319,X)     ; Jump through the program-bank directory.
```

### 80:9381

Player clear.

```asm
; Source    M   X   Instruction       Interpretation
80:9381   8   8   REP #$30
80:9383  16  16   LDX #$008E
80:9386  16  16   STZ $0BA8,X       ; 72 words, $0BA8..0C37.
80:9389  16  16   DEX
80:938A  16  16   DEX
80:938B  16  16   BPL $80:9386      ; Continue through X zero.
80:938D  16  16   SEP #$30
80:938F   8   8   RTS
```

### 80:931F

Choice zero.

```asm
; Source    M   X   Instruction       Interpretation
80:931F   8   8   STZ $0BA9         ; Clear three action bytes again.
80:9322   8   8   STZ $0BAA
80:9325   8   8   STZ $0BAB
80:9328   8   8   JMP $94D1         ; Enter campaign initialization at the complete reset.
```

### 80:932B

Choice one.

```asm
; Source    M   X   Instruction       Interpretation
80:932B   8   8   LDX #$00
80:932D   8   8   JSR $8B90         ; Reset window zero.
80:9330   8   8   LDX #$01
80:9332   8   8   JSR $8B90         ; Reset window one.
80:9335   8   8   JSR $891B         ; Display reset.
80:9338   8   8   JSR $DB55         ; Clear gameplay work area.
80:933B   8   8   JSR $8BCB         ; Reset HDMA.
80:933E   8   8   JSR $8A45         ; Hide sprites and wait.
80:9341   8   8   JSR $EE9B         ; Run the password screen until it returns.
80:9344   8   8   LDA #$02
80:9346   8   8   STA $D1           ; Resume campaign phase two.
80:9348   8   8   STZ $D2           ; Clear only $D2 and $D3 here.
80:934A   8   8   STZ $D3
80:934C   8   8   JMP $94D9         ; Jump past initialization, preserving the value of $D4 at editor return.
```

### 80:934F

Choice two.

```asm
; Source    M   X   Instruction       Interpretation
80:934F   8   8   JSR $EA1D         ; Run options.
80:9352   8   8   STZ $38           ; Return to the outer scene sequence with $38..3C zero.
80:9354   8   8   STZ $39
80:9356   8   8   STZ $3A
80:9358   8   8   STZ $3B
80:935A   8   8   STZ $3C
80:935C   8   8   RTS
```

### 80:94D1

Distinct campaign landing sites in x1-life-cycle.

```asm
; Source    M   X   Instruction       Interpretation
80:94D1   8   8   STZ $D1           ; Only the first choice starts with all four stores.
80:94D3   8   8   STZ $D2
80:94D5   8   8   STZ $D3
80:94D7   8   8   STZ $D4
80:94D9   8   8   LDX $D1
80:94DB   8   8   JSR ($94E3,X)     ; Dispatch a campaign phase.
80:94DE   8   8   JSR $8100         ; Wait for the next visit.
80:94E1   8   8   BRA $80:94D9
```

## Sources

- `docs/parity/native-code/x1/x1-shared-808147.md`
- `docs/parity/native-code/x1/x1-shared-808b90.md`
- `docs/parity/native-code/x1/x1-shared-8089e1.md`
- `docs/parity/native-code/x1/x1-shared-80935d.md`
- `docs/parity/native-code/x1/x1-shared-80891b.md`
- `docs/parity/native-code/x1/x1-shared-878000.md`
- `docs/parity/native-code/x1/x1-shared-80ecfb.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/X1IntroPassword.cs`
- `tools/parity/test_x1_bank80_successors.py`

## Open questions

- Regression case. Press previous, next and Start together on choice zero. Choice two and Y low $C6 win immediately, the timer becomes 60 and the random routine does not run. Press Start again on the next visit. The timer becomes zero, the fade registers one visit later and only a later visit with $70 clear may enter options.
- CampaignGameManager.OnPlayerTeleportCompleted can transfer to StageSelectionLevelId after IntroPasswordScreen finishes. BaseEngine.EnterIntroPassword uses a dedicated post-intro layout. That path has different ownership from this title confirmation, where choice one waits for the editor and then bypasses the complete campaign reset. Verify the host destination, initialized fields and timing independently.
- Tests execute the indexed choices, clears, inline queue, empty slot scans, countdown and registration. They replace initial blanking, graphics setup, player, waiting, rendering and destination calls with explicit hooks. The $D4 sentinel isolates stores after editor return. It cannot establish which value a real editor leaves there. The earlier scene directory and live task schedule remain separate. No X2 or X3 timing is inferred.
