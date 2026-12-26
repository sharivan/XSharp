# X1 — Force player action $3A and approach camera X plus 48

X1 USA v1.0, $84:A041 at headerless file offset $022041. The two Sigma calls force the player to action $3A, substep zero. A third call follows the filter reset at $84:A73F when the player has health left on stage $0C. The setter leaves position, velocity and the caller's direct page untouched. Following the player table resolves the meaning of $3A. Wait for support, choose a direction once, walk at 376/256 pixels per eligible update and hold facing right when integer X is within one pixel of scroll plus 48. Nothing in these five substeps releases the hold.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0BAA | 1 | Player action +$02. The ordinary dispatch uses it as a byte displacement. | `84:A043`, `81:829C`, `81:992A` |
| Low WRAM | $0BAB | 1 | Player substep +$03, reset to zero and advanced by the support and distance tests. | `84:A046`, `81:930E`, `81:9329`, `81:9336`, `81:9341`, `81:934B`, `81:9392` |
| Low WRAM | $0C16 | 1 | Forced-action companion at player +$6E. | `84:A049` |
| Low WRAM | $0BCF | 1 | Player HP. Only low seven bits participate in the stage-dependent call. | `84:A751` |
| Low WRAM | $1F3F | 1 | Nonzero while waiting for $26. | `88:C570` |
| Low WRAM | $1F7A | 1 | Stage number used by the third caller. | `84:A75C` |
| Low WRAM | $1E4D | 2 | Integer horizontal scroll, read at direction choice and on each tolerance check. | `81:935D`, `81:937C` |
| Actor direct page | +$33 | 1 | Sigma timer, restarted to 60 on the first path and 120 on the second. | `88:C42C`, `88:C438`, `88:C583` |
| Player D = $0BA8 | +$05 | 2 | Integer X above fraction +$04. | `81:935A`, `81:9379` |
| Player D = $0BA8 | +$1A | 2 | Signed horizontal speed, in units of 1/256 pixel. | `81:9942`, `81:9368`, `81:936E` |
| Player D = $0BA8 | +$1C | 2 | Signed upward speed. | `81:9947` |
| Player D = $0BA8 | +$1E | 1 | Gravity applied on unsupported substep two. | `81:994E` |
| Player D = $0BA8 | +$2F | 1 | Air request cleared on walk selection. | `81:934D` |
| Player D = $0BA8 | +$5E | 1 | Snapshot of the combined contacts. Bit 2 denotes support. | `81:9321`, `81:9339` |
| Player D = $0BA8 | +$69 | 1 | Facing. The hold writes $40 even after negative motion. | `81:936E`, `81:9374`, `81:939C` |
| Player D = $0BA8 | +$6F | 1 | Pose offset set independently of the companion at +$6E. | `81:931F` |
| DBR $86 | $BA5F..$BA63 | 5 | Action $3A initial VX, VY and gravity. The sixth byte of the stride is unused by this initializer. | `81:9937`, `81:9944`, `81:994B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:C443` | `41 A0 84` | encoded | `84:A041` | `88:C442` | Force action $3A. |
| `88:C57E` | `41 A0 84` | encoded | `84:A041` | `88:C57D` | Force action $3A. |
| `84:A76A` | `41 A0 84` | encoded | `84:A041` | `84:A769` | Force action $3A. |
| `88:C43F` | `AD 9F 84` | encoded | `84:9FAD` | `88:C43E` | Restore the saved action before the override. |
| `84:A759` | `AD 9F 84` | encoded | `84:9FAD` | `84:A758` | Restore the saved action before the override. |
| `88:C433` | `00 80 84` | encoded | `84:8000` | `88:C432` | First transition service. |
| `88:C57A` | `7F 88 80` | encoded | `80:887F` | `88:C579` | Explicit pair producer. |
| `84:A764` | `E6 9F 84` | encoded | `84:9FE6` | `84:A763` | Alternative action $1E. |
| `81:932E` | `07 8F 84` | encoded | `84:8F07` | `81:932D` | Air selector. |
| `81:9332` | `2A 99` | `81` | `81:992A` | `81:9331` | Action speed initialization. |
| `81:9345` | `74 81 82` | encoded | `82:8174` | `81:9344` | Air integration. |
| `81:9352` | `07 8F 84` | encoded | `84:8F07` | `81:9351` | Walk selector. |
| `81:9397` | `07 8F 84` | encoded | `84:8F07` | `81:9396` | Hold selector. |
| `81:93A0` | `3E 82 82` | encoded | `82:823E` | `81:939F` | X-only integration. |
| `81:93A4` | `EA 8E 84` | encoded | `84:8EEA` | `81:93A3` | Animation update. |
| `81:82DB` | `0E 93` | `81` | `81:930E` | `81:829E` | Player action $3A. |
| `81:9313` | `1D 93` | `81` | `81:931D` | `81:9310` | Substep 0. |
| `81:9315` | `39 93` | `81` | `81:9339` | `81:9310` | Substep 2. |
| `81:9317` | `49 93` | `81` | `81:9349` | `81:9310` | Substep 4. |
| `81:9319` | `77 93` | `81` | `81:9377` | `81:9310` | Substep 6. |
| `81:931B` | `A7 93` | `81` | `81:93A7` | `81:9310` | Substep 8. |
| `81:9938` | `B1 B9` | `86` | `86:B9B1` | `81:9937` | Base for VX before adding X = $AE. |
| `81:9945` | `B3 B9` | `86` | `86:B9B3` | `81:9944` | Base for VY before adding X = $AE. |
| `81:994C` | `B5 B9` | `86` | `86:B9B5` | `81:994B` | Base for gravity before adding X = $AE. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:C42C

