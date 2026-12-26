# X1 — Stage 01 alternating background scroll lists

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Both type 1 ID $27 records are in stage 01. The local image and package agree on zero-based indices 1 and 28 at (128,352) and (4128,352), parameter zero. Initialization rejects another active copy, installs a seven-byte indirect HDMA descriptor for channel 5, then runs the same two builders as subsequent updates. The routine alternates two 36-byte data buffers and advances the low-four-bit phase every fourth call. The vertical split uses the background coordinate at $1E90 and the fixed value 760, independent of either placement X. The descriptor targets register $2110. This establishes the CPU control flow and list layout only.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect slot at D | +$00 | 1 | Activity byte. The ordinary pass admits any nonzero value. The alternate controller call also requires bit 7. | `80:D363`, `80:D388`, `80:D38C` |
| Effect slot at D | +$0A | 1 | Pool-local selector $27 doubled to index the 16-bit word table in program bank $80. | `80:D36B`, `80:D392` |
| Effect slot at D | +$01 | 1 | Zero for duplicate detection and descriptor setup. Any nonzero value resumes the two builders. | `82:F7C1`, `82:F7D0` |
| Effect slot at D | +$0C | 2 | Word phase counter. Initialization clears the placement pointer and starts at phase zero. Only the low four bits affect sample lookup. | `82:F7D6`, `82:F8D1`, `82:F8FB` |
| Effect slot at D | +$0F | 1 | Bit zero selects offset 0 or $24 for both builders. Cleared as a byte and toggled with a word XOR that preserves adjacent +$10. | `82:F7D2`, `82:F7F3`, `82:F7F8`, `82:F800`, `82:F8AF` |
| Effect slot at D | +$14 | 2 | Four-call divider. Updates 1 through 4 use the initial phase, then update 5 uses the next phase. | `82:F7DB`, `82:F8F2`, `82:F8F9` |
| ROM bank $86 | $DF9A | 7 | Channel record. Enable 1, mode $42, target port $10, list address $00:0AE6 and indirect bank $7F. The register loader walks seven-byte records from channel 7 downward. | `82:F7DE`, `82:F7E7` |
| ROM bank $86 | $DFA1 | 16 | Cyclic unsigned offsets with observed range 0 through 3. Byte indexing despite the word load. | `82:F8D3`, `82:F8D7`, `82:F8DA` |
| Low WRAM | $0AAF | 7 | Destination of the channel record at byte offset 14 from $0AA1. This is channel 5 in the descending writer. | `82:F7E1`, `82:F7E7` |
| Low WRAM | $1E90 | 2 | Background Y in integer pixels. Used for base scroll, phase offset and both segment counts. | `82:F812`, `82:F84F`, `82:F8B7`, `82:F8C4`, `82:F8DE` |
| Low WRAM | $0000 | 2 | Shared scratch. The fill loop decrements 16 through zero. The next builder overwrites it with 0 or $24. | `82:F8C1`, `82:F8ED`, `82:F808`, `82:F846`, `82:F88C` |
| Low WRAM | $0B36 | 53 | Maximum working extent, up to 17 packed records followed by a zero word. Each record has one control byte and a little-endian indirect address. | `82:F80B`, `82:F82A`, `82:F834`, `82:F86B`, `82:F875`, `82:F8A8` |
| Low WRAM | $0AE6 | 53 | Published copy within the 80-byte transfer from $0B22 to $0AD2. The channel record supplies this address. | `80:8413`, `80:8416`, `80:841C` |
| WRAM bank $7F | $DA1A | 72 | Two buffers at $DA1A and $DA3E, each with 17 sample words and one unmodified word at $DA3C or $DA60. | `82:F8B4`, `82:F8BA`, `82:F8E1`, `82:F875`, `82:F8A2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Test narrow display bounds without running the selected state. |
| `80:F41D` | `0E F5` | `80` | `80:F50E` | `80:D36F` | Word at $80:F3CF plus twice ID $27. Both $80:D36F and $80:D396 read this entry. |
| `80:F50F` | `C1 F7 82` | encoded | `82:F7C1` | `80:F50E` | Enter the long routine with byte registers and D pointing at the current 32-byte slot. |
| `82:F7C6` | `3A A2 84` | encoded | `84:A23A` | `82:F7C5` | Count other occupied 32-byte slots of this same type. The service restores A8/X8 with Y holding twice the count. |
| `82:F7CD` | `98 83 82` | encoded | `82:8398` | `82:F7CC` | Otherwise release just this slot without rearming the placement. |
| `82:F7EE` | `AC F8` | `82` | `82:F8AC` | `82:F7ED` | Fill the selected 17-sample array and its adjacent base word. Returns A16/X16. |
| `82:F7F1` | `FD F7` | `82` | `82:F7FD` | `82:F7F0` | Emit indirect records for that same array before changing the selector. |
| `86:DF9D` | `E6 0A 00` | encoded | `00:0AE6` | `82:F7E7` | The three address bytes at offsets 3 through 5 of the descriptor copied by MVN point to the published list. The separate byte at +6 supplies bank $7F for indirect payloads. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Run the ordinary type 1 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at $1928.
80:D360  16   8   TCD               ; Select this slot as direct page.
80:D361  16   8   SEP #$30          ; Select byte A and indexes before the state call.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip empty activity bytes.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear display bit 7 before invoking the controller.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double +$0A for a program-bank word index.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Resolve this ID through the $80:F3CF directory.
80:D372   8   8   REP #$21          ; Widen A and clear carry.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance by 32 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Loop below $1D08, giving 31 candidate slots.
80:D37D  16   8   SEP #$30          ; Restore both byte widths.
80:D37F   8   8   RTS
```

