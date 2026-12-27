# X2 — Opening group members finish falling before the item slot is freed

Entry `$07:F4B4` at file offset `$03F4B4` in the unheadered image. X2 USA. Each active type-zero ID $09 member reaches action $0A through the $07:F280 near dispatch. The $07:F423 decision already zeroed both velocities, selected downward acceleration $40, copied +$2D to +$26 and selected this action. D identifies the 48-byte member, DBR=$06, M8/X8, binary arithmetic. A positive countdown consumes a full visit even on its last decrement. With zero on entry, $00:D919 subtracts the two acceleration bytes, then integrates the new velocities. The unsigned integer Y comparison after integration alone decides whether to request phase six. This changes +$01 but leaves the active byte set. Only the next outer dispatch through $07:F22C reaches $07:F4D5 and tail-calls the common slot clear.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$26 | 1 | Number of full visits to skip before the first integration. | `07:F4B4`, `07:F4B9` |
| Actor at D | +$08 | 2 | Unsigned integer part of Y after moving. Fraction is at +$07. | `07:F4BC`, `07:F4C2`, `07:F4C4` |
| Actor at D | +$27 | 1 | Byte displacement into the X threshold array, cleared on crossing. | `07:F4CC` |
| Actor at D | +$28 | 1 | Byte displacement into the four-byte motion records, eligible again this pass. | `07:F4CE` |
| Actor at D | +$01 | 1 | Outer displacement. Six frees the slot on the next admission. | `07:F4D2`, `07:F4D5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:F4BD` | `19 D9 00` | encoded | `00:D919` | `07:F4BC` | Apply the pair of accelerations and integrate both signed 8.8 velocities. |
| `07:F4D6` | `5C DB 00` | encoded | `00:DB5C` | `07:F4D5` | Clear the slot header and auxiliary word, bypassing motion, script and submission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:F4B4

A delay of one becomes zero and returns without position or phase checks.

```asm
; Source    M   X   Instruction       Interpretation
07:F4B4   8   8   LDA $26           ; Read the individual delay copied from +$2D.
07:F4B6   8   8   BEQ $07:F4BC      ; Zero on entry permits motion.
07:F4B8   8   8   DEC A             ; Subtract one without borrowing into the next member field.
07:F4B9   8   8   STA $26           ; Leave N and Z from the decrement.
07:F4BB   8   8   RTS               ; Return to $07:F283 for the common item continuation.
```

### 07:F4BC

Integrate, then compare the integer portion of 16.8 Y. The phase write does not end the outer pass.

```asm
; Source    M   X   Instruction       Interpretation
07:F4BC   8   8   JSL $00D919       ; Apply the pair of accelerations and integrate both signed 8.8 velocities.
07:F4C0   8   8   REP #$20          ; Widen A only.
07:F4C2  16   8   LDA $08           ; Read the two integer bytes after position wrap.
07:F4C4  16   8   CMP #$0400        ; Carry set includes exactly 1024 pixels.
07:F4C7  16   8   SEP #$20          ; Narrow A without changing carry.
07:F4C9   8   8   BCS $07:F4CC      ; Take the high range regardless of the sign of Y.
07:F4CB   8   8   RTS               ; Below threshold, return with carry clear and both cursors intact.
```

### 07:F4CC

Request delayed retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:F4CC   8   8   STZ $27           ; Reset the byte displacement into the two-byte horizontal records.
07:F4CE   8   8   STZ $28           ; Reset the vertical record displacement before the common speed selector.
07:F4D0   8   8   LDA #$06          ; Select the retirement offset in the outer table.
07:F4D2   8   8   STA $01           ; Write phase six, leaving the current action and active byte intact.
07:F4D4   8   8   RTS               ; Carry remains set. The wrapper continues at $07:F283.
```

### 07:F4D5

Phase six on a subsequent active item pass. The target returns long.

```asm
; Source    M   X   Instruction       Interpretation
07:F4D5   8   8   JML $00DB5C       ; Clear the slot header and auxiliary word, bypassing motion, script and submission.
```

## Sources

- `docs/parity/native-code/x2/x2-event-06.md`
- `docs/parity/native-code/x2/x2-pool-f653-15.md`
- `docs/parity/native-code/x2/x2-shared-07f4f9.md`
- `docs/parity/native-code/x2/x2-shared-07f50f.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-shared-07f387.md`
- `tools/parity/test_x2_bank02_actors.py`
- `tools/parity/test_x2_banks04_07.py`
- `XSharp.Enemies.X2/Enemies/Functional/MechaArm.cs`
- `XSharp.RomCompatibility/MMXCoreLoader.cs`
- `tools/parity/test_x2_late_actor_steps.py`

## Open questions

- Take visit zero as the first opening group pass in test_x2_bank02_actors. With that marker, shot and camera schedule the members choose the fall at visit 750, position (6327,973), cursors (8,16). The focused test restarts at the decision using the initializer's delays 2,4,6,8,10. The nth integration from rest drops 32 n (n+1) subpixels cumulatively. The 19th reaches 1020.5, the 20th reaches 1025.5. The five requests for phase six occur at visits 772,774,776,778,780 and their clears occur one visit later.
- After the return from $07:F4D2 the moving wrapper still considers member-two contact, calls $07:F4D9, advances the script and submits. At X=6327 the reset +$28 immediately reaches four again and +$1C becomes +256 before the pass ends. This post-motion speed survives header clear, with no additional integration. Check the exact limit using Y=1023 and fractions 191 and 192. Repeating from Y=$FFFF also shows the wrap to zero bypassing retirement.
- The chained opening item group and its schedule need a separate host comparison. The historical MMXCoreLoader item switch lacks a type-zero ID $09 member controller and MechaArm models a claw with player capture. Neither the claw phase nor the carried body's motion establishes member retirement. This CPU test does not verify visible output or a corresponding X1 or X3 group.
