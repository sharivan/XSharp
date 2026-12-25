# X3 — Wall slide hold and shared 24-bit velocity integration

X3 USA static review. The action $12 row under DB=$06 initializes VX to one pixel in the selected direction and native VY to minus two pixels. Eight ordinary slide visits suppress only VY. The $04:B871 wrapper enters $02:D78E directly, preserving both speeds while adding VX to X and subtracting VY from Y modulo 2^24. Accelerating entries save status separately, modify velocity first and branch to $02:D78F. The entry address determines whether acceleration bytes are signed. A separate player caller at $04:9E8C checks the displaced integer position against camera-relative windows [-64,320) and [-64,288).

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page D=$09D8 | +$02 | 1 | Even action offset. The initializer multiplies it by three in eight bits. | `04:823F`, `04:AF67` |
| Player direct page D=$09D8 | +$03 | 1 | Substate displacement into a bank-local word table. The active action chooses the table. | `04:8958`, `04:9CFD`, `04:9E6E` |
| Player direct page D=$09D8 | +$61 | 2 | Saved slide VY, restored one byte at a time before each ordinary movement decision. | `04:8981`, `04:8A11`, `04:8A15` |
| Player direct page D=$09D8 | +$69 | 1 | Bit 6 selects the horizontal sign in the initializer's word BIT at +$68. | `04:8976`, `04:AF77` |
| Player direct page D=$09D8 | +$77 | 1 | Eight-visit hold. Nonzero on entry clears live Y after decrementing. | `04:8974`, `04:8A19`, `04:8A1D` |
| Player direct page D=$09D8 | +$5E | 1 | Floor bit 2 blocks the checkpoint movement tail jump. | `04:921C` |
| Motion table under DB=$06 | $B272 + 3 * action | 6 | Even action values give six-byte spacing. At $06:B2A8, +0 and +2 are raw velocity words $0100 and $FE00, +4 supplies $00 to +$1E. Byte +5 is unread here. | `04:AF74`, `04:AF81`, `04:AF88` |
| Current direct-page actor | +$04 | 3 | Little-endian fixed-point X. Fraction at +$04, integer word at +$05. One pixel equals 256 subpixels. | `02:D791`, `02:D795`, `02:D7A2`, `02:D58D` |
| Current direct-page actor | +$07 | 3 | Little-endian screen Y. Fraction at +$07, integer word at +$08. Subtract positive-up velocity. | `02:D7A7`, `02:D7AB`, `02:D7BE`, `02:D59C` |
| Current direct-page actor | +$1A | 2 | Signed X velocity in subpixels per update. Its high byte provides the sign for the third coordinate byte. | `04:AF7F`, `02:D793`, `02:D79B`, `02:D715`, `02:D732`, `02:D7EF` |
| Current direct-page actor | +$1C | 2 | Signed positive-up Y velocity in subpixels per update. Zero suppresses vertical displacement only. | `04:AF84`, `04:8A1F`, `04:8A21`, `02:D7A9`, `02:D7B2`, `02:D7D9` |
| Current direct-page actor | +$1E | 1 | Vertical change per update. Subtracted unsigned at $D6F8 and $D719 or signed at $D7C2. Ignored by $D78E. | `04:AF8B`, `02:D6FC`, `02:D71D`, `02:D7C6` |
| Current direct-page actor | +$1F | 1 | Horizontal change per update. Subtracted unsigned at $D6F8, added unsigned at $D719 or subtracted signed at $D7C2. | `02:D70A`, `02:D72B`, `02:D7DC` |
| Absolute memory through DB | $0000 | 1 | Temporary action index in initialization. The mover reuses it for Y sign extension, $00 or $FF. | `04:AF69`, `04:AF6E`, `02:D7AF`, `02:D7B6`, `02:D7BB` |
| Absolute memory through DB | $1E5D | 2 | Horizontal camera reference in integer pixels. Accept modular X minus reference plus 64 below $0180. | `02:D58F` |
| Absolute memory through DB | $1E60 | 2 | Vertical camera reference in integer pixels. Accept modular Y minus reference plus 64 below $0160. | `02:D59E` |
| Absolute memory through DB | $1F36 | 1 | Set to $FF by this caller on either failed post-motion bounds check. Its consumer is unresolved here. | `04:9E97` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:825D` | `58 89` | `04` | `04:8958` | `04:8241` | Slide action $12 in the word table based at $824B. |
| `04:895D` | `61 89` | `04` | `04:8961` | `04:895A` | Substate zero initializes wall motion. |
| `04:895F` | `92 89` | `04` | `04:8992` | `04:895A` | Substate two continues the slide. |
| `04:9D0E` | `68 9E` | `04` | `04:9E68` | `04:9CFF` | Substate $0C at byte offset twelve. |
| `04:9D10` | `8C 9E` | `04` | `04:9E8C` | `04:9CFF` | Substate $0E at byte offset fourteen. |
| `04:8970` | `67 AF` | `04` | `04:AF67` | `04:896F` | Load the action motion row. |
| `04:8A24` | `71 B8` | `04` | `04:B871` | `04:8A23` | Wall slide enters the local movement wrapper. |
| `04:922E` | `71 B8` | `04` | `04:B871` | `04:922D` | Checkpoint action uses a tail jump. |
| `04:B872` | `8E D7 02` | encoded | `02:D78E` | `04:B871` | Long call to the direct velocity entry. |
| `04:B86D` | `F8 D6 02` | encoded | `02:D6F8` | `04:B86C` | Long call to unsigned subtraction. |
| `01:8918` | `F8 D6 02` | encoded | `02:D6F8` | `01:8917` | Directional unsigned subtraction. |
| `01:892B` | `19 D7 02` | encoded | `02:D719` | `01:892A` | Directional unsigned X addition. |
| `01:8846` | `C2 D7 02` | encoded | `02:D7C2` | `01:8845` | Signed acceleration entry. |
| `04:9E8D` | `71 B8` | `04` | `04:B871` | `04:9E8C` | Movement before the outside test. |
| `04:9E90` | `8A D5 02` | encoded | `02:D58A` | `04:9E8F` | Test the displaced integer coordinates. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8002

Player register setup. SEP sets the widths independently of the incoming state.

```asm
; Source    M   X   Instruction       Interpretation
04:8002   8   8   SEP #$30          ; Use byte A, X and Y in the controller.
04:8004   8   8   PEA $09D8         ; Push the player record address.
04:8007   8   8   PLD               ; Set direct page to $09D8.
```

### 04:823F

Action dispatch uses the byte itself as an even displacement.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; Take the current action byte as X.
04:8241   8   8   JSR ($824B,X)     ; Read a program-bank pointer at $824B + X. Action $12 selects the slide.
```

