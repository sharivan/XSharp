# X2 — Morph Moth cocoon scrap projectiles, loose launch and returning spin

FA37 ID $22 reaches $29:C7BA through $80:FB42. Type 3 ID $3B allocates both variants. Loose scrap draws two 16-bit speeds on the first active tick. Returning scrap tests the cocoon before movement, can reduce scale and still runs the shared hit tail on a retirement tick. The managed RNG adapter returns a different high byte for speed selection.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile slot | +$00 | 1 | Activity byte 1 for both producers. Restricted traversal skips positive slots. | `03:B2E1`, `03:AF51`, `80:D188`, `00:DB69` |
| Projectile slot | +$01 | 1 | Even lifecycle offset 0, 2, 4. Together with activity forms the allocator free word. | `29:C7BA`, `29:C802`, `29:C83C`, `29:C89A`, `29:C8A9`, `00:DB21` |
| Projectile slot | +$02 | 1 | Even action offset copied from +$0B on initialization. | `29:C806`, `29:C819` |
| Projectile slot | +$03 | 1 | Loose launch latch starts at zero and increments once. | `29:C808`, `29:C843`, `29:C871` |
| Projectile slot | +$04 | 3 | Fraction followed by integer X. Loose inherits +$04. Spin clears it with an overlapping word store. | `03:B2F6`, `03:AF66`, `03:AF9E`, `00:D9B6`, `00:D9C3` |
| Projectile slot | +$07 | 3 | Fraction followed by integer Y. Both producers replace only the integer. | `03:B2FF`, `03:AFA7`, `00:D9CC`, `00:D9DF` |
| Projectile slot | +$0A | 1 | FA37-local ID $22. | `80:D1BA`, `03:B2E6`, `03:AF56` |
| Projectile slot | +$0B | 1 | Spawn parameter 0 for shed, 2 for spin. A nonzero value bypasses the broad camera cull. | `03:B2E9`, `03:AF5B`, `29:C804`, `29:C80B` |
| Projectile slot | +$0E | 1 | Submission flag $81 in window, zero outside. Bit 0 survives the next dispatch sign clear and enables both hit services. | `80:D1B8`, `00:D87B`, `00:D882`, `08:D758`, `08:D7A8` |
| Projectile slot | +$11 | 1 | Attributes ORed with +$37 before the action and masked after positive damage. | `29:C7CF`, `29:C817`, `29:C828` |
| Projectile slot | +$12 | 1 | Submission offset 4. | `29:C7D5`, `00:D886` |
| Projectile slot | +$16 | 1 | Script group $4F with selectors $0C..0F. | `29:C7ED`, `29:C7F8` |
| Projectile slot | +$1A | 2 | Signed X speed in 1/256 pixels per update. | `29:C85A`, `03:AFD8`, `00:D9B4` |
| Projectile slot | +$1C | 2 | Signed upward speed subtracted from Y. | `29:C867`, `03:AFE2`, `00:D9CA` |
| Projectile slot | +$1E | 2 | Unsigned vertical and horizontal decrements $40 and 0. Loose only. | `29:C86B`, `29:C86F`, `00:D91D`, `00:D92B` |
| Projectile slot | +$20 | 2 | Bounds address $E163 under DBR $06. Centered primary radii 4 and 4. | `29:C7E5`, `29:C7E9`, `08:D89E` |
| Projectile slot | +$26 | 1 | Contact damage 2. | `29:C7DD` |
| Projectile slot | +$27 | 1 | Three health points. Weapon service clears the transient high bit before testing. | `29:C7E1`, `08:D7A0`, `08:DB09`, `08:DB28`, `08:DB36` |
| Projectile slot | +$28 | 1 | Damage row 3. Its 38 cells match WireSpongeProjectile.Response. | `29:C7D9`, `08:DAB2`, `08:DAB9`, `08:DAD4` |
| Projectile slot | +$30 | 1 | Nonzero blocks weapon scan. Neither producer explicitly clears it. | `08:D7A4` |
| Projectile slot | +$37 | 1 | Saved attribute bits from $7F:834A. | `29:C7D1`, `29:C815` |
| Projectile slot | +$38 | 2 | Owner direct page consumed as absolute X-indexed RAM base. | `03:B303`, `03:AF6A`, `29:C854`, `29:C87D` |
| Projectile slot | +$3A | 1 | 120 at setup for both, counts only spin misses. | `29:C7FE`, `29:C8A3` |
| Cocoon slot | +$02 | 2 | Action offset followed by substate. Action 6 selects spin. | `03:ABC8`, `03:AEFD`, `03:AF37`, `03:B017`, `03:B019` |
| Cocoon slot | +$1A | 2 | Horizontal speed sampled when loose shot launches, after allocation and setup. | `29:C857`, `03:AE08` |
| Cocoon slot | +$20 | 2 | Current collision descriptor. $D300..$D346 in ten-byte steps, centered radii 10..17 imply total ranges 14..21 with scrap. | `03:B006`, `08:D89B` |
| Cocoon slot | +$2C | 1 | Spin direction byte 1 or $FF. | `03:AF15`, `03:AF27`, `03:AFED` |
| Cocoon slot | +$34 | 1 | Spin phase. Old phase controls the attempt. New phase controls the cue. | `03:AF33`, `03:AF3A`, `03:AFEF`, `03:B01D` |
| Cocoon slot | +$36 | 1 | Spin budget in phase bit 7 changes. With no interruptions, n changes permit 32*n attempts forward, 1+32*(n-1) backward since 0 to $FF changes bit 7 immediately. | `03:AF31`, `03:B00A` |
| Cocoon slot | +$3E | 2 | Scale word. The acceptance boundary $0A00 differs from the combat exit threshold $0A10. | `29:C887`, `29:C893`, `03:ABBC` |
| Low RAM | $09CC | 1 | Incrementing counter used by the shed gate. | `00:CE8C`, `03:B2D1` |
| Low RAM | $09D6 | 2 | RNG state. The high byte of the returned 16-bit accumulator can differ from the updated high seed. | `08:CB45`, `08:CB50`, `08:CB57` |
| Low RAM | $1F5C | 2 | Temporary spin slot for two Cx4 submissions. Also a thread link in action 4. | `03:AF4E`, `03:AF95`, `03:AFD2`, `03:ABFB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA7B` | `42 FB` | `80` | `80:FB42` | `80:D1BE` | Projectile ID $22 selects the bridge. |
| `80:FB43` | `BA C7 29` | encoded | `29:C7BA` | `80:FB42` | Three-byte long call to the scrap controller. |
| `29:C7BF` | `C5 C7` | `29` | `29:C7C5` | `29:C7BC` | Offset 0 initializes. |
| `29:C7C1` | `0B C8` | `29` | `29:C80B` | `29:C7BC` | Offset 2 advances. |
| `29:C7C3` | `AC C8` | `29` | `29:C8AC` | `29:C7BC` | Offset 4 releases. |
| `29:C83F` | `43 C8` | `29` | `29:C843` | `29:C81B` | Offset 0 loose debris. |
| `29:C841` | `79 C8` | `29` | `29:C879` | `29:C81B` | Offset 2 returning spin. |
| `29:C7F0` | `42 CB 08` | encoded | `08:CB42` | `29:C7EF` | Script RNG. |
| `29:C7F9` | `90 C6 08` | encoded | `08:C690` | `29:C7F8` | Bind script. |
| `29:C810` | `13 D8 00` | encoded | `00:D813` | `29:C80F` | Loose cull. |
| `29:C81F` | `9A D7 08` | encoded | `08:D79A` | `29:C81E` | Weapon probe. |
| `29:C82B` | `52 D7 08` | encoded | `08:D752` | `29:C82A` | Player probe. |
| `29:C82F` | `73 C6 08` | encoded | `08:C673` | `29:C82E` | Script advance. |
| `29:C833` | `59 D8 00` | encoded | `00:D859` | `29:C832` | Submission. |
| `29:C837` | `F0 E0 08` | encoded | `08:E0F0` | `29:C836` | Hit effect. |
| `29:C84A` | `42 CB 08` | encoded | `08:CB42` | `29:C849` | Launch X draw. |
| `29:C85D` | `42 CB 08` | encoded | `08:CB42` | `29:C85C` | Launch Y draw. |
| `29:C875` | `19 D9 00` | encoded | `00:D919` | `29:C874` | Accelerated integration. |
| `29:C880` | `65 D8 08` | encoded | `08:D865` | `29:C87F` | Owner overlap. |
| `29:C8A0` | `AF D9 00` | encoded | `00:D9AF` | `29:C89F` | Constant-speed step. |
| `29:C8AD` | `67 DB 00` | encoded | `00:DB67` | `29:C8AC` | Slot cleanup. |
| `80:FC04` | `81 FD` | `80` | `80:FD81` | `80:D225` | Type 3 ID $3B owner. |
| `80:FD82` | `8D AA 03` | encoded | `03:AA8D` | `80:FD81` | Cocoon lifecycle. |
| `03:AA92` | `98 AA` | `03` | `03:AA98` | `03:AA8F` | Cocoon setup. |
| `03:AA94` | `B4 AB` | `03` | `03:ABB4` | `03:AA8F` | Combat. |
| `03:AA96` | `2A B0` | `03` | `03:B02A` | `03:AA8F` | Transformation. |
| `03:AC0F` | `17 AC` | `03` | `03:AC17` | `03:ABCA` | Offset 0 swing. |
| `03:AC11` | `F6 AC` | `03` | `03:ACF6` | `03:ABCA` | Offset 2 floor action. |
| `03:AC13` | `1C AE` | `03` | `03:AE1C` | `03:ABCA` | Offset 4 linked thread. |
| `03:AC15` | `FD AE` | `03` | `03:AEFD` | `03:ABCA` | Offset 6 spin. |
| `03:AC1C` | `26 AC` | `03` | `03:AC26` | `03:AC19` | Swing 0. |
| `03:AC1E` | `4E AC` | `03` | `03:AC4E` | `03:AC19` | Swing 2. |
| `03:AC20` | `6A AC` | `03` | `03:AC6A` | `03:AC19` | Shed at Y minus 12. |
| `03:AC22` | `95 AC` | `03` | `03:AC95` | `03:AC19` | Swing 6. |
| `03:AC24` | `BE AC` | `03` | `03:ACBE` | `03:AC19` | Swing 8. |
| `03:ACFB` | `03 AD` | `03` | `03:AD03` | `03:ACF8` | Substate 0. |
| `03:ACFD` | `32 AD` | `03` | `03:AD32` | `03:ACF8` | Substate 2. |
| `03:ACFF` | `7B AD` | `03` | `03:AD7B` | `03:ACF8` | Shed with contact filter. |
| `03:AD01` | `ED AD` | `03` | `03:ADED` | `03:ACF8` | Shed with speed filter. |
| `03:AC90` | `D1 B2` | `03` | `03:B2D1` | `03:AC8F` | Common loose producer. |
| `03:ADCD` | `D1 B2` | `03` | `03:B2D1` | `03:ADCC` | Common loose producer. |
| `03:AE13` | `D1 B2` | `03` | `03:B2D1` | `03:AE12` | Common loose producer. |
| `03:B2DC` | `1C DB 00` | encoded | `00:DB1C` | `03:B2DB` | Loose allocation. |
| `03:AF02` | `06 AF` | `03` | `03:AF06` | `03:AEFF` | Spin setup. |
| `03:AF04` | `3A AF` | `03` | `03:AF3A` | `03:AEFF` | Spin counter and allocation. |
| `03:AF46` | `1C DB 00` | encoded | `00:DB1C` | `03:AF45` | Spin allocation. |
| `03:AF90` | `83 26 7E` | encoded | `7E:2683` | `03:AF8F` | Relocated Cx4 entry for position. |
| `03:AFCD` | `83 26 7E` | encoded | `7E:2683` | `03:AFCC` | Same entry for velocity. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Column 7 special response. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Submission offset 4. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CECA

