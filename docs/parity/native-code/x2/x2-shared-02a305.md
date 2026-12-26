# X2 — Vehicle grade changes adjust the pose base before release

Entry `$02:A305` at file offset `$012305` in the unheadered image. The active singleton at D=$0CC8 calls $02:A305 before the rider release check at $02:A3CA. Byte A and indexes, binary arithmetic and DBR=$06 apply. Bit mask $82 in +$10 or equal current and previous grades suppresses the entire operation. A changed destination grade of four subtracts six from the pose base. Every other changed grade adds six, including transitions between unequal slope grades. Both operations wrap as bytes. The new pose is assigned immediately, followed by player notification only when control bit six is set.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle at $0CC8 | +$10 | 1 | Bits one and seven suppress the update. Bit six permits player notification. | `02:A305`, `02:A307`, `02:A431` |
| Vehicle at $0CC8 | +$34 | 1 | Mutable animation base with an optional active shot adjustment. | `02:A315`, `02:A31D`, `02:A327`, `02:A32F` |
| Vehicle at $0CC8 | +$35 | 2 | Current grade then previous grade. Four means flat. | `02:A30B`, `02:A30D`, `02:A311` |
| Low WRAM | $0A53 | 1 | Player marker $7F or $7B. | `02:A322`, `02:A334`, `02:A435` |
| Low WRAM | $09DB | 1 | Player entry latch cleared on a controlled update. | `02:A438` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:A0A1` | `05 A3` | `02` | `02:A305` | `02:A0A0` | Check the saved grades first. |
| `02:A0A4` | `CA A3` | `02` | `02:A3CA` | `02:A0A3` | Run the separate release predicate afterwards. |
| `02:A320` | `19 A6` | `02` | `02:A619` | `02:A31F` | Assign the resulting selector immediately. |
| `02:A325` | `31 A4` | `02` | `02:A431` | `02:A324` | Tail-call the controlled-player notifier with $7F. |
| `02:A332` | `19 A6` | `02` | `02:A619` | `02:A331` | Assign the new selector even without a controlling player. |
| `02:A337` | `31 A4` | `02` | `02:A431` | `02:A336` | Tail-call the notifier with $7B. |
| `02:A61A` | `90 C6 08` | encoded | `08:C690` | `02:A619` | Resolve sheet and selector through the shared long service. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:A0A0

Existing active order.

```asm
; Source    M   X   Instruction       Interpretation
02:A0A0   8   8   JSR $A305         ; Check the saved grades first.
02:A0A3   8   8   JSR $A3CA         ; Run the separate release predicate afterwards.
```

### 02:A2E3

Shared early exit.

```asm
; Source    M   X   Instruction       Interpretation
02:A2E3   8   8   RTS               ; Use the same RTS as the preceding firing helper.
```

### 02:A305

Suppression checks and the flat target.

```asm
; Source    M   X   Instruction       Interpretation
02:A305   8   8   LDA $10
02:A307   8   8   BIT #$82          ; BIT immediate changes Z without copying N or V from the mask.
02:A309   8   8   BNE $02:A2E3      ; Abort when either the turn or jump inhibition bit is set.
02:A30B   8   8   LDA $35
02:A30D   8   8   CMP $36           ; Compare the two byte grades directly.
02:A30F   8   8   BEQ $02:A2E3      ; The shared return preserves comparison equality.
02:A311   8   8   CMP #$04
02:A313   8   8   BNE $02:A327      ; Any unequal nonflat destination uses the other adjustment.
02:A315   8   8   LDA $34
02:A317   8   8   CLC
02:A318   8   8   ADC #$02          ; Add two with carry explicitly cleared.
02:A31A   8   8   SEC
02:A31B   8   8   SBC #$08          ; Then subtract eight with no borrow, net minus six.
02:A31D   8   8   STA $34           ; Store the base before the animation call.
02:A31F   8   8   JSR $A619         ; Assign the resulting selector immediately.
02:A322   8   8   LDA #$7F
02:A324   8   8   JMP $A431         ; Tail-call the controlled-player notifier with $7F.
```

### 02:A327

Every other changed grade.

```asm
; Source    M   X   Instruction       Interpretation
02:A327   8   8   LDA $34
02:A329   8   8   CLC
02:A32A   8   8   ADC #$02          ; Add two to the old base.
02:A32C   8   8   CLC               ; Discard the carry of the first byte addition.
02:A32D   8   8   ADC #$04
02:A32F   8   8   STA $34           ; Store the base plus six.
02:A331   8   8   JSR $A619         ; Assign the new selector even without a controlling player.
02:A334   8   8   LDA #$7B
02:A336   8   8   JMP $A431         ; Tail-call the notifier with $7B.
```

### 02:A619

Existing animation adapter.

```asm
; Source    M   X   Instruction       Interpretation
02:A619   8   8   JSL $08C690       ; Resolve sheet and selector through the shared long service.
02:A61D   8   8   RTS
```

### 02:A431

Existing controlled-player notification.

```asm
; Source    M   X   Instruction       Interpretation
02:A431   8   8   BIT $10           ; BIT copies +$10 bit six into V.
02:A433   8   8   BVC $02:A43B      ; V clear suppresses both writes.
02:A435   8   8   STA $0A53         ; Set the requested player marker.
02:A438   8   8   STZ $09DB         ; Clear the player entry latch.
02:A43B   8   8   RTS               ; Return byte A containing the notification value on both paths.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f90d-24.md`
- `docs/parity/native-code/x2/x2-pool-f90d-25.md`
- `docs/parity/native-code/x2/x2-shared-02a381.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-actor-road-rider.md`
- `XSharp.Enemies.X2/Enemies/Functional/RoadRiderMotion.cs`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- RoadRiderMotion.Drive assigns frame zero or two on a grade change. That matches the enemy selector at $02:AA17. This vehicle instead adjusts a mutable base which the firing path can already have shifted by three. The two rules diverge on transitions between nonflat grades.
- Check $16 to $10 on flattening, $10 to $16 entering a slope and $16 to $1C on a slope change. Changing $19 to $13 preserves the shot offset. Compare the resulting live animation pointer with the direct selector call on sheet $22. The wrap probes intercept invalid animation selectors and assert the requested low byte only.
- The sampled history is updated later by $02:A0B7 and $02:A0BF. Whether a direct slope-to-slope transition occurs on a live course, and which shifted bases occur during weapon fire, still require gameplay traces.
