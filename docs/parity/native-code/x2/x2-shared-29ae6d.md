# X2 — Violen receiver row and the rotating stage-nine recipe sequence

Entry `$29:AE6D` at file offset `$14AE6D` in the unheadered image. The body at $29:A2DC and the end of action $10 at $29:A710 both set +$28 to row $1F for stage nine and $0E for all other stage bytes. The helper returns short with A holding the row, X holding the stage and C reflecting unsigned stage >= 9. N reflects the wrapped byte comparison on unequal stages and is clear on stage nine. Z is always clear. The initial action step clears the row. Its marker starts one or two 30-visit intervals. The nearby $29:AE5F (file $14AE5F) alternates stage recipes on nonterminal visits. The final visit restores the row and selects base plus two. D points at type $5A role zero, DBR=$06 and registers are byte-wide at these helpers. The external recipe reader temporarily changes D and DBR.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Violen body D | +$02 | 1 | Outer action $10, then zero or four. | `29:A3B9`, `29:A70C` |
| Violen body D | +$03 | 1 | Unscaled byte selector for five phases. | `29:A679`, `29:A68A`, `29:A6A3`, `29:A6B0`, `29:A6C1`, `29:A6EF`, `29:A70E`, `29:A727` |
| Violen body D | +$0F | 1 | Animation marker sign bit. | `29:A695`, `29:A697` |
| Violen body D | +$1C | 2 | Vertical speed cleared on entry to the landing wait. | `29:A6F1`, `29:A6F3` |
| Violen body D | +$28 | 1 | Receiver row cleared during the action and reloaded on completion. | `29:A68E`, `29:AE78` |
| Violen body D | +$2B | 1 | Bit two used as the floor signal. | `29:A6C3`, `29:A6E7`, `29:A704`, `29:A71F` |
| Violen body D | +$33 | 1 | Byte timer. Its post-decrement low bit controls alternation. | `29:A69B`, `29:A6BB`, `29:A6D1`, `29:A6FE`, `29:A731`, `29:AE61` |
| Violen body D | +$3C | 1 | Initially $FF. Subsequent bases cycle through zero, three and six. | `29:A2DA`, `29:A69D`, `29:A6B8`, `29:A6D3`, `29:A6DA`, `29:A6E5`, `29:A713`, `29:AE5F` |
| Low WRAM | $1FAD | 1 | Stage read afresh on each row selection. | `29:AE6F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:A411` | `79 A6` | `29` | `29:A679` | `29:A3BB` | Stage-nine action $10. |
| `29:A67E` | `88 A6` | `29` | `29:A688` | `29:A67B` | Substep 0. |
| `29:A680` | `95 A6` | `29` | `29:A695` | `29:A67B` | Substep 2. |
| `29:A682` | `BB A6` | `29` | `29:A6BB` | `29:A67B` | Substep 4. |
| `29:A684` | `FE A6` | `29` | `29:A6FE` | `29:A67B` | Substep 6. |
| `29:A686` | `1F A7` | `29` | `29:A71F` | `29:A67B` | Substep 8. |
| `29:A2DD` | `6D AE` | `29` | `29:AE6D` | `29:A2DC` | Install the stage row. |
| `29:A693` | `40 AC` | `29` | `29:AC40` | `29:A692` | Pass sequence one to the linked animation wrapper. |
| `29:A6A8` | `1E 85 00` | encoded | `00:851E` | `29:A6A7` | Spatial request before the step. |
| `29:A6AC` | `54 AC` | `29` | `29:AC54` | `29:A6AB` | Continue through the linked animation advance. |
| `29:A6B5` | `1E 85 00` | encoded | `00:851E` | `29:A6B4` | Send the same spatial request. |
| `29:A6CC` | `1E 85 00` | encoded | `00:851E` | `29:A6CB` | Floor contact sends $70. |
| `29:A6D7` | `00 A8 2A` | encoded | `2A:A800` | `29:A6D6` | Request old base plus one. |
| `29:A6F8` | `40 AC` | `29` | `29:AC40` | `29:A6F7` | Select linked sequence three. |
| `29:A6FC` | `5F AE` | `29` | `29:AE5F` | `29:A6FB` | Use the post-decrement parity. |
| `29:A711` | `6D AE` | `29` | `29:AE6D` | `29:A710` | Resample the stage and restore the receiver row. |
| `29:A718` | `00 A8 2A` | encoded | `2A:A800` | `29:A717` | Request current base plus two. |
| `29:A71D` | `5F AE` | `29` | `29:AE5F` | `29:A71C` | Tail-call the helper on nonterminal visits. |
| `29:A72C` | `1E 85 00` | encoded | `00:851E` | `29:A72B` | Request $70. |
| `29:A736` | `40 AC` | `29` | `29:AC40` | `29:A735` | Select linked sequence zero. |
| `29:A739` | `19 D9 00` | encoded | `00:D919` | `29:A738` | Call the movement service without decrementing +$33. |
| `29:AE69` | `00 A8 2A` | encoded | `2A:A800` | `29:AE68` | Clear both anchors and execute the stage recipe. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:A2D8

