# X1 — Tile index viewer, edge priority and four queue grants per grid

X1 USA $80:CF65, headerless file $004F65. Direct invocation with D=0, DBR=$86, M8/X8, decimal clear and the prior video values already stored at $1F74..79. The routine waits for a frame signal, programs a display, accepts one controller edge per poll and queues 16 rows of 16 consecutive tile indices. The viewer label describes the CPU writes. Ordinary gameplay reachability and the resulting pixels remain open.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $0B9D | 1 | Wait latch. A previous nonzero value does not satisfy the next call. | `80:CF50`, `80:CF53` |
| Direct page | $A7..AC | 6 | Current, previous and pressed words. Bits 15 and 14 modify a held direction. Only edges 11 through 4 select commands. | `80:CF5A`, `80:CF5C`, `80:CF60`, `80:CFD7`, `80:D00A` |
| WRAM | $0BA5 | 1 | Nonzero mode mask while active and zero exit request. Values two and four occur during mode changes. | `80:CF67`, `80:CFCA`, `80:D089`, `80:D0AB` |
| WRAM | $1F6F | 2 | Unsigned base index in steps of 16. Masked to 10 or 9 bits, separately from the running grid index. | `80:CFB9`, `80:D01C`, `80:D02D`, `80:D181` |
| WRAM | $1F71 | 1 | Palette field in bits 4..2 of each high byte. | `80:D04B`, `80:D05A`, `80:D141` |
| WRAM | $1F72 | 1 | Flip and other inherited attribute bits. A adds $40 modulo 256. Entry does not clear this byte. | `80:D060`, `80:D066`, `80:D153`, `80:D1AF` |
| WRAM | $1F73 | 1 | Four-way selector. Mode three switches the character base and exchanges the palette pages. | `80:CFBF`, `80:D082`, `80:D0A1` |
| WRAM | $1F74..79 | 6 | Previously saved shadows for $2105, $2107, $2108, $2109, $210B and $210C. Their initial producer is external to the block. | `80:D0AE`, `80:D0B4`, `80:D0BA`, `80:D0C0`, `80:D0C6`, `80:D0CC` |
| WRAM | $0300..04FF | 512 | Two 256-byte work pages. The exchange writes both pages and increments the request at D+$A1. | `80:D0D5`, `80:D0D9`, `80:D0DC`, `80:D0E0`, `80:D0E6` |
| Direct page | $00..05 | 6 | First status attribute, then two words for the running index and mask. Bytes four and five count rows and groups. | `80:D10E`, `80:D17A`, `80:D184`, `80:D18A`, `80:D18E` |
| Direct page | $10 | 2 | Next VRAM word address. Row stride 32 words. | `80:D17F`, `80:D198`, `80:D1CB`, `80:D1CE` |
| Direct page | $A4 | 1 | Upload cursor. The consumer must make enough space before the next producer resumes. | `80:D0F2`, `80:D16B`, `80:D190`, `80:D1C2` |
| WRAM | $0600 | 144 | Largest observed prefix for a grid grant with an empty initial cursor. Four 36-byte packets occupy this prefix. | `80:D194`, `80:D1A6`, `80:D1B9` |
| I/O | $4300..06 | 7 | Channel 0 configuration, port, source and count. CPU writes are observed. The fixture does not perform the transfer. | `80:CF90`, `80:CF96`, `80:CF9C`, `80:CFA1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:CFEC` | `04 D0` | `80` | `80:D004` | `80:CFE6` | Masked B, scan bit 15. |
| `80:CFEE` | `04 D0` | `80` | `80:D004` | `80:CFE6` | Masked Y, scan bit 14. |
| `80:CFF0` | `04 D0` | `80` | `80:D004` | `80:CFE6` | Masked Select, scan bit 13. |
| `80:CFF2` | `04 D0` | `80` | `80:D004` | `80:CFE6` | Masked Start, scan bit 12. |
| `80:CFF4` | `05 D0` | `80` | `80:D005` | `80:CFE6` | Up, scan bit 11. |
| `80:CFF6` | `35 D0` | `80` | `80:D035` | `80:CFE6` | Down, scan bit 10. |
| `80:CFF8` | `4A D0` | `80` | `80:D04A` | `80:CFE6` | Left, scan bit 9. |
| `80:CFFA` | `52 D0` | `80` | `80:D052` | `80:CFE6` | Right, scan bit 8. |
| `80:CFFC` | `60 D0` | `80` | `80:D060` | `80:CFE6` | A, scan bit 7. |
| `80:CFFE` | `6C D0` | `80` | `80:D06C` | `80:CFE6` | X, scan bit 6. |
| `80:D000` | `A1 D0` | `80` | `80:D0A1` | `80:CFE6` | L, scan bit 5. |
| `80:D002` | `A1 D0` | `80` | `80:D0A1` | `80:CFE6` | R, scan bit 4. |
| `80:CF6B` | `50 CF` | `80` | `80:CF50` | `80:CF6A` | Fresh interrupt latch and edge calculation. |
| `80:CFAF` | `50 CF` | `80` | `80:CF50` | `80:CFAE` | Fresh interrupt latch and edge calculation. |
| `80:CFC8` | `50 CF` | `80` | `80:CF50` | `80:CFC7` | Fresh interrupt latch and edge calculation. |
| `80:D16E` | `50 CF` | `80` | `80:CF50` | `80:D16D` | Fresh interrupt latch and edge calculation. |
| `80:D1D7` | `50 CF` | `80` | `80:CF50` | `80:D1D6` | Fresh interrupt latch and edge calculation. |
| `80:CFB4` | `E1 89` | `80` | `80:89E1` | `80:CFB3` | Append selector via the standard queue builder. |
| `80:D0F0` | `E1 89` | `80` | `80:89E1` | `80:D0EF` | Append selector via the standard queue builder. |
| `80:D07A` | `D3 D0` | `80` | `80:D0D3` | `80:D079` | Exchange the two work pages. |
| `80:D09C` | `D3 D0` | `80` | `80:D0D3` | `80:D09B` | Exchange the two work pages. |
| `80:D0A9` | `D3 D0` | `80` | `80:D0D3` | `80:D0A8` | Exchange the two work pages. |
| `80:CFC3` | `E9 D0` | `80` | `80:D0E9` | `80:CFC2` | Rebuild status and grid. |
| `80:D033` | `E9 D0` | `80` | `80:D0E9` | `80:D032` | Rebuild status and grid. |
| `80:D05E` | `E9 D0` | `80` | `80:D0E9` | `80:D05D` | Rebuild status and grid. |
| `80:D06A` | `E9 D0` | `80` | `80:D0E9` | `80:D069` | Rebuild status and grid. |
| `80:D09F` | `E9 D0` | `80` | `80:D0E9` | `80:D09E` | Rebuild status and grid. |
| `80:D116` | `DE D1` | `80` | `80:D1DE` | `80:D115` | Convert a digit then emit a word. |
| `80:D120` | `DE D1` | `80` | `80:D1DE` | `80:D11F` | Convert a digit then emit a word. |
| `80:D128` | `DE D1` | `80` | `80:D1DE` | `80:D127` | Convert a digit then emit a word. |
| `80:D14A` | `DE D1` | `80` | `80:D1DE` | `80:D149` | Convert a digit then emit a word. |
| `80:D14F` | `E6 D1` | `80` | `80:D1E6` | `80:D14E` | Emit an already selected status code. |
| `80:D15B` | `E6 D1` | `80` | `80:D1E6` | `80:D15A` | Emit an already selected status code. |
| `80:D160` | `E6 D1` | `80` | `80:D1E6` | `80:D15F` | Emit an already selected status code. |
| `80:D169` | `E6 D1` | `80` | `80:D1E6` | `80:D168` | Emit an already selected status code. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:A55C` | `03255C` | `80:D027` | 4 | 2 | 2 | 8 | Word masks $03FF, $03FF, $01FF and $01FF. Also read at $80:D177 before each grid. |
| `86:A564` | `032564` | `80:D086` | 4 | 1 | 1 | 4 | Display masks 1, 2, 4, 2 indexed by the new mode. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CF50

Shared wait at file $004F50. Five direct callers in this loop request a fresh signal. An interrupt must be able to set the byte.

```asm
; Source    M   X   Instruction       Interpretation
80:CF50   8   8   STZ $0B9D         ; Clear the previous signal before testing the latch.
80:CF53   8   8   LDA $0B9D
80:CF56   8   8   BEQ $80:CF53      ; Busy wait. Without a new nonzero byte there is no local timeout.
80:CF58   8   8   REP #$20          ; Compute the complete controller word, including buttons above bit 7.
80:CF5A  16   8   LDA $A7
80:CF5C  16   8   EOR $A9           ; Find the bits that changed since the previous pad.
80:CF5E  16   8   AND $A7           ; Keep only bits set in the current sample.
80:CF60  16   8   STA $AB           ; Replace the edge word on each call, even during a redraw.
80:CF62  16   8   SEP #$30          ; Normalize both widths to eight. Z and N still reflect the 16-bit edge word.
80:CF64   8   8   RTS
```

### 80:CF65

Program the three map registers and a fixed-source transfer. The harness records CPU writes without rendering the transfer.

```asm
; Source    M   X   Instruction       Interpretation
80:CF65   8   8   LDA #$01
80:CF67   8   8   STA $0BA5         ; Set the active mask before the first wait.
80:CF6A   8   8   JSR $CF50         ; The first frame grant occurs before the blanking write.
80:CF6D   8   8   LDA #$C0
80:CF6F   8   8   STA $2100         ; Write $C0 to INIDISP.
80:CF72   8   8   LDA #$0C          ; Use the same $0C base for BG1SC, BG2SC and BG3SC.
80:CF74   8   8   STA $2107
80:CF77   8   8   STA $2108
80:CF7A   8   8   STA $2109
80:CF7D   8   8   STZ $2106
80:CF80   8   8   LDA #$09          ; Select mode 1 with BG3 priority.
80:CF82   8   8   STA $2105
80:CF85   8   8   REP #$20
80:CF87  16   8   LDA #$0C00
80:CF8A  16   8   STA $2116         ; Start at VRAM word $0C00.
80:CF8D  16   8   LDA #$1809
80:CF90  16   8   STA $4300         ; Channel 0 has a fixed CPU source and two alternating VRAM destinations.
80:CF93  16   8   LDA #$FFB0
80:CF96  16   8   STA $4302         ; Set the offset of the source to $FFB0.
80:CF99  16   8   LDA #$0800
80:CF9C  16   8   STA $4305         ; Set a byte count of $0800.
80:CF9F  16   8   SEP #$20
80:CFA1   8   8   STZ $4304         ; The DMA source bank is zero.
80:CFA4   8   8   LDA #$80
80:CFA6   8   8   STA $2115         ; Increment after the high byte.
80:CFA9   8   8   LDA #$01
80:CFAB   8   8   STA $420B         ; Start channel 0. A write log does not establish a completion time.
80:CFAE   8   8   JSR $CF50
80:CFB1   8   8   LDA #$0A
80:CFB3   8   8   JSR $89E1         ; Append selector $0A via the previously reviewed $89E1 queue service.
```

### 80:CFB6

Start at layer zero, palette zero and index zero. The flip flags are inherited.

```asm
; Source    M   X   Instruction       Interpretation
80:CFB6   8   8   STZ $1F71         ; Clear the palette bits. No matching clear of $1F72 occurs here.
80:CFB9   8   8   STZ $1F6F         ; Clear the index low and high separately.
80:CFBC   8   8   STZ $1F70
80:CFBF   8   8   STZ $1F73         ; Set mode zero.
80:CFC2   8   8   JSR $D0E9         ; One status grant and four grid grants precede the first input poll.
```

### 80:CFC5

Poll again after each command. The new mask is checked after the wait even on exit.

```asm
; Source    M   X   Instruction       Interpretation
80:CFC5   8   8   SEP #$30
80:CFC7   8   8   JSR $CF50         ; A new signal replaces any edges collected during the redraw.
80:CFCA   8   8   LDA $0BA5
80:CFCD   8   8   BEQ $80:CFEB      ; A zero mask ends the loop. L and R therefore require one extra wait.
80:CFCF   8   8   LDY #$0C          ; Twelve shifts consider original bits 15 through 4, in that order.
80:CFD1   8   8   LDX #$00
80:CFD3   8   8   REP #$20
80:CFD5  16   8   LDA $AB
80:CFD7  16   8   AND #$0FF0        ; Only bits 11..4 survive. The first four vector slots are masked.
80:CFDA  16   8   ASL A             ; Shift the next edge into carry.
80:CFDB  16   8   BCS $80:CFE4      ; Accept the first edge only. Up wins over Down, all directions win over L and R.
80:CFDD  16   8   INX               ; Advance the short-pointer index by two bytes.
80:CFDE  16   8   INX
80:CFDF  16   8   DEY
80:CFE0  16   8   BNE $80:CFDA
80:CFE2  16   8   BRA $80:CFC5      ; No winner. Wait again without a status or grid update.
```

### 80:CFE4

Indexed dispatch with PB=$80 and byte X. A command that redraws can return with different flags.

```asm
; Source    M   X   Instruction       Interpretation
80:CFE4  16   8   SEP #$20          ; Restore byte A after the word scan.
80:CFE6   8   8   JSR ($CFEC,X)     ; Use the selected local pointer. The return address leads to the polling loop.
80:CFE9   8   8   BRA $80:CFC5      ; Normalize both widths before the next grant.
```

### 80:CFEB

The outer caller resumes after the final non-command grant.

```asm
; Source    M   X   Instruction       Interpretation
80:CFEB   8   8   RTS               ; RTS with byte A=0, Z set, N clear and M/X both eight. The winner can clobber X and Y.
```

### 80:D004

The first four table words name this entry. No accepted edge can select them.

```asm
; Source    M   X   Instruction       Interpretation
80:D004   8   8   RTS               ; A direct test returns without writes. Dispatch reach remains excluded by the mask.
```

### 80:D005

Up. BIT reads the held word, rather than requiring a fresh modifier edge.

```asm
; Source    M   X   Instruction       Interpretation
80:D005   8   8   REP #$20
80:D007  16   8   LDA #$0010        ; Default step is one 16-cell row.
80:D00A  16   8   BIT $A7           ; N receives B and V receives Y.
80:D00C  16   8   BPL $80:D013
80:D00E  16   8   LDA #$0100        ; A held B advances 256 indices even if Y is held.
80:D011  16   8   BRA $80:D018
```

### 80:D013

Complete the signed addition for either direction. X is byte-sized throughout.

```asm
; Source    M   X   Instruction       Interpretation
80:D013  16   8   BVC $80:D018      ; With B clear, Y selects 64 indices.
80:D015  16   8   LDA #$0040
80:D018  16   8   CLC               ; Both directions enter with a signed word in A. Clear carry for addition.
80:D019  16   8   ADC $1F6F
80:D01C  16   8   STA $1F6F
80:D01F  16   8   LDA $1F73         ; Only bits zero and one select the mask. The adjacent byte is discarded.
80:D022  16   8   AND #$0003
80:D025  16   8   ASL A
80:D026  16   8   TAY
80:D027  16   8   LDA $A55C,Y       ; Select $03FF for modes zero and one, $01FF for modes two and three.
80:D02A  16   8   AND $1F6F
80:D02D  16   8   STA $1F6F         ; Store the wrapped base index before redrawing.
80:D030  16   8   SEP #$20
80:D032   8   8   JMP $D0E9         ; Tail transfer, keeping the original JSR return address.
```

### 80:D035

Down. The same held modifiers choose a negative step.

```asm
; Source    M   X   Instruction       Interpretation
80:D035   8   8   REP #$20
80:D037  16   8   LDA #$FFF0        ; Default subtraction of 16 encoded in two's complement.
80:D03A  16   8   BIT $A7
80:D03C  16   8   BPL $80:D043
80:D03E  16   8   LDA #$FF00        ; B selects −256.
80:D041  16   8   BRA $80:D018
```

### 80:D043

The overflow flag supplied by BIT survives the sign test.

```asm
; Source    M   X   Instruction       Interpretation
80:D043  16   8   BVC $80:D018      ; Y clear keeps −16.
80:D045  16   8   LDA #$FFC0        ; Y set changes the delta to −64.
80:D048  16   8   BRA $80:D018
```

### 80:D04A

Left starts the shared palette update.

```asm
; Source    M   X   Instruction       Interpretation
80:D04A   8   8   SEC               ; Set carry before byte subtraction.
80:D04B   8   8   LDA $1F71
80:D04E   8   8   SBC #$04          ; Wrap down one palette, then share the mask at $D058.
80:D050   8   8   BRA $80:D058
```

### 80:D052

Right and the palette commit.

```asm
; Source    M   X   Instruction       Interpretation
80:D052   8   8   CLC
80:D053   8   8   LDA $1F71
80:D056   8   8   ADC #$04          ; Advance by one palette in the high tile byte.
80:D058   8   8   AND #$1C          ; Keep bits 4..2 only. Zero minus four wraps to $1C.
80:D05A   8   8   STA $1F71
80:D05D   8   8   JMP $D0E9         ; Redraw without changing the index or mode.
```

### 80:D060

A rotates the attribute byte.

```asm
; Source    M   X   Instruction       Interpretation
80:D060   8   8   LDA $1F72
80:D063   8   8   CLC
80:D064   8   8   ADC #$40          ; Adding $40 cycles the two upper bits and preserves all six lower bits.
80:D066   8   8   STA $1F72
80:D069   8   8   JMP $D0E9         ; Retain palette and mode through the redraw.
```

### 80:D06C

X cycles through four modes. The fourth mode uses a different BG character base and an exchange of palette work pages.

```asm
; Source    M   X   Instruction       Interpretation
80:D06C   8   8   LDA $1F73
80:D06F   8   8   CMP #$03          ; Test the old mode first.
80:D071   8   8   BNE $80:D07C
80:D073   8   8   LDA $1F78
80:D076   8   8   STA $210B         ; Leaving mode three restores the caller's BG12NBA value.
80:D079   8   8   JSR $D0D3         ; Undo the exchange before updating the mode.
80:D07C   8   8   LDA $1F73
80:D07F   8   8   INC A
80:D080   8   8   AND #$03          ; Keep mode in the range 0..3.
80:D082   8   8   STA $1F73
80:D085   8   8   TAY
80:D086   8   8   LDA $A564,Y       ; The mask sequence is one, two, four, two. A mask of two alone does not identify the mode.
80:D089   8   8   STA $0BA5
80:D08C   8   8   STZ $1F6F         ; Restart the base index. Palette and flip flags survive.
80:D08F   8   8   STZ $1F70
80:D092   8   8   CPY #$03          ; Test the new mode separately.
80:D094   8   8   BNE $80:D09E
80:D096   8   8   LDA #$66
80:D098   8   8   STA $210B         ; Mode three writes $66 to BG12NBA.
80:D09B   8   8   JSR $D0D3         ; Exchange the two pages once when entering mode three.
80:D09E   8   8   JMP $D0E9
```

### 80:D0A1

Both shoulders use the same release path.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A1   8   8   LDA $1F73
80:D0A4   8   8   CMP #$03
80:D0A6   8   8   BNE $80:D0AB      ; Exit from mode three must reverse its page exchange.
80:D0A8   8   8   JSR $D0D3
80:D0AB   8   8   STZ $0BA5         ; Clear the loop mask before copying the six saved video values.
80:D0AE   8   8   LDA $1F74
80:D0B1   8   8   STA $2105         ; Restore BGMODE.
80:D0B4   8   8   LDA $1F75
80:D0B7   8   8   STA $2107         ; Restore the three BG map bases in order.
80:D0BA   8   8   LDA $1F76
80:D0BD   8   8   STA $2108
80:D0C0   8   8   LDA $1F77
80:D0C3   8   8   STA $2109
80:D0C6   8   8   LDA $1F78
80:D0C9   8   8   STA $210B         ; Restore BG12NBA even when the mode was not three.
80:D0CC   8   8   LDA $1F79
80:D0CF   8   8   STA $210C         ; Restore BG34NBA. The block does not restore every port touched at entry.
80:D0D2   8   8   RTS               ; Return to the polling loop, which still calls $CF50 once.
```

