# X2 — Actor $46 and the stage 07 foreground changes

X2 USA. The only static type 3 placement for $46 is Overdrive Ostrich stage $07, native event 73 at (4176,5056), subtype 0, flags and match 0. The event at $29:EF08 agrees with the packaged native event and original_object entity 63. LevelEntityLoader delegates this unqualified object to AddObjectEvent when enabled. The controller waits for a nonzero weapon result. Class $17 admits lethal damage from weapon slots with IDs $04 and $25 among the 38 examined codes. It starts a shake, applies seven stage-specific foreground commands spanning 64 cells, makes three pickup rolls and increments $1F53 on the next update. All timing below counts calls that actually execute mode 4. The actor never consults its subtype, stores no child slot and does not look up the nearby item marker.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $46 direct page | +$00 | 1 | Active byte tested by the slot loop and cleared by teardown. | `80:D1C9`, `00:DB5E` |
| Actor $46 direct page | +$01 | 1 | Even mode offset. Setup 0, wait 2, timed commands 4, teardown 6. | `08:F6CE`, `08:F6DD`, `08:F6FD`, `08:F72C` |
| Actor $46 direct page | +$02 | 1 | Mode 4 initialization latch. Zero schedules setup, then nonzero skips it. | `08:F6FF`, `08:F702`, `08:F706` |
| Actor $46 direct page | +$05 | 2 | Integer world X, used for the effect center. | `80:D213`, `08:E137` |
| Actor $46 direct page | +$08 | 2 | Integer world Y, used for the effect center. | `80:D217`, `08:E14E` |
| Actor $46 direct page | +$0A | 1 | Type 3 selector $46, doubled for the bank $80 table. | `80:D221` |
| Actor $46 direct page | +$0E | 1 | Receiver flags initialized to 2. The overlap scan rejects zero. | `08:F6DF`, `08:D7A8` |
| Actor $46 direct page | +$20 | 2 | Short collision record pointer $D5C6, bank $06. | `08:F6F0` |
| Actor $46 direct page | +$27 | 1 | Low seven bits hold HP, initially 10. Lethal damage sets bit 7. | `08:F6E9`, `08:D79C`, `08:DB28`, `08:DB36` |
| Actor $46 direct page | +$28 | 1 | Class $17 selects a relative damage row. | `08:F6E3`, `08:DAB2` |
| Actor $46 direct page | +$30 | 1 | Nonzero suppresses the receiver scan. | `08:F6E5`, `08:D7A4` |
| Actor $46 direct page | +$33 | 1 | Zero-based stage command, incremented after each service call. Seven ends the sequence. | `08:F70C`, `08:F71C`, `08:F722`, `08:F724` |
| Actor $46 direct page | +$34 | 1 | Mode 4 countdown in actor updates. Starts at 120 and reloads 2. | `08:F70A`, `08:F714`, `08:F71A` |
| Weapon slot | +$0A | 1 | Code indexed into the receiver row. A producer writes $25 after the weapon allocator succeeds. | `02:A78A`, `08:DAA0` |
| Weapon $25 | +$0C | 2 | Producer address checked by the weapon. No matching link is written to the receiver. | `02:A790`, `01:A9EA` |
| Low WRAM | $1F53 | 1 | Shared byte incremented on the teardown update. | `08:F78C` |
| Low WRAM | $09CC | 1 | Frame counter. Mask 3 permits paired effect attempts every fourth counter value. Consecutive ticks over 132 updates yield 33 qualifying ticks and 66 allocation attempts. | `08:E123`, `08:E126` |
| Bank $04 | $DE32 | 2 | Stage 7 table displacement $00AA from $DE24. | `2A:A82F` |
| Bank $06 | $F47C | 38 | Inspected weapon ID range $00..$25. All entries are $80 except $04 at $10 and $25 at $7F. | `08:DAD4`, `08:DB02` |
| Bank $06 | $B09E | 8 | Pickup weight row 1. Five positive weights sum to 256, so each of the three draws requests a pickup. | `08:E000` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC1A` | `B8 FD` | `80` | `80:FDB8` | `80:D225` | Word at $FB8E + 2 * $46 in the dispatcher's program bank. |
| `80:FDB9` | `CE F6 08` | encoded | `08:F6CE` | `80:FDB8` | Full target of the assigned type 3 bridge. |
| `08:F6D3` | `DB F6` | `08` | `08:F6DB` | `08:F6D0` | Mode 0 setup in bank $08. |
| `08:F6D5` | `F5 F6` | `08` | `08:F6F5` | `08:F6D0` | Mode 2 wait for hit in bank $08. |
| `08:F6D7` | `02 F7` | `08` | `08:F702` | `08:F6D0` | Mode 4 timed edits in bank $08. |
| `08:F6D9` | `8C F7` | `08` | `08:F78C` | `08:F6D0` | Mode 6 teardown in bank $08. |
| `08:F6EE` | `C6 D5` | `06` | `06:D5C6` | `08:F6ED` | Immediate word subsequently stored in the actor collision pointer. Bank $06 supplies centered offsets and two $30 extents. |
| `08:F6F6` | `9A D7 08` | encoded | `08:D79A` | `08:F6F5` | Weapon overlap and response. |
| `08:F711` | `87 DF 08` | encoded | `08:DF87` | `08:F710` | Shake initialization. |
| `08:F71F` | `00 A8 2A` | encoded | `2A:A800` | `08:F71E` | Stage map command with no displacement. |
| `08:F731` | `F5 DF 08` | encoded | `08:DFF5` | `08:F730` | Pickup draw 1. |
| `08:F737` | `F5 DF 08` | encoded | `08:DFF5` | `08:F736` | Pickup draw 2. |
| `08:F73D` | `F5 DF 08` | encoded | `08:DFF5` | `08:F73C` | Pickup draw 3. |
| `08:F763` | `0B E1 08` | encoded | `08:E10B` | `08:F762` | Region request 1. |
| `08:F789` | `0B E1 08` | encoded | `08:E10B` | `08:F788` | Region request 2. |
| `08:F790` | `5C DB 00` | encoded | `00:DB5C` | `08:F78F` | Slot release. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | First bank $08 special response word, indexed by the low seven bits of $80. |
| `04:DECE` | `B2 E4` | `04` | `04:E4B2` | `2A:A833` | Stage $07 command 0 on turn 120. Two columns at X=4160 and 4176, Y=4864 through 4976. |
| `04:DED0` | `C2 E4` | `04` | `04:E4C2` | `2A:A833` | Stage $07 command 1 on turn 122. Eight cells from X=4112 through 4224 at Y=5072. |
| `04:DED2` | `DB E4` | `04` | `04:E4DB` | `2A:A833` | Stage $07 command 2 on turn 124. Eight cells from X=4112 through 4224 at Y=5056. |
| `04:DED4` | `E4 E4` | `04` | `04:E4E4` | `2A:A833` | Stage $07 command 3 on turn 126. Eight cells from X=4112 through 4224 at Y=5040. |
| `04:DED6` | `ED E4` | `04` | `04:E4ED` | `2A:A833` | Stage $07 command 4 on turn 128. Eight cells from X=4112 through 4224 at Y=5024. |
| `04:DED8` | `F6 E4` | `04` | `04:E4F6` | `2A:A833` | Stage $07 command 5 on turn 130. Eight cells from X=4112 through 4224 at Y=5008. |
| `04:DEDA` | `FF E4` | `04` | `04:E4FF` | `2A:A833` | Stage $07 command 6 on turn 132. Eight cells from X=4112 through 4224 at Y=4992. |
| `08:E00F` | `2A E0` | `08` | `08:E02A` | `08:E00A` | Row 1 draw 0-59 selects ID 2 subtype 2. |
| `08:E011` | `26 E0` | `08` | `08:E026` | `08:E00A` | Row 1 draw 60-144 selects ID 2 subtype 0. |
| `08:E013` | `21 E0` | `08` | `08:E021` | `08:E00A` | Row 1 draw 145-194 selects ID 1 subtype 1. |
| `08:E015` | `1D E0` | `08` | `08:E01D` | `08:E00A` | Row 1 draw 195-239 selects ID 1 subtype 0. |
| `08:E017` | `2F E0` | `08` | `08:E02F` | `08:E00A` | Row 1 draw 240-255 selects ID 4. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C1

Normal type 3 actor scan and width setup.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18
80:D1C6  16   8   TCD               ; D selects a slot beginning at $0D18.
80:D1C7  16   8   SEP #$30          ; Enter actor processing with eight-bit A and indexes.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip free slots.
80:D1CD   8   8   JSR $D211
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; A nonzero global selects another continuation.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Normal stride $40, exclusive limit $10D8.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Index the bank $80 actor table.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Remove transient bit 7 of the receiver flags.
80:D221   8   8   LDA $0A           ; Object selector $46.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Byte offset $8C selects the word at $80:FC1A.
```

