# X1 — Armored Armadillo, counter requests, radial fan and recovery

X1 USA v1.0, $83:B7B0 at headerless file offset $01B7B0. The active counter consumes fresh markers even with no live player HP. Only the palette request is skipped by that test. On the final marker the boss attempts radial directions eight down to one in free-slot order. Both full admission and first failure clear protection and start the same 30-visit recovery. The projectile initialization in x1-service-83b9c8 supplies the first motion step.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = regular actor, $0E68 in the probe | +$02 | 1 | Combat action. | `83:B2E8`, `83:B81C` |
| D = regular actor, $0E68 in the probe | +$03 | 1 | Counter substate. | `83:B784`, `83:B807`, `83:B81E` |
| D = regular actor, $0E68 in the probe | +$05 | 2 | Integer center X. | `83:B7F3` |
| D = regular actor, $0E68 in the probe | +$08 | 2 | Integer center Y. | `83:B7F8` |
| D = regular actor, $0E68 in the probe | +$0F | 1 | Low nibble for the request, sign bit for the burst. | `83:B7B4`, `83:B7D3` |
| D = regular actor, $0E68 in the probe | +$17 | 1 | Fresh image flag. | `83:B7AC`, `83:B7B2` |
| D = regular actor, $0E68 in the probe | +$34 | 1 | Recovery timer. | `83:B80B`, `83:B816` |
| D = regular actor, $0E68 in the probe | +$37 | 1 | Protection flags. | `83:B80D` |
| D = regular actor, $0E68 in the probe | +$3D | 1 | Remaining direction count. | `83:B7D9`, `83:B7E9`, `83:B7FF` |
| Projectile at X during allocation, D during initialization | +$00 | 1 | Occupancy. | `83:B7E1` |
| Projectile at X during allocation, D during initialization | +$05 | 2 | Integer X. | `83:B7F5` |
| Projectile at X during allocation, D during initialization | +$08 | 2 | Integer Y. | `83:B7FA` |
| Projectile at X during allocation, D during initialization | +$0A | 1 | Selector four. | `83:B7E6` |
| Projectile at X during allocation, D during initialization | +$0B | 1 | Direction one to eight. | `83:B7EB`, `83:B955` |
| Projectile at X during allocation, D during initialization | +$11 | 1 | Initial attributes. | `83:B7EE` |
| Projectile at X during allocation, D during initialization | +$1A | 2 | Signed rightward rate. | `83:B966` |
| Projectile at X during allocation, D during initialization | +$1C | 2 | Signed upward rate. | `83:B96D` |
| Low WRAM | $0BCF | 1 | Low seven player HP bits in a masked word read. | `83:B7C5`, `83:B7C8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:B3E0` | `84 B7` | `83` | `83:B784` | `83:B2EA` | Combat action 6. |
| `83:B7A6` | `AA BA` | `83` | `83:BAAA` | `83:B7A5` | Consume one pending push. |
| `83:B7A9` | `EA 8E 84` | encoded | `84:8EEA` | `83:B7A8` | Advance pose. |
| `83:B7CE` | `00 80 82` | encoded | `82:8000` | `83:B7CD` | Issue the palette request with M16/X16. |
| `83:B7DC` | `58 83 82` | encoded | `82:8358` | `83:B7DB` | First-fit hostile projectile allocation. X8 first, X16 on repeat. Returns M8/X16. |
| `83:B812` | `A2 88 80` | encoded | `80:88A2` | `83:B811` | Queue command $02 independent of capacity. |
| `83:B823` | `C8 B9` | `83` | `83:B9C8` | `83:B822` | Request idle immediately. |
| `83:B789` | `8F B7` | `83` | `83:B78F` | `83:B786` | Offset $00. Setup. |
| `83:B78B` | `A5 B7` | `83` | `83:B7A5` | `83:B786` | Offset $02. Counter. |
| `83:B78D` | `16 B8` | `83` | `83:B816` | `83:B786` | Offset $04. Recovery. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:EE37` | `036E37` | `83:B961`, `83:B968` | 1 | 4 | 2 + 2 | 4 | Direction 1. Two signed components at heading 0. |
| `86:EE47` | `036E47` | `83:B961`, `83:B968` | 1 | 4 | 2 + 2 | 4 | Operand `86:EE37`, first byte index 16. Direction 2. Two signed components at heading 4. |
| `86:EE57` | `036E57` | `83:B961`, `83:B968` | 1 | 4 | 2 + 2 | 4 | Operand `86:EE37`, first byte index 32. Direction 3. Two signed components at heading 8. |
| `86:EE67` | `036E67` | `83:B961`, `83:B968` | 1 | 4 | 2 + 2 | 4 | Operand `86:EE37`, first byte index 48. Direction 4. Two signed components at heading 12. |
| `86:EE77` | `036E77` | `83:B961`, `83:B968` | 1 | 4 | 2 + 2 | 4 | Operand `86:EE37`, first byte index 64. Direction 5. Two signed components at heading 16. |
| `86:EE87` | `036E87` | `83:B961`, `83:B968` | 1 | 4 | 2 + 2 | 4 | Operand `86:EE37`, first byte index 80. Direction 6. Two signed components at heading 20. |
| `86:EE97` | `036E97` | `83:B961`, `83:B968` | 1 | 4 | 2 + 2 | 4 | Operand `86:EE37`, first byte index 96. Direction 7. Two signed components at heading 24. |
| `86:EEA7` | `036EA7` | `83:B961`, `83:B968` | 1 | 4 | 2 + 2 | 4 | Operand `86:EE37`, first byte index 112. Direction 8. Two signed components at heading 28. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:B2E8

Enemy $14 active dispatch in x1-armored-armadillo. D at the boss, DBR $86, binary mode and M8/X8. The selected action returns to the weapon response pass.

```asm
; Source    M   X   Instruction       Interpretation
83:B2E8   8   8   LDX $02           ; Even byte offset.
83:B2EA   8   8   JSR ($B3DA,X)     ; Action 6.
```

### 83:B784

Counter dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
83:B784   8   8   LDX $03           ; Select setup, active or recovery.
83:B786   8   8   JMP ($B789,X)     ; Tail dispatch returns to the weapon response pass.
```

