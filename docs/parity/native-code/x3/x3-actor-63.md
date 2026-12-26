# X3 — Vile Mk-II armor, attack allocation and pilot handoff

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. An independent walk of all 15 bank $3C event streams found just one type 3 selector $63. Stream $0E starts at $3C:FBD2. Its final record is zero-based index 90 at $3C:FE76, column $9D, parameter zero, X 5024 and Y 640. This is the Vile-alive Doppler II route, distinct from the stage $09 armor. The controller repositions relative to the camera and uses six root states. Combat publishes its state bytes after the attack and hit checks. Two action offsets share a ram but call different movement routines. Bomb count falls only after successful child creation. Ram contact and pulse allocate a different subtype each. The wreck waits for two completion bits before and after the change and substitutes ID $61, subtype $02 in the existing slot. Event and child dispatch use byte indices. The spawn routines switch to word indices for actual slot addresses. The directory addresses use the $80 mirror of the bank $00 code.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy direct page | +$00 | 1 | Active header tested by the enemy pass. Replacement changes the ID while retaining the slot. | `80:DCC8` |
| Enemy direct page | +$01 | 1 | Even root state. Entrance zero, combat two and wreck four. Reset to zero for the replacement. | `05:AB30`, `05:AC53`, `05:AC9F`, `05:B01B` |
| Enemy direct page | +$02 | 1 | Entrance step or combat action. During combat zero selects bombs, two and four select ram, six selects shield and eight chooses. | `05:AB63`, `05:AC6E`, `05:AEEB`, `05:B0B3` |
| Enemy direct page | +$03 | 1 | Even action substep. In the chooser this becomes history. Zero is unrestricted, odd forces ram and nonzero even selects bomb or shield. | `05:ABE0`, `05:AD42`, `05:AE0C`, `05:AEA7`, `05:AEC1` |
| Enemy direct page | +$05 | 2 | Integer X initialized to camera left plus 192, reused when seeding children. | `05:ABA5`, `05:B148` |
| Enemy direct page | +$08 | 2 | Integer Y. Wreck adjustment adds sixteen to its low byte only. | `05:98FA`, `05:AFBD`, `05:AFC2` |
| Enemy direct page | +$0A | 1 | Enemy ID changes from $63 to $61. | `80:DD20`, `05:B010` |
| Enemy direct page | +$0B | 1 | Replacement subtype two indexes the variant table directly. | `05:B019`, `05:A2D2` |
| Enemy direct page | +$0F | 1 | Current marker. Bit six releases shots and bit seven terminates poses. | `05:AD05`, `05:AD19`, `05:AD98`, `05:AE73` |
| Enemy direct page | +$11 | 1 | Facing bit six selects the sign of forward offset and acceleration. | `05:AD63`, `05:B09A` |
| Enemy direct page | +$1A | 2 | Entrance distance, later signed horizontal rate in 8.8. Acceleration reads the signed high byte before adding or subtracting $20. | `05:ABBA`, `05:98DE`, `05:AD7F`, `05:B08D`, `05:B0AF` |
| Enemy direct page | +$1C | 2 | Initial approach step of 32. Halved every eight visits via a byte shift. | `05:ABB5`, `05:98D2`, `05:AC0D` |
| Enemy direct page | +$1E | 2 | Entrance center Y and subsequently cleared movement terms. | `05:ABAE`, `05:98E7`, `05:AC11` |
| Enemy direct page | +$20 | 2 | Data bank $06 descriptor offset. Armor $EDE9 and pilot $EDBB. | `05:ABBF`, `05:A4C0` |
| Enemy direct page | +$27 | 1 | Low seven HP bits and high flag. Fills check 32 before increment. | `05:AB93`, `05:AC39`, `05:AC44`, `05:A4E5` |
| Enemy direct page | +$28 | 1 | Receiver row. The shield selects one and later restores $1D. | `05:AC95`, `05:AE31`, `05:AE64` |
| Enemy direct page | +$29 | 1 | Signed forward terrain probe offset of minus or plus 48 pixels. | `05:AD6B` |
| Enemy direct page | +$35 | 1 | A nonzero value suppresses facing updates while waiting for the next draw. | `05:AD44`, `05:AEB3`, `05:AEBF` |
| Enemy direct page | +$37 | 1 | Nonfatal contact reloads the sixty-visit hit timer. | `05:AC91`, `05:AC6A` |
| Enemy direct page | +$39 | 1 | Phase-local timer or approach counter. Some states test first and others decrement first. | `05:ABD2`, `05:ABFD`, `05:AC31`, `05:ADBE`, `05:AE54`, `05:AF5D`, `05:AFF6` |
| Enemy direct page | +$3A | 1 | Bomb successes remaining or pulse index zero through three. | `05:ACF5`, `05:AD1D`, `05:AE45`, `05:B0F0`, `05:B10A` |
| Enemy direct page | +$3B | 1 | Independent even offset for wreck progression. | `05:ACA5`, `05:AEF0`, `05:AF2E`, `05:AF6C`, `05:AFCA`, `05:AFE8` |
| Enemy direct page | +$3C | 1 | Ram flags. Bit zero inhibits motion and bit one records an outstanding player-control request. | `05:AD5F`, `05:AD79`, `05:ADE1`, `05:ADF9`, `05:B087` |
| Effect slot at X | +$1E | 2 | Owner address from the current direct page. | `05:B0DE` |
| Projectile slot at X | +$0B | 1 | Subtype zero for bomb, two for ram contact and four for pulse. | `05:B10F`, `05:B122`, `05:B0F7`, `05:B54D` |
| Projectile slot at X | +$37 | 1 | Remaining bomb index or pulse index. | `05:B10C`, `05:B0F2`, `05:B558`, `05:B5C0` |
| Projectile slot at X | +$38 | 2 | Parent slot address followed by the frontal child. | `05:B153`, `05:B6C3` |
| Low WRAM | $1F54 | 3 | Published main state, action and step. Bombs and pulses read the first byte and request state-four retirement when the armor breaks. The frontal child reads the middle byte. | `05:ACC3`, `05:ACC8`, `05:ACCD`, `05:B6D1`, `05:B5E5`, `05:B6F6` |
| Low WRAM | $1F57 | 1 | Saved receiver during combat and independent low completion bits during the wreck. | `05:AB74`, `05:AE33`, `05:AE66`, `05:AF51`, `02:E22E`, `02:E247` |
| Low WRAM | $1FAE | 1 | Stage byte selecting the bank $3C source stream and the pilot setup route. | `80:DD84`, `05:A47D` |
| Projectile direct page | +$01 | 1 | Main child state offset. The active bomb and pulse copy four here when global $1F54 signals the wreck. | `05:B523`, `05:B5EC`, `05:B6FD` |
| Projectile direct page | +$20 | 2 | Descriptor word in bank $06. Bomb and frontal contact use fixed offsets, while pulse selects one of four words by the doubled variant byte. | `05:B56C`, `05:B5A1`, `05:B5D1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAF5` | `F6 FC` | `80` | `80:FCF6` | `80:DD24` | Enemy selector $63, byte offset $C6 into the bank $80 directory. |
| `80:FAF1` | `EC FC` | `80` | `80:FCEC` | `80:DD24` | Replacement selector $61, byte offset $C2. |
| `80:F934` | `1F FA` | `80` | `80:FA1F` | `80:DCBD` | Projectile selector $2E at $F8D8 plus $5C. |
| `3C:CE67` | `D2 FB` | `3C` | `3C:FBD2` | `80:DD8B` | Stage $0E word in the fifteen-stream directory in data bank $3C. |
| `05:AB35` | `63 AB` | `05` | `05:AB63` | `05:AB32` | Bank $05 word at byte offset 0 selects entrance. |
| `05:AB37` | `66 AC` | `05` | `05:AC66` | `05:AB32` | Bank $05 word at byte offset 2 selects combat. |
| `05:AB39` | `F0 AE` | `05` | `05:AEF0` | `05:AB32` | Bank $05 word at byte offset 4 selects wreck. |
| `05:AB3B` | `41 AB` | `05` | `05:AB41` | `05:AB32` | Bank $05 word at byte offset 6 selects status timer. |
| `05:AB3D` | `4D AB` | `05` | `05:AB4D` | `05:AB32` | Bank $05 word at byte offset 8 selects combat restore. |
| `05:AB3F` | `53 AB` | `05` | `05:AB53` | `05:AB32` | Bank $05 word at byte offset 10 selects alternate status. |
| `05:AB68` | `6E AB` | `05` | `05:AB6E` | `05:AB65` | Bank $05 word at byte offset 0 selects common setup. |
| `05:AB6A` | `8B AB` | `05` | `05:AB8B` | `05:AB65` | Bank $05 word at byte offset 2 selects transfer gate. |
| `05:AB6C` | `E0 AB` | `05` | `05:ABE0` | `05:AB65` | Bank $05 word at byte offset 4 selects arrival sequence. |
| `05:ABF1` | `F9 AB` | `05` | `05:ABF9` | `05:ABE2` | Bank $05 word at byte offset 0 selects delay. |
| `05:ABF3` | `05 AC` | `05` | `05:AC05` | `05:ABE2` | Bank $05 word at byte offset 2 selects oscillation. |
| `05:ABF5` | `23 AC` | `05` | `05:AC23` | `05:ABE2` | Bank $05 word at byte offset 4 selects dialogue wait. |
| `05:ABF7` | `31 AC` | `05` | `05:AC31` | `05:ABE2` | Bank $05 word at byte offset 6 selects HP fill. |
| `05:ACD8` | `E2 AC` | `05` | `05:ACE2` | `05:AC70` | Bank $05 word at byte offset 0 selects bombs. |
| `05:ACDA` | `50 AD` | `05` | `05:AD50` | `05:AC70` | Bank $05 word at byte offset 2 selects horizontal ram. |
| `05:ACDC` | `50 AD` | `05` | `05:AD50` | `05:AC70` | Bank $05 word at byte offset 4 selects general motion ram. |
| `05:ACDE` | `18 AE` | `05` | `05:AE18` | `05:AC70` | Bank $05 word at byte offset 6 selects shield. |
| `05:ACE0` | `B3 AE` | `05` | `05:AEB3` | `05:AC70` | Bank $05 word at byte offset 8 selects attack chooser. |
| `05:ACE7` | `EF AC` | `05` | `05:ACEF` | `05:ACE4` | Bank $05 word at byte offset 0 selects bomb setup. |
| `05:ACE9` | `05 AD` | `05` | `05:AD05` | `05:ACE4` | Bank $05 word at byte offset 2 selects release marker. |
| `05:ACEB` | `19 AD` | `05` | `05:AD19` | `05:ACE4` | Bank $05 word at byte offset 4 selects loop check. |
| `05:ACED` | `34 AD` | `05` | `05:AD34` | `05:ACE4` | Bank $05 word at byte offset 6 selects recovery. |
| `05:AD55` | `5F AD` | `05` | `05:AD5F` | `05:AD52` | Bank $05 word at byte offset 0 selects ram setup. |
| `05:AD57` | `92 AD` | `05` | `05:AD92` | `05:AD52` | Bank $05 word at byte offset 2 selects windup. |
| `05:AD59` | `A4 AD` | `05` | `05:ADA4` | `05:AD52` | Bank $05 word at byte offset 4 selects moving contact. |
| `05:AD5B` | `CB AD` | `05` | `05:ADCB` | `05:AD52` | Bank $05 word at byte offset 6 selects impact wait. |
| `05:AD5D` | `00 AE` | `05` | `05:AE00` | `05:AD52` | Bank $05 word at byte offset 8 selects braking. |
| `05:AE1D` | `27 AE` | `05` | `05:AE27` | `05:AE1A` | Bank $05 word at byte offset 0 selects shield setup. |
| `05:AE1F` | `51 AE` | `05` | `05:AE51` | `05:AE1A` | Bank $05 word at byte offset 2 selects duration. |
| `05:AE21` | `73 AE` | `05` | `05:AE73` | `05:AE1A` | Bank $05 word at byte offset 4 selects pulse marker. |
| `05:AE23` | `87 AE` | `05` | `05:AE87` | `05:AE1A` | Bank $05 word at byte offset 6 selects pulse end. |
| `05:AE25` | `99 AE` | `05` | `05:AE99` | `05:AE1A` | Bank $05 word at byte offset 8 selects shield recovery. |
| `05:AEF5` | `FF AE` | `05` | `05:AEFF` | `05:AEF2` | Bank $05 word at byte offset 0 selects ground check. |
| `05:AEF7` | `56 AF` | `05` | `05:AF56` | `05:AEF2` | Bank $05 word at byte offset 2 selects first completion pair. |
| `05:AEF9` | `87 AF` | `05` | `05:AF87` | `05:AEF2` | Bank $05 word at byte offset 4 selects transfer gate. |
| `05:AEFB` | `D9 AF` | `05` | `05:AFD9` | `05:AEF2` | Bank $05 word at byte offset 6 selects second completion pair. |
| `05:AEFD` | `F6 AF` | `05` | `05:AFF6` | `05:AEF2` | Bank $05 word at byte offset 8 selects replacement countdown. |
| `05:A2D7` | `DB A2` | `05` | `05:A2DB` | `05:A2D4` | Bank $05 word at byte offset 0 selects alternate variant. |
| `05:A2D9` | `4C A4` | `05` | `05:A44C` | `05:A2D4` | Bank $05 word at byte offset 2 selects armor successor. |
| `05:A451` | `74 A4` | `05` | `05:A474` | `05:A44E` | Bank $05 word at byte offset 0 selects pilot entry. |
| `05:A479` | `7D A4` | `05` | `05:A47D` | `05:A476` | Bank $05 word at byte offset 0 selects pilot stage test. |
| `05:A47B` | `DD A4` | `05` | `05:A4DD` | `05:A476` | Bank $05 word at byte offset 2 selects pilot HP fill. |
| `05:B528` | `4D B5` | `05` | `05:B54D` | `05:B525` | Bank $05 word at byte offset 0 selects projectile setup. |
| `05:B52A` | `DA B5` | `05` | `05:B5DA` | `05:B525` | Bank $05 word at byte offset 2 selects projectile active. |
| `05:B552` | `58 B5` | `05` | `05:B558` | `05:B54F` | Bank $05 word at byte offset 0 selects bomb setup. |
| `05:B554` | `9C B5` | `05` | `05:B59C` | `05:B54F` | Bank $05 word at byte offset 2 selects frontal setup. |
| `05:B556` | `B6 B5` | `05` | `05:B5B6` | `05:B54F` | Bank $05 word at byte offset 4 selects pulse setup. |
| `05:B5DF` | `E5 B5` | `05` | `05:B5E5` | `05:B5DC` | Bank $05 word at byte offset 0 selects bomb update. |
| `05:B5E1` | `C1 B6` | `05` | `05:B6C1` | `05:B5DC` | Bank $05 word at byte offset 2 selects frontal update. |
| `05:B5E3` | `F6 B6` | `05` | `05:B6F6` | `05:B5DC` | Bank $05 word at byte offset 4 selects pulse update. |
| `80:DCCD` | `10 DD` | `80` | `80:DD10` | `80:DCCC` | Call the enemy dispatcher. |
| `80:FCF7` | `30 AB 05` | encoded | `05:AB30` | `80:FCF6` | Forward the slot direct page through the long call. |
| `05:AB5E` | `9D AC` | `05` | `05:AC9D` | `05:AB5D` | Enter wreck setup when four was reported. |
| `05:AB61` | `66 AC` | `05` | `05:AC66` | `05:AB60` | Tail jump without another main dispatch. |
| `05:AB6F` | `5C E1 02` | encoded | `02:E15C` | `05:AB6E` | The common initializer indexes five-byte records by ID minus one and restores both byte widths. |
| `05:ABD5` | `C3 B0` | `05` | `05:B0C3` | `05:ABD4` | Try to create linked effect $22. |
| `05:AC06` | `CA 98 05` | encoded | `05:98CA` | `05:AC05` | The approach returns byte A and sets Z at the center. |
| `05:AD10` | `FC B0` | `05` | `05:B0FC` | `05:AD0F` | The helper decrements the remaining count only after success. |
| `05:AD70` | `4F BE 04` | encoded | `04:BE4F` | `05:AD6F` | Probe at the forward point. |
| `05:AD93` | `87 B0` | `05` | `05:B087` | `05:AD92` | Fall through to the first acceleration visit. |
| `05:ADA1` | `15 B1` | `05` | `05:B115` | `05:ADA0` | Make one request for the frontal child. |
| `05:ADA5` | `87 B0` | `05` | `05:B087` | `05:ADA4` | Apply movement if permitted. |
| `05:ADAB` | `4F BE 04` | encoded | `04:BE4F` | `05:ADAA` | Probe the forward location again. |
| `05:B0BA` | `F3 D7 02` | encoded | `02:D7F3` | `05:B0B9` | Offset two integrates horizontal velocity only. |
| `05:B0BF` | `F8 D6 02` | encoded | `02:D6F8` | `05:B0BE` | This path updates both rates before position integration. |
| `05:AE7A` | `E5 B0` | `05` | `05:B0E5` | `05:AE79` | Request subtype four. |
| `05:AF04` | `F8 D6 02` | encoded | `02:D6F8` | `05:AF03` | Apply motion. |
| `05:AF78` | `FD E1 02` | encoded | `02:E1FD` | `05:AF77` | Try to advance incomplete channels. |
| `05:AFEF` | `FD E1 02` | encoded | `02:E1FD` | `05:AFEE` | Invoke the same progress service. |
| `02:E20C` | `19 E2` | `02` | `02:E219` | `02:E20B` | Run the first channel. |
| `02:E216` | `32 E2` | `02` | `02:E232` | `02:E215` | Run the second channel. |
| `80:FCED` | `D2 A2 05` | encoded | `05:A2D2` | `80:FCEC` | Enemy $61 calls the shared pilot root. |
| `05:A495` | `5C E1 02` | encoded | `02:E15C` | `05:A494` | The common setup now uses ID $61. |
| `05:B0C6` | `59 D8 02` | encoded | `02:D859` | `05:B0C5` | The effect allocator scans forty $20-byte slots from $1818 and leaves X wide. |
| `05:B0E8` | `DE D8 02` | encoded | `02:D8DE` | `05:B0E7` | Request a projectile. |
| `05:B0EE` | `27 B1` | `05` | `05:B127` | `05:B0ED` | Apply shared fields. |
| `05:B0FF` | `DE D8 02` | encoded | `02:D8DE` | `05:B0FE` | Request a projectile. |
| `05:B105` | `27 B1` | `05` | `05:B127` | `05:B104` | Activate and initialize the child. |
| `05:B118` | `DE D8 02` | encoded | `02:D8DE` | `05:B117` | The allocator forces word widths and returns byte A, word X. |
| `05:B11E` | `27 B1` | `05` | `05:B127` | `05:B11D` | Apply shared fields. |
| `80:FA20` | `23 B5 05` | encoded | `05:B523` | `80:FA1F` | Enter the child controller. |
| `05:B52C` | `69 B7` | `05` | `05:B769` | `05:B525` | The projectile state-four entry points to slot retirement. |
| `05:B76A` | `33 D9 02` | encoded | `02:D933` | `05:B769` | Release this projectile slot. |
| `05:B6F3` | `33 D9 02` | encoded | `02:D933` | `05:B6F2` | Release the frontal child without waiting for a new phase. |
| `06:F348` | `2A F3` | `06` | `06:F32A` | `05:B5CE` | Pulse variant 0 loads this bank $06 descriptor offset at twice the saved variant index. |
| `06:F34A` | `2E F3` | `06` | `06:F32E` | `05:B5CE` | Pulse variant 1 loads this bank $06 descriptor offset at twice the saved variant index. |
| `06:F34C` | `32 F3` | `06` | `06:F332` | `05:B5CE` | Pulse variant 2 loads this bank $06 descriptor offset at twice the saved variant index. |
| `06:F34E` | `36 F3` | `06` | `06:F336` | `05:B5CE` | Pulse variant 3 loads this bank $06 descriptor offset at twice the saved variant index. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD75

