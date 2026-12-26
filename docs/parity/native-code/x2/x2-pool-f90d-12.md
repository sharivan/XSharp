# X2 — Charged Silk Shot allocation, release and material branches

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The nine weapon slots have no direct stage tuples. The player helper at $08:C475 tries up to eight records with ID $12 and ordinals 8 down to 1. The generic $08:B837 path selects regular $09 or charged $12 with zero ordinal. The latter can instead allocate the same children with action 4 preset. For materials 0 through 4, $06:B990 maps each initialized child to $12, $1F, $20, $21 or $22. All five use $80:F9B3 and return to $01:A122. None of these stores selects the regular Silk Shot ID $09 at $01:9181. Materials 5 and 6 instead give each child an independent 30-visit countdown and one attempt to allocate an item. With constant modifiers and sufficient balance, eight successful releases debit the adjustment credited by $01:A135. The generic second debit halves on bit 0 alone, while the adjustment and child debits require bits 0 and 2 together.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon at D, stride $40 | +$00 | 1 | Zero is inactive. Negative enables restricted dispatch. The allocator tests the whole +$00..01 word. | `80:D0A8`, `80:D0CE`, `08:C4BC` |
| Weapon at D, stride $40 | +$01 | 1 | Even byte offset into $01:A127. $00 initializes, $02 acts, $04/$06/$08 converge, $0A releases, $0C handles items. | `01:A122`, `01:A16D`, `01:A179`, `01:A17E` |
| Weapon at D, stride $40 | +$0A | 1 | Weapon ID, initially $12 and then selected by the material map. | `80:D100`, `08:C4C1`, `01:A1B7` |
| Weapon at D, stride $40 | +$0B | 1 | Zero selects a group request. Nonzero is a 1-based ordinal within eight positions. | `08:C4C5`, `01:A135`, `01:A1A7` |
| Weapon at D, stride $40 | +$38 | 1 | Cached material from $1F1B. Normal selector range 0..4. Special cases 5 and 6. | `01:A161`, `01:A1A1`, `01:A1B2` |
| Weapon at D, stride $40 | +$20 | 2 | Address $B90C loaded at normal initialization. | `01:A1CD` |
| Weapon at D, stride $40 | +$30 | 1 | Set to $0C in the item path or $FF in normal setup. Cleared at release. | `01:A16F`, `01:A184`, `01:A24D` |
| Player at $09D8 | +$3B | 1 | Bit 6 gates another allocation attempt. | `08:C487`, `08:C4DD` |
| Player at $09D8 | +$89 | 1 | Group occupancy tested before allocation. Absolute address $0A61. | `08:C494`, `08:C49E`, `08:C4B6`, `01:A350` |
| WRAM $1F00 | +$BE | 2 | Low 14 bits of the resource word with high pair forced on writes. The producer tests only bits 8..13. | `08:C4A2`, `01:A148`, `01:A152`, `01:A279`, `01:A28B` |
| Weapon at D, stride $40 | +$02 | 1 | Action byte offset into $A20E or $A367. A direct child can start at 0, while the alternate spawner forces 4. | `01:A1F2`, `01:A21D`, `01:A228`, `01:A2A0`, `01:A362`, `01:A527` |
| Weapon at D, stride $40 | +$03 | 1 | Initialization latch reset on transition to release or burst. | `01:A21F`, `01:A247`, `01:A24B`, `01:A2A2`, `01:A2FB` |
| Weapon at D, stride $40 | +$0E | 1 | The walker clears bit 7. The visible path writes $81. Flight and burst read all remaining bits before refreshing it. | `80:D0FE`, `01:A2B1`, `01:A2EA` |
| Weapon at D, stride $40 | +$1A | 2 | Signed horizontal speed in 1/256 pixels, added by movement. | `01:A25E`, `01:A2E0`, `01:A4F8` |
| Weapon at D, stride $40 | +$1C | 2 | Signed vertical speed in 1/256 pixels, subtracted by movement. | `01:A263`, `01:A2AF`, `01:A2E5`, `01:A320`, `01:A4FD` |
| Weapon at D, stride $40 | +$1E | 2 | Low and high bytes are separate vertical and horizontal decrements. | `01:A268`, `01:A2A5` |
| Weapon at D, stride $40 | +$29 | 2 | Two signed probe offsets cleared together before flight. | `01:A26A`, `01:A296` |
| Weapon at D, stride $40 | +$37 | 1 | Remaining visits. Approach 32, falling burst 60, item approach 30. | `01:A1D3`, `01:A222`, `01:A30D`, `01:A325`, `01:A376`, `01:A3B8` |
| Weapon at D, stride $40 | +$39 | 1 | Burst marker cleared on initialization. Only the standard burst increments it locally. | `01:A18C`, `01:A2C6`, `01:A336` |
| Player at $09D8 | +$35 | 1 | First occupancy byte $0A0D. Also decremented by a zero-ordinal request. | `08:C4B4`, `01:A139`, `01:A34D`, `01:A50D` |
| Player at $09D8 | +$67 | 1 | Limit compared to +$35 at $0A3F. Each allocated child increments both counters. | `08:C4B8`, `01:A353`, `01:A513`, `08:B6EC` |
| Player at $09D8 | +$7D | 1 | Fourth count at $0A55. Distinct from the absolute $0A7D latch. | `08:C4BA`, `01:A356`, `01:A516` |
| Weapon at D, stride $40 | +$05 | 2 | Integer X. Movement also uses the fraction at +$04. | `01:A399`, `01:A402`, `01:A4A4`, `01:A4EB` |
| Weapon at D, stride $40 | +$08 | 2 | Integer Y. Movement also uses the fraction at +$07. | `01:A40E`, `01:A4B9`, `01:A4F3` |
| Weapon at D, stride $40 | +$11 | 1 | Bit 6 supplies orientation to the word BIT at +$10. | `01:A195`, `01:A257`, `01:A4C5`, `01:A4D7` |
| Player at $09D8 | +$37 | 1 | Bit 6 sampled in both player and child logic as $0A0F. | `08:C48B`, `01:A413` |
| Player at $09D8 | +$A5 | 1 | Bit 2 at $0A7D set on reset and cleared by each retirement. | `01:A449`, `01:A35B` |
| Item slot at X, stride $30 | +$0A | 1 | Item ID 1 for material 6, ID 2 for material 5. | `08:DFDB`, `08:E046` |
| Item slot at X, stride $30 | +$0B | 1 | Item parameter from the accumulator passed to the helper. | `08:DFE1`, `08:E04C` |
| Player at $09D8 | +$33 | 2 | Weapon selection. The cost lookup reads a word, while ID selection uses the low byte. Silk Shot uses 6. | `08:B88A`, `08:B904`, `08:C475` |
| Player at $09D8 | +$59 | 1 | Request 4 selects the charged ID in the generic route. Both callers clear it on return. | `08:B837`, `08:B8CC`, `08:B797`, `08:B834` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F931` | `B3 F9` | `80` | `80:F9B3` | `80:D104` | Weapon pool ID $12, indexed by twice the ID. |
| `80:F94B` | `B3 F9` | `80` | `80:F9B3` | `80:D104` | Weapon pool ID $1F, indexed by twice the ID. |
| `80:F94D` | `B3 F9` | `80` | `80:F9B3` | `80:D104` | Weapon pool ID $20, indexed by twice the ID. |
| `80:F94F` | `B3 F9` | `80` | `80:F9B3` | `80:D104` | Weapon pool ID $21, indexed by twice the ID. |
| `80:F951` | `B3 F9` | `80` | `80:F9B3` | `80:D104` | Weapon pool ID $22, indexed by twice the ID. |
| `80:F9B4` | `22 A1 01` | encoded | `01:A122` | `80:F9B3` | Shared long-call operand. |
| `08:C499` | `7B A4 01` | encoded | `01:A47B` | `08:C498` | Player-side hold check. |
| `08:C4AF` | `02 DB 00` | encoded | `00:DB02` | `08:C4AE` | Weapon allocation from player D. |
| `01:A127` | `35 A1` | `01` | `01:A135` | `01:A124` | State $00 in bank $01. |
| `01:A129` | `F2 A1` | `01` | `01:A1F2` | `01:A124` | State $02 in bank $01. |
| `01:A12B` | `36 A3` | `01` | `01:A336` | `01:A124` | State $04 in bank $01. |
| `01:A12D` | `36 A3` | `01` | `01:A336` | `01:A124` | State $06 in bank $01. |
| `01:A12F` | `36 A3` | `01` | `01:A336` | `01:A124` | State $08 in bank $01. |
| `01:A131` | `4D A3` | `01` | `01:A34D` | `01:A124` | State $0A in bank $01. |
| `01:A133` | `62 A3` | `01` | `01:A362` | `01:A124` | State $0C in bank $01. |
| `01:A158` | `02 A5` | `01` | `01:A502` | `01:A157` | Zero ordinal calls the alternate producer. |
| `01:A145` | `BA E2 08` | encoded | `08:E2BA` | `01:A144` | Conditional adjustment before spawning. |
| `01:A20E` | `16 A2` | `01` | `01:A216` | `01:A1F4` | Approach action, local RTS. |
| `01:A210` | `32 A2` | `01` | `01:A232` | `01:A1F4` | Hold action, local RTS. |
| `01:A212` | `47 A2` | `01` | `01:A247` | `01:A1F4` | Release action, local RTS. |
| `01:A214` | `BA A2` | `01` | `01:A2BA` | `01:A1F4` | Burst action, local RTS. |
| `01:A367` | `6D A3` | `01` | `01:A36D` | `01:A364` | Initial item offset 0. |
| `01:A369` | `B8 A3` | `01` | `01:A3B8` | `01:A364` | Item countdown. |
| `01:A36B` | `6D A3` | `01` | `01:A36D` | `01:A364` | Alternate item offset 4. |
| `01:A297` | `5C CB 08` | encoded | `08:CB5C` | `01:A296` | Tile property wrapper. |
| `01:A276` | `BA E2 08` | encoded | `08:E2BA` | `01:A275` | Per-child modifier. |
| `01:A3DE` | `CB DF 08` | encoded | `08:DFCB` | `01:A3DD` | Item $01 for material 6. |
| `01:A3E4` | `36 E0 08` | encoded | `08:E036` | `01:A3E3` | Item $02 for material 5. |
| `08:9477` | `75 C4` | `08` | `08:C475` | `08:9476` | Player invokes the charged helper. |
| `01:A47C` | `13 A4` | `01` | `01:A413` | `01:A47B` | Local hold test. |
| `01:A291` | `01 9C` | `01` | `01:9C01` | `01:A290` | Player firing anchor. |
| `01:A372` | `DA A4` | `01` | `01:A4DA` | `01:A371` | Item approach uses the same vector pairs. |
| `01:A508` | `02 DB 00` | encoded | `00:DB02` | `01:A507` | Weapon allocation from weapon D. |
| `08:DFD1` | `7D DA 00` | encoded | `00:DA7D` | `08:DFD0` | Item allocator for selector 6. |
| `08:E03C` | `7D DA 00` | encoded | `00:DA7D` | `08:E03B` | Item allocator for selector 5. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Generic selection for route A. |
| `08:B7CB` | `37 B8` | `08` | `08:B837` | `08:B7CA` | Generic selection for route B. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Route A weapon allocator. |
| `08:B7C5` | `02 DB 00` | encoded | `00:DB02` | `08:B7C4` | Route B weapon allocator. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D0A0

Ordinary weapon loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8
80:D0A5  16   8   TCD               ; D steps through $10D8..$12D8.
80:D0A6  16   8   SEP #$30          ; Set byte A and indexes before examining the slot.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; Skip inactive records.
80:D0AC   8   8   JSR $D0F0         ; Save coordinates then call the handler.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; Switch loop tails when $1F25 changes.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; Advance by $40 up to $1318 exclusive.
80:D0BA  16   8   CMP #$1318
80:D0BD  16   8   BCC $80:D0A5
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted weapon loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30          ; Reestablish both byte widths.
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD      ; Skip zero.
80:D0CE   8   8   BPL $80:D0D5      ; Positive status bypasses the handler.
80:D0D0   8   8   JSR $D0FA         ; Negative status enters after the coordinate save.
80:D0D3   8   8   BRA $80:D0DD
```

