# X3 — Semi-charged shot anchor, flight and two response paths

X3 selector $01 belongs to the $F7A8 weapon pool. The $40-byte slots occupy $10D8 through $1317. This selector is local to runtime allocations. Stage event IDs cannot establish its absence or presence. DBR $06 follows $008036. The weapon ID $01 also selects the common launch helper with scratch $0004 = $FF. The zero-direct-page 16-bit BIT at $018BF6 tests that high byte to skip replacing integer Y while recomputing X. The caller writes Y on initialization and applies an extra offset on pose $55 when $0A8E is nonzero. Index 1 of $06:B3FC produces the semi-charged shot on the second stored release. The first table at $06:B3F4 can also yield 1 at index 5. Both tables contain byte selectors. For +$B6 zero the $8C threshold seeds two indices of 1 when armor bit 1 is set. The first request then yields $1D. Ground and air callers of $049C86 are $049452 and $0499A5. The contact writer indexes slots above $10D7 using X16. The caller at $04CFC7 preserves the weapon index on the stack before recovering it for both coordinate stores.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon | +$01 | 1 | Even byte offset into the local state table without a local bound check. | `01:8974`, `04:CF4E`, `04:CF60`, `04:CFF1` |
| Weapon | +$0A | 1 | Slot ID is doubled for program-bank dispatch. | `80:DBFF`, `04:9C93`, `04:9CBF` |
| Weapon | +$02 | 1 | Substate selects a second word table according to +$01. | `01:89DB`, `01:8A6C`, `01:8AA5` |
| Weapon | +$0B | 1 | Zero selects the alternate setup, any nonzero selects $4D. | `01:89B2`, `04:9CCD` |
| Weapon | +$0E | 1 | Submission status. State 2 enters retirement when zero. | `80:DBFD`, `01:89E4` |
| Weapon | +$10 | 1 | Set to $FF before first submission. | `01:8990` |
| Weapon | +$11 | 1 | Flags include player bits $70 and constant 6. Bit 6 selects speed sign. | `01:8B87`, `01:899F` |
| Weapon | +$1A | 2 | Signed X speed in 8.8 units, initially plus or minus six. | `01:89A6`, `01:8A1B` |
| Weapon | +$1C | 2 | Vertical speed starts at zero. | `01:89A8` |
| Weapon | +$22 | 4 | Previous integer X and Y words, saved before ordinary updates. | `80:DBF3`, `80:DBF7` |
| Weapon | +$30 | 1 | Interaction byte cleared at setup. Failed submission writes 4. | `01:89AC`, `01:89F0`, `01:8A0D`, `01:8A8A`, `01:8ABC` |
| Low RAM | $0A55 | 1 | Incremented on initialization, decremented on removal. | `01:898B`, `01:8AE1` |
| Weapon | +$03 | 1 | One-shot initialization latch for launch and flight. Cleared at handoff. | `01:89F7`, `01:8A0B`, `01:8A52` |
| Weapon | +$0F | 1 | Bit 7 advances launch and ends both impact scripts. | `01:8A03`, `01:8A93`, `01:8ACD` |
| Weapon | +$16 | 1 | Variant selector $4D or $0E. | `01:89C0`, `01:89CE` |
| Weapon | +$20 | 2 | Launch uses a variable descriptor. Flight uses $B80F. | `01:8A59`, `01:8A49` |
| Weapon | +$31 | 2 | Two byte writes build a word offset for the shared service. | `01:89B8`, `01:89BC`, `01:89C6`, `01:89CA` |
| Weapon | +$33 | 4 | Integer contact X and Y copied into the slot on response setup. | `01:8A7C`, `01:8A80`, `01:8AB2`, `01:8AB6`, `04:CFD2`, `04:CFD8` |
| Low RAM | $0A0D | 1 | Shared shot count decremented on removal. | `01:8ADE`, `04:9CD9` |
| Weapon | +$05 | 2 | Integer X from the pose lookup or contact point. | `01:8A7E`, `01:8AB4`, `01:8C1C` |
| Weapon | +$08 | 2 | Integer Y from player plus offset or contact point. | `01:899A`, `01:8A82`, `01:8AB8`, `01:8BFE` |
| Low RAM | $1F25 | 1 | Switches between ordinary and selective loop continuation after a slot. | `80:DBAE`, `80:DBDC` |
| Low RAM | $0A8E | 1 | Nonzero selects the alternate character maps and enables the pose $55 Y exception. | `01:8A26`, `01:8BA9` |
| Player | +$8E | 1 | First stored-shot index, cleared independently. | `04:9C8D`, `04:9C9A`, `04:ACB1` |
| Player | +$8F | 1 | Second stored-shot index. Only the successful path consumes it here. | `04:9CB7`, `04:9CC6`, `04:ACB3` |
| Player | +$B6 | 1 | Table selector doubled before addition and passed unscaled as shot variant. | `04:9C89`, `04:9CB3`, `04:9CCB` |
| Weapon | +$3C | 1 | Second shot receives $6C or $92 by call site. | `04:94D4`, `04:9B03` |
| Player | +$35 | 1 | Parent alias of $0A0D at D=$09D8. Incremented on successful construction. | `04:9CD9` |
| Player | +$0F | 1 | Bit 6 gates the release markers. | `04:94C5`, `04:9AF0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7AA` | `F9 F7` | `80` | `80:F7F9` | `80:DC03` | Weapon ID 1. |
| `80:F7FA` | `74 89 01` | encoded | `01:8974` | `80:F7F9` | Enter controller. |
| `01:897E` | `88 89` | `01` | `01:8988` | `01:8976` | State zero. |
| `01:8980` | `DB 89` | `01` | `01:89DB` | `01:8976` | State 2. |
| `01:8982` | `6C 8A` | `01` | `01:8A6C` | `01:8976` | State 4. |
| `01:8984` | `D7 89` | `01` | `01:89D7` | `01:8976` | State 6. |
| `01:8986` | `A5 8A` | `01` | `01:8AA5` | `01:8976` | State 8. |
| `01:8989` | `6B 8B` | `01` | `01:8B6B` | `01:8988` | Common setup. |
| `01:897A` | `A2 BC 04` | encoded | `04:BCA2` | `01:8979` | Shared post-update service. |
| `01:89F3` | `F7 89` | `01` | `01:89F7` | `01:89DD` | Launch. |
| `01:89F5` | `4E 8A` | `01` | `01:8A4E` | `01:89DD` | Flight. |
| `01:8A76` | `7A 8A` | `01` | `01:8A7A` | `01:8A6E` | Response setup. |
| `01:8A78` | `93 8A` | `01` | `01:8A93` | `01:8A6E` | Response wait. |
| `01:8AAA` | `B0 8A` | `01` | `01:8AB0` | `01:8AA7` | Impact setup. |
| `01:8AAC` | `CD 8A` | `01` | `01:8ACD` | `01:8AA7` | Impact wait. |
| `01:8AAE` | `DE 8A` | `01` | `01:8ADE` | `01:8AA7` | Remove. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Ordinary update. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Selective update. |
| `01:8A24` | `8B 8B` | `01` | `01:8B8B` | `01:8A23` | Recalculate gun offsets. |
| `04:94CA` | `C4 D8 02` | encoded | `02:D8C4` | `04:94C9` | Ground allocation. |
| `04:94D0` | `A6 9C` | `04` | `04:9CA6` | `04:94CF` | Ground shot selection. |
| `04:9AF5` | `C4 D8 02` | encoded | `02:D8C4` | `04:9AF4` | Air allocation. |
| `04:9AFB` | `A6 9C` | `04` | `04:9CA6` | `04:9AFA` | Air shot selection. |
| `04:CFC9` | `81 D7 04` | encoded | `04:D781` | `04:CFC8` | Contact location helper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F7F9

