# X2 — Wall-slide point geometry and exact terrain codes

Entry `$08:C2A6` at file offset `$0442A6` in the unheadered image. The wall-slide caller at $08:9C41 uses M8/X8, DBR=$06 and D=$09D8. The helper sets byte A, word indexes and clear carry before loading the descriptor pointer at +$20. With descriptor bytes b5 through b9, dx is b5 plus or minus (b7+8), choosing plus when +$4F bit six is set. dy is b6+b8-b9. Each operation wraps as a byte. The existing $08:C327 gate returns zero for inhibit bit $10 at +$7E. Otherwise the terrain service sign-extends both offsets, resolves the page and tile and returns the raw type. The helper narrows indexes after comparing A to $3C. Its caller immediately compares the same byte to $3E and $3F.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at $09D8 | +$20 | 2 | Short descriptor pointer, normally $A153 in bank $06. | `08:C2AA` |
| Player at $09D8 | +$29 | 2 | Signed byte offsets X and Y used by the terrain service. | `08:C2BC`, `08:C2C9`, `08:C2CB` |
| Player at $09D8 | +$4F | 1 | Direction bit $40. | `08:C2B1` |
| Descriptor in DBR $06 | +$05 | 5 | Horizontal and vertical displacements, horizontal and vertical half-extents and final vertical inset. | `08:C2AC`, `08:C2B9`, `08:C2BE`, `08:C2C2`, `08:C2C6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:9C42` | `A6 C2` | `08` | `08:C2A6` | `08:9C41` | Compute the side sample. |
| `08:C2CC` | `27 C3` | `08` | `08:C327` | `08:C2CB` | Check inhibition before looking up raw terrain. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:9C41

After the player control gate.

```asm
; Source    M   X   Instruction       Interpretation
08:9C41   8   8   JSR $C2A6         ; Compute the side sample.
08:9C44   8   8   CMP #$3E          ; Discard the helper comparison and test the exact raw type.
08:9C46   8   8   BNE $08:9C51      ; Only $3E proceeds to the first special contact path.
```

### 08:9C51

Other terrain types.

```asm
; Source    M   X   Instruction       Interpretation
08:9C51   8   8   CMP #$3F          ; Check $3F without masking.
08:9C53   8   8   BNE $08:9C58      ; The remaining types continue into movement.
```

### 08:C2A6

Build the side displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:C2A6   8   8   SEP #$20          ; Force byte A.
08:C2A8   8   8   REP #$11          ; Word indexes and clear carry.
08:C2AA   8  16   LDX $20           ; Read the descriptor in bank $06.
08:C2AC   8  16   LDA $0007,X
08:C2AF   8  16   ADC #$08          ; Add eight to the descriptor half-width.
08:C2B1   8  16   BIT $4F           ; BIT reads direction bit six into V.
08:C2B3   8  16   BVS $08:C2B8
08:C2B5   8  16   EOR #$FF          ; Negate the extent for the opposite side.
08:C2B7   8  16   INC A
08:C2B8   8  16   CLC
08:C2B9   8  16   ADC $0005,X       ; Apply the descriptor X displacement.
08:C2BC   8  16   STA $29           ; Save the signed point offset.
```

### 08:C2BE

Vertical point and lookup.

```asm
; Source    M   X   Instruction       Interpretation
08:C2BE   8  16   LDA $0006,X       ; Read the vertical displacement.
08:C2C1   8  16   CLC
08:C2C2   8  16   ADC $0008,X       ; Add the vertical half-extent.
08:C2C5   8  16   SEC
08:C2C6   8  16   SBC $0009,X       ; Subtract the inset.
08:C2C9   8  16   STA $2A           ; Store the signed Y offset.
08:C2CB   8  16   JSR $C327         ; Check inhibition before looking up raw terrain.
08:C2CE   8  16   CMP #$3C          ; Set C for types at least $3C and Z only at $3C.
08:C2D0   8  16   SEP #$10          ; Narrow indexes while preserving the comparison.
08:C2D2   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-wall-contact.md`
- `docs/parity/native-code/x2/x2-service-08b9c8.md`
- `docs/parity/native-code/x2/x2-service-08cb60.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `XSharp/Engine/Entities/Player.cs`
- `tools/parity/test_x2_bank08_player.py`

## Open questions

- With the normal $06:A153 descriptor, exercise both signs and types $3B, $3C, $3E, $3F and $FE through the real $08:CB60 lookup. Coordinates are X plus or minus 14 and Y plus 8. $FE does not take the $3E branch. The probe also checks that inhibition bypasses the terrain service and returns zero.
- Player handles TouchingLethalSpikeLeft/Right and TouchingNonLethalSpikeLeft/Right through collision predicates. Compare a wall with two different cells along the player height and verify which type reaches the slide update. This single-point check is distinct from the three masked samples used during a kick.
- No general bounds validation precedes the descriptor reads. The test uses the normal record only. The special player contact routes beyond $08:9C48 and $08:9C55 remain under the separate wall review.
