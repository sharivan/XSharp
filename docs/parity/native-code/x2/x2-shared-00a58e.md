# X2 — Stage seven point four resumes into a second display setup

Entry `$00:A58E` at file offset `$00258E` in the unheadered image. The path with $D1=6 and $D2=4 has already selected stage seven and checkpoint four. It resumes from $00:A563 with $D3=0 and nonzero $D4. With D=0, DBR=$06, M8/X8 and binary arithmetic the request selector $30 precedes registration of a brightness task. Each $D3=2 visit tests the sign of $1F36 before deciding whether to run the normal object and display passes. A negative sample selects $D3=4 for a separate setup on the next visit. Three of six records are activated and the camera words reset. The synchronous brightness path starts with a fourteen-count wait already installed in $E0. The countdown runs on subsequent returns through $A556, reaching $D4=4 on the fourteenth decrement.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D | $D3 | 3 | Phase and two nested byte offsets. Only even values appear after setup. | `00:A556`, `00:A596`, `00:A5A7`, `00:A5B4`, `00:A64D`, `00:A64F` |
| D | $E0 | 1 | Fourteen-count wait, independent of the brightness delay. | `00:A63E`, `00:A647` |
| Low WRAM | $1F36 | 1 | Bit seven suppresses both normal passes on the sampled visit. | `00:A59D`, `00:A5A0` |
| Low WRAM | $1F21 | 3 | Three setup bytes, final values 6,4,4. | `00:A5C4`, `00:A5C7`, `00:A5CC` |
| Low WRAM | $00B4 | 1 | Brightness shadow cleared on exit from the update phase. | `00:A5A2`, `00:A644` |
| Low WRAM | $00B5 | 8 | Four cleared display position words. | `00:A5F9`, `00:A5FC`, `00:A5FF`, `00:A602` |
| Low WRAM | $1E5D | 2 | Camera X cleared before object setup. | `00:A5F3` |
| Low WRAM | $1E60 | 2 | Camera Y cleared before object setup. | `00:A5F6` |
| Six records from $0D18 stride $40 | +$00 | 2 | Active byte followed by initialization byte. Only these two bytes per record are assigned here. | `00:A615`, `00:A61B`, `00:A621`, `00:A627`, `00:A62D`, `00:A633` |
| Low WRAM | $1F54 | 1 | Completed launch count initially zero. | `00:A639` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A55B` | `61 A5` | `00` | `00:A561` | `00:A558` | Initial setup or resumed command. |
| `00:A55D` | `9D A5` | `00` | `00:A59D` | `00:A558` | Test sign before normal update. |
| `00:A55F` | `B4 A5` | `00` | `00:A5B4` | `00:A558` | Select the second pass. |
| `00:A5B9` | `BF A5` | `00` | `00:A5BF` | `00:A5B6` | Initialize six slots. |
| `00:A5BB` | `47 A6` | `00` | `00:A647` | `00:A5B6` | Decrement the wait. |
| `00:A5BD` | `52 A6` | `00` | `00:A652` | `00:A5B6` | Run until interrupted externally. |
| `00:A591` | `57 84 00` | encoded | `00:8457` | `00:A590` | Issue selector $30 before changing phase. |
| `00:A59B` | `41 86` | `00` | `00:8641` | `00:A59A` | Register $864D in slot $40 and return through the scheduler helper. |
| `00:A5AF` | `73 CE` | `00` | `00:CE73` | `00:A5AE` | Run the frame update before preparing display data. |
| `00:A5B2` | `5A D2` | `00` | `00:D25A` | `00:A5B1` | Tail through the display and Cx4 pass. |
| `00:A5C0` | `CC A1` | `00` | `00:A1CC` | `00:A5BF` | Run the shared reset and initial display preparation. |
| `00:A5D2` | `B6 AF` | `00` | `00:AFB6` | `00:A5D1` | Submit list $2C. |
| `00:A5D5` | `5F 81` | `00` | `00:815F` | `00:A5D4` | Wait before the next list. |
| `00:A5DA` | `B6 AF` | `00` | `00:AFB6` | `00:A5D9` | Submit list $5E. |
| `00:A5DD` | `5F 81` | `00` | `00:815F` | `00:A5DC` | Wait again. |
| `00:A5E2` | `11 80 01` | encoded | `01:8011` | `00:A5E1` | First palette-list request with Y=$5E. |
| `00:A5E8` | `11 80 01` | encoded | `01:8011` | `00:A5E7` | Second request with Y=$12. |
| `00:A5EE` | `11 80 01` | encoded | `01:8011` | `00:A5ED` | Last request with Y=$D0. |
| `00:A60A` | `9D 84 00` | encoded | `00:849D` | `00:A609` | Enter the $F9 request interface with A=$63. |
| `00:A610` | `57 84 00` | encoded | `00:8457` | `00:A60F` | Pass selector $1C to the table-driven interface. |
| `00:A645` | `F7 85` | `00` | `00:85F7` | `00:A644` | Run the synchronous brightness service. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A556

Reuse the reviewed scene branch to fix the program bank of its jump table.

```asm
; Source    M   X   Instruction       Interpretation
00:A556   8   8   LDX $D3           ; D3 is a byte displacement.
00:A558   8   8   JMP ($A55B,X)     ; Index three little-endian words without multiplying X.
```

### 00:A561

Reuse the checkpoint setup gate.

```asm
; Source    M   X   Instruction       Interpretation
00:A561   8   8   LDX $D4
00:A563   8   8   BNE $00:A58E      ; The previous visit incremented D4 before yielding.
```

### 00:A58E

Resume after the first setup.

```asm
; Source    M   X   Instruction       Interpretation
00:A58E   8   8   LDA #$30          ; A.low is the CPU request selector.
00:A590   8   8   JSL $008457       ; Issue selector $30 before changing phase.
00:A594   8   8   LDA #$02
00:A596   8   8   STA $D3           ; Select the test of $1F36.
00:A598   8   8   STZ $D4
00:A59A   8   8   JMP $8641         ; Register $864D in slot $40 and return through the scheduler helper.
```

### 00:A59D

Exit the update pass only when the sampled byte is negative.

```asm
; Source    M   X   Instruction       Interpretation
00:A59D   8   8   LDA $1F36         ; Includes the exact $80 case.
00:A5A0   8   8   BPL $00:A5AE      ; All nonnegative values retain the current phase.
00:A5A2   8   8   STZ $00B4         ; Clear the brightness shadow.
00:A5A5   8   8   LDA #$04
00:A5A7   8   8   STA $D3           ; Offset four reaches $A5B4 on the next dispatch.
00:A5A9   8   8   STZ $D4
00:A5AB   8   8   STZ $D5
00:A5AD   8   8   RTS               ; A.low=4, N=Z=0. The stores did not change flags.
```

### 00:A5AE

Nonnegative sample.

```asm
; Source    M   X   Instruction       Interpretation
00:A5AE   8   8   JSR $CE73         ; Run the frame update before preparing display data.
00:A5B1   8   8   JMP $D25A         ; Tail through the display and Cx4 pass.
```

### 00:A5B4

Second setup table.

```asm
; Source    M   X   Instruction       Interpretation
00:A5B4   8   8   LDX $D4           ; Read the direct-page substate.
00:A5B6   8   8   JMP ($A5B9,X)     ; Byte displacements 0, 2 and 4 cover setup, wait and scene loop.
```

### 00:A5BF

Program display controls, request order and camera reset.

```asm
; Source    M   X   Instruction       Interpretation
00:A5BF   8   8   JSR $A1CC         ; Run the shared reset and initial display preparation.
00:A5C2   8   8   LDA #$04
00:A5C4   8   8   STA $1F22         ; Use 4,4 after the leading 6 in the three control bytes.
00:A5C7   8   8   STA $1F23
00:A5CA   8   8   LDA #$06
00:A5CC   8   8   STA $1F21
00:A5CF   8   8   LDY #$2C
00:A5D1   8   8   JSR $AFB6         ; Submit list $2C.
00:A5D4   8   8   JSR $815F         ; Wait before the next list.
00:A5D7   8   8   LDY #$5E
00:A5D9   8   8   JSR $AFB6         ; Submit list $5E.
00:A5DC   8   8   JSR $815F         ; Wait again.
00:A5DF   8   8   LDY #$5E
00:A5E1   8   8   JSL $018011       ; First palette-list request with Y=$5E.
00:A5E5   8   8   LDY #$12
00:A5E7   8   8   JSL $018011       ; Second request with Y=$12.
00:A5EB   8   8   LDY #$D0
00:A5ED   8   8   JSL $018011       ; Last request with Y=$D0.
00:A5F1   8   8   REP #$20          ; Clear six words with byte indexes.
00:A5F3  16   8   STZ $1E5D
00:A5F6  16   8   STZ $1E60         ; Both camera words now zero.
00:A5F9  16   8   STZ $00B5
00:A5FC  16   8   STZ $00B7
00:A5FF  16   8   STZ $00B9
00:A602  16   8   STZ $00BB
00:A605  16   8   SEP #$20          ; Restore byte A before the control requests.
00:A607   8   8   LDA #$63
00:A609   8   8   JSL $00849D       ; Enter the $F9 request interface with A=$63.
00:A60D   8   8   LDA #$1C
00:A60F   8   8   JSL $008457       ; Pass selector $1C to the table-driven interface.
```

### 00:A613

Six first-word assignments.

```asm
; Source    M   X   Instruction       Interpretation
00:A613   8   8   LDA #$01
00:A615   8   8   STA $0D18         ; Primary record active with initialization byte zero.
00:A618   8   8   STZ $0D19
00:A61B   8   8   STA $0D58         ; First follower enabled.
00:A61E   8   8   STZ $0D59
00:A621   8   8   STZ $0D98         ; Three initially inactive launch records.
00:A624   8   8   STZ $0D99
00:A627   8   8   STZ $0DD8
00:A62A   8   8   STZ $0DD9
00:A62D   8   8   STZ $0E18
00:A630   8   8   STZ $0E19
00:A633   8   8   STA $0E58         ; Last follower enabled.
00:A636   8   8   STZ $0E59
00:A639   8   8   STZ $1F54         ; Reset the count seen by the inline queue producer.
```

### 00:A63C

Existing brightness caller, repeated here for the installed count.

```asm
; Source    M   X   Instruction       Interpretation
00:A63C   8   8   LDA #$0E
00:A63E   8   8   STA $E0           ; Fourteen future decrements.
00:A640   8   8   LDA #$02
00:A642   8   8   STA $D4           ; Select the wait before entering the ramp.
00:A644   8   8   JMP $85F7         ; Run the synchronous brightness service.
```

### 00:A647

Countdown and shared return.

```asm
; Source    M   X   Instruction       Interpretation
00:A647   8   8   DEC $E0           ; A zero input wraps.
00:A649   8   8   BNE $00:A651      ; Nonzero count returns immediately.
00:A64B   8   8   LDA #$04
00:A64D   8   8   STA $D4           ; Select the inner loop for the next dispatch.
00:A64F   8   8   STZ $D5           ; Reset its own upload selector.
00:A651   8   8   RTS               ; RTS leaves the last decrement flags on the waiting path and N=Z=0 on transition.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-shared-008641.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/native-code/x2/x2-service-008457.md`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2CheckpointTeleportTests.cs`
- `tools/parity/test_x2_bank00_scenes.py`

## Open questions

- Regression starts at $A556. With empty objects and ready device inputs, $00 and $7F each execute $CE73 and $D25A and advance $09CC. With $80 and $FF neither service runs. Verify scheduler slot $40, two list requests and two waits, the three real $01:8011 calls, all six first words and the countdown. An injected zero in $E0 decrements to $FF and stays in phase two.
- The initial visit isolates its checkpoint and list calls. The second setup isolates $A1CC, the $AFB6 lists, scheduler waits and the two command interfaces. Bytes at record offset two survive these explicit first-word writes. A separate execution of $A1CC through the final jump to $815F, intercepting only the $AFB6 list, verifies that $DA55 clears all 384 bytes of these records and preserves the three recovered part bytes. Capture the actual $1F36 writer, the resume schedule and the starting camera to bind the timeline to screen output.
- X2CheckpointTeleportTests.CheckPackages enumerates shipped checkpoint IDs. In stage seven the extra selector four is outside the shipped set. OverdriveOstrichControl covers event $35 with its own defeat and room requests. That model alone cannot initialize these six fixed addresses or identify the producer of the sign bit.
