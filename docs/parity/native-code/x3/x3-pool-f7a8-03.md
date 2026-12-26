# X3 — Fully charged buster in the nine-slot weapon pool

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. ID $03 is local to $80:F7A8. This pool has no direct stage placement category. Player charge selection can allocate the shot directly or as a stored second shot. With +0B zero, a fresh slot, valid gun lookup and uninterrupted in-bounds dispatch, count the initialization callback as update 1. Preparation follows the gun on updates 2 to 4, velocity becomes +/-$0800 on update 5 without motion, then the first eight-pixel displacement occurs on update 6. Ordinary lethal contact preserves and resumes the current flight phase. Two distinct impact paths and the offscreen exit converge on delayed retirement. The visible effect attempt uses global phase and advances the local sequence even on failed allocation.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$00 | 1 | Activity, with bit seven admitting a restricted update. | `80:DBA7`, `80:DBCD`, `04:A476`, `02:D935` |
| Actor at D | +$01 | 1 | Even routine offset for the five-way dispatch. | `01:8FA2`, `01:8FBA`, `01:9010`, `01:90E5`, `04:CF4E`, `04:CF60`, `04:CFF1` |
| Actor at D | +$02 | 1 | Even state offset with a distinct directory for routines two, four and eight. | `01:8FEF`, `01:9033`, `01:9068`, `01:90B4`, `01:909A` |
| Actor at D | +$03 | 1 | Nonzero after preparation or flight entry. A clear latch runs that phase's setup. | `01:901F`, `01:9023`, `01:9035`, `01:9042`, `01:9044` |
| Actor at D | +$04 | 3 | X in 16.8 units. The gun and impact replace only the integer word at +05. | `01:8C1C`, `01:9077`, `02:D7FA`, `02:D806` |
| Actor at D | +$07 | 3 | Y in 16.8 units. Integer word at +08. Flight here has no vertical displacement. | `01:8BFE`, `01:907B`, `02:D648` |
| Actor at D | +$0A | 1 | Weapon ID three, doubled for the pool's word table. | `80:DBFF`, `04:A50A`, `04:9CBF` |
| Actor at D | +$0B | 1 | Variant used both as a pair displacement and as a halved byte index. | `04:A48F`, `04:9CCD`, `01:8FD4`, `01:8FE1` |
| Actor at D | +$0E | 1 | Bounds and submission flags. Zero during running dispatch schedules cleanup. | `01:8FFC`, `02:D658`, `02:D65F` |
| Actor at D | +$0F | 1 | Script flags. Bit seven marks the last record. Low nibble supplies the running hitbox index. | `04:B9A4`, `01:902D`, `01:9094`, `01:90DF`, `01:90F3` |
| Actor at D | +$10 | 1 | Local byte initialized to $FF. The direction test uses the following byte. | `01:8FC3`, `01:904D` |
| Actor at D | +$11 | 1 | Facing in bit six plus inherited attributes. | `01:8FCE`, `01:8C0F`, `01:904D`, `01:911E` |
| Actor at D | +$12 | 1 | Submission selector. Basic and stored paths write zero and four respectively. | `04:A54C`, `04:9CAD`, `02:D663` |
| Actor at D | +$13 | 1 | Remaining count decremented by the tick helper. Zero after decrement causes record advance. | `04:B94E`, `04:B99E` |
| Actor at D | +$14 | 2 | Current control-record address within its selected bank. | `04:B980`, `04:B958`, `04:B998` |
| Actor at D | +$16 | 1 | Three-byte directory index, $9E for basic variant zero. | `01:8FE6`, `04:B96E` |
| Actor at D | +$17 | 1 | Control byte reloaded with high bit set for pending processing. | `04:B9A9`, `04:B9AD` |
| Actor at D | +$18 | 1 | Auxiliary byte copied to the small effect. | `04:A482`, `04:9CA6`, `01:9128` |
| Actor at D | +$1A | 2 | Signed horizontal velocity in 8.8 units. | `01:9054`, `02:D7F8` |
| Actor at D | +$20 | 2 | Collision-offset word in DB $06, $B867 plus four times the flag nibble. Receiver reads it via the weapon slot. | `01:90FD`, `04:CC64` |
| Actor at D | +$22 | 2 | Prior integer X in ordinary dispatch. | `80:DBF3` |
| Actor at D | +$24 | 2 | Prior integer Y in ordinary dispatch. | `80:DBF7` |
| Actor at D | +$30 | 1 | Nonzero excludes this shot from receiver checks. Initialization writes two, preparation clears it and offscreen exit writes four. | `01:8FBC`, `01:9025`, `01:9016`, `04:CB90` |
| Actor at D | +$31 | 2 | Two consecutive bytes copied from $06:B86F plus variant. Their downstream interpretation is unresolved here. | `01:8FD9`, `01:8FDE` |
| Actor at D | +$33 | 2 | Integer impact X. | `04:CFD2`, `01:9075`, `01:90C8` |
| Actor at D | +$35 | 2 | Integer impact Y. | `04:CFD8`, `01:9079`, `01:90CC` |
| Actor at D | +$37 | 1 | Emission sequence. It wraps at 256 attempts and is passed to a successful child before increment. | `01:8FC5`, `01:900A`, `01:9123` |
| New ID $34 effect at X | +$0B | 1 | Parent sequence before increment. | `01:9125` |
| New ID $34 effect at X | +$0C | 2 | Parent's direct-page slot address, without a bank or generation tag. | `01:9133` |
| Low WRAM | $09CB | 1 | Global low two bits determine effect cadence. | `01:9000` |
| Low WRAM | $0A0D | 1 | Player +35 active-shot count. | `04:A474`, `04:9CD9`, `01:90A9` |
| Low WRAM | $0A55 | 1 | Player +7D charged-shot count. | `01:8FBE`, `01:90AC` |
| Low WRAM | $0A82 | 1 | Emission budget value tested with CMP and BPL. | `01:9107`, `01:910C` |
| Player D | +$59 | 1 | Current charge choice. Zero character variant with value four selects ID three on the basic path. | `04:A4FF`, `04:A4C7` |
| Player D | +$8F | 1 | Stored second-shot selector, consumed on emission. | `04:9CB7`, `04:9CC6` |
| Player D | +$B6 | 1 | Character offset used by basic and stored selectors. | `04:A4F8`, `04:9CB3`, `04:9CCB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7AE` | `03 F8` | `80` | `80:F803` | `80:DC03` | Word for ID three in the player-weapon directory. |
| `80:F804` | `A2 8F 01` | encoded | `01:8FA2` | `80:F803` | Bridge operand at $80:F804, full bank $01 entry. |
| `01:8FA8` | `B2 8F` | `01` | `01:8FB2` | `01:8FA4` | Initialize. Unscaled even state $00. |
| `01:8FAA` | `EF 8F` | `01` | `01:8FEF` | `01:8FA4` | Run. Unscaled even state $02. |
| `01:8FAC` | `B4 90` | `01` | `01:90B4` | `01:8FA4` | Reflect. Unscaled even state $04. |
| `01:8FAE` | `E9 8F` | `01` | `01:8FE9` | `01:8FA4` | Resume. Unscaled even state $06. |
| `01:8FB0` | `68 90` | `01` | `01:9068` | `01:8FA4` | Impact or exit. Unscaled even state $08. |
| `01:901B` | `1F 90` | `01` | `01:901F` | `01:8FF1` | Prepare. Unscaled even state $00. |
| `01:901D` | `40 90` | `01` | `01:9040` | `01:8FF1` | Fly. Unscaled even state $02. |
| `01:906D` | `73 90` | `01` | `01:9073` | `01:906A` | Set impact. Unscaled even state $00. |
| `01:906F` | `94 90` | `01` | `01:9094` | `01:906A` | Wait. Unscaled even state $02. |
| `01:9071` | `A9 90` | `01` | `01:90A9` | `01:906A` | Release. Unscaled even state $04. |
| `01:90C2` | `C6 90` | `01` | `01:90C6` | `01:90B6` | Set reflection. Unscaled even state $00. |
| `01:90C4` | `DF 90` | `01` | `01:90DF` | `01:90B6` | Wait for reflection. Unscaled even state $02. |
| `3F:81DA` | `9E D3 3F` | encoded | `3F:D39E` | `04:B97C` | Index $9E times three. The companion load at $04:B984 reads the bank. |
| `04:A44B` | `C4 D8 02` | encoded | `02:D8C4` | `04:A44A` | Weapon allocation. |
| `04:94CA` | `C4 D8 02` | encoded | `02:D8C4` | `04:94C9` | Weapon allocation. |
| `04:9AF5` | `C4 D8 02` | encoded | `02:D8C4` | `04:9AF4` | Weapon allocation. |
| `04:A451` | `CA A4` | `04` | `04:A4CA` | `04:A450` | Initial weapon selection. |
| `04:94D0` | `A6 9C` | `04` | `04:9CA6` | `04:94CF` | Stored second shot. |
| `04:9AFB` | `A6 9C` | `04` | `04:9CA6` | `04:9AFA` | Stored second shot. |
| `01:8FB5` | `56 A5 04` | encoded | `04:A556` | `01:8FB4` | Weapon resource gate. |
| `01:8FD1` | `99 8B 01` | encoded | `01:8B99` | `01:8FD0` | Gun attachment. |
| `01:903C` | `99 8B 01` | encoded | `01:8B99` | `01:903B` | Gun attachment. |
| `01:8B9D` | `A0 8B` | `01` | `01:8BA0` | `01:8B9C` | Gun lookup. |
| `01:902A` | `67 B9 04` | encoded | `04:B967` | `01:9029` | Select script. |
| `01:905B` | `67 B9 04` | encoded | `04:B967` | `01:905A` | Select script. |
| `01:908C` | `67 B9 04` | encoded | `04:B967` | `01:908B` | Select script. |
| `01:90DB` | `67 B9 04` | encoded | `04:B967` | `01:90DA` | Select script. |
| `01:9038` | `4A B9 04` | encoded | `04:B94A` | `01:9037` | Tick. |
| `01:9064` | `4A B9 04` | encoded | `04:B94A` | `01:9063` | Tick. |
| `01:90A5` | `4A B9 04` | encoded | `04:B94A` | `01:90A4` | Tick. |
| `01:90ED` | `4A B9 04` | encoded | `04:B94A` | `01:90EC` | Tick. |
| `01:8FF5` | `A2 BC 04` | encoded | `04:BCA2` | `01:8FF4` | Shared update. |
| `01:9090` | `A2 BC 04` | encoded | `04:BCA2` | `01:908F` | Shared update. |
| `01:90A1` | `A2 BC 04` | encoded | `04:BCA2` | `01:90A0` | Shared update. |
| `01:90BA` | `A2 BC 04` | encoded | `04:BCA2` | `01:90B9` | Shared update. |
| `01:8FF9` | `36 D6 02` | encoded | `02:D636` | `01:8FF8` | Bounds and submission. |
| `01:9086` | `36 D6 02` | encoded | `02:D636` | `01:9085` | Bounds and submission. |
| `01:909D` | `36 D6 02` | encoded | `02:D636` | `01:909C` | Bounds and submission. |
| `01:90BE` | `36 D6 02` | encoded | `02:D636` | `01:90BD` | Bounds and submission. |
| `01:9060` | `F3 D7 02` | encoded | `02:D7F3` | `01:905F` | Signed movement. |
| `01:90B0` | `33 D9 02` | encoded | `02:D933` | `01:90AF` | Clear the slot. |
| `01:9019` | `F1 90` | `01` | `01:90F1` | `01:9018` | Box pointer. |
| `01:9008` | `05 91` | `01` | `01:9105` | `01:9007` | Try to emit an effect. |
| `01:910F` | `59 D8 02` | encoded | `02:D859` | `01:910E` | Allocate a small child. |
| `04:CFC9` | `81 D7 04` | encoded | `04:D781` | `04:CFC8` | Calculate the contact point. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB9F

