# X1 — Type 1 effect $33 palette selection, clocks and shared color transfer

Static inspection of X1 SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. The $33 small effect checks for another occupied record with the same 16-bit ID and raw selector pair. It can change the program index for stages $04 and $06 at initialization. The first frame is written immediately. Later bounds checks use the original selector, even when the directory lookup used an adjusted index. Keep that identity separate from the selected program and its live cursor. A zero-duration opcode adds a signed word to the address of that word. The 30 directory words resolve to 24 distinct scripts. Entries $13, $1C and $1D repeat only the last frame. The writer increments a shared request byte. NMI dispatch offsets zero and four can reach the same full palette transfer. The former checks two additional bytes before calling it. Neither a tick nor a write establishes a displayed frame. Raw selectors $00 and $01 have empty X intervals [0,0). If either enters this actor, only initialization writes a frame. No assertion is made about placement or use by other callers.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X1 type 1 record at $1928 + $20 * slot | +$00 | 1 | A zero flags byte skips ordinary dispatch. Admission sets bit 7. The duplicate scan tests this byte and the phase together as a word. | `80:D363`, `82:F9E3`, `82:FA0B`, `82:839A` |
| X1 type 1 record at $1928 + $20 * slot | +$01 | 1 | Zero enters admission. The first successful scan sets this to one. Any nonzero value takes the update branch. | `82:F9DA`, `82:FA0D`, `82:839A` |
| X1 type 1 record at $1928 + $20 * slot | +$0A | 1 | Effect ID. $33 identifies a palette effect. The little-endian duplicate key combines the ID in the low byte with the original selector in the high byte. | `80:D36B`, `82:F9F1`, `82:F9F4` |
| X1 type 1 record at $1928 + $20 * slot | +$0B | 1 | Raw selector. An adjusted copy in A is used for the program lookup. The stored value continues to control X bounds and duplicate identity. | `82:F9F4`, `82:FA3A`, `82:FA4D` |
| X1 type 1 record at $1928 + $20 * slot | +$0C | 2 | Optional little-endian offset in bank $7E. A nonzero value identifies the byte cleared at release. | `82:838B`, `82:8394` |
| X1 type 1 record at $1928 + $20 * slot | +$0E | 1 | The ordinary dispatcher clears bit 7 before calling this effect. Retirement clears the byte together with +$0F. | `80:D369`, `82:839E` |
| X1 type 1 record at $1928 + $20 * slot | +$0F | 1 | Destination byte offset into the color buffer. Two times the first-color header, truncated to eight bits. | `84:8F93`, `84:8FAB`, `82:839E` |
| X1 type 1 record at $1928 + $20 * slot | +$13 | 1 | Remaining eligible decrements. A tick that reaches zero advances and writes the next frame in the same invocation. | `84:8F5A`, `84:8FA0` |
| X1 type 1 record at $1928 + $20 * slot | +$14 | 2 | Little-endian bank-$85 cursor. Holds the duration address of the current frame between updates. Transiently holds a header or displacement address inside the interpreter. | `84:8F69`, `84:8F72`, `84:8F79`, `84:8F8C`, `84:8F9A`, `84:8F9E`, `84:8FA6` |
| X1 low WRAM | $0000 | 2 | Reused scratch word. Used successively for the self check, the one-byte adjustment and the frame's source pointer. The writer resets D temporarily before indirect loads. | `82:F9E9`, `82:FA0F`, `82:FA2B`, `82:FA37`, `82:FA3D`, `84:8FA8`, `84:8FB4` |
| X1 low WRAM | $00A1 | 1 | Shared palette transfer request. Each completed frame write increments the byte modulo 256. The DMA service tests only zero versus nonzero and clears it after uploading. | `84:8FC4`, `80:8207`, `80:8224` |
| X1 low WRAM | $0300 | 512 | Shared color buffer. Each $33 frame writes sixteen words into its selected range. The transfer starts at the beginning of the buffer and copies all 256 words. | `84:8FB6`, `80:8213`, `80:8219` |
| X1 low WRAM | $00D2 | 1 | Value $02 suppresses the stage-dependent adjustment at initialization. | `82:FA12`, `82:FA17` |
| X1 low WRAM | $0BAD | 2 | Unsigned integer player X in pixels, compared against the lower and upper limits. | `82:FA54`, `82:FA57`, `82:FA5C` |
| X1 low WRAM | $0BCF | 1 | The low seven health bits gate update and left-side retirement, leaving initialization independent. | `82:FA44`, `82:FA47`, `82:FA49` |
| X1 low WRAM | $1F1A | 1 | Nonzero holds the interpreter before decrementing the timer. Left-side retirement is checked before this gate. | `84:8F55`, `84:8F58` |
| X1 low WRAM | $1F7A | 1 | Stage index used for the two special adjustment cases. | `82:FA19`, `82:FA1C`, `82:FA20` |
| X1 low WRAM | $1F90 | 1 | Storm Tornado ownership, bit 6, enables addition of $0E for stage $06 when $00D2 differs from $02. The inventory mapping follows the documented slot-five pause probes. | `82:FA24`, `82:FA27`, `82:FA2B` |
| X1 low WRAM | $1F96 | 1 | Shotgun Ice ownership, bit 6, enables addition of $0A for stage $04 when $00D2 differs from $02. The inventory mapping follows the documented slot-eight pause probes. | `82:FA30`, `82:FA33`, `82:FA37` |
| X1 ROM bank $86 | $E324 | 60 | Thirty 16-bit lower X limits indexed by twice the raw selector. A smaller X retires the record. | `82:FA57`, `82:FA5A` |
| X1 ROM bank $86 | $E360 | 60 | Thirty 16-bit exclusive upper X limits indexed by twice the raw selector. Equal or greater X holds the current frame. For selectors $00 and $01 both bounds are zero, making this test always true on their active path. | `82:FA5C`, `82:FA5F` |
| X1 ROM bank $85 | $8022 | 60 | Thirty little-endian program pointers with a two-byte stride. Entries $00 through $1D precede the first program at $805E. Multiple indices can point to the same program. | `84:8F87`, `84:8F89` |
| Palette program pointed to by $85:8022 + 2 * effective selector | +$00 | 1 | First color index. The first frame immediately follows the header. | `84:8F90`, `84:8F92`, `84:8F9A` |
| X1 palette instruction at $85:(slot +$14) | +$00 | 1 | Duration in eligible updates. Nonzero denotes an ordinary frame. Zero introduces the relative jump on advancement. | `84:8F6B`, `84:8F70`, `84:8F9E`, `84:8FA0` |
| X1 palette instruction at $85:(slot +$14) | +$01 | 2 | For a nonzero duration this word points to sixteen source words in bank $85. After zero, add the signed word to the address of the operand itself. | `84:8F72`, `84:8F77`, `84:8FA6`, `84:8FB4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F435` | `4A F5` | `80` | `80:F54A` | `80:D36F` | Entry $33 at $80:F3CF + $66. The ordinary dispatcher reads program-bank words indexed by twice the effect ID. |
| `80:F54B` | `DA F9 82` | encoded | `82:F9DA` | `80:F54A` | Direct JSL operand for the $33 effect. |
| `82:F9F9` | `87 83 82` | encoded | `82:8387` | `82:F9F8` | Duplicate admission tail call into effect retirement. |
| `82:FA67` | `87 83 82` | encoded | `82:8387` | `82:FA66` | Below-range tail call into the same retirement path. |
| `82:FA41` | `7D 8F 84` | encoded | `84:8F7D` | `82:FA40` | Initialize the adjusted palette program. |
| `82:FA62` | `52 8F 84` | encoded | `84:8F52` | `82:FA61` | Advance the current palette program. |
| `85:8022` | `3D 81` | `85` | `85:813D` | `84:8F89` | Selector $00 uses two four-tick frames before returning to the first. |
| `85:802A` | `74 81` | `85` | `85:8174` | `84:8F89` | Selector $04 uses the same script as $06, $08 and $12. |
| `85:802E` | `74 81` | `85` | `85:8174` | `84:8F89` | Selector $06 aliases $04 but keeps its own raw admission key. |
| `85:803E` | `A9 81` | `85` | `85:81A9` | `84:8F89` | Stage $04, raw selector $04 plus the Shotgun Ice adjustment $0A, resolves here. |
| `85:8048` | `05 81` | `85` | `85:8105` | `84:8F89` | Selector $13 runs three four-tick frames, then writes the fourth frame every $FF eligible ticks. |
| `85:8056` | `2F 81` | `85` | `85:812F` | `84:8F89` | Stage $06, raw selector $0C plus the Storm Tornado adjustment $0E, resolves to one repeating frame. |
| `85:805A` | `5E 80` | `85` | `85:805E` | `84:8F89` | Selector $1C executes twelve frames and loops only the last. |
| `85:805C` | `86 80` | `85` | `85:8086` | `84:8F89` | Selector $1D executes twelve frames and loops only the last. This final directory word ends immediately before program $1C. |
| `85:8107` | `E0 F1` | `85` | `85:F1E0` | `84:8FA6` | Selector $13, first frame. The duration at $8106 precedes the bank-$85 source word. |
| `85:8110` | `40 F2` | `85` | `85:F240` | `84:8FA6` | Selector $13, fourth frame. The jump at $8112 returns to its duration at $810F. |
| `80:8186` | `D9 83` | `80` | `80:83D9` | `80:8185` | Interrupt service calls the display dispatcher. |
| `80:83EB` | `F1 83` | `80` | `80:83F1` | `80:83E8` | Offset zero in a table of program-bank words, with a separate transfer guard. |
| `80:83EF` | `58 84` | `80` | `80:8458` | `80:83E8` | Offset four selects the direct upload path. |
| `80:8405` | `E3 81` | `80` | `80:81E3` | `80:8404` | Transfer path under the two-byte guard. |
| `80:8459` | `E3 81` | `80` | `80:81E3` | `80:8458` | Transfer path from offset four. |
| `00:FFA5` | `68 81 80` | encoded | `80:8168` | `00:FFA4` | Long jump target in the native NMI vector stub. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Ordinary small-effect pass. The first REP sets the accumulator width and SEP fixes both widths before the indirect call.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at the first $20-byte effect record.
80:D360  16   8   TCD               ; Make D the current slot, including on subsequent iterations.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip empty records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of slot +$0E before dispatch.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the byte ID for the program-bank pointer table. ID $33 gives X=$66.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Read the program-bank word at $80:F435 for $33 and call $80:F54A.
```

### 80:D372

Loop tail shown on the empty-record path. Returning handlers can leave different widths. REP clears carry and forces a 16-bit accumulator. The tail uses no width-sensitive index operation.

```asm
; Source    M   X   Instruction       Interpretation
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance the current direct page by $20.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Keep slots below $1D08, giving 31 candidates starting at $1928.
80:D37D  16   8   SEP #$30          ; Return with both widths set to eight bits.
80:D37F   8   8   RTS
```

### 80:F54A

Effect $33 wrapper. RTS is width independent, shown on the initialization path.

```asm
; Source    M   X   Instruction       Interpretation
80:F54A   8   8   JSL $82F9DA       ; Enter the long-call handler with D pointing to this record.
80:F54E   8   8   RTS               ; Return to the table caller after the handled or retired effect returns via RTL.
```

### 82:F9DA

Check state, then scan for another slot with the same ID and selector as one word.

```asm
; Source    M   X   Instruction       Interpretation
82:F9DA   8   8   LDX $01           ; The dispatcher set X to eight bits. A nonzero phase takes the active branch.
82:F9DC   8   8   BNE $82:FA44      ; Active records skip admission and selector adjustment.
82:F9DE   8   8   REP #$30
82:F9E0  16  16   LDX #$1928        ; Start the 16-bit comparison pass at $1928.
82:F9E3  16  16   LDA $0000,X
82:F9E6  16  16   BEQ $82:F9FC      ; Skip a record whose first word is zero.
82:F9E8  16  16   TDC
82:F9E9  16  16   STA $0000         ; Save the current direct page in absolute scratch for the self check.
82:F9EC  16  16   CPX $0000
82:F9EF  16  16   BEQ $82:F9FC      ; Skip this record itself.
82:F9F1  16  16   LDA $000A,X       ; Read both candidate bytes, ID at +$0A and selector at +$0B.
82:F9F4  16  16   CMP $0A
82:F9F6  16  16   BNE $82:F9FC      ; A difference in either byte continues the scan.
82:F9F8  16  16   JML $828387       ; Drop the newly dispatched record if another pair matches.
```

### 82:F9FC

Complete the duplicate scan, activate the slot and conditionally select the stage $06 variant.

```asm
; Source    M   X   Instruction       Interpretation
82:F9FC  16  16   TXA
82:F9FD  16  16   CLC
82:F9FE  16  16   ADC #$0020        ; Advance one $20-byte slot.
82:FA01  16  16   TAX
82:FA02  16  16   CMP #$1D08
82:FA05  16  16   BCC $82:F9E3      ; Repeat while the candidate remains below $1D08.
82:FA07  16  16   SEP #$30
82:FA09   8   8   LDA #$80
82:FA0B   8   8   TSB $00           ; Set bit 7 in the occupied slot without changing its other bits.
82:FA0D   8   8   INC $01           ; Increment the zero phase to one.
82:FA0F   8   8   STZ $0000         ; Start with zero adjustment in absolute scratch.
82:FA12   8   8   LDA $00D2
82:FA15   8   8   CMP #$02
82:FA17   8   8   BEQ $82:FA3A      ; If $00D2 equals $02, bypass both stage adjustments.
82:FA19   8   8   LDA $1F7A
82:FA1C   8   8   CMP #$04
82:FA1E   8   8   BEQ $82:FA30      ; Stage $04 uses the other bit test.
82:FA20   8   8   CMP #$06
82:FA22   8   8   BNE $82:FA3A      ; Stages other than $04 or $06 keep the raw selector.
82:FA24   8   8   BIT $1F90         ; BIT places bit 6 of $1F90 in V.
82:FA27   8   8   BVC $82:FA3A      ; V clear leaves the stage $06 adjustment at zero.
82:FA29   8   8   LDA #$0E
82:FA2B   8   8   STA $0000         ; Stage $06 with bit 6 set adds $0E to the program index.
82:FA2E   8   8   BRA $82:FA3A      ; Join selector calculation.
```

### 82:FA30

Stage $04 variant selection.

```asm
; Source    M   X   Instruction       Interpretation
82:FA30   8   8   BIT $1F96         ; Read bit 6 of $1F96 into V.
82:FA33   8   8   BVC $82:FA3A      ; Skip adjustment if it is clear.
82:FA35   8   8   LDA #$0A
82:FA37   8   8   STA $0000         ; Select a program ten directory entries later.
```

### 82:FA3A

Pass the effective byte to the initializer without modifying slot +$0B.

```asm
; Source    M   X   Instruction       Interpretation
82:FA3A   8   8   LDA $0B           ; Load the original selector.
82:FA3C   8   8   CLC
82:FA3D   8   8   ADC $0000         ; Add the adjustment in eight bits with carry cleared.
82:FA40   8   8   JML $848F7D       ; Tail-call the first-frame writer. No position, health or timer gate occurs on this path.
```

### 82:FA44

For an existing record, test player health and a half-open interval on integer player X.

```asm
; Source    M   X   Instruction       Interpretation
82:FA44   8   8   LDA $0BCF
82:FA47   8   8   AND #$7F          ; Ignore the high bit of the health byte.
82:FA49   8   8   BEQ $82:FA65      ; If health is zero, do not advance or retire this effect.
82:FA4B   8   8   REP #$30
82:FA4D  16  16   LDA $0B           ; Load a word at +$0B, then mask off the adjacent byte. This is the raw selector.
82:FA4F  16  16   AND #$00FF
82:FA52  16  16   ASL A             ; Scale by two for the pair of parallel 16-bit tables.
82:FA53  16  16   TAX
82:FA54  16  16   LDA $0BAD         ; Compare player X in pixels. Camera position is absent from the two tests.
82:FA57  16  16   CMP $E324,X       ; Compare with the lower limit in bank $86.
82:FA5A  16  16   BCC $82:FA66      ; An unsigned value below the lower bound retires the record.
82:FA5C  16  16   CMP $E360,X       ; Compare with the exclusive upper limit.
82:FA5F  16  16   BCS $82:FA65      ; At or above the upper bound retain the record and countdown. With raw selectors $00 and $01 the upper word is zero, so every unsigned X takes this branch.
82:FA61  16  16   JML $848F52       ; Only an in-range living player reaches the tick entry, with both widths 16.
```

### 82:FA65

Return shown after the upper-bound test. The zero-health branch arrives with both widths eight.

```asm
; Source    M   X   Instruction       Interpretation
82:FA65  16  16   RTL               ; RTL changes neither clock nor slot.
```

### 82:FA66

Below the lower limit.

```asm
; Source    M   X   Instruction       Interpretation
82:FA66  16  16   JML $828387       ; Use the same retirement helper as the duplicate path.
```

### 82:8387

Release the event link if present and clear selected words in the current slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8387  16  16   SEP #$20
82:8389   8  16   REP #$10
82:838B   8  16   LDX $0C           ; Read the optional 16-bit link at +$0C.
82:838D   8  16   BEQ $82:8398      ; A null link skips the indirect clear.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Temporarily use bank $7E.
82:8394   8  16   STZ $0000,X       ; Clear one byte at $7E:X.
82:8397   8  16   PLB               ; Restore the previous data bank.
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear flags and phase as a word.
82:839C  16  16   STZ $02           ; Clear +$02 and +$03.
82:839E  16  16   STZ $0E           ; Clear +$0E and +$0F. The clock and cursor bytes are left intact.
82:83A0  16  16   SEP #$20
82:83A2   8  16   RTL
```

