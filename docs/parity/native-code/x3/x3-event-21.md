# X3 — Doppler I corridor changes and queued map updates

US X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The only surveyed type 2 ID $21 placement is stage $0A index 95 at (4992,1664), subtype and flags zero. Reading $3C:CE5F and expanding all 129 source records matched the package's type, ID, subtype, X, Y and flags in order. Record $3C:F4C3 is the third of five rows in column $9C. Its compact marker is $7E:FBDD. The handler applies both corridor patches when the officer result nibble is $0F and there is no other occupied slot with this ID. It does not choose a boss ID. Separate type 3 records 127 and 128 place $45 and $5A. All 42 original and replacement map IDs and coordinates match the packaged BitAndByteDestroyed variant. The native writes precede visibility checks. A horizontal comparison equal to $0130 admits the cell without a Y test. Camera X outside [$1300,$1600) schedules retirement on the following dispatch.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot at $1D18 + index * $10, index 0..15 | +$00 | 2 | Zero header means free. Activation increments the low byte. Duplicate detection tests both bytes. | `00:DF75`, `04:D3F0`, `02:D92A` |
| Type 2 slot at $1D18 + index * $10, index 0..15 | +$01 | 1 | Even offset into three handler words. State zero tries patches, 2 monitors scroll and 4 retires. | `3A:FA4A`, `3A:FA75`, `3A:FA91` |
| Type 2 slot at $1D18 + index * $10, index 0..15 | +$05 | 2 | Integer X $1380 for this marker. Not the patch origin. | `00:DF6B`, `00:DF72` |
| Type 2 slot at $1D18 + index * $10, index 0..15 | +$08 | 2 | Integer Y $0680 for this marker. | `00:DF53`, `00:DF59` |
| Type 2 slot at $1D18 + index * $10, index 0..15 | +$0A | 1 | Event ID $21, also the duplicate key. | `00:DF5F`, `04:D3F7`, `04:D3FA` |
| Type 2 slot at $1D18 + index * $10, index 0..15 | +$0B | 1 | Subtype $00 in the package. The two anchor indices come from immediate loads. | `00:DF65`, `3A:FA69`, `3A:FA6E` |
| Type 2 slot at $1D18 + index * $10, index 0..15 | +$0C | 2 | Bank-$7E offset of the source row, $FBDD for stage index 95. | `00:DF7C`, `02:D906` |
| WRAM $7E:FBDD | +$00 | 1 | A claim writes 1. Rejection writes $87, which a rebuild preserves. Both values block admission until a corresponding reset. | `00:DDEE`, `00:DF1E`, `00:DF4A`, `02:D911` |
| WRAM $7E:FBDD | +$01 | 2 | Cached Y tested against the scan band before claiming a slot. | `00:DDFC`, `00:DF0B` |
| WRAM $7E:FBDD | +$03 | 2 | Little-endian offset $F4C3 in the event stream bank $3C. | `00:DE03`, `00:DF27` |
| Stage $0A source record $3C:F4C3 | +$00 | 1 | Low nibble 2 selects the type 2 pool. | `00:DF34`, `00:DF36` |
| Stage $0A source record $3C:F4C3 | +$03 | 1 | Event ID $21. | `00:DF5C` |
| Stage $0A source record $3C:F4C3 | +$04 | 1 | Subtype zero. | `00:DF62` |
| Stage $0A source record $3C:F4C3 | +$05 | 2 | X in the low 13 bits. Bit 15 is clear because two more records follow in this column. | `00:DE14`, `00:DF68`, `00:DF6E` |
| Low WRAM | +$1FD8 | 1 | Bit result in bits 0..1, Byte result in 2..3. Both two-bit fields must equal 3. | `3A:FA55`, `3A:FA58`, `3A:FA5A` |
| Low WRAM | +$1E5D | 2 | Unsigned foreground camera X used for slot lifetime and the horizontal visibility check. | `3A:FA7E`, `02:C509` |
| Low WRAM | +$1E60 | 2 | Foreground camera Y used for queue qualification only. | `02:C50E` |
| Bank $06 anchor data | +$E0A1 | 2 | Two one-byte patch selectors, $07 then $08. | `3A:FAB5` |
| Bank $06 anchor data | +$E0A3 | 8 | Two records with word X then word Y. Four bytes per record, indexed by the original byte row times four. | `3A:FA9E`, `3A:FAA8` |
| Low WRAM | +$2C | 2 | Temporarily holds the owner address during duplicate detection, then patch origin X. | `04:D405`, `3A:FAA5`, `02:C496` |
| Low WRAM | +$2E | 2 | Patch origin Y. | `3A:FAAF`, `02:C49F` |
| Low WRAM | +$20 | 2 | Current descriptor pointer in DBR $05. A run's source offset is relative to this base. | `02:C436`, `02:C4A8` |
| Low WRAM | +$24 | 2 | Current replacement pointer. The queue packer reuses this scratch word only after the column's map writes finish. | `02:C4AA`, `02:C4C2`, `02:C693` |
| Low WRAM | +$1FE4 | 2 | Number of qualifying cells in this run, zero to seven. The command writer consumes the count. | `02:C46A`, `02:C4F6`, `02:C6BA` |
| Low WRAM | +$1FE6 | 2 | Latch for the first qualifying cell. One source and one address are saved per qualifying run. | `02:C467`, `02:C4F9`, `02:C4FE` |
| Low WRAM | +$1FE8 | 2 | Run control bits 7 and 0 retained for the command flags. | `02:C48F`, `02:C667` |
| Low WRAM | +$1FEA | 2 | Word displacement 2 advances Y and selects the vertical packing branch. | `02:C470`, `02:C480`, `02:C483`, `02:C4D0`, `02:C6A8` |
| Low WRAM | +$A6 | 2 | Producer offset from $7E:F000. The next append masks it with $07FF. | `02:C643`, `02:C646`, `02:C6C7` |
| Paired queue records in bank $7E | +$00 | 1 | Flags $81 for each reviewed vertical run. | `02:C66A`, `02:C66C` |
| Paired queue records in bank $7E | +$01 | 2 | Destination in words. The second descriptor targets the adjacent word. | `02:C673`, `02:C678` |
| Paired queue records in bank $7E | +$03 | 1 | Payload length in bytes, four per qualifying cell. The payload begins at offset 4. | `02:C683`, `02:C685` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7A3` | `48 FA 3A` | encoded | `3A:FA48` | `80:F7A2` | Long operand of the recorded JSL and RTS veneer. |
| `3C:CE5F` | `F3 F1` | `3C` | `3C:F1F3` | `00:DD8B` | Stage $0A stream pointer indexed through data bank $3C with two bytes per stage. |
| `3A:FA4F` | `55 FA` | `3A` | `3A:FA55` | `3A:FA4C` | Byte offset 0 selects officer gate in the bank-$3A word table. |
| `3A:FA51` | `7C FA` | `3A` | `3A:FA7C` | `3A:FA4C` | Byte offset 2 selects retention window in the bank-$3A word table. |
| `3A:FA53` | `78 FA` | `3A` | `3A:FA78` | `3A:FA4C` | Byte offset 4 selects cleanup in the bank-$3A word table. |
| `3A:FA5F` | `02 D9 02` | encoded | `02:D902` | `3A:FA5E` | Write the linked rejection marker and clear this slot. |
| `3A:FA63` | `E8 D3 04` | encoded | `04:D3E8` | `3A:FA62` | Count occupied entries with the same ID except self. |
| `3A:FA6C` | `94 FA` | `3A` | `3A:FA94` | `3A:FA6B` | Index zero selects the lower corridor. |
| `3A:FA71` | `94 FA` | `3A` | `3A:FA94` | `3A:FA70` | Index one selects the upper corridor. |
| `3A:FA79` | `28 D9 02` | encoded | `02:D928` | `3A:FA78` | Clear without changing the source marker. |
| `3A:FAB9` | `11 C4 02` | encoded | `02:C411` | `3A:FAB8` | Apply one relative patch while retaining the supplied origin. |
| `05:E7C9` | `44 EE` | `05` | `05:EE44` | `02:C433` | Patch $07. Directory base $05:E739 plus $82 and twice the selector. |
| `05:E7CB` | `5B EE` | `05` | `05:EE5B` | `02:C433` | Patch $08. The next word of the same stage directory. |
| `02:C4B4` | `1B BF 04` | encoded | `04:BF1B` | `02:C4B3` | Calculate the foreground map word offset for this cell. |
| `02:C4C9` | `EF C4` | `02` | `02:C4EF` | `02:C4C8` | Check queue eligibility after the cell write. |
| `02:C4F0` | `09 C5` | `02` | `02:C509` | `02:C4EF` | Return the effective unsigned comparison flags. |
| `02:C506` | `19 C7` | `02` | `02:C719` | `02:C505` | Latch the first queued destination. |
| `02:C4E6` | `5A C5` | `02` | `02:C55A` | `02:C4E5` | Handle a nonempty run. |
| `02:C568` | `E9 C5` | `02` | `02:C5E9` | `02:C567` | Check vertical wrapping. |
| `02:C580` | `43 C6` | `02` | `02:C643` | `02:C57F` | Prepare the paired queue commands. |
| `02:C6AE` | `F4 C6` | `02` | `02:C6F4` | `02:C6AD` | Pack the vertical payload. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD75

Locate the stage event stream and compact row base.

```asm
; Source    M   X   Instruction       Interpretation
00:DD75   8   8   PHB
00:DD76   8   8   PHD
00:DD77   8   8   PHP
00:DD78   8   8   REP #$20          ; Widen A, then zero D so the builder uses low scratch addresses.
00:DD7A  16   8   LDA #$0000
00:DD7D  16   8   TCD
00:DD7E  16   8   SEP #$30          ; Make the stage and its doubled index bytes.
00:DD80   8   8   LDA #$3C
00:DD82   8   8   PHA
00:DD83   8   8   PLB               ; Install data bank $3C.
00:DD84   8   8   LDA $1FAE
00:DD87   8   8   ASL A             ; Stage $0A supplies index $14.
00:DD88   8   8   TAX
00:DD89   8   8   REP #$20
00:DD8B  16   8   LDA $CE4B,X       ; Read the stage pointer at $3C:CE5F, which gives $F1F3.
00:DD8E  16   8   STA $10
00:DD90  16   8   LDA #$F800
00:DD93  16   8   STA $14           ; Initialize the directory cursor at $F800. Column $9C uses word address $F938.
00:DD95  16   8   LDA #$FA02
00:DD98  16   8   STA $18           ; Rows begin at $FA02. Index 95 uses $FA02 + 95 * 5 = $FBDD.
00:DD9A  16   8   STZ $00
00:DD9C  16   8   DEC $00
00:DD9E  16   8   REP #$30          ; Select word A and indexes for stream traversal.
00:DDA0  16  16   LDA ($10)
00:DDA2  16  16   AND #$00FF
00:DDA5  16  16   STA $02           ; Store a single column number.
00:DDA7  16  16   INC $10
00:DDA9  16  16   CMP $00
00:DDAB  16  16   BEQ $00:DE1B      ; A repeated previous column terminates the source list.
```

### 00:DDCD

Associate each five-byte WRAM row with its seven-byte source record.

```asm
; Source    M   X   Instruction       Interpretation
00:DDCD  16  16   LDX $10           ; For index 95 the bank-$3C record starts at $F4C3.
00:DDCF  16  16   LDA ($10)
00:DDD1  16  16   AND #$00FF
00:DDD4  16  16   STA $04
00:DDD6  16  16   INC $10
00:DDD8  16  16   LDA ($10)
00:DDDA  16  16   STA $06           ; Save the record's Y word. This placement uses $0680.
00:DDDC  16  16   INC $10
00:DDDE  16  16   INC $10
00:DDE0  16  16   PHB
00:DDE1  16  16   SEP #$20
00:DDE3   8  16   LDA #$7E
00:DDE5   8  16   PHA
00:DDE6   8  16   PLB               ; Switch to bank $7E to rebuild the compact row.
00:DDE7   8  16   REP #$20
00:DDE9  16  16   LDA ($18)
00:DDEB  16  16   AND #$00FF
00:DDEE  16  16   CMP #$0087
00:DDF1  16  16   BEQ $00:DDF8      ; An existing $87 at the same row address survives this rebuild.
00:DDF3  16  16   LDA #$0000
00:DDF6  16  16   STA ($18)         ; Clear other markers. The word write also touches the next byte.
00:DDF8  16  16   INC $18
00:DDFA  16  16   LDA $06
00:DDFC  16  16   STA ($18)         ; Install Y at row +1.
00:DDFE  16  16   INC $18
00:DE00  16  16   INC $18
00:DE02  16  16   TXA
00:DE03  16  16   STA ($18)         ; Install the source record offset at row +3. Index 95 points back to $3C:F4C3.
00:DE05  16  16   INC $18
00:DE07  16  16   INC $18
00:DE09  16  16   PLB               ; Restore the source bank before the column-end test.
00:DE0A  16  16   INC $10
00:DE0C  16  16   INC $10
00:DE0E  16  16   INC $10
00:DE10  16  16   LDA ($10)
00:DE12  16  16   INC $10
00:DE14  16  16   AND #$0080
00:DE17  16  16   BEQ $00:DDCD      ; If X bit 15 was clear, read another seven-byte record in this column.
00:DE19  16  16   BRA $00:DDA0      ; Otherwise read another column header.
```

### 00:DF0B

Check the placement's cached vertical coordinate during column admission.

```asm
; Source    M   X   Instruction       Interpretation
00:DF0B  16  16   LDA ($14),Y       ; Y register is 1. Read the cached word at compact row +1.
00:DF0D  16  16   SEC
00:DF0E  16  16   SBC $02           ; Subtract the active camera band top from the row Y.
00:DF10  16  16   CMP $04
00:DF12  16  16   BCC $00:DF1E      ; Unsigned difference below the band height proceeds to the marker test.
00:DF14  16  16   LDA $14
00:DF16  16  16   CLC
00:DF17  16  16   ADC #$0005
00:DF1A  16  16   STA $14           ; Skip a missed record in steps of five bytes.
00:DF1C  16  16   BRA $00:DF04      ; Retry the column-end test.
```

### 00:DF1E

Require an unclaimed row before asking for a type 2 slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DF1E  16  16   LDA ($14)
00:DF20  16  16   AND #$00FF
00:DF23  16  16   BNE $00:DF82      ; Any nonzero marker bypasses allocation. For this row, $01 and $87 both block a new claim.
00:DF25  16  16   INY
00:DF26  16  16   INY
00:DF27  16  16   LDA ($14),Y       ; Y is now 3. Load the corresponding bank-$3C source word.
00:DF29  16  16   STA $18
00:DF2B  16  16   PHB
00:DF2C  16  16   SEP #$20
00:DF2E   8  16   LDA #$3C
00:DF30   8  16   PHA
00:DF31   8  16   PLB               ; Switch DBR to the source bank.
00:DF32   8  16   REP #$20
00:DF34  16  16   LDA ($18)
00:DF36  16  16   AND #$000F        ; Only the low nibble determines the allocation class.
00:DF39  16  16   ASL A             ; Type 2 becomes offset 4 in the allocator dispatch.
00:DF3A  16  16   TAX
00:DF3B  16  16   JSL $02D832       ; The type 2 allocator returns M8/X16 with the free slot in X on success.
```