First assigned call. M8/X8, D on Sigma and DBR in a low WRAM mirror, normally $86.

```asm
; Source    M   X   Instruction       Interpretation
88:C42C   8   8   DEC $33           ; Call only on expiry. An incoming zero decrements to $FF.
88:C42E   8   8   BNE $88:C446
88:C430   8   8   LDA #$01
88:C432   8   8   JSL $848000
88:C436   8   8   LDA #$3C
88:C438   8   8   STA $33           ; Start a 60-visit countdown on Sigma.
88:C43A   8   8   LDA #$06
88:C43C   8   8   STA $02           ; Advance the parent to step six.
88:C43E   8   8   JSL $849FAD       ; Restore the saved player action and clear its companion before overwriting both.
88:C442   8   8   JSL $84A041       ; Request $3A without waiting for player completion.
88:C446   8   8   RTL
```

### 88:C570

Second assigned call. The parent waits for actor $26 to release the handshake.

```asm
; Source    M   X   Instruction       Interpretation
88:C570   8   8   LDA $1F3F
88:C573   8   8   BNE $88:C58B      ; A nonzero $1F3F defers all the following writes.
88:C575   8   8   LDA #$F6
88:C577   8   8   LDY #$03
88:C579   8   8   JSL $80887F       ; Command $F6 with parameter three precedes the action change.
88:C57D   8   8   JSL $84A041       ; Request the same action again, even if it was already active.
88:C581   8   8   LDA #$78
88:C583   8   8   STA $33           ; Start 120 visits on the parent independently of the player movement.
88:C585   8   8   LDA #$08
88:C587   8   8   STA $01           ; Set parent phase eight and reset its own step.
88:C589   8   8   STZ $02
88:C58B   8   8   RTL
```

### 84:A751

Continuation immediately after the clears in x1-pool-f3cf-43. The stage decides which player state to force.

```asm
; Source    M   X   Instruction       Interpretation
84:A751   8   8   LDA $0BCF
84:A754   8   8   AND #$7F          ; Strip the high flag. No health skips both requests.
84:A756   8   8   BEQ $84:A76D
84:A758   8   8   JSL $849FAD       ; Restore the player first.
84:A75C   8   8   LDA $1F7A
84:A75F   8   8   CMP #$0C          ; Only stage $0C takes the $A769 branch.
84:A761   8   8   BEQ $84:A769
84:A763   8   8   JSL $849FE6       ; Other stages use action $1E instead.
84:A767   8   8   BRA $84:A76D
```

### 84:A769

Stage $0C branch.

