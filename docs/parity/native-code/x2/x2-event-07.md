# X2 — Opening marker admission and deferred controller allocation

X2 USA, headerless SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 2 ID $07 is a three-phase constructor for type 2 ID $06. A scan of all 13 stage streams found only two placements, both in stage 00. Native indices 38 and 45 at $29:D516 and $29:D54D match the package at (5552,912) and (6352,912), parameter zero. The first dispatch checks for another $06. The next eligible dispatch either releases the marker after a duplicate or attempts allocation. A full pool leaves the marker in allocation mode without another duplicate check. Success activates one child and schedules the marker's own release on the following eligible dispatch. The parent copies integer coordinates and passes its +$0E to the child's +$0B. The child clears that byte on initialization. The marker itself never compares player coordinates.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F2A | 1 | Zero selects ordinary type 2 dispatch. A nonzero value selects the pass that requires activity bit 7. | `00:CF3C`, `00:CF3F` |
| Type 2 slot, $1D18 + $10*i for i=0..15 | +$00 | 1 | Activity byte. The normal pass requires nonzero, the restricted pass requires bit 7. At birth both constructor and child receive one. | `00:D066`, `00:D087`, `00:DD8B`, `04:DC42` |
| Type 2 slot, $1D18 + $10*i for i=0..15 | +$00 | 2 | The allocator and duplicate scan test the activity and phase bytes together. Zero marks a free record. Local release clears both at once. | `00:DAD0`, `08:DE52`, `00:DB5E` |
| Current marker direct page | +$01 | 1 | Byte offset into three bank-$04 words. Zero checks presence, two attempts allocation and four releases. Failure in the second phase leaves two intact. | `04:DC11`, `04:DC2E`, `04:DC33`, `04:DC68` |
| Current marker direct page | +$05 | 2 | Integer X coordinate. The camera reader retains 13 bits and the constructor copies the full resulting word. | `00:DD81`, `00:DD88`, `04:DC5A`, `04:DC5C` |
| Current marker direct page | +$08 | 2 | Integer Y coordinate in pixels. Both placements use 912. This is passed to the child without testing player position. | `00:DD69`, `00:DD6F`, `04:DC5F`, `04:DC61` |
| Current marker direct page | +$0A | 1 | ID $07 except during the same-ID search, which temporarily uses $06 to count other controller records. | `00:DD75`, `04:DC1E`, `08:DE5C`, `04:DC26` |
| Current marker direct page | +$0B | 1 | Source parameter byte. Both placements supply zero and this handler never reads it. | `00:DD7B` |
| Current marker direct page | +$0C | 2 | Address of the five-byte placement row in bank $7E. Release clears the linked row's leading byte if the link is nonzero. The pointer remains in this inactive slot. | `00:DD92`, `00:DB4F`, `00:DB51`, `00:DB58` |
| Current marker direct page | +$0E | 1 | Local byte copied to the child's +$0B. Admission does not fill it from the event parameter. A normal release clears it together with +$0F. | `04:DC4A`, `00:DB62` |
| New controller at X | +$01 | 3 | Three separate byte stores reset child phase and two local state bytes before its first update. | `04:DC4F`, `04:DC52`, `04:DC55` |
| New controller at X | +$0A | 1 | New ID $06, independent of the marker's restored $07. | `04:DC47` |
| New controller at X | +$0B | 1 | Initial copy of parent +$0E. The child clears this on its own first dispatch at $04:DB37. | `04:DC4C` |
| Low WRAM | $0000 + Y | 2 | One matched slot address per two-byte stride in the search output. Y counts only other records, at most 15. A self address may be written at the uncounted tail. | `08:DE63`, `08:DE6D`, `08:DE6F`, `08:DE70` |
| Low WRAM | $002C | 2 | The marker's D register saved as a word solely for the self-comparison in this search. | `08:DE66`, `08:DE67`, `08:DE6A` |
| Low WRAM | $0014 | 2 | During camera admission this points to the row status in bank $7E. The loader uses the same scratch address earlier for the column directory cursor. | `00:DBA9`, `00:DD34`, `00:DD3D`, `00:DD60`, `00:DD90` |
| Low WRAM | $0018 | 2 | During row expansion this is a WRAM destination offset. At admission it instead holds the packed source address in bank $29. | `00:DBAE`, `00:DC19`, `00:DD3F`, `00:DD4A` |
| Stage directory, bank $29 | $D3D1 + 2*stage | 2 | Little-endian stream start. The opening-stage stream begins at $29:D3F1. The 13 reviewed stage indices span zero through twelve. | `00:DB9A`, `00:DB9D`, `00:DBA1`, `00:DBA4` |
| Packed stage record in bank $29 | +$00 | 1 | The low nibble gives pool type 2. Each source row occupies seven bytes, preceded by a column header at the start of a column. | `00:DBEA`, `00:DD4A`, `00:DD4C` |
| Packed stage record in bank $29 | +$01 | 2 | Little-endian Y copied through the row index and into the marker. | `00:DBF0`, `00:DD66`, `00:DD6C` |
| Packed stage record in bank $29 | +$03 | 2 | ID and parameter as two adjacent bytes, $07 and $00. The two records start at $29:D516 and $29:D54D in columns $AD and $C6. | `00:DD72`, `00:DD78` |
| Packed stage record in bank $29 | +$05 | 2 | Packed X. The low thirteen bits specify pixels and bit 15 ends the column. The two stored words are $95B0 and $98D0. | `00:DC26`, `00:DC2A`, `00:DD7E`, `00:DD84`, `00:DD86` |
| Placement row in bank $7E | +$00 | 1 | Claim status. Zero permits admission and one means claimed here. The marker releases its own row on both duplicate and successful paths. | `00:DC0C`, `00:DD39`, `00:DD60`, `00:DB58` |
| Placement row in bank $7E | +$01 | 2 | Y word used by the camera-band reader. Rows for these two markers start at $7E:FAC0 and $7E:FAE3. | `00:DC12` |
| Placement row in bank $7E | +$03 | 2 | Packed source offset, stored without a bank. The reader supplies bank $29 before dereferencing. | `00:DC19`, `00:DD3D`, `00:DD47` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8A2` | `11 DC 04` | encoded | `04:DC11` | `80:F8A1` | Recorded ID $07 veneer operand. The target returns by RTL before the stub's RTS. |
| `04:DC16` | `1C DC` | `04` | `04:DC1C` | `04:DC13` | Phase zero checks for another controller. |
| `04:DC18` | `36 DC` | `04` | `04:DC36` | `04:DC13` | Phase two tries one allocation per eligible dispatch. |
| `04:DC1A` | `6D DC` | `04` | `04:DC6D` | `04:DC13` | Phase four releases the marker and rearms the source. |
| `04:DC21` | `4A DE 08` | encoded | `08:DE4A` | `04:DC20` | Count records matching the temporarily substituted ID. |
| `04:DC3B` | `CB DA 00` | encoded | `00:DACB` | `04:DC3A` | First free type 2 slot, indicated by Z set and its address in 16-bit X. |
| `04:DC6E` | `4B DB 00` | encoded | `00:DB4B` | `04:DC6D` | Long tail jump to linked row and slot release. |
| `00:CF42` | `7F D0` | `00` | `00:D07F` | `00:CF41` | Restricted type 2 pass. |
| `00:CF47` | `5E D0` | `00` | `00:D05E` | `00:CF46` | Ordinary type 2 pass. |
| `00:F846` | `A1 F8` | `00` | `00:F8A1` | `00:D06E` | The program-bank zero directory and stub correspond to inventory aliases $80:F846 and $80:F8A1 in LoROM. The restricted pass reads the same directory. |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | The camera reader dispatches allocation by type. |
| `00:DA79` | `CB DA` | `00` | `00:DACB` | `00:DA72` | The third word selects the same type 2 pool the marker will later search. |
| `29:D3D1` | `F1 D3` | `29` | `29:D3F1` | `00:DBA1` | Stage 00 packed event stream in DBR $29. The two marker records occur in different columns. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CF3C

Select the event pass from the global mode byte.

```asm
; Source    M   X   Instruction       Interpretation
00:CF3C   8   8   LDX $1F2A         ; The preceding type 1 loops both end with SEP #$30. X reads exactly one byte at $1F2A.
00:CF3F   8   8   BEQ $00:CF46      ; Zero selects the ordinary event pass.
00:CF41   8   8   JSR $D07F         ; Nonzero selects the sign-bit-only pass.
00:CF44   8   8   BRA $00:CF49      ; Skip the ordinary pass after the restricted one.
```

### 00:CF46

Run the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF46   8   8   JSR $D05E         ; Visit every slot with a nonzero activity byte.
```

