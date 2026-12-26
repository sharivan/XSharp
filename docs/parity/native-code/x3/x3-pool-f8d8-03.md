# X3 — Earth Commander rotor, prior submission and linked attack modes

X3 projectile selector $03 in the $80:F8D8 table reaches $04:EB26. Earth Commander creates this separate damage receiver through $07:9CB4. Type 3 ID $06 has fourteen placements with parameter zero across stages $00, $03, $04 and $05 (2, 6, 4 and 2). The projectile itself has no stage family. The parent copies integer coordinates and polls the child before its release. In mode $02 the rotor checks the wider window before a weapon scan gated by the previous submission. A lethal result takes priority over a new submission failure. The narrow window sets a flag before checking queue capacity, so a full queue can leave the rotor eligible for the next scan. In mode $0A the shared handler can change position or state before testing the wide window.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Rotor direct page | +$00 | 1 | Active flag. A successful parent allocation increments zero to one. The alternate pass distinguishes positive from negative active bytes. | `07:9CD4`, `80:DC61`, `80:DC83`, `02:D935` |
| Rotor direct page | +$01 | 1 | Even byte offset into the six-word mode table. Modes $04 and $0A can also be assigned by shared attack services. | `04:EB28`, `04:EB69`, `04:EBC6`, `04:EBCD`, `04:CF95`, `04:D022`, `02:DE9E` |
| Rotor direct page | +$02 | 1 | Retirement subtype. Zero selects an effects pass and becomes one. Any nonzero value releases. A linked attack can copy its own status here. | `04:EB6B`, `04:EBC8`, `04:EBCF`, `04:EBD4`, `04:EBD6`, `02:DE7A` |
| Rotor direct page | +$03 | 1 | Additional state byte cleared on allocation, initialization and release. No rotor-specific test was found. | `07:9CDD`, `04:EB6D`, `02:D937` |
| Rotor direct page | +$04 | 3 | Fraction followed by a 16-bit integer X. Synchronization from the body preserves the fraction. The linked attack has an additional low-byte-only path. | `07:9CC4`, `07:9BEF`, `02:D58D`, `02:DE81` |
| Rotor direct page | +$07 | 3 | Fraction followed by a 16-bit integer Y. The owner copies only the integer word. | `07:9CBF`, `07:9BEA`, `02:D59C`, `02:DE86` |
| Rotor direct page | +$0A | 1 | Local projectile selector $03. The scheduler doubles it for the $80:F8D8 word table. | `07:9CD1`, `80:DCB9`, `80:DCBB` |
| Rotor direct page | +$0E | 1 | Submission status. The scheduler clears bit 7 before logic. Prior bit 0 enables weapon testing. Current acceptance writes $81 even when the queue cannot append another address. | `80:DCB7`, `04:CB82`, `02:D658`, `02:D65F`, `04:EBC0` |
| Rotor direct page | +$10 | 1 | Baseline attributes saved on setup and restored during active and linked processing. | `04:EB4E`, `04:EB95`, `02:DEB2` |
| Rotor direct page | +$11 | 1 | Working attributes inherited from the body. Positive ordinary contact clears mask $0E. | `07:9CE7`, `04:EB97`, `04:EBBA`, `02:DE55` |
| Rotor direct page | +$12 | 1 | Queue word-table byte offset six. The corresponding queue stores direct-page addresses at $0800. | `04:EB3C`, `02:D663`, `02:D6DA` |
| Rotor direct page | +$16 | 1 | Selector copied from the owner and forwarded to allocated fragments. | `07:9CE2`, `02:D9D8` |
| Rotor direct page | +$18 | 1 | Additional inherited byte copied to fragments. Its full meaning is open. | `07:9CEC`, `02:D9DD` |
| Rotor direct page | +$1A | 6 | Three motion words at +$1A, +$1C and +$1E cleared together during setup. Body synchronization supplies position. | `04:EB5A`, `04:EB5C`, `04:EB5E` |
| Rotor direct page | +$20 | 2 | Collision descriptor word $D14D. Under DB=$06 the leading four bytes correspond to offsets zero and -12 and half extents 12 and 4, consistent with the managed hitbox. | `04:EB60`, `04:EB63`, `04:CC5D` |
| Rotor direct page | +$22 | 4 | X and Y integer snapshots written on ordinary dispatch. The alternate controller path enters after these stores. | `80:DCAD`, `80:DCB1`, `80:DC89` |
| Rotor direct page | +$26 | 1 | Contact damage cleared on setup. | `04:EB42` |
| Rotor direct page | +$27 | 1 | Twelve starting HP. The ordinary resolver marks bit 7 and the next scan clears it. Shared attack handling can test bit 6 separately. | `04:EB40`, `04:CB7A`, `04:CF44`, `04:CF5C`, `04:CFA1`, `02:DE12` |
| Rotor direct page | +$28 | 1 | Receiver row index three. The bank $06 word at $E4A5 + twice the index stores a relative displacement. | `02:D8FC`, `04:EB46`, `04:CEEC`, `04:CEF3` |
| Rotor direct page | +$2F | 1 | One suppresses weapon ID $12 without preventing a scan of later weapon slots. | `04:EB4A`, `04:CB9C`, `04:CB9E` |
| Rotor direct page | +$30 | 1 | Byte count. A nonzero value blocks ordinary weapon contact. Mode six and selector $10 use a predecrement zero test. The ordinary shared mode $0A path instead tests the sign. | `04:EB50`, `04:EB74`, `04:CB7E`, `04:CF91`, `02:DE16`, `02:DE3B` |
| Rotor direct page | +$33 | 2 | Union. Mode six reads the low byte as action flags. The ordinary attack service may subtract a byte. The $82 response writes a full weapon address here. | `04:EB70`, `02:DB3F`, `02:DE21`, `04:D028`, `02:DE69` |
| Rotor direct page | +$3E | 2 | Owner direct-page address. Both checks inspect only the linked +$01 byte for equality with four. | `07:9CC8`, `04:EB85`, `04:EB87`, `04:EBA5`, `04:EBA7` |
| Earth Commander direct page | +$3C | 2 | Projectile direct-page address. Parent allocation failure skips this store. Later body routines dereference the word without revalidating the occupant. | `07:9CB9`, `07:9CCB`, `07:9BE6`, `07:9C49` |
| Earth Commander direct page | +$02 | 1 | On observed rotor mode four, body substate four begins the falling phase. | `07:9C4B`, `07:9C52` |
| Linked weapon record | +$38 | 2 | Back-link to the damage receiver for ordinary linked hits and the high-bit response. | `04:CF9A`, `04:D02B` |
| Low memory | $00EC | 1 | Queue length compared against 32 before appending another word. | `02:D6CE`, `02:D6D3`, `02:D6DF` |
| Low memory | $0800 | 64 | Thirty-two direct-page words indexed by twice the count. A full queue bypasses this write. | `02:D6D5`, `02:D6DA` |
| Low memory | $0A0B | 1 | Current selector used by the linked service. Values $10 and $04 choose distinct processing branches. | `02:DE07`, `02:DE0C`, `02:DE10` |
| Long WRAM | $7FCFE0 | 1 | Shared gate cleared on this entry. A nonzero value bypasses submission and broad culling in the common tail. | `02:DDF8`, `02:DE8A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8DE` | `48 F9` | `80` | `80:F948` | `80:DCBD` | Projectile ID $03 selects the fourth bank-$80 word in the $F8D8 table. |
| `07:9965` | `71 99` | `07` | `07:9971` | `07:9961` | Body offset zero initializes the record and requests its rotor. |
| `07:996F` | `C6 99` | `07` | `07:99C6` | `07:9961` | Body offset ten still synchronizes the rotor. |
| `04:EB2E` | `3A EB` | `04` | `04:EB3A` | `04:EB2A` | Offset $00. Initialize. |
| `04:EB30` | `95 EB` | `04` | `04:EB95` | `04:EB2A` | Offset $02. Active update. |
| `04:EB32` | `D2 EB` | `04` | `04:EBD2` | `04:EB2A` | Offset $04. Retire, optionally with effects. |
| `04:EB34` | `70 EB` | `04` | `04:EB70` | `04:EB2A` | Offset $06. Conditional special processing. |
| `04:EB36` | `7D EB` | `04` | `04:EB7D` | `04:EB2A` | Offset $08. Resume ordinary processing. |
| `04:EB38` | `83 EB` | `04` | `04:EB83` | `04:EB2A` | Offset $0A. Owner check and linked attack. |
| `02:D672` | `CE D6` | `02` | `02:D6CE` | `02:D669` | Queue offset six selects the fourth entry in bank $02. |
| `04:CFE6` | `0E D0` | `04` | `04:D00E` | `04:CF19` | Response $82 becomes offset $02 after removing the high bit. This selects the linked weapon action in bank $04. |
| `02:DB6C` | `76 DB` | `02` | `02:DB76` | `02:DB50` | Offset $00. Action one uses a nested dispatch. |
| `02:DB6E` | `83 DC` | `02` | `02:DC83` | `02:DB50` | Offset $02. Action two. |
| `02:DB70` | `0A DD` | `02` | `02:DD0A` | `02:DB50` | Offset $04. Action three. |
| `02:DB72` | `20 DD` | `02` | `02:DD20` | `02:DB50` | Offset $06. Action four. |
| `02:DB74` | `4F DD` | `02` | `02:DD4F` | `02:DB50` | Offset $08. Action five. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Ordinary projectile dispatch with snapshots. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Alternate entry bypasses the snapshots. |
| `80:F949` | `26 EB 04` | encoded | `04:EB26` | `80:F948` | Enter the projectile $03 controller. |
| `07:99B0` | `B4 9C` | `07` | `07:9CB4` | `07:99AF` | Request a rotor from body setup. |
| `07:9CB6` | `DE D8 02` | encoded | `02:D8DE` | `07:9CB5` | Allocate a projectile slot. |
| `07:9A4E` | `E3 9B` | `07` | `07:9BE3` | `07:9A4D` | Hover copy. |
| `07:9A51` | `44 9C` | `07` | `07:9C44` | `07:9A50` | Hover mode poll. |
| `07:9AE1` | `E3 9B` | `07` | `07:9BE3` | `07:9AE0` | Sweep copy. |
| `07:9AE4` | `44 9C` | `07` | `07:9C44` | `07:9AE3` | Sweep mode poll. |
| `07:99C7` | `E3 9B` | `07` | `07:9BE3` | `07:99C6` | Linked body copy. |
| `07:99CA` | `F6 DD 02` | encoded | `02:DDF6` | `07:99C9` | Body service. |
| `07:9C69` | `04 9D` | `07` | `07:9D04` | `07:9C68` | Request rotating attacks after losing the rotor. |
| `04:EB55` | `67 B9 04` | encoded | `04:B967` | `04:EB54` | Select the initial rotor control sequence. |
| `04:EB79` | `3F DB 02` | encoded | `02:DB3F` | `04:EB78` | Shared action dispatch. |
| `04:EB91` | `F6 DD 02` | encoded | `02:DDF6` | `04:EB90` | Shared linked service. |
| `04:EB9A` | `4A B9 04` | encoded | `04:B94A` | `04:EB99` | Advance the control sequence. |
| `04:EB9E` | `8A D5 02` | encoded | `02:D58A` | `04:EB9D` | Check broad range. |
| `04:EBB1` | `74 CB 04` | encoded | `04:CB74` | `04:EBB0` | Scan weapons. |
| `04:EBBD` | `36 D6 02` | encoded | `02:D636` | `04:EBBC` | Attempt submission. |
| `04:EBE5` | `C0 D9 02` | encoded | `02:D9C0` | `04:EBE4` | First fragment attempt. |
| `04:EBEB` | `C0 D9 02` | encoded | `02:D9C0` | `04:EBEA` | Second fragment attempt. |
| `04:EBEF` | `E0 D6 04` | encoded | `04:D6E0` | `04:EBEE` | Request the blast. |
| `04:EBF5` | `33 D9 02` | encoded | `02:D933` | `04:EBF4` | Release the projectile record. |
| `04:CBAB` | `5C CC 04` | encoded | `04:CC5C` | `04:CBAA` | Pairwise overlap service. |
| `04:CBB1` | `DC CE` | `04` | `04:CEDC` | `04:CBB0` | Resolve the first overlapping weapon. |
| `04:CF20` | `A3 CF` | `04` | `04:CFA3` | `04:CF1F` | Rejoin the contact result builder. |
| `02:DE05` | `A7 DE` | `02` | `02:DEA7` | `02:DE04` | Select attribute restoration by pool. |
| `02:DE4A` | `74 CB 04` | encoded | `04:CB74` | `02:DE49` | Weapon check in selector $10. |
| `02:DE91` | `36 D6 02` | encoded | `02:D636` | `02:DE90` | Linked submission. |
| `02:DE95` | `8A D5 02` | encoded | `02:D58A` | `02:DE94` | Linked broad check. |
| `02:DB5A` | `36 D6 02` | encoded | `02:D636` | `02:DB59` | Optional action submission. |
| `02:DB5E` | `8A D5 02` | encoded | `02:D58A` | `02:DB5D` | Action range check. |
| `02:D9CE` | `59 D8 02` | encoded | `02:D859` | `02:D9CD` | Fragment allocation. |
| `04:D6B4` | `59 D8 02` | encoded | `02:D859` | `04:D6B3` | Blast allocation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC59

