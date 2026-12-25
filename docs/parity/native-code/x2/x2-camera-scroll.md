# X2 — Camera follow, edge clamps and delayed lock changes

The USA foreground camera uses D=$1E58. REP #$20 at $00:DDDE establishes a 16-bit accumulator. The Stag trace records P=$15 at $00:DDE4 and 8-bit indexes, including X=$02 at $00:DDE6. Mode $02 follows vertical then horizontal targets, caps each axis separately, clamps against the current limits and may also correct player X. After the two optional shake checks at $00:DDE9..DDFC the driver advances effective limits from requested top-left coordinates. Frame 1272 demonstrates why the phases must remain separate in XSharp. A candidate Y of 1130 is clamped to 1131 before the effective minimum changes to 64. Arithmetic wraps at 16 bits. Descriptions using less or greater assume ordinary map distances where the sign bit of a difference is meaningful.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Camera direct page $1E58 | +$00 | 1 | Nonzero enables the post-transition call to $00:B3A9. | `00:DE00`, `00:DE02`, `00:DE04` |
| Camera direct page $1E58 | +$01 | 1 | Byte offset into the camera mode table. Initialization writes $02 to select follow. | `00:DDE4`, `00:DDE6`, `00:DE3E` |
| Camera direct page $1E58 | +$05 | 2 | Current integer top-left X. Used as the base for both horizontal limit calculations. | `00:DE41`, `00:DEBA`, `00:DE8F`, `00:E095`, `00:E0B9`, `00:E170`, `00:E1B0`, `00:DE07` |
| Camera direct page $1E58 | +$08 | 2 | Current integer top-left Y, still subject to the effective limits after the follow cap. | `00:DE45`, `00:DED9`, `00:DE70`, `00:E0D5`, `00:E101`, `00:E1F0`, `00:E233`, `00:DE0C` |
| Camera direct page $1E58 | +$0A | 2 | Limit transition step in pixels, initialized to two. | `00:DE35`, `00:E173`, `00:E19C`, `00:E1B3`, `00:E1DC`, `00:E1F3`, `00:E21F`, `00:E236`, `00:E262` |
| Camera direct page $1E58 | +$0C | 2 | Positive follow movement cap per axis in pixels, initialized to eight. | `00:DE3A`, `00:DE49`, `00:DE67`, `00:DE86` |
| Camera direct page $1E58 | +$0E | 2 | Effective minimum top-left X. The left player inset check includes equality with scroll. | `00:DE26`, `00:E0B3`, `00:E1A4` |
| Camera direct page $1E58 | +$10 | 2 | Effective maximum top-left X. Add 256 to form the right edge of the screen. | `00:DE22`, `00:E08F`, `00:E1E4` |
| Camera direct page $1E58 | +$12 | 2 | Effective minimum top-left Y used by the current clamp. | `00:DE2E`, `00:E0FB`, `00:E227` |
| Camera direct page $1E58 | +$14 | 2 | Effective maximum top-left Y. Add 224 to form the lower screen edge. | `00:DE2A`, `00:E0CF`, `00:E26A` |
| Camera direct page $1E58 | +$16 | 2 | Requested minimum X. Remains distinct from its active value. | `00:DE28`, `00:E166`, `00:E1A2` |
| Camera direct page $1E58 | +$18 | 2 | Requested maximum X in top-left coordinates. | `00:DE24`, `00:E1A6`, `00:E1E2` |
| Camera direct page $1E58 | +$1A | 2 | Negative movement cap, recomputed using complement and increment. | `00:DE4F`, `00:DE73`, `00:DE92` |
| Camera direct page $1E58 | +$20 | 2 | Requested minimum Y, copied directly on a near-target release. | `00:DE30`, `00:E1E6`, `00:E225` |
| Camera direct page $1E58 | +$22 | 2 | Horizontal scroll before following. | `00:DE1C`, `00:DE43`, `00:DE82`, `00:DE8D`, `00:DE99` |
| Camera direct page $1E58 | +$24 | 2 | Vertical scroll before following. | `00:DE20`, `00:DE47`, `00:DE63`, `00:DE6E`, `00:DE7A` |
| Camera direct page $1E58 | +$26 | 2 | Requested maximum Y in top-left coordinates. | `00:DE2C`, `00:E229`, `00:E268` |
| Camera direct page $1E58 | +$28 | 2 | Upper focus target in screen pixels. | `00:DEC4`, `00:E202` |
| Camera direct page $1E58 | +$2A | 2 | Lower focus target in screen pixels. | `00:DECF`, `00:E245` |
| Camera direct page $1E58 | +$2C | 2 | Left focus target in screen pixels. | `00:DEA5`, `00:E182` |
| Camera direct page $1E58 | +$2E | 2 | Right focus target in screen pixels. | `00:DEB0`, `00:E1C2` |
| WRAM low mirror | $09DD | 2 | Whole-pixel player X. A boundary correction writes only the integer word. | `00:DE9E`, `00:E0B0`, `00:E0CC`, `00:E18C`, `00:E1CC` |
| WRAM low mirror | $09E0 | 2 | Whole-pixel player Y used by vertical follow and the bottom overflow test. | `00:DEBD`, `00:E0DE`, `00:E20F`, `00:E252` |
| WRAM low mirror | $09FA | 2 | Previous player integer X subtracted from current X during horizontal releases. | `00:E190`, `00:E1D0` |
| WRAM low mirror | $09FC | 2 | Previous player integer Y subtracted from current Y during vertical releases. | `00:E213`, `00:E256` |
| WRAM low mirror | $09FE | 1 | Byte set to $7F before the conditional bank-$08 call at the bottom edge. | `00:E0F4` |
| WRAM low mirror | $09FF | 1 | Low seven bits gate the bank-$08 call. LDA reads a word but AND discards the entire next byte. | `00:E0EA`, `00:E0ED`, `00:E0F0` |
| WRAM low mirror | $00B5 | 2 | Published horizontal scroll after transition processing and the optional helper. | `00:DE09` |
| WRAM low mirror | $00B7 | 2 | Published vertical scroll after transition processing and the optional helper. | `00:DE0E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:DE14` | `1A DE` | `00` | `00:DE1A` | `00:DDE6` | Offset $00 in the two-byte program-bank table initializes the request words and movement constants. |
| `00:DE16` | `41 DE` | `00` | `00:DE41` | `00:DDE6` | Offset $02 selects ordinary follow. Recorded in the Stag trace. |
| `00:DE18` | `40 DE` | `00` | `00:DE40` | `00:DDE6` | Offset $04 reaches the RTS shared with the initialization tail. The dispatch site does not check the index. |
| `00:DDFE` | `66 E1` | `00` | `00:E166` | `00:DDFD` | Advance the four active limits after movement and any enabled shake passes. |
| `00:DE05` | `A9 B3` | `00` | `00:B3A9` | `00:DE04` | Optional bank-local helper called before publishing scroll. |
| `00:DE52` | `BD DE` | `00` | `00:DEBD` | `00:DE51` | Vertical focus calculation. |
| `00:DE55` | `9E DE` | `00` | `00:DE9E` | `00:DE54` | Horizontal focus calculation. |
| `00:DE58` | `7F DE` | `00` | `00:DE7F` | `00:DE57` | Horizontal delta cap. |
| `00:DE5B` | `60 DE` | `00` | `00:DE60` | `00:DE5A` | Vertical delta cap. |
| `00:DE5E` | `8F E0` | `00` | `00:E08F` | `00:DE5D` | Tail transfer to the effective-limit clamp. |
| `00:E0F8` | `DF DB 08` | encoded | `08:DBDF` | `00:E0F7` | Long call after vertical overflow passes the player tests. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DDE0

