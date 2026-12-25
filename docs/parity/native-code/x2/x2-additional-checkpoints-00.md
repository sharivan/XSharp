# X2 — Opening sequence checkpoint selection and event handoff

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The physical stage-zero list has six entries. The default X2/00 package exports 0 through 2 and its two type 2 markers select 1 and 2. The opening sequence has separate direct writers for stage zero points 3, 4, stage five point 6 and finally stage zero point 5. Their phase offsets are $00, $08, $10 and $18. Each reaches $00:A1F0 for loading and a 256-pixel camera preload. Points 3 and 4 request type 1 actor $2A with different parameters. Player setup enters state $62 for point 3 but returns through state $18 for points 4 and 5. Distinct actors can signal completion through $1F36 bit 7. These paths establish scripted use independently of the normal respawn list.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Opening task direct page | +$38 | 1 | Outer phase. Zero enters the nested sequence. A skip sets two. | `00:8815`, `00:881D`, `00:888A` |
| Opening task direct page | +$39 | 1 | Nested phase. Zero initializes, two processes the list, four leaves it. | `00:8874`, `00:889F`, `00:8B38` |
| Opening task direct page | +$3A | 1 | Scene table byte offset from zero through $20 in steps of two. | `00:88C4`, `00:88F0`, `00:89A4`, `00:89CE`, `00:89FA`, `00:896F`, `00:898F`, `00:8998` |
| Opening task direct page | +$D6 | 2 | Saved camera Y target in pixels. Preload subtracts 256 from current Y and 288 from previous Y. | `00:A206`, `00:8921`, `00:892C` |
| Opening task direct page | +$B4 | 1 | Transition byte. Zero allows advancement. | `00:834A`, `00:8994` |
| Low memory | $1FAD | 1 | Stage byte, explicitly zero for the three requested groups and five for the intervening group. | `00:88F5`, `00:89A9`, `00:89D5`, `00:8A20`, `00:E69C` |
| Low memory | $1FB4 | 1 | Checkpoint within the selected stage. The scripted sequence writes 3, 4, 6, 5. | `00:8902`, `00:89B3`, `00:89DF`, `00:8A2A`, `00:E692`, `08:9560`, `04:D715` |
| Low memory | $1F36 | 1 | The active scene wait tests the sign bit. Player state $62, type zero $1A and type one $43 can each write $80. | `00:8987`, `08:AC39`, `08:AC5F`, `2A:F3F2`, `2A:F376` |
| Low memory | $1F3F | 1 | Bit 7 set on successful actor $2A allocation and cleared by its release phase. | `02:E7EA`, `02:E66E`, `08:AC32`, `2A:F3EB` |
| Low memory | $1F18 | 4 | Object, tile, palette and fourth selector in that order. | `00:9D7E`, `00:9D84`, `00:9D8A`, `00:9D90` |
| Low memory | $1E60 | 2 | Integer camera Y in pixels, preloaded after stage setup and clamped on overshoot. | `00:E600`, `00:A203`, `00:A20C`, `00:891E`, `00:892E` |
| ROM bank $06 | $A4DF | 12 | Six relative words, first $0098 and last $0133. The stage-zero list begins $001A bytes after $A4C5. Its last three words are at $A4E5, $A4E7 and $A4E9. | `00:E6A4`, `00:E6AC` |
| ROM bank $06 | $A5BA | 31 | Point 3. Player 4096,1408. Camera 4096,1536. Limits 0 to 7424 horizontally and 1536 vertically. Coordinates are pixels. The final bytes are $10, $0E, $40. | `00:E6AC`, `00:E5F1`, `00:E5FD`, `00:E609`, `00:E639`, `00:E64E` |
| ROM bank $06 | $A5D9 | 31 | Point 4. Stored player 4224,896. Camera 4096,1024. Stored bounds both X 4096 and both Y 2048. Initial minimum Y is 1024. Coordinates are pixels. The final bytes are $10, $0E, $40. | `00:E6AC`, `00:E5F1`, `00:E5FD`, `00:E609`, `00:E639`, `00:E64E` |
| ROM bank $06 | $A5F8 | 31 | Point 5. Stored player 4224,1920. Camera 4096,2048. Bounds both X 4096 and both Y 2048. Coordinates are pixels. The final bytes are $10, $0E, $40. | `00:E6AC`, `00:E5F1`, `00:E5FD`, `00:E609`, `00:E639`, `00:E64E` |
| Player slot $09D8 | +$02 | 1 | State $62 for point 3 and $18 for points 4 and 5 on the reviewed initialization branch. | `08:9571`, `08:C664`, `08:962F` |
| Type 1 actor $2A | +$06 | 1 | Argument zero for point 3 and one for point 4, passed to the task after expansion. | `02:E808`, `02:E62A` |
| Type 1 actor $12 | +$13 | 2 | Word seed $0698 when checkpoint equals three and $0298 otherwise. | `04:D725`, `04:D733` |
| ROM bank $29 | $D42A | 28 | Four consecutive seven-byte events at X 4224. Types and IDs in order are 0/$1A at Y 1152, 1/$12 at 1664, 3/$6D at 2112 and 1/$43 at 2176. All have subtype zero. | `00:DBA1`, `00:D005`, `00:D01C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8827` | `74 88` | `00` | `00:8874` | `00:881F` | Opening handler. |
| `00:8895` | `9D 88` | `00` | `00:889D` | `00:8876` | Initialize. |
| `00:8897` | `C4 88` | `00` | `00:88C4` | `00:8876` | Run the scene list. |
| `29:D3D1` | `F1 D3` | `29` | `29:D3F1` | `00:DBA1` | Stage-zero stream in data bank $29. |
| `00:F6A7` | `A9 F7` | `00` | `00:F7A9` | `00:D01C` | Actor $2A. |
| `00:F677` | `35 F7` | `00` | `00:F735` | `00:D01C` | Actor $12. |
| `00:F6D9` | `26 F8` | `00` | `00:F826` | `00:D01C` | Actor $43. |
| `00:F5CE` | `4E F6` | `00` | `00:F64E` | `00:D005` | Type zero $1A. |
| `08:964C` | `34 A7` | `08` | `08:A734` | `08:9631` | Player state $18. |
| `08:9696` | `EB AB` | `08` | `08:ABEB` | `08:9631` | Player state $62. |
| `2A:F29D` | `A3 F2` | `2A` | `2A:F2A3` | `2A:F29A` | Actor initialization. |
| `2A:F29F` | `BB F2` | `2A` | `2A:F2BB` | `2A:F29A` | Active actor. |
| `2A:F2CF` | `D7 F2` | `2A` | `2A:F2D7` | `2A:F2BF` | Subtype zero. |
| `00:88C9` | `EB 88` | `00` | `00:88EB` | `00:88C6` | Offset $00. Select stage zero point 3. |
| `00:88CB` | `16 89` | `00` | `00:8916` | `00:88C6` | Offset $02. Approach by 32 pixels. |
| `00:88CD` | `7E 89` | `00` | `00:897E` | `00:88C6` | Offset $04. Wait for the completion signal. |
| `00:88CF` | `94 89` | `00` | `00:8994` | `00:88C6` | Offset $06. Wait for the transition byte to clear. |
| `00:88D1` | `A2 89` | `00` | `00:89A2` | `00:88C6` | Offset $08. Select stage zero point 4. |
| `00:88D3` | `16 89` | `00` | `00:8916` | `00:88C6` | Offset $0A. Approach by 32 pixels. |
| `00:88D5` | `7E 89` | `00` | `00:897E` | `00:88C6` | Offset $0C. Wait for the completion signal. |
| `00:88D7` | `94 89` | `00` | `00:8994` | `00:88C6` | Offset $0E. Wait for the transition byte to clear. |
| `00:88D9` | `CC 89` | `00` | `00:89CC` | `00:88C6` | Offset $10. Change stage between points 4 and 5. |
| `00:88DB` | `16 89` | `00` | `00:8916` | `00:88C6` | Offset $12. Approach by 32 pixels. |
| `00:88DD` | `7E 89` | `00` | `00:897E` | `00:88C6` | Offset $14. Wait for the completion signal. |
| `00:88DF` | `94 89` | `00` | `00:8994` | `00:88C6` | Offset $16. Wait for the transition byte to clear. |
| `00:88E1` | `F8 89` | `00` | `00:89F8` | `00:88C6` | Offset $18. Select stage zero point 5. |
| `00:88E3` | `16 89` | `00` | `00:8916` | `00:88C6` | Offset $1A. Approach by 32 pixels. |
| `00:88E5` | `7E 89` | `00` | `00:897E` | `00:88C6` | Offset $1C. Wait for the completion signal. |
| `00:88E7` | `94 89` | `00` | `00:8994` | `00:88C6` | Offset $1E. Wait for the transition byte to clear. |
| `00:88E9` | `36 8B` | `00` | `00:8B36` | `00:88C6` | Offset $20. Exit the four groups. |
| `08:ABF0` | `F8 AB` | `08` | `08:ABF8` | `08:ABED` | Offset $00. Start the point 3 movement sequence. |
| `08:ABF2` | `16 AC` | `08` | `08:AC16` | `08:ABED` | Offset $02. Cross the first threshold. |
| `08:ABF4` | `32 AC` | `08` | `08:AC32` | `08:ABED` | Offset $04. Player signal during phase four. |
| `08:ABF6` | `58 AC` | `08` | `08:AC58` | `08:ABED` | Offset $06. Player signal during phase six. |
| `02:E604` | `0C E6` | `02` | `02:E60C` | `02:E601` | Offset $00. Pass the scene argument to a task. |
| `02:E606` | `38 E6` | `02` | `02:E638` | `02:E601` | Offset $02. Wait for the task. |
| `02:E608` | `42 E6` | `02` | `02:E642` | `02:E601` | Offset $04. Release the shared wait bit. |
| `2A:F2E1` | `ED F2` | `2A` | `2A:F2ED` | `2A:F2D9` | Offset $00. Initialize the phase. |
| `2A:F2E3` | `FC F2` | `2A` | `2A:F2FC` | `2A:F2D9` | Offset $02. Wait for the low five bits at $00CB. |
| `2A:F2E5` | `1F F3` | `2A` | `2A:F31F` | `2A:F2D9` | Offset $04. Count three global bytes down. |
| `2A:F2E7` | `34 F3` | `2A` | `2A:F334` | `2A:F2D9` | Offset $06. Count down before the final transition. |
| `2A:F2E9` | `5E F3` | `2A` | `2A:F35E` | `2A:F2D9` | Offset $08. Point 5 completion candidate. |
| `2A:F2EB` | `79 F3` | `2A` | `2A:F379` | `2A:F2D9` | Offset $0A. Return immediately. |
| `00:835D` | `15 88` | `00` | `00:8815` | `00:835C` | Initialize the nested dispatcher. |
| `00:88F3` | `CC A1` | `00` | `00:A1CC` | `00:88F2` | Common reset before the first three groups. |
| `00:890B` | `CE F4 2A` | encoded | `2A:F4CE` | `00:890A` | Prepare the actor request at points 3 and 4. |
| `00:8914` | `F0 A1` | `00` | `00:A1F0` | `00:8913` | Common load and scripted camera preload. |
| `00:89A7` | `CC A1` | `00` | `00:A1CC` | `00:89A6` | Common reset before the first three groups. |
| `00:89BC` | `CE F4 2A` | encoded | `2A:F4CE` | `00:89BB` | Prepare the actor request at points 3 and 4. |
| `00:89C0` | `F0 A1` | `00` | `00:A1F0` | `00:89BF` | Common load and scripted camera preload. |
| `00:89D1` | `CC A1` | `00` | `00:A1CC` | `00:89D0` | Common reset before the first three groups. |
| `00:89E8` | `CE F4 2A` | encoded | `2A:F4CE` | `00:89E7` | Prepare the actor request at points 3 and 4. |
| `00:89EC` | `F0 A1` | `00` | `00:A1F0` | `00:89EB` | Common load and scripted camera preload. |
| `00:8A3B` | `F0 A1` | `00` | `00:A1F0` | `00:8A3A` | Common load and scripted camera preload. |
| `00:A1F4` | `67 9D` | `00` | `00:9D67` | `00:A1F3` | Copy resource selectors. |
| `00:893C` | `08 D0` | `00` | `00:D008` | `00:893B` | Process the type 1 pool. |
| `00:893F` | `08 D0` | `00` | `00:D008` | `00:893E` | Process the type 1 pool. |
| `00:8942` | `08 D0` | `00` | `00:D008` | `00:8941` | Process the type 1 pool. |
| `00:8B4B` | `CC A1` | `00` | `00:A1CC` | `00:8B4A` | Common reset before the first three groups. |
| `00:9D79` | `90 E6` | `00` | `00:E690` | `00:9D78` | Resolve records relative to $06:A4C5. |
| `00:9E83` | `E2 E5` | `00` | `00:E5E2` | `00:9E82` | Seed the camera before the scripted preload. |
| `00:E5ED` | `90 E6` | `00` | `00:E690` | `00:E5EC` | Resolve records relative to $06:A4C5. |
| `00:9F34` | `8B DB` | `00` | `00:DB8B` | `00:9F33` | Read the stage event directory. |
| `2A:F4E6` | `CB E7 02` | encoded | `02:E7CB` | `2A:F4E5` | Request a type 1 slot. |
| `02:E7CC` | `97 DA 00` | encoded | `00:DA97` | `02:E7CB` | Inspect forty slot headers. |
| `00:F7AA` | `0F E5 02` | encoded | `02:E50F` | `00:F7A9` | Check actor setup. |
| `02:E514` | `FF E5` | `02` | `02:E5FF` | `02:E513` | Dispatch active phases. |
| `02:E643` | `13 E8` | `02` | `02:E813` | `02:E642` | Recognize stage zero and stage five point six. |
| `08:953C` | `86 BA` | `08` | `08:BA86` | `08:953B` | Passive player setup. |
| `08:9592` | `5B E6 00` | encoded | `00:E65B` | `08:9591` | Resolve the point 3 player fields. |
| `00:E661` | `90 E6` | `00` | `00:E690` | `00:E660` | Resolve records relative to $06:A4C5. |
| `08:BA8B` | `64 C6` | `08` | `08:C664` | `08:BA8A` | Set player state. |
| `08:AC07` | `63 AA` | `08` | `08:AA63` | `08:AC06` | First child request. |
| `08:AA64` | `97 DA 00` | encoded | `00:DA97` | `08:AA63` | Inspect forty slot headers. |
| `08:AA78` | `97 DA 00` | encoded | `00:DA97` | `08:AA77` | Inspect forty slot headers. |
| `00:F736` | `0D D7 04` | encoded | `04:D70D` | `00:F735` | Point 3 also changes actor $12. |
| `00:F64F` | `EB F3 2A` | encoded | `2A:F3EB` | `00:F64E` | Point 4 completion candidate. |
| `00:F827` | `98 F2 2A` | encoded | `2A:F298` | `00:F826` | Type 1 actor $43. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8348

