# X3 — Worm Seeker-R projectile $11, paired allocation and eight collision responses

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC, also matching HunterBaseStudio Mmx3Profile.cs by SHA-256. Projectile $11 has no stage-event family. The creator is Worm Seeker-R, actor $27 at $39:9225 in docs/bosses/X3.md. Its decimal placement (stage,index,type,id,parameter,x,y) is (8,49,3,39,0,2768,880), record $3C:EE02 in the stream at $3C:EC8D and index 49 of 08.xlevel. Active parent subphases 0, 2 and 4 each reach a pair of independent allocation attempts, variant zero first. One free slot therefore favors variant zero. On the ordinary scheduler path projectiles run before actors, so publication waits for a later pass to initialize. Each live child submits before movement, checks the owner after moving, then processes contact, weapons and terrain. Eight handled contacts request retirement. A side hit spends the same budget as ground and can prevent the special first ground adjustment. A faithful trace must retain the adjacent byte of the variant word and the reused slot fractions.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile at $1318 + $40 * slot | +$00 | 1 | Published as one by the owner. The ordinary pass dispatches positive activity, the restricted pass can only refresh it. | `39:9746`, `80:DC61`, `80:DC87` |
| Projectile at $1318 + $40 * slot | +$01 | 1 | Even byte offset 0 to $0A into six bank $07 words. Retirement requests set four and return before removal. | `07:FE55`, `07:FE6B`, `07:FEC8`, `07:FF65` |
| Projectile at $1318 + $40 * slot | +$02 | 1 | Effect suppression on retirement. Publication and the local retirement path both clear this byte. | `39:9779`, `07:FED1`, `07:FF67` |
| Projectile at $1318 + $40 * slot | +$03 | 1 | Two sign tests of owner coordinate low bytes set bits zero and one. Only bit zero selects X direction here. | `39:9774`, `07:FE83`, `07:FE85` |
| Projectile at $1318 + $40 * slot | +$04 | 3 | 16.8 X. Integer word at +$05 copied at publication. | `39:9785`, `80:DCAB`, `07:FEEA` |
| Projectile at $1318 + $40 * slot | +$07 | 3 | 16.8 Y. Integer word at +$08 copied at publication. | `39:978A`, `80:DCAF`, `07:FEEA` |
| Projectile at $1318 + $40 * slot | +$0A | 1 | Pool-local ID $11, distinct from stage IDs. | `39:974B`, `80:DCB9` |
| Projectile at $1318 + $40 * slot | +$0B | 2 | Y low from the producer supplies variant 0 or 1 at +$0B. First ground contact tests the whole word. A retained nonzero +$0C can change variant zero behavior. | `39:9759`, `07:FF36`, `07:FF38` |
| Projectile at $1318 + $40 * slot | +$0E | 1 | Pre-motion visibility. The ordinary range uses X relative to $1E5D in [-32,288) and Y relative to $1E60 in [-32,256), subject to 16-bit wrap. | `80:DCB7`, `07:FEE6`, `07:FF00`, `07:FF06` |
| Projectile at $1318 + $40 * slot | +$10 | 1 | Saved attributes from the initial +$11 byte. | `07:FE7D`, `07:FEDE` |
| Projectile at $1318 + $40 * slot | +$11 | 1 | Copied from owner +$38. Active updates OR in the saved value, then positive weapon status clears bits 1 through 3. | `39:977E`, `07:FEE0`, `07:FF10` |
| Projectile at $1318 + $40 * slot | +$16 | 1 | Program group inherited by the child. | `39:9755`, `07:FEB0` |
| Projectile at $1318 + $40 * slot | +$18 | 1 | Inherited byte from the owner. | `39:9750` |
| Projectile at $1318 + $40 * slot | +$1A | 2 | Signed 8.8 horizontal velocity. Pure side hits negate it regardless of the remaining count. | `07:FE93`, `07:FEEA`, `07:FF57` |
| Projectile at $1318 + $40 * slot | +$1C | 2 | Signed 8.8 vertical velocity subtracted from Y. The first ground response can apply two logical shifts. | `07:FE98`, `07:FEEA`, `07:FF2A`, `07:FF47` |
| Projectile at $1318 + $40 * slot | +$1E | 2 | Signed vertical step $40 and adjacent signed horizontal step. The latter is untouched in this publication and setup path. | `07:FEA8`, `07:FEEA` |
| Projectile at $1318 + $40 * slot | +$20 | 2 | Descriptor address $D2C7 in the usual data bank $06. Terrain extents at offsets seven and eight are each five. | `07:FEA2`, `07:FF12` |
| Projectile at $1318 + $40 * slot | +$22 | 4 | Saved integer X then Y for terrain reconciliation. The normal dispatcher updates these before movement. | `80:DCAD`, `80:DCB1`, `07:FF12` |
| Projectile at $1318 + $40 * slot | +$26 | 1 | Contact damage parameter two. | `07:FE77`, `07:FF00` |
| Projectile at $1318 + $40 * slot | +$27 | 1 | Initial HP ten. Weapon service masks bit 7. | `07:FE73`, `07:FF06` |
| Projectile at $1318 + $40 * slot | +$28 | 1 | Response selector three on allocation, changed to two at initialization. | `02:D8FC`, `07:FE6F` |
| Projectile at $1318 + $40 * slot | +$2B | 1 | Terrain contact flags. Bits zero or one indicate a side, bit two indicates ground. The local branch ignores a ceiling-only result. | `07:FF16`, `07:FF18`, `07:FF1C`, `07:FF4B` |
| Projectile at $1318 + $40 * slot | +$2F | 1 | Forced to one in initialization and active motion. The shared weapon selector checks this field for weapon $12. | `07:FE81`, `07:FEE4`, `07:FF06` |
| Projectile at $1318 + $40 * slot | +$30 | 1 | Weapon inhibit byte and special phase-six countdown. | `07:FE79`, `07:FEBD`, `07:FF06` |
| Projectile at $1318 + $40 * slot | +$31 | 2 | Pending pose lookup base used by $04:BCA2 with data bank $05. | `07:FE9D`, `07:FEB4` |
| Projectile at $1318 + $40 * slot | +$33 | 1 | Sign bit bypasses the phase-six countdown. Shared response dispatch uses bits zero through two and a second selector from bits three and four. | `07:FEB9`, `07:FEBB`, `07:FEC1` |
| Projectile at $1318 + $40 * slot | +$36 | 1 | Contact budget initialized to eight. The first side-only reflection also consumes first-contact eligibility. | `07:FEAC`, `07:FF2C`, `07:FF31`, `07:FF5B` |
| Projectile at $1318 + $40 * slot | +$3E | 2 | Owner direct page copied at creation. An empty owner or owner phase four requests removal. No ID or generation check. | `39:978E`, `07:FEF0`, `07:FEF2`, `07:FEF7` |
| Worm Seeker-R owner | +$02 | 1 | Even secondary offset. Zero has an alternating gate, two and four each fire on path index $30. | `39:9362`, `39:9364`, `39:9465`, `39:94BE` |
| Worm Seeker-R owner | +$34 | 2 | Word path index. The two indexed routes test the updated value. The alternate gate accepts only $0033 and $00EF. | `39:9430`, `39:946D`, `39:95FD`, `39:9601`, `39:971D` |
| Worm Seeker-R owner | +$36 | 1 | Owner path bias. A nonzero value suppresses one firing gate and selects decrement in the indexed routes. The projectile has a distinct field at the same offset. | `39:9463`, `39:949B`, `39:95F4`, `39:9714` |
| Worm Seeker-R owner | +$38 | 1 | Archived attribute byte copied into each projectile. | `39:9352`, `39:977C` |
| Shared memory | $7F:CFFD | 1 | Toggle read by the travel helper and then by the alternate firing gate, which requires a zero byte. | `39:9580`, `39:95A1`, `39:972B`, `39:972F` |
| Low RAM | $1F26 | 1 | Selects the ordinary or restricted projectile pass. Rechecked after individual slots. | `80:D9B1`, `80:DC68`, `80:DC96` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8FA` | `8E F9` | `80` | `80:F98E` | `80:DCBD` | Pool-local ID $11 uses the word at $80:F8FA. |
| `80:F98F` | `55 FE 07` | encoded | `07:FE55` | `80:F98E` | The actual long operand uses bank $07. |
| `07:FE5B` | `67 FE` | `07` | `07:FE67` | `07:FE57` | Offset 0. Initialize. |
| `07:FE5D` | `DE FE` | `07` | `07:FEDE` | `07:FE57` | Offset 2. Advance and test owner, hits and terrain. |
| `07:FE5F` | `D1 FE` | `07` | `07:FED1` | `07:FE57` | Offset 4. Conditional effect and release. |
| `07:FE61` | `B9 FE` | `07` | `07:FEB9` | `07:FE57` | Offset 6. Check status and countdown. |
| `07:FE63` | `C6 FE` | `07` | `07:FEC6` | `07:FE57` | Offset 8. Restore phase two and rejoin. |
| `07:FE65` | `CC FE` | `07` | `07:FECC` | `07:FE57` | Offset 10. Delegate to the shared handler. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Normal entry with snapshots. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Restricted entry without snapshots. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Restricted visibility refresh. |
| `07:FEB1` | `67 B9 04` | encoded | `04:B967` | `07:FEB0` | Start program one. |
| `07:FEB5` | `A2 BC 04` | encoded | `04:BCA2` | `07:FEB4` | Handle pending pose metadata. |
| `07:FEC2` | `3F DB 02` | encoded | `02:DB3F` | `07:FEC1` | Shared response selector. |
| `07:FECD` | `F6 DD 02` | encoded | `02:DDF6` | `07:FECC` | Shared phase-ten entry. |
| `07:FED6` | `E0 D6 04` | encoded | `04:D6E0` | `07:FED5` | Centered effect attempt. |
| `07:FEDA` | `33 D9 02` | encoded | `02:D933` | `07:FED9` | Release projectile record. |
| `07:FEE7` | `36 D6 02` | encoded | `02:D636` | `07:FEE6` | Visibility gate and queue. |
| `07:FEEB` | `C2 D7 02` | encoded | `02:D7C2` | `07:FEEA` | Apply signed steps, then integrate. |
| `07:FF01` | `31 CB 04` | encoded | `04:CB31` | `07:FF00` | Body contact. |
| `07:FF07` | `74 CB 04` | encoded | `04:CB74` | `07:FF06` | Weapon status. |
| `07:FF13` | `E6 C0 04` | encoded | `04:C0E6` | `07:FF12` | Terrain resolver with coordinate restoration enabled. |
| `07:FE9B` | `E1 F2` | `05` | `05:F2E1` | `07:FE9A` | Immediate word stored at +$31. The pose service selects DBR $05 when reading through +$31. |
| `07:FEA0` | `C7 D2` | `06` | `06:D2C7` | `07:FE9F` | Immediate word stored at +$20. Descriptor reads assume the normal data bank $06. |
| `39:9741` | `DE D8 02` | encoded | `02:D8DE` | `39:9740` | Search the eight-record projectile pool. |
| `80:FA7D` | `CA FB` | `80` | `80:FBCA` | `80:DD24` | Actor ID $27 selects $80:FA2F + $4E. |
| `80:FBCB` | `25 92 39` | encoded | `39:9225` | `80:FBCA` | Actor controller, identified in docs/bosses/X3.md. |
| `39:922D` | `39 92` | `39` | `39:9239` | `39:9229` | Startup. |
| `39:922F` | `52 93` | `39` | `39:9352` | `39:9229` | Active owner. |
| `39:9231` | `C1 94` | `39` | `39:94C1` | `39:9229` | Phase that retires the linked projectile. |
| `39:9233` | `3D 93` | `39` | `39:933D` | `39:9229` | Alternate entry six. |
| `39:9235` | `43 93` | `39` | `39:9343` | `39:9229` | Alternate entry eight. |
| `39:9237` | `49 93` | `39` | `39:9349` | `39:9229` | Alternate entry ten. |
| `39:9441` | `3E 97` | `39` | `39:973E` | `39:9440` | Independent allocation attempt, variant 0. |
| `39:9446` | `3E 97` | `39` | `39:973E` | `39:9445` | Independent allocation attempt, variant 1. |
| `39:947E` | `3E 97` | `39` | `39:973E` | `39:947D` | Independent allocation attempt, variant 0. |
| `39:9483` | `3E 97` | `39` | `39:973E` | `39:9482` | Independent allocation attempt, variant 1. |
| `39:9734` | `3E 97` | `39` | `39:973E` | `39:9733` | Independent allocation attempt, variant 0. |
| `39:9739` | `3E 97` | `39` | `39:973E` | `39:9738` | Independent allocation attempt, variant 1. |
| `80:D9B7` | `7B DC` | `80` | `80:DC7B` | `80:D9B6` | Restricted projectile scan. |
| `80:D9BC` | `59 DC` | `80` | `80:DC59` | `80:D9BB` | Normal projectile scan. |
| `80:D9D1` | `E2 DC` | `80` | `80:DCE2` | `80:D9D0` | Restricted actor scan. |
| `80:D9D6` | `C0 DC` | `80` | `80:DCC0` | `80:D9D5` | Normal actor scan. |
| `39:93A5` | `AF 93` | `39` | `39:93AF` | `39:9364` | Travel with alternating index updates. |
| `39:93A7` | `2B 94` | `39` | `39:942B` | `39:9364` | Indexed motion with exit at six. |
| `39:93A9` | `68 94` | `39` | `39:9468` | `39:9364` | Indexed motion with exit at 120. |
| `39:93AB` | `2D 95` | `39` | `39:952D` | `39:9364` | Other secondary route, not expanded here. |
| `39:93AD` | `4C 95` | `39` | `39:954C` | `39:9364` | Other secondary route, not expanded here. |
| `39:93B0` | `7E 95` | `39` | `39:957E` | `39:93AF` | Alternating path helper. |
| `39:95CE` | `14 97` | `39` | `39:9714` | `39:95CD` | Conditional pair test. |
| `39:942C` | `F4 95` | `39` | `39:95F4` | `39:942B` | Common indexed motion before the $30 test. |
| `39:9469` | `F4 95` | `39` | `39:95F4` | `39:9468` | Common indexed motion before the $30 test. |
| `02:DB6C` | `76 DB` | `02` | `02:DB76` | `02:DB50` | Shared response low bits 1. Availability for this projectile remains unverified. |
| `02:DB6E` | `83 DC` | `02` | `02:DC83` | `02:DB50` | Shared response low bits 2. Availability for this projectile remains unverified. |
| `02:DB70` | `0A DD` | `02` | `02:DD0A` | `02:DB50` | Shared response low bits 3. Availability for this projectile remains unverified. |
| `02:DB72` | `20 DD` | `02` | `02:DD20` | `02:DB50` | Shared response low bits 4. Availability for this projectile remains unverified. |
| `02:DB74` | `4F DD` | `02` | `02:DD4F` | `02:DB50` | Shared response low bits 5. Availability for this projectile remains unverified. |
| `02:DB5A` | `36 D6 02` | encoded | `02:D636` | `02:DB59` | Conditional visibility refresh. |
| `02:DB5E` | `8A D5 02` | encoded | `02:D58A` | `02:DB5D` | Camera retirement envelope. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCA9

Ordinary dispatcher snapshots positions. The restricted call enters at $80:DCB3 after those stores.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save previous integer X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save previous integer Y.
80:DCB3  16   8   SEP #$20          ; Select A8. The caller already set X8.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear only visibility bit 7.
80:DCB9   8   8   LDA $0A           ; Read the ID within the projectile pool.
80:DCBB   8   8   ASL A             ; Double it in byte mode.
80:DCBC   8   8   TAX               ; Transfer the byte offset $22 for ID $11.
80:DCBD   8   8   JMP ($F8D8,X)     ; Jump via the word at $80:F8D8 + X in the current program bank.
```

