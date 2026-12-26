# X2 — Morph Moth thread link projection

X2 USA type 1 ID $2D has no direct stage placement. Cocoon $3B, placed in stages $01 and $0C, creates these links in the forty-slot object pool. Each update refreshes the cached pose before testing for an anchor. Every other link follows its predecessor through a signed fixed-point addition. Two native failure cases deserve comparison with MorphMothThread.cs. The creator writes through the allocator's returned X even on failure, and a follower dereferences its predecessor without checking occupancy.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Object direct page | +$00 | 1 | Nonzero occupancy. Bit 7 separately admits restricted updates. | `80:D010`, `80:D035`, `80:D039` |
| Object direct page | +$0A | 1 | Type 1 ID doubled by the ordinary and restricted traversals. | `80:D018`, `80:D03F` |
| Object direct page | +$01 | 1 | Lifetime byte. Index 0 creates the link, 2 runs projection, 4 releases the slot. | `03:E83C`, `03:E83E`, `03:E85B` |
| Object direct page | +$0B | 1 | Even byte displacement in the bank-$7F pointer table. Zero marks the fixed anchor. | `03:E8DD`, `03:E8DF`, `03:E8E2`, `03:B33E` |
| Object direct page | +$04 | 3 | Fractional X followed by the two integer bytes. The low word receives the signed step and the high byte takes sign extension plus carry. | `03:E8EC`, `03:E8F3`, `03:E902` |
| Object direct page | +$07 | 3 | Fractional Y followed by the two integer bytes, reconstructed independently of X. | `03:E907`, `03:E90D`, `03:E91C` |
| Object direct page | +$11 | 1 | Attribute byte. A pose change replaces the top two bits from the table while retaining the lower bits. | `03:E92D`, `03:E8CD`, `03:E8D2` |
| Object direct page | +$16 | 1 | Common script group $4F. | `03:E935` |
| Object direct page | +$1E | 1 | Cached high nibble. The $FF initial value forces the first update to read the pose table even for the anchor. | `03:E852`, `03:E8C3`, `03:E8C7` |
| Low RAM | $1F54 | 1 | High byte of the angle word. Only bits 4 through 7 index the pose table. | `03:E8BC`, `03:E8C2` |
| Low RAM | $1F57 | 2 | Signed horizontal step with eight fractional bits. Use a separate signed addition for each predecessor, retaining subpixels. | `03:E8F0`, `03:E8F9`, `03:B426` |
| Low RAM | $1F59 | 2 | Signed vertical step in the same units, added to the predecessor's position. | `03:E90A`, `03:E913`, `03:B42C` |
| Low RAM | $1F5B | 1 | Separate $2E latch. The $2D routine does not read this byte. | `03:E7D4`, `03:E8A6`, `03:E834` |
| Low RAM | $7FBE00 | 60 | Thirty-word table. Each word is another low-RAM address, selected by an even byte displacement. | `03:E8E7`, `03:B35D`, `03:B468`, `03:B49C`, `03:E825`, `03:B48C` |
| Parent slot | +$36 | 1 | Even byte offset passed to the effect and used again to publish its address. The twelfth uses $16. | `03:AB2F`, `03:AB71`, `03:AB73`, `03:AEF0`, `03:B33C`, `03:B356`, `03:B35B`, `03:B35D` |
| Low RAM | $0000 | 2 | Before creation, integer X supplied by the parent. During the reverse search, the last nonzero link address or zero. | `03:B349`, `03:B4A6`, `03:B310` |
| Low RAM | $0002 | 2 | Initial integer Y supplied by the parent. | `03:B34F`, `03:B352` |
| Low RAM | $1F53 | 2 | Angle word. The projection request extracts its high byte and the pose cache uses that byte's high nibble. | `03:B401`, `03:B404`, `03:B405`, `03:E8BC` |
| Parent slot | +$04 | 3 | Parent X sampled from link coordinates with the fractional byte preserved. | `03:B313`, `03:B316`, `03:B31F`, `03:B322` |
| Parent slot | +$07 | 3 | Parent Y sampled at the same precision. | `03:B318`, `03:B31B`, `03:B324`, `03:B327` |
| Parent slot | +$34 | 1 | Descent predecrement counter. Requests occur every eighth update including the final movement. | `03:AB33`, `03:AB3D`, `03:AB54`, `03:AB5A` |
| Low RAM | $1F55 | 1 | Head contact byte for the body. This has a different address and value from the strand's pose latch. | `03:E7CD` |
| Low RAM | $1F56 | 1 | Strand count used as a word table index after doubling. | `03:E81C`, `03:E822`, `03:E82B` |
| Head slot | +$1A | 1 | The unobstructed counter becomes a ten-update delay after contact. | `03:E7D2`, `03:E7DC`, `03:E7DF`, `03:E82F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6AD` | `B8 F7` | `80` | `80:F7B8` | `80:D01C` | ID $2D word at $F653 plus $5A, also used at $80:D043. |
| `80:F7B9` | `3C E8 03` | encoded | `03:E83C` | `80:F7B8` | Long controller entry. |
| `03:E841` | `47 E8` | `03` | `03:E847` | `03:E83E` | Offset $00. Initialize. |
| `03:E843` | `61 E8` | `03` | `03:E861` | `03:E83E` | Offset $02. Project. |
| `03:E845` | `6A E8` | `03` | `03:E86A` | `03:E83E` | Offset $04. Release. |
| `03:E848` | `21 E9` | `03` | `03:E921` | `03:E847` | Shared setup. |
| `03:E86B` | `5C DB 00` | encoded | `00:DB5C` | `03:E86A` | Slot cleanup. |
| `03:E857` | `BA E8` | `03` | `03:E8BA` | `03:E856` | Initial projection. |
| `03:E864` | `BA E8` | `03` | `03:E8BA` | `03:E863` | Repeated projection. |
| `03:E8D5` | `CE E6` | `06` | `06:E6CE` | `03:E8D4` | Sixteen two-byte pose records accessed with byte offsets $00..$1E. |
| `03:E8D0` | `CF E6` | `06` | `06:E6CF` | `03:E8CF` | Flags column with the same stride. |
| `03:E8E8` | `00 BE 7F` | encoded | `7F:BE00` | `03:E8E7` | Explicit long base of the slot pointer table. |
| `03:E873` | `77 E8` | `03` | `03:E877` | `03:E870` | Offset $00. Related strand setup. |
| `03:E875` | `8A E8` | `03` | `03:E88A` | `03:E870` | Offset $02. Related strand active. |
| `03:E893` | `97 E8` | `03` | `03:E897` | `03:E88C` | Offset $00. Wait for handoff. |
| `03:E895` | `B9 E8` | `03` | `03:E8B9` | `03:E88C` | Offset $02. Return unchanged. |
| `80:FC04` | `81 FD` | `80` | `80:FD81` | `80:D225` | Type 3 ID $3B. |
| `80:FD82` | `8D AA 03` | encoded | `03:AA8D` | `80:FD81` | Cocoon routine. |
| `03:B331` | `97 DA 00` | encoded | `00:DA97` | `03:B330` | Shared first-free allocator. |
| `03:B35E` | `00 BE 7F` | encoded | `7F:BE00` | `03:B35D` | Little-endian pointer publication. |
| `03:B30C` | `97 B4` | `03` | `03:B497` | `03:B30B` | Reverse search before sampling. |
| `03:B41E` | `83 26 7E` | encoded | `7E:2683` | `03:B41D` | Runtime service for the common displacement. |
| `03:AA92` | `98 AA` | `03` | `03:AA98` | `03:AA8F` | Offset $00. Intro. |
| `03:AA94` | `B4 AB` | `03` | `03:ABB4` | `03:AA8F` | Offset $02. Cocoon active. |
| `03:AA96` | `2A B0` | `03` | `03:B02A` | `03:AA8F` | Offset $04. Transformation. |
| `03:AA9D` | `A5 AA` | `03` | `03:AAA5` | `03:AA9A` | Offset $00. Setup. |
| `03:AA9F` | `DD AA` | `03` | `03:AADD` | `03:AA9A` | Offset $02. Prepare descent. |
| `03:AAA1` | `3D AB` | `03` | `03:AB3D` | `03:AA9A` | Offset $04. Descend. |
| `03:AAA3` | `7F AB` | `03` | `03:AB7F` | `03:AA9A` | Offset $06. Fill. |
| `03:AB36` | `83 B4` | `03` | `03:B483` | `03:AB35` | Pointer reset. |
| `03:AB6F` | `2C B3` | `03` | `03:B32C` | `03:AB6E` | Periodic link creation. |
| `03:AB79` | `FF B3` | `03` | `03:B3FF` | `03:AB78` | Project displacement. |
| `03:AECB` | `63 B4` | `03` | `03:B463` | `03:AECA` | Reset live links. |
| `03:AEEA` | `2C B3` | `03` | `03:B32C` | `03:AEE9` | Immediate twelve-link rebuild. |
| `03:AC68` | `09 B3` | `03` | `03:B309` | `03:AC67` | Sample the previous tail. |
| `80:F6AF` | `BD F7` | `80` | `80:F7BD` | `80:D01C` | Adjacent $2E word. |
| `80:F7BE` | `6E E8 03` | encoded | `03:E86E` | `80:F7BD` | Separate strand controller. |
| `03:E7E8` | `97 DA 00` | encoded | `00:DA97` | `03:E7E7` | Checked strand request. |
| `03:E826` | `00 BE 7F` | encoded | `7F:BE00` | `03:E825` | Alternate writer of the same pointer array. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D00E

