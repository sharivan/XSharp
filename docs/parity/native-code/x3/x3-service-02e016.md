# X3 — Palette convergence and delayed completion in X3 boss polling

Static review of X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The direct long calls address ROM $02:E016 (headerless file offset $016016). X is a byte offset and $0008 is a count of words. Each poll compares full 16-bit words before changing any of their three five-bit components. Every different component steps one unit toward its own target. Already equal words alone increment the count. For the 16-color boss calls, carry clears only on a poll starting with the whole row equal. An independent calculation from the two Toxic Seahorse rows at $0C:EF08 and $0C:EF28 gave 13 of 16 words equal entering poll 28 and all 16 leaving it in either direction. With the four-update interval, the last adjustment occurs on update 112 and the first successful check on update 116, counting after timer setup. The same service also handles 112-word and 32-word ranges under a separate gate. The helper saves P, widens only A, relies on callers for wide X/Y and restores P before setting carry explicitly. Binary arithmetic assumes decimal mode clear.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Data-bank low WRAM | $0000 | 2 | Partial BGR555 output. The low five bits hold the adjusted red level, then bits 5 through 9 hold the adjusted green level. | `02:E01F`, `02:E04E`, `02:E071`, `02:E074`, `02:E097` |
| Data-bank low WRAM | $0002 | 2 | Full target word saved after a mismatch and reread when isolating green and blue. | `02:E031`, `02:E051`, `02:E077` |
| Data-bank low WRAM | $0004 | 2 | Current target field in its original bit position, first $001F, then $03E0, then $7C00. Comparisons are unsigned. | `02:E037`, `02:E043`, `02:E057`, `02:E060`, `02:E07D`, `02:E086` |
| Data-bank low WRAM | $0006 | 2 | Original current word, retained until both remaining fields are isolated. | `02:E03D`, `02:E05A`, `02:E080` |
| Data-bank low WRAM | $0008 | 2 | Requested number of 16-bit words. The loop reads both bytes through wide Y, but the final equality test reads the low byte alone. | `13:E7D2`, `13:E883`, `02:E01C`, `02:E0AC`, `13:F805`, `02:E21E`, `02:E237` |
| Data-bank low WRAM | $000A | 2 | Number of entries equal before adjustment. The routine increments a word but tests only its low byte for completion. | `02:E019`, `02:E02B`, `02:E0AF` |
| Data-bank low WRAM | $00A1 | 1 | Written as 1 after every completed pass, including an all-equal pass with no row writes. | `02:E0A9` |
| Data-bank low WRAM | $0300 + X | 2 | Little-endian current BGR555 word. The common $0180 starting index maps 16 entries onto byte addresses $0480 through $049F. | `02:E026`, `02:E03A`, `02:E09A` |
| WRAM bank $7F | $C940 + X | 2 | Target word read through a long indexed address. At X = $0180 the 16 words span $7F:CAC0 through $7F:CADF. | `02:E022` |
| CPU registers | X | 2 | Unsigned byte offset shared by both buffers. Advances by two per word and is not restored on return. | `13:E7D5`, `13:E886`, `02:E022`, `02:E09D`, `02:E09E` |
| CPU registers | Y | 2 | Remaining word count. Decrement follows each comparison or update and finishes at zero. | `02:E01C`, `02:E09F`, `02:E0A0` |
| CPU registers | P | 1 | PHP and PLP bracket the pass. Outgoing bit 0 is 1 for pending and 0 for equal low count bytes. SEP #$30 in the callers does not alter bit 0. | `02:E016`, `02:E0B4`, `02:E0B5`, `02:E0B7`, `02:E0B8`, `13:E7DC`, `13:E7DE` |
| Toxic Seahorse direct page | +$39 | 1 | Polling countdown in body updates. Reaches zero every fourth update and reloads before the call. | `13:E7C5`, `13:E7CB`, `13:E876`, `13:E87C` |
| Toxic Seahorse direct page | +$28 | 1 | Receiver restored to $15 only on completion of the return transition. | `13:E893` |
| Toxic Seahorse direct page | +$26 | 1 | Contact damage restored to two after the receiver update. | `13:E89A` |
| Data-bank low WRAM | $09CB | 1 | The separate two-range wrapper polls only when bits 0 through 2 are all clear. | `02:E1FD`, `02:E200`, `02:E202` |
| Data-bank low WRAM | $1F57 | 1 | Context dependent. The two-range wrapper latches completion in bits 0 and 1. Toxic Seahorse writes its full receiver backup here. | `02:E204`, `02:E20E`, `02:E22E`, `02:E247`, `13:E895` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:E7D9` | `16 E0 02` | encoded | `02:E016` | `13:E7D8` | Toxic Seahorse liquid target, 16 words at byte offset $0180. |
| `13:E88A` | `16 E0 02` | encoded | `02:E016` | `13:E889` | Toxic Seahorse return target at the same offset and count. |
| `02:E02F` | `9D E0` | `02` | `02:E09D` | `02:E02E` | An equal word bypasses the adjustment and store. |
| `02:E0A3` | `1F E0` | `02` | `02:E01F` | `02:E0A2` | Reenter after the one-time counter initialization. |
| `13:F7FD` | `00 F8` | `13` | `13:F800` | `13:F7FC` | The wrapper converts the local return into a long return. |
| `13:F80C` | `16 E0 02` | encoded | `02:E016` | `13:F80B` | Shared row poll for rush recovery. |
| `02:E20C` | `19 E2` | `02` | `02:E219` | `02:E20B` | First range, gated by completion bit 0. |
| `02:E216` | `32 E2` | `02` | `02:E232` | `02:E215` | Second range, gated by completion bit 1. |
| `02:E225` | `16 E0 02` | encoded | `02:E016` | `02:E224` | Range starting at byte offset $0020 with count $70. |
| `02:E23E` | `16 E0 02` | encoded | `02:E016` | `02:E23D` | Same base offset $0180, 32 words instead of 16. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:E7C5

Poll the liquid transition on each fourth body update.

```asm
; Source    M   X   Instruction       Interpretation
13:E7C5   8   8   DEC $39           ; Decrement the body timer armed at four by the target setup.
13:E7C7   8   8   BNE $13:E7F0      ; Return without a poll until the timer reaches zero.
13:E7C9   8   8   LDA #$04
13:E7CB   8   8   STA $39           ; Rearm for four updates before invoking the helper.
13:E7CD   8   8   REP #$30          ; Set 16-bit A and indexes for the count and offset.
13:E7CF  16  16   LDA #$0010
13:E7D2  16  16   STA $0008         ; Write a count of 16 color words.
13:E7D5  16  16   LDX #$0180        ; Select byte offset $0180 in both rows.
13:E7D8  16  16   JSL $02E016       ; Call the shared convergence routine.
13:E7DC  16  16   SEP #$30          ; Restore byte widths without changing carry.
13:E7DE   8   8   BCS $13:E7F0      ; Carry set keeps the body waiting. Clear permits substep 4.
```

### 13:E876

Repeat the poll while recovering normal contact.

```asm
; Source    M   X   Instruction       Interpretation
13:E876   8   8   DEC $39           ; Use the timer armed when the saved row became the target.
13:E878   8   8   BNE $13:E89F      ; The intervening three decrements leave contact settings unchanged.
13:E87A   8   8   LDA #$04
13:E87C   8   8   STA $39           ; Rearm the four-update interval.
13:E87E   8   8   REP #$30          ; Widen A, X and Y.
13:E880  16  16   LDA #$0010
13:E883  16  16   STA $0008         ; Count sixteen words.
13:E886  16  16   LDX #$0180        ; Use the same current and target offsets as the forward transition.
13:E889  16  16   JSL $02E016       ; Test progress toward the original row.
13:E88D  16  16   SEP #$30          ; Restore M8/X8 and preserve carry.
13:E88F   8   8   BCS $13:E89F      ; Do not restore contact on a poll that made the last correction.
13:E891   8   8   LDA #$15
13:E893   8   8   STA $28           ; A clean poll restores receiver $15.
13:E895   8   8   STA $1F57         ; Update the backup receiver.
13:E898   8   8   LDA #$02
13:E89A   8   8   STA $26           ; Restore contact damage to two.
```

### 02:E016

Initialize one pass without changing the caller index width.

```asm
; Source    M   X   Instruction       Interpretation
02:E016  16  16   PHP               ; Save status, including incoming M and X, for both exits.
02:E017  16  16   REP #$20          ; Force 16-bit A only. The caller already selected 16-bit indexes.
02:E019  16  16   STZ $000A         ; Reset the word count of entries already equal.
02:E01C  16  16   LDY $0008         ; Read the word count into Y. The first iteration is unconditional.
```

### 02:E01F

Compare a complete target and current word before adjustment.

```asm
; Source    M   X   Instruction       Interpretation
02:E01F  16  16   STZ $0000         ; Clear the partial output word for this entry.
02:E022  16  16   LDA $7FC940,X     ; Read the bank $7F target with the current byte index.
02:E026  16  16   CMP $0300,X       ; Compare the complete current word via the data bank.
02:E029  16  16   BNE $02:E031      ; On any difference, enter component adjustment without crediting a match.
02:E02B  16  16   INC $000A         ; Increment the equal count only on an initial full-word match.
02:E02E  16  16   JMP $E09D         ; Skip the current-row store for equal entries.
```

### 02:E031

Move the low five bits toward the target.

```asm
; Source    M   X   Instruction       Interpretation
02:E031  16  16   STA $0002         ; Keep the complete target word in scratch.
02:E034  16  16   AND #$001F        ; Isolate red, mask $001F.
02:E037  16  16   STA $0004         ; Save the masked target for unsigned comparison.
02:E03A  16  16   LDA $0300,X
02:E03D  16  16   STA $0006         ; Keep the old current word intact for all three channels.
02:E040  16  16   AND #$001F
02:E043  16  16   CMP $0004         ; Compare the masked current field against the target field.
02:E046  16  16   BEQ $02:E04E      ; Equal red stays unchanged.
02:E048  16  16   BCC $02:E04D      ; Unsigned current below target increments red.
02:E04A  16  16   DEC A             ; Otherwise decrease red by one.
02:E04B  16  16   BRA $02:E04E      ; Join the red result store.
```

### 02:E04D

Increment red only when smaller.

```asm
; Source    M   X   Instruction       Interpretation
02:E04D  16  16   INC A             ; The comparison guarantees this increment cannot carry out of bit 4.
```

### 02:E04E

Save red, then adjust the middle five bits.

```asm
; Source    M   X   Instruction       Interpretation
02:E04E  16  16   STA $0000         ; Start the reconstructed word with red.
02:E051  16  16   LDA $0002
02:E054  16  16   AND #$03E0        ; Mask target green in place with $03E0.
02:E057  16  16   STA $0004         ; Replace the previous target field in scratch.
02:E05A  16  16   LDA $0006
02:E05D  16  16   AND #$03E0        ; Mask the original current green field.
02:E060  16  16   CMP $0004
02:E063  16  16   BEQ $02:E071      ; Equal green goes straight to combination.
02:E065  16  16   BCC $02:E06D      ; Unsigned current below target takes the addition path.
02:E067  16  16   SEC
02:E068  16  16   SBC #$0020        ; Subtract $0020, one unit in bits 5 through 9.
02:E06B  16  16   BRA $02:E071      ; Continue to the shared merge.
```

### 02:E06D

Increase green by one channel unit.

```asm
; Source    M   X   Instruction       Interpretation
02:E06D  16  16   CLC               ; Clear incoming carry explicitly.
02:E06E  16  16   ADC #$0020        ; Add $0020 without crossing the five-bit boundary.
```

### 02:E071

Combine red and green and adjust blue.

```asm
; Source    M   X   Instruction       Interpretation
02:E071  16  16   ORA $0000         ; Merge green with the red result.
02:E074  16  16   STA $0000         ; Save the low ten bits.
02:E077  16  16   LDA $0002
02:E07A  16  16   AND #$7C00        ; Mask target blue with $7C00, excluding bit 15.
02:E07D  16  16   STA $0004         ; Store the masked target blue field.
02:E080  16  16   LDA $0006
02:E083  16  16   AND #$7C00        ; Read blue from the original current word using the same mask.
02:E086  16  16   CMP $0004
02:E089  16  16   BEQ $02:E097      ; Equal blue goes directly to assembly.
02:E08B  16  16   BCC $02:E093      ; Unsigned current below target takes the addition path.
02:E08D  16  16   SEC
02:E08E  16  16   SBC #$0400        ; Subtract $0400, one blue level.
02:E091  16  16   BRA $02:E097      ; Join the final merge.
```

### 02:E093

Increase blue by one channel unit.

```asm
; Source    M   X   Instruction       Interpretation
02:E093  16  16   CLC               ; Exclude any carry from the comparison.
02:E094  16  16   ADC #$0400        ; Add $0400 in the upper five-bit field.
```

### 02:E097

Write the adjusted BGR555 word.

```asm
; Source    M   X   Instruction       Interpretation
02:E097  16  16   ORA $0000         ; Merge blue with the low ten bits. No input contributes bit 15.
02:E09A  16  16   STA $0300,X       ; Write only changed entries to the current row. Even a newly equal word waits for the next poll to count.
```

### 02:E09D

Advance both byte offsets by one color word.

```asm
; Source    M   X   Instruction       Interpretation
02:E09D  16  16   INX               ; First byte increment.
02:E09E  16  16   INX               ; Second byte increment, leaving X at $01A0 after the 16-word boss pass.
02:E09F  16  16   DEY               ; Count down by words, independent of the number equal.
02:E0A0  16  16   BEQ $02:E0A5      ; On zero, finish the pass with Y exhausted.
02:E0A2  16  16   JMP $E01F         ; Otherwise restart at the next target word.
```

### 02:E0A5

Signal the palette pass and compare the low count bytes.

```asm
; Source    M   X   Instruction       Interpretation
02:E0A5  16  16   SEP #$20          ; Narrow only A. X and Y remain wide.
02:E0A7   8  16   LDA #$01
02:E0A9   8  16   STA $00A1         ; Set $00A1 to one even on a fully matched poll.
02:E0AC   8  16   LDA $0008         ; Load only the low byte of the requested count.
02:E0AF   8  16   CMP $000A         ; Compare only the low byte of the preexisting match count.
02:E0B2   8  16   BEQ $02:E0B7      ; Equal low bytes choose the clear-carry exit.
```

### 02:E0B4

Restore saved flags before reporting pending progress.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B4   8  16   PLP               ; PLP restores caller widths and replaces the comparison flags.
```

