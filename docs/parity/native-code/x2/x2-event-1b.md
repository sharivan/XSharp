# X2 — One-shot map commands and display boundaries

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. Type 2 ID $1B has zero placements in the 13 surveyed event streams. A separate constructor at $01:FE32 can install this ID into a free type 2 slot. Whether that constructor runs in normal gameplay is unresolved. The handler dispatches by the high bit of +$0B. A clear bit passes both saved coordinates to the shared service. A set bit resets both coordinates to zero. Both calls use +$0C as the selector and retire the event immediately after the service returns. The stage directory selects a map command. Each 16-pixel cell reaches WRAM before camera filtering. At exactly 272 pixels of aligned X relative to the chosen camera, the horizontal comparison returns equality and the caller admits the cell without testing Y. An ordinary in-range X instead admits aligned Y from -16 through 224 inclusive. The dynamic selector occupies the low byte of the usual placement link. Both exits bypass the routine that would follow that link and clear the placement marker.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot direct page | +$00 | 2 | Allocator header. Both bytes must be zero for a free record. Ordinary dispatch tests only the low status byte. Construction sets it to 1 and retirement clears both. | `80:D066`, `00:DAD0`, `01:FE38`, `00:DB5E` |
| Type 2 slot direct page | +$01 | 1 | Loaded after each service call without a conditional branch. Cleared with status on retirement. | `01:FE1D`, `01:FE29`, `00:DB5E` |
| Type 2 slot direct page | +$05 | 2 | Integer X word captured from $002C. Read back only when the high bit of +$0B is clear. | `01:FE51`, `01:FE0B` |
| Type 2 slot direct page | +$08 | 2 | Integer Y word captured from $002E. Read back only on the same coordinate-preserving branch. | `01:FE57`, `01:FE10` |
| Type 2 slot direct page | +$0A | 1 | Type 2 selector $1B. The veneer table uses twice this value as a byte displacement. | `01:FE3D`, `80:D06A` |
| Type 2 slot direct page | +$0B | 1 | Argument copied from $0000. Bit 7 set selects zero coordinates. The lower seven bits do not affect the branch. | `01:FE43`, `01:FE05` |
| Type 2 slot direct page | +$0C | 1 | Dynamic selector copied from $0001. On an ordinary placement this byte would instead be the low half of a two-byte link. The one-shot paths never use that link for retirement. | `01:FE49`, `01:FE17`, `01:FE23` |
| Low WRAM | $1D18 | 256 | Sixteen 16-byte event slots ending just before $1E18. The allocator scans upward, stopping at the first free header. | `00:DACD`, `00:DAD0`, `00:DAD7`, `00:DADB` |
| Low WRAM | $0000 | 2 | On construction, low byte supplies mode and high byte supplies selector. The command walker later reuses the word as pixel X. | `01:FE40`, `01:FE46`, `2A:A898`, `2A:A929` |
| Low WRAM | $0002 | 2 | Current pixel Y after adding displacement. | `2A:A8A1`, `2A:A946` |
| Low WRAM | $002C | 2 | X displacement in pixels. The absolute path clears both bytes. The relative entry adds it to every strip origin. | `01:FE4E`, `01:FE0D`, `2A:A803`, `2A:A806`, `2A:A896` |
| Low WRAM | $002E | 2 | Independent Y displacement in pixels, with the same selection rule. | `01:FE54`, `01:FE12`, `2A:A809`, `2A:A80C`, `2A:A89F` |
| Low WRAM | $0020 | 2 | Command base in DBR $04. Indirect reads select the header and the strip list. | `2A:A836`, `2A:A847`, `2A:A873`, `2A:A8A8` |
| Low WRAM | $0024 | 2 | Source offset in bank $04 for the map writes. Queue emission later reuses it for a definition address in the selected layer bank. | `2A:A8AA`, `2A:A8C2`, `2A:A8CB`, `2A:A8CD`, `2A:AA93` |
| Low WRAM | $0028 | 2 | Layer bias in map bytes. Zero selects the first layout and camera. $7E00 selects the second. | `2A:A860`, `2A:A8AF`, `2A:A8BF`, `2A:A913` |
| Low WRAM | $1FAD | 1 | Stage number. Masked to one byte, doubled and used to read a relative table offset. | `2A:A826`, `2A:A829`, `2A:A82F` |
| ROM bank $04 | $DE24 + 2 * stage | 2 | Relative byte offset to a row of command pointers. The row base is $DE24 plus the word read here. There is no local selector bound. | `2A:A82F`, `2A:A833` |
| Map command | +$00 | 1 | Header bit 0 selects the foreground when set. The initial empty check spans the header and first control byte. | `2A:A847`, `2A:A84E`, `2A:A84F` |
| Map command | +$01 + 7 * i | 1 | Control. Low seven bits zero end the list. Bit 0 selects X or Y stepping. Bits 1..6 are the count. Bits 7 and 0 reach the queued headers. | `2A:A873`, `2A:A875`, `2A:A87A`, `2A:A88C`, `2A:A88F` |
| Map command | +$02 + 7 * i | 4 | Two little-endian pixel words for each strip. The independent displacement additions wrap to words, allowing negative relative coordinates. | `2A:A893`, `2A:A896`, `2A:A89C`, `2A:A89F` |
| Map command | +$06 + 7 * i | 2 | Relative source byte offset from command start. One little-endian map word per cell. | `2A:A8A5`, `2A:A8A8`, `2A:A8C2` |
| Coordinate lookup scratch | $0010 | 3 | Pointer to a 32 by 32 layout of single-byte page numbers. The low word is $E800 or $EC00, the bank byte $7E. | `08:CC33`, `08:CC38`, `08:CC3F`, `08:CC44`, `08:CC72` |
| WRAM bank $7E | $2800 + X | 2 | Map word at the resolved page and cell offset plus the layer bias, modulo a 16-bit index. The CPU commits it even outside the display window. | `2A:A8BF`, `2A:A8C4` |
| Low WRAM | $1FE0 | 2 | Number of cells admitted to the display update. The first admitted source is recorded once, then that many consecutive words are used. | `2A:A86A`, `2A:A8F6`, `2A:A8E0`, `2A:AA4F`, `2A:AABA` |
| Low WRAM | $1FE2 | 2 | First-cell latch reset on each strip. | `2A:A867`, `2A:A8F9`, `2A:A8FE` |
| Low WRAM | $1FE6 | 2 | Coordinate selector. Zero steps X, two steps Y. It also chooses the pair writer. | `2A:A870`, `2A:A880`, `2A:A883`, `2A:A8D0`, `2A:AAA8` |
| Low WRAM | $00A6 | 2 | Byte cursor relative to $7E:F000, masked to 11 bits when starting a pair. The two records have equal size. | `2A:AA43`, `2A:AA46`, `2A:AAC7` |
| Display queue record | +$00 | 4 | Header for each record. A masked control byte precedes the little-endian destination word and a byte count of four times the number of cells. | `2A:AA6A`, `2A:AA6C`, `2A:AA73`, `2A:AA78`, `2A:AA83`, `2A:AA85` |
| Ordinary placed slot | +$0C | 2 | Link to the marker in bank $7E. Distinct from the dynamic one-byte selector written to the same low address by this constructor. | `00:DD92`, `00:DB4F`, `00:DB58` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F86E` | `FD F8` | `80` | `80:F8FD` | `80:D06E` | Word at $80:F838 + 2 * $1B. Both normal and restricted scans use this veneer. |
| `80:F8FE` | `05 FE 01` | encoded | `01:FE05` | `80:F8FD` | Long operand in the event veneer for ID $1B. |
| `01:FE1A` | `11 A8 2A` | encoded | `2A:A811` | `01:FE19` | Position-preserving service entry. |
| `01:FE26` | `00 A8 2A` | encoded | `2A:A800` | `01:FE25` | Position-resetting service entry. |
| `01:FE20` | `5C DB 00` | encoded | `00:DB5C` | `01:FE1F` | Retirement after the saved-position call. |
| `01:FE2C` | `5C DB 00` | encoded | `00:DB5C` | `01:FE2B` | Retirement after the zero-position call. |
| `01:FE33` | `CB DA 00` | encoded | `00:DACB` | `01:FE32` | Dynamic constructor searches only the type 2 pool. |
| `2A:A84C` | `EB A8` | `2A` | `2A:A8EB` | `2A:A84B` | Empty map command exit. |
| `2A:A8B4` | `28 CC 08` | encoded | `08:CC28` | `2A:A8B3` | Foreground coordinate lookup. |
| `2A:A8BA` | `2C CC 08` | encoded | `08:CC2C` | `2A:A8B9` | Alternate layer coordinate lookup. |
| `2A:A8C9` | `EF A8` | `2A` | `2A:A8EF` | `2A:A8C8` | Per-cell display admission. |
| `2A:A8E6` | `5A A9` | `2A` | `2A:A95A` | `2A:A8E5` | After-strip display preparation. |
| `2A:A8E9` | `67 A8` | `2A` | `2A:A867` | `2A:A8E8` | Next strip. |
| `2A:A8F0` | `09 A9` | `2A` | `2A:A909` | `2A:A8EF` | Camera-relative test. |
| `2A:A906` | `19 AB` | `2A` | `2A:AB19` | `2A:A905` | Initialize the display address for the first admitted cell. |
| `2A:A961` | `84 A9` | `2A` | `2A:A984` | `2A:A960` | Horizontal run boundary check. |
| `2A:A968` | `E9 A9` | `2A` | `2A:A9E9` | `2A:A967` | Vertical run boundary check. |
| `2A:A96D` | `43 AA` | `2A` | `2A:AA43` | `2A:A96C` | First submission of a split run. |
| `2A:A980` | `43 AA` | `2A` | `2A:AA43` | `2A:A97F` | Common final submission. |
| `08:CC29` | `3C CC` | `08` | `08:CC3C` | `08:CC28` | Foreground pointer setup. |
| `08:CC2D` | `30 CC` | `08` | `08:CC30` | `08:CC2C` | Alternate pointer setup. |
| `2A:AAAE` | `F4 AA` | `2A` | `2A:AAF4` | `2A:AAAD` | Vertical pair writer. |
| `2A:AAB3` | `CB AA` | `2A` | `2A:AACB` | `2A:AAB2` | Horizontal pair writer. |
| `04:DE82` | `CA E1` | `04` | `04:E1CA` | `2A:A833` | Illustrative selector zero in stage 2. The directory word at $04DE28 supplies offset $005E. This example does not prove event placement. |
| `04:DE64` | `B2 E5` | `04` | `04:E5B2` | `2A:A833` | Illustrative selector zero in stage 6. The directory word at $04DE30 supplies offset $0040. This example does not prove event placement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DACB

Find the first of sixteen free type 2 records.

```asm
; Source    M   X   Instruction       Interpretation
00:DACB   8   8   REP #$30          ; Force both widths to words, regardless of the calling widths.
00:DACD  16  16   LDX #$1D18        ; Start at $1D18.
00:DAD0  16  16   LDA $0000,X       ; Read a full little-endian word before deciding the slot is available.
00:DAD3  16  16   BEQ $00:DAFF      ; The shared success return sets Z while preserving the current X.
00:DAD5  16  16   TXA
00:DAD6  16  16   CLC
00:DAD7  16  16   ADC #$0010        ; Advance by sixteen bytes.
00:DADA  16  16   TAX
00:DADB  16  16   CPX #$1E18        ; Test the exclusive limit $1E18.
00:DADE  16  16   BCC $00:DAD0      ; Continue through $1E08 inclusive.
00:DAE0  16  16   SEP #$20          ; A full pool returns byte A and word indices.
00:DAE2   8  16   LDA #$01          ; Return one with Z clear.
00:DAE4   8  16   RTL
```

### 00:DAFF

Report a successful search with a wide X index.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets both the byte accumulator flag and Z, leaving X wide.
00:DB01   8  16   RTL               ; Return without reserving the slot. The caller performs the increment.
```