Locate the event stream for the selected route.

```asm
; Source    M   X   Instruction       Interpretation
80:DD75   8   8   PHB
80:DD76   8   8   PHD
80:DD77   8   8   PHP
80:DD78   8   8   REP #$20
80:DD7A  16   8   LDA #$0000
80:DD7D  16   8   TCD               ; Use zero direct page for the stream cursors.
80:DD7E  16   8   SEP #$30          ; Force byte A and indices.
80:DD80   8   8   LDA #$3C
80:DD82   8   8   PHA
80:DD83   8   8   PLB               ; Select data bank $3C.
80:DD84   8   8   LDA $1FAE         ; Read the route stage byte.
80:DD87   8   8   ASL A             ; Double the byte for word entries.
80:DD88   8   8   TAX
80:DD89   8   8   REP #$20
80:DD8B  16   8   LDA $CE4B,X       ; Load a bank $3C address from $CE4B plus twice the stage.
80:DD8E  16   8   STA $10           ; Save the ROM cursor.
```

### 80:DCC0

Dispatch an active enemy slot through the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Start at $0D18. The normal loop at $DCDA stops before $10D8 after $40-byte strides.
80:DCC5  16   8   TCD               ; Make D the slot base.
80:DCC6  16   8   SEP #$30          ; Normalize byte widths.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip an inactive header.
80:DCCC   8   8   JSR $DD10         ; Call the enemy dispatcher.
```

### 80:DD10

Index the enemy directory using the doubled selector.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Preserve previous integer X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Preserve previous integer Y.
80:DD1A  16   8   SEP #$20          ; Restore byte A with byte indices inherited from the pass.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the high visibility bit.
80:DD20   8   8   LDA $0A           ; Load the ID.
80:DD22   8   8   ASL A             ; Double $63 to $C6.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Program-bank word at $FA2F plus $C6 selects $FCF6.
```

