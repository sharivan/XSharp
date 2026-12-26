# X3 — ID 02 camera windows, duplicate suppression and transfer deferral

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Eight type-three ID $02 placements match original seven-byte records in five streams. $80FB11 reaches $0784EB, a camera-controlled script and transfer producer. Initialization rejects another occupied primary slot with the same ID and subtype even when coordinates differ. A duplicate releases immediately. Leaving the half-open camera X window instead queues state four. Both routes clear a linked row marker on release. Subtype zero alone defers the timer and the transfer call when $1F38 is nonzero. Row seven shares the resource selectors and camera bounds of row zero but bypasses that test. Ordinary entry uses M8 X8 with DB 06. No actor name or live activation is inferred.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Primary actor at D, $40-byte stride | +$00 | 2 | Two-byte occupied test on a candidate includes both the active byte and the outer mode. A pending exit remains eligible as a duplicate. | `07:84FB`, `07:84FE`, `02:D92A` |
| Primary actor at D, $40-byte stride | +$01 | 1 | Program-bank byte offset, $00 setup, $02 active, $04 retire on next dispatch. | `07:84EB`, `07:8527`, `07:8579` |
| Primary actor at D, $40-byte stride | +$0A | 2 | The little-endian duplicate key is (subtype << 8) \| $02. Ordinary dispatch selects by the low byte only. | `80:DD20`, `07:8509`, `07:850C` |
| Primary actor at D, $40-byte stride | +$0B | 1 | Subtype indexes three byte arrays, one word array and a four-byte camera interval. No mask or bounds check occurs in this actor. | `07:852D`, `07:853A`, `07:854D`, `07:8563` |
| Primary actor at D, $40-byte stride | +$0C | 2 | Optional pointer to one association byte in bank $7E. Checked in both immediate and delayed release. | `02:D91B`, `02:D924` |
| Primary actor at D, $40-byte stride | +$10 | 1 | Constant $FF indexes the word at $7F81FE. The receiver field at +28 is separate. | `07:852B`, `04:BCB9`, `04:BCC0` |
| Primary actor at D, $40-byte stride | +$13 | 1 | Script count. The camera and subtype-zero checks precede the decrement. | `04:B99E`, `04:B94E`, `07:8567` |
| Primary actor at D, $40-byte stride | +$14 | 2 | Script position derived from a three-byte bank $3F directory entry, then a relative offset. | `04:B97C`, `04:B980`, `04:B99C` |
| Primary actor at D, $40-byte stride | +$16 | 1 | Directory selector, $D0 through $D6 and then $D0 again for index seven. | `07:8541`, `07:8544`, `04:B96E` |
| Primary actor at D, $40-byte stride | +$17 | 1 | Bit seven is a pending request. A record load sets it and the queue call consumes it, including when the first descriptor has zero length. | `04:B9A9`, `04:B9AD`, `04:BCAD`, `04:BCB1`, `04:BCE0` |
| Primary actor at D, $40-byte stride | +$18 | 1 | Cleared via the first parallel table in all eight verified rows. | `07:853C`, `07:853F` |
| Primary actor at D, $40-byte stride | +$28 | 1 | Set directly to $0F. This controller does not call the normal enemy stat loader or the hit scanners. | `07:8523` |
| Primary actor at D, $40-byte stride | +$31 | 2 | Relative-offset table base. Loaded from a DB 06 word array and later dereferenced in DB 05. | `07:8533`, `07:8536`, `04:BCCF`, `04:BCD1` |
| Low WRAM mirror | $1E5D | 2 | Unsigned camera X. The lower bound is inclusive and the upper bound is exclusive. Actor X and Y are absent from this comparison. | `07:8554`, `07:8557`, `07:855C` |
| Low WRAM mirror | $1F38 | 1 | Work byte, increased by each emitted length divided by two with truncation and byte wrap. Zero alone permits the subtype-zero update. | `07:8567`, `07:856A`, `04:BCEE`, `04:BCF1` |
| Data bank 06 | $BC6E | 32 | Eight successive rows of two unsigned camera bounds. The next known array begins at $BC8E. | `07:854F`, `07:8550`, `07:8557`, `07:855C` |
| Low WRAM mirror | $00A4 | 1 | Queue length in bytes. Empty bypasses the consumer clear of $1F38. | `08:8239`, `08:823B`, `08:8276`, `08:827A` |
| Successful admission, slot at X | +$0A | 2 | Adjacent ID and subtype from the seven-byte stage record. D later points at this same record during dispatch. | `80:DF5F`, `80:DF65`, `07:850C` |
| Successful admission, slot at X | +$0C | 2 | Offset of the associated bank $7E row. Release clears that row marker without erasing the stored pointer itself. | `80:DF7C`, `02:D91B`, `02:D924` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA33` | `11 FB` | `80` | `80:FB11` | `80:DD24` | ID $02 selects the short bank 80 bridge. |
| `07:84F0` | `F6 84` | `07` | `07:84F6` | `07:84ED` | State $00, initialization and duplicate check. |
| `07:84F2` | `4D 85` | `07` | `07:854D` | `07:84ED` | State $02, camera test and gated update. |
| `07:84F4` | `7C 85` | `07` | `07:857C` | `07:84ED` | State $04, release. |
| `3C:CE4B` | `6B CE` | `3C` | `3C:CE6B` | `80:DD8B` | Stage $00. index 5 at $3CCE91, subtype 2 at (2720,1152). |
| `3C:CE4F` | `10 D5` | `3C` | `3C:D510` | `80:DD8B` | Stage $02. index 68 at $3CD70E, subtype 3 at (3968,1152). index 93 at $3CD7CB, subtype 3 at (5248,640). index 100 at $3CD7FC, subtype 3 at (5248,896). |
| `3C:CE53` | `90 DC` | `3C` | `3C:DC90` | `80:DD8B` | Stage $04. index 81 at $3CDEEC, subtype 0 at (3968,1152). |
| `3C:CE59` | `88 E8` | `3C` | `3C:E888` | `80:DD8B` | Stage $07. index 20 at $3CE91E, subtype 4 at (1664,1920). |
| `3C:CE65` | `EC FA` | `3C` | `3C:FAEC` | `80:DD8B` | Stage $0D. index 1 at $3CFAF4, subtype 6 at (384,3712). index 21 at $3CFB8A, subtype 5 at (1920,2624). |
| `06:BC8E` | `0A 88` | `05` | `05:880A` | `07:8533` | Subtype 0. Camera X [$0E00, $1000), selector $D0, 1 matching static record(s). This word is loaded from bank 06 for later use in bank 05. |
| `3F:8270` | `47 DB 3F` | encoded | `3F:DB47` | `04:B97C` | Selector $D0. Low word at $04B97C and separate bank byte at $04B984. |
| `06:BC90` | `8A 87` | `05` | `05:878A` | `07:8533` | Subtype 1. Camera X [$0000, $2000), selector $D1, no matching placement in the supplied index. This word is loaded from bank 06 for later use in bank 05. |
| `3F:8273` | `D7 DB 3F` | encoded | `3F:DBD7` | `04:B97C` | Selector $D1. Low word at $04B97C and separate bank byte at $04B984. |
| `06:BC92` | `6A 87` | `05` | `05:876A` | `07:8533` | Subtype 2. Camera X [$0A00, $1A00), selector $D2, 1 matching static record(s). This word is loaded from bank 06 for later use in bank 05. |
| `3F:8276` | `ED DB 3F` | encoded | `3F:DBED` | `04:B97C` | Selector $D2. Low word at $04B97C and separate bank byte at $04B984. |
| `06:BC94` | `CA 87` | `05` | `05:87CA` | `07:8533` | Subtype 3. Camera X [$0F00, $1500), selector $D3, 3 matching static record(s). This word is loaded from bank 06 for later use in bank 05. |
| `3F:8279` | `FD DB 3F` | encoded | `3F:DBFD` | `04:B97C` | Selector $D3. Low word at $04B97C and separate bank byte at $04B984. |
| `06:BC96` | `3A 88` | `05` | `05:883A` | `07:8533` | Subtype 4. Camera X [$0500, $0900), selector $D4, 1 matching static record(s). This word is loaded from bank 06 for later use in bank 05. |
| `3F:827C` | `13 DC 3F` | encoded | `3F:DC13` | `04:B97C` | Selector $D4. Low word at $04B97C and separate bank byte at $04B984. |
| `06:BC98` | `5A 88` | `05` | `05:885A` | `07:8533` | Subtype 5. Camera X [$0600, $0B00), selector $D5, 1 matching static record(s). This word is loaded from bank 06 for later use in bank 05. |
| `3F:827F` | `23 DC 3F` | encoded | `3F:DC23` | `04:B97C` | Selector $D5. Low word at $04B97C and separate bank byte at $04B984. |
| `06:BC9A` | `60 88` | `05` | `05:8860` | `07:8533` | Subtype 6. Camera X [$0100, $0800), selector $D6, 1 matching static record(s). This word is loaded from bank 06 for later use in bank 05. |
| `3F:8282` | `76 DD 3F` | encoded | `3F:DD76` | `04:B97C` | Selector $D6. Low word at $04B97C and separate bank byte at $04B984. |
| `06:BC9C` | `0A 88` | `05` | `05:880A` | `07:8533` | Subtype 7. Camera X [$0E00, $1000), selector $D0, no matching placement in the supplied index. Matches row zero in all five arrays but bypasses its work-byte test. This word is loaded from bank 06 for later use in bank 05. |
| `80:FB12` | `EB 84 07` | encoded | `07:84EB` | `80:FB11` | Preserve the actor direct page and enter $0784EB. |
| `07:8511` | `17 D9 02` | encoded | `02:D917` | `07:8510` | A match immediately releases the current record. Neither position nor event identity is compared. |
| `07:854A` | `67 B9 04` | encoded | `04:B967` | `07:8549` | Initialize via tail transfer. No camera or queue test on this path. |
| `07:856E` | `4A B9 04` | encoded | `04:B94A` | `07:856D` | Advance the script first. Its pending flag can change on this call. |
| `07:8572` | `A2 BC 04` | encoded | `04:BCA2` | `07:8571` | Transfer to the normal queue service. A call by itself does not guarantee an emitted entry. |
| `07:857D` | `17 D9 02` | encoded | `02:D917` | `07:857C` | Transfer to the same release service as the duplicate branch, this time with byte A and X. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Ordinary primary dispatch shown through the bank 80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20          ; Snapshot the integer coordinates with word A.
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Retain previous X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Retain previous Y.
80:DD1A  16   8   SEP #$20          ; Return to byte A. X is already narrow.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear only bit seven of the submission byte.
80:DD20   8   8   LDA $0A           ; Read actor ID, independently of the subtype.
80:DD22   8   8   ASL A             ; Index the word table by twice the ID.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; ID $02 selects $80FA33 using the program bank.
```