### 84:8F52

Advance an existing program on an eligible tick. The entry width follows $82:FA61. PHP saves that state for the common exit.

```asm
; Source    M   X   Instruction       Interpretation
84:8F52  16  16   PHP
84:8F53  16  16   SEP #$30
84:8F55   8   8   LDA $1F1A
84:8F58   8   8   BNE $84:8FC8      ; A nonzero $1F1A freezes the timer. Return before changing DBR.
84:8F5A   8   8   DEC $13           ; Decrement the low byte of the remaining count.
84:8F5C   8   8   BNE $84:8FC8      ; While nonzero, keep the frame and skip the palette write.
84:8F5E   8   8   PEA $8685         ; Push $86 then $85, allowing two PLB operations to select the program bank and restore $86.
84:8F61   8   8   PLB               ; Use bank $85 for the program, frame data and mirrored low WRAM.
84:8F62   8   8   REP #$21          ; Clear carry and enable 16-bit A, leaving X and Y eight bits wide.
84:8F64  16   8   LDA $14
84:8F66  16   8   ADC #$0003        ; Move one three-byte instruction ahead.
84:8F69  16   8   STA $14           ; Commit the new program cursor.
84:8F6B  16   8   LDA ($14)         ; Read the next duration and the adjacent byte, then isolate the duration.
84:8F6D  16   8   AND #$00FF
84:8F70  16   8   BNE $84:8F9C      ; A nonzero duration immediately takes the frame writer.
84:8F72  16   8   INC $14           ; A zero marker advances the cursor to the displacement word itself.
84:8F74  16   8   LDA $14
84:8F76  16   8   CLC
84:8F77  16   8   ADC ($14)         ; Add the displacement to its own address modulo $10000. For program $13, $8113 plus $FFFC gives $810F.
84:8F79  16   8   STA $14           ; Store the loop target as the current frame.
84:8F7B  16   8   BRA $84:8F9C      ; Write the resolved target frame immediately, with one jump resolution per tick.
```