### 00:D05E

Dispatch occupied type 2 records in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
00:D05E   8   8   REP #$20
00:D060  16   8   LDA #$1D18        ; Initialize the first slot base.
00:D063  16   8   TCD               ; Install the current slot as direct page.
00:D064  16   8   SEP #$30          ; Start each event with byte A, X and Y.
00:D066   8   8   LDA $00
00:D068   8   8   BEQ $00:D071      ; Skip only if activity is zero. This is a byte test, unlike the allocator's word test.
00:D06A   8   8   LDA $0A           ; Read the event ID. A marker admitted at either stage 00 placement supplies $07.
00:D06C   8   8   ASL A             ; Double the ID to obtain a byte offset into the 35-word dispatch directory.
00:D06D   8   8   TAX
00:D06E   8   8   JSR ($F838,X)     ; JSR through the word at $00:F846 for ID $07. Its physical ROM bytes also map at $80:F846.
```

### 00:D071

Step past the current record after return or a skipped dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D071   8   8   REP #$21          ; Clear carry and widen A. This listing uses the ordinary byte-index return. The release path can have word indexes, which are unused until SEP.
00:D073  16   8   TDC               ; Read the parent direct page. A child allocated into a lower hole must wait for a later pass.
00:D074  16   8   ADC #$0010        ; The 16-byte stride reaches children allocated into higher holes later in this same pass.
00:D077  16   8   CMP #$1E18        ; Stop before $1E18.
00:D07A  16   8   BCC $00:D063      ; Loop back through TCD and byte-mode setup for each record.
00:D07C  16   8   SEP #$30          ; Normalize both widths before returning.
00:D07E   8   8   RTS
```