Select projectile pass before type 3 traversal.

```asm
; Source    M   X   Instruction       Interpretation
00:CECA   8   8   LDA $1F26
00:CECD   8   8   BEQ $00:CED4      ; $1F26 zero takes normal $D15A, otherwise call $D17C.
00:CECF   8   8   JSR $D17C
00:CED2   8   8   BRA $00:CED7
```

### 00:CEE4

Later actor pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE4   8   8   LDA $1F27
00:CEE7   8   8   BEQ $00:CEEE      ; $1F27 selects restricted or normal type 3 pass.
00:CEE9   8   8   JSR $D1E3
00:CEEC   8   8   BRA $00:CEF1
```

### 80:D15A

Normal projectile traversal in the bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20          ; Start D at $1318.
80:D15C  16   8   LDA #$1318
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30          ; SEP #$30 before reading slot activity.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169
80:D166   8   8   JSR $D1AA         ; JSR pushes the return consumed by the bridge RTS.
80:D169   8   8   LDA $1F26         ; Recheck restriction between slots.
80:D16C   8   8   BNE $80:D197
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040
80:D174  16   8   CMP #$1518        ; $40 stride stops at $1518 exclusive.
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted traversal initial check.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197
80:D188   8   8   BPL $80:D18F      ; A positive active byte skips controller logic.
80:D18A   8   8   JSR $D1B4         ; A negative slot enters $D1B4 directly.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Restricted positive path and loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Only a negative +$0E permits resubmission.
80:D193   8   8   JSL $00D859
80:D197   8   8   LDA $1F26         ; Mode can switch back during traversal.
80:D19A   8   8   BEQ $80:D169
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Normal position snapshot, then common FA37 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save integer X and Y to +$22,+$24.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24
80:D1B4  16   8   SEP #$20          ; Normal M16 or restricted M8 enters SEP #$20 with X8.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear just the sign bit of +$0E.
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Double +$0A in A8. ID $22 gives X=$44.
```