### 80:FB11

Long-call bridge to bank 07.

```asm
; Source    M   X   Instruction       Interpretation
80:FB11   8   8   JSL $0784EB       ; Preserve the actor direct page and enter $0784EB.
80:FB15   8   8   RTS               ; Short return. Ordinary updates return X8. Release paths can return X16 without affecting the RTS encoding.
```

### 07:84EB

Dispatch by an unscaled outer state byte.

```asm
; Source    M   X   Instruction       Interpretation
07:84EB   8   8   LDX $01           ; Read +01 as a byte offset.
07:84ED   8   8   JMP ($84F0,X)     ; Tail jump through three program-bank words. No local state bounds check.
```

### 07:84F6

Initialize only if no other occupied slot has the same ID and subtype.

```asm
; Source    M   X   Instruction       Interpretation
07:84F6   8   8   REP #$30          ; Both registers become words. Two adjacent bytes participate in each comparison.
07:84F8  16  16   LDX #$0D18        ; Start at primary record zero.
07:84FB  16  16   LDA $0000,X       ; Test the entire +00,+01 word, including the candidate mode.
07:84FE  16  16   BEQ $07:8514      ; Skip a zero word.
07:8500  16  16   TDC               ; Transfer this record address from D.
07:8501  16  16   STA $0000         ; Save it to absolute scratch.
07:8504  16  16   CPX $0000         ; Compare candidate address to self.
07:8507  16  16   BEQ $07:8514      ; Ignore this slot.
07:8509  16  16   LDA $000A,X       ; Read candidate +0A and +0B together.
07:850C  16  16   CMP $0A           ; Compare against this ID and subtype as one little-endian word.
07:850E  16  16   BNE $07:8514      ; A different subtype is permitted even for the same ID.
07:8510  16  16   JML $02D917       ; A match immediately releases the current record. Neither position nor event identity is compared.
```

