# X3 — Toxic Seahorse body dispatch and transitions

Static review of X3 USA event $57, from its mode dispatch through both shot setup paths. The direct page is the body. The enclosing code uses 8-bit A and indexes, evidenced by one-byte immediates, the separate +$01, +$02, +$03 dispatch bytes and SEP #$30 on returns from wide helpers. Program-bank indexed dispatch consumes even byte offsets without range checks. In combat the selected action returns before the weapon pass and before the animation step. Wall-only contact rechecks descent on that same action. Landing and recovery have different HP and random draw rules. Both attacks converge at $13:E8E5. The defeat selector reuses the jump counter, with one cleanup branch also reachable from an already cleared room. All 1,492 bytes of $13:E493 through $13:EA66 match the documented SHA-256. There are 615 instructions and 42 dispatch words in nine tables.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Toxic Seahorse direct page | +$01 | 1 | Mode as an even byte offset. $00 enters, $02 fights and $04 selects defeat. Three additional entries handle shared transitions. | `13:E493`, `13:E4B2`, `13:E623`, `13:E69B`, `13:E6AD` |
| Toxic Seahorse direct page | +$02 | 1 | Entrance selector in mode zero. In combat, even offsets $00 through $0A select jump, liquid, single, recovery, pair and stagger. | `13:E4C6`, `13:E4FE`, `13:E58C`, `13:E649`, `13:E67B`, `13:E774`, `13:E8EF`, `13:E90F`, `13:E923`, `13:E98C` |
| Toxic Seahorse direct page | +$03 | 1 | Action-specific substep, generally an even table offset. Stagger checks zero versus nonzero directly. | `13:E595`, `13:E6D4`, `13:E789`, `13:E8A0`, `13:E928`, `13:E95A`, `13:E970` |
| Toxic Seahorse direct page | +$04 | 3 | X in units of 1/256 pixel. Fraction at +$04 precedes the integer word at +$05. Liquid placement writes only +$05. | `13:E559`, `13:E6F0`, `13:E824`, `13:EA14`, `13:EA52` |
| Toxic Seahorse direct page | +$07 | 3 | Y in units of 1/256 pixel. Entry writes the integer word at +$08. Changing +$09 by one shifts Y by 256 pixels without rewriting the fraction. | `13:E562`, `13:E5C7`, `13:E80F`, `13:E830`, `13:EA19`, `13:EA57` |
| Toxic Seahorse direct page | +$0F | 1 | Script flags at the start of the action. Bit 7 gates script transitions. Bit 6 triggers the paired allocation. | `13:E5F8`, `13:E707`, `13:E752`, `13:E7F1`, `13:E807`, `13:E839`, `13:E84F`, `13:E8D2`, `13:E942` |
| Toxic Seahorse direct page | +$11 | 1 | Attributes. Facing uses bit 6. The liquid scripts add and then subtract two. Defeat preserves the top two bits. | `13:E549`, `13:E68B`, `13:E6A5`, `13:E7FE`, `13:E846`, `13:E9B3`, `13:EA2B`, `13:EA42` |
| Toxic Seahorse direct page | +$16 | 1 | Body assembly index copied with an increment for the child. | `13:EA3A` |
| Toxic Seahorse direct page | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update. Wall-only collision clears both bytes before the descent check. | `13:E569`, `13:E6F4`, `13:E726`, `13:E728`, `13:E966`, `13:E968` |
| Toxic Seahorse direct page | +$1C | 2 | Signed upward velocity in 1/256 pixel per update. Its high byte provides the descent sign test. | `13:E567`, `13:E6EA`, `13:E73F`, `13:E96A`, `13:E96C` |
| Toxic Seahorse direct page | +$1E | 1 | Upward speed decrement, $40 units per jump update. | `13:E6FA` |
| Toxic Seahorse direct page | +$20 | 2 | Contact descriptor address $ECE0. With data bank $06 it precedes two five-byte records followed by the liquid X lookup at $ECEA. | `13:E573` |
| Toxic Seahorse direct page | +$26 | 1 | Contact damage is 2 normally and 4 while the liquid rules are active. | `13:E541`, `13:E7BE`, `13:E89A` |
| Toxic Seahorse direct page | +$27 | 1 | Health with a high flag set during fill. The count uses low seven bits for the introduction. Landing compares the raw byte, whereas recovery masks it to five bits. | `13:E537`, `13:E60D`, `13:E618`, `13:E656`, `13:E768`, `13:E8FE` |
| Toxic Seahorse direct page | +$28 | 1 | Current receiver. The initializer supplies row $15. Accepted hits use $01 and liquid uses $0D. | `13:E532`, `13:E695`, `13:E7B7`, `13:E893` |
| Toxic Seahorse direct page | +$2B | 1 | Terrain flags. Mask $04 indicates floor. Mask $03 combines the two sides, checked only after excluding the floor. | `13:E5D1`, `13:E71C`, `13:E71E`, `13:E722` |
| Toxic Seahorse direct page | +$2F | 1 | Flight indicator. Ordinary progression uses 0 on the ground, 1 on takeoff and 2 after selecting descent. Stagger tests nonzero and waits for external grounding. | `13:E70D`, `13:E730`, `13:E743`, `13:E749`, `13:E962`, `13:E973` |
| Toxic Seahorse direct page | +$37 | 1 | Flash timer passed to the pre-action helper. Accepted hits and stagger expiry both write 60. | `13:E53D`, `13:E687`, `13:E986` |
| Toxic Seahorse direct page | +$38 | 1 | Base attribute mask merged into body attributes on defeat and into child attributes on allocation. | `13:E54B`, `13:E6A3`, `13:EA2D` |
| Toxic Seahorse direct page | +$39 | 1 | Action-local timer in body dispatches. The entrance landing checks before decrement. Most combat waits decrement before the zero check. | `13:E5DD`, `13:E5E6`, `13:E605`, `13:E677`, `13:E77A`, `13:E7B3`, `13:E813`, `13:E8EB`, `13:E8FA`, `13:E953`, `13:E960`, `13:E980` |
| Toxic Seahorse direct page | +$3A | 1 | Remaining jumps in combat, later reused as the even offset into the defeat table. Defeat setup clears it before dispatch. | `13:E6A1`, `13:E75C`, `13:E786`, `13:E921`, `13:E98A`, `13:E991` |
| Shared low memory | $1F54 | 3 | Global mode, action and substep mirrors. All three are written after the combat hit check. | `13:E4F3`, `13:E4F6`, `13:E4F9`, `13:E58E`, `13:E6AF`, `13:E6B4`, `13:E6B9` |
| Shared low memory | $1F57 | 1 | Receiver saved for restoration when flash ends. The liquid transition updates the backup together with the active row. | `13:E534`, `13:E7B9`, `13:E895` |
| Shared low memory | $1FBC | 1 | Ordinary stage clear byte. Admission reads bit 6 and the ordinary completion path writes all bits. | `13:E4D7`, `13:E9C7` |
| Shared low memory | $1F1F | 2 | Body direct-page address copied during initialization. | `13:E576` |
| Shared low memory | $09DD | 2 | Player integer X, used in the signed launch difference before scaling. | `13:E6EC` |
| Shared low memory | $0480 | 32 | Sixteen body palette words saved on entry. Defeat restores them in descending byte order. | `13:E57B`, `13:E9A2` |
| Shared low memory | $04A0 | 32 | Sixteen fixed palette words read to prepare the liquid target. | `13:E7A2` |
| WRAM bank $7F | $CAC0 | 32 | Palette transition target updated by two distinct 16-word copy loops. | `13:E7A5`, `13:E85B` |
| WRAM bank $7F | $CDC0 | 32 | Saved row used for normal restoration and direct defeat cleanup. | `13:E57E`, `13:E857`, `13:E99E` |
| Data bank $06 under the documented caller convention | $ECEA | 8 | Eight one-byte return coordinates indexed with random low three bits. Two indices name the same leftmost column. | `13:E81E`, `13:E820`, `13:E821` |
| Allocated projectile slot indexed by X | +$00 | 1 | Activation byte incremented after a slot is obtained. | `13:EA23` |
| Allocated projectile slot indexed by X | +$05 | 2 | Integer X first computed with a facing offset of 32 pixels, then replaced by body X for a single. | `13:EA54`, `13:EA16` |
| Allocated projectile slot indexed by X | +$08 | 2 | Integer Y placed 38 pixels above the body for a pair. A single overwrites this with body Y. | `13:EA5D`, `13:EA1B` |
| Allocated projectile slot indexed by X | +$0A | 1 | Projectile event ID $23. | `13:EA28` |
| Allocated projectile slot indexed by X | +$0B | 1 | Subtype 4 for both members of the pair, zero for a single. | `13:E9E9`, `13:E9FA`, `13:EA0F` |
| Allocated projectile slot indexed by X | +$36 | 1 | Member index 0 or 1 for the pair. The single path does not initialize this byte here. | `13:E9EC`, `13:E9FF` |
| Allocated projectile slot indexed by X | +$38 | 2 | Parent direct-page address, stored independently of the parent's one-byte attribute mask at its own +$38. | `13:EA61` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:E498` | `C6 E4` | `13` | `13:E4C6` | `13:E495` | Entrance for +$01 = $00. Word 1 of 6 in the program bank. |
| `13:E49A` | `41 E6` | `13` | `13:E641` | `13:E495` | Combat for +$01 = $02. Word 2 of 6 in the program bank. |
| `13:E49C` | `91 E9` | `13` | `13:E991` | `13:E495` | Defeat for +$01 = $04. Word 3 of 6 in the program bank. |
| `13:E49E` | `A4 E4` | `13` | `13:E4A4` | `13:E495` | Timed shared transition for +$01 = $06. Word 4 of 6 in the program bank. |
| `13:E4A0` | `B0 E4` | `13` | `13:E4B0` | `13:E495` | Immediate combat reset for +$01 = $08. Word 5 of 6 in the program bank. |
| `13:E4A2` | `B6 E4` | `13` | `13:E4B6` | `13:E495` | Shared mode check for +$01 = $0A. Word 6 of 6 in the program bank. |
| `13:E4CB` | `D1 E4` | `13` | `13:E4D1` | `13:E4C8` | Room admission for +$02 = $00. Word 1 of 3 in the program bank. |
| `13:E4CD` | `22 E5` | `13` | `13:E522` | `13:E4C8` | Initialization for +$02 = $02. Word 2 of 3 in the program bank. |
| `13:E4CF` | `95 E5` | `13` | `13:E595` | `13:E4C8` | Entrance update for +$02 = $04. Word 3 of 3 in the program bank. |
| `13:E5A6` | `B0 E5` | `13` | `13:E5B0` | `13:E597` | Set initial script for +$03 = $00. Word 1 of 5 in the program bank. |
| `13:E5A8` | `BB E5` | `13` | `13:E5BB` | `13:E597` | Descent for +$03 = $02. Word 2 of 5 in the program bank. |
| `13:E5AA` | `E6 E5` | `13` | `13:E5E6` | `13:E597` | Landing delay for +$03 = $04. Word 3 of 5 in the program bank. |
| `13:E5AC` | `F8 E5` | `13` | `13:E5F8` | `13:E597` | Script wait for +$03 = $06. Word 4 of 5 in the program bank. |
| `13:E5AE` | `05 E6` | `13` | `13:E605` | `13:E597` | Health fill for +$03 = $08. Word 5 of 5 in the program bank. |
| `13:E6C8` | `D4 E6` | `13` | `13:E6D4` | `13:E64B` | Jump for +$02 = $00. Word 1 of 6 in the program bank. |
| `13:E6CA` | `89 E7` | `13` | `13:E789` | `13:E64B` | Liquid for +$02 = $02. Word 2 of 6 in the program bank. |
| `13:E6CC` | `A0 E8` | `13` | `13:E8A0` | `13:E64B` | Single shot for +$02 = $04. Word 3 of 6 in the program bank. |
| `13:E6CE` | `FA E8` | `13` | `13:E8FA` | `13:E64B` | Recovery for +$02 = $06. Word 4 of 6 in the program bank. |
| `13:E6D0` | `28 E9` | `13` | `13:E928` | `13:E64B` | Paired shots for +$02 = $08. Word 5 of 6 in the program bank. |
| `13:E6D2` | `5A E9` | `13` | `13:E95A` | `13:E64B` | Stagger for +$02 = $0A. Word 6 of 6 in the program bank. |
| `13:E6D9` | `E1 E6` | `13` | `13:E6E1` | `13:E6D6` | Launch setup for +$03 = $00. Word 1 of 4 in the program bank. |
| `13:E6DB` | `07 E7` | `13` | `13:E707` | `13:E6D6` | Takeoff marker for +$03 = $02. Word 2 of 4 in the program bank. |
| `13:E6DD` | `14 E7` | `13` | `13:E714` | `13:E6D6` | Integrate and probe for +$03 = $04. Word 3 of 4 in the program bank. |
| `13:E6DF` | `52 E7` | `13` | `13:E752` | `13:E6D6` | Landing marker for +$03 = $06. Word 4 of 4 in the program bank. |
| `13:E78E` | `9E E7` | `13` | `13:E79E` | `13:E78B` | Load liquid target for +$03 = $00. Word 1 of 8 in the program bank. |
| `13:E790` | `C5 E7` | `13` | `13:E7C5` | `13:E78B` | Poll liquid transition for +$03 = $02. Word 2 of 8 in the program bank. |
| `13:E792` | `F1 E7` | `13` | `13:E7F1` | `13:E78B` | Change attributes for +$03 = $04. Word 3 of 8 in the program bank. |
| `13:E794` | `07 E8` | `13` | `13:E807` | `13:E78B` | Hide body for +$03 = $06. Word 4 of 8 in the program bank. |
| `13:E796` | `16 E8` | `13` | `13:E816` | `13:E78B` | Reposition for +$03 = $08. Word 5 of 8 in the program bank. |
| `13:E798` | `39 E8` | `13` | `13:E839` | `13:E78B` | Restore attributes for +$03 = $0A. Word 6 of 8 in the program bank. |
| `13:E79A` | `4F E8` | `13` | `13:E84F` | `13:E78B` | Load saved target for +$03 = $0C. Word 7 of 8 in the program bank. |
| `13:E79C` | `76 E8` | `13` | `13:E876` | `13:E78B` | Poll restoration for +$03 = $0E. Word 8 of 8 in the program bank. |
| `13:E8A5` | `AD E8` | `13` | `13:E8AD` | `13:E8A2` | Single allocation for +$03 = $00. Word 1 of 4 in the program bank. |
| `13:E8A7` | `C3 E8` | `13` | `13:E8C3` | `13:E8A2` | First wait for +$03 = $02. Word 2 of 4 in the program bank. |
| `13:E8A9` | `D2 E8` | `13` | `13:E8D2` | `13:E8A2` | Single marker for +$03 = $04. Word 3 of 4 in the program bank. |
| `13:E8AB` | `E5 E8` | `13` | `13:E8E5` | `13:E8A2` | Shared final wait for +$03 = $06. Word 4 of 4 in the program bank. |
| `13:E92D` | `33 E9` | `13` | `13:E933` | `13:E92A` | Paired windup for +$03 = $00. Word 1 of 3 in the program bank. |
| `13:E92F` | `42 E9` | `13` | `13:E942` | `13:E92A` | Paired allocation for +$03 = $02. Word 2 of 3 in the program bank. |
| `13:E931` | `E5 E8` | `13` | `13:E8E5` | `13:E92A` | Shared final wait for +$03 = $04. Word 3 of 3 in the program bank. |
| `13:E996` | `9C E9` | `13` | `13:E99C` | `13:E993` | Restore palette and initialize defeat for +$3A = $00. Word 1 of 3 in the program bank. |
| `13:E998` | `BB E9` | `13` | `13:E9BB` | `13:E993` | Shared defeat step for +$3A = $02. Word 2 of 3 in the program bank. |
| `13:E99A` | `BF E9` | `13` | `13:E9BF` | `13:E993` | Completion and removal for +$3A = $04. Word 3 of 3 in the program bank. |
| `13:E62A` | `1A E9` | `13` | `13:E91A` | `13:E629` | Pick the initial jump count after the last health beat. |
| `13:E89D` | `1A E9` | `13` | `13:E91A` | `13:E89C` | After restoring contact rules, tail-call the same fresh jump draw. |
| `13:E949` | `DC E9` | `13` | `13:E9DC` | `13:E948` | Allocate the pair on script bit 6. |
| `13:E8BA` | `04 EA` | `13` | `13:EA04` | `13:E8B9` | Allocate the single shot. |
| `13:E9E5` | `21 EA` | `13` | `13:EA21` | `13:E9E4` | Set up the first paired child. |
| `13:E9F6` | `21 EA` | `13` | `13:EA21` | `13:E9F5` | Set up the second paired child. |
| `13:EA0D` | `21 EA` | `13` | `13:EA21` | `13:EA0C` | Reuse the common child setup for a single. |
| `13:E9DF` | `DE D8 02` | encoded | `02:D8DE` | `13:E9DE` | Select the first available projectile slot. |
| `13:E9F0` | `DE D8 02` | encoded | `02:D8DE` | `13:E9EF` | Retry the slot scan with the first child already active. |
| `13:EA07` | `DE D8 02` | encoded | `02:D8DE` | `13:EA06` | Try one allocation for the single attack. |
| `13:E715` | `F8 D6 02` | encoded | `02:D6F8` | `13:E714` | Integrate gravity and motion for the ordinary jump. |
| `13:E719` | `F7 C0 04` | encoded | `04:C0F7` | `13:E718` | Resolve the jump's proposed position before reading the contact byte. |
| `13:E978` | `F8 D6 02` | encoded | `02:D6F8` | `13:E977` | Apply gravity in airborne stagger. |
| `13:E97C` | `F7 C0 04` | encoded | `04:C0F7` | `13:E97B` | Apply terrain correction in airborne stagger. |
| `13:E7D9` | `16 E0 02` | encoded | `02:E016` | `13:E7D8` | Poll the liquid palette transition. |
| `13:E88A` | `16 E0 02` | encoded | `02:E016` | `13:E889` | Poll the restoration of the saved palette. |
| `13:E761` | `35 BE 04` | encoded | `04:BE35` | `13:E760` | Draw only after the last landing. |
| `13:E907` | `35 BE 04` | encoded | `04:BE35` | `13:E906` | Draw for liquid eligibility when HP bit 4 is clear. |
| `13:E91B` | `35 BE 04` | encoded | `04:BE35` | `13:E91A` | Draw a fresh jump count. |
| `13:E81B` | `35 BE 04` | encoded | `04:BE35` | `13:E81A` | Draw a hidden return column. |
| `13:E4DD` | `BF E9` | `13` | `13:E9BF` | `13:E4DC` | An ordinary cleared room reaches the completion branch directly. |
| `13:E52F` | `5C E1 02` | encoded | `02:E15C` | `13:E52E` | Install the five-byte record using the event ID before the body overrides. |
| `13:E64F` | `74 CB 04` | encoded | `04:CB74` | `13:E64E` | Inspect incoming weapon contacts after the selected action. |
| `13:E6C1` | `4A B9 04` | encoded | `04:B94A` | `13:E6C0` | Advance animation only after the hit check. |
| `13:E9B8` | `BA E0 02` | encoded | `02:E0BA` | `13:E9B7` | Enter the shared defeat sequence after instantly copying the saved palette. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:E493

