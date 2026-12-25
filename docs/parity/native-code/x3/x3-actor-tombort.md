# X3 — Tombort flight, wing slots and volley release

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The $1F body owns two $1E effects and produces both modes of projectile $0F. The stage 08 pointer at $3C:CE5B selects the $3C:EC8D stream. Nine matching records lie between $3C:EC96 and $3C:EF6D. All have placement zero, also confirmed in the packaged events. The two wing handles at +$39 and +$3B are distinct from the shared link at +$3E. While live, its low byte is drawn from $18,$38,$58,$78,$98,$B8,$D8,$F8 by slot alignment. The effect tests that byte for zero or one, so its separate-motion branch cannot result from a normal Tombort allocation. The body submits both effects before its action. The effect updates also submit before copying the latest coordinates. Slot passes select M8 and X8 and use D as the current slot. Absolute table references use the normal DBR $06 context established at $00:8038..803B. The body occupies a $40-byte record from $0D18 to the exclusive limit $10D8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body direct page | +$01 | 1 | Even byte offset into the six-word primary state table. $02 runs the active pass and $04 handles both kinds of exit. | `07:D82C`, `07:D848`, `07:D92D`, `07:D934` |
| Body direct page | +$02 | 1 | Action offset during state two. During state four a nonzero value suppresses defeat processing. | `07:D903`, `07:D92F`, `07:D936`, `07:D972`, `07:DA3E`, `07:DA7C` |
| Body direct page | +$03 | 1 | Nonzero after detachment. Suppresses loose parts at final defeat. | `07:D84A`, `07:D95F`, `07:D998` |
| Body direct page | +$0B | 1 | Raw index at $06:C165. The known entries 0, 1 and 2 are $40, $30 and $20 ticks. Adjacent bytes at $C168 are muzzle offsets. | `07:D9E2`, `07:D9E4`, `07:DA73`, `07:DA75` |
| Body direct page | +$1A..$1D | 4 | Signed 8.8 X and Y words. X is added and Y subtracted. The horizontal reversal is exact and the vertical reversal uses a complement alone. | `07:D87C`, `07:D87E`, `07:D9F0`, `07:D9F3`, `07:DA54`, `07:DA55`, `07:DA6F` |
| Body direct page | +$20 | 2 | Contact record pointer $C15B in bank $06. The two five-byte groups repeat offsets (+2,+1), radii (22,8) and a trailing zero. | `07:D880`, `07:D883`, `07:D8FD` |
| Body direct page | +$35 | 1 | Most recent shot count sampled during flight. Hover and volley preserve it. | `07:D84E`, `07:D9CE`, `07:D9D4`, `07:DA09` |
| Body direct page | +$36 | 1 | Shared countdown. Hover starts at 96. Flight uses a placement-dependent value. Firing pauses this byte. | `07:D85E`, `07:D9DA`, `07:D9FC`, `07:DA41`, `07:DA78` |
| Body direct page | +$37 | 1 | Cursor 2, 1, 0 during a single volley. Zero on the next terminal script flag exits recovery. | `07:DA0D`, `07:DA1E`, `07:DA25`, `07:DA2A`, `07:DADA` |
| Body direct page | +$38 | 1 | One-shot vertical reversal latch set on an even RNG bit. | `07:D84C`, `07:D9DE`, `07:D9F7`, `07:DA68` |
| Body direct page | +$39 and +$3B | 4 | Two little-endian wing addresses. Each selects a separate $20-byte low WRAM record. | `07:D894`, `07:D8A3`, `07:DBAD`, `07:DBCE` |
| Body direct page | +$3E | 2 | Latest wing allocation and shared link. It points to side one after success. Both effects test the low byte only. | `07:DB4D`, `07:D8A8`, `07:D93B`, `07:D96E`, `02:F747`, `02:F76C`, `02:F790`, `02:F793` |
| Wing direct page | +$1B | 2 | Parent address written by TDC during allocation. | `07:DB49`, `07:DB4A`, `02:F740`, `02:F75C` |
| Wing direct page | +$1E | 2 | Initially one selector byte, then a full owner pointer after script selection. | `07:DB3A`, `02:F754`, `02:F75E`, `02:F765`, `02:F78E` |
| Projectile direct page | +$02 | 1 | Initial mode zero is a live shot. Mode four launches a loose part. During retirement zero alone requests an explosion. | `07:DAD7`, `07:DB76`, `05:CA49`, `05:CACC`, `05:CADA` |
| Projectile direct page | +$0B | 1 | Angle index. Its four-byte vector at $06:E18E + 4*i consists of two signed words, each doubled during initialization. | `07:DAED`, `07:DB82`, `05:CA59`, `05:CA60`, `05:CA66`, `05:CA90` |
| Projectile direct page | +$10 | 1 | Compared against the remaining count below $20. No explicit initialization appears in the reviewed Tombort debris creation or launch setup. | `05:CBF4`, `05:CBF6`, `05:CC0B` |
| Projectile direct page | +$34 | 1 | Five-bit random launch seed. The decrement uses byte arithmetic, so an initial zero lasts 256 movement ticks. | `05:CAAF`, `05:CAB1`, `05:CB53` |
| Projectile direct page | +$35 | 1 | Drift lifetime, initially $60. The post-decrement byte drives draw eligibility before the pose update. | `05:CAA6`, `05:CBE6`, `05:CBEA`, `05:CBEC`, `05:CBF0`, `05:CBF4` |
| Bank $06 enemy record | $E324 | 5 | Assembly $47, lookup index $4A, contact value six, HP 18 and receiver nine. The platform controller uses its own player-contact pass. | `02:E16C`, `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193`, `07:D8FD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:D832` | `3E D8` | `07` | `07:D83E` | `07:D82E` | Initialize. Byte offset $00 in the six-word table. |
| `07:D834` | `E4 D8` | `07` | `07:D8E4` | `07:D82E` | Active. Byte offset $02 in the six-word table. |
| `07:D836` | `6E D9` | `07` | `07:D96E` | `07:D82E` | Defeat or offscreen removal. Byte offset $04 in the six-word table. |
| `07:D838` | `B1 D8` | `07` | `07:D8B1` | `07:D82E` | Timed alternate handling. Byte offset $06 in the six-word table. |
| `07:D83A` | `C8 D8` | `07` | `07:D8C8` | `07:D82E` | Reenter active handling. Byte offset $08 in the six-word table. |
| `07:D83C` | `CE D8` | `07` | `07:D8CE` | `07:D82E` | Alternate platform handling. Byte offset $0A in the six-word table. |
| `07:D962` | `CA D9` | `07` | `07:D9CA` | `07:D903` | Immediate return. Byte offset $00 in the six-word table. |
| `07:D964` | `CB D9` | `07` | `07:D9CB` | `07:D903` | Flight. Byte offset $02 in the six-word table. |
| `07:D966` | `1A DA` | `07` | `07:DA1A` | `07:D903` | Volley and recovery. Byte offset $04 in the six-word table. |
| `07:D968` | `41 DA` | `07` | `07:DA41` | `07:D903` | Hover. Byte offset $06 in the six-word table. |
| `07:D96A` | `A4 DA` | `07` | `07:DAA4` | `07:D903` | Immediate return. Byte offset $08 in the six-word table. |
| `07:D96C` | `A5 DA` | `07` | `07:DAA5` | `07:D903` | Fall. Byte offset $0A in the six-word table. |
| `02:F736` | `3C F7` | `02` | `02:F73C` | `02:F732` | Initialize the wing. |
| `02:F738` | `63 F7` | `02` | `02:F763` | `02:F732` | Validate and submit the wing. |
| `02:F73A` | `C2 F7` | `02` | `02:F7C2` | `02:F732` | Release the effect. |
| `02:F788` | `8C F7` | `02` | `02:F78C` | `02:F77D` | Secondary offset zero follows the owner. |
| `02:F78A` | `BD F7` | `02` | `02:F7BD` | `02:F77D` | Secondary offset two moves separately. |
| `07:D88C` | `12 DB` | `07` | `07:DB12` | `07:D88B` | Allocate side zero. |
| `07:D89B` | `12 DB` | `07` | `07:DB12` | `07:D89A` | Allocate side one. |
| `07:D8F7` | `AB DB` | `07` | `07:DBAB` | `07:D8F6` | Submit linked wings. |
| `07:DA23` | `B8 DA` | `07` | `07:DAB8` | `07:DA22` | First of three consecutive projectile attempts. |
| `07:D94A` | `55 DB` | `07` | `07:DB55` | `07:D949` | First loose part on a special hit. |
| `07:DB15` | `59 D8 02` | encoded | `02:D859` | `07:DB14` | Small effect allocator. The return Z flag distinguishes a reservation from exhaustion. |
| `07:DABB` | `DE D8 02` | encoded | `02:D8DE` | `07:DABA` | Projectile allocator for the ordinary shot. |
| `00:FA6D` | `A2 FB` | `00` | `00:FBA2` | `00:DD24` | Type 3 ID $1F, offset $3E from $FA2F. |
| `00:F563` | `40 F6` | `00` | `00:F640` | `00:DB1B` | Effect ID $1E, offset $3C from $F527. |
| `00:F8F6` | `84 F9` | `00` | `00:F984` | `00:DCBD` | Projectile ID $0F, offset $1E from $F8D8. |
| `00:FBA3` | `2C D8 07` | encoded | `07:D82C` | `00:FBA2` | Body entry. |
| `00:F641` | `30 F7 02` | encoded | `02:F730` | `00:F640` | Wing entry. |
| `00:F985` | `27 CA 05` | encoded | `05:CA27` | `00:F984` | Shot and debris entry. |
| `05:CA2D` | `39 CA` | `05` | `05:CA39` | `05:CA29` | Projectile initialization. |
| `05:CA2F` | `CC CA` | `05` | `05:CACC` | `05:CA29` | Projectile update. |
| `05:CA31` | `DA CA` | `05` | `05:CADA` | `05:CA29` | Projectile retirement. |
| `05:CA4F` | `55 CA` | `05` | `05:CA55` | `05:CA4B` | Initial mode zero for shots. |
| `05:CA53` | `87 CA` | `05` | `05:CA87` | `05:CA4B` | Initial mode four for debris. |
| `05:CAD2` | `E7 CA` | `05` | `05:CAE7` | `05:CACE` | Ordinary active flight. |
| `05:CAD6` | `4B CB` | `05` | `05:CB4B` | `05:CACE` | Launch interval for loose parts. |
| `05:CAD8` | `89 CB` | `05` | `05:CB89` | `05:CACE` | Drift after the launch timer. |
| `05:CB8E` | `E6 CB` | `05` | `05:CBE6` | `05:CB8D` | Local call to the countdown and conditional submission helper. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Regular actor dispatch entry. |
| `00:DC66` | `A9 DC` | `00` | `00:DCA9` | `00:DC65` | Regular projectile dispatch entry. |
| `07:D83F` | `5C E1 02` | encoded | `02:E15C` | `07:D83E` | Initialize from the five-byte enemy definition at the scaled offset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:D82C

