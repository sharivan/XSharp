# X3 — Ride Armor weapon attachment and promotion from $19 to $1A

Two distinct player weapon bridges share $01:C095. Four verified Ride Armor action-table routes request $19 before installing scripts 2, 5, 8 and $0B respectively. The active weapon follows fixed record $0CC8 and uses its script byte $0CD7. Bit 6 gates lifetime, bits 4 and 5 select one of four boxes, and bit 3 promotes the weapon to $1A without a reverse write. The two IDs use separate receiver response columns. A failed allocation advances the owner step anyway and yields a different $1F1E result. No stage event family directly indexes this pool.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon slot at D | +$01 | 1 | Mode is a raw word-table displacement. Initialization enters mode 2 on its first call. | `01:C095`, `01:C0A6` |
| Weapon slot at D | +$0A | 1 | Selector $19 or $1A. Promotion is one-way here. Clearing the source bit later leaves $1A in place. | `80:DBFF`, `01:C0BF` |
| Weapon slot at D | +$0E | 1 | Set to 1 at initialization, cleared during release. | `01:C0A9`, `02:D939` |
| Weapon slot at D | +$11 | 1 | Exact copy of fixed owner +11. | `01:C0C6` |
| Weapon slot at D | +$1A | 2 | Horizontal speed cleared at startup. Position is then copied from owner coordinates. | `01:C0AB`, `01:C0AD` |
| Weapon slot at D | +$20 | 2 | Bank-relative hitbox address selected by source bits 4 and 5. | `01:C0D5` |
| Weapon slot at D | +$30 | 1 | Transient mode index, cleared for every surviving attachment. | `01:C0AF`, `01:C0C1` |
| Fixed owner at $0CC8 | +$05 | 2 | Integer X copied from $0CCD. | `01:C0D7` |
| Fixed owner at $0CC8 | +$08 | 2 | Integer Y copied from $0CD0. | `01:C0DC` |
| Fixed owner at $0CC8 | +$0F | 1 | Bit 6 enables attachment, bit 3 promotes the weapon ID, bits 4 and 5 select a box. The word read masks out adjacent +10. | `01:C0B1`, `01:C0B6`, `01:C0CA` |
| Fixed owner at $0CC8 | +$11 | 1 | Attributes copied from $0CD9. | `01:C0C3` |
| Weapon slot at D | +$00 | 1 | Occupied when nonzero. Restricted pass requires the sign bit for normal execution. | `80:DBA7`, `80:DBC9`, `02:D935` |
| Weapon slot at D | +$05 | 2 | Integer X, replaced without writing the fraction at +04. | `80:DBF1`, `01:C0DA` |
| Weapon slot at D | +$08 | 2 | Integer Y, replaced without writing the fraction at +07. | `80:DBF5`, `01:C0DF` |
| Weapon slot at D | +$22 | 4 | Last X and Y integer words, saved only in the normal dispatch. | `80:DBF3`, `80:DBF7` |
| Weapon slot at D | +$2C | 2 | Additional weapon word zeroed by this release path. | `02:D93B` |
| Low WRAM | +$1F25 | 1 | Current sweep selector, rechecked before continuing each loop. | `80:DBAE`, `80:DBDC` |
| Fixed owner at $0CC8 | +$00 | 1 | Occupancy checked by the fixed controller scheduler. | `80:DA3B` |
| Fixed owner at $0CC8 | +$0A | 1 | Zero selects the Ride Armor body, one the alternate scene owner. | `80:DA44` |
| ROM bank $06 | +$BB0A | 4 | Selector 0. Signed offsets (-7,7), half-extents (21,15). | `01:C0D2`, `04:CC64` |
| ROM bank $06 | +$BB0E | 4 | Selector 1. Signed offsets (-32,2), half-extents (21,15). | `01:C0D2`, `04:CC64` |
| ROM bank $06 | +$BB12 | 4 | Selector 2. Signed offsets (-40,4), half-extents (21,19). | `01:C0D2`, `04:CC64` |
| ROM bank $06 | +$BB16 | 4 | Selector 3. Signed offsets (-11,8), half-extents (27,16). | `01:C0D2`, `04:CC64` |
| Weapon slot at X | +$00 | 2 | Allocation tests both bytes together. Successful spawn changes only the first byte. | `02:D8C9`, `03:A5DD`, `04:CB8B` |
| Weapon slot at X | +$0A | 1 | Requested weapon ID, then the receiver scan column. | `03:A5E3`, `04:CB95` |
| Weapon slot at X | +$0B | 1 | Subtype cleared by the fixed owner allocation. | `03:A5E6` |
| Weapon slot at X | +$20 | 2 | Hitbox address required before overlap can succeed. | `04:CC64` |
| Weapon slot at X | +$30 | 1 | Receiver scan skips a weapon whose inhibitor remains nonzero. | `04:CB90` |
| Low WRAM | +$0000 | 1 | Requested ID saved across the allocator call. | `03:A5D4`, `03:A5E0` |
| Fixed owner at $0CC8 | +$01 | 1 | Primary state offset 0, 2 or 4. | `03:9403` |
| Fixed owner at $0CC8 | +$03 | 1 | One-shot guard or substep. Each launch advances this before requesting a slot, so failure does not retry immediately. | `03:97CE`, `03:9ADE`, `03:9E5B`, `03:A274` |
| Low WRAM | +$1F1E | 1 | Each launch writes the incremented allocator result. Success writes $1A. Failure writes 2 and still starts the owner script. | `03:97DA`, `03:9AE6`, `03:9C34`, `03:9C8C`, `03:9E63` |
| Low WRAM | +$1F27 | 1 | Fixed-actor sweep selector. | `80:D976` |
| Low WRAM | +$1F35 | 1 | Early versus late weapon pass gate, read separately at each site. | `80:D992`, `80:D9D8` |
| Low WRAM | +$1F30 | 2 | Record address of overlapping weapon. | `04:CEE0` |
| Low WRAM | +$1F2F | 1 | Record weapon ID used to select the response. | `04:CF03` |
| Fixed owner at $0CC8 | +$02 | 1 | Action offsets $06, $0C, $12 and $1A lead to verified request branches for weapon $19. | `03:94E8`, `03:A272` |
| Fixed owner at $0CC8 | +$13 | 1 | Script timer. Weapon lifetime is tied to owner marker transitions, with no independent countdown. | `04:B99E` |
| ROM bank $06 | +$E4C5 | 2 | Receiver $10 has row displacement $0176 relative to $E4A5. | `04:CEF3` |
| ROM bank $06 | +$E634 | 2 | For receiver $10 the raw response is 5 in column $19 and 9 in column $1A. | `04:CEF7`, `04:CF0E` |
| ROM bank $06 | +$E764 | 2 | Receiver $12 instead selects raw responses 2 and 3 for the same two columns. | `04:CEF7`, `04:CF0E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7DA` | `71 F8` | `80` | `80:F871` | `80:DC03` | Word at byte displacement $32. Selector $19. |
| `80:F872` | `95 C0 01` | encoded | `01:C095` | `80:F871` | Far transfer to the assigned controller |
| `80:F7DC` | `76 F8` | `80` | `80:F876` | `80:DC03` | Word at byte displacement $34. Selector $1A. |
| `80:F877` | `95 C0 01` | encoded | `01:C095` | `80:F876` | Far transfer to the assigned controller |
| `01:C09A` | `A4 C0` | `01` | `01:C0A4` | `01:C097` | Word at byte displacement $00. Initialize then follow. |
| `01:C09C` | `AF C0` | `01` | `01:C0AF` | `01:C097` | Word at byte displacement $02. Follow. |
| `01:C09E` | `AF C0` | `01` | `01:C0AF` | `01:C097` | Word at byte displacement $04. Follow. |
| `01:C0A0` | `AF C0` | `01` | `01:C0AF` | `01:C097` | Word at byte displacement $06. Follow. |
| `01:C0A2` | `AF C0` | `01` | `01:C0AF` | `01:C097` | Word at byte displacement $08. Follow. |
| `01:C0E5` | `33 D9 02` | encoded | `02:D933` | `01:C0E4` | Weapon cleanup when source no longer advertises an active attachment |
| `80:DA71` | `75 DA` | `80` | `80:DA75` | `80:DA48` | Word at byte displacement $00. Fixed Ride Armor controller. |
| `80:DA73` | `7A DA` | `80` | `80:DA7A` | `80:DA48` | Word at byte displacement $02. Alternate fixed controller. |
| `80:DA76` | `ED 93 03` | encoded | `03:93ED` | `80:DA75` | Ride Armor body |
| `80:DA7B` | `22 A8 03` | encoded | `03:A822` | `80:DA7A` | Alternate fixed controller |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Dispatch after preserving old coordinates |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Restricted dispatch without snapshots |
| `03:A5D8` | `C4 D8 02` | encoded | `02:D8C4` | `03:A5D7` | Search the nine player weapon records |
| `04:CBAB` | `5C CC 04` | encoded | `04:CC5C` | `04:CBAA` | Test the active weapon against this receiver |
| `04:CBB1` | `DC CE` | `04` | `04:CEDC` | `04:CBB0` | Transfer an accepted overlap to damage |
| `03:9415` | `1B 94` | `03` | `03:941B` | `03:9405` | Word at byte displacement $00. Ride Armor startup. |
| `03:9417` | `6F 94` | `03` | `03:946F` | `03:9405` | Word at byte displacement $02. Ride Armor active. |
| `03:9419` | `44 A1` | `03` | `03:A144` | `03:9405` | Word at byte displacement $04. Ride Armor retirement. |
| `03:9E4D` | `59 9E` | `03` | `03:9E59` | `03:9E4A` | Word at byte displacement $00. Request $19. |
| `03:9E4F` | `6F 9E` | `03` | `03:9E6F` | `03:9E4A` | Word at byte displacement $02. Continue current action. |
| `03:9E51` | `DD 9E` | `03` | `03:9EDD` | `03:9E4A` | Word at byte displacement $04. Other request. |
| `03:9E53` | `02 9F` | `03` | `03:9F02` | `03:9E4A` | Word at byte displacement $06. Next substep. |
| `03:9E55` | `10 9F` | `03` | `03:9F10` | `03:9E4A` | Word at byte displacement $08. Further substep. |
| `03:9E57` | `DD 9E` | `03` | `03:9EDD` | `03:9E4A` | Word at byte displacement $0A. Other request. |
| `03:97D7` | `D4 A5` | `03` | `03:A5D4` | `03:97D6` | Request weapon ID $19 through common owner helper |
| `03:9AE3` | `D4 A5` | `03` | `03:A5D4` | `03:9AE2` | Request weapon ID $19 through common owner helper |
| `03:9C31` | `D4 A5` | `03` | `03:A5D4` | `03:9C30` | Request weapon ID $19 through common owner helper |
| `03:9C89` | `D4 A5` | `03` | `03:A5D4` | `03:9C88` | Request weapon ID $19 through common owner helper |
| `03:9E60` | `D4 A5` | `03` | `03:A5D4` | `03:9E5F` | Request weapon ID $19 through common owner helper |
| `03:9EEA` | `D4 A5` | `03` | `03:A5D4` | `03:9EE9` | Separate $22 request through the same helper |
| `03:951C` | `CE 97` | `03` | `03:97CE` | `03:94EA` | Word at byte displacement $06. Owner action requesting weapon $19 with script $02. |
| `03:9522` | `DA 9A` | `03` | `03:9ADA` | `03:94EA` | Word at byte displacement $0C. Owner action requesting weapon $19 with script $05. |
| `03:9528` | `28 9C` | `03` | `03:9C28` | `03:94EA` | Word at byte displacement $12. Owner action requesting weapon $19 with script $08. |
| `03:9530` | `48 9E` | `03` | `03:9E48` | `03:94EA` | Word at byte displacement $1A. Owner action requesting weapon $19 with script $0B. |
| `80:D981` | `3B DA` | `80` | `80:DA3B` | `80:D980` | Normal fixed controller before weapons |
| `80:D99D` | `C1 DB` | `80` | `80:DBC1` | `80:D99C` | Early restricted weapon sweep |
| `80:D9A2` | `9F DB` | `80` | `80:DB9F` | `80:D9A1` | Early ordinary weapon sweep |
| `80:D9E3` | `C1 DB` | `80` | `80:DBC1` | `80:D9E2` | Late restricted weapon sweep |
| `80:D9E8` | `9F DB` | `80` | `80:DB9F` | `80:D9E7` | Late ordinary weapon sweep |
| `03:97F0` | `4A B9 04` | encoded | `04:B94A` | `03:97EF` | Progress the owner script when its remaining time permits |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DBFF