### 00:DF3F

Record the successful claim and preserve its WRAM backlink.

```asm
; Source    M   X   Instruction       Interpretation
00:DF3F   8  16   BNE $00:DF7F      ; Full pool skips both the marker and slot writes.
00:DF41   8  16   SEP #$20
00:DF43   8  16   PHB
00:DF44   8  16   LDA #$7E
00:DF46   8  16   PHA
00:DF47   8  16   PLB
00:DF48   8  16   LDA #$01
00:DF4A   8  16   STA ($14)         ; Write $01 in bank $7E at the compact row start.
00:DF4C   8  16   PLB               ; Restore DBR $3C to read the raw event fields.
00:DF4D   8  16   LDY #$0001
00:DF50   8  16   LDA ($18),Y
00:DF52   8  16   INY
00:DF53   8  16   STA $0008,X       ; Copy the low Y byte to slot +8.
00:DF56   8  16   LDA ($18),Y
00:DF58   8  16   INY
00:DF59   8  16   STA $0009,X       ; Complete the integer Y word.
00:DF5C   8  16   LDA ($18),Y
00:DF5E   8  16   INY
00:DF5F   8  16   STA $000A,X       ; Copy ID $21 into the type 2 slot.
00:DF62   8  16   LDA ($18),Y
00:DF64   8  16   INY
00:DF65   8  16   STA $000B,X       ; Copy subtype zero. The handler never uses this byte to select a patch.
00:DF68   8  16   LDA ($18),Y
00:DF6A   8  16   INY
00:DF6B   8  16   STA $0005,X
00:DF6E   8  16   LDA ($18),Y
00:DF70   8  16   AND #$1F          ; Retain only five high bits for the 13-bit X coordinate.
00:DF72   8  16   STA $0006,X
00:DF75   8  16   INC $0000,X       ; Mark the slot active.
00:DF78   8  16   REP #$20
00:DF7A  16  16   LDA $14
00:DF7C  16  16   STA $000C,X       ; Store row address $FBDD in slot +$0C for later marker updates.
```

