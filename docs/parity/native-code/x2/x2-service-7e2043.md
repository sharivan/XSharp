# X2 — NMI object and palette DMA with seven HDMA descriptors

The X2 reset copy maps ROM $08:8000..85DD to $7E:2000..25DD. All blocks in bank $08 below show source addresses. Relative branches there map to the same offset minus $6000 in bank $7E and the absolute JSR words already contain their runtime offsets. NMI establishes D = 0, DBR = $06, binary arithmetic and byte registers before its display dispatch. The $7E:2043 service always transfers 544 OAM bytes once entered. It then consumes either a full 512-byte palette request at $00A1 or a 96-byte request at $00A2. The full transfer clears both flags. Next it writes the cached display registers and builds the HDMA mask from seven records in descending channel order, reserving channel zero. Separate bank-zero helpers preserve exactly those records and the 80-byte staging area. A change to the WRAM palette buffer alone does not establish when the visible palette changes.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F6A | 2 | A zero word selects $00:6000. Any nonzero word selects $7F:C040. This consumer uses a full word even though the staging path tests a byte. | `08:8061`, `08:8064`, `08:8066`, `08:8069` |
| OAM source bus address | $00:6000 or $7F:C040 | 544 | One contiguous DMA source. The last byte is $00:621F or $7F:C25F respectively. Selection affects only bank and offset. | `08:8059`, `08:805C`, `08:8066`, `08:806B`, `08:806E` |
| DMA channel zero | $4300 | 1 | Mode zero remains in effect across the object transfer and whichever palette transfer is taken. | `08:8045` |
| DMA channel zero | $4301 | 1 | Destination port selector. $04 writes $2104 for OAM. $22 writes $2122 for the two alternative palette copies. | `08:8053`, `08:8082`, `08:80A5` |
| DMA channel zero | $4302..4304 | 3 | A 16-bit offset and a separate bank byte form the incrementing DMA source. The bank is explicitly zeroed after the object copy. | `08:806B`, `08:806E`, `08:8076`, `08:8088`, `08:80AB` |
| DMA channel zero | $4305..4306 | 2 | Unsigned byte count. The object, full palette and partial palette copies use $0220, $0200 and $0060 in that order of tests. | `08:8059`, `08:808E`, `08:80B1` |
| Direct page, D = 0 | +$A1 | 1 | Nonzero requests the entire palette. A completed full upload clears both request bytes before the partial test. | `08:8079`, `08:807B`, `08:8096`, `08:8098` |
| Direct page, D = 0 | +$A2 | 1 | Nonzero requests only indices $90 through $BF when the first request was zero. Both completion paths clear it. | `08:8098`, `08:809A`, `08:809C`, `08:80B9` |
| Low WRAM | $0300..04FF | 512 | Full palette staging buffer. The 96-byte subrange $0420..047F begins at color index $90 and ends at $BF. | `08:8088`, `08:808E`, `08:80A0`, `08:80AB`, `08:80B1` |
| Direct page, D = 0 | +$B5..C0 | 12 | Six sequential low and high byte pairs, horizontal then vertical for BG1, BG2 and BG3. Each pair is written twice to the same register address using separate byte stores. | `08:80BE`, `08:80C0`, `08:80C5`, `08:80CA`, `08:80D4`, `08:80DE`, `08:80E8`, `08:80F2` |
| Direct page, D = 0 | +$CB..CD | 3 | Bytes used to program fixed color. The code ORs $20, $40 and $80 respectively, without clearing any other source bits. | `08:811A`, `08:8121`, `08:8128` |
| Low WRAM | $1F75 | 1 | Nonzero duplicates four bytes from $0992..0995 to $0973..0976 and $0978..097B before the descriptor loop. | `08:813D`, `08:8140`, `08:8147`, `08:814A`, `08:8150`, `08:8153` |
| Low WRAM | $08D1..0901 | 49 | Seven records in channel order 7 down to 1. Record index i uses register base $4300 + $10 * (7 - i). The save helper clears only the first two bytes of each record. | `08:815E`, `08:818F`, `08:8194`, `08:8197`, `00:C6CD`, `00:C6DD`, `00:C6EF` |
| HDMA descriptor at $08D1 + 7 * i, i = 0..6 | +$00 | 1 | Zero skips all register writes for this channel. Any nonzero value contributes one set bit to the software mask. | `08:815E`, `08:8161`, `08:8163`, `08:818A`, `08:818B` |
| HDMA descriptor at $08D1 + 7 * i, i = 0..6 | +$01 | 1 | Transfer control byte copied unchanged to channel register +0. | `08:8166`, `08:8169` |
| HDMA descriptor at $08D1 + 7 * i, i = 0..6 | +$02 | 1 | Destination B-bus register selector copied to channel register +1. | `08:816C`, `08:816F` |
| HDMA descriptor at $08D1 + 7 * i, i = 0..6 | +$03..05 | 3 | Low address, high address and bank of the HDMA table, written to channel registers +2, +3 and +4. The loop does not dereference or bounds-check this address. | `08:8175`, `08:817B`, `08:8181` |
| HDMA descriptor at $08D1 + 7 * i, i = 0..6 | +$06 | 1 | Indirect data bank byte copied to register +7. Its effect depends on transfer control. | `08:8184`, `08:8187` |
| Direct page, D = 0 | +$C4 | 1 | Software HDMA enable mask. Bit n corresponds to channel n for n = 1..7. Bit 0 is forced to zero by the last rotate. | `08:8158`, `08:818B`, `08:819A`, `08:8314`, `08:8316` |
| Low WRAM | $0952..09A1 | 80 | Staged HDMA bytes. The gated caller copies these to $0902..0951 when the mask is nonzero. The backup helpers operate on the staging area. | `08:831D`, `08:8320`, `08:8326`, `00:C6D9`, `00:C712` |
| Bank $7F | $B600..B630 | 49 | Saved copy of the seven complete HDMA records, restored in ascending address order. | `00:C6CD`, `00:C706` |
| Bank $7F | $B680..B6CF | 80 | Saved copy of the staged area. Restoring it does not directly change the active $0902 area. | `00:C6D9`, `00:C712` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:830C` | `43 20` | `7E` | `7E:2043` | `08:830B` | ROM source of the JSR operand. The copied word at $7E:230C uses program bank $7E. Its target corresponds to source $08:8043. |
| `08:8340` | `43 20` | `7E` | `7E:2043` | `08:833F` | Second relocated JSR operand at $7E:2340. This caller bypasses the two-byte gate. |
| `00:C105` | `C0 C6` | `00` | `00:C6C0` | `00:C104` | Bank-zero near call to save the seven descriptors and staging bytes. |
| `00:C3A0` | `F9 C6` | `00` | `00:C6F9` | `00:C39F` | Bank-zero near call to restore the saved records and staging area. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:8303

Frame dispatcher offsets 0 and 2 share a gate before the service.

Executed from `7E:2303` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8303  7E:2303   8   8   LDA $09CE         ; Read the pending frame byte in low WRAM. The relocated NMI prologue selected D = 0, DBR = $06 and byte widths.
08:8306  7E:2306   8   8   ORA $09D0         ; Combine the second gate without modifying either byte.
08:8309  7E:2309   8   8   BNE $08:832B      ; A nonzero result skips the transfer group and the subsequent $C4 publication.
08:830B  7E:230B   8   8   JSR $2043         ; At $7E:230B the 16-bit operand resolves in program bank $7E, reaching the copy of $08:8043.
```

