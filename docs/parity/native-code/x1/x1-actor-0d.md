# X1 — Rush Roader terrain response, turns and damage zones

X1 USA 1.0. BaseEngine maps selector $0D to RushRoader, consistent with the ROM combat values and the movement constants. Two nested dispatch levels control chase, braking, air recovery, a persistent damage response and wall rebound. The ROM uses separate attack tests for two body regions. An accepted nonlethal response in the first region selects mode $08 before the second test. No damage-above-two comparison appears in that branch. The seven-byte default streams reached from $85:82C2 give these decimal tuples of stage, stream index, ID, parameter, X and Y. (6,48,13,2,3910,884), (6,51,13,0,4140,946), (6,55,13,2,4488,1186), (6,64,13,0,4889,1072), (6,65,13,2,5107,925), (6,68,13,0,5456,1085), (6,75,13,2,5654,1182), (11,33,13,2,1216,692).

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Rush Roader direct page | +$01 | 1 | Primary phase. Common initialization enters 2 and zero remaining HP selects 4. | `88:8F2A`, `88:8F42`, `88:8FCD`, `88:9008` |
| Rush Roader direct page | +$02 | 1 | Even movement offset. Values 0, 2, 4, 6, 8 and 10 select chase, brake, launch, fall, persistent response and wall rebound. | `88:8F91`, `88:8FD1`, `88:92E3`, `88:92EA`, `88:92F1`, `88:92F8`, `88:92FF`, `88:9306` |
| Rush Roader direct page | +$03 | 1 | Substate offset in modes 0, 2 and 8. Modes 4, 6 and 10 instead test a single initialization byte. | `88:901D`, `88:90FB`, `88:918E`, `88:91D0`, `88:91FB`, `88:927B` |
| Rush Roader direct page | +$05 | 2 | Integer world X used for the initial facing choice and later comparison against player X at $0BAD. | `88:8F6F`, `88:90DB` |
| Rush Roader direct page | +$0B | 1 | Subtype copied from event byte 4. Across seven stage $06 rows and one stage $0B row, only 0 and 2 occur. Initialization tests zero versus nonzero. | `88:8F4C`, `88:8F4E` |
| Rush Roader direct page | +$0F | 1 | Animation flags. Braking advances only when zero in substate 2. Substate 4 flips heading on bit 7. Mode 8 copies bit 6 each grounded movement update. | `88:916D`, `88:9176`, `88:925C` |
| Rush Roader direct page | +$11 | 1 | Presentation flags. The common tail retains bits 0 through 5 and merges the heading. Response paths clear bits 1 through 3. | `88:8F33`, `88:8F39`, `88:8FC9`, `88:8FF4`, `88:8FFE` |
| Rush Roader direct page | +$18 | 1 | Initial placement byte set to zero or eight from the subtype, overriding the common setup. | `88:8F52` |
| Rush Roader direct page | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. Motion adds it to X. The cap depends on terrain class. | `88:8F81`, `88:909A`, `88:9125`, `88:926E`, `88:928F`, `88:937A` |
| Rush Roader direct page | +$1C | 2 | Signed upward velocity in 1/256 pixel units. The integration service subtracts it from Y. The two bounce modes use different landing rules. | `88:919D`, `88:91B9`, `88:9294`, `88:92C7` |
| Rush Roader direct page | +$1E | 1 | Vertical acceleration magnitude, subtracted from upward speed before movement. Air states use 64. | `88:9036`, `88:91A5`, `88:91E0`, `88:9220`, `88:929C` |
| Rush Roader direct page | +$1F | 1 | Horizontal acceleration magnitude, first sampled from the six-byte class table. Braking loads eight. | `88:9034`, `88:912D`, `88:91A1`, `88:92BC` |
| Rush Roader direct page | +$20 | 2 | Current bank $86 collision descriptor. Contact uses $C8A3, first weapon zone $C8A7, second weapon zone $C8AB. Terrain collision sees the last selected descriptor. | `88:8FAA`, `88:8FB9`, `88:8FEE`, `88:900C` |
| Rush Roader direct page | +$26 | 1 | Base contact damage 2 before player protection. | `88:8F62`, `88:8FAC` |
| Rush Roader direct page | +$27 | 1 | Initial HP 6. Lethality checks mask off bit 7. | `88:8F66`, `88:8FC1`, `88:9000` |
| Rush Roader direct page | +$29 | 1 | Signed forward probe X offset of +32 or -32 pixels. | `88:9313`, `88:9319` |
| Rush Roader direct page | +$2A | 1 | Probe Y offset in pixels, tried in order 16, 32 and 48 below the actor. | `88:9317`, `88:9323`, `88:932F` |
| Rush Roader direct page | +$2B | 1 | Terrain contacts. Mask $04 gates grounded movement and mask $03 checks either side. Motion reads these before the current dispatch rebuilds collision. | `88:8F5C`, `88:8FD6`, `88:904D`, `88:9056`, `88:90BB`, `88:900C` |
| Rush Roader direct page | +$2E | 1 | Material byte. $84:9AAB returns 0 for 1-2, 1 for 3-4, 2 for 5-8, 3 for 9-12 and 4 for zero and 13-127. Higher bytes depend on sign-bit comparisons. | `88:8FDC`, `88:906F`, `88:90C6` |
| Rush Roader direct page | +$2F | 1 | Seeded to 0 or 8. Some launches decrement it without checking for zero. Airborne mode 8 writes 2. Landing paths clear it. | `88:8F54`, `88:9194`, `88:91E2`, `88:9226`, `88:9239`, `88:9281` |
| Rush Roader direct page | +$33 | 1 | Special terrain latch. Classes 1 and 3 can set it to 3. Raw class 4 with this latch requests a terrain launch. | `88:906B`, `88:90C2`, `88:9366`, `88:938D`, `88:9399` |
| Rush Roader direct page | +$34 | 1 | Current adjusted class. A word clear at +$33 in the cruise helper also zeros this byte. | `88:933D`, `88:936E`, `88:937E`, `88:9387` |
| Rush Roader direct page | +$35 | 1 | Previously saved adjusted class, initially $FF. The ordinary cruise branch can save zero because of the overlapping clear. | `88:9048`, `88:933F`, `88:9380`, `88:9389`, `88:93A1` |
| Rush Roader direct page | +$36 | 1 | Suppress first weapon zone once mode 8 initializes. Word BIT at this offset inspects direction bit 6 of the adjacent byte through V. | `88:8F5E`, `88:8FB0`, `88:920C`, `88:9267` |
| Rush Roader direct page | +$37 | 1 | Direction mask $40 for positive X and zero for negative X. | `88:8F75`, `88:8F37`, `88:917E`, `88:920A`, `88:9260` |
| Bank $86 terrain motion data | $C8B5 + 2 * class | 2 | Unsigned speed magnitudes 576, 320, 512, 384, 448 and 448 in 1/256 pixel units. Direction determines the sign. | `88:9085`, `88:934E` |
| Bank $86 terrain motion data | $C8C1 + class | 1 | Acceleration magnitudes 32, 16, 32, 16, 16 and 16. The direction helper returns one of six indices. | `88:9031`, `88:9034` |
| Bank $86 terrain motion data | $C8C7 + class | 1 | For indices 0 through 3 the sign flags are set, clear, set and clear. Only nonnegative flags on the cruise change path install animation 3. | `88:935B`, `88:935E` |
| Bank $86 collision records | $C8A3, $C8A7, $C8AB | 4 | Each initial four-byte record stores signed X and Y offsets and unsigned half-extents. Respectively (0,2,14,14), (0,8,16,6) and (2,0,14,14). The last region matches the managed HITBOX dimensions. | `88:8FAA`, `88:8FB9`, `88:8FEE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F90D` | `08 FA` | `80` | `80:FA08` | `80:D55A` | Selector $0D in the two-byte X1 enemy directory. |
| `80:FA09` | `2A 8F 88` | encoded | `88:8F2A` | `80:FA08` | Controller for all eight type 3 selector $0D markers. |
| `88:8F3C` | `42 8F` | `88` | `88:8F42` | `88:8F2C` | Offset $00 initializes the actor. |
| `88:8F3E` | `91 8F` | `88` | `88:8F91` | `88:8F2C` | Offset $02 runs movement and contact. |
| `88:8F40` | `D4 92` | `88` | `88:92D4` | `88:8F2C` | Offset $04 runs death and rearm. |
| `88:9011` | `1D 90` | `88` | `88:901D` | `88:8F93` | Offset $00 runs the chase table. |
| `88:9013` | `FB 90` | `88` | `88:90FB` | `88:8F93` | Offset $02 brakes and turns. |
| `88:9015` | `8E 91` | `88` | `88:918E` | `88:8F93` | Offset $04 launches with diminishing vertical speed. |
| `88:9017` | `D0 91` | `88` | `88:91D0` | `88:8F93` | Offset $06 falls from rest. |
| `88:9019` | `FB 91` | `88` | `88:91FB` | `88:8F93` | Offset $08 handles the persistent damage response. |
| `88:901B` | `7B 92` | `88` | `88:927B` | `88:8F93` | Offset $0A rebounds after a cruising side contact. |
| `88:9022` | `28 90` | `88` | `88:9028` | `88:901F` | Offset $00 seeds acceleration. |
| `88:9024` | `4D 90` | `88` | `88:904D` | `88:901F` | Offset $02 accelerates until the cap. |
| `88:9026` | `B2 90` | `88` | `88:90B2` | `88:901F` | Offset $04 cruises and checks player direction. |
| `88:9100` | `06 91` | `88` | `88:9106` | `88:90FD` | Offset $00 limits initial speed. |
| `88:9102` | `38 91` | `88` | `88:9138` | `88:90FD` | Offset $02 brakes while grounded. |
| `88:9104` | `76 91` | `88` | `88:9176` | `88:90FD` | Offset $04 waits for a turn animation flag. |
| `88:9200` | `06 92` | `88` | `88:9206` | `88:91FD` | Offset $00 begins the response. |
| `88:9202` | `2F 92` | `88` | `88:922F` | `88:91FD` | Offset $02 waits for ground. |
| `88:9204` | `41 92` | `88` | `88:9241` | `88:91FD` | Offset $04 uses animation bit 6 for heading. |
| `88:8F30` | `CA 8F 84` | encoded | `84:8FCA` | `88:8F2F` | Process the shared presentation request after the phase. The retirement path can leave 16-bit indexes. This call saves status and the following byte operations do not depend on X width. |
| `88:8F43` | `7D 82 82` | encoded | `82:827D` | `88:8F42` | The common initializer sets phase 2, damage selector 3 and clears +$30 and words +$1A through +$1E. Bank $86 is the assumed DB for absolute ROM tables. |
| `88:8F8D` | `07 8F 84` | encoded | `84:8F07` | `88:8F8C` | Install animation 0. The first chase substate will clear the speed after using its sign. |
| `88:8F97` | `B4 80 82` | encoded | `82:80B4` | `88:8F96` | Update the submission flag before testing contacts. |
| `88:8F9B` | `6E 80 82` | encoded | `82:806E` | `88:8F9A` | Test X in [scroll X - 64, scroll X + 320) and Y in [scroll Y - 64, scroll Y + 288). |
| `88:8FA1` | `87 83 82` | encoded | `82:8387` | `88:8FA0` | Rearm the linked event and release the actor when outside. |
| `88:8FAD` | `03 9B 84` | encoded | `84:9B03` | `88:8FAC` | Run contact handling. The ordinary and hit exits restore byte indexes. |
| `88:8FBC` | `43 9B 84` | encoded | `84:9B43` | `88:8FBB` | Scan player weapons. The service returns byte A and indexes, with Z indicating a zero response. |
| `88:8FE7` | `F6 92` | `88` | `88:92F6` | `88:8FE6` | Reset substate and return through the mode 8 entry helper. |
| `88:8FF7` | `43 9B 84` | encoded | `84:9B43` | `88:8FF6` | Run the second weapon scan. |
| `88:900D` | `BE 91 84` | encoded | `84:91BE` | `88:900C` | Run terrain collision even after selecting death. It rebuilds +$2B for later movement. |
| `88:902D` | `CD 9A 84` | encoded | `84:9ACD` | `88:902C` | For classes 0-3, $84:9ACD keeps the index for negative velocity and maps positive motion through $86:BB9A (1,0,3,2). Raw class 4 gives 5 for negative and 4 for positive motion. At rest bit 6 of +$11 chooses the direction. |
| `88:9043` | `07 8F 84` | encoded | `84:8F07` | `88:9042` | Install animation 0. |
| `88:904B` | `83 93` | `88` | `88:9383` | `88:904A` | Tail-call the terrain change helper. |
| `88:9054` | `EF 92` | `88` | `88:92EF` | `88:9053` | No floor selects mode 6. |
| `88:905B` | `FD 92` | `88` | `88:92FD` | `88:905A` | A side hit at this speed selects braking, unlike cruising. |
| `88:9062` | `74 81 82` | encoded | `82:8174` | `88:9061` | Subtract the acceleration at +$1F and integrate. |
| `88:9068` | `95 81 82` | encoded | `82:8195` | `88:9067` | Add horizontal acceleration and integrate. |
| `88:9070` | `AB 9A 84` | encoded | `84:9AAB` | `88:906F` | Read the raw terrain class. |
| `88:9078` | `E8 92` | `88` | `88:92E8` | `88:9077` | Enter mode 4. |
| `88:907B` | `83 93` | `88` | `88:9383` | `88:907A` | Refresh the terrain animation latch on class change. |
| `88:907E` | `CD 9A 84` | encoded | `84:9ACD` | `88:907D` | Read the direction-adjusted class, then double it for the word table. |
| `88:90A6` | `0B 93` | `88` | `88:930B` | `88:90A5` | Sample up to three depths ahead. |
| `88:90AB` | `FD 92` | `88` | `88:92FD` | `88:90AA` | All three zero results start braking. |
| `88:90AE` | `EA 8E 84` | encoded | `84:8EEA` | `88:90AD` | Advance the existing animation. |
| `88:90B9` | `EF 92` | `88` | `88:92EF` | `88:90B8` | Enter mode 6 if unsupported. |
| `88:90C0` | `04 93` | `88` | `88:9304` | `88:90BF` | On either side bit select mode $0A instead of braking. |
| `88:90C7` | `AB 9A 84` | encoded | `84:9AAB` | `88:90C6` | Classify raw terrain. |
| `88:90CF` | `E8 92` | `88` | `88:92E8` | `88:90CE` | Enter mode 4. |
| `88:90D2` | `38 93` | `88` | `88:9338` | `88:90D1` | Refresh the terrain-dependent cruise speed. |
| `88:90E8` | `FD 92` | `88` | `88:92FD` | `88:90E7` | Matching the reverse-facing test starts braking. |
| `88:90EB` | `0B 93` | `88` | `88:930B` | `88:90EA` | Probe terrain at three possible depths. |
| `88:90F0` | `FD 92` | `88` | `88:92FD` | `88:90EF` | No support selects braking. |
| `88:90F3` | `3E 82 82` | encoded | `82:823E` | `88:90F2` | Integrate X only, using signed +$1A. |
| `88:90F7` | `EA 8E 84` | encoded | `84:8EEA` | `88:90F6` | Advance animation. |
| `88:9134` | `07 8F 84` | encoded | `84:8F07` | `88:9133` | Start animation 1 while retaining the old heading. |
| `88:913F` | `EF 92` | `88` | `88:92EF` | `88:913E` | An unsupported actor switches to falling. |
| `88:914A` | `74 81 82` | encoded | `82:8174` | `88:9149` | Subtract eight and integrate. |
| `88:9150` | `95 81 82` | encoded | `82:8195` | `88:914F` | Add eight when facing left. |
| `88:9172` | `EA 8E 84` | encoded | `84:8EEA` | `88:9171` | Only advance for a zero flag byte. |
| `88:9183` | `07 8F 84` | encoded | `84:8F07` | `88:9182` | Restore animation 0. |
| `88:9187` | `E3 92` | `88` | `88:92E3` | `88:9186` | Reset movement mode and substate. |
| `88:918A` | `EA 8E 84` | encoded | `84:8EEA` | `88:9189` | Advance the animation when its sign bit is clear. |
| `88:91C5` | `E3 92` | `88` | `88:92E3` | `88:91C4` | Below that threshold reset to chase after clearing +$2F. |
| `88:91C8` | `74 81 82` | encoded | `82:8174` | `88:91C7` | Subtract vertical acceleration from the upward velocity, then subtract velocity from world Y. |
| `88:91CC` | `EA 8E 84` | encoded | `84:8EEA` | `88:91CB` | Advance animation. |
| `88:91F0` | `E3 92` | `88` | `88:92E3` | `88:91EF` | Clear +$2F and return to chase when grounded. |
| `88:91F3` | `74 81 82` | encoded | `82:8174` | `88:91F2` | Integrate vertical acceleration. |
| `88:91F7` | `EA 8E 84` | encoded | `84:8EEA` | `88:91F6` | Advance animation. |
| `88:922B` | `07 8F 84` | encoded | `84:8F07` | `88:922A` | Select animation 2. |
| `88:923D` | `74 81 82` | encoded | `82:8174` | `88:923C` | Apply gravity and return. |
| `88:9273` | `3E 82 82` | encoded | `82:823E` | `88:9272` | Move horizontally without vertical integration. |
| `88:9277` | `EA 8E 84` | encoded | `84:8EEA` | `88:9276` | Advance animation after the direction test. |
| `88:92C1` | `E3 92` | `88` | `88:92E3` | `88:92C0` | Clear +$2F and reset to chase. |
| `88:92CC` | `74 81 82` | encoded | `82:8174` | `88:92CB` | Subtract a further 64 from upward velocity through the normal acceleration path. |
| `88:92D0` | `EA 8E 84` | encoded | `84:8EEA` | `88:92CF` | Advance animation after motion. |
| `88:92D7` | `7F A3 84` | encoded | `84:A37F` | `88:92D6` | Request the shared drop service with A zero. |
| `88:92DB` | `AB A4 84` | encoded | `84:A4AB` | `88:92DA` | Request the small explosion at the current position. |
| `88:92DF` | `87 83 82` | encoded | `82:8387` | `88:92DE` | Release the actor and rearm its linked placement. |
| `88:931A` | `A0 90 84` | encoded | `84:90A0` | `88:9319` | Read the terrain material byte at the offset. |
| `88:9326` | `A0 90 84` | encoded | `84:90A0` | `88:9325` | Retry 32 pixels below. |
| `88:9332` | `A0 90 84` | encoded | `84:90A0` | `88:9331` | Last chance at 48 pixels below. |
| `88:9339` | `CD 9A 84` | encoded | `84:9ACD` | `88:9338` | Get the adjusted class from the terrain helper. |
| `88:9369` | `07 8F 84` | encoded | `84:8F07` | `88:9368` | Install animation 3. |
| `88:9384` | `CD 9A 84` | encoded | `84:9ACD` | `88:9383` | Obtain the adjusted class. |
| `88:939C` | `07 8F 84` | encoded | `84:8F07` | `88:939B` | Select animation 3. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D550

