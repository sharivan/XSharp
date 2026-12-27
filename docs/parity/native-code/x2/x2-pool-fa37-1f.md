# X2 — Wheel Gator projectile modes, ricochet and surface tracking

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. $03:E2C2 is headerless file offset 0x01E2C2. The eight-slot projectile pool uses ID $1F at $80FA75. The creator at $03C008 fills +$0B from scratch as an even byte offset, selecting seven paths through $03E2C7. Offsets two and twelve share a late motion sequence. Four and six differ at setup before using the same bounce code. Eight and ten use terrain-triggered release. The gate at $1F38 and accounting byte $1F55 do not apply uniformly to all seven. This table has no direct placement family. Other pools also use ID $1F. The parent path is Wheel Gator, type 3 ID $3C. Its two parameter-zero placement candidates are stage 08 row 143 and stage 12 row 21. Neither row directly places projectile $1F. In the checkpoint 3 CPU route, $1F/0C keeps its vertical velocity across surface acquisition. The later $1F/02 lure can be released on its first busy dispatch before snapping to the player's column.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile | +$00 | 1 | Activity with alternate-sweep sign bit. | `80:D162`, `80:D184`, `03:C011`, `00:DB69` |
| Projectile | +$01 | 1 | Main offset, generally an even value zero through twelve. | `03:E2D5`, `03:E332`, `03:E438`, `03:E467`, `03:E5B0`, `03:E5BD`, `03:E640` |
| Projectile | +$05 | 2 | Integer X, initially based on parent and signed displacement. | `03:C035`, `03:E37B`, `03:E67D`, `03:E68A` |
| Projectile | +$08 | 2 | Integer Y. Surface tracking replaces only its low byte. | `03:C03E`, `03:E384`, `03:E670`, `03:E716` |
| Projectile | +$0A | 1 | Projectile-local ID $1F. | `03:C016`, `80:D1BA` |
| Projectile | +$0B | 1 | Even parameter used as a byte offset without scaling. | `03:C01C`, `03:E2C2` |
| Projectile | +$0E | 1 | Display flags also tested during contact. | `80:D1B8`, `08:D758` |
| Projectile | +$0F | 1 | Parameter zero ends when the sign bit is set. | `03:E31F` |
| Projectile | +$10 | 1 | Set to $63 or $62. A16 BIT here also reads the next byte. | `03:E302`, `03:E757`, `03:E5F3`, `03:E602` |
| Projectile | +$11 | 1 | Inherited attributes. Bit six controls several sign choices. | `03:C022`, `03:E2FE`, `03:C0DD`, `03:E753` |
| Projectile | +$12 | 1 | Zero for parameter four and six for parameter six. | `03:E49E`, `03:E4A2`, `03:E4A4` |
| Projectile | +$16 | 1 | Sequence set $62 or $61. | `03:E313`, `03:E4E0`, `03:E614` |
| Projectile | +$18 | 1 | Byte copied from a shared WRAM array. | `03:E2F1`, `03:E5E2`, `03:E746` |
| Projectile | +$1A | 2 | Signed horizontal motion, negated at the ricochet. | `03:E3DE`, `03:E4BF`, `03:E562`, `03:E609` |
| Projectile | +$1C | 2 | Signed vertical motion. Positive values move upward. Surface acquisition leaves +832 intact until the common ceiling handler zeroes it. | `03:E38B`, `03:E4C4`, `03:E55A`, `03:E5D6`, `03:E6AC`, `03:E3CB` |
| Projectile | +$1E | 1 | Unsigned decrement applied to vertical motion. | `03:E418`, `03:E4D4`, `00:D991` |
| Projectile | +$20 | 2 | Terrain descriptor word $E131 or $E13B. | `03:E395`, `03:E4CE`, `03:E60E`, `08:CD62` |
| Projectile | +$22 | 4 | Saved integer X and Y in the ordinary sweep. | `80:D1AE`, `80:D1B2` |
| Projectile | +$26 | 3 | Contact bytes initialized to two, two, zero on the moving paths. | `03:E75B`, `03:E75D`, `03:E75F`, `03:E5F7`, `03:E5F9`, `03:E5FB` |
| Projectile | +$2B | 1 | Terrain results tested with masks $03, $08 or $0F. | `03:E3C3`, `03:E502`, `03:E57B`, `03:E628`, `08:CD73` |
| Projectile | +$31 | 2 | Auxiliary word $A664 on several variants. | `03:E30D`, `03:E390`, `03:E4C9`, `03:E6B1` |
| Projectile | +$37 | 1 | Long counter starts at $60. Some states decrement without testing for zero. | `03:E39B`, `03:E3B7`, `03:E412`, `03:E54B`, `03:E56F` |
| Projectile | +$38 | 1 | Delay. Sign drives the rise and hold, zero drives the ricochet. | `03:E39F`, `03:E3B9`, `03:E3F9`, `03:E4DC`, `03:E54D` |
| Projectile | +$39 | 1 | First height acquisition latch. | `03:E6A3`, `03:E6F6`, `03:E711` |
| Low WRAM | $0000 | 7 | Creator scratch contains parameter at zero, signed X and Y displacements at two and four, attributes at six. | `03:C019`, `03:C027`, `03:C03B`, `03:C01F` |
| Low WRAM | $1F38 | 1 | Transfer cursor. Nonzero defers setup for five modes. Parameter two still returns through the outer bounds check. | `03:E2DE`, `03:E35E`, `03:E4A6`, `03:E692` |
| Low WRAM | $1F55 | 1 | Shared counter, increment and decrement sites exclude parameters eight and ten. | `03:E2E8`, `03:E323`, `03:E357`, `03:E496`, `03:E665`, `03:E64F`, `03:E341` |
| Low WRAM | $1F56 | 1 | Data bank lookup index for ungated variants. | `03:E616` |
| Low WRAM | $1F57 | 1 | Phase byte added to the half-X height index. | `03:E72B` |
| Wheel Gator | +$34 | 1 | Alternating burst quota, then delay. | `03:BC79`, `03:BCB5`, `03:BCBB` |
| Wheel Gator | +$3A | 1 | Attempt counter whose parity selects parameters four and six. | `03:BC7B`, `03:BC84`, `03:BCB1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA75` | `33 FB` | `80` | `80:FB33` | `80:D1BE` | Projectile $1F at $FA37 plus $3E. |
| `03:E2C7` | `D5 E2` | `03` | `03:E2D5` | `03:E2C4` | Zero, stationary. |
| `03:E2C9` | `32 E3` | `03` | `03:E332` | `03:E2C4` | Two, player-aligned. |
| `03:E2CB` | `38 E4` | `03` | `03:E438` | `03:E2C4` | Four, first arc. |
| `03:E2CD` | `67 E4` | `03` | `03:E467` | `03:E2C4` | Six, alternate arc. |
| `03:E2CF` | `B0 E5` | `03` | `03:E5B0` | `03:E2C4` | Eight, horizontal. |
| `03:E2D1` | `BD E5` | `03` | `03:E5BD` | `03:E2C4` | Ten, diagonal. |
| `03:E2D3` | `40 E6` | `03` | `03:E640` | `03:E2C4` | Twelve, sample and latch. |
| `03:E2DA` | `DE E2` | `03` | `03:E2DE` | `03:E2D7` | Gate and setup. |
| `03:E2DC` | `1F E3` | `03` | `03:E31F` | `03:E2D7` | Status check. |
| `03:E349` | `57 E3` | `03` | `03:E357` | `03:E334` | Register. |
| `03:E34B` | `5E E3` | `03` | `03:E35E` | `03:E334` | Wait. |
| `03:E34D` | `AF E3` | `03` | `03:E3AF` | `03:E334` | Enter rise. |
| `03:E34F` | `B3 E3` | `03` | `03:E3B3` | `03:E334` | Rise. |
| `03:E351` | `F7 E3` | `03` | `03:E3F7` | `03:E334` | Hold. |
| `03:E353` | `0E E4` | `03` | `03:E40E` | `03:E334` | Traverse. |
| `03:E355` | `2B E4` | `03` | `03:E42B` | `03:E334` | Accelerate. |
| `03:E459` | `96 E4` | `03` | `03:E496` | `03:E43A` | Register. |
| `03:E45B` | `A2 E4` | `03` | `03:E4A2` | `03:E43A` | Zero setting. |
| `03:E45D` | `EC E4` | `03` | `03:E4EC` | `03:E43A` | Upward arc. |
| `03:E45F` | `15 E5` | `03` | `03:E515` | `03:E43A` | Downward arc. |
| `03:E461` | `4B E5` | `03` | `03:E54B` | `03:E43A` | Hold. |
| `03:E463` | `6F E5` | `03` | `03:E56F` | `03:E43A` | Vertical step. |
| `03:E465` | `92 E5` | `03` | `03:E592` | `03:E43A` | Final motion. |
| `03:E488` | `96 E4` | `03` | `03:E496` | `03:E469` | Register. |
| `03:E48A` | `9E E4` | `03` | `03:E49E` | `03:E469` | Setting six. |
| `03:E48C` | `EC E4` | `03` | `03:E4EC` | `03:E469` | Upward arc. |
| `03:E48E` | `15 E5` | `03` | `03:E515` | `03:E469` | Downward arc. |
| `03:E490` | `4B E5` | `03` | `03:E54B` | `03:E469` | Hold. |
| `03:E492` | `6F E5` | `03` | `03:E56F` | `03:E469` | Vertical step. |
| `03:E494` | `92 E5` | `03` | `03:E592` | `03:E469` | Final motion. |
| `03:E5B9` | `D1 E5` | `03` | `03:E5D1` | `03:E5B2` | Zero Y speed. |
| `03:E5BB` | `20 E6` | `03` | `03:E620` | `03:E5B2` | Test terrain. |
| `03:E5C6` | `CA E5` | `03` | `03:E5CA` | `03:E5BF` | Positive Y speed. |
| `03:E5C8` | `20 E6` | `03` | `03:E620` | `03:E5BF` | Test terrain. |
| `03:E657` | `65 E6` | `03` | `03:E665` | `03:E642` | Clamp. |
| `03:E659` | `92 E6` | `03` | `03:E692` | `03:E642` | Gate. |
| `03:E65B` | `D0 E6` | `03` | `03:E6D0` | `03:E642` | Height latch. |
| `03:E65D` | `B3 E3` | `03` | `03:E3B3` | `03:E642` | Shared rise. |
| `03:E65F` | `F7 E3` | `03` | `03:E3F7` | `03:E642` | Shared hold. |
| `03:E661` | `0E E4` | `03` | `03:E40E` | `03:E642` | Shared traverse. |
| `03:E663` | `2B E4` | `03` | `03:E42B` | `03:E642` | Shared acceleration. |
| `80:FC06` | `86 FD` | `80` | `80:FD86` | `80:D225` | Type 3 ID $3C at $FB8E plus $78. |
| `03:B666` | `68 B6` | `03` | `03:B668` | `03:B662` | Parent parameter zero. |
| `03:B66D` | `73 B6` | `03` | `03:B673` | `03:B66A` | Parent setup. |
| `03:B66F` | `DD B7` | `03` | `03:B7DD` | `03:B66A` | Parent active table. |
| `03:B671` | `AF BF` | `03` | `03:BFAF` | `03:B66A` | Parent offset four. |
| `03:BC2F` | `33 BC` | `03` | `03:BC33` | `03:BC2C` | Spawn aligned shot. |
| `03:BC31` | `4E BC` | `03` | `03:BC4E` | `03:BC2C` | Wait. |
| `80:FB34` | `C2 E2 03` | encoded | `03:E2C2` | `80:FB33` | Projectile bridge operand. |
| `80:FD87` | `5D B6 03` | encoded | `03:B65D` | `80:FD86` | Parent bridge operand. |
| `03:C00C` | `1C DB 00` | encoded | `00:DB1C` | `03:C00B` | Projectile search. |
| `03:B78F` | `08 C0` | `03` | `03:C008` | `03:B78E` | Stationary. |
| `03:B9AA` | `08 C0` | `03` | `03:C008` | `03:B9A9` | Offset stationary. |
| `03:B9D5` | `08 C0` | `03` | `03:C008` | `03:B9D4` | Height tracking. |
| `03:BADC` | `08 C0` | `03` | `03:C008` | `03:BADB` | Stationary. |
| `03:BC47` | `08 C0` | `03` | `03:C008` | `03:BC46` | Player alignment. |
| `03:BCAF` | `08 C0` | `03` | `03:C008` | `03:BCAE` | Alternating arcs. |
| `03:BF89` | `08 C0` | `03` | `03:C008` | `03:BF88` | Random pair. |
| `03:C18A` | `08 C0` | `03` | `03:C008` | `03:C189` | Stationary. |
| `03:E369` | `42 E7` | `03` | `03:E742` | `03:E368` | Set contact bytes. |
| `03:E6F4` | `25 E7` | `03` | `03:E725` | `03:E6F3` | Sample height. |
| `03:E6FD` | `D0 C0` | `03` | `03:C0D0` | `03:E6FC` | Adjust facing. |
| `03:E64A` | `13 D8 00` | encoded | `00:D813` | `03:E649` | Bounds check. |
| `03:E653` | `67 DB 00` | encoded | `00:DB67` | `03:E652` | Shared release. |
| `03:B882` | `2A BC` | `03` | `03:BC2A` | `03:B7EB` | Aligned projectile. |
| `03:B884` | `59 BC` | `03` | `03:BC59` | `03:B7EB` | Alternating arcs. |
| `03:BC5E` | `64 BC` | `03` | `03:BC64` | `03:BC5B` | Set quota. |
| `03:BC60` | `7D BC` | `03` | `03:BC7D` | `03:BC5B` | Check status. |
| `03:BC62` | `C5 BC` | `03` | `03:BCC5` | `03:BC5B` | Delay. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Sweep the projectile records.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318
80:D15F  16   8   TCD               ; D steps from $1318 through $14D8 in $40-byte increments.
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169
80:D166   8   8   JSR $D1AA         ; The ordinary path saves previous position before dispatch.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A mode change can switch the next slot to the other sweep.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Test the activity sign in the alternate sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197
80:D188   8   8   BPL $80:D18F      ; Positive activity skips controller logic.
80:D18A   8   8   JSR $D1B4         ; Negative activity enters after the position copy.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Check display flags and continue.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197
80:D193   8   8   JSL $00D859       ; Only negative display flags invoke the display helper here.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Resume ordinary scanning when $1F26 clears.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Record the previous integer position.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save X and Y in the projectile record.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24
```

### 80:D1B4

Enter the projectile directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D1B4   8   8   SEP #$20
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear display bit seven.
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Twice $1F selects the word at $FA37 plus $3E.
```

