# X3 — Z-Saber blade slot, alternate owner and wave emission in the $F7A8 pool

Weapon ID $02 is allocated dynamically. This pool has no direct stage family. Player requests initialize subtype from +$B6 and family 0 or 7. Three bank $03 paths instead supply subtype $82, using a different anchor and bypassing player-only counters and pose gates. A changed old marker can request a wave before sequence advancement, hitbox recomputation and anchor refresh. The attempt count increments even when the weapon pool is full. Retirement is deferred to a second dispatch. In XSharp the standard family offsets and previous-position behavior appear in X3SaberMeleeControl and the slot tests. The alternate owner and the high byte of the family word are separate cases to preserve in any extension.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Blade slot, D | +$00 | 1 | Activity byte. The allocator checks the entire header word, whereas walkers test the low byte. | `80:DBA7`, `80:DBC9`, `02:D8C9`, `04:9CD6` |
| Blade slot, D | +$01 | 1 | Even phase offset. 0 initializes, 2 updates, 4/6/8 resume, $0A removes. | `01:8CC2`, `01:8CD5`, `01:8D2C`, `01:8DAF` |
| Blade slot, D | +$05 | 2 | Integer X read for wave placement before the owner refresh. | `80:DBF1`, `01:8E2D`, `01:8DA0` |
| Blade slot, D | +$08 | 2 | Integer Y used unchanged for the wave. | `80:DBF5`, `01:8E32`, `01:8DA5` |
| Blade slot, D | +$0A | 1 | ID $02 for the blade. A word load here uses subtype to determine the sign. | `04:9CE8`, `03:A93E`, `80:DBFF`, `01:8D91` |
| Blade slot, D | +$0B | 1 | Subtype. Negative selects the alternate anchor, nonzero selects alternate hitbox bases, and the low nibble selects data. These tests differ. | `04:9CED`, `03:A943`, `03:B47B`, `03:B66A`, `01:8CE1`, `01:8CE7`, `01:8D30`, `01:8D6C`, `01:8DB4`, `01:8DD8` |
| Blade slot, D | +$0E | 1 | Display state. Bit 7 gates restricted submissions. | `80:DBD4`, `80:DBFD` |
| Blade slot, D | +$0F | 1 | Marker. Bit 7 participates in retirement, bit 6 in emission, bit 4 disables contact. Low nibble selects a step. | `01:8D08`, `01:8D4A`, `01:8D54`, `01:8D79`, `01:8DC4`, `01:8DCC` |
| Blade slot, D | +$10 | 1 | Initial $FF. A word BIT here places +$11 bit 6 in V. | `01:8CDB`, `01:8E24` |
| Blade slot, D | +$11 | 1 | Player-derived flags or alternate inherited flags. Bit 6 changes wave direction. | `01:8D20`, `01:8D41`, `01:8D48`, `01:8E15`, `03:A951` |
| Blade slot, D | +$12 | 1 | Display selector 4 from player setup and 0 from alternate setup. Copied to the wave. | `04:9CE3`, `03:A95C`, `01:8E1A` |
| Blade slot, D | +$13 | 1 | Terminal marker is acted on at duration 1. | `01:8D4E` |
| Blade slot, D | +$16 | 1 | Sequence group $4F plus half the masked subtype nibble. | `01:8CFC` |
| Blade slot, D | +$18 | 1 | Negative subtype preserves the alternate supplied value $28. | `01:8CE5`, `03:A948` |
| Blade slot, D | +$20 | 2 | Hitbox word offset, left intact when bit $10 disables contact. | `01:8E01` |
| Blade slot, D | +$22 | 2 | Pre-dispatch integer X in the ordinary pass. | `80:DBF3` |
| Blade slot, D | +$24 | 2 | Pre-dispatch integer Y in the ordinary pass. | `80:DBF7` |
| Blade slot, D | +$30 | 1 | Marker mask $10 while active or $0A on retirement request. | `01:8CD7`, `01:8D2E`, `01:8DC8`, `01:8DB1` |
| Blade slot, D | +$31 | 2 | Adjacent bytes from $B863 + (subtype & $0F). Assuming DBR $06, indices 0 and 2 form $E5EE and $E6E0. | `01:8CEF`, `01:8CF4` |
| Blade slot, D | +$37 | 1 | Reset at initialization. Later use not established here. | `01:8CDD` |
| Blade slot, D | +$3A | 1 | Byte count of wave attempts, including failed reservations. | `01:8CDF`, `01:8D6A` |
| Blade slot, D | +$3B | 1 | Previous marker initialized from the first actual sequence marker before the active test. | `01:8D0A`, `01:8D56`, `01:8D58` |
| Blade slot, D | +$3C | 1 | Saved family byte, 0 for ground or 7 for air. Updated only for the nonnegative owner. | `04:955F`, `04:9C08`, `03:A956`, `03:B48E`, `03:B67D`, `01:8CFE`, `01:8D73`, `01:8D77`, `01:8D7E` |
| Player $09D8 | +$02 | 1 | Pose byte, $5C or $5E keeps the ordinary blade alive. | `01:8D34` |
| Player $09D8 | +$11 | 1 | Player flags used at setup and for facing refresh in pose $5E. | `01:8D19`, `01:8D43` |
| Player $09D8 | +$35 | 1 | Weapon count, incremented on creation and decremented on retirement. | `04:9CD9`, `01:8DB8` |
| Player $09D8 | +$7D | 1 | Activity count incremented at blade setup and decremented on final retirement. | `01:8D16`, `01:8DBB` |
| Player $09D8 | +$B6 | 1 | Character selector copied to subtype. | `04:9CEB` |
| Player $09D8 | +$B7 | 1 | Stored saber state cleared in the player factory. | `04:9CF0` |
| WRAM | +$1F25 | 1 | Selects the remaining slots’ ordinary or restricted handling. | `80:DBAE`, `80:DBDC` |
| WRAM | +$1F44 | 1 | Ground or air selector. Usually read as a byte, but both hitbox paths test a word spanning the next byte. | `04:9562`, `04:9C0B`, `03:A959`, `03:B491`, `03:B680`, `01:8D70`, `01:8DDF`, `01:8DEE` |
| WRAM | +$1FD1 | 1 | Bit 1 permits wave requests when the marker changes. | `01:8D60` |
| Wave slot, X | +$00 | 1 | Activity byte incremented only on successful reservation. | `01:8E0D` |
| Wave slot, X | +$0A | 1 | Independent ID $04 in the same pool. | `01:8E12` |
| Wave slot, X | +$05 | 2 | Blade X plus or minus 32, calculated with 16-bit wrap. | `01:8E2F` |
| Wave slot, X | +$08 | 2 | Integer Y copied from the blade. | `01:8E34` |
| WRAM | +$1F45 | 1 | High byte of the hitbox family test. Other routines can write 7 or $0A here. Overlap in time remains unverified. | `01:8DDF`, `01:8DEE`, `03:B221`, `04:A066` |
| Wave slot, D | +$20 | 2 | Fixed wave hitbox offset $B85F. | `01:8E78` |
| Wave slot, D | +$1A | 2 | Wave horizontal velocity after the facing helper. | `01:8E6F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:8D01` | `67 B9 04` | encoded | `04:B967` | `01:8D00` | Start the sequence from the caller family byte. |
| `01:8D05` | `A2 BC 04` | encoded | `04:BCA2` | `01:8D04` | Refresh associated sequence state. |
| `01:8D13` | `2B 80 01` | encoded | `01:802B` | `01:8D12` | Issue request $46. |
| `01:8D25` | `56 A5 04` | encoded | `04:A556` | `01:8D24` | Invoke player service with A zero. |
| `01:8D68` | `07 8E` | `01` | `01:8E07` | `01:8D67` | Attempt wave creation using the slot position before this update. |
| `01:8D81` | `67 B9 04` | encoded | `04:B967` | `01:8D80` | Restart at that selector. |
| `01:8D85` | `4A B9 04` | encoded | `04:B94A` | `01:8D84` | Advance sequence after examining the old marker. |
| `01:8D89` | `A2 BC 04` | encoded | `04:BCA2` | `01:8D88` | Refresh sequence-linked state. |
| `01:8D8D` | `C2 8D` | `01` | `01:8DC2` | `01:8D8C` | Recompute the active collision pointer from the new marker. |
| `01:8DAA` | `36 D6 02` | encoded | `02:D636` | `01:8DA9` | Submit after copying the anchor. |
| `01:8DBF` | `33 D9 02` | encoded | `02:D933` | `01:8DBE` | Clear the weapon header and adjacent state through the shared service. |
| `01:8E08` | `C4 D8 02` | encoded | `02:D8C4` | `01:8E07` | Search the same pool as the blade. Returns M8 X16. |
| `01:8E6C` | `A4 8C 01` | encoded | `01:8CA4` | `01:8E6B` | Apply facing to $F800. |
| `01:8E83` | `67 B9 04` | encoded | `04:B967` | `01:8E82` | Select sequence $0E in group $4F. |
| `01:8E87` | `A2 BC 04` | encoded | `04:BCA2` | `01:8E86` | Refresh sequence state. |
| `01:8E8B` | `36 D6 02` | encoded | `02:D636` | `01:8E8A` | Submit without another move in this initializer. |
| `03:A934` | `C4 D8 02` | encoded | `02:D8C4` | `03:A933` | Search the weapon pool on the eligible marker. Returns M8 X16. |
| `03:B46C` | `C4 D8 02` | encoded | `02:D8C4` | `03:B46B` | Search the weapon pool. Returns M8 X16. |
| `03:B65B` | `C4 D8 02` | encoded | `02:D8C4` | `03:B65A` | Search the weapon pool. Returns M8 X16. |
| `04:9555` | `C4 D8 02` | encoded | `02:D8C4` | `04:9554` | Search the weapon pool. Returns M8 X16. |
| `04:955B` | `DC 9C` | `04` | `04:9CDC` | `04:955A` | Common player blade setup. |
| `04:9568` | `FB B8` | `04` | `04:B8FB` | `04:9567` | Continue even on failure, when X remains wide. |
| `04:9BFE` | `C4 D8 02` | encoded | `02:D8C4` | `04:9BFD` | Search the weapon pool. Returns M8 X16. |
| `04:9C04` | `DC 9C` | `04` | `04:9CDC` | `04:9C03` | Common setup. |
| `04:9CF3` | `9C AD` | `04` | `04:AD9C` | `04:9CF2` | Request palette reset. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Call the ID dispatch with the record as D. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | A negative one dispatches through $DBF9, bypassing only the saved position writes. |
| `80:DBD9` | `36 D6 02` | encoded | `02:D636` | `80:DBD8` | Submit only if its high bit is set. |
| `80:F7FF` | `C2 8C 01` | encoded | `01:8CC2` | `80:F7FE` | Long call to the bank $01 controller. |
| `80:F809` | `3A 8E 01` | encoded | `01:8E3A` | `80:F808` | ID $04 selects the independent wave entry. |
| `80:F7AC` | `FE F7` | `80` | `80:F7FE` | `80:DC03` | Weapon ID $02, two-byte entry at $F7A8 + 4 in bank $80. |
| `01:8CC7` | `D3 8C` | `01` | `01:8CD3` | `01:8CC4` | Phase $00, Initialize blade |
| `01:8CC9` | `30 8D` | `01` | `01:8D30` | `01:8CC4` | Phase $02, Active owner gate |
| `01:8CCB` | `2A 8D` | `01` | `01:8D2A` | `01:8CC4` | Phase $04, Shared phase reset |
| `01:8CCD` | `2A 8D` | `01` | `01:8D2A` | `01:8CC4` | Phase $06, Shared phase reset |
| `01:8CCF` | `2A 8D` | `01` | `01:8D2A` | `01:8CC4` | Phase $08, Shared phase reset |
| `01:8CD1` | `B4 8D` | `01` | `01:8DB4` | `01:8CC4` | Phase $0A, Retirement execution |
| `80:F7B0` | `08 F8` | `80` | `80:F808` | `80:DC03` | ID $04 from the marker emission path. Table $F7A8 plus eight. |
| `01:8E3F` | `4B 8E` | `01` | `01:8E4B` | `01:8E3C` | ID $04 initialization. Only this first wave table word is followed. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:8CC2

