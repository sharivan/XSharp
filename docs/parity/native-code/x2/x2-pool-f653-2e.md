# X2 — Morph Moth thread extension and the terminal return at $03:E8B9

No static type 1 placement of $2E appears in the X2 USA event tuples. The thread head dynamically creates these links through $00:DA97. The first active substate mirrors bit 1 of $09CC into the $40 attribute and waits for $1F5B. A nonzero signal sets selector $0A and changes +$02 to $02. The next dispatch calls the single RTS at $03:E8B9. The neighboring position routine starts one byte later and is explicitly called by small ID $2D.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small record | +$00 | 1 | Nonzero selects the main pass. Bit 7 also selects updates in the alternate pass. | `80:D010`, `80:D035`, `80:D039` |
| Small record | +$0A | 1 | ID $2E in the $F653 table. Other pools use separate ID spaces. | `80:D018`, `80:D03F` |
| Extension link | +$01 | 1 | Major offset zero on allocation and two after initialization. | `03:E804`, `03:E86E`, `03:E882` |
| Extension link | +$02 | 1 | Waiting at zero, latched at two. The latter dispatch returns immediately. | `03:E884`, `03:E88A`, `03:E8B7` |
| Extension link | +$05 | 2 | Starting integer X copied from the thread head. | `03:E80E`, `03:E810` |
| Extension link | +$08 | 2 | Starting integer Y copied from the thread head. | `03:E813`, `03:E815` |
| Extension link | +$0B | 1 | Producer stores the incremented counter shifted right once. This immediate $2E controller does not consume the parameter. | `03:E7FE`, `03:E800`, `03:E801` |
| Extension link | +$11 | 1 | Initial attribute from bank $7F. In substate zero bit $40 mirrors the shared toggle unless the signal clears it. | `03:E92D`, `03:E899`, `03:E8A4`, `03:E8AD` |
| Extension link | +$12 | 1 | Shared link initializer sets $06. | `03:E931` |
| Extension link | +$16 | 1 | Sequence group $4F shared by selectors $09 and $0A. | `03:E935`, `03:E87C`, `03:E8B1` |
| Extension link | +$18 | 1 | Slot-specific value read from $7F:824A. | `03:E923`, `03:E927` |
| Low WRAM | $09CC | 1 | Only bit 1 is sampled by the waiting state. | `03:E89B`, `03:E89E` |
| Thread head | +$1A | 1 | Old even values request a link. Failed requests subtract two from the incremented byte. After contact this becomes a ten-update countdown. | `03:E79B`, `03:E7DF`, `03:E7F3`, `03:E7D2`, `03:E82F` |
| Thread head | +$1C | 2 | Starts at $0400. Allocation failure clears both bytes and success sets $0400 again. | `03:E797`, `03:E7ED`, `03:E7EF`, `03:E80C` |
| Thread head | +$2B | 1 | The $08 contact bit ends extension before checking the counter. | `03:E7C5`, `03:E7C7` |
| Low WRAM | $1F5B | 1 | Zero during extension, then $0A during the head hold, finally zero. A link can latch the nonzero value just once. | `03:E7A0`, `03:E7D4`, `03:E8A6`, `03:E834` |
| Moving $2D link | +$0B | 1 | A separate parameter convention. Zero omits position copying. Nonzero addresses $7F:BE00 plus the byte value minus two. | `03:E8DD`, `03:E8E2`, `03:E8E4`, `03:E8E7` |
| Low WRAM | $1F55 | 1 | The cocoon waits for this ready byte. The head writes $FF when it sees contact. | `03:B102`, `03:E7CD`, `03:B10A` |
| Low WRAM | $1F56 | 1 | Successful links increment a byte count after storing their addresses. The cocoon later tests its sign and decrements after removal. | `03:E79D`, `03:E81C`, `03:E82B`, `03:B12D`, `03:B151` |
| WRAM word list | $7F:BE00 + 2*i | 2 | Each appended word holds a low-RAM record address. The producer doubles its count. The cocoon uses a byte cursor incremented by two. | `03:E822`, `03:E825`, `03:B140`, `03:B145`, `03:B148` |
| Cocoon | +$34 | 1 | Ascent timer starts at $80. The first eligible removal occurs at $7C and the last possible one at $04. | `03:B11E`, `03:B125`, `03:B132`, `03:B134` |
| Cocoon | +$36 | 1 | Byte cursor for consuming the word list. | `03:B11A`, `03:B13A`, `03:B14D`, `03:B14F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6AF` | `BD F7` | `80` | `80:F7BD` | `80:D01C` | Bank-$80 word at $F653 + 2 * $2E, also read by $80:D043. |
| `80:F7BE` | `6E E8 03` | encoded | `03:E86E` | `80:F7BD` | Encoded long target for the $2E bridge. |
| `03:E873` | `77 E8` | `03` | `03:E877` | `03:E870` | Offset zero initializes the record. |
| `03:E875` | `8A E8` | `03` | `03:E88A` | `03:E870` | Offset two enters the update dispatcher. |
| `03:E878` | `21 E9` | `03` | `03:E921` | `03:E877` | Shared link initializer in the same program bank. |
| `03:E87D` | `90 C6 08` | encoded | `08:C690` | `03:E87C` | Initialize the link sequence with selector $09. |
| `03:E887` | `59 D8 00` | encoded | `00:D859` | `03:E886` | Initial visibility test. |
| `03:E893` | `97 E8` | `03` | `03:E897` | `03:E88C` | Offset zero performs the attribute toggle and signal check. |
| `03:E895` | `B9 E8` | `03` | `03:E8B9` | `03:E88C` | Offset two targets the RTS itself. There is no fallthrough into $03:E8BA. |
| `03:E890` | `59 D8 00` | encoded | `00:D859` | `03:E88F` | Repeat visibility after either update. |
| `03:E8B2` | `90 C6 08` | encoded | `08:C690` | `03:E8B1` | One-time sequence transition on a nonzero signal. |
| `80:F62C` | `68 E7 03` | encoded | `03:E768` | `80:F62B` | Head routine for ID $13 in the $F59A table. |
| `03:E76D` | `71 E7` | `03` | `03:E771` | `03:E76A` | Head setup at offset zero. |
| `03:E76F` | `B0 E7` | `03` | `03:E7B0` | `03:E76A` | Head update at offset two. |
| `03:E7B9` | `BD E7` | `03` | `03:E7BD` | `03:E7B2` | Offset zero checks contact before allocating. |
| `03:E7BB` | `2F E8` | `03` | `03:E82F` | `03:E7B2` | Offset two counts down the hold. |
| `03:E7E8` | `97 DA 00` | encoded | `00:DA97` | `03:E7E7` | Small-record allocation for a dynamic $2E link. |
| `03:E838` | `5C DB 00` | encoded | `00:DB5C` | `03:E837` | Clear the head record header and status. |
| `80:F6AD` | `B8 F7` | `80` | `80:F7B8` | `80:D01C` | Table neighbor $F653 + 2 * $2D. |
| `80:F7B9` | `3C E8 03` | encoded | `03:E83C` | `80:F7B8` | Long destination of small $2D. |
| `03:E841` | `47 E8` | `03` | `03:E847` | `03:E83E` | Initialize a $2D link. |
| `03:E843` | `61 E8` | `03` | `03:E861` | `03:E83E` | Update a $2D link. |
| `03:E845` | `6A E8` | `03` | `03:E86A` | `03:E83E` | Release a $2D link. |
| `03:E857` | `BA E8` | `03` | `03:E8BA` | `03:E856` | Initial $2D pose call. |
| `03:E864` | `BA E8` | `03` | `03:E8BA` | `03:E863` | Repeated $2D pose call. |
| `03:B0E0` | `7D DA 00` | encoded | `00:DA7D` | `03:B0DF` | Request the head from the $1518 pool. |
| `80:F5C0` | `2B F6` | `80` | `80:F62B` | `80:D005` | Head dispatch slot $F59A + 2 * $13. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D008