### 00:DB4B

Identify the linked-record cleanup that both one-shot paths skip.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20          ; This separate entry would clear a placement marker before releasing its slot.
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Load the two-byte link, which would overlap the dynamic selector.
00:DB51   8  16   BEQ $00:DB5C      ; A null link branches to the cleanup target that ID $1B reaches directly.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Use bank $7E temporarily.
00:DB58   8  16   STZ $0000,X       ; Clear the placement marker at the link target.
00:DB5B   8  16   PLB               ; Restore the original data bank before slot cleanup.
```

### 00:DB5C

Release the current slot without wiping its entire payload.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Direct ID $1B entry has byte X. The separate linked path arrives with word X. This clear uses only D and word A.
00:DB5E  16   8   STZ $00           ; Clear the status and the adjoining byte tested together by the allocator.
00:DB60  16   8   STZ $02           ; Clear offsets 2 and 3.
00:DB62  16   8   STZ $0E           ; Clear offsets $0E and $0F. Coordinates, ID and both arguments survive this routine.
00:DB64  16   8   SEP #$20          ; Restore byte A.
00:DB66   8   8   RTL               ; Return directly to the original event veneer.
```

### 00:DD72

Contrast the ordinary placement link with the dynamic selector byte.

```asm
; Source    M   X   Instruction       Interpretation
00:DD72   8  16   LDA ($18),Y       ; Y has reached source byte 3. An ordinary placement provides the event ID here.
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Store the ID at slot offset $0A.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Offset $0B is the single ordinary placement parameter.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Store the low byte of X.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Keep five high position bits.
00:DD88   8  16   STA $0006,X       ; Complete the integer X field.
00:DD8B   8  16   INC $0000,X       ; Activate the ordinary placement.
00:DD8E   8  16   REP #$20          ; Use word A for the placement link.
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; For a placed record, +$0C and +$0D hold a link. The separate $01:FE32 constructor writes only +$0C as an argument.
```

