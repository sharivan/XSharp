# X2 — Flame Stag combat dispatch, forced choices and recoil

X2 USA event $38 uses three successive byte offsets for role, body mode and combat action. The completed HP refill schedules a wall jump directly. Combat calls the action before decrementing recovery and forced-jump counters, then samples the receiver, resolves contact and scans weapons. Every ordinary decision advances the shared random stream, even when all 16 entries force a wall jump. Recoil on a surviving weakness hit begins on the next dispatch, moves on its first update and schedules a volley at the landing marker. The later wall jump tests a word for reversal despite the byte writes around it. The body and choice spans match the SHA-256 fingerprints in the body audit. This is static control flow.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Event $38 direct page | +$0B | 1 | Role offset after masking bit 7. The body uses zero, the head two and the trail four. | `04:BE8F` |
| Flame Stag body direct page | +$01 | 1 | Body mode offset. Zero handles entry, two combat and four defeat. | `04:BE9E`, `04:BF01`, `04:C109`, `04:C067` |
| Flame Stag body direct page | +$02 | 1 | Mode-local action offset. In combat, zero chooses an attack and two enters recoil. The five attack offsets are $04..$0C in steps of two. | `04:BF05`, `04:C094`, `04:C0F2`, `04:C10B`, `04:C18A`, `04:C237`, `04:BEA9`, `04:C06B` |
| Flame Stag body direct page | +$03 | 1 | Phase byte local to the selected action. Recoil uses offsets zero, two and four for start, airborne and landed. | `04:C0F4`, `04:C18C`, `04:C19E`, `04:C1BB`, `04:C218`, `04:C239`, `04:C2FB`, `04:C310`, `04:BF7D`, `04:C06D` |
| Flame Stag body direct page | +$05 | 2 | Integer X used for comparing facing against player X. Equal coordinates select the clear direction bit before any reversal. | `04:C1C8`, `04:C322` |
| Flame Stag body direct page | +$08 | 2 | Integer body Y in world pixels. Subtract player Y at $00:09E0 for the height row. | `04:C148` |
| Flame Stag body direct page | +$0E | 1 | Visibility input to the decision. Zero replaces the lower-priority choice with offscreen behavior. | `04:C168` |
| Flame Stag body direct page | +$0F | 1 | Animation flags. Bit 7 of the current pose allows the landed recoil transition before animation advance. | `04:C231` |
| Flame Stag body direct page | +$11 | 1 | Flags including direction bit 6 and the restorable bits 1..3. Word reads from +$10 test direction through V. | `04:BF09`, `04:C08E`, `04:C0E9`, `04:C0EE`, `04:C1C6`, `04:C1D7`, `04:C34D`, `04:CACE` |
| Flame Stag body direct page | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update. Recoil uses plus or minus one pixel and wall jump starts at plus or minus seven. | `04:C1DE`, `04:C228`, `04:C22A`, `04:C331`, `04:C33E`, `04:C344` |
| Flame Stag body direct page | +$1C | 2 | Upward-positive vertical velocity in 1/256 pixel per update. Recoil clamps after movement and resets on floor contact. | `04:C1E3`, `04:C200`, `04:C204`, `04:C212`, `04:C214`, `04:C338` |
| Flame Stag body direct page | +$1E | 1 | Acceleration magnitude in 1/256 pixel per squared update. Recoil and the initial wall jump both set $40. | `04:C1F5`, `04:C355` |
| Flame Stag body direct page | +$20 | 2 | Little-endian descriptor address. The decision restores the standing pair of five-byte records at $06:D044. | `04:C193` |
| Flame Stag body direct page | +$26 | 1 | Body contact damage, restored to two at choice and recoil entry. | `04:BF11`, `04:C141`, `04:C1B7` |
| Flame Stag body direct page | +$27 | 1 | HP byte. Both defeat and low-HP choice mask bit 7. The decision copies values 1..15 to the persistent power byte. | `04:BF13`, `04:C0D2`, `04:C133`, `04:C051`, `04:C05C` |
| Flame Stag body direct page | +$28 | 1 | Weapon damage row sampled before the flash tick. $0E is ordinary and $05 is flashing. | `04:C0B2` |
| Flame Stag body direct page | +$2B | 1 | Terrain result. Bit 2 selects floor first. Either bit 0 or 1 stops horizontal recoil without a floor. | `04:C20C`, `04:C222` |
| Flame Stag body direct page | +$30 | 1 | Receiver disable byte. Cleared on load and set when raw player HP equals zero after the contact call. | `04:BF1D`, `04:C0C4` |
| Flame Stag body direct page | +$35 | 1 | Flash countdown. A nonzero value selects row five before the later decrement, even at one. | `04:BF15`, `04:C0AC`, `04:C0DA`, `04:C23F`, `04:CAC1`, `04:CAD0` |
| Flame Stag body direct page | +$36 | 1 | Copy of +$11 masked to $0E, restored before each action so flashing can temporarily clear those bits. | `04:BF0D`, `04:C08C` |
| Flame Stag body direct page | +$37 | 2 | Copy of initial wall jump horizontal velocity. Reversal negates both velocity copies together. | `04:C333`, `04:C346` |
| Flame Stag body direct page | +$39 | 1 | Recovery countdown. Recoil starts at 64 and the combat tail decrements it on that same update. | `04:BF1F`, `04:C099`, `04:C09D`, `04:C1BF`, `04:C23B` |
| Flame Stag body direct page | +$3A | 1 | Contact latch overwritten after action execution. Zero for a miss or one for a successful player contact check. | `04:C0B4`, `04:C0BC` |
| Flame Stag body direct page | +$3E | 2 | Word tested to reverse a wall jump. Only the low byte is explicitly initialized, incremented and cleared here. The role of +$3F remains open. | `04:BF17`, `04:C1B3`, `04:C33A`, `04:C351` |
| Shared WRAM bank $7F | $CD90 | 1 | Forced-jump countdown tested before decrement. Recoil sets 60 and the landing marker clears the remainder. | `04:BF23`, `04:C09F`, `04:C0A6`, `04:C171`, `04:C1EF`, `04:C247` |
| Shared WRAM bank $7F | $CD91 | 1 | Power latch. Zero on stage $04 initialization or $04 on the other route. Living low HP replaces this value when choosing. Only zero versus nonzero matters to the power row. | `04:BF27`, `04:BF3A`, `04:C13B`, `04:C15D` |
| Shared WRAM bank $7F | $CD92 | 1 | Shared status. Cleared at load and recoil completion, set to one on recoil entry and four on lethal handoff. Its consumers are outside this excerpt. | `04:BF2B`, `04:C10F`, `04:C1AF`, `04:C243` |
| Low WRAM mirror | $0000 | 1 | Absolute scratch byte, independent of actor direct page. The five possible values $00, $10, $20, $30 and $40 are the start offsets of the action rows. | `04:C143`, `04:C158`, `04:C165`, `04:C16E`, `04:C179`, `04:C183` |
| Low WRAM mirror | $1F2F | 1 | Weapon column after accepted damage. $08 and $11 select recoil only if HP is still nonzero. | `04:C0DC` |
| ROM bank $06 | $D07C | 80 | Five 16-byte rows of combat action offsets, selected by the row base plus one low RNG nibble. Row order is normal, height, powered, offscreen and forced. | `04:C187` |
| Flame Stag body direct page | +$34 | 1 | Entrance refill countdown in actor updates. A zero result reloads two before either adding one HP or handing control to combat. | `04:C049`, `04:C04F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FD73` | `8F BE 04` | encoded | `04:BE8F` | `00:FD72` | Long event call into the role dispatcher. |
| `04:BE98` | `9E BE` | `04` | `04:BE9E` | `04:BE94` | Role $00 enters the body dispatcher. |
| `04:BE9A` | `23 C9` | `04` | `04:C923` | `04:BE94` | Role $02 enters the linked head. |
| `04:BE9C` | `0C CA` | `04` | `04:CA0C` | `04:BE94` | Role $04 enters the trail. |
| `04:BEA3` | `A9 BE` | `04` | `04:BEA9` | `04:BEA0` | Mode $00 enters the admission and entrance dispatcher. |
| `04:BEA5` | `8C C0` | `04` | `04:C08C` | `04:BEA0` | Mode $02 enters combat. |
| `04:BEA7` | `50 C2` | `04` | `04:C250` | `04:BEA0` | Mode $04 starts defeat processing. |
| `04:C125` | `33 C1` | `04` | `04:C133` | `04:C096` | Action $00 chooses a new action. |
| `04:C127` | `9E C1` | `04` | `04:C19E` | `04:C096` | Action $02 dispatches recoil. |
| `04:C129` | `FB C2` | `04` | `04:C2FB` | `04:C096` | Action $04 enters the wall jump. |
| `04:C12B` | `54 C4` | `04` | `04:C454` | `04:C096` | Action $06 enters the dash. |
| `04:C12D` | `1B C5` | `04` | `04:C51B` | `04:C096` | Action $08 enters the wall rise. |
| `04:C12F` | `FA C5` | `04` | `04:C5FA` | `04:C096` | Action $0A enters the paired volley. |
| `04:C131` | `D3 C6` | `04` | `04:C6D3` | `04:C096` | Action $0C enters the grab rush. |
| `04:C1A3` | `A9 C1` | `04` | `04:C1A9` | `04:C1A0` | Recoil phase $00 initializes and falls into movement. |
| `04:C1A5` | `F3 C1` | `04` | `04:C1F3` | `04:C1A0` | Recoil phase $02 resumes airborne motion. |
| `04:C1A7` | `31 C2` | `04` | `04:C231` | `04:C1A0` | Recoil phase $04 waits for the landing marker. |
| `04:C300` | `0E C3` | `04` | `04:C30E` | `04:C2FD` | The first wall-jump phase sets velocity and consumes the reversal request. |
| `04:C0F7` | `C1 CA` | `04` | `04:CAC1` | `04:C0F6` | Local flash helper called on all nonlethal combat exits. |
| `04:C188` | `7C D0` | `06` | `06:D07C` | `04:C187` | Absolute indexed table base under DBR $06. Five rows of $10 single-byte combat offsets end at $06:D0CB. |
| `04:C191` | `44 D0` | `06` | `06:D044` | `04:C190` | Immediate descriptor address stored at +$20 for later use under the catalog's bank $06 convention. |
| `04:C17D` | `42 CB 08` | encoded | `08:CB42` | `04:C17C` | Shared RNG call executed even on a forced jump. |
| `04:BEAE` | `B4 BE` | `04` | `04:BEB4` | `04:BEAB` | Mode zero, offset $00 begins admission. |
| `04:BEB0` | `F8 BE` | `04` | `04:BEF8` | `04:BEAB` | Mode zero, offset $02 checks the load gate. |
| `04:BEB2` | `7D BF` | `04` | `04:BF7D` | `04:BEAB` | Mode zero, offset $04 selects the entrance dispatcher. |
| `04:BF91` | `49 C0` | `04` | `04:C049` | `04:BF7F` | Entrance phase $0A is the final word of the six-entry entrance table. It handles HP refill and combat handoff. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:FD72