### 80:F98E

Projectile $11 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F98E   8   8   JSL $07FE55       ; Call bank $07.
80:F992   8   8   RTS               ; Return to the slot loop.
```

### 07:FE55

Phase dispatch under M8/X8. The six words occupy $07:FE5B through $07:FE66.

```asm
; Source    M   X   Instruction       Interpretation
07:FE55   8   8   LDX $01           ; Read an even offset directly.
07:FE57   8   8   JSR ($FE5B,X)     ; Call a bank $07 word without a local bounds check.
07:FE5A   8   8   RTL               ; Return to the bridge.
```

### 80:DC59

Ordinary eight-slot projectile pass. The selector is tested after each record.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Start at $1318.
80:DC5E  16   8   TCD               ; Set D for this record.
80:DC5F  16   8   SEP #$30          ; Narrow A and indexes.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip empty slots.
80:DC65   8   8   JSR $DCA9         ; Run the dispatcher including the position snapshot.
80:DC68   8   8   LDA $1F26         ; Read the pass selector.
80:DC6B   8   8   BNE $80:DC96      ; Nonzero switches to the restricted loop increment.
80:DC6D   8   8   REP #$21          ; Widen A and clear carry.
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance one $40-byte record.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; Continue below the exclusive limit $1518.
80:DC78  16   8   SEP #$30          ; Restore M8/X8.
80:DC7A   8   8   RTS
```