Type 1 full pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D00E  16   8   SEP #$30          ; Byte widths established per slot.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Occupied slots dispatch by twice their ID through $F653.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)
```

### 80:D033

Restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050
80:D039   8   8   BPL $80:D048      ; Only occupied slots with bit 7 set retain full dispatch.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Use the same bank-$80 word.
```

### 80:F7B8

Type 1 ID $2D bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7B8   8   8   JSL $03E83C       ; The long operand selects bank $03 and RTL resumes at the RTS.
80:F7BC   8   8   RTS
```

### 03:E83C

Thread lifetime.

```asm
; Source    M   X   Instruction       Interpretation
03:E83C   8   8   LDX $01
03:E83E   8   8   JMP ($E841,X)     ; Three bank-$03 words use the even index in +$01.
```

### 03:E847

Initialize a link.

```asm
; Source    M   X   Instruction       Interpretation
03:E847   8   8   JSR $E921         ; Initialize common flags and metadata.
03:E84A   8   8   LDA #$0A          ; Select initial script $0A.
03:E84C   8   8   JSL $08C690
03:E850   8   8   LDA #$FF
03:E852   8   8   STA $1E           ; Seed the pose cache with $FF. No valid high nibble matches it.
03:E854   8   8   STZ $1F
03:E856   8   8   JSR $E8BA         ; Recompute the first pose on this same dispatch.
03:E859   8   8   LDA #$02
03:E85B   8   8   STA $01           ; Set lifetime 2 before presentation.
03:E85D   8   8   JML $00D859
```

### 03:E861

Recompute a live link.

```asm
; Source    M   X   Instruction       Interpretation
03:E861   8   8   SEP #$30          ; Force byte A and X before the projection.
03:E863   8   8   JSR $E8BA         ; No generic velocity update occurs between samples.
03:E866   8   8   JML $00D859
```

### 03:E86A

Retire a link.

```asm
; Source    M   X   Instruction       Interpretation
03:E86A   8   8   JML $00DB5C       ; Clear the slot directly without rearming an event.
```

### 03:E8BA

Orientation update.

```asm
; Source    M   X   Instruction       Interpretation
03:E8BA   8   8   SEP #$30
03:E8BC   8   8   LDA $1F54         ; Four shifts extract the top nibble of $1F54.
03:E8BF   8   8   LSR A
03:E8C0   8   8   LSR A
03:E8C1   8   8   LSR A
03:E8C2   8   8   LSR A
03:E8C3   8   8   CMP $1E
03:E8C5   8   8   BEQ $03:E8DB      ; A cache hit skips only the pose change, preserving positional updates.
03:E8C7   8   8   STA $1E
03:E8C9   8   8   ASL A             ; Double the nibble to select two-byte records in bank $06.
03:E8CA   8   8   TAX
03:E8CB   8   8   LDA #$C0
03:E8CD   8   8   TRB $11           ; Clear bits 6 and 7 before merging the flag byte.
03:E8CF   8   8   LDA $E6CF,X
03:E8D2   8   8   TSB $11
03:E8D4   8   8   LDA $E6CE,X       ; Rows 0..7 select scripts 8 down to 1 without bit 6. Rows 8..15 select scripts 1 up to 8 with that bit set.
03:E8D7   8   8   JSL $08C690
```

### 03:E8DB

Resolve the predecessor.

```asm
; Source    M   X   Instruction       Interpretation
03:E8DB   8   8   REP #$30
03:E8DD  16  16   LDA $0B
03:E8DF  16  16   AND #$00FF        ; Load a word but isolate the byte at +$0B.
03:E8E2  16  16   BEQ $03:E91E      ; Zero bypasses both axes after any pose update.
03:E8E4  16  16   DEC A
03:E8E5  16  16   DEC A             ; Subtract two from the byte offset to select the preceding word.
03:E8E6  16  16   TAX
03:E8E7  16  16   LDA $7FBE00,X     ; The word is a low-RAM slot address. No null, ownership or generation test precedes the indexed load.
03:E8EB  16  16   TAX
03:E8EC  16  16   LDA $0004,X
03:E8EF  16  16   CLC
03:E8F0  16  16   ADC $1F57         ; Add the signed Q8 step to the predecessor's fraction and low integer byte.
03:E8F3  16  16   STA $04
```

### 03:E8F5

Complete X with preserved carry.

```asm
; Source    M   X   Instruction       Interpretation
03:E8F5  16  16   SEP #$20
03:E8F7   8  16   LDA #$00
03:E8F9   8  16   BIT $1F58         ; Test the sign of the shared X step. Neither BIT nor the optional decrement changes carry.
03:E8FC   8  16   BPL $03:E8FF
03:E8FE   8  16   DEC A
03:E8FF   8  16   ADC $0006,X       ; Add the preceding slot's high X byte, sign extension and carry.
03:E902   8  16   STA $06
```

### 03:E904

Independent Y addition.

```asm
; Source    M   X   Instruction       Interpretation
03:E904   8  16   REP #$20
03:E906  16  16   CLC               ; Reset carry, independent of X.
03:E907  16  16   LDA $0007,X
03:E90A  16  16   ADC $1F59         ; Add the Y step directly. No vertical velocity convention is applied.
03:E90D  16  16   STA $07
03:E90F  16  16   SEP #$20
03:E911   8  16   LDA #$00
03:E913   8  16   BIT $1F5A         ; Obtain the sign extension without losing low-word carry.
03:E916   8  16   BPL $03:E919
03:E918   8  16   DEC A
03:E919   8  16   ADC $0009,X       ; Finish the three-byte coordinate modulo $1000000.
03:E91C   8  16   STA $09
```

### 03:E91E

Return to the caller.

```asm
; Source    M   X   Instruction       Interpretation
03:E91E   8  16   SEP #$30          ; Restore both byte widths. The fixed anchor also arrives here with word A.
03:E920   8   8   RTS
```

### 03:E921

Metadata shared by both types.

```asm
; Source    M   X   Instruction       Interpretation
03:E921   8   8   SEP #$20
03:E923   8   8   LDA $7F824A       ; Read the common attribute source.
03:E927   8   8   STA $18
03:E929   8   8   LDA $7F834A
03:E92D   8   8   STA $11           ; Initialize the flag byte.
03:E92F   8   8   LDA #$06
03:E931   8   8   STA $12
03:E933   8   8   LDA #$4F
03:E935   8   8   STA $16           ; Set group $4F.
03:E937   8   8   RTS
```

### 03:E86E

Separate $2E lifetime.

```asm
; Source    M   X   Instruction       Interpretation
03:E86E   8   8   LDX $01
03:E870   8   8   JMP ($E873,X)     ; Only two lifetime words here, independent of the $2D table.
```

### 03:E877

Initialize the related strand.

```asm
; Source    M   X   Instruction       Interpretation
03:E877   8   8   JSR $E921
03:E87A   8   8   LDA #$09          ; Request script 9 after shared setup.
03:E87C   8   8   JSL $08C690
03:E880   8   8   LDA #$02
03:E882   8   8   STA $01
03:E884   8   8   STZ $02
03:E886   8   8   JML $00D859
```

### 03:E88A

Related strand active path.

```asm
; Source    M   X   Instruction       Interpretation
03:E88A   8   8   LDX $02
03:E88C   8   8   JSR ($E893,X)     ; A separate inner index selects the waiting or terminal action.
03:E88F   8   8   JML $00D859
```

### 03:E897

Strand phase logic.

```asm
; Source    M   X   Instruction       Interpretation
03:E897   8   8   LDA #$40
03:E899   8   8   TRB $11
03:E89B   8   8   LDA $09CC
03:E89E   8   8   AND #$02          ; Global frame bit 1 controls the flag.
03:E8A0   8   8   BEQ $03:E8A6
03:E8A2   8   8   LDA #$40
03:E8A4   8   8   TSB $11
03:E8A6   8   8   LDA $1F5B         ; The active test reads $1F5B.
03:E8A9   8   8   BEQ $03:E8B9
03:E8AB   8   8   LDA #$40
03:E8AD   8   8   TRB $11
03:E8AF   8   8   LDA #$0A
03:E8B1   8   8   JSL $08C690       ; Select script 10 when the byte becomes nonzero.
03:E8B5   8   8   LDA #$02
03:E8B7   8   8   STA $02           ; Inner offset 2 selects the return instruction.
03:E8B9   8   8   RTS
```

### 00:8036

Ordinary data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Startup establishes bank $06 for ordinary absolute ROM reads.
```

