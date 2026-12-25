# X3 — Side changes select resources before camera retirement

Pinned X3 USA LoROM SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Nine type 2 directory words reach $39:BF8D via eight distinct wrappers. IDs $14 and $15 share the wrapper, but ID $14 lies below the internal selector range. Of 167 placements in the 15 recorded streams, $15 has 93 on decimal stages 0-12 and 14, $17 has 34 on 0-8 and 10-12, $18 has 25 on 0, 2-7, 9-11, 13 and 14, and $1A has 15 on 0, 2-4, 6-8 and 13. IDs $14, $16, $19, $1C and $1D have no recorded placements. The ordinary slot walk uses 16 records of 16 bytes from $1D18 through $1E17. On a cleared slot, initialization establishes the side without a request. Later transitions select a resource by direction before the camera can retire the slot. The native crossing calls the resource service even for an unchanged selector. In packaged XSharp levels BaseEngine.SetPackageResources skips SelectGraphics when the full state is unchanged. Nineteen source rows have equal nibbles, including stage 1 ID $15 at (2880,1432) with parameter $55. Equal nibbles do not establish the previous global selector or prove a visible difference.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Absolute low WRAM | +$1F18 | 1 | The object tile selector for IDs $15 and $18 is a zero-extended four-bit value. A long call follows the write. | `39:C030` |
| Absolute low WRAM | +$1F19 | 1 | The background tile selector for IDs $16 and $19 is a zero-extended four-bit value. A long call follows the write. | `39:C045` |
| Absolute low WRAM | +$1F1A | 1 | The palette selector for IDs $17 and $1A is a zero-extended four-bit value. A long call follows the write. | `39:C05A` |
| Absolute low WRAM | +$1F1B | 1 | The additional selector for IDs $1C and $1D is a zero-extended four-bit value. No immediate service call follows it. | `39:C06F` |
| Type 2 event direct page | +$00 | 1 | Nonzero admits the normal type 2 scan. The alternate scan tests bit 7. The release helper clears the word that also contains the phase. | `80:DB65`, `80:DB67`, `39:BF9D` |
| Type 2 event direct page | +$01 | 1 | Phase byte indexes the first pair of program-bank words with unscaled values zero and two. | `39:BF92`, `39:BFA9` |
| Type 2 event direct page | +$02 | 1 | Last observed side, zero for a nonnegative difference or two for a negative one. Initialization writes two only when negative, relying on a zero-filled starting record for the other side. | `39:BFB2`, `39:BFB4`, `39:BFC4`, `39:BFD7` |
| Type 2 event direct page | +$03 | 1 | Also zeroed by the 16-bit forward-side STZ. The byte stores used to enter the negative side leave it alone. Other uses are undetermined. | `39:BFD7` |
| Type 2 event direct page | +$05 | 2 | Event X in integer pixels. Axis index 5 selects this offset for IDs $15, $16, $17 and $1C. The camera test always uses X. | `39:BFEC`, `39:BFF3`, `39:BF97` |
| Type 2 event direct page | +$08 | 2 | Event Y in integer pixels. Axis index 8 selects this offset for IDs $18, $19, $1A and $1D. The camera test also uses Y. | `39:BFEC`, `39:BFF3`, `39:BF97` |
| Type 2 event direct page | +$0A | 1 | Event ID. First doubled for the root directory, then normalized by subtracting $15 for the axis bytes and the two directional word tables. | `80:DB69`, `39:BFE5`, `39:BFC6`, `39:BFD9` |
| Type 2 event direct page | +$0B | 1 | Subtype. Bits 7-4 select the backward side. Bits 3-0 select the forward side. The adjacent ID's word loads cannot leak these high bits into a byte index. | `39:BFF6`, `39:C02C`, `39:C041`, `39:C056`, `39:C06B` |
| Type 2 event direct page | +$0C | 2 | Optional 16-bit placement offset in WRAM bank $7E. The cleanup call skips the external byte clear when this offset is zero. | `39:BF9D` |
| Type 2 event direct page | +$0E | 2 | Word reset by camera retirement along with local words +$00 and +$02. No side-latch update touches it. | `39:BF9D` |
| ROM, assumed data bank $06 | $E098 | 9 | Nine byte-indexed coordinate offsets with stride one. The lowest ID is $15. Value $05 denotes X, $08 denotes Y. The unused $1B position contains zero. | `39:BFEC`, `39:BFEF` |
| Player at $09D8 | +$05 | 2 | Integer X, selected by coordinate index $05 to compare with the matching event word. The fraction is excluded. | `39:BFF0` |
| Player at $09D8 | +$08 | 2 | Integer Y, selected by coordinate index $08 to compare with the matching event word. The fraction is excluded. | `39:BFF0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6F7` | `66 F7` | `80` | `80:F766` | `80:DB6D` | Type 2 ID $14 at directory offset $28. Both $14 and $15 resolve to $80:F766. |
| `80:F6F9` | `66 F7` | `80` | `80:F766` | `80:DB6D` | Type 2 ID $15 at directory offset $2A. Both $14 and $15 resolve to $80:F766. |
| `80:F6FB` | `6B F7` | `80` | `80:F76B` | `80:DB6D` | Type 2 ID $16 at directory offset $2C. This entry has its own wrapper. |
| `80:F6FD` | `70 F7` | `80` | `80:F770` | `80:DB6D` | Type 2 ID $17 at directory offset $2E. This entry has its own wrapper. |
| `80:F6FF` | `75 F7` | `80` | `80:F775` | `80:DB6D` | Type 2 ID $18 at directory offset $30. This entry has its own wrapper. |
| `80:F701` | `7A F7` | `80` | `80:F77A` | `80:DB6D` | Type 2 ID $19 at directory offset $32. This entry has its own wrapper. |
| `80:F703` | `7F F7` | `80` | `80:F77F` | `80:DB6D` | Type 2 ID $1A at directory offset $34. This entry has its own wrapper. |
| `80:F707` | `89 F7` | `80` | `80:F789` | `80:DB6D` | Type 2 ID $1C at directory offset $38. This entry has its own wrapper. |
| `80:F709` | `8E F7` | `80` | `80:F78E` | `80:DB6D` | Type 2 ID $1D at directory offset $3A. This entry has its own wrapper. |
| `80:F767` | `8D BF 39` | encoded | `39:BF8D` | `80:F766` | Long-call operand for IDs $14 and $15. The wrapper preserves the event ID. |
| `80:F76C` | `8D BF 39` | encoded | `39:BF8D` | `80:F76B` | Long-call operand for ID $16. The wrapper preserves the event ID. |
| `80:F771` | `8D BF 39` | encoded | `39:BF8D` | `80:F770` | Long-call operand for ID $17. The wrapper preserves the event ID. |
| `80:F776` | `8D BF 39` | encoded | `39:BF8D` | `80:F775` | Long-call operand for ID $18. The wrapper preserves the event ID. |
| `80:F77B` | `8D BF 39` | encoded | `39:BF8D` | `80:F77A` | Long-call operand for ID $19. The wrapper preserves the event ID. |
| `80:F780` | `8D BF 39` | encoded | `39:BF8D` | `80:F77F` | Long-call operand for ID $1A. The wrapper preserves the event ID. |
| `80:F78A` | `8D BF 39` | encoded | `39:BF8D` | `80:F789` | Long-call operand for ID $1C. The wrapper preserves the event ID. |
| `80:F78F` | `8D BF 39` | encoded | `39:BF8D` | `80:F78E` | Long-call operand for ID $1D. The wrapper preserves the event ID. |
| `39:BFA3` | `A7 BF` | `39` | `39:BFA7` | `39:BF94` | Outer phase zero enters initialization. |
| `39:BFA5` | `B4 BF` | `39` | `39:BFB4` | `39:BF94` | Outer phase two enters the side observer. |
| `39:BFB9` | `BD BF` | `39` | `39:BFBD` | `39:BFB6` | Latch zero watches for a negative difference. |
| `39:BFBB` | `D2 BF` | `39` | `39:BFD2` | `39:BFB6` | Latch two watches for a nonnegative difference. |
| `39:BFAC` | `E5 BF` | `39` | `39:BFE5` | `39:BFAB` | Initialize the sign. |
| `39:BFBE` | `E5 BF` | `39` | `39:BFE5` | `39:BFBD` | Compare against side zero. |
| `39:BFD3` | `E5 BF` | `39` | `39:BFE5` | `39:BFD2` | Compare against side two. |
| `39:BF98` | `8A D5 02` | encoded | `02:D58A` | `39:BF97` | Check the camera margin after the side routine. |
| `39:BF9E` | `17 D9 02` | encoded | `02:D917` | `39:BF9D` | Release the slot and rearm an optional source placement. |
| `39:BFFF` | `23 C0` | `39` | `39:C023` | `39:BFCE` | ID $15 compares X. Backward object tile selector uses the upper nibble. |
| `39:C011` | `2A C0` | `39` | `39:C02A` | `39:BFE1` | ID $15 compares X. Forward object tile selector uses the lower nibble. |
| `39:C005` | `23 C0` | `39` | `39:C023` | `39:BFCE` | ID $18 compares Y. Backward object tile selector uses the upper nibble. |
| `39:C017` | `2A C0` | `39` | `39:C02A` | `39:BFE1` | ID $18 compares Y. Forward object tile selector uses the lower nibble. |
| `39:C026` | `F6 BF` | `39` | `39:BFF6` | `39:C025` | Extract the upper nibble for object tile changes. |
| `39:C034` | `DC B1 00` | encoded | `00:B1DC` | `39:C033` | Request the object tile service after updating the selector. |
| `39:C001` | `38 C0` | `39` | `39:C038` | `39:BFCE` | ID $16 compares X. Backward background tile selector uses the upper nibble. |
| `39:C013` | `3F C0` | `39` | `39:C03F` | `39:BFE1` | ID $16 compares X. Forward background tile selector uses the lower nibble. |
| `39:C007` | `38 C0` | `39` | `39:C038` | `39:BFCE` | ID $19 compares Y. Backward background tile selector uses the upper nibble. |
| `39:C019` | `3F C0` | `39` | `39:C03F` | `39:BFE1` | ID $19 compares Y. Forward background tile selector uses the lower nibble. |
| `39:C03B` | `F6 BF` | `39` | `39:BFF6` | `39:C03A` | Extract the upper nibble for background tile changes. |
| `39:C049` | `A5 B5 00` | encoded | `00:B5A5` | `39:C048` | Request the background tile service after updating the selector. |
| `39:C003` | `4D C0` | `39` | `39:C04D` | `39:BFCE` | ID $17 compares X. Backward palette selector uses the upper nibble. |
| `39:C015` | `54 C0` | `39` | `39:C054` | `39:BFE1` | ID $17 compares X. Forward palette selector uses the lower nibble. |
| `39:C009` | `4D C0` | `39` | `39:C04D` | `39:BFCE` | ID $1A compares Y. Backward palette selector uses the upper nibble. |
| `39:C01B` | `54 C0` | `39` | `39:C054` | `39:BFE1` | ID $1A compares Y. Forward palette selector uses the lower nibble. |
| `39:C050` | `F6 BF` | `39` | `39:BFF6` | `39:C04F` | Extract the upper nibble for palette changes. |
| `39:C05E` | `7A B6 00` | encoded | `00:B67A` | `39:C05D` | Request the palette service after updating the selector. |
| `39:C00D` | `62 C0` | `39` | `39:C062` | `39:BFCE` | ID $1C compares X. Backward additional selector uses the upper nibble. |
| `39:C01F` | `69 C0` | `39` | `39:C069` | `39:BFE1` | ID $1C compares X. Forward additional selector uses the lower nibble. |
| `39:C00F` | `62 C0` | `39` | `39:C062` | `39:BFCE` | ID $1D compares Y. Backward additional selector uses the upper nibble. |
| `39:C021` | `69 C0` | `39` | `39:C069` | `39:BFE1` | ID $1D compares Y. Forward additional selector uses the lower nibble. |
| `39:C065` | `F6 BF` | `39` | `39:BFF6` | `39:C064` | Extract the upper nibble for additional changes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB65