### 04:8958

Wall-slide substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:8958   8   8   LDX $03           ; The independent byte at +$03 chooses entry or continuation.
04:895A   8   8   JMP ($895D,X)     ; Jump through a bank-$04 word pair indexed by $00 or $02.
```

### 04:896F

Initialize the wall-slide motion record and retain the signed vertical component.

```asm
; Source    M   X   Instruction       Interpretation
04:896F   8   8   JSR $AF67         ; Initialize both velocity words and one acceleration byte from the action row.
04:8972   8   8   LDA #$08
04:8974   8   8   STA $77           ; Set eight ordinary motion visits of vertical hold.
04:8976   8   8   LDA $69
04:8978   8   8   STA $4E           ; Preserve the orientation byte separately from the velocity.
04:897A   8   8   JSR $B905         ; Call the local timer initializer.
04:897D   8   8   REP #$20          ; Use word loads and stores for the saved velocity.
04:897F  16   8   LDA $1C
04:8981  16   8   STA $61           ; Cache the whole positive-up velocity at +$61.
04:8983  16   8   STZ $79           ; Clear the separate word at +$79.
04:8985  16   8   SEP #$20          ; Resume byte mode.
```

### 04:AF67

Compute a six-byte row stride from the even action offset, then apply horizontal orientation.

```asm
; Source    M   X   Instruction       Interpretation
04:AF67   8   8   LDA $02           ; Read the even selector as a byte.
04:AF69   8   8   STA $0000         ; Temporarily save it outside the player direct page.
04:AF6C   8   8   ASL A             ; Double the selector in eight bits.
04:AF6D   8   8   CLC
04:AF6E   8   8   ADC $0000         ; Add the original value with carry cleared. For action $12 the offset is $36.
04:AF71   8   8   TAX               ; Transfer the resulting byte to X. There is no local bounds check.
04:AF72   8   8   REP #$20          ; Widen A only. X remains a byte.
04:AF74  16   8   LDA $B272,X       ; Fetch the raw horizontal word from DB:$B272 + X. Under DB=$06 the slide row has $0100.
04:AF77  16   8   BIT $68           ; A word BIT reads bit 6 of +$69 into V.
04:AF79  16   8   BVS $04:AF7F      ; Keep the raw word if V is set.
04:AF7B  16   8   EOR #$FFFF        ; Otherwise form its two's complement with EOR and INC.
04:AF7E  16   8   INC A
04:AF7F  16   8   STA $1A           ; Store +$0100 or -$0100 for wall slide.
04:AF81  16   8   LDA $B274,X       ; Read the adjacent positive-up Y word. Slide uses $FE00.
04:AF84  16   8   STA $1C           ; Set the live Y velocity.
04:AF86  16   8   SEP #$20
04:AF88   8   8   LDA $B276,X       ; Fetch only the fifth byte of the six-byte stride.
04:AF8B   8   8   STA $1E           ; Write +$1E. This initializer leaves +$1F alone.
04:AF8D   8   8   RTS
```

### 04:8A11

Only the ordinary continuation reaches this hold and move sequence.

```asm
; Source    M   X   Instruction       Interpretation
04:8A11   8   8   LDA $61
04:8A13   8   8   STA $1C           ; Restore the low byte of cached Y velocity.
04:8A15   8   8   LDA $62
04:8A17   8   8   STA $1D           ; Restore its sign and high byte.
04:8A19   8   8   LDA $77
04:8A1B   8   8   BEQ $04:8A23      ; If the hold is already zero, leave Y restored.
04:8A1D   8   8   DEC $77           ; Consume one visit. An entry value of one still suppresses Y.
04:8A1F   8   8   STZ $1C           ; Clear Y low without touching X.
04:8A21   8   8   STZ $1D           ; Clear Y high. The saved copy remains available next time.
04:8A23   8   8   JSR $B871         ; Integrate the stored pair even during the hold. X still contributes.
04:8A26   8   8   JMP $B3C4         ; The subsequent effect path sees the integrated position.
```

### 04:921C

A second player path chooses the same movement helper only while floor bit 2 is clear.

```asm
; Source    M   X   Instruction       Interpretation
04:921C   8   8   LDA $5E
04:921E   8   8   BIT #$04          ; Test bit 2 of the combined contact byte.
04:9220   8   8   BEQ $04:922D      ; The clear branch targets the tail jump to $B871.
04:9222   8   8   LDA #$04
04:9224   8   8   STA $03           ; A set bit advances the substate to four instead.
04:9226   8   8   STZ $64           ; Cancel the local delay.
04:9228   8   8   LDA #$7E
04:922A   8   8   JMP $B8F4         ; Transfer to the pose helper without this movement.
```

### 04:922D

Checkpoint action tail jump.

```asm
; Source    M   X   Instruction       Interpretation
04:922D   8   8   JMP $B871         ; Reuse the caller's return address by jumping to the short wrapper.
```

### 04:B871

Player wrapper for displacement with unchanged speed.

```asm
; Source    M   X   Instruction       Interpretation
04:B871   8   8   JSL $02D78E       ; JSL enters at PHP, one byte before the common arithmetic body.
04:B875   8   8   RTS               ; Return within bank $04 after the long return.
```

### 02:D78E

Direct entry saves the caller status exactly once.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Save P. The acceleration branches have their own PHP and skip this instruction.
```

