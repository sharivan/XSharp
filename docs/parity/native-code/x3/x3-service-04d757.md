# X3 — Saved-contact reconstruction and stationary impact allocation

The X3 USA receiver path computes each integer contact coordinate separately, then latches the pair in the weapon. Three weapon exits call $04:D757. A free $20-byte effect record receives status one, type $09, subtype $01, the two saved coordinates and the weapon direct-page base. Exhaustion writes nothing to the pool and PLP restores the caller flags on either path. The effect stays stationary because its subtype skips motion. In the gated scheduler a positive status prevents even first-time initialization. Bank $00 addresses use the same LoROM bytes as their $80 mirrors, matching the earlier buster review. The $04:D757 entry is called directly in ROM. The low-RAM slot bases are data addresses.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Receiver direct page | +$20 | 2 | Box offset in the active data bank. X holds it during reconstruction. The existing X3 buster review identifies bank $06 for the normal weapon path. | `04:D790` |
| Receiver direct page | +$11 | 1 | Bit $40 mirrors the horizontal byte offset. The Y reconstruction reads the raw signed vertical offset. | `04:D7AA`, `04:D7DB` |
| Receiver box indexed by X | +$00 | 4 | Signed X and Y center offsets, then unsigned X and Y half-extents in integer pixels. | `04:D7A7`, `04:D82D`, `04:D7C5`, `04:D842` |
| Weapon box indexed by Y | +$02 | 2 | Unsigned horizontal and vertical half-extents. Each axis separately decides whether to use the saved weapon origin. | `04:D794`, `04:D81A` |
| Low RAM | $0000 | 4 | Signed X and Y overlap words on entry to reconstruction. Each sign selects an edge and each result replaces the same word with an integer contact coordinate. | `04:D7A2`, `04:D828`, `04:D7D3`, `04:D806`, `04:D850`, `04:D87A`, `04:CFCF`, `04:CFD5` |
| Low RAM | $0004 | 4 | Unsigned inclusive X and Y overlap words. The low byte determines fallback. Otherwise the entire word is shifted right once. | `04:D797`, `04:D79C`, `04:D79F`, `04:D81D`, `04:D822`, `04:D825` |
| Low RAM | $0010 | 2 | Temporary weapon slot base while X and Y hold box offsets. | `04:D788`, `04:D80E`, `04:D881` |
| Weapon slot | +$33 | 2 | Saved integer X written with the slot in X and read later with that slot in D. | `04:CFD2`, `04:D771` |
| Weapon slot | +$35 | 2 | Saved integer Y. The producer does not resample the current origin. | `04:CFD8`, `04:D776` |
| Weapon slot | +$30 | 1 | Contact inhibitor. Normal buster increments it while the two shield request paths assign eight. | `01:8966`, `01:A86F`, `01:BD1F` |
| Effect pool | $1818 | 1280 | Forty records of $20 bytes each in low RAM. The last starts at $1CF8 and $1D18 is exclusive. | `02:D85B`, `02:D865`, `02:D869`, `00:DB09`, `00:DB21`, `00:DB24` |
| Effect slot | +$00 | 2 | Status and routine bytes. The allocator needs both zero. Creation sets status one and the first normal dispatch increments the routine. | `02:D85E`, `04:D762`, `00:DB0F`, `00:DB38`, `01:F4E2`, `02:D92A` |
| Effect slot | +$05 | 2 | Contact X copied as a word without writing the fractional byte at +$04. | `04:D773` |
| Effect slot | +$08 | 2 | Contact Y copied as a word without writing the fractional byte at +$07. | `04:D778` |
| Effect slot | +$0A | 1 | ID $09 selects the tenth program-bank word in the effect table. | `04:D767`, `00:DB17`, `00:DB19` |
| Effect slot | +$0B | 1 | Low seven bits select a script. Bit 7 enables the velocity path. The contact producer writes $01. | `04:D76C`, `01:F4FB`, `01:F4FD`, `01:F503`, `01:F52C` |
| Effect slot | +$0E | 1 | Visibility state. The alternate scheduler can refresh it for a positive-status record without advancing its script. | `00:DB15`, `00:DB47`, `00:DB49`, `02:D92E` |
| Effect slot | +$0F | 1 | Bit 7 marks the terminal script step for the stationary effect. | `01:F530`, `01:F532` |
| Effect slot | +$13 | 1 | Remaining script delay. The terminal stationary record is freed when this equals one. | `01:F534`, `01:F536`, `01:F538` |
| Effect slot | +$1A | 2 | The saved weapon direct-page address written by TDC and STA. Subtype $01 does not integrate it. Moving subtypes replace it with a signed horizontal velocity in 1/256 pixel per update. | `04:D77B`, `04:D77C`, `01:F505`, `01:F51F`, `01:F54E`, `01:F560` |
| Low RAM | $1F29 | 1 | Zero chooses the normal effect pass. A nonzero value selects the sign-gated pass at this call site. | `00:DA16`, `00:DA19` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F836` | `72 A6 01` | encoded | `01:A672` | `00:F835` | Weapon wrapper for the ordinary Frost Shield. |
| `01:A67F` | `69 A8` | `01` | `01:A869` | `01:A674` | Routine $08 requests the saved-contact effect for the ordinary shield. |
| `00:F863` | `C8 BA 01` | encoded | `01:BAC8` | `00:F862` | Weapon wrapper for the charged Frost Shield. |
| `01:BAD5` | `19 BD` | `01` | `01:BD19` | `01:BACA` | Routine $08 requests the saved-contact effect for the charged shield. |
| `01:BAD1` | `19 BD` | `01` | `01:BD19` | `01:BACA` | Charged routine $04 aliases the same request entry as routine $08. |
| `00:F7C2` | `35 F8` | `00` | `00:F835` | `00:DC03` | Weapon $0D selects the ordinary shield wrapper at $F7A8 plus twice the ID. |
| `00:F7D4` | `62 F8` | `00` | `00:F862` | `00:DC03` | Weapon $16 selects the charged shield wrapper at $F7A8 plus twice the ID. |
| `00:F539` | `DC F5` | `00` | `00:F5DC` | `00:DB1B` | Effect $09 indexes the two-byte entry at $F527 + $12. The gated dispatch at $00:DB42 uses the same table. |
| `04:CFC9` | `81 D7 04` | encoded | `04:D781` | `04:CFC8` | Calculate the contact point before latching it. |
| `04:D785` | `5C CC 04` | encoded | `04:CC5C` | `04:D784` | Recompute signed and unsigned inclusive overlap for both axes. |
| `00:DBAC` | `EF DB` | `00` | `00:DBEF` | `00:DBAB` | Call the active weapon dispatcher with the slot in D. |
| `01:8969` | `57 D7 04` | encoded | `04:D757` | `01:8968` | Request the effect after a normal shot contact. |
| `01:A86A` | `57 D7 04` | encoded | `04:D757` | `01:A869` | Request an ordinary Frost Shield impact. |
| `01:BD1A` | `57 D7 04` | encoded | `04:D757` | `01:BD19` | Request a charged Frost Shield impact. |
| `04:D75D` | `59 D8 02` | encoded | `02:D859` | `04:D75C` | Allocate a compact effect slot. |
| `00:DA1C` | `2C DB` | `00` | `00:DB2C` | `00:DA1B` | Select the gated scheduler. |
| `00:DA21` | `07 DB` | `00` | `00:DB07` | `00:DA20` | Select the ordinary scheduler. |
| `00:F5DD` | `DE F4 01` | encoded | `01:F4DE` | `00:F5DC` | Forward effect $09 to its bank-$01 routine. |
| `01:F500` | `67 B9 04` | encoded | `04:B967` | `01:F4FF` | Install the low-seven-bit selector. |
| `01:F529` | `4A B9 04` | encoded | `04:B94A` | `01:F528` | Advance the selected script. |
| `01:F541` | `28 D9 02` | encoded | `02:D928` | `01:F540` | Release a stationary effect on its terminal test. |
| `01:F545` | `36 D6 02` | encoded | `02:D636` | `01:F544` | Refresh visibility without moving the effect. |
| `01:F549` | `8E D7 02` | encoded | `02:D78E` | `01:F548` | Move only subtypes whose high bit is set. |
| `01:F56B` | `28 D9 02` | encoded | `02:D928` | `01:F56A` | Release a moving effect at the velocity threshold. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:CFC7

Save the two contact coordinates to the selected weapon after the receiver has accepted a hit.

```asm
; Source    M   X   Instruction       Interpretation
04:CFC7   8  16   PHX               ; The receiver is still the direct page. Preserve the 16-bit weapon slot base in X.
04:CFC8   8  16   JSL $04D781       ; Recompute contact into low RAM, temporarily using X and Y for box addresses.
04:CFCC   8  16   PLX               ; Restore the weapon base before either indexed store.
04:CFCD   8  16   REP #$20          ; Select word transfers for the integer coordinates.
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X       ; Latch scratch X into the weapon at +$33.
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X       ; Latch scratch Y into the weapon at +$35.
04:CFDB  16  16   SEP #$30          ; Narrow both register classes before pulling the two previously stacked result bytes.
04:CFDD   8   8   PLA
04:CFDE   8   8   BEQ $04:CFE2      ; Skip the explicit overflow set for a zero secondary result.
04:CFE0   8   8   SEP #$40
04:CFE2   8   8   PLA               ; Return the primary result independently of the saved point.
04:CFE3   8   8   RTL
```

### 04:D781

Prepare both box pointers and choose between the weapon origin and the facing edge on X.

```asm
; Source    M   X   Instruction       Interpretation
04:D781   8  16   PHP               ; Preserve the caller status. The indexed caller has 16-bit X and Y.
04:D782   8  16   SEP #$20
04:D784   8  16   JSL $04CC5C       ; Recompute inclusive overlap with the receiver in D and weapon in X. This path assumes a valid overlap and does not test the returned carry.
04:D788   8  16   STX $0010         ; Save the weapon slot base for either origin fallback.
04:D78B   8  16   TXY
04:D78C   8  16   LDX $0020,Y       ; Load the weapon box address from its slot into X, then transfer it to Y.
04:D78F   8  16   TXY
04:D790   8  16   LDX $20           ; X now holds the receiver box offset. Both box offsets are in the existing data bank.
04:D792   8  16   SEP #$20
04:D794   8  16   LDA $0002,Y       ; Read the weapon horizontal half-extent as a byte.
04:D797   8  16   CMP $0004         ; Compare against only the low byte of the unsigned overlap at $0004.
04:D79A   8  16   BCC $04:D80B      ; A strictly smaller half-extent uses the weapon integer X. Equality takes the edge calculation.
04:D79C   8  16   LSR $0005         ; Start a logical right shift of the full overlap word.
04:D79F   8  16   ROR $0004         ; Finish floor division by two, carrying the high byte low bit into bit 7.
04:D7A2   8  16   LDA $0001         ; Read the sign of the separate signed overlap at $0000.
04:D7A5   8  16   BMI $04:D7D8      ; A negative signed overlap selects the receiver left edge.
```

### 04:D7A7

Resolve the receiver X offset for the right edge.

```asm
; Source    M   X   Instruction       Interpretation
04:D7A7   8  16   LDA $0000,X       ; Load the signed byte offset from the receiver box.
04:D7AA   8  16   BIT $11           ; Facing bit $40 controls horizontal mirroring.
04:D7AC   8  16   BVC $04:D7B1      ; A clear bit keeps the original offset.
04:D7AE   8  16   EOR #$FF          ; Complement and increment in eight bits for the mirrored offset.
04:D7B0   8  16   INC A
04:D7B1   8  16   CMP #$00          ; Refresh the sign from the byte before widening A.
04:D7B3   8  16   REP #$20
04:D7B5  16  16   BMI $04:D7BC      ; A negative byte takes the sign-fill path.
04:D7B7  16  16   AND #$00FF        ; Clear the upper byte for a nonnegative offset.
04:D7BA  16  16   BRA $04:D7BF      ; Skip the negative sign fill.
```

### 04:D7BC

Sign-extend a negative right-edge X offset.

```asm
; Source    M   X   Instruction       Interpretation
04:D7BC  16  16   ORA #$FF00        ; Force the upper byte to $FF.
```

### 04:D7BF

Move inward from the right edge of the receiver.

```asm
; Source    M   X   Instruction       Interpretation
04:D7BF  16  16   CLC
04:D7C0  16  16   ADC $05           ; Add the signed horizontal offset to the receiver integer X.
04:D7C2  16  16   STA $0008         ; Preserve the center in scratch.
04:D7C5  16  16   LDA $0002,X
04:D7C8  16  16   AND #$00FF        ; Zero-extend the receiver horizontal half-extent.
04:D7CB  16  16   CLC
04:D7CC  16  16   ADC $0008         ; Add the center to obtain the right edge.
04:D7CF  16  16   SEC
04:D7D0  16  16   SBC $0004         ; Subtract the halved overlap.
04:D7D3  16  16   STA $0000         ; Replace the signed X overlap with the resulting contact X.
04:D7D6  16  16   BRA $04:D818      ; Join the independent Y calculation.
```

### 04:D7D8

Resolve the receiver X offset for the left edge.

```asm
; Source    M   X   Instruction       Interpretation
04:D7D8   8  16   LDA $0000,X       ; Load the signed byte offset from the receiver box.
04:D7DB   8  16   BIT $11           ; Facing bit $40 controls horizontal mirroring.
04:D7DD   8  16   BVC $04:D7E2      ; A clear bit keeps the original offset.
04:D7DF   8  16   EOR #$FF          ; Complement and increment in eight bits for the mirrored offset.
04:D7E1   8  16   INC A
04:D7E2   8  16   CMP #$00          ; Refresh the sign from the byte before widening A.
04:D7E4   8  16   REP #$20
04:D7E6  16  16   BMI $04:D7ED      ; A negative byte takes the sign-fill path.
04:D7E8  16  16   AND #$00FF        ; Clear the upper byte for a nonnegative offset.
04:D7EB  16  16   BRA $04:D7F0      ; Skip the negative sign fill.
```

### 04:D7ED

Sign-extend a negative left-edge X offset.

```asm
; Source    M   X   Instruction       Interpretation
04:D7ED  16  16   ORA #$FF00        ; Force the upper byte to $FF.
```

### 04:D7F0

Move inward from the left edge of the receiver.

```asm
; Source    M   X   Instruction       Interpretation
04:D7F0  16  16   CLC
04:D7F1  16  16   ADC $05           ; Compute the receiver center in integer pixels.
04:D7F3  16  16   PHA               ; Keep the center on the stack while extracting the half-extent.
04:D7F4  16  16   LDA $0002,X
04:D7F7  16  16   AND #$00FF
04:D7FA  16  16   STA $0008         ; Store the unsigned horizontal half-extent.
04:D7FD  16  16   PLA
04:D7FE  16  16   SEC
04:D7FF  16  16   SBC $0008         ; Subtract it from the restored center to reach the left edge.
04:D802  16  16   CLC
04:D803  16  16   ADC $0004         ; Add the halved overlap.
04:D806  16  16   STA $0000         ; Write the computed contact X.
04:D809  16  16   BRA $04:D818      ; Continue with Y.
```

### 04:D80B

Use the original weapon X for a deep overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:D80B   8  16   REP #$20
04:D80D  16  16   PHY               ; Preserve the weapon box pointer for the second axis.
04:D80E  16  16   LDY $0010         ; Recover the weapon slot base from scratch.
04:D811  16  16   LDA $0005,Y       ; Fetch integer origin X directly, without the weapon box offset.
04:D814  16  16   STA $0000         ; Use that origin as contact X.
04:D817  16  16   PLY               ; Restore the box pointer.
```

