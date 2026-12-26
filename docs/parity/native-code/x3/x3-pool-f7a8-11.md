# X3 — Charged Parasitic Bomb target selection, reticles and child links

Static X3 USA, SHA1 B226F7EC59283B05C1E276E2F433893F45027CAC. Weapon $11 is the charged Parasitic Bomb cursor and its bee, corroborated by $06:B398 and the player request. This pool has no direct stage family. At ordinary screen distances $01:B0DF and $01:B0E7 branch past replacement on smaller deltas, leaving Y zero. The first eligible unreserved slot wins. XSharp's Improves accepts improvement on either axis. Another difference appears on pool exhaustion. $01:AE2C advances to waiting and invokes the debit service even when $01:B004 skipped both link stores. SpawnBomb checks capacity before charging, and UpdateCursor enters Waiting only with a child. These distinctions matter for headless comparisons with competing targets and a full weapon pool.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $09D8 | +$35 | 1 | Count at $0A0D. Each allocated cursor increments it here, children at initialization. Retirement decrements it. | `04:B793`, `01:AD07`, `01:AF38` |
| Player direct page $09D8 | +$7D | 1 | Second count at $0A55. Same creation and retirement pair. | `04:B797`, `01:AD0A`, `01:AF3B` |
| Player direct page $09D8 | +$89 | 1 | Third count at $0A61. A nonzero value gates new cursor batches. | `04:B773`, `04:B795`, `01:AD0D`, `01:AF3E` |
| Player direct page $09D8 | +$33 | 1 | Weapon and energy index at $0A0B. Creation checks for 4. The debit reads it again later. | `04:B75A`, `01:AF5D`, `04:A566` |
| Weapon direct page | +$00 | 1 | Occupancy. Bit 7 also allows dispatch on the restricted pass. | `04:B799`, `01:B006`, `80:DBCD`, `02:D935` |
| Weapon direct page | +$01 | 1 | Even primary offset. States 6 and 8 share a target. | `01:AC82`, `01:AC95`, `01:AD62`, `01:AF35` |
| Weapon direct page | +$02 | 1 | Active state offset. Cursor uses 0 through $0A, child uses $0C and $0E. Primary 4 reuses it as a flag. | `01:AD46`, `01:AD12`, `01:AE58`, `01:AE9E`, `01:AF19` |
| Weapon direct page | +$04 | 3 | Fraction followed by little-endian integer X. Cursor positioning copies just the integer word. | `01:AFBB`, `01:ADE4`, `02:D791`, `02:D7A2` |
| Weapon direct page | +$07 | 3 | Same format for Y. Integration subtracts vertical velocity. | `01:AFC4`, `01:ADE9`, `02:D7A7`, `02:D7BE` |
| Weapon direct page | +$0A | 1 | Weapon selector $11, also the response column added to the receiver row offset. | `04:B79E`, `80:DBFF`, `01:B00B`, `01:B02D` |
| Weapon direct page | +$0B | 1 | Ordinal in low nibble, assigned mask latch in bit 6 and child flag in bit 7. | `04:B7A2`, `01:ACE8`, `01:ACBA`, `01:B012` |
| Weapon direct page | +$0C | 2 | Live slot address. Cursor stores enemy and child stores cursor. | `01:B105`, `01:B01D`, `01:ADA7`, `01:AEC8` |
| Weapon direct page | +$0E | 1 | Pre-dispatch bit 7 clear leaves low flags for cursor and child tests. | `80:DBFD`, `01:AE89`, `01:AF00` |
| Weapon direct page | +$11 | 1 | Player-derived attributes. Bit 6 controls launch sign and later follows velocity sign. | `01:ACAA`, `01:8CA7`, `01:AEEE`, `01:AEF2` |
| Weapon direct page | +$1A | 4 | Two signed 8.8 velocity words X then Y, set from the doubled direction table. | `01:AD37`, `01:AD39`, `01:AFF3`, `01:AFFA` |
| Weapon direct page | +$1E | 2 | Signed Y and X adjustment bytes. Also reused in primary 4. | `01:AD2A`, `01:AD2C`, `02:D7C6`, `02:D7DC`, `01:AF27` |
| Weapon direct page | +$20 | 2 | DB $06 box offset. $BA5A cursor has offsets 0,0 and half extents 8,8. $BA5E child has offsets 1,-2 and extents 8,9. | `01:ACFC`, `01:AD00`, `01:AD3E` |
| Weapon direct page | +$30 | 1 | Incremented at initialization. Nonzero suppresses the child timer. Cursor overlap clears it. | `01:ACA1`, `01:AEB7`, `01:AEDC` |
| Weapon direct page | +$37 | 1 | Shared countdown. Uses 4 for turn, 16 for lock, 10 or 30 for recovery, 10 for launch and 120 for child lifetime after arming. | `01:AD7B`, `01:ADEF`, `01:AE56`, `01:AE8F`, `01:AD22`, `01:AEA4` |
| Weapon direct page | +$38 | 1 | Cursor mask contains the ownership bit and its high-nibble copy. Child initializes zero. | `01:ACC9`, `01:ACCF`, `01:AD14`, `01:AD67`, `01:AF41` |
| Weapon direct page | +$39 | 2 | Child link stored only on successful allocation. State 8 dereferences it without a fresh success check. | `01:B020`, `01:AE47` |
| Weapon direct page | +$3C | 2 | Candidate list length in bytes, advanced by two. | `01:B02B`, `01:B08A`, `01:B08C`, `01:B0FC` |
| Weapon direct page | +$3E | 1 | Cancellation count reset on initialization. Some calls defer acting on it until recovery. | `01:AC9F`, `01:AF7F`, `01:AE68` |
| Low RAM | $1F64 | 1 | Low nibble tracks the cursor ownership bits. High nibble rotates the active search bit. | `01:A347`, `01:ACE1`, `01:AD9A`, `01:ADA2`, `01:AF43` |
| Long WRAM | $7F:B800 | 8 | Four little-endian reservation words. Each cursor reset clears its own ordinal. Every candidate compares all four. | `01:ACF2`, `01:ACF6`, `01:B042`, `01:B110` |
| Long WRAM | $7F:B808 | 30 | Maximum footprint of fifteen candidate addresses at stride two, reused for each search. | `01:B086`, `01:B0B6`, `01:B101` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7CA` | `49 F8` | `80` | `80:F849` | `80:DC03` | Bank-$80 word at $F7A8 + 2*$11. |
| `80:F84A` | `82 AC 01` | encoded | `01:AC82` | `80:F849` | Full 24-bit weapon target. |
| `01:AC87` | `93 AC` | `01` | `01:AC93` | `01:AC84` | Initialization at byte offset $00. |
| `01:AC89` | `46 AD` | `01` | `01:AD46` | `01:AC84` | Active at byte offset $02. |
| `01:AC8B` | `0D AF` | `01` | `01:AF0D` | `01:AC84` | Recoil at byte offset $04. |
| `01:AC8D` | `2F AF` | `01` | `01:AF2F` | `01:AC84` | Shared removal request at byte offset $06. |
| `01:AC8F` | `2F AF` | `01` | `01:AF2F` | `01:AC84` | Shared removal request at byte offset $08. |
| `01:AC91` | `38 AF` | `01` | `01:AF38` | `01:AC84` | Retirement at byte offset $0A. |
| `01:AD4B` | `5B AD` | `01` | `01:AD5B` | `01:AD48` | Idle at byte offset $00. |
| `01:AD4D` | `8B AD` | `01` | `01:AD8B` | `01:AD48` | Approach at byte offset $02. |
| `01:AD4F` | `FE AD` | `01` | `01:ADFE` | `01:AD48` | Attach at byte offset $04. |
| `01:AD51` | `1C AE` | `01` | `01:AE1C` | `01:AD48` | Fire at byte offset $06. |
| `01:AD53` | `42 AE` | `01` | `01:AE42` | `01:AD48` | Watch child at byte offset $08. |
| `01:AD55` | `68 AE` | `01` | `01:AE68` | `01:AD48` | Recovery at byte offset $0A. |
| `01:AD57` | `9A AE` | `01` | `01:AE9A` | `01:AD48` | Child launch delay at byte offset $0C. |
| `01:AD59` | `B5 AE` | `01` | `01:AEB5` | `01:AD48` | Child pursuit at byte offset $0E. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Normal short call. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Restricted entry bypasses the snapshot. |
| `01:ACC7` | `31 A3` | `01` | `01:A331` | `01:ACC6` | First free bit. |
| `01:AD03` | `AB AF` | `01` | `01:AFAB` | `01:AD02` | Cursor corner. |
| `01:AD1D` | `99 8B 01` | encoded | `01:8B99` | `01:AD1C` | Child origin. |
| `01:AD34` | `A4 8C 01` | encoded | `01:8CA4` | `01:AD33` | Apply facing to the X velocity word. |
| `01:AD71` | `25 B0` | `01` | `01:B025` | `01:AD70` | Select a receiver. |
| `01:AD7E` | `C9 AF` | `01` | `01:AFC9` | `01:AD7D` | Choose initial motion. |
| `01:AD81` | `AB AF` | `01` | `01:AFAB` | `01:AD80` | Corner refresh. |
| `01:AE0A` | `A5 D2 04` | encoded | `04:D2A5` | `01:AE09` | Lock readiness. |
| `01:AE31` | `FE AF` | `01` | `01:AFFE` | `01:AE30` | Request a weapon slot for the child. |
| `01:AE36` | `56 A5 04` | encoded | `04:A556` | `01:AE35` | Energy service after the request. |
| `01:AE14` | `85 AF` | `01` | `01:AF85` | `01:AE13` | Follow the selected receiver. |
| `01:AE6D` | `5D AF` | `01` | `01:AF5D` | `01:AE6C` | Check for cancellation during recovery. |
| `01:AED7` | `5C CC 04` | encoded | `04:CC5C` | `01:AED6` | Test child against its parent. |
| `01:AF47` | `33 D9 02` | encoded | `02:D933` | `01:AF46` | Clear active and state words. |
| `01:B001` | `C4 D8 02` | encoded | `02:D8C4` | `01:B000` | Same allocator for bees and cursors. |
| `01:AFE5` | `23 D3 04` | encoded | `04:D323` | `01:AFE4` | Direction index. |
| `01:AEAC` | `C2 D7 02` | encoded | `02:D7C2` | `01:AEAB` | Launch velocity adjustment and integration. |
| `01:AEF5` | `8E D7 02` | encoded | `02:D78E` | `01:AEF4` | Pursuit integration. |
| `01:AD27` | `A4 8C 01` | encoded | `01:8CA4` | `01:AD26` | Direction-adjusted acceleration byte. |
| `04:804F` | `53 B7` | `04` | `04:B753` | `04:804E` | Direct player update call. |
| `04:B778` | `63 B1 01` | encoded | `01:B163` | `04:B777` | Existing count check. |
| `04:B78E` | `C4 D8 02` | encoded | `02:D8C4` | `04:B78D` | Request up to four ordinary weapon slots. |
| `01:B164` | `17 B1` | `01` | `01:B117` | `01:B163` | Existing count action predicate. |
| `01:B149` | `50 B1` | `01` | `01:B150` | `01:B148` | Reset player-side state. |
| `04:A557` | `5A A5` | `04` | `04:A55A` | `04:A556` | Local debit routine. |
| `04:B7C3` | `D6 B6` | `04` | `04:B6D6` | `04:B7C2` | Tail after charge reset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F849

Selector $11 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F849   8   8   JSL $01AC82       ; The controller or its long tail must RTL to $80:F84D.
80:F84D   8   8   RTS               ; Resume the slot loop by RTS after the indirect JMP.
```

