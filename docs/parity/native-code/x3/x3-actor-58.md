# X3 — Volt Catfish room gates, attack handshakes and defeat

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 3 selector $58 reaches $13:EA67 through the program-bank bridge at $80:FCBF. The five-byte metadata row at $06:E441 and the two ROM placements corroborate the existing Volt Catfish identification. Stage $05 record 150 at $3C:E4B7 is (3488,2928), and stage $0C record 71 at $3C:FA8E is (3200,1152). Both carry parameter zero and source flags 4. The rematch decision reads the stage. The body executes its selected action before checking weapons and publishing its state to children. Three distinct acknowledgement bits gate the volley. Charge attempts 24 pulse allocations over 328 body updates when uninterrupted. The normal already-cleared branch reaches the same progression writes as completed defeat.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Boss direct page | +$01 | 1 | Outer mode. Even values 0 through $0A are byte displacements, including active 2 and defeat 4. | `13:EA67`, `13:EBD1`, `13:EC4E` |
| Boss direct page | +$02 | 1 | Even admission or battle action. Battle offsets select idle, jump, shot, volley, charge or stun. | `13:EA9A`, `13:EB3D`, `13:EBF4`, `13:EC2E`, `13:EC69` |
| Boss direct page | +$03 | 1 | Even step within the current action. Pull is $0A in action 6. | `13:EB43`, `13:EE69`, `13:EC6E` |
| Boss direct page | +$05 | 2 | Integer X in pixels. Relocation and child copies leave the preceding fractional byte unchanged. | `13:EB19`, `13:EEED`, `13:F1E8`, `13:F1EA` |
| Boss direct page | +$08 | 2 | Integer Y in pixels. Camera-relative spawn uses top minus 32. | `13:EB22`, `13:EB75`, `13:F1ED`, `13:F1EF` |
| Boss direct page | +$0F | 1 | Animation flags. Bit 6 permits release and bit 7 ends the current animation step. | `13:EBA6`, `13:ED0E`, `13:EDAC`, `13:EE0A`, `13:EE41` |
| Boss direct page | +$11 | 1 | Facing bit 6 is preserved when base attributes or flashing values replace other bits. | `13:EB09`, `13:EC58`, `13:EDE0`, `13:F10E`, `13:F114` |
| Boss direct page | +$1A | 2 | Signed horizontal velocity in units of one pixel divided by 256 per update. Dash changes only this axis. | `13:ECEB`, `13:EEF8`, `13:F014`, `13:F016` |
| Boss direct page | +$1C | 2 | Signed upward velocity in units of one pixel divided by 256 per update. A negative word moves down. | `13:EB27`, `13:ECE6`, `13:ED55`, `13:ED57`, `13:EEFD` |
| Boss direct page | +$1E | 1 | Gravity magnitude in subpixels per update squared, 64 on both jump paths. | `13:ECFB`, `13:EF03` |
| Boss direct page | +$20 | 2 | Near collision pointer $ECF2 under DB $06. The descriptor gives centered half extents of 24 pixels. | `13:EB30`, `13:EB33` |
| Boss direct page | +$26 | 1 | Contact damage changes from 2 to 6 on dash start and returns to 2 at its wall contact. | `13:EB01`, `13:F01E`, `13:F042` |
| Boss direct page | +$27 | 1 | Low seven bits carry HP. The fill path also sets bit 7. A deflected weakness decrements one point at a time. | `13:EAF9`, `13:EBBD`, `13:EBC6`, `13:EC19`, `13:EC1D` |
| Boss direct page | +$28 | 1 | Current damage receiver. The temporary hit value is 1, the ordinary value $16 and the charge value $0D. | `13:EAF4`, `13:EC44`, `13:EF86`, `13:F046`, `02:DF87` |
| Boss direct page | +$2F | 1 | Airborne flag consulted during stun. Shared terrain resolution can affect it. | `13:ED23`, `13:ED68`, `13:EF23`, `13:F068`, `13:F081` |
| Boss direct page | +$34 | 1 | Defeat effect completion is signalled through bit 7. | `02:E0C5`, `02:E0F2`, `02:E0F4` |
| Boss direct page | +$37 | 1 | Unsigned recovery counter. The hit path stores 60 and stun initialization replaces that with 180. | `13:EC40`, `13:F076`, `02:DF7C` |
| Boss direct page | +$38 | 1 | Saved base attribute byte $29. Combined with the current flags for children and restored after effects. | `13:EB0B`, `13:F03C`, `13:F1DE`, `13:F218` |
| Boss direct page | +$39 | 1 | Action-local timer or descending projectile index. Its zero test is phase specific. | `13:EB8B`, `13:ECAC`, `13:EFD3`, `13:EFF0`, `13:F197`, `13:F19A` |
| Boss direct page | +$3A | 1 | Remaining landings, remaining pulse groups or even defeat step, depending on state. | `13:ED05`, `13:ED4F`, `13:EFB9`, `13:EFE1`, `13:EC54`, `13:F0A1` |
| Boss direct page | +$3C | 1 | Child acknowledgement bits 0, 1 and 2. Clear on volley setup. The waits test separate masks without consuming them. | `13:EDF4`, `13:EE2A`, `13:EE63`, `13:EE74`, `08:B059`, `08:B0C8`, `08:B0AC` |
| Boss direct page | +$3D | 1 | Per-action latch. Nonzero skips a second volley attempt or a repeated falling-script selection. | `13:ED01`, `13:ED27`, `13:EE14`, `13:EE4B`, `13:EF15`, `13:EFA3` |
| Low WRAM | $0040 | 1 | Transfer-busy byte before common actor initialization. | `13:EAEB`, `13:EAEE` |
| Low WRAM | $09DA | 1 | Rematch requires player state 0. State $74 suppresses contact and restarts idle after timer underflow. | `13:EAB3`, `13:EC07`, `13:ECB0` |
| Low WRAM | $09DD | 1 | Only the low byte of integer player X is changed by pull. The write can wrap without updating the high byte. | `13:EE99`, `13:EEA0`, `13:EEA5`, `13:EEAC` |
| Low WRAM | $0A03 | 1 | Low two movement flags block the pull when either is set. | `13:EE8C`, `13:EE8F` |
| Low WRAM | $1F1F | 2 | Published boss slot address. Defeat initialization clears its two bytes. | `13:EB36`, `02:E0CF`, `02:E0D2` |
| Low WRAM | $1F2F | 1 | Weapon column. Values $0E and $17 qualify for weakness reaction. | `13:EC7F`, `13:EC82`, `13:EC86` |
| Low WRAM | $1F54 | 3 | Consecutive published mode, action and step. Returning first-volley children read the third byte. | `13:EABC`, `13:EC66`, `13:EC6B`, `13:EC70`, `08:B06E` |
| Low WRAM | $1F57 | 1 | Saved receiver for recovery expiry. The dash wall overwrites it before hit testing. | `13:EAF6`, `13:EF88`, `13:F048`, `02:DF84` |
| Low WRAM | $1FAE | 1 | Stage $0C chooses the rematch admission and completion paths. | `04:D8CF`, `04:D8D2`, `13:EAA5`, `13:F0B6` |
| Low WRAM | $1FC0 | 1 | Normal admission tests bit 6. Normal completion replaces the full byte with $FF. | `13:EAAB`, `13:EAAE`, `13:F0BE` |
| Low WRAM | $1FDA | 1 | Bit 4 records rematch completion on this path. | `13:F0CA`, `13:F0CC` |
| Projectile slot | +$0B | 1 | Even form offset. Values 0, 2, 4, 6, 8 and $0A select the six projectile variants. | `13:F17B`, `13:F192`, `13:F1B1`, `13:F162`, `13:F14C`, `13:F124` |
| Projectile slot | +$3A | 1 | Descending index for volleys or finishers. The charge pair writes zero then one. | `13:F197`, `13:F1B6`, `13:F167`, `13:F127`, `13:F13A` |
| Projectile slot | +$3E | 2 | Low RAM owner slot pointer for the 64-byte projectile records at $1318 through $1517. | `13:F1F3`, `08:B052`, `08:B09F`, `08:B0C1` |
| Small-effect slot | +$1E | 2 | Small-effect parent link in the separate 32-byte record, independent of the projectile pool. | `13:F1FB`, `13:F232`, `13:F233` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FADF` | `BF FC` | `80` | `80:FCBF` | `80:DD24` | ID $58 gives byte displacement $B0 from $80:FA2F. |
| `80:FCC0` | `67 EA 13` | encoded | `13:EA67` | `80:FCBF` | Long-call operand for the Volt Catfish body. |
| `13:EA6C` | `9A EA` | `13` | `13:EA9A` | `13:EA69` | Offset $00. Select an admission phase. |
| `13:EA6E` | `EC EB` | `13` | `13:EBEC` | `13:EA69` | Offset $02. Advance the encounter before processing hits. |
| `13:EA70` | `A1 F0` | `13` | `13:F0A1` | `13:EA69` | Offset $04. Select a defeat phase using the former group counter. |
| `13:EA72` | `78 EA` | `13` | `13:EA78` | `13:EA69` | Offset $06. Mode 6 can continue the encounter while its timer runs. |
| `13:EA74` | `84 EA` | `13` | `13:EA84` | `13:EA69` | Offset $08. Mode 8 resumes the active body immediately. |
| `13:EA76` | `8A EA` | `13` | `13:EA8A` | `13:EA69` | Offset $0A. Mode $0A delegates before rechecking defeat. |
| `13:EA9F` | `A5 EA` | `13` | `13:EAA5` | `13:EA9C` | Offset $00. Separate rematch admission from ordinary clear handling. |
| `13:EAA1` | `EB EA` | `13` | `13:EAEB` | `13:EA9C` | Offset $02. Wait for transfers, then initialize from the original placement. |
| `13:EAA3` | `43 EB` | `13` | `13:EB43` | `13:EA9C` | Offset $04. Dispatch the intro step and finish its presentation pass. |
| `13:EB54` | `5E EB` | `13` | `13:EB5E` | `13:EB45` | Offset $00. Select the entry script. |
| `13:EB56` | `69 EB` | `13` | `13:EB69` | `13:EB45` | Offset $02. Move downward before testing terrain. |
| `13:EB58` | `94 EB` | `13` | `13:EB94` | `13:EB45` | Offset $04. Count down with a separate zero-entry update. |
| `13:EB5A` | `A6 EB` | `13` | `13:EBA6` | `13:EB45` | Offset $06. Wait for the animation end bit. |
| `13:EB5C` | `B3 EB` | `13` | `13:EBB3` | `13:EB45` | Offset $08. Fill health every other update. |
| `13:EC8E` | `9A EC` | `13` | `13:EC9A` | `13:EBF6` | Offset $00. Select one of two idle steps. |
| `13:EC90` | `D0 EC` | `13` | `13:ECD0` | `13:EBF6` | Offset $02. Select one of four jump steps. |
| `13:EC92` | `90 ED` | `13` | `13:ED90` | `13:EBF6` | Offset $04. Select the single-shot step. |
| `13:EC94` | `C7 ED` | `13` | `13:EDC7` | `13:EBF6` | Offset $06. Select a volley step. |
| `13:EC96` | `BF EE` | `13` | `13:EEBF` | `13:EBF6` | Offset $08. Select one of nine charge steps. |
| `13:EC98` | `56 F0` | `13` | `13:F056` | `13:EBF6` | Offset $0A. Initialize weakness stun. |
| `13:EC9F` | `A3 EC` | `13` | `13:ECA3` | `13:EC9C` | Offset $00. Arm the idle timer. |
| `13:ECA1` | `AC EC` | `13` | `13:ECAC` | `13:EC9C` | Offset $02. Wait through zero and act on signed underflow. |
| `13:ECD5` | `DD EC` | `13` | `13:ECDD` | `13:ECD2` | Offset $00. Aim and prepare two floor contacts. |
| `13:ECD7` | `0E ED` | `13` | `13:ED0E` | `13:ECD2` | Offset $02. Perform the first ordinary jump step on the end flag. |
| `13:ECD9` | `21 ED` | `13` | `13:ED21` | `13:ECD2` | Offset $04. Test contacts on subsequent jump steps. |
| `13:ECDB` | `71 ED` | `13` | `13:ED71` | `13:ECD2` | Offset $06. Draw one attack bit on the landing end flag. |
| `13:ED95` | `9B ED` | `13` | `13:ED9B` | `13:ED92` | Offset $00. Start a single shot. |
| `13:ED97` | `AA ED` | `13` | `13:EDAA` | `13:ED92` | Offset $02. Consume the first release indication. |
| `13:ED99` | `B8 ED` | `13` | `13:EDB8` | `13:ED92` | Offset $04. Wait for the single-shot end flag. |
| `13:EDCC` | `DA ED` | `13` | `13:EDDA` | `13:EDC9` | Offset $00. Test whether the chosen facing is suitable for the volley. |
| `13:EDCE` | `04 EE` | `13` | `13:EE04` | `13:EDC9` | Offset $02. Attempt up to three outbound children once. |
| `13:EDD0` | `2A EE` | `13` | `13:EE2A` | `13:EDC9` | Offset $04. Wait for the first child signal. |
| `13:EDD2` | `3B EE` | `13` | `13:EE3B` | `13:EDC9` | Offset $06. Attempt up to three children for the second volley. |
| `13:EDD4` | `61 EE` | `13` | `13:EE61` | `13:EDC9` | Offset $08. Wait for the second acknowledgement. |
| `13:EDD6` | `72 EE` | `13` | `13:EE72` | `13:EDC9` | Offset $0A. Check completion before moving the player. |
| `13:EDD8` | `B0 EE` | `13` | `13:EEB0` | `13:EDC9` | Offset $0C. End the volley. |
| `13:EEC4` | `D6 EE` | `13` | `13:EED6` | `13:EEC1` | Offset $00. Choose charge facing from bit 7 of integer X low. |
| `13:EEC6` | `10 EF` | `13` | `13:EF10` | `13:EEC1` | Offset $02. Wait for windup completion. |
| `13:EEC8` | `21 EF` | `13` | `13:EF21` | `13:EEC1` | Offset $04. Probe terrain even on the first charge displacement. |
| `13:EECA` | `5A EF` | `13` | `13:EF5A` | `13:EEC1` | Offset $06. Start the charge effect on landing completion. |
| `13:EECC` | `76 EF` | `13` | `13:EF76` | `13:EEC1` | Offset $08. Switch to the deflecting receiver after the first delay. |
| `13:EECE` | `94 EF` | `13` | `13:EF94` | `13:EEC1` | Offset $0A. Attempt one charge pair. |
| `13:EED0` | `D0 EF` | `13` | `13:EFD0` | `13:EEC1` | Offset $0C. Separate each zero-entry boundary from the previous decrement to zero. |
| `13:EED2` | `01 F0` | `13` | `13:F001` | `13:EEC1` | Offset $0E. Face the player for a horizontal dash. |
| `13:EED4` | `27 F0` | `13` | `13:F027` | `13:EEC1` | Offset $10. Dash until side contact. |
| `13:F0A6` | `AC F0` | `13` | `13:F0AC` | `13:F0A3` | Offset $00. Start the shared defeat sequence. |
| `13:F0A8` | `B2 F0` | `13` | `13:F0B2` | `13:F0A3` | Offset $02. Wait for the common defeat controller. |
| `13:F0AA` | `B6 F0` | `13` | `13:F0B6` | `13:F0A3` | Offset $04. Separate normal progression from the rematch. |
| `08:B0A2` | `70 B1 08` | encoded | `08:B170` | `08:B0A1` | Adjust Y if needed and test X. |
| `13:EA95` | `4C EC` | `13` | `13:EC4C` | `13:EA94` | Run the defeat initializer. |
| `13:EA98` | `EC EB` | `13` | `13:EBEC` | `13:EA97` | Jump directly into the same turn's body work. |
| `13:EAA6` | `CF D8 04` | encoded | `04:D8CF` | `13:EAA5` | Compare the stage with $0C. |
| `13:EAB1` | `B6 F0` | `13` | `13:F0B6` | `13:EAB0` | A cleared normal placement skips the fight and goes to the progression writer. |
| `13:EADC` | `CF D8 04` | encoded | `04:D8CF` | `13:EADB` | Recheck the stage after the calls. |
| `13:EBED` | `D5 D8 04` | encoded | `04:D8D5` | `13:EBEC` | Check the player's low seven health bits. |
| `13:EBF1` | `64 DF 02` | encoded | `02:DF64` | `13:EBF0` | Restore the saved receiver if the recovery countdown expires. |
| `13:EC15` | `7F EC` | `13` | `13:EC7F` | `13:EC14` | Identify weapon IDs $0E and $17. |
| `13:EC24` | `7F EC` | `13` | `13:EC7F` | `13:EC23` | Test the same weapon IDs. |
| `13:ED4D` | `D3 F0` | `13` | `13:F0D3` | `13:ED4C` | Attempt effects in both directions. |
| `13:EDB1` | `70 F1` | `13` | `13:F170` | `13:EDB0` | Attempt one child allocation. |
| `13:EE17` | `81 F1` | `13` | `13:F181` | `13:EE16` | Attempt form 2 indices 2, 1, 0. |
| `13:EE4E` | `A0 F1` | `13` | `13:F1A0` | `13:EE4D` | Attempt form 4 indices 2, 1, 0. |
| `13:EE83` | `51 F1` | `13` | `13:F151` | `13:EE82` | Attempt form 6 indices 1 and 0. |
| `13:EF63` | `F9 F1` | `13` | `13:F1F9` | `13:EF62` | Attempt one small-effect slot. |
| `13:EF95` | `FE F0` | `13` | `13:F0FE` | `13:EF94` | Update attributes for the current tick. |
| `13:EFA6` | `17 F1` | `13` | `13:F117` | `13:EFA5` | Attempt up to two form-$0A projectiles. |
| `13:EFD1` | `FE F0` | `13` | `13:F0FE` | `13:EFD0` | Refresh attributes. |
| `13:EFF9` | `3F F1` | `13` | `13:F13F` | `13:EFF8` | Request a single form-8 child. Each 40-step group has a separate 41st boundary dispatch. |
| `13:F002` | `FE F0` | `13` | `13:F0FE` | `13:F001` | Refresh attributes. |
| `13:F028` | `FE F0` | `13` | `13:F0FE` | `13:F027` | Refresh attributes. |
| `13:F0AF` | `BA E0 02` | encoded | `02:E0BA` | `13:F0AE` | Transfer to the common initializer with D still on this actor. |
| `13:F0B3` | `E6 E0 02` | encoded | `02:E0E6` | `13:F0B2` | The shared service advances +$3A on completion. |
| `13:F0B7` | `CF D8 04` | encoded | `04:D8CF` | `13:F0B6` | Compare the stage again, including on the already-cleared shortcut. |
| `13:F11A` | `DE D8 02` | encoded | `02:D8DE` | `13:F119` | Request a projectile slot with 16-bit X. |
| `13:F120` | `BF F1` | `13` | `13:F1BF` | `13:F11F` | Initialize common projectile fields. |
| `13:F12B` | `DE D8 02` | encoded | `02:D8DE` | `13:F12A` | Search for a separate slot. |
| `13:F131` | `BF F1` | `13` | `13:F1BF` | `13:F130` | Initialize the second child. |
| `13:F142` | `DE D8 02` | encoded | `02:D8DE` | `13:F141` | Search the projectile pool. |
| `13:F148` | `BF F1` | `13` | `13:F1BF` | `13:F147` | Initialize the child. |
| `13:F158` | `DE D8 02` | encoded | `02:D8DE` | `13:F157` | Search for each child independently. |
| `13:F15E` | `BF F1` | `13` | `13:F1BF` | `13:F15D` | Initialize the common fields. |
| `13:F173` | `DE D8 02` | encoded | `02:D8DE` | `13:F172` | Search the same projectile pool. |
| `13:F179` | `BF F1` | `13` | `13:F1BF` | `13:F178` | Initialize a successful child. |
| `13:F188` | `DE D8 02` | encoded | `02:D8DE` | `13:F187` | Request a projectile slot. |
| `13:F18E` | `BF F1` | `13` | `13:F1BF` | `13:F18D` | Initialize the common fields. |
| `13:F1A7` | `DE D8 02` | encoded | `02:D8DE` | `13:F1A6` | Request the next slot. |
| `13:F1AD` | `BF F1` | `13` | `13:F1BF` | `13:F1AC` | Initialize the selected child. |
| `13:F202` | `0A F2` | `13` | `13:F20A` | `13:F201` | Initialize the effect. |
| `08:B0BB` | `3B B0` | `08` | `08:B03B` | `08:B0B8` | Second-volley child step $00. Outbound volley contact distinguishes a wall from a floor. |
| `08:B0BD` | `BF B0` | `08` | `08:B0BF` | `08:B0B8` | Second-volley child step $02. Publish the second signal after reaching the wall. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:EA67

Select a mode in bank $13.

```asm
; Source    M   X   Instruction       Interpretation
13:EA67   8   8   LDX $01           ; Read the even mode byte as a table displacement.
13:EA69   8   8   JMP ($EA6C,X)     ; Tail-dispatch through six words with the caller's byte indexes.
```

### 13:EA78

Mode 6 can continue the encounter while its timer runs.

```asm
; Source    M   X   Instruction       Interpretation
13:EA78   8   8   LDA $33
13:EA7A   8   8   BMI $13:EA80      ; Bit 7 of +$33 skips the countdown.
13:EA7C   8   8   DEC $30
13:EA7E   8   8   BNE $13:EA97      ; A nonzero result resumes the active body.
13:EA80   8   8   JML $02DB3F       ; Otherwise transfer to shared handling.
```

### 13:EA84

Mode 8 resumes the active body immediately.

```asm
; Source    M   X   Instruction       Interpretation
13:EA84   8   8   LDA #$02
13:EA86   8   8   STA $01           ; Set mode 2.
13:EA88   8   8   BRA $13:EA97      ; Join the active path.
```

### 13:EA8A

Mode $0A delegates before rechecking defeat.

```asm
; Source    M   X   Instruction       Interpretation
13:EA8A   8   8   JSL $02DDFE       ; Process this special mode.
13:EA8E   8   8   LDA $01
13:EA90   8   8   CMP #$04
13:EA92   8   8   BNE $13:EA97      ; Any resulting mode except 4 rejoins the active body.
13:EA94   8   8   JMP $EC4C         ; Run the defeat initializer.
```

### 13:EA97

Resume the active update.

```asm
; Source    M   X   Instruction       Interpretation
13:EA97   8   8   JMP $EBEC         ; Jump directly into the same turn's body work.
```

### 13:EA9A

Select an admission phase.

```asm
; Source    M   X   Instruction       Interpretation
13:EA9A   8   8   LDX $02
13:EA9C   8   8   JMP ($EA9F,X)     ; Index by +$02 without further multiplication.
```

### 13:EAA5

Separate rematch admission from ordinary clear handling.

```asm
; Source    M   X   Instruction       Interpretation
13:EAA5   8   8   JSL $04D8CF       ; Compare the stage with $0C.
13:EAA9   8   8   BEQ $13:EAB3      ; Rematches test the player state instead of the normal clear bit.
13:EAAB   8   8   BIT $1FC0         ; BIT takes V from ownership bit 6.
13:EAAE   8   8   BVC $13:EAB8      ; V clear admits the normal placement.
13:EAB0   8   8   JMP $F0B6         ; A cleared normal placement skips the fight and goes to the progression writer.
```

### 13:EAB3

Wait for player state zero in a rematch.

```asm
; Source    M   X   Instruction       Interpretation
13:EAB3   8   8   LDA $09DA
13:EAB6   8   8   BNE $13:EAEA      ; Nonzero returns before changing the admission phase.
```

### 13:EAB8

Begin the placed introduction.

```asm
; Source    M   X   Instruction       Interpretation
13:EAB8   8   8   JSL $04D1CA       ; Request the player's wait action through its own eligibility checks.
13:EABC   8   8   STZ $1F54         ; Clear the published mode.
13:EABF   8   8   STZ $1F55         ; Clear the published action.
13:EAC2   8   8   STZ $1F56         ; Clear the published step.
13:EAC5   8   8   LDA #$02
13:EAC7   8   8   STA $02           ; Wait for the separate transfer gate on a later dispatch.
13:EAC9   8   8   LDA #$5C
13:EACB   8   8   JSL $00850F       ; Issue the common transition request.
13:EACF   8   8   LDA $001F39
13:EAD3   8   8   BEQ $13:EADB      ; Skip an optional request when the flag is zero.
13:EAD5   8   8   LDA #$27
13:EAD7   8   8   JSL $0084BC       ; Issue the optional command.
13:EADB   8   8   JSL $04D8CF       ; Recheck the stage after the calls.
13:EADF   8   8   BNE $13:EAEA      ; Normal admission returns here.
13:EAE1   8   8   LDA #$08
13:EAE3   8   8   STA $1F18         ; Select resource set 8 in a rematch.
13:EAE6   8   8   JSL $00B1DC       ; Start that resource request.
13:EAEA   8   8   RTL
```

### 13:EAEB

Wait for transfers, then initialize from the original placement.

```asm
; Source    M   X   Instruction       Interpretation
13:EAEB   8   8   LDA $0040
13:EAEE   8   8   BNE $13:EAEA      ; Nonzero $0040 yields without consuming the intro.
13:EAF0   8   8   JSL $02E15C       ; Initialize common fields using the five-byte record for ID $58.
13:EAF4   8   8   LDA $28
13:EAF6   8   8   STA $1F57         ; Save the original receiver $16 globally.
13:EAF9   8   8   STZ $27           ; Clear the 32 HP default to begin the fill sequence.
13:EAFB   8   8   STZ $3B           ; Clear local +$3B.
13:EAFD   8   8   STZ $37           ; Clear the receiver timer.
13:EAFF   8   8   LDA #$02
13:EB01   8   8   STA $26           ; Replace metadata contact damage 1 with 2.
13:EB03   8   8   LDA #$06
13:EB05   8   8   STA $12           ; Use priority 6.
13:EB07   8   8   LDA #$29
13:EB09   8   8   STA $11           ; Write the base attributes.
13:EB0B   8   8   STA $38           ; Retain the same byte for restoration.
13:EB0D   8   8   JSL $02E13F       ; Face the player before relocating the body.
```

### 13:EB11

Relocate only the integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
13:EB11   8   8   REP #$21          ; Widen A and clear carry.
13:EB13  16   8   LDA #$00D0
13:EB16  16   8   ADC $1E5D
13:EB19  16   8   STA $05           ; Store camera left plus 208 pixels.
13:EB1B  16   8   LDA #$FFE0
13:EB1E  16   8   CLC
13:EB1F  16   8   ADC $1E60
13:EB22  16   8   STA $08           ; Store camera top minus 32 pixels.
13:EB24  16   8   LDA #$FD00
13:EB27  16   8   STA $1C           ; Set upward velocity to -768 subpixels per update.
13:EB29  16   8   STZ $1A           ; Clear horizontal velocity.
13:EB2B  16   8   LDA #$F5B0
13:EB2E  16   8   STA $31           ; Store the near value $F5B0.
13:EB30  16   8   LDA #$ECF2
13:EB33  16   8   STA $20           ; Bind the body descriptor at $06:ECF2.
13:EB35  16   8   TDC
13:EB36  16   8   STA $1F1F         ; Publish D as the active boss slot pointer.
13:EB39  16   8   SEP #$20
13:EB3B   8   8   LDA #$04
13:EB3D   8   8   STA $02           ; Enter admission phase 4.
13:EB3F   8   8   STZ $03           ; Start its first step.
13:EB41   8   8   STZ $01           ; Restore mode zero after common initialization.
```