Ordinary weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 80:DBA1

Ordinary weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DBA1  16   8   LDA #$10D8        ; First slot at $10D8.
80:DBA4  16   8   TCD
80:DBA5  16   8   SEP #$30          ; Force byte A and indices on each iteration.
```

### 80:DBA7

Ordinary weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip inactive slots.
80:DBAB   8   8   JSR $DBEF         ; Call the snapshot path. On an effect attempt this can return with wide indices. The remaining stride logic does not index before the next SEP.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; A nonzero $1F25 routes through the restricted continuation.
80:DBB3   8   8   REP #$21
```

### 80:DBB5

Ordinary weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Step by $40 bytes.
80:DBB9  16   8   CMP #$1318        ; End before $1318. This pool has nine slots.
80:DBBC  16   8   BCC $80:DBA4
80:DBBE  16   8   SEP #$30
```

### 80:DBC0

Ordinary weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC0   8   8   RTS               ; Ordinary weapon scan.
```

### 80:DBC1

Restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 80:DBC3

Restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30          ; Reset the register widths.
```

### 80:DBC9

Restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC      ; Skip a zero activity byte.
80:DBCD   8   8   BPL $80:DBD4      ; A nonnegative active byte only reaches the eligibility check below.
80:DBCF   8   8   JSR $DBF9         ; Negative slots dispatch without snapshotting X or Y.
80:DBD2   8   8   BRA $80:DBDC
```

### 80:DBD4

Restricted fallback and stride.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Skip the shared service when +0E is nonnegative.
80:DBD8   8   8   JSL $02D636       ; Run the bounds and submission service without the controller.
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; A zero flag rejoins the ordinary continuation.
80:DBE1   8   8   REP #$21
```

### 80:DBE3

Restricted fallback and stride.

```asm
; Source    M   X   Instruction       Interpretation
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040        ; Same $40 stride and exclusive $1318 end.
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6
80:DBEC  16   8   SEP #$30
```

### 80:DBEE

Restricted fallback and stride.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEE   8   8   RTS               ; Restricted fallback and stride.
```