### 02:E0B5

Return pending.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B5  16  16   SEC               ; Explicitly set carry after restoring P.
02:E0B6  16  16   RTL               ; Return long. X and Y were consumed by the loop.
```

### 02:E0B7

Restore saved flags before reporting completion.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B7   8  16   PLP               ; PLP restores the caller widths, M16/X16 at the reviewed boss sites.
```

### 02:E0B8

Return complete.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B8  16  16   CLC               ; Clear carry explicitly.
02:E0B9  16  16   RTL               ; Return long to the caller, which can narrow widths before testing carry.
```

### 13:F7FC

Expose the row poll through a bank $13 long-call wrapper.

```asm
; Source    M   X   Instruction       Interpretation
13:F7FC   8   8   JSR $F800         ; The Tunnel Rhino path calls the same local word-count setup used by Gravity Beetle.
13:F7FF   8   8   RTL               ; Return to the outer caller without disturbing the carry result.
```

### 13:F800

Forward the result of a 16-word poll unchanged.

```asm
; Source    M   X   Instruction       Interpretation
13:F800   8   8   REP #$30          ; Force both widths to 16 bits.
13:F802  16  16   LDA #$0010
13:F805  16  16   STA $0008         ; Store the same 16-word count as the Toxic Seahorse path.
13:F808  16  16   LDX #$0180        ; Use byte offset $0180 again.
13:F80B  16  16   JSL $02E016       ; Make one poll without a local countdown.
13:F80F  16  16   SEP #$30          ; Reset both widths without changing carry.
13:F811   8   8   RTS               ; Return the completion flag to the local caller.
```

### 02:E1FD

Gate two independent ranges by a shared low-bit test.

```asm
; Source    M   X   Instruction       Interpretation
02:E1FD   8   8   LDA $09CB
02:E200   8   8   AND #$07          ; Mask the low three bits of $09CB.
02:E202   8   8   BNE $02:E218      ; Any set bit skips both polls.
02:E204   8   8   LDA $1F57
02:E207   8   8   BIT #$01
02:E209   8   8   BNE $02:E20E      ; If bit 0 of $1F57 is set, the first range has finished.
02:E20B   8   8   JSR $E219         ; Otherwise process the 112-word range.
02:E20E   8   8   LDA $1F57         ; Reload flags after the first poll.
02:E211   8   8   BIT #$02
02:E213   8   8   BNE $02:E218      ; If bit 1 is already set, skip the second range.
02:E215   8   8   JSR $E232         ; The second range can run on the same invocation as the first, even if the first remains pending.
02:E218   8   8   RTL               ; Return after the eligible checks.
```

### 02:E219

Update 112 words and latch bit 0 only after a clean poll.

```asm
; Source    M   X   Instruction       Interpretation
02:E219   8   8   REP #$30          ; Widen A and both indexes.
02:E21B  16  16   LDA #$0070
02:E21E  16  16   STA $0008         ; Set count $70, equal to 224 bytes.
02:E221  16  16   LDX #$0020        ; Current bytes $0320 through $03FF correspond to targets $7F:C960 through $7F:CA3F.
02:E224  16  16   JSL $02E016       ; Step this range using the same comparison and adjustment code.
02:E228  16  16   SEP #$30          ; Restore byte widths and preserve carry.
02:E22A   8   8   BCS $02:E231      ; A pending result leaves bit 0 clear.
02:E22C   8   8   LDA #$01
02:E22E   8   8   TSB $1F57         ; Set only bit 0 upon completion.
02:E231   8   8   RTS
```

### 02:E232

Update 32 words starting at the same boss row offset.

```asm
; Source    M   X   Instruction       Interpretation
02:E232   8   8   REP #$30          ; Widen A and both indexes.
02:E234  16  16   LDA #$0020
02:E237  16  16   STA $0008         ; Set count $20, twice the Toxic Seahorse row length.
02:E23A  16  16   LDX #$0180        ; Use current bytes $0480 through $04BF and target bytes $7F:CAC0 through $7F:CAFF.
02:E23D  16  16   JSL $02E016       ; Poll both rows as one range.
02:E241  16  16   SEP #$30          ; Restore byte widths and preserve carry.
02:E243   8   8   BCS $02:E24A      ; A pending result leaves bit 1 clear.
02:E245   8   8   LDA #$02
02:E247   8   8   TSB $1F57         ; Set only bit 1 upon completion.
02:E24A   8   8   RTS
```

## Sources

- `docs/bosses/review/toxic-seahorse/Palette.md`
- `docs/bosses/review/gravity-beetle/README.md`
- `docs/bosses/review/tunnel-rhino/Art.md`
- `XSharp.Bosses.X3/Controllers/ToxicSeahorsePalette.cs`
- `XSharp.Bosses.X3/Controllers/ToxicSeahorseControl.cs`
- `XSharp.Bosses.X3/X3RushPalette.cs`
- `XSharp.Tests/X3ToxicSeahorsePaletteTests.cs`
- `docs/parity/native-code/x3/x3-toxic-seahorse.md`

## Open questions

- The reviewed counts are 16, 32 and 112. With 16-bit indexes, zero would underflow Y on the first decrement and run 65,536 iterations. For larger counts, completion uses only the low bytes, so a multiple of 256 unequal words could still clear carry. No such input is established here.
- Equality includes bit 15, but reconstruction of a differing word strips that bit. A target with bit 15 set cannot be reached through adjustment. ToxicSeahorsePalette.Tick and X3RushPalette.Restore adjust the starting word in place, retaining bit 15. The two Toxic Seahorse source rows have that bit clear in every word, so this static distinction does not change the calculated transition.
- Absolute low-memory operands depend on the caller data bank mapping low WRAM. The helper uses an explicit bank $7F for targets. The consumer of the $00A1 request, transfer timing, data bank setup and scheduling of $09CB are outside these spans. No display, emulation, managed test or live fight was run.
