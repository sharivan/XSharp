# X2 — Arm upgrade, independent Buster stocks and release routing

Static review of the SHA-1-pinned X2 USA image. In phase $06, held fire with arms bit $02 sets two level-one stocks at counter $8C. Phase $08 raises both to level two at $C8. A first release on the wall requests $02 or $08 depending on the phase. A new second-shot edge requests $06 with auxiliary byte $08 on the wall. Ground and air routes instead enter $4A/$4C or $4E/$50 and spend stock in the projectile initializer after a successful allocation. The two lookup tables give first types $01/$03 and second type $1D at either level. Model the held button, new edge, stock bytes and airborne emission markers independently. The player paths use eight-bit A and indexes, consistent with their immediate operands and explicit SEP #$30 in the state setters. The slot search explicitly widens both and returns with eight-bit A and sixteen-bit indexes. The display reset saves and restores the incoming X width.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$02 | 1 | Main state as a byte offset into the bank $08 player dispatch table. $4A/$4C choose ground first/second, $4E/$50 choose air first/second. | `08:962F`, `08:C664`, `08:BD9A`, `08:BDC6` |
| Player direct page | +$03 | 1 | Substate byte offset, reset by the common state setter. | `08:C666`, `08:A7C4`, `08:A834`, `08:ADB6`, `08:AEFC`, `08:9BA6` |
| Player direct page | +$0F | 1 | Animation flags. BIT copies bit $40 to V for the emission gate. | `08:A7FD`, `08:A878`, `08:AEA3`, `08:AFF5` |
| Player direct page | +$33 | 1 | Equipped weapon selection. Zero is the Buster. | `08:BDF4`, `08:C402`, `08:B6F5`, `08:B83F`, `08:B856` |
| Player direct page | +$35 | 1 | Weapon count incremented after initialization. | `08:B0A1`, `08:B6EA` |
| Player direct page | +$37 | 1 | Held input. Mask $40 advances or holds the upgraded charge phases. | `08:BC8C`, `08:BCCF`, `08:BD13`, `08:AE8C`, `08:AFDE` |
| Player direct page | +$3B | 1 | Newly pressed input. Bit $40 requests a stored shot or buffers fire in the first script. | `08:BDEC`, `08:A7BA`, `08:ADAC` |
| Player direct page | +$57 | 1 | One-byte charge counter incremented before the $8C and $C8 comparisons. | `08:BCAB`, `08:BCAD`, `08:BD00`, `08:BD02` |
| Player direct page | +$58 | 1 | Even charge phase used as the byte offset in the six-entry dispatch table at $08:BC0D. | `08:BC08`, `08:BCBC`, `08:BD0A`, `08:BCFD`, `08:BD41` |
| Player direct page | +$59 | 1 | Generic shot request. The level-one and level-two first wall releases write $02 and $08. Second wall and second fallback write $06. | `08:BCE6`, `08:BD2A`, `08:BE01`, `08:B040`, `08:B053`, `08:9BD9`, `08:B837`, `08:B863` |
| Player direct page | +$5A | 1 | Display timer initialized to one when the first pair is stored and reset in the cleanup helper. | `08:BCC2`, `08:BD55` |
| Player direct page | +$5B | 1 | Display level. Level one permits the retained-shot notification. | `08:BCC0`, `08:BD53`, `08:BE58` |
| Player direct page | +$6E | 1 | Nonzero lock blocks the new shot edge and phase dispatch. | `08:BDE6`, `08:BC04` |
| Player direct page | +$7D | 1 | Charged-projectile gate checked after the second-press handler and display call. | `08:BBD7` |
| Player direct page | +$82 | 1 | Charge display index set to four at the first upgraded threshold. | `08:BCC6` |
| Player direct page | +$87 | 1 | Bit $02 buffers a new fire press on the first script. Bit $40 is cleared during charge release. | `08:A7C2`, `08:ADB4`, `08:BD46` |
| Player direct page | +$8E | 1 | First stock as an unscaled byte index. Level one selects type $01 and level two selects type $03 at DB $06:$AFF4. | `08:BCCA`, `08:BD0E`, `08:B05F`, `08:B06E`, `08:BCFB`, `08:BD3F`, `08:B042`, `08:BE5E` |
| Player direct page | +$8F | 1 | Second stock as an unscaled byte index. Levels one and two both select type $1D at DB $06:$AFF7. | `08:BCCC`, `08:BD10`, `08:BDF0`, `08:BE07`, `08:B084`, `08:B093`, `08:B055`, `08:BE62` |
| Player direct page | +$90 | 1 | Cleared during second projectile initialization. The extent of its pose adjustment is outside these blocks. | `08:B07D` |
| Player direct page | +$A5 | 1 | First and second air emission markers occupy bits $02 and $08. Fallback helpers test them independently before converting stock. | `08:AEB2`, `08:B004`, `08:B034`, `08:B047` |
| Player direct page | +$A9 | 1 | Auxiliary generic request byte. Zero for first wall/fallback conversion, eight for second. | `08:BCE8`, `08:BD2C`, `08:BE05`, `08:B044`, `08:B059` |
| Low WRAM | $1FD0 | 1 | Equipment flags, including arm upgrade bit $02. | `08:BCB3`, `08:BDDF` |
| Low WRAM | $09CC | 1 | Counter whose low nibble must be zero to submit the retained-stock command. | `08:BE66` |
| Low WRAM | $1F1E | 1 | Projectile type plus one on either stored emission. | `08:B06B`, `08:B090`, `08:B6F0` |
| Low WRAM | $1F44 | 1 | Mirror of the projectile gun-offset index. | `08:A80F`, `08:A88A`, `08:AEB9`, `08:B00B` |
| Weapon pool at $10D8, stride $40 | +$00 | 2 | The search tests a full zero word at the start of each of nine slots. Common activation increments its low byte. | `00:DB04`, `00:DB07`, `00:DB0E`, `00:DB12`, `08:B09E` |
| Allocated weapon slot at X or Y | +$0A | 1 | Weapon type from the stock tables at X or the generic request table at Y. | `08:B067`, `08:B08C`, `08:B86A` |
| Allocated weapon slot at X | +$0B | 1 | Root subtype initialized to zero. | `08:B0A3` |
| Allocated weapon slot at X | +$12 | 1 | Zero for first emission, four for second. | `08:B073`, `08:B081` |
| Allocated weapon slot at X | +$18 | 1 | Zero for first emission, eight for second. | `08:B070`, `08:B07A` |
| Allocated weapon slot at X | +$3C | 1 | Gun-offset byte index. The ground pair uses $52/$5E and the air pair uses $78/$84. | `08:A80C`, `08:A887`, `08:AEB6`, `08:B008` |
| ROM data bank $06 | $AFF4 | 3 | First-stock table with one-byte entries $00, $01, $03 at indexes zero through two. | `08:B064` |
| ROM data bank $06 | $AFF7 | 3 | Second-stock table with one-byte entries $00, $1D, $1D at indexes zero through two. | `08:B089` |
| Player direct page | +$2D | 1 | Value $36 suppresses these two air-to-wall transitions even with a matching held side. The classification of this field is left open. | `08:AE94`, `08:AFE6` |
| Player direct page | +$5E | 1 | Low two side-contact bits compared against held left and right before the normal airborne emission gate. | `08:AE90`, `08:AFE2` |
| ROM data bank $06 | $AF22 | 6 | Generic request table of byte-sized types indexed by request shifted right once. The reviewed fallback entries are index three ($1D) and index four ($03). | `08:B867` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:9646` | `A6 9B` | `08` | `08:9BA6` | `08:9631` | State $12 wall-slide dispatch. |
| `08:967E` | `BA A7` | `08` | `08:A7BA` | `08:9631` | State $4A first ground shot. |
| `08:9680` | `34 A8` | `08` | `08:A834` | `08:9631` | State $4C second ground shot. |
| `08:9682` | `AC AD` | `08` | `08:ADAC` | `08:9631` | State $4E first air shot. |
| `08:9684` | `FC AE` | `08` | `08:AEFC` | `08:9631` | State $50 second air shot. |
| `08:9BAB` | `AF 9B` | `08` | `08:9BAF` | `08:9BA8` | Wall substate zero initializes the slide. |
| `08:9BAD` | `D9 9B` | `08` | `08:9BD9` | `08:9BA8` | Wall substate two reads the pending request. |
| `08:9BB6` | `49 85 00` | encoded | `00:8549` | `08:9BB5` | Wall entry command. |
| `08:9BBA` | `74 BE` | `08` | `08:BE74` | `08:9BB9` | Wall motion initialization. |
| `08:9BC5` | `69 C6` | `08` | `08:C669` | `08:9BC4` | Reset stored horizontal speed. |
| `08:9BD7` | `5A C6` | `08` | `08:C65A` | `08:9BD6` | Wall animation selector. |
| `08:9BE6` | `E7 B6` | `08` | `08:B6E7` | `08:9BE5` | Wall request uses generic admission. |
| `08:A7CB` | `E1 A7` | `08` | `08:A7E1` | `08:A7C6` | First ground substate $02. |
| `08:A802` | `02 DB 00` | encoded | `00:DB02` | `08:A801` | First ground allocation. |
| `08:A808` | `5F B0` | `08` | `08:B05F` | `08:A807` | Ground first initializer. |
| `08:A83B` | `5C A8` | `08` | `08:A85C` | `08:A836` | Second ground substate $02. |
| `08:A87D` | `02 DB 00` | encoded | `00:DB02` | `08:A87C` | Second ground allocation. |
| `08:A883` | `78 B0` | `08` | `08:B078` | `08:A882` | Ground second initializer. |
| `08:ADBD` | `DD AD` | `08` | `08:ADDD` | `08:ADB8` | First air substate $02. |
| `08:AE9B` | `34 B0` | `08` | `08:B034` | `08:AE9A` | First-air exit fallback. |
| `08:AE9E` | `A7 B0` | `08` | `08:B0A7` | `08:AE9D` | First-air flag clear. |
| `08:AEA1` | `57 BA` | `08` | `08:BA57` | `08:AEA0` | First-air transition to wall state. |
| `08:AEA8` | `02 DB 00` | encoded | `00:DB02` | `08:AEA7` | First air allocation. |
| `08:AEAE` | `5F B0` | `08` | `08:B05F` | `08:AEAD` | Air first initializer. |
| `08:AF03` | `2F AF` | `08` | `08:AF2F` | `08:AEFE` | Second air substate $02. |
| `08:AFED` | `47 B0` | `08` | `08:B047` | `08:AFEC` | Second-air exit fallback. |
| `08:AFF0` | `A7 B0` | `08` | `08:B0A7` | `08:AFEF` | Second-air flag clear. |
| `08:AFF3` | `57 BA` | `08` | `08:BA57` | `08:AFF2` | Second-air transition to wall state. |
| `08:AFFA` | `02 DB 00` | encoded | `00:DB02` | `08:AFF9` | Second air allocation. |
| `08:B000` | `78 B0` | `08` | `08:B078` | `08:AFFF` | Air second initializer. |
| `08:B05C` | `51 BD` | `08` | `08:BD51` | `08:B05B` | Second fallback display reset. |
| `08:B096` | `51 BD` | `08` | `08:BD51` | `08:B095` | Second-shot display reset with X preserved. |
| `08:B09B` | `49 85 00` | encoded | `00:8549` | `08:B09A` | Submit a common command. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Generic wall allocation. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Generic request converter. |
| `08:BA62` | `64 C6` | `08` | `08:C664` | `08:BA61` | Commit state $12 and substate $00. |
| `08:BAA9` | `64 C6` | `08` | `08:C664` | `08:BAA8` | Commit $4A. |
| `08:BAB0` | `64 C6` | `08` | `08:C664` | `08:BAAF` | Commit $4C. |
| `08:BAB7` | `64 C6` | `08` | `08:C664` | `08:BAB6` | Commit $4E. |
| `08:BABE` | `64 C6` | `08` | `08:C664` | `08:BABD` | Commit $50. |
| `08:BBD2` | `DF BD` | `08` | `08:BDDF` | `08:BBD1` | New shot edge before ordinary charge. |
| `08:BBD5` | `18 BE` | `08` | `08:BE18` | `08:BBD4` | Charge display and retained-shot command. |
| `08:BC13` | `8C BC` | `08` | `08:BC8C` | `08:BC0A` | Program-bank dispatch for charge phase $06. Byte offset in the six-word table at $08:BC0D. |
| `08:BC15` | `CF BC` | `08` | `08:BCCF` | `08:BC0A` | Program-bank dispatch for charge phase $08. Byte offset in the six-word table at $08:BC0D. |
| `08:BC17` | `13 BD` | `08` | `08:BD13` | `08:BC0A` | Program-bank dispatch for charge phase $0A. Byte offset in the six-word table at $08:BC0D. |
| `08:BCD6` | `44 BD` | `08` | `08:BD44` | `08:BCD5` | Phase $08 release cleanup. |
| `08:BCD9` | `5D BD` | `08` | `08:BD5D` | `08:BCD8` | Special-weapon selector guard. |
| `08:BCDE` | `9A BD` | `08` | `08:BD9A` | `08:BCDD` | Level-one Buster classifier. |
| `08:BCED` | `A4 BA` | `08` | `08:BAA4` | `08:BCEC` | First ground request for level one. |
| `08:BCF2` | `C6 BD` | `08` | `08:BDC6` | `08:BCF1` | Level-one air eligibility. |
| `08:BCF7` | `B2 BA` | `08` | `08:BAB2` | `08:BCF6` | First air request for level one. |
| `08:BD1A` | `44 BD` | `08` | `08:BD44` | `08:BD19` | Phase $0A release cleanup. |
| `08:BD1D` | `5D BD` | `08` | `08:BD5D` | `08:BD1C` | Special-weapon selector guard at maximum stock. |
| `08:BD22` | `9A BD` | `08` | `08:BD9A` | `08:BD21` | First release state classifier. |
| `08:BD31` | `A4 BA` | `08` | `08:BAA4` | `08:BD30` | First ground request. |
| `08:BD36` | `C6 BD` | `08` | `08:BDC6` | `08:BD35` | First air eligibility. |
| `08:BD3B` | `B2 BA` | `08` | `08:BAB2` | `08:BD3A` | First air request. |
| `08:BD4B` | `49 85 00` | encoded | `00:8549` | `08:BD4A` | Long command call for release. |
| `08:BD4F` | `00 C4` | `08` | `08:C400` | `08:BD4E` | Restore selection palette. |
| `08:BD58` | `00 C4` | `08` | `08:C400` | `08:BD57` | Shared helper called with display level and timer cleared. |
| `08:BDF9` | `9A BD` | `08` | `08:BD9A` | `08:BDF8` | Second press uses the same state classifier. |
| `08:BE0A` | `51 BD` | `08` | `08:BD51` | `08:BE09` | Wall second-shot cleanup. |
| `08:BE0D` | `AB BA` | `08` | `08:BAAB` | `08:BE0C` | Second ground request. |
| `08:BE10` | `C6 BD` | `08` | `08:BDC6` | `08:BE0F` | Second air eligibility. |
| `08:BE15` | `B9 BA` | `08` | `08:BAB9` | `08:BE14` | Second air request. |
| `08:BE70` | `49 85 00` | encoded | `00:8549` | `08:BE6F` | Long call to submit command $07. |
| `08:C40C` | `11 80 01` | encoded | `01:8011` | `08:C40B` | Long palette helper receives Y. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DAFF

Return a free weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP #$22 sets Z and restores eight-bit A while keeping sixteen-bit indexes and X pointing at the zero word.
00:DB01   8  16   RTL
```

