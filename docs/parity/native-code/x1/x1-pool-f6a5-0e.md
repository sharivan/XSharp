# X1 — Shotgun Ice primary, reflected fan and separate trail

X1 weapon byte $10 produces ordinary weapon ID $0E in the $1228 pool. No stage type maps to this directory. The charged request instead produces ID $17. Primary and fragments share the same entry, but the primary alone moves horizontally, requests trails and checks terrain. A successful split can yield fewer than five pieces because the parent still holds its slot. The player count changes by the number actually created minus one and must fall below one before another primary can be admitted. All 68 muzzle bytes, 14 contact bytes, 10 fan bytes and 64 signed vector words match X1ShotgunIceData.g.cs. The launch threshold and trail placement deserve separate regression tests.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon slot | +$00 | 1 | Status. A new primary or fragment enters at 1 and can only resubmit in the restricted pass. | `81:93E8`, `81:9478`, `83:9936`, `80:D3FB`, `80:D41C`, `82:83A5` |
| Weapon slot | +$01 | 1 | Even dispatch offset. Phases 6 and 8 share a destination. | `83:9807`, `83:9818`, `82:83A5`, `84:9E7F`, `84:9E9D`, `84:9EEE`, `84:9F10` |
| Weapon slot | +$02 | 1 | Zero selects the primary movement branch. Fragment initialization increments the previously cleared byte. | `83:98B4`, `83:98BA`, `82:83A7` |
| Weapon slot | +$04 | 3 | X fraction and integer word. Creation and splitting write only the integer portion. | `83:9866`, `83:9948`, `82:8245`, `82:8251`, `82:8259`, `82:8211` |
| Weapon slot | +$07 | 3 | Y fraction and integer word. Positive vertical speed reduces this coordinate. | `83:986F`, `83:994D`, `82:8227`, `82:823A` |
| Weapon slot | +$0A | 1 | Projectile ID $0E, distinct from selected weapon byte $10 and from any stage actor. | `81:952C`, `83:993B`, `80:D449` |
| Weapon slot | +$0B | 1 | Zero for the primary, nonzero vector index for each fragment. Also gates terminal fan creation. | `81:93EB`, `81:947B`, `83:9941`, `83:9838`, `83:98E3` |
| Weapon slot | +$0E | 1 | Presentation status. Zero after viewport rejection, $81 after acceptance. | `80:D447`, `82:80D6`, `82:80DD`, `83:98DA` |
| Weapon slot | +$10 | 1 | Set to $FF. The BIT instruction tests this byte together with the flags above it. | `83:982E`, `83:985A`, `83:9874` |
| Weapon slot | +$11 | 1 | Player-derived flags. Bit 6 controls the primary X displacement and speed. | `83:9821`, `83:9828`, `83:9912` |
| Weapon slot | +$16 | 1 | Shot selection family $44. | `83:9832` |
| Weapon slot | +$18 | 1 | Local placement byte 2. | `83:981C` |
| Weapon slot | +$1A | 2 | Signed 8.8 horizontal velocity. High-byte sign selects the reflected half of the fan. | `83:987B`, `83:989E`, `83:992A`, `82:8243` |
| Weapon slot | +$1C | 2 | Signed 8.8 upward velocity. Zero for the primary. | `83:987D`, `83:98A5`, `82:8225` |
| Weapon slot | +$20 | 2 | Descriptor in data bank $86. $BF6C and $BF76 are ten bytes apart. The managed contact half-extents are 5 by 6 for a primary and 3 by 3 for a fragment. | `83:9882`, `83:98AA`, `84:91C2` |
| Weapon slot | +$22 | 2 | Previous integer X on normal dispatch only. | `80:D43D` |
| Weapon slot | +$24 | 2 | Previous integer Y on normal dispatch only. | `80:D441` |
| Weapon slot | +$2B | 1 | Contact bits. Any nonzero byte causes the primary terrain split. | `84:91D3`, `83:98C9` |
| Weapon slot | +$30 | 1 | Cleared on initialization and tested by the target scan. Some responses increment it to block repeat hits. | `83:982A`, `84:9B5F`, `84:9E8F`, `84:9EFB` |
| Weapon slot | +$33 | 2 | X source for the extra terminal effect. | `84:A534`, `84:9ED3` |
| Weapon slot | +$35 | 2 | Y source for that effect. | `84:A539`, `84:9ED9` |
| Weapon slot | +$37 | 1 | Trail countdown, initially 1 then 4. | `83:9836`, `83:98F7`, `83:98FD` |
| Weapon slot | +$38 | 1 | Fan allocation budget starts at 5 and decreases only after success. | `83:9926`, `83:9956` |
| Weapon slot | +$3C | 1 | Byte displacement into 34 muzzle pairs at $86:BE39. Even offsets $00..$42 are covered by the managed table. | `81:941E`, `81:9496`, `83:983C`, `83:983E`, `83:984A` |
| Player $0BA8 | +$33 | 1 | Selected weapon byte $10. The word load for the energy index also reads +$34. | `81:9A3F`, `81:94CE`, `81:94D4`, `81:951A` |
| Player $0BA8 | +$35 | 1 | Live count at $0BDD. Each fan success increments the same counter the parent eventually decrements. | `81:8135`, `81:93AB`, `81:93E6`, `81:9476`, `83:9952`, `83:98F0` |
| Player $0BA8 | +$59 | 1 | Charge request. Only 4 selects the charged cost and ID offset. | `81:94A5`, `81:94F3`, `81:94F8`, `81:94A2` |
| Player $0BA8 | +$67 | 1 | Count limit 1 for weapon $10. | `81:9A46`, `81:93AD`, `81:943F` |
| WRAM | $1F95 | 2 | Energy for table offset $10 from $1F85. Low 14 bits hold the balance. Writes force the top two bits high. | `81:94D6`, `81:94D9`, `81:94ED`, `81:950F` |
| WRAM | $1F0D | 1 | Pending selector plus one, cleared before the player pass. | `80:D21C`, `81:93B1`, `81:93CC`, `81:945E` |
| WRAM | $1F13 | 1 | Nonzero selects restricted scans for weapons and trails. | `80:D233`, `80:D240` |
| WRAM | $1F31 | 1 | Separate effect count, decremented on timeout or early culling. | `87:8254`, `87:82B1`, `87:82C4` |
| WRAM | $1E4D | 2 | Camera X origin. | `82:80B9` |
| WRAM | $1E50 | 2 | Camera Y origin. | `82:80C8` |
| Trail slot | +$0B | 1 | Zero selects an ordinary trail. | `83:990D`, `87:8257` |
| Trail slot | +$1C | 2 | Initial upward speed $00A0 before acceleration. | `87:8264`, `82:81F7` |
| Trail slot | +$1E | 1 | Unsigned acceleration $10 subtracted before motion. | `87:826C`, `82:81EC` |
| Trail slot | +$1F | 1 | Lifetime 30. Expiration skips movement. | `87:8270`, `87:82AD` |
| Target slot | +$27 | 1 | Low seven bits are health. The ordinary response sets bit 7 on exit. | `84:9B47`, `84:9E69`, `84:9E75`, `84:9E94`, `84:9EA2` |
| Target slot | +$28 | 1 | Target row index. For indices 0 through 19 the $0E column gives $80, 4, 4, 2, 4, 0, 1, 1, 1, 1, 3, 1, 1, 1, 4, 4, 4, $80, 1, $80. The $80 cases select phase 4. | `84:9E1E`, `84:9E23`, `84:9E25`, `84:9E40` |
| WRAM | $1F1E | 2 | Indexed projectile address captured on overlap. | `84:9E12` |
| WRAM | $1F1D | 1 | Weapon ID for the target response, independent of fragment parameter. | `84:9E35`, `84:9E58` |
| Data bank $86 | $BF7A | 10 | Each half is walked backwards. Rightward primaries read $14, $16, $18, $1A, $1C. Leftward primaries read $0C, $0A, $08, $06, $04. The first successfully created fragment always points downward. | `83:9928`, `83:992E`, `83:993E`, `83:9955` |
| Data bank $86 | $EE37 | 128 | Signed 8.8 pairs in 4-byte rows. In creation order signed X magnitudes after scaling are 1444, 1828, 2048, 1828, 1444 subpixels, opposite the parent. Upward velocities are -1444, -912, 0, 912, 1444 for both fans. | `83:9899`, `83:989E`, `83:98A0`, `83:98A5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6C1` | `27 F7` | `80` | `80:F727` | `80:D44D` | Local ID $0E selects the word at $F6A5 + $1C in bank $80. |
| `83:980C` | `16 98` | `83` | `83:9816` | `83:9809` | Offset $00 initializes the primary or a fragment. |
| `83:980E` | `BA 98` | `83` | `83:98BA` | `83:9809` | Offset $02 moves and tests the projectile. |
| `83:9810` | `E3 98` | `83` | `83:98E3` | `83:9809` | Offset $04 processes terminal contact without the extra service. |
| `83:9812` | `DF 98` | `83` | `83:98DF` | `83:9809` | Offset $06 calls the extra service before terminal contact. |
| `83:9814` | `DF 98` | `83` | `83:98DF` | `83:9809` | Offset $08 aliases phase 6 exactly. |
| `80:F77B` | `89 F7` | `80` | `80:F789` | `80:D4A0` | Local trail selector 2 belongs to the $F777 pool. |
| `87:823B` | `41 82` | `87` | `87:8241` | `87:8238` | Offset $00 chooses the trail or debris setup. |
| `87:823D` | `A9 82` | `87` | `87:82A9` | `87:8238` | Offset $02 counts down and animates a trail. |
| `87:823F` | `B8 82` | `87` | `87:82B8` | `87:8238` | Offset $04 moves without running the trail countdown. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Group zero used by the linked trail queues slot words at $0960. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Offset $00 handles response $80 and selects phase 4. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Offset $02 handles response $82 and selects phase 8. |
| `80:F728` | `07 98 83` | encoded | `83:9807` | `80:F727` | The three-byte operand selects bank $83. The bridge returns near after the controller returns long. |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Call the position snapshot and dispatch route. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Negative status can dispatch without saving a position. |
| `80:D428` | `B4 80 82` | encoded | `82:80B4` | `80:D427` | Submit without updating the projectile. |
| `83:9889` | `07 8F 84` | encoded | `84:8F07` | `83:9888` | Initialize selection zero. |
| `83:988D` | `B4 80 82` | encoded | `82:80B4` | `83:988C` | Submit without moving or retiring on a rejected first presentation. |
| `83:98B1` | `07 8F 84` | encoded | `84:8F07` | `83:98B0` | Select index 3. |
| `83:98B7` | `B4 80 82` | encoded | `82:80B4` | `83:98B6` | Submit once at the copied position. |
| `83:98BF` | `3E 82 82` | encoded | `82:823E` | `83:98BE` | Integrate X alone. |
| `83:98C3` | `F7 98` | `83` | `83:98F7` | `83:98C2` | Attempt the timed trail before resolving terrain. |
| `83:98C6` | `BE 91 84` | encoded | `84:91BE` | `83:98C5` | Invoke the contact service. |
| `83:98CE` | `24 99` | `83` | `83:9924` | `83:98CD` | Any nonzero contact byte runs the fan producer. |
| `83:98D3` | `0A 82 82` | encoded | `82:820A` | `83:98D2` | Integrate both components without calling the primary terrain service. |
| `83:98D7` | `B4 80 82` | encoded | `82:80B4` | `83:98D6` | Submit using the updated position. |
| `83:98E0` | `1A A5 84` | encoded | `84:A51A` | `83:98DF` | Phases 6 and 8 enter here before falling into the phase 4 logic. |
| `83:98E8` | `24 99` | `83` | `83:9924` | `83:98E7` | Only the primary reaches this split. |
| `83:98ED` | `A2 88 80` | encoded | `80:88A2` | `83:98EC` | Issue the shared $78 request. The direct terrain branch bypasses this call. |
| `83:98F4` | `A3 83 82` | encoded | `82:83A3` | `83:98F3` | Tail-call shared slot removal. |
| `83:9900` | `ED 82 82` | encoded | `82:82ED` | `83:98FF` | Search the 32-byte pool beginning at $0C98. A returns at byte width and X at word width. |
| `83:9931` | `3E 83 82` | encoded | `82:833E` | `83:9930` | Rescan the weapon pool from its first slot for each attempt. The parent header is still occupied. |
| `84:A520` | `D3 82 82` | encoded | `82:82D3` | `84:A51F` | Allocate from a third pool starting at $1928. |
| `84:91D6` | `AC 92` | `84` | `84:92AC` | `84:91D5` | First contact pass. |
| `84:91D9` | `ED 91` | `84` | `84:91ED` | `84:91D8` | Second contact pass. |
| `80:F78A` | `36 82 87` | encoded | `87:8236` | `80:F789` | Long-call the distinct bank $87 handler. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Choose ID and debit. |
| `81:93D0` | `FA 9F` | `81` | `81:9FFA` | `81:93CF` | Resolve the initial command. |
| `81:93DD` | `CD 88 80` | encoded | `80:88CD` | `81:93DC` | Activate a primary with a pose-dependent muzzle offset. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | The extra-slot helper immediately returns for special weapons. |
| `81:9411` | `07 8F 84` | encoded | `84:8F07` | `81:9410` | Initialize the player selection while preserving the slot address. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Use the same selection and energy logic. |
| `81:9462` | `FA 9F` | `81` | `81:9FFA` | `81:9461` | Resolve the initial command. |
| `81:946F` | `CD 88 80` | encoded | `80:88CD` | `81:946E` | Activate through the other caller using the base pose. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Check the optional companion route. |
| `81:949D` | `07 8F 84` | encoded | `84:8F07` | `81:949C` | Activate through the other caller using the base pose. |
| `81:9D4A` | `3E 83 82` | encoded | `82:833E` | `81:9D49` | Only the weapon-zero ID 2 case requests this slot. |
| `81:A026` | `CD 88 80` | encoded | `80:88CD` | `81:A025` | Dispatch the request, $01 or $02 here. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Request a free weapon slot. The allocator returns byte A and word indexes. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Use the same weapon allocator. |
| `80:D45D` | `96 D4` | `80` | `80:D496` | `80:D45C` | Run every nonempty record in the normal pass. |
| `87:8251` | `07 8F 84` | encoded | `84:8F07` | `87:8250` | Initialize the ordinary trail. |
| `87:8273` | `B4 80 82` | encoded | `82:80B4` | `87:8272` | Submit without a motion or countdown step. |
| `87:827B` | `86 90 84` | encoded | `84:9086` | `87:827A` | Generate a horizontal speed index. |
| `87:8293` | `86 90 84` | encoded | `84:9086` | `87:8292` | Generate a vertical speed index. |
| `87:82A6` | `B4 80 82` | encoded | `82:80B4` | `87:82A5` | Submit the new effect. |
| `87:82AA` | `EA 8E 84` | encoded | `84:8EEA` | `87:82A9` | Advance the current selection. |
| `87:82B5` | `98 83 82` | encoded | `82:8398` | `87:82B4` | Release the trail. |
| `87:82B9` | `E8 81 82` | encoded | `82:81E8` | `87:82B8` | Integrate the record with acceleration. |
| `87:82BD` | `B4 80 82` | encoded | `82:80B4` | `87:82BC` | Test the new position. |
| `87:82C8` | `98 83 82` | encoded | `82:8398` | `87:82C7` | Release the record. |
| `80:D225` | `C1 D2` | `80` | `80:D2C1` | `80:D224` | Clear pending launch before the player pass. |
| `80:D22A` | `B3 D2` | `80` | `80:D2B3` | `80:D229` | Rejoin at the player call. |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | The player can reserve a weapon before the ascending scan. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Nonzero mode selects restricted updates. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | On the normal path a newly created primary can initialize before the scan finishes. |
| `80:D246` | `6D D4` | `80` | `80:D46D` | `80:D245` | Restricted trail pass. |
| `80:D24B` | `50 D4` | `80` | `80:D450` | `80:D24A` | The trail can initialize in the same scheduler pass as the request. |
| `80:D47C` | `96 D4` | `80` | `80:D496` | `80:D47B` | Negative status still dispatches. |
| `80:D485` | `B4 80 82` | encoded | `82:80B4` | `80:D484` | Resubmit only. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Test the target and weapon descriptors for overlap. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Jump to the shared handler with X at the projectile record. |
| `84:9E66` | `A2 88 80` | encoded | `80:88A2` | `84:9E65` | Write phase 8 when the target survives an ordinary response. |
| `84:9E7A` | `A2 88 80` | encoded | `80:88A2` | `84:9E79` | Write phase 8 when the target survives an ordinary response. |
| `84:9ECA` | `44 A5 84` | encoded | `84:A544` | `84:9EC9` | Compute contact coordinates before returning to the target. |
| `84:9F07` | `A2 88 80` | encoded | `80:88A2` | `84:9F06` | Submit its separate $10 request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F727

