# X3 — Godkarmachine ascent effects and release conditions

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The $F527 directory entry $1A is a linked effect on Godkarmachine, not a stage actor. None of the fifteen streams contains a type 1 placement for it. The stage $0A introduction is type 3 ID $45, row 127 at (5808,1920). The handoff at $07:8C93 requests combat ID $5D. Its cannon sequence can allocate up to three $20-byte effects on entry to an ascent. Each attempt uses the first free slot. The requested byte offsets are 4, 2 and 0 in that order, giving X offsets +48, +20 and -24. Failure stops the remaining attempts without cancelling ascent. The first effect visit sets a script and returns. Later visits copy integer coordinates from the owner and add 60 to Y. The child computes position before testing the globally published boss mode and phase. It survives the charge and disappears on the transition to descent or defeat, provided the ordinary visits run. GodkarmachineControl uses a 20-update aim and an 80-update rise budget. The native aim countdown changes phase and leaves the height comparison to the next phase visit. The native recovery path for an additional volley also goes directly to that height decision. The active range check accepts signed player Y minus owner Y from -32 through +31. The managed absolute difference check excludes -32. For owner Y 138 and player Y 106 the native gate accepts immediately while the managed rise can move one pixel first. The outcome depends on the actual coordinate inputs and scheduling.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small effect, direct page $1818 + index * $20 | +$00 | 1 | Activity. The producer increments this from zero, so the restricted pass skips its state. | `05:9370`, `80:DB34` |
| Small effect, direct page $1818 + index * $20 | +$01 | 1 | Raw effect mode, zero on a vacant pair, then two. | `01:F493`, `01:F49E` |
| Small effect, direct page $1818 + index * $20 | +$05 | 2 | Integer X of the current effect. | `01:F4B7` |
| Small effect, direct page $1818 + index * $20 | +$08 | 2 | Integer Y of the current effect. | `01:F4C0` |
| Small effect, direct page $1818 + index * $20 | +$0A | 1 | Directory selector $1A. | `05:9375`, `80:DB17`, `80:DB3E` |
| Small effect, direct page $1818 + index * $20 | +$0B | 1 | Raw displacement 4, 2 or 0. | `05:938C` |
| Small effect, direct page $1818 + index * $20 | +$0B | 2 | Word read, masked to four low bits, leaving the next byte irrelevant. | `01:F4A8`, `01:F4AA` |
| Small effect, direct page $1818 + index * $20 | +$11 | 1 | Flags derived from the parent. | `05:9386` |
| Small effect, direct page $1818 + index * $20 | +$16 | 1 | Copied script-set byte. | `05:937A` |
| Small effect, direct page $1818 + index * $20 | +$18 | 1 | Cleared resource index. | `05:937D` |
| Small effect, direct page $1818 + index * $20 | +$1E | 2 | Direct-page address of the spawning boss. | `05:9392`, `01:F4AE` |
| Combat owner, direct page of type 3 ID $5D | +$01 | 1 | Current mode, 4 for defeat. | `05:8FDD`, `05:8FC7` |
| Combat owner, direct page of type 3 ID $5D | +$02 | 1 | Current action, 2 for cannon. | `05:8F96`, `05:8FE2` |
| Combat owner, direct page of type 3 ID $5D | +$03 | 1 | Selected phase offset, published globally. | `05:9020`, `05:907D`, `05:8FE7` |
| Combat owner, direct page of type 3 ID $5D | +$05 | 2 | Owner integer X accessed through the link. | `01:F4B0` |
| Combat owner, direct page of type 3 ID $5D | +$08 | 2 | Owner integer Y sampled by both the child and the range check. | `01:F4B9`, `02:DACA` |
| Combat owner, direct page of type 3 ID $5D | +$08 | 1 | Owner Y low byte used separately for ascent selection and movement. | `05:905E`, `05:90AE` |
| Combat owner, direct page of type 3 ID $5D | +$1E | 1 | Vertical acceleration initialized for the fall. | `05:908B` |
| Combat owner, direct page of type 3 ID $5D | +$35 | 1 | Remaining volley count from one through four. | `05:903C`, `05:912A` |
| Combat owner, direct page of type 3 ID $5D | +$36 | 1 | One-shot release latch. | `05:909C`, `05:90C3` |
| Combat owner, direct page of type 3 ID $5D | +$39 | 1 | Aim countdown or remaining rise budget. | `05:9044`, `05:9050`, `05:9079`, `05:90B0` |
| Combat owner, direct page of type 3 ID $5D | +$3A | 1 | Descending effect index. | `05:9368`, `05:9389`, `05:9397` |
| Combat owner, direct page of type 3 ID $5D | +$3B | 1 | Marks a shot without ascent. | `05:9058`, `05:9066` |
| Low RAM | $1F54 | 1 | Published boss mode. | `05:8FDF`, `01:F4C4` |
| Low RAM | $1F55 | 1 | Published action, unused by this child. | `05:8FE4` |
| Low RAM | $1F56 | 1 | Published phase. | `05:8FE9`, `01:F4CB` |
| Low RAM | $09E0 | 2 | Player Y integer. | `02:DAC6` |
| Low RAM | $09E0 | 1 | Only the low byte participates in deciding whether to try ascent. | `05:905B` |
| ROM data bank $06 | $D9F4 | 6 | Three little-endian signed X offsets, -24, +20 and +48, read in reverse order during a complete batch. | `01:F4B4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F55B` | `31 F6` | `80` | `80:F631` | `80:DB1B` | Ordinary small-effect directory at $F527. ID $1A gives offset $34. |
| `80:F55B` | `31 F6` | `80` | `80:F631` | `80:DB42` | Restricted pass uses the same directory and displacement. |
| `80:FAE9` | `D8 FC` | `80` | `80:FCD8` | `80:DD24` | Enemy directory ID $5D selects the combat actor. |
| `05:8E1B` | `8E 8F` | `05` | `05:8F8E` | `05:8E16` | Mode 2 selects the active owner. |
| `01:F498` | `9C F4` | `01` | `01:F49C` | `01:F495` | Offset $00. Initialize. |
| `01:F49A` | `A6 F4` | `01` | `01:F4A6` | `01:F495` | Offset $02. Follow and check published mode and phase. |
| `05:8FF4` | `FC 8F` | `05` | `05:8FFC` | `05:8F98` | Offset $00. Idle countdown. |
| `05:8FF6` | `20 90` | `05` | `05:9020` | `05:8F98` | Offset $02. Cannon. |
| `05:8FF8` | `55 91` | `05` | `05:9155` | `05:8F98` | Offset $04. Hands. |
| `05:8FFA` | `C8 91` | `05` | `05:91C8` | `05:8F98` | Offset $06. Orb pair. |
| `05:9025` | `35 90` | `05` | `05:9035` | `05:9022` | Offset $00. Prepare. |
| `05:9027` | `50 90` | `05` | `05:9050` | `05:9022` | Offset $02. Wait. |
| `05:9029` | `5B 90` | `05` | `05:905B` | `05:9022` | Offset $04. Height decision. |
| `05:902B` | `90 90` | `05` | `05:9090` | `05:9022` | Offset $06. Rise. |
| `05:902D` | `B9 90` | `05` | `05:90B9` | `05:9022` | Offset $08. Fire. |
| `05:902F` | `DE 90` | `05` | `05:90DE` | `05:9022` | Offset $0A. Drop. |
| `05:9031` | `26 91` | `05` | `05:9126` | `05:9022` | Offset $0C. Recover. |
| `05:9033` | `44 91` | `05` | `05:9144` | `05:9022` | Offset $0E. Close. |
| `01:F4B5` | `F4 D9` | `06` | `06:D9F4` | `01:F4B4` | Read signed displacement in data bank $06. No owner facing test occurs here. |
| `80:F632` | `93 F4 01` | encoded | `01:F493` | `80:F631` | Long call to the two-state effect handler. |
| `01:F4A3` | `67 B9 04` | encoded | `04:B967` | `01:F4A2` | Tail-call the script setter with selector 14. This visit does not copy owner position. |
| `01:F4D3` | `36 D6 02` | encoded | `02:D636` | `01:F4D2` | A retained record submits before the script tick. |
| `01:F4D7` | `4A B9 04` | encoded | `04:B94A` | `01:F4D6` | Advance the effect script even after a draw-window miss. |
| `01:F4DB` | `28 D9 02` | encoded | `02:D928` | `01:F4DA` | Release this record without testing or modifying its owner. |
| `07:8C9E` | `A7 D8 02` | encoded | `02:D8A7` | `07:8C9D` | Try to reserve a $40-byte enemy record. |
| `07:8CAE` | `28 D9 02` | encoded | `02:D928` | `07:8CAD` | Release the intro actor following successful creation. |
| `80:FCD9` | `14 8E 05` | encoded | `05:8E14` | `80:FCD8` | Call the boss acting as the source of these three effect requests. |
| `05:8FA0` | `74 CB 04` | encoded | `04:CB74` | `05:8F9F` | Resolve weapon contact after the selected action. |
| `05:8FAC` | `31 CB 04` | encoded | `04:CB31` | `05:8FAB` | Check the player before publishing. |
| `05:9047` | `A9 92` | `05` | `05:92A9` | `05:9046` | Request the separate cannon projectile. |
| `05:908E` | `64 93` | `05` | `05:9364` | `05:908D` | Tail-call the three-effect producer. Failure cannot undo the phase change. |
| `05:9093` | `B8 DA 02` | encoded | `02:DAB8` | `05:9092` | Check the full integer Y displacement with a biased unsigned comparison. |
| `05:90C6` | `BB 92` | `05` | `05:92BB` | `05:90C5` | Attempt the wave once. |
| `05:936B` | `59 D8 02` | encoded | `02:D859` | `05:936A` | Search for a free small-effect record again on every attempt. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DA16

