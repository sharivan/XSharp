# X1 — Arm Parts award, forced input and delayed action $40 release

X1 USA v1.0, $84:A038 at headerless file offset $022038. The stage-nine award path calls this player setter only when bit one of $1F99 is clear at the end of the actor's delay. Action $40 then replaces held input with +$8C before each player dispatch. Substate two sets bit six in +$8C after that input merge, not before it. Offset four services pending shot requests for 59 visits before releasing the scene. This connects the conditional reward in x1-actor-66 to x1-service-819588 and x1-shared-819fd7.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$03 | 1 | Actor phase $0E substate. | `88:D672`, `88:D792` |
| Actor direct page | +$34 | 1 | Actor's own 60-update countdown. | `88:D79E`, `88:D7B5` |
| Low WRAM | $1F99 | 1 | Equipment. Arm Parts bit one. | `88:D7B9`, `88:D7CE` |
| Low WRAM | $1F31 | 1 | Scene gate. Cleared immediately for prior ownership, otherwise by action $40. | `88:D7AD`, `88:D7C4`, `81:8FF6` |
| Low WRAM | $1F3B | 1 | Companion scene gate. | `88:D7AA`, `88:D7C7`, `81:8FF9` |
| Low WRAM | $0C38 | 2 | Arms slot occupancy and phase. | `88:D7D1`, `88:D7DA` |
| Low WRAM | $0C42 | 2 | Arms slot parameters cleared on grant. | `88:D7D4`, `88:D7D7` |
| Low WRAM | $0C48 | 1 | Arms family byte. | `88:D7DF`, `81:8FD4` |
| D = $0BA8 | +$02 | 2 | Action and substate. | `84:A03A`, `84:A03D`, `81:8154`, `81:829C`, `81:8FB4`, `81:8FC1`, `81:8FE4` |
| D = $0BA8 | +$30 | 1 | Protection input cleared on setup. | `81:8FC3` |
| D = $0BA8 | +$31 | 2 | Standard-family word. | `81:8FCC` |
| D = $0BA8 | +$37 | 1 | Held high byte. | `81:815A`, `81:815E` |
| D = $0BA8 | +$59 | 1 | Pending shot request. | `81:8FFF`, `81:9005` |
| D = $0BA8 | +$6E | 1 | Cleared by direct release or action setup. | `84:A004`, `81:8FC5` |
| D = $0BA8 | +$8B | 1 | Countdown. 200 then 60. | `81:8FD2`, `81:8FDE`, `81:8FE8`, `81:8FF2` |
| D = $0BA8 | +$8C | 1 | Held override. Bit six added by offset two. | `81:815C`, `81:8FEA`, `81:8FEF` |
| Group $00 at $AF:A210 | +$0044 | 2 | Selector $22. Add the word to the group base for $AF:A378. Initial duration 80, marker $00 and image $00. | `81:8FD9` |
| Group $18 at $AF:A210 | +$0044 | 2 | Selector $22. Add the word to the group base for $AF:A378. Initial duration 80, marker $00 and image $00. | `81:8FD9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82E1` | `B4 8F` | `81` | `81:8FB4` | `81:829E` | Player action $40. |
| `81:8FB9` | `BF 8F` | `81` | `81:8FBF` | `81:8FB6` | Offset $00. Initialize. |
| `81:8FBB` | `DE 8F` | `81` | `81:8FDE` | `81:8FB6` | Offset $02. Force Shot. |
| `81:8FBD` | `F2 8F` | `81` | `81:8FF2` | `81:8FB6` | Offset $04. Release and service pending requests. |
| `88:D681` | `8C D7` | `88` | `88:D78C` | `88:D674` | Offset ten. |
| `88:D683` | `B5 D7` | `88` | `88:D7B5` | `88:D674` | Offset twelve. |
| `88:D799` | `7F 88 80` | encoded | `80:887F` | `88:D798` | Command $F6 with Y three. |
| `88:D7A1` | `27 D8` | `88` | `88:D827` | `88:D7A0` | Attempt an auxiliary $42 effect. Failure does not cancel the timer. |
| `88:D7B1` | `EA 8E 84` | encoded | `84:8EEA` | `88:D7B0` | Pose advance. |
| `88:D7C1` | `FE 9F 84` | encoded | `84:9FFE` | `88:D7C0` | Already owned. Clear the action, its substate and player +$6E. |
| `88:D7E3` | `38 A0 84` | encoded | `84:A038` | `88:D7E2` | Request action $40. Keep both scene bytes for the player handler to release. |
| `88:D7ED` | `A2 87 80` | encoded | `80:87A2` | `88:D7EC` | Command $1A. |
| `88:D7F5` | `7F 88 80` | encoded | `80:887F` | `88:D7F4` | Command $F5 with inherited Y. |
| `81:8FD5` | `88 95` | `81` | `81:9588` | `81:8FD4` | Choose group zero or $18 using helmet bit zero and reset three armor record phases. |
| `81:8FDA` | `07 8F 84` | encoded | `84:8F07` | `81:8FD9` | Start selector $22. |
| `81:8FFD` | `CC 95` | `81` | `81:95CC` | `81:8FFC` | Request idle without firing or ticking on the final visit. |
| `81:9006` | `2B 94` | `81` | `81:942B` | `81:9005` | Use base zero. A failed quota check still clears +$59. |
| `81:900B` | `60 95` | `81` | `81:9560` | `81:900A` | Tick or resume selector $22 according to +$50. |
| `AF:A000` | `10 A2 AF` | encoded | `AF:A210` | `81:8FD9` | Group $00. Each selector addresses a relative word from this base. |
| `AF:A048` | `10 A2 AF` | encoded | `AF:A210` | `81:8FD9` | Group $18. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:D672

