# X3 — Direction bits and signed word transforms for X3 weapons

Two bank-$01 long-call helpers conditionally negate the full accumulator. They test a word starting at direct-page +$10, so horizontal uses bit 6 of +$11 and vertical uses bit 7. Both restore the caller's processor status, including the accumulator width and the pre-call flags. For a byte caller the visible low result is negated modulo 256 regardless of the old hidden high byte, but the hidden byte can change. The transform itself has no axis units. Triad Thunder node crossings use the vertical test for both velocity components, while detached effects transform each component and each position offset independently. All claims are static for the SHA1-checked X3 USA revision.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current object in D | +$10 | 2 | Word tested by both helpers. Its high byte is the object's +$11. Neither branch depends on the low byte or on BIT's zero result. | `01:8CA7`, `01:8CB6` |
| Current object in D | +$11 | 1 | Attribute bits $40 and $80 request horizontal and vertical negation respectively. They may be set independently. | `01:8CA9`, `01:8CB8`, `01:9C5A`, `01:9F27`, `01:A061`, `01:A0E2` |
| Current object in D | +$05 | 2 | Integer X in pixels. Positioning writes this word after adding a signed horizontal offset to player X. | `01:8C86`, `01:8C89` |
| Current object in D | +$08 | 2 | Integer Y in pixels. The placement routine adds -36 or -44 to player Y without applying the vertical helper. | `01:8C93`, `01:8C98`, `01:8C9C`, `01:8C9F` |
| Low WRAM mirror | $1FD1 | 2 | Only bit 1 of the loaded word selects the alternative player-relative Y displacement. | `01:8C8B`, `01:8C8E`, `01:8C91` |
| Charged Tornado Fang record | +$29 | 2 | Two adjacent signed offsets in pixels. X is +8 or -8 and Y is -16. Both stores are one byte wide. | `01:BFCE`, `01:BFD2`, `01:BFD6` |
| Triad Thunder node in D | +$0B | 1 | Node ID 0 through 2 in the reviewed pattern. The byte index is multiplied by four to address a pair of little-endian words. | `01:9C6E`, `01:9C70`, `01:9C74` |
| Triad Thunder node in D | +$1A | 2 | Signed X velocity in native subpixels per update. During a restart the vertical flag signs this component too. | `01:9C79`, `01:9C7D` |
| Triad Thunder node in D | +$1C | 2 | Native signed Y velocity in subpixels per update. The screen-space host negates this convention. | `01:9C82`, `01:9C86` |
| Triad Thunder node in D | +$38 | 1 | Crossing countdown initialized to 16 by the restart path. | `01:9C64` |
| Node crossing table with DBR $06 | $B9A4 | 12 | Three four-byte records with signed word pairs (0,1280), (-1024,-768) and (1024,-768) before the shared flip. | `01:9C76`, `01:9C7F` |
| Triad Thunder arc in D | +$17 | 1 | Low seven bits supply the image number. The routine subtracts ten before indexing the start-offset directory. | `01:9ED9`, `01:9EDB`, `01:9EDF` |
| Triad Thunder arc in D | +$3B | 2 | Unsigned byte offset stored in a word relative to $01:9FA0. Advances by three even when no child slot is available. | `01:9EEA`, `01:9EEC`, `01:9EFD`, `01:9EFF`, `01:9F01`, `01:9F61` |
| Bank $01 fragment lists | $9FA0 | 149 | Thirty one-byte directory entries precede shared runs of direction, signed X and signed Y. The offsets span $1E through $88 and the last terminator is at +$94. $FF is tested only in the direction position. | `01:9EE3`, `01:9EEE`, `01:9EF8`, `01:9F3D`, `01:9F63`, `01:9F7C` |
| Bank $06 component table | $E18E | 4 | One direction record holds signed native X and Y words. Observed direction indexes are 0, 4, 8, 16, 20, 24 and 28. Each record starts at the table base plus four times the index. The code scales each component by four before applying the relevant flag. | `01:9F45`, `01:9F47`, `01:9F4C`, `01:9F54`, `01:9F59` |
| Allocated effect in Y | +$11 | 1 | Child attributes copied from the parent. The transforms still read the parent in D, while Y selects the destination. | `01:9F27`, `01:9F29`, `01:9F4D`, `01:9F5A` |
| Allocated effect in Y | +$1A | 2 | Signed horizontal speed in native subpixels per update. For the first record of image 12, direction 24 gives -2048 before any horizontal negation. | `01:9F47`, `01:9F4D`, `01:9F51` |
| Allocated effect in Y | +$1C | 2 | Signed vertical speed after the independent vertical transform. | `01:9F54`, `01:9F5A`, `01:9F5E` |
| Allocated effect in Y | +$05 | 2 | Integer X after sign-extending the signed byte offset, applying the horizontal transform and adding the parent X. | `01:9F6F`, `01:9F72`, `01:9F77`, `01:9F79` |
| Allocated effect in Y | +$08 | 2 | Integer Y after the corresponding vertical transform. Image 12 starts with offsets -8 and -16 before orientation. | `01:9F88`, `01:9F8B`, `01:9F90`, `01:9F92` |
| Spinning Blade record | +$0B | 1 | Zero denotes the first blade. Subtype one bypasses the initial player orientation copy and sibling allocation. | `01:A056`, `01:A058`, `01:A0E8` |
| Spinning Blade record | +$11 | 1 | The first blade clears bit 7. Its sibling retains horizontal bit 6 and receives bit 7 set. | `01:A05D`, `01:A061`, `01:A0E0`, `01:A0E2` |
| Spinning Blade record | +$1E | 1 | Vertical acceleration term in native subpixels per update squared. The initial pair receives +16 and -16. | `01:A089`, `01:A08D` |
| Spinning Blade record | +$1F | 1 | Horizontal acceleration term signed by bit 6. The input byte $E0 yields -32 when clear and +32 when set. | `01:A081`, `01:A085` |
| Spinning Blade record | +$1A | 2 | Horizontal velocity starts at -1024 or +1024 native subpixels per update. | `01:A09A`, `01:A09E` |
| Spinning Blade record | +$1C | 2 | Initial vertical velocity remains zero for both orientations. | `01:A0A3`, `01:A0A7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:B7E4` | `7C 8C 01` | encoded | `01:8C7C` | `01:B7E3` | Player-relative placement reads the current object's orientation. |
| `01:8C82` | `A4 8C 01` | encoded | `01:8CA4` | `01:8C81` | Transform the two-pixel X offset with M16/X8. |
| `01:BFCF` | `A4 8C 01` | encoded | `01:8CA4` | `01:BFCE` | Sign a byte-sized probe, returning to M8/X8. |
| `01:9C7A` | `B3 8C 01` | encoded | `01:8CB3` | `01:9C79` | Apply the vertical bit to the crossing X velocity. |
| `01:9C83` | `B3 8C 01` | encoded | `01:8CB3` | `01:9C82` | Apply the same vertical bit to crossing Y. |
| `01:9F0E` | `59 D8 02` | encoded | `02:D859` | `01:9F0D` | Reserve an effect before evaluating the orientation. |
| `01:9F4E` | `A4 8C 01` | encoded | `01:8CA4` | `01:9F4D` | Transform the scaled effect X velocity. |
| `01:9F5B` | `B3 8C 01` | encoded | `01:8CB3` | `01:9F5A` | Transform the scaled effect Y velocity. |
| `01:9F73` | `A4 8C 01` | encoded | `01:8CA4` | `01:9F72` | Transform the signed pixel offset for X. |
| `01:9F8C` | `B3 8C 01` | encoded | `01:8CB3` | `01:9F8B` | Transform the signed pixel offset for Y. |
| `01:A082` | `A4 8C 01` | encoded | `01:8CA4` | `01:A081` | Spinning Blade horizontal acceleration, byte caller. |
| `01:A08A` | `B3 8C 01` | encoded | `01:8CB3` | `01:A089` | Spinning Blade vertical acceleration, byte caller. |
| `01:A09B` | `A4 8C 01` | encoded | `01:8CA4` | `01:A09A` | Spinning Blade initial X velocity, word caller. |
| `01:A0A4` | `B3 8C 01` | encoded | `01:8CB3` | `01:A0A3` | Spinning Blade initial Y velocity, word caller. |
| `01:9B78` | `53 9C` | `01` | `01:9C53` | `01:9B77` | Program-bank call from the nonleader crossing path. |
| `01:9EFB` | `08 9F` | `01` | `01:9F08` | `01:9EFA` | Program-bank call for one triple in the fragment run. |
| `01:A03A` | `46 A0` | `01` | `01:A046` | `01:A037` | First word of the six-entry Spinning Blade routine directory. The state byte is already a byte offset. |
| `01:A06F` | `C2 A0` | `01` | `01:A0C2` | `01:A06E` | Program-bank request to initialize the opposite orientation. |
| `01:9EE4` | `A0 9F 01` | encoded | `01:9FA0` | `01:9EE3` | Explicit long base of the one-byte directory. X is the masked image minus ten. |
| `01:9EEF` | `A0 9F 01` | encoded | `01:9FA0` | `01:9EEE` | The same long address supplies direction bytes for run offsets loaded from the directory. |
| `01:9F48` | `8E E1 06` | encoded | `06:E18E` | `01:9F47` | Explicit long X component table base indexed by four times the direction. |
| `01:9F55` | `90 E1 06` | encoded | `06:E190` | `01:9F54` | Explicit long Y component base, two bytes into each pair. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:8CA4