### 80:DC7B

Restricted pass can call a negative activity record after the position snapshot instructions.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318        ; Start at the same pool head.
80:DC80  16   8   TCD               ; Set D.
80:DC81  16   8   SEP #$30          ; Select M8/X8.
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Skip zero activity.
80:DC87   8   8   BPL $80:DC8E      ; Positive records can only refresh visibility.
80:DC89   8   8   JSR $DCB3         ; Negative activity enters directly at $80:DCB3, leaving +$22 and +$24 untouched.
80:DC8C   8   8   BRA $80:DC96      ; Recheck the pass selector.
```

### 80:DC8E

Restricted refresh and loop advance.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Bit 7 clear bypasses submission.
80:DC92   8   8   JSL $02D636       ; Refresh a previously visible positive record.
80:DC96   8   8   LDA $1F26         ; Read the selector again.
80:DC99   8   8   BEQ $80:DC68      ; Zero transfers to the ordinary increment path.
80:DC9B   8   8   REP #$21          ; Set M16 and clear carry.
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040        ; Advance $40.
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80      ; Continue the restricted loop below $1518.
80:DCA6  16   8   SEP #$30          ; Restore byte widths.
80:DCA8   8   8   RTS
```

### 07:FE67

Phase zero initializes a vulnerable record, saves its attributes and selects a direction.