### 01:AC82

Primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:AC82   8   8   LDX $01           ; Use the raw even state as a byte offset.
01:AC84   8   8   JMP ($AC87,X)     ; Two entries alias the same destruction handler.
```

### 01:AD46

Active dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:AD46   8   8   LDX $02
01:AD48   8   8   JMP ($AD4B,X)     ; Eight words indexed by +$02 without a scaling step.
```

### 80:DB9F

Normal player-weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; Nine 64-byte records, $10D8 through $12D8.
80:DBA4  16   8   TCD
80:DBA5  16   8   SEP #$30
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE
80:DBAB   8   8   JSR $DBEF         ; Dispatch each nonempty slot.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; $1F25 can redirect the next step to the restricted pass.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040
80:DBB9  16   8   CMP #$1318
80:DBBC  16   8   BCC $80:DBA4
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Restricted player-weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC
80:DBCD   8   8   BPL $80:DBD4      ; Only bit 7 set on a live record reaches the controller.
80:DBCF   8   8   JSR $DBF9         ; Enter before the width reset and after the position snapshot.
80:DBD2   8   8   BRA $80:DBDC
```

### 80:DBD4

Restricted refresh and stride.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Positive records with +$0E bit 7 clear skip the refresh.
80:DBD8   8   8   JSL $02D636
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Return to the normal advance when $1F25 clears.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 80:DBEF

Normal snapshot and common dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Copy previous X and Y words into +$22 and +$24.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24
80:DBF9  16   8   SEP #$20
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear only bit 7 of +$0E.
80:DBFF   8   8   LDA $0A
80:DC01   8   8   ASL A
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Use twice the ID as a byte offset in bank $80.
```

### 01:AC93

Common initialization and cursor reservation.

```asm
; Source    M   X   Instruction       Interpretation
01:AC93   8   8   LDA #$02
01:AC95   8   8   STA $01           ; Select the active table next.
01:AC97   8   8   LDA #$FF
01:AC99   8   8   STA $10
01:AC9B   8   8   STZ $18
01:AC9D   8   8   STZ $12
01:AC9F   8   8   STZ $3E
01:ACA1   8   8   INC $30           ; Increment +$30 rather than assigning a literal.
01:ACA3   8   8   LDA $09E9
01:ACA6   8   8   AND #$70
01:ACA8   8   8   ORA #$06
01:ACAA   8   8   STA $11           ; Retain player bits 4..6 and force bits 1..2.
01:ACAC   8   8   LDA #$06
01:ACAE   8   8   STA $16
01:ACB0   8   8   LDA #$DC
01:ACB2   8   8   STA $31
01:ACB4   8   8   LDA #$DF
01:ACB6   8   8   STA $32
01:ACB8   8   8   BIT $0B
01:ACBA   8   8   BMI $01:AD07      ; Bit 7 selects the child path.
01:ACBC   8   8   LDA #$08
01:ACBE   8   8   JSL $04B967
01:ACC2   8   8   BIT $0B
01:ACC4   8   8   BVS $01:ACD1      ; Bit 6 preserves an existing flag assignment on restart.
01:ACC6   8   8   JSR $A331
01:ACC9   8   8   STA $38           ; Preserve the returned mask and OR in its four-bit shift.
01:ACCB   8   8   ASL A
01:ACCC   8   8   ASL A
01:ACCD   8   8   ASL A
01:ACCE   8   8   ASL A
01:ACCF   8   8   TSB $38
01:ACD1   8   8   LDA $0B
01:ACD3   8   8   AND #$0F
01:ACD5   8   8   BNE $01:ACE6      ; Only ordinal zero reaches the setup call.
01:ACD7   8   8   JSL $04BCA2
01:ACDB   8   8   BIT $0B
01:ACDD   8   8   BVS $01:ACE6
01:ACDF   8   8   LDA #$10
01:ACE1   8   8   TSB $1F64         ; Seed turn bit $10 only on its first entry.
01:ACE4   8   8   BRA $01:ACE6
```