Use the occupied record's ID as a word-table selector. In the $80 mirror the ordinary pool loop sets D from $1D18 in $10-byte steps, ends before $1E18, and sets byte widths at $80:DB63.

```asm
; Source    M   X   Instruction       Interpretation
80:DB65   8   8   LDA $00           ; Read the occupancy byte from this event's direct page.
80:DB67   8   8   BEQ $80:DB70      ; An empty slot skips the call and advances to the next record.
80:DB69   8   8   LDA $0A           ; Read the event ID from the current record. The preceding +$00 nonzero test admitted this slot.
80:DB6B   8   8   ASL A             ; Double the ID for the two-byte directory stride.
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; Call the program-bank word at $80:F6CF + 2*ID. The alternate scan at $80:DB8E uses the same table but admits only negative +$00 bytes.
```

### 80:F766

Bank $80 wrapper for IDs $14 and $15.

```asm
; Source    M   X   Instruction       Interpretation
80:F766   8   8   JSL $39BF8D       ; Call the common long entry for IDs $14 and $15 with D still identifying the event slot.
80:F76A   8   8   RTS               ; Return to the indexed slot walker.
```

### 80:F76B

Bank $80 wrapper for ID $16.

```asm
; Source    M   X   Instruction       Interpretation
80:F76B   8   8   JSL $39BF8D       ; Call the common long entry for ID $16 with D still identifying the event slot.
80:F76F   8   8   RTS               ; Return to the indexed slot walker.
```