### 80:DBEF

Snapshot, clear submission and dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 80:DBF1

Snapshot, clear submission and dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Save prior integer X.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Save prior integer Y.
80:DBF9  16   8   SEP #$20          ; The restricted dispatch enters here directly.
```

### 80:DBFB

Snapshot, clear submission and dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear submission bit seven.
80:DBFF   8   8   LDA $0A           ; Double the slot ID to form a byte offset.
80:DC01   8   8   ASL A
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; ID three selects the word at $80:F7AE.
```

### 80:F803

Weapon three bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F803   8   8   JSL $018FA2       ; Call the bank $01 controller with byte registers.
80:F807   8   8   RTS               ; Return to the original scanner.
```

### 01:8FA2

Dispatch by even routine byte.

```asm
; Source    M   X   Instruction       Interpretation
01:8FA2   8   8   LDX $01           ; Use +01 without scaling.
01:8FA4   8   8   JSR ($8FA8,X)     ; Five words, indexed by 0,2,4,6,8. Each branch returns via RTS.
01:8FA7   8   8   RTL               ; Long return to the bridge.
```

### 01:8FB2

Initialize the charge.

```asm
; Source    M   X   Instruction       Interpretation
01:8FB2   8   8   LDA #$00
01:8FB4   8   8   JSL $04A556       ; Call the weapon resource gate with zero. This caller ignores its carry.
01:8FB8   8   8   LDA #$02
01:8FBA   8   8   STA $01           ; Set routine two without falling through into the active update.
01:8FBC   8   8   STA $30           ; Inhibit contact until preparation initializes.
01:8FBE   8   8   INC $0A55         ; Increment the charged-shot counter.
01:8FC1   8   8   LDA #$FF
01:8FC3   8   8   STA $10           ; Set +10 to $FF.
01:8FC5   8   8   STZ $37           ; Reset the effect sequence.
01:8FC7   8   8   LDA $09E9
01:8FCA   8   8   AND #$70
01:8FCC   8   8   ORA #$06
01:8FCE   8   8   STA $11           ; Copy bits 4 through 6 from $09E9 and set bits 1 and 2.
01:8FD0   8   8   JSL $018B99       ; Try to anchor both integer axes. No carry test follows this call.
01:8FD4   8   8   LDX $0B           ; Use the variant as a byte offset into the two-byte parameter table.
01:8FD6   8   8   LDA $B86F,X
01:8FD9   8   8   STA $31           ; Low parameter byte.
01:8FDB   8   8   LDA $B870,X
01:8FDE   8   8   STA $32           ; High parameter byte. At offsets 0 and 2 the pairs are $DC75 and $DDE5.
01:8FE0   8   8   TXA
01:8FE1   8   8   LSR A             ; Divide the offset by two for the separate selector list.
01:8FE2   8   8   TAX
01:8FE3   8   8   LDA $B873,X
01:8FE6   8   8   STA $16           ; Variants zero and two yield selectors $9E and $4E respectively.
01:8FE8   8   8   RTS
```

### 01:8FE9

Routine six resumes the prior running phase.

```asm
; Source    M   X   Instruction       Interpretation
01:8FE9   8   8   LDA #$02
01:8FEB   8   8   STA $01           ; Restore routine two without clearing +02 or +03.
01:8FED   8   8   STZ $30           ; Reopen contact and fall directly into running dispatch.
```

### 01:8FEF

Prepare or fly, then check eligibility.

```asm
; Source    M   X   Instruction       Interpretation
01:8FEF   8   8   LDX $02
01:8FF1   8   8   JSR ($901B,X)     ; Two subroutines selected by +02.
01:8FF4   8   8   JSL $04BCA2       ; Perform the shared update service after either phase.
01:8FF8   8   8   JSL $02D636       ; Refresh camera bounds and submission flags.
01:8FFC   8   8   LDA $0E
01:8FFE   8   8   BEQ $01:900E      ; A zero +0E schedules removal.
01:9000   8   8   LDA $09CB
01:9003   8   8   AND #$03
01:9005   8   8   BNE $01:9018      ; Skip the effect unless the low two bits of $09CB are zero.
01:9007   8   8   JSR $9105         ; Attempt the effect. Returns M8 X16 on all paths.
```

### 01:900A

Count attempted emissions.

```asm
; Source    M   X   Instruction       Interpretation
01:900A   8  16   INC $37           ; Increment once even if the budget or allocator rejected the request.
01:900C   8  16   BRA $01:9018      ; The indexed data has already been consumed. The hitbox tail does not use X.
```

### 01:900E

Offscreen transition.

```asm
; Source    M   X   Instruction       Interpretation
01:900E   8   8   LDA #$08
01:9010   8   8   STA $01           ; Select routine eight.
01:9012   8   8   LDA #$04
01:9014   8   8   STA $02           ; Set state four to bypass the impact wait.
01:9016   8   8   STA $30           ; Set contact inhibition to four and continue to the hitbox tail.
```

### 01:9018

Common running tail.

```asm
; Source    M   X   Instruction       Interpretation
01:9018   8   8   JMP $90F1         ; Jump to the hitbox update with M8. X can be 8 or 16.
```

### 01:901F

Prepare while attached to the gun.

```asm
; Source    M   X   Instruction       Interpretation
01:901F   8   8   LDX $03
01:9021   8   8   BNE $01:902D      ; Skip initialization after the first preparation visit.
01:9023   8   8   INC $03           ; Set the one-time latch.
01:9025   8   8   STZ $30           ; Allow contact.
01:9027   8   8   LDA #$00
01:9029   8   8   JSL $04B967       ; Select script zero. For variant zero the first count is two and its flags are clear.
01:902D   8   8   LDA $0F
01:902F   8   8   BPL $01:9037      ; Test the current marker before decrementing the timer.
01:9031   8   8   LDA #$02
01:9033   8   8   STA $02           ; A negative marker selects flight for the next visit.
01:9035   8   8   STZ $03           ; Reset the latch for that phase.
01:9037   8   8   JSL $04B94A       ; Tick even on the first and last preparation visits.
01:903B   8   8   JSL $018B99       ; Refresh gun position after the tick, including the visit that selected flight.
01:903F   8   8   RTS
```

### 01:9040

Initialize flight without displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:9040   8   8   LDX $03
01:9042   8   8   BNE $01:905F      ; Already initialized goes directly to motion.
01:9044   8   8   INC $03           ; Latch the launch.
01:9046   8   8   STZ $30           ; Permit contact.
01:9048   8   8   REP #$21
```

### 01:904A