### 80:FB33

Call the seven-way handler.

```asm
; Source    M   X   Instruction       Interpretation
80:FB33   8   8   JSL $03E2C2       ; The three-byte operand gives the bank $03 entry.
80:FB37   8   8   RTS               ; Return to the sweep.
```

### 00:DB1C

Search for a free projectile.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X       ; Both activity and routine must be zero.
00:DB24  16  16   BEQ $00:DAFF
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Stop after eight slots.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Exhaustion returns A8 nonzero with X16 equal to $1518.
00:DB35   8  16   RTL
```

### 00:DAFF

Return the free slot address.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z, retaining X16.
00:DB01   8  16   RTL
```

### 00:DB67

Clear four words and return.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Reset the leading activity and routine bytes.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C           ; Also clear the word at +$2C. Other payload can survive.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D813

Check the outer camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; Outside if X minus camera X plus $40 is at least $180 unsigned.
00:D822  16   8   BCS $00:D831
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Y uses $160 with the same bias.
00:D831  16   8   SEP #$20          ; Keep carry and return A8.
00:D833   8   8   RTL
```

### 03:C008

Construct a projectile with offsets supplied through scratch.

```asm
; Source    M   X   Instruction       Interpretation
03:C008   8   8   PHP
03:C009   8   8   SEP #$20
03:C00B   8   8   JSL $00DB1C
03:C00F   8   8   BNE $03:C041      ; On allocation failure skip all slot writes and restore status.
03:C011   8   8   INC $0000,X
03:C014   8   8   LDA #$1F
03:C016   8   8   STA $000A,X       ; Publish ID $1F in the $1318 pool.
03:C019   8   8   LDA $0000
03:C01C   8   8   STA $000B,X       ; Copy the unscaled parameter.
03:C01F   8   8   LDA $0006
03:C022   8   8   STA $0011,X
03:C025   8   8   REP #$20
03:C027  16   8   LDA $0002
03:C02A  16   8   BIT $10           ; BIT with A16 uses bit fourteen of the parent word at +$10.
03:C02C  16   8   BVC $03:C032
03:C02E  16   8   EOR #$FFFF        ; Negate the signed X displacement when that bit is set.
03:C031  16   8   INC A
03:C032  16   8   CLC
03:C033  16   8   ADC $05
03:C035  16   8   STA $0005,X
03:C038  16   8   LDA $08
03:C03A  16   8   CLC
03:C03B  16   8   ADC $0004
03:C03E  16   8   STA $0008,X       ; Y is parent Y plus the unmodified second displacement. Both coordinate stores target the integer words. Fractions +$04 and +$07 survive reuse of $1318.
03:C041  16   8   PLP               ; Restore incoming widths. The return flags do not expose allocator success.
```

### 03:C042

Return to a narrow caller.

```asm
; Source    M   X   Instruction       Interpretation
03:C042   8   8   RTS               ; The preceding PLP restored caller status.
```

### 03:E2C2

Use parameter offsets zero through twelve in steps of two.

```asm
; Source    M   X   Instruction       Interpretation
03:E2C2   8   8   LDX $0B           ; Load X directly from the parameter. There is no doubling or range check.
03:E2C4   8   8   JMP ($E2C7,X)     ; Seven bank $03 words dispatch the variants.
```

### 03:E2D5

Select the two-state stationary path.

```asm
; Source    M   X   Instruction       Interpretation
03:E2D5   8   8   LDX $01
03:E2D7   8   8   JMP ($E2DA,X)     ; Offset zero initializes and two checks the status byte.
```

### 03:E2DE

Wait without changing the shared count.

```asm
; Source    M   X   Instruction       Interpretation
03:E2DE   8   8   LDA $1F38
03:E2E1   8   8   BEQ $03:E2E4      ; Initialization requires a clear $1F38.
03:E2E3   8   8   RTL
```

### 03:E2E4

Start the stationary record and continue immediately.

```asm
; Source    M   X   Instruction       Interpretation
03:E2E4   8   8   LDA #$02
03:E2E6   8   8   STA $01
03:E2E8   8   8   INC $1F55         ; Increment $1F55 only after the gate opens.
03:E2EB   8   8   STZ $28
03:E2ED   8   8   LDA $7F8263
03:E2F1   8   8   STA $18
03:E2F3   8   8   LDA $11
03:E2F5   8   8   AND #$C0
03:E2F7   8   8   ORA $7F8363
03:E2FB   8   8   CLC
03:E2FC   8   8   ADC #$04          ; Combine the top two inherited bits with shared flags, then add four.
03:E2FE   8   8   STA $11
03:E300   8   8   LDA #$63
03:E302   8   8   STA $10
03:E304   8   8   LDA #$00
03:E306   8   8   STA $12
03:E308   8   8   REP #$20
03:E30A  16   8   LDA #$A664
03:E30D  16   8   STA $31           ; Store $A664 in the local auxiliary word.
03:E30F  16   8   SEP #$20
03:E311   8   8   LDA #$62
03:E313   8   8   STA $16
03:E315   8   8   LDA #$02
03:E317   8   8   JSL $08C690       ; Set $62 uses selector two.
03:E31B   8   8   JSL $08C9B8
```

### 03:E31F

Test the status sign before advancing.

```asm
; Source    M   X   Instruction       Interpretation
03:E31F   8   8   LDA $0F
03:E321   8   8   BPL $03:E32A      ; A negative byte decrements the count and releases the slot.
03:E323   8   8   DEC $1F55
03:E326   8   8   JML $00DB67
```

### 03:E32A

Continue the stationary path.

```asm
; Source    M   X   Instruction       Interpretation
03:E32A   8   8   JSL $08C673       ; Advance the sequence and tail-call display.
03:E32E   8   8   JML $00D859
```

### 03:E332

Run parameter two with a post-state cull.

```asm
; Source    M   X   Instruction       Interpretation
03:E332   8   8   LDX $01
03:E334   8   8   JSR ($E349,X)     ; The main offset selects one of seven subroutines.
03:E337   8   8   LDA $01
03:E339   8   8   BEQ $03:E348      ; Only zero skips the cull. A gated offset two can still be tested.
03:E33B   8   8   JSL $00D813
03:E33F   8   8   BCC $03:E348
03:E341   8   8   DEC $1F55         ; Outside the camera margins, decrement the count and release. At CP3 t1134 with the busy cursor, camera-relative Y=465 fails the unsigned window [-64,288) and balances the increment immediately.
03:E344   8   8   JSL $00DB67
03:E348   8   8   RTL
```

### 03:E357

Count this record before checking the gate.

```asm
; Source    M   X   Instruction       Interpretation
03:E357   8   8   INC $1F55
03:E35A   8   8   LDA #$02
03:E35C   8   8   STA $01           ; Write state two so waiting does not increment again.
03:E35E   8   8   LDA $1F38         ; Read after the player and before the arena. With $1F38=34, RTS reaches the outer bounds test using the original request coordinates.
03:E361   8   8   BEQ $03:E364      ; A clear gate continues into setup.
03:E363   8   8   RTS
```

### 03:E364

Aim at the center of a sixteen-pixel player X cell.

```asm
; Source    M   X   Instruction       Interpretation
03:E364   8   8   LDA #$04
03:E366   8   8   STA $01
03:E368   8   8   JSR $E742
03:E36B   8   8   LDA #$00
03:E36D   8   8   STA $12
03:E36F   8   8   REP #$20
03:E371  16   8   LDA $09DD
03:E374  16   8   AND #$FFF0        ; Clear the low nibble then add eight.
03:E377  16   8   CLC
03:E378  16   8   ADC #$0008
03:E37B  16   8   STA $05
03:E37D  16   8   LDA $1E60
03:E380  16   8   CLC
03:E381  16   8   ADC #$00C0
03:E384  16   8   STA $08           ; Start at camera Y plus $C0. The successful CP3 lure preserves Y fraction 128. The fall-through move subtracts 832, ending at 1469+64/256.
03:E386  16   8   STZ $1A
03:E388  16   8   LDA #$0340
03:E38B  16   8   STA $1C           ; Vertical step $0340 initially moves upwards.
03:E38D  16   8   LDA #$A664
03:E390  16   8   STA $31
03:E392  16   8   LDA #$E131
03:E395  16   8   STA $20
03:E397  16   8   SEP #$20
03:E399   8   8   LDA #$60
03:E39B   8   8   STA $37           ; The two counters begin at $60 and $10.
03:E39D   8   8   LDA #$10
03:E39F   8   8   STA $38
03:E3A1   8   8   LDA #$62
03:E3A3   8   8   STA $16
03:E3A5   8   8   LDA #$01
03:E3A7   8   8   JSL $08C690
03:E3AB   8   8   JSL $08C9B8       ; Fall through the brief state four into motion.
```

### 03:E3AF

Rise and seek bit three after a delay.

```asm
; Source    M   X   Instruction       Interpretation
03:E3AF   8   8   LDA #$06
03:E3B1   8   8   STA $01           ; State six begins movement immediately.
03:E3B3   8   8   JSL $00D9AF
03:E3B7   8   8   DEC $37
03:E3B9   8   8   DEC $38
03:E3BB   8   8   BPL $03:E3EA      ; From $10, the first negative value occurs on decrement seventeen.
03:E3BD   8   8   INC $38           ; Restore zero so a failed mask test retries every subsequent visit.
03:E3BF   8   8   JSL $08CD5E       ; The submerged child starts rising after t837, skips 16 tests, first probes the ceiling on 854 and hits on 889.
03:E3C3   8   8   LDA $2B
03:E3C5   8   8   AND #$08
03:E3C7   8   8   BEQ $03:E3EA      ; Bit three starts the turn.
03:E3C9   8   8   REP #$30
03:E3CB  16  16   STZ $1C
03:E3CD  16  16   LDX #$0340
03:E3D0  16  16   LDA $1E5D
03:E3D3  16  16   CLC
03:E3D4  16  16   ADC #$0080
03:E3D7  16  16   CMP $05
03:E3D9  16  16   BPL $03:E3DE      ; Use the sign of camera X plus $80 minus X to choose $0340 or $FCC0.
03:E3DB  16  16   LDX #$FCC0
03:E3DE  16  16   STX $1A
03:E3E0  16  16   SEP #$30
03:E3E2   8   8   LDA #$0A
03:E3E4   8   8   STA $38           ; Set delay ten, then enter state eight.
03:E3E6   8   8   LDA #$08
03:E3E8   8   8   STA $01
03:E3EA   8   8   JSL $08D752       ; Run contact, sequence and display before returning.
03:E3EE   8   8   JSL $08C673
03:E3F2   8   8   JSL $00D859
03:E3F6   8   8   RTS
```

### 03:E3F7

Hold position while both counters run.

```asm
; Source    M   X   Instruction       Interpretation
03:E3F7   8   8   DEC $37
03:E3F9   8   8   DEC $38
03:E3FB   8   8   BPL $03:E401      ; The eleventh decrement from ten schedules state ten.
03:E3FD   8   8   LDA #$0A          ; Observed t900, after 11 visits. +$37 is now 33 and +$38 reads $FF.
03:E3FF   8   8   STA $01
03:E401   8   8   JSL $08D752       ; Contact and display continue during the hold.
03:E405   8   8   JSL $08C673
03:E409   8   8   JSL $00D859
03:E40D   8   8   RTS
```

### 03:E40E

Move horizontally until the long timer reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
03:E40E   8   8   JSL $00D9AF
03:E412   8   8   DEC $37
03:E414   8   8   BNE $03:E41E      ; Test after decrement. A starting zero wraps.
03:E416   8   8   LDA #$40          ; Observed t933 after the last horizontal step, at X=3970+192/256.
03:E418   8   8   STA $1E           ; Set the vertical decrement to $40 for state twelve.
03:E41A   8   8   LDA #$0C
03:E41C   8   8   STA $01
03:E41E   8   8   JSL $08D752
03:E422   8   8   JSL $08C673
03:E426   8   8   JSL $00D859
03:E42A   8   8   RTS
```