### 80:F770

Bank $80 wrapper for ID $17.

```asm
; Source    M   X   Instruction       Interpretation
80:F770   8   8   JSL $39BF8D       ; Call the common long entry for ID $17 with D still identifying the event slot.
80:F774   8   8   RTS               ; Return to the indexed slot walker.
```

### 80:F775

Bank $80 wrapper for ID $18.

```asm
; Source    M   X   Instruction       Interpretation
80:F775   8   8   JSL $39BF8D       ; Call the common long entry for ID $18 with D still identifying the event slot.
80:F779   8   8   RTS               ; Return to the indexed slot walker.
```

### 80:F77A

Bank $80 wrapper for ID $19.

```asm
; Source    M   X   Instruction       Interpretation
80:F77A   8   8   JSL $39BF8D       ; Call the common long entry for ID $19 with D still identifying the event slot.
80:F77E   8   8   RTS               ; Return to the indexed slot walker.
```

### 80:F77F

Bank $80 wrapper for ID $1A.

```asm
; Source    M   X   Instruction       Interpretation
80:F77F   8   8   JSL $39BF8D       ; Call the common long entry for ID $1A with D still identifying the event slot.
80:F783   8   8   RTS               ; Return to the indexed slot walker.
```

### 80:F789

Bank $80 wrapper for ID $1C.

