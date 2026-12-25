# X2 — Bubble Crab shield edge runs and BG2 transfer

Static X2 USA trace for event $1E variant 2. Formation and burst share a 96-line vertical mask. Each call places equal edge runs of length k around a middle run of 96 minus twice k. The edges select a vertical scroll 96 higher than the middle. The linked body protection byte is written separately at formation and burst completion. The mask writer starts at $0962. A gated 80-byte copy moves that offset to $0912, exactly the table address in the vertical transfer template. The descriptor loop assigns this record to HDMA channel 5. Blocks in bank $07 execute in place. Bank $08 blocks below are ROM sources for code copied to $7E by reset, with execution offsets $6000 lower. These paths establish the CPU data flow, not the rendered frame.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Barrier direct page | +$33 | 2 | Little-endian owner offset used with X or Y for the body fields. | `07:CCCE`, `07:CD24`, `07:D008`, `07:D056` |
| Body at linked offset | +$08 | 2 | Owner integer Y in world pixels. The mask reads the body twice, independently of the copied child coordinates. | `07:D00A`, `07:D058` |
| Body at linked offset | +$30 | 1 | Protection latch written as one on formation and zero at burst completion. | `07:CCD0`, `07:CD28` |
| Barrier direct page | +$03 | 1 | Even byte offset in the two-entry formation or burst phase table. | `07:CC91`, `07:CC9C`, `07:CCF1`, `07:CCFC`, `07:CD3C` |
| Barrier direct page | +$3B | 2 | Unsigned edge length k in scanlines. Formation passes 45 down to 2. Burst passes 6 through 46 in steps of four. | `07:CCA3`, `07:CCAE`, `07:CCB6`, `07:CD03`, `07:CD2F`, `07:D026`, `07:D038`, `07:D03A`, `07:D048` |
| Low RAM | $1EA0 | 2 | Base vertical scroll word. The second word used by the mask adds $0060 to this value. | `07:CFF6`, `07:CFFE` |
| Low RAM | $1E60 | 2 | Camera Y in integer pixels. The top and bottom count calculations both use this origin. | `07:D012`, `07:D062` |
| Low RAM | $0002 | 2 | Temporary bottom coordinate of the centered 96-line region, equal to body Y plus 48. | `07:D05F`, `07:D06A` |
| WRAM | $7F:D0C0 | 2 | Base vertical scroll word addressed by the padding and middle records. | `07:CFF9`, `07:D01D`, `07:D03F`, `07:D072` |
| WRAM | $7F:D0C2 | 2 | Alternate vertical scroll word for both edges. Only the offset is stored in a run. The DMA descriptor supplies bank $7F. | `07:D001`, `07:D02B`, `07:D04D` |
| WRAM low mirror | $0962 + 3*i | 1 | Count low byte for i from 0 to 4. The preceding word-sized count store is immediately overlapped by the pointer store at offset one. Index four is omitted for a negative bottom remainder. | `07:D01A`, `07:D028`, `07:D03C`, `07:D04A`, `07:D06F` |
| WRAM low mirror | $0963 + 3*i | 2 | Indirect source offset for the same record. Order is $D0C0, $D0C2, $D0C0, $D0C2 and optional $D0C0. | `07:D020`, `07:D02E`, `07:D042`, `07:D050`, `07:D075` |
| WRAM low mirror | $096E or $0971 | 2 | Zero terminator word immediately following the last emitted record. A zero earlier count can terminate interpretation earlier. | `07:D06D`, `07:D07B` |
| WRAM low mirror | $08D1 + 7*i | 1 | Enable byte for seven channels in descending order 7 through 1. The barrier owns indices 2 and 3, at $08DF and $08E6 respectively. | `07:CB5C`, `07:CB68`, `07:CBD8`, `07:CC8E`, `07:CCEE`, `08:815E` |
| Descriptor at $08D1 + 7*i | +$01 | 1 | Transfer mode, $42 in both barrier templates. This sets bit 6 for indirect HDMA and mode 2. | `07:CB5C`, `07:CB68`, `08:8166`, `08:8169` |
| Descriptor at $08D1 + 7*i | +$02 | 1 | Port byte, $10 for vertical at $2110 or $0F for horizontal at $210F. | `07:CB5C`, `07:CB68`, `08:816C`, `08:816F` |
| Descriptor at $08D1 + 7*i | +$03 | 3 | Little-endian address of the low-RAM run table. The vertical descriptor points to $00:0912, the horizontal one to $00:0932. | `07:CB5C`, `07:CB68`, `08:8172`, `08:8178`, `08:817E` |
| Descriptor at $08D1 + 7*i | +$06 | 1 | Indirect bank byte applied to the two-byte offset in a run. Both templates use $7F. | `07:CB5C`, `07:CB68`, `08:8184`, `08:8187` |
| NMI direct page | $C4 | 1 | HDMAEN shadow. Descriptor order and the extra final shift place vertical at $20 and horizontal at $10. | `08:8158`, `08:818B`, `08:819A`, `08:8314`, `08:8316` |
| WRAM low mirror | $0952 | 80 | Pending table bytes copied in one gated MVN. The vertical writer begins 16 bytes from the start. | `07:D005`, `07:D01A`, `08:831D`, `08:8323`, `08:8326` |
| WRAM low mirror | $0902 | 80 | Published table bytes including the vertical mask at $0912. There is no copy when the aggregate mask is zero on this path. | `08:8319`, `08:8320`, `08:8326` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:CAFE` | `02 CB` | `07` | `07:CB02` | `07:CAFA` | Program-bank first word selects barrier setup at state zero. |
| `07:CC96` | `9A CC` | `07` | `07:CC9A` | `07:CC93` | First burst phase word seeds the edge length. |
| `07:CC98` | `AC CC` | `07` | `07:CCAC` | `07:CC93` | Second burst phase word advances the stored edge length. |
| `07:CCF6` | `FA CC` | `07` | `07:CCFA` | `07:CCF3` | First formation phase word seeds the edge length and protects the body. |
| `07:CCF8` | `2D CD` | `07` | `07:CD2D` | `07:CCF3` | Second formation phase word decrements the existing edge length. |
| `07:CCE9` | `F4 CF` | `07` | `07:CFF4` | `07:CCE8` | Program-bank JSR operand on a nonterminal burst step. |
| `07:CD42` | `F4 CF` | `07` | `07:CFF4` | `07:CD41` | Program-bank JSR operand on a nonterminal formation step. |
| `06:C6AD` | `12 09 00` | encoded | `00:0912` | `07:CB5C` | Vertical template bytes +3 through +5 copied to $08E2..08E4 by MVN. The descriptor loop reads them at X = $0E for channel 5. |
| `06:C6B4` | `32 09 00` | encoded | `00:0932` | `07:CB68` | Horizontal template bytes +3 through +5 copied to $08E9..08EB by MVN. The descriptor loop reads them at X = $15 for channel 4. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:CAF8

Choose between loading and updating the barrier.

```asm
; Source    M   X   Instruction       Interpretation
07:CAF8   8   8   LDX $01           ; The major state selects a byte offset into the two-word program-bank table.
07:CAFA   8   8   JSR ($CAFE,X)     ; Call the initializer on offset zero. Offset two skips directly to the owner-following code.
07:CAFD   8   8   RTL
```

### 07:CB02

Install the two seven-byte BG2 transfer descriptors.

```asm
; Source    M   X   Instruction       Interpretation
07:CB02   8   8   LDA #$02
07:CB04   8   8   STA $01           ; Set major state $02 so this setup runs once per initialization.
07:CB06   8   8   LDA $00C1
07:CB09   8   8   AND #$FD
07:CB0B   8   8   STA $00C1         ; Clear bit 1 in the main-screen mirror.
07:CB0E   8   8   LDA $00C2
07:CB11   8   8   AND #$FD
07:CB13   8   8   STA $00C2         ; Clear the corresponding sub-screen bit.
07:CB16   8   8   LDA #$0B
07:CB18   8   8   STA $28           ; Select receiver $0B.
07:CB1A   8   8   STZ $30           ; Clear the child byte +$30. This is distinct from the owner's protection byte.
07:CB1C   8   8   LDA #$01
07:CB1E   8   8   STA $0E           ; Initialize +$0E to one.
07:CB20   8   8   LDA #$0A
07:CB22   8   8   STA $1E99         ; Write $0A to both shared state bytes.
07:CB25   8   8   STA $1EAA
07:CB28   8   8   STZ $3B           ; Clear only the low byte of +$3B before using a word accumulator.
07:CB2A   8   8   REP #$20
07:CB2C  16   8   LDA #$01E0
07:CB2F  16   8   STA $12           ; Store the default word pair $01E0 and $0538 at +$12 and +$14.
07:CB31  16   8   LDA #$0538
07:CB34  16   8   STA $14
07:CB36  16   8   LDA $1FAD
07:CB39  16   8   AND #$00FF
07:CB3C  16   8   CMP #$0003
07:CB3F  16   8   BEQ $07:CB4B      ; Stage $03 keeps this pair. All other stages receive $0120 and $05D8.
07:CB41  16   8   LDA #$0120
07:CB44  16   8   STA $12
07:CB46  16   8   LDA #$05D8
07:CB49  16   8   STA $14
07:CB4B  16   8   LDA #$C6A0
07:CB4E  16   8   STA $20           ; Store $C6A0 in the child word at +$20.
07:CB50  16   8   REP #$10
07:CB52  16  16   PHB               ; Save DBR across both block moves. The accumulator and index registers are 16 bits.
07:CB53  16  16   LDX #$C6AA        ; Vertical template begins at $06:C6AA.
07:CB56  16  16   LDY #$08DF        ; Destination is $00:08DF, two seven-byte records after the start at $08D1.
07:CB59  16  16   LDA #$0006        ; MVN consumes A plus one bytes, so six encodes seven bytes.
07:CB5C  16  16   MVN $06,$00       ; Encoded destination bank $00 and source bank $06. The vertical template starts disabled and supplies mode $42, port $10, table $00:0912 and indirect bank $7F.
07:CB5F  16  16   LDX #$C6B1        ; Next template begins at $06:C6B1.
07:CB62  16  16   LDY #$08E6
07:CB65  16  16   LDA #$0006
07:CB68  16  16   MVN $06,$00       ; Copy the horizontal template to $00:08E6. It selects port $0F and table $00:0932.
07:CB6B  16  16   PLB               ; Restore the actor data bank.
07:CB6C  16  16   SEP #$30          ; Restore byte accumulator and indexes before falling through to the owner-following code.
```

### 07:CBD8

Disable the vertical channel on the stable path.

```asm
; Source    M   X   Instruction       Interpretation
07:CBD8   8   8   STZ $08DF         ; Only the descriptor enable byte is cleared here. There is no owner protection write.
07:CBDB   8   8   RTS
```

### 07:CC8C

Arm the vertical transfer for burst.

```asm
; Source    M   X   Instruction       Interpretation
07:CC8C   8   8   LDA #$01
07:CC8E   8   8   STA $08DF         ; Enable descriptor $08DF on each visit, including the completion visit.
07:CC91   8   8   LDX $03
07:CC93   8   8   JMP ($CC96,X)     ; Offset zero enters setup. Offset two skips straight to the counter update.
```

### 07:CC9A

Initialize burst before the first increment.

```asm
; Source    M   X   Instruction       Interpretation
07:CC9A   8   8   LDA #$02
07:CC9C   8   8   STA $03           ; Select phase two for future visits.
07:CC9E   8   8   REP #$20
07:CCA0  16   8   LDA #$0002
07:CCA3  16   8   STA $3B           ; Seed the word edge length with two.
07:CCA5  16   8   LDA #$0001
07:CCA8  16   8   STA $7FCD92       ; The word write sets status to one and clears the neighboring wave request. Fall through with a 16-bit accumulator.
```

### 07:CCAC

Increase the edge length and release the owner only on completion.

```asm
; Source    M   X   Instruction       Interpretation
07:CCAC   8   8   REP #$20          ; The direct phase-two entry has byte A. REP also accepts a wide A from burst setup.
07:CCAE  16   8   INC $3B           ; Four word increments per visit. The first computed length is six.
07:CCB0  16   8   INC $3B
07:CCB2  16   8   INC $3B
07:CCB4  16   8   INC $3B
07:CCB6  16   8   LDA $3B
07:CCB8  16   8   CMP #$0030
07:CCBB  16   8   BMI $07:CCE6      ; BMI tests the sign of k minus 48. Values 6 through 46 in steps of four enter the mask path. The twelfth update reaches 50.
07:CCBD  16   8   SEP #$20
07:CCBF   8   8   STZ $02           ; Clear both mode bytes when no further mask is required.
07:CCC1   8   8   STZ $03
07:CCC3   8   8   LDA #$00
07:CCC5   8   8   STA $7FCD92       ; Zero status with a byte write.
07:CCC9   8   8   JSR $D081         ; Refresh the palette using the now-zero status. The helper returns with byte A and indexes.
07:CCCC   8   8   REP #$10
07:CCCE   8  16   LDX $33           ; Load the 16-bit owner offset from the child.
07:CCD0   8  16   STZ $0030,X       ; Clear the owner's protection byte. This is separate from writing the edge pattern.
07:CCD3   8  16   SEP #$10
07:CCD5   8   8   LDA $00C1
07:CCD8   8   8   AND #$FD
07:CCDA   8   8   STA $00C1         ; Clear bit 1 in the main-screen mirror.
07:CCDD   8   8   LDA $00C2
07:CCE0   8   8   AND #$FD
07:CCE2   8   8   STA $00C2         ; Clear bit 1 in the sub-screen mirror.
07:CCE5   8   8   RTS
```

### 07:CCE6

Submit an intermediate burst pattern.

```asm
; Source    M   X   Instruction       Interpretation
07:CCE6  16   8   SEP #$20          ; Narrow A before the local call. The index is still a byte.
07:CCE8   8   8   JSR $CFF4         ; The shared mask writer restores byte A and indexes before RTS.
07:CCEB   8   8   RTS
```

### 07:CCEC

Arm the vertical transfer for formation.

```asm
; Source    M   X   Instruction       Interpretation
07:CCEC   8   8   LDA #$01
07:CCEE   8   8   STA $08DF         ; Enable the same descriptor as burst.
07:CCF1   8   8   LDX $03
07:CCF3   8   8   JMP ($CCF6,X)     ; Index two words by phase byte $00 or $02.
```

### 07:CCFA

Set formation HP, body protection and the initial edge length.

```asm
; Source    M   X   Instruction       Interpretation
07:CCFA   8   8   LDA #$02
07:CCFC   8   8   STA $03           ; Select countdown phase $02.
07:CCFE   8   8   REP #$20
07:CD00  16   8   LDA #$002E
07:CD03  16   8   STA $3B           ; Initialize the edge length to 46 as a word.
07:CD05  16   8   SEP #$30
07:CD07   8   8   JSR $D081         ; The palette helper takes and returns byte A and indexes.
07:CD0A   8   8   LDA $00C1
07:CD0D   8   8   ORA #$02
07:CD0F   8   8   STA $00C1         ; Enable bit 1 in the main-screen mirror.
07:CD12   8   8   LDA $00C2
07:CD15   8   8   ORA #$02
07:CD17   8   8   STA $00C2         ; Enable bit 1 in the sub-screen mirror.
07:CD1A   8   8   LDA #$23
07:CD1C   8   8   STA $27           ; Initialize child HP to decimal 35.
07:CD1E   8   8   LDA #$02
07:CD20   8   8   STA $26           ; Store two in child byte +$26.
07:CD22   8   8   REP #$10
07:CD24   8  16   LDX $33           ; Read the owner link with 16-bit indexes while A remains a byte.
07:CD26   8  16   LDA #$01
07:CD28   8  16   STA $0030,X       ; Write one to the owner's +$30 protection byte.
07:CD2B   8  16   SEP #$10          ; Return indexes to byte width and immediately perform the first decrement.
```

### 07:CD2D

Decrement the forming edge before deciding whether to draw.

```asm
; Source    M   X   Instruction       Interpretation
07:CD2D   8   8   REP #$20
07:CD2F  16   8   DEC $3B           ; Decrement the word on every visit, including entry.
07:CD31  16   8   LDA $3B
07:CD33  16   8   DEC A             ; Decrement a copy in A for the comparison. Memory is unchanged here.
07:CD34  16   8   BNE $07:CD3F      ; Stored lengths 45 down to 2 produce 44 mask calls. Stored length one ends the formation on visit 45.
07:CD36  16   8   SEP #$20
07:CD38   8   8   DEC $3B           ; Zero the remaining low byte, leaving the high byte already zero.
07:CD3A   8   8   STZ $02           ; Clear mode and phase. The owner's protection remains set.
07:CD3C   8   8   STZ $03
07:CD3E   8   8   RTS
```

### 07:CD3F

Submit an intermediate formation pattern.

```asm
; Source    M   X   Instruction       Interpretation
07:CD3F  16   8   SEP #$20          ; Restore byte A before the call.
07:CD41   8   8   JSR $CFF4         ; Same mask writer as on the burst path.
07:CD44   8   8   RTS
```

### 07:CFF4

Write the vertical mask as overlapping count and pointer words.

```asm
; Source    M   X   Instruction       Interpretation
07:CFF4   8   8   REP #$30          ; Both callers use byte widths. Switch A, X and Y to words until the final SEP.
07:CFF6  16  16   LDA $1EA0
07:CFF9  16  16   STA $7FD0C0       ; Keep the unmodified scroll from $1EA0 in the word at $7F:D0C0.
07:CFFD  16  16   CLC
07:CFFE  16  16   ADC #$0060
07:D001  16  16   STA $7FD0C2       ; Store the second scroll at $7F:D0C2, adding 96 modulo 65536.
07:D005  16  16   LDX #$0010        ; Offset $10 into $0952 puts the first record at $0962. Each record advances X by three.
07:D008  16  16   LDY $33           ; Read the linked owner slot, then the owner integer Y at +$08.
07:D00A  16  16   LDA $0008,Y
07:D00D  16  16   SEC
07:D00E  16  16   SBC #$0030
07:D011  16  16   SEC
07:D012  16  16   SBC $1E60         ; Subtract camera Y after subtracting 48. The second SEC starts a separate subtraction.
07:D015  16  16   BPL $07:D01A      ; A negative result becomes zero. There is no upper cap or split in this writer.
07:D017  16  16   LDA #$0000
07:D01A  16  16   STA $0952,X       ; Write a count word at $0962. Only its low byte survives.
07:D01D  16  16   LDA #$D0C0
07:D020  16  16   STA $0953,X       ; Write $D0C0 at $0963, overlapping the high count byte and supplying a two-byte indirect pointer.
07:D023  16  16   INX
07:D024  16  16   INX
07:D025  16  16   INX
07:D026  16  16   LDA $3B
07:D028  16  16   STA $0952,X       ; Record two at $0965 gets the low byte of edge length k.
07:D02B  16  16   LDA #$D0C2
07:D02E  16  16   STA $0953,X       ; Select $7F:D0C2 for the first edge. The template supplies bank $7F.
07:D031  16  16   INX
07:D032  16  16   INX
07:D033  16  16   INX
07:D034  16  16   LDA #$0060
07:D037  16  16   SEC
07:D038  16  16   SBC $3B           ; Subtract the first k with carry set. The verified callers keep k below 48, so this subtraction cannot borrow.
07:D03A  16  16   SBC $3B           ; Subtract k a second time using the preceding carry.
07:D03C  16  16   STA $0952,X       ; Store the middle count at $0968. It equals 96 minus twice k on both caller paths.
07:D03F  16  16   LDA #$D0C0
07:D042  16  16   STA $0953,X       ; The middle run uses the original scroll at $7F:D0C0.
07:D045  16  16   INX
07:D046  16  16   INX
07:D047  16  16   INX
07:D048  16  16   LDA $3B
07:D04A  16  16   STA $0952,X       ; Record four at $096B repeats the same edge count.
07:D04D  16  16   LDA #$D0C2
07:D050  16  16   STA $0953,X       ; Use the shifted scroll again for the lower edge.
07:D053  16  16   INX
07:D054  16  16   INX
07:D055  16  16   INX
07:D056  16  16   LDY $33           ; Reload the owner link for the bottom calculation.
07:D058  16  16   LDA $0008,Y
07:D05B  16  16   CLC
07:D05C  16  16   ADC #$0030
07:D05F  16  16   STA $0002         ; Save owner integer Y plus 48 as a temporary word in low RAM.
07:D062  16  16   LDA $1E60
07:D065  16  16   CLC
07:D066  16  16   ADC #$00E0
07:D069  16  16   SEC
07:D06A  16  16   SBC $0002         ; Compute camera Y plus 224 minus the saved bottom.
07:D06D  16  16   BMI $07:D07B      ; Skip the final padding record on a negative result. Zero is still stored as a count.
07:D06F  16  16   STA $0952,X       ; Optional fifth count starts at $096E.
07:D072  16  16   LDA #$D0C0
07:D075  16  16   STA $0953,X       ; The final padding also uses the original scroll.
07:D078  16  16   INX
07:D079  16  16   INX
07:D07A  16  16   INX
07:D07B  16  16   STZ $0952,X       ; Clear two bytes at the current record start, $096E without padding or $0971 with it.
07:D07E  16  16   SEP #$30          ; Restore both widths to eight bits before returning.
07:D080   8   8   RTS
```

### 08:8158

Begin the seven-channel loop at relocated $7E:2158.

Executed from `7E:2158` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8158  7E:2158   8   8   STZ $C4           ; The preceding SEP #$30 selects byte registers. Clear the mask in direct page zero.
08:815A  7E:215A   8   8   LDX #$00          ; Start the descriptor byte offset at zero.
08:815C  7E:215C   8   8   LDY #$70          ; Channel register offsets descend from $70 to $10.
08:815E  7E:215E   8   8   LDA $08D1,X
08:8161  7E:2161   8   8   BNE $08:8166      ; A nonzero first byte enables programming for this descriptor.
08:8163  7E:2163   8   8   CLC
08:8164  7E:2164   8   8   BRA $08:818B      ; Disabled entries branch to $7E:218B with carry clear.
```

