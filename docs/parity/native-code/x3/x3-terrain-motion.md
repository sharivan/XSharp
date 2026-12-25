# X3 — Player ice carry and half-pixel floor conveyors

Static X3 USA review. The player pass selects D=$09D8 and byte registers. It decays and applies slope drift before measuring integer X for flat ice. The subtraction carry survives the sign checks. With equal integer X, positive flat drift loses 15 subpixels and negative drift gains 17, each clamped at zero. PlayerTerrainMotion.cs and its release test currently use 16 for the negative case. This is a conditional arithmetic difference. The floor path keeps 16-bit indexes, uses the low six material bits for dispatch and tests the full material for ice. Flat belts apply a signed half pixel directly to X and call the side check.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $09D8 | +$02 | 1 | Action code. Values $6E, $70 and $72 bypass the ice calls. | `04:8060` |
| Player direct page $09D8 | +$6E | 1 | A nonzero byte suppresses both ice terms for this pass. | `04:805C` |
| Actor record (X during floor handling, D during player integration) | +$04 | 3 | Little-endian X in units of 1/256 pixel. The fraction is first and +$05 holds the integer word. | `04:B89E`, `04:B8A0`, `04:B8A9`, `04:B8AE`, `04:B8E4`, `04:B8F1`, `04:C94A`, `04:C952` |
| Actor record (X during floor handling, D during player integration) | +$08 | 2 | Integer Y corrected separately from the fractional byte at +$07. | `04:C619`, `04:C61E` |
| Actor record (X during floor handling, D during player integration) | +$1A | 2 | Horizontal velocity used only as the fallback initial flat drift here. | `04:C609` |
| Actor record (X during floor handling, D during player integration) | +$22 | 2 | Reference integer X for both the wrapped drift comparison and the side test. | `04:B8B1`, `04:C1EA` |
| Actor record (X during floor handling, D during player integration) | +$2E | 1 | Unmasked floor material. Low six bits select the floor handler. | `04:C506` |
| Actor record (X during floor handling, D during player integration) | +$2F | 1 | Nonzero suppresses extra vertical reach. Flat contact resets it. | `04:C188`, `04:C622` |
| Actor record (X during floor handling, D during player integration) | +$A7 | 2 | Signed slope drift in subpixels. Decay by eight toward zero before adding it to X. | `04:B878`, `04:B88D`, `04:B897`, `04:C605`, `04:C611` |
| Actor record (X during floor handling, D during player integration) | +$B4 | 2 | Signed flat drift in subpixels. Its high byte supplies the sign extension. | `04:C601`, `04:C60B`, `04:C60F`, `04:B8B6`, `04:B8D9`, `04:B8E2`, `04:B8EA` |
| Absolute RAM | $1F2E | 1 | Nonzero selects six pixels of default reach and enables the flat contact drift update. | `04:C180`, `04:C5F5` |
| Absolute scratch | $0000 | 2 | Temporary sign extension for slope addition, then the wrapped difference of integer X words. | `04:B894`, `04:B89B`, `04:B8A6`, `04:B8B3`, `04:B8CC` |
| Floor scratch | $08 | 1 | Vertical reach in bits 0 through 6, first-probe marker in bit 7. | `04:C192`, `04:C4FA`, `04:C613` |
| Floor scratch | $18 | 1 | Raw material. Word BIT at $17 tests bit 7 here. Belt code later reuses this location for the high extension of the push. | `04:C508`, `04:C5FD`, `04:C934`, `04:C944`, `04:C950` |
| Floor scratch | $28 | 2 | Even byte offset into the 64-word floor table. | `04:C512`, `04:C535` |
| Floor scratch | $2C | 2 | Saved actor index for handlers that temporarily repurpose X. | `04:C514`, `04:C5EB`, `04:C946` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:806F` | `76 B8` | `04` | `04:B876` | `04:806E` | Slope decay called with the player direct page. |
| `04:8072` | `92 B8` | `04` | `04:B892` | `04:8071` | Slope integration called with the player direct page. |
| `04:8075` | `AC B8` | `04` | `04:B8AC` | `04:8074` | Flat ice decay called with the player direct page. |
| `04:8078` | `DE B8` | `04` | `04:B8DE` | `04:8077` | Flat ice integration called with the player direct page. |
| `04:C5C1` | `38 C9` | `04` | `04:C938` | `04:C537` | Floor row $37 of 64. Left half-pixel belt. |
| `04:C5C3` | `2A C9` | `04` | `04:C92A` | `04:C537` | Floor row $38 of 64. Right half-pixel belt. |
| `04:C5C9` | `EB C5` | `04` | `04:C5EB` | `04:C537` | Floor row $3B of 64. Flat support for $3B and slippery border $BB. |
| `04:C504` | `62 BE` | `04` | `04:BE62` | `04:C503` | Probe lookup via a bank-local subroutine call. |
| `04:C92B` | `EB C5` | `04` | `04:C5EB` | `04:C92A` | Right belt flat contact via a bank-local subroutine call. |
| `04:C939` | `EB C5` | `04` | `04:C5EB` | `04:C938` | Left belt flat contact via a bank-local subroutine call. |
| `04:C955` | `E5 C1` | `04` | `04:C1E5` | `04:C954` | Belt side check via a bank-local subroutine call. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8002

Player direct page and byte registers. Incoming widths are immaterial to SEP.

```asm
; Source    M   X   Instruction       Interpretation
04:8002   8   8   SEP #$30          ; Force 8-bit accumulator and indexes before the player pass.
04:8004   8   8   PEA $09D8         ; Push the 16-bit player base $09D8.
04:8007   8   8   PLD               ; Load D from that constant.
```

### 04:805C

Ice gate after the action dispatcher. The immediate comparisons use an 8-bit accumulator.

```asm
; Source    M   X   Instruction       Interpretation
04:805C   8   8   LDA $6E
04:805E   8   8   BNE $04:807A      ; A nonzero +$6E bypasses both decays and both position additions.
04:8060   8   8   LDA $02           ; Read the current action byte.
04:8062   8   8   CMP #$6E
04:8064   8   8   BEQ $04:807A      ; Action $6E skips the four calls.
04:8066   8   8   CMP #$70
04:8068   8   8   BEQ $04:807A      ; Action $70 also skips them.
04:806A   8   8   CMP #$72
04:806C   8   8   BEQ $04:807A      ; Action $72 is the last exclusion.
04:806E   8   8   JSR $B876         ; Decay the slope term first.
04:8071   8   8   JSR $B892         ; Add its remainder to X before measuring integer displacement.
04:8074   8   8   JSR $B8AC         ; Decay the flat ice term with the updated integer coordinate.
04:8077   8   8   JSR $B8DE         ; Integrate the remaining flat ice term.
```

### 04:B876

Positive slope drift loses eight subpixels.

```asm
; Source    M   X   Instruction       Interpretation
04:B876   8   8   REP #$21          ; Select a word accumulator and clear carry for either ADC.
04:B878  16   8   LDA $A7
04:B87A  16   8   BEQ $04:B88F      ; Zero already needs no adjustment.
04:B87C  16   8   BMI $04:B885      ; A negative term uses the opposite adjustment.
04:B87E  16   8   ADC #$FFF8        ; Subtract eight in binary arithmetic.
04:B881  16   8   BPL $04:B88D      ; Keep a nonnegative result.
04:B883  16   8   BRA $04:B88A      ; Crossing zero clamps to rest.
```

### 04:B885

Negative slope drift approaches zero at the same rate.

```asm
; Source    M   X   Instruction       Interpretation
04:B885  16   8   ADC #$0008        ; The entry REP also cleared carry for this branch.
04:B888  16   8   BMI $04:B88D      ; Keep the new value only while it is negative.
04:B88A  16   8   LDA #$0000        ; Clamp at zero.
04:B88D  16   8   STA $A7           ; Store the remaining slope drift.
04:B88F  16   8   SEP #$20          ; Restore byte accumulator.
04:B891   8   8   RTS
```

### 04:B892

Integrate signed slope drift into the 24-bit X coordinate.

```asm
; Source    M   X   Instruction       Interpretation
04:B892   8   8   REP #$21
04:B894  16   8   STZ $0000         ; Initialize absolute scratch with the positive sign extension.
04:B897  16   8   LDA $A7
04:B899  16   8   BPL $04:B89E      ; Keep zero on nonnegative drift.
04:B89B  16   8   DEC $0000         ; Use $FFFF for negative drift. DEC preserves carry.
04:B89E  16   8   ADC $04           ; Add the low word including the X fraction.
04:B8A0  16   8   STA $04           ; Write fraction and low pixel byte.
04:B8A2  16   8   SEP #$20
04:B8A4   8   8   LDA $06
04:B8A6   8   8   ADC $0000         ; Propagate low-word carry and the sign extension.
04:B8A9   8   8   STA $06           ; Write the high pixel byte.
04:B8AB   8   8   RTS
```

### 04:B8AC

Flat ice compares integer X and retains the unsigned no-borrow flag for either sign.

```asm
; Source    M   X   Instruction       Interpretation
04:B8AC   8   8   REP #$21
04:B8AE  16   8   LDA $05           ; Read the integer word after slope integration.
04:B8B0  16   8   SEC
04:B8B1  16   8   SBC $22           ; Compute current minus reference X. C is one if current >= reference as unsigned words.
04:B8B3  16   8   STA $0000         ; Save the wrapped delta. STA and subsequent loads preserve C.
04:B8B6  16   8   LDA $B4
04:B8B8  16   8   BEQ $04:B8DB      ; Zero drift exits.
04:B8BA  16   8   BMI $04:B8CC      ; Negative drift follows a separate BIT test.
04:B8BC  16   8   LDA $0000
04:B8BF  16   8   BEQ $04:B8C3      ; Zero integer delta still decays. Here C is one.
04:B8C1  16   8   BPL $04:B8D6      ; A nonzero nonnegative delta cancels positive drift.
04:B8C3  16   8   LDA $B4
04:B8C5  16   8   ADC #$FFF0        ; Add -16 + C. Equal X loses 15 subpixels. An ordinary decrease loses 16.
04:B8C8  16   8   BPL $04:B8D9      ; Keep nonnegative drift.
04:B8CA  16   8   BRA $04:B8D6      ; Clamp a sign crossing to zero.
```

### 04:B8CC

Flat ice negative drift also consumes the carry left by SBC.

```asm
; Source    M   X   Instruction       Interpretation
04:B8CC  16   8   BIT $0000         ; BIT copies the stored delta sign to N and leaves A and C intact.
04:B8CF  16   8   BMI $04:B8D6      ; A negative wrapped delta cancels negative drift.
04:B8D1  16   8   ADC #$0010        ; Add 16 + C. Equal X, or an ordinary increase, adds 17. For example $FF00 becomes $FF11.
04:B8D4  16   8   BMI $04:B8D9      ; Keep a negative result.
04:B8D6  16   8   LDA #$0000        ; Same-direction cancellation and zero crossings share this reset.
04:B8D9  16   8   STA $B4           ; Commit flat ice drift.
04:B8DB  16   8   SEP #$20          ; Return to byte mode.
04:B8DD   8   8   RTS
```

### 04:B8DE

Add the signed flat ice remainder separately from horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:B8DE   8   8   REP #$21
04:B8E0  16   8   LDA $04
04:B8E2  16   8   ADC $B4           ; Accumulate the drift into the low coordinate word with C initially clear.
04:B8E4  16   8   STA $04           ; Store fraction and low pixel byte.
04:B8E6  16   8   SEP #$20
04:B8E8   8   8   LDA #$00
04:B8EA   8   8   BIT $B5           ; Test the high drift byte without changing the carry from the addition.
04:B8EC   8   8   BPL $04:B8EF      ; Keep a zero sign extension for positive values and zero.
04:B8EE   8   8   DEC A             ; Use $FF for negative drift.
04:B8EF   8   8   ADC $06           ; Propagate the low-word carry into integer X high.
04:B8F1   8   8   STA $06           ; Store the high pixel byte.
04:B8F3   8   8   RTS
```

