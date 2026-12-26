# X2 — Death palette clock and independent five-bit saturation

Entry `$08:C253` at file offset `$044253` in the unheadered image. The existing $08:A632 player death review identifies the burst clock. The second clock at +$4F begins at 60 and reloads three. Its short palette call arrives with D=$09D8, DBR=$06 and M8/X8. After REP #$30 it processes all 256 words from $04FE down to $0300. Each of the three five-bit fields advances by one unless already 31. TSB merges the green and blue fields into scratch without retaining source bit 15. The final byte INC signals $00A1 once per complete pass, including passes over white. RTS leaves M8/X8, X=$FE, Y unchanged and N/Z from the request byte. No device write occurs here.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at $09D8 | +$4F | 1 | Palette delay. Initial 60 and subsequent 3. | `08:A6F7`, `08:A6FD` |
| Low WRAM | $0000 | 2 | Original color for repeated masking. | `08:C25B`, `08:C26D`, `08:C27F` |
| Low WRAM | $0002 | 2 | Reassembled color scratch. | `08:C25E`, `08:C26A`, `08:C27C`, `08:C28E`, `08:C291` |
| Low WRAM | $00A1 | 1 | Full palette publication request. | `08:C29D` |
| Low WRAM | $0300 | 512 | 256 little-endian palette words. | `08:C258`, `08:C294` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:A700` | `53 C2` | `08` | `08:C253` | `08:A6FF` | Brighten all 256 shadow words. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:A6F7

Phase four continuation from the death particle review.

```asm
; Source    M   X   Instruction       Interpretation
08:A6F7   8   8   DEC $4F           ; Predecrement the palette delay independently of +$8B.
08:A6F9   8   8   BNE $08:A702      ; A nonzero result skips this pass.
08:A6FB   8   8   LDA #$03
08:A6FD   8   8   STA $4F           ; Reload three before checking the particle group timer.
08:A6FF   8   8   JSR $C253         ; Brighten all 256 shadow words.
```

### 08:C253

Load the original word and advance the red component.

```asm
; Source    M   X   Instruction       Interpretation
08:C253   8   8   REP #$30          ; Widen accumulator and indexes.
08:C255  16  16   LDX #$01FE        ; Start at the last even displacement.
08:C258  16  16   LDA $0300,X       ; Read one shadow color.
08:C25B  16  16   STA $0000         ; Save the original for all three masks.
08:C25E  16  16   STZ $0002         ; Clear the output scratch word.
08:C261  16  16   AND #$001F
08:C264  16  16   CMP #$001F        ; A full red field bypasses INC.
08:C267  16  16   BEQ $08:C26A
08:C269  16  16   INC A
08:C26A  16  16   STA $0002         ; Install red as the first field.
```

### 08:C26D

Advance the two high components independently.

```asm
; Source    M   X   Instruction       Interpretation
08:C26D  16  16   LDA $0000
08:C270  16  16   AND #$03E0        ; Extract bits 5 through 9.
08:C273  16  16   CMP #$03E0
08:C276  16  16   BEQ $08:C27C
08:C278  16  16   CLC
08:C279  16  16   ADC #$0020        ; Add one at green precision.
08:C27C  16  16   TSB $0002         ; Set the green field in the partial result.
08:C27F  16  16   LDA $0000
08:C282  16  16   AND #$7C00        ; Extract bits 10 through 14, discarding bit 15.
08:C285  16  16   CMP #$7C00
08:C288  16  16   BEQ $08:C28E
08:C28A  16  16   CLC
08:C28B  16  16   ADC #$0400        ; Add one at blue precision.
08:C28E  16  16   TSB $0002         ; Combine the blue result.
```

### 08:C291

Publish each word then request a transfer.

```asm
; Source    M   X   Instruction       Interpretation
08:C291  16  16   LDA $0002
08:C294  16  16   STA $0300,X       ; Write the rebuilt color back in place.
08:C297  16  16   DEX
08:C298  16  16   DEX
08:C299  16  16   BPL $08:C258      ; Stop after the word at zero when X wraps to $FFFE.
08:C29B  16  16   SEP #$30          ; Narrow both register classes.
08:C29D   8   8   INC $00A1         ; Increment the request as one byte. Overflow wraps to zero.
08:C2A0   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-pool-f653-0e.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x1/x1-shared-819c85.md`
- `tools/parity/test_x1_control_transfers.py`
- `XSharp/Engine/BaseEngine.cs`
- `tools/parity/test_x2_bank08_player.py`

## Open questions

- The existing cross-game check links this component step to X1 $81:9C85 and X3 $04:B4C0. In X2 the independent 160 admitted updates run 34 passes at steps 60, 63 through 159. A black word reaches $7FFF at step 150. The caller still requests three more passes. This holds with the object pool full at every burst, no intervening palette writes or interrupt consumption and only $00:8707 substituted.
- A separate synthetic pass checks the exact descending order, all component values, bit-15 removal and byte request wrap from $FF to zero. End-of-update shadow state alone cannot establish which passes reach CGRAM.
- BaseEngine.StartDyingEffect schedules a 132-frame fade to white. Its counter and color interpolation need a separate comparison against the 60-update delay, discrete 3-update component clock and later transition to phase six. Check whether host animation completion enters at the same relative point before treating the durations as directly comparable.