Initialize flight without displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:904A  16   8   LDA #$0800
01:904D  16   8   BIT $10           ; A word BIT at +10 places bit six of +11 in V.
01:904F  16   8   BVS $01:9054      ; Keep positive $0800 if set, else choose $F800.
01:9051  16   8   LDA #$F800
01:9054  16   8   STA $1A           ; Store signed 8.8 horizontal velocity.
01:9056  16   8   SEP #$20
```

### 01:9058

Initialize flight without displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:9058   8   8   LDA #$01
01:905A   8   8   JSL $04B967       ; Select script one.
01:905E   8   8   RTS               ; No move and no timer decrement on this visit.
```

### 01:905F

Subsequent flight.

```asm
; Source    M   X   Instruction       Interpretation
01:905F   8   8   JSL $02D7F3       ; Move horizontally by signed velocity.
01:9063   8   8   JSL $04B94A       ; Tick after displacement.
01:9067   8   8   RTS
```

### 01:9068

Routine eight state selection.

```asm
; Source    M   X   Instruction       Interpretation
01:9068   8   8   LDX $02
01:906A   8   8   JMP ($906D,X)     ; Use the raw even state to choose impact, wait or retirement.
```

### 01:9073

Enter a surviving impact.

```asm
; Source    M   X   Instruction       Interpretation
01:9073   8   8   REP #$30          ; Select 16-bit accumulator and 16-bit indices.
```

### 01:9075

Enter a surviving impact.

```asm
; Source    M   X   Instruction       Interpretation
01:9075  16  16   LDA $33
01:9077  16  16   STA $05           ; Copy integer contact X without touching the fraction.
01:9079  16  16   LDA $35
01:907B  16  16   STA $08           ; Copy integer contact Y.
01:907D  16  16   SEP #$30
```

### 01:907F

Enter a surviving impact.

```asm
; Source    M   X   Instruction       Interpretation
01:907F   8   8   INC $30           ; Increment the contact inhibitor again.
01:9081   8   8   LDA #$02
01:9083   8   8   STA $02           ; Advance to the wait.
01:9085   8   8   JSL $02D636       ; Run camera service before script selection.
01:9089   8   8   LDA #$02
01:908B   8   8   JSL $04B967       ; Select script two without ticking it on entry.
01:908F   8   8   JSL $04BCA2       ; Run shared update.
01:9093   8   8   RTS
```

### 01:9094

Wait for the impact marker.

```asm
; Source    M   X   Instruction       Interpretation
01:9094   8   8   LDA $0F
01:9096   8   8   BPL $01:909C      ; Observe flags before this update's tick.
01:9098   8   8   LDA #$04
01:909A   8   8   STA $02           ; Negative flags schedule retirement on the next dispatch.
01:909C   8   8   JSL $02D636       ; Camera service still runs on the marker visit.
01:90A0   8   8   JSL $04BCA2
01:90A4   8   8   JSL $04B94A       ; Tick even when state was just changed to four. For variant zero this is visit six including entry, with release on seven.
01:90A8   8   8   RTS
```

### 01:90A9

Retire the weapon.

```asm
; Source    M   X   Instruction       Interpretation
01:90A9   8   8   DEC $0A0D         ; Decrement the active player-shot count.
01:90AC   8   8   DEC $0A55         ; Decrement the charged count.
01:90AF   8   8   JSL $02D933       ; Clear four local words through the shared reset.
01:90B3   8   8   RTS
```

### 01:90B4

Routine four, reflected impact.

```asm
; Source    M   X   Instruction       Interpretation
01:90B4   8   8   LDX $02
01:90B6   8   8   JSR ($90C2,X)     ; Dispatch by state.
01:90B9   8   8   JSL $04BCA2       ; Both states return here for shared update.
01:90BD   8   8   JSL $02D636       ; Camera service follows. No jump to $90F1.
01:90C1   8   8   RTS
```

### 01:90C6

Initialize reflected impact.

```asm
; Source    M   X   Instruction       Interpretation
01:90C6   8   8   REP #$30          ; Select 16-bit accumulator and 16-bit indices.
```

### 01:90C8

Initialize reflected impact.

```asm
; Source    M   X   Instruction       Interpretation
01:90C8  16  16   LDA $33
01:90CA  16  16   STA $05           ; Copy integer impact X.
01:90CC  16  16   LDA $35
01:90CE  16  16   STA $08           ; Copy integer impact Y.
01:90D0  16  16   SEP #$30
```

### 01:90D2

Initialize reflected impact.

```asm
; Source    M   X   Instruction       Interpretation
01:90D2   8   8   LDA #$02
01:90D4   8   8   STA $02           ; Set wait state.
01:90D6   8   8   INC $30           ; Inhibit further contact.
01:90D8   8   8   LDA #$03
01:90DA   8   8   JSL $04B967       ; Select script three without ticking.
01:90DE   8   8   RTS
```

### 01:90DF

Wait for the reflection marker.

```asm
; Source    M   X   Instruction       Interpretation
01:90DF   8   8   LDA $0F
01:90E1   8   8   BPL $01:90EC      ; Only a nonnegative marker takes the tick path.
01:90E3   8   8   LDA #$08
01:90E5   8   8   STA $01           ; A terminal marker switches to routine eight.
01:90E7   8   8   LDA #$04
01:90E9   8   8   STA $02           ; State four bypasses the other impact animation. For variant zero this occurs on visit twelve, with release on thirteen.
01:90EB   8   8   RTS
```

### 01:90EC

Reflection tick.

```asm
; Source    M   X   Instruction       Interpretation
01:90EC   8   8   JSL $04B94A       ; Advance only while the marker is clear.
01:90F0   8   8   RTS
```

### 01:90F1

Publish the running collision box.

```asm
; Source    M   X   Instruction       Interpretation
01:90F1   8   8   REP #$21          ; Select 16-bit accumulator and 8-bit indices.
```

### 01:90F3

Publish the running collision box.

```asm
; Source    M   X   Instruction       Interpretation
01:90F3  16   8   LDA $0F           ; Read the word at +0F, then preserve only the low nibble.
01:90F5  16   8   AND #$000F
01:90F8  16   8   ASL A             ; Multiply by four for the box stride.
01:90F9  16   8   ASL A
01:90FA  16   8   ADC #$B867        ; Add the $B867 base. The largest shifted index is $003C.
01:90FD  16   8   STA $20           ; Store a data-bank offset. This path is absent during routine four and routine eight.
01:90FF  16   8   SEP #$20
```

### 01:9101

Publish the running collision box.

```asm
; Source    M   X   Instruction       Interpretation
01:9101   8   8   RTS               ; Publish the running collision box.
```

### 01:9105

Try to allocate a small effect.

```asm
; Source    M   X   Instruction       Interpretation
01:9105   8   8   REP #$10          ; Select 8-bit accumulator and 16-bit indices.
```

### 01:9107

Try to allocate a small effect.

