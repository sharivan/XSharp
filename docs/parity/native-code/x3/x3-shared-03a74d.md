# X3 — Kangaroo charge advances before the water and action checks

$03:A74D (headerless file offset $01A74D). The X3 vehicle checks held Shot on each admitted call using three states. The first call with model one and Shot sets 60. The next sixty held calls reduce the counter, entering ready on call 61. A release clears the state. Recoil inhibition freezes the entire check, including release. This helper never reads the pilot, flood or destruction bits directly. Separate action handlers decide when to enter the drill. D=$0CC8, DBR=$06, M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle $0CC8 | +$0B | 1 | Bit one freezes every charge phase. | `03:A74D`, `03:A74F` |
| Vehicle $0CC8 | +$37 | 1 | Held Shot mask $40 in each phase. | `03:A764`, `03:A773`, `03:A785` |
| Vehicle $0CC8 | +$48 | 1 | Remaining eligible held calls. | `03:A770`, `03:A77C` |
| Vehicle $0CC8 | +$49 | 1 | Raw state zero, two or four. | `03:A753`, `03:A76C`, `03:A779`, `03:A782`, `03:A78B`, `03:96A2`, `03:9706`, `03:9EBF` |
| Vehicle $0CC8 | +$4B | 1 | Model one enables the initial transition. | `03:A75E`, `03:A760` |
| Vehicle $0CC8 | +$4C | 1 | Bit two gates the downstream action change independently of charge accumulation. | `03:969C`, `03:969E`, `03:9700`, `03:9702` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:A758` | `5E A7` | `03` | `03:A75E` | `03:A755` | Off. |
| `03:A75A` | `73 A7` | `03` | `03:A773` | `03:A755` | Charging. |
| `03:A75C` | `85 A7` | `03` | `03:A785` | `03:A755` | Ready. |
| `03:96AB` | `72 A2` | `03` | `03:A272` | `03:96AA` | Enter drill. |
| `03:970F` | `72 A2` | `03` | `03:A272` | `03:970E` | Enter drill. |
| `03:94D4` | `B2 A3` | `03` | `03:A3B2` | `03:94D3` | Tap. |
| `03:94D7` | `19 A4` | `03` | `03:A419` | `03:94D6` | Button. |
| `03:94DA` | `4D A7` | `03` | `03:A74D` | `03:94D9` | Charge. |
| `03:94E1` | `BF A7` | `03` | `03:A7BF` | `03:94E0` | Water sample. |
| `03:94E6` | `D9 A7` | `03` | `03:A7D9` | `03:94E5` | Water response. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:94D3

Order within the active controller.

```asm
; Source    M   X   Instruction       Interpretation
03:94D3   8   8   JSR $A3B2         ; Double tap, then Dash button.
03:94D6   8   8   JSR $A419
03:94D9   8   8   JSR $A74D         ; Charge precedes the destruction bypass, current water sample and action dispatch.
03:94DC   8   8   LDA $3E
03:94DE   8   8   BNE $03:9510
03:94E0   8   8   JSR $A7BF
03:94E3   8   8   BCC $03:94E8
03:94E5   8   8   JSR $A7D9
03:94E8   8   8   LDX $02
03:94EA   8   8   JSR ($9516,X)     ; The action can observe a newly ready charge immediately.
```

### 03:A74C

Inhibited return.

```asm
; Source    M   X   Instruction       Interpretation
03:A74C   8   8   RTS               ; The recoil branch shares the preceding effect helper’s RTS. A low=+$0B and Z clear.
```

### 03:A74D

Gate and index.

```asm
; Source    M   X   Instruction       Interpretation
03:A74D   8   8   LDA $0B
03:A74F   8   8   BIT #$02
03:A751   8   8   BNE $03:A74C      ; Bit one inhibits all transitions, including release.
03:A753   8   8   LDX $49
03:A755   8   8   JMP ($A758,X)     ; Three bank-local offsets. X is the incoming state at dispatch, with no bounds check.
```

### 03:A75E

Off.

```asm
; Source    M   X   Instruction       Interpretation
03:A75E   8   8   LDA $4B
03:A760   8   8   CMP #$01
03:A762   8   8   BNE $03:A772      ; Only model one starts. Already active phases do not repeat this model check.
03:A764   8   8   LDA $37
03:A766   8   8   BIT #$40          ; Shot is a held bit in the high byte.
03:A768   8   8   BEQ $03:A772
03:A76A   8   8   LDA #$02
03:A76C   8   8   STA $49
03:A76E   8   8   LDA #$3C
03:A770   8   8   STA $48           ; Store 60 with no decrement. N and Z clear from LDA.
03:A772   8   8   RTS
```

### 03:A773

Charging release.

```asm
; Source    M   X   Instruction       Interpretation
03:A773   8   8   LDA $37
03:A775   8   8   BIT #$40
03:A777   8   8   BNE $03:A77C
03:A779   8   8   STZ $49           ; Zero the phase. The stale remaining byte survives until a future start.
03:A77B   8   8   RTS
```

### 03:A77C

Charging hold.

```asm
; Source    M   X   Instruction       Interpretation
03:A77C   8   8   DEC $48           ; Pre-decrement. A zero input would wrap to $FF.
03:A77E   8   8   BNE $03:A784
03:A780   8   8   LDA #$04
03:A782   8   8   STA $49           ; Promote immediately on expiry. Held visit 61 returns A low=4 and N/Z clear.
03:A784   8   8   RTS
```

### 03:A785

Ready.

```asm
; Source    M   X   Instruction       Interpretation
03:A785   8   8   LDA $37
03:A787   8   8   BIT #$40
03:A789   8   8   BNE $03:A78D      ; Held stays ready indefinitely.
03:A78B   8   8   STZ $49
03:A78D   8   8   RTS               ; On the ready path Z reflects release from BIT. B, Y, V, widths, D and DBR preserved throughout. C depends on the model comparison only in the off phase.
```

### 03:969C

Idle acceptance.

```asm
; Source    M   X   Instruction       Interpretation
03:969C   8   8   LDA $4C
03:969E   8   8   BIT #$04
03:96A0   8   8   BNE $03:96AD      ; Flooded state skips the ready test.
03:96A2   8   8   LDA $49
03:96A4   8   8   CMP #$04
03:96A6   8   8   BNE $03:96AD      ; Only phase four requests action $1A.
03:96A8   8   8   LDA #$1A
03:96AA   8   8   JMP $A272         ; The common action setter also clears step.
```

### 03:9700

Walking acceptance.

```asm
; Source    M   X   Instruction       Interpretation
03:9700   8   8   LDA $4C
03:9702   8   8   BIT #$04
03:9704   8   8   BNE $03:9711      ; Flooded state skips the ready test.
03:9706   8   8   LDA $49
03:9708   8   8   CMP #$04
03:970A   8   8   BNE $03:9711      ; Only phase four requests action $1A.
03:970C   8   8   LDA #$1A
03:970E   8   8   JMP $A272         ; The common action setter also clears step.
```

### 03:9EBF

Drill release decision after the terrain and dash checks.

```asm
; Source    M   X   Instruction       Interpretation
03:9EBF   8   8   LDA $49
03:9EC1   8   8   BNE $03:9ED8      ; A nonzero charge phase continues without requesting release.
03:9EC3   8   8   LDA #$04
03:9EC5   8   8   STA $03           ; A cleared phase selects step four.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `tools/parity/native_notes/x3-shared-03a3b2.json`
- `docs/parity/native-code/x3/x3-pool-f7a8-22.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Kangaroo.cs`

## Open questions

- Regression. Count 61 admitted held visits including the initial one. Insert a blocked release, change the model during charging, hold in ready, then release. Drive the complete pre-action chain through idle and walking with the last charge tick, both dry and flooded.
- ChimeraRideArmor.ChargeStep saturates at 61. OnThink requires a rider, a dry model and no recoil before stepping. The native helper admits a held update with the flood bit already set and accepts a release while flooded. Compare where mapped input is filtered and whether charge persists across these gates.
- The input probes force mapped bits directly. They do not establish whether an unoccupied vehicle receives the same input in a normal recording.
