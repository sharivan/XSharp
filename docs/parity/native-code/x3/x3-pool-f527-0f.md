# X3 — ID 0F trail history, allocation order and termination

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The local $F527 effect directory maps ID $0F to $018578. The 1,637 event records contain no direct placement. Weapon $1C and the shared $1F and $20 handler contain distinct generators. Both try subtype one before zero, but their initial occupancy differs. The sampler reads positions eight and twelve bytes behind a wrapping write cursor in bank $7F. It tests X alone against $FFFF. A normal Ray travel exit writes a live pair and then leaves the cursor unchanged for one more pass. This differs from beginning the managed missing-sample countdown immediately. Ordinary caller widths are M8 X8 and absolute data normally uses DB 06.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Family one small record at D, $20-byte stride | +$00 | 1 | Initially assigned by the constructor. First dispatch promotes it to $88 for subsequent alternate passes. | `01:857E`, `80:DB34`, `80:DB38` |
| Family one small record at D, $20-byte stride | +$01 | 1 | Zero enters setup once. All nonzero modes go straight to position sampling. | `01:8578`, `01:857A`, `01:8580` |
| Family one small record at D, $20-byte stride | +$0A | 1 | ID $0F in the small-record table. Its meaning is local to this pool. | `80:DB17`, `80:DB3E` |
| Family one small record at D, $20-byte stride | +$0B | 1 | High nibble selects initialization. Only the low nibble survives to choose the sample delay. | `01:858D`, `01:858F`, `01:85AA`, `01:85B5`, `01:85BB` |
| Family one small record at D, $20-byte stride | +$0C | 2 | Raw low-WRAM parent address. Native sampler does not verify its ID or active marker. | `01:85C2`, `01:85C4` |
| Family one small record at D, $20-byte stride | +$1A | 2 | Copied parent buffer base, used for both coordinate reads in bank $7F. | `01:85D6`, `01:85ED` |
| Family one small record at D, $20-byte stride | +$05 | 2 | Integer X from a sample. $FFFF takes the branch before this store. | `01:85D8`, `01:85DB`, `01:85E9` |
| Family one small record at D, $20-byte stride | +$08 | 2 | Integer Y stored only for a nonterminal X word. | `01:85ED`, `01:85EF` |
| Family one small record at D, $20-byte stride | +$10 | 1 | Common selector $FF. | `01:8587` |
| Family one small record at D, $20-byte stride | +$12 | 1 | Submission selector two. | `01:858B`, `01:85F8` |
| Family one small record at D, $20-byte stride | +$16 | 1 | Selector $0D or $3A depending on the original argument high nibble. | `01:8597`, `01:85A6` |
| Family one small record at D, $20-byte stride | +$18 | 1 | Explicitly zeroed on the low route. The alternative preserves the constructor value. | `01:8593`, `01:85A6` |
| Data bank 06 | $B7DA | 4 | Two signed word offsets reached from the verified two-child constructors. No local bound check guards other subtypes. | `01:85C0`, `01:85CB` |
| Low WRAM mirror | $0A82 | 1 | Shared active count. Incremented when a mode-zero slot first runs and decremented on sentinel X. Neither operation is saturated. | `01:8582`, `01:85E0` |
| Parent weapon at D | +$39 | 2 | Bank $7F base of a 128-byte region. Both constructors copy it into the small record. | `01:A3AA`, `01:C736`, `01:A3C3`, `01:A355` |
| Parent weapon at D | +$3D | 1 | Next free byte offset. Normal writes advance by four and wrap with $7F. | `01:A351`, `01:A366`, `01:A383`, `01:85C4` |
| Shared history in bank 7F | +$00 | 128 | 32 pairs of integer X and Y words. Four-byte alignment keeps Y within the final pair, since the latest possible X offset is 124. | `01:A3C3`, `01:A355`, `01:A35B`, `01:85D6`, `01:85ED` |
| Family one small record at D, $20-byte stride | +$11 | 1 | Parent flags copied at allocation in both paths. | `01:A39D`, `01:C722` |
| Ray owner | +$38 | 1 | History-claim mask. The matching index addresses one $80-byte buffer from $7FB800. | `01:A2AD`, `01:A2BF` |
| Low WRAM mirror | $1F64 | 1 | Claim mask consulted for Ray history assignment. No such mask test appears in the second constructor. | `01:A338`, `01:A347` |
| Family one small record at D, $20-byte stride | +$0B | 1 | The two verified constructor pairs supply one and zero, or $11 and $10. Both ultimately index the same two offset words. | `01:A3A1`, `01:C72D`, `01:85B5` |
| Ray owner | +$37 | 1 | Drain delay. The first setup visit loads eight and no sentinel. Seven nonzero decrements write a sentinel before releasing the claim. | `01:A31A`, `01:A31D`, `01:A321`, `01:A329` |
| Alternate weapon | +$0B | 1 | Subtype zero skips trail setup. Otherwise the low byte minus one indexes the same 128-byte history regions. | `01:C5E8`, `01:C5EF`, `01:C5FF`, `01:C6BC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5FB` | `78 85 01` | encoded | `01:8578` | `80:F5FA` | Call bank 01 with the current small record in D. |
| `80:F545` | `FA F5` | `80` | `80:F5FA` | `80:DB1B` | Bank 80 directory base $F527 plus $1E. Alternate dispatch uses the same slot. |
| `01:859F` | `67 B9 04` | encoded | `04:B967` | `01:859E` | Initialize script. |
| `01:85B0` | `67 B9 04` | encoded | `04:B967` | `01:85AF` | Initialize script. |
| `80:DB4C` | `36 D6 02` | encoded | `02:D636` | `80:DB4B` | Otherwise submit without advancing a script. |
| `01:85E6` | `28 D9 02` | encoded | `02:D928` | `01:85E5` | Transfer to the word-clear service with X16. |
| `01:85F5` | `4A B9 04` | encoded | `04:B94A` | `01:85F4` | Advance script before submission. |
| `01:85F9` | `36 D6 02` | encoded | `02:D636` | `01:85F8` | Tail-transfer to the camera service. |
| `01:A38C` | `59 D8 02` | encoded | `02:D859` | `01:A38B` | Search the small pool, preserving loop index Y. |
| `01:C713` | `59 D8 02` | encoded | `02:D859` | `01:C712` | Use the same $1818 allocator. |
| `80:F881` | `43 A2 01` | encoded | `01:A243` | `80:F880` | Enter bank 01. |
| `80:F890` | `4D C5 01` | encoded | `01:C54D` | `80:F88F` | Both IDs enter the same controller. |
| `80:F7E0` | `80 F8` | `80` | `80:F880` | `80:DC03` | Weapon ID $1C. |
| `80:F7E6` | `8F F8` | `80` | `80:F88F` | `80:DC03` | Weapon ID $1F. |
| `80:F7E8` | `8F F8` | `80` | `80:F88F` | `80:DC03` | Weapon ID $20. |
| `01:A2AB` | `31 A3` | `01` | `01:A331` | `01:A2AA` | Obtain mask A and index Y. |
| `01:A2C2` | `B7 A3` | `01` | `01:A3B7` | `01:A2C1` | Fill the history with $7F00 words. The routine explicitly returns byte A and X. |
| `01:A2C5` | `86 A3` | `01` | `01:A386` | `01:A2C4` | Attempt the far and near records in that order. |
| `01:A2C8` | `36 D6 02` | encoded | `02:D636` | `01:A2C7` | Continue to submission even if the pool is full. |
| `01:A2D0` | `8E D7 02` | encoded | `02:D78E` | `01:A2CF` | Integrate velocity. |
| `01:A2DA` | `4B A3` | `01` | `01:A34B` | `01:A2D9` | Append the current position on either route. |
| `01:A2DD` | `36 D6 02` | encoded | `02:D636` | `01:A2DC` | Tail-call submission. |
| `01:C602` | `B7 A3` | `01` | `01:A3B7` | `01:C601` | Fill the buffer, returning A8 X8. |
| `01:C605` | `0D C7` | `01` | `01:C70D` | `01:C604` | Try the high-nibble pair. |
| `01:A2A7` | `67 B9 04` | encoded | `04:B967` | `01:A2A6` | Set initial script three. |
| `01:C599` | `67 B9 04` | encoded | `04:B967` | `01:C598` | Initialize the script. |
| `01:C5A3` | `A2 BC 04` | encoded | `04:BCA2` | `01:C5A2` | Request transfer. |
| `01:C5B0` | `A4 8C 01` | encoded | `01:8CA4` | `01:C5AF` | Run direction helper with byte A. |
| `01:C5B9` | `A4 8C 01` | encoded | `01:8CA4` | `01:C5B8` | Apply the same helper. |
| `01:C5D1` | `A4 8C 01` | encoded | `01:8CA4` | `01:C5D0` | Apply direction helper to speed word. |
| `01:A248` | `54 A2` | `01` | `01:A254` | `01:A245` | Byte offset $00, initialize. |
| `01:A24A` | `CB A2` | `01` | `01:A2CB` | `01:A245` | Byte offset $02, write live samples. |
| `01:A24C` | `E0 A2` | `01` | `01:A2E0` | `01:A245` | Byte offset $04, impact. |
| `01:A24E` | `E0 A2` | `01` | `01:A2E0` | `01:A245` | Byte offset $06, impact alias. |
| `01:A250` | `E0 A2` | `01` | `01:A2E0` | `01:A245` | Byte offset $08, impact alias. |
| `01:A252` | `0A A3` | `01` | `01:A30A` | `01:A245` | Byte offset $0A, drain. |
| `01:A2EB` | `67 B9 04` | encoded | `04:B967` | `01:A2EA` | Initialize script six. |
| `01:A2EF` | `69 A3` | `01` | `01:A369` | `01:A2EE` | Append one terminal pair. |
| `01:A2F2` | `36 D6 02` | encoded | `02:D636` | `01:A2F1` | Submit. |
| `01:A2F6` | `4A B9 04` | encoded | `04:B94A` | `01:A2F5` | Advance script. |
| `01:A304` | `69 A3` | `01` | `01:A369` | `01:A303` | In either case append a terminal pair. |
| `01:A307` | `36 D6 02` | encoded | `02:D636` | `01:A306` | Submit. |
| `01:A322` | `69 A3` | `01` | `01:A369` | `01:A321` | The seven positive counts append terminal pairs. |
| `01:A32E` | `33 D9 02` | encoded | `02:D933` | `01:A32D` | Release the weapon on the next call. |
| `01:C553` | `5F C5` | `01` | `01:C55F` | `01:C54F` | Byte offset $00, initialize. |
| `01:C555` | `10 C6` | `01` | `01:C610` | `01:C54F` | Byte offset $02, move. |
| `01:C557` | `66 C6` | `01` | `01:C666` | `01:C54F` | Byte offset $04, impact. |
| `01:C559` | `0A C6` | `01` | `01:C60A` | `01:C54F` | Byte offset $06, restart. |
| `01:C55B` | `66 C6` | `01` | `01:C666` | `01:C54F` | Byte offset $08, impact alias. |
| `01:C55D` | `A8 C6` | `01` | `01:C6A8` | `01:C54F` | Byte offset $0A, drain. |
| `01:C62B` | `C2 D7 02` | encoded | `02:D7C2` | `01:C62A` | Integrate acceleration and position. |
| `01:C62F` | `4A B9 04` | encoded | `04:B94A` | `01:C62E` | Advance script. |
| `01:C639` | `A2 BC 04` | encoded | `04:BCA2` | `01:C638` | Request pending transfer. |
| `01:C63D` | `36 D6 02` | encoded | `02:D636` | `01:C63C` | Refresh submission. |
| `01:C652` | `56 C6` | `01` | `01:C656` | `01:C642` | Byte offset $00, periodic request. |
| `01:C654` | `63 C6` | `01` | `01:C663` | `01:C642` | Byte offset $02, live position writer. |
| `01:C65E` | `CD C6` | `01` | `01:C6CD` | `01:C65D` | Attempt the separate effect routine. |
| `01:C664` | `4B A3` | `01` | `01:A34B` | `01:C663` | Tail jump to the same live-history writer used by Ray Splasher. |
| `01:C6A5` | `69 A3` | `01` | `01:A369` | `01:C6A4` | Write a terminal pair. |
| `01:C6AD` | `B1 C6` | `01` | `01:C6B1` | `01:C6AA` | Byte offset $00, arm. |
| `01:C6AF` | `BA C6` | `01` | `01:C6BA` | `01:C6AA` | Byte offset $02, count down. |
| `01:C6BF` | `69 A3` | `01` | `01:A369` | `01:C6BE` | Other subtypes append a terminal pair before decrementing. |
| `01:C6C9` | `33 D9 02` | encoded | `02:D933` | `01:C6C8` | Release the weapon slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F5FA