### 80:D380

Check the alternate pass before using the same directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928        ; Use the same slot base.
80:D385  16   8   TCD               ; Install the slot address in D.
80:D386  16   8   SEP #$30          ; Use 8-bit A and indexes for the activity test.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Empty slots bypass all processing.
80:D38C   8   8   BPL $80:D39B      ; Nonnegative activity skips the controller on this pass.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear display bit 7 for a full update.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A             ; Double the same ID byte.
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Invoke the same bank-$80 word table only for negative activity.
80:D399   8   8   BRA $80:D3A3      ; Skip the display-only route.
```

### 80:D39B

Handle the display-only path and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; If +$0E bit 7 is clear, advance immediately.
80:D39F   8   8   JSL $8280B4       ; Test narrow display bounds without running the selected state.
80:D3A3   8   8   REP #$21          ; Widen A and clear carry.
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance by the same 32-byte stride.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Stop below the exclusive limit $1D08.
80:D3AE  16   8   SEP #$30          ; Restore both byte widths.
80:D3B0   8   8   RTS
```

### 80:F50E

Call the selected effect.

```asm
; Source    M   X   Instruction       Interpretation
80:F50E   8   8   JSL $82F7C1       ; Enter the long routine with byte registers and D pointing at the current 32-byte slot.
80:F512   8   8   RTS
```

### 82:F7C1

Admit only one active controller.

```asm
; Source    M   X   Instruction       Interpretation
82:F7C1   8   8   LDX $01           ; Load the phase byte with X8.
82:F7C3   8   8   BNE $82:F7EB      ; Any nonzero phase resumes at the two builders.
82:F7C5   8   8   JSL $84A23A       ; Count other occupied 32-byte slots of this same type. The service restores A8/X8 with Y holding twice the count.
82:F7C9   8   8   TYA
82:F7CA   8   8   BEQ $82:F7D0      ; Zero permits initialization.
82:F7CC   8   8   JML $828398       ; Otherwise release just this slot without rearming the placement.
```

### 82:F7D0

Install the indirect scroll descriptor.

```asm
; Source    M   X   Instruction       Interpretation
82:F7D0   8   8   INC $01           ; Advance phase 0 to 1.
82:F7D2   8   8   STZ $0F           ; Clear just the buffer selector byte.
82:F7D4   8   8   REP #$30          ; Widen A and both indexes.
82:F7D6  16  16   STZ $0C           ; The normal placement back-reference is replaced by a zero phase word.
82:F7D8  16  16   LDA #$0004
82:F7DB  16  16   STA $14           ; Start the phase divider at 4.
82:F7DD  16  16   PHB
82:F7DE  16  16   LDX #$DF9A        ; Source offset in bank $86.
82:F7E1  16  16   LDY #$0AAF        ; Destination in bank $00, third seven-byte descriptor from $0AA1.
82:F7E4  16  16   LDA #$0006        ; MVN takes a count minus one, so transfer seven bytes.
82:F7E7  16  16   MVN $86,$00       ; Encoded operands $00,$86 mean destination bank $00 and source bank $86. Copy $86:DF9A to $00:0AAF.
82:F7EA  16  16   PLB               ; Restore the previous data bank before the absolute ROM lookup.
```