Slot dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DBFF   8   8   LDA $0A
80:DC01   8   8   ASL A
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Double +0A and select the program-bank word.
```

### 80:F871

Bank $80 veneer

```asm
; Source    M   X   Instruction       Interpretation
80:F871   8   8   JSL $01C095       ; Return from a long call before the local RTS.
80:F875   8   8   RTS
```

### 80:F876

Bank $80 veneer

```asm
; Source    M   X   Instruction       Interpretation
80:F876   8   8   JSL $01C095       ; Return from a long call before the local RTS.
80:F87A   8   8   RTS
```

### 01:C095

Weapon mode dispatch

```asm
; Source    M   X   Instruction       Interpretation
01:C095   8   8   LDX $01
01:C097   8   8   JMP ($C09A,X)     ; Index by +01 with no doubling. Offsets 2,4,6 and 8 all enter the same update.
```

### 01:C0A4

First entry

```asm
; Source    M   X   Instruction       Interpretation
01:C0A4   8   8   LDA #$02
01:C0A6   8   8   STA $01           ; Set mode 2.
01:C0A8   8   8   DEC A
01:C0A9   8   8   STA $0E           ; Seed +0E with 1 then clear horizontal velocity. Fall through using X=0 from the initial dispatch.
01:C0AB   8   8   STZ $1A
01:C0AD   8   8   STZ $1B
```

### 01:C0AF

Follow fixed record at $0CC8

```asm
; Source    M   X   Instruction       Interpretation
01:C0AF   8   8   STX $30           ; Temporarily write the incoming mode index to the weapon contact inhibitor.
01:C0B1   8   8   BIT $0CD7
01:C0B4   8   8   BVC $01:C0E4      ; Bit 6 of $0CD7 must be set. BIT sends this bit to V, independent of A.
01:C0B6   8   8   LDA $0CD7
01:C0B9   8   8   BIT #$08
01:C0BB   8   8   BEQ $01:C0C1      ; Bit 3 clear preserves the existing ID.
01:C0BD   8   8   LDA #$1A
01:C0BF   8   8   STA $0A           ; Bit 3 set writes $1A, also handled by this body.
01:C0C1   8   8   STZ $30           ; Reenable receiver scans for any surviving mode.
01:C0C3   8   8   LDA $0CD9
01:C0C6   8   8   STA $11           ; Copy parent attributes without a mask.
01:C0C8   8   8   REP #$21
01:C0CA  16   8   LDA $0CD7
01:C0CD  16   8   AND #$0030
01:C0D0  16   8   LSR A
01:C0D1  16   8   LSR A
01:C0D2  16   8   ADC #$BB0A        ; Isolate bits 4 and 5, divide by four and add $BB0A to select one of four records. Carry is clear after the shifts.
01:C0D5  16   8   STA $20
01:C0D7  16   8   LDA $0CCD
01:C0DA  16   8   STA $05           ; Copy integer X and Y only.
01:C0DC  16   8   LDA $0CD0
01:C0DF  16   8   STA $08
01:C0E1  16   8   SEP #$20
01:C0E3   8   8   RTL
```

### 01:C0E4

End attachment

```asm
; Source    M   X   Instruction       Interpretation
01:C0E4   8   8   JML $02D933       ; Loss of source bit 6 jumps directly to weapon cleanup.
```

### 02:D933

Release weapon

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear words +00, +02, +0E and +2C. ID and previous position are not cleared here.
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E
02:D93B  16   8   STZ $2C
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 80:DB9F

Normal weapon sweep

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; Begin at $10D8.
80:DBA4  16   8   TCD
80:DBA5  16   8   SEP #$30
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE
80:DBAB   8   8   JSR $DBEF         ; Occupied slots call the position snapshot and dispatcher.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; Recheck $1F25 after dispatch.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040
80:DBB9  16   8   CMP #$1318        ; Step by $40 through nine slots before $1318.
80:DBBC  16   8   BCC $80:DBA4
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Restricted weapon sweep

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC
80:DBCD   8   8   BPL $80:DBD4      ; Full update requires bit 7 of +00.
80:DBCF   8   8   JSR $DBF9         ; Skip the normal position snapshot.
80:DBD2   8   8   BRA $80:DBDC
```