Dispatch the main actor through six bank-local words.

```asm
; Source    M   X   Instruction       Interpretation
07:D82C   8   8   LDX $01           ; The direct page is the current body. X is an eight-bit offset into the table.
07:D82E   8   8   JSR ($D832,X)     ; No ASL here. The main state already gives a byte displacement.
07:D831   8   8   RTL               ; Return to the veneer. RTL is independent of the selected state width on return.
```

### 07:D83E

Initialize hover, arm the contact flag and choose the initial horizontal word.

```asm
; Source    M   X   Instruction       Interpretation
07:D83E   8   8   JSL $02E15C       ; Run shared setup before installing local fields.
07:D842   8   8   LDA #$02
07:D844   8   8   STA $12
07:D846   8   8   LDA #$02
07:D848   8   8   STA $01           ; Main state $02 owns platform and damage processing.
07:D84A   8   8   STZ $03           ; Clear the parts-shed marker, pending reversal and previous shot count.
07:D84C   8   8   STZ $38
07:D84E   8   8   STZ $35
07:D850   8   8   LDA #$01
07:D852   8   8   STA $2F           ; Set +$2F to one.
07:D854   8   8   LDA #$60
07:D856   8   8   STA $36
07:D858   8   8   LDA #$06
07:D85A   8   8   STA $02           ; Action $06 selects the hover countdown.
07:D85C   8   8   LDA #$60
07:D85E   8   8   STA $36           ; The second write repeats $60. It does not add another delay.
07:D860   8   8   LDA #$01
07:D862   8   8   JSL $04B967       ; Select hover script one.
07:D866   8   8   JSL $02E13F       ; Face the player.
07:D86A   8   8   LDA $11
07:D86C   8   8   STA $10           ; Save the orientation bits for the active loop.
07:D86E   8   8   BIT #$40
07:D870   8   8   REP #$20
07:D872  16   8   BEQ $07:D879      ; REP changed M but preserved the BIT result. A clear bit 6 selects $FE00.
07:D874  16   8   LDA #$0200        ; A set bit selects +$0200 in signed 8.8 units.
07:D877  16   8   BRA $07:D87C
```

### 07:D879

Reserve both wing effects and retain their individual slot addresses.

```asm
; Source    M   X   Instruction       Interpretation
07:D879  16   8   LDA #$FE00        ; Negative horizontal velocity for the clear-bit case.
07:D87C  16   8   STA $1A
07:D87E  16   8   STZ $1C           ; Start with zero vertical speed.
07:D880  16   8   LDA #$C15B
07:D883  16   8   STA $20           ; Install the low word for the physical records at $06:C15B.
07:D885  16   8   SEP #$20
07:D887   8   8   STZ $1F
07:D889   8   8   LDY #$00
07:D88B   8   8   JSR $DB12         ; Request side zero first.
07:D88E   8   8   BNE $07:D8AC      ; A nonzero status on the first request retires the body immediately.
07:D890   8   8   REP #$20
07:D892  16   8   LDA $3E
07:D894  16   8   STA $39           ; Copy the first $3E result to its durable slot reference.
07:D896  16   8   SEP #$20
07:D898   8   8   LDY #$01
07:D89A   8   8   JSR $DB12         ; Request side one from the same pool.
07:D89D   8   8   BNE $07:D8A8      ; Second failure first invalidates the shared link.
07:D89F   8   8   REP #$20
07:D8A1  16   8   LDA $3E
07:D8A3  16   8   STA $3B           ; Keep the second address separately. +$3E still contains this address.
07:D8A5  16   8   SEP #$20
07:D8A7   8   8   RTS
```

### 07:D8A8

Invalidate the outstanding link on partial allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:D8A8   8   8   STZ $3E           ; Two byte clears remove the address. The first wing is not freed by a direct store to its slot here.
07:D8AA   8   8   STZ $3F
07:D8AC   8   8   JSL $02D917       ; Rearm the source and retire the body. The shared helper returns with X16.
```

### 07:D8B0

Return on allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
07:D8B0   8  16   RTS               ; JSR dispatch resumes at the width-independent RTL.
```

### 07:D8E4

Submit the body and wings before contact, motion, rider transfer and hit testing.