Enter the bank $04 event from the event $38 stub.

```asm
; Source    M   X   Instruction       Interpretation
00:FD72   8   8   JSL $04BE8F       ; The long call crosses the program bank. The stub itself returns to its local caller.
00:FD76   8   8   RTS
```

### 04:BE8F

Route the event by variant using a bank $04 word table.

```asm
; Source    M   X   Instruction       Interpretation
04:BE8F   8   8   LDA $0B           ; Use the event's direct page. The byte immediate at $04:BE91 and aligned TAX support M8.
04:BE91   8   8   AND #$7F          ; Strip bit 7 without scaling the role. Valid offsets 0, 2 and 4 already address words.
04:BE93   8   8   TAX
04:BE94   8   8   JSR ($BE98,X)     ; Indexed JSR keeps the return to the RTL at $04:BE97. No bounds check is visible.
04:BE97   8   8   RTL
```

### 04:BE9E

Dispatch the body mode.

```asm
; Source    M   X   Instruction       Interpretation
04:BE9E   8   8   LDX $01           ; X8 selects +$01 alone. Adjacent +$02 holds an independent action offset, which must never be the upper byte of this index.
04:BEA0   8   8   JMP ($BEA3,X)     ; Tail jump by byte offset to admission, combat or defeat.
```

### 04:BEA9

