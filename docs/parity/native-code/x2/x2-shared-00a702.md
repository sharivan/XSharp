# X2 — An expanding and contracting pair of indirect window pages

Entry `$00:A702` at file offset `$002702` in the unheadered image. The $05/7 continuation dispatches six byte offsets with D=0, DBR=$06, M8/X8 and binary arithmetic. A nonzero $1F54 starts an expansion with 20 calls at heights $02 through $4E in steps of four. The following durations are 50, 360 and 28 substate visits. The return sweep uses $52 through $06 in steps of minus four, then clears the brightness shadow and sets $1F54 to $FF. The row writer uses absolute scratch and long destinations. For each reviewed height h, let k be 112 minus floor(h/2). Pages $7F:E000 and $7F:E100 receive $FF and zero respectively at offsets zero through k. The next h offsets have the opposite values. A final exterior run replaces the last provisional interior byte and runs through offset 225. The tail at offsets 226 through 255 is untouched.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page $0000 | $D2 | 1 | Outer group offset. | `00:A250`, `00:A34F` |
| Direct page $0000 | $D3 | 1 | Setup, active or handoff offset. | `00:A25B`, `00:A348`, `00:A351` |
| Direct page $0000 | $D4 | 1 | Six even offsets zero through $0A. | `00:A2A7`, `00:A2C9`, `00:A2F1`, `00:A308`, `00:A31E`, `00:A32B`, `00:A34A` |
| Direct page $0000 | $E0 | 2 | Low byte holds heights or short waits. Both bytes hold the 360-visit wait. | `00:A2C5`, `00:A2CC`, `00:A2D6`, `00:A2ED`, `00:A2F4`, `00:A302`, `00:A30D`, `00:A31A`, `00:A321`, `00:A327`, `00:A32E`, `00:A338` |
| Low WRAM | $0000 | 1 | Interior height h. | `00:A702`, `00:A730`, `00:A743` |
| Low WRAM | $0001 | 1 | Unsigned half height. | `00:A706`, `00:A70C` |
| Low WRAM | $0002 | 1 | Value to repeat in the first page. | `00:A714`, `00:A724`, `00:A738`, `00:A74C` |
| Low WRAM | $0003 | 1 | Value to repeat in the second page. | `00:A717`, `00:A729`, `00:A73B`, `00:A759` |
| Low WRAM | $0004 | 1 | k, the last initial exterior row index. | `00:A70F`, `00:A71C`, `00:A72C`, `00:A73E`, `00:A747` |
| Low WRAM | $00B4 | 1 | Brightness shadow cleared on completion. | `00:A33E` |
| Low WRAM | $1F53 | 1 | Scene signal one at the start of the word timer, $FF at its end. | `00:A2FA`, `00:A315` |
| Low WRAM | $1F54 | 1 | Admission and completion signal. | `00:A2BE`, `00:A343` |
| Bank $7F | $E000 | 226 | First page, exterior $FF and interior zero. One overlapping byte. | `00:A74F` |
| Bank $7F | $E100 | 226 | Second page, exterior zero and interior $FF. One overlapping byte. | `00:A75C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A255` | `5B A2` | `00` | `00:A25B` | `00:A252` | First group. |
| `00:A260` | `66 A2` | `00` | `00:A266` | `00:A25D` | Setup and checkpoint-seven continuation. |
| `00:A262` | `A7 A2` | `00` | `00:A2A7` | `00:A25D` | Run one of six substates. |
| `00:A264` | `4D A3` | `00` | `00:A34D` | `00:A25D` | Handoff. |
| `00:A2B2` | `BE A2` | `00` | `00:A2BE` | `00:A2A9` | Wait for the signal. |
| `00:A2B4` | `CC A2` | `00` | `00:A2CC` | `00:A2A9` | Increase the height. |
| `00:A2B6` | `F4 A2` | `00` | `00:A2F4` | `00:A2A9` | Byte wait of 50. |
| `00:A2B8` | `0B A3` | `00` | `00:A30B` | `00:A2A9` | Word wait of 360. |
| `00:A2BA` | `21 A3` | `00` | `00:A321` | `00:A2A9` | Byte wait of 28. |
| `00:A2BC` | `2E A3` | `00` | `00:A32E` | `00:A2A9` | Decrease the height. |
| `00:A2AD` | `73 CE` | `00` | `00:CE73` | `00:A2AC` | Object pass can post $1F54 after this visit has tested it. |
| `00:A2B0` | `5A D2` | `00` | `00:D25A` | `00:A2AF` | Tail-call display packing, retaining the original caller address. |
| `00:A2CF` | `02 A7` | `00` | `00:A702` | `00:A2CE` | Build both pages from the current byte in A. |
| `00:A2DF` | `C6 A6` | `00` | `00:A6C6` | `00:A2DE` | Try role $02 through the allocator described in x2-shared-00a6ed. |
| `00:A2E4` | `C6 A6` | `00` | `00:A6C6` | `00:A2E3` | Try role $06 independently of prior success. |
| `00:A2E9` | `C6 A6` | `00` | `00:A6C6` | `00:A2E8` | Try role $0C without a local retry. |
| `00:A331` | `02 A7` | `00` | `00:A702` | `00:A330` | Rebuild both pages from the current height. |
| `00:A720` | `4A A7` | `00` | `00:A74A` | `00:A71F` | First paired run starts at zero and writes k+1 bytes per page. |
| `00:A734` | `4A A7` | `00` | `00:A74A` | `00:A733` | Write h+1 bytes to each page. One byte per page will be replaced. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A250