### 00:DA97

Shared type 1 allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; A zero first word takes the success exit.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Search in $20-byte steps from $1818.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; The failure return leaves X at $1D18.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01
00:DAB0   8  16   RTL
```

### 00:DAFF

Success return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Narrow A and set Z while preserving word X.
00:DB01   8  16   RTL
```

### 80:D211

Separate cocoon dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Type 3 uses its own word table at $FB8E.
```

### 80:FD81

Cocoon $3B bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD81   8   8   JSL $03AA8D       ; Enter the parent lifetime handler.
80:FD85   8   8   RTS
```

### 03:AA8D

Parent lifetime.

```asm
; Source    M   X   Instruction       Interpretation
03:AA8D   8   8   LDX $01
03:AA8F   8   8   JMP ($AA92,X)     ; Parent behavior dispatches independently of its linked objects.
```

### 03:B32C

Request a link.

```asm
; Source    M   X   Instruction       Interpretation
03:B32C   8   8   SEP #$20
03:B32E   8   8   REP #$10          ; Force word X before allocation.
03:B330   8  16   JSL $00DA97       ; The allocator returns word X and byte A. No conditional branch follows.
```

### 03:B334

Publish an allocated slot.

```asm
; Source    M   X   Instruction       Interpretation
03:B334   8  16   INC $0000,X       ; Increment the header using the returned X even on a nonzero result.
03:B337   8  16   LDA #$2D
03:B339   8  16   STA $000A,X       ; Assign ID $2D.
03:B33C   8  16   LDA $36
03:B33E   8  16   STA $000B,X       ; Copy the parent's even displacement rather than an ordinal.
03:B341   8  16   STZ $0001,X       ; Clear lifetime before the first update.
03:B344   8  16   REP #$20
03:B346  16  16   STZ $0002,X
03:B349  16  16   LDA $0000
03:B34C  16  16   STA $0005,X       ; Copy only integer X and Y at creation.
03:B34F  16  16   LDA $0002
03:B352  16  16   STA $0008,X
03:B355  16  16   TXY               ; Keep the slot in Y while loading the byte offset.
03:B356  16  16   LDA $36
03:B358  16  16   AND #$00FF
03:B35B  16  16   TAX
03:B35C  16  16   TYA
03:B35D  16  16   STA $7FBE00,X     ; Store the low-RAM address as a word at the long-indexed table base.
03:B361  16  16   SEP #$30
03:B363   8   8   RTS
```