Select one of six modes.

```asm
; Source    M   X   Instruction       Interpretation
13:E493   8   8   LDX $01           ; Read the byte offset, independent of the adjacent action.
13:E495   8   8   JMP ($E498,X)     ; Dispatch by little-endian word in program bank $13.
```

### 13:E4A4

Gate the shared mode-$06 handoff.

```asm
; Source    M   X   Instruction       Interpretation
13:E4A4   8   8   LDA $33
13:E4A6   8   8   BMI $13:E4AC      ; A set sign bypasses the countdown.
13:E4A8   8   8   DEC $30
13:E4AA   8   8   BNE $13:E4C3      ; While the decremented counter is nonzero, enter ordinary combat.
13:E4AC   8   8   JML $02DB3F       ; Transfer to the shared routine on sign or expiry.
```

### 13:E4B0

Resume mode $02 immediately.

```asm
; Source    M   X   Instruction       Interpretation
13:E4B0   8   8   LDA #$02
13:E4B2   8   8   STA $01           ; Restore combat before dispatching this update.
13:E4B4   8   8   BRA $13:E4C3      ; Rejoin the common jump to combat.
```

### 13:E4B6

Check the result of the mode-$0A helper.

```asm
; Source    M   X   Instruction       Interpretation
13:E4B6   8   8   JSL $02DDFE       ; Allow the shared routine to change the mode.
13:E4BA   8   8   LDA $01
13:E4BC   8   8   CMP #$04
13:E4BE   8   8   BNE $13:E4C3      ; All modes except $04 rejoin combat here.
13:E4C0   8   8   JMP $E699         ; Reuse the defeat setup, including its counter reset.
```