### 01:ACE6

Cursor arm.

```asm
; Source    M   X   Instruction       Interpretation
01:ACE6   8   8   LDA #$40
01:ACE8   8   8   TSB $0B           ; Latch bit 6.
01:ACEA   8   8   LDA $0B
01:ACEC   8   8   AND #$0F
01:ACEE   8   8   ASL A
01:ACEF   8   8   TAX
01:ACF0   8   8   LDA #$00
01:ACF2   8   8   STA $7FB800,X     ; Clear this ordinal's two-byte reservation in long WRAM.
01:ACF6   8   8   STA $7FB801,X
01:ACFA   8   8   LDA #$5A
01:ACFC   8   8   STA $20           ; Write little-endian descriptor $BA5A.
01:ACFE   8   8   LDA #$BA
01:AD00   8   8   STA $21
01:AD02   8   8   JSR $AFAB
01:AD05   8   8   BRA $01:AD42      ; The positioning helper returns with A wide.
```

### 01:AD07

Child arm.

```asm
; Source    M   X   Instruction       Interpretation
01:AD07   8   8   INC $0A0D         ; Increment all three player counters.
01:AD0A   8   8   INC $0A55
01:AD0D   8   8   INC $0A61
01:AD10   8   8   LDA #$0C
01:AD12   8   8   STA $02           ; Start secondary state $0C.
01:AD14   8   8   STZ $38           ; Child owns no reservation mask.
01:AD16   8   8   LDA #$0C
01:AD18   8   8   JSL $04B967
01:AD1C   8   8   JSL $018B99       ; Request launch coordinates.
01:AD20   8   8   LDA #$0A
01:AD22   8   8   STA $37           ; Ten-step launch delay.
01:AD24   8   8   LDA #$F0
01:AD26   8   8   JSL $018CA4
01:AD2A   8   8   STA $1F           ; Set the direction-adjusted high byte of +$1E, then clear the low byte.
01:AD2C   8   8   STZ $1E
01:AD2E   8   8   REP #$20
01:AD30  16   8   LDA #$FD00
01:AD33  16   8   JSL $018CA4
01:AD37  16   8   STA $1A           ; Direction-adjusted $FD00, then zero vertical speed.
01:AD39  16   8   STZ $1C
01:AD3B  16   8   LDA #$BA5E
01:AD3E  16   8   STA $20           ; Select descriptor $BA5E.
01:AD40  16   8   SEP #$20
```

### 01:AD42

Initialization tail.

```asm
; Source    M   X   Instruction       Interpretation
01:AD42   8   8   JML $02D636       ; Both arms queue. The child reaches this with A8 and the cursor with A16. The target immediately widens A.
```

### 01:AD5B

Idle cancellation.

```asm
; Source    M   X   Instruction       Interpretation
01:AD5B   8   8   JSR $AF5D
01:AD5E   8   8   BCC $01:AD67      ; Carry set requests retirement immediately.
01:AD60   8   8   LDA #$0A
01:AD62   8   8   STA $01
01:AD64   8   8   STZ $02
01:AD66   8   8   RTL
```

### 01:AD67

Acquire on this cursor's turn.

```asm
; Source    M   X   Instruction       Interpretation
01:AD67   8   8   LDA $38
01:AD69   8   8   AND #$F0
01:AD6B   8   8   BIT $1F64         ; Test the high half of the cursor mask against $1F64.
01:AD6E   8   8   BEQ $01:AD80
01:AD70   8   8   JSR $B025
01:AD73   8   8   BCC $01:AD80      ; No candidate leaves the state unchanged.
01:AD75   8   8   INC $02
01:AD77   8   8   INC $02
01:AD79   8   8   LDA #$04
01:AD7B   8   8   STA $37           ; Four-update turn timer.
01:AD7D   8   8   JSR $AFC9         ; Aim before recomputing the corner.
01:AD80   8   8   JSR $AFAB
```

### 01:AD83

Idle display.

```asm
; Source    M   X   Instruction       Interpretation
01:AD83  16   8   JSL $04B94A       ; Positioning left A wide. Tick then queue.
01:AD87  16   8   JML $02D636
```

### 01:AD8B

Approach and handoff.

```asm
; Source    M   X   Instruction       Interpretation
01:AD8B   8   8   JSR $AF5D         ; Ignore carry here. The cancellation count is still updated.
01:AD8E   8   8   LDA $37
01:AD90   8   8   BEQ $01:ADA5
01:AD92   8   8   DEC $37           ; Rotate the high token only on the 1 to 0 transition.
01:AD94   8   8   BNE $01:ADA5
01:AD96   8   8   LDA $38
01:AD98   8   8   AND #$F0
01:AD9A   8   8   TRB $1F64
01:AD9D   8   8   ASL A
01:AD9E   8   8   BCC $01:ADA2      ; Shift left, wrapping bit 7 to bit 4.
01:ADA0   8   8   LDA #$10
01:ADA2   8   8   TSB $1F64
01:ADA5   8   8   REP #$30
01:ADA7  16  16   LDX $0C           ; Follow the selected enemy address.
01:ADA9  16  16   LDA $0005,X
01:ADAC  16  16   SEC
01:ADAD  16  16   SBC $05
01:ADAF  16  16   BPL $01:ADB5
01:ADB1  16  16   EOR #$FFFF
01:ADB4  16  16   INC A
01:ADB5  16  16   CMP #$0005
01:ADB8  16  16   BMI $01:ADE1      ; Branch if bit 15 of abs(dx) minus 5 is set. Either axis suffices.
01:ADBA  16  16   LDA $0008,X
01:ADBD  16  16   SEC
01:ADBE  16  16   SBC $08
01:ADC0  16  16   BPL $01:ADC6
01:ADC2  16  16   EOR #$FFFF
01:ADC5  16  16   INC A
01:ADC6  16  16   CMP #$0005
01:ADC9  16  16   BMI $01:ADE1      ; Repeat on Y only if X did not qualify.
```

### 01:ADCB

Still approaching.

```asm
; Source    M   X   Instruction       Interpretation
01:ADCB  16  16   SEP #$20
01:ADCD   8  16   JSL $04B94A
01:ADD1   8  16   LDA $09CC
01:ADD4   8  16   AND #$03          ; Re-aim when the global counter is divisible by four.
01:ADD6   8  16   BNE $01:ADDB
01:ADD8   8  16   JSR $AFC9
01:ADDB   8  16   JSL $02D78E       ; Integrate the current speed.
01:ADDF   8  16   BRA $01:ADFB
```

### 01:ADE1

Acquire lock.

```asm
; Source    M   X   Instruction       Interpretation
01:ADE1  16  16   LDA $0005,X
01:ADE4  16  16   STA $05           ; Snap both coordinates even if just one axis qualified.
01:ADE6  16  16   LDA $0008,X
01:ADE9  16  16   STA $08
01:ADEB  16  16   SEP #$20
01:ADED   8  16   LDA #$10
01:ADEF   8  16   STA $37           ; Seed 16 and advance to state 4.
01:ADF1   8  16   INC $02
01:ADF3   8  16   INC $02
01:ADF5   8  16   LDA #$0A
01:ADF7   8  16   JSL $04B967
```

### 01:ADFB

Approach tail.

```asm
; Source    M   X   Instruction       Interpretation
01:ADFB   8  16   JMP $AE87         ; Both paths enter the visibility gate.
```

### 01:ADFE

Lock delay and retry.