### 00:DB02

Search nine 64-byte weapon slots for a zero leading word.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30          ; Widen A and the indexes.
00:DB04  16  16   LDX #$10D8        ; Begin at $10D8.
00:DB07  16  16   LDA $0000,X       ; The first two bytes must both be zero.
00:DB0A  16  16   BEQ $00:DAFF      ; Success branches to the narrow-accumulator return.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040        ; Advance by $40 bytes.
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318
00:DB15  16  16   BCC $00:DB07      ; Continue below the exclusive end $1318.
00:DB17  16  16   SEP #$20          ; Failure also returns with A eight-bit and X sixteen-bit.
00:DB19   8  16   LDA #$01          ; A value of one clears Z, bypassing stock consumption.
00:DB1B   8  16   RTL
```

### 08:962F

Dispatch by the incoming player state after the update gates.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Read the state as an even byte offset.
08:9631   8   8   JMP ($9634,X)     ; Index the word table in program bank $08. Four adjacent entries cover the two stored shots on ground and in air.
```

### 08:9BA6

Wall-slide state $12 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:9BA6   8   8   LDX $03           ; Use the substate as a byte offset.
08:9BA8   8   8   JMP ($9BAB,X)     ; Entry $00 initializes the wall slide. Entry $02 starts at the request test.
```

### 08:9BAF

Initialize wall-slide substate zero and fall through to the generic request test.

```asm
; Source    M   X   Instruction       Interpretation
08:9BAF   8   8   LDA #$02
08:9BB1   8   8   STA $03           ; Select substate two for subsequent wall updates.
08:9BB3   8   8   LDA #$12
08:9BB5   8   8   JSL $008549       ; Submit command $12.
08:9BB9   8   8   JSR $BE74         ; Use the standard motion initializer.
08:9BBC   8   8   LDA #$08
08:9BBE   8   8   STA $77           ; Initialize +$77 to eight.
08:9BC0   8   8   LDA $69
08:9BC2   8   8   STA $4E           ; Save the incoming direction byte.
08:9BC4   8   8   JSR $C669         ; Reset the stored horizontal speed.
08:9BC7   8   8   REP #$20          ; Use a word for vertical speed and the next clears.
08:9BC9  16   8   LDA $1C
08:9BCB  16   8   STA $61           ; Copy the vertical speed.
08:9BCD  16   8   STZ $79           ; Clear a word at +$79.
08:9BCF  16   8   SEP #$20          ; Restore byte accumulator width.
08:9BD1   8   8   LDA #$18
08:9BD3   8   8   CLC
08:9BD4   8   8   ADC $6F           ; Add the pose adjustment to the wall animation base $18.
08:9BD6   8   8   JSR $C65A         ; Select the animation, then continue to $9BD9.
```

### 08:9BD9

Wall firing checks a pending generic request before a fresh edge.

```asm
; Source    M   X   Instruction       Interpretation
08:9BD9   8   8   LDA $59           ; Read the same request byte written by the air fallback.
08:9BDB   8   8   BNE $08:9BE3      ; Nonzero request branches to the wall shot call without requiring a new shot press.
08:9BDD   8   8   LDA $3B
08:9BDF   8   8   BIT #$40
08:9BE1   8   8   BEQ $08:9BE8      ; With no request or press, skip this call.
08:9BE3   8   8   LDA #$18          ; Pass the wall animation base $18.
08:9BE5   8   8   JSR $B6E7         ; Invoke generic admission, independently of the earlier stock conversion.
```

### 08:A7BA

First ground entry records the new fire edge before substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:A7BA   8   8   LDA $3B
08:A7BC   8   8   BIT #$40
08:A7BE   8   8   BEQ $08:A7C4      ; A fresh fire edge sets the buffer even before the first substate runs.
08:A7C0   8   8   LDA #$02
08:A7C2   8   8   TSB $87           ; Set bit $02 without changing the remaining flags.
08:A7C4   8   8   LDX $03
08:A7C6   8   8   JMP ($A7C9,X)     ; Use the even substate as a byte offset into three bank-local words.
```

