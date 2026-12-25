# X3 — OAM source selection, palette requests and HDMA mask

The USA X3 NMI runs the ROM code at $08:8043 from $7E:2043. Its callers use byte registers, direct page zero and data bank $06. Channel zero uploads 544 OAM bytes from $00:6000 or a snapshot at $7F:C040. The sprite producer at $03:8DF5 tests a single byte before copying that snapshot, while the NMI reads a word. A full CGRAM request clears both palette requests. A partial request alone refreshes 48 colors. After refreshing display shadows, seven descriptors in ascending memory order configure channels seven down to one. Each enabled descriptor contributes one bit to $C4, with bit zero always clear. The guarded caller publishes that mask after subsequent transfer work.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F6A | 2 | OAM source selector read as a little-endian word by NMI. Zero chooses $00:6000 and any set bit chooses $7F:C040. | `08:8061`, `08:8064` |
| DMA channel 0 | $4300 | 1 | Transfer mode zero. Reused for the OAM and optional CGRAM requests. | `08:8045` |
| DMA channel 0 | $4301 | 1 | B-bus port number added to $2100. The routine uses $04 for OAM and $22 for CGRAM. | `08:8053`, `08:8082`, `08:80A5` |
| DMA channel 0 | $4302 | 3 | Source address as a 16-bit offset and an independent bank byte. The source bank is restored to zero before testing the palette requests. | `08:806B`, `08:806E`, `08:8076`, `08:8088`, `08:80AB` |
| DMA channel 0 | $4305 | 2 | Unsigned byte count, loaded with a single 16-bit STY per transfer. OAM uses 544, full CGRAM uses 512 and partial CGRAM uses 96. | `08:8059`, `08:808E`, `08:80B1` |
| Direct page at $0000 | +$A1 | 1 | Nonzero requests all 256 colors from $00:0300 through $00:04FF. Consuming this request also clears $A2. | `08:8079`, `08:8096`, `08:8098` |
| Direct page at $0000 | +$A2 | 1 | Nonzero requests 48 colors from $00:0420 through $00:047F when no full upload was consumed. | `08:8098`, `08:809A`, `08:80B9` |
| Direct page at $0000 | +$B5 | 12 | Six consecutive pairs of first and second scroll writes, in horizontal then vertical order for BG1, BG2 and BG3. This code passes the bytes through without sign conversion. | `08:80BE`, `08:80C3`, `08:80C8`, `08:80CD`, `08:80D2`, `08:80D7`, `08:80DC`, `08:80E1`, `08:80E6`, `08:80EB`, `08:80F0`, `08:80F5` |
| Direct page at $0000 | +$C5 | 4 | Window shadows for $2123 and $2124, then character base $210C and finally the $2125 window shadow. The refresh does not visit these four bytes in address order. | `08:8109`, `08:810E`, `08:8132`, `08:8113` |
| Direct page at $0000 | +$C9 | 2 | One byte each for $2130 and $2131. | `08:80FF`, `08:8104` |
| Direct page at $0000 | +$CB | 3 | Fixed-color values in red, green and blue order. The code ORs in bit 5, 6 or 7 respectively and forwards the remaining bits unchanged. | `08:8118`, `08:811F`, `08:8126` |
| Direct page at $0000 | +$CE | 2 | BG3 map configuration and background mode, applied to $2109 and $2105 respectively. | `08:812D`, `08:80FA` |
| Low WRAM | $1FAD | 1 | Mosaic shadow sent unchanged to $2106. | `08:8137`, `08:813A` |
| Low WRAM | $1F75 | 1 | Nonzero copies two words twice into the high half of the transfer work area before HDMA setup. | `08:813D`, `08:8140` |
| Low WRAM | $0992 | 4 | Pair of words copied to $0973 and $0975, and again to $0978 and $097A. This routine leaves $0972 and $0977 untouched. | `08:8144`, `08:8147`, `08:814A`, `08:814D`, `08:8150`, `08:8153` |
| Low WRAM | $08D1 | 49 | Seven consecutive seven-byte descriptors through $0901. Descriptor i at $08D1 + 7*i controls channel 7-i for i in 0 through 6. | `08:815E`, `08:818F`, `08:8194`, `08:8197` |
| HDMA descriptor | +$00 | 1 | Any nonzero byte requests the channel. Zero suppresses its register copy and contributes a zero bit to the output mask. | `08:815E`, `08:8161`, `08:8163`, `08:818A` |
| HDMA descriptor | +$01 | 2 | Channel control byte and B-bus destination byte, forwarded to register offsets zero and one without conversion. | `08:8166`, `08:8169`, `08:816C`, `08:816F` |
| HDMA descriptor | +$03 | 3 | Little-endian table pointer, with a low word and bank byte sent to channel register offsets two through four. Its target depends on runtime data. | `08:8172`, `08:8175`, `08:8178`, `08:817B`, `08:817E`, `08:8181` |
| HDMA descriptor | +$06 | 1 | Indirect data bank sent to channel register offset seven regardless of the channel control bits. | `08:8184`, `08:8187` |
| Direct page at $0000 | +$C4 | 1 | Computed HDMA enable mask. Bits 7 through 1 follow the descriptors in ascending address order and bit 0 remains clear. The routine disables HDMA before setup and leaves publication of the mask to its caller. | `08:80BB`, `08:8158`, `08:818B`, `08:819A` |
| Low WRAM | $1F6A | 1 | The sprite producer checks only the low byte before copying a snapshot. A high-byte-only value would choose the snapshot for DMA without causing this copy. | `03:8DF5`, `03:8DF8`, `08:8061` |
| WRAM bank $7F | $C040 | 544 | Snapshot of the default OAM source. Both the producer's count plus one and the DMA length are $0220 bytes. | `03:8E00`, `03:8E03`, `03:8E06`, `08:8059`, `08:8066`, `08:8069` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:830C` | `43 20` | `7E` | `7E:2043` | `08:830B` | Guarded call. The operand in the ROM source becomes a program-bank-relative address in the WRAM copy. |
| `08:8340` | `43 20` | `7E` | `7E:2043` | `08:833F` | Alternate display path to the same OAM routine, running from the relocated copy. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:830B

