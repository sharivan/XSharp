# X2 — X2 family 1 ID $1F linked actors, eight selectors and inherited state

Static review of X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. No family 1 placement tuple has ID $1F. Bank $04 creates seven selectors, including Wire Sponge charge and split effects. Bank $03 creates the eighth as a self-extending chain. Both scan modes double the ID with byte indexes and use $80F691. Subtype and state selectors in bank $03 already contain byte offsets. Preserve allocation failure, the order of competing state writes and the distinction between an owner link and a next-member link.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$00 | 1 | Active flag. Positive claims from $00DA97 run on the ordinary pass. The separate $00DB1C child uses a negative flag. | `80:D010`, `80:D039`, `03:F04D`, `03:F258` |
| Actor direct page | +$01 | 1 | Even byte state for six subtype tables. The two one-time setups $0A and $0C use a nonzero latch instead. | `03:ECD3`, `03:EDA0`, `03:EE88`, `03:EF88`, `03:EFFC`, `03:F16A`, `03:F19E`, `03:F1EC` |
| Actor direct page | +$02 | 2 | Owner direct page for $00,$02,$04,$06 and $0C. The chain subtype $08 uses the address of the next member. | `04:9FE7`, `04:A230`, `04:A33E`, `04:9B94`, `04:A651`, `03:F07D`, `03:F094`, `03:F14E` |
| Actor direct page | +$05 | 2 | Integer X, initialized from an owner or recomputed from link geometry. | `04:9FE3`, `04:A331`, `03:F0F1`, `03:F127`, `03:F1CD` |
| Actor direct page | +$08 | 2 | Integer Y. Horizontal links use owner Y minus seven. Vertical comparisons use owner Y minus $1C. | `03:ED23`, `03:EDED`, `03:EF73`, `03:EFD7`, `03:F13E`, `03:F1D2` |
| Actor direct page | +$0A | 1 | Family 1 ID $1F. Slot size $20, independent of IDs in the $1318 pool. | `80:D018`, `04:9FC4`, `04:A20B`, `03:DB24`, `03:F052` |
| Actor direct page | +$0B | 1 | Unscaled even selector into the eight bank $03 words. | `03:ECBE`, `04:9FC7`, `04:A210`, `04:A315`, `04:9B72`, `03:DB29`, `04:A58C`, `04:A63C`, `04:A88D` |
| Actor direct page | +$0C | 1 | Group ordinal. Subtype $08 links count up from zero and stop at two. | `03:ED2D`, `04:A347`, `03:DB49`, `03:F03F`, `03:F07A`, `03:F146` |
| Actor direct page | +$0F | 1 | The sign bit ends subtype $0A. | `03:F18A`, `03:F18C` |
| Actor direct page | +$11 | 1 | Upper two bits survive the shared merge. Bit 6 selects X direction via word BIT on +$10. | `03:ECEB`, `03:ECEF`, `03:ECFA`, `03:F03A` |
| Actor direct page | +$1A | 2 | Horizontal rate for $00 and $02, stored Y for $04 and saved X for $08. | `03:ED01`, `03:ED56`, `03:EE2A`, `03:EF1A`, `03:EF51`, `03:F023` |
| Actor direct page | +$1C | 2 | Vertical rate for $04 and $06. Initially stores Y in the chain case. | `03:EEB1`, `03:EF16`, `03:EFAC`, `03:EFEA`, `03:F027` |
| Actor direct page | +$1E | 1 | Acceleration on the $04 path. Byte offset into eight-byte rows for subtype $08. | `03:EED7`, `03:EF03`, `03:DB46`, `03:F02B`, `03:F074`, `03:F0AD`, `03:F0B9` |
| Bank $03 spawning actor | +$38 | 2 | First member of the $08 chain when allocation succeeds. | `03:DB4C` |
| Wire Sponge | +$39 | 1 | Sixty-count split timer, written only after the $0E claim. | `04:A881`, `04:A8A5` |
| Shared RAM | $1F29 | 1 | Selects full or restricted iteration. | `80:CF2F`, `80:CF32` |
| Shared RAM | $7FCD90 | 1 | Preincrement ordinal during creation and equality gate for the first four subtypes. | `04:9B9D`, `04:9BA5`, `03:ED2F`, `03:EE0A`, `03:EEE1`, `03:EFC1` |
| Shared RAM | $7FCD91 | 1 | A nonzero value removes, reverses, freezes or accelerates according to subtype and state. | `03:ED27`, `03:ED50`, `03:EE02`, `03:EE1C`, `03:EF0B`, `03:EFDE` |
| Shared RAM | $7FCD92 | 1 | Terminal chain count, decremented when ordinal two retires in state $06. | `03:F159`, `03:F15E` |
| Shared RAM | $7FCD93 | 1 | Post-state cancellation byte for the first three subtypes. | `03:F237`, `03:F23B` |
| Shared RAM | $7FCD94 | 1 | Wire Sponge phase. Value two permits auxiliary attempts and keeps the linked $0C actor alive. | `04:A624`, `03:F1D6`, `03:F20F`, `03:F223`, `03:F242` |
| ROM bank $06 | $EA59 | 128 | Assuming ordinary DBR $06, sixteen rows of eight bytes. Row bytes 0 and 1 provide sequence and orientation. Bytes 2 and 3 are subtracted from linked coordinates using the local row, then 4 and 5 using the linked row. The code tests bit 6 for extension. | `03:F02D`, `03:F03A`, `03:F0DB`, `03:F0E1`, `03:F0F3`, `03:F112`, `03:F129` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F691` | `72 F7` | `80` | `80:F772` | `80:D01C` | Local ID $1F in pool $F653 uses the same bridge in both update passes. |
| `80:F691` | `72 F7` | `80` | `80:F772` | `80:D043` | Local ID $1F in pool $F653 uses the same bridge in both update passes. |
| `80:F773` | `BE EC 03` | encoded | `03:ECBE` | `80:F772` | Long operand $BE $EC $03 enters the subtype selector. |
| `03:ECC3` | `D3 EC` | `03` | `03:ECD3` | `03:ECC0` | Subtype $00 selects word 0 of the bank $03 table at $ECC3. |
| `03:ECC5` | `A0 ED` | `03` | `03:EDA0` | `03:ECC0` | Subtype $02 selects word 1 of the bank $03 table at $ECC3. |
| `03:ECC7` | `88 EE` | `03` | `03:EE88` | `03:ECC0` | Subtype $04 selects word 2 of the bank $03 table at $ECC3. |
| `03:ECC9` | `88 EF` | `03` | `03:EF88` | `03:ECC0` | Subtype $06 selects word 3 of the bank $03 table at $ECC3. |
| `03:ECCB` | `FC EF` | `03` | `03:EFFC` | `03:ECC0` | Subtype $08 selects word 4 of the bank $03 table at $ECC3. |
| `03:ECCD` | `66 F1` | `03` | `03:F166` | `03:ECC0` | Subtype $0A selects word 5 of the bank $03 table at $ECC3. |
| `03:ECCF` | `9A F1` | `03` | `03:F19A` | `03:ECC0` | Subtype $0C selects word 6 of the bank $03 table at $ECC3. |
| `03:ECD1` | `EC F1` | `03` | `03:F1EC` | `03:ECC0` | Subtype $0E selects word 7 of the bank $03 table at $ECC3. |
| `03:ECDB` | `E3 EC` | `03` | `03:ECE3` | `03:ECD5` | Subtype $00 state $00 selects word 0 of the bank $03 table at $ECDB. |
| `03:ECDD` | `18 ED` | `03` | `03:ED18` | `03:ECD5` | Subtype $00 state $02 selects word 1 of the bank $03 table at $ECDB. |
| `03:ECDF` | `3E ED` | `03` | `03:ED3E` | `03:ECD5` | Subtype $00 state $04 selects word 2 of the bank $03 table at $ECDB. |
| `03:ECE1` | `7C ED` | `03` | `03:ED7C` | `03:ECD5` | Subtype $00 state $06 selects word 3 of the bank $03 table at $ECDB. |
| `03:EDBA` | `C2 ED` | `03` | `03:EDC2` | `03:EDA2` | Subtype $02 state $00 selects word 0 of the bank $03 table at $EDBA. |
| `03:EDBC` | `02 EE` | `03` | `03:EE02` | `03:EDA2` | Subtype $02 state $02 selects word 1 of the bank $03 table at $EDBA. |
| `03:EDBE` | `19 EE` | `03` | `03:EE19` | `03:EDA2` | Subtype $02 state $04 selects word 2 of the bank $03 table at $EDBA. |
| `03:EDC0` | `60 EE` | `03` | `03:EE60` | `03:EDA2` | Subtype $02 state $06 selects word 3 of the bank $03 table at $EDBA. |
| `03:EE90` | `9A EE` | `03` | `03:EE9A` | `03:EE8A` | Subtype $04 state $00 selects word 0 of the bank $03 table at $EE90. |
| `03:EE92` | `C4 EE` | `03` | `03:EEC4` | `03:EE8A` | Subtype $04 state $02 selects word 1 of the bank $03 table at $EE90. |
| `03:EE94` | `F0 EE` | `03` | `03:EEF0` | `03:EE8A` | Subtype $04 state $04 selects word 2 of the bank $03 table at $EE90. |
| `03:EE96` | `2D EF` | `03` | `03:EF2D` | `03:EE8A` | Subtype $04 state $06 selects word 3 of the bank $03 table at $EE90. |
| `03:EE98` | `63 EF` | `03` | `03:EF63` | `03:EE8A` | Subtype $04 state $08 selects word 4 of the bank $03 table at $EE90. |
| `03:EF8D` | `93 EF` | `03` | `03:EF93` | `03:EF8A` | Subtype $06 state $00 selects word 0 of the bank $03 table at $EF8D. |
| `03:EF8F` | `BF EF` | `03` | `03:EFBF` | `03:EF8A` | Subtype $06 state $02 selects word 1 of the bank $03 table at $EF8D. |
| `03:EF91` | `CF EF` | `03` | `03:EFCF` | `03:EF8A` | Subtype $06 state $04 selects word 2 of the bank $03 table at $EF8D. |
| `03:F001` | `09 F0` | `03` | `03:F009` | `03:EFFE` | Subtype $08 state $00 selects word 0 of the bank $03 table at $F001. |
| `03:F003` | `87 F0` | `03` | `03:F087` | `03:EFFE` | Subtype $08 state $02 selects word 1 of the bank $03 table at $F001. |
| `03:F005` | `42 F1` | `03` | `03:F142` | `03:EFFE` | Subtype $08 state $04 selects word 2 of the bank $03 table at $F001. |
| `03:F007` | `46 F1` | `03` | `03:F146` | `03:EFFE` | Subtype $08 state $06 selects word 3 of the bank $03 table at $F001. |
| `03:F1F1` | `F7 F1` | `03` | `03:F1F7` | `03:F1EE` | Subtype $0E state $00 selects word 0 of the bank $03 table at $F1F1. |
| `03:F1F3` | `0F F2` | `03` | `03:F20F` | `03:F1EE` | Subtype $0E state $02 selects word 1 of the bank $03 table at $F1F1. |
| `03:F1F5` | `23 F2` | `03` | `03:F223` | `03:F1EE` | Subtype $0E state $04 selects word 2 of the bank $03 table at $F1F1. |
| `03:ED4E` | `42 F2` | `03` | `03:F242` | `03:ED4D` | Conditional adjacent spawn. |
| `03:ED94` | `42 F2` | `03` | `03:F242` | `03:ED93` | Conditional adjacent spawn. |
| `03:EE1A` | `42 F2` | `03` | `03:F242` | `03:EE19` | Conditional adjacent spawn. |
| `03:EE78` | `42 F2` | `03` | `03:F242` | `03:EE77` | Conditional adjacent spawn. |
| `03:ECD9` | `37 F2` | `03` | `03:F237` | `03:ECD8` | Shared cancellation after the local state. |
| `03:EDB8` | `37 F2` | `03` | `03:F237` | `03:EDB7` | Shared cancellation after the local state. |
| `03:EE8E` | `37 F2` | `03` | `03:F237` | `03:EE8D` | Shared cancellation after the local state. |
| `03:DB1A` | `97 DA 00` | encoded | `00:DA97` | `03:DB19` | Search the $1818 pool for a free slot. |
| `03:F048` | `97 DA 00` | encoded | `00:DA97` | `03:F047` | Search the $1818 pool for a free slot. |
| `04:9B63` | `97 DA 00` | encoded | `00:DA97` | `04:9B62` | Search the $1818 pool for a free slot. |
| `04:9FBA` | `97 DA 00` | encoded | `00:DA97` | `04:9FB9` | Search the $1818 pool for a free slot. |
| `04:A201` | `97 DA 00` | encoded | `00:DA97` | `04:A200` | Search the $1818 pool for a free slot. |
| `04:A306` | `97 DA 00` | encoded | `00:DA97` | `04:A305` | Search the $1818 pool for a free slot. |
| `04:A57D` | `97 DA 00` | encoded | `00:DA97` | `04:A57C` | Search the $1818 pool for a free slot. |
| `04:A62D` | `97 DA 00` | encoded | `00:DA97` | `04:A62C` | Search the $1818 pool for a free slot. |
| `04:A87E` | `97 DA 00` | encoded | `00:DA97` | `04:A87D` | Search the $1818 pool for a free slot. |
| `03:F253` | `1C DB 00` | encoded | `00:DB1C` | `03:F252` | Search the separate $1318 pool. |
| `03:F163` | `5C DB 00` | encoded | `00:DB5C` | `03:F162` | Release a $20-byte slot. |
| `03:F18F` | `5C DB 00` | encoded | `00:DB5C` | `03:F18E` | Release a $20-byte slot. |
| `03:F1E1` | `5C DB 00` | encoded | `00:DB5C` | `03:F1E0` | Release a $20-byte slot. |
| `03:F234` | `5C DB 00` | encoded | `00:DB5C` | `03:F233` | Release a $20-byte slot. |
| `03:F23E` | `5C DB 00` | encoded | `00:DB5C` | `03:F23D` | Release a $20-byte slot. |
| `03:ED5F` | `E3 D9 00` | encoded | `00:D9E3` | `03:ED5E` | Integrate the X rate. |
| `03:EE35` | `E3 D9 00` | encoded | `00:D9E3` | `03:EE34` | Integrate the X rate. |
| `03:EE7B` | `E3 D9 00` | encoded | `00:D9E3` | `03:EE7A` | Integrate the X rate. |
| `03:EF25` | `02 DA 00` | encoded | `00:DA02` | `03:EF24` | Integrate the Y rate. |
| `03:EF68` | `8D D9 00` | encoded | `00:D98D` | `03:EF67` | Update rate before movement. |
| `03:EFEF` | `8D D9 00` | encoded | `00:D98D` | `03:EFEE` | Update rate before movement. |
| `03:F088` | `6A DD 08` | encoded | `08:DD6A` | `03:F087` | Compare the current coordinates with $09DD and $09E0 to derive a direction. |
| `03:F143` | `59 D8 00` | encoded | `00:D859` | `03:F142` | Presentation tail shared by two chain states. |
| `80:CF35` | `2D D0` | `80` | `80:D02D` | `80:CF34` | Restricted family 1 iteration. |
| `80:CF3A` | `08 D0` | `80` | `80:D008` | `80:CF39` | Full family 1 iteration. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D008

Ordinary 40-slot update

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; Start the direct page at $1818.
80:D00D  16   8   TCD
80:D00E  16   8   SEP #$30
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip idle slots.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear presentation bit 7 before the update.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A             ; Double the slot ID into a byte offset. ID $1F gives $3E.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; $F653 + $3E reads bank $80 word $F772.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Walk by $20 bytes and stop before $1D18.
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Restricted update pass

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Skip free slots.
80:D039   8   8   BPL $80:D048      ; A positive active flag skips the controller.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Negative active flags take the same $F653 table.
80:D046   8   8   BRA $80:D050
```

