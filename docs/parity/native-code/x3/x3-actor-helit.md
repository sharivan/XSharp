# X3 — Helit flight, child dispatch and missile impact ordering

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. All 50 direct type 3 ID $0D records in the 15 bank $3C event streams match the package rows and have subtype zero. Stream numbers in decimal and counts are 1 (6), 2 (12), 6 (17), 11 (9) and 14 (6). Stream 14 is the alternate route packaged inside stage 11. Direct placements select vertical flight and missiles that skip descent. The terrain and turn discrepancy is conditional on bit 7 being set by another source. No such original-game source was established. With bit 7 set, terrain can write $04/$00 and a successful turn on that update can then overwrite the action with $02. Unless contact changes it again, $04/$02 releases the missile without a blast. The slotted C# implementation retains a pending explosion for that combination.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Helit direct page | +$00 | 1 | Active byte tested before the body dispatcher. | `00:DCC8`, `02:D92A` |
| Helit direct page | +$01 | 1 | Even routine offset. Zero initializes, two runs actions and four retires. The other three entries handle interruptions. | `07:A90C`, `02:E17D`, `07:A97B`, `07:A9AF`, `07:A9B6` |
| Helit direct page | +$02 | 1 | Active offsets 0 height, 2 horizontal, 4 reload and 6 escape. During retirement zero requests debris and any nonzero value releases the body. | `07:A95F`, `07:A969`, `07:A98C`, `07:AA19`, `07:AA82`, `07:AAA9`, `07:AAD7`, `07:AB02` |
| Helit direct page | +$03 | 1 | Saved approach action restored on completion of the first reload. | `07:A961`, `07:AA15`, `07:AA7E`, `07:AAA7` |
| Helit direct page | +$05 | 2 | Integer world X. The preceding fraction is outside the child coordinate store. | `00:DD12`, `07:AA48`, `07:ABFD`, `07:AC42` |
| Helit direct page | +$08 | 2 | Integer world Y. The firing test uses both accepted rows after movement and terrain. | `00:DD16`, `07:A9E5`, `07:AB38`, `07:ABF5`, `07:AC3D` |
| Helit direct page | +$0A | 1 | Type $0D. The dispatch index uses ID times two, while initialization uses 5 times ID minus five. | `00:DD20`, `02:E160`, `02:E16C` |
| Helit direct page | +$0B | 1 | Placement byte. Bit 7 selects horizontal approach and missile descent. The complete byte is copied to children. | `07:A963`, `07:AAB9`, `07:AADE`, `07:AC10`, `07:AC55` |
| Helit direct page | +$0C | 2 | Optional runtime pointer to a bank $7E placement byte cleared on body release. | `02:D91B`, `02:D924` |
| Helit direct page | +$0E | 1 | Submission indicator. The dispatcher clears bit 7 before the action. The next submission happens after both contact calls. | `00:DD1E`, `07:A9A5`, `07:A9A9` |
| Helit direct page | +$0F | 1 | Animation flags. Bit 7 allows reload completion only after the two-tick delay. | `07:AA97`, `07:AA99` |
| Helit direct page | +$10 | 1 | Cached attributes ORed back into +$11 each active pass. | `07:A940`, `07:A984`, `07:A986`, `07:A9D0`, `07:AA39`, `07:AAC3` |
| Helit direct page | +$11 | 1 | Live attributes with right-facing bit 6 copied into both children on allocation. | `07:A93E`, `07:AAC1`, `07:AAC5`, `07:AC28`, `07:AC68` |
| Helit direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel units. Approach magnitude $0160. Departure stored magnitude limited to $0200. | `07:A951`, `07:AA44`, `07:AA55`, `07:AB87`, `07:AB97`, `07:AB9B` |
| Helit direct page | +$1C | 2 | Signed vertical speed in 1/256 pixel units, positive upward. Descent starts at -$0130. | `07:A94F`, `07:A9F6`, `07:AA46`, `07:AB72`, `07:ABE1` |
| Helit direct page | +$1E | 1 | Upward departure increment, initially 16 or zero, incremented after integration. | `07:AAB7`, `07:AACF`, `07:AAF8` |
| Helit direct page | +$1F | 1 | Horizontal departure increment. Starts at 48 and becomes eight for braking. | `07:AACD`, `07:AAE9`, `07:AAEF` |
| Helit direct page | +$20 | 2 | Runtime pointer in DBR $06. $BD47 is the ordinary contact record and $BD51 is used for approach terrain only. | `07:A958`, `07:ABCB`, `07:ABE8` |
| Helit direct page | +$2B | 1 | Terrain flags. Bit 2 triggers the approach vertical reflection. | `07:ABD3`, `07:ABD5` |
| Helit direct page | +$2F | 1 | Flag set before the action. The shared weapon scan consults it for column $12. | `07:A92C`, `07:A98A` |
| Helit direct page | +$35 | 1 | Separate turn-height choice incremented only upon the second horizontal launch. | `07:A92E`, `07:AA68`, `07:AC15` |
| Helit direct page | +$36 | 1 | Number of attempts. Incremented before allocation even when no projectile can be created. | `07:A930`, `07:AB52`, `07:AB61`, `07:AA6A`, `07:AAA1` |
| Helit direct page | +$37 | 1 | Attempt count saved immediately before each vertical height test. | `07:A932`, `07:AB34`, `07:A9FF` |
| Helit direct page | +$38 | 1 | Countdown reused for the 64-tick approach, the 32-tick horizontal hold and 40-tick escape delay. The vertical direction is reconsidered on entry at zero. | `07:A928`, `07:A9D2`, `07:A9DC`, `07:AA20`, `07:AA3B`, `07:AA64`, `07:AAD3`, `07:AAFF` |
| Helit direct page | +$39 | 1 | Escape direction latch. One selects right acceleration and positive speed bounds. | `07:A934`, `07:AAC9`, `07:AB74`, `07:ABA2`, `07:ABB5` |
| Helit direct page | +$3A | 1 | Braking latch. Set when the horizontal increment first decreases to zero. | `07:A936`, `07:AAE2`, `07:AAF1` |
| Helit direct page | +$3B | 1 | Two-update reload countdown, independent of the approach hold. | `07:A938`, `07:AA05`, `07:AA6E`, `07:AA87`, `07:AA8B` |
| $06:E28E + 5 * (ID - 1) | +$00 | 5 | Actor $0D uses $06:E2CA. Byte columns give assembly $16, resource 4, damage 2, HP 5 and receiver 3. | `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193` |
| Missile direct page at $1318 + $40*n | +$01 | 1 | Mode four enters retirement. Terrain and weapon contact write this byte separately from action. | `07:AC1A`, `04:EF41`, `04:EF8D`, `04:EF95`, `04:F028` |
| Missile direct page at $1318 + $40*n | +$02 | 1 | Action zero tests the turn and two moves laterally. Under mode four, any nonzero action skips the explosion, including a same-update turn. | `07:AC1D`, `04:EF62`, `04:EFDB`, `04:F02A`, `04:F004`, `04:F00C` |
| Missile direct page at $1318 + $40*n | +$0B | 1 | Inherited placement bit 7 enables the descent probe. | `07:AC12`, `04:EFA0`, `04:EFA2` |
| Missile direct page at $1318 + $40*n | +$0E | 1 | Prior submission has its high bit cleared before the weapon scan. New submission is checked after both contacts. | `00:DCB7`, `04:EF71`, `04:EF83`, `04:EF87` |
| Missile direct page at $1318 + $40*n | +$1A | 2 | Signed lateral velocity. Magnitude $0260 normally or $0240 for the adjusted turn. | `04:EF34`, `04:EFCC`, `04:EFD3`, `04:EFEB` |
| Missile direct page at $1318 + $40*n | +$1C | 2 | Vertical velocity -$0100 during descent and zero after turning. | `04:EF32`, `04:EFD5` |
| Missile direct page at $1318 + $40*n | +$2B | 1 | Any low-nibble bit selects terrain impact. The turn comparisons still execute after a descent probe. | `04:F01C`, `04:F01E`, `04:F022`, `04:EFAB` |
| Missile direct page at $1318 + $40*n | +$35 | 1 | Nonzero adds 24 integer pixels to the descent comparison and selects the slower lateral speed. | `07:AC17`, `04:EFAE`, `04:EFC1`, `04:EFCC` |
| Missile direct page at $1318 + $40*n | +$38 | 1 | The 120-count lifetime is decremented only in lateral action two. | `04:EF1D`, `04:EFF0` |
| Missile direct page at $1318 + $40*n | +$3E | 2 | Runtime copy of the owner direct-page base. No dereference in the reviewed missile action code. | `07:AC02`, `07:AC03` |
| Rotor slot at $1818 + $20*n | +$1A | 2 | Owner direct-page address for the rotor. Follows integer position only and tests the owner header and mode. | `07:AC47`, `07:AC48`, `02:F09D`, `02:F0AB`, `02:F0B0` |
| Small effect direct page | +$01 | 1 | Effect five changes from zero to two to four. Launch effect $10 instead starts at one and bypasses its constructor. | `07:AC5A`, `07:AC8C`, `02:F095`, `02:F0B9`, `02:F263` |
| Body or missile direct page | +$22 | 4 | Previous integer X word followed by integer Y word, saved before the normal action dispatch. | `00:DD14`, `00:DD18`, `00:DCAD`, `00:DCB1` |
| Bank $3C event record | +$04 | 1 | Subtype byte copied intact. All 50 direct Helit rows supply zero, so the sign tests select the vertical body and immediate missile turn. | `00:DF62`, `00:DF65`, `07:A963`, `07:AC12`, `04:EFA2` |
| Low direct-page scratch | +$18 | 2 | Event address word taken from the camera marker. The reader selects data bank $3C explicitly. | `00:DF29`, `00:DF31`, `00:DF34`, `00:DF62` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA49` | `48 FB` | `00` | `00:FB48` | `00:DD24` | Enemy table $FA2F + 2*$0D. |
| `00:F8E8` | `61 F9` | `00` | `00:F961` | `00:DCBD` | Projectile table $F8D8 + 2*8. |
| `00:F531` | `C8 F5` | `00` | `00:F5C8` | `00:DB1B` | Effect table $F527 + 2*5. |
| `00:F547` | `FF F5` | `00` | `00:F5FF` | `00:DB1B` | Effect table $F527 + 2*$10. |
| `02:F2AC` | `CE F2` | `02` | `02:F2CE` | `02:F2A9` | Action zero of the launch effect. |
| `07:A912` | `1E A9` | `07` | `07:A91E` | `07:A90E` | Initialize. Byte offset $00. |
| `07:A914` | `84 A9` | `07` | `07:A984` | `07:A90E` | Run active actions. Byte offset $02. |
| `07:A916` | `02 AB` | `07` | `07:AB02` | `07:A90E` | Retire. Byte offset $04. |
| `07:A918` | `6C A9` | `07` | `07:A96C` | `07:A90E` | Handle the timed response. Byte offset $06. |
| `07:A91A` | `79 A9` | `07` | `07:A979` | `07:A90E` | Restore normal operation. Byte offset $08. |
| `07:A91C` | `7F A9` | `07` | `07:A97F` | `07:A90E` | Process drill stun. Byte offset $0A. |
| `07:A9BB` | `C3 A9` | `07` | `07:A9C3` | `07:A98E` | Match height. Byte offset $00. |
| `07:A9BD` | `1C AA` | `07` | `07:AA1C` | `07:A98E` | Approach horizontally. Byte offset $02. |
| `07:A9BF` | `87 AA` | `07` | `07:AA87` | `07:A98E` | Reload. Byte offset $04. |
| `07:A9C1` | `DA AA` | `07` | `07:AADA` | `07:A98E` | Depart. Byte offset $06. |
| `04:EEFD` | `09 EF` | `04` | `04:EF09` | `04:EEF9` | Initialize. Byte offset $00. |
| `04:EEFF` | `5E EF` | `04` | `04:EF5E` | `04:EEF9` | Run active actions. Byte offset $02. |
| `04:EF01` | `04 F0` | `04` | `04:F004` | `04:EEF9` | Retire. Byte offset $04. |
| `04:EF03` | `46 EF` | `04` | `04:EF46` | `04:EEF9` | Handle the timed response. Byte offset $06. |
| `04:EF05` | `53 EF` | `04` | `04:EF53` | `04:EEF9` | Restore normal operation. Byte offset $08. |
| `04:EF07` | `59 EF` | `04` | `04:EF59` | `04:EEF9` | Process drill stun. Byte offset $0A. |
| `04:EF9A` | `9E EF` | `04` | `04:EF9E` | `04:EF64` | Test for turn. Byte offset $00. |
| `04:EF9C` | `F0 EF` | `04` | `04:EFF0` | `04:EF64` | Advance lateral flight. Byte offset $02. |
| `02:F083` | `89 F0` | `02` | `02:F089` | `02:F080` | Initialize rotor. Byte offset $00. |
| `02:F085` | `9B F0` | `02` | `02:F09B` | `02:F080` | Follow the owner. Byte offset $02. |
| `02:F087` | `C5 F0` | `02` | `02:F0C5` | `02:F080` | Release. Byte offset $04. |
| `00:FB49` | `0A A9 07` | encoded | `07:A90A` | `00:FB48` | Call Helit. |
| `00:F962` | `F5 EE 04` | encoded | `04:EEF5` | `00:F961` | Call the missile. |
| `00:F5C9` | `7C F0 02` | encoded | `02:F07C` | `00:F5C8` | Call the rotor. |
| `00:F600` | `63 F2 02` | encoded | `02:F263` | `00:F5FF` | Call the independent launch effect. |
| `07:A91F` | `5C E1 02` | encoded | `02:E15C` | `07:A91E` | Resolve the type descriptor. |
| `07:A95D` | `34 AC` | `07` | `07:AC34` | `07:A95C` | Attach the rotor. |
| `07:A9C8` | `C5 AB` | `07` | `07:ABC5` | `07:A9C7` | Use the temporary terrain box. |
| `07:A9FB` | `2F AB` | `07` | `07:AB2F` | `07:A9FA` | Check the firing band. |
| `07:AA08` | `EC AB` | `07` | `07:ABEC` | `07:AA07` | Try the vertical shot. |
| `07:AA0B` | `74 AC` | `07` | `07:AC74` | `07:AA0A` | Try the independent effect. |
| `07:AA5C` | `56 AB` | `07` | `07:AB56` | `07:AA5B` | Check horizontal distance. |
| `07:AA71` | `EC AB` | `07` | `07:ABEC` | `07:AA70` | Try a horizontal shot. |
| `07:AA74` | `74 AC` | `07` | `07:AC74` | `07:AA73` | Try the effect after that request. |
| `07:AAE7` | `9F AB` | `07` | `07:AB9F` | `07:AAE6` | Apply forward acceleration. |
| `07:AAF6` | `B2 AB` | `07` | `07:ABB2` | `07:AAF5` | Apply braking or vertical movement. |
| `07:AAFB` | `65 AB` | `07` | `07:AB65` | `07:AAFA` | Limit the stored speeds. |
| `07:AB2B` | `17 D9 02` | encoded | `02:D917` | `07:AB2A` | Release the body. |
| `07:ABEE` | `DE D8 02` | encoded | `02:D8DE` | `07:ABED` | Allocate an enemy projectile. |
| `07:AC36` | `59 D8 02` | encoded | `02:D859` | `07:AC35` | Allocate a small rotor. |
| `07:AC78` | `59 D8 02` | encoded | `02:D859` | `07:AC77` | Allocate a stationary effect. |
| `04:EFAC` | `15 F0` | `04` | `04:F015` | `04:EFAB` | Probe after descent with M16. |
| `04:EFF9` | `15 F0` | `04` | `04:F015` | `04:EFF8` | Probe after lateral movement with M8. |
| `04:F011` | `33 D9 02` | encoded | `02:D933` | `04:F010` | Release the missile. |
| `02:F0C6` | `28 D9 02` | encoded | `02:D928` | `02:F0C5` | Release the rotor. |
| `02:F2D3` | `28 D9 02` | encoded | `02:D928` | `02:F2D2` | Release the stationary effect. |
| `07:A956` | `47 BD` | `06` | `06:BD47` | `07:A955` | Immediate descriptor word stored at +$20 for DBR $06. |
| `07:ABC9` | `51 BD` | `06` | `06:BD51` | `07:ABC8` | Immediate descriptor word stored at +$20 for DBR $06. |
| `07:ABE6` | `47 BD` | `06` | `06:BD47` | `07:ABE5` | Immediate descriptor word stored at +$20 for DBR $06. |
| `04:EF39` | `EF D1` | `06` | `06:D1EF` | `04:EF38` | Immediate descriptor word stored at +$20 for DBR $06. |
| `00:DF3C` | `32 D8 02` | encoded | `02:D832` | `00:DF3B` | Route the event to its type-specific pool. |
| `02:D83D` | `A7 D8` | `02` | `02:D8A7` | `02:D834` | Type three at byte offset six takes the body allocator. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DF1E

Resolve a camera marker to its bank $3C event record.

```asm
; Source    M   X   Instruction       Interpretation
00:DF1E  16  16   LDA ($14)
00:DF20  16  16   AND #$00FF
00:DF23  16  16   BNE $00:DF82      ; Skip an occupied marker. This portion is entered with Y=1 and DBR $7E.
00:DF25  16  16   INY
00:DF26  16  16   INY
00:DF27  16  16   LDA ($14),Y       ; Read the event address word at marker +3.
00:DF29  16  16   STA $18           ; Save the record address in direct-page scratch.
00:DF2B  16  16   PHB
00:DF2C  16  16   SEP #$20
00:DF2E   8  16   LDA #$3C
00:DF30   8  16   PHA
00:DF31   8  16   PLB               ; Set DBR to $3C for the ROM record.
00:DF32   8  16   REP #$20
00:DF34  16  16   LDA ($18)
00:DF36  16  16   AND #$000F        ; Use the low nibble. Every direct Helit row has raw byte $03.
00:DF39  16  16   ASL A             ; Double type three to obtain allocator offset six.
00:DF3A  16  16   TAX
00:DF3B  16  16   JSL $02D832       ; Dispatch allocation. The type-three return has byte A and word indexes.
```

### 00:DF3F

Copy subtype unchanged into the allocated body.

```asm
; Source    M   X   Instruction       Interpretation
00:DF3F   8  16   BNE $00:DF7F      ; On failure bypass the marker and all slot writes.
00:DF41   8  16   SEP #$20
00:DF43   8  16   PHB
00:DF44   8  16   LDA #$7E
00:DF46   8  16   PHA
00:DF47   8  16   PLB               ; Temporarily use bank $7E for the occupied flag.
00:DF48   8  16   LDA #$01
00:DF4A   8  16   STA ($14)         ; Mark this placement active.
00:DF4C   8  16   PLB               ; Return to bank $3C.
00:DF4D   8  16   LDY #$0001        ; Start at record offset one.
00:DF50   8  16   LDA ($18),Y
00:DF52   8  16   INY
00:DF53   8  16   STA $0008,X       ; Transfer low integer Y.
00:DF56   8  16   LDA ($18),Y
00:DF58   8  16   INY
00:DF59   8  16   STA $0009,X       ; Transfer high integer Y.
00:DF5C   8  16   LDA ($18),Y
00:DF5E   8  16   INY
00:DF5F   8  16   STA $000A,X       ; Store ID $0D from record offset three.
00:DF62   8  16   LDA ($18),Y       ; Read raw subtype at offset four.
00:DF64   8  16   INY
00:DF65   8  16   STA $000B,X       ; Store that byte unchanged at +$0B. No high bit is synthesized.
00:DF68   8  16   LDA ($18),Y
00:DF6A   8  16   INY
00:DF6B   8  16   STA $0005,X       ; Transfer low integer X.
00:DF6E   8  16   LDA ($18),Y
00:DF70   8  16   AND #$1F          ; Mask the position flags only on the X high byte.
00:DF72   8  16   STA $0006,X
00:DF75   8  16   INC $0000,X       ; Activate the body.
00:DF78   8  16   REP #$20
00:DF7A  16  16   LDA $14
00:DF7C  16  16   STA $000C,X       ; Retain the bank $7E marker offset for release.
```

### 00:DF7F

Advance past the five-byte marker after allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DF7F  16  16   REP #$20          ; Normalize word A, including the byte-width failure path.
00:DF81  16  16   PLB               ; Restore the marker data bank.
00:DF82  16  16   LDA $14
00:DF84  16  16   CLC
00:DF85  16  16   ADC #$0005        ; Advance five bytes in WRAM, independently of the seven-byte ROM stride.
00:DF88  16  16   STA $14
00:DF8A  16  16   CMP $10
00:DF8C  16  16   BEQ $00:DF9D      ; Stop at the marker-list limit.
00:DF8E  16  16   LDY #$0001
00:DF91  16  16   LDA ($14),Y
00:DF93  16  16   SEC
00:DF94  16  16   SBC $02
00:DF96  16  16   CMP $04
00:DF98  16  16   BCS $00:DF9D      ; Stop outside the remaining admission interval.
00:DF9A  16  16   JMP $DF1E         ; Read the next candidate with Y=1.
```