Caller in the guarded NMI path, executing at $7E:230B.

Executed from `7E:230B` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:830B  7E:230B   8   8   JSR $2043         ; This short JSR runs in bank $7E after the $09CE OR $09D0 test succeeds with zero. It returns before the separate VRAM service.
```

### 08:833F

Caller in the alternate NMI path, executing at $7E:233F.

Executed from `7E:233F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:833F  7E:233F   8   8   JSR $2043         ; The display selector at offset four enters here directly with byte widths. It bypasses the other path's task gates.
```

### 08:8043

Upload one complete OAM buffer using DMA channel zero. Execution begins at $7E:2043.

Executed from `7E:2043` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8043  7E:2043   8   8   REP #$10          ; Both NMI callers arrive with M and X set. Widen only the index registers for address, length and selector loads.
08:8045  7E:2045   8  16   STZ $4300         ; Clear DMAP0, selecting the incrementing source and one destination register.
08:8048  7E:2048   8  16   STZ $4304         ; Clear the source bank before selecting a buffer.
08:804B  7E:204B   8  16   STZ $2102         ; Reset the low OAM address.
08:804E  7E:204E   8  16   STZ $2103         ; Clear the high address and priority-rotation control.
08:8051  7E:2051   8  16   LDA #$04
08:8053  7E:2053   8  16   STA $4301         ; BBAD0 selects $2104, the OAM data port.
08:8056  7E:2056   8  16   LDY #$0220
08:8059  7E:2059   8  16   STY $4305         ; Write $0220 bytes to the low and high length registers, covering both OAM tables.
08:805C  7E:205C   8  16   LDY #$6000
08:805F  7E:205F   8  16   LDA #$00
08:8061  7E:2061   8  16   LDX $1F6A         ; LDX reads both $1F6A and $1F6B. Either byte being nonzero selects the second buffer.
08:8064  7E:2064   8  16   BEQ $08:806B      ; A zero word retains the default bus address $00:6000.
08:8066  7E:2066   8  16   LDY #$C040        ; Substitute the low word $C040.
08:8069  7E:2069   8  16   LDA #$7F          ; Substitute WRAM bank $7F.
08:806B  7E:206B   8  16   STY $4302         ; Write both address bytes to $4302 and $4303.
08:806E  7E:206E   8  16   STA $4304         ; Set the selected bank independently of the CPU data bank.
08:8071  7E:2071   8  16   LDA #$01
08:8073  7E:2073   8  16   STA $420B         ; Launch channel zero with bit zero in MDMAEN.
```

### 08:8076

A pending full palette upload consumes both requests.

