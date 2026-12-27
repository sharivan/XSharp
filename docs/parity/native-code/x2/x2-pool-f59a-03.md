# X2 — Slidame moving field contacts and side handshakes

X2 USA 637079014421563283CDED6AEAA0604597B2E33C. Field $01:D696 starts at headerless file 0x00D696. The 13 stage lists contain no direct type 0 ID $03. Enemy $04 has one stage 00 placement and four stage 09 variants. Its $06 side builds this field dynamically with distinct links to the side and body. The type 0 dispatcher uses bank $80 as the LoROM mirror of $00 and byte widths from $80CFA7. The launch visits confirm DBR $06 for the absolute tables. The ten layout lists contain 45 segments in total. The signed offset triples match the ten FieldOffsets rows in SlidameSideDevice.cs. Contact precedes motion. A stop requires exact equality at a shifted target, whereas the dismantling path tests proximity to the unshifted target first. The wrapper checks the release byte only after executing that update.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low RAM | $1518 through $1817 | 768 | Sixteen slots at stride $30. The scan checks activity as a byte and allocation checks a zero leading word. | `80:CFA3`, `80:CFA9`, `80:CFB8`, `80:CFBB`, `00:DA7F`, `00:DA82`, `00:DA89`, `00:DA8D` |
| Low RAM | $1F5D | 1 | A nonzero encounter release value clears this field after its state handler. | `01:D69B`, `01:D69E` |
| Type 0 field slot | +$01 | 1 | Even phase byte. Zero initializes then falls into the update. Two starts directly at the update. | `01:D696`, `01:D6E8` |
| Type 0 field slot | +$05 | 2 | Integer X. Parent aligns to a 16-pixel grid. Initialization applies the half-tile offset. | `01:B3EF`, `01:B42D`, `01:B444`, `01:D6FB`, `01:D7AB`, `01:D7D1` |
| Type 0 field slot | +$08 | 2 | Integer Y, combined with a subtype-specific vertical anchor when publishing terrain requests. | `01:B3FA`, `01:D704`, `01:D8F8` |
| Type 0 field slot | +$0A | 1 | Field ID three in the $F59A item table, distinct from small or type 2 ID three. | `01:B3CC`, `80:D001` |
| Type 0 field slot | +$0B | 1 | Subtype from the first byte of a segment. The ten verified lists reference types zero through 22 with gaps. No local range guard precedes indexing. | `01:B3D9`, `01:D6AE`, `01:D6DD`, `01:D70F` |
| Type 0 field slot | +$0E | 1 | Previous range status gates both contact passes. The wrapper refreshes it after the update. | `80:CFFF`, `01:D782`, `01:D7EE`, `01:D6A0` |
| Type 0 field slot | +$11 | 1 | Bit six controls offset sign, the body notification and one horizontal correction mask. Word BIT at +$10 reads this bit as V. | `01:B3E4`, `01:D6C8`, `01:D6EF`, `01:D811`, `01:D8B8` |
| Type 0 field slot | +$1A | 2 | Signed horizontal velocity in 1/256 pixels, copied from the side and cleared on exact arrival. | `01:B40D`, `01:D7A3`, `01:D7E6`, `01:D7E8` |
| Type 0 field slot | +$1C | 1 | Terrain refresh enable. The spawning word write sets the low byte to one. | `01:B413`, `01:D7B3` |
| Type 0 field slot | +$1E | 2 | Low-memory pointer to side $06, initialized from D. Used before validating side ID. | `01:B400`, `01:D71A`, `01:D75C`, `01:D7C9`, `01:D7FE` |
| Type 0 field slot | +$20 | 2 | Descriptor word in the active data bank. | `01:D6D5`, `01:D89A` |
| Type 0 field slot | +$27 | 2 | Signed integer half-tile shift, -8 when flag $40 is set and +8 otherwise. Added on creation and again to the target comparison only. | `01:D6F6`, `01:D7CF` |
| Type 0 field slot | +$29 | 2 | Body address copied from side +$33. Separate from the side pointer. | `01:B405`, `01:D748`, `01:D80F` |
| Type 0 field slot | +$2C | 2 | Contact latch word. Bit zero is set on negative signed Y after a deep contact. The active path tests its low byte. | `01:D84E`, `01:D78E` |
| Linked side $06 | +$33 | 2 | Address of body $04. Supplies its variant and the field backlink. | `01:B3A6`, `01:B403` |
| Linked side $06 | +$37 | 1 | Status. Bit zero inhibits motion and bit seven signals the high-bit handshake. Low seven bits are tested together during validation. | `01:B3BF`, `01:D73C`, `01:D768`, `01:D772`, `01:D79A`, `01:D7E1`, `01:D80C` |
| Linked side $06 | +$38 | 1 | Dismantling byte. A nonzero byte within the strict target window becomes $FF before ordinary validation. | `01:D71C`, `01:D741`, `01:D779` |
| Linked side $06 | +$3D | 2 | Unshifted integer target X. Used for the strict 24-pixel window and later for equality after the shift. | `01:D725`, `01:D7CB` |
| Body $04 | +$1E | 1 | Directional notifications OR in $40 or $80, preserving existing bits. | `01:D819`, `01:D81C` |
| Bank $06 layout | $BF3D | 20 | Ten little-endian relative offsets from this same base. Index is twice body variant plus side ordinal. Each pointed list begins with a count followed by six-byte records: type, flags, signed X word and signed Y word. Counts are 3, 3, 4, 4, 5, 5, 5, 5, 5 and 6. | `01:B3B4`, `01:B3B9`, `01:B3D6`, `01:B3DD`, `01:B3EA`, `01:B3F4` |
| Bank $06 anchor words | $E2B4 | 46 | Two bytes per segment type. Referenced distances are 16, 48 and 64 pixels. | `01:D707`, `01:D8FB` |
| Bank $06 descriptor table | $E2E2 | 46 | Two-byte addresses indexed by twice the subtype using a byte index. Verified entries point within bank $06. | `01:D6D2` |
| Low RAM | $002C | 4 | Two absolute scratch words passed as current integer X and adjusted Y to the terrain service. Separate from slot +$2C. | `01:D6FD`, `01:D70A`, `01:D8F1`, `01:D8FE` |
| Low RAM | $0A04 | 2 | Player contact word updated with vertical mask four or eight and the later horizontal mask. | `01:D87A`, `01:D8E3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:D6A8` | `AC D6` | `01` | `01:D6AC` | `01:D698` | Initialize a segment, offset its anchor and publish terrain coordinates. Program-bank word at byte offset $00. |
| `01:D6AA` | `18 D7` | `01` | `01:D718` | `01:D698` | Check teardown proximity before ordinary validation. Program-bank word at byte offset $02. |
| `06:E2E2` | `1A E3` | `06` | `06:E31A` | `01:D6D2` | Field subtype 0 descriptor stored at +$20. Data-bank word indexed by twice the subtype. |
| `06:E2E8` | `10 E3` | `06` | `06:E310` | `01:D6D2` | Field subtype 3 descriptor stored at +$20. Data-bank word indexed by twice the subtype. |
| `06:E2EA` | `15 E3` | `06` | `06:E315` | `01:D6D2` | Field subtype 4 descriptor stored at +$20. Data-bank word indexed by twice the subtype. |
| `80:CFAE` | `F1 CF` | `80` | `80:CFF1` | `80:CFAD` | Select the type 0 bridge. |
| `80:F5DC` | `96 D6 01` | encoded | `01:D696` | `80:F5DB` | Run the field phase before testing release. |
| `01:B2FF` | `9B B3` | `01` | `01:B39B` | `01:B2FE` | Index the field list and allocate each segment. |
| `01:B3C4` | `7D DA 00` | encoded | `00:DA7D` | `01:B3C3` | Search the item pool. |
| `01:B409` | `1D B4` | `01` | `01:B41D` | `01:B408` | Align a nonzero side to the preceding grid boundary. |
| `01:D750` | `EC D7` | `01` | `01:D7EC` | `01:D74F` | Fallback contact for an invalid or stopping link. |
| `01:D75A` | `EC D7` | `01` | `01:D7EC` | `01:D759` | Fallback contact for an invalid or stopping link. |
| `01:D766` | `EC D7` | `01` | `01:D7EC` | `01:D765` | Fallback contact for an invalid or stopping link. |
| `01:D770` | `EC D7` | `01` | `01:D7EC` | `01:D76F` | Fallback contact for an invalid or stopping link. |
| `01:D787` | `22 D8 01` | encoded | `01:D822` | `01:D786` | Check live player overlap. |
| `01:D7C5` | `EA D8` | `01` | `01:D8EA` | `01:D7C4` | Reissue the terrain command after a grid step. |
| `01:D7F3` | `22 D8 01` | encoded | `01:D822` | `01:D7F2` | Check live player overlap. |
| `80:F5A0` | `DB F5` | `80` | `80:F5DB` | `80:D005` | Moving field bridge. Program-bank word at byte offset $06. |
| `06:E2E4` | `1A E3` | `06` | `06:E31A` | `01:D6D2` | Field subtype 1 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E2E6` | `1A E3` | `06` | `06:E31A` | `01:D6D2` | Field subtype 2 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E2EC` | `15 E3` | `06` | `06:E315` | `01:D6D2` | Field subtype 5 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E2EE` | `15 E3` | `06` | `06:E315` | `01:D6D2` | Field subtype 6 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E2F0` | `10 E3` | `06` | `06:E310` | `01:D6D2` | Field subtype 7 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E2F2` | `15 E3` | `06` | `06:E315` | `01:D6D2` | Field subtype 8 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E2F4` | `10 E3` | `06` | `06:E310` | `01:D6D2` | Field subtype 9 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E2F6` | `15 E3` | `06` | `06:E315` | `01:D6D2` | Field subtype 10 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E2F8` | `15 E3` | `06` | `06:E315` | `01:D6D2` | Field subtype 11 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E2FA` | `10 E3` | `06` | `06:E310` | `01:D6D2` | Field subtype 12 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E2FC` | `15 E3` | `06` | `06:E315` | `01:D6D2` | Field subtype 13 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E302` | `15 E3` | `06` | `06:E315` | `01:D6D2` | Field subtype 16 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E304` | `15 E3` | `06` | `06:E315` | `01:D6D2` | Field subtype 17 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E306` | `10 E3` | `06` | `06:E310` | `01:D6D2` | Field subtype 18 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E308` | `15 E3` | `06` | `06:E315` | `01:D6D2` | Field subtype 19 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E30A` | `10 E3` | `06` | `06:E310` | `01:D6D2` | Field subtype 20 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E30C` | `10 E3` | `06` | `06:E310` | `01:D6D2` | Field subtype 21 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |
| `06:E30E` | `10 E3` | `06` | `06:E310` | `01:D6D2` | Field subtype 22 contact descriptor stored at +$20. The five placement probes verify this indexed reader. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E286` | `036286` | `01:D6B2`, `01:D6B7` | 14 | 2 | 1 + 1 | 28 | Field subtypes 0 to 13, primary selector and secondary lookup index. |
| `06:E2B4` | `0362B4` | `01:D707` | 14 | 2 | 2 | 28 | Field subtypes 0 to 13, Y offset subtracted when starting a terrain column. |
| `06:E31F` | `03631F` | `01:D6DF` | 14 | 1 | 1 | 14 | Field subtypes 0 to 13, animation selector. |
| `06:E336` | `036336` | `01:D711` | 14 | 1 | 1 | 14 | Field subtypes 0 to 13, map recipe selector for setup and refresh. |
| `06:E2A6` | `0362A6` | `01:D6B2`, `01:D6B7` | 7 | 2 | 1 + 1 | 14 | Operand `06:E286`, first byte index 32. Field subtypes 16 to 22, primary selector and secondary lookup index. |
| `06:E2D4` | `0362D4` | `01:D707` | 7 | 2 | 2 | 14 | Operand `06:E2B4`, first byte index 32. Field subtypes 16 to 22, Y offset subtracted when starting a terrain column. |
| `06:E32F` | `03632F` | `01:D6DF` | 7 | 1 | 1 | 7 | Operand `06:E31F`, first byte index 16. Field subtypes 16 to 22, animation selector. |
| `06:E346` | `036346` | `01:D711` | 7 | 1 | 1 | 7 | Operand `06:E336`, first byte index 16. Field subtypes 16 to 22, map recipe selector for setup and refresh. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CFA1

Scan type 0 records.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20
80:CFA3  16   8   LDA #$1518        ; Start at $1518.
80:CFA6  16   8   TCD               ; Select the direct page for this item.
80:CFA7  16   8   SEP #$30          ; Normalize accumulator and indexes to bytes.
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0      ; Skip inactive slots.
80:CFAD   8   8   JSR $CFF1         ; Dispatch an active item.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE      ; A nonzero gate can change the scan path.
80:CFB5   8   8   REP #$21
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030        ; Advance by one $30-byte record.
80:CFBB  16   8   CMP #$1818
80:CFBE  16   8   BCC $80:CFA6      ; Repeat through $1818 exclusive.
80:CFC0  16   8   SEP #$30
80:CFC2   8   8   RTS
```

