# X2 — Morph Moth cocoon angle step and sign-crossing clock

Entry `$03:B4AC` at file offset `$01B4AC` in the unheadered image. The $03:AC17 dispatcher selects acceleration and swing with byte offsets two and four. D names the cocoon, DBR=$06 and arithmetic is binary. $03:B4AC saves the entire high angle byte, then adjusts signed angular speed by +16 below $8000 or -16 at and above $8000. It adds the updated speed to the angle modulo 65536. Acceleration examines the new sign crossing immediately and increases the speed magnitude by 128. Swing examines the preceding crossing before the next step. An expired swing count announces coast but still steps the angle and offers a scrap allocation on that visit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Cocoon at D | +$03 | 1 | Even offset selecting initialization, acceleration, swing and coast. | `03:AC17`, `03:AC4B`, `03:AC5E`, `03:AC80` |
| Cocoon at D | +$34 | 1 | Next coast wait, one through 32. | `03:AC7C` |
| Cocoon at D | +$36 | 1 | Remaining sign crossings. Different branches count at different points in the step. | `03:AC40`, `03:AC4E`, `03:AC5A`, `03:AC71`, `03:B4F5` |
| Cocoon at D | +$38 | 2 | Wrapping signed angular speed word. | `03:AC28`, `03:B4BD`, `03:B4C5`, `03:B4CB`, `03:B4F1` |
| Cocoon at D | +$3A | 2 | Second angle word initialized in parallel. No later use in the step. | `03:AC30` |
| Cocoon at D | +$3D | 1 | High byte of the pre-step angle, used to detect sign changes. | `03:AC34`, `03:AC42`, `03:AC6D`, `03:B4B1`, `03:B4D9` |
| Low WRAM | $1F53 | 2 | Current angle. The high byte at $1F54 supplies the side. | `03:AC2D`, `03:AC6A`, `03:B4AE`, `03:B4B5`, `03:B4CE`, `03:B4D1`, `03:B4DB` |
| Low WRAM | $0000 | 2 | Temporary signed Y displacement supplied to the scrap launcher. | `03:AC8A`, `03:AC8F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:AC1C` | `26 AC` | `03` | `03:AC26` | `03:AC19` | Initialize the swing. |
| `03:AC1E` | `4E AC` | `03` | `03:AC4E` | `03:AC19` | Accelerate for seven crossings. |
| `03:AC20` | `6A AC` | `03` | `03:AC6A` | `03:AC19` | Count the remaining crossings. |
| `03:AC22` | `95 AC` | `03` | `03:AC95` | `03:AC19` | Continue on the coast timer. |
| `03:AC24` | `BE AC` | `03` | `03:ACBE` | `03:AC19` | Follow the later drop path. |
| `03:AC47` | `50 B6` | `03` | `03:B650` | `03:AC46` | Select base script zero through the existing suppression gate. |
| `03:AC53` | `42 CB 08` | encoded | `08:CB42` | `03:AC52` | Draw once on the visit after the last decrement. |
| `03:AC62` | `AC B4` | `03` | `03:B4AC` | `03:AC61` | Step angle first, retaining the old high byte. |
| `03:AC65` | `D7 B4` | `03` | `03:B4D7` | `03:AC64` | Apply a speed increase on this same crossing. |
| `03:AC68` | `09 B3` | `03` | `03:B309` | `03:AC67` | Tail-call the existing link anchor update. |
| `03:AC76` | `42 CB 08` | encoded | `08:CB42` | `03:AC75` | Draw the next wait on the last crossing. |
| `03:AC83` | `AC B4` | `03` | `03:B4AC` | `03:AC82` | Perform one more angle step even on this transition. |
| `03:AC90` | `D1 B2` | `03` | `03:B2D1` | `03:AC8F` | Try the clock-gated loose scrap before refreshing the body position. |
| `03:AC93` | `09 B3` | `03` | `03:B309` | `03:AC92` | Tail-call the anchor update. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:AC17