### 00:DF9D

Restore the incoming bank.

```asm
; Source    M   X   Instruction       Interpretation
00:DF9D  16  16   PLB               ; Balance the outer scanner bank save.
00:DF9E  16  16   RTS
```

### 02:D832

Select the pool by doubled type.

```asm
; Source    M   X   Instruction       Interpretation
02:D832  16  16   REP #$30
02:D834  16  16   JMP ($D837,X)     ; The bank-two word at $D837 + 6 selects the enemy allocator.
```

### 02:D8A7

Find a free body slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7  16  16   REP #$30
02:D8A9  16  16   LDX #$0D18        ; Start at $0D18.
02:D8AC  16  16   LDA $0000,X
02:D8AF  16  16   BEQ $02:D8C1      ; A zero header word selects this slot.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Advance by $40 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Stop before $10D8.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Failure returns byte one and Z clear.
02:D8C0   8  16   RTL
```

### 02:D8C1

Return the selected slot with Z set.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z while keeping word X for the slot stores.
02:D8C3   8  16   RTL
```

### 00:DCC0

Normal enemy scan with body direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; Begin at $0D18.
00:DCC5  16   8   TCD
00:DCC6  16   8   SEP #$30          ; Force byte A and indexes for each slot.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Skip a zero active byte.
00:DCCC   8   8   JSR $DD10         ; Dispatch the current slot.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A nonzero $1F27 switches to the alternate scan continuation.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Advance by $40 bytes.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; The exclusive $10D8 bound gives fifteen normal slots.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Save pre-update coordinates and dispatch the enemy ID.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save integer X.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save integer Y.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear only bit 7 of the previous submission byte.
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A             ; Double the byte ID. Helit $0D gives $1A.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Index a bank-zero word at $FA2F+$1A.
```

### 00:FB48

Enter Helit through the event veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FB48   8   8   JSL $07A90A       ; Call bank $07 with D pointing at the actor.
00:FB4C   8   8   RTS               ; Return to the slot loop.
```