Existing outer selector for the mode-six sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:A250   8   8   LDX $D2
00:A252   8   8   JMP ($A255,X)     ; D2 zero selects the group that loaded stage five.
```

### 00:A25B

Select the setup, the active phase or the handoff.

```asm
; Source    M   X   Instruction       Interpretation
00:A25B   8   8   LDX $D3
00:A25D   8   8   JMP ($A260,X)     ; Use the D3 byte offset into the program-bank table.
```

### 00:A2A7

All six handlers return before object processing.

```asm
; Source    M   X   Instruction       Interpretation
00:A2A7   8   8   LDX $D4           ; Load D4 as a byte offset.
00:A2A9   8   8   JSR ($A2B2,X)     ; JSR through the third table.
00:A2AC   8   8   JSR $CE73         ; Object pass can post $1F54 after this visit has tested it.
00:A2AF   8   8   JMP $D25A         ; Tail-call display packing, retaining the original caller address.
```

### 00:A2BE

Wait until the signal is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
00:A2BE   8   8   LDA $1F54
00:A2C1   8   8   BEQ $00:A2CB      ; Return with substate zero until a writer posts.
00:A2C3   8   8   LDA #$02
00:A2C5   8   8   STA $E0           ; Use two as the first height.
00:A2C7   8   8   LDA #$02
00:A2C9   8   8   STA $D4           ; Arm the increasing pass without writing rows on this call.
00:A2CB   8   8   RTS
```

### 00:A2CC

Twenty increasing heights. The terminal value is checked after adding.

```asm
; Source    M   X   Instruction       Interpretation
00:A2CC   8   8   LDA $E0
00:A2CE   8   8   JSR $A702         ; Build both pages from the current byte in A.
00:A2D1   8   8   LDA $E0           ; Reload the height. The writer returns A zero.
00:A2D3   8   8   CLC
00:A2D4   8   8   ADC #$04
00:A2D6   8   8   STA $E0           ; Store height plus four.
00:A2D8   8   8   CMP #$52
00:A2DA   8   8   BNE $00:A2F3      ; Continue unless the new value is exactly $52.
00:A2DC   8   8   LDA #$02
00:A2DE   8   8   JSR $A6C6         ; Try role $02 through the allocator described in x2-shared-00a6ed.
00:A2E1   8   8   LDA #$06
00:A2E3   8   8   JSR $A6C6         ; Try role $06 independently of prior success.
00:A2E6   8   8   LDA #$0C
00:A2E8   8   8   JSR $A6C6         ; Try role $0C without a local retry.
00:A2EB   8   8   LDA #$32
00:A2ED   8   8   STA $E0           ; Replace the height with a 50-visit byte timer.
00:A2EF   8   8   LDA #$04
00:A2F1   8   8   STA $D4           ; Select the first wait.
00:A2F3   8   8   RTS
```