### 80:FB42

Long call and short return in bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:FB42   8   8   JSL $29C7BA       ; Full JSL $29:C7BA. Entry M8 X8.
80:FB46   8   8   RTS               ; RTS resumes the slot loop.
```

### 00:DB1C

Projectile allocator probes eight status words.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8  16   REP #$30
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X       ; A free slot requires the whole +$00 word zero.
00:DB24  16  16   BEQ $00:DAFF      ; Zero returns with X16 pointing to the slot.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Exhaustion returns nonzero M8 X16.
00:DB35   8  16   RTL
```

### 00:DAFF

Free-slot return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP #$22 sets Z and M. X stays wide.
00:DB01   8  16   RTL
```

### 00:DB67

Retire the slot with four word stores.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear +$00,+$02,+$0E,+$2C. Fraction bytes +$04 and +$07 survive.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 29:C7BA

Projectile lifecycle dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:C7BA   8   8   LDX $01
29:C7BC   8   8   JMP ($C7BF,X)     ; M8 X8. Index +$01 already holds an even byte offset.
```

### 29:C7C5

Bind common attributes, damage and script, then return.

```asm
; Source    M   X   Instruction       Interpretation
29:C7C5   8   8   LDA $7F824A
29:C7C9   8   8   STA $18
29:C7CB   8   8   LDA $7F834A
29:C7CF   8   8   STA $11
29:C7D1   8   8   STA $37           ; Keep a copy of +$11 for later TSB.
29:C7D3   8   8   LDA #$04
29:C7D5   8   8   STA $12
29:C7D7   8   8   LDA #$03
29:C7D9   8   8   STA $28
29:C7DB   8   8   LDA #$02
29:C7DD   8   8   STA $26           ; Contact damage 2, health 3, response row 3 in +$28.
29:C7DF   8   8   LDA #$03
29:C7E1   8   8   STA $27
29:C7E3   8   8   LDA #$63
29:C7E5   8   8   STA $20
29:C7E7   8   8   LDA #$E1
29:C7E9   8   8   STA $21           ; Split stores set +$20 to $E163, interpreted in bank $06.
29:C7EB   8   8   LDA #$4F
29:C7ED   8   8   STA $16
29:C7EF   8   8   JSL $08CB42       ; One M8 draw sets selector $0C..$0F in group $4F.
29:C7F3   8   8   AND #$03
29:C7F5   8   8   CLC
29:C7F6   8   8   ADC #$0C
29:C7F8   8   8   JSL $08C690
29:C7FC   8   8   LDA #$78
29:C7FE   8   8   STA $3A           ; Timer starts at 120, consumed by spin misses only.
29:C800   8   8   LDA #$02
29:C802   8   8   STA $01
29:C804   8   8   LDA $0B
29:C806   8   8   STA $02           ; Copy spawn parameter into action offset. No movement, collision or submission yet.
29:C808   8   8   STZ $03
29:C80A   8   8   RTL
```

### 29:C80B

Loose cull, action call, weapon and player checks in order.

```asm
; Source    M   X   Instruction       Interpretation
29:C80B   8   8   LDA $0B
29:C80D   8   8   BNE $29:C815      ; Nonzero parameter skips loose precheck.
29:C80F   8   8   JSL $00D813
29:C813   8   8   BCS $29:C83A      ; Carry set schedules state 4 without a hit effect.
29:C815   8   8   LDA $37
29:C817   8   8   TSB $11           ; OR saved bits into current +$11.
29:C819   8   8   LDX $02
29:C81B   8   8   JSR ($C83F,X)     ; Both actions return here even if they set state 4.
29:C81E   8   8   JSL $08D79A
29:C822   8   8   BEQ $29:C82A      ; Zero continues. Negative bypasses player contact, script and submission.
29:C824   8   8   BMI $29:C836
29:C826   8   8   LDA #$0E
29:C828   8   8   TRB $11           ; Positive hit result clears bits $0E.
29:C82A   8   8   JSL $08D752
29:C82E   8   8   JSL $08C673       ; Advance script after player service.
29:C832   8   8   JML $00D859       ; Tail into camera submission.
```

### 29:C836

Lethal result or cull schedules next-pass release.

```asm
; Source    M   X   Instruction       Interpretation
29:C836   8   8   JSL $08E0F0       ; Only the negative weapon result requests a hit effect.
29:C83A   8   8   LDA #$04
29:C83C   8   8   STA $01           ; No immediate reuse.
29:C83E   8   8   RTL
```

### 29:C843

Launch loose debris once, without integrating.

```asm
; Source    M   X   Instruction       Interpretation
29:C843   8   8   LDX $03
29:C845   8   8   BNE $29:C874      ; After +$03 increments, take the gravity path instead.
29:C847   8   8   REP #$30
29:C849  16  16   JSL $08CB42       ; M16 X16. Random bits 8..9 come from the returned accumulator.
29:C84D  16  16   AND #$03FF
29:C850  16  16   SEC
29:C851  16  16   SBC #$0200
29:C854  16  16   LDX $38
29:C856  16  16   CLC
29:C857  16  16   ADC $001A,X       ; Signed horizontal word adds owner velocity to [-512,511].
29:C85A  16  16   STA $1A
29:C85C  16  16   JSL $08CB42       ; Second independent call gives upward speed [512,1535].
29:C860  16  16   AND #$03FF
29:C863  16  16   CLC
29:C864  16  16   ADC #$0200
29:C867  16  16   STA $1C
29:C869  16  16   SEP #$30
29:C86B   8   8   STZ $1F
29:C86D   8   8   LDA #$40
29:C86F   8   8   STA $1E           ; Set vertical decrement to $0040.
29:C871   8   8   INC $03           ; Mark launched and return M8 X8.
29:C873   8   8   RTS
```

### 29:C874

Subsequent loose action.

```asm
; Source    M   X   Instruction       Interpretation
29:C874   8   8   JSL $00D919       ; Gravity then movement. No lifetime decrement.
29:C878   8   8   RTS
```

### 29:C879

Returning scrap tests the owner at its current position.