### 02:D78F

Common movement body. Direct entry has byte A here. The accelerating branches enter with word A, which the first REP also selects.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F   8   8   REP #$21          ; Clear carry and widen A while keeping the caller's index size.
02:D791  16   8   LDA $04           ; Load X fraction and low pixel byte together.
02:D793  16   8   ADC $1A           ; Add signed VX modulo 65536.
02:D795  16   8   STA $04           ; Store the low word with carry intact.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B           ; Read the sign from the high byte of VX without consuming carry.
02:D79D   8   8   BPL $02:D7A0      ; Use a zero extension for nonnegative VX.
02:D79F   8   8   DEC A             ; Negative VX needs $FF. DEC preserves the word carry.
02:D7A0   8   8   ADC $06           ; Complete the 24-bit sum with the sign byte and carry.
02:D7A2   8   8   STA $06           ; Commit the high pixel byte.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC               ; Start Y subtraction without borrow, independently of X overflow.
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Positive native VY moves toward smaller screen Y.
02:D7AB  16   8   STA $07           ; Write the Y fraction and low pixel byte.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000         ; Prepare a zero sign extension in absolute scratch. Carry still holds the low-word no-borrow flag.
02:D7B2   8   8   BIT $1D           ; Inspect the VY sign byte.
02:D7B4   8   8   BPL $02:D7B9      ; For a nonnegative word leave scratch at zero.
02:D7B6   8   8   DEC $0000         ; For a negative word store $FF without changing carry.
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Subtract that sign extension with any low-word borrow.
02:D7BE   8   8   STA $09           ; Store the high Y byte. Neither velocity word was changed in this body.
02:D7C0   8   8   PLP               ; Restore the original flags and register widths before RTL.
```

### 02:D7C1

Return to the reviewed byte-mode callers after PLP.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The long return belongs to the original JSL, including branches into $D78F.
```