Blade phase dispatch

```asm
; Source    M   X   Instruction       Interpretation
01:8CC2   8   8   LDX $01           ; Phase byte already indexes words by even offset.
01:8CC4   8   8   JMP ($8CC7,X)     ; Six words at $8CC7 include three aliases.
```

### 01:8CD3

Initialize blade

```asm
; Source    M   X   Instruction       Interpretation
01:8CD3   8   8   LDA #$02
01:8CD5   8   8   STA $01           ; Enter phase 2.
01:8CD7   8   8   STZ $30           ; Reset collision state.
01:8CD9   8   8   LDA #$FF
01:8CDB   8   8   STA $10
01:8CDD   8   8   STZ $37
01:8CDF   8   8   STZ $3A           ; Clear the wave attempt counter.
01:8CE1   8   8   LDA $0B
01:8CE3   8   8   BMI $01:8CE7      ; A negative subtype retains the caller attribute.
01:8CE5   8   8   STZ $18
01:8CE7   8   8   LDA $0B
01:8CE9   8   8   AND #$0F          ; Mask only the low nibble for the two adjacent source bytes.
01:8CEB   8   8   TAX
01:8CEC   8   8   LDA $B863,X       ; Read at $B863 plus unscaled nibble.
01:8CEF   8   8   STA $31
01:8CF1   8   8   LDA $B864,X
01:8CF4   8   8   STA $32           ; Second byte of the pair.
01:8CF6   8   8   TXA
01:8CF7   8   8   LSR A             ; Halve the nibble for the sequence group.
01:8CF8   8   8   TAX
01:8CF9   8   8   CLC
01:8CFA   8   8   ADC #$4F
01:8CFC   8   8   STA $16
01:8CFE   8   8   LDA $3C
01:8D00   8   8   JSL $04B967       ; Start the sequence from the caller family byte.
01:8D04   8   8   JSL $04BCA2       ; Refresh associated sequence state.
01:8D08   8   8   LDA $0F
01:8D0A   8   8   STA $3B           ; Seed previous marker before falling into the live test.
01:8D0C   8   8   LDA $0B
01:8D0E   8   8   BMI $01:8D30      ; Negative subtype skips all player-specific setup.
```