### 08:833F

The offset 4 dispatcher path enters without this pair of tests.

Executed from `7E:233F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:833F  7E:233F   8   8   JSR $2043         ; The same JSR word now resides at $7E:2340. This caller also supplies M8 and X8.
```

### 08:8043

Initialize channel zero and start the object attribute memory transfer.

Executed from `7E:2043` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8043  7E:2043   8   8   REP #$10          ; Runtime $7E:2043. Preserve the byte accumulator while widening X and Y to sixteen bits.
08:8045  7E:2045   8  16   STZ $4300         ; DMAP0 = 0 selects an incrementing source and one fixed destination port.
08:8048  7E:2048   8  16   STZ $4304         ; Clear the source bank register. Both address bytes for OAM are cleared next.
08:804B  7E:204B   8  16   STZ $2102         ; Set OAMADDL to zero.
08:804E  7E:204E   8  16   STZ $2103         ; Clear OAMADDH, including priority rotation.
08:8051  7E:2051   8  16   LDA #$04
08:8053  7E:2053   8  16   STA $4301         ; BBAD0 = $04 targets OAMDATA at $2104.
08:8056  7E:2056   8  16   LDY #$0220
08:8059  7E:2059   8  16   STY $4305         ; Write the 16-bit byte count $0220 to $4305..4306.
08:805C  7E:205C   8  16   LDY #$6000        ; Default to bus address $00:6000.
08:805F  7E:205F   8  16   LDA #$00
08:8061  7E:2061   8  16   LDX $1F6A         ; LDX reads the word at $1F6A..1F6B. The staging test at $00:D2AF uses an eight-bit LDA.
08:8064  7E:2064   8  16   BEQ $08:806B      ; A zero word keeps the default source.
08:8066  7E:2066   8  16   LDY #$C040        ; Any nonzero word selects $7F:C040 instead.
08:8069  7E:2069   8  16   LDA #$7F
08:806B  7E:206B   8  16   STY $4302         ; Program both offset bytes in $4302..4303.
08:806E  7E:206E   8  16   STA $4304         ; Program the selected source bank.
08:8071  7E:2071   8  16   LDA #$01
08:8073  7E:2073   8  16   STA $420B         ; Start channel zero with MDMAEN bit 0. This write is unconditional once the service starts.
08:8076  7E:2076   8  16   STZ $4304         ; Reset the DMA source bank to $00 for either palette transfer.
```

### 08:8079

Runtime $7E:2079 consumes the full palette request first.

Executed from `7E:2079` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8079  7E:2079   8  16   LDA $A1           ; Check only the low byte at direct-page $A1. The stage palette loader at $00:B236 can increment a word here.
08:807B  7E:207B   8  16   BEQ $08:809A      ; Zero falls through to the separate test at $7E:209A.
08:807D  7E:207D   8  16   STZ $2121         ; Set CGADD to color index zero.
08:8080  7E:2080   8  16   LDA #$22
08:8082  7E:2082   8  16   STA $4301         ; Point channel zero at CGDATA, port $2122. Mode zero remains in effect.
08:8085  7E:2085   8  16   LDY #$0300
08:8088  7E:2088   8  16   STY $4302         ; Use $00:0300 as the start of the full palette buffer.
08:808B  7E:208B   8  16   LDY #$0200
08:808E  7E:208E   8  16   STY $4305         ; Set the transfer count to $0200 bytes, covering 256 two-byte colors.
08:8091  7E:2091   8  16   LDA #$01
08:8093  7E:2093   8  16   STA $420B         ; Start the transfer before clearing the flags.
08:8096  7E:2096   8  16   STZ $A1           ; Consume the full request.
08:8098  7E:2098   8  16   STZ $A2           ; Also clear the partial request, so the subsequent test skips its copy.
```