Weapon bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7F9   8   8   JSL $018974       ; Long call with byte A and indexes.
80:F7FD   8   8   RTS               ; Return to slot loop.
```

### 01:8974

Main controller.

```asm
; Source    M   X   Instruction       Interpretation
01:8974   8   8   LDX $01           ; Read unscaled state.
01:8976   8   8   JSR ($897E,X)     ; Call one of five local word targets.
01:8979   8   8   JSL $04BCA2       ; Enter common service after the local return.
01:897D   8   8   RTL
```

### 80:DBEF

Save previous position before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Snapshot integer X.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Snapshot integer Y.
80:DBF9  16   8   SEP #$20
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear submission bit 7.
80:DBFF   8   8   LDA $0A
80:DC01   8   8   ASL A             ; Double weapon ID.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Use bank $80 word.
```

### 01:8988

Initialize the weapon.

```asm
; Source    M   X   Instruction       Interpretation
01:8988   8   8   JSR $8B6B         ; Set up common shot and offsets.
01:898B   8   8   INC $0A55         ; Increment $0A55.
01:898E   8   8   LDA #$FF
01:8990   8   8   STA $10           ; Store $FF below flags.
01:8992   8   8   REP #$21          ; Word A, carry clear.
01:8994  16   8   LDA $09E0
01:8997  16   8   ADC $0002
01:899A  16   8   STA $08           ; Set Y from player plus offset.
01:899C  16   8   LDA #$0600
01:899F  16   8   BIT $10           ; Word BIT tests bit 6 of +$11 via V.
01:89A1  16   8   BVS $01:89A6      ; Set selects positive six.
01:89A3  16   8   LDA #$FA00
01:89A6  16   8   STA $1A           ; Store signed 8.8 X speed.
01:89A8  16   8   STZ $1C           ; Zero Y speed.
01:89AA  16   8   SEP #$20
01:89AC   8   8   STZ $30           ; Reset interaction byte.
01:89AE   8   8   JSL $02D636       ; Submit before choosing the script.
01:89B2   8   8   LDA $0B
01:89B4   8   8   BEQ $01:89C4      ; Zero takes alternate setup.
01:89B6   8   8   LDA #$84
01:89B8   8   8   STA $31
01:89BA   8   8   LDA #$DD
01:89BC   8   8   STA $32           ; Complete $DD84.
01:89BE   8   8   LDA #$4D
01:89C0   8   8   STA $16           ; Selector $4D.
01:89C2   8   8   BRA $01:89D0      ; Join startup script.
```