### 00:A2F4

First byte wait.

```asm
; Source    M   X   Instruction       Interpretation
00:A2F4   8   8   DEC $E0           ; Decrement only $E0.
00:A2F6   8   8   BNE $00:A30A
00:A2F8   8   8   LDA #$01
00:A2FA   8   8   STA $1F53         ; Post one when the byte reaches zero.
00:A2FD   8   8   REP #$20
00:A2FF  16   8   LDA #$0168
00:A302  16   8   STA $E0           ; Write 360 to $E0 and $E1 as a word.
00:A304  16   8   SEP #$20
00:A306   8   8   LDA #$06
00:A308   8   8   STA $D4           ; Select the long wait.
00:A30A   8   8   RTS
```

### 00:A30B

Word wait. Restoring byte A does not change Z.

```asm
; Source    M   X   Instruction       Interpretation
00:A30B   8   8   REP #$20
00:A30D  16   8   DEC $E0           ; Decrement both bytes, including when the low byte is zero.
00:A30F  16   8   SEP #$20
00:A311   8   8   BNE $00:A320      ; Wait for the whole word to reach zero.
00:A313   8   8   LDA #$FF
00:A315   8   8   STA $1F53         ; Replace the signal with $FF.
00:A318   8   8   LDA #$1C
00:A31A   8   8   STA $E0           ; Install 28 in the low byte. The high byte just reached zero.
00:A31C   8   8   LDA #$08
00:A31E   8   8   STA $D4           ; Select the short wait.
00:A320   8   8   RTS
```

### 00:A321

Second byte wait.

```asm
; Source    M   X   Instruction       Interpretation
00:A321   8   8   DEC $E0
00:A323   8   8   BNE $00:A32D      ; On nonzero, continue waiting.
00:A325   8   8   LDA #$52
00:A327   8   8   STA $E0           ; The first descending height is $52, four greater than the last ascending height.
00:A329   8   8   LDA #$0A
00:A32B   8   8   STA $D4           ; Select the descending pass.
00:A32D   8   8   RTS
```

### 00:A32E

Twenty decreasing heights. The last writer receives six.

```asm
; Source    M   X   Instruction       Interpretation
00:A32E   8   8   LDA $E0
00:A330   8   8   JSR $A702         ; Rebuild both pages from the current height.
00:A333   8   8   LDA $E0
00:A335   8   8   SEC
00:A336   8   8   SBC #$04
00:A338   8   8   STA $E0           ; Subtract four after the writer returns.
00:A33A   8   8   CMP #$02
00:A33C   8   8   BNE $00:A34C      ; Only exact equality with two completes the sweep.
00:A33E   8   8   STZ $00B4         ; Clear the brightness shadow before the phase change.
00:A341   8   8   LDA #$FF
00:A343   8   8   STA $1F54         ; Replace the original admission signal with $FF.
00:A346   8   8   LDA #$04
00:A348   8   8   STA $D3           ; Select the handoff for the next dispatch.
00:A34A   8   8   STZ $D4           ; Clear the inner offset.
00:A34C   8   8   RTS
```

### 00:A34D

Next call selects the second group.

```asm
; Source    M   X   Instruction       Interpretation
00:A34D   8   8   LDA #$02
00:A34F   8   8   STA $D2           ; Write two to D2.
00:A351   8   8   STZ $D3           ; Reset both inner offsets.
00:A353   8   8   STZ $D4
00:A355   8   8   RTS
```

### 00:A702

The row writer enters with byte A, X and Y.