### 80:D0D5

Restricted visibility and loop tail.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Only recheck positive records whose visibility bit was set.
80:D0D9   8   8   JSL $00D859
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; If restriction clears, resume the ordinary advance.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7      ; Repeat for the same nine-slot pool.
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Shared weapon dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Previous integer X.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Previous integer Y.
80:D0FA  16   8   SEP #$20          ; A is a byte. X is already a byte from the walker.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear only the visibility high bit.
80:D100   8   8   LDA $0A           ; Double local ID to index two-byte entries.
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Resolve through $80:F90D in the program bank.
```

### 80:F9B3

Common charged Silk Shot bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9B3   8   8   JSL $01A122       ; All five IDs enter $01:A122 with M8 X8.
80:F9B7   8   8   RTS               ; The handler RTL returns here. RTS resumes the current walker.
```

### 08:C475

Player admits or maintains the charged group.

```asm
; Source    M   X   Instruction       Interpretation
08:C475   8   8   LDA $33
08:C477   8   8   CMP #$06
08:C479   8   8   BNE $08:C4DF      ; Require player +$33 = 6.
08:C47B   8   8   LDA $58
08:C47D   8   8   BEQ $08:C4DF      ; Require nonzero +$58.
08:C47F   8   8   LDA $5B
08:C481   8   8   CMP #$01
08:C483   8   8   BNE $08:C4DF      ; Require +$5B = 1.
08:C485   8   8   LDA #$40
08:C487   8   8   BIT $3B
08:C489   8   8   BNE $08:C4DF      ; Exit if bit 6 is already latched.
08:C48B   8   8   BIT $37
08:C48D   8   8   BNE $08:C494      ; Bit 6 in +$37 bypasses the global condition.
08:C48F   8   8   LDA $1F71
08:C492   8   8   BNE $08:C4E0      ; Nonzero $1F71 redirects to the reset path.
08:C494   8   8   LDA $89
08:C496   8   8   BEQ $08:C49E      ; The first group skips the hold test.
08:C498   8   8   JSL $01A47B       ; Check an existing group in player D context.
08:C49C   8   8   BEQ $08:C4DF      ; Zero returns immediately.
08:C49E   8   8   LDA $89
08:C4A0   8   8   BNE $08:C4DB      ; An existing group avoids a second allocation.
08:C4A2   8   8   LDA $1FBF
08:C4A5   8   8   AND #$3F
08:C4A7   8   8   BEQ $08:C4DF      ; Require a nonzero low six bits of the resource high byte.
08:C4A9   8   8   REP #$10
08:C4AB   8  16   LDY #$0008
08:C4AE   8  16   JSL $00DB02       ; Allocator returns M8 X16 with Z set on success.
08:C4B2   8  16   BNE $08:C4D9      ; Stop on first failure. Even an empty attempt reaches the latch.
08:C4B4   8  16   INC $35           ; Increment four counters per success.
08:C4B6   8  16   INC $89
08:C4B8   8  16   INC $67
08:C4BA   8  16   INC $7D
08:C4BC   8  16   INC $0000,X       ; Activate the returned slot.
08:C4BF   8  16   LDA #$12
08:C4C1   8  16   STA $000A,X       ; Store charged ID $12.
08:C4C4   8  16   TYA
08:C4C5   8  16   STA $000B,X       ; Set ordinal from Y. This producer leaves action +$02 untouched.
08:C4C8   8  16   REP #$20
08:C4CA  16  16   LDA $05
08:C4CC  16  16   STA $0005,X       ; Seed X from the player.
08:C4CF  16  16   LDA $08
08:C4D1  16  16   STA $0008,X       ; Seed Y from the player.
08:C4D4  16  16   SEP #$20
08:C4D6   8  16   DEY
08:C4D7   8  16   BNE $08:C4AE      ; Try ordinals 8 through 1.
08:C4D9   8  16   SEP #$10          ; Restore byte indexes.
08:C4DB   8   8   LDA #$40
08:C4DD   8   8   TSB $3B           ; Set bit 6 on the player.
08:C4DF   8   8   RTS
```

### 01:A122

Top-level state in weapon D.

```asm
; Source    M   X   Instruction       Interpretation
01:A122   8   8   LDX $01           ; Load even byte offset without scaling.
01:A124   8   8   JMP ($A127,X)     ; Seven words in bank $01 at $A127.
```

### 01:A135

Zero ordinal converts one request to released children.

```asm
; Source    M   X   Instruction       Interpretation
01:A135   8   8   LDA $0B
01:A137   8   8   BNE $01:A15E      ; Nonzero ordinals are already children.
01:A139   8   8   DEC $0A0D         ; Remove one from the first player count.
01:A13C   8   8   REP #$20
01:A13E  16   8   LDA $AF44         ; Read $0200 from DB $06.
01:A141  16   8   STA $0000
01:A144  16   8   JSL $08E2BA       ; Conditionally halve the word in scratch. Returns M16 X8.
01:A148  16   8   LDA $1FBE
01:A14B  16   8   CLC
01:A14C  16   8   ADC $0000         ; Add the adjusted amount.
01:A14F  16   8   ORA #$C000
01:A152  16   8   STA $1FBE         ; Force the high pair of flags.
01:A155  16   8   SEP #$20
01:A157   8   8   JSR $A502         ; Try up to eight action-4 children before freeing this slot.
01:A15A   8   8   JML $00DB67       ; Release the original even on failure.
```