### 08:A7FD

Ground first-shot emission gate.

```asm
; Source    M   X   Instruction       Interpretation
08:A7FD   8   8   BIT $0F           ; BIT copies animation flag $40 into V.
08:A7FF   8   8   BVC $08:A814      ; No emission when the flag is clear.
08:A801   8   8   JSL $00DB02       ; The allocator returns with eight-bit A and sixteen-bit X.
```

### 08:A805

First ground shot after the slot search.

```asm
; Source    M   X   Instruction       Interpretation
08:A805   8  16   BNE $08:A814      ; A failed search skips the stock-consuming helper.
08:A807   8  16   JSR $B05F         ; Populate the first projectile in the free slot at X.
08:A80A   8  16   LDA #$52
08:A80C   8  16   STA $003C,X       ; Write gun-offset index $52.
08:A80F   8  16   STA $1F44         ; Mirror that index to $1F44.
08:A812   8  16   SEP #$10          ; Narrow the indexes after successful placement.
```

### 08:A834

Second ground substate selector.

```asm
; Source    M   X   Instruction       Interpretation
08:A834   8   8   LDX $03
08:A836   8   8   JMP ($A839,X)     ; Dispatch through the second three-word ground table.
```

### 08:A878

Ground second-shot emission gate.

```asm
; Source    M   X   Instruction       Interpretation
08:A878   8   8   BIT $0F
08:A87A   8   8   BVC $08:A88F      ; Require animation flag $40.
08:A87C   8   8   JSL $00DB02       ; Search the same weapon pool.
```