### 13:EB43

Dispatch the intro step and finish its presentation pass.

```asm
; Source    M   X   Instruction       Interpretation
13:EB43   8   8   LDX $03
13:EB45   8   8   JSR ($EB54,X)     ; Select one of five steps using the even +$03 byte.
13:EB48   8   8   JSL $02D636       ; Submit the body.
13:EB4C   8   8   JSL $04B94A       ; Advance the script even when selected this turn.
13:EB50   8   8   JML $04BCA2       ; Tail-call the shared effects routine.
```

### 13:EB5E

Select the entry script.

```asm
; Source    M   X   Instruction       Interpretation
13:EB5E   8   8   LDA #$04
13:EB60   8   8   JSL $04B967       ; Start selector 4.
13:EB64   8   8   LDA #$02
13:EB66   8   8   STA $03           ; Advance to drop step 2.
13:EB68   8   8   RTS
```

### 13:EB69

Move downward before testing terrain.

```asm
; Source    M   X   Instruction       Interpretation
13:EB69   8   8   JSL $02D78E       ; Integrate stored speed first.
13:EB6D   8   8   REP #$21
13:EB6F  16   8   LDA $1E60
13:EB72  16   8   ADC #$0098
13:EB75  16   8   CMP $08           ; Compare camera top plus 152 with integer body Y.
13:EB77  16   8   SEP #$20
13:EB79   8   8   BPL $13:EB93      ; Equality still skips the terrain test. The branch reads the previous word comparison's N flag.
13:EB7B   8   8   JSL $04C0F7       ; Test terrain after crossing the threshold.
13:EB7F   8   8   LDA $2B
13:EB81   8   8   BIT #$04
13:EB83   8   8   BEQ $13:EB93      ; No floor bit means continued descent.
13:EB85   8   8   LDA #$04
13:EB87   8   8   STA $03           ; Set step 4.
13:EB89   8   8   LDA #$14
13:EB8B   8   8   STA $39           ; Load 20 updates.
13:EB8D   8   8   LDA #$07
13:EB8F   8   8   JSL $04B967       ; Start the landing script.
13:EB93   8   8   RTS
```

