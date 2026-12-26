# X3 — Charged Acid Burst arcs, splashes and submerged countdown

X3 USA SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. With selection $02 and funded request four, the ordinary remap yields shot $10. This agrees with NativeWeaponIndex 16 and the two speeds in X3AcidBurstWeapon. The player pool has no direct stage placement family. A dry primary requests one independently scheduled low arc. Terrain contact five and raw material $0E both still request a splash before release. A wet launch enters the countdown on the initialization visit. State dispatch is byte-wide from the pool SEP. Words are selected by even offsets within the respective program banks.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player shot D | +$01 | 1 | Even main offset. $0A schedules release on a later service. | `01:946D`, `01:9480`, `01:95A4`, `01:946A` |
| Player shot D | +$02 | 1 | Active byte offset. The two substate tables interpret offset four differently. | `01:9548`, `01:94CF`, `01:952E`, `01:9604`, `01:91F1` |
| Player shot D | +$0B | 1 | Zero for high, $80 for low, $07/$0A/$0B for floor, upper and side splash. | `01:94A0`, `01:94F5`, `01:9532`, `01:963F` |
| Player shot D | +$0E | 1 | Camera status checked after submission. | `01:9464` |
| Player shot D | +$0F | 1 | Script flag sign and nonzero tests. | `01:9555`, `01:929E`, `01:92B6` |
| Player shot D | +$11 | 1 | Bit 6 mirrors horizontal motion and changes on wall contact. | `01:94BB`, `01:95D9`, `01:8CA7` |
| Player shot D | +$13 | 1 | Script ticks remaining. One with negative flags selects cleanup. | `01:92BA` |
| Player shot D | +$1A | 2 | Signed 8.8 X velocity. | `01:9503`, `01:951A`, `01:95CE`, `01:95E6` |
| Player shot D | +$1C | 2 | Signed upward 8.8 velocity. +$1D alone is limited after movement. | `01:9508`, `01:951F`, `01:9575`, `01:95B8`, `01:95C5` |
| Player shot D | +$1E | 2 | Unsigned vertical and horizontal decrements in that order. | `01:94E8`, `01:94EC` |
| Player shot D | +$20 | 2 | Bank $06 descriptor. Launch has hit radii 4, splash 8. Both terrain radii are 4 with inset 5. | `01:94F3`, `01:9541` |
| Player shot D | +$2B | 1 | Side bits 0 and 1 outrank support bit 2, then upper bit 3. | `01:9597`, `01:95A6`, `01:95AC` |
| Player shot D | +$31 | 2 | Layout base $05:DE72, constructed by separate stores. | `01:9495`, `01:9499` |
| Player shot D | +$37 | 1 | Splash marker and one-shot latch. | `01:94A9`, `01:9530`, `01:929A`, `01:92AD`, `01:95FC` |
| Player shot D | +$38 | 1 | Twenty-visit emission window. | `01:94D5`, `01:935D`, `01:9362` |
| Player shot D | +$39 | 1 | Five contacts or sixty countdown decrements. | `01:94BF`, `01:94D9`, `01:959E`, `01:926A`, `01:9273` |
| Player shot D | +$3A | 2 | Wall 0, upper 1, floor 2. Saved and temporarily scaled to an eight-byte row. | `01:95EC`, `01:9649`, `01:966D`, `01:9676`, `01:969A` |
| Player shot D | +$3C | 1 | Acquired bit mask, possibly zero. | `01:949E`, `01:961C` |
| Player shot D | +$3E | 1 | Impact script initialization marker. | `01:94AB`, `01:953A`, `01:960B`, `01:9611` |
| Shot D | +$04 | 6 | Two 16.8 positions in X then Y order. The child copies integer words only. | `02:D791`, `02:D7A7`, `01:964E`, `01:9653` |
| Shot D | +$0A | 1 | Player shot ID. Sibling inherits it. | `80:DBFF`, `01:9637`, `01:9639` |
| Shot D | +$22 | 4 | Ordinary pass integer X and Y snapshots. | `80:DBF3`, `80:DBF7` |
| Low WRAM | $0A0D | 1 | Player +$35. Launcher counts the primary, dry low arc and splash increment separately. All releases decrement. | `04:A474`, `01:9523`, `01:9529`, `01:9621` |
| Low WRAM | $0A55 | 1 | Player +$7D, incremented at initialization, decremented at release and checked by the builder. | `01:948A`, `01:9624`, `04:A4EA` |
| Low WRAM | $1F64 | 1 | Shared allocation bitmap. | `01:A338`, `01:A347`, `01:961E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Normal weapon call in bank $80. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Restricted call omits the prior position writes. |
| `80:F7C8` | `44 F8` | `80` | `80:F844` | `80:DC03` | Shot ID $10 doubled selects the little-endian word at $F7A8+$20. |
| `80:F845` | `6D 94 01` | encoded | `01:946D` | `80:F844` | Encoded 24-bit destination for the shot controller. |
| `01:9472` | `7E 94` | `01` | `01:947E` | `01:946F` | Initialize at even byte offset $00 in bank $01. |
| `01:9474` | `48 95` | `01` | `01:9548` | `01:946F` | Active at even byte offset $02 in bank $01. |
| `01:9476` | `FC 95` | `01` | `01:95FC` | `01:946F` | Impact route at even byte offset $04 in bank $01. |
| `01:9478` | `FC 95` | `01` | `01:95FC` | `01:946F` | Impact route at even byte offset $06 in bank $01. |
| `01:947A` | `FC 95` | `01` | `01:95FC` | `01:946F` | Impact route at even byte offset $08 in bank $01. |
| `01:947C` | `1C 96` | `01` | `01:961C` | `01:946F` | Release at even byte offset $0A in bank $01. |
| `01:954D` | `55 95` | `01` | `01:9555` | `01:954A` | Initial script test at even byte offset $00 in bank $01. |
| `01:954F` | `63 95` | `01` | `01:9563` | `01:954A` | Travel at even byte offset $02 in bank $01. |
| `01:9551` | `9A 92` | `01` | `01:929A` | `01:954A` | Splash at even byte offset $04 in bank $01. |
| `01:9553` | `6A 92` | `01` | `01:926A` | `01:954A` | Dissolve at even byte offset $06 in bank $01. |
| `01:91FA` | `6A 92` | `01` | `01:926A` | `01:91F3` | Offset four in this shared table selects the countdown even though offset four in the charged table selects splash processing. |
| `3F:800F` | `6B 83 3F` | encoded | `3F:836B` | `04:B97C` | Group five pointer at base plus fifteen bytes. The layout table uses another bank. |
| `01:94F1` | `75 B8` | `06` | `06:B875` | `01:94F0` | Launch descriptor, 16-bit immediate with assumed DBR $06. |
| `01:953F` | `89 B8` | `06` | `06:B889` | `01:953E` | Splash descriptor under the same data bank. |
| `01:967D` | `0D B9 06` | encoded | `06:B90D` | `01:967C` | Absolute long indexed base for effect X offsets. |
| `01:9684` | `C5 B8 06` | encoded | `06:B8C5` | `01:9683` | Absolute long indexed base for effect Y offsets. |
| `04:A543` | `8B B3` | `06` | `06:B38B` | `04:A542` | Indexed remap base under DBR $06. Each row has eleven byte entries. |
| `04:A44B` | `C4 D8 02` | encoded | `02:D8C4` | `04:A44A` | Allocate a primary shot. |
| `04:A451` | `CA A4` | `04` | `04:A4CA` | `04:A450` | Build the funded shot. |
| `04:A530` | `5A A5` | `04` | `04:A55A` | `04:A52F` | Debit and select remap row. |
| `01:949C` | `31 A3` | `01` | `01:A331` | `01:949B` | Acquire the bit mask. |
| `01:94AE` | `2F 8C` | `01` | `01:8C2F` | `01:94AD` | Position from player pose. |
| `01:94C6` | `16 DF 02` | encoded | `02:DF16` | `01:94C5` | Stage and water test. |
| `01:94E1` | `67 B9 04` | encoded | `04:B967` | `01:94E0` | Initialize the launch script. |
| `01:94E5` | `A2 BC 04` | encoded | `04:BCA2` | `01:94E4` | Apply pending layout. |
| `01:9500` | `A4 8C 01` | encoded | `01:8CA4` | `01:94FF` | Apply launch facing. |
| `01:950F` | `2B 96` | `01` | `01:962B` | `01:950E` | Try the second arc. |
| `01:9564` | `4A B9 04` | encoded | `04:B94A` | `01:9563` | Advance travel script. |
| `01:956C` | `F8 D6 02` | encoded | `02:D6F8` | `01:956B` | Integrate both axes. |
| `01:9581` | `4F BE 04` | encoded | `04:BE4F` | `01:9580` | Read sampled material. |
| `01:9589` | `40 93` | `01` | `01:9340` | `01:9588` | Water alignment. |
| `01:9594` | `F7 C0 04` | encoded | `04:C0F7` | `01:9593` | Resolve terrain. |
| `01:95F1` | `2B 96` | `01` | `01:962B` | `01:95F0` | Try a splash. |
| `01:9609` | `F1 91` | `01` | `01:91F1` | `01:9608` | Redirect marked impact. |
| `01:961A` | `AF 92` | `01` | `01:92AF` | `01:9619` | Common hit tail. |
| `01:9628` | `33 D9 02` | encoded | `02:D933` | `01:9627` | Long tail to clear the slot. |
| `01:962F` | `C4 D8 02` | encoded | `02:D8C4` | `01:962E` | Find a secondary weapon record. |
| `01:9276` | `5B 93` | `01` | `01:935B` | `01:9275` | Dissolve effects. |
| `01:936C` | `59 D8 02` | encoded | `02:D859` | `01:936B` | Find a bubble slot. |
| `01:92B0` | `5B 96` | `01` | `01:965B` | `01:92AF` | Periodic effects. |
| `01:968B` | `9E 96` | `01` | `01:969E` | `01:968A` | Attempt one effect. |
| `01:96A2` | `59 D8 02` | encoded | `02:D859` | `01:96A1` | Find an effect slot. |
| `01:9461` | `36 D6 02` | encoded | `02:D636` | `01:9460` | Check camera bounds. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:8036

Data bank setup

```asm
; Source    M   X   Instruction       Interpretation
80:8036   8   8   SEP #$30          ; The startup path installs DBR $06. Program bank $80 still owns its jump table.
80:8038   8   8   LDA #$06
80:803A   8   8   PHA
80:803B   8   8   PLB
```

### 80:DB9F

Ordinary player shot pass

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8
80:DBA4  16   8   TCD               ; D selects one of nine records. SEP makes the status test and the selector byte-wide.
80:DBA5  16   8   SEP #$30
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE
80:DBAB   8   8   JSR $DBEF         ; Invoke occupied records with position snapshots.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; Mode may change after one actor. Continue through the restricted test in that case.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040
80:DBB9  16   8   CMP #$1318        ; Advance $40 bytes with carry cleared. $1318 is exclusive.
80:DBBC  16   8   BCC $80:DBA4
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Restricted pass routing

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC
80:DBCD   8   8   BPL $80:DBD4      ; A positive occupied record only gets the visibility path. A negative status permits logic.
80:DBCF   8   8   JSR $DBF9         ; Enter beyond both position snapshots.
80:DBD2   8   8   BRA $80:DBDC
```