Main scan of forty $20-byte records

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; Select the current record as direct page, starting at $1818.
80:D00E  16   8   SEP #$30
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip an empty record.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear bit 7 of +$0E before updating.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A             ; Double the byte ID in A8 for the indexed word lookup.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Call the selected bank-$80 bridge.
```

### 80:D01F

Advance after each bridge returns

```asm
; Source    M   X   Instruction       Interpretation
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Add $20 with carry cleared.
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; Repeat below the exclusive $1D18 limit.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Alternate scan of the same records

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050
80:D039   8   8   BPL $80:D048      ; The alternate update path requires bit 7 of +$00.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Use the same doubled ID and table.
80:D046   8   8   BRA $80:D050
```

### 80:D048

Alternate path for positive headers and common advance

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Skip the secondary service when +$0E bit 7 is clear.
80:D04C   8   8   JSL $00D859
80:D050   8   8   REP #$21          ; Resume the same $20 stride.
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 80:F7BD

Bridge for $F653 ID $2E

```asm
; Source    M   X   Instruction       Interpretation
80:F7BD   8   8   JSL $03E86E       ; The long call preserves the short return to the pool scan.
80:F7C1   8   8   RTS
```

### 03:E86E

Select the major state of a small $2E link

```asm
; Source    M   X   Instruction       Interpretation
03:E86E   8   8   LDX $01           ; Use +$01 as an even byte displacement without doubling.
03:E870   8   8   JMP ($E873,X)     ; The two program-bank words start at $03:E873.
```

### 03:E877

Initialize a new extension link

```asm
; Source    M   X   Instruction       Interpretation
03:E877   8   8   JSR $E921         ; Use the same slot and group setup as $2D.
03:E87A   8   8   LDA #$09
03:E87C   8   8   JSL $08C690       ; Submit selector $09 to the sequence initializer.
03:E880   8   8   LDA #$02
03:E882   8   8   STA $01           ; Advance to major offset $02.
03:E884   8   8   STZ $02           ; Start with substate zero and tail-call the common visibility service.
03:E886   8   8   JML $00D859
```

### 03:E921

Common link fields

```asm
; Source    M   X   Instruction       Interpretation
03:E921   8   8   SEP #$20
03:E923   8   8   LDA $7F824A       ; Read the slot-specific byte for index $4A.
03:E927   8   8   STA $18
03:E929   8   8   LDA $7F834A       ; Read the corresponding attribute byte.
03:E92D   8   8   STA $11
03:E92F   8   8   LDA #$06
03:E931   8   8   STA $12           ; Set +$12 to $06.
03:E933   8   8   LDA #$4F
03:E935   8   8   STA $16           ; Set sequence group $4F.
03:E937   8   8   RTS
```

### 03:E88A

Update by a second unscaled byte displacement

```asm
; Source    M   X   Instruction       Interpretation
03:E88A   8   8   LDX $02
03:E88C   8   8   JSR ($E893,X)     ; Call one of two entries with a local return address.
03:E88F   8   8   JML $00D859       ; Both entries return here and then run the visibility service.
```

### 03:E897

Mirror the shared bit into the link attributes

```asm
; Source    M   X   Instruction       Interpretation
03:E897   8   8   LDA #$40
03:E899   8   8   TRB $11           ; Clear only bit $40 of +$11.
03:E89B   8   8   LDA $09CC
03:E89E   8   8   AND #$02          ; Isolate bit 1.
03:E8A0   8   8   BEQ $03:E8A6
03:E8A2   8   8   LDA #$40
03:E8A4   8   8   TSB $11           ; Set bit $40 when that bit was one.
```

### 03:E8A6

Latch the transition on the shared signal

```asm
; Source    M   X   Instruction       Interpretation
03:E8A6   8   8   LDA $1F5B
03:E8A9   8   8   BEQ $03:E8B9      ; A zero signal leaves the substate unchanged.
03:E8AB   8   8   LDA #$40
03:E8AD   8   8   TRB $11           ; A nonzero signal overrides the preceding toggle by clearing $40.
03:E8AF   8   8   LDA #$0A
03:E8B1   8   8   JSL $08C690       ; Select sequence $0A once.
03:E8B5   8   8   LDA #$02
03:E8B7   8   8   STA $02           ; Change the substate to $02, bypassing future toggles and signal reads.
```

### 03:E8B9

Both substate paths return at this same opcode

```asm
; Source    M   X   Instruction       Interpretation
03:E8B9   8   8   RTS               ; The substate $02 table entry points directly here. The caller still reaches $03:E88F.
```

### 00:DA97

Search the exact pool dispatched by $F653

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X       ; Read both header bytes.
00:DA9F  16  16   BEQ $00:DAFF      ; A zero word gives the first free address.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Stop at the exclusive end after $20-byte strides.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return A8=1, Z clear and X16 on exhaustion.
00:DAB0   8  16   RTL
```

