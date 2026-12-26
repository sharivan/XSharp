# X3 — Ground ranged pose publishes the accumulator left by the water check

$03:97F4 (headerless file offset $0197F4). Action $1C runs after the request for the pair. Its first visit increments the low accumulator byte inherited from the outer dispatch, writes that byte to $1F1E and starts selector $10. The observed values differ for dry and submerged Frogs. The actor waits for a negative marker before returning to idle. The fixed vehicle uses D=$0CC8, DBR=$06, binary M8 X8. $03:93ED copies mapped held and edge words before the active controller indexes actions. Normal returns to $03:94ED leave the accumulator, indexes and arithmetic flags as scratch. The dispatcher then runs recoil and contact work.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle | +$02 | 2 | Raw action offset and step byte. $03:A272 sets the action and clears the step. | `03:94E8`, `03:97F4` |
| Vehicle | +$0F | 1 | Sign bit set ends the pose on the following visit. | `03:9807` |
| Vehicle | +$4B | 1 | Model byte. Model three can return from the wet path early. | `03:A29B`, `03:A7D9` |
| Vehicle | +$4C | 1 | Wet sample in bit zero. | `03:A7C1`, `03:A7D5` |
| WRAM | $1F1E | 1 | Frame-local byte cleared before the fixed slot. Meaning to later consumers remains open. | `00:D973`, `03:97FB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:9532` | `F4 97` | `03` | `03:97F4` | `03:94EA` | Ground shooting for models two and three. |
| `03:A2A9` | `F7 A2` | `03` | `03:A2F7` | `03:A2A8` | Read the weapon count. |
| `03:A2B4` | `01 A3` | `03` | `03:A301` | `03:A2B3` | Request the ranged pair before action $1C. |
| `03:94E1` | `BF A7` | `03` | `03:A7BF` | `03:94E0` | Water sample. |
| `03:94E6` | `D9 A7` | `03` | `03:A7D9` | `03:94E5` | Underwater model handling. |
| `03:A7CC` | `16 DF 02` | encoded | `02:DF16` | `03:A7CB` | Stage-dependent wet test. |
| `03:9801` | `67 A2` | `03` | `03:A267` | `03:9800` | Update the pilot selector unless +$3E is nonzero. |
| `03:9804` | `67 B9 04` | encoded | `04:B967` | `03:9803` | Install the selected vehicle script. |
| `03:980E` | `72 A2` | `03` | `03:A272` | `03:980D` | Change action and clear step. |
| `03:9811` | `4A B9 04` | encoded | `04:B94A` | `03:9810` | Advance the current vehicle script. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:94E8

Active mode in the fixed slot.

```asm
; Source    M   X   Instruction       Interpretation
03:94E8   8   8   LDX $02           ; The action byte is already a byte offset.
03:94EA   8   8   JSR ($9516,X)     ; Read the word from program bank $03. A tail transfer inside the selected action can use this same return address.
03:94ED   8   8   JSR $A554         ; Resume without rereading the action.
```

### 00:D96E

Outer clear.

```asm
; Source    M   X   Instruction       Interpretation
00:D96E   8   8   SEP #$20
00:D970   8   8   INC $09CC
00:D973   8   8   STZ $1F1E         ; Reset the byte before advancing the fixed slot. Later writers can change the same address.
00:D976   8   8   LDX $1F27
```

### 03:A29B

Earlier selection.

```asm
; Source    M   X   Instruction       Interpretation
03:A29B   8   8   LDA $4B
03:A29D   8   8   AND #$02          ; Bit one distinguishes the two ranged models.
03:A29F   8   8   BNE $03:A2A8
03:A2A1   8   8   LDA #$06
03:A2A3   8   8   STA $02           ; The other models go to action six.
03:A2A5   8   8   STZ $03
03:A2A7   8   8   RTS
```

### 03:A2A8

Earlier request.

```asm
; Source    M   X   Instruction       Interpretation
03:A2A8   8   8   JSR $A2F7
03:A2AB   8   8   BCS $03:A2A7      ; On carry set return without committing this action.
03:A2AD   8   8   LDA #$1C
03:A2AF   8   8   STA $02           ; Queue action $1C and clear its step.
03:A2B1   8   8   STZ $03
03:A2B3   8   8   JMP $A301         ; Request the pair now. The next visit enters the new action.
```