### 80:FCF6

Enter the armor controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FCF6   8   8   JSL $05AB30       ; Forward the slot direct page through the long call.
80:FCFA   8   8   RTS               ; Return locally to the slot pass.
```

### 05:AB30

Dispatch six main states.

```asm
; Source    M   X   Instruction       Interpretation
05:AB30   8   8   LDX $01           ; Load the even main state byte.
05:AB32   8   8   JMP ($AB35,X)     ; Index program-bank words with unscaled offsets zero through ten.
```

### 05:AB41

Service the timed alternate state.

```asm
; Source    M   X   Instruction       Interpretation
05:AB41   8   8   LDA $33
05:AB43   8   8   BMI $05:AB49      ; A sign-set status goes directly to the common service.
05:AB45   8   8   DEC $30           ; Otherwise decrement the local timer.
05:AB47   8   8   BNE $05:AB60      ; Continue combat while the timer is nonzero.
05:AB49   8   8   JML $02DB3F       ; Tail-call the shared status handler.
```

### 05:AB4D

Restore the combat state.

```asm
; Source    M   X   Instruction       Interpretation
05:AB4D   8   8   LDA #$02
05:AB4F   8   8   STA $01           ; Set main state two.
05:AB51   8   8   BRA $05:AB60      ; Run it immediately.
```

### 05:AB53

Recheck state after the shared service.

```asm
; Source    M   X   Instruction       Interpretation
05:AB53   8   8   JSL $02DDFE       ; Run the external controller.
05:AB57   8   8   LDA $01
05:AB59   8   8   CMP #$04
05:AB5B   8   8   BNE $05:AB60      ; Any state other than four takes the active path.
05:AB5D   8   8   JMP $AC9D         ; Enter wreck setup when four was reported.
```

### 05:AB60

Resume the combat loop.

```asm
; Source    M   X   Instruction       Interpretation
05:AB60   8   8   JMP $AC66         ; Tail jump without another main dispatch.
```

### 05:AB63

Dispatch entrance steps.

```asm
; Source    M   X   Instruction       Interpretation
05:AB63   8   8   LDX $02
05:AB65   8   8   JMP ($AB68,X)     ; The three entries select initialization, the transfer gate and the arrival sequence.
```

### 05:AB6E

Initialize the actor and request player control.

```asm
; Source    M   X   Instruction       Interpretation
05:AB6E   8   8   JSL $02E15C       ; The common initializer indexes five-byte records by ID minus one and restores both byte widths.
05:AB72   8   8   LDA $28
05:AB74   8   8   STA $1F57         ; Publish the current receiver row. The $63 record supplies $1D.
05:AB77   8   8   LDA #$02
05:AB79   8   8   STA $02           ; Select the second entrance step.
05:AB7B   8   8   STA $1F55         ; Mirror that step in global state.
05:AB7E   8   8   STZ $01           ; Keep the main state at entrance.
05:AB80   8   8   STZ $03
05:AB82   8   8   STZ $37           ; Clear the hit delay.
05:AB84   8   8   STZ $35           ; Clear the facing gate.
05:AB86   8   8   JSL $04D1CA       ; Call the shared player control service.
05:AB8A   8   8   RTL
```

### 05:AB8B

Wait for the transfer gate.

```asm
; Source    M   X   Instruction       Interpretation
05:AB8B   8   8   LDA $0040
05:AB8E   8   8   BEQ $05:AB91      ; Only zero at $0040 permits initialization to continue.
05:AB90   8   8   RTL
```

### 05:AB91

Establish the entrance coordinates and run the selected substep.

```asm
; Source    M   X   Instruction       Interpretation
05:AB91   8   8   STZ $18
05:AB93   8   8   STZ $27           ; Begin with empty HP.
05:AB95   8   8   LDA #$06
05:AB97   8   8   STA $12
05:AB99   8   8   LDA #$29
05:AB9B   8   8   STA $38           ; Store the local flag mask.
05:AB9D   8   8   REP #$21          ; Widen A and clear carry.
05:AB9F  16   8   LDA #$00C0
05:ABA2  16   8   ADC $1E5D
05:ABA5  16   8   STA $05           ; Set integer X to camera left plus 192.
05:ABA7  16   8   LDA #$0098
05:ABAA  16   8   CLC
05:ABAB  16   8   ADC $1E60
05:ABAE  16   8   STA $1E           ; Keep camera top plus 152 as the arrival center.
05:ABB0  16   8   STZ $08           ; Zero the current Y word.
05:ABB2  16   8   LDA #$0020
05:ABB5  16   8   STA $1C           ; Set the initial approach step to 32.
05:ABB7  16   8   LDA #$00F0
05:ABBA  16   8   STA $1A           ; Start the oscillation distance at 240.
05:ABBC  16   8   LDA #$EDE9
05:ABBF  16   8   STA $20           ; Install descriptor offset $EDE9.
05:ABC1  16   8   LDA #$F46C
05:ABC4  16   8   STA $31           ; Store the transfer-list offset.
05:ABC6  16   8   TDC
05:ABC7  16   8   STA $1F1F         ; Publish the slot base from D.
05:ABCA  16   8   SEP #$20
05:ABCC   8   8   LDA #$04
05:ABCE   8   8   STA $02           ; Select the entrance substep table.
05:ABD0   8   8   LDA #$1E
05:ABD2   8   8   STA $39           ; Set the delay to 30.
05:ABD4   8   8   JSR $B0C3         ; Try to create linked effect $22.
05:ABD7   8   8   LDA #$00
05:ABD9   8   8   STA $1F58         ; Clear the shared pose selector.
05:ABDC   8   8   JSL $04B967
05:ABE0   8   8   LDX $03
05:ABE2   8   8   JSR ($ABF1,X)     ; Dispatch in this same visit.
05:ABE5   8   8   JSL $02D636       ; Refresh the camera latch.
05:ABE9   8   8   JSL $04B94A
05:ABED   8   8   JML $04BCA2       ; Tail-call the common update.
```

### 05:ABF9

Count the initial delay down.

```asm
; Source    M   X   Instruction       Interpretation
05:ABF9   8   8   LDA $39
05:ABFB   8   8   BEQ $05:AC00      ; A visit starting at zero advances. The decrement reaching zero still returns here.
05:ABFD   8   8   DEC $39           ; Count one visit.
05:ABFF   8   8   RTS
```

### 05:AC00

Select the oscillating approach.

```asm
; Source    M   X   Instruction       Interpretation
05:AC00   8   8   LDA #$02
05:AC02   8   8   STA $03           ; Set +$03 to two and return.
05:AC04   8   8   RTS
```

### 05:AC05

Finish the entrance only after the position helper reports completion.

```asm
; Source    M   X   Instruction       Interpretation
05:AC05   8   8   JSL $0598CA       ; The approach returns byte A and sets Z at the center.
05:AC09   8   8   BNE $05:AC22      ; Z clear leaves the current step unchanged.
05:AC0B   8   8   REP #$20
05:AC0D  16   8   STZ $1C           ; Clear the step, remaining distance and center words.
05:AC0F  16   8   STZ $1A
05:AC11  16   8   STZ $1E
05:AC13  16   8   SEP #$20
05:AC15   8   8   LDA #$04
05:AC17   8   8   STA $03           ; Select the dialogue wait.
05:AC19   8   8   LDA #$1C
05:AC1B   8   8   STA $0008         ; Set the request index in absolute scratch.
05:AC1E   8   8   JSL $02FCB1       ; Submit the request.
05:AC22   8   8   RTS
```

### 05:98CA

Oscillate around the arrival center.

```asm
; Source    M   X   Instruction       Interpretation
05:98CA   8   8   INC $39           ; Reuse the expired timer as a visit counter.
05:98CC   8   8   LDA $39
05:98CE   8   8   BIT #$07
05:98D0   8   8   BNE $05:98D4      ; Only multiples of eight halve the step byte.
05:98D2   8   8   LSR $1C
05:98D4   8   8   LSR A             ; Shift parity into carry.
05:98D5   8   8   REP #$20
05:98D7  16   8   BCC $05:98E7      ; Even visits use the opposite displacement.
05:98D9  16   8   LDA $1A
05:98DB  16   8   SEC
05:98DC  16   8   SBC $1C
05:98DE  16   8   STA $1A           ; Reduce the distance on an odd visit.
05:98E0  16   8   CLC
05:98E1  16   8   ADC $1E
05:98E3  16   8   STA $08           ; Store center plus distance.
05:98E5  16   8   BRA $05:98FF      ; Return with Z clear.
```

### 05:98E7

Clamp the even pass to the center once the distance is small.

```asm
; Source    M   X   Instruction       Interpretation
05:98E7  16   8   LDA $1E
05:98E9  16   8   SEC
05:98EA  16   8   SBC $1A
05:98EC  16   8   STA $08           ; Store center minus distance.
05:98EE  16   8   LDA $1E
05:98F0  16   8   SEC
05:98F1  16   8   SBC $08
05:98F3  16   8   CMP #$0004        ; Compare the remaining distance to four.
05:98F6  16   8   BPL $05:98FF      ; Nonnegative subtraction delays completion.
05:98F8  16   8   LDA $1E
05:98FA  16   8   STA $08           ; Snap to the center.
05:98FC  16   8   SEP #$22          ; Set M and Z.
05:98FE   8   8   RTL
```

### 05:98FF

Report an unfinished approach.

```asm
; Source    M   X   Instruction       Interpretation
05:98FF  16   8   SEP #$20
05:9901   8   8   REP #$02          ; Clear Z after narrowing A.
05:9903   8   8   RTL
```

### 05:AC23

Wait for the dialogue gate before HP fill.

```asm
; Source    M   X   Instruction       Interpretation
05:AC23   8   8   LDA $1F3F
05:AC26   8   8   BMI $05:AC30      ; A negative gate holds this step.
05:AC28   8   8   LDA #$06
05:AC2A   8   8   STA $03           ; Select fill.
05:AC2C   8   8   LDA #$02
05:AC2E   8   8   STA $39           ; Count two visits per HP tick.
05:AC30   8   8   RTS
```

### 05:AC31

Fill one HP on each expired pair of visits.

```asm
; Source    M   X   Instruction       Interpretation
05:AC31   8   8   DEC $39
05:AC33   8   8   BNE $05:AC65      ; Nonzero timer returns without a tick.
05:AC35   8   8   LDA #$02
05:AC37   8   8   STA $39           ; Reload two.
05:AC39   8   8   LDA $27
05:AC3B   8   8   AND #$7F          ; Ignore the high flag when checking HP.
05:AC3D   8   8   CMP #$20
05:AC3F   8   8   BEQ $05:AC4D      ; The check for 32 precedes the increment.
05:AC41   8   8   INC A
05:AC42   8   8   ORA #$80
05:AC44   8   8   STA $27           ; Store the increased count with bit 7 set.
05:AC46   8   8   LDA #$15
05:AC48   8   8   JSL $01802B
05:AC4C   8   8   RTS
```

### 05:AC4D

Enter the first attack-choice wait.

```asm
; Source    M   X   Instruction       Interpretation
05:AC4D   8   8   LDA #$1E
05:AC4F   8   8   STA $39           ; Wait 30 visits.
05:AC51   8   8   LDA #$02
05:AC53   8   8   STA $01           ; Select combat.
05:AC55   8   8   LDA #$08
05:AC57   8   8   STA $02           ; Use offset eight in the combat table.
05:AC59   8   8   STZ $03           ; First selection has unrestricted history.
05:AC5B   8   8   JSL $04D1EF       ; Invoke the player release service.
05:AC5F   8   8   LDA #$22
05:AC61   8   8   JSL $0084BC
05:AC65   8   8   RTS
```

### 05:AC66

Run the chosen attack before resolving weapon contact.

```asm
; Source    M   X   Instruction       Interpretation
05:AC66   8   8   JSL $04D8D5       ; Apply the player-availability gate.
05:AC6A   8   8   JSL $02DF64       ; Advance the hit timer and restore the saved row on expiry.
05:AC6E   8   8   LDX $02
05:AC70   8   8   JSR ($ACD8,X)     ; Index five actions by the even action byte.
05:AC73   8   8   JSL $02D636       ; Update the camera latch.
05:AC77   8   8   JSL $04CB74       ; Evaluate incoming weapon contacts.
05:AC7B   8   8   BMI $05:AC9D      ; A negative result enters wreck setup.
05:AC7D   8   8   BNE $05:AC89      ; A positive result enters hit delay.
05:AC7F   8   8   LDA $27
05:AC81   8   8   BEQ $05:AC9D      ; With zero contact result, a zero HP byte also enters wreck setup.
05:AC83   8   8   JSL $04CB31       ; Test player contact on the surviving path.
05:AC87   8   8   BRA $05:ACC1      ; Join state publication.
```

### 05:AC89

Start the nonfatal hit delay.

```asm
; Source    M   X   Instruction       Interpretation
05:AC89   8   8   LDA #$21
05:AC8B   8   8   JSL $018000
05:AC8F   8   8   LDA #$3C
05:AC91   8   8   STA $37           ; Load sixty.
05:AC93   8   8   LDA #$01
05:AC95   8   8   STA $28           ; Select receiver one temporarily.
05:AC97   8   8   LDA #$0E
05:AC99   8   8   TRB $11           ; Clear flag bits one through three.
05:AC9B   8   8   BRA $05:ACC1      ; Publish the new state.
```

### 05:AC9D

Enter the wreck or publish the current combat state.

```asm
; Source    M   X   Instruction       Interpretation
05:AC9D   8   8   LDA #$04
05:AC9F   8   8   STA $01           ; Set main state four.
05:ACA1   8   8   STZ $02           ; Clear action and step.
05:ACA3   8   8   STZ $03
05:ACA5   8   8   STZ $3B           ; Clear the independent wreck phase.
05:ACA7   8   8   STZ $34
05:ACA9   8   8   STZ $1A           ; Clear both velocity words byte by byte.
05:ACAB   8   8   STZ $1B
05:ACAD   8   8   STZ $1C
05:ACAF   8   8   STZ $1D
05:ACB1   8   8   LDA $38
05:ACB3   8   8   TSB $11           ; Restore the local flag mask.
05:ACB5   8   8   LDY #$01
05:ACB7   8   8   LDA #$F6
05:ACB9   8   8   JSL $00856D
05:ACBD   8   8   JSL $04D1CA       ; Request player control.
05:ACC1   8   8   LDA $01
05:ACC3   8   8   STA $1F54         ; Publish the main state.
05:ACC6   8   8   LDA $02
05:ACC8   8   8   STA $1F55         ; Publish the action for child checks.
05:ACCB   8   8   LDA $03
05:ACCD   8   8   STA $1F56         ; Publish the step.
05:ACD0   8   8   JSL $04B94A
05:ACD4   8   8   JML $04BCA2       ; End through the common update.
```

### 05:ACE2

Dispatch four bomb phases.

```asm
; Source    M   X   Instruction       Interpretation
05:ACE2   8   8   LDX $03
05:ACE4   8   8   JMP ($ACE7,X)     ; Use the unscaled step byte to select a bank $05 word.
```

### 05:ACEF

Begin a three-success bomb sequence.

```asm
; Source    M   X   Instruction       Interpretation
05:ACEF   8   8   JSL $02E13F       ; Face the player.
05:ACF3   8   8   LDA #$03
05:ACF5   8   8   STA $3A           ; Set the remaining count to three.
05:ACF7   8   8   LDA #$02
05:ACF9   8   8   STA $03           ; Wait for the first release marker.
05:ACFB   8   8   LDA #$01
05:ACFD   8   8   STA $1F58         ; Select pose one.
05:AD00   8   8   JSL $04B967
05:AD04   8   8   RTS
```

### 05:AD05

Request a bomb on marker bit six.

```asm
; Source    M   X   Instruction       Interpretation
05:AD05   8   8   LDA $0F
05:AD07   8   8   BIT #$40
05:AD09   8   8   BEQ $05:AD18      ; No release without bit six.
05:AD0B   8   8   LDA #$04
05:AD0D   8   8   STA $03           ; Advance to the end-marker test before trying allocation.
05:AD0F   8   8   JSR $B0FC         ; The helper decrements the remaining count only after success.
05:AD12   8   8   LDA #$58
05:AD14   8   8   JSL $018000
05:AD18   8   8   RTS
```

### 05:AD19

Repeat while successful allocations are still owed.

```asm
; Source    M   X   Instruction       Interpretation
05:AD19   8   8   LDA $0F
05:AD1B   8   8   BPL $05:AD33      ; Wait for terminal bit seven.
05:AD1D   8   8   LDA $3A
05:AD1F   8   8   BEQ $05:AD26      ; Only a zero count starts recovery.
05:AD21   8   8   LDA #$02
05:AD23   8   8   STA $03           ; Otherwise return to the release-marker phase.
05:AD25   8   8   RTS
```

### 05:AD26

Begin bomb recovery.

```asm
; Source    M   X   Instruction       Interpretation
05:AD26   8   8   LDA #$06
05:AD28   8   8   STA $03           ; Select the last bomb step.
05:AD2A   8   8   LDA #$02
05:AD2C   8   8   STA $1F58         ; Select pose two.
05:AD2F   8   8   JSL $04B967
05:AD33   8   8   RTS
```

### 05:AD34

Queue a ram after the bomb recovery pose.

```asm
; Source    M   X   Instruction       Interpretation
05:AD34   8   8   LDA $0F
05:AD36   8   8   BPL $05:AD4F      ; Wait for the terminal marker.
05:AD38   8   8   LDA #$78
05:AD3A   8   8   STA $39           ; Store 120 visits.
05:AD3C   8   8   LDA #$08
05:AD3E   8   8   STA $02           ; Return to the chooser.
05:AD40   8   8   LDA #$01
05:AD42   8   8   STA $03           ; Odd history selects only the ram pair.
05:AD44   8   8   STA $35           ; Inhibit facing changes during this wait.
05:AD46   8   8   LDA #$00
05:AD48   8   8   STA $1F58
05:AD4B   8   8   JSL $04B967
05:AD4F   8   8   RTS
```

### 05:AD50

Both ram offsets share a five-step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:AD50   8   8   LDX $03
05:AD52   8   8   JMP ($AD55,X)     ; The action stays available to the movement helper.
```