### 08:E2BA

Resource modifier for both transactions.

```asm
; Source    M   X   Instruction       Interpretation
08:E2BA  16   8   LDA $1FD0
08:E2BD  16   8   AND #$0005
08:E2C0  16   8   CMP #$0005
08:E2C3  16   8   BNE $08:E2C8      ; Require both bits 0 and 2 of $1FD0.
08:E2C5  16   8   LSR $0000         ; Halve absolute scratch $0000 as a word.
08:E2C8  16   8   RTL
```

### 01:A15E

Resolve the world material.

```asm
; Source    M   X   Instruction       Interpretation
01:A15E   8   8   LDA $1F1B         ; Read checkpoint or splitter selector.
01:A161   8   8   STA $38           ; Cache it in the child.
01:A163   8   8   CMP #$06
01:A165   8   8   BEQ $01:A16B      ; Selector 6 takes the item branch.
01:A167   8   8   CMP #$05
01:A169   8   8   BNE $01:A172      ; Selector 5 also takes it. Others enter the player test.
01:A16B   8   8   LDA #$0C
01:A16D   8   8   STA $01           ; State $0C leaves +$02 unchanged.
01:A16F   8   8   STA $30           ; Set the companion byte to $0C too.
01:A171   8   8   RTL
```

### 01:A172

Admission test for a normal child.

```asm
; Source    M   X   Instruction       Interpretation
01:A172   8   8   JSR $A413
01:A175   8   8   BNE $01:A17C      ; Continue only with Z clear.
01:A177   8   8   LDA #$0A
01:A179   8   8   STA $01           ; Otherwise request retirement next visit.
01:A17B   8   8   RTL
```

### 01:A17C

Initialize a normal child without resetting its action.

```asm
; Source    M   X   Instruction       Interpretation
01:A17C   8   8   LDA #$02
01:A17E   8   8   STA $01           ; State 2 dispatches actions.
01:A180   8   8   LDA #$FF
01:A182   8   8   STA $10
01:A184   8   8   STA $30
01:A186   8   8   STZ $18
01:A188   8   8   STZ $12
01:A18A   8   8   STZ $2B
01:A18C   8   8   STZ $39           ; Clear the burst marker.
01:A18E   8   8   LDA $09E9
01:A191   8   8   AND #$70
01:A193   8   8   ORA #$06
01:A195   8   8   STA $11           ; Derive flags from the player.
01:A197   8   8   JSR $A47F         ; Apply the ordinal offset and facing change.
01:A19A   8   8   LDA #$48
01:A19C   8   8   STA $16           ; Set selector $48.
01:A19E   8   8   LDA $1F1B
01:A1A1   8   8   STA $38           ; Refresh the material.
01:A1A3   8   8   ASL A
01:A1A4   8   8   ASL A
01:A1A5   8   8   ASL A
01:A1A6   8   8   CLC
01:A1A7   8   8   ADC $0B
01:A1A9   8   8   DEC A
01:A1AA   8   8   TAX
01:A1AB   8   8   LDA $B910,X       ; DB $06 byte index is 8 times material plus ordinal minus 1.
01:A1AE   8   8   JSL $08C690       ; Initialize the child sequence. The service saves P and DB.
01:A1B2   8   8   LDX $38
01:A1B4   8   8   LDA $B990,X       ; Material 0..4 reads $12,$1F,$20,$21,$22 at $06:B990.
01:A1B7   8   8   STA $0A           ; Write the local ID. Every listed result still dispatches here.
01:A1B9   8   8   LDX $38
01:A1BB   8   8   LDA $B6F0,X       ; Pick the service argument by material.
01:A1BE   8   8   TAY
01:A1BF   8   8   LDX #$30
01:A1C1   8   8   JSL $018000       ; Request the service with X=$30. Saved P restores M8 X8.
01:A1C5   8   8   JSR $A4DA         ; Add the initial displacement and set velocities.
01:A1C8   8   8   REP #$20
01:A1CA  16   8   LDA #$B90C
01:A1CD  16   8   STA $20           ; Store the $B90C record address.
01:A1CF  16   8   SEP #$20
01:A1D1   8   8   LDA #$20
01:A1D3   8   8   STA $37           ; Start the 32-visit counter.
01:A1D5   8   8   LDA $0B
01:A1D7   8   8   CMP #$01
01:A1D9   8   8   BNE $01:A1EE      ; Only ordinal 1 makes the extra request.
01:A1DB   8   8   LDA #$4B
01:A1DD   8   8   JSL $00851E
01:A1E1   8   8   REP #$20
01:A1E3  16   8   LDA #$9FEF
01:A1E6  16   8   STA $31           ; Install the $9FEF service parameter.
01:A1E8  16   8   SEP #$20
01:A1EA   8   8   JSL $08C9B8       ; Call the conditional service before the common tail.
01:A1EE   8   8   JML $00D859       ; Tail-call visibility and return to the bridge.
```

### 01:A1F2

Run one normal action and inspect its resulting state.

```asm
; Source    M   X   Instruction       Interpretation
01:A1F2   8   8   LDX $02
01:A1F4   8   8   JSR ($A20E,X)     ; Call one of four local RTS routines. Each returns M8 X8.
01:A1F7   8   8   LDA $02
01:A1F9   8   8   CMP #$06
01:A1FB   8   8   BNE $01:A209      ; Only resulting action 6 can skip the visibility tail.
01:A1FD   8   8   LDA $38
01:A1FF   8   8   CMP #$03
01:A201   8   8   BNE $01:A209      ; Also require material 3.
01:A203   8   8   LDA $09CC
01:A206   8   8   LSR A
01:A207   8   8   BCC $01:A20D      ; Even $09CC skips the call.
01:A209   8   8   JML $00D859       ; Run the shared visibility test otherwise.
```

### 01:A20D

Even-tick exception.

```asm
; Source    M   X   Instruction       Interpretation
01:A20D   8   8   RTL               ; Return directly to the bridge.
```

### 01:A216

Action 0 approaches the player.

```asm
; Source    M   X   Instruction       Interpretation
01:A216   8   8   JSR $A413
01:A219   8   8   BNE $01:A222      ; Z clear keeps the hold alive.
01:A21B   8   8   LDA #$04
01:A21D   8   8   STA $02           ; Release routes to action 4 on the next visit.
01:A21F   8   8   STZ $03           ; Clear the one-shot entry latch.
01:A221   8   8   RTS
```

### 01:A222

Count down before moving.

```asm
; Source    M   X   Instruction       Interpretation
01:A222   8   8   DEC $37
01:A224   8   8   BNE $01:A22B      ; Only the first 31 of 32 visits move.
01:A226   8   8   LDA #$02
01:A228   8   8   STA $02           ; The last selects action 2.
01:A22A   8   8   RTS
```

### 01:A22B

Move and follow the player.

```asm
; Source    M   X   Instruction       Interpretation
01:A22B   8   8   JSL $00D9AF       ; Update fixed-point positions.
01:A22F   8   8   JMP $A3F6         ; Add the player delta before the local RTS.
```

### 01:A232

Action 2 maintains attachment.

```asm
; Source    M   X   Instruction       Interpretation
01:A232   8   8   JSR $A413
01:A235   8   8   BNE $01:A23E      ; Z clear updates the anchor.
01:A237   8   8   LDA #$04
01:A239   8   8   STA $02           ; Otherwise schedule release.
01:A23B   8   8   STZ $03           ; Clear its entry latch.
01:A23D   8   8   RTS
```

### 01:A23E

Hold at the current firing anchor.

```asm
; Source    M   X   Instruction       Interpretation
01:A23E   8   8   JSR $A4C8         ; Refresh facing.
01:A241   8   8   JSR $9C01         ; Recompute the player-relative position.
01:A244   8   8   JMP $A47F         ; Add the ordinal bias and return.
```

### 01:A247

Action 4 launches once per child.