Resolve the enemy directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; The ordinary slot loop uses byte indexes. Restore byte A before dispatch.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; Read the ID from the current 64-byte enemy slot.
80:D558   8   8   ASL A             ; Double $0D to $1A. ASL clears carry for this ID, relevant to the rebound entry.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Jump through the program-bank word at $F8F3 + $1A.
```

### 80:FA08

Rush Roader bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA08   8   8   JSL $888F2A       ; Long-call the bank $88 controller with the enemy direct page intact.
80:FA0C   8   8   RTS               ; Return to the pool loop. RTS has no width-dependent operand.
```

### 88:8F2A

Run the phase and reapply orientation.

```asm
; Source    M   X   Instruction       Interpretation
88:8F2A   8   8   LDX $01
88:8F2C   8   8   JSR ($8F3C,X)     ; Phase is an even byte offset in the bank $88 table.
88:8F2F   8   8   JSL $848FCA       ; Process the shared presentation request after the phase. The retirement path can leave 16-bit indexes. This call saves status and the following byte operations do not depend on X width.
88:8F33   8   8   LDA $11
88:8F35   8   8   AND #$3F          ; Keep only the low six bits of the existing flags.
88:8F37   8   8   ORA $37
88:8F39   8   8   STA $11           ; Merge the local direction after the phase, including a phase that just changed or released the slot.
88:8F3B   8   8   RTL
```