### 07:A90A

Choose a body mode.

```asm
; Source    M   X   Instruction       Interpretation
07:A90A   8   8   SEP #$30          ; Force byte registers at entry.
07:A90C   8   8   LDX $01
07:A90E   8   8   JSR ($A912,X)     ; Use +$01 as an even byte offset into six program-bank words.
07:A911   8   8   RTL               ; Return through the long-call veneer. The release route may leave indexes wide, which does not affect RTL.
```

### 07:A91E

Initialize a descending body and attach its rotor.

```asm
; Source    M   X   Instruction       Interpretation
07:A91E   8   8   JSL $02E15C       ; Install the type descriptor and normal mode.
07:A922   8   8   LDA #$06
07:A924   8   8   STA $12           ; Set submission selector six.
07:A926   8   8   LDA #$40
07:A928   8   8   STA $38           ; Begin with 64 approach ticks.
07:A92A   8   8   LDA #$01
07:A92C   8   8   STA $2F           ; Set the +$2F flag used by the weapon filter.
07:A92E   8   8   STZ $35           ; Clear the separate height choice.
07:A930   8   8   STZ $36           ; Reset the launch counter.
07:A932   8   8   STZ $37
07:A934   8   8   STZ $39           ; Start with a clear escape direction latch.
07:A936   8   8   STZ $3A           ; Clear braking.
07:A938   8   8   STZ $3B           ; Clear the reload delay.
07:A93A   8   8   JSL $02E13F       ; Face using integer player X. Equality sets bit 6.
07:A93E   8   8   LDA $11
07:A940   8   8   STA $10           ; Cache the resulting attributes.
07:A942   8   8   STZ $30
07:A944   8   8   LDA #$06
07:A946   8   8   JSL $04B967       ; Select script six.
07:A94A   8   8   REP #$20
07:A94C  16   8   LDA #$FED0
07:A94F  16   8   STA $1C           ; Store -$0130 in upward-positive units, descending 304 subpixels per step.
07:A951  16   8   STZ $1A           ; Clear both X speed bytes.
07:A953  16   8   STZ $1E           ; Clear both acceleration bytes.
07:A955  16   8   LDA #$BD47
07:A958  16   8   STA $20           ; Point at the ordinary contact box in bank $06.
07:A95A  16   8   SEP #$20
07:A95C   8   8   JSR $AC34         ; Try to attach the rotor once. Failure still reaches the action setup.
07:A95F   8   8   STZ $02
07:A961   8   8   STZ $03
07:A963   8   8   LDA $0B
07:A965   8   8   BPL $07:A96B      ; A clear placement sign bit keeps action zero.
07:A967   8   8   LDA #$02
07:A969   8   8   STA $02           ; A set sign bit selects horizontal approach.
07:A96B   8   8   RTS
```

### 07:A96C

Handle alternate mode six.

```asm
; Source    M   X   Instruction       Interpretation
07:A96C   8   8   LDA $33
07:A96E   8   8   BMI $07:A974      ; A negative +$33 calls the shared service immediately.
07:A970   8   8   DEC $30
07:A972   8   8   BNE $07:A984      ; Otherwise a nonzero decremented timer rejoins the normal action.
07:A974   8   8   JSL $02DB3F       ; Delegate the timed response.
07:A978   8   8   RTS
```

### 07:A979

Rejoin normal operation.

```asm
; Source    M   X   Instruction       Interpretation
07:A979   8   8   LDA #$02
07:A97B   8   8   STA $01           ; Restore mode two.
07:A97D   8   8   BRA $07:A984      ; Continue the active pass immediately.
```

### 07:A97F

Handle the drill interruption.

```asm
; Source    M   X   Instruction       Interpretation
07:A97F   8   8   JSL $02DDF6       ; Delegate this entire update without entering the normal action.
07:A983   8   8   RTS
```

### 07:A984

Order action, animation, weapon contact, player contact and submission.

```asm
; Source    M   X   Instruction       Interpretation
07:A984   8   8   LDA $10
07:A986   8   8   TSB $11           ; OR the cached attributes into the live byte.
07:A988   8   8   LDA #$01
07:A98A   8   8   STA $2F           ; Set +$2F before the action. The shared field filter tests this byte.
07:A98C   8   8   LDX $02
07:A98E   8   8   JSR ($A9BB,X)     ; Use the four-word action table.
07:A991   8   8   JSL $04B94A       ; Advance after the action, including a selector change.
07:A995   8   8   JSL $04CB74       ; Scan weapons before replacing the previous submission.
07:A999   8   8   BEQ $07:A9A1      ; Zero goes straight to player contact.
07:A99B   8   8   BMI $07:A9B4      ; A negative result takes the lethal path and skips the player.
07:A99D   8   8   LDA #$0E
07:A99F   8   8   TRB $11           ; Clear attribute bits 1 through 3 on the remaining result.
07:A9A1   8   8   JSL $04CB31       ; Check player contact.
07:A9A5   8   8   JSL $02D636       ; Submit the current position.
07:A9A9   8   8   LDA $0E
07:A9AB   8   8   BNE $07:A9B3      ; Nonzero submission keeps the selected state.
07:A9AD   8   8   LDA #$04
07:A9AF   8   8   STA $01           ; Outside the draw window, choose mode four.
07:A9B1   8   8   STA $02           ; Action four skips debris.
07:A9B3   8   8   RTS
```

### 07:A9B4