### 80:D0D3

Byte registers. The exchange uses B as the temporary value and does not transfer any captured palette data to the host.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D3   8   8   LDX #$00
80:D0D5   8   8   LDA $0300,X
80:D0D8   8   8   XBA               ; Hold the old first-page value in B.
80:D0D9   8   8   LDA $0400,X
80:D0DC   8   8   STA $0300,X       ; Store the second-page value in the first page.
80:D0DF   8   8   XBA
80:D0E0   8   8   STA $0400,X       ; Restore the original first-page value to the second page.
80:D0E3   8   8   INX
80:D0E4   8   8   BNE $80:D0D5      ; Byte X wraps after 256 iterations.
80:D0E6   8   8   INC $A1           ; Increment the deferred palette request. The next service can consume it.
80:D0E8   8   8   RTS
```

### 80:D0E9

Begin a redraw with selector $0B plus mode. X is the byte cursor into the WRAM upload queue.

```asm
; Source    M   X   Instruction       Interpretation
80:D0E9   8   8   CLC
80:D0EA   8   8   LDA $1F73
80:D0ED   8   8   ADC #$0B
80:D0EF   8   8   JSR $89E1         ; Append a mode label using the existing inline queue service.
80:D0F2   8   8   LDX $A4           ; Resume at the service's published cursor.
80:D0F4   8   8   LDA #$80
80:D0F6   8   8   STA $0600,X
80:D0F9   8   8   INX
80:D0FA   8   8   LDA #$93
80:D0FC   8   8   STA $0600,X       ; The first new packet targets word $0C93.
80:D0FF   8   8   INX
80:D100   8   8   LDA #$0C
80:D102   8   8   STA $0600,X
80:D105   8   8   INX
80:D106   8   8   LDA #$06          ; Six payload bytes hold three index digits and attributes.
80:D108   8   8   STA $0600,X
80:D10B   8   8   INX
80:D10C   8   8   LDA #$28
80:D10E   8   8   STA $00           ; Temporarily use direct byte zero for the $28 status attribute.
```

### 80:D110

Display a three-digit hexadecimal index and then the palette number.

```asm
; Source    M   X   Instruction       Interpretation
80:D110   8   8   LDA $1F70
80:D113   8   8   AND #$0F          ; High nibble. Each writer advances the byte cursor by two.
80:D115   8   8   JSR $D1DE
80:D118   8   8   LDA $1F6F
80:D11B   8   8   LSR A             ; The middle digit comes from the upper nibble of the low byte.
80:D11C   8   8   LSR A
80:D11D   8   8   LSR A
80:D11E   8   8   LSR A
80:D11F   8   8   JSR $D1DE
80:D122   8   8   LDA $1F6F
80:D125   8   8   AND #$0F
80:D127   8   8   JSR $D1DE         ; Append the low digit.
80:D12A   8   8   LDA #$80
80:D12C   8   8   STA $0600,X
80:D12F   8   8   INX
80:D130   8   8   LDA #$D0
80:D132   8   8   STA $0600,X
80:D135   8   8   INX               ; The second packet targets $0CD0.
80:D136   8   8   LDA #$0C
80:D138   8   8   STA $0600,X
80:D13B   8   8   INX               ; Ten bytes hold five words.
80:D13C   8   8   LDA #$0A
80:D13E   8   8   STA $0600,X
80:D141   8   8   INX
80:D142   8   8   LDA $1F71
80:D145   8   8   LSR A
80:D146   8   8   LSR A
80:D147   8   8   AND #$07          ; Convert palette bits 4..2 to a single digit from zero through seven.
80:D149   8   8   JSR $D1DE
```

### 80:D14C

Complete the flip status and yield. The writer updates N/Z and leaves V alone.

```asm
; Source    M   X   Instruction       Interpretation
80:D14C   8   8   LDA #$20
80:D14E   8   8   JSR $D1E6
80:D151   8   8   LDA #$56
80:D153   8   8   BIT $1F72         ; BIT sends vertical to N and horizontal to V.
80:D156   8   8   BMI $80:D15A      ; Keep the vertical marker when the sign bit is set, otherwise write a space.
80:D158   8   8   LDA #$20
80:D15A   8   8   JSR $D1E6
80:D15D   8   8   LDA #$20
80:D15F   8   8   JSR $D1E6
80:D162   8   8   LDA #$48
80:D164   8   8   BVS $80:D168      ; After two calls V still represents the horizontal flag.
80:D166   8   8   LDA #$20
80:D168   8   8   JSR $D1E6
80:D16B   8   8   STX $A4           ; Publish the complete status. Cursor 134 on the prepared first entry, 40 after subsequent redraws.
80:D16D   8   8   JSR $CF50         ; The next grant drains the status before the grid starts.
```

### 80:D170

Use the same mask table for row wrap. The mode range here relies on initialization and the masked X command.

```asm
; Source    M   X   Instruction       Interpretation
80:D170   8   8   LDA $1F73
80:D173   8   8   ASL A
80:D174   8   8   TAY
80:D175   8   8   REP #$20
80:D177  16   8   LDA $A55C,Y       ; Y is twice the current mode.
80:D17A  16   8   STA $02           ; Keep the word mask at D+2.
80:D17C  16   8   LDA #$0D28
80:D17F  16   8   STA $10           ; Initialize the first VRAM destination to word $0D28.
80:D181  16   8   LDA $1F6F
80:D184  16   8   STA $00           ; Reuse status scratch as the running tile index.
80:D186  16   8   SEP #$20
80:D188   8   8   LDA #$04
80:D18A   8   8   STA $05           ; Four grants in the outer loop.
80:D18C   8   8   LDA #$04
80:D18E   8   8   STA $04           ; Four row packets per grant.
```

### 80:D190

Each row has a four-byte header and sixteen word entries. The queue cursor stays byte-sized even while the stores are wide.

```asm
; Source    M   X   Instruction       Interpretation
80:D190   8   8   LDX $A4           ; Read the current cursor. Each prior grant can reset it.
80:D192   8   8   LDA #$80
80:D194   8   8   STA $0600,X
80:D197   8   8   INX
80:D198   8   8   LDA $10           ; Use the little-endian VRAM word address at D+$10.
80:D19A   8   8   STA $0600,X
80:D19D   8   8   INX
80:D19E   8   8   LDA $11
80:D1A0   8   8   STA $0600,X
80:D1A3   8   8   INX
80:D1A4   8   8   LDA #$20          ; The packet length is 32 bytes.
80:D1A6   8   8   STA $0600,X
80:D1A9   8   8   INX
80:D1AA   8   8   LDY #$10          ; Y counts 16 entries.
80:D1AC   8   8   LDA $1F71
80:D1AF   8   8   ORA $1F72
80:D1B2   8   8   ORA $01           ; Combine the palette, inherited flip byte and high index bits.
80:D1B4   8   8   XBA               ; XBA moves the attributes into B before loading the low byte.
80:D1B5   8   8   LDA $00
80:D1B7   8   8   REP #$20
80:D1B9  16   8   STA $0600,X       ; Store one complete word, then advance the cursor twice.
80:D1BC  16   8   INX
80:D1BD  16   8   INX
80:D1BE  16   8   INC A             ; Increment the full word. The normal base and each step are multiples of 16.
80:D1BF  16   8   DEY
80:D1C0  16   8   BNE $80:D1B9      ; Keep the running word until the end of this row.
```

### 80:D1C2

Commit one row, advance the destination, then wait after every fourth row.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C2  16   8   STX $A4           ; Publish the byte cursor before applying the next row mask.
80:D1C4  16   8   AND $02           ; Discard attributes and wrap the index only at the row boundary.
80:D1C6  16   8   STA $00
80:D1C8  16   8   LDA $10
80:D1CA  16   8   CLC
80:D1CB  16   8   ADC #$0020        ; Advance by $20 words. The last row starts at $0F08.
80:D1CE  16   8   STA $10
80:D1D0  16   8   SEP #$20
80:D1D2   8   8   DEC $04
80:D1D4   8   8   BNE $80:D190      ; Three more rows share the same cursor before the first grant.
80:D1D6   8   8   JSR $CF50         ; With an empty initial queue the cursor reaches 4 × 36 = 144 bytes.
80:D1D9   8   8   DEC $05
80:D1DB   8   8   BNE $80:D18C      ; Four grants complete the 256 entries. Pad changes here can be consumed before polling.
80:D1DD   8   8   RTS               ; Return with both widths eight and the outer count zero.
```