### 13:E4C3

Forward to combat.

```asm
; Source    M   X   Instruction       Interpretation
13:E4C3   8   8   JMP $E641         ; No action or substep reset occurs at this jump.
```

### 13:E4C6

Select the entrance phase.

```asm
; Source    M   X   Instruction       Interpretation
13:E4C6   8   8   LDX $02
13:E4C8   8   8   JMP ($E4CB,X)     ; Index the three-word table with +$02.
```

### 13:E4D1

Distinguish a normal room from a rematch.

```asm
; Source    M   X   Instruction       Interpretation
13:E4D1   8   8   JSL $04D8CF       ; Compare stage against $0C.
13:E4D5   8   8   BEQ $13:E4DF      ; Equality selects the slot check.
13:E4D7   8   8   BIT $1FBC
13:E4DA   8   8   BVC $13:E4EF      ; BIT puts bit 6 of $1FBC into V. A clear bit admits the encounter.
13:E4DC   8   8   JMP $E9BF         ; A cleared room enters the final cleanup branch directly.
```

### 13:E4DF

Filter the rematch slot.

```asm
; Source    M   X   Instruction       Interpretation
13:E4DF   8   8   LDA $1FE0
13:E4E2   8   8   CMP #$07
13:E4E4   8   8   BEQ $13:E4EA      ; Slot 7 continues to the busy check.
13:E4E6   8   8   JML $02D928       ; Discard other slots without running victory cleanup.
```

### 13:E4EA

Initialize the room and wait for the next entrance phase.

```asm
; Source    M   X   Instruction       Interpretation
13:E4EA   8   8   LDA $09DA
13:E4ED   8   8   BNE $13:E521      ; Busy rematches return without changing the action. Normal admission skips this read.
13:E4EF   8   8   JSL $04D1CA       ; Call the shared room transition routine.
13:E4F3   8   8   STZ $1F54         ; Clear the three global state bytes through $1F56.
13:E4F6   8   8   STZ $1F55
13:E4F9   8   8   STZ $1F56
13:E4FC   8   8   LDA #$02
13:E4FE   8   8   STA $02           ; Advance the entrance action to 2.
13:E500   8   8   LDA #$5E
13:E502   8   8   JSL $00850F       ; Pass selector $5E to the shared service.
13:E506   8   8   LDA $001F39
13:E50A   8   8   BEQ $13:E512      ; Skip the additional request if $00:1F39 is zero.
13:E50C   8   8   LDA #$27
13:E50E   8   8   JSL $0084BC
13:E512   8   8   JSL $04D8CF
13:E516   8   8   BNE $13:E521      ; Return for an ordinary room.
13:E518   8   8   LDA #$07
13:E51A   8   8   STA $1F18         ; Publish rematch slot 7 before calling $00:B1DC.
13:E51D   8   8   JSL $00B1DC
13:E521   8   8   RTL
```

### 13:E522

Initialize the body after both gates pass.