```asm
; Source    M   X   Instruction       Interpretation
29:C879   8   8   SEP #$20
29:C87B   8   8   REP #$10
29:C87D   8  16   LDX $38           ; Unvalidated 16-bit owner address, no identity or active test.
29:C87F   8  16   JSL $08D865
29:C883   8  16   BCC $29:C89D      ; Carry clear skips scale handling.
29:C885   8  16   REP #$20
29:C887  16  16   LDA $003E,X
29:C88A  16  16   CMP #$0A00
29:C88D  16  16   BCC $29:C896      ; Below $0A00 skip subtraction but still retire.
29:C88F  16  16   SEC
29:C890  16  16   SBC #$0004
29:C893  16  16   STA $003E,X       ; Inclusive threshold permits $0A00 to become $09FC.
29:C896  16  16   SEP #$30
29:C898   8   8   LDA #$04
29:C89A   8   8   STA $01           ; Overlap leaves position and timer unchanged. Return to $C81E.
29:C89C   8   8   RTS
```

### 29:C89D

Spin misses move before testing lifetime.

```asm
; Source    M   X   Instruction       Interpretation
29:C89D   8  16   SEP #$10          ; X16 on arrival. Restore X8.
29:C89F   8   8   JSL $00D9AF
29:C8A3   8   8   DEC $3A           ; The 120th uninterrupted miss still moves and reaches the hit checks.
29:C8A5   8   8   BNE $29:C8AB
29:C8A7   8   8   LDA #$04
29:C8A9   8   8   STA $01           ; Only the following lifecycle dispatch clears the slot.
29:C8AB   8   8   RTS
```

### 29:C8AC

Last lifecycle state.

```asm
; Source    M   X   Instruction       Interpretation
29:C8AC   8   8   JML $00DB67       ; Long tail to common release, whose RTL returns to $80:FB46.
```

### 08:CB42

RNG common body as entered by both loose speed draws.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42  16  16   PHP
08:CB43  16  16   REP #$20
08:CB45  16  16   LDA $09D6
08:CB48  16  16   ASL A
08:CB49  16  16   CLC
08:CB4A  16  16   ADC $09D6         ; After shift and CLC this is T = 3 * old seed modulo $10000.
08:CB4D  16  16   XBA               ; XBA retains low(T) in B. Subsequent M8 writes leave B intact.
08:CB4E  16  16   SEP #$20
08:CB50   8  16   STA $09D7         ; Commit high(T) to high seed.
08:CB53   8  16   CLC
08:CB54   8  16   ADC $09D6
08:CB57   8  16   STA $09D6         ; Low seed and low accumulator both receive low(old)+high(T) modulo 256.
08:CB5A   8  16   PLP               ; PLP restores M16 on the speed path and M8 on the script path.
```

### 08:CB5B

RNG return on the speed path.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B  16  16   RTL               ; A16 combines low(T) in B with new seed low byte.
```

### 08:D79A

Weapon prerequisites and candidate overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Clear health marker. Skip zero health, +$30 inhibit or no prior submission.
08:D7A2   8  16   BEQ $08:D7D0
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0
08:D7AC   8  16   LDX #$10D8        ; Scan $10D8..$1317, X16.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4
08:D7BB   8  16   JSL $08D865
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; Overlapping eligible candidate enters response service.
```

### 08:D7C4

Weapon scan advance and miss.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318        ; Stride $40. Exhaustion or failed gate returns zero in M8 X8.
08:D7CE  16  16   BCC $08:D7AF
08:D7D0  16  16   SEP #$30
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 08:D752

Player service independently requires prior submission.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; Zero +$0E or nonzero $1F1D skips player overlap.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8        ; Default player is $09D8. Alternate flags redirect to $D777.
08:D76E   8  16   JSL $08D865
08:D772   8  16   BCC $08:D795
08:D774   8  16   JMP $D963
```

### 08:D777

Alternate target conditions.

```asm
; Source    M   X   Instruction       Interpretation
08:D777   8  16   LDA $0CC8
08:D77A   8  16   BEQ $08:D795
08:D77C   8  16   LDA $0CF8
08:D77F   8  16   BNE $08:D795
08:D781   8  16   LDX #$0CC8        ; Use $0CC8 only if active and uninhibited.
08:D784   8  16   JSL $08D865
08:D788   8  16   BCC $08:D795
08:D78A   8  16   LDA $0CD2
08:D78D   8  16   BEQ $08:D792      ; One of two hit handlers based on alternate ID.
08:D78F   8  16   JMP $DA72
```

### 00:D859

Submission uses a tighter rectangle than loose retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Relative integer X in [-32,288), Y in [-16,240).
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; An outside slot loses +$0E.
00:D87D   8   8   RTL
```

### 00:D87E

Inside camera window.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Write $81. On the next normal pass $D1B8 retains bit 0.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Dispatch by +$12. Scrap uses offset 4.
```

### 00:CED4

Normal projectile call.

```asm
; Source    M   X   Instruction       Interpretation
00:CED4   8   8   JSR $D15A         ; The $00 and $80 low-bank ROM windows alias here.
```

### 00:CEEE

Normal type 3 call.

```asm
; Source    M   X   Instruction       Interpretation
00:CEEE   8   8   JSR $D1C1         ; $D1C1 follows the projectile pass.
```

### 80:D1C1

Owner traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18
80:D1C6  16   8   TCD
80:D1C7  16   8   SEP #$30
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211         ; Normal actor snapshot and dispatch.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040
80:D1DB  16   8   CMP #$10D8        ; Fifteen $40-byte slots from $0D18.
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Type 3 owner lookup.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; Actor dispatch has M8 X8 after SEP.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Separate FB8E table indexed at twice ID $3B.
```

### 80:FD81

Owner bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD81   8   8   JSL $03AA8D       ; Call cocoon with D on its own actor slot.
80:FD85   8   8   RTS
```

### 03:AA8D

Cocoon lifecycle selector.

```asm
; Source    M   X   Instruction       Interpretation
03:AA8D   8   8   LDX $01
03:AA8F   8   8   JMP ($AA92,X)     ; Only state 2 runs the combat dispatch here.
```

### 03:ABB4