### 03:E42B

Continue with the accelerating step.

```asm
; Source    M   X   Instruction       Interpretation
03:E42B   8   8   JSL $00D98D       ; This final phase updates motion and contact without the earlier sequence call.
03:E42F   8   8   JSL $08D752
03:E433   8   8   JSL $00D859
03:E437   8   8   RTS
```

### 03:E438

Dispatch parameter four.

```asm
; Source    M   X   Instruction       Interpretation
03:E438   8   8   LDX $01
03:E43A   8   8   JSR ($E459,X)
03:E43D   8   8   LDA $01
03:E43F   8   8   BEQ $03:E458
03:E441   8   8   LDA $01
03:E443   8   8   CMP #$02          ; Zero and two skip bounds and display.
03:E445   8   8   BEQ $03:E458
03:E447   8   8   JSL $00D813
03:E44B   8   8   BCC $03:E454
03:E44D   8   8   DEC $1F55         ; When outside, lower the shared count before resetting.
03:E450   8   8   JML $00DB67
```

### 03:E454

Display parameter four.

```asm
; Source    M   X   Instruction       Interpretation
03:E454   8   8   JML $00D859       ; Inside the margins, transfer to the display helper.
```

### 03:E458

Return during deferred setup.

```asm
; Source    M   X   Instruction       Interpretation
03:E458   8   8   RTL               ; No display on this exit.
```