### 80:D1DE

Hex digit conversion falls through to the two-byte status writer.

```asm
; Source    M   X   Instruction       Interpretation
80:D1DE   8   8   CMP #$0A          ; CMP leaves carry clear for 0..9 and set for $A..F.
80:D1E0   8   8   BCC $80:D1E4
80:D1E2   8   8   ADC #$06          ; ADC adds six plus that carry for the alphabetic digits. The small result clears carry.
80:D1E4   8   8   ADC #$30          ; Add $30, giving $30..39 or $41..46.
80:D1E6   8   8   STA $0600,X       ; Direct calls can bypass conversion and pass a ready status code.
80:D1E9   8   8   INX
80:D1EA   8   8   LDA $00
80:D1EC   8   8   STA $0600,X       ; Write the attribute, then increment X to the next word. No instruction here changes V.
80:D1EF   8   8   INX
80:D1F0   8   8   RTS
```

## Sources

- `tools/parity/test_x1_tile_viewer.py`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `docs/parity/native-code/x1/x1-shared-8089e1.md`
- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `docs/parity/native-code/x1/x1-shared-848373.md`
- `docs/parity/native-code/x3/x3-shared-00d8d2.md`
- `XSharpShared/Engine/Menus/X1PauseMenuRaster.cs`

## Open questions

- No direct JSR or JMP in the source bank, or JSL or JML operand for the 00 or 80 bank alias, was found for $80:CF65. Indirect or diagnostic entry remains possible. A direct CPU test establishes local behavior only.
- The test admits one execution of $80:8168 up to $80:81E2 at each selected wait. The two probes share WRAM. The test seeds controller ports, a clear busy indication and $0BA0=$FF to exclude unrelated work. No interrupt prologue, return, cycle timing, IRQ overlap or PPU output is claimed.
- The viewer has no demonstrated path from X1's separate map inspector at $84:833D. The X3 map inspector uses its own mode record. No identical 13-byte edge tail, 19-byte exchange prefix or 27-byte row prefix was found in the pinned X2 or X3 image. Equivalent code could use different addresses.
- The local writes in X1PauseMenuRaster.Put are a different interface. No call from the viewer to a pause-menu path or equivalent XSharp scene is established. No gameplay discrepancy is assigned from this entry.
