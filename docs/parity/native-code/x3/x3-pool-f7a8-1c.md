# X3 — Ray Splasher projectile $1C, emitters and trailing samples

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Two player weapon records ($0B and $14) allocate the same ray ($1C). The arm copies the current pattern before advancing, while the charged emitter advances first. The projectile computes signed speed, reserves a 128-byte ring and tries to link two small effects ($0F). They read different older positions through the parent cursor. A missed submission still writes a position before drain begins. The impact path writes invalid pairs immediately. The mask is released one update before the record is cleared.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon | +$00 | 1 | Activity. A nonzero record is active. Restricted updates require bit 7. The allocator checks the word including mode. | `80:DBA7`, `80:DBCD`, `02:D8C9`, `01:A220`, `01:B8F0` |
| Weapon | +$01 | 1 | Even mode. Ray offsets 0, 2, 4/6/8 and $0A select initialization, flight, impact and drain. | `01:A243`, `01:A256`, `01:A2D7`, `01:A2FF` |
| Ray | +$02 | 1 | Impact initialization flag or drain phase. In drain, 0 arms, 1 counts and 2 frees. | `01:A258`, `01:A2E6`, `01:A301`, `01:A30A`, `01:A325` |
| Ray | +$04 | 3 | Fractional X byte then integer X word. The creators copy only the integer word. | `01:A239`, `01:B90B`, `02:D795`, `02:D7A2`, `01:A353` |
| Ray | +$07 | 3 | Fractional Y byte then integer Y word. The creators copy only the integer word. | `01:A23E`, `01:B910`, `02:D7AB`, `02:D7BE`, `01:A359` |
| Weapon | +$0A | 1 | Local weapon ID. $1C is written by both emitters. | `01:A21D`, `01:B8ED`, `80:DBFF` |
| Ray | +$0B | 1 | Arm pattern 0..7 at $06:B9C8 or charged $80..$8F at $06:B9D0 after clearing bit 7. | `01:A22D`, `01:B904`, `01:A264`, `01:A269`, `01:A27A` |
| Ray | +$0E | 1 | Visibility result. $81 survives as 1 after dispatch clears bit 7, even if the list filled. Zero requests drain in flight. | `02:D658`, `02:D65F`, `80:DBFD`, `01:A2CB` |
| Ray | +$0F | 1 | Sign bit ends impact after animation advancement. | `01:A2F9`, `01:A2FB` |
| Ray | +$11 | 1 | Emitter attributes. Bit 6 clear rotates arm direction by a half-turn. Charged lookup bypasses the test. | `01:A228`, `01:B8F8`, `01:A26C`, `01:A26E` |
| Ray | +$12 | 1 | Submission list offset zero, unlike the reader's two. | `01:A260`, `02:D663` |
| Ray | +$16 | 1 | Animation group $0D. Selectors 3 and 6 initialize flight and impact. | `01:A2A2`, `01:A2A6`, `01:A2EA` |
| Ray | +$1A | 2 | Signed X displacement per update in 1/256 pixel units, eight times the first word per four-byte vector. | `01:A282`, `01:A289`, `02:D793` |
| Ray | +$1C | 2 | Signed vertical speed, eight times the second word. Positive values decrease Y. | `01:A28B`, `01:A292`, `02:D7A9` |
| Ray | +$20 | 2 | Installed record word $B9C4. XSharp publishes the same value for the ray. | `01:A294`, `01:A297` |
| Ray | +$30 | 1 | Reset to zero and incremented when drain begins. | `01:A262`, `01:A316` |
| Ray | +$31 | 2 | Installed word $E2DC shared by both emitter setup paths. Consumer outside this trace. | `01:A29C`, `01:A1C1`, `01:B800` |
| Ray | +$37 | 1 | Drain countdown from eight. Seven nonzero decrements write sentinels, zero releases the mask. | `01:A31A`, `01:A31D`, `01:A31F` |
| Ray | +$38 | 1 | Reservation mask retained until phase 1 ends. | `01:A2AD`, `01:A327`, `01:A329` |
| Ray | +$39 | 2 | Near base in DB $7F. $B800 plus $80 times the bit index. 32 pairs of X and Y words. | `01:A2BF`, `01:A3C3`, `01:A355`, `01:A35B`, `01:A374` |
| Ray | +$3D | 2 | Next write displacement, low byte plus a cleared high byte. Step four modulo 128. | `01:A2AF`, `01:A2B1`, `01:A366`, `01:A383`, `01:85C4` |
| Emitter | +$37 | 1 | Count before checking the low three bits. Upper bounds are 60 for the arm and 180 for hover, both exclusive. | `01:A1BA`, `01:A1E5`, `01:A1E9`, `01:B84E`, `01:B858`, `01:B85C` |
| Emitter | +$3D | 1 | Success-only cursor. Arm uses and then increments modulo eight. Charged increments first modulo sixteen. | `01:A1B8`, `01:A22B`, `01:A233`, `01:B7ED`, `01:B8FB`, `01:B900` |
| Small effect | +$0B | 1 | Far selector 1 uses -12 bytes and near selector 0 uses -8 from the next write. | `01:A3A1`, `01:85BB`, `01:85CB` |
| Small effect | +$0C | 2 | Parent weapon record address, used directly to read its cursor. | `01:A3A7`, `01:85C2`, `01:85C4` |
| Small effect | +$1A | 2 | Copied ring base word. X=$FFFF frees the effect without checking Y. | `01:A3AC`, `01:85D6`, `01:85D8`, `01:85ED` |
| WRAM | $1F64 | 1 | Mask of reserved rings. The search takes the first clear bit, starting at bit 0. | `01:A338`, `01:A347`, `01:A329` |
| WRAM | $1F35 | 1 | Scheduler gate changed by the arm controller. Separate early and late checks. | `80:D992`, `80:D9D8`, `01:A1AC`, `01:A209` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:A248` | `54 A2` | `01` | `01:A254` | `01:A245` | Offset $00. Initialize the ray and select a facing-relative direction for the arm variant. |
| `01:A24A` | `CB A2` | `01` | `01:A2CB` | `01:A245` | Offset $02. Flight mode 2 tests the remaining submission byte. |
| `01:A24C` | `E0 A2` | `01` | `01:A2E0` | `01:A245` | Offset $04. Modes 4, 6 and 8 enter the same impact handler. |
| `01:A24E` | `E0 A2` | `01` | `01:A2E0` | `01:A245` | Offset $06. Modes 4, 6 and 8 enter the same impact handler. |
| `01:A250` | `E0 A2` | `01` | `01:A2E0` | `01:A245` | Offset $08. Modes 4, 6 and 8 enter the same impact handler. |
| `01:A252` | `0A A3` | `01` | `01:A30A` | `01:A245` | Offset $0A. Dispatch mode $0A by phase. |
| `01:A190` | `9C A1` | `01` | `01:A19C` | `01:A18D` | Offset $00. Initialize the arm timer and pattern before falling through to active logic. |
| `01:A192` | `D5 A1` | `01` | `01:A1D5` | `01:A18D` | Offset $02. Copy the current facing and test whether firing can continue. |
| `01:A194` | `01 A2` | `01` | `01:A201` | `01:A18D` | Offset $04. Redirect arm modes 4, 6 and 8 to cleanup. |
| `01:A196` | `01 A2` | `01` | `01:A201` | `01:A18D` | Offset $06. Redirect arm modes 4, 6 and 8 to cleanup. |
| `01:A198` | `01 A2` | `01` | `01:A201` | `01:A18D` | Offset $08. Redirect arm modes 4, 6 and 8 to cleanup. |
| `01:A19A` | `06 A2` | `01` | `01:A206` | `01:A18D` | Offset $0A. Release the arm emitter. |
| `01:B7BB` | `C7 B7` | `01` | `01:B7C7` | `01:B7B8` | Offset $00. Seed the charged orb and its independent cursor. |
| `01:B7BD` | `0F B8` | `01` | `01:B80F` | `01:B7B8` | Offset $02. Select cast, rise or hover by secondary mode. |
| `01:B7BF` | `7C B8` | `01` | `01:B87C` | `01:B7B8` | Offset $04. Dispatch end effects for the charged emitter. |
| `01:B7C1` | `7C B8` | `01` | `01:B87C` | `01:B7B8` | Offset $06. Dispatch end effects for the charged emitter. |
| `01:B7C3` | `7C B8` | `01` | `01:B87C` | `01:B7B8` | Offset $08. Dispatch end effects for the charged emitter. |
| `01:B7C5` | `86 B8` | `01` | `01:B886` | `01:B7B8` | Offset $0A. Release the charged emitter. |
| `01:B814` | `1A B8` | `01` | `01:B81A` | `01:B811` | Offset $00. Check the cast state before release. |
| `01:B816` | `3C B8` | `01` | `01:B83C` | `01:B811` | Offset $02. Rise until the stored velocity reaches exactly zero. |
| `01:B818` | `58 B8` | `01` | `01:B858` | `01:B811` | Offset $04. Test the charged timer after increment. |
| `02:D66C` | `8F D6` | `02` | `02:D68F` | `02:D669` | Offset $00. Priority offset $00 appends to the list at $0740. |
| `02:D66E` | `A4 D6` | `02` | `02:D6A4` | `02:D669` | Offset $02. Priority offset $02 appends to the list at $0780. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Offset $04. Priority offset $04 appends to the list at $07C0. |
| `02:D672` | `CE D6` | `02` | `02:D6CE` | `02:D669` | Offset $06. Priority offset $06 appends to the list at $0800. |
| `02:D674` | `E3 D6` | `02` | `02:D6E3` | `02:D669` | Offset $08. Priority offset $08 appends to the list at $0840. |
| `02:D676` | `7A D6` | `02` | `02:D67A` | `02:D669` | Offset $0A. Priority offset $0A appends to the first 32-word list. |
| `02:D678` | `8E D6` | `02` | `02:D68E` | `02:D669` | Offset $0C. Offset $0C and the first list's exit return immediately. |
| `80:F7BE` | `2B F8` | `80` | `80:F82B` | `80:DC03` | Weapon ID $0B selects the arm emitter. |
| `80:F7D0` | `58 F8` | `80` | `80:F858` | `80:DC03` | Weapon ID $14 selects the charged emitter. |
| `80:F545` | `FA F5` | `80` | `80:F5FA` | `80:DB1B` | Small effect $0F selects the reader in the ordinary pass. |
| `80:F545` | `FA F5` | `80` | `80:F5FA` | `80:DB42` | The restricted pass uses the same reader. |
| `80:F7E0` | `80 F8` | `80` | `80:F880` | `80:DC03` | Local ID $1C selects this bridge through the $F7A8 word directory. |
| `01:85E6` | `28 D9 02` | encoded | `02:D928` | `01:85E5` | Retire the reader without reading Y. |
| `01:85F9` | `36 D6 02` | encoded | `02:D636` | `01:85F8` | Check visibility separately from sentinel handling. |
| `01:A1F7` | `10 A2` | `01` | `01:A210` | `01:A1F6` | Request an arm ray. |
| `01:A1FE` | `36 D6 02` | encoded | `02:D636` | `01:A1FD` | Submit the emitter. |
| `01:A20D` | `33 D9 02` | encoded | `02:D933` | `01:A20C` | Free the weapon record. |
| `01:A216` | `C4 D8 02` | encoded | `02:D8C4` | `01:A215` | Search the weapon pool. |
| `01:A2AB` | `31 A3` | `01` | `01:A331` | `01:A2AA` | Scan the low eight mask bits. |
| `01:A2C2` | `B7 A3` | `01` | `01:A3B7` | `01:A2C1` | Fill all 64 words before creating readers. This routine returns with byte widths. |
| `01:A2C5` | `86 A3` | `01` | `01:A386` | `01:A2C4` | Attempt the far effect before the near effect. |
| `01:A2C8` | `36 D6 02` | encoded | `02:D636` | `01:A2C7` | Tail-call the common submission test. |
| `01:A2D0` | `8E D7 02` | encoded | `02:D78E` | `01:A2CF` | Add signed X speed and subtract signed Y speed. |
| `01:A2DA` | `4B A3` | `01` | `01:A34B` | `01:A2D9` | Both branches append a valid pair, including the last stationary pair. |
| `01:A2DD` | `36 D6 02` | encoded | `02:D636` | `01:A2DC` | Refresh submission after the write. |
| `01:A2EF` | `69 A3` | `01` | `01:A369` | `01:A2EE` | Append an invalid pair immediately. |
| `01:A2F2` | `36 D6 02` | encoded | `02:D636` | `01:A2F1` | Submit without advancing the script on this visit. |
| `01:A304` | `69 A3` | `01` | `01:A369` | `01:A303` | Write an invalid pair even on the transition. |
| `01:A307` | `36 D6 02` | encoded | `02:D636` | `01:A306` | Submit once more. |
| `01:A322` | `69 A3` | `01` | `01:A369` | `01:A321` | The seven nonzero decrements append invalid pairs. |
| `01:A32E` | `33 D9 02` | encoded | `02:D933` | `01:A32D` | Tail-call the common large-record cleanup. |
| `01:A38C` | `59 D8 02` | encoded | `02:D859` | `01:A38B` | Request a free record without changing Y. |
| `01:B867` | `E0 B8` | `01` | `01:B8E0` | `01:B866` | Request a charged ray. |
| `01:B879` | `36 D6 02` | encoded | `02:D636` | `01:B878` | Refresh its visibility status. |
| `01:B88D` | `33 D9 02` | encoded | `02:D933` | `01:B88C` | Free the weapon record. |
| `01:B8E6` | `C4 D8 02` | encoded | `02:D8C4` | `01:B8E5` | Search the weapon pool. |
| `80:D99D` | `C1 DB` | `80` | `80:DBC1` | `80:D99C` | Run the restricted pass. |
| `80:D9A2` | `9F DB` | `80` | `80:DB9F` | `80:D9A1` | The arm initializer can increment $1F35 during dispatch. |
| `80:D9E3` | `C1 DB` | `80` | `80:DBC1` | `80:D9E2` | Run the restricted pass here instead if requested. |
| `80:D9E8` | `9F DB` | `80` | `80:DB9F` | `80:D9E7` | Timer values count controller invocations. A gate change can affect which passes execute. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Save previous coordinates then dispatch. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Negative records dispatch without the position copy. |
| `80:DBD9` | `36 D6 02` | encoded | `02:D636` | `80:DBD8` | Request submission without running the controller. |
| `80:F5FB` | `78 85 01` | encoded | `01:8578` | `80:F5FA` | Call the reader with its own direct page. |
| `80:F82C` | `8B A1 01` | encoded | `01:A18B` | `80:F82B` | Call the ordinary emitter in bank $01. |
| `80:F859` | `B6 B7 01` | encoded | `01:B7B6` | `80:F858` | Call the charged emitter in bank $01. |
| `80:F881` | `43 A2 01` | encoded | `01:A243` | `80:F880` | Call $01:A243 with the weapon record still in D. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB9F

Scan nine weapon records, saving position before calling active entries.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; Start at $10D8.
80:DBA4  16   8   TCD               ; Record becomes direct page.
80:DBA5  16   8   SEP #$30          ; Restore byte widths.
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip inactive records.
80:DBAB   8   8   JSR $DBEF         ; Save previous coordinates then dispatch.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; Nonzero $1F25 chooses restricted stepping.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Add the $40 stride.
80:DBB9  16   8   CMP #$1318
80:DBBC  16   8   BCC $80:DBA4      ; Stop at exclusive $1318.
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Restricted pass checks the sign of the activity byte.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8        ; Same pool start.
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC      ; Zero skips.
80:DBCD   8   8   BPL $80:DBD4      ; Positive records can only resubmit.
80:DBCF   8   8   JSR $DBF9         ; Negative records dispatch without the position copy.
80:DBD2   8   8   BRA $80:DBDC      ; Continue with the gate check.
```