Horizontal transform shown with the M16/X16 effect call. PHP and REP also accept byte callers.

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4  16  16   PHP               ; Save the caller's flags, including carry, accumulator width and index width.
01:8CA5  16  16   REP #$20          ; Force word arithmetic without altering the index-width bit.
01:8CA7  16  16   BIT $10           ; Memory BIT copies bit 14 of the word at D+$10 into V. The zero flag is irrelevant to this test.
01:8CA9  16  16   BVC $01:8CB1      ; V clear returns the incoming accumulator unchanged.
01:8CAB  16  16   EOR #$FFFF        ; Complement the full word, including the hidden high byte when the caller used M8.
01:8CAE  16  16   INC A             ; Increment modulo 65536 to form the two's-complement negative. Zero and $8000 are fixed points.
01:8CAF  16  16   PLP               ; Restore P, so the caller cannot use the returned flags to determine the result's sign or zero status.
```

### 01:8CB0

Return after horizontal negation.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB0  16  16   RTL               ; The illustrative word caller resumes with M16/X16. A byte caller resumes with its original width.
```

### 01:8CB1

Horizontal identity exit.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16  16   PLP               ; Undo the status changes from REP and BIT without writing the accumulator.
```

### 01:8CB2

Return the unchanged horizontal component.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2  16  16   RTL               ; Return in the saved caller mode, shown for a word caller.
```