```asm
; Source    M   X   Instruction       Interpretation
01:9107   8  16   LDA $0A82
01:910A   8  16   CMP #$10
01:910C   8  16   BPL $01:9140      ; BPL uses N after an eight-bit compare, so $10 through $8F skip allocation. This is not a general unsigned threshold.
01:910E   8  16   JSL $02D859       ; Allocate from the separate $1818 pool.
01:9112   8  16   BNE $01:9140      ; No free record skips all child writes.
01:9114   8  16   LDA #$88
01:9116   8  16   STA $0000,X       ; Set activity to $88.
01:9119   8  16   LDA #$34
01:911B   8  16   STA $000A,X       ; Family one effect ID $34.
01:911E   8  16   LDA $11
01:9120   8  16   STA $0011,X       ; Inherit orientation bits.
01:9123   8  16   LDA $37
01:9125   8  16   STA $000B,X       ; Use the sequence byte before the parent's increment.
01:9128   8  16   LDA $18
01:912A   8  16   STA $0018,X       ; Inherit +18.
01:912D   8  16   STZ $0010,X       ; Clear the child's +10.
01:9130   8  16   REP #$20
```

### 01:9132

Try to allocate a small effect.

```asm
; Source    M   X   Instruction       Interpretation
01:9132  16  16   TDC
01:9133  16  16   STA $000C,X       ; Parent reference is the current direct-page address.
01:9136  16  16   LDA $05
01:9138  16  16   STA $0005,X       ; Copy integer X.
01:913B  16  16   LDA $08
01:913D  16  16   STA $0008,X       ; Copy integer Y.
```

### 01:9140

Effect return.

```asm
; Source    M   X   Instruction       Interpretation
01:9140  16  16   SEP #$20          ; M8 on either rejection, M16 after success. SEP sets byte A and leaves X wide.
```

### 01:9142

Effect return.

```asm
; Source    M   X   Instruction       Interpretation
01:9142   8  16   RTS               ; Effect return.
```

### 04:A44A

Player firing path.

```asm
; Source    M   X   Instruction       Interpretation
04:A44A   8   8   JSL $02D8C4       ; Request a weapon slot. The allocator returns M8 X16.
```

### 04:A44E

Select and activate a weapon.

```asm
; Source    M   X   Instruction       Interpretation
04:A44E   8  16   BNE $04:A4C5      ; No free slot exits before selection.
04:A450   8  16   JSR $A4CA         ; Use the charge and character to look up the shot.
04:A453   8  16   BEQ $04:A4C5      ; Skip on the returned zero flag. TYX on the normal selection exit sets flags from the slot address, not the ID byte.
04:A455   8  16   INC A
04:A456   8  16   STA $1F1E         ; Publish ID plus one.
04:A459   8  16   JSR $B829         ; Request feedback while preserving the slot index.
04:A45C   8  16   BIT $87
04:A45E   8  16   BVC $04:A470
04:A460   8  16   LDA #$40
04:A462   8  16   TRB $87
04:A464   8  16   LDA $33
04:A466   8  16   CMP #$12
04:A468   8  16   BEQ $04:A470
04:A46A   8  16   LDA #$03
04:A46C   8  16   JSL $01802B       ; Conditional feedback request only.
04:A470   8  16   LDA $3D
04:A472   8  16   BNE $04:A4C5      ; Nonzero +3D suppresses activation.
04:A474   8  16   INC $35           ; Increment the player count.
04:A476   8  16   INC $0000,X       ; Activate the allocated slot.
04:A479   8  16   STZ $0018,X
04:A47C   8  16   LDA $59
04:A47E   8  16   BEQ $04:A485
04:A480   8  16   LDA $A9
04:A482   8  16   STA $0018,X       ; Charged shots inherit the player's +A9.
04:A485   8  16   LDY #$0000
04:A488   8  16   LDA $33
04:A48A   8  16   BNE $04:A48E      ; A nonzero +33 keeps the variant zero.
04:A48C   8  16   LDY $B6
04:A48E   8  16   TYA
04:A48F   8  16   STA $000B,X       ; For a basic shot, use the low byte of the player's +B6.
```

### 04:A4C5

Common firing exit.

```asm
; Source    M   X   Instruction       Interpretation
04:A4C5   8  16   SEP #$10          ; Select 8-bit accumulator and 8-bit indices.
```

### 04:A4C7

Common firing exit.

```asm
; Source    M   X   Instruction       Interpretation
04:A4C7   8   8   STZ $59           ; Clear the charge selector.
04:A4C9   8   8   RTS
```

### 04:A4CA

Selection gates.

```asm
; Source    M   X   Instruction       Interpretation
04:A4CA   8  16   LDA $59
04:A4CC   8  16   BEQ $04:A4F7      ; A zero selector proceeds directly.
04:A4CE   8  16   CMP #$01
04:A4D0   8  16   BEQ $04:A4F7      ; Selector one also proceeds.
04:A4D2   8  16   LDA $33
04:A4D4   8  16   BEQ $04:A4F7      ; Player +33 zero selects the basic path.
04:A4D6   8  16   CMP #$04
04:A4D8   8  16   BEQ $04:A4F0
04:A4DA   8  16   CMP #$10
04:A4DC   8  16   BEQ $04:A4F0
04:A4DE   8  16   CMP #$06
04:A4E0   8  16   BEQ $04:A4F3
04:A4E2   8  16   CMP #$12
04:A4E4   8  16   BEQ $04:A4F3
04:A4E6   8  16   LDA $35
04:A4E8   8  16   BNE $04:A4F0      ; Other weapon cases can reject while a slot is active.
04:A4EA   8  16   LDA $7D
04:A4EC   8  16   ORA $AA
04:A4EE   8  16   BEQ $04:A4F7
04:A4F0   8  16   LDA #$00          ; Return with Z set on rejection.
04:A4F2   8  16   RTS
```

### 04:A4F3

