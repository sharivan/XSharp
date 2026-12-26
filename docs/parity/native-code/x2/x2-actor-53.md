# X2 — Magna Quartz admission, damage and linked actor

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The boss inventory identifies ID $53 as Magna Quartz. The stage $06 stream has a single variant-zero entry at $29:EB73, index 80, (2992,908). The package agrees. With $0040 clear, the parent requests the camera lock only if $0B30 minus player X has its sign bit clear. Equality qualifies. A later call requires actual camera X exactly $0B00. In combat the controller distinguishes two weapon groups, changes the arena below ten HP and attempts actor $4C on the opening action and when a 1280-call countdown reaches one before decrement. Neither request writes a parent pointer. Actor $4C sets its own coordinates to the placement origin and polls $1F53. During defeat the first signal stops its normal sequence and the second allows it to fall. The exit restores only the saved upper camera request in the reviewed handler.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| $53 actor direct page | +$01 | 1 | Even major byte offset 0 setup, 2 combat, 4 defeat. | `2A:CD84`, `2A:CDB0`, `2A:CE11`, `2A:CEC6` |
| $53 actor direct page | +$02 | 1 | Phase-specific action byte. Setup offsets 0/2/4 wait, request lock and await convergence. Combat uses opening, normal and hit reaction. Defeat uses entry, countdown and exit. | `2A:CD90`, `2A:CDB4`, `2A:CDFE`, `2A:CE13`, `2A:CE3D`, `2A:CE8F`, `2A:CF21` |
| $53 actor direct page | +$03 | 1 | Nested hit-reaction step. Zero starts the new script and two tests bit 7 of +$0F. | `2A:CE91`, `2A:CEBC`, `2A:CEFB`, `2A:CF06`, `2A:CF0E` |
| $53 actor direct page | +$20 | 2 | Short pointer into data bank $06. $D85C uses offsets (0,0) and radii (24,40). $D866 uses (0,-4) and (10,12). | `2A:CE50`, `2A:CE53`, `2A:CEA3`, `2A:CEA6` |
| $53 actor direct page | +$27 | 1 | HP starts at 20. Death and threshold checks use low seven bits. | `2A:CDC0`, `2A:CEBE`, `2A:D089` |
| $53 actor direct page | +$28 | 1 | Receiver row $18 normally, $08 on the fallback test and $05 on both when the timer is active. | `2A:CE44`, `2A:CE4C`, `2A:CE97`, `2A:CE9F` |
| $53 actor direct page | +$33 | 1 | Attribute bits masked by $0E at entry and restored after flashing. | `2A:CDBC`, `2A:CE39`, `2A:D06D`, `2A:D084` |
| $53 actor direct page | +$34 | 1 | Defeat countdown. Starts at $78 and decrements on the entry visit. | `2A:CF4B`, `2A:CF4D`, `2A:CF55` |
| $53 actor direct page | +$35 | 2 | Original requested upper X boundary, in pixels. | `2A:CDEF`, `2A:CFAF`, `2A:CFB1` |
| $53 actor direct page | +$37 | 2 | Saturating countdown in scheduled combat calls. The second child request is made before decrement at one. | `2A:CDDE`, `2A:CE18`, `2A:CE31`, `2A:CE35` |
| $53 actor direct page | +$39 | 1 | Hit countdown. Its nonzero value changes both response rows. The common tail decrements the byte immediately. | `2A:CDCC`, `2A:CE46`, `2A:CE76`, `2A:CEB2`, `2A:D07C` |
| $53 actor direct page | +$3A | 1 | Threshold index. The first successful below-ten test increments it to one. The following zero threshold prevents further increments on this path. | `2A:CDCE`, `2A:D08D`, `2A:D08F`, `2A:D0D1` |
| $53 actor direct page | +$3B | 1 | Combat action saved when entering reaction and restored on the animation marker. | `2A:CE8B`, `2A:CEB6`, `2A:CF12` |
| Shared low RAM | $1F53 | 1 | Encounter signal reset on parent setup. One signals defeat, two releases the waiting child. The first child check accepts any nonzero value. | `2A:CDD0`, `2A:CF46`, `2A:CFCC`, `29:8FFD`, `29:9188` |
| Shared low RAM | $1E6E | 4 | Two requested horizontal limits in integer pixels. Both become $0B00. Only the upper word is backed up and restored here. | `2A:CDEC`, `2A:CDF4`, `2A:CDF7`, `2A:CFB1` |
| Weapon at X | +$0A | 1 | First overlapping weapon ID becomes $1F2F. Search active entries at stride $40 and require +$30 zero. | `2A:D008`, `2A:D00D`, `2A:D018`, `2A:D01D` |
| DBR $06 | $D870 | 20 | Nineteen IDs in hex select the large-area path. They are 07, 09, 0A, 0C, 0D, 0E, 12, 15, 17, 18, 19, 1A, 1B, 1C, 1E, 1F, 20, 21, 22. The next byte is $FF. | `2A:CE63`, `2A:CE66`, `2A:CE69` |
| DBR $06 | $D884 | 2 | Threshold bytes ten and zero, indexed without scaling. | `2A:D08D`, `2A:D08F` |
| Bank $04 stage command | +$01 | 49 | Seven seven-byte rows. Control $88 selects four horizontal 16-pixel cells. Signed X and Y offsets precede a relative payload word. At the authored origin the 28 cells span X 2960..3008 and Y 848..944. | `2A:A873`, `2A:A888`, `2A:A893`, `2A:A89C`, `2A:A8A5`, `2A:A8C4`, `2A:A8D6` |
| $4C actor direct page | +$33 | 1 | Orientation wraps modulo 32 in opening motion. Even offsets select projectile position pairs. | `29:8FF0`, `29:905A`, `29:91C9`, `29:9208` |
| $4C actor direct page | +$34 | 4 | Two word targets at +$34 and +$36, chosen from independent products and biased by the camera origin. | `29:90F2`, `29:9117`, `29:9126`, `29:912E` |
| $4C actor direct page | +$39 | 2 | Opening uses table index and remaining segment time as separate bytes. Movement uses a word duration. The pause decrements only the low byte. | `29:9039`, `29:903F`, `29:9053`, `29:90B4`, `29:90CA`, `29:914D` |
| DBR $06 | $D66E | 27 | Twenty-six durations totaling 75 movement calls, followed by $FF. The terminator schedules attack without another opening move. | `29:9045`, `29:9048` |
| Projectile $24 at X | +$38 | 1 | Initial direction from the emitting actor. No owner address is copied by this request. | `29:91B9`, `29:920A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC34` | `F9 FD` | `80` | `80:FDF9` | `00:D225` | High mirror of the $53 dispatch word. |
| `80:FC26` | `D6 FD` | `80` | `80:FDD6` | `00:D225` | High mirror of the $4C dispatch word. |
| `04:DE7C` | `C3 E7` | `04` | `04:E7C3` | `2A:A833` | Threshold command $0C in stage six. |
| `04:DE7E` | `2E E8` | `04` | `04:E82E` | `2A:A833` | Exit command $0D in stage six. |
| `2A:CE51` | `5C D8` | `06` | `06:D85C` | `2A:CE50` | Large descriptor offset, DBR $06. |
| `2A:CEA4` | `66 D8` | `06` | `06:D866` | `2A:CEA3` | Central descriptor offset, DBR $06. |
| `2A:CD8A` | `90 CD` | `2A` | `2A:CD90` | `2A:CD86` | Setup. Byte offset 0. |
| `2A:CD8C` | `16 CE` | `2A` | `2A:CE16` | `2A:CD86` | Combat. Byte offset 2. |
| `2A:CD8E` | `21 CF` | `2A` | `2A:CF21` | `2A:CD86` | Defeat. Byte offset 4. |
| `2A:CDA0` | `A6 CD` | `2A` | `2A:CDA6` | `2A:CD92` | Wait for readiness. Byte offset 0. |
| `2A:CDA2` | `E2 CD` | `2A` | `2A:CDE2` | `2A:CD92` | Check player X. Byte offset 2. |
| `2A:CDA4` | `03 CE` | `2A` | `2A:CE03` | `2A:CD92` | Check camera X. Byte offset 4. |
| `2A:CED5` | `DB CE` | `2A` | `2A:CEDB` | `2A:CE3F` | Opening child. Byte offset 0. |
| `2A:CED7` | `F6 CE` | `2A` | `2A:CEF6` | `2A:CE3F` | Normal update. Byte offset 2. |
| `2A:CED9` | `FB CE` | `2A` | `2A:CEFB` | `2A:CE3F` | Reaction. Byte offset 4. |
| `2A:CF00` | `04 CF` | `2A` | `2A:CF04` | `2A:CEFD` | Start reaction. Byte offset 0. |
| `2A:CF02` | `0E CF` | `2A` | `2A:CF0E` | `2A:CEFD` | Check marker. Byte offset 2. |
| `2A:CF32` | `38 CF` | `2A` | `2A:CF38` | `2A:CF23` | Start defeat. Byte offset 0. |
| `2A:CF34` | `4D CF` | `2A` | `2A:CF4D` | `2A:CF23` | Count down. Byte offset 2. |
| `2A:CF36` | `8C CF` | `2A` | `2A:CF8C` | `2A:CF23` | Exit. Byte offset 4. |
| `29:8FC8` | `CE 8F` | `29` | `29:8FCE` | `29:8FC5` | Child setup. Byte offset 0. |
| `29:8FCA` | `F4 8F` | `29` | `29:8FF4` | `29:8FC5` | Child actions. Byte offset 2. |
| `29:8FCC` | `61 91` | `29` | `29:9161` | `29:8FC5` | Child defeat. Byte offset 4. |
| `29:9014` | `18 90` | `29` | `29:9018` | `29:8FFA` | Child opening. Byte offset 0. |
| `29:9016` | `6B 90` | `29` | `29:906B` | `29:8FFA` | Attack loop. Byte offset 2. |
| `29:901D` | `21 90` | `29` | `29:9021` | `29:901A` | Fixed origin. Byte offset 0. |
| `29:901F` | `3F 90` | `29` | `29:903F` | `29:901A` | Timed rotation. Byte offset 2. |
| `29:9070` | `76 90` | `29` | `29:9076` | `29:906D` | Start cycle. Byte offset 0. |
| `29:9072` | `80 90` | `29` | `29:9080` | `29:906D` | Move and fire. Byte offset 2. |
| `29:9074` | `CA 90` | `29` | `29:90CA` | `29:906D` | Pause. Byte offset 4. |
| `29:9172` | `78 91` | `29` | `29:9178` | `29:9163` | Stop. Byte offset 0. |
| `29:9174` | `88 91` | `29` | `29:9188` | `29:9163` | Wait for two. Byte offset 2. |
| `29:9176` | `94 91` | `29` | `29:9194` | `29:9163` | Fall. Byte offset 4. |
| `80:FDFA` | `84 CD 2A` | encoded | `2A:CD84` | `80:FDF9` | Parent entry. |
| `80:FDD7` | `C3 8F 29` | encoded | `29:8FC3` | `80:FDD6` | Dynamic child entry. |
| `2A:CE22` | `E5 DA 00` | encoded | `00:DAE5` | `2A:CE21` | Countdown spawn. |
| `2A:CEDC` | `E5 DA 00` | encoded | `00:DAE5` | `2A:CEDB` | Opening spawn. |
| `2A:CE5C` | `01 D0 2A` | encoded | `2A:D001` | `2A:CE5B` | Preliminary weapon scan. |
| `2A:D0CE` | `11 A8 2A` | encoded | `2A:A811` | `2A:D0CD` | Change the map. |
| `2A:CFC9` | `11 A8 2A` | encoded | `2A:A811` | `2A:CFC8` | Clear the map. |
| `29:91AF` | `1C DB 00` | encoded | `00:DB1C` | `29:91AE` | Request a projectile slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D221