### 00:D07F

Check when a newly admitted marker or child will sit out a restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D07F   8   8   REP #$20
00:D081  16   8   LDA #$1D18        ; Use the identical 16-record pool.
00:D084  16   8   TCD               ; Install the slot base in D.
00:D085  16   8   SEP #$30          ; Force both widths to bytes before the activity test.
00:D087   8   8   LDA $00
00:D089   8   8   BPL $00:D092      ; Skip every nonnegative activity value. Both the marker and the child start with $01.
00:D08B   8   8   LDA $0A
00:D08D   8   8   ASL A
00:D08E   8   8   TAX
00:D08F   8   8   JSR ($F838,X)     ; A record with bit 7 set uses the same ID directory.
00:D092   8   8   REP #$21          ; Use word A to advance. Index width after a handler does not affect the stride.
00:D094  16   8   TDC
00:D095  16   8   ADC #$0010        ; Advance by one $10-byte record.
00:D098  16   8   CMP #$1E18
00:D09B  16   8   BCC $00:D084      ; Repeat until reaching $1E18.
00:D09D  16   8   SEP #$30          ; Restore both widths to bytes.
00:D09F   8   8   RTS
```

### 80:F8A1

Bridge the type 2 directory entry to the bank-$04 constructor.

```asm
; Source    M   X   Instruction       Interpretation
80:F8A1   8   8   JSL $04DC11       ; Directory word $80:F846 contains $F8A1. This is the recorded LoROM mirror of the stub selected at $00:F8A1 in program bank zero.
80:F8A5   8   8   RTS               ; Return to the type 2 slot walk after the long handler returns. The release path can leave word indexes, but RTS is width-independent.
```

### 04:DC11

Dispatch the marker's phase using an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
04:DC11   8   8   LDX $01           ; X is byte-sized at event dispatch. Read only +$01, independent of the next state byte.
04:DC13   8   8   JMP ($DC16,X)     ; The three program-bank words at $04:DC16 select offsets $00, $02 and $04. This jump has no bounds check.
```