### 01:8CB3

Vertical transform shown with the M16/X16 effect call.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB3  16  16   PHP               ; Save the incoming status.
01:8CB4  16  16   REP #$20          ; Select the full 16-bit accumulator even for byte arguments.
01:8CB6  16  16   BIT $10           ; Memory BIT copies the high bit of D+$11 into N, independently of the incoming accumulator.
01:8CB8  16  16   BPL $01:8CC0      ; N clear selects the identity exit.
01:8CBA  16  16   EOR #$FFFF        ; Complement the entire word.
01:8CBD  16  16   INC A             ; Complete the modular negation without using carry.
01:8CBE  16  16   PLP               ; Restore all caller flags and widths.
```

### 01:8CBF

Return after vertical negation.

```asm
; Source    M   X   Instruction       Interpretation
01:8CBF  16  16   RTL               ; Return with the prior status, shown for the effect caller.
```

### 01:8CC0

Vertical identity exit.

```asm
; Source    M   X   Instruction       Interpretation
01:8CC0  16  16   PLP               ; Restore P with the accumulator unchanged.
```

### 01:8CC1

Return the unchanged vertical component.

```asm
; Source    M   X   Instruction       Interpretation
01:8CC1  16  16   RTL               ; The following bytes belong to a separate actor dispatcher.
```

### 01:8C7C

Offset the player's integer X by two pixels using the current object's horizontal flag.

```asm
; Source    M   X   Instruction       Interpretation
01:8C7C   8   8   REP #$20          ; Force M16 while leaving the index width alone.
01:8C7E  16   8   LDA #$0002
01:8C81  16   8   JSL $018CA4       ; Pass +2. Bit 6 of the current object's +$11 changes this to -2.
01:8C85  16   8   CLC               ; Clear carry explicitly after the flag-preserving transform.
01:8C86  16   8   ADC $09DD         ; Add the player's integer X.
01:8C89  16   8   STA $05           ; Write only the integer word, leaving the fraction at +$04 unchanged.
01:8C8B  16   8   LDA $1FD1
01:8C8E  16   8   BIT #$0002        ; Test bit 1 with immediate BIT, which here supplies Z for the branch.
01:8C91  16   8   BNE $01:8C98      ; A set bit selects the higher placement.
01:8C93  16   8   LDA #$FFDC        ; Select -36 pixels.
01:8C96  16   8   BRA $01:8C9B      ; Skip the alternate -44 offset.
```

### 01:8C98

Finish player-relative Y without applying the vertical transform.

```asm
; Source    M   X   Instruction       Interpretation
01:8C98  16   8   LDA #$FFD4        ; Select -44 pixels.
01:8C9B  16   8   CLC
01:8C9C  16   8   ADC $09E0         ; Add the player's integer Y.
01:8C9F  16   8   STA $08           ; Write only the integer Y word.
01:8CA1  16   8   SEP #$20          ; This caller explicitly exits with M8, unlike the direction helpers that restore the incoming width.
01:8CA3   8   8   RTL
```

### 01:BFCC

Byte-sized grounded probe in the charged Tornado Fang path.

```asm
; Source    M   X   Instruction       Interpretation
01:BFCC   8   8   LDA #$08          ; Load a horizontal offset of +8 in the visible low byte.
01:BFCE   8   8   JSL $018CA4       ; The word transform restores M8. With bit 6 set the low byte becomes $F8, independent of the prior hidden high byte.
01:BFD2   8   8   STA $29           ; Store a single signed byte, +8 or -8.
01:BFD4   8   8   LDA #$F0
01:BFD6   8   8   STA $2A           ; Store the fixed -16 vertical offset separately.
```

### 01:B7DA

Prepare object attributes for player-relative placement.

```asm
; Source    M   X   Instruction       Interpretation
01:B7DA   8   8   LDA $09E9         ; Fetch the player's +$11 attributes.
01:B7DD   8   8   AND #$70          ; Retain bits 4 through 6 and discard vertical flip.
01:B7DF   8   8   ORA #$06
01:B7E1   8   8   STA $11           ; Install the masked bits plus $06 into the current record.
01:B7E3   8   8   JSL $018C7C       ; Use this object's horizontal bit for the two-pixel offset.
```

### 01:9B70

A nonleader node follows the leader's substate.

```asm
; Source    M   X   Instruction       Interpretation
01:9B70   8   8   LDA $10DA         ; Read +$02 of the leader slot at $10D8.
01:9B73   8   8   CMP #$00
01:9B75   8   8   BNE $01:9B80      ; Nonzero bypasses the restart.
01:9B77   8   8   JSR $9C53         ; Substate zero calls the common crossing setup in byte mode.
```

### 01:9C53

Invert the node's flip bit and transform both crossing velocities with that same bit.

```asm
; Source    M   X   Instruction       Interpretation
01:9C53   8   8   PHP               ; Save the byte caller status. The leader can also branch to $01:9C56 with its own status already stacked.
01:9C54   8   8   SEP #$20
01:9C56   8   8   LDA $11
01:9C58   8   8   EOR #$80          ; Toggle vertical bit 7, leaving horizontal bit 6 alone.
01:9C5A   8   8   STA $11           ; Write the new orientation before either velocity transform.
01:9C5C   8   8   INC $30           ; Increment the contact gate.
01:9C5E   8   8   LDA #$00
01:9C60   8   8   STA $02           ; Restart at node substate zero.
01:9C62   8   8   LDA #$10
01:9C64   8   8   STA $38           ; Set the crossing timer to 16 updates.
01:9C66   8   8   LDA #$00
01:9C68   8   8   JSL $04B967       ; Select animation zero.
01:9C6C   8   8   REP #$30          ; Force word data and indexes for the pair reads.
01:9C6E  16  16   LDA $0B
01:9C70  16  16   AND #$00FF        ; Ignore the adjacent byte and retain the node number.
01:9C73  16  16   ASL A
01:9C74  16  16   ASL A             ; Two shifts form the four-byte offset to the velocity pair.
01:9C75  16  16   TAX
01:9C76  16  16   LDA $B9A4,X       ; The three X inputs at $06:B9A4 are 0, -1024 and +1024 native subpixels per update, assuming DBR $06.
01:9C79  16  16   JSL $018CB3       ; Use the vertical helper for X. Both axes share the newly toggled flag.
01:9C7D  16  16   STA $1A           ; Write native X velocity.
01:9C7F  16  16   LDA $B9A6,X       ; The Y inputs are +1280, -768 and -768.
01:9C82  16  16   JSL $018CB3       ; Apply the same sign rule to Y.
01:9C86  16  16   STA $1C           ; Write native Y velocity before any screen-space Y conversion.
01:9C88  16  16   PLP               ; Restore the caller's original status.
```

### 01:9C89

Finish the node restart.

```asm
; Source    M   X   Instruction       Interpretation
01:9C89   8   8   CLC               ; Override the restored carry to indicate success.
01:9C8A   8   8   RTS
```

### 01:9ED1

Select and iterate a Triad Thunder fragment list.

```asm
; Source    M   X   Instruction       Interpretation
01:9ED1   8   8   SEP #$20
01:9ED3   8   8   LDA #$0A
01:9ED5   8   8   STA $01           ; Change the parent to main routine $0A.
01:9ED7   8   8   REP #$30          ; Use word data and indexes for the list loop.
01:9ED9  16  16   LDA $17
01:9EDB  16  16   AND #$007F        ; Keep only the seven-bit image number.
01:9EDE  16  16   SEC
01:9EDF  16  16   SBC #$000A        ; Subtract 10. There is no range guard here.
01:9EE2  16  16   TAX
01:9EE3  16  16   LDA $019FA0,X     ; Index the 30 one-byte start offsets at $01:9FA0 with the normalized image.
01:9EE7  16  16   AND #$00FF        ; Mask out the neighboring byte read by the word load.
01:9EEA  16  16   STA $3B           ; Keep the byte offset as a zero-extended word at +$3B.
01:9EEC  16  16   LDX $3B           ; Reload this cursor after the previous effect allocation reused the registers.
01:9EEE  16  16   LDA $019FA0,X     ; Read the direction byte at the beginning of a triple.
01:9EF2  16  16   AND #$00FF
01:9EF5  16  16   CMP #$00FF
01:9EF8  16  16   BEQ $01:9F05      ; Stop on $FF, including the empty list at offset $1E.
01:9EFA  16  16   JSR $9F08         ; Try to allocate and transform one effect. This caller does not test success.
01:9EFD  16  16   INC $3B           ; Increment the word cursor once per record byte.
01:9EFF  16  16   INC $3B
01:9F01  16  16   INC $3B           ; The third increment completes the stride of three, including after failed allocation.
01:9F03  16  16   BRA $01:9EEC      ; Recheck the next direction or terminator.
```

### 01:9F05

Exit the list loop.

```asm
; Source    M   X   Instruction       Interpretation
01:9F05  16  16   SEP #$20          ; Return in byte accumulator mode with word indexes still selected.
01:9F07   8  16   RTL
```

### 01:9F08

Reserve an effect slot before applying either transform.

```asm
; Source    M   X   Instruction       Interpretation
01:9F08  16  16   PHP               ; Preserve the M16/X16 list-loop status.
01:9F09  16  16   SEP #$20          ; Select byte writes while retaining word indexes.
01:9F0B   8  16   REP #$10
01:9F0D   8  16   JSL $02D859       ; The pool scans $1818 through $1CF8 by $20. The success path at $02:D8C1 returns Z set with M8/X16.
01:9F11   8  16   BEQ $01:9F15      ; Branch to initialization on success. Failure returns without retrying this triple.
01:9F13   8  16   PLP               ; Restore the list loop's word mode.
```

### 01:9F14

Return from failed allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:9F14  16  16   RTS               ; The outer loop still advances by three.
```

