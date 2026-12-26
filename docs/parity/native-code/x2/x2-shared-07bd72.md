# X2 — Crystal Snail flash reload, frame mask and expiry

Entry `$07:BD72` at file offset `$03BD72` in the unheadered image. In the live combat tail the push precedes the flash and the time service follows it. D selects the $1D body, DBR=$06 mirrors low WRAM and A and indexes are bytes. A nonzero +$38 reloads +$11 from +$37, clears bits one to three on frame bit one and consumes one count. Expiry restores the original byte in the same call. X and Y survive. A zero count returns with Z set, preserving the old attribute.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Snail body at D | +$37 | 1 | Saved attribute read on every active visit. | `07:BD76`, `07:BD89` |
| Snail body at D | +$38 | 1 | Remaining calls including the accepting visit. | `07:B668`, `07:B68B`, `07:BD72`, `07:BD85` |
| Snail body at D | +$11 | 1 | Transient masked attribute. The later facing merge is separate. | `07:BD78`, `07:BD83`, `07:BD8B` |
| Low WRAM | $09CC | 1 | Bit one controls the attribute mask. | `07:BD7A` |
| Low WRAM | $1F2F | 1 | Damage column used to distinguish ejection. | `07:B67A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B66D` | `1E 85 00` | encoded | `00:851E` | `07:B66C` | Submit CPU request $21 before changing action. |
| `07:B691` | `72 BD` | `07` | `07:BD72` | `07:B690` | Process flash before slow time. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B666

Accepted nonlethal damage starts the clock.

```asm
; Source    M   X   Instruction       Interpretation
07:B666   8   8   LDA #$3C
07:B668   8   8   STA $38           ; Ordinary duration is sixty.
07:B66A   8   8   LDA #$21
07:B66C   8   8   JSL $00851E       ; Submit CPU request $21 before changing action.
07:B670   8   8   LDA #$04
07:B672   8   8   STA $02           ; Select recoil and clear its subphase.
07:B674   8   8   STZ $03
07:B676   8   8   BIT $3A
07:B678   8   8   BMI $07:B68D      ; Already detached retains the short clock.
07:B67A   8   8   LDA $1F2F
07:B67D   8   8   CMP #$0D          ; Column $0D can extend the duration.
07:B67F   8   8   BEQ $07:B685
07:B681   8   8   CMP #$16          ; Column $16 can do so too.
07:B683   8   8   BNE $07:B68D
07:B685   8   8   LDA #$12
07:B687   8   8   STA $02           ; Select ejection.
07:B689   8   8   LDA #$78
07:B68B   8   8   STA $38           ; Replace sixty with 120 before the same tail call.
```

### 07:B690

Existing body caller.

```asm
; Source    M   X   Instruction       Interpretation
07:B690   8   8   JSR $BD72         ; Process flash before slow time.
```

### 07:BD72

Frame mask with immediate expiry restoration.

```asm
; Source    M   X   Instruction       Interpretation
07:BD72   8   8   LDA $38
07:BD74   8   8   BEQ $07:BD8D      ; Zero returns without writing +$11.
07:BD76   8   8   LDA $37
07:BD78   8   8   STA $11           ; Start from the saved byte.
07:BD7A   8   8   LDA $09CC
07:BD7D   8   8   LSR A
07:BD7E   8   8   LSR A             ; Carry takes original frame bit one.
07:BD7F   8   8   BCC $07:BD85
07:BD81   8   8   LDA #$0E
07:BD83   8   8   TRB $11           ; Clear mask $0E on selected frames.
07:BD85   8   8   DEC $38           ; Consume one call.
07:BD87   8   8   BNE $07:BD8D
07:BD89   8   8   LDA $37
07:BD8B   8   8   STA $11           ; Restore the complete saved attribute when the counter reaches zero.
07:BD8D   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `docs/bosses/review/crystal-snail/Timing.md`
- `tools/parity/test_x2_bank07_scene_bosses.py`

## Open questions

- CrystalSnailControl decrements HurtTicks on the accepted damage update and SyncBody tests remaining ticks with frame bit one. Compare the later facing merge separately. The native helper overwrites the entire attribute from +$37 before any mask.
- Probe ordinary and separated bodies on both ejecting columns and neighboring values. After the first flash call the remaining count is 119 or 59. Cross all four low frame states with count zero, one, two and 255. Confirm the transient mask and immediate same-visit restore on count one. The tests intercept only the CPU request and stop before the time helper.