### 04:DC1C

Check for an existing controller before entering the allocation phase.

```asm
; Source    M   X   Instruction       Interpretation
04:DC1C   8   8   LDA #$06
04:DC1E   8   8   STA $0A           ; Temporarily identify this record as $06 so the generic same-ID scan looks for the intended child class.
04:DC20   8   8   JSL $08DE4A       ; Scan the entire type 2 pool and count other matches in units of two bytes.
04:DC24   8   8   LDA #$07
04:DC26   8   8   STA $0A           ; Restore the marker's own ID $07 before making the decision. It stays a marker on subsequent passes.
04:DC28   8   8   CPY #$00          ; Test Y as a byte, independent of flags from restoring the ID.
04:DC2A   8   8   BNE $04:DC31      ; A nonzero result schedules retirement without attempting allocation.
04:DC2C   8   8   LDA #$02
04:DC2E   8   8   STA $01           ; With no other $06, record phase $02 for a later eligible pass.
04:DC30   8   8   RTL               ; The marker has created no child yet.
```

### 04:DC31

Defer retirement of a duplicate marker.

```asm
; Source    M   X   Instruction       Interpretation
04:DC31   8   8   LDA #$04
04:DC33   8   8   STA $01           ; Set phase $04 while retaining the marker's occupied slot and event link.
04:DC35   8   8   RTL               ; Return before clearing the source row.
```

### 04:DC36