### 04:C17B

Floor preparation keeps 16-bit indexes. LDY immediate occupies three bytes.

```asm
; Source    M   X   Instruction       Interpretation
04:C17B  16  16   SEP #$20          ; The floor path narrows only A.
04:C17D   8  16   LDY #$0004        ; Start with four extra pixels.
04:C180   8  16   LDA $1F2E
04:C183   8  16   BEQ $04:C188      ; A zero $1F2E keeps the default.
04:C185   8  16   LDY #$0006        ; Otherwise use six.
04:C188   8  16   LDA $2F,X
04:C18A   8  16   BEQ $04:C18F      ; A zero +$2F keeps that extension.
04:C18C   8  16   LDY #$0000        ; A nonzero +$2F overrides the reach with zero.
04:C18F   8  16   TYA
04:C190   8  16   ORA #$80          ; Set bit 7 for the first probe.
04:C192   8  16   STA $08           ; Record reach and the probe marker.
```

### 04:C4F7

Map the raw floor byte to one of 64 little-endian handlers.

```asm
; Source    M   X   Instruction       Interpretation
04:C4F7   8  16   LDA $2A,X
04:C4F9   8  16   PHA               ; Save the original vertical offset.
04:C4FA   8  16   LDA $08
04:C4FC   8  16   AND #$7F          ; Use the reach without the probe marker.
04:C4FE   8  16   CLC
04:C4FF   8  16   ADC $2A,X
04:C501   8  16   STA $2A,X         ; Temporarily extend the offset.
04:C503   8  16   JSR $BE62         ; Look up the floor byte at the shifted probe.
04:C506   8  16   STA $2E,X         ; Save the full byte in the actor.
04:C508   8  16   STA $18           ; Keep both material flags in scratch.
04:C50A   8  16   AND #$3F          ; Only the low six bits select the handler.
04:C50C   8  16   ASL A             ; Multiply by two for a word table.
04:C50D   8  16   XBA               ; The pair of XBA instructions clears the hidden high byte through LDA #0.
04:C50E   8  16   LDA #$00
04:C510   8  16   XBA
04:C511   8  16   TAY
04:C512   8  16   STY $28           ; Save the zero-extended table offset.
04:C514   8  16   STX $2C           ; Preserve the actor index while X becomes a table offset.
04:C516   8  16   PLA
04:C517   8  16   STA $2A,X         ; Restore the original vertical offset.
04:C519   8  16   LDX $2C
04:C51B   8  16   LDA #$FB
04:C51D   8  16   AND $2B,X
04:C51F   8  16   STA $2B,X         ; Clear contact bit 2 before dispatch.
04:C521   8  16   STZ $01           ; Zero the high byte of scratch $00.
04:C523   8  16   STZ $03           ; Start the high byte of the signed vertical offset at zero.
04:C525   8  16   LDA $2A,X
04:C527   8  16   STA $02           ; Save its low byte.
04:C529   8  16   BPL $04:C52D      ; Nonnegative probe offsets need no sign extension.
04:C52B   8  16   DEC $03           ; Negative offsets need $FF in the high byte.
04:C52D   8  16   LDY $05,X
04:C52F   8  16   STY $10           ; Save integer X.
04:C531   8  16   LDY $08,X
04:C533   8  16   STY $12           ; Save integer Y.
04:C535   8  16   LDX $28           ; Load the even byte offset, $00 through $7E.
04:C537   8  16   JSR ($C553,X)     ; Program-bank indirect call through $04:C553 + 2 * (material & $3F).
04:C53A   8  16   BEQ $04:C54D      ; A zero result takes the no-contact path.
```