### 13:EB94

Count down with a separate zero-entry update.

```asm
; Source    M   X   Instruction       Interpretation
13:EB94   8   8   LDA $39
13:EB96   8   8   BEQ $13:EB9B      ; Branch only when already zero.
13:EB98   8   8   DEC $39           ; Decrement and return even when the result reaches zero.
13:EB9A   8   8   RTS
```

### 13:EB9B

Enter the intro pose.

```asm
; Source    M   X   Instruction       Interpretation
13:EB9B   8   8   LDA #$02
13:EB9D   8   8   JSL $04B967       ; Start selector 2.
13:EBA1   8   8   LDA #$06
13:EBA3   8   8   STA $03           ; Wait at step 6.
13:EBA5   8   8   RTS
```

### 13:EBA6

Wait for the animation end bit.

```asm
; Source    M   X   Instruction       Interpretation
13:EBA6   8   8   LDA $0F
13:EBA8   8   8   BPL $13:EBB2      ; Hold while bit 7 is clear.
13:EBAA   8   8   LDA #$08
13:EBAC   8   8   STA $03           ; Enter fill step 8.
13:EBAE   8   8   LDA #$02
13:EBB0   8   8   STA $39           ; Start a two-update interval.
13:EBB2   8   8   RTS
```

### 13:EBB3

Fill health every other update.

```asm
; Source    M   X   Instruction       Interpretation
13:EBB3   8   8   DEC $39
13:EBB5   8   8   BNE $13:EBEB      ; Return while the decremented timer is nonzero.
13:EBB7   8   8   LDA #$02
13:EBB9   8   8   STA $39           ; Reload 2 before checking HP.
13:EBBB   8   8   LDA $27
13:EBBD   8   8   AND #$7F          ; Ignore bit 7 of the HP byte.
13:EBBF   8   8   CMP #$20
13:EBC1   8   8   BEQ $13:EBCF      ; Transfer only when the low seven bits already equal 32.
13:EBC3   8   8   INC A
13:EBC4   8   8   ORA #$80
13:EBC6   8   8   STA $27           ; Store the incremented HP with bit 7 set.
13:EBC8   8   8   LDA #$15
13:EBCA   8   8   JSL $01802B       ; Issue the increment request.
13:EBCE   8   8   RTS
```

### 13:EBCF

Enter battle after one further interval at full health.

```asm
; Source    M   X   Instruction       Interpretation
13:EBCF   8   8   LDA #$02
13:EBD1   8   8   STA $01           ; Set mode 2.
13:EBD3   8   8   STA $02           ; Start directly with action 2 rather than the idle decision.
13:EBD5   8   8   STZ $03           ; Reset the nested step.
13:EBD7   8   8   LDA #$1E
13:EBD9   8   8   STA $39           ; Store 30 without counting it down on this path.
13:EBDB   8   8   JSL $04D1EF       ; Request player release.
13:EBDF   8   8   LDA $001F39
13:EBE3   8   8   BEQ $13:EBEB      ; Skip the optional command on a zero gate.
13:EBE5   8   8   LDA #$1A
13:EBE7   8   8   JSL $0084BC       ; Issue the gated command.
13:EBEB   8   8   RTS
```

### 13:EBEC

Advance the encounter before processing hits.

```asm
; Source    M   X   Instruction       Interpretation
13:EBEC   8   8   JSL $04D8D5       ; Check the player's low seven health bits.
13:EBF0   8   8   JSL $02DF64       ; Restore the saved receiver if the recovery countdown expires.
13:EBF4   8   8   LDX $02
13:EBF6   8   8   JSR ($EC8E,X)     ; Dispatch the current action by its even offset.
13:EBF9   8   8   JSL $04CB74       ; Run the weapon pass after the action's own receiver changes.
13:EBFD   8   8   BMI $13:EC4C      ; A negative result takes precedence and starts defeat.
13:EBFF   8   8   BVS $13:EC14      ; Overflow selects the deflection path.
13:EC01   8   8   BNE $13:EC23      ; Other nonzero results use the ordinary hit branch.
13:EC03   8   8   LDA $27
13:EC05   8   8   BEQ $13:EC4C      ; Zero HP also starts defeat.
13:EC07   8   8   LDA $09DA
13:EC0A   8   8   CMP #$74
13:EC0C   8   8   BEQ $13:EC64      ; Player state $74 skips body contact.
13:EC0E   8   8   JSL $04CB31       ; Check player contact on the no-hit path.
13:EC12   8   8   BRA $13:EC64      ; Join publication.
```

### 13:EC14

Apply the special deflected-weakness rule.

```asm
; Source    M   X   Instruction       Interpretation
13:EC14   8   8   JSR $EC7F         ; Identify weapon IDs $0E and $17.
13:EC17   8   8   BCC $13:EC64      ; Other deflections skip reaction.
13:EC19   8   8   DEC $27           ; Remove one point.
13:EC1B   8   8   BEQ $13:EC4C      ; Stop immediately on zero.
13:EC1D   8   8   DEC $27           ; Remove the second point only from survivors.
13:EC1F   8   8   BEQ $13:EC4C      ; Zero now also starts defeat.
13:EC21   8   8   BRA $13:EC28      ; Otherwise enter weakness stun.
```

### 13:EC23

Classify an ordinary nonlethal hit.

```asm
; Source    M   X   Instruction       Interpretation
13:EC23   8   8   JSR $EC7F         ; Test the same weapon IDs.
13:EC26   8   8   BCC $13:EC38      ; A non-weak hit bypasses the stun setup.
```

### 13:EC28

Install stun before general hit recovery.

```asm
; Source    M   X   Instruction       Interpretation
13:EC28   8   8   LDA #$3C
13:EC2A   8   8   STA $39           ; Store 60 in the action timer.
13:EC2C   8   8   LDA #$0A
13:EC2E   8   8   STA $02           ; Select action $0A.
13:EC30   8   8   STZ $03           ; Reset its step.
13:EC32   8   8   LDA #$10
13:EC34   8   8   JSL $04B967       ; Start selector $10.
```

### 13:EC38

Start the initial recovery window.

```asm
; Source    M   X   Instruction       Interpretation
13:EC38   8   8   LDA #$21
13:EC3A   8   8   JSL $018000       ; Issue the nonlethal hit request.
13:EC3E   8   8   LDA #$3C
13:EC40   8   8   STA $37           ; Set recovery to 60.
13:EC42   8   8   LDA #$01
13:EC44   8   8   STA $28           ; Temporarily use receiver 1.
13:EC46   8   8   LDA #$0E
13:EC48   8   8   TRB $11           ; Clear attribute mask $0E.
13:EC4A   8   8   BRA $13:EC64      ; Join state publication.
```