Scan the eight projectile records in the ordinary scheduler. The caller uses byte registers at controller dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20          ; Widen A to install direct page.
80:DC5B  16   8   LDA #$1318
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00           ; A nonzero active byte allows dispatch.
80:DC63   8   8   BEQ $80:DC68
80:DC65   8   8   JSR $DCA9         ; Snapshot and dispatch one record.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A nonzero global gate selects the alternate continuation.
80:DC6D   8   8   REP #$21          ; Clear carry and widen A for address arithmetic.
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040
80:DC73  16   8   CMP #$1518        ; Exclusive end of eight $40-byte records.
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Alternate pass through the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00           ; Skip a free record.
80:DC85   8   8   BEQ $80:DC96
80:DC87   8   8   BPL $80:DC8E      ; Positive active values bypass logic.
80:DC89   8   8   JSR $DCB3         ; Negative records enter after the coordinate snapshots.
80:DC8C   8   8   BRA $80:DC96      ; Continue with the next slot.
```

### 80:DC8E

Alternate positive records may resubmit without running their handler.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Require bit 7 of the existing submission byte.
80:DC92   8   8   JSL $02D636       ; Attempt resubmission only.
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; A cleared gate resumes ordinary stepping.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518        ; Same exclusive end as the ordinary scan.
80:DCA4  16   8   BCC $80:DC80
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Snapshot ordinary coordinates, clear the high submission bit and route by doubled local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save current integer X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save current integer Y.
80:DCB3  16   8   SEP #$20          ; Both controller paths enforce byte A.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Preserve low status bits, including prior acceptance bit 0.
80:DCB9   8   8   LDA $0A           ; Projectile ID, independent of the stage object family.
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Program-bank word indexed by twice the ID.
```

