# X2 — Intro hatch map writes and clipped tile updates

Static X2 USA review. Stage 0 record 71 at $29:D60F is the only type 0 ID $06 in stages 0 through 12. Parameter $80 selects the zero opening record. Calls at $01:DD33 and $01:DD5C write six cells by row. At $01:DDC8 the hatch restores both cells of each column before advancing to the next of three stage words. Both paths sample X = 7288, 7304, 7320 and saved Y = 759, 775. Every map write precedes its own camera check. All six display requests pass for integer camera X from 7049 through 7304 and Y from 536 through 775 inclusive, appending twelve eight-byte records. Crossing the 256-pixel Y boundary changes the layout page byte address from $7E:E85C to $7E:E87C and wraps the top VRAM destinations from $53CE/$53D0/$53D2 to $500E/$5010/$5012. These are computed destinations, independent of any frame capture.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hatch direct page | +$0B | 1 | Low seven bits select a twelve-byte opening record. The high bit is excluded. No table length check is present here. | `01:DE94`, `01:DE96` |
| Hatch direct page | +$05 | 2 | Current integer center X in pixels. The six-cell opening footprint samples horizontal offsets minus 16, zero and plus 16 twice. | `01:DE0C`, `01:DE37`, `01:DE63`, `01:DEAD`, `01:DECC`, `01:DEE2`, `01:DEFC`, `01:DF1F`, `01:DF35` |
| Hatch direct page | +$1A | 2 | Saved integer Y used for the upper row. The second row begins 16 pixels lower. | `01:DE15`, `01:DE22`, `01:DE3C`, `01:DE4E`, `01:DE6C`, `01:DE7E`, `01:DEB6`, `01:DF05` |
| Hatch direct page | +$27 | 2 | Data-bank-relative pattern cursor. The opening path advances in two-byte steps from the selected base through base plus ten. Closure advances by two twice, once per new column. | `01:DDFC`, `01:DE05`, `01:DE33`, `01:DE5F`, `01:DEA6`, `01:DEA8`, `01:DEC3`, `01:DED9`, `01:DEF3`, `01:DF16`, `01:DF2C` |
| World map | $7E:2800 + X | 2 | One 16-bit map ID at the offset returned by the coordinate helper. Stored before graphics queue admission. | `08:CBD9`, `08:CBDE` |
| WRAM | $1FAD | 1 | Stage byte selects a six-byte record of closed IDs. No local range check. | `01:DDF5`, `01:DDF8`, `01:DDFF`, `01:DE02` |
| Opening table | $06:E365 + 12 * index | 12 | Six little-endian map IDs in row order. Index is the lower seven parameter bits. Only index zero occurs for this hatch in the thirteen scanned stages. | `01:DEA3`, `01:DEA8`, `01:DEC7`, `01:DEDD`, `01:DEF7`, `01:DF1A`, `01:DF30` |
| Closing table | $06:E375 + 6 * stage | 6 | Three little-endian IDs for left, center and right. Each is reused on both rows without advancing the pointer between the two writes. | `01:DE02`, `01:DE07`, `01:DE41`, `01:DE71` |
| Absolute scratch | $0000 | 2 | Integer world X in pixels. Initially reused to compute the opening record offset. The two long-call helpers leave the sample intact. | `01:DE12`, `01:DE39`, `01:DE69`, `01:DE9B`, `01:DEB3`, `01:DECE`, `01:DEE8`, `01:DF02`, `01:DF21`, `01:DF3B`, `00:B6AA` |
| Absolute scratch | $0002 | 2 | Integer world Y in pixels. Remains constant within an opening row and alternates between upper and lower cells during restoration. | `01:DE17`, `01:DE28`, `01:DE3E`, `01:DE54`, `01:DE6E`, `01:DE84`, `01:DEB8`, `01:DF0B`, `00:B6C1` |
| Absolute scratch | $0008 | 2 | One foreground map ID. The level store consumes it directly. The display service reads the level map back after checking the camera window. | `01:DE09`, `01:DE43`, `01:DE73`, `01:DEAA`, `08:CBDC`, `00:B742` |
| Foreground state | $1FDE | 2 | VRAM base in words, set to $5000. A horizontal page alternates at bit 8 of world X. | `00:B7CF`, `00:B796` |
| Foreground state | $1FE0 | 4 | Current camera X and Y words in pixels, copied from $1E5D and $1E60. Relative X lies in [-16,272) and relative Y in [-16,240) for an accepted sample. | `00:B7D5`, `00:B7DB`, `00:B6AD`, `00:B6C4` |
| Foreground state | $1FE4 | 4 | Two previous camera coordinate words copied for the foreground context. Unused by the four clipping branches here. | `00:B7E1`, `00:B7E7` |
| Foreground state | $1FE8 | 2 | Map base offset $2800 in bank $7E. Each layout index selects a page of 256 map words. | `00:B7F3`, `00:B71C` |
| Foreground state | $1FEA | 3 | Descriptor table base copied from $09C5 through $09C7 with overlapping word operations. ID times eight is added to the 16-bit address. The separate bank is loaded into DB without carrying across banks. | `00:B7F6`, `00:B7F9`, `00:B7FC`, `00:B7FF`, `00:B748`, `00:B750`, `00:B755` |
| Foreground state | $1FED | 2 | Layout offset $E800 in bank $7E. The directory contains 32 by 32 addressable page indices. | `00:B7ED`, `00:B7C6`, `00:B712` |
| Display service direct page | +$10 | 2 | VRAM word address of the upper tile pair, computed as $5000 + ((X & $100) << 2) + ((Y & $F0) << 2) + ((X & $F0) >> 3). | `00:B799`, `00:B7B1`, `00:B6EF` |
| Display service direct page | +$14 | 2 | Address of the page byte. $E800 plus ((Y >> 8) & 31) times 32 plus ((X >> 8) & 31). | `00:B7C9`, `00:B712` |
| Display service direct page | +$18 | 2 | Map ID address, equal to $2800 plus layout byte times 512 plus ((Y & $F0) << 1) plus ((X & $F0) >> 3), modulo 65536. | `00:B738`, `00:B742` |
| Display service direct page | +$1C | 2 | Descriptor offset in the selected source bank. The four word reads advance it eight bytes in total. | `00:B74C`, `00:B758`, `00:B762`, `00:B76C`, `00:B776`, `00:B77A` |
| WRAM | $00A6 | 2 | Byte offset of the next queue entry. A visible cell uses sixteen bytes, so six accepted cells append 96 bytes. No capacity check appears in this producer. | `00:B6DF`, `00:B780`, `00:B784`, `00:B787` |
| Queue at $7E:F000 + initial offset | +$00 | 8 | Upper pair record. Control $80 at +0, target word address at +1, byte count 4 at +3 and two descriptor words at +4 and +6. | `00:B6E4`, `00:B6F1`, `00:B703`, `00:B75E`, `00:B768` |
| Queue at $7E:F000 + initial offset | +$08 | 8 | Lower pair record. Same control and byte count, target 32 words after the first and two remaining descriptor words at +12 and +14 relative to the original offset. | `00:B6E8`, `00:B6F9`, `00:B707`, `00:B772`, `00:B77C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:B69B` | `9E B6` | `00` | `00:B69E` | `00:B69A` | Program-bank local call for display clipping and record production. |
| `00:B6A8` | `CC B7` | `00` | `00:B7CC` | `00:B6A7` | Load the foreground-specific camera and pointer context. |
| `00:B6D9` | `8E B7` | `00` | `00:B78E` | `00:B6D8` | Compute the VRAM and WRAM addresses only after the four clipping branches. |
| `01:DE1B` | `CD CB 08` | encoded | `08:CBCD` | `01:DE1A` | Closing, upper left. Commit the map ID. |
| `01:DE1F` | `9A B6 00` | encoded | `00:B69A` | `01:DE1E` | Closing, upper left. Request a display update. |
| `01:DE2C` | `CD CB 08` | encoded | `08:CBCD` | `01:DE2B` | Closing, lower left. Commit the map ID. |
| `01:DE30` | `9A B6 00` | encoded | `00:B69A` | `01:DE2F` | Closing, lower left. Request a display update. |
| `01:DE47` | `CD CB 08` | encoded | `08:CBCD` | `01:DE46` | Closing, upper center. Commit the map ID. |
| `01:DE4B` | `9A B6 00` | encoded | `00:B69A` | `01:DE4A` | Closing, upper center. Request a display update. |
| `01:DE58` | `CD CB 08` | encoded | `08:CBCD` | `01:DE57` | Closing, lower center. Commit the map ID. |
| `01:DE5C` | `9A B6 00` | encoded | `00:B69A` | `01:DE5B` | Closing, lower center. Request a display update. |
| `01:DE77` | `CD CB 08` | encoded | `08:CBCD` | `01:DE76` | Closing, upper right. Commit the map ID. |
| `01:DE7B` | `9A B6 00` | encoded | `00:B69A` | `01:DE7A` | Closing, upper right. Request a display update. |
| `01:DE88` | `CD CB 08` | encoded | `08:CBCD` | `01:DE87` | Closing, lower right. Commit the map ID. |
| `01:DE8C` | `9A B6 00` | encoded | `00:B69A` | `01:DE8B` | Closing, lower right. Request a display update. |
| `01:DEBC` | `CD CB 08` | encoded | `08:CBCD` | `01:DEBB` | Opening, upper left. Commit the map ID. |
| `01:DEC0` | `9A B6 00` | encoded | `00:B69A` | `01:DEBF` | Opening, upper left. Request a display update. |
| `01:DED2` | `CD CB 08` | encoded | `08:CBCD` | `01:DED1` | Opening, upper center. Commit the map ID. |
| `01:DED6` | `9A B6 00` | encoded | `00:B69A` | `01:DED5` | Opening, upper center. Request a display update. |
| `01:DEEC` | `CD CB 08` | encoded | `08:CBCD` | `01:DEEB` | Opening, upper right. Commit the map ID. |
| `01:DEF0` | `9A B6 00` | encoded | `00:B69A` | `01:DEEF` | Opening, upper right. Request a display update. |
| `01:DF0F` | `CD CB 08` | encoded | `08:CBCD` | `01:DF0E` | Opening, lower left. Commit the map ID. |
| `01:DF13` | `9A B6 00` | encoded | `00:B69A` | `01:DF12` | Opening, lower left. Request a display update. |
| `01:DF25` | `CD CB 08` | encoded | `08:CBCD` | `01:DF24` | Opening, lower center. Commit the map ID. |
| `01:DF29` | `9A B6 00` | encoded | `00:B69A` | `01:DF28` | Opening, lower center. Request a display update. |
| `01:DF3F` | `CD CB 08` | encoded | `08:CBCD` | `01:DF3E` | Opening, lower right. Commit the map ID. |
| `01:DF43` | `9A B6 00` | encoded | `00:B69A` | `01:DF42` | Opening, lower right. Request a display update. |
| `08:CBCE` | `D1 CB` | `08` | `08:CBD1` | `08:CBCD` | Program-bank word selects the map store wrapper. |
| `08:CBDA` | `3C CC` | `08` | `08:CC3C` | `08:CBD9` | Bank $08 coordinate lookup shared with other terrain helpers. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8038