### 04:B86C

Adjacent player wrapper used by the airborne wait path.

```asm
; Source    M   X   Instruction       Interpretation
04:B86C   8   8   JSL $02D6F8       ; Use the unsigned two-component subtraction entry before displacement.
04:B870   8   8   RTS               ; Return to the player controller after the shared RTL.
```

### 02:D6F8

Unsigned acceleration variant. Treat both bytes as magnitudes to subtract.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP               ; Save P for the common PLP.
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Take the unsigned low byte only.
02:D701  16   8   SBC $1C           ; With carry set, compute the Y magnitude minus VY.
02:D703  16   8   EOR #$FFFF        ; EOR and INC negate the difference in 16 bits.
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Commit VY minus unsigned +$1E.
02:D709  16   8   SEC               ; Reset no-borrow for the independent X update.
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF        ; Ignore the adjacent byte at +$20.
02:D70F  16   8   SBC $1A           ; Subtract VX, then negate with EOR and INC.
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Commit VX minus unsigned +$1F.
02:D717  16   8   BRA $02:D78F      ; Jump to the movement body after the direct entry's PHP.
```

### 01:8913

A directional caller demonstrates the difference between the two unsigned X signs.

```asm
; Source    M   X   Instruction       Interpretation
01:8913   8   8   BIT $11           ; Read bit 6 of +$11 in byte mode.
01:8915   8   8   BVS $01:892A      ; Select the adding X variant when V is set.
01:8917   8   8   JSL $02D6F8       ; Otherwise subtract both unsigned components and integrate.
01:891B   8   8   REP #$20          ; The helper restores caller status. Widen A to compare the result.
01:891D  16   8   LDA #$FA00
01:8920  16   8   CMP $1A
01:8922  16   8   BMI $01:8926      ; Skip the store when the wrapped difference $FA00 - VX has its sign set.
01:8924  16   8   STA $1A           ; Replace VX after movement. The position is already committed.
01:8926  16   8   SEP #$20
01:8928   8   8   BRA $01:893B      ; Rejoin the caller at $01:893B.
```

### 01:892A

Opposite direction uses the same Y subtraction and an X addition.

```asm
; Source    M   X   Instruction       Interpretation
01:892A   8   8   JSL $02D719       ; Select the unsigned +X entry.
01:892E   8   8   REP #$20
01:8930  16   8   LDA #$0600
01:8933  16   8   CMP $1A
01:8935  16   8   BPL $01:8939      ; Leave VX when the wrapped difference $0600 - VX has its sign clear.
01:8937  16   8   STA $1A           ; Store $0600 after movement.
01:8939  16   8   SEP #$20          ; Restore byte mode.
```

### 02:D719

Subtract the unsigned Y byte and add the unsigned X byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D719   8   8   PHP               ; Save P for the shared return.
02:D71A   8   8   REP #$20
02:D71C  16   8   SEC
02:D71D  16   8   LDA $1E
02:D71F  16   8   AND #$00FF        ; Keep only the unsigned Y magnitude.
02:D722  16   8   SBC $1C           ; Compute magnitude minus velocity and negate the result.
02:D724  16   8   EOR #$FFFF
02:D727  16   8   INC A
02:D728  16   8   STA $1C           ; Commit VY minus unsigned +$1E.
02:D72A  16   8   CLC               ; Clear carry before the independent X addition.
02:D72B  16   8   LDA $1F
02:D72D  16   8   AND #$00FF        ; Keep only the unsigned X magnitude.
02:D730  16   8   ADC $1A           ; Add the current VX.
02:D732  16   8   STA $1A           ; Store the updated X velocity before displacement.
02:D734  16   8   BRA $02:D78F      ; Reuse the common movement and return sequence.
```

