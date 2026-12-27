# X2 — Type $10 action $1C checks lifetime before moving and display afterwards

Entry `$03:EC7C` at file offset `$01EC7C` in the unheadered image. X2 USA. The initialized type-one effect receiver at $03:EB05 dispatches through the word at $03:EB24 for offset $1C. D is the 32-byte slot, DBR=$06, A8/X8, decimal clear. This adjacent action does not share the pad's marker check. It tests the original integer position, clears on C=1 or updates duration, position and display on C=0. Both paths return long through helpers. A table entry and dispatch controls establish conditional behavior only. No ordinary producer for $1C has been confirmed.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Byte displacement $1C of the conditional entry. | `03:EB03` |
| Actor at D | +$04 | 3 | Little-endian X including the fraction at +$04. | `03:EC7C`, `03:EC8A`, `03:EC8E` |
| Actor at D | +$07 | 3 | Little-endian Y including the fraction at +$07. | `03:EC7C`, `03:EC8A`, `03:EC8E` |
| Actor at D | +$1A | 2 | Horizontal speed in 1/256 pixel units. | `03:EC8A` |
| Actor at D | +$1C | 2 | Positive-upward speed in 1/256 pixel units. | `03:EC8A` |
| Actor at D | +$13 | 1 | Pose duration. Consumed only if the larger gate accepts. | `03:EC86` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:EB24` | `7C EC` | `03` | `03:EC7C` | `03:EB05` | Offset $1C selects the motion receiver. |
| `03:EC7D` | `13 D8 00` | encoded | `00:D813` | `03:EC7C` | Test the larger camera window at the old integer coordinates. |
| `03:EC83` | `5C DB 00` | encoded | `00:DB5C` | `03:EC82` | Carry set releases it, omitting animation, motion and display. |
| `03:EC87` | `73 C6 08` | encoded | `08:C673` | `03:EC86` | Decrement duration and resolve a new pose if due. |
| `03:EC8B` | `AF D9 00` | encoded | `00:D9AF` | `03:EC8A` | Integrate both signed velocity words without acceleration. |
| `03:EC8F` | `59 D8 00` | encoded | `00:D859` | `03:EC8E` | Use the smaller window at the new coordinates and return long. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:EB03

Initialized receiver with X8. Offset $1C is supplied by the dispatch test.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02           ; Fetch the action byte.
03:EB05   8   8   JMP ($EB08,X)     ; Use that byte as the displacement in the word table.
```

### 03:EC7C

Lifetime check at the original position.

```asm
; Source    M   X   Instruction       Interpretation
03:EC7C   8   8   JSL $00D813       ; Test the larger camera window at the old integer coordinates.
03:EC80   8   8   BCC $03:EC86      ; Carry clear keeps the slot for this visit.
03:EC82   8   8   JML $00DB5C       ; Carry set releases it, omitting animation, motion and display.
```

### 03:EC86

Conditional motion and display, independent of +$0F at the gate.

```asm
; Source    M   X   Instruction       Interpretation
03:EC86   8   8   JSL $08C673       ; Decrement duration and resolve a new pose if due.
03:EC8A   8   8   JSL $00D9AF       ; Integrate both signed velocity words without acceleration.
03:EC8E   8   8   JML $00D859       ; Use the smaller window at the new coordinates and return long.
```

## Sources

- `docs/parity/native-code/x2/x2-shared-03ec25.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharp.Tests/NativeX2CapsuleOverlayMachine.cs`
- `tools/parity/test_x2_late_effects.py`

## Open questions

- The fixture gives $1818 ID $10 with +$01=1, +$02=$1C, +$0F=$80 and duration seven. Camera-relative half-open bounds are [−64,320) and [−64,288) before movement. All four last accepted and first rejected integers are checked. A rejection clears three header words before animation can consume a count. A surviving slot reaches duration six even with the marker high. At X=319 and rightward speed $0180 the effect remains live but does not display. The next call retires it without another decrement.
- Speed words are signed in 1/256 pixels. X adds +$1A and Y subtracts +$1C. Each position wraps at 24 bits. Tests cross zero in both directions and include $8000 in each velocity. Display tests the new integer coordinates in [−32,288) by [−16,240). An old position (−33,240) with the test fractions ($90,$10) and both velocities $0180 becomes (−31,238) and reaches display on that same visit.
- SnesObjectPoolController.RetainedVelocity uses signed words at offsets 26 and 28 with the same Y inversion. Its IX1MovingPoolEffect restoration branch does not identify an X2 actor for this action. The capsule fixture's Draw flag records reaching $00:D859. Such a call alone does not prove display admission. Confirm an ordinary writer or stage record before assigning this behavior to any XSharp entity.