```asm
; Source    M   X   Instruction       Interpretation
07:D8E4   8   8   LDA $10
07:D8E6   8   8   TSB $11           ; Merge the saved flags into +$11.
07:D8E8   8   8   JSL $02D636       ; Submit the old body position.
07:D8EC   8   8   LDA $0E
07:D8EE   8   8   BEQ $07:D92B      ; Zero at +$0E selects silent removal before any movement.
07:D8F0   8   8   LDA $02
07:D8F2   8   8   CMP #$0A
07:D8F4   8   8   BEQ $07:D8F9      ; Skip wing submission during action $0A.
07:D8F6   8   8   JSR $DBAB         ; Visit both wing slots using the pre-movement coordinates.
07:D8F9   8   8   LDA #$80
07:D8FB   8   8   STA $2C           ; Start the solid check with mask $80.
07:D8FD   8   8   JSL $04BFAE       ; Resolve player contact before the action.
07:D901   8   8   LDX $02
07:D903   8   8   JSR ($D962,X)     ; Call the action by its byte offset at +$02.
07:D906   8   8   LDA $2C
07:D908   8   8   LSR A
07:D909   8   8   BCC $07:D90F      ; Only bit 0 of the contact result permits rider transfer.
07:D90B   8   8   JSL $04C07F       ; Transfer integer displacement.
07:D90F   8   8   JSL $04CB74       ; Run the shared hit check after transfer.
07:D913   8   8   BMI $07:D932      ; N set schedules defeat.
07:D915   8   8   BEQ $07:D926      ; Z set bypasses hit processing.
07:D917   8   8   LDA $1F2F
07:D91A   8   8   CMP #$0A
07:D91C   8   8   BEQ $07:D939      ; A nonlethal column $0A selects detachment.
07:D91E   8   8   CMP #$13
07:D920   8   8   BEQ $07:D939      ; Column $13 shares that path.
07:D922   8   8   LDA #$0E
07:D924   8   8   TRB $11           ; Other nonzero hits clear mask $0E from +$11.
07:D926   8   8   JSL $04B94A       ; Advance the pose after the action.
07:D92A   8   8   RTS
```

### 07:D92B

Schedule silent exit.

```asm
; Source    M   X   Instruction       Interpretation
07:D92B   8   8   LDA #$04
07:D92D   8   8   STA $01           ; Set main state $04.
07:D92F   8   8   STA $02           ; Also store $04 as the nonzero bypass for defeat effects.
07:D931   8   8   RTS
```

### 07:D932

Schedule the full defeat path.

```asm
; Source    M   X   Instruction       Interpretation
07:D932   8   8   LDA #$04
07:D934   8   8   STA $01           ; Set main state $04.
07:D936   8   8   STZ $02           ; Zero action allows the four shatter requests and the drop.
07:D938   8   8   RTS
```

### 07:D939

Detach the wings on the two nonlethal special hits.

```asm
; Source    M   X   Instruction       Interpretation
07:D939   8   8   REP #$20
07:D93B  16   8   STZ $3E           ; Clear the shared link word and both velocity words.
07:D93D  16   8   STZ $1C
07:D93F  16   8   STZ $1A
07:D941  16   8   SEP #$20
07:D943   8   8   STZ $1F
07:D945   8   8   LDA #$40
07:D947   8   8   STA $1E           ; Set vertical acceleration to $40 after clearing the horizontal component.
07:D949   8   8   JSR $DB55         ; Make four independent debris attempts. There is no earlier-shed check on this entry.
07:D94C   8   8   JSR $DB55
07:D94F   8   8   JSR $DB55
07:D952   8   8   JSR $DB55
07:D955   8   8   LDA #$09
07:D957   8   8   JSL $04B967       ; Select script nine.
07:D95B   8   8   LDA #$0A
07:D95D   8   8   STA $02           ; Enter the fall action.
07:D95F   8   8   STA $03           ; Duplicate $0A in +$03 so later defeat skips additional loose parts.
07:D961   8   8   RTS
```

### 07:D8B1

Handle the alternate timer state.

```asm
; Source    M   X   Instruction       Interpretation
07:D8B1   8   8   LDA $33
07:D8B3   8   8   BMI $07:D8B9      ; A negative +$33 bypasses the countdown.
07:D8B5   8   8   DEC $30
07:D8B7   8   8   BNE $07:D8E4      ; Nonzero countdown joins the active pass.
07:D8B9   8   8   JSL $02D58A       ; Call the alternate-state helper on expiry.
07:D8BD   8   8   BCS $07:D8C3      ; Carry set skips the local visibility byte write.
07:D8BF   8   8   LDA #$01
07:D8C1   8   8   STA $0E
07:D8C3   8   8   JSL $02DB3F       ; Finish through shared status handling.
07:D8C7   8   8   RTS
```

### 07:D8C8

Restore main state two.

```asm
; Source    M   X   Instruction       Interpretation
07:D8C8   8   8   LDA #$02
07:D8CA   8   8   STA $01
07:D8CC   8   8   BRA $07:D8E4      ; Run the active update immediately.
```

### 07:D8CE

Run the alternate platform branch without a flight action.

```asm
; Source    M   X   Instruction       Interpretation
07:D8CE   8   8   JSL $02DDF6       ; Call the alternate motion helper.
07:D8D2   8   8   LDA #$80
07:D8D4   8   8   STA $2C
07:D8D6   8   8   JSL $04BFAE       ; Use the same $80 solid-contact mode.
07:D8DA   8   8   LDA $2C
07:D8DC   8   8   LSR A
07:D8DD   8   8   BCC $07:D8E3      ; Skip rider transfer unless bit 0 is set.
07:D8DF   8   8   JSL $04C07F       ; Transfer displacement only for a rider.
07:D8E3   8   8   RTS
```

### 07:D96E