### 83:B7A5

Active counter following setup in x1-armored-armadillo.

```asm
; Source    M   X   Instruction       Interpretation
83:B7A5   8   8   JSR $BAAA         ; Consume one pending push.
83:B7A8   8   8   JSL $848EEA       ; Advance pose.
83:B7AC   8   8   LDA $17
83:B7AE   8   8   BPL $83:B815      ; No fresh image returns immediately at $83:B815.
83:B7B0   8   8   AND #$7F          ; Clear only the pending bit.
83:B7B2   8   8   STA $17
83:B7B4   8   8   LDA $0F
83:B7B6   8   8   AND #$0F          ; Mask the control byte to a nibble.
83:B7B8   8   8   CLC
83:B7B9   8   8   ADC #$90          ; Add base $90.
83:B7BB   8   8   REP #$30
83:B7BD  16  16   AND #$00FF        ; Remove the hidden accumulator byte.
83:B7C0  16  16   ASL A             ; Double for a byte offset into a word directory.
83:B7C1  16  16   TAY
83:B7C2  16  16   LDX #$0050        ; Destination displacement argument $50.
83:B7C5  16  16   LDA $0BCF
83:B7C8  16  16   AND #$007F        ; Ignore pending HP flag and adjacent byte.
83:B7CB  16  16   BEQ $83:B7D1      ; Zero HP skips this request, then still checks the full marker.
83:B7CD  16  16   JSL $828000       ; Issue the palette request with M16/X16.
83:B7D1  16  16   SEP #$30
83:B7D3   8   8   LDA $0F
83:B7D5   8   8   BPL $83:B815      ; Nonnegative control returns.
83:B7D7   8   8   LDA #$08
83:B7D9   8   8   STA $3D           ; Start with direction eight.
83:B7DB   8   8   JSL $828358       ; First-fit hostile projectile allocation. X8 first, X16 on repeat. Returns M8/X16.
83:B7DF   8   8   BNE $83:B803      ; Z clear enters recovery immediately.
```

### 83:B7E1