Setup after common initialization.

```asm
; Source    M   X   Instruction       Interpretation
29:A2D8   8   8   LDA #$FF
29:A2DA   8   8   STA $3C           ; Negative sentinel for the first cycle.
29:A2DC   8   8   JSR $AE6D         ; Install the stage row.
```

### 29:AE6D

Receiver row selection.

```asm
; Source    M   X   Instruction       Interpretation
29:AE6D   8   8   LDA #$0E          ; Default row fourteen.
29:AE6F   8   8   LDX $1FAD         ; Stage as a byte.
29:AE72   8   8   CPX #$09
29:AE74   8   8   BNE $29:AE78      ; Only exactly nine substitutes the other row.
29:AE76   8   8   LDA #$1F          ; Fortress row 31.
29:AE78   8   8   STA $28           ; Return with N and Z from the selected nonzero value or the unequal compare. C is the stage comparison.
29:AE7A   8   8   RTS
```

### 29:A3B9

Outer action dispatcher from the existing volley review.

```asm
; Source    M   X   Instruction       Interpretation
29:A3B9   8   8   LDX $02
29:A3BB   8   8   JSR ($A401,X)     ; The word at offset $10 leads here.
```

### 29:A679

Action $10 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:A679   8   8   LDX $03
29:A67B   8   8   JMP ($A67E,X)     ; Unscaled substeps zero through eight.
```

### 29:A688

Substep zero.

```asm
; Source    M   X   Instruction       Interpretation
29:A688   8   8   LDA #$02
29:A68A   8   8   STA $03           ; Advance to the marker wait.
29:A68C   8   8   STZ $35           ; Clear +$35.
29:A68E   8   8   STZ $28           ; Clear the receiver row.
29:A690   8   8   LDA #$01
29:A692   8   8   JMP $AC40         ; Pass sequence one to the linked animation wrapper.
```

### 29:A695

Substep two, normal marker.

```asm
; Source    M   X   Instruction       Interpretation
29:A695   8   8   LDA $0F
29:A697   8   8   BPL $29:A6AB      ; Advance animation while marker bit seven is clear.
29:A699   8   8   LDA #$1E
29:A69B   8   8   STA $33           ; Set timer 30.
29:A69D   8   8   LDA $3C
29:A69F   8   8   BMI $29:A6AE      ; Negative base takes the short first-cycle route.
29:A6A1   8   8   LDA #$04
29:A6A3   8   8   STA $03           ; Start the first countdown.
29:A6A5   8   8   LDA #$70
29:A6A7   8   8   JSL $00851E       ; Spatial request before the step.
29:A6AB   8   8   JMP $AC54         ; Continue through the linked animation advance.
```

### 29:A6AE

First-cycle marker.

```asm
; Source    M   X   Instruction       Interpretation
29:A6AE   8   8   LDA #$06
29:A6B0   8   8   STA $03           ; Skip to substep six.
29:A6B2   8   8   LDA #$70
29:A6B4   8   8   JSL $00851E       ; Send the same spatial request.
29:A6B8   8   8   STZ $3C           ; Reset the negative sentinel to zero.
29:A6BA   8   8   RTS
```

### 29:A6BB

Substep four countdown and rotation.

```asm
; Source    M   X   Instruction       Interpretation
29:A6BB   8   8   DEC $33
29:A6BD   8   8   BNE $29:A6FB      ; Nonzero takes the alternating helper.
29:A6BF   8   8   LDA #$06
29:A6C1   8   8   STA $03           ; Tentatively select substep six.
29:A6C3   8   8   LDA $2B
29:A6C5   8   8   BIT #$04
29:A6C7   8   8   BEQ $29:A6CF      ; Skip the spatial request off the floor.
29:A6C9   8   8   LDA #$70
29:A6CB   8   8   JSL $00851E       ; Floor contact sends $70.
29:A6CF   8   8   LDA #$1E
29:A6D1   8   8   STA $33           ; Reload 30.
29:A6D3   8   8   LDA $3C
29:A6D5   8   8   INC A
29:A6D6   8   8   JSL $2AA800       ; Request old base plus one.
29:A6DA   8   8   LDA $3C
29:A6DC   8   8   CLC
29:A6DD   8   8   ADC #$03          ; Advance by a triplet.
29:A6DF   8   8   CMP #$09
29:A6E1   8   8   BCC $29:A6E5      ; Wrap at nine.
29:A6E3   8   8   LDA #$00
29:A6E5   8   8   STA $3C           ; Keep base zero, three or six.
29:A6E7   8   8   LDA $2B
29:A6E9   8   8   BIT #$04
29:A6EB   8   8   BNE $29:A6FA      ; Remain on substep six if grounded.
29:A6ED   8   8   LDA #$08
29:A6EF   8   8   STA $03           ; Otherwise wait in substep eight.
29:A6F1   8   8   STZ $1C           ; Clear both bytes of vertical speed.
29:A6F3   8   8   STZ $1D
29:A6F5   8   8   LDA #$03
29:A6F7   8   8   JMP $AC40         ; Select linked sequence three.
```

### 29:A6FA

Grounded branch.

```asm
; Source    M   X   Instruction       Interpretation
29:A6FA   8   8   RTS               ; Return with the new base active.
```

### 29:A6FB

Alternation on substep four.

```asm
; Source    M   X   Instruction       Interpretation
29:A6FB   8   8   JMP $AE5F         ; Use the post-decrement parity.
```

### 29:A6FE

Substep six countdown and receiver restore.

```asm
; Source    M   X   Instruction       Interpretation
29:A6FE   8   8   DEC $33
29:A700   8   8   BNE $29:A71C      ; Nonzero goes to the same alternating helper.
29:A702   8   8   LDX #$00
29:A704   8   8   LDA $2B
29:A706   8   8   BIT #$04
29:A708   8   8   BNE $29:A70C      ; Select action zero on floor contact.
29:A70A   8   8   LDX #$04          ; Otherwise choose four.
29:A70C   8   8   STX $02
29:A70E   8   8   STZ $03           ; Clear the substep.
29:A710   8   8   JSR $AE6D         ; Resample the stage and restore the receiver row.
29:A713   8   8   LDA $3C
29:A715   8   8   INC A
29:A716   8   8   INC A
29:A717   8   8   JSL $2AA800       ; Request current base plus two.
29:A71B   8   8   RTS
```

### 29:A71C

Alternation on substep six.

```asm
; Source    M   X   Instruction       Interpretation
29:A71C   8   8   JMP $AE5F         ; Tail-call the helper on nonterminal visits.
```

### 29:A71F

Substep eight, landing.

```asm
; Source    M   X   Instruction       Interpretation
29:A71F   8   8   LDA $2B
29:A721   8   8   BIT #$04
29:A723   8   8   BEQ $29:A738      ; Continue motion until floor contact.
29:A725   8   8   LDA #$06
29:A727   8   8   STA $03           ; Resume substep six.
29:A729   8   8   LDA #$70
29:A72B   8   8   JSL $00851E       ; Request $70.
29:A72F   8   8   LDA #$1E
29:A731   8   8   STA $33           ; Seed another full countdown.
29:A733   8   8   LDA #$00
29:A735   8   8   JMP $AC40         ; Select linked sequence zero.
```

### 29:A738

Substep eight, still airborne.

```asm
; Source    M   X   Instruction       Interpretation
29:A738   8   8   JSL $00D919       ; Call the movement service without decrementing +$33.
29:A73C   8   8   RTS
```

### 29:AE5F

Shared recipe selection.

```asm
; Source    M   X   Instruction       Interpretation
29:AE5F   8   8   LDX $3C           ; Start at base.
29:AE61   8   8   LDA $33
29:AE63   8   8   LSR A             ; Carry receives bit zero of the countdown.
29:AE64   8   8   BCC $29:AE67      ; Even selects base.
29:AE66   8   8   INX               ; Odd selects base plus one.
29:AE67   8   8   TXA
29:AE68   8   8   JSL $2AA800       ; Clear both anchors and execute the stage recipe.
29:AE6C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-actor-42.md`
- `docs/parity/native-code/x2/x2-actor-4f.md`
- `docs/bosses/X2.md`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `tools/parity/test_x2_banks15_29.py`

## Open questions

- Regression checks stages zero through thirteen, both floor conditions and both signs of the initial selector. The negative value $FF from initialization chooses substep six directly and sets base zero. A later nonnegative selector enters substep four. The first countdown then rotates 0 to 3, 3 to 6 or 6 to 0. Without floor contact an intervening substep waits for bit two of +$2B and restarts a 30-count interval.
- Isolate $2A:A800 to record every request across the two countdowns. For all nine stage-nine selectors also run the actual reader with empty anchors and check the resulting cursor and restored D, DBR and widths. The test stops before the animation wrappers and executes $00:D919 for the airborne wait. It does not simulate a terrain change or assign a shape to the recipes.
- The X2 inventory separates roaming and fortress Violen but neither fight is registered there. The retained health byte at +$27 exposed by X2ActorDispatcher cannot determine the neighboring receiver row. Track that row independently through action $10. Verify the combat effect of row zero and the input timing of +$2B against live collisions.