### 04:D818

Select the vertical fallback or the inward-facing edge independently of X.

```asm
; Source    M   X   Instruction       Interpretation
04:D818  16  16   SEP #$20          ; Restore byte arithmetic after every X path.
04:D81A   8  16   LDA $0003,Y       ; Read the weapon vertical half-extent.
04:D81D   8  16   CMP $0006         ; Only the low byte of the unsigned Y overlap participates in this comparison.
04:D820   8  16   BCC $04:D87F      ; Use the weapon origin if the half-extent is strictly smaller.
04:D822   8  16   LSR $0007         ; Shift the high byte of the unsigned Y overlap.
04:D825   8  16   ROR $0006         ; Rotate the low byte through carry to halve the word.
04:D828   8  16   LDA $0003         ; The high byte of the signed Y overlap gives the side.
04:D82B   8  16   BMI $04:D855      ; A negative value selects the upper edge.
```

### 04:D82D

Read the receiver Y offset for the lower edge.

```asm
; Source    M   X   Instruction       Interpretation
04:D82D   8  16   LDA $0001,X       ; Use the raw signed Y offset. This reconstruction does not test vertical flip bit $80.
04:D830   8  16   REP #$20
04:D832  16  16   BMI $04:D839      ; Widen using the sign of the original byte.
04:D834  16  16   AND #$00FF        ; Clear the upper byte for a nonnegative offset.
04:D837  16  16   BRA $04:D83C      ; Skip the negative sign fill.
```