### 07:8514

Finish the pool scan and configure the subtype without the ordinary enemy initializer.

```asm
; Source    M   X   Instruction       Interpretation
07:8514  16  16   TXA
07:8515  16  16   CLC
07:8516  16  16   ADC #$0040        ; Advance exactly one $40-byte slot.
07:8519  16  16   TAX
07:851A  16  16   CMP #$10D8        ; Exclude $10D8. The last record is $1098.
07:851D  16  16   BCC $07:84FB      ; Inspect all fifteen records, including higher addresses.
07:851F  16  16   SEP #$30          ; Restore byte widths when no match remains.
07:8521   8   8   LDA #$0F
07:8523   8   8   STA $28           ; Set receiver field $0F without requesting a collision scan here.
07:8525   8   8   LDA #$02
07:8527   8   8   STA $01           ; Advance outer state to two.
07:8529   8   8   LDA #$FF
07:852B   8   8   STA $10           ; Use $FF as the table selector consumed by $04BCA2.
07:852D   8   8   LDA $0B           ; Load subtype.
07:852F   8   8   ASL A             ; Double it for a word index.
07:8530   8   8   TAX
07:8531   8   8   REP #$20          ; Widen A only.
07:8533  16   8   LDA $BC8E,X       ; Read $06BC8E plus twice the subtype under normal DB 06.
07:8536  16   8   STA $31           ; Keep the bank 05 relative-offset table base in +31.
07:8538  16   8   SEP #$20          ; Restore byte A.
07:853A   8   8   LDX $0B           ; Index the three byte arrays directly.
07:853C   8   8   LDA $BC56,X       ; Read the parameter array, zero in all eight rows.
07:853F   8   8   STA $18           ; Set +18.
07:8541   8   8   LDA $BC5E,X       ; Read the selector at $06BC5E plus subtype.
07:8544   8   8   STA $16           ; Set +16.
07:8546   8   8   LDA $BC66,X       ; Read the initial script selector, zero in these rows.
07:8549   8   8   JML $04B967       ; Initialize via tail transfer. No camera or queue test on this path.
```