### 80:DBD4

Restricted pass retains an eligible submission and tests the global gate again.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Require bit 7 of the submission byte.
80:DBD8   8   8   JSL $02D636       ; Request submission without running the controller.
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Zero rejoins the regular path at its gate.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6      ; Advance by the same stride.
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 80:DBEF

Snapshot integer X and Y for ordinary updates.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Store prior X.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Store prior Y.
```

### 80:DBF9

Dispatch through the program bank $80 weapon directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DBF9  16   8   SEP #$20          ; Both direct and snapshot paths converge with M8 following SEP.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear bit 7 only, preserving the low bit tested during flight.
80:DBFF   8   8   LDA $0A           ; Double the byte ID.
80:DC01   8   8   ASL A
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; ID $1C selects byte offset $38 at $80:F7E0.
```

### 80:F880

Cross from the weapon directory to the ray controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F880   8   8   JSL $01A243       ; Call $01:A243 with the weapon record still in D.
80:F884   8   8   RTS               ; RTS balances the original helper call.
```

### 01:A243

Use the current ray mode as a byte offset.

```asm
; Source    M   X   Instruction       Interpretation
01:A243   8   8   LDX $01           ; Read +$01 directly into the eight-bit index.
01:A245   8   8   JMP ($A248,X)     ; Six near words include three aliases.
```

### 01:A254

Initialize the ray and select a facing-relative direction for the arm variant.

```asm
; Source    M   X   Instruction       Interpretation
01:A254   8   8   INC $01
01:A256   8   8   INC $01           ; Two increments enter mode 2.
01:A258   8   8   STZ $02           ; Reset the secondary phase.
01:A25A   8   8   LDA #$FF
01:A25C   8   8   STA $10           ; Install $FF.
01:A25E   8   8   STZ $18
01:A260   8   8   STZ $12           ; Select the first submission list.
01:A262   8   8   STZ $30           ; Clear the later drain marker.
01:A264   8   8   LDA $0B
01:A266   8   8   BMI $01:A277      ; Bit 7 selects the charged sequence.
01:A268   8   8   TAX
01:A269   8   8   LDA $B9C8,X       ; Read the arm's byte in DB $06.
01:A26C   8   8   BIT $11
01:A26E   8   8   BVS $01:A275      ; Attribute bit 6 set keeps the angle.
01:A270   8   8   CLC
01:A271   8   8   ADC #$10          ; Otherwise rotate by 16 of 32 directions.
01:A273   8   8   AND #$1F
01:A275   8   8   BRA $01:A27D      ; Both paths converge before scaling the angle.
```

### 01:A277

Charged directions ignore the facing bit.

```asm
; Source    M   X   Instruction       Interpretation
01:A277   8   8   AND #$7F          ; Remove bit 7 without a second bounds mask.
01:A279   8   8   TAX
01:A27A   8   8   LDA $B9D0,X       ; Read one of sixteen entries for the observed producer.
```

### 01:A27D

Convert an angle to two signed components and install record addresses.

```asm
; Source    M   X   Instruction       Interpretation
01:A27D   8   8   ASL A
01:A27E   8   8   ASL A
01:A27F   8   8   TAX               ; Four bytes per vector.
01:A280   8   8   REP #$20
01:A282  16   8   LDA $06E18E,X     ; Read signed X through an explicit bank-$06 long operand.
01:A286  16   8   ASL A
01:A287  16   8   ASL A
01:A288  16   8   ASL A
01:A289  16   8   STA $1A           ; Store X times eight.
01:A28B  16   8   LDA $06E190,X     ; Read signed Y.
01:A28F  16   8   ASL A
01:A290  16   8   ASL A
01:A291  16   8   ASL A
01:A292  16   8   STA $1C           ; Store Y times eight for subtraction in movement.
01:A294  16   8   LDA #$B9C4
01:A297  16   8   STA $20           ; Set the $B9C4 record word.
01:A299  16   8   LDA #$E2DC
01:A29C  16   8   STA $31           ; Set the $E2DC word.
```

### 01:A29E

Initialize selector 3 in group $0D and reserve a trail ring.

```asm
; Source    M   X   Instruction       Interpretation
01:A29E  16   8   SEP #$20
01:A2A0   8   8   LDA #$0D
01:A2A2   8   8   STA $16           ; Install group $0D.
01:A2A4   8   8   LDA #$03
01:A2A6   8   8   JSL $04B967       ; Initialize the animation controller.
01:A2AA   8   8   JSR $A331         ; Scan the low eight mask bits.
01:A2AD   8   8   STA $38           ; Remember the selected mask for release.
01:A2AF   8   8   STZ $3D           ; Reset the cursor.
01:A2B1   8   8   STZ $3E           ; Also clear the adjacent high byte read by the effects.
```

### 01:A2B3

Compute the ring address from Y.

```asm
; Source    M   X   Instruction       Interpretation
01:A2B3   8   8   REP #$20
01:A2B5  16   8   TYA
01:A2B6  16   8   AND #$00FF        ; Retain the slot index only.
01:A2B9  16   8   XBA
01:A2BA  16   8   LSR A             ; XBA and a right shift multiply by $80.
01:A2BB  16   8   CLC
01:A2BC  16   8   ADC #$B800
01:A2BF  16   8   STA $39           ; Store $B800 plus the byte offset.
01:A2C1  16   8   JSR $A3B7         ; Fill all 64 words before creating readers. This routine returns with byte widths.
```

### 01:A2C4

Request readers and submit once before any flight sample.

```asm
; Source    M   X   Instruction       Interpretation
01:A2C4   8   8   JSR $A386         ; Attempt the far effect before the near effect.
01:A2C7   8   8   JML $02D636       ; Tail-call the common submission test.
```

### 01:A2CB

Flight mode 2 tests the remaining submission byte.

```asm
; Source    M   X   Instruction       Interpretation
01:A2CB   8   8   LDA $0E
01:A2CD   8   8   BEQ $01:A2D5      ; Zero takes the stationary exit.
01:A2CF   8   8   JSL $02D78E       ; Add signed X speed and subtract signed Y speed.
01:A2D3   8   8   BRA $01:A2D9      ; Join the coordinate writer.
```

### 01:A2D5

Arm mode $0A when the preceding submission failed.

```asm
; Source    M   X   Instruction       Interpretation
01:A2D5   8   8   LDA #$0A
01:A2D7   8   8   STA $01           ; Change mode without changing the position.
01:A2D9   8   8   JSR $A34B         ; Both branches append a valid pair, including the last stationary pair.
01:A2DC   8   8   JML $02D636       ; Refresh submission after the write.
```

### 01:A2E0

Modes 4, 6 and 8 enter the same impact handler.

```asm
; Source    M   X   Instruction       Interpretation
01:A2E0   8   8   SEP #$20
01:A2E2   8   8   LDA $02
01:A2E4   8   8   BNE $01:A2F5      ; A nonzero phase skips initialization.
01:A2E6   8   8   INC $02           ; Mark the first visit.
01:A2E8   8   8   LDA #$06
01:A2EA   8   8   JSL $04B967       ; Select animation 6.
01:A2EE   8   8   JSR $A369         ; Append an invalid pair immediately.
01:A2F1   8   8   JML $02D636       ; Submit without advancing the script on this visit.
```

### 01:A2F5

Continue impact until animation bit 7 is set.

```asm
; Source    M   X   Instruction       Interpretation
01:A2F5   8   8   JSL $04B94A       ; Advance the current script.
01:A2F9   8   8   LDA $0F
01:A2FB   8   8   BPL $01:A303      ; A nonnegative control byte keeps the phase.
01:A2FD   8   8   LDA #$0A
01:A2FF   8   8   STA $01           ; Enter mode $0A.
01:A301   8   8   STZ $02           ; Reset its phase.
01:A303   8   8   JSR $A369         ; Write an invalid pair even on the transition.
01:A306   8   8   JML $02D636       ; Submit once more.
```

### 01:A30A

Dispatch mode $0A by phase.

```asm
; Source    M   X   Instruction       Interpretation
01:A30A   8   8   LDA $02
01:A30C   8   8   BEQ $01:A314      ; Zero arms the timer.
01:A30E   8   8   CMP #$02
01:A310   8   8   BNE $01:A31D      ; Values other than 0 and 2 count down.
01:A312   8   8   BRA $01:A32D      ; Phase 2 jumps to record retirement.
```

### 01:A314

Initialize drain without writing a pair.

```asm
; Source    M   X   Instruction       Interpretation
01:A314   8   8   INC $02           ; Advance to phase 1.
01:A316   8   8   INC $30           ; Mark the ray.
01:A318   8   8   LDA #$08
01:A31A   8   8   STA $37           ; Store eight without decrementing this time.
01:A31C   8   8   RTL
```

### 01:A31D

Decrement before the zero test.

```asm
; Source    M   X   Instruction       Interpretation
01:A31D   8   8   DEC $37
01:A31F   8   8   BEQ $01:A325      ; Skip the writer on the eighth decrement.
01:A321   8   8   JSR $A369         ; The seven nonzero decrements append invalid pairs.
01:A324   8   8   RTL
```

### 01:A325

Release the ring before freeing the record.

```asm
; Source    M   X   Instruction       Interpretation
01:A325   8   8   INC $02           ; Set phase 2.
01:A327   8   8   LDA $38
01:A329   8   8   TRB $1F64         ; Clear this mask from $1F64.
01:A32C   8   8   RTL               ; Return with the record still active.
```

### 01:A32D

Retire on the following eligible update.

```asm
; Source    M   X   Instruction       Interpretation
01:A32D   8   8   JML $02D933       ; Tail-call the common large-record cleanup.
```

### 01:A331

Search for the least significant free bit.

```asm
; Source    M   X   Instruction       Interpretation
01:A331   8   8   LDA #$01
01:A333   8   8   STA $0000         ; Initialize a scratch mask to one.
01:A336   8   8   LDY #$00
01:A338   8   8   LDA $1F64         ; Read the eight occupied bits.
01:A33B   8   8   LSR A
01:A33C   8   8   BCC $01:A344      ; A zero carry selects this bit.
01:A33E   8   8   ASL $0000         ; Shift the scratch mask once per occupied low bit.
01:A341   8   8   INY               ; Count occupied low bits in Y.
01:A342   8   8   BRA $01:A33B      ; The next shift tests the remaining bits.
```

### 01:A344

Reserve the chosen bit and return the index and mask.

```asm
; Source    M   X   Instruction       Interpretation
01:A344   8   8   LDA $0000         ; Reload the byte mask, zero when all eight bits were occupied.
01:A347   8   8   TSB $1F64         ; OR it into $1F64 without changing A.
01:A34A   8   8   RTS
```

### 01:A34B

Append the integer coordinate pair.

```asm
; Source    M   X   Instruction       Interpretation
01:A34B   8   8   REP #$20
01:A34D  16   8   PEA $067F         ; Push $06 then $7F for two successive bank pulls.
01:A350  16   8   PLB               ; Set DB to $7F.
01:A351  16   8   LDY $3D           ; Read the byte cursor.
01:A353  16   8   LDA $05
01:A355  16   8   STA ($39),Y       ; Store X through the near ring base.
01:A357  16   8   INY
01:A358  16   8   INY
01:A359  16   8   LDA $08
01:A35B  16   8   STA ($39),Y       ; Store Y two bytes later.
01:A35D  16   8   PLB               ; Restore DB to $06.
01:A35E  16   8   SEP #$20
01:A360   8   8   TYA
01:A361   8   8   CLC
01:A362   8   8   ADC #$02          ; Add two more after the two increments.
01:A364   8   8   AND #$7F
01:A366   8   8   STA $3D           ; New cursor is old plus four modulo $80.
01:A368   8   8   RTS
```

### 01:A369

Append a missing sample in the same format.

```asm
; Source    M   X   Instruction       Interpretation
01:A369   8   8   REP #$20
01:A36B  16   8   PEA $067F
01:A36E  16   8   PLB               ; Select bank $7F.
01:A36F  16   8   LDY $3D
01:A371  16   8   LDA #$FFFF
01:A374  16   8   STA ($39),Y       ; Write $FFFF for X.
01:A376  16   8   INY
01:A377  16   8   INY
01:A378  16   8   STA ($39),Y       ; Write $FFFF for Y.
01:A37A  16   8   PLB               ; Restore bank $06.
01:A37B  16   8   SEP #$20
01:A37D   8   8   TYA
01:A37E   8   8   CLC
01:A37F   8   8   ADC #$02
01:A381   8   8   AND #$7F
01:A383   8   8   STA $3D           ; Advance the cursor by four modulo $80.
01:A385   8   8   RTS
```

### 01:A386

Allocate up to two linked records from the small-effect pool.

```asm
; Source    M   X   Instruction       Interpretation
01:A386   8   8   REP #$10
01:A388   8  16   LDY #$0001        ; Start with parameter 1.
01:A38B   8  16   JSL $02D859       ; Request a free record without changing Y.
01:A38F   8  16   BNE $01:A3B4      ; Failure stops the loop without rolling back an earlier success.
01:A391   8  16   LDA #$0F
01:A393   8  16   STA $000A,X       ; Small effect ID $0F.
01:A396   8  16   LDA #$88
01:A398   8  16   STA $0000,X       ; Activity $88 allows restricted dispatch.
01:A39B   8  16   LDA $11
01:A39D   8  16   STA $0011,X       ; Copy the attributes.
01:A3A0   8  16   TYA
01:A3A1   8  16   STA $000B,X       ; Store 1 first and 0 second.
01:A3A4   8  16   REP #$20
01:A3A6  16  16   TDC
01:A3A7  16  16   STA $000C,X       ; Store the parent direct page as a word.
01:A3AA  16  16   LDA $39
01:A3AC  16  16   STA $001A,X       ; Copy the bank-$7F base word.
01:A3AF  16  16   SEP #$20
01:A3B1   8  16   DEY
01:A3B2   8  16   BPL $01:A38B      ; Repeat only for a nonnegative index.
01:A3B4   8  16   SEP #$10
01:A3B6   8   8   RTS
```

### 01:A3B7

Fill the ring backwards with 32 pairs of $7F00.

```asm
; Source    M   X   Instruction       Interpretation
01:A3B7  16   8   REP #$30
01:A3B9  16  16   PEA $067F
01:A3BC  16  16   PLB               ; Set bank $7F.
01:A3BD  16  16   LDY #$007E        ; Start at offset $7E.
01:A3C0  16  16   LDA #$7F00
01:A3C3  16  16   STA ($39),Y       ; Store the initial word, distinct from the termination sentinel.
01:A3C5  16  16   DEY
01:A3C6  16  16   DEY
01:A3C7  16  16   BPL $01:A3C3      ; Step down two bytes through zero.
01:A3C9  16  16   PLB               ; Restore bank $06.
01:A3CA  16  16   SEP #$30          ; Return with byte widths.
01:A3CC   8   8   RTS
```

### 02:D8C4

Find the first free weapon record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8  16   REP #$30
02:D8C6  16  16   LDX #$10D8        ; Start at $10D8.
02:D8C9  16  16   LDA $0000,X       ; Both activity and mode must be zero.
02:D8CC  16  16   BEQ $02:D8C1      ; A zero word jumps to success.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Advance $40 bytes.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318
02:D8D7  16  16   BCC $02:D8C9      ; Scan below $1318.
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Exhaustion returns A=1 and Z clear.
02:D8DD   8  16   RTL
```