### 01:9F15

Scale and sign the new effect's velocity and its parent-relative pixel offset.

```asm
; Source    M   X   Instruction       Interpretation
01:9F15   8  16   TXY               ; Preserve the allocated record in Y. Direct page continues to select the parent.
01:9F16   8  16   LDX $3B           ; Load the current triple index into X.
01:9F18   8  16   LDA #$48
01:9F1A   8  16   STA $0000,Y       ; Mark the allocated record with status $48.
01:9F1D   8  16   LDA #$10
01:9F1F   8  16   STA $000A,Y       ; Set effect ID $10.
01:9F22   8  16   LDA #$11
01:9F24   8  16   STA $000B,Y       ; Set subtype $11.
01:9F27   8  16   LDA $11
01:9F29   8  16   STA $0011,Y       ; Copy the parent's attribute byte to the effect.
01:9F2C   8  16   LDA $18
01:9F2E   8  16   STA $0018,Y       ; Copy the parent's +$18 byte.
01:9F31   8  16   LDA #$00
01:9F33   8  16   STA $0001,Y       ; Clear the main state.
01:9F36   8  16   LDA #$1C
01:9F38   8  16   STA $0002,Y       ; Select movement type $1C.
01:9F3B   8  16   REP #$20          ; Use full word arithmetic from this point through the coordinate stores.
01:9F3D  16  16   LDA $019FA0,X     ; Read the direction index in the triple's first byte.
01:9F41  16  16   AND #$00FF
01:9F44  16  16   ASL A
01:9F45  16  16   ASL A             ; Scale the direction index by four for a pair of signed words.
01:9F46  16  16   TAX
01:9F47  16  16   LDA $06E18E,X     ; Read the native X component using an explicit bank-$06 long address.
01:9F4B  16  16   ASL A
01:9F4C  16  16   ASL A             ; Two left shifts multiply the component by four.
01:9F4D  16  16   JSL $018CA4       ; Negate X only if the parent's horizontal bit is set.
01:9F51  16  16   STA $001A,Y       ; Write the transformed X speed to the effect in Y.
01:9F54  16  16   LDA $06E190,X     ; Read the Y component two bytes after X.
01:9F58  16  16   ASL A
01:9F59  16  16   ASL A             ; Multiply the Y component by four.
01:9F5A  16  16   JSL $018CB3       ; Apply the independent vertical bit from the parent.
01:9F5E  16  16   STA $001C,Y       ; Write the native Y speed to the effect.
01:9F61  16  16   LDX $3B           ; Discard the pair index and reload the original triple cursor.
01:9F63  16  16   LDA $019FA1,X     ; Load the second byte, the signed X offset in pixels.
01:9F67  16  16   AND #$00FF
01:9F6A  16  16   BIT #$0080
01:9F6D  16  16   BEQ $01:9F72      ; A clear byte sign bit leaves the high byte zero.
01:9F6F  16  16   ORA #$FF00        ; Fill the high byte when the offset is negative.
01:9F72  16  16   JSL $018CA4       ; Transform after sign extension, before adding the parent's position.
01:9F76  16  16   CLC               ; The helper restores carry, so the caller clears it explicitly before addition.
01:9F77  16  16   ADC $05
01:9F79  16  16   STA $0005,Y       ; Write only integer X to the effect. The fraction is not copied.
01:9F7C  16  16   LDA $019FA2,X     ; Read the third byte, the signed Y offset.
01:9F80  16  16   AND #$00FF
01:9F83  16  16   BIT #$0080
01:9F86  16  16   BEQ $01:9F8B      ; Skip sign extension when bit 7 is clear.
01:9F88  16  16   ORA #$FF00        ; Extend the negative offset to 16 bits.
01:9F8B  16  16   JSL $018CB3       ; Apply the vertical transform.
01:9F8F  16  16   CLC               ; Clear carry before adding the parent integer Y.
01:9F90  16  16   ADC $08
01:9F92  16  16   STA $0008,Y       ; Store only integer Y.
01:9F95  16  16   PLP               ; Restore the caller's M16/X16 flags.
```