### 03:E467

Dispatch parameter six.

```asm
; Source    M   X   Instruction       Interpretation
03:E467   8   8   LDX $01
03:E469   8   8   JSR ($E488,X)     ; Its second table word differs from parameter four.
03:E46C   8   8   LDA $01
03:E46E   8   8   BEQ $03:E487
03:E470   8   8   LDA $01
03:E472   8   8   CMP #$02
03:E474   8   8   BEQ $03:E487      ; The waiting state skips bounds checks here too.
03:E476   8   8   JSL $00D813
03:E47A   8   8   BCC $03:E483
03:E47C   8   8   DEC $1F55         ; Outside the margins, decrement then release.
03:E47F   8   8   JML $00DB67
```

### 03:E483

Display parameter six.

```asm
; Source    M   X   Instruction       Interpretation
03:E483   8   8   JML $00D859       ; Inside the margins, use the common display path.
```

### 03:E487

Return from a waiting state.

```asm
; Source    M   X   Instruction       Interpretation
03:E487   8   8   RTL               ; No display on this exit.
```

### 03:E496

Register parameter four or six.

```asm
; Source    M   X   Instruction       Interpretation
03:E496   8   8   INC $1F55         ; Increment the count then return, deferring even a clear gate to a later visit.
03:E499   8   8   LDA #$02
03:E49B   8   8   STA $01
03:E49D   8   8   RTS
```

### 03:E49E

Select the parameter-six setup byte.

```asm
; Source    M   X   Instruction       Interpretation
03:E49E   8   8   LDA #$06          ; Use six for +$12.
03:E4A0   8   8   BRA $03:E4A4
```

### 03:E4A2

Select the parameter-four setup byte and check the gate.

```asm
; Source    M   X   Instruction       Interpretation
03:E4A2   8   8   LDA #$00          ; Use zero for +$12.
03:E4A4   8   8   STA $12           ; Parameter six joins at the store.
03:E4A6   8   8   LDA $1F38
03:E4A9   8   8   BEQ $03:E4AC      ; Wait while $1F38 is nonzero.
03:E4AB   8   8   RTS
```

### 03:E4AC

Set up the shared arc and continue to its first step.

```asm
; Source    M   X   Instruction       Interpretation
03:E4AC   8   8   LDA #$04
03:E4AE   8   8   STA $01
03:E4B0   8   8   JSR $E742
03:E4B3   8   8   REP #$20
03:E4B5  16   8   LDA #$FD80
03:E4B8  16   8   BIT $10           ; With A16 the V bit comes from bit six of +$11.
03:E4BA  16   8   BVC $03:E4BF
03:E4BC  16   8   LDA #$0280
03:E4BF  16   8   STA $1A           ; Initial horizontal motion is $FD80 or $0280.
03:E4C1  16   8   LDA #$0500
03:E4C4  16   8   STA $1C           ; Begin with $0500 vertical velocity and a $40 decrement.
03:E4C6  16   8   LDA #$A664
03:E4C9  16   8   STA $31
03:E4CB  16   8   LDA #$E131
03:E4CE  16   8   STA $20
03:E4D0  16   8   SEP #$20
03:E4D2   8   8   LDA #$40
03:E4D4   8   8   STA $1E
03:E4D6   8   8   LDA #$60
03:E4D8   8   8   STA $37           ; The first counter is $60 and the second is $14.
03:E4DA   8   8   LDA #$14
03:E4DC   8   8   STA $38
03:E4DE   8   8   LDA #$62
03:E4E0   8   8   STA $16
03:E4E2   8   8   LDA #$01
03:E4E4   8   8   JSL $08C690
03:E4E8   8   8   JSL $08C9B8
```