### 04:D839

Sign-extend a negative Y offset for the lower edge.

```asm
; Source    M   X   Instruction       Interpretation
04:D839  16  16   ORA #$FF00        ; Set the high byte to $FF.
```

### 04:D83C

Compute contact Y from the lower receiver edge.

```asm
; Source    M   X   Instruction       Interpretation
04:D83C  16  16   CLC
04:D83D  16  16   ADC $08           ; Add the signed offset to the receiver integer Y.
04:D83F  16  16   STA $0008         ; Save center Y in the reused scratch word.
04:D842  16  16   LDA $0003,X
04:D845  16  16   AND #$00FF        ; Keep the unsigned vertical half-extent.
04:D848  16  16   CLC
04:D849  16  16   ADC $0008         ; Reach the lower edge.
04:D84C  16  16   SEC
04:D84D  16  16   SBC $0006         ; Subtract the halved Y overlap.
04:D850  16  16   STA $0002         ; Write the output Y over the signed overlap.
04:D853  16  16   BRA $04:D88A      ; Join the common status restore.
```

### 04:D855

Read the receiver Y offset for the upper edge.

```asm
; Source    M   X   Instruction       Interpretation
04:D855   8  16   LDA $0001,X       ; Use the raw signed Y offset. This reconstruction does not test vertical flip bit $80.
04:D858   8  16   REP #$20
04:D85A  16  16   BMI $04:D861      ; Widen using the sign of the original byte.
04:D85C  16  16   AND #$00FF        ; Clear the upper byte for a nonnegative offset.
04:D85F  16  16   BRA $04:D864      ; Skip the negative sign fill.
```

