# X1 — Action $22 times the descending beam, terrain probe and landing

X1 USA 1.0. $81:89F0 maps to headerless file offset $0089F0. The normal phase-zero initializer at $81:81C7 writes action $22. A nonzero $1F7F replaces it with $44 before the first dispatch. $80:E689 reads checkpoint +3,+5 and +$1C for X, Y and the terrain delay. After the player update $81:9D66..9D6A skips $84:91BE while +$64 is nonzero, including on the setup visit. The count never blocks the test of previously saved contact in this action. $81:829C loads the action byte at +$02. The JMP at $81:829E reads a program-bank word without pushing a new address. D=$0BA8, DBR=$86, PBR=$81, M8, X8 and binary arithmetic. The player phase owns the RTS frame. Both widths are 8 on return. A, X, Y and arithmetic flags are scratch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$02 | 1 | Action selector. $22 for the ordinary route. Zero after the marker return. | `81:829E`, `81:8A3D` |
| Player direct page $0BA8 | +$03 | 1 | Step offset 0, 2 or 4. | `81:89F0`, `81:89FD`, `81:8A29` |
| Player direct page $0BA8 | +$07 | 3 | Y in 1/256 pixel units, fraction first. The late terrain pass can correct the integer position. | `81:8A34` |
| Player direct page $0BA8 | +$0F | 1 | Bit 7 of the current script marker. Only step 4 reads it here. | `81:8A39`, `81:8A3B`, `81:8A40` |
| Player direct page $0BA8 | +$13 | 1 | Script delay. The last landing marker reports $FF at first observation. | `81:8A2F`, `81:8A40` |
| Player direct page $0BA8 | +$1A | 2 | Signed horizontal velocity cleared on setup. | `81:8A05`, `81:8A34` |
| Player direct page $0BA8 | +$1C | 2 | Signed vertical velocity. Up is positive. The tests observe -2048 through release. | `81:8A0A`, `81:8A34`, `81:8A3D` |
| Player direct page $0BA8 | +$2B | 2 | Separate contact bytes. The prologue ORs these into +$5E before the action. | `81:89FF`, `81:8A01`, `81:8A21` |
| Player direct page $0BA8 | +$5E | 1 | Snapshot before integration. Bit 2 enters the landing pose. | `81:8A21`, `81:8A23`, `81:8A25` |
| Player direct page $0BA8 | +$64 | 1 | Countdown loaded from the checkpoint. It governs the subsequent terrain test. | `81:8A1B`, `81:8A1F`, `81:8A2B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82C3` | `F0 89` | `81` | `81:89F0` | `81:829E` | Player action $22. |
| `81:89F5` | `FB 89` | `81` | `81:89FB` | `81:89F2` | Step 0. Initialize the descending beam. |
| `81:89F7` | `1B 8A` | `81` | `81:8A1B` | `81:89F2` | Step 2. Count and test the saved terrain bit. |
| `81:89F9` | `39 8A` | `81` | `81:8A39` | `81:89F2` | Step 4. Wait for the next visit after the terminal marker. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:829E

Link action $22 in the shared indexed jump.

```asm
; Source    M   X   Instruction       Interpretation
81:829E   8   8   JMP ($82A1,X)     ; For X=$22 the jump reads the word at $81:82C3.
```

### 81:89F0

Use even byte offsets into a three-word table. There is no bounds check.

```asm
; Source    M   X   Instruction       Interpretation
81:89F0   8   8   LDX $03           ; X receives the step, independent of the countdown.
81:89F2   8   8   JMP ($89F5,X)     ; Jump through the word at $81:89F5 + X using PBR.
```

### 81:89FB

Step 0 changes velocities and selects a script without integrating or decrementing.

```asm
; Source    M   X   Instruction       Interpretation
81:89FB   8   8   LDA #$02
81:89FD   8   8   STA $03           ; The next visit enters step 2.
81:89FF   8   8   STZ $2B           ; Clear both contact sources after the common player prologue sampled them.
81:8A01   8   8   STZ $2C
81:8A03   8   8   REP #$20          ; Use M16 with X8.
81:8A05  16   8   STZ $1A           ; Set the horizontal word to zero.
81:8A07  16   8   LDA #$F800        ; Signed $F800 is -2048 in the upward-positive convention.
81:8A0A  16   8   STA $1C           ; The integrator subtracts this value, so Y rises numerically by 8 pixels per call.
81:8A0C  16   8   SEP #$20          ; Return to M8.
81:8A0E   8   8   LDA #$0E
81:8A10   8   8   JSL $8088CD       ; Submit CPU command $0E once.
81:8A14   8   8   LDA #$47
81:8A16   8   8   JSL $848F07       ; Load script $47. Its negative marker is irrelevant during descent.
81:8A1A   8   8   RTS
```