Select a destructive retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:A9B4   8   8   LDA #$04
07:A9B6   8   8   STA $01           ; Set mode four.
07:A9B8   8   8   STZ $02           ; Action zero enables the one-time fragment sequence.
07:A9BA   8   8   RTS
```

### 07:A9C3

Step the vertical approach before testing the countdown.

```asm
; Source    M   X   Instruction       Interpretation
07:A9C3   8   8   JSL $02D78E       ; Integrate the stored speeds.
07:A9C7   8   8   JSR $ABC5         ; Probe with the temporary terrain descriptor.
07:A9CA   8   8   JSL $02E13F       ; Resample facing after the movement.
07:A9CE   8   8   LDA $11
07:A9D0   8   8   STA $10           ; Save the new attributes.
07:A9D2   8   8   LDA $38
07:A9D4   8   8   BEQ $07:A9DA      ; Only a counter already zero triggers a new speed decision.
07:A9D6   8   8   DEC $38           ; The 1-to-0 update still uses the previous direction.
07:A9D8   8   8   BRA $07:A9F8      ; Check firing height on every approach update.
```

### 07:A9DA

Retarget the vertical pass and count a fresh shot attempt.

```asm
; Source    M   X   Instruction       Interpretation
07:A9DA   8   8   LDA #$40
07:A9DC   8   8   STA $38           ; Reload 64 on entry at zero.
07:A9DE   8   8   REP #$20
07:A9E0  16   8   LDA #$FED0
07:A9E3  16   8   STA $1C           ; Default to descending.
07:A9E5  16   8   LDA $08
07:A9E7  16   8   CLC
07:A9E8  16   8   ADC #$000C
07:A9EB  16   8   CMP $09E0
07:A9EE  16   8   BCC $07:A9F8      ; Keep descending if body Y plus 12 is numerically less than player Y in unsigned words.
07:A9F0  16   8   LDA $1C
07:A9F2  16   8   EOR #$FFFF
07:A9F5  16   8   INC A
07:A9F6  16   8   STA $1C           ; Negate to climb at equality or above.
07:A9F8  16   8   SEP #$20          ; Normalize byte A, including the earlier byte countdown branch.
07:A9FA   8   8   JSR $AB2F         ; Check the current two-row firing band.
07:A9FD   8   8   LDA $36
07:A9FF   8   8   CMP $37
07:AA01   8   8   BEQ $07:AA1B      ; No count change means no attempt.
07:AA03   8   8   LDA #$02
07:AA05   8   8   STA $3B           ; Arm the two-update delay first.
07:AA07   8   8   JSR $ABEC         ; Request a missile.
07:AA0A   8   8   JSR $AC74         ; Request a separate stationary effect regardless of missile success.
07:AA0D   8   8   LDA #$13
07:AA0F   8   8   JSL $018000
07:AA13   8   8   LDA $02
07:AA15   8   8   STA $03           ; Remember the vertical approach.
07:AA17   8   8   LDA #$04
07:AA19   8   8   STA $02           ; Switch to reload even on allocation failure.
07:AA1B   8   8   RTS
```

### 07:AA1C

Hold position between horizontal launches.

```asm
; Source    M   X   Instruction       Interpretation
07:AA1C   8   8   LDA $36
07:AA1E   8   8   BEQ $07:AA28      ; Before the first launch, run movement.
07:AA20   8   8   LDA $38
07:AA22   8   8   BEQ $07:AA68      ; Only a zero on entry permits the second attempt.
07:AA24   8   8   DEC $38           ; The preceding 32 nonzero visits hold position.
07:AA26   8   8   BRA $07:AA84      ; Skip motion and facing while waiting.
```

### 07:AA28

Convert descent to horizontal velocity at counter expiry.

```asm
; Source    M   X   Instruction       Interpretation
07:AA28   8   8   JSL $02D78E       ; Move in the current direction first.
07:AA2C   8   8   JSR $ABC5         ; Resolve terrain before the counter check.
07:AA2F   8   8   LDA $38
07:AA31   8   8   BEQ $07:AA59      ; Once the counter is already zero, proceed to the distance gate.
07:AA33   8   8   JSL $02E13F       ; Refresh facing during descent only.
07:AA37   8   8   LDA $11
07:AA39   8   8   STA $10           ; Cache the attributes.
07:AA3B   8   8   DEC $38
07:AA3D   8   8   BNE $07:AA84      ; The decrement reaching zero sets speed on this same update.
07:AA3F   8   8   REP #$20
07:AA41  16   8   LDA #$FEA0
07:AA44  16   8   STA $1A           ; Start with leftward -$0160.
07:AA46  16   8   STZ $1C           ; Stop vertical motion.
07:AA48  16   8   LDA $05
07:AA4A  16   8   CMP $09DD
07:AA4D  16   8   BCS $07:AA84      ; Unsigned equality keeps leftward speed even though the facing helper sets right on a tie.
07:AA4F  16   8   LDA $1A
07:AA51  16   8   EOR #$FFFF
07:AA54  16   8   INC A
07:AA55  16   8   STA $1A           ; A strictly smaller body X selects +$0160.
07:AA57  16   8   BRA $07:AA84      ; The distance test waits for the next movement.
```

### 07:AA59

Start the first horizontal attempt.

```asm
; Source    M   X   Instruction       Interpretation
07:AA59   8   8   SEP #$20
07:AA5B   8   8   JSR $AB56         ; Check integer X distance after movement with facing unchanged.
07:AA5E   8   8   LDA $36
07:AA60   8   8   BEQ $07:AA84      ; A zero launch count means no target yet.
07:AA62   8   8   LDA #$20
07:AA64   8   8   STA $38           ; Set the later hold to 32.
07:AA66   8   8   BRA $07:AA6C      ; Skip the second-launch height increment.
```

### 07:AA68

Share the horizontal firing tail.

```asm
; Source    M   X   Instruction       Interpretation
07:AA68   8   8   INC $35           ; Only the second horizontal attempt increments the height byte.
07:AA6A   8   8   INC $36           ; Advance the launch count to two.
07:AA6C   8   8   LDA #$02
07:AA6E   8   8   STA $3B           ; Arm the two-update delay.
07:AA70   8   8   JSR $ABEC         ; Try projectile $08.
07:AA73   8   8   JSR $AC74         ; Independently try effect $10.
07:AA76   8   8   LDA #$13
07:AA78   8   8   JSL $018000
07:AA7C   8   8   LDA $02
07:AA7E   8   8   STA $03           ; Remember action two.
07:AA80   8   8   LDA #$04
07:AA82   8   8   STA $02           ; Select reload.
07:AA84   8   8   SEP #$20          ; Restore byte A on joins from both accumulator widths.
07:AA86   8   8   RTS
```

### 07:AA87

Delay the reload script.

```asm
; Source    M   X   Instruction       Interpretation
07:AA87   8   8   LDA $3B
07:AA89   8   8   BEQ $07:AA97      ; An already empty delay allows the script-end test.
07:AA8B   8   8   DEC $3B
07:AA8D   8   8   BNE $07:AAD9      ; A remaining delay returns.
07:AA8F   8   8   LDA #$00
07:AA91   8   8   JSL $04B967       ; The decrement to zero starts script zero.
07:AA95   8   8   BRA $07:AAD9      ; Do not check its end marker until another dispatch.
```

### 07:AA97

Resume flight or prepare departure.

```asm
; Source    M   X   Instruction       Interpretation
07:AA97   8   8   LDA $0F
07:AA99   8   8   BPL $07:AAD9      ; Wait for bit 7 of the current flags.
07:AA9B   8   8   LDA #$06
07:AA9D   8   8   JSL $04B967       ; Restore selector six.
07:AAA1   8   8   LDA $36
07:AAA3   8   8   CMP #$02
07:AAA5   8   8   BEQ $07:AAAD      ; Exactly two attempts enter escape setup.
07:AAA7   8   8   LDA $03
07:AAA9   8   8   STA $02           ; Otherwise resume the saved action on the next update.
07:AAAB   8   8   BRA $07:AAD9
```

### 07:AAAD

Seed the two departure variants.

```asm
; Source    M   X   Instruction       Interpretation
07:AAAD   8   8   STZ $1C           ; Four byte clears reset both speed words.
07:AAAF   8   8   STZ $1A
07:AAB1   8   8   STZ $1D
07:AAB3   8   8   STZ $1B
07:AAB5   8   8   LDA #$10
07:AAB7   8   8   STA $1E           ; Default upward acceleration to 16.
07:AAB9   8   8   LDA $0B
07:AABB   8   8   BPL $07:AAD1      ; A clear placement sign skips the horizontal override.
07:AABD   8   8   JSL $02E13F       ; Horizontal departure samples facing again.
07:AAC1   8   8   LDA $11
07:AAC3   8   8   STA $10
07:AAC5   8   8   BIT #$40
07:AAC7   8   8   BEQ $07:AACB      ; Left keeps the cleared direction latch.
07:AAC9   8   8   INC $39           ; Right sets the direction latch.
07:AACB   8   8   LDA #$30
07:AACD   8   8   STA $1F           ; Start horizontal acceleration at 48.
07:AACF   8   8   STZ $1E           ; Start vertical acceleration at zero on this variant.
07:AAD1   8   8   LDA #$28
07:AAD3   8   8   STA $38           ; Hold for 40 updates.
07:AAD5   8   8   LDA #$06
07:AAD7   8   8   STA $02           ; Select action six.
07:AAD9   8   8   RTS
```

### 07:AADA

Run the horizontal acceleration phase.

```asm
; Source    M   X   Instruction       Interpretation
07:AADA   8   8   LDA $38
07:AADC   8   8   BNE $07:AAFF      ; Each nonzero visit only decrements the delay.
07:AADE   8   8   LDA $0B
07:AAE0   8   8   BPL $07:AAF5      ; Vertical departures use the opposite acceleration routine with zero horizontal acceleration.
07:AAE2   8   8   LDA $3A
07:AAE4   8   8   BNE $07:AAF5      ; A set latch also selects braking.
07:AAE6   8   8   JSR $AB9F         ; Accelerate in the chosen direction and integrate.
07:AAE9   8   8   DEC $1F           ; Reduce the horizontal increment after movement.
07:AAEB   8   8   BNE $07:AAF8      ; Retain acceleration mode until the decrement produces zero.
07:AAED   8   8   LDA #$08
07:AAEF   8   8   STA $1F           ; Use eight for braking from the next moving update.
07:AAF1   8   8   INC $3A           ; Set the braking latch.
07:AAF3   8   8   BRA $07:AAF8      ; Join the post-integration cap.
```

### 07:AAF5

Apply braking or vertical-only motion.

```asm
; Source    M   X   Instruction       Interpretation
07:AAF5   8   8   JSR $ABB2         ; Apply the opposite horizontal increment before movement.
07:AAF8   8   8   INC $1E           ; Increase the vertical increment for next time.
07:AAFA   8   8   JSR $AB65         ; Clamp only after position has changed.
07:AAFD   8   8   BRA $07:AB01      ; Return without touching the delay.
```

### 07:AAFF

Consume one departure delay update.

```asm
; Source    M   X   Instruction       Interpretation
07:AAFF   8   8   DEC $38           ; The transition to zero does not move.
07:AB01   8   8   RTS
```

### 07:AB02

Request debris once for a lethal hit.

```asm
; Source    M   X   Instruction       Interpretation
07:AB02   8   8   LDA $02
07:AB04   8   8   BNE $07:AB2A      ; A nonzero action takes the immediate release path.
07:AB06   8   8   INC $02           ; Make the following dispatch release the body.
07:AB08   8   8   LDA #$02
07:AB0A   8   8   STA $0000         ; Write the first request parameter.
07:AB0D   8   8   LDA #$2B
07:AB0F   8   8   STA $0001         ; Write the second request parameter.
07:AB12   8   8   LDA #$03
07:AB14   8   8   JSL $02D9C0       ; Request fragment selector three.
07:AB18   8   8   LDA #$04
07:AB1A   8   8   JSL $02D9C0       ; Request selector four.
07:AB1E   8   8   LDA #$05
07:AB20   8   8   JSL $02D9C0       ; Request selector five.
07:AB24   8   8   JSL $04D6E0       ; Request the blast independently of fragment capacity.
07:AB28   8   8   BRA $07:AB2E      ; Keep the slot until a later dispatch.
```

### 07:AB2A

Release without an item roll.

```asm
; Source    M   X   Instruction       Interpretation
07:AB2A   8   8   JSL $02D917       ; Clear the body and its optional placement link through the common release routine.
07:AB2E   8   8   RTS
```

### 07:AB2F

Test the negative half of the firing band.

```asm
; Source    M   X   Instruction       Interpretation
07:AB2F   8   8   PHP
07:AB30   8   8   SEP #$20
07:AB32   8   8   LDA $36
07:AB34   8   8   STA $37           ; Snapshot attempts before testing this row.
07:AB36   8   8   REP #$20
07:AB38  16   8   LDA $08
07:AB3A  16   8   SEC
07:AB3B  16   8   SBC $09E0         ; Compute body Y minus player Y.
07:AB3E  16   8   CLC
07:AB3F  16   8   ADC #$000C        ; Add 12 modulo 65536.
07:AB42  16   8   BPL $07:AB4B      ; Separate by the sign bit of the word difference.
07:AB44  16   8   CMP #$FFFF
07:AB47  16   8   BCC $07:AB54      ; Among negative results only $FFFF passes.
07:AB49  16   8   BRA $07:AB50      ; Accept minus one.
```

### 07:AB4B

Accept zero as the other firing row.

```asm
; Source    M   X   Instruction       Interpretation
07:AB4B  16   8   CMP #$0001
07:AB4E  16   8   BCS $07:AB54      ; Reject positive differences of one or more.
07:AB50  16   8   SEP #$20
07:AB52   8   8   INC $36           ; Increment attempts even on a consecutive matching row after reload.
07:AB54   8   8   PLP               ; Restore the saved widths.
```

### 07:AB55

Return from the height gate.

```asm
; Source    M   X   Instruction       Interpretation
07:AB55   8   8   RTS               ; The caller compares the new and saved counts.
```

### 07:AB56

Evaluate the half-open horizontal window.

```asm
; Source    M   X   Instruction       Interpretation
07:AB56   8   8   PHP
07:AB57   8   8   SEP #$20
07:AB59   8   8   LDY #$60          ; Use a radius of 96 integer pixels.
07:AB5B   8   8   JSL $02DA99       ; The helper compares unsigned player X minus body X plus 96 against 192.
07:AB5F   8   8   BCS $07:AB63      ; Carry set rejects the sample. The accepted interval is [-96,96).
07:AB61   8   8   INC $36           ; Increment the first horizontal attempt.
07:AB63   8   8   PLP               ; Restore status.
```

### 07:AB64

Return from the distance gate.

```asm
; Source    M   X   Instruction       Interpretation
07:AB64   8   8   RTS               ; The caller uses the counter instead of the restored flags.
```

### 07:AB65

Limit stored departure speeds.

```asm
; Source    M   X   Instruction       Interpretation
07:AB65   8   8   PHP
07:AB66   8   8   REP #$20
07:AB68  16   8   LDA $1C
07:AB6A  16   8   CMP #$0200
07:AB6D  16   8   BCC $07:AB74      ; The vertical comparison is unsigned.
07:AB6F  16   8   LDA #$0200
07:AB72  16   8   STA $1C           ; Cap upward speed at $0200.
07:AB74  16   8   LDA $39
07:AB76  16   8   AND #$00FF
07:AB79  16   8   BEQ $07:AB8B      ; The masked latch selects the left or right speed range.
07:AB7B  16   8   LDA $1A
07:AB7D  16   8   BMI $07:AB9B      ; A negative rightward speed becomes zero.
07:AB7F  16   8   CMP #$0200
07:AB82  16   8   BCC $07:AB9D      ; Keep nonnegative speeds below $0200.
07:AB84  16   8   LDA #$0200
07:AB87  16   8   STA $1A           ; Store the positive limit.
07:AB89  16   8   BRA $07:AB9D      ; Skip the leftward branch.
```

### 07:AB8B

Constrain leftward velocity.

```asm
; Source    M   X   Instruction       Interpretation
07:AB8B  16   8   LDA $1A
07:AB8D  16   8   BPL $07:AB9B      ; Nonnegative values take the zero clamp.
07:AB8F  16   8   CMP #$FE00
07:AB92  16   8   BCS $07:AB9D      ; Negative words $FE00..$FFFF already fit.
07:AB94  16   8   LDA #$FE00
07:AB97  16   8   STA $1A           ; Use -$0200 for a larger magnitude.
07:AB99  16   8   BRA $07:AB9D
```

### 07:AB9B

Prevent a reversal in the stored speed.

```asm
; Source    M   X   Instruction       Interpretation
07:AB9B  16   8   STZ $1A           ; Clear the horizontal speed word.
07:AB9D  16   8   PLP               ; Restore flags after both cap paths.
```

### 07:AB9E

Return from the cap.

```asm
; Source    M   X   Instruction       Interpretation
07:AB9E   8   8   RTS               ; The just-integrated displacement remains unchanged.
```

### 07:AB9F

Accelerate left when the latch is clear.

```asm
; Source    M   X   Instruction       Interpretation
07:AB9F   8   8   PHP
07:ABA0   8   8   SEP #$20
07:ABA2   8   8   LDA $39
07:ABA4   8   8   BNE $07:ABAC      ; A nonzero direction takes the positive X helper.
07:ABA6   8   8   JSL $02D736       ; Subtract the horizontal increment, add the upward increment and integrate.
07:ABAA   8   8   BRA $07:ABB0      ; Join the saved-status restore.
```

### 07:ABAC

Accelerate right.

```asm
; Source    M   X   Instruction       Interpretation
07:ABAC   8   8   JSL $02D753       ; Add both increments and integrate.
07:ABB0   8   8   PLP               ; Restore status.
```

### 07:ABB1

Return from forward acceleration.

```asm
; Source    M   X   Instruction       Interpretation
07:ABB1   8   8   RTS               ; The caller now reduces the horizontal increment.
```

### 07:ABB2

Brake a leftward departure.

```asm
; Source    M   X   Instruction       Interpretation
07:ABB2   8   8   PHP
07:ABB3   8   8   SEP #$20
07:ABB5   8   8   LDA $39
07:ABB7   8   8   BNE $07:ABBF      ; A set latch selects the other sign.
07:ABB9   8   8   JSL $02D753       ; Add horizontal acceleration to a negative speed.
07:ABBD   8   8   BRA $07:ABC3      ; Join the common restore.
```

### 07:ABBF

Brake a rightward departure.

```asm
; Source    M   X   Instruction       Interpretation
07:ABBF   8   8   JSL $02D736       ; Subtract the horizontal increment before integrating.
07:ABC3   8   8   PLP               ; Restore status.
```

### 07:ABC4

Return from braking.

```asm
; Source    M   X   Instruction       Interpretation
07:ABC4   8   8   RTS               ; Continue to the common cap.
```

### 07:ABC5

Substitute the terrain box only during the approach probe.

```asm
; Source    M   X   Instruction       Interpretation
07:ABC5   8   8   PHP
07:ABC6   8   8   REP #$20
07:ABC8  16   8   LDA #$BD51
07:ABCB  16   8   STA $20           ; Use bank $06 descriptor $BD51 temporarily.
07:ABCD  16   8   SEP #$20
07:ABCF   8   8   JSL $04C0F7       ; Resolve terrain before testing the result.
07:ABD3   8   8   LDA $2B
07:ABD5   8   8   BIT #$04
07:ABD7   8   8   BEQ $07:ABE3      ; Only bit 2 triggers reflection.
07:ABD9   8   8   REP #$20
07:ABDB  16   8   LDA $1C
07:ABDD  16   8   EOR #$FFFF
07:ABE0  16   8   INC A
07:ABE1  16   8   STA $1C           ; Store the two's complement of Y speed without a local sign check.
07:ABE3  16   8   REP #$20          ; Normalize A from either path.
07:ABE5  16   8   LDA #$BD47
07:ABE8  16   8   STA $20           ; Restore ordinary descriptor $BD47 before contact processing.
07:ABEA  16   8   PLP               ; Restore caller widths.
```

### 07:ABEB

Return to the approach.

```asm
; Source    M   X   Instruction       Interpretation
07:ABEB   8   8   RTS               ; The caller subsequently tests the corrected integer position.
```

### 07:ABEC

Request one missile slot.

```asm
; Source    M   X   Instruction       Interpretation
07:ABEC   8   8   PHP               ; Save the byte-width caller status.
07:ABED   8   8   JSL $02D8DE       ; Scan $1318..$14D8 in $40-byte steps for a zero header word. Returns byte A, word X and Z set on success.
```

### 07:ABF1

Populate projectile $08 without writing its fraction bytes.

```asm
; Source    M   X   Instruction       Interpretation
07:ABF1   8  16   BNE $07:AC32      ; Failure bypasses all child stores.
07:ABF3   8  16   REP #$31          ; Widen registers and clear carry for the Y offset.
07:ABF5  16  16   LDA $08
07:ABF7  16  16   ADC #$000A
07:ABFA  16  16   STA $0008,X       ; Set integer Y ten pixels below the owner.
07:ABFD  16  16   LDA $05
07:ABFF  16  16   STA $0005,X       ; Copy integer X.
07:AC02  16  16   TDC
07:AC03  16  16   STA $003E,X       ; Store the direct-page owner address at +$3E.
07:AC06  16  16   SEP #$20
07:AC08   8  16   LDA #$08
07:AC0A   8  16   STA $000A,X       ; Write projectile ID eight.
07:AC0D   8  16   INC $0000,X       ; Activate the chosen slot.
07:AC10   8  16   LDA $0B
07:AC12   8  16   STA $000B,X       ; Copy the complete placement byte.
07:AC15   8  16   LDA $35
07:AC17   8  16   STA $0035,X       ; Copy the separate turn-height choice.
07:AC1A   8  16   STZ $0001,X       ; Reset mode, action and nested state.
07:AC1D   8  16   STZ $0002,X
07:AC20   8  16   STZ $0003,X
07:AC23   8  16   LDA $16
07:AC25   8  16   STA $0016,X       ; Copy the assembly byte.
07:AC28   8  16   LDA $11
07:AC2A   8  16   STA $0011,X       ; Copy the live attributes including facing.
07:AC2D   8  16   LDA $18
07:AC2F   8  16   STA $0018,X       ; Copy the resource base byte.
07:AC32   8  16   PLP               ; Restore the saved byte indexes.
```

### 07:AC33

Rejoin either firing site.

```asm
; Source    M   X   Instruction       Interpretation
07:AC33   8   8   RTS               ; No allocator result is tested before the independent effect call.
```

### 07:AC34

Request the rotor once.

```asm
; Source    M   X   Instruction       Interpretation
07:AC34   8   8   PHP
07:AC35   8   8   JSL $02D859       ; Search the separate pool from $1818 in $20-byte steps for a zero header word. Returns byte A and word X, with Z set on success.
```

### 07:AC39

Link effect five to its owner.

```asm
; Source    M   X   Instruction       Interpretation
07:AC39   8  16   BNE $07:AC72      ; No slot skips all writes.
07:AC3B   8  16   REP #$30
07:AC3D  16  16   LDA $08
07:AC3F  16  16   STA $0008,X       ; Copy integer Y only.
07:AC42  16  16   LDA $05
07:AC44  16  16   STA $0005,X       ; Copy integer X only.
07:AC47  16  16   TDC
07:AC48  16  16   STA $001A,X       ; Save D at effect +$1A, distinct from the missile owner field.
07:AC4B  16  16   SEP #$20
07:AC4D   8  16   LDA #$05
07:AC4F   8  16   STA $000A,X       ; Assign effect five.
07:AC52   8  16   INC $0000,X       ; Activate the slot.
07:AC55   8  16   LDA $0B
07:AC57   8  16   STA $000B,X       ; Copy the subtype.
07:AC5A   8  16   STZ $0001,X       ; Start at mode zero with both local states clear.
07:AC5D   8  16   STZ $0002,X
07:AC60   8  16   STZ $0003,X
07:AC63   8  16   LDA $16
07:AC65   8  16   STA $0016,X       ; Copy the body assembly.
07:AC68   8  16   LDA $11
07:AC6A   8  16   STA $0011,X       ; Copy facing once.
07:AC6D   8  16   LDA $18
07:AC6F   8  16   STA $0018,X       ; Initialize the resource base.
07:AC72   8  16   PLP               ; Restore status.
```

### 07:AC73

Resume initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:AC73   8   8   RTS               ; The owner proceeds regardless of rotor allocation.
```

