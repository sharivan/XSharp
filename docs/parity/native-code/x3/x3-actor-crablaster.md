# X3 — Crablaster contact and discharge routing

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The packaged type 3 ID $11 occurs 19 times in stage 05, with eleven $00 and eight $B0 parameters. The body posts projectile ID $09, with subtype zero for sparks or one for the attached ring. Two branches qualify the prior collision analysis. A nonzero body +$3B skips the weapon scan but still reaches the player contact service. In the spark's last $30 ticks, odd post-decrement counts $2F through $21 branch to the ring's shared $04:F239 tail. It sets HP to $10 and attempts a weapon scan. Neither call alone guarantees damage.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body or projectile slot | +$00 | 1 | Activity byte. Ring initialization sets bit six. The owner check treats any nonzero byte as active. | `04:F096`, `04:F137` |
| Body or projectile slot | +$01 | 1 | Even main dispatch offset. Zero initializes, two runs, four retires and $0A handles drill hurt. | `07:B68F`, `07:B759`, `04:F02E`, `04:F046`, `04:F1A4` |
| Crablaster body | +$02 | 1 | Active offsets $00 walk, $02 rest, $04 volley, $06 discharge, $08 break. In routine four, zero selects lethal effects. | `07:B6B7`, `07:B724`, `07:B74F`, `07:B755`, `07:B7CF` |
| Projectile slot | +$02 | 1 | Flight zero, ring two or blinking spark four. Cleanup only touches the parent if this byte is zero. | `04:F048`, `04:F060`, `04:F123`, `04:F1A6`, `04:F1E3` |
| Body or projectile slot | +$05 | 2 | Integer X in pixels. Spark and ring copies leave the preceding fractional byte intact. | `07:B8EA`, `07:B972`, `07:B9B6`, `04:F15E`, `04:F213` |
| Body or projectile slot | +$08 | 2 | Integer Y in pixels. Followed by a live ring, omitted during the delayed cleanup. | `07:B97B`, `07:B9BB`, `04:F159` |
| Body or projectile slot | +$0A | 1 | Actor ID. Enemy $11 and projectile $09 index different word tables. | `00:DD20`, `00:DCB9`, `07:B93D`, `07:B996` |
| Crablaster body | +$0B | 1 | Placement parameter. Bit seven is copied into saved orientation. The sampled values are $00 and $B0. | `07:B6AD`, `07:B6AF` |
| Projectile slot | +$0B | 1 | Zero for sparks and one for the ring. Doubled for two local initializer pointers. | `07:B954`, `07:B9AF`, `04:F04C`, `04:F04E` |
| Body or projectile slot | +$0E | 1 | Submission byte. Zero retires the ordinary body and gates the contact services. | `07:B71C`, `04:CB3A`, `04:F23D` |
| Crablaster body | +$0F | 1 | Animation flags. Bit seven ends a stride and the low nibble supplies integer shift magnitude. | `07:B766`, `07:B8C8`, `07:B8CA` |
| Crablaster body | +$10 | 1 | Saved orientation including placement bit seven. Copied to both types of child. | `07:B6B3`, `07:B7B6`, `07:B94F`, `07:B9A8` |
| Crablaster body | +$11 | 1 | Live flags. Bit six reverses horizontal probe and shift. Bit seven reverses Y probes. | `07:B716`, `07:B7B0`, `07:B8D1`, `07:B8F8`, `07:B904` |
| Projectile slot | +$1A | 2 | Signed 8.8 X speed. Spark lookup selects -361 or +361 subpixels per update. | `04:F07C`, `04:F07F` |
| Projectile slot | +$1C | 2 | Signed 8.8 upward speed. Ceiling reverses the sign. | `04:F081`, `04:F084` |
| Body or projectile slot | +$20 | 2 | Contact descriptor word in DB $06. Body $BDC3, spark $D1F9, ring $D203. | `07:B6CE`, `04:F089`, `04:F0A9` |
| Body or projectile slot | +$26 | 1 | Contact damage. Body setup obtains two from $06:E2E0. Children use three. | `07:B6A1`, `04:F05A`, `04:F09A`, `04:CD6E` |
| Body or projectile slot | +$27 | 1 | HP and high flag. Body starts at twelve, sparks three, ring eight. The shared scan tail writes sixteen. | `07:B739`, `04:F05C`, `04:F09E`, `04:F1EB`, `04:F23B` |
| Projectile slot | +$28 | 1 | Damage receiver. Spark one, ring two. | `04:F06C`, `04:F0AF` |
| Crablaster body | +$29 | 2 | Signed byte probe offsets X then Y. First probe uses plus or minus 24 and 9. The second substitutes plus or minus 17 vertically. | `07:B900`, `07:B90C`, `07:B91D` |
| Crablaster body | +$30 | 1 | Cooldown. A threshold-crossing drill response clears it before shell loss. | `07:B6E3`, `07:B709` |
| Crablaster body | +$35 | 1 | Shift latch. Set when displacement is used, cleared at remaining animation duration one or when a new walk is accepted. | `07:B79F`, `07:B8CF`, `07:B8F3` |
| Crablaster body | +$36 | 1 | Rest countdown. Reloaded to nine at stride end or one by the child release path. | `07:B76F`, `07:B786`, `04:F1FA` |
| Crablaster body | +$37 | 1 | Attack timer in active updates. A turn writes one. Stage changes can reload four, 29, 48 or 144. | `07:B6C5`, `07:B7BC`, `07:B819`, `07:B83B`, `07:B886`, `07:B8A5` |
| Crablaster body | +$38 | 1 | Volley selector or discharge stage. Only stage one requests the ring. Patrol turns preserve this byte until release resets it. | `07:B825`, `07:B82A`, `07:B83F`, `07:B867`, `07:B883`, `04:F1F5` |
| Crablaster body | +$39 | 1 | Stride counter. Exact equality to seven forces a turn. Ring release writes six. | `07:B771`, `07:B7B8`, `07:B924`, `04:F1FF` |
| Crablaster body | +$3A | 1 | Broken shell latch. Set when action eight starts the discharge. | `07:B6BB`, `07:B735`, `07:B7BE`, `07:B8A9` |
| Crablaster body | +$3B | 1 | Nonzero suppresses the body's weapon scan only. Set after the allocation attempt and cleared by ring release. | `07:B729`, `07:B72B`, `07:B85F`, `04:F202` |
| Projectile slot | +$36 | 1 | Signed release countdown. Decrement through zero before the negative branch permits cleanup. | `04:F19E`, `04:F1ED`, `04:F1EF` |
| Projectile slot | +$38 | 1 | Four-way spark selector or cached ring stage, depending on subtype. | `07:B964`, `04:F072`, `04:F0B5`, `04:F14C`, `04:F187` |
| Projectile slot | +$3C | 1 | Spark timer. The first 96 ticks decrement after movement. The last 48 decrement before movement. | `04:F070`, `04:F118`, `04:F11F`, `04:F1A9` |
| Projectile slot | +$3D | 1 | Set means bypass the delayed release. A destructive transition clears it. | `04:F0B7`, `04:F198`, `04:F1A0`, `04:F1E7` |
| Projectile slot | +$3E | 2 | Parent direct-page offset in low WRAM, copied from D without a generation tag. | `07:B9BE`, `07:B9BF`, `04:F135`, `04:F152`, `04:F1F3`, `04:F20E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA51` | `5C FB` | `00` | `00:FB5C` | `00:DD24` | Enemy ID $11, offset $22 from $FA2F. |
| `00:FB5D` | `8F B6 07` | encoded | `07:B68F` | `00:FB5C` | Body dispatch. |
| `00:F8EA` | `66 F9` | `00` | `00:F966` | `00:DCBD` | Projectile ID $09, offset $12 from $F8D8. |
| `00:F967` | `2E F0 04` | encoded | `04:F02E` | `00:F966` | Shared projectile dispatch. |
| `07:B695` | `A1 B6` | `07` | `07:B6A1` | `07:B691` | Body setup. |
| `07:B697` | `14 B7` | `07` | `07:B714` | `07:B691` | Active body. |
| `07:B699` | `CB B7` | `07` | `07:B7CB` | `07:B691` | Body retirement. |
| `07:B69B` | `DF B6` | `07` | `07:B6DF` | `07:B691` | Alternate response. |
| `07:B69D` | `EC B6` | `07` | `07:B6EC` | `07:B691` | Resume. |
| `07:B69F` | `F2 B6` | `07` | `07:B6F2` | `07:B691` | Drill response. |
| `07:B75C` | `66 B7` | `07` | `07:B766` | `07:B726` | Walk. |
| `07:B75E` | `86 B7` | `07` | `07:B786` | `07:B726` | Rest. |
| `07:B760` | `17 B8` | `07` | `07:B817` | `07:B726` | Volley. |
| `07:B762` | `39 B8` | `07` | `07:B839` | `07:B726` | Discharge. |
| `07:B764` | `89 B8` | `07` | `07:B889` | `07:B726` | Shell loss. |
| `07:B6A2` | `5C E1 02` | encoded | `02:E15C` | `07:B6A1` | Initialize five-byte enemy row. |
| `07:B72E` | `74 CB 04` | encoded | `04:CB74` | `07:B72D` | Optional weapon check. |
| `07:B746` | `31 CB 04` | encoded | `04:CB31` | `07:B745` | Player contact even with +$3B set. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Contact overlap test. |
| `04:CB57` | `6A CD` | `04` | `04:CD6A` | `04:CB56` | Player response. |
| `07:B828` | `30 B9` | `07` | `07:B930` | `07:B827` | Left request. |
| `07:B82D` | `30 B9` | `07` | `07:B930` | `07:B82C` | Right request. |
| `07:B85B` | `89 B9` | `07` | `07:B989` | `07:B85A` | Attached discharge. |
| `07:B933` | `DE D8 02` | encoded | `02:D8DE` | `07:B932` | Spark allocation. |
| `07:B98C` | `DE D8 02` | encoded | `02:D8DE` | `07:B98B` | Ring allocation. |
| `04:F034` | `40 F0` | `04` | `04:F040` | `04:F030` | Projectile initialization. |
| `04:F036` | `F2 F0` | `04` | `04:F0F2` | `04:F030` | Active projectile. |
| `04:F038` | `E3 F1` | `04` | `04:F1E3` | `04:F030` | Projectile retirement. |
| `04:F03A` | `C0 F0` | `04` | `04:F0C0` | `04:F030` | Alternate response. |
| `04:F03C` | `CD F0` | `04` | `04:F0CD` | `04:F030` | Resume. |
| `04:F03E` | `D3 F0` | `04` | `04:F0D3` | `04:F030` | Hurt response. |
| `04:F054` | `58 F0` | `04` | `04:F058` | `04:F050` | Spark setup. |
| `04:F056` | `94 F0` | `04` | `04:F094` | `04:F050` | Ring setup. |
| `04:F0FA` | `00 F1` | `04` | `04:F100` | `04:F0F6` | Flight. |
| `04:F0FC` | `2D F1` | `04` | `04:F12D` | `04:F0F6` | Parent tracking. |
| `04:F0FE` | `A9 F1` | `04` | `04:F1A9` | `04:F0F6` | Blinking spark. |
| `04:F167` | `74 CB 04` | encoded | `04:CB74` | `04:F166` | Ring weapon scan. |
| `04:F208` | `33 D9 02` | encoded | `02:D933` | `04:F207` | Release the slot. |
| `04:F23E` | `74 CB 04` | encoded | `04:CB74` | `04:F23D` | Shared tail after ring countdown or an odd spark tick. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD20