Attempt one child allocation, preserving the pending state on exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
04:DC36   8   8   SEP #$20          ; Use byte slot fields before widening the indexes.
04:DC38   8   8   REP #$10          ; X must hold a full low-WRAM address from the allocator.
04:DC3A   8  16   JSL $00DACB       ; Request the lowest free record in the same pool as the parent. No duplicate scan occurs in phase $02.
04:DC3E   8  16   BNE $04:DC6A      ; Z clear means failure. Jump straight to index restoration, leaving parent phase $02 and the source row occupied.
04:DC40   8  16   LDA #$01
04:DC42   8  16   STA $0000,X       ; Set child activity to $01. The ordinary pass can visit it immediately if it lies later in the pool.
04:DC45   8  16   LDA #$06
04:DC47   8  16   STA $000A,X       ; Write child event ID $06.
04:DC4A   8  16   LDA $0E           ; Load the parent's +$0E. The source parameter was copied to +$0B during camera admission.
04:DC4C   8  16   STA $000B,X       ; Initialize child +$0B from that separate parent byte. Child entry $04:DB31 subsequently clears +$0B at $04:DB37 before its action dispatch.
04:DC4F   8  16   STZ $0001,X       ; Select the child's initial phase.
04:DC52   8  16   STZ $0002,X       ; Clear the child's next state byte.
04:DC55   8  16   STZ $0003,X       ; Clear one additional child state byte.
04:DC58   8  16   REP #$20          ; Widen A for integer pixel copies only.
04:DC5A  16  16   LDA $05
04:DC5C  16  16   STA $0005,X       ; Copy the parent X word. The adjacent byte at child +$04 is untouched.
04:DC5F  16  16   LDA $08
04:DC61  16  16   STA $0008,X       ; Copy the parent Y word. The adjacent byte at child +$07 is untouched.
04:DC64  16  16   SEP #$20          ; Restore byte A before updating the parent.
04:DC66   8  16   LDA #$04
04:DC68   8  16   STA $01           ; Schedule retirement in phase $04. The child receives no write to its event-link word at +$0C.
04:DC6A   8  16   SEP #$10          ; Narrow the indexes on both success and failure.
04:DC6C   8   8   RTL               ; Release is a separate dispatch even on success.
```

### 04:DC6D

Release only the marker on the next eligible call.

```asm
; Source    M   X   Instruction       Interpretation
04:DC6D   8   8   JML $00DB4B       ; Transfer to the linked-event release routine. Its RTL returns through the original JSL veneer.
```

### 08:DE4A

Collect matching controller addresses in ascending order, counting only other records.

```asm
; Source    M   X   Instruction       Interpretation
08:DE4A   8   8   REP #$30          ; Use word indexes and a word initial occupancy test.
08:DE4C  16  16   LDY #$0000        ; Y is an output byte count, starting at zero.
08:DE4F  16  16   LDX #$1D18        ; The first candidate starts at $1D18.
08:DE52  16  16   LDA $0000,X       ; Read activity and phase as a single little-endian word.
08:DE55  16  16   BEQ $08:DE71      ; Skip only an all-zero header. A nonzero phase is enough to pass this test even if the activity byte is zero.
08:DE57  16  16   SEP #$20
08:DE59   8  16   LDA $000A,X       ; Read one candidate ID at +$0A.
08:DE5C   8  16   CMP $0A           ; Compare it with the current marker's temporarily substituted ID.
08:DE5E   8  16   REP #$20          ; Widen A while keeping the comparison's Z flag.
08:DE60  16  16   BNE $08:DE71      ; Ignore other IDs.
08:DE62  16  16   TXA
08:DE63  16  16   STA $0000,Y       ; Write the candidate address to absolute scratch before excluding the caller. A later match can overwrite the uncounted self entry.
08:DE66  16  16   TDC
08:DE67  16  16   STA $002C         ; Save the caller's direct page base for the exclusion test.
08:DE6A  16  16   CPX $002C
08:DE6D  16  16   BEQ $08:DE71      ; If this is the caller, keep Y unchanged. Ignore any scratch data beyond the counted prefix.
08:DE6F  16  16   INY
08:DE70  16  16   INY               ; Two INYs count one other match. This caller occupies one of the 16 records, so Y cannot exceed 30.
08:DE71  16  16   TXA
08:DE72  16  16   CLC
08:DE73  16  16   ADC #$0010        ; Move forward by 16 bytes per candidate.
08:DE76  16  16   TAX
08:DE77  16  16   CMP #$1E18        ; The exclusive upper bound $1E18 leaves the last slot at $1E08.
08:DE7A  16  16   BCC $08:DE52      ; Continue below that bound regardless of prior matches.
08:DE7C  16  16   SEP #$30          ; Return both widths to eight bits, preserving the low byte of Y.
08:DE7E   8   8   RTL
```

### 00:DACB

Find the lowest free type 2 record without reserving it.

```asm
; Source    M   X   Instruction       Interpretation
00:DACB   8  16   REP #$30          ; Normalize widths to 16 bits. Camera admission also reaches this instruction with A already wide.
00:DACD  16  16   LDX #$1D18        ; Start at $1D18, independent of the caller's position.
00:DAD0  16  16   LDA $0000,X       ; Test the first two bytes as a word.
00:DAD3  16  16   BEQ $00:DAFF      ; Zero selects the shared success return with the slot base in X.
00:DAD5  16  16   TXA
00:DAD6  16  16   CLC
00:DAD7  16  16   ADC #$0010        ; Advance by the 16-byte slot size.
00:DADA  16  16   TAX
00:DADB  16  16   CPX #$1E18        ; Stop at the exclusive limit $1E18.
00:DADE  16  16   BCC $00:DAD0      ; Repeat for each lower candidate address.
00:DAE0  16  16   SEP #$20          ; Return to byte A while X remains wide.
00:DAE2   8  16   LDA #$01          ; Set A to one and Z clear on exhaustion. X now points beyond the pool.
00:DAE4   8  16   RTL
```

### 00:DAFF

Signal allocation success to the marker.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets the accumulator byte flag and Z while retaining 16-bit X. The allocator has made no slot writes.
00:DB01   8  16   RTL
```

### 00:DB4B