```asm
; Source    M   X   Instruction       Interpretation
07:FE67   8   8   SEP #$20
07:FE69   8   8   LDA #$02
07:FE6B   8   8   STA $01           ; Select phase two for the next dispatch.
07:FE6D   8   8   LDA #$02
07:FE6F   8   8   STA $28           ; Response row two.
07:FE71   8   8   LDA #$0A
07:FE73   8   8   STA $27           ; Initial HP ten.
07:FE75   8   8   LDA #$02
07:FE77   8   8   STA $26           ; Contact damage two.
07:FE79   8   8   STZ $30           ; Clear hit inhibit.
07:FE7B   8   8   LDA $11
07:FE7D   8   8   STA $10           ; Save the entire attribute byte.
07:FE7F   8   8   LDA #$01
07:FE81   8   8   STA $2F           ; Set +$2F to one.
07:FE83   8   8   LDA $03
07:FE85   8   8   BIT #$01          ; Test bit zero of the producer field +$03.
07:FE87   8   8   REP #$20
07:FE89  16   8   BNE $07:FE90      ; A set bit chooses positive velocity.
07:FE8B  16   8   LDA #$FF20
07:FE8E  16   8   BRA $07:FE93      ; Otherwise use -$00E0.
```

### 07:FE90

Positive X seed.

```asm
; Source    M   X   Instruction       Interpretation
07:FE90  16   8   LDA #$00E0        ; Load +$00E0.
```

### 07:FE93

Complete setup, start the program and process the pending pose.

```asm
; Source    M   X   Instruction       Interpretation
07:FE93  16   8   STA $1A           ; Horizontal rate is +/-224 subpixels per update.
07:FE95  16   8   LDA #$0080
07:FE98  16   8   STA $1C           ; Start with an upward rate of 128 subpixels.
07:FE9A  16   8   LDA #$F2E1
07:FE9D  16   8   STA $31           ; Set the pose table base at +$31.
07:FE9F  16   8   LDA #$D2C7
07:FEA2  16   8   STA $20           ; Install descriptor $D2C7.
07:FEA4  16   8   SEP #$20
07:FEA6   8   8   LDA #$40
07:FEA8   8   8   STA $1E           ; Set vertical step $40.
07:FEAA   8   8   LDA #$08
07:FEAC   8   8   STA $36           ; Seed eight collision responses.
07:FEAE   8   8   LDA #$01
07:FEB0   8   8   JSL $04B967       ; Start program one.
07:FEB4   8   8   JSL $04BCA2       ; Process pending pose state. No integration on this initialization pass.
07:FEB8   8   8   RTS
```

### 07:FEB9

Phase six checks the special response byte before decrementing its timer.

```asm
; Source    M   X   Instruction       Interpretation
07:FEB9   8   8   LDA $33
07:FEBB   8   8   BMI $07:FEC1      ; Negative +$33 delegates immediately.
07:FEBD   8   8   DEC $30           ; Otherwise decrement +$30 as a byte. Zero on entry wraps to $FF.
07:FEBF   8   8   BNE $07:FEDE      ; A nonzero result enters the active body without rewriting phase.
07:FEC1   8   8   JSL $02DB3F       ; Dispatch the shared response on timeout or sign bit.
07:FEC5   8   8   RTS
```

### 07:FEC6