Family one ID $0F bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F5FA   8   8   JSL $018578       ; Call bank 01 with the current small record in D.
80:F5FE   8   8   RTS               ; Return to the short scheduler call.
```

### 80:DB07

Ordinary small-record scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20          ; Select word A.
80:DB09  16   8   LDA #$1818        ; Begin at $1818.
80:DB0C  16   8   TCD               ; Use the current scan address as direct page.
80:DB0D  16   8   SEP #$30          ; Narrow both registers.
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; Skip a zero active byte.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear only submission bit seven.
80:DB17   8   8   LDA $0A           ; Read local family ID.
80:DB19   8   8   ASL A             ; Double for word indexing.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Call table in program bank 80. ID $0F selects $80F545.
```

### 80:DB1E

Ordinary stride.

```asm
; Source    M   X   Instruction       Interpretation
80:DB1E   8   8   REP #$21          ; Widen A and clear carry.
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020        ; Add $20 to the current direct page.
80:DB24  16   8   CMP #$1D18        ; Exclude $1D18, giving forty records.
80:DB27  16   8   BCC $80:DB0C      ; Continue before that boundary.
80:DB29  16   8   SEP #$30          ; Restore byte registers.
80:DB2B   8   8   RTS
```

### 80:DB2C

Alternate scheduler also reaches this object.

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818        ; Select the same pool.
80:DB31  16   8   TCD               ; Transfer the slot to D.
80:DB32  16   8   SEP #$30          ; Force bytes.
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F      ; Skip empty records.
80:DB38   8   8   BPL $80:DB47      ; Positive occupancy takes the submission-only path. This controller writes a negative byte.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E           ; Clear submission bit seven.
80:DB3E   8   8   LDA $0A           ; Read local ID.
80:DB40   8   8   ASL A             ; Double it.
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Use the same word entry as $80DB1B.
80:DB45   8   8   BRA $80:DB4F      ; Join the stride.
```

### 01:8578

One-time setup with a zero high nibble.

```asm
; Source    M   X   Instruction       Interpretation
01:8578   8   8   LDX $01           ; Read +01.
01:857A   8   8   BNE $01:85B9      ; Nonzero goes directly to the wide sampling code.
01:857C   8   8   LDA #$88
01:857E   8   8   STA $00           ; Write $88, allowing the alternate pass to run this actor.
01:8580   8   8   INC $01           ; Advance mode zero to one.
01:8582   8   8   INC $0A82         ; Increment the shared count once.
01:8585   8   8   LDA #$FF
01:8587   8   8   STA $10           ; Set +10 to $FF.
01:8589   8   8   LDA #$02
01:858B   8   8   STA $12           ; Set submission selector two.
01:858D   8   8   LDA $0B
01:858F   8   8   AND #$F0          ; Test high nibble of +0B.
01:8591   8   8   BNE $01:85A4      ; Any nonzero high nibble selects alternate setup.
01:8593   8   8   STZ $18           ; Clear +18 on this route.
01:8595   8   8   LDA #$0D
01:8597   8   8   STA $16           ; Set selector $0D.
01:8599   8   8   LDA #$04
01:859B   8   8   CLC
01:859C   8   8   ADC $0B           ; Initial script is four plus the subtype.
01:859E   8   8   JSL $04B967       ; Initialize script.
01:85A2   8   8   BRA $01:85B7      ; Join the sample path on this same update.
```

### 01:85A4

One-time setup with any high subtype bit.

```asm
; Source    M   X   Instruction       Interpretation
01:85A4   8   8   LDA #$3A
01:85A6   8   8   STA $16           ; Use selector $3A. This local path leaves +18 unchanged.
01:85A8   8   8   LDA $0B
01:85AA   8   8   AND #$0F          ; Retain low nibble.
01:85AC   8   8   CLC
01:85AD   8   8   ADC #$03          ; Add three for the initial script.
01:85AF   8   8   JSL $04B967       ; Initialize script.
01:85B3   8   8   LDA #$F0
01:85B5   8   8   TRB $0B           ; Strip all high subtype bits in the record.
01:85B7   8   8   REP #$20          ; Widen A for both initialization paths.
```

### 80:DB47

Alternate pass skips the controller for nonnegative active bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E
80:DB49   8   8   BPL $80:DB4F      ; Skip even submission when +0E has no high bit.
80:DB4B   8   8   JSL $02D636       ; Otherwise submit without advancing a script.
80:DB4F   8   8   REP #$21          ; Use word A and clear carry.
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020        ; Advance by $20.
80:DB55  16   8   CMP #$1D18        ; Compare with the same exclusive end.
80:DB58  16   8   BCC $80:DB31      ; Loop to the TCD instruction.
80:DB5A  16   8   SEP #$30          ; Restore byte widths.
80:DB5C   8   8   RTS
```