### 80:DBD4

Restricted visibility and per-record mode test

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Skip ordinary status records lacking bit 7 of +$0E.
80:DBD8   8   8   JSL $02D636
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Rejoin the ordinary loop when $1F25 clears.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6      ; Otherwise the next record still uses the restricted path.
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 80:DBEF

Normal position snapshot

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20          ; Copy both integer coordinates before invoking the controller.
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24
```

### 80:DBF9

Select by local shot ID

```asm
; Source    M   X   Instruction       Interpretation
80:DBF9  16   8   SEP #$20          ; The regular entry arrives M16, the restricted entry M8. Both leave this instruction M8.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear bit 7 only.
80:DBFF   8   8   LDA $0A           ; Read the shot ID as a byte.
80:DC01   8   8   ASL A
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; ID $10 gives byte index $20 in the table of words in bank $80.
```

### 80:F844

Charged Acid Burst bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F844   8   8   JSL $01946D       ; Long call changes the program bank to $01 while preserving D.
80:F848   8   8   RTS               ; The bridge returns to the near caller after the actor RTL.
```

### 01:946D

Main state dispatch

```asm
; Source    M   X   Instruction       Interpretation
01:946D   8   8   LDX $01           ; Read an even byte offset, already scaled.
01:946F   8   8   JMP ($9472,X)     ; Six observed words in bank $01 end just before the first handler. No range guard.
```

### 01:947E

Start every charged projectile or splash

```asm
; Source    M   X   Instruction       Interpretation
01:947E   8   8   LDA #$02
01:9480   8   8   STA $01           ; Select main state $02. This store does not reset substate +$02.
01:9482   8   8   STZ $18
01:9484   8   8   LDA #$FF
01:9486   8   8   STA $10
01:9488   8   8   STZ $30
01:948A   8   8   INC $0A55         ; Every initialized variant increments $0A55.
01:948D   8   8   STZ $12
01:948F   8   8   LDA #$05
01:9491   8   8   STA $16           ; Group 5 with layout word $DE72 built one byte at a time.
01:9493   8   8   LDA #$72
01:9495   8   8   STA $31
01:9497   8   8   LDA #$DE
01:9499   8   8   STA $32
01:949B   8   8   JSR $A331         ; Claim a bit and retain the returned mask until destruction.
01:949E   8   8   STA $3C
01:94A0   8   8   LDA $0B
01:94A2   8   8   AND #$7F
01:94A4   8   8   BEQ $01:94A9      ; Only $00 and $80 take the launch path. Other low-seven-bit values are splash script selectors.
01:94A6   8   8   JMP $9529
```

### 01:A331

Find the lowest clear bit

```asm
; Source    M   X   Instruction       Interpretation
01:A331   8   8   LDA #$01
01:A333   8   8   STA $0000         ; Start with mask one.
01:A336   8   8   LDY #$00
01:A338   8   8   LDA $1F64
01:A33B   8   8   LSR A
01:A33C   8   8   BCC $01:A344      ; The first zero shifted into carry ends the loop. Eight occupied bits shift the byte mask to zero.
01:A33E   8   8   ASL $0000
01:A341   8   8   INY
01:A342   8   8   BRA $01:A33B
```

### 01:A344

Publish mask

```asm
; Source    M   X   Instruction       Interpretation
01:A344   8   8   LDA $0000         ; TSB leaves the mask in A. The caller does not reject zero when $1F64 was full.
01:A347   8   8   TSB $1F64
01:A34A   8   8   RTS
```

### 01:94A9

Prepare either launch

```asm
; Source    M   X   Instruction       Interpretation
01:94A9   8   8   STZ $37
01:94AB   8   8   STZ $3E
01:94AD   8   8   JSR $8C2F         ; Compute position from the current player pose for both variants. The caller ignores carry.
01:94B0   8   8   STZ $3A
01:94B2   8   8   STZ $3B
01:94B4   8   8   LDA $09E9
01:94B7   8   8   AND #$70
01:94B9   8   8   ORA #$06
01:94BB   8   8   STA $11           ; Keep player attributes $70 and set $06.
01:94BD   8   8   LDA #$05
01:94BF   8   8   STA $39           ; Five terrain responses per projectile.
01:94C1   8   8   REP #$20
01:94C3  16   8   LDA $08
01:94C5  16   8   JSL $02DF16       ; Pass a 16-bit integer Y. The returned carry survives SEP.
01:94C9  16   8   SEP #$20
01:94CB   8   8   BCC $01:94DE      ; Clear takes motion setup, set falls into dissolution.
```

