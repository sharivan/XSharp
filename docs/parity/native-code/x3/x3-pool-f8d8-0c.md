# X3 — X3 Carry Arm payload, projectile $0C and linked release

This projectile has no direct level event. Stage 01 tuple index 76 is type 3 ID $0F at 5008,1408, identified as the Carry Arm encounter by the XSharp review. Transport actor $0A requests a companion and a small record before projectile $0C. Their slots are distinct. The projectile dispatcher starts in byte mode at $80:DC5F or $80:DC81, uses $80:F8F0 and bridges through $80:F975. The payload reserves a bay only on initialization. The companion can update integer coordinates at transport X and Y + 24 + 42 through both links. Transport bit $20 latches payload substate 2. Cleanup either releases directly or tries six small children before a later release. XSharp represents the linked actors logically, reserves an eight-slot projectile record and uses live references for the bays. Compare allocation order, the delayed occupancy writes, contact timing and full-pool cases separately.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile direct page, stride $40 | +$00 | 1 | Occupancy. Positive and negative values differ in the alternate pass. | `80:DC61`, `80:DC83`, `07:9F7B`, `02:D935` |
| Projectile direct page, stride $40 | +$01 | 1 | Main byte displacement 0, 2, 4, 6, 8 or $0A. Read again after contacts. | `04:F7CA`, `04:F7DB`, `04:F82A`, `04:F85C`, `04:F87C`, `04:F898` |
| Projectile direct page, stride $40 | +$02 | 1 | Active offsets 0 and 2. Main 4 treats any nonzero value as immediate release. | `04:F818`, `04:F838`, `04:F854`, `04:F85F`, `04:F88E`, `04:F89B`, `04:F8D2` |
| Projectile direct page, stride $40 | +$05 | 2 | Integer X only. Attachment updates preserve the fractional byte at +$04. | `80:DCAB`, `07:9F96`, `07:A21E` |
| Projectile direct page, stride $40 | +$08 | 2 | Integer Y only. Attachment updates preserve the fractional byte at +$07. | `80:DCAF`, `07:9F9B`, `07:A227` |
| Projectile direct page, stride $40 | +$0A | 1 | Projectile ID $0C supplied by the transport. | `07:9F70`, `80:DCB9` |
| Projectile direct page, stride $40 | +$0B | 1 | Parameter two from a transport with parameter zero. | `07:9F78` |
| Projectile direct page, stride $40 | +$0E | 1 | Submission flags. Clear bit 7 before main dispatch. | `80:DC8E`, `80:DCB7`, `02:D939` |
| Projectile direct page, stride $40 | +$10 | 1 | Stored attribute copied back before active dispatch. | `04:F7EF`, `04:F834` |
| Projectile direct page, stride $40 | +$11 | 1 | Current attribute, conditionally masked and passed to cleanup children. | `04:F7ED`, `04:F836`, `04:F878`, `02:D9F9` |
| Projectile direct page, stride $40 | +$12 | 1 | Inherited byte supplied to cleanup children through low scratch. | `07:9F8F`, `04:F8AF` |
| Projectile direct page, stride $40 | +$16 | 1 | Payload group $2C replaces the inherited selection. | `07:9F8A`, `04:F7FB` |
| Projectile direct page, stride $40 | +$18 | 1 | Runtime value from $7F822B replaces the inherited value. | `07:9F85`, `04:F7E5` |
| Projectile direct page, stride $40 | +$1A | 2 | Transport direct-page backlink, read as a word without local validation. | `07:9F9F`, `04:F80D`, `04:F843`, `04:F882` |
| Projectile direct page, stride $40 | +$1F | 1 | Occupancy mask copied from transport +$1F and held until release. | `04:F812`, `04:F8D5` |
| Projectile direct page, stride $40 | +$20 | 2 | Contact record offset $D253 built from two bytes. Data bank $06 follows the X3 convention. | `04:F805`, `04:F809` |
| Projectile direct page, stride $40 | +$22 | 2 | Previous integer X saved in the normal pass. | `80:DCAD` |
| Projectile direct page, stride $40 | +$24 | 2 | Previous integer Y saved in the normal pass. | `80:DCB1` |
| Projectile direct page, stride $40 | +$26 | 1 | Inherited transport contact byte. | `07:9F35` |
| Projectile direct page, stride $40 | +$27 | 1 | Inherited health and status byte. The weapon scan strips the high bit. | `07:9F30`, `04:CB76`, `04:CB7A` |
| Projectile direct page, stride $40 | +$28 | 1 | Allocator class 3 is copied out, then replaced by class zero. | `02:D8FC`, `04:F7F3`, `04:F7F7` |
| Projectile direct page, stride $40 | +$2F | 1 | Attribute copy. A nonzero value affects weapon ID $12 filtering. | `04:F7F1`, `04:CB9C` |
| Projectile direct page, stride $40 | +$30 | 1 | Countdown for the conditional response. A nonzero count inhibits the weapon scan. | `04:F7DF`, `04:F820`, `04:F82C`, `04:CB7E` |
| Projectile direct page, stride $40 | +$33 | 1 | Sign bit forces immediate response when main offset 6 has a nonzero substate. | `04:F81C` |
| Projectile direct page, stride $40 | +$37 | 1 | Saved allocator class. | `04:F7F5` |
| Transport direct page | +$1F | 1 | Bit mask 1 or 2 selected from the previous global bit zero. | `07:9FAD`, `04:F80F` |
| Transport direct page | +$35 | 1 | Flags include $20 to bypass further parent tests, $C0 for full cleanup, bit zero for short release and bit 3 for feedback. | `07:9EE2`, `04:F845`, `04:F886`, `04:F889`, `07:A210`, `07:A066`, `07:A108`, `07:A16C`, `07:A187` |
| Transport direct page | +$36 | 2 | Linked companion slot. | `07:9EFF` |
| Transport direct page | +$38 | 2 | Projectile slot linked from the transport, read by the companion. | `07:9F40`, `07:A217` |
| Transport direct page | +$3A | 2 | Target X chosen from the two bay words. | `07:9FB7` |
| Transport direct page | +$3C | 2 | Target Y $0546. | `07:9FBF` |
| Low RAM | $1F54 | 1 | Shared occupancy bits. Choice precedes allocation. The payload itself sets and clears its mask on separate visits. | `07:9FA6`, `04:F814`, `04:F8D7` |
| Low RAM | $1F26 | 1 | Selector sampled between projectile visits to switch passes. | `80:DC68`, `80:DC96` |
| Assumed DBR $06 | $BD17 | 4 | Two little-endian horizontal targets $14B0 and $14E8, indexed by the mask AND 2. | `07:9FB4` |
| Companion direct page | +$1A | 2 | Companion backlink to the transport. Follow its +$38 word to find the payload. | `07:A20E`, `07:9F9F` |
| Cleanup record indexed by X | +$0A | 1 | ID $2B in the small pool at $1818, separate from projectile IDs. | `02:D9EB` |
| Cleanup record indexed by X | +$0B | 1 | Request variant carried in A. Three copies each of 3 and 4 when all six succeed. | `02:D9F1` |
| Assumed DBR $06 | $E2BB | 5 | Actor $0A row has group $14, runtime index 7, contact byte 2, health $12 and class 2. | `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193` |
| Assumed DBR $06 | $D253 | 4 | Contact record selected by the constructed offset. Both center offsets are zero and the two extents are $18. | `04:F805`, `04:F809` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8F0` | `75 F9` | `80` | `80:F975` | `80:DCBD` | Local ID $0C selects this word in table $F8D8. |
| `80:F976` | `CA F7 04` | encoded | `04:F7CA` | `80:F975` | Long entry of the selected controller. |
| `04:F7CF` | `DB F7` | `04` | `04:F7DB` | `04:F7CC` | Offset $00. Initialize. |
| `04:F7D1` | `34 F8` | `04` | `04:F834` | `04:F7CC` | Offset $02. Update. |
| `04:F7D3` | `9B F8` | `04` | `04:F89B` | `04:F7CC` | Offset $04. Two-phase cleanup. |
| `04:F7D5` | `18 F8` | `04` | `04:F818` | `04:F7CC` | Offset $06. Conditional response. |
| `04:F7D7` | `28 F8` | `04` | `04:F828` | `04:F7CC` | Offset $08. Reset to active. |
| `04:F7D9` | `30 F8` | `04` | `04:F830` | `04:F7CC` | Offset $0A. Delegate to shared state handling. |
| `04:F83D` | `41 F8` | `04` | `04:F841` | `04:F83A` | Substate zero inspects the emitter flags. |
| `04:F83F` | `66 F8` | `04` | `04:F866` | `04:F83A` | Substate two goes directly to contact handling. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Normal projectile visit. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Alternate active visit. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Alternate redraw. |
| `04:F800` | `67 B9 04` | encoded | `04:B967` | `04:F7FF` | Select sequence 2. |
| `04:F825` | `3F DB 02` | encoded | `02:DB3F` | `04:F824` | Response dispatch. |
| `04:F831` | `F6 DD 02` | encoded | `02:DDF6` | `04:F830` | Shared handling for main offset $0A. |
| `04:F864` | `66 F8` | `04` | `04:F866` | `04:F863` | Join the direct contact path. |
| `04:F869` | `31 CB 04` | encoded | `04:CB31` | `04:F868` | Player contact. |
| `04:F86D` | `74 CB 04` | encoded | `04:CB74` | `04:F86C` | Weapon scan. |
| `04:F893` | `36 D6 02` | encoded | `02:D636` | `04:F892` | Submit the projectile. |
| `04:F8A2` | `E5 D5 04` | encoded | `04:D5E5` | `04:F8A1` | Indexed request with zero input. |
| `04:F8A6` | `E0 D6 04` | encoded | `04:D6E0` | `04:F8A5` | Secondary effect request. |
| `04:F8AC` | `00 80 01` | encoded | `01:8000` | `04:F8AB` | Control command $23. |
| `04:F8DB` | `33 D9 02` | encoded | `02:D933` | `04:F8DA` | Retire the projectile. |
| `02:D9CE` | `59 D8 02` | encoded | `02:D859` | `02:D9CD` | Small-record allocator. |
| `07:9F29` | `DE D8 02` | encoded | `02:D8DE` | `07:9F28` | Allocate a projectile. |
| `07:9F3B` | `6B 9F` | `07` | `07:9F6B` | `07:9F3A` | Publish projectile ID $0C and backlink. |
| `04:F8BA` | `C0 D9 02` | encoded | `02:D9C0` | `04:F8B9` | Cleanup child request 1 of six. |
| `04:F8BE` | `C0 D9 02` | encoded | `02:D9C0` | `04:F8BD` | Cleanup child request 2 of six. |
| `04:F8C2` | `C0 D9 02` | encoded | `02:D9C0` | `04:F8C1` | Cleanup child request 3 of six. |
| `04:F8C7` | `C0 D9 02` | encoded | `02:D9C0` | `04:F8C6` | Cleanup child request 4 of six. |
| `04:F8CB` | `C0 D9 02` | encoded | `02:D9C0` | `04:F8CA` | Cleanup child request 5 of six. |
| `04:F8CF` | `C0 D9 02` | encoded | `02:D9C0` | `04:F8CE` | Cleanup child request 6 of six. |
| `80:FB3A` | `B6 9E 07` | encoded | `07:9EB6` | `80:FB39` | Carry Arm transport controller. |
| `07:9EBB` | `C7 9E` | `07` | `07:9EC7` | `07:9EB8` | Initial transport state. |
| `07:9ECC` | `D0 9E` | `07` | `07:9ED0` | `07:9EC9` | Parameter zero creates the linked records. |
| `07:9ECE` | `52 9F` | `07` | `07:9F52` | `07:9EC9` | Parameter two bypasses the allocation sequence. |
| `07:9ED1` | `5C E1 02` | encoded | `02:E15C` | `07:9ED0` | Common initialization. |
| `07:9EE7` | `67 B9 04` | encoded | `04:B967` | `07:9EE6` | Transport sequence selection. |
| `07:9EEB` | `A4 9F` | `07` | `07:9FA4` | `07:9EEA` | Choose the bay mask and approach. |
| `07:9EF7` | `A7 D8 02` | encoded | `02:D8A7` | `07:9EF6` | Main actor request. |
| `07:9F19` | `6B 9F` | `07` | `07:9F6B` | `07:9F18` | Initialize linked actor. |
| `07:9F1C` | `59 D8 02` | encoded | `02:D859` | `07:9F1B` | Auxiliary record request. |
| `07:9F26` | `6B 9F` | `07` | `07:9F6B` | `07:9F25` | Initialize auxiliary record. |
| `07:9F59` | `67 B9 04` | encoded | `04:B967` | `07:9F58` | Initialize companion sequence. |
| `07:9FC5` | `35 BE 04` | encoded | `04:BE35` | `07:9FC4` | Start-position variation. |
| `07:9FE1` | `23 D3 04` | encoded | `04:D323` | `07:9FE0` | Direction selector. |
| `80:FA43` | `39 FB` | `80` | `80:FB39` | `80:DD24` | Main actor $0A at $FA2F + 2*$0A. |
| `07:A150` | `5A A1` | `07` | `07:A15A` | `07:A144` | Companion initial phase. |
| `07:A13D` | `36 D6 02` | encoded | `02:D636` | `07:A13C` | Submit without phase dispatch. |
| `07:A15D` | `EF A1` | `07` | `07:A1EF` | `07:A15C` | Check companion contacts. |
| `07:A174` | `4A B9 04` | encoded | `04:B94A` | `07:A173` | Step companion sequence. |
| `07:A178` | `0C A2` | `07` | `07:A20C` | `07:A177` | Write through the transport to the projectile. |
| `07:A17B` | `36 D6 02` | encoded | `02:D636` | `07:A17A` | Submit the companion. |
| `04:CBAB` | `5C CC 04` | encoded | `04:CC5C` | `04:CBAA` | Contact overlap service. |
| `04:CBB1` | `DC CE` | `04` | `04:CEDC` | `04:CBB0` | Damage handler. |
| `07:9EBD` | `21 A0` | `07` | `07:A021` | `07:9EB8` | Active main offset 2. |
| `07:A028` | `13 A1` | `07` | `07:A113` | `07:A023` | Companion active offset 2. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCB9

Dispatch an active slot using a doubled byte ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A           ; Read the current direct-page ID.
80:DCBB   8   8   ASL A             ; Double it for a word index.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Index the $80:F8D8 program-bank table.
```