### 88:8F42

Initialize combat, subtype and facing.

```asm
; Source    M   X   Instruction       Interpretation
88:8F42   8   8   JSL $82827D       ; The common initializer sets phase 2, damage selector 3 and clears +$30 and words +$1A through +$1E. Bank $86 is the assumed DB for absolute ROM tables.
88:8F46   8   8   LDA #$07
88:8F48   8   8   STA $10           ; Set local resource index $07.
88:8F4A   8   8   LDA #$00
88:8F4C   8   8   LDX $0B
88:8F4E   8   8   BEQ $88:8F52      ; Parameter zero selects 0. Any nonzero value selects 8.
88:8F50   8   8   LDA #$08
88:8F52   8   8   STA $18
88:8F54   8   8   STA $2F           ; Seed both +$18 and +$2F with this value.
88:8F56   8   8   LDA #$04
88:8F58   8   8   STA $12           ; Choose presentation priority offset 4.
88:8F5A   8   8   STZ $33
88:8F5C   8   8   STZ $2B
88:8F5E   8   8   STZ $36           ; Clear the persistent response flag, after clearing +$33 and terrain contacts.
88:8F60   8   8   LDA #$02
88:8F62   8   8   STA $26           ; Set contact damage to 2.
88:8F64   8   8   LDA #$06
88:8F66   8   8   STA $27           ; Set HP to 6. The immediate load starts at file offset $40F64.
88:8F68   8   8   REP #$20
88:8F6A  16   8   LDX #$00
88:8F6C  16   8   LDA $0BAD
88:8F6F  16   8   CMP $05
88:8F71  16   8   BMI $88:8F75      ; Use the sign of player X minus actor X. Equality selects $40.
88:8F73  16   8   LDX #$40
88:8F75  16   8   STX $37           ; Store facing in the high byte of the word beginning at +$36.
88:8F77  16   8   LDA #$01C0
88:8F7A  16   8   BIT $36
88:8F7C  16   8   BVS $88:8F81      ; Word BIT tests bit 6 of +$37 through V.
88:8F7E  16   8   LDA #$FE40
88:8F81  16   8   STA $1A           ; Seed signed horizontal speed to +448 or -448 in units of 1/256 pixel per update.
88:8F83  16   8   LDA #$AA2D
88:8F86  16   8   STA $31           ; Store $AA2D at +$31. Its subsequent consumer is outside this controller.
88:8F88  16   8   SEP #$20
88:8F8A   8   8   LDA #$00
88:8F8C   8   8   JSL $848F07       ; Install animation 0. The first chase substate will clear the speed after using its sign.
88:8F90   8   8   RTS
```