### 01:8C2F

Player firing offset selection

```asm
; Source    M   X   Instruction       Interpretation
01:8C2F   8   8   REP #$30
01:8C31  16  16   LDA $09EF
01:8C34  16  16   AND #$007F
01:8C37  16  16   TAX
01:8C38  16  16   LDA $399000,X     ; Low seven player pose bits index a bank $39 byte table. Mask the fetched word.
01:8C3C  16  16   AND #$00FF
01:8C3F  16  16   TAX
01:8C40  16  16   BNE $01:8C45
01:8C42  16  16   SEC               ; On zero offset leave existing coordinates untouched.
01:8C43  16  16   BRA $01:8C79
```

### 01:8C45

Compute launch coordinates

```asm
; Source    M   X   Instruction       Interpretation
01:8C45  16  16   LDA $399064,X     ; The selected byte offset addresses signed Y then X offsets.
01:8C49  16  16   AND #$00FF
01:8C4C  16  16   BIT #$0080
01:8C4F  16  16   BEQ $01:8C54
01:8C51  16  16   ORA #$FF00
01:8C54  16  16   CLC
01:8C55  16  16   ADC $09E0
01:8C58  16  16   STA $08           ; Only integer words are replaced.
01:8C5A  16  16   LDA $399065,X
01:8C5E  16  16   AND #$00FF
01:8C61  16  16   BIT #$0080
01:8C64  16  16   BEQ $01:8C69
01:8C66  16  16   ORA #$FF00
01:8C69  16  16   BIT $09E8         ; With M16, V reads bit 6 at $09E9. Negate the horizontal offset when set.
01:8C6C  16  16   BVC $01:8C72
01:8C6E  16  16   EOR #$FFFF
01:8C71  16  16   INC A
01:8C72  16  16   CLC
01:8C73  16  16   ADC $09DD
01:8C76  16  16   STA $05           ; Add to player X.
01:8C78  16  16   CLC
```

### 01:8C79

Return from pose lookup

```asm
; Source    M   X   Instruction       Interpretation
01:8C79  16  16   SEP #$30          ; Restore byte widths on either result.
01:8C7B   8   8   RTS
```

### 02:DF16

Stage-dependent Y threshold

```asm
; Source    M   X   Instruction       Interpretation
02:DF16  16   8   PHP
02:DF17  16   8   REP #$20
02:DF19  16   8   STA $0002         ; Save the candidate Y in absolute scratch, distinct from D+$02.
02:DF1C  16   8   LDA $1FAE
02:DF1F  16   8   AND #$00FF
02:DF22  16   8   CMP #$0004
02:DF25  16   8   BNE $02:DF2F      ; Stage $04 selects threshold $03C0.
02:DF27  16   8   LDA #$03C0
02:DF2A  16   8   STA $0000
02:DF2D  16   8   BRA $02:DF4E
```

### 02:DF2F

Stage $0B lower camera range

```asm
; Source    M   X   Instruction       Interpretation
02:DF2F  16   8   CMP #$000B        ; Below unsigned camera X $1000 use $0830.
02:DF32  16   8   BNE $02:DF4C
02:DF34  16   8   LDA $1E5D
02:DF37  16   8   CMP #$1000
02:DF3A  16   8   BCS $02:DF44
02:DF3C  16   8   LDA #$0830
02:DF3F  16   8   STA $0000
02:DF42  16   8   BRA $02:DF4E
```

### 02:DF44

Stage $0B upper camera range

```asm
; Source    M   X   Instruction       Interpretation
02:DF44  16   8   LDA #$0200        ; At and above $1000 use $0200.
02:DF47  16   8   STA $0000
02:DF4A  16   8   BRA $02:DF4E
```

### 02:DF4C

Other stages

```asm
; Source    M   X   Instruction       Interpretation
02:DF4C  16   8   BRA $02:DF61      ; Skip the threshold test and clear carry.
```

### 02:DF4E

Gate by water enable and position

```asm
; Source    M   X   Instruction       Interpretation
02:DF4E  16   8   LDA $1F53
02:DF51  16   8   BIT #$0001
02:DF54  16   8   BEQ $02:DF61      ; Require bit 0 at $1F53.
02:DF56  16   8   LDA $0002
02:DF59  16   8   CMP $0000
02:DF5C  16   8   BMI $02:DF61      ; Reject if bit 15 of Y minus threshold is set. Equality passes.
02:DF5E  16   8   PLP
```

### 02:DF5F

Wet launch

```asm
; Source    M   X   Instruction       Interpretation
02:DF5F  16   8   SEC               ; Signal success after restoring P.
02:DF60  16   8   RTL
```

### 02:DF61

Restore status on dry path

```asm
; Source    M   X   Instruction       Interpretation
02:DF61  16   8   PLP               ; Restore the input widths before clearing carry.
```

### 02:DF62

Dry launch

```asm
; Source    M   X   Instruction       Interpretation
02:DF62  16   8   CLC               ; Clear carry and return.
02:DF63  16   8   RTL
```

### 01:94CD

Submerged launch

```asm
; Source    M   X   Instruction       Interpretation
01:94CD   8   8   LDA #$06
01:94CF   8   8   STA $02           ; Enter substate six, increment +$30, seed two clocks.
01:94D1   8   8   INC $30
01:94D3   8   8   LDA #$14
01:94D5   8   8   STA $38
01:94D7   8   8   LDA #$3C
01:94D9   8   8   STA $39
01:94DB   8   8   JMP $9548         ; Dispatch immediately. The initialization visit is also the first countdown visit.
```

### 01:94DE

Dry launch configuration

```asm
; Source    M   X   Instruction       Interpretation
01:94DE   8   8   LDA #$0C
01:94E0   8   8   JSL $04B967       ; Initialize selector $0C, then call the layout service.
01:94E4   8   8   JSL $04BCA2
01:94E8   8   8   STZ $1F
01:94EA   8   8   LDA #$38
01:94EC   8   8   STA $1E           ; Subtract $38 from the upward velocity before each move. Horizontal decrement is zero.
01:94EE   8   8   REP #$20
01:94F0  16   8   LDA #$B875
01:94F3  16   8   STA $20           ; Set launch contact descriptor $06:B875.
01:94F5  16   8   LDA $0B
01:94F7  16   8   AND #$0080        ; The 16-bit read spans +$0B and +$0C but tests only bit 7 of +$0B.
01:94FA  16   8   BNE $01:9513      ; Set selects the lower arc without another pair request.
01:94FC  16   8   LDA #$FF40
01:94FF  16   8   JSL $018CA4       ; Apply facing to -$00C0. The vertical word starts at +$0500.
01:9503  16   8   STA $1A
01:9505  16   8   LDA #$0500
01:9508  16   8   STA $1C
```

### 01:950A

High arc partner request

```asm
; Source    M   X   Instruction       Interpretation
01:950A  16   8   SEP #$20
01:950C   8   8   LDY #$80          ; Request subtype $80 in the same pool.
01:950E   8   8   JSR $962B         ; Failure still takes the regular visibility exit.
01:9511   8   8   BRA $01:9526
```

### 01:9513

Low arc setup

```asm
; Source    M   X   Instruction       Interpretation
01:9513  16   8   LDA #$FE00
01:9516  16   8   JSL $018CA4       ; Apply facing to -$0200 and use +$0300 upward.
01:951A  16   8   STA $1A
01:951C  16   8   LDA #$0300
01:951F  16   8   STA $1C
01:9521  16   8   SEP #$20
01:9523   8   8   INC $0A0D         ; Account for this dry secondary record separately from the initial player allocation.
```