### 80:D048

Restricted pass presentation and advance

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Only submit the skipped slot if +$0E still has bit 7 set.
80:D04C   8   8   JSL $00D859
80:D050   8   8   REP #$21
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020        ; Advance by the same $20 stride.
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 80:F772

Cross-bank bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F772   8   8   JSL $03ECBE       ; Enter bank $03 with the slot as DP and byte indexes.
80:F776   8   8   RTS               ; Return to the selected scan.
```

### 03:ECBE

Eight subtype entries

```asm
; Source    M   X   Instruction       Interpretation
03:ECBE   8   8   LDX $0B           ; +$0B is already the byte offset. No doubling or bounds check.
03:ECC0   8   8   JMP ($ECC3,X)     ; Read a word in bank $03 from $ECC3 + X.
```

### 03:ECD3

Subtype $00 state dispatch

```asm
; Source    M   X   Instruction       Interpretation
03:ECD3   8   8   LDX $01           ; Fetch the even state byte.
03:ECD5   8   8   JSR ($ECDB,X)
03:ECD8   8   8   JMP $F237         ; Test the shared cancellation byte after the local return.
```

### 03:ECE3

Subtype $00 setup

```asm
; Source    M   X   Instruction       Interpretation
03:ECE3   8   8   LDA #$02
03:ECE5   8   8   STA $01           ; Advance to $02.
03:ECE7   8   8   LDA #$08
03:ECE9   8   8   STA $12
03:ECEB   8   8   LDA $11
03:ECED   8   8   AND #$C0
03:ECEF   8   8   ORA $7F8345       ; Combine preserved orientation with the shared attribute byte.
03:ECF3   8   8   STA $11
03:ECF5   8   8   REP #$20
03:ECF7  16   8   LDA #$F900
03:ECFA  16   8   BIT $10           ; The V bit reads +$11 bit 6 in this 16-bit BIT.
03:ECFC  16   8   BVC $03:ED01
03:ECFE  16   8   LDA #$0700
03:ED01  16   8   STA $1A           ; Store -$700 if clear or +$700 if set.
03:ED03  16   8   STZ $1C           ; Clear both bytes at +$1C.
03:ED05  16   8   SEP #$20
03:ED07   8   8   LDA #$08
03:ED09   8   8   STA $1F
03:ED0B   8   8   STZ $1E           ; +$1F is $08 and +$1E is zero.
03:ED0D   8   8   LDA #$3E
03:ED0F   8   8   STA $16
03:ED11   8   8   LDA #$20
03:ED13   8   8   JSL $08C690       ; Select sequence $20.
03:ED17   8   8   RTS
```

### 03:ED18

Subtype $00 waits while tracking Y

```asm
; Source    M   X   Instruction       Interpretation
03:ED18   8   8   REP #$30
03:ED1A  16  16   LDX $02
03:ED1C  16  16   LDA $0008,X
03:ED1F  16  16   SEC
03:ED20  16  16   SBC #$0007
03:ED23  16  16   STA $08           ; Recompute Y from linked Y minus seven.
03:ED25  16  16   SEP #$30
03:ED27   8   8   LDA $7FCD91
03:ED2B   8   8   BNE $03:ED9B      ; A nonzero shared release byte here retires immediately.
03:ED2D   8   8   LDA $0C
03:ED2F   8   8   CMP $7FCD90       ; Matching +$0C to the shared ordinal enables state $04.
03:ED33   8   8   BNE $03:ED39
03:ED35   8   8   LDA #$04
03:ED37   8   8   STA $01
03:ED39   8   8   JSL $00D859       ; Submit even on the matching tick.
03:ED3D   8   8   RTS
```

### 03:ED3E

Subtype $00 active test

```asm
; Source    M   X   Instruction       Interpretation
03:ED3E   8   8   REP #$30
03:ED40  16  16   LDX $02
03:ED42  16  16   LDA $0008,X
03:ED45  16  16   SEC
03:ED46  16  16   SBC #$0007
03:ED49  16  16   STA $08           ; Follow the linked Y again before the auxiliary attempt.
03:ED4B  16  16   SEP #$30
03:ED4D   8   8   JSR $F242         ; Try the conditional secondary spawn.
03:ED50   8   8   LDA $7FCD91
03:ED54   8   8   BEQ $03:ED5E
03:ED56   8   8   STZ $1A           ; M is 8 here. Only the low byte at +$1A is cleared.
03:ED58   8   8   LDA #$06
03:ED5A   8   8   STA $01
03:ED5C   8   8   BRA $03:ED71      ; Switch to $06 and skip the move.
```

### 03:ED5E

Subtype $00 move and range check

```asm
; Source    M   X   Instruction       Interpretation
03:ED5E   8   8   JSL $00D9E3       ; Integrate the first motion component.
03:ED62   8   8   REP #$30
03:ED64  16  16   LDX $02
03:ED66  16  16   LDA $0008,X
03:ED69  16  16   SEC
03:ED6A  16  16   SBC #$0007
03:ED6D  16  16   STA $08           ; Restore the linked Y offset.
03:ED6F  16  16   SEP #$30
03:ED71   8   8   JSL $00D813
03:ED75   8   8   BCS $03:ED9B      ; Carry exits to the local retirement wrapper.
03:ED77   8   8   JSL $00D859
03:ED7B   8   8   RTS
```

### 03:ED7C

Subtype $00 final range

```asm
; Source    M   X   Instruction       Interpretation
03:ED7C   8   8   REP #$30
03:ED7E  16  16   LDX $02
03:ED80  16  16   LDA $0005,X
03:ED83  16  16   SEC
03:ED84  16  16   SBC $05           ; Compute linked X minus local X and negate if negative.
03:ED86  16  16   BPL $03:ED8C
03:ED88  16  16   EOR #$FFFF
03:ED8B  16  16   INC A
03:ED8C  16  16   CMP #$0012
03:ED8F  16  16   SEP #$30
03:ED91   8   8   BMI $03:ED9B      ; Test N from the word compare against $12 after SEP.
03:ED93   8   8   JSR $F242         ; If retained, attempt the auxiliary effect and submit with no local movement call.
03:ED96   8   8   JSL $00D859
03:ED9A   8   8   RTS
```

### 03:ED9B

Subtype $00 local remove

```asm
; Source    M   X   Instruction       Interpretation
03:ED9B   8   8   JSL $00DB5C       ; The caller still runs $F237 after this return.
03:ED9F   8   8   RTS
```

### 03:EDA0

Subtype $02 state dispatch and link guard

```asm
; Source    M   X   Instruction       Interpretation
03:EDA0   8   8   LDX $01
03:EDA2   8   8   JSR ($EDBA,X)     ; Four words precede the initializer.
03:EDA5   8   8   REP #$10
03:EDA7   8  16   LDX $02
03:EDA9   8  16   LDA $0002,X       ; Read only one byte at linked +$02.
03:EDAC   8  16   CMP #$06
03:EDAE   8  16   BEQ $03:EDB5      ; Value $06 bypasses local removal.
03:EDB0   8  16   SEP #$10
03:EDB2   8   8   JSR $EE83
03:EDB5   8   8   SEP #$10
03:EDB7   8   8   JMP $F237         ; Both paths still test cancellation.
```

### 03:EDC2

Subtype $02 setup

```asm
; Source    M   X   Instruction       Interpretation
03:EDC2   8   8   LDA #$02
03:EDC4   8   8   STA $01
03:EDC6   8   8   LDA #$08
03:EDC8   8   8   STA $12
03:EDCA   8   8   LDA $11
03:EDCC   8   8   AND #$C0
03:EDCE   8   8   ORA $7F8345       ; Preserve the top two attribute bits.
03:EDD2   8   8   STA $11
03:EDD4   8   8   REP #$20
03:EDD6  16   8   LDA #$F900
03:EDD9  16   8   BIT $10
03:EDDB  16   8   BVC $03:EDE0
03:EDDD  16   8   LDA #$0700
03:EDE0  16   8   STA $1A           ; Store signed $0700 magnitude as for subtype $00.
03:EDE2  16   8   REP #$10
03:EDE4  16  16   LDX $02
03:EDE6  16  16   LDA $0008,X
03:EDE9  16  16   SEC
03:EDEA  16  16   SBC #$0007
03:EDED  16  16   STA $08           ; Set linked Y minus seven once during setup.
03:EDEF  16  16   SEP #$30
03:EDF1   8   8   LDA #$08
03:EDF3   8   8   STA $1F
03:EDF5   8   8   STZ $1E
03:EDF7   8   8   LDA #$3E
03:EDF9   8   8   STA $16
03:EDFB   8   8   LDA #$20
03:EDFD   8   8   JSL $08C690       ; Select sequence $20.
03:EE01   8   8   RTS
```

### 03:EE02

Subtype $02 waits

```asm
; Source    M   X   Instruction       Interpretation
03:EE02   8   8   LDA $7FCD91
03:EE06   8   8   BNE $03:EE22      ; Nonzero release skips the ordinal and jumps into reversal.
03:EE08   8   8   LDA $0C
03:EE0A   8   8   CMP $7FCD90       ; Otherwise a matching ordinal enables $04.
03:EE0E   8   8   BNE $03:EE14
03:EE10   8   8   LDA #$04
03:EE12   8   8   STA $01
03:EE14   8   8   JSL $00D859
03:EE18   8   8   RTS
```

### 03:EE19

Subtype $02 active or reverse

```asm
; Source    M   X   Instruction       Interpretation
03:EE19   8   8   JSR $F242         ; Try the auxiliary spawn.
03:EE1C   8   8   LDA $7FCD91
03:EE20   8   8   BEQ $03:EE34      ; Continue motion on zero.
03:EE22   8   8   REP #$20
03:EE24  16   8   LDA $1A
03:EE26  16   8   EOR #$FFFF
03:EE29  16   8   INC A
03:EE2A  16   8   STA $1A           ; Negate both bytes at +$1A.
03:EE2C  16   8   SEP #$20
03:EE2E   8   8   LDA #$06
03:EE30   8   8   STA $01           ; Select $06 and skip motion on the reversal tick.
03:EE32   8   8   BRA $03:EE38
```

### 03:EE34

Subtype $02 movement

```asm
; Source    M   X   Instruction       Interpretation
03:EE34   8   8   JSL $00D9E3       ; Integrate the first component.
03:EE38   8   8   JSL $00D859       ; Reversal joins here for submission.
03:EE3C   8   8   RTS
```

### 03:EE60

Subtype $02 return

```asm
; Source    M   X   Instruction       Interpretation
03:EE60   8   8   REP #$30
03:EE62  16  16   LDX $02
03:EE64  16  16   LDA $0005,X
03:EE67  16  16   SEC
03:EE68  16  16   SBC $05           ; Compute absolute X difference in 16-bit arithmetic.
03:EE6A  16  16   BPL $03:EE70
03:EE6C  16  16   EOR #$FFFF
03:EE6F  16  16   INC A
03:EE70  16  16   CMP #$0012
03:EE73  16  16   SEP #$30
03:EE75   8   8   BMI $03:EE83      ; A negative result from comparing with $12 takes removal.
03:EE77   8   8   JSR $F242
03:EE7A   8   8   JSL $00D9E3       ; Retained slots move before submission.
03:EE7E   8   8   JSL $00D859
03:EE82   8   8   RTS
```

### 03:EE83

Subtype $02 local remove

```asm
; Source    M   X   Instruction       Interpretation
03:EE83   8   8   JSL $00DB5C       ; Called both from the state and from the link guard.
03:EE87   8   8   RTS
```

### 03:EE88

Subtype $04 state dispatch

```asm
; Source    M   X   Instruction       Interpretation
03:EE88   8   8   LDX $01
03:EE8A   8   8   JSR ($EE90,X)     ; Five 16-bit local words.
03:EE8D   8   8   JMP $F237         ; Cancellation runs after the state.
```

### 03:EE9A

Subtype $04 setup

```asm
; Source    M   X   Instruction       Interpretation
03:EE9A   8   8   LDA #$02
03:EE9C   8   8   STA $01
03:EE9E   8   8   LDA #$08
03:EEA0   8   8   STA $12
03:EEA2   8   8   LDA $11
03:EEA4   8   8   AND #$C0
03:EEA6   8   8   ORA $7F8345
03:EEAA   8   8   STA $11
03:EEAC   8   8   REP #$20
03:EEAE  16   8   LDA #$0700
03:EEB1  16   8   STA $1C           ; Seed Y rate $0700.
03:EEB3  16   8   SEP #$20
03:EEB5   8   8   STZ $1F
03:EEB7   8   8   STZ $1E           ; Zero +$1E and +$1F.
03:EEB9   8   8   LDA #$3E
03:EEBB   8   8   STA $16
03:EEBD   8   8   LDA #$21
03:EEBF   8   8   JSL $08C690       ; Select sequence $21.
03:EEC3   8   8   RTS
```

### 03:EEC4

Subtype $04 wait with two writers

```asm
; Source    M   X   Instruction       Interpretation
03:EEC4   8   8   REP #$10
03:EEC6   8  16   LDX $02
03:EEC8   8  16   LDA $0003,X
03:EECB   8  16   CMP #$10
03:EECD   8  16   BMI $03:EEDD      ; Test N after comparing linked +$03 to $10.
03:EECF   8  16   STZ $1C
03:EED1   8  16   STZ $1D
03:EED3   8  16   STZ $1F
03:EED5   8  16   LDA #$40
03:EED7   8  16   STA $1E           ; The path through here clears +$1C and writes +$1E = $40.
03:EED9   8  16   LDA #$08
03:EEDB   8  16   STA $01           ; Schedule $08.
03:EEDD   8  16   SEP #$10
03:EEDF   8   8   LDA $0C
03:EEE1   8   8   CMP $7FCD90
03:EEE5   8   8   BNE $03:EEEB
03:EEE7   8   8   LDA #$04
03:EEE9   8   8   STA $01           ; An ordinal match later in the same update overwrites that choice with $04.
03:EEEB   8   8   JSL $00D859
03:EEEF   8   8   RTS
```

### 03:EEF0

Subtype $04 active test

```asm
; Source    M   X   Instruction       Interpretation
03:EEF0   8   8   REP #$10
03:EEF2   8  16   LDX $02
03:EEF4   8  16   LDA $0003,X
03:EEF7   8  16   CMP #$10
03:EEF9   8  16   BMI $03:EF09      ; Repeat the linked threshold check.
03:EEFB   8  16   STZ $1C
03:EEFD   8  16   STZ $1D
03:EEFF   8  16   STZ $1F
03:EF01   8  16   LDA #$40
03:EF03   8  16   STA $1E
03:EF05   8  16   LDA #$08
03:EF07   8  16   STA $01           ; Schedule $08 on N clear.
03:EF09   8  16   SEP #$10
03:EF0B   8   8   LDA $7FCD91
03:EF0F   8   8   BEQ $03:EF24      ; A zero release byte takes movement.
03:EF11   8   8   REP #$20
03:EF13  16   8   LDA #$0200
03:EF16  16   8   STA $1C           ; A release instead writes +$1C = $0200.
03:EF18  16   8   LDA $08
03:EF1A  16   8   STA $1A           ; Save current Y for state $06.
03:EF1C  16   8   SEP #$20
03:EF1E   8   8   LDA #$06
03:EF20   8   8   STA $01           ; This last write wins over the earlier $08.
03:EF22   8   8   BRA $03:EF28
```

### 03:EF24

Subtype $04 active move

```asm
; Source    M   X   Instruction       Interpretation
03:EF24   8   8   JSL $00DA02       ; Subtract the Y rate through $00DA02.
03:EF28   8   8   JSL $00D859       ; Release joins here.
03:EF2C   8   8   RTS
```

### 03:EF2D

Subtype $04 hold

```asm
; Source    M   X   Instruction       Interpretation
03:EF2D   8   8   REP #$10
03:EF2F   8  16   LDX $02
03:EF31   8  16   LDA $0003,X
03:EF34   8  16   CMP #$10
03:EF36   8  16   BMI $03:EF46      ; Sample linked +$03 before the Y comparison.
03:EF38   8  16   STZ $1C
03:EF3A   8  16   STZ $1D
03:EF3C   8  16   STZ $1F
03:EF3E   8  16   LDA #$40
03:EF40   8  16   STA $1E
03:EF42   8  16   LDA #$08
03:EF44   8  16   STA $01           ; Queue $08 with the new rate and acceleration.
03:EF46   8  16   REP #$20
03:EF48  16  16   LDX $02
03:EF4A  16  16   LDA $0008,X
03:EF4D  16  16   SEC
03:EF4E  16  16   SBC #$001C
03:EF51  16  16   CMP $1A           ; Compare linked Y minus $1C against the saved Y.
03:EF53  16  16   BPL $03:EF58
03:EF55  16  16   SEP #$30
03:EF57   8   8   RTS               ; N set skips local presentation.
```

### 03:EF58

Subtype $04 restore

```asm
; Source    M   X   Instruction       Interpretation
03:EF58  16  16   LDA $1A
03:EF5A  16  16   STA $08           ; Copy saved Y back before submission.
03:EF5C  16  16   SEP #$30
03:EF5E   8   8   JSL $00D859
03:EF62   8   8   RTS
```

### 03:EF63

Subtype $04 last phase

```asm
; Source    M   X   Instruction       Interpretation
03:EF63   8   8   STZ $1A
03:EF65   8   8   STZ $1B
03:EF67   8   8   JSL $00D98D       ; Clear both X rate bytes and invoke the accelerated step.
03:EF6B   8   8   REP #$30
03:EF6D  16  16   LDX $02
03:EF6F  16  16   LDA $0008,X
03:EF72  16  16   SEC
03:EF73  16  16   SBC #$001C
03:EF76  16  16   CMP $08
03:EF78  16  16   BMI $03:EF81      ; N set on linked Y minus $1C compared to local Y takes retirement.
03:EF7A  16  16   SEP #$30
03:EF7C   8   8   JSL $00D859
03:EF80   8   8   RTS
```

### 03:EF81

Subtype $04 local remove

```asm
; Source    M   X   Instruction       Interpretation
03:EF81  16  16   SEP #$30
03:EF83   8   8   JSL $00DB5C       ; Restore byte widths before clearing the slot.
03:EF87   8   8   RTS
```

### 03:EF88

Subtype $06 state dispatch

```asm
; Source    M   X   Instruction       Interpretation
03:EF88   8   8   LDX $01
03:EF8A   8   8   JMP ($EF8D,X)     ; Tail dispatch without the $F237 postlude.
```

### 03:EF93

Subtype $06 setup

```asm
; Source    M   X   Instruction       Interpretation
03:EF93   8   8   LDA #$02
03:EF95   8   8   STA $01
03:EF97   8   8   LDA #$08
03:EF99   8   8   STA $12
03:EF9B   8   8   LDA $11
03:EF9D   8   8   AND #$C0
03:EF9F   8   8   ORA $7F8345
03:EFA3   8   8   STA $11
03:EFA5   8   8   REP #$20
03:EFA7  16   8   STZ $1A           ; Clear X rate.
03:EFA9  16   8   LDA #$FE00
03:EFAC  16   8   STA $1C           ; Seed -$0200 for Y.
03:EFAE  16   8   SEP #$20
03:EFB0   8   8   STZ $1F
03:EFB2   8   8   STZ $1E
03:EFB4   8   8   LDA #$3E
03:EFB6   8   8   STA $16
03:EFB8   8   8   LDA #$21
03:EFBA   8   8   JSL $08C690       ; Select sequence $21.
03:EFBE   8   8   RTL
```

### 03:EFBF

Subtype $06 wait

```asm
; Source    M   X   Instruction       Interpretation
03:EFBF   8   8   LDA $0C
03:EFC1   8   8   CMP $7FCD90       ; Match the local ordinal to $7FCD90.
03:EFC5   8   8   BNE $03:EFCB
03:EFC7   8   8   LDA #$04
03:EFC9   8   8   STA $01           ; Switch to $04 on equality.
03:EFCB   8   8   JML $00D859       ; Submit in either case.
```

### 03:EFCF

Subtype $06 motion

```asm
; Source    M   X   Instruction       Interpretation
03:EFCF   8   8   REP #$30
03:EFD1  16  16   LDX $02
03:EFD3  16  16   LDA $0008,X
03:EFD6  16  16   SEC
03:EFD7  16  16   SBC #$001C
03:EFDA  16  16   CMP $08
03:EFDC  16  16   BMI $03:EFF6      ; Retire if linked Y minus $1C compared to local Y sets N.
03:EFDE  16  16   LDA $7FCD91
03:EFE2  16  16   AND #$00FF        ; Read a word but test only the low release byte.
03:EFE5  16  16   BEQ $03:EFEC
03:EFE7  16  16   LDA #$FA00
03:EFEA  16  16   STA $1C           ; Force Y rate -$0600 on release.
03:EFEC  16  16   SEP #$30
03:EFEE   8   8   JSL $00D98D       ; Advance before submission.
03:EFF2   8   8   JML $00D859
```

### 03:EFF6

Subtype $06 remove

```asm
; Source    M   X   Instruction       Interpretation
03:EFF6  16  16   SEP #$30
03:EFF8   8   8   JML $00DB5C       ; Clear the slot after restoring byte widths.
```

### 03:EFFC

Subtype $08 chain dispatch

```asm
; Source    M   X   Instruction       Interpretation
03:EFFC   8   8   LDX $01
03:EFFE   8   8   JMP ($F001,X)     ; Four states include a direct presentation tail and explicit teardown.
```

### 03:F009

Subtype $08 initialize and extend

```asm
; Source    M   X   Instruction       Interpretation
03:F009   8   8   LDA #$02
03:F00B   8   8   STA $01
03:F00D   8   8   LDA #$3E
03:F00F   8   8   STA $16
03:F011   8   8   LDA #$08
03:F013   8   8   STA $12
03:F015   8   8   LDA $11
03:F017   8   8   AND #$C0
03:F019   8   8   ORA $7F8345
03:F01D   8   8   STA $11
03:F01F   8   8   REP #$20
03:F021  16   8   LDA $05
03:F023  16   8   STA $1A           ; Save the initial X and Y words at +$1A and +$1C.
03:F025  16   8   LDA $08
03:F027  16   8   STA $1C
03:F029  16   8   SEP #$20
03:F02B   8   8   LDX $1E
03:F02D   8   8   LDA $EA59,X       ; Index a sequence by +$1E using the data bank.
03:F030   8   8   JSL $08C690
03:F034   8   8   LDX $1E
03:F036   8   8   LDA $11
03:F038   8   8   AND #$3F
03:F03A   8   8   ORA $EA5A,X       ; Merge flags from the following byte.
03:F03D   8   8   STA $11
03:F03F   8   8   LDA $0C
03:F041   8   8   CMP #$02
03:F043   8   8   BEQ $03:F082      ; Ordinal two skips allocation and switches to $04.
03:F045   8   8   REP #$10
03:F047   8  16   JSL $00DA97
03:F04B   8  16   BNE $03:F07F      ; On failure leave state $02 without writing a next pointer here.
03:F04D   8  16   INC $0000,X
03:F050   8  16   LDA #$1F
03:F052   8  16   STA $000A,X       ; Claim another $1F slot only on success.
03:F055   8  16   LDA #$08
03:F057   8  16   STA $000B,X       ; Repeat subtype $08.
03:F05A   8  16   LDA $18
03:F05C   8  16   STA $0018,X
03:F05F   8  16   LDA $11
03:F061   8  16   STA $0011,X
03:F064   8  16   REP #$20
03:F066  16  16   LDA $05
03:F068  16  16   STA $0005,X
03:F06B  16  16   LDA $08
03:F06D  16  16   STA $0008,X
03:F070  16  16   SEP #$20
03:F072   8  16   LDA $1E
03:F074   8  16   STA $001E,X       ; Inherit the direction offset.
03:F077   8  16   LDA $0C
03:F079   8  16   INC A
03:F07A   8  16   STA $000C,X       ; Store the incremented ordinal.
03:F07D   8  16   STX $02           ; Set the current slot link to the new child.
03:F07F   8  16   SEP #$10
03:F081   8   8   RTL
```

### 03:F082

Subtype $08 end link

```asm
; Source    M   X   Instruction       Interpretation
03:F082   8   8   LDA #$04
03:F084   8   8   STA $01           ; The third member uses state $04.
03:F086   8   8   RTL
```

### 03:F087

Subtype $08 choose relative direction

```asm
; Source    M   X   Instruction       Interpretation
03:F087   8   8   JSL $08DD6A
03:F08B   8   8   AND #$FE          ; Mask off bit zero and multiply by four in A8.
03:F08D   8   8   ASL A
03:F08E   8   8   ASL A
03:F08F   8   8   STA $0000
03:F092   8   8   REP #$10
03:F094   8  16   LDY $02
03:F096   8  16   LDA $001E,Y
03:F099   8  16   SEC
03:F09A   8  16   SBC $0000
03:F09D   8  16   BEQ $03:F0D1      ; If linked +$1E equals that target skip the direction refresh.
03:F09F   8  16   AND #$7F
03:F0A1   8  16   CMP #$40          ; Compare the difference modulo $80 to $40.
03:F0A3   8  16   BPL $03:F0B1
03:F0A5   8  16   LDA $001E,Y
03:F0A8   8  16   SEC
03:F0A9   8  16   SBC #$08
03:F0AB   8  16   AND #$7F
03:F0AD   8  16   STA $1E           ; Set local offset to linked offset minus eight modulo $80.
03:F0AF   8  16   BRA $03:F0BB
```

### 03:F0B1

Subtype $08 alternate direction

```asm
; Source    M   X   Instruction       Interpretation
03:F0B1   8  16   LDA $001E,Y
03:F0B4   8  16   CLC
03:F0B5   8  16   ADC #$08
03:F0B7   8  16   AND #$7F
03:F0B9   8  16   STA $1E           ; Set local offset to linked offset plus eight modulo $80.
03:F0BB   8  16   SEP #$10
03:F0BD   8   8   LDX $1E
03:F0BF   8   8   LDA $EA59,X       ; Refresh the selected sequence.
03:F0C2   8   8   JSL $08C690
03:F0C6   8   8   LDX $1E
03:F0C8   8   8   LDA $11
03:F0CA   8   8   AND #$3F
03:F0CC   8   8   ORA $EA5A,X       ; Merge the row attribute byte.
03:F0CF   8   8   STA $11
```

### 03:F0D1

Subtype $08 align the linked coordinates

```asm
; Source    M   X   Instruction       Interpretation
03:F0D1   8   8   REP #$30          ; Force 16-bit registers on both incoming paths.
03:F0D3  16  16   LDY $02
03:F0D5  16  16   LDA $1E
03:F0D7  16  16   AND #$00FF
03:F0DA  16  16   TAX
03:F0DB  16  16   LDA $EA5B,X       ; Index by local offset.
03:F0DE  16  16   AND #$00FF
03:F0E1  16  16   BIT $EA5A,X       ; BIT of the preceding word tests bit 6 of the displacement via V.
03:F0E4  16  16   BVC $03:F0E9
03:F0E6  16  16   ORA #$FF00
03:F0E9  16  16   EOR #$FFFF
03:F0EC  16  16   INC A
03:F0ED  16  16   CLC
03:F0EE  16  16   ADC $0005,Y
03:F0F1  16  16   STA $05           ; Store linked X minus the extended local row byte.
03:F0F3  16  16   LDA $EA5C,X
03:F0F6  16  16   AND #$00FF
03:F0F9  16  16   BIT $EA5B,X
03:F0FC  16  16   BVC $03:F101
03:F0FE  16  16   ORA #$FF00
03:F101  16  16   EOR #$FFFF
03:F104  16  16   INC A
03:F105  16  16   CLC
03:F106  16  16   ADC $0008,Y
03:F109  16  16   STA $08           ; Repeat for Y.
03:F10B  16  16   LDA $001E,Y       ; Now index by the linked direction.
03:F10E  16  16   AND #$00FF
03:F111  16  16   TAX
03:F112  16  16   LDA $EA5D,X       ; Use row offsets four and five for a second adjustment.
03:F115  16  16   AND #$00FF
03:F118  16  16   BIT $EA5C,X
03:F11B  16  16   BVC $03:F120
03:F11D  16  16   ORA #$FF00
03:F120  16  16   EOR #$FFFF
03:F123  16  16   INC A
03:F124  16  16   CLC
03:F125  16  16   ADC $05
03:F127  16  16   STA $05           ; Subtract the linked X offset from the intermediate X.
03:F129  16  16   LDA $EA5E,X
03:F12C  16  16   AND #$00FF
03:F12F  16  16   BIT $EA5D,X
03:F132  16  16   BVC $03:F137
03:F134  16  16   ORA #$FF00
03:F137  16  16   EOR #$FFFF
03:F13A  16  16   INC A
03:F13B  16  16   CLC
03:F13C  16  16   ADC $08
03:F13E  16  16   STA $08           ; Subtract the linked Y offset from the intermediate Y.
03:F140  16  16   SEP #$30
```

### 03:F142

Subtype $08 presentation

```asm
; Source    M   X   Instruction       Interpretation
03:F142   8   8   JML $00D859       ; State $04 enters directly here to submit.
```

### 03:F146

Subtype $08 propagate retirement

```asm
; Source    M   X   Instruction       Interpretation
03:F146   8   8   LDA $0C
03:F148   8   8   CMP #$02
03:F14A   8   8   BEQ $03:F159      ; Ordinal two takes the counter branch.
03:F14C   8   8   REP #$10
03:F14E   8  16   LDX $02
03:F150   8  16   LDA #$06
03:F152   8  16   STA $0001,X       ; Write state $06 to the next slot before retiring.
03:F155   8  16   SEP #$10
03:F157   8   8   BRA $03:F162
```

### 03:F159

Subtype $08 terminal retirement

```asm
; Source    M   X   Instruction       Interpretation
03:F159   8   8   LDA $7FCD92
03:F15D   8   8   DEC A
03:F15E   8   8   STA $7FCD92       ; Decrement the shared count in 8-bit arithmetic with no saturation.
03:F162   8   8   JML $00DB5C       ; Both paths clear the current slot.
```

### 03:F166

Subtype $0A one-time setup

```asm
; Source    M   X   Instruction       Interpretation
03:F166   8   8   LDA $01
03:F168   8   8   BNE $03:F18A
03:F16A   8   8   INC $01           ; Use a nonzero latch rather than a table offset.
03:F16C   8   8   LDA $7F8246
03:F170   8   8   STZ $18           ; Despite the prior load, write zero to +$18.
03:F172   8   8   LDA $11
03:F174   8   8   AND #$C0
03:F176   8   8   ORA $7F8346
03:F17A   8   8   STA $11
03:F17C   8   8   LDA #$3E
03:F17E   8   8   STA $16
03:F180   8   8   LDA #$25
03:F182   8   8   JSL $08C690       ; Start sequence $25 with group $3E.
03:F186   8   8   LDA #$02
03:F188   8   8   STA $12
03:F18A   8   8   LDA $0F
03:F18C   8   8   BPL $03:F192      ; Nonnegative +$0F keeps the slot.
03:F18E   8   8   JML $00DB5C       ; Negative takes removal.
```

### 03:F192

Subtype $0A advance

```asm
; Source    M   X   Instruction       Interpretation
03:F192   8   8   JSL $08C673       ; Update before submitting.
03:F196   8   8   JML $00D859
```

### 03:F19A

Subtype $0C setup and link test

```asm
; Source    M   X   Instruction       Interpretation
03:F19A   8   8   LDA $01
03:F19C   8   8   BNE $03:F1C1
03:F19E   8   8   INC $01           ; Latch the first update.
03:F1A0   8   8   LDA $7F8246
03:F1A4   8   8   STZ $18           ; The earlier load does not populate +$18.
03:F1A6   8   8   LDA $11
03:F1A8   8   8   AND #$C0
03:F1AA   8   8   ORA $7F8346
03:F1AE   8   8   CLC
03:F1AF   8   8   ADC #$04          ; Add four to the merged attribute.
03:F1B1   8   8   STA $11
03:F1B3   8   8   LDA #$3E
03:F1B5   8   8   STA $16
03:F1B7   8   8   LDA #$28
03:F1B9   8   8   JSL $08C690       ; Select sequence $28.
03:F1BD   8   8   LDA #$00
03:F1BF   8   8   STA $12
03:F1C1   8   8   REP #$30
03:F1C3  16  16   LDX $02
03:F1C5  16  16   LDA $0000,X       ; Read both active and state bytes at the link.
03:F1C8  16  16   BEQ $03:F1DE      ; A zero word jumps to removal with word widths.
```

### 03:F1CA

Subtype $0C mirror and test

```asm
; Source    M   X   Instruction       Interpretation
03:F1CA  16  16   LDA $0005,X
03:F1CD  16  16   STA $05           ; Copy linked X.
03:F1CF  16  16   LDA $0008,X
03:F1D2  16  16   STA $08           ; Copy linked Y.
03:F1D4  16  16   SEP #$30
03:F1D6   8   8   LDA $7FCD94
03:F1DA   8   8   CMP #$02
03:F1DC   8   8   BEQ $03:F1E4      ; Exactly $02 keeps this linked slot.
```

### 03:F1DE

Subtype $0C remove

```asm
; Source    M   X   Instruction       Interpretation
03:F1DE  16  16   SEP #$30          ; Both a word-width failed link test and a byte-width failed phase test arrive here.
03:F1E0   8   8   JML $00DB5C       ; Clear this slot.
```

### 03:F1E4

Subtype $0C advance

```asm
; Source    M   X   Instruction       Interpretation
03:F1E4   8   8   JSL $08C673       ; Update and submit only after both guards.
03:F1E8   8   8   JML $00D859
```

### 03:F1EC

Subtype $0E state dispatch

```asm
; Source    M   X   Instruction       Interpretation
03:F1EC   8   8   LDX $01
03:F1EE   8   8   JMP ($F1F1,X)     ; Three words select initialization, waiting and the last phase.
```

### 03:F1F7

Subtype $0E setup

```asm
; Source    M   X   Instruction       Interpretation
03:F1F7   8   8   LDA #$02
03:F1F9   8   8   STA $01
03:F1FB   8   8   LDA $7F8245
03:F1FF   8   8   STA $18           ; Here +$18 does receive the shared byte.
03:F201   8   8   LDA #$3E
03:F203   8   8   STA $16
03:F205   8   8   LDA #$19
03:F207   8   8   JSL $08C690       ; Start sequence $19.
03:F20B   8   8   LDA #$04
03:F20D   8   8   STA $12           ; Fall through to state $02 on the first update.
```

### 03:F20F

Subtype $0E wait

```asm
; Source    M   X   Instruction       Interpretation
03:F20F   8   8   LDA $7FCD94
03:F213   8   8   BNE $03:F21F      ; Any nonzero value leaves the slot waiting.
03:F215   8   8   LDA #$04
03:F217   8   8   STA $01           ; Zero advances to $04.
03:F219   8   8   LDA #$1C
03:F21B   8   8   JSL $08C690       ; Replace the sequence with $1C before submission.
03:F21F   8   8   JML $00D859
```

### 03:F223

Subtype $0E last phase

```asm
; Source    M   X   Instruction       Interpretation
03:F223   8   8   LDA $7FCD94
03:F227   8   8   BEQ $03:F22B      ; Zero keeps the actor.
03:F229   8   8   BPL $03:F233      ; A positive phase takes retirement. Negative values still advance and submit.
03:F22B   8   8   JSL $08C673
03:F22F   8   8   JML $00D859
```

### 03:F233

Subtype $0E remove

```asm
; Source    M   X   Instruction       Interpretation
03:F233   8   8   JML $00DB5C       ; Tail call to clear the slot.
```

### 03:F237

Common cancellation after subtypes $00, $02 and $04

```asm
; Source    M   X   Instruction       Interpretation
03:F237   8   8   LDA $7FCD93
03:F23B   8   8   BEQ $03:F241      ; Zero returns normally.
03:F23D   8   8   JML $00DB5C       ; Any other value clears the slot after the state handler.
```

### 03:F241

Return to bridge

```asm
; Source    M   X   Instruction       Interpretation
03:F241   8   8   RTL               ; Return across banks to $80F776.
```

### 03:F242

Conditional secondary allocation

```asm
; Source    M   X   Instruction       Interpretation
03:F242   8   8   LDA $7FCD94
03:F246   8   8   CMP #$02
03:F248   8   8   BNE $03:F2A2      ; Require shared phase $02.
03:F24A   8   8   JSL $08CB42
03:F24E   8   8   AND #$07
03:F250   8   8   BNE $03:F2A2      ; Require all three low bits of the helper result to be zero.
03:F252   8   8   JSL $00DB1C       ; This allocator uses a different pool and returns a 16-bit X.
```

### 03:F256

Initialize secondary slot

```asm
; Source    M   X   Instruction       Interpretation
03:F256   8  16   BNE $03:F2A2      ; Failure simply restores byte indexes.
03:F258   8  16   DEC $0000,X       ; Decrement the free flag to $FF.
03:F25B   8  16   LDA #$10
03:F25D   8  16   STA $000A,X       ; ID $10 belongs to this separate $40-byte pool.
03:F260   8  16   LDA #$0C
03:F262   8  16   STA $000B,X       ; Set parameter $0C.
03:F265   8  16   LDA $11
03:F267   8  16   STA $0011,X
03:F26A   8  16   REP #$20
03:F26C  16  16   LDA $05
03:F26E  16  16   STA $0005,X
03:F271  16  16   JSL $08CB42
03:F275  16  16   AND #$0001
03:F278  16  16   BEQ $03:F28E      ; Use bit zero of the next helper result to pick the vertical offset.
03:F27A  16  16   LDA $0010,X
03:F27D  16  16   AND #$7FFF
03:F280  16  16   STA $0010,X       ; Clear bit 7 at child +$11.
03:F283  16  16   LDA $08
03:F285  16  16   CLC
03:F286  16  16   ADC #$0004
03:F289  16  16   STA $0008,X       ; Place the child four units below.
03:F28C  16  16   BRA $03:F2A0
```

### 03:F28E

Opposite secondary offset

```asm
; Source    M   X   Instruction       Interpretation
03:F28E  16  16   LDA $0010,X
03:F291  16  16   ORA #$8000
03:F294  16  16   STA $0010,X       ; Set child +$11 bit 7.
03:F297  16  16   LDA $08
03:F299  16  16   SEC
03:F29A  16  16   SBC #$0004
03:F29D  16  16   STA $0008,X       ; Copy parent Y minus four.
03:F2A0  16  16   SEP #$20
03:F2A2   8  16   SEP #$10          ; Both early exits and initialized paths restore byte indexes.
03:F2A4   8   8   RTS
```

### 00:DB1C

Secondary pool lookup

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Scan eight $40-byte slots from $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; A free word takes the common Z-set return.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Exhaustion returns one.
00:DB35   8  16   RTL
```