### 05:AD5F

Probe ahead and start the ram immediately.

```asm
; Source    M   X   Instruction       Interpretation
05:AD5F   8   8   STZ $3C           ; Clear both ram flags.
05:AD61   8   8   LDY #$D0
05:AD63   8   8   LDA $11
05:AD65   8   8   BIT #$40
05:AD67   8   8   BEQ $05:AD6B      ; Use negative 48 for left and positive 48 for right.
05:AD69   8   8   LDY #$30
05:AD6B   8   8   STY $29           ; Save the signed probe offset.
05:AD6D   8   8   STZ $2A
05:AD6F   8   8   JSL $04BE4F       ; Probe at the forward point.
05:AD73   8   8   BIT #$03
05:AD75   8   8   BEQ $05:AD7B      ; Skip the movement veto if both low bits are clear.
05:AD77   8   8   LDA #$01
05:AD79   8   8   TSB $3C           ; Set movement-veto bit zero otherwise.
05:AD7B   8   8   LDA #$02
05:AD7D   8   8   STA $03           ; Store wind-up phase two.
05:AD7F   8   8   STZ $1A           ; Clear both horizontal velocity bytes.
05:AD81   8   8   STZ $1B
05:AD83   8   8   LDA #$03
05:AD85   8   8   STA $1F58
05:AD88   8   8   JSL $04B967
05:AD8C   8   8   LDA #$31
05:AD8E   8   8   JSL $01802B
05:AD92   8   8   JSR $B087         ; Fall through to the first acceleration visit.
05:AD95   8   8   JSR $B02B
05:AD98   8   8   LDA $0F
05:AD9A   8   8   BPL $05:ADA3      ; Wait for the terminal wind-up marker.
05:AD9C   8   8   LDA #$04
05:AD9E   8   8   STA $03           ; Enter moving contact phase.
05:ADA0   8   8   JSR $B115         ; Make one request for the frontal child.
05:ADA3   8   8   RTS
```

