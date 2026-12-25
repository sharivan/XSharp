# X1 — Gulpfer capture, escape and bubble ownership

X1 USA 1.0, SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. Regular ID $1D uses six phase words. A successful mouth test sets a lock, then an animation marker changes the player state and weapon routing. The native marker path does not copy the fish position on that update. The copy occurs after movement on the next swallowed dispatch. X1GulpferControl.Advance instead calls PlaceCapturedPlayer with IntegerOrigin immediately at the marker. Native hidden-shot handling also requires a free weapon slot. The source programs and the C# integration were reviewed statically.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Gulpfer direct page | +$01 | 1 | Even phase byte offset. Setup, drift, open, roam, swallowed and death occupy zero through ten. | `82:A33E`, `82:827F`, `82:A72D`, `82:A43F`, `82:A516`, `82:A6F7` |
| Gulpfer direct page | +$02 | 1 | State-local byte. A nonzero latch for drift and roaming, or an even offset 0, 2 or 4 for mouth and struggle tables. | `82:A3E7`, `82:A422`, `82:A4DD`, `82:A58C`, `82:A619`, `82:A682` |
| Gulpfer direct page | +$03 | 1 | Stationary bubble lifetime flag, read indirectly by its child. | `82:A731`, `82:A445`, `82:A4DF`, `82:A36C`, `82:EEA6` |
| Gulpfer direct page | +$05 | 2 | Integer X in pixels. Anchor comparison treats it as unsigned. The patrol post-test reads the sign bit. | `82:A3DC`, `82:A79B`, `82:A5F0`, `82:A5FC` |
| Gulpfer direct page | +$08 | 2 | Integer Y in pixels copied without replacing the player fraction. | `82:A601`, `82:A603` |
| Gulpfer direct page | +$0F | 1 | Animation marker. Bit seven triggers capture completion, struggle transitions and death completion. | `82:A510`, `82:A66A`, `82:A67E`, `82:A68F` |
| Gulpfer direct page | +$11 | 1 | Bit six denotes right facing. Bits one through three are restored from the cached mask before phase execution. | `82:A33C`, `82:A3F6`, `82:A568`, `82:A5F8`, `82:A7C5` |
| Gulpfer direct page | +$1A | 2 | Signed 8.8 horizontal speed, positive rightward. | `82:A406`, `82:A579`, `82:A5DE`, `82:A7CF` |
| Gulpfer direct page | +$1C | 2 | Signed 8.8 upward speed. A negative high byte bypasses the surface probe. | `82:A588`, `82:A591`, `82:A593` |
| Gulpfer direct page | +$20 | 2 | Bank $86 descriptor address. Ordinary $CB2E, temporary mouth $CB38 and swallowed $CB3C. | `82:A3DA`, `82:A4C0`, `82:A4CE`, `82:A533` |
| Gulpfer direct page | +$27 | 1 | Low seven HP bits. Starts at ten. Struggle damage writes $80 on lethal subtraction. | `82:A3CF`, `82:A364`, `82:A6EB`, `82:A6F3` |
| Gulpfer direct page | +$28 | 1 | Weapon response row three. Twice the row indexes relative words. | `82:8283`, `84:9E1E`, `84:9E23` |
| Gulpfer direct page | +$2B | 1 | Terrain contacts. Any nonzero value ends a roaming segment. Bits zero and one affect patrol facing. | `82:A5B1`, `82:A5EA`, `82:A5EC` |
| Gulpfer direct page | +$31 | 2 | Initial integer X anchor. Both outward thresholds include distance 128. | `82:A3DE`, `82:A79E`, `82:A7A2`, `82:A7B4` |
| Gulpfer direct page | +$33 | 1 | Countdown. 30 for drift or roam, 180 for open or periodic damage. | `82:A40C`, `82:A433`, `82:A553`, `82:A52C`, `82:A608` |
| Gulpfer direct page | +$34 | 1 | Roaming attempt counter. Incremented before the threshold check and again when a segment starts. | `82:A443`, `82:A53C`, `82:A54F` |
| Gulpfer direct page | +$35 | 1 | Saved 32-sector bearing for the full suction vector. | `82:A483`, `82:A4A7`, `82:A507`, `82:A6A4` |
| Gulpfer direct page | +$37 | 4 | Two saved player velocity words. Horizontal is restored verbatim, downward vertical is canceled. | `82:A6AE`, `82:A6B3`, `82:A6D5`, `82:A6DF` |
| Gulpfer direct page | +$3B | 1 | Body owns the global capture lock. | `82:A4D9`, `82:A384`, `82:A70F`, `82:A716` |
| Gulpfer direct page | +$3C | 1 | Cached status mask $0E. | `82:A3CB`, `82:A33A` |
| Gulpfer direct page | +$3D | 1 | Swallowed latch gates temporary weapon requests and player visibility restoration. | `82:A523`, `82:A34D`, `82:A394`, `82:A724` |
| Gulpfer direct page | +$3E | 1 | Pending restoration after player state suspension. | `82:A4F2`, `82:A51E`, `82:A37A`, `82:A705` |
| Bubble direct page | +$0B | 1 | Zero stays anchored, one rises. Also selects the initial script. | `82:A73C`, `82:A76E`, `82:EE7F`, `82:EE85` |
| Bubble direct page | +$0C | 2 | Parent WRAM address captured through TDC. Anchored updates read parent +$03 without a generation check. | `82:A758`, `82:A793`, `82:EEA4`, `82:EEA6` |
| Low WRAM mirror | $1F0D | 1 | Hidden weapon request. Only a nonzero request while the body latch is set reaches the temporary allocator. | `82:A351`, `82:A354`, `84:9DD3` |
| Low WRAM mirror | $0BE3 | 1 | Pressed logical jump in bit seven for the ready and directional states. | `82:A629`, `82:A655` |
| Low WRAM mirror | $0BDF | 1 | Held direction mask $03. | `82:A63E`, `82:A66E` |
| ROM bank $86 | $EE37 | 128 | 32 pairs of signed little-endian words with stride four, horizontal followed by upward. Roaming uses arithmetic quarters, suction uses negated full values. | `82:A56C`, `82:A57B`, `82:A6B5`, `82:A6BF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F92D` | `58 FA` | `80` | `80:FA58` | `80:D55A` | Regular ID $1D doubled into the body table. |
| `80:F3FD` | `C2 F4` | `80` | `80:F4C2` | `80:D36F` | Small effect $17 doubled into the effect table. |
| `82:A3A1` | `AD A3` | `82` | `82:A3AD` | `82:A340` | Program bank $82 entry at byte offset 0. Initialize the body and its private flags. |
| `82:A3A3` | `E3 A3` | `82` | `82:A3E3` | `82:A340` | Program bank $82 entry at byte offset 2. Start a 30-update drift. |
| `82:A3A5` | `22 A4` | `82` | `82:A422` | `82:A340` | Program bank $82 entry at byte offset 4. Open-mouth dispatch. |
| `82:A3A7` | `38 A5` | `82` | `82:A538` | `82:A340` | Program bank $82 entry at byte offset 6. Check for reopening before a roaming segment. |
| `82:A3A9` | `C4 A5` | `82` | `82:A5C4` | `82:A340` | Program bank $82 entry at byte offset 8. Swallowed patrol begins with an anchor test. |
| `82:A3AB` | `8B A6` | `82` | `82:A68B` | `82:A340` | Program bank $82 entry at byte offset 10. Own death animation. |
| `82:A427` | `2D A4` | `82` | `82:A42D` | `82:A424` | Program bank $82 entry at byte offset 0. Open and count down before eligibility checks. |
| `82:A429` | `35 A4` | `82` | `82:A435` | `82:A424` | Program bank $82 entry at byte offset 2. Open and count down before eligibility checks. |
| `82:A42B` | `FE A4` | `82` | `82:A4FE` | `82:A424` | Program bank $82 entry at byte offset 4. Finish the pull on the script marker. |
| `82:A61E` | `24 A6` | `82` | `82:A624` | `82:A61B` | Program bank $82 entry at byte offset 0. Ready struggle gives a new jump priority. |
| `82:A620` | `50 A6` | `82` | `82:A650` | `82:A61B` | Program bank $82 entry at byte offset 2. Directional struggle accepts a jump before the end marker. |
| `82:A622` | `7E A6` | `82` | `82:A67E` | `82:A61B` | Program bank $82 entry at byte offset 4. Ignore further jump presses during recovery. |
| `82:EE67` | `6D EE` | `82` | `82:EE6D` | `82:EE64` | Program bank $82 entry at byte offset 0. Initialize from the effect subtype. |
| `82:EE69` | `A2 EE` | `82` | `82:EEA2` | `82:EE64` | Program bank $82 entry at byte offset 2. Anchored lifetime is one indirect byte test. |
| `82:EE6B` | `B9 EE` | `82` | `82:EEB9` | `82:EE64` | Program bank $82 entry at byte offset 4. Rising lifetime uses water and visibility. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Dispatch the active slot. |
| `80:FA59` | `3A A3 82` | encoded | `82:A33A` | `80:FA58` | Call the Gulpfer handler with D still pointing at the regular actor. |
| `82:A34A` | `87 83 82` | encoded | `82:8387` | `82:A349` | Retire through the regular slot release path. |
| `82:A357` | `C8 9D 84` | encoded | `84:9DC8` | `82:A356` | Try a temporary player-weapon slot. |
| `82:A3AE` | `7D 82 82` | encoded | `82:827D` | `82:A3AD` | Establish the first motion phase and receiver. |
| `82:A41B` | `2B A7` | `82` | `82:A72B` | `82:A41A` | Start the anchored effect path. |
| `82:A45B` | `F9 A4` | `82` | `82:A4F9` | `82:A45A` | Fall back to ordinary body contact. |
| `82:A475` | `F9 A4` | `82` | `82:A4F9` | `82:A474` | Wrong facing takes ordinary contact. |
| `82:A4B1` | `A1 A6` | `82` | `82:A6A1` | `82:A4B0` | Apply the full negated vector. |
| `82:A4B6` | `A1 A6` | `82` | `82:A6A1` | `82:A4B5` | Same vector routine as the grounded case. |
| `82:A4EA` | `5E A7` | `82` | `82:A75E` | `82:A4E9` | Try a rising bubble. |
| `82:A50A` | `A1 A6` | `82` | `82:A6A1` | `82:A509` | Pull again without repeating the cone gate. |
| `82:A54C` | `2B A7` | `82` | `82:A72B` | `82:A54B` | An odd result requests another open interval. |
| `82:A58F` | `99 A7` | `82` | `82:A799` | `82:A58E` | Apply the horizontal anchor rule. |
| `82:A5C9` | `99 A7` | `82` | `82:A799` | `82:A5C8` | Reverse at an outward bound before selecting the patrol speed. |
| `82:A612` | `25 9F 84` | encoded | `84:9F25` | `82:A611` | Apply captured-player damage. |
| `82:A63B` | `E4 A6` | `82` | `82:A6E4` | `82:A63A` | Subtract two body HP. |
| `82:A667` | `E4 A6` | `82` | `82:A6E4` | `82:A666` | Debit two body HP immediately. |
| `82:A694` | `87 83 82` | encoded | `82:8387` | `82:A693` | Release the regular slot first. The helper returns with 16-bit indexes. |
| `82:A69E` | `5E A7` | `82` | `82:A75E` | `82:A69D` | Try a rising bubble at the retained integer position. The allocator normalizes widths on this and the mouth call. |
| `82:A734` | `D3 82 82` | encoded | `82:82D3` | `82:A733` | Search the 32-byte effect pool and return X16. |
| `82:A75F` | `D3 82 82` | encoded | `82:82D3` | `82:A75E` | Mouth entry is M8/X8 and death entry M8/X16. The first allocator instruction forces both to 16 bits. |
| `80:F4C3` | `62 EE 82` | encoded | `82:EE62` | `80:F4C2` | Long-call the bubble controller. |
| `82:EEAE` | `98 83 82` | encoded | `82:8398` | `82:EEAD` | Clear the effect slot when the latch drops. |
| `82:EEBE` | `D9 EE` | `82` | `82:EED9` | `82:EEBD` | Probe the raw terrain code. |
| `82:EED6` | `98 83 82` | encoded | `82:8398` | `82:EED5` | Release the small-effect record. |
| `84:9DCE` | `3E 83 82` | encoded | `82:833E` | `84:9DCD` | Search the player weapon pool. |
| `84:9DFD` | `10 9E 84` | encoded | `84:9E10` | `84:9DFC` | Dispatch weapon damage with X addressing the temporary record. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Regular actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Set D to the current slot, initially $0E68.
80:D506  16   8   SEP #$30          ; Force byte accumulator and byte indexes.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive entries.
80:D50C   8   8   JSR $D546         ; Dispatch the active slot.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance 64 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop before $1228, giving fifteen slots.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Select the regular actor.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the old integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save the old integer Y.
80:D550  16   8   SEP #$20          ; Restore byte A.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear status bit seven.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Double ID $1D for the word at $80:F92D.
```

### 80:FA58

Body wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:FA58   8   8   JSL $82A33A       ; Call the Gulpfer handler with D still pointing at the regular actor.
80:FA5C   8   8   RTS
```