### 00:DA97

Family 1 lookup

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30
00:DA99  16  16   LDX #$1818        ; Begin at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; The first zero word wins.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Stop at $1D18 exclusive.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Exhaustion returns A8 equal to one and leaves X16.
00:DAB0   8  16   RTL
```

### 00:DAFF

Allocation found

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z, preserving the word index.
00:DB01   8  16   RTL
```

### 00:DB5C

Slot teardown

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear two bytes including the state.
00:DB60  16   8   STZ $02           ; Clear the link word.
00:DB62  16   8   STZ $0E           ; Clear the presentation and status bytes.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 03:DB13

Bank $03 creates the first chain member

```asm
; Source    M   X   Instruction       Interpretation
03:DB13   8   8   LDA #$06
03:DB15   8   8   STA $01           ; Write owner state $06 before requesting space.
03:DB17   8   8   REP #$10
03:DB19   8  16   JSL $00DA97
03:DB1D   8  16   BNE $03:DB4E      ; A failed request leaves that state in place.
03:DB1F   8  16   INC $0000,X
03:DB22   8  16   LDA #$1F
03:DB24   8  16   STA $000A,X
03:DB27   8  16   LDA #$08
03:DB29   8  16   STA $000B,X       ; Set subtype $08.
03:DB2C   8  16   LDA $18
03:DB2E   8  16   STA $0018,X
03:DB31   8  16   LDA $11
03:DB33   8  16   STA $0011,X
03:DB36   8  16   REP #$20
03:DB38  16  16   LDA $05
03:DB3A  16  16   STA $0005,X
03:DB3D  16  16   LDA $08
03:DB3F  16  16   STA $0008,X
03:DB42  16  16   SEP #$20
03:DB44   8  16   LDA $37
03:DB46   8  16   STA $001E,X       ; Seed the row offset from owner +$37.
03:DB49   8  16   STZ $000C,X       ; Zero the first ordinal.
03:DB4C   8  16   STX $38           ; Store the first link at owner +$38.
03:DB4E   8  16   SEP #$10
03:DB50   8   8   RTS
```

