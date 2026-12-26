# X2 — Player vertical integration, two ladder gates and the $41 exit request

Entry `$08:C615` at file offset `$044615` in the unheadered image. The short wrapper turns a bank-local transfer into a long call to $00:DA02. On the player routes D=$09D8, M/X are eight bits and DBR is $06. The helper subtracts signed 8.8 upward speed from 16.8 Y, preserves status and neither selects an animation nor tests a boundary. The two ladder sites in x2-service-08b957 are joined by a third call at $08:B601. An accepted $B4 request from type 1 actor $41 leads to action $34. It tests the camera margin after each step and publishes $1F36=$FF on exit. This supplies a candidate for the completion signal left open in x2-additional-checkpoints-03.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D=$09D8 | +$02 | 2 | Action index and substate. The request sequence is $34/00, $34/02, $34/04, $18/00. | `08:961E`, `08:962F`, `08:B5B5`, `08:B5C2`, `08:B5CF`, `08:BA8A` |
| Player D=$09D8 | +$07 | 3 | Unsigned fraction, low pixel and high pixel. Only the latter two bytes affect the margin check. | `00:DA05`, `00:DA0A`, `00:DA16`, `00:DA1E`, `08:B604` |
| Player D=$09D8 | +$0F | 1 | Current animation record flags. The sign bit admits ascent preparation. | `08:B5C9`, `08:B5CB` |
| Player D=$09D8 | +$1A | 2 | Horizontal velocity cleared on exit preparation. The wrapper never integrates X. | `08:B5DD` |
| Player D=$09D8 | +$1C | 2 | Signed 8.8 speed, positive upward. Ordinary ladders select ±$0178 before possible doubling with mask $0A at $1FD0. | `08:B297`, `08:B397`, `08:B5E2`, `00:DA08`, `00:DA0E` |
| Player D=$09D8 | +$30 | 1 | Set to four during exit preparation. Its wider role remains open. | `08:B5D3` |
| Player D=$09D8 | +$4E | 1 | Top-climb steps remaining. Zero is checked before movement. | `08:B29F`, `08:B2A6`, `08:B2BC` |
| Player D=$09D8 | +$50 | 1 | Signed shot timer. Zero still prevents ordinary ladder movement. | `08:B29B`, `08:B393`, `08:B395` |
| Player D=$09D8 | +$64 | 1 | Exit preparation sets this byte to four. Other actions reuse it. | `08:B5D1` |
| Player D=$09D8 | +$A3 | 1 | Request byte at $0A7B. Bit 7 pending, lower seven bits action. | `08:DD3A`, `08:9611`, `08:961C`, `08:962D` |
| Player D=$09D8 | +$A5 | 2 | Optional step flag at $0A7D followed by a step value. This producer clears bit 7 of the flag. | `08:DD3F`, `08:9621`, `08:9629` |
| Type 1 $41 D | +$02 | 1 | Small actor action. Six suppresses repeat requests, including after a deferred acceptance. | `2A:F1E7`, `2A:F248`, `2A:F258`, `2A:F26A` |
| Low WRAM | $1F3F | 1 | Bit 7 defers the actor request while action two is active. | `2A:F241`, `2A:F244` |
| Low WRAM | $1F50 | 1 | Value two selects or holds actor action four while waiting. | `2A:F24F`, `2A:F261` |
| Low WRAM | $1E6E | 4 | Requested X minimum and maximum, both set from $1E5D. | `08:B5E4`, `08:B5E7`, `08:B5EA` |
| Low WRAM | $1E78 | 2 | Requested Y minimum set from $1E60. | `08:B5ED`, `08:B5F0` |
| Low WRAM | $1E7E | 2 | Requested Y maximum set from the same camera Y word. | `08:B5F3` |
| Low WRAM | $1F36 | 1 | Exit status. The $34 writer sets all bits. The scene gate samples only bit 7. | `08:B60C`, `00:9BC8`, `00:9BCB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:F1F9` | `01 F2` | `2A` | `2A:F201` | `2A:F1E9` | Wait for neutral player and send selector. |
| `2A:F1FB` | `41 F2` | `2A` | `2A:F241` | `2A:F1E9` | Check $1F3F and possibly issue $B4. |
| `2A:F1FD` | `61 F2` | `2A` | `2A:F261` | `2A:F1E9` | Wait for $1F50 to leave two. |
| `2A:F1FF` | `72 F2` | `2A` | `2A:F272` | `2A:F1E9` | Retain actor phase six without another request. |
| `08:965A` | `82 B2` | `08` | `08:B282` | `08:9631` | Top-climb action. |
| `08:965E` | `F6 B2` | `08` | `08:B2F6` | `08:9631` | Ordinary ladder action. |
| `08:9668` | `B5 B5` | `08` | `08:B5B5` | `08:9631` | Exit request from actor $41. |
| `08:B5BA` | `C0 B5` | `08` | `08:B5C0` | `08:B5B7` | Entry at zero. |
| `08:B5BC` | `C9 B5` | `08` | `08:B5C9` | `08:B5B7` | Wait and prepare at two. |
| `08:B5BE` | `01 B6` | `08` | `08:B601` | `08:B5B7` | Move and test at four. |
| `08:C616` | `02 DA 00` | encoded | `00:DA02` | `08:C615` | Integrate one Y step immediately with no gravity, collision or timer work. |
| `08:B2A4` | `5A C6` | `08` | `08:C65A` | `08:B2A3` | Select the top-climb record. |
| `08:B2BF` | `15 C6` | `08` | `08:C615` | `08:B2BE` | Tail-call the vertical step, bypassing the animation timer. |
| `08:B39C` | `15 C6` | `08` | `08:C615` | `08:B39B` | Integrate only on the remaining path. |
| `08:B3A1` | `57 B9` | `08` | `08:B957` | `08:B3A0` | Service the shot countdown or advance the script using selector $6B on expiry. |
| `2A:F24B` | `38 DD 08` | encoded | `08:DD38` | `2A:F24A` | Queue $B4 independently of the player dispatch. |
| `2A:F25D` | `90 C6 08` | encoded | `08:C690` | `2A:F25C` | Select record one. |
| `2A:F26F` | `90 C6 08` | encoded | `08:C690` | `2A:F26E` | Select record zero. |
| `08:9616` | `9E B9` | `08` | `08:B99E` | `08:9615` | Check the active action. For $B4, $0C and $58 both reject the change. |
| `08:961F` | `64 C6` | `08` | `08:C664` | `08:961E` | Write action $34 and clear +$03 on acceptance. |
| `08:B5C7` | `5A C6` | `08` | `08:C65A` | `08:B5C6` | Select record $71 on the current sheet. |
| `08:B5D8` | `49 85 00` | encoded | `00:8549` | `08:B5D7` | Submit command $11. |
| `08:B5FB` | `5A C6` | `08` | `08:C65A` | `08:B5FA` | Select record $6F. |
| `08:B5FE` | `5F C6` | `08` | `08:C65F` | `08:B5FD` | Advance once even on the selection visit. No displacement yet. |
| `08:B602` | `15 C6` | `08` | `08:C615` | `08:B601` | Apply the same vertical step as the ladders, ignoring the two ladder gates. |
| `08:B605` | `13 D8 00` | encoded | `00:D813` | `08:B604` | C clear requires relative X in [-64,320) and Y in [-64,288), tested with 16-bit bias and unsigned compares. |
| `08:B610` | `86 BA` | `08` | `08:BA86` | `08:B60F` | Select action $18 with substate zero. |
| `08:BA8B` | `64 C6` | `08` | `08:C664` | `08:BA8A` | Store $18 at +$02 and zero at +$03. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:C615