Clear the owner link, then select silent or full retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:D96E   8   8   STZ $3E           ; Two byte stores invalidate the wing link.
07:D970   8   8   STZ $3F
07:D972   8   8   LDA $02
07:D974   8   8   BNE $07:D9C5      ; Nonzero action skips debris, explosion and item selection.
07:D976   8   8   LDA #$02
07:D978   8   8   STA $0000
07:D97B   8   8   LDA #$2B
07:D97D   8   8   STA $0001         ; Supply the second shared shatter argument.
07:D980   8   8   LDA #$00
07:D982   8   8   JSL $02D96D       ; Four calls pass selectors zero through three.
07:D986   8   8   LDA #$01
07:D988   8   8   JSL $02D96D
07:D98C   8   8   LDA #$02
07:D98E   8   8   JSL $02D96D
07:D992   8   8   LDA #$03
07:D994   8   8   JSL $02D96D
07:D998   8   8   LDA $03
07:D99A   8   8   BNE $07:D9A8      ; A prior detachment suppresses the second burst of loose parts.
07:D99C   8   8   JSR $DB55         ; Four independent calls to the same allocator.
07:D99F   8   8   JSR $DB55
07:D9A2   8   8   JSR $DB55
07:D9A5   8   8   JSR $DB55
07:D9A8   8   8   JSL $04D6E0       ; Request the explosion.
07:D9AC   8   8   LDX $1F2F         ; The drop lookup uses the current global hit column.
07:D9AF   8   8   LDA $BC26,X
07:D9B2   8   8   BEQ $07:D9BF      ; Zero maps to row five.
07:D9B4   8   8   DEC A
07:D9B5   8   8   BEQ $07:D9BB      ; One maps to row seven. All other byte values map to eight.
07:D9B7   8   8   LDA #$08
07:D9B9   8   8   BRA $07:D9C1
```

### 07:D9BB

Select override row seven.

```asm
; Source    M   X   Instruction       Interpretation
07:D9BB   8   8   LDA #$07
07:D9BD   8   8   BRA $07:D9C1      ; Join the item helper.
```

### 07:D9BF

Use the normal row or finish a selected override.

```asm
; Source    M   X   Instruction       Interpretation
07:D9BF   8   8   LDA #$05          ; Default row five.
07:D9C1   8   8   JSL $04D5E5       ; Submit row five, seven or eight.
07:D9C5   8   8   JSL $02D917       ; Rearm the marker and release the body. The offscreen path joins here.
```

### 07:D9C9

Return from cleanup.

```asm
; Source    M   X   Instruction       Interpretation
07:D9C9   8  16   RTS               ; The release helper leaves word X.
```

### 07:D9CA

Handle action zero.

```asm
; Source    M   X   Instruction       Interpretation
07:D9CA   8   8   RTS               ; Immediate return.
```

### 07:D9CB

Compare the shot count before movement and apply the optional halfway reversal.

```asm
; Source    M   X   Instruction       Interpretation
07:D9CB   8   8   LDA $0A0D
07:D9CE   8   8   CMP $35           ; Subtract the previous byte for flags only.
07:D9D0   8   8   BEQ $07:D9D6      ; An equal count goes straight to motion.
07:D9D2   8   8   BPL $07:DA09      ; BPL with equality excluded accepts modular differences $01..$7F. This is a sign test, not a carry test.
07:D9D4   8   8   STA $35           ; Store a falling count before continuing.
07:D9D6   8   8   JSL $02D78E       ; Add the X velocity and subtract the native Y velocity, preserving fractions.
07:D9DA   8   8   DEC $36           ; Decrement after integration. Zero at entry wraps to $FF.
07:D9DC   8   8   BEQ $07:D9FA      ; Expiry takes priority over reversal.
07:D9DE   8   8   LDA $38
07:D9E0   8   8   BEQ $07:D9F9      ; A clear pending flag skips the table lookup.
07:D9E2   8   8   LDX $0B
07:D9E4   8   8   LDA $C165,X       ; Read the duration with the raw placement byte and halve it logically.
07:D9E7   8   8   LSR A
07:D9E8   8   8   CMP $36
07:D9EA   8   8   BMI $07:D9F9      ; Skip when bit 7 of halfDuration minus remaining is set. Equal values pass.
07:D9EC   8   8   REP #$20
07:D9EE  16   8   LDA $1C
07:D9F0  16   8   EOR #$FFFF        ; Complement the word without incrementing. $FE00 becomes $01FF.
07:D9F3  16   8   STA $1C
07:D9F5  16   8   SEP #$20
07:D9F7   8   8   STZ $38           ; Clear the one-shot reversal latch.
07:D9F9   8   8   RTS
```

### 07:D9FA

Return to hover.

```asm
; Source    M   X   Instruction       Interpretation
07:D9FA   8   8   LDA #$60
07:D9FC   8   8   STA $36           ; Reload 96 ticks.
07:D9FE   8   8   LDA #$06
07:DA00   8   8   STA $02           ; Choose the hover action.
07:DA02   8   8   LDA #$01
07:DA04   8   8   JSL $04B967       ; Select the first script.
07:DA08   8   8   RTS
```

### 07:DA09

Pause without consuming any flight time.

```asm
; Source    M   X   Instruction       Interpretation
07:DA09   8   8   STA $35           ; Remember the increased count.
07:DA0B   8   8   LDA #$02
07:DA0D   8   8   STA $37           ; Start the descending volley cursor at two.
07:DA0F   8   8   LDA #$04
07:DA11   8   8   STA $02           ; Action four handles opening and closing.
07:DA13   8   8   LDA #$04
07:DA15   8   8   JSL $04B967       ; Request script four.
07:DA19   8   8   RTS
```

### 07:DA1A

Release all three requests on the opening terminal flag.

```asm
; Source    M   X   Instruction       Interpretation
07:DA1A   8   8   LDA $0F
07:DA1C   8   8   BPL $07:DA35      ; Wait for bit 7 of +$0F, before the outer pose advance.
07:DA1E   8   8   LDA $37
07:DA20   8   8   BEQ $07:DA36      ; Cursor zero on entry marks the recovery boundary.
07:DA22   8   8   JSR $DAB8         ; Attempt cursor two. Failure does not prevent either following request.
07:DA25   8   8   DEC $37
07:DA27   8   8   JSR $DAB8         ; Attempt cursor one.
07:DA2A   8   8   DEC $37
07:DA2C   8   8   JSR $DAB8         ; Attempt cursor zero.
07:DA2F   8   8   LDA #$0F
07:DA31   8   8   JSL $04B967       ; Request recovery script $0F regardless of capacity.
07:DA35   8   8   RTS
```

### 07:DA36

Resume flight after recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:DA36   8   8   LDA #$09
07:DA38   8   8   JSL $04B967       ; Restore the travel script.
07:DA3C   8   8   LDA #$02
07:DA3E   8   8   STA $02           ; Action two resumes with the saved countdown next update.
07:DA40   8   8   RTS
```

### 07:DA41

End hover and arm the next traverse.

```asm
; Source    M   X   Instruction       Interpretation
07:DA41   8   8   DEC $36
07:DA43   8   8   BNE $07:DA84      ; Return until the byte countdown reaches zero.
07:DA45   8   8   LDA $11
07:DA47   8   8   EOR #$40          ; Toggle bit 6 and retain the new orientation in both bytes.
07:DA49   8   8   STA $11
07:DA4B   8   8   STA $10
07:DA4D   8   8   REP #$20
07:DA4F  16   8   LDA $1A
07:DA51  16   8   EOR #$FFFF
07:DA54  16   8   INC A             ; Increment after complement for exact X negation.
07:DA55  16   8   STA $1A
07:DA57  16   8   STZ $1C           ; Zero Y before the random branch.
07:DA59  16   8   SEP #$20
07:DA5B   8   8   JSL $04BE35       ; Consume one RNG update.
07:DA5F   8   8   LDA $09D6
07:DA62   8   8   AND #$01
07:DA64   8   8   BNE $07:DA73      ; An odd low bit skips the vertical setup.
07:DA66   8   8   LDA #$01
07:DA68   8   8   STA $38           ; Arm the halfway complement.
07:DA6A   8   8   REP #$20
07:DA6C  16   8   LDA #$FE00
07:DA6F  16   8   STA $1C           ; Store $FE00, which produces downward motion with the subtracting Y integrator.
07:DA71  16   8   SEP #$20
07:DA73   8   8   LDX $0B
07:DA75   8   8   LDA $C165,X       ; No mask or bounds check on the placement index. $40 reads $06:C1A5 = $00.
07:DA78   8   8   STA $36           ; Set the byte countdown without a zero fallback.
07:DA7A   8   8   LDA #$02
07:DA7C   8   8   STA $02           ; Activate flight without integrating this tick.
07:DA7E   8   8   LDA #$09
07:DA80   8   8   JSL $04B967       ; Select travel script nine.
07:DA84   8   8   RTS
```

### 07:DAA4

Handle action eight.

```asm
; Source    M   X   Instruction       Interpretation
07:DAA4   8   8   RTS               ; Immediate return. The nearby code at $07:DA85 is not the table target.
```

### 07:DAA5

Handle the detached body.

```asm
; Source    M   X   Instruction       Interpretation
07:DAA5   8   8   JSL $02D7C2       ; Accelerate and move.
07:DAA9   8   8   JSL $04C0F7       ; Resolve terrain.
07:DAAD   8   8   LDA $2B
07:DAAF   8   8   BEQ $07:DAB7      ; Any nonzero contact byte schedules full defeat.
07:DAB1   8   8   LDA #$04
07:DAB3   8   8   STA $01
07:DAB5   8   8   STZ $02           ; Clear the action so the defeat path processes effects and a drop.
07:DAB7   8   8   RTS
```

### 07:DAB8

Request one ordinary projectile and copy integer muzzle coordinates.