Cocoon combat prerequisites and action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:ABB4   8   8   LDA $27
03:ABB6   8   8   CMP #$0C
03:ABB8   8   8   BCC $03:ABEE      ; Health below 12 leaves combat.
03:ABBA   8   8   REP #$20
03:ABBC  16   8   LDA $3E
03:ABBE  16   8   CMP #$0A10
03:ABC1  16   8   SEP #$20
03:ABC3   8   8   BCC $03:ABEE      ; Scale below $0A10 also leaves combat. Returning scrap can cross this earlier in the same normal update.
03:ABC5   8   8   JSR $B4F8
03:ABC8   8   8   LDX $02
03:ABCA   8   8   JSR ($AC0F,X)     ; Action 0 or 2 can shed. Action 6 produces returning shots.
03:ABCD   8   8   JSL $08D79A
03:ABD1   8   8   BEQ $03:ABD8
03:ABD3   8   8   BMI $03:ABEE      ; Negative weapon result takes the same transition.
03:ABD5   8   8   JSR $B623
03:ABD8   8   8   JSR $B364
03:ABDB   8   8   JSR $B3FF
03:ABDE   8   8   JSL $08D752
03:ABE2   8   8   LDA $37
03:ABE4   8   8   BNE $03:ABEA
03:ABE6   8   8   JSL $08C673
03:ABEA   8   8   JML $00D859
```

### 03:ABEE

Switch cocoon lifecycle to 4.

```asm
; Source    M   X   Instruction       Interpretation
03:ABEE   8   8   STZ $28
03:ABF0   8   8   JSR $B463
03:ABF3   8   8   LDA $02
03:ABF5   8   8   CMP #$04
03:ABF7   8   8   BNE $03:AC06      ; Only action 4 clears the linked slot here. Spin action 6 also uses $1F5C as temporary storage.
03:ABF9   8   8   REP #$30
03:ABFB  16  16   LDX $1F5C
03:ABFE  16  16   STZ $0000,X
03:AC01  16  16   STZ $0002,X
03:AC04  16  16   SEP #$30
03:AC06   8   8   LDA #$04
03:AC08   8   8   STA $01           ; Set lifecycle 4 and clear both selectors.
03:AC0A   8   8   STZ $02
03:AC0C   8   8   STZ $03
03:AC0E   8   8   RTL
```

### 03:AC17

Swing substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:AC17   8   8   LDX $03
03:AC19   8   8   JMP ($AC1C,X)     ; Offset 4 reaches the first loose producer.
```

### 03:AC6A

Swing producer.

```asm
; Source    M   X   Instruction       Interpretation
03:AC6A   8   8   LDA $1F54
03:AC6D   8   8   EOR $3D
03:AC6F   8   8   BPL $03:AC82      ; Only a sign change decrements +$36.
03:AC71   8   8   DEC $36
03:AC73   8   8   BNE $03:AC82
03:AC75   8   8   JSL $08CB42
03:AC79   8   8   AND #$1F
03:AC7B   8   8   INC A
03:AC7C   8   8   STA $34
03:AC7E   8   8   LDA #$06
03:AC80   8   8   STA $03           ; Transition still falls through to the shed request.
03:AC82   8   8   JSR $B4AC
03:AC85   8   8   REP #$20
03:AC87  16   8   LDA #$FFF4
03:AC8A  16   8   STA $0000         ; Set signed Y offset -12 in scratch.
03:AC8D  16   8   SEP #$20
03:AC8F   8   8   JSR $B2D1         ; Call gated allocator. Resume owner processing on either result.
03:AC92   8   8   JMP $B309
```

### 03:ACF6

Second action substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:ACF6   8   8   LDX $03
03:ACF8   8   8   JMP ($ACFB,X)     ; Offsets 4 and 6 contain loose producers.
```

### 03:ADA9

Second action, substate 4 contact filter.

```asm
; Source    M   X   Instruction       Interpretation
03:ADA9   8   8   JSL $08CD5E
03:ADAD   8   8   LDA $2B
03:ADAF   8   8   BIT #$03
03:ADB1   8   8   BNE $03:ADCF      ; Either low bit of +$2B skips this producer.
03:ADB3   8   8   LDA $09CC
03:ADB6   8   8   AND #$07
03:ADB8   8   8   BNE $03:ADC6      ; Separate eight-count event gate still reaches the allocator.
03:ADBA   8   8   LDA #$07
03:ADBC   8   8   JSL $08DFA9
03:ADC0   8   8   LDA #$72
03:ADC2   8   8   JSL $00851E
03:ADC6   8   8   STZ $0000
03:ADC9   8   8   STZ $0001
03:ADCC   8   8   JMP $B2D1         ; Tail call with Y offset zero.
```

### 03:AE08

Second action, substate 6 speed filter.

```asm
; Source    M   X   Instruction       Interpretation
03:AE08   8   8   LDA $1B
03:AE0A   8   8   BEQ $03:AE15      ; Require nonzero high byte of horizontal velocity.
03:AE0C   8   8   STZ $0000
03:AE0F   8   8   STZ $0001
03:AE12   8   8   JMP $B2D1         ; Same zero offset tail call.
```

### 03:B2D1

Common loose cadence.

```asm
; Source    M   X   Instruction       Interpretation
03:B2D1   8   8   LDA $09CC
03:B2D4   8   8   BIT #$03
03:B2D6   8   8   BEQ $03:B2D9      ; Only global counter $09CC divisible by four permits an allocation attempt.
03:B2D8   8   8   RTS
```

### 03:B2D9

Allocate and fill one loose projectile.

```asm
; Source    M   X   Instruction       Interpretation
03:B2D9   8   8   REP #$10
03:B2DB   8  16   JSL $00DB1C
03:B2DF   8  16   BNE $03:B306      ; No slot skips writes and still restores M8 X8.
03:B2E1   8  16   INC $0000,X
03:B2E4   8  16   LDA #$22
03:B2E6   8  16   STA $000A,X       ; Projectile ID $22, parameter 0.
03:B2E9   8  16   STZ $000B,X
03:B2EC   8  16   STZ $0001,X
03:B2EF   8  16   REP #$20
03:B2F1  16  16   STZ $0002,X       ; Clear +$02,+$03 only. Both existing fractional bytes survive.
03:B2F4  16  16   LDA $05
03:B2F6  16  16   STA $0005,X
03:B2F9  16  16   LDA $08
03:B2FB  16  16   CLC
03:B2FC  16  16   ADC $0000         ; Add scratch to owner integer Y.
03:B2FF  16  16   STA $0008,X
03:B302  16  16   TDC
03:B303  16  16   STA $0038,X       ; Save actor direct page as raw owner word.
03:B306  16  16   SEP #$30
03:B308   8   8   RTS
```

### 03:AEFD

Spin action selector.

```asm
; Source    M   X   Instruction       Interpretation
03:AEFD   8   8   LDX $03
03:AEFF   8   8   JMP ($AF02,X)     ; Two even substate offsets.
```

### 03:AF06

Spin direction and stop condition.

```asm
; Source    M   X   Instruction       Interpretation
03:AF06   8   8   SEP #$20
03:AF08   8   8   LDA #$70
03:AF0A   8   8   JSL $00851E
03:AF0E   8   8   LDA #$06
03:AF10   8   8   JSR $B650
03:AF13   8   8   LDA #$01
03:AF15   8   8   STA $2C
03:AF17   8   8   REP #$20
03:AF19  16   8   LDA $05
03:AF1B  16   8   AND #$00FF
03:AF1E  16   8   CMP #$0080
03:AF21  16   8   SEP #$20
03:AF23   8   8   BCC $03:AF29      ; Low integer X below 128 leaves direction +1. Otherwise set -1.
03:AF25   8   8   LDA #$FF
03:AF27   8   8   STA $2C
03:AF29   8   8   JSL $08CB42
03:AF2D   8   8   AND #$03
03:AF2F   8   8   INC A
03:AF30   8   8   INC A
03:AF31   8   8   STA $36           ; Count 2..5 changes in bit 7 of +$34.
03:AF33   8   8   STZ $34           ; Start at phase zero. On the next visit attempt the first shot.
03:AF35   8   8   LDA #$02
03:AF37   8   8   STA $03
03:AF39   8   8   RTS
```

### 03:AF3A

Spin cadence uses preincrement phase.

```asm
; Source    M   X   Instruction       Interpretation
03:AF3A   8   8   LDA $34
03:AF3C   8   8   AND #$03
03:AF3E   8   8   BEQ $03:AF43
03:AF40   8   8   BRL $03:AFE5      ; Other phases skip directly to counter update.
```

### 03:AF43

Spin allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:AF43   8   8   REP #$10
03:AF45   8  16   JSL $00DB1C
03:AF49   8  16   BEQ $03:AF4E      ; Success arrives M8 X16. Failure still advances the phase.
03:AF4B   8  16   BRL $03:AFE5
```