Body ID dispatch in a $40-byte slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DD20   8   8   LDA $0A           ; D spans $0D18 to $1098 in the ordinary enemy loop, byte widths from $00:DCC6.
00:DD22   8   8   ASL A             ; Double ID $11.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Bank-zero word at $FA2F plus $22.
```

### 00:FB5C

Enemy veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FB5C   8   8   JSL $07B68F       ; Long call to the Crablaster body.
00:FB60   8   8   RTS
```

### 00:DCB9

Projectile ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DCB9   8   8   LDA $0A           ; D spans $1318 to $14D8 in steps of $40. Byte widths from $00:DC5F.
00:DCBB   8   8   ASL A             ; Double projectile ID $09.
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; Read bank-zero word at $F8D8 plus $12.
```

### 00:F966

Projectile veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F966   8   8   JSL $04F02E       ; Both child types use one controller.
00:F96A   8   8   RTS
```

### 07:B68F

Dispatch six body routines.

```asm
; Source    M   X   Instruction       Interpretation
07:B68F   8   8   LDX $01           ; Use +$01 as an even byte offset.
07:B691   8   8   JSR ($B695,X)     ; Index six local words for offsets $00 through $0A.
07:B694   8   8   RTL
```

### 07:B6A1

Initialize the body.

```asm
; Source    M   X   Instruction       Interpretation
07:B6A1   8   8   JSL $02E15C       ; $02:E15C indexes DB:$E28E by five times ID minus five. For $11 with DB=$06, $E2DE supplies $20,$11, damage 2, HP 12 and receiver 2.
07:B6A5   8   8   LDA #$06
07:B6A7   8   8   STA $12           ; Set +$12 to six.
07:B6A9   8   8   JSL $02E13F       ; Face the player using integer X.
07:B6AD   8   8   LDA $0B
07:B6AF   8   8   AND #$80          ; Keep only the ceiling bit from the placement parameter.
07:B6B1   8   8   ORA $11
07:B6B3   8   8   STA $10           ; Save the combined flags.
07:B6B5   8   8   LDA #$04
07:B6B7   8   8   STA $02           ; Begin in volley action $04.
07:B6B9   8   8   STZ $35           ; Clear the stride latch.
07:B6BB   8   8   STZ $3A           ; Shell intact.
07:B6BD   8   8   STZ $3B           ; Enable weapon checks.
07:B6BF   8   8   STZ $39           ; Start with no completed strides.
07:B6C1   8   8   STZ $2F
07:B6C3   8   8   LDA #$30
07:B6C5   8   8   STA $37           ; Load 48 active ticks.
07:B6C7   8   8   STZ $38           ; Reset volley phase.
07:B6C9   8   8   REP #$20          ; Use word A for descriptor and speeds.
07:B6CB  16   8   LDA #$BDC3
07:B6CE  16   8   STA $20           ; Body descriptor $06:BDC3.
07:B6D0  16   8   STZ $1A           ; Clear VX and VY.
07:B6D2  16   8   STZ $1C
07:B6D4  16   8   SEP #$20
07:B6D6   8   8   STZ $1E           ; Clear vertical acceleration.
07:B6D8   8   8   LDA #$00
07:B6DA   8   8   JSL $04B967       ; Select the initial script.
07:B6DE   8   8   RTS
```

### 07:B6DF

Alternate routine $06.

```asm
; Source    M   X   Instruction       Interpretation
07:B6DF   8   8   LDA $33
07:B6E1   8   8   BMI $07:B6E7      ; Negative +$33 calls the shared handler immediately.
07:B6E3   8   8   DEC $30
07:B6E5   8   8   BNE $07:B714      ; A nonzero countdown continues into ordinary action.
07:B6E7   8   8   JSL $02DB3F       ; Call the common transition.
07:B6EB   8   8   RTS
```