### 88:8F91

Run movement before visibility and retirement.

```asm
; Source    M   X   Instruction       Interpretation
88:8F91   8   8   LDX $02
88:8F93   8   8   JSR ($9011,X)     ; Select one of six secondary modes by byte offset.
88:8F96   8   8   JSL $8280B4       ; Update the submission flag before testing contacts.
88:8F9A   8   8   JSL $82806E       ; Test X in [scroll X - 64, scroll X + 320) and Y in [scroll Y - 64, scroll Y + 288).
88:8F9E   8   8   BCC $88:8FA5      ; Retain on carry clear.
88:8FA0   8   8   JSL $828387       ; Rearm the linked event and release the actor when outside.
```

### 88:8FA4

Exit after distance retirement.

```asm
; Source    M   X   Instruction       Interpretation
88:8FA4   8  16   RTS               ; The rearm helper returns with byte A and word indexes.
```

### 88:8FA5

Test contact with the player.

```asm
; Source    M   X   Instruction       Interpretation
88:8FA5   8   8   REP #$10
88:8FA7   8  16   LDX #$C8A3
88:8FAA   8  16   STX $20           ; Select the $86:C8A3 contact descriptor using a word store.
88:8FAC   8  16   JSL $849B03       ; Run contact handling. The ordinary and hit exits restore byte indexes.
```

### 88:8FB0

Gate the first weapon test.

```asm
; Source    M   X   Instruction       Interpretation
88:8FB0   8   8   LDA $36
88:8FB2   8   8   BNE $88:8FE9      ; Once +$36 is nonzero skip this region, including the material path below.
88:8FB4   8   8   REP #$10
88:8FB6   8  16   LDX #$C8A7
88:8FB9   8  16   STX $20           ; Install the lower descriptor at $86:C8A7.
88:8FBB   8  16   JSL $849B43       ; Scan player weapons. The service returns byte A and indexes, with Z indicating a zero response.
```

### 88:8FBF

Route a hit to death or mode 8.

```asm
; Source    M   X   Instruction       Interpretation
88:8FBF   8   8   BEQ $88:8FD6      ; A zero response proceeds to the grounded material test.
88:8FC1   8   8   LDA $27
88:8FC3   8   8   AND #$7F
88:8FC5   8   8   BEQ $88:9006      ; An empty low seven HP bits field selects death.
88:8FC7   8   8   LDA #$0E
88:8FC9   8   8   TRB $11           ; Clear flag bits 1 through 3.
88:8FCB   8   8   LDA #$02
88:8FCD   8   8   STA $01           ; Remain in active phase 2.
88:8FCF   8   8   LDA #$08
88:8FD1   8   8   STA $02           ; A surviving hit selects mode 8 regardless of the numeric damage amount at this site.
88:8FD3   8   8   STZ $03           ; Reset its substate and return before the second weapon or terrain test.
88:8FD5   8   8   RTS
```

### 88:8FD6

Check two grounded material codes.

```asm
; Source    M   X   Instruction       Interpretation
88:8FD6   8   8   LDA $2B
88:8FD8   8   8   BIT #$04
88:8FDA   8   8   BEQ $88:8FE9      ; Skip unless contact bit 2 is set.
88:8FDC   8   8   LDA $2E
88:8FDE   8   8   CMP #$3E
88:8FE0   8   8   BEQ $88:8FE6      ; Material $3E selects mode 8.
88:8FE2   8   8   CMP #$3F
88:8FE4   8   8   BNE $88:8FE9      ; Only $3F also follows this path.
88:8FE6   8   8   JMP $92F6         ; Reset substate and return through the mode 8 entry helper.
```

### 88:8FE9

Install the second weapon region.

```asm
; Source    M   X   Instruction       Interpretation
88:8FE9   8   8   REP #$10
88:8FEB   8  16   LDX #$C8AB
88:8FEE   8  16   STX $20           ; Store the descriptor at $86:C8AB.
88:8FF0   8  16   LDA $7F8307
88:8FF4   8  16   STA $11           ; Refresh slot flags from the shared table at $7F:8307.
88:8FF6   8  16   JSL $849B43       ; Run the second weapon scan.
```

### 88:8FFA

Resolve the second response and run terrain collision.

```asm
; Source    M   X   Instruction       Interpretation
88:8FFA   8   8   BEQ $88:900C      ; Zero response skips the HP check.
88:8FFC   8   8   LDA #$0E
88:8FFE   8   8   TRB $11           ; Clear mask $0E after a nonzero response.
88:9000   8   8   LDA $27
88:9002   8   8   AND #$7F
88:9004   8   8   BNE $88:900C      ; A surviving second-region hit continues without selecting mode 8.
88:9006   8   8   LDA #$04
88:9008   8   8   STA $01           ; Either lethal path requests phase 4 for the next dispatch.
88:900A   8   8   STZ $02           ; Clear the secondary mode.
88:900C   8   8   JSL $8491BE       ; Run terrain collision even after selecting death. It rebuilds +$2B for later movement.
88:9010   8   8   RTS
```

### 88:901D

Dispatch chase.

```asm
; Source    M   X   Instruction       Interpretation
88:901D   8   8   LDX $03
88:901F   8   8   JMP ($9022,X)     ; Substate +$03 is an even byte offset into three bank $88 words.
```

### 88:9028

Start accelerating from rest.

```asm
; Source    M   X   Instruction       Interpretation
88:9028   8   8   LDA #$02
88:902A   8   8   STA $03           ; Select substate 2.
88:902C   8   8   JSL $849ACD       ; For classes 0-3, $84:9ACD keeps the index for negative velocity and maps positive motion through $86:BB9A (1,0,3,2). Raw class 4 gives 5 for negative and 4 for positive motion. At rest bit 6 of +$11 chooses the direction.
88:9030   8   8   TAX
88:9031   8   8   LDA $C8C1,X
88:9034   8   8   STA $1F           ; Store the acceleration byte from $86:C8C1.
88:9036   8   8   STZ $1E
88:9038   8   8   STZ $1A
88:903A   8   8   STZ $1B
88:903C   8   8   STZ $1C
88:903E   8   8   STZ $1D           ; Clear both velocity words after clearing vertical acceleration.
88:9040   8   8   LDA #$00
88:9042   8   8   JSL $848F07       ; Install animation 0.
88:9046   8   8   LDA #$FF
88:9048   8   8   STA $35           ; Force a new terrain comparison with sentinel $FF.
88:904A   8   8   JMP $9383         ; Tail-call the terrain change helper.
```

### 88:904D

Require floor contact while accelerating.

```asm
; Source    M   X   Instruction       Interpretation
88:904D   8   8   LDA $2B
88:904F   8   8   BIT #$04
88:9051   8   8   BNE $88:9056      ; Bit 2 means grounded.
88:9053   8   8   JMP $92EF         ; No floor selects mode 6.
```

### 88:9056

React to a wall before accelerating.

