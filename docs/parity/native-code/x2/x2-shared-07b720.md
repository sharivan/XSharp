# X2 — Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection

Entry `$07:B720` at file offset `$03B720` in the unheadered image. X2 USA. D selects type 3 ID $1D and DBR=$06. The actor wrapper at $00:D211 copies integer X and Y to +$22 and +$24 and clears the display sign before each byte-width dispatch. Offsets two and six use distinct copies of a common windup. Both face the player and wait for two program markers. Hide then counts down while sheltered and spends a draw only for a nonzero weapon-allocation pulse with time left. Rise instead selects a vertical movement budget of 16..47 visits. The previously listed $07:B84B dispatch decision still moves on its expiry turn.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1D at D | +$02 | 1 | Action offset reset to idle after hide. | `07:B799` |
| Type 3 ID $1D at D | +$03 | 1 | Even phase shared by hide and rise. | `07:B720`, `07:B731`, `07:B742`, `07:B766`, `07:B79B`, `07:B7EE`, `07:B7FF`, `07:B823` |
| Type 3 ID $1D at D | +$0F | 1 | Bit seven signals each transition. | `07:B73C`, `07:B760`, `07:B795`, `07:B7F9`, `07:B81D` |
| Type 3 ID $1D at D | +$16 | 1 | Shell group. | `07:B74A`, `07:B807` |
| Type 3 ID $1D at D | +$18 | 1 | Selector cleared before requesting the source list. | `07:B752`, `07:B80F` |
| Type 3 ID $1D at D | +$1C | 2 | Upward speed in signed 8.8 units. | `07:B837` |
| Type 3 ID $1D at D | +$33 | 1 | Hide countdown or movement budget. | `07:B76A`, `07:B771`, `07:B78D`, `07:B792`, `07:B82E` |
| Type 3 ID $1D at D | +$3A | 1 | Bit six suppresses body contact while sheltered. | `07:B746`, `07:B803` |
| Type 3 ID $1D at D | +$3E | 2 | Rotation and volley overlay cleared before rising. | `07:B832` |
| Low WRAM | $1F1E | 1 | Nonzero weapon-allocation pulse. | `07:B780` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B6A8` | `20 B7` | `07` | `07:B720` | `07:B5E5` | Combat offset $02 selects hide. |
| `07:B725` | `2F B7` | `07` | `07:B72F` | `07:B722` | Hide offset $00. |
| `07:B727` | `3C B7` | `07` | `07:B73C` | `07:B722` | Hide offset $02. |
| `07:B729` | `60 B7` | `07` | `07:B760` | `07:B722` | Hide offset $04. |
| `07:B72B` | `71 B7` | `07` | `07:B771` | `07:B722` | Hide offset $06. |
| `07:B72D` | `95 B7` | `07` | `07:B795` | `07:B722` | Hide offset $08. |
| `07:B7E4` | `EC B7` | `07` | `07:B7EC` | `07:B7E1` | Rise offset $00. |
| `07:B7E6` | `F9 B7` | `07` | `07:B7F9` | `07:B7E1` | Rise offset $02. |
| `07:B7E8` | `1D B8` | `07` | `07:B81D` | `07:B7E1` | Rise offset $04. |
| `07:B736` | `90 C6 08` | encoded | `08:C690` | `07:B735` | Initialize animation seven. |
| `07:B73A` | `B4 BD` | `07` | `07:BDB4` | `07:B739` | Tail call unsigned facing toward the player. |
| `07:B74F` | `90 C6 08` | encoded | `08:C690` | `07:B74E` | Initialize its animation zero. |
| `07:B755` | `6F BE` | `07` | `07:BE6F` | `07:B754` | Point the reader at $05:A44B through +$31. |
| `07:B758` | `B8 C9 08` | encoded | `08:C9B8` | `07:B757` | Process the source list. |
| `07:B75C` | `73 C6 08` | encoded | `08:C673` | `07:B75B` | Advance the current program even on the switch. |
| `07:B7F3` | `90 C6 08` | encoded | `08:C690` | `07:B7F2` | Initialize animation seven. |
| `07:B7F7` | `B4 BD` | `07` | `07:BDB4` | `07:B7F6` | Tail call unsigned facing toward the player. |
| `07:B80C` | `90 C6 08` | encoded | `08:C690` | `07:B80B` | Initialize its animation zero. |
| `07:B812` | `6F BE` | `07` | `07:BE6F` | `07:B811` | Point the reader at $05:A44B through +$31. |
| `07:B815` | `B8 C9 08` | encoded | `08:C9B8` | `07:B814` | Process the source list. |
| `07:B819` | `73 C6 08` | encoded | `08:C673` | `07:B818` | Advance the current program even on the switch. |
| `07:B76D` | `73 C6 08` | encoded | `08:C673` | `07:B76C` | Advance even after loading the timer. |
| `07:B786` | `42 CB 08` | encoded | `08:CB42` | `07:B785` | Read one byte from the shared generator. |
| `07:B79E` | `73 C6 08` | encoded | `08:C673` | `07:B79D` | Advance the program even on return to idle. |
| `07:B826` | `42 CB 08` | encoded | `08:CB42` | `07:B825` | Draw the ascent count. |
| `07:B83E` | `90 C6 08` | encoded | `08:C690` | `07:B83D` | Initialize shell animation one. |
| `07:B842` | `B8 C9 08` | encoded | `08:C9B8` | `07:B841` | Submit the source list and return without moving. |
| `07:B847` | `73 C6 08` | encoded | `08:C673` | `07:B846` | Advance once before returning. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B5E5

Connect the reviewed action word to the existing combat dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
07:B5E5   8   8   JSR ($B6A6,X)     ; X holds the even action byte. The body returns to the common contact pass.
```