### 81:8A1B

Step 2 decrements only a nonzero count. The floor test is unconditional.

```asm
; Source    M   X   Instruction       Interpretation
81:8A1B   8   8   LDA $64
81:8A1D   8   8   BEQ $81:8A21      ; Z set preserves zero.
81:8A1F   8   8   DEC $64           ; The later terrain pass sees the decremented byte in this same update.
81:8A21   8   8   LDA $5E           ; Read the snapshot of +$2B OR +$2C at $81:813C..8140.
81:8A23   8   8   BIT #$04          ; Immediate BIT sets Z from bit 2 and preserves N and V.
81:8A25   8   8   BEQ $81:8A34      ; Zero goes to the position integrator even if the count just reached zero.
81:8A27   8   8   LDA #$04
81:8A29   8   8   STA $03           ; Select step 4 on prior support. Skip integration.
81:8A2B   8   8   STZ $64           ; Force the count to zero, even when +$2C supplied early support.
81:8A2D   8   8   LDA #$48
81:8A2F   8   8   JSL $848F07       ; Initialize script $48 without advancing it here.
81:8A33   8   8   RTS
```

### 81:8A34

Step 2 without prior support.

```asm
; Source    M   X   Instruction       Interpretation
81:8A34   8   8   JSL $82820A       ; Add signed VX to +$04..06 and subtract signed VY from +$07..09. No gravity or script tick.
81:8A38   8   8   RTS
```

### 81:8A39

Step 4 looks at the pre-tick marker and ignores current terrain.

```asm
; Source    M   X   Instruction       Interpretation
81:8A39   8   8   LDA $0F           ; N receives bit 7 of the current marker.
81:8A3B   8   8   BPL $81:8A40      ; Advance only when the old marker is nonnegative.
81:8A3D   8   8   JMP $95CC         ; Tail to $81:95CC. SEP #$30 then clear +$55, +$2F, +$02 and +$03. Velocity is unchanged.
```

### 81:8A40

Nonterminal step 4.

```asm
; Source    M   X   Instruction       Interpretation
81:8A40   8   8   JSL $848EEA       ; A terminal marker produced now cannot complete the action until the next call.
81:8A44   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-player-states.md`
- `tools/parity/test_x1_spawn_delay.py`
- `XSharp/Engine/Entities/Player.cs`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-water-surface.md`
- `docs/parity/native-checkpoints/README.md`
- `tools/parity/native_checkpoints.py`
- `tools/parity/test_x1_player_stagger.py`
- `tools/parity/test_x1_sigma_return.py`
- `XSharp.Tests/LadderGapPhysicsTests.cs`

## Open questions

- test_x1_spawn_delay starts a selected physical record with its foreground and camera. It stops phase zero before $81:8246 and tests the phase-two handler on a separate CPU with the resulting WRAM. For each visit supply the preceding integer coordinates, logic clock and empty queues. Run the player fragment $81:8136 up to $81:8167, the terrain pass $80:D274 up to $80:D285 and the camera at $80:DDF1. Actor slots, runtime map edits, device reads and visual presentation are outside the measurement.
- Use --complete for all 43 physical entries under the ordinary route. This includes 00/2 and 05/2, which are absent from the default Sandbox list. The 44th record, 00/3, is covered separately with $1F7F=1 as in test_x1_sigma_return. The ordinary test does not assert that every checkpoint is reachable by normal play.
- At t0 initialize the beam. Call the first floor-bit visit C. Stage 00 CP0 has delay 14 and C=14 at Y=367. Stage 01 CP0 has delay 18, C=20 at Y=415 and first terrain call at t18. Longer falls 01/1, 05/1 and 08/1 reach C=54,82,84 with final camera tops 543,527,768. In all ordinary tests the first correction leaves Y at origin + 8*C - 1. Script $48 starts on C+1, the sign bit first appears on C+8 and action zero is stored on C+9. No player steering or moving support is supplied.
- Force +$64 to zero before t0 and 17 records land earlier. Thirteen of these already touch a solid at t0. As a separate control inject +$2C bit 2 on step 2 with 18 remaining. This enters step 4 without moving and unlocks terrain immediately. This proves the gate order without asserting a natural early-contact producer.
- Player.cs uses LatchTeleportContact for the strict X1 profile. It decrements before the current sweep and reads WasLanded for the pose transition. Ordinary X1 keeps checks disabled on the update that reduces the count to zero, then tests support. LadderGapPhysicsTests includes the CP0 floors of 00, 06 and 07. Compare also 06/1, where the eighth step must land at Y=831, and 06/2, where the old foot exits a solid at that same step. A material-zero Map and an absent Map can take different paths through GetMapFrom. Do not infer a package discrepancy from a sparse synthetic layout.
