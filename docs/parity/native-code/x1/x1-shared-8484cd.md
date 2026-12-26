# X1 — Map inspection mode, signed viewport alignment and transition gates

X1 USA v1.0, $84:84CD at headerless file offset $0204CD. The two row views share a preparation handler. It adds 24 pixels to the full viewport coordinates for sampling, then sign-extends each original low nibble for the display offsets. The output range is -8 through +7. The first and second completed views also share a pause handler. Only the first leads to another row view.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1E08, inspection state | +$01 | 1 | Even dispatch offset. | `84:839B` |
| D = $1E08, inspection state | +$01 | 1 | Even phase. | `84:84A8`, `84:84FB`, `84:84FD`, `84:8507`, `84:8509` |
| D = $1E08, inspection state | +$04 | 2 | Original X. | `84:84BD`, `84:84CD`, `84:84D4`, `84:84DB` |
| D = $1E08, inspection state | +$07 | 2 | Original Y. | `84:84C5`, `84:84E3`, `84:84EA`, `84:84F1` |
| D = $1E08, inspection state | +$25 | 2 | X of the first sampled map cell. | `84:84C3` |
| D = $1E08, inspection state | +$27 | 2 | Base Y of the first sampled row. | `84:84CB` |
| D = $1E08, inspection state | +$29 | 1 | Current row. | `84:84B5` |
| D = $1E08, inspection state | +$2B | 1 | Checkerboard attribute. | `84:84B9` |
| Low WRAM | $00A2 | 1 | Request byte. | `84:84AD`, `84:850D` |
| Low WRAM | $00AC | 1 | Phase-advance control, bit six. | `84:849F`, `84:8500` |
| Low WRAM | $00C0 | 1 | Display mask. | `84:84B2`, `84:8512` |
| Low WRAM | $00BC | 2 | Signed X display offset. | `84:84E0` |
| Low WRAM | $00BE | 2 | Signed Y display offset. | `84:84F6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:83C7` | `5E 84` | `84` | `84:845E` | `84:839D` | Offset $02. Viewport, point and cursor. |
| `84:83C9` | `AB 84` | `84` | `84:84AB` | `84:839D` | Offset $04. Start map rows. |
| `84:83CB` | `16 85` | `84` | `84:8516` | `84:839D` | Offset $06. Publish map IDs. |
| `84:83CD` | `00 85` | `84` | `84:8500` | `84:839D` | Offset $08. Wait after map rows. |
| `84:83CF` | `AB 84` | `84` | `84:84AB` | `84:839D` | Offset $0A. Start material rows. |
| `84:83D1` | `C2 85` | `84` | `84:85C2` | `84:839D` | Offset $0C. Publish material IDs. |
| `84:83D3` | `00 85` | `84` | `84:8500` | `84:839D` | Offset $0E. Wait after material rows. |
| `84:83D5` | `D7 83` | `84` | `84:83D7` | `84:839D` | Offset $10. Restore labels. |
| `84:849D` | `22 88` | `84` | `84:8822` | `84:849C` | Process point selection and painting before the mode switch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:839B

One signaled update, with M8/X8, D at $1E08, DBR $86 and binary mode. $84:8393 and the exit loop are documented separately.

```asm
; Source    M   X   Instruction       Interpretation
84:839B   8   8   LDX $01           ; Even byte offset.
84:839D   8   8   JSR ($83C5,X)     ; Short call through program bank $84.
```

### 84:849A

End of phase two in x1-shared-848705. D is already restored after updating both camera records.

```asm
; Source    M   X   Instruction       Interpretation
84:849A   8   8   SEP #$30
84:849C   8   8   JSR $8822         ; Process point selection and painting before the mode switch.
84:849F   8   8   LDA $00AC
84:84A2   8   8   AND #$40          ; Test bit six.
84:84A4   8   8   BEQ $84:84AA      ; Clear keeps point inspection.
84:84A6   8   8   LDA #$04
84:84A8   8   8   STA $01           ; Commit phase four for the following visit.
84:84AA   8   8   RTS
```

### 84:84AB

Shared preparation at offsets four and ten.