```asm
; Source    M   X   Instruction       Interpretation
07:DAB8   8   8   REP #$10
07:DABA   8  16   JSL $02D8DE       ; Request an eight-slot projectile record with word indexes.
07:DABE   8  16   BNE $07:DB0F      ; On failure restore byte widths and return immediately.
07:DAC0   8  16   INC $0000,X       ; Activate the reserved slot.
07:DAC3   8  16   LDA #$0F
07:DAC5   8  16   STA $000A,X       ; Set projectile ID $0F.
07:DAC8   8  16   LDA $18
07:DACA   8  16   STA $0018,X
07:DACD   8  16   LDA $11
07:DACF   8  16   STA $0011,X
07:DAD2   8  16   LDA $16
07:DAD4   8  16   STA $0016,X
07:DAD7   8  16   STZ $0002,X       ; Clear the submode for an ordinary shot.
07:DADA   8  16   LDA $37
07:DADC   8  16   XBA               ; Swap the cursor into B, clear the low byte, then swap back to zero-extend for TAY.
07:DADD   8  16   LDA #$00
07:DADF   8  16   XBA
07:DAE0   8  16   TAY
07:DAE1   8  16   LDA $11
07:DAE3   8  16   BIT #$40
07:DAE5   8  16   BEQ $07:DAEA      ; Bit 6 clear indexes offsets 2, 1, 0. Set adds three.
07:DAE7   8  16   INY
07:DAE8   8  16   INY
07:DAE9   8  16   INY
07:DAEA   8  16   LDA $C16C,Y       ; The two descending sequences at $06:C16C give $15,$13,$11 or $0B,$0D,$0F.
07:DAED   8  16   STA $000B,X       ; Pass the angle through child +$0B.
07:DAF0   8  16   LDA #$00
07:DAF2   8  16   TAY               ; Reset the index for the word displacement.
07:DAF3   8  16   LDA $11
07:DAF5   8  16   BIT #$40
07:DAF7   8  16   BEQ $07:DAFB      ; Set bit 6 adds two to the displacement index.
07:DAF9   8  16   INY
07:DAFA   8  16   INY
07:DAFB   8  16   REP #$20
07:DAFD  16  16   LDA $05
07:DAFF  16  16   CLC
07:DB00  16  16   ADC $C168,Y       ; Read signed +12 or -12 from $06:C168.
07:DB03  16  16   STA $0005,X       ; Store integer X without replacing +$04.
07:DB06  16  16   LDA $08
07:DB08  16  16   CLC
07:DB09  16  16   ADC #$000C        ; Add twelve pixels to integer Y.
07:DB0C  16  16   STA $0008,X       ; Leave the Y fraction at +$07 intact.
07:DB0F  16  16   SEP #$30          ; Both paths restore byte widths.
07:DB11   8   8   RTS
```

### 07:DB12

Build one small effect and return its address through the body.

```asm
; Source    M   X   Instruction       Interpretation
07:DB12   8   8   REP #$10
07:DB14   8  16   JSL $02D859       ; Scan the small effect pool. Y retains the side selector.
07:DB18   8  16   BNE $07:DB52      ; A nonzero status bypasses all stores. SEP at the exit preserves Z.
07:DB1A   8  16   INC $0000,X       ; Increment the free marker.
07:DB1D   8  16   LDA #$1E
07:DB1F   8  16   STA $000A,X       ; Write effect ID $1E.
07:DB22   8  16   LDA $18
07:DB24   8  16   STA $0018,X
07:DB27   8  16   LDA $11
07:DB29   8  16   STA $0011,X
07:DB2C   8  16   LDA $16
07:DB2E   8  16   STA $0016,X
07:DB31   8  16   LDA $C174,Y       ; Side zero reads $00 and side one $04 for the draw selector.
07:DB34   8  16   STA $0012,X
07:DB37   8  16   LDA $C172,Y       ; Read $11 then $00 as the two script selectors.
07:DB3A   8  16   STA $001E,X       ; Stage the selector in +$1E until the effect initializes.
07:DB3D   8  16   REP #$20
07:DB3F  16  16   LDA $05
07:DB41  16  16   STA $0005,X       ; Copy X as a word. Neither fractional byte is overwritten.
07:DB44  16  16   LDA $08
07:DB46  16  16   STA $0008,X       ; Copy Y as a word.
07:DB49  16  16   TDC               ; Read the body direct page.
07:DB4A  16  16   STA $001B,X       ; Install the owner address at wing +$1B.
07:DB4D  16  16   STX $3E           ; Save the effect address at body +$3E.
07:DB4F  16  16   LDA #$0000        ; A word zero supplies success Z to the caller.
07:DB52  16  16   SEP #$30          ; Narrow both register classes.
07:DB54   8   8   RTS
```

### 07:DB55

