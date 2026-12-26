# X2 — Rabbit Ride Armor source retention rectangle

Entry `$03:8AB1` at file offset `$018AB1` in the unheadered image. At $03:8070 the phase-two source checks camera-relative position before touching its active attributes. D=$0CC8, DBR=$06, byte A and indexes and binary arithmetic are assumed. Two word subtractions and biases test X in [-128,384) and Y in [-128,352) relative to the camera. Each comparison uses the low sixteen bits. Carry set rejects the source and the caller clears the header. The helper writes no visibility marker and queues no sprite.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle at D | +$05 | 2 | Integer X. The fractional byte at +$04 is ignored. | `03:8AB4` |
| Vehicle at D | +$08 | 2 | Integer Y, read only for admitted X. | `03:8AC3` |
| Low WRAM | $1E5D | 2 | Camera X used in the first test. | `03:8AB6` |
| Low WRAM | $1E60 | 2 | Camera Y used in the second test. | `03:8AC5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:8071` | `B1 8A` | `03` | `03:8AB1` | `03:8070` | Check the singleton before processing its action. |
| `03:8076` | `5C DB 00` | encoded | `00:DB5C` | `03:8075` | Clear this record directly. There is no placement-pointer cleanup in this call. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:8070

Existing phase-two lifetime test.

```asm
; Source    M   X   Instruction       Interpretation
03:8070   8   8   JSR $8AB1         ; Check the singleton before processing its action.
03:8073   8   8   BCC $03:807A      ; Carry clear continues at the attribute load.
03:8075   8   8   JSL $00DB5C       ; Clear this record directly. There is no placement-pointer cleanup in this call.
03:8079   8   8   RTS
```

### 03:8AB1

Two unsigned word checks with a common epilogue.

```asm
; Source    M   X   Instruction       Interpretation
03:8AB1   8   8   REP #$20          ; Force word A. X and Y are untouched.
03:8AB3  16   8   SEC
03:8AB4  16   8   LDA $05
03:8AB6  16   8   SBC $1E5D         ; Subtract the camera X from the integer record X.
03:8AB9  16   8   CLC
03:8ABA  16   8   ADC #$0080        ; Add the left margin with an independent carry clear.
03:8ABD  16   8   CMP #$0200        ; Admit 512 horizontal positions after wrapping.
03:8AC0  16   8   BCS $03:8ACF      ; Reject immediately. N, Z and C reflect the X comparison.
03:8AC2  16   8   SEC
03:8AC3  16   8   LDA $08
03:8AC5  16   8   SBC $1E60         ; Only an admitted X reaches the camera Y subtraction.
03:8AC8  16   8   CLC
03:8AC9  16   8   ADC #$0080
03:8ACC  16   8   CMP #$01E0        ; Admit 480 vertical positions.
03:8ACF  16   8   SEP #$20          ; Return to byte A without changing the comparison flags.
03:8AD1   8   8   RTS               ; Full B:A holds the last biased coordinate. Carry set is outside.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f90d-19.md`
- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- RideroidG routes the ArmorOnly case through UsesGenericController. That choice alone does not verify the singleton retention interval. The narrower camera gate in x2-service-00d834 should not substitute for this source lifetime check.
- Probe both axes immediately before, on and beyond the boundaries with origins zero and $FFF0. Confirm that the horizontal rejection skips the Y comparison and that $00:DB5C clears the two status words and +$0E word on the rejected route. A retention decision does not establish later projectile allocation or visibility.