### 04:9B5C

Bank $04 subtype $06 fan-out

```asm
; Source    M   X   Instruction       Interpretation
04:9B5C   8  16   LDA #$00
04:9B5E   8  16   STA $7FCD90       ; Reset the shared cursor.
04:9B62   8  16   JSL $00DA97
04:9B66   8  16   BNE $04:9BAD      ; The first failed allocation exits the loop.
04:9B68   8  16   INC $0000,X
04:9B6B   8  16   LDA #$1F
04:9B6D   8  16   STA $000A,X
04:9B70   8  16   LDA #$06
04:9B72   8  16   STA $000B,X       ; Set subtype $06.
04:9B75   8  16   LDA $18
04:9B77   8  16   STA $0018,X
04:9B7A   8  16   LDA $11
04:9B7C   8  16   STA $0011,X
04:9B7F   8  16   REP #$20
04:9B81  16  16   LDA #$0007
04:9B84  16  16   CLC
04:9B85  16  16   ADC $05
04:9B87  16  16   STA $0005,X       ; Write X plus seven.
04:9B8A  16  16   LDA $08
04:9B8C  16  16   SEC
04:9B8D  16  16   SBC #$001C
04:9B90  16  16   STA $0008,X       ; Write Y minus $1C.
04:9B93  16  16   TDC
04:9B94  16  16   STA $0002,X       ; TDC supplies the link word.
04:9B97  16  16   SEP #$20
04:9B99   8  16   LDA $7FCD90
04:9B9D   8  16   STA $000C,X       ; Assign the old ordinal.
04:9BA0   8  16   LDA $7FCD90
04:9BA4   8  16   INC A
04:9BA5   8  16   STA $7FCD90
04:9BA9   8  16   CMP #$0B          ; Stop after eleven successes.
04:9BAB   8  16   BNE $04:9B62
04:9BAD   8  16   STZ $39
04:9BAF   8  16   RTS
```