```asm
; Source    M   X   Instruction       Interpretation
80:F789   8   8   JSL $39BF8D       ; Call the common long entry for ID $1C with D still identifying the event slot.
80:F78D   8   8   RTS               ; Return to the indexed slot walker.
```

### 80:F78E

Bank $80 wrapper for ID $1D.

```asm
; Source    M   X   Instruction       Interpretation
80:F78E   8   8   JSL $39BF8D       ; Call the common long entry for ID $1D with D still identifying the event slot.
80:F792   8   8   RTS               ; Return to the indexed slot walker.
```

### 39:BF8D

Enter from a byte-width wrapper, establish 16-bit A and 8-bit indexes for the internal state machine.

```asm
; Source    M   X   Instruction       Interpretation
39:BF8D   8   8   PHP               ; Save status across the side dispatch, camera check and optional slot release.
39:BF8E   8   8   REP #$20          ; Word accumulator operations include the coordinate comparisons and local word clear.
39:BF90  16   8   SEP #$10          ; Force byte X and Y so TAX retains only the low byte of the computed selector.
39:BF92  16   8   LDX $01           ; Use +$01 directly as a byte offset. The two known states are zero and two.
39:BF94  16   8   JSR ($BFA3,X)     ; Call the selected initialization or observation routine using the program bank.
```

### 39:BF97