Request one loose part using the same projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
07:DB55   8   8   REP #$10
07:DB57   8  16   JSL $02D8DE       ; Attempt a separate reservation each time.
07:DB5B   8  16   BNE $07:DB91      ; A failed request consumes no angle draw.
07:DB5D   8  16   INC $0000,X
07:DB60   8  16   LDA #$0F
07:DB62   8  16   STA $000A,X       ; Use child ID $0F.
07:DB65   8  16   LDA $18
07:DB67   8  16   STA $0018,X
07:DB6A   8  16   LDA $11
07:DB6C   8  16   STA $0011,X
07:DB6F   8  16   LDA $16
07:DB71   8  16   STA $0016,X
07:DB74   8  16   LDA #$04
07:DB76   8  16   STA $0002,X       ; Unlike the ordinary shot, choose submode four.
07:DB79   8  16   JSL $04BE35       ; Advance the random state.
07:DB7D   8  16   LDA $09D6
07:DB80   8  16   AND #$03          ; Restrict the angle to zero through three.
07:DB82   8  16   STA $000B,X
07:DB85   8  16   REP #$20
07:DB87  16  16   LDA $05
07:DB89  16  16   STA $0005,X       ; Copy body X without muzzle offset.
07:DB8C  16  16   LDA $08
07:DB8E  16  16   STA $0008,X       ; Copy body Y without muzzle offset.
07:DB91  16  16   SEP #$30
07:DB93   8   8   RTS
```

### 07:DBAB

Submit both wings before the body runs the selected action.

```asm
; Source    M   X   Instruction       Interpretation
07:DBAB   8   8   REP #$30
07:DBAD  16  16   LDX $39           ; Load the first wing slot.
07:DBAF  16  16   LDA $05
07:DBB1  16  16   STA $0005,X       ; Refresh its X word only.
07:DBB4  16  16   LDA $08
07:DBB6  16  16   STA $0008,X       ; Refresh its Y word only.
07:DBB9  16  16   SEP #$20
07:DBBB   8  16   LDA $11
07:DBBD   8  16   STA $0011,X       ; Copy the owner flags before any hover reversal.
07:DBC0   8  16   REP #$20
07:DBC2  16  16   PHD               ; Save the body direct page.
07:DBC3  16  16   TXA
07:DBC4  16  16   TCD               ; Select the first wing as direct page.
07:DBC5  16  16   SEP #$30
07:DBC7   8   8   JSL $02D636       ; Submit it with byte widths.
07:DBCB   8   8   PLD               ; Restore the body page before reading its second handle.
07:DBCC   8   8   REP #$30
07:DBCE  16  16   LDX $3B           ; Load the second wing slot.
07:DBD0  16  16   LDA $05
07:DBD2  16  16   STA $0005,X       ; Repeat the integer X copy.
07:DBD5  16  16   LDA $08
07:DBD7  16  16   STA $0008,X       ; Repeat the integer Y copy.
07:DBDA  16  16   SEP #$20
07:DBDC   8  16   LDA $11
07:DBDE   8  16   STA $0011,X       ; Copy flags.
07:DBE1   8  16   REP #$20
07:DBE3  16  16   PHD
07:DBE4  16  16   TXA
07:DBE5  16  16   TCD               ; Switch to the second wing.
07:DBE6  16  16   SEP #$30
07:DBE8   8   8   JSL $02D636       ; Submit the second wing.
07:DBEC   8   8   PLD               ; Restore the body page before the contact pass.
07:DBED   8   8   RTS
```

### 02:F730

Dispatch the effect by main state.

```asm
; Source    M   X   Instruction       Interpretation
02:F730   8   8   LDX $01
02:F732   8   8   JSR ($F736,X)     ; Three consecutive word entries use the offset at +$01.
02:F735   8   8   RTL
```

### 02:F73C

Validate the owner and repurpose the script selector as an owner pointer.

```asm
; Source    M   X   Instruction       Interpretation
02:F73C   8   8   SEP #$20
02:F73E   8   8   REP #$10
02:F740   8  16   LDX $1B           ; Read the initial owner word.
02:F742   8  16   LDA $0000,X
02:F745   8  16   BEQ $02:F781      ; Inactive owner requests retirement.
02:F747   8  16   LDA $003E,X       ; Test only the low byte of the owner link.
02:F74A   8  16   SEP #$10
02:F74C   8   8   BEQ $02:F781      ; A zero link also requests retirement.
02:F74E   8   8   LDA #$02
02:F750   8   8   STA $01           ; Install main state two and clear the secondary selector.
02:F752   8   8   STZ $02
02:F754   8   8   LDA $1E
02:F756   8   8   JSL $04B967       ; Consume the selector at +$1E.
02:F75A   8   8   REP #$20
02:F75C  16   8   LDA $1B
02:F75E  16   8   STA $1E           ; Overwrite +$1E and +$1F with the owner word originally at +$1B.
02:F760  16   8   SEP #$20
02:F762   8   8   RTS
```

### 02:F763

Check the owner before submitting the old wing position.

```asm
; Source    M   X   Instruction       Interpretation
02:F763   8   8   REP #$10
02:F765   8  16   LDX $1E           ; The active state now uses +$1E, not +$1B.
02:F767   8  16   LDA $0000,X
02:F76A   8  16   BEQ $02:F781      ; Inactive owner skips display and animation.
02:F76C   8  16   LDA $003E,X
02:F76F   8  16   SEP #$10
02:F771   8   8   BEQ $02:F781      ; A zero owner link takes the same exit.
02:F773   8   8   JSL $02D636       ; Submit before the secondary action copies the position.
02:F777   8   8   JSL $04B94A       ; Advance the wing script.
02:F77B   8   8   LDX $02
02:F77D   8   8   JSR ($F788,X)     ; Select follow or separate movement using +$02.
02:F780   8   8   RTS
```

### 02:F781

Request retirement without immediately releasing the effect.

```asm
; Source    M   X   Instruction       Interpretation
02:F781   8  16   SEP #$10          ; Normalize X. The inactive-owner branch arrives with X16 and the cleared-link branch with X8.
02:F783   8   8   LDA #$04
02:F785   8   8   STA $01           ; Select main state four for the next dispatch.
02:F787   8   8   RTS
```

### 02:F78C

Distinguish the special owner flag from the normal wing address.

```asm
; Source    M   X   Instruction       Interpretation
02:F78C   8   8   REP #$30
02:F78E  16  16   LDX $1E
02:F790  16  16   LDA $003E,X       ; Read the owner link as a word.
02:F793  16  16   AND #$00FF        ; Discard the high byte. This is not a full pointer comparison.
02:F796  16  16   CMP #$0001
02:F799  16  16   BEQ $02:F7AF      ; Value one branches to separate movement. A normal $1818 + $20*i wing address cannot have low byte one.
02:F79B  16  16   LDA $0005,X
02:F79E  16  16   STA $05           ; Refresh integer X after submission.
02:F7A0  16  16   LDA $0008,X
02:F7A3  16  16   STA $08           ; Refresh integer Y.
02:F7A5  16  16   SEP #$20
02:F7A7   8  16   LDA $0011,X
02:F7AA   8  16   STA $11           ; Copy the owner flags.
02:F7AC   8  16   SEP #$10
02:F7AE   8   8   RTS
```

### 02:F7AF

Handle the separate-motion branch, if the low byte is one.

```asm
; Source    M   X   Instruction       Interpretation
02:F7AF  16  16   LDA #$0300
02:F7B2  16  16   STA $1C           ; Install native Y velocity $0300 and clear X.
02:F7B4  16  16   STZ $1A
02:F7B6  16  16   SEP #$30
02:F7B8   8   8   LDA #$02
02:F7BA   8   8   STA $02           ; Select secondary offset two.
02:F7BC   8   8   RTS
```

### 02:F7BD

Integrate the independent wing.

```asm
; Source    M   X   Instruction       Interpretation
02:F7BD   8   8   JSL $02D78E       ; Only the secondary offset two path integrates this velocity.
02:F7C1   8   8   RTS
```

### 02:F7C2

Release the small effect.

```asm
; Source    M   X   Instruction       Interpretation
02:F7C2   8   8   JSL $02D928       ; Clear the slot through the direct retirement entry, without using the source-marker rearm entry.
02:F7C6   8   8   RTS
```

### 00:DD10

Resolve the type 3 actor through the normal slot pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save integer X before the body runs.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save integer Y for displacement transfer.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E
00:DD20   8   8   LDA $0A           ; Read the slot ID.
00:DD22   8   8   ASL A
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; A doubled $1F indexes $00:FA6D in the bank-zero directory.
```

### 00:FBA2

Enter Tombort through the type 3 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FBA2   8   8   JSL $07D82C       ; Long call to the body dispatcher.
00:FBA6   8   8   RTS               ; The near return uses the slot-pass stack frame.
```

### 00:DB07

Locate the effect dispatcher in the small-slot pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818        ; Start at $1818.
00:DB0C  16   8   TCD
00:DB0D  16   8   SEP #$30          ; Use byte widths for ID selection.
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; Skip inactive slots.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E
00:DB17   8   8   LDA $0A
00:DB19   8   8   ASL A
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; Index the word table with twice the ID.
00:DB1E   8   8   REP #$21
00:DB20  16   8   TDC
00:DB21  16   8   ADC #$0020        ; Advance by $20.
00:DB24  16   8   CMP #$1D18        ; Stop before $1D18 after forty slots.
00:DB27  16   8   BCC $00:DB0C
00:DB29  16   8   SEP #$30
00:DB2B   8   8   RTS
```

### 00:F640

Enter the small effect through its veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F640   8   8   JSL $02F730       ; ID $1E calls the wing state machine.
00:F644   8   8   RTS
```

### 00:DCA9

Resolve projectile $0F.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA9   8   8   REP #$20
00:DCAB  16   8   LDA $05
00:DCAD  16   8   STA $22
00:DCAF  16   8   LDA $08
00:DCB1  16   8   STA $24
00:DCB3  16   8   SEP #$20
00:DCB5   8   8   LDA #$80
00:DCB7   8   8   TRB $0E
00:DCB9   8   8   LDA $0A           ; Load the ID after saving the previous coordinates.
00:DCBB   8   8   ASL A
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; Index the projectile directory by twice the ID.
```

### 00:F984

