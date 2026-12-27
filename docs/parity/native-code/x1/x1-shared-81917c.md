# X1 — Action $32 consumes post-actor cues on the following player pass

X1 USA 1.0. $81:917C maps to headerless file offset $00917C. The ally at $88:A58A calls $84:A070 on the terminal frame of the second charge. The helper writes +$02 and +$6E with $32, clears +$03 and preserves +$30. $81:917E uses the substate as a byte offset into five local words. Script setup is $84:8F07 and one tick is $84:8EEA. The tested player, ally, window and task run in that order, with independent stacks for foreground and worker. DBR $86 maps $1F3C to the low WRAM mirror. $81:829C loads the action byte at +$02. The JMP at $81:829E reads a program-bank word without pushing a new address. D=$0BA8, DBR=$86, PBR=$81, M8, X8 and binary arithmetic. The player phase owns the RTS frame. Both widths are 8 on return. A, X, Y and arithmetic flags are scratch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$03 | 1 | Even byte offsets 0,2,4,6,8. Each visit can advance by at most one word. | `81:917C`, `81:9192`, `81:91A4`, `81:91BA`, `81:91D0` |
| Player direct page $0BA8 | +$13 | 1 | Delay of the displayed record. Setup in step 0 returns before decrement. | `81:9196`, `81:91AC`, `81:91C2`, `81:91D8` |
| Player direct page $0BA8 | +$14 | 2 | Script cursor supplied through group +$16. Read as a little-endian word by the probe. | `81:9196`, `81:91A8`, `81:91BE`, `81:91D4` |
| WRAM | $1F3C | 1 | Latest cue byte from the text worker. The first test uses truthiness, the rest use full equality. | `81:918B`, `81:919B`, `81:91B1`, `81:91C7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82D3` | `7C 91` | `81` | `81:917C` | `81:829E` | Player action $32. |
| `81:9181` | `8B 91` | `81` | `81:918B` | `81:917E` | Step 0. |
| `81:9183` | `9B 91` | `81` | `81:919B` | `81:917E` | Step 2. |
| `81:9185` | `B1 91` | `81` | `81:91B1` | `81:917E` | Step 4. |
| `81:9187` | `C7 91` | `81` | `81:91C7` | `81:917E` | Step 6. |
| `81:9189` | `D8 91` | `81` | `81:91D8` | `81:917E` | Step 8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:829E

Link action $32 in the shared indexed jump.

```asm
; Source    M   X   Instruction       Interpretation
81:829E   8   8   JMP ($82A1,X)     ; For X=$32 the jump reads the word at $81:82D3.
```

### 81:917C

Dispatch on the byte step. The table occupies $9181..$918A.

```asm
; Source    M   X   Instruction       Interpretation
81:917C   8   8   LDX $03           ; X receives the raw step. Five even offsets are produced by the normal chain.
81:917E   8   8   JMP ($9181,X)     ; PBR supplies the word bank and destination bank. No range check or stack change.
```

### 81:918B

Step 0 waits for any nonzero cue.

```asm
; Source    M   X   Instruction       Interpretation
81:918B   8   8   LDA $1F3C         ; Read the most recent worker publication.
81:918E   8   8   BEQ $81:919A      ; Zero preserves the previous pose and delay.
81:9190   8   8   LDA #$02
81:9192   8   8   STA $03           ; Select step 2. No fall-through into that handler.
81:9194   8   8   LDA #$01
81:9196   8   8   JSL $848F07       ; Set script 1 from A, leaving the initial delay at 8.
81:919A   8   8   RTS               ; Both paths return without ticking.
```

### 81:919B

Step 2 checks cue 2, then ticks.

```asm
; Source    M   X   Instruction       Interpretation
81:919B   8   8   LDA $1F3C
81:919E   8   8   CMP #$02          ; Full-byte equality sets Z. A high-bit alias is rejected.
81:91A0   8   8   BNE $81:91AC      ; Without equality advance the current script.
81:91A2   8   8   LDA #$04
81:91A4   8   8   STA $03           ; Advance to step 4 on equality.
81:91A6   8   8   LDA #$01
81:91A8   8   8   JSL $848F07       ; Reinstall script 1 even though the selector has not changed.
81:91AC   8   8   JSL $848EEA       ; Advance immediately. Delay 7 remains on a match.
81:91B0   8   8   RTS
```