### 80:F7A2

Enter the bank-$3A handler through the recorded type 2 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F7A2   8   8   JSL $3AFA48       ; $80:F6CF + 2 * $21 contains $F7A2. The slot loop selects this short routine with M8/X8.
80:F7A6   8   8   RTS               ; The handler returns long. This near return resumes the type 2 slot loop.
```

### 3A:FA48

Interpret the local state byte as a table displacement.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA48   8   8   SEP #$30          ; Force byte A and byte indexes.
3A:FA4A   8   8   LDX $01           ; Read the current slot's +1 byte.
3A:FA4C   8   8   JMP ($FA4F,X)     ; Offsets 0, 2 and 4 address bank-$3A words. The code does not multiply or bounds-check.
```

### 3A:FA55

Require both officer destruction outcomes.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA55   8   8   LDA $1FD8         ; Read the live story byte at $1FD8.
3A:FA58   8   8   AND #$0F          ; Keep Bit's two bits and Byte's two bits. Higher results, including Vile, cannot affect this comparison.
3A:FA5A   8   8   EOR #$0F          ; XOR produces zero exactly when all four low bits are set.
3A:FA5C   8   8   BEQ $3A:FA62      ; Only that case reaches duplicate detection.
3A:FA5E   8   8   JML $02D902       ; Otherwise mark the originating event row if present and retire immediately.
```

### 3A:FA62

Apply the two patches once on admission.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA62   8   8   JSL $04D3E8       ; Scan all sixteen level slots for another occupied header carrying this ID.
3A:FA66   8   8   TYA               ; The returned Y byte is twice the number of other matches.
3A:FA67   8   8   BNE $3A:FA78      ; A duplicate takes plain cleanup without patching or writing $87.
3A:FA69   8   8   LDX #$00
3A:FA6B   8   8   JSR $FA94         ; Index 0 changes the lower corridor first.
3A:FA6E   8   8   LDX #$01
3A:FA70   8   8   JSR $FA94         ; Index 1 changes the upper corridor next.
3A:FA73   8   8   LDA #$02
3A:FA75   8   8   STA $01           ; Enter state 2 after both synchronous calls. No camera test occurs on the admission dispatch.
3A:FA77   8   8   RTL               ; Return to the veneer.
```

