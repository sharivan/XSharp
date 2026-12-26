# X2 — Aclanda body, linked head and allocation failures

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. The type 3 ID $5B veneer at $80:FE21 reaches $29:AE7B. The low nibble is already a word-table byte offset, zero for the placed body and two for a head created in a second enemy slot. The owner uses +$35 as a one-byte head-loss flag. The head uses that same offset as a two-byte owner address. All eight placed rows match the local package coordinates and enemy_aclanda facing flags. Stage 02 has index 101, stage 07 has 8, 101, 108 and 120, and stage 09 has 13, 22 and 92. Only stage 09 index 13 uses $40. All others use zero. The initial head allocation is attempted once. Failure leaves the loss flag at zero. A later head attack can then wait indefinitely without a child to acknowledge it. A failed projectile allocation instead advances the attack and consumes that firing opportunity. These are conditional static paths, not observed failures in the existing replay.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 direct page | +$0A | 1 | ID $5B is shared by the placed body and the spawned head. | `80:D221`, `29:AED7`, `29:B1A1` |
| Type 3 direct page | +$0B | 1 | Raw low nibble indexes the part table. Placed values zero and $40 are bodies. The internally assigned value two is a head. | `29:AE7B`, `29:AE97`, `29:AEDC` |
| Type 3 direct page | +$01 | 1 | Part-specific phase offset. Zero initializes, two updates and four destroys. | `29:AE88`, `29:AF15`, `29:B151`, `29:B1B1`, `29:B1CB` |
| Type 3 direct page | +$02 | 1 | Body attack offsets zero, two, four and six select wait, narrow, wide or head request. Head attack offsets zero and two select idle or firing. | `29:AEFA`, `29:AF72`, `29:B193`, `29:B1E1`, `29:B1EC`, `29:B321` |
| Type 3 direct page | +$03 | 1 | Even substate offset for each current attack. The head can clear the owner substate at completion. | `29:AECA`, `29:AF77`, `29:B02A`, `29:B1F5`, `29:B324` |
| Type 3 direct page | +$0F | 1 | Bit seven marks the terminal animation entry tested before advancing. | `29:AF8C`, `29:B043`, `29:B056`, `29:B20E`, `29:B246`, `29:B29D` |
| Type 3 direct page | +$11 | 1 | Bit six denotes right facing. Word BIT at +$10 sees this as bit 14. Bits one to three are cached and reapplied. | `29:AE9D`, `29:AEE1`, `29:AEF8`, `29:AFB9`, `29:B166`, `29:B191`, `29:B26A` |
| Type 3 direct page | +$20 | 2 | Offset in inherited bank $06. Body $DA6A has signed center (-1,-5) and radii (20,13). Head $DA6E has center (15,-27) and radii (3,16). | `29:AEBC`, `29:B183` |
| Type 3 direct page | +$26 | 1 | Contact damage is four for the body and two for the head. | `29:AEA9`, `29:B172` |
| Type 3 direct page | +$27 | 1 | Low seven bits encode remaining HP. Body starts with 48, head with 24. | `29:AEA5`, `29:AF0D`, `29:B16E`, `29:B1A8`, `29:B1C3` |
| Type 3 direct page | +$28 | 1 | Body and head independently select damage rows three and two. | `29:AEAD`, `29:B176` |
| Type 3 direct page | +$34 | 1 | Mask $0E from the original flags. Copied back with TSB before the local attack step. | `29:AEA1`, `29:AEF6`, `29:B16A`, `29:B18F` |
| Body direct page | +$33 | 1 | Countdown in admitted updates. Thirty for decisions or recovery, sixty between shots. The head writes thirty at completion. | `29:AEC8`, `29:AF31`, `29:AF9C`, `29:B066`, `29:B0B1`, `29:B31E` |
| Body direct page | +$35 | 1 | Head-loss marker. Zero on creation, including failed child allocation. Head destruction increments the byte. | `29:AEB5`, `29:AF3F`, `29:B103`, `29:B332` |
| Head direct page | +$35 | 2 | Owner slot offset captured from the body direct page. Used for command reads, validation, completion and loss notification. | `29:AEF1`, `29:B19A`, `29:B1DF`, `29:B31A`, `29:B330` |
| Data bank $06 | $DA72 + index | 1 | Thirty-two attack bytes. Index is a random low nibble plus sixteen below 150 pixels. Values are dispatch offsets two, four and six. | `29:AF58`, `29:AF61`, `29:AF6F` |
| Projectile slot at X | +$0B | 1 | Projectile ID $29 uses subtype zero for narrow, two for wide and four for both head trajectories. | `29:AFAC`, `29:AFFB`, `29:B078`, `29:B0C3`, `29:B25A`, `29:B2B1` |
| Projectile slot at X | +$38 | 2 | The four body firing sites store the body direct page here. The two head firing sites set explicit velocity instead. | `29:AFD1`, `29:B020`, `29:B09D`, `29:B0E8` |
| Projectile slot at X | +$1A | 4 | Signed 8.8 X and upward Y words for head projectiles. Short shots start at four pixels per step horizontally and zero vertically. Long shots use the solver outputs. | `29:B274`, `29:B277`, `29:B2F6`, `29:B2FC` |
| Data bank $06 | $B0B6 | 3 | First three weights of drop row four sum to 256. No subsequent bucket is reachable for this row. | `08:E000`, `08:E003` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC44` | `21 FE` | `80` | `80:FE21` | `80:D225` | Program-bank word at $FB8E plus $B6 selects the body and head veneer. |
| `80:FE22` | `7B AE 29` | encoded | `29:AE7B` | `80:FE21` | Long call from the ID $5B bridge. |
| `29:AE84` | `88 AE` | `29` | `29:AE88` | `29:AE80` | Part selector byte offset $00 in the bank-$29 word table at $AE84. |
| `29:AE86` | `51 B1` | `29` | `29:B151` | `29:AE80` | Part selector byte offset $02 in the bank-$29 word table at $AE84. |
| `29:AE8D` | `93 AE` | `29` | `29:AE93` | `29:AE8A` | Body phase byte offset $00 in the bank-$29 word table at $AE8D. |
| `29:AE8F` | `F6 AE` | `29` | `29:AEF6` | `29:AE8A` | Body phase byte offset $02 in the bank-$29 word table at $AE8D. |
| `29:AE91` | `10 B1` | `29` | `29:B110` | `29:AE8A` | Body phase byte offset $04 in the bank-$29 word table at $AE8D. |
| `29:AF29` | `31 AF` | `29` | `29:AF31` | `29:AEFC` | Body attack byte offset $00 in the bank-$29 word table at $AF29. |
| `29:AF2B` | `77 AF` | `29` | `29:AF77` | `29:AEFC` | Body attack byte offset $02 in the bank-$29 word table at $AF29. |
| `29:AF2D` | `2A B0` | `29` | `29:B02A` | `29:AEFC` | Body attack byte offset $04 in the bank-$29 word table at $AF29. |
| `29:AF2F` | `03 B1` | `29` | `29:B103` | `29:AEFC` | Body attack byte offset $06 in the bank-$29 word table at $AF29. |
| `29:AF7C` | `82 AF` | `29` | `29:AF82` | `29:AF79` | Narrow volley byte offset $00 in the bank-$29 word table at $AF7C. |
| `29:AF7E` | `8C AF` | `29` | `29:AF8C` | `29:AF79` | Narrow volley byte offset $02 in the bank-$29 word table at $AF7C. |
| `29:AF80` | `DB AF` | `29` | `29:AFDB` | `29:AF79` | Narrow volley byte offset $04 in the bank-$29 word table at $AF7C. |
| `29:B02F` | `39 B0` | `29` | `29:B039` | `29:B02C` | Wide volley byte offset $00 in the bank-$29 word table at $B02F. |
| `29:B031` | `43 B0` | `29` | `29:B043` | `29:B02C` | Wide volley byte offset $02 in the bank-$29 word table at $B02F. |
| `29:B033` | `56 B0` | `29` | `29:B056` | `29:B02C` | Wide volley byte offset $04 in the bank-$29 word table at $B02F. |
| `29:B035` | `A7 B0` | `29` | `29:B0A7` | `29:B02C` | Wide volley byte offset $06 in the bank-$29 word table at $B02F. |
| `29:B037` | `F2 B0` | `29` | `29:B0F2` | `29:B02C` | Wide volley byte offset $08 in the bank-$29 word table at $B02F. |
| `29:B156` | `5C B1` | `29` | `29:B15C` | `29:B153` | Head phase byte offset $00 in the bank-$29 word table at $B156. |
| `29:B158` | `8F B1` | `29` | `29:B18F` | `29:B153` | Head phase byte offset $02 in the bank-$29 word table at $B156. |
| `29:B15A` | `2E B3` | `29` | `29:B32E` | `29:B153` | Head phase byte offset $04 in the bank-$29 word table at $B156. |
| `29:B1D9` | `DD B1` | `29` | `29:B1DD` | `29:B195` | Head attack byte offset $00 in the bank-$29 word table at $B1D9. |
| `29:B1DB` | `F5 B1` | `29` | `29:B1F5` | `29:B195` | Head attack byte offset $02 in the bank-$29 word table at $B1D9. |
| `29:B1FA` | `04 B2` | `29` | `29:B204` | `29:B1F7` | Head firing byte offset $00 in the bank-$29 word table at $B1FA. |
| `29:B1FC` | `0E B2` | `29` | `29:B20E` | `29:B1F7` | Head firing byte offset $02 in the bank-$29 word table at $B1FA. |
| `29:B1FE` | `46 B2` | `29` | `29:B246` | `29:B1F7` | Head firing byte offset $04 in the bank-$29 word table at $B1FA. |
| `29:B200` | `9D B2` | `29` | `29:B29D` | `29:B1F7` | Head firing byte offset $06 in the bank-$29 word table at $B1FA. |
| `29:B202` | `18 B3` | `29` | `29:B318` | `29:B1F7` | Head firing byte offset $08 in the bank-$29 word table at $B1FA. |
| `29:AECD` | `E5 DA 00` | encoded | `00:DAE5` | `29:AECC` | Single head allocation attempt. |
| `29:AF3A` | `25 F6 08` | encoded | `08:F625` | `29:AF39` | Facing gate. |
| `29:AF65` | `42 CB 08` | encoded | `08:CB42` | `29:AF64` | Random attack choice. |
| `29:AF1A` | `13 D8 00` | encoded | `00:D813` | `29:AF19` | Broad camera test after damage. |
| `29:AF25` | `4B DB 00` | encoded | `00:DB4B` | `29:AF24` | Placement-aware release. |
| `29:AF9F` | `1C DB 00` | encoded | `00:DB1C` | `29:AF9E` | First narrow attempt. |
| `29:AFEE` | `1C DB 00` | encoded | `00:DB1C` | `29:AFED` | Second narrow attempt. |
| `29:B069` | `1C DB 00` | encoded | `00:DB1C` | `29:B068` | First wide attempt. |
| `29:B0B4` | `1C DB 00` | encoded | `00:DB1C` | `29:B0B3` | Second wide attempt. |
| `29:B24B` | `1C DB 00` | encoded | `00:DB1C` | `29:B24A` | Short head attempt. |
| `29:B2A2` | `1C DB 00` | encoded | `00:DB1C` | `29:B2A1` | Long head attempt. |
| `29:B2EF` | `C1 81 04` | encoded | `04:81C1` | `29:B2EE` | Head launch velocity calculation. |
| `29:B111` | `F0 E0 08` | encoded | `08:E0F0` | `29:B110` | Explosion attempt before debris. |
| `29:B149` | `F5 DF 08` | encoded | `08:DFF5` | `29:B148` | Body drop row four. |
| `29:B14D` | `5C DB 00` | encoded | `00:DB5C` | `29:B14C` | Body destruction without placement release. |
| `29:B1D5` | `5C DB 00` | encoded | `00:DB5C` | `29:B1D4` | Inactive-owner retirement. |
| `29:B357` | `5C DB 00` | encoded | `00:DB5C` | `29:B356` | Head destruction retirement. |
| `29:B35F` | `97 DA 00` | encoded | `00:DA97` | `29:B35E` | Body fragment allocation. |
| `29:B38C` | `97 DA 00` | encoded | `00:DA97` | `29:B38B` | Head fragment allocation. |
| `29:B117` | `5B B3` | `29` | `29:B35B` | `29:B116` | First of ten body fragment calls. |
| `29:B340` | `88 B3` | `29` | `29:B388` | `29:B33F` | First of five head fragment calls. |
| `08:E00D` | `35 E0` | `08` | `08:E035` | `08:E00A` | Bucket zero returns without a drop. |
| `08:E00F` | `2A E0` | `08` | `08:E02A` | `08:E00A` | Bucket one selects item subtype two. |
| `08:E011` | `26 E0` | `08` | `08:E026` | `08:E00A` | Bucket two selects item subtype zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D21B

Type 3 dispatch in the high ROM mirror used by the extractor. The actor loop establishes byte indices.

```asm
; Source    M   X   Instruction       Interpretation
80:D21B  16   8   SEP #$20          ; Return A to byte mode after the ordinary coordinate backup.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit 7 of the local presentation flags.
80:D221   8   8   LDA $0A           ; Load $5B from the slot ID.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Doubling the ID gives offset $B6 from $FB8E. No local bounds check.
```

### 80:FE21

Slot $80:FC44 selects this JSL and RTS veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FE21   8   8   JSL $29AE7B       ; Call bank $29 without changing the actor direct page.
80:FE25   8   8   RTS               ; Ordinary paths return M8/X8. Some retirement paths retain X16, which does not change RTS.
```