### 80:CFF1

Select the type 0 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Save the current integer coordinates.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24
80:CFFB  16   8   SEP #$20
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Clear bit seven of the prior range byte.
80:D001   8   8   LDA $0A           ; Load the local item ID.
80:D003   8   8   ASL A
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; Use twice the ID as a byte offset from $F59A.
```

### 80:F5DB

Moving field bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F5DB   8   8   JSL $01D696       ; Call bank $01 with D addressing the field, then RTS to the item scan.
80:F5DF   8   8   RTS
```

### 01:B2FE

Construct fields from a side update.

```asm
; Source    M   X   Instruction       Interpretation
01:B2FE   8   8   JSR $B39B         ; Call the layout helper. It leaves indexes wide.
```

### 01:B39B

Index the field list and allocate each segment.

```asm
; Source    M   X   Instruction       Interpretation
01:B39B   8   8   LDA $0B
01:B39D   8   8   LSR A             ; Convert side offsets zero and two into ordinals zero and one.
01:B39E   8   8   STA $0000         ; Save the ordinal in absolute scratch.
01:B3A1   8   8   REP #$10          ; Widen indexes for the body backlink.
01:B3A3   8  16   LDA #$00
01:B3A5   8  16   XBA
01:B3A6   8  16   LDX $33           ; Read the body address.
01:B3A8   8  16   LDA $000B,X
01:B3AB   8  16   ASL A
01:B3AC   8  16   CLC
01:B3AD   8  16   ADC $0000         ; Add the ordinal to twice the body variant.
01:B3B0   8  16   REP #$20
01:B3B2  16  16   ASL A
01:B3B3  16  16   TAX
01:B3B4  16  16   LDY $BF3D,X       ; Read a word offset from $06BF3D, with two entries per variant.
01:B3B7  16  16   SEP #$20
01:B3B9   8  16   LDA $BF3D,Y       ; The list starts with its byte count.
01:B3BC   8  16   STA $3C           ; Save the count on the side.
01:B3BE   8  16   INY
01:B3BF   8  16   LDA $37
01:B3C1   8  16   BNE $01:B41C      ; Any nonzero side status prevents this batch.
01:B3C3   8  16   JSL $00DA7D       ; Request a type 0 slot. Z is not checked before the next write.
01:B3C7   8  16   INC $0000,X       ; Increment the returned activity byte.
01:B3CA   8  16   LDA #$03
01:B3CC   8  16   STA $000A,X       ; Set field ID three.
01:B3CF   8  16   LDA $7F8202
01:B3D3   8  16   STA $0018,X       ; Copy the common selector byte.
01:B3D6   8  16   LDA $BF3D,Y
01:B3D9   8  16   STA $000B,X       ; Store the segment subtype.
01:B3DC   8  16   INY
01:B3DD   8  16   LDA $BF3D,Y
01:B3E0   8  16   ORA $7F8302
01:B3E4   8  16   STA $0011,X       ; Merge the layout flags into the field flags.
01:B3E7   8  16   INY
01:B3E8   8  16   REP #$21
01:B3EA  16  16   LDA $BF3D,Y
01:B3ED  16  16   ADC $05
01:B3EF  16  16   STA $0005,X       ; Add signed layout X to the side X.
01:B3F2  16  16   INY
01:B3F3  16  16   INY
01:B3F4  16  16   LDA $BF3D,Y
01:B3F7  16  16   CLC
01:B3F8  16  16   ADC $08
01:B3FA  16  16   STA $0008,X       ; Add signed layout Y to the side Y.
01:B3FD  16  16   INY
01:B3FE  16  16   INY
01:B3FF  16  16   TDC
01:B400  16  16   STA $001E,X       ; Copy D as the direct side link.
01:B403  16  16   LDA $33
01:B405  16  16   STA $0029,X       ; Copy the side backlink as a distinct body link.
01:B408  16  16   JSR $B41D         ; Align X to the grid before the field gets its half-tile shift.
01:B40B  16  16   LDA $1A
01:B40D  16  16   STA $001A,X       ; Copy side horizontal velocity.
01:B410  16  16   LDA #$0001
01:B413  16  16   STA $001C,X       ; Set a word to one. Its low byte enables later terrain refresh.
01:B416  16  16   SEP #$20
01:B418   8  16   DEC $3C           ; Spend a segment.
01:B41A   8  16   BNE $01:B3C3      ; Continue with the next six-byte record.
01:B41C   8  16   RTS
```