### 07:B6EC

Return from routine $08.

```asm
; Source    M   X   Instruction       Interpretation
07:B6EC   8   8   LDA #$02
07:B6EE   8   8   STA $01           ; Restore routine $02.
07:B6F0   8   8   BRA $07:B714      ; Process its action now.
```

### 07:B6F2

Drill response precedes ordinary action.

```asm
; Source    M   X   Instruction       Interpretation
07:B6F2   8   8   LDA $10
07:B6F4   8   8   TSB $11           ; Merge saved flags.
07:B6F6   8   8   JSL $02DDF6       ; Call the shared hurt handler.
07:B6FA   8   8   LDA $3A
07:B6FC   8   8   BNE $07:B708      ; An already broken shell bypasses this threshold check.
07:B6FE   8   8   LDA $27
07:B700   8   8   BEQ $07:B74F      ; Zero HP queues destruction.
07:B702   8   8   BMI $07:B74F      ; The sign bit also queues destruction on this path.
07:B704   8   8   CMP #$05
07:B706   8   8   BMI $07:B709      ; Positive HP below five ends the delay early.
07:B708   8   8   RTS
```

### 07:B709

Prepare shell loss after drill damage.

```asm
; Source    M   X   Instruction       Interpretation
07:B709   8   8   STZ $30           ; Clear the cooldown.
07:B70B   8   8   LDA #$02
07:B70D   8   8   STA $01           ; Restore ordinary routine.
07:B70F   8   8   LDA #$08
07:B711   8   8   STA $02           ; Queue shell break action $08.
07:B713   8   8   RTS
```

### 07:B714

Submit, run the action, then route contacts.

```asm
; Source    M   X   Instruction       Interpretation
07:B714   8   8   LDA $10
07:B716   8   8   TSB $11           ; Merge saved flags.
07:B718   8   8   JSL $02D636       ; Update visibility using the previous scroll.
07:B71C   8   8   LDA $0E
07:B71E   8   8   BEQ $07:B753      ; Zero +$0E requests quiet retirement before the action.
07:B720   8   8   JSL $04B94A       ; Advance the animation.
07:B724   8   8   LDX $02
07:B726   8   8   JSR ($B75C,X)     ; Use even action offsets $00 through $08.
07:B729   8   8   LDA $3B           ; Read the latch after the action can change it.
07:B72B   8   8   BNE $07:B745      ; Nonzero jumps to $B745, the player contact call itself.
07:B72D   8   8   JSL $04CB74       ; Test weapons only when the latch is clear.
07:B731   8   8   BEQ $07:B745      ; No hit still reaches player contact.
07:B733   8   8   BMI $07:B74F      ; A negative result selects lethal cleanup.
07:B735   8   8   LDA $3A
07:B737   8   8   BNE $07:B741      ; Already broken skips the shell threshold.
07:B739   8   8   LDA $27
07:B73B   8   8   AND #$7F          ; Test the low seven HP bits.
07:B73D   8   8   CMP #$05
07:B73F   8   8   BMI $07:B74A      ; Below five queues shell break and returns without this contact call.
07:B741   8   8   LDA #$0E
07:B743   8   8   TRB $11           ; Clear flag bits $0E.
07:B745   8   8   JSL $04CB31       ; Invoke contact independently of +$3B. Actual damage remains conditional.
07:B749   8   8   RTS
```

### 07:B74A

Queue shell break.

```asm
; Source    M   X   Instruction       Interpretation
07:B74A   8   8   LDA #$08
07:B74C   8   8   STA $02           ; The following ordinary action handles it.
07:B74E   8   8   RTS
```

### 07:B74F

Lethal cleanup.

```asm
; Source    M   X   Instruction       Interpretation
07:B74F   8   8   STZ $02           ; Zero distinguishes destruction from offscreen retirement.
07:B751   8   8   BRA $07:B757      ; Share the routine write.
```

### 07:B753

Quiet retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:B753   8   8   LDA #$02
07:B755   8   8   STA $02           ; Use nonzero action $02 to bypass destruction effects.
07:B757   8   8   LDA #$04
07:B759   8   8   STA $01           ; Schedule routine $04.
07:B75B   8   8   RTS
```

### 04:CB31

Contact entry reached with the discharge latch set.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10          ; Widen indexes only.
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A      ; Nonzero HP permits the next tests.
04:CB37   8  16   JMP $CBBF         ; Zero uses the common no-hit return.
```

### 04:CB3A

Test the player contact route.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; Require nonzero submission byte.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; Global lock suppresses contact.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59      ; Nonzero $0A62 routes to the alternate target.
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59      ; So does nonzero $0A60.
04:CB4D   8  16   LDX #$09D8        ; Select player $09D8.
04:CB50   8  16   JSL $04CC5C       ; Check overlap using both descriptors.
04:CB54   8  16   BCC $04:CB6F      ; Carry clear rejects the contact.
04:CB56   8  16   JMP $CD6A         ; Carry set enters the player response.
```

### 04:CB59

Alternate target route.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8
04:CB5C   8  16   BEQ $04:CB6F      ; Require an active record.
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F      ; Reject a busy receiver.
04:CB63   8  16   LDX #$0CC8
04:CB66   8  16   JSL $04CC5C       ; Check overlap with $0CC8.
04:CB6A   8  16   BCC $04:CB6F      ; Carry clear skips response.
04:CB6C   8  16   JMP $CE8F         ; Enter the alternate damage path.
```

### 04:CB6F

No contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Return to byte indexes.
04:CB71   8   8   LDA #$00          ; Return zero.
04:CB73   8   8   RTL
```

### 04:CD6A

Start player response.

```asm
; Source    M   X   Instruction       Interpretation
04:CD6A   8  16   SEP #$20
04:CD6C   8  16   REP #$10
04:CD6E   8  16   LDA $26           ; Read contact damage at +$26.
04:CD70   8  16   BEQ $04:CD65      ; Zero returns without setting these flags.
04:CD72   8  16   BMI $04:CD65      ; Negative damage also exits.
04:CD74   8  16   INC $0A08         ; Increment player +$30.
04:CD77   8  16   INC $0A62         ; Increment player +$8A before subsequent damage modifiers.
04:CD7A   8  16   LDA $26
04:CD7C   8  16   STA $0000
```

### 07:B766

Walk action.

```asm
; Source    M   X   Instruction       Interpretation
07:B766   8   8   LDA $0F
07:B768   8   8   BMI $07:B76D      ; Negative animation flags finish a stride.
07:B76A   8   8   JMP $B8C4         ; Otherwise update the integer X displacement.
```

### 07:B76D

End one stride.

```asm
; Source    M   X   Instruction       Interpretation
07:B76D   8   8   LDA #$09
07:B76F   8   8   STA $36           ; Load nine rest ticks.
07:B771   8   8   INC $39           ; Count this stride even if it made no shift.
07:B773   8   8   LDA #$02
07:B775   8   8   STA $02           ; Enter rest.
07:B777   8   8   LDA $3A
07:B779   8   8   BNE $07:B77F      ; A broken shell selects script one.
07:B77B   8   8   LDA #$00
07:B77D   8   8   BRA $07:B781      ; Otherwise use script zero.
```

### 07:B77F

Select rest pose.

```asm
; Source    M   X   Instruction       Interpretation
07:B77F   8   8   LDA #$01
07:B781   8   8   JSL $04B967       ; Restart the chosen script.
07:B785   8   8   RTS
```

### 07:B786

Decide whether to walk again.

```asm
; Source    M   X   Instruction       Interpretation
07:B786   8   8   DEC $36
07:B788   8   8   BNE $07:B7AF      ; Return while rest is nonzero.
07:B78A   8   8   JSR $B924         ; Test exact step count seven.
07:B78D   8   8   BNE $07:B7B0      ; Turn before probing on equality.
07:B78F   8   8   JSR $B8F6         ; Probe the forward point nine pixels toward support.
07:B792   8   8   BIT #$03
07:B794   8   8   BNE $07:B7B0      ; Either low bit set blocks walking.
07:B796   8   8   JSR $B913         ; Reuse horizontal offset for the seventeen-pixel test.
07:B799   8   8   AND #$07
07:B79B   8   8   BEQ $07:B7B0      ; No low three bits means unsupported.
07:B79D   8   8   STZ $02           ; Select walk.
07:B79F   8   8   STZ $35           ; Clear the displacement latch.
07:B7A1   8   8   LDA $3A
07:B7A3   8   8   BNE $07:B7A9      ; Broken shell takes selector $0D.
07:B7A5   8   8   LDA #$02
07:B7A7   8   8   BRA $07:B7AB      ; Intact shell takes selector $02.
```

### 07:B7A9

Begin a stride.

```asm
; Source    M   X   Instruction       Interpretation
07:B7A9   8   8   LDA #$0D
07:B7AB   8   8   JSL $04B967       ; Start the selected walk script.
07:B7AF   8   8   RTS
```

### 07:B7B0

Turn without clearing the discharge stage.

```asm
; Source    M   X   Instruction       Interpretation
07:B7B0   8   8   LDA $11
07:B7B2   8   8   EOR #$40          ; Toggle horizontal bit $40.
07:B7B4   8   8   STA $11           ; Store live and saved flags.
07:B7B6   8   8   STA $10
07:B7B8   8   8   STZ $39           ; Restart stride count.
07:B7BA   8   8   LDA #$01
07:B7BC   8   8   STA $37           ; Schedule the next attack state for one tick.
07:B7BE   8   8   LDA $3A
07:B7C0   8   8   BEQ $07:B7C6      ; Intact shell returns to volley.
07:B7C2   8   8   LDA #$06
07:B7C4   8   8   BRA $07:B7C8      ; Broken shell resumes discharge.
```

### 07:B7C6

Commit turn action.

```asm
; Source    M   X   Instruction       Interpretation
07:B7C6   8   8   LDA #$04
07:B7C8   8   8   STA $02           ; Store $04 or $06, retaining +$38.
07:B7CA   8   8   RTS
```

### 07:B7CB

Destroy the body or skip straight to release.

```asm
; Source    M   X   Instruction       Interpretation
07:B7CB   8   8   LDA $10
07:B7CD   8   8   TSB $11           ; Merge orientation.
07:B7CF   8   8   LDA $02
07:B7D1   8   8   BNE $07:B812      ; A nonzero action jumps to release without drops.
07:B7D3   8   8   LDA #$02
07:B7D5   8   8   STA $0000         ; Set shared effect arguments.
07:B7D8   8   8   LDA #$2B
07:B7DA   8   8   STA $0001
07:B7DD   8   8   LDA #$00
07:B7DF   8   8   JSL $02D96D       ; Request fragment zero.
07:B7E3   8   8   LDA #$01
07:B7E5   8   8   JSL $02D96D       ; Request fragment one.
07:B7E9   8   8   LDA #$02
07:B7EB   8   8   JSL $02D96D       ; Request fragment two.
07:B7EF   8   8   LDA #$03
07:B7F1   8   8   JSL $02D96D       ; Request fragment three.
07:B7F5   8   8   JSL $04D6E0       ; Trigger the common explosion.
07:B7F9   8   8   LDX $1F2F         ; Read the finishing column.
07:B7FC   8   8   LDA $BC26,X       ; Consult DB:$BC26 plus column.
07:B7FF   8   8   BEQ $07:B80C      ; Zero selects row five.
07:B801   8   8   DEC A
07:B802   8   8   BEQ $07:B808      ; One selects row seven.
07:B804   8   8   LDA #$08
07:B806   8   8   BRA $07:B80E      ; Other nonzero values choose row eight.
```

### 07:B808

Select health row.

```asm
; Source    M   X   Instruction       Interpretation
07:B808   8   8   LDA #$07
07:B80A   8   8   BRA $07:B80E      ; Pass seven to the common drop helper.
```

### 07:B80C

Drop and release.

```asm
; Source    M   X   Instruction       Interpretation
07:B80C   8   8   LDA #$05
07:B80E   8   8   JSL $04D5E5       ; Roll the selected row.
07:B812   8   8   JSL $02D917       ; Release the body and clear its optional source marker.
07:B816   8   8   RTS
```

### 07:B817

Volley stage zero.

```asm
; Source    M   X   Instruction       Interpretation
07:B817   8   8   SEP #$20
07:B819   8   8   DEC $37
07:B81B   8   8   BNE $07:B838      ; Wait for countdown zero.
07:B81D   8   8   LDA $38
07:B81F   8   8   BNE $07:B834      ; An existing stage ends the volley.
07:B821   8   8   LDA #$30
07:B823   8   8   STA $37           ; Reload 48 ticks.
07:B825   8   8   STZ $38           ; Select the left request.
07:B827   8   8   JSR $B930         ; Attempt the first allocation.
07:B82A   8   8   INC $38           ; Select the right request regardless of success.
07:B82C   8   8   JSR $B930         ; Attempt the second independently.
07:B82F   8   8   LDA #$01
07:B831   8   8   STA $38           ; Retain stage one.
07:B833   8   8   RTS
```

### 07:B834

Leave volley.

```asm
; Source    M   X   Instruction       Interpretation
07:B834   8   8   STZ $38           ; Reset stage.
07:B836   8   8   STZ $02           ; Select walk.
07:B838   8   8   RTS
```

### 07:B839

Discharge countdown and stage selection.

```asm
; Source    M   X   Instruction       Interpretation
07:B839   8   8   SEP #$30          ; Force byte registers.
07:B83B   8   8   DEC $37
07:B83D   8   8   BNE $07:B888      ; Wait while the decremented timer is nonzero.
07:B83F   8   8   LDA $38
07:B841   8   8   CMP #$01
07:B843   8   8   BEQ $07:B85A      ; Only stage one requests a ring.
07:B845   8   8   CMP #$02
07:B847   8   8   BEQ $07:B86A      ; Stage two starts the long hold.
07:B849   8   8   CMP #$03
07:B84B   8   8   BEQ $07:B871      ; Stage three starts the short hold.
07:B84D   8   8   CMP #$04
07:B84F   8   8   BEQ $07:B878      ; Stage four resumes patrol.
07:B851   8   8   LDA #$01
07:B853   8   8   STA $38           ; Initial stage enters one.
07:B855   8   8   LDA #$1D
07:B857   8   8   STA $37           ; Wait another 29 active ticks.
07:B859   8   8   RTS
```

### 07:B85A

Attempt one attached ring.

```asm
; Source    M   X   Instruction       Interpretation
07:B85A   8   8   JSR $B989         ; Call the allocation path.
07:B85D   8   8   LDA #$01
07:B85F   8   8   STA $3B           ; Set the body latch without testing allocation success.
07:B861   8   8   LDA #$1D
07:B863   8   8   STA $37           ; Reload 29 ticks.
07:B865   8   8   LDA #$04
07:B867   8   8   STA $38           ; Enter stage four on success or failure.
07:B869   8   8   RTS
```

### 07:B86A

Set up the long hold.

```asm
; Source    M   X   Instruction       Interpretation
07:B86A   8   8   LDA #$90
07:B86C   8   8   XBA               ; Save 144 in the hidden accumulator byte.
07:B86D   8   8   LDA #$03
07:B86F   8   8   BRA $07:B883      ; Share the stage and timer stores.
```

### 07:B871

Set up the short hold.

```asm
; Source    M   X   Instruction       Interpretation
07:B871   8   8   LDA #$1D
07:B873   8   8   XBA               ; Save 29 for the same timer store.
07:B874   8   8   LDA #$04
07:B876   8   8   BRA $07:B883      ; Commit stage four.
```

### 07:B878

Resume patrol or commit the selected hold.

```asm
; Source    M   X   Instruction       Interpretation
07:B878   8   8   LDA #$01
07:B87A   8   8   STA $36           ; Initialize rest counter to one.
07:B87C   8   8   STZ $02           ; Select walk.
07:B87E   8   8   LDA #$00
07:B880   8   8   XBA               ; Save timer zero for patrol.
07:B881   8   8   LDA #$02
07:B883   8   8   STA $38           ; Store stage two for patrol, three or four for a hold.
07:B885   8   8   XBA
07:B886   8   8   STA $37           ; Recover the timer via XBA.
07:B888   8   8   RTS
```

### 07:B889

Break the shell.

```asm
; Source    M   X   Instruction       Interpretation
07:B889   8   8   LDA #$02
07:B88B   8   8   STA $0000         ; Set scratch arguments for the fragments.
07:B88E   8   8   LDA #$2B
07:B890   8   8   STA $0001
07:B893   8   8   LDA #$02
07:B895   8   8   STA $01           ; Use active routine two.
07:B897   8   8   LDA #$06
07:B899   8   8   STA $02           ; Select discharge.
07:B89B   8   8   STZ $38           ; Reset stage.
07:B89D   8   8   LDA #$01
07:B89F   8   8   JSL $04B967       ; Start the exposed script.
07:B8A3   8   8   LDA #$04
07:B8A5   8   8   STA $37           ; Seed four ticks.
07:B8A7   8   8   LDA #$01
07:B8A9   8   8   STA $3A           ; Mark the shell broken.
07:B8AB   8   8   LDA #$04
07:B8AD   8   8   JSL $02D9C0       ; Request selector four.
07:B8B1   8   8   LDA #$05
07:B8B3   8   8   JSL $02D9C0       ; Request five.
07:B8B7   8   8   LDA #$06
07:B8B9   8   8   JSL $02D9C0       ; Request six.
07:B8BD   8   8   LDA #$07
07:B8BF   8   8   JSL $02D9C0       ; Request seven.
07:B8C3   8   8   RTS
```

### 07:B8C4

Apply a single signed animation shift.

```asm
; Source    M   X   Instruction       Interpretation
07:B8C4   8   8   LDA $35
07:B8C6   8   8   BNE $07:B8EE      ; If already applied, check the remaining duration.
07:B8C8   8   8   LDA $0F
07:B8CA   8   8   AND #$0F          ; Extract the low nibble.
07:B8CC   8   8   BEQ $07:B8F5      ; A zero shift returns immediately.
07:B8CE   8   8   TAX
07:B8CF   8   8   INC $35           ; Latch this shift.
07:B8D1   8   8   LDA $11
07:B8D3   8   8   BIT #$40
07:B8D5   8   8   REP #$20          ; Widen A, preserving the Z flag from the direction test.
07:B8D7  16   8   BEQ $07:B8E3      ; Bit six clear keeps a positive displacement.
07:B8D9  16   8   TXA
07:B8DA  16   8   EOR #$FFFF        ; Negate the magnitude for leftward movement.
07:B8DD  16   8   INC A
07:B8DE  16   8   ORA #$FF00
07:B8E1  16   8   BRA $07:B8E7      ; Share the word add.
```

### 07:B8E3

Update the integer X word only.

```asm
; Source    M   X   Instruction       Interpretation
07:B8E3  16   8   TXA
07:B8E4  16   8   AND #$00FF        ; Zero-extend the positive nibble.
07:B8E7  16   8   CLC
07:B8E8  16   8   ADC $05
07:B8EA  16   8   STA $05           ; Store X without touching its fraction.
07:B8EC  16   8   SEP #$20          ; Return to byte mode.
07:B8EE   8   8   LDA $13
07:B8F0   8   8   DEC A
07:B8F1   8   8   BNE $07:B8F5      ; Only a remaining duration of one clears the latch.
07:B8F3   8   8   STZ $35           ; Rearm for a later animation step.
07:B8F5   8   8   RTS
```

### 07:B8F6

First terrain probe.

```asm
; Source    M   X   Instruction       Interpretation
07:B8F6   8   8   LDX #$09
07:B8F8   8   8   LDA $11
07:B8FA   8   8   BIT #$80
07:B8FC   8   8   BEQ $07:B900      ; Use +9 on floor or -9 on ceiling.
07:B8FE   8   8   LDX #$F7
07:B900   8   8   STX $2A           ; Write signed Y offset.
07:B902   8   8   LDX #$18
07:B904   8   8   LDA $11
07:B906   8   8   BIT #$40
07:B908   8   8   BEQ $07:B90C      ; Use +24 or -24 according to facing.
07:B90A   8   8   LDX #$E8
07:B90C   8   8   STX $29           ; Store signed X offset.
07:B90E   8   8   JSL $04BE4F       ; Read the map attribute.
07:B912   8   8   RTS
```

### 07:B913

Second terrain probe.

```asm
; Source    M   X   Instruction       Interpretation
07:B913   8   8   LDX #$11
07:B915   8   8   LDA $11
07:B917   8   8   BIT #$80
07:B919   8   8   BEQ $07:B91D      ; Select +17 or -17.
07:B91B   8   8   LDX #$EF
07:B91D   8   8   STX $2A           ; Replace Y only.
07:B91F   8   8   JSL $04BE4F       ; Sample with the previous horizontal offset.
07:B923   8   8   RTS
```

### 07:B924

Check the patrol limit.

```asm
; Source    M   X   Instruction       Interpretation
07:B924   8   8   LDA $39
07:B926   8   8   CMP #$07
07:B928   8   8   BNE $07:B92D      ; A nonmatching byte returns zero. This is equality rather than a range check.
07:B92A   8   8   LDA #$01          ; Return one on seven.
07:B92C   8   8   RTS
```

### 07:B92D

Continue probing.

```asm
; Source    M   X   Instruction       Interpretation
07:B92D   8   8   LDA #$00          ; Return zero.
07:B92F   8   8   RTS
```

### 07:B930

Reserve a spark slot.

```asm
; Source    M   X   Instruction       Interpretation
07:B930   8   8   REP #$10          ; Widen indexes for slot addresses.
07:B932   8  16   JSL $02D8DE       ; Request one of eight $40-byte slots.
07:B936   8  16   BNE $07:B986      ; Failure bypasses all slot writes.
07:B938   8  16   INC $0000,X       ; Activate the free record.
07:B93B   8  16   LDA #$09
07:B93D   8  16   STA $000A,X       ; Store ID $09.
07:B940   8  16   LDA $18
07:B942   8  16   STA $0018,X       ; Copy +$18 and +$16.
07:B945   8  16   LDA $16
07:B947   8  16   STA $0016,X
07:B94A   8  16   LDA #$06
07:B94C   8  16   STA $0012,X       ; Seed +$12.
07:B94F   8  16   LDA $10
07:B951   8  16   STA $0011,X       ; Copy parent orientation.
07:B954   8  16   STZ $000B,X       ; Subtype zero selects spark.
07:B957   8  16   BIT #$80
07:B959   8  16   BEQ $07:B962      ; Floor uses selector zero or one.
07:B95B   8  16   LDA $38
07:B95D   8  16   CLC
07:B95E   8  16   ADC #$02          ; Ceiling adds two.
07:B960   8  16   BRA $07:B964      ; Share the muzzle selector store.
```

### 07:B962

Initialize integer spark coordinates.

```asm
; Source    M   X   Instruction       Interpretation
07:B962   8  16   LDA $38
07:B964   8  16   STA $0038,X       ; Save the four-way selector.
07:B967   8  16   ASL A             ; Multiply by four for signed X,Y word pairs.
07:B968   8  16   ASL A
07:B969   8  16   REP #$20          ; Widen A for position math.
07:B96B  16  16   TAY
07:B96C  16  16   LDA $05
07:B96E  16  16   CLC
07:B96F  16  16   ADC $BDCD,Y       ; $06:BDCD gives -16 or +16.
07:B972  16  16   STA $0005,X       ; Store integer X.
07:B975  16  16   LDA $08
07:B977  16  16   CLC
07:B978  16  16   ADC $BDCF,Y       ; $06:BDCF gives -10 or +10.
07:B97B  16  16   STA $0008,X       ; Store integer Y, keeping fractions.
07:B97E  16  16   SEP #$30          ; Restore byte widths.
07:B980   8   8   LDA #$38
07:B982   8   8   JSL $01802B       ; Issue the success-only request.
07:B986   8   8   SEP #$10          ; Both exits normalize indexes.
07:B988   8   8   RTS
```

### 07:B989

Reserve the ring and link it to the body.

```asm
; Source    M   X   Instruction       Interpretation
07:B989   8   8   REP #$10          ; Use wide indexes and byte A.
07:B98B   8  16   JSL $02D8DE       ; Use the same projectile pool.
07:B98F   8  16   BNE $07:B9C2      ; Failure branches to the width reset with byte A.
07:B991   8  16   INC $0000,X       ; Activate the free record.
07:B994   8  16   LDA #$09
07:B996   8  16   STA $000A,X       ; Set ID $09.
07:B999   8  16   LDA $18
07:B99B   8  16   STA $0018,X       ; Copy +$18 and +$16.
07:B99E   8  16   LDA $16
07:B9A0   8  16   STA $0016,X
07:B9A3   8  16   LDA #$04
07:B9A5   8  16   STA $0012,X       ; Set +$12.
07:B9A8   8  16   LDA $10
07:B9AA   8  16   STA $0011,X       ; Copy saved orientation.
07:B9AD   8  16   LDA #$01
07:B9AF   8  16   STA $000B,X       ; Mark subtype one.
07:B9B2   8  16   REP #$20          ; Widen A for coordinates and the link.
07:B9B4  16  16   LDA $05
07:B9B6  16  16   STA $0005,X       ; Write integer X.
07:B9B9  16  16   LDA $08
07:B9BB  16  16   STA $0008,X       ; Write integer Y.
07:B9BE  16  16   TDC               ; Read the current body direct page.
07:B9BF  16  16   STA $003E,X       ; Store its slot address in the ring.
```

### 07:B9C2

Normalize both allocation exits.

```asm
; Source    M   X   Instruction       Interpretation
07:B9C2  16  16   SEP #$30          ; Successful setup arrives with word A, failure with byte A. SEP uses an immediate byte in either case.
07:B9C4   8   8   RTS
```

### 04:F02E

Dispatch projectile routines.

```asm
; Source    M   X   Instruction       Interpretation
04:F02E   8   8   LDX $01           ; Use byte routine offsets $00 through $0A.
04:F030   8   8   JSR ($F034,X)     ; Read one of six bank-$04 words.
04:F033   8   8   RTL
```

### 04:F040

Initialize a projectile.

```asm
; Source    M   X   Instruction       Interpretation
04:F040   8   8   LDA #$04
04:F042   8   8   STA $12           ; Set +$12 to four for both subtypes.
04:F044   8   8   LDA #$02
04:F046   8   8   STA $01           ; Set routine two.
04:F048   8   8   STA $02           ; Default action two tracks the parent.
04:F04A   8   8   STZ $2F           ; Reset +$2F.
04:F04C   8   8   LDA $0B
04:F04E   8   8   ASL A             ; Double subtype zero or one.
04:F04F   8   8   TAX
04:F050   8   8   JSR ($F054,X)     ; Call the corresponding local initializer.
04:F053   8   8   RTS
```

### 04:F058

Set up a lateral spark.

```asm
; Source    M   X   Instruction       Interpretation
04:F058   8   8   LDA #$03
04:F05A   8   8   STA $26           ; Set contact damage and HP to three.
04:F05C   8   8   STA $27
04:F05E   8   8   STZ $30           ; Clear hit delay.
04:F060   8   8   STZ $02           ; Select flight action zero.
04:F062   8   8   STZ $1F           ; Clear both acceleration bytes.
04:F064   8   8   STZ $1E
04:F066   8   8   STZ $29           ; Set both terrain probe offsets to zero.
04:F068   8   8   STZ $2A
04:F06A   8   8   LDA #$01
04:F06C   8   8   STA $28           ; Set receiver one.
04:F06E   8   8   LDA #$60
04:F070   8   8   STA $3C           ; Seed 96 flight ticks.
04:F072   8   8   LDX $38
04:F074   8   8   LDA $D20D,X       ; For selectors zero through three, $06:D20D gives $1C,$04,$14,$0C.
04:F077   8   8   ASL A             ; Multiply this lookup by four.
04:F078   8   8   ASL A
04:F079   8   8   TAX
04:F07A   8   8   REP #$20          ; Widen A for speed words.
04:F07C  16   8   LDA $E18E,X
04:F07F  16   8   STA $1A           ; Store VX = -361,+361,-361,+361 subpixels per update.
04:F081  16   8   LDA $E190,X
04:F084  16   8   STA $1C           ; Store VY = +361,+361,-361,-361 with positive upward.
04:F086  16   8   LDA #$D1F9
04:F089  16   8   STA $20           ; Select the spark contact descriptor.
04:F08B  16   8   SEP #$20
04:F08D   8   8   LDA #$03
04:F08F   8   8   JSL $04B967       ; Initialize selector three.
04:F093   8   8   RTS
```

### 04:F094

Set up the attached ring.

```asm
; Source    M   X   Instruction       Interpretation
04:F094   8   8   LDA #$40
04:F096   8   8   TSB $00           ; Set bit six of the activity byte.
04:F098   8   8   LDA #$03
04:F09A   8   8   STA $26           ; Set contact damage three.
04:F09C   8   8   LDA #$08
04:F09E   8   8   STA $27           ; Start at eight HP.
04:F0A0   8   8   LDA $11
04:F0A2   8   8   STA $10           ; Preserve the copied orientation.
04:F0A4   8   8   REP #$20
04:F0A6  16   8   LDA #$D203
04:F0A9  16   8   STA $20           ; Install descriptor $06:D203.
04:F0AB  16   8   SEP #$20
04:F0AD   8   8   LDA #$02
04:F0AF   8   8   STA $28           ; Use receiver two.
04:F0B1   8   8   STZ $30           ; Clear delay.
04:F0B3   8   8   LDA #$01
04:F0B5   8   8   STA $38           ; Initialize stage mirror and release flag to one.
04:F0B7   8   8   STA $3D
04:F0B9   8   8   LDA #$0E
04:F0BB   8   8   JSL $04B967       ; Select script $0E.
04:F0BF   8   8   RTS
```

### 04:F0C0

Alternate projectile routine.

```asm
; Source    M   X   Instruction       Interpretation
04:F0C0   8   8   LDA $33
04:F0C2   8   8   BMI $04:F0C8      ; A negative +$33 takes the shared handler.
04:F0C4   8   8   DEC $30
04:F0C6   8   8   BNE $04:F0F2      ; A nonzero timer continues active dispatch.
04:F0C8   8   8   JSL $02DB3F       ; Call the common transition.
04:F0CC   8   8   RTS
```

### 04:F0CD

Return to active processing.

```asm
; Source    M   X   Instruction       Interpretation
04:F0CD   8   8   LDA #$02
04:F0CF   8   8   STA $01           ; Restore routine two.
04:F0D1   8   8   BRA $04:F0F2      ; Dispatch immediately.
```

### 04:F0D3

Resolve a projectile hurt response.

```asm
; Source    M   X   Instruction       Interpretation
04:F0D3   8   8   LDA $10
04:F0D5   8   8   TSB $11           ; Merge saved flags.
04:F0D7   8   8   LDA $3D
04:F0D9   8   8   BNE $04:F0DF      ; A set +$3D skips the initial retirement request.
04:F0DB   8   8   LDA #$04
04:F0DD   8   8   STA $01           ; Otherwise write routine four.
04:F0DF   8   8   JSL $02DDF6       ; Run shared hurt logic.
04:F0E3   8   8   LDA $01
04:F0E5   8   8   CMP #$04
04:F0E7   8   8   BNE $04:F0F1      ; Return unless the resulting routine is four.
04:F0E9   8   8   STZ $02           ; Select the parent-release action.
04:F0EB   8   8   LDA #$30
04:F0ED   8   8   STA $36           ; Set a 48-count delay.
04:F0EF   8   8   STZ $3D           ; Choose delayed release.
04:F0F1   8   8   RTS
```

### 04:F0F2

Dispatch active actions.

```asm
; Source    M   X   Instruction       Interpretation
04:F0F2   8   8   SEP #$30          ; Force byte widths.
04:F0F4   8   8   LDX $02
04:F0F6   8   8   JSR ($F0FA,X)     ; Use even action offsets zero, two or four.
04:F0F9   8   8   RTS
```

### 04:F100

Ordinary spark flight.

```asm
; Source    M   X   Instruction       Interpretation
04:F100   8   8   JSL $02D6F8       ; Apply acceleration and motion.
04:F104   8   8   JSL $04BE4F       ; Sample the new center.
04:F108   8   8   BIT #$0F
04:F10A   8   8   BNE $04:F126      ; Any low-nibble terrain value requests retirement.
04:F10C   8   8   JSL $04CB31       ; Try player contact.
04:F110   8   8   JSL $04B94A       ; Advance animation.
04:F114   8   8   JSL $02D636       ; Update submission.
04:F118   8   8   DEC $3C           ; Count down after motion.
04:F11A   8   8   BEQ $04:F11D      ; Zero starts blinking.
04:F11C   8   8   RTS
```

### 04:F11D

Enter final spark phase.

```asm
; Source    M   X   Instruction       Interpretation
04:F11D   8   8   LDA #$30
04:F11F   8   8   STA $3C           ; Set the remaining count to 48.
04:F121   8   8   LDA #$04
04:F123   8   8   STA $02           ; Switch to action four.
04:F125   8   8   RTS
```

### 04:F126

Retire after a blocked step.

```asm
; Source    M   X   Instruction       Interpretation
04:F126   8   8   LDA #$04
04:F128   8   8   STA $01           ; Set routine four.
04:F12A   8   8   STA $02           ; Nonzero action skips all ring release writes.
04:F12C   8   8   RTS
```

### 04:F12D

Track the ring's owner and process its contacts.

```asm
; Source    M   X   Instruction       Interpretation
04:F12D   8   8   SEP #$20
04:F12F   8   8   REP #$10          ; Widen indexes to read the parent link.
04:F131   8  16   LDA $10
04:F133   8  16   TSB $11
04:F135   8  16   LDX $3E           ; Use the slot word directly.
04:F137   8  16   LDA $0000,X
04:F13A   8  16   BEQ $04:F196      ; An inactive owner takes immediate-release setup.
04:F13C   8  16   LDA $0001,X
04:F13F   8  16   CMP #$04
04:F141   8  16   BEQ $04:F196      ; Routine four has the same result. No ID or generation comparison occurs here.
04:F143   8  16   LDA $0038,X       ; Read parent stage.
04:F146   8  16   SEP #$10
04:F148   8   8   CMP $38
04:F14A   8   8   BEQ $04:F14E      ; Skip an unchanged mirror.
04:F14C   8   8   STA $38           ; Save a changed stage.
04:F14E   8   8   REP #$10
04:F150   8  16   SEP #$20
04:F152   8  16   LDX $3E           ; Re-read the parent slot address.
04:F154   8  16   REP #$20          ; Copy only integer coordinate words.
04:F156  16  16   LDA $0008,X
04:F159  16  16   STA $08           ; Update Y.
04:F15B  16  16   LDA $0005,X
04:F15E  16  16   STA $05           ; Update X.
04:F160  16  16   SEP #$30          ; Return to byte mode.
04:F162   8   8   JSL $04CB31       ; Try player contact first.
04:F166   8   8   JSL $04CB74       ; Then try the weapon pass.
04:F16A   8   8   BEQ $04:F172      ; Zero result continues animation.
04:F16C   8   8   BMI $04:F19C      ; Negative result begins delayed release.
04:F16E   8   8   LDA #$0E
04:F170   8   8   TRB $11           ; Clear transient flags on a positive result.
04:F172   8   8   JSL $04B94A       ; Advance the ring.
04:F176   8   8   LDA $09CC
04:F179   8   8   AND #$03
04:F17B   8   8   CMP #$03
04:F17D   8   8   BEQ $04:F184      ; Clock phase three restarts a script instead of submitting here.
04:F17F   8   8   JSL $02D636       ; Other phases update submission.
04:F183   8   8   RTS
```

### 04:F184

Choose the ring script.

```asm
; Source    M   X   Instruction       Interpretation
04:F184   8   8   LDA #$0F
04:F186   8   8   XBA               ; Hold $0F in the hidden byte.
04:F187   8   8   LDA $38
04:F189   8   8   CMP #$03
04:F18B   8   8   BEQ $04:F190      ; Keep it only at stage three.
04:F18D   8   8   LDA #$0E
04:F18F   8   8   XBA               ; Otherwise substitute $0E.
04:F190   8   8   XBA
04:F191   8   8   JSL $04B967       ; Restart the selected script.
04:F195   8   8   RTS
```

### 04:F196

Lost parent.

```asm
; Source    M   X   Instruction       Interpretation
04:F196   8  16   LDA #$01
04:F198   8  16   STA $3D           ; Set +$3D for immediate cleanup on the next dispatch.
04:F19A   8  16   BRA $04:F1A2      ; Join the routine write with wide indexes.
```

### 04:F19C

Begin delayed release.

```asm
; Source    M   X   Instruction       Interpretation
04:F19C   8   8   LDA #$30
04:F19E   8   8   STA $36           ; Load $30 into the countdown.
04:F1A0   8   8   STZ $3D           ; Clear +$3D.
```

### 04:F1A2

Queue cleanup.

```asm
; Source    M   X   Instruction       Interpretation
04:F1A2   8   8   LDA #$04
04:F1A4   8   8   STA $01           ; Store routine four. The lost-parent entry has wide indexes, which these byte stores do not use.
04:F1A6   8   8   STZ $02           ; Select action zero for parent cleanup.
04:F1A8   8   8   RTS
```

### 04:F1A9

Run a blinking spark.

```asm
; Source    M   X   Instruction       Interpretation
04:F1A9   8   8   DEC $3C           ; Decrement before motion.
04:F1AB   8   8   BEQ $04:F1D3      ; Zero goes directly to retirement.
04:F1AD   8   8   JSL $02D6F8       ; Advance position.
04:F1B1   8   8   JSL $04BE4F       ; Probe the center.
04:F1B5   8   8   BIT #$0F
04:F1B7   8   8   BNE $04:F1D3      ; Low-nibble terrain contact retires the spark.
04:F1B9   8   8   JSL $04B94A       ; Advance animation without the ordinary player-contact call.
04:F1BD   8   8   LDA $3C
04:F1BF   8   8   CMP #$20
04:F1C1   8   8   BPL $04:F1CD      ; Remaining $20 through $2F take the parity test.
04:F1C3   8   8   CMP #$10
04:F1C5   8   8   BPL $04:F1DA      ; Values $10 through $1F use mask three.
04:F1C7   8   8   AND #$07
04:F1C9   8   8   BNE $04:F1E2      ; Smaller nonmultiples of eight return.
04:F1CB   8   8   BRA $04:F1DE      ; Otherwise submit.
```

### 04:F1CD

Odd high-band ticks share the ring's scan tail.

```asm
; Source    M   X   Instruction       Interpretation
04:F1CD   8   8   AND #$01          ; Test bit zero.
04:F1CF   8   8   BNE $04:F239      ; Relative +$68 from $04:F1D1 reaches $04:F239. Counts 47,45,43,41,39,37,35,33 write HP and call the weapon scanner.
04:F1D1   8   8   BRA $04:F1DE      ; Even counts instead reach the normal submission call.
```

### 04:F1D3

Finish the final spark phase.

```asm
; Source    M   X   Instruction       Interpretation
04:F1D3   8   8   LDA #$04
04:F1D5   8   8   STA $01           ; Set routine four.
04:F1D7   8   8   STA $02           ; Action four prevents a parent write.
04:F1D9   8   8   RTS
```

### 04:F1DA

Middle-band test and shared submission.

```asm
; Source    M   X   Instruction       Interpretation
04:F1DA   8   8   AND #$03
04:F1DC   8   8   BNE $04:F1E2      ; Skip submission on nonmultiples of four.
04:F1DE   8   8   JSL $02D636       ; Update visibility for the selected ticks.
04:F1E2   8   8   RTS
```

### 04:F1E3

Release a child and optionally reset the body.

```asm
; Source    M   X   Instruction       Interpretation
04:F1E3   8   8   LDA $02
04:F1E5   8   8   BNE $04:F207      ; Any nonzero action skips parent writes.
04:F1E7   8   8   LDA $3D
04:F1E9   8   8   BNE $04:F1F1      ; A set flag bypasses the countdown.
04:F1EB   8   8   STZ $27           ; Clear HP during the decrement.
04:F1ED   8   8   DEC $36           ; Count down from $30.
04:F1EF   8   8   BPL $04:F20C      ; Keep processing through zero. The 49th decrement reaches $FF.
04:F1F1   8   8   REP #$10
04:F1F3   8  16   LDX $3E           ; Load the parent address without rechecking identity.
04:F1F5   8  16   STZ $0038,X       ; Reset the parent's stage.
04:F1F8   8  16   LDA #$01
04:F1FA   8  16   STA $0036,X       ; Set parent rest counter one.
04:F1FD   8  16   LDA #$06
04:F1FF   8  16   STA $0039,X       ; Set parent step counter six.
04:F202   8  16   STZ $003B,X       ; Clear the parent weapon-scan latch.
04:F205   8  16   SEP #$10
04:F207   8   8   JSL $02D933       ; Release the projectile slot.
04:F20B   8   8   RTS
```

### 04:F20C

Keep the delayed ring active.

```asm
; Source    M   X   Instruction       Interpretation
04:F20C   8   8   REP #$30
04:F20E  16  16   LDX $3E           ; Read the full parent link.
04:F210  16  16   LDA $0005,X
04:F213  16  16   STA $05           ; Track integer X only. Y remains at the prior value.
04:F215  16  16   SEP #$30          ; Restore byte widths.
04:F217   8   8   JSL $04B94A       ; Advance the script.
04:F21B   8   8   LDA $36
04:F21D   8   8   CMP #$20
04:F21F   8   8   BPL $04:F22B      ; Use an even-tick mask at 32 or more.
04:F221   8   8   CMP #$10
04:F223   8   8   BPL $04:F231      ; Use a four-tick mask at 16 or more.
04:F225   8   8   AND #$07
04:F227   8   8   BNE $04:F239      ; Smaller nonmultiples of eight skip submission but still enter the scan tail.
04:F229   8   8   BRA $04:F235      ; Otherwise submit first.
```

### 04:F22B

High ring band.

```asm
; Source    M   X   Instruction       Interpretation
04:F22B   8   8   AND #$01
04:F22D   8   8   BNE $04:F239      ; Odd count goes directly to the scan tail.
04:F22F   8   8   BRA $04:F235      ; Even count submits first.
```

### 04:F231

Middle ring band.

```asm
; Source    M   X   Instruction       Interpretation
04:F231   8   8   AND #$03
04:F233   8   8   BNE $04:F239      ; Nonmultiples of four skip submission only.
04:F235   8   8   JSL $02D636       ; Submit and then fall through.
```

### 04:F239

Shared scan tail for the releasing ring and selected sparks.

```asm
; Source    M   X   Instruction       Interpretation
04:F239   8   8   LDA #$10
04:F23B   8   8   STA $27           ; Force HP to 16 before every such attempt.
04:F23D   8   8   JSL $04CB74       ; Attempt the common weapon pass even on a skipped submission. HP, cooldown and +$0E gates still apply.
04:F241   8   8   RTS
```

### 02:D8DE

Scan for a projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Force wide A and indexes.
02:D8E0  16  16   LDX #$1318        ; Begin at $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; A zero first word selects this record.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance 64 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Stop before $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Failure returns byte one with Z clear.
02:D8F7   8  16   RTL
```