### 82:A33A

Run one phase, then test the camera margin.

```asm
; Source    M   X   Instruction       Interpretation
82:A33A   8   8   LDA $3C
82:A33C   8   8   TSB $11           ; Restore cached bits 1 through 3.
82:A33E   8   8   LDX $01           ; Phase is already a byte displacement.
82:A340   8   8   JSR ($A3A1,X)     ; Select one of six words at offsets zero through ten, step two.
82:A343   8   8   JSL $82806E       ; Compare the updated body to the camera.
82:A347   8   8   BCC $82:A34D      ; Carry clear admits weapon handling.
82:A349   8   8   JML $828387       ; Retire through the regular slot release path.
```

### 82:A34D

Choose hidden weapon handling.

```asm
; Source    M   X   Instruction       Interpretation
82:A34D   8   8   LDA $3D
82:A34F   8   8   BEQ $82:A35C      ; No swallowed latch selects ordinary collision.
82:A351   8   8   LDA $1F0D
82:A354   8   8   BEQ $82:A35C      ; A zero request also selects ordinary collision.
82:A356   8   8   JSL $849DC8       ; Try a temporary player-weapon slot.
82:A35A   8   8   BRA $82:A362      ; Continue to HP inspection even when the temporary allocation failed.
```

### 82:A35C

Ordinary weapon result and lethal cleanup.

```asm
; Source    M   X   Instruction       Interpretation
82:A35C   8   8   JSL $849B43       ; Test existing weapons.
82:A360   8   8   BEQ $82:A39D      ; Zero bypasses the HP check and hit flash.
82:A362   8   8   LDA $27
82:A364   8   8   AND #$7F          ; Ignore bit seven of the HP byte.
82:A366   8   8   BNE $82:A399      ; A survivor only clears display bits.
82:A368   8   8   LDA #$0A
82:A36A   8   8   STA $01           ; Enter phase ten.
82:A36C   8   8   STZ $03           ; Stop the anchored effect.
82:A36E   8   8   LDA #$07
82:A370   8   8   JSL $848F07       ; Select death script seven.
82:A374   8   8   LDA #$23
82:A376   8   8   JSL $8088A2       ; Request the body death sound.
82:A37A   8   8   LDA $3E
82:A37C   8   8   BEQ $82:A384      ; Only a pending suspension requires restoration.
82:A37E   8   8   JSL $849FAD       ; Restore player state and consume its random draw.
82:A382   8   8   STZ $3E           ; Clear the pending flag.
82:A384   8   8   LDA $3B
82:A386   8   8   BEQ $82:A38B      ; Skip unlock if the body has no lock.
82:A388   8   8   STZ $0BD8         ; Clear the global lock. This weapon path leaves local +$3B unchanged.
82:A38B   8   8   LDA $3D
82:A38D   8   8   BEQ $82:A399      ; Skip visibility restoration if the player was not swallowed.
82:A38F   8   8   LDA #$01
82:A391   8   8   STA $0BB6         ; Restore the player display byte.
82:A394   8   8   STZ $3D           ; Clear the swallowed latch.
82:A396   8   8   STZ $0BE5         ; Clear the hidden weapon mode.
82:A399   8   8   LDA #$0E
82:A39B   8   8   TRB $11           ; Mask status bits one through three.
```