Clear a linked marker's source status and selected local words.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Widen indexes for the event link.
00:DB4F   8  16   LDX $0C           ; Read the low word of the five-byte WRAM row address from the current marker.
00:DB51   8  16   BEQ $00:DB5C      ; A zero link skips the source write but still clears the marker's local state.
00:DB53   8  16   PHB               ; Preserve DBR before accessing full WRAM.
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Select bank $7E for the linked status byte.
00:DB58   8  16   STZ $0000,X       ; Set only the row status to zero. A later qualifying camera scan can claim it again.
00:DB5B   8  16   PLB               ; Restore the previous data bank.
00:DB5C   8  16   REP #$20          ; Widen A for the local word clears.
00:DB5E  16  16   STZ $00           ; Clear both activity and phase so this slot satisfies the allocation test.
00:DB60  16  16   STZ $02           ; Clear the pair of subordinate state bytes.
00:DB62  16  16   STZ $0E           ; Clear +$0E and +$0F. The earlier link word +$0C is outside these stores.
00:DB64  16  16   SEP #$20          ; Restore byte A. Index width remains 16 bits at this exit.
00:DB66   8  16   RTL               ; Return to the veneer, leaving the newly allocated child untouched.
```

### 00:DB96

Locate the packed event stream and the initial row base.

```asm
; Source    M   X   Instruction       Interpretation
00:DB96   8   8   LDA #$29          ; The loader selected direct page zero and byte widths immediately before this instruction.
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; Set DBR to $29 for both the stage directory and the source stream.
00:DB9A   8   8   LDA $1FAD         ; Read the zero-based stage index.
00:DB9D   8   8   ASL A             ; Multiply by two for a word index.
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA $D3D1,X       ; Load the stage pointer. Entry zero at $29:D3D1 contains $D3F1.
00:DBA4  16   8   STA $10           ; Initialize the stream cursor.
00:DBA6  16   8   LDA #$F800
00:DBA9  16   8   STA $14           ; Initialize the WRAM column directory cursor to $F800.
00:DBAB  16   8   LDA #$FA02
00:DBAE  16   8   STA $18           ; The five-byte placement rows begin at $FA02 after the 257-word directory.
```

### 00:DBE3

Derive the two marker links from the original stream order.

```asm
; Source    M   X   Instruction       Interpretation
00:DBE3  16  16   LDX $10           ; X retains the address of source byte zero, $D516 or $D54D for these two markers.
00:DBE5  16  16   LDA ($10)
00:DBE7  16  16   AND #$00FF
00:DBEA  16  16   STA $04           ; Save the packed type byte before advancing.
00:DBEC  16  16   INC $10
00:DBEE  16  16   LDA ($10)
00:DBF0  16  16   STA $06           ; Cache the Y coordinate word.
00:DBF2  16  16   INC $10
00:DBF4  16  16   INC $10
00:DBF6  16  16   PHB
00:DBF7  16  16   SEP #$20
00:DBF9   8  16   LDA #$7E
00:DBFB   8  16   PHA
00:DBFC   8  16   PLB               ; Switch DBR to WRAM bank $7E to populate the compact row.
00:DBFD   8  16   REP #$20
00:DBFF  16  16   LDA ($18)
00:DC01  16  16   AND #$00FF
00:DC04  16  16   CMP #$0087
00:DC07  16  16   BEQ $00:DC0E      ; A previous $87 status survives rebuilding. This is independent of the marker's normal release path.
00:DC09  16  16   LDA #$0000
00:DC0C  16  16   STA ($18)         ; Otherwise clear status and the next byte, which the Y store overwrites.
00:DC0E  16  16   INC $18
00:DC10  16  16   LDA $06
00:DC12  16  16   STA ($18)         ; Store Y at row offset one.
00:DC14  16  16   INC $18
00:DC16  16  16   INC $18
00:DC18  16  16   TXA
00:DC19  16  16   STA ($18)         ; Store the source pointer at row offset three.
00:DC1B  16  16   INC $18
00:DC1D  16  16   INC $18           ; Together the five cursor increments give row $FA02 + 5*i. Indices 38 and 45 resolve to $FAC0 and $FAE3.
00:DC1F  16  16   PLB               ; Resume source reads in bank $29.
00:DC20  16  16   INC $10
00:DC22  16  16   INC $10
00:DC24  16  16   INC $10
00:DC26  16  16   LDA ($10)         ; The cursor is now on the packed X high byte.
00:DC28  16  16   INC $10           ; Advance past the seven-byte event.
00:DC2A  16  16   AND #$0080        ; The $80 bit ends this column. Both $07 placements are the last records in their columns.
00:DC2D  16  16   BEQ $00:DBE3      ; Continue in this column only while that bit is clear.
```

### 00:DC2F

Return to the column decoder.

```asm
; Source    M   X   Instruction       Interpretation
00:DC2F  16  16   BRA $00:DBB6      ; Read the next header. A repeated column header terminates the stream.
```

### 00:DD34

Select the pool for a camera scan hit after testing its source-row status.

```asm
; Source    M   X   Instruction       Interpretation
00:DD34  16  16   LDA ($14)         ; The band scan reaches this point with direct page zero, DBR $7E and Y equal to one.
00:DD36  16  16   AND #$00FF        ; Select just the row's leading status byte.
00:DD39  16  16   BNE $00:DD98      ; Any claimed or suppressed row bypasses allocation.
00:DD3B  16  16   INY
00:DD3C  16  16   INY
00:DD3D  16  16   LDA ($14),Y       ; Two increments select the row's +$03 source word.
00:DD3F  16  16   STA $18           ; Store the packed source address for the placement copy.
00:DD41  16  16   PHB
00:DD42  16  16   SEP #$20
00:DD44   8  16   LDA #$29
00:DD46   8  16   PHA
00:DD47   8  16   PLB               ; Use data bank $29 for the seven-byte source event.
00:DD48   8  16   REP #$20
00:DD4A  16  16   LDA ($18)
00:DD4C  16  16   AND #$000F        ; Keep its low type nibble. Both source records are type 2.
00:DD4F  16  16   ASL A             ; Double the type to select a word at directory byte offset four.
00:DD50  16  16   TAX
00:DD51  16  16   JSL $00DA70       ; The slot service returns byte A and 16-bit X. Z set reports a free slot.
```

### 00:DA70

Select allocation by the packed event type.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30          ; Both widths are words at the camera call.
00:DA72  16  16   JMP ($DA75,X)     ; Type 2 jumps through $00:DA79 to the same allocator used later by the marker.
```