Select an effect pass after the ordinary enemy update.

```asm
; Source    M   X   Instruction       Interpretation
80:DA16   8   8   LDX $1F29         ; Read the small-effect restriction byte.
80:DA19   8   8   BEQ $80:DA20
80:DA1B   8   8   JSR $DB2C         ; A nonzero restriction uses the alternate pass.
80:DA1E   8   8   BRA $80:DA23
```

### 80:DA20

Ordinary pass processes each occupied record.

```asm
; Source    M   X   Instruction       Interpretation
80:DA20   8   8   JSR $DB07         ; Ordinary pass processes each occupied record.
```

### 80:DB07

Ordinary pass over forty small-effect records.

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818        ; Start at $1818.
80:DB0C  16   8   TCD
80:DB0D  16   8   SEP #$30          ; Select byte A and byte indices for dispatch.
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; Skip vacant entries.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear bit 7 of previous submission.
80:DB17   8   8   LDA $0A           ; Read the effect ID.
80:DB19   8   8   ASL A             ; Double $1A for word displacement $34.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Dispatch through the program-bank directory.
80:DB1E   8   8   REP #$21
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020        ; Move by $20 bytes.
80:DB24  16   8   CMP #$1D18        ; End before $1D18.
80:DB27  16   8   BCC $80:DB0C
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:DB2C