### 07:854D

Test camera X before the subtype-zero queue gate.

```asm
; Source    M   X   Instruction       Interpretation
07:854D   8   8   LDA $0B           ; Read subtype, not actor position.
07:854F   8   8   ASL A             ; Double byte index.
07:8550   8   8   ASL A             ; Double it again for four-byte rows.
07:8551   8   8   TAX
07:8552   8   8   REP #$20          ; Widen only A.
07:8554  16   8   LDA $1E5D         ; Load absolute camera X word.
07:8557  16   8   CMP $BC6E,X       ; Compare unsigned against inclusive lower bound.
07:855A  16   8   BCC $07:8575      ; Below the window queues retirement.
07:855C  16   8   CMP $BC70,X       ; Compare against exclusive upper bound.
07:855F  16   8   BCS $07:8575      ; Equal or above also queues retirement.
07:8561  16   8   SEP #$20          ; Narrow A for the per-subtype gate.
07:8563   8   8   LDA $0B
07:8565   8   8   BNE $07:856D      ; Nonzero subtype bypasses the work-byte test.
07:8567   8   8   LDA $1F38         ; Subtype zero reads the entire $1F38 byte.
07:856A   8   8   BEQ $07:856D      ; Only zero advances subtype zero.
07:856C   8   8   RTL               ; Return without timer decrement or queue call. For the stage $04 subtype-zero record, camera $0FFF and work one take this path. Camera $1000 with the same work value selects state four before the gate.
```