### 01:8D10

Player setup

```asm
; Source    M   X   Instruction       Interpretation
01:8D10   8   8   LDA #$46
01:8D12   8   8   JSL $01802B       ; Issue request $46.
01:8D16   8   8   INC $0A55         ; Increment player +$7D.
01:8D19   8   8   LDA $09E9
01:8D1C   8   8   AND #$70
01:8D1E   8   8   ORA #$06
01:8D20   8   8   STA $11           ; Slot flags inherit player bits $70 and force $06.
01:8D22   8   8   LDA #$00
01:8D24   8   8   JSL $04A556       ; Invoke player service with A zero.
01:8D28   8   8   BRA $01:8D30      ; Continue into the active test on the same dispatch.
```

### 01:8D2A

Shared phase reset

```asm
; Source    M   X   Instruction       Interpretation
01:8D2A   8   8   LDA #$02
01:8D2C   8   8   STA $01           ; Restore phase 2 for incoming phases 4, 6 and 8.
01:8D2E   8   8   STZ $30           ; Clear +$30 then fall through without reinitializing markers.
```

### 01:8D30

Active owner gate

```asm
; Source    M   X   Instruction       Interpretation
01:8D30   8   8   LDA $0B
01:8D32   8   8   BMI $01:8D4A      ; Negative subtype skips the pose check.
01:8D34   8   8   LDA $09DA
01:8D37   8   8   CMP #$5C
01:8D39   8   8   BEQ $01:8D4A      ; Player pose $5C proceeds with existing facing.
01:8D3B   8   8   CMP #$5E
01:8D3D   8   8   BNE $01:8DAD      ; Only $5E remains eligible. Other poses request retirement.
01:8D3F   8   8   LDA #$40
01:8D41   8   8   TRB $11           ; Clear facing bit before inserting the current player bit.
01:8D43   8   8   LDA $09E9
01:8D46   8   8   AND #$40
01:8D48   8   8   TSB $11           ; Merge just bit 6.
```