### 29:AE7B

Low nibble selects the part by raw byte offset.

```asm
; Source    M   X   Instruction       Interpretation
29:AE7B   8   8   LDA $0B
29:AE7D   8   8   AND #$0F          ; Keep the low nibble without doubling it.
29:AE7F   8   8   TAX
29:AE80   8   8   JSR ($AE84,X)     ; Only offsets zero and two are established before code resumes at $AE88.
29:AE83   8   8   RTL               ; Return to the same-bank veneer. The return encoding is independent of index width.
```

### 29:AE88

Body phases.

```asm
; Source    M   X   Instruction       Interpretation
29:AE88   8   8   LDX $01
29:AE8A   8   8   JMP ($AE8D,X)     ; Three adjacent word targets use byte offsets zero, two and four.
```

### 29:AE93

Body setup. The default initializer puts phase two in +$01 and returns with byte widths.

```asm
; Source    M   X   Instruction       Interpretation
29:AE93   8   8   JSL $00DA22       ; Initialize the enemy defaults.
29:AE97   8   8   LDA $0B
29:AE99   8   8   AND #$F0          ; Keep the upper placement bits. Stage 09 index 13 supplies $40.
29:AE9B   8   8   ORA $11
29:AE9D   8   8   STA $11           ; Merge into the existing flags.
29:AE9F   8   8   AND #$0E
29:AEA1   8   8   STA $34           ; Cache bits 1 through 3 for subsequent processing.
29:AEA3   8   8   LDA #$30
29:AEA5   8   8   STA $27           ; Set 48 HP.
29:AEA7   8   8   LDA #$04
29:AEA9   8   8   STA $26           ; Set contact damage four.
29:AEAB   8   8   LDA #$03
29:AEAD   8   8   STA $28           ; Select damage row three.
29:AEAF   8   8   LDA #$04
29:AEB1   8   8   STA $12           ; Set the presentation selector to four.
29:AEB3   8   8   STZ $2F
29:AEB5   8   8   STZ $35           ; Clear the one-byte head-loss flag before attempting allocation.
29:AEB7   8   8   REP #$20
29:AEB9  16   8   LDA #$DA6A
29:AEBC  16   8   STA $20           ; Install receiver offset $DA6A with word A.
29:AEBE  16   8   SEP #$20
29:AEC0   8   8   LDA #$00
29:AEC2   8   8   JSL $08C690       ; Select animation zero with the original width restored on return.
29:AEC6   8   8   LDA #$1E
29:AEC8   8   8   STA $33           ; Initialize the wait to 30.
29:AECA   8   8   STZ $03           ; Clear the secondary attack state.
29:AECC   8   8   JSL $00DAE5       ; Attempt one allocation from the fifteen-slot enemy pool. Both results return M8/X16.
```

