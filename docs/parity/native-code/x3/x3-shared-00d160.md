# X3 — Pause ride armor bits and independent two-row writes

$00:D160 (headerless file offset $005160). The last direct equipment pass before interrupt re-enable reads the low four bits of $1FD7 separately and in ascending order. It checks every bit even when earlier ones were clear. The upper nibble holds chip ownership and never gates these writes. Each match supplies a distinct destination and upper pair, then a shared lower pair. The routine relies on byte A/X, D zero, DBR=$06, binary addition and the VMAIN mode established by the previous exit display.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FD7 | 1 | Ride models in bits 0..3. The high bits are enhancement chips, verified separately by the capsule review. | `00:D162`, `00:D165`, `00:D16E`, `00:D171`, `00:D17A`, `00:D17D`, `00:D186`, `00:D189` |
| D zero | $10 | 2 | Base destination for the lower-row addition. | `00:D2B5`, `00:D2C1` |
| ROM bank $06 | $9F9A | 8 | Four little-endian destination words. The left edges are spaced three words apart. | `00:D2AF` |
| ROM bank $06 | $A008 | 8 | Four model-specific top-left words. | `00:D2B7` |
| I/O mirror | $2116 | 2 | Two destination writes per owned bit. | `00:D2B2`, `00:D2C7` |
| I/O mirror | $2118 | 2 | Four word writes per owned bit, in row-major order. | `00:D2BA`, `00:D2BE`, `00:D2CD`, `00:D2D1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CC65` | `3C D2` | `00` | `00:D23C` | `00:CC64` | Exit sets VMAIN. |
| `00:CC68` | `60 D1` | `00` | `00:D160` | `00:CC67` | Ride armor display. |
| `00:CC6B` | `6B DA 04` | encoded | `04:DA6B` | `00:CC6A` | Restore interrupt control. |
| `00:D16A` | `AD D2` | `00` | `00:D2AD` | `00:D169` | Bit zero. |
| `00:D176` | `AD D2` | `00` | `00:D2AD` | `00:D175` | Bit one. |
| `00:D182` | `AD D2` | `00` | `00:D2AD` | `00:D181` | Bit two. |
| `00:D18E` | `AD D2` | `00` | `00:D2AD` | `00:D18D` | Bit three. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9F9A` | `031F9A` | `00:D2AF` | 4 | 2 | 2 | 8 | Four destination words. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CC64

Opening order.

```asm
; Source    M   X   Instruction       Interpretation
00:CC64   8   8   JSR $D23C         ; Exit first. Its VMAIN=$80 setting survives the near return.
00:CC67   8   8   JSR $D160         ; Test all four ownership flags.
00:CC6A   8   8   JSL $04DA6B       ; Re-enable NMI afterwards.
00:CC6E   8   8   JSR $D485         ; Separate queued reserve scan.
```

### 00:D23C

Inherited I/O mode.

```asm
; Source    M   X   Instruction       Interpretation
00:D23C   8   8   LDA #$80
00:D23E   8   8   STA $2115         ; The ride pass itself never writes $2115.
```

### 00:D160

Four explicit byte tests.

```asm
; Source    M   X   Instruction       Interpretation
00:D160   8   8   LDX #$00          ; X is a byte displacement into each four-word table.
00:D162   8   8   LDA $1FD7
00:D165   8   8   BIT #$01          ; Bit zero chooses displacement zero.
00:D167   8   8   BEQ $00:D16C
00:D169   8   8   JSR $D2AD
00:D16C   8   8   INX               ; Advance by two whether a write occurred or not.
00:D16D   8   8   INX
00:D16E   8   8   LDA $1FD7
00:D171   8   8   BIT #$02          ; Bit one chooses displacement two.
00:D173   8   8   BEQ $00:D178
00:D175   8   8   JSR $D2AD
00:D178   8   8   INX
00:D179   8   8   INX
00:D17A   8   8   LDA $1FD7
00:D17D   8   8   BIT #$04          ; Bit two chooses displacement four.
00:D17F   8   8   BEQ $00:D184
00:D181   8   8   JSR $D2AD
00:D184   8   8   INX
00:D185   8   8   INX
00:D186   8   8   LDA $1FD7
00:D189   8   8   BIT #$08          ; Bit three chooses displacement six.
00:D18B   8   8   BEQ $00:D190
00:D18D   8   8   JSR $D2AD
00:D190   8   8   RTS               ; X=6, Y unchanged. If bit three was clear, Z is set by the last immediate BIT and N still reflects the flag byte. Otherwise the final lower word sets N/Z clear.
```

### 00:D2AD

One owned model.

```asm
; Source    M   X   Instruction       Interpretation
00:D2AD   8   8   REP #$20          ; Only widen A. M16 absolute stores reach consecutive ports.
00:D2AF  16   8   LDA $9F9A,X       ; Load the destination word and save it at D+$10.
00:D2B2  16   8   STA $2116
00:D2B5  16   8   STA $10
00:D2B7  16   8   LDA $A008,X       ; Load the model-dependent first word.
00:D2BA  16   8   STA $2118
00:D2BD  16   8   INC A
00:D2BE  16   8   STA $2118         ; Upper-right word follows the first numerically.
00:D2C1  16   8   LDA $10
00:D2C3  16   8   CLC
00:D2C4  16   8   ADC #$0020        ; Destination plus 32 words.
00:D2C7  16   8   STA $2116
00:D2CA  16   8   LDA #$2C95        ; Fixed lower pair independent of X.
00:D2CD  16   8   STA $2118
00:D2D0  16   8   INC A
00:D2D1  16   8   STA $2118
00:D2D4  16   8   SEP #$20          ; Return to byte A. Y and the outer displacement are intact.
00:D2D6   8   8   RTS               ; The destination addition leaves C and V clear for the four positions. If no model ran both flags survive unchanged.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00d415.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-capsule.md`
- `docs/parity/native-code/x3/x3-actor-4e.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuRaster.cs`

## Open questions

- Regression. Select all sixteen low-nibble combinations with the enhancement nibble set. Verify every destination reload, the order of the two rows, the four words per model, the final index and the conditional flag behavior.
- NativePauseMenu.GetNativePauseView derives RideArmorMask from the game context. X3PauseMenuRaster.Draw uses the same per-bit gate, top increment and fixed lower pair. It restores the managed element before drawing. The native pass does nothing for absent bits. Compare newly removed ownership against the preceding background construction before inferring stale display state.
- The test verifies CPU-side requests with inherited VMAIN semantics. Hardware increment timing and screen output remain open.