### 01:FE05

Use the position saved in the event when bit 7 is clear.

```asm
; Source    M   X   Instruction       Interpretation
01:FE05   8   8   LDA $0B           ; Read the mode as a byte, independent of the selector at +$0C.
01:FE07   8   8   BMI $01:FE23      ; A negative byte selects the zero-coordinate path.
01:FE09   8   8   REP #$20          ; Widen A for both coordinate words.
01:FE0B  16   8   LDA $05           ; Read X from the slot.
01:FE0D  16   8   STA $002C         ; Stage X in absolute low WRAM.
01:FE10  16   8   LDA $08           ; Read Y from the slot.
01:FE12  16   8   STA $002E         ; Stage Y beside X.
01:FE15  16   8   SEP #$20          ; Restore byte width before reading the selector.
01:FE17   8   8   LDA $0C           ; Use the second argument, not the branch byte.
01:FE19   8   8   JSL $2AA811       ; Enter the service with the staged words intact.
01:FE1D   8   8   LDA $01           ; Read +$01 after the call. The next instruction is unconditional.
01:FE1F   8   8   JML $00DB5C       ; Directly clear the slot without reading a placement link. The rearm entry at $00:DB4B is bypassed.
```

### 01:FE23

Discard the saved position when bit 7 is set.

```asm
; Source    M   X   Instruction       Interpretation
01:FE23   8   8   LDA $0C           ; Load the same selector used by the other branch.
01:FE25   8   8   JSL $2AA800       ; The alternate entry clears all four coordinate bytes.
01:FE29   8   8   LDA $01           ; Read +$01 without a branch on the result.
01:FE2B   8   8   JML $00DB5C       ; Retire through the same direct clear, again skipping the link at +$0C.
```

### 01:FE32

Request a dynamic type 2 slot.

```asm
; Source    M   X   Instruction       Interpretation
01:FE32   8   8   JSL $00DACB       ; Call the dedicated 16-byte slot allocator. The initial widths here are representative. REP #$30 inside the allocator normalizes either width.
```

### 01:FE36

Install the one-shot event only on a successful request.

```asm
; Source    M   X   Instruction       Interpretation
01:FE36   8  16   BNE $01:FE5A      ; Failure skips every slot write. X then equals the exclusive upper bound.
01:FE38   8  16   INC $0000,X       ; Claim a slot by incrementing the first byte of the zero header word to one.
01:FE3B   8  16   LDA #$1B
01:FE3D   8  16   STA $000A,X       ; Write ID $1B. Only the resulting dispatch associates this constructor with the handler.
01:FE40   8  16   LDA $0000
01:FE43   8  16   STA $000B,X       ; Copy absolute scratch byte $0000 to +$0B.
01:FE46   8  16   LDA $0001
01:FE49   8  16   STA $000C,X       ; Copy the adjacent selector byte $0001 to +$0C.
01:FE4C   8  16   REP #$20          ; Widen A before copying both position words.
01:FE4E  16  16   LDA $002C
01:FE51  16  16   STA $0005,X       ; Capture $002C as the integer X word.
01:FE54  16  16   LDA $002E
01:FE57  16  16   STA $0008,X       ; Capture $002E as the integer Y word.
01:FE5A  16  16   SEP #$30          ; Normalize A and indices to bytes on either outcome. The caller receives no retained slot address in full-width X.
01:FE5C   8   8   RTL
```

### 08:CC28

Enter foreground layout lookup.

```asm
; Source    M   X   Instruction       Interpretation
08:CC28  16  16   JSR $CC3C         ; Select the foreground layout base.
08:CC2B  16  16   RTL
```

### 08:CC2C

Enter alternate layout lookup.

```asm
; Source    M   X   Instruction       Interpretation
08:CC2C  16  16   JSR $CC30         ; Select the alternate layout base.
08:CC2F  16  16   RTL
```

### 08:CC30

Address the second layout.

```asm
; Source    M   X   Instruction       Interpretation
08:CC30  16  16   LDA #$EC00
08:CC33  16  16   STA $10           ; Set offset $EC00.
08:CC35  16  16   LDA #$007E
08:CC38  16  16   STA $12           ; Supply bank $7E.
08:CC3A  16  16   BRA $08:CC46      ; Join the common coordinate path.
```

### 08:CC3C

Address the first layout.

```asm
; Source    M   X   Instruction       Interpretation
08:CC3C  16  16   LDA #$E800
08:CC3F  16  16   STA $10           ; Set offset $E800.
08:CC41  16  16   LDA #$007E
08:CC44  16  16   STA $12           ; Supply bank $7E.
```

### 08:CC46

Convert pixel coordinates to a map byte index.