Route mode-zero activity through the same +$02 byte used later by combat.

```asm
; Source    M   X   Instruction       Interpretation
04:BEA9   8   8   LDX $02           ; Read the admission, load or entrance offset independently of +$03.
04:BEAB   8   8   JMP ($BEAE,X)     ; Use the three bank $04 words at $04:BEAE. The load branch loops until the resource gate clears.
```

### 04:BEF7

Busy-load return target.

```asm
; Source    M   X   Instruction       Interpretation
04:BEF7   8   8   RTS               ; The branch at $04:BEFB returns here without initializing the actor.
```

### 04:BEF8

Initialize action state and the shared power latch after loading.

```asm
; Source    M   X   Instruction       Interpretation
04:BEF8   8   8   LDA $0040
04:BEFB   8   8   BNE $04:BEF7      ; A busy load branches back to the earlier return.
04:BEFD   8   8   JSL $00DA22
04:BF01   8   8   STZ $01           ; Body mode zero remains active while +$02 changes to the entrance offset.
04:BF03   8   8   LDA #$04
04:BF05   8   8   STA $02           ; Within mode zero, offset 4 selects entrance rather than the combat wall jump.
04:BF07   8   8   STZ $03
04:BF09   8   8   LDA $11
04:BF0B   8   8   AND #$0E
04:BF0D   8   8   STA $36           ; Preserve only bits 1 through 3 of +$11 for restoration before combat.
04:BF0F   8   8   LDA #$02
04:BF11   8   8   STA $26           ; Start with two contact damage points.
04:BF13   8   8   STZ $27           ; Begin with empty HP for the introductory refill.
04:BF15   8   8   STZ $35
04:BF17   8   8   STZ $3E           ; Only the low byte of the later word test is cleared here.
04:BF19   8   8   LDA #$06
04:BF1B   8   8   STA $12
04:BF1D   8   8   STZ $30           ; Enable the receiver by clearing its disable byte.
04:BF1F   8   8   STZ $39
04:BF21   8   8   LDA #$00
04:BF23   8   8   STA $7FCD90       ; Clear all four shared bytes with successive stores of the same zero accumulator.
04:BF27   8   8   STA $7FCD91
04:BF2B   8   8   STA $7FCD92
04:BF2F   8   8   STA $7FCD93
04:BF33   8   8   LDA #$04
04:BF35   8   8   CMP $1FAD
04:BF38   8   8   BEQ $04:BF3E      ; Stage $04 leaves the power latch clear.
04:BF3A   8   8   STA $7FCD91       ; Outside stage $04, CMP preserved A = $04. This nonzero value persists into combat even at full HP.
```