### 82:A39D

Common presentation tail.

```asm
; Source    M   X   Instruction       Interpretation
82:A39D   8   8   JML $8280B4       ; Transfer directly to the display service.
```

### 82:827D

Shared body initialization used here.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set phase two.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Set receiver row three.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Use twice (ID minus one) to read the metadata pair.
82:828D   8   8   STA $16           ; Store group ID.
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Cache the first runtime resource byte.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Take initial flags from the runtime lookup.
82:829F   8   8   STZ $30           ; Reset the hit gate.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear both velocity words and acceleration.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 82:A3AD

Initialize the body and its private flags.

```asm
; Source    M   X   Instruction       Interpretation
82:A3AD   8   8   JSL $82827D       ; Establish the first motion phase and receiver.
82:A3B1   8   8   LDA #$02
82:A3B3   8   8   STA $12           ; Set slot byte $12 to two.
82:A3B5   8   8   STZ $03           ; Clear effect ownership.
82:A3B7   8   8   STZ $3B           ; Clear lock ownership.
82:A3B9   8   8   STZ $3D           ; Clear swallowed state.
82:A3BB   8   8   STZ $3E           ; Clear pending state restoration.
82:A3BD   8   8   LDA #$00
82:A3BF   8   8   JSL $848F07       ; Select script zero.
82:A3C3   8   8   LDA #$FF
82:A3C5   8   8   STA $2F           ; Set byte $2F to $FF.
82:A3C7   8   8   LDA $11
82:A3C9   8   8   AND #$0E
82:A3CB   8   8   STA $3C           ; Save status mask $0E.
82:A3CD   8   8   LDA #$0A
82:A3CF   8   8   STA $27           ; Start at ten HP.
82:A3D1   8   8   LDA #$02
82:A3D3   8   8   STA $26           ; Contact damage is two.
82:A3D5   8   8   REP #$20
82:A3D7  16   8   LDA #$CB2E
82:A3DA  16   8   STA $20           ; Install ordinary descriptor $CB2E.
82:A3DC  16   8   LDA $05
82:A3DE  16   8   STA $31           ; Save the integer X anchor.
82:A3E0  16   8   SEP #$20
82:A3E2   8   8   RTS
```

### 82:A3E3

Start a 30-update drift.

```asm
; Source    M   X   Instruction       Interpretation
82:A3E3   8   8   LDA $02
82:A3E5   8   8   BNE $82:A40E      ; Subsequent updates skip initialization.
82:A3E7   8   8   INC $02           ; Mark the drift active.
82:A3E9   8   8   REP #$20
82:A3EB  16   8   LDA $0BAD
82:A3EE  16   8   CMP $05           ; Unsigned equality counts as player on the right.
82:A3F0  16   8   SEP #$20
82:A3F2   8   8   LDA #$00
82:A3F4   8   8   ROR A
82:A3F5   8   8   LSR A
82:A3F6   8   8   TSB $11           ; Shift comparison carry into bit six and set it without clearing other bits.
82:A3F8   8   8   AND #$40
82:A3FA   8   8   REP #$20
82:A3FC  16   8   BEQ $82:A403      ; Clear comparison result selects negative velocity.
82:A3FE  16   8   LDA #$0080
82:A401  16   8   BRA $82:A406      ; Keep positive $0080.
```

### 82:A403

Leftward drift.

```asm
; Source    M   X   Instruction       Interpretation
82:A403  16   8   LDA #$FF80        ; Use signed -128 subpixels.
```

### 82:A406

Drift and enter the first open interval.

```asm
; Source    M   X   Instruction       Interpretation
82:A406  16   8   STA $1A           ; Store signed 8.8 velocity.
82:A408  16   8   SEP #$20
82:A40A   8   8   LDA #$1E
82:A40C   8   8   STA $33           ; Initialize 30 updates.
82:A40E   8   8   JSL $82823E       ; Advance by half a pixel.
82:A412   8   8   JSL $848EEA       ; Advance the animation.
82:A416   8   8   DEC $33
82:A418   8   8   BNE $82:A41D      ; Wait until the decrement reaches zero.
82:A41A   8   8   JSR $A72B         ; Start the anchored effect path.
82:A41D   8   8   JSL $849B03       ; Perform ordinary contact even on this transition.
82:A421   8   8   RTS
```

### 82:A422