### 01:8D4A

Old-marker decisions

```asm
; Source    M   X   Instruction       Interpretation
01:8D4A   8   8   LDA $0F
01:8D4C   8   8   BPL $01:8D54      ; Nonnegative markers skip the end test.
01:8D4E   8   8   LDA $13
01:8D50   8   8   CMP #$01
01:8D52   8   8   BEQ $01:8DAD      ; A negative marker with duration 1 retires before any emission.
01:8D54   8   8   LDA $0F
01:8D56   8   8   CMP $3B           ; Compare the entire old marker before checking bit 6.
01:8D58   8   8   STA $3B           ; Save the byte even when the following equality branch is taken.
01:8D5A   8   8   BEQ $01:8D6C
01:8D5C   8   8   BIT #$40          ; Changed marker must have bit $40 set.
01:8D5E   8   8   BEQ $01:8D6C
01:8D60   8   8   LDA $1FD1
01:8D63   8   8   BIT #$02          ; Require bit 1 at $1FD1.
01:8D65   8   8   BEQ $01:8D6C
01:8D67   8   8   JSR $8E07         ; Attempt wave creation using the slot position before this update.
01:8D6A   8   8   INC $3A           ; Count attempts after either outcome. No retry on an unchanged marker.
```

### 01:8D6C

Family switch and advance

```asm
; Source    M   X   Instruction       Interpretation
01:8D6C   8   8   LDA $0B
01:8D6E   8   8   BMI $01:8D84      ; Negative subtype bypasses family resynchronization.
01:8D70   8   8   LDA $1F44
01:8D73   8   8   CMP $3C           ; Compare the global family byte to the saved slot family.
01:8D75   8   8   BEQ $01:8D84
01:8D77   8   8   STA $3C           ; Store the change before computing the resumed selector.
01:8D79   8   8   LDA $0F
01:8D7B   8   8   AND #$0F
01:8D7D   8   8   CLC
01:8D7E   8   8   ADC $3C           ; New family plus old marker low nibble.
01:8D80   8   8   JSL $04B967       ; Restart at that selector.
01:8D84   8   8   JSL $04B94A       ; Advance sequence after examining the old marker.
```

### 01:8D88

Current marker processing

```asm
; Source    M   X   Instruction       Interpretation
01:8D88   8   8   JSL $04BCA2       ; Refresh sequence-linked state.
01:8D8C   8   8   JSR $8DC2         ; Recompute the active collision pointer from the new marker.
```

### 01:8D8F

Anchor selection

```asm
; Source    M   X   Instruction       Interpretation
01:8D8F   8   8   REP #$30
01:8D91  16  16   LDA $0A           ; Word load combines ID and subtype. Its sign is the subtype high bit.
01:8D93  16  16   BMI $01:8D9A
01:8D95  16  16   LDX #$09D8        ; Nonnegative owner uses player record $09D8.
01:8D98  16  16   BRA $01:8D9D
```