Run the bounds test after the side handler. The no-change path arrives with word A. A changed side can return with byte A. The long call has fixed size and starts by widening A.

```asm
; Source    M   X   Instruction       Interpretation
39:BF97  16   8   JSL $02D58A       ; $02:D58A compares unsigned 16-bit event X minus camera X plus 64 against 384, then event Y minus camera Y plus 64 against 352. It returns with byte A.
```

### 39:BF9B

Apply the carry result with byte A. The optional cleanup changes index width, so the paths converge on a width-independent PLP.

```asm
; Source    M   X   Instruction       Interpretation
39:BF9B   8   8   BCC $39:BFA1      ; Carry clear means both comparisons passed. Retain the event after any side effects already made.
39:BF9D   8   8   JSL $02D917       ; $02:D917 clears $7E:[+$0C] if the word is nonzero, then clears local words +$00, +$02 and +$0E. Indexes are wide on this return.
```

### 39:BFA1

Restore status on both the live and retired event paths.

```asm
; Source    M   X   Instruction       Interpretation
39:BFA1   8   8   PLP               ; Restore the original status regardless of cleanup. The live path still has byte indexes, and PLP does not depend on index width.
```

### 39:BFA2

Return to the selected bank $80 wrapper after restoring caller status.

```asm
; Source    M   X   Instruction       Interpretation
39:BFA2   8   8   RTL               ; RTL consumes the long-call return address. The wrapper then issues RTS.
```

### 39:BFA7

Initialize the side latch and immediately observe the same coordinates again.

```asm
; Source    M   X   Instruction       Interpretation
39:BFA7  16   8   LDX #$02          ; State two selects normal observation on the next outer dispatch.
39:BFA9  16   8   STX $01           ; Byte STX updates only the phase byte.
39:BFAB  16   8   JSR $BFE5         ; Compute the initial sign of player coordinate minus event coordinate.
39:BFAE  16   8   BPL $39:BFB4      ; Nonnegative results leave +$02 untouched. A freshly cleared slot is already in state zero.
39:BFB0  16   8   LDX #$02
39:BFB2  16   8   STX $02           ; A negative result initializes the latch to two. Fall through to the matching observation handler.
```

### 39:BFB4

Tail-dispatch through the local side latch.

```asm
; Source    M   X   Instruction       Interpretation
39:BFB4  16   8   LDX $02           ; Read the remembered side as a byte offset, zero for nonnegative and two for negative.
39:BFB6  16   8   JMP ($BFB9,X)     ; Jump through $39:BFB9. The selected handler returns to the outer JSR at $39:BF94.
```

### 39:BFBD

Handle a transition from the nonnegative side to the negative side.

```asm
; Source    M   X   Instruction       Interpretation
39:BFBD  16   8   JSR $BFE5         ; Determine the current side again.
39:BFC0  16   8   BPL $39:BFD1      ; N clear keeps the existing state, including exact equality. Return without selecting a resource.
39:BFC2  16   8   LDX #$02
39:BFC4  16   8   STX $02           ; Set the side to two with a byte store before invoking any resource service.
39:BFC6  16   8   LDA $0A           ; Read the ID and packed parameter as one word.
39:BFC8  16   8   SEC
39:BFC9  16   8   SBC #$0015        ; Subtract the first regular ID, $15. The parameter in the high byte drops out at TAX.
39:BFCC  16   8   ASL A             ; Form the byte index for a word table.
39:BFCD  16   8   TAX               ; Keep only the low eight bits of the scaled result.
39:BFCE  16   8   JSR ($BFFF,X)     ; Call the backward handler through $39:BFFF. Its selectors come from the upper parameter nibble.
```

### 39:BFD1

Common return from a nonnegative-side observation.

```asm
; Source    M   X   Instruction       Interpretation
39:BFD1  16   8   RTS               ; The unchanged path keeps M16. The selector path narrows A. RTS has identical encoding on either path.
```

### 39:BFD2

Handle a transition from the negative side to the nonnegative side.