### 3A:FA78

Use plain cleanup on duplicates and delayed retirement.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA78   8   8   JML $02D928       ; Jump past the marker writer. This path leaves the linked row's $01 intact.
```

### 3A:FA7C

Retain the patched slot while camera X lies in the horizontal window.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA7C   8   8   REP #$20          ; Use a 16-bit unsigned comparison for the primary scroll position.
3A:FA7E  16   8   LDA $1E5D
3A:FA81  16   8   CMP #$1300
3A:FA84  16   8   BCC $3A:FA8D      ; Below $1300 branches to retirement scheduling with A still wide.
3A:FA86  16   8   CMP #$1600
3A:FA89  16   8   SEP #$20          ; Restore byte A without changing the second comparison's carry.
3A:FA8B   8   8   BCC $3A:FA93      ; Below $1600 returns directly. Values $1300 through $15FF retain state 2.
```

### 3A:FA8D

Leave cleanup for the next active pass.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA8D  16   8   SEP #$20          ; Both bounds converge here. The lower branch enters M16 and the upper fallthrough M8.
3A:FA8F   8   8   LDA #$04
3A:FA91   8   8   STA $01           ; Store 4 in +1. The map stays changed and this dispatch does not yet release the slot.
3A:FA93   8   8   RTL               ; The in-window branch lands on this same RTL without changing state.
```

### 3A:FA94

Derive a patch origin from a fixed row rather than the placed event's coordinates.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA94   8   8   PHP
3A:FA95   8   8   SEP #$20
3A:FA97   8   8   PHX               ; Preserve the one-byte selector 0 or 1.
3A:FA98   8   8   TXA
3A:FA99   8   8   ASL A             ; Two shifts give the four-byte anchor stride.
3A:FA9A   8   8   ASL A
3A:FA9B   8   8   TAX
3A:FA9C   8   8   REP #$20          ; Use word A and byte X for each coordinate.
3A:FA9E  16   8   LDA $E0A3,X       ; With DBR $06, both X records contain $14E0.
3A:FAA1  16   8   CLC
3A:FAA2  16   8   ADC #$FFF0
3A:FAA5  16   8   STA $002C         ; Save X - 16 = $14D0 in absolute scratch $002C.
3A:FAA8  16   8   LDA $E0A5,X       ; Y anchors are $0790 and $0690.
3A:FAAB  16   8   CLC
3A:FAAC  16   8   ADC #$FFE0
3A:FAAF  16   8   STA $002E         ; Subtract 32 pixels, producing $0770 and $0670.
3A:FAB2  16   8   SEP #$20
3A:FAB4   8   8   PLX               ; Recover the unscaled index.
3A:FAB5   8   8   LDA $E0A1,X       ; Read patch ID $07 or $08 from consecutive bytes at $06:E0A1.
3A:FAB8   8   8   JSL $02C411       ; Pass the byte selector with absolute origin words already populated.
3A:FABC   8   8   PLP               ; Restore caller status.
```