### 80:F975

Long-call bridge for local ID $0C.

```asm
; Source    M   X   Instruction       Interpretation
80:F975   8   8   JSL $04F7CA       ; Enter this controller with the slot as direct page.
80:F979   8   8   RTS               ; Return to the slot dispatcher.
```

### 80:DC59

Visit the eight projectile records in the normal pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Start at $1318.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30          ; Each selected record enters with byte A and indices.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68
80:DC65   8   8   JSR $DCA9         ; Snapshot its old position before dispatch.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A pass-mode change redirects the continuation.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance by $40 up to but excluding $1518.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Alternate pass uses a signed occupancy gate.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30          ; Force byte widths for this slot.
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96
80:DC87   8   8   BPL $80:DC8E      ; Positive occupied records take only the presentation check.
80:DC89   8   8   JSR $DCB3         ; Negative records go straight to the flag reset.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Redraw eligible records while the alternate pass is selected.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Skip redraw unless the previous status has bit 7 set.
80:DC92   8   8   JSL $02D636
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Changing mode rejoins the normal continuation.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80      ; Use the same stride and exclusive end.
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Preserve the old integer position and clear the submission flag.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save X at +$22.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save Y at +$24.
80:DCB3  16   8   SEP #$20          ; The alternate call can also enter here with byte A.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear bit 7 before selecting the controller.
```

### 04:F7CA

Select the main routine from a six-word table.

```asm
; Source    M   X   Instruction       Interpretation
04:F7CA   8   8   LDX $01           ; Use the state directly as an even byte displacement, with no bounds check.
04:F7CC   8   8   JMP ($F7CF,X)     ; The program bank for these table words is $04.
```

### 04:F7DB

Initialize attributes, contact state and the shared occupancy mask.

```asm
; Source    M   X   Instruction       Interpretation
04:F7DB   8   8   INC $01           ; Two increments select main offset 2.
04:F7DD   8   8   INC $01
04:F7DF   8   8   STZ $30           ; Clear the local countdown.
04:F7E1   8   8   LDA $7F822B
04:F7E5   8   8   STA $18           ; Save the first runtime value.
04:F7E7   8   8   LDA $7F832B
04:F7EB   8   8   ORA #$30          ; Set bits $30 on the second runtime value.
04:F7ED   8   8   STA $11
04:F7EF   8   8   STA $10
04:F7F1   8   8   STA $2F           ; Copy into +$11, +$10 and +$2F.
04:F7F3   8   8   LDA $28
04:F7F5   8   8   STA $37           ; Preserve the allocator class in +$37 before zeroing +$28.
04:F7F7   8   8   STZ $28
04:F7F9   8   8   LDA #$2C
04:F7FB   8   8   STA $16           ; Use group $2C.
04:F7FD   8   8   LDA #$02
04:F7FF   8   8   JSL $04B967       ; Start sequence 2.
04:F803   8   8   LDA #$53
04:F805   8   8   STA $20           ; Two consecutive byte writes build the word $D253.
04:F807   8   8   LDA #$D2
04:F809   8   8   STA $21
04:F80B   8   8   REP #$10
04:F80D   8  16   LDX $1A           ; Read a word pointer to the emitter record.
04:F80F   8  16   LDA $001F,X
04:F812   8  16   STA $1F           ; Latch the emitter mask locally.
04:F814   8  16   TSB $1F54         ; Set its bits in the shared byte and return with word indices.
04:F817   8  16   RTL
```

### 04:F818

Main offset 6 checks the response conditions.

```asm
; Source    M   X   Instruction       Interpretation
04:F818   8   8   LDA $02
04:F81A   8   8   BEQ $04:F828      ; A zero substate resumes the active state.
04:F81C   8   8   LDA $33
04:F81E   8   8   BMI $04:F824      ; Negative +$33 skips the decrement.
04:F820   8   8   DEC $30           ; Predecrement wraps zero to $FF. Nonzero results run the active handler without forcing +$01 to 2.
04:F822   8   8   BNE $04:F834
04:F824   8   8   JML $02DB3F       ; Negative +$33 or a zero post-decrement result delegates to the response service.
```

### 04:F828

Main offset 8 resets and immediately resumes.

```asm
; Source    M   X   Instruction       Interpretation
04:F828   8   8   LDA #$02
04:F82A   8   8   STA $01           ; Set the main offset to 2 and clear the countdown.
04:F82C   8   8   STZ $30
04:F82E   8   8   BRA $04:F834      ; Continue without waiting for another update.
```

### 04:F830

Main offset $0A.

```asm
; Source    M   X   Instruction       Interpretation
04:F830   8   8   JML $02DDF6       ; Tail-call the common service.
```

### 04:F834

Restore attributes before dispatching the active substate.

```asm
; Source    M   X   Instruction       Interpretation
04:F834   8   8   LDA $10
04:F836   8   8   STA $11           ; Any prior masking of the output byte is reset.
04:F838   8   8   LDX $02           ; Index directly by +$02.
04:F83A   8   8   JMP ($F83D,X)     ; Two words cover offsets 0 and 2.
```

### 04:F841

Read linked flags in priority order.

```asm
; Source    M   X   Instruction       Interpretation
04:F841   8   8   REP #$10
04:F843   8  16   LDX $1A           ; Word X selects the linked record without any local validity check.
04:F845   8  16   LDA $0035,X
04:F848   8  16   BIT #$20
04:F84A   8  16   BNE $04:F85F      ; Bit $20 takes priority over the upper bits.
04:F84C   8  16   BIT #$C0
04:F84E   8  16   BNE $04:F858      ; Either upper bit requests cleanup with a zero substate.
04:F850   8  16   BIT #$01
04:F852   8  16   BEQ $04:F863      ; If bit 0 is clear, continue to contacts with substate zero.
04:F854   8  16   INC $02           ; Bit 0 alone makes +$02 nonzero to skip the first cleanup phase.
04:F856   8  16   BRA $04:F85A
```

### 04:F858

Route linked termination to main offset 4.

```asm
; Source    M   X   Instruction       Interpretation
04:F858   8  16   STZ $02           ; Upper bits select the full cleanup path.
04:F85A   8  16   LDA #$04
04:F85C   8  16   STA $01           ; Both linked termination cases set main offset 4.
04:F85E   8  16   RTL
```

### 04:F85F

Continue to contacts.

```asm
; Source    M   X   Instruction       Interpretation
04:F85F   8  16   INC $02           ; Bit $20 latches substate 2, bypassing later linked checks.
04:F861   8  16   INC $02
04:F863   8  16   JMP $F866         ; The bit-zero-clear case joins here without changing substate.
```

### 04:F866

Run player contact before testing weapons.

```asm
; Source    M   X   Instruction       Interpretation
04:F866   8   8   SEP #$20          ; Direct substate 2 arrives with byte indices. The linked path can arrive with word indices. The next service normalizes them.
04:F868   8   8   JSL $04CB31       ; Player contact precedes the weapon scan.
```

### 04:F86C

Branch on the weapon scan return flags.

```asm
; Source    M   X   Instruction       Interpretation
04:F86C   8   8   JSL $04CB74       ; The service clears V on entry and examines eligible weapon records.
04:F870   8   8   BEQ $04:F892      ; Z set takes the direct presentation path.
04:F872   8   8   BVS $04:F87C      ; With Z clear, V or N selects termination handling.
04:F874   8   8   BMI $04:F87C
04:F876   8   8   LDA #$0E
04:F878   8   8   TRB $11           ; Otherwise clear attribute bits 1 through 3 before submission.
04:F87A   8   8   BRA $04:F892
```

### 04:F87C

Handle V or N with Z clear.

```asm
; Source    M   X   Instruction       Interpretation
04:F87C   8   8   LDA $01
04:F87E   8   8   BNE $04:F88E      ; The emitter update only runs if +$01 now reads zero.
04:F880   8   8   REP #$10
04:F882   8  16   LDX $1A           ; Reload the linked record as a word address.
04:F884   8  16   LDA #$08
04:F886   8  16   ORA $0035,X
04:F889   8  16   STA $0035,X       ; Set bit 3 of its +$35 flags.
04:F88C   8  16   SEP #$20
04:F88E   8  16   STZ $02           ; Clear the substate so the full cleanup phase will run.
04:F890   8  16   BRA $04:F896
```

### 04:F892

Submit the projectile.

```asm
; Source    M   X   Instruction       Interpretation
04:F892   8   8   JML $02D636       ; Tail to the common presentation service.
```

### 04:F896

Select full cleanup after a contact result.

```asm
; Source    M   X   Instruction       Interpretation
04:F896   8   8   LDA #$04
04:F898   8   8   STA $01           ; Write main offset 4 and leave the slot alive for now.
04:F89A   8   8   RTL
```

### 04:F89B

Main offset 4, first pass only.

```asm
; Source    M   X   Instruction       Interpretation
04:F89B   8   8   LDA $02
04:F89D   8   8   BNE $04:F8D5      ; A nonzero substate bypasses every request and goes to release.
04:F89F   8   8   LDA #$00
04:F8A1   8   8   JSL $04D5E5       ; Invoke the indexed service with A=0.
04:F8A5   8   8   JSL $04D6E0       ; This helper also issues command $23 internally.
04:F8A9   8   8   LDA #$23
04:F8AB   8   8   JSL $018000       ; Issue the explicit command $23.
04:F8AF   8   8   LDA $12
04:F8B1   8   8   STA $0000         ; Pass +$12 through low scratch and clear the next byte.
04:F8B4   8   8   STZ $0001
04:F8B7   8   8   LDA #$03          ; Start the request parameter at 3.
04:F8B9   8   8   JSL $02D9C0       ; Call the small-slot helper three times without testing carry.
04:F8BD   8   8   JSL $02D9C0
04:F8C1   8   8   JSL $02D9C0
04:F8C5   8   8   INC A             ; Increment the current return byte before making three more attempts.
04:F8C6   8   8   JSL $02D9C0
04:F8CA   8   8   JSL $02D9C0
04:F8CE   8   8   JSL $02D9C0
04:F8D2   8   8   INC $02           ; Set substate 1 for release on the following dispatch.
04:F8D4   8   8   RTL
```

### 04:F8D5

Release the latched occupancy bits and the projectile.

```asm
; Source    M   X   Instruction       Interpretation
04:F8D5   8   8   LDA $1F
04:F8D7   8   8   TRB $1F54         ; Clear precisely the bits copied during initialization.
04:F8DA   8   8   JML $02D933       ; Clear four record words via a shared long tail.
```

### 02:D8DE

Find an empty projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; The allocator normalizes both classes to words.
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; Test the full occupancy and state word.
02:D8E6  16  16   BEQ $02:D8F8
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance by one $40-byte slot.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; A full pool returns A=1 and Z clear.
02:D8F7   8  16   RTL
```