### 01:B41D

Align a nonzero side to the preceding grid boundary.

```asm
; Source    M   X   Instruction       Interpretation
01:B41D  16  16   PHP               ; Preserve the word widths.
01:B41E  16  16   REP #$20
01:B420  16  16   LDA $0B
01:B422  16  16   AND #$00FF
01:B425  16  16   BEQ $01:B432      ; Side zero takes the other rounding rule.
01:B427  16  16   LDA $0005,X
01:B42A  16  16   AND #$FFF0
01:B42D  16  16   STA $0005,X       ; Clear the low four X bits.
01:B430  16  16   PLP
```

### 01:B431

Return from downward rounding.

```asm
; Source    M   X   Instruction       Interpretation
01:B431  16  16   RTS               ; Return after restoring flags.
```

### 01:B432

Align side zero to the next grid boundary.

```asm
; Source    M   X   Instruction       Interpretation
01:B432  16  16   LDA $0005,X
01:B435  16  16   AND #$000F
01:B438  16  16   BEQ $01:B447      ; Leave exact multiples of sixteen unchanged.
01:B43A  16  16   LDA $0005,X
01:B43D  16  16   CLC
01:B43E  16  16   ADC #$0010        ; Add sixteen before masking.
01:B441  16  16   AND #$FFF0
01:B444  16  16   STA $0005,X       ; Store the rounded integer coordinate.
01:B447  16  16   PLP
```