### 13:EC4C

Enter defeat before publishing the resulting state.

```asm
; Source    M   X   Instruction       Interpretation
13:EC4C   8   8   LDA #$04
13:EC4E   8   8   STA $01           ; Set mode 4.
13:EC50   8   8   STZ $02           ; Reset the action.
13:EC52   8   8   STZ $03           ; Reset its step.
13:EC54   8   8   STZ $3A           ; Reuse +$3A as the defeat table offset, starting at zero.
13:EC56   8   8   LDA $11
13:EC58   8   8   AND #$40
13:EC5A   8   8   ORA $38
13:EC5C   8   8   STA $11           ; Restore base attributes while retaining facing.
13:EC5E   8   8   LDA #$10
13:EC60   8   8   JSL $04B967       ; Start selector $10.
```

### 13:EC64

Publish the final state before updating the animation.

```asm
; Source    M   X   Instruction       Interpretation
13:EC64   8   8   LDA $01
13:EC66   8   8   STA $1F54         ; Mirror mode to $1F54.
13:EC69   8   8   LDA $02
13:EC6B   8   8   STA $1F55         ; Mirror action to $1F55.
13:EC6E   8   8   LDA $03
13:EC70   8   8   STA $1F56         ; Mirror step to $1F56 for projectile coordination.
13:EC73   8   8   JSL $02D636       ; Submit the body.
13:EC77   8   8   JSL $04B94A       ; Advance the animation after all decisions.
13:EC7B   8   8   JML $04BCA2       ; Tail-call the shared effect pass.
```

### 13:EC7F

Check the native weapon column.

```asm
; Source    M   X   Instruction       Interpretation
13:EC7F   8   8   LDA $1F2F
13:EC82   8   8   CMP #$0E
13:EC84   8   8   BEQ $13:EC8C      ; Column $0E is weak.
13:EC86   8   8   CMP #$17
13:EC88   8   8   BEQ $13:EC8C      ; Column $17 is weak too.
13:EC8A   8   8   CLC               ; Other columns return carry clear.
13:EC8B   8   8   RTS
```

### 13:EC8C

Report a weakness.

```asm
; Source    M   X   Instruction       Interpretation
13:EC8C   8   8   SEC               ; Set carry for either recognized column.
13:EC8D   8   8   RTS
```

### 13:EC9A

Select one of two idle steps.

```asm
; Source    M   X   Instruction       Interpretation
13:EC9A   8   8   LDX $03
13:EC9C   8   8   JMP ($EC9F,X)     ; Tail-dispatch using +$03.
```

### 13:ECA3

Arm the idle timer.

```asm
; Source    M   X   Instruction       Interpretation
13:ECA3   8   8   LDA #$3C
13:ECA5   8   8   STA $39           ; Set 60.
13:ECA7   8   8   LDA #$02
13:ECA9   8   8   STA $03           ; Enter the countdown step.
13:ECAB   8   8   RTS
```

### 13:ECAC

Wait through zero and act on signed underflow.

```asm
; Source    M   X   Instruction       Interpretation
13:ECAC   8   8   DEC $39
13:ECAE   8   8   BPL $13:ECCA      ; A nonnegative result still waits. The 61st decrement produces $FF.
13:ECB0   8   8   LDA $09DA
13:ECB3   8   8   CMP #$74
13:ECB5   8   8   BNE $13:ECBC      ; A player state other than $74 allows the decision.
13:ECB7   8   8   STZ $02           ; Otherwise restart idle.
13:ECB9   8   8   STZ $03           ; Clear the step so the timer reloads.
13:ECBB   8   8   RTS
```

### 13:ECBC

Choose by remaining health.

```asm
; Source    M   X   Instruction       Interpretation
13:ECBC   8   8   STZ $03           ; Reset the step.
13:ECBE   8   8   STZ $3C           ; Clear all prior child signals.
13:ECC0   8   8   LDA $27
13:ECC2   8   8   CMP #$10
13:ECC4   8   8   BPL $13:ECCB      ; In the normal health range, 16 or above chooses a regular jump.
13:ECC6   8   8   LDA #$08
13:ECC8   8   8   STA $02           ; Below 16 choose charge action 8.
13:ECCA   8   8   RTS
```

### 13:ECCB

Select a regular jump.

```asm
; Source    M   X   Instruction       Interpretation
13:ECCB   8   8   LDA #$02
13:ECCD   8   8   STA $02           ; Set action 2.
13:ECCF   8   8   RTS
```

### 13:ECD0

Select one of four jump steps.

```asm
; Source    M   X   Instruction       Interpretation
13:ECD0   8   8   LDX $03
13:ECD2   8   8   JMP ($ECD5,X)     ; Tail-dispatch through the jump table.
```

### 13:ECDD

Aim and prepare two floor contacts.

```asm
; Source    M   X   Instruction       Interpretation
13:ECDD   8   8   JSL $02E13F       ; Face the player.
13:ECE1   8   8   REP #$20
13:ECE3  16   8   LDA #$0600
13:ECE6  16   8   STA $1C           ; Set upward speed to 6 pixels per update.
13:ECE8  16   8   LDA #$0200
13:ECEB  16   8   STA $1A           ; Start with +2 pixels per update horizontally.
13:ECED  16   8   SEP #$20
13:ECEF   8   8   LDA $11
13:ECF1   8   8   BIT #$40
13:ECF3   8   8   BNE $13:ECF9      ; Bit 6 keeps the rightward speed.
13:ECF5   8   8   LDA #$FE
13:ECF7   8   8   STA $1B           ; Otherwise replace its high byte for -2 pixels per update.
13:ECF9   8   8   LDA #$40
13:ECFB   8   8   STA $1E           ; Set gravity to 64 subpixels per update squared.
13:ECFD   8   8   LDA #$02
13:ECFF   8   8   STA $03           ; Enter windup step 2.
13:ED01   8   8   STA $3D           ; Seed +$3D with 2, so the later zero-only falling selector test is normally bypassed.
13:ED03   8   8   LDA #$02
13:ED05   8   8   STA $3A           ; Set two landings.
13:ED07   8   8   LDA #$04
13:ED09   8   8   JSL $04B967       ; Select the jump script.
13:ED0D   8   8   RTS
```

### 13:ED0E

Perform the first ordinary jump step on the end flag.

```asm
; Source    M   X   Instruction       Interpretation
13:ED0E   8   8   LDA $0F
13:ED10   8   8   BPL $13:ED20      ; Hold while bit 7 is clear.
13:ED12   8   8   JSL $02D6F8       ; Apply gravity and move without a terrain probe.
13:ED16   8   8   LDA #$04
13:ED18   8   8   STA $03           ; Advance to step 4.
13:ED1A   8   8   LDA #$04
13:ED1C   8   8   JSL $04B967       ; Restart selector 4.
13:ED20   8   8   RTS
```

### 13:ED21

Test contacts on subsequent jump steps.

```asm
; Source    M   X   Instruction       Interpretation
13:ED21   8   8   LDA #$01
13:ED23   8   8   STA $2F           ; Mark airborne.
13:ED25   8   8   LDA $3D
13:ED27   8   8   BNE $13:ED35      ; A nonzero latch skips the descending script change.
13:ED29   8   8   LDA $1D
13:ED2B   8   8   BPL $13:ED35      ; Also skip it for nonnegative stored upward speed.
13:ED2D   8   8   INC $3D           ; Consume the zero latch.
13:ED2F   8   8   LDA #$05
13:ED31   8   8   JSL $04B967       ; Select the falling script.
13:ED35   8   8   JSL $02D6F8       ; Apply gravity and move.
13:ED39   8   8   JSL $04C0F7       ; Resolve terrain.
13:ED3D   8   8   LDA $2B
13:ED3F   8   8   BIT #$07
13:ED41   8   8   BEQ $13:ED4B      ; No side or floor contact returns.
13:ED43   8   8   BIT #$04
13:ED45   8   8   BNE $13:ED4C      ; Floor wins over a simultaneous wall.
13:ED47   8   8   STZ $1A           ; Wall alone clears horizontal speed low.
13:ED49   8   8   STZ $1B           ; Clear its high byte.
13:ED4B   8   8   RTS
```

### 13:ED4C

Rebound on the first floor contact.

```asm
; Source    M   X   Instruction       Interpretation
13:ED4C   8   8   JSR $F0D3         ; Attempt effects in both directions.
13:ED4F   8   8   DEC $3A           ; Count down the remaining contacts.
13:ED51   8   8   BEQ $13:ED64      ; Zero selects final landing.
13:ED53   8   8   LDA #$03
13:ED55   8   8   STA $1D           ; Write +3 pixels per update vertically.
13:ED57   8   8   STZ $1C           ; Clear the fractional velocity byte.
13:ED59   8   8   LDA #$04
13:ED5B   8   8   STA $03           ; Reuse airborne step 4.
13:ED5D   8   8   LDA #$06
13:ED5F   8   8   JSL $04B967       ; Select the rebound script.
13:ED63   8   8   RTS
```

### 13:ED64

Finish the second landing.

```asm
; Source    M   X   Instruction       Interpretation
13:ED64   8   8   LDA #$06
13:ED66   8   8   STA $03           ; Set step 6.
13:ED68   8   8   STZ $2F           ; Clear the airborne flag.
13:ED6A   8   8   LDA #$07
13:ED6C   8   8   JSL $04B967       ; Select the landing script.
13:ED70   8   8   RTS
```

### 13:ED71

Draw one attack bit on the landing end flag.

```asm
; Source    M   X   Instruction       Interpretation
13:ED71   8   8   LDA $0F
13:ED73   8   8   BPL $13:ED8F      ; Wait for bit 7.
13:ED75   8   8   STZ $03
13:ED77   8   8   JSL $02E13F       ; Refresh facing.
13:ED7B   8   8   LDA #$00
13:ED7D   8   8   JSL $04B967       ; Start selector zero.
13:ED81   8   8   JSL $04BE35       ; Advance RNG once.
13:ED85   8   8   AND #$01          ; Keep its low bit.
13:ED87   8   8   CLC
13:ED88   8   8   ADC #$02
13:ED8A   8   8   ASL A
13:ED8B   8   8   STA $02           ; Store 4 for a single shot or 6 for a volley.
13:ED8D   8   8   STZ $03           ; Reset step zero.
13:ED8F   8   8   RTS
```

### 13:ED90

Select the single-shot step.

```asm
; Source    M   X   Instruction       Interpretation
13:ED90   8   8   LDX $03
13:ED92   8   8   JMP ($ED95,X)     ; Dispatch through three program-bank words.
```

### 13:ED9B

Start a single shot.

```asm
; Source    M   X   Instruction       Interpretation
13:ED9B   8   8   LDA #$3C
13:ED9D   8   8   STA $39           ; Store 60. The release condition below reads a script flag.
13:ED9F   8   8   LDA #$02
13:EDA1   8   8   STA $03           ; Set step 2.
13:EDA3   8   8   LDA #$08
13:EDA5   8   8   JSL $04B967       ; Select script 8.
13:EDA9   8   8   RTS
```

### 13:EDAA

Consume the first release indication.

```asm
; Source    M   X   Instruction       Interpretation
13:EDAA   8   8   LDA $0F
13:EDAC   8   8   BIT #$40
13:EDAE   8   8   BEQ $13:EDB7      ; Wait while bit 6 is clear.
13:EDB0   8   8   JSR $F170         ; Attempt one child allocation.
13:EDB3   8   8   LDA #$04
13:EDB5   8   8   STA $03           ; Advance to recovery even on allocation failure.
13:EDB7   8   8   RTS
```

### 13:EDB8

Wait for the single-shot end flag.

```asm
; Source    M   X   Instruction       Interpretation
13:EDB8   8   8   LDA $0F
13:EDBA   8   8   BPL $13:EDC6      ; A clear bit 7 holds this step.
13:EDBC   8   8   STZ $03           ; Reset step.
13:EDBE   8   8   STZ $02           ; Return to idle.
13:EDC0   8   8   LDA #$00
13:EDC2   8   8   JSL $04B967       ; Select script zero.
13:EDC6   8   8   RTS
```

### 13:EDC7

Select a volley step.