### 08:8166

Program enabled descriptors, then shift each result into the channel mask.

Executed from `7E:2166` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8166  7E:2166   8   8   LDA $08D2,X
08:8169  7E:2169   8   8   STA $4300,Y       ; Write the transfer mode. For X = $0E, Y = $50 and this is channel 5 at $4350.
08:816C  7E:216C   8   8   LDA $08D3,X
08:816F  7E:216F   8   8   STA $4301,Y       ; Write the destination port. Vertical uses $10 for BG2 vertical scroll. Horizontal uses $0F on channel 4.
08:8172  7E:2172   8   8   LDA $08D4,X
08:8175  7E:2175   8   8   STA $4302,Y       ; Write the low table byte from descriptor +3.
08:8178  7E:2178   8   8   LDA $08D5,X
08:817B  7E:217B   8   8   STA $4303,Y       ; Write the high table byte from descriptor +4.
08:817E  7E:217E   8   8   LDA $08D6,X
08:8181  7E:2181   8   8   STA $4304,Y       ; Descriptor +5 chooses table bank $00 for the shield.
08:8184  7E:2184   8   8   LDA $08D7,X
08:8187  7E:2187   8   8   STA $4307,Y       ; Descriptor +6 chooses indirect source bank $7F.
08:818A  7E:218A   8   8   SEC               ; Set carry when a descriptor is active.
08:818B  7E:218B   8   8   ROL $C4           ; Shift the descriptor result into the accumulating byte. Disabled entries join here with carry clear.
08:818D  7E:218D   8   8   TXA
08:818E  7E:218E   8   8   CLC
08:818F  7E:218F   8   8   ADC #$07          ; Advance X by seven bytes.
08:8191  7E:2191   8   8   TAX
08:8192  7E:2192   8   8   TYA
08:8193  7E:2193   8   8   SEC
08:8194  7E:2194   8   8   SBC #$10          ; Step one channel toward zero.
08:8196  7E:2196   8   8   TAY
08:8197  7E:2197   8   8   BNE $08:815E      ; Loop back to $7E:215E until channel 1 has been considered.
08:8199  7E:2199   8   8   CLC
08:819A  7E:219A   8   8   ROL $C4           ; Insert a zero bit for channel 0. The third and fourth descriptors now occupy bits 5 and 4.
08:819C  7E:219C   8   8   RTS
```

### 08:8314

Publish the mask and copy the pending low-RAM rows at $7E:2314.

Executed from `7E:2314` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8314  7E:2314   8   8   LDA $C4           ; On this gated NMI path the current $C4 byte holds the enable mask.
08:8316  7E:2316   8   8   STA $420C         ; Publish the enable mask to HDMAEN. The store preserves Z.
08:8319  7E:2319   8   8   BEQ $08:832B      ; Zero skips the block move and branches to $7E:232B. Any enabled channel permits the whole copy.
08:831B  7E:231B   8   8   REP #$30          ; Switch A and both indexes to words for MVN.
08:831D  7E:231D  16  16   LDX #$0952        ; Source starts at $00:0952. The vertical mask is at offset $10.
08:8320  7E:2320  16  16   LDY #$0902        ; Destination starts at $00:0902, placing that same offset at $00:0912.
08:8323  7E:2323  16  16   LDA #$004F        ; A plus one is $50 bytes.
08:8326  7E:2326  16  16   MVN $00,$00       ; Copy ascending from bank $00 into bank $00. The source range ends at $09A1 and the destination at $0951.
08:8329  7E:2329  16  16   SEP #$30          ; Restore byte widths.
```

