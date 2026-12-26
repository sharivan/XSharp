# X2 — Zero combat, reflection priority and one-HP exit

Entry `$29:BCF7` at file offset `$14BCF7` in the unheadered image. Combat mode two dispatches to $29:BCE6. D is the $68 actor, DBR=$06, A and indices are bytes. The action selected by +$02 runs before the player contact at $29:BCF3. A literal zero in player HP now inhibits weapon reception. Action $0A selects row zero, otherwise the previous recovery count selects row five when positive or row $1A when clear. $08:D79A masks HP and returns V for reflection, Z for no positive damage. The actor tests V first. A reflected hit replaces facing, cancels the active effect and selects $0A step zero. A damaging hit with less than two HP remaining normalizes the meter to one, writes $1F1D=1 and enters mode eight. Both a lethal subtraction and exactly one remaining HP reach this route.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Current combat action, with $0A overriding the timer. | `29:BCFF`, `29:BD34`, `29:C5A3` |
| Actor at D | +$03 | 1 | Guard substep reset after reflection. | `29:BD36` |
| Actor at D | +$11 | 1 | Facing and palette bits, modified independently. | `29:BD25`, `29:BD2A`, `29:BD54`, `29:BD59`, `29:C5AF`, `29:C5BA`, `29:C5C6` |
| Actor at D | +$28 | 1 | Row selector consumed by the weapon scan. | `29:BD11`, `29:BD15` |
| Actor at D | +$30 | 1 | Hit inhibition set when player HP is literally zero. | `29:BCFD` |
| Actor at D | +$34 | 1 | Saved palette mask from initialization. | `29:C5AD`, `29:C5C4` |
| Actor at D | +$35 | 1 | Recovery timer, tested before damage and decremented after. | `29:BD0B`, `29:BD48`, `29:C59F`, `29:C5BC` |
| Actor at D | +$3A | 1 | One-visit damage indicator cleared before the scan. | `29:BD13` |
| Actor at D | +$3B | 1 | Carry latch checked before a reflection release. | `29:BD1B` |
| Low WRAM | $09FF | 1 | Raw player HP including the update marker. | `29:BCF7` |
| Low WRAM | $1F2D | 1 | Direction supplied by the accepted shot. | `29:BD27`, `29:BD56` |
| Low WRAM | $09CC | 1 | Bit one controls palette clearing while recovering. | `29:C5B1` |
| Long WRAM | $7F:CD90 | 1 | Active effect flag cleared on reflection. | `29:BD2E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:BD16` | `9A D7 08` | encoded | `08:D79A` | `29:BD15` | Scan eligible weapon records from $10D8. |
| `29:BD20` | `3C DC 08` | encoded | `08:DC3C` | `29:BD1F` | Release player control without clearing the local carry byte here. |
| `29:BD4B` | `9F C5` | `29` | `29:C59F` | `29:BD4A` | Consume a tick, including the first on a fresh hit. |
| `29:BD4E` | `59 D8 00` | encoded | `00:D859` | `29:BD4D` | Submit the actor. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:BCF7

Check raw player HP and give the guard action priority

```asm
; Source    M   X   Instruction       Interpretation
29:BCF7   8   8   LDA $09FF         ; Read the full player HP byte after body contact.
29:BCFA   8   8   BNE $29:BCFF      ; Any nonzero value bypasses the inhibit store.
29:BCFC   8   8   INC A             ; A now becomes one.
29:BCFD   8   8   STA $30           ; Set the receiver inhibit byte.
29:BCFF   8   8   LDA $02           ; Read the post-action selector.
29:BD01   8   8   CMP #$0A          ; Test action ten.
29:BD03   8   8   BNE $29:BD09      ; Other actions inspect the old timer.
29:BD05   8   8   LDA #$00          ; Force row zero.
29:BD07   8   8   BRA $29:BD11      ; Skip timer priority.
```

### 29:BD09

Select the receiver row and consume the V response first

```asm
; Source    M   X   Instruction       Interpretation
29:BD09   8   8   LDA #$1A          ; Default to row 26.
29:BD0B   8   8   LDX $35           ; Load the remaining recovery count.
29:BD0D   8   8   BEQ $29:BD11      ; Zero keeps the default.
29:BD0F   8   8   LDA #$05          ; Otherwise select row five.
29:BD11   8   8   STA $28           ; Publish the chosen damage row.
29:BD13   8   8   STZ $3A           ; Clear the per-visit damage latch.
29:BD15   8   8   JSL $08D79A       ; Scan eligible weapon records from $10D8.
29:BD19   8   8   BVC $29:BD3A      ; When V is clear, the existing tail tests Z.
29:BD1B   8   8   LDA $3B           ; Check whether the player was attached.
29:BD1D   8   8   BEQ $29:BD23      ; Skip the release call when clear.
29:BD1F   8   8   JSL $08DC3C       ; Release player control without clearing the local carry byte here.
29:BD23   8   8   LDA #$40          ; Load the facing mask.
29:BD25   8   8   TRB $11           ; Clear the old direction.
29:BD27   8   8   LDA $1F2D         ; Read the incoming-shot side.
29:BD2A   8   8   TSB $11           ; Merge it into the actor attributes.
29:BD2C   8   8   LDA #$00          ; Prepare zero.
29:BD2E   8   8   STA $7FCD90       ; Cancel the active effect flag.
29:BD32   8   8   LDA #$0A          ; Select the guard action.
29:BD34   8   8   STA $02           ; Replace the current action.
29:BD36   8   8   STZ $03           ; Restart at its first step.
29:BD38   8   8   BRA $29:BD4A      ; Skip the damage test and join recovery.
```