### 00:DD55

Claim the placement and populate the marker's slot on camera admission.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; Failure leaves the source row unclaimed. No marker is present yet to retry in phase two.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB               ; Use bank $7E for the row status write.
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Set the source-row status to one only after the allocator succeeds.
00:DD62   8  16   PLB               ; Restore bank $29. Low addresses used for the slot still mirror WRAM.
00:DD63   8  16   LDY #$0001        ; Start at source byte one after the packed type.
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Write Y low.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X       ; Write Y high. Both markers use $0390 or 912 pixels.
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Source +$03 supplies ID $07.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Source +$04 supplies zero at marker +$0B. The later constructor reads +$0E instead.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Write X low.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Drop the upper three bits, including the end-of-column bit set for both markers.
00:DD88   8  16   STA $0006,X       ; Finish X as $15B0 or $18D0, in pixels.
00:DD8B   8  16   INC $0000,X       ; Increment the free record's activity from zero to one. The phase byte remains zero.
00:DD8E   8  16   REP #$20
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Store the address of the claimed five-byte WRAM row as a word at +$0C.
```

### 00:DD95

Close the admission attempt on either outcome.

```asm
; Source    M   X   Instruction       Interpretation
00:DD95   8  16   REP #$20          ; The failed path arrives with byte A. A successful copy already has word A. REP normalizes both cases.
00:DD97  16  16   PLB               ; Restore the caller's row bank before scanning the next record.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x2-event-review.md`
- `docs/levels/native-spatial-triggers.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel`

## Open questions

- The source inventory, all thirteen ROM streams and X2/00 events/native.json agree on two ID $07 placements and no direct ID $06 placements. The exporter records native events, but its type 2 switch has no ID $07 case. Its case $07 belongs to type 0. The inspected LevelEntityLoader native loop also skips X2 type 2 ID $07. This agrees with the open runtime route recorded in type2-runtime-coverage.md.
- There is a gap between the duplicate scan and allocation. A controller that appears after the initial scan is not tested again by a waiting marker. Whether the two placements can actually contend in a normal playthrough was not observed. No emulator, live slot history or exact camera arrival time is claimed.
- Camera band selection before the row-status check and the subsequent controller's actor group are separate routines. The parent's copy to child +$0B does not establish its later meaning. The marker does not reset every child byte, so previous contents of omitted fields cannot be inferred from this constructor alone.