Phase eight resumes active motion in the same dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:FEC6   8   8   LDA #$02
07:FEC8   8   8   STA $01           ; Set phase two.
07:FECA   8   8   BRA $07:FEDE      ; Branch directly to the active body.
```

### 07:FECC

Phase ten passes control to a shared service.

```asm
; Source    M   X   Instruction       Interpretation
07:FECC   8   8   JSL $02DDF6       ; Use the shared $02:DDF6 entry. Its $02:DEA7 helper recognizes projectile bases at or above $1318 and copies +$10 back to +$11.
07:FED0   8   8   RTS
```

### 07:FED1

Phase four conditionally requests a centered effect and always clears the slot.

```asm
; Source    M   X   Instruction       Interpretation
07:FED1   8   8   LDA $02
07:FED3   8   8   BNE $07:FED9      ; A nonzero +$02 skips the effect.
07:FED5   8   8   JSL $04D6E0       ; Stage the current origin and request the shared effect.
07:FED9   8   8   JSL $02D933       ; Clear words at +$00, +$02, +$0E and +$2C.
07:FEDD   8   8   RTS
```

### 07:FEDE

Run submission and motion before reading the parent slot.

```asm
; Source    M   X   Instruction       Interpretation
07:FEDE   8   8   LDA $10
07:FEE0   8   8   TSB $11           ; OR the saved attributes into the current byte.
07:FEE2   8   8   LDA #$01
07:FEE4   8   8   STA $2F           ; Force +$2F to one again.
07:FEE6   8   8   JSL $02D636       ; Refresh visibility at the pre-motion origin.
07:FEEA   8   8   JSL $02D7C2       ; Subtract signed +$1E from the vertical rate and signed +$1F from the horizontal rate. Apply X plus horizontal rate and Y minus vertical rate.
07:FEEE   8   8   REP #$10
07:FEF0   8  16   LDX $3E           ; Read the parent address into X16.
07:FEF2   8  16   LDA $0000,X
07:FEF5   8  16   BEQ $07:FF61      ; An empty parent requests retirement.
07:FEF7   8  16   LDA $0001,X
07:FEFA   8  16   CMP #$04
07:FEFC   8  16   BEQ $07:FF61      ; Parent phase four also retires the child.
```

### 07:FEFE

Live parent path returns to M8/X8. Body contact precedes the weapon scan and terrain test.

```asm
; Source    M   X   Instruction       Interpretation
07:FEFE   8   8   SEP #$10          ; Restore byte indexes.
07:FF00   8   8   JSL $04CB31       ; Check contact with the player or Ride Armor.
07:FF04   8   8   BNE $07:FF61      ; A nonzero result requests retirement.
07:FF06   8   8   JSL $04CB74       ; Mask HP and scan active weapons when +$30 is clear and visibility is nonzero. The weapon $12 branch at $04:CB9C skips this receiver because +$2F is one.
07:FF0A   8   8   BMI $07:FF61      ; Negative status requests retirement.
07:FF0C   8   8   BEQ $07:FF12      ; Zero status skips attribute clearing.
07:FF0E   8   8   LDA #$0E
07:FF10   8   8   TRB $11           ; Positive status clears mask $0E.
07:FF12   8   8   JSL $04C0E6       ; Resolve terrain through the position-restoring entry.
07:FF16   8   8   LDA $2B
07:FF18   8   8   BIT #$03
07:FF1A   8   8   BNE $07:FF4B      ; Either side bit selects the side branch.
07:FF1C   8   8   BIT #$04
07:FF1E   8   8   BNE $07:FF22      ; Otherwise ground bit $04 selects vertical reflection.
07:FF20   8   8   BRA $07:FF69      ; No side or ground bit returns without spending the budget.
```

### 07:FF22

Ground response, also used when a side and ground bit are set together.

```asm
; Source    M   X   Instruction       Interpretation
07:FF22   8   8   REP #$20
07:FF24  16   8   LDA $1C
07:FF26  16   8   EOR #$FFFF
07:FF29  16   8   INC A
07:FF2A  16   8   STA $1C           ; Negate the full Y rate using complement plus one.
07:FF2C  16   8   LDA $36
07:FF2E  16   8   AND #$00FF        ; Ignore adjacent +$37 when checking the remaining budget.
07:FF31  16   8   CMP #$0008
07:FF34  16   8   BNE $07:FF59      ; Only a budget still equal to eight qualifies for the first-contact adjustment.
07:FF36  16   8   LDA $0B           ; A remains 16-bit. Both +$0B and +$0C participate.
07:FF38  16   8   BEQ $07:FF51      ; A zero word goes to horizontal negation too.
07:FF3A  16   8   REP #$20
07:FF3C  16   8   LDA $1C
07:FF3E  16   8   LSR A             ; Take the unsigned half of the reflected rate.
07:FF3F  16   8   STA $0000         ; Save the half.
07:FF42  16   8   LSR A             ; Shift again for the unsigned quarter.
07:FF43  16   8   CLC
07:FF44  16   8   ADC $0000
07:FF47  16   8   STA $1C           ; Store floor(v/2) + floor(v/4), preserving the two independent truncations.
07:FF49  16   8   BRA $07:FF59      ; Join the common decrement.
```

### 07:FF4B

Side contact checks the ground bit in A8.

```asm
; Source    M   X   Instruction       Interpretation
07:FF4B   8   8   BIT #$04
07:FF4D   8   8   BNE $07:FF22      ; With ground present, use the vertical response first. A pure side hit continues to X negation.
07:FF4F   8   8   REP #$20
```

### 07:FF51

Horizontal reflection. Entry from the side branch widens A at $07:FF4F. The first-contact zero-word branch already has M16.

```asm
; Source    M   X   Instruction       Interpretation
07:FF51  16   8   LDA $1A
07:FF53  16   8   EOR #$FFFF
07:FF56  16   8   INC A
07:FF57  16   8   STA $1A           ; Negate the X rate.
```

### 07:FF59

Charge one budget unit per handled contact.

```asm
; Source    M   X   Instruction       Interpretation
07:FF59  16   8   SEP #$20
07:FF5B   8   8   DEC $36           ; Decrement the low byte once even for combined contacts.
07:FF5D   8   8   BEQ $07:FF61      ; Zero requests retirement.
07:FF5F   8   8   BRA $07:FF69      ; Otherwise return to the wrapper.
```

### 07:FF61

Retirement request. The owner checks enter with X16 and the other paths with X8.

```asm
; Source    M   X   Instruction       Interpretation
07:FF61   8  16   SEP #$10          ; Normalize index width.
07:FF63   8   8   LDA #$04
07:FF65   8   8   STA $01           ; Set phase four for a later dispatch.
07:FF67   8   8   STZ $02           ; Clear +$02 so normal retirement requests an effect.
07:FF69   8   8   RTS               ; Return without a second submission.
```

### 02:D8DE

Projectile allocator widens both registers before the search.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Start at $1318.
02:D8E3  16  16   LDA $0000,X       ; Check the first word, including phase.
02:D8E6  16  16   BEQ $02:D8F8      ; Both bytes zero selects this slot.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance $40 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Continue below $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Exhaustion returns one with Z clear and X16.
02:D8F7   8  16   RTL
```

### 02:D8F8