### 03:B3FF

Publish the common link step.

```asm
; Source    M   X   Instruction       Interpretation
03:B3FF   8   8   REP #$20
03:B401  16   8   LDA $1F53
03:B404  16   8   XBA
03:B405  16   8   AND #$00FF        ; Isolate the high byte of the angle word.
03:B408  16   8   STA $7F80
03:B40B  16   8   LDA #$0800
03:B40E  16   8   STA $7F83         ; Set the input length to $0800.
03:B411  16   8   SEP #$30
03:B413   8   8   STZ $7F82
03:B416   8   8   STZ $7F85
03:B419   8   8   LDA #$02
03:B41B   8   8   LDY #$13
03:B41D   8   8   JSL $7E2683       ; Request command $13 through the shared service.
03:B421   8   8   REP #$20
03:B423  16   8   LDA $7F87
03:B426  16   8   STA $1F57         ; Write the X step.
03:B429  16   8   LDA $7F8A
03:B42C  16   8   STA $1F59         ; Write the Y step.
03:B42F  16   8   SEP #$20
03:B431   8   8   RTS
```

### 03:B309

Parent samples one existing position.

```asm
; Source    M   X   Instruction       Interpretation
03:B309   8   8   SEP #$30
03:B30B   8   8   JSR $B497         ; Search only the first twelve table words.
03:B30E   8   8   REP #$30
03:B310  16  16   LDX $0000         ; Reload the selected slot from scratch. No null branch follows.
03:B313  16  16   LDA $0004,X       ; Read low X including the fractional byte.
03:B316  16  16   STA $04
03:B318  16  16   LDA $0007,X
03:B31B  16  16   STA $07
03:B31D  16  16   SEP #$20
03:B31F   8  16   LDA $0006,X       ; High bytes complete each copied coordinate.
03:B322   8  16   STA $06
03:B324   8  16   LDA $0009,X
03:B327   8  16   STA $09
03:B329   8  16   SEP #$10
03:B32B   8   8   RTS
```