Enter the $0E controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F727   8   8   JSL $839807       ; The three-byte operand selects bank $83. The bridge returns near after the controller returns long.
80:F72B   8   8   RTS
```

### 83:9807

Dispatch by the object phase.

```asm
; Source    M   X   Instruction       Interpretation
83:9807   8   8   LDX $01           ; Read an even phase byte.
83:9809   8   8   JMP ($980C,X)     ; Choose one of five program-bank words. No local bounds check.
```

### 80:D3F3

Run the normal weapon slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228
80:D3F8  16   8   TCD               ; Place D at the current record, starting at $1228.
80:D3F9  16   8   SEP #$30
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip zero status.
80:D3FF   8   8   JSR $D439         ; Call the position snapshot and dispatch route.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Each record occupies $40 bytes.
80:D408  16   8   CMP #$1428
80:D40B  16   8   BCC $80:D3F8      ; Eight slots end just before $1428. A child in a later slot can run during this pass.
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Filter the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; Skip vacant slots.
80:D41C   8   8   BPL $80:D423      ; Positive status branches to presentation only.
80:D41E   8   8   JSR $D443         ; Negative status can dispatch without saving a position.
80:D421   8   8   BRA $80:D42B
```

### 80:D423

Resubmit eligible slots and continue.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Test bit 7 of the previous submission byte.
80:D427   8   8   JSL $8280B4       ; Submit without updating the projectile.
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415      ; Same ascending eight-slot order as normal.
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Save the position on normal dispatch only.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Save integer X.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Save integer Y before movement or contact processing.
```

### 80:D443

Dispatch by the pool-local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D443   8   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear bit 7 of the presentation byte.
80:D449   8   8   LDA $0A           ; The ID comes from the current slot, not a stage row.
80:D44B   8   8   ASL A             ; Double the byte to select a two-byte pointer.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; The original JSR return remains on the stack until the selected bridge ends with RTS.
```

