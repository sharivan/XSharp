# X1 — Intro ally, impact acknowledgment, two distinct holds and exhaustion

X1 USA v1.0, $88:A708 at headerless file offset $042708. The ally is regular actor $33, spawned by the passenger. Its first shot must signal +$3B bit seven back to the owner. The second attempt instead sets bit zero before requesting a weapon. An exhausted first request leaves this isolated ally waiting with no retry. The two apparent 60-count delays last 61 and 60 decrement visits because their branch conditions differ. During the rescue, action two advances Zero by four pixels before comparing integer X against player X plus 32. The threshold must be exceeded. Position submission at $88:A3F2 comes before terrain correction at $88:A3F6. On the original stage-zero foreground, starting at 7155.25 by 423.9375 and holding player X at 7314 gives the 48 centers in frames 1627 through 1674 of the archived Rev 1 rescue.csv. This check compares those coordinates with the USA v1.0 probe. It does not play a Rev 1 movie against the project image. The final center X is 7347.25, both camera bounds become 7251 and the wait is armed at 60.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = ally $33 | +$02 | 1 | Action offset. | `88:A3ED`, `88:A78E` |
| D = ally $33 | +$03 | 1 | Substate. | `88:A708`, `88:A715`, `88:A71D`, `88:A5AC`, `88:A5B9`, `88:A5EF`, `88:A790` |
| D = ally $33 | +$05 | 2 | Integer X. | `88:A763`, `88:A5E7`, `88:A5FD` |
| D = ally $33 | +$08 | 2 | Integer Y. | `88:A768` |
| D = ally $33 | +$0F | 1 | Pose marker. | `88:A57E` |
| D = ally $33 | +$11 | 1 | Owner attributes. | `88:A752` |
| D = ally $33 | +$1A | 2 | Signed X rate. | `88:A5C7` |
| D = ally $33 | +$32 | 2 | Direction tested at bit 14 of this word. | `88:A75C`, `88:A5C0` |
| D = ally $33 | +$34 | 1 | First or second countdown. | `88:A721`, `88:A730`, `88:A5F3`, `88:A60B` |
| D = ally $33 | +$3B | 1 | Bit seven acknowledgment, bit six second charge, bit zero shot request. | `88:A584`, `88:A586`, `88:A59C`, `88:A717`, `88:A611` |
| X16 = reserved weapon | +$05 | 2 | Integer X. | `88:A765` |
| X16 = reserved weapon | +$08 | 2 | Integer Y. | `88:A76E` |
| X16 = reserved weapon | +$0A | 1 | ID $1C. | `88:A74F` |
| X16 = reserved weapon | +$0C | 2 | Link back to D. | `88:A772` |
| Low WRAM | $1F26 | 1 | Device gate. | `88:A723` |
| Low WRAM | $0BAD | 2 | Player X. | `88:A5E1` |
| Low WRAM | $1E5E | 2 | Requested left bound. | `88:A602` |
| Low WRAM | $1E60 | 2 | Requested right bound. | `88:A605` |
| Zero, slot +$20 points to $86:D01A | +$05 | 5 | Terrain center (2,4), half extents (6,20), inset 8. Facing $40 reflects center X, so rightward samples are at (4,4), (4,-8), (4,16) relative to the new actor origin. The supported floor probe adds four pixels of reach for (-2,28). See x1-terrain-motion for the five reads. | `88:A5E7`, `88:A602` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F959` | `C6 FA` | `80` | `80:FAC6` | `80:D55A` | Actor $33. |
| `88:A3FB` | `67 A5` | `88` | `88:A567` | `88:A3EF` | Action $00. Charge. |
| `88:A3FD` | `AC A5` | `88` | `88:A5AC` | `88:A3EF` | Action $02. Cross and pause. |
| `88:A401` | `26 A6` | `88` | `88:A626` | `88:A3EF` | Action $06. Farewell. |
| `88:A405` | `08 A7` | `88` | `88:A708` | `88:A3EF` | Action $0A. Wait for impact. |
| `88:A70D` | `13 A7` | `88` | `88:A713` | `88:A70A` | Offset $00. Initialize. |
| `88:A70F` | `17 A7` | `88` | `88:A717` | `88:A70A` | Offset $02. Test shot acknowledgment. |
| `88:A711` | `30 A7` | `88` | `88:A730` | `88:A70A` | Offset $04. Count through zero. |
| `88:A5B1` | `B7 A5` | `88` | `88:A5B7` | `88:A5AE` | Offset $00. Start. |
| `88:A5B3` | `D7 A5` | `88` | `88:A5D7` | `88:A5AE` | Offset $02. Move. |
| `88:A5B5` | `0B A6` | `88` | `88:A60B` | `88:A5AE` | Offset $04. Wait before the second charge. |
| `80:FAC7` | `82 A3 88` | encoded | `88:A382` | `80:FAC6` | Call actor $33 with the same D. |
| `88:A58B` | `70 A0 84` | encoded | `84:A070` | `88:A58A` | After the second charge change the player to $32. |
| `88:A591` | `8E A7` | `88` | `88:A78E` | `88:A590` | Commit farewell action six. |
| `88:A596` | `8E A7` | `88` | `88:A78E` | `88:A595` | Select $0A and reset substate. |
| `88:A5A1` | `A2 88 80` | encoded | `80:88A2` | `88:A5A0` | Queue CPU command two. |
| `88:A5A5` | `44 A7` | `88` | `88:A744` | `88:A5A4` | Try weapon $1C. The marker advances even on failure. |
| `88:A5A8` | `EA 8E 84` | encoded | `84:8EEA` | `88:A5A7` | Advance one charge pose count. |
| `88:A745` | `3E 83 82` | encoded | `82:833E` | `88:A744` | Scan eight 64-byte player weapon slots, return X16 and Z set on success. |
| `88:A72C` | `A2 87 80` | encoded | `80:87A2` | `88:A72B` | Observe CPU command $25. Transfer time lies outside the test. |
| `88:A737` | `8E A7` | `88` | `88:A78E` | `88:A736` | Switch to action two. |
| `88:A5CE` | `A2 88 80` | encoded | `80:88A2` | `88:A5CD` | Queue CPU command eight. |
| `88:A5D4` | `07 8F 84` | encoded | `84:8F07` | `88:A5D3` | Select walking pose zero. |
| `88:A5D8` | `EA 8E 84` | encoded | `84:8EEA` | `88:A5D7` | Tick it on entry too. |
| `88:A5DC` | `3E 82 82` | encoded | `82:823E` | `88:A5DB` | Move horizontally. |
| `88:A5F8` | `07 8F 84` | encoded | `84:8F07` | `88:A5F7` | Start pose one. |
| `88:A616` | `8E A7` | `88` | `88:A78E` | `88:A615` | Restart action zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

$80:D546 saves the current integer position before this regular-actor lookup. D selects one of fifteen records. M8/X8 and DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read actor ID.
80:D558   8   8   ASL A             ; ASL selects a 16-bit table entry.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read from program bank $80.
```

