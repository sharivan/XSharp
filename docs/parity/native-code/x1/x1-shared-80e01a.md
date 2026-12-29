# X1 — Two page requests and the return to the shell slope

X1 USA v1.0, $80:E01A at headerless file offset $00601A. While the controller waits, each request spends one visit at a 256-pixel Y displacement and sixteen visits moving back by 16. The ship stays hidden for 37 visits on entry and 18 on exit. At player X 6040, ordinary tracking resumes at (2956,815) with camera (5912,511).

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Background direct page $1E88 | +$01 | 1 | Mode. | `80:DF05`, `80:E016` |
| Background direct page $1E88 | +$08 | 2 | Vertical origin. | `80:DFF9`, `80:E001`, `80:E008`, `80:E00E`, `80:DFD8`, `80:DF9B`, `80:DFA5` |
| Background direct page $1E88 | +$1C | 2 | Exact Y completion value. | `80:DFFB`, `80:E010` |
| Low WRAM | $1F27 | 1 | Pending selector low byte. | `80:E047`, `80:E01A` |
| Low WRAM | $00C0 | 1 | First mask. | `82:ED54`, `82:ED49` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DF24` | `F0 DF` | `80` | `80:DFF0` | `80:DF07` | Mode six. |
| `80:DF2A` | `38 DF` | `80` | `80:DF38` | `80:DF07` | Mode twelve. |
| `80:DF2C` | `DD DF` | `80` | `80:DFDD` | `80:DF07` | Mode fourteen. |
| `80:DFF5` | `F9 DF` | `80` | `80:DFF9` | `80:DFF2` | Save and displace. |
| `80:DFF7` | `08 E0` | `80` | `80:E008` | `80:DFF2` | Move by sixteen. |
| `80:E02F` | `32 E0` | `80` | `80:E032` | `80:E02E` | Install request. |
| `82:EC8A` | `52 ED` | `82` | `82:ED52` | `82:EC89` | Restore the middle mask. |
| `82:ED0C` | `5B ED` | `82` | `82:ED5B` | `82:ED0B` | Mask the exit. |
| `82:ED0F` | `72 ED` | `82` | `82:ED72` | `82:ED0E` | Stop publication. |
| `82:ED16` | `47 ED` | `82` | `82:ED47` | `82:ED15` | Restore outer masks. |
| `80:DFDE` | `E0 E0` | `80` | `80:E0E0` | `80:DFDD` | Half horizontal target. |
| `80:DFDB` | `3F DF` | `80` | `80:DF3F` | `80:DFDA` | Adjust deltas. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:E02E

Enter from the placement's two requests.

```asm
; Source    M   X   Instruction       Interpretation
80:E02E   8   8   JSR $E032         ; Call on visits 1533 and 1550.
80:E031   8   8   RTL
```

### 80:E032

Request a background mode.

```asm
; Source    M   X   Instruction       Interpretation
80:E032   8   8   PHP
80:E033   8   8   SEP #$30
80:E035   8   8   LDA $1E89
80:E038   8   8   CMP #$06
80:E03A   8   8   BEQ $80:E03F
80:E03C   8   8   STA $1E8B         ; Save twelve on both requests.
80:E03F   8   8   LDA #$06
80:E041   8   8   STA $1E89         ; Install mode six.
80:E044   8   8   STZ $1E8A         ; Clear the local step.
80:E047   8   8   STA $1F27         ; Store six in the pending byte. This value is the selector.
80:E04A   8   8   PLP
```

### 80:DEF1

Run between the anchor consumer and water controller.

```asm
; Source    M   X   Instruction       Interpretation
80:DEF1   8   8   PHP
80:DEF2   8   8   PHD
80:DEF3   8   8   REP #$20
80:DEF5  16   8   LDA #$1E88
80:DEF8  16   8   TCD               ; Switch the direct page to $1E88.
80:DEF9  16   8   LDX $12
80:DEFB  16   8   BNE $80:DF05      ; The save gate can preserve the previous published coordinates.
80:DEFD  16   8   LDA $05
80:DEFF  16   8   STA $22
80:DF01  16   8   LDA $08
80:DF03  16   8   STA $24
80:DF05  16   8   LDX $01
80:DF07  16   8   JSR ($DF1E,X)     ; Choose the mode with 16-bit A and byte X.
80:DF0A  16   8   LDX $00
80:DF0C  16   8   BEQ $80:DF11
80:DF0E  16   8   JSR $B5F4
80:DF11  16   8   LDA $05
80:DF13  16   8   STA $00B8         ; Publish X.
80:DF16  16   8   LDA $08
80:DF18  16   8   STA $00BA         ; Publish Y.
80:DF1B  16   8   PLD               ; Restore direct page.
80:DF1C  16   8   PLP
```

### 80:DFF0

Two local steps under mode six.

```asm
; Source    M   X   Instruction       Interpretation
80:DFF0  16   8   LDX $02
80:DFF2  16   8   JMP ($DFF5,X)     ; Indexed jump with word A.
```

### 80:DFF9

Begin a request.

```asm
; Source    M   X   Instruction       Interpretation
80:DFF9  16   8   LDA $08
80:DFFB  16   8   STA $1C           ; Save the exact current origin.
80:DFFD  16   8   CLC
80:DFFE  16   8   ADC #$0100        ; Add 256 to Y.
80:E001  16   8   STA $08           ; First page starts at (2445,273) on the live jump path. Second page starts at (2701,273).
80:E003  16   8   LDX #$02
80:E005  16   8   STX $02           ; The next visit begins the return.
80:E007  16   8   RTS
```

### 80:E008

Finish each request exactly on the saved origin.

```asm
; Source    M   X   Instruction       Interpretation
80:E008  16   8   LDA $08
80:E00A  16   8   SEC
80:E00B  16   8   SBC #$0010        ; Subtract sixteen.
80:E00E  16   8   STA $08
80:E010  16   8   CMP $1C           ; Equality on visits 1549 and 1566.
80:E012  16   8   BNE $80:E01D
80:E014  16   8   LDX $03
80:E016  16   8   STX $01           ; Restore mode twelve.
80:E018  16   8   STZ $02           ; Clear local step.
80:E01A  16   8   STZ $1F27         ; Clear the request on a word store.
80:E01D  16   8   RTS
```

### 82:EC87

Restore visibility on 1569.

```asm
; Source    M   X   Instruction       Interpretation
82:EC87   8   8   STZ $02           ; Idle after the published visit.
82:EC89   8   8   JMP $ED52         ; Set the mask bit again.
```

### 82:ED52

Apply both masks.

```asm
; Source    M   X   Instruction       Interpretation
82:ED52   8   8   LDA #$02
82:ED54   8   8   TSB $00C0         ; $15 becomes $17.
82:ED57   8   8   TSB $00C1         ; Update the paired mask.
82:ED5A   8   8   RTS
```

### 82:ECF4

Exit toward the high-X region on 2218.

```asm
; Source    M   X   Instruction       Interpretation
82:ECF4   8   8   LDX $03
82:ECF6   8   8   BNE $82:ED11
82:ECF8   8   8   INC $03
82:ECFA   8   8   LDA #$0E
82:ECFC   8   8   STA $1E89         ; Select mode fourteen immediately.
82:ECFF   8   8   LDA #$12
82:ED01   8   8   STA $12           ; Initialize an independent eighteen-visit delay.
82:ED03   8   8   LDA #$01
82:ED05   8   8   STA $1E88
82:ED08   8   8   STZ $1E9A
82:ED0B   8   8   JSR $ED5B         ; Hide the layer.
82:ED0E   8   8   JMP $ED72         ; Disable further hull publication.
```

### 82:ED11

Spend the exit timer.

```asm
; Source    M   X   Instruction       Interpretation
82:ED11   8   8   DEC $12
82:ED13   8   8   BNE $82:ED1A
82:ED15   8   8   JSR $ED47         ; Bring the layer back on 2236 at player X 5931.
82:ED18   8   8   STZ $02           ; Return to idle.
82:ED1A   8   8   RTS
```

### 82:ED47

Restore the outer masks.

```asm
; Source    M   X   Instruction       Interpretation
82:ED47   8   8   LDA #$17
82:ED49   8   8   STA $00C0         ; $17 again.
82:ED4C   8   8   LDA #$13
82:ED4E   8   8   STA $00C1         ; Restore the paired mask.
82:ED51   8   8   RTS
```

### 80:DFDD

Mode fourteen begins with a half-speed X target.

```asm
; Source    M   X   Instruction       Interpretation
80:DFDD  16   8   JSR $E0E0         ; Compute X.
80:DFE0  16   8   BRA $80:DFD2      ; Continue with full Y.
```

### 80:E0E0

Compute X in words.

```asm
; Source    M   X   Instruction       Interpretation
80:E0E0  16   8   LDA $1E4D
80:E0E3  16   8   LSR A             ; Logical shift of camera left.
80:E0E4  16   8   CLC
80:E0E5  16   8   ADC $0A
80:E0E7  16   8   STA $05           ; With zero offset and camera X 5912 the target is 2956.
80:E0E9  16   8   RTS
```

### 80:DFD2

Compute the vertical target.

```asm
; Source    M   X   Instruction       Interpretation
80:DFD2  16   8   LDA $1E50
80:DFD5  16   8   CLC
80:DFD6  16   8   ADC $0C           ; The checkpoint offset is 304.
80:DFD8  16   8   STA $08           ; Camera top 511 gives 815.
80:DFDA  16   8   JMP $DF3F         ; Compare against the previous coordinates.
```

### 80:DF3F

Check horizontal direction.

```asm
; Source    M   X   Instruction       Interpretation
80:DF3F  16   8   SEC
80:DF40  16   8   LDA $05
80:DF42  16   8   SBC $22
80:DF44  16   8   BMI $80:DF64      ; From (3228,157) toward (2888,815), X decreases.
80:DF46  16   8   CMP #$0010
80:DF49  16   8   BMI $80:DF84      ; Small ordinary rightward steps retain the target.
```

### 80:DF64

Choose the large leftward step on 2218.

```asm
; Source    M   X   Instruction       Interpretation
80:DF64  16   8   EOR #$FFFF
80:DF67  16   8   INC A
80:DF68  16   8   CMP #$0010        ; Compare the distance with sixteen.
80:DF6B  16   8   BMI $80:DF84
80:DF6D  16   8   CMP #$0108        ; At least 264.
80:DF70  16   8   BMI $80:DF7C
80:DF72  16   8   CLC
80:DF73  16   8   LDA $05
80:DF75  16   8   ADC #$0100        ; Target X plus 256 gives 3144.
80:DF78  16   8   STA $05
80:DF7A  16   8   BRA $80:DF84
```

### 80:DF7C

The next fifteen left steps and the initial vertical jump.

```asm
; Source    M   X   Instruction       Interpretation
80:DF7C  16   8   SEC
80:DF7D  16   8   LDA $22
80:DF7F  16   8   SBC #$0010        ; Subtract sixteen from the previous X while distance allows.
80:DF82  16   8   STA $05
80:DF84  16   8   SEC
80:DF85  16   8   LDA $08
80:DF87  16   8   SBC $24
80:DF89  16   8   BMI $80:DFA9
80:DF8B  16   8   CMP #$0010
80:DF8E  16   8   BMI $80:DFC9      ; Small Y changes retain the target.
80:DF90  16   8   CMP #$0108        ; The initial Y difference exceeds 263.
80:DF93  16   8   BMI $80:DF9F
80:DF95  16   8   SEC
80:DF96  16   8   LDA $08
80:DF98  16   8   SBC #$0100        ; Target Y minus 256 gives 559.
80:DF9B  16   8   STA $08
80:DF9D  16   8   BRA $80:DFC9
```

### 80:DF9F

Restore ordinary Y tracking.

```asm
; Source    M   X   Instruction       Interpretation
80:DF9F  16   8   CLC
80:DFA0  16   8   LDA $24
80:DFA2  16   8   ADC #$0010        ; Add sixteen until reaching 815 on 2234.
80:DFA5  16   8   STA $08           ; The last two hidden visits already have ordinary tracking.
80:DFA7  16   8   BRA $80:DFC9
```

## Sources

- `docs/parity/native-code/x1/x1-actor-21.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-16.md`
- `docs/parity/native-code/x1/x1-pool-f336-0c.md`
- `docs/parity/native-code/x1/x1-actor-28.md`
- `docs/parity/native-code/x1/x1-actor-4b.md`
- `docs/parity/native-code/x1/x1-shared-82e3ff.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-event-03.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_cave_path.py`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/test_x1_anglerge_window.py`
- `tools/parity/native_x1_stage01_columns.py`
- `tools/parity/test_x1_launch_course.py`