### 29:AED0

The successful allocator leaves a full low-WRAM address in X.

```asm
; Source    M   X   Instruction       Interpretation
29:AED0   8  16   BNE $29:AEF6      ; Failure goes directly to the body update, without a loss marker or retry.
29:AED2   8  16   INC $0000,X       ; Activate the new slot.
29:AED5   8  16   LDA #$5B
29:AED7   8  16   STA $000A,X       ; Reuse ID $5B.
29:AEDA   8  16   LDA #$02
29:AEDC   8  16   STA $000B,X       ; Set subtype two to select the head dispatch.
29:AEDF   8  16   LDA $11
29:AEE1   8  16   STA $0011,X       ; Copy the body flags including facing.
29:AEE4   8  16   REP #$20
29:AEE6  16  16   LDA $05
29:AEE8  16  16   STA $0005,X       ; Copy integer X only.
29:AEEB  16  16   LDA $08
29:AEED  16  16   STA $0008,X       ; Copy integer Y only.
29:AEF0  16  16   TDC               ; TDC reads the owner slot address, not the new slot.
29:AEF1  16  16   STA $0035,X       ; Store the owner word at child +$35.
29:AEF4  16  16   SEP #$20          ; Narrow A. X remains a word until later code.
```

### 29:AEF6

Phase two normally enters with byte indices. The first fallthrough after allocation has X16.

```asm
; Source    M   X   Instruction       Interpretation
29:AEF6   8   8   LDA $34
29:AEF8   8   8   TSB $11           ; Reapply cached flag bits.
29:AEFA   8   8   LDX $02           ; On the initial X16 path the high byte of the index comes from +$03, just cleared. Ordinary dispatch uses +$02 alone.
29:AEFC   8   8   JSR ($AF29,X)     ; Invoke the attack before either collision service.
```

### 29:AEFF

Body contact, damage and camera exit. The first service explicitly widens X internally.

```asm
; Source    M   X   Instruction       Interpretation
29:AEFF   8   8   JSL $08D752       ; Contact runs before the incoming weapon check. X can also be 16 bits after an allocation.
29:AF03   8   8   JSL $08D79A       ; Run the damage service.
29:AF07   8   8   BEQ $29:AF19      ; Zero skips the response.
29:AF09   8   8   LDA #$0E
29:AF0B   8   8   TRB $11           ; Clear mask $0E from the flags.
29:AF0D   8   8   LDA $27
29:AF0F   8   8   AND #$7F
29:AF11   8   8   BNE $29:AF19      ; Remaining HP in bits zero through six skips destruction.
29:AF13   8   8   LDA #$04
29:AF15   8   8   STA $01           ; Mark phase four for a later dispatch.
29:AF17   8   8   STZ $02           ; Clear attack even though the culling test still follows.
29:AF19   8   8   JSL $00D813       ; Relative X from -64 to 319 and Y from -64 to 287 pass the broad window.
29:AF1D   8   8   BCS $29:AF24      ; Carry set uses placement-aware release before any later destruction dispatch.
29:AF1F   8   8   JSL $00D859       ; The tighter presentation check is independent of retirement.
29:AF23   8   8   RTS
```

### 29:AF24

Outside the broad window.

```asm
; Source    M   X   Instruction       Interpretation
29:AF24   8   8   JSL $00DB4B       ; $00:DB4B clears the placement status if the pointer at +$0C is nonzero, then clears slot words.
```

### 29:AF28

Return after offscreen release.

```asm
; Source    M   X   Instruction       Interpretation
29:AF28   8  16   RTS               ; The helper leaves word indices for this return.
```

### 29:AF31

Wait phase. This entry is also called on the initialization update.

```asm
; Source    M   X   Instruction       Interpretation
29:AF31   8   8   DEC $33           ; Decrement the countdown immediately. A fresh 30 therefore becomes 29 on entry.
29:AF33   8   8   BNE $29:AF76      ; A surviving counter returns without advancing the animation.
29:AF35   8   8   LDA #$1E
29:AF37   8   8   STA $33           ; Reload 30 before checking facing.
29:AF39   8   8   JSL $08F625       ; The facing helper compares signed X difference. Equality is accepted only for left facing.
29:AF3D   8   8   BCC $29:AF76      ; Carry clear rejects this attempt without drawing a random number.
29:AF3F   8   8   LDA $35
29:AF41   8   8   BEQ $29:AF47      ; A zero loss flag allows all three attacks.
29:AF43   8   8   LDA #$04
29:AF45   8   8   BRA $29:AF72      ; A lost head forces attack four without consuming the random draw.
```

### 29:AF47

Distance-dependent attack choice in the inherited data bank.

```asm
; Source    M   X   Instruction       Interpretation
29:AF47   8   8   REP #$20
29:AF49  16   8   STZ $0000         ; Clear a word of scratch before selecting a table half.
29:AF4C  16   8   LDA $05
29:AF4E  16   8   SEC
29:AF4F  16   8   SBC $09DD         ; Subtract player X from integer body X.
29:AF52  16   8   BPL $29:AF58      ; Take the magnitude for negative differences.
29:AF54  16   8   EOR #$FFFF
29:AF57  16   8   INC A
29:AF58  16   8   CMP #$0096        ; Compare with 150 pixels.
29:AF5B  16   8   SEP #$20
29:AF5D   8   8   BPL $29:AF64      ; A clear sign selects the first half, including equality.
29:AF5F   8   8   LDA #$10
29:AF61   8   8   STA $0000         ; For ordinary distances below 150 use offset sixteen.
29:AF64   8   8   JSL $08CB42       ; Draw once.
29:AF68   8   8   AND #$0F
29:AF6A   8   8   CLC
29:AF6B   8   8   ADC $0000         ; Add the low random nibble to the selected half.
29:AF6E   8   8   TAX
29:AF6F   8   8   LDA $DA72,X       ; DB=$06 gives 3, 3 and 10 choices for attacks two, four and six at distance 150 or more. Below 150 the counts are 4, 5 and 7.
29:AF72   8   8   STA $02           ; Store the attack for the next dispatch.
29:AF74   8   8   STZ $03           ; Reset the attack substate.
29:AF76   8   8   RTS
```