Resolve the type 3 bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:D221   8   8   LDA $0A           ; Read the byte ID from the current actor.
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Double $53 to $A6. The word at $00:FC34 maps to the same ROM bytes as $80:FC34. The profile and bridge below use the high mirror.
```

### 80:FDF9

Call the assigned controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FDF9   8   8   JSL $2ACD84       ; The bank-$80 bridge calls $2A:CD84 and returns locally after RTL.
80:FDFD   8   8   RTS
```

### 2A:CD84

Dispatch by major phase.

```asm
; Source    M   X   Instruction       Interpretation
2A:CD84   8   8   LDX $01
2A:CD86   8   8   JSR ($CD8A,X)     ; Index three bank-$2A words directly with +$01. Values zero, two and four select setup, combat and defeat.
2A:CD89   8   8   RTL
```

### 2A:CD90

Dispatch setup and conditionally request presentation.

```asm
; Source    M   X   Instruction       Interpretation
2A:CD90   8   8   LDX $02
2A:CD92   8   8   JSR ($CDA0,X)     ; Read a second three-word table using +$02.
2A:CD95   8   8   LDA $01
2A:CD97   8   8   ORA $02
2A:CD99   8   8   BEQ $2A:CD9F      ; Both phase and action zero suppress the presentation call.
2A:CD9B   8   8   JSL $00D859       ; Invoke the shared camera-window service after setup has progressed.
2A:CD9F   8   8   RTS
```

### 2A:CDA6

Wait for a clear shared byte.

```asm
; Source    M   X   Instruction       Interpretation
2A:CDA6   8   8   LDA $0040
2A:CDA9   8   8   BEQ $2A:CDAC      ; Only zero at $0040 allows initialization. On a busy visit both state bytes stay zero.
2A:CDAB   8   8   RTS
```

### 2A:CDAC

Initialize the actor and evaluate player X immediately.