### 01:9526

Launch visibility exit

```asm
; Source    M   X   Instruction       Interpretation
01:9526   8   8   JMP $9460         ; No dry travel integration on this initialization visit.
```

### 01:8CA4

Facing correction

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4  16   8   PHP
01:8CA5  16   8   REP #$20
01:8CA7  16   8   BIT $10           ; M16 BIT reads bit 6 of +$11 into V.
01:8CA9  16   8   BVC $01:8CB1      ; Clear keeps the negative X seed. Set negates it.
01:8CAB  16   8   EOR #$FFFF
01:8CAE  16   8   INC A
01:8CAF  16   8   PLP
```

### 01:8CB0

Return negated X

```asm
; Source    M   X   Instruction       Interpretation
01:8CB0  16   8   RTL               ; Restore caller status and return the word.
```

### 01:8CB1

No negation

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16   8   PLP               ; Restore caller status on V clear.
```

### 01:8CB2

Return original X

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2  16   8   RTL               ; Return without changing the accumulator.
```

### 01:9529

Splash initialization

```asm
; Source    M   X   Instruction       Interpretation
01:9529   8   8   INC $0A0D         ; Charge a player count for this secondary record.
01:952C   8   8   LDA #$04
01:952E   8   8   STA $02           ; Use substate four.
01:9530   8   8   INC $37           ; Increment the existing marker. Neither marker is cleared here.
01:9532   8   8   LDA $0B
01:9534   8   8   AND #$7F
01:9536   8   8   JSL $04B967       ; Select a script by the low seven subtype bits.
01:953A   8   8   INC $3E           ; Increment the impact marker, then install $06:B889.
01:953C   8   8   REP #$20
01:953E  16   8   LDA #$B889
01:9541  16   8   STA $20
01:9543  16   8   SEP #$20
01:9545   8   8   JMP $9460
```

### 01:9548

Active shot dispatch

```asm
; Source    M   X   Instruction       Interpretation
01:9548   8   8   LDX $02           ; Four program-bank words indexed by unscaled byte +$02, with no bound check.
01:954A   8   8   JMP ($954D,X)
```

### 01:9555

First script transition

```asm
; Source    M   X   Instruction       Interpretation
01:9555   8   8   LDA $0F
01:9557   8   8   BPL $01:9563      ; Test sign before stepping. While clear keep substate zero and proceed directly to travel.
01:9559   8   8   INC $02           ; Two increments select substate two.
01:955B   8   8   INC $02
01:955D   8   8   LDA #$00
01:955F   8   8   JSL $04B967       ; Initialize selector zero and still advance it on this visit.
```

### 01:9563

Travel and material override

```asm
; Source    M   X   Instruction       Interpretation
01:9563   8   8   JSL $04B94A
01:9567   8   8   JSL $04BCA2       ; Run layout update after the script tick.
01:956B   8   8   JSL $02D6F8       ; Subtract both unsigned decrement bytes and integrate using the new words.
01:956F   8   8   LDA #$FB
01:9571   8   8   CMP $1D
01:9573   8   8   BMI $01:9577      ; Skip the store when bit 7 of ($FB minus +$1D) is set. This is BMI without overflow correction.
01:9575   8   8   STA $1D           ; Clamp only the high byte after displacement. The fractional velocity survives.
01:9577   8   8   LDA $0B
01:9579   8   8   AND #$01
01:957B   8   8   BIT $09CC
01:957E   8   8   BNE $01:9593      ; Skip the raw map sample only when subtype and frame byte are both odd. Neither launch subtype is odd.
01:9580   8   8   JSL $04BE4F
01:9584   8   8   CMP #$0E
01:9586   8   8   BNE $01:9593      ; Only raw $0E bypasses the contact mask.
01:9588   8   8   JSR $9340         ; Grid alignment returns M16.
```

### 01:9340

Snap integer Y at the material boundary

```asm
; Source    M   X   Instruction       Interpretation
01:9340   8   8   REP #$20
01:9342  16   8   LDA $B887         ; DBR $06 gives offset low byte $00 at $B887.
01:9345  16   8   AND #$00FF
01:9348  16   8   STA $0000
01:934B  16   8   LDA $08
01:934D  16   8   CLC
01:934E  16   8   ADC $0000
01:9351  16   8   AND #$FFF0        ; Align Y plus the offset down to a multiple of 16, then subtract the offset. Preserve the fractional byte.
01:9354  16   8   SEC
01:9355  16   8   SBC $0000
01:9358  16   8   STA $08
01:935A  16   8   RTS
```

### 01:958B

Water-surface termination

```asm
; Source    M   X   Instruction       Interpretation
01:958B  16   8   SEP #$20          ; Set state $0A and enter the floor response directly. The ordinary bounce decrement is bypassed.
01:958D   8   8   LDA #$0A
01:958F   8   8   STA $01
01:9591   8   8   BRA $01:95BC
```

### 01:9593

Test combined contacts

```asm
; Source    M   X   Instruction       Interpretation
01:9593   8   8   JSL $04C0F7       ; With a nonzero descriptor the service clears and recomputes +$2B.
01:9597   8   8   LDA $2B
01:9599   8   8   BNE $01:959E
01:959B   8   8   JMP $9460         ; Zero contacts leave the remaining bounces intact.
```

### 01:959E

Terrain priority and upper rebound

```asm
; Source    M   X   Instruction       Interpretation
01:959E   8   8   DEC $39           ; One decrement for any nonzero mask, even at a corner.
01:95A0   8   8   BNE $01:95A6
01:95A2   8   8   LDX #$0A
01:95A4   8   8   STX $01           ; The fifth hit selects release without skipping the response or splash request.
01:95A6   8   8   LSR A
01:95A7   8   8   BCS $01:95D2      ; Bit zero has side priority.
01:95A9   8   8   LSR A
01:95AA   8   8   BCS $01:95D2      ; Bit one also selects the wall.
01:95AC   8   8   LSR A
01:95AD   8   8   BCS $01:95BC      ; Bit two selects the floor. Other nonzero masks use upper contact.
01:95AF   8   8   LDX #$01
01:95B1   8   8   LDY #$0A
01:95B3   8   8   REP #$20
01:95B5  16   8   LDA #$FB00        ; Upper hit sends the shot down, surface $01 and script $0A.
01:95B8  16   8   STA $1C
01:95BA  16   8   BRA $01:95C7
```

### 01:95BC

Lower rebound

```asm
; Source    M   X   Instruction       Interpretation
01:95BC   8   8   LDX #$02          ; Floor or water gives surface $02, script $07 and upward velocity $0500.
01:95BE   8   8   LDY #$07
01:95C0   8   8   REP #$20
01:95C2  16   8   LDA #$0500
01:95C5  16   8   STA $1C
```

### 01:95C7

Vertical-contact X reset

```asm
; Source    M   X   Instruction       Interpretation
01:95C7  16   8   LDA #$FF00        ; Replace X velocity by the facing-adjusted $FF00 on both vertical responses.
01:95CA  16   8   JSL $018CA4
01:95CE  16   8   STA $1A
01:95D0  16   8   BRA $01:95EA
```

### 01:95D2

Wall rebound

```asm
; Source    M   X   Instruction       Interpretation
01:95D2   8   8   LDY #$0B          ; Use script $0B.
01:95D4   8   8   TAX
01:95D5   8   8   LDA $11
01:95D7   8   8   EOR #$40          ; Toggle facing bit 6.
01:95D9   8   8   STA $11
01:95DB   8   8   TXA
01:95DC   8   8   LDX #$00          ; Select surface zero.
01:95DE   8   8   REP #$20
01:95E0  16   8   LDA $1A
01:95E2  16   8   EOR #$FFFF        ; Negate the complete X velocity and keep Y.
01:95E5  16   8   INC A
01:95E6  16   8   STA $1A
01:95E8  16   8   BRA $01:95EA
```

### 01:95EA

Request a splash regardless of remaining bounces

```asm
; Source    M   X   Instruction       Interpretation
01:95EA  16   8   SEP #$20
01:95EC   8   8   STX $3A           ; Publish surface as a zero-extended word.
01:95EE   8   8   STZ $3B
01:95F0   8   8   JSR $962B         ; Attempt an independent shot record.
01:95F3   8   8   LDA #$42
01:95F5   8   8   JSL $01802B       ; Issue control request $42 even if allocation failed.
01:95F9   8   8   JMP $9460         ; Finish through the shared visibility test.
```

### 01:95FC

Main states four, six and eight with a splash marker

```asm
; Source    M   X   Instruction       Interpretation
01:95FC   8   8   LDA $37
01:95FE   8   8   BEQ $01:960B      ; A zero marker takes the alternate path below.
01:9600   8   8   LDA #$02
01:9602   8   8   STA $01
01:9604   8   8   LDA #$04          ; Restore main two and substate four for an existing splash.
01:9606   8   8   STA $02
01:9608   8   8   JMP $91F1         ; Use the other substate table at $91F6, not the charged table.
```

### 01:91F1

Shared substate entry

```asm
; Source    M   X   Instruction       Interpretation
01:91F1   8   8   LDX $02           ; The forced byte offset four reaches $926A through $91FA.
01:91F3   8   8   JMP ($91F6,X)
```

### 01:960B

Main states four, six and eight without a splash marker

```asm
; Source    M   X   Instruction       Interpretation
01:960B   8   8   LDA $3E
01:960D   8   8   BNE $01:9619      ; Reuse the current script if +$3E is already nonzero.
01:960F   8   8   LDA #$01
01:9611   8   8   STA $3E
01:9613   8   8   LDA #$06
01:9615   8   8   JSL $04B967       ; Mark and start selector six only once.
01:9619   8   8   JMP $92AF         ; Skip the selector-dependent droplet test.
```

### 01:961C

Release on main state $0A

```asm
; Source    M   X   Instruction       Interpretation
01:961C   8   8   LDA $3C
01:961E   8   8   TRB $1F64         ; Clear the retained bit in the global mask.
01:9621   8   8   DEC $0A0D         ; Both global bytes decrement without a zero guard.
01:9624   8   8   DEC $0A55
01:9627   8   8   JML $02D933       ; Tail-call the common weapon clear routine.
```

### 02:D933

Partial record clear

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20          ; Zero four words. This does not clear +$30 through +$3F or even the position fractions.
02:D935  16   8   STZ $00
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E
02:D93B  16   8   STZ $2C
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 01:962B

Allocate a sibling or splash

```asm
; Source    M   X   Instruction       Interpretation
01:962B   8   8   STY $0000         ; Save byte Y to absolute scratch before the search changes index widths.
01:962E   8   8   JSL $02D8C4
01:9632   8   8   BNE $01:9658      ; On failure jump to width normalization, without a count increment or retry.
```

### 01:9634

Initialize the allocated record

```asm
; Source    M   X   Instruction       Interpretation
01:9634   8  16   INC $0000,X       ; The successful free test covered both leading bytes. Increment the status byte only.
01:9637   8  16   LDA $0A
01:9639   8  16   STA $000A,X       ; Inherit the local ID $10 and store the requested subtype and attributes.
01:963C   8  16   LDA $0000
01:963F   8  16   STA $000B,X
01:9642   8  16   LDA $11
01:9644   8  16   STA $0011,X
01:9647   8  16   REP #$20
01:9649  16  16   LDA $3A
01:964B  16  16   STA $003A,X       ; Copy surface and both integer positions. No parent pointer, velocity or position fraction is copied here.
01:964E  16  16   LDA $05
01:9650  16  16   STA $0005,X
01:9653  16  16   LDA $08
01:9655  16  16   STA $0008,X
```

### 01:9658

Leave the child allocator

```asm
; Source    M   X   Instruction       Interpretation
01:9658  16  16   SEP #$30          ; Success arrives with M16, failure M8. Restore both registers to byte width.
01:965A   8   8   RTS
```

### 02:D8C4

Free player shot search

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30
02:D8C6  16  16   LDX #$10D8
02:D8C9  16  16   LDA $0000,X       ; Require the whole leading word to be zero.
02:D8CC  16  16   BEQ $02:D8C1
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Nine $40-byte slots, end exclusive.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Exhaustion returns one with Z clear.
02:D8DD   8  16   RTL
```

