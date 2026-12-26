# X2 — Opening group member two tests player overlap and latches contact

Entry `$07:F50F` at file offset `$03F50F` in the unheadered image. The $07:F283 continuation calls this helper only for member two of the type-zero $09 group. At frame multiples of eight it first submits CPU request $72. The contact check itself runs on every admitted member-two call. D selects the member and DBR=$06 reaches player WRAM and shape records. The caller can arrive with word indexes after allocation. PHP and PLP bracket the byte gates and the word-indexed $08:D865 overlap check against player $09D8. Success replaces only the integer player X and sets group bit seven. Original status is restored even on success.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Member at D | +$0B | 1 | Only member two invokes this check. | `07:F283` |
| Member at D | +$05 | 2 | Integer X to publish on contact. | `07:F52E` |
| Member at D | +$2C | 1 | Group byte offset after a successful comparison. | `07:F535` |
| Low WRAM | $1F1D | 1 | Inhibit when nonzero. | `07:F514` |
| Low WRAM | $0A08 | 1 | Second inhibit combined with the first. | `07:F517` |
| Low WRAM | $09FF | 1 | Unmasked player status byte. Zero skips the call. | `07:F51C` |
| Low WRAM | $09DD | 2 | Player X excluding the fraction at $09DC. | `07:F530` |
| Long WRAM | $7F:CD70 + X | 1 | Set the high bit and retain all seven low bits. | `07:F537`, `07:F53D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:F293` | `1E 85 00` | encoded | `00:851E` | `07:F292` | Issue request $72 once per eight frames. |
| `07:F297` | `0F F5` | `07` | `07:F50F` | `07:F296` | Run the overlap check independently of that cadence. |
| `07:F527` | `65 D8 08` | encoded | `08:D865` | `07:F526` | Test the two +$20 shape pointers and their boxes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:F283

Existing post-state member and frame gates.

```asm
; Source    M   X   Instruction       Interpretation
07:F283   8  16   LDA $0B
07:F285   8  16   CMP #$02
07:F287   8  16   BNE $07:F299      ; Members other than two skip the whole contact call.
07:F289   8  16   LDA $09CC
07:F28C   8  16   AND #$07          ; Only the low three frame bits affect the command.
07:F28E   8  16   BNE $07:F296
07:F290   8  16   LDA #$72
07:F292   8  16   JSL $00851E       ; Issue request $72 once per eight frames.
07:F296   8  16   JSR $F50F         ; Run the overlap check independently of that cadence.
```

### 07:F50F

Player gates, shape contact and group update.

```asm
; Source    M   X   Instruction       Interpretation
07:F50F   8  16   PHP               ; Save caller status including its current index width.
07:F510   8  16   REP #$10
07:F512   8  16   SEP #$20          ; Use word indexes but byte A for the three gates.
07:F514   8  16   LDA $1F1D
07:F517   8  16   ORA $0A08
07:F51A   8  16   BNE $07:F541      ; Either inhibit byte aborts the operation.
07:F51C   8  16   LDA $09FF
07:F51F   8  16   BEQ $07:F541      ; Zero player status also aborts. No mask is applied.
07:F521   8  16   REP #$20
07:F523  16  16   LDX #$09D8        ; Use the player base as the other record.
07:F526  16  16   JSL $08D865       ; Test the two +$20 shape pointers and their boxes.
07:F52A  16  16   BCC $07:F541      ; Carry clear skips both writes.
07:F52C  16  16   REP #$20
07:F52E  16  16   LDA $05
07:F530  16  16   STA $09DD         ; Replace integer player X with member X.
07:F533  16  16   SEP #$30
07:F535   8   8   LDX $2C           ; Use a byte group index after narrowing.
07:F537   8   8   LDA $7FCD70,X
07:F53B   8   8   ORA #$80          ; Add bit seven to the existing group status.
07:F53D   8   8   STA $7FCD70,X     ; Write the selected long WRAM byte.
```

### 07:F541

Restore caller status.

```asm
; Source    M   X   Instruction       Interpretation
07:F541   8   8   PLP               ; The caller cannot obtain the overlap from carry after this instruction.
```

### 07:F542

Representative word-index return.

```asm
; Source    M   X   Instruction       Interpretation
07:F542   8  16   RTS               ; Return with the widths saved by PHP.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-15.md`
- `docs/parity/native-code/x2/x2-event-06.md`
- `docs/parity/native-code/x2/x2-event-07.md`
- `docs/levels/x2-event-review.md`
- `XSharp.RomCompatibility/MMXCoreLoader.cs`
- `XSharp.Enemies.X2/X2EventScanner.cs`
- `docs/parity/native-code/x2/x2-shared-01d3ed.md`
- `docs/parity/native-code/x2/x2-actor-gas-pipe.md`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- MMXCoreLoader handles type-zero pickups and doors but has no $09 case for this group. Camera-band matching in X2EventScanner cannot establish the player snap. Preserve the player X fraction, all of Y and the seven low group flags in a host comparison.
- Check all three early gates and missing shape pointers. Use identical $06:E647 descriptors with half sizes eight to isolate the shared contact service. Edge contact at sixteen pixels on either axis is accepted. Seventeen is rejected. Check both input index widths, the complete caller status and the unchanged adjacent group byte.
- The matching second descriptor is a test input. The actual player shape changes with state. The periodic CPU command is intercepted, and the meaning of the latched bit in later consumers needs a live group trace.