Enter the shared shot and debris controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F984   8   8   JSL $05CA27       ; Projectile $0F handles normal shots and loose parts.
00:F988   8   8   RTS
```

### 05:CA27

Dispatch the projectile main state.

```asm
; Source    M   X   Instruction       Interpretation
05:CA27   8   8   LDX $01
05:CA29   8   8   JSR ($CA2D,X)     ; Read the word at $CA2D plus the unscaled state.
05:CA2C   8   8   RTL
```

### 05:CA39

Initialize the common projectile fields.

```asm
; Source    M   X   Instruction       Interpretation
05:CA39   8   8   SEP #$20
05:CA3B   8   8   LDA #$02
05:CA3D   8   8   STA $26           ; Write two to +$26, +$27 and +$30.
05:CA3F   8   8   STA $27
05:CA41   8   8   STA $30
05:CA43   8   8   LDA #$02
05:CA45   8   8   STA $01           ; Select main state two.
05:CA47   8   8   STZ $2F
05:CA49   8   8   LDX $02
05:CA4B   8   8   JSR ($CA4F,X)     ; Use the submode chosen at spawn.
05:CA4E   8   8   RTS
```

### 05:CA55

Decode the ordinary projectile vector.

```asm
; Source    M   X   Instruction       Interpretation
05:CA55   8   8   LDA #$04
05:CA57   8   8   STA $12
05:CA59   8   8   LDA $0B
05:CA5B   8   8   ASL A             ; Two shifts form the four-byte vector offset.
05:CA5C   8   8   ASL A
05:CA5D   8   8   TAY
05:CA5E   8   8   REP #$20
05:CA60  16   8   LDA $E18E,Y       ; Read the first signed 8.8 word from bank $06.
05:CA63  16   8   ASL A
05:CA64  16   8   STA $1A           ; Double X before storage.
05:CA66  16   8   LDA $E190,Y       ; Read Y from the second word.
05:CA69  16   8   ASL A
05:CA6A  16   8   STA $1C           ; Double native Y. Downward shots have a negative stored value.
05:CA6C  16   8   LDA #$D2B3
05:CA6F  16   8   STA $20           ; Select the $06:D2B3 collision record.
05:CA71  16   8   SEP #$20
05:CA73   8   8   STZ $1E           ; Clear both acceleration bytes.
05:CA75   8   8   STZ $1F
05:CA77   8   8   LDA #$0A
05:CA79   8   8   JSL $04B967       ; Select script $0A without moving.
05:CA7D   8   8   RTS
```

### 05:CA87

Initialize loose parts.

```asm
; Source    M   X   Instruction       Interpretation
05:CA87   8   8   STZ $12           ; Set the draw selector to zero.
05:CA89   8   8   LDA $0B
05:CA8B   8   8   ASL A
05:CA8C   8   8   ASL A
05:CA8D   8   8   TAY
05:CA8E   8   8   REP #$20
05:CA90  16   8   LDA $E18E,Y       ; Use the same four-byte vector table.
05:CA93  16   8   ASL A
05:CA94  16   8   STA $1A
05:CA96  16   8   LDA $E190,Y
05:CA99  16   8   ASL A
05:CA9A  16   8   STA $1C
05:CA9C  16   8   SEP #$20
05:CA9E   8   8   LDA #$02
05:CAA0   8   8   JSL $04B967       ; Select the loose-part script.
05:CAA4   8   8   LDA #$60
05:CAA6   8   8   STA $35           ; Load the 96-tick drift timer.
05:CAA8   8   8   JSL $04BE35       ; Take a separate random draw after creation.
05:CAAC   8   8   LDA $09D6
05:CAAF   8   8   AND #$1F          ; Keep five bits for the initial countdown.
05:CAB1   8   8   STA $34
05:CAB3   8   8   RTS
```

### 05:CACC

Dispatch the active projectile.

```asm
; Source    M   X   Instruction       Interpretation
05:CACC   8   8   LDX $02
05:CACE   8   8   JSR ($CAD2,X)     ; Select flight, loose-part launch or drift using the secondary table.
05:CAD1   8   8   RTS
```

### 05:CADA

Separate impact from silent retirement.

```asm
; Source    M   X   Instruction       Interpretation
05:CADA   8   8   LDA $02
05:CADC   8   8   BNE $05:CAE2      ; Skip the explosion on nonzero submode.
05:CADE   8   8   JSL $04D6E0       ; Request an explosion for zero.
05:CAE2   8   8   JSL $02D933       ; Release the projectile.
05:CAE6   8   8   RTS
```

### 05:CAE7

Advance the ordinary shot.

```asm
; Source    M   X   Instruction       Interpretation
05:CAE7   8   8   JSL $02D636       ; Submit before movement.
05:CAEB   8   8   LDA $0E
05:CAED   8   8   BEQ $05:CB09      ; An invisible shot takes the silent path.
05:CAEF   8   8   JSL $02D7C2       ; Integrate acceleration and velocity.
05:CAF3   8   8   JSL $04C0F7       ; Resolve terrain.
05:CAF7   8   8   LDA $2B
05:CAF9   8   8   AND #$0F          ; Unlike the falling body, only the low nibble counts here.
05:CAFB   8   8   BNE $05:CB02
05:CAFD   8   8   JSL $04CB31       ; Run the player check only after a clear terrain result.
05:CB01   8   8   RTS
```

### 05:CB02

Schedule impact.

```asm
; Source    M   X   Instruction       Interpretation
05:CB02   8   8   LDA #$04
05:CB04   8   8   STA $01           ; Set main state four.
05:CB06   8   8   STZ $02           ; Zero submode enables the explosion next pass.
05:CB08   8   8   RTS
```

### 05:CB09

Schedule silent cleanup.

```asm
; Source    M   X   Instruction       Interpretation
05:CB09   8   8   LDA #$01
05:CB0B   8   8   STA $02           ; Use nonzero submode to suppress the explosion.
05:CB0D   8   8   BRA $05:CB11
```

### 05:CB11

Finish scheduling removal.

```asm
; Source    M   X   Instruction       Interpretation
05:CB11   8   8   LDA #$04
05:CB13   8   8   STA $01           ; Select main state four.
05:CB15   8   8   RTS
```

### 05:CB4B

Launch loose parts, then initialize drift in place.

```asm
; Source    M   X   Instruction       Interpretation
05:CB4B   8   8   JSL $02D636       ; Submit before movement.
05:CB4F   8   8   JSL $02D7C2       ; Move using signed accelerations.
05:CB53   8   8   DEC $34           ; A byte countdown of zero wraps to $FF on the first movement.
05:CB55   8   8   BNE $05:CB88      ; Remain in launch until the post-decrement value is zero.
05:CB57   8   8   LDA #$06
05:CB59   8   8   STA $02           ; Advance to submode six.
05:CB5B   8   8   REP #$20
05:CB5D  16   8   STZ $1A           ; Clear X speed.
05:CB5F  16   8   LDA #$FF00
05:CB62  16   8   STA $1C           ; Native Y speed $FF00 moves down one pixel.
05:CB64  16   8   SEP #$20
05:CB66   8   8   LDA #$FB
05:CB68   8   8   STA $1E           ; Vertical acceleration byte $FB is -5.
05:CB6A   8   8   LDA #$20
05:CB6C   8   8   STA $1F           ; Begin with horizontal acceleration +32.
05:CB6E   8   8   LDA #$40
05:CB70   8   8   TRB $11           ; Clear facing bit 6.
05:CB72   8   8   JSL $04BE35       ; Draw one random value for drift direction.
05:CB76   8   8   LDA $09D6
05:CB79   8   8   AND #$01
05:CB7B   8   8   BNE $05:CB88      ; An odd low bit retains these defaults.
05:CB7D   8   8   LDA $1F
05:CB7F   8   8   EOR #$FF
05:CB81   8   8   INC A             ; The even case uses exact byte negation to obtain -32.
05:CB82   8   8   STA $1F
05:CB84   8   8   LDA #$40
05:CB86   8   8   TSB $11           ; Set bit 6 on this path.
05:CB88   8   8   RTS
```

### 05:CB89

Integrate drift and select its pose even when the timer expires.

```asm
; Source    M   X   Instruction       Interpretation
05:CB89   8   8   JSL $02D7C2       ; Integrate before testing visibility.
05:CB8D   8   8   JSR $CBE6         ; This subroutine can schedule retirement. It still returns here to run the velocity tests.
05:CB90   8   8   REP #$20
05:CB92  16   8   LDA $1A
05:CB94  16   8   BPL $05:CB9A      ; Nonnegative X skips the two's-complement magnitude conversion.
05:CB96  16   8   EOR #$FFFF
05:CB99  16   8   INC A
05:CB9A  16   8   CMP #$0400
05:CB9D  16   8   BMI $05:CBA7      ; Use N from magnitude minus $0400. The ordinary drift range stays below the signed overflow boundary.
05:CB9F  16   8   SEP #$20
05:CBA1   8   8   LDA $1F
05:CBA3   8   8   EOR #$FF          ; Complement acceleration as a byte, changing +32 to -33 or -32 to +31.
05:CBA5   8   8   STA $1F
05:CBA7   8   8   REP #$20
05:CBA9  16   8   LDA $1A
05:CBAB  16   8   BPL $05:CBB1      ; Form the magnitude again.
05:CBAD  16   8   EOR #$FFFF
05:CBB0  16   8   INC A
05:CBB1  16   8   CMP #$0010
05:CBB4  16   8   BPL $05:CBC5      ; Skip the speed reset when magnitude minus $10 has N clear.
05:CBB6  16   8   LDA #$FF00
05:CBB9  16   8   STA $1C           ; Near zero X, reset native Y to $FF00.
05:CBBB  16   8   SEP #$20
05:CBBD   8   8   LDA $11
05:CBBF   8   8   EOR #$40          ; Reverse the facing bit.
05:CBC1   8   8   STA $11
05:CBC3   8   8   REP #$20
05:CBC5  16   8   LDA $1C
05:CBC7  16   8   CMP #$FFF0
05:CBCA  16   8   BPL $05:CBDD      ; N clear after subtracting $FFF0 selects script eight. In the ordinary range this means native Y at least -16.
05:CBCC  16   8   CMP #$FFB0
05:CBCF  16   8   BPL $05:CBD7      ; Otherwise native Y at least -80 selects script three.
05:CBD1  16   8   SEP #$20
05:CBD3   8   8   LDA #$02          ; Lower native values select script two.
05:CBD5   8   8   BRA $05:CBE1
```

### 05:CBD7

Select the intermediate script.

```asm
; Source    M   X   Instruction       Interpretation
05:CBD7  16   8   SEP #$20          ; The branch arrives with a word accumulator.
05:CBD9   8   8   LDA #$03          ; Select three.
05:CBDB   8   8   BRA $05:CBE1
```

### 05:CBDD

Request the chosen drift script.

```asm
; Source    M   X   Instruction       Interpretation
05:CBDD  16   8   SEP #$20          ; Narrow before loading the byte selector.
05:CBDF   8   8   LDA #$08
05:CBE1   8   8   JSL $04B967       ; All three paths pass the selector with M8 and X8.
05:CBE5   8   8   RTS
```

### 05:CBE6

Classify remaining drift ticks and read a per-slot threshold.

```asm
; Source    M   X   Instruction       Interpretation
05:CBE6   8   8   DEC $35           ; Countdown runs from $60 to zero.
05:CBE8   8   8   BEQ $05:CC04      ; Zero schedules retirement and returns without a display call.
05:CBEA   8   8   LDA $35
05:CBEC   8   8   CMP #$30
05:CBEE   8   8   BPL $05:CC0F      ; For the initialized countdown, $30 through $5F always attempt submission.
05:CBF0   8   8   CMP #$20
05:CBF2   8   8   BPL $05:CBFE      ; Values $20 through $2F select the even-tick test.
05:CBF4   8   8   CMP $10           ; Opcode $C5 compares against direct-page byte +$10. This is not an immediate threshold of sixteen.
05:CBF6   8   8   BPL $05:CC0B      ; Branch when bit 7 of remaining minus the slot byte is clear.
05:CBF8   8   8   AND #$07          ; Otherwise require divisibility by eight.
05:CBFA   8   8   BNE $05:CC13      ; A nonzero remainder skips submission.
05:CBFC   8   8   BRA $05:CC0F
```

### 05:CBFE

Check even drift counts.

```asm
; Source    M   X   Instruction       Interpretation
05:CBFE   8   8   AND #$01
05:CC00   8   8   BNE $05:CC13      ; Odd remaining values skip submission.
05:CC02   8   8   BRA $05:CC0F
```

### 05:CC04

Mark debris for silent retirement.

```asm
; Source    M   X   Instruction       Interpretation
05:CC04   8   8   LDA #$04
05:CC06   8   8   STA $01           ; Set the deferred retirement state.
05:CC08   8   8   STA $02           ; Submode four suppresses the explosion on that next dispatch.
05:CC0A   8   8   RTS               ; Resume the drift caller at $05:CB90.
```

### 05:CC0B

Handle the additional one-in-four branch.

```asm
; Source    M   X   Instruction       Interpretation
05:CC0B   8   8   AND #$03          ; Mask the low two bits of the remaining byte.
05:CC0D   8   8   BNE $05:CC13      ; Skip submission unless both are zero.
05:CC0F   8   8   JSL $02D636       ; The selected display ticks still use the normal draw-window gate.
05:CC13   8   8   RTS
```

### 00:DCC0

Establish the body stride in the regular pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; Begin at $0D18.
00:DCC5  16   8   TCD
00:DCC6  16   8   SEP #$30          ; Force byte widths before checking the active slot.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF
00:DCCC   8   8   JSR $DD10         ; Call the actor dispatcher with D set to the slot address.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A nonzero loop flag leaves this normal continuation.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Step $40 bytes until the exclusive limit $10D8.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DC59

Establish projectile record geometry.

```asm
; Source    M   X   Instruction       Interpretation
00:DC59   8   8   REP #$20
00:DC5B  16   8   LDA #$1318        ; Begin at $1318.
00:DC5E  16   8   TCD
00:DC5F  16   8   SEP #$30          ; Narrow A and indexes for active-slot dispatch.
00:DC61   8   8   LDA $00
00:DC63   8   8   BEQ $00:DC68
00:DC65   8   8   JSR $DCA9         ; Call the projectile dispatcher.
00:DC68   8   8   LDA $1F26
00:DC6B   8   8   BNE $00:DC96      ; A nonzero loop flag leaves the normal path.
00:DC6D   8   8   REP #$21
00:DC6F  16   8   TDC
00:DC70  16   8   ADC #$0040        ; Advance $40 bytes. The exclusive limit $1518 permits eight records.
00:DC73  16   8   CMP #$1518
00:DC76  16   8   BCC $00:DC5E
00:DC78  16   8   SEP #$30
00:DC7A   8   8   RTS
```

### 02:E15C

Resolve the physical five-byte enemy definition for this ID.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Discard the adjacent parameter and keep the ID.
02:E165  16  16   DEC A             ; Subtract one before scaling.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; The scaled offset is 5 * ($1F - 1) = $96, placing the record at $06:E324.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Reset both speeds and acceleration bytes.
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01
02:E17F   8  16   LDA $E290,X       ; The third record byte is contact value six.
02:E182   8  16   STA $26
02:E184   8  16   LDA $E291,X       ; The fourth byte is initial HP $12.
02:E187   8  16   STA $27
02:E189   8  16   LDA $E292,X       ; The fifth byte is damage receiver nine.
02:E18C   8  16   STA $28
02:E18E   8  16   LDA $E28E,X       ; Use the first byte as assembly index $47.
02:E191   8  16   STA $16
02:E193   8  16   LDA $E28F,X       ; The second byte $4A is a lookup index.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X     ; Read the first bank $7F parameter table using that index.
02:E19F   8  16   STA $18
02:E1A1   8  16   LDA $7F8300,X     ; The second table supplies the initial flags.
02:E1A5   8  16   STA $11
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30          ; Return to byte mode.
02:E1AB   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X3-Tombort.md`
- `XSharp.Enemies.X3/Enemies/Functional/Tombort.cs`
- `XSharp.Enemies.X3/Enemies/Functional/TombortParts.cs`
- `XSharp.Tests/X3TombortReviewTests.cs`
- `XSharp.Tests/X3TombortCombatTests.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- TombortDebris.OnThink uses mask seven throughout the last 31 nonzero drift ticks. Native $05:CBF4 also allows mask three depending on +$10. For example, if +$10 is zero and four ticks remain, the native branch requests display and the C# mask suppresses it. The actual slot byte has not been measured. At expiry C# returns immediately, while the native caller completes its pose logic.
- Tombort.Data maps an unknown placement to 64 ticks. X3TombortReviewTests expects that for $40. With the native slot byte forced to $40, $06:C1A5 supplies zero. A continuing flight would require 256 integrated steps before the byte countdown reached zero again. With the reversal latch set, the sign test permits reversal after the first step. No surveyed placement uses this input.
- TombortWing.Submit follows an entity reference and Linked. It does not model the two distinct native submissions, raw address reuse or the low-byte-one case. No visible discrepancy is claimed without an ordered replay.
- The shot-count adapter, concurrent global weapon-column writes, alternate status states, special terrain and repeated nonlethal hits during fall were not exercised. Static ROM review only.