### 80:F948

Projectile $03 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F948   8   8   JSL $04EB26       ; Long call into bank $04.
80:F94C   8   8   RTS               ; Return to the current pool loop.
```

### 07:995D

Earth Commander dispatch in bank $07.

```asm
; Source    M   X   Instruction       Interpretation
07:995D   8   8   SEP #$30
07:995F   8   8   LDX $01           ; Read the body mode as a byte offset.
07:9961   8   8   JSR ($9965,X)     ; Initialization at offset zero reaches the producer below.
07:9964   8   8   RTL
```

### 07:9971

Body initialization attempts a rotor after setting its own state.

```asm
; Source    M   X   Instruction       Interpretation
07:9971   8   8   JSL $02E15C       ; Initialize the body record.
07:9975   8   8   LDA #$04
07:9977   8   8   STA $12
07:9979   8   8   STZ $35
07:997B   8   8   STZ $37
07:997D   8   8   STZ $38
07:997F   8   8   STZ $30
07:9981   8   8   LDA #$01
07:9983   8   8   STA $2F
07:9985   8   8   LDA #$08
07:9987   8   8   STA $39
07:9989   8   8   JSL $02E13F
07:998D   8   8   LDA $11
07:998F   8   8   STA $10           ; Cache the owner attributes later inherited by the child.
07:9991   8   8   LDA #$00
07:9993   8   8   JSL $04B967
07:9997   8   8   REP #$20          ; Widen A for speed, height and descriptor words.
07:9999  16   8   LDA #$00D0
07:999C  16   8   STA $1C
07:999E  16   8   STZ $1A
07:99A0  16   8   LDA $08
07:99A2  16   8   STA $3A
07:99A4  16   8   LDA #$BCD3
07:99A7  16   8   STA $20
07:99A9  16   8   SEP #$20          ; Return to byte A.
07:99AB   8   8   STZ $02
07:99AD   8   8   STZ $03
07:99AF   8   8   JSR $9CB4         ; Single rotor request on this initialization path.
07:99B2   8   8   RTS
```

### 07:9CB4

Save the body flags across a call returning a wide slot index.

```asm
; Source    M   X   Instruction       Interpretation
07:9CB4   8   8   PHP               ; Save status before searching.
07:9CB5   8   8   JSL $02D8DE       ; Return A8 and X16. Z denotes success.
```

### 07:9CB9

Initialize the child and link both records when allocation succeeds.

```asm
; Source    M   X   Instruction       Interpretation
07:9CB9   8  16   BNE $07:9CEF      ; Failure jumps to status restore without clearing body +$3C.
07:9CBB   8  16   REP #$30
07:9CBD  16  16   LDA $08
07:9CBF  16  16   STA $0008,X       ; Copy integer Y only.
07:9CC2  16  16   LDA $05
07:9CC4  16  16   STA $0005,X       ; Copy integer X only.
07:9CC7  16  16   TDC
07:9CC8  16  16   STA $003E,X       ; Child +$3E gets the parent direct page.
07:9CCB  16  16   STX $3C           ; Link the rotor.
07:9CCD  16  16   SEP #$20          ; Keep X wide but switch to byte stores.
07:9CCF   8  16   LDA #$03
07:9CD1   8  16   STA $000A,X       ; Local ID $03 selects this bridge.
07:9CD4   8  16   INC $0000,X       ; Increment a free byte to one.
07:9CD7   8  16   STZ $0001,X       ; Start the rotor at mode zero.
07:9CDA   8  16   STZ $0002,X
07:9CDD   8  16   STZ $0003,X
07:9CE0   8  16   LDA $16
07:9CE2   8  16   STA $0016,X
07:9CE5   8  16   LDA $11
07:9CE7   8  16   STA $0011,X       ; Copy the live owner attributes.
07:9CEA   8  16   LDA $18
07:9CEC   8  16   STA $0018,X
07:9CEF   8  16   PLP               ; Restore the caller widths.
```

### 07:9CF0

Resume body initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:9CF0   8   8   RTS               ; Both success and failure return here.
```

### 02:D8DE

Search the same eight slots without claiming one.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8   8   REP #$30          ; Both A and X become words.
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; Test activity and mode together.
02:D8E6  16  16   BEQ $02:D8F8      ; Both bytes must be zero.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040
02:D8ED  16  16   TAX               ; Exclude $1518.
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Nonzero byte signals failure and X is still wide.
02:D8F7   8  16   RTL
```

### 02:D8F8

Return the first free projectile address with Z set.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Seed +$28 with three.
02:D8FF   8  16   SEP #$22          ; Force byte A and Z without narrowing X.
02:D901   8  16   RTL
```

### 07:9A4D

Hover endpoint.

```asm
; Source    M   X   Instruction       Interpretation
07:9A4D   8   8   JSR $9BE3         ; Synchronize the rotor first.
07:9A50   8   8   JSR $9C44         ; Then inspect its mode.
07:9A53   8   8   RTS
```

### 07:9AE0

Sweep endpoint.

```asm
; Source    M   X   Instruction       Interpretation
07:9AE0   8   8   JSR $9BE3         ; Synchronize the rotor first.
07:9AE3   8   8   JSR $9C44         ; Poll the rotor after the copy.
07:9AE6   8   8   RTS
```

### 07:99C6