Resolve the player shot directory.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F3   8  16   LDA $3C
04:A4F5   8  16   BNE $04:A4F0      ; Selected special cases also reject nonzero +3C.
04:A4F7   8  16   TXY               ; Preserve the allocated index in Y.
04:A4F8   8  16   LDA $B6
04:A4FA   8  16   ASL A
04:A4FB   8  16   ASL A
04:A4FC   8  16   STA $0006         ; Store four times +B6 as a byte.
04:A4FF   8  16   LDA $59
04:A501   8  16   LSR A
04:A502   8  16   CLC
04:A503   8  16   ADC $0006
04:A506   8  16   TAX
04:A507   8  16   LDA $B336,X       ; Read one byte at $06:B336 plus 4*(+B6) plus floor((+59)/2). For +B6 zero and +59 four the result is three.
04:A50A   8  16   STA $000A,Y       ; Write the ID to the prospective slot.
04:A50D   8  16   BNE $04:A51C      ; ID three skips the possible ID-zero replacement.
04:A50F   8  16   LDA $55
04:A511   8  16   BEQ $04:A51C
04:A513   8  16   LDA $63
04:A515   8  16   BNE $04:A51C
04:A517   8  16   LDA #$06
04:A519   8  16   STA $000A,Y
04:A51C   8  16   LDA #$00
04:A51E   8  16   STA $0012,Y
04:A521   8  16   LDA $33
04:A523   8  16   BEQ $04:A54A      ; With +33 zero the basic ID survives.
04:A525   8  16   SEP #$20
04:A527   8  16   LDA $AC
04:A529   8  16   BIT #$08
04:A52B   8  16   BNE $04:A534
04:A52D   8  16   LDA $59
04:A52F   8  16   JSR $A55A
04:A532   8  16   BCS $04:A553
04:A534   8  16   LDA $33
04:A536   8  16   CMP #$12
04:A538   8  16   BEQ $04:A54A
04:A53A   8  16   LDA $33
04:A53C   8  16   LSR A
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004
04:A541   8  16   TAX
04:A542   8  16   LDA $B38B,X
04:A545   8  16   BMI $04:A553
04:A547   8  16   STA $000A,Y       ; A special weapon can replace the preliminary choice.
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y
04:A54F   8  16   LDA $000A,Y       ; Return the final ID in A.
04:A552   8  16   TYX               ; Restore the slot in X.
04:A553   8  16   SEP #$20
04:A555   8  16   RTS
```

### 04:94C5

Ground second-shot opportunity.

```asm
; Source    M   X   Instruction       Interpretation
04:94C5   8   8   BIT $0F           ; Test player +0F bit six.
04:94C7   8   8   BVC $04:94DC      ; Skip if clear.
04:94C9   8   8   JSL $02D8C4       ; Allocate from the weapon pool.
```

### 04:94CD

Ground second-shot success path.

```asm
; Source    M   X   Instruction       Interpretation
04:94CD   8  16   BNE $04:94DC      ; A failed request bypasses emission.
04:94CF   8  16   JSR $9CA6         ; Call the stored-shot selector.
04:94D2   8  16   LDA #$6C
04:94D4   8  16   STA $003C,X       ; Store a path-dependent +3C value.
04:94D7   8  16   STA $1F44
04:94DA   8  16   SEP #$10
```

### 04:9AF0

Air second-shot opportunity.

```asm
; Source    M   X   Instruction       Interpretation
04:9AF0   8   8   BIT $0F           ; Test player +0F bit six.
04:9AF2   8   8   BVC $04:9B0B      ; Skip if clear.
04:9AF4   8   8   JSL $02D8C4       ; Allocate from the weapon pool.
```

### 04:9AF8

Air second-shot success path.

```asm
; Source    M   X   Instruction       Interpretation
04:9AF8   8  16   BNE $04:9B0B      ; A failed request bypasses emission.
04:9AFA   8  16   JSR $9CA6         ; Call the stored-shot selector.
04:9AFD   8  16   LDA #$08
04:9AFF   8  16   TSB $A5
04:9B01   8  16   LDA #$92
04:9B03   8  16   STA $003C,X       ; Store a path-dependent +3C value.
04:9B06   8  16   STA $1F44
04:9B09   8  16   SEP #$10
```

### 04:9CA6

Second stored-shot selector.

```asm
; Source    M   X   Instruction       Interpretation
04:9CA6   8  16   STZ $0018,X
04:9CA9   8  16   STZ $90
04:9CAB   8  16   LDA #$04
04:9CAD   8  16   STA $0012,X       ; Use submission selector four.
04:9CB0   8  16   LDA #$00
04:9CB2   8  16   XBA               ; Clear the accumulator high byte before forming a wide Y index.
04:9CB3   8  16   LDA $B6
04:9CB5   8  16   ASL A
04:9CB6   8  16   CLC
04:9CB7   8  16   ADC $8F
04:9CB9   8  16   AND #$FF
04:9CBB   8  16   TAY
04:9CBC   8  16   LDA $B3FC,Y       ; Read $06:B3FC plus twice player +B6 plus stored selector +8F. At +B6 zero and +8F two this gives three.
04:9CBF   8  16   STA $000A,X       ; Write the chosen ID.
04:9CC2   8  16   INC A
04:9CC3   8  16   STA $1F1E
04:9CC6   8  16   STZ $8F           ; Consume the stored selector.
04:9CC8   8  16   JSR $AD88
04:9CCB   8  16   LDA $B6
04:9CCD   8  16   STA $000B,X       ; Copy the character variant.
04:9CD0   8  16   LDA #$05
04:9CD2   8  16   JSL $01802B       ; Feedback request.
04:9CD6   8  16   INC $0000,X       ; Activate after the selector has been consumed.
04:9CD9   8  16   INC $35           ; Increment active shots.
04:9CDB   8  16   RTS
```

### 02:D8C4

Weapon-slot allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30          ; Select 16-bit accumulator and 16-bit indices.
```

### 02:D8C6

Weapon-slot allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C6  16  16   LDX #$10D8        ; Search from $10D8.
02:D8C9  16  16   LDA $0000,X
02:D8CC  16  16   BEQ $02:D8C1      ; An empty leading word goes to the shared success return.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Advance $40.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; End before $1318.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
```

### 02:D8DB

Weapon-slot allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DB   8  16   LDA #$01          ; Return one with Z clear if no slot remains.
02:D8DD   8  16   RTL
```

### 02:D859

Small effect allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30          ; Select 16-bit accumulator and 16-bit indices.
```

### 02:D85B

Small effect allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D85B  16  16   LDX #$1818        ; Search $1818 onward.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; Free leading word.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Use stride $20.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Stop before $1D18.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
```

### 02:D870

Small effect allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D870   8  16   LDA #$01          ; Failure returns one.
02:D872   8  16   RTL
```

### 02:D8C1

Both allocators return success here.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z, select byte A and keep the 16-bit X slot address.
```

### 02:D8C3