Actor $66 phase $0E, DBR $86, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
88:D672   8   8   LDX $03
88:D674   8   8   JMP ($D677,X)     ; Substate dispatcher.
```

### 88:D78C

Offset ten in x1-actor-66.

```asm
; Source    M   X   Instruction       Interpretation
88:D78C   8   8   LDA $0F
88:D78E   8   8   BPL $88:D7A3      ; Negative marker admits the countdown.
88:D790   8   8   LDA #$0C
88:D792   8   8   STA $03           ; Advance to offset twelve.
88:D794   8   8   LDY #$03
88:D796   8   8   LDA #$F6
88:D798   8   8   JSL $80887F       ; Command $F6 with Y three.
88:D79C   8   8   LDA #$3C
88:D79E   8   8   STA $34           ; Seed 60 before allocation.
88:D7A0   8   8   JMP $D827         ; Attempt an auxiliary $42 effect. Failure does not cancel the timer.
```

### 88:D7A3

Nonterminal.

```asm
; Source    M   X   Instruction       Interpretation
88:D7A3   8   8   LDA $1F2C
88:D7A6   8   8   BMI $88:D7B4      ; Stall while negative.
88:D7A8   8   8   LDA #$01
88:D7AA   8   8   STA $1F3B
88:D7AD   8   8   STA $1F31         ; Write one to both scene bytes before ticking.
88:D7B0   8   8   JSL $848EEA
88:D7B4   8   8   RTS
```

### 88:D7B5

Offset twelve. Recheck ownership on expiry.

```asm
; Source    M   X   Instruction       Interpretation
88:D7B5   8   8   DEC $34           ; Predecrement.
88:D7B7   8   8   BNE $88:D802
88:D7B9   8   8   LDA $1F99
88:D7BC   8   8   BIT #$02          ; Arm Parts bit.
88:D7BE   8   8   BEQ $88:D7CC
88:D7C0   8   8   JSL $849FFE       ; Already owned. Clear the action, its substate and player +$6E.
88:D7C4   8   8   STZ $1F31         ; Release both scene bytes now.
88:D7C7   8   8   STZ $1F3B
88:D7CA   8   8   BRA $88:D7E6
```

### 88:D7CC

Grant and common finish.

```asm
; Source    M   X   Instruction       Interpretation
88:D7CC   8   8   LDA #$02
88:D7CE   8   8   TSB $1F99         ; Set ownership without changing other equipment bits.
88:D7D1   8   8   INC $0C38         ; Increment the arms slot active byte. No saturation.
88:D7D4   8   8   STZ $0C42
88:D7D7   8   8   STZ $0C43
88:D7DA   8   8   STZ $0C39         ; Clear the phase and two slot parameters.
88:D7DD   8   8   LDA #$5D
88:D7DF   8   8   STA $0C48         ; Standard family.
88:D7E2   8   8   JSL $84A038       ; Request action $40. Keep both scene bytes for the player handler to release.
88:D7E6   8   8   LDA #$04
88:D7E8   8   8   STA $01           ; Retire actor.
88:D7EA   8   8   LDA #$1A
88:D7EC   8   8   JSL $8087A2       ; Command $1A.
88:D7F0   8   8   LDA #$03
88:D7F2   8   8   LDA #$F5          ; Overwrite A=$03 without loading Y.
88:D7F4   8   8   JSL $80887F       ; Command $F5 with inherited Y.
88:D7F8   8   8   LDA #$03
88:D7FA   8   8   STA $1F7D         ; Encounter three.
88:D7FD   8   8   LDA #$02
88:D7FF   8   8   STA $1F81         ; Checkpoint two.
88:D802   8   8   RTS
```

### 84:9FFE

Alternate release.

```asm
; Source    M   X   Instruction       Interpretation
84:9FFE   8   8   STZ $0BAA         ; Clear action.
84:A001   8   8   STZ $0BAB
84:A004   8   8   STZ $0C16         ; Also clear player +$6E.
84:A007   8   8   RTL
```

### 84:A038

Request action $40 by long call. M8/X8 with actor D and DBR $86. PBR changes for this call, D and DBR do not.

```asm
; Source    M   X   Instruction       Interpretation
84:A038   8   8   LDA #$40          ; A low = $40. N and Z clear. C, V, hidden B and both indices are unchanged on RTL.
84:A03A   8   8   STA $0BAA         ; Absolute player action.
84:A03D   8   8   STZ $0BAB         ; Clear substate. Leave player +$6E unchanged.
84:A040   8   8   RTL
```

### 81:8154

Input merge from x1-shared-819fd7 with player D=$0BA8.

```asm
; Source    M   X   Instruction       Interpretation
81:8154   8   8   LDA $02
81:8156   8   8   CMP #$40
81:8158   8   8   BNE $81:815C
81:815A   8   8   STZ $37           ; Discard the normal held high byte only for $40.
81:815C   8   8   LDA $8C
81:815E   8   8   TSB $37           ; OR the previous forced byte into held input.
```

### 81:829C

Player D=$0BA8 after common preparation. M8/X8, DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02
81:829E   8   8   JMP ($82A1,X)     ; Even byte offset in the player action table.
```