### 01:85B9

Calculate one position offset or consume the end marker.

```asm
; Source    M   X   Instruction       Interpretation
01:85B9   8   8   REP #$30          ; Set word A and indices. Repeated calls arrive with byte A, initialization with word A.
01:85BB  16  16   LDA $0B
01:85BD  16  16   AND #$00FF        ; Use only the normalized subtype.
01:85C0  16  16   ASL A             ; Double it for a word offset.
01:85C1  16  16   TAY
01:85C2  16  16   LDX $0C           ; Follow the parent record pointer.
01:85C4  16  16   LDA $003D,X       ; Read at parent +3D.
01:85C7  16  16   AND #$00FF        ; Discard the adjacent byte.
01:85CA  16  16   CLC
01:85CB  16  16   ADC $B7DA,Y       ; Add a signed word from DB $06B7DA. Indices zero and one give -8 and -12 bytes.
01:85CE  16  16   AND #$007F        ; Mask the sum to a 128-byte buffer.
01:85D1  16  16   TAY
01:85D2  16  16   PEA $067F         ; Push $067F for a pair of bank pulls.
01:85D5  16  16   PLB               ; Select DB $7F.
01:85D6  16  16   LDA ($1A),Y       ; Read integer X through the copied +1A base plus Y.
01:85D8  16  16   CMP #$FFFF
01:85DB  16  16   BNE $01:85E9      ; Only $FFFF in X terminates the record.
01:85DD  16  16   PLB               ; Restore DB 06 before touching the count.
01:85DE  16  16   SEP #$20          ; Return to byte A only.
01:85E0   8  16   DEC $0A82         ; Decrement the shared count once.
01:85E3   8  16   LDA #$FF
01:85E5   8  16   JML $02D928       ; Transfer to the word-clear service with X16.
```