### 07:AC74

Try the stationary launch effect.

```asm
; Source    M   X   Instruction       Interpretation
07:AC74   8   8   PHP
07:AC75   8   8   SEP #$20
07:AC77   8   8   JSL $02D859       ; Use the effect allocator independently of projectile availability.
```

### 07:AC7B

Initialize effect $10 directly in mode one.

```asm
; Source    M   X   Instruction       Interpretation
07:AC7B   8  16   BNE $07:ACBF      ; Skip initialization on failure.
07:AC7D   8  16   REP #$10
07:AC7F   8  16   LDA #$10
07:AC81   8  16   STA $000A,X       ; Assign the generic effect ID.
07:AC84   8  16   INC $0000,X       ; Activate the slot.
07:AC87   8  16   STZ $0018,X       ; Clear the base byte.
07:AC8A   8  16   LDA #$01
07:AC8C   8  16   STA $0001,X       ; Bypass the generic mode-zero constructor.
07:AC8F   8  16   STZ $0002,X       ; Clear the action to use the stationary entry.
07:AC92   8  16   STZ $0003,X
07:AC95   8  16   LDA #$34
07:AC97   8  16   STA $0011,X       ; Set fixed attributes.
07:AC9A   8  16   LDA #$17
07:AC9C   8  16   STA $0016,X       ; Select assembly $17.
07:AC9F   8  16   LDA #$02
07:ACA1   8  16   STA $0012,X       ; Select submission index two.
07:ACA4   8  16   REP #$21
07:ACA6  16  16   LDA $08
07:ACA8  16  16   ADC #$000A
07:ACAB  16  16   STA $0008,X       ; Use body integer Y plus ten.
07:ACAE  16  16   LDA $05
07:ACB0  16  16   STA $0005,X       ; Use body integer X.
07:ACB3  16  16   PHD
07:ACB4  16  16   TXA
07:ACB5  16  16   TCD               ; Temporarily change D to the new effect.
07:ACB6  16  16   SEP #$30
07:ACB8   8   8   LDA #$00
07:ACBA   8   8   JSL $04B967       ; Select script zero on the effect itself.
07:ACBE   8   8   PLD               ; Restore the owner direct page.
07:ACBF   8   8   PLP               ; Restore byte widths.
```