Open-mouth dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:A422   8   8   LDX $02
82:A424   8   8   JMP ($A427,X)     ; Use offsets zero, two and four directly.
```

### 82:A42D

Open and count down before eligibility checks.

```asm
; Source    M   X   Instruction       Interpretation
82:A42D   8   8   LDA #$02
82:A42F   8   8   STA $02           ; Select the waiting substate.
82:A431   8   8   LDA #$B4
82:A433   8   8   STA $33           ; Set 180 and fall through.
82:A435   8   8   JSL $848EEA       ; Advance the script.
82:A439   8   8   DEC $33
82:A43B   8   8   BNE $82:A448      ; Only a nonzero post-decrement count reaches the cone test.
82:A43D   8   8   LDA #$06
82:A43F   8   8   STA $01           ; Enter roaming.
82:A441   8   8   STZ $02           ; Clear the substate.
82:A443   8   8   STZ $34           ; Restart segment counting.
82:A445   8   8   STZ $03           ; Invalidate anchored bubbles.
82:A447   8   8   RTS
```

### 82:A448

Gate capture, otherwise use ordinary contact.

```asm
; Source    M   X   Instruction       Interpretation
82:A448   8   8   LDA $0BD8
82:A44B   8   8   ORA $1F0C
82:A44E   8   8   BNE $82:A45A      ; Either player lock or the global gate blocks suction.
82:A450   8   8   LDA $0BCF
82:A453   8   8   BEQ $82:A45A      ; The complete player HP byte must be nonzero.
82:A455   8   8   LDA $0BB6
82:A458   8   8   BNE $82:A45D      ; A nonzero player display byte permits the range test.
82:A45A   8   8   JMP $A4F9         ; Fall back to ordinary body contact.
```

### 82:A45D

Split on unsigned player X minus body X.

```asm
; Source    M   X   Instruction       Interpretation
82:A45D   8   8   REP #$20
82:A45F  16   8   LDA $0BAD
82:A462  16   8   SEC
82:A463  16   8   SBC $05
82:A465  16   8   BCC $82:A48E      ; Borrow goes to the left-hand test with M16.
82:A467  16   8   CMP #$0060
82:A46A  16   8   SEP #$20
82:A46C   8   8   BCS $82:A481      ; At 96 or greater carry stays set through the branch at $A481, rejecting the candidate.
82:A46E   8   8   LDA $11
82:A470   8   8   AND #$40
82:A472   8   8   BNE $82:A477      ; A right-hand target requires facing bit six.
82:A474   8   8   JMP $A4F9         ; Wrong facing takes ordinary contact.
```

### 82:A477

Require sector six through ten on the right.

```asm
; Source    M   X   Instruction       Interpretation
82:A477   8   8   JSL $84A07C       ; Compute the player bearing.
82:A47B   8   8   CMP #$06
82:A47D   8   8   BCC $82:A4F9      ; Reject sectors below six.
82:A47F   8   8   CMP #$0B
82:A481   8   8   BCS $82:A4F9      ; Reject eleven or above. The earlier distance branch also lands here with carry set.
82:A483   8   8   STA $35           ; Save the sector.
82:A485   8   8   LDA $0BD3
82:A488   8   8   AND #$04
82:A48A   8   8   BEQ $82:A4B5      ; Ground bit clear selects the second suction call site.
82:A48C   8   8   BRA $82:A4B0      ; Grounded and airborne paths both call the same routine.
```

### 82:A48E

Require displacement -96 through -1 and sectors 22 through 26 on the left.

```asm
; Source    M   X   Instruction       Interpretation
82:A48E  16   8   CMP #$FFA0        ; Compare the borrowed word to $FFA0, including the -96 boundary.
82:A491  16   8   SEP #$20
82:A493   8   8   BCC $82:A4F9      ; Smaller unsigned results fail.
82:A495   8   8   LDA $11
82:A497   8   8   AND #$40
82:A499   8   8   BNE $82:A4F9      ; Right-facing bodies fail.
82:A49B   8   8   JSL $84A07C       ; Compute the bearing.
82:A49F   8   8   CMP #$16
82:A4A1   8   8   BCC $82:A4F9      ; Reject below 22.
82:A4A3   8   8   CMP #$1B
82:A4A5   8   8   BCS $82:A4F9      ; Reject 27 and above.
82:A4A7   8   8   STA $35           ; Save the sector.
82:A4A9   8   8   LDA $0BD3
82:A4AC   8   8   AND #$04
82:A4AE   8   8   BEQ $82:A4B5      ; A clear ground bit takes the alternate call site.
```

### 82:A4B0

Grounded suction.

```asm
; Source    M   X   Instruction       Interpretation
82:A4B0   8   8   JSR $A6A1         ; Apply the full negated vector.
82:A4B3   8   8   BRA $82:A4B8      ; Join the mouth test.
```

### 82:A4B5

Airborne suction.

```asm
; Source    M   X   Instruction       Interpretation
82:A4B5   8   8   JSR $A6A1         ; Same vector routine as the grounded case.
```

### 82:A4B8

Test the smaller mouth after moving the player.

```asm
; Source    M   X   Instruction       Interpretation
82:A4B8   8   8   REP #$30
82:A4BA  16  16   LDA $20
82:A4BC  16  16   PHA               ; Save the normal descriptor word.
82:A4BD  16  16   LDA #$CB38
82:A4C0  16  16   STA $20           ; Temporarily substitute $CB38.
82:A4C2  16  16   SEP #$20
82:A4C4   8  16   LDX #$0BA8        ; X remains 16-bit for the player pointer.
82:A4C7   8  16   JSL $849C0E       ; Test overlap with the player at $0BA8.
82:A4CB   8  16   REP #$20
82:A4CD  16  16   PLA
82:A4CE  16  16   STA $20           ; Restore the original descriptor regardless of hit.
82:A4D0  16  16   SEP #$30
82:A4D2   8   8   BCC $82:A4F9      ; A miss falls through to ordinary contact via the branch.
82:A4D4   8   8   LDA #$01
82:A4D6   8   8   STA $0BD8         ; Set global lock.
82:A4D9   8   8   STA $3B           ; Retain lock ownership locally.
82:A4DB   8   8   LDA #$04
82:A4DD   8   8   STA $02           ; Switch to mouth capture.
82:A4DF   8   8   STZ $03           ; Invalidate the stationary bubble.
82:A4E1   8   8   LDA #$10
82:A4E3   8   8   STA $0000         ; Start a 16-pixel mouth offset.
82:A4E6   8   8   STZ $0001         ; Clear its high byte.
82:A4E9   8   8   JSR $A75E         ; Try a rising bubble.
82:A4EC   8   8   LDA #$01
82:A4EE   8   8   JSL $848F07       ; Select capture script one.
82:A4F2   8   8   INC $3E           ; Record pending restoration.
82:A4F4   8   8   JSL $849F85       ; Suspend the player state.
82:A4F8   8   8   RTS
```

### 82:A4F9

Ordinary contact fallback.

```asm
; Source    M   X   Instruction       Interpretation
82:A4F9   8   8   JSL $849B03       ; Call the regular body collision service.
82:A4FD   8   8   RTS
```

### 82:A4FE

Finish the pull on the script marker.

```asm
; Source    M   X   Instruction       Interpretation
82:A4FE   8   8   LDA #$03
82:A500   8   8   TSB $0BD4         ; Set both low player contact bits.
82:A503   8   8   JSL $84A07C       ; Recompute the bearing each update.
82:A507   8   8   STA $35           ; Save it before suction.
82:A509   8   8   JSR $A6A1         ; Pull again without repeating the cone gate.
82:A50C   8   8   JSL $848EEA       ; Advance capture script.
82:A510   8   8   LDA $0F
82:A512   8   8   BPL $82:A537      ; Keep pulling while marker bit seven is clear.
82:A514   8   8   LDA #$08
82:A516   8   8   STA $01           ; Enter swallowed phase eight.
82:A518   8   8   STZ $02           ; Start its ready substate.
82:A51A   8   8   JSL $849FAD       ; Restore player state.
82:A51E   8   8   STZ $3E           ; Clear the pending flag.
82:A520   8   8   STZ $0BB6         ; Hide the player.
82:A523   8   8   INC $3D           ; Mark the body as swallowing.
82:A525   8   8   LDA #$01
82:A527   8   8   STA $0BE5         ; Enable hidden weapon input.
82:A52A   8   8   LDA #$B4
82:A52C   8   8   STA $33           ; Prime 180 updates until damage.
82:A52E   8   8   REP #$20
82:A530  16   8   LDA #$CB3C
82:A533  16   8   STA $20           ; Install $CB3C. This path returns without copying either integer position.
82:A535  16   8   SEP #$20
82:A537   8   8   RTS
```

### 82:A538

Check for reopening before a roaming segment.

```asm
; Source    M   X   Instruction       Interpretation
82:A538   8   8   LDA $02
82:A53A   8   8   BNE $82:A58E      ; A running segment skips the roll.
82:A53C   8   8   INC $34           ; Increment the byte before testing it.
82:A53E   8   8   LDA $34
82:A540   8   8   CMP #$08
82:A542   8   8   BCC $82:A54F      ; Below eight no draw occurs.
82:A544   8   8   JSL $849086       ; Draw only after reaching the counter threshold.
82:A548   8   8   LSR A
82:A549   8   8   BCC $82:A54F      ; A zero low bit continues roaming.
82:A54B   8   8   JSR $A72B         ; An odd result requests another open interval.
82:A54E   8   8   RTS
```

### 82:A54F

Start the next vector.

```asm
; Source    M   X   Instruction       Interpretation
82:A54F   8   8   INC $34           ; Increment again. From zero the first comparison eligible for a draw is nine, on segment attempt five.
82:A551   8   8   LDA #$1E
82:A553   8   8   STA $33           ; Set 30 movement updates.
82:A555   8   8   JSL $84A07C       ; Compute one of 32 sectors.
82:A559   8   8   ASL A
82:A55A   8   8   ASL A
82:A55B   8   8   TAX               ; Multiply the sector by four for two signed words.
82:A55C   8   8   BIT #$40
82:A55E   8   8   BEQ $82:A566      ; A clear bit six selects right facing.
82:A560   8   8   LDA #$40
82:A562   8   8   TRB $11           ; Otherwise clear right facing.
82:A564   8   8   BRA $82:A56A      ; Join the vector reads.
```

### 82:A566

Scale the vector, then gate vertical motion.

```asm
; Source    M   X   Instruction       Interpretation
82:A566   8   8   LDA #$40
82:A568   8   8   TSB $11           ; Set facing bit six.
82:A56A   8   8   REP #$20
82:A56C  16   8   LDA $EE37,X       ; Read signed horizontal speed.
82:A56F  16   8   LSR A
82:A570  16   8   LSR A
82:A571  16   8   BIT #$2000
82:A574  16   8   BEQ $82:A579      ; After two logical shifts, bit 13 holds the old sign.
82:A576  16   8   ORA #$C000
82:A579  16   8   STA $1A           ; Save the sign-extended quarter speed.
82:A57B  16   8   LDA $EE39,X       ; Read the paired upward speed.
82:A57E  16   8   LSR A
82:A57F  16   8   LSR A
82:A580  16   8   BIT #$2000
82:A583  16   8   BEQ $82:A588      ; Reconstruct the signed upper bits when required.
82:A585  16   8   ORA #$C000
82:A588  16   8   STA $1C           ; Save vertical velocity.
82:A58A  16   8   SEP #$20
82:A58C   8   8   INC $02           ; Activate the segment.
82:A58E   8   8   JSR $A799         ; Apply the horizontal anchor rule.
82:A591   8   8   LDA $1D
82:A593   8   8   BMI $82:A5A9      ; Negative upward velocity permits descent immediately.
82:A595   8   8   LDA #$E8
82:A597   8   8   STA $2A           ; Probe 24 pixels above the actor.
82:A599   8   8   STZ $29           ; Zero horizontal probe offset.
82:A59B   8   8   JSL $8490A0       ; Sample the raw terrain code.
82:A59F   8   8   CMP #$0D
82:A5A1   8   8   BEQ $82:A5A9      ; Only $0D permits the nonnegative vertical component.
82:A5A3   8   8   JSL $82823E       ; Otherwise integrate X alone.
82:A5A7   8   8   BRA $82:A5AD      ; Join terrain resolution.
```

### 82:A5A9

Resolve the step before choosing a new segment.

```asm
; Source    M   X   Instruction       Interpretation
82:A5A9   8   8   JSL $82820A       ; Integrate both axes.
82:A5AD   8   8   JSL $8491BE       ; Resolve terrain.
82:A5B1   8   8   LDA $2B
82:A5B3   8   8   BNE $82:A5B9      ; Any contact bypasses the timer decrement and ends the segment.
82:A5B5   8   8   DEC $33
82:A5B7   8   8   BNE $82:A5BB      ; Otherwise retain a nonexpired segment.
82:A5B9   8   8   STZ $02           ; Schedule a new vector.
82:A5BB   8   8   JSL $848EEA       ; Advance animation.
82:A5BF   8   8   JSL $849B03       ; Test normal contact.
82:A5C3   8   8   RTS
```

### 82:A5C4

Swallowed patrol begins with an anchor test.

```asm
; Source    M   X   Instruction       Interpretation
82:A5C4   8   8   JSL $848EEA       ; Advance animation before movement.
82:A5C8   8   8   JSR $A799         ; Reverse at an outward bound before selecting the patrol speed.
82:A5CB   8   8   STZ $0C19         ; Clear player byte $0C19.
82:A5CE   8   8   LDA $11
82:A5D0   8   8   AND #$40
82:A5D2   8   8   REP #$20
82:A5D4  16   8   BNE $82:A5DB      ; Right facing selects positive half speed.
82:A5D6  16   8   LDA #$FF80
82:A5D9  16   8   BRA $82:A5DE      ; Retain negative half speed.
```

### 82:A5DB

Move, flip once, synchronize integer words and count swallowed damage.

```asm
; Source    M   X   Instruction       Interpretation
82:A5DB  16   8   LDA #$0080
82:A5DE  16   8   STA $1A           ; Store the velocity used on this update.
82:A5E0  16   8   SEP #$20
82:A5E2   8   8   JSL $82823E       ; Apply X motion.
82:A5E6   8   8   JSL $8491BE       ; Resolve the wall.
82:A5EA   8   8   LDA $2B
82:A5EC   8   8   AND #$03
82:A5EE   8   8   BNE $82:A5F4      ; Either side contact jumps to one common flip.
82:A5F0   8   8   LDA $06
82:A5F2   8   8   BPL $82:A5FA      ; Without contact only a negative integer X flips.
82:A5F4   8   8   LDA #$40
82:A5F6   8   8   EOR $11
82:A5F8   8   8   STA $11           ; Toggle bit six without changing the just-used speed.
82:A5FA   8   8   REP #$20
82:A5FC  16   8   LDA $05
82:A5FE  16   8   STA $0BAD         ; Copy only player integer X.
82:A601  16   8   LDA $08
82:A603  16   8   STA $0BB0         ; Copy only player integer Y. Fractions remain the player's.
82:A606  16   8   SEP #$30
82:A608   8   8   DEC $33
82:A60A   8   8   BNE $82:A619      ; Skip the periodic request until expiry.
82:A60C   8   8   LDA #$02
82:A60E   8   8   STA $0BCE         ; Request two damage.
82:A611   8   8   JSL $849F25       ; Apply captured-player damage.
82:A615   8   8   LDA #$B4
82:A617   8   8   STA $33           ; Reload 180.
82:A619   8   8   LDX $02
82:A61B   8   8   JMP ($A61E,X)     ; Dispatch struggle after movement and possible damage.
```

### 82:A624

Ready struggle gives a new jump priority.

```asm
; Source    M   X   Instruction       Interpretation
82:A624   8   8   LDA #$07
82:A626   8   8   TSB $0BD4         ; Set low three player status bits.
82:A629   8   8   LDA $0BE3
82:A62C   8   8   BIT #$80
82:A62E   8   8   BEQ $82:A63E      ; No configured jump press selects the directional test.
82:A630   8   8   LDA #$04
82:A632   8   8   STA $02           ; Enter substate four.
82:A634   8   8   LDA #$04
82:A636   8   8   JSL $848F07       ; Start script four.
82:A63A   8   8   JSR $A6E4         ; Subtract two body HP.
82:A63D   8   8   RTS
```

### 82:A63E

Check held direction.

```asm
; Source    M   X   Instruction       Interpretation
82:A63E   8   8   LDA $0BDF
82:A641   8   8   AND #$03
82:A643   8   8   BEQ $82:A64F      ; Neither direction means no transition.
82:A645   8   8   LDA #$02
82:A647   8   8   STA $02           ; Select substate two.
82:A649   8   8   LDA #$03
82:A64B   8   8   JSL $848F07       ; Start directional script three.
82:A64F   8   8   RTS
```

### 82:A650

Directional struggle accepts a jump before the end marker.

```asm
; Source    M   X   Instruction       Interpretation
82:A650   8   8   LDA #$07
82:A652   8   8   TSB $0BD4         ; Set the ordinary struggle bits.
82:A655   8   8   LDA $0BE3
82:A658   8   8   AND #$80
82:A65A   8   8   BEQ $82:A66A      ; No new jump continues the direction test.
82:A65C   8   8   LDA #$04
82:A65E   8   8   STA $02           ; Switch to substate four.
82:A660   8   8   LDA #$04
82:A662   8   8   JSL $848F07       ; Select jump struggle.
82:A666   8   8   JSR $A6E4         ; Debit two body HP immediately.
82:A669   8   8   RTS
```

### 82:A66A

Release directional struggle.

```asm
; Source    M   X   Instruction       Interpretation
82:A66A   8   8   LDA $0F
82:A66C   8   8   BPL $82:A67D      ; Wait for marker bit seven.
82:A66E   8   8   LDA $0BDF
82:A671   8   8   AND #$03
82:A673   8   8   BNE $82:A67D      ; Held direction retains this substate even on a marker.
82:A675   8   8   STZ $02           ; Return to ready.
82:A677   8   8   LDA #$02
82:A679   8   8   JSL $848F07       ; Select script two.
82:A67D   8   8   RTS
```

### 82:A67E

Ignore further jump presses during recovery.

```asm
; Source    M   X   Instruction       Interpretation
82:A67E   8   8   LDA $0F
82:A680   8   8   BPL $82:A685      ; A clear marker sets a different player flag.
82:A682   8   8   STZ $02           ; A completed jump clears the substate without selecting a new script.
82:A684   8   8   RTS
```

### 82:A685

Jump recovery in progress.

```asm
; Source    M   X   Instruction       Interpretation
82:A685   8   8   LDA #$08
82:A687   8   8   TSB $0BD4         ; Set player status bit three.
82:A68A   8   8   RTS
```

### 82:A68B

Own death animation.

```asm
; Source    M   X   Instruction       Interpretation
82:A68B   8   8   JSL $848EEA       ; Advance the selected death script.
82:A68F   8   8   LDA $0F
82:A691   8   8   BPL $82:A6A0      ; Wait until the marker.
82:A693   8   8   JSL $828387       ; Release the regular slot first. The helper returns with 16-bit indexes.
```

### 82:A697

Final bubble after release.

```asm
; Source    M   X   Instruction       Interpretation
82:A697   8  16   STZ $0000         ; Clear both horizontal offset bytes.
82:A69A   8  16   STZ $0001         ; The high byte is also zero.
82:A69D   8  16   JSR $A75E         ; Try a rising bubble at the retained integer position. The allocator normalizes widths on this and the mouth call.
82:A6A0   8  16   RTS
```

### 82:A6A1

Apply suction through the player's own direct page.

```asm
; Source    M   X   Instruction       Interpretation
82:A6A1   8   8   PHP               ; Preserve caller flags.
82:A6A2   8   8   SEP #$30
82:A6A4   8   8   LDA $35
82:A6A6   8   8   ASL A
82:A6A7   8   8   ASL A
82:A6A8   8   8   TAX               ; Multiply the saved sector by four.
82:A6A9   8   8   REP #$20
82:A6AB  16   8   LDA $0BC2
82:A6AE  16   8   STA $37           ; Save the player's horizontal speed.
82:A6B0  16   8   LDA $0BC4
82:A6B3  16   8   STA $39           ; Save upward speed.
82:A6B5  16   8   LDA $EE37,X
82:A6B8  16   8   EOR #$FFFF
82:A6BB  16   8   INC A
82:A6BC  16   8   STA $0BC2         ; Apply the full two's complement of the horizontal table word.
82:A6BF  16   8   LDA $EE39,X
82:A6C2  16   8   EOR #$FFFF
82:A6C5  16   8   INC A
82:A6C6  16   8   STA $0BC4         ; Negate the paired upward speed too.
82:A6C9  16   8   PHD               ; Save the fish direct page.
82:A6CA  16   8   PEA $0BA8
82:A6CD  16   8   PLD               ; Switch D to the player record at $0BA8.
82:A6CE  16   8   JSL $82820A       ; Integrate the full vector using both fractional coordinates.
82:A6D2  16   8   PLD               ; Return D to the fish.
82:A6D3  16   8   LDA $37
82:A6D5  16   8   STA $0BC2         ; Restore old horizontal speed unconditionally.
82:A6D8  16   8   LDA $39
82:A6DA  16   8   BPL $82:A6DF      ; Retain nonnegative upward speed.
82:A6DC  16   8   LDA #$0000
82:A6DF  16   8   STA $0BC4         ; Replace previously negative upward speed with zero.
82:A6E2  16   8   PLP               ; Restore incoming byte widths.
```

### 82:A6E3

Return from suction.

```asm
; Source    M   X   Instruction       Interpretation
82:A6E3   8   8   RTS               ; All reviewed callers enter with byte A and indexes.
```

### 82:A6E4

Resolve an accepted jump struggle.

```asm
; Source    M   X   Instruction       Interpretation
82:A6E4   8   8   LDA $27
82:A6E6   8   8   AND #$7F
82:A6E8   8   8   SEC
82:A6E9   8   8   SBC #$02
82:A6EB   8   8   STA $27           ; Store the low-seven-bit HP minus two.
82:A6ED   8   8   BEQ $82:A6F1      ; Exact zero is lethal.
82:A6EF   8   8   BPL $82:A726      ; Positive results skip death but still reach the status mask.
82:A6F1   8   8   LDA #$80
82:A6F3   8   8   STA $27           ; Mark depleted HP with bit seven.
82:A6F5   8   8   LDA #$0A
82:A6F7   8   8   STA $01           ; Select phase ten.
82:A6F9   8   8   LDA #$06
82:A6FB   8   8   JSL $848F07       ; Select script six, distinct from weapon death.
82:A6FF   8   8   LDA #$23
82:A701   8   8   JSL $8088A2       ; Request the body death sound.
82:A705   8   8   LDA $3E
82:A707   8   8   BEQ $82:A70F      ; Only restore when pending.
82:A709   8   8   JSL $849FAD       ; Restore suspended state.
82:A70D   8   8   STZ $3E           ; Clear pending restoration.
82:A70F   8   8   LDA $3B
82:A711   8   8   BEQ $82:A718      ; Test lock ownership.
82:A713   8   8   STZ $0BD8         ; Clear global player lock.
82:A716   8   8   STZ $3B           ; Unlike weapon death this path also clears the local lock.
82:A718   8   8   LDA $3D
82:A71A   8   8   BEQ $82:A726      ; Skip hidden-state cleanup when inactive.
82:A71C   8   8   LDA #$01
82:A71E   8   8   STA $0BB6         ; Restore display.
82:A721   8   8   STZ $0BE5         ; Disable hidden firing.
82:A724   8   8   STZ $3D           ; Clear swallowed latch.
82:A726   8   8   LDA #$0E
82:A728   8   8   TRB $11           ; Clear the transient status bits.
82:A72A   8   8   RTS
```

### 82:A72B

Open the mouth before trying to allocate a stationary bubble.

```asm
; Source    M   X   Instruction       Interpretation
82:A72B   8   8   LDA #$04
82:A72D   8   8   STA $01           ; Enter phase four.
82:A72F   8   8   STZ $02           ; Clear the open substate.
82:A731   8   8   INC $03           ; Increment the parent latch even if allocation will fail.
82:A733   8   8   JSL $8282D3       ; Search the 32-byte effect pool and return X16.
```

### 82:A737

Install anchored child $17.

```asm
; Source    M   X   Instruction       Interpretation
82:A737   8  16   BNE $82:A75B      ; Failure leaves the mouth open.
82:A739   8  16   INC $0000,X       ; Activate the first free slot.
82:A73C   8  16   STZ $000B,X       ; Use subtype zero.
82:A73F   8  16   LDA #$17
82:A741   8  16   STA $000A,X       ; Store effect ID.
82:A744   8  16   LDA $11
82:A746   8  16   AND #$40
82:A748   8  16   STA $0011,X       ; Copy only facing.
82:A74B   8  16   REP #$20
82:A74D  16  16   LDA $05
82:A74F  16  16   STA $0005,X       ; Copy integer X, leaving the old fraction.
82:A752  16  16   LDA $08
82:A754  16  16   STA $0008,X       ; Copy integer Y.
82:A757  16  16   TDC
82:A758  16  16   STA $000C,X       ; Store the parent direct-page address as a word.
82:A75B  16  16   SEP #$30          ; Reset widths on success and failure.
82:A75D   8   8   RTS
```

### 82:A75E

Allocate a rising child.

```asm
; Source    M   X   Instruction       Interpretation
82:A75E   8   8   JSL $8282D3       ; Mouth entry is M8/X8 and death entry M8/X16. The first allocator instruction forces both to 16 bits.
```

### 82:A762

Set rising subtype and choose horizontal sign.

```asm
; Source    M   X   Instruction       Interpretation
82:A762   8  16   BNE $82:A796      ; A full pool skips all stores.
82:A764   8  16   INC $0000,X       ; Activate the slot.
82:A767   8  16   LDA #$17
82:A769   8  16   STA $000A,X       ; Store ID $17.
82:A76C   8  16   LDA #$01
82:A76E   8  16   STA $000B,X       ; Select rising subtype one.
82:A771   8  16   LDA $11
82:A773   8  16   AND #$40
82:A775   8  16   STA $0011,X       ; Save the masked facing bit.
82:A778   8  16   REP #$20
82:A77A  16  16   BNE $82:A784      ; STA and REP preserve the zero result of AND. Set facing adds the displacement.
82:A77C  16  16   LDA $05
82:A77E  16  16   SEC
82:A77F  16  16   SBC $0000         ; Left-facing emission subtracts it.
82:A782  16  16   BRA $82:A78A      ; Join the position stores.
```

### 82:A784

Finish the rising bubble link.

```asm
; Source    M   X   Instruction       Interpretation
82:A784  16  16   LDA $05
82:A786  16  16   CLC
82:A787  16  16   ADC $0000         ; Add the unsigned offset for right facing.
82:A78A  16  16   STA $0005,X       ; Write integer X.
82:A78D  16  16   LDA $08
82:A78F  16  16   STA $0008,X       ; Write integer Y.
82:A792  16  16   TDC
82:A793  16  16   STA $000C,X       ; Store the parent address even though rising updates do not consult it.
82:A796  16  16   SEP #$30          ; Return to byte widths for either allocator outcome.
82:A798   8   8   RTS
```

### 82:A799

Compare unsigned horizontal position to the spawn anchor.

```asm
; Source    M   X   Instruction       Interpretation
82:A799   8   8   REP #$20
82:A79B  16   8   LDA $05
82:A79D  16   8   SEC
82:A79E  16   8   SBC $31           ; Subtract anchor X as a word.
82:A7A0  16   8   BCC $82:A7B0      ; Borrow selects the left side, independently of sign bit 15.
82:A7A2  16   8   CMP #$0080
82:A7A5  16   8   BCC $82:A7D1      ; Less than 128 pixels right of home is in range.
82:A7A7  16   8   SEP #$20
82:A7A9   8   8   LDA $11
82:A7AB   8   8   AND #$40
82:A7AD   8   8   BNE $82:A7C1      ; Only outward right-facing movement reverses.
82:A7AF   8   8   RTS
```

### 82:A7B0

Test the opposite bound and reverse both fields.

```asm
; Source    M   X   Instruction       Interpretation
82:A7B0  16   8   EOR #$FFFF        ; Complement and increment the borrowed word to form the magnitude.
82:A7B3  16   8   INC A
82:A7B4  16   8   CMP #$0080
82:A7B7  16   8   BCC $82:A7D1      ; Less than 128 to the left is in range.
82:A7B9  16   8   SEP #$20
82:A7BB   8   8   LDA $11
82:A7BD   8   8   AND #$40
82:A7BF   8   8   BNE $82:A7D1      ; Right-facing movement on the left side is already inward.
82:A7C1   8   8   LDA $11
82:A7C3   8   8   EOR #$40
82:A7C5   8   8   STA $11           ; Toggle facing.
82:A7C7   8   8   REP #$20
82:A7C9  16   8   LDA $1A
82:A7CB  16   8   EOR #$FFFF
82:A7CE  16   8   INC A
82:A7CF  16   8   STA $1A           ; Negate the signed 8.8 horizontal word.
```

### 82:A7D1

Normalize the anchor result.

```asm
; Source    M   X   Instruction       Interpretation
82:A7D1  16   8   SEP #$20          ; Both M16 distance exits and the M8 inward branch return byte A.
82:A7D3   8   8   RTS
```

### 80:D35B

Small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; D addresses one effect, initially $1928.
80:D361  16   8   SEP #$30          ; Narrow both widths.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive entries.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit seven.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; ID $17 selects the word at $80:F3FD.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance by 32 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; The exclusive end $1D08 gives 31 slots.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:F4C2

Small-effect wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:F4C2   8   8   JSL $82EE62       ; Long-call the bubble controller.
80:F4C6   8   8   RTS
```