### 04:9FB3

Bank $04 subtype $00 fan-out

```asm
; Source    M   X   Instruction       Interpretation
04:9FB3   8  16   LDA #$00
04:9FB5   8  16   STA $7FCD90       ; Start the count at zero.
04:9FB9   8  16   JSL $00DA97
04:9FBD   8  16   BNE $04:A000      ; Retain the partial group on failure.
04:9FBF   8  16   INC $0000,X
04:9FC2   8  16   LDA #$1F
04:9FC4   8  16   STA $000A,X
04:9FC7   8  16   STZ $000B,X       ; Write subtype zero.
04:9FCA   8  16   LDA $18
04:9FCC   8  16   STA $0018,X
04:9FCF   8  16   LDA $11
04:9FD1   8  16   STA $0011,X
04:9FD4   8  16   REP #$20
04:9FD6  16  16   LDA #$FFE6
04:9FD9  16  16   BIT $10
04:9FDB  16  16   BVC $04:9FE0
04:9FDD  16  16   LDA #$001A
04:9FE0  16  16   CLC
04:9FE1  16  16   ADC $05
04:9FE3  16  16   STA $0005,X       ; Write X minus or plus $1A according to +$11 bit 6.
04:9FE6  16  16   TDC
04:9FE7  16  16   STA $0002,X       ; Store the owner address.
04:9FEA  16  16   SEP #$20
04:9FEC   8  16   LDA $7FCD90
04:9FF0   8  16   STA $000C,X       ; Write the ordinal.
04:9FF3   8  16   LDA $7FCD90
04:9FF7   8  16   INC A
04:9FF8   8  16   STA $7FCD90
04:9FFC   8  16   CMP #$0B          ; Eleven successes finish the group.
04:9FFE   8  16   BNE $04:9FB9
04:A000   8  16   SEP #$10
04:A002   8   8   RTS
```