### 04:D861

Sign-extend a negative Y offset for the upper edge.

```asm
; Source    M   X   Instruction       Interpretation
04:D861  16  16   ORA #$FF00        ; Set the high byte to $FF.
```

### 04:D864

Compute contact Y from the upper receiver edge.

```asm
; Source    M   X   Instruction       Interpretation
04:D864  16  16   CLC
04:D865  16  16   ADC $08           ; Add the signed offset to the integer origin.
04:D867  16  16   PHA               ; Save center Y on the stack.
04:D868  16  16   LDA $0003,X
04:D86B  16  16   AND #$00FF
04:D86E  16  16   STA $0008         ; Stage the unsigned vertical half-extent.
04:D871  16  16   PLA
04:D872  16  16   SEC
04:D873  16  16   SBC $0008         ; Subtract it from the restored center.
04:D876  16  16   CLC
04:D877  16  16   ADC $0006         ; Move down by the halved overlap.
04:D87A  16  16   STA $0002         ; Write contact Y.
04:D87D  16  16   BRA $04:D88A      ; Join the common status restore.
```

### 04:D87F

Use the original weapon Y for a deep overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:D87F   8  16   REP #$20
04:D881  16  16   LDY $0010         ; Recover the weapon slot base, no longer needed as a box pointer.
04:D884  16  16   LDA $0008,Y       ; Read the weapon integer Y without adding box offsets.
04:D887  16  16   STA $0002         ; Write the fallback contact Y.
```

### 04:D88A

Restore the contact caller status.

```asm
; Source    M   X   Instruction       Interpretation
04:D88A  16  16   PLP               ; All completed axes converge here with A and indexes wide.
```

### 04:D88B

Return with the contact coordinates in scratch.

```asm
; Source    M   X   Instruction       Interpretation
04:D88B   8  16   RTL               ; The selected caller resumes with M8/X16 and restores its own X.
```

### 00:DB9F

Establish the weapon direct page for the normal weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA #$10D8        ; The first weapon record starts at $10D8.
00:DBA4  16   8   TCD               ; D becomes the current slot base. This is the value later copied by TDC.
00:DBA5  16   8   SEP #$30          ; Select byte-wide A and index registers before dispatch.
00:DBA7   8   8   LDA $00
00:DBA9   8   8   BEQ $00:DBAE      ; Skip dispatch for an inactive record.
00:DBAB   8   8   JSR $DBEF         ; The active weapon runs with its own slot as the direct page.
00:DBAE   8   8   LDA $1F25
00:DBB1   8   8   BNE $00:DBDC      ; A set gate takes a separate continuation outside this excerpt.
00:DBB3   8   8   REP #$21
00:DBB5  16   8   TDC
00:DBB6  16   8   ADC #$0040        ; Increment D by the $40-byte weapon stride.
00:DBB9  16   8   CMP #$1318        ; $1318 is exclusive, giving nine possible weapon bases.
00:DBBC  16   8   BCC $00:DBA4      ; Assign the new direct page for another slot.
00:DBBE  16   8   SEP #$30
00:DBC0   8   8   RTS
```