```asm
; Source    M   X   Instruction       Interpretation
2A:CDAC   8   8   JSL $00DA22       ; Common setup sets +$01 to two.
2A:CDB0   8   8   STZ $01           ; Undo that phase change so setup still controls camera admission.
2A:CDB2   8   8   LDA #$02
2A:CDB4   8   8   STA $02           ; Set action two and clear the nested step.
2A:CDB6   8   8   STZ $03
2A:CDB8   8   8   LDA $11
2A:CDBA   8   8   AND #$0E
2A:CDBC   8   8   STA $33           ; Save attribute bits 1 through 3.
2A:CDBE   8   8   LDA #$14
2A:CDC0   8   8   STA $27           ; Set HP to decimal 20.
2A:CDC2   8   8   LDA #$03
2A:CDC4   8   8   STA $26           ; Set contact damage three.
2A:CDC6   8   8   LDA #$00
2A:CDC8   8   8   STA $12           ; Clear +$12, +$2F, hit timer and threshold index.
2A:CDCA   8   8   STZ $2F
2A:CDCC   8   8   STZ $39
2A:CDCE   8   8   STZ $3A
2A:CDD0   8   8   STZ $1F53         ; Reset the shared child signal.
2A:CDD3   8   8   LDA #$00
2A:CDD5   8   8   JSL $08C690       ; Select script zero.
2A:CDD9   8   8   REP #$20
2A:CDDB  16   8   LDA #$0500
2A:CDDE  16   8   STA $37           ; Store $0500 as a 16-bit timer. Continue into action two now.
2A:CDE0  16   8   SEP #$20
2A:CDE2   8   8   REP #$20
2A:CDE4  16   8   LDA #$0B30
2A:CDE7  16   8   CMP $09DD         ; Compare 2864 minus player integer X, in this direction.
2A:CDEA  16   8   BMI $2A:CE00      ; BMI returns without locking when the difference has bit 15 set. At normal stage coordinates 2864 passes and 2865 waits.
2A:CDEC  16   8   LDA $1E70
2A:CDEF  16   8   STA $35           ; Save the requested upper camera X only.
2A:CDF1  16   8   LDA #$0B00
2A:CDF4  16   8   STA $1E6E         ; Write $0B00 to both requested horizontal limits.
2A:CDF7  16   8   STA $1E70
2A:CDFA  16   8   SEP #$20
2A:CDFC   8   8   LDA #$04
2A:CDFE   8   8   STA $02           ; Select camera convergence for the next visit.
2A:CE00   8   8   SEP #$20          ; Restore byte A on both branches.
2A:CE02   8   8   RTS
```

### 2A:CE03

Wait for the actual horizontal lock.

```asm
; Source    M   X   Instruction       Interpretation
2A:CE03   8   8   REP #$20
2A:CE05  16   8   LDA $1E5D
2A:CE08  16   8   CMP #$0B00        ; Compare the word at $1E5D with 2816.
2A:CE0B  16   8   SEP #$20
2A:CE0D   8   8   BNE $2A:CE15      ; Neither an undershoot nor an overshoot advances the phase.
2A:CE0F   8   8   LDA #$02
2A:CE11   8   8   STA $01           ; Enter combat on equality.
2A:CE13   8   8   STZ $02           ; Clear action for the initial child request.
2A:CE15   8   8   RTS
```

### 2A:CE16