### 29:AF77

Narrow volley has three byte offsets.

```asm
; Source    M   X   Instruction       Interpretation
29:AF77   8   8   LDX $03
29:AF79   8   8   JMP ($AF7C,X)     ; Dispatch through the three words starting at $AF7C.
```

### 29:AF82

Narrow volley setup immediately checks the selected animation marker.

```asm
; Source    M   X   Instruction       Interpretation
29:AF82   8   8   LDA #$02
29:AF84   8   8   STA $03           ; Enter substate two.
29:AF86   8   8   LDA #$01
29:AF88   8   8   JSL $08C690       ; Install animation one.
29:AF8C   8   8   BIT $0F
29:AF8E   8   8   BPL $29:AFD6      ; Without bit seven of +$0F, advance only.
29:AF90   8   8   LDA #$04
29:AF92   8   8   STA $03           ; Set substate four before firing.
29:AF94   8   8   LDA #$00
29:AF96   8   8   JSL $08C690       ; Restore animation zero.
29:AF9A   8   8   LDA #$3C
29:AF9C   8   8   STA $33           ; Prepare the sixty-update interval.
29:AF9E   8   8   JSL $00DB1C       ; Request the first projectile with X16 on return.
```

### 29:AFA2

First narrow shot. The common animation tail also accepts a no-marker path with byte indices.

```asm
; Source    M   X   Instruction       Interpretation
29:AFA2   8  16   BNE $29:AFD6      ; Failure skips all slot writes and leaves the delay running.
29:AFA4   8  16   INC $0000,X       ; Activate the allocated projectile.
29:AFA7   8  16   LDA #$29
29:AFA9   8  16   STA $000A,X       ; ID $29 in the projectile pool.
29:AFAC   8  16   STZ $000B,X       ; Subtype zero is the narrow body projectile.
29:AFAF   8  16   LDA $11
29:AFB1   8  16   STA $0011,X       ; Copy facing flags.
29:AFB4   8  16   REP #$20
29:AFB6  16  16   LDA #$FFEA
29:AFB9  16  16   BIT $10
29:AFBB  16  16   BVC $29:AFC1      ; BIT on the word at +$10 reads bit six of +$11 into V. Keep -22 for left and negate for right.
29:AFBD  16  16   EOR #$FFFF
29:AFC0  16  16   INC A
29:AFC1  16  16   CLC
29:AFC2  16  16   ADC $05
29:AFC4  16  16   STA $0005,X       ; Store integer X at that offset.
29:AFC7  16  16   LDA $08
29:AFC9  16  16   CLC
29:AFCA  16  16   ADC #$FFF4
29:AFCD  16  16   STA $0008,X       ; Y is twelve pixels above the body.
29:AFD0  16  16   TDC
29:AFD1  16  16   STA $0038,X       ; Store the owner address in projectile +$38.
29:AFD4  16  16   SEP #$20
29:AFD6   8  16   JSL $08C673       ; Advance animation on the firing update or while waiting for the marker.
29:AFDA   8  16   RTS
```

### 29:AFDB

Second narrow shot returns to wait before the allocation attempt.

```asm
; Source    M   X   Instruction       Interpretation
29:AFDB   8   8   DEC $33
29:AFDD   8   8   BNE $29:B025      ; A surviving delay advances the animation only.
29:AFDF   8   8   STZ $02           ; Clear attack and substate.
29:AFE1   8   8   STZ $03
29:AFE3   8   8   LDA #$00
29:AFE5   8   8   JSL $08C690       ; Reinstall animation zero.
29:AFE9   8   8   LDA #$1E
29:AFEB   8   8   STA $33           ; Reset wait to thirty.
29:AFED   8   8   JSL $00DB1C       ; The shot is not retried on pool failure.
```

### 29:AFF1

Second narrow shot at ten pixels horizontal separation.

```asm
; Source    M   X   Instruction       Interpretation
29:AFF1   8  16   BNE $29:B025      ; Failure goes to the shared animation tail.
29:AFF3   8  16   INC $0000,X
29:AFF6   8  16   LDA #$29
29:AFF8   8  16   STA $000A,X       ; Store projectile ID $29.
29:AFFB   8  16   STZ $000B,X       ; Subtype zero.
29:AFFE   8  16   LDA $11
29:B000   8  16   STA $0011,X       ; Copy flags.
29:B003   8  16   REP #$20
29:B005  16  16   LDA #$FFF6
29:B008  16  16   BIT $10
29:B00A  16  16   BVC $29:B010      ; Keep -10 for left or negate for right.
29:B00C  16  16   EOR #$FFFF
29:B00F  16  16   INC A
29:B010  16  16   CLC
29:B011  16  16   ADC $05
29:B013  16  16   STA $0005,X       ; Write integer X.
29:B016  16  16   LDA $08
29:B018  16  16   CLC
29:B019  16  16   ADC #$FFF4
29:B01C  16  16   STA $0008,X       ; Store Y minus twelve.
29:B01F  16  16   TDC
29:B020  16  16   STA $0038,X       ; Link this shot to the body.
29:B023  16  16   SEP #$20
29:B025   8  16   JSL $08C673       ; Advance animation. The delay branch can also reach this tail with X8.
29:B029   8  16   RTS
```

### 29:B02A

Wide volley has five substates.

```asm
; Source    M   X   Instruction       Interpretation
29:B02A   8   8   LDX $03
29:B02C   8   8   JMP ($B02F,X)     ; The five word targets start at $B02F.
```

### 29:B039

The first marker changes from animation one to five.

```asm
; Source    M   X   Instruction       Interpretation
29:B039   8   8   LDA #$02
29:B03B   8   8   STA $03           ; Select substate two.
29:B03D   8   8   LDA #$01
29:B03F   8   8   JSL $08C690       ; Start animation one.
29:B043   8   8   BIT $0F
29:B045   8   8   BPL $29:B051      ; Wait for a terminal marker.
29:B047   8   8   LDA #$04
29:B049   8   8   STA $03           ; Select substate four.
29:B04B   8   8   LDA #$05
29:B04D   8   8   JSL $08C690       ; Begin animation five.
29:B051   8   8   JSL $08C673       ; Advance on both paths.
29:B055   8   8   RTS
```

### 29:B056

Second marker starts the wide volley.

```asm
; Source    M   X   Instruction       Interpretation
29:B056   8   8   BIT $0F
29:B058   8   8   BPL $29:B0A2      ; A missing marker skips allocation.
29:B05A   8   8   LDA #$06
29:B05C   8   8   STA $03           ; Select substate six.
29:B05E   8   8   LDA #$06
29:B060   8   8   JSL $08C690       ; Begin animation six.
29:B064   8   8   LDA #$3C
29:B066   8   8   STA $33           ; Set the sixty-update interval before allocation.
29:B068   8   8   JSL $00DB1C       ; Reserve a projectile slot.
```