Executed from `7E:2076` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8076  7E:2076   8  16   STZ $4304         ; Restore bank zero even after an OAM upload from $7F.
08:8079  7E:2079   8  16   LDA $A1           ; Test the full palette request byte.
08:807B  7E:207B   8  16   BEQ $08:809A      ; Zero bypasses the full transfer and preserves the partial request.
08:807D  7E:207D   8  16   STZ $2121         ; Start at CGRAM color index zero.
08:8080  7E:2080   8  16   LDA #$22
08:8082  7E:2082   8  16   STA $4301         ; Point channel zero at the CGRAM data port $2122.
08:8085  7E:2085   8  16   LDY #$0300
08:8088  7E:2088   8  16   STY $4302         ; Use source $00:0300.
08:808B  7E:208B   8  16   LDY #$0200
08:808E  7E:208E   8  16   STY $4305         ; Length $0200 bytes, or 256 two-byte entries.
08:8091  7E:2091   8  16   LDA #$01
08:8093  7E:2093   8  16   STA $420B         ; Launch the full upload.
08:8096  7E:2096   8  16   STZ $A1           ; Consume the full request.
08:8098  7E:2098   8  16   STZ $A2           ; Also consume the partial request, so simultaneous requests do not duplicate writes.
```

### 08:809A

If still requested, upload a 48-color subrange.

Executed from `7E:209A` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:809A  7E:209A   8  16   LDA $A2           ; Read the partial request after any full upload.
08:809C  7E:209C   8  16   BEQ $08:80BB      ; Zero skips the partial transfer.
08:809E  7E:209E   8  16   LDA #$90
08:80A0  7E:20A0   8  16   STA $2121         ; Set the destination color index to $90.
08:80A3  7E:20A3   8  16   LDA #$22
08:80A5  7E:20A5   8  16   STA $4301         ; Point channel zero at $2122.
08:80A8  7E:20A8   8  16   LDY #$0420
08:80AB  7E:20AB   8  16   STY $4302         ; Use $00:0420, the full buffer plus twice $90.
08:80AE  7E:20AE   8  16   LDY #$0060
08:80B1  7E:20B1   8  16   STY $4305         ; Length $0060 bytes, covering color indices $90 through $BF inclusive.
08:80B4  7E:20B4   8  16   LDA #$01
08:80B6  7E:20B6   8  16   STA $420B         ; Launch only channel zero.
08:80B9  7E:20B9   8  16   STZ $A2           ; Clear the partial request.
```

### 08:80BB

Disable HDMA before refreshing the display shadows.