Opening task entry.

```asm
; Source    M   X   Instruction       Interpretation
00:8348   8   8   LDA #$80
00:834A   8   8   STA $B4           ; Set the transition byte to $80.
00:834C   8   8   JSR $815F         ; Yield to the scheduler.
00:834F   8   8   STZ $CA
00:8351   8   8   LDA #$E0
00:8353   8   8   STA $CB
00:8355   8   8   STA $CC
00:8357   8   8   STA $CD
00:8359   8   8   STZ $1FAD         ; Clear stage before entering the sequence.
00:835C   8   8   JMP $8815         ; Jump to the opening dispatcher with A and indexes in byte mode.
```

### 00:8815

Initialize the nested dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:8815   8   8   STZ $38           ; Clear the outer phase and nested offsets.
00:8817   8   8   STZ $39
00:8819   8   8   STZ $3A
00:881B   8   8   STZ $3C
00:881D   8   8   LDX $38
00:881F   8   8   JSR ($8827,X)     ; Phase zero calls $8874 through $8827.
00:8822   8   8   JSR $815F         ; Yield after the selected handler returns.
00:8825   8   8   BRA $00:881D      ; Recheck the outer phase.
```

### 00:8874

Subphase selection and interruption.

```asm
; Source    M   X   Instruction       Interpretation
00:8874   8   8   LDX $39
00:8876   8   8   JSR ($8895,X)     ; Offset zero initializes and two runs the scene list.
00:8879   8   8   LDX $39
00:887B   8   8   BEQ $00:8894      ; Subphase zero bypasses the input test.
00:887D   8   8   LDA $AD
00:887F   8   8   BIT #$10
00:8881   8   8   BEQ $00:8894      ; Without the $10 input bit, return without forcing a phase change.
00:8883   8   8   LDA #$F1
00:8885   8   8   JSR $8507         ; Submit the transition request.
00:8888   8   8   LDA #$02
00:888A   8   8   STA $38           ; Select outer phase two and reset nested state.
00:888C   8   8   STZ $39
00:888E   8   8   STZ $3A           ; Clear the scene offset.
00:8890   8   8   STZ $3B
00:8892   8   8   STZ $3C
00:8894   8   8   RTS
```

### 00:889D

Initialize scene sequencing.

```asm
; Source    M   X   Instruction       Interpretation
00:889D   8   8   LDA #$02
00:889F   8   8   STA $39           ; Set subphase two.
00:88A1   8   8   STZ $3A           ; Select scene offset zero.
00:88A3   8   8   LDA #$3C
00:88A5   8   8   STA $D6
00:88A7   8   8   STZ $09D1
00:88AA   8   8   STZ $C4
00:88AC   8   8   STZ $C4
00:88AE   8   8   LDX #$00
00:88B0   8   8   JSR $87AF         ; First of two setup passes.
00:88B3   8   8   LDX #$01
00:88B5   8   8   JSR $87AF
00:88B8   8   8   JSR $859D
00:88BB   8   8   JSR $DA55         ; Clear player and actor work slots.
00:88BE   8   8   JSR $87FC
00:88C1   8   8   JMP $86CD         ; Tail-call the remaining setup.
```

### 00:88C4

Dispatch seventeen near pointers.

```asm
; Source    M   X   Instruction       Interpretation
00:88C4   8   8   LDX $3A           ; X already holds an even byte offset.
00:88C6   8   8   JMP ($88C9,X)     ; Four groups of four entries precede the exit at offset $20.
```

### 00:88EB

Select stage zero point 3.

```asm
; Source    M   X   Instruction       Interpretation
00:88EB   8   8   JSR $8619         ; Run the transition helper.
00:88EE   8   8   LDA #$02
00:88F0   8   8   STA $3A           ; Next visit uses approach offset two.
00:88F2   8   8   JSR $A1CC         ; Reset the scene.
00:88F5   8   8   STZ $1FAD         ; Explicitly select stage zero.
00:88F8   8   8   STZ $1FD0
00:88FB   8   8   LDY #$04
00:88FD   8   8   JSR $AFB6         ; Load group four.
00:8900   8   8   LDA #$03
00:8902   8   8   STA $1FB4         ; Store checkpoint 3.
00:8905   8   8   JSR $815F         ; Yield before the actor request.
00:8908   8   8   LDA #$00
00:890A   8   8   JSL $2AF4CE       ; Request type 1 actor $2A with argument zero.
00:890E   8   8   LDA #$25
00:8910   8   8   JSR $8465         ; Send a separate request.
00:8913   8   8   JMP $A1F0         ; Tail-call the common preload.
```

### 00:89A2

Select stage zero point 4.

```asm
; Source    M   X   Instruction       Interpretation
00:89A2   8   8   LDA #$0A
00:89A4   8   8   STA $3A           ; Set approach offset $0A.
00:89A6   8   8   JSR $A1CC         ; Reset the scene.
00:89A9   8   8   STZ $1FAD         ; Stage zero again.
00:89AC   8   8   LDY #$04
00:89AE   8   8   JSR $AFB6         ; Load group four.
00:89B1   8   8   LDA #$04
00:89B3   8   8   STA $1FB4         ; Store checkpoint 4.
00:89B6   8   8   JSR $815F
00:89B9   8   8   LDA #$01
00:89BB   8   8   JSL $2AF4CE       ; Request the same actor with argument one.
00:89BF   8   8   JSR $A1F0         ; Load the stage and preload camera Y.
00:89C2   8   8   LDA #$13
00:89C4   8   8   STA $C1           ; Set the control shadow to $13.
00:89C6   8   8   LDA #$04
00:89C8   8   8   STA $1E59         ; Write camera mode four.
00:89CB   8   8   RTS
```

### 00:89CC

Change stage between points 4 and 5.

```asm
; Source    M   X   Instruction       Interpretation
00:89CC   8   8   LDA #$12
00:89CE   8   8   STA $3A           ; Select approach offset $12.
00:89D0   8   8   JSR $A1CC
00:89D3   8   8   LDA #$05
00:89D5   8   8   STA $1FAD         ; The third group switches to stage five.
00:89D8   8   8   LDY #$0E
00:89DA   8   8   JSR $AFB6
00:89DD   8   8   LDA #$06
00:89DF   8   8   STA $1FB4         ; Six belongs to stage five, outside the stage-zero row.
00:89E2   8   8   JSR $815F
00:89E5   8   8   LDA #$0F
00:89E7   8   8   JSL $2AF4CE       ; Pass $0F to the actor request.
00:89EB   8   8   JSR $A1F0         ; Use the same preload.
00:89EE   8   8   LDA #$01
00:89F0   8   8   STA $C1
00:89F2   8   8   LDA #$04
00:89F4   8   8   STA $1E59         ; Select camera mode four.
00:89F7   8   8   RTS
```

### 00:89F8

Select stage zero point 5.

```asm
; Source    M   X   Instruction       Interpretation
00:89F8   8   8   LDA #$1A
00:89FA   8   8   STA $3A           ; Select approach offset $1A.
00:89FC   8   8   LDX #$00
00:89FE   8   8   JSR $87AF         ; Begin the two setup passes inline.
00:8A01   8   8   LDX #$01
00:8A03   8   8   JSR $87AF
00:8A06   8   8   JSR $859D
00:8A09   8   8   JSR $DA55         ; Clear work slots.
00:8A0C   8   8   JSR $87FC
00:8A0F   8   8   JSR $86CD
00:8A12   8   8   LDY #$12
00:8A14   8   8   JSL $018011       ; Request setup group $12.
00:8A18   8   8   LDY #$20
00:8A1A   8   8   JSR $AFB6         ; Request group $20.
00:8A1D   8   8   JSR $815F
00:8A20   8   8   STZ $1FAD         ; Return to stage zero.
00:8A23   8   8   LDY #$04
00:8A25   8   8   JSR $AFB6         ; Load group four.
00:8A28   8   8   LDA #$05
00:8A2A   8   8   STA $1FB4         ; Store checkpoint 5.
00:8A2D   8   8   JSR $815F
00:8A30   8   8   JSR $8A5D         ; Start three separate preparation calls. This path omits the direct $2A:F4CE request.
00:8A33   8   8   JSL $00A151       ; Invoke the long-call setup routine.
00:8A37   8   8   JSR $8A8D         ; Configure the scene.
00:8A3A   8   8   JSR $A1F0         ; Run the common preload.
00:8A3D   8   8   LDA #$04
00:8A3F   8   8   STA $1E59         ; Select camera mode four.
00:8A42   8   8   LDY #$0E
00:8A44   8   8   JSR $8713         ; Call the post-load service.
00:8A47   8   8   JSR $815F
00:8A4A   8   8   LDY #$12
00:8A4C   8   8   JSL $018011
00:8A50   8   8   STZ $00C1         ; Clear the shadow and two staging bytes.
00:8A53   8   8   STZ $0300
00:8A56   8   8   STZ $0301
00:8A59   8   8   INC $00A1         ; Increment the pending update byte.
00:8A5C   8   8   RTS
```

### 00:A1CC

Common reset before the first three groups.

```asm
; Source    M   X   Instruction       Interpretation
00:A1CC   8   8   LDX #$00
00:A1CE   8   8   JSR $87AF         ; First setup pass.
00:A1D1   8   8   LDX #$01
00:A1D3   8   8   JSR $87AF         ; Second setup pass.
00:A1D6   8   8   JSR $859D
00:A1D9   8   8   JSR $DA55         ; Clear work slots.
00:A1DC   8   8   JSR $87FC
00:A1DF   8   8   JSR $86CD
00:A1E2   8   8   LDY #$12
00:A1E4   8   8   JSL $018011       ; Select setup group $12.
00:A1E8   8   8   LDY #$20
00:A1EA   8   8   JSR $AFB6         ; Select group $20.
00:A1ED   8   8   JMP $815F         ; Return through the scheduler.
```

### 00:A1F0

Common load and scripted camera preload.

```asm
; Source    M   X   Instruction       Interpretation
00:A1F0   8   8   JSR $DB74         ; Clear the event row area.
00:A1F3   8   8   JSR $9D67         ; Enter the loader with the stage and checkpoint already selected.
00:A1F6   8   8   LDA #$04
00:A1F8   8   8   STA $1F23         ; Write four to both update bytes.
00:A1FB   8   8   STA $1F22
00:A1FE   8   8   JSR $815F         ; Yield before recording the camera.
00:A201   8   8   REP #$20
00:A203  16   8   LDA $1E60
00:A206  16   8   STA $D6           ; Save camera Y as the scene target.
00:A208  16   8   SEC
00:A209  16   8   SBC #$0100        ; Subtract 256 with carry set.
00:A20C  16   8   STA $1E60         ; Start $1E60 at target minus 256.
00:A20F  16   8   SEC
00:A210  16   8   SBC #$0020        ; Subtract another 32.
00:A213  16   8   STA $1E7C         ; Start $1E7C at target minus 288.
00:A216  16   8   SEP #$20          ; Restore byte A.
00:A218   8   8   RTS
```

### 00:8916

Approach by 32 pixels.

```asm
; Source    M   X   Instruction       Interpretation
00:8916   8   8   REP #$21          ; Widen A and clear carry.
00:8918  16   8   LDA $1E60
00:891B  16   8   ADC #$0020
00:891E  16   8   STA $1E60         ; Increase camera Y by 32.
00:8921  16   8   CMP $D6
00:8923  16   8   BEQ $00:8927      ; Equality still uses the streaming path.
00:8925  16   8   BPL $00:892C      ; A positive nonzero difference branches to the clamp for these coordinates.
00:8927  16   8   SEP #$20
00:8929   8   8   JMP $DC50         ; Scan for streamed events. Eight uninterrupted additions reach equality and the ninth takes the clamp.
```

### 00:892C

Clamp and perform three type 1 passes.

```asm
; Source    M   X   Instruction       Interpretation
00:892C  16   8   LDA $D6
00:892E  16   8   STA $1E60         ; Copy target to camera Y.
00:8931  16   8   STA $1E7C         ; Synchronize previous Y.
00:8934  16   8   SEP #$20
00:8936   8   8   PHP
00:8937   8   8   PHD
00:8938   8   8   JSR $DDDC         ; Camera update preserves status.
00:893B   8   8   JSR $D008         ; First type 1 pool visit.
00:893E   8   8   JSR $D008         ; Second visit.
00:8941   8   8   JSR $D008         ; Third visit in the same invocation.
00:8944   8   8   PLD
00:8945   8   8   PLP               ; Restore saved byte widths.
```

### 00:8946

Enter the active phase.

```asm
; Source    M   X   Instruction       Interpretation
00:8946   8   8   REP #$20
00:8948  16   8   STZ $1E80         ; Clear two words and set their partners to 224.
00:894B  16   8   LDA #$00E0
00:894E  16   8   STA $1E82
00:8951  16   8   STZ $1E84
00:8954  16   8   LDA #$00E0
00:8957  16   8   STA $1E86
00:895A  16   8   SEP #$20
00:895C   8   8   LDA $3A
00:895E   8   8   CMP #$02
00:8960   8   8   BNE $00:896F      ; Only offset two takes the next three stores.
00:8962   8   8   LDA #$1F
00:8964   8   8   STA $1E6F         ; Set the high byte of requested minimum X to $1F.
00:8967   8   8   LDA #$03
00:8969   8   8   STA $1E64         ; Set $1E64 to three.
00:896C   8   8   STA $1E62         ; Set $1E62 to three.
00:896F   8   8   INC $3A           ; Two increments advance to the wait phase.
00:8971   8   8   INC $3A
00:8973   8   8   LDA #$01
00:8975   8   8   STA $1F45         ; Set the two control bytes to one.
00:8978   8   8   STA $1F4F
00:897B   8   8   JMP $8641         ; Post the transition task.
```

### 00:897E

Wait for the completion signal.

```asm
; Source    M   X   Instruction       Interpretation
00:897E   8   8   JSR $CE73         ; Run the actor scheduler.
00:8981   8   8   JSR $DC50         ; Scan the camera strips.
00:8984   8   8   JSR $D25A         ; Run the shared display service.
00:8987   8   8   LDA $1F36
00:898A   8   8   BPL $00:8993      ; Stay in this phase while $1F36 bit 7 is clear.
00:898C   8   8   JSR $8653         ; Otherwise post the transition.
00:898F   8   8   INC $3A           ; Add two to the phase offset.
00:8991   8   8   INC $3A
00:8993   8   8   RTS
```

### 00:8994

Wait for the transition byte to clear.

```asm
; Source    M   X   Instruction       Interpretation
00:8994   8   8   LDA $B4
00:8996   8   8   BNE $00:899C      ; Nonzero $B4 delays advancement.
00:8998   8   8   INC $3A           ; Two increments select the next group or the exit.
00:899A   8   8   INC $3A
00:899C   8   8   JSR $CE73         ; Still update actors on the advancing visit.
00:899F   8   8   JMP $D25A         ; Return through the display service.
```

### 00:8B36

Exit the four groups.

```asm
; Source    M   X   Instruction       Interpretation
00:8B36   8   8   LDA #$04
00:8B38   8   8   STA $39           ; Select subphase four.
00:8B3A   8   8   STZ $3A           ; Clear the scene offset.
00:8B3C   8   8   LDY #$02
00:8B3E   8   8   JSR $84EF
00:8B41   8   8   STZ $09D1
00:8B44   8   8   STZ $1F45         ; Reset both scene control bytes.
00:8B47   8   8   STZ $1F4F
00:8B4A   8   8   JMP $A1CC         ; Tail-call the common reset.
```

### 00:9D67

Copy resource selectors.

```asm
; Source    M   X   Instruction       Interpretation
00:9D67   8   8   REP #$10          ; Widen indexes for a word displacement.
00:9D69   8  16   LDA #$A0
00:9D6B   8  16   STA $09FF
00:9D6E   8  16   REP #$10
00:9D70   8  16   LDA #$09
00:9D72   8  16   STA $00CF
00:9D75   8  16   STZ $09D1
00:9D78   8  16   JSR $E690         ; Resolve the two levels of offsets.
00:9D7B   8  16   LDA $A4C5,X
00:9D7E   8  16   STA $1F18         ; Points 3, 4 and 5 select $00, $05 and $0C.
00:9D81   8  16   LDA $A4C6,X
00:9D84   8  16   STA $1F19         ; Only point 4 uses tile selector two here.
00:9D87   8  16   LDA $A4C7,X
00:9D8A   8  16   STA $1F1A         ; Only point 4 uses palette selector three here.
00:9D8D   8  16   LDA $A4C8,X
00:9D90   8  16   STA $1F1B         ; Fourth selector is always zero in this group.
00:9D93   8  16   SEP #$10          ; Restore byte indexes.
00:9D95   8   8   STZ $1F1C
```

### 00:E690

Resolve records relative to $06:A4C5.

```asm
; Source    M   X   Instruction       Interpretation
00:E690   8  16   REP #$20
00:E692  16  16   LDA $1FB4         ; Read checkpoint and mask off its neighbor.
00:E695  16  16   AND #$00FF
00:E698  16  16   ASL A
00:E699  16  16   STA $0000         ; Save twice the point number.
00:E69C  16  16   LDA $1FAD         ; Read stage and isolate its low byte.
00:E69F  16  16   AND #$00FF
00:E6A2  16  16   ASL A
00:E6A3  16  16   TAX
00:E6A4  16  16   LDA $A4C5,X       ; For stage zero the first word is $001A.
00:E6A7  16  16   CLC
00:E6A8  16  16   ADC $0000         ; Obtain directory displacements $0020, $0022 or $0024.
00:E6AB  16  16   TAX
00:E6AC  16  16   LDA $A4C5,X       ; Read $00F5, $0114 or $0133 relative to the same base. These are not absolute pointers.
00:E6AF  16  16   TAX               ; Return full displacement in X.
00:E6B0  16  16   SEP #$20          ; Narrow only A.
00:E6B2   8  16   RTS
```

### 00:9E82

Point 3 alone takes an extra background update among these points.

```asm
; Source    M   X   Instruction       Interpretation
00:9E82   8   8   JSR $E5E2         ; Resolve camera fields separately.
00:9E85   8   8   JSR $B347
00:9E88   8   8   JSR $B350
00:9E8B   8   8   JSR $815F
00:9E8E   8   8   LDA $1FAD
00:9E91   8   8   BNE $00:9EBC      ; Skip these adjustments for other stages.
00:9E93   8   8   LDA #$13
00:9E95   8   8   STA $C1           ; Write the control shadow.
00:9E97   8   8   LDA $1F18
00:9E9A   8   8   BNE $00:9EBC      ; Nonzero selector at points 4 and 5 bypasses the temporary displacement.
00:9E9C   8   8   REP #$21
00:9E9E  16   8   LDA $1E9D
00:9EA1  16   8   ADC #$0100
00:9EA4  16   8   STA $1E9D         ; Add 256 to background X.
00:9EA7  16   8   SEP #$20
00:9EA9   8   8   JSR $B350         ; Update at this displaced origin.
00:9EAC   8   8   JSR $815F
00:9EAF   8   8   REP #$21
00:9EB1  16   8   LDA $1E9D
00:9EB4  16   8   ADC #$FF00
00:9EB7  16   8   STA $1E9D         ; Subtract 256 modulo 65536.
00:9EBA  16   8   SEP #$20
```

### 00:E5E2

Seed the camera before the scripted preload.

```asm
; Source    M   X   Instruction       Interpretation
00:E5E2   8   8   PHP
00:E5E3   8   8   SEP #$20
00:E5E5   8   8   REP #$10
00:E5E7   8  16   LDA #$02
00:E5E9   8  16   STA $1E99         ; Default scroll control to two.
00:E5EC   8  16   JSR $E690         ; Resolve with X16.
00:E5EF   8  16   REP #$20
00:E5F1  16  16   LDA $A4CD,X
00:E5F4  16  16   STA $1E5D         ; All three camera X values are 4096.
00:E5F7  16  16   STA $1E7A
00:E5FA  16  16   STA $00B5
00:E5FD  16  16   LDA $A4CF,X
00:E600  16  16   STA $1E60         ; Camera Y is 1536, 1024 or 2048 respectively.
00:E603  16  16   STA $1E7C
00:E606  16  16   STA $00B7
00:E609  16  16   STA $1E6A         ; Minimum Y initially uses camera Y instead of the stored word at +$14.
00:E60C  16  16   STA $1E78         ; Second minimum copy.
00:E60F  16  16   LDA $A4D1,X
00:E612  16  16   STA $1E9D         ; Background X is 0, 928 or 0.
00:E615  16  16   STA $1EBA
00:E618  16  16   STA $00B9
00:E61B  16  16   LDA $A4D3,X
00:E61E  16  16   STA $1EA0         ; Background Y is 1280, 0 or 0.
00:E621  16  16   STA $1EBC
00:E624  16  16   STA $00BB
00:E627  16  16   LDA $A4D5,X
00:E62A  16  16   STA $1E66         ; Set the minimum X.
00:E62D  16  16   STA $1E6E         ; Set its requested counterpart.
00:E630  16  16   LDA $A4D7,X
00:E633  16  16   STA $1E68         ; Set maximum X.
00:E636  16  16   STA $1E70
00:E639  16  16   LDA $A4DB,X
00:E63C  16  16   STA $1E6C         ; Set maximum Y.
00:E63F  16  16   STA $1E7E
00:E642  16  16   LDA $A4DD,X
00:E645  16  16   STA $1EA2         ; First signed parameter is -2432, -1120 or zero.
00:E648  16  16   LDA $A4DF,X
00:E64B  16  16   STA $1EA4         ; The second parameter is zero.
00:E64E  16  16   LDA $A4E1,X
00:E651  16  16   AND #$00FF        ; Isolate the +$1C selector, $10 for these points.
00:E654  16  16   TAY
00:E655  16  16   JSL $01820B       ; The word at $06:A433 selects $06:A4BF, writing $0C to $1E99.
00:E659  16  16   PLP               ; Restore incoming byte widths.
```

### 00:E65A

Camera return.

```asm
; Source    M   X   Instruction       Interpretation
00:E65A   8   8   RTS               ; Return to the stage load path.
```

### 00:9F2A

Rebuild the event index during stage setup.

```asm
; Source    M   X   Instruction       Interpretation
00:9F2A   8   8   JSR $B1B2
00:9F2D   8   8   INC $1E58
00:9F30   8   8   INC $1E98
00:9F33   8   8   JSR $DB8B         ; Read the event stream independently of checkpoint lookup.
00:9F36   8   8   LDX #$00
00:9F38   8   8   JSR $87AF
00:9F3B   8   8   JMP $815F         ; Return through the scheduler.
```

### 00:DB8B

Read the stage event directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DB8B   8   8   PHB
00:DB8C   8   8   PHD
00:DB8D   8   8   PHP
00:DB8E   8   8   REP #$20
00:DB90  16   8   LDA #$0000
00:DB93  16   8   TCD               ; Use direct page zero for the builder.
00:DB94  16   8   SEP #$30
00:DB96   8   8   LDA #$29
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; Set DBR to $29.
00:DB9A   8   8   LDA $1FAD
00:DB9D   8   8   ASL A             ; Double the stage number.
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA $D3D1,X       ; Stage zero reads the word at $29:D3D1, pointing at $29:D3F1.
00:DBA4  16   8   STA $10           ; Store the cursor for the column decoder.
```

