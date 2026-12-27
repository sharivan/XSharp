# X1 — Sigma terminal ramp, player action $34 and camera exit

X1 USA v1.0, $84:A014 at headerless file offset $022014. The encounter requests action $34 when an odd-clock increment reaches 24, seven increments before the ramp stops. The player tests the previous marker before ticking selector $49. On visit nine of an uninterrupted player sequence it requests equal camera bounds, installs selector $47 and immediately ticks that selector. Vertical movement begins one visit later. This follows the actor-side handoff in x1-actor-65. The final window is a distinct gate before this action. The integrated CPU control below advances the real text task on its own stack and tests when the player and stage logic can observe each change.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Encounter defeat substate. | `88:CD30`, `88:CE69` |
| Low WRAM | $0B9C | 1 | Clock low bit. | `88:CE8B` |
| Low WRAM | $00CB | 3 | Equal ramp bytes. Only the first is tested. | `88:CE70`, `88:CE91`, `88:CE99`, `88:CE9C`, `88:CE9F` |
| Low WRAM | $1F23 | 1 | Set on retirement-window failure. | `81:9239` |
| Low WRAM | $1F7B | 1 | Fortress progression. | `88:CE6D` |
| Low WRAM | $1E5E | 2 | Requested minimum X. | `81:9211` |
| Low WRAM | $1E60 | 2 | Requested maximum X. | `81:9214` |
| Low WRAM | $1E68 | 2 | Requested minimum Y. | `81:921A` |
| Low WRAM | $1E6E | 2 | Requested maximum Y. | `81:921D` |
| D = $0BA8 | +$02 | 2 | Action and substate. | `84:A016`, `84:A019`, `81:829C`, `81:91DD`, `81:91F9`, `81:96C6`, `81:96C8` |
| D = $0BA8 | +$07 | 3 | Fraction and integer Y. | `81:922D`, `81:9231` |
| D = $0BA8 | +$0F | 1 | Script marker. Bit seven gates launch before the next tick. | `81:91F3`, `81:9228` |
| D = $0BA8 | +$1A | 4 | Horizontal velocity zero and upward $0AA6. | `81:9207`, `81:920C` |
| D = $0BA8 | +$30 | 1 | Protection input at the next player entry. | `81:91FD` |
| D = $0BA8 | +$64 | 1 | Mode four. | `81:91FB` |
| Group $00 at $AF:A210 | +$0092 | 2 | Selector $49. Add the word to the group base for $AF:A361. Initial duration 1, marker $00 and image $3E. | `81:91EE`, `81:9224` |
| Group $00 at $AF:A210 | +$008E | 2 | Selector $47. Add the word to the group base for $AF:A345. Initial duration 255, marker $80 and image $3C. | `81:91EE`, `81:9224` |
| Group $18 at $AF:A210 | +$0092 | 2 | Selector $49. Add the word to the group base for $AF:A361. Initial duration 1, marker $00 and image $3E. | `81:91EE`, `81:9224` |
| Group $18 at $AF:A210 | +$008E | 2 | Selector $47. Add the word to the group base for $AF:A345. Initial duration 255, marker $80 and image $3C. | `81:91EE`, `81:9224` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82D5` | `DD 91` | `81` | `81:91DD` | `81:829E` | Player action $34. |
| `81:91E2` | `E8 91` | `81` | `81:91E8` | `81:91DF` | Offset $00. Start. |
| `81:91E4` | `F3 91` | `81` | `81:91F3` | `81:91DF` | Offset $02. Wait for negative marker. |
| `81:91E6` | `2D 92` | `81` | `81:922D` | `81:91DF` | Offset $04. Rise and test. |
| `88:CD43` | `62 CE` | `88` | `88:CE62` | `88:CD32` | Defeat offset $0E. |
| `88:CD45` | `8B CE` | `88` | `88:CE8B` | `88:CD32` | Defeat offset $10. |
| `88:CE82` | `B4 CE` | `88` | `88:CEB4` | `88:CE81` | Periodic companion. |
| `88:CE85` | `C1 CE` | `88` | `88:CEC1` | `88:CE84` | Repeated effect request. |
| `88:CE88` | `B4 80 82` | encoded | `82:80B4` | `88:CE87` | Present. |
| `88:CEA7` | `14 A0 84` | encoded | `84:A014` | `88:CEA6` | Request $34 once on the path from zero. |
| `88:CEAB` | `C1 CE` | `88` | `88:CEC1` | `88:CEAA` | Repeated request precedes the periodic companion in this phase. |
| `88:CEAE` | `B4 CE` | `88` | `88:CEB4` | `88:CEAD` | Periodic companion. |
| `88:CEB1` | `B4 80 82` | encoded | `82:80B4` | `88:CEB0` | Present. |
| `81:91EF` | `07 8F 84` | encoded | `84:8F07` | `81:91EE` | Start selector $49 without ticking. |
| `81:9202` | `CD 88 80` | encoded | `80:88CD` | `81:9201` | Request $0F. |
| `81:9225` | `07 8F 84` | encoded | `84:8F07` | `81:9224` | Replace the sequence with selector $47. |
| `81:9229` | `EA 8E 84` | encoded | `84:8EEA` | `81:9228` | Tick either selector. First $47 duration changes from $FF to $FE. |
| `81:922E` | `5D 82 82` | encoded | `82:825D` | `81:922D` | Subtract vertical speed from Y, including fraction. No gravity. |
| `81:9232` | `6E 80 82` | encoded | `82:806E` | `81:9231` | Compare integer position with camera. Accept signed relative X from -64 through 319 and Y from -64 through 287. |
| `81:923D` | `C2 96` | `81` | `81:96C2` | `81:923C` | Select $18 with substate zero. |
| `AF:A000` | `10 A2 AF` | encoded | `AF:A210` | `81:91EE` | Group $00. Each selector addresses a relative word from this base. |
| `AF:A048` | `10 A2 AF` | encoded | `AF:A210` | `81:91EE` | Group $18. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:CD30

Actor $65 defeat dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
88:CD30   8   8   LDX $02
88:CD32   8   8   JMP ($CD35,X)     ; Offsets $0E and $10 in the table at $CD35.
```