Establish the initial data bank used to interpret the hatch tables.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06          ; The preceding SEP at $00:8036 sets both widths to eight bits. Load the bank byte.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Set DB to $06. The hatch does not independently select its pattern bank.
```

### 00:B69A

Long-call veneer for one foreground update request.

```asm
; Source    M   X   Instruction       Interpretation
00:B69A  16   8   JSR $B69E         ; Use the bank $00 local service, which restores A and index widths on both exits.
00:B69D  16   8   RTL               ; Return to the hatch in 16-bit accumulator and byte index mode.
```

### 00:B69E

Set up the foreground context and reject samples too far left.

```asm
; Source    M   X   Instruction       Interpretation
00:B69E  16   8   PHB               ; Preserve the caller's data bank and direct page.
00:B69F  16   8   PHD
00:B6A0  16   8   PHP               ; Keep the hatch widths on the stack until the common epilogue.
00:B6A1  16   8   REP #$30          ; Set 16-bit accumulator and indices.
00:B6A3  16  16   LDA #$0000
00:B6A6  16  16   TCD               ; Use page zero to address the global sample scratch.
00:B6A7  16  16   JSR $B7CC         ; Set the foreground map, scrolling and layout context.
00:B6AA  16  16   LDA $00
00:B6AC  16  16   SEC
00:B6AD  16  16   SBC $1FE0         ; Compute X relative to the current camera left.
00:B6B0  16  16   CLC
00:B6B1  16  16   ADC #$0010        ; Bias by 16 pixels before checking the sign.
00:B6B4  16  16   BPL $00:B6B9      ; Nonnegative results proceed to the right boundary.
00:B6B6  16  16   JMP $B78A         ; Negative results skip the queue writes.
```

### 00:B6B9

Check the exclusive right edge.

```asm
; Source    M   X   Instruction       Interpretation
00:B6B9  16  16   CMP #$0120        ; Require the nonnegative biased X to be below 288.
00:B6BC  16  16   BMI $00:B6C1      ; An ordinary camera-relative X of 271 still qualifies.
00:B6BE  16  16   JMP $B78A         ; Relative X of 272 or more skips the update.
```

### 00:B6C1

Check the upper edge.

```asm
; Source    M   X   Instruction       Interpretation
00:B6C1  16  16   LDA $02
00:B6C3  16  16   SEC
00:B6C4  16  16   SBC $1FE2         ; Subtract the current camera top from world Y.
00:B6C7  16  16   CLC
00:B6C8  16  16   ADC #$0010        ; Add a 16-pixel margin.
00:B6CB  16  16   BPL $00:B6D0      ; Continue if the biased value is nonnegative.
00:B6CD  16  16   JMP $B78A         ; Otherwise finish without appending any records.
```

### 00:B6D0

Check the exclusive lower edge.

```asm
; Source    M   X   Instruction       Interpretation
00:B6D0  16  16   CMP #$0100        ; Require the nonnegative biased Y to be below 256.
00:B6D3  16  16   BMI $00:B6D8      ; For ordinary offsets the accepted interval is from -16 through +239 inclusive.
00:B6D5  16  16   JMP $B78A         ; Reject at +240. The earlier world map store is unaffected.
```

### 00:B6D8

Create two eight-byte queue headers for an accepted position.

```asm
; Source    M   X   Instruction       Interpretation
00:B6D8  16  16   JSR $B78E         ; Compute a VRAM word address and a layout directory pointer.
00:B6DB  16  16   SEP #$20
00:B6DD   8  16   REP #$10
00:B6DF   8  16   LDX $00A6         ; Load the queue byte offset in 16-bit X.
00:B6E2   8  16   LDA #$80
00:B6E4   8  16   STA $7EF000,X     ; Set the first control byte to $80.
00:B6E8   8  16   STA $7EF008,X     ; Repeat that control byte eight bytes later.
00:B6EC   8  16   INX
00:B6ED   8  16   REP #$20
00:B6EF  16  16   LDA $10
00:B6F1  16  16   STA $7EF000,X     ; Store the first target word address at queue offset +1.
00:B6F5  16  16   CLC
00:B6F6  16  16   ADC #$0020        ; The second tile row is 32 VRAM words later.
00:B6F9  16  16   STA $7EF008,X     ; Store the second destination at +9.
00:B6FD  16  16   INX
00:B6FE  16  16   INX
00:B6FF  16  16   SEP #$20
00:B701   8  16   LDA #$04
00:B703   8  16   STA $7EF000,X     ; The first record has a four-byte payload.
00:B707   8  16   STA $7EF008,X     ; The second payload has the same length.
00:B70B   8  16   INX               ; X now addresses the first payload at the original offset plus four.
```

### 00:B70C

Re-read the world cell and compute the descriptor offset.

```asm
; Source    M   X   Instruction       Interpretation
00:B70C   8  16   SEP #$20
00:B70E   8  16   LDA #$7E
00:B710   8  16   PHA
00:B711   8  16   PLB               ; Select bank $7E for the layout lookup.
00:B712   8  16   LDA ($14)         ; Read the one-byte layout entry through the computed address.
00:B714   8  16   REP #$20
00:B716  16  16   AND #$00FF
00:B719  16  16   XBA               ; Swap the isolated byte into the high half of A.
00:B71A  16  16   ASL A             ; The resulting page stride is $0200 bytes.
00:B71B  16  16   CLC
00:B71C  16  16   ADC $001FE8       ; Add the foreground map base through bank zero.
00:B720  16  16   STA $0E           ; Save the map page offset.
00:B722  16  16   LDA $00
00:B724  16  16   AND #$00F0        ; Bits 4 through 7 of X select one of 16 columns.
00:B727  16  16   LSR A
00:B728  16  16   LSR A
00:B729  16  16   LSR A
00:B72A  16  16   CLC
00:B72B  16  16   ADC $0E
00:B72D  16  16   STA $0E           ; Add twice the column index to the page offset.
00:B72F  16  16   LDA $02
00:B731  16  16   AND #$00F0        ; Bits 4 through 7 of Y select a row.
00:B734  16  16   ASL A
00:B735  16  16   CLC
00:B736  16  16   ADC $0E
00:B738  16  16   STA $18           ; Add 32 bytes per row. The indirect pointer remains in bank $7E.
00:B73A  16  16   SEP #$20
00:B73C   8  16   LDA #$7E
00:B73E   8  16   PHA
00:B73F   8  16   PLB               ; Select bank $7E for the map read.
00:B740   8  16   REP #$20
00:B742  16  16   LDA ($18)         ; Read the actual map word after the preceding store.
00:B744  16  16   ASL A             ; Multiply the ID by eight to address its four descriptor words.
00:B745  16  16   ASL A
00:B746  16  16   ASL A
00:B747  16  16   CLC
00:B748  16  16   ADC $001FEA       ; Add the current descriptor base as a 16-bit offset.
00:B74C  16  16   STA $1C           ; Keep the offset for the payload copy.
```

### 00:B74E

Copy four descriptor words and publish the new queue offset.

```asm
; Source    M   X   Instruction       Interpretation
00:B74E  16  16   SEP #$20
00:B750   8  16   LDA $001FEC       ; Fetch the separate source bank byte.
00:B754   8  16   PHA
00:B755   8  16   PLB               ; Use that bank for indirect descriptor reads.
00:B756   8  16   REP #$20
00:B758  16  16   LDA ($1C)         ; Read the first word. Subsequent reads advance by two bytes each.
00:B75A  16  16   INC $1C
00:B75C  16  16   INC $1C
00:B75E  16  16   STA $7EF000,X     ; Write the first pair's left word at queue +4.
00:B762  16  16   LDA ($1C)
00:B764  16  16   INC $1C
00:B766  16  16   INC $1C
00:B768  16  16   STA $7EF002,X     ; Write the right word at +6.
00:B76C  16  16   LDA ($1C)
00:B76E  16  16   INC $1C
00:B770  16  16   INC $1C
00:B772  16  16   STA $7EF008,X     ; Write the second pair's left word at +12.
00:B776  16  16   LDA ($1C)
00:B778  16  16   INC $1C
00:B77A  16  16   INC $1C
00:B77C  16  16   STA $7EF00A,X     ; Write the right word at +14.
00:B780  16  16   LDA $00A6         ; Read the queue offset through the low-memory mirror in the active data bank.
00:B783  16  16   CLC
00:B784  16  16   ADC #$0010        ; Add exactly 16 bytes for one accepted map cell.
00:B787  16  16   STA $00A6         ; Publish the new queue offset after both payloads are filled.
00:B78A  16  16   PLP               ; All four clipping exits converge here with word registers. Restore the incoming status.
```

### 00:B78B

Restore the calling hatch context.

```asm
; Source    M   X   Instruction       Interpretation
00:B78B  16   8   PLD               ; The hatch enters with 16-bit A and 8-bit indices. PLP has already restored them.
00:B78C  16   8   PLB               ; Restore the bank used by the hatch pattern lookup.
00:B78D  16   8   RTS
```

### 00:B78E

Compute the top tile's VRAM word address.

```asm
; Source    M   X   Instruction       Interpretation
00:B78E  16  16   LDA $00
00:B790  16  16   AND #$0100        ; Bit 8 of world X selects one of two horizontal tilemap pages.
00:B793  16  16   ASL A
00:B794  16  16   ASL A
00:B795  16  16   CLC
00:B796  16  16   ADC $1FDE         ; Add the selected page offset, zero or $0400 words, to $5000.
00:B799  16  16   STA $10           ; Keep the page base in scratch.
00:B79B  16  16   LDA $00
00:B79D  16  16   AND #$00F0        ; Select the in-page map column.
00:B7A0  16  16   LSR A
00:B7A1  16  16   LSR A
00:B7A2  16  16   LSR A
00:B7A3  16  16   STA $0E           ; The horizontal contribution is two VRAM words per 16-pixel column.
00:B7A5  16  16   LDA $02
00:B7A7  16  16   AND #$00F0        ; Use the in-page map row.
00:B7AA  16  16   ASL A
00:B7AB  16  16   ASL A
00:B7AC  16  16   CLC
00:B7AD  16  16   ADC $0E           ; Add 64 VRAM words per map row to the horizontal contribution.
00:B7AF  16  16   ADC $10           ; The in-page sum cannot carry. Add the page base.
00:B7B1  16  16   STA $10           ; Save the first record destination.
```

### 00:B7B3

Resolve the one-byte layout directory entry.

```asm
; Source    M   X   Instruction       Interpretation
00:B7B3  16  16   LDA $00
00:B7B5  16  16   XBA
00:B7B6  16  16   AND #$001F        ; Retain bits 8 through 12 of world X after exchanging bytes.
00:B7B9  16  16   STA $0E           ; Save the 0 through 31 page column.
00:B7BB  16  16   LDA $02
00:B7BD  16  16   AND #$1F00        ; Extract the five page-row bits of world Y.
00:B7C0  16  16   LSR A
00:B7C1  16  16   LSR A
00:B7C2  16  16   LSR A
00:B7C3  16  16   CLC
00:B7C4  16  16   ADC $0E           ; Combine a stride of 32 entries with the page column.
00:B7C6  16  16   ADC $1FED         ; The 10-bit sum has no carry. Add the layout base.
00:B7C9  16  16   STA $14           ; Return a bank-relative address in $E800 through $EBFF.
00:B7CB  16  16   RTS
```

### 00:B7CC

Install the foreground layer context for this request.

```asm
; Source    M   X   Instruction       Interpretation
00:B7CC  16  16   LDA #$5000
00:B7CF  16  16   STA $1FDE         ; Use VRAM word base $5000.
00:B7D2  16  16   LDA $1E5D
00:B7D5  16  16   STA $1FE0         ; Copy current camera X for clipping.
00:B7D8  16  16   LDA $1E60
00:B7DB  16  16   STA $1FE2         ; Copy current camera Y for clipping.
00:B7DE  16  16   LDA $1E7A
00:B7E1  16  16   STA $1FE4         ; Also cache the previous camera X. This particular clipping path uses current X.
00:B7E4  16  16   LDA $1E7C
00:B7E7  16  16   STA $1FE6         ; Cache previous camera Y.
00:B7EA  16  16   LDA #$E800
00:B7ED  16  16   STA $1FED         ; Use bank-relative layout base $E800.
00:B7F0  16  16   LDA #$2800
00:B7F3  16  16   STA $1FE8         ; Use map base $2800.
00:B7F6  16  16   LDA $09C5
00:B7F9  16  16   STA $1FEA         ; Copy the low word of the current descriptor table address.
00:B7FC  16  16   LDA $09C6
00:B7FF  16  16   STA $1FEB         ; The overlapping word store supplies the same high offset byte and the separate bank byte from $09C7.
00:B802  16  16   RTS
```

### 01:DDF3

Resolve the stage-specific closed pattern and restore the upper left cell.

```asm
; Source    M   X   Instruction       Interpretation
01:DDF3   8   8   REP #$20          ; The closing marker calls this helper in byte mode. Use word A and retain byte indices.
01:DDF5  16   8   LDA $1FAD         ; Read the stage from absolute memory.
01:DDF8  16   8   AND #$00FF        ; Keep the low byte alone.
01:DDFB  16   8   ASL A
01:DDFC  16   8   STA $27           ; Temporarily keep two times the stage in the slot.
01:DDFE  16   8   ASL A
01:DDFF  16   8   ADC $27           ; The second shift cannot overflow for an eight-bit stage. Four times plus twice the stage yields a six-byte stride.
01:DE01  16   8   CLC
01:DE02  16   8   ADC #$E375        ; Add the data-bank offset of the closed patterns.
01:DE05  16   8   STA $27           ; Store the pointer to this stage's three words.
01:DE07  16   8   LDA ($27)         ; Read the first closed ID from the data bank.
01:DE09  16   8   STA $0008         ; Publish the ID once for both cells in this column.
01:DE0C  16   8   LDA $05
01:DE0E  16   8   SEC
01:DE0F  16   8   SBC #$0010        ; Choose X minus 16.
01:DE12  16   8   STA $0000
01:DE15  16   8   LDA $1A
01:DE17  16   8   STA $0002         ; Use saved Y, even after the sprite itself moved down.
01:DE1A  16   8   JSL $08CBCD       ; Commit the first closed cell.
01:DE1E  16   8   JSL $00B69A       ; Offer the same position to the display queue.
```

### 01:DE22

Complete the left column.

```asm
; Source    M   X   Instruction       Interpretation
01:DE22  16   8   LDA $1A
01:DE24  16   8   CLC
01:DE25  16   8   ADC #$0010        ; Compute saved Y plus 16.
01:DE28  16   8   STA $0002         ; Change only Y. X and the preceding ID remain in absolute scratch.
01:DE2B  16   8   JSL $08CBCD       ; Reuse the first closed ID on the lower row.
01:DE2F  16   8   JSL $00B69A       ; Request an update for the lower left cell.
```

### 01:DE33

Restore the upper center cell.

```asm
; Source    M   X   Instruction       Interpretation
01:DE33  16   8   INC $27           ; Advance to the second word.
01:DE35  16   8   INC $27
01:DE37  16   8   LDA $05
01:DE39  16   8   STA $0000         ; Restore the center X.
01:DE3C  16   8   LDA $1A
01:DE3E  16   8   STA $0002         ; Return to saved Y.
01:DE41  16   8   LDA ($27)
01:DE43  16   8   STA $0008         ; Select the center ID for this pair.
01:DE46  16   8   JSL $08CBCD       ; Write the upper center cell.
01:DE4A  16   8   JSL $00B69A       ; Request its display update.
```

### 01:DE4E

Complete the center column.

```asm
; Source    M   X   Instruction       Interpretation
01:DE4E  16   8   LDA $1A
01:DE50  16   8   CLC
01:DE51  16   8   ADC #$0010
01:DE54  16   8   STA $0002         ; Update Y alone for the lower cell.
01:DE57  16   8   JSL $08CBCD       ; Repeat the center ID.
01:DE5B  16   8   JSL $00B69A       ; Submit the second center update.
```

### 01:DE5F

Restore the upper right cell.

```asm
; Source    M   X   Instruction       Interpretation
01:DE5F  16   8   INC $27           ; Advance to the last closed word.
01:DE61  16   8   INC $27
01:DE63  16   8   LDA $05
01:DE65  16   8   CLC
01:DE66  16   8   ADC #$0010        ; Add 16 pixels to the center X.
01:DE69  16   8   STA $0000
01:DE6C  16   8   LDA $1A
01:DE6E  16   8   STA $0002         ; Use saved Y again.
01:DE71  16   8   LDA ($27)
01:DE73  16   8   STA $0008         ; Publish the third ID.
01:DE76  16   8   JSL $08CBCD       ; Write the upper right cell.
01:DE7A  16   8   JSL $00B69A       ; Offer it to the display queue.
```

### 01:DE7E

Complete the right column and restore byte mode.

```asm
; Source    M   X   Instruction       Interpretation
01:DE7E  16   8   LDA $1A
01:DE80  16   8   CLC
01:DE81  16   8   ADC #$0010
01:DE84  16   8   STA $0002         ; Use the lower Y one last time.
01:DE87  16   8   JSL $08CBCD       ; Repeat the right ID below the preceding cell.
01:DE8B  16   8   JSL $00B69A       ; Submit the sixth update request.
01:DE8F  16   8   SEP #$20          ; Restore the caller's accumulator width.
01:DE91   8   8   RTS
```

### 01:DE92

Resolve the six-word opening pattern and write the upper left cell.

```asm
; Source    M   X   Instruction       Interpretation
01:DE92   8   8   REP #$20          ; The two hatch calls enter with byte registers. Use a word accumulator until the final cell has been submitted.
01:DE94  16   8   LDA $0B           ; The word read also fetches the following slot byte.
01:DE96  16   8   AND #$007F        ; Keep only the seven low parameter bits. The Intro parameter $80 selects index zero.
01:DE99  16   8   ASL A
01:DE9A  16   8   ASL A
01:DE9B  16   8   STA $0000         ; Save four times the index in absolute scratch.
01:DE9E  16   8   ASL A
01:DE9F  16   8   ADC $0000         ; The preceding shift cannot set carry for a seven-bit index. Add the saved term to get 12 times the index.
01:DEA2  16   8   CLC
01:DEA3  16   8   ADC #$E365        ; Add the bank-relative base $E365.
01:DEA6  16   8   STA $27           ; Slot+$27 holds the pattern pointer.
01:DEA8  16   8   LDA ($27)         ; Read a little-endian cell ID through the data bank.
01:DEAA  16   8   STA $0008         ; Set the global map ID word.
01:DEAD  16   8   LDA $05
01:DEAF  16   8   SEC
01:DEB0  16   8   SBC #$0010        ; First sample is 16 pixels left of the integer hatch X.
01:DEB3  16   8   STA $0000         ; Publish world X.
01:DEB6  16   8   LDA $1A           ; Read the saved hatch Y independently of current sprite Y.
01:DEB8  16   8   STA $0002         ; Keep this Y for the entire upper row.
01:DEBB  16   8   JSL $08CBCD       ; Commit the map word to the level data.
01:DEBF  16   8   JSL $00B69A       ; Request a graphics update for the same sample. This helper can reject the request after the map write.
```

### 01:DEC3

Open the upper center cell.

```asm
; Source    M   X   Instruction       Interpretation
01:DEC3  16   8   INC $27           ; Two increments advance the pointer by one word.
01:DEC5  16   8   INC $27
01:DEC7  16   8   LDA ($27)
01:DEC9  16   8   STA $0008         ; Use pattern word 1, counting from zero.
01:DECC  16   8   LDA $05
01:DECE  16   8   STA $0000         ; Select the integer hatch X and retain the preceding Y.
01:DED1  16   8   JSL $08CBCD       ; Write the world map.
01:DED5  16   8   JSL $00B69A       ; Request the corresponding screen update.
```

### 01:DED9

Open the upper right cell.

```asm
; Source    M   X   Instruction       Interpretation
01:DED9  16   8   INC $27           ; Advance to word 2.
01:DEDB  16   8   INC $27
01:DEDD  16   8   LDA ($27)
01:DEDF  16   8   STA $0008         ; Install the next ID in absolute scratch.
01:DEE2  16   8   LDA $05
01:DEE4  16   8   CLC
01:DEE5  16   8   ADC #$0010        ; Select X plus 16 pixels, still at saved Y.
01:DEE8  16   8   STA $0000
01:DEEB  16   8   JSL $08CBCD       ; Write the map before checking display bounds.
01:DEEF  16   8   JSL $00B69A       ; Dispatch the screen update.
```

### 01:DEF3

Open the lower left cell.

```asm
; Source    M   X   Instruction       Interpretation
01:DEF3  16   8   INC $27           ; Advance to word 3, starting the second row.
01:DEF5  16   8   INC $27
01:DEF7  16   8   LDA ($27)
01:DEF9  16   8   STA $0008         ; Set the cell ID.
01:DEFC  16   8   LDA $05
01:DEFE  16   8   SEC
01:DEFF  16   8   SBC #$0010        ; Return to X minus 16.
01:DF02  16   8   STA $0000
01:DF05  16   8   LDA $1A
01:DF07  16   8   CLC
01:DF08  16   8   ADC #$0010        ; Add 16 pixels to the original saved Y.
01:DF0B  16   8   STA $0002         ; Retain the second Y for the rest of this row.
01:DF0E  16   8   JSL $08CBCD       ; Commit the map word.
01:DF12  16   8   JSL $00B69A       ; Dispatch the screen update.
```

### 01:DF16

Open the lower center cell.

```asm
; Source    M   X   Instruction       Interpretation
01:DF16  16   8   INC $27           ; Advance to word 4.
01:DF18  16   8   INC $27
01:DF1A  16   8   LDA ($27)
01:DF1C  16   8   STA $0008         ; Set the next cell ID.
01:DF1F  16   8   LDA $05
01:DF21  16   8   STA $0000         ; Use center X with the lower Y.
01:DF24  16   8   JSL $08CBCD       ; Commit the map word.
01:DF28  16   8   JSL $00B69A       ; Dispatch the screen update.
```

### 01:DF2C

Open the lower right cell and return.

```asm
; Source    M   X   Instruction       Interpretation
01:DF2C  16   8   INC $27           ; Advance to word 5. The pointer remains at this last word on return.
01:DF2E  16   8   INC $27
01:DF30  16   8   LDA ($27)
01:DF32  16   8   STA $0008         ; Set the last ID.
01:DF35  16   8   LDA $05
01:DF37  16   8   CLC
01:DF38  16   8   ADC #$0010        ; Move 16 pixels right of the hatch center.
01:DF3B  16   8   STA $0000
01:DF3E  16   8   JSL $08CBCD       ; Commit the final map word.
01:DF42  16   8   JSL $00B69A       ; Request the final screen update.
01:DF46  16   8   SEP #$20          ; Restore byte accumulator mode for the caller.
01:DF48   8   8   RTS
```

### 08:CBCD

Long-call entry for the world map update.

```asm
; Source    M   X   Instruction       Interpretation
08:CBCD  16   8   JSR $CBD1         ; The local subroutine preserves caller status and direct page. The door passes a 16-bit A and 8-bit indices.
```

### 08:CBD0

Return to the hatch writer.

```asm
; Source    M   X   Instruction       Interpretation
08:CBD0  16   8   RTL               ; Return across banks after the map store.
```

### 08:CBD1

Replace a world map cell before any display filtering.

```asm
; Source    M   X   Instruction       Interpretation
08:CBD1  16   8   PHP               ; Save caller widths.
08:CBD2  16   8   PHD
08:CBD3  16   8   REP #$30          ; Use word registers for the position lookup and map ID.
08:CBD5  16  16   LDA #$0000
08:CBD8  16  16   TCD               ; Change the direct page to zero so scratch words are visible.
08:CBD9  16  16   JSR $CC3C         ; Resolve the world coordinate to a byte offset in X.
08:CBDC  16  16   LDA $08           ; Read the requested map ID.
08:CBDE  16  16   STA $7E2800,X     ; Store exactly one word at $7E:2800 plus X.
08:CBE2  16  16   PLD               ; Restore the hatch direct page.
08:CBE3  16  16   PLP               ; Restore the original register widths.
```

### 08:CBE4

Return to the local veneer.

```asm
; Source    M   X   Instruction       Interpretation
08:CBE4  16   8   RTS               ; The hatch call restores 16-bit A and 8-bit indices.
```

## Sources

- `MegaEDXCore/MegaEDX/BossDoorMaps.cs`
- `docs/bosses/review/x2-intro-door/Logic.md`
- `MegaEDXCore/Research/mmx2-intro-hatch.json`
- `tools/levels/test_native_boss_doors.py`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`
- `docs/levels/native-boss-doors.md`
- `docs/parity/native-code/x2/x2-intro-door.md`

## Open questions

- The opening and closing lookups inherit DB. Bank $06 is supported by initialization at $00:8038, the local table records, the pinned hatch research and the importer's $86 LoROM mirror. No live register trace establishes DB on every route. Neither selector mask nor table arithmetic establishes a full set of valid patterns.
- MMXCore.ReadBossDoorMaps and BossDoor.Panel encode both final rows in row order. This reproduces closing cell positions, while the ROM actually writes a vertical pair at a time during closure. BossDoor.PlacePanels installs a geometry pattern. Neither its enumeration nor the package checks establish native queue order or marker timing.
- This note follows the queue producer. It does not establish queue capacity, simultaneous writers, drain timing or whether all twelve records reach the display on one frame. No emulator or visual comparison was run.