```asm
; Source    M   X   Instruction       Interpretation
13:EDC7   8   8   LDX $03
13:EDC9   8   8   JMP ($EDCC,X)     ; Dispatch through seven near words.
```

### 13:EDDA

Test whether the chosen facing is suitable for the volley.

```asm
; Source    M   X   Instruction       Interpretation
13:EDDA   8   8   JSL $02E13F       ; Face the player.
13:EDDE   8   8   LDA $11
13:EDE0   8   8   BIT #$40
13:EDE2   8   8   BEQ $13:EDEA      ; Facing left uses the opposite low-byte test.
13:EDE4   8   8   LDA $05
13:EDE6   8   8   BPL $13:EDEE      ; Facing right accepts X low byte below 128.
13:EDE8   8   8   BRA $13:EDFD      ; Otherwise restart the jump.
```

### 13:EDEA

Test left-facing eligibility.

```asm
; Source    M   X   Instruction       Interpretation
13:EDEA   8   8   LDA $05
13:EDEC   8   8   BPL $13:EDFD      ; A left-facing body with X low byte below 128 also restarts the jump.
```

### 13:EDEE

Arm the first volley.

```asm
; Source    M   X   Instruction       Interpretation
13:EDEE   8   8   LDA #$02
13:EDF0   8   8   STA $03           ; Select step 2.
13:EDF2   8   8   STZ $3D           ; Clear the release latch.
13:EDF4   8   8   STZ $3C           ; Clear child acknowledgements.
13:EDF6   8   8   LDA #$09
13:EDF8   8   8   JSL $04B967       ; Select script 9.
13:EDFC   8   8   RTS
```

### 13:EDFD

Fall back to another jump.

```asm
; Source    M   X   Instruction       Interpretation
13:EDFD   8   8   LDA #$02
13:EDFF   8   8   STA $02           ; Set action 2.
13:EE01   8   8   STZ $03           ; Reset nested step.
13:EE03   8   8   RTS
```

### 13:EE04

Attempt up to three outbound children once.

```asm
; Source    M   X   Instruction       Interpretation
13:EE04   8   8   LDA $3D
13:EE06   8   8   BNE $13:EE19      ; If latched, test only for the animation end.
13:EE08   8   8   LDA $0F
13:EE0A   8   8   BIT #$40
13:EE0C   8   8   BEQ $13:EE29      ; Wait for bit 6 before any request.
13:EE0E   8   8   LDA #$3C
13:EE10   8   8   JSL $018000       ; Issue the request before allocation.
13:EE14   8   8   INC $3D           ; Latch even if no slots remain.
13:EE16   8   8   JSR $F181         ; Attempt form 2 indices 2, 1, 0.
13:EE19   8   8   LDA $0F
13:EE1B   8   8   BPL $13:EE29      ; Hold until bit 7 is set.
13:EE1D   8   8   LDA #$04
13:EE1F   8   8   STA $03           ; Select wait step 4.
13:EE21   8   8   STZ $3D           ; Reset the release latch.
13:EE23   8   8   LDA #$00
13:EE25   8   8   JSL $04B967       ; Select script zero.
13:EE29   8   8   RTS
```

### 13:EE2A

Wait for the first child signal.

```asm
; Source    M   X   Instruction       Interpretation
13:EE2A   8   8   LDA $3C
13:EE2C   8   8   AND #$01
13:EE2E   8   8   BEQ $13:EE3A      ; Bit 0 clear leaves this step unchanged.
13:EE30   8   8   LDA #$06
13:EE32   8   8   STA $03           ; Select second-volley step 6.
13:EE34   8   8   LDA #$08
13:EE36   8   8   JSL $04B967       ; Start selector 8.
13:EE3A   8   8   RTS
```

### 13:EE3B

Attempt up to three children for the second volley.

```asm
; Source    M   X   Instruction       Interpretation
13:EE3B   8   8   LDA $3D
13:EE3D   8   8   BNE $13:EE50      ; A previous release skips the request.
13:EE3F   8   8   LDA $0F
13:EE41   8   8   BIT #$40
13:EE43   8   8   BEQ $13:EE60      ; Wait for bit 6.
13:EE45   8   8   LDA #$3D
13:EE47   8   8   JSL $018000       ; Issue the request before allocation.
13:EE4B   8   8   INC $3D           ; Latch this release.
13:EE4D   8   8   JSR $F1A0         ; Attempt form 4 indices 2, 1, 0.
13:EE50   8   8   LDA $0F
13:EE52   8   8   BPL $13:EE60      ; Hold until bit 7 is set.
13:EE54   8   8   LDA #$08
13:EE56   8   8   STA $03           ; Wait at step 8.
13:EE58   8   8   STZ $3D           ; Clear the latch.
13:EE5A   8   8   LDA #$00
13:EE5C   8   8   JSL $04B967       ; Select script zero.
13:EE60   8   8   RTS
```

### 13:EE61

Wait for the second acknowledgement.

```asm
; Source    M   X   Instruction       Interpretation
13:EE61   8   8   LDA $3C
13:EE63   8   8   BIT #$02
13:EE65   8   8   BEQ $13:EE71      ; Bit 1 clear holds this step.
13:EE67   8   8   LDA #$0A
13:EE69   8   8   STA $03           ; Enter pull step $0A. Its publication permits the first volley to reverse.
13:EE6B   8   8   LDA #$0A
13:EE6D   8   8   JSL $04B967       ; Select script $0A.
13:EE71   8   8   RTS
```

### 13:EE72

Check completion before moving the player.

```asm
; Source    M   X   Instruction       Interpretation
13:EE72   8   8   LDA $3C
13:EE74   8   8   BIT #$04
13:EE76   8   8   BEQ $13:EE8C      ; Bit 2 clear permits the pull attempt.
13:EE78   8   8   LDA #$0C
13:EE7A   8   8   STA $03           ; Otherwise enter step $0C.
13:EE7C   8   8   LDA #$3E
13:EE7E   8   8   JSL $018000       ; Issue the request before allocation.
13:EE82   8   8   JSR $F151         ; Attempt form 6 indices 1 and 0.
13:EE85   8   8   LDA #$0C
13:EE87   8   8   JSL $04B967       ; Select the finishing script.
13:EE8B   8   8   RTS
```

### 13:EE8C

Apply the right-facing pull to a single byte.

```asm
; Source    M   X   Instruction       Interpretation
13:EE8C   8   8   LDA $0A03
13:EE8F   8   8   BIT #$03
13:EE91   8   8   BNE $13:EEAF      ; Either low movement flag blocks the write.
13:EE93   8   8   LDA $11
13:EE95   8   8   BIT #$40
13:EE97   8   8   BEQ $13:EEA5      ; Bit 6 clear selects the left-facing comparison.
13:EE99   8   8   LDA $09DD
13:EE9C   8   8   CMP $05
13:EE9E   8   8   BCC $13:EEAF      ; Unsigned player X low below body X low suppresses the decrement.
13:EEA0   8   8   DEC $09DD         ; Equality is included. Decrement only $09DD, with no high-byte borrow.
13:EEA3   8   8   BRA $13:EEAF      ; Finish the step.
```

### 13:EEA5

Apply the left-facing pull.

```asm
; Source    M   X   Instruction       Interpretation
13:EEA5   8   8   LDA $09DD
13:EEA8   8   8   CMP $05
13:EEAA   8   8   BCS $13:EEAF      ; Equality or a greater player X low suppresses the increment.
13:EEAC   8   8   INC $09DD         ; Increment only $09DD for a smaller low byte.
13:EEAF   8   8   RTS
```

### 13:EEB0

End the volley.

```asm
; Source    M   X   Instruction       Interpretation
13:EEB0   8   8   LDA $0F
13:EEB2   8   8   BPL $13:EEBE      ; Wait while bit 7 is clear.
13:EEB4   8   8   STZ $02           ; Return to idle.
13:EEB6   8   8   STZ $03           ; Reset the step.
13:EEB8   8   8   LDA #$00
13:EEBA   8   8   JSL $04B967       ; Select script zero.
13:EEBE   8   8   RTS
```

### 13:EEBF

Select one of nine charge steps.

```asm
; Source    M   X   Instruction       Interpretation
13:EEBF   8   8   LDX $03
13:EEC1   8   8   JMP ($EEC4,X)     ; Tail-dispatch through the charge table.
```

### 13:EED6

Choose charge facing from bit 7 of integer X low.

```asm
; Source    M   X   Instruction       Interpretation
13:EED6   8   8   LDA $05
13:EED8   8   8   BMI $13:EEE0      ; A low byte of 128 or more takes the left-facing branch.
13:EEDA   8   8   LDA #$40
13:EEDC   8   8   TSB $11           ; Set the facing bit.
13:EEDE   8   8   BRA $13:EEE4      ; Join velocity calculation.
```

### 13:EEE0

Set left-facing charge orientation.

```asm
; Source    M   X   Instruction       Interpretation
13:EEE0   8   8   LDA #$40
13:EEE2   8   8   TRB $11           ; Clear bit 6.
```

### 13:EEE4

Aim at camera left plus 128 pixels.

```asm
; Source    M   X   Instruction       Interpretation
13:EEE4   8   8   REP #$21
13:EEE6  16   8   LDA $1E5D
13:EEE9  16   8   ADC #$0080
13:EEEC  16   8   SEC
13:EEED  16   8   SBC $05           ; Compute the signed integer pixel difference to the horizontal target.
13:EEEF  16   8   STA $0000         ; Save the difference in scratch.
13:EEF2  16   8   ASL A
13:EEF3  16   8   ASL A
13:EEF4  16   8   CLC
13:EEF5  16   8   ADC $0000         ; Add it to four times itself in 16-bit arithmetic.
13:EEF8  16   8   STA $1A           ; Store five horizontal subpixels per pixel of distance.
13:EEFA  16   8   LDA #$0700
13:EEFD  16   8   STA $1C           ; Set upward velocity to 7 pixels per update.
13:EEFF  16   8   SEP #$20
13:EF01   8   8   LDA #$40
13:EF03   8   8   STA $1E           ; Set gravity to one quarter pixel per update squared.
13:EF05   8   8   LDA #$02
13:EF07   8   8   STA $03           ; Select windup step 2.
13:EF09   8   8   LDA #$03
13:EF0B   8   8   JSL $04B967       ; Select script 3.
13:EF0F   8   8   RTS
```

### 13:EF10

Wait for windup completion.

```asm
; Source    M   X   Instruction       Interpretation
13:EF10   8   8   LDA $0F
13:EF12   8   8   BMI $13:EF15      ; Bit 7 set enters the first charge movement on this dispatch.
13:EF14   8   8   RTS
```

### 13:EF15

Begin the charge jump.

```asm
; Source    M   X   Instruction       Interpretation
13:EF15   8   8   STZ $3D           ; Clear the falling selector latch, unlike the regular jump.
13:EF17   8   8   LDA #$04
13:EF19   8   8   STA $03           ; Set step 4.
13:EF1B   8   8   LDA #$04
13:EF1D   8   8   JSL $04B967       ; Select script 4 and fall through to movement.
```

### 13:EF21

Probe terrain even on the first charge displacement.

```asm
; Source    M   X   Instruction       Interpretation
13:EF21   8   8   LDA #$01
13:EF23   8   8   STA $2F           ; Set the airborne byte.
13:EF25   8   8   LDA $3D
13:EF27   8   8   BNE $13:EF35      ; A prior selector change skips duplicate changes.
13:EF29   8   8   LDA $1D
13:EF2B   8   8   BPL $13:EF35      ; Check stored vertical speed before acceleration. A nonnegative word skips the change.
13:EF2D   8   8   INC $3D           ; Latch the switch.
13:EF2F   8   8   LDA #$05
13:EF31   8   8   JSL $04B967       ; Select the falling script.
13:EF35   8   8   JSL $02D6F8       ; Apply gravity and move.
13:EF39   8   8   JSL $04C0F7       ; Probe terrain immediately.
13:EF3D   8   8   LDA $2B
13:EF3F   8   8   BIT #$04
13:EF41   8   8   BEQ $13:EF59      ; Only the floor bit lands the charge.
13:EF43   8   8   LDA #$0A
13:EF45   8   8   LDX #$01
13:EF47   8   8   LDY #$01
13:EF49   8   8   JSL $04D5A2       ; Request ten shake ticks.
13:EF4D   8   8   LDA #$06
13:EF4F   8   8   STA $03           ; Enter landing step 6.
13:EF51   8   8   STZ $3D           ; Clear the action latch.
13:EF53   8   8   LDA #$07
13:EF55   8   8   JSL $04B967       ; Select the landing script.
13:EF59   8   8   RTS
```