```asm
; Source    M   X   Instruction       Interpretation
13:E522   8   8   LDA $0040
13:E525   8   8   BNE $13:E521      ; A nonzero gate returns to the preceding RTL.
13:E527   8   8   LDA $0A03
13:E52A   8   8   BIT #$04
13:E52C   8   8   BEQ $13:E521      ; Require bit 2 of $0A03.
13:E52E   8   8   JSL $02E15C       ; Common initialization derives a five-byte record from ID $57.
13:E532   8   8   LDA $28
13:E534   8   8   STA $1F57         ; Save the initialized receiver for flash expiry.
13:E537   8   8   STZ $27           ; Start with zero displayed HP.
13:E539   8   8   STZ $3B
13:E53B   8   8   STZ $3C
13:E53D   8   8   STZ $37
13:E53F   8   8   LDA #$02
13:E541   8   8   STA $26           ; Override contact damage with 2.
13:E543   8   8   LDA #$06
13:E545   8   8   STA $12
13:E547   8   8   LDA #$29
13:E549   8   8   STA $11
13:E54B   8   8   STA $38           ; Cache the base attribute mask also written to +$11.
13:E54D   8   8   JSL $02E13F       ; Face the player using the original placement.
13:E551   8   8   REP #$21          ; Clear M and carry for the camera X sum.
13:E553  16   8   LDA #$00C8
13:E556  16   8   ADC $1E5D
13:E559  16   8   STA $05           ; Replace integer X with camera X plus 200, preserving +$04.
13:E55B  16   8   LDA #$FFE0
13:E55E  16   8   CLC
13:E55F  16   8   ADC $1E60
13:E562  16   8   STA $08           ; Replace integer Y with camera Y minus 32, preserving +$07.
13:E564  16   8   LDA #$FD00
13:E567  16   8   STA $1C           ; Store negative three in upward velocity units.
13:E569  16   8   STZ $1A
13:E56B  16   8   LDA #$F34E
13:E56E  16   8   STA $31
13:E570  16   8   LDA #$ECE0
13:E573  16   8   STA $20           ; Store the contact descriptor address $ECE0.
13:E575  16   8   TDC
13:E576  16   8   STA $1F1F         ; Save the body's direct-page address.
13:E579  16   8   LDX #$00
13:E57B  16   8   LDA $0480,X
13:E57E  16   8   STA $7FCDC0,X     ; Copy each original palette word to the saved row.
13:E582  16   8   INX
13:E583  16   8   INX
13:E584  16   8   CPX #$20
13:E586  16   8   BNE $13:E57B      ; Step by two until 32 bytes have been saved.
13:E588  16   8   SEP #$20
13:E58A   8   8   LDA #$04
13:E58C   8   8   STA $02           ; Set action 4 and mirror it. Fall through to the first substep after clearing mode and substep.
13:E58E   8   8   STA $1F55
13:E591   8   8   STZ $03
13:E593   8   8   STZ $01
```

### 13:E595

Run one entrance substep and the common tail.

```asm
; Source    M   X   Instruction       Interpretation
13:E595   8   8   LDX $03
13:E597   8   8   JSR ($E5A6,X)     ; Call an indexed handler that returns here with RTS.
13:E59A   8   8   JSL $02D636       ; Refresh visibility after the entrance logic.
13:E59E   8   8   JSL $04B94A       ; Advance the animation after reading any marker.
13:E5A2   8   8   JML $04BCA2       ; Tail-transfer to the common postprocessing routine.
```

### 13:E5B0

Begin the entrance descent.

```asm
; Source    M   X   Instruction       Interpretation
13:E5B0   8   8   LDA #$04
13:E5B2   8   8   JSL $04B967       ; Select animation 4.
13:E5B6   8   8   LDA #$02
13:E5B8   8   8   STA $03           ; Defer actual displacement until substep 2.
13:E5BA   8   8   RTS
```

### 13:E5BB

Descend and probe only after crossing the Y threshold.

```asm
; Source    M   X   Instruction       Interpretation
13:E5BB   8   8   JSL $02D78E       ; Apply velocity without the combat gravity update.
13:E5BF   8   8   REP #$21
13:E5C1  16   8   LDA $1E60
13:E5C4  16   8   ADC #$0098
13:E5C7  16   8   CMP $08
13:E5C9  16   8   SEP #$20
13:E5CB   8   8   BPL $13:E5E5      ; Skip the probe while the signed result of camera Y plus 152 minus body Y is nonnegative.
13:E5CD   8   8   JSL $04C0F7       ; Resolve terrain for the proposed position.
13:E5D1   8   8   LDA $2B
13:E5D3   8   8   BIT #$04
13:E5D5   8   8   BEQ $13:E5E5      ; Continue the descent unless bit 2 is set.
13:E5D7   8   8   LDA #$04
13:E5D9   8   8   STA $03           ; Select the landing delay.
13:E5DB   8   8   LDA #$14
13:E5DD   8   8   STA $39           ; Schedule twenty decrements.
13:E5DF   8   8   LDA #$12
13:E5E1   8   8   JSL $04B967       ; Start animation $12.
13:E5E5   8   8   RTS
```

### 13:E5E6

Wait for the landing delay.

```asm
; Source    M   X   Instruction       Interpretation
13:E5E6   8   8   LDA $39
13:E5E8   8   8   BEQ $13:E5ED      ; Test zero before decrementing. The final decrement still returns.
13:E5EA   8   8   DEC $39
13:E5EC   8   8   RTS
```

### 13:E5ED

Begin the introduction script.

```asm
; Source    M   X   Instruction       Interpretation
13:E5ED   8   8   LDA #$16
13:E5EF   8   8   JSL $04B967       ; Select animation $16.
13:E5F3   8   8   LDA #$06
13:E5F5   8   8   STA $03           ; Move to the marker wait.
13:E5F7   8   8   RTS
```

### 13:E5F8

Arm the HP fill when bit 7 appears.

```asm
; Source    M   X   Instruction       Interpretation
13:E5F8   8   8   LDA $0F
13:E5FA   8   8   BPL $13:E604      ; Keep waiting while the previous flags byte is nonnegative.
13:E5FC   8   8   LDA #$08
13:E5FE   8   8   STA $03
13:E600   8   8   LDA #$02
13:E602   8   8   STA $39           ; Set a two-update interval after switching to substep 8.
13:E604   8   8   RTS
```

### 13:E605

Apply one health increment on every second update.

```asm
; Source    M   X   Instruction       Interpretation
13:E605   8   8   DEC $39
13:E607   8   8   BNE $13:E640      ; A pending timer branches to the shared return.
13:E609   8   8   LDA #$02
13:E60B   8   8   STA $39
13:E60D   8   8   LDA $27
13:E60F   8   8   AND #$7F
13:E611   8   8   CMP #$20
13:E613   8   8   BEQ $13:E621      ; Only a beat starting at 32 HP can hand off.
13:E615   8   8   INC A
13:E616   8   8   ORA #$80
13:E618   8   8   STA $27           ; Store incremented health with bit 7 set.
13:E61A   8   8   LDA #$15
13:E61C   8   8   JSL $01802B       ; Request the per-beat cue.
13:E620   8   8   RTS
```

### 13:E621

Enter combat and initialize the first jump count.

```asm
; Source    M   X   Instruction       Interpretation
13:E621   8   8   LDA #$02
13:E623   8   8   STA $01           ; Change mode to 2 and reset both nested selectors.
13:E625   8   8   STZ $02
13:E627   8   8   STZ $03
13:E629   8   8   JSR $E91A         ; Draw one or two jumps from the same routine used after recovery.
13:E62C   8   8   LDA #$1E
13:E62E   8   8   STA $39           ; Seed the general timer with 30.
13:E630   8   8   JSL $04D1EF       ; Invoke the shared transition service.
13:E634   8   8   LDA $001F39
13:E638   8   8   BEQ $13:E640      ; Skip the final request when the global gate is zero.
13:E63A   8   8   LDA #$1A
13:E63C   8   8   JSL $0084BC
13:E640   8   8   RTS
```

### 13:E641

Run combat, then resolve accepted hits before advancing animation.

```asm
; Source    M   X   Instruction       Interpretation
13:E641   8   8   JSL $04D8D5       ; Call the shared body precheck.
13:E645   8   8   JSL $02DF64       ; Process the old flash timer before action selection.
13:E649   8   8   LDX $02
13:E64B   8   8   JSR ($E6C8,X)     ; Call one of six combat actions by even byte offset.
13:E64E   8   8   JSL $04CB74       ; Inspect weapon contacts after the action, before refreshing visibility.
13:E652   8   8   BMI $13:E699      ; A negative result enters defeat immediately.
13:E654   8   8   BNE $13:E660      ; A positive result enters the accepted-hit path.
13:E656   8   8   LDA $27
13:E658   8   8   BEQ $13:E699      ; Zero health still selects defeat on a zero result.
13:E65A   8   8   JSL $04CB31       ; Check passive player contact on the surviving zero-result path.
13:E65E   8   8   BRA $13:E6AD      ; Skip the accepted-hit logic.
```

### 13:E660

Select stagger and apply ordinary flash on accepted nonlethal hits.