The restricted scheduler uses the same directory for negative activity bytes only.

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818        ; Use the same base as the ordinary scan.
80:DB31  16   8   TCD
80:DB32  16   8   SEP #$30
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F
80:DB38   8   8   BPL $80:DB47      ; Nonnegative active records take a conditional resubmission path.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E
80:DB3E   8   8   LDA $0A           ; Read the effect ID on eligible records.
80:DB40   8   8   ASL A
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Index the same word table in bank $80.
80:DB45   8   8   BRA $80:DB4F      ; Rejoin the advance.
```

### 80:DB47

Read the last submission byte for a nonnegative active record.

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E           ; Read the last submission byte for a nonnegative active record.
80:DB49   8   8   BPL $80:DB4F      ; A clear sign bit suppresses even the resubmission.
80:DB4B   8   8   JSL $02D636       ; Resubmit without running the child state.
80:DB4F   8   8   REP #$21
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020        ; Use the same 32-byte stride.
80:DB55  16   8   CMP #$1D18
80:DB58  16   8   BCC $80:DB31
80:DB5A  16   8   SEP #$30
80:DB5C   8   8   RTS
```

### 80:F631

Small-effect $1A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F631   8   8   JSL $01F493       ; Long call to the two-state effect handler.
80:F635   8   8   RTS               ; Return to either effect loop.
```

### 01:F493

Index the two mode words without doubling again.

```asm
; Source    M   X   Instruction       Interpretation
01:F493   8   8   LDX $01           ; Load the effect mode directly.
01:F495   8   8   JMP ($F498,X)     ; Select the initializer or position follower.
```

### 01:F49C

Initialize the child, then on later visits sample coordinates and decide whether to release.

```asm
; Source    M   X   Instruction       Interpretation
01:F49C   8   8   LDA #$02
01:F49E   8   8   STA $01           ; Set active mode 2.
01:F4A0   8   8   LDA #$0E
01:F4A2   8   8   JML $04B967       ; Tail-call the script setter with selector 14. This visit does not copy owner position.
```

### 01:F4A6

Widen A and both indices for word coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:F4A6   8   8   REP #$30          ; Widen A and both indices for word coordinates.
01:F4A8  16  16   LDA $0B
01:F4AA  16  16   AND #$000F        ; Ignore the adjacent byte and upper parameter bits.
01:F4AD  16  16   TAY               ; The masked nibble is already a byte displacement, not an element number.
01:F4AE  16  16   LDX $1E           ; Read the raw owner address supplied at allocation.
01:F4B0  16  16   LDA $0005,X       ; Read integer X even if the global defeat flag is already set.
01:F4B3  16  16   CLC
01:F4B4  16  16   ADC $D9F4,Y       ; Read signed displacement in data bank $06. No owner facing test occurs here.
01:F4B7  16  16   STA $05           ; Write integer X only.
01:F4B9  16  16   LDA $0008,X       ; Read the owner's current Y.
01:F4BC  16  16   CLC
01:F4BD  16  16   ADC #$003C        ; Add 60 pixels.
01:F4C0  16  16   STA $08           ; Write integer Y only.
01:F4C2  16  16   SEP #$30
01:F4C4   8   8   LDA $1F54         ; Read the global mode rather than a field on the linked record.
01:F4C7   8   8   CMP #$04
01:F4C9   8   8   BEQ $01:F4DA      ; Only exact mode 4 takes the immediate release branch.
01:F4CB   8   8   LDA $1F56         ; The second gate reads global phase, skipping the action byte at $1F55.
01:F4CE   8   8   CMP #$0A
01:F4D0   8   8   BPL $01:F4DA      ; BPL after byte CMP rejects phases $0A through $89. The observed phase offsets run only to $0E.
01:F4D2   8   8   JSL $02D636       ; A retained record submits before the script tick.
01:F4D6   8   8   JML $04B94A       ; Advance the effect script even after a draw-window miss.
```