The wrapper accepts either a near call or a tail jump in PBR $08.

```asm
; Source    M   X   Instruction       Interpretation
08:C615   8   8   JSL $00DA02       ; Integrate one Y step immediately with no gravity, collision or timer work.
08:C619   8   8   RTS               ; Return to the caller of this wrapper or to the caller of the tail-dispatched handler.
```

### 00:DA02

Packed vertical subtraction, assuming binary arithmetic. No incoming carry is required.

```asm
; Source    M   X   Instruction       Interpretation
00:DA02   8   8   PHP               ; Save P, including carry, N, V, Z and both widths.
00:DA03   8   8   REP #$20          ; Only A widens.
00:DA05  16   8   LDA $07           ; Read the fraction and the low pixel byte.
00:DA07  16   8   SEC               ; Begin subtraction without a borrow.
00:DA08  16   8   SBC $1C           ; Low word difference. C clear records a borrow into the high pixel byte.
00:DA0A  16   8   STA $07           ; Publish the low result. Its upper byte stays in B.
00:DA0C  16   8   SEP #$20          ; Narrow A without losing C.
00:DA0E   8   8   BIT $1D           ; Memory BIT copies bit 7 of the speed high byte into N and leaves C intact.
00:DA10   8   8   BMI $00:DA1A      ; A negative speed needs an $FF extension byte.
00:DA12   8   8   LDA $09
00:DA14   8   8   SBC #$00          ; Subtract only the incoming borrow for a nonnegative speed.
00:DA16   8   8   STA $09           ; Y wraps modulo 2^24, including at the top of the coordinate range.
00:DA18   8   8   PLP               ; Discard arithmetic flags.
```

