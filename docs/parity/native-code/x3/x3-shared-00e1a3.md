# X3 — Secondary scroll modes, word wrap and rise completion

$00:E1A3 (headerless file offset $0061A3). Mode $04 of $00:E0C6 computes both foreground coordinates plus offsets at full speed. Mode $0E shares its Y half at $00:E1AB. This follows the eleven dispatch entries through their coordinate choices, connecting the existing limiter and tile-stream reviews. Checkpoint controls and artificial sign tests are separate.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Secondary DP $1E98 | +$01 | 1 | Even mode, restored from +$03 at rise completion. | `00:E0DA`, `00:E214`, `00:E221`, `00:E233`, `00:E23F` |
| Secondary DP $1E98 | +$02 | 2 | Substate and saved mode. Byte stores at setup, word clear on completion. | `00:E1EE`, `00:E203`, `00:E212`, `00:E216`, `00:E23A`, `00:E242` |
| Secondary DP $1E98 | +$05 | 2 | Requested then limited X. | `00:E1A9`, `00:E1C1`, `00:E1D7` |
| Secondary DP $1E98 | +$08 | 2 | Requested then limited Y, or current rise Y. | `00:E1B1`, `00:E1DC`, `00:E1E5`, `00:E1FF`, `00:E20C` |
| Secondary DP $1E98 | +$0A | 2 | Additive X word after optional halving. | `00:E1A7`, `00:E1BF` |
| Secondary DP $1E98 | +$0C | 2 | Additive Y word on full-Y paths. | `00:E1AF` |
| Secondary DP $1E98 | +$0E | 2 | Mode 12 absolute target X. | `00:E1CB`, `00:E1D5` |
| Secondary DP $1E98 | +$10 | 2 | Mode 12 absolute target Y. | `00:E1D1`, `00:E1DA` |
| Secondary DP $1E98 | +$12 | 1 | Nonzero keeps the saved references through the next wrapper visit. | `00:E224` |
| Secondary DP $1E98 | +$1C | 2 | Saved return Y during rise. Mode 08 uses the same word for a different purpose. | `00:E1F9`, `00:E20E` |
| WRAM | $1F3A | 2 | Rise latch set as one byte and cleared with its neighbor. | `00:E218`, `00:E245` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:E0F3` | `09 E1` | `00` | `00:E109` | `00:E0DC` | 00 installs mode 02 without moving. |
| `00:E0F5` | `12 E1` | `00` | `00:E112` | `00:E0DC` | 02 halves each foreground axis before adding offsets. |
| `00:E0F7` | `A3 E1` | `00` | `00:E1A3` | `00:E0DC` | 04 uses both full axes. |
| `00:E0F9` | `EE E1` | `00` | `00:E1EE` | `00:E0DC` | 06 adds one Y page then approaches the saved Y. |
| `00:E0FB` | `4A E2` | `00` | `00:E24A` | `00:E0DC` | 08 streams a page over sixteen row updates while calling the saved mode. |
| `00:E0FD` | `8B E2` | `00` | `00:E28B` | `00:E0DC` | 0A applies the limiter to the current request. |
| `00:E0FF` | `11 E1` | `00` | `00:E111` | `00:E0DC` | 0C holds the existing position. |
| `00:E101` | `B6 E1` | `00` | `00:E1B6` | `00:E0DC` | 0E halves only X. |
| `00:E103` | `BB E1` | `00` | `00:E1BB` | `00:E0DC` | 10 halves only Y. |
| `00:E105` | `C9 E1` | `00` | `00:E1C9` | `00:E0DC` | 12 supplies two absolute goals. |
| `00:E107` | `E2 E1` | `00` | `00:E1E2` | `00:E0DC` | 14 halves X but requests a fixed Y of 256. |
| `00:E1F3` | `F7 E1` | `00` | `00:E1F7` | `00:E1F0` | 00 jumps by a page. |
| `00:E1F5` | `06 E2` | `00` | `00:E206` | `00:E1F0` | 02 approaches the pre-jump Y. |
| `00:E1B4` | `18 E1` | `00` | `00:E118` | `00:E1B3` | Limit both axes. |
| `00:E1B7` | `8E E2` | `00` | `00:E28E` | `00:E1B6` | Half X. |
| `00:E1C4` | `98 E2` | `00` | `00:E298` | `00:E1C3` | Half Y. |
| `00:E1C7` | `18 E1` | `00` | `00:E118` | `00:E1C6` | Limit both axes. |
| `00:E1E0` | `18 E1` | `00` | `00:E118` | `00:E1DF` | Limit absolute goals. |
| `00:E1E9` | `8E E2` | `00` | `00:E28E` | `00:E1E8` | Half X. |
| `00:E1EC` | `18 E1` | `00` | `00:E118` | `00:E1EB` | Limit a fixed Y and a moving X. |
| `00:E22D` | `30 E2` | `00` | `00:E230` | `00:E22C` | Issue or restart the rise. |
| `00:E28C` | `18 E1` | `00` | `00:E118` | `00:E28B` | Limit without preparing a new target. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:E0DA

Secondary dispatch in $00:E0C6

```asm
; Source    M   X   Instruction       Interpretation
00:E0DA  16   8   LDX $01           ; D=$1E98, DBR in a low WRAM mirror ($06 tested). Active P has M=16, X=8. +$12=0 just saved X and Y into +$22,+$24.
00:E0DC  16   8   JSR ($E0F3,X)     ; Raw even byte offset. On return a nonzero +$00 requests streaming. Then publish +$05,+$08 to $00B9,$00BB and restore D and P. A,X are scratch.
```

### 00:E1A3

04 full axes, shared full Y

```asm
; Source    M   X   Instruction       Interpretation
00:E1A3  16   8   LDA $1E5D         ; Clear carry separately on each axis. No overflow check or high-word correction.
00:E1A6  16   8   CLC
00:E1A7  16   8   ADC $0A
00:E1A9  16   8   STA $05
00:E1AB  16   8   LDA $1E60         ; HalfX enters here after $E28E. Both paths add the signed Y parameter as an ordinary 16-bit word.
00:E1AE  16   8   CLC
00:E1AF  16   8   ADC $0C
00:E1B1  16   8   STA $08
00:E1B3  16   8   JMP $E118         ; $E118 and $E15D take the sign of the wrapped subtraction. Absolute differences <16 take the target, 16..263 take a step of 16 and larger values leave one page.
```

### 00:E1B6

0E half X, full Y

```asm
; Source    M   X   Instruction       Interpretation
00:E1B6  16   8   JSR $E28E         ; LSR on the unadjusted 16-bit camera X precedes the offset. C is explicitly cleared for addition.
00:E1B9  16   8   BRA $00:E1AB
```

### 00:E1BB

10 full X, half Y

```asm
; Source    M   X   Instruction       Interpretation
00:E1BB  16   8   LDA $1E5D         ; X receives the same full calculation as mode 04.
00:E1BE  16   8   CLC
00:E1BF  16   8   ADC $0A
00:E1C1  16   8   STA $05
00:E1C3  16   8   JSR $E298         ; Use logical halving only on Y.
00:E1C6  16   8   JMP $E118
```

### 00:E1C9

12 fixed goal pair

```asm
; Source    M   X   Instruction       Interpretation
00:E1C9  16   8   LDA $22           ; X inequality skips only the Y comparison.
00:E1CB  16   8   CMP $0E
00:E1CD  16   8   BNE $00:E1D5
00:E1CF  16   8   LDA $24
00:E1D1  16   8   CMP $10
00:E1D3  16   8   BNE $00:E1D5      ; The branch target is also the fallthrough. The two stores execute even at equality.
00:E1D5  16   8   LDA $0E
00:E1D7  16   8   STA $1E9D
00:E1DA  16   8   LDA $10
00:E1DC  16   8   STA $1EA0
00:E1DF  16   8   JMP $E118         ; Limit the new X,Y against the saved reference.
```

### 00:E1E2

14 one fixed goal

```asm
; Source    M   X   Instruction       Interpretation
00:E1E2  16   8   LDA #$0100        ; Y requests $0100 regardless of +$0C. X still uses half camera plus +$0A. The limiter may defer either goal.
00:E1E5  16   8   STA $1EA0
00:E1E8  16   8   JSR $E28E
00:E1EB  16   8   JMP $E118
```

### 00:E1EE

06 rise subtable

```asm
; Source    M   X   Instruction       Interpretation
00:E1EE  16   8   LDX $02           ; +$02 indexes two words directly. X remains byte-wide.
00:E1F0  16   8   JMP ($E1F3,X)
```

### 00:E1F7

Rise setup visit

```asm
; Source    M   X   Instruction       Interpretation
00:E1F7  16   8   LDA $08
00:E1F9  16   8   STA $1C           ; Preserve the current Y even for a restarted request.
00:E1FB  16   8   CLC
00:E1FC  16   8   ADC #$0100        ; Add 256 modulo 65536. Bypass the limiter.
00:E1FF  16   8   STA $08
00:E201  16   8   LDX #$02
00:E203  16   8   STX $02           ; Only the substate byte changes. +$03 survives.
00:E205  16   8   RTS
```

### 00:E206

Each following rise visit

```asm
; Source    M   X   Instruction       Interpretation
00:E206  16   8   LDA $08
00:E208  16   8   SEC
00:E209  16   8   SBC #$0010        ; Subtract sixteen before testing. A clean jump completes on the sixteenth subtraction.
00:E20C  16   8   STA $08
00:E20E  16   8   CMP $1C
00:E210  16   8   BNE $00:E21B      ; Only exact equality finishes. A one-pixel perturbation leaves a different residue mod 16.
00:E212  16   8   LDX $03
00:E214  16   8   STX $01           ; Restore the mode byte, then clear the substate and saved mode as one word.
00:E216  16   8   STZ $02
00:E218  16   8   STZ $1F3A         ; This also clears $1F3B. M=16 even though the request wrote one byte.
00:E21B  16   8   RTS
```

### 00:E21C

Independent long-call hold helper

```asm
; Source    M   X   Instruction       Interpretation
00:E21C   8   8   PHP
00:E21D   8   8   SEP #$20          ; Save P, select byte A. No DP changes.
00:E21F   8   8   LDA #$0C
00:E221   8   8   STA $1E99
00:E224   8   8   STA $1EAA         ; Inhibit reference refresh as well as holding movement.
00:E227   8   8   STZ $1E98         ; Disable the streaming call without releasing $1F3A.
00:E22A   8   8   PLP
```

### 00:E22B

Return to the hold caller

```asm
; Source    M   X   Instruction       Interpretation
00:E22B   8   8   RTL               ; P restored. M=X=8 in the control.
```

### 00:E22C

Long-call rise entry

```asm
; Source    M   X   Instruction       Interpretation
00:E22C   8   8   JSR $E230         ; The nested routine preserves P. No assumption of a specific natural trigger.
00:E22F   8   8   RTL
```

### 00:E230

Install or restart a rise

```asm
; Source    M   X   Instruction       Interpretation
00:E230   8   8   PHP
00:E231   8   8   SEP #$30          ; All register widths are byte sized in the body. PHP/PLP restores P, not a discarded high index byte.
00:E233   8   8   LDA $1E99
00:E236   8   8   CMP #$06
00:E238   8   8   BEQ $00:E23D      ; A retrigger keeps the mode saved before the first rise.
00:E23A   8   8   STA $1E9B
00:E23D   8   8   LDA #$06
00:E23F   8   8   STA $1E99
00:E242   8   8   STZ $1E9A         ; Reset the step even if a rise was in progress.
00:E245   8   8   STA $1F3A         ; Set only $1F3A, leaving $1F3B until completion.
00:E248   8   8   PLP
```

### 00:E249

Return from the rise request

```asm
; Source    M   X   Instruction       Interpretation
00:E249   8   8   RTS               ; A low is six. M=X=8 tested.
```

### 00:E28B

0A unchanged request through the limiter

```asm
; Source    M   X   Instruction       Interpretation
00:E28B  16   8   JMP $E118         ; With +$12 nonzero the reference can still differ and force a correction.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `docs/parity/native-code/x3/x3-event-04.md`
- `docs/parity/native-code/x3/x3-event-1f.md`
- `docs/parity/native-code/x3/x3-shared-00b87b.md`
- `docs/parity/native-code/x3/x3-event-20.md`
- `docs/parity/native-code/x3/x3-shared-00dd27.md`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `XSharp.Tests/BackgroundFollowTests.cs`