### 03:B497

Find the last populated swing index.

```asm
; Source    M   X   Instruction       Interpretation
03:B497   8   8   REP #$30
03:B499  16  16   LDX #$0016        ; Start at offset $16, the twelfth word.
03:B49C  16  16   LDA $7FBE00,X
03:B4A0  16  16   BNE $03:B4A6      ; Stop at the first nonzero word while descending.
03:B4A2  16  16   DEX
03:B4A3  16  16   DEX
03:B4A4  16  16   BPL $03:B49C
03:B4A6  16  16   STA $0000         ; If all are zero, the scratch result is zero.
03:B4A9  16  16   SEP #$30
03:B4AB   8   8   RTS
```

### 03:B463

Destructive link reset.

```asm
; Source    M   X   Instruction       Interpretation
03:B463   8   8   REP #$30
03:B465  16  16   LDX #$003A        ; Offset $3A starts a thirty-word reverse traversal.
03:B468  16  16   LDA $7FBE00,X
03:B46C  16  16   TAY
03:B46D  16  16   BEQ $03:B478
03:B46F  16  16   LDA #$0000
03:B472  16  16   STA $0000,Y       ; Clear the referenced slot's two header words for each nonzero pointer.
03:B475  16  16   STA $0002,Y
03:B478  16  16   STA $7FBE00,X     ; Zero each table word including the upper eighteen outside the ordinary swing search.
03:B47C  16  16   DEX
03:B47D  16  16   DEX
03:B47E  16  16   BPL $03:B468
03:B480  16  16   SEP #$20
03:B482   8  16   RTS
```