### 01:89D7

State 6.

```asm
; Source    M   X   Instruction       Interpretation
01:89D7   8   8   LDA #$02
01:89D9   8   8   STA $01           ; Switch to 2 and fall through.
```

### 01:89DB

State 2 flight.

```asm
; Source    M   X   Instruction       Interpretation
01:89DB   8   8   LDX $02
01:89DD   8   8   JSR ($89F3,X)     ; Call by even substate.
01:89E0   8   8   JSL $02D636       ; Submit updated slot.
01:89E4   8   8   LDA $0E
01:89E6   8   8   BNE $01:89F2      ; Nonzero returns.
01:89E8   8   8   LDA #$08
01:89EA   8   8   STA $01           ; Failed submission switches to 8.
01:89EC   8   8   LDA #$04
01:89EE   8   8   STA $02           ; Select retirement substate 4.
01:89F0   8   8   STA $30           ; Set +$30 to 4.
01:89F2   8   8   RTS
```

### 01:8A6C

State 4.

```asm
; Source    M   X   Instruction       Interpretation
01:8A6C   8   8   LDX $02
01:8A6E   8   8   JSR ($8A76,X)     ; Run response substate.
01:8A71   8   8   JSL $02D636       ; Submit afterwards.
01:8A75   8   8   RTS
```

### 01:8AA5

State 8.

```asm
; Source    M   X   Instruction       Interpretation
01:8AA5   8   8   LDX $02
01:8AA7   8   8   JMP ($8AAA,X)     ; Tail-jump to substate.
```

### 01:8B6B

Common shot setup.