### 02:D8F8

Report projectile success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Preload class 3 at +$28 of the chosen projectile.
02:D8FF   8  16   SEP #$22          ; Set Z, leaving byte A and word indices.
02:D901   8  16   RTL
```

### 02:D933

Clear the projectile record header.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Zero the words at +$00, +$02, +$0E and +$2C. The scratch link is not erased here.
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E
02:D93B  16   8   STZ $2C
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:D9C0

Preserve the cleanup caller widths and request a small record.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C0   8   8   PHP
02:D9C1   8   8   SEP #$20
02:D9C3   8   8   REP #$10
02:D9C5   8  16   STA $0002         ; Save the requested variant at low RAM $0002.
02:D9C8   8  16   LDA #$2B
02:D9CA   8  16   STA $0003         ; Use ID $2B in the separate small-record pool.
02:D9CD   8  16   JSL $02D859       ; Try to reserve a $20-byte record.
```

### 02:D9D1

Copy parent presentation and position into a cleanup child.

```asm
; Source    M   X   Instruction       Interpretation
02:D9D1   8  16   BNE $02:DA18      ; Allocation failure bypasses all child writes.
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X       ; Set occupancy to one.
02:D9D8   8  16   LDA $16
02:D9DA   8  16   STA $0016,X       ; Copy +$16 and +$18.
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X
02:D9E2   8  16   LDA $0000
02:D9E5   8  16   STA $0012,X       ; Inherit the staged +$12 value.
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X       ; Store small-pool ID $2B.
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X       ; Variant is the saved request byte.
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0
02:D9F9   8  16   EOR $11           ; The staged high flag mask is zero here, so the attribute is inherited.
02:D9FB   8  16   STA $0011,X
02:D9FE   8  16   REP #$20
02:DA00  16  16   STZ $000C
02:DA03  16  16   LDA $05
02:DA05  16  16   STA $0005,X       ; Copy both integer coordinates.
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002         ; Success reloads the original variant into A.
02:DA12   8  16   STX $0002         ; Replace the scratch variant with the chosen record address.
02:DA15   8  16   PLP               ; Restore caller widths.
```