### 02:D859

Find the first free small effect record.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; First of forty records.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; The same success exit returns X16.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Step by $20.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; Stop at $1D18.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Nonzero means no slot.
02:D872   8  16   RTL
```

### 02:D8C1

Shared allocation success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z while retaining the full index.
02:D8C3   8  16   RTL
```

### 02:D933

Release the weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Zero both activity and mode.
02:D937  16   8   STZ $02           ; Clear the phase word.
02:D939  16   8   STZ $0E           ; Clear both flag bytes.
02:D93B  16   8   STZ $2C           ; Clear the word at +$2C.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:D78E

Apply signed fractional movement.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21
02:D791  16   8   LDA $04           ; Read X from the fraction upward.
02:D793  16   8   ADC $1A           ; Add the scaled X speed.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Sign-extend its high byte.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Propagate carry into integer X high.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the stored Y speed from Y.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Test the sign of Y speed.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Extend the subtraction through the high byte.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP
```

### 02:D7C1

Return to the ray writer.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The caller's widths were restored by PLP.
```

### 80:8036

Establish the ordinary data bank before engine operation.

```asm
; Source    M   X   Instruction       Interpretation
80:8036   8   8   SEP #$30
80:8038   8   8   LDA #$06          ; Select bank $06.
80:803A   8   8   PHA
80:803B   8   8   PLB               ; PLB makes it the data bank. Ring helpers explicitly restore this value.
```