### 2A:F4CE

Prepare the actor request at points 3 and 4.

```asm
; Source    M   X   Instruction       Interpretation
2A:F4CE   8   8   STA $0008         ; Save the zero or one argument in scratch $0008.
2A:F4D1   8   8   LDA #$7F
2A:F4D3   8   8   STA $0000         ; Set four parameters at even scratch offsets.
2A:F4D6   8   8   LDA #$C4
2A:F4D8   8   8   STA $0002
2A:F4DB   8   8   LDA #$80
2A:F4DD   8   8   STA $0004
2A:F4E0   8   8   LDA #$1C
2A:F4E2   8   8   STA $0006
2A:F4E5   8   8   JML $02E7CB       ; Tail-call the allocation path.
```

### 02:E7CB

Request a type 1 slot.

```asm
; Source    M   X   Instruction       Interpretation
02:E7CB   8   8   JSL $00DA97       ; The allocator returns byte A and word X, with Z set on success.
```

### 00:DA97

Inspect forty slot headers.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818        ; First slot at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Select success when the first word is zero.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by $20.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Repeat below $1D18 exclusive.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return one with Z clear on exhaustion.
00:DAB0   8  16   RTL
```

### 00:DAFF

Slot lookup success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and narrow A, leaving X16.
00:DB01   8  16   RTL
```