```asm
; Source    M   X   Instruction       Interpretation
08:CC46  16  16   LDA $02
08:CC48  16  16   AND #$00F0
08:CC4B  16  16   ASL A
08:CC4C  16  16   STA $04           ; Use Y bits 4..7 to obtain a row byte offset in steps of 32.
08:CC4E  16  16   LDA $00
08:CC50  16  16   AND #$00FF
08:CC53  16  16   LSR A
08:CC54  16  16   LSR A
08:CC55  16  16   LSR A
08:CC56  16  16   AND #$FFFE        ; Use X bits 4..7 to obtain a column offset in steps of two.
08:CC59  16  16   CLC
08:CC5A  16  16   ADC $04
08:CC5C  16  16   STA $06           ; Combine them into an even offset from zero through $01FE.
08:CC5E  16  16   LDA $00
08:CC60  16  16   XBA
08:CC61  16  16   AND #$001F
08:CC64  16  16   STA $04           ; Save X bits 8..12 as a column in the 32 by 32 layout.
08:CC66  16  16   LDA $02
08:CC68  16  16   AND #$1F00
08:CC6B  16  16   LSR A
08:CC6C  16  16   LSR A
08:CC6D  16  16   LSR A
08:CC6E  16  16   CLC
08:CC6F  16  16   ADC $04           ; Add Y bits 8..12 multiplied by 32.
08:CC71  16  16   TAY
08:CC72  16  16   LDA [$10],Y       ; Read the selected layout with a 16-bit indirect-long load.
08:CC74  16  16   AND #$00FF        ; Retain just one layout byte. The adjacent byte is discarded.
08:CC77  16  16   TAY
08:CC78  16  16   XBA
08:CC79  16  16   ASL A             ; The exchange and shift scale the page index by $0200 modulo $10000.
08:CC7A  16  16   CLC
08:CC7B  16  16   ADC $06           ; Add the within-page offset. Carry from scaling has already been cleared.
08:CC7D  16  16   TAX               ; Return the byte index in X and A.
08:CC7E  16  16   RTS
```

### 2A:A800

Zero both displacement words before entering the common map writer.

```asm
; Source    M   X   Instruction       Interpretation
2A:A800   8   8   PHP               ; Save the calling status before narrowing both registers.
2A:A801   8   8   SEP #$30
2A:A803   8   8   STZ $002C         ; Clear the low X byte.
2A:A806   8   8   STZ $002D         ; Clear the high X byte.
2A:A809   8   8   STZ $002E         ; Clear the low Y byte.
2A:A80C   8   8   STZ $002F         ; Clear the high Y byte.
2A:A80F   8   8   BRA $2A:A814      ; Skip the other entry prologue. The selector in A is unchanged.
```

### 2A:A811

Resolve a bank $04 map command using a stage offset and a selector.

```asm
; Source    M   X   Instruction       Interpretation
2A:A811   8   8   PHP               ; Preserve the original processor status. This entry keeps both caller displacements.
2A:A812   8   8   SEP #$30          ; Normalize A and indices to bytes.
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA               ; The two exchanges with a zero load clear the hidden accumulator byte.
2A:A818   8   8   ASL A             ; Double the selector in byte mode. Bit 7 shifts out, so selectors separated by $80 alias.
2A:A819   8   8   TAY               ; Keep the resulting even byte offset in Y.
2A:A81A   8   8   PHD               ; Save the active event direct page.
2A:A81B   8   8   PHB               ; Save the original data bank.
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Install DBR $04 for both table reads, the command and its map source.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; Set D to zero for the scratch pointers and coordinate words.
2A:A824   8   8   REP #$31          ; Widen both registers and clear carry.
2A:A826  16  16   LDA $1FAD
2A:A829  16  16   AND #$00FF        ; Read only the low byte of the stage.
2A:A82C  16  16   ASL A             ; Two bytes per stage. The masked input cannot shift a one into carry here.
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; Add the stage-relative byte offset to the already doubled selector.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Read a bank $04 word pointer at $DE24 plus the combined offset.
2A:A836  16  16   STA $20           ; Keep the command base at $20. Later source offsets are relative to this word.
2A:A838  16  16   LDX #$5000
2A:A83B  16  16   STX $1FDE         ; Initialize the layer parameter to $5000.
2A:A83E  16  16   LDX $09C5
2A:A841  16  16   STX $1FEA         ; Take its companion value from $09C5.
2A:A844  16  16   LDX #$0000        ; Prepare the zero foreground bias.
2A:A847  16  16   LDA ($20)         ; Test a word covering the header and the first control. A zero header byte alone does not imply an empty command.
2A:A849  16  16   BNE $2A:A84E      ; Any nonzero word reaches the layer test.
2A:A84B  16  16   JMP $A8EB         ; An empty header word returns immediately through the common restore.
```

### 2A:A84E