### 00:DBEF

Dispatch a weapon ID through a program-bank word table.

```asm
; Source    M   X   Instruction       Interpretation
00:DBEF   8   8   REP #$20
00:DBF1  16   8   LDA $05
00:DBF3  16   8   STA $22           ; Snapshot the integer weapon X.
00:DBF5  16   8   LDA $08
00:DBF7  16   8   STA $24           ; Snapshot the integer weapon Y.
00:DBF9  16   8   SEP #$20
00:DBFB   8   8   LDA #$80
00:DBFD   8   8   TRB $0E           ; Reset visibility bit 7 before the handler.
00:DBFF   8   8   LDA $0A           ; Fetch weapon ID from the current direct page.
00:DC01   8   8   ASL A             ; Double the byte ID for the two-byte table entries.
00:DC02   8   8   TAX
00:DC03   8   8   JMP ($F7A8,X)     ; The jump through $F7A8 does not change D.
```

### 00:F835

Enter the ordinary Frost Shield handler.

```asm
; Source    M   X   Instruction       Interpretation
00:F835   8   8   JSL $01A672       ; The wrapper preserves the active weapon direct page and calls bank $01.
00:F839   8   8   RTS               ; Return to the weapon loop.
```

### 01:A672

Read the ordinary weapon routine byte.

```asm
; Source    M   X   Instruction       Interpretation
01:A672   8   8   LDX $01           ; Use an even byte offset into a table of six words.
01:A674   8   8   JMP ($A677,X)     ; Tail-dispatch in program bank $01.
```

### 00:F862

Enter the charged Frost Shield handler.

```asm
; Source    M   X   Instruction       Interpretation
00:F862   8   8   JSL $01BAC8       ; The wrapper preserves the active weapon direct page and calls bank $01.
00:F866   8   8   RTS               ; Return to the weapon loop.
```

### 01:BAC8

Read the charged weapon routine byte.

```asm
; Source    M   X   Instruction       Interpretation
01:BAC8   8   8   LDX $01           ; Use an even byte offset into a table of six words.
01:BACA   8   8   JMP ($BACD,X)     ; Tail-dispatch in program bank $01.
```

### 01:8966