### 02:E7CF

Install the actor and set the shared wait flag.

```asm
; Source    M   X   Instruction       Interpretation
02:E7CF   8  16   BNE $02:E80B      ; Failure skips slot writes and setting bit 7.
02:E7D1   8  16   INC $0000,X       ; Activate the slot.
02:E7D4   8  16   LDA #$2A
02:E7D6   8  16   STA $000A,X       ; Set ID $2A.
02:E7D9   8  16   STA $1F4F         ; Publish the ID.
02:E7DC   8  16   LDA $00C1
02:E7DF   8  16   STA $7FCD4B       ; Save the control shadow.
02:E7E3   8  16   LDA #$04
02:E7E5   8  16   TRB $00C1         ; Clear bit 2.
02:E7E8   8  16   LDA #$80
02:E7EA   8  16   TSB $1F3F         ; Set $1F3F bit 7.
02:E7ED   8  16   LDA $0000
02:E7F0   8  16   STA $0004,X       ; Copy fixed inputs to slot offsets four, five, seven and eight.
02:E7F3   8  16   LDA $0002
02:E7F6   8  16   STA $0005,X
02:E7F9   8  16   LDA $0004
02:E7FC   8  16   STA $0007,X
02:E7FF   8  16   LDA $0006
02:E802   8  16   STA $0008,X
02:E805   8  16   LDA $0008
02:E808   8  16   STA $0006,X       ; Slot +$06 receives the scene argument.
02:E80B   8  16   SEP #$10          ; Restore byte indexes on either path.
02:E80D   8   8   LDA #$01
02:E80F   8   8   TRB $1F3F         ; Clear $1F3F bit zero.
02:E812   8   8   RTL
```

