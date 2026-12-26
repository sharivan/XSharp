# X2 — Zero, post-combat player rendezvous and approach reversal

Entry `$29:C447` at file offset `$14C447` in the unheadered image. A positive weapon hit leaving fewer than two HP routes the $68 actor to mode eight with one HP. Its existing 60-count freeze consumes the first tick on entry and waits through zero. The ground check at $29:C440 gates the request at $29:C447. D points to the actor, DBR=$06 and byte registers widen locally. Command $BA asks the player to approach camera X plus 48. The actor clears vertical speed. From X below 3776 it moves right at 1408 subpixels until reaching at least 3792. Starting at or above 3776 instead takes the waiting pose directly. The first 30 visits are a minimum. The wait polls player step eight before the actor can reverse.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Post-combat actions, sharing travel with mode six at action twenty. | `29:C45F`, `29:C4A5`, `29:C50A`, `29:C54D` |
| Actor at D | +$05 | 2 | Body X before or after the horizontal services. | `29:C44F`, `29:C494`, `29:C4FB` |
| Actor at D | +$11 | 1 | Right-facing bit set then toggled. | `29:C463`, `29:C49D`, `29:C4A1`, `29:C55A` |
| Actor at D | +$1A | 2 | Horizontal velocity on the two rightward legs. | `29:C459`, `29:C554` |
| Actor at D | +$1C | 2 | Vertical velocity cleared at the player request. | `29:C44D` |
| Actor at D | +$33 | 1 | Minimum wait before the player step check. | `29:C4B5` |
| Low WRAM | $1F3F | 1 | Window sign bit checked after selector $34. | `29:C546` |
| Long WRAM | $7F:CD90 | 1 | Travel flag reset at the end of each leg. | `29:C470`, `29:C4AF`, `29:C514`, `29:C567` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:C448` | `27 DD 08` | encoded | `08:DD27` | `29:C447` | Request command $BA after the floor gate. |
| `29:C468` | `90 C6 08` | encoded | `08:C690` | `29:C467` | Install it. |
| `29:C46C` | `31 C6` | `29` | `29:C631` | `29:C46B` | Attempt the attached effects. |
| `29:C48F` | `AF D9 00` | encoded | `00:D9AF` | `29:C48E` | Integrate the movement. |
| `29:C4AA` | `90 C6 08` | encoded | `08:C690` | `29:C4A9` | Install it. |
| `29:C4F6` | `AF D9 00` | encoded | `00:D9AF` | `29:C4F5` | Integrate the leftward motion. |
| `29:C505` | `F0 E0 08` | encoded | `08:E0F0` | `29:C504` | Attempt the effect at the crossing point. |
| `29:C50F` | `90 C6 08` | encoded | `08:C690` | `29:C50E` | Install it. |
| `29:C55F` | `90 C6 08` | encoded | `08:C690` | `29:C55E` | Install it. |
| `29:C563` | `31 C6` | `29` | `29:C631` | `29:C562` | Attempt paired attachments. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:C447

Issue the player rendezvous and choose whether to run right

```asm
; Source    M   X   Instruction       Interpretation
29:C447   8   8   JSL $08DD27       ; Request command $BA after the floor gate.
29:C44B   8   8   REP #$20          ; Widen A.
29:C44D  16   8   STZ $1C           ; Clear vertical velocity.
29:C44F  16   8   LDA $05           ; Load the body's current X.
29:C451  16   8   CMP #$0EC0        ; Compare with 3776.
29:C454  16   8   BPL $29:C476      ; At or above the threshold, use the existing direct wait.
29:C456  16   8   LDA #$0580        ; Otherwise choose +1408 subpixels.
29:C459  16   8   STA $1A           ; Set horizontal velocity.
29:C45B  16   8   SEP #$20          ; Restore byte A.
29:C45D   8   8   LDA #$06          ; Select the rightward movement.
29:C45F   8   8   STA $02           ; Store action six.
29:C461   8   8   LDA #$40          ; Load the facing bit.
29:C463   8   8   TSB $11           ; Face right.
29:C465   8   8   LDA #$06          ; Select pose six.
29:C467   8   8   JSL $08C690       ; Install it.
29:C46B   8   8   JSR $C631         ; Attempt the attached effects.
29:C46E   8   8   LDA #$01          ; Prepare one.
29:C470   8   8   STA $7FCD90       ; Set the travel flag.
29:C474   8   8   BRA $29:C48A      ; Join the animation tail.
```

### 29:C48E

Move to the second X threshold and start the 30-visit wait

```asm
; Source    M   X   Instruction       Interpretation
29:C48E   8   8   JSL $00D9AF       ; Integrate the movement.
29:C492   8   8   REP #$20          ; Widen A.
29:C494  16   8   LDA $05           ; Load the moved X.
29:C496  16   8   CMP #$0ED0        ; Compare with 3792.
29:C499  16   8   SEP #$20          ; Narrow A while keeping N.
29:C49B   8   8   BMI $29:C4B7      ; Wait for the threshold.
29:C49D   8   8   LDA $11           ; Read the attributes.
29:C49F   8   8   EOR #$40          ; Reverse facing.
29:C4A1   8   8   STA $11           ; Store the new attributes.
29:C4A3   8   8   LDA #$08          ; Select action eight.
29:C4A5   8   8   STA $02           ; Publish the wait.
29:C4A7   8   8   LDA #$09          ; Select pose nine.
29:C4A9   8   8   JSL $08C690       ; Install it.
29:C4AD   8   8   LDA #$00          ; Prepare zero.
29:C4AF   8   8   STA $7FCD90       ; Clear the active effect.
29:C4B3   8   8   LDA #$1E          ; Load 30.
29:C4B5   8   8   STA $33           ; Arm the minimum wait.
29:C4B7   8   8   RTS               ; Return.
```

### 29:C4F5

The reverse leg ends strictly left of X=3680

```asm
; Source    M   X   Instruction       Interpretation
29:C4F5   8   8   JSL $00D9AF       ; Integrate the leftward motion.
29:C4F9   8   8   REP #$20          ; Widen A.
29:C4FB  16   8   LDA $05           ; Load moved X.
29:C4FD  16   8   CMP #$0E60        ; Compare with 3680.
29:C500  16   8   SEP #$20          ; Narrow A while keeping N.
29:C502   8   8   BPL $29:C518      ; Equality or a positive difference keeps moving.
29:C504   8   8   JSL $08E0F0       ; Attempt the effect at the crossing point.
29:C508   8   8   LDA #$0E          ; Select action fourteen.
29:C50A   8   8   STA $02           ; Commit it.
29:C50C   8   8   LDA #$0D          ; Load pose thirteen.
29:C50E   8   8   JSL $08C690       ; Install it.
29:C512   8   8   LDA #$00          ; Prepare zero.
29:C514   8   8   STA $7FCD90       ; Clear the travel flag.
29:C518   8   8   RTS               ; Return.
```

### 29:C546

Wait for the mode-eight window, then join the common route

```asm
; Source    M   X   Instruction       Interpretation
29:C546   8   8   LDA $1F3F         ; Read the window lock.
29:C549   8   8   BMI $29:C56D      ; Negative selects the existing alternate dialogue helper.
29:C54B   8   8   LDA #$14          ; Select action twenty.
29:C54D   8   8   STA $02           ; Commit the first common approach.
29:C54F   8   8   REP #$20          ; Widen A for the velocity.
29:C551  16   8   LDA #$0380        ; Load +896 subpixels.
29:C554  16   8   STA $1A           ; Set horizontal movement.
29:C556  16   8   SEP #$20          ; Restore byte A.
29:C558   8   8   LDA #$40          ; Select the facing bit.
29:C55A   8   8   TSB $11           ; Face right.
29:C55C   8   8   LDA #$06          ; Select pose six.
29:C55E   8   8   JSL $08C690       ; Install it.
29:C562   8   8   JSR $C631         ; Attempt paired attachments.
29:C565   8   8   LDA #$01          ; Load one.
29:C567   8   8   STA $7FCD90       ; Set the active effect flag.
29:C56B   8   8   BRA $29:C570      ; Return before any more dialogue animation.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-shared-29c740.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-pool-f653-3f.md`
- `tools/parity/native_map_programs.py`
- `tools/parity/test_x2_bank29_violen.py`
- `tools/parity/test_x2_bank29_reunion.py`

## Open questions

- The post-combat trial follows stage 05 event 47 with the player active from visit four. It supplies a controlled 2 HP actor and an ID $01 shot from the first weapon slot on visit 922. Aiming places the player at (3735,447). The scan enters mode eight, sets $1F1D and keeps one HP. On 923 the freeze counter is 59. On 983 command $9E is pending. The grounded request on 984 is consumed on 985. Six moves take X from 3760 to 3793 on 990. Timer expiry on 1020 hits the player wait. Action ten starts only on 1056 after $08:B6B4 publishes step eight in the same scan.
- The actor reverses on 1057 with rate -1408. The strict comparison against 3680 accepts X=3677 on 1078. The later animation clears the meter pointer on 1112. Selector $34 is requested on 1152, registers its worker on 1243 and releases the actor into the common approach on 1580. This branch uses $29:C70B during the wait and the existing $29:C740 trail from the post-action test.
- The regression also checks unsupported ground, exact initial boundary 3776 and repeated waits at timer one. The engine has no registered $68 room sequence here. A longer natural fight, a different weapon path or a frozen player can change the handshake. These visit numbers are for the specified launch, independent task and loader acknowledgements.