### 08:A880

Second ground shot after the slot search.

```asm
; Source    M   X   Instruction       Interpretation
08:A880   8  16   BNE $08:A88F      ; Skip emission on failure.
08:A882   8  16   JSR $B078         ; Consume the second stock through the purple-shot initializer.
08:A885   8  16   LDA #$5E
08:A887   8  16   STA $003C,X       ; Write gun-offset index $5E.
08:A88A   8  16   STA $1F44         ; Mirror the gun index.
08:A88D   8  16   SEP #$10          ; Restore eight-bit indexes on success.
```

### 08:ADAC

First airborne entry also buffers a new fire edge.

```asm
; Source    M   X   Instruction       Interpretation
08:ADAC   8   8   LDA $3B
08:ADAE   8   8   BIT #$40
08:ADB0   8   8   BEQ $08:ADB6      ; No edge skips the flag write.
08:ADB2   8   8   LDA #$02
08:ADB4   8   8   TSB $87           ; Set the same buffer bit $02 as on the ground.
08:ADB6   8   8   LDX $03
08:ADB8   8   8   JMP ($ADBB,X)     ; Dispatch through the first airborne substate table.
```

### 08:AE8C

First airborne script checks side contact before the emission gate.

```asm
; Source    M   X   Instruction       Interpretation
08:AE8C   8   8   LDA $37
08:AE8E   8   8   AND #$03          ; Retain only held left and right bits.
08:AE90   8   8   BIT $5E           ; Check overlap with the contact byte.
08:AE92   8   8   BEQ $08:AEA3      ; No matching side proceeds to normal airborne emission.
08:AE94   8   8   LDA $2D
08:AE96   8   8   CMP #$36
08:AE98   8   8   BEQ $08:AEA3      ; Value $36 at +$2D also skips the wall transition. Otherwise execution reaches the fallback at $AE9A.
```

### 08:AE9A

First airborne side contact converts pending stock before entering the wall slide.

```asm
; Source    M   X   Instruction       Interpretation
08:AE9A   8   8   JSR $B034         ; Convert outstanding first stock if marker $02 is clear.
08:AE9D   8   8   JSR $B0A7         ; Call the common flag clear.
08:AEA0   8   8   JMP $BA57         ; Tail-call the transition at $BA57.
```

### 08:AEA3

Airborne first-shot emission gate.

```asm
; Source    M   X   Instruction       Interpretation
08:AEA3   8   8   BIT $0F
08:AEA5   8   8   BVC $08:AEBE      ; Only animation flag $40 triggers a slot search.
08:AEA7   8   8   JSL $00DB02       ; Request a free weapon slot.
```

### 08:AEAB

First air shot after the slot search.

```asm
; Source    M   X   Instruction       Interpretation
08:AEAB   8  16   BNE $08:AEBE      ; Skip the emission bookkeeping on failure.
08:AEAD   8  16   JSR $B05F         ; Initialize the first projectile.
08:AEB0   8  16   LDA #$02
08:AEB2   8  16   TSB $A5           ; Set the first-shot marker $02.
08:AEB4   8  16   LDA #$78
08:AEB6   8  16   STA $003C,X       ; Write gun-offset index $78.
08:AEB9   8  16   STA $1F44         ; Mirror this gun index.
08:AEBC   8  16   SEP #$10          ; Narrow the indexes.
```

### 08:AEFC

Second airborne substate selector.

```asm
; Source    M   X   Instruction       Interpretation
08:AEFC   8   8   LDX $03
08:AEFE   8   8   JMP ($AF01,X)     ; Dispatch through the second airborne substate table.
```

### 08:AFDE

Second airborne script uses the same side contact gate.

```asm
; Source    M   X   Instruction       Interpretation
08:AFDE   8   8   LDA $37
08:AFE0   8   8   AND #$03          ; Retain only the two direction bits.
08:AFE2   8   8   BIT $5E           ; Compare with contact bits.
08:AFE4   8   8   BEQ $08:AFF5      ; No overlap reaches the second air emission gate.
08:AFE6   8   8   LDA $2D
08:AFE8   8   8   CMP #$36
08:AFEA   8   8   BEQ $08:AFF5      ; The $36 exception also reaches that gate. Other matching contacts continue at $AFEC.
```

### 08:AFEC

Second airborne side contact converts pending stock before entering the wall slide.

```asm
; Source    M   X   Instruction       Interpretation
08:AFEC   8   8   JSR $B047         ; Convert outstanding second stock if marker $08 is clear.
08:AFEF   8   8   JSR $B0A7         ; Call the common flag clear.
08:AFF2   8   8   JMP $BA57         ; Transfer to the same transition.
```

### 08:AFF5

Airborne second-shot emission gate.

```asm
; Source    M   X   Instruction       Interpretation
08:AFF5   8   8   BIT $0F
08:AFF7   8   8   BVC $08:B010      ; Skip the search when the animation lacks flag $40.
08:AFF9   8   8   JSL $00DB02       ; Request a free weapon slot.
```

### 08:AFFD

Second air shot after the slot search.

```asm
; Source    M   X   Instruction       Interpretation
08:AFFD   8  16   BNE $08:B010      ; Skip the stock-consuming helper on failure.
08:AFFF   8  16   JSR $B078         ; Initialize the second projectile.
08:B002   8  16   LDA #$08
08:B004   8  16   TSB $A5           ; Set the second-shot marker $08.
08:B006   8  16   LDA #$84
08:B008   8  16   STA $003C,X       ; Write gun-offset index $84, beyond a 128-byte offset table.
08:B00B   8  16   STA $1F44         ; Mirror this gun index.
08:B00E   8  16   SEP #$10          ; Restore eight-bit indexes on success.
```

### 08:B034

First-shot fallback before an air-state exit.