### 82:F7EB

Update both structures, then change the selected buffer.

```asm
; Source    M   X   Instruction       Interpretation
82:F7EB  16  16   REP #$30          ; Initialization falls through with word registers. A resumed call arrives here with byte registers. Force A16/X16 for both builders.
82:F7ED  16  16   JSR $F8AC         ; Fill the selected 17-sample array and its adjacent base word. Returns A16/X16.
82:F7F0  16  16   JSR $F7FD         ; Emit indirect records for that same array before changing the selector.
82:F7F3  16  16   LDA $0F
82:F7F5  16  16   EOR #$0001        ; Toggle only bit zero of the word starting at +$0F.
82:F7F8  16  16   STA $0F           ; The high byte at +$10 survives unchanged.
82:F7FA  16  16   SEP #$30          ; Restore A8/X8 on the active return.
82:F7FC   8   8   RTL
```

### 82:F8AC

Fill one buffer from a cyclic 16-entry displacement table.

```asm
; Source    M   X   Instruction       Interpretation
82:F8AC  16  16   LDX #$0000
82:F8AF  16  16   LDA $0F
82:F8B1  16  16   LSR A
82:F8B2  16  16   BCC $82:F8B7      ; Shift bit zero into carry. Clear selects the first array.
82:F8B4  16  16   LDX #$0024        ; Set selects a byte displacement of 36.
82:F8B7  16  16   LDA $1E90
82:F8BA  16  16   STA $7FDA3C,X     ; Save unmodified background Y in the word immediately following this array.
82:F8BE  16  16   LDA #$0010
82:F8C1  16  16   STA $0000         ; Initialize a descending word counter to 16.
82:F8C4  16  16   LDA $1E90
82:F8C7  16  16   SEC
82:F8C8  16  16   SBC #$02F8        ; Subtract the 760-pixel boundary.
82:F8CB  16  16   BPL $82:F8D0      ; Keep a nonnegative signed subtraction. Otherwise substitute zero.
82:F8CD  16  16   LDA #$0000
82:F8D0  16  16   CLC
82:F8D1  16  16   ADC $0C           ; Add the current phase word.
82:F8D3  16  16   AND #$000F        ; Only the low four bits index the ROM array.
82:F8D6  16  16   TAY
82:F8D7  16  16   LDA $DFA1,Y       ; Under DBR $86 the 16-bit read begins at $86:DFA1 plus byte index Y.
82:F8DA  16  16   AND #$00FF        ; Only the low byte contributes. Index 15 therefore ignores the next byte after the table.
82:F8DD  16  16   CLC
82:F8DE  16  16   ADC $1E90         ; Add unsigned displacement to the current background coordinate.
82:F8E1  16  16   STA $7FDA1A,X     ; Store one word in $7F:DA1A or $7F:DA3E plus twice the sample index.
82:F8E5  16  16   TYA
82:F8E6  16  16   INC A
82:F8E7  16  16   AND #$000F        ; Wrap the next index modulo 16.
82:F8EA  16  16   TAY
82:F8EB  16  16   INX
82:F8EC  16  16   INX
82:F8ED  16  16   DEC $0000         ; Decrement after storing.
82:F8F0  16  16   BPL $82:F8D7      ; BPL includes zero, so seventeen words are written. The final sample repeats the first.
82:F8F2  16  16   DEC $14           ; Count one completed array, including the admission update.
82:F8F4  16  16   BNE $82:F8FD      ; A nonzero divider leaves the phase untouched.
82:F8F6  16  16   LDA #$0004
82:F8F9  16  16   STA $14           ; Reload four on expiry.
82:F8FB  16  16   INC $0C           ; Advance the phase after the array has been filled.
82:F8FD  16  16   RTS
```

### 82:F7FD

Build the leading constant segment as zero, one or two records.