### 83:9816

Initialize the primary projectile from player coordinates.

```asm
; Source    M   X   Instruction       Interpretation
83:9816   8   8   LDA #$02
83:9818   8   8   STA $01           ; Select phase 2 for later calls.
83:981A   8   8   LDA #$02
83:981C   8   8   STA $18
83:981E   8   8   LDX $1F7A         ; Load the global selector in X. Both routes replace X before their table reads.
83:9821   8   8   LDA $0BB9
83:9824   8   8   AND #$70
83:9826   8   8   ORA #$06
83:9828   8   8   STA $11           ; Keep player bits $70, then set $06. Bit 6 controls horizontal orientation.
83:982A   8   8   STZ $30
83:982C   8   8   LDA #$FF
83:982E   8   8   STA $10
83:9830   8   8   LDA #$44
83:9832   8   8   STA $16
83:9834   8   8   LDA #$01
83:9836   8   8   STA $37           ; A countdown of 1 issues the first trail attempt on the first moving update.
83:9838   8   8   LDA $0B
83:983A   8   8   BNE $83:9890      ; Any nonzero parameter takes the fragment branch.
83:983C   8   8   LDX $3C
83:983E   8   8   LDA $BE39,X       ; Use the stored byte offset for a zero-extended horizontal displacement.
83:9841   8   8   STA $0000
83:9844   8   8   STZ $0001
83:9847   8   8   STZ $0003
83:984A   8   8   LDA $BE3A,X       ; Read the next byte as signed Y.
83:984D   8   8   STA $0002
83:9850   8   8   BPL $83:9855
83:9852   8   8   DEC $0003         ; Extend a negative Y displacement to 16 bits.
83:9855   8   8   REP #$20
83:9857  16   8   LDA $0000
83:985A  16   8   BIT $10
83:985C  16   8   BVS $83:9862      ; BIT tests bit 14 of the word at +$10, hence bit 6 at +$11. Clear reflects the X displacement.
83:985E  16   8   EOR #$FFFF
83:9861  16   8   INC A
83:9862  16   8   CLC
83:9863  16   8   ADC $0BAD
83:9866  16   8   STA $05           ; Place integer X relative to player X.
83:9868  16   8   LDA $0BB0
83:986B  16   8   CLC
83:986C  16   8   ADC $0002
83:986F  16   8   STA $08           ; Place integer Y relative to player Y.
83:9871  16   8   LDA #$0800
83:9874  16   8   BIT $10
83:9876  16   8   BVS $83:987B
83:9878  16   8   LDA #$F800
83:987B  16   8   STA $1A           ; Use $0800 when bit 6 is set, $F800 otherwise. These are +8 and -8 pixels per update.
83:987D  16   8   STZ $1C           ; Clear Y velocity.
83:987F  16   8   LDA #$BF6C
83:9882  16   8   STA $20           ; Install descriptor word $BF6C.
83:9884  16   8   SEP #$20
83:9886   8   8   LDA #$00
83:9888   8   8   JSL $848F07       ; Initialize selection zero.
83:988C   8   8   JML $8280B4       ; Submit without moving or retiring on a rejected first presentation.
```

### 83:9890

Initialize a fragment at the coordinates copied by the producer.