### 80:FDB8

Bridge from the common actor dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:FDB8   8   8   JSL $08F6CE       ; Long call with the current actor in D.
80:FDBC   8   8   RTS               ; Return to the pool scan after the actor returns long.
```

### 08:F6CE

Select an even mode directly with eight-bit indexes.

```asm
; Source    M   X   Instruction       Interpretation
08:F6CE   8   8   LDX $01           ; Already a byte displacement.
08:F6D0   8   8   JMP ($F6D3,X)     ; Four bank $08 words. No bounds check here.
```

### 08:F6DB

Mode 0 installs a stationary weapon receiver.

```asm
; Source    M   X   Instruction       Interpretation
08:F6DB   8   8   LDA #$02
08:F6DD   8   8   STA $01           ; Wait from the next update.
08:F6DF   8   8   STA $0E           ; Enable receiver with value 2.
08:F6E1   8   8   LDA #$17
08:F6E3   8   8   STA $28           ; Response class $17.
08:F6E5   8   8   STZ $30           ; Open the hit gate.
08:F6E7   8   8   LDA #$0A
08:F6E9   8   8   STA $27           ; Ten HP.
08:F6EB   8   8   REP #$20
08:F6ED  16   8   LDA #$D5C6
08:F6F0  16   8   STA $20           ; Store the 16-bit collision record address under the bank $06 data convention.
08:F6F2  16   8   SEP #$20
08:F6F4   8   8   RTL               ; No hit scan during setup.
```

### 08:F6F5

Mode 2 checks the common weapon result.

```asm
; Source    M   X   Instruction       Interpretation
08:F6F5   8   8   JSL $08D79A       ; Scan weapon slots. A and indexes return eight-bit.
08:F6F9   8   8   BEQ $08:F701      ; A zero result, including deflection, keeps the actor waiting.
08:F6FB   8   8   LDA #$04
08:F6FD   8   8   STA $01           ; Any nonzero result schedules mode 4.
08:F6FF   8   8   STZ $02           ; Reset the one-time entry latch.
08:F701   8   8   RTL
```

### 08:F702

Mode 4 counts down to seven edits and the pickup rolls.

```asm
; Source    M   X   Instruction       Interpretation
08:F702   8   8   LDX $02
08:F704   8   8   BNE $08:F714      ; Bypass setup on later calls.
08:F706   8   8   INC $02
08:F708   8   8   LDA #$78
08:F70A   8   8   STA $34           ; Load 120 ticks.
08:F70C   8   8   STZ $33           ; Start at command 0.
08:F70E   8   8   LDA #$78
08:F710   8   8   JSL $08DF87       ; Start horizontal shake with the same duration.
08:F714   8   8   DEC $34           ; Even the setup call decrements the counter.
08:F716   8   8   BNE $08:F740      ; Between edits, go directly to the effect requests.
08:F718   8   8   LDA #$02
08:F71A   8   8   STA $34           ; Reload two ticks.
08:F71C   8   8   LDA $33
08:F71E   8   8   JSL $2AA800       ; Pass the current command in A. The stage selects the command list.
08:F722   8   8   INC $33           ; Increment only after the map service returns.
08:F724   8   8   LDA $33
08:F726   8   8   CMP #$07
08:F728   8   8   BCC $08:F740      ; Issue commands 0 through 6 on turns 120, 122, 124, 126, 128, 130 and 132.
08:F72A   8   8   LDA #$06
08:F72C   8   8   STA $01           ; Schedule teardown for the next call.
08:F72E   8   8   LDA #$01
08:F730   8   8   JSL $08DFF5       ; First row 1 pickup roll.
08:F734   8   8   LDA #$01
08:F736   8   8   JSL $08DFF5       ; Second draw with a fresh selector.
08:F73A   8   8   LDA #$01
08:F73C   8   8   JSL $08DFF5       ; Third draw, then continue through both effect requests.
```

### 08:F740

Mode 4 makes two region effect requests per turn.

```asm
; Source    M   X   Instruction       Interpretation
08:F740   8   8   REP #$20
08:F742  16   8   LDA #$FFE0
08:F745  16   8   STA $0000         ; Left edge minus 32.
08:F748  16   8   LDA #$FFE0
08:F74B  16   8   STA $0002         ; Top edge minus 32.
08:F74E  16   8   LDA #$003F
08:F751  16   8   STA $0004         ; X draw mask $003F.
08:F754  16   8   LDA #$003F
08:F757  16   8   STA $0006         ; Y draw mask $003F.
08:F75A  16   8   LDA #$0003
08:F75D  16   8   STA $0008         ; The frame counter must have both low bits clear to allocate.
08:F760  16   8   SEP #$20
08:F762   8   8   JSL $08E10B       ; First request consumes shared scratch.
08:F766   8   8   REP #$20
08:F768  16   8   LDA #$FFE0
08:F76B  16   8   STA $0000         ; Rebuild the entire argument set.
08:F76E  16   8   LDA #$FFE0
08:F771  16   8   STA $0002
08:F774  16   8   LDA #$003F
08:F777  16   8   STA $0004
08:F77A  16   8   LDA #$003F
08:F77D  16   8   STA $0006
08:F780  16   8   LDA #$0003
08:F783  16   8   STA $0008
08:F786  16   8   SEP #$20
08:F788   8   8   JML $08E10B       ; Tail call for a second request, including on the final edit.
```

### 08:F78C

Mode 6 signals completion before deactivation.

```asm
; Source    M   X   Instruction       Interpretation
08:F78C   8   8   INC $1F53         ; Increment the shared byte once.
08:F78F   8   8   JML $00DB5C       ; Use the direct clear path at $00:DB5C.
```

### 00:DB5C

Clear the actor header and flag words.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear active byte and mode.
00:DB60  16   8   STZ $02           ; Clear submode pair.
00:DB62  16   8   STZ $0E           ; Clear flag pair.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 08:D79A

Receiver and weapon gates on the wait path.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0      ; Reject zero low-seven-bit HP.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Skip a blocked receiver.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Skip if flags are zero.
08:D7AC   8  16   LDX #$10D8        ; First weapon slot with sixteen-bit X.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip a blocked weapon.
08:D7BB   8  16   JSL $08D865
08:D7BF   8  16   BCC $08:D7C4      ; Continue on failed overlap.
08:D7C1   8  16   JMP $DA9B         ; Process the first accepted overlap.
```