### 02:DA16

Signal successful child creation.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Clear carry. The projectile ignores it.
02:DA17   8   8   RTL
```

### 02:DA18

Restore status after a failed child request.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; No reload of the variant on failure. A still holds 1.
```

### 02:DA19

Signal failure to the caller.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; Carry set does not suppress the remaining attempts.
02:DA1A   8   8   RTL
```

### 02:D859

Search forty small slots independently of the projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; Start at $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; An empty header jumps to the success return.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Stride $20, with $1D18 excluded.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; A full pool returns A=1 and Z clear.
02:D872   8  16   RTL
```

### 02:D8C1

Return an empty small record in X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and restore byte A, leaving word indices.
02:D8C3   8  16   RTL
```

### 07:9F28

Emitter requests a projectile and saves the forward link.

```asm
; Source    M   X   Instruction       Interpretation
07:9F28   8  16   JSL $02D8DE       ; The third allocation uses the projectile pool.
07:9F2C   8  16   BNE $07:9F4B      ; Failure joins the emitter termination path.
07:9F2E   8  16   LDA $27
07:9F30   8  16   STA $0027,X       ; Copy the emitter contact bytes into +$27 and +$26.
07:9F33   8  16   LDA $26
07:9F35   8  16   STA $0026,X
07:9F38   8  16   LDA #$0C          ; Supply the projectile ID $0C to the shared child writer.
07:9F3A   8  16   JSR $9F6B
07:9F3D   8  16   REP #$20
07:9F3F  16  16   TXA
07:9F40  16  16   STA $38           ; Save the selected word address in emitter +$38.
07:9F42  16  16   SEP #$20
07:9F44   8  16   LDA $0B
07:9F46   8  16   STA $02           ; Copy emitter parameter to its substate and clear its next byte.
07:9F48   8  16   STZ $03
07:9F4A   8  16   RTL
```

### 07:9F4B

Stop initialization on allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
07:9F4B   8  16   LDA #$04
07:9F4D   8  16   STA $01           ; Set main offset 4.
07:9F4F   8  16   INC $02           ; Increment the emitter substate and return.
07:9F51   8  16   RTL
```