### 01:8D9A

Copy owner coordinates

```asm
; Source    M   X   Instruction       Interpretation
01:8D9A  16  16   LDX #$0CC8        ; Alternate base $0CC8 for the negative path.
01:8D9D  16  16   LDA $0005,X
01:8DA0  16  16   STA $05           ; Integer X only, followed by integer Y.
01:8DA2  16  16   LDA $0008,X
01:8DA5  16  16   STA $08           ; Leave the fractional position bytes untouched.
01:8DA7  16  16   SEP #$30
01:8DA9   8   8   JML $02D636       ; Submit after copying the anchor.
```

### 01:8DAD

Retirement request

```asm
; Source    M   X   Instruction       Interpretation
01:8DAD   8   8   LDA #$0A
01:8DAF   8   8   STA $01           ; Select phase $0A for the next pass.
01:8DB1   8   8   STA $30           ; Also mark +$30 with $0A. Counters are still unchanged.
01:8DB3   8   8   RTL
```

### 01:8DB4

Retirement execution

```asm
; Source    M   X   Instruction       Interpretation
01:8DB4   8   8   LDA $0B
01:8DB6   8   8   BMI $01:8DBE      ; Negative subtype bypasses both decrements.
01:8DB8   8   8   DEC $0A0D         ; Decrement player +$35.
01:8DBB   8   8   DEC $0A55         ; Decrement player +$7D.
01:8DBE   8   8   JML $02D933       ; Clear the weapon header and adjacent state through the shared service.
```

### 01:8DC2

Blade collision selection

```asm
; Source    M   X   Instruction       Interpretation
01:8DC2   8   8   SEP #$20
01:8DC4   8   8   LDA $0F
01:8DC6   8   8   AND #$10
01:8DC8   8   8   STA $30           ; Set +$30 to 0 or $10 from the current marker.
01:8DCA   8   8   BNE $01:8E05      ; A set bit returns without overwriting the previous pointer.
01:8DCC   8   8   LDA $0F
01:8DCE   8   8   REP #$20
01:8DD0  16   8   AND #$000F
01:8DD3  16   8   ASL A
01:8DD4  16   8   ASL A
01:8DD5  16   8   STA $0000         ; Scratch word = four times low nibble.
01:8DD8  16   8   LDA $0B
01:8DDA  16   8   AND #$00FF        ; Keep only the entire subtype byte.
01:8DDD  16   8   BEQ $01:8DEE      ; Exact zero chooses the shorter table pair.
01:8DDF  16   8   LDA $1F44         ; Test the full family word on nonzero subtype.
01:8DE2  16   8   BNE $01:8DE9
01:8DE4  16   8   LDA #$B837        ; Nonzero subtype with zero family uses $B837.
01:8DE7  16   8   BRA $01:8DFD
```

### 01:8DE9

Alternate nonzero family

```asm
; Source    M   X   Instruction       Interpretation
01:8DE9  16   8   LDA #$B84B        ; Use base $B84B.
01:8DEC  16   8   BRA $01:8DFD
```

### 01:8DEE

Standard family test

```asm
; Source    M   X   Instruction       Interpretation
01:8DEE  16   8   LDA $1F44         ; A word read also tests $1F45.
01:8DF1  16   8   BNE $01:8DF8
01:8DF3  16   8   LDA #$B817        ; Zero family selects $B817.
01:8DF6  16   8   BRA $01:8DFD
```

### 01:8DF8

Standard nonzero family

```asm
; Source    M   X   Instruction       Interpretation
01:8DF8  16   8   LDA #$B827        ; Select $B827.
01:8DFB  16   8   BRA $01:8DFD
```

### 01:8DFD

Install hitbox offset

```asm
; Source    M   X   Instruction       Interpretation
01:8DFD  16   8   CLC
01:8DFE  16   8   ADC $0000         ; Add the four-byte record displacement.
01:8E01  16   8   STA $20           ; Store a 16-bit offset. Bank is supplied by the consumer.
01:8E03  16   8   SEP #$20
01:8E05   8   8   RTS               ; Both paths return with byte A.
```

### 01:8E07

Search for a wave slot

```asm
; Source    M   X   Instruction       Interpretation
01:8E07   8   8   JSL $02D8C4       ; Search the same pool as the blade. Returns M8 X16.
```

### 01:8E0B

Emit wave