### 01:F4DA

Release this record without testing or modifying its owner.

```asm
; Source    M   X   Instruction       Interpretation
01:F4DA   8   8   JML $02D928       ; Release this record without testing or modifying its owner.
```

### 07:8C93

The introduction hands off to a distinct combat actor.

```asm
; Source    M   X   Instruction       Interpretation
07:8C93   8   8   LDA $7FCD90       ; Read the low byte at $7F:CD90.
07:8C97   8   8   CMP #$03
07:8C99   8   8   BNE $07:8CB1      ; Wait for value 3.
07:8C9B   8   8   REP #$10
07:8C9D   8  16   JSL $02D8A7       ; Try to reserve a $40-byte enemy record.
07:8CA1   8  16   BNE $07:8CB1      ; An unsuccessful attempt skips both the spawn and the intro release.
07:8CA3   8  16   INC $0000,X
07:8CA6   8  16   LDA #$5D
07:8CA8   8  16   STA $000A,X       ; Set enemy ID $5D, separate from the stage placement ID.
07:8CAB   8  16   SEP #$10
07:8CAD   8   8   JML $02D928       ; Release the intro actor following successful creation.
```

### 07:8CB1

Restore byte indices on the waiting path.

```asm
; Source    M   X   Instruction       Interpretation
07:8CB1   8   8   SEP #$10          ; Restore byte indices on the waiting path.
07:8CB3   8   8   RTL
```

### 80:DD20

Enemy selector $5D uses the ordinary type 3 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Double the ID into a word displacement.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; $FA2F plus $BA gives $FAE9.
```

### 80:FCD8

Combat owner bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCD8   8   8   JSL $058E14       ; Call the boss acting as the source of these three effect requests.
80:FCDC   8   8   RTS
```