### 84:8F7D

Initialize a palette program with the adjusted selector in A. Entry widths follow the caller at $82:FA40.

```asm
; Source    M   X   Instruction       Interpretation
84:8F7D   8   8   PHP
84:8F7E   8   8   PEA $8685         ; Prepare the same $85/$86 data-bank switch as the tick path.
84:8F81   8   8   PLB               ; Select bank $85.
84:8F82   8   8   REP #$30
84:8F84  16  16   AND #$00FF        ; Isolate the selector byte after widening A.
84:8F87  16  16   ASL A             ; Double the selector for the directory word offset.
84:8F88  16  16   TAX
84:8F89  16  16   LDA $8022,X       ; Resolve a little-endian word in the $85:8022 directory. The routine itself does not validate the selector.
84:8F8C  16  16   STA $14           ; Temporarily point at the program header.
84:8F8E  16  16   SEP #$20
84:8F90   8  16   LDA ($14)         ; Load its one-byte first color index.
84:8F92   8  16   ASL A             ; Convert color number to byte offset using an eight-bit shift.
84:8F93   8  16   STA $0F           ; Save the byte offset for every later frame of this program.
84:8F95   8  16   REP #$20
84:8F97  16  16   LDA $14
84:8F99  16  16   INC A
84:8F9A  16  16   STA $14           ; Skip the single header byte, leaving +$14 at the first frame's duration.
```