### 05:ADA4

Detect impact after another movement step.

```asm
; Source    M   X   Instruction       Interpretation
05:ADA4   8   8   JSR $B087         ; Apply movement if permitted.
05:ADA7   8   8   JSR $B02B
05:ADAA   8   8   JSL $04BE4F       ; Probe the forward location again.
05:ADAE   8   8   BIT #$03
05:ADB0   8   8   BEQ $05:ADCA      ; Both low bits clear means continue.
05:ADB2   8   8   LDA #$32
05:ADB4   8   8   LDX #$02
05:ADB6   8   8   LDY #$01
05:ADB8   8   8   JSL $04D577       ; Request impact handling.
05:ADBC   8   8   LDA #$32
05:ADBE   8   8   STA $39           ; Start fifty visits.
05:ADC0   8   8   LDA #$06
05:ADC2   8   8   STA $03           ; Select the impact wait.
05:ADC4   8   8   LDA #$49
05:ADC6   8   8   JSL $018000
05:ADCA   8   8   RTS
```

### 05:ADCB

Handle a player-state exception during the impact wait.

```asm
; Source    M   X   Instruction       Interpretation
05:ADCB   8   8   DEC $39
05:ADCD   8   8   BEQ $05:ADE4      ; Expiry takes precedence over the player checks.
05:ADCF   8   8   LDA $09DA
05:ADD2   8   8   CMP #$12
05:ADD4   8   8   BNE $05:ADFF      ; Require player state $12.
05:ADD6   8   8   LDA $0A43
05:ADD9   8   8   BNE $05:ADFF      ; Require $0A43 zero.
05:ADDB   8   8   JSL $04D1CA       ; Invoke the player-control service.
05:ADDF   8   8   LDA #$02
05:ADE1   8   8   TSB $3C           ; Remember that request in flag bit one.
05:ADE3   8   8   RTS
```

### 05:ADE4

Start braking and pair any outstanding control request.

```asm
; Source    M   X   Instruction       Interpretation
05:ADE4   8   8   LDA #$08
05:ADE6   8   8   STA $03           ; Select step eight.
05:ADE8   8   8   LDA #$04
05:ADEA   8   8   STA $1F58
05:ADED   8   8   JSL $04B967
05:ADF1   8   8   LDA $3C
05:ADF3   8   8   BIT #$02
05:ADF5   8   8   BEQ $05:ADFF      ; Without bit one skip the paired call.
05:ADF7   8   8   AND #$FD
05:ADF9   8   8   STA $3C           ; Clear the outstanding flag.
05:ADFB   8   8   JSL $04D1EF       ; Invoke the paired release service.
05:ADFF   8   8   RTS
```

### 05:AE00

Restore unrestricted choice after braking.

```asm
; Source    M   X   Instruction       Interpretation
05:AE00   8   8   LDA $0F
05:AE02   8   8   BPL $05:AE17      ; Wait for the terminal marker.
05:AE04   8   8   LDA #$30
05:AE06   8   8   STA $39           ; Set 48 visits.
05:AE08   8   8   LDA #$08
05:AE0A   8   8   STA $02           ; Select the chooser.
05:AE0C   8   8   STZ $03           ; Clear history.
05:AE0E   8   8   LDA #$00
05:AE10   8   8   STA $1F58
05:AE13   8   8   JSL $04B967
05:AE17   8   8   RTS
```

### 05:B087

Check the movement veto.

```asm
; Source    M   X   Instruction       Interpretation
05:B087   8   8   LDA $3C
05:B089   8   8   LSR A             ; Shift bit zero into carry.
05:B08A   8   8   BCC $05:B08D      ; Clear carry permits motion. A set bit returns without integrating.
05:B08C   8   8   RTS
```

### 05:B08D

Compare the magnitude of the high velocity byte only.

```asm
; Source    M   X   Instruction       Interpretation
05:B08D   8   8   LDA $1B           ; Load the high byte of the signed 8.8 speed.
05:B08F   8   8   BPL $05:B094      ; Negate only this byte if negative.
05:B091   8   8   EOR #$FF
05:B093   8   8   INC A
05:B094   8   8   CMP #$04
05:B096   8   8   BEQ $05:B0B3      ; Equality to four skips acceleration. The low byte does not contribute to this comparison.
05:B098   8   8   REP #$20
05:B09A  16   8   LDA $11
05:B09C  16   8   BIT #$0040
05:B09F  16   8   BNE $05:B0A9      ; Facing bit six selects addition.
05:B0A1  16   8   LDA $1A
05:B0A3  16   8   SEC
05:B0A4  16   8   SBC #$0020        ; Subtract 32 subpixels on the leftward path.
05:B0A7  16   8   BRA $05:B0AF      ; Join the word store.
```

### 05:B0A9

Apply the rightward acceleration.

```asm
; Source    M   X   Instruction       Interpretation
05:B0A9  16   8   LDA $1A
05:B0AB  16   8   CLC
05:B0AC  16   8   ADC #$0020        ; Add 32 subpixels.
05:B0AF  16   8   STA $1A           ; Store the resulting horizontal velocity.
05:B0B1  16   8   SEP #$20
```

### 05:B0B3

Distinguish the two ram movement paths.

```asm
; Source    M   X   Instruction       Interpretation
05:B0B3   8   8   LDA $02
05:B0B5   8   8   CMP #$04
05:B0B7   8   8   BEQ $05:B0BE      ; Offset four takes the two-axis helper.
05:B0B9   8   8   JSL $02D7F3       ; Offset two integrates horizontal velocity only.
05:B0BD   8   8   RTS
```

### 05:B0BE

Advance using the general movement helper.

```asm
; Source    M   X   Instruction       Interpretation
05:B0BE   8   8   JSL $02D6F8       ; This path updates both rates before position integration.
05:B0C2   8   8   RTS
```

### 05:AE18

Dispatch five shield phases.

```asm
; Source    M   X   Instruction       Interpretation
05:AE18   8   8   LDX $03
05:AE1A   8   8   JMP ($AE1D,X)     ; Step offsets zero through eight select five words.
```

### 05:AE27

Select one shield duration and pulse variant from the same index.

```asm
; Source    M   X   Instruction       Interpretation
05:AE27   8   8   JSL $02E13F       ; Face the player.
05:AE2B   8   8   LDA #$02
05:AE2D   8   8   STA $03
05:AE2F   8   8   LDA #$01
05:AE31   8   8   STA $28           ; Use receiver one while shielding.
05:AE33   8   8   STA $1F57         ; Save the same receiver for the hit-timer restore path.
05:AE36   8   8   JSL $04BE35
05:AE3A   8   8   AND #$03          ; Keep the low two random bits.
05:AE3C   8   8   TAX
05:AE3D   8   8   LDA $EDF6,X       ; Read 180, 140, 100 or 80 from the four-byte duration table.
05:AE40   8   8   STA $39           ; Set the shield timer.
05:AE42   8   8   LDA $EDFA,X       ; The adjacent four-byte table returns pulse indices zero through three.
05:AE45   8   8   STA $3A           ; Save the selected child index.
05:AE47   8   8   LDA #$05
05:AE49   8   8   STA $1F58
05:AE4C   8   8   JSL $04B967
05:AE50   8   8   RTS
```

### 05:AE51

Restore the normal receiver before the pulse marker.

```asm
; Source    M   X   Instruction       Interpretation
05:AE51   8   8   JSR $B075
05:AE54   8   8   DEC $39           ; Decrement the shield duration.
05:AE56   8   8   BNE $05:AE72      ; Continue shielding until zero.
05:AE58   8   8   LDA #$04
05:AE5A   8   8   STA $03           ; Enter the pulse marker wait.
05:AE5C   8   8   LDA $11
05:AE5E   8   8   AND #$FD
05:AE60   8   8   STA $11           ; Clear flag bit one.
05:AE62   8   8   LDA #$1D
05:AE64   8   8   STA $28           ; Set receiver $1D.
05:AE66   8   8   STA $1F57         ; Update its saved copy.
05:AE69   8   8   LDA #$07
05:AE6B   8   8   STA $1F58
05:AE6E   8   8   JSL $04B967
05:AE72   8   8   RTS
```

### 05:AE73

Attempt one pulse on bit six.

```asm
; Source    M   X   Instruction       Interpretation
05:AE73   8   8   LDA $0F
05:AE75   8   8   BIT #$40
05:AE77   8   8   BEQ $05:AE86      ; A missing marker returns.
05:AE79   8   8   JSR $B0E5         ; Request subtype four.
05:AE7C   8   8   LDA #$06
05:AE7E   8   8   STA $03           ; Advance even if the child allocation failed.
05:AE80   8   8   LDA #$04
05:AE82   8   8   JSL $01802B
05:AE86   8   8   RTS
```

### 05:AE87