### 01:85E9

Use the two little-endian integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:85E9  16  16   STA $05           ; Store X word without changing its fractional byte.
01:85EB  16  16   INY               ; Advance the index by two with no second wrap operation.
01:85EC  16  16   INY
01:85ED  16  16   LDA ($1A),Y       ; Load Y through the same base.
01:85EF  16  16   STA $08           ; Store the Y word.
01:85F1  16  16   PLB               ; Restore DB 06.
01:85F2  16  16   SEP #$30          ; Restore byte widths.
01:85F4   8   8   JSL $04B94A       ; Advance script before submission.
01:85F8   8   8   JML $02D636       ; Tail-transfer to the camera service.
```

### 02:D928

Sentinel release with word X.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8  16   REP #$20          ; Widen A.
02:D92A  16  16   STZ $00           ; Clear active and mode.
02:D92C  16  16   STZ $02           ; Clear +02 and +03.
02:D92E  16  16   STZ $0E           ; Clear submission and flags.
02:D930  16  16   SEP #$20          ; Return A8 X16. The scan uses word A for the next slot.
02:D932   8  16   RTL
```

### 02:D859

Small-slot allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30          ; Force word widths.
02:D85B  16  16   LDX #$1818        ; Start at $1818.
02:D85E  16  16   LDA $0000,X       ; Test active byte and mode together.
02:D861  16  16   BEQ $02:D8C1      ; A zero word reaches the success exit with X unchanged.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Next candidate is $20 bytes later.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Stop before $1D18.
02:D86C  16  16   BCC $02:D85E      ; Loop while inside the forty records.
02:D86E  16  16   SEP #$20          ; Narrow A.
02:D870   8  16   LDA #$01          ; Return one and Z clear when full.
02:D872   8  16   RTL
```

### 02:D8C1

Small-slot success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force byte A and set Z, retaining X16.
02:D8C3   8  16   RTL
```

### 01:A386

Ray constructor attempts the farther trail first.

```asm
; Source    M   X   Instruction       Interpretation
01:A386   8   8   REP #$10          ; Use word indices.
01:A388   8  16   LDY #$0001        ; Y starts at one.
01:A38B   8  16   JSL $02D859       ; Search the small pool, preserving loop index Y.
01:A38F   8  16   BNE $01:A3B4      ; Failure stops the loop immediately. An existing first child is retained.
01:A391   8  16   LDA #$0F
01:A393   8  16   STA $000A,X       ; Set family-one ID $0F.
01:A396   8  16   LDA #$88
01:A398   8  16   STA $0000,X       ; Write $88 before the first child update.
01:A39B   8  16   LDA $11
01:A39D   8  16   STA $0011,X       ; Copy parent flags.
01:A3A0   8  16   TYA
01:A3A1   8  16   STA $000B,X       ; Save subtype one then zero on successive successes.
01:A3A4   8  16   REP #$20          ; Widen A for the two pointer writes.
01:A3A6  16  16   TDC
01:A3A7  16  16   STA $000C,X       ; Child +0C receives the parent direct page.
01:A3AA  16  16   LDA $39
01:A3AC  16  16   STA $001A,X       ; Copy parent +39 into child +1A.
01:A3AF  16  16   SEP #$20          ; Restore byte A.
01:A3B1   8  16   DEY
01:A3B2   8  16   BPL $01:A38B      ; Try Y zero, stop after decrementing below zero.
01:A3B4   8  16   SEP #$10          ; Restore byte X.
01:A3B6   8   8   RTS
```

### 01:C70D

Second constructor selects the alternate initialization with bit four.

```asm
; Source    M   X   Instruction       Interpretation
01:C70D   8   8   REP #$10          ; Widen indices.
01:C70F   8  16   LDY #$0001        ; Start at one.
01:C712   8  16   JSL $02D859       ; Use the same $1818 allocator.
01:C716   8  16   BNE $01:C740      ; On failure stop without undoing prior success.
01:C718   8  16   LDA #$0F
01:C71A   8  16   STA $000A,X       ; Assign ID $0F.
01:C71D   8  16   INC $0000,X       ; Increment the free header to one. The alternate scheduler can defer this record until normal initialization.
01:C720   8  16   LDA $11
01:C722   8  16   STA $0011,X       ; Copy parent flags.
01:C725   8  16   LDA $18
01:C727   8  16   STA $0018,X       ; Copy parent +18, retained on the high-nibble route.
01:C72A   8  16   TYA
01:C72B   8  16   ORA #$10          ; Mark high nibble.
01:C72D   8  16   STA $000B,X       ; Save $11 then $10.
01:C730   8  16   REP #$20
01:C732  16  16   TDC
01:C733  16  16   STA $000C,X       ; Copy parent D to child +0C.
01:C736  16  16   LDA $39
01:C738  16  16   STA $001A,X       ; Copy ring pointer to +1A.
01:C73B  16  16   SEP #$20
01:C73D   8  16   DEY
01:C73E   8  16   BPL $01:C712      ; Decrement then continue through Y zero.
01:C740   8  16   SEP #$10          ; Restore byte indices.
01:C742   8   8   RTS
```