### 81:8FB4

Player substate dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
81:8FB4   8   8   LDX $03
81:8FB6   8   8   JMP ($8FB9,X)     ; Byte offset in program bank $81.
```

### 81:8FBF

Player visit one.

```asm
; Source    M   X   Instruction       Interpretation
81:8FBF   8   8   LDA #$02
81:8FC1   8   8   STA $03           ; Select offset two.
81:8FC3   8   8   STZ $30
81:8FC5   8   8   STZ $6E           ; Clear +$6E after +$30. +$8C is untouched here.
81:8FC7   8   8   REP #$20
81:8FC9  16   8   LDA #$A597
81:8FCC  16   8   STA $31           ; Standard family word $A597.
81:8FCE  16   8   SEP #$20
81:8FD0   8   8   LDA #$C8
81:8FD2   8   8   STA $8B           ; 200 subsequent visits at offset two.
81:8FD4   8   8   JSR $9588         ; Choose group zero or $18 using helmet bit zero and reset three armor record phases.
81:8FD7   8   8   LDA #$22
81:8FD9   8   8   JSL $848F07       ; Start selector $22.
81:8FDD   8   8   RTS
```

### 81:8FDE

Player visits 2 through 201.

```asm
; Source    M   X   Instruction       Interpretation
81:8FDE   8   8   DEC $8B           ; Predecrement. The nonzero route has no pose tick.
81:8FE0   8   8   BNE $81:8FED
81:8FE2   8   8   LDA #$04
81:8FE4   8   8   STA $03           ; Select offset four.
81:8FE6   8   8   LDA #$3C
81:8FE8   8   8   STA $8B           ; Delay 60.
81:8FEA   8   8   STZ $8C           ; Clear the entire forced input byte on visit 201, after the merge.
81:8FEC   8   8   RTS
```

### 81:8FED

Pending.

```asm
; Source    M   X   Instruction       Interpretation
81:8FED   8   8   LDA #$40
81:8FEF   8   8   TSB $8C           ; OR in Shot bit six. No immediate second input merge.
81:8FF1   8   8   RTS
```

### 81:8FF2

Player visits 202 through 261.

```asm
; Source    M   X   Instruction       Interpretation
81:8FF2   8   8   DEC $8B           ; Decrement before considering the pending shot.
81:8FF4   8   8   BNE $81:8FFF
81:8FF6   8   8   STZ $1F31         ; Release both scene bytes.
81:8FF9   8   8   STZ $1F3B
81:8FFC   8   8   JMP $95CC         ; Request idle without firing or ticking on the final visit.
```

### 81:8FFF

Nonterminal offset four.

```asm
; Source    M   X   Instruction       Interpretation
81:8FFF   8   8   LDA $59           ; Only a nonzero pending request calls the direct-pose helper.
81:9001   8   8   BEQ $81:9008
81:9003   8   8   LDA #$00
81:9005   8   8   JSR $942B         ; Use base zero. A failed quota check still clears +$59.
81:9008   8   8   LDA #$22
81:900A   8   8   JMP $9560         ; Tick or resume selector $22 according to +$50.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-66.md`
- `docs/parity/native-code/x1/x1-service-819588.md`
- `docs/parity/native-code/x1/x1-shared-819fd7.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-service-81942b.md`
- `docs/parity/native-code/x1/x1-service-819536.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-shared-8087a2.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/Vile.cs`
- `XSharp/Engine/Players/X1ArmorCapsuleAcquisitionControl.cs`
- `tools/parity/test_x1_bank03.py`

## Open questions

- Regression case. Toggle ownership after arming but before the actor's final countdown visit. An existing arm skips $40 and clears both scene bytes immediately. On a grant with +$8C initially zero, held Shot appears at the input merge on player visits 3 through 201 inclusive. Visit 202 sees zero again. A request denied on 260 is consumed, but a new one on 261 survives the idle transition.
- BaseEngine.AddVile forwards the position without the subtype, and Vile.cs supplies no local grant controller. The acquisition and walkout timers in X1ArmorCapsuleAcquisitionControl describe ordinary capsules. They do not describe this action's 200-visit override followed by a 60-visit release.
- The probes separate input merge and action dispatch and inject pending requests. Record the full charge path with its admission gates, initial +$8C and the real interleaving of actor and player updates before predicting a projectile or exact transition frame. No X2 or X3 reward timing is asserted.