```asm
; Source    M   X   Instruction       Interpretation
01:8B6B   8   8   LDA #$02
01:8B6D   8   8   STA $01           ; Set state 2.
01:8B6F   8   8   LDY #$04
01:8B71   8   8   LDA $0A
01:8B73   8   8   CMP #$01
01:8B75   8   8   BNE $01:8B79      ; Other IDs default to 4.
01:8B77   8   8   LDY #$06
01:8B79   8   8   STY $0000         ; ID 1 uses 6.
01:8B7C   8   8   LDX $1FAE
01:8B7F   8   8   LDA $09E9
01:8B82   8   8   AND #$70
01:8B84   8   8   ORA $0000
01:8B87   8   8   STA $11           ; Combine with player flag bits 4 through 6.
01:8B89   8   8   STZ $30           ; Clear interaction byte.
01:8B8B   8   8   STZ $0004         ; Reset scratch.
01:8B8E   8   8   LDX $0A
01:8B90   8   8   CPX #$01
01:8B92   8   8   BNE $01:8B97
01:8B94   8   8   DEC $0004         ; ID 1 changes scratch to $FF.
01:8B97   8   8   BRA $01:8BA0      ; Continue setup.
```

### 80:DB9F

Normal slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; First of nine slots.
80:DBA4  16   8   TCD
80:DBA5  16   8   SEP #$30
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip zero activity.
80:DBAB   8   8   JSR $DBEF         ; Update with position backup.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; A mode change switches loop continuation.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Advance by $40.
80:DBB9  16   8   CMP #$1318
80:DBBC  16   8   BCC $80:DBA4      ; Stop before $1318.
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 01:89C4

Zero variant and common script.

```asm
; Source    M   X   Instruction       Interpretation
01:89C4   8   8   LDA #$19
01:89C6   8   8   STA $31
01:89C8   8   8   LDA #$DC
01:89CA   8   8   STA $32           ; Complete $DC19.
01:89CC   8   8   LDA #$0E
01:89CE   8   8   STA $16           ; Selector $0E.
01:89D0   8   8   LDA #$00
01:89D2   8   8   JSL $04B967       ; Start script 0.
01:89D6   8   8   RTS
```

### 01:89F7

Launch pose.

```asm
; Source    M   X   Instruction       Interpretation
01:89F7   8   8   LDX $03
01:89F9   8   8   BNE $01:8A03      ; Latch skips script setup.
01:89FB   8   8   INC $03           ; Mark started.
01:89FD   8   8   LDA #$00
01:89FF   8   8   JSL $04B967       ; Restart script 0.
01:8A03   8   8   LDA $0F
01:8A05   8   8   BPL $01:8A1F      ; Until bit 7 is set stay in launch.
01:8A07   8   8   LDA #$02
01:8A09   8   8   STA $02           ; Select flight for next dispatch.
01:8A0B   8   8   STZ $03           ; Clear latch.
01:8A0D   8   8   STZ $30           ; Reset interaction.
01:8A0F   8   8   REP #$20
01:8A11  16   8   LDA #$0600
01:8A14  16   8   BIT $10
01:8A16  16   8   BVS $01:8A1B      ; Use bit 6 of flags to choose sign.
01:8A18  16   8   LDA #$FA00
01:8A1B  16   8   STA $1A           ; Restore X speed.
01:8A1D  16   8   SEP #$20
01:8A1F   8   8   JSL $04B94A       ; Advance script before anchoring.
01:8A23   8   8   JSR $8B8B         ; Refresh offsets even after switching to flight.
01:8A26   8   8   LDA $0A8E
01:8A29   8   8   BEQ $01:8A3E      ; Zero skips extra adjustment.
01:8A2B   8   8   LDA $09EF
01:8A2E   8   8   AND #$7F
01:8A30   8   8   CMP #$55
01:8A32   8   8   BNE $01:8A3E      ; Only pose $55 gets it.
01:8A34   8   8   REP #$20
01:8A36  16   8   LDA $0002
01:8A39  16   8   CLC
01:8A3A  16   8   ADC $08
01:8A3C  16   8   STA $08           ; Add the Y offset again.
```

### 01:8A4E

Moving shot.

```asm
; Source    M   X   Instruction       Interpretation
01:8A4E   8   8   LDX $03
01:8A50   8   8   BNE $01:8A63      ; Nonzero skips setup.
01:8A52   8   8   INC $03           ; Set latch.
01:8A54   8   8   REP #$20
01:8A56  16   8   LDA #$B80F
01:8A59  16   8   STA $20           ; Install $B80F.
01:8A5B  16   8   SEP #$20
01:8A5D   8   8   LDA #$01
01:8A5F   8   8   JSL $04B967       ; Select script 1.
01:8A63   8   8   JSL $02D78E       ; Move.
01:8A67   8   8   JSL $04B94A       ; Advance animation.
01:8A6B   8   8   RTS
```

