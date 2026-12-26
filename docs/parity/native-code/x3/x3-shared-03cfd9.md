# X3 — Blizzard Buffalo entry prepares two disabled window channels

$03:CFD9 (headerless file offset $01CFD9). The admission path reaches this setup after the optional CPU command and before the stage $0C branch. It sets both window limits and the main mask, copies a pair of HDMA descriptors and their indirect lists, and clears each channel enable. The descriptors point directly into $7F:E000 and $7F:E007. They bypass the $0952 staging mechanism used by the Ride Armor station. D is the current boss, DBR=$06 and widths are eight bits at entry.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| PPU | $2126 | 4 | WH0 through WH3 set to 255, 0, 255, 0. | `03:CFDB`, `03:CFDE`, `03:CFE1`, `03:CFE4` |
| Low WRAM | $1F3F | 1 | Bit seven set by this entry. | `03:CFE9` |
| Low WRAM | $00C5 | 2 | Window selection shadows $22 and zero. | `03:CFEE`, `03:CFF1` |
| Low WRAM | $00C8 | 1 | OBJ and color selection shadow cleared. | `03:CFF4` |
| Low WRAM | $1FA9 | 1 | Main window mask $03 mirrored at $212E. | `03:CFF9`, `03:CFFC` |
| Low WRAM | $08ED | 14 | Two inactive channel descriptors, each with indirect bank $7F. | `03:D00B`, `03:D036`, `03:D039` |
| Bank $7F | $E000 | 14 | Lists at $E000 and $E007. Each specifies 224 lines of indirect byte reads if enabled. | `03:D017` |
| Bank $7F | $E100 | 242 | Left edge buffer filled with $FF through $E1F1. | `03:D021` |
| Bank $7F | $E200 | 242 | Right edge buffer filled with zero through $E2F1. | `03:D026` |
| Low WRAM | $0300 | 2 | First color word set to $7FF7. | `03:D031` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:C8DA` | `BC 84 00` | encoded | `00:84BC` | `03:C8D9` | Optional request. |
| `03:C8DE` | `D9 CF` | `03` | `03:CFD9` | `03:C8DD` | Window preparation. |
| `03:C8E1` | `CF D8 04` | encoded | `04:D8CF` | `03:C8E0` | Stage comparison. |
| `03:C8EC` | `DC B1 00` | encoded | `00:B1DC` | `03:C8EB` | Rematch handoff. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:EAAB` | `036AAB` | `03:D00B` | 14 | 1 | 1 | 14 | Two initially disabled indirect mode $40 records targeting $2126 and $2127. |
| `06:EAB9` | `036AB9` | `03:D017` | 14 | 1 | 1 | 14 | Two seven-byte HDMA lists. The left array starts at $7F:E100 and the right at $7F:E200. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:C8D1

Local continuation of the admitted encounter.

```asm
; Source    M   X   Instruction       Interpretation
03:C8D1   8   8   LDA $001F39
03:C8D5   8   8   BEQ $03:C8DD      ; Skip the optional CPU request if the gate is zero.
03:C8D7   8   8   LDA #$27
03:C8D9   8   8   JSL $0084BC
03:C8DD   8   8   JSR $CFD9         ; Window preparation runs on both paths.
03:C8E0   8   8   JSL $04D8CF
03:C8E4   8   8   BNE $03:C8EF      ; Only the stage comparison decides between returning and the handoff.
03:C8E6   8   8   LDA #$05
03:C8E8   8   8   STA $1F18
03:C8EB   8   8   JSL $00B1DC       ; Stage $0C hands off with $1F18=5.
03:C8EF   8   8   RTL
```

### 03:CFD9

Prepare horizontal bounds and two indirect channels.

```asm
; Source    M   X   Instruction       Interpretation
03:CFD9   8   8   LDA #$FF
03:CFDB   8   8   STA $2126         ; Set both left endpoints to 255 before clearing the two right endpoints.
03:CFDE   8   8   STA $2128
03:CFE1   8   8   STZ $2127
03:CFE4   8   8   STZ $2129
03:CFE7   8   8   LDA #$80
03:CFE9   8   8   TSB $1F3F         ; Claim only bit seven. The reviewed exit at $03:CD91 clears it.
03:CFEC   8   8   LDA #$22
03:CFEE   8   8   STA $00C5         ; Set window one for BG1 and BG2.
03:CFF1   8   8   STZ $00C6
03:CFF4   8   8   STZ $00C8
03:CFF7   8   8   LDA #$03
03:CFF9   8   8   STA $212E
03:CFFC   8   8   STA $1FA9         ; Mask these two layers in both the hardware register and its mirror.
03:CFFF   8   8   REP #$30
03:D001  16  16   PHB
03:D002  16  16   LDX #$EAAB
03:D005  16  16   LDY #$08ED
03:D008  16  16   LDA #$000D
03:D00B  16  16   MVN $06,$00       ; A=$000D moves fourteen bytes to $00:08ED. The two seven-byte descriptors cover channels three and two.
03:D00E  16  16   LDX #$EAB9
03:D011  16  16   LDY #$E000
03:D014  16  16   LDA #$000D
03:D017  16  16   MVN $06,$7F       ; Another fourteen bytes to $7F:E000. Each list has two $F0 control bytes followed by a zero terminator. Indirect addresses differ by $70 within each pair.
03:D01A  16  16   PLB               ; Restore the caller bank after both MVNs.
03:D01B  16  16   LDX #$00F0
03:D01E  16  16   LDA #$FFFF
03:D021  16  16   STA $7FE100,X     ; Write two $FF bytes on each of 121 descending word offsets, including zero.
03:D025  16  16   INC A             ; The increment wraps $FFFF to zero without changing carry.
03:D026  16  16   STA $7FE200,X     ; Write the matching zeros to the second array.
03:D02A  16  16   DEX
03:D02B  16  16   DEX
03:D02C  16  16   BPL $03:D01E
03:D02E  16  16   LDA #$7FF7
03:D031  16  16   STA $0300         ; Write one palette shadow word. This routine never sets the $A1 upload byte.
03:D034  16  16   SEP #$30
03:D036   8   8   STZ $08ED         ; Both live flags are cleared explicitly after the copies.
03:D039   8   8   STZ $08F4
03:D03C   8   8   RTS               ; RTS with B:A=$7FF7, X=$FE, Y=$0E, M8/X8 and entry D/DBR. N/Z clear, C/V preserved.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-0084bc.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-04d8cf.md`
- `docs/parity/native-code/x3/x3-shared-00850f.md`
- `docs/parity/native-code/x3/x3-event-07.md`
- `XSharp.Bosses.X3/Controllers/BlizzardBuffaloControl.cs`

## Open questions

- Regression. Seed nonzero descriptor live bytes. Test both optional-command paths and both stage comparisons. Check exact display stores, both copied lists, 242 initialized bytes per buffer and the untouched next bytes. In isolation, the relocated descriptor scanner must leave the channel mask zero.
- BlizzardBuffaloControl advances from Waiting through Loading and PreparingEntry. Those controller states do not establish the two channel enable times or the backdrop upload. The stage handoff and CPU command effects are separate from this initialization. A later activation and the rendered bounds remain unmeasured.