### 80:D992

Early weapon pass is gated by $1F35.

```asm
; Source    M   X   Instruction       Interpretation
80:D992   8   8   LDA $1F35
80:D995   8   8   BNE $80:D9B1      ; A nonzero gate skips this pass.
80:D997   8   8   LDA $1F25
80:D99A   8   8   BEQ $80:D9A1      ; Zero $1F25 selects regular processing.
80:D99C   8   8   JSR $DBC1         ; Run the restricted pass.
80:D99F   8   8   BRA $80:D9A4
```

### 80:D9A1

Early regular weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9A1   8   8   JSR $DB9F         ; The arm initializer can increment $1F35 during dispatch.
```

### 80:D9D8

Late gate reads $1F35 again.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D8   8   8   LDA $1F35
80:D9DB   8   8   BEQ $80:D9F7      ; A zero gate skips the late pass.
80:D9DD   8   8   LDA $1F25
80:D9E0   8   8   BEQ $80:D9E7      ; Test the current $1F25 again.
80:D9E2   8   8   JSR $DBC1         ; Run the restricted pass here instead if requested.
80:D9E5   8   8   BRA $80:D9EA
```

### 80:D9E7

Late regular weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9E7   8   8   JSR $DB9F         ; Timer values count controller invocations. A gate change can affect which passes execute.
```

### 80:F82B

Arm emitter ID $0B.

```asm
; Source    M   X   Instruction       Interpretation
80:F82B   8   8   JSL $01A18B       ; Call the ordinary emitter in bank $01.
80:F82F   8   8   RTS               ; Return to the weapon loop.
```

### 01:A18B

Dispatch the arm emitter through six words.

```asm
; Source    M   X   Instruction       Interpretation
01:A18B   8   8   LDX $01
01:A18D   8   8   JMP ($A190,X)     ; Index by mode without scaling.
```

### 01:A19C

Initialize the arm timer and pattern before falling through to active logic.

```asm
; Source    M   X   Instruction       Interpretation
01:A19C   8   8   LDA #$02
01:A19E   8   8   STA $01           ; Set mode 2.
01:A1A0   8   8   LDA #$FF
01:A1A2   8   8   STA $10
01:A1A4   8   8   STA $27
01:A1A6   8   8   STZ $18
01:A1A8   8   8   STZ $12
01:A1AA   8   8   INC $30
01:A1AC   8   8   INC $1F35         ; Increment the scheduler gate.
01:A1AF   8   8   LDA $09E9
01:A1B2   8   8   AND #$70
01:A1B4   8   8   ORA #$06
01:A1B6   8   8   STA $11
01:A1B8   8   8   STZ $3D           ; Start on pattern 0.
01:A1BA   8   8   STZ $37           ; Start the timer at zero.
01:A1BC   8   8   REP #$20
01:A1BE  16   8   LDA #$E2DC
01:A1C1  16   8   STA $31
01:A1C3  16   8   SEP #$20
01:A1C5   8   8   LDA #$43
01:A1C7   8   8   JSL $01802B       ; Send a sound request.
01:A1CB   8   8   LDA #$0D
01:A1CD   8   8   STA $16
01:A1CF   8   8   LDA #$0A
01:A1D1   8   8   JSL $04B967       ; Select the arm animation.
```

### 01:A1D5

Copy the current facing and test whether firing can continue.

```asm
; Source    M   X   Instruction       Interpretation
01:A1D5   8   8   LDA #$40
01:A1D7   8   8   TRB $11           ; Clear the local facing bit.
01:A1D9   8   8   AND $09E9
01:A1DC   8   8   ORA $11
01:A1DE   8   8   STA $11           ; Restore that bit from the player.
01:A1E0   8   8   JSR $8C24
01:A1E3   8   8   BCS $01:A1ED      ; Carry set exits before incrementing.
01:A1E5   8   8   INC $37           ; Increment the timer on eligible visits.
01:A1E7   8   8   LDA $37
01:A1E9   8   8   CMP #$3C
01:A1EB   8   8   BCC $01:A1F2      ; Only timer values below 60 reach the firing test.
01:A1ED   8   8   LDA #$0A
01:A1EF   8   8   STA $01           ; Otherwise enter cleanup.
01:A1F1   8   8   RTL
```

### 01:A1F2

Attempt a ray on counts 8 through 56 in steps of eight.

```asm
; Source    M   X   Instruction       Interpretation
01:A1F2   8   8   AND #$07
01:A1F4   8   8   BNE $01:A1F9      ; Nonmultiples of eight only animate.
01:A1F6   8   8   JSR $A210         ; Request an arm ray.
01:A1F9   8   8   JSL $04B94A       ; Advance the script even after allocation failure.
01:A1FD   8   8   JML $02D636       ; Submit the emitter.
```

### 01:A201

Redirect arm modes 4, 6 and 8 to cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:A201   8   8   LDA #$0A
01:A203   8   8   STA $01           ; Request mode $0A.
01:A205   8   8   RTL
```