### 01:8A7A

State 4 start.

```asm
; Source    M   X   Instruction       Interpretation
01:8A7A   8   8   REP #$31
01:8A7C  16  16   LDA $33
01:8A7E  16  16   STA $05           ; Copy contact X.
01:8A80  16  16   LDA $35
01:8A82  16  16   STA $08           ; Copy contact Y.
01:8A84  16  16   SEP #$30
01:8A86   8   8   LDA #$02
01:8A88   8   8   STA $02           ; Next substate 2.
01:8A8A   8   8   INC $30           ; Increment interaction byte.
01:8A8C   8   8   LDA #$03
01:8A8E   8   8   JSL $04B967       ; Start script 3.
01:8A92   8   8   RTS
```

### 01:8A93

Wait in state 4.

```asm
; Source    M   X   Instruction       Interpretation
01:8A93   8   8   LDA $0F
01:8A95   8   8   BPL $01:8AA0      ; Nonnegative advances script.
01:8A97   8   8   LDA #$08
01:8A99   8   8   STA $01           ; Negative selects 8.
01:8A9B   8   8   LDA #$04
01:8A9D   8   8   STA $02           ; Go directly to removal on next dispatch.
01:8A9F   8   8   RTS
```

### 01:8AB0

State 8 impact.

```asm
; Source    M   X   Instruction       Interpretation
01:8AB0   8   8   REP #$31
01:8AB2  16  16   LDA $33
01:8AB4  16  16   STA $05           ; Copy contact X.
01:8AB6  16  16   LDA $35
01:8AB8  16  16   STA $08           ; Copy contact Y.
01:8ABA  16  16   SEP #$30
01:8ABC   8   8   INC $30           ; Increment interaction byte.
01:8ABE   8   8   LDA #$02
01:8AC0   8   8   STA $02           ; Enter wait.
01:8AC2   8   8   JSL $02D636       ; Submit.
01:8AC6   8   8   LDA #$02
01:8AC8   8   8   JSL $04B967       ; Select script 2.
01:8ACC   8   8   RTS
```

### 01:8ACD

State 8 wait.

```asm
; Source    M   X   Instruction       Interpretation
01:8ACD   8   8   LDA $0F
01:8ACF   8   8   BPL $01:8AD5      ; Check end flag before advancing.
01:8AD1   8   8   LDA #$04
01:8AD3   8   8   STA $02           ; Schedule removal.
01:8AD5   8   8   JSL $02D636       ; Still submit.
01:8AD9   8   8   JSL $04B94A       ; Still advance.
01:8ADD   8   8   RTS
```

### 01:8ADE

State 8 removal.

```asm
; Source    M   X   Instruction       Interpretation
01:8ADE   8   8   DEC $0A0D         ; Decrement shot counters.
01:8AE1   8   8   DEC $0A55         ; Balance setup.
01:8AE4   8   8   JSL $02D933       ; Clear slot.
01:8AE8   8   8   RTS
```

### 80:DBC1

Selective slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC      ; Skip inactive.
80:DBCD   8   8   BPL $80:DBD4      ; Positive bypasses the update.
80:DBCF   8   8   JSR $DBF9         ; Negative jumps into setup after the position backup.
80:DBD2   8   8   BRA $80:DBDC      ; Check mode.
```

### 80:DBD4

Positive slot and loop continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Skip when submission bit clear.
80:DBD8   8   8   JSL $02D636       ; Resubmit only.
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Zero mode switches continuation.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6      ; Advance by $40 as long as in range.
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 01:8A3E

Launch descriptor.

```asm
; Source    M   X   Instruction       Interpretation
01:8A3E  16   8   REP #$20          ; M8 when arriving by branch and M16 after extra Y.
01:8A40  16   8   LDA $0F
01:8A42  16   8   AND #$007F        ; Mask script status.
01:8A45  16   8   CLC
01:8A46  16   8   ADC #$B7FF
01:8A49  16   8   STA $20           ; Byte offset from $B7FF with no scaling or bounds check.
01:8A4B  16   8   SEP #$20
01:8A4D   8   8   RTS
```

### 01:8AA0

State 4 wait continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:8AA0   8   8   JSL $04B94A       ; Advance while unfinished.
01:8AA4   8   8   RTS
```