Both allocators return success here.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C3   8  16   RTL               ; Both allocators return success here.
```

### 01:8B99

Gun-position wrapper.

```asm
; Source    M   X   Instruction       Interpretation
01:8B99   8   8   STZ $0004         ; Clear absolute scratch $0004 so the Y write is enabled.
01:8B9C   8   8   JSR $8BA0         ; Attempt the shared anchor lookup.
01:8B9F   8   8   RTL
```

### 01:8BA0

Move the direct page and select the alternate lookup.

```asm
; Source    M   X   Instruction       Interpretation
01:8BA0   8   8   PHD               ; Preserve the weapon D.
01:8BA1   8   8   REP #$30
```

### 01:8BA3

Move the direct page and select the alternate lookup.

```asm
; Source    M   X   Instruction       Interpretation
01:8BA3  16  16   TDC
01:8BA4  16  16   TAX               ; Keep the slot address in X.
01:8BA5  16  16   LDA #$0000
01:8BA8  16  16   TCD               ; Switch D to zero to access absolute scratch.
01:8BA9  16  16   LDA $0A8E
01:8BAC  16  16   AND #$00FF
01:8BAF  16  16   BEQ $01:8BC4      ; Low byte of $0A8E zero selects the other lookup.
01:8BB1  16  16   LDA #$0039
01:8BB4  16  16   STA $12
01:8BB6  16  16   STA $16
01:8BB8  16  16   LDA #$9161
01:8BBB  16  16   STA $10
01:8BBD  16  16   LDA #$91D9        ; Alternate long pointers use $39:9161 and $39:91D9.
01:8BC0  16  16   STA $14
01:8BC2  16  16   BRA $01:8BD5
```

### 01:8BC4

Build and read the default lookup.

```asm
; Source    M   X   Instruction       Interpretation
01:8BC4  16  16   LDA #$0039
01:8BC7  16  16   STA $12
01:8BC9  16  16   STA $16
01:8BCB  16  16   LDA #$9000        ; Assemble $39:9000 and $39:9064 in scratch.
01:8BCE  16  16   STA $10
01:8BD0  16  16   LDA #$9064
01:8BD3  16  16   STA $14
01:8BD5  16  16   LDA $09EF
01:8BD8  16  16   AND #$007F        ; Index by the low seven bits of the player image.
01:8BDB  16  16   TAY
01:8BDC  16  16   LDA [$10],Y       ; Take the low byte of the indexed word.
01:8BDE  16  16   AND #$00FF
01:8BE1  16  16   TAY
01:8BE2  16  16   BNE $01:8BE7      ; A nonzero offset proceeds to the signed pair.
01:8BE4  16  16   SEC               ; Zero offset returns carry set with integer positions untouched.
01:8BE5  16  16   BRA $01:8C20
```

### 01:8BE7

Apply signed Y and X offsets.

```asm
; Source    M   X   Instruction       Interpretation
01:8BE7  16  16   LDA [$14],Y
01:8BE9  16  16   AND #$00FF
01:8BEC  16  16   BIT #$0080
01:8BEF  16  16   BEQ $01:8BF4
01:8BF1  16  16   ORA #$FF00        ; Sign-extend Y.
01:8BF4  16  16   STA $02
01:8BF6  16  16   BIT $03           ; Word BIT at scratch $03 tests bit seven of $04, cleared in the wrapper.
01:8BF8  16  16   BMI $01:8C01
01:8BFA  16  16   CLC
01:8BFB  16  16   ADC $09E0
01:8BFE  16  16   STA $0008,X       ; Write Y to the integer word only.
01:8C01  16  16   INY
01:8C02  16  16   LDA [$14],Y       ; The next byte is X.
01:8C04  16  16   AND #$00FF
01:8C07  16  16   BIT #$0080
01:8C0A  16  16   BEQ $01:8C0F
01:8C0C  16  16   ORA #$FF00
01:8C0F  16  16   BIT $0010,X       ; Bit six of weapon +11 selects sign reversal.
01:8C12  16  16   BVC $01:8C18
01:8C14  16  16   EOR #$FFFF
01:8C17  16  16   INC A
01:8C18  16  16   CLC
01:8C19  16  16   ADC $09DD
01:8C1C  16  16   STA $0005,X       ; Write X to the integer word only.
01:8C1F  16  16   CLC               ; Success clears carry.
01:8C20  16  16   SEP #$30
```

### 01:8C22

Apply signed Y and X offsets.

```asm
; Source    M   X   Instruction       Interpretation
01:8C22   8   8   PLD               ; Restore weapon D.
01:8C23   8   8   RTS
```

### 02:D7F3

Signed horizontal motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP
02:D7F4   8   8   REP #$21          ; Select 16-bit accumulator and 8-bit indices.
```

### 02:D7F6

Signed horizontal motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F6  16   8   LDA $04
02:D7F8  16   8   ADC $1A           ; Add velocity to the X fraction and low integer byte.
02:D7FA  16   8   STA $04
02:D7FC  16   8   SEP #$20
```

### 02:D7FE

Signed horizontal motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D7FE   8   8   BIT $1B           ; BIT tests the velocity sign while preserving carry.
02:D800   8   8   BMI $02:D80A
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00          ; Propagate carry for nonnegative velocity.
02:D806   8   8   STA $06
02:D808   8   8   PLP               ; Restore entry flags.
```

### 02:D809

Positive displacement exit.

```asm
; Source    M   X   Instruction       Interpretation
02:D809   8   8   RTL               ; Positive displacement exit.
```

### 02:D80A

Negative displacement extension.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06
02:D80C   8   8   ADC #$FF          ; Add $FF plus carry to the high integer byte.
02:D80E   8   8   STA $06
02:D810   8   8   PLP
```

### 02:D811

Negative displacement exit.

```asm
; Source    M   X   Instruction       Interpretation
02:D811   8   8   RTL               ; Negative displacement exit.
```

### 02:D636

Unsigned camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 02:D638

Unsigned camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Subtract camera X.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject if (integer X - camera X + 32) modulo 65536 is at least 320.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept if the analogous Y expression is below 288.
02:D656  16   8   SEP #$20
```

### 02:D658

Unsigned camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
02:D658   8   8   STZ $0E           ; Outside either limit, +0E becomes zero.
02:D65A   8   8   RTL
```

### 02:D65B

Eligible shot.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20          ; Select 8-bit accumulator and 8-bit indices.
```

### 02:D65D

Eligible shot.

```asm
; Source    M   X   Instruction       Interpretation
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set +0E to $81.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; Negative +12 uses $0A instead.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Tail-dispatch by the submission selector.
```

### 02:D933

Weapon slot reset.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 02:D935

Weapon slot reset.

```asm
; Source    M   X   Instruction       Interpretation
02:D935  16   8   STZ $00           ; Clear activity and routine.
02:D937  16   8   STZ $02           ; Clear both phase bytes.
02:D939  16   8   STZ $0E           ; Clear submission and marker flags.
02:D93B  16   8   STZ $2C           ; Clear +2C and +2D. This is not a full-slot clear.
02:D93D  16   8   SEP #$20
```

### 02:D93F

Weapon slot reset.

```asm
; Source    M   X   Instruction       Interpretation
02:D93F   8   8   RTL               ; Weapon slot reset.
```

### 04:B94A

Tick the current control script.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13           ; Pre-decrement the duration byte.
04:B950   8   8   BNE $04:B9AF      ; Keep the same entry unless the result reaches zero.
04:B952   8   8   LDA #$3F
04:B954   8   8   PHA
04:B955   8   8   PLB
04:B956   8   8   REP #$21
```

### 04:B958

Tick the current control script.

```asm
; Source    M   X   Instruction       Interpretation
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003        ; Each control record occupies three bytes.
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; Nonnegative flags advance sequentially.
04:B961  16   8   STA $14
04:B963  16   8   ADC ($14)         ; Negative flags use the next relative word.
04:B965  16   8   BRA $04:B998
```

### 04:B967

Select a control script.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP
04:B968   8   8   PHB
04:B969   8   8   REP #$30          ; Select 16-bit accumulator and 16-bit indices.
```