### 04:C5EB

Flat contact captures existing momentum when $1F2E enables the drift update.

```asm
; Source    M   X   Instruction       Interpretation
04:C5EB   8  16   LDX $2C           ; Recover the actor index.
04:C5ED   8  16   LDA $0E
04:C5EF   8  16   STA $00           ; Copy the vertical sample for correction.
04:C5F1   8  16   STZ $01           ; Zero-extend the sample.
04:C5F3   8  16   REP #$21          ; Switch to a word accumulator.
04:C5F5  16  16   LDA $1F2E
04:C5F8  16  16   AND #$00FF
04:C5FB  16  16   BEQ $04:C613      ; A zero low byte skips all changes to the two drift words.
04:C5FD  16  16   BIT $17           ; Word BIT at $17 reads bit 7 of $18 into N.
04:C5FF  16  16   BPL $04:C60F      ; A clear material bit 7 clears both drift words.
04:C601  16  16   LDA $B4,X
04:C603  16  16   BNE $04:C611      ; An existing flat term wins over slope drift and current velocity.
04:C605  16  16   LDA $A7,X
04:C607  16  16   BNE $04:C60B      ; Prefer nonzero slope drift when flat drift is zero.
04:C609  16  16   LDA $1A,X         ; Otherwise use the current horizontal velocity.
04:C60B  16  16   STA $B4,X         ; Seed flat drift.
04:C60D  16  16   BRA $04:C611      ; Proceed to clear the old slope term.
```

