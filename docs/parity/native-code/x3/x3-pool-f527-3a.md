# X3 — Doppler III rematch hub, completed pad map updates

Seven type 1 IDs $3A..$40 share one controller. Only $40 is statically placed, stage $0C index 21 at $3C:F917, parameter zero, (896,1088). It iterates all eight rematch bits once, applies patch 0 at each completed pad and retires. The coordinate pairs exactly match the eight independent type 0 ID $0D records ordered by subtype. Each matching bit requests three vertical five-cell runs. Reuse should model a shared completion byte, up to eight map updates per activation and the separate pad contact checks.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 1 slot at D | +$00 | 1 | Active byte. The alternate pass requires bit 7 for a full update. | `80:DB0F`, `80:DB34`, `02:D92A` |
| Type 1 slot at D | +$01 | 1 | State byte cleared on release. The patcher has no state dispatch. | `02:D92A` |
| Type 1 slot at D | +$02 | 2 | Local state word cleared on release. | `02:D92C` |
| Type 1 slot at D | +$0A | 1 | Selector doubled as a byte. IDs $3A through $40 share the same bridge. | `80:DB17`, `80:DB3E` |
| Type 1 slot at D | +$0E | 2 | Dispatch clears bit 7. Retirement clears this word. | `80:DB15`, `80:DB47`, `02:D92E` |
| Low WRAM | +$1FDA | 1 | Completion bits for one-based pad subtypes 1 to 8. The patch loop reads each bit independently. | `01:ED55`, `01:EBF8`, `01:EC10` |
| Low WRAM | +$002C | 2 | Absolute X origin. The interpreter installs D=0 before reading this. | `01:ED64`, `02:C496` |
| Low WRAM | +$002E | 2 | Absolute Y origin for all three runs. | `01:ED6A`, `02:C49F` |
| Low WRAM | +$1FAE | 1 | Stage index isolated from the neighboring byte for directory lookup. | `02:C426`, `02:C429` |
| Low WRAM | +$0020 | 2 | Command address in bank $05. Source displacements use this base. | `02:C436`, `02:C4A8` |
| Low WRAM | +$0024 | 2 | Current bank $05 map-word source. | `02:C4AA`, `02:C4C2` |
| Low WRAM | +$000A | 2 | Remaining cells in a run. | `02:C488`, `02:C4DC` |
| Low WRAM | +$1FEA | 2 | Axis offset into the coordinate pair at $0000. Value 2 advances Y. | `02:C470`, `02:C480`, `02:C4D0` |
| ROM bank $06 | +$D84A | 8 | One-hot masks in ascending bit order, from $01 through $80. | `01:ED52` |
| ROM bank $06 | +$D882 | 32 | Eight X,Y word pairs in pad subtype order. Decimal coordinates are (584,1186), (744,1138), (1032,1138), (1192,1186), (664,1298), (808,1330), (968,1330), (1112,1298). | `01:ED61`, `01:ED67` |
| ROM bank $05 | +$E751 | 2 | Stage $0C directory displacement $00AA. Selector zero uses $E7E3. | `02:C42F` |
| ROM bank $05 | +$F062 | 23 | Header 1, three seven-byte runs then zero. Each $8B describes five vertical cells starting at Y-32 and X-16, X, X+16 respectively. Relative source offsets $27, $31 and $3B. | `02:C473`, `02:C496`, `02:C49F`, `02:C4A8` |
| Type 1 slot at X | +$05 | 2 | Source X, 13 bits. The patch loop does not use this coordinate. | `80:DF6B`, `80:DF72` |
| Type 1 slot at X | +$08 | 2 | Source Y, copied intact and likewise ignored by the loop. | `80:DF53`, `80:DF59` |
| Type 1 slot at X | +$0B | 1 | Raw parameter copied from source +4, zero for the verified placement. | `80:DF65` |
| Type 1 slot at X | +$0C | 2 | Source marker offset in bank $7E. The short release leaves it untouched. | `80:DF7C` |
| Low WRAM | +$1F29 | 1 | Normal sweep for zero, restricted for nonzero. | `80:DA16` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F59B` | `C2 F6` | `80` | `80:F6C2` | `80:DB1B` | Word at byte displacement $74. Selector $3A. |
| `80:F59B` | `C2 F6` | `80` | `80:F6C2` | `80:DB42` | Word at byte displacement $74. Selector $3A. |
| `80:F6C3` | `50 ED 01` | encoded | `01:ED50` | `80:F6C2` | Far transfer to the assigned controller |
| `80:F59D` | `C2 F6` | `80` | `80:F6C2` | `80:DB1B` | Word at byte displacement $76. Selector $3B. |
| `80:F59D` | `C2 F6` | `80` | `80:F6C2` | `80:DB42` | Word at byte displacement $76. Selector $3B. |
| `80:F59F` | `C2 F6` | `80` | `80:F6C2` | `80:DB1B` | Word at byte displacement $78. Selector $3C. |
| `80:F59F` | `C2 F6` | `80` | `80:F6C2` | `80:DB42` | Word at byte displacement $78. Selector $3C. |
| `80:F5A1` | `C2 F6` | `80` | `80:F6C2` | `80:DB1B` | Word at byte displacement $7A. Selector $3D. |
| `80:F5A1` | `C2 F6` | `80` | `80:F6C2` | `80:DB42` | Word at byte displacement $7A. Selector $3D. |
| `80:F5A3` | `C2 F6` | `80` | `80:F6C2` | `80:DB1B` | Word at byte displacement $7C. Selector $3E. |
| `80:F5A3` | `C2 F6` | `80` | `80:F6C2` | `80:DB42` | Word at byte displacement $7C. Selector $3E. |
| `80:F5A5` | `C2 F6` | `80` | `80:F6C2` | `80:DB1B` | Word at byte displacement $7E. Selector $3F. |
| `80:F5A5` | `C2 F6` | `80` | `80:F6C2` | `80:DB42` | Word at byte displacement $7E. Selector $3F. |
| `80:F5A7` | `C2 F6` | `80` | `80:F6C2` | `80:DB1B` | Word at byte displacement $80. Selector $40. |
| `80:F5A7` | `C2 F6` | `80` | `80:F6C2` | `80:DB42` | Word at byte displacement $80. Selector $40. |
| `05:E7E3` | `62 F0` | `05` | `05:F062` | `02:C433` | Word at byte displacement $AA. Stage $0C selector zero. The displacement at $05:E751 is $00AA from $05:E739. |
| `01:ED72` | `11 C4 02` | encoded | `02:C411` | `01:ED71` | Invoke the patch interpreter once per selected bit |
| `01:ED7E` | `28 D9 02` | encoded | `02:D928` | `01:ED7D` | Release this short slot without a second action |
| `80:DA1C` | `2C DB` | `80` | `80:DB2C` | `80:DA1B` | Restricted sweep of 40 short slots |
| `80:DA21` | `07 DB` | `80` | `80:DB07` | `80:DA20` | Normal sweep of 40 short slots |
| `80:DF3C` | `32 D8 02` | encoded | `02:D832` | `80:DF3B` | Allocate according to the doubled type |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB17

Slot dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Double +0A and select the program-bank word.
```

