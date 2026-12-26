# X2 — Opening scroll shadows and their six ordered register pairs

Entry `$00:8DF8` at file offset `$000DF8` in the unheadered image. The near entry and the far wrapper at $00:8DF4 (file $000DF4) copy the middle two bytes of each of six four-byte accumulators into twelve contiguous low WRAM bytes. Each horizontal word precedes its vertical companion. The normal callers have D=0, DBR=$06 and M8/X8. All body operands are absolute and use a bank with the low RAM mirror. There is no rounding, range check or PPU access. The return forces M8 and leaves the index size, both indexes, D, DBR, C and V alone. B:A, N and Z retain the sixth word and its 16-bit load flags.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Opening accumulators | $09D9 | 2 | Layer 1 horizontal integer part. The adjacent outer bytes are ignored. | `00:8DFA` |
| Low WRAM | $00B5 | 2 | Layer 1 horizontal shadow for both writes to $210D. | `00:8DFD` |
| Opening accumulators | $09DD | 2 | Layer 1 vertical integer part. The adjacent outer bytes are ignored. | `00:8E00` |
| Low WRAM | $00B7 | 2 | Layer 1 vertical shadow for both writes to $210E. | `00:8E03` |
| Opening accumulators | $09E1 | 2 | Layer 2 horizontal integer part. The adjacent outer bytes are ignored. | `00:8E06` |
| Low WRAM | $00B9 | 2 | Layer 2 horizontal shadow for both writes to $210F. | `00:8E09` |
| Opening accumulators | $09E5 | 2 | Layer 2 vertical integer part. The adjacent outer bytes are ignored. | `00:8E0C` |
| Low WRAM | $00BB | 2 | Layer 2 vertical shadow for both writes to $2110. | `00:8E0F` |
| Opening accumulators | $09E9 | 2 | Layer 3 horizontal integer part. The adjacent outer bytes are ignored. | `00:8E12` |
| Low WRAM | $00BD | 2 | Layer 3 horizontal shadow for both writes to $2111. | `00:8E15` |
| Opening accumulators | $09ED | 2 | Layer 3 vertical integer part. The adjacent outer bytes are ignored. | `00:8E18` |
| Low WRAM | $00BF | 2 | Layer 3 vertical shadow for both writes to $2112. | `00:8E1B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8BE6` | `F8 8D` | `00` | `00:8DF8` | `00:8BE5` | Publish the integer words before the Start guard and yield. |
| `07:80EF` | `F4 8D 00` | encoded | `00:8DF4` | `07:80EE` | Enter the same copy with a long return address. |
| `00:8DF5` | `F8 8D` | `00` | `00:8DF8` | `00:8DF4` | Push a near return to $8DF7. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8BE5

Near call after updating both opening records.

```asm
; Source    M   X   Instruction       Interpretation
00:8BE5   8   8   JSR $8DF8         ; Publish the integer words before the Start guard and yield.
```

### 07:80EE

Far call after the transform update at $07:80EB.

```asm
; Source    M   X   Instruction       Interpretation
07:80EE   8   8   JSL $008DF4       ; Enter the same copy with a long return address.
```

### 00:8DF4

Far adapter with no status save.

```asm
; Source    M   X   Instruction       Interpretation
00:8DF4   8   8   JSR $8DF8         ; Push a near return to $8DF7.
00:8DF7   8   8   RTL               ; Consume the original long return address.
```

### 00:8DF8

Transfer the three pairs, independent of the current direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:8DF8   8   8   REP #$20          ; Force 16-bit A. X and Y are unused.
00:8DFA  16   8   LDA $09D9         ; Skip the fractional byte at $09D8 and the fourth byte at $09DB.
00:8DFD  16   8   STA $00B5         ; First horizontal register pair, consumed through $210D.
00:8E00  16   8   LDA $09DD
00:8E03  16   8   STA $00B7         ; First vertical pair for $210E.
00:8E06  16   8   LDA $09E1
00:8E09  16   8   STA $00B9         ; Second horizontal pair for $210F.
00:8E0C  16   8   LDA $09E5
00:8E0F  16   8   STA $00BB         ; Second vertical pair for $2110.
00:8E12  16   8   LDA $09E9
00:8E15  16   8   STA $00BD         ; Third horizontal pair for $2111.
00:8E18  16   8   LDA $09ED         ; Set N and Z from the entire final vertical word.
00:8E1B  16   8   STA $00BF         ; Third vertical pair for $2112.
00:8E1E  16   8   SEP #$20          ; Switch to byte A without testing its low byte.
00:8E20   8   8   RTS               ; Return to the local caller or to the wrapper.
```

## Sources

- `docs/parity/native-code/x2/x2-shared-008c80.md`
- `docs/parity/native-code/x2/x2-shared-00885b.md`
- `docs/parity/native-code/x2/x2-actor-6c.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `docs/parity/native-code/x2/x2-service-07d081.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `tools/parity/test_x2_scene_services.py`
- `tools/parity/test_x2_bank00_services.py`

## Open questions

- BackgroundFollow.Advance tracks one vector under checkpoint and hold policies. This opening service publishes three independent pairs as one sequence of stores. The gameplay player layout at $09D8 does not apply in this scene.
- The ROM regression uses both call sites, distinct guard bytes in each source record, a nonzero direct page and 16-bit index preservation. After the reset copy, entering $7E:2043 and $7E:251E separately writes the same twelve values to $210D through $2112 in low then high order.
- Interrupt publication is conditional. Measure which consumer runs and whether any work intervenes before each display change. CPU store order alone does not establish scanline timing or the final scroll latches. Other cartridge revisions need independent caller evidence.