### 04:BF7D

Execute one entrance phase and return through the shared closing helper.

```asm
; Source    M   X   Instruction       Interpretation
04:BF7D   8   8   LDX $03           ; Read the phase as an even byte offset. The sixth word selects the HP refill.
04:BF7F   8   8   JSR ($BF87,X)     ; The entrance phase returns here even after changing the body mode to combat.
04:BF82   8   8   JSL $00D859       ; The closing helper runs after every returning phase, including HP increment updates.
04:BF86   8   8   RTS
```

### 04:C049

Count down to the next HP change or to the combat handoff.

```asm
; Source    M   X   Instruction       Interpretation
04:C049   8   8   DEC $34
04:C04B   8   8   BNE $04:C087      ; A nonzero remainder advances the current pose and returns.
04:C04D   8   8   LDA #$02
04:C04F   8   8   STA $34           ; Reload two ticks before testing HP. Reaching 32 on an increment still leaves one more full two-update interval.
04:C051   8   8   LDA $27
04:C053   8   8   AND #$7F
04:C055   8   8   CMP #$20
04:C057   8   8   BEQ $04:C065      ; Only an already full gauge changes mode on this tick.
04:C059   8   8   INC A
04:C05A   8   8   ORA #$80
04:C05C   8   8   STA $27           ; Increment the masked value, set bit 7 and store the result.
04:C05E   8   8   LDA #$15
04:C060   8   8   JSL $00851E       ; The increment request is followed by a return without advancing the animation.
04:C064   8   8   RTS
```

### 04:C065

Enter combat with a deterministic first action.

```asm
; Source    M   X   Instruction       Interpretation
04:C065   8   8   LDA #$02
04:C067   8   8   STA $01           ; Select combat mode two only after observing full HP.
04:C069   8   8   LDA #$04
04:C06B   8   8   STA $02           ; Start with wall jump offset four, without calling the ordinary random chooser.
04:C06D   8   8   STZ $03           ; Clear the nested phase to select wall-jump startup on the next body update.
04:C06F   8   8   STZ $3D
04:C071   8   8   JSL $08DD02       ; Call the control handoff helper before selecting idle.
04:C075   8   8   LDA #$00
04:C077   8   8   JSL $08C690       ; Select idle, then reach the common advance at $04:C087.
04:C07B   8   8   LDA $001F39
04:C07F   8   8   BEQ $04:C087      ; The $1F39 gate controls the optional request, never the animation advance.
04:C081   8   8   LDA #$1A
04:C083   8   8   JSL $008457
04:C087   8   8   JSL $08C673       ; Advance once both while waiting for a tick and on the actual handoff.
04:C08B   8   8   RTS
```

### 04:C08C

Run one combat action before any per-update counter decrement.

```asm
; Source    M   X   Instruction       Interpretation
04:C08C   8   8   LDA $36
04:C08E   8   8   TSB $11           ; Restore the saved flag bits at the start of each combat update.
04:C090   8   8   JSL $08E2E5       ; Call the common helper before reading the action index.
04:C094   8   8   LDX $02           ; The low byte at +$02 selects a word independently of +$03. This requires X8 on return from the helper.
04:C096   8   8   JSR ($C125,X)     ; Dispatch in bank $04 with offsets $00 to $0C in steps of two. The selected handler returns to the common combat tail.
```

### 04:C099

Apply recovery, collision and surviving-hit rules in order.