### 00:D008

Process the type 1 pool.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818        ; Begin at $1818.
00:D00D  16   8   TCD
00:D00E  16   8   SEP #$30          ; Use byte widths for dispatch.
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; Ignore inactive slots.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E           ; Clear flag seven at +$0E.
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A             ; Double ID for a word displacement.
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Dispatch through the $F653 table.
00:D01F   8   8   REP #$21
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020        ; Advance by $20.
00:D025  16   8   CMP #$1D18
00:D028  16   8   BCC $00:D00D      ; Repeat below $1D18.
00:D02A  16   8   SEP #$30
00:D02C   8   8   RTS
```

### 00:F7A9

Type 1 ID $2A stub.

```asm
; Source    M   X   Instruction       Interpretation
00:F7A9   8   8   JSL $02E50F       ; Call the actor explicitly requested by the first two groups.
00:F7AD   8   8   RTS
```

### 02:E50F

Check actor setup.

```asm
; Source    M   X   Instruction       Interpretation
02:E50F   8   8   LDX $01
02:E511   8   8   BEQ $02:E516      ; Zero selects initialization.
02:E513   8   8   JMP $E5FF         ; A nonzero phase enters the active subdispatcher.
```

### 02:E5FF

Dispatch active phases.

```asm
; Source    M   X   Instruction       Interpretation
02:E5FF   8   8   LDX $02
02:E601   8   8   JMP ($E604,X)     ; Offsets zero, two and four select expansion, wait and release.
```

### 02:E60C

Pass the scene argument to a task.

```asm
; Source    M   X   Instruction       Interpretation
02:E60C   8   8   STZ $0000
02:E60F   8   8   LDA $07
02:E611   8   8   CMP $1A
02:E613   8   8   BEQ $02:E61A      ; Increment the first byte until equal to its limit.
02:E615   8   8   INC $0000
02:E618   8   8   INC $1A
02:E61A   8   8   LDA $08
02:E61C   8   8   CMP $1B
02:E61E   8   8   BEQ $02:E625      ; Do the same for the second.
02:E620   8   8   INC $0000
02:E623   8   8   INC $1B
02:E625   8   8   LDA $0000
02:E628   8   8   BNE $02:E634      ; Defer submission if either changed.
02:E62A   8   8   LDA $06           ; Read the scene parameter.
02:E62C   8   8   JSL $00EA07       ; Submit the task.
02:E630   8   8   LDA #$02
02:E632   8   8   STA $02           ; Select the task wait.
02:E634   8   8   JSR $E6E0         ; Refresh actor state.
02:E637   8   8   RTL
```

### 02:E638

Wait for the task.

```asm
; Source    M   X   Instruction       Interpretation
02:E638   8   8   LDA $0060
02:E63B   8   8   BNE $02:E641      ; Nonzero low byte at $0060 keeps this phase.
02:E63D   8   8   LDA #$04
02:E63F   8   8   STA $02           ; Select phase four once clear.
02:E641   8   8   RTL
```

### 02:E642

Release the shared wait bit.

```asm
; Source    M   X   Instruction       Interpretation
02:E642   8   8   JSR $E813         ; Test stage and point.
02:E645   8   8   BEQ $02:E663      ; Stage zero skips both decrements.
02:E647   8   8   STZ $0000
02:E64A   8   8   LDA $1A
02:E64C   8   8   BEQ $02:E653      ; Zero first counter skips its decrement.
02:E64E   8   8   INC $0000
02:E651   8   8   DEC $1A
02:E653   8   8   LDA $1B
02:E655   8   8   BEQ $02:E65C      ; Zero second counter skips its decrement.
02:E657   8   8   INC $0000
02:E65A   8   8   DEC $1B
02:E65C   8   8   LDA $0000
02:E65F   8   8   CMP #$01
02:E661   8   8   BNE $02:E6B2      ; Only a count of one reaches this gate from the decrement path.
02:E663   8   8   LDA $1F38
02:E666   8   8   BNE $02:E6B5      ; Nonzero $1F38 delays release.
02:E668   8   8   LDA #$06
02:E66A   8   8   STA $02           ; Select phase six.
02:E66C   8   8   LDA #$80
02:E66E   8   8   TRB $1F3F         ; Clear bit 7 of $1F3F for player and event completion checks.
```

### 02:E813

Recognize stage zero and stage five point six.

```asm
; Source    M   X   Instruction       Interpretation
02:E813   8   8   LDA $1FAD
02:E816   8   8   BEQ $02:E821      ; Return with Z set for stage zero.
02:E818   8   8   CMP #$05
02:E81A   8   8   BNE $02:E821      ; Other stages except five return with Z clear.
02:E81C   8   8   LDA $1FB4
02:E81F   8   8   CMP #$06          ; For stage five only point six sets Z.
02:E821   8   8   RTS
```

### 08:953B

Early exit for points 4 and 5.

```asm
; Source    M   X   Instruction       Interpretation
08:953B   8   8   JMP $BA86         ; Tail-call state $18 setup. Its return bypasses the later player coordinate load.
```

### 08:954C

Choose player state at stage zero.

```asm
; Source    M   X   Instruction       Interpretation
08:954C   8   8   LDA $1FAD
08:954F   8   8   ORA $1FB4         ; Combine stage and checkpoint.
08:9552   8   8   BNE $08:955B      ; All three points bypass the zero-pair path.
08:9554   8   8   LDA #$5A
08:9556   8   8   STA $02
08:9558   8   8   STA $1F4F
08:955B   8   8   LDA $1FAD
08:955E   8   8   BNE $08:9573      ; Only stage zero checks these points here.
08:9560   8   8   LDA $1FB4
08:9563   8   8   CMP #$04
08:9565   8   8   BEQ $08:953B      ; Point 4 leaves through $953B.
08:9567   8   8   CMP #$05
08:9569   8   8   BEQ $08:953B      ; Point 5 takes the same exit.
08:956B   8   8   CMP #$03
08:956D   8   8   BNE $08:9573      ; Other values skip the point 3 write.
08:956F   8   8   LDA #$62
08:9571   8   8   STA $02           ; Point 3 sets state $62 and continues.
08:9573   8   8   LDA #$02
08:9575   8   8   STA $11
08:9577   8   8   LDX $1FAD
08:957A   8   8   LDA $AF78,X
08:957D   8   8   STA $A2
08:957F   8   8   STZ $5B
08:9581   8   8   STZ $5A
08:9583   8   8   LDA #$FF
08:9585   8   8   STA $66
08:9587   8   8   STZ $82
08:9589   8   8   LDA $1FAD
08:958C   8   8   ASL A
08:958D   8   8   ASL A
08:958E   8   8   TAX
08:958F   8   8   REP #$20          ; Widen A for the long call.
```

### 08:9591

The point 3 path loads the player coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:9591  16   8   JSL $00E65B       ; The helper restores incoming status. Points 4 and 5 bypass this site.
08:9595  16   8   STZ $79
08:9597  16   8   LDA $05
08:9599  16   8   STA $22           ; Snapshot X.
08:959B  16   8   LDA $08
08:959D  16   8   STA $24           ; Snapshot Y.
```