```asm
; Source    M   X   Instruction       Interpretation
88:9056   8   8   BIT #$03
88:9058   8   8   BEQ $88:905D      ; Continue only if both side bits are clear.
88:905A   8   8   JMP $92FD         ; A side hit at this speed selects braking, unlike cruising.
```

### 88:905D

Accelerate toward decreasing X.

```asm
; Source    M   X   Instruction       Interpretation
88:905D   8   8   BIT $37
88:905F   8   8   BVS $88:9067      ; Facing bit 6 selects the increasing X path.
88:9061   8   8   JSL $828174       ; Subtract the acceleration at +$1F and integrate.
88:9065   8   8   BRA $88:906B      ; Join the common terrain check.
```

### 88:9067

Check the special terrain departure after movement.

```asm
; Source    M   X   Instruction       Interpretation
88:9067   8   8   JSL $828195       ; Add horizontal acceleration and integrate.
88:906B   8   8   LDA $33
88:906D   8   8   BEQ $88:907A      ; Skip if the special terrain latch is zero.
88:906F   8   8   JSL $849AAB       ; Read the raw terrain class.
88:9073   8   8   CMP #$04
88:9075   8   8   BNE $88:907A      ; Only class 4 takes the launch path.
88:9077   8   8   JMP $92E8         ; Enter mode 4.
```

### 88:907A

Read and orient the chase speed cap.

```asm
; Source    M   X   Instruction       Interpretation
88:907A   8   8   JSR $9383         ; Refresh the terrain animation latch on class change.
88:907D   8   8   JSL $849ACD       ; Read the direction-adjusted class, then double it for the word table.
88:9081   8   8   ASL A
88:9082   8   8   TAX
88:9083   8   8   REP #$20
88:9085  16   8   LDA $C8B5,X       ; Read the positive cap magnitude.
88:9088  16   8   BIT $36
88:908A  16   8   BVS $88:9096      ; Use it directly when facing right.
88:908C  16   8   EOR #$FFFF
88:908F  16   8   INC A
88:9090  16   8   CMP $1A
88:9092  16   8   BMI $88:90A3      ; If the negative cap minus current velocity is negative, keep accelerating.
88:9094  16   8   BRA $88:909A      ; Clamp when the leftward speed reaches or passes its cap.
```

### 88:9096

Apply the asymmetric cap comparison.

```asm
; Source    M   X   Instruction       Interpretation
88:9096  16   8   CMP $1A
88:9098  16   8   BPL $88:90A3      ; A nonnegative positive-cap difference continues acceleration. Equality on the right therefore delays cruising until overshoot.
88:909A  16   8   STA $1A           ; Store the oriented cap.
88:909C  16   8   SEP #$20
88:909E   8   8   LDA #$04
88:90A0   8   8   STA $03           ; Switch to cruise substate 4.
88:90A2   8   8   RTS
```

### 88:90A3

Check ahead while still accelerating.

```asm
; Source    M   X   Instruction       Interpretation
88:90A3  16   8   SEP #$20
88:90A5   8   8   JSR $930B         ; Sample up to three depths ahead.
88:90A8   8   8   BNE $88:90AD      ; A nonzero sample allows continued movement.
88:90AA   8   8   JMP $92FD         ; All three zero results start braking.
```

### 88:90AD

Continue the acceleration animation.

```asm
; Source    M   X   Instruction       Interpretation
88:90AD   8   8   JSL $848EEA       ; Advance the existing animation.
88:90B1   8   8   RTS
```

### 88:90B2

Check floor support while cruising.

```asm
; Source    M   X   Instruction       Interpretation
88:90B2   8   8   LDA $2B
88:90B4   8   8   BIT #$04
88:90B6   8   8   BNE $88:90BB      ; Keep cruising only with ground contact.
88:90B8   8   8   JMP $92EF         ; Enter mode 6 if unsupported.
```

### 88:90BB

Distinguish a cruise wall impact.

```asm
; Source    M   X   Instruction       Interpretation
88:90BB   8   8   BIT #$03
88:90BD   8   8   BEQ $88:90C2      ; Clear side bits allow a terrain check.
88:90BF   8   8   JMP $9304         ; On either side bit select mode $0A instead of braking.
```

### 88:90C2

Check for terrain departure while cruising.

```asm
; Source    M   X   Instruction       Interpretation
88:90C2   8   8   LDA $33
88:90C4   8   8   BEQ $88:90D1      ; No latch bypasses this check.
88:90C6   8   8   JSL $849AAB       ; Classify raw terrain.
88:90CA   8   8   CMP #$04
88:90CC   8   8   BNE $88:90D1      ; Continue unless raw class is 4.
88:90CE   8   8   JMP $92E8         ; Enter mode 4.
```

### 88:90D1

Turn when the player moves behind the current heading.

```asm
; Source    M   X   Instruction       Interpretation
88:90D1   8   8   JSR $9338         ; Refresh the terrain-dependent cruise speed.
88:90D4   8   8   REP #$20
88:90D6  16   8   LDX #$00
88:90D8  16   8   LDA $0BAD
88:90DB  16   8   CMP $05
88:90DD  16   8   BPL $88:90E1      ; Player X at or to the right leaves X register at zero. Otherwise use $40.
88:90DF  16   8   LDX #$40
88:90E1  16   8   CPX $37
88:90E3  16   8   SEP #$20
88:90E5   8   8   BNE $88:90EA      ; The comparison survives SEP. Inequality means the player is ahead.
88:90E7   8   8   JMP $92FD         ; Matching the reverse-facing test starts braking.
```

### 88:90EA

Check the ground ahead before cruise movement.

```asm
; Source    M   X   Instruction       Interpretation
88:90EA   8   8   JSR $930B         ; Probe terrain at three possible depths.
88:90ED   8   8   BNE $88:90F2      ; Move only when at least one sample is nonzero.
88:90EF   8   8   JMP $92FD         ; No support selects braking.
```

### 88:90F2

Advance at cruise speed.

```asm
; Source    M   X   Instruction       Interpretation
88:90F2   8   8   JSL $82823E       ; Integrate X only, using signed +$1A.
88:90F6   8   8   JSL $848EEA       ; Advance animation.
88:90FA   8   8   RTS
```

### 88:90FB

Dispatch braking and turn completion.

```asm
; Source    M   X   Instruction       Interpretation
88:90FB   8   8   LDX $03
88:90FD   8   8   JMP ($9100,X)     ; Use substate offsets 0, 2 and 4.
```

### 88:9106

Seed the braking phase.

```asm
; Source    M   X   Instruction       Interpretation
88:9106   8   8   LDA #$02
88:9108   8   8   STA $03           ; Advance to substate 2 and clear the special terrain latch.
88:910A   8   8   STZ $33
88:910C   8   8   REP #$30
88:910E  16  16   LDX #$01C0
88:9111  16  16   BIT $36
88:9113  16  16   BVS $88:9118      ; Choose the signed 448 limit from direction bit 6 in +$37.
88:9115  16  16   LDX #$FE40
88:9118  16  16   LDA $1A
88:911A  16  16   BPL $88:9120      ; Take the absolute incoming horizontal velocity.
88:911C  16  16   EOR #$FFFF
88:911F  16  16   INC A
88:9120  16  16   CMP #$01C0
88:9123  16  16   BMI $88:9127      ; Leave magnitudes below 448 unchanged.
88:9125  16  16   STX $1A           ; Otherwise force the direction-specific cap.
88:9127  16  16   STZ $1C           ; Clear vertical speed.
88:9129  16  16   SEP #$30
88:912B   8   8   LDA #$08
88:912D   8   8   STA $1F           ; Store a horizontal deceleration magnitude of eight.
88:912F   8   8   STZ $1E
88:9131   8   8   LDA #$01
88:9133   8   8   JSL $848F07       ; Start animation 1 while retaining the old heading.
88:9137   8   8   RTS
```