On allocation success, the caller still has to publish the active byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Default response selector three. Projectile initialization overwrites this with two.
02:D8FF   8  16   SEP #$22          ; Return M8/X16 with Z set.
02:D901   8  16   RTL
```

### 39:973E

Producer attempts to reserve one projectile at a time.

```asm
; Source    M   X   Instruction       Interpretation
39:973E   8   8   REP #$10          ; Widen the row and destination indexes.
39:9740   8  16   JSL $02D8DE       ; Search for a free projectile.
39:9744   8  16   BNE $39:9791      ; Failure returns without publishing the record.
39:9746   8  16   INC $0000,X       ; Claim it by incrementing activity to one.
```

### 39:9749

Fill in a projectile using parent D and destination X16.

```asm
; Source    M   X   Instruction       Interpretation
39:9749   8  16   LDA #$11
39:974B   8  16   STA $000A,X       ; Set local ID $11.
39:974E   8  16   LDA $18
39:9750   8  16   STA $0018,X       ; Copy +$18.
39:9753   8  16   LDA $16
39:9755   8  16   STA $0016,X       ; Copy +$16.
39:9758   8  16   TYA
39:9759   8  16   STA $000B,X       ; Copy Y low to +$0B. The adjacent +$0C is untouched.
39:975C   8  16   STZ $03           ; Clear producer scratch.
39:975E   8  16   LDA $05
39:9760   8  16   CMP #$77
39:9762   8  16   BPL $39:9768      ; Use the sign of byte (X low - $77), not the carry.
39:9764   8  16   LDA #$01
39:9766   8  16   TSB $03           ; A negative result sets direction bit zero.
39:9768   8  16   LDA $08
39:976A   8  16   CMP #$67
39:976C   8  16   BPL $39:9772      ; Also test the sign of byte (Y low - $67).
39:976E   8  16   LDA #$02
39:9770   8  16   TSB $03           ; Negative adds bit one.
39:9772   8  16   LDA $03
39:9774   8  16   STA $0003,X       ; Copy the packed direction to projectile +$03.
39:9777   8  16   STZ $03           ; Clear producer scratch again.
39:9779   8  16   STZ $0002,X       ; Clear projectile +$02.
39:977C   8  16   LDA $38
39:977E   8  16   STA $0011,X       ; Use saved parent +$38 as starting attributes.
```

### 39:9781

Publish only the integer coordinates and a live owner address.

```asm
; Source    M   X   Instruction       Interpretation
39:9781   8  16   REP #$20
39:9783  16  16   LDA $05
39:9785  16  16   STA $0005,X       ; Copy parent X without replacing the fraction.
39:9788  16  16   LDA $08
39:978A  16  16   STA $0008,X       ; Copy parent Y without replacing the fraction.
39:978D  16  16   TDC               ; Read the current direct page.
39:978E  16  16   STA $003E,X       ; Set the child owner pointer. No generation tag accompanies it.
```

### 39:9791

Both outcomes normalize M and X. Failure reaches SEP with M8, success with M16.

```asm
; Source    M   X   Instruction       Interpretation
39:9791  16  16   SEP #$30          ; Return with both registers narrow.
39:9793   8   8   RTS
```

### 80:DD10

Independent actor table for the producer. The ordinary pass snapshots position words first.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save previous X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save previous Y.
80:DD1A  16   8   SEP #$20          ; Restore narrow A.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear visibility bit 7.
80:DD20   8   8   LDA $0A           ; Read the actor ID.
80:DD22   8   8   ASL A             ; Double locally.
80:DD23   8   8   TAX               ; Transfer offset $4E for actor $27.
80:DD24   8   8   JMP ($FA2F,X)     ; Use bank $80 actor table $FA2F.
```

### 80:FBCA

Worm Seeker-R actor bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBCA   8   8   JSL $399225       ; Call the producer controller.
80:FBCE   8   8   RTS               ; Return to the actor loop.
```

### 39:9225

Producer phase dispatch. Its active and retirement words matter to the child.

```asm
; Source    M   X   Instruction       Interpretation
39:9225   8   8   SEP #$30          ; Force byte widths.
39:9227   8   8   LDX $01           ; Load the primary phase.
39:9229   8   8   JSR ($922D,X)     ; Call through a bank $39 word.
39:922C   8   8   RTL               ; Return to the actor bridge.
```

### 39:9714

Additional paired firing gate. Check a byte, then a full word, then a global byte.

```asm
; Source    M   X   Instruction       Interpretation
39:9714   8   8   LDA $36
39:9716   8   8   REP #$30
39:9718  16  16   AND #$00FF        ; Mask +$36 to the low byte only.
39:971B  16  16   BNE $39:973B      ; Nonzero suppresses the pair.
39:971D  16  16   LDA $34
39:971F  16  16   CMP #$0033        ; Compare the producer word with $0033.
39:9722  16  16   BEQ $39:9729      ; Equal advances to the global test.
39:9724  16  16   CMP #$00EF
39:9727  16  16   BNE $39:973B      ; The other accepted value is $00EF.
39:9729  16  16   SEP #$30          ; Restore byte registers.
39:972B   8   8   LDA $7FCFFD
39:972F   8   8   BNE $39:973B      ; A nonzero global latch suppresses both attempts.
39:9731   8   8   LDY #$00
39:9733   8   8   JSR $973E         ; Try the first projectile with Y zero.
39:9736   8   8   LDY #$01
39:9738   8   8   JSR $973E         ; Try the second with Y one regardless of the preceding result.
```

### 39:973B

Normalize the alternate gate exit. This SEP also accepts wide input on a failed word test.

```asm
; Source    M   X   Instruction       Interpretation
39:973B   8   8   SEP #$30          ; Force M8/X8 before return.
39:973D   8   8   RTS
```

### 80:D9B1

Select the projectile pass before processing the owner pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26
80:D9B4   8   8   BEQ $80:D9BB      ; Zero uses ordinary projectiles.
80:D9B6   8   8   JSR $DC7B         ; Otherwise select restricted projectiles.
80:D9B9   8   8   BRA $80:D9BE      ; Join the next pass.
```

### 80:D9BB

Ordinary projectiles run before the intervening pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; Scan all projectile slots.
80:D9BE   8   8   LDX $1F28
80:D9C1   8   8   BEQ $80:D9C8      ; Zero selects the ordinary intervening pass.
80:D9C3   8   8   JSR $DAC2         ; Call its restricted variant.
80:D9C6   8   8   BRA $80:D9CB      ; Join at the actor selection.
```

### 80:D9C8

Select the owner pass after the projectile pass has ended.

```asm
; Source    M   X   Instruction       Interpretation
80:D9C8   8   8   JSR $DAA0         ; Run the intervening ordinary pass.
80:D9CB   8   8   LDA $1F27
80:D9CE   8   8   BEQ $80:D9D5      ; Zero selects regular actors.
80:D9D0   8   8   JSR $DCE2         ; Call the restricted actor loop.
80:D9D3   8   8   BRA $80:D9D8      ; Rejoin the scheduler.
```

### 80:D9D5

Normal actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D5   8   8   JSR $DCC0         ; Scan actors, including a live owner $27. Projectiles published here have missed the preceding pass.
```