### 01:8BA0

Shot position lookup.

```asm
; Source    M   X   Instruction       Interpretation
01:8BA0   8   8   PHD               ; Preserve weapon direct page.
01:8BA1   8   8   REP #$30
01:8BA3  16  16   TDC
01:8BA4  16  16   TAX               ; Keep slot in X.
01:8BA5  16  16   LDA #$0000
01:8BA8  16  16   TCD               ; Set direct page to zero temporarily.
01:8BA9  16  16   LDA $0A8E
01:8BAC  16  16   AND #$00FF
01:8BAF  16  16   BEQ $01:8BC4      ; Zero selects alternate tables.
01:8BB1  16  16   LDA #$0039
01:8BB4  16  16   STA $12
01:8BB6  16  16   STA $16           ; Bank $39 for both pointers.
01:8BB8  16  16   LDA #$9161
01:8BBB  16  16   STA $10           ; Pose map $9161.
01:8BBD  16  16   LDA #$91D9
01:8BC0  16  16   STA $14           ; Offset pairs $91D9.
01:8BC2  16  16   BRA $01:8BD5
```

### 01:8BC4

Alternate maps and common index.

```asm
; Source    M   X   Instruction       Interpretation
01:8BC4  16  16   LDA #$0039
01:8BC7  16  16   STA $12
01:8BC9  16  16   STA $16           ; Both pointers in bank $39.
01:8BCB  16  16   LDA #$9000
01:8BCE  16  16   STA $10           ; Pose map $9000.
01:8BD0  16  16   LDA #$9064
01:8BD3  16  16   STA $14           ; Offset pairs $9064.
01:8BD5  16  16   LDA $09EF
01:8BD8  16  16   AND #$007F        ; Mask player pose to seven bits.
01:8BDB  16  16   TAY
01:8BDC  16  16   LDA [$10],Y       ; Fetch byte index.
01:8BDE  16  16   AND #$00FF
01:8BE1  16  16   TAY
01:8BE2  16  16   BNE $01:8BE7      ; Nonzero permits lookup.
01:8BE4  16  16   SEC
01:8BE5  16  16   BRA $01:8C20      ; Zero exits with carry set.
```

### 04:9C86

First stored-shot table.

```asm
; Source    M   X   Instruction       Interpretation
04:9C86   8  16   LDA #$00
04:9C88   8  16   XBA
04:9C89   8  16   LDA $B6
04:9C8B   8  16   ASL A
04:9C8C   8  16   CLC
04:9C8D   8  16   ADC $8E           ; Double +$B6 and add +$8E.
04:9C8F   8  16   TAY
04:9C90   8  16   LDA $B3F4,Y       ; Read $06:B3F4,Y.
04:9C93   8  16   STA $000A,X       ; Install ID in weapon slot.
04:9C96   8  16   INC A
04:9C97   8  16   STA $1F1E         ; Publish ID plus one.
04:9C9A   8  16   STZ $8E           ; Clear only first stored shot.
04:9C9C   8  16   LDA #$08
04:9C9E   8  16   STA $0018,X
04:9CA1   8  16   STZ $0012,X
04:9CA4   8  16   BRA $04:9CCB      ; Finish allocation.
```

### 01:8BE7

Signed pose offsets.