### 29:BD46

Rearm on nonterminal damage and run the common recovery tail

```asm
; Source    M   X   Instruction       Interpretation
29:BD46   8   8   LDA #$3C          ; Load 60 after the prior masked HP check admitted at least two.
29:BD48   8   8   STA $35           ; Store the new recovery count.
29:BD4A   8   8   JSR $C59F         ; Consume a tick, including the first on a fresh hit.
29:BD4D   8   8   JSL $00D859       ; Submit the actor.
29:BD51   8   8   RTS               ; Return to the dispatcher.
```

### 29:BD52

Install the shot side before the one-HP mode-eight handoff

```asm
; Source    M   X   Instruction       Interpretation
29:BD52   8   8   LDA #$40          ; Load the facing mask.
29:BD54   8   8   TRB $11           ; Clear the old bit.
29:BD56   8   8   LDA $1F2D         ; Read the shot side.
29:BD59   8   8   TSB $11           ; Install it before the shared exit path normalizes HP.
```

### 29:C59F

Recovery flicker with action two bypass and final normalization

```asm
; Source    M   X   Instruction       Interpretation
29:C59F   8   8   LDA $35           ; Read the post-receiver count.
29:C5A1   8   8   BEQ $29:C5C8      ; A zero leaves attributes untouched.
29:C5A3   8   8   LDA $02           ; Check the current action.
29:C5A5   8   8   CMP #$02          ; Compare with action two.
29:C5A7   8   8   BEQ $29:C5BC      ; This action skips the per-tick flicker.
29:C5A9   8   8   LDA $11           ; Read attributes.
29:C5AB   8   8   AND #$F1          ; Clear bits one through three.
29:C5AD   8   8   ORA $34           ; Restore the saved palette bits.
29:C5AF   8   8   STA $11           ; Save the result before the clock check.
29:C5B1   8   8   LDA $09CC         ; Read the global actor clock.
29:C5B4   8   8   LSR A             ; Discard bit zero.
29:C5B5   8   8   LSR A             ; Put bit one into carry.
29:C5B6   8   8   BCC $29:C5BC      ; Leave the saved bits in place when clear.
29:C5B8   8   8   LDA #$0E          ; Select the palette mask.
29:C5BA   8   8   TRB $11           ; Clear these bits for this visit.
29:C5BC   8   8   DEC $35           ; Decrement regardless of action.
29:C5BE   8   8   BNE $29:C5C8      ; Return before normalization if more ticks remain.
29:C5C0   8   8   LDA $11           ; Reload the current attributes.
29:C5C2   8   8   AND #$F1          ; Remove palette bits.
29:C5C4   8   8   ORA $34           ; Merge the saved bits even on action two.
29:C5C6   8   8   STA $11           ; Save the final normal attributes.
29:C5C8   8   8   RTS               ; Return.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-shared-298083.md`
- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-pool-f653-3f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-2e.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `tools/parity/test_x2_bank29_violen.py`
- `tools/parity/test_x2_bank29_fortress.py`

## Open questions

- The receiver reads row offsets at $06:F3A4 plus twice the row, then a weapon byte in the selected row. Rows zero, five and $1A start at $06:F456, $06:F430 and $06:F74D. For weapon zero, row $1A reflects to shot state four. Row five instead produces a zero-damage hit and shot state eight. The update marker still sets on this latter path. Action $0A takes precedence over a nonzero recovery counter. With raw player HP $80 the inhibit store is skipped, whereas $00 sets it. The action tail at $29:BE17 separately masks HP, so the raw test is a local observation.
- The regression branches from the actual visit 921 of the missing-parts route. It places a first-slot shot for the following weapon pass. From 32 HP, ID $00 reflects, $01 takes one and $0E takes two. An ordinary successful hit reloads 60 then consumes the first recovery tick immediately, leaving 59. An ID $01 hit at three HP leaves $82 in mode two. Both two and one HP enter mode eight with +$27=1. A separate carry control sees $08:DC3C release the player without clearing the actor's +$3B here.
- Module.cs has no $68 controller here. Preserve both V and Z, the high update bit and the order of action, receiver and palette countdown. A zero-damage hit must be distinguished from a miss even when neither rearms the timer. The palette test checks attribute bits only. A displayed color and a second simultaneous shot remain unmeasured.