### 08:D7C4

Advance the weapon cursor or return zero.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Stride $40 up to, excluding, $1318.
08:D7D0  16  16   SEP #$30
08:D7D2   8   8   LDA #$00          ; Return A=0 with Z set.
08:D7D4   8   8   RTL
```

### 08:DA9B

Select a response from the receiver class and weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000         ; Zero-extended weapon selector.
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Both damaging codes here skip the special case for ID 7.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Class $17 indexes $06:F3D2. Its word $00D8 is relative to $F3A4.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the weapon ID in bytes.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005         ; Clear the secondary flag.
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Default primary result 1.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
```

### 08:DAD4

Separate ordinary damage from special responses.

```asm
; Source    M   X   Instruction       Interpretation
08:DAD4   8  16   LDA $F3A4,Y       ; Row at $06:F47C. Of IDs $00 through $25, only $04 and $25 lack bit 7.
08:DAD7   8  16   BPL $08:DAE7      ; Positive $10 and $7F responses take the normal damage path.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; All other examined codes yield $80 and select offset zero.
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38
```

### 08:DB7D

Special response zero redirects the weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Set weapon mode 4.
08:DB85   8  16   STZ $0002,X
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96
08:DB93   8  16   INC $0030,X       ; Block the weapon except on the two bypasses.
08:DB96   8  16   STZ $0004         ; Clear primary result so actor $46 stays in mode 2.
08:DB99   8  16   INC $0005         ; Raise the separate secondary flag.
```

### 08:DAFD

Subtract ordinary damage from the low HP bits.

```asm
; Source    M   X   Instruction       Interpretation
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; At 10 HP both 16 and 127 damage leave a negative difference.
08:DB05   8  16   BMI $08:DB28      ; Take the lethal branch.
08:DB07   8  16   BEQ $08:DB28      ; Exact depletion also qualifies.
```

### 08:DB28

Lethal response for the two damaging codes.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Zero receiver HP.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Report $FF in the primary result.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set weapon mode 6.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Mark the receiver HP high bit.
```