Check the delayed child request before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
2A:CE16   8   8   REP #$20
2A:CE18  16   8   LDA $37
2A:CE1A  16   8   CMP #$0001        ; The word must be exactly one. The initial $0500 reaches this comparison on combat visit 1280.
2A:CE1D  16   8   BNE $2A:CE31      ; Other values branch directly to the word decrement.
2A:CE1F  16   8   SEP #$20
2A:CE21   8   8   JSL $00DAE5       ; Search 15 type 3 records at $0D18 through $1098, stride $40. The routine returns A8 and X16.
```

### 2A:CE25

Handle delayed allocation.

```asm
; Source    M   X   Instruction       Interpretation
2A:CE25   8  16   BNE $2A:CE31      ; Failure branches to $CE31 with byte A and word X. The timer was exactly $0001, so decrementing its low byte still yields zero.
2A:CE27   8  16   INC $0000,X       ; Activate the returned zero-header slot.
2A:CE2A   8  16   LDA #$4C
2A:CE2C   8  16   STA $000A,X       ; Write ID $4C without copying position or owner address.
2A:CE2F   8  16   REP #$20          ; Success restores word A before joining the timer code.
```

### 2A:CE31

Run the combat action, then test the larger contact area.

```asm
; Source    M   X   Instruction       Interpretation
2A:CE31  16   8   DEC $37           ; Usual path is A16 and X8. Successful allocation reaches this with A16 and X16. The failure path uses A8 and X16 as noted above.
2A:CE33  16   8   BPL $2A:CE37      ; Undo a decrement whose result has the sign bit set, holding zero after expiry.
2A:CE35  16   8   INC $37
2A:CE37  16   8   SEP #$30          ; Normalize both widths on all paths.
2A:CE39   8   8   LDA $33
2A:CE3B   8   8   TSB $11           ; Merge saved attribute bits.
2A:CE3D   8   8   LDX $02
2A:CE3F   8   8   JSR ($CED5,X)     ; Select opening, normal or reaction through the action table.
2A:CE42   8   8   LDA #$18
2A:CE44   8   8   STA $28           ; Default to receiver row $18.
2A:CE46   8   8   LDX $39
2A:CE48   8   8   BEQ $2A:CE4E      ; A nonzero hit timer overrides the row with five.
2A:CE4A   8   8   LDA #$05
2A:CE4C   8   8   STA $28
2A:CE4E   8   8   REP #$20
2A:CE50  16   8   LDA #$D85C
2A:CE53  16   8   STA $20           ; Use bank-$06 descriptor $D85C.
2A:CE55  16   8   SEP #$20
2A:CE57   8   8   JSL $08D752       ; Offer contact to the player first.
2A:CE5B   8   8   JSL $2AD001       ; Preselect the first qualifying overlapping weapon ID.
2A:CE5F   8   8   BEQ $2A:CEBE      ; A zero return skips both damage routes and goes to the HP test.
```

### 2A:CE61

Match the first weapon against the large-area list.

```asm
; Source    M   X   Instruction       Interpretation
2A:CE61   8   8   LDX #$00
2A:CE63   8   8   LDA $D870,X       ; Read the byte list in data bank $06.
2A:CE66   8   8   BMI $2A:CE95      ; A negative byte ends the list and selects the smaller descriptor.
2A:CE68   8   8   INX
2A:CE69   8   8   CMP $1F2F
2A:CE6C   8   8   BNE $2A:CE63      ; Continue until the preliminary ID matches or $FF ends the list.
2A:CE6E   8   8   JSL $08D79A       ; Run the shared receiver again using the larger area. It begins its own slot scan.
2A:CE72   8   8   BEQ $2A:CEBE      ; A rejected hit skips the reaction.
2A:CE74   8   8   LDA #$1E
2A:CE76   8   8   STA $39           ; Set a 30-call timer before this visit reaches the decrement.
2A:CE78   8   8   LDA #$02
2A:CE7A   8   8   STA $0000         ; Prepare attribute addition two for the small effects.
2A:CE7D   8   8   LDY #$0C
2A:CE7F   8   8   JSL $2AD034       ; Request subtype $8C.
2A:CE83   8   8   LDY #$0D
2A:CE85   8   8   JSL $2AD034       ; Request subtype $8D.
2A:CE89   8   8   LDA $02
2A:CE8B   8   8   STA $3B           ; Save the interrupted action.
2A:CE8D   8   8   LDA #$04
2A:CE8F   8   8   STA $02           ; Enter action four and reset its nested phase.
2A:CE91   8   8   STZ $03
2A:CE93   8   8   BRA $2A:CEBE      ; Join the common HP test.
```

### 2A:CE95

Recheck unmatched weapons against the central area.

```asm
; Source    M   X   Instruction       Interpretation
2A:CE95   8   8   LDA #$08
2A:CE97   8   8   STA $28           ; Start with receiver row eight.
2A:CE99   8   8   LDX $39
2A:CE9B   8   8   BEQ $2A:CEA1      ; Use row five if a prior hit timer is active.
2A:CE9D   8   8   LDA #$05
2A:CE9F   8   8   STA $28
2A:CEA1   8   8   REP #$20
2A:CEA3  16   8   LDA #$D866        ; Replace the descriptor with $D866.
2A:CEA6  16   8   STA $20
2A:CEA8  16   8   SEP #$20
2A:CEAA   8   8   JSL $08D79A       ; The receiver can see a different overlapping slot after the area changes.
2A:CEAE   8   8   BEQ $2A:CEBE      ; No accepted hit skips the timer and state writes.
2A:CEB0   8   8   LDA #$3C
2A:CEB2   8   8   STA $39           ; Start at 60, twice the listed-weapon value.
2A:CEB4   8   8   LDA $02
2A:CEB6   8   8   STA $3B           ; Save the old action.
2A:CEB8   8   8   LDA #$04
2A:CEBA   8   8   STA $02           ; Select the same reaction action and reset its phase.
2A:CEBC   8   8   STZ $03
```

### 2A:CEBE

Check HP before the threshold and timing helpers.

```asm
; Source    M   X   Instruction       Interpretation
2A:CEBE   8   8   LDA $27
2A:CEC0   8   8   AND #$7F          ; Only the low seven bits count as HP.
2A:CEC2   8   8   BNE $2A:CECA      ; Nonzero HP keeps the current major phase.
2A:CEC4   8   8   LDA #$04
2A:CEC6   8   8   STA $01           ; Zero HP arms phase four and clears its action.
2A:CEC8   8   8   STZ $02
2A:CECA   8   8   JSR $D089         ; The threshold routine still runs on this lethal visit.
2A:CECD   8   8   JSR $D065         ; Step the hit timer, including the visit that set it.
2A:CED0   8   8   JSL $00D859       ; Request normal presentation before the next major dispatch.
2A:CED4   8   8   RTS
```

### 2A:CEDB

Request the opening child.

```asm
; Source    M   X   Instruction       Interpretation
2A:CEDB   8   8   JSL $00DAE5       ; The same allocator widens indexes and sets Z on success.
```

### 2A:CEDF

Advance the opening even without a free slot.

```asm
; Source    M   X   Instruction       Interpretation
2A:CEDF   8  16   BNE $2A:CEE9      ; Failure skips the child writes and continues with action two.
2A:CEE1   8  16   INC $0000,X       ; Set the selected header active.
2A:CEE4   8  16   LDA #$4C
2A:CEE6   8  16   STA $000A,X       ; The only other child store is ID $4C.
2A:CEE9   8  16   SEP #$30          ; Restore byte indexes and accumulator.
2A:CEEB   8   8   LDA #$02
2A:CEED   8   8   STA $02           ; Select normal action and clear the step. This opening path does not retry on the next call.
2A:CEEF   8   8   STZ $03
2A:CEF1   8   8   JSL $08C673       ; Advance the script.
2A:CEF5   8   8   RTS
```

### 2A:CEF6

Advance the normal action.

```asm
; Source    M   X   Instruction       Interpretation
2A:CEF6   8   8   JSL $08C673       ; No body movement is integrated in this action.
2A:CEFA   8   8   RTS
```

### 2A:CEFB

Dispatch the hit reaction.

```asm
; Source    M   X   Instruction       Interpretation
2A:CEFB   8   8   LDX $03
2A:CEFD   8   8   JMP ($CF00,X)     ; Step zero enters the selector change. Step two begins at the bit test.
```

### 2A:CF04

Resume the saved action on terminal animation flags.

```asm
; Source    M   X   Instruction       Interpretation
2A:CF04   8   8   LDA #$02
2A:CF06   8   8   STA $03           ; Advance to the second reaction step.
2A:CF08   8   8   LDA #$01
2A:CF0A   8   8   JSL $08C690       ; Select script one and immediately inspect its flags.
2A:CF0E   8   8   BIT $0F
2A:CF10   8   8   BPL $2A:CF1C      ; Bit 7 clear leaves the action unchanged.
2A:CF12   8   8   LDA $3B
2A:CF14   8   8   STA $02           ; Restore the action saved before the hit.
2A:CF16   8   8   LDA #$00
2A:CF18   8   8   JSL $08C690       ; Select script zero.
2A:CF1C   8   8   JSL $08C673       ; Both paths advance the current script.
2A:CF20   8   8   RTS
```

### 2A:D001

Find the first overlapping eligible weapon.

```asm
; Source    M   X   Instruction       Interpretation
2A:D001   8   8   REP #$50          ; Widen indexes and clear V. A is a byte at entry.
2A:D003   8  16   LDX #$10D8        ; Start at $10D8. The unsigned limit $1318 excludes the tenth $40-byte slot.
2A:D006   8  16   SEP #$20
2A:D008   8  16   LDA $0000,X
2A:D00B   8  16   BEQ $2A:D023      ; Skip an inactive record.
2A:D00D   8  16   LDA $0030,X
2A:D010   8  16   BNE $2A:D023      ; Also skip nonzero +$30.
2A:D012   8  16   JSL $08D865       ; The overlap service returns carry set on contact and preserves the slot in X.
2A:D016   8  16   BCC $2A:D023      ; Continue on carry clear.
2A:D018   8  16   LDA $000A,X       ; Read +$0A from the first eligible overlap.
2A:D01B   8  16   SEP #$30
2A:D01D   8   8   STA $1F2F         ; Publish its ID at $1F2F and return one.
2A:D020   8   8   LDA #$01
2A:D022   8   8   RTL
```

### 2A:D023

Advance the preliminary weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
2A:D023   8  16   REP #$21          ; Select word A and clear carry.
2A:D025  16  16   TXA
2A:D026  16  16   ADC #$0040        ; Step X by $40.
2A:D029  16  16   TAX
2A:D02A  16  16   CMP #$1318
2A:D02D  16  16   BCC $2A:D006      ; Continue below $1318. Each iteration narrows A at $D006.
2A:D02F  16  16   SEP #$30
2A:D031   8   8   LDA #$00          ; Return zero on exhaustion without clearing the previous ID.
2A:D033   8   8   RTL
```

### 2A:D065

Blink attributes while counting down.