### 01:B448

Return from upward rounding.

```asm
; Source    M   X   Instruction       Interpretation
01:B448  16  16   RTS               ; Both widths were restored by PLP.
```

### 00:DA7D

Search the item pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8  16   REP #$30          ; Widen both registers.
00:DA7F  16  16   LDX #$1518        ; Start at the same address as the item scan.
00:DA82  16  16   LDA $0000,X       ; Test activity and phase as a word.
00:DA85  16  16   BEQ $00:DAFF      ; Return the candidate with Z set on success.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Advance by $30.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818
00:DA90  16  16   BCC $00:DA82      ; Stop before $1818.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; Exhaustion returns one with Z clear and X at the exclusive end.
00:DA96   8  16   RTL
```

### 00:DAFF

Return the chosen candidate.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z but leave X and Y wide.
00:DB01   8  16   RTL
```

### 01:D696

Run the field phase before testing release.

```asm
; Source    M   X   Instruction       Interpretation
01:D696   8   8   LDX $01
01:D698   8   8   JSR ($D6A8,X)     ; Two words in program bank $01 select setup or continued processing.
01:D69B   8   8   LDA $1F5D         ; The first scan after the exit gate performs all six Intro field updates, then each retires here before the first $01:B082 reset command.
01:D69E   8   8   BNE $01:D6A4      ; Nonzero shared release goes straight to clearing after the state returns.
01:D6A0   8   8   JML $00D834       ; Otherwise refresh range and queue information.
```

### 01:D6A4

Retire the field.

```asm
; Source    M   X   Instruction       Interpretation
01:D6A4   8   8   JML $00DB5C       ; Clear the slot using the common actor service.
```

### 01:D6AC