### 08:809A

Runtime $7E:209A checks the partial palette request.

Executed from `7E:209A` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:809A  7E:209A   8  16   LDA $A2           ; Read the distinct byte at direct-page $A2.
08:809C  7E:209C   8  16   BEQ $08:80BB      ; Zero skips the partial copy. When both were set on entry the full path already cleared this byte.
08:809E  7E:209E   8  16   LDA #$90
08:80A0  7E:20A0   8  16   STA $2121         ; CGADD = $90 selects color index 144.
08:80A3  7E:20A3   8  16   LDA #$22
08:80A5  7E:20A5   8  16   STA $4301         ; Target the same $2122 data port.
08:80A8  7E:20A8   8  16   LDY #$0420
08:80AB  7E:20AB   8  16   STY $4302         ; Source $00:0420 is $0300 plus twice $90.
08:80AE  7E:20AE   8  16   LDY #$0060
08:80B1  7E:20B1   8  16   STY $4305         ; Set the count to $0060 bytes, covering color indices $90..BF inclusive.
08:80B4  7E:20B4   8  16   LDA #$01
08:80B6  7E:20B6   8  16   STA $420B         ; Start channel zero with the bank left at zero by the OAM tail.
08:80B9  7E:20B9   8  16   STZ $A2           ; Consume the partial request.
```

### 08:80BB

Disable HDMA and publish the six scroll pairs.

Executed from `7E:20BB` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:80BB  7E:20BB   8  16   STZ $420C         ; Clear HDMAEN before preparing the new register values and channel settings.
08:80BE  7E:20BE   8  16   LDA $B5
08:80C0  7E:20C0   8  16   STA $210D         ; Write $B5 then $B6 to the same BG1 horizontal scroll port.
08:80C3  7E:20C3   8  16   LDA $B6
08:80C5  7E:20C5   8  16   STA $210D
08:80C8  7E:20C8   8  16   LDA $B7
08:80CA  7E:20CA   8  16   STA $210E         ; The next two byte writes publish $B7 and $B8 to BG1 vertical scroll.
08:80CD  7E:20CD   8  16   LDA $B8
08:80CF  7E:20CF   8  16   STA $210E
08:80D2  7E:20D2   8  16   LDA $B9
08:80D4  7E:20D4   8  16   STA $210F         ; Publish $B9 and $BA to BG2 horizontal scroll.
08:80D7  7E:20D7   8  16   LDA $BA
08:80D9  7E:20D9   8  16   STA $210F
08:80DC  7E:20DC   8  16   LDA $BB
08:80DE  7E:20DE   8  16   STA $2110         ; Publish $BB and $BC to BG2 vertical scroll.
08:80E1  7E:20E1   8  16   LDA $BC
08:80E3  7E:20E3   8  16   STA $2110
08:80E6  7E:20E6   8  16   LDA $BD
08:80E8  7E:20E8   8  16   STA $2111         ; Publish $BD and $BE to BG3 horizontal scroll.
08:80EB  7E:20EB   8  16   LDA $BE
08:80ED  7E:20ED   8  16   STA $2111
08:80F0  7E:20F0   8  16   LDA $BF
08:80F2  7E:20F2   8  16   STA $2112         ; Publish $BF and $C0 to BG3 vertical scroll. Each low and high byte pair uses one port.
08:80F5  7E:20F5   8  16   LDA $C0
08:80F7  7E:20F7   8  16   STA $2112
```