```asm
; Source    M   X   Instruction       Interpretation
13:E660   8   8   LDA $02
13:E662   8   8   CMP #$0A
13:E664   8   8   BEQ $13:E6AD      ; An already staggered action skips the rest of the hit setup.
13:E666   8   8   LDA $1F2F
13:E669   8   8   CMP #$0D
13:E66B   8   8   BEQ $13:E675      ; Column $0D selects stagger.
13:E66D   8   8   CMP #$21
13:E66F   8   8   BEQ $13:E675      ; Column $21 selects stagger.
13:E671   8   8   CMP #$16
13:E673   8   8   BNE $13:E685      ; Any remaining column except $16 skips stagger.
13:E675   8   8   LDA #$3C
13:E677   8   8   STA $39           ; Preset 60. The first stagger step replaces this with 50.
13:E679   8   8   LDA #$0A
13:E67B   8   8   STA $02           ; Select action $0A and reset its substep.
13:E67D   8   8   STZ $03
13:E67F   8   8   LDA #$02
13:E681   8   8   JSL $04B967       ; Start animation 2.
13:E685   8   8   LDA #$3C
13:E687   8   8   STA $37           ; Set the flash counter to 60.
13:E689   8   8   LDA #$0E
13:E68B   8   8   TRB $11           ; Clear bits 1 through 3 of the attribute byte.
13:E68D   8   8   LDA #$21
13:E68F   8   8   JSL $018000       ; Request the hit cue.
13:E693   8   8   LDA #$01
13:E695   8   8   STA $28           ; Switch receiver to row 1.
13:E697   8   8   BRA $13:E6AD      ; Rejoin the common tail.
```

### 13:E699

Prepare defeat on the current update.

```asm
; Source    M   X   Instruction       Interpretation
13:E699   8   8   LDA #$04
13:E69B   8   8   STA $01           ; Set mode 4 and clear the action and substep.
13:E69D   8   8   STZ $02
13:E69F   8   8   STZ $03
13:E6A1   8   8   STZ $3A           ; Reset the former jump counter for use as the defeat selector.
13:E6A3   8   8   LDA $38
13:E6A5   8   8   TSB $11           ; Merge the saved attribute mask.
13:E6A7   8   8   LDA #$02
13:E6A9   8   8   JSL $04B967       ; Start animation 2 before the common tail.
```

### 13:E6AD

Publish post-hit state and update the body.

```asm
; Source    M   X   Instruction       Interpretation
13:E6AD   8   8   LDA $01
13:E6AF   8   8   STA $1F54         ; Mirror mode to $1F54.
13:E6B2   8   8   LDA $02
13:E6B4   8   8   STA $1F55         ; Mirror action to $1F55.
13:E6B7   8   8   LDA $03
13:E6B9   8   8   STA $1F56         ; Mirror substep to $1F56.
13:E6BC   8   8   JSL $02D636       ; Refresh visibility after contact checks.
13:E6C0   8   8   JSL $04B94A       ; Tick the animation after the action has examined the previous flags.
13:E6C4   8   8   JML $04BCA2       ; Transfer to the shared body tail.
```

### 13:E6D4

Dispatch the jump substep.

```asm
; Source    M   X   Instruction       Interpretation
13:E6D4   8   8   LDX $03
13:E6D6   8   8   JMP ($E6D9,X)     ; Four word entries cover offsets 0, 2, 4 and 6.
```

### 13:E6E1

Compute launch velocity from the integer X difference.

```asm
; Source    M   X   Instruction       Interpretation
13:E6E1   8   8   JSL $02E13F       ; Orient toward the player before computing motion.
13:E6E5   8   8   REP #$20          ; Widen A only for both velocity words.
13:E6E7  16   8   LDA #$0700
13:E6EA  16   8   STA $1C           ; Store seven pixels per update upward.
13:E6EC  16   8   LDA $09DD
13:E6EF  16   8   SEC
13:E6F0  16   8   SBC $05           ; Subtract integer body X from integer player X.
13:E6F2  16   8   ASL A
13:E6F3  16   8   ASL A
13:E6F4  16   8   STA $1A           ; Store four times the difference in 1/256-pixel units, wrapping to 16 bits.
13:E6F6  16   8   SEP #$20
13:E6F8   8   8   LDA #$40
13:E6FA   8   8   STA $1E           ; Set the upward speed decrement to 64 subpixels per update.
13:E6FC   8   8   LDA #$02
13:E6FE   8   8   STA $03           ; Select the takeoff marker wait.
13:E700   8   8   LDA #$03
13:E702   8   8   JSL $04B967       ; Start animation 3.
13:E706   8   8   RTS
```

### 13:E707

Delay movement until the takeoff marker.

```asm
; Source    M   X   Instruction       Interpretation
13:E707   8   8   LDA $0F
13:E709   8   8   BPL $13:E713      ; Return while bit 7 is clear.
13:E70B   8   8   LDA #$01
13:E70D   8   8   STA $2F           ; Mark initial flight.
13:E70F   8   8   LDA #$04
13:E711   8   8   STA $03           ; Advance to integration on the next dispatch.
13:E713   8   8   RTS
```

### 13:E714

Apply gravity and terrain, with floor priority over walls.

```asm
; Source    M   X   Instruction       Interpretation
13:E714   8   8   JSL $02D6F8       ; Update velocity before applying displacement.
13:E718   8   8   JSL $04C0F7       ; Probe the new position.
13:E71C   8   8   LDA $2B
13:E71E   8   8   BIT #$04
13:E720   8   8   BNE $13:E72C      ; Floor contact branches directly to landing even if a wall also reports.
13:E722   8   8   BIT #$03
13:E724   8   8   BEQ $13:E73F      ; Without side contact still inspect the vertical speed.
13:E726   8   8   STZ $1B           ; Clear both bytes of horizontal velocity on a side alone.
13:E728   8   8   STZ $1A
13:E72A   8   8   BRA $13:E73F      ; Rejoin the descent test on this same update, even after a wall.
```

### 13:E72C

Start the landing script.

```asm
; Source    M   X   Instruction       Interpretation
13:E72C   8   8   LDA #$06
13:E72E   8   8   STA $03           ; Select substep 6.
13:E730   8   8   STZ $2F           ; Clear flight and skip the descent check.
13:E732   8   8   LDA #$42
13:E734   8   8   JSL $01802B       ; Request the landing cue.
13:E738   8   8   LDA #$12
13:E73A   8   8   JSL $04B967       ; Select animation $12.
13:E73E   8   8   RTS
```

### 13:E73F

Change to the falling animation once.

```asm
; Source    M   X   Instruction       Interpretation
13:E73F   8   8   LDA $1D
13:E741   8   8   BPL $13:E751      ; A nonnegative upward speed includes the exact apex and leaves the animation alone.
13:E743   8   8   LDA $2F
13:E745   8   8   BIT #$02
13:E747   8   8   BNE $13:E751      ; Bit 1 suppresses repeated changes during descent.
13:E749   8   8   INC $2F           ; Move the normal flight value from 1 to 2.
13:E74B   8   8   LDA #$05
13:E74D   8   8   JSL $04B967       ; Start animation 5.
13:E751   8   8   RTS
```

### 13:E752

Decide what follows the landing marker.

```asm
; Source    M   X   Instruction       Interpretation
13:E752   8   8   LDA $0F
13:E754   8   8   BPL $13:E788      ; Wait for bit 7 of the current script flags.
13:E756   8   8   STZ $03           ; Prepare the next action at substep zero.
13:E758   8   8   JSL $02E13F       ; Face the player even when another jump remains.
13:E75C   8   8   DEC $3A
13:E75E   8   8   BNE $13:E788      ; Remaining jumps skip the random call.
13:E760   8   8   JSL $04BE35       ; Consume one draw only when the counter reached zero.
13:E764   8   8   AND #$07
13:E766   8   8   BEQ $13:E783      ; A masked zero skips the attack and supplies the next count directly.
13:E768   8   8   LDA $27
13:E76A   8   8   CMP #$10
13:E76C   8   8   BPL $13:E772      ; Test the sign of the 8-bit HP subtraction. With ordinary unflagged HP, 16 through 32 select single.
13:E76E   8   8   LDA #$08
13:E770   8   8   BRA $13:E774      ; Carry action 8 into the shared attack setup.
```

### 13:E772

Arm either attack with the same windup.

```asm
; Source    M   X   Instruction       Interpretation
13:E772   8   8   LDA #$04          ; The high-health path supplies action 4.
13:E774   8   8   STA $02           ; Store the selected action and reset the substep.
13:E776   8   8   STZ $03
13:E778   8   8   LDA #$0A
13:E77A   8   8   STA $39           ; Set ten updates before the attack starts.
13:E77C   8   8   LDA #$00
13:E77E   8   8   JSL $04B967       ; Select animation zero.
13:E782   8   8   RTS
```

### 13:E783

Reuse the masked zero from landing.