```asm
; Source    M   X   Instruction       Interpretation
01:8BE7  16  16   LDA [$14],Y       ; Read Y displacement.
01:8BE9  16  16   AND #$00FF
01:8BEC  16  16   BIT #$0080
01:8BEF  16  16   BEQ $01:8BF4
01:8BF1  16  16   ORA #$FF00        ; Sign-extend negative.
01:8BF4  16  16   STA $02           ; Save offset.
01:8BF6  16  16   BIT $03           ; Test word spanning scratch $03 and $04.
01:8BF8  16  16   BMI $01:8C01      ; ID 1 skips Y replace.
01:8BFA  16  16   CLC
01:8BFB  16  16   ADC $09E0
01:8BFE  16  16   STA $0008,X
01:8C01  16  16   INY
01:8C02  16  16   LDA [$14],Y       ; Read adjacent X displacement.
01:8C04  16  16   AND #$00FF
01:8C07  16  16   BIT #$0080
01:8C0A  16  16   BEQ $01:8C0F
01:8C0C  16  16   ORA #$FF00
01:8C0F  16  16   BIT $0010,X
01:8C12  16  16   BVC $01:8C18      ; Bit 6 clear preserves sign.
01:8C14  16  16   EOR #$FFFF
01:8C17  16  16   INC A             ; Finish negation.
01:8C18  16  16   CLC
01:8C19  16  16   ADC $09DD
01:8C1C  16  16   STA $0005,X       ; Replace integer X.
01:8C1F  16  16   CLC
01:8C20  16  16   SEP #$30          ; Restore bytes.
01:8C22   8   8   PLD               ; Restore weapon direct page.
01:8C23   8   8   RTS
```

### 04:9CA6

Second stored-shot table.

```asm
; Source    M   X   Instruction       Interpretation
04:9CA6   8  16   STZ $0018,X
04:9CA9   8  16   STZ $90
04:9CAB   8  16   LDA #$04
04:9CAD   8  16   STA $0012,X       ; Submission selector 4.
04:9CB0   8  16   LDA #$00
04:9CB2   8  16   XBA
04:9CB3   8  16   LDA $B6
04:9CB5   8  16   ASL A
04:9CB6   8  16   CLC
04:9CB7   8  16   ADC $8F           ; Double +$B6 and add +$8F.
04:9CB9   8  16   AND #$FF
04:9CBB   8  16   TAY
04:9CBC   8  16   LDA $B3FC,Y       ; $06:B3FC,Y equals 1 for index 1.
04:9CBF   8  16   STA $000A,X       ; Set weapon ID.
04:9CC2   8  16   INC A
04:9CC3   8  16   STA $1F1E         ; Publish ID plus one.
04:9CC6   8  16   STZ $8F           ; Clear second stored shot.
04:9CC8   8  16   JSR $AD88         ; Preserve slot across helper.
```

### 04:9CCB

Finish stored-shot construction.

```asm
; Source    M   X   Instruction       Interpretation
04:9CCB   8  16   LDA $B6
04:9CCD   8  16   STA $000B,X       ; Pass player +$B6 to variant.
04:9CD0   8  16   LDA #$05
04:9CD2   8  16   JSL $01802B       ; Request cue.
04:9CD6   8  16   INC $0000,X       ; Activate slot.
04:9CD9   8  16   INC $35           ; Count shot.
04:9CDB   8  16   RTS
```

### 04:94C5

Ground marker.

```asm
; Source    M   X   Instruction       Interpretation
04:94C5   8   8   BIT $0F
04:94C7   8   8   BVC $04:94DC      ; No bit 6 skips allocation.
04:94C9   8   8   JSL $02D8C4       ; Search nine slots. Returns M8 X16.
```

### 04:94CD

Ground result.

```asm
; Source    M   X   Instruction       Interpretation
04:94CD   8  16   BNE $04:94DC      ; Failure skips the request with X16. The no-marker path reaches the same LDA at $0494DC with X8.
04:94CF   8  16   JSR $9CA6         ; Create second shot.
04:94D2   8  16   LDA #$6C
04:94D4   8  16   STA $003C,X       ; Tag $6C.
04:94D7   8  16   STA $1F44
04:94DA   8  16   SEP #$10          ; Narrow X on success.
```

### 04:9AF0

Air marker.

```asm
; Source    M   X   Instruction       Interpretation
04:9AF0   8   8   BIT $0F
04:9AF2   8   8   BVC $04:9B0B      ; No bit 6 skips allocation.
04:9AF4   8   8   JSL $02D8C4       ; Request slot. Returns M8 X16.
```