### 07:856D

Eligible in-window update.

```asm
; Source    M   X   Instruction       Interpretation
07:856D   8   8   JSL $04B94A       ; Advance the script first. Its pending flag can change on this call.
07:8571   8   8   JML $04BCA2       ; Transfer to the normal queue service. A call by itself does not guarantee an emitted entry.
```

### 07:8575

Out-of-window update.

```asm
; Source    M   X   Instruction       Interpretation
07:8575  16   8   SEP #$20          ; Both unsigned rejects arrive with word A.
07:8577   8   8   LDA #$04
07:8579   8   8   STA $01           ; Set outer state four without clearing occupancy.
07:857B   8   8   RTL               ; Release is deferred until this actor is dispatched again.
```

### 07:857C

Release dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:857C   8   8   JML $02D917       ; Transfer to the same release service as the duplicate branch, this time with byte A and X.
```

### 02:D917

Common release normalizes widths from both entry paths.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20          ; Force byte A. The duplicate path enters with both registers wide.
02:D919   8   8   REP #$10          ; Force word X.
02:D91B   8  16   LDX $0C           ; Fetch optional +0C association pointer.
02:D91D   8  16   BEQ $02:D928      ; Skip external clear for a null pointer.
02:D91F   8  16   PHB               ; Save DB.
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Select WRAM bank $7E.
02:D924   8  16   STZ $0000,X       ; Clear the associated WRAM event byte, allowing a later proximity check to claim the row again.
02:D927   8  16   PLB               ; Restore DB.
02:D928   8  16   REP #$20          ; Widen A.
02:D92A  16  16   STZ $00           ; Clear occupancy and mode.
02:D92C  16  16   STZ $02           ; Clear +02 and +03.
02:D92E  16  16   STZ $0E           ; Clear +0E and +0F.
02:D930  16  16   SEP #$20          ; Return with byte A and word indices.
02:D932   8  16   RTL
```

### 04:B94A