```asm
; Source    M   X   Instruction       Interpretation
13:E783   8   8   AND #$01          ; No new draw is made. The incoming A is already zero.
13:E785   8   8   INC A
13:E786   8   8   STA $3A           ; Schedule exactly one more jump.
13:E788   8   8   RTS
```

### 13:E789

Dispatch the liquid sequence.

```asm
; Source    M   X   Instruction       Interpretation
13:E789   8   8   LDX $03
13:E78B   8   8   JMP ($E78E,X)     ; Eight program-bank words map offsets zero through $0E.
```

### 13:E79E

Set the liquid palette target and contact rules.

```asm
; Source    M   X   Instruction       Interpretation
13:E79E   8   8   LDX #$00
13:E7A0   8   8   REP #$20          ; Use 16-bit words with an 8-bit index.
13:E7A2  16   8   LDA $04A0,X
13:E7A5  16   8   STA $7FCAC0,X     ; Copy the fixed row from $04A0 into $7F:CAC0.
13:E7A9  16   8   INX
13:E7AA  16   8   INX
13:E7AB  16   8   CPX #$20
13:E7AD  16   8   BNE $13:E7A2      ; Stop after sixteen words.
13:E7AF  16   8   SEP #$20
13:E7B1   8   8   LDA #$04
13:E7B3   8   8   STA $39           ; Arm a four-update poll interval.
13:E7B5   8   8   LDA #$0D
13:E7B7   8   8   STA $28           ; Set receiver $0D.
13:E7B9   8   8   STA $1F57         ; Keep the restore receiver synchronized.
13:E7BC   8   8   LDA #$04
13:E7BE   8   8   STA $26           ; Raise contact damage to 4.
13:E7C0   8   8   LDA #$02
13:E7C2   8   8   STA $03           ; Select substep 2.
13:E7C4   8   8   RTS
```

### 13:E7C5

Poll the transition to the liquid palette.

```asm
; Source    M   X   Instruction       Interpretation
13:E7C5   8   8   DEC $39
13:E7C7   8   8   BNE $13:E7F0      ; Return on the three intervening decrements.
13:E7C9   8   8   LDA #$04
13:E7CB   8   8   STA $39           ; Rearm before calling the helper.
13:E7CD   8   8   REP #$30          ; Widen both A and indexes.
13:E7CF  16  16   LDA #$0010
13:E7D2  16  16   STA $0008         ; Supply sixteen colors.
13:E7D5  16  16   LDX #$0180
13:E7D8  16  16   JSL $02E016       ; Poll at offset $0180. Restore byte widths before testing carry.
13:E7DC  16  16   SEP #$30
13:E7DE   8   8   BCS $13:E7F0      ; Carry set means another poll is required.
13:E7E0   8   8   LDA #$04
13:E7E2   8   8   STA $03           ; Select substep 4 once complete.
13:E7E4   8   8   LDA #$70
13:E7E6   8   8   JSL $018000       ; Request the transformation cue.
13:E7EA   8   8   LDA #$13
13:E7EC   8   8   JSL $04B967       ; Select animation $13.
13:E7F0   8   8   RTS
```

### 13:E7F1

Enter the second transformation animation.

```asm
; Source    M   X   Instruction       Interpretation
13:E7F1   8   8   LDA $0F
13:E7F3   8   8   BPL $13:E806      ; Wait for the end marker.
13:E7F5   8   8   LDA #$06
13:E7F7   8   8   STA $03
13:E7F9   8   8   LDA $11
13:E7FB   8   8   CLC
13:E7FC   8   8   ADC #$02
13:E7FE   8   8   STA $11           ; Add two to the attribute byte before switching animations.
13:E800   8   8   LDA #$15
13:E802   8   8   JSL $04B967       ; Select animation $15.
13:E806   8   8   RTS
```

### 13:E807

Move one vertical page out of the arena.

```asm
; Source    M   X   Instruction       Interpretation
13:E807   8   8   LDA $0F
13:E809   8   8   BPL $13:E815      ; Wait for the second transformation marker.
13:E80B   8   8   LDA #$08
13:E80D   8   8   STA $03
13:E80F   8   8   INC $09           ; Increment only the high integer Y byte.
13:E811   8   8   LDA #$78
13:E813   8   8   STA $39           ; Wait 120 updates in substep 8.
13:E815   8   8   RTS
```

### 13:E816

Return to one of seven distinct low X bytes.

```asm
; Source    M   X   Instruction       Interpretation
13:E816   8   8   DEC $39
13:E818   8   8   BNE $13:E838      ; Defer the random draw until the counter expires.
13:E81A   8   8   JSL $04BE35       ; Consume one draw and mask to a three-bit index.
13:E81E   8   8   AND #$07
13:E820   8   8   TAX
13:E821   8   8   LDA $ECEA,X       ; With DBR $06, indices 0 and 1 both select 56. Entries 2 through 7 select 80, 104, 128, 152, 176, 200.
13:E824   8   8   STA $05           ; Replace only integer X low, preserving the page and fraction.
13:E826   8   8   LDA #$0A
13:E828   8   8   STA $03           ; Enter substep $0A.
13:E82A   8   8   LDA #$71
13:E82C   8   8   JSL $018000       ; Request the return cue.
13:E830   8   8   DEC $09           ; Undo the vertical page shift.
13:E832   8   8   LDA #$11
13:E834   8   8   JSL $04B967       ; Start animation $11.
13:E838   8   8   RTS
```

### 13:E839

Restore the earlier attribute offset.

```asm
; Source    M   X   Instruction       Interpretation
13:E839   8   8   LDA $0F
13:E83B   8   8   BPL $13:E84E      ; Wait for the emergence marker.
13:E83D   8   8   LDA #$0C
13:E83F   8   8   STA $03
13:E841   8   8   LDA $11
13:E843   8   8   SEC
13:E844   8   8   SBC #$02
13:E846   8   8   STA $11           ; Subtract two from the attribute byte.
13:E848   8   8   LDA #$14
13:E84A   8   8   JSL $04B967       ; Start animation $14.
13:E84E   8   8   RTS
```

### 13:E84F

Prepare the saved palette for restoration.

```asm
; Source    M   X   Instruction       Interpretation
13:E84F   8   8   LDA $0F
13:E851   8   8   BPL $13:E875      ; Wait for bit 7 of the flags.
13:E853   8   8   LDX #$00
13:E855   8   8   REP #$20
13:E857  16   8   LDA $7FCDC0,X
13:E85B  16   8   STA $7FCAC0,X     ; Copy saved words from $7F:CDC0 back to the target at $7F:CAC0.
13:E85F  16   8   INX
13:E860  16   8   INX
13:E861  16   8   CPX #$20
13:E863  16   8   BNE $13:E857      ; Repeat until all 32 bytes have been copied.
13:E865  16   8   SEP #$20
13:E867   8   8   LDA #$04
13:E869   8   8   STA $39           ; Set the four-update polling timer.
13:E86B   8   8   LDA #$0E
13:E86D   8   8   STA $03           ; Select the final liquid substep.
13:E86F   8   8   LDA #$00
13:E871   8   8   JSL $04B967       ; Start animation zero.
13:E875   8   8   RTS
```

### 13:E876

Poll the return to normal contact rules.

```asm
; Source    M   X   Instruction       Interpretation
13:E876   8   8   DEC $39
13:E878   8   8   BNE $13:E89F      ; Delay without changing the receiver.
13:E87A   8   8   LDA #$04
13:E87C   8   8   STA $39           ; Rearm the timer.
13:E87E   8   8   REP #$30          ; Widen A and indexes for the shared helper.
13:E880  16  16   LDA #$0010
13:E883  16  16   STA $0008
13:E886  16  16   LDX #$0180
13:E889  16  16   JSL $02E016       ; Poll sixteen colors at offset $0180.
13:E88D  16  16   SEP #$30
13:E88F   8   8   BCS $13:E89F      ; Keep waiting while carry remains set.
13:E891   8   8   LDA #$15
13:E893   8   8   STA $28           ; Restore receiver $15.
13:E895   8   8   STA $1F57         ; Update its global backup as well.
13:E898   8   8   LDA #$02
13:E89A   8   8   STA $26           ; Return contact damage to 2.
13:E89C   8   8   JMP $E91A         ; Tail-call the fresh jump count draw. Its RTS returns to the combat caller.
```

### 13:E89F

Return from a pending restoration poll.

```asm
; Source    M   X   Instruction       Interpretation
13:E89F   8   8   RTS               ; Both timer and carry waits end here.
```