### 88:CE62

Ramp setup from x1-actor-65.

```asm
; Source    M   X   Instruction       Interpretation
88:CE62   8   8   LDA $1F2C
88:CE65   8   8   BMI $88:CE81      ; Negative window state stalls.
88:CE67   8   8   LDA #$10
88:CE69   8   8   STA $02           ; Select offset $10.
88:CE6B   8   8   LDA #$04
88:CE6D   8   8   STA $1F7B         ; Fortress progression four.
88:CE70   8   8   STZ $00CB         ; Clear all three ramp bytes.
88:CE73   8   8   STZ $00CC
88:CE76   8   8   STZ $00CD
88:CE79   8   8   LDA #$3F
88:CE7B   8   8   STA $00CA
88:CE7E   8   8   STZ $00C9
88:CE81   8   8   JSR $CEB4         ; Periodic companion.
88:CE84   8   8   JSR $CEC1         ; Repeated effect request.
88:CE87   8   8   JML $8280B4       ; Present.
```

### 88:CE8B

Ramp update.

```asm
; Source    M   X   Instruction       Interpretation
88:CE8B   8   8   LDA $0B9C
88:CE8E   8   8   LSR A             ; LSR moves clock parity to C.
88:CE8F   8   8   BCC $88:CEAA
88:CE91   8   8   LDA $00CB
88:CE94   8   8   CMP #$1F
88:CE96   8   8   BEQ $88:CEAA      ; Stop only on exact $1F.
88:CE98   8   8   INC A
88:CE99   8   8   STA $00CB         ; Copy incremented first byte across all three.
88:CE9C   8   8   STA $00CC
88:CE9F   8   8   STA $00CD
88:CEA2   8   8   CMP #$18          ; Test after increment.
88:CEA4   8   8   BNE $88:CEAA
88:CEA6   8   8   JSL $84A014       ; Request $34 once on the path from zero.
88:CEAA   8   8   JSR $CEC1         ; Repeated request precedes the periodic companion in this phase.
88:CEAD   8   8   JSR $CEB4         ; Periodic companion.
88:CEB0   8   8   JML $8280B4       ; Present.
```