Select foreground camera mode.

```asm
; Source    M   X   Instruction       Interpretation
00:DDE0  16   8   LDA #$1E58        ; Load the direct page address after REP #$20.
00:DDE3  16   8   TCD               ; Select the foreground camera record.
00:DDE4  16   8   LDX $01           ; Read a byte offset. The recorded mode is $02.
00:DDE6  16   8   JSR ($DE14,X)     ; Index the three bank-$00 words at $DE14 by byte offset. The return path first checks the two shake flags.
```

### 00:DDFD

Update limits, run the conditional helper and publish scroll.

```asm
; Source    M   X   Instruction       Interpretation
00:DDFD  16   8   JSR $E166         ; After the shake checks, move the four effective limits for the next follow pass.
00:DE00  16   8   LDX $00           ; Read the single-byte flag at the camera base.
00:DE02  16   8   BEQ $00:DE07      ; Skip the helper on zero.
00:DE04  16   8   JSR $B3A9         ; Call the optional helper. The Stag trace returns here with M=16 and X=8.
00:DE07  16   8   LDA $05
00:DE09  16   8   STA $00B5         ; Publish camera X to $00B5.
00:DE0C  16   8   LDA $08
00:DE0E  16   8   STA $00B7         ; Publish camera Y to $00B7.
00:DE11  16   8   PLD               ; Restore the caller's direct page.
00:DE12  16   8   PLP
```