### 08:80FA

Write background, color math, window and fixed-color register shadows.

Executed from `7E:20FA` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:80FA  7E:20FA   8  16   LDA $CF
08:80FC  7E:20FC   8  16   STA $2105         ; Send $CF to BGMODE.
08:80FF  7E:20FF   8  16   LDA $C9
08:8101  7E:2101   8  16   STA $2130         ; Send $C9 to CGWSEL.
08:8104  7E:2104   8  16   LDA $CA
08:8106  7E:2106   8  16   STA $2131         ; Send $CA to CGADSUB.
08:8109  7E:2109   8  16   LDA $C5
08:810B  7E:210B   8  16   STA $2123         ; The window selectors at $2123..2125 receive $C5, $C6 and $C8 in that order.
08:810E  7E:210E   8  16   LDA $C6
08:8110  7E:2110   8  16   STA $2124
08:8113  7E:2113   8  16   LDA $C8
08:8115  7E:2115   8  16   STA $2125
08:8118  7E:2118   8  16   LDA $CB
08:811A  7E:211A   8  16   ORA #$20          ; Set red select before writing $CB to COLDATA. The source is not masked here.
08:811C  7E:211C   8  16   STA $2132
08:811F  7E:211F   8  16   LDA $CC
08:8121  7E:2121   8  16   ORA #$40          ; Force green select for $CC.
08:8123  7E:2123   8  16   STA $2132
08:8126  7E:2126   8  16   LDA $CD
08:8128  7E:2128   8  16   ORA #$80          ; Force blue select for $CD.
08:812A  7E:212A   8  16   STA $2132
08:812D  7E:212D   8  16   LDA $CE
08:812F  7E:212F   8  16   STA $2109         ; Set BG3SC from $CE.
08:8132  7E:2132   8  16   LDA $C7
08:8134  7E:2134   8  16   STA $210C         ; Set BG34NBA from $C7.
08:8137  7E:2137   8  16   LDA $1FAC
08:813A  7E:213A   8  16   STA $2106         ; Copy $1FAC to MOSAIC.
```

### 08:813D

Optionally duplicate two words in the HDMA staging area.

Executed from `7E:213D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:813D  7E:213D   8  16   LDA $1F75
08:8140  7E:2140   8  16   BEQ $08:8156      ; Zero skips the copies and reaches the same byte-width setup.
08:8142  7E:2142   8  16   REP #$20          ; Use word loads and stores for the four bytes of source data.
08:8144  7E:2144  16  16   LDA $0992
08:8147  7E:2147  16  16   STA $0973         ; Write the word at $0992 to $0973.
08:814A  7E:214A  16  16   STA $0978         ; Write the same word at $0978, five bytes after the first destination.
08:814D  7E:214D  16  16   LDA $0994
08:8150  7E:2150  16  16   STA $0975         ; Write the word at $0994 to $0975.
08:8153  7E:2153  16  16   STA $097A         ; Finish the second copy at $097A..097B.
```

### 08:8156

Prepare a seven-record pass. The listing shows entry after the optional copy.

Executed from `7E:2156` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8156  7E:2156  16  16   SEP #$30          ; Force M8 and X8. The skipped-copy path can enter with M8 and X16.
08:8158  7E:2158   8   8   STZ $C4           ; Discard the previous software HDMA mask.
08:815A  7E:215A   8   8   LDX #$00          ; X begins at zero and increases by seven per record.
08:815C  7E:215C   8   8   LDY #$70          ; Y begins at $70, selecting channel 7.
08:815E  7E:215E   8   8   LDA $08D1,X       ; Test the first byte of the current descriptor.
08:8161  7E:2161   8   8   BNE $08:8166      ; Any nonzero byte activates the descriptor.
08:8163  7E:2163   8   8   CLC               ; An unused descriptor contributes a zero bit.
08:8164  7E:2164   8   8   BRA $08:818B      ; Skip all six hardware writes for this channel.
```

