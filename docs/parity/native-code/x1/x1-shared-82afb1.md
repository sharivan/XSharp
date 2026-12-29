# X1 — Forty-two live pellet contacts and three damage rows

X1 USA v1.0, $82:AFB1 at headerless file offset $012FB1. The first pellet costs one HP. Nine contacts yield zero and the other 32 subtract two each, including the last one at one remaining HP. The 33 effective contacts bring the unmodified 64-HP body to defeat on 791 while the middle component still has six.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$27 | 1 | Body HP and transient latch. | `84:9E69`, `84:9E75`, `84:9E94`, `84:9EA2`, `82:AFC2` |
| Actor direct page | +$28 | 1 | Response row. | `82:AFB5`, `82:AFCE` |
| Actor direct page | +$2A | 1 | Pending block restoration. | `82:AF9C`, `82:AFA0`, `82:AFAD` |
| Actor direct page | +$3D | 1 | Hit delay. | `82:AFB1`, `82:AFC4`, `82:AFC8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:AFD4` | `FB AF` | `82` | `82:AFFB` | `82:AF99` | Idle. |
| `82:AFD6` | `3B B1` | `82` | `82:B13B` | `82:AF99` | Scan. |
| `82:AFDA` | `7B B0` | `82` | `82:B07B` | `82:AF99` | The two pulls. |
| `82:AFA3` | `C1 B7` | `82` | `82:B7C1` | `82:AFA2` | Restore working block. |
| `82:AFA6` | `43 9B 84` | encoded | `84:9B43` | `82:AFA5` | Weapon checks. |
| `82:AFB8` | `A2 B7` | `82` | `82:B7A2` | `82:AFB7` | Hit transfer. |
| `82:AFD1` | `03 9B 84` | encoded | `84:9B03` | `82:AFD0` | Player contact. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:AF91

Action first, previous hit restoration second, then collision.

```asm
; Source    M   X   Instruction       Interpretation
82:AF91   8   8   DEC $3B           ; Spend the weak delay one low byte at a time.
82:AF93   8   8   BPL $82:AF97
82:AF95   8   8   STZ $3B           ; Clamp the negative result at zero.
82:AF97   8   8   LDX $02
82:AF99   8   8   JSR ($AFD4,X)     ; The active flow or scan can run on a hit visit.
82:AF9C   8   8   LDA $2A
82:AF9E   8   8   BEQ $82:AFA5
82:AFA0   8   8   STZ $2A
82:AFA2   8   8   JSR $B7C1         ; Restore the working block on the next actor call.
82:AFA5   8   8   JSL $849B43       ; Search live weapon records.
82:AFA9   8   8   BEQ $82:AFC4      ; A zero response bypasses the timer reload.
82:AFAB   8   8   BMI $82:AFBC      ; A negative result selects defeat.
82:AFAD   8   8   INC $2A           ; Arm the working-block restoration.
82:AFAF   8   8   LDA #$0A
82:AFB1   8   8   STA $3D           ; Set ten before this visit's common decrement.
82:AFB3   8   8   LDA #$05
82:AFB5   8   8   STA $28           ; Row five during the hit delay.
82:AFB7   8   8   JSR $B7A2         ; Transfer for a surviving positive hit.
82:AFBA   8   8   BRA $82:AFC4      ; Continue at the common timer.
```

### 82:AFBC

The lethal hit bypasses the temporary response.

```asm
; Source    M   X   Instruction       Interpretation
82:AFBC   8   8   LDA #$04
82:AFBE   8   8   STA $01           ; Change the outer state to four on 791.
82:AFC0   8   8   STZ $03           ; Clear the step.
82:AFC2   8   8   STZ $27           ; Drop the transient latch along with the body HP.
82:AFC4   8   8   LDA $3D
82:AFC6   8   8   BEQ $82:AFD0
82:AFC8   8   8   DEC $3D           ; Ten becomes nine on an accepted hit.
82:AFCA   8   8   BNE $82:AFD0
82:AFCC   8   8   LDA #$01
82:AFCE   8   8   STA $28           ; Install row one only after the countdown reaches zero.
82:AFD0   8   8   JML $849B03       ; Check player contact separately.
```

### 84:9E40

Read response at the selected weapon column.

```asm
; Source    M   X   Instruction       Interpretation
84:9E40   8  16   LDA $EF37,Y
84:9E43   8  16   BPL $84:9E53      ; All three observed values are nonnegative.
```

### 84:9E53

A zero still consumes the overlap.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; Clear the return byte. This occurs on the nine visits in ABSORBED.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; Proceed to HP arithmetic.
```

### 84:9E69

Compute the remaining HP and retire surviving-hit pellets.

```asm
; Source    M   X   Instruction       Interpretation
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F          ; Remove the previous high bit.
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Read one at $86:F031 on 386, zero at $86:EF9B on 387 and two at $86:EF7D on 402.
84:9E71   8  16   BMI $84:9E94      ; One minus two takes this negative branch on 791.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27           ; Store the surviving HP, including unchanged HP on zero response.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Phase eight for these pellets.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X
84:9E92   8  16   BRA $84:9EA0      ; Continue to the transient high bit.
```

### 84:9E94

Final contact and transient latch.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear health.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Return $FF to the body.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Phase six on the final pellet at $1228.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; The body's defeat branch clears this bit again.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-21.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-16.md`
- `docs/parity/native-code/x1/x1-pool-f336-0c.md`
- `docs/parity/native-code/x1/x1-actor-28.md`
- `docs/parity/native-code/x1/x1-actor-4b.md`
- `docs/parity/native-code/x1/x1-shared-82e3ff.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-actor-11.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_cave_path.py`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/test_x1_anglerge_window.py`
- `tools/parity/native_x1_stage01_columns.py`
- `tools/parity/test_x1_launch_course.py`

## Open questions

- Stage 01 checkpoint one. Use the foreground, player and READY setup of test_x1_chameleon_axemax. Execute the reset seed store. Starting on visit 175, supply controller words and consume the queues. Retain the camera, terrain, scan cursor, HP, inventory, actors and draws through visit 2419. There is no real-time interrupt, device feedback, concurrent transfer, scanline or display model.
- Walk right through 329 with jump from 288 through 325. Press shot on 357, 364 and 371. From 376 through 925 press right only with integer X below 4322 and shoot every tenth visit with remainder two. Leave the miniboss with sixteen player HP.
- Use the action and facing windows from the Sky Claw test and the fall suffix at $81:8542 on the listed falls. Retain the stack and WRAM over independent contact and effect suffixes at $84:9D23 and $84:A484. Omit the external reads and local counter updates. Four contacts and sixteen effects cannot set the sign bit from zero. Only $80:9A75 and $82:E416 may consult the respective counters.
- The test counts the actual subtraction site on every combat visit and checks low health after it. The high bit is transient. The final pellet and the isolated first 1, 0, 2 responses distinguish the lethal, absorbed and ordinary paths.
- A11 and A12 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1Anglerge.cs sets hitTime to ten and the response row to five on a positive hit. OnThink spends the delay after checking original weapons. Other native weapon columns and managed run timing remain outside this pellet route.