Request the effect before normal buster cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:8966   8   8   INC $30           ; Inhibit further contacts on the retiring shot.
01:8968   8   8   JSL $04D757       ; Use the saved point for this normal shot hit.
01:896C   8   8   DEC $0A0D         ; Decrement the shared count regardless of pool availability.
01:896F   8   8   JSL $02D933       ; Clear the weapon record.
01:8973   8   8   RTS
```

### 01:A869

Request one ordinary shield impact and schedule retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:A869   8   8   JSL $04D757       ; Attempt to allocate the effect once.
01:A86D   8   8   LDA #$08
01:A86F   8   8   STA $30           ; Set the contact inhibitor to eight.
01:A871   8   8   SEP #$20
01:A873   8   8   LDA #$0A
01:A875   8   8   STA $01           ; Advance to routine $0A without testing allocation success.
01:A877   8   8   RTL
```

### 01:BD19

Request one charged shield impact and clear its substate.

```asm
; Source    M   X   Instruction       Interpretation
01:BD19   8   8   JSL $04D757       ; Use the same effect service as the ordinary shield.
01:BD1D   8   8   LDA #$08
01:BD1F   8   8   STA $30           ; Set the contact inhibitor to eight.
01:BD21   8   8   SEP #$20
01:BD23   8   8   LDA #$0A
01:BD25   8   8   STA $01           ; Schedule retirement irrespective of pool exhaustion.
01:BD27   8   8   STZ $02           ; Reset the charged substate.
01:BD29   8   8   RTL
```

### 04:D757

Request one effect record while preserving the caller status.

```asm
; Source    M   X   Instruction       Interpretation
04:D757   8   8   PHP               ; Save the weapon caller status before changing register widths.
04:D758   8   8   SEP #$20          ; Use byte-sized effect writes.
04:D75A   8   8   REP #$10          ; Widen X and Y to address the full low-RAM slot.
04:D75C   8  16   JSL $02D859       ; A zero word in the effect pool returns Z set and X pointing at that record.
04:D760   8  16   BNE $04:D77F      ; On failure branch directly to PLP with M8/X16, bypassing all writes.
```

### 04:D762

Write type $09, subtype $01, two integer coordinates and the weapon base.

```asm
; Source    M   X   Instruction       Interpretation
04:D762   8  16   INC $0000,X       ; Increment the known zero status byte to one. The routine byte remains zero.
04:D765   8  16   LDA #$09
04:D767   8  16   STA $000A,X       ; Install effect ID $09.
04:D76A   8  16   LDA #$01
04:D76C   8  16   STA $000B,X       ; Install subtype $01 with bit 7 clear.
04:D76F   8  16   REP #$20          ; Switch to 16-bit loads and stores for both coordinates and D.
04:D771  16  16   LDA $33           ; Read the weapon saved contact X.
04:D773  16  16   STA $0005,X       ; Copy integer X only. The fraction at +$04 is untouched.
04:D776  16  16   LDA $35           ; Read the weapon saved contact Y.
04:D778  16  16   STA $0008,X       ; Copy integer Y only. The fraction at +$07 is untouched.
04:D77B  16  16   TDC               ; TDC transfers the actual weapon direct-page base into A.
04:D77C  16  16   STA $001A,X       ; Store that 16-bit base at effect +$1A. The slot is stationary because subtype $01 skips motion.
```

### 04:D77F

Restore status on success or failure.

```asm
; Source    M   X   Instruction       Interpretation
04:D77F  16  16   PLP               ; Shown for the M16/X16 success path. The M8/X16 miss reaches the same width-independent PLP. Both restore the original flags, including Z.
```

### 04:D780

Return to a byte-mode weapon caller.

```asm
; Source    M   X   Instruction       Interpretation
04:D780   8   8   RTL               ; Allocation status does not propagate through the restored flags.
```

### 02:D859

Find the first empty two-byte header in the forty-record effect pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30          ; Widen A and the indexes before the vacancy check.
02:D85B  16  16   LDX #$1818        ; Start at $1818.
02:D85E  16  16   LDA $0000,X       ; Both status and routine must be zero.
02:D861  16  16   BEQ $02:D8C1      ; The success exit retains X at the free slot.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Increase by $20 bytes for each occupied record.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; The exclusive bound is $1D18. The final candidate is $1CF8.
02:D86C  16  16   BCC $02:D85E      ; Repeat while the candidate lies below the bound.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Exhaustion returns A equal to one and Z clear.
02:D872   8  16   RTL
```

### 02:D8C1

Return the free slot to the effect producer.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z explicitly. X remains a 16-bit slot base.
02:D8C3   8  16   RTL
```

### 00:DA16

Select the gated effect pass for a nonzero global byte.

```asm
; Source    M   X   Instruction       Interpretation
00:DA16   8   8   LDX $1F29
00:DA19   8   8   BEQ $00:DA20      ; A zero byte chooses normal dispatch.
00:DA1B   8   8   JSR $DB2C         ; Run the alternate pass, which only advances records with negative status.
00:DA1E   8   8   BRA $00:DA23      ; Skip the normal pass.
```

### 00:DA20