### 39:9352

Owner phase two. The active secondary state picks the possible producer route.

```asm
; Source    M   X   Instruction       Interpretation
39:9352   8   8   LDA $38
39:9354   8   8   TSB $11           ; Restore saved attributes.
39:9356   8   8   LDA $0B
39:9358   8   8   BNE $39:9362      ; Secondary records bypass the two main-body services.
39:935A   8   8   JSL $02DF64       ; Service hit response.
39:935E   8   8   JSL $04D8D5       ; Run the second owner service.
39:9362   8   8   LDX $02           ; Read the secondary offset.
39:9364   8   8   JSR ($93A5,X)     ; Select the bank $39 word. The reviewed firing routes use offsets zero, two and four.
```

### 39:93AF

Owner secondary offset zero calls its position helper before subsequent path decisions.

```asm
; Source    M   X   Instruction       Interpretation
39:93AF   8   8   JSR $957E         ; Update the path and evaluate the gated pair.
39:93B2   8   8   JSR $9677         ; Continue the owner update.
```

### 39:957E

On the ordinary travel route only every other latch value permits the path increment.

```asm
; Source    M   X   Instruction       Interpretation
39:957E   8   8   REP #$30
39:9580  16  16   LDA $7FCFFD
39:9584  16  16   AND #$0001
39:9587  16  16   BNE $39:9599      ; When latch bit zero is set, retain the current path index.
39:9589  16  16   INC $34           ; Increment the word.
39:958B  16  16   LDA $34
39:958D  16  16   CMP #$0180
39:9590  16  16   BPL $39:9594      ; A clear sign after subtracting $180 selects reset for normal range values.
39:9592  16  16   BRA $39:9599      ; Otherwise retain the increment.
```

### 39:9594

Wrap the ordinary path.

```asm
; Source    M   X   Instruction       Interpretation
39:9594  16  16   LDA #$0000
39:9597  16  16   STA $34           ; Write zero to the path index.
```

### 39:9599

Toggle the latch before checking the alternate firing gate. Sample owner coordinates at the selected path index.

```asm
; Source    M   X   Instruction       Interpretation
39:9599  16  16   SEP #$20
39:959B   8  16   LDA $7FCFFD
39:959F   8  16   EOR #$01
39:95A1   8  16   STA $7FCFFD       ; Flip the low bit in $7F:CFFD.
39:95A5   8  16   SEP #$20
39:95A7   8  16   LDA $7FCFFF
39:95AB   8  16   STA $09           ; Install the saved high Y.
39:95AD   8  16   LDX $34           ; Load the path index.
39:95AF   8  16   LDA $399829,X     ; Read low X from its indexed path.
39:95B3   8  16   STA $05           ; Set low X.
39:95B5   8  16   LDA $3999A9,X     ; Read low Y.
39:95B9   8  16   CLC
39:95BA   8  16   ADC $36
39:95BC   8  16   STA $08           ; Set low Y after adding +$36.
39:95BE   8  16   LDA $36
39:95C0   8  16   BNE $39:95C8      ; Nonzero bias skips high-byte correction.
39:95C2   8  16   LDA $08
39:95C4   8  16   BPL $39:95C8      ; Nonnegative low Y also skips correction.
39:95C6   8  16   DEC $09           ; Adjust high Y.
39:95C8   8  16   JSR $95D4         ; Publish the owner coordinates to its history. This helper returns with narrow registers.
```

### 39:95CB

The alternating path can request a pair after publishing position.

```asm
; Source    M   X   Instruction       Interpretation
39:95CB   8   8   SEP #$10          ; Keep X8.
39:95CD   8   8   JSR $9714         ; Evaluate the $33 and $EF gates using the toggled latch.
39:95D0   8   8   JSR $96B7         ; Continue the parent update.
39:95D3   8   8   RTS
```

### 39:942B

Owner secondary offset two tests the updated path word.

```asm
; Source    M   X   Instruction       Interpretation
39:942B   8   8   JSR $95F4         ; Advance a path sample.
39:942E   8   8   REP #$20
39:9430  16   8   LDA $34
39:9432  16   8   CMP #$0006
39:9435  16   8   BEQ $39:9449      ; Index six exits this mode.
39:9437  16   8   CMP #$0030
39:943A  16   8   SEP #$20
39:943C   8   8   BNE $39:9448      ; An index other than $30 returns without firing.
39:943E   8   8   LDY #$00
39:9440   8   8   JSR $973E         ; Attempt variant zero.
39:9443   8   8   LDY #$01
39:9445   8   8   JSR $973E         ; Attempt variant one.
39:9448   8   8   RTS
```

### 39:9449

First path exit reloads the travel index.

```asm
; Source    M   X   Instruction       Interpretation
39:9449  16   8   SEP #$20
39:944B   8   8   LDA $7FCFFE
39:944F   8   8   CMP #$0C          ; Check the mode byte against $0C.
39:9451   8   8   REP #$20
39:9453  16   8   BNE $39:945C      ; Other modes use the smaller index.
39:9455  16   8   LDA #$0121
39:9458  16   8   STA $34           ; Store $0121.
39:945A  16   8   BRA $39:9461      ; Join the reset.
```

### 39:945C

Alternate travel reload and shared reset.

```asm
; Source    M   X   Instruction       Interpretation
39:945C  16   8   LDA #$0061
39:945F  16   8   STA $34           ; Store $0061.
39:9461  16   8   SEP #$20
39:9463   8   8   STZ $36           ; Clear the path bias.
39:9465   8   8   STZ $02           ; Return to owner secondary zero.
39:9467   8   8   RTS
```

### 39:9468

Owner secondary offset four uses the same pair at $30 and a different exit index.