### 80:FAC6

Selected bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FAC6   8   8   JSL $88A382       ; Call actor $33 with the same D.
80:FACA   8   8   RTS               ; Return to the regular actor sweep.
```

### 88:A3ED

Primary phase two. D at the ally, DBR $86 and M8/X8. After each action $88:A3F2 handles visibility and terrain. Binary mode applies to all movement.

```asm
; Source    M   X   Instruction       Interpretation
88:A3ED   8   8   LDX $02           ; Even action byte. X is a byte offset.
88:A3EF   8   8   JSR ($A3FB,X)     ; Short call within this program bank.
```

### 88:A57E

End of a charge in x1-actor-scrap-robo. A memory BIT sets N and V from the marker.

```asm
; Source    M   X   Instruction       Interpretation
88:A57E   8   8   BIT $0F
88:A580   8   8   BPL $88:A598      ; Nonnegative checks firing instead.
88:A582   8   8   LDA #$01
88:A584   8   8   TRB $3B           ; Clear signal bit zero at end of the charge.
88:A586   8   8   BIT $3B           ; Reload V from the ally signal byte.
88:A588   8   8   BVC $88:A593      ; The first charge selects the impact wait.
88:A58A   8   8   JSL $84A070       ; After the second charge change the player to $32.
88:A58E   8   8   LDA #$06
88:A590   8   8   JMP $A78E         ; Commit farewell action six.
```

### 88:A593

First charge complete.

```asm
; Source    M   X   Instruction       Interpretation
88:A593   8   8   LDA #$0A
88:A595   8   8   JMP $A78E         ; Select $0A and reset substate.
```

### 88:A598

Nonterminal marker. Preserve the order of the signal and request.

```asm
; Source    M   X   Instruction       Interpretation
88:A598   8   8   BVC $88:A5A7      ; Skip firing if bit six of the pose marker is clear.
88:A59A   8   8   LDA #$01
88:A59C   8   8   TSB $3B           ; Set owner signal bit zero before reservation.
88:A59E   8   8   LDA #$02
88:A5A0   8   8   JSL $8088A2       ; Queue CPU command two.
88:A5A4   8   8   JSR $A744         ; Try weapon $1C. The marker advances even on failure.
88:A5A7   8   8   JSL $848EEA       ; Advance one charge pose count.
88:A5AB   8   8   RTS
```

### 88:A744

Request in x1-actor-scrap-robo.

```asm
; Source    M   X   Instruction       Interpretation
88:A744   8   8   JSL $82833E       ; Scan eight 64-byte player weapon slots, return X16 and Z set on success.
```

### 88:A748

Publish the linked shot.

```asm
; Source    M   X   Instruction       Interpretation
88:A748   8  16   BNE $88:A775      ; All busy returns directly without changing the signal.
88:A74A   8  16   INC $0000,X
88:A74D   8  16   LDA #$1C
88:A74F   8  16   STA $000A,X       ; Weapon ID $1C.
88:A752   8  16   LDA $11
88:A754   8  16   STA $0011,X       ; Copy owner attributes.
88:A757   8  16   REP #$21
88:A759  16  16   LDA #$0016
88:A75C  16  16   BIT $32           ; M16 means V samples bit six at +$33.
88:A75E  16  16   BVS $88:A763      ; Right adds 22 pixels. Left subtracts 22.
88:A760  16  16   LDA #$FFEA
88:A763  16  16   ADC $05
88:A765  16  16   STA $0005,X       ; Write integer X only.
88:A768  16  16   LDA $08
88:A76A  16  16   CLC
88:A76B  16  16   ADC #$FFFD
88:A76E  16  16   STA $0008,X       ; Write integer Y minus three.
88:A771  16  16   TDC
88:A772  16  16   STA $000C,X       ; Link the weapon back to the owner for the later acknowledgment.
```

### 88:A775

Success reaches SEP with M16 and failure with M8.

```asm
; Source    M   X   Instruction       Interpretation
88:A775  16  16   SEP #$30          ; Restore M8/X8.
88:A777   8   8   RTS
```

### 88:A708

Wait after the first charge.

```asm
; Source    M   X   Instruction       Interpretation
88:A708   8   8   LDX $03
88:A70A   8   8   JMP ($A70D,X)     ; Three short targets.
```

### 88:A713

Substate zero falls into substate two on the same visit.

```asm
; Source    M   X   Instruction       Interpretation
88:A713   8   8   LDA #$02
88:A715   8   8   STA $03           ; Select two.
88:A717   8   8   BIT $3B           ; Bit seven comes from the weapon at $81:A6DC.
88:A719   8   8   BPL $88:A72F      ; No acknowledgment. No local timeout.
88:A71B   8   8   LDA #$04
88:A71D   8   8   STA $03           ; Advance to four.
88:A71F   8   8   LDA #$3C
88:A721   8   8   STA $34           ; Start at 60.
88:A723   8   8   LDA $001F26       ; Read bank-zero device gate.
88:A727   8   8   BEQ $88:A72F      ; Disabled still keeps the timer.
88:A729   8   8   LDA #$25
88:A72B   8   8   JSL $8087A2       ; Observe CPU command $25. Transfer time lies outside the test.
88:A72F   8   8   RTS
```

### 88:A730

First countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:A730   8   8   DEC $34           ; Decrement modulo 256.
88:A732   8   8   BPL $88:A739      ; N clear includes zero. Exit from 60 only on the 61st decrement.
88:A734   8   8   LDA #$02
88:A736   8   8   JSR $A78E         ; Switch to action two.
88:A739   8   8   RTS
```

