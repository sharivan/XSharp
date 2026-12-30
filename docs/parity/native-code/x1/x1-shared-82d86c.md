# X1 — Eagle boarding contact limits and the second vertical correction

X1 USA v1.0, $82:D86C at headerless file offset $01586C. The actor tests the standing player on every visit. X 6164 through 6262 at Y 354 includes both horizontal edges. The entry at X 6208 still accepts Y 360. At 361 the resolver uses the side path. A new overlap occurs after the actor changes the rectangle on the last folding visit.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$2C | 2 | Bit zero records the upper-face contact. | `82:D82E`, `87:C0AE`, `87:C0B9`, `87:C0D6` |
| Low WRAM | $0BCF | 1 | Player health and high flag. | `82:D7D5` |
| Low WRAM | $0BB0 | 2 | Current integer player Y before the carry. | `82:D869`, `82:D86C` |
| Low WRAM | $0BD4 | 2 | Player contact flags. | `82:D81E`, `82:D870` |
| Low WRAM | $1F81 | 1 | Checkpoint index. | `87:C0E3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:C0B1` | `D0 D7 82` | encoded | `82:D7D0` | `87:C0B0` | Check both rectangles. |
| `87:C0BE` | `0E C7 82` | encoded | `82:C70E` | `87:C0BD` | Apply the actor displacement. |
| `82:D7E0` | `0E 9C 84` | encoded | `84:9C0E` | `82:D7DF` | Compute overlap. |
| `87:C0E7` | `F2 9F 84` | encoded | `84:9FF2` | `87:C0E6` | Hold the player. |
| `87:C0EB` | `5F C3` | `87` | `87:C35F` | `87:C0EA` | Retire other regular actors. |
| `87:C0EE` | `8B A2 84` | encoded | `84:A28B` | `87:C0ED` | Clear projectiles. |
| `87:C0F2` | `A7 A2 84` | encoded | `84:A2A7` | `87:C0F1` | Reset weapon effects. |
| `87:C0D0` | `D6 C0` | `87` | `87:C0D6` | `87:C0B6` | Wait for a rider. |
| `87:C0D2` | `03 C1` | `87` | `87:C103` | `87:C0B6` | Fold and move. |
| `87:C0D4` | `71 C1` | `87` | `87:C171` | `87:C0B6` | Approach the map updates. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:C0AE

Contact precedes the secondary routine and may enable a later carry.

```asm
; Source    M   X   Instruction       Interpretation
87:C0AE   8   8   STZ $2C           ; Clear the rider byte before each new test.
87:C0B0   8   8   JSL $82D7D0       ; Test with the currently installed rectangle.
87:C0B4   8   8   LDX $02
87:C0B6   8   8   JSR ($C0D0,X)     ; This callee may replace the rectangle or move the actor.
87:C0B9   8   8   LDA $2C           ; Inspect the latch after the call.
87:C0BB   8   8   BEQ $87:C0C1
87:C0BD   8   8   JSL $82C70E       ; Apply the change from the actor snapshot to the already corrected player.
```

### 82:D7D0

Use the low seven health bits before the player overlap test.

```asm
; Source    M   X   Instruction       Interpretation
82:D7D0   8   8   PHP               ; The deck calls with byte A and byte indices.
82:D7D1   8   8   SEP #$20
82:D7D3   8   8   REP #$10
82:D7D5   8  16   LDA $0BCF
82:D7D8   8  16   AND #$7F          ; The $80 control misses. The $81 control passes.
82:D7DA   8  16   BEQ $82:D7E5
82:D7DC   8  16   LDX #$0BA8        ; Point X at the player.
82:D7DF   8  16   JSL $849C0E       ; Resolve both rectangles including their signed offsets.
82:D7E3   8  16   BCS $82:D7E7      ; Set carry leaves signed separations and penetrations in the scratch words.
82:D7E5   8  16   PLP
```

### 82:D7E6