The body also copies position during its own mode $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:99C6   8   8   JSR $9BE3         ; Synchronize even during the linked attack.
07:99C9   8   8   JSL $02DDF6       ; Run the shared attack service on the body.
07:99CD   8   8   RTS
```

### 07:9BE3

Follow the raw child link without checking its ID.

```asm
; Source    M   X   Instruction       Interpretation
07:9BE3   8   8   PHP
07:9BE4   8   8   REP #$30
07:9BE6  16  16   LDX $3C           ; Load the full child slot pointer.
07:9BE8  16  16   LDA $08
07:9BEA  16  16   STA $0008,X       ; Overwrite integer Y, preserving fraction +$07.
07:9BED  16  16   LDA $05
07:9BEF  16  16   STA $0005,X       ; Overwrite integer X, preserving fraction +$04.
07:9BF2  16  16   PLP
```

### 07:9BF3

Return to the owner.

```asm
; Source    M   X   Instruction       Interpretation
07:9BF3   8   8   RTS               ; Resume with the saved widths.
```

### 07:9C44

Body reaction to a rotor that has already entered mode four.

```asm
; Source    M   X   Instruction       Interpretation
07:9C44   8   8   PHP
07:9C45   8   8   SEP #$20
07:9C47   8   8   REP #$10
07:9C49   8  16   LDX $3C           ; Load the linked projectile address.
07:9C4B   8  16   LDA $0001,X
07:9C4E   8  16   CMP #$04
07:9C50   8  16   BNE $07:9C7B      ; Other modes skip the transition.
07:9C52   8  16   STA $02           ; Set body substate four.
07:9C54   8  16   INC $26           ; Increase body contact damage.
07:9C56   8  16   JSL $02E13F
07:9C5A   8  16   LDA $11
07:9C5C   8  16   EOR #$40
07:9C5E   8  16   STA $11
07:9C60   8  16   STA $10
07:9C62   8  16   STZ $1A           ; Clear only the low byte of body horizontal speed.
07:9C64   8  16   STZ $35
07:9C66   8  16   STZ $36
07:9C68   8  16   JSR $9D04         ; Request the rotating pair before the old rotor necessarily frees its slot.
07:9C6B   8  16   LDA #$50
07:9C6D   8  16   STA $38           ; Set body countdown to 80.
07:9C6F   8  16   LDA #$13
07:9C71   8  16   JSL $018000       ; Send the control request.
07:9C75   8  16   LDA #$02
07:9C77   8  16   JSL $04B967       ; Select body state presentation two.
07:9C7B   8  16   PLP
```

### 07:9C7C

Return after the body check.

```asm
; Source    M   X   Instruction       Interpretation
07:9C7C   8   8   RTS               ; The projectile remains independently scheduled.
```

### 04:EB26

Projectile $03 selects one of six local routines by an unscaled byte offset.

```asm
; Source    M   X   Instruction       Interpretation
04:EB26   8   8   SEP #$30          ; Set both register widths to eight bits.
04:EB28   8   8   LDX $01           ; Even offsets zero through ten have entries.
04:EB2A   8   8   JSR ($EB2E,X)     ; Indirect JSR uses bank $04 and does not validate the offset.
04:EB2D   8   8   RTL               ; Return to the short bridge.
```

### 04:EB3A

Mode zero initializes a separate receiver and returns before submission.

```asm
; Source    M   X   Instruction       Interpretation
04:EB3A   8   8   LDA #$06
04:EB3C   8   8   STA $12           ; Queue selector six.
04:EB3E   8   8   LDA #$0C
04:EB40   8   8   STA $27           ; Independent HP starts at twelve.
04:EB42   8   8   STZ $26           ; Zero contact damage.
04:EB44   8   8   LDA #$03
04:EB46   8   8   STA $28           ; Damage row three.
04:EB48   8   8   LDA #$01
04:EB4A   8   8   STA $2F           ; Suppress weapon ID $12.
04:EB4C   8   8   LDA $11
04:EB4E   8   8   STA $10           ; Cache inherited attributes.
04:EB50   8   8   STZ $30           ; Clear the receiver countdown.
04:EB52   8   8   LDA #$01
04:EB54   8   8   JSL $04B967       ; Select control sequence one.
04:EB58   8   8   REP #$20          ; Word stores clear three motion fields.
04:EB5A  16   8   STZ $1C
04:EB5C  16   8   STZ $1A
04:EB5E  16   8   STZ $1E
04:EB60  16   8   LDA #$D14D
04:EB63  16   8   STA $20           ; Install descriptor $D14D.
04:EB65  16   8   SEP #$20
04:EB67   8   8   LDA #$02
04:EB69   8   8   STA $01           ; Set mode two for the next pass.
04:EB6B   8   8   STZ $02           ; Clear both substate bytes separately.
04:EB6D   8   8   STZ $03
04:EB6F   8   8   RTS
```

### 04:EB70

Mode six routes to ordinary processing or the special action service.

```asm
; Source    M   X   Instruction       Interpretation
04:EB70   8   8   LDA $33
04:EB72   8   8   BMI $04:EB78      ; Bit 7 of +$33 bypasses the countdown.
04:EB74   8   8   DEC $30           ; Decrement the byte first. Zero wraps to $FF.
04:EB76   8   8   BNE $04:EB95      ; Any nonzero result runs the ordinary logic without first setting mode two.
04:EB78   8   8   JSL $02DB3F       ; Use the shared action service on expiry or a negative +$33.
04:EB7C   8   8   RTS
```

### 04:EB7D

Mode eight resumes active processing immediately.

```asm
; Source    M   X   Instruction       Interpretation
04:EB7D   8   8   LDA #$02
04:EB7F   8   8   STA $01           ; Restore mode two.
04:EB81   8   8   BRA $04:EB95      ; Process the active path this same pass.
```

### 04:EB83

Mode $0A checks the owner before the shared update.

```asm
; Source    M   X   Instruction       Interpretation
04:EB83   8   8   REP #$10
04:EB85   8  16   LDX $3E           ; Load the parent with a 16-bit index.
04:EB87   8  16   LDA $0001,X       ; Read a single mode byte, without an active flag or ID check.
04:EB8A   8  16   SEP #$10
04:EB8C   8   8   CMP #$04
04:EB8E   8   8   BEQ $04:EBC4      ; Owner mode four queues release.
04:EB90   8   8   JSL $02DDF6       ; Enter the common service without an early position test.
04:EB94   8   8   RTS
```

### 04:EB95

Active processing tests broad range and owner before previous-submission weapon contact.

```asm
; Source    M   X   Instruction       Interpretation
04:EB95   8   8   LDA $10
04:EB97   8   8   STA $11           ; Restore base attributes.
04:EB99   8   8   JSL $04B94A       ; Advance the control sequence.
04:EB9D   8   8   JSL $02D58A       ; Check the wider camera window.
04:EBA1   8   8   BCS $04:EBC4      ; Carry set queues silent retirement before testing weapons.
04:EBA3   8   8   REP #$10
04:EBA5   8  16   LDX $3E           ; Read the owner word with wide X.
04:EBA7   8  16   LDA $0001,X
04:EBAA   8  16   SEP #$10
04:EBAC   8   8   CMP #$04
04:EBAE   8   8   BEQ $04:EBC4      ; Only an exact owner mode four takes this branch.
04:EBB0   8   8   JSL $04CB74       ; Scan weapons while +$0E still describes the previous pass.
04:EBB4   8   8   BEQ $04:EBBC      ; Zero return goes straight to submission.
04:EBB6   8   8   BMI $04:EBCB      ; Negative result wins over submission and selects destructive retirement.
04:EBB8   8   8   LDA #$0E
04:EBBA   8   8   TRB $11           ; Positive result clears attribute bits 1 through 3.
04:EBBC   8   8   JSL $02D636       ; Evaluate current narrow-window submission.
04:EBC0   8   8   LDA $0E
04:EBC2   8   8   BNE $04:EBD1      ; A nonzero status returns through $EBD1. Zero falls through.
```

### 04:EBC4

Silent retirement.

```asm
; Source    M   X   Instruction       Interpretation
04:EBC4   8   8   LDA #$04
04:EBC6   8   8   STA $01           ; Queue mode four.
04:EBC8   8   8   STA $02           ; A nonzero substate skips both fragments and blast.
04:EBCA   8   8   RTS
```

### 04:EBCB

Destructive retirement or shared active return.

```asm
; Source    M   X   Instruction       Interpretation
04:EBCB   8   8   LDA #$04
04:EBCD   8   8   STA $01           ; Queue mode four without freeing the slot.
04:EBCF   8   8   STZ $02           ; Zero selects effects on the first retirement update.
04:EBD1   8   8   RTS               ; Also the successful active exit.
```

### 04:EBD2

The first destructive retirement pass retains the slot for one more dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:EBD2   8   8   LDA $02
04:EBD4   8   8   BNE $04:EBF4      ; A nonzero substate skips to release.
04:EBD6   8   8   INC $02           ; Mark effects already attempted.
04:EBD8   8   8   LDA #$02
04:EBDA   8   8   STA $0000         ; Set absolute scratch byte zero to two.
04:EBDD   8   8   LDA #$2B
04:EBDF   8   8   STA $0001         ; Seed scratch byte one with $2B.
04:EBE2   8   8   LDA #$08
04:EBE4   8   8   JSL $02D9C0       ; Attempt fragment subtype eight.
04:EBE8   8   8   LDA #$09
04:EBEA   8   8   JSL $02D9C0       ; Attempt subtype nine independently of the first status.
04:EBEE   8   8   JSL $04D6E0       ; Request the blast even if both prior requests failed.
04:EBF2   8   8   BRA $04:EBF8      ; Skip release this pass.
```