```asm
; Source    M   X   Instruction       Interpretation
01:ADFE   8   8   JSR $AF5D
01:AE01   8   8   LDA $37
01:AE03   8   8   BEQ $01:AE09      ; A zero timer retries the gate without a new delay.
01:AE05   8   8   DEC $37
01:AE07   8   8   BNE $01:AE13      ; A positive timer reaches the gate on the decrement to zero.
01:AE09   8   8   JSL $04D2A5
01:AE0D   8   8   BCS $01:AE13      ; Carry set leaves state 4 unchanged.
01:AE0F   8   8   INC $02
01:AE11   8   8   INC $02
01:AE13   8   8   JSR $AF85         ; Follow the target even on the transition.
01:AE16   8   8   JSL $04B94A
01:AE1A   8   8   BRA $01:AE87
```

### 01:AE1C

Fire gate.

```asm
; Source    M   X   Instruction       Interpretation
01:AE1C   8   8   JSR $AF5D
01:AE1F   8   8   LDA $0A85
01:AE22   8   8   CMP #$49
01:AE24   8   8   BMI $01:AE2C      ; BMI uses bit 7 of the byte difference from $49. Values $00..$48 and $C9..$FF take the launch path.
01:AE26   8   8   LDA #$04
01:AE28   8   8   STA $02           ; Otherwise return to state 4.
01:AE2A   8   8   BRA $01:AE39
```

### 01:AE2C

Request the child.

```asm
; Source    M   X   Instruction       Interpretation
01:AE2C   8   8   INC $02
01:AE2E   8   8   INC $02
01:AE30   8   8   JSR $AFFE         ; State already advanced to 8. Failure returns here too.
01:AE33   8   8   LDA #$04
01:AE35   8   8   JSL $04A556       ; Pass 4 to the energy service after either outcome.
01:AE39   8   8   JSR $AF85         ; A failed follow check can replace the state with recovery.
01:AE3C   8   8   JSL $04B94A
01:AE40   8   8   BRA $01:AE87
```

### 01:AE42

Watch child.

```asm
; Source    M   X   Instruction       Interpretation
01:AE42   8   8   JSR $AF5D
01:AE45   8   8   REP #$10
01:AE47   8  16   LDX $39           ; Read the saved link without a local validity check.
01:AE49   8  16   LDA $0001,X
01:AE4C   8  16   CMP #$00
01:AE4E   8  16   BEQ $01:AE5D
01:AE50   8  16   CMP #$02
01:AE52   8  16   BEQ $01:AE5D      ; Primary 0 or 2 keeps waiting. Other values start a 30-step recovery.
01:AE54   8  16   LDA #$1E
01:AE56   8  16   STA $37
01:AE58   8  16   INC $02
01:AE5A   8  16   INC $02
01:AE5C   8  16   RTL
```

### 01:AE5D

Waiting display.

```asm
; Source    M   X   Instruction       Interpretation
01:AE5D   8  16   JSR $AF85         ; Follow and tick before queueing.
01:AE60   8  16   JSL $04B94A
01:AE64   8  16   JML $02D636
```

### 01:AE68

Recovery.

```asm
; Source    M   X   Instruction       Interpretation
01:AE68   8   8   LDA $3E
01:AE6A   8   8   BNE $01:AE79      ; A preexisting cancellation bypasses the timer.
01:AE6C   8   8   JSR $AF5D
01:AE6F   8   8   DEC $37           ; This invocation still decrements after calling the checker.
01:AE71   8   8   BEQ $01:AE74
01:AE73   8   8   RTL
```

### 01:AE74

Recovery expiry.

```asm
; Source    M   X   Instruction       Interpretation
01:AE74   8   8   JSR $AF5D         ; Check again when the counter reaches zero.
01:AE77   8   8   BCC $01:AE80
01:AE79   8   8   LDA #$0A
01:AE7B   8   8   STA $01           ; Retire on carry set.
01:AE7D   8   8   STZ $02
01:AE7F   8   8   RTL
```

### 01:AE80

Restart cursor.

```asm
; Source    M   X   Instruction       Interpretation
01:AE80   8   8   LDA #$00
01:AE82   8   8   STA $01           ; Clear both dispatch bytes for setup with bit 6 retained.
01:AE84   8   8   STZ $02
01:AE86   8   8   RTL
```

### 01:AE87

Cursor visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
01:AE87   8  16   SEP #$30
01:AE89   8   8   LDA $0E
01:AE8B   8   8   BNE $01:AE96      ; Test the remaining +$0E byte before the next queue call.
01:AE8D   8   8   LDA #$0A
01:AE8F   8   8   STA $37
01:AE91   8   8   LDA #$0A
01:AE93   8   8   STA $02           ; A zero byte starts state $0A with timer 10.
01:AE95   8   8   RTL
```

### 01:AE96

Cursor visible.

```asm
; Source    M   X   Instruction       Interpretation
01:AE96   8   8   JML $02D636       ; Tail queue.
```

### 01:AE9A

Child delay.

```asm
; Source    M   X   Instruction       Interpretation
01:AE9A   8   8   DEC $37
01:AE9C   8   8   BNE $01:AEAB      ; Predecrement. On zero select state $0E, seed 120 and aim at the parent cursor.
01:AE9E   8   8   INC $02
01:AEA0   8   8   INC $02
01:AEA2   8   8   LDA #$78
01:AEA4   8   8   STA $37
01:AEA6   8   8   JSR $AFC9
01:AEA9   8   8   BRA $01:AEAF
```

### 01:AEAB

Delay tick.

```asm
; Source    M   X   Instruction       Interpretation
01:AEAB   8   8   JSL $02D7C2       ; Only nonzero countdowns reach the launch motion helper.
01:AEAF   8   8   JSL $04B94A       ; Both paths tick.
01:AEB3   8   8   BRA $01:AEFE
```

### 01:AEB5

Child pursuit.

```asm
; Source    M   X   Instruction       Interpretation
01:AEB5   8   8   REP #$10
01:AEB7   8  16   LDA $30
01:AEB9   8  16   BNE $01:AEC8      ; A nonzero +$30 inhibits countdown.
01:AEBB   8  16   DEC $37           ; When enabled, expire on the decrement to zero.
01:AEBD   8  16   BNE $01:AEC8
01:AEBF   8  16   JSL $04D6E0
01:AEC3   8  16   LDA #$0A
01:AEC5   8  16   STA $01           ; Request retirement.
01:AEC7   8  16   RTL
```

### 01:AEC8

Parent overlap and movement direction.

```asm
; Source    M   X   Instruction       Interpretation
01:AEC8   8  16   LDX $0C
01:AECA   8  16   LDA $0002,X
01:AECD   8  16   CMP #$08          ; Check for the parent's wait state 8 and nonzero visibility.
01:AECF   8  16   BNE $01:AEE8
01:AED1   8  16   LDA $000E,X
01:AED4   8  16   BEQ $01:AEE8
01:AED6   8  16   JSL $04CC5C
01:AEDA   8  16   BCC $01:AEDE
01:AEDC   8  16   STZ $30           ; Only carry set from overlap clears +$30.
01:AEDE   8  16   LDA $09CC
01:AEE1   8  16   AND #$03          ; Re-aim every fourth counter value while these parent tests pass.
01:AEE3   8  16   BNE $01:AEE8
01:AEE5   8  16   JSR $AFC9
01:AEE8   8  16   LDA #$40
01:AEEA   8  16   BIT $1B
01:AEEC   8  16   BMI $01:AEF2      ; Negative X velocity clears facing bit 6.
01:AEEE   8  16   TSB $11
01:AEF0   8  16   BRA $01:AEF4
```

### 01:AEF2

Integrate child.

```asm
; Source    M   X   Instruction       Interpretation
01:AEF2   8  16   TRB $11
01:AEF4   8  16   JSL $02D78E       ; Both facing branches integrate and tick.
01:AEF8   8  16   JSL $04B94A
01:AEFC   8  16   BRA $01:AEFE
```

### 01:AEFE

Child or recoil visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
01:AEFE   8  16   SEP #$30
01:AF00   8   8   LDA $0E
01:AF02   8   8   BNE $01:AF09      ; Test +$0E before queueing. Zero schedules retirement.
01:AF04   8   8   LDA #$0A
01:AF06   8   8   STA $01
01:AF08   8   8   RTL
```