### 00:DE1A

Initialize the camera and switch to ordinary follow.

```asm
; Source    M   X   Instruction       Interpretation
00:DE1A  16   8   LDA $05
00:DE1C  16   8   STA $22           ; Save the initial horizontal scroll.
00:DE1E  16   8   LDA $08
00:DE20  16   8   STA $24           ; Save the initial vertical scroll.
00:DE22  16   8   LDA $10
00:DE24  16   8   STA $18           ; Seed requested maximum X from effective maximum X.
00:DE26  16   8   LDA $0E
00:DE28  16   8   STA $16           ; Seed requested minimum X.
00:DE2A  16   8   LDA $14
00:DE2C  16   8   STA $26           ; Seed requested maximum Y.
00:DE2E  16   8   LDA $12
00:DE30  16   8   STA $20           ; Seed requested minimum Y.
00:DE32  16   8   LDA #$0002
00:DE35  16   8   STA $0A           ; Use two pixels per bound transition before directional motion adjustments.
00:DE37  16   8   LDA #$0008
00:DE3A  16   8   STA $0C           ; Use eight pixels as the movement cap for each axis.
00:DE3C  16   8   LDX #$02
00:DE3E  16   8   STX $01           ; Select the second dispatch word for the next pass.
```

### 00:DE40

Common return and mode $04 handler.

```asm
; Source    M   X   Instruction       Interpretation
00:DE40  16   8   RTS               ; Return immediately for mode $04. Initialization also falls through here. The driver still runs its post-dispatch work.
```

### 00:DE41

Save the initial scroll and calculate the next candidate.

```asm
; Source    M   X   Instruction       Interpretation
00:DE41  16   8   LDA $05
00:DE43  16   8   STA $22           ; Preserve pre-follow X.
00:DE45  16   8   LDA $08
00:DE47  16   8   STA $24           ; Preserve pre-follow Y.
00:DE49  16   8   LDA $0C
00:DE4B  16   8   EOR #$FFFF
00:DE4E  16   8   INC A
00:DE4F  16   8   STA $1A           ; Store the two's complement of the follow cap.
00:DE51  16   8   JSR $DEBD         ; Apply the vertical focus band first.
00:DE54  16   8   JSR $DE9E         ; Apply the horizontal focus band.
00:DE57  16   8   JSR $DE7F         ; Limit X motion relative to the saved scroll.
00:DE5A  16   8   JSR $DE60         ; Limit Y motion relative to the saved scroll.
00:DE5D  16   8   JMP $E08F         ; Tail jump to the effective-limit clamp. Its RTS returns to the dispatcher.
```

### 00:DE60

Limit a downward or zero Y displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:DE60  16   8   LDA $08
00:DE62  16   8   SEC
00:DE63  16   8   SBC $24           ; Subtract the saved Y from the vertical candidate.
00:DE65  16   8   BMI $00:DE73      ; Use the negative cap for upward motion.
00:DE67  16   8   CMP $0C
00:DE69  16   8   BMI $00:DE6D      ; Keep a delta below the positive cap.
00:DE6B  16   8   LDA $0C           ; Replace a larger or equal delta by the cap.
00:DE6D  16   8   CLC
00:DE6E  16   8   ADC $24
00:DE70  16   8   STA $08           ; Write the saved scroll plus the retained delta.
00:DE72  16   8   RTS
```

### 00:DE73

Limit upward Y displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:DE73  16   8   CMP $1A
00:DE75  16   8   BPL $00:DE79      ; Keep a delta at least as large as the negative cap.
00:DE77  16   8   LDA $1A           ; Use the negative cap for a larger upward move.
00:DE79  16   8   CLC
00:DE7A  16   8   ADC $24
00:DE7C  16   8   STA $08           ; Reconstruct the bounded vertical scroll.
00:DE7E  16   8   RTS
```

### 00:DE7F

