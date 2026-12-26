# X3 — CPU opening line consumer, coordinate steps and the zero-key cache

$07:839E (headerless file offset $03839E). After request five this loop walks 54 records. The low byte of each ROM endpoint pair selects an initial coordinate pair in the CX4 window. Returned eight-byte records supply the sample count and two displacement words. The handoff at $07:846C (file $03846C) keeps eight mutable bytes for the current eight-pixel block. The routine commits the last block before the caller increments the pending-upload byte. D=0, DBR=$06 except during WRAM access, binary M8/X8 at entry.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Page zero | $06 | 2 | Aligned X and Y for the loaded block. Initial key zero does not force a first load. | `07:83A2`, `07:83A4`, `07:83EB`, `07:83F3`, `07:8470`, `07:8476` |
| Page zero | $0C | 2 | Segment count. Explicitly zero-extended. | `07:83A6`, `07:83A9`, `07:83AB`, `07:842E` |
| Page zero | $0E | 2 | A masked word receives the count, then only its low byte is decremented. | `07:83D1`, `07:83D4`, `07:841F` |
| Page zero | $10 | 8 | Two four-byte coordinate areas. The middle two bytes of each advance modulo 65536. | `07:83C3`, `07:83C5`, `07:83CA`, `07:83CC`, `07:8414`, `07:841B` |
| Page zero | $19 | 2 | X step in subpixels. | `07:83D9`, `07:8412` |
| Page zero | $1D | 2 | Y step in subpixels. | `07:83DE`, `07:8419` |
| Page zero | $20 | 8 | Selected row updated with clear and set masks. | `07:8404`, `07:840C`, `07:8436`, `07:8460`, `07:84C3`, `07:84E6` |
| Page zero | $2C | 2 | Current block offset. Zero also suppresses intermediate flush. | `07:839E`, `07:83A0`, `07:8434`, `07:847A`, `07:84BC` |
| CX4 window | $6000 + 16i | 16 | Returned initial point for the selected vertex. | `07:83C0`, `07:83C7` |
| CX4 window | $6600 + 8i | 8 | Byte count and unaligned step fields. | `07:83CE`, `07:83D6`, `07:83DB` |
| Bank $7E | $B000 + block | 1 | First of eight mutable bytes, spaced $40 apart. | `07:8438`, `07:8462`, `07:8480`, `07:84A3`, `07:84C0`, `07:84E3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:80E0` | `B2 26 7E` | encoded | `7E:26B2` | `07:80DF` | Relocated CX4 request. |
| `07:80E5` | `9E 83` | `07` | `07:839E` | `07:80E4` | Consume response. |
| `07:80EB` | `86 81` | `07` | `07:8186` | `07:80EA` | Opening phase update. |
| `07:80EE` | `B4 8B 00` | encoded | `00:8BB4` | `07:80ED` | Scroll publication. |
| `07:83F8` | `6C 84` | `07` | `07:846C` | `07:83F7` | Switch cache. |
| `07:846A` | `B2 83` | `07` | `07:83B2` | `07:8469` | Next pair. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B102` | `033102` | `07:809F` | 16 | 1 | 1 | 16 | Two sets of eight bit masks, copied into WRAM before this loop. |
| `06:B1FC` | `0331FC` | `07:83B5` | 54 | 2 | 2 | 108 | Pairs of one-byte vertex indices. The CPU uses the low byte after the word load. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:809D

Prepare the two mask tables once.

```asm
; Source    M   X   Instruction       Interpretation
07:809D   8   8   LDX #$0F
07:809F   8   8   LDA $B102,X       ; Copy sixteen bytes backwards. The first eight clear a selected bit and the next eight set the same bit.
07:80A2   8   8   STA $7EAF00,X     ; Place both arrays below the destination of the $2800-byte WRAM fill.
07:80A6   8   8   DEX
07:80A7   8   8   BPL $07:809F
```

### 07:80DF

Consumer ordering.

```asm
; Source    M   X   Instruction       Interpretation
07:80DF   8   8   JSL $7E26B2
07:80E3   8   8   CLI               ; Request five has returned before CPU IRQ is unmasked.
07:80E4   8   8   JSR $839E         ; Call the consumer before posting a new pending count.
07:80E7   8   8   INC $1FDD
07:80EA   8   8   JSR $8186         ; Advance the animation parameters only after the buffer is written.
07:80ED   8   8   JSL $008BB4
```

### 07:839E

Load each initial point and step the low coordinate bytes.

```asm
; Source    M   X   Instruction       Interpretation
07:839E   8   8   STZ $2C           ; Clear the cached index and coarse coordinates, leaving $20..27 as found.
07:83A0   8   8   STZ $2D
07:83A2   8   8   STZ $06
07:83A4   8   8   STZ $07
07:83A6   8   8   LDA $B1FA         ; Load the low count byte, 54, before widening.
07:83A9   8   8   STA $0C
07:83AB   8   8   STZ $0D
07:83AD   8   8   LDY #$00
07:83AF   8   8   TYX
07:83B0   8   8   REP #$30
07:83B2  16  16   PHX               ; Save the two independent table offsets and word status for this segment.
07:83B3  16  16   PHY
07:83B4  16  16   PHP
07:83B5  16  16   LDA $B1FC,X
07:83B8  16  16   AND #$00FF        ; Mask to the first vertex of the pair. Multiply the byte by sixteen.
07:83BB  16  16   ASL A
07:83BC  16  16   ASL A
07:83BD  16  16   ASL A
07:83BE  16  16   ASL A
07:83BF  16  16   TAX
07:83C0  16  16   LDA $6001,X       ; Select the X word at +1. The preceding two bytes in the direct page are cleared.
07:83C3  16  16   STZ $10
07:83C5  16  16   STA $12
07:83C7  16  16   LDA $6005,X       ; Similarly for the Y word at +5.
07:83CA  16  16   STZ $14
07:83CC  16  16   STA $16
07:83CE  16  16   LDA $6600,Y       ; Sample count is the low byte. A supplied zero becomes 256 iterations on this do-while loop.
07:83D1  16  16   AND #$00FF
07:83D4  16  16   STA $0E
07:83D6  16  16   LDA $6602,Y
07:83D9  16  16   STA $19           ; Store a word from the response record at +2.
07:83DB  16  16   LDA $6605,Y
07:83DE  16  16   STA $1D           ; Store the second word from +5. The final byte of each eight-byte record is unused here.
07:83E0  16  16   SEP #$30
07:83E2   8   8   PHB
07:83E3   8   8   LDA #$7E
07:83E5   8   8   PHA
07:83E6   8   8   PLB               ; Switch absolute references to bank $7E, retaining D=0.
07:83E7   8   8   LDA $12
07:83E9   8   8   AND #$F8
07:83EB   8   8   CMP $06
07:83ED   8   8   BNE $07:83F7      ; Compare aligned X and Y. A change calls the cache worker before updating either point coordinate.
07:83EF   8   8   LDA $16
07:83F1   8   8   AND #$F8
07:83F3   8   8   CMP $07
07:83F5   8   8   BEQ $07:83FA
07:83F7   8   8   JSR $846C
07:83FA   8   8   LDA $16           ; X selects one of eight cached rows using low Y bits.
07:83FC   8   8   AND #$07
07:83FE   8   8   TAX
07:83FF   8   8   LDA $12
07:8401   8   8   AND #$07
07:8403   8   8   TAY               ; Y selects the bit mask using low X bits.
07:8404   8   8   LDA $20,X
07:8406   8   8   AND $AF00,Y
07:8409   8   8   ORA $AF08,Y       ; Clear then set bit 7 minus the low three X bits. Other bits survive.
07:840C   8   8   STA $20,X
07:840E   8   8   REP #$21          ; Widen A and clear carry, leaving indexes narrow.
07:8410  16   8   LDA $11
07:8412  16   8   ADC $19           ; Advance the fractional and low integer X bytes as one 8.8 word. The byte at $13 does not participate.
07:8414  16   8   STA $11
07:8416  16   8   CLC
07:8417  16   8   LDA $15
07:8419  16   8   ADC $1D           ; Do the same for Y, independently of X carry.
07:841B  16   8   STA $15
07:841D  16   8   SEP #$20
07:841F   8   8   DEC $0E           ; Preceding SEP narrows A. The sample count is decremented as a byte.
07:8421   8   8   BNE $07:83E7
07:8423   8   8   PLB
07:8424   8   8   PLP               ; PLB restored $06. PLP now restores word A and word indexes before pulling the saved offsets.
```

### 07:8425

Advance both tables and force a final write.

```asm
; Source    M   X   Instruction       Interpretation
07:8425  16  16   PLA               ; Pull the saved response offset through A and add eight before copying it into Y.
07:8426  16  16   CLC
07:8427  16  16   ADC #$0008
07:842A  16  16   TAY
07:842B  16  16   PLX
07:842C  16  16   INX               ; The ROM pair offset advances by two.
07:842D  16  16   INX
07:842E  16  16   DEC $0C           ; Decrement the segment count as a word.
07:8430  16  16   BNE $07:8469
07:8432  16  16   SEP #$20
07:8434   8  16   LDX $2C           ; Use the last block index even when zero. The writes here are explicitly long.
07:8436   8  16   LDA $20
07:8438   8  16   STA $7EB000,X     ; Eight bytes separated by $40. No write to the adjacent odd byte.
07:843C   8  16   LDA $21
07:843E   8  16   STA $7EB040,X
07:8442   8  16   LDA $22
07:8444   8  16   STA $7EB080,X
07:8448   8  16   LDA $23
07:844A   8  16   STA $7EB0C0,X
07:844E   8  16   LDA $24
07:8450   8  16   STA $7EB100,X
07:8454   8  16   LDA $25
07:8456   8  16   STA $7EB140,X
07:845A   8  16   LDA $26
07:845C   8  16   STA $7EB180,X
07:8460   8  16   LDA $27
07:8462   8  16   STA $7EB1C0,X
07:8466   8  16   SEP #$30
07:8468   8   8   RTS               ; M8/X8, X low=last block index low, Y low=$B0 from 54 times eight. N/Z reflect cached row seven and C/V are clear from the final offset addition. D and DBR restored.
```

### 07:8469

Another segment.

```asm
; Source    M   X   Instruction       Interpretation
07:8469  16  16   JMP $83B2         ; Long backward loop in the same program bank. Keep the existing cache across segments.
```

### 07:846C

Cache handoff in bank $7E.

```asm
; Source    M   X   Instruction       Interpretation
07:846C   8   8   LDA $12
07:846E   8   8   AND #$F8
07:8470   8   8   STA $06           ; Remember aligned X and Y for equality on the next sample.
07:8472   8   8   LDA $16
07:8474   8   8   AND #$F8
07:8476   8   8   STA $07
07:8478   8   8   REP #$10
07:847A   8  16   LDX $2C
07:847C   8  16   BEQ $07:84A6      ; A previous index of zero suppresses the intermediate write. Zero is also the index for the top-left block.
07:847E   8  16   LDA $20
07:8480   8  16   STA $B000,X       ; Flush eight rows at offsets $00,$40,...,$1C0 from the old block.
07:8483   8  16   LDA $21
07:8485   8  16   STA $B040,X
07:8488   8  16   LDA $22
07:848A   8  16   STA $B080,X
07:848D   8  16   LDA $23
07:848F   8  16   STA $B0C0,X
07:8492   8  16   LDA $24
07:8494   8  16   STA $B100,X
07:8497   8  16   LDA $25
07:8499   8  16   STA $B140,X
07:849C   8  16   LDA $26
07:849E   8  16   STA $B180,X
07:84A1   8  16   LDA $27
07:84A3   8  16   STA $B1C0,X
07:84A6   8  16   REP #$20
07:84A8  16  16   LDA $06
07:84AA  16  16   LSR A
07:84AB  16  16   LSR A
07:84AC  16  16   AND #$00FE        ; Horizontal displacement is two times floor(X divided by eight). Aligned Y contributes no bits here.
07:84AF  16  16   STA $02
07:84B1  16  16   LDA $06
07:84B3  16  16   LSR A
07:84B4  16  16   LSR A
07:84B5  16  16   AND #$FFC0        ; Vertical displacement is $200 times floor(Y divided by eight).
07:84B8  16  16   CLC
07:84B9  16  16   ADC $02
07:84BB  16  16   TAY
07:84BC  16  16   STY $2C           ; Save their sum. The routine has no explicit bounds check against $2800.
07:84BE  16  16   SEP #$20
07:84C0   8  16   LDA $B000,Y       ; Load eight bytes from the new block into the cache. Use the same spacing as the writes.
07:84C3   8  16   STA $20
07:84C5   8  16   LDA $B040,Y
07:84C8   8  16   STA $21
07:84CA   8  16   LDA $B080,Y
07:84CD   8  16   STA $22
07:84CF   8  16   LDA $B0C0,Y
07:84D2   8  16   STA $23
07:84D4   8  16   LDA $B100,Y
07:84D7   8  16   STA $24
07:84D9   8  16   LDA $B140,Y
07:84DC   8  16   STA $25
07:84DE   8  16   LDA $B180,Y
07:84E1   8  16   STA $26
07:84E3   8  16   LDA $B1C0,Y
07:84E6   8  16   STA $27
07:84E8   8  16   SEP #$10          ; Narrow indexes again. The caller replaces X and Y before each bit update.
07:84EA   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-0088a2.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-008bb4.md`
- `docs/parity/native-code/x3/x3-service-7e26a0.md`
- `XSharpShared/Engine/Parity/X2Cx4Geometry.cs`
- `XSharp/Engine/Demos/X3StageOpening.cs`

## Open questions

- Regression. Keep all 54 segments active with synthetic initial points. Exercise a zero count, fractional steps across a block, a first sample in the zero block, repeated visits and synthetic Y=159, 160 and 255. The last even byte for X=255 and Y=159 is $7E:D7FE. Y=160 reaches beyond the programmed clear span.
- The earlier X2Cx4Geometry heading and polar velocity calculations do not specify these projected samples. X3StageOpening concerns the stage READY path. Use the observed $07:80E4 boundary and the separate $1FDD IRQ pass for any future opening comparison.
- The zero-key and out-of-range cases are structural tests. They do not establish that an actual device response uses those values. Projection, device timing, resulting pixels and first-block cache contents during a normal recording are pending.