### 07:ACC0

Return to the firing tail.

```asm
; Source    M   X   Instruction       Interpretation
07:ACC0   8   8   RTS               ; Reload is unconditional.
```

### 02:E15C

Read the actor definition with word arithmetic and byte fields.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30          ; Widen both register groups.
02:E15E  16  16   STZ $30
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF
02:E165  16  16   DEC A             ; Subtract one from the zero-extended ID.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Compute 5 * (ID - 1). ID $0D selects byte offset $003C.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Clear horizontal, vertical and acceleration words.
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Install mode two with byte A.
02:E17F   8  16   LDA $E290,X       ; Read two damage points from $06:E2CC.
02:E182   8  16   STA $26
02:E184   8  16   LDA $E291,X       ; Read five HP at $06:E2CD.
02:E187   8  16   STA $27
02:E189   8  16   LDA $E292,X       ; Read receiver three at $06:E2CE.
02:E18C   8  16   STA $28
02:E18E   8  16   LDA $E28E,X       ; Read assembly $16 at record start $06:E2CA.
02:E191   8  16   STA $16
02:E193   8  16   LDA $E28F,X       ; Resource ID four supplies the two WRAM lookup indexes.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Set base byte from $7F:8204.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Set attributes from $7F:8304.
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30          ; Return with both widths eight bits.
02:E1AB   8   8   RTL
```

### 00:DC59

Normal projectile pool traversal.

```asm
; Source    M   X   Instruction       Interpretation
00:DC59   8   8   REP #$20
00:DC5B  16   8   LDA #$1318        ; Begin at $1318.
00:DC5E  16   8   TCD
00:DC5F  16   8   SEP #$30
00:DC61   8   8   LDA $00
00:DC63   8   8   BEQ $00:DC68      ; Skip inactive records.
00:DC65   8   8   JSR $DCA9         ; Run the active record.
00:DC68   8   8   LDA $1F26
00:DC6B   8   8   BNE $00:DC96      ; A nonzero $1F26 selects an alternate continuation.
00:DC6D   8   8   REP #$21
00:DC6F  16   8   TDC
00:DC70  16   8   ADC #$0040        ; Step $40 bytes.
00:DC73  16   8   CMP #$1518
00:DC76  16   8   BCC $00:DC5E      ; Stop at exclusive $1518 after eight possible slots.
00:DC78  16   8   SEP #$30
00:DC7A   8   8   RTS
```

### 00:DCA9

Index the projectile veneer table.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA9   8   8   REP #$20
00:DCAB  16   8   LDA $05
00:DCAD  16   8   STA $22           ; Snapshot integer X.
00:DCAF  16   8   LDA $08
00:DCB1  16   8   STA $24           ; Snapshot integer Y.
00:DCB3  16   8   SEP #$20
00:DCB5   8   8   LDA #$80
00:DCB7   8   8   TRB $0E           ; Clear bit 7, retaining the low submission bit.
00:DCB9   8   8   LDA $0A
00:DCBB   8   8   ASL A             ; Double projectile ID eight.
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; Use bank-zero word $F8E8.
```

### 00:F961

Enter the Helit missile.

```asm
; Source    M   X   Instruction       Interpretation
00:F961   8   8   JSL $04EEF5       ; Transfer to bank four with the projectile direct page.
00:F965   8   8   RTS
```