### 08:DB70

Restore the response flags saved at $08:DB54.

```asm
; Source    M   X   Instruction       Interpretation
08:DB70  16  16   SEP #$30
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77      ; Secondary flag controls overflow.
08:DB75   8   8   SEP #$40
08:DB77   8   8   PLA               ; Final pull restores the primary result and sets Z tested by $08:F6F9.
08:DB78   8   8   RTL
```

### 02:A77F

A producer of weapon ID $25.

```asm
; Source    M   X   Instruction       Interpretation
02:A77F   8   8   JSL $00DB02       ; The call from $02:A3F5 requests a weapon slot through $00:DB02.
```

### 02:A783

Bind the allocated weapon to its producer.

```asm
; Source    M   X   Instruction       Interpretation
02:A783   8  16   BNE $02:A793      ; On failure skip all writes. The allocator returns 8-bit A and 16-bit X.
02:A785   8  16   INC $0000,X
02:A788   8  16   LDA #$25
02:A78A   8  16   STA $000A,X       ; Weapon selector $25.
02:A78D   8  16   REP #$20
02:A78F  16  16   TDC
02:A790  16  16   STA $000C,X       ; Copy D to the weapon owner link. This is separate from actor $46.
02:A793  16  16   SEP #$30
```

### 01:A9E8