```asm
; Source    M   X   Instruction       Interpretation
82:F7FD  16  16   LDX #$0000
82:F800  16  16   LDA $0F
82:F802  16  16   LSR A
82:F803  16  16   BCC $82:F808      ; Read the same selector bit used for the data fill.
82:F805  16  16   LDX #$0024        ; Select offset $24 for the alternate buffer.
82:F808  16  16   STX $0000         ; Reuse absolute scratch word zero for this offset.
82:F80B  16  16   LDX #$0014        ; Begin at $0B22 plus $14, the working list at $0B36.
82:F80E  16  16   LDA #$02F8
82:F811  16  16   SEC
82:F812  16  16   SBC $1E90         ; Compute 760 minus background Y.
82:F815  16  16   BEQ $82:F84F      ; Zero produces no leading record.
82:F817  16  16   BMI $82:F84F      ; A negative result also skips this segment.
82:F819  16  16   CMP #$0071
82:F81C  16  16   BCC $82:F83F      ; Counts 1 through 112 use a single record.
82:F81E  16  16   CMP #$00E0
82:F821  16  16   BCC $82:F826      ; Cap longer runs at 224 before splitting.
82:F823  16  16   LDA #$00E0
82:F826  16  16   TAY
82:F827  16  16   LDA #$0070
82:F82A  16  16   STA $0B22,X       ; Store the first 112-count word. The subsequent pointer write overlaps its high byte.
82:F82D  16  16   LDA #$DA3C
82:F830  16  16   CLC
82:F831  16  16   ADC $0000
82:F834  16  16   STA $0B23,X       ; Store the selected constant-word address at record offset one.
82:F837  16  16   TYA
82:F838  16  16   INX
82:F839  16  16   INX
82:F83A  16  16   INX
82:F83B  16  16   SEC
82:F83C  16  16   SBC #$0070        ; After a three-byte stride subtract 112 for the remainder.
82:F83F  16  16   STA $0B22,X       ; Write the single or remaining count.
82:F842  16  16   LDA #$DA3C
82:F845  16  16   CLC
82:F846  16  16   ADC $0000
82:F849  16  16   STA $0B23,X       ; Point at $7F:DA3C or $7F:DA60. The indirect bank comes from the descriptor.
82:F84C  16  16   INX
82:F84D  16  16   INX
82:F84E  16  16   INX               ; Third increment advances to the next packed record.
```

### 82:F84F

Emit repeated 16-line groups for the lower region.

```asm
; Source    M   X   Instruction       Interpretation
82:F84F  16  16   LDA $1E90
82:F852  16  16   CLC
82:F853  16  16   ADC #$00E0        ; Add 224 before subtracting the fixed split coordinate.
82:F856  16  16   SEC
82:F857  16  16   SBC #$02F8        ; The word subtraction wraps. No signed negative check follows.
82:F85A  16  16   CMP #$0011        ; Compare the remaining count against 17.
82:F85D  16  16   BCC $82:F882      ; Values 0 through 16 use the tail record.
82:F85F  16  16   CMP #$00E0
82:F862  16  16   BCC $82:F867      ; Cap the unsigned count at 224.
82:F864  16  16   LDA #$00E0
82:F867  16  16   TAY
82:F868  16  16   LDA #$0090
82:F86B  16  16   STA $0B22,X       ; Encode $90 for a 16-count record with bit 7 set.
82:F86E  16  16   LDA #$DA1A
82:F871  16  16   CLC
82:F872  16  16   ADC $0000
82:F875  16  16   STA $0B23,X       ; Restart the selected sample address for every full group.
82:F878  16  16   TYA
82:F879  16  16   INX
82:F87A  16  16   INX
82:F87B  16  16   INX
82:F87C  16  16   SEC
82:F87D  16  16   SBC #$0010        ; Subtract 16 after each three-byte record.
82:F880  16  16   BRA $82:F85A      ; Recheck the remainder without recomputing background Y.
```

### 82:F882

Append the tail, base word and list terminator.