### 88:A5AC

Approach action.

```asm
; Source    M   X   Instruction       Interpretation
88:A5AC   8   8   LDX $03
88:A5AE   8   8   JMP ($A5B1,X)     ; Three even substates.
```

### 88:A5B7

Enter and immediately move four pixels. The observed ally faces right.

```asm
; Source    M   X   Instruction       Interpretation
88:A5B7   8   8   LDA #$02
88:A5B9   8   8   STA $03           ; Continue with substate two.
88:A5BB   8   8   REP #$20
88:A5BD  16   8   LDA #$0400
88:A5C0  16   8   BIT $32           ; Word BIT samples direction bit at +$33.
88:A5C2  16   8   BVS $88:A5C7
88:A5C4  16   8   LDA #$FC00
88:A5C7  16   8   STA $1A           ; Store signed horizontal rate.
88:A5C9  16   8   SEP #$20
88:A5CB   8   8   LDA #$08
88:A5CD   8   8   JSL $8088A2       ; Queue CPU command eight.
88:A5D1   8   8   LDA #$00
88:A5D3   8   8   JSL $848F07       ; Select walking pose zero.
88:A5D7   8   8   JSL $848EEA       ; Tick it on entry too.
88:A5DB   8   8   JSL $82823E       ; Move horizontally.
88:A5DF   8   8   REP #$21
88:A5E1  16   8   LDA $0BAD         ; Integer player X.
88:A5E4  16   8   ADC #$0020
88:A5E7  16   8   CMP $05           ; Compare player X plus 32 with the new actor X before any correction. Equality retains walking.
88:A5E9  16   8   SEP #$20
88:A5EB   8   8   BCS $88:A60A      ; Carry set includes equality. Keep moving on the next visit.
88:A5ED   8   8   LDA #$04
88:A5EF   8   8   STA $03           ; Past the threshold. Select the second pause.
88:A5F1   8   8   LDA #$3C
88:A5F3   8   8   STA $34           ; Reload 60.
88:A5F5   8   8   LDA #$01
88:A5F7   8   8   JSL $848F07       ; Start pose one.
88:A5FB   8   8   REP #$21
88:A5FD  16   8   LDA $05
88:A5FF  16   8   ADC #$FFA0        ; Subtract 96 pixels from actor X.
88:A602  16   8   STA $1E5E         ; Request left bound at the integer X just compared, minus 96. The terrain service can move the actor after this write.
88:A605  16   8   STA $1E60         ; Request the same right bound.
88:A608  16   8   SEP #$20
88:A60A   8   8   RTS
```