```asm
; Source    M   X   Instruction       Interpretation
01:A247   8   8   LDX $03
01:A249   8   8   BNE $01:A296      ; Already initialized goes to the tile query.
01:A24B   8   8   INC $03           ; Latch the release.
01:A24D   8   8   STZ $30
01:A24F   8   8   JSR $A4C8         ; Sample player facing before choosing velocity.
01:A252   8   8   REP #$20
01:A254  16   8   LDA #$0400
01:A257  16   8   BIT $10
01:A259  16   8   BVS $01:A25E      ; Bit 6 of +$11 selects positive X.
01:A25B  16   8   LDA #$FC00
01:A25E  16   8   STA $1A           ; Horizontal speed is +4 or -4 pixels per motion call.
01:A260  16   8   LDA #$0100
01:A263  16   8   STA $1C           ; Initial upward speed is 1.
01:A265  16   8   LDA #$0020
01:A268  16   8   STA $1E           ; Set vertical decrement $20 and horizontal decrement 0.
01:A26A  16   8   STZ $29           ; Zero both signed probe offsets.
01:A26C  16   8   LDA $AF44         ; Read the $0200 amount again.
01:A26F  16   8   LSR A
01:A270  16   8   LSR A
01:A271  16   8   LSR A
01:A272  16   8   STA $0000         ; Divide by eight.
01:A275  16   8   JSL $08E2BA       ; $0040 becomes $0020 if the modifier applies.
01:A279  16   8   LDA $1FBE
01:A27C  16   8   AND #$3FFF
01:A27F  16   8   SEC
01:A280  16   8   SBC $0000         ; Subtract from the low fourteen bits.
01:A283  16   8   BPL $01:A288      ; Clamp a negative result to zero.
01:A285  16   8   LDA #$0000
01:A288  16   8   ORA #$C000
01:A28B  16   8   STA $1FBE         ; Restore high flags and store once.
01:A28E  16   8   SEP #$20
01:A290   8   8   JSR $9C01         ; Snap back to the firing anchor.
01:A293   8   8   JMP $A47F         ; Add the per-child offset.
```

### 01:A296

Check the tile before flight motion.

```asm
; Source    M   X   Instruction       Interpretation
01:A296   8   8   JSL $08CB5C       ; $08:CB60 saves D, X and P. $08:CBC4 reads the property byte via [$10],Y.
01:A29A   8   8   CMP #$33
01:A29C   8   8   BCC $01:A2A5      ; Unsigned values below $33 keep flying.
01:A29E   8   8   LDA #$06
01:A2A0   8   8   STA $02           ; Otherwise enter action 6.
01:A2A2   8   8   STZ $03           ; Reset entry latch and skip motion.
01:A2A4   8   8   RTS
```

### 01:A2A5

Accelerate and advance.

```asm
; Source    M   X   Instruction       Interpretation
01:A2A5   8   8   JSL $00D919       ; Subtract the two decrement bytes and move with the new speeds.
01:A2A9   8   8   LDA #$FB
01:A2AB   8   8   CMP $1D
01:A2AD   8   8   BMI $01:A2B1      ; Skip the write if bit 7 of $FB minus +$1D is set.
01:A2AF   8   8   STA $1D           ; Overwrite only the high byte of vertical speed.
01:A2B1   8   8   LDA $0E
01:A2B3   8   8   BNE $01:A2B9      ; Keep flying if the prior visibility byte still has any bit set.
01:A2B5   8   8   LDA #$0A
01:A2B7   8   8   STA $01           ; Otherwise request retirement before the outer visibility check.
01:A2B9   8   8   RTS
```

### 01:A2BA

Action 6 initializes the standard burst.

```asm
; Source    M   X   Instruction       Interpretation
01:A2BA   8   8   LDA $38
01:A2BC   8   8   CMP #$03
01:A2BE   8   8   BEQ $01:A2F7      ; Material 3 has its own timer path.
01:A2C0   8   8   LDX $03
01:A2C2   8   8   BNE $01:A2EA      ; After the first visit resume movement.
01:A2C4   8   8   INC $03
01:A2C6   8   8   INC $39           ; Set the marker read by states 4, 6 and 8.
01:A2C8   8   8   JSL $08E0F0       ; Try an effect slot. Failure still continues.
01:A2CC   8   8   LDA #$4C
01:A2CE   8   8   JSL $00851E
01:A2D2   8   8   REP #$20
01:A2D4  16   8   LDA $0B
01:A2D6  16   8   AND #$00FF
01:A2D9  16   8   DEC A
01:A2DA  16   8   ASL A
01:A2DB  16   8   ASL A
01:A2DC  16   8   TAX
01:A2DD  16   8   LDA $B958,X       ; Read a word pair at $06:B958 plus four times ordinal minus four.
01:A2E0  16   8   STA $1A           ; Reset horizontal speed.
01:A2E2  16   8   LDA $B95A,X
01:A2E5  16   8   STA $1C           ; Reset vertical speed.
01:A2E7  16   8   SEP #$20
01:A2E9   8   8   RTS
```

### 01:A2EA

Standard burst movement.

```asm
; Source    M   X   Instruction       Interpretation
01:A2EA   8   8   LDA $0E
01:A2EC   8   8   BNE $01:A2F2      ; Any remaining visibility bit keeps the current state.
01:A2EE   8   8   LDA #$0A
01:A2F0   8   8   STA $01           ; Zero selects retirement.
01:A2F2   8   8   JSL $00D9AF       ; Advance even on the transition visit.
01:A2F6   8   8   RTS
```

### 01:A2F7

Material 3 initializes a falling child.

```asm
; Source    M   X   Instruction       Interpretation
01:A2F7   8   8   LDX $03
01:A2F9   8   8   BNE $01:A325      ; On subsequent visits decrement the timer.
01:A2FB   8   8   INC $03
01:A2FD   8   8   JSL $08CB42       ; First draw uses the low two bits.
01:A301   8   8   AND #$03
01:A303   8   8   TAX
01:A304   8   8   LDA $B74A,X       ; Index four bytes at $06:B74A.
01:A307   8   8   JSL $08C690       ; Start the chosen sequence.
01:A30B   8   8   LDA #$3C
01:A30D   8   8   STA $37           ; Set 60 visits. This path does not increment +$39.
01:A30F   8   8   REP #$20
01:A311  16   8   JSL $08CB42       ; Second draw returns with M16 X8 because $08:CB5A restores P.
01:A315  16   8   AND #$00FF
01:A318  16   8   CLC
01:A319  16   8   ADC #$0100
01:A31C  16   8   EOR #$FFFF
01:A31F  16   8   INC A
01:A320  16   8   STA $1C           ; Store -(256 + low byte) in 1/256 pixel units.
01:A322  16   8   SEP #$20
01:A324   8   8   RTS
```

### 01:A325

Material 3 countdown.

```asm
; Source    M   X   Instruction       Interpretation
01:A325   8   8   DEC $37
01:A327   8   8   BNE $01:A32D      ; Continue until the sixtieth decrement.
01:A329   8   8   LDA #$0A
01:A32B   8   8   STA $01           ; Select retirement on zero.
01:A32D   8   8   JSL $08C673       ; Advance the sequence including the expiry visit.
01:A331   8   8   JSL $00DA02       ; Move vertically on all 60 visits.
01:A335   8   8   RTS
```

### 01:A336

States 4, 6 and 8 share a response.

```asm
; Source    M   X   Instruction       Interpretation
01:A336   8   8   LDA $39
01:A338   8   8   BNE $01:A345      ; Already marked uses the second response.
01:A33A   8   8   LDA #$02
01:A33C   8   8   STA $01           ; Restore state 2.
01:A33E   8   8   LDA #$06
01:A340   8   8   STA $02           ; Route to action 6.
01:A342   8   8   STZ $03           ; Require its first-visit logic.
01:A344   8   8   RTL
```

### 01:A345

Second response after a marked burst.

```asm
; Source    M   X   Instruction       Interpretation
01:A345   8   8   LDA #$0A
01:A347   8   8   STA $01           ; Request retirement.
01:A349   8   8   JML $08E0F0       ; Tail-call the effect request.
```

### 01:A34D

State $0A releases a child.

```asm
; Source    M   X   Instruction       Interpretation
01:A34D   8   8   DEC $0A0D         ; Decrement all four player counters unconditionally.
01:A350   8   8   DEC $0A61
01:A353   8   8   DEC $0A3F
01:A356   8   8   DEC $0A55
01:A359   8   8   LDA #$04
01:A35B   8   8   TRB $0A7D         ; Clear bit 2 of $0A7D independently of the remaining count.
01:A35E   8   8   JML $00DB67       ; Free this record and return to the bridge.
```

### 01:A362

State $0C dispatches special materials.

```asm
; Source    M   X   Instruction       Interpretation
01:A362   8   8   LDX $02
01:A364   8   8   JMP ($A367,X)     ; Program-bank offset 0 or 4 initializes. Offset 2 counts down.
```

### 01:A36D

Separate item preparation for each child.