Executed from `7E:20BB` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:80BB  7E:20BB   8  16   STZ $420C         ; Disable all HDMA channels. The new mask is built in RAM later in this routine.
08:80BE  7E:20BE   8  16   LDA $B5
08:80C0  7E:20C0   8  16   STA $210D         ; BG1 horizontal scroll, first write from $B5.
08:80C3  7E:20C3   8  16   LDA $B6
08:80C5  7E:20C5   8  16   STA $210D         ; BG1 horizontal scroll, second write from $B6.
08:80C8  7E:20C8   8  16   LDA $B7
08:80CA  7E:20CA   8  16   STA $210E         ; BG1 vertical scroll, first write from $B7.
08:80CD  7E:20CD   8  16   LDA $B8
08:80CF  7E:20CF   8  16   STA $210E         ; BG1 vertical scroll, second write from $B8.
08:80D2  7E:20D2   8  16   LDA $B9
08:80D4  7E:20D4   8  16   STA $210F         ; BG2 horizontal scroll, first write from $B9.
08:80D7  7E:20D7   8  16   LDA $BA
08:80D9  7E:20D9   8  16   STA $210F         ; BG2 horizontal scroll, second write from $BA.
08:80DC  7E:20DC   8  16   LDA $BB
08:80DE  7E:20DE   8  16   STA $2110         ; BG2 vertical scroll, first write from $BB.
08:80E1  7E:20E1   8  16   LDA $BC
08:80E3  7E:20E3   8  16   STA $2110         ; BG2 vertical scroll, second write from $BC.
08:80E6  7E:20E6   8  16   LDA $BD
08:80E8  7E:20E8   8  16   STA $2111         ; BG3 horizontal scroll, first write from $BD.
08:80EB  7E:20EB   8  16   LDA $BE
08:80ED  7E:20ED   8  16   STA $2111         ; BG3 horizontal scroll, second write from $BE.
08:80F0  7E:20F0   8  16   LDA $BF
08:80F2  7E:20F2   8  16   STA $2112         ; BG3 vertical scroll, first write from $BF.
08:80F5  7E:20F5   8  16   LDA $C0
08:80F7  7E:20F7   8  16   STA $2112         ; BG3 vertical scroll, second write from $C0.
08:80FA  7E:20FA   8  16   LDA $CF
08:80FC  7E:20FC   8  16   STA $2105         ; Write the background mode shadow.
08:80FF  7E:20FF   8  16   LDA $C9
08:8101  7E:2101   8  16   STA $2130         ; Write the color window and source selection shadow.
08:8104  7E:2104   8  16   LDA $CA
08:8106  7E:2106   8  16   STA $2131         ; Write the color math operator and layer mask.
08:8109  7E:2109   8  16   LDA $C5
08:810B  7E:210B   8  16   STA $2123         ; Apply the BG1 and BG2 window selection.
08:810E  7E:210E   8  16   LDA $C6
08:8110  7E:2110   8  16   STA $2124         ; Apply the BG3 and BG4 window selection.
08:8113  7E:2113   8  16   LDA $C8
08:8115  7E:2115   8  16   STA $2125         ; Apply the OBJ and color window selection. This byte comes from $C8.
08:8118  7E:2118   8  16   LDA $CB
08:811A  7E:211A   8  16   ORA #$20
08:811C  7E:211C   8  16   STA $2132         ; Write the first fixed-color value with the red select bit forced on.
08:811F  7E:211F   8  16   LDA $CC
08:8121  7E:2121   8  16   ORA #$40
08:8123  7E:2123   8  16   STA $2132         ; Force the green select bit on the second value.
08:8126  7E:2126   8  16   LDA $CD
08:8128  7E:2128   8  16   ORA #$80
08:812A  7E:212A   8  16   STA $2132         ; Force the blue select bit on the third value. No high-bit mask precedes any of the three OR operations.
08:812D  7E:212D   8  16   LDA $CE
08:812F  7E:212F   8  16   STA $2109         ; Transfer the BG3 map base and size shadow.
08:8132  7E:2132   8  16   LDA $C7
08:8134  7E:2134   8  16   STA $210C         ; Transfer the BG3 and BG4 character base shadow from $C7.
08:8137  7E:2137   8  16   LDA $1FAD
08:813A  7E:213A   8  16   STA $2106         ; Write the mosaic register from low WRAM.
```

### 08:813D

Optionally duplicate two words into two adjacent five-byte records.

Executed from `7E:213D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:813D  7E:213D   8  16   LDA $1F75         ; Test a single byte before widening A.
08:8140  7E:2140   8  16   BEQ $08:8156      ; Zero joins the SEP instruction directly with M still set.
08:8142  7E:2142   8  16   REP #$20          ; Enable word reads and writes only on this path.
08:8144  7E:2144  16  16   LDA $0992         ; Read the first source word.
08:8147  7E:2147  16  16   STA $0973         ; Write the first destination at offset one from $0972.
08:814A  7E:214A  16  16   STA $0978         ; Duplicate the same word five bytes later.
08:814D  7E:214D  16  16   LDA $0994         ; Read the next source word.
08:8150  7E:2150  16  16   STA $0975         ; Write the word at offset three from $0972.
08:8153  7E:2153  16  16   STA $097A         ; Duplicate the second word five bytes later, leaving the two leading bytes untouched.
```

### 08:8156

Start seven HDMA descriptor checks. The initial SEP also accepts the M=8 branch from $08:8140.

Executed from `7E:2156` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8156  7E:2156  16  16   SEP #$30          ; Restore byte A and byte indexes on both paths. This is the last width change before RTS.
08:8158  7E:2158   8   8   STZ $C4           ; Initialize the HDMA mask to zero.
08:815A  7E:215A   8   8   LDX #$00          ; The first descriptor starts at offset zero from $08D1.
08:815C  7E:215C   8   8   LDY #$70          ; The first register group begins at $4370, channel seven.
08:815E  7E:215E   8   8   LDA $08D1,X       ; Load the descriptor's enable byte.
08:8161  7E:2161   8   8   BNE $08:8166      ; Any nonzero value copies the six payload bytes.
08:8163  7E:2163   8   8   CLC               ; A disabled channel contributes a zero bit.
08:8164  7E:2164   8   8   BRA $08:818B      ; Skip the register writes without clearing the old register contents.
```

### 08:8166

Install one enabled descriptor at $4300 plus Y.