### 3A:FABD

Return from either anchor calculation.

```asm
; Source    M   X   Instruction       Interpretation
3A:FABD   8   8   RTS               ; The two entering JSR sites both use M8/X8.
```

### 04:D3E8

Exclude the current slot when counting matching IDs.

```asm
; Source    M   X   Instruction       Interpretation
04:D3E8   8   8   REP #$30          ; Widen A and indexes to compare absolute slot addresses.
04:D3EA  16  16   LDY #$0000
04:D3ED  16  16   LDX #$1D18        ; Begin at $1D18 with output length Y = 0.
04:D3F0  16  16   LDA $0000,X
04:D3F3  16  16   BEQ $04:D40F      ; Skip a zero header word. Both +0 and +1 participate.
04:D3F5  16  16   SEP #$20
04:D3F7   8  16   LDA $000A,X
04:D3FA   8  16   CMP $0A           ; Compare candidate and owner ID bytes. There is no subtype or position test.
04:D3FC   8  16   REP #$20
04:D3FE  16  16   BNE $04:D40F      ; Different IDs do not enter the result list.
04:D400  16  16   TXA
04:D401  16  16   STA $0000,Y       ; Write the candidate address to low scratch before checking for self.
04:D404  16  16   TDC
04:D405  16  16   STA $002C         ; Save D in $002C temporarily. The patch origin calculation overwrites this word later.
04:D408  16  16   CPX $002C
04:D40B  16  16   BEQ $04:D40F      ; Self does not advance Y. Another match can overwrite its uncounted address.
04:D40D  16  16   INY               ; The two increments count bytes, giving 0 through 30 for at most 15 other slots.
04:D40E  16  16   INY
04:D40F  16  16   TXA
04:D410  16  16   CLC
04:D411  16  16   ADC #$0010        ; Advance to the next $10-byte slot.
04:D414  16  16   TAX
04:D415  16  16   CMP #$1E18
04:D418  16  16   BCC $04:D3F0      ; $1E18 is exclusive. The last candidate base is $1E08.
04:D41A  16  16   SEP #$30          ; Return to byte widths. Every possible Y result fits.
04:D41C   8   8   RTL
```

### 02:D902

Persist the blocked-route marker before releasing the slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D902   8   8   SEP #$20
02:D904   8   8   REP #$10          ; Widen indexes to load a full WRAM offset.
02:D906   8  16   LDX $0C
02:D908   8  16   BEQ $02:D928      ; A null backlink skips the marker write.
02:D90A   8  16   PHB
02:D90B   8  16   LDA #$7E
02:D90D   8  16   PHA
02:D90E   8  16   PLB               ; DBR now addresses bank $7E.
02:D90F   8  16   LDA #$87
02:D911   8  16   STA $0000,X       ; For the recorded placement, write $87 to $7E:FBDD. The compact-row rebuild preserves this value.
02:D914   8  16   PLB               ; Restore DBR.
02:D915   8  16   BRA $02:D928      ; Continue into the same slot clear used by state 4.
```

### 02:D928

Clear three words without restoring map contents.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Widen A for three word writes. Plain cleanup enters X8, and the marker path enters X16. No index is used.
02:D92A  16   8   STZ $00           ; Clear active and state together.
02:D92C  16   8   STZ $02           ; Clear +2 and +3.
02:D92E  16   8   STZ $0E           ; Clear the final two bytes of the 16-byte slot. The row backlink itself is unchanged.
02:D930  16   8   SEP #$20          ; Restore byte A. The dispatch loop normalizes indexes for the next slot.
02:D932   8   8   RTL
```

### 02:C411

Resolve the two stage-relative patch pointers.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP
02:C412   8   8   SEP #$30          ; Normalize A and indexes to bytes before doubling the selector.
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A
02:C419   8   8   TAY               ; Y is the byte displacement 14 or 16.
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Install DBR $05 for directory, descriptor and replacement reads.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Set D to zero for shared scratch.
02:C424   8   8   REP #$31          ; Use word registers and clear carry.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A             ; Twice the stage byte gives $14 for Doppler I.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Read $0082 from $05:E74D. Add twice the patch ID.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; The resulting indices $90 and $92 select the words at $05:E7C9 and $05:E7CB.
02:C436  16  16   STA $20           ; Save $EE44 or $EE5B as the bank-$05 descriptor base.
02:C438  16  16   LDX #$5000
02:C43B  16  16   STX $1FE2         ; Initialize foreground destination base $5000.
02:C43E  16  16   LDX $09C5
02:C441  16  16   STX $1FEE         ; Cache the resource base word from $09C5.
02:C444  16  16   LDX #$0000
02:C447  16  16   LDA ($20)
02:C449  16  16   BNE $02:C44E      ; Neither reviewed descriptor starts with a zero word.
02:C44B  16  16   JMP $C4EB         ; An empty patch restores the caller without writes.
```

### 02:C44E

Select the foreground layer for both descriptors.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A             ; Shift descriptor bit 0 into carry. Both headers begin with $01.
02:C44F  16  16   BCS $02:C460      ; Take the foreground branch with X still zero.
```

### 02:C460

Parse each seven-byte command and prepare a foreground map-cell address.