### 07:B720

Select one of the five hide phases.

```asm
; Source    M   X   Instruction       Interpretation
07:B720   8   8   LDX $03           ; Load the even local phase.
07:B722   8   8   JMP ($B725,X)     ; Jump through the five-word table.
```

### 07:B7E1

Link the remaining rise words to the established dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
07:B7E1   8   8   JMP ($B7E4,X)     ; Offset six and its ascent are covered in x2-crystal-snail.
```

### 07:B72F

Hide starts the body windup.

```asm
; Source    M   X   Instruction       Interpretation
07:B72F   8   8   LDA #$02
07:B731   8   8   STA $03           ; Set offset two.
07:B733   8   8   LDA #$07
07:B735   8   8   JSL $08C690       ; Initialize animation seven.
07:B739   8   8   JMP $BDB4         ; Tail call unsigned facing toward the player.
```

### 07:B73C

Hide enters the protected shell animation.

```asm
; Source    M   X   Instruction       Interpretation
07:B73C   8   8   LDA $0F           ; Read the program marker sign.
07:B73E   8   8   BPL $07:B75B      ; A nonterminal visit only advances the program.
07:B740   8   8   LDA #$04
07:B742   8   8   STA $03           ; Select phase four.
07:B744   8   8   LDA #$40
07:B746   8   8   TSB $3A           ; Set shelter bit six before the common contact pass.
07:B748   8   8   LDA #$2F
07:B74A   8   8   STA $16           ; Select group $2F.
07:B74C   8   8   LDA #$00
07:B74E   8   8   JSL $08C690       ; Initialize its animation zero.
07:B752   8   8   STZ $18           ; Clear the selector before loading the source list.
07:B754   8   8   JSR $BE6F         ; Point the reader at $05:A44B through +$31.
07:B757   8   8   JSL $08C9B8       ; Process the source list.
07:B75B   8   8   JSL $08C673       ; Advance the current program even on the switch.
07:B75F   8   8   RTS
```

### 07:B7EC

Rise starts the body windup.

```asm
; Source    M   X   Instruction       Interpretation
07:B7EC   8   8   LDA #$02
07:B7EE   8   8   STA $03           ; Set offset two.
07:B7F0   8   8   LDA #$07
07:B7F2   8   8   JSL $08C690       ; Initialize animation seven.
07:B7F6   8   8   JMP $BDB4         ; Tail call unsigned facing toward the player.
```

### 07:B7F9

Rise enters the protected shell animation.

```asm
; Source    M   X   Instruction       Interpretation
07:B7F9   8   8   LDA $0F           ; Read the program marker sign.
07:B7FB   8   8   BPL $07:B818      ; A nonterminal visit only advances the program.
07:B7FD   8   8   LDA #$04
07:B7FF   8   8   STA $03           ; Select phase four.
07:B801   8   8   LDA #$40
07:B803   8   8   TSB $3A           ; Set shelter bit six before the common contact pass.
07:B805   8   8   LDA #$2F
07:B807   8   8   STA $16           ; Select group $2F.
07:B809   8   8   LDA #$00
07:B80B   8   8   JSL $08C690       ; Initialize its animation zero.
07:B80F   8   8   STZ $18           ; Clear the selector before loading the source list.
07:B811   8   8   JSR $BE6F         ; Point the reader at $05:A44B through +$31.
07:B814   8   8   JSL $08C9B8       ; Process the source list.
07:B818   8   8   JSL $08C673       ; Advance the current program even on the switch.
07:B81C   8   8   RTS
```

### 07:B760

Initialize the hide duration on the second marker.

```asm
; Source    M   X   Instruction       Interpretation
07:B760   8   8   LDA $0F           ; Test the sign marker.
07:B762   8   8   BPL $07:B76C      ; Advance alone while clear.
07:B764   8   8   LDA #$06
07:B766   8   8   STA $03           ; Select the timed phase.
07:B768   8   8   LDA #$1E
07:B76A   8   8   STA $33           ; Load 30 before the first counted visit.
07:B76C   8   8   JSL $08C673       ; Advance even after loading the timer.
07:B770   8   8   RTS
```

### 07:B771

Consume a count before considering another pulse.

```asm
; Source    M   X   Instruction       Interpretation
07:B771   8   8   DEC $33           ; Decrement modulo 256.
07:B773   8   8   BNE $07:B780      ; Only nonzero counts consult $1F1E. Zero falls through to the opening path in x2-shared-07be83.
```

### 07:B780

Extend the count or leave cover early.

```asm
; Source    M   X   Instruction       Interpretation
07:B780   8   8   LDA $1F1E         ; Read the current weapon-allocation pulse.
07:B783   8   8   BEQ $07:B794      ; A zero pulse returns without drawing.
07:B785   8   8   JSL $08CB42       ; Read one byte from the shared generator.
07:B789   8   8   AND #$07          ; Select three bits.
07:B78B   8   8   BEQ $07:B775      ; Zero enters the standard opening transition.
07:B78D   8   8   LDA $33           ; Otherwise extend the already decremented count.
07:B78F   8   8   CLC
07:B790   8   8   ADC #$1E          ; Add 30 with carry clear.
07:B792   8   8   STA $33           ; Wrap as a byte even when the result is zero.
07:B794   8   8   RTS
```

### 07:B795

Return to idle after opening.

```asm
; Source    M   X   Instruction       Interpretation
07:B795   8   8   LDA $0F           ; Read the marker sign.
07:B797   8   8   BPL $07:B79D      ; Keep waiting if clear.
07:B799   8   8   STZ $02           ; Set idle.
07:B79B   8   8   STZ $03           ; Clear local phase.
07:B79D   8   8   JSL $08C673       ; Advance the program even on return to idle.
07:B7A1   8   8   RTS
```

### 07:B81D

Choose a vertical ascent instead of a timed hide.

```asm
; Source    M   X   Instruction       Interpretation
07:B81D   8   8   LDA $0F           ; Read the shell marker.
07:B81F   8   8   BPL $07:B846      ; Without it, advance only.
07:B821   8   8   LDA #$06
07:B823   8   8   STA $03           ; Enter the movement phase.
07:B825   8   8   JSL $08CB42       ; Draw the ascent count.
07:B829   8   8   AND #$1F          ; Select the low five bits.
07:B82B   8   8   CLC
07:B82C   8   8   ADC #$10          ; Add sixteen.
07:B82E   8   8   STA $33           ; Store the 16..47 movement visits.
07:B830   8   8   REP #$20          ; Widen A.
07:B832  16   8   STZ $3E           ; Clear both rate and volley counter.
07:B834  16   8   LDA #$0400
07:B837  16   8   STA $1C           ; Set upward speed four pixels.
07:B839  16   8   SEP #$20          ; Restore byte A.
07:B83B   8   8   LDA #$01
07:B83D   8   8   JSL $08C690       ; Initialize shell animation one.
07:B841   8   8   JSL $08C9B8       ; Submit the source list and return without moving.
07:B845   8   8   RTS
```

### 07:B846

Continue waiting for the rise marker.

```asm
; Source    M   X   Instruction       Interpretation
07:B846   8   8   JSL $08C673       ; Advance once before returning.
07:B84A   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-07bd72.md`
- `docs/parity/native-code/x2/x2-shared-07bd97.md`
- `docs/parity/native-code/x2/x2-shared-07bdb4.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-shared-07be83.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `docs/bosses/encounters/X2-CrystalSnail.md`
- `docs/bosses/review/X2-CrystalSnail.md`
- `docs/bosses/review/crystal-snail/README.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `docs/bosses/review/crystal-snail/Shell.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailContact.cs`
- `XSharp.Tests/X2CrystalSnailContactTests.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailTerrain.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `XSharp.Tests/X2CrystalSnailTerrainTests.cs`
- `XSharp.Tests/X2CrystalSnailControlTests.cs`
- `docs/parity/native-code/x2/x2-pool-fa37-0b.md`
- `docs/parity/native-code/x2/x2-pool-fa37-0c.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-code/x2/x2-shared-07c021.md`
- `docs/bosses/review/crystal-snail/Projectiles.md`
- `XSharp.Bosses.X2/CrystalSnailShot.cs`
- `docs/parity/native-code/x2/x2-buster-storage.md`
- `docs/parity/native-code/x2/x2-shared-07be9b.md`
- `tools/parity/test_x2_bank07_snail_actions.py`