### 04:EBF4

Release a silent retirement or a completed destructive retirement.

```asm
; Source    M   X   Instruction       Interpretation
04:EBF4   8   8   JSL $02D933       ; Clear the relevant slot words.
04:EBF8   8   8   RTS               ; Both retirement exits use this return.
```

### 02:D933

Release by clearing four words.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear active status and mode together.
02:D937  16   8   STZ $02           ; Clear both substate bytes.
02:D939  16   8   STZ $0E           ; Clear submission and the following byte.
02:D93B  16   8   STZ $2C           ; Clear +$2C and +$2D. The owner link remains untouched.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:D58A

Wide retention window using unsigned comparisons after adding 64.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D         ; Subtract the camera X word.
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040
02:D596  16   8   CMP #$0180        ; Width $180 accepts X offsets from -64 through 319.
02:D599  16   8   BCS $02:D5A8      ; Failure retains carry and skips Y.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60         ; Subtract the camera Y word.
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040
02:D5A5  16   8   CMP #$0160        ; Height $160 accepts offsets from -64 through 287.
02:D5A8  16   8   SEP #$20          ; Byte A on return preserves carry.
02:D5AA   8   8   RTL
```

### 02:D636

Narrow submission window and failure exit.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Subtract the camera X word.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140        ; Adding 32 before comparison accepts X offsets from -32 through 287.
02:D645  16   8   BCS $02:D656
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120        ; Y offsets from -32 through 255 pass.
02:D654  16   8   BCC $02:D65B      ; Carry clear accepts the record.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; A failed test erases the entire submission byte.
02:D65A   8   8   RTL
```

### 02:D65B

Flag current acceptance before attempting queue insertion.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write $81 before looking at any queue count.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; Use the queue offset from +$12.
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A          ; Negative selectors use offset ten.
02:D669   8   8   JMP ($D66C,X)     ; Offset six selects $02:D6CE.
```

### 02:D6CE

Queue selected by the rotor.

```asm
; Source    M   X   Instruction       Interpretation
02:D6CE   8   8   LDA $00EC         ; Load the number of stored addresses.
02:D6D1   8   8   CMP #$20
02:D6D3   8   8   BCS $02:D6E2      ; Skip insertion at 32 entries. No instruction here clears +$0E.
02:D6D5   8   8   ASL A             ; Double the byte count for a word array.
02:D6D6   8   8   TAX
02:D6D7   8   8   REP #$20
02:D6D9  16   8   TDC
02:D6DA  16   8   STA $0800,X       ; Append the direct-page address to $0800.
02:D6DD  16   8   SEP #$20
02:D6DF   8   8   INC $00EC         ; Increment the count only on insertion.
02:D6E2   8   8   RTL
```

### 04:CB74

Weapon scan eligibility uses the previous submission and receiver flags.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Clear overflow and select wide indices. Keep byte A.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Remove the high HP marker.
04:CB7C   8  16   BEQ $04:CBBF      ; Zero skips the scan.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; Any nonzero countdown blocks ordinary contact.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; A zero previous submission skips the scan.
04:CB86   8  16   LDX #$10D8        ; First weapon slot.
04:CB89   8  16   SEP #$20
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip weapons with a nonzero +$30.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2
04:CB9C   8  16   LDA $2F           ; The rotor sets this exclusion byte during setup.
04:CB9E   8  16   BNE $04:CBB3      ; Skip weapon $12 when the byte is nonzero.
04:CBA0   8  16   BRA $04:CBAA
```

### 04:CBA2

Weapon exclusions and first accepted overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C
04:CBA4   8  16   BEQ $04:CBBF      ; ID $0C exits the entire scan.
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF      ; ID $15 does likewise.
04:CBAA   8  16   JSL $04CC5C       ; Test descriptors for this pair.
04:CBAE   8  16   BCC $04:CBB3      ; Carry clear advances to the next record.
04:CBB0   8  16   JMP $CEDC         ; First accepted pair enters damage resolution.
```

### 04:CBB3

Step through the nine weapon records.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21          ; Widen A and clear carry.
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Add one record.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318        ; Exclude $1318, the beginning of the projectile pool.
04:CBBD  16  16   BCC $04:CB89      ; Loop through a byte-A reset.
```

### 04:CBBF

No-hit result.

```asm
; Source    M   X   Instruction       Interpretation
04:CBBF   8  16   SEP #$30          ; Force both widths to eight. The exhausted scan can arrive with A16.
04:CBC1   8   8   LDA #$00          ; Return zero and set Z.
04:CBC3   8   8   RTL
```

### 04:CC5C

A missing receiver descriptor prevents a hit.

```asm
; Source    M   X   Instruction       Interpretation
04:CC5C   8  16   PHY
04:CC5D   8  16   LDY $20           ; Fetch the descriptor word into wide Y.
04:CC5F   8  16   BNE $04:CC64      ; A nonzero receiver pointer continues to the weapon pointer check.
04:CC61   8  16   PLY
04:CC62   8  16   CLC               ; Otherwise return carry clear.
04:CC63   8  16   RTL
```

### 04:CEDC