### 82:EE62

Bubble phase switch.

```asm
; Source    M   X   Instruction       Interpretation
82:EE62   8   8   LDX $01
82:EE64   8   8   JMP ($EE67,X)     ; Offsets zero, two and four select setup, anchored and rising handlers.
```

### 82:EE6D

Initialize from the effect subtype.

```asm
; Source    M   X   Instruction       Interpretation
82:EE6D   8   8   LDA #$02
82:EE6F   8   8   STA $01           ; Set phase two.
82:EE71   8   8   LDA #$2B
82:EE73   8   8   STA $16           ; Set the dedicated group.
82:EE75   8   8   LDA $7F8229
82:EE79   8   8   STA $18           ; Cache the runtime lookup byte.
82:EE7B   8   8   LDA #$25
82:EE7D   8   8   TSB $11           ; Set status mask $25.
82:EE7F   8   8   LDA $0B
82:EE81   8   8   JSL $848F07       ; Choose an animation by subtype.
82:EE85   8   8   LDA $0B
82:EE87   8   8   BNE $82:EE91      ; Nonzero subtype selects rising motion.
82:EE89   8   8   LDA #$02
82:EE8B   8   8   STA $01           ; Zero stays in phase two.
82:EE8D   8   8   JML $8280B4       ; Present without moving this update.
```