### 04:C60F

Reset slope state and correct only the integer Y coordinate.

```asm
; Source    M   X   Instruction       Interpretation
04:C60F  16  16   STZ $B4,X         ; Non-slippery flat material clears the flat term when enabled.
04:C611  16  16   STZ $A7,X         ; Clear slope drift after transfer or reset.
04:C613  16  16   LDA $08
04:C615  16  16   AND #$007F        ; Strip the first-probe bit.
04:C618  16  16   CLC
04:C619  16  16   ADC $08,X
04:C61B  16  16   SEC
04:C61C  16  16   SBC $00           ; Subtract the zero-extended sample from integer Y plus reach.
04:C61E  16  16   STA $08,X         ; Leave the fraction at +$07 untouched.
04:C620  16  16   SEP #$20
04:C622   8  16   STZ $2F,X         ; Clear the reach override.
04:C624   8  16   LDA #$01          ; Signal successful contact to the caller.
04:C626   8  16   RTS
```

### 04:C92A

Flat material $38 pushes right.

```asm
; Source    M   X   Instruction       Interpretation
04:C92A   8  16   JSR $C5EB         ; Perform flat contact first.
04:C92D   8  16   BEQ $04:C95B      ; The zero result bypasses the push. The reviewed flat path returns one.
04:C92F   8  16   REP #$21          ; Choose a word and clear carry.
04:C931  16  16   LDA #$0080        ; Prepare +128 subpixels.
04:C934  16  16   STZ $18           ; Reuse scratch $18 as a zero sign extension.
04:C936  16  16   BRA $04:C946      ; Join the common position addition.
```