### 03:94DC

Preparation immediately before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:94DC   8   8   LDA $3E
03:94DE   8   8   BNE $03:9510      ; The traced, active route has +$3E zero.
03:94E0   8   8   JSR $A7BF
03:94E3   8   8   BCC $03:94E8      ; A dry result retains A=0 through the indexed call.
03:94E5   8   8   JSR $A7D9         ; The wet route can return a different accumulator.
```

### 03:A7BF

Wet bit and carry.

```asm
; Source    M   X   Instruction       Interpretation
03:A7BF   8   8   LDA #$01
03:A7C1   8   8   TRB $4C
03:A7C3   8   8   REP #$20
03:A7C5  16   8   LDA $08
03:A7C7  16   8   CLC
03:A7C8  16   8   ADC #$FFF0        ; Sample the actor Y coordinate minus sixteen.
03:A7CB  16   8   JSL $02DF16
03:A7CF  16   8   SEP #$20
03:A7D1   8   8   PHP               ; Save the result of the water test.
03:A7D2   8   8   ROL A             ; Isolate the previous carry as a byte in A.
03:A7D3   8   8   AND #$01
03:A7D5   8   8   TSB $4C           ; TSB preserves A while setting the wet bit.
03:A7D7   8   8   PLP               ; Restore the comparison flags, including carry.
```

### 03:A7D8

Sample return.

```asm
; Source    M   X   Instruction       Interpretation
03:A7D8   8   8   RTS               ; M8, A=0 or 1.
```

### 03:A7D9

Wet model test.

```asm
; Source    M   X   Instruction       Interpretation
03:A7D9   8   8   LDA $4B           ; Load the model, replacing the wet sample.
03:A7DB   8   8   CMP #$03
03:A7DD   8   8   BEQ $03:A821      ; Frog leaves with A=3. Other wet models have a longer path documented separately.
```

### 03:A821

Frog return.

```asm
; Source    M   X   Instruction       Interpretation
03:A821   8   8   RTS               ; No change to A.
```

### 03:97F4

Shooting action.

```asm
; Source    M   X   Instruction       Interpretation
03:97F4   8   8   LDX $03           ; The dispatcher read the action with LDX and this code reads the step with LDX too.
03:97F6   8   8   BNE $03:9807
03:97F8   8   8   INC $03           ; INC memory changes the step, leaving A untouched.
03:97FA   8   8   INC A             ; Increment A modulo 256, independent of carry.
03:97FB   8   8   STA $1F1E         ; Publish one on the traced dry route, four on the wet Frog route.
03:97FE   8   8   LDA #$10
03:9800   8   8   JSR $A267         ; Select the same pilot and vehicle pose.
03:9803   8   8   JSL $04B967
03:9807   8   8   LDA $0F           ; Inspect the existing marker before advancing the script.
03:9809   8   8   BPL $03:9810
03:980B   8   8   LDA #$02
03:980D   8   8   JMP $A272         ; A negative byte queues action two and clears step without a final advance.
```

### 03:9810

Pose update.

```asm
; Source    M   X   Instruction       Interpretation
03:9810   8   8   JSL $04B94A       ; Advance on each nonterminal dispatch including the setup visit.
03:9814   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-039683.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `docs/parity/native-code/x3/x3-shared-03a7bf.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-24.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-19.md`
- `XSharp/Engine/Entities/Weapons/X3RideArmorShotControl.cs`
- `XSharp.Tests/X3RideArmorShotTests.cs`

## Open questions

- Regression. test_x3_frog_motion.py boards a dry stage 7 and a wet stage 4 Frog. A single Shot on the first idle visit already creates weapon ID $24, subtypes one then zero, in $10D8 and $1118. On visit two the observed $06:1F1E write sequences are [0,1] and [0,4] respectively. Up plus Jump on visit four leaves the state unchanged. The marker becomes $80 on 18 and idle is selected on 19. The observed write values describe these two routes. Wet Hawk and other writers require separate tracing.
- XSharp. ChimeraRideArmor.FirePair followed by Shooting uses the same launch-before-pose ordering. UpdateVehicle exits that state at age 17 and handles it before the ordinary dismount check. This is consistent with these dispatch counts. The role of the transient native byte is unresolved and its differing values alone do not establish a visible discrepancy.