```asm
; Source    M   X   Instruction       Interpretation
39:9468   8   8   JSR $95F4         ; Advance the indexed sample.
39:946B   8   8   REP #$20
39:946D  16   8   LDA $34
39:946F  16   8   CMP #$0078
39:9472  16   8   BEQ $39:9486      ; Index $78 selects the exit.
39:9474  16   8   CMP #$0030
39:9477  16   8   SEP #$20
39:9479   8   8   BNE $39:9485      ; Return if the updated index differs from $30.
39:947B   8   8   LDY #$00
39:947D   8   8   JSR $973E         ; Attempt variant zero.
39:9480   8   8   LDY #$01
39:9482   8   8   JSR $973E         ; Attempt variant one.
39:9485   8   8   RTS
```

### 39:9486

Second path exit resets position and selects a subsequent travel index.

```asm
; Source    M   X   Instruction       Interpretation
39:9486  16   8   REP #$20
39:9488  16   8   LDA #$0010
39:948B  16   8   CLC
39:948C  16   8   ADC $1E60
39:948F  16   8   CLC
39:9490  16   8   ADC #$00B0
39:9493  16   8   STA $08           ; Write integer Y at camera Y plus $C0.
39:9495  16   8   STZ $34           ; Default path index to zero.
39:9497  16   8   SEP #$20
39:9499   8   8   LDA #$B0
39:949B   8   8   STA $36           ; Set path bias $B0.
39:949D   8   8   LDA #$00
39:949F   8   8   STA $7FCFFE       ; Clear mode.
39:94A3   8   8   REP #$20
39:94A5  16   8   LDA $05
39:94A7  16   8   AND #$00FF
39:94AA  16   8   CMP #$00E0
39:94AD  16   8   BEQ $39:94BC      ; Low X equal to $E0 keeps the defaults.
39:94AF  16   8   LDA #$00C0
39:94B2  16   8   STA $34           ; Otherwise resume at index $C0.
39:94B4  16   8   SEP #$20
39:94B6   8   8   LDA #$08
39:94B8   8   8   STA $7FCFFE       ; Remember mode eight.
39:94BC   8   8   SEP #$20
39:94BE   8   8   STZ $02           ; Select secondary offset zero.
39:94C0   8   8   RTS
```

### 39:95F4

Path increment for both indexed routes.

```asm
; Source    M   X   Instruction       Interpretation
39:95F4   8   8   LDA $36
39:95F6   8   8   REP #$20
39:95F8  16   8   AND #$00FF
39:95FB  16   8   BNE $39:9601      ; Nonzero bias selects decrement.
39:95FD  16   8   INC $34           ; Otherwise increment the word.
39:95FF  16   8   BRA $39:9603      ; Join the position sample.
```

### 39:9601

Apply the path sample before the owner tests its index.

```asm
; Source    M   X   Instruction       Interpretation
39:9601  16   8   DEC $34           ; Decrement the index for a nonzero bias.
39:9603  16   8   REP #$10
39:9605  16  16   SEP #$20
39:9607   8  16   LDX $34           ; Select the path index as X16.
39:9609   8  16   LDA $399B29,X     ; Read the indexed Y byte.
39:960D   8  16   STA $08           ; Store low Y.
39:960F   8  16   SEP #$10
39:9611   8   8   JSR $95D4         ; Publish the new position.
39:9614   8   8   RTS
```

### 02:DB3F

Phase-six timeout delegates to a shared response directory.

```asm
; Source    M   X   Instruction       Interpretation
02:DB3F   8   8   LDA $33
02:DB41   8   8   AND #$07          ; Isolate the low three bits.
02:DB43   8   8   DEC A             ; Convert a one-based selector into a zero-based byte.
02:DB44   8   8   ASL A             ; Scale to word stride.
02:DB45   8   8   TAX
02:DB46   8   8   LDA $33
02:DB48   8   8   AND #$18
02:DB4A   8   8   LSR A
02:DB4B   8   8   LSR A
02:DB4C   8   8   STA $0000         ; Stage (+$33 & $18) >> 2 as a second even offset.
02:DB4F   8   8   PHP
02:DB50   8   8   JSR ($DB6C,X)     ; Use the resulting X in a bank $02 table. No bounds guard is visible at this call.
02:DB53   8   8   BCS $02:DB58      ; Carry set from the response requests visibility refresh.
02:DB55   8   8   PLP               ; Restore the saved input widths.
```

### 02:DB56

Carry-clear response.

```asm
; Source    M   X   Instruction       Interpretation
02:DB56   8   8   BRA $02:DB5D      ; Skip visibility refresh.
```

### 02:DB58

Carry-set response.

```asm
; Source    M   X   Instruction       Interpretation
02:DB58   8   8   PLP               ; Restore the saved M8/X8 flags before the long call.
```

### 02:DB59

Shared response tail. The ordinary phase-two controller does not use this camera retirement check.

```asm
; Source    M   X   Instruction       Interpretation
02:DB59   8   8   JSL $02D636       ; Refresh visible status only on the carry-set path.
02:DB5D   8   8   JSL $02D58A       ; Check relative X [-64,320) and Y [-64,288).
02:DB61   8   8   BCC $02:DB6B      ; Inside the envelope, return without this retirement request.
02:DB63   8   8   LDA #$04
02:DB65   8   8   STA $01           ; Outside, request phase four.
02:DB67   8   8   LDA #$40
02:DB69   8   8   TRB $33           ; Clear response bit six.
02:DB6B   8   8   RTL
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x3/x3-service-04bca2.md`
- `docs/parity/native-code/x3/x3-actor-head-gunner-customer.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-actor-wall-cancer.md`
- `docs/bosses/X3.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/08.xlevel`

## Open questions

- This is a static producer and controller trace. It does not establish which boss routes occur during play, whether both variants survive the first update or the timing of any particular fight. The surrounding owner state machine and shared special response paths are only partially followed.
- The local code does not set phases six, eight or ten. Their handlers are present, but their external writers and reachability for this projectile are unresolved. No claim is made about every weapon response, terrain material or queue outcome.
- No parent generation check is visible. A recycled parent slot, nonzero +$0C or retained signed +$1F can alter behavior. The ordinary actor descriptor assumes DBR $06. Runtime memory and bank state were not sampled.