### 04:9AF8

Air result.

```asm
; Source    M   X   Instruction       Interpretation
04:9AF8   8  16   BNE $04:9B0B      ; Failure skips the request with X16. The no-marker path reaches the same LDA at $049B0B with X8.
04:9AFA   8  16   JSR $9CA6         ; Create second shot.
04:9AFD   8  16   LDA #$08
04:9AFF   8  16   TSB $A5           ; Set bit 3.
04:9B01   8  16   LDA #$92
04:9B03   8  16   STA $003C,X       ; Tag $92.
04:9B06   8  16   STA $1F44
04:9B09   8  16   SEP #$10          ; Narrow X on success.
```

### 04:AC92

Stored pair admission.

```asm
; Source    M   X   Instruction       Interpretation
04:AC92   8   8   CMP #$8C
04:AC94   8   8   BCC $04:ACB7      ; Below $8C leaves both slots alone.
04:AC96   8   8   LDA $B6
04:AC98   8   8   BNE $04:ACA1      ; Nonzero variant bypasses the armor test.
04:AC9A   8   8   LDA $1FD1
04:AC9D   8   8   BIT #$02
04:AC9F   8   8   BEQ $04:ACB7      ; Variant zero needs $1FD1 bit 1.
04:ACA1   8   8   LDA #$08
04:ACA3   8   8   STA $58           ; Select charge stage 8.
04:ACA5   8   8   LDA #$01
04:ACA7   8   8   STA $5B
04:ACA9   8   8   STA $5A
04:ACAB   8   8   LDA #$0C
04:ACAD   8   8   STA $82
04:ACAF   8   8   LDA #$01
04:ACB1   8   8   STA $8E           ; Store index 1.
04:ACB3   8   8   STA $8F           ; Store the same second index.
04:ACB5   8   8   STZ $B7           ; Clear pending byte.
04:ACB7   8   8   RTS
```

### 04:CFBF

Shared contact location writer.

```asm
; Source    M   X   Instruction       Interpretation
04:CFBF   8  16   LDA $0004
04:CFC2   8  16   PHA
04:CFC3   8  16   LDA $0005
04:CFC6   8  16   PHA
04:CFC7   8  16   PHX               ; Preserve weapon slot in X.
04:CFC8   8  16   JSL $04D781       ; Compute contact location.
04:CFCC   8  16   PLX
04:CFCD   8  16   REP #$20          ; Widen A.
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X       ; Store contact X.
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X       ; Store contact Y.
04:CFDB  16  16   SEP #$30          ; Restore byte widths.
```

### 04:CF4C

Shared response writer.

```asm
; Source    M   X   Instruction       Interpretation
04:CF4C   8  16   LDA #$08
04:CF4E   8  16   STA $0001,X       ; Select state 8.
04:CF51   8  16   STZ $0002,X       ; Reset substate.
04:CF54   8  16   STZ $0003,X       ; Reset step.
04:CF57   8  16   INC $0030,X       ; Increment interaction.
```

### 04:CF5C

Shared continuation writer.

```asm
; Source    M   X   Instruction       Interpretation
04:CF5C   8  16   STZ $27           ; Clear target health.
04:CF5E   8  16   LDA #$06
04:CF60   8  16   STA $0001,X       ; Set weapon state 6 without resetting substate here.
```

### 04:CFEC

Shared response table handler.

```asm
; Source    M   X   Instruction       Interpretation
04:CFEC   8  16   LDX $0000         ; Restore weapon index.
04:CFEF   8  16   LDA #$04
04:CFF1   8  16   STA $0001,X       ; Set state 4.
04:CFF4   8  16   STZ $0002,X       ; Reset substate.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/x3-basic-buster-source.json`
- `MegaEDXCore/Research/mmx3-weapon-scan.json`

## Open questions

- The state map is static. Runtime slot order under contention, frame timing and complete interactions with every target remain unverified.
- The generic collision writers establish the meanings of states 4, 6 and 8. Target-specific reachability and any first-table index 5 producer remain unproven. A zero pose map entry returns carry set. The caller still reads scratch Y, whose validity in that case is unknown.