### 29:B06C

First wide shot.

```asm
; Source    M   X   Instruction       Interpretation
29:B06C   8  16   BNE $29:B0A2      ; Skip the writes when no slot is available.
29:B06E   8  16   INC $0000,X
29:B071   8  16   LDA #$29
29:B073   8  16   STA $000A,X       ; Install ID $29.
29:B076   8  16   LDA #$02
29:B078   8  16   STA $000B,X       ; Subtype two selects the wide projectile.
29:B07B   8  16   LDA $11
29:B07D   8  16   STA $0011,X       ; Copy flags.
29:B080   8  16   REP #$20
29:B082  16  16   LDA #$FFEA
29:B085  16  16   BIT $10
29:B087  16  16   BVC $29:B08D      ; Use -22 for left, +22 for right.
29:B089  16  16   EOR #$FFFF
29:B08C  16  16   INC A
29:B08D  16  16   CLC
29:B08E  16  16   ADC $05
29:B090  16  16   STA $0005,X       ; Store X.
29:B093  16  16   LDA $08
29:B095  16  16   CLC
29:B096  16  16   ADC #$FFF4
29:B099  16  16   STA $0008,X       ; Store Y minus twelve.
29:B09C  16  16   TDC
29:B09D  16  16   STA $0038,X       ; Store the body direct page at projectile +$38.
29:B0A0  16  16   SEP #$20
29:B0A2   8  16   JSL $08C673       ; Advance animation. The no-marker path may have X8.
29:B0A6   8  16   RTS
```

### 29:B0A7

Second wide shot follows the sixty-update delay.

```asm
; Source    M   X   Instruction       Interpretation
29:B0A7   8   8   DEC $33
29:B0A9   8   8   BNE $29:B0ED      ; A surviving count skips allocation.
29:B0AB   8   8   LDA #$08
29:B0AD   8   8   STA $03           ; Enter substate eight.
29:B0AF   8   8   LDA #$1E
29:B0B1   8   8   STA $33           ; Set a further thirty-update recovery.
29:B0B3   8   8   JSL $00DB1C       ; Attempt the second wide projectile.
```

### 29:B0B7

Second wide shot.

```asm
; Source    M   X   Instruction       Interpretation
29:B0B7   8  16   BNE $29:B0ED      ; Allocation failure leaves substate eight active.
29:B0B9   8  16   INC $0000,X
29:B0BC   8  16   LDA #$29
29:B0BE   8  16   STA $000A,X       ; Write ID $29.
29:B0C1   8  16   LDA #$02
29:B0C3   8  16   STA $000B,X       ; Set subtype two.
29:B0C6   8  16   LDA $11
29:B0C8   8  16   STA $0011,X       ; Copy flags.
29:B0CB   8  16   REP #$20
29:B0CD  16  16   LDA #$FFF6
29:B0D0  16  16   BIT $10
29:B0D2  16  16   BVC $29:B0D8      ; Keep -10 for left or negate for right.
29:B0D4  16  16   EOR #$FFFF
29:B0D7  16  16   INC A
29:B0D8  16  16   CLC
29:B0D9  16  16   ADC $05
29:B0DB  16  16   STA $0005,X       ; Store X.
29:B0DE  16  16   LDA $08
29:B0E0  16  16   CLC
29:B0E1  16  16   ADC #$FFF4
29:B0E4  16  16   STA $0008,X       ; Store Y minus twelve.
29:B0E7  16  16   TDC
29:B0E8  16  16   STA $0038,X       ; Write the body link.
29:B0EB  16  16   SEP #$20
29:B0ED   8  16   JSL $08C673       ; Advance animation six. The nonexpired delay path can arrive with X8.
29:B0F1   8  16   RTS
```

### 29:B0F2

Wide recovery does not select animation zero.

```asm
; Source    M   X   Instruction       Interpretation
29:B0F2   8   8   DEC $33
29:B0F4   8   8   BNE $29:B0FE      ; Until expiration only advance the current animation.
29:B0F6   8   8   STZ $02           ; Clear attack and substate.
29:B0F8   8   8   STZ $03
29:B0FA   8   8   LDA #$1E
29:B0FC   8   8   STA $33           ; Reload thirty for the separate wait phase.
29:B0FE   8   8   JSL $08C673       ; Keep advancing animation six on the transition.
29:B102   8   8   RTS
```

### 29:B103

A head attack waits for a response, not a countdown.

```asm
; Source    M   X   Instruction       Interpretation
29:B103   8   8   LDA $35
29:B105   8   8   BEQ $29:B10F      ; If +$35 is zero, return indefinitely until a child completes or loss is recorded.
29:B107   8   8   STZ $02           ; On loss clear attack and substate.
29:B109   8   8   STZ $03
29:B10B   8   8   LDA #$1E
29:B10D   8   8   STA $33           ; Restart the thirty-update wait.
29:B10F   8   8   RTS
```

### 29:B110

Body destruction. The fragment helper saves and restores status for each request.

```asm
; Source    M   X   Instruction       Interpretation
29:B110   8   8   JSL $08E0F0       ; Attempt the explosion before the fragment requests.
29:B114   8   8   LDY #$18
29:B116   8   8   JSR $B35B         ; Two requests each for selectors $18, $19, $1A, $1B and $1C follow.
29:B119   8   8   LDY #$18
29:B11B   8   8   JSR $B35B
29:B11E   8   8   LDY #$19
29:B120   8   8   JSR $B35B
29:B123   8   8   LDY #$19
29:B125   8   8   JSR $B35B
29:B128   8   8   LDY #$1A
29:B12A   8   8   JSR $B35B
29:B12D   8   8   LDY #$1A
29:B12F   8   8   JSR $B35B
29:B132   8   8   LDY #$1B
29:B134   8   8   JSR $B35B
29:B137   8   8   LDY #$1B
29:B139   8   8   JSR $B35B
29:B13C   8   8   LDY #$1C
29:B13E   8   8   JSR $B35B
29:B141   8   8   LDY #$1C
29:B143   8   8   JSR $B35B         ; Submit the tenth request independently of previous success.
29:B146   8   8   LDA #$04
29:B148   8   8   JSL $08DFF5       ; Use drop row four after the fragment allocation attempts.
29:B14C   8   8   JSL $00DB5C       ; $00:DB5C clears the local slot without releasing the source placement.
29:B150   8   8   RTS
```

### 29:B151

Head phases.

```asm
; Source    M   X   Instruction       Interpretation
29:B151   8   8   LDX $01
29:B153   8   8   JMP ($B156,X)     ; The head has its own three-word phase table.
```

### 29:B15C

Head setup falls through to its normal update.