### 13:E8A0

Dispatch the single attack.

```asm
; Source    M   X   Instruction       Interpretation
13:E8A0   8   8   LDX $03
13:E8A2   8   8   JMP ($E8A5,X)     ; The last handler is also the last paired-attack handler.
```

### 13:E8AD

Attempt one allocation after the initial delay.

```asm
; Source    M   X   Instruction       Interpretation
13:E8AD   8   8   DEC $39
13:E8AF   8   8   BNE $13:E8C2      ; Keep waiting until the ten-update countdown expires.
13:E8B1   8   8   LDA #$02
13:E8B3   8   8   STA $03           ; Select substep 2 before requesting a slot.
13:E8B5   8   8   LDA #$1E
13:E8B7   8   8   STA $39           ; Set thirty updates regardless of capacity.
13:E8B9   8   8   JSR $EA04         ; Attempt to create one shot at the body origin.
13:E8BC   8   8   LDA #$06
13:E8BE   8   8   JSL $04B967       ; Select animation 6 without testing allocation success.
13:E8C2   8   8   RTS
```

### 13:E8C3

Advance from the first single-shot delay.

```asm
; Source    M   X   Instruction       Interpretation
13:E8C3   8   8   DEC $39
13:E8C5   8   8   BNE $13:E8C2      ; A nonzero timer uses the preceding RTS.
13:E8C7   8   8   LDA #$04
13:E8C9   8   8   STA $03           ; Enter substep 4.
13:E8CB   8   8   LDA #$08
13:E8CD   8   8   JSL $04B967       ; Start animation 8.
13:E8D1   8   8   RTS
```

### 13:E8D2

Wait for the single-shot marker.

```asm
; Source    M   X   Instruction       Interpretation
13:E8D2   8   8   LDA $0F
13:E8D4   8   8   BPL $13:E8E4      ; Keep waiting until bit 7 is set.
13:E8D6   8   8   LDA #$1E
13:E8D8   8   8   STA $39           ; Set the final thirty-update delay.
13:E8DA   8   8   LDA #$07
13:E8DC   8   8   JSL $04B967       ; Select animation 7.
13:E8E0   8   8   LDA #$06
13:E8E2   8   8   STA $03           ; Enter substep 6.
13:E8E4   8   8   RTS
```

### 13:E8E5

Share the last wait between both attacks.

```asm
; Source    M   X   Instruction       Interpretation
13:E8E5   8   8   DEC $39
13:E8E7   8   8   BNE $13:E8F9      ; Count down 30 for a single or 8 for a pair.
13:E8E9   8   8   LDA #$78
13:E8EB   8   8   STA $39           ; Set the next timer to 120.
13:E8ED   8   8   LDA #$06
13:E8EF   8   8   STA $02           ; Enter action 6 with a cleared substep.
13:E8F1   8   8   STZ $03
13:E8F3   8   8   LDA #$01
13:E8F5   8   8   JSL $04B967       ; Start animation 1.
13:E8F9   8   8   RTS               ; Recovery also branches here while its timer is nonzero.
```

### 13:E8FA

Decide whether recovery can lead to the liquid state.

```asm
; Source    M   X   Instruction       Interpretation
13:E8FA   8   8   DEC $39
13:E8FC   8   8   BNE $13:E8F9      ; Decrement before testing expiry.
13:E8FE   8   8   LDA $27
13:E900   8   8   AND #$1F
13:E902   8   8   BIT #$10
13:E904   8   8   BNE $13:E91A      ; HP bit 4 set skips the liquid draw. It is clear at 32 HP as well as at 1 through 15.
13:E906   8   8   JSL $04BE35       ; Draw only if bit 4 was clear.
13:E90A   8   8   LSR A
13:E90B   8   8   BCC $13:E91A      ; An even draw branches to a separate jump draw.
13:E90D   8   8   LDA #$02
13:E90F   8   8   STA $02           ; An odd draw selects liquid and clears its substep.
13:E911   8   8   STZ $03
13:E913   8   8   LDA #$00
13:E915   8   8   JSL $04B967       ; Select animation zero.
13:E919   8   8   RTS
```

### 13:E91A

Start a new jump sequence from a fresh draw.

```asm
; Source    M   X   Instruction       Interpretation
13:E91A   8   8   JSL $04BE35       ; Called during entry and reached from liquid or recovery.
13:E91E   8   8   AND #$01
13:E920   8   8   INC A
13:E921   8   8   STA $3A           ; Store one plus the low bit.
13:E923   8   8   STZ $02           ; Select jump with substep zero.
13:E925   8   8   STZ $03
13:E927   8   8   RTS
```

### 13:E928

Dispatch the paired attack.

```asm
; Source    M   X   Instruction       Interpretation
13:E928   8   8   LDX $03
13:E92A   8   8   JMP ($E92D,X)     ; Offset 4 shares $13:E8E5 with single offset 6.
```

### 13:E933

Begin the paired attack after its initial delay.

```asm
; Source    M   X   Instruction       Interpretation
13:E933   8   8   DEC $39
13:E935   8   8   BNE $13:E941      ; Wait until the ten decrements are complete.
13:E937   8   8   LDA #$02
13:E939   8   8   STA $03           ; Select the marker wait.
13:E93B   8   8   LDA #$0D
13:E93D   8   8   JSL $04B967       ; Start animation $0D.
13:E941   8   8   RTS
```

### 13:E942

Request the pair on script bit 6.

```asm
; Source    M   X   Instruction       Interpretation
13:E942   8   8   LDA $0F
13:E944   8   8   BIT #$40
13:E946   8   8   BEQ $13:E959      ; Unlike bit 7 waits, this requires bit 6.
13:E948   8   8   JSR $E9DC         ; Attempt up to two independent slot allocations.
13:E94B   8   8   LDA #$74
13:E94D   8   8   JSL $01802B       ; Request the cue even if neither slot was obtained.
13:E951   8   8   LDA #$08
13:E953   8   8   STA $39           ; Wait eight updates.
13:E955   8   8   LDA #$04
13:E957   8   8   STA $03           ; Select the shared final wait.
13:E959   8   8   RTS
```

### 13:E95A

Initialize stagger once.

```asm
; Source    M   X   Instruction       Interpretation
13:E95A   8   8   LDA $03
13:E95C   8   8   BNE $13:E973      ; Any nonzero substep resumes the fall or grounded timer.
13:E95E   8   8   LDA #$32
13:E960   8   8   STA $39           ; Replace the accepted-hit preset with fifty updates.
13:E962   8   8   LDA $2F
13:E964   8   8   BEQ $13:E96E      ; A grounded actor keeps its stored velocities.
13:E966   8   8   STZ $1A           ; Clear both bytes of each velocity for an airborne actor.
13:E968   8   8   STZ $1B
13:E96A   8   8   STZ $1C
13:E96C   8   8   STZ $1D
13:E96E   8   8   LDA #$02
13:E970   8   8   STA $03           ; Enter substep 2 before returning.
13:E972   8   8   RTS
```

### 13:E973

Poll airborne stagger separately from the grounded delay.

```asm
; Source    M   X   Instruction       Interpretation
13:E973   8   8   LDA $2F
13:E975   8   8   BEQ $13:E980      ; Only an already clear flight byte decrements the timer.
13:E977   8   8   JSL $02D6F8       ; Integrate gravity.
13:E97B   8   8   JSL $04C0F7       ; Probe terrain and return even when this probe grounds the body.
13:E97F   8   8   RTS
```

### 13:E980

Resume a single jump on stagger expiry.

```asm
; Source    M   X   Instruction       Interpretation
13:E980   8   8   DEC $39
13:E982   8   8   BNE $13:E990      ; Keep waiting while the grounded timer is nonzero.
13:E984   8   8   LDA #$3C
13:E986   8   8   STA $37           ; Restart the flash counter at 60.
13:E988   8   8   LDA #$01
13:E98A   8   8   STA $3A           ; Request one jump without consuming a random draw.
13:E98C   8   8   STZ $02           ; Reset the action and substep.
13:E98E   8   8   STZ $03
13:E990   8   8   RTS
```

### 13:E991

Dispatch defeat using the former jump counter.

```asm
; Source    M   X   Instruction       Interpretation
13:E991   8   8   LDX $3A
13:E993   8   8   JMP ($E996,X)     ; Three entries accept even offsets 0, 2 and 4.
```

### 13:E99C

Immediately restore the original palette before shared defeat processing.