### 04:A1F2

Bank $04 subtype $02 gate

```asm
; Source    M   X   Instruction       Interpretation
04:A1F2   8   8   BIT $0F
04:A1F4   8   8   BVC $04:A24B      ; A clear animation marker skips allocation.
04:A1F6   8   8   LDA #$06
04:A1F8   8   8   STA $03           ; Set the owner substate before attempting the group.
04:A1FA   8   8   LDA #$00
04:A1FC   8   8   STA $7FCD90       ; Clear the shared cursor.
04:A200   8   8   JSL $00DA97       ; First free-slot search.
```

### 04:A204

Bank $04 subtype $02 claim

```asm
; Source    M   X   Instruction       Interpretation
04:A204   8  16   BNE $04:A249      ; The allocator returns X16. A failed search ends the group.
04:A206   8  16   INC $0000,X
04:A209   8  16   LDA #$1F
04:A20B   8  16   STA $000A,X
04:A20E   8  16   LDA #$02
04:A210   8  16   STA $000B,X       ; Set subtype $02.
```

### 04:A213

Bank $04 subtype $02 fan-out

```asm
; Source    M   X   Instruction       Interpretation
04:A213   8  16   LDA $18
04:A215   8  16   STA $0018,X
04:A218   8  16   LDA $11
04:A21A   8  16   STA $0011,X
04:A21D   8  16   REP #$20
04:A21F  16  16   LDA #$FFE6
04:A222  16  16   BIT $10
04:A224  16  16   BVC $04:A229
04:A226  16  16   LDA #$001A
04:A229  16  16   CLC
04:A22A  16  16   ADC $05
04:A22C  16  16   STA $0005,X       ; Use the same signed X offset as $00.
04:A22F  16  16   TDC
04:A230  16  16   STA $0002,X       ; Copy the owner link.
04:A233  16  16   SEP #$20
04:A235   8  16   LDA $7FCD90
04:A239   8  16   STA $000C,X       ; Publish the ordinal.
04:A23C   8  16   LDA $7FCD90
04:A240   8  16   INC A
04:A241   8  16   STA $7FCD90
04:A245   8  16   CMP #$0A          ; Limit this group to ten successes.
04:A247   8  16   BNE $04:A200
04:A249   8  16   SEP #$10          ; Exhaustion joins the completion path.
04:A24B   8   8   JSL $08C673
04:A24F   8   8   RTS
```