```asm
; Source    M   X   Instruction       Interpretation
83:9890   8   8   SEP #$30
83:9892   8   8   LDX $0B           ; Reload X, but A still contains the nonzero parameter.
83:9894   8   8   ASL A
83:9895   8   8   ASL A
83:9896   8   8   TAX               ; Four times that byte selects a pair of words.
83:9897   8   8   REP #$20
83:9899  16   8   LDA $EE37,X
83:989C  16   8   ASL A
83:989D  16   8   ASL A
83:989E  16   8   STA $1A           ; Scale the horizontal word by four, retaining the low 16 bits.
83:98A0  16   8   LDA $EE39,X
83:98A3  16   8   ASL A
83:98A4  16   8   ASL A
83:98A5  16   8   STA $1C           ; Apply the same scale to the upward velocity.
83:98A7  16   8   LDA #$BF76
83:98AA  16   8   STA $20           ; Use descriptor $BF76.
83:98AC  16   8   SEP #$20
83:98AE   8   8   LDA #$03
83:98B0   8   8   JSL $848F07       ; Select index 3.
83:98B4   8   8   INC $02           ; Increment the secondary byte so later movement bypasses the primary terrain and trail work.
83:98B6   8   8   JML $8280B4       ; Submit once at the copied position.
```

### 83:98BA

Advance the primary, then check terrain.

```asm
; Source    M   X   Instruction       Interpretation
83:98BA   8   8   LDA $02
83:98BC   8   8   BNE $83:98D2      ; The secondary byte selects the movement path. Terminal handling uses the parameter.
83:98BE   8   8   JSL $82823E       ; Integrate X alone.
83:98C2   8   8   JSR $98F7         ; Attempt the timed trail before resolving terrain.
83:98C5   8   8   JSL $8491BE       ; Invoke the contact service.
83:98C9   8   8   LDA $2B
83:98CB   8   8   BEQ $83:98D6      ; Zero continues to the shared viewport check.
83:98CD   8   8   JSR $9924         ; Any nonzero contact byte runs the fan producer.
83:98D0   8   8   BRA $83:98F0      ; Skip the terminal command and proceed directly to retirement.
```

### 83:98D2

Move fragments and test either kind of projectile for viewport exit.

```asm
; Source    M   X   Instruction       Interpretation
83:98D2   8   8   JSL $82820A       ; Integrate both components without calling the primary terrain service.
83:98D6   8   8   JSL $8280B4       ; Submit using the updated position.
83:98DA   8   8   LDA $0E
83:98DC   8   8   BEQ $83:98F0      ; Outside the viewport, retire without spawning fragments.
83:98DE   8   8   RTL
```

### 83:98DF

Handle the three terminal phases and shared retirement.

```asm
; Source    M   X   Instruction       Interpretation
83:98DF   8   8   JSL $84A51A       ; Phases 6 and 8 enter here before falling into the phase 4 logic.
83:98E3   8   8   LDA $0B
83:98E5   8   8   BNE $83:98F0      ; Fragments skip both the fan and the following command.
83:98E7   8   8   JSR $9924         ; Only the primary reaches this split.
83:98EA   8   8   LDA #$78
83:98EC   8   8   JSL $8088A2       ; Issue the shared $78 request. The direct terrain branch bypasses this call.
83:98F0   8   8   DEC $0BDD         ; Every retirement path decrements the global projectile count once.
83:98F3   8   8   JML $8283A3       ; Tail-call shared slot removal.
```

### 83:98F7

Request a periodic trail object.

```asm
; Source    M   X   Instruction       Interpretation
83:98F7   8   8   DEC $37
83:98F9   8   8   BNE $83:9923      ; A nonzero decremented value returns immediately.
83:98FB   8   8   LDA #$04
83:98FD   8   8   STA $37           ; Reload 4 before allocating. Attempts occur on moving updates 1, 5, 9 and so on even if earlier attempts failed.
83:98FF   8   8   JSL $8282ED       ; Search the 32-byte pool beginning at $0C98. A returns at byte width and X at word width.
```

### 83:9903

Initialize a trail record on success.

```asm
; Source    M   X   Instruction       Interpretation
83:9903   8  16   BNE $83:9921      ; If full, skip creation without undoing the new timer.
83:9905   8  16   INC $0000,X
83:9908   8  16   LDA #$02
83:990A   8  16   STA $000A,X       ; ID 2 belongs to a different pool.
83:990D   8  16   STZ $000B,X       ; Use the ordinary parameter zero.
83:9910   8  16   LDA $11
83:9912   8  16   STA $0011,X       ; Copy the projectile flags.
83:9915   8  16   REP #$20
83:9917  16  16   LDA $05
83:9919  16  16   STA $0005,X       ; Copy integer X after horizontal motion.
83:991C  16  16   LDA $08
83:991E  16  16   STA $0008,X       ; Copy integer Y before the terrain call.
```

### 83:9921

Normalize the trail return widths.

```asm
; Source    M   X   Instruction       Interpretation
83:9921  16  16   SEP #$30          ; Both allocator outcomes restore byte indexes here. The success path had also widened A.
```

### 83:9923

Return from the trail helper.

```asm
; Source    M   X   Instruction       Interpretation
83:9923   8   8   RTS               ; The nonexpired countdown also resumes the primary here.
```

### 83:9924

Choose the five-entry fan by the sign of velocity.

```asm
; Source    M   X   Instruction       Interpretation
83:9924   8   8   LDA #$05
83:9926   8   8   STA $38           ; Allow up to five successful fragments.
83:9928   8   8   LDY #$04
83:992A   8   8   LDA $1B
83:992C   8   8   BPL $83:9930      ; Nonnegative horizontal velocity starts at Y = 4.
83:992E   8   8   LDY #$09          ; Negative velocity starts at Y = 9.
83:9930   8   8   JSL $82833E       ; Rescan the weapon pool from its first slot for each attempt. The parent header is still occupied.
```

### 83:9934

Commit each fragment as soon as a slot is found.

```asm
; Source    M   X   Instruction       Interpretation
83:9934   8  16   BNE $83:995A      ; Allocation failure stops the entire fan. No rollback or retry of the missing pieces.
83:9936   8  16   INC $0000,X
83:9939   8  16   LDA #$0E
83:993B   8  16   STA $000A,X       ; Use ID $0E again.
83:993E   8  16   LDA $BF7A,Y       ; Index the ten-byte parameter list with descending Y. The allocator preserves Y and returns with 16-bit indexes.
83:9941   8  16   STA $000B,X       ; Copy a nonzero direction code, selecting the fragment initializer.
83:9944   8  16   REP #$30
83:9946  16  16   LDA $05
83:9948  16  16   STA $0005,X       ; Copy integer X only.
83:994B  16  16   LDA $08
83:994D  16  16   STA $0008,X       ; Copy integer Y only.
83:9950  16  16   SEP #$20
83:9952   8  16   INC $0BDD         ; Increment the live count per successful piece before the common parent decrement.
83:9955   8  16   DEY               ; Move one byte toward the beginning of this half of the list.
83:9956   8  16   DEC $38
83:9958   8  16   BNE $83:9930      ; Retry with A at byte width and indexes at word width until all five have been placed.
```

### 83:995A

Return from fan creation.

```asm
; Source    M   X   Instruction       Interpretation
83:995A   8  16   SEP #$30          ; Restore byte A and indexes on failure or completion.
83:995C   8   8   RTS
```

### 82:833E