### 01:9F96

Return to the fragment loop.

```asm
; Source    M   X   Instruction       Interpretation
01:9F96  16  16   RTS               ; The next instruction in the caller advances its cursor.
```

### 01:A035

Spinning Blade main dispatch in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
01:A035   8   8   LDX $01           ; Use the main state as a byte offset.
01:A037   8   8   JMP ($A03A,X)     ; The first word in the six-entry program-bank directory leads to pair initialization.
```

### 01:A046

Initialize the Spinning Blade pair and byte-sized acceleration terms.

```asm
; Source    M   X   Instruction       Interpretation
01:A046   8   8   LDA #$02
01:A048   8   8   STA $01           ; Set the active main state.
01:A04A   8   8   LDA #$FF
01:A04C   8   8   STA $10           ; Set the low byte of the word later tested by BIT. Its value does not select either transform.
01:A04E   8   8   STA $27           ; Initialize +$27 to $FF.
01:A050   8   8   STZ $18           ; Clear +$18.
01:A052   8   8   STZ $12           ; Clear +$12.
01:A054   8   8   STZ $30           ; Clear the contact gate.
01:A056   8   8   LDA $0B
01:A058   8   8   BNE $01:A071      ; A nonzero subtype skips the player-flag copy and sibling creation, retaining the preloaded orientation.
01:A05A   8   8   LDA $09E9
01:A05D   8   8   AND #$7F          ; Clear the player's vertical flip while keeping horizontal direction.
01:A05F   8   8   ORA #$06
01:A061   8   8   STA $11           ; Set the first blade's orientation, including bits 1 and 2.
01:A063   8   8   JSL $018B99       ; Request the initial firing position.
01:A067   8   8   LDA $0A
01:A069   8   8   STA $0000         ; Save the actor ID for the child.
01:A06C   8   8   LDA #$01
01:A06E   8   8   JSR $A0C2         ; Create subtype one if a slot is available. The parent continues on either result.
01:A071   8   8   LDA #$0C
01:A073   8   8   STA $16           ; Both variants use assembly $0C.
01:A075   8   8   LDA #$00
01:A077   8   8   JSL $04B967       ; Select animation zero.
01:A07B   8   8   LDA #$1E
01:A07D   8   8   STA $38           ; Seed +$38 with 30.
01:A07F   8   8   LDA #$E0
01:A081   8   8   JSL $018CA4       ; Use the horizontal transform on byte $E0. The low result is -32 or +32.
01:A085   8   8   STA $1F           ; Store only the horizontal acceleration byte.
01:A087   8   8   LDA #$10
01:A089   8   8   JSL $018CB3       ; Use the vertical transform on byte $10, producing +16 or -16.
01:A08D   8   8   STA $1E           ; Store the signed vertical byte separately.
```

### 01:A095

Initialize word velocities with the same two transforms.

```asm
; Source    M   X   Instruction       Interpretation
01:A095   8   8   REP #$20          ; Explicitly select 16-bit arithmetic after the intervening command call.
01:A097  16   8   LDA #$FC00
01:A09A  16   8   JSL $018CA4       ; The $FC00 input becomes +1024 when bit 6 is set or remains -1024 when clear.
01:A09E  16   8   STA $1A           ; Write the initial horizontal velocity as a word.
01:A0A0  16   8   LDA #$0000
01:A0A3  16   8   JSL $018CB3       ; Zero remains zero regardless of the vertical bit.
01:A0A7  16   8   STA $1C           ; Both blades start with zero vertical velocity. Their vertical acceleration bytes differ.
```

### 01:A0C2

Set the sibling's vertical flag before that slot reaches its own dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:A0C2   8   8   PHP               ; Save the M8/X8 caller state.
01:A0C3   8   8   SEP #$20
01:A0C5   8   8   REP #$10          ; Use a word index for the allocated weapon address.
01:A0C7   8  16   STA $0001         ; Preserve the requested subtype in scratch memory.
01:A0CA   8  16   JSL $02D8C4       ; Request a free weapon record.
01:A0CE   8  16   BNE $01:A0FD      ; No slot skips all sibling writes.
01:A0D0   8  16   INC $0A0D         ; Count only a successful allocation.
01:A0D3   8  16   LDA #$01
01:A0D5   8  16   STA $0000,X       ; Activate the new weapon.
01:A0D8   8  16   LDA $0000
01:A0DB   8  16   STA $000A,X       ; Copy the saved ID.
01:A0DE   8  16   LDA $11
01:A0E0   8  16   ORA #$80          ; Set vertical flip while keeping the parent's horizontal bit.
01:A0E2   8  16   STA $0011,X       ; Store the flipped attributes in the sibling.
01:A0E5   8  16   LDA $0001
01:A0E8   8  16   STA $000B,X       ; Set the saved nonzero subtype so the initialization branch keeps the supplied flags.
01:A0EB   8  16   STZ $0001,X       ; Start at state zero.
01:A0EE   8  16   REP #$20
01:A0F0  16  16   LDA $05
01:A0F2  16  16   STA $0005,X       ; Copy integer X only.
01:A0F5  16  16   LDA $08
01:A0F7  16  16   STA $0008,X       ; Copy integer Y only.
01:A0FA  16  16   PLP               ; Restore the caller's byte widths before returning success.
```