```asm
; Source    M   X   Instruction       Interpretation
01:A36D   8   8   LDA #$02
01:A36F   8   8   STA $02           ; Both producer actions converge on 2.
01:A371   8   8   JSR $A4DA         ; Use the same approach vector as the weapon.
01:A374   8   8   LDA #$1E
01:A376   8   8   STA $37           ; Set 30 visits.
01:A378   8   8   STZ $18
01:A37A   8   8   LDA $09E9
01:A37D   8   8   AND #$F0
01:A37F   8   8   ORA #$04
01:A381   8   8   STA $11
01:A383   8   8   REP #$20
01:A385  16   8   LDX $0B
01:A387  16   8   DEX
01:A388  16   8   LDA $B995,X       ; Read one signed byte at $06:B995 + ordinal - 1.
01:A38B  16   8   AND #$00FF
01:A38E  16   8   BIT #$0080
01:A391  16   8   BEQ $01:A396      ; Sign extend if negative.
01:A393  16   8   ORA #$FF00
01:A396  16   8   CLC
01:A397  16   8   ADC $05
01:A399  16   8   STA $05           ; Bias X by -16, 0 or +16.
01:A39B  16   8   SEP #$20
01:A39D   8   8   LDA #$12
01:A39F   8   8   STA $16
01:A3A1   8   8   LDA #$01
01:A3A3   8   8   JSL $08C690       ; Begin sequence 1 with +$16 = $12.
01:A3A7   8   8   LDA $38
01:A3A9   8   8   CMP #$05
01:A3AB   8   8   BEQ $01:A3B7      ; Selector 5 keeps that group.
01:A3AD   8   8   LDA #$07
01:A3AF   8   8   STA $16
01:A3B1   8   8   LDA #$01
01:A3B3   8   8   JSL $08C690       ; Selector 6 changes +$16 to 7 and initializes again.
01:A3B7   8   8   RTL
```

### 01:A3B8

Expire after 29 movement visits.

```asm
; Source    M   X   Instruction       Interpretation
01:A3B8   8   8   DEC $37
01:A3BA   8   8   BNE $01:A3E7      ; First 29 decrements take the motion path.
01:A3BC   8   8   LDA #$0A
01:A3BE   8   8   STA $01           ; The thirtieth schedules cleanup before requesting an item.
01:A3C0   8   8   JSR $A468         ; Reset player bytes.
01:A3C3   8   8   REP #$31          ; Use word A and indexes with carry clear.
01:A3C5  16  16   LDA $0A0B
01:A3C8  16  16   AND #$00FF
01:A3CB  16  16   ADC #$0100
01:A3CE  16  16   TAY
01:A3CF  16  16   JSL $018011       ; Call with Y=$0100 + low byte of $0A0B. Returns M16 X16.
01:A3D3  16  16   SEP #$30          ; Restore M8 X8.
01:A3D5   8   8   LDA $38
01:A3D7   8   8   CMP #$05
01:A3D9   8   8   BEQ $01:A3E1      ; Selector 5 takes the other item tail.
01:A3DB   8   8   LDA #$00
01:A3DD   8   8   JML $08DFCB       ; Selector 6 requests item $01 with parameter zero.
```

### 01:A3E1

Selector 5 expiry.

```asm
; Source    M   X   Instruction       Interpretation
01:A3E1   8   8   LDA #$00
01:A3E3   8   8   JML $08E036       ; Request item $02 with parameter zero.
```

### 01:A3E7

Special approach before expiry.

```asm
; Source    M   X   Instruction       Interpretation
01:A3E7   8   8   JSL $00D9AF       ; Apply velocity.
01:A3EB   8   8   JSR $A3F6         ; Track integer movement of the player.
01:A3EE   8   8   JSL $08C673       ; Step the sequence.
01:A3F2   8   8   JML $00D859       ; Refresh visibility.
```

### 01:A3F6

Compensate for player motion.

```asm
; Source    M   X   Instruction       Interpretation
01:A3F6   8   8   REP #$20
01:A3F8  16   8   LDA $09DD
01:A3FB  16   8   SEC
01:A3FC  16   8   SBC $09FA         ; Subtract previous player X.
01:A3FF  16   8   CLC
01:A400  16   8   ADC $05
01:A402  16   8   STA $05           ; Apply the signed delta to integer X.
01:A404  16   8   LDA $09E0
01:A407  16   8   SEC
01:A408  16   8   SBC $09FC         ; Subtract previous player Y.
01:A40B  16   8   CLC
01:A40C  16   8   ADC $08
01:A40E  16   8   STA $08           ; Apply the delta to integer Y.
01:A410  16   8   SEP #$20
01:A412   8   8   RTS
```

### 01:A413

Shared hold test returns a condition in Z.

```asm
; Source    M   X   Instruction       Interpretation
01:A413   8   8   LDA $0A0F
01:A416   8   8   BIT #$40
01:A418   8   8   BEQ $01:A444      ; A clear player bit 6 runs the reset path.
01:A41A   8   8   LDA $09DA
01:A41D   8   8   CMP #$16
01:A41F   8   8   BEQ $01:A444      ; Player states $16, $0E, $0C, $1A, $1C, $1E, $24, $2C and $30 reset too.
01:A421   8   8   CMP #$0E
01:A423   8   8   BEQ $01:A444
01:A425   8   8   CMP #$0C
01:A427   8   8   BEQ $01:A444
01:A429   8   8   CMP #$1A
01:A42B   8   8   BEQ $01:A444
01:A42D   8   8   CMP #$1C
01:A42F   8   8   BEQ $01:A444
01:A431   8   8   CMP #$1E
01:A433   8   8   BEQ $01:A444
01:A435   8   8   CMP #$24
01:A437   8   8   BEQ $01:A444
01:A439   8   8   CMP #$2C
01:A43B   8   8   BEQ $01:A444
01:A43D   8   8   CMP #$30
01:A43F   8   8   BEQ $01:A444
01:A441   8   8   CMP #$3A          ; State $3A sets Z directly without a reset. All other surviving states clear Z.
01:A443   8   8   RTS               ; RTS preserves the comparison flags.
```

### 01:A444

Reset and signal release.

```asm
; Source    M   X   Instruction       Interpretation
01:A444   8   8   JSR $A468         ; Clear four player bytes.
01:A447   8   8   LDA #$04
01:A449   8   8   TSB $0A7D         ; Set bit 2 in $0A7D.
01:A44C   8   8   LDA #$49
01:A44E   8   8   LDX $38
01:A450   8   8   CPX #$03
01:A452   8   8   BNE $01:A456      ; Direct-page +$38 chooses between two control requests. D belongs to the current caller.
01:A454   8   8   LDA #$4A
01:A456   8   8   JSL $008549       ; Queue the request.
01:A45A   8   8   REP #$30
01:A45C  16  16   LDY #$0106
01:A45F  16  16   JSL $018011       ; Call the service with Y=$0106. Returns M16 X16.
01:A463  16  16   SEP #$30
01:A465   8   8   LDA #$00          ; Set Z for the caller.
01:A467   8   8   RTS
```

### 01:A468

Reset release state.

```asm
; Source    M   X   Instruction       Interpretation
01:A468   8   8   STZ $0A30         ; Clear $0A30, $0A32, $0A33 and $0A67.
01:A46B   8   8   STZ $0A32
01:A46E   8   8   STZ $0A33
01:A471   8   8   STZ $0A67
01:A474   8   8   LDA #$03
01:A476   8   8   JSL $008549       ; Queue a control request. P is restored by the callee.
01:A47A   8   8   RTS
```

### 01:A47B

Long-call wrapper for the player.

```asm
; Source    M   X   Instruction       Interpretation
01:A47B   8   8   JSR $A413         ; Keep D on the player and propagate the local Z result.
01:A47E   8   8   RTL
```

### 01:A47F

Apply ordinal offsets.

```asm
; Source    M   X   Instruction       Interpretation
01:A47F   8   8   REP #$20
01:A481  16   8   LDA $0B
01:A483  16   8   AND #$00FF
01:A486  16   8   DEC A
01:A487  16   8   ASL A
01:A488  16   8   TAX
01:A489  16   8   LDA $B978,X       ; DB $06 has eight signed X/Y byte pairs, indexed by twice ordinal minus two.
01:A48C  16   8   BIT #$0080
01:A48F  16   8   BEQ $01:A496      ; Branch on a nonnegative X offset.
01:A491  16   8   ORA #$FF00        ; Fill the upper byte for a negative offset.
01:A494  16   8   BRA $01:A499
```

### 01:A496

Mirror and add X. Read Y.