### 88:9138

Check support before braking.

```asm
; Source    M   X   Instruction       Interpretation
88:9138   8   8   LDA $2B
88:913A   8   8   BIT #$04
88:913C   8   8   BNE $88:9141      ; Grounded actors continue.
88:913E   8   8   JMP $92EF         ; An unsupported actor switches to falling.
```

### 88:9141

Brake a right-facing actor.

```asm
; Source    M   X   Instruction       Interpretation
88:9141   8   8   BIT #$03
88:9143   8   8   BNE $88:9164      ; A side collision stops both horizontal speed bytes immediately.
88:9145   8   8   BIT $37
88:9147   8   8   BVC $88:914F      ; A clear direction bit takes the opposite acceleration path.
88:9149   8   8   JSL $828174       ; Subtract eight and integrate.
88:914D   8   8   BRA $88:9153      ; Test the new speed.
```

### 88:914F

Stop when horizontal speed falls below 64 units.

```asm
; Source    M   X   Instruction       Interpretation
88:914F   8   8   JSL $828195       ; Add eight when facing left.
88:9153   8   8   REP #$20
88:9155  16   8   LDA $1A
88:9157  16   8   BPL $88:915D      ; Use the absolute speed for the threshold.
88:9159  16   8   EOR #$FFFF
88:915C  16   8   INC A
88:915D  16   8   CMP #$0040
88:9160  16   8   SEP #$20
88:9162   8   8   BPL $88:916D      ; At exactly $0040 keep braking.
88:9164   8   8   LDA #$04
88:9166   8   8   STA $03           ; Enter turn-completion substate 4.
88:9168   8   8   STZ $1A
88:916A   8   8   STZ $1B           ; Clear the high speed byte after clearing the low byte.
88:916C   8   8   RTS
```

### 88:916D

Conditionally continue the braking animation.

```asm
; Source    M   X   Instruction       Interpretation
88:916D   8   8   LDA $0F
88:916F   8   8   BNE $88:9175      ; Nonzero animation flags suppress the advance on this path.
88:9171   8   8   JSL $848EEA       ; Only advance for a zero flag byte.
88:9175   8   8   RTS
```

### 88:9176

Wait for animation completion before changing heading.

```asm
; Source    M   X   Instruction       Interpretation
88:9176   8   8   LDA $0F
88:9178   8   8   BPL $88:9189      ; A clear sign bit means keep waiting.
88:917A   8   8   LDA $37
88:917C   8   8   EOR #$40
88:917E   8   8   STA $37           ; Flip direction bit 6 only now.
88:9180   8   8   LDA #$00
88:9182   8   8   JSL $848F07       ; Restore animation 0.
88:9186   8   8   JMP $92E3         ; Reset movement mode and substate.
```

### 88:9189

Wait for the turn signal.

```asm
; Source    M   X   Instruction       Interpretation
88:9189   8   8   JSL $848EEA       ; Advance the animation when its sign bit is clear.
88:918D   8   8   RTS
```

### 88:918E

Launch on leaving a marked terrain class.

```asm
; Source    M   X   Instruction       Interpretation
88:918E   8   8   LDX $03
88:9190   8   8   BNE $88:91A8      ; Nonzero +$03 means the launch has already occurred.
88:9192   8   8   INC $03           ; This mode uses a one-time flag rather than an even offset.
88:9194   8   8   DEC $2F           ; Decrement +$2F and clear +$33.
88:9196   8   8   STZ $33
88:9198   8   8   REP #$20
88:919A  16   8   LDA #$0300
88:919D  16   8   STA $1C           ; Set upward speed to 768, keeping horizontal velocity.
88:919F  16   8   SEP #$20
88:91A1   8   8   STZ $1F
88:91A3   8   8   LDA #$40
88:91A5   8   8   STA $1E           ; Set vertical deceleration to 64 and horizontal acceleration to zero.
88:91A7   8   8   RTS
```

### 88:91A8

Dampen vertical speed on each ground contact.

```asm
; Source    M   X   Instruction       Interpretation
88:91A8   8   8   LDA $2B
88:91AA   8   8   BIT #$04
88:91AC   8   8   BEQ $88:91C7      ; Without ground continue integrating.
88:91AE   8   8   REP #$20
88:91B0  16   8   LDA $1C
88:91B2  16   8   BPL $88:91B8      ; Take the absolute vertical speed.
88:91B4  16   8   EOR #$FFFF
88:91B7  16   8   INC A
88:91B8  16   8   LSR A
88:91B9  16   8   STA $1C           ; Store half the magnitude, rounded down.
88:91BB  16   8   CMP #$0100
88:91BE  16   8   SEP #$20
88:91C0   8   8   BPL $88:91C7      ; At least 256 continues the bounce.
88:91C2   8   8   STZ $2F
88:91C4   8   8   JMP $92E3         ; Below that threshold reset to chase after clearing +$2F.
```

### 88:91C7

Integrate a terrain bounce.

```asm
; Source    M   X   Instruction       Interpretation
88:91C7   8   8   JSL $828174       ; Subtract vertical acceleration from the upward velocity, then subtract velocity from world Y.
88:91CB   8   8   JSL $848EEA       ; Advance animation.
88:91CF   8   8   RTS
```

### 88:91D0

Begin a fall from rest.

```asm
; Source    M   X   Instruction       Interpretation
88:91D0   8   8   LDX $03
88:91D2   8   8   BNE $88:91E7      ; Skip initialization on subsequent visits.
88:91D4   8   8   REP #$20
88:91D6  16   8   STZ $1A
88:91D8  16   8   STZ $1C           ; Clear both velocity words.
88:91DA  16   8   SEP #$20
88:91DC   8   8   STZ $1F
88:91DE   8   8   LDA #$40
88:91E0   8   8   STA $1E           ; Set vertical acceleration 64 and zero horizontal acceleration.
88:91E2   8   8   DEC $2F           ; Decrement +$2F.
88:91E4   8   8   INC $03           ; Set the one-time initialization flag.
88:91E6   8   8   RTS
```

### 88:91E7

Check landing after a fall.

```asm
; Source    M   X   Instruction       Interpretation
88:91E7   8   8   LDA $2B
88:91E9   8   8   BIT #$04
88:91EB   8   8   BEQ $88:91F2      ; No ground means keep falling.
88:91ED   8   8   STZ $2F
88:91EF   8   8   JMP $92E3         ; Clear +$2F and return to chase when grounded.
```

### 88:91F2

Continue the fall.

```asm
; Source    M   X   Instruction       Interpretation
88:91F2   8   8   JSL $828174       ; Integrate vertical acceleration.
88:91F6   8   8   JSL $848EEA       ; Advance animation.
88:91FA   8   8   RTS
```

### 88:91FB

Dispatch the persistent damage response.

```asm
; Source    M   X   Instruction       Interpretation
88:91FB   8   8   LDX $03
88:91FD   8   8   JMP ($9200,X)     ; Substate 0 enters this mode, 2 falls and 4 moves along the ground.
```

### 88:9206

Disable the first weapon region and select movement by ground contact.

