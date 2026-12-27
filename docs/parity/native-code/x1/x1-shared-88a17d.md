# X1 — Spark Mandrill leap, landing and the simultaneous attack decision

X1 USA v1.0. $88:A17D begins at headerless file offset $04217D. Stage 06 actor $31 in phase 4 selects combat action +$02=$06 through $88:9D78 and the word at $88:9E32. The x1-spark-mandrill note owns the dispatch at $88:A16E and last word to recovery at $88:A1FB. Only the shared indexed JMP is included here to bind the other four words. M=8, X=8, binary mode, D at the actor ($0E68 here), DBR=$86. The handlers resume the post-action hit check at $88:9D7B by RTS. A weapon can replace the new action before the visit ends.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Spark Mandrill direct page | +$03 | 1 | Even substate. Values 0, 2, 4, 6 and 8 mean launch, wait, fly, land and recover. | `88:A17F`, `88:A1B1`, `88:A1D5`, `88:A1EE` |
| Spark Mandrill direct page | +$05 | 2 | Integer X used to calculate the horizontal word once. | `88:A191` |
| Spark Mandrill direct page | +$0F | 1 | Updated marker. Negative selects launch or recovery according to the current substate. | `88:A1A7`, `88:A1E8` |
| Spark Mandrill direct page | +$1A | 2 | Signed horizontal step equal to four times the initial integer offset. | `88:A195` |
| Spark Mandrill direct page | +$1C | 2 | Signed upward velocity before gravity. | `88:A19A` |
| Spark Mandrill direct page | +$1E | 1 | Gravity subtracted on each flight visit. | `88:A1A0` |
| Spark Mandrill direct page | +$20 | 2 | Temporary terrain record. The ordinary body lookup replaces it after RTS. | `88:A1BD` |
| Spark Mandrill direct page | +$2B | 1 | Terrain contact. Only bit 2 switches to landing here. | `88:A1C5` |
| Spark Mandrill direct page | +$2F | 1 | Airborne flag, also read if Shotgun Ice interrupts the leap. | `88:A1AD`, `88:A1D1` |
| Spark Mandrill direct page | +$34 | 1 | Recovery counter loaded on the last landing visit. | `88:A1F8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:A173` | `7D A1` | `88` | `88:A17D` | `88:A170` | Load horizontal and vertical speeds. |
| `88:A175` | `A3 A1` | `88` | `88:A1A3` | `88:A170` | Wait on pose 2. |
| `88:A177` | `B4 A1` | `88` | `88:A1B4` | `88:A170` | Fly and test the floor. |
| `88:A179` | `E4 A1` | `88` | `88:A1E4` | `88:A170` | Wait on pose 5. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:A170

Branch through the PBR-relative word selected by the even substate.

```asm
; Source    M   X   Instruction       Interpretation
88:A170   8   8   JMP ($A173,X)     ; The fifth word remains in the existing recovery review.
```

### 88:A17D

Choose the windup and both speeds without integrating position.

```asm
; Source    M   X   Instruction       Interpretation
88:A17D   8   8   LDA #$02
88:A17F   8   8   STA $03           ; Select substate 2 before setting the pose.
88:A181   8   8   LDA #$02
88:A183   8   8   JSL $848F07       ; Pose 2 gates launch on the negative marker.
88:A187   8   8   JSL $84AC9B       ; Set facing from the current integer X comparison.
88:A18B   8   8   REP #$20
88:A18D  16   8   LDA $0BAD         ; Read player integer X in word mode.
88:A190  16   8   SEC
88:A191  16   8   SBC $05           ; Subtract actor integer X with SEC. Fractions do not participate.
88:A193  16   8   ASL A
88:A194  16   8   ASL A             ; Two left shifts multiply the signed separation by four modulo 65536.
88:A195  16   8   STA $1A           ; Horizontal displacement per movement call in units of 1/256 pixel.
88:A197  16   8   LDA #$070D
88:A19A  16   8   STA $1C           ; Initial upward word $070D equals 1805.
88:A19C  16   8   SEP #$20
88:A19E   8   8   LDA #$40
88:A1A0   8   8   STA $1E           ; Store byte gravity $40. The first update comes after the marked visit.
88:A1A2   8   8   RTS
```

### 88:A1A3

Advance the pose until its end bit first appears.