```asm
; Source    M   X   Instruction       Interpretation
29:B15C   8   8   LDA $11
29:B15E   8   8   STA $33           ; Preserve the inherited flags in +$33 across the default initializer.
29:B160   8   8   JSL $00DA22       ; Set phase two and initialize common fields.
29:B164   8   8   LDA $33
29:B166   8   8   STA $11           ; Restore the parent-facing flags.
29:B168   8   8   AND #$0E
29:B16A   8   8   STA $34           ; Cache mask $0E.
29:B16C   8   8   LDA #$18
29:B16E   8   8   STA $27           ; Set 24 HP.
29:B170   8   8   LDA #$02
29:B172   8   8   STA $26           ; Set contact damage two.
29:B174   8   8   LDA #$02
29:B176   8   8   STA $28           ; Choose damage row two.
29:B178   8   8   LDA #$04
29:B17A   8   8   STA $12           ; Set the presentation selector.
29:B17C   8   8   STZ $2F
29:B17E   8   8   REP #$20
29:B180  16   8   LDA #$DA6E
29:B183  16   8   STA $20           ; Set the head receiver offset $DA6E.
29:B185  16   8   SEP #$20
29:B187   8   8   LDA #$0B
29:B189   8   8   JSL $08C690       ; Begin animation eleven.
29:B18D   8   8   STZ $03           ; Clear the local attack substate.
29:B18F   8   8   LDA $34
29:B191   8   8   TSB $11           ; Restore cached flag bits.
29:B193   8   8   LDX $02
29:B195   8   8   JSR ($B1D9,X)     ; Run head attack logic before validating the owner slot.
```

### 29:B198

After the head step, distinguish an inactive owner from a replaced or defeated owner.

```asm
; Source    M   X   Instruction       Interpretation
29:B198   8   8   REP #$10
29:B19A   8  16   LDX $35           ; Read the entire raw owner address.
29:B19C   8  16   LDA $0000,X
29:B19F   8  16   BEQ $29:B1D4      ; Inactive slot takes immediate local release, bypassing head destruction.
29:B1A1   8  16   LDA $000A,X
29:B1A4   8  16   CMP #$5B
29:B1A6   8  16   BNE $29:B1AF      ; An active slot with an ID other than $5B selects phase four.
29:B1A8   8  16   LDA $0027,X
29:B1AB   8  16   AND #$7F
29:B1AD   8  16   BNE $29:B1B3      ; For ID $5B, nonzero masked HP keeps the head active. The owner subtype is not checked here.
29:B1AF   8  16   LDA #$04
29:B1B1   8  16   STA $01           ; Request destruction for a wrong ID or exhausted owner.
29:B1B3   8  16   SEP #$10          ; Restore byte indices.
29:B1B5   8   8   JSL $08D752       ; Contact processing still follows the pending destruction request.
29:B1B9   8   8   JSL $08D79A       ; Check incoming weapon damage.
29:B1BD   8   8   BEQ $29:B1CF      ; Zero skips the response.
29:B1BF   8   8   LDA #$0E
29:B1C1   8   8   TRB $11           ; Clear mask $0E.
29:B1C3   8   8   LDA $27
29:B1C5   8   8   AND #$7F
29:B1C7   8   8   BNE $29:B1CF      ; Surviving HP skips the local death request.
29:B1C9   8   8   LDA #$04
29:B1CB   8   8   STA $01           ; Select phase four for a defeated head.
29:B1CD   8   8   STZ $02           ; Clear local attack.
29:B1CF   8   8   JSL $00D859       ; Use the presentation check without the body broad window.
29:B1D3   8   8   RTS
```

### 29:B1D4

The inactive-parent path keeps X16.

```asm
; Source    M   X   Instruction       Interpretation
29:B1D4   8  16   JSL $00DB5C       ; Clear the head slot through $00:DB5C without notifying the old owner or emitting fragments.
29:B1D8   8  16   RTS
```

### 29:B1DD

Idle head follows the body attack field.

```asm
; Source    M   X   Instruction       Interpretation
29:B1DD   8   8   REP #$10
29:B1DF   8  16   LDX $35           ; Load the owner slot address.
29:B1E1   8  16   LDA $0002,X       ; Read its attack before the later owner-validity check.
29:B1E4   8  16   SEP #$10
29:B1E6   8   8   CMP #$06
29:B1E8   8   8   BNE $29:B1F0      ; Only attack six starts the head protocol.
29:B1EA   8   8   LDA #$02
29:B1EC   8   8   STA $02           ; Select head attack two.
29:B1EE   8   8   STZ $03           ; Reset head substate.
29:B1F0   8   8   JSL $08C673       ; Advance the current animation on this handoff.
29:B1F4   8   8   RTS
```

### 29:B1F5

Five firing substates.

```asm
; Source    M   X   Instruction       Interpretation
29:B1F5   8   8   LDX $03
29:B1F7   8   8   JMP ($B1FA,X)     ; Raw offsets zero through eight in steps of two select the table at $B1FA.
```

### 29:B204

The first marker classifies the target by horizontal distance.

```asm
; Source    M   X   Instruction       Interpretation
29:B204   8   8   LDA #$02
29:B206   8   8   STA $03           ; Enter substate two.
29:B208   8   8   LDA #$0D
29:B20A   8   8   JSL $08C690       ; Begin animation thirteen and immediately inspect the marker.
29:B20E   8   8   BIT $0F
29:B210   8   8   BPL $29:B241      ; Without a marker, advance the current animation.
29:B212   8   8   LDA #$04
29:B214   8   8   STA $03           ; Stash substate four before the distance split.
29:B216   8   8   REP #$20
29:B218  16   8   LDA $05
29:B21A  16   8   SEC
29:B21B  16   8   SBC $09DD         ; Compute head X minus player X.
29:B21E  16   8   BPL $29:B224      ; Form the absolute distance.
29:B220  16   8   EOR #$FFFF
29:B223  16   8   INC A
29:B224  16   8   CMP #$0040
29:B227  16   8   SEP #$20
29:B229   8   8   BPL $29:B237      ; A nonnegative result of subtracting 64 selects the long branch. Equality belongs to that branch.
29:B22B   8   8   LDA #$04
29:B22D   8   8   STA $03           ; Below 64 pixels use substate four.
29:B22F   8   8   LDA #$0E
29:B231   8   8   JSL $08C690       ; Select animation fourteen.
29:B235   8   8   BRA $29:B241      ; Join the common advance.
```

### 29:B237

Long branch and common animation tail.

```asm
; Source    M   X   Instruction       Interpretation
29:B237   8   8   LDA #$06
29:B239   8   8   STA $03           ; Select substate six.
29:B23B   8   8   LDA #$0F
29:B23D   8   8   JSL $08C690       ; Begin animation fifteen.
29:B241   8   8   JSL $08C673       ; Advance after either selection or a missing marker.
29:B245   8   8   RTS
```

### 29:B246

Short head shot allocation.

```asm
; Source    M   X   Instruction       Interpretation
29:B246   8   8   BIT $0F
29:B248   8   8   BPL $29:B298      ; A missing terminal marker only advances animation.
29:B24A   8   8   JSL $00DB1C       ; Request a projectile. Return with X16 on success or failure.
```

### 29:B24E