### 01:A206

Release the arm emitter.

```asm
; Source    M   X   Instruction       Interpretation
01:A206   8   8   DEC $0A0D
01:A209   8   8   DEC $1F35         ; Decrement the scheduler gate.
01:A20C   8   8   JML $02D933       ; Free the weapon record.
```

### 01:A210

Allocate an arm ray with the current pattern, then advance the pattern.

```asm
; Source    M   X   Instruction       Interpretation
01:A210   8   8   PHP
01:A211   8   8   SEP #$20
01:A213   8   8   REP #$10          ; Widen the destination index.
01:A215   8  16   JSL $02D8C4       ; Search the weapon pool.
01:A219   8  16   BNE $01:A241      ; Failure returns immediately with the pattern unchanged.
01:A21B   8  16   LDA #$1C
01:A21D   8  16   STA $000A,X       ; Write ID $1C.
01:A220   8  16   INC $0000,X       ; Activate the record.
01:A223   8  16   STZ $0001,X       ; Select initialization.
01:A226   8  16   LDA $11
01:A228   8  16   STA $0011,X       ; Copy attributes.
01:A22B   8  16   LDA $3D
01:A22D   8  16   STA $000B,X       ; Write the current pattern before advancing.
01:A230   8  16   INC A
01:A231   8  16   AND #$07
01:A233   8  16   STA $3D           ; Save the increment modulo eight to the emitter.
01:A235   8  16   REP #$20
01:A237  16  16   LDA $05
01:A239  16  16   STA $0005,X       ; Copy integer X only.
01:A23C  16  16   LDA $08
01:A23E  16  16   STA $0008,X       ; Copy integer Y only.
01:A241  16  16   PLP               ; Restore status on both paths.
```