### 80:DBD4

Restricted fallback

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; For the other occupied slots, only negative +0E requests a submission.
80:DBD8   8   8   JSL $02D636
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Recheck the sweep selector before advancing.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 80:DBEF

Preserve prior coordinates

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Save integer X in +22 and Y in +24.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24
80:DBF9  16   8   SEP #$20
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Both dispatch paths clear bit 7 in +0E.
```

### 80:DA3B

Fixed owner dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DA3B   8   8   LDA $0CC8
80:DA3E   8   8   BEQ $80:DA4D
80:DA40   8   8   PEA $0CC8
80:DA43   8   8   PLD               ; Install D=$0CC8 only when occupied.
80:DA44   8   8   LDA $0A
80:DA46   8   8   ASL A
80:DA47   8   8   TAX
80:DA48   8   8   JSR ($DA71,X)     ; Double +0A for a separate fixed-slot directory.
80:DA4B   8   8   SEP #$30
80:DA4D   8   8   RTS
```

### 80:DA75

Ride Armor bridge

```asm
; Source    M   X   Instruction       Interpretation
80:DA75   8   8   JSL $0393ED       ; Enter $03:93ED with D pointing to the fixed record.
80:DA79   8   8   RTS
```

### 80:DA7A

Alternate fixed record

```asm
; Source    M   X   Instruction       Interpretation
80:DA7A   8   8   JSL $03A822       ; The same slot also supports a different owner.
80:DA7E   8   8   RTS
```