```asm
; Source    M   X   Instruction       Interpretation
04:C099   8   8   LDA $39
04:C09B   8   8   BEQ $04:C09F      ; Skip a zero recovery counter to avoid wrapping.
04:C09D   8   8   DEC $39
04:C09F   8   8   LDA $7FCD90
04:C0A3   8   8   BEQ $04:C0AA      ; The action has already tested the previous forced-jump value. A count of one still forces the current decision.
04:C0A5   8   8   DEC A
04:C0A6   8   8   STA $7FCD90       ; Write back the nonzero count minus one. Zero inputs bypass the write.
04:C0AA   8   8   LDA #$0E
04:C0AC   8   8   LDX $35
04:C0AE   8   8   BEQ $04:C0B2      ; Keep receiver $0E when flash is zero. Otherwise select $05 before the flash decrement.
04:C0B0   8   8   LDA #$05
04:C0B2   8   8   STA $28           ; Publish the selected damage row before either collision call.
04:C0B4   8   8   STZ $3A           ; Clear the previous contact result only after the current action had a chance to read it.
04:C0B6   8   8   JSL $08D752       ; Player contact precedes weapon arbitration.
04:C0BA   8   8   BEQ $04:C0BE
04:C0BC   8   8   INC $3A           ; A nonzero contact result latches one for the next action.
04:C0BE   8   8   LDA $09FF         ; Read raw player HP including bit 7. Only a zero byte disables the receiver here.
04:C0C1   8   8   BNE $04:C0C6
04:C0C3   8   8   INC A
04:C0C4   8   8   STA $30           ; The zero case increments A to one and stores the disable flag.
04:C0C6   8   8   JSL $08D79A       ; Scan for weapon damage even after a player contact check.
04:C0CA   8   8   BEQ $04:C0F6      ; No accepted damage skips the hit handling and joins flash processing.
04:C0CC   8   8   LDA #$21
04:C0CE   8   8   JSL $00851E       ; Issue the boss hit request before testing for defeat.
04:C0D2   8   8   LDA $27
04:C0D4   8   8   AND #$7F          ; Ignore HP bit 7 for the lethal test.
04:C0D6   8   8   BEQ $04:C0FE      ; Zero remaining HP takes precedence over the weapon column.
04:C0D8   8   8   LDA #$3C
04:C0DA   8   8   STA $35           ; Start a 60-count flash. This path will decrement it on the same update.
04:C0DC   8   8   LDA $1F2F
04:C0DF   8   8   CMP #$08
04:C0E1   8   8   BEQ $04:C0E7      ; Column $08 enters recoil setup.
04:C0E3   8   8   CMP #$11
04:C0E5   8   8   BNE $04:C0F6      ; Only $11 joins $08. Other surviving hits leave the selected action intact.
04:C0E7   8   8   LDA #$40
04:C0E9   8   8   TRB $11           ; Clear the direction bit before applying the incoming hit flags.
04:C0EB   8   8   LDA $1F2D
04:C0EE   8   8   TSB $11           ; Merge the hit direction from $1F2D into the body flags.
04:C0F0   8   8   LDA #$02
04:C0F2   8   8   STA $02           ; Schedule recoil at offset two. The action call has already returned for this update.
04:C0F4   8   8   STZ $03           ; Clear the nested phase so recoil begins at entry zero.
04:C0F6   8   8   JSR $CAC1         ; Rejoin the ordinary flash helper after a missed or nonlethal attack.
04:C0F9   8   8   JSL $00D859       ; Call the shared closing helper before returning to the role dispatcher.
04:C0FD   8   8   RTS
```

### 04:C0FE

Handle a lethal hit without returning through the flash helper.

```asm
; Source    M   X   Instruction       Interpretation
04:C0FE   8   8   LDA #$40
04:C100   8   8   TRB $11
04:C102   8   8   LDA $1F2D
04:C105   8   8   TSB $11           ; Apply the hit-facing flags on the lethal path as well.
04:C107   8   8   LDA #$04
04:C109   8   8   STA $01           ; Body mode $04 redirects the next update to defeat.
04:C10B   8   8   STZ $02           ; Reset the action and its phase before the mode change takes effect.
04:C10D   8   8   STZ $03
04:C10F   8   8   STA $7FCD92       ; The direct-page zero stores preserve A. The shared status receives $04, distinct from recoil's $01.
04:C113   8   8   LDA #$01
04:C115   8   8   STA $1F1D         ; Lock player control before invoking the release path.
04:C118   8   8   JSL $08DC3C       ; Invoke the release helper shared with recoil entry.
04:C11C   8   8   JSL $08DCDD
04:C120   8   8   JSL $00D859       ; The lethal exit also calls the common closing helper and bypasses $04:CAC1.
04:C124   8   8   RTS
```

### 04:C133

Choose normal or high-player behavior and update the persistent power latch.

