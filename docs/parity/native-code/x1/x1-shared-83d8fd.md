# X1 — Crag Man camera claims and the strict approach on both sides

X1 USA v1.0, $83:D8FD at headerless file offset $01D8FD. The scanner admits all five cave placements. With no further input each can wait at integer distance 80. One more input reduces that distance to 79 and changes phase. The first accelerated step belongs to the next visit. Every placement reaches its own floor.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Byte offset into the phase directory. | `83:D860`, `83:D8FD` |
| Actor direct page | +$05 | 2 | Integer body X. | `83:D8E8` |
| Actor direct page | +$1E | 1 | Vertical acceleration. | `83:D903` |
| Actor direct page | +$2F | 1 | Airborne on the falling path. | `83:D907` |
| Actor direct page | +$27 | 1 | HP during the wait. | `83:D8D0`, `83:D90B` |
| Low WRAM | $0BAD | 2 | Integer player X after the action window. | `83:D8EB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:D8B2` | `C2 D8` | `83` | `83:D8C2` | `83:D862` | Enemy phase $00. |
| `83:D8B4` | `E6 D8` | `83` | `83:D8E6` | `83:D862` | Enemy phase $02. |
| `83:D8B6` | `0E D9` | `83` | `83:D90E` | `83:D862` | Enemy phase $04. |
| `83:D8B8` | `4F D9` | `83` | `83:D94F` | `83:D862` | Enemy phase $06. |
| `83:D8BA` | `8A D9` | `83` | `83:D98A` | `83:D862` | Enemy phase $08. |
| `83:D8BC` | `AF D9` | `83` | `83:D9AF` | `83:D862` | Enemy phase $0A. |
| `83:D8BE` | `0D DA` | `83` | `83:DA0D` | `83:D862` | Enemy phase $0C. |
| `83:D8C0` | `2E DA` | `83` | `83:DA2E` | `83:D862` | Enemy phase $0E. |
| `83:D8C3` | `7D 82 82` | encoded | `82:827D` | `83:D8C2` | Slot initialization. |
| `83:D8DF` | `24 D0` | `86` | `86:D024` | `83:D8DE` | Starting collision record. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:D85C

Enemy $34 in slot $0E68. DBR=$86.

```asm
; Source    M   X   Instruction       Interpretation
83:D85C   8   8   LDA $33
83:D85E   8   8   TSB $11
83:D860   8   8   LDX $01
83:D862   8   8   JSR ($D8B2,X)     ; Use the even phase byte directly.
83:D865   8   8   JSL $849B03       ; The player remains outside body overlap.
83:D869   8   8   JSL $849B43
83:D86D   8   8   BEQ $83:D8A4      ; No incoming weapon in these approaches.
```

### 83:D8A4

Check retirement after dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:D8A4   8   8   JSL $82806E
83:D8A8   8   8   BCS $83:D8AE      ; The body stays in play.
83:D8AA   8   8   JML $8280B4
```

### 83:D8C2

First active enemy scan after admission.

```asm
; Source    M   X   Instruction       Interpretation
83:D8C2   8   8   JSL $82827D       ; Initialize the slot.
83:D8C6   8   8   STZ $28
83:D8C8   8   8   LDA $11
83:D8CA   8   8   AND #$0E
83:D8CC   8   8   STA $33
83:D8CE   8   8   LDA #$7F
83:D8D0   8   8   STA $27           ; Start at 127 HP.
83:D8D2   8   8   LDA #$02
83:D8D4   8   8   STA $26           ; Contact amount two.
83:D8D6   8   8   LDA #$00
83:D8D8   8   8   JSL $848F07       ; Select sequence zero.
83:D8DC   8   8   REP #$20
83:D8DE  16   8   LDA #$D024
83:D8E1  16   8   STA $20           ; First collision record.
83:D8E3  16   8   SEP #$20
83:D8E5   8   8   RTS
```

### 83:D8E6

Test the integer horizontal distance and arm the drop.

```asm
; Source    M   X   Instruction       Interpretation
83:D8E6   8   8   REP #$20
83:D8E8  16   8   LDA $05
83:D8EA  16   8   SEC
83:D8EB  16   8   SBC $0BAD         ; Subtract the current player X.
83:D8EE  16   8   BCS $83:D8F4      ; No borrow in the four approaches from the left.
83:D8F0  16   8   EOR #$FFFF        ; Marker 30 instead needs the magnitude of a negative difference.
83:D8F3  16   8   INC A
83:D8F4  16   8   CMP #$0050        ; Strict threshold 80. Player Y does not enter the calculation.
83:D8F7  16   8   SEP #$20
83:D8F9   8   8   BCS $83:D909      ; Carry set leaves phase two intact.
83:D8FB   8   8   LDA #$04
83:D8FD   8   8   STA $01           ; Age zero on the successful route.
83:D8FF   8   8   STZ $34
83:D901   8   8   LDA #$40
83:D903   8   8   STA $1E           ; Acceleration 64/256 pixel per update squared.
83:D905   8   8   LDA #$FF
83:D907   8   8   STA $2F           ; Set the airborne marker before integration.
83:D909   8   8   LDA #$7F
83:D90B   8   8   STA $27           ; Retain 127 HP even on the trigger.
83:D90D   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-crag-man.md`
- `docs/parity/native-code/x1/x1-boot-scheduler.md`
- `docs/parity/native-code/x1/x1-event-dispatch.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-shared-8189f0.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_bank83_riders.py`
- `XSharp.Enemies.X1/Enemies/Functional/CragMan.cs`
- `XSharp.Tests/CragManArrivalTests.cs`
- `XSharp.Tests/CommonEnemyIntegrationTests.cs`
- `tools/parity/test_x1_chameleon_cragman.py`

## Open questions

- Stage 02 marker indices 25, 26, 28, 29 and 30 in that order. Separate approaches use the original checkpoint-zero foreground, the READY sequence and 33 right inputs through visit 207. Each then runs the reset seed store and supplies one starting alignment. Controller data and queue consumption are the only further inputs. The scheduler uses the shared WRAM action and suffix probes from test_x1_chameleon_axemax. The intervening cartridge check, external feedback, device work, interrupts, rendering and the route between alignments remain outside these calls.
- In marker order the supplied player alignments are (1599,719), (1836,719), (2144,703), (2395,687) and (2914,687). Camera top is 512. Camera left begins 128 pixels behind X except for marker 28 at 1983 and 30 at 2848. Their first follow updates move eight pixels toward the target.
- With trigger age zero, begin at ages −67, −67, −23, −42 and −6. Hold right for the first four markers and left for the last through age zero. Claims occur at −43, −52, −23, −37 and −6. Each stores its own link at body +$0C. A fork at age −1 releases the direction for four visits and stays in phase two. Trigger X values are 1696, 1933, 2176, 2455 and 2910.
- A07 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. The strict trigger and delayed integration agree with CragMan.UpdateController and CragManFallsOnlyInsideItsTriggerAndSoundsOnTheFirstLanding. The CPU checks cover native cave geometry. The managed stage loader and its terrain state remain separate checks.