### 84:8F9C

Shared frame writer. Initialization arrives with X16 and advancement with X8. The leading SEP normalizes both cases.

```asm
; Source    M   X   Instruction       Interpretation
84:8F9C  16  16   SEP #$30
84:8F9E   8   8   LDA ($14)         ; Read the duration of the selected frame.
84:8FA0   8   8   STA $13           ; Reload the countdown before writing. A duration of $FF means 255 eligible decrements.
84:8FA2   8   8   LDY #$01
84:8FA4   8   8   REP #$20
84:8FA6  16   8   LDA ($14),Y       ; Read the in-bank source address one byte after the duration.
84:8FA8  16   8   STA $0000         ; Put the address in absolute scratch $0000. D still points to the effect record.
84:8FAB  16   8   LDX $0F           ; Load the saved byte destination into X8.
84:8FAD  16   8   LDY #$00
84:8FAF  16   8   PHD               ; Save the current slot's direct page.
84:8FB0  16   8   PEA $0000
84:8FB3  16   8   PLD               ; Set D to zero to dereference shared scratch.
84:8FB4  16   8   LDA ($00),Y       ; Read one source word in DBR $85 using the eight-bit Y byte offset.
84:8FB6  16   8   STA $0300,X       ; Write that word to the low WRAM palette mirror.
84:8FB9  16   8   INX               ; Advance the eight-bit destination by two, then step the source by two.
84:8FBA  16   8   INX
84:8FBB  16   8   INY
84:8FBC  16   8   INY
84:8FBD  16   8   CPY #$20
84:8FBF  16   8   BNE $84:8FB4      ; Repeat to Y=$20 for exactly sixteen word writes.
84:8FC1  16   8   PLD               ; Restore the slot direct page.
84:8FC2  16   8   SEP #$20
84:8FC4   8   8   INC $00A1         ; Increment the shared request byte once per completed frame copy, including initialization.
84:8FC7   8   8   PLB               ; Restore DBR to the stacked constant $86.
```