### 04:EEF5

Dispatch six missile modes.

```asm
; Source    M   X   Instruction       Interpretation
04:EEF5   8   8   SEP #$30          ; Force byte widths.
04:EEF7   8   8   LDX $01
04:EEF9   8   8   JSR ($EEFD,X)     ; Use the even mode offset in the $EEFD table.
04:EEFC   8   8   RTL
```

### 04:EF09

Initialize without a movement step.

```asm
; Source    M   X   Instruction       Interpretation
04:EF09   8   8   LDA #$06
04:EF0B   8   8   STA $12           ; Choose submission index six.
04:EF0D   8   8   STZ $30
04:EF0F   8   8   LDA #$03
04:EF11   8   8   STA $28           ; Install receiver three.
04:EF13   8   8   LDA #$06
04:EF15   8   8   STA $27           ; Start with six HP.
04:EF17   8   8   LDA #$03
04:EF19   8   8   STA $26           ; Set contact damage three.
04:EF1B   8   8   LDA #$78
04:EF1D   8   8   STA $38           ; Start the lateral countdown at 120.
04:EF1F   8   8   LDA #$01
04:EF21   8   8   STA $2F           ; Set the field-interaction flag.
04:EF23   8   8   LDA $11
04:EF25   8   8   STA $10           ; Preserve inherited facing.
04:EF27   8   8   LDA #$02
04:EF29   8   8   JSL $04B967       ; Select script two.
04:EF2D   8   8   REP #$20
04:EF2F  16   8   LDA #$FF00
04:EF32  16   8   STA $1C           ; Store -$0100 for one pixel downward per descent update.
04:EF34  16   8   STZ $1A           ; Clear horizontal velocity.
04:EF36  16   8   STZ $1E
04:EF38  16   8   LDA #$D1EF
04:EF3B  16   8   STA $20           ; Use descriptor $06:D1EF.
04:EF3D  16   8   SEP #$20
04:EF3F   8   8   LDA #$02
04:EF41   8   8   STA $01           ; Set active mode.
04:EF43   8   8   STZ $02           ; Enter the turn test on the next call.
04:EF45   8   8   RTS
```

### 04:EF46

Handle interrupted mode six.

```asm
; Source    M   X   Instruction       Interpretation
04:EF46   8   8   LDA $33
04:EF48   8   8   BMI $04:EF4E      ; A negative response byte enters shared handling.
04:EF4A   8   8   DEC $30
04:EF4C   8   8   BNE $04:EF5E      ; While the timer remains nonzero, continue the ordinary pass.
04:EF4E   8   8   JSL $02DB3F       ; Run the shared response.
04:EF52   8   8   RTS
```

### 04:EF53

Return to active mode.

```asm
; Source    M   X   Instruction       Interpretation
04:EF53   8   8   LDA #$02
04:EF55   8   8   STA $01           ; Restore mode two.
04:EF57   8   8   BRA $04:EF5E      ; Continue the same pass.
```

### 04:EF59

Delegate drill stun.

```asm
; Source    M   X   Instruction       Interpretation
04:EF59   8   8   JSL $02DDF6       ; No normal missile action on this entry.
04:EF5D   8   8   RTS
```

### 04:EF5E

Apply camera and contact precedence after the action.

```asm
; Source    M   X   Instruction       Interpretation
04:EF5E   8   8   LDA $10
04:EF60   8   8   STA $11           ; Replace attributes from the cache.
04:EF62   8   8   LDX $02
04:EF64   8   8   JSR ($EF9A,X)     ; Call the action even when it will change mode.
04:EF67   8   8   JSL $04B94A       ; Advance animation before testing removal.
04:EF6B   8   8   JSL $02D58A       ; Check the larger 64-pixel margin.
04:EF6F   8   8   BCS $04:EF8B      ; Outside it, force silent release before either contact.
04:EF71   8   8   JSL $04CB74       ; Enter the weapon pass without a local recheck of mode four.
04:EF75   8   8   BEQ $04:EF7D      ; Zero proceeds to player contact.
04:EF77   8   8   BMI $04:EF93      ; A lethal result overwrites action with zero.
04:EF79   8   8   LDA #$0E
04:EF7B   8   8   TRB $11           ; Clear attribute mask $0E for other nonzero results.
04:EF7D   8   8   JSL $04CB31       ; Check player contact.
04:EF81   8   8   BNE $04:EF93      ; An accepted contact also selects destructive retirement.
04:EF83   8   8   JSL $02D636       ; Otherwise submit against the narrower 32-pixel margin.
04:EF87   8   8   LDA $0E
04:EF89   8   8   BNE $04:EF99      ; A nonzero result leaves the current mode and action untouched.
04:EF8B   8   8   LDA #$04
04:EF8D   8   8   STA $01           ; Select mode four.
04:EF8F   8   8   STA $02           ; Action four suppresses the explosion.
04:EF91   8   8   BRA $04:EF99      ; Return after the override.
```

### 04:EF93

Override any same-update turn on accepted contact.

```asm
; Source    M   X   Instruction       Interpretation
04:EF93   8   8   LDA #$04
04:EF95   8   8   STA $01           ; Set mode four.
04:EF97   8   8   STZ $02           ; Select the blast action even if the turn had already written two.
04:EF99   8   8   RTS
```

### 04:EF9E

Check the first turn threshold after descent and terrain.

```asm
; Source    M   X   Instruction       Interpretation
04:EF9E   8   8   REP #$20
04:EFA0  16   8   LDA $0B
04:EFA2  16   8   AND #$0080        ; Use only placement bit 7.
04:EFA5  16   8   BEQ $04:EFD0      ; Clear bypasses descent and immediately chooses the normal speed.
04:EFA7  16   8   JSL $02D78E       ; Integrate before the height sample.
04:EFAB  16   8   JSR $F015         ; The terrain helper restores M16. It can set mode four without ending this action.
04:EFAE  16   8   LDA $35
04:EFB0  16   8   AND #$00FF
04:EFB3  16   8   BNE $04:EFBE      ; Use the second threshold only when +$35 is nonzero.
04:EFB5  16   8   LDA $08
04:EFB7  16   8   CMP $09E0
04:EFBA  16   8   BCC $04:EFED      ; If the unsigned missile Y is less than player Y, keep the current action.
04:EFBC  16   8   BRA $04:EFD0      ; Equality turns.
```

### 04:EFBE

Turn the second horizontal missile earlier.

```asm
; Source    M   X   Instruction       Interpretation
04:EFBE  16   8   LDA $08
04:EFC0  16   8   CLC
04:EFC1  16   8   ADC #$0018        ; Add 24 to the integer missile Y as a word.
04:EFC4  16   8   CMP $09E0
04:EFC7  16   8   BCC $04:EFED      ; Wait if the adjusted Y is still below the player value.
04:EFC9  16   8   LDA #$FDC0
04:EFCC  16   8   STA $1A           ; Use -$0240 before the facing correction.
04:EFCE  16   8   BRA $04:EFD5      ; Join the horizontal transition.
```

### 04:EFD0

Write action two even if terrain already selected retirement.

```asm
; Source    M   X   Instruction       Interpretation
04:EFD0  16   8   LDA #$FDA0
04:EFD3  16   8   STA $1A           ; Store -$0260 on the ordinary path.
04:EFD5  16   8   STZ $1C           ; Clear both vertical velocity bytes.
04:EFD7  16   8   SEP #$20
04:EFD9   8   8   LDA #$02
04:EFDB   8   8   STA $02           ; Store action two without writing mode. A preceding $04/$00 becomes $04/$02.
04:EFDD   8   8   LDA $11
04:EFDF   8   8   BIT #$40
04:EFE1   8   8   BEQ $04:EFED      ; A clear facing bit keeps the negative sign.
04:EFE3   8   8   REP #$20
04:EFE5  16   8   LDA $1A
04:EFE7  16   8   EOR #$FFFF
04:EFEA  16   8   INC A
04:EFEB  16   8   STA $1A           ; Negate for rightward travel.
04:EFED  16   8   SEP #$20          ; Normalize M on paths arriving in either width.
04:EFEF   8   8   RTS
```

### 04:EFF0

Count lateral updates before displacement.

```asm
; Source    M   X   Instruction       Interpretation
04:EFF0   8   8   DEC $38
04:EFF2   8   8   BEQ $04:EFFD      ; Tick 120 selects retirement with no motion.
04:EFF4   8   8   JSL $02D78E       ; Integrate on the other 119 updates.
04:EFF8   8   8   JSR $F015         ; This caller enters the same terrain helper with byte A.
04:EFFB   8   8   BRA $04:F003      ; No turn store follows a lateral terrain hit.
```

### 04:EFFD

Select natural expiry.

```asm
; Source    M   X   Instruction       Interpretation
04:EFFD   8   8   LDA #$04
04:EFFF   8   8   STA $01           ; Write mode four.
04:F001   8   8   STZ $02           ; Write action zero, subject to the later camera checks.
04:F003   8   8   RTS
```

### 04:F004

Request an explosion only for retirement action zero.

```asm
; Source    M   X   Instruction       Interpretation
04:F004   8   8   LDA $02
04:F006   8   8   BNE $04:F010      ; Every nonzero action skips the blast, including two from a coincident terrain hit and turn.
04:F008   8   8   JSL $04D6E0       ; Request one explosion.
04:F00C   8   8   INC $02           ; Advance the action to one.
04:F00E   8   8   BRA $04:F014      ; Keep the slot for the next dispatch.
```

### 04:F010

Release the projectile.

```asm
; Source    M   X   Instruction       Interpretation
04:F010   8   8   JSL $02D933       ; Free immediately for any nonzero retirement action.
04:F014   8   8   RTS
```

### 04:F015

Test all four low terrain flags under byte A.