### 02:D8C1

Common slot-found return

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Keep 16-bit X, select M8 and set Z.
02:D8C3   8  16   RTL
```

### 01:926A

Countdown expiry

```asm
; Source    M   X   Instruction       Interpretation
01:926A   8   8   LDA $39           ; Test before decrement. From seed 60, visits 1 through 60 decrement and visit 61 writes state $0A.
01:926C   8   8   BNE $01:9273
01:926E   8   8   LDA #$0A
01:9270   8   8   STA $01
01:9272   8   8   RTL               ; Release is deferred to the next eligible dispatch.
```

### 01:9273

Countdown body

```asm
; Source    M   X   Instruction       Interpretation
01:9273   8   8   DEC $39           ; The initialization visit immediately changes the two clocks from 60 and 20 to 59 and 19. No visibility tail here.
01:9275   8   8   JSR $935B
01:9278   8   8   RTL
```

### 01:935B

Dissolve effect attempts

```asm
; Source    M   X   Instruction       Interpretation
01:935B   8   8   REP #$10
01:935D   8  16   LDA $38
01:935F   8  16   BEQ $01:93A9      ; Stop emitting once the shorter clock is zero.
01:9361   8  16   DEC A
01:9362   8  16   STA $38
01:9364   8  16   AND #$03          ; Use the decremented byte. Trigger at 16, 12, 8, 4 and 0 on visits 4, 8, 12, 16 and 20.
01:9366   8  16   BNE $01:93A9
01:9368   8  16   LDY #$0003        ; Up to three per qualifying visit.
01:936B   8  16   JSL $02D859
01:936F   8  16   BNE $01:93A9      ; Failure stops this burst, leaving existing children intact.
01:9371   8  16   INC $0000,X
01:9374   8  16   LDA #$0C
01:9376   8  16   STA $000A,X
01:9379   8  16   LDA #$22
01:937B   8  16   STA $000B,X       ; Effect ID $0C, subtype $22.
01:937E   8  16   LDA $11
01:9380   8  16   AND #$0E
01:9382   8  16   STA $0011,X
01:9385   8  16   REP #$21
01:9387  16  16   JSL $04BE35       ; Take low four random bits and subtract eight after adding integer X.
01:938B  16  16   AND #$000F
01:938E  16  16   ADC $05
01:9390  16  16   SEC
01:9391  16  16   SBC #$0008
01:9394  16  16   STA $0005,X
01:9397  16  16   JSL $04BE35       ; Use a separate low three bits for the nonnegative Y offset.
01:939B  16  16   AND #$0007
01:939E  16  16   CLC
01:939F  16  16   ADC $08
01:93A1  16  16   STA $0008,X
01:93A4  16  16   SEP #$20
01:93A6   8  16   DEY
01:93A7   8  16   BNE $01:936B      ; Only a successful spawn continues the loop.
```

### 01:93A9

Return to countdown

```asm
; Source    M   X   Instruction       Interpretation
01:93A9   8  16   SEP #$30          ; Always restore byte indices.
01:93AB   8   8   RTS
```

### 01:929A

Splash marker and droplet gate

```asm
; Source    M   X   Instruction       Interpretation
01:929A   8   8   LDA $37
01:929C   8   8   BMI $01:92AF      ; Negative marker bypasses the once-only path.
01:929E   8   8   LDA $0F
01:92A0   8   8   BEQ $01:92AF
01:92A2   8   8   BMI $01:92AF      ; Only nonzero nonnegative script flags qualify.
01:92A4   8   8   LDA $0B
01:92A6   8   8   BNE $01:92AB      ; Every splash subtype requested by this charged controller is nonzero, bypassing the separate type $18 producer.
01:92A8   8   8   JSR $92D3
01:92AB   8   8   LDA #$FF
01:92AD   8   8   STA $37           ; Latch $FF even when the subtype blocked the call.
```

### 01:92AF

Advance impact or splash

```asm
; Source    M   X   Instruction       Interpretation
01:92AF   8   8   JSR $965B         ; Try effects before advancing the script.
01:92B2   8   8   JSL $04B94A
01:92B6   8   8   LDA $0F
01:92B8   8   8   BPL $01:92C4      ; Require bit 7 in the new flags.
01:92BA   8   8   LDA $13
01:92BC   8   8   CMP #$01          ; Only remaining duration one also qualifies.
01:92BE   8   8   BNE $01:92C4
01:92C0   8   8   LDA #$0A
01:92C2   8   8   STA $01           ; Select release for the next dispatch.
01:92C4   8   8   JMP $9460
```

### 01:965B

Timed splash effects

```asm
; Source    M   X   Instruction       Interpretation
01:965B   8   8   PHP
01:965C   8   8   SEP #$20
01:965E   8   8   REP #$10
01:9660   8  16   LDA $09CC
01:9663   8  16   AND #$0F
01:9665   8  16   BNE $01:969C      ; Emit only when the low nibble of $09CC is zero.
01:9667   8  16   LDA #$03
01:9669   8  16   STA $3D           ; Three attempts.
01:966B   8  16   REP #$20
01:966D  16  16   LDA $3A
01:966F  16  16   PHA               ; Save the surface word. Multiply its low byte by eight for the row offset.
01:9670  16  16   AND #$00FF
01:9673  16  16   ASL A
01:9674  16  16   ASL A
01:9675  16  16   ASL A
01:9676  16  16   STA $3A
01:9678  16  16   REP #$20
01:967A  16  16   LDX $3A
01:967C  16  16   LDA $06B90D,X     ; X displacement table. Only three of four words in each row are used.
01:9680  16  16   STA $0000
01:9683  16  16   LDA $06B8C5,X     ; Y displacement table has matching row stride.
01:9687  16  16   STA $0002
01:968A  16  16   JSR $969E         ; One failed allocation still returns to the caller loop.
01:968D  16  16   INC $3A
01:968F  16  16   INC $3A
01:9691  16  16   SEP #$20
01:9693   8  16   DEC $3D
01:9695   8  16   BNE $01:9678      ; Advance by two bytes per attempt. Restore the original surface after all three.
01:9697   8  16   REP #$20
01:9699  16  16   PLA
01:969A  16  16   STA $3A
01:969C  16  16   PLP
```

### 01:969D

Return from effect loop

```asm
; Source    M   X   Instruction       Interpretation
01:969D   8   8   RTS               ; Restored P gives M8 and X8.
```

### 01:969E

One secondary effect attempt

```asm
; Source    M   X   Instruction       Interpretation
01:969E  16  16   PHP
01:969F  16  16   SEP #$20
01:96A1   8  16   JSL $02D859
01:96A5   8  16   BNE $01:96E8      ; Skip just this attempt when no effect slot remains.
01:96A7   8  16   INC $0000,X
01:96AA   8  16   LDA #$10
01:96AC   8  16   STA $000A,X       ; This is ID $10 in the separate $1818 pool. It cannot recursively dispatch the shot.
01:96AF   8  16   LDA #$0D
01:96B1   8  16   STA $000B,X
01:96B4   8  16   LDA #$10
01:96B6   8  16   STA $0002,X       ; Subtype $0D and byte +$02 set to $10.
01:96B9   8  16   LDA $11
01:96BB   8  16   AND #$70
01:96BD   8  16   STA $0011,X
01:96C0   8  16   STZ $0018,X
01:96C3   8  16   REP #$20
01:96C5  16  16   LDA $0000
01:96C8  16  16   CLC
01:96C9  16  16   ADC $05
01:96CB  16  16   STA $0005,X       ; Place by signed 16-bit displacements.
01:96CE  16  16   LDA $0002
01:96D1  16  16   CLC
01:96D2  16  16   ADC $08
01:96D4  16  16   STA $0008,X
01:96D7  16  16   STZ $001A,X       ; Zero horizontal velocity.
01:96DA  16  16   JSL $04BE35
01:96DE  16  16   AND #$00FF
01:96E1  16  16   CLC
01:96E2  16  16   ADC #$0100        ; Set vertical velocity to $0100 through $01FF.
01:96E5  16  16   STA $001C,X
01:96E8  16  16   PLP
```

### 01:96E9

Return to the effect loop

```asm
; Source    M   X   Instruction       Interpretation
01:96E9  16  16   RTS               ; Restore M16 and X16 on both outcomes.
```

### 02:D859

Free effect search

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30          ; Check a leading zero word at stride $20 from $1818 up to but excluding $1D18. Return via $D8C1 on success.
02:D85B  16  16   LDX #$1818
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01
02:D872   8  16   RTL
```

