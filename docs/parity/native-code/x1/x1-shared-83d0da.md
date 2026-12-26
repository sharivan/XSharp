# X1 — Vile’s two Ride Armors, distance gates, random decisions and capture priority

X1 USA v1.0, $83:D0DA at headerless file offset $01D0DA. Intro actor $32 uses action $04. Stage $09 actor $67 enters the homologous selector at $83:E94B (file $01E94B) on action $00. Both paths use M8/X8, binary arithmetic, DBR $86 and D at the active actor, tested at $0E68. The range routine briefly sets M16 and returns X=0,2,4 for integer separations 0–31, 32–159 and 160 or more. The two actors consume the same draws, have different action offsets and compare masked player HP against four and seven respectively. Both sample player +$7E after the selected branch, including branches that already installed an attack.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Even action byte offset. $83:86F1 replaces it and clears the substep. | `83:CFB4`, `83:E866` |
| Actor direct page | +$03 | 1 | Zero sets facing and selects the first animation. A nonzero entry bypasses both operations. | `83:D0DA`, `83:D0DE`, `83:E94B`, `83:E94F` |
| Actor direct page | +$05 | 2 | Integer actor X. The distance gates discard its low fraction. | `83:D6E9`, `83:EE57` |
| Actor direct page | +$10 | 1 | Intro bit 6 selects sequence nine. Both near jump overrides set bit 7. | `83:D0E5`, `83:D10F`, `83:E97A` |
| Low WRAM | $0BAD | 2 | Player X, integer pixels. | `83:D6EC`, `83:EE5A` |
| Low WRAM | $0BCF | 1 | Player HP masked to seven bits. Gates at four in Intro and seven in the fortress. | `83:D716`, `83:EE84` |
| Low WRAM | $0C26 | 1 | Player +$7E. Its sign overrides a provisional action after all draws. | `83:D755`, `83:EEC3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:D040` | `DA D0` | `83` | `83:D0DA` | `83:CFB6` | Intro $32 action table entry for the decision. |
| `83:D0F8` | `FE D0` | `83` | `83:D0FE` | `83:D0F2` | Intro $32 near decision. |
| `83:D0FA` | `17 D1` | `83` | `83:D117` | `83:D0F2` | Intro $32 middle decision. |
| `83:D0FC` | `38 D1` | `83` | `83:D138` | `83:D0F2` | Intro $32 far decision. |
| `83:D0E1` | `05 CB` | `83` | `83:CB05` | `83:D0E0` | Intro $32 facing helper. |
| `83:D0EC` | `07 8F 84` | encoded | `84:8F07` | `83:D0EB` | Intro $32 sequence setup. |
| `83:D0F0` | `E7 D6` | `83` | `83:D6E7` | `83:D0EF` | Intro $32 integer separation. |
| `83:D0F6` | `55 D7` | `83` | `83:D755` | `83:D0F5` | Intro $32 late capture gate. |
| `83:D102` | `86 90 84` | encoded | `84:9086` | `83:D101` | Intro $32 next random value. |
| `83:D11D` | `86 90 84` | encoded | `84:9086` | `83:D11C` | Intro $32 next random value. |
| `83:D13E` | `86 90 84` | encoded | `84:9086` | `83:D13D` | Intro $32 next random value. |
| `83:D148` | `86 90 84` | encoded | `84:9086` | `83:D147` | Intro $32 next random value. |
| `83:D114` | `F1 86` | `83` | `83:86F1` | `83:D113` | Intro $32 action write and substep reset. |
| `83:D11A` | `F1 86` | `83` | `83:86F1` | `83:D119` | Intro $32 action write and substep reset. |
| `83:D12B` | `F1 86` | `83` | `83:86F1` | `83:D12A` | Intro $32 action write and substep reset. |
| `83:D13B` | `F1 86` | `83` | `83:86F1` | `83:D13A` | Intro $32 action write and substep reset. |
| `83:D156` | `F1 86` | `83` | `83:86F1` | `83:D155` | Intro $32 action write and substep reset. |
| `83:D0FF` | `14 D7` | `83` | `83:D714` | `83:D0FE` | Intro $32 provisional near action. |
| `83:D145` | `0C D7` | `83` | `83:D70C` | `83:D144` | Intro $32 far odd HP gate. |
| `83:D109` | `FE CF` | `86` | `86:CFFE` | `83:D108` | Intro $32 near jump override. |
| `83:D124` | `06 D0` | `86` | `86:D006` | `83:D123` | Intro $32 middle walk or dash. |
| `83:D14F` | `06 D0` | `86` | `86:D006` | `83:D14E` | Intro $32 far dash or walk. |
| `83:D723` | `F1 86` | `83` | `83:86F1` | `83:D722` | Intro $32 HP-selected action. |
| `83:D75D` | `F1 86` | `83` | `83:86F1` | `83:D75C` | Intro $32 capture override. |
| `83:E8C6` | `4B E9` | `83` | `83:E94B` | `83:E868` | Fortress $67 action table entry for the decision. |
| `83:E963` | `69 E9` | `83` | `83:E969` | `83:E95D` | Fortress $67 near decision. |
| `83:E965` | `82 E9` | `83` | `83:E982` | `83:E95D` | Fortress $67 middle decision. |
| `83:E967` | `A3 E9` | `83` | `83:E9A3` | `83:E95D` | Fortress $67 far decision. |
| `83:E952` | `05 CB` | `83` | `83:CB05` | `83:E951` | Fortress $67 facing helper. |
| `83:E957` | `07 8F 84` | encoded | `84:8F07` | `83:E956` | Fortress $67 sequence setup. |
| `83:E95B` | `55 EE` | `83` | `83:EE55` | `83:E95A` | Fortress $67 integer separation. |
| `83:E961` | `C3 EE` | `83` | `83:EEC3` | `83:E960` | Fortress $67 late capture gate. |
| `83:E96D` | `86 90 84` | encoded | `84:9086` | `83:E96C` | Fortress $67 next random value. |
| `83:E988` | `86 90 84` | encoded | `84:9086` | `83:E987` | Fortress $67 next random value. |
| `83:E9A9` | `86 90 84` | encoded | `84:9086` | `83:E9A8` | Fortress $67 next random value. |
| `83:E9B3` | `86 90 84` | encoded | `84:9086` | `83:E9B2` | Fortress $67 next random value. |
| `83:E97F` | `F1 86` | `83` | `83:86F1` | `83:E97E` | Fortress $67 action write and substep reset. |
| `83:E985` | `F1 86` | `83` | `83:86F1` | `83:E984` | Fortress $67 action write and substep reset. |
| `83:E996` | `F1 86` | `83` | `83:86F1` | `83:E995` | Fortress $67 action write and substep reset. |
| `83:E9A6` | `F1 86` | `83` | `83:86F1` | `83:E9A5` | Fortress $67 action write and substep reset. |
| `83:E9C1` | `F1 86` | `83` | `83:86F1` | `83:E9C0` | Fortress $67 action write and substep reset. |
| `83:E96A` | `82 EE` | `83` | `83:EE82` | `83:E969` | Fortress $67 provisional near action. |
| `83:E9B0` | `7A EE` | `83` | `83:EE7A` | `83:E9AF` | Fortress $67 far odd HP gate. |
| `83:E974` | `DC D7` | `86` | `86:D7DC` | `83:E973` | Fortress $67 near jump override. |
| `83:E98F` | `E4 D7` | `86` | `86:D7E4` | `83:E98E` | Fortress $67 middle walk or dash. |
| `83:E9BA` | `E4 D7` | `86` | `86:D7E4` | `83:E9B9` | Fortress $67 far dash or walk. |
| `83:EE91` | `F1 86` | `83` | `83:86F1` | `83:EE90` | Fortress $67 HP-selected action. |
| `83:EECB` | `F1 86` | `83` | `83:86F1` | `83:EECA` | Fortress $67 capture override. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CFFE` | `034FFE` | `83:D108` | 8 | 1 | 1 | 8 | Intro $32 near jump override. AND #$07 and TAX bound the index. |
| `86:D006` | `035006` | `83:D123` | 8 | 1 | 1 | 8 | Intro $32 middle walk or dash. AND #$07 and TAX bound the index. |
| `86:D006` | `035006` | `83:D14E` | 8 | 1 | 1 | 8 | Intro $32 far dash or walk. AND #$07 and TAX bound the index. |
| `86:D7DC` | `0357DC` | `83:E973` | 8 | 1 | 1 | 8 | Fortress $67 near jump override. AND #$07 and TAX bound the index. |
| `86:D7E4` | `0357E4` | `83:E98E` | 8 | 1 | 1 | 8 | Fortress $67 middle walk or dash. AND #$07 and TAX bound the index. |
| `86:D7E4` | `0357E4` | `83:E9B9` | 8 | 1 | 1 | 8 | Fortress $67 far dash or walk. AND #$07 and TAX bound the index. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:CFB4

Intro $32 active dispatcher. Return before its weapon and body checks.

```asm
; Source    M   X   Instruction       Interpretation
83:CFB4   8   8   LDX $02           ; Use +$02 as a byte offset. The decision path takes 4.
83:CFB6   8   8   JSR ($D03C,X)     ; JSR through the bank $83 word at $83:D040.
```

### 83:D0DA

Intro $32 initial entry and reentry.

```asm
; Source    M   X   Instruction       Interpretation
83:D0DA   8   8   LDX $03           ; A nonzero substep skips facing and sequence setup, including the increment.
83:D0DC   8   8   BNE $83:D0EF      ; Branch directly to the distance call on reentry.
83:D0DE   8   8   INC $03           ; Set the initial substep to one. The selected action clears it again.
83:D0E0   8   8   JSR $CB05         ; Set +$33 to $40 if player X is greater than or equal to actor X, otherwise zero.
83:D0E3   8   8   LDA #$02          ; Start with selector two.
83:D0E5   8   8   BIT $10           ; BIT copies bit 6 into V without changing A.
83:D0E7   8   8   BVC $83:D0EB      ; V clear keeps selector two.
83:D0E9   8   8   LDA #$09          ; With bit 6 set, take selector nine.
83:D0EB   8   8   JSL $848F07       ; Initialize the chosen group $52 sequence.
```

### 83:D0EF

Intro $32 selects one of three short routines and then tests the player.

```asm
; Source    M   X   Instruction       Interpretation
83:D0EF   8   8   JSR $D6E7         ; Return the byte offset in X with M8 restored.
83:D0F2   8   8   JSR ($D0F8,X)     ; The selected action can return through the shared action setter.
83:D0F5   8   8   JMP $D755         ; All selected actions rejoin this check of $0C26.
```

### 83:D0FE

Intro $32 near branch. The HP test sets a provisional action before consuming one draw.

```asm
; Source    M   X   Instruction       Interpretation
83:D0FE   8   8   JSR $D714         ; Start with punch $08, or shot retreat $18 below 4 HP.
83:D101   8   8   JSL $849086       ; Read the low byte from the native random routine.
83:D105   8   8   AND #$07          ; The mask limits the byte index to 0–7.
83:D107   8   8   TAX
83:D108   8   8   LDA $CFFE,X       ; Indices 0, 3 and 4 select the jump, including at low HP.
83:D10B   8   8   BEQ $83:D116      ; With Z set, keep the provisional action.
83:D10D   8   8   LDA #$80
83:D10F   8   8   TSB $10           ; Set flag $80 without clearing other bits. A later capture override leaves this flag set.
83:D111   8   8   LDA #$0A          ; Install jump $0A.
83:D113   8   8   JMP $86F1         ; Store the action, clear the substep and return to the capture test.
```

### 83:D116

Intro $32 near table zero.

```asm
; Source    M   X   Instruction       Interpretation
83:D116   8   8   RTS               ; Return with the HP-selected action.
```

### 83:D117

Intro $32 middle branch. Player HP does not participate.

```asm
; Source    M   X   Instruction       Interpretation
83:D117   8   8   LDA #$06          ; Prepare walk $06.
83:D119   8   8   JSR $86F1         ; Set the provisional action and clear +$03.
83:D11C   8   8   JSL $849086       ; Consume one random value.
83:D120   8   8   AND #$07          ; Use only the bottom three bits.
83:D122   8   8   TAX
83:D123   8   8   LDA $D006,X       ; The second table is zero only at indices 2 and 7.
83:D126   8   8   BEQ $83:D137      ; Branch over the intervening bytes on zero.
83:D128   8   8   LDA #$0E          ; Nonzero replaces walk with dash $0E.
83:D12A   8   8   JMP $86F1         ; The jump returns directly through the shared action setter.
```

### 83:D137

Intro $32 middle table zero.

```asm
; Source    M   X   Instruction       Interpretation
83:D137   8   8   RTS               ; Keep the walk.
```

### 83:D138

Intro $32 far branch, first draw.

```asm
; Source    M   X   Instruction       Interpretation
83:D138   8   8   LDA #$0E          ; Prepare dash $0E.
83:D13A   8   8   JSR $86F1         ; Set the provisional action and clear +$03.
83:D13D   8   8   JSL $849086       ; Consume the first random value.
83:D141   8   8   LSR A             ; Shift bit 0 into C.
83:D142   8   8   BCC $83:D147      ; C clear takes a second draw.
83:D144   8   8   JMP $D70C         ; Odd goes directly to combo $26 or the low-HP retreat.
```

### 83:D147

Intro $32 even first draw. The middle table now has the opposite effect.

```asm
; Source    M   X   Instruction       Interpretation
83:D147   8   8   JSL $849086       ; Consume the second value only on this path.
83:D14B   8   8   AND #$07          ; Mask the second value independently.
83:D14D   8   8   TAX
83:D14E   8   8   LDA $D006,X       ; Reuse the same eight-byte table as the middle branch.
83:D151   8   8   BEQ $83:D158      ; Leave the dash on 2 or 7.
83:D153   8   8   LDA #$06          ; Other entries switch to walk $06.
83:D155   8   8   JMP $86F1         ; Return through the action setter.
```

### 83:D158

Intro $32 far table zero.

```asm
; Source    M   X   Instruction       Interpretation
83:D158   8   8   RTS               ; Keep the dash.
```

### 83:D6E7

Intro $32 forms the magnitude of the wrapped 16-bit subtraction.

```asm
; Source    M   X   Instruction       Interpretation
83:D6E7   8   8   REP #$20          ; Keep X8 while widening A.
83:D6E9  16   8   LDA $05           ; Read the integer X coordinate without the fraction at +$04.
83:D6EB  16   8   SEC               ; Subtract without borrow.
83:D6EC  16   8   SBC $0BAD         ; Subtract the integer player X.
83:D6EF  16   8   BPL $83:D6F5      ; N clear skips the negation.
83:D6F1  16   8   EOR #$FFFF        ; Complement the difference.
83:D6F4  16   8   INC A             ; Add one. A difference of $8000 remains $8000.
83:D6F5  16   8   CMP #$0020        ; Compare the resulting word as unsigned.
83:D6F8  16   8   BCC $83:D707      ; Carry clear selects separation below 32.
83:D6FA  16   8   CMP #$00A0        ; Compare against 160.
83:D6FD  16   8   BCC $83:D703      ; Carry clear selects the middle interval.
83:D6FF  16   8   LDX #$04          ; At least 160 selects the third table word.
83:D701  16   8   BRA $83:D709      ; Keep X=4.
```

### 83:D703

Intro $32 middle offset.

```asm
; Source    M   X   Instruction       Interpretation
83:D703  16   8   LDX #$02          ; Set X=2.
83:D705  16   8   BRA $83:D709      ; Skip the near entry.
```

### 83:D707

Intro $32 near offset.

```asm
; Source    M   X   Instruction       Interpretation
83:D707  16   8   LDX #$00          ; Use the first table word.
```

### 83:D709

Intro $32 return to caller.

```asm
; Source    M   X   Instruction       Interpretation
83:D709  16   8   SEP #$20          ; Restore 8-bit A.
83:D70B   8   8   RTS               ; Return the byte offset in X.
```

### 83:D70C

Intro $32 far odd path.

```asm
; Source    M   X   Instruction       Interpretation
83:D70C   8   8   LDX #$26          ; Propose combo $26.
83:D70E   8   8   BRA $83:D716      ; Share the HP check.
```

### 83:D714

Intro $32 near default.

```asm
; Source    M   X   Instruction       Interpretation
83:D714   8   8   LDX #$08          ; Propose punch $08 and fall into the HP gate.
```

### 83:D716

Intro $32 masks the health display bit. Shared suffix from x1-actor-scrap-robo.

```asm
; Source    M   X   Instruction       Interpretation
83:D716   8   8   LDA $0BCF         ; Read player HP before another attack starts.
83:D719   8   8   AND #$7F          ; Ignore bit 7.
83:D71B   8   8   CMP #$04          ; Use a threshold of 4.
83:D71D   8   8   BCS $83:D721      ; Carry set keeps the incoming X, including exact equality.
83:D71F   8   8   LDX #$18          ; Below threshold, prepare retreat $18.
83:D721   8   8   TXA               ; Transfer the selected action to A.
83:D722   8   8   JMP $86F1         ; Tail-call the shared setter.
```

### 83:D755

Intro $32 samples capture after action selection.

```asm
; Source    M   X   Instruction       Interpretation
83:D755   8   8   LDA $0C26         ; Load player +$7E, including the bit set by $81:8ED9 after stun.
83:D758   8   8   BPL $83:D75F      ; BPL preserves every selected action when bit 7 is clear.
83:D75A   8   8   LDA #$1A          ; Negative forces capture $1A independently of the chosen action.
83:D75C   8   8   JMP $86F1         ; Clear +$03 again. The already consumed random values stay consumed.
```

### 83:D75F

Intro $32 ordinary continuation.

```asm
; Source    M   X   Instruction       Interpretation
83:D75F   8   8   RTS               ; Keep the previously selected action.
```

### 83:E866

Fortress $67 active dispatcher. Return before its weapon and body checks.

```asm
; Source    M   X   Instruction       Interpretation
83:E866   8   8   LDX $02           ; Use +$02 as a byte offset. The decision path takes 0.
83:E868   8   8   JSR ($E8C6,X)     ; JSR through the bank $83 word at $83:E8C6.
```

### 83:E94B

Fortress $67 initial entry and reentry.

```asm
; Source    M   X   Instruction       Interpretation
83:E94B   8   8   LDX $03           ; A nonzero substep skips facing and sequence setup, including the increment.
83:E94D   8   8   BNE $83:E95A      ; Branch directly to the distance call on reentry.
83:E94F   8   8   INC $03           ; Set the initial substep to one. The selected action clears it again.
83:E951   8   8   JSR $CB05         ; Set +$33 to $40 if player X is greater than or equal to actor X, otherwise zero.
83:E954   8   8   LDA #$02          ; Start with selector two.
83:E956   8   8   JSL $848F07       ; Initialize the chosen group $52 sequence.
```

### 83:E95A

Fortress $67 selects one of three short routines and then tests the player.

```asm
; Source    M   X   Instruction       Interpretation
83:E95A   8   8   JSR $EE55         ; Return the byte offset in X with M8 restored.
83:E95D   8   8   JSR ($E963,X)     ; The selected action can return through the shared action setter.
83:E960   8   8   JMP $EEC3         ; All selected actions rejoin this check of $0C26.
```

### 83:E969

Fortress $67 near branch. The HP test sets a provisional action before consuming one draw.

```asm
; Source    M   X   Instruction       Interpretation
83:E969   8   8   JSR $EE82         ; Start with punch $04, or shot retreat $14 below 7 HP.
83:E96C   8   8   JSL $849086       ; Read the low byte from the native random routine.
83:E970   8   8   AND #$07          ; The mask limits the byte index to 0–7.
83:E972   8   8   TAX
83:E973   8   8   LDA $D7DC,X       ; Indices 0, 3 and 4 select the jump, including at low HP.
83:E976   8   8   BEQ $83:E981      ; With Z set, keep the provisional action.
83:E978   8   8   LDA #$80
83:E97A   8   8   TSB $10           ; Set flag $80 without clearing other bits. A later capture override leaves this flag set.
83:E97C   8   8   LDA #$06          ; Install jump $06.
83:E97E   8   8   JMP $86F1         ; Store the action, clear the substep and return to the capture test.
```

### 83:E981

Fortress $67 near table zero.

```asm
; Source    M   X   Instruction       Interpretation
83:E981   8   8   RTS               ; Return with the HP-selected action.
```

### 83:E982

Fortress $67 middle branch. Player HP does not participate.

```asm
; Source    M   X   Instruction       Interpretation
83:E982   8   8   LDA #$02          ; Prepare walk $02.
83:E984   8   8   JSR $86F1         ; Set the provisional action and clear +$03.
83:E987   8   8   JSL $849086       ; Consume one random value.
83:E98B   8   8   AND #$07          ; Use only the bottom three bits.
83:E98D   8   8   TAX
83:E98E   8   8   LDA $D7E4,X       ; The second table is zero only at indices 2 and 7.
83:E991   8   8   BEQ $83:E9A2      ; Branch over the intervening bytes on zero.
83:E993   8   8   LDA #$0A          ; Nonzero replaces walk with dash $0A.
83:E995   8   8   JMP $86F1         ; The jump returns directly through the shared action setter.
```

### 83:E9A2

Fortress $67 middle table zero.

```asm
; Source    M   X   Instruction       Interpretation
83:E9A2   8   8   RTS               ; Keep the walk.
```

### 83:E9A3

Fortress $67 far branch, first draw.

```asm
; Source    M   X   Instruction       Interpretation
83:E9A3   8   8   LDA #$0A          ; Prepare dash $0A.
83:E9A5   8   8   JSR $86F1         ; Set the provisional action and clear +$03.
83:E9A8   8   8   JSL $849086       ; Consume the first random value.
83:E9AC   8   8   LSR A             ; Shift bit 0 into C.
83:E9AD   8   8   BCC $83:E9B2      ; C clear takes a second draw.
83:E9AF   8   8   JMP $EE7A         ; Odd goes directly to combo $18 or the low-HP retreat.
```

### 83:E9B2

Fortress $67 even first draw. The middle table now has the opposite effect.

```asm
; Source    M   X   Instruction       Interpretation
83:E9B2   8   8   JSL $849086       ; Consume the second value only on this path.
83:E9B6   8   8   AND #$07          ; Mask the second value independently.
83:E9B8   8   8   TAX
83:E9B9   8   8   LDA $D7E4,X       ; Reuse the same eight-byte table as the middle branch.
83:E9BC   8   8   BEQ $83:E9C3      ; Leave the dash on 2 or 7.
83:E9BE   8   8   LDA #$02          ; Other entries switch to walk $02.
83:E9C0   8   8   JMP $86F1         ; Return through the action setter.
```

### 83:E9C3

Fortress $67 far table zero.

```asm
; Source    M   X   Instruction       Interpretation
83:E9C3   8   8   RTS               ; Keep the dash.
```

### 83:EE55

Fortress $67 forms the magnitude of the wrapped 16-bit subtraction.

```asm
; Source    M   X   Instruction       Interpretation
83:EE55   8   8   REP #$20          ; Keep X8 while widening A.
83:EE57  16   8   LDA $05           ; Read the integer X coordinate without the fraction at +$04.
83:EE59  16   8   SEC               ; Subtract without borrow.
83:EE5A  16   8   SBC $0BAD         ; Subtract the integer player X.
83:EE5D  16   8   BPL $83:EE63      ; N clear skips the negation.
83:EE5F  16   8   EOR #$FFFF        ; Complement the difference.
83:EE62  16   8   INC A             ; Add one. A difference of $8000 remains $8000.
83:EE63  16   8   CMP #$0020        ; Compare the resulting word as unsigned.
83:EE66  16   8   BCC $83:EE75      ; Carry clear selects separation below 32.
83:EE68  16   8   CMP #$00A0        ; Compare against 160.
83:EE6B  16   8   BCC $83:EE71      ; Carry clear selects the middle interval.
83:EE6D  16   8   LDX #$04          ; At least 160 selects the third table word.
83:EE6F  16   8   BRA $83:EE77      ; Keep X=4.
```

### 83:EE71

Fortress $67 middle offset.

```asm
; Source    M   X   Instruction       Interpretation
83:EE71  16   8   LDX #$02          ; Set X=2.
83:EE73  16   8   BRA $83:EE77      ; Skip the near entry.
```

### 83:EE75

Fortress $67 near offset.

```asm
; Source    M   X   Instruction       Interpretation
83:EE75  16   8   LDX #$00          ; Use the first table word.
```

### 83:EE77

Fortress $67 return to caller.

```asm
; Source    M   X   Instruction       Interpretation
83:EE77  16   8   SEP #$20          ; Restore 8-bit A.
83:EE79   8   8   RTS               ; Return the byte offset in X.
```

### 83:EE7A

Fortress $67 far odd path.

```asm
; Source    M   X   Instruction       Interpretation
83:EE7A   8   8   LDX #$18          ; Propose combo $18.
83:EE7C   8   8   BRA $83:EE84      ; Share the HP check.
```

### 83:EE82

Fortress $67 near default.

```asm
; Source    M   X   Instruction       Interpretation
83:EE82   8   8   LDX #$04          ; Propose punch $04 and fall into the HP gate.
```

### 83:EE84

Fortress $67 masks the health display bit.

```asm
; Source    M   X   Instruction       Interpretation
83:EE84   8   8   LDA $0BCF         ; Read player HP before another attack starts.
83:EE87   8   8   AND #$7F          ; Ignore bit 7.
83:EE89   8   8   CMP #$07          ; Use a threshold of 7.
83:EE8B   8   8   BCS $83:EE8F      ; Carry set keeps the incoming X, including exact equality.
83:EE8D   8   8   LDX #$14          ; Below threshold, prepare retreat $14.
83:EE8F   8   8   TXA               ; Transfer the selected action to A.
83:EE90   8   8   JMP $86F1         ; Tail-call the shared setter.
```

### 83:EEC3

Fortress $67 samples capture after action selection.

```asm
; Source    M   X   Instruction       Interpretation
83:EEC3   8   8   LDA $0C26         ; Load player +$7E, including the bit set by $81:8ED9 after stun.
83:EEC6   8   8   BPL $83:EECD      ; BPL preserves every selected action when bit 7 is clear.
83:EEC8   8   8   LDA #$16          ; Negative forces capture $16 independently of the chosen action.
83:EECA   8   8   JMP $86F1         ; Clear +$03 again. The already consumed random values stay consumed.
```

### 83:EECD

Fortress $67 ordinary continuation.

```asm
; Source    M   X   Instruction       Interpretation
83:EECD   8   8   RTS               ; Keep the previously selected action.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-scrap-robo.md`
- `docs/parity/native-code/x1/x1-shared-83e813.md`
- `docs/parity/native-code/x1/x1-shared-84a026.md`
- `docs/parity/native-code/x1/x1-shared-8382ff.md`
- `docs/parity/native-code/x1/x1-shared-83cbb2.md`
- `docs/parity/native-code/x1/x1-shared-81b3f9.md`
- `docs/parity/native-code/x1/x1-service-819588.md`
- `tools/parity/test_x1_armor_handoff.py`
- `tools/parity/native_x1_armor_choice.py`
- `docs/parity/x1-intro/README.md`
- `tools/parity/test_x1_bank83_riders.py`
- `XSharp.Tests/IntroRoadAttackerTests.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorEncounter.cs`
- `XSharp/Engine/RNG.cs`
- `tools/parity/test_x1_armor_choice.py`

## Open questions

- Regression in test_x1_armor_choice.py. At separation 31 with raw HP $83 and draw 1, Intro selects $18. Draw 0 replaces it with $0A and sets +$10 bit 7. With player +$7E=$81 the final action is $1A in either case. In stage $09 the corresponding actions are $14, $06 and $16. A first even draw at 160 still consumes a second draw before the override.
- Measured with native_x1_armor_choice.py on the tracked C# implementation. All 96 supplied decisions with readiness clear agree after HP normalization. With readiness set, 21 of 96 decisions disagree. IntroArmorCombat.Advance tests the resulting phase against a list omitting $0A and $18. These are supplied action inputs, separate from the recorded encounter. A nonzero selector substep also skips facing on the cartridge. Check natural action returns before generalizing that case.
- The firing exit in x1-actor-scrap-robo writes action $04 at $83:D41C without taking $83:D755. In test_x1_armor_handoff.py the recorded overlap at t781 gives readiness at t812. A launch whose X alone is moved 40 pixels left overlaps at t761. Supplying that stun makes t792 ready on the firing visit while native capture still waits until t793. IntroArmorCombat.Advance instead enters $1A at t792 and skips a decision draw at t793. Moving the shot 38 pixels left aligns both entries at t793.
- The ten bytes in each copy at $83:D12D and $83:E998 lie between an unconditional jump and the return reached by a taken branch. No ordinary direct word or short branch to either start was found in bank $83. They have no execution credit here. The probes choose command inputs explicitly. They do not model combat damage, presentation or a complete emulator timeline.
- This paired comparison belongs to X1. The related X2 and X3 Ride Armor controllers have separate actors and interaction rules. No claim about their random choices follows from these two X1 dispatchers.