Find the first vacant weapon record.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; Start at $1228.
82:8343  16  16   LDA $0000,X
82:8346  16  16   BEQ $82:833B      ; Status and phase must both be zero.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Stride is $40.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; Stop before $1428.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Return nonzero with byte A and word indexes on exhaustion.
82:8357   8  16   RTL
```

### 82:82ED

Find a separate slot for the trail.

```asm
; Source    M   X   Instruction       Interpretation
82:82ED   8   8   REP #$30
82:82EF  16  16   LDX #$0C98        ; Start at $0C98.
82:82F2  16  16   LDA $0000,X
82:82F5  16  16   BEQ $82:833B      ; Use the same zero-header test.
82:82F7  16  16   TXA
82:82F8  16  16   CLC
82:82F9  16  16   ADC #$0020        ; Stride is $20.
82:82FC  16  16   TAX
82:82FD  16  16   CPX #$0E18        ; The last of 12 records begins at $0DF8.
82:8300  16  16   BCC $82:82F2
82:8302  16  16   SEP #$20
82:8304   8  16   LDA #$01          ; Failure returns 1.
82:8306   8  16   RTL
```

### 82:833B

Report success for either pool.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. Leave X as the 16-bit free-slot address and preserve the current Y value.
82:833D   8  16   RTL
```

### 82:83A3

Clear the retiring weapon record.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear status and phase.
82:83A7  16   8   STZ $02           ; Clear the secondary byte and its neighbor.
82:83A9  16   8   STZ $0E           ; Clear the presentation and animation status.
82:83AB  16   8   STZ $2C           ; Clear the word at +$2C. Fractional positions are left intact by this helper.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 84:A51A

Request the extra effect on phases 6 and 8.

```asm
; Source    M   X   Instruction       Interpretation
84:A51A   8   8   PHP
84:A51B   8   8   SEP #$20
84:A51D   8   8   REP #$10
84:A51F   8  16   JSL $8282D3       ; Allocate from a third pool starting at $1928.
84:A523   8  16   BNE $84:A542      ; Skip all stores on exhaustion. Terminal handling still continues.
84:A525   8  16   INC $0000,X
84:A528   8  16   LDA #$09
84:A52A   8  16   STA $000A,X       ; Issue small-effect ID 9.
84:A52D   8  16   LDA #$01
84:A52F   8  16   STA $000B,X       ; Parameter 1.
84:A532   8  16   REP #$20
84:A534  16  16   LDA $33
84:A536  16  16   STA $0005,X       ; Use the contact X word instead of integer projectile X.
84:A539  16  16   LDA $35
84:A53B  16  16   STA $0008,X       ; Copy the corresponding Y.
84:A53E  16  16   TDC
84:A53F  16  16   STA $001A,X       ; Write the projectile direct-page address to effect +$1A before retiring the source.
84:A542  16  16   PLP               ; Restore caller widths.
```

### 84:A543

Resume terminal handling.

```asm
; Source    M   X   Instruction       Interpretation
84:A543   8   8   RTL               ; Return to the shared parameter check.
```

### 84:91BE

Check the terrain service inputs.

```asm
; Source    M   X   Instruction       Interpretation
84:91BE   8   8   PHP
84:91BF   8   8   PHD
84:91C0   8   8   REP #$30
84:91C2  16  16   LDA $20           ; Use the descriptor pointer at +$20.
84:91C4  16  16   BEQ $84:91DB      ; A null word bypasses the calculation.
84:91C6  16  16   TDC
84:91C7  16  16   TAX
84:91C8  16  16   LDA #$0000
84:91CB  16  16   TCD               ; Retain the original record in X and set D to zero.
84:91CC  16  16   STZ $14
84:91CE  16  16   LDA $2B,X
84:91D0  16  16   AND #$FF00
84:91D3  16  16   STA $2B,X         ; Clear only the low contact byte.
84:91D5  16  16   JSR $92AC         ; First contact pass.
84:91D8  16  16   JSR $91ED         ; Second contact pass.
84:91DB  16  16   PLD
84:91DC  16  16   PLP               ; Restore the original status and widths.
```

### 84:91DD

Return from terrain processing.

```asm
; Source    M   X   Instruction       Interpretation
84:91DD   8   8   RTL               ; The primary tests +$2B after return.
```

### 82:823E

Integrate horizontal motion with the fraction at +$04.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21          ; Clear carry before the low-word add.
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A
82:8245  16   8   STA $04           ; Write the fraction and low X byte.
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B
82:824B   8   8   BMI $82:8255      ; Use the sign of the velocity high byte.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00          ; Add carry to the upper coordinate byte.
82:8251   8   8   STA $06
82:8253   8   8   PLP               ; Restore status.
```

### 82:8254

Return after nonnegative X speed.

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; Resume the trail step.
```

### 82:8255

Handle negative horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Include the sign extension and carry from the lower word.
82:8259   8   8   STA $06
82:825B   8   8   PLP
```

### 82:825C

Return after negative X speed.

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; Resume the trail step.
```

### 82:820A

Apply signed 8.8 fragment velocities to two 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP
82:820B   8   8   REP #$21          ; Clear carry and widen A for X.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Accumulate fraction and low X.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Use zero or -1 as sign extension.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Complete the high X byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Positive table Y velocity moves upward because this is subtraction.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Extend negative Y velocity with $FF.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Complete the high Y byte with the propagated borrow.
82:823C   8   8   PLP               ; Restore the original widths.
```

### 82:823D

Resume the fragment.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The next instruction tests presentation.
```

### 82:80B4

Determine whether a projectile is outside the presentation area.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject if unsigned 16-bit X minus camera X plus 32 is at least 320.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Require unsigned Y minus camera Y plus 16 below 256. This gives relative integer bounds [-32,288) and [-16,240).
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Rejected positions clear +$0E. Phase 2 tests this byte but phase 0 ignores it.
82:80D8   8   8   RTL
```

### 82:80D9

Mark a projectile inside the window before queuing.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Store $81 before any queue capacity test.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7      ; Negative group bytes select the fallback at displacement $0A.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Use the group byte as a word displacement.
```

### 82:82D3

Trace the extra-effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at $1928, distinct from the trail pool.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero header shares the usual success return.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Stride $20 through $1CE8.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Failure leaves Z clear.
82:82EC   8  16   RTL
```

### 80:D496

Verify the independent trail dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D496   8   8   SEP #$20
80:D498   8   8   LDA #$80
80:D49A   8   8   TRB $0E           ; Clear presentation bit 7.
80:D49C   8   8   LDA $0A           ; Use ID 2 from the trail record.
80:D49E   8   8   ASL A
80:D49F   8   8   TAX
80:D4A0   8   8   JMP ($F777,X)     ; Read the bank $80 word at displacement 4.
```

### 80:F789

Call the trail controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F789   8   8   JSL $878236       ; Long-call the distinct bank $87 handler.
80:F78D   8   8   RTS
```

### 81:94A5

Check the player request before writing a header.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4      ; Requests 0 and 1 bypass the +$7D gate.
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4      ; Other requests are rejected when +$7D is nonzero.
81:94B1   8  16   LDA #$00          ; Return zero with Z set.
81:94B3   8  16   RTS
```

### 81:94B4