### 05:8E14

Select the combat owner mode in bank $05.

```asm
; Source    M   X   Instruction       Interpretation
05:8E14   8   8   LDX $01
05:8E16   8   8   JMP ($8E19,X)     ; Active mode 2 selects the normal action and publication code.
```

### 05:8F8E

The parent acts, resolves contact and publishes its final bytes.

```asm
; Source    M   X   Instruction       Interpretation
05:8F8E   8   8   JSL $04D8D5
05:8F92   8   8   JSL $02DF64
05:8F96   8   8   LDX $02           ; Load the raw action offset.
05:8F98   8   8   JSR ($8FF4,X)     ; Use one of four program-bank words.
05:8F9B   8   8   JSL $02D636
05:8F9F   8   8   JSL $04CB74       ; Resolve weapon contact after the selected action.
05:8FA3   8   8   BMI $05:8FC5      ; A negative result chooses defeat before publication.
05:8FA5   8   8   BNE $05:8FB1
05:8FA7   8   8   LDA $27
05:8FA9   8   8   BEQ $05:8FC5      ; The zero-HP path also chooses defeat.
05:8FAB   8   8   JSL $04CB31       ; Check the player before publishing.
05:8FAF   8   8   BRA $05:8FDD
```

### 05:8FB1

Handle a nonlethal hit.

```asm
; Source    M   X   Instruction       Interpretation
05:8FB1   8   8   LDA #$21          ; Handle a nonlethal hit.
05:8FB3   8   8   JSL $018000
05:8FB7   8   8   LDA #$3C
05:8FB9   8   8   STA $37           ; Start the contact timer.
05:8FBB   8   8   LDA #$01
05:8FBD   8   8   STA $28
05:8FBF   8   8   LDA #$0E
05:8FC1   8   8   TRB $11
05:8FC3   8   8   BRA $05:8FDD      ; Preserve normal mode and publish.
```

### 05:8FC5

Defeat writes mode 4.

```asm
; Source    M   X   Instruction       Interpretation
05:8FC5   8   8   LDA #$04          ; Defeat writes mode 4.
05:8FC7   8   8   STA $01
05:8FC9   8   8   STZ $02
05:8FCB   8   8   STZ $03           ; Also clear the phase. The separate mode check still releases the effects.
05:8FCD   8   8   STZ $3A
05:8FCF   8   8   STZ $34
05:8FD1   8   8   LDY #$01
05:8FD3   8   8   LDA #$F6
05:8FD5   8   8   JSL $00856D
05:8FD9   8   8   JSL $04D1CA
05:8FDD   8   8   LDA $01           ; Read current mode after contact resolution.
05:8FDF   8   8   STA $1F54         ; Publish it to the first gate.
05:8FE2   8   8   LDA $02
05:8FE4   8   8   STA $1F55         ; Publish the main action. The linked effect ignores this middle byte.
05:8FE7   8   8   LDA $03
05:8FE9   8   8   STA $1F56         ; Publish the phase, including changes made on this visit.
05:8FEC   8   8   JSL $04B94A       ; Advance the body script after publishing.
05:8FF0   8   8   JML $04BCA2       ; Finish through the shared update.
```

### 05:8FFC

Select the cannon only on the lower player column and one random outcome.

```asm
; Source    M   X   Instruction       Interpretation
05:8FFC   8   8   DEC $39
05:8FFE   8   8   BNE $05:900D      ; Wait for idle countdown zero.
05:9000   8   8   STZ $03           ; Clear the phase before selecting a new action.
05:9002   8   8   LDA $09DD         ; Read only the player X low byte.
05:9005   8   8   CMP #$A0
05:9007   8   8   BCC $05:900E      ; A value below 160 permits the random choice.
05:9009   8   8   LDA #$06
05:900B   8   8   STA $02           ; At least 160 selects the other action at offset six.
05:900D   8   8   RTS
```

### 05:900E

Draw a decision only below the column threshold.