### 01:8843

A separate caller explicitly sets both byte widths for the signed entry.

```asm
; Source    M   X   Instruction       Interpretation
01:8843   8   8   SEP #$30          ; Force byte A and indexes.
01:8845   8   8   JSL $02D7C2       ; Use the signed acceleration variant.
```

### 02:D7C2

Signed acceleration variant. The two bytes are independently sign-extended before subtraction.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP               ; Save the caller status.
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF        ; Isolate +$1E.
02:D7CB  16   8   BIT #$0080        ; Test its bit 7 using immediate BIT.
02:D7CE  16   8   BEQ $02:D7D3      ; Skip the extension when clear.
02:D7D0  16   8   ORA #$FF00        ; Extend negative values to $FF80 through $FFFF.
02:D7D3  16   8   SBC $1C           ; Subtract current VY and negate using EOR and INC.
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; Store VY minus signed +$1E.
02:D7DB  16   8   SEC               ; Reset carry for the X subtraction.
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF        ; Isolate +$1F.
02:D7E1  16   8   BIT #$0080        ; Test the X byte's bit 7.
02:D7E4  16   8   BEQ $02:D7E9      ; Use the word unchanged for unsigned values below $80.
02:D7E6  16   8   ORA #$FF00        ; Extend a negative byte to a negative word.
02:D7E9  16   8   SBC $1A           ; Subtract the current VX before negating.
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; Store VX minus signed +$1F.
02:D7F1  16   8   BRA $02:D78F      ; Share the same 24-bit movement and status restore.
```

### 04:9CFD

Another player substate table leads to a movement followed by an integer camera check.

```asm
; Source    M   X   Instruction       Interpretation
04:9CFD   8   8   LDX $03           ; Load the substate byte as a table displacement.
04:9CFF   8   8   JMP ($9D02,X)     ; Eight consecutive bank-local pointers occupy $9D02 through $9D11. No bounds check here.
```

### 04:9E68

Substate $0C selects the next phase on a negative pose byte.

```asm
; Source    M   X   Instruction       Interpretation
04:9E68   8   8   LDA $0F
04:9E6A   8   8   BPL $04:9E88      ; A clear high bit skips the velocity initialization.
04:9E6C   8   8   LDA #$0E
04:9E6E   8   8   STA $03           ; Select substate $0E for the next dispatch.
04:9E70   8   8   INC $64           ; Increment the local counter.
```

### 04:9E78

Prepare an upward displacement and return before the first movement.

```asm
; Source    M   X   Instruction       Interpretation
04:9E78   8   8   REP #$20          ; Select a word accumulator.
04:9E7A  16   8   STZ $1A           ; Zero both bytes of VX.
04:9E7C  16   8   LDA #$0AA6
04:9E7F  16   8   STA $1C           ; Assign +$0AA6 subpixels of native vertical speed.
04:9E81  16   8   SEP #$20
04:9E83   8   8   LDA #$7D
04:9E85   8   8   JSR $B8F4         ; Set the pose with byte A.
04:9E88   8   8   JSR $B8FB         ; Advance the pose. The clear high-bit branch also enters here.
04:9E8B   8   8   RTS               ; Return without a movement call.
```

### 04:9E8C

Substate $0E tests the updated position.

```asm
; Source    M   X   Instruction       Interpretation
04:9E8C   8   8   JSR $B871         ; Integrate without changing either speed.
04:9E8F   8   8   JSL $02D58A       ; Compare the resulting integer coordinates with the camera window.
04:9E93   8   8   BCC $04:9E8B      ; Carry clear returns through $9E8B. Both coordinates are inside.
04:9E95   8   8   LDA #$FF
04:9E97   8   8   STA $1F36         ; If outside, write $FF to the global byte.
04:9E9A   8   8   JMP $A855         ; Continue through the bank-local exit.
```

### 02:D58A

Half-open camera-relative limits use unsigned 16-bit comparisons after adding 64.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D         ; Subtract horizontal reference from integer X.
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040        ; Bias by 64 pixels with wrap.
02:D596  16   8   CMP #$0180        ; Require the biased result below 384.
02:D599  16   8   BCS $02:D5A8      ; Carry set exits early on horizontal rejection.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60         ; Subtract the vertical reference from integer Y.
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040        ; Use the same 64-pixel bias.
02:D5A5  16   8   CMP #$0160        ; Require the biased result below 352.
02:D5A8  16   8   SEP #$20          ; Narrow A without changing carry.
02:D5AA   8   8   RTL               ; Return carry set for either rejection.
```

## Sources

- `docs/parity/native-code/x3/x3-wall-contact.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-frost-shield.md`
- `docs/parity/x3-player-wait.md`
- `docs/parity/x3-player-wait-source.json`
- `MegaEDXCore/Research/mmx3-neon-tiger.json`
- `XSharp/Engine/Entities/Player.cs`
- `docs/parity/x3-spinning-blade/README.md`

## Open questions

- The action row assumes the normal DB=$06 setup used by the local X3 research. No local bound guards the eight-bit row calculation. The final byte of its stride is not read in this initializer.
- All movement arithmetic assumes binary mode. The verified entries use direct ROM calls in banks $04, $01 and $02. No work RAM relocation is inferred. The actor's direct page and caller widths are preserved across these movement services.
- Player.UpdateOriginalWallSlide also counts eight held visits, then chooses its speed by profile and water state. The native sequence shown here restores the cached word. Changes outside this sequence, underwater effects, intervening action transitions and final wall collision correction require separate evidence.
- The local movement and acceleration hashes agree with the Neon Tiger receipt. This static comparison does not establish emulated timing or whole-player parity. The meaning of $1F36 after the outside test remains open.