### 00:DA19

Nonnegative speed return.

```asm
; Source    M   X   Instruction       Interpretation
00:DA19   8   8   RTL               ; A is the final high Y byte. X, Y, D and DBR are unchanged.
```

### 00:DA1A

Negative speed with the original low-word carry still live.

```asm
; Source    M   X   Instruction       Interpretation
00:DA1A   8   8   LDA $09           ; Read the high pixel byte.
00:DA1C   8   8   SBC #$FF          ; Subtract $FF and the borrow. This adds one modulo 256 when C was set.
00:DA1E   8   8   STA $09           ; Store the high result.
00:DA20   8   8   PLP               ; Restore entry P on this branch as well.
```

### 00:DA21

Negative speed return.

```asm
; Source    M   X   Instruction       Interpretation
00:DA21   8   8   RTL               ; Both paths return to $08:C619 with the same register contract.
```

### 08:B294

Top-climb caller after integer Y alignment, action $26.

```asm
; Source    M   X   Instruction       Interpretation
08:B294  16   8   LDA #$0200        ; Up two pixels per integration.
08:B297  16   8   STA $1C
08:B299  16   8   SEP #$20
08:B29B   8   8   STZ $50           ; Arm timer zero.
08:B29D   8   8   LDA #$04
08:B29F   8   8   STA $4E           ; Count four steps, including this visit.
08:B2A1   8   8   LDA #$69
08:B2A3   8   8   JSR $C65A         ; Select the top-climb record.
08:B2A6   8   8   LDA $4E           ; Test the remaining count before integrating.
08:B2A8   8   8   BNE $08:B2BC      ; The last nonzero count still steps.
08:B2AA   8   8   STZ $1C           ; A later zero visit clears both speed bytes without moving.
08:B2AC   8   8   STZ $1D
```

### 08:B2BC

Top-climb movement tail.

```asm
; Source    M   X   Instruction       Interpretation
08:B2BC   8   8   DEC $4E           ; Consume a step. The wrapper preserves this DEC result in P.
08:B2BE   8   8   JMP $C615         ; Tail-call the vertical step, bypassing the animation timer.
```

### 08:B393

Ordinary ladder after material and input checks, action $2A.

```asm
; Source    M   X   Instruction       Interpretation
08:B393   8   8   LDA $50           ; Read the signed shot-pose timer.
08:B395   8   8   BPL $08:B39E      ; Zero through $7F skip movement but service the timer.
08:B397   8   8   LDA $1D           ; With an inactive timer, test just the high byte of speed.
08:B399   8   8   BEQ $08:B3A3      ; A zero high byte suppresses both movement and advance.
08:B39B   8   8   JSR $C615         ; Integrate only on the remaining path.
08:B39E   8   8   LDA #$6B
08:B3A0   8   8   JMP $B957         ; Service the shot countdown or advance the script using selector $6B on expiry.
```

### 08:B3A3

Stationary path with inactive timer.

```asm
; Source    M   X   Instruction       Interpretation
08:B3A3   8   8   RTS               ; Speeds from zero to $00FF reach this return. A synthetic $FFFF would move.
```

### 2A:F1E7

Independent route from the placed type 1 actor $41. Its action zero already appears in x2-additional-checkpoints-03.

```asm
; Source    M   X   Instruction       Interpretation
2A:F1E7   8   8   LDX $02           ; D belongs to the small actor at this point.
2A:F1E9   8   8   JSR ($F1F9,X)     ; Dispatch with an even byte offset.
```

### 2A:F241

Actor action two. The request does not require $1F50 when bit 7 of $1F3F is clear.