```asm
; Source    M   X   Instruction       Interpretation
05:900E   8   8   JSL $04BE35       ; Draw a decision only below the column threshold.
05:9012   8   8   AND #$01
05:9014   8   8   BEQ $05:901B      ; A zero low bit selects the cannon.
05:9016   8   8   LDA #$04
05:9018   8   8   STA $02           ; A set bit selects action four.
05:901A   8   8   RTS
```

### 05:901B

Choose action two for the cannon path.

```asm
; Source    M   X   Instruction       Interpretation
05:901B   8   8   LDA #$02          ; Choose action two for the cannon path.
05:901D   8   8   STA $02
05:901F   8   8   RTS
```

### 05:9020

Read its phase byte.

```asm
; Source    M   X   Instruction       Interpretation
05:9020   8   8   LDX $03           ; Read its phase byte.
05:9022   8   8   JMP ($9025,X)     ; Eight word targets define the cannon cycle.
```

### 05:9035

Choose volley count and move from aim to the height decision.

```asm
; Source    M   X   Instruction       Interpretation
05:9035   8   8   JSL $04BE35       ; Choose a fresh random value for the number of volleys.
05:9039   8   8   AND #$03
05:903B   8   8   INC A             ; Convert two bits into 1 through 4.
05:903C   8   8   STA $35
05:903E   8   8   LDA #$02
05:9040   8   8   STA $03
05:9042   8   8   LDA #$14
05:9044   8   8   STA $39           ; Set the initial aim timer to 20.
05:9046   8   8   JSR $92A9         ; Request the separate cannon projectile.
05:9049   8   8   LDA #$02
05:904B   8   8   JSL $04B967       ; Choose the aim script.
05:904F   8   8   RTS
```

### 05:9050

Each countdown visit decrements before testing.

```asm
; Source    M   X   Instruction       Interpretation
05:9050   8   8   DEC $39           ; Each countdown visit decrements before testing.
05:9052   8   8   BNE $05:905A
05:9054   8   8   LDA #$04
05:9056   8   8   STA $03           ; At zero schedule phase 4 without doing the height test yet.
05:9058   8   8   STZ $3B           ; Clear stationary-shot state.
05:905A   8   8   RTS
```

### 05:905B

Later compare only the low bytes of player and owner Y.

```asm
; Source    M   X   Instruction       Interpretation
05:905B   8   8   LDA $09E0         ; Later compare only the low bytes of player and owner Y.
05:905E   8   8   CMP $08
05:9060   8   8   BCC $05:9077      ; Unsigned player Y low byte below owner Y low byte enters the rise setup.
05:9062   8   8   LDA #$08
05:9064   8   8   STA $03           ; The other case starts stationary charging without effect allocation.
05:9066   8   8   STA $3B           ; Mark the stationary route as nonzero.
05:9068   8   8   STZ $36
05:906A   8   8   LDA #$04
05:906C   8   8   JSL $04B967       ; Set the charge script.
05:9070   8   8   LDA #$46
05:9072   8   8   JSL $01802B
05:9076   8   8   RTS
```

### 05:9077

Load an 80-visit ascent budget.

```asm
; Source    M   X   Instruction       Interpretation
05:9077   8   8   LDA #$50          ; Load an 80-visit ascent budget.
05:9079   8   8   STA $39
05:907B   8   8   LDA #$06
05:907D   8   8   STA $03           ; Phase 6 begins the ascent.
05:907F   8   8   REP #$20
05:9081  16   8   STZ $1A           ; Clear both velocity components and the acceleration pair.
05:9083  16   8   STZ $1C
05:9085  16   8   STZ $1E
05:9087  16   8   SEP #$20
05:9089   8   8   LDA #$40
05:908B   8   8   STA $1E           ; Install vertical acceleration 64 for the later drop.
05:908D   8   8   JMP $9364         ; Tail-call the three-effect producer. Failure cannot undo the phase change.
```

### 05:9090

Rising or charging keeps the effects alive while phase stays below ten.