### 84:8FC8

Common status restoration. Early returns have no pending bank byte.

```asm
; Source    M   X   Instruction       Interpretation
84:8FC8   8   8   PLP               ; Restore the entry status. The active caller used 16-bit A and X and the initializer used eight-bit A and X.
```

### 84:8FC9

Width-independent return shown for initialization.

```asm
; Source    M   X   Instruction       Interpretation
84:8FC9   8   8   RTL               ; Return to the small-effect wrapper. The active tick may return here with both widths 16.
```

### 00:FFA4

Native NMI vector $00:FFEA resolves to this stub in bank $00. Entry widths vary with interrupted code and do not affect JML.

```asm
; Source    M   X   Instruction       Interpretation
00:FFA4   8   8   JML $808168       ; Jump to the interrupt prologue in bank $80.
```

### 80:8168

Display interrupt prologue. REP sets both widths regardless of interrupted code. Save D and DBR, then establish D=$0000 and DBR=$80 for the transfer dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:8168   8   8   REP #$38          ; Force wide registers and clear decimal mode before saving state.
80:816A  16  16   PHA
80:816B  16  16   PHX
80:816C  16  16   PHY
80:816D  16  16   PHD
80:816E  16  16   PHB
80:816F  16  16   LDA #$0000
80:8172  16  16   TCD               ; Use the shared low page for interrupt scratch and request bytes.
80:8173  16  16   PHK
80:8174  16  16   PLB               ; Select the program bank for register access.
80:8175  16  16   SEP #$30          ; Set both widths to eight bits.
80:8177   8   8   STZ $1E08         ; Clear the byte at $1E08.
80:817A   8   8   INC $0B9E         ; Increment the byte at $0B9E.
80:817D   8   8   LDA $4210         ; Read the NMI status register.
80:8180   8   8   LDA #$80
80:8182   8   8   STA $2100         ; Force blank via INIDISP.
80:8185   8   8   JSR $83D9         ; Dispatch the current display service.
```

### 80:83D9

Choose a service by byte offset in the program-bank table.

```asm
; Source    M   X   Instruction       Interpretation
80:83D9   8   8   LDX #$04          ; Default X to offset four.
80:83DB   8   8   LDA $0BA5
80:83DE   8   8   BNE $80:83E8      ; A nonzero $0BA5 forces offset four.
80:83E0   8   8   LDA $C2
80:83E2   8   8   STA $4200         ; Otherwise write the saved control byte to NMITIMEN.
80:83E5   8   8   LDX $0BA1         ; Use $0BA1 as the byte offset.
80:83E8   8   8   JMP ($83EB,X)     ; The words at offsets zero and four lead to the two examined transfer calls. Offset two is outside this review.
```

### 80:83F1

Offset zero conditionally services pending transfers.

```asm
; Source    M   X   Instruction       Interpretation
80:83F1   8   8   STZ $0BA2         ; Clear $0BA2.
80:83F4   8   8   LDA #$60
80:83F6   8   8   STA $4207         ; Set the horizontal timer low byte.
80:83F9   8   8   STA $4209         ; Set the vertical timer low byte.
80:83FC   8   8   LDA $0B9D
80:83FF   8   8   ORA $0BA0
80:8402   8   8   BNE $80:8421      ; Skip this transfer call if either $0B9D or $0BA0 is nonzero.
80:8404   8   8   JSR $81E3         ; Service OAM and any pending palette upload.
```

### 80:8458

Offset four enters the same transfer routine directly.

```asm
; Source    M   X   Instruction       Interpretation
80:8458   8   8   JSR $81E3         ; Call the common routine without the offset-zero guard.
```

### 80:81E3

DMA channel zero copies OAM first, then transfers the entire 512-byte color buffer when requested.

```asm
; Source    M   X   Instruction       Interpretation
80:81E3   8   8   REP #$10          ; Widen indices only. A remains eight bits for register writes.
80:81E5   8  16   STZ $4300         ; Set channel zero mode to zero, using one destination port and incrementing the source.
80:81E8   8  16   STZ $4304         ; Use source bank $00 for both OAM and palette transfers.
80:81EB   8  16   STZ $2102         ; Reset the low OAM address.
80:81EE   8  16   STZ $2103         ; Reset the high OAM address.
80:81F1   8  16   LDA #$04
80:81F3   8  16   STA $4301         ; Select the OAM data port.
80:81F6   8  16   LDY #$0700
80:81F9   8  16   STY $4302         ; Start at $00:0700.
80:81FC   8  16   LDY #$0220
80:81FF   8  16   STY $4305         ; Set the first transfer length to $0220 bytes.
80:8202   8  16   LDA #$01
80:8204   8  16   STA $420B         ; Run channel zero for OAM.
80:8207   8  16   LDA $A1           ; Read the same request byte incremented by the palette writer.
80:8209   8  16   BEQ $80:8226      ; Bypass CGRAM if the byte is zero.
80:820B   8  16   STZ $2121         ; Reset the CGRAM address to color zero.
80:820E   8  16   LDA #$22
80:8210   8  16   STA $4301         ; Select the CGDATA port at $2122.
80:8213   8  16   LDY #$0300
80:8216   8  16   STY $4302         ; Set source address $00:0300, the shared WRAM mirror.
80:8219   8  16   LDY #$0200
80:821C   8  16   STY $4305         ; Transfer $0200 bytes even when a single effect rewrote only $20.
80:821F   8  16   LDA #$01
80:8221   8  16   STA $420B         ; Run channel zero again for the palette.
80:8224   8  16   STZ $A1           ; Clear the shared request byte after the transfer.
```

## Sources

- `docs/levels/native-level-animation.md`
- `docs/parity/native-level-animation/census.json`
- `ROMExporter/NativePalettePrograms.cs`
- `XSharp.Tests/NativeLevelAnimationTests.cs`

## Open questions

- Static analysis only. The effect's active range assumes DBR $86 as in the existing X1 level research and the palette routine's bank restoration. This is not a proof of every calling context or active event placement.
- Which other handlers set $1F1A and which updates run the ordinary effect pass are outside this review. The duplicate and left-bound paths clear a linked byte if present. Exact re-admission timing belongs to event streaming.
- Only two NMI dispatch branches are included. Other writers, interrupt order, active display timing and simultaneous map changes were not emulated. No rendered color or full scene comparison was performed.