Short head shot uses a fixed horizontal speed and no initial vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
29:B24E   8  16   BNE $29:B28C      ; On failure skip directly to the completion substate.
29:B250   8  16   INC $0000,X
29:B253   8  16   LDA #$29
29:B255   8  16   STA $000A,X       ; Store projectile ID $29.
29:B258   8  16   LDA #$04
29:B25A   8  16   STA $000B,X       ; Subtype four selects the common head projectile handler.
29:B25D   8  16   LDA $11
29:B25F   8  16   STA $0011,X       ; Copy flags.
29:B262   8  16   REP #$20
29:B264  16  16   LDA #$FC00
29:B267  16  16   LDY #$0007        ; Word Y holds +7 for left facing.
29:B26A  16  16   BIT $10
29:B26C  16  16   BVC $29:B274      ; Left retains VX=-1024 and offset +7. Right selects VX=1024 and offset -7.
29:B26E  16  16   LDA #$0400
29:B271  16  16   LDY #$FFF9
29:B274  16  16   STA $001A,X       ; Write signed VX in subpixels.
29:B277  16  16   STZ $001C,X       ; Clear VY.
29:B27A  16  16   TYA
29:B27B  16  16   CLC
29:B27C  16  16   ADC $05
29:B27E  16  16   STA $0005,X       ; Write launch X.
29:B281  16  16   LDA #$FFD4
29:B284  16  16   CLC
29:B285  16  16   ADC $08
29:B287  16  16   STA $0008,X       ; Launch Y is 44 pixels above the head origin.
29:B28A  16  16   SEP #$20
29:B28C   8  16   SEP #$10          ; Narrow the indices on both allocation outcomes.
29:B28E   8   8   LDA #$08
29:B290   8   8   STA $03           ; Always select completion substate eight after the attempt.
29:B292   8   8   LDA #$0B
29:B294   8   8   JSL $08C690       ; Select animation eleven.
29:B298   8   8   JSL $08C673       ; Advance animation.
29:B29C   8   8   RTS
```

### 29:B29D

Long head shot allocation.

```asm
; Source    M   X   Instruction       Interpretation
29:B29D   8   8   BIT $0F
29:B29F   8   8   BPL $29:B313      ; Without a marker only advance animation.
29:B2A1   8   8   JSL $00DB1C       ; Return a projectile address in word X if successful.
```

### 29:B2A5

Long head shot shares subtype four but supplies a calculated velocity.

```asm
; Source    M   X   Instruction       Interpretation
29:B2A5   8  16   BNE $29:B307      ; Failure skips the setup, launch command and velocity calculation.
29:B2A7   8  16   INC $0000,X
29:B2AA   8  16   LDA #$29
29:B2AC   8  16   STA $000A,X       ; Write ID $29.
29:B2AF   8  16   LDA #$04
29:B2B1   8  16   STA $000B,X       ; Store subtype four.
29:B2B4   8  16   LDA $11
29:B2B6   8  16   STA $0011,X       ; Copy facing flags.
29:B2B9   8  16   REP #$20
29:B2BB  16  16   LDA $09DD
29:B2BE  16  16   STA $0000         ; Save target X and Y in scratch words zero and two.
29:B2C1  16  16   LDA $09E0
29:B2C4  16  16   STA $0002
29:B2C7  16  16   LDY #$000A
29:B2CA  16  16   BIT $10
29:B2CC  16  16   BVC $29:B2D1      ; Left uses offset +10 and right uses -10.
29:B2CE  16  16   LDY #$FFF6
29:B2D1  16  16   TYA
29:B2D2  16  16   CLC
29:B2D3  16  16   ADC $05
29:B2D5  16  16   STA $0005,X       ; Write launch X to the projectile and scratch word four.
29:B2D8  16  16   STA $0004
29:B2DB  16  16   LDA #$FFCD
29:B2DE  16  16   CLC
29:B2DF  16  16   ADC $08
29:B2E1  16  16   STA $0008,X       ; Write launch Y minus 51 to the projectile and scratch word six.
29:B2E4  16  16   STA $0006
29:B2E7  16  16   LDA #$0580
29:B2EA  16  16   STA $0008         ; Supply $0580 as the launch parameter.
29:B2ED  16  16   PHX
29:B2EE  16  16   JSL $0481C1       ; Compute launch velocity. The helper restores the caller status, including M16/X16.
29:B2F2  16  16   PLX               ; Restore the allocated projectile address.
29:B2F3  16  16   LDA $0000
29:B2F6  16  16   STA $001A,X       ; Store calculated VX.
29:B2F9  16  16   LDA $0002
29:B2FC  16  16   STA $001C,X       ; Store calculated VY.
29:B2FF  16  16   SEP #$20
29:B301   8  16   LDA #$13
29:B303   8  16   JSL $00851E       ; Issue the CPU request only after successful setup.
29:B307   8  16   SEP #$10          ; Narrow indices on either allocation outcome.
29:B309   8   8   LDA #$08
29:B30B   8   8   STA $03           ; Select completion substate eight.
29:B30D   8   8   LDA #$0C
29:B30F   8   8   JSL $08C690       ; Select animation twelve.
29:B313   8   8   JSL $08C673       ; Advance animation.
29:B317   8   8   RTS
```

### 29:B318

The next head update acknowledges completion before the owner-validity test.

```asm
; Source    M   X   Instruction       Interpretation
29:B318   8   8   REP #$10
29:B31A   8  16   LDX $35           ; Fetch the body slot pointer.
29:B31C   8  16   LDA #$1E
29:B31E   8  16   STA $0033,X       ; Set body wait to thirty.
29:B321   8  16   STZ $0002,X       ; Clear owner attack.
29:B324   8  16   STZ $0003,X       ; Clear owner substate without a fresh ID check.
29:B327   8  16   SEP #$10
29:B329   8   8   STZ $02           ; Reset head attack and substate.
29:B32B   8   8   STZ $03
29:B32D   8   8   RTS               ; Return without advancing animation.
```

### 29:B32E

Head destruction sends a loss notice then independently attempts five fragments.

```asm
; Source    M   X   Instruction       Interpretation
29:B32E   8   8   REP #$10
29:B330   8  16   LDX $35           ; Fetch the raw owner slot address.
29:B332   8  16   INC $0035,X       ; Increment one byte at owner +$35. This phase has no repeated identity test.
29:B335   8  16   SEP #$10          ; Return to byte indices.
29:B337   8   8   LDA #$23
29:B339   8   8   JSL $008549       ; Submit a system command.
29:B33D   8   8   LDY #$16
29:B33F   8   8   JSR $B388         ; Four calls use selector $16.
29:B342   8   8   LDY #$16
29:B344   8   8   JSR $B388
29:B347   8   8   LDY #$16
29:B349   8   8   JSR $B388
29:B34C   8   8   LDY #$16
29:B34E   8   8   JSR $B388
29:B351   8   8   LDY #$17
29:B353   8   8   JSR $B388         ; The last call uses $17.
29:B356   8   8   JSL $00DB5C       ; Clear the local slot without clearing an event status.
29:B35A   8   8   RTS
```

### 29:B35B

Body fragment request.

```asm
; Source    M   X   Instruction       Interpretation
29:B35B   8   8   PHP               ; Preserve caller status.
29:B35C   8   8   SEP #$30
29:B35E   8   8   JSL $00DA97       ; Request one of forty 32-byte slots starting at $1818. The allocator preserves Y and returns M8/X16.
```

### 29:B362

Initialize one body fragment.

```asm
; Source    M   X   Instruction       Interpretation
29:B362   8  16   BNE $29:B386      ; A full pool skips this single request.
29:B364   8  16   INC $0000,X
29:B367   8  16   LDA #$37
29:B369   8  16   STA $000A,X       ; Write ID $37 in the small-object pool.
29:B36C   8  16   LDA $11
29:B36E   8  16   STA $0011,X       ; Copy flags.
29:B371   8  16   TYA
29:B372   8  16   ORA #$80          ; Set bit seven on the selector from Y.
29:B374   8  16   STA $000B,X       ; Store the fragment subtype.
29:B377   8  16   REP #$20
29:B379  16  16   STZ $000C,X       ; Clear the placement pointer.
29:B37C  16  16   LDA $05
29:B37E  16  16   STA $0005,X       ; Store integer body X.
29:B381  16  16   LDA $08
29:B383  16  16   STA $0008,X       ; Store integer body Y.
29:B386  16  16   PLP               ; Restore the saved status. A failed allocation reaches PLP with byte A.
```

### 29:B387

Return to the next body request.

```asm
; Source    M   X   Instruction       Interpretation
29:B387   8   8   RTS               ; The caller originally saved byte widths.
```

### 29:B388

Head fragment request.

```asm
; Source    M   X   Instruction       Interpretation
29:B388   8   8   PHP               ; Save the caller status.
29:B389   8   8   SEP #$30
29:B38B   8   8   JSL $00DA97       ; Use the same small-object pool as body fragments.
```

### 29:B38F

Head fragments use a displaced origin.

```asm
; Source    M   X   Instruction       Interpretation
29:B38F   8  16   BNE $29:B3C2      ; A failed attempt skips only this fragment.
29:B391   8  16   INC $0000,X
29:B394   8  16   LDA #$37
29:B396   8  16   STA $000A,X       ; Set small-object ID $37.
29:B399   8  16   LDA $11
29:B39B   8  16   STA $0011,X       ; Copy flags.
29:B39E   8  16   TYA
29:B39F   8  16   ORA #$80
29:B3A1   8  16   STA $000B,X       ; Store the supplied selector with bit seven set.
29:B3A4   8  16   REP #$20
29:B3A6  16  16   STZ $000C,X       ; Clear the placement pointer.
29:B3A9  16  16   LDA #$0010
29:B3AC  16  16   BIT $10
29:B3AE  16  16   BVC $29:B3B3      ; Facing left adds sixteen pixels, facing right subtracts sixteen.
29:B3B0  16  16   LDA #$FFF0
29:B3B3  16  16   CLC
29:B3B4  16  16   ADC $05
29:B3B6  16  16   STA $0005,X       ; Store the displaced X.
29:B3B9  16  16   LDA $08
29:B3BB  16  16   CLC
29:B3BC  16  16   ADC #$FFE3
29:B3BF  16  16   STA $0008,X       ; Store Y minus 29.
29:B3C2  16  16   PLP               ; Restore the saved byte widths.
```

### 29:B3C3

Return to the head destruction loop.

```asm
; Source    M   X   Instruction       Interpretation
29:B3C3   8   8   RTS               ; Return after either successful allocation or exhaustion.
```

### 08:DFF5

Resolve the body-specific drop row.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A             ; Multiply row four by eight and start the cursor at 31.
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A
08:DFF9   8   8   TAX
08:DFFA   8   8   JSL $08CB42       ; Draw once.
08:DFFE   8   8   INX
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; DB=$06 gives weights 128, 88 and 40 at $B0B6 through $B0B8.
08:E003   8   8   BCS $08:DFFE      ; Advance while subtraction has no borrow.
08:E005   8   8   TXA
08:E006   8   8   AND #$07          ; Keep the within-row index.
08:E008   8   8   ASL A
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Select the word at $E00D plus twice the bucket index.
```