```asm
; Source    M   X   Instruction       Interpretation
01:8E0B   8  16   BNE $01:8E37      ; Failed search bypasses every write.
01:8E0D   8  16   INC $0000,X       ; Mark the free slot active.
01:8E10   8  16   LDA #$04
01:8E12   8  16   STA $000A,X       ; Set ID $04.
01:8E15   8  16   LDA $11
01:8E17   8  16   STA $0011,X       ; Copy flags and display selector.
01:8E1A   8  16   LDA $12
01:8E1C   8  16   STA $0012,X
01:8E1F   8  16   REP #$20
01:8E21  16  16   LDA #$FFE0
01:8E24  16  16   BIT $10           ; BIT reads a word spanning +$10 and +$11. V gets bit 6 of +$11.
01:8E26  16  16   BVC $01:8E2C      ; Facing clear keeps -32. Otherwise negate to +32.
01:8E28  16  16   EOR #$FFFF
01:8E2B  16  16   INC A
01:8E2C  16  16   CLC
01:8E2D  16  16   ADC $05           ; Add to the blade X before anchor refresh.
01:8E2F  16  16   STA $0005,X
01:8E32  16  16   LDA $08
01:8E34  16  16   STA $0008,X       ; Copy the previous Y word.
01:8E37  16  16   SEP #$30          ; Normalize both widths on either outcome.
01:8E39   8   8   RTS
```

### 01:8E3A

Wave phase selection

```asm
; Source    M   X   Instruction       Interpretation
01:8E3A   8   8   LDX $01
01:8E3C   8   8   JMP ($8E3F,X)     ; Separate table beginning at $8E3F.
```

### 01:8E4B

Wave initialization on its first dispatch

```asm
; Source    M   X   Instruction       Interpretation
01:8E4B   8   8   LDA #$02
01:8E4D   8   8   STA $01           ; Activate phase 2.
01:8E4F   8   8   STZ $30
01:8E51   8   8   INC $0A0D         ; Increment player +$35 and +$7D here, independently of the blade.
01:8E54   8   8   INC $0A55
01:8E57   8   8   LDA #$FF
01:8E59   8   8   STA $10
01:8E5B   8   8   STZ $18
01:8E5D   8   8   STZ $37
01:8E5F   8   8   STZ $3A           ; Reset the wave attempt byte.
01:8E61   8   8   REP #$20
01:8E63  16   8   LDA #$E5EE
01:8E66  16   8   STA $31           ; Assign $E5EE directly.
01:8E68  16   8   LDA #$F800
01:8E6B  16   8   JSL $018CA4       ; Apply facing to $F800.
01:8E6F  16   8   STA $1A           ; Store horizontal velocity and clear the next two words.
01:8E71  16   8   STZ $1C
01:8E73  16   8   STZ $1E
01:8E75  16   8   LDA #$B85F
01:8E78  16   8   STA $20           ; Assign the separate $B85F collision offset.
01:8E7A  16   8   SEP #$20
01:8E7C   8   8   LDA #$4F
01:8E7E   8   8   STA $16
01:8E80   8   8   LDA #$0E
01:8E82   8   8   JSL $04B967       ; Select sequence $0E in group $4F.
01:8E86   8   8   JSL $04BCA2       ; Refresh sequence state.
01:8E8A   8   8   JML $02D636       ; Submit without another move in this initializer.
```

### 02:D8C1

Search success

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force M8 and Z set while leaving X16.
02:D8C3   8  16   RTL
```

### 02:D8C4

Nine-slot search

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30
02:D8C6  16  16   LDX #$10D8        ; First weapon slot.
02:D8C9  16  16   LDA $0000,X
02:D8CC  16  16   BEQ $02:D8C1      ; Zero header word reaches success.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Add $40 per occupied record.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Exclusive limit $1318.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Exhaustion returns A=1 and Z clear.
02:D8DD   8  16   RTL
```

### 02:D933

Common weapon release

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Four word clears begin at +$00.
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E
02:D93B  16   8   STZ $2C           ; Last clear is +$2C. Marker cache and attempt count are outside the cleared words.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 03:A92D

Alternate family 7 request

```asm
; Source    M   X   Instruction       Interpretation
03:A92D   8   8   BIT $0F
03:A92F   8   8   BMI $03:A964      ; A negative marker branches away before testing bit 6.
03:A931   8   8   BVC $03:A95F
03:A933   8   8   JSL $02D8C4       ; Search the weapon pool on the eligible marker. Returns M8 X16.
```

### 03:A937

Alternate family 7 slot

```asm
; Source    M   X   Instruction       Interpretation
03:A937   8  16   BNE $03:A95F      ; Failure skips all record writes.
03:A939   8  16   INC $0000,X
03:A93C   8  16   LDA #$02
03:A93E   8  16   STA $000A,X       ; Assign ID 2.
03:A941   8  16   LDA #$82
03:A943   8  16   STA $000B,X       ; Assign subtype $82.
03:A946   8  16   LDA #$28
03:A948   8  16   STA $0018,X       ; Set the retained +$18 byte to $28.
03:A94B   8  16   LDA $11
03:A94D   8  16   AND #$70
03:A94F   8  16   ORA #$0E
03:A951   8  16   STA $0011,X       ; Merge inherited $70 bits and $0E.
03:A954   8  16   LDA #$07
03:A956   8  16   STA $003C,X       ; Family 7 in the slot and global.
03:A959   8  16   STA $1F44
03:A95C   8  16   STZ $0012,X       ; Clear display selector.
03:A95F   8  16   SEP #$30
03:A961   8   8   JMP $BB11
```