Begin unshielding at the terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
05:AE87   8   8   LDA $0F
05:AE89   8   8   BPL $05:AE86      ; A clear terminal bit returns via $AE86.
05:AE8B   8   8   LDA #$08
05:AE8D   8   8   STA $03           ; Set step eight.
05:AE8F   8   8   LDA #$06
05:AE91   8   8   STA $1F58         ; Select recovery pose six.
05:AE94   8   8   JSL $04B967
05:AE98   8   8   RTS
```

### 05:AE99

Select ram-only history after the shield.

```asm
; Source    M   X   Instruction       Interpretation
05:AE99   8   8   LDA $0F
05:AE9B   8   8   BPL $05:AEB2      ; Wait for the terminal marker.
05:AE9D   8   8   LDA #$3C
05:AE9F   8   8   STA $39           ; Set sixty visits.
05:AEA1   8   8   LDA #$08
05:AEA3   8   8   STA $02           ; Select the chooser.
05:AEA5   8   8   LDA #$01
05:AEA7   8   8   STA $03           ; Set odd history to restrict the draw.
05:AEA9   8   8   LDA #$00
05:AEAB   8   8   STA $1F58
05:AEAE   8   8   JSL $04B967
05:AEB2   8   8   RTS
```

### 05:AEB3

Choose based on the previous action once the timer expires.

```asm
; Source    M   X   Instruction       Interpretation
05:AEB3   8   8   LDA $35
05:AEB5   8   8   BNE $05:AEBB      ; A set facing gate skips reorientation.
05:AEB7   8   8   JSL $02E13F       ; Otherwise face the player before the countdown.
05:AEBB   8   8   DEC $39
05:AEBD   8   8   BNE $05:AEEF      ; A nonzero remainder prevents a draw.
05:AEBF   8   8   STZ $35           ; Clear the facing gate.
05:AEC1   8   8   LDA $03
05:AEC3   8   8   BEQ $05:AEE4      ; Zero history uses the full draw.
05:AEC5   8   8   LSR A
05:AEC6   8   8   BCS $05:AED7      ; Odd history uses the ram pair.
05:AEC8   8   8   JSL $04BE35
05:AECC   8   8   AND #$01
05:AECE   8   8   BEQ $05:AEDF      ; Nonzero even history picks bomb on zero or shield on one.
05:AED0   8   8   LDA #$06
05:AED2   8   8   STA $02           ; Commit shield offset six.
05:AED4   8   8   STZ $03           ; Clear the action step.
05:AED6   8   8   RTS
```

### 05:AED7

Produce one of the two ram offsets.

```asm
; Source    M   X   Instruction       Interpretation
05:AED7   8   8   JSL $04BE35
05:AEDB   8   8   AND #$01          ; Keep one random bit.
05:AEDD   8   8   INC A             ; Add one before doubling, producing offsets two and four.
05:AEDE   8   8   ASL A
05:AEDF   8   8   STA $02           ; Store the selected action. The even-history zero case also joins here.
05:AEE1   8   8   STZ $03           ; Clear the step.
05:AEE3   8   8   RTS
```

### 05:AEE4

Unrestricted action draw.

```asm
; Source    M   X   Instruction       Interpretation
05:AEE4   8   8   JSL $04BE35
05:AEE8   8   8   AND #$03          ; Keep two random bits.
05:AEEA   8   8   ASL A             ; Form byte offsets zero, two, four and six.
05:AEEB   8   8   STA $02           ; Store the action.
05:AEED   8   8   STZ $03           ; Reset the step.
05:AEEF   8   8   RTS
```

### 05:AEF0

Dispatch five wreck phases.

```asm
; Source    M   X   Instruction       Interpretation
05:AEF0   8   8   LDX $3B
05:AEF2   8   8   JMP ($AEF5,X)     ; Use +$3B as a separate even offset.
```

### 05:AEFF

Wait for the ground flag when the movement gate is set.

```asm
; Source    M   X   Instruction       Interpretation
05:AEFF   8   8   LDA $2F
05:AF01   8   8   BEQ $05:AF16      ; Zero bypasses the floor wait.
05:AF03   8   8   JSL $02D6F8       ; Apply motion.
05:AF07   8   8   JSL $04C0F7       ; Resolve collision.
05:AF0B   8   8   LDA $2B
05:AF0D   8   8   BIT #$04
05:AF0F   8   8   BNE $05:AF14      ; Ground bit two permits the next step.
05:AF11   8   8   JMP $AF7B         ; Otherwise use the common update tail.
```

### 05:AF14

Initialize the wreck countdown and reset completion bits.

```asm
; Source    M   X   Instruction       Interpretation
05:AF14   8   8   STZ $2F           ; Clear the movement gate.
05:AF16   8   8   LDA #$00
05:AF18   8   8   STA $1F58
05:AF1B   8   8   JSL $04B967
05:AF1F   8   8   LDA #$3C
05:AF21   8   8   STA $39           ; Set the timer to sixty.
05:AF23   8   8   LDA #$80
05:AF25   8   8   TSB $1F5F         ; Set the shared transition flag.
05:AF28   8   8   LDA $38
05:AF2A   8   8   TSB $11
05:AF2C   8   8   LDA #$02
05:AF2E   8   8   STA $3B           ; Select the countdown phase.
05:AF30   8   8   JSL $02DFF7
05:AF34   8   8   REP #$30          ; Use word indices for both buffer loops.
05:AF36  16  16   LDX #$00DE
05:AF39  16  16   LDA #$7FFF
05:AF3C  16  16   STA $7FC960,X
05:AF40  16  16   DEX
05:AF41  16  16   DEX
05:AF42  16  16   BPL $05:AF3C      ; Descend by two through offset zero.
05:AF44  16  16   LDX #$003E
05:AF47  16  16   STA $7FCAC0,X
05:AF4B  16  16   DEX
05:AF4C  16  16   DEX
05:AF4D  16  16   BPL $05:AF47      ; Complete the second bounded word loop.
05:AF4F  16  16   SEP #$20
05:AF51   8  16   STZ $1F57         ; Reset both low completion bits by clearing the byte.
05:AF54   8  16   BRA $05:AF7B      ; Enter the common visibility and update tail.
```

### 05:AF56

Count down before consulting transition progress.

```asm
; Source    M   X   Instruction       Interpretation
05:AF56   8   8   JSR $B050         ; Allow the periodic effect request.
05:AF59   8   8   LDA $39
05:AF5B   8   8   BEQ $05:AF61      ; Only a visit starting at zero reads the flags.
05:AF5D   8   8   DEC $39           ; The decrement to zero still joins the ordinary tail.
05:AF5F   8   8   BRA $05:AF7B      ; Continue updating.
```

### 05:AF61

Advance only when both low completion bits are set.

```asm
; Source    M   X   Instruction       Interpretation
05:AF61   8   8   LDA $1F57
05:AF64   8   8   AND #$03          ; Isolate bits zero and one.
05:AF66   8   8   CMP #$03
05:AF68   8   8   BNE $05:AF77      ; Missing bits invoke the shared progress routine.
05:AF6A   8   8   LDA #$04
05:AF6C   8   8   STA $3B           ; Select phase four.
05:AF6E   8   8   LDA #$08
05:AF70   8   8   STA $1F18         ; Publish the next transfer selector.
05:AF73   8   8   JML $00B1DC       ; Tail-call the transfer service.
```

### 05:AF77

Run the first progress gate and common update.

```asm
; Source    M   X   Instruction       Interpretation
05:AF77   8   8   JSL $02E1FD       ; Try to advance incomplete channels.
05:AF7B   8   8   JSL $02D636       ; Refresh visibility.
05:AF7F   8   8   JSL $04B94A
05:AF83   8   8   JML $04BCA2       ; End through the common update.
```

### 05:AF87

Reconfigure the slot once the transfer gate clears.

```asm
; Source    M   X   Instruction       Interpretation
05:AF87   8   8   LDA $0040
05:AF8A   8   8   BNE $05:AFD8      ; Keep waiting while $0040 is nonzero.
05:AF8C   8   8   REP #$30          ; Select word A and indices for two bounded block moves.
05:AF8E  16  16   PHB
05:AF8F  16  16   LDX #$CB60
05:AF92  16  16   LDY #$C960
05:AF95  16  16   LDA #$00DF
05:AF98  16  16   MVN $7F,$7F
05:AF9B  16  16   LDX #$0480
05:AF9E  16  16   LDY #$CAC0
05:AFA1  16  16   LDA #$003F
05:AFA4  16  16   MVN $00,$7F
05:AFA7  16  16   PLB               ; Restore DB after the transfers.
05:AFA8  16  16   SEP #$10          ; Narrow indices only.
05:AFAA  16   8   LDX #$3E
05:AFAC  16   8   LDA #$7FFF
05:AFAF  16   8   STA $0480,X
05:AFB2  16   8   DEX
05:AFB3  16   8   DEX
05:AFB4  16   8   BNE $05:AFAF      ; The word loop stops when the decremented index becomes zero.
05:AFB6  16   8   SEP #$20          ; Restore byte A before the position adjustment.
05:AFB8   8   8   LDA #$01
05:AFBA   8   8   STA $00A1
05:AFBD   8   8   LDA $08           ; Read only the low Y byte.
05:AFBF   8   8   CLC
05:AFC0   8   8   ADC #$10
05:AFC2   8   8   STA $08           ; Add sixteen modulo 256 without carrying into +$09.
05:AFC4   8   8   LDA #$77
05:AFC6   8   8   STA $16
05:AFC8   8   8   LDA #$06
05:AFCA   8   8   STA $3B           ; Select phase six.
05:AFCC   8   8   STZ $1F57         ; Clear both progress bits for another pass.
05:AFCF   8   8   LDA #$00
05:AFD1   8   8   STA $1F58         ; Reset the pose selector.
05:AFD4   8   8   JSL $04B967
05:AFD8   8   8   RTL
```

### 05:AFD9

Require the second completion pair before a final wait.

```asm
; Source    M   X   Instruction       Interpretation
05:AFD9   8   8   LDA $1F57
05:AFDC   8   8   AND #$03
05:AFDE   8   8   CMP #$03
05:AFE0   8   8   BNE $05:AFEE      ; Missing either bit continues progress.
05:AFE2   8   8   LDA #$1E
05:AFE4   8   8   STA $39           ; Store thirty.
05:AFE6   8   8   LDA #$08
05:AFE8   8   8   STA $3B           ; Enter phase eight.
05:AFEA   8   8   JML $02D636       ; Refresh visibility.
```

### 05:AFEE

Update the incomplete second pass.

```asm
; Source    M   X   Instruction       Interpretation
05:AFEE   8   8   JSL $02E1FD       ; Invoke the same progress service.
05:AFF2   8   8   JML $02D636       ; Refresh visibility.
```

### 02:E1FD

Gate transition work by the scheduler counter.

```asm
; Source    M   X   Instruction       Interpretation
02:E1FD   8   8   LDA $09CB
02:E200   8   8   AND #$07
02:E202   8   8   BNE $02:E218      ; Only visits with low three counter bits zero can update progress.
02:E204   8   8   LDA $1F57
02:E207   8   8   BIT #$01
02:E209   8   8   BNE $02:E20E      ; Skip a completed first channel.
02:E20B   8   8   JSR $E219         ; Run the first channel.
02:E20E   8   8   LDA $1F57
02:E211   8   8   BIT #$02
02:E213   8   8   BNE $02:E218      ; Skip a completed second channel.
02:E215   8   8   JSR $E232         ; Run the second channel.
02:E218   8   8   RTL
```

### 02:E219

Set completion bit zero on carry clear.

```asm
; Source    M   X   Instruction       Interpretation
02:E219   8   8   REP #$30
02:E21B  16  16   LDA #$0070
02:E21E  16  16   STA $0008         ; Supply the first count.
02:E221  16  16   LDX #$0020
02:E224  16  16   JSL $02E016       ; Call the transition service with word indices.
02:E228  16  16   SEP #$30
02:E22A   8   8   BCS $02:E231      ; Carry set leaves the bit pending.
02:E22C   8   8   LDA #$01
02:E22E   8   8   TSB $1F57         ; Set bit zero without disturbing bit one.
02:E231   8   8   RTS
```

### 02:E232

Set completion bit one independently.

```asm
; Source    M   X   Instruction       Interpretation
02:E232   8   8   REP #$30
02:E234  16  16   LDA #$0020
02:E237  16  16   STA $0008         ; Supply the second count.
02:E23A  16  16   LDX #$0180
02:E23D  16  16   JSL $02E016       ; Invoke the same service with a different offset.
02:E241  16  16   SEP #$30
02:E243   8   8   BCS $02:E24A      ; Carry set leaves the second bit pending.
02:E245   8   8   LDA #$02
02:E247   8   8   TSB $1F57         ; Set bit one.
02:E24A   8   8   RTS
```

### 05:AFF6

Replace the armor in its existing slot after thirty visits.

```asm
; Source    M   X   Instruction       Interpretation
05:AFF6   8   8   DEC $39
05:AFF8   8   8   BNE $05:B027      ; A remaining count skips replacement.
05:AFFA   8   8   REP #$10
05:AFFC   8  16   LDX #$00A0
05:AFFF   8  16   LDY #$001C
05:B002   8  16   JSL $01804A
05:B006   8  16   SEP #$10
05:B008   8   8   LDA #$22
05:B00A   8   8   JSL $0084BC
05:B00E   8   8   LDA #$61
05:B010   8   8   STA $0A           ; Store ID $61 in the current slot.
05:B012   8   8   LDA #$80
05:B014   8   8   TRB $1F5F         ; Clear the shared transition bit.
05:B017   8   8   LDA #$02
05:B019   8   8   STA $0B           ; Set subtype two for the pilot branch.
05:B01B   8   8   STZ $01           ; Clear main state, action and step without clearing the slot header.
05:B01D   8   8   STZ $02
05:B01F   8   8   STZ $03
05:B021   8   8   STZ $1F54         ; Clear global main and action bytes. The adjacent step byte is not written here.
05:B024   8   8   STZ $1F55
05:B027   8   8   JML $02D636       ; Tail-call the visibility routine.
```

### 80:FCEC

Forward the replacement selector.

```asm
; Source    M   X   Instruction       Interpretation
80:FCEC   8   8   JSL $05A2D2       ; Enemy $61 calls the shared pilot root.
80:FCF0   8   8   RTS
```

### 05:A2D2

Choose the pilot variant by subtype.

```asm
; Source    M   X   Instruction       Interpretation
05:A2D2   8   8   LDX $0B
05:A2D4   8   8   JMP ($A2D7,X)     ; Offset two selects the second word.
```

### 05:A44C

Dispatch the pilot in the retained slot.

```asm
; Source    M   X   Instruction       Interpretation
05:A44C   8   8   LDX $01
05:A44E   8   8   JMP ($A451,X)     ; Main state zero enters pilot setup.
```

### 05:A474

Choose setup or refill.

```asm
; Source    M   X   Instruction       Interpretation
05:A474   8   8   LDX $02
05:A476   8   8   JMP ($A479,X)     ; Offset zero selects the stage check.
```

### 05:A47D

Keep the stage nine gate separate.

```asm
; Source    M   X   Instruction       Interpretation
05:A47D   8   8   LDA $1FAE
05:A480   8   8   CMP #$09
05:A482   8   8   BNE $05:A494      ; The stream $0E route bypasses the stage nine wait.
05:A484   8   8   LDA $0040
05:A487   8   8   BEQ $05:A48A      ; The latter checks a transfer gate before continuing.
05:A489   8   8   RTL
```

### 05:A494

Initialize the pilot and start the second HP sequence.

```asm
; Source    M   X   Instruction       Interpretation
05:A494   8   8   JSL $02E15C       ; The common setup now uses ID $61.
05:A498   8   8   LDA $28
05:A49A   8   8   STA $1F57         ; Publish receiver $1C from its initializer record.
05:A49D   8   8   LDA #$00
05:A49F   8   8   STA $7FCD91
05:A4A3   8   8   STZ $01           ; Keep the pilot in the entrance state.
05:A4A5   8   8   LDA #$02
05:A4A7   8   8   STA $02           ; Advance the local action to refill.
05:A4A9   8   8   LDA #$06
05:A4AB   8   8   STA $12
05:A4AD   8   8   STZ $18
05:A4AF   8   8   STZ $10
05:A4B1   8   8   LDA #$29
05:A4B3   8   8   STA $11
05:A4B5   8   8   STA $38
05:A4B7   8   8   JSL $02E13F
05:A4BB   8   8   REP #$20
05:A4BD  16   8   LDA #$EDBB
05:A4C0  16   8   STA $20           ; Install descriptor $EDBB.
05:A4C2  16   8   LDA #$F1D7
05:A4C5  16   8   STA $31
05:A4C7  16   8   TDC
05:A4C8  16   8   STA $1F1F         ; Publish the same direct-page address.
05:A4CB  16   8   SEP #$20
05:A4CD   8   8   STZ $27           ; Clear HP.
05:A4CF   8   8   LDA #$02
05:A4D1   8   8   STA $39           ; Start with two visits per tick.
05:A4D3   8   8   STZ $37
05:A4D5   8   8   LDA #$00
05:A4D7   8   8   JSL $04B967
05:A4DB   8   8   BRA $05:A506      ; Enter the visibility tail without another state dispatch.
```

### 05:A4DD

Fill pilot HP in steps of one.

```asm
; Source    M   X   Instruction       Interpretation
05:A4DD   8   8   DEC $39
05:A4DF   8   8   BNE $05:A506      ; A nonzero count takes the tail.
05:A4E1   8   8   LDA #$02
05:A4E3   8   8   STA $39           ; Reload two.
05:A4E5   8   8   LDA $27
05:A4E7   8   8   AND #$7F
05:A4E9   8   8   CMP #$20
05:A4EB   8   8   BEQ $05:A4FA      ; Check for 32 before increasing HP.
05:A4ED   8   8   INC A
05:A4EE   8   8   ORA #$80
05:A4F0   8   8   STA $27           ; Store the incremented HP and flag.
05:A4F2   8   8   LDA #$15
05:A4F4   8   8   JSL $01802B
05:A4F8   8   8   BRA $05:A506      ; Join the tail.
```

### 05:A4FA

Begin pilot combat on a later dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:A4FA   8   8   LDA #$02
05:A4FC   8   8   STA $01           ; Select main state two.
05:A4FE   8   8   STZ $02
05:A500   8   8   STZ $03           ; Reset the step.
05:A502   8   8   JSL $04D1EF       ; Invoke the player release service.
05:A506   8   8   JSL $02D636
05:A50A   8   8   JSL $04B94A
05:A50E   8   8   JML $04BCA2       ; Finish the update.
```