### 03:E4EC

Advance the upward arc.

```asm
; Source    M   X   Instruction       Interpretation
03:E4EC   8   8   DEC $37
03:E4EE   8   8   JSL $00D98D
03:E4F2   8   8   REP #$20
03:E4F4  16   8   LDA $1C
03:E4F6  16   8   SEP #$20
03:E4F8   8   8   BPL $03:E4FE      ; Negative vertical velocity selects six. From $0500 this first occurs on the twenty-first $40 decrement.
03:E4FA   8   8   LDA #$06
03:E4FC   8   8   STA $01
03:E4FE   8   8   JSL $08CD5E
03:E502   8   8   LDA $2B
03:E504   8   8   AND #$03
03:E506   8   8   BEQ $03:E50C      ; Either of the two low terrain bits overrides that selection with state eight.
03:E508   8   8   LDA #$08
03:E50A   8   8   STA $01
03:E50C   8   8   JSL $08D752
03:E510   8   8   JSL $08C673
03:E514   8   8   RTS
```

### 03:E515

Continue the arc back toward the lower threshold.

```asm
; Source    M   X   Instruction       Interpretation
03:E515   8   8   DEC $37
03:E517   8   8   JSL $00D98D
03:E51B   8   8   REP #$21
03:E51D  16   8   LDA $1E60
03:E520  16   8   ADC #$00B8
03:E523  16   8   CMP $08
03:E525  16   8   BPL $03:E532      ; If the sign of camera Y plus $B8 minus Y is negative, reset vertical motion and return to state four.
03:E527  16   8   LDA #$0500
03:E52A  16   8   STA $1C
03:E52C  16   8   SEP #$20
03:E52E   8   8   LDA #$04
03:E530   8   8   STA $01
03:E532   8   8   SEP #$20
03:E534   8   8   JSL $08CD5E
03:E538   8   8   LDA $2B
03:E53A   8   8   AND #$03
03:E53C   8   8   BEQ $03:E542      ; A nonzero low pair takes priority again.
03:E53E   8   8   LDA #$08
03:E540   8   8   STA $01
03:E542   8   8   JSL $08D752
03:E546   8   8   JSL $08C673
03:E54A   8   8   RTS
```

### 03:E54B

Hold for twenty state visits.

```asm
; Source    M   X   Instruction       Interpretation
03:E54B   8   8   DEC $37
03:E54D   8   8   DEC $38
03:E54F   8   8   BNE $03:E566      ; At zero, set state ten and vertical speed $0340.
03:E551   8   8   LDA #$0A
03:E553   8   8   STA $01
03:E555   8   8   REP #$20
03:E557  16   8   LDA #$0340
03:E55A  16   8   STA $1C
03:E55C  16   8   LDA $1A
03:E55E  16   8   EOR #$FFFF
03:E561  16   8   INC A
03:E562  16   8   STA $1A           ; Negate the full horizontal word, but there is no motion call during this state.
03:E564  16   8   SEP #$20
03:E566   8   8   JSL $08D752
03:E56A   8   8   JSL $08C673
03:E56E   8   8   RTS
```

### 03:E56F

Run a vertical-only step until timeout or terrain bit three.

```asm
; Source    M   X   Instruction       Interpretation
03:E56F   8   8   DEC $37
03:E571   8   8   BEQ $03:E581      ; If the long counter reaches zero, skip movement.
03:E573   8   8   JSL $00DA02
03:E577   8   8   JSL $08CD5E
03:E57B   8   8   LDA $2B
03:E57D   8   8   AND #$08
03:E57F   8   8   BEQ $03:E589      ; Either exit condition selects twelve and zeros both vertical speed bytes.
03:E581   8   8   LDA #$0C
03:E583   8   8   STA $01
03:E585   8   8   STZ $1C
03:E587   8   8   STZ $1D
03:E589   8   8   JSL $08D752
03:E58D   8   8   JSL $08C673
03:E591   8   8   RTS
```

### 03:E592

Resume the accelerating step with a separate lower bound.

```asm
; Source    M   X   Instruction       Interpretation
03:E592   8   8   JSL $00D98D
03:E596   8   8   REP #$21
03:E598  16   8   LDA $1E60
03:E59B  16   8   ADC #$00F0
03:E59E  16   8   CMP $08
03:E5A0  16   8   SEP #$20
03:E5A2   8   8   BPL $03:E5AB      ; Negative camera Y plus $F0 minus Y takes the release path.
03:E5A4   8   8   DEC $1F55
03:E5A7   8   8   JSL $00DB67
03:E5AB   8   8   JSL $08D752       ; The contact call still runs after the local clear. The wrapper then sees zero main state.
03:E5AF   8   8   RTS
```

### 03:E5B0

Dispatch parameter eight.

```asm
; Source    M   X   Instruction       Interpretation
03:E5B0   8   8   LDX $01
03:E5B2   8   8   JSR ($E5B9,X)
03:E5B5   8   8   JML $00D859       ; This path always transfers to display after its subroutine, even after a local clear.
```

### 03:E5BD

Dispatch parameter ten.

```asm
; Source    M   X   Instruction       Interpretation
03:E5BD   8   8   LDX $01
03:E5BF   8   8   JSR ($E5C6,X)     ; Different startup velocity, same live code as parameter eight.
03:E5C2   8   8   JML $00D859
```

### 03:E5CA

Initialize parameter ten.

```asm
; Source    M   X   Instruction       Interpretation
03:E5CA   8   8   REP #$20
03:E5CC  16   8   LDA #$0280        ; Vertical speed $0280.
03:E5CF  16   8   BRA $03:E5D6
```

### 03:E5D1

Initialize parameter eight.

```asm
; Source    M   X   Instruction       Interpretation
03:E5D1   8   8   REP #$20
03:E5D3  16   8   LDA #$0000        ; Vertical speed zero.
```

### 03:E5D6

Configure the two ungated variants.

```asm
; Source    M   X   Instruction       Interpretation
03:E5D6  16   8   STA $1C
03:E5D8  16   8   SEP #$20
03:E5DA   8   8   LDA #$02
03:E5DC   8   8   STA $01           ; Start state two without incrementing $1F55.
03:E5DE   8   8   LDA $7F8262
03:E5E2   8   8   STA $18
03:E5E4   8   8   LDA $11
03:E5E6   8   8   AND #$C0
03:E5E8   8   8   ORA $7F8362
03:E5EC   8   8   CLC
03:E5ED   8   8   ADC #$04
03:E5EF   8   8   STA $11
03:E5F1   8   8   LDA #$62
03:E5F3   8   8   STA $10
03:E5F5   8   8   LDA #$02
03:E5F7   8   8   STA $26
03:E5F9   8   8   STA $27
03:E5FB   8   8   STZ $28
03:E5FD   8   8   REP #$20
03:E5FF  16   8   LDA #$FC00
03:E602  16   8   BIT $10
03:E604  16   8   BVC $03:E609      ; Direction selects minus or plus $0400.
03:E606  16   8   LDA #$0400
03:E609  16   8   STA $1A
03:E60B  16   8   LDA #$E13B
03:E60E  16   8   STA $20           ; These variants install the distinct $E13B descriptor.
03:E610  16   8   SEP #$20
03:E612   8   8   LDA #$61
03:E614   8   8   STA $16
03:E616   8   8   LDX $1F56
03:E619   8   8   LDA $E145,X       ; Sequence comes from the data bank at $E145 plus the byte in $1F56.
03:E61C   8   8   JSL $08C690
```