### 03:AA98

Cocoon intro dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:AA98   8   8   LDX $02
03:AA9A   8   8   JMP ($AA9D,X)     ; Even offset 4 selects the descent routine.
```

### 03:AB2F

Reset before initial deployment.

```asm
; Source    M   X   Instruction       Interpretation
03:AB2F   8   8   STZ $36
03:AB31   8   8   LDA #$60
03:AB33   8   8   STA $34           ; Initialize 96 updates.
03:AB35   8   8   JSR $B483         ; Clear the pointer area before entering descent.
03:AB38   8   8   LDA #$04
03:AB3A   8   8   STA $02
03:AB3C   8   8   RTL
```

### 03:AB3D

Check the previous count.

```asm
; Source    M   X   Instruction       Interpretation
03:AB3D   8   8   LDA $34
03:AB3F   8   8   BNE $03:AB53      ; A nonzero counter enters the movement path.
03:AB41   8   8   REP #$20
03:AB43  16   8   TDC
03:AB44  16   8   STA $1F1F
03:AB47  16   8   SEP #$20
03:AB49   8   8   LDA #$02
03:AB4B   8   8   STA $34
03:AB4D   8   8   LDA #$06
03:AB4F   8   8   STA $02           ; On the following update, leave descent.
03:AB51   8   8   BRA $03:AB75
```

### 03:AB53

Periodic deployment after movement.

```asm
; Source    M   X   Instruction       Interpretation
03:AB53   8   8   DEC A
03:AB54   8   8   STA $34
03:AB56   8   8   JSL $00D9AF       ; Move first.
03:AB5A   8   8   LDA $34
03:AB5C   8   8   AND #$07          ; Test the remaining count modulo eight, including zero.
03:AB5E   8   8   BNE $03:AB75
03:AB60   8   8   REP #$20
03:AB62  16   8   LDA $05
03:AB64  16   8   STA $0000
03:AB67  16   8   LDA $08
03:AB69  16   8   STA $0002
03:AB6C  16   8   SEP #$20
03:AB6E   8   8   JSR $B32C         ; Counts 88 through 0 produce twelve requests.
03:AB71   8   8   INC $36
03:AB73   8   8   INC $36           ; Advance the byte displacement by two.
03:AB75   8   8   JSR $B364
03:AB78   8   8   JSR $B3FF         ; Publish the step for the later object update.
03:AB7B   8   8   JML $00D859
```

### 03:AECA

Rebuild after the catch.

```asm
; Source    M   X   Instruction       Interpretation
03:AECA   8   8   JSR $B463         ; Remove existing links, returning with word indexes.
```

### 03:AECD

Rebuild loop.

```asm
; Source    M   X   Instruction       Interpretation
03:AECD   8  16   STZ $36
03:AECF   8  16   REP #$20
03:AED1  16  16   LDA $05
03:AED3  16  16   STA $0000
03:AED6  16  16   LDA $36           ; Multiply the even displacement by four to obtain eight pixels per link.
03:AED8  16  16   AND #$00FF
03:AEDB  16  16   ASL A
03:AEDC  16  16   ASL A
03:AEDD  16  16   CLC
03:AEDE  16  16   ADC $08
03:AEE0  16  16   SEC
03:AEE1  16  16   SBC #$0058        ; Launch at body Y minus 88 plus that offset.
03:AEE4  16  16   STA $0002
03:AEE7  16  16   SEP #$20
03:AEE9   8  16   JSR $B32C         ; All twelve calls reuse the same allocator. The back edge enters $AECF with byte indexes and does not depend on their incoming width.
```

### 03:AEEC

Rebuild limit.

```asm
; Source    M   X   Instruction       Interpretation
03:AEEC   8   8   LDA $36
03:AEEE   8   8   INC A
03:AEEF   8   8   INC A
03:AEF0   8   8   STA $36
03:AEF2   8   8   CMP #$18          ; Stop at byte offset $18 after writing offsets $00..$16.
03:AEF4   8   8   BCC $03:AECF
03:AEF6   8   8   LDA #$06
03:AEF8   8   8   STA $02
03:AEFA   8   8   STZ $03
03:AEFC   8   8   RTS
```

### 03:B483

Clear pointers only.

```asm
; Source    M   X   Instruction       Interpretation
03:B483   8   8   REP #$20
03:B485  16   8   SEP #$10
03:B487  16   8   LDX #$3A
03:B489  16   8   LDA #$0000
03:B48C  16   8   STA $7FBE00,X     ; This reset writes thirty zero words without following old slot addresses.
03:B490  16   8   DEX
03:B491  16   8   DEX
03:B492  16   8   BPL $03:B48C
03:B494  16   8   SEP #$20
03:B496   8   8   RTS
```

### 03:AC67

Swing sample transfer.

```asm
; Source    M   X   Instruction       Interpretation
03:AC67   8   8   JMP $B309         ; Jump into the parent sampler which consumes the previous link position before the next object pass.
```

### 80:F7BD

Type 1 ID $2E bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7BD   8   8   JSL $03E86E       ; Adjacent entry resolves to $03:E86E.
80:F7C1   8   8   RTS
```