### 00:E65B

Resolve the point 3 player fields.

```asm
; Source    M   X   Instruction       Interpretation
00:E65B  16   8   PHP
00:E65C  16   8   SEP #$20          ; Select A8 and X16 for resolution.
00:E65E   8   8   REP #$10
00:E660   8  16   JSR $E690         ; Resolve the record.
00:E663   8  16   LDA $A4E2,X
00:E666   8  16   STA $64           ; Store guard $0E.
00:E668   8  16   LDA $A4E3,X
00:E66B   8  16   STA $69           ; Store $40 at +$69.
00:E66D   8  16   REP #$20
00:E66F  16  16   LDA $A4C9,X
00:E672  16  16   STA $05           ; Point 3 X is 4096.
00:E674  16  16   LDA $A4CB,X
00:E677  16  16   STA $08           ; Point 3 Y is 1408.
00:E679  16  16   PLP               ; Restore A16 and X8 for this caller.
```

### 00:E67A

Player field return.

```asm
; Source    M   X   Instruction       Interpretation
00:E67A  16   8   RTL               ; Return to $08:9595 on this path.
```

### 08:BA86

Passive player setup.

```asm
; Source    M   X   Instruction       Interpretation
08:BA86   8   8   SEP #$30          ; Select byte widths.
08:BA88   8   8   LDA #$18
08:BA8A   8   8   JSR $C664         ; Set state $18 and clear substate.
08:BA8D   8   8   RTS               ; Return directly from initialization.
```

### 08:C664