Select the layer and decode a seven-byte strip descriptor.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A
2A:A84F  16  16   BCS $2A:A860      ; Header bit 0 set retains the foreground defaults. Clear selects the alternate layer.
2A:A851  16  16   LDX #$5800
2A:A854  16  16   STX $1FDE         ; Select the $5800 layer parameter.
2A:A857  16  16   LDX $09C8
2A:A85A  16  16   STX $1FEA         ; Use the second companion word from $09C8.
2A:A85D  16  16   LDX #$7E00        ; Give the alternate layer a byte bias of $7E00.
2A:A860  16  16   STX $28           ; Save the layer bias. It also selects the coordinate lookup and camera pair.
2A:A862  16  16   LDY #$0001        ; The first control is at command offset one.
2A:A865  16  16   REP #$20
2A:A867  16  16   STZ $1FE2         ; Reset the first-admitted-cell flag for the next strip.
2A:A86A  16  16   STZ $1FE0         ; Reset the admitted cell count.
2A:A86D  16  16   LDX #$0020
2A:A870  16  16   STZ $1FE6         ; Default to advancing X at direct-page offset zero.
2A:A873  16  16   LDA ($20),Y
2A:A875  16  16   AND #$007F        ; Only the low seven bits determine termination, length and axis.
2A:A878  16  16   BEQ $2A:A8EB      ; Both $00 and $80 terminate the list.
2A:A87A  16  16   LSR A             ; The low bit selects the axis. Bits 1 through 6 give the cell count.
2A:A87B  16  16   BCC $2A:A886      ; A clear bit keeps axis parameter $20 and X stepping.
2A:A87D  16  16   LDX #$0001
2A:A880  16  16   INC $1FE6
2A:A883  16  16   INC $1FE6         ; Two increments select the Y coordinate at direct-page offset two.
2A:A886  16  16   STX $08           ; Save either $20 or 1 for downstream processing.
2A:A888  16  16   STA $0A           ; Store the count as a word. The body runs before decrement, so valid nonterminal records require a positive count.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4         ; Retain bits 7 and 0 for later use.
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C           ; Add the X displacement from the event or zero, modulo 65536.
2A:A898  16  16   STA $00           ; Store the initial X pixel word.
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E           ; Independently add the Y displacement.
2A:A8A1  16  16   STA $02           ; Store the initial Y pixel word.
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; The source displacement is relative to the command base, not the current strip.
2A:A8AA  16  16   STA $24           ; Store the resulting map source offset in bank $04.
2A:A8AC  16  16   INY
2A:A8AD  16  16   INY
2A:A8AE  16  16   PHY               ; Stack the next control index across the coordinate conversion.
2A:A8AF  16  16   LDA $28
2A:A8B1  16  16   BNE $2A:A8B9      ; A nonzero layer bias selects the other layout table.
2A:A8B3  16  16   JSL $08CC28       ; Resolve the foreground map byte index.
2A:A8B7  16  16   BRA $2A:A8BD      ; Rejoin after the alternate lookup.
```

### 2A:A8B9

Write each map cell before considering its display update.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8B9  16  16   JSL $08CC2C       ; Resolve the alternate layout using the second table in bank $7E.
2A:A8BD  16  16   PLY               ; Restore the cursor for the next strip.
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28           ; Add the layer bias in 16-bit byte units before indexing.
2A:A8C1  16  16   TAX
2A:A8C2  16  16   LDA ($24)         ; Read the next map word through the bank $04 pointer.
2A:A8C4  16  16   STA $7E2800,X     ; Commit the word to $7E:2800 plus the resolved byte index. This precedes all visibility checks.
2A:A8C8  16  16   JSR $A8EF         ; Count cells admitted for the downstream display update.
2A:A8CB  16  16   INC $24
2A:A8CD  16  16   INC $24           ; The two increments advance the source by one word.
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6         ; Index the X word at zero or the Y word at two.
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010        ; Step by 16 pixels.
2A:A8D9  16  16   STA $00,X         ; Store only the selected coordinate.
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A
2A:A8DE  16  16   BNE $2A:A8AE      ; Repeat the lookup and write for each remaining cell.
2A:A8E0  16  16   LDA $1FE0
2A:A8E3  16  16   BEQ $2A:A8E8      ; If none were admitted, omit the downstream call but keep the WRAM changes.
2A:A8E5  16  16   JSR $A95A         ; Process the admitted run after all map writes in this strip.
2A:A8E8  16  16   JMP $A867         ; Continue with the next seven-byte record or the terminator.
```

### 2A:A8EB

Restore the event context on all ordinary exits.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB               ; Restore the caller data bank.
2A:A8EC  16  16   PLD               ; Restore the event direct page.
2A:A8ED  16  16   PLP               ; Restore caller status, including the byte widths used by this event.
```

### 2A:A8EE

Return to the event in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EE   8   8   RTL               ; The handler then reads +$01 and retires.
```

### 2A:A8EF

