# X1 — Ride Armor and two Vile landings, marker consumption and input priority

X1 USA v1.0, $83:82FF at headerless file offset $0182FF. The vehicle completes setup at $83:82FF. The Intro passenger reaches $83:D3B7 and stage 09 actor $67 reaches $83:EC22. These are three consumers of the same selector timing in two pose groups. The uninterrupted paths first see the negative marker after fourteen advances. Visit fifteen changes to actions $02, $04 and $00 respectively without ticking again.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $4A at $AF:C2CE | +$0008 | 2 | Selector $04. Add the word to the group base for $AF:C34B. Initial duration 2, marker $00 and image $10. | `83:8306` |
| Group $52 at $AF:C600 | +$0008 | 2 | Selector $04. Add the word to the group base for $AF:C673. Initial duration 2, marker $00 and image $10. | `83:D3B3`, `83:EC1E` |
| D = vehicle, Intro or fortress actor | +$02 | 1 | Action offset from the corresponding table. | `83:80E1`, `83:CFB4`, `83:E866`, `83:86F1` |
| D = vehicle, Intro or fortress actor | +$03 | 1 | One-time latch. | `83:82D9`, `83:D395`, `83:EC00`, `83:86F3` |
| D = vehicle, Intro or fortress actor | +$0F | 1 | Bit seven marks the end. | `83:8318`, `83:D3B7`, `83:EC22` |
| D = vehicle | +$0A | 1 | Mode flags. | `83:8321` |
| D = vehicle | +$2B | 1 | Contact bits. Mask four is floor. | `83:830C`, `83:8329` |
| D = vehicle | +$3B | 1 | High byte of newly pressed controls. | `83:8334` |
| Low WRAM | $0C23 | 1 | Rider pose selector. | `83:86EA` |
| Low WRAM | $0BAB | 1 | Player step. | `83:86ED` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:8119` | `D9 82` | `83` | `83:82D9` | `83:80E3` | Action $0A. Landing. |
| `83:D052` | `95 D3` | `83` | `83:D395` | `83:CFB6` | Action $16. Landing. |
| `83:E8D8` | `00 EC` | `83` | `83:EC00` | `83:E868` | Action $12. Landing. |
| `83:82FC` | `CD 88 80` | encoded | `80:88CD` | `83:82FB` | Queue CPU command $39. |
| `83:8302` | `EA 86` | `83` | `83:86EA` | `83:8301` | Publish rider selector and reset player step. |
| `83:8307` | `07 8F 84` | encoded | `84:8F07` | `83:8306` | Start group $4A selector four. |
| `83:830F` | `DF 86` | `83` | `83:86DF` | `83:830E` | Z clear on held Up and fresh Jump. |
| `83:8316` | `F1 86` | `83` | `83:86F1` | `83:8315` | Dismount wins even over an already finished pose. |
| `83:831F` | `F1 86` | `83` | `83:86F1` | `83:831E` | Return to idle. |
| `83:8332` | `F1 86` | `83` | `83:86F1` | `83:8331` | Unsupported on a later visit selects fall. |
| `83:833D` | `F1 86` | `83` | `83:86F1` | `83:833C` | Select action six. |
| `83:8340` | `35 87` | `83` | `83:8735` | `83:833F` | Read held left before right. Left clears facing without changing Z. |
| `83:8345` | `F6 86` | `83` | `83:86F6` | `83:8344` | Load horizontal speed from facing. |
| `83:8348` | `3E 82 82` | encoded | `82:823E` | `83:8347` | Apply signed 376 subpixels. |
| `83:834C` | `EA 8E 84` | encoded | `84:8EEA` | `83:834B` | Advance once, including the first landing call. |
| `83:D3B4` | `07 8F 84` | encoded | `84:8F07` | `83:D3B3` | Initialize group $52 selector four once. |
| `83:D3BE` | `F1 86` | `83` | `83:86F1` | `83:D3BD` | Commit action four. |
| `83:D3C1` | `EA 8E 84` | encoded | `84:8EEA` | `83:D3C0` | Advance selector four. A marker reached here waits for the next visit. |
| `83:EC1F` | `07 8F 84` | encoded | `84:8F07` | `83:EC1E` | Initialize group $52 selector four once. |
| `83:EC29` | `F1 86` | `83` | `83:86F1` | `83:EC28` | Commit action zero. |
| `83:EC2C` | `EA 8E 84` | encoded | `84:8EEA` | `83:EC2B` | Advance selector four. A marker reached here waits for the next visit. |
| `AF:A0DE` | `CE C2 AF` | encoded | `AF:C2CE` | `83:8306` | Group $4A. Each selector addresses a relative word from this base. |
| `AF:A0F6` | `00 C6 AF` | encoded | `AF:C600` | `83:D3B3` | Group $52. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:80E1

Vehicle at $0E18. M8/X8, DBR $86 and binary arithmetic. $83:8000 reaches this call after copying the rider inputs.

```asm
; Source    M   X   Instruction       Interpretation
83:80E1   8   8   LDX $02           ; Even action byte. X is a byte offset.
83:80E3   8   8   JSR ($810F,X)     ; Short call within this program bank.
```

### 83:CFB4

Actor $32 in x1-actor-scrap. M8/X8, DBR $86, binary mode and D at the passenger. Return to visibility, weapon contact, recoil, body checks and terrain.

```asm
; Source    M   X   Instruction       Interpretation
83:CFB4   8   8   LDX $02           ; Even action byte. X is a byte offset.
83:CFB6   8   8   JSR ($D03C,X)     ; Short call within this program bank.
```

### 83:E866

Stage 09 actor $67. M8/X8, DBR $86, binary mode and D at the actor. Return to the response pass in x1-shared-83cbb2.

```asm
; Source    M   X   Instruction       Interpretation
83:E866   8   8   LDX $02           ; Even action byte. X is a byte offset.
83:E868   8   8   JSR ($E8C6,X)     ; Short call within this program bank.
```

### 83:82D9

First visit gate in x1-shared-83cd41. The omitted prefix sets a 120-count value and calls the shake and landing-effect helpers.

```asm
; Source    M   X   Instruction       Interpretation
83:82D9   8   8   LDX $03           ; Nonzero latch skips all first-visit requests.
83:82DB   8   8   BNE $83:830E      ; Reenter at the exit chord.
```

### 83:82F9

Vehicle after both effect requests.

```asm
; Source    M   X   Instruction       Interpretation
83:82F9   8   8   LDA #$39
83:82FB   8   8   JSL $8088CD       ; Queue CPU command $39.
83:82FF   8   8   LDA #$04          ; Select rider pose four.
83:8301   8   8   JSR $86EA         ; Publish rider selector and reset player step.
83:8304   8   8   LDA #$04          ; Select vehicle pose four independently.
83:8306   8   8   JSL $848F07       ; Start group $4A selector four.
83:830A   8   8   LDA #$04
83:830C   8   8   TSB $2B           ; Set floor bit two before any landing test. TSB leaves the other bits alone.
83:830E   8   8   JSR $86DF         ; Z clear on held Up and fresh Jump.
83:8311   8   8   BEQ $83:8318      ; No chord. Check the pose end flag.
83:8313   8   8   LDA #$16
83:8315   8   8   JMP $86F1         ; Dismount wins even over an already finished pose.
```

### 83:8318

Vehicle pose gate reused from x1-shared-83871d.

```asm
; Source    M   X   Instruction       Interpretation
83:8318   8   8   LDA $0F           ; Load marker and derive N.
83:831A   8   8   BPL $83:8321      ; Nonnegative can still turn, attack or lose support.
83:831C   8   8   LDA #$02
83:831E   8   8   JMP $86F1         ; Return to idle.
```

### 83:8321

Secondary input gates in x1-shared-83871d.

```asm
; Source    M   X   Instruction       Interpretation
83:8321   8   8   LDA $0A
83:8323   8   8   BMI $83:834B      ; Negative mode suppresses active controls.
83:8325   8   8   BIT #$02
83:8327   8   8   BNE $83:834B      ; So does bit one.
83:8329   8   8   LDA $2B
83:832B   8   8   BIT #$04          ; Test current support.
83:832D   8   8   BNE $83:8334
83:832F   8   8   LDA #$18
83:8331   8   8   JMP $86F1         ; Unsupported on a later visit selects fall.
```

### 83:8334

Punch.

```asm
; Source    M   X   Instruction       Interpretation
83:8334   8   8   LDA $3B
83:8336   8   8   BIT #$40          ; Fresh shot bit.
83:8338   8   8   BEQ $83:833F
83:833A   8   8   LDA #$06
83:833C   8   8   JMP $86F1         ; Select action six.
```

### 83:833F

Movement and pose. No input still advances the pose.

```asm
; Source    M   X   Instruction       Interpretation
83:833F   8   8   JSR $8735         ; Read held left before right. Left clears facing without changing Z.
83:8342   8   8   BEQ $83:834B      ; Neither direction.
83:8344   8   8   JSR $86F6         ; Load horizontal speed from facing.
83:8347   8   8   JSL $82823E       ; Apply signed 376 subpixels.
83:834B   8   8   JSL $848EEA       ; Advance once, including the first landing call.
83:834F   8   8   RTS
```

### 83:86EA

Player writes are distinct from vehicle pose selection.

```asm
; Source    M   X   Instruction       Interpretation
83:86EA   8   8   STA $0C23         ; A = 4 on this path.
83:86ED   8   8   STZ $0BAB         ; Clear player substate.
83:86F0   8   8   RTS
```

### 83:D395

Intro actor $32. The intermediate first-visit shake, command $39 and effects are in x1-shared-83cd41.

```asm
; Source    M   X   Instruction       Interpretation
83:D395   8   8   LDX $03           ; Load latch.
83:D397   8   8   BNE $83:D3B7      ; Skip setup on repeat calls.
```

### 83:D3B1

Intro actor $32. Selector four and marker.

```asm
; Source    M   X   Instruction       Interpretation
83:D3B1   8   8   LDA #$04
83:D3B3   8   8   JSL $848F07       ; Initialize group $52 selector four once.
83:D3B7   8   8   LDA $0F           ; Read the current marker before advancing.
83:D3B9   8   8   BPL $83:D3C0      ; N clear keeps the same action.
83:D3BB   8   8   LDA #$04
83:D3BD   8   8   JMP $86F1         ; Commit action four.
```

### 83:D3C0

Intro actor $32. Still landing.

```asm
; Source    M   X   Instruction       Interpretation
83:D3C0   8   8   JSL $848EEA       ; Advance selector four. A marker reached here waits for the next visit.
83:D3C4   8   8   RTS
```

### 83:EC00

Fortress actor $67. The intermediate first-visit shake, command $39 and effects are in x1-shared-83cd41.

```asm
; Source    M   X   Instruction       Interpretation
83:EC00   8   8   LDX $03           ; Load latch.
83:EC02   8   8   BNE $83:EC22      ; Skip setup on repeat calls.
```

### 83:EC1C

Fortress actor $67. Selector four and marker.

```asm
; Source    M   X   Instruction       Interpretation
83:EC1C   8   8   LDA #$04
83:EC1E   8   8   JSL $848F07       ; Initialize group $52 selector four once.
83:EC22   8   8   LDA $0F           ; Read the current marker before advancing.
83:EC24   8   8   BPL $83:EC2B      ; N clear keeps the same action.
83:EC26   8   8   LDA #$00
83:EC28   8   8   JMP $86F1         ; Commit action zero.
```

### 83:EC2B

Fortress actor $67. Still landing.

```asm
; Source    M   X   Instruction       Interpretation
83:EC2B   8   8   JSL $848EEA       ; Advance selector four. A marker reached here waits for the next visit.
83:EC2F   8   8   RTS
```

### 83:86F1

Shared transition used by three different action tables. JMP here reuses the caller's short return address.

```asm
; Source    M   X   Instruction       Interpretation
83:86F1   8   8   STA $02           ; A is the new action, already doubled.
83:86F3   8   8   STZ $03           ; Reset the one-time latch or substate.
83:86F5   8   8   RTS               ; Return to the caller of the current action.
```

## Sources

- `docs/parity/native-code/x1/x1-ride-armor.md`
- `docs/parity/native-code/x1/x1-shared-83871d.md`
- `docs/parity/native-code/x1/x1-shared-83cd41.md`
- `docs/parity/native-code/x1/x1-actor-scrap.md`
- `docs/parity/native-code/x1/x1-actor-64.md`
- `XSharp.Objects.X1/RideArmorControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/RideArmorVile.cs`
- `tools/parity/test_x1_bank83_riders.py`

## Open questions

- Regression case. Enter each landing directly, use the full dispatchers, and compare delay, marker and image every visit. Despite different script addresses $AF:C34B and $AF:C673, all fifteen triples match. With no incoming floor, the vehicle sets it. A later cleared floor selects action $18. The Up and Jump chord plus shot selects $16. A lone shot selects $06 when enabled. Held right or left moves 376 subpixels in that direction on entry.
- RideArmorControl.Enter and the Land case force landed on entry, test exit before pose completion and check the shot before turning. IntroArmorCombat.Advance case 22 tests Ended before AdvanceShared. BaseEngine.AddRideArmorVile routes $67 to RideArmorVile, whose checked class declares no matching controller. Inspect the inherited scheduling and the actual stage encounter separately.
- The probes force these three action entries. They compare CPU requests and timing without proving an uninterrupted jump to each entry, concurrent dust updates or display timing. The vehicle has no terrain descriptor in the input fixture and the fortress case uses the original stage 09 foreground.