### 01:9460

Shared visibility exit

```asm
; Source    M   X   Instruction       Interpretation
01:9460   8   8   JSL $02D636       ; Check the camera range and submit retained shots.
01:9464   8   8   LDA $0E
01:9466   8   8   BNE $01:946C      ; Keep the current state when +$0E is nonzero.
01:9468   8   8   LDA #$0A
01:946A   8   8   STA $01           ; A rejection schedules state $0A, without releasing this visit.
01:946C   8   8   RTL
```

### 02:D636

Camera rejection

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Require unsigned X minus camera X plus 32 below 320.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Require unsigned Y minus camera Y plus 32 below 288.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear the entire byte on either rejection.
02:D65A   8   8   RTL
```

### 02:D65B

Accepted position

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20          ; Write $81 before choosing a submission routine by +$12.
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)
```

### 02:D6F8

Velocity update

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF
02:D701  16   8   SBC $1C           ; Negating the difference gives old Y velocity minus unsigned +$1E.
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF
02:D70F  16   8   SBC $1A           ; Apply the equivalent subtraction for X.
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A
02:D717  16   8   BRA $02:D78F      ; Integrate before the caller clamps the high vertical byte.
```

### 02:D78F

Fixed-point integration

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add signed X speed into the low word of a three-byte position and propagate carry with sign extension.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract upward speed from the three-byte Y position.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Include the low-word borrow.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP
```

### 02:D7C1