Per-update timer gate reached only when eligible.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP               ; Preserve status.
04:B94B   8   8   PHB               ; Preserve data bank.
04:B94C   8   8   SEP #$30          ; Force bytes.
04:B94E   8   8   DEC $13           ; Decrement +13, including wrap from zero.
04:B950   8   8   BNE $04:B9AF      ; A nonzero count returns through $04B9AF without loading a new record.
```

### 04:B96E

Shared initializer uses this actor selector to address a three-byte directory.

```asm
; Source    M   X   Instruction       Interpretation
04:B96E  16  16   LDA $16           ; Both registers are wide after $04B969. Read +16.
04:B970  16  16   AND #$00FF        ; Keep only its low byte.
04:B973  16  16   STA $000C         ; Save it for multiplication by three.
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C         ; Add to twice the selector.
04:B97B  16  16   TAX
04:B97C  16  16   LDA $3F8000,X     ; Load directory word, e.g. $3F8270 for $D0.
04:B980  16  16   STA $14           ; Retain the offset.
04:B982  16  16   SEP #$20          ; Narrow A.
04:B984   8  16   LDA $3F8002,X     ; Read the pointer bank byte.
04:B988   8  16   PHA
04:B989   8  16   PLB               ; Install it for the subsequent script-zero lookup. The common return restores DB and status.
```

### 04:B99C

Record load sets the bit tested by the queue service.

```asm
; Source    M   X   Instruction       Interpretation
04:B99C   8   8   LDA ($14)         ; Read the new count.
04:B99E   8   8   STA $13           ; Store it at +13.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y       ; Read the next byte.
04:B9A4   8   8   STA $0F           ; Store flags at +0F.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y       ; Read the third byte.
04:B9A9   8   8   STA $17           ; Install +17.
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Set the pending bit. The shared PLB, PLP and RTL exit restores caller state.
```

### 04:BCAB

What happens to a pending request when $078571 is reached.

```asm
; Source    M   X   Instruction       Interpretation
04:BCAB   8   8   LDA $17           ; Normal entry has cleared the destination bias. Read +17.
04:BCAD   8   8   BPL $04:BC93      ; Bit seven clear returns immediately through $04BC93.
04:BCAF   8   8   AND #$7F          ; Strip the pending bit.
04:BCB1   8   8   STA $17           ; Consume the flag before looking up the first length.
04:BCB3   8   8   PEA $0605         ; Push $0605. Pulls select DB 05 for the lookup and 06 for the return.
04:BCB6   8   8   PLB               ; Switch to bank 05.
04:BCB7   8   8   REP #$30          ; Widen both registers.
04:BCB9  16  16   LDA $10
04:BCBB  16  16   AND #$00FF        ; Mask selector +10, here $FF.
04:BCBE  16  16   ASL A             ; Double it to $01FE.
04:BCBF  16  16   TAX
04:BCC0  16  16   LDA $7F8000,X     ; Read a base word at $7F81FE for this controller.
04:BCC4  16  16   STA $0000         ; Retain it for descriptor service.
04:BCC7  16  16   LDA $17
04:BCC9  16  16   AND #$00FF        ; Mask +17 to a byte.
04:BCCC  16  16   ASL A             ; Double the index.
04:BCCD  16  16   TAY
04:BCCE  16  16   CLC
04:BCCF  16  16   LDA ($31),Y       ; Read the offset through actor +31 in DB 05.
04:BCD1  16  16   ADC $31           ; Add to the table base for the descriptor address.
04:BCD3  16  16   TAX
```

### 04:BCDD

The responsible writer of the work byte sampled by subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
04:BCDD   8  16   LDA $0000,X       ; Y has the byte cursor and X the descriptor address. Read its initial length.
04:BCE0   8  16   BEQ $04:BD4C      ; Zero exits without increasing work even though the pending flag was consumed.
04:BCE2   8  16   SEP #$20
04:BCE4   8  16   LDA #$80
04:BCE6   8  16   STA $0500,Y       ; Set the descriptor marker.
04:BCE9   8  16   LDA $0000,X       ; Read the current length.
04:BCEC   8  16   LSR A             ; Divide the unsigned byte by two.
04:BCED   8  16   CLC
04:BCEE   8  16   ADC $1F38         ; Add the previous work byte with carry clear.
04:BCF1   8  16   STA $1F38         ; Store modulo 256. A later subtype-zero actor tests this exact byte.
```

### 80:DD7E

Event stream lookup before proximity admission.

```asm
; Source    M   X   Instruction       Interpretation
80:DD7E  16   8   SEP #$30          ; Use byte registers for bank and stage selection.
80:DD80   8   8   LDA #$3C
80:DD82   8   8   PHA
80:DD83   8   8   PLB               ; Install DB $3C.
80:DD84   8   8   LDA $1FAE         ; Read stage.
80:DD87   8   8   ASL A             ; Convert stage to a byte index into the word table.
80:DD88   8   8   TAX
80:DD89   8   8   REP #$20          ; Widen A only.
80:DD8B  16   8   LDA $CE4B,X       ; Fetch a stream address in bank $3C. Five source streams contain this type and ID.
80:DD8E  16   8   STA $10           ; Store in loader scratch, distinct from the later primary actor record.
```

### 08:8239

Queue consumer gate, ROM source for relocated $7E2239.

