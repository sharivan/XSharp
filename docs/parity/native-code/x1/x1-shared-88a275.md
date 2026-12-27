# X1 — Spark Mandrill airborne freeze, grounded hold and thaw eligibility

X1 USA v1.0. $88:A275 begins at headerless file offset $042275. The post-action receiver selects action $0A after a surviving Shotgun Ice hit unless that action is already active. The outer handler at $88:A25E rewrites bits 1..3 of +$11 to $0A and indexes the table with +$03. M=8, X=8, binary mode, D at the actor ($0E68 in tests), DBR=$86. The shared JMP binds the first three previously unreviewed table words. The marker-controlled burst at $88:A2DF and the final countdown at $88:A322 remain in x1-pool-f3cf-06 and x1-spark-mandrill. All handlers here return through the indexed JSR to the post-action receiver at $88:9D7B.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Spark Mandrill direct page | +$03 | 1 | Even offset. Choose 2 for airborne, 4 for grounded and 6 for thaw. | `88:A295`, `88:A29A`, `88:A2B6`, `88:A2D3` |
| Spark Mandrill direct page | +$1A | 2 | Horizontal speed. Only the airborne branch clears it. | `88:A283` |
| Spark Mandrill direct page | +$1C | 2 | Upward speed. Cleared at the start of a fall. | `88:A285` |
| Spark Mandrill direct page | +$1E | 1 | Gravity for the frozen fall. | `88:A28B` |
| Spark Mandrill direct page | +$20 | 2 | Temporary terrain pointer in bank $86. | `88:A2A6` |
| Spark Mandrill direct page | +$2B | 1 | Floor contact in bit 2. | `88:A2AE` |
| Spark Mandrill direct page | +$2F | 1 | Airborne gate from the interrupted action. | `88:A27D`, `88:A2B8` |
| Spark Mandrill direct page | +$34 | 1 | Freeze duration before thaw. The grounded zero test precedes decrement. | `88:A27B`, `88:A2C6`, `88:A2CA`, `88:A2CD`, `88:A2DC` |
| Spark Mandrill direct page | +$36 | 1 | Latch preventing ordinary flash clearing until the recovery timer expires at $88:A32E. | `88:A277` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:A26B` | `75 A2` | `88` | `88:A275` | `88:A268` | Set the latch and timer. |
| `88:A26D` | `9D A2` | `88` | `88:A29D` | `88:A268` | Fall with a saturating timer. |
| `88:A26F` | `CD A2` | `88` | `88:A2CD` | `88:A268` | Hold until zero at entry. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:A268

Dispatch by the even substate offset after applying the frozen mask.

```asm
; Source    M   X   Instruction       Interpretation
88:A268   8   8   JMP ($A26B,X)     ; Read the word from the current program bank and resume the outer handler on RTS.
```

### 88:A275

Start the hold. Only an airborne boss restarts pose $12 on entry.

```asm
; Source    M   X   Instruction       Interpretation
88:A275   8   8   LDA #$01
88:A277   8   8   STA $36           ; Latch the frozen status separately from the hit timer.
88:A279   8   8   LDA #$3C
88:A27B   8   8   STA $34           ; Load 60. Do not decrement this counter on the entry visit.
88:A27D   8   8   LDA $2F           ; Read the airborne flag left by the previous action.
88:A27F   8   8   BEQ $88:A298      ; Zero skips the pose selection and all velocity writes.
88:A281   8   8   REP #$20
88:A283  16   8   STZ $1A           ; Clear the horizontal word.
88:A285  16   8   STZ $1C           ; Clear the upward word, including any residual lift.
88:A287  16   8   SEP #$20
88:A289   8   8   LDA #$40
88:A28B   8   8   STA $1E           ; Set gravity to $40.
88:A28D   8   8   LDA #$12
88:A28F   8   8   JSL $848F07       ; Select pose $12. Do not advance this pose during the fall.
88:A293   8   8   LDA #$02
88:A295   8   8   STA $03           ; Substate 2 begins gravity on the next visit.
88:A297   8   8   RTS
```

### 88:A298

Use the stationary path for an already grounded boss.

```asm
; Source    M   X   Instruction       Interpretation
88:A298   8   8   LDA #$04
88:A29A   8   8   STA $03           ; Substate 4 retains both velocity words. No movement runs while waiting.
88:A29C   8   8   RTS
```

### 88:A29D

Simulate the fall before testing and decrementing the remaining hold time.

```asm
; Source    M   X   Instruction       Interpretation
88:A29D   8   8   JSL $8281E8       ; Apply gravity and move, including the visit on which the floor is reached.
88:A2A1   8   8   REP #$20
88:A2A3  16   8   LDA #$CFB8        ; Choose the common terrain base $CFB8.
88:A2A6  16   8   STA $20           ; Publish the pointer for this query only.
88:A2A8  16   8   SEP #$20
88:A2AA   8   8   JSL $8491BE       ; The vertical pass reads +5..8. There is no horizontal displacement in the controlled fall.
88:A2AE   8   8   LDA $2B
88:A2B0   8   8   AND #$04          ; Keep floor bit 2 only.
88:A2B2   8   8   BEQ $88:A2C6      ; Missing the floor still spends one visit of the timer.
88:A2B4   8   8   LDA #$04
88:A2B6   8   8   STA $03           ; Landing selects substate 4 before decrement.
88:A2B8   8   8   STZ $2F           ; Clear airborne without clearing the residual fall speed.
88:A2BA   8   8   LDA #$4D
88:A2BC   8   8   JSL $8088A2       ; Queue command $4D.
88:A2C0   8   8   LDA #$1E
88:A2C2   8   8   JSL $84A333       ; Request 30 visits of vertical shake.
88:A2C6   8   8   LDA $34           ; Read the independent hold count.
88:A2C8   8   8   BEQ $88:A2CC      ; Zero saturates. The floor remains mandatory.
88:A2CA   8   8   DEC $34           ; Decrement once for either falling or landing.
88:A2CC   8   8   RTS
```

### 88:A2CD

Test the grounded hold before decrementing it.

```asm
; Source    M   X   Instruction       Interpretation
88:A2CD   8   8   LDA $34           ; Zero on entry permits thaw now.
88:A2CF   8   8   BNE $88:A2DC      ; Any positive count takes the decrement-only exit.
88:A2D1   8   8   LDA #$06
88:A2D3   8   8   STA $03           ; Select substate 6, owned by the existing fragment producer note.
88:A2D5   8   8   LDA #$12
88:A2D7   8   8   JSL $848F07       ; Select pose $12 even if that pose was also used for the fall.
88:A2DB   8   8   RTS
```

### 88:A2DC

Wait one more visit, including the transition from one to zero.

```asm
; Source    M   X   Instruction       Interpretation
88:A2DC   8   8   DEC $34           ; A result of zero does not yet start the thaw.
88:A2DE   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-spark-mandrill.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-06.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-0e.md`
- `docs/parity/native-code/x1/x1-shotgun-ice.md`
- `docs/parity/native-code/x1/x1-shared-83a3c4.md`
- `docs/parity/native-code/x1/x1-service-8490a0.md`
- `docs/parity/native-code/x1/x1-service-84a333.md`
- `docs/parity/native-code/x1/x1-actor-30.md`
- `tools/parity/test_x1_boss_victory.py`
- `tools/parity/test_x1_bank83_weapons.py`
- `tools/parity/test_x1_mandrill_ice.py`
- `tools/parity/native_mandrill_ice.py`
- `XSharp.Bosses.X1/Mandrill.cs`
- `XSharp.Bosses.X1/Controllers/SparkMandrillControl.cs`
- `XSharp.Bosses.X1/Controllers/MandrillContact.cs`
- `XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs`
- `XSharp.Tests/X1SparkMandrillControlTests.cs`

## Open questions

- Ground regression. Hit on visit 550. The shared +$35 hit timer ends that visit at 59. The next visit sets +$36 and loads 60 into +$34. Grounded velocity words stay −224 and −1779. Visit 611 decrements +$34 to zero. On 612 the pose restarts. The burst on 624 publishes 16 shards and starts 30 visits of recovery. The next selection occurs at 654.
- Air regression. Keep the target at (7576,840) and request ordinary Shotgun Ice on visit 459. The initialized projectile at (7592,837) moves to (7600,837) for the hit on 460. On 461 both velocities clear, with 60 visits still left. Landing at 482 leaves 39. Thaw starts at 522 and fragments appear at 534. A separate synthetic zero before visit 462 confirms that expiry cannot skip landing. It is not evidence for a 60-visit natural fall.
- Independent second primary requests from the single-hit history. On 609 the old +$35=1 selects row 5 and no damage, even though the visit ends at zero. On 610 row 10 deals three but $88:9E09 skips restart. On 653 the old action is still $0A. On 654 the draw installs $06 before collision. Action $0A replaces it and the latch reloads one visit later.
- The 3f93d11e SparkMandrillControl matches the hold, transitions, supplied hits and damage rows. The managed harness explicitly supplies the measured contact column and the row-5 gate. Normal controller input, shot geometry in the engine, actual palette presentation, other interruptions and refight parity are open. No cross-game identity is assigned to the X1-only freeze action.