```asm
; Source    M   X   Instruction       Interpretation
08:B034   8   8   LDA $A5
08:B036   8   8   BIT #$02
08:B038   8   8   BNE $08:B046      ; Bypass if the first air shot was already marked.
08:B03A   8   8   LDA $8E
08:B03C   8   8   BEQ $08:B046      ; Require surviving first stock.
08:B03E   8   8   LDA #$08
08:B040   8   8   STA $59           ; Set request $08 for any nonzero first level on this fallback.
08:B042   8   8   STZ $8E           ; Clear first stock.
08:B044   8   8   STZ $A9           ; Clear the auxiliary request.
08:B046   8   8   RTS
```

### 08:B047

Second-shot fallback before an air-state exit.

```asm
; Source    M   X   Instruction       Interpretation
08:B047   8   8   LDA $A5
08:B049   8   8   BIT #$08
08:B04B   8   8   BNE $08:B05E      ; Bypass when the second-shot marker is set.
08:B04D   8   8   LDA $8F
08:B04F   8   8   BEQ $08:B05E      ; Require surviving second stock.
08:B051   8   8   LDA #$06
08:B053   8   8   STA $59           ; Set request $06.
08:B055   8   8   STZ $8F           ; Clear second stock.
08:B057   8   8   LDA #$08
08:B059   8   8   STA $A9           ; Set the auxiliary request to $08.
08:B05B   8   8   JMP $BD51         ; Tail-call the charge display reset.
```

### 08:B05E

Skip the second fallback.

```asm
; Source    M   X   Instruction       Interpretation
08:B05E   8   8   RTS               ; Return without changing the request.
```

### 08:B05F

Resolve first stock to a projectile type.

```asm
; Source    M   X   Instruction       Interpretation
08:B05F   8  16   LDA $8E           ; Read the first stock value as a byte.
08:B061   8  16   AND #$FF
08:B063   8  16   TAY               ; A successful search loaded a zero word, so the hidden high accumulator byte is zero when copied to sixteen-bit Y.
08:B064   8  16   LDA $AFF4,Y       ; DB $06 table at $AFF4 maps stock $00/$01/$02 to $00/$01/$03.
08:B067   8  16   STA $000A,X       ; Set the weapon type.
08:B06A   8  16   INC A
08:B06B   8  16   STA $1F1E         ; Store the type plus one in the global byte.
08:B06E   8  16   STZ $8E           ; Consume only the first slot.
08:B070   8  16   STZ $0018,X       ; Initialize weapon offset $18 to zero.
08:B073   8  16   STZ $0012,X       ; Initialize weapon offset $12 to zero.
08:B076   8  16   BRA $08:B098      ; Join common activation without the second-shot display reset.
```

### 08:B078

Resolve second stock independently of first stock.

```asm
; Source    M   X   Instruction       Interpretation
08:B078   8  16   LDA #$08
08:B07A   8  16   STA $0018,X       ; Set weapon offset $18 to eight.
08:B07D   8  16   STZ $90           ; Clear the player pose offset.
08:B07F   8  16   LDA #$04
08:B081   8  16   STA $0012,X       ; Set weapon offset $12 to four.
08:B084   8  16   LDA $8F           ; Read only the second stock.
08:B086   8  16   AND #$FF
08:B088   8  16   TAY               ; Copy the stock to Y with the high byte still zero from the successful slot search.
08:B089   8  16   LDA $AFF7,Y       ; DB $06 table at $AFF7 maps $00/$01/$02 to $00/$1D/$1D.
08:B08C   8  16   STA $000A,X       ; Store the purple weapon type for either nonzero stock level.
08:B08F   8  16   INC A
08:B090   8  16   STA $1F1E         ; Record the weapon type plus one.
08:B093   8  16   STZ $8F           ; Consume only the second stock.
08:B095   8  16   JSR $BD51         ; Clear the charge display. The helper preserves sixteen-bit X on this call.
```

### 08:B098

Activate the allocated slot after either initializer.

```asm
; Source    M   X   Instruction       Interpretation
08:B098   8  16   LDA #$06
08:B09A   8  16   JSL $008549       ; Submit shared command $06.
08:B09E   8  16   INC $0000,X       ; Increment the weapon active byte.
08:B0A1   8  16   INC $35           ; Increment the player weapon count.
08:B0A3   8  16   STZ $000B,X       ; Clear the subtype for the root projectile.
08:B0A6   8  16   RTS
```

### 08:B0A7

Common exit flag adjustment.

```asm
; Source    M   X   Instruction       Interpretation
08:B0A7   8   8   LDA #$01
08:B0A9   8   8   TRB $7E           ; Clear bit zero in player offset $7E.
08:B0AB   8   8   RTS
```

### 08:B6E7

Generic Buster admission for a wall request.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E7   8   8   STA $0000         ; Save the supplied animation base.
08:B6EA   8   8   LDA $35
08:B6EC   8   8   CMP $67
08:B6EE   8   8   BCS $08:B6E2      ; Reject at the active weapon limit.
08:B6F0   8   8   LDA $1F1E
08:B6F3   8   8   BNE $08:B6E2      ; Reject if $1F1E is already nonzero.
08:B6F5   8   8   LDA $33
08:B6F7   8   8   BEQ $08:B711      ; Buster selection jumps to allocation.
```

### 08:B711

Request a weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
08:B711   8   8   JSL $00DB02       ; The allocator returns with eight-bit A and sixteen-bit X.
```

### 08:B715

Map the request only after successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; A failed search skips mapping.
08:B717   8  16   JSR $B837         ; Pass the free slot in X.
08:B71A   8  16   BEQ $08:B795      ; The common emitter has an additional result check.
```

### 08:B837

Handle the Buster path of the generic request converter.

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856      ; Zero requests also enter the common mapping path.
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856      ; Request one shares that path.
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856      ; With the Buster selected, both fallback requests branch to $B856.
```

### 08:B856