### 00:DAFF

Return the selected address

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and M8 while preserving the chosen X16.
00:DB01   8  16   RTL
```

### 03:E7F6

Activate a new link in the free small record

```asm
; Source    M   X   Instruction       Interpretation
03:E7F6   8  16   INC $0000,X       ; Raise the header from zero to one.
03:E7F9   8  16   LDA #$2E
03:E7FB   8  16   STA $000A,X       ; The dynamic ID belongs to the $F653 table.
03:E7FE   8  16   LDA $1A
03:E800   8  16   LSR A             ; Logical shift of the incremented producer counter gives the parameter.
03:E801   8  16   STA $000B,X
03:E804   8  16   STZ $0001,X       ; Initialize the major offset to zero.
```

### 03:E807

Copy the starting coordinates and append the record address

```asm
; Source    M   X   Instruction       Interpretation
03:E807   8  16   REP #$20
03:E809  16  16   LDA #$0400
03:E80C  16  16   STA $1C           ; Set the producer word +$1C to $0400.
03:E80E  16  16   LDA $05
03:E810  16  16   STA $0005,X       ; Copy integer X.
03:E813  16  16   LDA $08
03:E815  16  16   STA $0008,X       ; Copy integer Y.
03:E818  16  16   STZ $0002,X       ; Clear both +$02 and +$03 in the new record.
03:E81B  16  16   TXY               ; Preserve the allocated slot address in Y.
03:E81C  16  16   LDA $1F56
03:E81F  16  16   AND #$00FF
03:E822  16  16   ASL A             ; Twice the unsigned count gives a byte offset.
03:E823  16  16   TAX
03:E824  16  16   TYA
03:E825  16  16   STA $7FBE00,X     ; Store the low-RAM slot address in the bank-$7F word array.
03:E829  16  16   SEP #$20
03:E82B   8  16   INC $1F56         ; Increment the count only after publishing the address.
03:E82E   8  16   RTS
```

### 80:F62B

Bridge for the thread head in a separate record pool

```asm
; Source    M   X   Instruction       Interpretation
80:F62B   8   8   JSL $03E768       ; The head uses the $F59A table. It allocates its $2E links through $00:DA97.
80:F62F   8   8   RTS
```

### 03:E768

Select the thread head major state

```asm
; Source    M   X   Instruction       Interpretation
03:E768   8   8   LDX $01
03:E76A   8   8   JMP ($E76D,X)     ; Two bank-$03 words at $E76D.
```

### 03:E771

Prepare the link producer

```asm
; Source    M   X   Instruction       Interpretation
03:E771   8   8   LDA $7F824A
03:E775   8   8   STA $18
03:E777   8   8   LDA $7F834A
03:E77B   8   8   ORA #$40
03:E77D   8   8   STA $11
03:E77F   8   8   LDA #$04
03:E781   8   8   STA $12
03:E783   8   8   LDA #$4F
03:E785   8   8   STA $16           ; The head uses the same group as its links.
03:E787   8   8   LDA #$00
03:E789   8   8   JSL $08C690
03:E78D   8   8   REP #$20
03:E78F  16   8   LDA #$E6C4
03:E792  16   8   STA $20
03:E794  16   8   LDA #$0400
03:E797  16   8   STA $1C           ; Start with a $0400 vertical velocity word.
03:E799  16   8   SEP #$20
03:E79B   8   8   STZ $1A           ; Initialize the alternating counter.
03:E79D   8   8   STZ $1F56         ; Clear the list count.
03:E7A0   8   8   STZ $1F5B         ; Start with the taut signal off.
03:E7A3   8   8   LDA #$40
03:E7A5   8   8   STA $1B
03:E7A7   8   8   LDA #$02
03:E7A9   8   8   STA $01           ; Enter major offset two and reset the action.
03:E7AB   8   8   STZ $02
03:E7AD   8   8   STZ $03
03:E7AF   8   8   RTL
```

### 03:E7B0

Select the head action

```asm
; Source    M   X   Instruction       Interpretation
03:E7B0   8   8   LDX $02
03:E7B2   8   8   JSR ($E7B9,X)     ; Dispatch extension or hold through a separate pair of words.
03:E7B5   8   8   JML $00D859       ; After either action transfer to the visibility service.
```

### 03:E7BD

Contact takes priority over another allocation

```asm
; Source    M   X   Instruction       Interpretation
03:E7BD   8   8   JSL $00DA02
03:E7C1   8   8   JSL $08CD5E
03:E7C5   8   8   LDA $2B
03:E7C7   8   8   BIT #$08          ; Test ceiling bit $08 after the movement and contact services.
03:E7C9   8   8   BEQ $03:E7DC      ; A clear bit continues to the alternating request counter.
03:E7CB   8   8   LDA #$FF
03:E7CD   8   8   STA $1F55         ; Publish $FF to the cocoon-ready byte.
03:E7D0   8   8   LDA #$0A
03:E7D2   8   8   STA $1A           ; Reuse the counter for a ten-update hold.
03:E7D4   8   8   STA $1F5B         ; Publish $0A as the signal seen by the links.
03:E7D7   8   8   LDA #$02
03:E7D9   8   8   STA $02           ; Switch to the hold action.
03:E7DB   8   8   RTS
```

### 03:E7DC

Attempt on even pre-increment counts only

```asm
; Source    M   X   Instruction       Interpretation
03:E7DC   8   8   LDA $1A
03:E7DE   8   8   INC A
03:E7DF   8   8   STA $1A           ; Store the new counter.
03:E7E1   8   8   DEC A             ; Undo the increment in A only to test the prior parity.
03:E7E2   8   8   AND #$01
03:E7E4   8   8   BEQ $03:E7E7      ; The first extension call qualifies. Odd prior counts return.
03:E7E6   8   8   RTS
```

### 03:E7E7

Search for a $20-byte slot

```asm
; Source    M   X   Instruction       Interpretation
03:E7E7   8   8   JSL $00DA97       ; Use the small allocator. Both return paths leave wide indices.
```

### 03:E7EB

Handle allocation failure

```asm
; Source    M   X   Instruction       Interpretation
03:E7EB   8  16   BEQ $03:E7F6      ; Z set selects the success path.
03:E7ED   8  16   STZ $1C           ; Zero both velocity bytes on failure.
03:E7EF   8  16   STZ $1D
03:E7F1   8  16   DEC $1A           ; Decrement twice to undo two ticks. Starting at zero this leaves $FF, then the next counter step wraps and skips allocation.
03:E7F3   8  16   DEC $1A
03:E7F5   8  16   RTS
```

### 03:E82F

Hold for exactly ten subsequent action calls

```asm
; Source    M   X   Instruction       Interpretation
03:E82F   8   8   DEC $1A
03:E831   8   8   BEQ $03:E834      ; The call reducing one to zero branches to the release block.
03:E833   8   8   RTS
```

### 03:E834

End the signal and release the head

```asm
; Source    M   X   Instruction       Interpretation
03:E834   8   8   STZ $1F5B         ; Clear $1F5B. Latched $2E links no longer read the signal.
03:E837   8   8   JSL $00DB5C       ; Release the head record and return through its action caller.
03:E83B   8   8   RTS
```

### 80:F7B8

Compare the adjacent small ID $2D

```asm
; Source    M   X   Instruction       Interpretation
80:F7B8   8   8   JSL $03E83C       ; This distinct bridge reaches the moving link.
80:F7BC   8   8   RTS
```

### 03:E83C

Select a $2D link routine

```asm
; Source    M   X   Instruction       Interpretation
03:E83C   8   8   LDX $01
03:E83E   8   8   JMP ($E841,X)     ; Three program-bank words including a direct release path.
```

### 03:E847

Differentiate the neighboring initialization

```asm
; Source    M   X   Instruction       Interpretation
03:E847   8   8   JSR $E921         ; Both IDs share the common setup.
03:E84A   8   8   LDA #$0A
03:E84C   8   8   JSL $08C690
03:E850   8   8   LDA #$FF
03:E852   8   8   STA $1E           ; Here the pose cache starts at $FF.
03:E854   8   8   STZ $1F
03:E856   8   8   JSR $E8BA         ; This explicit short call reaches the opcode after the $2E return.
03:E859   8   8   LDA #$02
03:E85B   8   8   STA $01
03:E85D   8   8   JML $00D859
```

### 03:E861

Move the $2D link again on updates

```asm
; Source    M   X   Instruction       Interpretation
03:E861   8   8   SEP #$30
03:E863   8   8   JSR $E8BA         ; Call $E8BA and return to the visibility tail.
03:E866   8   8   JML $00D859
```

### 03:E86A

Release a $2D link

```asm
; Source    M   X   Instruction       Interpretation
03:E86A   8   8   JML $00DB5C       ; Major offset four tail-calls the release service.
```

### 03:E8BA

Pose selection reached from $2D

```asm
; Source    M   X   Instruction       Interpretation
03:E8BA   8   8   SEP #$30
03:E8BC   8   8   LDA $1F54         ; Use the high nibble of the shared angle.
03:E8BF   8   8   LSR A
03:E8C0   8   8   LSR A
03:E8C1   8   8   LSR A
03:E8C2   8   8   LSR A
03:E8C3   8   8   CMP $1E
03:E8C5   8   8   BEQ $03:E8DB      ; An unchanged pose still continues to positioning.
03:E8C7   8   8   STA $1E
03:E8C9   8   8   ASL A             ; Double the nibble for a pair of byte fields.
03:E8CA   8   8   TAX
03:E8CB   8   8   LDA #$C0
03:E8CD   8   8   TRB $11
03:E8CF   8   8   LDA $E6CF,X       ; The second table byte contributes attribute bits.
03:E8D2   8   8   TSB $11
03:E8D4   8   8   LDA $E6CE,X       ; The first table byte selects the sequence.
03:E8D7   8   8   JSL $08C690
```

### 03:E8DB

A separate list convention used by the moving $2D links

```asm
; Source    M   X   Instruction       Interpretation
03:E8DB   8   8   REP #$30
03:E8DD  16  16   LDA $0B
03:E8DF  16  16   AND #$00FF
03:E8E2  16  16   BEQ $03:E91E      ; Skip the predecessor lookup for zero.
03:E8E4  16  16   DEC A             ; Subtract two from the unscaled parameter, interpreted here as a byte displacement.
03:E8E5  16  16   DEC A
03:E8E6  16  16   TAX
03:E8E7  16  16   LDA $7FBE00,X     ; Load the predecessor slot address from bank $7F.
03:E8EB  16  16   TAX
03:E8EC  16  16   LDA $0004,X
03:E8EF  16  16   CLC
03:E8F0  16  16   ADC $1F57         ; Add the X delta to the low word.
03:E8F3  16  16   STA $04
03:E8F5  16  16   SEP #$20
03:E8F7   8  16   LDA #$00
03:E8F9   8  16   BIT $1F58
03:E8FC   8  16   BPL $03:E8FF
03:E8FE   8  16   DEC A
03:E8FF   8  16   ADC $0006,X       ; Add sign extension and carry to the high coordinate byte.
03:E902   8  16   STA $06
03:E904   8  16   REP #$20
03:E906  16  16   CLC
03:E907  16  16   LDA $0007,X
03:E90A  16  16   ADC $1F59         ; Apply the analogous Y delta.
03:E90D  16  16   STA $07
03:E90F  16  16   SEP #$20
03:E911   8  16   LDA #$00
03:E913   8  16   BIT $1F5A
03:E916   8  16   BPL $03:E919
03:E918   8  16   DEC A
03:E919   8  16   ADC $0009,X       ; Preserve carry while completing the high Y byte.
03:E91C   8  16   STA $09
03:E91E   8  16   SEP #$30
03:E920   8   8   RTS
```

### 03:B0DD

Trace head creation back to the cocoon

```asm
; Source    M   X   Instruction       Interpretation
03:B0DD   8   8   REP #$10
03:B0DF   8  16   JSL $00DA7D       ; Request a $30-byte record with X16.
03:B0E3   8  16   INC $0000,X       ; No local branch checks Z before activating the returned address.
03:B0E6   8  16   LDA #$13
03:B0E8   8  16   STA $000A,X       ; Set head ID $13.
03:B0EB   8  16   STZ $000B,X
03:B0EE   8  16   STZ $0001,X
03:B0F1   8  16   REP #$20
03:B0F3  16  16   STZ $0002,X
03:B0F6  16  16   LDA $05
03:B0F8  16  16   STA $0005,X       ; Copy integer X and Y from the cocoon.
03:B0FB  16  16   LDA $08
03:B0FD  16  16   STA $0008,X
03:B100  16  16   SEP #$30
03:B102   8   8   STZ $1F55         ; Clear the ready flag before entering the wait.
03:B105   8   8   LDA #$04
03:B107   8   8   STA $02
03:B109   8   8   RTS
```

### 00:DA7D

Check the head allocation limit

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8  16   REP #$30
00:DA7F  16  16   LDX #$1518
00:DA82  16  16   LDA $0000,X       ; Search for a zero header word.
00:DA85  16  16   BEQ $00:DAFF
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818        ; The exclusive endpoint is $1818, also the first small slot.
00:DA90  16  16   BCC $00:DA82
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; A full search returns X=$1818 and Z clear.
00:DA96   8  16   RTL
```