### 05:B0C3

Try to allocate linked effect $22.

```asm
; Source    M   X   Instruction       Interpretation
05:B0C3   8   8   REP #$10
05:B0C5   8  16   JSL $02D859       ; The effect allocator scans forty $20-byte slots from $1818 and leaves X wide.
05:B0C9   8  16   BNE $05:B112      ; Failure skips all effect writes.
05:B0CB   8  16   INC $0000,X       ; Activate the new slot.
05:B0CE   8  16   LDA #$22
05:B0D0   8  16   STA $000A,X       ; Store ID $22.
05:B0D3   8  16   STZ $0018,X
05:B0D6   8  16   LDA $16
05:B0D8   8  16   STA $0016,X
05:B0DB   8  16   REP #$20
05:B0DD  16  16   TDC
05:B0DE  16  16   STA $001E,X       ; Copy the armor direct page to effect +$1E.
05:B0E1  16  16   SEP #$20
05:B0E3   8  16   BRA $05:B112      ; Use the common width restore.
```

### 05:B0E5

Allocate the pulse.

```asm
; Source    M   X   Instruction       Interpretation
05:B0E5   8   8   REP #$10
05:B0E7   8  16   JSL $02D8DE       ; Request a projectile.
05:B0EB   8  16   BNE $05:B112      ; Failure skips initialization.
05:B0ED   8  16   JSR $B127         ; Apply shared fields.
05:B0F0   8  16   LDA $3A
05:B0F2   8  16   STA $0037,X       ; Copy the chosen pulse index.
05:B0F5   8  16   LDA #$04
05:B0F7   8  16   STA $000B,X       ; Select subtype four.
05:B0FA   8  16   BRA $05:B112      ; Restore widths.
```

### 05:B0FC

Charge a bomb against the counter only after success.

```asm
; Source    M   X   Instruction       Interpretation
05:B0FC   8   8   REP #$10
05:B0FE   8  16   JSL $02D8DE       ; Request a projectile.
05:B102   8  16   BNE $05:B112      ; Failure leaves the remaining count unchanged.
05:B104   8  16   JSR $B127         ; Activate and initialize the child.
05:B107   8  16   LDA $3A
05:B109   8  16   DEC A
05:B10A   8  16   STA $3A           ; Store the decremented count.
05:B10C   8  16   STA $0037,X       ; Copy the resulting index two, one or zero.
05:B10F   8  16   STZ $000B,X       ; Subtype zero selects a bomb.
```

### 05:B112

Return to the parent with byte widths.

```asm
; Source    M   X   Instruction       Interpretation
05:B112   8  16   SEP #$30          ; Narrow A and both indices.
05:B114   8   8   RTS
```

### 05:B115

Request the ram contact child.

```asm
; Source    M   X   Instruction       Interpretation
05:B115   8   8   REP #$30
05:B117  16  16   JSL $02D8DE       ; The allocator forces word widths and returns byte A, word X.
```

### 05:B11B

Install the contact subtype only on success.

```asm
; Source    M   X   Instruction       Interpretation
05:B11B   8  16   BNE $05:B112      ; Z clear skips the writes.
05:B11D   8  16   JSR $B127         ; Apply shared fields.
05:B120   8  16   LDA #$02
05:B122   8  16   STA $000B,X       ; Subtype two selects the frontal receiver.
05:B125   8  16   BRA $05:B112      ; Restore byte widths.
```

### 05:B127

Initialize all three projectile variants.