### 13:EF5A

Start the charge effect on landing completion.

```asm
; Source    M   X   Instruction       Interpretation
13:EF5A   8   8   LDA $0F
13:EF5C   8   8   BPL $13:EF75      ; Wait for bit 7.
13:EF5E   8   8   LDA #$08
13:EF60   8   8   STA $03           ; Set step 8.
13:EF62   8   8   JSR $F1F9         ; Attempt one small-effect slot.
13:EF65   8   8   LDA #$14
13:EF67   8   8   STA $39           ; Set 20 updates.
13:EF69   8   8   LDA #$74
13:EF6B   8   8   JSL $01802B       ; Issue the transition request.
13:EF6F   8   8   LDA #$0C
13:EF71   8   8   JSL $04B967       ; Select script $0C.
13:EF75   8   8   RTS
```

### 13:EF76

Switch to the deflecting receiver after the first delay.

```asm
; Source    M   X   Instruction       Interpretation
13:EF76   8   8   DEC $39
13:EF78   8   8   BNE $13:EF93      ; Wait for a zero decrement result.
13:EF7A   8   8   LDA #$70
13:EF7C   8   8   JSL $01802B       ; Issue the transition request.
13:EF80   8   8   LDA #$0A
13:EF82   8   8   STA $03           ; Select step $0A.
13:EF84   8   8   LDA #$0D
13:EF86   8   8   STA $28           ; Set receiver $0D.
13:EF88   8   8   STA $1F57         ; Update its recovery copy in the same step.
13:EF8B   8   8   STZ $3D           ; Clear the launch latch.
13:EF8D   8   8   LDA #$0E
13:EF8F   8   8   JSL $04B967       ; Select script $0E.
13:EF93   8   8   RTS
```

### 13:EF94

Attempt one charge pair.

```asm
; Source    M   X   Instruction       Interpretation
13:EF94   8   8   JSR $F0FE         ; Update attributes for the current tick.
13:EF97   8   8   LDA $3D
13:EF99   8   8   BNE $13:EFA9      ; A nonzero latch goes to the second countdown.
13:EF9B   8   8   LDA $0F
13:EF9D   8   8   BPL $13:EFA8      ; Wait for bit 7.
13:EF9F   8   8   LDA #$14
13:EFA1   8   8   STA $39           ; Load 20 ticks.
13:EFA3   8   8   INC $3D           ; Mark the pair as requested.
13:EFA5   8   8   JSR $F117         ; Attempt up to two form-$0A projectiles.
13:EFA8   8   8   RTS
```

### 13:EFA9

Enter the repeated pulse phase.

```asm
; Source    M   X   Instruction       Interpretation
13:EFA9   8   8   DEC $39
13:EFAB   8   8   BNE $13:EFA8      ; Return until the second counter reaches zero.
13:EFAD   8   8   LDA #$71
13:EFAF   8   8   JSL $01802B       ; Issue the transition request.
13:EFB3   8   8   LDA #$0C
13:EFB5   8   8   STA $03           ; Enter step $0C.
13:EFB7   8   8   LDA #$08
13:EFB9   8   8   STA $3A           ; Set eight groups.
13:EFBB   8   8   LDA #$28
13:EFBD   8   8   STA $39           ; Seed the first group with 40.
13:EFBF   8   8   LDA #$28
13:EFC1   8   8   LDX #$03
13:EFC3   8   8   LDY #$01
13:EFC5   8   8   JSL $04D5A2       ; Request 40 shake ticks.
13:EFC9   8   8   LDA #$0F
13:EFCB   8   8   JSL $04B967       ; Select script $0F.
13:EFCF   8   8   RTS
```

### 13:EFD0

Separate each zero-entry boundary from the previous decrement to zero.

```asm
; Source    M   X   Instruction       Interpretation
13:EFD0   8   8   JSR $F0FE         ; Refresh attributes.
13:EFD3   8   8   LDA $39
13:EFD5   8   8   BNE $13:EFF0      ; Positive count goes to the pulse test.
13:EFD7   8   8   LDA #$48
13:EFD9   8   8   JSL $01802B       ; Issue the boundary request even on the last group.
13:EFDD   8   8   LDA #$28
13:EFDF   8   8   STA $39           ; Reload 40.
13:EFE1   8   8   DEC $3A           ; Decrement the group count.
13:EFE3   8   8   BEQ $13:EFFC      ; Zero exits without requesting another shake.
13:EFE5   8   8   LDA #$28
13:EFE7   8   8   LDX #$03
13:EFE9   8   8   LDY #$01
13:EFEB   8   8   JSL $04D5A2       ; Restart the shake for a continuing group.
13:EFEF   8   8   RTS
```

### 13:EFF0

Attempt pulses at remaining counts 32, 16 and 0.

```asm
; Source    M   X   Instruction       Interpretation
13:EFF0   8   8   DEC $39           ; Decrement before masking.
13:EFF2   8   8   LDA $39
13:EFF4   8   8   AND #$0F
13:EFF6   8   8   BNE $13:EFFB      ; A nonzero low nibble skips allocation.
13:EFF8   8   8   JSR $F13F         ; Request a single form-8 child. Each 40-step group has a separate 41st boundary dispatch.
13:EFFB   8   8   RTS
```

### 13:EFFC

Prepare the dash.

```asm
; Source    M   X   Instruction       Interpretation
13:EFFC   8   8   LDA #$0E
13:EFFE   8   8   STA $03           ; Set step $0E.
13:F000   8   8   RTS
```

### 13:F001

Face the player for a horizontal dash.

```asm
; Source    M   X   Instruction       Interpretation
13:F001   8   8   JSR $F0FE         ; Refresh attributes.
13:F004   8   8   JSL $02E13F       ; Update facing.
13:F008   8   8   LDA $11
13:F00A   8   8   BIT #$40
13:F00C   8   8   BEQ $13:F012      ; Use negative speed for a clear facing bit.
13:F00E   8   8   LDA #$03
13:F010   8   8   BRA $13:F014      ; Join the velocity store with high byte 3.
```

### 13:F012

Set the dash speed and contact damage.

```asm
; Source    M   X   Instruction       Interpretation
13:F012   8   8   LDA #$FD          ; The left-facing high byte is $FD.
13:F014   8   8   STA $1B           ; Write the high velocity byte.
13:F016   8   8   STZ $1A           ; Clear the low byte for exactly three pixels per update.
13:F018   8   8   LDA #$10
13:F01A   8   8   STA $03           ; Enter step $10.
13:F01C   8   8   LDA #$06
13:F01E   8   8   STA $26           ; Raise contact damage to 6.
13:F020   8   8   LDA #$11
13:F022   8   8   JSL $04B967       ; Select script $11.
13:F026   8   8   RTS
```

### 13:F027

Dash until side contact.

```asm
; Source    M   X   Instruction       Interpretation
13:F027   8   8   JSR $F0FE         ; Refresh attributes.
13:F02A   8   8   JSL $02D7F3       ; Integrate only X.
13:F02E   8   8   JSL $04C0F7       ; Resolve terrain.
13:F032   8   8   LDA $2B
13:F034   8   8   BIT #$03
13:F036   8   8   BEQ $13:F055      ; No wall means continued dashing.
13:F038   8   8   LDA $11
13:F03A   8   8   AND #$40
13:F03C   8   8   ORA $38
13:F03E   8   8   STA $11           ; Restore base attributes and facing.
13:F040   8   8   LDA #$02
13:F042   8   8   STA $26           ; Return contact damage to 2.
13:F044   8   8   LDA #$16
13:F046   8   8   STA $28           ; Restore receiver $16 before the weapon pass.
13:F048   8   8   STA $1F57         ; Update the saved receiver too.
13:F04B   8   8   STZ $02           ; Return to idle.
13:F04D   8   8   STZ $03           ; Reset the step.
13:F04F   8   8   LDA #$00
13:F051   8   8   JSL $04B967       ; Select script zero.
13:F055   8   8   RTS
```

### 13:F056

Initialize weakness stun.

```asm
; Source    M   X   Instruction       Interpretation
13:F056   8   8   LDA $03
13:F058   8   8   BNE $13:F081      ; A nonzero step enters the continuing handler.
13:F05A   8   8   LDA $28
13:F05C   8   8   CMP #$0D
13:F05E   8   8   BNE $13:F068      ; Only a current receiver of $0D takes the attribute restore path.
13:F060   8   8   LDA $11
13:F062   8   8   AND #$40
13:F064   8   8   ORA $38
13:F066   8   8   STA $11           ; Restore base attributes while retaining facing.
13:F068   8   8   LDA $2F
13:F06A   8   8   BEQ $13:F074      ; A grounded start preserves the velocity words.
13:F06C   8   8   STZ $1A           ; Airborne entry clears all four velocity bytes.
13:F06E   8   8   STZ $1B
13:F070   8   8   STZ $1C
13:F072   8   8   STZ $1D
13:F074   8   8   LDA #$B4
13:F076   8   8   STA $37           ; Replace the 60-tick recovery with 180.
13:F078   8   8   LDA #$3C
13:F07A   8   8   STA $39           ; Set a separate 60-tick grounded countdown.
13:F07C   8   8   LDA #$02
13:F07E   8   8   STA $03           ; Set continuing step 2.
13:F080   8   8   RTS
```

### 13:F081

Separate airborne recovery from the grounded timer.

```asm
; Source    M   X   Instruction       Interpretation
13:F081   8   8   LDA $2F
13:F083   8   8   BEQ $13:F08E      ; Grounded updates decrement the timer.
13:F085   8   8   JSL $02D6F8       ; Otherwise accelerate and move.
13:F089   8   8   JSL $04C0F7       ; Resolve terrain without consuming a grounded countdown tick.
13:F08D   8   8   RTS
```

### 13:F08E

Return to idle after 60 grounded countdown updates.

```asm
; Source    M   X   Instruction       Interpretation
13:F08E   8   8   DEC $39
13:F090   8   8   BNE $13:F0A0      ; Continue until the decrement produces zero.
13:F092   8   8   LDA #$3C
13:F094   8   8   STA $39           ; Reload 60.
13:F096   8   8   STZ $02           ; Select idle.
13:F098   8   8   STZ $03           ; Clear step.
13:F09A   8   8   LDA #$00
13:F09C   8   8   JSL $04B967       ; Start selector zero.
13:F0A0   8   8   RTS
```

### 13:F0A1

Select a defeat phase using the former group counter.

```asm
; Source    M   X   Instruction       Interpretation
13:F0A1   8   8   LDX $3A
13:F0A3   8   8   JMP ($F0A6,X)     ; Three near entries select startup, continuation or completion.
```

### 13:F0AC

Start the shared defeat sequence.

```asm
; Source    M   X   Instruction       Interpretation
13:F0AC   8   8   STZ $0B           ; Clear the placement parameter.
13:F0AE   8   8   JML $02E0BA       ; Transfer to the common initializer with D still on this actor.
```

### 13:F0B2

Wait for the common defeat controller.

```asm
; Source    M   X   Instruction       Interpretation
13:F0B2   8   8   JML $02E0E6       ; The shared service advances +$3A on completion.
```

### 13:F0B6

Separate normal progression from the rematch.

```asm
; Source    M   X   Instruction       Interpretation
13:F0B6   8   8   JSL $04D8CF       ; Compare the stage again, including on the already-cleared shortcut.
13:F0BA   8   8   BEQ $13:F0C6      ; Stage $0C uses the rematch path.
13:F0BC   8   8   LDA #$FF
13:F0BE   8   8   STA $1FC0         ; Store the entire byte $FF, not just bit 6.
13:F0C1   8   8   INC $1F36         ; Increment the global progression byte.
13:F0C4   8   8   BRA $13:F0CF      ; Join local retirement.
```

### 13:F0C6

Complete a rematch.