```asm
; Source    M   X   Instruction       Interpretation
2A:D065   8   8   LDA $39
2A:D067   8   8   BEQ $2A:D088      ; Zero bypasses all work.
2A:D069   8   8   LDA $11
2A:D06B   8   8   AND #$F1
2A:D06D   8   8   ORA $33
2A:D06F   8   8   STA $11           ; Restore saved bits 1 through 3.
2A:D071   8   8   LDA $09CC
2A:D074   8   8   LSR A
2A:D075   8   8   LSR A
2A:D076   8   8   BCC $2A:D07C      ; After two shifts carry holds bit 1 of the shared tick.
2A:D078   8   8   LDA #$0E
2A:D07A   8   8   TRB $11           ; Clear the three bits on the set half of the cycle.
2A:D07C   8   8   DEC $39           ; Preloaded values 30 and 60 become 29 and 59 in the same combat call.
2A:D07E   8   8   BNE $2A:D088      ; A nonzero result retains the current appearance.
2A:D080   8   8   LDA $11
2A:D082   8   8   AND #$F1
2A:D084   8   8   ORA $33
2A:D086   8   8   STA $11           ; At expiry restore the saved bits unconditionally.
2A:D088   8   8   RTS
```

### 2A:D089

Apply the one-time change below ten HP.

```asm
; Source    M   X   Instruction       Interpretation
2A:D089   8   8   LDA $27
2A:D08B   8   8   AND #$7F
2A:D08D   8   8   LDX $3A
2A:D08F   8   8   CMP $D884,X       ; Compare seven-bit HP with threshold $0A followed by $00.
2A:D092   8   8   BPL $2A:D0D3      ; The first threshold admits values 0 through 9. The second rejects all seven-bit values.
2A:D094   8   8   LDA #$02
2A:D096   8   8   STA $0000         ; Set attribute addition two.
2A:D099   8   8   LDY #$0C
2A:D09B   8   8   JSL $2AD034       ; First of two $8C requests.
2A:D09F   8   8   LDY #$0C
2A:D0A1   8   8   JSL $2AD034       ; Second $8C.
2A:D0A5   8   8   LDY #$0D
2A:D0A7   8   8   JSL $2AD034       ; First of three $8D requests.
2A:D0AB   8   8   LDY #$0D
2A:D0AD   8   8   JSL $2AD034       ; Second $8D.
2A:D0B1   8   8   LDY #$0D
2A:D0B3   8   8   JSL $2AD034       ; Third $8D.
2A:D0B7   8   8   REP #$20
2A:D0B9  16   8   LDA $05
2A:D0BB  16   8   AND #$FFF0
2A:D0BE  16   8   STA $002C         ; Round X down to a 16-pixel boundary in $002C.
2A:D0C1  16   8   LDA $08
2A:D0C3  16   8   AND #$FFF0
2A:D0C6  16   8   STA $002E         ; Do the same for Y in $002E.
2A:D0C9  16   8   SEP #$20
2A:D0CB   8   8   LDA #$0C
2A:D0CD   8   8   JSL $2AA811       ; Apply command $0C for the current stage.
2A:D0D1   8   8   INC $3A           ; Advance the threshold index even after a failed small allocation.
2A:D0D3   8   8   RTS
```

### 2A:D034