Skip the selection-specific check for the Buster.

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862      ; Selection zero branches to the indexed request converter.
```

### 08:B862

Look up the initial weapon type for a generic Buster request.

```asm
; Source    M   X   Instruction       Interpretation
08:B862   8  16   TXY               ; Preserve the slot in Y.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A             ; Shift the request right once to obtain the byte index.
08:B866   8  16   TAX               ; On the successful Buster path the high accumulator byte is still zero from the slot search.
08:B867   8  16   LDA $AF22,X       ; DB $06 table $AF22 maps request $08 via index four to type $03 and request $06 via index three to type $1D.
08:B86A   8  16   STA $000A,Y       ; Write this type at weapon offset $0A.
08:B86D   8  16   BNE $08:B87C      ; Both nonzero types skip the alternate zero-type handling.
```

### 08:BA57

Both accepted side contacts select the wall state without calling an emitter.

```asm
; Source    M   X   Instruction       Interpretation
08:BA57   8   8   SEP #$30          ; Establish byte widths.
08:BA59   8   8   STZ $55           ; Clear +$55.
08:BA5B   8   8   STZ $2F           ; Clear +$2F.
08:BA5D   8   8   STZ $6C           ; Clear +$6C.
08:BA5F   8   8   LDA #$12
08:BA61   8   8   JMP $C664         ; Pass $12 to the common state setter, which resets +$03 and returns.
```

### 08:BAA4

First ground state.

```asm
; Source    M   X   Instruction       Interpretation
08:BAA4   8   8   SEP #$30          ; Force eight-bit A and indexes.
08:BAA6   8   8   LDA #$4A
08:BAA8   8   8   JMP $C664         ; Write state $4A via the common setter.
```

### 08:BAAB

Second ground state.

```asm
; Source    M   X   Instruction       Interpretation
08:BAAB   8   8   SEP #$30          ; Force eight-bit A and indexes.
08:BAAD   8   8   LDA #$4C
08:BAAF   8   8   JMP $C664         ; Write state $4C via the common setter.
```

### 08:BAB2

First air state.

```asm
; Source    M   X   Instruction       Interpretation
08:BAB2   8   8   SEP #$30          ; Force eight-bit A and indexes.
08:BAB4   8   8   LDA #$4E
08:BAB6   8   8   JMP $C664         ; Write state $4E via the common setter.
```

### 08:BAB9

Second air state.

```asm
; Source    M   X   Instruction       Interpretation
08:BAB9   8   8   SEP #$30          ; Force eight-bit A and indexes.
08:BABB   8   8   LDA #$50
08:BABD   8   8   JMP $C664         ; Write state $50 via the common setter.
```

### 08:BBD0

Exit common charge processing.

```asm
; Source    M   X   Instruction       Interpretation
08:BBD0   8   8   RTS               ; The early guards branch here.
```

### 08:BBD1

Check second stock and display before consulting the charged-projectile count.

```asm
; Source    M   X   Instruction       Interpretation
08:BBD1   8   8   JSR $BDDF         ; Process the new shot edge before the charge-phase dispatcher.
08:BBD4   8   8   JSR $BE18         ; Update the charge display after the second-shot check.
08:BBD7   8   8   LDA $7D
08:BBD9   8   8   BNE $08:BBD0      ; An active charge projectile can stop ordinary charge processing after both checks.
```

### 08:BC04

Index the phase table after the common guards.

```asm
; Source    M   X   Instruction       Interpretation
08:BC04   8   8   LDA $6E
08:BC06   8   8   BNE $08:BBD0      ; Skip phase dispatch while locked.
08:BC08   8   8   LDX $58           ; Read an even byte offset, with no scaling or bounds check here.
08:BC0A   8   8   JMP ($BC0D,X)     ; Program-bank table $08:BC0D contains six words for offsets $00 through $0A.
```

### 08:BC8C

Start phase $06.

```asm
; Source    M   X   Instruction       Interpretation
08:BC8C   8   8   LDA $37           ; This path reads held input, unlike the second-stock check.
08:BC8E   8   8   BIT #$40
08:BC90   8   8   BNE $08:BCAB      ; Holding $40 advances the counter. Ordinary release is outside this review.
```

### 08:BCAB

Upgrade a held full charge into two level-one stocks.

```asm
; Source    M   X   Instruction       Interpretation
08:BCAB   8   8   INC $57           ; Increment the byte counter before testing it.
08:BCAD   8   8   LDA $57
08:BCAF   8   8   CMP #$8C
08:BCB1   8   8   BCC $08:BCCE      ; Leave phase $06 unchanged below $8C (140).
08:BCB3   8   8   LDA $1FD0
08:BCB6   8   8   BIT #$02
08:BCB8   8   8   BEQ $08:BCCE      ; Require arms bit $02 in the armor byte.
08:BCBA   8   8   LDA #$08
08:BCBC   8   8   STA $58           ; Advance to phase $08.
08:BCBE   8   8   LDA #$01
08:BCC0   8   8   STA $5B           ; Set display level one.
08:BCC2   8   8   STA $5A           ; Set display timer one.
08:BCC4   8   8   LDA #$04
08:BCC6   8   8   STA $82           ; Start with display index four.
08:BCC8   8   8   LDA #$01
08:BCCA   8   8   STA $8E           ; Store level one in the first slot.
08:BCCC   8   8   STA $8F           ; Store level one in the second slot.
08:BCCE   8   8   RTS
```

### 08:BCCF

Release phase $08 or continue to the higher stock tier.

```asm
; Source    M   X   Instruction       Interpretation
08:BCCF   8   8   LDA $37
08:BCD1   8   8   BIT #$40
08:BCD3   8   8   BNE $08:BD00      ; Held $40 diverts to the $C8 threshold test.
08:BCD5   8   8   JSR $BD44         ; Clear the active charge indication and restore the selection palette.
08:BCD8   8   8   JSR $BD5D         ; Process nonzero weapon selections separately.
08:BCDB   8   8   BNE $08:BD12      ; A handled special weapon skips Buster routing.
08:BCDD   8   8   JSR $BD9A         ; Use the common state classifier.
08:BCE0   8   8   BNE $08:BCF1      ; Check airborne eligibility when Z is clear.
08:BCE2   8   8   BVC $08:BCEC      ; For ground states use the first ground setter.
08:BCE4   8   8   LDA #$02
08:BCE6   8   8   STA $59           ; Phase $08 on the wall requests $02, distinct from phase $0A request $08.
08:BCE8   8   8   STZ $A9           ; Clear the auxiliary request byte.
08:BCEA   8   8   BRA $08:BCFB      ; Consume first stock on this path.
```

### 08:BCEC

Start the first ground script at level one.

```asm
; Source    M   X   Instruction       Interpretation
08:BCEC   8   8   JSR $BAA4         ; Select state $4A.
08:BCEF   8   8   BRA $08:BCFD      ; Proceed to charge-phase reset without clearing stock.
```

### 08:BCF1

Start the first air script at level one if permitted.

```asm
; Source    M   X   Instruction       Interpretation
08:BCF1   8   8   JSR $BDC6         ; Read the airborne whitelist.
08:BCF4   8   8   BNE $08:BCFB      ; An unlisted state discards first stock.
08:BCF6   8   8   JSR $BAB2         ; Select state $4E.
08:BCF9   8   8   BRA $08:BCFD      ; Bypass first-stock clearing.
```

### 08:BCFB

End phase $08 release.

```asm
; Source    M   X   Instruction       Interpretation
08:BCFB   8   8   STZ $8E           ; Discard first stock on wall conversion or rejected air classification.
08:BCFD   8   8   STZ $58           ; Clear the charge phase on every Buster route.
08:BCFF   8   8   RTS
```

### 08:BD00

Upgrade both stocks on the held counter reaching $C8.

```asm
; Source    M   X   Instruction       Interpretation
08:BD00   8   8   INC $57           ; Increment the charge counter once.
08:BD02   8   8   LDA $57
08:BD04   8   8   CMP #$C8
08:BD06   8   8   BCC $08:BD12      ; Return below $C8 (200).
08:BD08   8   8   LDA #$0A
08:BD0A   8   8   STA $58           ; Enter phase $0A without resetting the counter or the display here.
08:BD0C   8   8   LDA #$02
08:BD0E   8   8   STA $8E           ; Set first stock to two.
08:BD10   8   8   STA $8F           ; Set second stock to two.
08:BD12   8   8   RTS
```

### 08:BD13

Maximum stock waits for release.

```asm
; Source    M   X   Instruction       Interpretation
08:BD13   8   8   LDA $37
08:BD15   8   8   BIT #$40
08:BD17   8   8   BNE $08:BD43      ; Return while held without another counter increment.
08:BD19   8   8   JSR $BD44         ; Perform the release cleanup.
08:BD1C   8   8   JSR $BD5D         ; Test for a nonzero weapon selection.
08:BD1F   8   8   BNE $08:BD43      ; A handled special weapon skips the Buster classification at $BD21.
```

### 08:BD21

Classify the level-two first Buster release and route wall states to the ordinary request channel.

```asm
; Source    M   X   Instruction       Interpretation
08:BD21   8   8   JSR $BD9A         ; The classifier returns Z for ground or wall and V specifically for wall.
08:BD24   8   8   BNE $08:BD35      ; Z clear requires the separate airborne whitelist.
08:BD26   8   8   BVC $08:BD30      ; Z set with V clear selects the first ground state.
08:BD28   8   8   LDA #$08
08:BD2A   8   8   STA $59           ; Wall release writes request $08.
08:BD2C   8   8   STZ $A9           ; Clear the auxiliary request byte for the first wall shot.
08:BD2E   8   8   BRA $08:BD3F      ; The wall path clears first stock immediately.
```

### 08:BD30

Enter the first ground firing state.

```asm
; Source    M   X   Instruction       Interpretation
08:BD30   8   8   JSR $BAA4         ; Call the ground state setter. Stock remains available to the firing script.
08:BD33   8   8   BRA $08:BD41      ; Reset only the charge phase here.
```

### 08:BD35

Check the non-ground first release.

```asm
; Source    M   X   Instruction       Interpretation
08:BD35   8   8   JSR $BDC6         ; Accept only the six explicit airborne states.
08:BD38   8   8   BNE $08:BD3F      ; On rejection discard first stock while retaining second stock in this path.
08:BD3A   8   8   JSR $BAB2         ; Request the first air state.
08:BD3D   8   8   BRA $08:BD41      ; Skip the first-stock clear after successful state selection.
```

### 08:BD3F

Finish first release.

```asm
; Source    M   X   Instruction       Interpretation
08:BD3F   8   8   STZ $8E           ; Clear first stock on a wall request or rejected air classification.
08:BD41   8   8   STZ $58           ; All first-release exits reset charge phase.
08:BD43   8   8   RTS
```

### 08:BD44

End the charge indication.

```asm
; Source    M   X   Instruction       Interpretation
08:BD44   8   8   LDA #$40
08:BD46   8   8   TRB $87           ; Clear bit $40 only.
08:BD48   8   8   LDA #$03
08:BD4A   8   8   JSL $008549       ; Submit command $03.
08:BD4E   8   8   JMP $C400         ; Tail-call the selection palette helper.
```

### 08:BD51

Clear the charge display while preserving the incoming status and X.

```asm
; Source    M   X   Instruction       Interpretation
08:BD51   8   8   PHX               ; Preserve the index used by the caller.
08:BD52   8   8   PHP
08:BD53   8   8   STZ $5B           ; Clear the display level.
08:BD55   8   8   STZ $5A           ; Clear the display timer.
08:BD57   8   8   JSR $C400         ; Call the shared reset helper.
08:BD5A   8   8   PLP               ; Restore the saved status including register widths.
```

### 08:BD5B

Return with the original index width.

```asm
; Source    M   X   Instruction       Interpretation
08:BD5B   8   8   PLX               ; Pull X with the width restored by PLP, eight bits on the wall path.
08:BD5C   8   8   RTS
```

### 08:BD9A

Classify ground, wall and remaining states by Z and V.

```asm
; Source    M   X   Instruction       Interpretation
08:BD9A   8   8   LDA $02           ; Read the player state on entry.
08:BD9C   8   8   BEQ $08:BDC0      ; State $00 returns with Z set.
08:BD9E   8   8   CMP #$02
08:BDA0   8   8   BEQ $08:BDC0
08:BDA2   8   8   CMP #$04
08:BDA4   8   8   BEQ $08:BDC0
08:BDA6   8   8   CMP #$0A
08:BDA8   8   8   BEQ $08:BDC0      ; States $02, $04 and $0A share the ground return.
08:BDAA   8   8   CMP #$10
08:BDAC   8   8   BEQ $08:BDC3      ; State $10 uses the wall return.
08:BDAE   8   8   CMP #$12
08:BDB0   8   8   BEQ $08:BDC3      ; State $12 also uses the wall return.
08:BDB2   8   8   CMP #$14
08:BDB4   8   8   BEQ $08:BDC0      ; Include ground dash $14.
08:BDB6   8   8   CMP #$20
08:BDB8   8   8   BEQ $08:BDC0      ; Include dash recovery $20.
08:BDBA   8   8   CMP #$54
08:BDBC   8   8   BEQ $08:BDC0      ; Air dash $54 also takes the ground firing route.
08:BDBE   8   8   CMP #$56          ; Recovery $56 falls through with Z set. Other remaining states fall through with Z clear.
08:BDC0   8   8   REP #$40          ; REP #$40 clears V alone, preserving Z and both register widths.
08:BDC2   8   8   RTS
```

### 08:BDC3

Return the distinct wall result.

```asm
; Source    M   X   Instruction       Interpretation
08:BDC3   8   8   SEP #$40          ; SEP #$40 sets V alone. Equality from the incoming comparison still sets Z.
08:BDC5   8   8   RTS
```

### 08:BDC6

Return Z set only for explicitly accepted airborne states.

```asm
; Source    M   X   Instruction       Interpretation
08:BDC6   8   8   LDA $02           ; Re-read the player state.
08:BDC8   8   8   CMP #$06
08:BDCA   8   8   BEQ $08:BDDE      ; Match $06.
08:BDCC   8   8   CMP #$08
08:BDCE   8   8   BEQ $08:BDDE      ; Match $08.
08:BDD0   8   8   CMP #$24
08:BDD2   8   8   BEQ $08:BDDE      ; Match $24.
08:BDD4   8   8   CMP #$26
08:BDD6   8   8   BEQ $08:BDDE      ; Match $26.
08:BDD8   8   8   CMP #$28
08:BDDA   8   8   BEQ $08:BDDE      ; Match $28.
08:BDDC   8   8   CMP #$2A          ; The final comparison admits $2A or returns Z clear.
08:BDDE   8   8   RTS
```

### 08:BDDF

Gate the second stock on arm ownership, an unlocked fresh fire edge and the equipped Buster.

```asm
; Source    M   X   Instruction       Interpretation
08:BDDF   8   8   LDA $1FD0         ; Load the armor byte.
08:BDE2   8   8   BIT #$02
08:BDE4   8   8   BEQ $08:BE17      ; Arms mask $02 must be present.
08:BDE6   8   8   LDA $6E
08:BDE8   8   8   BNE $08:BE17      ; Any nonzero control lock bypasses the request.
08:BDEA   8   8   LDA #$40
08:BDEC   8   8   BIT $3B           ; Test mask $40 against the new-button byte.
08:BDEE   8   8   BEQ $08:BE17      ; Held fire alone does not request the second shot.
08:BDF0   8   8   LDA $8F
08:BDF2   8   8   BEQ $08:BE17      ; Require nonzero second stock. This helper never checks first stock.
08:BDF4   8   8   LDA $33
08:BDF6   8   8   BNE $08:BE17      ; Only weapon selection zero is eligible.
08:BDF8   8   8   JSR $BD9A         ; Reuse the first-release Z/V classification.
08:BDFB   8   8   BNE $08:BE0F      ; Remaining states require a second test for air admission.
08:BDFD   8   8   BVC $08:BE0C      ; Ground route branches directly to its setter.
08:BDFF   8   8   LDA #$06
08:BE01   8   8   STA $59           ; Wall route writes request $06.
08:BE03   8   8   LDA #$08
08:BE05   8   8   STA $A9           ; The auxiliary request byte is $08 for the second wall shot.
08:BE07   8   8   STZ $8F           ; Consume second stock immediately on this wall route.
08:BE09   8   8   JMP $BD51         ; Tail-call the display reset and return to the caller.
```

### 08:BE0C

Request the second ground state.

```asm
; Source    M   X   Instruction       Interpretation
08:BE0C   8   8   JMP $BAAB         ; Tail-call the ground setter with stock still intact.
```

### 08:BE0F

Accept a second airborne request only for a listed state.

```asm
; Source    M   X   Instruction       Interpretation
08:BE0F   8   8   JSR $BDC6         ; Reuse the six-state airborne test.
08:BE12   8   8   BNE $08:BE17      ; Reject other states without consuming stock here.
08:BE14   8   8   JMP $BAB9         ; Tail-call the second air setter.
```

### 08:BE17

Return from any rejected second request.

```asm
; Source    M   X   Instruction       Interpretation
08:BE17   8   8   RTS               ; No request or stock writes on this exit.
```

### 08:BE58

Check retained-shot notification independently of the fire edge.

```asm
; Source    M   X   Instruction       Interpretation
08:BE58   8   8   LDA $5B
08:BE5A   8   8   CMP #$01
08:BE5C   8   8   BNE $08:BE73      ; The display level must equal one.
08:BE5E   8   8   LDA $8E
08:BE60   8   8   BNE $08:BE73      ; Suppress while first stock remains.
08:BE62   8   8   LDA $8F
08:BE64   8   8   BEQ $08:BE73      ; Require second stock.
08:BE66   8   8   LDA $09CC
08:BE69   8   8   AND #$0F          ; Inspect the low four bits of the global counter.
08:BE6B   8   8   BNE $08:BE73      ; Skip the notification for nonzero residues.
08:BE6D   8   8   LDA #$07
08:BE6F   8   8   JSL $008549       ; Submit command $07. No stock is consumed.
08:BE73   8   8   RTS
```

### 08:C400

Restore the selection palette and return to eight-bit registers.

```asm
; Source    M   X   Instruction       Interpretation
08:C400   8   8   REP #$31          ; Clear carry and widen both registers.
08:C402  16  16   LDA $33
08:C404  16  16   AND #$00FF        ; Retain only the low byte of the weapon selection.
08:C407  16  16   ADC #$0100        ; The palette selector is $0100 plus the selected weapon byte.
08:C40A  16  16   TAY
08:C40B  16  16   JSL $018011       ; Pass the resulting Y value to the long helper.
08:C40F  16  16   SEP #$30          ; Both registers return to eight bits.
08:C411   8   8   STZ $00A1         ; Clear the byte at $00A1.
08:C414   8   8   INC $00A2         ; Increment $00A2.
08:C417   8   8   RTS
```

### 08:C664

Commit the new player state.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Update the main state byte from A.
08:C666   8   8   STZ $03           ; Reset the substate to zero. Neither stock is touched.
08:C668   8   8   RTS
```