### 80:DB3E

Slot dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DB3E   8   8   LDA $0A
80:DB40   8   8   ASL A
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Double +0A and select the program-bank word.
```

### 80:F6C2

Bank $80 veneer

```asm
; Source    M   X   Instruction       Interpretation
80:F6C2   8   8   JSL $01ED50       ; Return from a long call before the local RTS.
80:F6C6   8   8   RTS
```

### 80:DA16

Choose restricted sweep

```asm
; Source    M   X   Instruction       Interpretation
80:DA16   8   8   LDX $1F29
80:DA19   8   8   BEQ $80:DA20      ; If $1F29 is zero use normal sweep, otherwise dispatch only negative activity bytes.
80:DA1B   8   8   JSR $DB2C
80:DA1E   8   8   BRA $80:DA23
```

### 80:DA20

Choose normal sweep

```asm
; Source    M   X   Instruction       Interpretation
80:DA20   8   8   JSR $DB07         ; Use all occupied slots.
```

### 80:DF2B

Stage event admission

```asm
; Source    M   X   Instruction       Interpretation
80:DF2B  16  16   PHB
80:DF2C  16  16   SEP #$20
80:DF2E   8  16   LDA #$3C
80:DF30   8  16   PHA
80:DF31   8  16   PLB               ; Switch to stage data bank $3C.
80:DF32   8  16   REP #$20
80:DF34  16  16   LDA ($18)
80:DF36  16  16   AND #$000F        ; The low header nibble selects a pool. Type 1 gives offset 2.
80:DF39  16  16   ASL A
80:DF3A  16  16   TAX
80:DF3B  16  16   JSL $02D832       ; Call allocator with wide indexes. It returns narrow A.
```

### 80:DF3F

On allocation success

```asm
; Source    M   X   Instruction       Interpretation
80:DF3F   8  16   BNE $80:DF7F      ; Nonzero skips the marker and all payload stores.
80:DF41   8  16   SEP #$20
80:DF43   8  16   PHB
80:DF44   8  16   LDA #$7E
80:DF46   8  16   PHA
80:DF47   8  16   PLB
80:DF48   8  16   LDA #$01
80:DF4A   8  16   STA ($14)         ; Mark source row before populating the slot.
80:DF4C   8  16   PLB
80:DF4D   8  16   LDY #$0001
80:DF50   8  16   LDA ($18),Y
80:DF52   8  16   INY
80:DF53   8  16   STA $0008,X
80:DF56   8  16   LDA ($18),Y
80:DF58   8  16   INY
80:DF59   8  16   STA $0009,X
80:DF5C   8  16   LDA ($18),Y
80:DF5E   8  16   INY
80:DF5F   8  16   STA $000A,X       ; Copy ID from source +3.
80:DF62   8  16   LDA ($18),Y
80:DF64   8  16   INY
80:DF65   8  16   STA $000B,X
80:DF68   8  16   LDA ($18),Y
80:DF6A   8  16   INY
80:DF6B   8  16   STA $0005,X
80:DF6E   8  16   LDA ($18),Y
80:DF70   8  16   AND #$1F          ; Keep the low 13 coordinate bits.
80:DF72   8  16   STA $0006,X
80:DF75   8  16   INC $0000,X       ; Make +00 equal 1. This does not qualify for the restricted sweep.
80:DF78   8  16   REP #$20
80:DF7A  16  16   LDA $14
80:DF7C  16  16   STA $000C,X
```

### 02:D859

Scan short slots

```asm
; Source    M   X   Instruction       Interpretation
02:D859  16  16   REP #$30
02:D85B  16  16   LDX #$1818
02:D85E  16  16   LDA $0000,X       ; Require an entire zero leading word.
02:D861  16  16   BEQ $02:D8C1
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Step by $20 through $1818..$1CF8.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Return A=1 when full.
02:D872   8  16   RTL
```

### 80:DB07

Normal 32-byte slot sweep

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818        ; Set D to $1818 for first of 40 slots.
80:DB0C  16   8   TCD
80:DB0D  16   8   SEP #$30
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; Skip inactive slots.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear bit 7 in +0E before dispatch.
```