```asm
; Source    M   X   Instruction       Interpretation
04:C133   8   8   LDA $27
04:C135   8   8   AND #$7F          ; Mask HP to seven bits before testing the threshold.
04:C137   8   8   CMP #$10
04:C139   8   8   BPL $04:C13F      ; With masked HP in 0..127 the sign test skips the write at HP 16 or greater. An existing power latch survives.
04:C13B   8   8   STA $7FCD91       ; Store the remaining HP value itself. A living boss below 16 therefore sets a nonzero latch.
04:C13F   8   8   LDA #$02
04:C141   8   8   STA $26           ; Reset contact damage to two for the new choice.
04:C143   8   8   STZ $0000         ; Default the absolute scratch byte to normal row offset zero.
04:C146   8   8   REP #$20          ; Widen only A to read integer Y coordinates. The index remains eight bits.
04:C148  16   8   LDA $08
04:C14A  16   8   SEC
04:C14B  16   8   SBC $0009E0       ; Subtract player Y from boss Y with carry set.
04:C14F  16   8   CMP #$0038        ; Compare the difference with 56 pixels. The following SEP restores M8 without changing N.
04:C152  16   8   SEP #$20
04:C154   8   8   BMI $04:C15D      ; A negative comparison result falls back to the power test. Equality selects the height row.
04:C156   8   8   LDA #$10
04:C158   8   8   STA $0000         ; Select row $10 for a high player. Its 16 draws give five wall jumps, seven wall rises and four volleys.
04:C15B   8   8   BRA $04:C168      ; Skip the power alternative, but still apply the visibility and force overrides.
```

### 04:C15D

Use the powered row only below the height threshold.

```asm
; Source    M   X   Instruction       Interpretation
04:C15D   8   8   LDA $7FCD91
04:C161   8   8   BEQ $04:C168      ; A clear latch retains row zero with four wall jumps, eight dashes and four volleys.
04:C163   8   8   LDA #$20
04:C165   8   8   STA $0000         ; Row $20 has two wall jumps, three dashes, three volleys and eight grabs.
```

### 04:C168

Apply visibility then forced-jump priority.

```asm
; Source    M   X   Instruction       Interpretation
04:C168   8   8   LDA $0E
04:C16A   8   8   BNE $04:C171      ; A nonzero visibility byte retains the row. Zero selects offscreen behavior.
04:C16C   8   8   LDA #$30
04:C16E   8   8   STA $0000         ; Row $30 splits the 16 draws evenly between wall jump and wall rise.
04:C171   8   8   LDA $7FCD90
04:C175   8   8   BEQ $04:C17C      ; A zero counter leaves the previous row intact.
04:C177   8   8   LDA #$40
04:C179   8   8   STA $0000         ; Row $40 contains only wall jump, overriding even the offscreen choice.
```

### 04:C17C

Consume the random byte and commit a fresh action, collider and pose.

```asm
; Source    M   X   Instruction       Interpretation
04:C17C   8   8   JSL $08CB42       ; All five rows execute the shared RNG call, including the deterministic forced row.
04:C180   8   8   AND #$0F          ; Take the low nibble. Together with the chosen row this limits X to $00..$4F.
04:C182   8   8   CLC
04:C183   8   8   ADC $0000         ; Add the absolute scratch byte after explicitly clearing carry.
04:C186   8   8   TAX
04:C187   8   8   LDA $D07C,X       ; Read one action offset from $06:D07C..D0CB under the catalog's data-bank assumption. Values are byte offsets into $04:C125.
04:C18A   8   8   STA $02           ; Commit the selected action before post-action collision. A same-update hit can still replace it.
04:C18C   8   8   STZ $03           ; Restart the chosen action at its first phase.
04:C18E   8   8   REP #$20          ; Widen A to load the two-byte standing descriptor address.
04:C190  16   8   LDA #$D044
04:C193  16   8   STA $20           ; Install the standing contact and terrain descriptor pair. SEP restores byte accumulation.
04:C195  16   8   SEP #$20
04:C197   8   8   LDA #$00
04:C199   8   8   JSL $08C690       ; Select idle zero without advancing its age in this handler.
04:C19D   8   8   RTS
```

### 04:C19E

Route the recoil phase using the byte at +$03.

```asm
; Source    M   X   Instruction       Interpretation
04:C19E   8   8   LDX $03
04:C1A0   8   8   JMP ($C1A3,X)     ; The three words at $04:C1A3 select start, air or landed. Start also falls through into air.
```

### 04:C1A9

Begin recoil, latch jump reversal and prepare knockback.