```asm
; Source    M   X   Instruction       Interpretation
05:B127   8  16   INC $0000,X       ; Activate the selected slot.
05:B12A   8  16   LDA #$2E
05:B12C   8  16   STA $000A,X       ; Store projectile ID $2E.
05:B12F   8  16   LDA $16
05:B131   8  16   INC A
05:B132   8  16   STA $0016,X       ; Use the next group after the parent.
05:B135   8  16   LDA $18
05:B137   8  16   STA $0018,X       ; Copy parent +$18.
05:B13A   8  16   LDA $11
05:B13C   8  16   AND #$F9
05:B13E   8  16   ORA $38
05:B140   8  16   CLC
05:B141   8  16   ADC #$04
05:B143   8  16   STA $0011,X       ; Store the adjusted parent flags.
05:B146   8  16   REP #$20
05:B148  16  16   LDA $05
05:B14A  16  16   STA $0005,X       ; Copy integer X.
05:B14D  16  16   LDA $08
05:B14F  16  16   STA $0008,X       ; Copy integer Y.
05:B152  16  16   TDC
05:B153  16  16   STA $0038,X       ; Write the parent slot address in child +$38.
05:B156  16  16   SEP #$20          ; Return byte A and word X.
05:B158   8  16   RTS
```

### 02:D8DE

Search eight projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Normalize word widths.
02:D8E0  16  16   LDX #$1318        ; Start at $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; A zero header word claims the success path.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance by $40 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Scan up to but excluding $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return A=1 with Z clear on failure.
02:D8F7   8  16   RTL
```

### 02:D8F8

Successful allocator return.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Set the default receiver byte.
02:D8FF   8  16   SEP #$22          ; Set M and Z while retaining word X.
02:D901   8  16   RTL
```

### 80:DCB3

Index the projectile dispatch table.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB3  16   8   SEP #$20          ; Restore byte A. The ordinary pass sets byte indices at $DC5F.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Double projectile ID $2E.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Use program-bank word $F934.
```

### 80:FA1F

Forward projectile $2E.

```asm
; Source    M   X   Instruction       Interpretation
80:FA1F   8   8   JSL $05B523       ; Enter the child controller.
80:FA23   8   8   RTS
```

### 05:B523

Dispatch the child main state.

```asm
; Source    M   X   Instruction       Interpretation
05:B523   8   8   LDX $01
05:B525   8   8   JMP ($B528,X)     ; Zero initializes and two runs active logic.
```

### 05:B54D

Select setup by projectile subtype.

```asm
; Source    M   X   Instruction       Interpretation
05:B54D   8   8   LDX $0B
05:B54F   8   8   JMP ($B552,X)     ; The three supported offsets are zero, two and four.
```

### 05:B558

Initialize a bomb from its successful launch index.

```asm
; Source    M   X   Instruction       Interpretation
05:B558   8   8   LDX $37
05:B55A   8   8   LDA $F350,X       ; Index the three signed speed bytes at $06:F350, values minus one, minus three and minus five.
05:B55D   8   8   STA $1B           ; Store the integer speed byte.
05:B55F   8   8   STZ $1A           ; Clear the fraction.
05:B561   8   8   LDA #$10
05:B563   8   8   STA $27
05:B565   8   8   STA $26
05:B567   8   8   REP #$20
05:B569  16   8   LDA #$F33A
05:B56C  16   8   STA $20           ; Install the bomb descriptor.
05:B56E  16   8   LDA #$0600
05:B571  16   8   STA $1C           ; Set upward speed six.
05:B573  16   8   LDA $11
05:B575  16   8   BIT #$0040
05:B578  16   8   BEQ $05:B582      ; A clear facing bit keeps the negative speed.
05:B57A  16   8   LDA $1A
05:B57C  16   8   EOR #$FFFF
05:B57F  16   8   INC A
05:B580  16   8   STA $1A           ; Otherwise negate it.
05:B582  16   8   SEP #$20
05:B584   8   8   LDA #$40
05:B586   8   8   STA $1E           ; Set gravity to 64 subpixels.
05:B588   8   8   LDA #$04
05:B58A   8   8   STA $12
05:B58C   8   8   LDA #$02
05:B58E   8   8   STA $01           ; Select active state.
05:B590   8   8   STZ $02
05:B592   8   8   LDA #$02
05:B594   8   8   STA $28
05:B596   8   8   LDA #$00
05:B598   8   8   JML $04B967       ; Enter the initial pose.
```

### 05:B59C

Initialize the frontal contact child.

```asm
; Source    M   X   Instruction       Interpretation
05:B59C   8   8   REP #$20
05:B59E  16   8   LDA #$F326
05:B5A1  16   8   STA $20           ; Install descriptor $F326.
05:B5A3  16   8   SEP #$20
05:B5A5   8   8   LDA #$08
05:B5A7   8   8   STA $27           ; Set both contact bytes to eight.
05:B5A9   8   8   STA $26
05:B5AB   8   8   STZ $30
05:B5AD   8   8   LDA #$02
05:B5AF   8   8   STA $28
05:B5B1   8   8   LDA #$02
05:B5B3   8   8   STA $01           ; Begin active logic.
05:B5B5   8   8   RTL
```

### 05:B5B6

Initialize the pulse by its four-way index.

```asm
; Source    M   X   Instruction       Interpretation
05:B5B6   8   8   STZ $30
05:B5B8   8   8   LDA #$40
05:B5BA   8   8   TSB $00           ; Set header bit six.
05:B5BC   8   8   LDA #$02
05:B5BE   8   8   STA $28
05:B5C0   8   8   LDX $37
05:B5C2   8   8   LDA $F353,X       ; Read one of four values 10, 8, 6 or 4.
05:B5C5   8   8   STA $27
05:B5C7   8   8   STA $26
05:B5C9   8   8   TXA
05:B5CA   8   8   ASL A             ; Double the same index.
05:B5CB   8   8   TAX
05:B5CC   8   8   REP #$20
05:B5CE  16   8   LDA $F348,X       ; Load a descriptor word from the four-entry table at $06:F348.
05:B5D1  16   8   STA $20
05:B5D3  16   8   SEP #$20
05:B5D5   8   8   LDA #$02
05:B5D7   8   8   STA $01           ; Begin active logic.
05:B5D9   8   8   RTL
```

### 05:B5DA

Choose active behavior by subtype.

```asm
; Source    M   X   Instruction       Interpretation
05:B5DA   8   8   LDX $0B
05:B5DC   8   8   JMP ($B5DF,X)     ; Subtype two resolves to the frontal child.
```

### 05:B6C1

Follow the armor and gate frontal contact by the published action.

```asm
; Source    M   X   Instruction       Interpretation
05:B6C1   8   8   REP #$30
05:B6C3  16  16   LDX $38           ; Load the parent pointer from the child.
05:B6C5  16  16   LDA $0005,X
05:B6C8  16  16   STA $05           ; Refresh integer X.
05:B6CA  16  16   LDA $0008,X
05:B6CD  16  16   STA $08           ; Refresh integer Y.
05:B6CF  16  16   SEP #$30
05:B6D1   8   8   LDA $1F55
05:B6D4   8   8   CMP #$02
05:B6D6   8   8   BEQ $05:B6DC      ; Action two enables the contact branch.
05:B6D8   8   8   CMP #$04
05:B6DA   8   8   BNE $05:B6F0      ; Any action other than two or four retires this child.
05:B6DC   8   8   LDA #$81
05:B6DE   8   8   STA $0E           ; Set the contact latch.
05:B6E0   8   8   LDA $0A43
05:B6E3   8   8   BNE $05:B6ED      ; A nonzero player gate skips the test.
05:B6E5   8   8   JSL $04CB31
05:B6E9   8   8   BEQ $05:B6ED      ; Zero contact does not retire the child.
05:B6EB   8   8   BPL $05:B6F0      ; A positive result retires it.
05:B6ED   8   8   STZ $0E           ; Clear the latch on the retained path.
05:B6EF   8   8   RTL
```

### 05:B6F0

Retire the frontal contact child.

```asm
; Source    M   X   Instruction       Interpretation
05:B6F0   8   8   STZ $0E
05:B6F2   8   8   JML $02D933       ; Enter local slot cleanup.
```

### 05:B5E5

Bomb response when the parent publishes wreck state.

```asm
; Source    M   X   Instruction       Interpretation
05:B5E5   8   8   LDA $1F54         ; Read the published parent main state.
05:B5E8   8   8   CMP #$04
05:B5EA   8   8   BNE $05:B5F1      ; Other values continue the ordinary bomb update.
05:B5EC   8   8   STA $01           ; Copy four into the child main state, selecting retirement for its next dispatch.
05:B5EE   8   8   JMP $B68E         ; Finish the current visit through the projectile tail.
```

### 05:B6F6

Pulse response when the parent publishes wreck state.

```asm
; Source    M   X   Instruction       Interpretation
05:B6F6   8   8   LDA $1F54         ; Read the same published main state.
05:B6F9   8   8   CMP #$04
05:B6FB   8   8   BNE $05:B700      ; Other values continue pulse logic.
05:B6FD   8   8   STA $01           ; Copy four to the child main state and return immediately.
05:B6FF   8   8   RTL
```

### 05:B769

Release a child on the state-four dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:B769   8   8   JML $02D933       ; Enter the shared slot-clear routine. It zeros the words at offsets $00, $02, $0E and $2C.
```

## Sources

- `docs/bosses/encounters/X3-VileMkII.md`
- `docs/levels/native-stage-variants.md`
- `EnemyExtractor/RomImage.cs`
- `XSharp.Bosses.X3/Controllers/VileMkIIControl.cs`
- `XSharp.Bosses.X3/VileMkII.cs`
- `XSharp.Bosses.X3/VileMkIIShot.cs`
- `XSharp.Tests/VileMkIITests.cs`

## Open questions

- VileMkIIControl.Advance bounds both ram directions at four pixels per update. The native acceleration gate compares the absolute value of the high byte only. Starting from zero, with bit 0 of +$3C clear and no other acceleration, the leftward sequence first reaches high byte $FC at minus $0320 after 25 steps, while the rightward sequence reaches $0400 after 32. A terrain hit can end this earlier. No trajectory was replayed.
- The managed bomb marker consumes a count before VileMkIIShot.Fire attempts creation. A failed native allocation preserves +$3A, letting the next end marker request another bomb cycle. The pulse and ram paths advance even if allocation fails. Actual pool contention remains unmeasured.
- The managed Wreck and Change timers use 256 and 286 updates. Native progress depends on the ground flag, two completion bits, a transfer gate and the low three bits of $09CB. The Y adjustment writes only the low byte. No original scene capture establishes parity or a visible mismatch. Individual child flight, special status subroutines and later pilot attacks are outside this slice.