### 03:AF4E

Build spin shot and use two Cx4 projection requests.

```asm
; Source    M   X   Instruction       Interpretation
03:AF4E   8  16   STX $1F5C         ; Temporary projectile address across both calls.
03:AF51   8  16   INC $0000,X
03:AF54   8  16   LDA #$22
03:AF56   8  16   STA $000A,X
03:AF59   8  16   LDA #$02
03:AF5B   8  16   STA $000B,X       ; ID $22, parameter 2.
03:AF5E   8  16   STZ $0001,X
03:AF61   8  16   REP #$20
03:AF63  16  16   STZ $0002,X
03:AF66  16  16   STZ $0003,X       ; Second overlapping M16 clear zeroes +$04. +$07 survives.
03:AF69  16  16   TDC
03:AF6A  16  16   STA $0038,X       ; Owner direct page.
03:AF6D  16  16   SEP #$10
03:AF6F  16   8   LDA $34
03:AF71  16   8   ASL A
03:AF72  16   8   ASL A
03:AF73  16   8   CLC
03:AF74  16   8   ADC #$0080
03:AF77  16   8   AND #$01FF        ; Angle (4*phase+$80) modulo 512. Radius $C0.
03:AF7A  16   8   STA $7F80
03:AF7D  16   8   LDA #$00C0
03:AF80  16   8   STA $7F83
03:AF83  16   8   SEP #$20
03:AF85   8   8   STZ $7F82
03:AF88   8   8   STZ $7F85
03:AF8B   8   8   LDA #$02
03:AF8D   8   8   LDY #$13
03:AF8F   8   8   JSL $7E2683       ; A=$02 Y=$13. M8 X8 call to relocated stub.
03:AF93   8   8   REP #$30
03:AF95  16  16   LDX $1F5C
03:AF98  16  16   LDA $05
03:AF9A  16  16   CLC
03:AF9B  16  16   ADC $7F87
03:AF9E  16  16   STA $0005,X       ; Add output words to owner integer coordinates.
03:AFA1  16  16   LDA $08
03:AFA3  16  16   CLC
03:AFA4  16  16   ADC $7F8A
03:AFA7  16  16   STA $0008,X
03:AFAA  16  16   SEP #$10
03:AFAC  16   8   LDA $34
03:AFAE  16   8   ASL A
03:AFAF  16   8   ASL A
03:AFB0  16   8   CLC
03:AFB1  16   8   ADC #$0180
03:AFB4  16   8   AND #$01FF        ; Opposite angle, radius $0800.
03:AFB7  16   8   STA $7F80
03:AFBA  16   8   LDA #$0800
03:AFBD  16   8   STA $7F83
03:AFC0  16   8   SEP #$20
03:AFC2   8   8   STZ $7F82
03:AFC5   8   8   STZ $7F85
03:AFC8   8   8   LDA #$02
03:AFCA   8   8   LDY #$13
03:AFCC   8   8   JSL $7E2683       ; Repeat with same command.
03:AFD0   8   8   REP #$30
03:AFD2  16  16   LDX $1F5C
03:AFD5  16  16   LDA $7F87
03:AFD8  16  16   STA $001A,X       ; Use second result as signed fixed point X.
03:AFDB  16  16   LDA $7F8A
03:AFDE  16  16   EOR #$FFFF
03:AFE1  16  16   INC A
03:AFE2  16  16   STA $001C,X       ; Negate Y into upward speed.
03:AFE5  16  16   SEP #$30          ; Normalize widths from success M16 X16, cadence skip M8 X8 or failure M8 X16.
```

### 03:AFE7

Update spin even on failed attempts.

```asm
; Source    M   X   Instruction       Interpretation
03:AFE7   8   8   LDA $34
03:AFE9   8   8   STA $0000
03:AFEC   8   8   CLC
03:AFED   8   8   ADC $2C
03:AFEF   8   8   STA $34           ; Add direction modulo 256.
03:AFF1   8   8   EOR $0000
03:AFF4   8   8   BPL $03:B01D      ; Only a flip of bit 7 advances the descriptor and decrements the counter.
03:AFF6   8   8   REP #$20
03:AFF8  16   8   LDA $20
03:AFFA  16   8   CLC
03:AFFB  16   8   ADC #$000A
03:AFFE  16   8   CMP #$D350
03:B001  16   8   BCC $03:B006
03:B003  16   8   LDA #$D346        ; Ten-byte descriptor stride capped at $D346.
03:B006  16   8   STA $20
03:B008  16   8   SEP #$20
03:B00A   8   8   DEC $36
03:B00C   8   8   BNE $03:B01D      ; Wait until the last flip.
03:B00E   8   8   LDA #$00
03:B010   8   8   JSR $B650
03:B013   8   8   LDA #$16
03:B015   8   8   STA $28
03:B017   8   8   STZ $02           ; Restore action zero with response row $16.
03:B019   8   8   STZ $03
03:B01B   8   8   BRA $03:B029
```

### 03:B01D

Postincrement cadence.

```asm
; Source    M   X   Instruction       Interpretation
03:B01D   8   8   LDA $34
03:B01F   8   8   AND #$03
03:B021   8   8   BNE $03:B029      ; Cue control checks the new phase, unlike the allocation check.
03:B023   8   8   LDA #$71
03:B025   8   8   JSL $00851E
03:B029   8   8   RTS
```

### 00:CE41

Relocation supporting both Cx4 calls.

```asm
; Source    M   X   Instruction       Interpretation
00:CE41   8   8   REP #$10
00:CE43   8  16   LDX #$014E
00:CE46   8  16   LDA $00CCF2,X     ; Copy $014F bytes from $00:CCF2 to $7E:2680 backwards.
00:CE4A   8  16   STA $7E2680,X
00:CE4E   8  16   DEX
00:CE4F   8  16   BPL $00:CE46
00:CE51   8  16   SEP #$10
00:CE53   8   8   RTL
```