### 03:B21C

Independent high-byte writer

```asm
; Source    M   X   Instruction       Interpretation
03:B21C   8   8   LDA #$07          ; Load 7 in the bank $03 path.
03:B21E   8   8   STA $1F4F
03:B221   8   8   STA $1F45         ; Also store it to $1F45. The timing relative to a blade requires a trace.
03:B224   8   8   LDX $02
03:B226   8   8   JMP ($B229,X)
```

### 03:B463

First alternate family 0 request

```asm
; Source    M   X   Instruction       Interpretation
03:B463   8   8   LDA $0F
03:B465   8   8   BMI $03:B49C      ; A negative marker bypasses the request.
03:B467   8   8   BIT $0F
03:B469   8   8   BVC $03:B497      ; Require bit 6.
03:B46B   8   8   JSL $02D8C4       ; Search the weapon pool. Returns M8 X16.
```

### 03:B46F

First alternate family 0 slot

```asm
; Source    M   X   Instruction       Interpretation
03:B46F   8  16   BNE $03:B497      ; Allocation failure bypasses initialization.
03:B471   8  16   INC $0000,X
03:B474   8  16   LDA #$02
03:B476   8  16   STA $000A,X       ; ID 2 in the weapon pool.
03:B479   8  16   LDA #$82
03:B47B   8  16   STA $000B,X       ; Subtype $82.
03:B47E   8  16   LDA #$28
03:B480   8  16   STA $0018,X
03:B483   8  16   LDA $11
03:B485   8  16   AND #$70
03:B487   8  16   ORA #$0E
03:B489   8  16   STA $0011,X
03:B48C   8  16   LDA #$00
03:B48E   8  16   STA $003C,X       ; Write zero to both family selectors.
03:B491   8  16   STA $1F44
03:B494   8  16   STZ $0012,X
03:B497   8  16   SEP #$30
03:B499   8   8   JMP $BB11
```

### 03:B652

Second alternate family 0 request

```asm
; Source    M   X   Instruction       Interpretation
03:B652   8   8   LDA $0F
03:B654   8   8   BMI $03:B68B      ; Skip negative marker.
03:B656   8   8   BIT $0F
03:B658   8   8   BVC $03:B686      ; Require bit 6.
03:B65A   8   8   JSL $02D8C4       ; Search the weapon pool. Returns M8 X16.
```

### 03:B65E

Second alternate family 0 slot

```asm
; Source    M   X   Instruction       Interpretation
03:B65E   8  16   BNE $03:B686      ; Skip child writes on allocation failure.
03:B660   8  16   INC $0000,X
03:B663   8  16   LDA #$02
03:B665   8  16   STA $000A,X       ; ID 2 in the weapon pool.
03:B668   8  16   LDA #$82
03:B66A   8  16   STA $000B,X       ; Same alternate subtype.
03:B66D   8  16   LDA #$28
03:B66F   8  16   STA $0018,X
03:B672   8  16   LDA $11
03:B674   8  16   AND #$70
03:B676   8  16   ORA #$0E
03:B678   8  16   STA $0011,X
03:B67B   8  16   LDA #$00
03:B67D   8  16   STA $003C,X       ; Clear both family selectors.
03:B680   8  16   STA $1F44
03:B683   8  16   STZ $0012,X
03:B686   8  16   SEP #$30
03:B688   8   8   JMP $BB11
```

### 04:9550

Ground request

```asm
; Source    M   X   Instruction       Interpretation
04:9550   8   8   BIT $0F
04:9552   8   8   BVC $04:94DC      ; Old marker bit 6 must be set.
04:9554   8   8   JSL $02D8C4       ; Search the weapon pool. Returns M8 X16.
```

### 04:9558

Ground initialization

```asm
; Source    M   X   Instruction       Interpretation
04:9558   8  16   BNE $04:9567      ; Full pool skips all slot writes.
04:955A   8  16   JSR $9CDC         ; Common player blade setup.
04:955D   8  16   LDA #$00
04:955F   8  16   STA $003C,X       ; Ground selector 0 also goes into $1F44.
04:9562   8  16   STA $1F44
04:9565   8  16   SEP #$10
04:9567   8   8   JMP $B8FB         ; Continue even on failure, when X remains wide.
```

### 04:9BF9

Air request

```asm
; Source    M   X   Instruction       Interpretation
04:9BF9   8   8   BIT $0F
04:9BFB   8   8   BVC $04:9C10      ; Without bit 6, skip the request.
04:9BFD   8   8   JSL $02D8C4       ; Search the weapon pool. Returns M8 X16.
```

### 04:9C01

Air initialization