### 01:A3B7

Prime the 128-byte position buffer.

```asm
; Source    M   X   Instruction       Interpretation
01:A3B7   8   8   REP #$30          ; Use word widths.
01:A3B9  16  16   PEA $067F         ; Stack the two DB values.
01:A3BC  16  16   PLB               ; Switch to bank $7F.
01:A3BD  16  16   LDY #$007E        ; Start at byte offset 126.
01:A3C0  16  16   LDA #$7F00        ; Use $7F00, distinct from the end marker.
01:A3C3  16  16   STA ($39),Y       ; Fill a word through parent +39.
01:A3C5  16  16   DEY
01:A3C6  16  16   DEY
01:A3C7  16  16   BPL $01:A3C3      ; Descend by two through offset zero.
01:A3C9  16  16   PLB               ; Restore DB 06.
01:A3CA  16  16   SEP #$30          ; Restore byte widths.
01:A3CC   8   8   RTS
```

### 01:A34B

Write one live position and advance the ring cursor.

```asm
; Source    M   X   Instruction       Interpretation
01:A34B   8   8   REP #$20          ; Widen A only.
01:A34D  16   8   PEA $067F
01:A350  16   8   PLB               ; Select bank $7F.
01:A351  16   8   LDY $3D           ; Use parent +3D as the current offset.
01:A353  16   8   LDA $05
01:A355  16   8   STA ($39),Y       ; Write integer X.
01:A357  16   8   INY
01:A358  16   8   INY
01:A359  16   8   LDA $08
01:A35B  16   8   STA ($39),Y       ; Write integer Y two bytes later.
01:A35D  16   8   PLB               ; Restore DB 06.
01:A35E  16   8   SEP #$20          ; Narrow A.
01:A360   8   8   TYA
01:A361   8   8   CLC
01:A362   8   8   ADC #$02          ; Add two more bytes after the Y store.
01:A364   8   8   AND #$7F          ; Wrap at 128.
01:A366   8   8   STA $3D           ; Publish next free offset, four bytes beyond the original.
01:A368   8   8   RTS
```

### 01:A369

Write a terminal pair with the same stride.

```asm
; Source    M   X   Instruction       Interpretation
01:A369   8   8   REP #$20          ; Use word A.
01:A36B  16   8   PEA $067F
01:A36E  16   8   PLB               ; Set DB $7F.
01:A36F  16   8   LDY $3D           ; Load the current byte cursor.
01:A371  16   8   LDA #$FFFF        ; Select $FFFF.
01:A374  16   8   STA ($39),Y       ; Store terminal X.
01:A376  16   8   INY
01:A377  16   8   INY
01:A378  16   8   STA ($39),Y       ; Store terminal Y.
01:A37A  16   8   PLB               ; Restore DB 06.
01:A37B  16   8   SEP #$20          ; Restore byte A.
01:A37D   8   8   TYA
01:A37E   8   8   CLC
01:A37F   8   8   ADC #$02          ; Advance past the second word.
01:A381   8   8   AND #$7F          ; Wrap at 128.
01:A383   8   8   STA $3D           ; Save cursor.
01:A385   8   8   RTS
```

### 80:DBFF

Weapon dispatch is distinct from the trail directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DBFF   8   8   LDA $0A           ; D now points at a weapon record.
80:DC01   8   8   ASL A             ; Double its ID.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Select a bridge in bank 80.
```

### 80:F880

Weapon $1C Ray Splasher bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F880   8   8   JSL $01A243       ; Enter bank 01.
80:F884   8   8   RTS               ; Return to weapon dispatch.
```

### 80:F88F

Shared bridge for weapons $1F and $20.

```asm
; Source    M   X   Instruction       Interpretation
80:F88F   8   8   JSL $01C54D       ; Both IDs enter the same controller.
80:F893   8   8   RTS               ; Return to weapon dispatch.
```

### 01:A331

Find the first unused Ray history index.

```asm
; Source    M   X   Instruction       Interpretation
01:A331   8   8   LDA #$01
01:A333   8   8   STA $0000         ; Initialize one-bit candidate mask.
01:A336   8   8   LDY #$00          ; Start at index zero.
01:A338   8   8   LDA $1F64         ; Read the eight claimed bits.
01:A33B   8   8   LSR A
01:A33C   8   8   BCC $01:A344      ; Carry clear selects the first zero.
01:A33E   8   8   ASL $0000         ; Shift the candidate left with byte A.
01:A341   8   8   INY               ; Increment index.
01:A342   8   8   BRA $01:A33B      ; Continue shifting the original occupancy byte.
```

### 01:A344

Find the first unused Ray history index.

```asm
; Source    M   X   Instruction       Interpretation
01:A344   8   8   LDA $0000
01:A347   8   8   TSB $1F64         ; Set the candidate in $1F64 and return its mask in A. All bits set can yield index eight with a zero mask. No local carry guard.
01:A34A   8   8   RTS
```

### 01:A2AA

Claim and initialize a history page.

```asm
; Source    M   X   Instruction       Interpretation
01:A2AA   8   8   JSR $A331         ; Obtain mask A and index Y.
01:A2AD   8   8   STA $38           ; Save the mask.
01:A2AF   8   8   STZ $3D           ; Reset cursor.
01:A2B1   8   8   STZ $3E           ; Clear adjacent byte.
01:A2B3   8   8   REP #$20          ; Widen A.
01:A2B5  16   8   TYA
01:A2B6  16   8   AND #$00FF
01:A2B9  16   8   XBA
01:A2BA  16   8   LSR A             ; XBA and LSR multiply the masked index by 128.
01:A2BB  16   8   CLC
01:A2BC  16   8   ADC #$B800
01:A2BF  16   8   STA $39           ; Save $B800 plus that offset.
01:A2C1  16   8   JSR $A3B7         ; Fill the history with $7F00 words. The routine explicitly returns byte A and X.
```

### 01:A2C4

Create the low-nibble trail pair.

```asm
; Source    M   X   Instruction       Interpretation
01:A2C4   8   8   JSR $A386         ; Attempt the far and near records in that order.
01:A2C7   8   8   JML $02D636       ; Continue to submission even if the pool is full.
```