### 82:EE91

Initialize rising motion.

```asm
; Source    M   X   Instruction       Interpretation
82:EE91   8   8   LDA #$04
82:EE93   8   8   STA $01           ; Select phase four.
82:EE95   8   8   REP #$20
82:EE97  16   8   LDA #$0100
82:EE9A  16   8   STA $1C           ; Set upward speed to one pixel per update.
82:EE9C  16   8   SEP #$20
82:EE9E   8   8   JML $8280B4       ; Present before the first rising movement.
```

### 82:EEA2

Anchored lifetime is one indirect byte test.

```asm
; Source    M   X   Instruction       Interpretation
82:EEA2   8   8   REP #$10
82:EEA4   8  16   LDX $0C           ; Load the 16-bit parent slot address.
82:EEA6   8  16   LDA $0003,X       ; Read only parent offset three, with no ID or generation check.
82:EEA9   8  16   SEP #$10
82:EEAB   8   8   BNE $82:EEB1      ; Nonzero keeps this bubble active.
82:EEAD   8   8   JML $828398       ; Clear the effect slot when the latch drops.
```

### 82:EEB1

Anchored presentation.

```asm
; Source    M   X   Instruction       Interpretation
82:EEB1   8   8   JSL $848EEA       ; Advance animation without copying a new position.
82:EEB5   8   8   JML $8280B4       ; Present the effect.
```