Count visible cells and latch the first matching source.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EF  16  16   JSR $A909         ; Compute a camera-relative comparison. The final flags can come from either axis.
2A:A8F2  16  16   BEQ $2A:A8F6      ; Z takes precedence over C. Exact equality on either comparison admits the cell.
2A:A8F4  16  16   BCS $2A:A908      ; With Z clear, reject carry set and accept carry clear.
2A:A8F6  16  16   INC $1FE0         ; Count this admitted cell.
2A:A8F9  16  16   LDA $1FE2
2A:A8FC  16  16   BNE $2A:A908      ; Only the first admitted cell initializes the run.
2A:A8FE  16  16   INC $1FE2         ; Mark the first cell seen.
2A:A901  16  16   LDA $24
2A:A903  16  16   STA $1C           ; Keep its source pointer before advancing the strip.
2A:A905  16  16   JSR $AB19         ; Build the initial display address for this run.
2A:A908  16  16   RTS
```

### 2A:A909

Compare aligned cell coordinates against one of two camera pairs.

```asm
; Source    M   X   Instruction       Interpretation
2A:A909  16  16   LDA #$1E5D
2A:A90C  16  16   STA $14           ; Foreground camera X pointer.
2A:A90E  16  16   LDA #$1E60
2A:A911  16  16   STA $18           ; Foreground camera Y pointer.
2A:A913  16  16   LDA $28
2A:A915  16  16   BEQ $2A:A921      ; Bias zero keeps this pair.
2A:A917  16  16   LDA #$1E9D
2A:A91A  16  16   STA $14           ; Alternate layer camera X pointer.
2A:A91C  16  16   LDA #$1EA0
2A:A91F  16  16   STA $18           ; Alternate layer camera Y pointer.
2A:A921  16  16   LDA ($14)
2A:A923  16  16   CLC
2A:A924  16  16   ADC #$0080
2A:A927  16  16   STA $22           ; Calculate camera X plus 128.
2A:A929  16  16   LDA $00
2A:A92B  16  16   AND #$FFF0        ; Round pixel X down to the 16-pixel cell boundary.
2A:A92E  16  16   CLC
2A:A92F  16  16   ADC #$0008        ; Use its center.
2A:A932  16  16   SEC
2A:A933  16  16   SBC $22
2A:A935  16  16   CLC
2A:A936  16  16   ADC #$0098        ; This yields aligned X minus camera X plus 32, wrapped to a word.
2A:A939  16  16   CMP #$0130
2A:A93C  16  16   BCS $2A:A959      ; Return immediately for unsigned results at least 304. Equality therefore bypasses Y yet is admitted by the caller.
2A:A93E  16  16   LDA ($18)
2A:A940  16  16   CLC
2A:A941  16  16   ADC #$0070
2A:A944  16  16   STA $22           ; Calculate camera Y plus 112.
2A:A946  16  16   LDA $02
2A:A948  16  16   AND #$FFF0        ; Round pixel Y down to the cell boundary.
2A:A94B  16  16   CLC
2A:A94C  16  16   ADC #$0008        ; Use the cell center.
2A:A94F  16  16   SEC
2A:A950  16  16   SBC $22
2A:A952  16  16   CLC
2A:A953  16  16   ADC #$0078        ; This yields aligned Y minus camera Y plus 16, wrapped to a word.
2A:A956  16  16   CMP #$00F0        ; The caller admits unsigned results up to and including 240.
2A:A959  16  16   RTS               ; Return C and Z from the last comparison without recomputing either flag.
```

### 2A:A95A

Choose the run splitter by axis.

```asm
; Source    M   X   Instruction       Interpretation
2A:A95A  16  16   PHY               ; Preserve the command cursor.
2A:A95B  16  16   LDA $08
2A:A95D  16  16   LSR A
2A:A95E  16  16   BCS $2A:A967      ; Parameter 1 takes the vertical path.
2A:A960  16  16   JSR $A984         ; Check a horizontal run for a boundary crossing.
2A:A963  16  16   BCS $2A:A97F      ; Carry set sends one run only.
2A:A965  16  16   BRA $2A:A96C      ; Carry clear goes through the first submission of a split run.
```

### 2A:A967

Submit one run or two, then return to the next strip.

```asm
; Source    M   X   Instruction       Interpretation
2A:A967  16  16   JSR $A9E9         ; Check the vertical run boundary.
2A:A96A  16  16   BCS $2A:A97F      ; Carry set skips the split.
2A:A96C  16  16   JSR $AA43         ; Process the first piece in the current scratch fields.
2A:A96F  16  16   LDA $0012
2A:A972  16  16   STA $0C           ; Restore the saved address.
2A:A974  16  16   LDA $001E
2A:A977  16  16   STA $1C           ; Restore the saved source.
2A:A979  16  16   LDA $0026
2A:A97C  16  16   STA $1FE0         ; Restore the saved count.
2A:A97F  16  16   JSR $AA43         ; Process the saved piece, or the whole run when there was no split.
2A:A982  16  16   PLY               ; Restore Y for the next control byte.
2A:A983  16  16   RTS
```

### 2A:A984

Split a horizontal display run at the 32-word row edge.

```asm
; Source    M   X   Instruction       Interpretation
2A:A984  16  16   LDA $1FE0
2A:A987  16  16   ASL A
2A:A988  16  16   DEC A
2A:A989  16  16   CLC
2A:A98A  16  16   ADC $0C
2A:A98C  16  16   STA $22           ; Compute the inclusive last address as start plus twice the cell count minus one.
2A:A98E  16  16   LDA $0C
2A:A990  16  16   ORA #$001F
2A:A993  16  16   CMP $22
2A:A995  16  16   BCS $2A:A9E8      ; A last address within this row returns with C set.
2A:A997  16  16   LDA $0C
2A:A999  16  16   STA $0012         ; Save the original address.
2A:A99C  16  16   LDA $1C
2A:A99E  16  16   STA $001E         ; Save the original map source.
2A:A9A1  16  16   LDA $1FE0
2A:A9A4  16  16   STA $0026
2A:A9A7  16  16   LDA $0C
2A:A9A9  16  16   ORA #$001F
2A:A9AC  16  16   INC A
2A:A9AD  16  16   SEC
2A:A9AE  16  16   SBC $0C
2A:A9B0  16  16   LSR A
2A:A9B1  16  16   STA $0026         ; Count the original cells before the row boundary by halving the remaining words.
2A:A9B4  16  16   EOR #$FFFF
2A:A9B7  16  16   INC A
2A:A9B8  16  16   CLC
2A:A9B9  16  16   ADC $1FE0
2A:A9BC  16  16   STA $1FE0         ; Use the remaining cells after the boundary first.
2A:A9BF  16  16   LDA $0026
2A:A9C2  16  16   ASL A
2A:A9C3  16  16   CLC
2A:A9C4  16  16   ADC $1C
2A:A9C6  16  16   STA $1C           ; Advance the source by twice the saved cell count.
2A:A9C8  16  16   LDX #$5800
2A:A9CB  16  16   LDA $28
2A:A9CD  16  16   BEQ $2A:A9D2      ; Foreground wraps at $5800. The other layer wraps at $6000.
2A:A9CF  16  16   LDX #$6000
2A:A9D2  16  16   STX $22
2A:A9D4  16  16   LDA $0C
2A:A9D6  16  16   AND #$FFE0
2A:A9D9  16  16   CLC
2A:A9DA  16  16   ADC #$0400
2A:A9DD  16  16   CMP $22
2A:A9DF  16  16   BCC $2A:A9E5      ; Retain the next page when below the wrap limit.
2A:A9E1  16  16   SEC
2A:A9E2  16  16   SBC #$0800        ; Otherwise subtract $0800.
2A:A9E5  16  16   STA $0C
2A:A9E7  16  16   CLC               ; Carry clear tells the caller to handle both pieces.
2A:A9E8  16  16   RTS
```

### 2A:A9E9

Split a vertical display run at the page edge.

```asm
; Source    M   X   Instruction       Interpretation
2A:A9E9  16  16   LDA $1FE0
2A:A9EC  16  16   DEC A
2A:A9ED  16  16   ASL A
2A:A9EE  16  16   ASL A
2A:A9EF  16  16   ASL A
2A:A9F0  16  16   ASL A
2A:A9F1  16  16   ASL A
2A:A9F2  16  16   ASL A
2A:A9F3  16  16   CLC
2A:A9F4  16  16   ADC $0C
2A:A9F6  16  16   STA $22           ; Compute start plus (count minus one) times 64.
2A:A9F8  16  16   LDA $0C
2A:A9FA  16  16   ORA #$03E0
2A:A9FD  16  16   CMP $22
2A:A9FF  16  16   BCS $2A:AA42      ; If the final address fits in the page, return with carry set.
2A:AA01  16  16   LDA $0C
2A:AA03  16  16   STA $0012         ; Save the initial address.
2A:AA06  16  16   LDA $1C
2A:AA08  16  16   STA $001E         ; Save the initial source.
2A:AA0B  16  16   LDA $1FE0
2A:AA0E  16  16   STA $0026
2A:AA11  16  16   LDA $0C
2A:AA13  16  16   ORA #$03E0
2A:AA16  16  16   CLC
2A:AA17  16  16   ADC #$0020
2A:AA1A  16  16   SEC
2A:AA1B  16  16   SBC $0C
2A:AA1D  16  16   LSR A
2A:AA1E  16  16   LSR A
2A:AA1F  16  16   LSR A
2A:AA20  16  16   LSR A
2A:AA21  16  16   LSR A
2A:AA22  16  16   LSR A
2A:AA23  16  16   STA $0026         ; Divide the distance to the end by 64 to count cells before the wrap.
2A:AA26  16  16   EOR #$FFFF
2A:AA29  16  16   INC A
2A:AA2A  16  16   CLC
2A:AA2B  16  16   ADC $1FE0
2A:AA2E  16  16   STA $1FE0         ; Subtract the saved count from the total.
2A:AA31  16  16   LDA $0026
2A:AA34  16  16   ASL A
2A:AA35  16  16   CLC
2A:AA36  16  16   ADC $1C
2A:AA38  16  16   STA $1C           ; Advance the source past those cells.
2A:AA3A  16  16   LDA $0C
2A:AA3C  16  16   AND #$FC1F
2A:AA3F  16  16   STA $0C           ; Clear the destination row bits to restart at the top of this page.
2A:AA41  16  16   CLC               ; Return clear carry for two submissions.
2A:AA42  16  16   RTS
```

### 2A:AA43

Build a pair of update records for a run.

```asm
; Source    M   X   Instruction       Interpretation
2A:AA43  16  16   LDA $00A6
2A:AA46  16  16   AND #$07FF        ; Retain the low eleven bits of the queue cursor.
2A:AA49  16  16   CLC
2A:AA4A  16  16   ADC #$F000
2A:AA4D  16  16   STA $14           ; Take the first record at $F000 plus that byte displacement.
2A:AA4F  16  16   LDA $1FE0
2A:AA52  16  16   ASL A
2A:AA53  16  16   ASL A
2A:AA54  16  16   ADC #$0004
2A:AA57  16  16   ADC $14
2A:AA59  16  16   STA $18           ; The second follows four header bytes and four bytes per cell.
2A:AA5B  16  16   LDA #$007E
2A:AA5E  16  16   STA $16
2A:AA60  16  16   STA $1A           ; Set both long pointer banks to $7E.
2A:AA62  16  16   SEP #$20
2A:AA64   8  16   LDY #$0000
2A:AA67   8  16   LDA $1FE4
2A:AA6A   8  16   STA [$14],Y       ; Store the masked control byte in the first header.
2A:AA6C   8  16   STA [$18],Y       ; Repeat it for the second.
2A:AA6E   8  16   INY
2A:AA6F   8  16   REP #$20
2A:AA71  16  16   LDA $0C
2A:AA73  16  16   STA [$14],Y       ; Store the first display word address.
2A:AA75  16  16   CLC
2A:AA76  16  16   ADC $08
2A:AA78  16  16   STA [$18],Y       ; Add the axis-dependent spacing, one or 32 words, for the companion.
2A:AA7A  16  16   INY
2A:AA7B  16  16   INY
2A:AA7C  16  16   SEP #$20
2A:AA7E   8  16   LDA $1FE0
2A:AA81   8  16   ASL A
2A:AA82   8  16   ASL A
2A:AA83   8  16   STA [$14],Y
2A:AA85   8  16   STA [$18],Y       ; Both byte lengths equal four times the cell count.
2A:AA87   8  16   INY
2A:AA88   8  16   REP #$20
2A:AA8A  16  16   LDA ($1C)         ; Dereference the current source through DBR $04.
2A:AA8C  16  16   ASL A
2A:AA8D  16  16   ASL A
2A:AA8E  16  16   ASL A
2A:AA8F  16  16   CLC
2A:AA90  16  16   ADC $1FEA
2A:AA93  16  16   STA $24           ; Each map word indexes an eight-byte record relative to the selected layer base.
2A:AA95  16  16   PHB
2A:AA96  16  16   SEP #$20
2A:AA98   8  16   LDA $09C7
2A:AA9B   8  16   PHX
2A:AA9C   8  16   LDX $28
2A:AA9E   8  16   BEQ $2A:AAA3      ; With zero bias keep the bank from $09C7, otherwise use $09CA.
2A:AAA0   8  16   LDA $09CA
2A:AAA3   8  16   PLX
2A:AAA4   8  16   PHA
2A:AAA5   8  16   PLB               ; Switch the data bank only for this record.
2A:AAA6   8  16   REP #$20
2A:AAA8  16  16   LDA $1FE6
2A:AAAB  16  16   BEQ $2A:AAB2      ; A zero axis index selects horizontal order.
2A:AAAD  16  16   JSR $AAF4         ; Write in the vertical order.
2A:AAB0  16  16   BRA $2A:AAB5      ; Skip the horizontal writer.
```

### 2A:AAB2

Finish each record pair and advance the queue cursor.

```asm
; Source    M   X   Instruction       Interpretation
2A:AAB2  16  16   JSR $AACB         ; Write in the horizontal order.
2A:AAB5  16  16   PLB               ; Restore DBR $04 before dereferencing another map word.
2A:AAB6  16  16   INC $1C
2A:AAB8  16  16   INC $1C           ; Advance by one source word.
2A:AABA  16  16   DEC $1FE0
2A:AABD  16  16   BNE $2A:AA8A      ; Fill both records until the current piece is exhausted.
2A:AABF  16  16   TYA
2A:AAC0  16  16   CLC
2A:AAC1  16  16   ADC $18           ; Y now spans the header and payload of the second record.
2A:AAC3  16  16   SEC
2A:AAC4  16  16   SBC #$F000
2A:AAC7  16  16   STA $00A6         ; Store an offset from $F000. The mask is applied at the start of the next submission.
2A:AACA  16  16   RTS
```

### 2A:AACB

Arrange horizontal records by rows.

```asm
; Source    M   X   Instruction       Interpretation
2A:AACB  16  16   LDA ($24)         ; Use four successive words from the selected eight-byte definition.
2A:AACD  16  16   INC $24
2A:AACF  16  16   INC $24
2A:AAD1  16  16   STA [$14],Y       ; The first pair belongs to the first output record.
2A:AAD3  16  16   INY
2A:AAD4  16  16   INY
2A:AAD5  16  16   LDA ($24)
2A:AAD7  16  16   INC $24
2A:AAD9  16  16   INC $24
2A:AADB  16  16   STA [$14],Y
2A:AADD  16  16   DEY
2A:AADE  16  16   DEY               ; The two decrements return Y to the original output position.
2A:AADF  16  16   LDA ($24)
2A:AAE1  16  16   INC $24
2A:AAE3  16  16   INC $24
2A:AAE5  16  16   STA [$18],Y
2A:AAE7  16  16   INY
2A:AAE8  16  16   INY
2A:AAE9  16  16   LDA ($24)
2A:AAEB  16  16   INC $24
2A:AAED  16  16   INC $24
2A:AAEF  16  16   STA [$18],Y
2A:AAF1  16  16   INY
2A:AAF2  16  16   INY
2A:AAF3  16  16   RTS               ; Y has advanced by four bytes across both writes.
```

### 2A:AAF4

Arrange vertical records by columns.

```asm
; Source    M   X   Instruction       Interpretation
2A:AAF4  16  16   LDA ($24)
2A:AAF6  16  16   INC $24
2A:AAF8  16  16   INC $24
2A:AAFA  16  16   STA [$14],Y       ; Write the first word to the first record.
2A:AAFC  16  16   LDA ($24)
2A:AAFE  16  16   INC $24
2A:AB00  16  16   INC $24
2A:AB02  16  16   STA [$18],Y       ; Write the second word to the companion.
2A:AB04  16  16   INY
2A:AB05  16  16   INY
2A:AB06  16  16   LDA ($24)
2A:AB08  16  16   INC $24
2A:AB0A  16  16   INC $24
2A:AB0C  16  16   STA [$14],Y       ; Write the third word to the first record.
2A:AB0E  16  16   LDA ($24)
2A:AB10  16  16   INC $24
2A:AB12  16  16   INC $24
2A:AB14  16  16   STA [$18],Y       ; Write the fourth word to the companion.
2A:AB16  16  16   INY
2A:AB17  16  16   INY
2A:AB18  16  16   RTS               ; Return after four output bytes in each record.
```

### 2A:AB19

Compute a display word address for the first admitted cell.

```asm
; Source    M   X   Instruction       Interpretation
2A:AB19  16  16   LDA $00
2A:AB1B  16  16   AND #$0100
2A:AB1E  16  16   ASL A
2A:AB1F  16  16   ASL A
2A:AB20  16  16   CLC
2A:AB21  16  16   ADC $1FDE         ; Choose the $0400 page from X bit 8 and the layer base.
2A:AB24  16  16   STA $0C           ; Save the page start.
2A:AB26  16  16   LDA $00
2A:AB28  16  16   AND #$00F0
2A:AB2B  16  16   LSR A
2A:AB2C  16  16   LSR A
2A:AB2D  16  16   LSR A
2A:AB2E  16  16   STA $0E           ; X bits 4..7 select even columns.
2A:AB30  16  16   LDA $02
2A:AB32  16  16   AND #$00F0
2A:AB35  16  16   ASL A
2A:AB36  16  16   ASL A
2A:AB37  16  16   CLC
2A:AB38  16  16   ADC $0E           ; Combine the column with a 64-word step per 16-pixel row.
2A:AB3A  16  16   ADC $0C
2A:AB3C  16  16   STA $0C           ; Save the resulting address. The Y page number is absent from this calculation.
2A:AB3E  16  16   RTS
```

### 80:D05E

Admit an occupied type 2 slot and double its selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D05E   8   8   REP #$20          ; Use a word accumulator for the first record address.
80:D060  16   8   LDA #$1D18
80:D063  16   8   TCD               ; Set D to the slot base, initially $1D18.
80:D064  16   8   SEP #$30          ; Force accumulator and index bytes before reading the local flags.
80:D066   8   8   LDA $00
80:D068   8   8   BEQ $80:D071      ; A zero status skips the dispatch.
80:D06A   8   8   LDA $0A           ; ID $1B supplies byte offset $36 after ASL.
80:D06C   8   8   ASL A
80:D06D   8   8   TAX
80:D06E   8   8   JSR ($F838,X)     ; Call the program-bank word at $80:F838 plus the doubled ID. The $00 alias contains the same bytes.
```