Limit a rightward or zero X displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:DE7F  16   8   LDA $05
00:DE81  16   8   SEC
00:DE82  16   8   SBC $22           ; Subtract saved X from the horizontal candidate.
00:DE84  16   8   BMI $00:DE92      ; Use the negative cap for leftward motion.
00:DE86  16   8   CMP $0C
00:DE88  16   8   BMI $00:DE8C      ; Keep a delta below the positive cap.
00:DE8A  16   8   LDA $0C           ; Use the cap otherwise.
00:DE8C  16   8   CLC
00:DE8D  16   8   ADC $22
00:DE8F  16   8   STA $05           ; Reconstruct the bounded horizontal scroll.
00:DE91  16   8   RTS
```

### 00:DE92

Limit leftward X displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:DE92  16   8   CMP $1A
00:DE94  16   8   BPL $00:DE98      ; Keep a delta at least as large as the negative cap.
00:DE96  16   8   LDA $1A           ; Use the negative cap otherwise.
00:DE98  16   8   CLC
00:DE99  16   8   ADC $22
00:DE9B  16   8   STA $05           ; Write saved X plus the retained delta.
00:DE9D  16   8   RTS
```

### 00:DE9E

Compare player screen X against both horizontal targets.

```asm
; Source    M   X   Instruction       Interpretation
00:DE9E  16   8   LDA $09DD         ; Read whole-pixel player X.
00:DEA1  16   8   SEC
00:DEA2  16   8   SBC $05
00:DEA4  16   8   SEC
00:DEA5  16   8   SBC $2C
00:DEA7  16   8   BMI $00:DEB7      ; A negative error from the left target calls for scrolling left.
00:DEA9  16   8   LDA $09DD
00:DEAC  16   8   SEC
00:DEAD  16   8   SBC $05
00:DEAF  16   8   SEC
00:DEB0  16   8   SBC $2E
00:DEB2  16   8   BEQ $00:DEB6      ; Equality at the right target needs no correction.
00:DEB4  16   8   BPL $00:DEB7      ; A positive error from the right target calls for scrolling right.
00:DEB6  16   8   RTS
```

### 00:DEB7

Apply horizontal focus error.

```asm
; Source    M   X   Instruction       Interpretation
00:DEB7  16   8   CLC
00:DEB8  16   8   ADC $05           ; Adding the scroll back leaves player X minus the breached target.
00:DEBA  16   8   STA $05           ; Write an uncapped horizontal candidate.
00:DEBC  16   8   RTS
```

### 00:DEBD

Compare player screen Y against both vertical targets.

```asm
; Source    M   X   Instruction       Interpretation
00:DEBD  16   8   LDA $09E0         ; Read whole-pixel player Y.
00:DEC0  16   8   SEC
00:DEC1  16   8   SBC $08
00:DEC3  16   8   SEC
00:DEC4  16   8   SBC $28
00:DEC6  16   8   BMI $00:DED6      ; A negative error from the upper target moves the view up.
00:DEC8  16   8   LDA $09E0
00:DECB  16   8   SEC
00:DECC  16   8   SBC $08
00:DECE  16   8   SEC
00:DECF  16   8   SBC $2A
00:DED1  16   8   BEQ $00:DED5      ; Equality at the lower target needs no correction.
00:DED3  16   8   BPL $00:DED6      ; A positive error from the lower target moves the view down.
00:DED5  16   8   RTS
```

### 00:DED6

Apply vertical focus error.

```asm
; Source    M   X   Instruction       Interpretation
00:DED6  16   8   CLC
00:DED7  16   8   ADC $08           ; Add the signed screen error to the current scroll.
00:DED9  16   8   STA $08           ; Write the uncapped vertical candidate.
00:DEDB  16   8   RTS
```

### 00:E08F

Enforce horizontal limits, then check vertical overflow.