```asm
; Source    M   X   Instruction       Interpretation
84:A769   8   8   JSL $84A041       ; The paths reconverge at $A76D.
```

### 84:A041

The helper requires M8 and makes three absolute byte writes. X width has no effect.

```asm
; Source    M   X   Instruction       Interpretation
84:A041   8   8   LDA #$3A          ; Set low A. No incoming register value or status test.
84:A043   8   8   STA $0BAA         ; Force the player action regardless of the actor in D.
84:A046   8   8   STZ $0BAB         ; Restart its substep even on repeated requests. STZ leaves flags alone.
84:A049   8   8   STA $0C16         ; Duplicate the forced action at player +$6E.
84:A04C   8   8   RTL               ; A low = $3A with N and Z clear. C, V, widths, hidden B, X, Y, D and DBR unchanged.
```

### 81:829C

Later player action dispatch with D = $0BA8, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02           ; Use the even action byte as a byte offset in the program bank.
81:829E   8   8   JMP ($82A1,X)     ; The word at $81:82DB selects $930E for $3A.
```

### 81:930E

Five substeps with no local index validation.

```asm
; Source    M   X   Instruction       Interpretation
81:930E   8   8   LDX $03           ; The setter supplies offset zero.
81:9310   8   8   JMP ($9313,X)     ; The words at $81:9313..$81:931C are indexed by the even substep.
```

### 81:931D

Substep zero. Check the floor snapshot left by player dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:931D   8   8   LDA #$22
81:931F   8   8   STA $6F           ; Store pose offset $22 on both paths.
81:9321   8   8   LDA $5E
81:9323   8   8   BIT #$04
81:9325   8   8   BNE $81:9334      ; Bit 2 set skips the airborne initialization.
81:9327   8   8   LDA #$02
81:9329   8   8   STA $03           ; Unsupported. Enter step two.
81:932B   8   8   LDA #$28
81:932D   8   8   JSL $848F07       ; Select animation $28.
81:9331   8   8   JMP $992A         ; Tail-call the common action speed initializer.
```

### 81:992A