```asm
; Source    M   X   Instruction       Interpretation
39:BFD2  16   8   JSR $BFE5         ; Repeat the same coordinate comparison.
39:BFD5  16   8   BMI $39:BFE4      ; A negative difference keeps side two without calling a selector.
39:BFD7  16   8   STZ $02           ; Word STZ clears both +$02 and +$03 on the forward transition.
39:BFD9  16   8   LDA $0A           ; Read the ID in the low byte of the word.
39:BFDB  16   8   SEC
39:BFDC  16   8   SBC #$0015        ; Compute the offset relative to $15.
39:BFDF  16   8   ASL A             ; Double for a word table.
39:BFE0  16   8   TAX               ; Only the low byte enters X.
39:BFE1  16   8   JSR ($C011,X)     ; Call the forward handler through $39:C011. The low nibble is used even at exact equality.
```

### 39:BFE4

Common return from a negative-side observation.

```asm
; Source    M   X   Instruction       Interpretation
39:BFE4  16   8   RTS               ; Return directly on a miss or after the selected handler. RTS is width independent.
```

### 39:BFE5

Select a coordinate by ID and return the sign flag from a 16-bit comparison.

```asm
; Source    M   X   Instruction       Interpretation
39:BFE5  16   8   LDA $0A           ; Word load includes the subtype byte at +$0B.
39:BFE7  16   8   SEC
39:BFE8  16   8   SBC #$0015        ; Normalize the ID by subtracting $15. This routine does not check that lower bound.
39:BFEB  16   8   TAX               ; Byte X discards the parameter byte.
39:BFEC  16   8   LDA $E098,X       ; Under DBR $06, use $06:E098 + X. The nine low-byte offsets for IDs $15-$1D are 05,05,05,08,08,08,00,05,08.
39:BFEF  16   8   TAX               ; Word load, byte transfer. Only one axis byte is used for each ID.
39:BFF0  16   8   LDA $09D8,X       ; Load player integer X at $09DD for offset 5 or integer Y at $09E0 for offset 8.
39:BFF3  16   8   CMP $00,X         ; Compare against the event word at the same offset. The following BPL or BMI tests bit 15 of the wrapped difference.
39:BFF5  16   8   RTS               ; Return the CMP flags unchanged.
```

### 39:BFF6

Extract the backward selector after the selected handler sets both register widths to eight bits.

```asm
; Source    M   X   Instruction       Interpretation
39:BFF6   8   8   LDA $0B           ; Read the packed subtype or source parameter.
39:BFF8   8   8   AND #$F0          ; Retain bits 7-4.
39:BFFA   8   8   LSR A             ; Four logical shifts put the upper nibble in the range 0 through 15.
39:BFFB   8   8   LSR A
39:BFFC   8   8   LSR A
39:BFFD   8   8   LSR A
39:BFFE   8   8   RTS
```

### 39:C023

Backward object tile selection for IDs $15 and $18.

```asm
; Source    M   X   Instruction       Interpretation
39:C023  16   8   SEP #$30          ; Set A and both index registers to byte mode before reading the packed parameter.
39:C025   8   8   JSR $BFF6         ; Extract the upper nibble.
39:C028   8   8   BRA $39:C030      ; Join the common write to $1F18.
```

### 39:C02A

Forward object tile selection and shared write for IDs $15 and $18.

```asm
; Source    M   X   Instruction       Interpretation
39:C02A  16   8   SEP #$30          ; Narrow A before loading the parameter.
39:C02C   8   8   LDA $0B           ; Read the source subtype.
39:C02E   8   8   AND #$0F          ; Keep the lower four bits for forward movement.
39:C030   8   8   STA $1F18         ; Write one byte to $1F18 without comparing the old value.
39:C033   8   8   JSL $00B1DC       ; Enter the object-resource scheduler via $00:B1DC. It installs work in slot $10.
39:C037   8   8   RTS
```

### 39:C038

Backward background tile selection for IDs $16 and $19.

```asm
; Source    M   X   Instruction       Interpretation
39:C038  16   8   SEP #$30          ; Set A and both index registers to byte mode before reading the packed parameter.
39:C03A   8   8   JSR $BFF6         ; Extract the upper nibble.
39:C03D   8   8   BRA $39:C045      ; Join the common write to $1F19.
```