```asm
; Source    M   X   Instruction       Interpretation
04:9C01   8  16   BNE $04:9C10      ; Full pool skips the slot and family stores.
04:9C03   8  16   JSR $9CDC         ; Common setup.
04:9C06   8  16   LDA #$07
04:9C08   8  16   STA $003C,X       ; Air selector 7 also goes into $1F44.
04:9C0B   8  16   STA $1F44
04:9C0E   8  16   SEP #$10
```

### 04:9CD6

Player weapon activation

```asm
; Source    M   X   Instruction       Interpretation
04:9CD6   8  16   INC $0000,X       ; Increment the newly allocated slot byte.
04:9CD9   8  16   INC $35           ; Increment player +$35, later balanced at $018DB8.
04:9CDB   8  16   RTS
```

### 04:9CDC

Player blade setup

```asm
; Source    M   X   Instruction       Interpretation
04:9CDC   8  16   STZ $0018,X
04:9CDF   8  16   STZ $90
04:9CE1   8  16   LDA #$04
04:9CE3   8  16   STA $0012,X       ; Set display selector 4.
04:9CE6   8  16   LDA #$02
04:9CE8   8  16   STA $000A,X       ; ID 2 selects the blade bridge.
04:9CEB   8  16   LDA $B6
04:9CED   8  16   STA $000B,X       ; Copy the player character selector as the subtype.
04:9CF0   8  16   STZ $B7           ; Clear stored saber state.
04:9CF2   8  16   JSR $AD9C         ; Request palette reset.
04:9CF5   8  16   BRA $04:9CD6      ; Join activation and increment the player count.
```

### 04:A062

Another high-byte writer

```asm
; Source    M   X   Instruction       Interpretation
04:A062   8   8   LDA #$0A          ; Load $0A.
04:A064   8   8   STA $8B
04:A066   8   8   STA $1F45         ; A separate player path writes the high byte of the family comparison.
04:A069   8   8   STA $1F4F
```

### 80:DB9F

Ordinary weapon pass

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; First $40-byte record.
80:DBA4  16   8   TCD
80:DBA5  16   8   SEP #$30
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; A zero activity byte skips the handler.
80:DBAB   8   8   JSR $DBEF         ; Call the ID dispatch with the record as D.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; A nonzero selector changes how subsequent records are visited.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040
80:DBB9  16   8   CMP #$1318        ; Stop at $1318 exclusive after nine slots.
80:DBBC  16   8   BCC $80:DBA4
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Restricted weapon pass

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30
80:DBC9   8   8   LDA $00           ; Examine the same activity byte as the ordinary loop.
80:DBCB   8   8   BEQ $80:DBDC
80:DBCD   8   8   BPL $80:DBD4      ; A positive value can submit but bypasses the controller.
80:DBCF   8   8   JSR $DBF9         ; A negative one dispatches through $DBF9, bypassing only the saved position writes.
80:DBD2   8   8   BRA $80:DBDC
```

### 80:DBD4

Restricted resubmission

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E           ; Test the existing display byte.
80:DBD6   8   8   BPL $80:DBDC
80:DBD8   8   8   JSL $02D636       ; Submit only if its high bit is set.
```

### 80:DBDC

Restricted pass advance

```asm
; Source    M   X   Instruction       Interpretation
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; A cleared selector resumes ordinary iteration.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6      ; Continue on the restricted loop for the next record.
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 80:DBEF

Weapon dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Save prior integer X and Y in the slot.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24
80:DBF9  16   8   SEP #$20
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear bit 7 of display state.
80:DBFF   8   8   LDA $0A           ; Double the ID with byte registers.
80:DC01   8   8   ASL A
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Program-bank words at $F7A8. ID 2 indexes byte offset 4.
```

### 80:F7FE

Blade bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F7FE   8   8   JSL $018CC2       ; Long call to the bank $01 controller.
80:F802   8   8   RTS               ; Return to the walker.
```

### 80:F808

Wave bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F808   8   8   JSL $018E3A       ; ID $04 selects the independent wave entry.
80:F80C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-z-saber.md`
- `XSharp/Engine/Players/X3SaberMeleeControl.cs`
- `XSharp/Engine/Entities/Weapons/X3SaberWeapon.cs`
- `XSharp.Tests/X3SaberSlotTests.cs`
- `XSharp.Tests/SaberControlTests.cs`
- `XSharp/Engine/Players/X3SaberAnimation.cs`

## Open questions

- No frame trace establishes when each slot runs relative to its owner. Earlier free slots can already have been visited in the ascending pass. The role and availability of the alternate $0CC8 anchor require caller context.
- The hitbox helper reads $1F44 as a word, unlike the byte comparison used for sequence switching. An independent nonzero $1F45 would change hitbox selection. The local routine does not guarantee that byte is zero.
- The subtype low nibble directly indexes a pair of bytes without alignment enforcement. Known values are even. The displacement computation also trusts the script marker range. Unobserved inputs, target damage, transition timing, helper side effects and the full ID $04 wave controller remain outside this static blade review.