### 04:B96B

Select a control script.

```asm
; Source    M   X   Instruction       Interpretation
04:B96B  16  16   STA $000E         ; Save the requested selector in scratch.
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF
04:B973  16  16   STA $000C
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C         ; Triple the low byte of +16 for a 24-bit pointer directory.
04:B97B  16  16   TAX
04:B97C  16  16   LDA $3F8000,X     ; Selector $9E reads a word at $3F:81DA.
04:B980  16  16   STA $14
04:B982  16  16   SEP #$20
```

### 04:B984

Select a control script.

```asm
; Source    M   X   Instruction       Interpretation
04:B984   8  16   LDA $3F8002,X     ; Its third byte provides the data bank.
04:B988   8  16   PHA
04:B989   8  16   PLB
04:B98A   8  16   REP #$20
```

### 04:B98C

Select a control script.

```asm
; Source    M   X   Instruction       Interpretation
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF
04:B992  16  16   ASL A             ; Double the script selector.
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y       ; Index the two-byte relative offsets.
04:B996  16  16   ADC $14           ; Add the directory base. Variant zero resolves to $3F:D3A8, D3B0, D3BB or D3C6 for selectors zero through three.
```

### 04:B998

Load the next control record.

```asm
; Source    M   X   Instruction       Interpretation
04:B998  16  16   STA $14           ; Store the new offset. The tick path enters with X8 and the selector path with X16.
04:B99A  16  16   SEP #$30
```

### 04:B99C

Load the next control record.

```asm
; Source    M   X   Instruction       Interpretation
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Copy the duration.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Copy the marker flags.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Set the pending-update bit.
04:B9AF   8   8   PLB
04:B9B0   8   8   PLP               ; Restore caller flags.
```

### 04:B9B1

Script helper return to the byte-width shot code.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; Script helper return to the byte-width shot code.
```

### 04:CB90

Receiver scan eligibility.

```asm
; Source    M   X   Instruction       Interpretation
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Nonzero weapon +30 rejects contact.
```

### 04:CC64

Read the projectile box pointer.

```asm
; Source    M   X   Instruction       Interpretation
04:CC64   8  16   LDY $0020,X       ; Load the weapon's data-bank hitbox offset.
04:CC67   8  16   BNE $04:CC6C      ; A nonzero box continues the overlap test.
04:CC69   8  16   PLY
04:CC6A   8  16   CLC
04:CC6B   8  16   RTL
```

### 04:CF38

Receiver damage and surviving hit.

```asm
; Source    M   X   Instruction       Interpretation
04:CF38   8  16   LDA $27
04:CF3A   8  16   AND #$7F
04:CF3C   8  16   SEC
04:CF3D   8  16   SBC $E4A5,Y       ; Subtract the selected damage from masked HP.
04:CF40   8  16   BMI $04:CF5C      ; A negative result goes to the lethal branch.
04:CF42   8  16   BEQ $04:CF5C      ; Exactly zero is also lethal.
04:CF44   8  16   STA $27
04:CF46   8  16   LDA #$20
04:CF48   8  16   JSL $018000
04:CF4C   8  16   LDA #$08
04:CF4E   8  16   STA $0001,X       ; Set projectile routine eight.
04:CF51   8  16   STZ $0002,X       ; Clear state.
04:CF54   8  16   STZ $0003,X       ; Clear latch.
04:CF57   8  16   INC $0030,X       ; Immediately inhibit contact.
04:CF5A   8  16   BRA $04:CF6A
```

### 04:CF5C

Lethal result.

```asm
; Source    M   X   Instruction       Interpretation
04:CF5C   8  16   STZ $27           ; Zero receiver HP.
04:CF5E   8  16   LDA #$06
04:CF60   8  16   STA $0001,X       ; Set routine six without resetting weapon state.
04:CF63   8  16   LDA #$FF
04:CF65   8  16   STA $0004
04:CF68   8  16   BRA $04:CF9F
```

### 04:CFBF

Record the point of impact.

```asm
; Source    M   X   Instruction       Interpretation
04:CFBF   8  16   LDA $0004
04:CFC2   8  16   PHA
04:CFC3   8  16   LDA $0005
04:CFC6   8  16   PHA
04:CFC7   8  16   PHX
04:CFC8   8  16   JSL $04D781       ; Calculate the contact position.
04:CFCC   8  16   PLX
04:CFCD   8  16   REP #$20
```

### 04:CFCF

Record the point of impact.

```asm
; Source    M   X   Instruction       Interpretation
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X       ; Store X on the selected weapon.
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X       ; Store Y before byte-width restoration.
04:CFDB  16  16   SEP #$30
```

### 04:CFDD

Record the point of impact.

```asm
; Source    M   X   Instruction       Interpretation
04:CFDD   8   8   PLA               ; Record the point of impact.
04:CFDE   8   8   BEQ $04:CFE2
04:CFE0   8   8   SEP #$40
04:CFE2   8   8   PLA
04:CFE3   8   8   RTL
```

### 04:CFEC

Reflection selection.

```asm
; Source    M   X   Instruction       Interpretation
04:CFEC   8  16   LDX $0000
04:CFEF   8  16   LDA #$04
04:CFF1   8  16   STA $0001,X       ; Select weapon routine four.
04:CFF4   8  16   STZ $0002,X       ; Clear +02 only.
04:CFF7   8  16   LDA $000A,X
04:CFFA   8  16   CMP #$12
04:CFFC   8  16   BEQ $04:D007      ; ID three does not take the ID $12 exception.
04:CFFE   8  16   INC $0030,X       ; Increment contact inhibition.
04:D001   8  16   LDA #$2A
04:D003   8  16   JSL $018000
04:D007   8  16   STZ $0004
04:D00A   8  16   INC $0005
04:D00D   8  16   RTS
```

## Sources

- `tools/parity/extract_x3_buster.py`
- `docs/parity/x3-basic-buster-source.json`
- `docs/development/player-armors.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `XSharp/Engine/Players/X3BusterControl.cs`
- `tools/parity/native_dispatch.py`

## Open questions

- Callback counts come from static control flow and the duration/flag pairs for +0B zero. They assume regular dispatch, no collision or competing writer, and no freeze. Player input timing, skipped passes, transformations, other variants and first display timing require separate tests.
- Program-bank tables resolve independently of DB. The absolute indexed data reads assume the established $06 data bank. The special-weapon rewrite, other character settings, orb interaction, exceptional damage handlers and the producer of every possible selector were not exhaustively traced.
- X3BusterControl.Step implements the first-flight pause. Its impact branch also calls UpdateChargedHitbox, whereas the native +20 store is in the running path only. For +0B zero, selector two carries low nibble one and can produce $B86B in managed state while a native shot entering from $B867 retains its prior pointer locally. The slot is normally inhibited on this path. External writes, caller timing and any observable consequence were not established. No end-to-end parity or emulator result is claimed.