### 01:AF09

Visible child or recoil.

```asm
; Source    M   X   Instruction       Interpretation
01:AF09   8   8   JML $02D636       ; Tail queue.
```

### 01:AF0D

Primary offset 4.

```asm
; Source    M   X   Instruction       Interpretation
01:AF0D   8   8   LDA $02
01:AF0F   8   8   BNE $01:AF29
01:AF11   8   8   LDA #$27
01:AF13   8   8   STA $17
01:AF15   8   8   LDA #$80
01:AF17   8   8   TSB $11
01:AF19   8   8   INC $02           ; First invocation zeroes both velocities and writes $0020 at +$1E.
01:AF1B   8   8   STZ $1A
01:AF1D   8   8   STZ $1B
01:AF1F   8   8   STZ $1C
01:AF21   8   8   STZ $1D
01:AF23   8   8   STZ $1F
01:AF25   8   8   LDA #$20
01:AF27   8   8   STA $1E
01:AF29   8   8   JSL $02D6F8       ; Subsequent calls go straight to motion.
01:AF2D   8   8   BRA $01:AEFE
```

### 01:AF2F

Primary offsets 6 and 8.

```asm
; Source    M   X   Instruction       Interpretation
01:AF2F   8   8   JSL $04D757       ; Shared effect request then retirement.
01:AF33   8   8   LDA #$0A
01:AF35   8   8   STA $01
01:AF37   8   8   RTL
```

### 01:AF38

Primary offset $0A.

```asm
; Source    M   X   Instruction       Interpretation
01:AF38   8   8   DEC $0A0D         ; Decrement the same three counters as the two creation paths.
01:AF3B   8   8   DEC $0A55
01:AF3E   8   8   DEC $0A61
01:AF41   8   8   LDA $38
01:AF43   8   8   TRB $1F64         ; Clear both assigned bits. Child mask is zero.
01:AF46   8   8   JML $02D933       ; Release the weapon slot.
```

### 02:D933

Clear weapon record.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Zero words at +$00, +$02, +$0E and +$2C. Neither stored link is cleared here.
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E
02:D93B  16   8   STZ $2C
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 01:A331

Allocate an ownership bit.

```asm
; Source    M   X   Instruction       Interpretation
01:A331   8   8   LDA #$01
01:A333   8   8   STA $0000
01:A336   8   8   LDY #$00
01:A338   8   8   LDA $1F64
01:A33B   8   8   LSR A             ; Shift through set low bits. Each one doubles the scratch mask.
01:A33C   8   8   BCC $01:A344
01:A33E   8   8   ASL $0000
01:A341   8   8   INY
01:A342   8   8   BRA $01:A33B
```

### 01:A344

Claim the first clear bit.

```asm
; Source    M   X   Instruction       Interpretation
01:A344   8   8   LDA $0000
01:A347   8   8   TSB $1F64         ; Return the mask in A and set it in the shared byte.
01:A34A   8   8   RTS
```

### 01:AF5D

Cancellation predicate.

```asm
; Source    M   X   Instruction       Interpretation
01:AF5D   8   8   LDX $0A0B
01:AF60   8   8   LDA $1FBA,X       ; Indexed energy high six bits OR low byte must be nonzero.
01:AF63   8   8   AND #$3F
01:AF65   8   8   ORA $1FB9,X
01:AF68   8   8   BEQ $01:AF7F
01:AF6A   8   8   LDA $09DA
01:AF6D   8   8   CMP #$2C
01:AF6F   8   8   BEQ $01:AF7F      ; Player action $2C cancels.
01:AF71   8   8   LDA $09DA
01:AF74   8   8   CMP #$1E
01:AF76   8   8   BEQ $01:AF7F      ; Action $1E also cancels.
01:AF78   8   8   LDA $0A0F
01:AF7B   8   8   BIT #$40
01:AF7D   8   8   BNE $01:AF83      ; Otherwise require $0A0F bit 6.
01:AF7F   8   8   INC $3E           ; Increment the cancellation byte before returning carry set.
01:AF81   8   8   SEC
01:AF82   8   8   RTS
```

### 01:AF83

Continue.

```asm
; Source    M   X   Instruction       Interpretation
01:AF83   8   8   CLC               ; Carry clear leaves the count untouched.
01:AF84   8   8   RTS
```

### 01:AF85

Track a receiver.

```asm
; Source    M   X   Instruction       Interpretation
01:AF85   8   8   PHP               ; Preserve incoming widths including the wait path's wide index.
01:AF86   8   8   SEP #$20
01:AF88   8   8   REP #$10
01:AF8A   8  16   LDX $0C
01:AF8C   8  16   LDA $0001,X
01:AF8F   8  16   CMP #$02
01:AF91   8  16   BNE $01:AFA1      ; Require primary state 2.
01:AF93   8  16   REP #$20
01:AF95  16  16   LDA $0005,X
01:AF98  16  16   STA $05           ; Copy integer coordinates.
01:AF9A  16  16   LDA $0008,X
01:AF9D  16  16   STA $08
01:AF9F  16  16   BRA $01:AFA9
```

### 01:AFA1

Lost receiver.

```asm
; Source    M   X   Instruction       Interpretation
01:AFA1   8  16   LDA #$0A
01:AFA3   8  16   STA $37           ; Reuse ten-step recovery.
01:AFA5   8  16   LDA #$0A
01:AFA7   8  16   STA $02
```

### 01:AFA9

Restore widths.

```asm
; Source    M   X   Instruction       Interpretation
01:AFA9  16  16   PLP               ; The failed check reaches this with A8 and the successful check with A16.
```

### 01:AFAA

Return.

```asm
; Source    M   X   Instruction       Interpretation
01:AFAA   8   8   RTS               ; Caller widths restored.
```

### 01:AFAB

Position at a corner.

```asm
; Source    M   X   Instruction       Interpretation
01:AFAB   8   8   LDA $0B
01:AFAD   8   8   AND #$0F          ; Four bytes per ordinal under DB $06. Words at $BA62 give (-16,-20), (-16,20), (16,-20), (16,20).
01:AFAF   8   8   ASL A
01:AFB0   8   8   ASL A
01:AFB1   8   8   TAX
01:AFB2   8   8   REP #$20
01:AFB4  16   8   LDA $BA62,X
01:AFB7  16   8   CLC
01:AFB8  16   8   ADC $09DD
01:AFBB  16   8   STA $05           ; Add to integer player coordinates.
01:AFBD  16   8   LDA $BA64,X
01:AFC0  16   8   CLC
01:AFC1  16   8   ADC $09E0
01:AFC4  16   8   STA $08
01:AFC6  16   8   REP #$20          ; REP leaves A wide on return.
01:AFC8  16   8   RTS
```

### 01:AFC9

Steer at +$0C.