```asm
; Source    M   X   Instruction       Interpretation
02:C460  16  16   STX $28           ; Layer offset zero selects foreground.
02:C462  16  16   LDY #$0001        ; Skip the one-byte layer header.
02:C465  16  16   REP #$20
02:C467  16  16   STZ $1FE6         ; Clear the first-qualifying-cell latch once per command.
02:C46A  16  16   STZ $1FE4         ; Clear the qualifying count for this run.
02:C46D  16  16   LDX #$0020
02:C470  16  16   STZ $1FEA
02:C473  16  16   LDA ($20),Y       ; Read at descriptor offsets 1, 8, 15 and 22. Each actual command is $8F.
02:C475  16  16   AND #$007F
02:C478  16  16   BEQ $02:C4EB      ; The masked zero byte at offset 22 ends either descriptor.
02:C47A  16  16   LSR A             ; After masking bit 7, shift $0F to seven cells with carry set.
02:C47B  16  16   BCC $02:C486      ; Both descriptors take the vertical fallthrough.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA
02:C483  16  16   INC $1FEA         ; The two increments make coordinate index 2, selecting Y.
02:C486  16  16   STX $08           ; The second transfer destination is one word after the first.
02:C488  16  16   STA $0A           ; Store the seven-cell loop count.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8         ; Retain bits 7 and 0 as command flags $81.
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C
02:C498  16  16   STA $00           ; Add the run's X displacement of 0, 16 or 32 pixels to $14D0.
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E
02:C4A1  16  16   STA $02           ; The Y displacement is zero in all six runs.
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20
02:C4AA  16  16   STA $24           ; Add the relative source offset to this patch's own base. The six bank-$05 starts are $EF44, $EF52, $EF60, $EF6E, $EF7C and $EF8A.
02:C4AC  16  16   INY
02:C4AD  16  16   INY
02:C4AE  16  16   PHY               ; Preserve the next command cursor while computing this cell's scene address.
02:C4AF  16  16   LDA $28
02:C4B1  16  16   BNE $02:C4B9      ; Foreground offset zero skips the alternate layer helper.
02:C4B3  16  16   JSL $04BF1B       ; Use the foreground scene grid and current pixel coordinates to return a byte index in A.
02:C4B7  16  16   BRA $02:C4BD      ; Rejoin the common write path.
```

### 02:C4BD

Commit all 42 cells regardless of visibility.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY               ; Recover the descriptor cursor.
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28           ; The foreground layer adds zero.
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)         ; Read one little-endian replacement word.
02:C4C4  16  16   STA $7E2800,X     ; Unconditionally store the map word. Columns 333..335 cover rows 119..125 then 103..109.
02:C4C8  16  16   JSR $C4EF         ; Only after writing WRAM is this cell checked for a queued update.
02:C4CB  16  16   INC $24           ; Two increments advance by one source word.
02:C4CD  16  16   INC $24
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; Use index 2, the vertical axis for these commands.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010
02:C4D9  16  16   STA $00,X         ; Advance Y by 16 pixels.
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A
02:C4DE  16  16   BNE $02:C4AE      ; Continue until all seven cells were committed.
02:C4E0  16  16   LDA $1FE4
02:C4E3  16  16   BEQ $02:C4E8      ; No qualifying cells means no queued command for this run.
02:C4E5  16  16   JSR $C55A         ; Otherwise prepare the two column transfers.
02:C4E8  16  16   JMP $C467         ; Resume at the same descriptor's next command.
```

### 02:C4EB

Restore the outer handler environment.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Restore DBR before the next anchor row.
02:C4EC  16  16   PLD               ; Return D to the current type 2 slot.
02:C4ED  16  16   PLP               ; Restore the caller's saved widths.
```

### 02:C4EE

Finish this patch.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; The route calls with byte registers. Return to $3A:FABC.
```

### 02:C4EF

Count eligible cells and latch the first source and destination.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EF  16  16   JSR $C509         ; The helper returns comparison flags from either X or Y.
02:C4F2  16  16   BEQ $02:C4F6      ; Equality is accepted before carry is checked. This matters when the X test returned early.
02:C4F4  16  16   BCS $02:C508      ; Carry set and Z clear means strictly above the returned bound.
02:C4F6  16  16   INC $1FE4         ; Count the accepted cell.
02:C4F9  16  16   LDA $1FE6
02:C4FC  16  16   BNE $02:C508      ; Later qualifying cells only increase the count.
02:C4FE  16  16   INC $1FE6         ; Remember the first qualifying cell.
02:C501  16  16   LDA $24
02:C503  16  16   STA $1C           ; Latch its replacement word pointer before the parser advances it.
02:C505  16  16   JSR $C719         ; Compute the first destination from the current coordinates.
02:C508  16  16   RTS
```

### 02:C509

Choose the camera coordinates for the foreground.

```asm
; Source    M   X   Instruction       Interpretation
02:C509  16  16   LDA #$1E5D
02:C50C  16  16   STA $14           ; Set the X pointer to $1E5D.
02:C50E  16  16   LDA #$1E60
02:C511  16  16   STA $18           ; Set the Y pointer to $1E60.
02:C513  16  16   LDA $28
02:C515  16  16   BEQ $02:C521      ; Offset zero uses these foreground pointers.
```

### 02:C521