## Open questions

- hide_samples uses the first exposed idle of stage six, HP 32, body (5584,681+76/256), player (5424,687) facing left. The first ground-stock path at $08:A7FD receives a supplied marker and stock one at t1, two at t32, one at t33. Clear $1F1E before the player section just as $00:CE8F does, then run the actual allocator and initializer. $08:B06B publishes weapon ID plus one. The $00:CEAB weapon-to-boss pass sees 2,4,2 on those visits. A directed full pool of nine nonzero word headers prevents the pulse. No artificial weapon header is dispatched. Input and stock acquisition are outside this test.
- Seeds one, one and eight give the same low draw bytes at those three requests. The reactive action at t1 still consumes one idle count, leaving 29. At t2 it faces the player, t11 sets shelter and t31 loads 30. The t32 pulse leaves 59 after decrement and extension. On t33 a zero low triple ends hiding with 58 still stored. Idle returns t61 and reloads its own 30 at t62. Direct controls show that one expires before any draw and that 227 decrements to 226 then adds 30 modulo 256. The resulting zero counts to 255 next time.
- For the rise trace, seed one, HP nine and a forced-rush latch of eight through t1, then clear. At t31 the body chooses 17 and Y stays 681. At t48 it reaches Y=613 and selects slow time. Low bytes of old counts 256 and 512 also allow it, 257 blocks it and the rejoin bit overrides that test. With the same generator the second draw selects 61 at t81. The three part calls at t142 request 5,3,4 in order. The effect command at t189 precedes projectile $0C and fall begins with 599 left. The odd clock sets both $1F24 and $1F25. Two further transitions clear then set them. This harness logs the Cx4 output transfer selectors without emulating device data or rendering.
- CrystalSnailControl.Choose, Retreat and SpinAttack agree on these phase and timer controls. CrystalSnail.OnThink derives its weapon pulse from managed entities and frame ages. Matching the three synthetic ground-stock inputs does not establish equivalent pulse lifetimes for other weapon producers or across load boundaries.