```asm
; Source    M   X   Instruction       Interpretation
2A:F241   8   8   LDA $1F3F         ; Sample the shared window status.
2A:F244   8   8   BMI $2A:F24F      ; While negative, take the selector path instead.
2A:F246   8   8   LDA #$06
2A:F248   8   8   STA $02           ; Switch to the inert action before requesting the player change.
2A:F24A   8   8   JSL $08DD38       ; Queue $B4 independently of the player dispatch.
2A:F24E   8   8   RTS
```

### 2A:F24F

Actor action two with the sign gate still set.

```asm
; Source    M   X   Instruction       Interpretation
2A:F24F   8   8   LDA $1F50
2A:F252   8   8   CMP #$02          ; Remain here unless $1F50 equals two.
2A:F254   8   8   BNE $2A:F260
2A:F256   8   8   LDA #$04
2A:F258   8   8   STA $02           ; Switch to action four.
2A:F25A   8   8   LDA #$01
2A:F25C   8   8   JSL $08C690       ; Select record one.
2A:F260   8   8   RTS
```

### 2A:F261

Actor actions four and six share the last RTS.

```asm
; Source    M   X   Instruction       Interpretation
2A:F261   8   8   LDA $1F50
2A:F264   8   8   CMP #$02
2A:F266   8   8   BEQ $2A:F272      ; Two holds action four.
2A:F268   8   8   LDA #$02
2A:F26A   8   8   STA $02           ; Only return to the request gate when $1F50 changes.
2A:F26C   8   8   LDA #$00
2A:F26E   8   8   JSL $08C690       ; Select record zero.
2A:F272   8   8   RTS               ; Action six enters this RTS directly.
```

### 08:DD38

This producer queues action $34 without forcing an entry substate.

```asm
; Source    M   X   Instruction       Interpretation
08:DD38   8   8   LDA #$B4          ; Bit 7 requests the change. The low seven bits are $34.
08:DD3A   8   8   STA $0A7B         ; Store at player +$A3 through the low WRAM mirror.
08:DD3D   8   8   LDA #$80
08:DD3F   8   8   TRB $0A7D         ; Clear the step override at player +$A5 while preserving the low bits.
08:DD42   8   8   RTL
```

### 08:9611

Active player dispatch. Rejected requests can remain pending.

```asm
; Source    M   X   Instruction       Interpretation
08:9611   8   8   LDA $A3
08:9613   8   8   BPL $08:962F      ; Without a request, use the current action.
08:9615   8   8   JSR $B99E         ; Check the active action. For $B4, $0C and $58 both reject the change.
08:9618   8   8   BEQ $08:962F      ; A rejected request bypasses the clear at $962D.
08:961A   8   8   LDA $A3
08:961C   8   8   AND #$7F          ; Remove the pending flag.
08:961E   8   8   JSR $C664         ; Write action $34 and clear +$03 on acceptance.
08:9621   8   8   LDA $A5
08:9623   8   8   BPL $08:962D      ; The $DD38 producer disables this optional override.
08:9625   8   8   LDA #$80
08:9627   8   8   TRB $A5
08:9629   8   8   LDA $A6
08:962B   8   8   STA $03
08:962D   8   8   STZ $A3           ; Consume the accepted request.
08:962F   8   8   LDX $02
08:9631   8   8   JMP ($9634,X)     ; Dispatch the resulting action in the same visit.
```

### 08:B5B5

Action $34 dispatches a second table.

```asm
; Source    M   X   Instruction       Interpretation
08:B5B5   8   8   LDX $03           ; Read the byte offset, without doubling.
08:B5B7   8   8   JMP ($B5BA,X)     ; Jump to one of the three bank-$08 handlers.
```

### 08:B5C0

Entry. No movement or script decrement yet.

```asm
; Source    M   X   Instruction       Interpretation
08:B5C0   8   8   LDA #$02
08:B5C2   8   8   STA $03           ; Select the wait step.
08:B5C4   8   8   LDA #$71
08:B5C6   8   8   JMP $C65A         ; Select record $71 on the current sheet.
```

### 08:B5C9

Wait for bit 7 of the current record flags, then configure ascent.