### 04:C938

Flat material $37 pushes left.

```asm
; Source    M   X   Instruction       Interpretation
04:C938   8  16   JSR $C5EB         ; Perform the same flat contact first.
04:C93B   8  16   BEQ $04:C95B      ; Skip the push if the result is zero.
04:C93D   8  16   REP #$21          ; Choose a word and clear carry.
04:C93F  16  16   LDA #$FF80        ; Prepare -128 subpixels.
04:C942  16  16   STZ $18           ; Clear the sign extension word.
04:C944  16  16   DEC $18           ; Decrement to $FFFF without disturbing carry.
```

### 04:C946

Both belt directions modify X directly before testing the side.

```asm
; Source    M   X   Instruction       Interpretation
04:C946  16  16   LDX $2C           ; Recover the actor index.
04:C948  16  16   ADC $04,X         ; Add the signed half-pixel displacement to fraction and low pixel byte.
04:C94A  16  16   STA $04,X         ; Store the low coordinate word.
04:C94C  16  16   SEP #$20
04:C94E   8  16   LDA $06,X
04:C950   8  16   ADC $18           ; Add sign extension and the carry to the high byte.
04:C952   8  16   STA $06,X         ; Write the new high byte.
04:C954   8  16   JSR $C1E5         ; Run the moving-side check on the displaced position.
```

### 04:C957

Return from the side check in word mode and report contact.

```asm
; Source    M   X   Instruction       Interpretation
04:C957  16  16   SEP #$20          ; The side-check epilogue selects word mode. Narrow A again.
04:C959   8  16   LDA #$01          ; Report support even after the side check.
04:C95B   8  16   RTS               ; The zero-result bypasses also reach this RTS directly in byte mode.
```

### 04:C1E5

Side check begins with a whole-pixel comparison.

```asm
; Source    M   X   Instruction       Interpretation
04:C1E5   8  16   REP #$30          ; Select 16-bit indexes and accumulator.
04:C1E7  16  16   LDA $05,X
04:C1E9  16  16   SEC
04:C1EA  16  16   SBC $22,X         ; Subtract reference integer X from the new integer X.
04:C1EC  16  16   STA $00           ; Save the sign and size of the integer difference.
04:C1EE  16  16   SEP #$20
04:C1F0   8  16   BEQ $04:C23E      ; A fractional move that leaves the integer coordinate equal to the reference exits early.
```

### 04:C23E

Side-check exit.

```asm
; Source    M   X   Instruction       Interpretation
04:C23E   8  16   REP #$30          ; Return with 16-bit accumulator and index registers.
04:C240  16  16   RTS
```

## Sources

- `XSharp/Engine/Entities/PlayerTerrainMotion.cs`
- `XSharp.Tests/PlayerTerrainMotionTests.cs`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `docs/parity/x3-frost-shield/README.md`

## Open questions

- The negative example assumes binary mode, a nonzero flat term and equal integer X at the subtraction. A live release trace is needed to establish the reference word and term over consecutive updates. No emulator or gameplay test was run.
- The reviewed flat ice table entry is $BB. Material $BE, sloped belt handlers, the writer of $1F2E and the full side correction are outside these blocks. The requested half-pixel push can be altered by collision.
- The player caller uses byte indexes as selected at entry. The four drift helpers themselves do not index memory. Other action handlers and their register preservation were not exhaustively traced.
