# X2 — Grid navigation tests the unwrapped row before allowing a horizontal step

Entry `$00:EE81` at file offset `$006E81` in the unheadered image. Offset four at $00:EE07 reaches this UI phase with D=$1E58, DBR=$06, byte A and indexes. The direction helper at $00:F542 reads the raw high edge byte $00AD. Up and Down apply independently in that order. Only a resulting unsigned row below four admits Left and Right, also tested independently. The caller then masks the column to two bits and normalizes the row to the four grid rows or the fifth control row. The same scene has two sixty-visit feedback phases. Offset six leaves a count of one for exit. Offset ten lets its counter become zero before returning to the cursor phase.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scene D | +$01 | 1 | Phase after feedback initialization and timer completion. | `00:EEF1`, `00:EF0F`, `00:EF1B`, `00:EF3E` |
| Scene D | +$04 | 1 | Column, wrapped by the caller after direction tests. | `00:EE84`, `00:EE88`, `00:F55E`, `00:F564` |
| Scene D | +$07 | 1 | Row, normalized only after testing horizontal eligibility. | `00:EE8A`, `00:EE98`, `00:F549`, `00:F54F`, `00:F551` |
| Scene D | +$40 | 1 | Feedback pose selector eight or nine. | `00:EEE9`, `00:EF07` |
| Scene D | +$41 | 1 | Countdown, seeded with sixty. | `00:EEED`, `00:EF0B`, `00:EF13`, `00:EF17`, `00:EF38` |
| Low WRAM | $00AD | 1 | Direction edges on the high byte of the raw input word. | `00:F542`, `00:F557` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:EE82` | `42 F5` | `00` | `00:F542` | `00:EE81` | Call the edge-driven direction helper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:EE81

Apply motion, wrap the column and repair a negative row.

```asm
; Source    M   X   Instruction       Interpretation
00:EE81   8   8   JSR $F542         ; Call the edge-driven direction helper.
00:EE84   8   8   LDA $04
00:EE86   8   8   AND #$03          ; Reduce the column modulo four.
00:EE88   8   8   STA $04
00:EE8A   8   8   LDA $07
00:EE8C   8   8   BPL $00:EE92      ; A nonnegative row takes the upper-bound check.
00:EE8E   8   8   LDA #$04          ; Negative rows wrap to four.
00:EE90   8   8   BRA $00:EE98
```

### 00:EE92

Store the normalized row before the action phase.

```asm
; Source    M   X   Instruction       Interpretation
00:EE92   8   8   CMP #$05          ; Only nonnegative rows reach this comparison.
00:EE94   8   8   BMI $00:EE98      ; BMI here admits rows zero through four.
00:EE96   8   8   LDA #$00          ; A larger row wraps to zero.
00:EE98   8   8   STA $07           ; Commit the new row before the action boundary.
```

### 00:F542

Two independent bits on each axis.

```asm
; Source    M   X   Instruction       Interpretation
00:F542   8   8   LDA $00AD         ; Load the high byte of P1 rising edges.
00:F545   8   8   BIT #$08
00:F547   8   8   BEQ $00:F54B
00:F549   8   8   DEC $07           ; Up decrements the row.
00:F54B   8   8   BIT #$04
00:F54D   8   8   BEQ $00:F551
00:F54F   8   8   INC $07           ; Down increments even after Up.
00:F551   8   8   LDA $07
00:F553   8   8   CMP #$04
00:F555   8   8   BCS $00:F566      ; Unsigned four and above skip both horizontal tests, including underflow to $FF.
00:F557   8   8   LDA $00AD         ; Read the edge byte again.
00:F55A   8   8   BIT #$02
00:F55C   8   8   BEQ $00:F560
00:F55E   8   8   DEC $04           ; Left decrements the column.
00:F560   8   8   BIT #$01
00:F562   8   8   BEQ $00:F566
00:F564   8   8   INC $04           ; Right increments even after Left.
00:F566   8   8   RTS               ; Return without wrapping or normalizing.
```

### 00:EEE7

Feedback nine.

```asm
; Source    M   X   Instruction       Interpretation
00:EEE7   8   8   LDA #$09
00:EEE9   8   8   STA $40           ; Use selector nine.
00:EEEB   8   8   LDA #$3C
00:EEED   8   8   STA $41           ; Set count sixty.
00:EEEF   8   8   LDA #$0A
00:EEF1   8   8   STA $01           ; Select the offset-ten handler.
00:EEF3   8   8   RTS
```

### 00:EF05

Existing feedback eight initialization with its newly included return.

```asm
; Source    M   X   Instruction       Interpretation
00:EF05   8   8   LDA #$08
00:EF07   8   8   STA $40           ; Use selector eight.
00:EF09   8   8   LDA #$3C
00:EF0B   8   8   STA $41           ; Set count sixty.
00:EF0D   8   8   LDA #$06
00:EF0F   8   8   STA $01           ; Select offset six.
00:EF11   8   8   RTS               ; Return to the common path.
```

### 00:EF13

Retain the existing offset-six timer to compare expiration.

```asm
; Source    M   X   Instruction       Interpretation
00:EF13   8   8   DEC $41           ; Predecrement with byte wrap.
00:EF15   8   8   BNE $00:EF1D
00:EF17   8   8   INC $41           ; Repair zero to one.
00:EF19   8   8   LDA #$08
00:EF1B   8   8   STA $01           ; Select exit at offset eight.
00:EF1D   8   8   RTS
```

### 00:EF38

Offset-ten timer.

```asm
; Source    M   X   Instruction       Interpretation
00:EF38   8   8   DEC $41           ; Predecrement with byte wrap.
00:EF3A   8   8   BNE $00:EF40      ; Hold while nonzero.
00:EF3C   8   8   LDA #$04
00:EF3E   8   8   STA $01           ; Select the cursor phase, leaving the count at zero.
00:EF40   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-shared-0084ef.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-shared-00f418.md`
- `docs/parity/native-code/x2/x2-shared-00f4a4.md`
- `XSharp/Engine/X1IntroPassword.cs`
- `XSharpShared/Engine/Menus/X1PasswordScreen.cs`
- `XSharp/Engine/Entities/HUD/X1PasswordHUD.cs`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `tools/parity/test_x2_bank00_route.py`

## Open questions

- The cursor test covers 320 combinations of legal row, column and four direction bits. Up from row zero produces $FF before normalization, so a simultaneous horizontal direction is ignored. Down from row four produces five and also ignores horizontal motion before wrapping to zero. Up from row four reaches three and permits a horizontal step in the same visit. Opposite inputs on an axis cancel.
- The feedback regression begins independently at each UI timer initializer and tests all sixty visits, plus byte underflow when an already zero timer is forced through its handler. The local return at $00:EF11 ends the selector-eight setup. It follows the phase write at $00:EF0F. Counts refer to phase visits. Visible duration and the asynchronous input schedule are unmeasured.
- X1PasswordHUD.ReadMenuInput feeds a held confirmation flag to the post-Intro display. That flag cannot encode this two-axis edge behavior or the difference between the two timeout destinations. The cursor probe ends before any row action at $00:EE9A. The separate data and validation services are outside this UI review.