### 01:A0FB

Successful sibling creation.

```asm
; Source    M   X   Instruction       Interpretation
01:A0FB   8   8   CLC               ; Return carry clear.
01:A0FC   8   8   RTS
```

### 01:A0FD

Allocation failed with M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
01:A0FD   8  16   PLP               ; Restore the initial byte widths.
```

### 01:A0FE

Failed sibling creation.

```asm
; Source    M   X   Instruction       Interpretation
01:A0FE   8   8   SEC               ; Return carry set.
01:A0FF   8   8   RTS
```

## Sources

- `docs/parity/x3-triad-thunder/README.md`
- `EnemyExtractor/PlayerWeaponExtractor.TriadThunder.cs`
- `XSharp/Engine/Players/X3TriadNode.cs`
- `XSharp/Engine/Players/X3TriadArc.cs`
- `docs/parity/x3-tornado-fang/README.md`
- `XSharp/Engine/Players/X3TornadoFangControl.cs`
- `docs/parity/x3-spinning-blade/README.md`
- `docs/parity/x3-triad-thunder/native/ordinary.asm`
- `docs/parity/x3-triad-thunder/native/arc.asm`

## Open questions

- The helpers use direct long calls to ROM $01:8CA4 and $01:8CB3, at headerless LoROM file offsets $008CA4 and $008CB3. No WRAM relocation is required by these call sites. Modes in the shared helper blocks show the effect caller. The same opcodes also run with byte callers because REP selects a word accumulator before BIT and PLP restores both widths.
- For images 10 through 39 the 30 offsets resolve to 14 distinct starts in the $95-byte fragment region, with zero to four triples per run. The native path lacks an explicit image bound before indexing. X3TriadArc.ScatterStart instead selects the empty run for out-of-range images. Reachability of those inputs is unverified.
- X3TriadNode uses one sign for the crossing pair and X3TriadArc.Fragment uses separate signs for the two axes, reversing the native Y convention for screen velocity. The static comparison does not validate update order, allocator pressure, actor motion or gameplay rendering.
- The direction helpers restore P, not the old accumulator high byte. The selected M8 consumers store only a byte. No inference is made about unrelated callers that later expose the hidden high byte.