### 01:A2CB

A live ray writes a position even on its exit branch.

```asm
; Source    M   X   Instruction       Interpretation
01:A2CB   8   8   LDA $0E
01:A2CD   8   8   BEQ $01:A2D5      ; Skip movement if submission is zero.
01:A2CF   8   8   JSL $02D78E       ; Integrate velocity.
01:A2D3   8   8   BRA $01:A2D9      ; Join sample write.
```

### 01:A2D5

A live ray writes a position even on its exit branch.

```asm
; Source    M   X   Instruction       Interpretation
01:A2D5   8   8   LDA #$0A
01:A2D7   8   8   STA $01           ; Otherwise select drain mode ten.
01:A2D9   8   8   JSR $A34B         ; Append the current position on either route.
01:A2DC   8   8   JML $02D636       ; Tail-call submission.
```

### 01:C5E8

The second owner derives its pointer from subtype.

```asm
; Source    M   X   Instruction       Interpretation
01:C5E8  16   8   LDA $0B           ; Read subtype as low byte of this word.
01:C5EA  16   8   AND #$00FF
01:C5ED  16   8   BEQ $01:C607      ; A zero subtype skips the entire history setup.
01:C5EF  16   8   DEC A             ; Subtract one.
01:C5F0  16   8   STZ $3D           ; Clear the cursor word.
01:C5F2  16   8   STZ $3E           ; Clear the next overlapping word.
01:C5F4  16   8   REP #$20
01:C5F6  16   8   AND #$00FF
01:C5F9  16   8   XBA
01:C5FA  16   8   LSR A             ; XBA and LSR multiply the index by 128.
01:C5FB  16   8   CLC
01:C5FC  16   8   ADC #$B800
01:C5FF  16   8   STA $39           ; Store $B800 plus that offset.
01:C601  16   8   JSR $A3B7         ; Fill the buffer, returning A8 X8.
```

### 01:C604

Alternate trail caller.

```asm
; Source    M   X   Instruction       Interpretation
01:C604   8   8   JSR $C70D         ; Try the high-nibble pair.
01:C607   8   8   SEP #$20          ; Both this path and the subtype-zero skip force byte A before returning.
01:C609   8   8   RTS
```

### 01:A254

Parent setup leading to the buffer claim.

```asm
; Source    M   X   Instruction       Interpretation
01:A254   8   8   INC $01           ; Increment mode twice to two.
01:A256   8   8   INC $01
01:A258   8   8   STZ $02           ; Reset subphase.
01:A25A   8   8   LDA #$FF
01:A25C   8   8   STA $10           ; Set selector $FF.
01:A25E   8   8   STZ $18           ; Clear +18, +12 and +30.
01:A260   8   8   STZ $12
01:A262   8   8   STZ $30
01:A264   8   8   LDA $0B
01:A266   8   8   BMI $01:A277      ; Sign selects alternate launch pattern.
01:A268   8   8   TAX
01:A269   8   8   LDA $B9C8,X       ; Read the first direction table.
01:A26C   8   8   BIT $11
01:A26E   8   8   BVS $01:A275      ; Bit six skips direction reversal.
01:A270   8   8   CLC
01:A271   8   8   ADC #$10
01:A273   8   8   AND #$1F
01:A275   8   8   BRA $01:A27D      ; Join velocity lookup.
```

### 01:A277

Parent setup leading to the buffer claim.

```asm
; Source    M   X   Instruction       Interpretation
01:A277   8   8   AND #$7F
01:A279   8   8   TAX
01:A27A   8   8   LDA $B9D0,X       ; Read alternate directions.
01:A27D   8   8   ASL A             ; Multiply index by four.
01:A27E   8   8   ASL A
01:A27F   8   8   TAX
01:A280   8   8   REP #$20
01:A282  16   8   LDA $06E18E,X
01:A286  16   8   ASL A
01:A287  16   8   ASL A
01:A288  16   8   ASL A
01:A289  16   8   STA $1A           ; Save signed X velocity after scaling by eight.
01:A28B  16   8   LDA $06E190,X
01:A28F  16   8   ASL A
01:A290  16   8   ASL A
01:A291  16   8   ASL A
01:A292  16   8   STA $1C           ; Save Y velocity with the same scale.
01:A294  16   8   LDA #$B9C4
01:A297  16   8   STA $20           ; Set box pointer.
01:A299  16   8   LDA #$E2DC
01:A29C  16   8   STA $31           ; Set transfer pointer.
01:A29E  16   8   SEP #$20
01:A2A0   8   8   LDA #$0D
01:A2A2   8   8   STA $16           ; Set assembly $0D.
01:A2A4   8   8   LDA #$03
01:A2A6   8   8   JSL $04B967       ; Set initial script three.
```

### 01:C55F

Shared $1F and $20 constructor before sampling setup.