### 07:9F6B

Publish a linked child using the chosen slot and caller-supplied ID.

```asm
; Source    M   X   Instruction       Interpretation
07:9F6B   8  16   PHP               ; Preserve the caller status. The projectile request uses byte A and word indices.
07:9F6C   8  16   SEP #$20
07:9F6E   8  16   REP #$10
07:9F70   8  16   STA $000A,X       ; Write the ID to +$0A.
07:9F73   8  16   LDA $0B
07:9F75   8  16   CLC
07:9F76   8  16   ADC #$02
07:9F78   8  16   STA $000B,X       ; The child parameter is the emitter parameter plus two.
07:9F7B   8  16   INC $0000,X       ; Mark occupancy.
07:9F7E   8  16   LDA $11
07:9F80   8  16   STA $0011,X       ; Copy presentation bytes from the emitter.
07:9F83   8  16   LDA $18
07:9F85   8  16   STA $0018,X
07:9F88   8  16   LDA $16
07:9F8A   8  16   STA $0016,X
07:9F8D   8  16   LDA $12
07:9F8F   8  16   STA $0012,X
07:9F92   8  16   REP #$20
07:9F94  16  16   LDA $05
07:9F96  16  16   STA $0005,X       ; Copy X and Y as integer words.
07:9F99  16  16   LDA $08
07:9F9B  16  16   STA $0008,X
07:9F9E  16  16   TDC               ; Read the emitter direct page register.
07:9F9F  16  16   STA $001A,X       ; Store the backlink at projectile +$1A.
07:9FA2  16  16   PLP               ; Restore caller widths.
```