### 82:EEB9

Rising lifetime uses water and visibility.

```asm
; Source    M   X   Instruction       Interpretation
82:EEB9   8   8   JSL $82825D       ; Move up before sampling.
82:EEBD   8   8   JSR $EED9         ; Probe the raw terrain code.
82:EEC0   8   8   CMP #$0E
82:EEC2   8   8   BEQ $82:EEC8      ; Accept $0E as well as $0D.
82:EEC4   8   8   CMP #$0D
82:EEC6   8   8   BNE $82:EED5      ; Any other tile retires the effect.
82:EEC8   8   8   JSL $848EEA       ; Advance animation.
82:EECC   8   8   JSL $8280B4       ; Call presentation and inspect its result byte.
82:EED0   8   8   LDA $0E
82:EED2   8   8   BEQ $82:EED5      ; Zero visibility retires even in water.
82:EED4   8   8   RTL
```

### 82:EED5

Rising exit.

```asm
; Source    M   X   Instruction       Interpretation
82:EED5   8   8   JML $828398       ; Release the small-effect record.
```

### 82:EED9

Sample the first layer 18 pixels above the moved bubble.

```asm
; Source    M   X   Instruction       Interpretation
82:EED9   8   8   REP #$30
82:EEDB  16  16   LDA $05
82:EEDD  16  16   STA $0000         ; Copy integer X to absolute scratch.
82:EEE0  16  16   LDA $08
82:EEE2  16  16   SEC
82:EEE3  16  16   SBC #$0012
82:EEE6  16  16   STA $0002         ; Subtract 18 from integer Y.
82:EEE9  16  16   PHD
82:EEEA  16  16   LDA #$0000
82:EEED  16  16   TCD               ; Temporarily set D to zero.
82:EEEE  16  16   JSL $849156       ; Compute the foreground map index.
82:EEF2  16  16   LDA $7E2000,X     ; Read the map word from WRAM.
82:EEF6  16  16   TAY               ; Use that word directly as Y.
82:EEF7  16  16   LDA $0B92
82:EEFA  16  16   STA $10           ; Install the terrain pointer low word.
82:EEFC  16  16   LDA $0B94
82:EEFF  16  16   LDA $0B94         ; Repeat the bank-source read.
82:EF02  16  16   STA $12           ; Store the pointer bank and padding.
82:EF04  16  16   LDA [$10],Y       ; Fetch the indexed terrain word.
82:EF06  16  16   AND #$00FF        ; Isolate its low code byte.
82:EF09  16  16   SEP #$30
82:EF0B   8   8   PLD               ; Restore D after returning to byte widths.
82:EF0C   8   8   RTS
```

### 82:82D3

Effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Widen both widths regardless of the caller.
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; Test the entire first word.
82:82DB  16  16   BEQ $82:833B      ; A zero word returns X and Z set.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop before $1D08.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Exhaustion clears Z with A equal to one.
82:82EC   8  16   RTL
```

### 82:833B

Shared successful allocation exit.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, keeping the word slot index.
82:833D   8  16   RTL
```

### 82:8387