```asm
; Source    M   X   Instruction       Interpretation
01:C55F   8   8   LDA #$02
01:C561   8   8   STA $01           ; Set mode two.
01:C563   8   8   STZ $30           ; Clear +30.
01:C565   8   8   INC $0A55         ; Increment weapon count.
01:C568   8   8   LDA #$FF
01:C56A   8   8   STA $10           ; Set selector $FF.
01:C56C   8   8   STZ $12           ; Clear +12 and +37.
01:C56E   8   8   STZ $37
01:C570   8   8   LDA #$14
01:C572   8   8   STA $3C           ; Initialize +3C.
01:C574   8   8   LDA $0A
01:C576   8   8   SEC
01:C577   8   8   SBC #$1F          ; Subtract $1F from the ID.
01:C579   8   8   STA $38           ; Save variant zero or one.
01:C57B   8   8   TAX
01:C57C   8   8   ASL A
01:C57D   8   8   STA $02           ; Store twice the variant as active selector.
01:C57F   8   8   ASL A
01:C580   8   8   TAY
01:C581   8   8   LDA $BBC8,X
01:C584   8   8   STA $18           ; Set resource byte from the variant.
01:C586   8   8   LDA $BBCA,Y
01:C589   8   8   STA $16           ; Set assembly.
01:C58B   8   8   LDA $BBCC,Y
01:C58E   8   8   STA $31           ; Set low transfer byte.
01:C590   8   8   LDA $BBCD,Y
01:C593   8   8   STA $32           ; Set high transfer byte.
01:C595   8   8   LDA $BBCB,Y
01:C598   8   8   JSL $04B967       ; Initialize the script.
01:C59C   8   8   LDA $0B
01:C59E   8   8   CMP #$02
01:C5A0   8   8   BPL $01:C5A6      ; Skip transfer on nonnegative subtraction result.
01:C5A2   8   8   JSL $04BCA2       ; Request transfer.
01:C5A6   8   8   LDA $0B
01:C5A8   8   8   ASL A             ; Multiply the subtype by eight to select a motion row.
01:C5A9   8   8   ASL A
01:C5AA   8   8   ASL A
01:C5AB   8   8   TAX
01:C5AC   8   8   LDA $BBA0,X
01:C5AF   8   8   JSL $018CA4       ; Run direction helper with byte A.
01:C5B3   8   8   STA $1E           ; Save response in +1E.
01:C5B5   8   8   LDA $BBA1,X
01:C5B8   8   8   JSL $018CA4       ; Apply the same helper.
01:C5BC   8   8   STA $1F           ; Store +1F.
01:C5BE   8   8   LDA $BBA6,X
01:C5C1   8   8   STA $3B           ; Save row flags.
01:C5C3   8   8   LDA $11
01:C5C5   8   8   AND #$70
01:C5C7   8   8   ORA $3B
01:C5C9   8   8   STA $11           ; Combine with prior flags.
01:C5CB   8   8   REP #$20          ; Widen A.
01:C5CD  16   8   LDA $BBA2,X
01:C5D0  16   8   JSL $018CA4       ; Apply direction helper to speed word.
01:C5D4  16   8   STA $1A           ; Store horizontal speed.
01:C5D6  16   8   LDA $BBA4,X
01:C5D9  16   8   STA $1C           ; Store vertical speed.
01:C5DB  16   8   LDA $38
01:C5DD  16   8   AND #$00FF
01:C5E0  16   8   ASL A
01:C5E1  16   8   ASL A
01:C5E2  16   8   CLC
01:C5E3  16   8   ADC #$BB98
01:C5E6  16   8   STA $20           ; Set box pointer from the variant.
```

### 01:A243

Ray parent outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:A243   8   8   LDX $01           ; Read +01.
01:A245   8   8   JMP ($A248,X)     ; Index bank 01 by even offsets.
```

### 01:A2E0

Impact writes terminal samples on both first and later calls.

```asm
; Source    M   X   Instruction       Interpretation
01:A2E0   8   8   SEP #$20
01:A2E2   8   8   LDA $02
01:A2E4   8   8   BNE $01:A2F5      ; Nonzero subphase advances the current script.
01:A2E6   8   8   INC $02           ; First impact increments subphase.
01:A2E8   8   8   LDA #$06
01:A2EA   8   8   JSL $04B967       ; Initialize script six.
01:A2EE   8   8   JSR $A369         ; Append one terminal pair.
01:A2F1   8   8   JML $02D636       ; Submit.
```

### 01:A2F5

Impact writes terminal samples on both first and later calls.

```asm
; Source    M   X   Instruction       Interpretation
01:A2F5   8   8   JSL $04B94A       ; Advance script.
01:A2F9   8   8   LDA $0F
01:A2FB   8   8   BPL $01:A303      ; A nonnegative flag skips the state change.
01:A2FD   8   8   LDA #$0A
01:A2FF   8   8   STA $01           ; Otherwise enter drain.
01:A301   8   8   STZ $02           ; Reset drain subphase.
01:A303   8   8   JSR $A369         ; In either case append a terminal pair.
01:A306   8   8   JML $02D636       ; Submit.
```

### 01:A30A

Drain and release the Ray buffer.

```asm
; Source    M   X   Instruction       Interpretation
01:A30A   8   8   LDA $02
01:A30C   8   8   BEQ $01:A314      ; Subphase zero starts an eight-count delay.
01:A30E   8   8   CMP #$02
01:A310   8   8   BNE $01:A31D      ; Any subphase other than zero or two decrements.
01:A312   8   8   BRA $01:A32D      ; Two releases the weapon record.
```

### 01:A314

Drain and release the Ray buffer.

```asm
; Source    M   X   Instruction       Interpretation
01:A314   8   8   INC $02           ; Select subphase one.
01:A316   8   8   INC $30           ; Increment +30.
01:A318   8   8   LDA #$08
01:A31A   8   8   STA $37           ; Seed eight and return without writing a terminal sample.
01:A31C   8   8   RTL
```

### 01:A31D

Drain and release the Ray buffer.

```asm
; Source    M   X   Instruction       Interpretation
01:A31D   8   8   DEC $37           ; Decrement.
01:A31F   8   8   BEQ $01:A325      ; Zero releases the claim without another write.
01:A321   8   8   JSR $A369         ; The seven positive counts append terminal pairs.
01:A324   8   8   RTL
```

### 01:A325

Drain and release the Ray buffer.

```asm
; Source    M   X   Instruction       Interpretation
01:A325   8   8   INC $02           ; Enter subphase two.
01:A327   8   8   LDA $38
01:A329   8   8   TRB $1F64         ; Clear just the saved bit of $1F64.
01:A32C   8   8   RTL
```

### 01:A32D

Drain and release the Ray buffer.

```asm
; Source    M   X   Instruction       Interpretation
01:A32D   8   8   JML $02D933       ; Release the weapon on the next call.
```

### 01:C54D

Second controller outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:C54D   8   8   LDX $01           ; Read mode.
01:C54F   8   8   JSR ($C553,X)     ; Call a local state using the even byte offset.
01:C552   8   8   RTL               ; Return to bank 80.
```

### 01:C60A

Second weapon movement entry.