Check horizontal and vertical margins with unsigned word arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
02:C521  16  16   LDA ($14)
02:C523  16  16   CLC
02:C524  16  16   ADC #$0080        ; Reference X is camera X plus 128.
02:C527  16  16   STA $22
02:C529  16  16   LDA $00
02:C52B  16  16   AND #$FFF0        ; Align the cell left edge to 16 pixels.
02:C52E  16  16   CLC
02:C52F  16  16   ADC #$0008        ; Use the cell center.
02:C532  16  16   SEC
02:C533  16  16   SBC $22
02:C535  16  16   CLC
02:C536  16  16   ADC #$0098
02:C539  16  16   CMP #$0130        ; For these aligned cells compare (X - cameraX + 32) modulo 65536 with 304.
02:C53C  16  16   BCS $02:C559      ; Greater or equal returns immediately. Equality at camera X $13C0, $13D0 or $13E0 is accepted by $02:C4F2 without reading camera Y.
02:C53E  16  16   LDA ($18)
02:C540  16  16   CLC
02:C541  16  16   ADC #$0070        ; Only a strictly smaller X result reaches the second comparison. Reference Y is camera Y plus 112.
02:C544  16  16   STA $22
02:C546  16  16   LDA $02
02:C548  16  16   AND #$FFF0
02:C54B  16  16   CLC
02:C54C  16  16   ADC #$0008
02:C54F  16  16   SEC
02:C550  16  16   SBC $22
02:C552  16  16   CLC
02:C553  16  16   ADC #$0078
02:C556  16  16   CMP #$00F0        ; Compare (Y - cameraY + 16) modulo 65536 with 240. Equality is accepted by the caller.
02:C559  16  16   RTS               ; RTS preserves the returned comparison flags.
```

### 02:C719

Calculate the first queued address for a vertical run.

```asm
; Source    M   X   Instruction       Interpretation
02:C719  16  16   LDA $00
02:C71B  16  16   AND #$0100        ; X bit 8 supplies the page. It is zero for all three columns.
02:C71E  16  16   ASL A
02:C71F  16  16   ASL A
02:C720  16  16   CLC
02:C721  16  16   ADC $1FE2
02:C724  16  16   STA $0C           ; Start at $5000 on this page.
02:C726  16  16   LDA $00
02:C728  16  16   AND #$00F0
02:C72B  16  16   LSR A
02:C72C  16  16   LSR A
02:C72D  16  16   LSR A
02:C72E  16  16   STA $0E           ; The term (X & $00F0) >> 3 selects $1A, $1C or $1E.
02:C730  16  16   LDA $02
02:C732  16  16   AND #$00F0
02:C735  16  16   ASL A
02:C736  16  16   ASL A
02:C737  16  16   CLC
02:C738  16  16   ADC $0E           ; Add the column term to (Y & $00F0) << 2.
02:C73A  16  16   ADC $0C
02:C73C  16  16   STA $0C           ; A full seven-cell run starts at $51DA, $51DC or $51DE in either corridor. Each skipped leading cell adds $40.
02:C73E  16  16   RTS
```

### 02:C55A

Select the vertical wrapping check.

```asm
; Source    M   X   Instruction       Interpretation
02:C55A  16  16   PHY               ; Preserve the parser's next-command cursor.
02:C55B  16  16   LDA $08
02:C55D  16  16   LSR A
02:C55E  16  16   BCS $02:C567      ; Stride one has bit zero set, selecting $02:C5E9.
```

### 02:C567

Determine whether this column needs a second segment.

```asm
; Source    M   X   Instruction       Interpretation
02:C567  16  16   JSR $C5E9         ; Test the last qualifying address against the current page boundary.
02:C56A  16  16   BCS $02:C57F      ; The six reviewed runs fit, so carry goes directly to the single-segment writer.
```

### 02:C5E9

Prove the two patches cannot cross the vertical page boundary.

```asm
; Source    M   X   Instruction       Interpretation
02:C5E9  16  16   LDA $1FE4
02:C5EC  16  16   DEC A             ; Start with the number of additional cells after the first.
02:C5ED  16  16   ASL A
02:C5EE  16  16   ASL A
02:C5EF  16  16   ASL A
02:C5F0  16  16   ASL A
02:C5F1  16  16   ASL A
02:C5F2  16  16   ASL A             ; Six left shifts give the distance in destination words at $40 per cell.
02:C5F3  16  16   CLC
02:C5F4  16  16   ADC $0C
02:C5F6  16  16   STA $22           ; Record the last destination.
02:C5F8  16  16   LDA $0C
02:C5FA  16  16   ORA #$03E0        ; Set row bits 5..9 to form the last row address in this column.
02:C5FD  16  16   CMP $22
02:C5FF  16  16   BCS $02:C642      ; Rows 7..13 within either 16-cell page cannot wrap. Any qualifying contiguous subset is shorter.
```

### 02:C642

Keep the no-wrap result.

```asm
; Source    M   X   Instruction       Interpretation
02:C642  16  16   RTS               ; Return with carry set from the unsigned comparison.
```

### 02:C57F

Submit the single segment and resume the patch parser.

```asm
; Source    M   X   Instruction       Interpretation
02:C57F  16  16   JSR $C643         ; Call the writer once for this nonempty qualifying run.
02:C582  16  16   PLY               ; Restore the saved descriptor cursor.
02:C583  16  16   RTS
```

### 02:C643

Construct two adjacent WRAM commands per qualifying vertical run.

```asm
; Source    M   X   Instruction       Interpretation
02:C643  16  16   LDA $00A6
02:C646  16  16   AND #$07FF        ; Use the low 11 bits of the current producer offset.
02:C649  16  16   CLC
02:C64A  16  16   ADC #$F000
02:C64D  16  16   STA $14           ; First command starts at $F000 plus that offset.
02:C64F  16  16   LDA $1FE4
02:C652  16  16   ASL A
02:C653  16  16   ASL A
02:C654  16  16   ADC #$0004
02:C657  16  16   ADC $14
02:C659  16  16   STA $18           ; Second command follows 4 + 4N bytes later for N eligible cells.
02:C65B  16  16   LDA #$007E
02:C65E  16  16   STA $16
02:C660  16  16   STA $1A           ; The two long pointers use bank $7E.
02:C662  16  16   SEP #$20          ; Use byte A and word Y to write the headers.
02:C664   8  16   LDY #$0000
02:C667   8  16   LDA $1FE8
02:C66A   8  16   STA [$14],Y       ; Write flags $81 to the first header.
02:C66C   8  16   STA [$18],Y       ; Write matching flags to the second.
02:C66E   8  16   INY
02:C66F   8  16   REP #$20
02:C671  16  16   LDA $0C
02:C673  16  16   STA [$14],Y       ; Store the first destination word at header +1.
02:C675  16  16   CLC
02:C676  16  16   ADC $08
02:C678  16  16   STA [$18],Y       ; The second destination is one word to the right.
02:C67A  16  16   INY
02:C67B  16  16   INY
02:C67C  16  16   SEP #$20
02:C67E   8  16   LDA $1FE4
02:C681   8  16   ASL A
02:C682   8  16   ASL A
02:C683   8  16   STA [$14],Y       ; Store 4N as the payload byte count at header +3.
02:C685   8  16   STA [$18],Y       ; The other header has the same byte count.
02:C687   8  16   INY
02:C688   8  16   REP #$20
02:C68A  16  16   LDA ($1C)         ; Read the current replacement ID in bank $05.
02:C68C  16  16   ASL A
02:C68D  16  16   ASL A
02:C68E  16  16   ASL A
02:C68F  16  16   CLC
02:C690  16  16   ADC $1FEE
02:C693  16  16   STA $24           ; Compute the source address as the cached base plus eight times the ID.
02:C695  16  16   PHB
02:C696  16  16   SEP #$20
02:C698   8  16   LDA $09C7
02:C69B   8  16   PHX
02:C69C   8  16   LDX $28
02:C69E   8  16   BEQ $02:C6A3      ; Foreground keeps the source bank supplied in $09C7.
02:C6A0   8  16   LDA $09CA
02:C6A3   8  16   PLX
02:C6A4   8  16   PHA
02:C6A5   8  16   PLB               ; Temporarily install that source data bank.
02:C6A6   8  16   REP #$20
02:C6A8  16  16   LDA $1FEA
02:C6AB  16  16   BEQ $02:C6B2      ; Axis index 2 selects the vertical packer.
02:C6AD  16  16   JSR $C6F4         ; Route four source words to the paired commands without changing the map again.
02:C6B0  16  16   BRA $02:C6B5      ; Continue at DBR restoration.
```

### 02:C6F4

Advance the two command cursors for one cell.

```asm
; Source    M   X   Instruction       Interpretation
02:C6F4  16  16   LDA ($24)
02:C6F6  16  16   INC $24
02:C6F8  16  16   INC $24
02:C6FA  16  16   STA [$14],Y       ; Send the first source word to the first command.
02:C6FC  16  16   LDA ($24)
02:C6FE  16  16   INC $24
02:C700  16  16   INC $24
02:C702  16  16   STA [$18],Y       ; Send the second to the paired command at the same relative offset.
02:C704  16  16   INY
02:C705  16  16   INY
02:C706  16  16   LDA ($24)
02:C708  16  16   INC $24
02:C70A  16  16   INC $24
02:C70C  16  16   STA [$14],Y       ; Advance two bytes and store the third in the first command.
02:C70E  16  16   LDA ($24)
02:C710  16  16   INC $24
02:C712  16  16   INC $24
02:C714  16  16   STA [$18],Y       ; Store the fourth in the paired command.
02:C716  16  16   INY
02:C717  16  16   INY               ; Y has advanced four bytes for both commands.
02:C718  16  16   RTS
```

### 02:C6B5

Publish the producer offset after filling both payloads.

```asm
; Source    M   X   Instruction       Interpretation
02:C6B5  16  16   PLB               ; Restore the patch source bank $05.
02:C6B6  16  16   INC $1C           ; Advance to the next two-byte map ID.
02:C6B8  16  16   INC $1C
02:C6BA  16  16   DEC $1FE4
02:C6BD  16  16   BNE $02:C68A      ; Repeat for the remaining qualifying cells.
02:C6BF  16  16   TYA
02:C6C0  16  16   CLC
02:C6C1  16  16   ADC $18           ; Add final Y to the second command base.
02:C6C3  16  16   SEC
02:C6C4  16  16   SBC #$F000
02:C6C7  16  16   STA $00A6         ; Subtract $F000 and publish the next cursor. A fully eligible seven-cell column occupies 64 bytes.
02:C6CA  16  16   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-stage-variants.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-fortress-boss.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/10.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp/Engine/IO/JsonLevelLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Tests/LevelReaderTests.cs`

## Open questions

- XSharp applies this geometry at load before tessellation. StageProgress checks the imported low nibble, session officer outcomes or an explicit variant. JsonLevelLoader.ApplyForegroundVariants changes a cell only when its current underlying map matches the packaged From value. The native $02:C4C4 store has no original-ID guard. All 42 From values matched the unmodified package, so this distinction matters for edits or prior changes. The code paths establish a timing and guard difference, not an observed visual mismatch.
- LevelEntityLoader separately asks StageObjectEnabled about $45 and $5A. The package and existing tests establish the managed routing model. They do not demonstrate independent activation, duplicate suppression, row marking or delayed cleanup of a live $21 slot. No emulator or project tests ran.
- The event table is addressed through its inventory mirror $80:F6CF, also visible at $00:F6CF. The handler expects DBR $06 for its absolute anchor reads as in the X3 stage documentation. Its caller's bank setup was not traced here. The source stream builder sets DBR $3C and the patch parser sets DBR $05 explicitly.
- The review follows the two known foreground patches through command construction only. Actual scheduling, queue consumption, alternate layer, horizontal runs, wrapped runs and the camera frames admitting this placement remain unverified. A visibility comparison at equality is a static condition, not evidence that a particular camera frame reached it.