### 08:8166

Publish an enabled descriptor to the selected HDMA channel.

Executed from `7E:2166` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8166  7E:2166   8   8   LDA $08D2,X
08:8169  7E:2169   8   8   STA $4300,Y       ; Copy record byte 1 to DMAPn.
08:816C  7E:216C   8   8   LDA $08D3,X
08:816F  7E:216F   8   8   STA $4301,Y       ; Copy byte 2 to BBADn.
08:8172  7E:2172   8   8   LDA $08D4,X
08:8175  7E:2175   8   8   STA $4302,Y       ; Copy byte 3 to A1TnL.
08:8178  7E:2178   8   8   LDA $08D5,X
08:817B  7E:217B   8   8   STA $4303,Y       ; Copy byte 4 to A1TnH.
08:817E  7E:217E   8   8   LDA $08D6,X
08:8181  7E:2181   8   8   STA $4304,Y       ; Copy byte 5 to A1Bn.
08:8184  7E:2184   8   8   LDA $08D7,X
08:8187  7E:2187   8   8   STA $4307,Y       ; Copy byte 6 to DASBn, skipping registers +5 and +6.
08:818A  7E:218A   8   8   SEC               ; An enabled record contributes a one to the mask.
```

### 08:818B

Shift enable bits in descending channel order, then leave bit zero clear.

Executed from `7E:218B` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:818B  7E:218B   8   8   ROL $C4           ; Rotate the descriptor carry into bit zero. Record zero eventually reaches bit seven.
08:818D  7E:218D   8   8   TXA
08:818E  7E:218E   8   8   CLC
08:818F  7E:218F   8   8   ADC #$07          ; Advance the software cursor by seven bytes.
08:8191  7E:2191   8   8   TAX
08:8192  7E:2192   8   8   TYA
08:8193  7E:2193   8   8   SEC
08:8194  7E:2194   8   8   SBC #$10          ; Subtract $10 to move down one hardware channel.
08:8196  7E:2196   8   8   TAY
08:8197  7E:2197   8   8   BNE $08:815E      ; TYA and subtraction prepare the value copied by TAY. Repeat until Y reaches zero, so the last descriptor starts at $08FB.
08:8199  7E:2199   8   8   CLC               ; Supply a final zero bit for channel 0.
08:819A  7E:219A   8   8   ROL $C4           ; Align bits 7 through 1 with the corresponding channels. The result is still in WRAM.
08:819C  7E:219C   8   8   RTS               ; Return in M8 and X8 to the subsequent VRAM transfer call.
```

### 08:8314

After the other transfer calls, the shared caller publishes the freshly built mask.