```asm
; Source    M   X   Instruction       Interpretation
05:9090   8   8   LDY #$20          ; Set the vertical half-range to 32.
05:9092   8   8   JSL $02DAB8       ; Check the full integer Y displacement with a biased unsigned comparison.
05:9096   8   8   BCS $05:90AB      ; Carry set means outside. Only then move one pixel.
05:9098   8   8   LDA #$08
05:909A   8   8   STA $03           ; In range enter phase 8 and keep the three children eligible.
05:909C   8   8   STZ $36           ; Clear the one-shot firing latch.
05:909E   8   8   LDA #$04
05:90A0   8   8   JSL $04B967       ; Select the charge script.
05:90A4   8   8   LDA #$46
05:90A6   8   8   JSL $01802B
05:90AA   8   8   RTS
```

### 05:90AB

Update the companion vertical offset.

```asm
; Source    M   X   Instruction       Interpretation
05:90AB   8   8   INC $1EA4         ; Update the companion vertical offset.
05:90AE   8   8   DEC $08           ; Decrement the low Y byte alone, with no borrow into the high byte.
05:90B0   8   8   DEC $39           ; The budget decreases only on movement.
05:90B2   8   8   BNE $05:90B8
05:90B4   8   8   LDA #$0A
05:90B6   8   8   STA $03           ; Expiry selects phase $0A, releasing the effects after publication.
05:90B8   8   8   RTS
```

### 05:90B9

Test the release latch.

```asm
; Source    M   X   Instruction       Interpretation
05:90B9   8   8   LDA $36           ; Test the release latch.
05:90BB   8   8   BNE $05:90C8
05:90BD   8   8   LDA $0F
05:90BF   8   8   BIT #$40          ; Bit 6 requests a wave.
05:90C1   8   8   BEQ $05:90DD
05:90C3   8   8   INC $36           ; Latch before the allocation attempt.
05:90C5   8   8   JSR $92BB         ; Attempt the wave once.
05:90C8   8   8   LDA $0F
05:90CA   8   8   BPL $05:90DD      ; Wait for the end flag.
05:90CC   8   8   LDA $3B
05:90CE   8   8   BEQ $05:90D9      ; A rising volley must drop, while stationary fire can recover directly.
05:90D0   8   8   LDA #$30
05:90D2   8   8   STA $39
05:90D4   8   8   LDA #$0C
05:90D6   8   8   STA $03           ; Schedule recovery at offset $0C.
05:90D8   8   8   RTS
```

### 05:90D9

A rising shot finishes into phase $0A.

```asm
; Source    M   X   Instruction       Interpretation
05:90D9   8   8   LDA #$0A          ; A rising shot finishes into phase $0A.
05:90DB   8   8   STA $03
05:90DD   8   8   RTS
```

### 05:9126

A later volley can create a fresh trio without a new twenty-count delay.

```asm
; Source    M   X   Instruction       Interpretation
05:9126   8   8   DEC $39           ; Decrement the recovery clock.
05:9128   8   8   BNE $05:9143
05:912A   8   8   DEC $35           ; Spend one volley on expiry.
05:912C   8   8   BEQ $05:9135      ; The last volley closes the sequence.
05:912E   8   8   LDA #$04
05:9130   8   8   STA $03           ; Otherwise return directly to the height test at phase 4.
05:9132   8   8   STZ $3B           ; Clear the stationary marker.
05:9134   8   8   RTS
```

### 05:9135

Phase $0E starts closing.

```asm
; Source    M   X   Instruction       Interpretation
05:9135   8   8   LDA #$0E          ; Phase $0E starts closing.
05:9137   8   8   STA $03
05:9139   8   8   LDA #$1E
05:913B   8   8   STA $39           ; Set the closing delay to 30.
05:913D   8   8   LDA #$03
05:913F   8   8   JSL $04B967
05:9143   8   8   RTS
```

### 05:9364

Allocate three children in descending offset order and store the same owner pointer in each.