### 80:D07F

Check the alternate scan before assigning activation timing.

```asm
; Source    M   X   Instruction       Interpretation
80:D07F   8   8   REP #$20          ; Set up the same slot range as the ordinary scan.
80:D081  16   8   LDA #$1D18
80:D084  16   8   TCD
80:D085  16   8   SEP #$30          ; Force both register widths to bytes.
80:D087   8   8   LDA $00
80:D089   8   8   BPL $80:D092      ; Only a status with bit 7 set reaches dispatch here. A fresh constructor status of 1 does not qualify.
80:D08B   8   8   LDA $0A
80:D08D   8   8   ASL A
80:D08E   8   8   TAX
80:D08F   8   8   JSR ($F838,X)     ; Use the same doubled-ID table as the normal scan.
```

### 80:F8FD

Bridge the local table call to the bank $01 handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F8FD   8   8   JSL $01FE05       ; Long call to the unique target for ID $1B. D still identifies this slot.
80:F901   8   8   RTS               ; The long return from the retirement helper reaches this near return.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `MegaEDXCore/MegaEDX/Mmx2MapRecipes.cs`
- `MegaEDXCore/MegaEDX/Mmx2SlidameExitMaps.cs`
- `docs/parity/native-code/x2/x2-sea-canthller.md`
- `docs/bosses/review/morph-moth/Terrain.md`
- `docs/levels/native-level-animation.md`