### 08:E035

Drop roll 0 through 127.

```asm
; Source    M   X   Instruction       Interpretation
08:E035   8   8   RTL               ; Return with no item allocation.
```

### 08:E02A

Drop roll 128 through 215.

```asm
; Source    M   X   Instruction       Interpretation
08:E02A   8   8   LDA #$02          ; Select subtype two.
08:E02C   8   8   JMP $E036         ; Jump to the item allocator.
```

### 08:E026

Drop roll 216 through 255.

```asm
; Source    M   X   Instruction       Interpretation
08:E026   8   8   LDA #$00          ; Select subtype zero.
08:E028   8   8   BRA $08:E02C      ; Join the same allocation path.
```

### 08:E036

Both nonempty buckets attempt an item in the separate pool.

```asm
; Source    M   X   Instruction       Interpretation
08:E036   8   8   REP #$10
08:E038   8  16   STA $0000         ; Keep the subtype in scratch.
08:E03B   8  16   JSL $00DA7D       ; Request a slot with word X and byte A on return.
08:E03F   8  16   BNE $08:E05D      ; Failure ends without a retry.
08:E041   8  16   INC $0000,X
08:E044   8  16   LDA #$02
08:E046   8  16   STA $000A,X       ; Set item ID two.
08:E049   8  16   LDA $0000
08:E04C   8  16   STA $000B,X       ; Write the selected subtype.
08:E04F   8  16   REP #$20
08:E051  16  16   LDA $05
08:E053  16  16   STA $0005,X       ; Copy body integer X.
08:E056  16  16   LDA $08
08:E058  16  16   STA $0008,X       ; Copy body integer Y.
08:E05B  16  16   SEP #$20
08:E05D   8  16   SEP #$10          ; Return byte indices on either path.
08:E05F   8   8   RTL
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Enemies.X2/Factories.cs`
- `XSharp.Enemies.X2/Enemies/Aclanda.cs`
- `XSharp.Enemies.X2/Enemies/AclandaBody.cs`
- `XSharp.Enemies.X2/Enemies/AclandaHead.cs`
- `XSharp.Enemies.X2/Enemies/AclandaProjectile.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/X2ActorCulling.cs`
- `XSharp.Tests/AclandaBodyTests.cs`
- `XSharp.Tests/AclandaHeadTests.cs`
- `XSharp.Tests/Fixtures/X2/aclanda-body-source.json`
- `XSharp.Tests/Fixtures/X2/aclanda-head-protocol-source.json`
- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/09.xlevel`

## Open questions

- MMXCoreLoader exports enemy_aclanda for X2 $5B when the low nibble is zero. LevelEntityLoader requests the X2 factory. Module.cs guards that registration with EnableAclanda. The eight package entries establish placement, not execution in every host. The supplied body trace and controlled head cases do not establish full-pool or stale-owner behavior. No new emulator or managed tests were run.
- Aclanda.OnSpawn tests HasFreeEnemySlot and does not call LoseHead on allocation failure. Like the ROM, AclandaBody.Step can then wait on attack six without a completion signal. The C# head checks its EntityReference for null, life and removal before stepping. The native head steps first, then reads the raw parent slot. An inactive slot retires the head directly, while an active slot with the wrong ID or no remaining HP selects head destruction. The native completion and destruction stores do not repeat the identity check. No live slot reuse was established.
- The ROM processes body contact and damage before the broad camera test. Aclanda.OnThink checks proximity before its weapon loop. A last hit coinciding with an out-of-range scan therefore deserves separate coverage. Controller entry timing, attack animation flags, overlapping weapons and slot competition can affect observable results.
- Native destruction attempts the explosion and fragment allocations before the drop draw. Aclanda.OnThink queues fragments, records OriginalDropKind and calls SpawnExplosion. X2ActorDispatcher allocates the queued debris later. The native drop routine can allocate an item. This actor method records the roll without directly allocating one. Later item consumers, full-pool ordering, full projectile lifetimes and rendered effects are outside this review.