Compute the damage row and split numeric cells from high-bit response selectors.

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33           ; Clear the low byte of receiver scratch.
04:CEDE   8  16   REP #$20
04:CEE0  16  16   STX $1F30         ; Save the colliding weapon slot.
04:CEE3  16  16   LDA $000A,X
04:CEE6  16  16   AND #$00FF
04:CEE9  16  16   STA $0000         ; Save a zero-extended weapon ID.
04:CEEC  16  16   LDA $28
04:CEEE  16  16   AND #$00FF
04:CEF1  16  16   ASL A             ; Double the receiver ID for a relative word offset.
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; Under the reviewed DB=$06 convention, receiver three reads $00DE at $06:E4AB.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add the weapon ID to the relative row displacement.
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20
04:CEFD   8  16   STZ $0005
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004         ; Default response is positive.
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA
04:CF0E   8  16   LDA $E4A5,Y       ; Row three begins at $06:E583. Weapon $08 reads $82 at $06:E58B.
04:CF11   8  16   BPL $04:CF22      ; Nonnegative entries take the damage path.
04:CF13   8  16   STX $0000         ; Save the weapon address before replacing X.
04:CF16   8  16   AND #$7F
04:CF18   8  16   TAX
04:CF19   8  16   JSR ($CFE4,X)     ; A masked $02 is an unscaled word offset to $04:D00E.
04:CF1C   8  16   LDX $0000
04:CF1F   8  16   JMP $CFA3         ; Rejoin the shared result builder.
```

### 04:CF22

Ordinary damage path.

```asm
; Source    M   X   Instruction       Interpretation
04:CF22   8  16   BNE $04:CF27
04:CF24   8  16   STZ $0004         ; A zero damage entry clears the default return byte.
04:CF27   8  16   LDA $1F2F
04:CF2A   8  16   CMP #$19
04:CF2C   8  16   BEQ $04:CF32
04:CF2E   8  16   CMP #$1A
04:CF30   8  16   BNE $04:CF38
04:CF32   8  16   LDA #$34
04:CF34   8  16   JSL $018000       ; Issue the conditional control request.
04:CF38   8  16   LDA $27
04:CF3A   8  16   AND #$7F
04:CF3C   8  16   SEC
04:CF3D   8  16   SBC $E4A5,Y       ; Subtract the row byte from the receiver value masked to seven bits.
04:CF40   8  16   BMI $04:CF5C      ; Negative or zero selects lethal status.
04:CF42   8  16   BEQ $04:CF5C
04:CF44   8  16   STA $27           ; Store the positive remainder.
04:CF46   8  16   LDA #$20
04:CF48   8  16   JSL $018000
04:CF4C   8  16   LDA #$08
04:CF4E   8  16   STA $0001,X       ; Set the weapon mode, not the rotor mode, to eight.
04:CF51   8  16   STZ $0002,X
04:CF54   8  16   STZ $0003,X
04:CF57   8  16   INC $0030,X       ; Increment the weapon-side counter.
04:CF5A   8  16   BRA $04:CF6A      ; Check for a surviving linked attack.
```

### 04:CF5C

Lethal ordinary damage.

```asm
; Source    M   X   Instruction       Interpretation
04:CF5C   8  16   STZ $27           ; Zero receiver HP.
04:CF5E   8  16   LDA #$06
04:CF60   8  16   STA $0001,X       ; Set weapon mode six.
04:CF63   8  16   LDA #$FF
04:CF65   8  16   STA $0004         ; Save $FF for the negative result.
04:CF68   8  16   BRA $04:CF9F      ; Continue to the receiver marker.
```

### 04:CF6A

Surviving contact selects one of two paths into rotor mode $0A.

```asm
; Source    M   X   Instruction       Interpretation
04:CF6A   8  16   LDA $000A,X
04:CF6D   8  16   CMP #$04
04:CF6F   8  16   BEQ $04:CF7B      ; Weapon ID four uses the following table cell.
04:CF71   8  16   CMP #$17
04:CF73   8  16   BEQ $04:CF89      ; Weapon $17 and $0E share the short timer path.
04:CF75   8  16   CMP #$0E
04:CF77   8  16   BNE $04:CF9F      ; Other IDs proceed to mark HP.
04:CF79   8  16   BRA $04:CF89      ; ID $0E takes the same path as $17.
```

### 04:CF7B

Weapon four sets the next-cell parameter and a separate counter.

```asm
; Source    M   X   Instruction       Interpretation
04:CF7B   8  16   SEP #$20
04:CF7D   8  16   INY               ; Advance one byte in the row.
04:CF7E   8  16   LDA $E4A5,Y
04:CF81   8  16   STA $33           ; Store the adjacent cell in +$33.
04:CF83   8  16   LDA #$44
04:CF85   8  16   STA $30           ; Start at $44.
04:CF87   8  16   BRA $04:CF93      ; Join the linked-mode assignment.
```

### 04:CF89

Start the short counter when needed and retain a link in the weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
04:CF89   8  16   SEP #$20
04:CF8B   8  16   LDA $30
04:CF8D   8  16   BNE $04:CF93      ; Preserve an existing nonzero count.
04:CF8F   8  16   LDA #$10
04:CF91   8  16   STA $30           ; Otherwise start at sixteen.
04:CF93   8  16   LDA #$0A
04:CF95   8  16   STA $01           ; Set receiver mode $0A.
04:CF97   8  16   REP #$20
04:CF99  16  16   TDC
04:CF9A  16  16   STA $0038,X       ; Store the receiver direct page in the weapon record.
04:CF9D  16  16   SEP #$20
04:CF9F   8  16   LDA #$80
04:CFA1   8  16   TSB $27           ; Mark the high HP bit after ordinary resolution.
```

### 04:D00E

Column eight special action for row three.

```asm
; Source    M   X   Instruction       Interpretation
04:D00E   8  16   TXY               ; Save the masked selector in Y.
04:D00F   8  16   LDX $0000         ; Restore the colliding weapon address from absolute scratch.
04:D012   8  16   LDA #$06
04:D014   8  16   STA $0001,X       ; Set weapon mode six.
04:D017   8  16   LDA #$FF
04:D019   8  16   STA $0002,X       ; Set weapon substate $FF.
04:D01C   8  16   TYA
04:D01D   8  16   STA $0003,X       ; Store the low selector byte in the weapon.
04:D020   8  16   LDA #$0A
04:D022   8  16   STA $01           ; Enter receiver mode $0A without a numeric subtraction.
04:D024   8  16   REP #$20
04:D026  16  16   STA $33
04:D028  16  16   STX $33           ; Wide X overwrites the preceding temporary word with the weapon address.
04:D02A  16  16   TDC
04:D02B  16  16   STA $0038,X       ; Link the weapon back to this receiver.
04:D02E  16  16   SEP #$20
04:D030   8  16   STZ $0004         ; Return zero through absolute scratch.
04:D033   8  16   RTS
```

### 04:CFA3

Choose the contact side before publishing the result.

```asm
; Source    M   X   Instruction       Interpretation
04:CFA3   8  16   LDA #$00
04:CFA5   8  16   STA $1F2D
04:CFA8   8  16   LDY $001A,X       ; Read signed horizontal weapon speed.
04:CFAB   8  16   BEQ $04:CFB6      ; A zero speed falls back to integer coordinates.
04:CFAD   8  16   BPL $04:CFBF
04:CFAF   8  16   LDA #$40
04:CFB1   8  16   STA $1F2D         ; Negative speed selects the $40 marker.
04:CFB4   8  16   BRA $04:CFBF
```

### 04:CFB6

Coordinate fallback.

```asm
; Source    M   X   Instruction       Interpretation
04:CFB6   8  16   LDY $0005,X
04:CFB9   8  16   CPY $05           ; Compare weapon X to target X.
04:CFBB   8  16   BCC $04:CFBF
04:CFBD   8  16   BRA $04:CFAF      ; Greater or equal selects the $40 marker.
```

### 04:CFBF

Return the saved result byte and flags to the receiver.

```asm
; Source    M   X   Instruction       Interpretation
04:CFBF   8  16   LDA $0004
04:CFC2   8  16   PHA               ; Save the result across the contact helper.
04:CFC3   8  16   LDA $0005
04:CFC6   8  16   PHA               ; Save the auxiliary flag.
04:CFC7   8  16   PHX
04:CFC8   8  16   JSL $04D781
04:CFCC   8  16   PLX
04:CFCD   8  16   REP #$20          ; Select word stores for weapon output fields.
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X
04:CFDB  16  16   SEP #$30          ; Return to byte widths before pulling the two bytes.
04:CFDD   8   8   PLA
04:CFDE   8   8   BEQ $04:CFE2
04:CFE0   8   8   SEP #$40          ; A nonzero auxiliary result sets overflow.
04:CFE2   8   8   PLA               ; The final pull determines Z and N for the rotor branches.
04:CFE3   8   8   RTL
```