```asm
; Source    M   X   Instruction       Interpretation
13:E99C   8   8   LDX #$1F          ; Start at the last byte of the saved row.
13:E99E   8   8   LDA $7FCDC0,X
13:E9A2   8   8   STA $0480,X       ; Copy directly to $0480 instead of waiting for a gradual palette transition.
13:E9A5   8   8   DEX
13:E9A6   8   8   BPL $13:E99E      ; Iterate backwards through byte zero.
13:E9A8   8   8   LDA #$01
13:E9AA   8   8   STA $00A1         ; Mark the row for update.
13:E9AD   8   8   LDA $11
13:E9AF   8   8   AND #$C0
13:E9B1   8   8   ORA #$29
13:E9B3   8   8   STA $11           ; Preserve the top two bits and force low bits to $29.
13:E9B5   8   8   STZ $0B           ; Clear the subtype.
13:E9B7   8   8   JML $02E0BA       ; Transfer to the common defeat initializer.
```

### 13:E9BB

Continue the shared defeat sequence.

```asm
; Source    M   X   Instruction       Interpretation
13:E9BB   8   8   JML $02E0E6       ; Tail-transfer for defeat offset 2.
```

### 13:E9BF

Apply ordinary-stage completion writes.

```asm
; Source    M   X   Instruction       Interpretation
13:E9BF   8   8   JSL $04D8CF       ; Compare the stage with $0C, also reached from the cleared-room bypass.
13:E9C3   8   8   BEQ $13:E9CF      ; Equality takes the rematch branch.
13:E9C5   8   8   LDA #$FF
13:E9C7   8   8   STA $1FBC         ; Write $FF to the room clear byte.
13:E9CA   8   8   INC $1F36         ; Increment the adjacent progression counter.
13:E9CD   8   8   BRA $13:E9D8      ; Both paths remove the body.
```

### 13:E9CF

Apply rematch completion writes.

```asm
; Source    M   X   Instruction       Interpretation
13:E9CF   8   8   JSL $04D8E1       ; Invoke shared rematch processing.
13:E9D3   8   8   LDA #$04
13:E9D5   8   8   TSB $1FDA         ; Set bit 2 of $1FDA.
```

### 13:E9D8

Finish cleanup.

```asm
; Source    M   X   Instruction       Interpretation
13:E9D8   8   8   JML $02D928       ; Transfer to common removal.
```

### 13:E9DC

Allocate up to two paired shots.

```asm
; Source    M   X   Instruction       Interpretation
13:E9DC   8   8   REP #$10          ; Widen X for slot addresses.
13:E9DE   8  16   JSL $02D8DE       ; Attempt the first slot.
13:E9E2   8  16   BNE $13:EA1E      ; A failure skips the entire pair.
13:E9E4   8  16   JSR $EA21         ; Initialize the first child.
13:E9E7   8  16   LDA #$04
13:E9E9   8  16   STA $000B,X       ; Store subtype 4.
13:E9EC   8  16   STZ $0036,X       ; Set the first member index to zero.
13:E9EF   8  16   JSL $02D8DE       ; Search again only after the first child was activated.
13:E9F3   8  16   BNE $13:EA1E      ; Keep the first child on a second failure.
13:E9F5   8  16   JSR $EA21         ; Initialize the second child.
13:E9F8   8  16   LDA #$04
13:E9FA   8  16   STA $000B,X       ; Reuse subtype 4.
13:E9FD   8  16   LDA #$01
13:E9FF   8  16   STA $0036,X       ; Set the second member index to one.
13:EA02   8  16   BRA $13:EA1E      ; Use the common width-restoring return.
```

### 13:EA04

Replace the common projectile offset for the single shot.

```asm
; Source    M   X   Instruction       Interpretation
13:EA04   8   8   REP #$10
13:EA06   8  16   JSL $02D8DE       ; Search for one child slot.
13:EA0A   8  16   BNE $13:EA1E      ; Failure exits without touching a child.
13:EA0C   8  16   JSR $EA21         ; Build the same initial child used for the pair.
13:EA0F   8  16   STZ $000B,X       ; Clear the subtype.
13:EA12   8  16   REP #$20          ; Widen A for the integer positions.
13:EA14  16  16   LDA $05
13:EA16  16  16   STA $0005,X       ; Overwrite the temporary X offset with body X.
13:EA19  16  16   LDA $08
13:EA1B  16  16   STA $0008,X       ; Overwrite the temporary Y offset with body Y.
```

### 13:EA1E

Return to either attack handler.

```asm
; Source    M   X   Instruction       Interpretation
13:EA1E  16  16   SEP #$30          ; Single success enters with 16-bit A. Paired and failure paths enter with 8-bit A. All enter with wide X. SEP normalizes both registers.
13:EA20   8   8   RTS
```

### 13:EA21

Initialize a child using the body direct page and slot X.

```asm
; Source    M   X   Instruction       Interpretation
13:EA21   8  16   REP #$10
13:EA23   8  16   INC $0000,X       ; Activate the selected slot.
13:EA26   8  16   LDA #$23
13:EA28   8  16   STA $000A,X       ; Set projectile ID $23.
13:EA2B   8  16   LDA $11
13:EA2D   8  16   ORA $38
13:EA2F   8  16   CLC
13:EA30   8  16   ADC #$02
13:EA32   8  16   STA $0011,X       ; Set attributes to the body byte OR its base mask, then add two.
13:EA35   8  16   LDA $18
13:EA37   8  16   STA $0018,X       ; Copy the body byte at +$18.
13:EA3A   8  16   LDA $16
13:EA3C   8  16   INC A
13:EA3D   8  16   STA $0016,X       ; Set the child assembly to the body assembly plus one.
13:EA40   8  16   REP #$20          ; Widen A for positioning.
13:EA42  16  16   LDA $11
13:EA44  16  16   BIT #$0040
13:EA47  16  16   BEQ $13:EA4E      ; Clear facing bit 6 selects negative 32.
13:EA49  16  16   LDA #$0020
13:EA4C  16  16   BRA $13:EA51      ; With bit 6 set, use positive 32.
```

### 13:EA4E

Select the left-facing offset.

```asm
; Source    M   X   Instruction       Interpretation
13:EA4E  16  16   LDA #$FFE0        ; Signed word $FFE0 is minus 32.
```

### 13:EA51

Finish integer coordinates and the parent link.

```asm
; Source    M   X   Instruction       Interpretation
13:EA51  16  16   CLC
13:EA52  16  16   ADC $05
13:EA54  16  16   STA $0005,X       ; Add the facing offset to integer X without writing the child fraction.
13:EA57  16  16   LDA $08
13:EA59  16  16   SEC
13:EA5A  16  16   SBC #$0026
13:EA5D  16  16   STA $0008,X       ; Place the child 38 pixels above integer body Y.
13:EA60  16  16   TDC               ; Read the active direct-page register.
13:EA61  16  16   STA $0038,X       ; Store the full parent slot address at child +$38.
13:EA64  16  16   SEP #$20          ; Restore byte A. X remains wide for the caller.
13:EA66   8  16   RTS
```

## Sources

- `docs/bosses/review/X3-ToxicSeahorse.md`
- `docs/bosses/review/toxic-seahorse/Contact.md`
- `docs/bosses/review/toxic-seahorse/Palette.md`
- `docs/bosses/review/toxic-seahorse/Projectile.md`
- `XSharp.Bosses.X3/Controllers/ToxicSeahorseControl.cs`
- `XSharp.Tests/X3ToxicSeahorseControlTests.cs`

## Open questions

- The managed Jump method checks descent only in an else-if after wall contact. At $13:E72A the native wall branch instead rejoins $13:E73F. If +$2F is 1 and the first downward step reports a side and no floor, the native branch clears horizontal speed and selects animation 5 on that step. JumpWaitsForThePreviousMarkerThenIntegratesGravityBeforeDisplacement applies wall contact only after animation 5. An adjacent test can inject Contact = 1 immediately after Active() plus 9 + 28 advances, and compare a combined floor and side. This is a static discrepancy. Reachability in a real room and visible timing have not been measured.
- Absolute loads at $ECEA and the initializer's $E28E record use the prior study's DBR = $06 assumption. Their local bytes match the managed columns and the event record. This pass does not trace the engine's DBR setup or caller selection of modes $06, $08 and $0A.
- Room, collision, palette, shared defeat and weapon callbacks remain external dependencies. No emulator trace, gameplay test, controller edit or whole-scene equivalence claim is part of this review.