### 81:91B1

Step 4 checks cue 3, then ticks.

```asm
; Source    M   X   Instruction       Interpretation
81:91B1   8   8   LDA $1F3C
81:91B4   8   8   CMP #$03          ; Only cue 3 advances the state.
81:91B6   8   8   BNE $81:91C2      ; On mismatch use the same tick without reinitializing.
81:91B8   8   8   LDA #$06
81:91BA   8   8   STA $03           ; Step 6 will be used on the following visit.
81:91BC   8   8   LDA #$03
81:91BE   8   8   JSL $848F07       ; Select script 3.
81:91C2   8   8   JSL $848EEA       ; Consume one delay unit on either path.
81:91C6   8   8   RTS
```

### 81:91C7

Step 6 checks cue 5 and joins the step 8 tail.

```asm
; Source    M   X   Instruction       Interpretation
81:91C7   8   8   LDA $1F3C
81:91CA   8   8   CMP #$05          ; Cue 4 leaves this step unchanged.
81:91CC   8   8   BNE $81:91D8      ; A mismatch also ticks through the shared tail.
81:91CE   8   8   LDA #$08
81:91D0   8   8   STA $03           ; Store the final step.
81:91D2   8   8   LDA #$04
81:91D4   8   8   JSL $848F07       ; Select script 4 and continue into the final handler.
```

### 81:91D8

Step 8 advances continuously, including after the final cue clears.

```asm
; Source    M   X   Instruction       Interpretation
81:91D8   8   8   JSL $848EEA       ; No further read of $1F3C from this step.
81:91DC   8   8   RTS               ; Return through the outer player dispatch frame.
```

## Sources

- `docs/parity/native-code/x1/x1-player-states.md`
- `tools/parity/test_x1_rescue_poses.py`
- `XSharp/Engine/Entities/Player.cs`
- `docs/parity/native-code/x1/x1-actor-scrap-robo.md`
- `docs/parity/native-code/x1/x1-shared-84a026.md`
- `docs/parity/native-code/x1/x1-service-819588.md`
- `XSharp.Enemies.X1/Enemies/Functional/IntroPlayerControl.cs`
- `docs/parity/native-code/x1/x1-shared-88a708.md`
- `docs/parity/native-code/x1/x1-shared-88a626.md`
- `tools/parity/test_x1_intro_successors.py`
- `tools/parity/test_x1_sigma_window.py`
- `XSharp.Enemies.X1/Enemies/Functional/IntroRescue.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroRescueMotion.cs`

## Open questions

- test_x1_rescue_poses resumes the ally walk with reference positions from the earlier Rev 1 fixture and the first weapon signal already supplied. Only the pinned USA 1.0 code executes. It produces $3B bit 6 at t1734, bit 0 before weapon reservation at t1935, and the terminal marker at t1956. At t1957 it clears bit 0, retains bit 6 and selects player $32. Clearing only bit 6 instead sends the ally to $0A and leaves the player at $2E. The player lock +$30 remains $2E in the conversation control.
- The last ascent is supplied at t2200. Held Start, the window and 313 scheduled grants from t2290..2602 publish cues 1,2,3,4,5,0 at the ends of t2291,2292,2299,2331,2382,2602. The next player visits read them. Cursor/delay are $CFA5/8 at t2292, $CFA5/7 at t2293, $CFCD/7 at t2300, $CFD0/7 at t2332 and $CFD5/7 at t2383. At t2603 the last script remains on $CFDB, delay 3. Synthetic cue 2 or $FF on the first visit still enters only step 2. Cue $82 cannot satisfy step 2.
- IntroPlayerControl.Speak uses these same entry and exact-cue conditions. IntroRescue.AdvanceDeparture reads the managed snapshot before advancing the conversation. Check these visit labels against real snapshot publication when validating the full update. The managed Stun path hardcodes group $66. The alternate $A4 setup requires an injected equipment bit in the Intro controls, with no demonstrated normal-stage divergence. X2 and X3 message timing and PPU submissions are untested by this path.