```asm
; Source    M   X   Instruction       Interpretation
08:B5C9   8   8   LDA $0F
08:B5CB   8   8   BPL $08:B5FD      ; While clear, only advance the current record.
08:B5CD   8   8   LDA #$04
08:B5CF   8   8   STA $03           ; Step four takes effect on the next dispatch.
08:B5D1   8   8   STA $64           ; Write the same four to +$64 and +$30.
08:B5D3   8   8   STA $30
08:B5D5   8   8   LDA #$11
08:B5D7   8   8   JSL $008549       ; Submit command $11.
08:B5DB   8   8   REP #$20
08:B5DD  16   8   STZ $1A           ; Zero horizontal speed.
08:B5DF  16   8   LDA #$0AA6
08:B5E2  16   8   STA $1C           ; Up by $0AA6 subpixels per call.
08:B5E4  16   8   LDA $1E5D
08:B5E7  16   8   STA $1E6E         ; Set both requested X limits to current camera X.
08:B5EA  16   8   STA $1E70
08:B5ED  16   8   LDA $1E60
08:B5F0  16   8   STA $1E78         ; Set both requested Y limits to current camera Y.
08:B5F3  16   8   STA $1E7E
08:B5F6  16   8   SEP #$20
08:B5F8   8   8   LDA #$6F
08:B5FA   8   8   JSR $C65A         ; Select record $6F.
08:B5FD   8   8   JSR $C65F         ; Advance once even on the selection visit. No displacement yet.
08:B600   8   8   RTS
```

### 08:B601

Exit motion. The range test uses the integer position after integration.

```asm
; Source    M   X   Instruction       Interpretation
08:B601   8   8   JSR $C615         ; Apply the same vertical step as the ladders, ignoring the two ladder gates.
08:B604   8   8   JSL $00D813       ; C clear requires relative X in [-64,320) and Y in [-64,288), tested with 16-bit bias and unsigned compares.
08:B608   8   8   BCC $08:B600      ; An in-range step returns through $B600 without advancing the script.
08:B60A   8   8   LDA #$FF
08:B60C   8   8   STA $1F36         ; Publish $FF after the first out-of-range step.
08:B60F   8   8   JMP $BA86         ; Select action $18 with substate zero.
```

### 08:BA86

Terminal request.

```asm
; Source    M   X   Instruction       Interpretation
08:BA86   8   8   SEP #$30          ; Force byte widths.
08:BA88   8   8   LDA #$18
08:BA8A   8   8   JSR $C664         ; Store $18 at +$02 and zero at +$03.
08:BA8D   8   8   RTS
```

### 00:9BC8

A scene-side sign test after the actor and display updates in x2-additional-checkpoints-03.

```asm
; Source    M   X   Instruction       Interpretation
00:9BC8   8   8   LDA $1F36         ; Read the shared completion byte with the scene direct page restored.
00:9BCB   8   8   BPL $00:9C0A      ; A surviving $FF falls through into the scene transition.
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-service-08b957.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-intro-door.md`
- `docs/parity/native-code/x2/x2-dynamic-trigger.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x3/x3-service-04a89d.md`
- `tools/parity/extract_x1_ladder_source.py`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Gameplay.X2/PlayerAnimationController.cs`
- `XSharp.Gameplay.X2/X2PlayerAnimationControl.cs`
- `XSharpShared/Engine/Parity/X2SceneMemory.cs`
- `tools/parity/test_x2_shared_queue.py`

## Open questions

- Regression from the 03/4 coordinates with no intervening writes, sheet zero and accepted $B4. Player (1344,288), camera (1280,288), zero Y fraction. Visit 1 selects $71 at $2F:A4BA. Visit 8 reaches flags $80 at $2F:A4CC. Visit 9 selects $6F at $2F:A49E and decrements its duration to $FE. Visits 10 through 15 leave integer Y at or above camera Y minus 64. Visit 16 crosses the margin on step seven, writes $FF and selects $18/00. These are isolated dispatch visits. A capture still needs to confirm the event at $29:E01D runs on that pass and measure actual starting position, competing requests and scene update order.
- Player.LadderMoving requires nonzero Velocity.Y and OnLadder. PlayerAnimationController passes this to X2PlayerAnimationControl.Step, where stationary ladder mode inhibits advance and therefore the shot decrement. With +$50=0 and zero speed the ROM still reaches $B957, underflows and selects $6B. Record the stationary case and the first movement after expiry. X2SceneMemory already exposes the four requested camera limits needed to check the $34 route. Requested limits and effective camera position can differ.
- X3 at $04:9F17 also counts four top-climb steps before stopping. In the X1 USA base revision the call at $81:8D8E precedes the zero test at $81:8D92. X1 applies a fifth step with the counter already zero. The X1 ladder extractor documents the separate Rev 1 relocation. No shared timing assumption is needed.