Begin one optional small-effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
2A:D034   8   8   PHP               ; Preserve the incoming status around this service.
2A:D035   8   8   SEP #$30
2A:D037   8   8   JSL $00DA97       ; Search forty $20-byte records at $1818 through $1CF8. X is a word on return.
```

### 2A:D03B

Populate a small record only after a successful search.

```asm
; Source    M   X   Instruction       Interpretation
2A:D03B   8  16   BNE $2A:D063      ; Failure jumps to PLP with byte A. Success reaches PLP with word A.
2A:D03D   8  16   INC $0000,X       ; Activate the free record.
2A:D040   8  16   LDA #$37
2A:D042   8  16   STA $000A,X       ; Assign small type $37.
2A:D045   8  16   LDA $11
2A:D047   8  16   CLC
2A:D048   8  16   ADC $0000
2A:D04B   8  16   STA $0011,X       ; Add scratch byte $0000 to parent attributes. This is addition, not a logical OR.
2A:D04E   8  16   TYA
2A:D04F   8  16   ORA #$80
2A:D051   8  16   STA $000B,X       ; Store the argument from Y with bit 7 set.
2A:D054   8  16   REP #$20
2A:D056  16  16   STZ $000C,X       ; Clear the word at +$0C.
2A:D059  16  16   LDA $05
2A:D05B  16  16   STA $0005,X       ; Copy integer X.
2A:D05E  16  16   LDA $08
2A:D060  16  16   STA $0008,X       ; Copy integer Y.
2A:D063  16  16   PLP               ; Restore the caller widths.
```

### 2A:D064

Return from the effect helper.

```asm
; Source    M   X   Instruction       Interpretation
2A:D064   8   8   RTL               ; The reviewed callers use byte widths.
```

### 2A:CF21

Run the defeat action before testing tick parity.

```asm
; Source    M   X   Instruction       Interpretation
2A:CF21   8   8   LDX $02
2A:CF23   8   8   JSR ($CF32,X)     ; Dispatch by +$02 using three words.
2A:CF26   8   8   LDA $09CC
2A:CF29   8   8   AND #$01
2A:CF2B   8   8   BEQ $2A:CF31      ; Even ticks skip the presentation request.
2A:CF2D   8   8   JSL $00D859       ; Odd ticks call the shared service after the selected action returns.
2A:CF31   8   8   RTS
```

### 2A:CF38

Signal the child and run the 120-call countdown.

```asm
; Source    M   X   Instruction       Interpretation
2A:CF38   8   8   LDA #$02
2A:CF3A   8   8   STA $02           ; Continue at action two on the next visit.
2A:CF3C   8   8   LDA #$00
2A:CF3E   8   8   JSL $08C690       ; Restart script zero.
2A:CF42   8   8   LDA $33
2A:CF44   8   8   TSB $11           ; Merge the saved attributes.
2A:CF46   8   8   INC $1F53         ; Advance $1F53 from zero to one if no other writer intervened.
2A:CF49   8   8   LDA #$78
2A:CF4B   8   8   STA $34           ; Set the countdown to 120.
2A:CF4D   8   8   DEC $34           ; The first decrement occurs on the entry visit.
2A:CF4F   8   8   BNE $2A:CF55      ; Zero schedules the final action for the next dispatch.
2A:CF51   8   8   LDA #$04
2A:CF53   8   8   STA $02           ; Set action four before testing the remaining count.
2A:CF55   8   8   LDA $34
2A:CF57   8   8   AND #$03
2A:CF59   8   8   BNE $2A:CF6C      ; Counts divisible by four include zero. This gives 30 pairs of attempts over 120 calls.
2A:CF5B   8   8   LDA #$02
2A:CF5D   8   8   STA $0000         ; Use attribute addition two.
2A:CF60   8   8   LDY #$0C
2A:CF62   8   8   JSL $2AD034       ; Request $8C.
2A:CF66   8   8   LDY #$0D
2A:CF68   8   8   JSL $2AD034       ; Request $8D.
2A:CF6C   8   8   REP #$20
2A:CF6E  16   8   STZ $0000         ; Clear both origin offsets.
2A:CF71  16   8   STZ $0002
2A:CF74  16   8   LDA #$0012
2A:CF77  16   8   STA $0004         ; Set X mask $0012.
2A:CF7A  16   8   LDA #$0020
2A:CF7D  16   8   STA $0006         ; Set Y mask $0020.
2A:CF80  16   8   SEP #$20
2A:CF82   8   8   LDA #$07
2A:CF84   8   8   STA $0008         ; Supply tick mask seven.
2A:CF87   8   8   JSL $08E10B       ; The common service tests $09CC against this mask before its random-position effect.
2A:CF8B   8   8   RTS
```

### 2A:CF8C

Finish the encounter and release the upper camera request.

```asm
; Source    M   X   Instruction       Interpretation
2A:CF8C   8   8   STZ $0000         ; Set attribute addition to zero.
2A:CF8F   8   8   LDY #$09
2A:CF91   8   8   JSL $2AD034       ; Request $89.
2A:CF95   8   8   LDY #$0A
2A:CF97   8   8   JSL $2AD034       ; Request $8A.
2A:CF9B   8   8   LDY #$0B
2A:CF9D   8   8   JSL $2AD034       ; First of three $8B requests.
2A:CFA1   8   8   LDY #$0B
2A:CFA3   8   8   JSL $2AD034       ; Second $8B.
2A:CFA7   8   8   LDY #$0B
2A:CFA9   8   8   JSL $2AD034       ; Third $8B.
2A:CFAD   8   8   REP #$20
2A:CFAF  16   8   LDA $35
2A:CFB1  16   8   STA $1E70         ; Restore saved $1E70. There is no corresponding restore of $1E6E here.
2A:CFB4  16   8   LDA $05
2A:CFB6  16   8   AND #$FFF0
2A:CFB9  16   8   STA $002C         ; Set the aligned X anchor.
2A:CFBC  16   8   LDA $08
2A:CFBE  16   8   AND #$FFF0
2A:CFC1  16   8   STA $002E         ; Set the aligned Y anchor.
2A:CFC4  16   8   SEP #$20
2A:CFC6   8   8   LDA #$0D
2A:CFC8   8   8   JSL $2AA811       ; Stage command $0D writes zero across the same seven rows.
2A:CFCC   8   8   INC $1F53         ; Increment the shared signal again, normally to two.
2A:CFCF   8   8   LDA #$01
2A:CFD1   8   8   JSL $08DFF5       ; Request drop row one.
2A:CFD5   8   8   JSL $00DB5C       ; Clear the parent header, state and +$0E word via the shared retirement service.
2A:CFD9   8   8   RTS
```

### 2A:A811

Resolve the two stage-specific command pointers.

```asm
; Source    M   X   Instruction       Interpretation
2A:A811   8   8   PHP
2A:A812   8   8   SEP #$30
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A             ; Double the caller selector byte and transfer it to Y.
2A:A819   8   8   TAY
2A:A81A   8   8   PHD
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Select DBR $04.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; Use direct page zero for the command interpreter.
2A:A824   8   8   REP #$31
2A:A826  16  16   LDA $1FAD
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A             ; Double stage six to $000C.
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; Add $0040 from $04:DE30 to twice the command.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Offsets $58 and $5A select $04:DE7C and $04:DE7E.
2A:A836  16  16   STA $20           ; Retain the bank-$04 command pointer.
```

### 2A:A873

Read horizontal run descriptors for these commands.

```asm
; Source    M   X   Instruction       Interpretation
2A:A873  16  16   LDA ($20),Y
2A:A875  16  16   AND #$007F
2A:A878  16  16   BEQ $2A:A8EB      ; Zero terminates after seven records.
2A:A87A  16  16   LSR A
2A:A87B  16  16   BCC $2A:A886      ; Control $88 gives four cells and a zero axis bit, retaining horizontal advancement.
2A:A87D  16  16   LDX #$0001
2A:A880  16  16   INC $1FE6
2A:A883  16  16   INC $1FE6
2A:A886  16  16   STX $08
2A:A888  16  16   STA $0A           ; Save the count.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4         ; Preserve the high and low control bits.
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C           ; Each record begins 32 pixels left of the anchor.
2A:A898  16  16   STA $00
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E           ; Signed Y offsets step by 16 from -48 through +48.
2A:A8A1  16  16   STA $02
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; Add the relative payload word to the command base.
2A:A8AA  16  16   STA $24           ; Command $0D reuses its same four zero words for every row.
```

### 2A:A8C2

Write each map word and advance the selected axis.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8C2  16  16   LDA ($24)
2A:A8C4  16  16   STA $7E2800,X     ; Write the selected word to the WRAM map.
2A:A8C8  16  16   JSR $A8EF         ; Run the common map update helper.
2A:A8CB  16  16   INC $24           ; Advance the payload by one word.
2A:A8CD  16  16   INC $24
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6         ; Zero selects the X coordinate.
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010
2A:A8D9  16  16   STA $00,X         ; Advance that coordinate by sixteen pixels.
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A
2A:A8DE  16  16   BNE $2A:A8AE      ; Continue the row until all four cells are processed.
```

### 80:FDD6

Resolve a dynamically created $4C actor.

```asm
; Source    M   X   Instruction       Interpretation
80:FDD6   8   8   JSL $298FC3       ; The $4C bridge invokes the bank-$29 controller. The ordinary event lists contained no placed $4C.
80:FDDA   8   8   RTS
```

### 29:8FC3

Dispatch the secondary actor.

```asm
; Source    M   X   Instruction       Interpretation
29:8FC3   8   8   LDX $01
29:8FC5   8   8   JMP ($8FC8,X)     ; The three entries select initialization, active movement and defeat.
```

### 29:8FCE

Initialize the child and poll the shared byte after movement.

```asm
; Source    M   X   Instruction       Interpretation
29:8FCE   8   8   JSL $00DA22       ; Common setup writes major phase two.
29:8FD2   8   8   LDA $11
29:8FD4   8   8   AND #$0E
29:8FD6   8   8   STA $38           ; Save attribute bits 1 through 3.
29:8FD8   8   8   LDA #$7F
29:8FDA   8   8   STA $27           ; Set HP $7F.
29:8FDC   8   8   LDA #$02
29:8FDE   8   8   STA $26           ; Set contact damage two.
29:8FE0   8   8   LDA #$02
29:8FE2   8   8   STA $12           ; Set +$12 to two and clear +$28.
29:8FE4   8   8   STZ $28
29:8FE6   8   8   REP #$20
29:8FE8  16   8   LDA #$D664
29:8FEB  16   8   STA $20           ; Select descriptor $D664.
29:8FED  16   8   LDA #$0004
29:8FF0  16   8   STA $33           ; Seed direction four and clear the adjacent byte.
29:8FF2  16   8   SEP #$20
29:8FF4   8   8   LDA $38
29:8FF6   8   8   TSB $11           ; Merge the saved attributes.
29:8FF8   8   8   LDX $02
29:8FFA   8   8   JSR ($9014,X)     ; Run the opening or attack action.
29:8FFD   8   8   LDA $1F53         ; Read the shared signal after that action.
29:9000   8   8   BEQ $29:9008      ; Any nonzero value triggers the defeat transition.
29:9002   8   8   LDA #$04
29:9004   8   8   STA $01           ; Set major phase four and clear the action.
29:9006   8   8   STZ $02
29:9008   8   8   JSL $08D752       ; Contact still runs on this transition.
29:900C   8   8   JSL $08D79A       ; Run the weapon service.
29:9010   8   8   JML $00D859       ; Tail-call presentation.
```

### 29:9018

Dispatch the child opening.