### 01:A242

Return to the arm timer path.

```asm
; Source    M   X   Instruction       Interpretation
01:A242   8   8   RTS               ; Caller uses byte widths.
```

### 80:F858

Charged emitter ID $14.

```asm
; Source    M   X   Instruction       Interpretation
80:F858   8   8   JSL $01B7B6       ; Call the charged emitter in bank $01.
80:F85C   8   8   RTS               ; Return to the weapon loop.
```

### 01:B7B6

Charged emitter main dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:B7B6   8   8   LDX $01
01:B7B8   8   8   JMP ($B7BB,X)     ; Use the even mode as the offset.
```

### 01:B7C7

Seed the charged orb and its independent cursor.

```asm
; Source    M   X   Instruction       Interpretation
01:B7C7   8   8   LDA #$02
01:B7C9   8   8   STA $01           ; Set mode 2.
01:B7CB   8   8   INC $0A55
01:B7CE   8   8   LDA #$FF
01:B7D0   8   8   STA $10
01:B7D2   8   8   STA $27
01:B7D4   8   8   STZ $18
01:B7D6   8   8   STZ $12
01:B7D8   8   8   STZ $30
01:B7DA   8   8   LDA $09E9
01:B7DD   8   8   AND #$70
01:B7DF   8   8   ORA #$06
01:B7E1   8   8   STA $11
01:B7E3   8   8   JSL $018C7C       ; Initialize the origin.
01:B7E7   8   8   STZ $1F
01:B7E9   8   8   LDA #$20
01:B7EB   8   8   STA $1E           ; Set the low acceleration byte to $20.
01:B7ED   8   8   STZ $3D           ; Start the pattern cursor at zero.
01:B7EF   8   8   REP #$20
01:B7F1  16   8   STZ $1A
01:B7F3  16   8   LDA #$0300
01:B7F6  16   8   STA $1C           ; Store the initial upward speed $0300.
01:B7F8  16   8   LDA #$BAC6
01:B7FB  16   8   STA $20           ; Set the charged emitter record word.
01:B7FD  16   8   LDA #$E2DC
01:B800  16   8   STA $31
01:B802  16   8   SEP #$20
01:B804   8   8   LDA #$0D
01:B806   8   8   STA $16
01:B808   8   8   LDA #$00
01:B80A   8   8   JSL $04B967       ; Select animation 0.
01:B80E   8   8   RTL
```

### 01:B80F

Select cast, rise or hover by secondary mode.

```asm
; Source    M   X   Instruction       Interpretation
01:B80F   8   8   LDX $02
01:B811   8   8   JMP ($B814,X)     ; Three two-byte entries.
```

### 01:B81A

Check the cast state before release.

```asm
; Source    M   X   Instruction       Interpretation
01:B81A   8   8   LDA $09DA
01:B81D   8   8   CMP #$70
01:B81F   8   8   BEQ $01:B828      ; Value $70 continues.
01:B821   8   8   LDA #$0A
01:B823   8   8   STA $01           ; Otherwise enter cleanup.
01:B825   8   8   STZ $02           ; Reset the substate.
01:B827   8   8   RTL
```

### 01:B828

Wait for the release flag.

```asm
; Source    M   X   Instruction       Interpretation
01:B828   8   8   LDA $09E7
01:B82B   8   8   BIT #$40
01:B82D   8   8   BEQ $01:B83B      ; With bit 6 clear remain in cast.
01:B82F   8   8   INC $02
01:B831   8   8   INC $02           ; Advance to rise.
01:B833   8   8   JSL $018C7C       ; Refresh the origin.
01:B837   8   8   LDA #$01
01:B839   8   8   STA $0E           ; Seed a nonzero submission flag.
01:B83B   8   8   RTL
```

### 01:B83C

Rise until the stored velocity reaches exactly zero.

```asm
; Source    M   X   Instruction       Interpretation
01:B83C   8   8   JSL $04B94A       ; Advance the script.
01:B840   8   8   JSL $02D7C2       ; Run the movement helper.
01:B844   8   8   LDA $1C
01:B846   8   8   ORA $1D
01:B848   8   8   BNE $01:B856      ; Either speed byte nonzero keeps rising.
01:B84A   8   8   INC $02
01:B84C   8   8   INC $02           ; Advance to hover.
01:B84E   8   8   STZ $37           ; Reset the hover timer.
01:B850   8   8   LDA #$01
01:B852   8   8   JSL $04B967       ; Select script 1.
01:B856   8   8   BRA $01:B86D      ; Do not increment the hover timer here.
```

### 01:B858

Test the charged timer after increment.

```asm
; Source    M   X   Instruction       Interpretation
01:B858   8   8   INC $37
01:B85A   8   8   LDA $37
01:B85C   8   8   CMP #$B4
01:B85E   8   8   BCC $01:B862      ; Only counts below 180 reach the firing check.
01:B860   8   8   BRA $01:B87C      ; Terminate at 180.
```

### 01:B862

Attempt a charged ray on counts 8 through 176 in steps of eight.

```asm
; Source    M   X   Instruction       Interpretation
01:B862   8   8   AND #$07
01:B864   8   8   BNE $01:B869      ; Skip allocation on other counts.
01:B866   8   8   JSR $B8E0         ; Request a charged ray.
01:B869   8   8   JSL $04B94A       ; Advance the script.
01:B86D   8   8   SEP #$20
01:B86F   8   8   LDA $0E
01:B871   8   8   BNE $01:B878      ; Submit only if the previous gate is nonzero.
01:B873   8   8   LDA #$0A
01:B875   8   8   STA $01           ; Otherwise request cleanup.
01:B877   8   8   RTL
```

### 01:B878

Resubmit the charged emitter.

```asm
; Source    M   X   Instruction       Interpretation
01:B878   8   8   JML $02D636       ; Refresh its visibility status.
```

### 01:B87C

Dispatch end effects for the charged emitter.

```asm
; Source    M   X   Instruction       Interpretation
01:B87C   8   8   SEP #$20
01:B87E   8   8   LDA #$0A
01:B880   8   8   STA $01           ; Request cleanup.
01:B882   8   8   JSR $B890         ; Invoke the burst helper.
01:B885   8   8   RTL
```

### 01:B886

Release the charged emitter.

```asm
; Source    M   X   Instruction       Interpretation
01:B886   8   8   DEC $0A0D
01:B889   8   8   DEC $0A55         ; Decrement its counter.
01:B88C   8   8   JML $02D933       ; Free the weapon record.
```

### 01:B8E0

Allocate a charged ray, advancing the pattern before storing it.

```asm
; Source    M   X   Instruction       Interpretation
01:B8E0   8   8   PHP
01:B8E1   8   8   SEP #$20
01:B8E3   8   8   REP #$10
01:B8E5   8  16   JSL $02D8C4       ; Search the weapon pool.
01:B8E9   8  16   BNE $01:B913      ; A missed interval leaves the cursor unchanged.
01:B8EB   8  16   LDA #$1C
01:B8ED   8  16   STA $000A,X       ; Set ID $1C.
01:B8F0   8  16   INC $0000,X       ; Activate.
01:B8F3   8  16   STZ $0001,X       ; Select initialization.
01:B8F6   8  16   LDA $11
01:B8F8   8  16   STA $0011,X       ; Copy attributes.
01:B8FB   8  16   LDA $3D
01:B8FD   8  16   INC A             ; Increment before use.
01:B8FE   8  16   AND #$0F
01:B900   8  16   STA $3D           ; Retain the low four bits in the emitter.
01:B902   8  16   ORA #$80
01:B904   8  16   STA $000B,X       ; Store the charged bit and pattern, initially $81.
01:B907   8  16   REP #$20
01:B909  16  16   LDA $05
01:B90B  16  16   STA $0005,X       ; Copy integer X.
01:B90E  16  16   LDA $08
01:B910  16  16   STA $0008,X       ; Copy integer Y.
01:B913  16  16   PLP               ; Restore the original status.
```

### 01:B914

Return to the hover path.

```asm
; Source    M   X   Instruction       Interpretation
01:B914   8   8   RTS               ; Caller has byte widths.
```

### 80:DB17

Ordinary small-effect directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A           ; Read the small-effect ID.
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; ID $0F selects $80:F545.
```