Executed from `7E:2239` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8239  7E:2239   8   8   LDA $A4           ; Read descriptor byte cursor.
08:823B  7E:223B   8   8   BEQ $08:827F      ; Zero bypasses the loop and its work-byte clear.
```

### 08:8276

Queue consumer completion, ROM source for relocated $7E2276.

Executed from `7E:2276` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8276  7E:2276   8   8   CPX $A4           ; Compare processed byte offset with the cursor.
08:8278  7E:2278   8   8   BNE $08:8249      ; Continue until equal.
08:827A  7E:227A   8   8   STZ $A4           ; Clear the byte cursor.
08:827C  7E:227C   8   8   STZ $1F38         ; Clear the work byte tested by subtype zero after a nonempty drain.
```

### 80:DF5C

Successful admission supplies the two-byte identity and the association used at release.

```asm
; Source    M   X   Instruction       Interpretation
80:DF5C   8  16   LDA ($18),Y       ; Source +3 is the ID, with DB $3C, Y three and X the allocated base.
80:DF5E   8  16   INY
80:DF5F   8  16   STA $000A,X       ; Write slot +0A.
80:DF62   8  16   LDA ($18),Y       ; Source +4 is the subtype.
80:DF64   8  16   INY
80:DF65   8  16   STA $000B,X       ; Write slot +0B. The pair is later compared together.
80:DF68   8  16   LDA ($18),Y       ; Read X low byte.
80:DF6A   8  16   INY
80:DF6B   8  16   STA $0005,X       ; Store slot +05.
80:DF6E   8  16   LDA ($18),Y       ; Read packed high byte.
80:DF70   8  16   AND #$1F          ; Keep five bits to form a 13-bit X position.
80:DF72   8  16   STA $0006,X       ; Write slot +06.
80:DF75   8  16   INC $0000,X       ; Activate the record.
80:DF78   8  16   REP #$20          ; Switch A to word width.
80:DF7A  16  16   LDA $14           ; Read the compact WRAM row address.
80:DF7C  16  16   STA $000C,X       ; Set slot +0C. The release clear uses this WRAM address.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/X3DynamicSpriteTiles.cs`
- `docs/parity/native-code/x3/x3-service-04bca2.md`
- `docs/parity/native-code/x3/x3-service-7e219d.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/LevelWriter.Animations.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/02.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/13.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp/Engine/BaseEngine.cs`

## Open questions

- Stage numbers are hexadecimal and event indices decimal. The eight verified placements do not prove concurrent allocation, camera admission or visible output. With two uninitialized matches already present, the first one examined can free itself before the next runs. Confirm actual allocation order on stage $02 before treating this as a fixed survivor rule.
- The three subtype-three placements in stage $02 have different positions but the same duplicate key. Stage $0D indices 1 and 21 have different keys. Their camera intervals overlap at [$0600, $0800), so this local test alone does not exclude simultaneous activity.
- The spans between the observed table starts support eight rows. No local guard rejects other byte values. Only subtypes 0, 2, 3, 4, 5 and 6 appear in the supplied placement index. The special rule for subtype zero cannot be inferred from a shared script selector.
- The five primary packages also contain all eight matching original_object entities with no game override. StageObjectEnabled admits this ID. LevelEntityLoader calls BaseEngine.AddObjectEvent, which can delegate to the active content registry. The fallback $02 case is restricted to X1. The type-one $33 palette branch in LevelWriter.Animations uses another dispatch family. A provider for X3 ID $02 remains unconfirmed. The generic fallback returns null.
- Static controller evidence only. Other producers and scheduler gates can change $1F38 between updates. This review does not identify a specific visual effect or validate screen output, script duration or runtime transfer contention.
- X3DynamicSpriteTiles accepts graphics IDs 0 through 254. Passing +10 directly as that argument would reject $FF. Its table-relative list arithmetic agrees with the DB 05 lookup. This comparison does not establish how native $7F81FE is populated or require a particular managed representation.