### 84:A014

Request action $34 by long call. M8/X8 with actor D and DBR $86. PBR changes for this call, D and DBR do not.

```asm
; Source    M   X   Instruction       Interpretation
84:A014   8   8   LDA #$34          ; A low = $34. N and Z clear. C, V, hidden B and both indices are unchanged on RTL.
84:A016   8   8   STA $0BAA         ; Absolute player action.
84:A019   8   8   STZ $0BAB         ; Clear substate. Leave player +$6E unchanged.
84:A01C   8   8   RTL
```

### 81:829C

Player D=$0BA8 after common preparation. M8/X8, DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02
81:829E   8   8   JMP ($82A1,X)     ; Even byte offset in the player action table.
```

### 81:91DD

Player substate dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
81:91DD   8   8   LDX $03
81:91DF   8   8   JMP ($91E2,X)     ; Byte offset in program bank $81.
```

### 81:91E8

Player visit one.

```asm
; Source    M   X   Instruction       Interpretation
81:91E8   8   8   LDA #$02
81:91EA   8   8   STA $03           ; Select offset two.
81:91EC   8   8   LDA #$49
81:91EE   8   8   JSL $848F07       ; Start selector $49 without ticking.
81:91F2   8   8   RTS
```

### 81:91F3

Player visits two through nine for groups zero and $18.

```asm
; Source    M   X   Instruction       Interpretation
81:91F3   8   8   LDA $0F
81:91F5   8   8   BPL $81:9228      ; Tick if the previous marker is nonnegative.
81:91F7   8   8   LDA #$04
81:91F9   8   8   STA $03           ; Select offset four for the following visit.
81:91FB   8   8   STA $64
81:91FD   8   8   STA $30           ; Set +$64 and protection byte +$30 to four.
81:91FF   8   8   LDA #$0F
81:9201   8   8   JSL $8088CD       ; Request $0F.
81:9205   8   8   REP #$20
81:9207  16   8   STZ $1A           ; Clear horizontal speed.
81:9209  16   8   LDA #$0AA6
81:920C  16   8   STA $1C           ; Upward 2726 subpixels per visit.
81:920E  16   8   LDA $1E4D
81:9211  16   8   STA $1E5E         ; Request min X and max X at camera X.
81:9214  16   8   STA $1E60
81:9217  16   8   LDA $1E50
81:921A  16   8   STA $1E68         ; Request min Y and max Y at camera Y.
81:921D  16   8   STA $1E6E
81:9220  16   8   SEP #$20
81:9222   8   8   LDA #$47
81:9224   8   8   JSL $848F07       ; Replace the sequence with selector $47.
81:9228   8   8   JSL $848EEA       ; Tick either selector. First $47 duration changes from $FF to $FE.
81:922C   8   8   RTS
```

### 81:922D

Player rise.

```asm
; Source    M   X   Instruction       Interpretation
81:922D   8   8   JSL $82825D       ; Subtract vertical speed from Y, including fraction. No gravity.
81:9231   8   8   JSL $82806E       ; Compare integer position with camera. Accept signed relative X from -64 through 319 and Y from -64 through 287.
81:9235   8   8   BCC $81:922C      ; Clear carry returns inside the window. Neither path ticks the script.
81:9237   8   8   LDA #$FF
81:9239   8   8   STA $1F23         ; Outside, publish $FF.
81:923C   8   8   JMP $96C2         ; Select $18 with substate zero.
```

### 81:96C2

Common terminal request.