## Sources

- `tools/parity/extract_armor_source.py`
- `docs/parity/player-armor-source.json`
- `docs/parity/x2-neon-dash-release.md`
- `XSharp/Engine/Players/SnesBusterChargeControl.cs`
- `XSharp/Engine/Entities/PlayerArmFiring.cs`
- `XSharp/Engine/PlayerX2ArmBuster.cs`
- `XSharp/Engine/Players/SnesArmFiringControl.cs`
- `XSharp.Tests/PlayerWallArmFiringTests.cs`

## Open questions

- No emulator, movie or host execution was performed. The local checks cover instruction boundaries, field references and pointer bytes, not per-frame equivalence.
- The review excludes ordinary charge release, most special-weapon and animation logic, and subsequent frame scheduling. Allocation failure proves only the immediate branch outcome.
- The data-bank $06 mapping for the indexed weapon-type reads follows the retained player armor evidence. These fragments do not establish the caller’s DBR setup or every upstream invariant for the two stock bytes.
- The display cleanup is shared between eight-bit wall callers and sixteen-bit allocator callers. The listed PHX and PLX widths describe the wall path. PHP and PLP preserve the actual incoming widths on the other path.
- Air-to-wall parity lead. At $08:AE9A and $08:AFEC before normal emission, a clear marker and nonzero stock convert the first or second shot into +$59/+$A9 values $08/$00 or $06/$08 and immediately clear the corresponding stock. Both transitions select state $12 through $BA57. The separate wall handler at $9BD9 tests +$59 and calls generic admission. In PlayerArmFiring.cs, AdvanceNativeArmFiring instead calls EmitNativeArmShot before cancelling the script and setting WALL_SLIDE. The host consumes stock only if FireX2StoredArmShot succeeds.
- Concrete comparison to capture. If a level-one first stock reaches this transition and request $08 persists through generic Buster admission, $06:AF22 maps it to type $03. FireX2StoredArmShot directly selects type $01 for level one. Also compare second stock, occupied slots, pose, direction and the update on which the weapon appears. The reviewed wall-shot fixture starts on the wall. It does not establish airborne-transition timing or request survival. No gameplay discrepancy or fixed frame delay has been demonstrated.