### 04:CB74

Weapon receiver scan

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27
04:CB7C   8  16   BEQ $04:CBBF
04:CB7E   8  16   LDA $30           ; Nonzero receiver +30 blocks the entire scan.
04:CB80   8  16   BNE $04:CBBF
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF
04:CB86   8  16   LDX #$10D8        ; The scan starts at $10D8 using a wide index.
04:CB89   8  16   SEP #$20
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Nonzero weapon +30 skips it.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2      ; Neither $19 nor $1A takes the $12 exception.
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3
04:CBA0   8  16   BRA $04:CBAA
```

### 03:93ED

Ride Armor main update

```asm
; Source    M   X   Instruction       Interpretation
03:93ED   8   8   REP #$20
03:93EF  16   8   LDA $0A0E
03:93F2  16   8   STA $36
03:93F4  16   8   LDA $0A12
03:93F7  16   8   STA $3A
03:93F9  16   8   LDA $05
03:93FB  16   8   STA $22           ; Save integer position before dispatch.
03:93FD  16   8   LDA $08
03:93FF  16   8   STA $24
03:9401  16   8   SEP #$20
03:9403   8   8   LDX $01
03:9405   8   8   JSR ($9415,X)     ; Select a mode by +01 in the fixed slot.
03:9408   8   8   LDA #$20
03:940A   8   8   TRB $4C
03:940C   8   8   LDA $11
03:940E   8   8   AND #$3F
03:9410   8   8   ORA $33
03:9412   8   8   STA $11           ; Refresh the attributes that the weapon reads at $0CD9.
03:9414   8   8   RTL
```

### 03:A5D4

Request attachment

```asm
; Source    M   X   Instruction       Interpretation
03:A5D4   8   8   STA $0000         ; Save requested weapon type in absolute scratch.
03:A5D7   8   8   JSL $02D8C4       ; Request a weapon slot. A is narrow and X wide on return.
```

### 03:A5DB

Conditional allocation

```asm
; Source    M   X   Instruction       Interpretation
03:A5DB   8  16   BNE $03:A5E9      ; Failure skips every slot write, preserving A=1 from the allocator.
03:A5DD   8  16   INC $0000,X       ; On success increment +00 to 1.
03:A5E0   8  16   LDA $0000
03:A5E3   8  16   STA $000A,X       ; Copy the requested ID and clear subtype. No parent pointer is necessary.
03:A5E6   8  16   STZ $000B,X
03:A5E9   8  16   SEP #$10          ; Narrow indexes and return with A equal to requested ID or 1.
03:A5EB   8   8   RTS
```

### 02:D8C4

Search player weapon pool

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30
02:D8C6  16  16   LDX #$10D8
02:D8C9  16  16   LDA $0000,X       ; Success requires a zero word across +00 and +01.
02:D8CC  16  16   BEQ $02:D8C1
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Test nine candidates $40 apart.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Return A=1 when full.
02:D8DD   8  16   RTL
```