### 03:E620

Integrate and test the low terrain nibble.

```asm
; Source    M   X   Instruction       Interpretation
03:E620   8   8   JSL $00D9AF
03:E624   8   8   JSL $08CD5E
03:E628   8   8   LDA $2B
03:E62A   8   8   AND #$0F
03:E62C   8   8   BEQ $03:E637      ; A nonzero result requests an effect then releases immediately. There is no local count decrement.
03:E62E   8   8   JSL $08E0F0
03:E632   8   8   JSL $00DB67
03:E636   8   8   RTS
```

### 03:E637

Continue while the mask is clear.

```asm
; Source    M   X   Instruction       Interpretation
03:E637   8   8   JSL $08D752       ; Run contact and sequence before returning to the display wrapper.
03:E63B   8   8   JSL $08C673
03:E63F   8   8   RTS
```

### 03:E640

Dispatch parameter twelve and cull after the subroutine.

```asm
; Source    M   X   Instruction       Interpretation
03:E640   8   8   LDX $01
03:E642   8   8   JSR ($E657,X)
03:E645   8   8   LDA $01
03:E647   8   8   BEQ $03:E656      ; Only main state zero skips culling.
03:E649   8   8   JSL $00D813
03:E64D   8   8   BCC $03:E656
03:E64F   8   8   DEC $1F55         ; On outside carry decrement the count before releasing. Observed t979. The freed record still contains X and Y fractions 64 and 128.
03:E652   8   8   JML $00DB67
```

### 03:E656

Finish the parameter-twelve wrapper.

```asm
; Source    M   X   Instruction       Interpretation
03:E656   8   8   RTL               ; The state routine owns its display call.
```

### 03:E665

Clamp the starting X and register before the gate.

```asm
; Source    M   X   Instruction       Interpretation
03:E665   8   8   INC $1F55
03:E668   8   8   REP #$21
03:E66A  16   8   LDA $1E60
03:E66D  16   8   ADC #$00C0
03:E670  16   8   STA $08           ; Start at camera Y plus $C0.
03:E672  16   8   LDA $1E5D
03:E675  16   8   CLC
03:E676  16   8   ADC #$0020
03:E679  16   8   CMP $05
03:E67B  16   8   BMI $03:E67F      ; Apply the lower bound of camera X plus $20 using the subtraction sign.
03:E67D  16   8   STA $05
03:E67F  16   8   LDA $1E5D
03:E682  16   8   CLC
03:E683  16   8   ADC #$00E0
03:E686  16   8   CMP $05
03:E688  16   8   BPL $03:E68C      ; Then apply camera X plus $E0 as the upper bound.
03:E68A  16   8   STA $05
03:E68C  16   8   SEP #$20
03:E68E   8   8   LDA #$02
03:E690   8   8   STA $01
03:E692   8   8   LDA $1F38
03:E695   8   8   BEQ $03:E698      ; The gate can hold state two. Unlike $1F/02 the child already has safe camera-relative integer coordinates at this test.
03:E697   8   8   RTS
```

### 03:E698

Initialize the surface-following variant.

```asm
; Source    M   X   Instruction       Interpretation
03:E698   8   8   LDA #$04
03:E69A   8   8   STA $01
03:E69C   8   8   JSR $E742
03:E69F   8   8   LDA #$00
03:E6A1   8   8   STA $12
03:E6A3   8   8   STZ $39           ; Clear the latch before a possible horizontal start.
03:E6A5   8   8   REP #$20
03:E6A7  16   8   STZ $1A
03:E6A9  16   8   LDA #$0340
03:E6AC  16   8   STA $1C           ; Vertical word starts at $0340.
03:E6AE  16   8   LDA #$A664
03:E6B1  16   8   STA $31
03:E6B3  16   8   LDA #$E131
03:E6B6  16   8   STA $20
03:E6B8  16   8   SEP #$20
03:E6BA   8   8   LDA #$60
03:E6BC   8   8   STA $37           ; The later shared states receive $60 and $10 counters.
03:E6BE   8   8   LDA #$10
03:E6C0   8   8   STA $38
03:E6C2   8   8   LDA #$62
03:E6C4   8   8   STA $16
03:E6C6   8   8   LDA #$01
03:E6C8   8   8   JSL $08C690
03:E6CC   8   8   JSL $08C9B8
```

### 03:E6D0

Move, sample and transfer on either low terrain bit.

```asm
; Source    M   X   Instruction       Interpretation
03:E6D0   8   8   JSL $00D9AF       ; D=$1318, DBR=$06, M8/X8. $00:D9AF adds signed +$1A to X and subtracts +$1C from Y including fractions.
03:E6D4   8   8   JSL $08CD5E
03:E6D8   8   8   LDA $2B
03:E6DA   8   8   AND #$03
03:E6DC   8   8   BEQ $03:E6EF      ; A clear pair enters the height lookup instead.
03:E6DE   8   8   LDA #$06          ; At t837 the left wall preempts the normal sample. Y stays at the moved 1469+64/256.
03:E6E0   8   8   STA $01           ; Select the common rising path for next update, zero X velocity and restore $0340 vertically.
03:E6E2   8   8   REP #$20
03:E6E4  16   8   STZ $1A
03:E6E6  16   8   LDA #$0340
03:E6E9  16   8   STA $1C
03:E6EB  16   8   SEP #$20
03:E6ED   8   8   BRA $03:E718
```

### 03:E6EF

Acquire and follow a byte-sized height.

```asm
; Source    M   X   Instruction       Interpretation
03:E6EF   8   8   LDX $05           ; Only the low integer X and Y bytes are passed.
03:E6F1   8   8   LDY $08
03:E6F3   8   8   JSR $E725
03:E6F6   8   8   LDA $39
03:E6F8   8   8   BNE $03:E713      ; A latched record skips the carry test.
03:E6FA   8   8   BCC $03:E718      ; Before latching, require sampled byte greater than or equal to Y low.
03:E6FC   8   8   JSR $C0D0         ; At t787, X=4024 and player X=3867 select left. Equality also selects left. The callee restores P.
03:E6FF   8   8   REP #$20
03:E701  16   8   LDA #$FCC0
03:E704  16   8   STA $1A           ; Set horizontal speed to $FCC0 or $0340 from the adjusted direction.
03:E706  16   8   BIT $10
03:E708  16   8   BVC $03:E70F
03:E70A  16   8   LDA #$0340
03:E70D  16   8   STA $1A
03:E70F  16   8   SEP #$20
03:E711   8   8   INC $39
03:E713   8   8   LDA $0002
03:E716   8   8   STA $08           ; Replace only the low integer Y byte. Neither counter decrements during this phase. The live +$1C remains $0340. +$07 reads 192, 128, 64, 0 on the first four passes.
03:E718   8   8   JSL $08D752
03:E71C   8   8   JSL $08C673
03:E720   8   8   JSL $00D859
03:E724   8   8   RTS
```

### 03:E725

Compute a wrapped 128-entry height index.

```asm
; Source    M   X   Instruction       Interpretation
03:E725   8   8   STY $0000
03:E728   8   8   TXA
03:E729   8   8   LSR A
03:E72A   8   8   CLC
03:E72B   8   8   ADC $1F57         ; Add $1F57 to X low shifted right once, then mask with $7F.
03:E72E   8   8   AND #$7F
03:E730   8   8   TAX
03:E731   8   8   CLC
03:E732   8   8   LDA $6B00,X       ; Read a byte at absolute $6B00 plus index. Read before the arena advances the ring. For X=4024 and cursor 114 the masked index is 78.
03:E735   8   8   ADC #$00
03:E737   8   8   CLC
03:E738   8   8   ADC #$C0          ; Bias by $C0 modulo 256.
03:E73A   8   8   STA $0002
03:E73D   8   8   SEC
03:E73E   8   8   SBC $0000         ; Carry reports a sample at least as large as the saved Y byte.
03:E741   8   8   RTS
```