```asm
; Source    M   X   Instruction       Interpretation
00:A702   8   8   STA $0000         ; Save h, the requested interior height.
00:A705   8   8   LSR A             ; Unsigned shift produces floor(h/2).
00:A706   8   8   STA $0001
00:A709   8   8   LDA #$70
00:A70B   8   8   SEC
00:A70C   8   8   SBC $0001         ; Compute k = 112 minus the half height.
00:A70F   8   8   STA $0004         ; Save k. Every tested height keeps it nonnegative.
00:A712   8   8   LDA #$FF
00:A714   8   8   STA $0002         ; Exterior first-page byte is $FF.
00:A717   8   8   STZ $0003         ; Exterior second-page byte is zero.
00:A71A   8   8   LDX #$00
00:A71C   8   8   LDY $0004
00:A71F   8   8   JSR $A74A         ; First paired run starts at zero and writes k+1 bytes per page.
00:A722   8   8   LDA #$00
00:A724   8   8   STA $0002         ; Interior first-page byte is zero.
00:A727   8   8   LDA #$FF
00:A729   8   8   STA $0003         ; Interior second-page byte is $FF.
00:A72C   8   8   LDX $0004
00:A72F   8   8   INX               ; Start at k+1.
00:A730   8   8   LDY $0000
00:A733   8   8   JSR $A74A         ; Write h+1 bytes to each page. One byte per page will be replaced.
00:A736   8   8   LDA #$FF
00:A738   8   8   STA $0002         ; Restore the first exterior value.
00:A73B   8   8   STZ $0003         ; Restore the second exterior value.
00:A73E   8   8   LDA $0004
00:A741   8   8   INC A
00:A742   8   8   CLC
00:A743   8   8   ADC $0000         ; Compute k+1+h. C clears for these heights. V reflects the signed crossing at 128.
00:A746   8   8   TAX               ; This position is exactly the last interior write.
00:A747   8   8   LDY $0004         ; Fall through for the last k+1 bytes. No new return address.
```

### 00:A74A

Three paired runs. The first two RTS instructions reached dynamically return inside the writer.

```asm
; Source    M   X   Instruction       Interpretation
00:A74A   8   8   PHX               ; Save offset X and loop argument Y for the second page.
00:A74B   8   8   PHY
00:A74C   8   8   LDA $0002
00:A74F   8   8   STA $7FE000,X     ; First-page writes always include the starting offset.
00:A753   8   8   INX
00:A754   8   8   DEY
00:A755   8   8   BPL $00:A74F      ; Branch while signed Y is nonnegative after DEY.
00:A757   8   8   PLY
00:A758   8   8   PLX               ; Restore the original offset after restoring Y.
00:A759   8   8   LDA $0003
00:A75C   8   8   STA $7FE100,X     ; Write the second page at identical offsets.
00:A760   8   8   INX
00:A761   8   8   DEY
00:A762   8   8   BPL $00:A75C      ; The final DEY gives Y=$FF, N set and Z clear for the reviewed counts.
00:A764   8   8   RTS               ; The fallthrough run returns to the original caller with A=0, X=$E2 and Y=$FF. C and V are from the last ADC.
```

## Sources

- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `XSharpShared/Engine/Players/X2/X2GigaWindowControl.cs`
- `XSharpShared/Graphics/Snes/SnesHdmaTable.cs`
- `tools/parity/test_x2_bank00_services.py`

## Open questions

- X2GigaWindowControl.Step computes separate player-centered window rows with its own radius and extended-window logic. This scene instead overwrites fixed $7F pages based on height alone. The two indirect byte streams use pointer lists described in x2-shared-00a6ed. Direct HDMA decoding alone cannot resolve their data.
- Check all 21 distinct heights, the twice-written boundary and 30 untouched bytes per page. Check that allocation requests use roles $02, $06 and $0C in that order. The isolated sequence from the first admitted gate through the brightness clear takes 479 dispatches, then one more selects the next group. The sequence test stops before the object and packing calls. No frame-time inference follows.
- The arithmetic assumes the even heights produced here and binary mode. DEC on a zero countdown wraps at eight or sixteen bits, verified independently. The row loop uses signed BPL and has no arbitrary-height validation. Capture actual NMI interleaving and allocation results before asserting which of the 256 indirect entries are visible.