### 02:D8C1

Successful search

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Return byte A, wide X and Z set.
02:D8C3   8  16   RTL
```

### 03:A267

Owner action handoff

```asm
; Source    M   X   Instruction       Interpretation
03:A267   8   8   LDX $3E
03:A269   8   8   BNE $03:A271      ; Skip the player fields when fixed +3E is nonzero, retaining A either way.
03:A26B   8   8   STA $0A53
03:A26E   8   8   STZ $09DB
03:A271   8   8   RTS
```

### 04:CBA2

Receiver contact

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C
04:CBA4   8  16   BEQ $04:CBBF
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF
04:CBAA   8  16   JSL $04CC5C       ; Neither $19 nor $1A matches the $0C or $15 exclusions.
04:CBAE   8  16   BCC $04:CBB3
04:CBB0   8  16   JMP $CEDC         ; Carry set forwards the first overlap to damage.
```

### 04:CC5C

Receiver descriptor guard

```asm
; Source    M   X   Instruction       Interpretation
04:CC5C   8  16   PHY
04:CC5D   8  16   LDY $20
04:CC5F   8  16   BNE $04:CC64      ; Require a nonzero receiver box.
04:CC61   8  16   PLY
04:CC62   8  16   CLC
04:CC63   8  16   RTL
```

### 04:CC64

Weapon descriptor guard

```asm
; Source    M   X   Instruction       Interpretation
04:CC64   8  16   LDY $0020,X
04:CC67   8  16   BNE $04:CC6C      ; Require a nonzero +20 on the weapon too.
04:CC69   8  16   PLY
04:CC6A   8  16   CLC
04:CC6B   8  16   RTL
```

### 03:946F

Ride Armor active gate

