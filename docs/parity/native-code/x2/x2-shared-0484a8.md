# X2 — Pararoid S-38 lower receiver and ordered component allocation

X2 USA, $04:84A8 at headerless file offset $0204A8. Both chassis allocate a distinct ID $15 subtype $0A. Its low contact record, current-position copy, pose sequence and weapon scan differ from the two delayed contact parts. Ordinary player shots reach it and reflect below the armor. This gives a specific lower component to check for the missing legs.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM bank $7F | $CD90 | 1 | Byte cursor into the history samples. | `04:83CA`, `04:84F8` |
| WRAM bank $7F | $CD91 | 16 | Four little-endian XY pairs. | `04:83A4`, `04:83B6`, `04:8501`, `04:8507` |
| WRAM bank $7F | $CDAD | 2 | Slot pointer for the lower receiver. | `04:84A8` |
| Actor direct page | +$33 | 2 | Owner address in the lower component. | `04:8FD5`, `04:9020` |
| Actor direct page | +$20 | 2 | Contact record pointer. | `04:8FB9` |
| Actor direct page | +$28 | 1 | Response row zero. | `04:8FC5` |
| Actor direct page | +$02 | 1 | Pose request from the owner. | `04:9006`, `04:902C`, `04:903E`, `04:9047` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:83CF` | `E5 DA 00` | encoded | `00:DAE5` | `04:83CE` | Request an enemy slot. |
| `04:83EF` | `E5 DA 00` | encoded | `00:DAE5` | `04:83EE` | Request an enemy slot. |
| `04:840F` | `E5 DA 00` | encoded | `00:DAE5` | `04:840E` | Request an enemy slot. |
| `04:842F` | `E5 DA 00` | encoded | `00:DAE5` | `04:842E` | Request an enemy slot. |
| `04:844F` | `E5 DA 00` | encoded | `00:DAE5` | `04:844E` | Request an enemy slot. |
| `04:846F` | `E5 DA 00` | encoded | `00:DAE5` | `04:846E` | Request an enemy slot. |
| `04:848F` | `E5 DA 00` | encoded | `00:DAE5` | `04:848E` | Request an enemy slot. |
| `04:84AF` | `E5 DA 00` | encoded | `00:DAE5` | `04:84AE` | Request an enemy slot. |
| `04:84CA` | `E5 DA 00` | encoded | `00:DAE5` | `04:84C9` | Request an enemy slot. |
| `04:8FA6` | `4E 91 04` | encoded | `04:914E` | `04:8FA5` | Range check. |
| `04:8FB1` | `22 DA 00` | encoded | `00:DA22` | `04:8FB0` | Initialize component. |
| `04:8FD0` | `90 C6 08` | encoded | `08:C690` | `04:8FCF` | Initial lower pose. |
| `04:8FFF` | `52 D7 08` | encoded | `08:D752` | `04:8FFE` | Player contact. |
| `04:9003` | `9A D7 08` | encoded | `08:D79A` | `04:9002` | Weapon contact. |
| `04:900C` | `73 C6 08` | encoded | `08:C673` | `04:900B` | Advance. |
| `04:903B` | `90 C6 08` | encoded | `08:C690` | `04:903A` | Movement. |
| `04:9044` | `90 C6 08` | encoded | `08:C690` | `04:9043` | Rising. |
| `04:8FB7` | `1B C4` | `06` | `06:C41B` | `04:8FB6` | Bank $06 lower interaction record. |
| `04:8FAA` | `B0 8F` | `04` | `04:8FB0` | `04:8FA2` | Initialize. |
| `04:8FAC` | `D3 8F` | `04` | `04:8FD3` | `04:8FA2` | Active. |
| `04:9010` | `1E 90` | `04` | `04:901E` | `04:9008` | Poll owner. |
| `04:9014` | `38 90` | `04` | `04:9038` | `04:9008` | Movement. |
| `04:9016` | `41 90` | `04` | `04:9041` | `04:9008` | Rising. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:83A0

Seed four coordinate pairs at the chassis. D=$0D58, DBR=$06.

```asm
; Source    M   X   Instruction       Interpretation
04:83A0   8  16   REP #$20
04:83A2  16  16   LDA $05
04:83A4  16  16   STA $7FCD91       ; All four initial X values are identical.
04:83A8  16  16   STA $7FCD95
04:83AC  16  16   STA $7FCD99
04:83B0  16  16   STA $7FCD9D
04:83B4  16  16   LDA $08
04:83B6  16  16   STA $7FCD93       ; Seed Y from 444 in the first deployment and 2032 in the second.
04:83BA  16  16   STA $7FCD97
04:83BE  16  16   STA $7FCD9B
04:83C2  16  16   STA $7FCD9F
04:83C6  16  16   SEP #$20
04:83C8   8  16   LDA #$00
04:83CA   8  16   STA $7FCD90       ; The history cursor starts at zero.
```

### 04:83CE

Chassis reservation 1.

```asm
; Source    M   X   Instruction       Interpretation
04:83CE   8  16   JSL $00DAE5       ; Successful reservation at $0D98 in both runs.
04:83D2   8  16   BNE $04:83EE
04:83D4   8  16   INC $0000,X
04:83D7   8  16   LDA #$15
04:83D9   8  16   STA $000A,X
04:83DC   8  16   LDA #$00
04:83DE   8  16   STA $000B,X       ; Select type-three ID $15 subtype $00.
04:83E1   8  16   REP #$20
04:83E3  16  16   TDC
04:83E4  16  16   STA $0033,X       ; Store the chassis address in the new record.
04:83E7  16  16   TXA
04:83E8  16  16   STA $7FCDA1       ; Publish $0D98 at $7F:CDA1.
04:83EC  16  16   SEP #$20
```

### 04:83EE

Chassis reservation 2.

```asm
; Source    M   X   Instruction       Interpretation
04:83EE   8  16   JSL $00DAE5       ; Successful reservation at $0DD8 in both runs.
04:83F2   8  16   BNE $04:840E
04:83F4   8  16   INC $0000,X
04:83F7   8  16   LDA #$15
04:83F9   8  16   STA $000A,X
04:83FC   8  16   LDA #$02
04:83FE   8  16   STA $000B,X       ; Select type-three ID $15 subtype $02.
04:8401   8  16   REP #$20
04:8403  16  16   TDC
04:8404  16  16   STA $0033,X       ; Store the chassis address in the new record.
04:8407  16  16   TXA
04:8408  16  16   STA $7FCDA5       ; Publish $0DD8 at $7F:CDA5.
04:840C  16  16   SEP #$20
```

### 04:840E

Chassis reservation 3.

```asm
; Source    M   X   Instruction       Interpretation
04:840E   8  16   JSL $00DAE5       ; Successful reservation at $0E18 in both runs.
04:8412   8  16   BNE $04:842E
04:8414   8  16   INC $0000,X
04:8417   8  16   LDA #$15
04:8419   8  16   STA $000A,X
04:841C   8  16   LDA #$06
04:841E   8  16   STA $000B,X       ; Select type-three ID $15 subtype $06.
04:8421   8  16   REP #$20
04:8423  16  16   TDC
04:8424  16  16   STA $0033,X       ; Store the chassis address in the new record.
04:8427  16  16   TXA
04:8428  16  16   STA $7FCDA7       ; Publish $0E18 at $7F:CDA7.
04:842C  16  16   SEP #$20
```

### 04:842E

Chassis reservation 4.

```asm
; Source    M   X   Instruction       Interpretation
04:842E   8  16   JSL $00DAE5       ; Successful reservation at $0E58 in both runs.
04:8432   8  16   BNE $04:842E      ; The unsuccessful branch retries this call. Only the successful direction is used here.
04:8434   8  16   INC $0000,X
04:8437   8  16   LDA #$14
04:8439   8  16   STA $000A,X
04:843C   8  16   LDA #$04
04:843E   8  16   STA $000B,X       ; Select type-three ID $14 subtype $04.
04:8441   8  16   REP #$20
04:8443  16  16   TDC
04:8444  16  16   STA $0033,X       ; Store the chassis address in the new record.
04:8447  16  16   TXA
04:8448  16  16   STA $7FCDA3       ; Publish $0E58 at $7F:CDA3.
04:844C  16  16   SEP #$20
```

### 04:844E

Chassis reservation 5.

```asm
; Source    M   X   Instruction       Interpretation
04:844E   8  16   JSL $00DAE5       ; Successful reservation at $0E98 in both runs.
04:8452   8  16   BNE $04:846E
04:8454   8  16   INC $0000,X
04:8457   8  16   LDA #$15
04:8459   8  16   STA $000A,X
04:845C   8  16   LDA #$04
04:845E   8  16   STA $000B,X       ; Select type-three ID $15 subtype $04.
04:8461   8  16   REP #$20
04:8463  16  16   TDC
04:8464  16  16   STA $0033,X       ; Store the chassis address in the new record.
04:8467  16  16   TXA
04:8468  16  16   STA $7FCDAB       ; Publish $0E98 at $7F:CDAB.
04:846C  16  16   SEP #$20
```

### 04:846E

Chassis reservation 6.

```asm
; Source    M   X   Instruction       Interpretation
04:846E   8  16   JSL $00DAE5       ; Successful reservation at $0ED8 in both runs.
04:8472   8  16   BNE $04:848E
04:8474   8  16   INC $0000,X
04:8477   8  16   LDA #$15
04:8479   8  16   STA $000A,X
04:847C   8  16   LDA #$08
04:847E   8  16   STA $000B,X       ; Select type-three ID $15 subtype $08.
04:8481   8  16   REP #$20
04:8483  16  16   TDC
04:8484  16  16   STA $0033,X       ; Store the chassis address in the new record.
04:8487  16  16   TXA
04:8488  16  16   STA $7FCDA9       ; Publish $0ED8 at $7F:CDA9.
04:848C  16  16   SEP #$20
```

### 04:848E

Chassis reservation 7.

```asm
; Source    M   X   Instruction       Interpretation
04:848E   8  16   JSL $00DAE5       ; Successful reservation at $0F18 in both runs.
04:8492   8  16   BNE $04:848E      ; The unsuccessful branch retries this call. Only the successful direction is used here.
04:8494   8  16   INC $0000,X
04:8497   8  16   LDA #$15
04:8499   8  16   STA $000A,X
04:849C   8  16   LDA #$0A
04:849E   8  16   STA $000B,X       ; Select type-three ID $15 subtype $0A.
04:84A1   8  16   REP #$20
04:84A3  16  16   TDC
04:84A4  16  16   STA $0033,X       ; Store the chassis address in the new record.
04:84A7  16  16   TXA
04:84A8  16  16   STA $7FCDAD       ; Publish $0F18 at $7F:CDAD.
04:84AC  16  16   SEP #$20
```

### 04:84AE

Chassis reservation 8.

```asm
; Source    M   X   Instruction       Interpretation
04:84AE   8  16   JSL $00DAE5       ; Successful reservation at $0F58 in both runs.
04:84B2   8  16   BNE $04:84C9
04:84B4   8  16   INC $0000,X
04:84B7   8  16   LDA #$14
04:84B9   8  16   STA $000A,X
04:84BC   8  16   LDA #$06
04:84BE   8  16   STA $000B,X       ; Select type-three ID $14 subtype $06.
04:84C1   8  16   REP #$20
04:84C3  16  16   TDC
04:84C4  16  16   STA $0033,X       ; Store the chassis address in the new record.
04:84C7  16  16   SEP #$20
```

### 04:84C9

Chassis reservation 9.

```asm
; Source    M   X   Instruction       Interpretation
04:84C9   8  16   JSL $00DAE5       ; Successful reservation at $0F98 in both runs.
04:84CD   8  16   BNE $04:84E4
04:84CF   8  16   INC $0000,X
04:84D2   8  16   LDA #$15
04:84D4   8  16   STA $000A,X
04:84D7   8  16   LDA #$0C
04:84D9   8  16   STA $000B,X       ; Select type-three ID $15 subtype $0C.
04:84DC   8  16   REP #$20
04:84DE  16  16   TDC
04:84DF  16  16   STA $0033,X       ; Store the chassis address in the new record.
04:84E2  16  16   SEP #$20
```

### 04:84E4

Publish the current history entry after the chassis action.

```asm
; Source    M   X   Instruction       Interpretation
04:84E4   8  16   SEP #$30
04:84E6   8   8   STZ $02
04:84E8   8   8   STZ $03           ; Clear the chassis substep.
04:84EA   8   8   LDX $02
04:84EC   8   8   JSR ($850E,X)
04:84EF   8   8   LDA $7FCD90
04:84F3   8   8   CLC
04:84F4   8   8   ADC #$04          ; Move to the next four-byte sample.
04:84F6   8   8   AND #$0F
04:84F8   8   8   STA $7FCD90       ; Keep the cursor modulo sixteen.
04:84FC   8   8   TAX
04:84FD   8   8   REP #$20
04:84FF  16   8   LDA $05
04:8501  16   8   STA $7FCD91,X     ; Current integer X.
04:8505  16   8   LDA $08
04:8507  16   8   STA $7FCD93,X     ; Current integer Y.
04:850B  16   8   SEP #$20
04:850D   8   8   RTS
```

### 04:8FA0

ID $15 subtype $0A, reached with D=$0F18.

```asm
; Source    M   X   Instruction       Interpretation
04:8FA0   8   8   LDX $01
04:8FA2   8   8   JSR ($8FAA,X)     ; Call initialization or active logic through the local table.
04:8FA5   8   8   JSL $04914E       ; Apply the range gate.
04:8FA9   8   8   RTS
```

### 04:8FB0

Configure the lower record and identify the normal owner state.

```asm
; Source    M   X   Instruction       Interpretation
04:8FB0   8   8   JSL $00DA22
04:8FB4   8   8   REP #$20
04:8FB6  16   8   LDA #$C41B        ; DBR=$06. The descriptor uses center (+5,+25) and radii (9,14) before horizontal mirroring.
04:8FB9  16   8   STA $20
04:8FBB  16   8   SEP #$20
04:8FBD   8   8   LDA #$FF
04:8FBF   8   8   STA $27           ; Set $FF. The ordinary weapon scan masks the high bit to leave 127.
04:8FC1   8   8   LDA #$02
04:8FC3   8   8   STA $26           ; Contact amount two.
04:8FC5   8   8   STZ $28           ; Row zero for reflection.
04:8FC7   8   8   STZ $37
04:8FC9   8   8   LDA #$04
04:8FCB   8   8   STA $12           ; Display group four.
04:8FCD   8   8   LDA #$29
04:8FCF   8   8   JSL $08C690       ; Selector $29 yields index $8F at the first visit.
04:8FD3   8   8   REP #$30
04:8FD5  16  16   LDX $33
04:8FD7  16  16   LDA $0001,X
04:8FDA  16  16   CMP #$0604        ; Special owner state $0604 is outside these active runs.
04:8FDD  16  16   BNE $04:8FE4
```

### 04:8FE4

Current chassis coordinates, then interactions and pose.

```asm
; Source    M   X   Instruction       Interpretation
04:8FE4  16  16   LDA $0005,X
04:8FE7  16  16   STA $05           ; Write integer X with no history offset.
04:8FE9  16  16   LDA $0008,X
04:8FEC  16  16   STA $08           ; Y follows the same sample.
04:8FEE  16  16   SEP #$20
04:8FF0   8  16   LDA $0011,X
04:8FF3   8  16   ORA #$01
04:8FF5   8  16   STA $11           ; Mirror with the chassis and force bit zero.
04:8FF7   8  16   LDA $0039,X
04:8FFA   8  16   SEP #$10
04:8FFC   8   8   BNE $04:9006      ; Normal owner signal zero.
04:8FFE   8   8   JSL $08D752       ; One player-contact pass.
04:9002   8   8   JSL $08D79A       ; One weapon scan. The lower part receives a raw Buster on visits 2819 and 2569 in the two rooms.
04:9006   8   8   LDX $02
04:9008   8   8   JSR ($9010,X)     ; Use the pending pose as a byte offset.
04:900B   8   8   JSL $08C673       ; Advance the local sequence once.
04:900F   8   8   RTS
```

### 04:901E

Poll the two owner pose bytes.

```asm
; Source    M   X   Instruction       Interpretation
04:901E   8   8   REP #$10
04:9020   8  16   LDX $33
04:9022   8  16   LDA $0037,X
04:9025   8  16   CMP $0038,X       ; Changes from 2 to 4 and 4 to 6 each affect this part.
04:9028   8  16   SEP #$10
04:902A   8   8   BEQ $04:902E
04:902C   8   8   STA $02           ; Run the local action on the next pass.
04:902E   8   8   RTS
```

### 04:9038

Movement pose.

```asm
; Source    M   X   Instruction       Interpretation
04:9038   8   8   LDA #$1E
04:903A   8   8   JSL $08C690       ; Select $1E. The observed lower index advances to $A6.
04:903E   8   8   STZ $02
04:9040   8   8   RTS
```

### 04:9041

Rising pose.

```asm
; Source    M   X   Instruction       Interpretation
04:9041   8   8   LDA #$22
04:9043   8   8   JSL $08C690       ; Select $22, yielding index $A7.
04:9047   8   8   STZ $02
04:9049   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-actor-15.md`
- `docs/parity/native-code/x2/x2-shared-048607.md`
- `docs/parity/native-code/x2/x2-shared-0489e9.md`
- `tools/parity/test_x2_pararoid_tube.py`
- `tools/parity/test_x2_bank01_buster.py`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38ComponentMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Limb.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `tools/parity/test_x2_pararoid_receivers.py`

## Open questions

- Stage 01 markers 62 and 118, using the aligned single-encounter fixture from test_x2_pararoid_tube. Map the raw pad and run $00:CE73 from visit 2197 through 2821 or 2588. On #62 press Jump on 2213 and 2536–2540. On #118 leave input neutral. Fork for each separately timed single shot. The time labels are local to this fixture. The regular runs have no direct writes to player, enemy or weapon slots after setup. They retain the initial zero draw state and omit other stage actors, including the separate magnetic field marker. No full checkpoint or display capture is implied.
- The first chassis is ID $14 subtype zero at (3022,444), allocated on 2197. The second is ID $14 subtype two at (4032,2032), allocated on 2198. The latter has just the body after 2197. The same nine children appear in both. ID $14/04 and $15/04 are different records. Their initial indices in slot order are $80,$83,$89,$00,$86,$8C,$8F,$86,$B2. The first seven use group four, the last two group two.
- Through the observed attack the lower component uses current chassis coordinates like the center. At the rising sample in the first room the lower and armor are at (3020,397), the upper at (3021,401) and the delayed contact pieces at (3022,406). The second room gives (4032,1933), (4033,1937) and (4034,1942). The $0A record has the largest positive center Y among the four weapon responders. Its identity as the exact pixels described by B95 remains a lead.
- XSharp master 999a448e642383ac27becbd99b747a622864db12, docs/parity/cloud-reviews/field-reports-2026-12-27.md B95 and B97. Source comparison only. PararoidS38Components.Initialize creates type $15/02 and /04 analogues. Advance finds or creates /06, /08 and the center. PararoidS38ComponentMotion accepts 2,4,6,8 and $84. PararoidS38Junk.UpdateBodyPose drives the body. A separate current-position $15/0A with selectors $29, $1E and $22 is absent from those reviewed paths. Check this part and the upper $15/00 before changing either delayed limb. Dismantling and pixel composition are outside this pass.