## Open questions

- Regression. test_x3_dispatch_boundaries.py loads all 53 physical checkpoint rows with $00:E552 and visits $00:E0C6 at fixed foreground. There are 44 Half, seven HalfX and two Hold records. Arrival takes 1, 8, 16 or 17 visits for 31, 4, 1 or 17 records respectively. Hold is counted at the first visit. These are CPU calls, without tile transfer or route reachability claims.
- XSharp. All 368 physical observations agree with the test transcription of BackgroundFollow.Advance and Track. Among 90 artificial observations, five differ on logical versus arithmetic halving of negative camera inputs, four on cross-boundary deltas, four on target overflow and four on a difference of +32768. This comparison uses signed word outputs and unbounded integer math on the managed side. A multiple-of-65536 difference need not be visible in a wrapped layer.
- Regression. Restart the rise at $0060 and check $0160 then sixteen steps back to $0060, restoring the original mode and clearing $1F3A..B. The 37-byte handler matches X2 $00:DFE4 exactly. X1 $80:DFF9 uses $1F27 instead. The hold and rise request wrappers are tested directly. Caller reachability for those two wrappers and arbitrary mode changes mid-rise remain open.
- BackgroundFollow.RiseTo and OnThink model an explicit distance and step. No comparison here proves behavior when a second owner changes Y during the native equality loop or when a mode is reinstalled during the rise.