Select the projectile and debit energy before activation.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Preserve the vacant slot address in word Y.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X
81:94BC   8  16   STA $000A,Y       ; Store a provisional selector. Special weapons override it later.
81:94BF   8  16   BNE $81:94CE
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; Weapon zero returns the provisional value.
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33           ; This is a word load from +$33, including +$34. The Shotgun Ice table examples assume $0010.
81:94D6  16  16   LDA $1F85,X
81:94D9  16  16   BIT #$3F00        ; BIT #$3F00 tests only the six integral energy bits. A positive fraction below $0100 does not pass this instruction.
81:94DC  16  16   BEQ $81:9533      ; A zero intersection branches to SEP and RTS. Z remains set for the caller even with a fractional value in A.
81:94DE  16  16   AND #$3FFF
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X       ; Index by weapon byte. $86:BAA2 is $0100 at offset $10.
81:94E5  16  16   BPL $81:94EA
81:94E7  16  16   LDA #$0000        ; Clamp a negative result to zero.
81:94EA  16  16   ORA #$C000
81:94ED  16  16   STA $1F85,X       ; Store the balance with the two upper flags set.
81:94F0  16  16   STZ $0004         ; Clear the charged-ID addition.
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF
81:94F8  16  16   CMP #$0004
81:94FB  16  16   BNE $81:9518      ; Only request 4 enters the extra debit.
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X       ; $86:BAB4 supplies the extra $0080, with no second admission test.
81:9507  16  16   BPL $81:950C
81:9509  16  16   LDA #$0000
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X       ; Store the saturated charged balance.
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004         ; The charged ID addition is 9.
81:9518  16  16   SEP #$20
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X
81:9524   8  16   LSR A             ; Halve the weapon byte.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06
81:9528   8  16   CLC
81:9529   8  16   ADC $0004
81:952C   8  16   STA $000A,Y       ; For byte $10 write $08 + $06 = $0E, or $17 when charged.
81:952F   8  16   LDA $000A,Y
81:9532   8  16   TYX               ; Return the slot in X. TYX also sets the branch flags, with a valid slot address always nonzero.
81:9533   8  16   SEP #$20          ; Restore byte A without changing Z.
81:9535   8  16   RTS
```

### 81:93C4

Activate a primary with a pose-dependent muzzle offset.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; An exhausted weapon pool skips all energy handling.
81:93C6   8  16   JSR $94A5         ; Choose ID and debit.
81:93C9   8  16   BEQ $81:9426      ; Reject when the selector returns Z set.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Save ID + 1, here $0F.
81:93CF   8  16   JSR $9FFA         ; Resolve the initial command.
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; A nonzero player +$3D bypasses activation after selection.
81:93E6   8  16   INC $35           ; Count this primary in player +$35.
81:93E8   8  16   INC $0000,X       ; Activate the allocated header.
81:93EB   8  16   STZ $000B,X       ; A zero parameter distinguishes the primary.
81:93EE   8  16   JSR $9D3D         ; The extra-slot helper immediately returns for special weapons.
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y       ; Use the saved selector plus one as the pose gate index.
81:93FA   8  16   BEQ $81:9426
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50
81:9400   8  16   STZ $6F
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001
81:9407   8  16   PHX
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000
81:9410   8  16   JSL $848F07       ; Initialize the player selection while preserving the slot address.
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Save twice the sum of the current low nibble and base pose at weapon +$3C.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13
81:9426   8  16   SEP #$10          ; Restore byte indexes.
```

### 81:9456

Activate through the other caller using the base pose.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; An exhausted pool skips selection.
81:9458   8  16   JSR $94A5         ; Use the same selection and energy logic.
81:945B   8  16   BEQ $81:94A0
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Store ID + 1.
81:9461   8  16   JSR $9FFA         ; Resolve the initial command.
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; Skip activation when player +$3D is nonzero.
81:9476   8  16   INC $35           ; Increment the live count.
81:9478   8  16   INC $0000,X       ; Activate the header.
81:947B   8  16   STZ $000B,X       ; Set the primary parameter to zero.
81:947E   8  16   JSR $9D3D         ; Check the optional companion route.
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y
81:948A   8  16   BEQ $81:94A0
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; Write twice the base pose without adding the current nibble.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07
81:94A0   8  16   SEP #$10
81:94A2   8   8   STZ $59           ; Clear the request on exit.
81:94A4   8   8   RTS
```

### 81:9D3D

Check for a companion projectile.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58      ; Special weapon byte $10 skips the extra allocation entirely.
81:9D41   8  16   LDA $000A,X
81:9D44   8  16   CMP #$02
81:9D46   8  16   BNE $81:9D58
81:9D48   8  16   PHX
81:9D49   8  16   JSL $82833E       ; Only the weapon-zero ID 2 case requests this slot.
81:9D4D   8  16   BNE $81:9D57
81:9D4F   8  16   INC $0000,X
81:9D52   8  16   LDA #$1D
81:9D54   8  16   STA $000A,X
81:9D57   8  16   PLX
81:9D58   8  16   RTS
```

### 81:9FFA

Preserve the weapon slot during command selection.

```asm
; Source    M   X   Instruction       Interpretation
81:9FFA   8  16   PHX
81:9FFB   8  16   SEP #$10
81:9FFD   8   8   LDA $33
81:9FFF   8   8   BNE $81:A013      ; Any special weapon jumps to the indexed request.
81:A001   8   8   LDA $59
81:A003   8   8   CMP #$02
81:A005   8   8   BEQ $81:A00F
81:A007   8   8   CMP #$08
81:A009   8   8   BNE $81:A013
81:A00B   8   8   LDA #$02
81:A00D   8   8   BRA $81:A025      ; The zero-weapon branch joins the same command service.
```

### 81:A00F

Complete the alternate zero-weapon argument.

```asm
; Source    M   X   Instruction       Interpretation
81:A00F   8   8   LDA #$04
81:A011   8   8   BRA $81:A025      ; This path is bypassed for Shotgun Ice.
```

### 81:A013

Select the initial command by weapon and charge.

```asm
; Source    M   X   Instruction       Interpretation
81:A013   8   8   LDA #$00
81:A015   8   8   LDX $59
81:A017   8   8   CPX #$04
81:A019   8   8   BNE $81:A01C      ; Add one only for request 4.
81:A01B   8   8   INC A
81:A01C   8   8   CLC
81:A01D   8   8   ADC $33
81:A01F   8   8   TAX
81:A020   8   8   LDA $BB0E,X       ; Weapon $10 selects $86:BB1E, or $86:BB1F when charged.
81:A023   8   8   BMI $81:A029      ; A negative entry suppresses the request.
81:A025   8   8   JSL $8088CD       ; Dispatch the request, $01 or $02 here.
81:A029   8   8   REP #$10          ; Widen indexes to recover the saved slot.
```

### 81:93A8

Apply the pose-sensitive launch gates.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; Preserve the base pose in absolute scratch.
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Require active count below the selected weapon limit.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; Require a zero pending selector.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; Weapon $10 bypasses the weapon $08 check.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; Request a free weapon slot. The allocator returns byte A and word indexes.
```

### 81:9428

Finish the first request.

```asm
; Source    M   X   Instruction       Interpretation
81:9428   8   8   STZ $59           ; Clear the player request even on rejection.
81:942A   8   8   RTS
```

### 81:942B

Apply the alternate launch gates.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; Store the base pose.
81:942E   8   8   LDA $809E75
81:9432   8   8   CMP $81853A
81:9436   8   8   BEQ $81:943D
81:9438   8   8   LDA #$80
81:943A   8   8   TSB $1F9E
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67           ; Compare live count to the same weapon limit.
81:9441   8   8   BCS $81:94A0
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; Do not launch twice while a selector is pending.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452      ; Weapon $10 takes this branch.
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0
81:9452   8   8   JSL $82833E       ; Use the same weapon allocator.
```

### 81:A02B

Recover the free slot.

```asm
; Source    M   X   Instruction       Interpretation
81:A02B   8  16   PLX               ; Restore word X before returning to the caller.
81:A02C   8  16   RTS
```

### 80:D450

Visit the trail pool in order.