```asm
; Source    M   X   Instruction       Interpretation
01:A496  16   8   AND #$00FF
01:A499  16   8   BIT $10
01:A49B  16   8   BVS $01:A4A1      ; Keep X if +$11 bit 6 is set. Negate otherwise.
01:A49D  16   8   EOR #$FFFF
01:A4A0  16   8   INC A
01:A4A1  16   8   CLC
01:A4A2  16   8   ADC $05
01:A4A4  16   8   STA $05           ; Update integer X.
01:A4A6  16   8   LDA $B979,X       ; Read Y one byte after X.
01:A4A9  16   8   BIT #$0080
01:A4AC  16   8   BEQ $01:A4B3      ; Handle nonnegative Y separately.
01:A4AE  16   8   ORA #$FF00
01:A4B1  16   8   BRA $01:A4B6
```

### 01:A4B3

Add Y and update orientation.

```asm
; Source    M   X   Instruction       Interpretation
01:A4B3  16   8   AND #$00FF
01:A4B6  16   8   CLC
01:A4B7  16   8   ADC $08
01:A4B9  16   8   STA $08           ; Store the adjusted Y.
01:A4BB  16   8   SEP #$20
01:A4BD   8   8   LDX $0B
01:A4BF   8   8   DEX
01:A4C0   8   8   LDA $B988,X       ; DB $06 ordinal table has $40 at ordinals 3, 4, 7, 8 and zero otherwise.
01:A4C3   8   8   EOR $11
01:A4C5   8   8   STA $11           ; Toggle bit 6 for those four ordinals.
01:A4C7   8   8   RTS
```

### 01:A4C8

Refresh facing before position calculation.

```asm
; Source    M   X   Instruction       Interpretation
01:A4C8   8   8   LDA $11
01:A4CA   8   8   AND #$BF
01:A4CC   8   8   STA $0000         ; Keep all bits except 6.
01:A4CF   8   8   LDA $09E9
01:A4D2   8   8   AND #$40
01:A4D4   8   8   ORA $0000
01:A4D7   8   8   STA $11           ; Merge bit 6 of $09E9.
01:A4D9   8   8   RTS
```

### 01:9C01

Player anchor calculation shared by hold and launch.

```asm
; Source    M   X   Instruction       Interpretation
01:9C01   8   8   LDX $1F44
01:9C04   8   8   LDA $B5F6,X       ; DB $06 X magnitude indexed by $1F44.
01:9C07   8   8   STA $0000
01:9C0A   8   8   STZ $0001
01:9C0D   8   8   STZ $0003
01:9C10   8   8   LDA $B5F7,X
01:9C13   8   8   STA $0002         ; Y byte is signed.
01:9C16   8   8   BPL $01:9C1B
01:9C18   8   8   DEC $0003
01:9C1B   8   8   REP #$20
01:9C1D  16   8   LDA $0000
01:9C20  16   8   BIT $10
01:9C22  16   8   BVS $01:9C28      ; Mirror X from bit 6 of +$11.
01:9C24  16   8   EOR #$FFFF
01:9C27  16   8   INC A
01:9C28  16   8   CLC
01:9C29  16   8   ADC $09DD
01:9C2C  16   8   STA $05           ; Write player X plus offset.
01:9C2E  16   8   LDA $09E0
01:9C31  16   8   CLC
01:9C32  16   8   ADC $0002
01:9C35  16   8   STA $08           ; Write player Y plus offset.
01:9C37  16   8   SEP #$20
01:9C39   8   8   RTS
```

### 01:A4DA

Initial positions and matching approach velocities.

```asm
; Source    M   X   Instruction       Interpretation
01:A4DA   8   8   REP #$20
01:A4DC  16   8   LDA $0B
01:A4DE  16   8   AND #$00FF
01:A4E1  16   8   DEC A
01:A4E2  16   8   ASL A
01:A4E3  16   8   ASL A
01:A4E4  16   8   TAX
01:A4E5  16   8   LDA $B938,X       ; DB $06, eight signed word pairs at $B938. Index = 4 times (ordinal - 1).
01:A4E8  16   8   CLC
01:A4E9  16   8   ADC $05
01:A4EB  16   8   STA $05           ; Add -256, 0 or 256 to integer X.
01:A4ED  16   8   LDA $B93A,X
01:A4F0  16   8   CLC
01:A4F1  16   8   ADC $08
01:A4F3  16   8   STA $08           ; Add the paired Y displacement.
01:A4F5  16   8   LDA $B958,X       ; $B958 has the same stride. Each nonzero axis travels inward 8 pixels per call.
01:A4F8  16   8   STA $1A
01:A4FA  16   8   LDA $B95A,X       ; Positive Y speed moves up. Initial 256-pixel offsets leave 8 after 31 calls or 24 after 29, before other biases.
01:A4FD  16   8   STA $1C
01:A4FF  16   8   SEP #$20
01:A501   8   8   RTS
```

### 01:A502

Alternate producer inside a zero-ordinal weapon.

```asm
; Source    M   X   Instruction       Interpretation
01:A502   8   8   REP #$10
01:A504   8  16   LDY #$0008        ; Count down from eight with X16.
01:A507   8  16   JSL $00DB02       ; Both outcomes preserve Y and return M8 X16.
01:A50B   8  16   BNE $01:A53D      ; Stop on the first failed allocation.
01:A50D   8  16   INC $0A0D         ; Increment the four absolute player counters.
01:A510   8  16   INC $0A61
01:A513   8  16   INC $0A3F
01:A516   8  16   INC $0A55
01:A519   8  16   INC $0000,X       ; Activate the free slot.
01:A51C   8  16   LDA #$12
01:A51E   8  16   STA $000A,X       ; Child remains in the charged $12 family.
01:A521   8  16   TYA
01:A522   8  16   STA $000B,X       ; Set ordinal from Y.
01:A525   8  16   LDA #$04
01:A527   8  16   STA $0002,X       ; Force action 4. Normal admission retains it. Item admission maps 4 to setup.
01:A52A   8  16   REP #$20
01:A52C  16  16   LDA $09DD
01:A52F  16  16   STA $0005,X       ; Copy player X.
01:A532  16  16   LDA $09E0
01:A535  16  16   STA $0008,X       ; Copy player Y.
01:A538  16  16   SEP #$20
01:A53A   8  16   DEY
01:A53B   8  16   BNE $01:A507      ; Repeat through ordinal 1.
01:A53D   8  16   SEP #$10          ; Restore byte indexes.
01:A53F   8   8   RTS
```

### 00:DB02

Reserve a weapon record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8  16   REP #$30
00:DB04  16  16   LDX #$10D8
00:DB07  16  16   LDA $0000,X       ; Read status and state as one word.
00:DB0A  16  16   BEQ $00:DAFF      ; Zero returns through $00:DAFF.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC               ; Step by $40.
00:DB0E  16  16   ADC #$0040
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318
00:DB15  16  16   BCC $00:DB07      ; Scan nine records.
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; Exhaustion returns Z clear with M8 X16.
00:DB1B   8  16   RTL
```

### 00:DAFF

Shared successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z while retaining the word index of the free slot.
00:DB01   8  16   RTL
```

### 00:DB67

Release a weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear status and state.
00:DB6B  16   8   STZ $02           ; Clear action and entry latch for reuse.
00:DB6D  16   8   STZ $0E           ; Also clear the words at +$0E and +$2C.
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20          ; Return in M8 X8.
00:DB73   8   8   RTL
```

### 08:DFCB

Create item $01.

```asm
; Source    M   X   Instruction       Interpretation
08:DFCB   8   8   REP #$10
08:DFCD   8  16   STA $0000
08:DFD0   8  16   JSL $00DA7D       ; Allocate with X16.
08:DFD4   8  16   BNE $08:DFF2      ; No slot means immediate exit, without retry.
08:DFD6   8  16   INC $0000,X
08:DFD9   8  16   LDA #$01
08:DFDB   8  16   STA $000A,X       ; Write item ID.
08:DFDE   8  16   LDA $0000
08:DFE1   8  16   STA $000B,X       ; Parameter is zero on the charged path.
08:DFE4   8  16   REP #$20
08:DFE6  16  16   LDA $05
08:DFE8  16  16   STA $0005,X       ; Copy the child position.
08:DFEB  16  16   LDA $08
08:DFED  16  16   STA $0008,X
08:DFF0  16  16   SEP #$20
08:DFF2   8  16   SEP #$10          ; Restore X8 on either result.
08:DFF4   8   8   RTL
```

### 08:E036

Create item $02.

```asm
; Source    M   X   Instruction       Interpretation
08:E036   8   8   REP #$10
08:E038   8  16   STA $0000
08:E03B   8  16   JSL $00DA7D       ; Allocate with X16.
08:E03F   8  16   BNE $08:E05D      ; No retry on exhaustion.
08:E041   8  16   INC $0000,X
08:E044   8  16   LDA #$02
08:E046   8  16   STA $000A,X       ; Write item ID.
08:E049   8  16   LDA $0000
08:E04C   8  16   STA $000B,X       ; Use the zero parameter.
08:E04F   8  16   REP #$20
08:E051  16  16   LDA $05
08:E053  16  16   STA $0005,X       ; Copy the child position.
08:E056  16  16   LDA $08
08:E058  16  16   STA $0008,X
08:E05B  16  16   SEP #$20
08:E05D   8  16   SEP #$10          ; Restore X8 on either result.
08:E05F   8   8   RTL
```

### 00:DA7D

Item allocation is separate from the weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8  16   REP #$30
00:DA7F  16  16   LDX #$1518        ; Start at $1518.
00:DA82  16  16   LDA $0000,X
00:DA85  16  16   BEQ $00:DAFF      ; Return M8 X16 and Z set via the shared exit.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Sixteen slots of $30 bytes below $1818.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818
00:DA90  16  16   BCC $00:DA82
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; Failure also returns M8 X16 with Z clear.
00:DA96   8  16   RTL
```