```asm
; Source    M   X   Instruction       Interpretation
29:9018   8   8   LDX $03
29:901A   8   8   JMP ($901D,X)     ; Offset zero sets position. Offset two enters the countdown.
```

### 29:9021

Start at the fixed placement and consume the first duration.

```asm
; Source    M   X   Instruction       Interpretation
29:9021   8   8   LDA #$02
29:9023   8   8   STA $03           ; Select step two.
29:9025   8   8   REP #$20
29:9027  16   8   LDA #$0BB0
29:902A  16   8   STA $05           ; Write integer X = $0BB0 directly, independent of the actor that requested this slot.
29:902C  16   8   LDA #$038C
29:902F  16   8   STA $08           ; Write integer Y = $038C, matching the placed $53 origin.
29:9031  16   8   SEP #$20
29:9033   8   8   JSR $924A         ; Select the orientation script.
29:9036   8   8   JSR $9298         ; Set the opening velocity.
29:9039   8   8   STZ $39           ; Zero the duration index and initialize the countdown to one.
29:903B   8   8   STZ $3A
29:903D   8   8   INC $3A
29:903F   8   8   DEC $3A           ; Decrement on entry.
29:9041   8   8   BNE $29:905C      ; A remaining duration skips the next table read.
29:9043   8   8   LDX $39
29:9045   8   8   LDA $D66E,X       ; Read the next byte from $06:D66E.
29:9048   8   8   BPL $29:9051      ; A negative byte ends the opening. The first 26 positive durations sum to 75.
29:904A   8   8   LDA #$02
29:904C   8   8   STA $02           ; Enter the attack action, reset its step and return before movement.
29:904E   8   8   STZ $03
29:9050   8   8   RTS
```

### 29:9051

Rotate through timed segments.

```asm
; Source    M   X   Instruction       Interpretation
29:9051   8   8   STA $3A           ; Reload the duration.
29:9053   8   8   INC $39           ; Advance the table index.
29:9055   8   8   LDA $33
29:9057   8   8   DEC A
29:9058   8   8   AND #$1F
29:905A   8   8   STA $33           ; Decrement direction modulo 32.
29:905C   8   8   JSL $00D9AF       ; Apply the existing velocity before recomputing it.
29:9060   8   8   JSR $924A         ; Update the orientation selector.
29:9063   8   8   JSR $9298         ; Rebuild the velocity for the following movement.
29:9066   8   8   JSL $08C673       ; Advance the script.
29:906A   8   8   RTS
```

### 29:906B

Select attack initialization, movement or pause.

```asm
; Source    M   X   Instruction       Interpretation
29:906B   8   8   LDX $03
29:906D   8   8   JMP ($9070,X)     ; Three program-bank words indexed by step 0, 2 and 4.
```

### 29:9076

Move, request a trail on odd ticks and launch at timeout.

```asm
; Source    M   X   Instruction       Interpretation
29:9076   8   8   LDA #$04
29:9078   8   8   STA $03           ; Set step four and seed the word at +$39 to one.
29:907A   8   8   STZ $39
29:907C   8   8   STZ $3A
29:907E   8   8   INC $39
29:9080   8   8   JSL $00D9AF       ; Move on entry.
29:9084   8   8   LDA $09CC
29:9087   8   8   AND #$01
29:9089   8   8   BEQ $29:90B2      ; Skip the trail request on even global ticks.
29:908B   8   8   REP #$10
29:908D   8  16   STZ $0000         ; Set the trail argument to zero.
29:9090   8  16   REP #$20
29:9092  16  16   STZ $0002         ; Clear both coordinate offsets.
29:9095  16  16   STZ $0004
29:9098  16  16   SEP #$20
29:909A   8  16   LDA $11
29:909C   8  16   STA $0006         ; Pass current attributes.
29:909F   8  16   JSR $920F         ; Request small type $3A.
29:90A2   8  16   LDA #$00
29:90A4   8  16   XBA
29:90A5   8  16   LDA $33
29:90A7   8  16   AND #$FE
29:90A9   8  16   TAY
29:90AA   8  16   LDA $D689,Y
29:90AD   8  16   STA $001A,X       ; The caller writes a selector using the returned X without testing allocation success.
29:90B0   8  16   SEP #$10
29:90B2   8   8   REP #$20
29:90B4  16   8   DEC $39           ; Decrement the word timer.
29:90B6  16   8   SEP #$20
29:90B8   8   8   BNE $29:90C5      ; Nonzero skips the shot.
29:90BA   8   8   JSR $91AB         ; Attempt projectile $24 even on the first call of this attack.
29:90BD   8   8   LDA #$30
29:90BF   8   8   STA $39           ; Start a 48-call wait regardless of availability.
29:90C1   8   8   LDA #$04
29:90C3   8   8   STA $03           ; Select the pause.
29:90C5   8   8   JSL $08C673       ; Advance the script.
29:90C9   8   8   RTS
```

### 29:90CA

Count down the pause as a byte.

```asm
; Source    M   X   Instruction       Interpretation
29:90CA   8   8   DEC $39
29:90CC   8   8   BEQ $29:90D1      ; Zero selects a fresh target.
29:90CE   8   8   JMP $915C         ; Otherwise proceed directly to script advancement.
```

### 29:90D1

Choose camera-relative target coordinates and travel time.

```asm
; Source    M   X   Instruction       Interpretation
29:90D1   8   8   JSL $08CB42       ; Use a fresh random byte for X.
29:90D5   8   8   STA $4202
29:90D8   8   8   LDA #$A0
29:90DA   8   8   STA $4203         ; Multiply by 160 through the hardware port.
29:90DD   8   8   REP #$20
29:90DF  16   8   LDA $1E5D
29:90E2  16   8   CLC
29:90E3  16   8   ADC #$0010
29:90E6  16   8   STA $0000         ; Bias by camera X plus 16.
29:90E9  16   8   LDA $4217
29:90EC  16   8   AND #$00FF
29:90EF  16   8   ADC $0000
29:90F2  16   8   STA $34           ; Store X plus the high product byte, giving offsets 16 through 175 at ordinary coordinates.
29:90F4  16   8   SEP #$20
29:90F6   8   8   JSL $08CB42       ; Draw independently for Y.
29:90FA   8   8   STA $4202
29:90FD   8   8   LDA #$60
29:90FF   8   8   STA $4203         ; Multiply by 96.
29:9102   8   8   REP #$20
29:9104  16   8   LDA $1E60
29:9107  16   8   CLC
29:9108  16   8   ADC #$0010
29:910B  16   8   STA $0000
29:910E  16   8   LDA $4217
29:9111  16   8   AND #$00FF
29:9114  16   8   ADC $0000
29:9117  16   8   STA $36           ; The corresponding Y offsets are 16 through 111.
29:9119  16   8   SEP #$20
29:911B   8   8   JSR $9266         ; Derive direction from player position relative to the target.
29:911E   8   8   JSR $924A         ; Select the corresponding orientation.
29:9121   8   8   JSR $92CF         ; Compute travel velocity from current position and target.
29:9124   8   8   REP #$20
29:9126  16   8   LDA $34
29:9128  16   8   SEC
29:9129  16   8   SBC $05
29:912B  16   8   STA $7F80         ; Submit target X minus current X.
29:912E  16   8   LDA $36
29:9130  16   8   SEC
29:9131  16   8   SBC $08
29:9133  16   8   STA $7F83         ; Submit target Y minus current Y.
29:9136  16   8   SEP #$20
29:9138   8   8   STZ $7F82
29:913B   8   8   STZ $7F85
29:913E   8   8   LDA #$02
29:9140   8   8   LDY #$15
29:9142   8   8   JSL $7E2683       ; Call the WRAM service with Y = $15.
29:9146   8   8   REP #$20
29:9148  16   8   LDA $7F80
29:914B  16   8   LSR A
29:914C  16   8   LSR A
29:914D  16   8   STA $39           ; Use the returned word shifted right twice as duration.
29:914F  16   8   BNE $29:9156      ; Retain nonzero durations.
29:9151  16   8   LDA #$0010
29:9154  16   8   STA $39           ; Substitute sixteen when the shifted value was zero.
29:9156  16   8   SEP #$20
29:9158   8   8   LDA #$02
29:915A   8   8   STA $03           ; Select step two for movement.
29:915C   8   8   JSL $08C673       ; Advance the script.
29:9160   8   8   RTS
```