### 39:C03F

Forward background tile selection and shared write for IDs $16 and $19.

```asm
; Source    M   X   Instruction       Interpretation
39:C03F  16   8   SEP #$30          ; Narrow A before loading the parameter.
39:C041   8   8   LDA $0B           ; Read the source subtype.
39:C043   8   8   AND #$0F          ; Keep the lower four bits for forward movement.
39:C045   8   8   STA $1F19         ; Write one byte to $1F19 without comparing the old value.
39:C048   8   8   JSL $00B5A5       ; The wrapper at $00:B5A5 sets bit 2 of $1F5D and requests scheduler work in slot $20.
39:C04C   8   8   RTS
```

### 39:C04D

Backward palette selection for IDs $17 and $1A.

```asm
; Source    M   X   Instruction       Interpretation
39:C04D  16   8   SEP #$30          ; Set A and both index registers to byte mode before reading the packed parameter.
39:C04F   8   8   JSR $BFF6         ; Extract the upper nibble.
39:C052   8   8   BRA $39:C05A      ; Join the common write to $1F1A.
```

### 39:C054

Forward palette selection and shared write for IDs $17 and $1A.

```asm
; Source    M   X   Instruction       Interpretation
39:C054  16   8   SEP #$30          ; Narrow A before loading the parameter.
39:C056   8   8   LDA $0B           ; Read the source subtype.
39:C058   8   8   AND #$0F          ; Keep the lower four bits for forward movement.
39:C05A   8   8   STA $1F1A         ; Write one byte to $1F1A without comparing the old value.
39:C05D   8   8   JSL $00B67A       ; Call the palette selector service, whose wrapper saves and temporarily resets the direct page.
39:C061   8   8   RTS
```

### 39:C062

Backward additional selection for IDs $1C and $1D.

```asm
; Source    M   X   Instruction       Interpretation
39:C062  16   8   SEP #$30          ; Set A and both index registers to byte mode before reading the packed parameter.
39:C064   8   8   JSR $BFF6         ; Extract the upper nibble.
39:C067   8   8   BRA $39:C06F      ; Join the common write to $1F1B.
```

### 39:C069

Forward additional selection and shared write for IDs $1C and $1D.

```asm
; Source    M   X   Instruction       Interpretation
39:C069  16   8   SEP #$30          ; Narrow A before loading the parameter.
39:C06B   8   8   LDA $0B           ; Read the source subtype.
39:C06D   8   8   AND #$0F          ; Keep the lower four bits for forward movement.
39:C06F   8   8   STA $1F1B         ; Write one byte to $1F1B without comparing the old value.
39:C072   8   8   RTS               ; This selector returns immediately with no resource-service request.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp/Engine/Entities/Triggers/SplitterTrigger.cs`
- `XSharp/Engine/Entities/Triggers/ChangeDynamicPropertyTrigger.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Tests/StreamedSplitterTests.cs`

## Open questions

- Static ROM and repository comparison only. Placements are recorded source rows, including alternate stream 14. They do not prove activation on any route. Slot allocation, suppression during other modes, first observation relative to movement, concurrent controller order and downstream service completion need runtime evidence.
- The $06:E098 axis interpretation assumes DBR $06, consistent with the setup at $00:8038 and the exported axis mapping. This handler does not install DBR. The sign of a wrapped 16-bit subtraction agrees with XSharp's ordinary integer comparison for nearby coordinates. No extreme separation is demonstrated here.
- The $14 wrapper alias does not normalize its ID. If +$0A remains $14 the computed axis index is $FF and the doubled byte index is $FE, outside both reviewed tables. No such placement or reachable crossing is established. The $1B row is a zero hole in both internal tables and the top-level directory routes that ID elsewhere.
- The exporter and streamed loader handle $15-$1A. The code also contains $1C/$1D selector writes to $1F1B with no adjacent long service call. A consumer and stock activation of that pair in X3 remain unconfirmed. No interpretation from another game is assumed.
- The activation and camera logic in StreamedSplitterTests includes a synthetic X3 case. It is not evidence for the timing or visible effects of the native service calls, including repeated identical values. No tests or emulator were run here.