```asm
; Source    M   X   Instruction       Interpretation
01:AFC9   8   8   PHP
01:AFCA   8   8   REP #$30
01:AFCC  16  16   LDX $0C           ; Enemy for a cursor, launcher for its child.
01:AFCE  16  16   LDA $05
01:AFD0  16  16   STA $0000
01:AFD3  16  16   LDA $08
01:AFD5  16  16   STA $0002
01:AFD8  16  16   LDA $0005,X
01:AFDB  16  16   STA $0004
01:AFDE  16  16   LDA $0008,X
01:AFE1  16  16   STA $0006
01:AFE4  16  16   JSL $04D323       ; Direction from source at scratch $0000/$0002 to destination at $0004/$0006.
01:AFE8  16  16   AND #$00FF
01:AFEB  16  16   ASL A
01:AFEC  16  16   ASL A
01:AFED  16  16   TAX
01:AFEE  16  16   LDA $06E18E,X     ; Four-byte stride at $06:E18E. Double both velocity words.
01:AFF2  16  16   ASL A
01:AFF3  16  16   STA $1A
01:AFF5  16  16   LDA $06E190,X
01:AFF9  16  16   ASL A
01:AFFA  16  16   STA $1C
01:AFFC  16  16   PLP               ; Restore incoming status.
```

### 01:AFFD

Return to caller.

```asm
; Source    M   X   Instruction       Interpretation
01:AFFD   8   8   RTS               ; X is wide on the pursuit path.
```

### 01:AFFE

Allocate the child.

```asm
; Source    M   X   Instruction       Interpretation
01:AFFE   8   8   REP #$10
01:B000   8  16   JSL $02D8C4
01:B004   8  16   BNE $01:B022      ; Failure jumps past both pointer writes. The old +$39 survives.
01:B006   8  16   INC $0000,X
01:B009   8  16   LDA $0A
01:B00B   8  16   STA $000A,X       ; Use the same weapon ID.
01:B00E   8  16   LDA $0B
01:B010   8  16   ORA #$80          ; Mark the child with bit 7 on the inherited parameter.
01:B012   8  16   STA $000B,X
01:B015   8  16   LDA $11
01:B017   8  16   STA $0011,X
01:B01A   8  16   REP #$20
01:B01C  16  16   TDC
01:B01D  16  16   STA $000C,X       ; Child +$0C points to the cursor.
01:B020  16  16   STX $39           ; Cursor +$39 points to the child.
01:B022  16  16   SEP #$30          ; Success reaches this with A16 and failure with A8.
```

### 01:B024

Return to fire state.

```asm
; Source    M   X   Instruction       Interpretation
01:B024   8   8   RTS               ; There is no failure branch in the caller.
```

### 01:B025

Scan enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
01:B025   8   8   PHP
01:B026   8   8   REP #$30
01:B028  16  16   LDX #$0000
01:B02B  16  16   STZ $3C           ; Byte count of candidate words.
01:B02D  16  16   LDA $0A
01:B02F  16  16   AND #$00FF
01:B032  16  16   STA $0000
01:B035  16  16   LDY #$0D18        ; First of fifteen $40-byte records.
01:B038  16  16   STY $0002
01:B03B  16  16   LDX #$0008
01:B03E  16  16   DEX
01:B03F  16  16   DEX
01:B040  16  16   BMI $01:B04F      ; Compare reservation offsets 6, 4, 2 and 0.
01:B042  16  16   LDA $7FB800,X
01:B046  16  16   BEQ $01:B03E
01:B048  16  16   CMP $0002
01:B04B  16  16   BEQ $01:B08E      ; Exclude any already reserved slot.
01:B04D  16  16   BRA $01:B03E
```

### 01:B04F

Candidate filter.

```asm
; Source    M   X   Instruction       Interpretation
01:B04F  16  16   SEP #$20
01:B051   8  16   LDA $0000,Y
01:B054   8  16   BEQ $01:B08E      ; Require occupied, visible, primary 2, and +$30 zero.
01:B056   8  16   LDA $000E,Y
01:B059   8  16   BEQ $01:B08E
01:B05B   8  16   LDA $0001,Y
01:B05E   8  16   CMP #$02
01:B060   8  16   BNE $01:B08E
01:B062   8  16   LDA $0030,Y
01:B065   8  16   BNE $01:B08E
01:B067   8  16   REP #$20
01:B069  16  16   LDA $0028,Y
01:B06C  16  16   AND #$00FF        ; Multiply receiver byte by two.
01:B06F  16  16   ASL A
01:B070  16  16   TAX
01:B071  16  16   LDA $06E4A5,X     ; Read the receiver row offset relative to $06:E4A5.
01:B075  16  16   CLC
01:B076  16  16   ADC $0000         ; Add attack byte $11 to that offset.
01:B079  16  16   TAX
01:B07A  16  16   LDA $06E4A5,X
01:B07E  16  16   AND #$00FF
01:B081  16  16   BEQ $01:B08E      ; A zero response rejects the slot.
01:B083  16  16   TYA
01:B084  16  16   LDX $3C
01:B086  16  16   STA $7FB808,X     ; Append the address to a compact word list.
01:B08A  16  16   INC $3C
01:B08C  16  16   INC $3C
```

### 01:B08E

Advance the receiver search.

```asm
; Source    M   X   Instruction       Interpretation
01:B08E  16  16   REP #$20          ; Both byte rejects and word paths converge here.
01:B090  16  16   TYA
01:B091  16  16   CLC
01:B092  16  16   ADC #$0040
01:B095  16  16   CMP #$10D8        ; The exclusive end is the weapon pool base.
01:B098  16  16   BCS $01:B09D
01:B09A  16  16   TAY
01:B09B  16  16   BRA $01:B038
```

### 01:B09D

Empty list.

```asm
; Source    M   X   Instruction       Interpretation
01:B09D  16  16   LDA $3C
01:B09F  16  16   BNE $01:B0A4      ; Any candidate enters the second pass.
01:B0A1  16  16   PLP               ; Restore caller status before returning carry clear.
```

### 01:B0A2

Failure.

```asm
; Source    M   X   Instruction       Interpretation
01:B0A2   8   8   CLC               ; No reservation written.
01:B0A3   8   8   RTS
```

### 01:B0A4

Second pass and reservation.

```asm
; Source    M   X   Instruction       Interpretation
01:B0A4  16  16   LDY #$0000        ; Y starts at zero, the first list offset.
01:B0A7  16  16   LDX #$0000
01:B0AA  16  16   STZ $0010
01:B0AD  16  16   LDA #$7FFF        ; Both comparison words start at $7FFF.
01:B0B0  16  16   STA $0000
01:B0B3  16  16   STA $0002
01:B0B6  16  16   LDA $7FB808,X
01:B0BA  16  16   TAX               ; TAX replaces the list index with an enemy slot address.
01:B0BB  16  16   LDA $0005,X
01:B0BE  16  16   SEC
01:B0BF  16  16   SBC $05
01:B0C1  16  16   BPL $01:B0C7
01:B0C3  16  16   EOR #$FFFF
01:B0C6  16  16   INC A
01:B0C7  16  16   STA $0004
01:B0CA  16  16   LDA $0008,X
01:B0CD  16  16   SEC
01:B0CE  16  16   SBC $08
01:B0D0  16  16   BPL $01:B0D6
01:B0D2  16  16   EOR #$FFFF
01:B0D5  16  16   INC A
01:B0D6  16  16   STA $0006
01:B0D9  16  16   LDA $0004
01:B0DC  16  16   CMP $0000
01:B0DF  16  16   BMI $01:B0F3      ; BMI skips replacement on a smaller ordinary absolute X delta.
01:B0E1  16  16   LDA $0006
01:B0E4  16  16   CMP $0002
01:B0E7  16  16   BMI $01:B0F3      ; The Y comparison has the same polarity.
01:B0E9  16  16   STA $0002
01:B0EC  16  16   LDA $0004
01:B0EF  16  16   STA $0000
01:B0F2  16  16   TXY               ; Only if neither BMI fires does Y receive X, then an actor address.
01:B0F3  16  16   INC $0010
01:B0F6  16  16   INC $0010
01:B0F9  16  16   LDX $0010
01:B0FC  16  16   CPX $3C
01:B0FE  16  16   BMI $01:B0B6      ; Walk two bytes per candidate.
01:B100  16  16   TYX               ; For ordinary screen distances Y remains zero. This reads the first qualifying slot.
01:B101  16  16   LDA $7FB808,X
01:B105  16  16   STA $0C
01:B107  16  16   LDA $0B
01:B109  16  16   AND #$000F
01:B10C  16  16   ASL A
01:B10D  16  16   TAX
01:B10E  16  16   LDA $0C
01:B110  16  16   STA $7FB800,X     ; Reserve it at $7F:B800 + twice the low parameter nibble.
```

### 01:B114

Restore cursor widths.

```asm
; Source    M   X   Instruction       Interpretation
01:B114  16  16   PLP               ; Reservation is complete before status restore.
```

### 01:B115

Success.

```asm
; Source    M   X   Instruction       Interpretation
01:B115   8   8   SEC               ; Set carry after PLP.
01:B116   8   8   RTS
```

### 02:D8C4

Weapon allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8  16   REP #$30
02:D8C6  16  16   LDX #$10D8
02:D8C9  16  16   LDA $0000,X       ; Require a zero word at the slot base.
02:D8CC  16  16   BEQ $02:D8C1
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Stride $40 and exclusive limit $1318.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Return 1 on exhaustion with X16.
02:D8DD   8  16   RTL
```