### 03:E7BD

Head contact path.

```asm
; Source    M   X   Instruction       Interpretation
03:E7BD   8   8   JSL $00DA02
03:E7C1   8   8   JSL $08CD5E
03:E7C5   8   8   LDA $2B
03:E7C7   8   8   BIT #$08          ; Test terrain bit 3.
03:E7C9   8   8   BEQ $03:E7DC
03:E7CB   8   8   LDA #$FF
03:E7CD   8   8   STA $1F55         ; Write $FF to the body contact latch.
03:E7D0   8   8   LDA #$0A
03:E7D2   8   8   STA $1A
03:E7D4   8   8   STA $1F5B         ; Separately publish 10 for the strand pose test at $E8A6.
03:E7D7   8   8   LDA #$02
03:E7D9   8   8   STA $02
03:E7DB   8   8   RTS
```

### 03:E7DC

Unobstructed head path.

```asm
; Source    M   X   Instruction       Interpretation
03:E7DC   8   8   LDA $1A
03:E7DE   8   8   INC A
03:E7DF   8   8   STA $1A
03:E7E1   8   8   DEC A
03:E7E2   8   8   AND #$01          ; Test the old low bit after incrementing the counter.
03:E7E4   8   8   BEQ $03:E7E7
03:E7E6   8   8   RTS
```