### 07:9FA3

Return to the allocating controller.

```asm
; Source    M   X   Instruction       Interpretation
07:9FA3   8  16   RTS               ; The same writer also serves the earlier allocations.
```

### 80:FB39

Long bridge to the transport.

```asm
; Source    M   X   Instruction       Interpretation
80:FB39   8   8   JSL $079EB6       ; Enter the transport controller at $07:9EB6.
80:FB3D   8   8   RTS
```

### 07:9EB6

Transport main dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9EB6   8   8   LDX $01
07:9EB8   8   8   JMP ($9EBB,X)     ; The initial main offset is zero.
```

### 07:9EC7

Transport initialization by parameter.

```asm
; Source    M   X   Instruction       Interpretation
07:9EC7   8   8   LDX $0B
07:9EC9   8   8   JMP ($9ECC,X)     ; Parameter zero is the allocating transport.
```

### 07:9ED0

Prepare the transport and request a linked actor first.

```asm
; Source    M   X   Instruction       Interpretation
07:9ED0   8   8   JSL $02E15C
07:9ED4   8   8   LDA #$30
07:9ED6   8   8   TSB $11           ; Force bits $30.
07:9ED8   8   8   LDA $11
07:9EDA   8   8   STA $10
07:9EDC   8   8   STA $2F
07:9EDE   8   8   LDA #$04
07:9EE0   8   8   STA $12
07:9EE2   8   8   STZ $35           ; Clear the flags later tested by the payload.
07:9EE4   8   8   LDA #$01
07:9EE6   8   8   JSL $04B967
07:9EEA   8   8   JSR $9FA4         ; Choose the occupancy mask and starting position before any pool request.
07:9EED   8   8   REP #$20
07:9EEF  16   8   LDA #$BD0B
07:9EF2  16   8   STA $20           ; Store the transport contact record offset.
07:9EF4  16   8   SEP #$20
07:9EF6   8   8   JSL $02D8A7       ; Reserve a main actor.
```

### 07:9EFA

Initialize the linked actor and request an auxiliary small slot.

```asm
; Source    M   X   Instruction       Interpretation
07:9EFA   8  16   REP #$30          ; Widen both classes without changing Z.
07:9EFC  16  16   BNE $07:9F4B      ; If this first request fails, the target is reached with word A. See the width caveat.
07:9EFE  16  16   TXA
07:9EFF  16  16   STA $36           ; Remember the linked actor at +$36.
07:9F01  16  16   LDA $28
07:9F03  16  16   AND #$00FF
07:9F06  16  16   STA $0028,X       ; Pass the class and adjacent contact bytes to the actor.
07:9F09  16  16   LDA $27
07:9F0B  16  16   STA $0027,X
07:9F0E  16  16   LDA $26
07:9F10  16  16   STA $0026,X
07:9F13  16  16   LDA $0A
07:9F15  16  16   AND #$00FF
07:9F18  16  16   JSR $9F6B         ; Call the shared writer with the transport ID. PHP and PLP preserve word A here.
07:9F1B  16  16   JSL $02D859       ; Try the small-record pool next.
```

### 07:9F1F

Publish the auxiliary before requesting a projectile.

```asm
; Source    M   X   Instruction       Interpretation
07:9F1F   8  16   BNE $07:9F4B      ; Failure returns with byte A and uses the byte-width cleanup path.
07:9F21   8  16   SEP #$20
07:9F23   8  16   LDA #$04          ; Supply small-record ID 4.
07:9F25   8  16   JSR $9F6B         ; Publish the linked auxiliary.
```

### 07:9F52

Parameter two is the companion initialization path.

```asm
; Source    M   X   Instruction       Interpretation
07:9F52   8   8   LDA #$00
07:9F54   8   8   STA $28           ; Set the class to zero.
07:9F56   8   8   LDA #$08
07:9F58   8   8   JSL $04B967       ; Select sequence 8.
07:9F5C   8   8   SEP #$20
07:9F5E   8   8   LDA #$02
07:9F60   8   8   STA $01           ; Save main state 2.
07:9F62   8   8   STA $2F
07:9F64   8   8   LDA $0B
07:9F66   8   8   STA $02           ; Use the parameter as the initial substate.
07:9F68   8   8   STZ $03
07:9F6A   8   8   RTL
```

### 07:9FA4

Choose the mask and derive the initial position before allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:9FA4   8   8   LDA #$01
07:9FA6   8   8   BIT $1F54         ; Test only bit zero of the shared occupancy byte.
07:9FA9   8   8   BEQ $07:9FAD
07:9FAB   8   8   LDA #$02
07:9FAD   8   8   STA $1F           ; Select 1 if bit zero was clear, otherwise 2. This code does not reserve it yet.
07:9FAF   8   8   AND #$02
07:9FB1   8   8   TAX
07:9FB2   8   8   REP #$20
07:9FB4  16   8   LDA $BD17,X       ; The masked index is 0 or 2 into a table of words.
07:9FB7  16   8   STA $3A
07:9FB9  16   8   STA $0004
07:9FBC  16   8   LDA #$0546
07:9FBF  16   8   STA $3C           ; Set destination Y to $0546.
07:9FC1  16   8   STA $0006
07:9FC4  16   8   JSL $04BE35       ; Consume the random value before the producer can fail.
07:9FC8  16   8   AND #$00FF
07:9FCB  16   8   CLC
07:9FCC  16   8   ADC $1E5D
07:9FCF  16   8   STA $05           ; Store camera X plus a random byte.
07:9FD1  16   8   STA $0000
07:9FD4  16   8   LDA $1E60
07:9FD7  16   8   CLC
07:9FD8  16   8   ADC #$FFA0
07:9FDB  16   8   STA $08
07:9FDD  16   8   STA $0002         ; Store camera Y minus $60.
07:9FE0  16   8   JSL $04D323       ; Select an approach direction.
07:9FE4  16   8   ASL A
07:9FE5  16   8   ASL A
07:9FE6  16   8   TAX
07:9FE7  16   8   LDA $06E18E,X     ; Use the direction times four as a velocity pair index.
07:9FEB  16   8   STA $1A
07:9FED  16   8   LDA $06E190,X
07:9FF1  16   8   STA $1C
07:9FF3  16   8   LDA #$0510
07:9FF6  16   8   STA $3E           ; Keep an intermediate Y target of $0510.
07:9FF8  16   8   SEP #$20
07:9FFA   8   8   RTS
```