### 03:C0D0

Adjust the direction for first latch.

```asm
; Source    M   X   Instruction       Interpretation
03:C0D0   8   8   PHP
03:C0D1   8   8   SEP #$30
03:C0D3   8   8   JSL $08F625
03:C0D7   8   8   BCS $03:C0DF      ; Carry clear toggles bit six of +$11.
03:C0D9   8   8   LDA $11
03:C0DB   8   8   EOR #$40
03:C0DD   8   8   STA $11
03:C0DF   8   8   PLP
```

### 03:E742

Configure common contact fields for offsets two, four, six and twelve.

```asm
; Source    M   X   Instruction       Interpretation
03:E742   8   8   LDA $7F8263
03:E746   8   8   STA $18
03:E748   8   8   LDA $11
03:E74A   8   8   AND #$C0
03:E74C   8   8   ORA $7F8363
03:E750   8   8   CLC
03:E751   8   8   ADC #$02          ; Retain the two inherited high bits, combine with $7F8363 and add two.
03:E753   8   8   STA $11
03:E755   8   8   LDA #$63
03:E757   8   8   STA $10
03:E759   8   8   LDA #$02
03:E75B   8   8   STA $26           ; Set +$26 and +$27 to two while clearing +$28.
03:E75D   8   8   STA $27
03:E75F   8   8   STZ $28
03:E761   8   8   LDA #$4D
03:E763   8   8   JSL $00851E       ; Submit the control request once per setup.
03:E767   8   8   RTS
```

### 00:D98D

Adjust the vertical speed before integration.

```asm
; Source    M   X   Instruction       Interpretation
00:D98D   8   8   PHP
00:D98E   8   8   REP #$20
00:D990  16   8   SEC
00:D991  16   8   LDA $1E
00:D993  16   8   AND #$00FF
00:D996  16   8   SBC $1C
00:D998  16   8   EOR #$FFFF
00:D99B  16   8   INC A
00:D99C  16   8   STA $1C           ; Negation after subtraction yields the old vertical speed minus the unsigned byte at +$1E.
00:D99E  16   8   BRA $00:D9B0
```

### 08:CD5E

Enter the terrain sampler.

```asm
; Source    M   X   Instruction       Interpretation
08:CD5E   8   8   PHP
08:CD5F   8   8   PHD
08:CD60   8   8   REP #$30
08:CD62  16  16   LDA $20
08:CD64  16  16   BEQ $08:CD7B      ; Descriptor zero skips processing.
08:CD66  16  16   TDC
08:CD67  16  16   TAX
08:CD68  16  16   LDA #$0000
08:CD6B  16  16   TCD
08:CD6C  16  16   STZ $14
08:CD6E  16  16   LDA $2B,X
08:CD70  16  16   AND #$FF00        ; Clear the low byte at +$2B before the two tests.
08:CD73  16  16   STA $2B,X
08:CD75  16  16   JSR $CE4C
08:CD78  16  16   JSR $CD8D
08:CD7B  16  16   PLD
08:CD7C  16  16   PLP
```

### 08:D752

Enter the contact check.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Zero +$27 bypasses the target check.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8        ; One branch selects the player at $09D8.
08:D76E   8  16   JSL $08D865
08:D772   8  16   BCC $08:D795
08:D774   8  16   JMP $D963
```

### 03:B77C

Request parameter zero on contact.

```asm
; Source    M   X   Instruction       Interpretation
03:B77C   8   8   STZ $0000         ; Clear the parameter and both displacements.
03:B77F   8   8   REP #$20
03:B781  16   8   STZ $0002
03:B784  16   8   STZ $0004
03:B787  16   8   SEP #$20
03:B789   8   8   LDA $11
03:B78B   8   8   STA $0006
03:B78E   8   8   JSR $C008         ; Pass the parent's attribute byte to the creator.
```

### 03:B994

Offset a parameter-zero request.

```asm
; Source    M   X   Instruction       Interpretation
03:B994   8   8   STZ $0000
03:B997   8   8   REP #$20
03:B999  16   8   LDA #$FFF0
03:B99C  16   8   STA $0002         ; Supply $FFF0 as the X displacement before direction correction.
03:B99F  16   8   STZ $0004
03:B9A2  16   8   SEP #$20
03:B9A4   8   8   LDA $11
03:B9A6   8   8   STA $0006
03:B9A9   8   8   JSR $C008
```

### 03:B9C0

Request surface tracking.

```asm
; Source    M   X   Instruction       Interpretation
03:B9C0   8   8   LDA #$0C
03:B9C2   8   8   STA $0000         ; Parameter twelve with both offsets zero.
03:B9C5   8   8   REP #$20
03:B9C7  16   8   STZ $0002
03:B9CA  16   8   STZ $0004
03:B9CD  16   8   SEP #$20
03:B9CF   8   8   LDA $11
03:B9D1   8   8   STA $0006
03:B9D4   8   8   JSR $C008
```

### 03:BAC9

Issue another parameter-zero request.

```asm
; Source    M   X   Instruction       Interpretation
03:BAC9   8   8   STZ $0000
03:BACC   8   8   REP #$20
03:BACE  16   8   STZ $0002
03:BAD1  16   8   STZ $0004
03:BAD4  16   8   SEP #$20
03:BAD6   8   8   LDA $11
03:BAD8   8   8   STA $0006         ; Set scratch attributes immediately before calling.
03:BADB   8   8   JSR $C008
```

### 03:BC33

Request the player-aligned variant.

```asm
; Source    M   X   Instruction       Interpretation
03:BC33   8   8   LDA #$02
03:BC35   8   8   STA $03
03:BC37   8   8   LDA #$02
03:BC39   8   8   STA $0000         ; Parameter two. This fragment clears both displacement words but leaves scratch $0006 alone.
03:BC3C   8   8   REP #$20
03:BC3E  16   8   STZ $0002
03:BC41  16   8   STZ $0004
03:BC44  16   8   SEP #$20
03:BC46   8   8   JSR $C008
```

### 03:BC6E

Alternate parameter four and six by local parity.

```asm
; Source    M   X   Instruction       Interpretation
03:BC6E   8   8   JSL $08CB42
03:BC72   8   8   AND #$03
03:BC74   8   8   CLC
03:BC75   8   8   ADC #$02
03:BC77   8   8   AND #$FE
03:BC79   8   8   STA $34           ; Select a quota of two or four.
03:BC7B   8   8   STZ $3A
03:BC7D   8   8   JSR $C0D0
03:BC80   8   8   BIT $0F
03:BC82   8   8   BVC $03:BCC1      ; Require bit six of the status byte.
03:BC84   8   8   LDA $3A
03:BC86   8   8   AND #$01
03:BC88   8   8   ASL A
03:BC89   8   8   CLC
03:BC8A   8   8   ADC #$04
03:BC8C   8   8   STA $0000         ; Twice the low bit plus four.
03:BC8F   8   8   REP #$20
03:BC91  16   8   STZ $0002
03:BC94  16   8   LDA $3A
03:BC96  16   8   AND #$0001
03:BC99  16   8   BEQ $03:BCA1
03:BC9B  16   8   LDA #$FFF0
03:BC9E  16   8   STA $0002         ; Odd requests start with $FFF0 X displacement.
03:BCA1  16   8   LDA #$FFFA
03:BCA4  16   8   STZ $0004         ; STZ writes zero to the Y displacement despite the previous load of $FFFA.
03:BCA7  16   8   SEP #$20
03:BCA9   8   8   LDA $11
03:BCAB   8   8   STA $0006
03:BCAE   8   8   JSR $C008         ; The common creator handles direction.
03:BCB1   8   8   INC $3A           ; Increment even if no slot was obtained. Reaching the quota loads $3C.
03:BCB3   8   8   LDA $3A
03:BCB5   8   8   CMP $34
03:BCB7   8   8   BNE $03:BCC1
03:BCB9   8   8   LDA #$3C
03:BCBB   8   8   STA $34
03:BCBD   8   8   LDA #$04
03:BCBF   8   8   STA $03
03:BCC1   8   8   JSR $C1C7
03:BCC4   8   8   RTS
```

### 03:BF69

Choose parameter eight or ten from a random bit.

```asm
; Source    M   X   Instruction       Interpretation
03:BF69   8   8   REP #$21          ; Clear carry before the status-preserving random call.
03:BF6B  16   8   JSL $08CB42
03:BF6F  16   8   AND #$0002
03:BF72  16   8   ADC #$0008        ; Add eight to zero or two.
03:BF75  16   8   STA $0000
03:BF78  16   8   LDA #$FFE0
03:BF7B  16   8   STA $0002         ; Use a signed displacement of minus thirty-two before mirroring.
03:BF7E  16   8   STZ $0004
03:BF81  16   8   SEP #$20
03:BF83   8   8   LDA $11
03:BF85   8   8   STA $0006
03:BF88   8   8   JSR $C008
```

### 03:C177

Request a stationary record at the caller's position.

```asm
; Source    M   X   Instruction       Interpretation
03:C177   8   8   STZ $0000
03:C17A   8   8   REP #$20
03:C17C  16   8   STZ $0002
03:C17F  16   8   STZ $0004
03:C182  16   8   SEP #$20
03:C184   8   8   LDA $11
03:C186   8   8   STA $0006
03:C189   8   8   JSR $C008         ; Same helper and pool as the other seven sites.
03:C18C   8   8   RTS
```

### 08:CB42

Preserve entry carry across the selector draw.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42  16   8   PHP               ; Save the flags cleared by the caller.
08:CB43  16   8   REP #$20
08:CB45  16   8   LDA $09D6
08:CB48  16   8   ASL A
08:CB49  16   8   CLC
08:CB4A  16   8   ADC $09D6
08:CB4D  16   8   XBA
08:CB4E  16   8   SEP #$20
08:CB50   8   8   STA $09D7
08:CB53   8   8   CLC
08:CB54   8   8   ADC $09D6
08:CB57   8   8   STA $09D6
08:CB5A   8   8   PLP               ; Restore incoming carry before the caller's ADC.
```

