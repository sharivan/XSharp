# X2 — Flame Stag wall rise and the width of the receiver check on allocation failure

Entry `$04:C5A1` at file offset `$0245A1` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $38 body or its indicated companion. Action eight chooses a wall, jumps and waits for the cling marker before its one follower request. $04:C5A1 is the shared tick after movement or failure. Failure skips just the first fixed-speed rise. A nonzero rise latch prevents a retry even though script fifteen is terminal immediately. The exceptional X16 path reaches the post-action receiver check before contact and weapon processing.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $38 role 0 | +$03 | 1 | Even phase including six at wall and ten on turn. | `04:C51B`, `04:C530`, `04:C566`, `04:C58C`, `04:C5E5` |
| Type 3 ID $38 role 0 | +$05 | 2 | Integer body X at directional choice. | `04:C542` |
| Type 3 ID $38 role 0 | +$08 | 2 | Post-motion integer Y. | `04:C5D7` |
| Type 3 ID $38 role 0 | +$0F | 1 | Terminal flag in bit seven. | `04:C560`, `04:C5A6` |
| Type 3 ID $38 role 0 | +$11 | 1 | Facing bit six. | `04:C540`, `04:C54F` |
| Type 3 ID $38 role 0 | +$1A | 2 | Active horizontal velocity. Zero during rise. | `04:C551`, `04:C596` |
| Type 3 ID $38 role 0 | +$1C | 2 | Signed upward velocity, first five then seven pixels. | `04:C558`, `04:C59B` |
| Type 3 ID $38 role 0 | +$1E | 1 | Gravity byte. The rise uses fixed velocity. | `04:C55E` |
| Type 3 ID $38 role 0 | +$20 | 2 | Pointer to the air descriptor. | `04:C573` |
| Type 3 ID $38 role 0 | +$28 | 1 | Weapon-response table selector. | `04:C0B2` |
| Type 3 ID $38 role 0 | +$2B | 1 | Terrain wall flags. | `04:C584` |
| Type 3 ID $38 role 0 | +$34 | 1 | Attempt latch independent of allocation success. | `04:C59F`, `04:C5AA`, `04:C5AE` |
| Type 3 ID $38 role 0 | +$35 | 2 | Flash followed by saved palette bits, read as one word on the X16 route. | `04:C0AC` |
| Type 3 ID $38 role 0 | +$37 | 2 | Saved horizontal velocity. The turn negates this copy. | `04:C553` |
| Low WRAM | $09DD | 2 | Player X when choosing the initial side. | `04:C544` |
| Low WRAM | $09E0 | 2 | Player Y controlling the rise limit. | `04:C5DC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C520` | `2E C5` | `04` | `04:C52E` | `04:C51D` | Wall rise phase offset $00. |
| `04:C522` | `60 C5` | `04` | `04:C560` | `04:C51D` | Wall rise phase offset $02. |
| `04:C524` | `7C C5` | `04` | `04:C57C` | `04:C51D` | Wall rise phase offset $04. |
| `04:C526` | `A6 C5` | `04` | `04:C5A6` | `04:C51D` | Wall rise phase offset $06. |
| `04:C528` | `E2 C3` | `04` | `04:C3E2` | `04:C51D` | Wall rise phase offset $08. |
| `04:C52A` | `1E C4` | `04` | `04:C41E` | `04:C51D` | Wall rise phase offset $0A. |
| `04:C52C` | `47 C4` | `04` | `04:C447` | `04:C51D` | Wall rise phase offset $0C. |
| `04:C571` | `4E D0` | `06` | `06:D04E` | `04:C570` | Flight contact and terrain pointer through DBR $06. |
| `04:C535` | `90 C6 08` | encoded | `08:C690` | `04:C534` | Choose the jump script. |
| `04:C56B` | `90 C6 08` | encoded | `08:C690` | `04:C56A` | Select the flight script. |
| `04:C578` | `73 C6 08` | encoded | `08:C673` | `04:C577` | Advance the newly selected script before returning. |
| `04:C57D` | `8D D9 00` | encoded | `00:D98D` | `04:C57C` | Apply gravity then fixed point motion. |
| `04:C581` | `5E CD 08` | encoded | `08:CD5E` | `04:C580` | Sample and correct terrain. |
| `04:C591` | `90 C6 08` | encoded | `08:C690` | `04:C590` | Select script fourteen. |
| `04:C5A2` | `73 C6 08` | encoded | `08:C673` | `04:C5A1` | Ordinary joins are X8. The failed request at $C5BA arrives with X16. PHP and PLP in this service preserve that difference. |
| `04:C5B3` | `90 C6 08` | encoded | `08:C690` | `04:C5B2` | Select the terminal rise script and continue into $C5B6 in x2-pool-fa37-1a. |
| `04:C5D2` | `AF D9 00` | encoded | `00:D9AF` | `04:C5D1` | A successful spawn reaches this move on the same scan. Later scans enter directly. |
| `04:C5EA` | `90 C6 08` | encoded | `08:C690` | `04:C5E9` | Select the wall script. |
| `04:C5F0` | `1E 85 00` | encoded | `00:851E` | `04:C5EF` | Queue command $74 after changing phases. |
| `04:C5F6` | `73 C6 08` | encoded | `08:C673` | `04:C5F5` | Advance once per visit. |
| `04:C0B7` | `52 D7 08` | encoded | `08:D752` | `04:C0B6` | Process the player first. The routine explicitly restores X8 before returning. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:C51B