### 02:D8A7

Main actor pool used before the payload.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8   8   REP #$30
02:D8A9  16  16   LDX #$0D18        ; Scan headers at stride $40 from $0D18 up to but excluding $10D8.
02:D8AC  16  16   LDA $0000,X
02:D8AF  16  16   BEQ $02:D8C1      ; Success uses the same Z-set exit as the small pool.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Full actor pool returns byte A=1, Z clear.
02:D8C0   8  16   RTL
```

### 80:DD20

Identify the emitting transport in the main actor table.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; Double the main actor ID for the word table.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Main actor $0A selects the transport independently of projectile ID $0C.
```

### 02:E15C

Initialize the transport from the shared five-byte record.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF
02:E165  16  16   DEC A             ; The row index is (ID - 1) times five.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Set active main offset 2.
02:E17F   8  16   LDA $E290,X       ; For ID $0A, X=$002D selects $06:E2BD under DBR $06.
02:E182   8  16   STA $26
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Store $12 in +$27, later copied to the projectile.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Class $02 belongs to the transport.
02:E18E   8  16   LDA $E28E,X       ; The first two row bytes select group and runtime lookup.
02:E191   8  16   STA $16
02:E193   8  16   LDA $E28F,X
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30          ; Return in byte mode.
02:E1AB   8   8   RTL
```

### 07:A106

The transport can request the short release.

```asm
; Source    M   X   Instruction       Interpretation
07:A106   8   8   LDA #$01
07:A108   8   8   TSB $35           ; Set bit zero in the transport flags.
07:A10A   8   8   LDA #$04
07:A10C   8   8   STA $01           ; Begin transport termination.
07:A10E   8   8   LDA #$01
07:A110   8   8   STA $02
07:A112   8   8   RTL
```

### 07:A113

Companion follows the transport and inspects its state.

```asm
; Source    M   X   Instruction       Interpretation
07:A113   8   8   REP #$30
07:A115  16  16   LDA #$BD0F
07:A118  16  16   STA $20
07:A11A  16  16   LDX $1A           ; Read the companion backlink.
07:A11C  16  16   LDA $0005,X
07:A11F  16  16   STA $05           ; Copy transport X.
07:A121  16  16   LDA $0008,X
07:A124  16  16   CLC
07:A125  16  16   ADC #$0018        ; Companion integer Y is transport Y plus 24.
07:A128  16  16   STA $08
07:A12A  16  16   SEP #$20
07:A12C   8  16   LDA $0011,X
07:A12F   8  16   STA $11
07:A131   8  16   LDA $0001,X
07:A134   8  16   CMP #$04
07:A136   8  16   BEQ $07:A147      ; Transport main offset 4 ends the companion.
07:A138   8  16   CMP #$02
07:A13A   8  16   BEQ $07:A140      ; Active transport selects the companion phase table.
07:A13C   8  16   JML $02D636
```

### 07:A140

Companion phase selection.

```asm
; Source    M   X   Instruction       Interpretation
07:A140   8  16   SEP #$10
07:A142   8   8   LDX $03           ; Use the phase as a byte displacement.
07:A144   8   8   JMP ($A150,X)
```

### 07:A147

Terminate the companion.

```asm
; Source    M   X   Instruction       Interpretation
07:A147   8  16   LDA #$04
07:A149   8  16   STA $01           ; Enter cleanup offset 4 with a nonzero substate.
07:A14B   8  16   LDA #$01
07:A14D   8  16   STA $02
07:A14F   8  16   RTL
```

### 07:A15A

Pass a release request to the transport before attaching.

```asm
; Source    M   X   Instruction       Interpretation
07:A15A   8   8   REP #$10
07:A15C   8  16   JSR $A1EF
07:A15F   8  16   BCS $07:A17E      ; Carry from the companion contact check selects the abort path.
07:A161   8  16   LDX $1A
07:A163   8  16   LDA $0035,X
07:A166   8  16   BIT #$10          ; Test transport bit $10.
07:A168   8  16   BEQ $07:A177
07:A16A   8  16   ORA #$20
07:A16C   8  16   STA $0035,X       ; Set bit $20 before entering the positioning helper.
07:A16F   8  16   INC $03
07:A171   8  16   INC $03
07:A173   8  16   JSL $04B94A
07:A177   8  16   JSR $A20C         ; The helper sees the updated flags immediately.
```

### 07:A17A

Submit the companion.

```asm
; Source    M   X   Instruction       Interpretation
07:A17A   8   8   JML $02D636       ; The positioning helper restored byte widths.
```

### 07:A17E

Abort from the companion contact check.

```asm
; Source    M   X   Instruction       Interpretation
07:A17E   8  16   REP #$10
07:A180   8  16   LDX $1A
07:A182   8  16   LDA $0035,X
07:A185   8  16   ORA #$40
07:A187   8  16   STA $0035,X       ; Set transport bit $40 to request full payload cleanup.
07:A18A   8  16   LDA #$06
07:A18C   8  16   STA $03           ; Select companion phase 6.
```

### 07:A20C

Position the payload through both links.

```asm
; Source    M   X   Instruction       Interpretation
07:A20C   8  16   REP #$10
07:A20E   8  16   LDX $1A           ; Resolve the companion backlink first.
07:A210   8  16   LDA $0035,X
07:A213   8  16   BIT #$28          ; Either bit 3 or bit 5 suppresses both coordinate writes.
07:A215   8  16   BNE $07:A22A
07:A217   8  16   LDY $0038,X       ; Fetch the projectile address from the transport.
07:A21A   8  16   REP #$20
07:A21C  16  16   LDA $05
07:A21E  16  16   STA $0005,Y       ; Overwrite integer X only.
07:A221  16  16   LDA $08
07:A223  16  16   CLC
07:A224  16  16   ADC #$002A        ; The added $2A is relative to the companion. This path can therefore give transport Y + 24 + 42.
07:A227  16  16   STA $0008,Y
07:A22A  16  16   SEP #$30          ; Return in byte mode.
07:A22C   8   8   RTS
```

### 04:CB74

Filter the weapon scan before testing overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Clear V and widen indices.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Keep seven low health bits only. Zero immediately returns no hit.
04:CB7C   8  16   BEQ $04:CBBF
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; A running timer also suppresses the scan.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; Require a nonzero submission flag.
04:CB86   8  16   LDX #$10D8        ; Scan player weapon records at $10D8.
04:CB89   8  16   SEP #$20
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip a busy weapon.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3      ; Weapon $12 skips this slot on a nonzero +$2F.
04:CBA0   8  16   BRA $04:CBAA
```