Set player state.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Store A in +$02.
08:C666   8   8   STZ $03           ; Reset +$03.
08:C668   8   8   RTS
```

### 08:962F

Dispatch active player state.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Index by byte displacement.
08:9631   8   8   JMP ($9634,X)     ; State $18 selects a bare return and $62 a separate handler.
```

### 08:A734

State $18.

```asm
; Source    M   X   Instruction       Interpretation
08:A734   8   8   RTS               ; Return immediately. Other player services can still run.
```

### 08:ABEB

State $62 phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:ABEB   8   8   LDX $03
08:ABED   8   8   JMP ($ABF0,X)     ; Four near pointers indexed by offsets zero, two, four and six.
```

### 08:ABF8

Start the point 3 movement sequence.

```asm
; Source    M   X   Instruction       Interpretation
08:ABF8   8   8   LDA #$02
08:ABFA   8   8   STA $03           ; Select phase two.
08:ABFC   8   8   LDA #$04
08:ABFE   8   8   STA $0000         ; Prepare child parameter four.
08:AC01   8   8   LDA #$05
08:AC03   8   8   STA $0001         ; Prepare parameter five.
08:AC06   8   8   JSR $AA63         ; Attempt child requests and reposition the player.
08:AC09   8   8   LDA #$C0
08:AC0B   8   8   STA $1A           ; Write velocity low byte.
08:AC0D   8   8   LDA #$04
08:AC0F   8   8   STA $1B           ; Complete the word $04C0.
08:AC11   8   8   LDA #$7B
08:AC13   8   8   JMP $C65A         ; Tail-call the animation helper.
```

### 08:AA63

First child request.

```asm
; Source    M   X   Instruction       Interpretation
08:AA63   8   8   JSL $00DA97       ; The allocator returns X16 on both paths.
```

### 08:AA67

Position the player regardless of child allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:AA67   8  16   BNE $08:AA8B      ; Failure skips both children.
08:AA69   8  16   INC $0000,X
08:AA6C   8  16   LDA #$14
08:AA6E   8  16   STA $000A,X       ; First child ID $14.
08:AA71   8  16   LDA $0000
08:AA74   8  16   STA $000B,X       ; Parameter four.
08:AA77   8  16   JSL $00DA97       ; Attempt another allocation with X16.
08:AA7B   8  16   BNE $08:AA8B      ; Failure preserves the first allocation.
08:AA7D   8  16   INC $0000,X
08:AA80   8  16   LDA #$14
08:AA82   8  16   STA $000A,X       ; Second child ID $14.
08:AA85   8  16   LDA $0001
08:AA88   8  16   STA $000B,X       ; Parameter five.
08:AA8B   8  16   SEP #$10
08:AA8D   8   8   REP #$21
08:AA8F  16   8   LDA $1E5D
08:AA92  16   8   ADC #$FFE0
08:AA95  16   8   STA $05           ; Replace player X with camera X minus 32.
08:AA97  16   8   LDA $1E60
08:AA9A  16   8   CLC
08:AA9B  16   8   ADC #$0093
08:AA9E  16   8   STA $08           ; Replace player Y with camera Y plus 147.
08:AAA0  16   8   LDA #$0100
08:AAA3  16   8   STA $1C           ; Seed velocity.
08:AAA5  16   8   LDA #$0040
08:AAA8  16   8   STA $1E           ; Initialize the adjacent word.
08:AAAA  16   8   SEP #$20
08:AAAC   8   8   LDA #$02
08:AAAE   8   8   STA $8B           ; Seed the movement counter.
08:AAB0   8   8   RTS
```

### 08:AC16

Cross the first threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:AC16   8   8   REP #$21
08:AC18  16   8   LDA $1E5D
08:AC1B  16   8   ADC #$0080
08:AC1E  16   8   CMP $05
08:AC20  16   8   SEP #$20
08:AC22   8   8   BCS $08:AC2C      ; Wait while X is at most camera X plus 128.
08:AC24   8   8   LDA #$04
08:AC26   8   8   STA $03           ; Select phase four when strictly farther right.
08:AC28   8   8   LDA #$02
08:AC2A   8   8   STA $1B
08:AC2C   8   8   JSR $A9D9         ; Update motion.
08:AC2F   8   8   JMP $AA1E         ; Continue through the shared tail.
```

### 08:AC32

Player signal during phase four.

```asm
; Source    M   X   Instruction       Interpretation
08:AC32   8   8   LDA $1F3F
08:AC35   8   8   BMI $08:AC3C      ; Skip the signal while actor bit 7 remains set.
08:AC37   8   8   LDA #$80
08:AC39   8   8   STA $1F36         ; Otherwise store $80 at $1F36.
08:AC3C   8   8   REP #$21
08:AC3E  16   8   LDA $1E5D
08:AC41  16   8   ADC #$0040
08:AC44  16   8   CMP $05
08:AC46  16   8   SEP #$20
08:AC48   8   8   BCC $08:AC52      ; Wait while player X exceeds camera X plus 64.
08:AC4A   8   8   LDA #$06
08:AC4C   8   8   STA $03           ; Otherwise select phase six.
08:AC4E   8   8   LDA #$03
08:AC50   8   8   STA $1B
08:AC52   8   8   JSR $A9D9         ; Continue motion.
08:AC55   8   8   JMP $AA1E
```

### 08:AC58

Player signal during phase six.

```asm
; Source    M   X   Instruction       Interpretation
08:AC58   8   8   LDA $1F3F
08:AC5B   8   8   BMI $08:AC62      ; Skip the signal while bit 7 remains set.
08:AC5D   8   8   LDA #$80
08:AC5F   8   8   STA $1F36         ; Store $80 at $1F36 when released.
08:AC62   8   8   REP #$21
08:AC64  16   8   LDA $1E5D
08:AC67  16   8   ADC #$00C0
08:AC6A  16   8   CMP $05
08:AC6C  16   8   SEP #$20
08:AC6E   8   8   BCS $08:AC78      ; Wait until player X exceeds camera X plus 192.
08:AC70   8   8   LDA #$04
08:AC72   8   8   STA $03           ; Return to phase four.
08:AC74   8   8   LDA #$02
08:AC76   8   8   STA $1B
08:AC78   8   8   JSR $A9D9         ; Continue motion.
08:AC7B   8   8   JMP $AA1E
```

### 00:F735

Type 1 ID $12 stub.

```asm
; Source    M   X   Instruction       Interpretation
00:F735   8   8   JSL $04D70D       ; The stage-zero stream contains two placements at different heights.
00:F739   8   8   RTS
```

### 04:D70D

Point 3 also changes actor $12.

```asm
; Source    M   X   Instruction       Interpretation
04:D70D   8   8   LDX $01
04:D70F   8   8   BNE $04:D745      ; Skip initialization on later visits.
04:D711   8   8   INC $01
04:D713   8   8   LDX #$00
04:D715   8   8   LDA $1FB4
04:D718   8   8   CMP #$03
04:D71A   8   8   BNE $04:D71E      ; Only point 3 selects three instead of zero.
04:D71C   8   8   LDX #$03
04:D71E   8   8   STX $11           ; Store the flag byte.
04:D720   8   8   REP #$30
04:D722  16  16   LDX #$0298
04:D725  16  16   LDA $1FB4         ; Read the word and retain the checkpoint byte.
04:D728  16  16   AND #$00FF
04:D72B  16  16   CMP #$0003
04:D72E  16  16   BNE $04:D733      ; Use $0298 except at point 3.
04:D730  16  16   LDX #$0698
04:D733  16  16   STX $13           ; Point 3 stores $0698.
04:D735  16  16   PHB
04:D736  16  16   LDX #$E8E3
04:D739  16  16   LDY #$08DF
04:D73C  16  16   LDA #$0006
04:D73F  16  16   MVN $06,$00       ; Copy seven setup bytes and restore DBR.
04:D742  16  16   PLB
04:D743  16  16   SEP #$30          ; Restore byte widths.
04:D745   8   8   JSR $D7C4         ; Run the local update.
04:D748   8   8   REP #$20
04:D74A  16   8   LDA $09DD
04:D74D  16   8   CMP #$10C0
04:D750  16   8   SEP #$20
04:D752   8   8   BCC $04:D78A      ; Player X below $10C0 bypasses the ordinary transition.
04:D754   8   8   LDA $1FB4
04:D757   8   8   CMP #$03
04:D759   8   8   BEQ $04:D78A      ; Point 3 bypasses it even when X reaches the threshold.
```

### 00:D001

Type zero dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D001   8   8   LDA $0A
00:D003   8   8   ASL A             ; Double the ID.
00:D004   8   8   TAX
00:D005   8   8   JMP ($F59A,X)     ; Jump through the program-bank word table.
```