```asm
; Source    M   X   Instruction       Interpretation
03:946F   8   8   JSR $A5EC
03:9472   8   8   BCC $03:9479      ; Carry clear continues toward the action table. Carry set releases the fixed slot.
03:9474   8   8   JSL $02D928
03:9478   8   8   RTS
```

### 03:A144

Owner retirement

```asm
; Source    M   X   Instruction       Interpretation
03:A144   8   8   JSL $02D928       ; Clear the fixed slot header.
03:A148   8   8   RTS
```

### 03:97CE

First launch site

```asm
; Source    M   X   Instruction       Interpretation
03:97CE   8   8   LDX $03
03:97D0   8   8   BNE $03:97E6      ; Only zero +03 attempts allocation.
03:97D2   8   8   INC $03
03:97D4   8   8   LDA #$19
03:97D6   8   8   JSR $A5D4         ; Request ID $19 once, before installing script 2.
03:97D9   8   8   INC A
03:97DA   8   8   STA $1F1E         ; Store $1A on success or 2 on failure.
03:97DD   8   8   LDA #$02
03:97DF   8   8   JSR $A267
03:97E2   8   8   JSL $04B967
03:97E6   8   8   LDA $0F
03:97E8   8   8   BPL $03:97EF      ; A negative script marker switches owner action.
03:97EA   8   8   LDA #$02
03:97EC   8   8   JMP $A272
```

### 03:9ADA

Second launch site

```asm
; Source    M   X   Instruction       Interpretation
03:9ADA   8   8   LDX $03
03:9ADC   8   8   BNE $03:9AF2
03:9ADE   8   8   INC $03           ; Advance +03 before calling the allocator.
03:9AE0   8   8   LDA #$19
03:9AE2   8   8   JSR $A5D4         ; Spawn $19 and install script 5 even if allocation fails.
03:9AE5   8   8   INC A
03:9AE6   8   8   STA $1F1E
03:9AE9   8   8   LDA #$05
03:9AEB   8   8   JSR $A267
03:9AEE   8   8   JSL $04B967
03:9AF2   8   8   LDA $2B
03:9AF4   8   8   ORA $2C
03:9AF6   8   8   BIT #$04
03:9AF8   8   8   BEQ $03:9AFF      ; Test combined terrain bit 2.
03:9AFA   8   8   LDA #$0A
03:9AFC   8   8   JMP $A272
```

### 03:9C28

Third launch site

```asm
; Source    M   X   Instruction       Interpretation
03:9C28   8   8   LDX $03
03:9C2A   8   8   BNE $03:9C40
03:9C2C   8   8   INC $03
03:9C2E   8   8   LDA #$19
03:9C30   8   8   JSR $A5D4         ; Request $19 once with script 8.
03:9C33   8   8   INC A
03:9C34   8   8   STA $1F1E
03:9C37   8   8   LDA #$08
03:9C39   8   8   JSR $A267
03:9C3C   8   8   JSL $04B967
03:9C40   8   8   DEC $4F           ; Decrement owner +4F before testing combined terrain.
03:9C42   8   8   LDA $2B
03:9C44   8   8   ORA $2C
03:9C46   8   8   BIT #$04
03:9C48   8   8   BNE $03:9C4F
03:9C4A   8   8   LDA #$18
03:9C4C   8   8   JMP $A272
```

### 03:9C80

Additional launch code with unverified caller

```asm
; Source    M   X   Instruction       Interpretation
03:9C80   8   8   LDX $03
03:9C82   8   8   BNE $03:9C98
03:9C84   8   8   INC $03
03:9C86   8   8   LDA #$19
03:9C88   8   8   JSR $A5D4         ; Request $19 once with script $12.
03:9C8B   8   8   INC A
03:9C8C   8   8   STA $1F1E
03:9C8F   8   8   LDA #$12
03:9C91   8   8   JSR $A267
03:9C94   8   8   JSL $04B967
03:9C98   8   8   DEC $4F           ; Decrement owner +4F before testing combined terrain.
03:9C9A   8   8   LDA $2B
03:9C9C   8   8   ORA $2C
03:9C9E   8   8   BIT #$04
03:9CA0   8   8   BNE $03:9CA7
03:9CA2   8   8   LDA #$18
03:9CA4   8   8   JMP $A272
```

### 03:9E48

Action $1A substep dispatch

```asm
; Source    M   X   Instruction       Interpretation
03:9E48   8   8   LDX $03
03:9E4A   8   8   JMP ($9E4D,X)     ; Enter through the owner substep table.
```

### 03:9E59

Action $1A launch site

