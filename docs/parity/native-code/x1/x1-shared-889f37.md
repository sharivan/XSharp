# X1 — Spark Mandrill ceiling grab, marker-indexed traverse and release

X1 USA v1.0. The first handler begins at $88:9F37 (headerless $041F37). At $88:9D4A the entrance samples the low two RNG bits and doubles the result. Action +$02=$02 dispatches through the word at $88:9E2E into $88:9F24. The original actor note owns that wrapper and the seventh word to $88:A049. Only the shared JMP is repeated here to bind the six new pointers. M=8, X=8, binary arithmetic, D at the boss record ($0E68 in the fixture), DBR=$86. Each RTS resumes the JSR at $88:9D78. If the player is alive $88:9DA1 replaces the terrain pointer with the current body rectangle before the weapon check. End-of-visit inspection of +$20 alone therefore loses the collision evidence.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Spark Mandrill direct page | +$03 | 1 | Even substate offset. Normal order 0, 2, 4, 6, 8, 10, 12. | `88:9F43`, `88:9F71`, `88:9F8A`, `88:9FF3`, `88:A023`, `88:A03C` |
| Spark Mandrill direct page | +$05 | 2 | Integer actor X. The 28-pixel stride precedes terrain adjustment. | `88:9FA0`, `88:9FA2`, `88:9FDF` |
| Spark Mandrill direct page | +$0F | 1 | Pose marker. Bit 7 before advance controls movement. The low nibble afterwards selects the temporary descriptor. | `88:9F5D`, `88:9F7E`, `88:9F8D`, `88:9FAA`, `88:A036` |
| Spark Mandrill direct page | +$11 | 1 | Facing bit 6. Right means positive movement, previous X minus one and retention at equality. | `88:9F91`, `88:9FC1`, `88:9FE5` |
| Spark Mandrill direct page | +$1A | 2 | Signed horizontal speed, cleared at launch and release. | `88:9F4C`, `88:9FF7` |
| Spark Mandrill direct page | +$1C | 2 | Upward speed in 1/256 pixel per visit. The high byte tests the apex. | `88:9F4A`, `88:9F65`, `88:9FF9` |
| Spark Mandrill direct page | +$1E | 1 | Gravity rate. Both phases use $40. | `88:9F52`, `88:9FFF` |
| Spark Mandrill direct page | +$20 | 2 | Temporary terrain record in bank $86. The alive-player path subsequently replaces it with a contact pointer. | `88:9FBF`, `88:A00B` |
| Spark Mandrill direct page | +$22 | 2 | Saved X integer. The traversal mutates this input to the side test. | `88:9FC7`, `88:9FCB` |
| Spark Mandrill direct page | +$2B | 1 | Either side bit (0 or 1) releases the grip. Bit 2 detects landing. | `88:9FD3`, `88:A013` |
| Spark Mandrill direct page | +$2F | 1 | Airborne status, set to $FF on launch and cleared at floor contact. | `88:9F56`, `88:A01F` |
| Spark Mandrill direct page | +$34 | 1 | Post-landing recovery counter, initialized to $20. | `88:A046` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:9F29` | `37 9F` | `88` | `88:9F37` | `88:9F26` | Start rise. |
| `88:9F2B` | `59 9F` | `88` | `88:9F59` | `88:9F26` | Gate gravity on the marker. |
| `88:9F2D` | `7A 9F` | `88` | `88:9F7A` | `88:9F26` | Wait for the grab. |
| `88:9F2F` | `8D 9F` | `88` | `88:9F8D` | `88:9F26` | Traverse the ceiling. |
| `88:9F31` | `02 A0` | `88` | `88:A002` | `88:9F26` | Drop to the floor. |
| `88:9F33` | `32 A0` | `88` | `88:A032` | `88:9F26` | Wait after landing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:9F26

Dispatch by the even offset in X.

```asm
; Source    M   X   Instruction       Interpretation
88:9F26   8   8   JMP ($9F29,X)     ; Read the PBR-relative word selected by +$03. The six action handlers precede the common recovery entry.
```

### 88:9F37

Start climbing without translating the actor.

```asm
; Source    M   X   Instruction       Interpretation
88:9F37   8   8   JSL $84AC9B       ; Face the current target. Equality chooses the right-facing bit.
88:9F3B   8   8   LDA #$02
88:9F3D   8   8   JSL $848F07       ; Install pose 2. The end marker gates the first movement.
88:9F41   8   8   LDA #$02
88:9F43   8   8   STA $03           ; Select rise for the next visit.
88:9F45   8   8   REP #$20
88:9F47  16   8   LDA #$06C3        ; Positive upward velocity is 1731 in units of 1/256 pixel per visit.
88:9F4A  16   8   STA $1C           ; Publish the initial vertical word.
88:9F4C  16   8   STZ $1A           ; Clear horizontal velocity, including the high byte.
88:9F4E  16   8   SEP #$20
88:9F50   8   8   LDA #$40
88:9F52   8   8   STA $1E           ; Gravity subtracts $40 on each movement call.
88:9F54   8   8   LDA #$FF
88:9F56   8   8   STA $2F           ; Set the airborne flag. No terrain query here.
88:9F58   8   8   RTS
```

### 88:9F59

Advance the rise script. Only negative markers permit a physics step.

```asm
; Source    M   X   Instruction       Interpretation
88:9F59   8   8   JSL $848EEA       ; Advance the sequence once, even during the stationary windup.
88:9F5D   8   8   LDA $0F
88:9F5F   8   8   BPL $88:9F79      ; N clear defers all motion.
88:9F61   8   8   JSL $8281E8       ; Subtract gravity, then subtract upward velocity from the 24-bit Y coordinate.
88:9F65   8   8   LDA $1D           ; Inspect the high byte of the new velocity.
88:9F67   8   8   BPL $88:9F79      ; Zero and positive velocities continue rising.
88:9F69   8   8   LDA #$07
88:9F6B   8   8   JSL $848F07       ; On the first negative result choose pose 7. No ceiling material is tested.
88:9F6F   8   8   LDA #$04
88:9F71   8   8   STA $03           ; Select the grabbing interval.
88:9F73   8   8   LDA #$0A
88:9F75   8   8   JSL $84A333       ; Request ten visits of vertical shake.
88:9F79   8   8   RTS
```

### 88:9F7A

Hang at the apex until the grab finishes.

```asm
; Source    M   X   Instruction       Interpretation
88:9F7A   8   8   JSL $848EEA       ; Advance pose 7 without applying gravity.
88:9F7E   8   8   LDA $0F
88:9F80   8   8   BPL $88:9F8C      ; Require bit 7 on the updated marker.
88:9F82   8   8   LDA #$08
88:9F84   8   8   JSL $848F07       ; Select the repeating traversal sequence 8.
88:9F88   8   8   LDA #$06
88:9F8A   8   8   STA $03           ; The first traversal check occurs next visit.
88:9F8C   8   8   RTS
```

### 88:9F8D

Use the marker from the preceding visit for the 28-pixel stride.

```asm
; Source    M   X   Instruction       Interpretation
88:9F8D   8   8   LDA $0F           ; Sample +$0F before any animation call.
88:9F8F   8   8   BPL $88:9FA6      ; A nonnegative marker skips translation. It still reaches the terrain test.
88:9F91   8   8   LDA $11
88:9F93   8   8   ASL A
88:9F94   8   8   ASL A             ; C receives facing bit 6 after two byte shifts.
88:9F95   8   8   REP #$20
88:9F97  16   8   LDA #$001C        ; Load +28 as a word. Neither REP nor LDA disturbs C.
88:9F9A  16   8   BCS $88:9F9F      ; Keep the positive step when facing right.
88:9F9C  16   8   LDA #$FFE4        ; Select −28 otherwise.
88:9F9F  16   8   CLC
88:9FA0  16   8   ADC $05           ; Add only to the integer X word after clearing carry.
88:9FA2  16   8   STA $05           ; Retain the X fractional byte at +$04.
88:9FA4  16   8   SEP #$20
```

### 88:9FA6

Use the new low nibble for the terrain record. Force a side test even with no stride.

```asm
; Source    M   X   Instruction       Interpretation
88:9FA6   8   8   JSL $848EEA       ; Advance pose 8 after the decision to stride.
88:9FAA   8   8   LDA $0F
88:9FAC   8   8   AND #$0F          ; Mask to four bits. The measured loop produces indices 0 through 3.
88:9FAE   8   8   STA $0000         ; Save the nibble in low WRAM, independent of actor D.
88:9FB1   8   8   ASL A
88:9FB2   8   8   ASL A             ; The two left shifts leave C clear for every nibble.
88:9FB3   8   8   ADC $0000         ; Compute five times the nibble.
88:9FB6   8   8   REP #$20
88:9FB8  16   8   AND #$00FF        ; Strip the prior B byte after widening.
88:9FBB  16   8   CLC
88:9FBC  16   8   ADC #$CFBD        ; Add the record directory base $CFBD. The side reader then adds five more bytes.
88:9FBF  16   8   STA $20           ; Publish the temporary pointer used by $84:91BE.
88:9FC1  16   8   LDA $10           ; Fetch +$11 in the high byte of this word.
88:9FC3  16   8   ASL A
88:9FC4  16   8   ASL A             ; C receives the same facing bit as in the earlier byte shifts.
88:9FC5  16   8   BCS $88:9FCB      ; Right-facing actors take the decrement path.
88:9FC7  16   8   INC $22           ; Increase the saved X by one. The side delta becomes −1 when still or −29 on a stride.
88:9FC9  16   8   BRA $88:9FCD      ; Join with M still 16.
```

### 88:9FCB

Apply the opposite bias on the right.

```asm
; Source    M   X   Instruction       Interpretation
88:9FCB  16   8   DEC $22           ; Decrease the saved X by one, producing a positive side delta of 1 or 29.
```

### 88:9FCD

Release on a wall, otherwise compare the player against corrected X.

```asm
; Source    M   X   Instruction       Interpretation
88:9FCD   8   8   SEP #$20          ; Both branches restore byte M before calling the terrain service.
88:9FCF   8   8   JSL $8491BE       ; The side pass reads +5..9 relative to the new pointer. The floor pass follows.
88:9FD3   8   8   LDA $2B           ; Read the fresh terrain flags.
88:9FD5   8   8   AND #$03
88:9FD7   8   8   BNE $88:9FEB      ; Bits 0 and 1 bypass the player comparison and start the drop immediately.
88:9FD9   8   8   REP #$20
88:9FDB  16   8   LDA $0BAD         ; Use the player integer X word.
88:9FDE  16   8   SEC
88:9FDF  16   8   SBC $05           ; With SEC, C means unsigned player X is at least the corrected actor X.
88:9FE1  16   8   SEP #$20
88:9FE3   8   8   ROR A             ; Rotate that carry into bit 7 after narrowing.
88:9FE4   8   8   LSR A             ; Align the result with facing bit 6.
88:9FE5   8   8   EOR $11           ; XOR the comparison with the stored facing.
88:9FE7   8   8   AND #$40
88:9FE9   8   8   BEQ $88:A001      ; Matching bits continue. At equality only the right-facing actor stays up.
```

### 88:9FEB

Select pose 7 and initiate the drop.

```asm
; Source    M   X   Instruction       Interpretation
88:9FEB   8   8   LDA #$07
88:9FED   8   8   JSL $848F07       ; Restart the grab pose even when the wall is the reason for release.
88:9FF1   8   8   LDA #$08
88:9FF3   8   8   STA $03           ; Choose substate 8.
88:9FF5   8   8   REP #$20
88:9FF7  16   8   STZ $1A           ; Clear the horizontal word.
88:9FF9  16   8   STZ $1C           ; Clear the vertical word, including the negative residual from the apex.
88:9FFB  16   8   SEP #$20
88:9FFD   8   8   LDA #$40
88:9FFF   8   8   STA $1E           ; Reinstall gravity $40 for the next visit.
88:A001   8   8   RTS               ; Shared traversal return. The continuing case skips all release writes.
```

### 88:A002

Integrate downward motion before each landing check.

```asm
; Source    M   X   Instruction       Interpretation
88:A002   8   8   JSL $8281E8       ; Starting from zero, the first downward displacement is $40 subpixels.
88:A006   8   8   REP #$20
88:A008  16   8   LDA #$CFB8        ; The fixed terrain base is $CFB8.
88:A00B  16   8   STA $20           ; Replace the temporary pointer. The measured floor reads begin at $CFBD.
88:A00D  16   8   SEP #$20
88:A00F   8   8   JSL $8491BE       ; Sweep without the traversal bias. The integer X coordinate has not moved.
88:A013   8   8   LDA $2B
88:A015   8   8   AND #$04          ; Select floor bit 2.
88:A017   8   8   BEQ $88:A031      ; If clear, return without advancing the drop animation.
88:A019   8   8   LDA #$05
88:A01B   8   8   JSL $848F07       ; Landing selects sequence 5.
88:A01F   8   8   STZ $2F           ; Clear airborne. The downward velocity word is retained.
88:A021   8   8   LDA #$0A
88:A023   8   8   STA $03           ; Switch to the landing handler.
88:A025   8   8   LDA #$4D
88:A027   8   8   JSL $8088A2       ; Send command $4D to the queue.
88:A02B   8   8   LDA #$1E
88:A02D   8   8   JSL $84A333       ; Request thirty visits of vertical shake.
88:A031   8   8   RTS
```

### 88:A032

Wait for the landing marker before recovery.

```asm
; Source    M   X   Instruction       Interpretation
88:A032   8   8   JSL $848EEA       ; Advance pose 5.
88:A036   8   8   LDA $0F
88:A038   8   8   BPL $88:A048      ; N clear returns without changing the recovery timer.
88:A03A   8   8   LDA #$0C
88:A03C   8   8   STA $03           ; Select the existing +$03=$0C handler at $88:A049.
88:A03E   8   8   LDA #$00
88:A040   8   8   JSL $848F07       ; Switch to pose 0.
88:A044   8   8   LDA #$20
88:A046   8   8   STA $34           ; Set 32 visits of recovery. The decrement starts on the next visit.
88:A048   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-spark-mandrill.md`
- `docs/parity/native-code/x1/x1-shared-88a068.md`
- `docs/parity/native-code/x1/x1-shared-88a334.md`
- `docs/parity/native-code/x1/x1-service-8490a0.md`
- `docs/parity/native-code/x1/x1-service-84a333.md`
- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `docs/parity/native-code/x1/x1-actor-30.md`
- `tools/parity/test_x1_boss_victory.py`
- `tools/parity/test_x1_mandrill_climb.py`
- `tools/parity/native_mandrill_climb.py`
- `XSharp.Bosses.X1/Mandrill.cs`
- `XSharp.Bosses.X1/Controllers/MandrillContact.cs`
- `XSharp.Bosses.X1/Controllers/SparkMandrillControl.cs`
- `XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs`
- `XSharp.Tests/X1MandrillAtlasTests.cs`

## Open questions

- Regression case. The stage 06 room test holds the player at X=7576 with damage gated, then sets the RNG word to 1 before visit 429. The first vertical step is visit 450. The apex at 477 leaves Y=842+172/256 and upward speed −61. Visit 523 selects traversal. The old marker $83 drives steps at 555 and 587. The latter reaches equality facing left at X=7576. Landing at 614 retains Y=930+44/256, then 626 selects recovery.
- Control. With the same start X=7632 and target X=7656, marker 2 on visit 539 samples (7664,815) before any stride. The wall corrects X to 7631 and starts the drop. A second, repositioned left-facing control (7472 toward 7456) touches (7431,814) at marker 3 on visit 547 and corrects X to 7481. These are fixed-target, first-slot probes, without a normal approach replay.
- Terrain reads. Traversal indices 0..3 produce temporary pointers $CFBD, $CFC2, $CFC7, $CFCC in DBR $86. The five-byte reads start at $CFC2, $CFC7, $CFCC, $CFD1, respectively. The drop exercised +5..8 of the record at $CFB8. No drop read of the inset byte +9 was needed in this vertical fall.
- XSharp comparison. MandrillContact.Collider uses the five bytes starting at each pointer. Mandrill.IMandrillFrame.Sweep supplies the unadjusted origin as previous X. X1EnemyTerrain consequently skips the side check on a stationary visit. See native_mandrill_climb.py for the production controller and independent diagnostics. Remaining cases include other target histories, hit interrupts, refights and the displayed shake. The same boss is specific to X1. No X2/X3 actor equivalence is assumed.