### 03:E7E7

Head requests a strand.

```asm
; Source    M   X   Instruction       Interpretation
03:E7E7   8   8   JSL $00DA97       ; Reuse the same allocator.
```

### 03:E7EB

Strand failure path.

```asm
; Source    M   X   Instruction       Interpretation
03:E7EB   8  16   BEQ $03:E7F6      ; Zero branches to creation. Failure clears velocity and subtracts two from the incremented counter.
03:E7ED   8  16   STZ $1C
03:E7EF   8  16   STZ $1D
03:E7F1   8  16   DEC $1A
03:E7F3   8  16   DEC $1A
03:E7F5   8  16   RTS
```

### 03:E7F6

Strand success path.

```asm
; Source    M   X   Instruction       Interpretation
03:E7F6   8  16   INC $0000,X
03:E7F9   8  16   LDA #$2E
03:E7FB   8  16   STA $000A,X       ; Assign ID $2E.
03:E7FE   8  16   LDA $1A
03:E800   8  16   LSR A
03:E801   8  16   STA $000B,X
03:E804   8  16   STZ $0001,X
03:E807   8  16   REP #$20
03:E809  16  16   LDA #$0400
03:E80C  16  16   STA $1C
03:E80E  16  16   LDA $05
03:E810  16  16   STA $0005,X
03:E813  16  16   LDA $08
03:E815  16  16   STA $0008,X
03:E818  16  16   STZ $0002,X
03:E81B  16  16   TXY
03:E81C  16  16   LDA $1F56
03:E81F  16  16   AND #$00FF
03:E822  16  16   ASL A
03:E823  16  16   TAX
03:E824  16  16   TYA
03:E825  16  16   STA $7FBE00,X     ; Publish a pointer in the same long table using twice the current strand count.
03:E829  16  16   SEP #$20
03:E82B   8  16   INC $1F56
03:E82E   8  16   RTS
```

### 03:E82F

Ten-update hold.

```asm
; Source    M   X   Instruction       Interpretation
03:E82F   8   8   DEC $1A
03:E831   8   8   BEQ $03:E834      ; Expiry selects cleanup.
03:E833   8   8   RTS
```

### 03:E834

Head expires.

```asm
; Source    M   X   Instruction       Interpretation
03:E834   8   8   STZ $1F5B         ; Clear the strand pose latch before slot release.
03:E837   8   8   JSL $00DB5C
03:E83B   8   8   RTS
```

## Sources

- `docs/bosses/review/morph-moth/Thread.md`
- `MegaEDXCore/Research/mmx2-morph-moth.json`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-morph-moth.md`
- `XSharp.Bosses.X2/Controllers/MorphMothThread.cs`
- `XSharp.Tests/X2MorphMothThreadTests.cs`

## Open questions

- Static controller analysis. No frame-by-frame engine or emulator comparison was performed.
- With no free slot the allocator returns X=$1D18. The caller then executes the same indexed initialization and can publish this out-of-pool address. Actual exhaustion, consistency of the predecessor words and observed spawn order were not measured.
- The standard ascending dispatcher visits slots by address. If later links occupy recycled lower slots, they could sample a predecessor before its update. The C# forward iteration models a naturally ordered chain. No claim is made that reversal occurs in the encounter.
- The reset loop clears live headers directly. Lifetime 4 points to a separate cleanup stub, but this review did not establish a parent write selecting it. The C# tests also exercise synthetic contacts and do not prove a particular order for native slot recycling.