```asm
; Source    M   X   Instruction       Interpretation
05:9364   8   8   REP #$10          ; Widen indices so returned pool addresses fit.
05:9366   8  16   LDA #$02
05:9368   8  16   STA $3A           ; Store a descending byte index starting at two.
05:936A   8  16   JSL $02D859       ; Search for a free small-effect record again on every attempt.
05:936E   8  16   BNE $05:939B      ; On exhaustion stop immediately, keeping any prior children.
05:9370   8  16   INC $0000,X       ; Activate exactly the byte at +$00.
05:9373   8  16   LDA #$1A
05:9375   8  16   STA $000A,X       ; Set effect selector $1A.
05:9378   8  16   LDA $16
05:937A   8  16   STA $0016,X       ; Copy the parent script-set byte.
05:937D   8  16   STZ $0018,X       ; Zero the child's resource index.
05:9380   8  16   LDA $11
05:9382   8  16   ORA $38           ; Combine current and saved owner flags.
05:9384   8  16   INC A
05:9385   8  16   INC A
05:9386   8  16   STA $0011,X       ; Store the combined flags plus two as one byte.
05:9389   8  16   LDA $3A
05:938B   8  16   ASL A             ; Double index 2, 1 or 0 to select offset 4, 2 or 0.
05:938C   8  16   STA $000B,X       ; Store the displacement in the child parameter.
05:938F   8  16   REP #$20
05:9391  16  16   TDC               ; Transfer the owner direct page into word A.
05:9392  16  16   STA $001E,X       ; Install that address at the end of the 32-byte child record.
05:9395  16  16   SEP #$20
05:9397   8  16   DEC $3A           ; Decrement the parent index. Successful completion leaves $FF.
05:9399   8  16   BPL $05:936A      ; Continue through zero, stopping on the negative result.
05:939B   8  16   SEP #$30          ; Normalize widths regardless of pool exhaustion.
05:939D   8   8   RTS
```

### 02:DAB8

Biased integer Y comparison driven by the boss at phase 6.

```asm
; Source    M   X   Instruction       Interpretation
02:DAB8   8   8   PHP               ; Preserve the caller width and flags.
02:DAB9   8   8   REP #$20
02:DABB  16   8   TYA               ; Read half-width from Y.
02:DABC  16   8   AND #$00FF
02:DABF  16   8   STA $0000         ; Save the zero-extended range 32.
02:DAC2  16   8   ASL A
02:DAC3  16   8   STA $0002         ; Save twice the range, here 64.
02:DAC6  16   8   LDA $09E0         ; Load the full player Y integer.
02:DAC9  16   8   SEC
02:DACA  16   8   SBC $08           ; Subtract the current owner Y integer.
02:DACC  16   8   CLC
02:DACD  16   8   ADC $0000         ; Bias the signed difference by 32, modulo 65536.
02:DAD0  16   8   CMP $0002         ; Compare against twice the range, unsigned.
02:DAD3  16   8   BCS $02:DAD8      ; A difference of +32 or -33 fails, while -32 succeeds.
02:DAD5  16   8   PLP               ; Restore caller widths.
```

### 02:DAD6

Height accepted.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD6   8   8   CLC               ; Clear carry for the accepted half-open interval.
02:DAD7   8   8   RTL
```

### 02:DAD8

Height rejected.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD8  16   8   PLP               ; Restore the byte-mode caller.
```

### 02:DAD9

Return outside range.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD9   8   8   SEC               ; Set carry on rejection.
02:DADA   8   8   RTL
```

### 02:D859

Look for vacant small-effect storage.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; The first candidate starts at $1818.
02:D85E  16  16   LDA $0000,X       ; Test the full activity and mode pair for zero.
02:D861  16  16   BEQ $02:D8C1      ; A free record returns in X.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Step by 32 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Stop before $1D18.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Nonzero A signals exhaustion.
02:D872   8  16   RTL
```

### 02:D8C1

Return an available record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force the zero flag on success and restore byte A.
02:D8C3   8  16   RTL
```

## Sources

- `docs/bosses/encounters/X3-Godkarmachine.md`
- `XSharp.Bosses.X3/Controllers/GodkarmachineControl.cs`
- `XSharp.Bosses.X3/Godkarmachine.cs`
- `XSharp.Tests/GodkarmachineTests.cs`
- `EnemyExtractor/RomImage.cs`

## Open questions

- Static evidence only. No live observation of the boss, its route, slot exhaustion, successful effect submission or timing against the host. The example compares the height predicates with the same integer coordinates, assuming the same room page.
- The linked child has no local owner-generation or activity check. Global boss bytes are shared. Slot reuse and stale mirrors can affect it, but no instance is established here.
- The C# boss attaches its cannon when entering Aim from Idle. A distinct three-record ascent effect was not identified in the reviewed controller or OnThink. Rendering and any separate producers remain outside this trace.