### 80:D221

Dispatch the distinct type 3 parent.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Wheel Gator ID $3C uses $80FC06.
```

### 80:FD86

Enter the parent.

```asm
; Source    M   X   Instruction       Interpretation
80:FD86   8   8   JSL $03B65D       ; Type 3 ID $3C has its own long entry at $03B65D.
80:FD8A   8   8   RTS
```

### 03:B65D

Dispatch the parent parameter.

```asm
; Source    M   X   Instruction       Interpretation
03:B65D   8   8   LDA $0B
03:B65F   8   8   AND #$7F
03:B661   8   8   TAX
03:B662   8   8   JSR ($B666,X)     ; Both stage records use parameter zero.
03:B665   8   8   RTL
```

### 03:B668

Dispatch the parent lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
03:B668   8   8   LDX $01
03:B66A   8   8   JMP ($B66D,X)     ; Offset two selects the active table.
```

### 03:B7DD

Choose a parent behavior.

```asm
; Source    M   X   Instruction       Interpretation
03:B7DD   8   8   JSL $08E2E5
03:B7E1   8   8   LDA $11
03:B7E3   8   8   AND #$F1
03:B7E5   8   8   ORA $36
03:B7E7   8   8   STA $11
03:B7E9   8   8   LDX $02
03:B7EB   8   8   JSR ($B87A,X)     ; Offset eight reaches the aligned request and ten reaches the alternating arcs.
```

### 03:BC2A

Select the aligned shot or wait.

```asm
; Source    M   X   Instruction       Interpretation
03:BC2A   8   8   LDX $03
03:BC2C   8   8   JMP ($BC2F,X)     ; At zero call the constructor with parameter two.
```

### 03:BC59

Select the alternating burst phase.

```asm
; Source    M   X   Instruction       Interpretation
03:BC59   8   8   LDX $03
03:BC5B   8   8   JMP ($BC5E,X)     ; Offset two rejoins at the status check, preserving the attempt count.
```

### 03:BC64

Start the alternating phase.

```asm
; Source    M   X   Instruction       Interpretation
03:BC64   8   8   LDA #$02
03:BC66   8   8   STA $03           ; The later calls will skip quota setup.
03:BC68   8   8   LDA #$00
03:BC6A   8   8   JSL $08C690
```

## Sources

- `docs/parity/native-code/x2/x2-actor-road-rider.md`
- `docs/parity/native-code/x2/x2-actor-cannon-driver.md`
- `docs/bosses/X2.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/bosses/review/wheel-gator/README.md`
- `docs/parity/native-code/x2/x2-wheel-gator.md`
- `docs/bosses/review/wheel-gator/Children.md`
- `XSharp.Bosses.X2/Controllers/WheelGatorProjectile.cs`
- `XSharp.Bosses.X2/Controllers/WheelGatorControl.cs`
- `XSharp.Bosses.X2/Controllers/X2FlatTerrain.cs`
- `XSharp.Bosses.X2/WheelGatorShot.cs`
- `XSharp.Tests/X2WheelGatorProjectileTests.cs`
- `tools/parity/test_x2_gator_surf.py`
- `tools/parity/test_x2_gator_capture.py`
- `tools/parity/native_gator_surf.py`

## Open questions

- test_x2_gator_capture.py follows the X2 USA stage 08 checkpoint 3 CPU prefix from test_x2_gator_wave.py. t0 is the first normal gameplay pass. Hold Right on 20..97 inclusive, then release. The body in $0D58 requests $1F/0C on t786 after the pool has run. The next pass runs $1318 before the arena in $0D18. The first 50 travels read the ring, and HP goes 16→14 on t831. The camera stays at (3840,1280). test_x2_gator_surf.py checks all 194 reduced wheel rows on this route through the first idle pass, plus the carry boundary, direction latch, clamp and original bounds.
- native_gator_surf.py measures WheelGatorProjectile.Advance separately. Advancing before the arena matches the first sample but setting Upward to zero at acquisition diverges immediately. The first fraction difference comes on t788. The ceiling and crossing shift to t890 and t901 while the fall still starts after the t933 move, 832 subpixels left of the CPU center. Restoring only +832 after the initial acquisition aligns all 194 recorded rows. Advancing the arena first changes the sampled height on t787. X2WheelGatorProjectileTests.SubmergedChildTracksTheMovingSurfaceUntilAHorizontalWall currently expects zero speed.
- At t1100 hold Left and add Jump on t1110. Release both before t1133 for the clear case. Keeping only Left on t1133 instead schedules three $08:CA01 writes on t1134 before $03:E35E. The busy branch increments and decrements $1F55 in the same dispatch and leaves the slot free. WheelGatorShot.OnThink omits the optional loading flag. In the controlled default call the lure moves immediately in both cases. Even explicitly passing true once defers the snap to t1135 without the native bounds rejection. RetainFractions itself matches the clear case.
- The early disposal depends on these original body coordinates and this caller order. The probes do not establish a host scheduler trace, presentation queue throughput, rematch placement or a sweep over all seven modes. The device model and CP3 observation window are those of the arena study. A live capture of the cursor at $03:E35E and the first cull would test the queue assumption independently.