### 02:D8C1

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z. X retains the free slot address.
02:D8C3   8  16   RTL
```

### 04:D2A5

Lock gate.

```asm
; Source    M   X   Instruction       Interpretation
04:D2A5   8   8   PHP
04:D2A6   8   8   REP #$20
04:D2A8  16   8   STA $0000
04:D2AB  16   8   SEP #$30
04:D2AD   8   8   LDA $0A7D
04:D2B0   8   8   BIT #$10
04:D2B2   8   8   BNE $04:D2D3      ; Reject $0A7D bit 4, $0A8B = $34, negative $0A7B or actions $0C and $0E.
04:D2B4   8   8   LDA $0A8B
04:D2B7   8   8   CMP #$34
04:D2B9   8   8   BEQ $04:D2D3
04:D2BB   8   8   LDA $0A7B
04:D2BE   8   8   BMI $04:D2D3
04:D2C0   8   8   LDA $09DA
04:D2C3   8   8   CMP #$0C
04:D2C5   8   8   BEQ $04:D2D3
04:D2C7   8   8   CMP #$0E
04:D2C9   8   8   BEQ $04:D2D3
04:D2CB   8   8   LDA #$EC
04:D2CD   8   8   STA $0A7B         ; Accept by writing $EC.
04:D2D0   8   8   PLP
```

### 04:D2D1

Ready.

```asm
; Source    M   X   Instruction       Interpretation
04:D2D1   8   8   CLC               ; Carry clear permits state 6.
04:D2D2   8   8   RTL
```

### 04:D2D3

Busy.

```asm
; Source    M   X   Instruction       Interpretation
04:D2D3   8   8   PLP               ; Restore status before explicit carry set.
```

### 04:D2D4

Retry.

```asm
; Source    M   X   Instruction       Interpretation
04:D2D4   8   8   SEC               ; Carry set keeps the lock.
04:D2D5   8   8   RTL
```

### 01:8CA4

Facing correction.

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4   8   8   PHP
01:8CA5   8   8   REP #$20
01:8CA7  16   8   BIT $10           ; Bit 14 of the word is bit 6 of +$11.
01:8CA9  16   8   BVC $01:8CB1
01:8CAB  16   8   EOR #$FFFF        ; Negate the word when set.
01:8CAE  16   8   INC A
01:8CAF  16   8   PLP
```

### 01:8CB0

Negated return.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB0  16   8   RTL               ; Both callers preserve their original width.
```

### 01:8CB1

Unchanged path.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16   8   PLP               ; Skip negation and restore status.
```

### 01:8CB2

Unchanged return.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2  16   8   RTL               ; A8 for the acceleration call and A16 for velocity.
```

### 04:804E

Player controller call.

```asm
; Source    M   X   Instruction       Interpretation
04:804E   8   8   JSR $B753         ; Enter the charged cursor request with player direct page.
```

### 04:B753

Cursor request gates.

```asm
; Source    M   X   Instruction       Interpretation
04:B753   8   8   LDA $09DA
04:B756   8   8   CMP #$2C
04:B758   8   8   BEQ $04:B7B5      ; Skip player action $2C.
04:B75A   8   8   LDA $33
04:B75C   8   8   CMP #$04
04:B75E   8   8   BNE $04:B7B5      ; Require +$33 = 4, nonzero +$58, +$5B = 1.
04:B760   8   8   LDA $58
04:B762   8   8   BEQ $04:B7B5
04:B764   8   8   LDA $5B
04:B766   8   8   CMP #$01
04:B768   8   8   BNE $04:B7B5
04:B76A   8   8   BIT $37           ; With A = 1 this tests bit zero.
04:B76C   8   8   BNE $04:B773
04:B76E   8   8   LDA $1F71
04:B771   8   8   BNE $04:B7B6      ; The blocked combination goes to the charge reset.
04:B773   8   8   LDA $89
04:B775   8   8   BEQ $04:B77D
04:B777   8   8   JSL $01B163
04:B77B   8   8   BEQ $04:B7B5
04:B77D   8   8   LDA $89
04:B77F   8   8   BNE $04:B7B5      ; Existing count must read zero after any check.
04:B781   8   8   LDA $1FBE
04:B784   8   8   AND #$3F          ; Mask off ownership flags. Require a whole unit.
04:B786   8   8   BEQ $04:B7B5
```

### 04:B788

Batch allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:B788   8   8   REP #$10
04:B78A   8  16   LDY #$0000        ; Y is the ordinal from 0 through 3.
04:B78D   8  16   JSL $02D8C4
04:B791   8  16   BNE $04:B7AB      ; First failure ends the loop, preserving any earlier slots.
04:B793   8  16   INC $35           ; Increment three player counters only on success.
04:B795   8  16   INC $89
04:B797   8  16   INC $7D
04:B799   8  16   INC $0000,X
04:B79C   8  16   LDA #$11
04:B79E   8  16   STA $000A,X       ; Write selector $11 to the weapon.
04:B7A1   8  16   TYA
04:B7A2   8  16   STA $000B,X       ; Store the ordinal before incrementing Y.
04:B7A5   8  16   INY
04:B7A6   8  16   CPY #$0004
04:B7A9   8  16   BMI $04:B78D
```

### 04:B7AB

End of batch.

```asm
; Source    M   X   Instruction       Interpretation
04:B7AB   8  16   SEP #$10          ; Narrow X even on an immediate failure.
04:B7AD   8   8   LDA #$03
04:B7AF   8   8   JSL $01802B       ; Both loop exits reach this control request.
04:B7B3   8   8   BRA $04:B7B6
```

### 04:B7B5

Rejected request.

```asm
; Source    M   X   Instruction       Interpretation
04:B7B5   8   8   RTS               ; Early return without the reset path.
```

### 04:B7B6

Reset charge fields.

```asm
; Source    M   X   Instruction       Interpretation
04:B7B6   8   8   STZ $8E
04:B7B8   8   8   STZ $8F
04:B7BA   8   8   STZ $B7
04:B7BC   8   8   STZ $58           ; Clear the two tested charge fields before the local tail transfer.
04:B7BE   8   8   STZ $5B
04:B7C0   8   8   STZ $5A
04:B7C2   8   8   JMP $B6D6
```

### 01:B163