### 88:A60B

Second countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:A60B   8   8   DEC $34           ; Decrement modulo 256.
88:A60D   8   8   BNE $88:A618      ; This time Z ends the hold on decrement 60.
88:A60F   8   8   LDA #$40
88:A611   8   8   TSB $3B           ; Bit six distinguishes the second charge.
88:A613   8   8   LDA #$00
88:A615   8   8   JMP $A78E         ; Restart action zero.
```

### 88:A618

Wait continues.

```asm
; Source    M   X   Instruction       Interpretation
88:A618   8   8   RTS               ; No second shot yet.
```

### 88:A78E

Shared local phase change.

```asm
; Source    M   X   Instruction       Interpretation
88:A78E   8   8   STA $02           ; Use the requested action.
88:A790   8   8   STZ $03           ; Clear substate.
88:A792   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-scrap-robo.md`
- `docs/parity/native-code/x1/x1-actor-scrap.md`
- `docs/parity/native-code/x1/x1-shared-84a026.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-2d.md`
- `docs/parity/x1-intro/README.md`
- `XSharp.Tests/IntroRoadAttackerTests.cs`
- `tools/parity/native_layouts.py`
- `docs/parity/x1-intro/rescue.csv`
- `docs/parity/x1-intro/encounter-camera.csv`
- `XSharp.Enemies.X1/Enemies/Functional/IntroRescueMotion.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroRescue.cs`
- `tools/parity/test_x1_bank83_riders.py`
- `tools/parity/test_x1_actor_terrain.py`

## Open questions

- Regression case. Actor initialization is age zero. With all eight weapon slots busy the age-201 attempt fails but sets bit zero. Freeing one slot immediately does not cause a retry. Age 223 clears the bit and selects $0A. Every visit 224 through 300 remains at step two. A separately forced second charge also signals on failure, allowing the passenger to enter $1E.
- The coupled Intro fixture follows all 698 distinct gameplay clocks in 714 observations. Supply player coordinates, camera pan, and a clamp allocation at frame 1834. Use the original foreground, a full small-effect pool at impact, weapon before passenger, passenger before ally and clamp last. All four ally fields agree. Requests occur on 1504 and 1935. $81:A6DC signals the first hit on clock 96, the repeated clock ending at 1565. Movement begins on 1627. At 1674 the ally reaches X 7347 and requests camera X 7251. The second charge begins from action zero committed on 1734.
- IntroRescueMotion.Advance uses the two different hold conditions and strict crossing. A potential difference remains when the first request fails. IntroRescueShot.Launch returns null for a full slot pool while the checked caller continues advancing the motion controller, which computes overlaps independently. Verify whether all eight slots can be occupied on this route and whether another actor can release the wait. The probe models neither the managed entity lifecycle nor the device transfer.
- The independent walk control starts the ally through the normal initializer and supplies action two and the post-charge height. On a synthetic WRAM copy, replacing the cell at (7344,416) with the solid cell from y=448 gives a useful order test. With player X=7310, step 47 submits X=7343 and sets both bounds to 7247 before correcting X to 7339.25. With player X=7311 the same submitted center ties, so the phase remains two and the initial zero bounds stay unchanged. An early wall at (7168,416) holds X at 7163.25 through visit 48. IntroRescueMotion.Advance directly increments ally X without this terrain check. The obstacle is an artificial control and the original foreground produced no blocked step.