```asm
; Source    M   X   Instruction       Interpretation
13:F0C6   8   8   JSL $04D8E1       ; Invoke the shared rematch completion helper.
13:F0CA   8   8   LDA #$10
13:F0CC   8   8   TSB $1FDA         ; Set only bit 4 of $1FDA.
13:F0CF   8   8   JML $02D928       ; Clear the local record without a source marker write.
```

### 13:F0D3

Request paired effects around a regular jump landing.

```asm
; Source    M   X   Instruction       Interpretation
13:F0D3   8   8   REP #$20
13:F0D5  16   8   LDA #$0018
13:F0D8  16   8   STA $0000         ; Set the first offset word to 24.
13:F0DB  16   8   STA $0002         ; Set the second offset word to 24.
13:F0DE  16   8   STZ $0004         ; Clear the first velocity argument.
13:F0E1  16   8   LDA #$00C0
13:F0E4  16   8   STA $0006         ; Store the second velocity argument $00C0.
13:F0E7  16   8   SEP #$20
13:F0E9   8   8   JSL $02DF8A       ; Make the first attempt.
13:F0ED   8   8   LDA $11
13:F0EF   8   8   EOR #$40
13:F0F1   8   8   STA $11           ; Toggle facing for the second attempt.
13:F0F3   8   8   JSL $02DF8A       ; Request the opposite side independently.
13:F0F7   8   8   LDA $11
13:F0F9   8   8   EOR #$40
13:F0FB   8   8   STA $11           ; Toggle back regardless of allocation.
13:F0FD   8   8   RTS
```

### 13:F0FE

Rebuild the charge attributes from counter bit 1.

```asm
; Source    M   X   Instruction       Interpretation
13:F0FE   8   8   LDA $09CC
13:F101   8   8   AND #$02          ; Retain only bit 1 of $09CC.
13:F103   8   8   CLC
13:F104   8   8   ADC #$04
13:F106   8   8   CLC
13:F107   8   8   ADC #$29
13:F109   8   8   STA $0000         ; The temporary result is $2D or $2F.
13:F10C   8   8   LDA $11
13:F10E   8   8   AND #$40          ; Preserve only facing from the previous attribute byte.
13:F110   8   8   CLC
13:F111   8   8   ADC $0000
13:F114   8   8   STA $11           ; Store the combined value.
13:F116   8   8   RTS
```

### 13:F117

Allocate the two charge columns in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
13:F117   8   8   REP #$10
13:F119   8  16   JSL $02D8DE       ; Request a projectile slot with 16-bit X.
13:F11D   8  16   BNE $13:F17E      ; Failure skips both children.
13:F11F   8  16   JSR $F1BF         ; Initialize common projectile fields.
13:F122   8  16   LDA #$0A
13:F124   8  16   STA $000B,X       ; Set form $0A.
13:F127   8  16   STZ $003A,X       ; Set index zero.
13:F12A   8  16   JSL $02D8DE       ; Search for a separate slot.
13:F12E   8  16   BNE $13:F17E      ; A full pool retains the first column.
13:F130   8  16   JSR $F1BF         ; Initialize the second child.
13:F133   8  16   LDA #$0A
13:F135   8  16   STA $000B,X       ; Set the same form.
13:F138   8  16   LDA #$01
13:F13A   8  16   STA $003A,X       ; Set index one.
13:F13D   8  16   BRA $13:F17E      ; Join the width restore.
```

### 13:F13F

Attempt one pulse allocation.

```asm
; Source    M   X   Instruction       Interpretation
13:F13F   8   8   REP #$10
13:F141   8  16   JSL $02D8DE       ; Search the projectile pool.
13:F145   8  16   BNE $13:F17E      ; Failure ends this attempt.
13:F147   8  16   JSR $F1BF         ; Initialize the child.
13:F14A   8  16   LDA #$08
13:F14C   8  16   STA $000B,X       ; Set form 8.
13:F14F   8  16   BRA $13:F17E      ; Return through the common width restore.
```

### 13:F151

Allocate two finishers in descending order.

```asm
; Source    M   X   Instruction       Interpretation
13:F151   8   8   REP #$10
13:F153   8  16   LDA #$01
13:F155   8  16   STA $39           ; Set initial index 1.
13:F157   8  16   JSL $02D8DE       ; Search for each child independently.
13:F15B   8  16   BNE $13:F17E      ; On exhaustion stop without decrementing the failed index.
13:F15D   8  16   JSR $F1BF         ; Initialize the common fields.
13:F160   8  16   LDA #$06
13:F162   8  16   STA $000B,X       ; Set form 6.
13:F165   8  16   LDA $39
13:F167   8  16   STA $003A,X       ; Copy the current index.
13:F16A   8  16   DEC $39           ; Decrement after successful assignment.
13:F16C   8  16   BPL $13:F157      ; Repeat while the result is nonnegative.
13:F16E   8  16   BRA $13:F17E      ; Restore widths on completion.
```

### 13:F170

Attempt a single shot.

```asm
; Source    M   X   Instruction       Interpretation
13:F170   8   8   REP #$10
13:F172   8  16   JSL $02D8DE       ; Search the same projectile pool.
13:F176   8  16   BNE $13:F17E      ; A failed attempt leaves no child.
13:F178   8  16   JSR $F1BF         ; Initialize a successful child.
13:F17B   8  16   STZ $000B,X       ; Form zero identifies the single shot.
```

### 13:F17E

Return from the projectile request helpers.

```asm
; Source    M   X   Instruction       Interpretation
13:F17E   8  16   SEP #$30          ; Normalize both widths to 8 bits regardless of success.
13:F180   8   8   RTS
```

### 13:F181

Allocate first-volley indices 2 through 0.

```asm
; Source    M   X   Instruction       Interpretation
13:F181   8   8   REP #$10
13:F183   8  16   LDA #$02
13:F185   8  16   STA $39           ; Seed the descending counter.
13:F187   8  16   JSL $02D8DE       ; Request a projectile slot.
13:F18B   8  16   BNE $13:F17E      ; Failure returns before writing the index.
13:F18D   8  16   JSR $F1BF         ; Initialize the common fields.
13:F190   8  16   LDA #$02
13:F192   8  16   STA $000B,X       ; Set form 2.
13:F195   8  16   LDA $39
13:F197   8  16   STA $003A,X       ; Copy the counter into child +$3A.
13:F19A   8  16   DEC $39           ; Decrement after success.
13:F19C   8  16   BMI $13:F17E      ; Exit when the byte becomes $FF.
13:F19E   8  16   BRA $13:F187      ; Otherwise repeat.
```

### 13:F1A0

Allocate second-volley indices 2 through 0.

```asm
; Source    M   X   Instruction       Interpretation
13:F1A0   8   8   REP #$10
13:F1A2   8  16   LDA #$02
13:F1A4   8  16   STA $39           ; Seed the descending counter.
13:F1A6   8  16   JSL $02D8DE       ; Request the next slot.
13:F1AA   8  16   BNE $13:F17E      ; Failure preserves the already allocated children.
13:F1AC   8  16   JSR $F1BF         ; Initialize the selected child.
13:F1AF   8  16   LDA #$04
13:F1B1   8  16   STA $000B,X       ; Set form 4.
13:F1B4   8  16   LDA $39
13:F1B6   8  16   STA $003A,X       ; Store its index.
13:F1B9   8  16   DEC $39           ; Decrement after success.
13:F1BB   8  16   BMI $13:F17E      ; A negative result finishes this volley.
13:F1BD   8  16   BRA $13:F1A6      ; Otherwise repeat.
```

### 13:F1BF

Initialize an ID $27 projectile with a 16-bit slot index.

```asm
; Source    M   X   Instruction       Interpretation
13:F1BF   8  16   REP #$10
13:F1C1   8  16   INC $0000,X       ; Increment the free slot's activity byte.
13:F1C4   8  16   LDA #$27
13:F1C6   8  16   STA $000A,X       ; Set projectile ID $27.
13:F1C9   8  16   STZ $0001,X       ; Clear mode.
13:F1CC   8  16   LDA #$16
13:F1CE   8  16   STA $0028,X       ; Replace the allocator default with receiver $16.
13:F1D1   8  16   LDA $18
13:F1D3   8  16   STA $0018,X       ; Copy the owner's +$18 byte.
13:F1D6   8  16   LDA $16
13:F1D8   8  16   INC A
13:F1D9   8  16   STA $0016,X       ; Use owner +$16 plus one.
13:F1DC   8  16   LDA $11
13:F1DE   8  16   ORA $38
13:F1E0   8  16   CLC
13:F1E1   8  16   ADC #$02
13:F1E3   8  16   STA $0011,X       ; Combine current and saved attributes and add two.
13:F1E6   8  16   REP #$20
13:F1E8  16  16   LDA $05
13:F1EA  16  16   STA $0005,X       ; Copy integer X only.
13:F1ED  16  16   LDA $08
13:F1EF  16  16   STA $0008,X       ; Copy integer Y only.
13:F1F2  16  16   TDC
13:F1F3  16  16   STA $003E,X       ; Store the owner D in child +$3E.
13:F1F6  16  16   SEP #$20          ; Return with M=8, X=16.
13:F1F8   8  16   RTS
```

### 13:F1F9

Use a different pool for the charge effect.

```asm
; Source    M   X   Instruction       Interpretation
13:F1F9   8   8   REP #$10
13:F1FB   8  16   JSL $02D859       ; Request a 32-byte small-effect slot.
13:F1FF   8  16   BNE $13:F207      ; On failure skip the initializer.
13:F201   8  16   JSR $F20A         ; Initialize the effect.
13:F204   8  16   STZ $000B,X       ; Clear its parameter.
13:F207   8  16   SEP #$10          ; Restore byte indexes.
13:F209   8   8   RTS
```

### 13:F20A

Initialize a small effect with a shorter parent-link offset.

```asm
; Source    M   X   Instruction       Interpretation
13:F20A   8  16   REP #$10
13:F20C   8  16   LDA #$01
13:F20E   8  16   STA $0000,X       ; Set activity 1.
13:F211   8  16   LDA #$0D
13:F213   8  16   STA $000A,X       ; Use effect ID $0D.
13:F216   8  16   LDA $11
13:F218   8  16   ORA $38
13:F21A   8  16   CLC
13:F21B   8  16   ADC #$02
13:F21D   8  16   STA $0011,X       ; Write the combined attributes plus two.
13:F220   8  16   LDA $16
13:F222   8  16   INC A
13:F223   8  16   STA $0016,X       ; Store owner +$16 plus one.
13:F226   8  16   REP #$20
13:F228  16  16   LDA $05
13:F22A  16  16   STA $0005,X       ; Copy integer X.
13:F22D  16  16   LDA $08
13:F22F  16  16   STA $0008,X       ; Copy integer Y.
13:F232  16  16   TDC
13:F233  16  16   STA $001E,X       ; Store D at +$1E instead of the projectile's +$3E.
13:F236  16  16   SEP #$20          ; Retain 16-bit X until the caller restores it.
13:F238   8  16   RTS
```

### 80:DD10

Select an enemy by its ID after preserving integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save pre-update X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save pre-update Y.
80:DD1A  16   8   SEP #$20          ; Use byte A with the enemy pass's byte indexes.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the prior submission bit.
80:DD20   8   8   LDA $0A           ; Read $58 for these placements.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Index the bank-$80 table by $B0 bytes.
```

### 80:FCBF