### 02:DDF6

Mode $0A selects shared processing with submission enabled.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF6   8   8   LDA #$00
02:DDF8   8   8   STA $7FCFE0       ; Clear the long-address gate.
02:DDFC   8   8   BRA $02:DE04      ; Continue into the common service.
```

### 02:DE04

Route the shared service by the global selector and HP flags.

```asm
; Source    M   X   Instruction       Interpretation
02:DE04   8   8   JSR $DEA7         ; Restore receiver attributes according to pool.
02:DE07   8   8   LDA $0A0B
02:DE0A   8   8   CMP #$10
02:DE0C   8   8   BEQ $02:DE3B      ; Selector $10 uses zero as the terminal countdown result.
02:DE0E   8   8   CMP #$04
02:DE10   8   8   BEQ $02:DE63      ; Selector four uses the +$33 link path.
02:DE12   8   8   BIT $27
02:DE14   8   8   BVS $02:DE1C      ; HP bit six requests a further subtraction.
02:DE16   8   8   DEC $30           ; Decrement before testing the sign.
02:DE18   8   8   BMI $02:DE2F      ; From sixteen, the ordinary path reaches $FF on decrement seventeen.
02:DE1A   8   8   BRA $02:DE88      ; Other results go to the submission tail.
```

### 02:DEA7

The projectile range restores attributes directly.

```asm
; Source    M   X   Instruction       Interpretation
02:DEA7   8   8   PHP
02:DEA8   8   8   REP #$20
02:DEAA  16   8   TDC
02:DEAB  16   8   CMP #$1318        ; Compare the direct page with the start of the projectile pool.
02:DEAE  16   8   BCC $02:DEB8      ; Lower addresses take a separate body path.
02:DEB0  16   8   SEP #$20
02:DEB2   8   8   LDA $10
02:DEB4   8   8   STA $11           ; Restore projectile attributes before countdown processing.
02:DEB6   8   8   BRA $02:DED3
```

### 02:DED3

Restore flags saved by the attribute helper.

```asm
; Source    M   X   Instruction       Interpretation
02:DED3   8   8   PLP               ; Restore the caller status.
```

### 02:DED4

Return to the common update.

```asm
; Source    M   X   Instruction       Interpretation
02:DED4   8   8   RTS               ; Continue with byte A and X.
```

### 02:DE1C

HP bit six secondary subtraction.

```asm
; Source    M   X   Instruction       Interpretation
02:DE1C   8   8   LDA $27
02:DE1E   8   8   AND #$3F          ; Keep the lower six HP bits.
02:DE20   8   8   SEC
02:DE21   8   8   SBC $33           ; Subtract the byte at +$33.
02:DE23   8   8   STA $27
02:DE25   8   8   BEQ $02:DE59      ; Zero and negative results select destructive retirement.
02:DE27   8   8   BMI $02:DE59
02:DE29   8   8   LDA #$20
02:DE2B   8   8   STA $30           ; A positive remainder starts a new count of 32.
02:DE2D   8   8   BRA $02:DE53
```

### 02:DE2F

Ordinary recovery.

```asm
; Source    M   X   Instruction       Interpretation
02:DE2F   8   8   LDA #$40
02:DE31   8   8   TRB $27           ; Clear the secondary subtraction flag.
02:DE33   8   8   STZ $30           ; Clear the countdown.
02:DE35   8   8   LDA #$02
02:DE37   8   8   STA $01           ; Resume mode two before the window checks.
02:DE39   8   8   BRA $02:DE88
```

### 02:DE3B

Selector $10 counts to zero.

```asm
; Source    M   X   Instruction       Interpretation
02:DE3B   8   8   DEC $30
02:DE3D   8   8   BNE $02:DE49      ; While the count is nonzero, call the weapon service.
02:DE3F   8   8   LDA $27
02:DE41   8   8   BEQ $02:DE59      ; Zero HP on expiry selects destructive retirement.
02:DE43   8   8   LDA #$02
02:DE45   8   8   STA $01           ; Otherwise resume mode two on the sixteenth decrement from $10.
02:DE47   8   8   BRA $02:DE88
```

### 02:DE49

Weapon response during selector $10 processing.

```asm
; Source    M   X   Instruction       Interpretation
02:DE49   8   8   JSL $04CB74       ; Reuse the guarded scan.
02:DE4D   8   8   BEQ $02:DE61      ; Zero or overflow bypasses attribute modification.
02:DE4F   8   8   BVS $02:DE61
02:DE51   8   8   BMI $02:DE59      ; Negative selects destructive retirement.
```

### 02:DE53

Nonlethal attribute change.

```asm
; Source    M   X   Instruction       Interpretation
02:DE53   8   8   LDA #$0E
02:DE55   8   8   TRB $11           ; Clear bits 1 through 3.
02:DE57   8   8   BRA $02:DE61      ; Rejoin the shared exit.
```

### 02:DE59

Retirement during the common service.

```asm
; Source    M   X   Instruction       Interpretation
02:DE59   8   8   STZ $27           ; Clear HP.
02:DE5B   8   8   LDA #$04
02:DE5D   8   8   STA $01           ; Select retirement.
02:DE5F   8   8   STZ $02           ; Queue the first effects pass.
02:DE61   8   8   BRA $02:DE88      ; Still enter the service tail.
```

### 02:DE63

Selector four tests the linked weapon and its status.

```asm
; Source    M   X   Instruction       Interpretation
02:DE63   8   8   LDA $33
02:DE65   8   8   BEQ $02:DE2F      ; A zero low link byte goes to ordinary recovery.
02:DE67   8   8   REP #$30
02:DE69  16  16   LDX $33           ; Use the full link after widening both registers.
02:DE6B  16  16   LDA $0000,X
02:DE6E  16  16   AND #$0040
02:DE71  16  16   BNE $02:DE7E      ; A set bit six branches to the word-width coordinate copy.
02:DE73  16  16   SEP #$20          ; Otherwise switch to byte A before reading the linked status.
02:DE75   8  16   LDA #$00
02:DE77   8  16   EOR $000E,X
02:DE7A   8  16   STA $02           ; Store the status in the rotor substate.
02:DE7C   8  16   BEQ $02:DE9C      ; Zero branches directly to mode four. Nonzero falls into the copy with byte A.
```

### 02:DE7E

Width-sensitive copy from the linked record.

```asm
; Source    M   X   Instruction       Interpretation
02:DE7E  16  16   LDA $0005,X       ; Shown with word A for the taken branch at $DE71. Fallthrough from $DE7C uses identical opcodes with byte A.
02:DE81  16  16   STA $05           ; The byte path replaces only the low integer X byte.
02:DE83  16  16   LDA $0008,X
02:DE86  16  16   STA $08           ; Y follows the same width rule. Both paths preserve fractional bytes.
```

### 02:DE88

Shared exit resets widths before checking submission and range.

```asm
; Source    M   X   Instruction       Interpretation
02:DE88   8   8   SEP #$30          ; Normalize the incoming widths.
02:DE8A   8   8   LDA $7FCFE0
02:DE8E   8   8   BNE $02:DEA0      ; Nonzero long gate skips both tests.
02:DE90   8   8   JSL $02D636       ; Submit using the narrow window first.
02:DE94   8   8   JSL $02D58A       ; Then evaluate the wider retention rectangle.
02:DE98   8   8   BCC $02:DEA0      ; Success exits without testing +$0E here.
02:DE9A   8   8   INC $01           ; The increment is overwritten by the following mode assignment.
02:DE9C   8   8   LDA #$04
02:DE9E   8   8   STA $01           ; Set mode four without setting the substate to four. The existing +$02 determines effects.
02:DEA0   8   8   SEP #$10
02:DEA2   8   8   RTL
```

### 02:DB3F

Mode six special action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:DB3F   8   8   LDA $33
02:DB41   8   8   AND #$07          ; Retain three low bits.
02:DB43   8   8   DEC A             ; Convert a one-based selector by decrementing before doubling. Zero would produce offset $FE.
02:DB44   8   8   ASL A
02:DB45   8   8   TAX
02:DB46   8   8   LDA $33
02:DB48   8   8   AND #$18          ; Bits 3 and 4 provide a second word-table offset after shifting twice.
02:DB4A   8   8   LSR A
02:DB4B   8   8   LSR A
02:DB4C   8   8   STA $0000
02:DB4F   8   8   PHP
02:DB50   8   8   JSR ($DB6C,X)     ; Indexed JSR in bank $02. Five words precede the routine at $DB76.
02:DB53   8   8   BCS $02:DB58      ; Carry selects an optional submission.
02:DB55   8   8   PLP               ; Restore entry flags for the skip path.
```