### 80:DB1E

Advance normal sweep

```asm
; Source    M   X   Instruction       Interpretation
80:DB1E   8   8   REP #$21
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020
80:DB24  16   8   CMP #$1D18        ; Stop before $1D18, restoring both registers to byte width.
80:DB27  16   8   BCC $80:DB0C
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:DB2C

Alternate sweep

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818
80:DB31  16   8   TCD
80:DB32  16   8   SEP #$30
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F
80:DB38   8   8   BPL $80:DB47      ; Here only negative +00 runs the controller. Other nonzero slots take the +0E test instead.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E
```

### 80:DB45

Skip alternate fallback

```asm
; Source    M   X   Instruction       Interpretation
80:DB45   8   8   BRA $80:DB4F      ; Dispatched slots advance directly.
```

### 80:DB47

Alternate fallback and advance

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E
80:DB49   8   8   BPL $80:DB4F      ; If +0E is negative, submit through $02:D636.
80:DB4B   8   8   JSL $02D636
80:DB4F   8   8   REP #$21
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020
80:DB55  16   8   CMP #$1D18        ; Use the same exclusive limit and stride.
80:DB58  16   8   BCC $80:DB31
80:DB5A  16   8   SEP #$30
80:DB5C   8   8   RTS
```

### 01:ED50

Apply a patch at each completed rematch pad

```asm
; Source    M   X   Instruction       Interpretation
01:ED50   8   8   LDX #$00
01:ED52   8   8   LDA $D84A,X       ; Load the next one-hot mask from $06:D84A.
01:ED55   8   8   BIT $1FDA         ; Test $1FDA without changing it.
01:ED58   8   8   BEQ $01:ED76
01:ED5A   8   8   PHX               ; Preserve byte loop index while selecting a four-byte coordinate pair.
01:ED5B   8   8   TXA
01:ED5C   8   8   ASL A
01:ED5D   8   8   ASL A
01:ED5E   8   8   TAX
01:ED5F   8   8   REP #$20
01:ED61  16   8   LDA $D882,X
01:ED64  16   8   STA $002C         ; Set absolute origin X, then Y at $002E.
01:ED67  16   8   LDA $D884,X
01:ED6A  16   8   STA $002E
01:ED6D  16   8   SEP #$20
01:ED6F   8   8   LDA #$00
01:ED71   8   8   JSL $02C411       ; Pass patch selector 0. The callee restores processor status, so PLX pops one byte.
01:ED75   8   8   PLX
01:ED76   8   8   INX
01:ED77   8   8   CPX #$08          ; Visit all eight bits independently.
01:ED79   8   8   BNE $01:ED52
01:ED7B   8   8   SEP #$30
01:ED7D   8   8   JML $02D928       ; Retire unconditionally even when the mask was zero.
```

### 02:D928

Free short slot

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear three words starting at +00, +02 and +0E, leaving the old ID and coordinates.
02:D92C  16   8   STZ $02
02:D92E  16   8   STZ $0E
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 01:EBF8

Related type 0 pad initialization

```asm
; Source    M   X   Instruction       Interpretation
01:EBF8   8   8   BIT $1FDA
01:EBFB   8   8   BNE $01:EBE6      ; A completed pad takes the removal path. The type 1 patcher tests the same byte.
01:EBFD   8   8   RTL
```

### 01:EC10

Related pad contact

```asm
; Source    M   X   Instruction       Interpretation
01:EC10   8   8   BIT $1FDA
01:EC13   8   8   BNE $01:EC4B      ; Completed pads skip activation before the player overlap test.
01:EC15   8   8   LDA $0A60
01:EC18   8   8   BNE $01:EC4B
01:EC1A   8   8   REP #$10
01:EC1C   8  16   LDX #$09D8
01:EC1F   8  16   JSL $04CC5C       ; Compare against player slot $09D8 using a wide index.
01:EC23   8  16   SEP #$10
01:EC25   8   8   BCC $01:EC4B
01:EC27   8   8   LDA $0A
01:EC29   8   8   CMP #$1A
01:EC2B   8   8   BNE $01:EC35
01:EC2D   8   8   LDA $0A8E
01:EC30   8   8   BNE $01:EC4B
01:EC32   8   8   INC $1F4F
01:EC35   8   8   LDA #$02
01:EC37   8   8   STA $02
01:EC39   8   8   REP #$20
01:EC3B  16   8   LDA $05
01:EC3D  16   8   STA $09DD         ; For an admitted pad, copy pad position to player X and Y.
01:EC40  16   8   LDA $08
01:EC42  16   8   STA $09E0
01:EC45  16   8   SEP #$20
01:EC47   8   8   JSL $04D1CA
01:EC4B   8   8   RTL
```

### 02:C411

Map command lookup

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP
02:C412   8   8   SEP #$30
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double the selector in byte mode.
02:C419   8   8   TAY
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Install DBR $05 and clear direct page for scratch access.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD
02:C424   8   8   REP #$31
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add stage directory offset to twice the selector.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Load a same-bank command pointer.
02:C436  16  16   STA $20
02:C438  16  16   LDX #$5000
02:C43B  16  16   STX $1FE2
02:C43E  16  16   LDX $09C5
02:C441  16  16   STX $1FEE
02:C444  16  16   LDX #$0000
02:C447  16  16   LDA ($20)
02:C449  16  16   BNE $02:C44E
02:C44B  16  16   JMP $C4EB         ; A zero initial word exits.
```