Populate one radial projectile, M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
83:B7E1   8  16   INC $0000,X       ; Activate this slot.
83:B7E4   8  16   LDA #$04
83:B7E6   8  16   STA $000A,X       ; Hostile selector four.
83:B7E9   8  16   LDA $3D
83:B7EB   8  16   STA $000B,X       ; Direction parameter eight through one.
83:B7EE   8  16   STZ $0011,X       ; Clear inherited direction attributes.
83:B7F1   8  16   REP #$20
83:B7F3  16  16   LDA $05
83:B7F5  16  16   STA $0005,X       ; Copy integer center X.
83:B7F8  16  16   LDA $08
83:B7FA  16  16   STA $0008,X       ; Copy integer center Y.
83:B7FD  16  16   SEP #$20
83:B7FF   8  16   DEC $3D           ; Count only successful requests.
83:B801   8  16   BNE $83:B7DB      ; The next attempt searches from the start of the pool.
```

### 83:B803

Common exit from x1-armored-armadillo. The branch to $83:B815 can also enter in M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
83:B803   8  16   SEP #$10          ; Narrow the projectile index.
83:B805   8   8   LDA #$04
83:B807   8   8   STA $03           ; Enter recovery.
83:B809   8   8   LDA #$1E
83:B80B   8   8   STA $34           ; Arm 30 visits.
83:B80D   8   8   STZ $37           ; Clear protection even after a failed first allocation.
83:B80F   8   8   LDA #$02
83:B811   8   8   JSL $8088A2       ; Queue command $02 independent of capacity.
83:B815   8   8   RTS
```

### 83:B816

Recovery.

```asm
; Source    M   X   Instruction       Interpretation
83:B816   8   8   DEC $34           ; Pre-decrement.
83:B818   8   8   BNE $83:B825      ; Nonzero returns without another request.
83:B81A   8   8   LDA #$04
83:B81C   8   8   STA $02           ; Select waiting.
83:B81E   8   8   STZ $03           ; Its initializer runs next visit.
83:B820   8   8   LDA #$00
83:B822   8   8   JSR $B9C8         ; Request idle immediately.
83:B825   8   8   RTS
```

### 83:B955

Reused part of the hostile projectile setup from x1-service-83b9c8. D now selects the admitted projectile. Verify only the sparse vector pairs read by the radial path.

```asm
; Source    M   X   Instruction       Interpretation
83:B955   8   8   LDA $0B
83:B957   8   8   BEQ $83:B986      ; Zero would choose the straight variant.
83:B959   8   8   DEC A             ; Convert to a zero-based direction.
83:B95A   8   8   ASL A
83:B95B   8   8   ASL A
83:B95C   8   8   ASL A
83:B95D   8   8   ASL A             ; Multiply by 16 bytes, selecting every fourth vector.
83:B95E   8   8   TAX
83:B95F   8   8   REP #$20
83:B961  16   8   LDA $EE37,X       ; Read signed rightward component.
83:B964  16   8   ASL A
83:B965  16   8   ASL A
83:B966  16   8   STA $1A           ; Store four times that value.
83:B968  16   8   LDA $EE39,X       ; Read signed upward component.
83:B96B  16   8   ASL A
83:B96C  16   8   ASL A
83:B96D  16   8   STA $1C           ; Store four times that value.
```

## Sources

- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `docs/parity/native-code/x1/x1-service-83b9c8.md`
- `docs/parity/native-code/x1/x1-shared-83b3c7.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs`
- `XSharp.Bosses.X1/Armadillo.cs`
- `XSharp.Bosses.X1/ArmadilloShot.cs`
- `XSharp.Tests/X1ArmoredArmadilloControlTests.cs`
- `tools/parity/test_x1_armadillo.py`

## Open questions

- Regression case. With player HP $81, the initial request occurs on active visit one, then every fourth visit through 88 and finally on 108. HP $80 suppresses all of these requests, yet both paths fire on visit 108 and end recovery at 138. The test enters the counter handler directly to isolate the HP branch from outside scheduling.
- All nine capacities from zero to eight retain a prefix of directions 8 through 1. The first shot moves (-1444,+1444) in right/up velocity units and the last (0,+2048). Each projectile has descriptor $C959, damage six and a first motion step on its own initialization visit. With no free slots the boss retains +$3D = 8, clears protection and queues the same command.
- ArmoredArmadilloResult.Shot has the same descending order and component magnitudes. Armadillo.OnThink checks player lifetime before running the controller. Real dead-player scheduling, mixed projectile populations, presentation of the palette changes and an intervening attack during recovery remain outside the fixture.