```asm
; Source    M   X   Instruction       Interpretation
00:E08F  16   8   LDA $10
00:E091  16   8   CMP $05
00:E093  16   8   BPL $00:E0B3      ; A maximum at or above the candidate skips the entire right-edge player test, even on equality.
00:E095  16   8   STA $05           ; Clamp X to its effective maximum.
00:E097  16   8   CLC
00:E098  16   8   ADC #$0100
00:E09B  16   8   STA $0000         ; Save the right screen edge as maximum X plus 256.
00:E09E  16   8   LDA $09DD
00:E0A1  16   8   CLC
00:E0A2  16   8   ADC #$0008
00:E0A5  16   8   CMP $0000
00:E0A8  16   8   BMI $00:E0B3      ; Skip player correction if player X plus eight remains below the edge.
00:E0AA  16   8   LDA $10
00:E0AC  16   8   CLC
00:E0AD  16   8   ADC #$00F8
00:E0B0  16   8   STA $09DD         ; Write whole-pixel player X at maximum X plus 248.
00:E0B3  16   8   LDA $0E
00:E0B5  16   8   CMP $05
00:E0B7  16   8   BMI $00:E0CF      ; Skip the left-edge test only if minimum X is below scroll X. Equality takes the test.
00:E0B9  16   8   STA $05           ; Set X to its effective minimum.
00:E0BB  16   8   LDA $09DD
00:E0BE  16   8   SEC
00:E0BF  16   8   SBC #$0008
00:E0C2  16   8   CMP $0E
00:E0C4  16   8   BPL $00:E0CF      ; Keep the player when player X minus eight is at least minimum X.
00:E0C6  16   8   LDA $0E
00:E0C8  16   8   CLC
00:E0C9  16   8   ADC #$0008
00:E0CC  16   8   STA $09DD         ; Place the player eight pixels inside the left edge.
00:E0CF  16   8   LDA $14
00:E0D1  16   8   CMP $08
00:E0D3  16   8   BPL $00:E0FB      ; If maximum Y is at least the candidate, continue at the upper-edge check.
00:E0D5  16   8   STA $08           ; Clamp Y to the effective maximum.
00:E0D7  16   8   CLC
00:E0D8  16   8   ADC #$00E0
00:E0DB  16   8   STA $0000         ; Save the lower screen edge as maximum Y plus 224.
00:E0DE  16   8   LDA $09E0
00:E0E1  16   8   CLC
00:E0E2  16   8   ADC #$FFE0
00:E0E5  16   8   CMP $0000
00:E0E8  16   8   BMI $00:E103      ; Return if player Y minus 32 is below that edge. This path bypasses the minimum Y test.
00:E0EA  16   8   LDA $09FF
00:E0ED  16   8   AND #$007F        ; Test only the low seven bits of the word at $09FF.
00:E0F0  16   8   BEQ $00:E103      ; Return immediately when those bits are clear.
00:E0F2  16   8   LDX #$7F
00:E0F4  16   8   STX $09FE         ; Write a single byte of $7F at $09FE.
00:E0F7  16   8   JSL $08DBDF       ; Enter the bank-$08 handler before the upper-edge check. Its downstream effects are outside this review.
```

### 00:E0FB

Clamp against the current minimum Y.

```asm
; Source    M   X   Instruction       Interpretation
00:E0FB  16   8   LDA $12           ; Direct branch from $00:E0D3 retains M=16 and X=8.
00:E0FD  16   8   CMP $08
00:E0FF  16   8   BMI $00:E103      ; Leave Y unchanged when minimum Y is lower.
00:E101  16   8   STA $08           ; Clamp to the effective minimum. Stag frame 1272 writes $046B over $046A.
00:E103  16   8   RTS               ; Return to $00:DDE9. Requested limits still await processing.
```

### 00:E166

Update minimum X when the request reaches or crosses current scroll.

```asm
; Source    M   X   Instruction       Interpretation
00:E166  16   8   LDA $16
00:E168  16   8   CMP $0E
00:E16A  16   8   BEQ $00:E1A6      ; Skip this edge when requested and effective minimum X match.
00:E16C  16   8   CMP $05
00:E16E  16   8   BMI $00:E17B      ; A request below camera X takes the leftward release path.
00:E170  16   8   LDA $05
00:E172  16   8   CLC
00:E173  16   8   ADC $0A           ; For an inward move use current scroll plus the step, independent of the prior limit.
00:E175  16   8   CMP $16
00:E177  16   8   BMI $00:E1A4      ; Accept that candidate only if it stays below the request.
00:E179  16   8   BRA $00:E1A2      ; Otherwise load the exact request.
```

### 00:E17B

Release minimum X toward the left.