### 80:CFF1

Locate the head table

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24
80:CFFB  16   8   SEP #$20
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E
80:D001   8   8   LDA $0A           ; Load the head ID as a byte.
80:D003   8   8   ASL A
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; ID $13 doubles to $26 for the bank-$80 word table.
```

### 03:B10A

Cocoon reaction to the head signal

```asm
; Source    M   X   Instruction       Interpretation
03:B10A   8   8   LDA $1F55
03:B10D   8   8   BEQ $03:B124      ; Wait for the nonzero $1F55 written on contact.
03:B10F   8   8   REP #$20
03:B111  16   8   LDA #$0200
03:B114  16   8   STA $1C
03:B116  16   8   STZ $1A
03:B118  16   8   SEP #$20
03:B11A   8   8   STZ $36           ; Reset the list byte index.
03:B11C   8   8   LDA #$80
03:B11E   8   8   STA $34           ; Initialize the ascent countdown to $80.
03:B120   8   8   LDA #$06
03:B122   8   8   STA $02           ; Select action $06.
03:B124   8   8   RTS
```

### 03:B125

Cocoon removal cadence

```asm
; Source    M   X   Instruction       Interpretation
03:B125   8   8   DEC $34
03:B127   8   8   BEQ $03:B155      ; The zero countdown takes another path before list access.
03:B129   8   8   JSL $00D9AF
03:B12D   8   8   LDA $1F56
03:B130   8   8   BMI $03:B154      ; Reject a negative byte. Zero still passes this test.
03:B132   8   8   LDA $34
03:B134   8   8   AND #$03
03:B136   8   8   BNE $03:B154      ; Only countdown values divisible by four continue.
```

### 03:B138

Consume a bank-$7F link list entry

```asm
; Source    M   X   Instruction       Interpretation
03:B138   8   8   REP #$30
03:B13A  16  16   LDA $36
03:B13C  16  16   AND #$00FF        ; Mask the byte cursor without doubling it.
03:B13F  16  16   TAX
03:B140  16  16   LDA $7FBE00,X     ; Read a 16-bit low-RAM address.
03:B144  16  16   TAX
03:B145  16  16   STZ $0000,X       ; Clear header and action words at that address.
03:B148  16  16   STZ $0002,X
03:B14B  16  16   SEP #$30
03:B14D   8   8   INC $36           ; Move to the next two-byte entry.
03:B14F   8   8   INC $36
03:B151   8   8   DEC $1F56         ; Decrement even if the old count was zero.
03:B154   8   8   RTS
```

## Sources

- `MegaEDXCore/Research/mmx2-morph-moth.json`
- `docs/parity/native-code/x2/x2-morph-moth.md`
- `docs/bosses/review/morph-moth/Timing.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`

## Open questions

- No runtime trace establishes actual link counts, pool contention, whether every link sees the signal or the number of displayed frames.
- Absence of a direct stage placement does not exclude other dynamic producers. The link list stores bare addresses without an ownership check at the shown accesses.
- The head request continues without checking the allocator result. The cocoon also permits a removal when $1F56 equals zero. A full head pool or an extra eligible removal could therefore address an unintended record. No runtime occurrence is established.