Return to this byte-index caller after PLP.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E6   8   8   RTL               ; Return on failed health or contact.
```

### 82:D7E7

A vertical penetration of eight takes the side path.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E7   8  16   REP #$20
82:D7E9  16  16   LDA $0BAD
82:D7EC  16  16   SEC
82:D7ED  16  16   SBC $0BCA         ; Subtract the previous player integer X.
82:D7F0  16  16   STA $0008
82:D7F3  16  16   LDA $0006         ; Read the inclusive Y penetration.
82:D7F6  16  16   CMP #$0008
82:D7F9  16  16   BCC $82:D823      ; At Y 360 the upper contact still qualifies. At 361 this path continues horizontally.
82:D7FB  16  16   LDX #$0002
82:D7FE  16  16   LDA $0004
82:D801  16  16   CMP #$0008
82:D804  16  16   BCC $82:D809      ; Small horizontal overlaps skip the cap.
82:D806  16  16   LDA #$0007
82:D809  16  16   DEC A             ; Remove the inclusive unit.
82:D80A  16  16   LDY $0000
82:D80D  16  16   BPL $82:D816      ; Choose the sign from the relative X.
82:D80F  16  16   LDX #$0001
82:D812  16  16   EOR #$FFFF
82:D815  16  16   INC A
82:D816  16  16   CLC
82:D817  16  16   ADC $0BAD
82:D81A  16  16   STA $0BAD         ; The two shallow controls end at X 6164 and 6262.
82:D81D  16  16   TXA
82:D81E  16  16   TSB $0BD4         ; Record the side in the player contact flags.
82:D821  16  16   BRA $82:D873
```

### 82:D823

The upper face produces a rider bit and an upward correction of zero to two.

```asm
; Source    M   X   Instruction       Interpretation
82:D823  16  16   LDX #$0008
82:D826  16  16   LDY $0002
82:D829  16  16   BPL $82:D845      ; A negative relative Y continues to the upper face.
82:D82B  16  16   LDA #$0001
82:D82E  16  16   TSB $2C           ; Set bit zero in the current actor word.
82:D830  16  16   LDX #$0004        ; Player contact mask four.
82:D833  16  16   LDA $0006
82:D836  16  16   CMP #$0004
82:D839  16  16   BCC $82:D83E      ; Inclusive overlap one is possible at the edge.
82:D83B  16  16   LDA #$0003        ; Cap at three.
82:D83E  16  16   DEC A             ; Remove the inclusive unit before negating.
82:D83F  16  16   EOR #$FFFF
82:D842  16  16   INC A
82:D843  16  16   BRA $82:D868      ; A zero correction can still leave a rider.
```

### 82:D868

Commit the correction before the movement routine.

```asm
; Source    M   X   Instruction       Interpretation
82:D868  16  16   CLC
82:D869  16  16   ADC $0BB0
82:D86C  16  16   STA $0BB0         ; On visit 17 after boarding this first store changes 339 to 338. On visit 18 it keeps 337.
82:D86F  16  16   TXA
82:D870  16  16   TSB $0BD4         ; Merge the upper-face flag.
82:D873  16  16   PLP               ; Restore caller widths.
```

### 82:D874

Back to byte A and indices.

```asm
; Source    M   X   Instruction       Interpretation
82:D874   8   8   RTL               ; Return with the original status.
```

### 87:C0D6

Only the contact cases select the checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
87:C0D6   8   8   LDA $2C           ; Read the actual contact result.
87:C0D8   8   8   BEQ $87:C100      ; A miss leaves phase zero.
87:C0DA   8   8   LDA #$02
87:C0DC   8   8   STA $02           ; Select the folding sequence.
87:C0DE   8   8   STA $0C0C
87:C0E1   8   8   LDA #$02
87:C0E3   8   8   STA $1F81         ; Checkpoint two.
87:C0E6   8   8   JSL $849FF2       ; Request action $46.
87:C0EA   8   8   JSR $C35F
87:C0ED   8   8   JSL $84A28B
87:C0F1   8   8   JSL $84A2A7
87:C0F5   8   8   INC $1F41         ; Record the start of boarding.
```

## Sources

- `docs/parity/native-code/x1/x1-shared-87c242.md`
- `docs/parity/native-code/x1/x1-shared-849ff2.md`
- `docs/parity/native-code/x1/x1-actor-28.md`
- `tools/parity/test_x1_banks07_08.py`
- `tools/parity/test_x1_boarding_overlap.py`

## Open questions

- A17. Independent stage 05 actor dispatches with D $0E68, DB $86 and the original event 97 coordinates (5632,208). Give the player the standing rectangle $A552 and 16 HP for the centered run. The dispatcher snapshots the body position on each call. The test clears the work count and leaves contact, descent, carry and route updates to the CPU. No injected latch or contact hook. These calls omit player updates, terrain, the outer scheduler and presentation.
- The twelve single-contact controls vary one edge or the low health test. The vertical thresholds at the center are 353/354 and 360/361. At Y 354 horizontal probes cover 6163/6164 and 6262/6263. The lower face and alternative player rectangles remain separate.
- Comparison with XSharp 999a448e642383ac27becbd99b747a622864db12, XSharp.Bosses.X1/EagleBoarding.cs and XSharp.Tests/X1AirportRoutesTests.cs. Board agrees with the tested limits for the initial rectangle. Once boarding starts, the native actor continues to call the same resolver before its inner state.