```asm
; Source    M   X   Instruction       Interpretation
00:E17B  16   8   LDA $09DD
00:E17E  16   8   SEC
00:E17F  16   8   SBC $05
00:E181  16   8   SEC
00:E182  16   8   SBC $2C           ; Subtract the left target from the player's screen X.
00:E184  16   8   ADC #$0002        ; Preserve the subtraction carry. A nonnegative screen coordinate below target adds two to the error, while one at or above it adds three.
00:E187  16   8   CMP #$0004
00:E18A  16   8   BCC $00:E1A2      ; The adjusted word below four selects the exact request. For ordinary screen coordinates this covers errors -2 through 0.
00:E18C  16   8   LDA $09DD
00:E18F  16   8   SEC
00:E190  16   8   SBC $09FA         ; Compute current minus prior player X in integer pixels.
00:E193  16   8   BMI $00:E198      ; Keep negative motion only.
00:E195  16   8   LDA #$0000
00:E198  16   8   CLC
00:E199  16   8   ADC $05
00:E19B  16   8   SEC
00:E19C  16   8   SBC $0A           ; Subtract the step from scroll plus the leftward displacement.
00:E19E  16   8   CMP $16
00:E1A0  16   8   BPL $00:E1A4      ; Keep this candidate if it still meets or exceeds the request.
00:E1A2  16   8   LDA $16           ; Take the requested minimum directly.
00:E1A4  16   8   STA $0E           ; Commit the effective minimum X.
```

### 00:E1A6

Update maximum X when the request is left of scroll.

```asm
; Source    M   X   Instruction       Interpretation
00:E1A6  16   8   LDA $18
00:E1A8  16   8   CMP $10
00:E1AA  16   8   BEQ $00:E1E6      ; Skip an unchanged maximum.
00:E1AC  16   8   CMP $05
00:E1AE  16   8   BPL $00:E1BB      ; A request equal to or above camera X takes the release path.
00:E1B0  16   8   LDA $05
00:E1B2  16   8   SEC
00:E1B3  16   8   SBC $0A           ; Move inward from current camera X by one step.
00:E1B5  16   8   CMP $18
00:E1B7  16   8   BPL $00:E1E4      ; Keep the candidate while it is at least the requested maximum.
00:E1B9  16   8   BRA $00:E1E2      ; Otherwise limit the change to the request.
```

### 00:E1BB

Release maximum X toward the right.

```asm
; Source    M   X   Instruction       Interpretation
00:E1BB  16   8   LDA $09DD
00:E1BE  16   8   SEC
00:E1BF  16   8   SBC $05
00:E1C1  16   8   SEC
00:E1C2  16   8   SBC $2E           ; Compare player screen X with the right target.
00:E1C4  16   8   ADC #$0002        ; Include the carry from target subtraction.
00:E1C7  16   8   CMP #$0004
00:E1CA  16   8   BCC $00:E1E2      ; Snap to the request when the adjusted error is below four.
00:E1CC  16   8   LDA $09DD
00:E1CF  16   8   SEC
00:E1D0  16   8   SBC $09FA         ; Compute horizontal player displacement.
00:E1D3  16   8   BPL $00:E1D8      ; Keep nonnegative motion only.
00:E1D5  16   8   LDA #$0000
00:E1D8  16   8   CLC
00:E1D9  16   8   ADC $05
00:E1DB  16   8   CLC
00:E1DC  16   8   ADC $0A           ; Advance from current scroll by rightward motion plus the step.
00:E1DE  16   8   CMP $18
00:E1E0  16   8   BMI $00:E1E4      ; Commit this candidate if still below the request.
00:E1E2  16   8   LDA $18           ; Otherwise select the requested maximum.
00:E1E4  16   8   STA $10           ; Commit the effective maximum X.
```

### 00:E1E6

Update minimum Y when the request reaches or crosses scroll.

```asm
; Source    M   X   Instruction       Interpretation
00:E1E6  16   8   LDA $20
00:E1E8  16   8   CMP $12
00:E1EA  16   8   BEQ $00:E229      ; Skip an unchanged minimum.
00:E1EC  16   8   CMP $08
00:E1EE  16   8   BMI $00:E1FB      ; A request above the camera in world space takes the upward release path.
00:E1F0  16   8   LDA $08
00:E1F2  16   8   CLC
00:E1F3  16   8   ADC $0A           ; Move down by the transition step from current scroll.
00:E1F5  16   8   CMP $20
00:E1F7  16   8   BMI $00:E227      ; Keep the candidate if below the request numerically.
00:E1F9  16   8   BRA $00:E225      ; Otherwise select the exact request.
```

### 00:E1FB

Release minimum Y upward.