Existing count probe.

```asm
; Source    M   X   Instruction       Interpretation
01:B163   8   8   JSR $B117         ; Delegate to the action predicate.
01:B166   8   8   RTL
```

### 01:B117

Action predicate.

```asm
; Source    M   X   Instruction       Interpretation
01:B117   8   8   LDA $0A0F
01:B11A   8   8   BIT #$40
01:B11C   8   8   BEQ $01:B148      ; If bit 6 is clear use the reset path.
01:B11E   8   8   LDA $09DA
01:B121   8   8   CMP #$16
01:B123   8   8   BEQ $01:B148
01:B125   8   8   CMP #$0E
01:B127   8   8   BEQ $01:B148
01:B129   8   8   CMP #$0C
01:B12B   8   8   BEQ $01:B148
01:B12D   8   8   CMP #$1A
01:B12F   8   8   BEQ $01:B148
01:B131   8   8   CMP #$1C
01:B133   8   8   BEQ $01:B148
01:B135   8   8   CMP #$1E
01:B137   8   8   BEQ $01:B148
01:B139   8   8   CMP #$24
01:B13B   8   8   BEQ $01:B148
01:B13D   8   8   CMP #$2C
01:B13F   8   8   BEQ $01:B148
01:B141   8   8   CMP #$30
01:B143   8   8   BEQ $01:B148
01:B145   8   8   CMP #$3A          ; The last comparison returns Z directly.
01:B147   8   8   RTS
```

### 01:B148

Reset and reject.

```asm
; Source    M   X   Instruction       Interpretation
01:B148   8   8   JSR $B150
01:B14B   8   8   SEP #$30
01:B14D   8   8   LDA #$00          ; Return Z set.
01:B14F   8   8   RTS
```

### 01:B150

Reset relevant globals.

```asm
; Source    M   X   Instruction       Interpretation
01:B150   8   8   STZ $0A30
01:B153   8   8   STZ $0A32
01:B156   8   8   STZ $0A33
01:B159   8   8   STZ $0A67         ; This path zeroes $0A67, separate from +$89.
01:B15C   8   8   LDA #$03
01:B15E   8   8   JSL $01802B
01:B162   8   8   RTS
```

### 04:A556

Long entry for the energy service.

```asm
; Source    M   X   Instruction       Interpretation
04:A556   8   8   JSR $A55A         ; Short call then RTL.
04:A559   8   8   RTL
```

### 04:A55A

Conditional weapon debit.

```asm
; Source    M   X   Instruction       Interpretation
04:A55A   8   8   PHY
04:A55B   8   8   PHP
04:A55C   8   8   REP #$20
04:A55E  16   8   SEP #$10
04:A560  16   8   AND #$00FF
04:A563  16   8   STA $0006
04:A566  16   8   LDX $0A0B         ; Index by $0A0B. For index 4 the base cost word at $06:B356 is $0100.
04:A569  16   8   BEQ $04:A5D0
04:A56B  16   8   LDA $B352,X
04:A56E  16   8   STA $0002
04:A571  16   8   LDA $1FD1
04:A574  16   8   AND #$0005
04:A577  16   8   CMP #$0005
04:A57A  16   8   BNE $04:A57F
04:A57C  16   8   LSR $0002         ; Halve the base if both tested bits of $1FD1 are set.
04:A57F  16   8   LDA $1FB9,X
04:A582  16   8   AND #$3FFF
04:A585  16   8   BEQ $04:A5D4      ; Zero balance takes the failure exit.
04:A587  16   8   SEC
04:A588  16   8   SBC $0002
04:A58B  16   8   BPL $04:A590      ; Clamp the subtraction to zero.
04:A58D  16   8   LDA #$0000
04:A590  16   8   ORA #$C000        ; Restore high flags.
04:A593  16   8   STA $1FB9,X
04:A596  16   8   STZ $0004
04:A599  16   8   LDA $0006
04:A59C  16   8   AND #$00FF
04:A59F  16   8   CMP #$0004
04:A5A2  16   8   BNE $04:A5D0      ; A request value of four includes the extra debit.
04:A5A4  16   8   LDA $B368,X       ; At index 4, $06:B36C is zero.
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
04:A5C7  16   8   STA $1FB9,X       ; Store the resulting word independently of the allocator.
04:A5CA  16   8   LDA #$000B
04:A5CD  16   8   STA $0004
04:A5D0  16   8   PLP
```

### 04:A5D1

Restore Y and report success.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D1   8   8   PLY
04:A5D2   8   8   CLC               ; The caller ignores carry.
04:A5D3   8   8   RTS
```

### 04:A5D4

Zero balance.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D4  16   8   PLP               ; Restore saved widths.
```

### 04:A5D5

Failure return.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D5   8   8   PLY
04:A5D6   8   8   SEP #$03          ; Set both carry and zero.
04:A5D8   8   8   RTS
```

### 02:D7C2

Launch adjustment.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF
02:D7CB  16   8   BIT #$0080
02:D7CE  16   8   BEQ $02:D7D3
02:D7D0  16   8   ORA #$FF00
02:D7D3  16   8   SBC $1C           ; Subtract sign-extended +$1E from vertical velocity by reversing and negating the difference.
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9
02:D7E6  16   8   ORA #$FF00
02:D7E9  16   8   SBC $1A           ; Apply +$1F to horizontal velocity the same way.
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A
02:D7F1  16   8   BRA $02:D78F      ; Continue past the integrator's PHP.
```

### 02:D78E

Integrate signed 8.8 speed.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8  16   PHP
02:D78F   8  16   REP #$21
02:D791  16  16   LDA $04
02:D793  16  16   ADC $1A           ; Add horizontal velocity to fractional and integer X with sign extension.
02:D795  16  16   STA $04
02:D797  16  16   SEP #$20
02:D799   8  16   LDA #$00
02:D79B   8  16   BIT $1B
02:D79D   8  16   BPL $02:D7A0
02:D79F   8  16   DEC A
02:D7A0   8  16   ADC $06
02:D7A2   8  16   STA $06
02:D7A4   8  16   REP #$20
02:D7A6  16  16   SEC
02:D7A7  16  16   LDA $07
02:D7A9  16  16   SBC $1C           ; Subtract vertical velocity from Y.
02:D7AB  16  16   STA $07
02:D7AD  16  16   SEP #$20
02:D7AF   8  16   STZ $0000
02:D7B2   8  16   BIT $1D
02:D7B4   8  16   BPL $02:D7B9
02:D7B6   8  16   DEC $0000
02:D7B9   8  16   LDA $09
02:D7BB   8  16   SBC $0000
02:D7BE   8  16   STA $09
02:D7C0   8  16   PLP               ; Restore caller widths.
```

### 02:D7C1

Return after motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8  16   RTL               ; The launch adjustment path restores X8, while the pursuit call restores X16.
```

## Sources

- `docs/parity/x3-parasitic-bomb/README.md`
- `XSharp/Engine/NativeParasiticBomb.cs`
- `XSharp/Engine/Entities/Weapons/X3ParasiticBombWeapon.cs`
- `XSharp.Tests/ParasiticBombTests.cs`
- `docs/parity/native-code/x3/x3-buster-hit.md`

## Open questions

- Absolute descriptor, corner and cost reads assume the game's normal data bank $06. Long operands encode their own bank. Alternate entries sharing one instruction may reach it with different widths, as noted.
- The ordinary-distance conclusion assumes at least one absolute delta under $7FFF per candidate. If both comparisons fall through, TXY copies a slot address and its later use as a list offset needs separate testing.
- The trace proves a possible stale link and an attempted debit. Whether the full-pool path occurs in a normal encounter and how damage handling or other cleanup changes the result remain untested. No runtime parity claim.