Cocoon substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:AC17   8   8   LDX $03           ; Use the current byte offset.
03:AC19   8   8   JMP ($AC1C,X)     ; Jump through the program-bank table.
```

### 03:AC26

Arm seven accelerating crossings.

```asm
; Source    M   X   Instruction       Interpretation
03:AC26   8   8   REP #$20
03:AC28  16   8   STZ $38           ; Initial signed speed is zero.
03:AC2A  16   8   LDA #$8000
03:AC2D  16   8   STA $1F53         ; Initialize both angle words to $8000.
03:AC30  16   8   STA $3A
03:AC32  16   8   SEP #$20
03:AC34   8   8   STZ $3D
03:AC36   8   8   STZ $37
03:AC38   8   8   LDA #$40
03:AC3A   8   8   TRB $11           ; Clear bit six of both attribute copies.
03:AC3C   8   8   TRB $33
03:AC3E   8   8   LDA #$07
03:AC40   8   8   STA $36           ; Seven crossings remain.
03:AC42   8   8   STZ $3D
03:AC44   8   8   LDA #$00
03:AC46   8   8   JSR $B650         ; Select base script zero through the existing suppression gate.
03:AC49   8   8   LDA #$02
03:AC4B   8   8   STA $03           ; Advance to offset two.
03:AC4D   8   8   RTS
```

### 03:AC4E

Zero count at the start of an acceleration visit.

```asm
; Source    M   X   Instruction       Interpretation
03:AC4E   8   8   LDA $36
03:AC50   8   8   BNE $03:AC61      ; A nonzero count still permits the angle step.
03:AC52   8   8   JSL $08CB42       ; Draw once on the visit after the last decrement.
03:AC56   8   8   AND #$03
03:AC58   8   8   INC A
03:AC59   8   8   INC A
03:AC5A   8   8   STA $36           ; Store two plus the low two bits.
03:AC5C   8   8   LDA #$04
03:AC5E   8   8   STA $03           ; Select the swing offset four.
03:AC60   8   8   RTS               ; No angle step or anchor update here.
```

### 03:AC61

Active acceleration order.

```asm
; Source    M   X   Instruction       Interpretation
03:AC61   8   8   JSR $B4AC         ; Step angle first, retaining the old high byte.
03:AC64   8   8   JSR $B4D7         ; Apply a speed increase on this same crossing.
03:AC67   8   8   JMP $B309         ; Tail-call the existing link anchor update.
```

### 03:AC6A

Swing checks the earlier sign before taking the next step.

```asm
; Source    M   X   Instruction       Interpretation
03:AC6A   8   8   LDA $1F54
03:AC6D   8   8   EOR $3D           ; XOR with the previously saved high byte.
03:AC6F   8   8   BPL $03:AC82      ; Only a sign change decrements the remaining count.
03:AC71   8   8   DEC $36
03:AC73   8   8   BNE $03:AC82      ; Continue the step without a draw while counts remain.
03:AC75   8   8   JSL $08CB42       ; Draw the next wait on the last crossing.
03:AC79   8   8   AND #$1F
03:AC7B   8   8   INC A
03:AC7C   8   8   STA $34           ; Store one through 32.
03:AC7E   8   8   LDA #$06
03:AC80   8   8   STA $03           ; Advance to six without returning early.
03:AC82   8   8   JSR $B4AC         ; Perform one more angle step even on this transition.
03:AC85   8   8   REP #$20
03:AC87  16   8   LDA #$FFF4
03:AC8A  16   8   STA $0000         ; Use signed Y displacement minus twelve.
03:AC8D  16   8   SEP #$20
03:AC8F   8   8   JSR $B2D1         ; Try the clock-gated loose scrap before refreshing the body position.
03:AC92   8   8   JMP $B309         ; Tail-call the anchor update.
```

### 03:B4AC

Save the old side and decelerate the upper half of the angle word.

```asm
; Source    M   X   Instruction       Interpretation
03:B4AC   8   8   SEP #$20
03:B4AE   8   8   LDA $1F54         ; Capture the complete high byte before any write.
03:B4B1   8   8   STA $3D
03:B4B3   8   8   REP #$20
03:B4B5  16   8   LDA $1F53         ; Use the entire angle word, independent of incoming carry.
03:B4B8  16   8   CMP #$8000
03:B4BB  16   8   BCC $03:B4C5      ; Unsigned below $8000 adds sixteen.
03:B4BD  16   8   LDA $38
03:B4BF  16   8   SEC
03:B4C0  16   8   SBC #$0010        ; At equality or above subtract sixteen without borrow.
03:B4C3  16   8   BRA $03:B4CB      ; Join at the speed write.
```

### 03:B4C5

Lower half and common integration.

```asm
; Source    M   X   Instruction       Interpretation
03:B4C5  16   8   LDA $38
03:B4C7  16   8   CLC
03:B4C8  16   8   ADC #$0010        ; Add sixteen to the speed word.
03:B4CB  16   8   STA $38           ; Commit the adjusted speed before applying it.
03:B4CD  16   8   CLC               ; Discard any carry from the adjustment.
03:B4CE  16   8   ADC $1F53
03:B4D1  16   8   STA $1F53         ; Store the angle modulo 65536.
03:B4D4  16   8   SEP #$20
03:B4D6   8   8   RTS               ; Return byte A with N, Z, C and V from the final word ADC. D and indexes are unchanged.
```

### 03:B4D7

Immediate crossing test in acceleration.

```asm
; Source    M   X   Instruction       Interpretation
03:B4D7   8   8   SEP #$20
03:B4D9   8   8   LDA $3D
03:B4DB   8   8   EOR $1F54         ; Only the sign of the XOR matters.
03:B4DE   8   8   BMI $03:B4E1
03:B4E0   8   8   RTS               ; No crossing leaves speed and count as they were.
```

### 03:B4E1

Increase nonnegative speed.

```asm
; Source    M   X   Instruction       Interpretation
03:B4E1   8   8   REP #$20
03:B4E3  16   8   LDA $38
03:B4E5  16   8   BMI $03:B4ED      ; Negative speeds take the subtraction branch.
03:B4E7  16   8   CLC
03:B4E8  16   8   ADC #$0080        ; Zero takes the positive increase, with word wrap.
03:B4EB  16   8   BRA $03:B4F1
```

### 03:B4ED

Increase negative magnitude and consume a crossing.

```asm
; Source    M   X   Instruction       Interpretation
03:B4ED  16   8   SEC
03:B4EE  16   8   SBC #$0080        ; Subtract 128 without saturation.
03:B4F1  16   8   STA $38           ; No additional angle integration occurs here.
03:B4F3  16   8   SEP #$20
03:B4F5   8   8   DEC $36           ; Only this path decrements the accelerating count. N and Z describe the byte result.
03:B4F7   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-morph-moth.md`
- `docs/parity/native-code/x2/x2-pool-fa37-22.md`
- `docs/parity/native-code/x2/x2-shared-03b650.md`
- `docs/parity/native-code/x2/x2-pool-f653-2d.md`
- `XSharp.Bosses.X2/Controllers/MorphMothControl.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothThread.cs`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- MorphMothControl.Swing and Crossed use the same prior side and updated speed. The two branches of Cocoon use the same ordering of the crossing test relative to Swing. The managed Count and Timer transitions agree for the bounded sequence. Link positions, absolute frame timing and hardware geometry are separate checks.
- Starting at angle $8000 and zero speed, accelerating handler visits 1, 19, 53, 103, 169, 251 and 349 trigger the seven increases. After the last one the signed speed is -912. Visit 350 consumes one draw for two through five crossings and does not advance the angle. These are visits to this substate, independent of interruptions or scheduling.
- Probe zero, both signed word extremes and angle wrap. In swing, consume an earlier crossing on entry with one count left and test both one and 32 as the next delay. The selected phase becomes six immediately, yet a successful fourth-clock scrap allocation still writes old body Y minus twelve before the anchor update.