```asm
; Source    M   X   Instruction       Interpretation
00:E1FB  16   8   LDA $09E0
00:E1FE  16   8   SEC
00:E1FF  16   8   SBC $08
00:E201  16   8   SEC
00:E202  16   8   SBC $28           ; Subtract the upper target from player screen Y.
00:E204  16   8   STA $0000         ; Save the error in absolute scratch $0000 without changing carry.
00:E207  16   8   ADC #$0002        ; Carry still comes from SBC. Stag frame 1272 has error $FFFF and carry clear, producing $0001.
00:E20A  16   8   CMP #$0004
00:E20D  16   8   BCC $00:E225      ; For an adjusted word below four, bypass movement-based interpolation.
00:E20F  16   8   LDA $09E0
00:E212  16   8   SEC
00:E213  16   8   SBC $09FC         ; Subtract the previous player Y.
00:E216  16   8   BMI $00:E21B      ; Keep only upward player displacement.
00:E218  16   8   LDA #$0000
00:E21B  16   8   CLC
00:E21C  16   8   ADC $08
00:E21E  16   8   SEC
00:E21F  16   8   SBC $0A           ; Subtract the transition step from scroll plus this displacement.
00:E221  16   8   CMP $20
00:E223  16   8   BPL $00:E227      ; Keep a candidate at or above the requested value numerically.
00:E225  16   8   LDA $20           ; Select the exact request, $0040 on Stag frame 1272.
00:E227  16   8   STA $12           ; Publish the new effective minimum Y without revisiting the earlier clamp.
```

### 00:E229

Update maximum Y when the request is less than current scroll.

```asm
; Source    M   X   Instruction       Interpretation
00:E229  16   8   LDA $26
00:E22B  16   8   CMP $14
00:E22D  16   8   BEQ $00:E26C      ; Return if the last limit already matches.
00:E22F  16   8   CMP $08
00:E231  16   8   BPL $00:E23E      ; A request at or above current Y numerically selects downward release.
00:E233  16   8   LDA $08
00:E235  16   8   SEC
00:E236  16   8   SBC $0A           ; Step upward from current scroll.
00:E238  16   8   CMP $26
00:E23A  16   8   BPL $00:E26A      ; Keep this value while at least the requested maximum.
00:E23C  16   8   BRA $00:E268      ; Otherwise select the request.
```

### 00:E23E

Release maximum Y downward.

```asm
; Source    M   X   Instruction       Interpretation
00:E23E  16   8   LDA $09E0
00:E241  16   8   SEC
00:E242  16   8   SBC $08
00:E244  16   8   SEC
00:E245  16   8   SBC $2A           ; Subtract the lower target from player screen Y.
00:E247  16   8   STA $0000         ; Store the signed error in absolute scratch $0000 without changing carry.
00:E24A  16   8   ADC #$0002        ; Carry from the lower target comparison enters the sum.
00:E24D  16   8   CMP #$0004
00:E250  16   8   BCC $00:E268      ; Snap for the same unsigned adjusted-error interval as the other three edges.
00:E252  16   8   LDA $09E0
00:E255  16   8   SEC
00:E256  16   8   SBC $09FC         ; Compute current minus prior player Y.
00:E259  16   8   BPL $00:E25E      ; Keep only downward or zero player displacement.
00:E25B  16   8   LDA #$0000
00:E25E  16   8   CLC
00:E25F  16   8   ADC $08
00:E261  16   8   CLC
00:E262  16   8   ADC $0A           ; Advance from current scroll by the displacement and the transition step.
00:E264  16   8   CMP $26
00:E266  16   8   BMI $00:E26A      ; Keep that value only if it remains below the request numerically.
00:E268  16   8   LDA $26           ; Select the exact request.
00:E26A  16   8   STA $14           ; Commit effective maximum Y.
00:E26C  16   8   RTS               ; Return after all four edge checks.
```

## Sources

- `docs/physics-camera-bound-transitions.md`
- `docs/parity/stag-camera-transition-instructions.csv`
- `docs/parity/stag-camera-transition-writes.csv`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `XSharp.Gameplay.X2/X2CameraBoundsControl.cs`

## Open questions

- The Stag instruction and write logs are existing captures. They confirm the frame 1272 ordering, not execution of every conditional path. Other modes, lock event writers and stage-specific scroll behavior require their own evidence.
- This review stops at the $08:DBDF and $00:B3A9 call boundaries. It does not establish all player effects, rendered positions or register preservation on unobserved paths.
- The compact near-target interval assumes ordinary nonnegative player screen coordinates. For wrapped or offscreen coordinates preserve the actual two subtractions and the carry entering ADC.