Return to flight

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; P restores byte mode at the charged call site.
```

### 04:A412

Player launcher prerequisites

```asm
; Source    M   X   Instruction       Interpretation
04:A412   8   8   LDA $35
04:A414   8   8   CMP $67
04:A416   8   8   BCS $04:A402      ; Compare current count with the previous limit before refreshing it.
04:A418   8   8   LDA $33
04:A41A   8   8   LSR A
04:A41B   8   8   TAX
04:A41C   8   8   LDA $B380,X
04:A41F   8   8   STA $67
04:A421   8   8   LDA $1F1E
04:A424   8   8   BNE $04:A402      ; Reject a pending selection.
04:A426   8   8   LDA $33
04:A428   8   8   BEQ $04:A43B
04:A42A   8   8   CMP #$12
04:A42C   8   8   BEQ $04:A43B
04:A42E   8   8   LDA $A5
04:A430   8   8   BIT #$04
04:A432   8   8   BNE $04:A402      ; The $02 selection must pass this lock and the +$7D test.
04:A434   8   8   LDA $7D
04:A436   8   8   BEQ $04:A43B
04:A438   8   8   JMP $A4C5
```

### 04:A44A

Ordinary allocation attempt

```asm
; Source    M   X   Instruction       Interpretation
04:A44A   8   8   JSL $02D8C4       ; The ordinary path calls the same shot search as the paired launch.
04:A44E   8   8   BNE $04:A4C5      ; Failure exits before the builder. The search returns 16-bit X.
```

### 04:A450

Try the builder

```asm
; Source    M   X   Instruction       Interpretation
04:A450   8  16   JSR $A4CA
04:A453   8  16   BEQ $04:A4C5      ; Zero takes the common abort.
04:A455   8  16   INC A
04:A456   8  16   STA $1F1E         ; Retain the incremented builder result.
```

### 04:A470

Activate after the late lock

```asm
; Source    M   X   Instruction       Interpretation
04:A470   8  16   LDA $3D
04:A472   8  16   BNE $04:A4C5      ; Nonzero +$3D can still prevent activation.
04:A474   8  16   INC $35           ; Increment the player count and slot status separately.
04:A476   8  16   INC $0000,X
04:A479   8  16   STZ $0018,X
04:A47C   8  16   LDA $59
04:A47E   8  16   BEQ $04:A485
04:A480   8  16   LDA $A9
04:A482   8  16   STA $0018,X
04:A485   8  16   LDY #$0000
04:A488   8  16   LDA $33
04:A48A   8  16   BNE $04:A48E      ; Nonzero selection skips LDY +$B6 and leaves Y at zero.
04:A48C   8  16   LDY $B6
04:A48E   8  16   TYA
04:A48F   8  16   STA $000B,X       ; A charged Acid Burst therefore starts with subtype zero.
```

### 04:A4CA

Charged builder gate

```asm
; Source    M   X   Instruction       Interpretation
04:A4CA   8  16   LDA $59
04:A4CC   8  16   BEQ $04:A4F7
04:A4CE   8  16   CMP #$01
04:A4D0   8  16   BEQ $04:A4F7
04:A4D2   8  16   LDA $33
04:A4D4   8  16   BEQ $04:A4F7
04:A4D6   8  16   CMP #$04          ; For selection $02, request four falls through all exceptional comparisons.
04:A4D8   8  16   BEQ $04:A4F0
04:A4DA   8  16   CMP #$10
04:A4DC   8  16   BEQ $04:A4F0
04:A4DE   8  16   CMP #$06
04:A4E0   8  16   BEQ $04:A4F3
04:A4E2   8  16   CMP #$12
04:A4E4   8  16   BEQ $04:A4F3
04:A4E6   8  16   LDA $35
04:A4E8   8  16   BNE $04:A4F0      ; Reject if there is an existing shot.
04:A4EA   8  16   LDA $7D
04:A4EC   8  16   ORA $AA
04:A4EE   8  16   BEQ $04:A4F7      ; Require both lock bytes clear for this path.
04:A4F0   8  16   LDA #$00
04:A4F2   8  16   RTS
```

### 04:A4F3

Form the player shot ID

```asm
; Source    M   X   Instruction       Interpretation
04:A4F3   8  16   LDA $3C
04:A4F5   8  16   BNE $04:A4F0
04:A4F7   8  16   TXY               ; Preserve the destination in Y.
04:A4F8   8  16   LDA $B6
04:A4FA   8  16   ASL A
04:A4FB   8  16   ASL A
04:A4FC   8  16   STA $0006
04:A4FF   8  16   LDA $59
04:A501   8  16   LSR A
04:A502   8  16   CLC
04:A503   8  16   ADC $0006
04:A506   8  16   TAX
04:A507   8  16   LDA $B336,X
04:A50A   8  16   STA $000A,Y       ; Store the initial candidate before a possible special remap.
04:A50D   8  16   BNE $04:A51C
04:A50F   8  16   LDA $55
04:A511   8  16   BEQ $04:A51C
04:A513   8  16   LDA $63
04:A515   8  16   BNE $04:A51C
04:A517   8  16   LDA #$06
04:A519   8  16   STA $000A,Y
04:A51C   8  16   LDA #$00
04:A51E   8  16   STA $0012,Y
04:A521   8  16   LDA $33
04:A523   8  16   BEQ $04:A54A
04:A525   8  16   SEP #$20
04:A527   8  16   LDA $AC
04:A529   8  16   BIT #$08
04:A52B   8  16   BNE $04:A534      ; Bit 3 of +$AC bypasses the debit helper. The charged mapping here assumes the ordinary path.
04:A52D   8  16   LDA $59
04:A52F   8  16   JSR $A55A         ; Request four sets scratch to $000B on the funded path.
04:A532   8  16   BCS $04:A553
04:A534   8  16   LDA $33
04:A536   8  16   CMP #$12
04:A538   8  16   BEQ $04:A54A
04:A53A   8  16   LDA $33
04:A53C   8  16   LSR A
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004         ; Add $0B to selection $02 divided by two, giving $0C.
04:A541   8  16   TAX
04:A542   8  16   LDA $B38B,X       ; With DBR $06 and zero high index byte, read $06:B397 = $10.
04:A545   8  16   BMI $04:A553
04:A547   8  16   STA $000A,Y       ; Store the weapon ID in the chosen record.
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y
04:A54F   8  16   LDA $000A,Y
04:A552   8  16   TYX               ; This transfer sets the return flags from the slot address.
04:A553   8  16   SEP #$20
04:A555   8  16   RTS
```

### 04:A55A

Choose the second remap row

```asm
; Source    M   X   Instruction       Interpretation
04:A55A   8  16   PHY
04:A55B   8  16   PHP
04:A55C   8  16   REP #$20
04:A55E  16  16   SEP #$10
04:A560  16   8   AND #$00FF
04:A563  16   8   STA $0006
04:A566  16   8   LDX $0A0B         ; Player selection at $0A0B is the same byte as player D+$33.
04:A569  16   8   BEQ $04:A5D0
04:A56B  16   8   LDA $B352,X
04:A56E  16   8   STA $0002
04:A571  16   8   LDA $1FD1
04:A574  16   8   AND #$0005
04:A577  16   8   CMP #$0005
04:A57A  16   8   BNE $04:A57F
04:A57C  16   8   LSR $0002
04:A57F  16   8   LDA $1FB9,X
04:A582  16   8   AND #$3FFF
04:A585  16   8   BEQ $04:A5D4      ; Empty masked balance rejects the request.
04:A587  16   8   SEC
04:A588  16   8   SBC $0002
04:A58B  16   8   BPL $04:A590
04:A58D  16   8   LDA #$0000
04:A590  16   8   ORA #$C000
04:A593  16   8   STA $1FB9,X
04:A596  16   8   STZ $0004         ; The first debit leaves basic row offset zero.
04:A599  16   8   LDA $0006
04:A59C  16   8   AND #$00FF
04:A59F  16   8   CMP #$0004
04:A5A2  16   8   BNE $04:A5D0      ; Only request four continues here.
04:A5A4  16   8   LDA $B368,X
04:A5A7  16   8   STA $0002
04:A5AA  16   8   LDA $1FD1
04:A5AD  16   8   BIT #$0001
04:A5B0  16   8   BEQ $04:A5B5
04:A5B2  16   8   LSR $0002
04:A5B5  16   8   LDA $1FB9,X
04:A5B8  16   8   AND #$3FFF
04:A5BB  16   8   SEC
04:A5BC  16   8   SBC $0002
04:A5BF  16   8   BPL $04:A5C4
04:A5C1  16   8   LDA #$0000
04:A5C4  16   8   ORA #$C000
04:A5C7  16   8   STA $1FB9,X
04:A5CA  16   8   LDA #$000B
04:A5CD  16   8   STA $0004         ; Store $000B for the alternate row.
04:A5D0  16   8   PLP
```

### 04:A5D1

Successful debit return

```asm
; Source    M   X   Instruction       Interpretation
04:A5D1   8  16   PLY               ; Restore the slot index and clear carry.
04:A5D2   8  16   CLC
04:A5D3   8  16   RTS
```

### 04:A5D4

Abort status restoration

```asm
; Source    M   X   Instruction       Interpretation
04:A5D4  16   8   PLP               ; Restore widths first.
```

### 04:A5D5

No balance

```asm
; Source    M   X   Instruction       Interpretation
04:A5D5   8  16   PLY               ; Return carry and zero set.
04:A5D6   8  16   SEP #$03
04:A5D8   8  16   RTS
```

### 04:BCA2

Read the layout pointer

```asm
; Source    M   X   Instruction       Interpretation
04:BCA2   8   8   PHP
04:BCA3   8   8   SEP #$30
04:BCA5   8   8   STZ $0006
04:BCA8   8   8   STZ $0007
04:BCAB   8   8   LDA $17
04:BCAD   8   8   BPL $04:BC93      ; Only negative +$17 follows this lookup.
04:BCAF   8   8   AND #$7F
04:BCB1   8   8   STA $17
04:BCB3   8   8   PEA $0605
04:BCB6   8   8   PLB               ; The low byte of the pushed word sets DBR $05 for the indexed indirect read.
04:BCB7   8   8   REP #$30
04:BCB9  16  16   LDA $10
04:BCBB  16  16   AND #$00FF
04:BCBE  16  16   ASL A
04:BCBF  16  16   TAX
04:BCC0  16  16   LDA $7F8000,X
04:BCC4  16  16   STA $0000
04:BCC7  16  16   LDA $17
04:BCC9  16  16   AND #$00FF
04:BCCC  16  16   ASL A
04:BCCD  16  16   TAY
04:BCCE  16  16   CLC
04:BCCF  16  16   LDA ($31),Y       ; Read a word relative to the actor layout pointer, indexed by twice the low seven selector bits.
04:BCD1  16  16   ADC $31           ; Add the layout base to form the resulting offset.
04:BCD3  16  16   TAX
```

### 04:C0F7

Contact service entry

```asm
; Source    M   X   Instruction       Interpretation
04:C0F7   8   8   PHP
04:C0F8   8   8   PHD
04:C0F9   8   8   REP #$30
04:C0FB  16  16   LDA $20
04:C0FD  16  16   BEQ $04:C114      ; A null descriptor returns before clearing any flag.
04:C0FF  16  16   TDC
04:C100  16  16   TAX
04:C101  16  16   LDA #$0000
04:C104  16  16   TCD
04:C105  16  16   STZ $14
04:C107  16  16   LDA $2B,X
04:C109  16  16   AND #$FF00
04:C10C  16  16   STA $2B,X         ; Clear only +$2B. Preserve +$2C.
04:C10E  16  16   JSR $C1E5         ; Run horizontal contact before the vertical test.
04:C111  16  16   JSR $C126
04:C114  16  16   PLD
04:C115  16  16   PLP
```

### 04:C116

Return from terrain probe

```asm
; Source    M   X   Instruction       Interpretation
04:C116   8   8   RTL               ; Caller uses byte mode.
```

### 04:B967

Initialize animation control

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP
04:B968   8   8   PHB
04:B969   8   8   REP #$30
04:B96B  16  16   STA $000E
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF
04:B973  16  16   STA $000C
04:B976  16  16   ASL A             ; Group number times three selects the long group pointer.
04:B977  16  16   CLC
04:B978  16  16   ADC $000C
04:B97B  16  16   TAX
04:B97C  16  16   LDA $3F8000,X     ; Group $05 selects $3F:800F.
04:B980  16  16   STA $14
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X
04:B988   8  16   PHA
04:B989   8  16   PLB               ; Load the third byte into DBR.
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF
04:B992  16  16   ASL A             ; Double the low script selector for the relative word lookup.
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y
04:B996  16  16   ADC $14           ; Resolve the offset within the selected bank.
```