```asm
; Source    M   X   Instruction       Interpretation
88:A1A3   8   8   JSL $848EEA       ; Advance pose 2 before testing +$0F.
88:A1A7   8   8   LDA $0F
88:A1A9   8   8   BPL $88:A1B3      ; N clear keeps the actor on the floor.
88:A1AB   8   8   LDA #$FF
88:A1AD   8   8   STA $2F           ; Set airborne to $FF. No translation on this visit.
88:A1AF   8   8   LDA #$04
88:A1B1   8   8   STA $03           ; Select the flight handler.
88:A1B3   8   8   RTS
```

### 88:A1B4

Integrate first, then correct against the room. A floor contact selects the landing pose.

```asm
; Source    M   X   Instruction       Interpretation
88:A1B4   8   8   JSL $8281E8       ; Apply gravity before movement, subtracting positive upward velocity from Y.
88:A1B8   8   8   REP #$20
88:A1BA  16   8   LDA #$CFB8        ; Use the same temporary record as the drop from the ceiling.
88:A1BD  16   8   STA $20           ; Publish $CFB8. The terrain pass indexes five bytes beyond that pointer.
88:A1BF  16   8   SEP #$20
88:A1C1   8   8   JSL $8491BE       ; Read the side fields at $86:CFBD..CFC1 on nonzero horizontal movement, then test head or floor.
88:A1C5   8   8   LDA $2B           ; The original contact flags include floor at bit 2.
88:A1C7   8   8   AND #$04
88:A1C9   8   8   BEQ $88:A1E3      ; Return without a pose advance if the floor bit is clear.
88:A1CB   8   8   LDA #$05
88:A1CD   8   8   JSL $848F07       ; Select pose 5 on landing.
88:A1D1   8   8   STZ $2F           ; Clear airborne but retain both velocity words.
88:A1D3   8   8   LDA #$06
88:A1D5   8   8   STA $03           ; Switch to landing substate 6.
88:A1D7   8   8   LDA #$4D
88:A1D9   8   8   JSL $8088A2       ; Queue command $4D.
88:A1DD   8   8   LDA #$1E
88:A1DF   8   8   JSL $84A333       ; Request 30 visits of vertical shake.
88:A1E3   8   8   RTS
```

### 88:A1E4

Wait for the landing marker before starting recovery.

```asm
; Source    M   X   Instruction       Interpretation
88:A1E4   8   8   JSL $848EEA       ; Advance pose 5 once.
88:A1E8   8   8   LDA $0F
88:A1EA   8   8   BPL $88:A1FA      ; Wait while bit 7 is clear.
88:A1EC   8   8   LDA #$08
88:A1EE   8   8   STA $03           ; Select recovery at $88:A1FB for the next visit.
88:A1F0   8   8   LDA #$00
88:A1F2   8   8   JSL $848F07       ; Return to pose zero.
88:A1F6   8   8   LDA #$20
88:A1F8   8   8   STA $34           ; Set the counter to 32. The expiry visit performs the weighted draw.
88:A1FA   8   8   RTS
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

- Regression. Stage 06 event 94, fixed player X=7576, starting boss (7632,930.5), input seed $0003 before visit 429. Windup starts at 430 with velocity (−224,1805). Airborne is set at 450. Movement occupies 451..506. The 56 steps move left 49 pixels. Floor at (7583,963) restores Y to 930+168/256 while retaining upward velocity −1779. Recovery starts at 518.
- Choice collision. At fixed player Y=930 the real player helper, weapon loop and first actor dispatch allow a single shot on 550 to interrupt the weighted choice. With energy $DC00, request zero on weapon $10 produces $0E and leaves $DB00. Request four produces $17 and leaves $DA80. Both start at (7592,927). The choice writes $06 before the hit writes $0A. A buster deals one without interruption. With energy $C0FF the ordinary ice request produces no shot.
- XSharp comparison. The 3f93d11e controller agrees on the measured trajectory and choice at the supplied contacts. MandrillContact.Collider uses inset zero where $86:CFC1 supplies 8. On the first step at X=7613 the native side Y samples are 923, 902, 944. The managed values are 923, 894, 952. The difference affects 49 visits without changing material in this room. See native_mandrill_ice.py. No general wall, input timing or stage parity is inferred. The actor is specific to X1.