```asm
; Source    M   X   Instruction       Interpretation
84:84AB   8   8   LDA #$04
84:84AD   8   8   STA $00A2         ; Request four.
84:84B0   8   8   LDA #$10
84:84B2   8   8   TRB $00C0         ; Clear display bit four.
84:84B5   8   8   STZ $29           ; Row zero.
84:84B7   8   8   LDA #$30
84:84B9   8   8   STA $2B           ; Initial cell attribute.
84:84BB   8   8   REP #$20          ; A becomes 16-bit. X and Y stay bytes.
84:84BD  16   8   LDA $04
84:84BF  16   8   CLC
84:84C0  16   8   ADC #$0018        ; Add 24 to the full horizontal coordinate.
84:84C3  16   8   STA $25           ; First column X, modulo 65536.
84:84C5  16   8   LDA $07
84:84C7  16   8   CLC
84:84C8  16   8   ADC #$0018        ; Add 24 to the full vertical coordinate.
84:84CB  16   8   STA $27           ; First row Y.
84:84CD  16   8   LDA $04           ; Use the original X for the separate alignment calculation.
84:84CF  16   8   AND #$0008        ; Nibble sign bit.
84:84D2  16   8   BEQ $84:84DB      ; Zero takes the positive branch.
84:84D4  16   8   LDA $04
84:84D6  16   8   ORA #$FFF0        ; Set the upper twelve bits for negative offsets.
84:84D9  16   8   BRA $84:84E0      ; Commit X.
```

### 84:84DB

Nonnegative X and both signs of Y.

```asm
; Source    M   X   Instruction       Interpretation
84:84DB  16   8   LDA $04
84:84DD  16   8   AND #$000F        ; Isolate low nibble.
84:84E0  16   8   STA $00BC         ; Commit signed X offset.
84:84E3  16   8   LDA $07           ; Read the original Y.
84:84E5  16   8   AND #$0008
84:84E8  16   8   BEQ $84:84F1      ; Clear sign bit gives zero through seven.
84:84EA  16   8   LDA $07
84:84EC  16   8   ORA #$FFF0        ; Negative eight through negative one.
84:84EF  16   8   BRA $84:84F6
```

### 84:84F1

Preparation exit.

```asm
; Source    M   X   Instruction       Interpretation
84:84F1  16   8   LDA $07
84:84F3  16   8   AND #$000F        ; Mask nonnegative Y.
84:84F6  16   8   STA $00BE         ; Commit signed Y offset.
84:84F9  16   8   SEP #$20          ; Restore M8 before the two increments.
84:84FB   8   8   INC $01           ; Next phase six or twelve, leaving +$02 unchanged.
84:84FD   8   8   INC $01
84:84FF   8   8   RTS
```

### 84:8500

Phases eight and fourteen. The test still runs the display and exit checks on every pause.

```asm
; Source    M   X   Instruction       Interpretation
84:8500   8   8   LDA $00AC
84:8503   8   8   AND #$40          ; Same input bit as on leaving point inspection.
84:8505   8   8   BEQ $84:8515      ; Zero waits without resetting the row.
84:8507   8   8   INC $01           ; Advance to ten or sixteen.
84:8509   8   8   INC $01
84:850B   8   8   LDA #$04
84:850D   8   8   STA $00A2         ; Request four again.
84:8510   8   8   LDA #$10
84:8512   8   8   TSB $00C0         ; Set display bit four. The next preparation can clear it again.
84:8515   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-shared-848705.md`
- `docs/parity/native-code/x1/x1-shared-849156.md`
- `docs/parity/native-code/x1/x1-service-848000.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/World/Layout.cs`
- `XSharp/Engine/World/Map.cs`
- `tools/parity/native_layouts.py`
- `tools/parity/test_x1_map_inspector.py`

## Open questions

- Regression case. Sweep all sixteen low nibbles in both phases, pairing each value with its complement on Y. X $FFF8 samples at $0010 while publishing offset $FFF8. X $FFF7 samples at $000F with offset seven. The full stage 01 cycle consumes twelve row visits before each pause, then stays put for a missing advance signal.
- Layout.GetMapFrom works in scene coordinates and returns null outside the current layout. Keep the signed display shift separate from the sampling origin in any managed inspector. The WRAM reader masks context coordinates to scene and cell fields. The input cases establish CPU writes, not final screen alignment.
- The equivalent X3 preparation at $03:88C1 writes its alignment to $00BD and $00BF. The X1 probe enters by direct call and assumes binary arithmetic. It leaves controller polling and the rendering of these offsets unmeasured.
