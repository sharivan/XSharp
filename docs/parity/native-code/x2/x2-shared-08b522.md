# X2 — Stage five checkpoint seven replaces the running action before its local stop

Entry `$08:B522` at file offset `$043522` in the unheadered image. X2 USA. The variant-five startup choice $08:9517 selects action $44. The stage-five checkpoint-seven sequence preserves this choice. Action entry is through $08:9631 and the word at $08:9678, then +$03 indexes five words at $08:B527. D=$09D8, DBR=$06, A8/X8, binary arithmetic. A widens for positions, camera limits and comparisons. All paths return near in byte widths. Step zero clears $1F53, starts the player 256 pixels right and 112 down from the current camera, and prepares horizontal speed −376/256. Step two waits for a nonzero signal. Step four moves on every visit and latches the left camera bound on a negative signal. Step six keeps moving until integer X is at or left of camera X plus 16. Only that local threshold selects step eight and clears the draw gate. The observed sequence changes scene before reaching it.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D | +$03 | 1 | Step zero, two, four, six or eight. The last is exercised only with the old controller retained. | `08:B522`, `08:B533`, `08:B576`, `08:B582`, `08:B5AF` |
| Player at D | +$0E | 1 | Draw gate cleared in setup and at local completion, set to four by the nonzero signal. | `08:B538`, `08:B578`, `08:B5B1` |
| Player at D | +$69 | 1 | Player facing byte cleared before the leftward run. | `08:B53A` |
| Player at D | +$05 | 2 | Integer X. Motion also updates the fractional byte at +$04, excluded from the final comparison. | `08:B544`, `08:B58E`, `08:B597`, `08:B5A7` |
| Player at D | +$08 | 2 | Integer Y placed relative to the starting camera. | `08:B54D` |
| Player at D | +$1A | 2 | Signed 8.8 horizontal velocity. Both movement paths add it once. | `08:B564`, `08:B58E`, `08:B597` |
| Low WRAM | $1F53 | 1 | Phase signal. The observed scheduler writes one on 109 and $FF on 469. | `08:B535`, `08:B56F`, `08:B57B` |
| Low WRAM | $1E5D | 2 | Camera X before the post-actor camera pass. | `08:B53E`, `08:B55B`, `08:B586`, `08:B5A1` |
| Low WRAM | $1E60 | 2 | Initial camera Y for placement. | `08:B546` |
| Low WRAM | $1E6E | 2 | Left camera limit latched on the transition to six. | `08:B589` |
| Low WRAM | $1E70 | 2 | Right camera limit fixed during entry. | `08:B55E` |
| Low WRAM | $1E84 | 2 | Horizontal camera reference set to 128. | `08:B552` |
| Low WRAM | $1E86 | 2 | Second camera word set to 256. | `08:B558` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:B527` | `31 B5` | `08` | `08:B531` | `08:B524` | Set up camera-relative entry and start the wait. |
| `08:B529` | `6F B5` | `08` | `08:B56F` | `08:B524` | Poll the first scene signal. |
| `08:B52B` | `7B B5` | `08` | `08:B57B` | `08:B524` | Move until the negative signal and lock the left limit. |
| `08:B52D` | `97 B5` | `08` | `08:B597` | `08:B524` | Compare after each further step. |
| `08:B52F` | `B3 B5` | `08` | `08:B5B3` | `08:B524` | Return only. Reached through the controlled extension. |
| `08:B56B` | `90 C6 08` | encoded | `08:C690` | `08:B56A` | Initialize the script without advancing it here. |
| `08:B58F` | `E3 D9 00` | encoded | `00:D9E3` | `08:B58E` | Add signed 8.8 X velocity to 16.8 X. |
| `08:B593` | `73 C6 08` | encoded | `08:C673` | `08:B592` | Advance the script once. |
| `08:B598` | `E3 D9 00` | encoded | `00:D9E3` | `08:B597` | Execute another horizontal step. |
| `08:B59C` | `73 C6 08` | encoded | `08:C673` | `08:B59B` | Advance the script once. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:B522

One even byte displacement into a program-bank table.

```asm
; Source    M   X   Instruction       Interpretation
08:B522   8   8   LDX $03           ; Load the local step.
08:B524   8   8   JMP ($B527,X)     ; Jump through the corresponding word in bank $08.
```

### 08:B531

Step zero. No movement on the initialization visit.

```asm
; Source    M   X   Instruction       Interpretation
08:B531   8   8   LDA #$02          ; Prepare the waiting step.
08:B533   8   8   STA $03           ; Store step two.
08:B535   8   8   STZ $1F53         ; Consume no stale scene signal.
08:B538   8   8   STZ $0E           ; Clear the draw gate.
08:B53A   8   8   STZ $69           ; Clear the facing byte.
08:B53C   8   8   REP #$21          ; Widen A and clear carry.
08:B53E  16   8   LDA $1E5D         ; Read camera X.
08:B541  16   8   ADC #$0100        ; Add one 256-pixel width modulo 65536.
08:B544  16   8   STA $05           ; Write integer X only.
08:B546  16   8   LDA $1E60         ; Read camera Y.
08:B549  16   8   CLC               ; Discard the X overflow.
08:B54A  16   8   ADC #$0070        ; Add 112 pixels modulo 65536.
08:B54D  16   8   STA $08           ; Write integer Y only.
08:B54F  16   8   LDA #$0080        ; Prepare the 128-pixel horizontal reference.
08:B552  16   8   STA $1E84         ; Set the camera reference.
08:B555  16   8   LDA #$0100        ; Prepare the 256-pixel span.
08:B558  16   8   STA $1E86         ; Set the second camera word.
08:B55B  16   8   LDA $1E5D         ; Re-read camera X.
08:B55E  16   8   STA $1E70         ; Fix the right bound at the starting camera X.
08:B561  16   8   LDA #$FE88        ; Load signed 8.8 velocity −376.
08:B564  16   8   STA $1A           ; Store the horizontal step for later.
08:B566  16   8   SEP #$20          ; Restore byte A.
08:B568   8   8   LDA #$52          ; Select script $52.
08:B56A   8   8   JSL $08C690       ; Initialize the script without advancing it here.
08:B56E   8   8   RTS               ; Wait for a later player visit.
```

### 08:B56F

Step two. The first nonzero signal changes state but still does not move.

```asm
; Source    M   X   Instruction       Interpretation
08:B56F   8   8   LDA $1F53         ; Read the same byte reset on entry.
08:B572   8   8   BEQ $08:B57A      ; Zero returns immediately.
08:B574   8   8   LDA #$04          ; Prepare step and visibility value four.
08:B576   8   8   STA $03           ; Enter moving step four.
08:B578   8   8   STA $0E           ; Set the player draw gate to four.
08:B57A   8   8   RTS               ; Wait visits do not advance the script.
```

### 08:B57B

Step four. The sign branch controls the camera latch, not the motion.

```asm
; Source    M   X   Instruction       Interpretation
08:B57B   8   8   LDA $1F53         ; Observe the latest scene signal.
08:B57E   8   8   BPL $08:B58E      ; Nonnegative proceeds directly to horizontal motion.
08:B580   8   8   LDA #$06          ; Select the closing step.
08:B582   8   8   STA $03           ; Publish step six before moving.
08:B584   8   8   REP #$20          ; Widen A.
08:B586  16   8   LDA $1E5D         ; Sample current camera X before the later camera pass.
08:B589  16   8   STA $1E6E         ; Save it as the lower X limit.
08:B58C  16   8   SEP #$20          ; Restore narrow A.
08:B58E   8   8   JSL $00D9E3       ; Add signed 8.8 X velocity to 16.8 X.
08:B592   8   8   JSL $08C673       ; Advance the script once.
08:B596   8   8   RTS               ; No camera plus 16 comparison on the transition itself.
```

### 08:B597

Step six. Carry is from the unsigned post-motion compare.

```asm
; Source    M   X   Instruction       Interpretation
08:B597   8   8   JSL $00D9E3       ; Execute another horizontal step.
08:B59B   8   8   JSL $08C673       ; Advance the script once.
08:B59F   8   8   REP #$21          ; Widen A and clear carry.
08:B5A1  16   8   LDA $1E5D         ; Read the current integer camera X.
08:B5A4  16   8   ADC #$0010        ; Add sixteen modulo 65536.
08:B5A7  16   8   CMP $05           ; Compare to player X, ignoring the player fractional byte.
08:B5A9  16   8   SEP #$20          ; Restore byte width without changing carry.
08:B5AB   8   8   BCC $08:B5B3      ; Carry clear means the player is still to the right. Return.
08:B5AD   8   8   LDA #$08          ; Prepare the terminal offset.
08:B5AF   8   8   STA $03           ; Select the isolated return.
08:B5B1   8   8   STZ $0E           ; Clear the draw gate after the final advance.
```

### 08:B5B3

End of step six and entire step eight.

```asm
; Source    M   X   Instruction       Interpretation
08:B5B3   8   8   RTS               ; Return without any further update.
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-shared-2ad674.md`
- `docs/parity/native-code/x2/x2-shared-00a702.md`
- `docs/parity/native-code/x2/x2-shared-00a6ed.md`
- `docs/parity/native-code/x2/x2-shared-08ab24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08b97c.md`
- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `tools/parity/test_x2_room_effects.py`
- `tools/parity/test_x2_late_successors.py`
- `tools/parity/test_x2_crab_rematch.py`
- `tools/parity/test_x2_bank08_window.py`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `tools/parity/test_x2_scripted_actions.py`

## Open questions

- The timer control starts at $2A:D8D9 with +$39=1 on the second Sigma body and transfers the resulting variant to the $00:9A67 decision. It skips the intervening fade and progression updates. From there the mode-six dispatcher, stage-five loader, original foreground, player, actors, horizontal camera and phase counters run with the existing wait and presentation hooks. Visit one is the first $D3=2 update, not a VBlank or a movie frame. The test does not write $09CC during this sequence. It checks one increment at $00:CE8C per visit through 517. The stage-seven injection in x2-shared-08ab24 demonstrates selector precedence separately.
- Visit one selects $44 and loads checkpoint position (4096,3584), camera (3840,3840). Visit two enters step two at (4096,3952), with +$0E=0. A late actor sets $1F54 on 38. The scheduler first acts on it on 39. On 109 the scheduler writes $1F53=1 before player dispatch, selecting step four with +$0E=4 and no X step yet. From 110 through 517 inclusive the player makes 408 steps, so X in subpixels is 4096×256 − 376×(visit − 109). Camera X first leaves 3840 on 197.
- On 469 $00:A315 writes $1F53=$FF. $08:B589 copies 3440 to $1E6E before the horizontal step, then X becomes 3567.25. The later camera pass leaves X=3439 for that one visit, returning to 3440 on 470. On 517 the scheduler selects $D3=4, but still runs the player and leaves X=3496.75, step six and +$0E=4. Visit 518 selects $D2=2 and skips the player. The next setup clears the player header before selecting stage three checkpoint five.
- Counterfactual control. Freeze the camera after the switch and invoke the old action alone. Its 27th extra update still reads X=3457+24/256. On the 28th X reaches 3455+160/256, step eight clears +$0E and the next dispatch returns without moving. A separate boundary test accepts X=3456+255/256, rejects 3457+255/256 and exercises unsigned 16-bit wrap of camera plus 16. No late player update in this control is attributed to the natural caller.
- The historical GameManager carries NativeStageVariant independently of checkpoint. The level's ordinary stage-five record set covers the first four checkpoints. A host reproduction needs the separate scripted setup and its owner transition. Waiting unconditionally for the local step-eight condition would overrun the CPU segment. No frame rendering, full ending playback or corresponding X1 or X3 sequence is established.