```asm
; Source    M   X   Instruction       Interpretation
88:9206   8   8   LDA #$04
88:9208   8   8   STA $03           ; Default to grounded substate 4.
88:920A   8   8   STZ $37           ; Clear the previous heading.
88:920C   8   8   INC $36           ; Latch +$36 so the first weapon test is skipped thereafter.
88:920E   8   8   LDA $2B
88:9210   8   8   BIT #$04
88:9212   8   8   BNE $88:9228      ; A grounded actor skips the falling setup.
88:9214   8   8   REP #$20
88:9216  16   8   STZ $1A
88:9218  16   8   STZ $1C           ; Clear both velocities if airborne.
88:921A  16   8   SEP #$20
88:921C   8   8   STZ $1F
88:921E   8   8   LDA #$40
88:9220   8   8   STA $1E           ; Set vertical acceleration to 64.
88:9222   8   8   LDA #$02
88:9224   8   8   STA $03
88:9226   8   8   STA $2F           ; Use substate 2 and also write 2 to +$2F.
88:9228   8   8   LDA #$02
88:922A   8   8   JSL $848F07       ; Select animation 2.
88:922E   8   8   RTS
```

### 88:922F

Wait for ground in the damage response.

```asm
; Source    M   X   Instruction       Interpretation
88:922F   8   8   LDA $2B
88:9231   8   8   BIT #$04
88:9233   8   8   BEQ $88:923C      ; An airborne actor moves without advancing animation here.
88:9235   8   8   LDA #$04
88:9237   8   8   STA $03           ; On contact resume grounded substate 4.
88:9239   8   8   STZ $2F           ; Restore +$2F to zero.
88:923B   8   8   RTS
```

### 88:923C

Integrate the airborne response.

```asm
; Source    M   X   Instruction       Interpretation
88:923C   8   8   JSL $828174       ; Apply gravity and return.
88:9240   8   8   RTS
```

### 88:9241

Re-enter falling if the damaged actor loses support.

```asm
; Source    M   X   Instruction       Interpretation
88:9241   8   8   LDA $2B
88:9243   8   8   BIT #$04
88:9245   8   8   BNE $88:925C      ; Grounded actors use the animation direction bit.
88:9247   8   8   REP #$20
88:9249  16   8   STZ $1A
88:924B  16   8   STZ $1C           ; Clear velocities before another fall.
88:924D  16   8   SEP #$20
88:924F   8   8   STZ $1F
88:9251   8   8   LDA #$40
88:9253   8   8   STA $1E           ; Restore vertical acceleration 64.
88:9255   8   8   LDA #$02
88:9257   8   8   STA $03
88:9259   8   8   STA $2F           ; Set substate and +$2F to 2.
88:925B   8   8   RTS
```

### 88:925C

Drive damaged motion from animation flags.

```asm
; Source    M   X   Instruction       Interpretation
88:925C   8   8   LDA $0F
88:925E   8   8   AND #$40
88:9260   8   8   STA $37           ; Copy only bit 6 of the animation flags into the orientation.
88:9262   8   8   REP #$20
88:9264  16   8   LDA #$0155
88:9267  16   8   BIT $36
88:9269  16   8   BVS $88:926E      ; Use positive horizontal speed when the copied bit is set.
88:926B  16   8   LDA #$FEAB
88:926E  16   8   STA $1A           ; Store +341 or -341 in units of 1/256 pixel per update.
88:9270  16   8   SEP #$20
88:9272   8   8   JSL $82823E       ; Move horizontally without vertical integration.
88:9276   8   8   JSL $848EEA       ; Advance animation after the direction test.
88:927A   8   8   RTS
```

### 88:927B

Begin a wall rebound from actual cruise speed.

```asm
; Source    M   X   Instruction       Interpretation
88:927B   8   8   LDX $03
88:927D   8   8   BNE $88:929F      ; A nonzero substate continues the rebound.
88:927F   8   8   INC $03
88:9281   8   8   DEC $2F           ; Decrement +$2F on entry only.
88:9283   8   8   REP #$20
88:9285  16   8   LDA $1A
88:9287  16   8   EOR #$FFFF
88:928A  16   8   INC A
88:928B  16   8   BPL $88:928E      ; Negate X speed. The normal ID $0D dispatch cleared carry with ASL and this path has not changed it.
88:928D  16   8   SEC               ; Set carry for a negative negated value, giving a signed rotate right.
88:928E  16   8   ROR A
88:928F  16   8   STA $1A           ; Store the reversed half-speed. At magnitude $01C0 this gives magnitude $00E0, but terrain-dependent speeds give different results.
88:9291  16   8   LDA #$0300
88:9294  16   8   STA $1C           ; Start with upward speed $0300.
88:9296  16   8   SEP #$20
88:9298   8   8   STZ $1F
88:929A   8   8   LDA #$40
88:929C   8   8   STA $1E           ; Set vertical acceleration $40 with zero horizontal acceleration.
88:929E   8   8   RTS
```

### 88:929F

Choose another rebound or finish on landing.

```asm
; Source    M   X   Instruction       Interpretation
88:929F   8   8   LDA $2B
88:92A1   8   8   BIT #$04
88:92A3   8   8   BEQ $88:92CB      ; Skip landing logic without ground contact.
88:92A5   8   8   REP #$20
88:92A7  16   8   LDA $1C
88:92A9  16   8   EOR #$FFFF
88:92AC  16   8   INC A
88:92AD  16   8   CMP #$0100        ; Compare the negated impact velocity with $0100.
88:92B0  16   8   BPL $88:92C3      ; A nonnegative difference continues with reduced rebound speed.
88:92B2  16   8   STZ $1C
88:92B4  16   8   STZ $1A           ; Clear both velocities on the stopping path.
88:92B6  16   8   SEP #$20
88:92B8   8   8   STZ $1E
88:92BA   8   8   LDA #$04
88:92BC   8   8   STA $1F           ; Clear vertical acceleration and load horizontal acceleration 4.
88:92BE   8   8   STZ $2F
88:92C0   8   8   JMP $92E3         ; Clear +$2F and reset to chase.
```

### 88:92C3

Reduce a continuing rebound.

```asm
; Source    M   X   Instruction       Interpretation
88:92C3  16   8   SEC
88:92C4  16   8   SBC #$0080        ; Subtract 128 from the negated impact velocity before the integration call.
88:92C7  16   8   STA $1C           ; Store the new upward speed.
88:92C9  16   8   SEP #$20
```

### 88:92CB

Integrate the rebound.

```asm
; Source    M   X   Instruction       Interpretation
88:92CB   8   8   JSL $828174       ; Subtract a further 64 from upward velocity through the normal acceleration path.
88:92CF   8   8   JSL $848EEA       ; Advance animation after motion.
88:92D3   8   8   RTS
```

### 88:92D4

Process death before the shared controller tail.

```asm
; Source    M   X   Instruction       Interpretation
88:92D4   8   8   LDA #$00
88:92D6   8   8   JSL $84A37F       ; Request the shared drop service with A zero.
88:92DA   8   8   JSL $84A4AB       ; Request the small explosion at the current position.
88:92DE   8   8   JSL $828387       ; Release the actor and rearm its linked placement.
```

### 88:92E2

Return after death.

```asm
; Source    M   X   Instruction       Interpretation
88:92E2   8  16   RTS               ; The rearm path leaves byte A and word indexes.
```

### 88:92E3

Select chase.

```asm
; Source    M   X   Instruction       Interpretation
88:92E3   8   8   STZ $02           ; Set movement mode $00 and clear the substate. The next active dispatch performs initialization.
88:92E5   8   8   STZ $03
88:92E7   8   8   RTS
```

### 88:92E8

Select terrain launch.

```asm
; Source    M   X   Instruction       Interpretation
88:92E8   8   8   LDA #$04          ; Set movement mode $04 and clear the substate. The next active dispatch performs initialization.
88:92EA   8   8   STA $02
88:92EC   8   8   STZ $03
88:92EE   8   8   RTS
```