Bridge from the type 3 table to the boss controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FCBF   8   8   JSL $13EA67       ; Call bank $13 with the slot direct page intact.
80:FCC3   8   8   RTS               ; Resume the enemy pass.
```

### 04:D8CF

Classify the encounter by stage.

```asm
; Source    M   X   Instruction       Interpretation
04:D8CF   8   8   LDA $1FAE         ; Read the current stage byte.
04:D8D2   8   8   CMP #$0C          ; Equality with $0C sets Z for rematch branches.
04:D8D4   8   8   RTL
```

### 04:D8D5

Check the player's health before the action.

```asm
; Source    M   X   Instruction       Interpretation
04:D8D5   8   8   LDA $09FF
04:D8D8   8   8   AND #$7F          ; Ignore the high bit.
04:D8DA   8   8   BNE $04:D8E0      ; Positive health skips the write.
04:D8DC   8   8   LDA #$01
04:D8DE   8   8   STA $30           ; Zero health stores 1 in the actor's +$30.
04:D8E0   8   8   RTL
```

### 02:DF64

The common recovery helper runs before the body action.

```asm
; Source    M   X   Instruction       Interpretation
02:DF64   8   8   LDA $37
02:DF66   8   8   BNE $02:DF6D      ; A nonzero timer takes the timed path.
02:DF68   8   8   LDA $38
02:DF6A   8   8   TSB $11           ; Otherwise OR the base attributes into the current byte.
02:DF6C   8   8   RTL
```

### 02:DF6D

Restore the saved receiver on the update the countdown reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
02:DF6D   8   8   LDA #$0E
02:DF6F   8   8   TRB $11           ; Clear the low attribute mask.
02:DF71   8   8   LDA $09CC
02:DF74   8   8   LSR A
02:DF75   8   8   LSR A
02:DF76   8   8   BCC $02:DF7C      ; Counter bit 1 controls whether the base bits are reinstated.
02:DF78   8   8   LDA $38
02:DF7A   8   8   TSB $11           ; Merge saved attributes.
02:DF7C   8   8   DEC $37           ; Decrement the timer.
02:DF7E   8   8   BNE $02:DF89      ; Return early while it remains nonzero.
02:DF80   8   8   LDA $38
02:DF82   8   8   TSB $11           ; Restore base bits.
02:DF84   8   8   LDA $1F57         ; Read the saved global receiver.
02:DF87   8   8   STA $28           ; Restore it to +$28.
02:DF89   8   8   RTL
```

### 02:D8DE

Find a free projectile record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Begin at $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; A zero first word selects this record.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Step by $40 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Repeat below $1518 for eight slots.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return one on exhaustion with X still 16-bit.
02:D8F7   8  16   RTL
```

### 02:D8F8

Set the initial projectile receiver.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Store receiver 3 before the boss overwrites it.
02:D8FF   8  16   SEP #$22          ; Set Z and narrow A, returning the slot in 16-bit X.
02:D901   8  16   RTL
```

### 02:E0BA

Start the shared defeat delay.

```asm
; Source    M   X   Instruction       Interpretation
02:E0BA   8   8   SEP #$30
02:E0BC   8   8   STZ $00CB
02:E0BF   8   8   STZ $00CC
02:E0C2   8   8   STZ $00CD
02:E0C5   8   8   STZ $34           ; Clear the completion byte.
02:E0C7   8   8   INC $3A           ; Two increments move +$3A to step 2.
02:E0C9   8   8   INC $3A
02:E0CB   8   8   LDA #$3C
02:E0CD   8   8   STA $39           ; Load 60.
02:E0CF   8   8   STZ $1F1F         ; Clear the published boss slot low byte.
02:E0D2   8   8   STZ $1F20         ; Clear its high byte.
02:E0D5   8   8   JSL $04D1CA       ; Request a player wait.
02:E0D9   8   8   LDA #$7F
02:E0DB   8   8   STA $1F4F         ; Set the global mask to $7F.
02:E0DE   8   8   LDA $38
02:E0E0   8   8   TSB $11           ; Merge saved attributes.
02:E0E2   8   8   JML $02D636       ; Submit and return to the outer caller.
```

### 02:E0E6

Wait an extra update after the final decrement.

```asm
; Source    M   X   Instruction       Interpretation
02:E0E6   8   8   LDA $39
02:E0E8   8   8   BEQ $02:E0EE      ; Only an already zero delay reaches the shared effect.
02:E0EA   8   8   DEC $39           ; Decrement the delay.
02:E0EC   8   8   BRA $02:E0E2      ; Continue to submission.
```

### 02:E0EE

Test the completion flag after the common effect.

```asm
; Source    M   X   Instruction       Interpretation
02:E0EE   8   8   JSL $3FE1C9       ; Process the shared defeat effect.
02:E0F2   8   8   LDA $34
02:E0F4   8   8   BPL $02:E0FA      ; Wait until +$34 bit 7 is set.
02:E0F6   8   8   INC $3A           ; Increment +$3A twice to select completion step 4.
02:E0F8   8   8   INC $3A
02:E0FA   8   8   RTL
```

### 08:B03B

Outbound volley contact distinguishes a wall from a floor.

```asm
; Source    M   X   Instruction       Interpretation
08:B03B   8   8   JSL $02D78E       ; Move the child.
08:B03F   8   8   JSL $04C0F7       ; Test terrain.
08:B043   8   8   LDA $2B
08:B045   8   8   BIT #$07
08:B047   8   8   BEQ $08:B063      ; No contact takes the separate counter path.
08:B049   8   8   BIT #$03
08:B04B   8   8   BNE $08:B050      ; Either wall bit reaches the signal write.
08:B04D   8   8   STZ $1D           ; Floor alone clears the vertical speed high byte.
08:B04F   8   8   RTS
```

### 08:B050

Publish the first signal on side contact.

```asm
; Source    M   X   Instruction       Interpretation
08:B050   8   8   REP #$10
08:B052   8  16   LDX $3E           ; Read the 16-bit owner slot.
08:B054   8  16   LDA $003C,X
08:B057   8  16   ORA #$01
08:B059   8  16   STA $003C,X       ; OR bit 0 into the owner's +$3C.
08:B05C   8  16   SEP #$10
08:B05E   8   8   LDA #$02
08:B060   8   8   STA $02           ; Move this child into its wall step.
08:B062   8   8   RTS
```

### 08:B063

Handle outbound flight without contact.

```asm
; Source    M   X   Instruction       Interpretation
08:B063   8   8   LDA $38
08:B065   8   8   BEQ $08:B06D      ; A zero timer has no action.
08:B067   8   8   DEC $38
08:B069   8   8   BNE $08:B06D      ; A still positive count keeps the current speed.
08:B06B   8   8   STZ $1D           ; Clear the speed high byte when the countdown expires.
08:B06D   8   8   RTS
```

### 08:B06E

Wait for the published pull step before reversing.

```asm
; Source    M   X   Instruction       Interpretation
08:B06E   8   8   LDA $1F56
08:B071   8   8   CMP #$0A
08:B073   8   8   BNE $08:B08F      ; Only $1F56 equal to $0A enables reversal.
08:B075   8   8   REP #$20
08:B077  16   8   LDA $1A
08:B079  16   8   EOR #$FFFF
08:B07C  16   8   INC A
08:B07D  16   8   STA $1A           ; Store the two's-complement horizontal speed.
08:B07F  16   8   SEP #$20
08:B081   8   8   LDA #$0A
08:B083   8   8   STA $38           ; Set the return delay to ten.
08:B085   8   8   LDA #$04
08:B087   8   8   STA $02           ; Set projectile step 4.
08:B089   8   8   LDA #$02
08:B08B   8   8   JSL $04B967       ; Select the returning script.
08:B08F   8   8   SEP #$10
08:B091   8   8   RTS
```

### 08:B092

Delay the return without movement.

```asm
; Source    M   X   Instruction       Interpretation
08:B092   8   8   LDA $38
08:B094   8   8   BEQ $08:B099      ; The zero-entry update starts return motion.
08:B096   8   8   DEC $38           ; A nonzero entry decrements and returns.
08:B098   8   8   RTS
```

### 08:B099

Publish completion once the horizontal test succeeds.

```asm
; Source    M   X   Instruction       Interpretation
08:B099   8   8   JSL $02D7F3       ; Integrate only X.
08:B09D   8   8   REP #$10
08:B09F   8  16   LDX $3E           ; Select the owner.
08:B0A1   8  16   JSL $08B170       ; Adjust Y if needed and test X.
08:B0A5   8  16   BCS $08:B0B3      ; Carry set delays completion.
08:B0A7   8  16   LDA $003C,X
08:B0AA   8  16   ORA #$04
08:B0AC   8  16   STA $003C,X       ; OR bit 2 into owner +$3C.
08:B0AF   8  16   LDA #$04
08:B0B1   8  16   STA $01           ; Select projectile retirement.
08:B0B3   8  16   SEP #$10
08:B0B5   8   8   RTS
```

### 08:B0B6

The second volley reuses the outbound handler.

```asm
; Source    M   X   Instruction       Interpretation
08:B0B6   8   8   LDX $02
08:B0B8   8   8   JMP ($B0BB,X)     ; Step 2 instead selects the second acknowledgement.
```

### 08:B0BF

Publish the second signal after reaching the wall.

```asm
; Source    M   X   Instruction       Interpretation
08:B0BF   8   8   REP #$10
08:B0C1   8  16   LDX $3E           ; Select the owner.
08:B0C3   8  16   LDA $003C,X
08:B0C6   8  16   ORA #$02
08:B0C8   8  16   STA $003C,X       ; OR bit 1 into owner +$3C.
08:B0CB   8  16   LDA #$04
08:B0CD   8  16   STA $01           ; Schedule projectile retirement. This near return leaves X at 16 bits.
08:B0CF   8  16   RTS
```

### 08:B170

Correct the returning projectile's Y using only low integer bytes.

```asm
; Source    M   X   Instruction       Interpretation
08:B170   8  16   REP #$10
08:B172   8  16   LDA $08
08:B174   8  16   SEC
08:B175   8  16   SBC $0008,X       ; Subtract owner Y low from projectile Y low.
08:B178   8  16   TAY
08:B179   8  16   BCS $08:B17E      ; Borrow determines whether to negate the byte for the distance comparison.
08:B17B   8  16   EOR #$FF
08:B17D   8  16   INC A
08:B17E   8  16   CMP #$04
08:B180   8  16   BCC $08:B18B      ; Magnitude below four skips vertical correction.
08:B182   8  16   TYA
08:B183   8  16   BPL $08:B189      ; Use the sign of the original byte difference to choose a direction.
08:B185   8  16   INC $08           ; Increment the low Y byte for a negative result.
08:B187   8  16   BRA $08:B18B      ; Always reach the horizontal test.
```

### 08:B189

Only horizontal proximity gates the finish signal.

```asm
; Source    M   X   Instruction       Interpretation
08:B189   8  16   DEC $08           ; Decrement Y low for a nonnegative difference needing correction.
08:B18B   8  16   LDA $05
08:B18D   8  16   SEC
08:B18E   8  16   SBC $0005,X       ; Subtract the owner's low X byte.
08:B191   8  16   BCS $08:B196      ; Skip negation if there was no borrow.
08:B193   8  16   EOR #$FF
08:B195   8  16   INC A
08:B196   8  16   CMP #$08          ; Return carry clear for absolute low-byte difference below eight, independent of Y.
08:B198   8  16   RTL
```

## Sources

- `docs/bosses/review/X3-VoltCatfish.md`
- `docs/bosses/encounters/X3-VoltCatfish.md`
- `docs/bosses/review/volt-catfish/Timing.md`
- `docs/bosses/review/volt-catfish/Projectile.md`
- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.Bosses.X3/Controllers/VoltCatfishControl.cs`
- `XSharp.Bosses.X3/Controllers/VoltCatfishProjectileControl.cs`
- `XSharp.Bosses.X3/VoltCatfish.cs`

## Open questions

- Static ROM and source comparison only. The placements do not establish live room admission, actor scheduling, collision correction, marker timing, available slots, encounter completion or whole-scene parity.
- VoltCatfishControl accepts Rematch and PlayerState. The inspected VoltCatfish.OnThink input initializer leaves both at their defaults and models TransitionBusy with the player's landing state. The native gates read stage $1FAE, player state $09DA and transfer byte $0040 separately. No claim about a separate rematch host follows from this comparison.
- The host's skipped branch ends the introduction, notifies defeat and schedules removal. The ROM's normal skip also writes $FF to $1FC0 and increments $1F36. Equivalence of persistence and callbacks outside the inspected code remains open.
- The native volley consumes a release latch before trying to allocate. The C# model uses the first tick of the flag. The reviewed path supplies no timeout to replace missing acknowledgements. Which partial-allocation cases recover in gameplay was not tested.
- Absolute metadata and body pointers assume the usual data bank $06. Control tables use the program bank. Shared services are summarized at their callers, with the receiver return flags interpreted using the existing contact review. The shared defeat effect's completion time and secondary mode entry conditions were not traced.