```asm
; Source    M   X   Instruction       Interpretation
04:F015  16   8   PHP               ; Save the caller status. Descent enters with M16 and lateral motion with M8.
04:F016  16   8   SEP #$20
04:F018   8   8   JSL $04C0F7       ; Resolve terrain before examining the result.
04:F01C   8   8   LDA $2B
04:F01E   8   8   BIT #$0C
04:F020   8   8   BNE $04:F026      ; Either vertical flag requests impact.
04:F022   8   8   BIT #$03
04:F024   8   8   BEQ $04:F02C      ; Without any horizontal or vertical flag preserve the state.
04:F026   8   8   LDA #$04
04:F028   8   8   STA $01           ; Set mode four.
04:F02A   8   8   STZ $02           ; Set action zero before returning to the caller.
04:F02C   8   8   PLP               ; Restore the original widths.
```

### 04:F02D

Resume the calling action.

```asm
; Source    M   X   Instruction       Interpretation
04:F02D  16   8   RTS               ; RTS is width independent. Descent resumes with M16 and still checks the turn threshold.
```

### 00:DB07

Traverse the ordinary effect slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818        ; Begin at $1818.
00:DB0C  16   8   TCD
00:DB0D  16   8   SEP #$30
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; Skip a zero active byte.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Clear the high submission bit.
00:DB17   8   8   LDA $0A
00:DB19   8   8   ASL A             ; Double the effect ID.
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; Call through the bank-zero word table at $F527.
00:DB1E   8   8   REP #$21
00:DB20  16   8   TDC
00:DB21  16   8   ADC #$0020        ; Step $20 bytes.
00:DB24  16   8   CMP #$1D18
00:DB27  16   8   BCC $00:DB0C      ; Exclusive end $1D18 gives forty slots.
00:DB29  16   8   SEP #$30
00:DB2B   8   8   RTS
```

### 00:F5C8

Enter the rotor effect.

```asm
; Source    M   X   Instruction       Interpretation
00:F5C8   8   8   JSL $02F07C       ; Effect five uses its own bank-two handler.
00:F5CC   8   8   RTS
```

### 02:F07C

Select rotor initialization, tracking or removal.

```asm
; Source    M   X   Instruction       Interpretation
02:F07C   8   8   SEP #$30          ; Normalize widths.
02:F07E   8   8   LDX $01
02:F080   8   8   JMP ($F083,X)     ; Use three word entries at $F083.
```

### 02:F089

Initialize the independently advancing rotor.

```asm
; Source    M   X   Instruction       Interpretation
02:F089   8   8   LDA #$02
02:F08B   8   8   STA $12           ; Use submission index two.
02:F08D   8   8   LDA #$01
02:F08F   8   8   JSL $04B967       ; Select script one.
02:F093   8   8   LDA #$02
02:F095   8   8   STA $01           ; Enter owner tracking.
02:F097   8   8   JML $02D636       ; Submit directly without an animation advance here.
```

### 02:F09B

Track the linked body before checking its mode.

```asm
; Source    M   X   Instruction       Interpretation
02:F09B   8   8   REP #$30
02:F09D  16  16   LDX $1A           ; Read the saved owner word into X.
02:F09F  16  16   LDA $0008,X
02:F0A2  16  16   STA $08           ; Copy integer Y.
02:F0A4  16  16   LDA $0005,X
02:F0A7  16  16   STA $05           ; Copy integer X, retaining fractions and original attributes.
02:F0A9  16  16   SEP #$20
02:F0AB   8  16   LDA $0000,X
02:F0AE   8  16   BEQ $02:F0C5      ; A zero owner header releases immediately after the copies.
02:F0B0   8  16   LDA $0001,X
02:F0B3   8  16   CMP #$04
02:F0B5   8  16   BNE $02:F0BB      ; Only mode four marks the rotor for later retirement.
02:F0B7   8  16   LDA #$04
02:F0B9   8  16   STA $01           ; Set mode four but continue this dispatch.
02:F0BB   8  16   SEP #$10
02:F0BD   8   8   JSL $04B94A       ; Advance the last pose even on that transition.
02:F0C1   8   8   JML $02D636       ; Submit once more.
```

### 02:F0C5

Release the rotor.

```asm
; Source    M   X   Instruction       Interpretation
02:F0C5   8   8   JML $02D928       ; Long jump from mode four or an absent owner. The latter has X16. The jump has fixed width.
```

### 00:F5FF

Enter the independent launch effect.

```asm
; Source    M   X   Instruction       Interpretation
00:F5FF   8   8   JSL $02F263       ; Effect $10 reaches the generic handler in bank two.
00:F603   8   8   RTS
```

### 02:F263

Skip the generic constructor.

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01
02:F265   8   8   BNE $02:F2A7      ; Helit already wrote mode one, so this path jumps to action dispatch.
```

### 02:F2A7

Select the stationary action.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02
02:F2A9   8   8   JMP ($F2AC,X)     ; Action zero reads the first word at $F2AC.
```

### 02:F2CE

Release on the effect terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
02:F2CE   8   8   LDA $0F
02:F2D0   8   8   BPL $02:F2D6      ; A clear bit 7 keeps the effect active.
02:F2D2   8   8   JML $02D928       ; A set bit 7 releases the effect immediately.
```

### 02:F2D6

Advance without following an owner.

```asm
; Source    M   X   Instruction       Interpretation
02:F2D6   8   8   JSL $04B94A       ; Advance the independent script.
02:F2DA   8   8   JML $02D636       ; Submit without applying a movement step.
```

### 02:D917

Clear the optional body placement link and the local slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10
02:D91B   8  16   LDX $0C           ; Fetch the placement word from +$0C.
02:D91D   8  16   BEQ $02:D928      ; Zero skips the external clear.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Set DBR to $7E temporarily.
02:D924   8  16   STZ $0000,X       ; Zero the pointed byte.
02:D927   8  16   PLB
02:D928   8  16   REP #$20          ; Common slot release also reached directly by effects with either index width.
02:D92A  16  16   STZ $00           ; Clear the active and mode bytes together.
02:D92C  16  16   STZ $02           ; Clear action and nested state.
02:D92E  16  16   STZ $0E           ; Clear submission and flags.
02:D930  16  16   SEP #$20
02:D932   8  16   RTL
```

### 02:D933

Clear the projectile slot without erasing its coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear the header word.
02:D937  16   8   STZ $02           ; Clear both state bytes.
02:D939  16   8   STZ $0E           ; Clear the submission word.
02:D93B  16   8   STZ $2C           ; Clear the additional word at +$2C. Fraction bytes +$04 and +$07 are preserved.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X3-Helit.md`
- `docs/enemies/native/projectile-source.json`
- `docs/enemies/native/x3-weapon-scan.md`
- `XSharp.Enemies.X3/Enemies/Functional/Helit.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HelitRotor.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3ProjectileSlots.cs`
- `XSharp.Tests/X3HelitReviewTests.cs`
- `tests/XSharp.LevelSmoke/LevelAnimationSmoke.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `tools/parity/test_native_event_handlers.py`
- `docs/levels/native-stage-variants.md`
- `docs/enemies/native/review/X3-WildTank.md`
- `docs/bosses/review/X3-VoltCatfish.md`
- `docs/parity/native-code/x3/x3-event-0c.md`
- `docs/parity/native-code/x3/x3-event-20.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/02.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/06.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel`

## Open questions

- Static analysis. The directory at $3C:CE4B supplies one word per stream. The 15 raw streams were parsed by block using seven-byte records and compared to events/native.json and the alternate events/vile-alive.json for stream 14. All matching ID, type, subtype, coordinates, flags and match fields agree. The first Helit records in decimal streams 1, 2, 6, 11 and 14 are $3C:D2E6, $3C:D528, $3C:E4E6, $3C:F739 and $3C:FDA4 respectively. Stage 2 index 3 is (720,816), matching the packaged smoke setup. The counts describe the two alternative routes separately. No emulator or game was run.
- The high-bit variants in X3HelitReviewTests use an explicitly supplied $80 or $83. They establish a test setup, not a direct stage spawn. A targeted check of 51 JSL $02:D8A7 byte-pattern matches found no immediate ID $0D store in the nearby actor initialization sequences. Two literal ID $0D stores use different pools. $07:D2D3 follows projectile allocation at $07:D2CA, and $13:F211 follows effect allocation at $13:F1FB. Neither initializes the Helit body. The stage helper at $03:C84F reads an ID table at $06:E02B whose first sixteen bytes do not contain $0D. The actor copy at $07:F86D assigns subtype one. These checks cannot exclude every indirect factory, scripted table such as the writer at $04:BAE4 or external mutation after placement. No route enabling the descending missile was verified.
- With native slots, HelitMissile.CheckTerrainContact calls Impact, which sets pendingExplosion. The subsequent turn sets lateral but leaves pendingExplosion true. ThinkOriginalControl also skips the weapon and player pass while pending. The original reaches $04:EF71 and $04:EF7D after a terrain flag if the outer camera check passes. A contact can still set $04/$00 at $04:EF93. These are conditional code differences. A live collision and its corrected Y were not measured.
- A focused test can place an in-window descending missile on a floor with no player overlap or shots. For first and second launch, compare corrected missile Y plus 0 or 24 against player Y, first one below and then equal. Observe mode, action, explosion request and slot occupancy over the next two updates. Repeat with a simultaneous accepted contact and with X at camera left plus 288.
- The body negates stored vertical speed on floor bit 2 alone. Helit.MoveApproach also requires vy < 0. Whether the resolver can report that bit while rising remains unproven. The original copies the whole subtype while the managed placement retains its high bit for approach. No other subtype bit is tested by the reviewed missile path.
- The projectile catalog records an older implementation boundary. The present C# files contain active body, missile and rotor logic. This review does not validate the external effect scheduler, precise terrain snaps, shared damage or stun resolution, or rendering.
