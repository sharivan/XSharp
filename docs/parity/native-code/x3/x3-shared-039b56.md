# X3 — Ride Armor dash exit, 65th movement and end-script controls

$03:9B56 (headerless file offset $019B56). Action $0E moves before decrementing its timer. A negative result selects action $10 on that same visit. The end action at $03:9BD4 (file $019BD4) handles Jump and walking differently from occupied landing. The fixed vehicle uses D=$0CC8, DBR=$06, binary M8 X8. $03:93ED copies mapped held and edge words before the active controller indexes actions. Normal returns to $03:94ED leave the accumulator, indexes and arithmetic flags as scratch. The dispatcher then runs recoil and contact work.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle | +$02 | 2 | Raw action offset and step byte. $03:A272 sets the action and clears the step. | `03:94E8`, `03:9B56` |
| Vehicle | +$0B | 1 | Inhibition bit one. Bit three selects button dash inside $03:A60D. | `03:9B80`, `03:9BF5`, `03:9BBD` |
| Vehicle | +$0F | 1 | End script marker, sign bit ends the action. | `03:9C01` |
| Vehicle | +$1A | 2 | Signed horizontal velocity. | `03:A79D` |
| Vehicle | +$2B | 2 | Contacts. Bits zero and one indicate sides, bit two support. | `03:9BAC`, `03:9BAE`, `03:9BB9` |
| Vehicle | +$34 | 2 | Unsigned magnitude, $0400 during dash and $0130 at end. | `03:A793`, `03:9BDC`, `03:9BE0` |
| Vehicle | +$3B | 1 | High edge byte. Jump mask $80, Shot $40. | `03:9B8C`, `03:9C0A` |
| Vehicle | +$4C | 1 | Flood mask four, shot interlock mask $40, dash jump mask $80. | `03:9B86`, `03:9B94`, `03:9B99`, `03:9BFB` |
| Vehicle | +$4F | 1 | Count before the signed end check. | `03:A7A9`, `03:9BCB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:9524` | `56 9B` | `03` | `03:9B56` | `03:94EA` | Dash. |
| `03:9526` | `D4 9B` | `03` | `03:9BD4` | `03:94EA` | Dash end. |
| `03:9B61` | `15 98` | `03` | `03:9815` | `03:9B60` | Frog branch. |
| `03:9B68` | `8E A7` | `03` | `03:A78E` | `03:9B67` | Magnitude, count and command. |
| `03:9B6D` | `67 A2` | `03` | `03:A267` | `03:9B6C` | Update the pilot selector unless +$3E is nonzero. |
| `03:9B70` | `67 B9 04` | encoded | `04:B967` | `03:9B6F` | Install the selected vehicle script. |
| `03:9B74` | `1B A7` | `03` | `03:A71B` | `03:9B73` | Clock-gated dust request. |
| `03:9B77` | `5C A2` | `03` | `03:A25C` | `03:9B76` | Dismount predicate, Z clear on the chord. |
| `03:9B7E` | `72 A2` | `03` | `03:A272` | `03:9B7D` | Change action and clear step. |
| `03:9B97` | `89 A2` | `03` | `03:A289` | `03:9B96` | Select jumping by model. |
| `03:9B9E` | `4B 9B` | `03` | `03:9B4B` | `03:9B9D` | Clear the interlock on a negative marker. |
| `03:9BA7` | `D7 A2` | `03` | `03:A2D7` | `03:9BA6` | Dash attack and carry result. |
| `03:9BB7` | `72 A2` | `03` | `03:A272` | `03:9BB6` | Change action and clear step. |
| `03:9BBE` | `0D A6` | `03` | `03:A60D` | `03:9BBD` | Continue predicate. |
| `03:9BC5` | `72 A2` | `03` | `03:A272` | `03:9BC4` | Change action and clear step. |
| `03:9BC8` | `F3 D7 02` | encoded | `02:D7F3` | `03:9BC7` | Horizontal integration only. |
| `03:9BD0` | `4A B9 04` | encoded | `04:B94A` | `03:9BCF` | Advance the current vehicle script. |
| `03:9BE5` | `67 A2` | `03` | `03:A267` | `03:9BE4` | Update the pilot selector unless +$3E is nonzero. |
| `03:9BE8` | `67 B9 04` | encoded | `04:B967` | `03:9BE7` | Install the selected vehicle script. |
| `03:9BEC` | `5C A2` | `03` | `03:A25C` | `03:9BEB` | Dismount predicate, Z clear on the chord. |
| `03:9BF3` | `72 A2` | `03` | `03:A272` | `03:9BF2` | Change action and clear step. |
| `03:9C08` | `72 A2` | `03` | `03:A272` | `03:9C07` | Change action and clear step. |
| `03:9C11` | `89 A2` | `03` | `03:A289` | `03:9C10` | Select jumping by model. |
| `03:9C18` | `9B A2` | `03` | `03:A29B` | `03:9C17` | Ground attack selection. |
| `03:9C21` | `77 A2` | `03` | `03:A277` | `03:9C20` | Select walking by model. |
| `03:9C24` | `4A B9 04` | encoded | `04:B94A` | `03:9C23` | Advance the current vehicle script. |
| `03:A7AE` | `2B 80 01` | encoded | `01:802B` | `03:A7AD` | CPU command request. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B53F` | `03353F` | `03:A790` | 1 | 2 | 2 | 2 | Y zero, ordinary dash speed in subpixels. |
| `06:B543` | `033543` | `03:A7A6` | 1 | 1 | 1 | 1 | Y zero, starting countdown. |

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

### 03:9B56

First visit checks the model.

```asm
; Source    M   X   Instruction       Interpretation
03:9B56   8   8   LDX $03
03:9B58   8   8   BNE $03:9B73      ; Nonzero step bypasses all initialization.
03:9B5A   8   8   LDA $4B
03:9B5C   8   8   CMP #$03
03:9B5E   8   8   BNE $03:9B63
03:9B60   8   8   JMP $9815         ; Model three takes the separate Frog path.
```

### 03:9B63

Initialize and check dismount.

```asm
; Source    M   X   Instruction       Interpretation
03:9B63   8   8   INC $03
03:9B65   8   8   LDY #$00
03:9B67   8   8   JSR $A78E         ; Y zero selects speed $0400 and counter $40, with signed velocity set from +$33.
03:9B6A   8   8   LDA #$06
03:9B6C   8   8   JSR $A267         ; Pilot and vehicle selector six.
03:9B6F   8   8   JSL $04B967
03:9B73   8   8   JSR $A71B         ; Attempt an effect under the clock and count gates before testing controls.
03:9B76   8   8   JSR $A25C
03:9B79   8   8   BEQ $03:9B80
03:9B7B   8   8   LDA #$16
03:9B7D   8   8   JMP $A272         ; The chord wins before ordinary Jump.
```

### 03:9B80

Dash jump.

```asm
; Source    M   X   Instruction       Interpretation
03:9B80   8   8   LDA $0B
03:9B82   8   8   BIT #$02
03:9B84   8   8   BNE $03:9BCF      ; Inhibition advances the script without decrementing the timer.
03:9B86   8   8   LDA $4C
03:9B88   8   8   BIT #$04
03:9B8A   8   8   BNE $03:9BCF      ; Flood does the same.
03:9B8C   8   8   LDA $3B
03:9B8E   8   8   BIT #$80
03:9B90   8   8   BEQ $03:9B99      ; Jump has priority over Shot here.
03:9B92   8   8   LDA #$80
03:9B94   8   8   TSB $4C           ; Set the high bit to preserve the horizontal impulse through setup.
03:9B96   8   8   JMP $A289         ; Queue jump with step zero.
```

### 03:9B99

Shot interlock.

```asm
; Source    M   X   Instruction       Interpretation
03:9B99   8   8   BIT $4C           ; An existing interlock suppresses the launch test even when it clears on this visit.
03:9B9B   8   8   BVC $03:9BA2
03:9B9D   8   8   JSR $9B4B
03:9BA0   8   8   BRA $03:9BAC
```

### 03:9BA2

New Shot.

```asm
; Source    M   X   Instruction       Interpretation
03:9BA2   8   8   BIT #$40          ; The preceding memory BIT did not change A, still the edge high byte.
03:9BA4   8   8   BEQ $03:9BAC
03:9BA6   8   8   JSR $A2D7         ; Melee queues dash punch with C set. The ranged paths return C clear after either a rejected or attempted pair.
03:9BA9   8   8   BCC $03:9BAC
03:9BAB   8   8   RTS               ; On melee selection skip both movement and decrement.
```

### 03:9BAC

Loss of support.

```asm
; Source    M   X   Instruction       Interpretation
03:9BAC   8   8   LDA $2B
03:9BAE   8   8   ORA $2C
03:9BB0   8   8   BIT #$04
03:9BB2   8   8   BNE $03:9BB9      ; Test mask four in either byte before testing the sides.
03:9BB4   8   8   LDA #$18
03:9BB6   8   8   JMP $A272         ; Select fall on missing support.
```

### 03:9BB9

End test.

```asm
; Source    M   X   Instruction       Interpretation
03:9BB9   8   8   BIT #$03
03:9BBB   8   8   BNE $03:9BC2      ; Either side bit suffices.
03:9BBD   8   8   JSR $A60D         ; Normal directional dash needs the facing direction held. A button dash requires held Dash and no opposite direction.
03:9BC0   8   8   BNE $03:9BC7      ; Z clear permits motion.
03:9BC2   8   8   LDA #$10
03:9BC4   8   8   JMP $A272         ; Queue the end script without overwriting velocity here.
```

### 03:9BC7

Eligible movement.

```asm
; Source    M   X   Instruction       Interpretation
03:9BC7   8   8   JSL $02D7F3       ; Integrate X on the old count, even zero.
03:9BCB   8   8   DEC $4F           ; Byte count $40 reaches zero on movement 64.
03:9BCD   8   8   BMI $03:9BC2      ; Movement 65 produces $FF. This branch bypasses the usual script tick.
03:9BCF   8   8   JSL $04B94A       ; The inhibited paths reach this call without moving.
03:9BD3   8   8   RTS
```

### 03:9BD4

Dash end initialization and priority.

```asm
; Source    M   X   Instruction       Interpretation
03:9BD4   8   8   LDX $03
03:9BD6   8   8   BNE $03:9BEB
03:9BD8   8   8   INC $03
03:9BDA   8   8   LDA #$30
03:9BDC   8   8   STA $34           ; Reset magnitude to $0130, leaving the stored velocity alone.
03:9BDE   8   8   LDA #$01
03:9BE0   8   8   STA $35
03:9BE2   8   8   LDA #$07
03:9BE4   8   8   JSR $A267         ; Selector seven.
03:9BE7   8   8   JSL $04B967
03:9BEB   8   8   JSR $A25C         ; First and recurring visits check dismount first.
03:9BEE   8   8   BEQ $03:9BF5
03:9BF0   8   8   LDA #$16
03:9BF2   8   8   JMP $A272
```

### 03:9BF5

End script gates.

```asm
; Source    M   X   Instruction       Interpretation
03:9BF5   8   8   LDA $0B
03:9BF7   8   8   BIT #$02
03:9BF9   8   8   BNE $03:9C23      ; Here inhibition skips even the terminal check.
03:9BFB   8   8   LDA $4C
03:9BFD   8   8   BIT #$04
03:9BFF   8   8   BNE $03:9C23      ; Flood likewise bypasses that check.
03:9C01   8   8   LDA $0F           ; Sample the sign before ordinary buttons.
03:9C03   8   8   BPL $03:9C0A
03:9C05   8   8   LDA #$02
03:9C07   8   8   JMP $A272         ; Negative queues idle.
```

### 03:9C0A

End Jump.

```asm
; Source    M   X   Instruction       Interpretation
03:9C0A   8   8   LDA $3B           ; A fresh Jump selects jumping with no new dash-preserve bit.
03:9C0C   8   8   BIT #$80
03:9C0E   8   8   BEQ $03:9C13
03:9C10   8   8   JMP $A289
```

### 03:9C13

End Shot.

```asm
; Source    M   X   Instruction       Interpretation
03:9C13   8   8   BIT #$40          ; Otherwise a Shot edge requests a ground attack.
03:9C15   8   8   BEQ $03:9C1A
03:9C17   8   8   JMP $A29B
```

### 03:9C1A

End movement.

```asm
; Source    M   X   Instruction       Interpretation
03:9C1A   8   8   LDA $37           ; Either held horizontal direction selects walking without a local motion integration or facing test.
03:9C1C   8   8   BIT #$03
03:9C1E   8   8   BEQ $03:9C23
03:9C20   8   8   JMP $A277
```

### 03:9C23

Continue end script.

```asm
; Source    M   X   Instruction       Interpretation
03:9C23   8   8   JSL $04B94A       ; No ordinary button transition. Advance the script once.
03:9C27   8   8   RTS
```

### 03:A78E

Apply the shared magnitude and counter table for Y zero.

```asm
; Source    M   X   Instruction       Interpretation
03:A78E   8   8   REP #$20
03:A790  16   8   LDA $B53F,Y       ; DBR $06, one word read. The separate drill path uses Y two.
03:A793  16   8   STA $34
03:A795  16   8   BIT $32           ; Word BIT supplies V from +$33 bit six.
03:A797  16   8   BVS $03:A79D
03:A799  16   8   EOR #$FFFF
03:A79C  16   8   INC A
03:A79D  16   8   STA $1A           ; Signed horizontal velocity.
03:A79F  16   8   SEP #$20
03:A7A1   8   8   STZ $31           ; Clear the effect count.
03:A7A3   8   8   TYA
03:A7A4   8   8   LSR A             ; Divide the byte offset by two for the counter lookup.
03:A7A5   8   8   TAY
03:A7A6   8   8   LDA $B543,Y
03:A7A9   8   8   STA $4F           ; Save 64 for this path.
03:A7AB   8   8   LDA #$30
03:A7AD   8   8   JSL $01802B       ; Command $30.
03:A7B1   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-039683.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `docs/parity/native-code/x3/x3-shared-03a3b2.md`
- `docs/parity/native-code/x3/x3-shared-039f1d.md`
- `docs/parity/native-code/x3/x3-shared-039b4b.md`
- `docs/parity/native-code/x3/x3-shared-03a554.md`
- `docs/parity/native-code/x3/x3-shared-02d76c.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-22.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-23.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-24.md`

## Open questions

- Regression. test_x3_vehicle_controls.py calls the selected actions directly with continuous synthetic support and button Dash held. Starting X=144 reaches 400 at 64, then 404 at 65. Dash end observes the terminal script on its 21st dispatch. Separate probes test lost support, side contact, released control and Jump before Shot. Neither the flat support nor the 65th update is a claim about an unobstructed path in a particular level.
- XSharp. ChimeraRideArmor.UpdateVehicle also permits movement on old count zero, but dashRemaining-- >= 0 returns from the movement branch in Dashing there. The native action already reads $10 on that visit. Compare phase and next-visit controls at exhaustion separately from the short stage 7 dash jump measured in docs/parity/native-kangaroo-inputs/README.md.