### 04:B94A

Step animation control

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13           ; Decrement remaining duration before doing any frame work.
04:B950   8   8   BNE $04:B9AF
04:B952   8   8   LDA #$3F
04:B954   8   8   PHA
04:B955   8   8   PLB
04:B956   8   8   REP #$21          ; With DBR $3F advance the active word by three.
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; Negative flags select a further relative step.
04:B961  16   8   STA $14
04:B963  16   8   ADC ($14)
04:B965  16   8   BRA $04:B998
```

### 04:A459

Intervening launcher checks

```asm
; Source    M   X   Instruction       Interpretation
04:A459   8  16   JSR $B829         ; A control service and attribute gate precede the late lock.
04:A45C   8  16   BIT $87
04:A45E   8  16   BVC $04:A470
04:A460   8  16   LDA #$40
04:A462   8  16   TRB $87
04:A464   8  16   LDA $33
04:A466   8  16   CMP #$12
04:A468   8  16   BEQ $04:A470
04:A46A   8  16   LDA #$03
04:A46C   8  16   JSL $01802B
```

### 04:B998

Publish script control fields

```asm
; Source    M   X   Instruction       Interpretation
04:B998  16  16   STA $14           ; Initialization reaches this with X16. The step path has X8. The following SEP unifies both.
04:B99A  16  16   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Load the duration.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Copy flags.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Mark the selector for layout update.
04:B9AF   8   8   PLB
04:B9B0   8   8   PLP
```

### 04:B9B1

Return to the weapon

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; Restore original status before the long return.
```

### 04:BE69

Material sample coordinates

```asm
; Source    M   X   Instruction       Interpretation
04:BE69   8  16   STZ $01
04:BE6B   8  16   LDA $29,X         ; Sign-extend +$29 and add to integer X.
04:BE6D   8  16   BPL $04:BE71
04:BE6F   8  16   DEC $01
04:BE71   8  16   CLC
04:BE72   8  16   ADC $05,X
04:BE74   8  16   STA $00
04:BE76   8  16   LDA $06,X
04:BE78   8  16   ADC $01
04:BE7A   8  16   STA $01
04:BE7C   8  16   STZ $03
04:BE7E   8  16   LDA $2A,X         ; Apply signed +$2A to integer Y separately. These offsets are not cleared in the charged launch code.
04:BE80   8  16   BPL $04:BE84
04:BE82   8  16   DEC $03
04:BE84   8  16   CLC
04:BE85   8  16   ADC $08,X
04:BE87   8  16   STA $02
04:BE89   8  16   AND #$F0
04:BE8B   8  16   STA $0A
04:BE8D   8  16   LDA $09,X
04:BE8F   8  16   ADC $03
04:BE91   8  16   STA $03
04:BE93   8  16   STA $0B
```

## Sources

- `docs/parity/native-code/x3/x3-service-04a407.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `XSharp/Engine/NativeAcidBurst.cs`
- `XSharp/Engine/Entities/Weapons/X3AcidBurstWeapon.cs`

## Open questions

- Static review only. No observed game timing, collision trace or proof of full XSharp parity. Compare visit ordering against OnThink skipping the launch frame and the direct C# spawn of the lower arc.
- External writers selecting impact states and initialization of all reused bytes remain unresolved. On the marked impact route the forced shared offset four uses the existing countdown. The dry low arc counts itself only after the water gate. Neither implies a confirmed runtime fault.
- DBR $06 and zero high remap index byte are assumed at the ordinary builder. The $AC override, other callers and the distinct ordinary-shot droplet producer are outside this path.