```asm
; Source    M   X   Instruction       Interpretation
81:96C2   8   8   SEP #$30          ; Normalize byte widths.
81:96C4   8   8   LDA #$18
81:96C6   8   8   STA $02           ; Store action $18.
81:96C8   8   8   STZ $03
81:96CA   8   8   RTS               ; RTS. A low is $18, N and Z clear, C still set.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-65.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-event-0a.md`
- `docs/parity/native-code/x1/x1-event-0c.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs`
- `tools/parity/test_x1_bank03.py`
- `docs/parity/native-code/x1/x1-capsule.md`
- `docs/parity/native-code/x1/x1-service-83f67e.md`
- `docs/parity/native-code/x1/x1-boot-scheduler.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `docs/parity/native-code/x1/x1-shared-80e9d8.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-shared-80a1ca.md`
- `tools/parity/test_x1_sigma_handoff.py`
- `tools/parity/test_x1_sigma_window.py`
- `tools/parity/native_cartridge.py`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/WolfSigma.cs`

## Open questions

- Regression case. Begin the ramp on an odd clock and alternate parity. Actor update 47 requests the action. Player visit eight publishes the negative marker but has not launched. Visit nine writes both limit pairs. Starting at relative integer Y 112 with zero fraction and valid X, the seventeenth vertical step at visit 26 reaches Y -70 and selects $18.
- BaseEngine associates $65 with JediSigma. JediSigma.OnDying assigns its DYING state. That method does not specify the odd-clock ramp, the previous-marker decision or the precise player exit test. Compare the complete scene controller before assigning a gameplay discrepancy.
- Reuse the stage $0C fall of test_x1_sigma_handoff, including both floor programs. At t106 allow one small record at $1928. Supply the active player at (128,176) with standing contact, action $1E, camera (0,0), and the existing $1F19 restriction. Each visit uses $80:E559, $81:8136 up to $81:8167, the actor fragment $80:D267 up to $80:D2A0, then a separate stage poll at $80:9AA6. The queue resets and $0B9C = t mod 256 are supplied. The stage poll omits the intervening camera and display services.
- The scheduler opportunity for slot $30 follows those fragments. $80:8061 supplies the two stack tops $013F and $01FF from the DBR $86 table. The posted worker enters $80:E6C7 via $80:80AB and the scheduler restores its suspended continuations. Start held from t106 gives an open request at t106, worker launch at t196 with selector $1E, and prompt requests at t207, t251 and t292. $80:E833 accepts them at t208, t252 and t293 with $0BDE=$1000 and zero rising bits. With no buttons the first prompt instead appears at t458. Right at t459 and raw $2000 at t460 keep waiting. Raw $0010 at t461 is accepted with the default bindings.
- The worker clears its status at t331. The window sees zero at t332. The scene bit at $1F2C clears at t421 after the boss has polled it. At t422 the boss observes that edge, writes four to $1F7B, clears the color ramp and releases the small record in the following scan. At t424 the mask-seven emitter can take this free slot. Its $84:A46D store requests one zero byte at $70:1000. The image header at $00:FFD8 declares no SRAM. The test does not retain the write and stops before the read at $84:A471.
- A separate control fills that slot after t422, leaving all small records reserved. The odd-clock ramp reaches 24 at t469 after the player has already run. The first player visit at t470 arms the wait. The marker appears at t477. Launch is t478, and 23 movement visits take Y from 176 to −17642/256. At t501 the player stores $FF at $1F23 and selects action $18. With nonzero HP and no alternate-route flag, the stage poll selects phase 8 that same visit and stops before $80:9AF9. This case reaches the original request, not the next mode.
- BaseEngine maps X1 actor $65 to JediSigma, whose OnDying selects DYING. The reviewed WolfSigma class declares no additional body behaviour. Verify the final window, actor and handoff on a managed campaign path before inferring parity. Actual camera movement, the free-slot device response, intervening stage changes and display-frame timing remain open. The independent post-exit control starts at $80:9C09 in x1-shared-80a1ca.