```asm
; Source    M   X   Instruction       Interpretation
82:F882  16  16   ORA #$0080        ; Set bit 7 even if the remainder is zero.
82:F885  16  16   STA $0B22,X       ; Write the tail control word.
82:F888  16  16   LDA #$DA1A
82:F88B  16  16   CLC
82:F88C  16  16   ADC $0000
82:F88F  16  16   STA $0B23,X       ; Supply the same indirect sample address.
82:F892  16  16   INX
82:F893  16  16   INX
82:F894  16  16   INX
82:F895  16  16   LDA #$0001
82:F898  16  16   STA $0B22,X       ; Append one constant record with count 1.
82:F89B  16  16   LDA #$DA3C
82:F89E  16  16   CLC
82:F89F  16  16   ADC $0000
82:F8A2  16  16   STA $0B23,X       ; Use the base word just after the 17 samples.
82:F8A5  16  16   INX
82:F8A6  16  16   INX
82:F8A7  16  16   INX
82:F8A8  16  16   STZ $0B22,X       ; Write two zero bytes at the next record boundary. The largest emitted list occupies 53 bytes within the 60-byte suffix of the working table.
82:F8AB  16  16   RTS
```

### 84:A23A

Return the byte length of other matching effect addresses.

```asm
; Source    M   X   Instruction       Interpretation
84:A23A   8   8   REP #$30          ; Widen A and indexes for the pool walk.
84:A23C  16  16   LDY #$0000        ; Y counts bytes, not records.
84:A23F  16  16   LDX #$1928        ; First 32-byte slot is $1928.
84:A242  16  16   LDA $0000,X
84:A245  16  16   BEQ $84:A261      ; Skip a zero first word.
84:A247  16  16   SEP #$20
84:A249   8  16   LDA $000A,X
84:A24C   8  16   CMP $0A           ; Compare the candidate ID byte with the current slot ID.
84:A24E   8  16   REP #$20
84:A250  16  16   BNE $84:A261      ; Nonmatching slots do not count.
84:A252  16  16   TXA
84:A253  16  16   STA $0000,Y       ; Stage the candidate address in the low WRAM scratch list.
84:A256  16  16   TDC
84:A257  16  16   STA $002C         ; Save D as the slot to exclude.
84:A25A  16  16   CPX $002C
84:A25D  16  16   BEQ $84:A261      ; Equal means self. Skip both increments so the next match can overwrite this entry.
84:A25F  16  16   INY
84:A260  16  16   INY               ; Each other match contributes two bytes.
84:A261  16  16   TXA
84:A262  16  16   CLC
84:A263  16  16   ADC #$0020        ; Advance by $20 bytes.
84:A266  16  16   TAX
84:A267  16  16   CMP #$1D08
84:A26A  16  16   BCC $84:A242      ; End below $1D08 after 31 candidates.
84:A26C  16  16   SEP #$30          ; Narrow Y and the other registers. The maximum other count fits in a byte.
84:A26E   8   8   RTL
```

### 80:840A

Publish the working list at its descriptor address.

```asm
; Source    M   X   Instruction       Interpretation
80:840A   8   8   LDA $C3
80:840C   8   8   STA $420C         ; Write the previously prepared channel mask.
80:840F   8   8   BEQ $80:8421      ; No active channel skips the copy.
80:8411   8   8   REP #$30
80:8413  16  16   LDX #$0B22        ; Source $00:0B22 includes the new records at offset $14.
80:8416  16  16   LDY #$0AD2        ; Destination $00:0AD2 plus $14 resolves to $00:0AE6.
80:8419  16  16   LDA #$004F        ; A value $004F copies 80 bytes.
80:841C  16  16   MVN $00,$00       ; The move publishes the whole working area, not a single descriptor.
80:841F  16  16   SEP #$30          ; Restore both byte widths.
```

## Sources

- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `docs/parity/native-code/x1/x1-actor-hotarion.md`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-event-21.md`

## Open questions

- The static records do not establish admission timing, visibility or whether both slots can coexist before the duplicate check. The scan counts a matching nonzero first word even if its controller has not initialized yet.
- The active handler has no local proximity release or explicit disable branch. It reuses the normal placement pointer at +$0C as a phase word. The duplicate exit clears the slot directly. Owner cleanup and later channel replacement need a wider execution trace.
- The lower count uses unsigned arithmetic after a wrapped subtraction. At background Y 536 the tail control byte is $80. Below 536, wrapping selects the 224 cap for the lower arithmetic even when the upper records already cover 224 lines. The emitted control bytes are confirmed. Effective display behavior and scanline timing were not measured.
- No equivalent named runtime controller was established from the inspected XSharp package. HunterBaseStudio research imports alone do not establish a playable implementation.