```asm
; Source    M   X   Instruction       Interpretation
80:D450   8   8   REP #$20
80:D452  16   8   LDA #$0C98
80:D455  16   8   TCD               ; Start at $0C98.
80:D456  16   8   SEP #$30
80:D458   8   8   LDA $00
80:D45A   8   8   BEQ $80:D45F
80:D45C   8   8   JSR $D496         ; Run every nonempty record in the normal pass.
80:D45F   8   8   REP #$21
80:D461  16   8   TDC
80:D462  16   8   ADC #$0020
80:D465  16   8   CMP #$0E18
80:D468  16   8   BCC $80:D455      ; Advance in $20-byte steps through $0DF8.
80:D46A  16   8   SEP #$30
80:D46C   8   8   RTS
```

### 87:8236

Dispatch the linked trail by its own phase.

```asm
; Source    M   X   Instruction       Interpretation
87:8236   8   8   LDX $01
87:8238   8   8   JMP ($823B,X)     ; The same ID also supports another parameter branch.
```

### 87:8241

Initialize the ordinary trail.

```asm
; Source    M   X   Instruction       Interpretation
87:8241   8   8   STZ $12           ; Choose presentation group zero.
87:8243   8   8   LDA #$02
87:8245   8   8   STA $18
87:8247   8   8   LDA #$44
87:8249   8   8   STA $16
87:824B   8   8   LDX $0B
87:824D   8   8   LDA $BDD7,X       ; Index the effect selection by the parameter.
87:8250   8   8   JSL $848F07
87:8254   8   8   INC $1F31         ; Add one to the separate effect counter.
87:8257   8   8   LDA $0B
87:8259   8   8   BNE $87:8276      ; A zero parameter from $83:990D continues here.
87:825B   8   8   LDA #$02
87:825D   8   8   STA $01
87:825F   8   8   REP #$20
87:8261  16   8   LDA #$00A0
87:8264  16   8   STA $1C           ; Use upward velocity $00A0 and no horizontal velocity.
87:8266  16   8   STZ $1A
87:8268  16   8   SEP #$20
87:826A   8   8   LDA #$10
87:826C   8   8   STA $1E           ; Set acceleration $10.
87:826E   8   8   LDA #$1E
87:8270   8   8   STA $1F           ; Set a 30-update lifetime.
87:8272   8   8   JML $8280B4       ; Submit without a motion or countdown step.
```

### 87:8276

Distinguish the nonzero parameter branch.

```asm
; Source    M   X   Instruction       Interpretation
87:8276   8   8   LDA #$04
87:8278   8   8   STA $01           ; Skip the timed trail path by entering phase 4.
87:827A   8   8   JSL $849086       ; Generate a horizontal speed index.
87:827E   8   8   AND #$0E
87:8280   8   8   TAX
87:8281   8   8   LDA $11
87:8283   8   8   ASL A
87:8284   8   8   ASL A
87:8285   8   8   REP #$20
87:8287  16   8   LDA $BDDA,X
87:828A  16   8   BCS $87:8290      ; Select the sign using the carried direction bit.
87:828C  16   8   EOR #$FFFF
87:828F  16   8   INC A
87:8290  16   8   STA $1A
87:8292  16   8   JSL $849086       ; Generate a vertical speed index.
87:8296  16   8   AND #$000E
87:8299  16   8   TAX
87:829A  16   8   LDA $BDEA,X
87:829D  16   8   STA $1C
87:829F  16   8   SEP #$20
87:82A1   8   8   LDA #$30
87:82A3   8   8   STA $1E           ; Acceleration is $30 in this branch only.
87:82A5   8   8   JML $8280B4       ; Submit the new effect.
```

### 87:82A9

Test lifetime before each possible trail movement.

```asm
; Source    M   X   Instruction       Interpretation
87:82A9   8   8   JSL $848EEA       ; Advance the current selection.
87:82AD   8   8   DEC $1F
87:82AF   8   8   BNE $87:82B8      ; Only the first 29 of 30 steps can reach motion.
87:82B1   8   8   DEC $1F31         ; Remove one effect from the independent count.
87:82B4   8   8   JML $828398       ; Release the trail.
```

### 87:82B8

Move and cull an effect.

```asm
; Source    M   X   Instruction       Interpretation
87:82B8   8   8   JSL $8281E8       ; Integrate the record with acceleration.
87:82BC   8   8   JSL $8280B4       ; Test the new position.
87:82C0   8   8   LDA $0E
87:82C2   8   8   BNE $87:82CB      ; An accepted position keeps the effect.
87:82C4   8   8   DEC $1F31         ; Earlier viewport exit also decrements the effect counter.
87:82C7   8   8   JML $828398       ; Release the record.
```

### 87:82CB

Keep the active effect.

```asm
; Source    M   X   Instruction       Interpretation
87:82CB   8   8   RTL               ; Return through its own bridge.
```

### 82:8398

Retire an effect without altering the projectile count.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear status and phase.
82:839C  16   8   STZ $02           ; Clear secondary phase and its neighbor.
82:839E  16   8   STZ $0E           ; Clear presentation and animation status.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 80:801B

Check the ordinary data-bank setup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Set DB to $86 at startup. Table matches below use this bank, while indexed jump tables use the program bank.
```

### 80:D21A

Clear pending launch before the player pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D21A  16   8   SEP #$20
80:D21C   8   8   STZ $1F0D         ; A previous launch no longer blocks this pass.
80:D21F   8   8   LDX $1F15
80:D222   8   8   BEQ $80:D229      ; Choose the preceding update route independently of the weapon pass.
80:D224   8   8   JSR $D2C1
80:D227   8   8   BRA $80:D22C
```

### 80:D229

Complete the alternate preceding update.

```asm
; Source    M   X   Instruction       Interpretation
80:D229   8   8   JSR $D2B3         ; Rejoin at the player call.
```

### 80:D22C

Run the player before the weapons.

```asm
; Source    M   X   Instruction       Interpretation
80:D22C   8   8   JSL $81812E       ; The player can reserve a weapon before the ascending scan.
80:D230   8   8   STZ $0BD4
80:D233   8   8   LDX $1F13
80:D236   8   8   BEQ $80:D23D      ; A zero mode selects normal updates.
80:D238   8   8   JSR $D410         ; Nonzero mode selects restricted updates.
80:D23B   8   8   BRA $80:D240
```

### 80:D23D

Run weapons and then test the effect mode.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; On the normal path a newly created primary can initialize before the scan finishes.
80:D240   8   8   LDX $1F13         ; Read the mode again before visiting effects.
80:D243   8   8   BEQ $80:D24A
80:D245   8   8   JSR $D46D         ; Restricted trail pass.
80:D248   8   8   BRA $80:D24D
```

### 80:D24A

Run normal trail updates after weapons.

```asm
; Source    M   X   Instruction       Interpretation
80:D24A   8   8   JSR $D450         ; The trail can initialize in the same scheduler pass as the request.
```

### 81:812E

Identify the player direct page.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP
81:812F   8   8   PHD
81:8130   8   8   SEP #$30
81:8132   8   8   PEA $0BA8         ; Push $0BA8 as a fixed word.
81:8135   8   8   PLD               ; Set D to $0BA8. Player +$35 and absolute $0BDD therefore address the same byte.
```

### 81:9A3F

Set the active projectile limit on weapon selection.

```asm
; Source    M   X   Instruction       Interpretation
81:9A3F   8   8   LDA $33
81:9A41   8   8   LSR A             ; Divide the weapon byte by two.
81:9A42   8   8   TAX
81:9A43   8   8   LDA $BAB8,X       ; Weapon $10 reads $86:BAC0 = 1.
81:9A46   8   8   STA $67           ; Store the limit in player +$67.
```