Weapon $25 checks its own owner.

```asm
; Source    M   X   Instruction       Interpretation
01:A9E8   8   8   REP #$30
01:A9EA  16  16   LDX $0C           ; Load the producer address.
01:A9EC  16  16   LDA $0000,X
01:A9EF  16  16   AND #$00FF
01:A9F2  16  16   BNE $01:A9F8      ; A live owner keeps the link usable.
01:A9F4  16  16   JML $00DB67       ; Otherwise release this weapon.
```

### 2A:A800

Remove caller displacement before applying a map command.

```asm
; Source    M   X   Instruction       Interpretation
2A:A800   8   8   PHP
2A:A801   8   8   SEP #$30
2A:A803   8   8   STZ $002C         ; Clear both displacement words.
2A:A806   8   8   STZ $002D
2A:A809   8   8   STZ $002E
2A:A80C   8   8   STZ $002F
2A:A80F   8   8   BRA $2A:A814      ; A still contains the command index.
```

### 2A:A814

Resolve the stage and command tables.

```asm
; Source    M   X   Instruction       Interpretation
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A             ; Double the command ID.
2A:A819   8   8   TAY
2A:A81A   8   8   PHD
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Set DBR to $04.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; Move D to zero.
2A:A824   8   8   REP #$31
2A:A826  16  16   LDA $1FAD
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; Stage 7 contributes the byte displacement $00AA.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Read one word at $04:DECE + twice the command.
2A:A836  16  16   STA $20           ; Store the command pointer in scratch.
```

### 2A:A84E