### 08:9476

Call from the player update.

```asm
; Source    M   X   Instruction       Interpretation
08:9476   8   8   JSR $C475         ; Check the charged group before selecting the player state.
08:9479   8   8   LDX $01
08:947B   8   8   JSR ($94C6,X)     ; Return with byte indexes for the local state table.
```

### 08:C4E0

Global-condition reset branch.

```asm
; Source    M   X   Instruction       Interpretation
08:C4E0   8   8   STZ $58           ; Zero player +$58, +$5B and +$5A.
08:C4E2   8   8   STZ $5B
08:C4E4   8   8   STZ $5A
08:C4E6   8   8   JMP $C400         ; Continue in the player helper.
```

### 08:B6E2

First eligibility exit.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E2   8   8   SEP #$10
08:B6E4   8   8   STZ $59           ; Clear the request and return with byte indexes.
08:B6E6   8   8   RTS
```

### 08:B6E7

Generic player firing route A.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E7   8   8   STA $0000
08:B6EA   8   8   LDA $35
08:B6EC   8   8   CMP $67
08:B6EE   8   8   BCS $08:B6E2      ; Require +$35 below +$67.
08:B6F0   8   8   LDA $1F1E
08:B6F3   8   8   BNE $08:B6E2      ; Require $1F1E clear.
08:B6F5   8   8   LDA $33
08:B6F7   8   8   BEQ $08:B711
08:B6F9   8   8   LDA $A5
08:B6FB   8   8   BIT #$04
08:B6FD   8   8   BNE $08:B6E2      ; A nonzero weapon also checks +$A5 bit 2.
08:B6FF   8   8   LDA $33
08:B701   8   8   CMP #$02
08:B703   8   8   BEQ $08:B711
08:B705   8   8   CMP #$06
08:B707   8   8   BEQ $08:B711      ; Weapon 6 bypasses this first +$7D check.
08:B709   8   8   CMP #$0C
08:B70B   8   8   BEQ $08:B711
08:B70D   8   8   LDA $7D
08:B70F   8   8   BNE $08:B6E2
08:B711   8   8   JSL $00DB02       ; Get a slot. The callee changes X8 to X16 on both exits.
```

### 08:B715

Route A activates the generic request.

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; Exit on exhaustion.
08:B717   8  16   JSR $B837         ; Resolve ID and debit the resource.
08:B71A   8  16   BEQ $08:B795      ; Z set cancels activation.
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E         ; Store ID plus one.
08:B720   8  16   JSR $C4E9         ; Preserve X16 across the helper via $08:C51C.
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731
08:B727   8  16   LDA #$40
08:B729   8  16   TRB $87
08:B72B   8  16   LDA #$03
08:B72D   8  16   JSL $008549
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795      ; Nonzero +$3D skips activation.
08:B735   8  16   INC $35           ; Increment only the first counter.
08:B737   8  16   INC $0000,X       ; Activate this slot.
08:B73A   8  16   STZ $0018,X
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X
08:B746   8  16   LDY #$0000        ; Default ordinal zero.
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A      ; Weapon 6 bypasses the override reserved for $0C.
08:B74F   8  16   LDA $1F35
08:B752   8  16   BEQ $08:B75A
08:B754   8  16   STA $0030,X
08:B757   8  16   LDY #$0001
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X       ; Write +$0B = 0 for either Silk Shot ID.
08:B75E   8  16   LDA $1F1E
08:B761   8  16   AND #$FF
08:B763   8  16   TAY
08:B764   8  16   LDA $AFDB,Y
08:B767   8  16   BEQ $08:B795      ; Optional update depends on DB $06 table byte.
08:B769   8  16   LDA #$10
08:B76B   8  16   STA $50
08:B76D   8  16   STZ $6F
08:B76F   8  16   LDA $13
08:B771   8  16   STA $0001
08:B774   8  16   PHX
08:B775   8  16   LDA $0F
08:B777   8  16   AND #$0F
08:B779   8  16   CLC
08:B77A   8  16   ADC $0000
08:B77D   8  16   JSR $C65A
08:B780   8  16   PLX
08:B781   8  16   LDA $0F
08:B783   8  16   AND #$0F
08:B785   8  16   CLC
08:B786   8  16   ADC $0000
08:B789   8  16   ASL A
08:B78A   8  16   STA $003C,X
08:B78D   8  16   STA $1F44         ; Publish the computed firing anchor index.
08:B790   8  16   LDA $0001
08:B793   8  16   STA $13
```

### 08:B795

Route A cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:B795   8  16   SEP #$10          ; Restore byte indexes. Early branches from route B may already have X8.
08:B797   8   8   STZ $59           ; Clear the player request.
08:B799   8   8   RTS
```

### 08:B79A

Generic player firing route B.

```asm
; Source    M   X   Instruction       Interpretation
08:B79A   8   8   STA $0000
08:B79D   8   8   LDA $35
08:B79F   8   8   CMP $67
08:B7A1   8   8   BCS $08:B795      ; Require the same count limit.
08:B7A3   8   8   LDA $1F1E
08:B7A6   8   8   BNE $08:B795      ; Check the common latch.
08:B7A8   8   8   LDA $33
08:B7AA   8   8   BEQ $08:B7C4
08:B7AC   8   8   LDA $A5
08:B7AE   8   8   BIT #$04
08:B7B0   8   8   BNE $08:B795      ; Test the player inhibit bit.
08:B7B2   8   8   LDA $33
08:B7B4   8   8   CMP #$02
08:B7B6   8   8   BEQ $08:B7C4
08:B7B8   8   8   CMP #$06
08:B7BA   8   8   BEQ $08:B7C4      ; Weapon 6 reaches the allocator.
08:B7BC   8   8   CMP #$0C
08:B7BE   8   8   BEQ $08:B7C4
08:B7C0   8   8   LDA $7D
08:B7C2   8   8   BNE $08:B832
08:B7C4   8   8   JSL $00DB02       ; Allocator returns M8 X16.
```

### 08:B7C8

Route B uses the same zero ordinal.

```asm
; Source    M   X   Instruction       Interpretation
08:B7C8   8  16   BNE $08:B832      ; Exit on allocation failure.
08:B7CA   8  16   JSR $B837         ; Select the same regular or charged ID.
08:B7CD   8  16   BEQ $08:B832      ; Exit on rejection.
08:B7CF   8  16   INC A
08:B7D0   8  16   STA $1F1E         ; Store ID plus one.
08:B7D3   8  16   JSR $C4E9         ; Helper saves and restores word X.
08:B7D6   8  16   BIT $87
08:B7D8   8  16   BVC $08:B7E4
08:B7DA   8  16   LDA #$40
08:B7DC   8  16   TRB $87
08:B7DE   8  16   LDA #$03
08:B7E0   8  16   JSL $008549
08:B7E4   8  16   LDA $3D
08:B7E6   8  16   BNE $08:B832      ; Check the same activation gate.
08:B7E8   8  16   INC $35
08:B7EA   8  16   INC $0000,X       ; Activate the slot.
08:B7ED   8  16   STZ $0018,X
08:B7F0   8  16   LDA $59
08:B7F2   8  16   BEQ $08:B7F9
08:B7F4   8  16   LDA $A9
08:B7F6   8  16   STA $0018,X
08:B7F9   8  16   LDY #$0000        ; Default to zero.
08:B7FC   8  16   LDA $33
08:B7FE   8  16   CMP #$0C
08:B800   8  16   BNE $08:B80D      ; Weapon 6 skips the override.
08:B802   8  16   LDA $1F35
08:B805   8  16   BEQ $08:B80D
08:B807   8  16   STA $0030,X
08:B80A   8  16   LDY #$0001
08:B80D   8  16   TYA
08:B80E   8  16   STA $000B,X       ; Store zero ordinal.
08:B811   8  16   LDA $1F1E
08:B814   8  16   AND #$FF
08:B816   8  16   TAY
08:B817   8  16   LDA $AFDB,Y
08:B81A   8  16   BEQ $08:B832      ; Skip the optional update on zero.
08:B81C   8  16   LDA #$10
08:B81E   8  16   STA $50
08:B820   8  16   STZ $6F
08:B822   8  16   LDA $0000
08:B825   8  16   ASL A
08:B826   8  16   STA $003C,X
08:B829   8  16   STA $1F44         ; Here the firing anchor index uses doubled scratch directly.
08:B82C   8  16   LDA $0000
08:B82F   8  16   JSR $C65A
```