Run the normal effect pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DA20   8   8   JSR $DB07         ; The same forty-record pool now dispatches every nonzero status.
```

### 00:DB07

Process active effects with one program-bank word per effect ID.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818        ; Start at the same $1818 base used by allocation.
00:DB0C  16   8   TCD               ; Set D to the current effect slot.
00:DB0D  16   8   SEP #$30          ; Force byte A and indexes.
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; Skip a record whose status byte is zero.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Clear visibility bit 7 for recomputation.
00:DB17   8   8   LDA $0A           ; Read the effect ID.
00:DB19   8   8   ASL A             ; Double the byte ID to index words.
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; Effect $09 selects the word at $F539 in the program bank.
00:DB1E   8   8   REP #$21          ; Clear carry and widen A before stepping to the next record.
00:DB20  16   8   TDC
00:DB21  16   8   ADC #$0020        ; Advance by one $20-byte slot.
00:DB24  16   8   CMP #$1D18        ; Stop at $1D18.
00:DB27  16   8   BCC $00:DB0C      ; Loop while the next record is below the bound.
00:DB29  16   8   SEP #$30
00:DB2B   8   8   RTS
```

### 00:DB2C

Gate normal effect advancement on the sign of status.

```asm
; Source    M   X   Instruction       Interpretation
00:DB2C   8   8   REP #$20
00:DB2E  16   8   LDA #$1818
00:DB31  16   8   TCD               ; Set D to the current effect base.
00:DB32  16   8   SEP #$30
00:DB34   8   8   LDA $00
00:DB36   8   8   BEQ $00:DB4F      ; An empty record skips both dispatch and visibility work.
00:DB38   8   8   BPL $00:DB47      ; A newly allocated status of one takes this branch and cannot initialize in this pass.
00:DB3A   8   8   LDA #$80
00:DB3C   8   8   TRB $0E           ; Clear the visibility marker only for records that will dispatch.
00:DB3E   8   8   LDA $0A
00:DB40   8   8   ASL A             ; Index the same two-byte table with twice the effect ID.
00:DB41   8   8   TAX
00:DB42   8   8   JSR ($F527,X)     ; Negative status allows a regular handler update.
00:DB45   8   8   BRA $00:DB4F      ; Continue the loop after dispatch.
```

### 00:DB47

Refresh visibility conditionally for a positive-status effect without advancing it.

```asm
; Source    M   X   Instruction       Interpretation
00:DB47   8   8   LDA $0E
00:DB49   8   8   BPL $00:DB4F      ; Skip the visibility call if bit 7 is clear.
00:DB4B   8   8   JSL $02D636       ; Run the shared visibility helper without invoking the effect handler.
00:DB4F   8   8   REP #$21
00:DB51  16   8   TDC
00:DB52  16   8   ADC #$0020        ; Advance by $20 bytes.
00:DB55  16   8   CMP #$1D18        ; The same exclusive pool limit applies.
00:DB58  16   8   BCC $00:DB31      ; Repeat for the next effect.
00:DB5A  16   8   SEP #$30
00:DB5C   8   8   RTS
```

### 00:F5DC

Bridge effect ID $09 to its bank-$01 handler.

```asm
; Source    M   X   Instruction       Interpretation
00:F5DC   8   8   JSL $01F4DE       ; Call the effect handler with D set to the child slot.
00:F5E0   8   8   RTS               ; Return to the scheduler.
```

### 01:F4DE

Initialize once and bypass velocity setup for subtype $01.

```asm
; Source    M   X   Instruction       Interpretation
01:F4DE   8   8   LDA $01
01:F4E0   8   8   BNE $01:F528      ; A nonzero routine skips setup and advances the script.
01:F4E2   8   8   INC $01           ; Mark initialization complete.
01:F4E4   8   8   STZ $18           ; Clear the effect auxiliary byte.
01:F4E6   8   8   LDA $09E9
01:F4E9   8   8   AND #$30
01:F4EB   8   8   ORA #$04
01:F4ED   8   8   STA $11           ; Keep bits $30 of $09E9 and add flag $04.
01:F4EF   8   8   LDA #$17
01:F4F1   8   8   STA $16           ; Set the assembly number used by the selector service.
01:F4F3   8   8   LDA #$FF
01:F4F5   8   8   STA $12           ; Initialize the byte at +$12.
01:F4F7   8   8   LDA #$78
01:F4F9   8   8   STA $1E           ; Set +$1E to $78. The subtype $01 path below never decrements it.
01:F4FB   8   8   LDA $0B
01:F4FD   8   8   AND #$7F          ; Mask out the motion flag when choosing the selector.
01:F4FF   8   8   JSL $04B967       ; Select script one for subtype $01.
01:F503   8   8   LDA $0B
01:F505   8   8   BPL $01:F528      ; Bit 7 clear bypasses both velocity initializers and reaches script advancement immediately.
```

### 01:F507

For a high-bit subtype only, choose negative horizontal motion.