### 00:CCF5

Source of the relocated branch.

Executed from `7E:2683` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CCF5  7E:2683   8   8   BRL $00:CD47      ; Executing at $7E:2683, BRL reaches $7E:26D5, corresponding to $00:CD47.
```

### 00:CD47

Relocated command handshake, decoded at ROM source.

Executed from `7E:26D5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD47  7E:26D5   8   8   PHA
00:CD48  7E:26D6   8   8   LDA $007F5E
00:CD4C  7E:26DA   8   8   AND #$40
00:CD4E  7E:26DC   8   8   BNE $00:CD48      ; Wait for bit 6 to clear before writing input count.
00:CD50  7E:26DE   8   8   PLA
00:CD51  7E:26DF   8   8   STA $007F4D
00:CD55  7E:26E3   8   8   LDA #$00
00:CD57  7E:26E5   8   8   STA $007F4E
00:CD5B  7E:26E9   8   8   LDA $0000C3
00:CD5F  7E:26ED   8   8   AND #$01
00:CD61  7E:26EF   8   8   STA $004200
00:CD65  7E:26F3   8   8   TYA
00:CD66  7E:26F4   8   8   STA $007F4F       ; Submit Y at $00:7F4F.
00:CD6A  7E:26F8   8   8   LDA $007F5E
00:CD6E  7E:26FC   8   8   AND #$40
00:CD70  7E:26FE   8   8   BNE $00:CD6A      ; Wait again and restore the control register before RTL.
00:CD72  7E:2700   8   8   LDA $0000C3
00:CD76  7E:2704   8   8   STA $4200
00:CD79  7E:2707   8   8   RTL
```

### 03:AD7B

Reach contact filter on first direction.

```asm
; Source    M   X   Instruction       Interpretation
03:AD7B   8   8   BIT $11
03:AD7D   8   8   BVS $03:AD95      ; Select by +$11 bit 6.
03:AD7F   8   8   LDA $36
03:AD81   8   8   BEQ $03:AD8F
03:AD83   8   8   LDA $05
03:AD85   8   8   AND #$F8
03:AD87   8   8   CMP #$58
03:AD89   8   8   BNE $03:AD8F
03:AD8B   8   8   DEC $34
03:AD8D   8   8   BEQ $03:ADE8      ; Timer expiration bypasses the request.
03:AD8F   8   8   JSL $00D93A
03:AD93   8   8   BRA $03:ADA9      ; Otherwise join at the contact test.
```

### 03:AD95

Reach contact filter on other direction.

```asm
; Source    M   X   Instruction       Interpretation
03:AD95   8   8   LDA $36
03:AD97   8   8   BEQ $03:ADA5
03:AD99   8   8   LDA $05
03:AD9B   8   8   AND #$F8
03:AD9D   8   8   CMP #$A8
03:AD9F   8   8   BNE $03:ADA5
03:ADA1   8   8   DEC $34
03:ADA3   8   8   BEQ $03:ADE8      ; Opposite side also skips the request on expiration.
03:ADA5   8   8   JSL $00D919
```

### 03:ADED

Second zero-offset path.

```asm
; Source    M   X   Instruction       Interpretation
03:ADED   8   8   LDA $09CC
03:ADF0   8   8   AND #$0F
03:ADF2   8   8   BNE $03:ADFA
03:ADF4   8   8   LDA #$72
03:ADF6   8   8   JSL $00851E
03:ADFA   8   8   BIT $11
03:ADFC   8   8   BVC $03:AE04      ; Select motion before observing the updated speed high byte.
03:ADFE   8   8   JSL $00D93A
03:AE02   8   8   BRA $03:AE08
```

### 03:AE04

Opposite motion path.

```asm
; Source    M   X   Instruction       Interpretation
03:AE04   8   8   JSL $00D919       ; Fall into the speed filter.
```

### 00:D813

Loose pre-motion cull.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Unsigned rejection outside relative X [-64,320).
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Y [-64,288). SEP preserves the resulting carry.
00:D831  16   8   SEP #$20
00:D833   8   8   RTL
```

### 00:D919

Loose acceleration before the shared step.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Store upward speed minus unsigned +$1E.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Horizontal decrement +$1F is zero for loose scrap.
00:D938  16   8   BRA $00:D9B0      ; Enter after the PHP already saved here.
```

### 00:D9AF

Integrate two signed 8.8 speeds into 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; Spin entry saves status here.
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Fraction and integer low byte update together.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Propagate sign and carry into integer high byte.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward speed from Y.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore saved caller widths.
```

### 00:D9E2

Motion return.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Both scrap callers resume M8 X8.
```

### 08:D792

Alternate contact dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:D792   8  16   JMP $DA28         ; Zero alternate ID branch.
```

### 08:D795

Player miss.

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10          ; Restore X8 and return zero.
08:D797   8   8   LDA #$00
08:D799   8   8   RTL
```

### 08:D865

Overlap first descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20
08:D868   8  16   BNE $08:D86D      ; Missing direct-page bounds clears carry.
08:D86A   8  16   PLY
08:D86B   8  16   CLC
08:D86C   8  16   RTL
```

### 08:D86D

Overlap second descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X
08:D870   8  16   BNE $08:D875      ; Missing owner or candidate bounds also clears carry.
08:D872   8  16   PLY
08:D873   8  16   CLC
08:D874   8  16   RTL
```

### 08:D875

Common inclusive bounds check.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX               ; Save target X before substituting descriptor addresses.
08:D878  16  16   LDA $0005,X
08:D87B  16  16   STA $0004
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05
08:D886  16  16   STA $000C
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X
08:D893   8  16   STA $0008
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X       ; Y uses target bounds. X uses scrap bounds.
08:D89E   8  16   LDX $20
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; D now zero for scratch accesses.
08:D8A5   8  16   LDA $0002,X
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Add horizontal half widths.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Add vertical half heights.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
08:D8BB   8  16   REP #$21
08:D8BD  16  16   LDA $0000,Y
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB
08:D8C8  16  16   ORA #$FF00
08:D8CB  16  16   BIT $07
08:D8CD  16  16   BVC $08:D8D3      ; Mirror signed horizontal center by target orientation.
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A
08:D8D5  16  16   STZ $10
08:D8D7  16  16   LDA $0000,X
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08
08:D8E7  16  16   BVC $08:D8ED      ; Apply source orientation separately.
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
08:D8ED  16  16   ADC $0C
08:D8EF  16  16   SEC
08:D8F0  16  16   SBC $04
08:D8F2  16  16   SEC
08:D8F3  16  16   SBC $0A
08:D8F5  16  16   BPL $08:D8FD
08:D8F7  16  16   DEC $10
08:D8F9  16  16   EOR #$FFFF
08:D8FC  16  16   INC A
08:D8FD  16  16   STA $04
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Subtract absolute X distance from summed extent.
08:D904  16  16   INC A
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; Carry clear rejects. Equality is accepted.
08:D913  16  16   LDA $0001,Y
08:D916  16  16   AND #$00FF
08:D919  16  16   BIT #$0080
08:D91C  16  16   BEQ $08:D921
08:D91E  16  16   ORA #$FF00
08:D921  16  16   STA $0A
08:D923  16  16   STZ $10
08:D925  16  16   LDA $0001,X
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
08:D934  16  16   ADC $0E
08:D936  16  16   SEC
08:D937  16  16   SBC $06
08:D939  16  16   SEC
08:D93A  16  16   SBC $0A
08:D93C  16  16   BPL $08:D944
08:D93E  16  16   DEC $10
08:D940  16  16   EOR #$FFFF
08:D943  16  16   INC A
08:D944  16  16   STA $06
08:D946  16  16   LDA $02
08:D948  16  16   SEC
08:D949  16  16   SBC $06           ; Same inclusive carry test on Y.
08:D94B  16  16   INC A
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20
08:D95A   8  16   PLD
08:D95B   8  16   PLX               ; Restore X to the raw owner address without changing carry.
08:D95C   8  16   PLY
08:D95D   8  16   RTL
```