Executed from `7E:2314` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8314  7E:2314   8   8   LDA $C4           ; Read the software mask after the intervening $7E:219D and $7E:2388 calls.
08:8316  7E:2316   8   8   STA $420C         ; Send the mask to HDMAEN. The store preserves Z from the load.
08:8319  7E:2319   8   8   BEQ $08:832B      ; A zero mask skips the staging copy.
08:831B  7E:231B   8   8   REP #$30          ; Use word registers for the block move.
08:831D  7E:231D  16  16   LDX #$0952
08:8320  7E:2320  16  16   LDY #$0902
08:8323  7E:2323  16  16   LDA #$004F        ; MVN consumes count minus one. Here $004F means 80 bytes.
08:8326  7E:2326  16  16   MVN $00,$00       ; Copy $00:0952..09A1 to $00:0902..0951 in ascending order. DBR becomes $00.
08:8329  7E:2329  16  16   SEP #$30          ; Restore byte widths.
```

### 00:C102

A separate bank-zero caller saves and disables the descriptors.

```asm
; Source    M   X   Instruction       Interpretation
00:C102  16  16   SEP #$30          ; The surrounding word stores end with an explicit switch to byte widths.
00:C104   8   8   JSR $C6C0         ; Call the save helper in program bank zero.
```

### 00:C6C0

Preserve the descriptors and staging bytes before clearing all channel heads.

```asm
; Source    M   X   Instruction       Interpretation
00:C6C0   8   8   PHP               ; Save the caller status for the return.
00:C6C1   8   8   REP #$30          ; Set 16-bit accumulator and index registers for MVN.
00:C6C3  16  16   PHB               ; Save DBR since each move changes it to the destination bank.
00:C6C4  16  16   LDX #$08D1
00:C6C7  16  16   LDY #$B600
00:C6CA  16  16   LDA #$0030        ; Count minus one $0030 covers exactly seven seven-byte records.
00:C6CD  16  16   MVN $00,$7F       ; Move $00:08D1..0901 to $7F:B600..B630. MVN encodes the destination bank first.
00:C6D0  16  16   LDX #$0952
00:C6D3  16  16   LDY #$B680
00:C6D6  16  16   LDA #$004F        ; Count minus one $004F covers the 80 staging bytes.
00:C6D9  16  16   MVN $00,$7F       ; Move $00:0952..09A1 to $7F:B680..B6CF.
00:C6DC  16  16   PLB               ; Restore the bank used to access low WRAM and hardware.
00:C6DD  16  16   STZ $08D1         ; Each of these seven word stores clears both the enable byte and DMAP byte. The rest of each record stays in place.
00:C6E0  16  16   STZ $08D8
00:C6E3  16  16   STZ $08DF
00:C6E6  16  16   STZ $08E6
00:C6E9  16  16   STZ $08ED
00:C6EC  16  16   STZ $08F4
00:C6EF  16  16   STZ $08FB         ; The last cleared pair belongs to the descriptor for channel 1.
00:C6F2  16  16   SEP #$20          ; Switch to a byte accumulator for the I/O write.
00:C6F4   8  16   STZ $420C         ; Disable HDMA directly. This routine does not rebuild $C4.
00:C6F7   8  16   PLP               ; Restore caller widths.
```

### 00:C6F8

Return to the save caller.

```asm
; Source    M   X   Instruction       Interpretation
00:C6F8   8   8   RTS               ; Return to $00:C107 with the original register widths.
```

### 00:C39F

The complementary caller invokes the restore helper.

```asm
; Source    M   X   Instruction       Interpretation
00:C39F   8   8   JSR $C6F9         ; Call the bank-zero restore helper. The helper saves status and forces word widths before using either index.
```

### 00:C6F9

Restore the saved records and staging area without enabling HDMA directly.

```asm
; Source    M   X   Instruction       Interpretation
00:C6F9   8   8   PHP               ; Preserve the caller status.
00:C6FA   8   8   REP #$30          ; Use 16-bit registers for both transfers.
00:C6FC  16  16   PHB               ; Preserve the current DBR.
00:C6FD  16  16   LDX #$B600
00:C700  16  16   LDY #$08D1
00:C703  16  16   LDA #$0030
00:C706  16  16   MVN $7F,$00       ; Move 49 bytes from $7F:B600 back to $00:08D1.
00:C709  16  16   LDX #$B680
00:C70C  16  16   LDY #$0952
00:C70F  16  16   LDA #$004F
00:C712  16  16   MVN $7F,$00       ; Move 80 bytes from $7F:B680 back to $00:0952. The live $0902 area is untouched here.
00:C715  16  16   PLB               ; Restore the previous data bank.
00:C716  16  16   PLP               ; Restore the previous register widths.
```

### 00:C717

Return to the restore caller.

```asm
; Source    M   X   Instruction       Interpretation
00:C717   8   8   RTS               ; Return without writing $420C or the software mask.
```

## Sources

- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-dynamic-trigger.md`
- `docs/levels/native-level-animation.md`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- The display path at $7E:233F also calls this service, but its tail does not execute the $7E:2316 mask write. The NMI gate and alternate transfer paths must be tracked separately. No claim is made that every NMI transfers these buffers.
- The staging code at $00:D2AF tests the low byte of $1F6A, while the NMI source selection reads both bytes. A high-byte-only difference would select the alternate buffer here. No captured state establishes that this difference occurs during play.
- The interpretation is static. The source buffer producers, HDMA scanline table contents, visibility on a particular display frame and XSharp rendering equivalence were not measured. The optional $1F75 duplication is described only by its reads and writes.