Executed from `7E:2166` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8166  7E:2166   8   8   LDA $08D2,X       ; Read offset one of the active seven-byte descriptor.
08:8169  7E:2169   8   8   STA $4300,Y       ; Write the channel mode and control bits to DMAP.
08:816C  7E:216C   8   8   LDA $08D3,X       ; Read the destination port byte.
08:816F  7E:216F   8   8   STA $4301,Y       ; Write BBAD.
08:8172  7E:2172   8   8   LDA $08D4,X       ; Read the table pointer low byte.
08:8175  7E:2175   8   8   STA $4302,Y       ; Write A1T low.
08:8178  7E:2178   8   8   LDA $08D5,X       ; Read the table pointer high byte.
08:817B  7E:217B   8   8   STA $4303,Y       ; Write A1T high.
08:817E  7E:217E   8   8   LDA $08D6,X       ; Read the table bank.
08:8181  7E:2181   8   8   STA $4304,Y       ; Write A1B.
08:8184  7E:2184   8   8   LDA $08D7,X       ; Read the final payload byte.
08:8187  7E:2187   8   8   STA $4307,Y       ; Write DASB, the indirect bank. Register offsets five and six are skipped.
08:818A  7E:218A   8   8   SEC               ; An enabled channel contributes one bit.
```

### 08:818B

Accumulate the mask while walking channels seven down to one.

Executed from `7E:218B` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:818B  7E:218B   8   8   ROL $C4           ; Shift the partial mask left and insert the current enable flag from carry.
08:818D  7E:218D   8   8   TXA
08:818E  7E:218E   8   8   CLC
08:818F  7E:218F   8   8   ADC #$07          ; Advance the descriptor offset by seven bytes.
08:8191  7E:2191   8   8   TAX
08:8192  7E:2192   8   8   TYA
08:8193  7E:2193   8   8   SEC
08:8194  7E:2194   8   8   SBC #$10          ; Move the register offset down by one $10-byte channel group.
08:8196  7E:2196   8   8   TAY
08:8197  7E:2197   8   8   BNE $08:815E      ; Repeat while Y is nonzero. Last processed offset is $10 with X equal to $2A.
08:8199  7E:2199   8   8   CLC               ; Reserve the low mask bit for channel zero by supplying zero carry.
08:819A  7E:219A   8   8   ROL $C4           ; A final left rotation aligns descriptor zero with bit seven and descriptor six with bit one.
08:819C  7E:219C   8   8   RTS               ; Return in byte mode with a pending mask. The guarded caller writes it to $420C at ROM source $08:8316.
```

### 03:8DF5

Compare the sprite producer's byte gate with the NMI's word gate.

```asm
; Source    M   X   Instruction       Interpretation
03:8DF5   8  16   LDA $1F6A         ; The PLP at $03:8DF4 restores the byte accumulator and word indexes saved at $03:8DE3 after the sprite record loops. This LDA reads only $1F6A.
03:8DF8   8  16   BEQ $03:8E0C      ; A clear low byte skips the snapshot, even though the NMI's LDX also tests $1F6B.
03:8DFA   8  16   PHB               ; Save DB before the block move changes it.
03:8DFB   8  16   REP #$30          ; Use 16-bit count and offsets for MVN.
03:8DFD  16  16   LDX #$6000        ; Start at source offset $6000.
03:8E00  16  16   LDY #$C040        ; Start at destination offset $C040.
03:8E03  16  16   LDA #$021F        ; The byte count is A plus one, giving $0220.
03:8E06  16  16   MVN $00,$7F       ; MVN encodes destination bank $7F first and source bank $00 second. Copy $00:6000 through $00:621F to $7F:C040 through $7F:C25F.
03:8E09  16  16   SEP #$30          ; The snapshot path explicitly restores byte widths.
03:8E0B   8   8   PLB               ; Restore DB after the move.
```

## Sources

- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/parity/x23-movies/README.md`
- `EnemyExtractor/Cpu65816.cs`
- `docs/parity/native-code/x3/x3-boss-door.md`

## Open questions

- Static ROM analysis only. The addresses of the two JSR instructions refer to the original ROM bytes and the target bank comes from execution in WRAM. The source bank for DMA is a separately programmed bus address.
- A word with only $1F6B set would make the snapshot and DMA gates disagree. No observed game state establishes that this occurs. The apparent enable store at $01:E3E2 is behind a call at $01:E1B7 skipped on the reviewed door path because $01:E3DD returns one and $01:E1AA branches to $01:E1BB.
- This review does not establish the owner or intended effect of $1F75, the dynamic HDMA table contents, display timing or a matching XSharp frame. The alternate caller does not perform the guarded caller's $08:8316 mask write in the same sequence.