Regular actor retirement.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10          ; Select word indexes.
82:838B   8  16   LDX $0C           ; Load the optional placement link.
82:838D   8  16   BEQ $82:8398      ; Skip unlinking for zero.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Use bank $7E for the linked byte.
82:8394   8  16   STZ $0000,X       ; Clear the linked ownership byte.
82:8397   8  16   PLB               ; Restore DBR.
```

### 82:8398

Shared retirement tail.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear activity and phase.
82:839C  16  16   STZ $02           ; Clear substate and the anchored-effect latch.
82:839E  16  16   STZ $0E           ; Clear status and marker. Coordinates and fractions survive.
82:83A0  16  16   SEP #$20          ; Narrow A only. A direct small-effect entry retains X8, while regular release retains X16.
82:83A2   8  16   RTL
```

### 84:9F25

Captured damage bypasses the ordinary hurt setup.

```asm
; Source    M   X   Instruction       Interpretation
84:9F25   8   8   PHP               ; Save processor status.
84:9F26   8   8   SEP #$30
84:9F28   8   8   BRA $84:9F3D      ; Skip to the common HP calculation.
```

### 84:9F3D

Apply the timed request.

```asm
; Source    M   X   Instruction       Interpretation
84:9F3D   8   8   LDA $0BCE
84:9F40   8   8   BEQ $84:9F72      ; A zero request skips subtraction.
84:9F42   8   8   STA $0000         ; Save raw damage.
84:9F45   8   8   LDA $1F99
84:9F48   8   8   BIT #$04
84:9F4A   8   8   BEQ $84:9F54      ; Without armor bit two keep the request.
84:9F4C   8   8   LSR $0000         ; Halve it otherwise.
84:9F4F   8   8   BCC $84:9F54      ; Exact even division needs no increment.
84:9F51   8   8   INC $0000         ; Round an odd value up.
84:9F54   8   8   LDA $0BCF
84:9F57   8   8   AND #$7F          ; Mask the current high bit before subtraction.
84:9F59   8   8   SEC
84:9F5A   8   8   SBC $0000
84:9F5D   8   8   STA $0BCF         ; Store new player HP.
84:9F60   8   8   BEQ $84:9F64      ; A zero result starts death.
84:9F62   8   8   BPL $84:9F72      ; Positive HP skips death.
84:9F64   8   8   STZ $0BCF         ; Clamp underflow to zero.
84:9F67   8   8   LDA #$0C
84:9F69   8   8   STA $0BAA         ; Set player death state $0C.
84:9F6C   8   8   STA $0C12         ; Update the saved state too.
84:9F6F   8   8   STZ $0BAB         ; Clear its substate.
84:9F72   8   8   LDA #$80
84:9F74   8   8   TSB $0BCF         ; Mark the HP byte high.
84:9F77   8   8   PLP               ; Restore caller status.
```

### 84:9F78

Timed damage return.

```asm
; Source    M   X   Instruction       Interpretation
84:9F78   8   8   RTL               ; The Gulpfer request returns at byte widths.
```

### 84:9DC8

Hidden request uses a temporary weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
84:9DC8   8   8   PHP               ; Preserve flags before widening X.
84:9DC9   8   8   SEP #$20
84:9DCB   8   8   REP #$10
84:9DCD   8  16   JSL $82833E       ; Search the player weapon pool.
84:9DD1   8  16   BNE $84:9E0E      ; Exhaustion jumps straight to status restore, bypassing damage.
84:9DD3   8  16   LDA $1F0D         ; Load the current nonzero request.
84:9DD6   8  16   DEC A
84:9DD7   8  16   BMI $84:9DD7      ; Repeat decrement while negative, rather than directly using the request byte.
84:9DD9   8  16   STA $000A,X       ; Store the resulting weapon column.
84:9DDC   8  16   CMP #$08
84:9DDE   8  16   BNE $84:9DE3      ; Only column eight changes $0C20.
84:9DE0   8  16   DEC $0C20         ; Decrement the special counter.
84:9DE3   8  16   REP #$20
84:9DE5  16  16   LDA $05
84:9DE7  16  16   STA $0005,X       ; Copy the fish integer X.
84:9DEA  16  16   LDA $08
84:9DEC  16  16   STA $0008,X       ; Copy integer Y.
84:9DEF  16  16   LDA $20
84:9DF1  16  16   STA $0020,X       ; Copy the fish descriptor.
84:9DF4  16  16   SEP #$20
84:9DF6   8  16   LDA $11
84:9DF8   8  16   STA $0011,X       ; Copy status and facing.
84:9DFB   8  16   PHX
84:9DFC   8  16   JSL $849E10       ; Dispatch weapon damage with X addressing the temporary record.
```

### 84:9E00

Restore the weapon index and invoke the secondary effect service.

```asm
; Source    M   X   Instruction       Interpretation
84:9E00   8   8   REP #$10          ; Widen indexes after the damage service.
84:9E02   8  16   PLX
84:9E03   8  16   STZ $0001,X       ; Clear the temporary phase byte.
84:9E06   8  16   PHD
84:9E07   8  16   PHX
84:9E08   8  16   PLD               ; Point D at the weapon record.
84:9E09   8  16   JSL $84A51A       ; Try to emit its follow-up effect.
84:9E0D   8  16   PLD               ; Restore the body direct page.
84:9E0E   8  16   PLP               ; Both success and allocation failure restore the original caller flags.
```

### 84:9E0F

End temporary request.

```asm
; Source    M   X   Instruction       Interpretation
84:9E0F   8   8   RTL               ; Long return to the unconditional HP test.
```

### 82:833E

Search eight player-weapon records.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8  16   REP #$30          ; Force word widths.
82:8340  16  16   LDX #$1228
82:8343  16  16   LDA $0000,X       ; The whole activity and phase word must be zero.
82:8346  16  16   BEQ $82:833B      ; Return the first free address.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Stride 64 bytes.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428
82:8351  16  16   BCC $82:8343      ; Scan $1228 through $13E8 with exclusive bound $1428.
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Failure returns byte one and Z clear.
82:8357   8  16   RTL
```

### 84:9E10

Resolve the resistance table row.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Save the weapon slot address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000         ; Save its byte column as a word.
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the body receiver byte for a word index.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Read the offset relative to $86:EF37. Gulpfer row three gives $00A0.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the weapon column before indexing the same base.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005         ; Initialize the high scratch status.
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Retain the selected column.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004         ; Initialize the low scratch status.
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Read the response byte. The checked 30 columns start at $86:EFD7.
```

## Sources

- `docs/enemies/native/review/X1-Gulpfer.md`
- `docs/enemies/native/gulpfer-controller.md`
- `docs/enemies/native/gulpfer-controller-source.json`
- `docs/enemies/native/gulpfer-source.json`
- `XSharpShared/Engine/Enemies/X1/X1GulpferControl.cs`
- `XSharpShared/Engine/Enemies/X1/X1GulpferData.g.cs`
- `XSharp.Enemies.X1/Enemies/Functional/Gulpfer.cs`
- `XSharp.Enemies.X1/Enemies/Functional/GulpferBubble.cs`
- `XSharp.Tests/X1GulpferReviewTests.cs`
- `XSharp.Tests/X1GulpferControlTests.cs`
- `XSharp.Tests/GulpferSourceTests.cs`

## Open questions

- The marker-time coordinate copy is a local ordering difference. A separate player task might obscure it in a full frame. The swallowed coordinate tests cover patrol, not this transition.
- Gulpfer.ReceiveCapturedWeapon forwards the initialized owner weapon. The native hidden branch separately searches eight slots and can fail before damage. This review does not align host and native allocation timing or claim a specific failed shot.
- GulpferBubble.OnThink checks a live owner reference and BubbleActive. Native anchored effects check the slot byte alone. A slot reused before the effect pass could distinguish these rules. Gulpfer.EmitBubble uses rounded whole coordinates, whereas these native stores leave both fraction bytes intact.
- The ordinary bank $86 and normal actor passes are assumed. The existing Octopus and Sigma placement findings are separate from the ID mapping. This is static analysis only. No new gameplay, input, camera, rendering or encounter parity check was run.