Initialize a segment, offset its anchor and publish terrain coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:D6AC   8   8   STZ $28           ; Clear the high byte reused for the signed offset.
01:D6AE   8   8   LDA $0B
01:D6B0   8   8   ASL A
01:D6B1   8   8   TAY
01:D6B2   8   8   LDA $E286,Y       ; Use twice the variant for a pair of selectors. The five arrivals use all 21 subtypes in ranges 0 through 13 and 16 through 22. The twenty-first record class appears on the right in variant four. Types 14 and 15 have no entry in the ten field lists.
01:D6B5   8   8   STA $16           ; Save the first selector.
01:D6B7   8   8   LDX $E287,Y       ; Select the secondary index.
01:D6BA   8   8   LDA $7F8200,X
01:D6BE   8   8   STA $18           ; Save its first lookup byte.
01:D6C0   8   8   LDA $11
01:D6C2   8   8   AND #$C0          ; Preserve the two high flags before merging the other lookup.
01:D6C4   8   8   ORA $7F8300,X
01:D6C8   8   8   STA $11           ; Write combined flags.
01:D6CA   8   8   STX $10           ; Save the secondary selector.
01:D6CC   8   8   REP #$20
01:D6CE  16   8   LDA $0B
01:D6D0  16   8   ASL A
01:D6D1  16   8   TAX               ; The byte index limits the shifted word to the low eight bits.
01:D6D2  16   8   LDA $E2E2,X       ; Read a two-byte contact descriptor address.
01:D6D5  16   8   STA $20           ; Store the bank-relative address.
01:D6D7  16   8   SEP #$20
01:D6D9   8   8   LDA #$06
01:D6DB   8   8   STA $12           ; Use processing class six.
01:D6DD   8   8   LDX $0B
01:D6DF   8   8   LDA $E31F,X       ; Look up the script selector by field subtype.
01:D6E2   8   8   JSL $08C690       ; Set the script.
01:D6E6   8   8   LDA #$02
01:D6E8   8   8   STA $01           ; Choose continuing phase two.
01:D6EA   8   8   REP #$20
01:D6EC  16   8   LDA #$0008
01:D6EF  16   8   BIT $10           ; Word BIT reads facing from bit six of the high byte at +$11.
01:D6F1  16   8   BVC $01:D6F6      ; Keep +8 when clear, otherwise choose -8.
01:D6F3  16   8   LDA #$FFF8
01:D6F6  16   8   STA $27           ; Save the signed half-tile shift.
01:D6F8  16   8   CLC
01:D6F9  16   8   ADC $05
01:D6FB  16   8   STA $05           ; Shift the integer X. Variant 3 gives the second left field an initial X of 592, shifted to 584. Its counterpart on the right starts at 688 and shifts to 696.
01:D6FD  16   8   STA $002C         ; Pass the shifted X through absolute scratch.
01:D700  16   8   LDA $0B
01:D702  16   8   ASL A
01:D703  16   8   TAX
01:D704  16   8   LDA $08
01:D706  16   8   SEC
01:D707  16   8   SBC $E2B4,X       ; Subtract the subtype anchor from integer Y.
01:D70A  16   8   STA $002E         ; Pass adjusted Y through absolute scratch.
01:D70D  16   8   SEP #$20
01:D70F   8   8   LDX $0B
01:D711   8   8   LDA $E336,X       ; Get the terrain command selector.
01:D714   8   8   JSL $2AA811       ; Apply the command, then fall directly into the active state.
```

### 01:D718

Check teardown proximity before ordinary validation.

```asm
; Source    M   X   Instruction       Interpretation
01:D718   8   8   REP #$30
01:D71A  16  16   LDX $1E           ; Read the side address with word indexes.
01:D71C  16  16   LDA $0038,X
01:D71F  16  16   AND #$00FF        ; Mask off the adjacent high byte.
01:D722  16  16   BEQ $01:D746      ; A zero teardown byte selects normal checks.
01:D724  16  16   SEC
01:D725  16  16   LDA $003D,X
01:D728  16  16   SBC $05           ; Compute side target minus current X before the half-tile adjustment.
01:D72A  16  16   BPL $01:D730      ; Retain nonnegative differences.
01:D72C  16  16   EOR #$FFFF
01:D72F  16  16   INC A             ; Finish word negation for a negative difference.
01:D730  16  16   CMP #$0018
01:D733  16  16   BPL $01:D746      ; At a distance of 24 or greater follow normal checks.
01:D735  16  16   SEP #$20
01:D737   8  16   LDA #$7F
01:D739   8  16   AND $0037,X
01:D73C   8  16   STA $0037,X       ; Near target clear the side high bit while retaining its low flags.
01:D73F   8  16   LDA #$FF
01:D741   8  16   STA $0038,X       ; Set its teardown byte to $FF. The visit-299 interruption reaches this write on 300. The following side increment wraps the byte to zero and can advance dismantling immediately. In the visit-298 damage test this near-target path shortens the side delay. The field scan still runs after both devices burst.
01:D744   8  16   BRA $01:D780      ; Enter active handling without repeating the body and side ID checks.
```

### 01:D746

Require an active body.

```asm
; Source    M   X   Instruction       Interpretation
01:D746  16  16   SEP #$20
01:D748   8  16   LDX $29           ; Load the independent body pointer.
01:D74A   8  16   LDA $0000,X
01:D74D   8  16   BNE $01:D752      ; An active byte leads to the ID test.
01:D74F   8  16   JMP $D7EC         ; Inactive bodies use the stationary notification path.
```

### 01:D752

Validate the body ID.

```asm
; Source    M   X   Instruction       Interpretation
01:D752   8  16   LDA $000A,X
01:D755   8  16   CMP #$04
01:D757   8  16   BEQ $01:D75C      ; Require $04.
01:D759   8  16   JMP $D7EC         ; Other IDs select the fallback.
```

### 01:D75C

Validate the side ID.

```asm
; Source    M   X   Instruction       Interpretation
01:D75C   8  16   LDX $1E           ; Switch X to the side pointer.
01:D75E   8  16   LDA $000A,X
01:D761   8  16   CMP #$06
01:D763   8  16   BEQ $01:D768      ; Require $06.
01:D765   8  16   JMP $D7EC         ; Other IDs use the fallback.
```

### 01:D768

Check the side status.

```asm
; Source    M   X   Instruction       Interpretation
01:D768   8  16   LDA $0037,X
01:D76B   8  16   AND #$7F          ; Test all seven low bits.
01:D76D   8  16   BEQ $01:D772      ; Zero permits the next gate.
01:D76F   8  16   JMP $D7EC         ; Any set low bit suppresses ordinary movement.
```

### 01:D772

Gate movement, update contact, step and test the endpoint.

```asm
; Source    M   X   Instruction       Interpretation
01:D772   8  16   LDA $0037,X
01:D775   8  16   AND #$80
01:D777   8  16   BNE $01:D780      ; Side bit seven allows active handling.
01:D779   8  16   LDA $0038,X
01:D77C   8  16   BMI $01:D780      ; A negative teardown byte also permits it.
01:D77E   8  16   BNE $01:D7EC      ; A positive nonzero teardown value selects the fallback.
01:D780   8  16   SEP #$30          ; Restore byte widths.
01:D782   8   8   LDA $0E
01:D784   8   8   BEQ $01:D796      ; Skip contact while the range byte is zero.
01:D786   8   8   JSL $01D822       ; Resolve player penetration before motion. At distance 17 the displacement is zero. The first pass still writes the inward horizontal bit on either field.
01:D78A   8   8   JSL $08D651       ; Run the shared second contact pass. With the standing descriptor at Y=551, distances 12 and 17 on the inside produce $C2 or $81 in $0A04 after both passes. Distance 18 misses.
01:D78E   8   8   LDA $2C
01:D790   8   8   BEQ $01:D796      ; Skip the extra helper for a zero contact latch.
01:D792   8   8   JSL $08CD2E       ; Invoke the additional contact service. The $08:CD2E service adds the integer differences from slot +$22 and +$24 to the player. The active scan just copied both at $00:CFF5 and $00:CFF9. At this point the field has yet to advance.
01:D796   8   8   REP #$10
01:D798   8  16   LDX $1E
01:D79A   8  16   LDA $0037,X
01:D79D   8  16   AND #$01          ; Check stop bit zero on the side.
01:D79F   8  16   SEP #$10
01:D7A1   8   8   BNE $01:D7A7      ; If set skip horizontal integration.
01:D7A3   8   8   JSL $00D9E3       ; Add horizontal velocity to the 24-bit position.
01:D7A7   8   8   JSL $08C673       ; Advance the script independently of the movement gate.
01:D7AB   8   8   LDA $05
01:D7AD   8   8   AND #$0F
01:D7AF   8   8   CMP #$08
01:D7B1   8   8   BNE $01:D7C7      ; Refresh terrain only at X congruent to eight modulo sixteen.
01:D7B3   8   8   LDA $1C
01:D7B5   8   8   BEQ $01:D7C7      ; A zero command-enable byte also skips refresh.
01:D7B7   8   8   REP #$10
01:D7B9   8  16   LDX $1E
01:D7BB   8  16   LDA $0037,X
01:D7BE   8  16   SEP #$10
01:D7C0   8   8   AND #$01
01:D7C2   8   8   BNE $01:D7C7      ; Skip if the side now reports stopped.
01:D7C4   8   8   JSR $D8EA         ; Recompute the terrain request at the new X. The low nibble must be eight and the side low stop flag must still be zero. On the first active visit setup and the fractional move can both write terrain.
01:D7C7   8   8   REP #$30
01:D7C9  16  16   LDX $1E
01:D7CB  16  16   LDA $003D,X
01:D7CE  16  16   CLC
01:D7CF  16  16   ADC $27           ; Add the signed half-tile adjustment to the side target.
01:D7D1  16  16   CMP $05
01:D7D3  16  16   BEQ $01:D7D8      ; Stop only on exact integer equality. No crossing test appears here.
01:D7D5  16  16   SEP #$30
01:D7D7   8   8   RTS
```

### 01:D7D8

Acknowledge endpoint arrival.

```asm
; Source    M   X   Instruction       Interpretation
01:D7D8  16  16   SEP #$20
01:D7DA   8  16   LDX $1E
01:D7DC   8  16   LDA #$01
01:D7DE   8  16   ORA $0037,X
01:D7E1   8  16   STA $0037,X       ; Set side bit zero. At variant 3 the second left record in $1548 reaches X=632 on visit 345. The next left record still holds 631.5 because it sees the first record's signal in the same scan.
01:D7E4   8  16   SEP #$10
01:D7E6   8   8   STZ $1A           ; Zero both bytes of field horizontal velocity.
01:D7E8   8   8   STZ $1B
01:D7EA   8   8   BRA $01:D7FA      ; Join the shared notification without a second contact pass.
```

### 01:D7EC

Fallback contact for an invalid or stopping link.

```asm
; Source    M   X   Instruction       Interpretation
01:D7EC   8  16   SEP #$30
01:D7EE   8   8   LDA $0E
01:D7F0   8   8   BEQ $01:D7FA      ; Skip overlap handling outside range.
01:D7F2   8   8   JSL $01D822       ; Perform the same initial player adjustment.
01:D7F6   8   8   JSL $08D651       ; Run the shared second contact pass.
```

### 01:D7FA

Notify linked records.

```asm
; Source    M   X   Instruction       Interpretation
01:D7FA   8   8   SEP #$20
01:D7FC   8   8   REP #$10
01:D7FE   8  16   LDX $1E
01:D800   8  16   LDA $000A,X
01:D803   8  16   CMP #$06
01:D805   8  16   BNE $01:D80F      ; Only side ID six gets the high-bit notification.
01:D807   8  16   LDA #$80
01:D809   8  16   ORA $0037,X
01:D80C   8  16   STA $0037,X       ; Set bit seven without erasing the stop flag.
01:D80F   8  16   LDX $29           ; Read the saved body address even after a rejected body check.
01:D811   8  16   LDA $11
01:D813   8  16   AND #$40
01:D815   8  16   BNE $01:D819      ; If facing bit six is set use $40, otherwise substitute $80.
01:D817   8  16   LDA #$80
01:D819   8  16   ORA $001E,X
01:D81C   8  16   STA $001E,X       ; OR the directional bit into body +$1E. The right field in $1638 reaches 648.5 on 344, setting $80. The body clears the unmatched side low flag. Left and right renew the full $C0 request from 345 through 384.
01:D81F   8  16   SEP #$10          ; Restore byte indexes.
01:D821   8   8   RTS
```

### 01:D8EA

Reissue the terrain command after a grid step.

```asm
; Source    M   X   Instruction       Interpretation
01:D8EA   8   8   PHP
01:D8EB   8   8   REP #$20
01:D8ED  16   8   SEP #$10
01:D8EF  16   8   LDA $05
01:D8F1  16   8   STA $002C         ; Publish the new integer X.
01:D8F4  16   8   LDA $0B
01:D8F6  16   8   ASL A
01:D8F7  16   8   TAX
01:D8F8  16   8   LDA $08
01:D8FA  16   8   SEC
01:D8FB  16   8   SBC $E2B4,X       ; Use the same subtype anchor distance as setup.
01:D8FE  16   8   STA $002E         ; Publish adjusted Y.
01:D901  16   8   SEP #$20
01:D903   8   8   LDX $0B
01:D905   8   8   LDA $E336,X       ; Read the same command selector.
01:D908   8   8   JSL $2AA811       ; Dispatch using that selector.
01:D90C   8   8   PLP               ; Restore the caller widths.
```

### 01:D90D

Finish the terrain refresh.

```asm
; Source    M   X   Instruction       Interpretation
01:D90D   8   8   RTS               ; Return to the endpoint comparison.
```

### 01:D822

Check live player overlap.

```asm
; Source    M   X   Instruction       Interpretation
01:D822   8   8   PHP               ; Save caller status.
01:D823   8   8   SEP #$20
01:D825   8   8   REP #$10
01:D827   8  16   LDA $09FF
01:D82A   8  16   AND #$7F
01:D82C   8  16   BEQ $01:D837      ; Zero masked player HP bypasses correction.
01:D82E   8  16   LDX #$09D8        ; Use the player base as the candidate.
01:D831   8  16   JSL $08D865       ; Get signed and absolute contact depths from the descriptor service.
01:D835   8  16   BCS $01:D839      ; Proceed only if the helper sets carry.
01:D837   8  16   PLP               ; Restore caller flags on rejection.
```

### 01:D838

No local penetration correction.

```asm
; Source    M   X   Instruction       Interpretation
01:D838   8   8   RTL               ; Return after PLP.
```

### 01:D839

Permit vertical separation only with deep horizontal overlap.

```asm
; Source    M   X   Instruction       Interpretation
01:D839   8  16   REP #$20
01:D83B  16  16   LDA $0004
01:D83E  16  16   CMP #$0008
01:D841  16  16   BCC $01:D87D      ; Horizontal depth below eight jumps to the edge calculation.
01:D843  16  16   LDX #$0008        ; Default vertical mask is eight.
01:D846  16  16   LDY $0002
01:D849  16  16   BPL $01:D865      ; Nonnegative signed Y chooses the alternate formula.
01:D84B  16  16   LDA #$0001
01:D84E  16  16   TSB $2C           ; Set the field contact latch. With the player centered at the left field in archived frame 2067, $2C receives bit zero. The carry call sees the same X=6460 and Y=551 on both sides of its subtraction.
01:D850  16  16   LDX #$0004        ; Choose mask four.
01:D853  16  16   LDA $0006
01:D856  16  16   CMP #$0006
01:D859  16  16   BCC $01:D85E      ; Cap the absolute Y depth at five.
01:D85B  16  16   LDA #$0005
01:D85E  16  16   DEC A             ; Subtract one and negate, yielding one minus the capped depth.
01:D85F  16  16   EOR #$FFFF
01:D862  16  16   INC A
01:D863  16  16   BRA $01:D872      ; Join the player adjustment.
```

### 01:D865

Apply vertical separation then compute the edge difference as a byte.

```asm
; Source    M   X   Instruction       Interpretation
01:D865  16  16   REP #$20
01:D867  16  16   LDA $0006
01:D86A  16  16   CMP #$0006
01:D86D  16  16   BCC $01:D872      ; Use positive depth below six, otherwise substitute zero.
01:D86F  16  16   LDA #$0000
01:D872  16  16   CLC
01:D873  16  16   ADC $09E0
01:D876  16  16   STA $09E0         ; Update the integer player Y before the edge check.
01:D879  16  16   TXA
01:D87A  16  16   TSB $0A04         ; Merge the vertical mask. Mask four or eight is ORed into a word. Both accumulator and index registers are 16 bits.
01:D87D  16  16   REP #$30
01:D87F  16  16   LDA $08
01:D881  16  16   LDX #$09D8
01:D884  16  16   SEC
01:D885  16  16   SBC $0008,X       ; Subtract adjusted player Y from the field Y.
01:D888  16  16   SEP #$20
01:D88A   8  16   STA $000A         ; Keep only the low byte in scratch.
01:D88D   8  16   LDY $0020,X       ; Read the player descriptor.
01:D890   8  16   LDA $0001,Y
01:D893   8  16   CLC
01:D894   8  16   ADC $0003,Y
01:D897   8  16   STA $000C         ; Save center offset plus vertical radius.
01:D89A   8  16   LDY $20           ; Read the field descriptor.
01:D89C   8  16   LDA $0001,Y
01:D89F   8  16   EOR #$FF
01:D8A1   8  16   INC A
01:D8A2   8  16   CLC
01:D8A3   8  16   ADC $0003,Y       ; Add its vertical radius to the negated offset.
01:D8A6   8  16   ADC $000C         ; Include player extent and any incoming carry.
01:D8A9   8  16   SEC
01:D8AA   8  16   SBC $000A         ; Subtract the byte distance.
01:D8AD   8  16   BPL $01:D8B2      ; Only negative byte results require negation.
01:D8AF   8  16   EOR #$FF
01:D8B1   8  16   INC A
01:D8B2   8  16   CMP #$05
01:D8B4   8  16   BCC $01:D8E6      ; Absolute edge difference below five skips horizontal correction.
01:D8B6   8  16   REP #$20
01:D8B8  16  16   BIT $10
01:D8BA  16  16   BVC $01:D8BF      ; Clear direction bit keeps X at $09D8 unless replaced later.
01:D8BC  16  16   LDX #$0002        ; Set horizontal mask two when the bit is set.
01:D8BF  16  16   LDA $0004
01:D8C2  16  16   CMP #$0006
01:D8C5  16  16   BCC $01:D8CA      ; Depth six or more becomes five.
01:D8C7  16  16   LDA #$0005
01:D8CA  16  16   DEC A             ; Subtract one from the capped depth.
01:D8CB  16  16   LDY $0000
01:D8CE  16  16   BPL $01:D8DB      ; A nonnegative signed X keeps the positive displacement.
01:D8D0  16  16   BIT $10
01:D8D2  16  16   BVS $01:D8D7      ; Facing bit set keeps mask two.
01:D8D4  16  16   LDX #$0001        ; Otherwise choose one on this negative branch.
01:D8D7  16  16   EOR #$FFFF
01:D8DA  16  16   INC A
01:D8DB  16  16   CLC
01:D8DC  16  16   ADC $09DD
01:D8DF  16  16   STA $09DD         ; Apply signed horizontal separation to the player.
01:D8E2  16  16   TXA
01:D8E3  16  16   TSB $0A04         ; OR the current X register value into the player contact word. On the outward side of the right field, archived frames 2070 and 2072 show low bytes $DC and $D8. With zero prior contact the instruction writes $09DC or $09D8 as a word, retaining any merged vertical mask.
01:D8E6  16  16   SEP #$30
01:D8E8   8   8   PLP               ; Restore caller status.
```

### 01:D8E9

Return from contact correction.

```asm
; Source    M   X   Instruction       Interpretation
01:D8E9   8   8   RTL               ; Resume the caller with its prior byte widths.
```

## Sources

- `tools/parity/native_notes/x2-actor-slidame.json`
- `docs/enemies/native/review/X2-Slidame.md`
- `docs/parity/native-code/x2/x2-intro-door.md`
- `XSharp.Enemies.X2/Enemies/Functional/Slidame.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SlidameSideDevice.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SlidameFieldContact.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SlidameTerrain.cs`
- `XSharp.Tests/SlidameFieldContactTests.cs`
- `EnemyExtractor/RomImage.cs`
- `tools/parity/test_x2_slidame_exit.py`
- `tools/parity/native_slidame_exit.py`
- `docs/enemies/native/slidame-encounter-source.json`
- `XSharp.Tests/SlidameExitMapsTests.cs`
- `MegaEDXCore/MegaEDX/Mmx2SlidameExitMaps.cs`
- `tools/parity/test_x2_slidame_pressure.py`
- `tools/parity/test_x2_slidame_defeat.py`
- `tools/parity/native_slidame_defeat.py`
- `tools/parity/test_x2_slidame_contact.py`
- `XSharp.Tests/Fixtures/X2/slidame-field-contact.csv`
- `tools/bizhawk/MMX2_Slidame_Capture.lua`
- `tools/parity/test_x2_slidame_kick.py`
- `tools/parity/native_slidame_kick.py`
- `XSharp/Engine/Entities/PlayerSolidContacts.cs`
- `XSharp/Engine/Entities/Player.cs`

## Open questions

- test_x2_slidame_exit.py runs the X2 USA foreground at all five markers with the field scan before the enemy and small scans. Visit zero is body admission. The tests observe the effective addresses of both selector bytes, the contact pointer, the animation index, the Y offset and the map selector for all 45 admissions. Values for 14 and 15 remain outside these observations.
- Each regular case changes camera X to marker X minus 385 on arrival plus 215. The 459, 456, 524, 376 and 544 active map writes leave 244, 248, 288, 208 and 304 edited cells. The Intro digest matches the existing emulator fixture. All five ordered resets match the archived static program hashes. Each cell write reaches $2A:A8C4, including repeated cells. Stage 09 subtype 3 carries 40 paired closure requests. The other four placements carry eight each.
- The test reuses the Intro prefix just before visits 221, 299, 313, 314 and 315. In every case the same 16 reset groups run, beginning one update after $01:B020. The visit-315 camera change defers that gate to 316. The first two gates match the archived logic ticks 16 and 94 and paired device bursts at offsets 27 and 5. The next two gates produce bursts one update later. The last produces none.
- native_slidame_exit.py compares these ten cases at matched clocks. It finds equal body and device positions, field counts, two request counts and cumulative map edits on 1,049 visits. The test host uses the original coordinates with mock terrain stops and installed map IDs. This does not check contact, pixel output, dispatch order outside the fixture or map write order within a single managed visit. $1F5D is interpreted only inside this encounter.
- test_x2_slidame_pressure.py checks exhausted field slots separately. With only five slots the last constructor receives X=$1818 and writes the first small record and part of the next. The managed ReleaseFields checks capacity. No stage capture establishes a natural occurrence.
- The separate lethal overlap at Intro visit 298 uses logic tick 93. Both side devices emit trail requests on offsets one and two, then burst on offset three. Two more map columns change in the later field scans. Six field X positions stop changing on offset ten and stay at the archived raw coordinates through offset twelve. test_x2_slidame_defeat.py checks the hit and each relative boundary against damagedFieldObservation.near. This control uses a prepared projectile, distinct from camera exit at 299.
- test_x2_slidame_contact.py matches the 32 standing-player samples of slidame-field-contact.csv on 32 consecutive field visits starting at 181, using the actual Intro launch. The CSV frame labels include gaps. At $01:D822 for the recorded slot, supply that row's player position and standing descriptor $06:A153, with fresh contact flags. Capture the two integer coordinates, low contact byte, four scratch words and descriptor at $01:D837 or $01:D8E8. All 256 values and the 32 pairs of field coordinates agree. Player subpixels 205 and 113 stay intact. The selected post-contact carry calls see zero integer deltas. Fields in other branches and custom initial slots may differ.
- The next update can use the adjusted overlap as a wall-kick surface. test_x2_slidame_kick.py runs two whole $00:CE73 visits after each placement. At the 196 and 232 contacts the next Jump requires this high-bit publication. At 181 and 213 terrain alone suffices. See x2-service-08d651 for the player latch and managed comparison.
- The two right-field observations with a retained $09D8 address include a high byte $09 at $0A05 in the CPU test. Only the low byte was captured by the original script. SlidameFieldContact.Resolve returns no horizontal direction in this case. The lower two bits agree. The use of the neighboring high byte needs a separate player trace.