### 02:DB56

Skip submission when the action returned carry clear.

```asm
; Source    M   X   Instruction       Interpretation
02:DB56   8   8   BRA $02:DB5D      ; Continue at the range check.
```

### 02:DB58

Alternate flag restore for a carry-set action.

```asm
; Source    M   X   Instruction       Interpretation
02:DB58   8   8   PLP               ; Restore entry status.
```

### 02:DB59

Conditional submission followed by the broad check.

```asm
; Source    M   X   Instruction       Interpretation
02:DB59   8   8   JSL $02D636       ; The carry-set path submits first.
02:DB5D   8   8   JSL $02D58A       ; Both paths check the broad range.
02:DB61   8   8   BCC $02:DB6B
02:DB63   8   8   LDA #$04
02:DB65   8   8   STA $01           ; Outside selects retirement without resetting the substate here.
02:DB67   8   8   LDA #$40
02:DB69   8   8   TRB $33           ; Clear bit six of action scratch.
02:DB6B   8   8   RTL
```

### 02:D9C0

Independent fragment attempt using the smaller effects pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C0   8   8   PHP
02:D9C1   8   8   SEP #$20
02:D9C3   8   8   REP #$10
02:D9C5   8  16   STA $0002         ; Save the requested subtype.
02:D9C8   8  16   LDA #$2B
02:D9CA   8  16   STA $0003         ; Use effects ID $2B.
02:D9CD   8  16   JSL $02D859
02:D9D1   8  16   BNE $02:DA18      ; Failure goes directly to the carry-set return.
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X       ; Claim the effects slot.
02:D9D8   8  16   LDA $16
02:D9DA   8  16   STA $0016,X
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X
02:D9E2   8  16   LDA $0000
02:D9E5   8  16   STA $0012,X       ; Queue selector comes from absolute scratch byte zero.
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X       ; Subtype eight or nine for these calls.
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0          ; Only the high two bits of scratch byte one participate in the XOR.
02:D9F9   8  16   EOR $11
02:D9FB   8  16   STA $0011,X
02:D9FE   8  16   REP #$20
02:DA00  16  16   STZ $000C
02:DA03  16  16   LDA $05
02:DA05  16  16   STA $0005,X       ; Copy integer X.
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X       ; Copy integer Y.
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002
02:DA12   8  16   STX $0002         ; Replace the scratch subtype with the allocated slot address.
02:DA15   8  16   PLP               ; Restore caller status.
```

### 02:DA16

Fragment success.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Return carry clear.
02:DA17   8   8   RTL
```

### 02:DA18

Restore after fragment failure.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; Restore caller widths.
```

### 02:DA19

Fragment failure.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; Return carry set. The rotor ignores it.
02:DA1A   8   8   RTL
```

### 04:D6E0

Blast request has a control call before allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:D6E0   8   8   PHP
04:D6E1   8   8   LDA #$23
04:D6E3   8   8   JSL $018000       ; Issue the control request before any slot check.
04:D6E7   8   8   REP #$20
04:D6E9  16   8   LDA $05
04:D6EB  16   8   STA $0000         ; Save word X in absolute scratch.
04:D6EE  16   8   LDA $08
04:D6F0  16   8   STA $0002         ; Save word Y.
04:D6F3  16   8   LDA #$0508
04:D6F6  16   8   STA $0004         ; Store the parameter pair $08 and $05.
04:D6F9  16   8   BRA $04:D6AF      ; Share the common effects allocator tail.
```

### 04:D6AF

Separate blast attempt.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AF  16   8   REP #$10
04:D6B1  16  16   SEP #$20
04:D6B3   8  16   JSL $02D859       ; Search the smaller effects slots.
04:D6B7   8  16   BNE $04:D6DE      ; Skip all writes on failure.
04:D6B9   8  16   INC $0000,X
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X       ; Effects ID two.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; Store subtype five.
04:D6CD   8  16   STZ $0018,X
04:D6D0   8  16   REP #$20
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X       ; Copy the staged X word.
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X       ; Copy the staged Y word.
04:D6DE  16  16   PLP               ; Restore original status from either path.
```

### 04:D6DF

Return regardless of blast allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF   8   8   RTL               ; The rotor remains occupied until a later mode-four call.
```

### 02:D859

Forty shared effects records, independent of the eight projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; Begin at $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; The first zero word succeeds.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Stride is $20 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Stop before $1D18.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Nonzero byte signals exhaustion.
02:D872   8  16   RTL
```

### 02:D8C1

Effect allocation success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Keep X wide, restore byte A and force Z.
02:D8C3   8  16   RTL
```

## Sources

- `docs/enemies/native/review/X3-EarthCommander.md`
- `docs/parity/native-code/x3/x3-actor-earth-commander.md`
- `XSharp.Enemies.X3/Enemies/Functional/EarthCommanderParts.cs`
- `XSharp.Enemies.X3/Enemies/Functional/EarthCommander.cs`

## Open questions

- C# checks owner lifetime and 64-pixel bounds before AdvanceStun. The ROM checks only the owner mode byte here and handles the wide window late in the shared service. The managed owner reference also avoids stale native slot links after allocation failure or reuse.
- The managed drill countdown represents one recovery path. The receiver row also routes column $08 into a linked attack with no immediate HP subtraction. The external producers of modes $06 and $08, the individual $02:DB6C actions and the lifetime of linked attack slots remain open.
- The queue count check is local. Whether the queue fills, how the two scheduler paths alternate in a particular room, which weapon records overlap and whether each allocation succeeds need runtime traces. No gameplay parity or full collision geometry proof is claimed.