```asm
; Source    M   X   Instruction       Interpretation
04:C1A9   8   8   JSL $08DC3C       ; Release a captured player before setting recoil flags.
04:C1AD   8   8   LDA #$01
04:C1AF   8   8   STA $7FCD92       ; Set the shared recoil status to one.
04:C1B3   8   8   INC $3E           ; Increment the low byte of the next wall jump's reversal test.
04:C1B5   8   8   LDA #$02
04:C1B7   8   8   STA $26
04:C1B9   8   8   LDA #$02
04:C1BB   8   8   STA $03           ; Advance to the airborne phase at offset two.
04:C1BD   8   8   LDA #$40
04:C1BF   8   8   STA $39           ; Set recovery to 64 before the common post-action decrement.
04:C1C1   8   8   REP #$20          ; Switch A to word mode for position, mask and velocity operations.
04:C1C3  16   8   LDA #$0040
04:C1C6  16   8   TRB $11
04:C1C8  16   8   LDA $05
04:C1CA  16   8   CMP $09DD
04:C1CD  16   8   BPL $04:C1D4      ; At equal X the direction bit stays clear. A body to the left sets bit 6.
04:C1CF  16   8   LDA #$0040
04:C1D2  16   8   TSB $11
04:C1D4  16   8   LDA #$0100
04:C1D7  16   8   BIT $10           ; Word BIT at +$10 maps bit 6 of +$11 to V. This is the direction just selected.
04:C1D9  16   8   BVC $04:C1DE      ; Keep positive one pixel per update if V is clear. Otherwise use negative one.
04:C1DB  16   8   LDA #$FF00
04:C1DE  16   8   STA $1A
04:C1E0  16   8   LDA #$0221
04:C1E3  16   8   STA $1C           ; Seed upward speed at $0221 in units of 1/256 pixel per update.
04:C1E5  16   8   SEP #$20
04:C1E7   8   8   LDA #$14
04:C1E9   8   8   JSL $08C690       ; Select hurt after restoring byte accumulation.
04:C1ED   8   8   LDA #$3C
04:C1EF   8   8   STA $7FCD90       ; Set the forced count to 60. Fall through to motion now, then the combat tail reduces the counters to 63 and 59.
```

### 04:C1F3

Apply recoil motion and prioritize a floor contact.

```asm
; Source    M   X   Instruction       Interpretation
04:C1F3   8   8   LDA #$40
04:C1F5   8   8   STA $1E           ; Set vertical acceleration to 64/256 before calling the movement helper.
04:C1F7   8   8   JSL $00D98D       ; Apply gravity and displacement, including the initial recoil update.
04:C1FB   8   8   REP #$20
04:C1FD  16   8   LDA #$F800
04:C200  16   8   CMP $1C
04:C202  16   8   BMI $04:C206      ; Compare the signed fall velocity in the expected motion range. Faster falls are limited to -8 pixels per update before terrain correction.
04:C204  16   8   STA $1C
04:C206  16   8   SEP #$20
04:C208   8   8   JSL $08CD5E       ; Probe terrain after the speed cap.
04:C20C   8   8   LDA $2B
04:C20E   8   8   AND #$04
04:C210   8   8   BEQ $04:C222      ; Only a missing floor contact reaches the wall branch.
04:C212   8   8   STZ $1C           ; Clear both bytes of vertical velocity on landing.
04:C214   8   8   STZ $1D
04:C216   8   8   LDA #$04
04:C218   8   8   STA $03           ; Store landed phase $04.
04:C21A   8   8   LDA #$00
04:C21C   8   8   JSL $08C690       ; Restart idle and advance it once on the landing update.
04:C220   8   8   BRA $04:C22C      ; Floor wins at a corner. Skip the horizontal wall stop.
```

### 04:C222

Stop lateral recoil on a wall and advance the pose.

```asm
; Source    M   X   Instruction       Interpretation
04:C222   8   8   LDA $2B
04:C224   8   8   AND #$03
04:C226   8   8   BEQ $04:C22C      ; With neither wall bit set, retain horizontal speed.
04:C228   8   8   STZ $1A           ; Zero both horizontal speed bytes for a wall-only hit.
04:C22A   8   8   STZ $1B
04:C22C   8   8   JSL $08C673       ; Landing and airborne paths join for a single animation advance.
04:C230   8   8   RTS
```

### 04:C231