### 04:A2FF

Bank $04 subtype $04 fan-out

```asm
; Source    M   X   Instruction       Interpretation
04:A2FF   8  16   LDA #$00
04:A301   8  16   STA $7FCD90       ; Reset the shared ordinal.
04:A305   8  16   JSL $00DA97
04:A309   8  16   BNE $04:A357      ; Stop immediately if the pool is full.
04:A30B   8  16   INC $0000,X
04:A30E   8  16   LDA #$1F
04:A310   8  16   STA $000A,X
04:A313   8  16   LDA #$04
04:A315   8  16   STA $000B,X       ; Write subtype $04.
04:A318   8  16   LDA $18
04:A31A   8  16   STA $0018,X
04:A31D   8  16   LDA $11
04:A31F   8  16   STA $0011,X
04:A322   8  16   REP #$20
04:A324  16  16   LDA #$0007
04:A327  16  16   BIT $10
04:A329  16  16   BVC $04:A32E
04:A32B  16  16   LDA #$FFF9
04:A32E  16  16   CLC
04:A32F  16  16   ADC $05
04:A331  16  16   STA $0005,X       ; Owner X plus or minus seven.
04:A334  16  16   LDA $08
04:A336  16  16   SEC
04:A337  16  16   SBC #$0026
04:A33A  16  16   STA $0008,X       ; Owner Y minus $26.
04:A33D  16  16   TDC
04:A33E  16  16   STA $0002,X       ; Store the owner address.
04:A341  16  16   SEP #$20
04:A343   8  16   LDA $7FCD90
04:A347   8  16   STA $000C,X       ; Save the preincrement ordinal.
04:A34A   8  16   LDA $7FCD90
04:A34E   8  16   INC A
04:A34F   8  16   STA $7FCD90
04:A353   8  16   CMP #$0B          ; Stop at eleven successful writes.
04:A355   8  16   BNE $04:A305
```