### 82:81E8

Apply trail acceleration before integration.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Isolate the unsigned acceleration byte from the lifetime in its neighboring byte.
82:81F1  16   8   SBC $1C
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Store prior upward velocity minus acceleration. The first ordinary step uses $0090.
82:81F9  16   8   BRA $82:820B      ; Join the shared two-axis integrator after its PHP.
```

### 82:810B

Check a concrete presentation capacity bound.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; At 32 entries the queue skips the store without clearing the earlier $81 status.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Queue the direct-page address otherwise.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8
82:811F   8   8   RTL
```

### 80:D46D

Filter the restricted trail pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D46D   8   8   REP #$20
80:D46F  16   8   LDA #$0C98
80:D472  16   8   TCD
80:D473  16   8   SEP #$30
80:D475   8   8   LDA $00
80:D477   8   8   BEQ $80:D488      ; Vacant slots are skipped.
80:D479   8   8   BPL $80:D480      ; Positive status suppresses the trail countdown.
80:D47B   8   8   JSR $D496         ; Negative status still dispatches.
80:D47E   8   8   BRA $80:D488
```

### 80:D480

Resubmit and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D480   8   8   LDA $0E
80:D482   8   8   BPL $80:D488      ; The former submission bit controls restricted display.
80:D484   8   8   JSL $8280B4       ; Resubmit only.
80:D488   8   8   REP #$21
80:D48A  16   8   TDC
80:D48B  16   8   ADC #$0020
80:D48E  16   8   CMP #$0E18
80:D491  16   8   BCC $80:D472      ; Continue scanning the separate pool.
80:D493  16   8   SEP #$30
80:D495   8   8   RTS
```

### 84:9B43

Locate external writes to the weapon phase from a target update.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F          ; Keep the low seven health bits.
84:9B49   8  16   STA $27
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79
84:9B55   8  16   LDX #$1228        ; Scan the eight weapon slots. D refers to the target here.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip inactive records.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Skip weapons already masked by +$30.
84:9B64   8  16   JSL $849C0E       ; Test the target and weapon descriptors for overlap.
84:9B68   8  16   BCC $84:9B6D      ; Clear carry continues scanning.
84:9B6A   8  16   JMP $9E10         ; Jump to the shared handler with X at the projectile record.
```

### 84:9B6D

Continue searching or return zero.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Step by the full weapon record size.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Repeat until the exclusive address $1428.
84:9B79  16  16   SEP #$30
84:9B7B   8   8   LDA #$00
84:9B7D   8   8   RTL
```

### 84:9E10

Resolve the target-specific response byte.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Save the projectile address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF        ; Isolate the weapon ID, discarding its parameter. Both forms therefore index column $0E.
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Read the row displacement from data bank $86 using twice the target byte +$28.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the weapon ID to the row displacement.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Publish the ID in a global byte.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Read the response from the same base.
84:9E43   8  16   BPL $84:9E53      ; Nonnegative values are ordinary damage.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F          ; For a negative response clear bit 7 and use the rest directly as a byte displacement.
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Dispatch the exceptional response through a bank $84 table.
84:9E4E   8  16   LDX $0000         ; Restore the saved weapon index.
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Write phase 8 when the target survives an ordinary response.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; A zero response clears the return byte.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; Weapon $0E bypasses the $19 and $1A command.
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract damage from the low seven bits of target health.
84:9E71   8  16   BMI $84:9E94      ; A negative or zero result takes the terminal target route.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27           ; Store remaining health.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Select weapon phase 8.
84:9E82   8  16   STZ $0002,X       ; Clear the weapon secondary byte. The terminal split still checks the parameter independently.
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X       ; For ID $0E, mark the weapon to suppress another scan.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Write phase 6 on depleted health and derive hit direction.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear health on the depleted branch.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Set the result to $FF.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Choose phase 6. Its dispatch word matches phase 8.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Set target bit 7 on both ordinary-damage routes.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X       ; Consult signed horizontal velocity.
84:9EAC   8  16   BEQ $84:9EB7
84:9EAE   8  16   BPL $84:9EC0
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B         ; Set direction bit 6 for a negative value.
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Resolve the stationary case.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05           ; When horizontal speed is zero, compare weapon X with target X.
84:9EBC   8  16   BCC $84:9EC0
84:9EBE   8  16   BRA $84:9EB0
```

### 84:9EC0

Store the coordinates for the terminal effect.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Compute contact coordinates before returning to the target.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Write the contact X consumed by $84:A534.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Write contact Y consumed by $84:A539.
84:9EDC  16  16   SEP #$30
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40          ; An exceptional flag sets V.
84:9EE3   8   8   PLA               ; Return the saved low result in A.
84:9EE4   8   8   RTL
```

### 84:9EE9

Write phase 4 on the first exceptional response.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Set the terminal route without the extra effect.
84:9EF1   8  16   STZ $0002,X       ; Clear secondary state. The parameter remains, so fragments still cannot split.
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE
84:9EFB   8  16   INC $0030,X       ; Mask another hit for $0E.
84:9EFE   8  16   STZ $0004
84:9F01   8  16   INC $0005         ; Flag the exceptional result.
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2       ; Submit its separate $10 request.
84:9F0A   8  16   RTS
```

### 84:9F0B

Handle the other exceptional dispatch word.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; Set phase 8. None of the 20 checked $0E column values selects this exceptional word.
84:9F13   8  16   RTS
```

## Sources

- `docs/parity/native-dispatch/x1.md`
- `EnemyExtractor/RomImage.cs`
- `docs/parity/x1-shotgun-ice/README.md`
- `XSharp/Engine/Players/X1ShotgunIceControl.cs`
- `XSharp/Engine/Players/X1ShotgunIceData.g.cs`
- `XSharp/Engine/NativeShotgunIce.cs`
- `XSharp/Engine/Entities/Weapons/X1ShotgunIceWeapon.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `XSharp.Assets.X1/Profiles/shotgun-ice.json`
- `XSharp.Tests/ShotgunIceTests.cs`

## Open questions

- Static review of X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No emulator or gameplay run.
- At $81:94D9 the original requires (energy & $3F00) != 0. With normal weapon index $0010, $0080 fails this gate and $0100 passes even for the $0180 charged cost. The XSharp profile specifies minimumShotEnergy 1 in 1/256 units. This gate and the README partial-energy claim differ from the ROM for $0001 through $00FF. Compare with upper flags set too.
- X1ShotgunIceControl.Step requests a trail before resolving terrain, but X1ShotgunIceWeapon.OnThink calls Sync before spawning it. NativeShotgunIce uses that synchronized origin. The ROM copies integer position before collision correction. Check a trail update that hits a wall and compare both the trail and the fragment origin.
- Managed View.Contains uses configurable dimensions and ordinary integer differences. The native tests use fixed 16-bit ranges. Engine slot limits apply when UseOriginalObjectSlots is enabled. Compare two free slots with one before the parent and one after it to test mixed initialization order.
- The target scan establishes distinct contact routes. X1ShotgunIceWeapon.OnHit and Reflect invoke a single ContactTarget transition to routine 4. A shared engine impact effect may exist elsewhere. Exact overlap math, service side effects and which routes execute during live play were not verified.
- The bank $86 data reads assume normal DB setup. The selector analysis assumes the upper index byte +$34 is zero. No independent check of all player modes was performed. The routine itself does not bound the pose or parameter indices.