### 02:C44E

Decode patch runs

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A
02:C44F  16  16   BCS $02:C460      ; The first command byte is odd for this stage and selector, retaining the first layer.
02:C451  16  16   LDX #$5800
02:C454  16  16   STX $1FE2
02:C457  16  16   LDX $09C8
02:C45A  16  16   STX $1FEE
02:C45D  16  16   LDX #$7E00
02:C460  16  16   STX $28
02:C462  16  16   LDY #$0001
02:C465  16  16   REP #$20
02:C467  16  16   STZ $1FE6
02:C46A  16  16   STZ $1FE4
02:C46D  16  16   LDX #$0020
02:C470  16  16   STZ $1FEA
02:C473  16  16   LDA ($20),Y
02:C475  16  16   AND #$007F        ; Zero in the low seven bits ends the list.
02:C478  16  16   BEQ $02:C4EB
02:C47A  16  16   LSR A             ; Bit zero selects the axis. Remaining six bits give length.
02:C47B  16  16   BCC $02:C486
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA
02:C483  16  16   INC $1FEA
02:C486  16  16   STX $08
02:C488  16  16   STA $0A
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C           ; Add run-relative X to origin and likewise for Y.
02:C498  16  16   STA $00
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E
02:C4A1  16  16   STA $02
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; Source displacement is relative to the command start.
02:C4AA  16  16   STA $24
02:C4AC  16  16   INY
02:C4AD  16  16   INY
02:C4AE  16  16   PHY
02:C4AF  16  16   LDA $28
02:C4B1  16  16   BNE $02:C4B9
02:C4B3  16  16   JSL $04BF1B       ; Resolve a cell location for the first layer.
02:C4B7  16  16   BRA $02:C4BD
```

### 02:C4B9

Apply map changes

```asm
; Source    M   X   Instruction       Interpretation
02:C4B9  16  16   JSL $04BF1F       ; Second-layer address resolver, bypassed by this record.
02:C4BD  16  16   PLY
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)
02:C4C4  16  16   STA $7E2800,X     ; Write one word to the map at the computed byte index.
02:C4C8  16  16   JSR $C4EF
02:C4CB  16  16   INC $24
02:C4CD  16  16   INC $24
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010        ; Increment the selected axis by 16.
02:C4D9  16  16   STA $00,X
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A
02:C4DE  16  16   BNE $02:C4AE      ; Loop to compute the next cell while count remains.
02:C4E0  16  16   LDA $1FE4
02:C4E3  16  16   BEQ $02:C4E8
02:C4E5  16  16   JSR $C55A
02:C4E8  16  16   JMP $C467         ; Continue to next descriptor.
```

### 02:C4EB

Restore context

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB
02:C4EC  16  16   PLD
02:C4ED  16  16   PLP               ; Restore saved flags after restoring DBR and direct page.
```

### 02:C4EE

Return to loop

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; The $01:ED71 caller entered with byte A and X.
```

## Sources

- `docs/parity/native-code/x3/x3-additional-checkpoints-12.md`
- `docs/parity/native-code/x3/x3-event-dispatch.md`
- `docs/parity/native-code/x3/x3-fortress-boss.md`
- `docs/parity/native-code/x3/x3-actor-hanging-rock.md`
- `EnemyExtractor/RomImage.cs`

## Open questions

- The patch ID comes from the constant at $01:ED6F. The helper assumes DBR $06 for origin and mask tables. The interpreter explicitly switches to bank $05 and restores the caller context.
- No static placements of $3A..$3F were found. Their shared words alone do not establish runtime use or a dynamic producer. On other stages patch 0 could select different data.
- The captured evidence is static. Source admission, live hub reload order, overlaps, downstream display and collision effects and full managed parity have not been demonstrated.
