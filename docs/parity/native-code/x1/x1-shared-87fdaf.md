# X1 — Airport checkpoint two, strict crossing and 29 failed alignments

X1 USA v1.0, $87:FDAF at headerless file offset $03FDAF. The scanner admits event 105 without a seeded slot. Equality with X 7040 leaves the player in motion. At 7041 the event locks the player and tests alignment immediately. The camera overshoots by one on 406, then aligns on 407 and the event creates actor $52.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Room event $1D08 | +$01 | 1 | Event phase. | `87:FD4F`, `87:FD5C`, `87:FDA5` |
| Room event $1D08 | +$05 | 2 | Boundary X. | `87:FD60`, `87:FD6E` |
| Low WRAM | $0BAD | 2 | Current integer player X. | `87:FD62`, `87:FD70` |
| Low WRAM | $1E4D | 2 | Camera left after the foreground step. | `87:FDA9` |
| Low WRAM | $1E60 | 2 | Upper horizontal limit and alignment target. | `87:FD80`, `87:FDAC` |
| Low WRAM | $1F49 | 1 | Pending room entry. | `87:FDA0`, `87:FDBF` |
| Low WRAM | $0BAA | 1 | Forced action. | `84:9FE8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:FD54` | `5A FD` | `87` | `87:FD5A` | `87:FD51` | Initial gate. |
| `87:FD56` | `6C FD` | `87` | `87:FD6C` | `87:FD51` | Crossing. |
| `87:FD58` | `A7 FD` | `87` | `87:FDA7` | `87:FD51` | Retry. |
| `87:FD9D` | `E6 9F 84` | encoded | `84:9FE6` | `87:FD9C` | Hold player. |
| `87:FDB2` | `21 83 82` | encoded | `82:8321` | `87:FDB1` | Allocate body. |
| `87:FDC3` | `98 83 82` | encoded | `82:8398` | `87:FDC2` | Clear event. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:FD4F

Select the room event phase.

```asm
; Source    M   X   Instruction       Interpretation
87:FD4F   8   8   LDX $01
87:FD51   8   8   JMP ($FD54,X)     ; Three entries, indexed by a byte offset in bank $87.
```

### 87:FD5A

First actor visit after the scanner claim.

```asm
; Source    M   X   Instruction       Interpretation
87:FD5A   8   8   LDA #$02
87:FD5C   8   8   STA $01           ; Set phase two on 289.
87:FD5E   8   8   REP #$20
87:FD60  16   8   LDA $05
87:FD62  16   8   CMP $0BAD         ; Compare against the live player after successful admission on 288.
87:FD65  16   8   BCC $87:FD68      ; The player is still left of the boundary.
87:FD67  16   8   RTL
```

### 87:FD6C

Wait for a strict crossing.

```asm
; Source    M   X   Instruction       Interpretation
87:FD6C   8   8   REP #$20
87:FD6E  16   8   LDA $05
87:FD70  16   8   CMP $0BAD         ; On 377 both values are 7040.
87:FD73  16   8   BCC $87:FD76      ; Carry clears on 378 when player X reaches 7041.
87:FD75  16   8   RTL
```

### 87:FD76

Apply the ordinary stage bounds.

```asm
; Source    M   X   Instruction       Interpretation
87:FD76  16   8   LDX $1F7A
87:FD79  16   8   CPX #$09
87:FD7B  16   8   BCS $87:FD91      ; Stage five follows the regular arm.
87:FD7D  16   8   LDA #$1B60
87:FD80  16   8   STA $1E60         ; Both horizontal limits become 7008.
87:FD83  16   8   STA $1E5E
87:FD86  16   8   LDA #$002F
87:FD89  16   8   STA $1E6E
87:FD8C  16   8   STA $1E68         ; Both vertical limits become 47.
87:FD8F  16   8   BRA $87:FD9A
```

### 87:FD9A

Hold once and keep polling with exact equality.

```asm
; Source    M   X   Instruction       Interpretation
87:FD9A  16   8   SEP #$20
87:FD9C   8   8   JSL $849FE6       ; Set the player action once.
87:FDA0   8   8   INC $1F49         ; Increment the pending byte from zero.
87:FDA3   8   8   LDA #$04
87:FDA5   8   8   STA $01           ; All further attempts start at phase four.
87:FDA7   8   8   REP #$20
87:FDA9  16   8   LDA $1E4D         ; Read the live camera. This is 6916 on the first hold.
87:FDAC  16   8   CMP $1E60
87:FDAF  16   8   BNE $87:FDC6      ; Twenty-nine mismatches through visit 406 inclusive, ending with 7009.
87:FDB1  16   8   JSL $828321       ; Alignment at 7008 on 407 allows the first search.
```

### 87:FDC6

Pending alignment return.

```asm
; Source    M   X   Instruction       Interpretation
87:FDC6  16   8   RTL               ; No allocation while misaligned.
```

### 87:FDB5

The allocator returns M8 and X16.

```asm
; Source    M   X   Instruction       Interpretation
87:FDB5   8  16   BNE $87:FDC6
87:FDB7   8  16   INC $0000,X       ; Activate the first regular slot $0E68.
87:FDBA   8  16   LDA #$52
87:FDBC   8  16   STA $000A,X       ; Store ID $52. The regular pass already ran this visit.
87:FDBF   8  16   STZ $1F49         ; Clear the pending byte after admission.
87:FDC2   8  16   JML $828398       ; Release the event.
```

### 84:9FE6

Hold the player at (7041,207).

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8   8   LDA #$1E
84:9FE8   8   8   STA $0BAA         ; Install action $1E.
84:9FEB   8   8   STZ $0BAB         ; Clear the substep.
84:9FEE   8   8   STA $0C16         ; Mirror the hold.
84:9FF1   8   8   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-event-20.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-2f.md`
- `docs/parity/native-code/x1/x1-shared-87de3f.md`
- `docs/parity/native-code/x1/x1-shared-87dde0.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_eagle_scroll.py`
- `tools/parity/test_x1_boss_victory.py`
- `XSharp.Bosses.X1/Controllers/StormEagleControl.cs`
- `tools/parity/test_x1_eagle_checkpoint.py`

## Open questions

- A17, stage 05 checkpoint two. Use the stage preload, READY and bounded player actions from the prior controls. Execute the reset seed store and hold right from 175 through 759. The initial player X is 6800 with camera (6672,0). This fixture starts the checkpoint with zero previous X, the crossing case of test_x1_eagle_scroll. The $2F latch $1F45 is two when READY releases.
- No actor, HP, gate, alignment, terrain or camera adjustment during the approach. Observe the calls to $80:87A2 on 408 and 728 at the caller and omit the external operation. The clock numbers refer to scheduler visits. Interrupts, asynchronous transfers, hardware responses and presentation are outside this test.
- The event claim at (6909,207) uses camera left 6784. The room marker points to $FC0F and remains in $1D08 until admission. Checkpoint startup with a retained previous X above 5712 can change the camera shake history. This checkpoint test is independent of the initial boarding route.
- Comparison with XSharp master 999a448e642383ac27becbd99b747a622864db12, XSharp.Bosses.X1/Controllers/StormEagleControl.cs and XSharp.Tests/X1AirportCheckpointTests.cs. StormEagleRoomControl.Advance makes the same distinction between first check, strict crossing and equality for spawning. Its call frequency and camera shake remain host-dependent.