Select the foreground path.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A
2A:A84F  16  16   BCS $2A:A860      ; Each header is 1. Keep the default zero layer offset.
```

### 2A:A873

Interpret the command control byte.

```asm
; Source    M   X   Instruction       Interpretation
2A:A873  16  16   LDA ($20),Y
2A:A875  16  16   AND #$007F
2A:A878  16  16   BEQ $2A:A8EB      ; End on a zero masked value.
2A:A87A  16  16   LSR A             ; Controls $91 and $90 each request eight cells.
2A:A87B  16  16   BCC $2A:A886      ; Even selects horizontal progression.
2A:A87D  16  16   LDX #$0001
2A:A880  16  16   INC $1FE6
2A:A883  16  16   INC $1FE6         ; Odd advances the coordinate selector to Y.
2A:A886  16  16   STX $08
2A:A888  16  16   STA $0A           ; Store the count.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4         ; Keep the orientation and high mode bit.
```

### 2A:A8A5

Resolve the command-relative source word.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8A5  16  16   LDA ($20),Y
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; Add the current command base.
2A:A8AA  16  16   STA $24           ; Commands 0 and 2 through 6 share $04:E508. Command 1 uses $04:E4CB.
```

### 2A:A8C2

Write each foreground cell then advance the selected coordinate.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8C2  16  16   LDA ($24)
2A:A8C4  16  16   STA $7E2800,X     ; Commit the map word.
2A:A8C8  16  16   JSR $A8EF         ; Check refresh after the write.
2A:A8CB  16  16   INC $24
2A:A8CD  16  16   INC $24
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6         ; Select the advancing coordinate.
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010
2A:A8D9  16  16   STA $00,X         ; Add 16 world units.
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A
2A:A8DE  16  16   BNE $2A:A8AE      ; Repeat for the remaining cells.
```

### 08:DFF5

Each row 1 pickup request uses one weighted draw.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A
08:DFF9   8   8   TAX
08:DFFA   8   8   JSL $08CB42       ; One new random byte per invocation.
08:DFFE   8   8   INX
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; Subtract row weights until borrow.
08:E003   8   8   BCS $08:DFFE      ; Continue while the byte covers the bucket.
08:E005   8   8   TXA
08:E006   8   8   AND #$07
08:E008   8   8   ASL A
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Select one of the five nonempty buckets. Each needs a free pickup slot.
```

### 08:E123

Frame-gated effect coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:E123   8   8   LDA $09CC
08:E126   8   8   BIT $0008
08:E129   8   8   BNE $08:E165      ; No allocation if either low frame bit is set. The earlier $08:E115 can also consume RNG on a multiple of 16.
08:E12B   8   8   REP #$20
08:E12D  16   8   JSL $08CB42
08:E131  16   8   AND $0004         ; Mask the X draw to 0..63.
08:E134  16   8   STA $0004
08:E137  16   8   LDA $05
08:E139  16   8   CLC
08:E13A  16   8   ADC $0000
08:E13D  16   8   CLC
08:E13E  16   8   ADC $0004
08:E141  16   8   STA $0000         ; World X + draw - 32.
08:E144  16   8   JSL $08CB42
08:E148  16   8   AND $0006         ; Mask a separate Y draw.
08:E14B  16   8   STA $0006
08:E14E  16   8   LDA $08
08:E150  16   8   CLC
08:E151  16   8   ADC $0002
08:E154  16   8   CLC
08:E155  16   8   ADC $0006
08:E158  16   8   STA $0002         ; World Y + draw - 32.
08:E15B  16   8   LDA #$0508
08:E15E  16   8   STA $0004
08:E161  16   8   JSL $08E0BE       ; Ask $08:E0BE to allocate effect ID 2, subtype 5, parameter 8. Pool failure can skip creation.
08:E165  16   8   PLP
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `docs/levels/x2-open-event-audit.md`
- `docs/parity/native-code/x2/x2-event-1b.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-gator-scroll.md`
- `docs/enemies/native/cannon-driver-validation.md`

## Open questions

- Static review only. Confirm which weapon owners reach this placement, which update first qualifies for the frame mask, and how slot pressure affects each allocation in a live run.
- No verified object name, terrain material, downstream interpretation of $1F53 or XSharp runtime parity. Native event 74 is a separate marker at (4176,5060). Proximity alone does not identify it as a child or reward.