### 02:D8F8

Report allocation success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20          ; Return to byte A after a zero word load leaves B zero.
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Initialize +$28 to three.
02:D8FF   8  16   SEP #$22          ; Force Z set with SEP, keeping the slot address in X.
02:D901   8  16   RTL
```

### 02:D933

Clear a projectile record.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear activity and routine.
02:D937  16   8   STZ $02           ; Clear the action pair.
02:D939  16   8   STZ $0E           ; Clear the submission and flags word.
02:D93B  16   8   STZ $2C           ; Clear the scratch pair. The position fractions are untouched.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X3-Crablaster.md`
- `docs/parity/x3-tornado-fang/README.md`
- `XSharp.Enemies.X3/Enemies/Functional/Crablaster.cs`
- `XSharp.Enemies.X3/Enemies/Functional/CrablasterShellPiece.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Tests/X3CrablasterReviewTests.cs`
- `XSharp.Tests/TornadoFangIntegrationTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/05.xlevel`

## Open questions

- The review says +$3B bypasses both contacts. The branch at $07:B72B lands on $04:CB31's call. Crablaster.cs instead sets ContactDamage to zero and the pool test asserts that value. Check an overlapping, vulnerable player while the ring allocation fails. This isolates the body from damage dealt by the ring.
- The Tornado Fang notes omit the spark branch at $04:F1CF. CrablasterShot accepts weapon checks only on Side zero. Its spark test checks lifetime and visibility. Probe ticks 97, 98, 111 and 113 with an eligible weapon and nonzero +$0E. The new call path is static evidence, not a verified hit.
- During ring release the ROM follows parent X, retains its last Y, writes HP $10 and calls the weapon scanner. The C# release countdown lives on the body. Slot reuse, release-time collisions and scan outcomes need original traces. Package placements establish neither activation nor timing. No new game or test run.