### 80:DB3E

Restricted small-effect directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DB3E   8   8   LDA $0A           ; Read the ID after the sign gate.
80:DB40   8   8   ASL A
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; The same ID selects the same word.
```

### 80:F5FA

Small effect $0F consumes the ray history.

```asm
; Source    M   X   Instruction       Interpretation
80:F5FA   8   8   JSL $018578       ; Call the reader with its own direct page.
80:F5FE   8   8   RTS               ; Return to either small-effect pass.
```

### 01:8578

Initialize a ray reader with a low-nibble selector.

```asm
; Source    M   X   Instruction       Interpretation
01:8578   8   8   LDX $01
01:857A   8   8   BNE $01:85B9      ; Subsequent calls jump straight to the sample lookup.
01:857C   8   8   LDA #$88
01:857E   8   8   STA $00
01:8580   8   8   INC $01           ; Set the initialized marker.
01:8582   8   8   INC $0A82         ; Increment the live count.
01:8585   8   8   LDA #$FF
01:8587   8   8   STA $10
01:8589   8   8   LDA #$02
01:858B   8   8   STA $12           ; Use priority offset 2.
01:858D   8   8   LDA $0B
01:858F   8   8   AND #$F0
01:8591   8   8   BNE $01:85A4      ; A set upper nibble selects a different group.
01:8593   8   8   STZ $18
01:8595   8   8   LDA #$0D
01:8597   8   8   STA $16
01:8599   8   8   LDA #$04
01:859B   8   8   CLC
01:859C   8   8   ADC $0B           ; Parameters zero and one select scripts 4 and 5.
01:859E   8   8   JSL $04B967       ; Initialize that selector.
01:85A2   8   8   BRA $01:85B7      ; Join the reader.
```

### 01:85A4

Alternate reader parameters select another group.

```asm
; Source    M   X   Instruction       Interpretation
01:85A4   8   8   LDA #$3A
01:85A6   8   8   STA $16           ; Group $3A is outside the two observed ray requests.
01:85A8   8   8   LDA $0B
01:85AA   8   8   AND #$0F
01:85AC   8   8   CLC
01:85AD   8   8   ADC #$03
01:85AF   8   8   JSL $04B967       ; Initialize with three plus the low nibble.
01:85B3   8   8   LDA #$F0
01:85B5   8   8   TRB $0B           ; Clear the upper nibble.
01:85B7   8   8   REP #$20
```

### 01:85B9

Read a lagged X word and retire only on $FFFF.

```asm
; Source    M   X   Instruction       Interpretation
01:85B9   8   8   REP #$30
01:85BB  16  16   LDA $0B
01:85BD  16  16   AND #$00FF        ; Discard the neighboring link byte.
01:85C0  16  16   ASL A
01:85C1  16  16   TAY               ; Double the selector for a word table.
01:85C2  16  16   LDX $0C           ; Use the parent link without an ID check.
01:85C4  16  16   LDA $003D,X       ; Read the parent's cursor word.
01:85C7  16  16   AND #$00FF
01:85CA  16  16   CLC
01:85CB  16  16   ADC $B7DA,Y       ; DB $06 supplies -8 or -12 from $B7DA for parameters 0 and 1.
01:85CE  16  16   AND #$007F        ; Wrap the offset in 128 bytes.
01:85D1  16  16   TAY
01:85D2  16  16   PEA $067F
01:85D5  16  16   PLB               ; Set DB to $7F.
01:85D6  16  16   LDA ($1A),Y       ; Read the lagged X through the copied base.
01:85D8  16  16   CMP #$FFFF
01:85DB  16  16   BNE $01:85E9      ; Values including initial $7F00 take the coordinate path.
01:85DD  16  16   PLB               ; Restore bank $06.
01:85DE  16  16   SEP #$20
01:85E0   8  16   DEC $0A82         ; Decrement the live count.
01:85E3   8  16   LDA #$FF
01:85E5   8  16   JML $02D928       ; Retire the reader without reading Y.
```

### 01:85E9

Copy a usable pair before submission.

```asm
; Source    M   X   Instruction       Interpretation
01:85E9  16  16   STA $05           ; Store lagged X.
01:85EB  16  16   INY
01:85EC  16  16   INY
01:85ED  16  16   LDA ($1A),Y       ; Read Y at the next word.
01:85EF  16  16   STA $08           ; Store lagged Y.
01:85F1  16  16   PLB               ; Restore data bank $06.
01:85F2  16  16   SEP #$30
01:85F4   8   8   JSL $04B94A       ; Advance animation.
01:85F8   8   8   JML $02D636       ; Check visibility separately from sentinel handling.
```

### 02:D928

Free a small effect.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear activity and mode.
02:D92C  16  16   STZ $02           ; Clear the next word.
02:D92E  16  16   STZ $0E           ; Clear both flag bytes.
02:D930  16  16   SEP #$20
02:D932   8  16   RTL
```