```asm
; Source    M   X   Instruction       Interpretation
03:9E59   8   8   LDA #$02
03:9E5B   8   8   STA $03           ; Move +03 to 2 before the request.
03:9E5D   8   8   LDA #$19
03:9E5F   8   8   JSR $A5D4         ; Request ID $19 with script $0B.
03:9E62   8   8   INC A
03:9E63   8   8   STA $1F1E
03:9E66   8   8   LDA #$0B
03:9E68   8   8   JSR $A267
03:9E6B   8   8   JSL $04B967
```

### 03:9E6F

Continue action $1A

```asm
; Source    M   X   Instruction       Interpretation
03:9E6F   8   8   LDA $09CC
03:9E72   8   8   AND #$0F
03:9E74   8   8   BNE $03:9E7C      ; Only a multiple of 16 reaches the optional call.
03:9E76   8   8   LDA #$35
03:9E78   8   8   JSL $01802B
03:9E7C   8   8   JSR $A25C
03:9E7F   8   8   BEQ $03:9E86
03:9E81   8   8   LDA #$16
03:9E83   8   8   JMP $A272
```

### 03:9EDD

Exclude another request

```asm
; Source    M   X   Instruction       Interpretation
03:9EDD   8   8   LDA $0B
03:9EDF   8   8   BIT #$02
03:9EE1   8   8   BNE $03:9EFD
03:9EE3   8   8   BIT $0F
03:9EE5   8   8   BVS $03:9EEC
03:9EE7   8   8   LDA #$22
03:9EE9   8   8   JSR $A5D4         ; This branch requests $22 through the same helper, outside the $19 to $1A pair.
03:9EEC   8   8   DEC $4F
03:9EEE   8   8   BNE $03:9EFD
03:9EF0   8   8   LDA #$06
03:9EF2   8   8   STA $03
03:9EF4   8   8   LDA #$0E
03:9EF6   8   8   JSR $A267
03:9EF9   8   8   JSL $04B967
03:9EFD   8   8   JSL $04B94A
03:9F01   8   8   RTS
```

### 03:A272

Owner action change

```asm
; Source    M   X   Instruction       Interpretation
03:A272   8   8   STA $02
03:A274   8   8   STZ $03           ; Reset substep after changing the action.
03:A276   8   8   RTS
```

### 04:CC6C

Read geometry

```asm
; Source    M   X   Instruction       Interpretation
04:CC6C   8  16   REP #$20
04:CC6E  16  16   PHX
04:CC6F  16  16   LDA $0005,X       ; Copy the weapon's X and Y.
04:CC72  16  16   STA $0004
04:CC75  16  16   LDA $0008,X
04:CC78  16  16   STA $0006
04:CC7B  16  16   LDA $05
04:CC7D  16  16   STA $000C
04:CC80  16  16   LDA $08
04:CC82  16  16   STA $000E
04:CC85  16  16   SEP #$20
04:CC87   8  16   LDA $0011,X       ; Copy both attribute bytes for facing-aware offsets.
04:CC8A   8  16   STA $0008
04:CC8D   8  16   LDA $11
04:CC8F   8  16   STA $0009
04:CC92   8  16   LDY $0020,X       ; Use weapon +20 as a data-bank descriptor.
04:CC95   8  16   LDX $20
04:CC97   8  16   PHD
04:CC98   8  16   PEA $0000
04:CC9B   8  16   PLD
04:CC9C   8  16   LDA $0002,X
04:CC9F   8  16   CLC
04:CCA0   8  16   ADC $0002,Y       ; Add horizontal half-extents before testing overlap.
04:CCA3   8  16   STA $00
04:CCA5   8  16   STZ $01
04:CCA7   8  16   LDA $0003,X
04:CCAA   8  16   CLC
04:CCAB   8  16   ADC $0003,Y
04:CCAE   8  16   STA $02
```

### 04:CEDC