Air initializer up to the last speed write, with DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
81:992A   8   8   LDA $02
81:992C   8   8   STA $0000
81:992F   8   8   ASL A
81:9930   8   8   CLC
81:9931   8   8   ADC $0000         ; $3A * 3 = $AE. Each successive even action advances six bytes.
81:9934   8   8   TAX
81:9935   8   8   REP #$20
81:9937  16   8   LDA $B9B1,X       ; $86:BA5F gives VX zero. Both facing paths keep it zero.
81:993A  16   8   BIT $68
81:993C  16   8   BVS $81:9942
81:993E  16   8   EOR #$FFFF
81:9941  16   8   INC A
81:9942  16   8   STA $1A
81:9944  16   8   LDA $B9B3,X       ; $86:BA61 gives upward VY zero.
81:9947  16   8   STA $1C
81:9949  16   8   SEP #$20
81:994B   8   8   LDA $B9B5,X       ; $86:BA63 supplies $40 gravity.
81:994E   8   8   STA $1E           ; Only +$1E is written here. The integration service also reads the existing +$1F.
```

### 81:9334

Initial support skips substep two.

```asm
; Source    M   X   Instruction       Interpretation
81:9334   8   8   LDA #$04
81:9336   8   8   STA $03           ; Defer direction choice to the next eligible visit.
81:9338   8   8   RTS
```

### 81:9339

Substep two, still checking support.

```asm
; Source    M   X   Instruction       Interpretation
81:9339   8   8   LDA $5E
81:933B   8   8   BIT #$04
81:933D   8   8   BEQ $81:9344      ; Move only on an unsupported visit.
81:933F   8   8   LDA #$04
81:9341   8   8   STA $03           ; On support enter step four and return without moving.
81:9343   8   8   RTS
```

### 81:9344

Unsupported continuation.

```asm
; Source    M   X   Instruction       Interpretation
81:9344   8   8   JSL $828174       ; Subtract the acceleration bytes from the velocity words and integrate both axes.
81:9348   8   8   RTS
```

### 81:9349

Substep four sets the walking vector once. Arithmetic is binary.

```asm
; Source    M   X   Instruction       Interpretation
81:9349   8   8   LDA #$06
81:934B   8   8   STA $03           ; Choose substep six without moving yet.
81:934D   8   8   STZ $2F           ; Clear the player's air request byte.
81:934F   8   8   LDA #$2B
81:9351   8   8   JSL $848F07       ; Select animation $2B.
81:9355   8   8   REP #$30
81:9357  16  16   LDX #$0178        ; Begin with positive $0178.
81:935A  16  16   LDA $05
81:935C  16  16   SEC
81:935D  16  16   SBC $1E4D         ; Subtract integer camera X modulo 65536.
81:9360  16  16   CMP #$0030
81:9363  16  16   BCC $81:9368      ; Unsigned relative values 0..47 keep the positive speed.
81:9365  16  16   LDX #$FE88        ; 48, larger values and wrapped negatives get -$0178.
81:9368  16  16   STX $1A           ; Latch the chosen word as horizontal velocity.
81:936A  16  16   SEP #$30
81:936C   8   8   LDA #$00
81:936E   8   8   BIT $1B           ; Test the speed sign in the high byte.
81:9370   8   8   BMI $81:9374
81:9372   8   8   LDA #$40
81:9374   8   8   STA $69           ; Facing byte $40 when moving right, otherwise zero.
81:9376   8   8   RTS
```

### 81:9377

Substep six recomputes the distance before every movement.

```asm
; Source    M   X   Instruction       Interpretation
81:9377   8   8   REP #$20
81:9379  16   8   LDA $05
81:937B  16   8   SEC
81:937C  16   8   SBC $1E4D         ; Subtract current camera X, even if it changed after substep four.
81:937F  16   8   SEC
81:9380  16   8   SBC #$0030        ; Subtract 48 with fresh carry. The sign comes from the wrapped word.
81:9383  16   8   BPL $81:9389
81:9385  16   8   EOR #$FFFF        ; Take two's complement for a negative difference.
81:9388  16   8   INC A
81:9389  16   8   CMP #$0002        ; Unsigned magnitude below two accepts relative integer X 47, 48 and 49.
81:938C  16   8   SEP #$20
81:938E   8   8   BCS $81:939F      ; A magnitude of exactly two still moves.
81:9390   8   8   LDA #$08
81:9392   8   8   STA $03           ; Hold on the next visit without clearing velocity or snapping the fraction.
81:9394   8   8   LDA #$22
81:9396   8   8   JSL $848F07       ; Select animation $22.
81:939A   8   8   LDA #$40
81:939C   8   8   STA $69           ; Always face right on acceptance.
81:939E   8   8   RTS
```

### 81:939F

Outside tolerance.

```asm
; Source    M   X   Instruction       Interpretation
81:939F   8   8   JSL $82823E       ; Integrate horizontal velocity including the fractional component.
81:93A3   8   8   JSL $848EEA       ; Advance the current animation after moving. No direction reevaluation here.
```

### 81:93A7

Shared return and substep eight.

```asm
; Source    M   X   Instruction       Interpretation
81:93A7   8   8   RTS               ; Dispatch to offset eight does no local work. It takes an external state change to leave this action.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-65.md`
- `docs/parity/native-code/x1/x1-actor-26.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-43.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `docs/parity/native-code/x1/x1-boss-door.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Velguarder/Velguarder.cs`
- `XSharp/Engine/Entities/Player.cs`
- `tools/parity/test_x1_shared_queue.py`

## Open questions

- Regression case. With $1F3F nonzero the second caller must leave the player unchanged. Clear it and reenter with support present. At relative X 49 the player chooses negative velocity, then holds facing right without moving. At 50 the first test moves left instead.
- JediSigma.OnDoorClosed uses WalkTo with a target 79 pixels left of Sigma. The documented placement X 128 gives 49 when camera X is zero. Player.ScriptedWalking uses the destination and a crossing test. Those choices do not establish the native camera-relative tolerance or the second request after the $26 handshake. The reviewed Velguarder class has an empty body.
- Measure player fraction, scroll, support and the release of the hold across both Sigma calls and the stage-dependent caller. The timing of the outer dispatch and the identity of every actor reaching the third caller remain open. This trace covers X1 only.