### 00:F64E

Type zero ID $1A stub.

```asm
; Source    M   X   Instruction       Interpretation
00:F64E   8   8   JSL $2AF3EB       ; Matches the placement at (4224,1152).
00:F652   8   8   RTS
```

### 2A:F3EB

Point 4 completion candidate.

```asm
; Source    M   X   Instruction       Interpretation
2A:F3EB   8   8   LDA $1F3F
2A:F3EE   8   8   BMI $2A:F3F5      ; Skip the completion write while $1F3F bit 7 is set.
2A:F3F0   8   8   LDA #$80
2A:F3F2   8   8   STA $1F36         ; Write $80 to the opening wait byte.
2A:F3F5   8   8   LDA $09CC
2A:F3F8   8   8   AND #$03
2A:F3FA   8   8   BNE $2A:F40C      ; Only zero low two tick bits permit the pan.
2A:F3FC   8   8   REP #$21
2A:F3FE  16   8   LDA $1E5D
2A:F401  16   8   STA $1E7A         ; Save previous X.
2A:F404  16   8   ADC #$0001
2A:F407  16   8   STA $1E5D         ; Advance camera X by one pixel.
2A:F40A  16   8   SEP #$20
2A:F40C   8   8   RTL
```

### 00:F826

Type 1 ID $43 stub.

```asm
; Source    M   X   Instruction       Interpretation
00:F826   8   8   JSL $2AF298       ; Matches the placement at (4224,2176).
00:F82A   8   8   RTS
```

### 2A:F298

Type 1 actor $43.

```asm
; Source    M   X   Instruction       Interpretation
2A:F298   8   8   LDX $01
2A:F29A   8   8   JMP ($F29D,X)     ; Select active entry through offset two.
```

### 2A:F2A3

Activate actor $43.

```asm
; Source    M   X   Instruction       Interpretation
2A:F2A3   8   8   LDA #$02
2A:F2A5   8   8   STA $01           ; Set the next visit to offset two.
2A:F2A7   8   8   LDA #$9D
2A:F2A9   8   8   STA $16
2A:F2AB   8   8   STZ $1F
2A:F2AD   8   8   LDX $0B           ; Read subtype zero for this placement.
2A:F2AF   8   8   LDA $E6A2,X
2A:F2B2   8   8   STA $11
2A:F2B4   8   8   LDA $E6A6,X
2A:F2B7   8   8   JML $08C690       ; Hand off to script setup.
```

### 2A:F2BB

Choose the subtype route.

```asm
; Source    M   X   Instruction       Interpretation
2A:F2BB   8   8   LDA $0B
2A:F2BD   8   8   ASL A
2A:F2BE   8   8   TAX
2A:F2BF   8   8   JSR ($F2CF,X)     ; Subtype zero calls $F2D7.
2A:F2C2   8   8   JSL $08C673       ; Advance the script.
2A:F2C6   8   8   LDA $1F
2A:F2C8   8   8   BNE $2A:F2CE      ; Nonzero +$1F bypasses the final service.
2A:F2CA   8   8   JML $00D859       ; Tail-call the normal service.
```

### 2A:F2D7

Subtype zero action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:F2D7   8   8   LDX $02
2A:F2D9   8   8   JSR ($F2E1,X)     ; Six offsets from $00 to $0A. Phase eight checks completion.
2A:F2DC   8   8   JSL $00DA02       ; Call the movement helper.
2A:F2E0   8   8   RTS
```

### 2A:F2ED

Initialize the phase.

```asm
; Source    M   X   Instruction       Interpretation
2A:F2ED   8   8   LDA #$02
2A:F2EF   8   8   STA $02           ; Select phase two.
2A:F2F1   8   8   STA $1F           ; Set the local gate.
2A:F2F3   8   8   LDA #$02
2A:F2F5   8   8   STA $12
2A:F2F7   8   8   STZ $1C           ; Clear both vertical velocity bytes.
2A:F2F9   8   8   STZ $1D
2A:F2FB   8   8   RTS
```

### 2A:F2FC

Wait for the low five bits at $00CB.

```asm
; Source    M   X   Instruction       Interpretation
2A:F2FC   8   8   LDA $00CB
2A:F2FF   8   8   AND #$1F
2A:F301   8   8   CMP #$1F
2A:F303   8   8   BNE $2A:F31E      ; Wait until all five bits are set.
2A:F305   8   8   LDA #$04
2A:F307   8   8   STA $02           ; Select phase four.
2A:F309   8   8   STZ $1F
2A:F30B   8   8   LDA #$F0
2A:F30D   8   8   STA $10           ; Seed a 240-count timer.
2A:F30F   8   8   LDA #$02
2A:F311   8   8   JSL $008549
2A:F315   8   8   REP #$20
2A:F317  16   8   LDA #$0040
2A:F31A  16   8   STA $1C           ; Set velocity $0040.
2A:F31C  16   8   SEP #$20
2A:F31E   8   8   RTS
```

### 2A:F31F

Count three global bytes down.

```asm
; Source    M   X   Instruction       Interpretation
2A:F31F   8   8   DEC $00CB         ; Decrement $00CB through $00CD.
2A:F322   8   8   DEC $00CC
2A:F325   8   8   DEC $00CD
2A:F328   8   8   LDA $00CD
2A:F32B   8   8   AND #$1F
2A:F32D   8   8   BNE $2A:F333      ; Wait for zero low five bits of $00CD.
2A:F32F   8   8   LDA #$06
2A:F331   8   8   STA $02           ; Select phase six.
2A:F333   8   8   RTS
```

### 2A:F334

Count down before the final transition.

```asm
; Source    M   X   Instruction       Interpretation
2A:F334   8   8   LDA $10
2A:F336   8   8   CMP #$40
2A:F338   8   8   BNE $2A:F33D      ; Only a pre-decrement value of 64 makes the extra request.
2A:F33A   8   8   JSR $F514
2A:F33D   8   8   DEC $10           ; Decrement timer.
2A:F33F   8   8   BNE $2A:F353      ; Skip transition while nonzero.
2A:F341   8   8   LDA #$08
2A:F343   8   8   STA $02           ; Select phase eight.
2A:F345   8   8   LDA #$06
2A:F347   8   8   JSL $008549
2A:F34B   8   8   STZ $00C9
2A:F34E   8   8   LDA #$3F
2A:F350   8   8   STA $00CA
2A:F353   8   8   LDA $09CC
2A:F356   8   8   AND #$03
2A:F358   8   8   BNE $2A:F35D      ; The periodic request uses the low two tick bits.
2A:F35A   8   8   JSR $F4F3         ; Call the periodic helper.
2A:F35D   8   8   RTS
```

### 2A:F35E

Point 5 completion candidate.

```asm
; Source    M   X   Instruction       Interpretation
2A:F35E   8   8   INC $00CB         ; Increment three global bytes.
2A:F361   8   8   INC $00CC
2A:F364   8   8   INC $00CD
2A:F367   8   8   LDA $00CD
2A:F36A   8   8   AND #$1F
2A:F36C   8   8   CMP #$1F
2A:F36E   8   8   BCC $2A:F379      ; Wait until $00CD low five bits reach 31.
2A:F370   8   8   LDA #$0A
2A:F372   8   8   STA $02           ; Enter terminal phase.
2A:F374   8   8   LDA #$80
2A:F376   8   8   STA $1F36         ; Store $80 at $1F36 for the opening wait.
2A:F379   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-checkpoints/README.md`
- `docs/levels/native-spatial-triggers.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel`

## Open questions

- Static code and package checks only. Input can leave the sequence early. Task latency, camera admission, actor order and the precise writer that releases each scene require a trace. Flag writers are candidates, not exclusive ownership.
- Point 4 stores minimum Y 2048 but starts at 1024. The early player exit for points 4 and 5 bypasses the coordinate loader at this call site. The ordinary teleport handoff must not be presumed for these paths. Other coordinate writers and the intervening stage-five script remain outside the review.
- No separate alternative X2/00 package was found under the default X2 level directory. The placed actors remain in its 74-record native event list. This does not establish host execution or scene parity.