```asm
; Source    M   X   Instruction       Interpretation
01:C60A   8   8   LDA #$02
01:C60C   8   8   STA $01           ; Restore active mode on a restart.
01:C60E   8   8   STZ $30           ; Clear +30.
01:C610   8   8   REP #$20          ; Use word A.
01:C612  16   8   BIT $10
01:C614  16   8   BVS $01:C61F      ; Select horizontal cap using bit six of the high byte.
01:C616  16   8   LDA #$F800
01:C619  16   8   CMP $1A
01:C61B  16   8   BMI $01:C628      ; Branch when the negative cap minus speed is negative.
01:C61D  16   8   BRA $01:C626      ; Otherwise clamp.
```

### 01:C61F

Advance and then dispatch by the weapon variant.

```asm
; Source    M   X   Instruction       Interpretation
01:C61F  16   8   LDA #$0800
01:C622  16   8   CMP $1A
01:C624  16   8   BPL $01:C628      ; Bypass clamp for a nonnegative difference.
01:C626  16   8   STA $1A           ; Save clamped speed.
01:C628  16   8   SEP #$20          ; Restore byte A.
01:C62A   8   8   JSL $02D7C2       ; Integrate acceleration and position.
01:C62E   8   8   JSL $04B94A       ; Advance script.
01:C632   8   8   LDA $0B
01:C634   8   8   CMP #$02
01:C636   8   8   BPL $01:C63C      ; Skip transfer when subtype minus two has a clear sign bit.
01:C638   8   8   JSL $04BCA2       ; Request pending transfer.
01:C63C   8   8   JSL $02D636       ; Refresh submission.
01:C640   8   8   LDX $02           ; Load active selector.
01:C642   8   8   JSR ($C652,X)     ; Use the two-word table at $C652.
```

### 01:C645

Second parent retirement check.

```asm
; Source    M   X   Instruction       Interpretation
01:C645   8   8   LDA $0E
01:C647   8   8   BNE $01:C651      ; Nonzero +0E returns.
01:C649   8   8   LDA #$0A
01:C64B   8   8   STA $01           ; Otherwise schedule drain.
01:C64D   8   8   STZ $02           ; Set drain subphase zero.
01:C64F   8   8   STA $30           ; Save the same ten in +30.
01:C651   8   8   RTS
```

### 01:C656

Distinct active paths for the alias pair.

```asm
; Source    M   X   Instruction       Interpretation
01:C656   8   8   LDA $09CB         ; Read the global frame byte.
01:C659   8   8   AND #$03
01:C65B   8   8   BNE $01:C662      ; Skip unless its low two bits are zero.
01:C65D   8   8   JSR $C6CD         ; The $C6CD helper sets word X and byte A. Both early rejection and success reach $C70A, which narrows only A.
```

### 01:C660

Post-call path keeps word X through return.

```asm
; Source    M   X   Instruction       Interpretation
01:C660   8  16   INC $37           ; Advance the byte sequence on all attempted calls, including rejection.
01:C662   8  16   RTS               ; Skipped calls branch here directly with byte X. The return instruction works with either index width.
```

### 01:C663

Distinct active paths for the alias pair.

```asm
; Source    M   X   Instruction       Interpretation
01:C663   8   8   JMP $A34B         ; Tail jump to the same live-history writer used by Ray Splasher.
```

### 01:C6A0

Alternate impact and drain paths.

```asm
; Source    M   X   Instruction       Interpretation
01:C6A0   8   8   LDA $0B
01:C6A2   8   8   BEQ $01:C6A7      ; Zero subtype skips the sentinel.
01:C6A4   8   8   JSR $A369         ; Write a terminal pair.
01:C6A7   8   8   RTS
```

### 01:C6A8

Alternate impact and drain paths.

```asm
; Source    M   X   Instruction       Interpretation
01:C6A8   8   8   LDX $02           ; Index the drain subphase.
01:C6AA   8   8   JMP ($C6AD,X)     ; Select a local drain routine.
```

### 01:C6B1

Second weapon drain.

```asm
; Source    M   X   Instruction       Interpretation
01:C6B1   8   8   LDA #$0A
01:C6B3   8   8   STA $37           ; Set ten.
01:C6B5   8   8   INC $02           ; Increment the subphase twice.
01:C6B7   8   8   INC $02
01:C6B9   8   8   RTS
```

### 01:C6BA

Second weapon drain.

```asm
; Source    M   X   Instruction       Interpretation
01:C6BA   8   8   LDA $0B
01:C6BC   8   8   BEQ $01:C6C1      ; Zero subtype skips history writes.
01:C6BE   8   8   JSR $A369         ; Other subtypes append a terminal pair before decrementing.
01:C6C1   8   8   DEC $37           ; Count down ten visits.
01:C6C3   8   8   BNE $01:C6CC      ; Return while nonzero.
01:C6C5   8   8   DEC $0A55         ; Decrement a separate weapon count.
01:C6C8   8   8   JSL $02D933       ; Release the weapon slot.
01:C6CC   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x3/x3-proximity.md`
- `XSharp/Engine/Entities/Effects/X3RayTrail.cs`
- `XSharp/Engine/Entities/Weapons/X3RaySplasherWeapon.cs`
- `docs/parity/x3-ray-splasher/README.md`

## Open questions

- Static X3 USA analysis. The stage list contains no direct family-one ID $0F. Both identified constructors were traced to code, but exact gameplay invocation of all alternate subtypes is unverified. A same-numbered store at $01B219 uses the $02D8C4 pool and is excluded.
- The XSharp Ray path also requests the far effect first and breaks on allocation failure. In the ROM, initial $7F00 positions are sampled normally. X3RayTrail waits until TryTrail has two or three samples. The native position and script state can therefore differ even if both records are invisible.
- For the travel exit at $01A2D5, assume +02 zero, at least three previous live samples, a normal child pass after every parent pass and no other writer. Call zero writes one final live sample, call one seeds the timer and calls two onward insert sentinels. Near reaches the first sentinel on call three and far on call four. Starting StepRay with missing zero and matching area rejection on call zero, the managed missing thresholds two and three instead expire on calls one and two. Compare matched controller visits before concluding a visible timing difference. Impact has a different write sequence.
- The parent pointer is not locally revalidated. Buffer overlap at index eight, allocation ordering, owner recycling, external cleanup and the actual camera and update schedules require traces. The all-bits-set calculation is a boundary case only.