### 08:B832

Route B cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:B832   8  16   SEP #$10          ; Restore X8. The +$7D gate can arrive already at X8.
08:B834   8   8   STZ $59
08:B836   8   8   RTS
```

### 08:B837

Generic ID selection and charged-count gate.

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856      ; Requests 0 or 1 skip the count gate.
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856
08:B843   8  16   CMP #$04
08:B845   8  16   BEQ $08:B856
08:B847   8  16   CMP #$0E
08:B849   8  16   BEQ $08:B856      ; Weapon 6 is outside the three exemptions.
08:B84B   8  16   LDA $35
08:B84D   8  16   BNE $08:B853      ; Charged Silk Shot requires both +$35 and +$7D clear.
08:B84F   8  16   LDA $7D
08:B851   8  16   BEQ $08:B856      ; Zero accepts this gate.
08:B853   8  16   LDA #$00          ; Return with Z set on rejection.
08:B855   8  16   RTS
```

### 08:B856

Assign the provisional ID.

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862      ; Weapon 6 skips the +$AA check.
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853
08:B862   8  16   TXY               ; Save the free slot address in Y.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X
08:B86A   8  16   STA $000A,Y       ; Write preliminary ID from $06:AF22.
08:B86D   8  16   BNE $08:B87C
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y       ; Initialize +$12 relative to the free slot.
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; Nonzero weapon proceeds to the costs.
08:B885   8  16   JMP $B926
```

### 08:B888

Check the initial resource amount.

```asm
; Source    M   X   Instruction       Interpretation
08:B888   8  16   REP #$20
08:B88A  16  16   LDX $33           ; Word index at +$33 must equal $0006 for the Silk Shot amounts.
08:B88C  16  16   LDA $AF28,X       ; DB $06 at $AF2E gives $0100.
08:B88F  16  16   STA $0002
08:B892  16  16   LDA $1FD0
08:B895  16  16   AND #$0005
08:B898  16  16   CMP #$0005
08:B89B  16  16   BNE $08:B8A0      ; Halve only with modifier bits 0 and 2 set.
08:B89D  16  16   LSR $0002
08:B8A0  16  16   LDA $1FB8,X       ; Weapon 6 reads $1FBE.
08:B8A3  16  16   BIT #$3F00
08:B8A6  16  16   BEQ $08:B8B8      ; Reject if bits 8..13 are all clear.
08:B8A8  16  16   AND #$3FFF
08:B8AB  16  16   CPX #$0012
08:B8AE  16  16   BNE $08:B8BA      ; The higher threshold belongs to index $0012, a different weapon.
08:B8B0  16  16   CMP #$1C00
08:B8B3  16  16   BCS $08:B8BA
08:B8B5  16  16   LDA #$0000
08:B8B8  16  16   BRA $08:B92D
```

### 08:B8BA

Subtract and choose a weapon-table row.

```asm
; Source    M   X   Instruction       Interpretation
08:B8BA  16  16   SEC
08:B8BB  16  16   SBC $0002
08:B8BE  16  16   BPL $08:B8C3      ; Clamp the initial debit at zero.
08:B8C0  16  16   LDA #$0000
08:B8C3  16  16   ORA #$C000
08:B8C6  16  16   STA $1FB8,X       ; Write the flagged balance.
08:B8C9  16  16   STZ $0004
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF
08:B8D1  16  16   CMP #$0004
08:B8D4  16  16   BNE $08:B902      ; Only request 4 pays the second debit.
08:B8D6  16  16   LDA $AF3E,X       ; Weapon 6 reads $0200 from $06:AF44.
08:B8D9  16  16   STA $0002
08:B8DC  16  16   LDA $1FD0
08:B8DF  16  16   BIT #$0001
08:B8E2  16  16   BEQ $08:B8E7      ; Here modifier bit 0 alone halves the debit.
08:B8E4  16  16   LSR $0002
08:B8E7  16  16   LDA $1FB8,X
08:B8EA  16  16   AND #$3FFF
08:B8ED  16  16   SEC
08:B8EE  16  16   SBC $0002
08:B8F1  16  16   BPL $08:B8F6      ; Clamp again.
08:B8F3  16  16   LDA #$0000
08:B8F6  16  16   ORA #$C000
08:B8F9  16  16   STA $1FB8,X       ; Store the result before dispatch.
08:B8FC  16  16   LDA #$000B
08:B8FF  16  16   STA $0004         ; Select the charged row, eleven bytes after the ordinary row.
08:B902  16  16   SEP #$20
08:B904   8  16   LDA $33
08:B906   8  16   LSR A
08:B907   8  16   CLC
08:B908   8  16   ADC $0004
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; Weapon 6 uses index 3 at $06:AF64 for ID $09 or index 14 at $06:AF6F for ID $12.
08:B90F   8  16   BMI $08:B92D
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; Both Silk Shot choices take the ordinary store.
08:B915   8  16   TSB $87
08:B917   8  16   INC $1F1D
08:B91A   8  16   INC $1F1D
08:B91D   8  16   INC $35
08:B91F   8  16   LDA #$00
08:B921   8  16   BRA $08:B92D
```

### 08:B923

Commit the selected weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Y addresses the free record. The charged choice writes $12 here.
08:B926   8  16   STZ $0012,X       ; This store uses X, still the lookup index on this path.
08:B929   8  16   LDA $000A,Y
08:B92C   8  16   TYX               ; Restore the slot into X. Its nonzero address clears Z.
```

### 08:B92D

Normalize return widths.

```asm
; Source    M   X   Instruction       Interpretation
08:B92D   8  16   SEP #$20          ; Success arrives M8. The resource rejection at $B8B8 enters M16. Both return M8 X16.
08:B92F   8  16   RTS
```

### 08:C4E9

Control request preserves the allocated slot.

```asm
; Source    M   X   Instruction       Interpretation
08:C4E9   8  16   PHX               ; Push word X before using byte indexes.
08:C4EA   8  16   SEP #$10
08:C4EC   8   8   LDA $33
08:C4EE   8   8   BNE $08:C506      ; Weapon 6 branches to $C506.
```

### 08:C506

Restore the slot after the optional request.

```asm
; Source    M   X   Instruction       Interpretation
08:C506   8   8   LDA #$00
08:C508   8   8   LDX $59
08:C50A   8   8   CPX #$04
08:C50C   8   8   BNE $08:C50F      ; Request 4 adds one to the control index.
08:C50E   8   8   INC A
08:C50F   8   8   CLC
08:C510   8   8   ADC $33
08:C512   8   8   TAX
08:C513   8   8   LDA $AFC4,X
08:C516   8   8   BMI $08:C51C      ; Skip on a negative selection.
08:C518   8   8   JSL $008549
08:C51C   8   8   REP #$10          ; Restore X16 before pulling the saved word.
08:C51E   8  16   PLX
08:C51F   8  16   RTS               ; Return M8 X16.
```

## Sources

- `docs/levels/native-spatial-triggers.md`
- `tools/parity/test_native_event_handlers.py`
- `XSharp/Engine/Entities/Logical/DebrisMaterial.cs`
- `XSharp.Tests/StreamedSplitterTests.cs`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`

## Open questions

- Static control flow only. Counts are dispatch visits. Allocation, pause state, changed player flags, camera visibility and other writers can change elapsed frames or truncate a volley. Route A and B identify possible zero-ordinal producers. Their activation depends on player state and resource gates. The separate $08:C475 helper creates nonzero ordinals directly.
- DB $06 for absolute ROM data follows the boot convention at $00:803B and matching material map. The indexed jumps use the program bank. The local routine assumes ordinals 1..8 and material 0..6 without bounds checks. No path here proves which values a modified checkpoint or splitter might supply.
- The XSharp material state and splitter tests document the selector source. No live resource, item, collision or gameplay parity was tested.