### 29:91AB

Search the eight projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
29:91AB   8   8   PHP
29:91AC   8   8   SEP #$20
29:91AE   8   8   JSL $00DB1C       ; Save status first. The service scans $1318 through $14D8 at stride $40 and returns X16.
```

### 29:91B2

Create a projectile at a direction-dependent offset.

```asm
; Source    M   X   Instruction       Interpretation
29:91B2   8  16   BNE $29:920D      ; A full pool skips the writes.
29:91B4   8  16   INC $0000,X       ; Activate a free slot.
29:91B7   8  16   LDA #$24
29:91B9   8  16   STA $000A,X       ; Store type $24 and clear the variant.
29:91BC   8  16   STZ $000B,X
29:91BF   8  16   LDA $11
29:91C1   8  16   STA $0011,X       ; Copy attributes.
29:91C4   8  16   LDA #$00
29:91C6   8  16   XBA
29:91C7   8  16   LDA $33
29:91C9   8  16   AND #$1E          ; Mask direction to an even offset into sixteen signed byte pairs.
29:91CB   8  16   TAY
29:91CC   8  16   LDA $D6A9,Y       ; Read X offset at $06:D6A9 plus Y.
29:91CF   8  16   STA $0002
29:91D2   8  16   STZ $0003
29:91D5   8  16   BIT $0002
29:91D8   8  16   BPL $29:91DF      ; Sign-extend negative values.
29:91DA   8  16   LDA #$FF
29:91DC   8  16   STA $0003
29:91DF   8  16   LDA $D6AA,Y       ; Read the adjacent Y offset.
29:91E2   8  16   STA $0004
29:91E5   8  16   STZ $0005
29:91E8   8  16   BIT $0004
29:91EB   8  16   BPL $29:91F2      ; Sign-extend it independently.
29:91ED   8  16   LDA #$FF
29:91EF   8  16   STA $0005
29:91F2   8  16   REP #$20
29:91F4  16  16   LDA $05
29:91F6  16  16   CLC
29:91F7  16  16   ADC $0002
29:91FA  16  16   STA $0005,X       ; Set projectile integer X.
29:91FD  16  16   LDA $08
29:91FF  16  16   CLC
29:9200  16  16   ADC $0004
29:9203  16  16   STA $0008,X       ; Set projectile integer Y.
29:9206  16  16   SEP #$20
29:9208   8  16   LDA $33
29:920A   8  16   STA $0038,X       ; Copy the unmasked direction into projectile +$38.
29:920D   8  16   PLP               ; Restore caller status.
```

### 29:920E

Return from the shot attempt.

```asm
; Source    M   X   Instruction       Interpretation
29:920E   8   8   RTS               ; The caller has byte A and indexes.
```

### 29:9161

Dispatch child defeat.

```asm
; Source    M   X   Instruction       Interpretation
29:9161   8   8   LDX $02
29:9163   8   8   JSR ($9172,X)     ; Use the three-entry table for setup, waiting and falling.
29:9166   8   8   LDA $09CC
29:9169   8   8   AND #$01
29:916B   8   8   BEQ $29:9171      ; Only odd ticks request presentation.
29:916D   8   8   JML $00D859       ; Tail-call the camera service.
```

### 29:9178

Wait for the second shared signal.

```asm
; Source    M   X   Instruction       Interpretation
29:9178   8   8   LDA #$02
29:917A   8   8   STA $02           ; Enter wait action two.
29:917C   8   8   REP #$20
29:917E  16   8   STZ $1A           ; Stop both velocity components.
29:9180  16   8   STZ $1C
29:9182  16   8   SEP #$20
29:9184   8   8   LDA #$20
29:9186   8   8   STA $1E           ; Set downward acceleration to 32 subpixels per update squared.
29:9188   8   8   LDA $1F53
29:918B   8   8   CMP #$02
29:918D   8   8   BNE $29:9193      ; Require exactly two, including on this initial visit.
29:918F   8   8   LDA #$04
29:9191   8   8   STA $02           ; Schedule falling action four for the next visit.
29:9193   8   8   RTS
```

### 29:9194

Fall until landing, then retire.

```asm
; Source    M   X   Instruction       Interpretation
29:9194   8   8   JSL $00D98D       ; Integrate gravity and position.
29:9198   8   8   JSL $08CD5E       ; Resolve terrain.
29:919C   8   8   LDA $2B
29:919E   8   8   AND #$04
29:91A0   8   8   BEQ $29:91AA      ; Bit two clear leaves the actor falling.
29:91A2   8   8   JSL $08E0F0       ; On landing request an explosion.
29:91A6   8   8   JSL $00DB5C       ; Clear the slot.
29:91AA   8   8   RTS
```

### 29:9171

Return on even ticks.

```asm
; Source    M   X   Instruction       Interpretation
29:9171   8   8   RTL               ; No presentation call on this branch.
```

## Sources

- `docs/bosses/X2.md`
- `docs/development/optional-native-glitches.md`
- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Enemies.X2/Module.cs`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/bosses/review/morph-moth/Terrain.md`

## Open questions

- Static code and placement evidence only. Player X already beyond 2864 on the first ready visit leaves the camera request unchanged in the normal stage range. Later visits can retest. Neither the event admission tick nor the reported lag-related skip follows from that inequality alone. No gameplay, lag, rendering or collision capture was made.
- XSharp.Bosses.X2/Module.cs has no explicit $53 registration. The inventory marks the encounter missing. The authored event is evidence of package data, not of an active fight controller. No proposed skip option is treated as a normal admission rule.
- The live action uses a preliminary overlap and then calls the general weapon receiver again. Actual damage, weapon properties, competing hits and platform-specific scheduling remain external. Counts assume successive calls without another writer replacing state. No test established pool exhaustion in play.
- The map commands were checked as CPU-side tables and writes. Effects on visible tiles, collision, exact Cx4 results, projectile flight and later camera command overrides require separate evidence. The $4C child is linked here by the creation sites, fixed origin and shared signal. Other dynamic producers are not excluded.