Route the wall rise and its shared drop handlers.

```asm
; Source    M   X   Instruction       Interpretation
04:C51B   8   8   LDX $03           ; Read the phase as an even byte.
04:C51D   8   8   JMP ($C520,X)     ; Bank $04 words at offsets eight through twelve also serve action four.
```

### 04:C52E

Set the opening velocity and wait for the jump marker.

```asm
; Source    M   X   Instruction       Interpretation
04:C52E   8   8   LDA #$02
04:C530   8   8   STA $03           ; Offset two waits through the opening selector.
04:C532   8   8   LDA #$0B
04:C534   8   8   JSL $08C690       ; Choose the jump script.
04:C538   8   8   REP #$30          ; Widen both register groups.
04:C53A  16  16   LDX #$F900        ; Prepare seven pixels to the left.
04:C53D  16  16   LDA #$0040
04:C540  16  16   TRB $11           ; Mask off the right-facing bit, preserving the high adjacent byte.
04:C542  16  16   LDA $05
04:C544  16  16   CMP $09DD
04:C547  16  16   BPL $04:C551      ; BMI would indicate body X below player X. Equality takes this BPL and keeps left.
04:C549  16  16   LDX #$0700
04:C54C  16  16   LDA #$0040
04:C54F  16  16   TSB $11           ; Set the right-facing flag and keep the positive speed.
04:C551  16  16   STX $1A           ; Install the active and saved jump velocities without the action-four reversal check.
04:C553  16  16   STX $37
04:C555  16  16   LDA #$0500
04:C558  16  16   STA $1C           ; Upward speed starts at five pixels.
04:C55A  16  16   SEP #$30
04:C55C   8   8   LDA #$40
04:C55E   8   8   STA $1E           ; Decimal 64 gravity increment in byte mode.
04:C560   8   8   BIT $0F           ; This same marker check runs immediately after setup.
04:C562   8   8   BPL $04:C577
04:C564   8   8   LDA #$04
04:C566   8   8   STA $03           ; Terminal flag selects moving offset four.
04:C568   8   8   LDA #$0C
04:C56A   8   8   JSL $08C690       ; Select the flight script.
04:C56E   8   8   REP #$20
04:C570  16   8   LDA #$D04E        ; Install the shared air descriptor.
04:C573  16   8   STA $20
04:C575  16   8   SEP #$20
04:C577   8   8   JSL $08C673       ; Advance the newly selected script before returning.
04:C57B   8   8   RTS               ; The first move needs another phase dispatch.
```

### 04:C57C