### 02:D636

Compare both integer coordinates with camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Compute X minus scroll.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject biased X at least 320. The ordinary range is [-32,288).
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Compute Y minus scroll.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept biased Y below 288, or [-32,256) before the bias.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; A miss stores zero in +$0E.
02:D65A   8   8   RTL
```

### 02:D65B

Set the in-range flag before queue selection.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Mark +$0E as $81 regardless of later list capacity.
02:D661   8   8   SEP #$30          ; Normalize the index width.
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; A nonnegative priority directly indexes the word table.
02:D667   8   8   LDX #$0A          ; Any negative value becomes offset $0A.
02:D669   8   8   JMP ($D66C,X)     ; Select the queue writer by byte displacement.
```

### 02:D67A

Priority offset $0A appends to the first 32-word list.

```asm
; Source    M   X   Instruction       Interpretation
02:D67A   8   8   LDA $00E8
02:D67D   8   8   CMP #$20
02:D67F   8   8   BCS $02:D68E      ; Capacity 32 skips insertion while retaining the in-range flag.
02:D681   8   8   ASL A
02:D682   8   8   TAX
02:D683   8   8   REP #$20
02:D685  16   8   TDC
02:D686  16   8   STA $0700,X       ; Store the slot address at twice the count.
02:D689  16   8   SEP #$20
02:D68B   8   8   INC $00E8         ; Increment this list's count.
```

### 02:D68E

Offset $0C and the first list's exit return immediately.

```asm
; Source    M   X   Instruction       Interpretation
02:D68E   8   8   RTL               ; No insertion is required to retain +$0E.
```

### 02:D68F

Priority offset $00 appends to the list at $0740.

```asm
; Source    M   X   Instruction       Interpretation
02:D68F   8   8   LDA $00E9
02:D692   8   8   CMP #$20
02:D694   8   8   BCS $02:D6A3      ; A full list returns without clearing +$0E.
02:D696   8   8   ASL A
02:D697   8   8   TAX
02:D698   8   8   REP #$20
02:D69A  16   8   TDC
02:D69B  16   8   STA $0740,X       ; Store the current D at list base plus twice its previous count.
02:D69E  16   8   SEP #$20
02:D6A0   8   8   INC $00E9         ; Increment this list's byte count.
02:D6A3   8   8   RTL
```

### 02:D6A4

Priority offset $02 appends to the list at $0780.

```asm
; Source    M   X   Instruction       Interpretation
02:D6A4   8   8   LDA $00EA
02:D6A7   8   8   CMP #$20
02:D6A9   8   8   BCS $02:D6B8      ; A full list returns without clearing +$0E.
02:D6AB   8   8   ASL A
02:D6AC   8   8   TAX
02:D6AD   8   8   REP #$20
02:D6AF  16   8   TDC
02:D6B0  16   8   STA $0780,X       ; Store the current D at list base plus twice its previous count.
02:D6B3  16   8   SEP #$20
02:D6B5   8   8   INC $00EA         ; Increment this list's byte count.
02:D6B8   8   8   RTL
```

### 02:D6B9

Priority offset $04 appends to the list at $07C0.

```asm
; Source    M   X   Instruction       Interpretation
02:D6B9   8   8   LDA $00EB
02:D6BC   8   8   CMP #$20
02:D6BE   8   8   BCS $02:D6CD      ; A full list returns without clearing +$0E.
02:D6C0   8   8   ASL A
02:D6C1   8   8   TAX
02:D6C2   8   8   REP #$20
02:D6C4  16   8   TDC
02:D6C5  16   8   STA $07C0,X       ; Store the current D at list base plus twice its previous count.
02:D6C8  16   8   SEP #$20
02:D6CA   8   8   INC $00EB         ; Increment this list's byte count.
02:D6CD   8   8   RTL
```

### 02:D6CE

Priority offset $06 appends to the list at $0800.

```asm
; Source    M   X   Instruction       Interpretation
02:D6CE   8   8   LDA $00EC
02:D6D1   8   8   CMP #$20
02:D6D3   8   8   BCS $02:D6E2      ; A full list returns without clearing +$0E.
02:D6D5   8   8   ASL A
02:D6D6   8   8   TAX
02:D6D7   8   8   REP #$20
02:D6D9  16   8   TDC
02:D6DA  16   8   STA $0800,X       ; Store the current D at list base plus twice its previous count.
02:D6DD  16   8   SEP #$20
02:D6DF   8   8   INC $00EC         ; Increment this list's byte count.
02:D6E2   8   8   RTL
```

### 02:D6E3

Priority offset $08 appends to the list at $0840.

```asm
; Source    M   X   Instruction       Interpretation
02:D6E3   8   8   LDA $00ED
02:D6E6   8   8   CMP #$20
02:D6E8   8   8   BCS $02:D6F7      ; A full list returns without clearing +$0E.
02:D6EA   8   8   ASL A
02:D6EB   8   8   TAX
02:D6EC   8   8   REP #$20
02:D6EE  16   8   TDC
02:D6EF  16   8   STA $0840,X       ; Store the current D at list base plus twice its previous count.
02:D6F2  16   8   SEP #$20
02:D6F4   8   8   INC $00ED         ; Increment this list's byte count.
02:D6F7   8   8   RTL
```

## Sources

- `XSharp/Engine/Entities/Weapons/X3RaySplasherWeapon.cs`
- `XSharp/Engine/Players/X3RayProgram.cs`
- `XSharp/Engine/Entities/Effects/X3RayTrail.cs`
- `XSharp/Engine/Entities/Weapons/X3WeaponArea.cs`

## Open questions

- No placement family is assigned to this directory. The player weapon pool and two successful allocator paths establish the local identity. Other tables can reuse $1C independently. No gameplay, asset or emulator tests were performed.
- The impact aliases have the same target. This review does not distinguish external collision writers choosing modes 4, 6 or 8. The normal emitter's early-exit test can shorten its firing window.
- The mask search has no explicit full guard. An initial $FF gives Y=8 and mask zero, computing $7F:BC00. Reachability and ownership of that address have not been established. The ordinary pool also needs a slot for an emitter.
- XSharp approximates the ring with recent samples and counts missing positions on leaving the weapon area. Its StepRay does not encode the final stationary sample or the extra cleanup dispatch as separate operations. The effect of engine scheduling on visible lifetime has not been tested.
- Integer-only creator stores leave the two fractional bytes untouched. Their incoming values and the dynamic caller's bank state were not measured. DB $06 for near reads follows the engine setup and the explicit restores in this controller.