### 88:92EF

Select fall.

```asm
; Source    M   X   Instruction       Interpretation
88:92EF   8   8   LDA #$06          ; Set movement mode $06 and clear the substate. The next active dispatch performs initialization.
88:92F1   8   8   STA $02
88:92F3   8   8   STZ $03
88:92F5   8   8   RTS
```

### 88:92F6

Select damage response.

```asm
; Source    M   X   Instruction       Interpretation
88:92F6   8   8   LDA #$08          ; Set movement mode $08 and clear the substate. The next active dispatch performs initialization.
88:92F8   8   8   STA $02
88:92FA   8   8   STZ $03
88:92FC   8   8   RTS
```

### 88:92FD

Select braking.

```asm
; Source    M   X   Instruction       Interpretation
88:92FD   8   8   LDA #$02          ; Set movement mode $02 and clear the substate. The next active dispatch performs initialization.
88:92FF   8   8   STA $02
88:9301   8   8   STZ $03
88:9303   8   8   RTS
```

### 88:9304

Select wall rebound.

```asm
; Source    M   X   Instruction       Interpretation
88:9304   8   8   LDA #$0A          ; Set movement mode $0A and clear the substate. The next active dispatch performs initialization.
88:9306   8   8   STA $02
88:9308   8   8   STZ $03
88:930A   8   8   RTS
```

### 88:930B

Probe for ground 32 pixels ahead at three depths.

```asm
; Source    M   X   Instruction       Interpretation
88:930B   8   8   LDA #$20
88:930D   8   8   BIT $37
88:930F   8   8   BVS $88:9313      ; Direction bit 6 selects +32, otherwise use signed -32.
88:9311   8   8   LDA #$E0
88:9313   8   8   STA $29           ; Place the signed horizontal offset in +$29.
88:9315   8   8   LDA #$10
88:9317   8   8   STA $2A           ; Begin 16 pixels below the actor.
88:9319   8   8   JSL $8490A0       ; Read the terrain material byte at the offset.
88:931D   8   8   CMP #$00
88:931F   8   8   BNE $88:9337      ; The first nonzero sample stops the search.
88:9321   8   8   LDA #$20
88:9323   8   8   STA $2A
88:9325   8   8   JSL $8490A0       ; Retry 32 pixels below.
88:9329   8   8   CMP #$00
88:932B   8   8   BNE $88:9337      ; Again stop on a nonzero sample.
88:932D   8   8   LDA #$30
88:932F   8   8   STA $2A
88:9331   8   8   JSL $8490A0       ; Last chance at 48 pixels below.
88:9335   8   8   CMP #$00          ; Return Z set only for three zero material bytes.
88:9337   8   8   RTS
```

### 88:9338

Refresh the cruise speed only when the direction-adjusted class changes.

```asm
; Source    M   X   Instruction       Interpretation
88:9338   8   8   JSL $849ACD       ; Get the adjusted class from the terrain helper.
88:933C   8   8   TAX
88:933D   8   8   STA $34           ; Cache it as the candidate class.
88:933F   8   8   CPX $35
88:9341   8   8   BEQ $88:937E      ; Skip recomputation if unchanged.
88:9343   8   8   REP #$20
88:9345  16   8   CPX #$04
88:9347  16   8   BPL $88:936E      ; Classes 4 and 5 use the ordinary speed.
88:9349  16   8   AND #$00FF
88:934C  16   8   ASL A
88:934D  16   8   TAX
88:934E  16   8   LDA $C8B5,X       ; Read a positive word magnitude for classes 0 through 3.
88:9351  16   8   BIT $36
88:9353  16   8   BVS $88:9359      ; Negate it for leftward motion.
88:9355  16   8   EOR #$FFFF
88:9358  16   8   INC A
88:9359  16   8   LDX $34
88:935B  16   8   LDY $C8C7,X       ; Class flag bytes at $86:C8C7 are $FF, $00, $FF, $00.
88:935E  16   8   BMI $88:937A      ; A negative flag stores speed without starting animation 3. This branch does not clear an existing +$33.
88:9360  16   8   STA $1A
88:9362  16   8   SEP #$20
88:9364   8   8   LDA #$03
88:9366   8   8   STA $33           ; Classes 1 and 3 set +$33 to 3.
88:9368   8   8   JSL $848F07       ; Install animation 3.
88:936C   8   8   BRA $88:937E      ; Save the new class.
```

### 88:936E

Set the ordinary cruise magnitude or finish an even-class change.

```asm
; Source    M   X   Instruction       Interpretation
88:936E  16   8   STZ $33           ; Clear the terrain latch as a word, also clearing +$34. The common tail then copies zero into +$35.
88:9370  16   8   LDA #$01C0
88:9373  16   8   BIT $36
88:9375  16   8   BVS $88:937A      ; Use +448 for bit 6 set, otherwise -448.
88:9377  16   8   LDA #$FE40
88:937A  16   8   STA $1A           ; Also reached by classes 0 and 2 with their computed signed speed.
88:937C  16   8   SEP #$20
```

### 88:937E

Save the candidate class.

```asm
; Source    M   X   Instruction       Interpretation
88:937E   8   8   LDA $34
88:9380   8   8   STA $35           ; Store +$34 for the next comparison, including the zeroed byte on the ordinary-class path.
88:9382   8   8   RTS
```

### 88:9383

Track terrain changes during chase acceleration.

```asm
; Source    M   X   Instruction       Interpretation
88:9383   8   8   JSL $849ACD       ; Obtain the adjusted class.
88:9387   8   8   STA $34
88:9389   8   8   CMP $35
88:938B   8   8   BEQ $88:939F      ; An unchanged class skips the animation test.
88:938D   8   8   STZ $33           ; Clear the special-class latch on change.
88:938F   8   8   CMP #$04
88:9391   8   8   BPL $88:939F      ; Classes 4 and 5 leave it zero.
88:9393   8   8   BIT #$01
88:9395   8   8   BEQ $88:939F      ; Classes 0 and 2 also leave it zero.
88:9397   8   8   LDA #$03
88:9399   8   8   STA $33           ; For classes 1 and 3 store 3.
88:939B   8   8   JSL $848F07       ; Select animation 3.
88:939F   8   8   LDA $34
88:93A1   8   8   STA $35           ; Save the class for future updates.
88:93A3   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/RushRoader.cs`
- `XSharp.Tests/X1EnemyCombatTests.cs`
- `XSharp.Tests/X1EnemyCombatParity.md`

## Open questions

- Static headerless revision SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No tests or gameplay run. The eight stream rows establish placements, not runtime admission, hit frequency or frame parity.
- RushRoader.OnChasing uses fixed acceleration and a fixed cap. The native tables depend on terrain and direction. OnStartTurning flips immediately while the ROM waits for the animation sign bit. The managed bump uses three preset vertical speeds rather than the native landing rules.
- OnTakeDamagePost tests damage above 2. Native mode $08 depends on the first weapon response or a grounded material check. Which weapons can trigger it in actual play, how the two regions intersect them and the full downstream damage service remain unverified.
- AddRushRoader accepts a subtype but passes only the origin to the constructor. Native parameters 0 and 2 seed different bytes at +$18 and +$2F. The complete visual consequence and drop selection were not reviewed.
- No child link or standalone behavior countdown appears in the reviewed actor code. Movement changes depend on contacts, terrain samples, velocity thresholds and animation flags. The shared animation timer, collision solver and drop allocation are outside the local state tables.