Exit landed recoil on the previously visible terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
04:C231   8   8   LDA $0F
04:C233   8   8   BPL $04:C24B      ; While bit 7 is clear, advance the current pose and stay landed.
04:C235   8   8   LDA #$0A
04:C237   8   8   STA $02           ; Schedule volley directly, bypassing the ordinary random choice.
04:C239   8   8   STZ $03
04:C23B   8   8   STZ $39           ; Clear recovery on marker acceptance.
04:C23D   8   8   LDA #$3C
04:C23F   8   8   STA $35           ; Restart flash at 60 before this update's receiver selection.
04:C241   8   8   LDA #$00
04:C243   8   8   STA $7FCD92       ; Clear the shared recoil status.
04:C247   8   8   STA $7FCD90       ; Cancel any remaining forced-jump count while leaving the reversal byte intact.
04:C24B   8   8   JSL $08C673       ; Advance the current pose in both cases. The volley handler runs on the next action call unless replaced by a hit.
04:C24F   8   8   RTS
```

### 04:C2FB

Dispatch the wall-jump phase.

```asm
; Source    M   X   Instruction       Interpretation
04:C2FB   8   8   LDX $03
04:C2FD   8   8   JMP ($C300,X)     ; Offset zero enters the wall-jump startup that consumes the reversal request.
```

### 04:C30E

Consume the deferred reversal when a wall jump actually starts.

```asm
; Source    M   X   Instruction       Interpretation
04:C30E   8   8   LDA #$02
04:C310   8   8   STA $03           ; Advance to phase two before setting the jump pose.
04:C312   8   8   LDA #$0B
04:C314   8   8   JSL $08C690
04:C318   8   8   REP #$30          ; REP widens both A and X for word velocities and a word test of the reversal request.
04:C31A  16  16   LDX #$F900        ; Prepare a leftward speed of seven pixels per update.
04:C31D  16  16   LDA #$0040
04:C320  16  16   TRB $11
04:C322  16  16   LDA $05
04:C324  16  16   CMP $09DD
04:C327  16  16   BPL $04:C331      ; Equal X retains the leftward default. A boss left of the player instead faces right.
04:C329  16  16   LDX #$0700
04:C32C  16  16   LDA #$0040
04:C32F  16  16   TSB $11
04:C331  16  16   STX $1A           ; Store the signed horizontal velocity and its copy at +$37.
04:C333  16  16   STX $37
04:C335  16  16   LDA #$0500
04:C338  16  16   STA $1C           ; Initialize upward velocity to five pixels per update.
04:C33A  16  16   LDA $3E           ; M16 reads both +$3E and +$3F, although setup and reset use byte stores.
04:C33C  16  16   BEQ $04:C34F      ; A zero word skips the reversal.
04:C33E  16  16   LDA $1A
04:C340  16  16   EOR #$FFFF
04:C343  16  16   INC A
04:C344  16  16   STA $1A           ; The complement plus increment negates the horizontal speed. Update both copies.
04:C346  16  16   STA $37
04:C348  16  16   LDA $11
04:C34A  16  16   EOR #$0040        ; Flip only bit 6 in the body flags to match the reversed speed.
04:C34D  16  16   STA $11
04:C34F  16  16   SEP #$30          ; Restore M8 and X8 before the clear.
04:C351   8   8   STZ $3E           ; Consume only the low byte of the request. The high byte remains untouched here.
04:C353   8   8   LDA #$40
04:C355   8   8   STA $1E           ; Set gravity to 64/256 before the subsequent marker test.
```

### 04:CAC1

Process flash after weapon handling on nonlethal paths.

```asm
; Source    M   X   Instruction       Interpretation
04:CAC1   8   8   LDA $35
04:CAC3   8   8   BEQ $04:CAD4      ; Zero flash returns without modifying flags.
04:CAC5   8   8   LDA $09CC
04:CAC8   8   8   LSR A
04:CAC9   8   8   LSR A
04:CACA   8   8   BCC $04:CAD0      ; Two right shifts put bit 1 of $09CC in carry. Clear flags only when that bit was set.
04:CACC   8   8   LDA #$0E
04:CACE   8   8   TRB $11           ; Clear bits 1..3 of +$11. Combat restores the saved bits at the next entry.
04:CAD0   8   8   DEC $35           ; Decrement once even on the update that set flash to 60.
04:CAD2   8   8   BNE $04:CAD4      ; Both branch outcomes reach the immediately following return.
04:CAD4   8   8   RTS
```

## Sources

- `docs/bosses/review/X2-FlameStag.md`
- `docs/bosses/review/flame-stag/Contact.md`
- `docs/bosses/review/flame-stag/Timing.md`
- `MegaEDXCore/Research/mmx2-flame-stag.json`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Tests/X2FlameStagControlTests.cs`

## Open questions

- The program-bank dispatch words are explicit. The data operands $D07C and $D044 use bank $06 per the revision catalog and matching tables. This excerpt does not establish the scheduler's data-bank setup or capture its live register values.
- The reversal branch reads +$3E and +$3F together, but the visible reset, increment and consumption writes touch only +$3E. Check +$3F across slot reuse before treating the tested word as a Boolean. A low-byte increment also wraps at $FF.
- The sign tests describe arena-sized coordinate differences. No general signed comparison with overflow correction is present. No emulator timing, weapon-slot arbitration, full fight or whole-scene parity is inferred.
- Only the entry to the wall jump is included after recoil. The other attack interiors, later defeat processing, head and trail updates and shared collision helpers are outside this review.