## Sources

- `MegaEDXCore/Research/mmx2-bubble-crab.json`
- `docs/bosses/review/bubble-crab/Timing.md`
- `docs/bosses/review/bubble-crab/Art.md`
- `XSharp.Bosses.X2/Controllers/BubbleCrabBarrierAnimation.cs`
- `XSharp.Bosses.X2/Controllers/BubbleCrabControl.cs`
- `XSharp.Bosses.X2/BubbleCrabBarrier.cs`
- `XSharp.Tests/X2BubbleCrabAnimationTests.cs`
- `docs/parity/native-code/x2/x2-bubble-crab.md`
- `docs/parity/native-code/x2/x2-interrupts.md`

## Open questions

- The body index at +$33 and the camera origin at $1E60 are inputs. For relative Y from 49 to 175 inclusive, the five counts are positive, below 128 and sum to 224. Relative Y at or below 48 numerically yields a zero first count near the top. Relative Y = 176 yields first count $80 and last count zero. Neither extreme is handled by splitting the first run. Zero and bit 7 have special HDMA meanings. These boundary inputs are arithmetic cases, not observed body positions.
- BubbleCrabBarrierAnimation.Includes uses symmetric body-relative bounds. Its radius matches the middle run for the ordinary nonterminal counters. BubbleCrabBarrier renders only source rows 0 through 55. Neither the radius check nor the existing actor-relative tests establish the effects of viewport clipping, a zero first count, HDMA scheduling or display latency.
- Static analysis does not establish which NMI path ran on a given frame, whether another actor rewrote the template or whether the child received consecutive scheduled updates. The initializer and protection stores assume the linked body slot is valid. No live comparison was performed.