### 04:CBA2

Filter two more IDs and test the candidate.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C
04:CBA4   8  16   BEQ $04:CBBF      ; Weapon IDs $0C and $15 terminate the scan with zero.
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF
04:CBAA   8  16   JSL $04CC5C       ; Test for overlap.
04:CBAE   8  16   BCC $04:CBB3
04:CBB0   8  16   JMP $CEDC         ; Hand off a match to the shared damage handler.
```

### 04:CBB3

Advance the candidate or return zero.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Nine $40-byte records precede the projectile pool.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318
04:CBBD  16  16   BCC $04:CB89
04:CBBF  16  16   SEP #$30          ; Return byte widths and A zero on a miss.
04:CBC1   8   8   LDA #$00
04:CBC3   8   8   RTL
```

### 07:A021

Transport and companion active dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:A021   8   8   LDX $02
07:A023   8   8   JMP ($A026,X)     ; Use +$02 directly to select transport or companion logic.
```

### 07:A064

Transport abort signal.

```asm
; Source    M   X   Instruction       Interpretation
07:A064   8   8   LDA #$80
07:A066   8   8   STA $35           ; Set $80, a full cleanup request for a still-linked payload.
07:A068   8   8   LDA #$04
07:A06A   8   8   STA $01
07:A06C   8   8   STZ $02
07:A06E   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X3-CarryArm.md`
- `docs/parity/native-code/x3/x3-actor-caterkiller.md`
- `docs/parity/native-code/x3/x3-actor-atareeter.md`
- `docs/native-projectile-sound-inspection.json`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArmPayload.cs`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArmArena.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharp.Tests/X3CarryArmReviewTests.cs`

## Open questions

- The $07:9F4B listing applies to failed auxiliary or projectile requests with byte A. On the earlier main-actor failure, $07:9EFA widens A before branching to those bytes. They decode differently there. Reachability of that width conflict was not tested.
- The listing follows the producer, linked positioning, payload controller, weapon filtering and small-slot allocation. Shared contact responses, special damage cases and effects beyond the calls are not fully traced. The direct scan occurs on both active substates, so actual damage before release needs runtime evidence.
- DBR $06 for actor and contact data follows the documented X3 convention. No runtime or C# tests were run.