```asm
; Source    M   X   Instruction       Interpretation
01:F507   8   8   LDA $0C
01:F509   8   8   BEQ $01:F516      ; A zero direction byte selects the positive path.
01:F50B   8   8   LDA #$40
01:F50D   8   8   TSB $11           ; Set horizontal flip bit $40.
01:F50F   8   8   REP #$20
01:F511  16   8   LDA #$FF40        ; Use signed velocity -$00C0 in 1/256 pixel units.
01:F514  16   8   BRA $01:F51F      ; Join the shared velocity stores.
```

### 01:F516

Choose positive motion for the other high-bit direction.

```asm
; Source    M   X   Instruction       Interpretation
01:F516   8   8   LDA #$40
01:F518   8   8   TRB $11           ; Clear bit $40.
01:F51A   8   8   REP #$20
01:F51C  16   8   LDA #$00C0        ; Use signed velocity +$00C0.
```

### 01:F51F

Overwrite the reused word only for moving subtypes.

```asm
; Source    M   X   Instruction       Interpretation
01:F51F  16   8   STA $1A           ; Here +$1A is a horizontal velocity, replacing its earlier contents.
01:F521  16   8   LDA #$0200
01:F524  16   8   STA $1C           ; Set upward velocity to $0200.
01:F526  16   8   SEP #$20          ; Resume byte-sized script processing.
```

### 01:F528

Advance on the initialization update and test stationary retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:F528   8   8   JSL $04B94A       ; Advance the selector once, including the first handler invocation.
01:F52C   8   8   LDA $0B
01:F52E   8   8   BMI $01:F548      ; High-bit subtypes branch to motion and skip the stationary tests.
01:F530   8   8   LDA $0F
01:F532   8   8   BPL $01:F544      ; While the terminal flag is clear, update visibility without moving.
01:F534   8   8   LDA $13
01:F536   8   8   CMP #$01
01:F538   8   8   BEQ $01:F540      ; A terminal step with exactly one tick left frees the record.
01:F53A   8   8   BRA $01:F544      ; Any other remaining duration keeps the effect active.
```

### 01:F540

Release the completed effect.

```asm
; Source    M   X   Instruction       Interpretation
01:F540   8   8   JML $02D928       ; Tail-call the small-record cleanup.
```

### 01:F544

Leave the stationary effect at its saved contact.

```asm
; Source    M   X   Instruction       Interpretation
01:F544   8   8   JML $02D636       ; Tail-call visibility processing without invoking a position integrator.
```

### 01:F548

Move high-bit variants before reducing a nonnegative velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:F548   8   8   JSL $02D78E       ; Apply current motion only for the high-bit variant.
01:F54C   8   8   REP #$20
01:F54E  16   8   LDA $1A
01:F550  16   8   BMI $01:F55A      ; Negative velocity takes the addition path.
01:F552  16   8   SEC
01:F553  16   8   SBC #$0006        ; Subtract six subpixels per update from the positive component.
01:F556  16   8   BMI $01:F568      ; Retire on a negative result. Exactly zero is stored on this side.
01:F558  16   8   BRA $01:F560      ; Join the velocity write.
```

### 01:F55A

Reduce negative velocity and refresh visibility if still moving.

```asm
; Source    M   X   Instruction       Interpretation
01:F55A  16   8   CLC
01:F55B  16   8   ADC #$0006        ; Add six toward zero.
01:F55E  16   8   BPL $01:F568      ; A nonnegative result, including exactly zero, retires immediately.
01:F560  16   8   STA $1A           ; Write the adjusted velocity for a surviving moving effect.
01:F562  16   8   SEP #$20
01:F564   8   8   JML $02D636       ; Refresh visibility.
```

### 01:F568

Retire a moving variant on the stopping condition.

```asm
; Source    M   X   Instruction       Interpretation
01:F568  16   8   SEP #$20
01:F56A   8   8   JML $02D928       ; Use the same small-record release as a terminal stationary impact.
```

### 02:D928

Release the compact effect record without clearing the entire payload.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear the two-byte header, making it eligible for the next allocation.
02:D92C  16   8   STZ $02           ; Clear two more bytes at +$02.
02:D92E  16   8   STZ $0E           ; Clear visibility and script flags. The coordinates and +$1A survive this cleanup.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-frost-shield.md`
- `docs/parity/x3-frost-shield/README.md`
- `docs/parity/x3-frost-shield/native/source.json`
- `XSharp/Engine/Players/X3BusterControl.cs`
- `XSharp/Engine/Players/X3FrostShieldControl.cs`

## Open questions

- The Reflection impact paragraph in docs/parity/x3-frost-shield/README.md says VX is cleared. The actual TDC and word store at $04:D77B instead write the weapon slot base. No later use as a parent reference was established for subtype $01.
- X3BusterControl.ContactPoint uses an integer overlap comparison. The ROM compares only the low byte before halving the word. Receiver Y offset reconstruction also omits the flip used by the overlap helper. No live discrepancy for ordinary hitboxes was measured.
- X3FrostShieldControl exposes an impact request. The native allocation limit and the $1F29 scheduler gate require separate host-level validation. Static review does not establish frame ordering, graphics or whole-scene parity.