## Open questions

- No placed row selects this destination in the surveyed streams. Static construction does not establish the stage, caller, selector values or actual in-game execution. No emulator or visual validation was performed.
- There is no literal bank $01 or $81 long pointer to $FE32 in the supplied image and no $FE32 word in bank $01. This does not exclude indirect or computed transfers. A newly allocated status 1 is eligible for the regular scan, but the restricted scan requires bit 7. No update ordering with a real producer has been established.
- The isolated stage 2 and stage 6 selector-zero lookups illustrate table format only. Stage 2 has two three-cell vertical strips. Stage 6 has four two-cell horizontal strips starting at X -8 and relative Y -24, -8, 8 and 24. Neither example establishes a live ID $1B activation.
- The caller provides no bounds checks for the stage, selector, strip count or queue capacity. Queue construction establishes CPU writes only. Transfer timing and the appearance of a particular camera boundary were not measured.
- Mmx2MapRecipes.ReadForeground validates stage 0..12 and selector 0..127 before calling DecodeGroup. This host reader requires header byte 1. The native entry tests bit 0, uses an eight-bit shift that aliases high selectors and supports another layer. The type 2 exporter switch has no explicit $1B case. Existing foreground map readers do not demonstrate a live event route.
- Other literal $1B writes belong to different pools. $03:A76E uses the projectile pool at $1318, $04:966B uses the actor pool at $0D18, and $29:D2C9 restores the magnetic-field ID after counting small actors from $1818. Those sites do not establish type 2 placement or construction.