### 08:DA9B

Resolve weapon response.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Response index +$28 times two reads a relative offset. Row 3 at $06:F3AA gives $0124.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read $06:F4C8 plus weapon ID for scrap.
08:DAD7   8  16   BPL $08:DAE7
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Negative entry selects the low seven bits as a byte offset. Column 7 selects zero.
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38
```

### 08:DAE7

Ordinary response.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC
08:DAE9   8  16   STZ $0004
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract selected damage from low seven health bits.
08:DB05   8  16   BMI $08:DB28
08:DB07   8  16   BEQ $08:DB28      ; Zero or negative enters the lethal path.
08:DB09   8  16   STA $27
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Survival updates the incoming weapon state.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X
08:DB26   8  16   BRA $08:DB34
```

### 08:DB28

Lethal path and common result marker.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Set result scratch $0004 to $FF.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Mark +$27 bit 7 on ordinary damage paths.
08:DB38   8  16   LDA #$00
08:DB3A   8  16   STA $1F2D
08:DB3D   8  16   LDY $001A,X
08:DB40   8  16   BEQ $08:DB4B      ; Choose impact direction using candidate velocity or relative position.
08:DB42   8  16   BPL $08:DB54
08:DB44   8  16   LDA #$40
08:DB46   8  16   STA $1F2D
08:DB49   8  16   BRA $08:DB54
```

### 08:DB4B

Zero horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
08:DB4B   8  16   LDY $0005,X
08:DB4E   8  16   CPY $05           ; Compare integer X instead.
08:DB50   8  16   BCC $08:DB54
08:DB52   8  16   BRA $08:DB44
```

### 08:DB54

Weapon return flags.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA               ; Preserve result during impact service.
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X
08:DB70  16  16   SEP #$30          ; Both register classes return to byte width.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77
08:DB75   8   8   SEP #$40
08:DB77   8   8   PLA               ; Final PLA supplies Z and N to $29:C822.
08:DB78   8   8   RTL
```

### 08:DB7D

Scrap special response $80.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Set incoming weapon state 4 and reset its substate.
08:DB85   8  16   STZ $0002,X
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96
08:DB93   8  16   INC $0030,X
08:DB96   8  16   STZ $0004         ; Zero result. The separate flag in $0005 causes V to be set on return.
08:DB99   8  16   INC $0005
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E
08:DBA2   8  16   RTS
```

### 00:CE73

Entity tick counter setup.

```asm
; Source    M   X   Instruction       Interpretation
00:CE73   8   8   PHP
00:CE74   8   8   PHD
00:CE75   8   8   REP #$20
00:CE77  16   8   SEP #$10          ; X8 on both paths.
00:CE79  16   8   LDX $1F2B
00:CE7C  16   8   BNE $00:CE8A
00:CE7E  16   8   LDA $09DD
00:CE81  16   8   STA $09FA
00:CE84  16   8   LDA $09E0
00:CE87  16   8   STA $09FC
00:CE8A  16   8   SEP #$20          ; M8 before incrementing the byte read by the loose producer.
00:CE8C   8   8   INC $09CC
00:CE8F   8   8   STZ $1F1E
```

## Sources

- `MegaEDXCore/Research/mmx2-morph-moth.json`
- `docs/bosses/X2.md`
- `docs/bosses/review/X2-MorphMoth.md`
- `docs/bosses/review/morph-moth/Projectiles.md`
- `docs/bosses/review/morph-moth/Thread.md`
- `docs/parity/native-code/x2/x2-morph-moth.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `XSharp.Bosses.X2/Controllers/MorphMothProjectile.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothControl.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothThread.cs`
- `XSharp.Bosses.X2/Controllers/WireSpongeProjectile.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Bosses.X2/MorphMothShot.cs`
- `XSharp.Bosses.X2/MorphMoth.cs`
- `XSharp/Engine/RNG.cs`
- `XSharp.Tests/X2MorphMothProjectileTests.cs`

## Open questions

- FA37 is a projectile pool with no placement family. The type 3 owner $3B occurs in [stage,index,type,id,parameter,x,y] rows [1,158,3,59,0,5248,1808] and [12,22,3,59,0,1152,1296]. These rows alone do not establish which encounter actions execute. The $00 mirror contains the same dispatch and bridge bytes as $80. Bounds and damage reads assume the normal DBR $06.
- MorphMothShot.OnThink passes MorphMoth.Draw to MorphMothProjectile.Scrap. Draw uses RNG.NextValue, the committed seed. Native speed draws need the full accumulator modeled by RNG.NextAccumulatorValue. Masking to ten bits disagrees for 49,152 of 65,536 possible input words per draw. In an isolated arithmetic example with seed $1234 before the script draw, no intervening draws and owner speed zero, native horizontal and upward speeds are 13 and 1526. The managed seed values yield 269 and 1014. The low two selector bits match. The queued projectile test bypasses this adapter.
- After normal release +$0E is zero. Neither producer nor setup submits. The first active visit calls both hit services but cannot pass their previous-submission gate. The managed Scrap method sets CheckWeapons and damage 2 immediately, and the test expects CheckWeapons. The managed clock also advances before a lethal hit where native $C824 bypasses advancement.
- The managed constructor masks both positions to integer pixels. Neither native producer clears the Y fraction, and only spin clears the X fraction. Trace slot reuse before inferring a trajectory difference in a particular encounter. The managed adapter also kills on owner loss, whereas native +$38 reads have no generation check.
- Static comparison only. No execution, Cx4 rounding test, reachability claim for all seed words or observation of live collision timing. The projection request and returned word use are covered, with internal cartridge math and the downstream player damage responses left outside this entry.