Integrate until a wall or tick after allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
04:C57C   8   8   JSL $00D98D       ; Apply gravity then fixed point motion.
04:C580   8   8   JSL $08CD5E       ; Sample and correct terrain.
04:C584   8   8   LDA $2B
04:C586   8   8   AND #$03          ; Low two bits detect either wall. No wall joins the common tick.
04:C588   8   8   BEQ $04:C5A1
04:C58A   8   8   LDA #$06
04:C58C   8   8   STA $03           ; Phase six waits on the wall.
04:C58E   8   8   LDA #$0E
04:C590   8   8   JSL $08C690       ; Select script fourteen.
04:C594   8   8   REP #$20
04:C596  16   8   STZ $1A           ; Clear active horizontal motion, retaining +$37 for the eventual turn.
04:C598  16   8   LDA #$0700
04:C59B  16   8   STA $1C           ; Set seven pixels upward.
04:C59D  16   8   SEP #$20
04:C59F   8   8   STZ $34           ; Reset the rise latch before the marker wait.
04:C5A1   8   8   JSL $08C673       ; Ordinary joins are X8. The failed request at $C5BA arrives with X16. PHP and PLP in this service preserve that difference.
04:C5A5   8   8   RTS               ; Resume at $04:C099 with the incoming index width.
```

### 04:C5A6

Choose the first rising flame before checking capacity.

```asm
; Source    M   X   Instruction       Interpretation
04:C5A6   8   8   BIT $0F           ; Test the previous script flags before movement.
04:C5A8   8   8   BPL $04:C5F3      ; Nonterminal joins the normal script advance at $C5F3.
04:C5AA   8   8   LDA $34
04:C5AC   8   8   BNE $04:C5D1      ; A previous attempt bypasses the allocator even on failure.
04:C5AE   8   8   INC $34           ; Set the latch before changing scripts.
04:C5B0   8   8   LDA #$0F
04:C5B2   8   8   JSL $08C690       ; Select the terminal rise script and continue into $C5B6 in x2-pool-fa37-1a.
```

### 04:C5D1

Rise seven pixels until the player is strictly more than 96 pixels below.

```asm
; Source    M   X   Instruction       Interpretation
04:C5D1   8   8   JSL $00D9AF       ; A successful spawn reaches this move on the same scan. Later scans enter directly.
04:C5D5   8   8   REP #$21          ; Clear carry and widen A.
04:C5D7  16   8   LDA $08
04:C5D9  16   8   ADC #$0060        ; Use completed integer Y plus 96.
04:C5DC  16   8   CMP $09E0
04:C5DF  16   8   BPL $04:C5F3      ; N clear includes equality. Stay in phase six for another scan.
04:C5E1  16   8   SEP #$20
04:C5E3   8   8   LDA #$0A
04:C5E5   8   8   STA $03           ; Offset ten turns into the common drop.
04:C5E7   8   8   LDA #$0D
04:C5E9   8   8   JSL $08C690       ; Select the wall script.
04:C5ED   8   8   LDA #$74
04:C5EF   8   8   JSL $00851E       ; Queue command $74 after changing phases.
04:C5F3   8   8   SEP #$20          ; Normalize M8 on joins from both register widths.
04:C5F5   8   8   JSL $08C673       ; Advance once per visit.
04:C5F9   8   8   RTS               ; Return to recovery and collision processing.
```

### 04:C0AA

Alternate X16 entry to the receiver tail shared with failed volley shots.

```asm
; Source    M   X   Instruction       Interpretation
04:C0AA   8  16   LDA #$0E          ; The accumulator is still byte-sized. Recovery and forced-jump updates do not normalize X.
04:C0AC   8  16   LDX $35           ; Here LDX reads +$35 and +$36 together. The usual X8 case is in x2-flame-stag.
04:C0AE   8  16   BEQ $04:C0B2      ; Only a zero word keeps row fourteen.
04:C0B0   8  16   LDA #$05          ; Nonzero selects row five, including zero flash with saved value eight.
04:C0B2   8  16   STA $28           ; Publish the receiver before either contact scan.
04:C0B4   8  16   STZ $3A
04:C0B6   8  16   JSL $08D752       ; Process the player first. The routine explicitly restores X8 before returning.
```

## Sources

- `docs/parity/native-code/x2/x2-flame-stag.md`
- `docs/parity/native-code/x2/x2-pool-fa37-1a.md`
- `docs/parity/native-code/x2/x2-pool-f653-26.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/bosses/review/X2-FlameStag.md`
- `docs/bosses/review/flame-stag/Timing.md`
- `docs/bosses/review/flame-stag/Contact.md`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagContact.cs`
- `XSharp.Tests/X2FlameStagControlTests.cs`
- `XSharp.Tests/X2FlameStagContactTests.cs`
- `tools/parity/test_x2_bank04_stag_fire.py`

## Open questions

- Use fire_samples(image,True,blocked,saved) from the same owner state as X2FlameStagControlTests.Decision(4). At n=-1 provide player (100,200), body (100,256), draw five, clear trails and no enemies running in parallel. Give the n8 terrain probe a wall bit without correction and otherwise report clear. Command services are intercepted. Action eight ignores a pending reversal request and keeps its value. At n8 X=93, Y=251.25 and the horizontal velocity stops. The flame allocation is attempted on n23.
- On success the follower has header $0001, ID $1A, argument two and owner $0D18 at +$37. The body moves immediately to Y=244.25. On failure it remains at 251.25 and moves on n24. The strict integer comparison holds at Y=104 then schedules the drop turn at 97.25 on n44 or n45. Fifteen visits later both paths enter the drop at +7 pixels horizontally and zero vertically. The Buster control uses (93,254) at n23.
- The eight hostile slots are occupied in a synthetic control. The failed $00:DB1C probe leaves X16. It persists through the combat return and $04:C0AC executes LDX +$35 as a word, including the saved bits at +$36. With zero flash and saved value eight the chosen receiver becomes five. The stage 04 key $5D loader produces that saved value in test_real_stage_four_loader_delivers_key_5d_to_both_roles. The controls supply the same saved byte in isolation. Successful allocation or saved zero restores receiver fourteen in the absence of flash.
- The test injects a column-zero Buster via the player-shot scan and restores the target player coordinates before the body dispatch. The body receives a genuine overlap at $08:DA9B. Both paths mark shot +$30=1. The narrow path and the wide path with saved zero produce raw HP $9F and flash 59. With the wide nonzero high byte the body returns HP $A0 and flash zero. FlameStagContact.Receiver uses only Flash, and its Response for column zero is one for row fourteen and zero for row five. No in-play source of eight simultaneous hostile records in this room is established.