Read weapon-specific response

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33
04:CEDE   8  16   REP #$20
04:CEE0  16  16   STX $1F30
04:CEE3  16  16   LDA $000A,X       ; Isolate the ID byte as the damage column, without doubling it.
04:CEE6  16  16   AND #$00FF
04:CEE9  16  16   STA $0000
04:CEEC  16  16   LDA $28
04:CEEE  16  16   AND #$00FF
04:CEF1  16  16   ASL A
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; Look up the row displacement with twice receiver +28.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add the weapon column to that row.
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20
04:CEFD   8  16   STZ $0005
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA
04:CF0E   8  16   LDA $E4A5,Y       ; Read the resulting response byte. Its sign determines whether additional handling is required.
04:CF11   8  16   BPL $04:CF22
```

### 80:D973

Choose fixed-controller pass

```asm
; Source    M   X   Instruction       Interpretation
80:D973   8   8   STZ $1F1E         ; Reset $1F1E before considering the owner.
80:D976   8   8   LDX $1F27
80:D979   8   8   BEQ $80:D980      ; Zero $1F27 admits the normal fixed actor sweep.
80:D97B   8   8   JSR $DA4E
80:D97E   8   8   BRA $80:D983
```

### 80:D980

Owner before early weapon pass

```asm
; Source    M   X   Instruction       Interpretation
80:D980   8   8   JSR $DA3B         ; Update fixed actor before the weapon sweeps.
80:D983   8   8   STZ $0CF4
80:D986   8   8   LDX $1F24
80:D989   8   8   BNE $80:D98F
80:D98B   8   8   JSL $048000
80:D98F   8   8   STZ $0A04
80:D992   8   8   LDA $1F35
80:D995   8   8   BNE $80:D9B1      ; Nonzero $1F35 skips the early weapon pass.
80:D997   8   8   LDA $1F25
80:D99A   8   8   BEQ $80:D9A1      ; Zero $1F25 admits a normal sweep, otherwise select the restricted pass.
80:D99C   8   8   JSR $DBC1
80:D99F   8   8   BRA $80:D9A4
```

### 80:D9A1

Early normal sweep

```asm
; Source    M   X   Instruction       Interpretation
80:D9A1   8   8   JSR $DB9F         ; A fresh +00=1 weapon can dispatch here.
```

### 80:D9D8

Late weapon pass

```asm
; Source    M   X   Instruction       Interpretation
80:D9D8   8   8   LDA $1F35
80:D9DB   8   8   BEQ $80:D9F7      ; Check $1F35 again and skip if zero.
80:D9DD   8   8   LDA $1F25
80:D9E0   8   8   BEQ $80:D9E7      ; Use $1F25 to choose sweep again.
80:D9E2   8   8   JSR $DBC1
80:D9E5   8   8   BRA $80:D9EA
```

### 80:D9E7

Late normal sweep

```asm
; Source    M   X   Instruction       Interpretation
80:D9E7   8   8   JSR $DB9F         ; Run the normal pass at this later point.
```

### 03:94E8

Ride Armor action dispatch

```asm
; Source    M   X   Instruction       Interpretation
03:94E8   8   8   LDX $02
03:94EA   8   8   JSR ($9516,X)     ; Index the action table by raw +02. Four verified offsets lead to requests for weapon $19.
03:94ED   8   8   JSR $A554
03:94F0   8   8   JSL $04C0F7       ; Evaluate terrain after the action handler.
03:94F4   8   8   BIT $0B
03:94F6   8   8   BVC $03:94FB
03:94F8   8   8   JSR $A39E
03:94FB   8   8   JSR $A4A3
03:94FE   8   8   JSR $A4B7
03:9501   8   8   LDA $0B
03:9503   8   8   BIT #$04
03:9505   8   8   BNE $03:9510
03:9507   8   8   LDA $26
03:9509   8   8   LSR A
03:950A   8   8   BCS $03:9510
03:950C   8   8   JSL $02D611       ; Optionally submit the owner.
03:9510   8   8   JSR $A4D0
03:9513   8   8   JMP $A44E
```

### 03:97EF

Advance first owner script

```asm
; Source    M   X   Instruction       Interpretation
03:97EF   8   8   JSL $04B94A       ; The script service updates +0F on transitions. The weapon reads this same byte as $0CD7.
03:97F3   8   8   RTS
```

### 04:B998

Commit script flags

```asm
; Source    M   X   Instruction       Interpretation
04:B998  16   8   STA $14
04:B99A  16   8   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Update the script timer.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Copy byte 1 into +0F, supplying the attachment gate and selector.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17
04:B9AF   8   8   PLB
04:B9B0   8   8   PLP               ; Restore saved widths.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-hangerter.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-ride-dock.md`
- `docs/enemies/native/x3-weapon-scan.md`
- `EnemyExtractor/RomImage.cs`

## Open questions

- The bank $06 assumption for hitboxes and receiver rows follows the contact ABI. The records describe local geometry before facing transforms. Response bytes are lookup results, not guaranteed HP changes.
- Five code sites request $19, with four tied to action-table entries. A fifth site at $03:9C80 starts script $12, but a direct caller for that routine was not established. The word at action offset $16 targets $03:9D03, a different action. The body supplies $1A by promotion. Other indirect producers were not ruled out. The fixed slot also supports a scene controller. This attachment checks flags rather than owner type or occupancy.
- The scheduler permits immediate dispatch of a newly occupied slot on an ordinary pass. A restricted sweep does not fully dispatch the initial +00=1. Actual input routes, marker durations, live contact order, final damage and end-to-end parity remain unverified.