## Open questions

- Stage 01 checkpoint one. Use the foreground, player and READY setup of test_x1_chameleon_axemax. Execute the reset seed store. Starting on visit 175, supply controller words and consume the queues. Retain the camera, terrain, scan cursor, HP, inventory, actors and draws through visit 2419. There is no real-time interrupt, device feedback, concurrent transfer, scanline or display model.
- Continue right with the jump intervals in JUMPS. Release all buttons from 1826 through 1853. Tap left on 2308, walk right twice, then idle. A second path omits the 1355 through 1403 jump on a copy after visit 1354 and stops at $80:9AD6 on 1568.
- Use the action and facing windows from the Sky Claw test and the fall suffix at $81:8542 on the listed falls. Retain the stack and WRAM over independent contact and effect suffixes at $84:9D23 and $84:A484. Omit the external reads and local counter updates. Four contacts and sixteen effects cannot set the sign bit from zero. Only $80:9A75 and $82:E416 may consult the respective counters.
- A11 and A12 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1SinkingShipController.cs has PageVisits equal to 17 and a separate delay of 18. The earlier controlled camera approach in docs/levels/launch-octopus-columns.md also returns to (2956,815). This route uses only player inputs after setup and tests actual CPU scroll and visibility state. It does not test the rendered scene.