### 04:A57A

Bank $04 subtype $0A spawn

```asm
; Source    M   X   Instruction       Interpretation
04:A57A   8   8   REP #$10
04:A57C   8  16   JSL $00DA97
04:A580   8  16   BNE $04:A5A5      ; Failure skips both the slot writes and clearing $00CA.
04:A582   8  16   INC $0000,X
04:A585   8  16   LDA #$1F
04:A587   8  16   STA $000A,X
04:A58A   8  16   LDA #$0A
04:A58C   8  16   STA $000B,X       ; Store subtype $0A.
04:A58F   8  16   LDA $11
04:A591   8  16   STA $0011,X
04:A594   8  16   REP #$20
04:A596  16  16   LDA $05
04:A598  16  16   STA $0005,X
04:A59B  16  16   LDA $08
04:A59D  16  16   STA $0008,X
04:A5A0  16  16   SEP #$30
04:A5A2   8   8   STZ $00CA         ; Success clears the shared byte before advancing.
04:A5A5   8   8   SEP #$10
04:A5A7   8   8   JSL $08C673
04:A5AB   8   8   RTS
```

### 04:A622

Wire Sponge boost gate

```asm
; Source    M   X   Instruction       Interpretation
04:A622   8   8   LDA #$02
04:A624   8   8   STA $7FCD94       ; Enable phase $02.
04:A628   8   8   LDA #$07
04:A62A   8   8   STA $26           ; Change owner damage before allocating the linked effect.
04:A62C   8   8   JSL $00DA97       ; The allocator returns X16.
```

### 04:A630

Bank $04 subtype $0C spawn

```asm
; Source    M   X   Instruction       Interpretation
04:A630   8  16   BNE $04:A65C      ; Failure bypasses the slot setup and sequence call.
04:A632   8  16   INC $0000,X
04:A635   8  16   LDA #$1F
04:A637   8  16   STA $000A,X
04:A63A   8  16   LDA #$0C
04:A63C   8  16   STA $000B,X       ; Store subtype $0C.
04:A63F   8  16   LDA $11
04:A641   8  16   STA $0011,X
04:A644   8  16   REP #$20
04:A646  16  16   LDA $05
04:A648  16  16   STA $0005,X
04:A64B  16  16   LDA $08
04:A64D  16  16   STA $0008,X
04:A650  16  16   TDC
04:A651  16  16   STA $0002,X       ; Link to the owner direct page.
04:A654  16  16   SEP #$20
04:A656   8  16   LDA #$1F
04:A658   8  16   JSL $08C690       ; Select the owner sequence only after allocation.
04:A65C   8  16   SEP #$10
04:A65E   8   8   RTS
```

### 04:A87D

Wire Sponge split request

```asm
; Source    M   X   Instruction       Interpretation
04:A87D   8   8   JSL $00DA97       ; Try a family 1 slot for the split path.
```

### 04:A881

Bank $04 subtype $0E spawn

```asm
; Source    M   X   Instruction       Interpretation
04:A881   8  16   BNE $04:A8A7      ; Exhaustion skips the reload.
04:A883   8  16   INC $0000,X
04:A886   8  16   LDA #$1F
04:A888   8  16   STA $000A,X
04:A88B   8  16   LDA #$0E
04:A88D   8  16   STA $000B,X       ; Store subtype $0E.
04:A890   8  16   REP #$20
04:A892  16  16   LDA $05
04:A894  16  16   STA $0005,X
04:A897  16  16   LDA $08
04:A899  16  16   STA $0008,X
04:A89C  16  16   SEP #$20
04:A89E   8  16   LDA $11
04:A8A0   8  16   STA $0011,X
04:A8A3   8  16   LDA #$3C
04:A8A5   8  16   STA $39           ; Reload the owner timer to sixty only on success.
04:A8A7   8  16   SEP #$10
04:A8A9   8   8   JSL $08C673
04:A8AD   8   8   JSL $00D859
04:A8B1   8   8   RTS
```

### 80:CF2F

Pool pass gate

```asm
; Source    M   X   Instruction       Interpretation
80:CF2F   8   8   LDX $1F29
80:CF32   8   8   BEQ $80:CF39      ; A zero $1F29 selects the ordinary pass.
80:CF34   8   8   JSR $D02D         ; A nonzero value restricts controller updates.
80:CF37   8   8   BRA $80:CF3C
```

### 80:CF39

Ordinary pool pass call

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; Calls the full scan.
```

### 00:8036

Normal ROM data bank setup

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Force byte A and byte indexes.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Load DBR $06 for ordinary absolute ROM data reads.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-installer.md`
- `docs/parity/native-code/x2/x2-actor-barrier-attacker.md`
- `docs/parity/native-code/x2/x2-wire-sponge.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`

## Open questions

- Static instruction and data checks only. No frame trace establishes actual scheduling, slot exhaustion, on-screen counts or the lifetime of the shared WRAM bytes.
- The chain geometry uses normal DBR $06. The entry itself does not set DBR or check the initial row offset. An allocation failure in $03F009 does not replace the next pointer. The validity of a previously stored pointer is unresolved.
- No incoming state pointer from $03EDBA reaches $03EE3D. Its apparent write of state $08 is excluded from this four-word subtype table. No general bounds or recovery behavior is assumed.
- The separate $1318 pool and random helper are traced only through the conditional child setup.
