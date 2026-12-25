# X3 — Ladder-body mount probes and signed horizontal alignment

In the X3 USA player update, $04:B723 samples material $12 at integer X, X+8, then X-8. All attempts share the row selected by player +$B6, either Y or Y+4. Success is returned in Z, while A and +$86 contain the last signed horizontal offset even on failure. Grounded, rising, falling and airborne charge requests all save $2A in +$4E before choosing mount action $24. That saved byte is the next action ID. The first mount pass sign-extends +$86, adds it to integer X and centers the resulting 16-pixel column without changing the fractional byte. On the animation marker, the mount handler installs action $2A through $04:B900 and returns. These findings come from static control flow only.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D = $09D8 | +$03 | 1 | The initial mount pass changes this phase from zero to one. Subsequent passes preserve the aligned position. | `04:9E9D`, `04:9EA1` |
| Player D = $09D8 | +$04 | 3 | Horizontal 16.8 position. The signed offset and cell-centering operations affect the integer word at +$05, preserving the fraction at +$04. | `04:9EB5`, `04:9EB7`, `04:9EBB`, `04:9EC2` |
| Player D = $09D8 | +$0F | 1 | Animation marker. A set bit 7 takes the saved-action path. | `04:9ECF`, `04:9ED1` |
| Player D = $09D8 | +$29 | 1 | Signed horizontal sample offset in pixels, successively $00, $08 and $F8 until a match. | `04:B72F`, `04:B73A`, `04:B745`, `04:B74D` |
| Player D = $09D8 | +$2A | 1 | Signed vertical sample displacement in whole pixels. The mount sets zero or +4 once before testing the three columns. | `04:B729`, `04:B72D` |
| Player D = $09D8 | +$37 | 1 | High byte of held input. Mask $08 enables the Up request. | `04:84B6`, `04:85A1`, `04:85A3`, `04:9905`, `04:9A5A` |
| Player D = $09D8 | +$4E | 1 | Continuation action ID $2A. The marker path loads it without decrementing and passes it directly to the action setter. | `04:85AE`, `04:9918`, `04:9A6D`, `04:9ED3`, `04:9ED5` |
| Player D = $09D8 | +$50 | 1 | Animation timing byte cleared once before initializing selector $76. | `04:9EC8` |
| Player D = $09D8 | +$7E | 1 | The two charge paths clear bit 0. The material gate called at $04:B731 checks bit 4 independently. | `04:9CF9`, `04:B731` |
| Player D = $09D8 | +$79 | 2 | Word cleared during mount initialization before switching A back to eight bits. Further meaning is unresolved. | `04:9EC4` |
| Player D = $09D8 | +$86 | 1 | Last horizontal offset, including $F8 on a total miss. The mount code masks the adjacent byte from the word read and sign-extends bit 7. | `04:B74F`, `04:9EA8`, `04:9EAA`, `04:9EAD`, `04:9EB2` |
| Player D = $09D8 | +$B6 | 1 | The player selector at $0A8E chooses Y when zero and Y+4 otherwise. | `04:B723`, `04:B725` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:84BB` | `23 B7` | `04` | `04:B723` | `04:84BA` | Jump-path call before movement. |
| `04:85A8` | `23 B7` | `04` | `04:B723` | `04:85A7` | Fall-path call after movement. |
| `04:85B1` | `9D A8` | `04` | `04:A89D` | `04:85B0` | Fall path selects the same mount setter. |
| `04:990C` | `23 B7` | `04` | `04:B723` | `04:990B` | First aerial charge continuation calls the same probe. |
| `04:9A61` | `23 B7` | `04` | `04:B723` | `04:9A60` | Second aerial charge continuation calls the same probe. |
| `04:B732` | `AD B5` | `04` | `04:B5AD` | `04:B731` | First gated sample at the anchor X. |
| `04:B73D` | `AD B5` | `04` | `04:B5AD` | `04:B73C` | Second gated sample, +8 pixels horizontally. |
| `04:B748` | `AD B5` | `04` | `04:B5AD` | `04:B747` | Last gated sample, -8 pixels horizontally. |
| `04:9ED6` | `00 B9` | `04` | `04:B900` | `04:9ED5` | Write the action selected by the saved follow-up byte and clear its phase. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:84B6

Check the held Up bit during ascent. The taken Jump bit test at $04:84AE preserved A from +$37.

```asm
; Source    M   X   Instruction       Interpretation
04:84B6   8   8   BIT #$08
04:84B8   8   8   BEQ $04:84C6      ; Up clear proceeds to ordinary movement at $84C6.
04:84BA   8   8   JSR $B723         ; Test for attachment before the horizontal and vertical motion updates.
04:84BD   8   8   BNE $04:84C6      ; Z clear continues normal ascent. Otherwise $84BF-$84C3 saves $2A at +$4E and requests mount through $A89D.
```

### 04:859F

During ordinary fall, test the same material after the movement calls at $04:8599 and $04:859C.

```asm
; Source    M   X   Instruction       Interpretation
04:859F   8   8   SEP #$20          ; Use the byte input view. Index registers remain in byte mode.
04:85A1   8   8   LDA $37
04:85A3   8   8   BIT #$08
04:85A5   8   8   BEQ $04:85B3      ; Without held Up, skip the ladder service.
04:85A7   8   8   JSR $B723         ; Probe at the post-motion position.
04:85AA   8   8   BNE $04:85B3      ; Only Z set accepts the transition.
04:85AC   8   8   LDA #$2A
04:85AE   8   8   STA $4E           ; Write continuation ID $2A. The mount handler reads this value directly as its next action.
04:85B0   8   8   JMP $A89D         ; Transfer to the same mount setter as ascent.
```

### 04:9905

The first airborne charge path adds state cleanup to a successful upward mount.

```asm
; Source    M   X   Instruction       Interpretation
04:9905   8   8   LDA $37
04:9907   8   8   BIT #$08
04:9909   8   8   BEQ $04:991D      ; No held Up means no ladder test.
04:990B   8   8   JSR $B723         ; Reuse the same three-point service.
04:990E   8   8   BNE $04:991D      ; On miss, continue with the existing charge path.
04:9910   8   8   JSR $9C31         ; Invoke the first charge-state helper before selecting the mount.
04:9913   8   8   JSR $9CF7         ; Clear bit 0 of +$7E through the shared helper.
04:9916   8   8   LDA #$2A
04:9918   8   8   STA $4E           ; Record the climbing action to use after the mount marker.
04:991A   8   8   JMP $A89D         ; Request action $24.
```

### 04:9A5A

The second airborne charge path uses a different cleanup call before the same mount.

```asm
; Source    M   X   Instruction       Interpretation
04:9A5A   8   8   LDA $37
04:9A5C   8   8   BIT #$08
04:9A5E   8   8   BEQ $04:9A72      ; Skip on released Up.
04:9A60   8   8   JSR $B723         ; Test the ladder material at the player's anchor row.
04:9A63   8   8   BNE $04:9A72      ; A miss leaves this branch without a mount request.
04:9A65   8   8   JSR $9C51         ; This path calls $9C51 instead of $9C31.
04:9A68   8   8   JSR $9CF7         ; Clear the same low flag bit after the charge-specific helper.
04:9A6B   8   8   LDA #$2A
04:9A6D   8   8   STA $4E           ; Preserve the same follow-up ID.
04:9A6F   8   8   JMP $A89D         ; Request the shared mount action.
```

### 04:9CF7

Isolate the common charge-path flag clear.

```asm
; Source    M   X   Instruction       Interpretation
04:9CF7   8   8   LDA #$01
04:9CF9   8   8   TRB $7E           ; Clear only bit 0. The material gate below uses a different bit of +$7E.
04:9CFB   8   8   RTS
```

### 04:B723

Choose the row for all three possible body probes.

```asm
; Source    M   X   Instruction       Interpretation
04:B723   8   8   LDA $B6           ; Read the player selector, at $0A8E when D is $09D8.
04:B725   8   8   BEQ $04:B72D      ; The zero case uses the integer anchor Y with no adjustment.
04:B727   8   8   LDA #$04
04:B729   8   8   STA $2A           ; Otherwise add four pixels to Y for all horizontal candidates.
04:B72B   8   8   BRA $04:B72F      ; Join the common center probe.
```

### 04:B72D

Test center, right, then left. Preserve the final CMP flags across the offset copy.

```asm
; Source    M   X   Instruction       Interpretation
04:B72D   8   8   STZ $2A           ; The default row has zero vertical displacement.
04:B72F   8   8   STZ $29           ; Begin at the unshifted integer X coordinate.
04:B731   8   8   JSR $B5AD         ; Sample the center first. At $04:B5AD, +$7E bit 4 forces result zero. Otherwise $04:BE4F adds signed pixel offsets +$29 and +$2A to integer X and Y via $04:BE69. The map sampler restores incoming register widths.
04:B734   8   8   CMP #$12          ; Only material $12 admits a body mount.
04:B736   8   8   BEQ $04:B74C      ; A center match selects offset zero immediately.
04:B738   8   8   LDA #$08
04:B73A   8   8   STA $29           ; Prepare the candidate eight pixels to the right.
04:B73C   8   8   JSR $B5AD         ; Repeat the gated material lookup.
04:B73F   8   8   CMP #$12
04:B741   8   8   BEQ $04:B74C      ; An accepted right-hand candidate prevents any left probe.
04:B743   8   8   LDA #$F8
04:B745   8   8   STA $29           ; Use byte $F8 for the signed offset -8.
04:B747   8   8   JSR $B5AD         ; The left-hand sample is the last attempt.
04:B74A   8   8   CMP #$12          ; The last comparison also supplies the flags on total failure.
04:B74C   8   8   PHP               ; Save the comparison status before LDA changes N and Z.
04:B74D   8   8   LDA $29
04:B74F   8   8   STA $86           ; Copy the last tested offset even when no sample matched.
04:B751   8   8   PLP               ; Restore the comparison result and the incoming byte widths. A is still the offset.
```

### 04:B752

Return with the status saved at $04:B74C.

```asm
; Source    M   X   Instruction       Interpretation
04:B752   8   8   RTS               ; Callers branch on restored Z. A successful +8 probe leaves nonzero A, while a failed search leaves $F8.
```

### 04:9E9D

Action $24 at table word $04:826F centers the selected column once and waits for a marker.

```asm
; Source    M   X   Instruction       Interpretation
04:9E9D   8   8   LDX $03
04:9E9F   8   8   BNE $04:9ECF      ; A nonzero phase skips all initial alignment.
04:9EA1   8   8   INC $03           ; Increment phase once so later passes only inspect the marker.
04:9EA3   8   8   JSR $A63C         ; Run the common player pose setup.
04:9EA6   8   8   REP #$21          ; Widen A and clear carry for signed offset addition.
04:9EA8  16   8   LDA $86
04:9EAA  16   8   AND #$00FF        ; Discard the adjacent byte from the word read at +$86.
04:9EAD  16   8   BIT #$0080
04:9EB0  16   8   BEQ $04:9EB5      ; Only offsets with bit 7 set require sign extension.
04:9EB2  16   8   ORA #$FF00
04:9EB5  16   8   ADC $05           ; Add the signed displacement to the current integer X coordinate.
04:9EB7  16   8   STA $05           ; Temporarily retain the selected column position.
04:9EB9  16   8   LDA $05
04:9EBB  16   8   AND #$FFF0        ; Round down to a 16-pixel cell boundary.
04:9EBE  16   8   CLC
04:9EBF  16   8   ADC #$0008        ; Add eight pixels to reach the cell center.
04:9EC2  16   8   STA $05           ; Overwrite only +$05 and +$06. The fraction at +$04 survives.
04:9EC4  16   8   STZ $79           ; Clear the word at +$79 before narrowing the accumulator.
04:9EC6  16   8   SEP #$20
04:9EC8   8   8   STZ $50           ; Reset the animation timing byte.
04:9ECA   8   8   LDA #$76
04:9ECC   8   8   JSR $B8F4         ; Initialize selector $76.
04:9ECF   8   8   LDA $0F
04:9ED1   8   8   BPL $04:9ED8      ; If +$0F bit 7 is clear, use the animation continuation.
04:9ED3   8   8   LDA $4E           ; Fetch the saved action ID. No countdown occurs in this path.
04:9ED5   8   8   JMP $B900         ; The setter installs +$02 and clears +$03. The $2A word at $04:8275 points to $04:9F51 on the next action dispatch.
```

### 04:9ED8

Continue the mount while its marker is clear.

```asm
; Source    M   X   Instruction       Interpretation
04:9ED8   8   8   LDA #$76
04:9EDA   8   8   JMP $A617         ; Tail-call shared animation handling with selector $76.
```

## Sources

- `docs/parity/x3-basic-buster-source.json`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-air-dash.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharpShared/Engine/PlayerPhysicsProfile.cs`
- `XSharp.Tests/OriginalLadderRomTests.cs`

## Open questions

- Player.TryGetLadderMountOrigin uses the same horizontal order at one fixed actor-relative Y before the world transform. No equivalent of the nonzero +$B6 four-pixel shift or the +$7E bit-$10 suppression is visible in that method. Whether callers or alternate character support cover these conditions still needs a paired trace.
- The existing X1/X2 acquisition assertions in OriginalLadderRomTests do not exercise these X3 branches. Player.UpdateOriginalLadderMount uses a duration counter. The native controller reads a marker, and this review establishes no fixed frame count for that marker.
- The horizontal displacement at +$86 is written on a miss as well. Reachability of unusual input combinations, the selector's character-specific scope and live animation timing remain unverified. The later climbing and top-transition handlers are reviewed separately. No emulator or test project was run.
