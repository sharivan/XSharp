# X1 — Wall kick side selection, break flags and effect offsets

X1 USA tries the positive side before the negative side. Each side checks a lower, center and upper point in that order, advancing only for six-bit material codes below $34. Code $36 rejects that side immediately. Only $3C at the lower point returns C=1 and V=1. Other accepted codes return C=1 and V=0. Success supplies Y=$00 or $40 according to the side. The airborne callers consume those flags, the dash callers test only carry and the slide caller ignores both flags. Player +$81 is a zero-based probe ordinal, not a success bit. The kick effect uses it to index a signed vertical offset. With descriptor $86:A552, horizontal terrain checks use 15 pixels while the effect itself is placed 14 pixels from the player. The player wrapper sets D=$0BA8. Caller conventions and local byte immediates establish 8-bit A and indexes at the public controller calls. The probe widens only indexes and restores byte indexes on all return paths.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page D=$0BA8 | +$20 | 2 | Current DB-relative collision descriptor pointer. Reloaded as 16-bit X before indexed byte accesses. | `81:9E09`, `84:995A`, `84:9A3A`, `84:9A47`, `84:9A75`, `84:9A87` |
| Player direct page D=$0BA8 | +$29 | 1 | Signed horizontal sample displacement in pixels. Recomputed for the second side only if the first side fails. | `84:996B`, `84:997F`, `84:9993`, `84:9A55` |
| Player direct page D=$0BA8 | +$2A | 1 | Signed vertical sample displacement in pixels. Lower, middle and upper use +8, -1 and -18 respectively for $A552. | `84:9966`, `84:9A64`, `84:9A7A`, `84:9A90` |
| Player direct page D=$0BA8 | +$2C | 1 | The airborne and dash paths test bit 7. When set, airborne callers take bit 6 for the side. The slide caller instead tests the low two bits for an ordinal override. | `81:8573`, `81:8577`, `81:87C2`, `81:88AA`, `81:88AC`, `81:9748`, `81:97AD` |
| Player direct page D=$0BA8 | +$3B | 1 | Fresh input byte. Bit 7 gates new airborne kick requests. | `81:856D`, `81:87BC` |
| Player direct page D=$0BA8 | +$4F | 1 | Kick facing, obtained by toggling bit 6 of the selected side in Y. | `81:9690`, `81:8729` |
| Player direct page D=$0BA8 | +$56 | 1 | Wall buffer set to decimal ten by both eligible dash routes. No decrement takes place here. | `81:9754`, `81:97B9` |
| Player direct page D=$0BA8 | +$69 | 1 | Kick direction. Tested as bit 14 of the word starting at +$68 when positioning the effect. | `81:872B`, `81:9DDB` |
| Player direct page D=$0BA8 | +$81 | 1 | Zero-based index of the last side sample. Zero is lower, one is center and two is upper. A miss can leave any of these values. Only C indicates success. The code performs no extra bounds check before effect indexing. | `84:9A57`, `84:9A73`, `84:9A85`, `81:857A`, `81:857C`, `81:87CB`, `81:88B2`, `81:9DE7` |
| Player direct page D=$0BA8 | +$8A | 1 | Nonzero bypasses the special state requests for $3E and $3F in favor of a kick. | `81:859F`, `81:85A6`, `81:87EE`, `81:87F5` |
| DB:word at player +$20 | +$05 | 2 | Signed pixel center offsets X then Y. The $A552 example uses zero and -1. | `84:9A52`, `84:9A59`, `84:9A77`, `84:9A89` |
| DB:word at player +$20 | +$07 | 3 | Half width, half height and lower inset in bytes. Use all three for the side pattern, but omit the inset when forming the upper point. | `84:9A3C`, `84:9A49`, `84:9A5D`, `84:9A61`, `84:9A8D` |
| DB:$BACF with DB=$86 | +$00 | 3 | Signed vertical effect offsets indexed by ordinal with one-byte stride. The CPU loads a word and masks it, so ordinal two also fetches the next, unused byte. | `81:9DED`, `81:9DF0`, `81:9DF8` |
| Allocated effect slot in X | +$05 | 2 | Effect integer X at player X plus or minus 14 pixels. | `81:9DE4` |
| Allocated effect slot in X | +$08 | 2 | Effect integer Y at player Y plus the sign-extended table entry. | `81:9DFE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:9A25` | `36 9A 84` | encoded | `84:9A36` | `84:9A24` | First side, positive displacement. |
| `84:9A2B` | `43 9A 84` | encoded | `84:9A43` | `84:9A2A` | Fallback side, negative displacement. |
| `84:9A67` | `A4 90` | `84` | `84:90A4` | `84:9A66` | Program-bank relative material lookup for the lower sample. The local entry returns with RTS. |
| `84:9A7D` | `A4 90` | `84` | `84:90A4` | `84:9A7C` | Program-bank relative material lookup for the middle sample. The local entry returns with RTS. |
| `84:9A93` | `A4 90` | `84` | `84:90A4` | `84:9A92` | Program-bank relative material lookup for the upper sample. The local entry returns with RTS. |
| `81:8588` | `24 9A 84` | encoded | `84:9A24` | `81:8587` | Long call from the falling path. |
| `81:87D7` | `24 9A 84` | encoded | `84:9A24` | `81:87D6` | Long call from the active kick path. |
| `81:88A7` | `24 9A 84` | encoded | `84:9A24` | `81:88A6` | Long call from the slide path. |
| `81:974D` | `24 9A 84` | encoded | `84:9A24` | `81:974C` | Long call from the command dash path. |
| `81:97B2` | `24 9A 84` | encoded | `84:9A24` | `81:97B1` | Long call from the button dash path. |
| `81:8582` | `58 99 84` | encoded | `84:9958` | `81:8581` | Falling head clearance check. |
| `81:87D1` | `58 99 84` | encoded | `84:9958` | `81:87D0` | Repeated-kick head clearance check. |
| `81:8599` | `F2 98` | `81` | `81:98F2` | `81:8598` | V-set lower breakable action in the falling caller. |
| `81:87E8` | `F2 98` | `81` | `81:98F2` | `81:87E7` | V-set lower breakable action in the repeated-kick caller. |
| `81:859D` | `87 96` | `81` | `81:9687` | `81:859C` | Tail transfer with side in Y. |
| `81:88BA` | `87 96` | `81` | `81:9687` | `81:88B9` | Slide tail transfer with direction derived from +$4E. |
| `81:873A` | `BE 9D` | `81` | `81:9DBE` | `81:8739` | Kick initialization calls the ordinal consumer. |
| `81:9DBF` | `D3 82 82` | encoded | `82:82D3` | `81:9DBE` | Shared small-effect allocator. |
| `81:9E07` | `52 A5` | `86` | `86:A552` | `81:9E06` | Immediate 16-bit descriptor address written to +$20 at $81:9E09. The probe dereferences it through DB-relative indexing. DB=$86 is assumed. |
| `81:9DEE` | `CF BA` | `86` | `86:BACF` | `81:9DED` | Base operand of LDA absolute,Y in DB=$86. The three signed entries have stride one and correspond to zero through two. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:9A24

Probe the positive side first, then the negative side on failure.

```asm
; Source    M   X   Instruction       Interpretation
84:9A24   8   8   JSL $849A36       ; The first side uses descriptor[5] + descriptor[7] + 8. No held-direction mask is read here.
84:9A28   8   8   BCS $84:9A33      ; Carry set selects the first side immediately, including when both sides would qualify.
84:9A2A   8   8   JSL $849A43       ; Only a rejected first side reaches the subtraction path.
84:9A2E   8   8   BCC $84:9A35      ; A second failure goes straight to RTL. No direction is assigned in Y on this branch.
84:9A30   8   8   LDY #$40          ; Negative side accepted. Set Y to $40 without disturbing C or V.
84:9A32   8   8   RTL               ; A retains the accepted six-bit material code.
```

### 84:9A33

Return the positive-side direction or leave Y unspecified on double failure.

```asm
; Source    M   X   Instruction       Interpretation
84:9A33   8   8   LDY #$00          ; Positive side accepted. Y=$00 preserves the carry and overflow results.
84:9A35   8   8   RTL               ; Double failure reaches only this RTL with C clear. Neither V nor Y should be interpreted on failure.
```

### 84:9A36

Calculate the positive displacement component.

```asm
; Source    M   X   Instruction       Interpretation
84:9A36   8   8   SEP #$20          ; Use an 8-bit accumulator for descriptor bytes.
84:9A38   8   8   REP #$11          ; Widen X and Y and clear carry before adding eight.
84:9A3A   8  16   LDX $20           ; Use the current 16-bit descriptor address relative to DB.
84:9A3C   8  16   LDA $0007,X
84:9A3F   8  16   ADC #$08          ; Add eight to the descriptor half width.
84:9A41   8  16   BRA $84:9A51      ; Continue with the common center offset and vertical tests.
```

### 84:9A43

Calculate the negative displacement component.

```asm
; Source    M   X   Instruction       Interpretation
84:9A43   8   8   SEP #$21          ; Set carry for subtraction and select 8-bit A.
84:9A45   8   8   REP #$10          ; Enable 16-bit indexes without changing carry.
84:9A47   8  16   LDX $20           ; Reload the pointer because the second side is a new attempt.
84:9A49   8  16   LDA $0007,X
84:9A4C   8  16   EOR #$FF          ; Complement and increment to negate the half width. Neither instruction changes carry.
84:9A4E   8  16   INC A
84:9A4F   8  16   SBC #$08          ; Subtract eight more pixels, then fall into the common origin addition.
```

### 84:9A51

Store the side offset, reset the ordinal and test the lower point.

```asm
; Source    M   X   Instruction       Interpretation
84:9A51   8  16   CLC               ; Clear carry before adding the horizontal center byte.
84:9A52   8  16   ADC $0005,X
84:9A55   8  16   STA $29           ; Write the signed probe displacement to +$29. With descriptor $A552 this is +15 or -15.
84:9A57   8  16   STZ $81           ; Start each side at ordinal zero. This discards the first side index on retry.
84:9A59   8  16   LDA $0006,X
84:9A5C   8  16   CLC
84:9A5D   8  16   ADC $0008,X
84:9A60   8  16   SEC
84:9A61   8  16   SBC $0009,X
84:9A64   8  16   STA $2A           ; Lower Y displacement is descriptor[6] + descriptor[8] - descriptor[9]. The $A552 record yields +8.
84:9A66   8  16   JSR $90A4         ; Sample terrain using the player position and the signed offsets. The $90A4 entry preserves M=8 and X=16.
84:9A69   8  16   AND #$3F          ; Only the low six bits participate in these tests.
84:9A6B   8  16   CMP #$3C
84:9A6D   8  16   BEQ $84:9AA8      ; Equality with $3C already sets C. Only the lower point has this special exit.
84:9A6F   8  16   CMP #$34
84:9A71   8  16   BCS $84:9A9B      ; An unsigned code of $34 or above goes directly to the $36 rejection check.
84:9A73   8  16   INC $81           ; Advance to the middle point only for a code below $34.
```

### 84:9A75

Check the center and advance only on a low code.

```asm
; Source    M   X   Instruction       Interpretation
84:9A75   8  16   LDX $20           ; Reload the descriptor into 16-bit X.
84:9A77   8  16   LDA $0006,X
84:9A7A   8  16   STA $2A           ; Use descriptor[6] alone for the middle sample, -1 on $A552.
84:9A7C   8  16   JSR $90A4         ; Read the material at the same side offset.
84:9A7F   8  16   AND #$3F
84:9A81   8  16   CMP #$34
84:9A83   8  16   BCS $84:9A9B      ; Any six-bit code at or above $34 ends sampling of this side. A center $3C follows the ordinary success exit.
84:9A85   8  16   INC $81           ; An empty or low-code center advances the ordinal from one to two.
```

### 84:9A87

Try the upper point and decide ordinary success for all three heights.

```asm
; Source    M   X   Instruction       Interpretation
84:9A87   8  16   LDX $20
84:9A89   8  16   LDA $0006,X
84:9A8C   8  16   SEC
84:9A8D   8  16   SBC $0008,X
84:9A90   8  16   STA $2A           ; Store descriptor[6] - descriptor[8]. The $A552 record yields -18.
84:9A92   8  16   JSR $90A4         ; Final material read for this side.
84:9A95   8  16   AND #$3F
84:9A97   8  16   CMP #$34
84:9A99   8  16   BCC $84:9AA4      ; Below $34 at the upper point exhausts this side.
84:9A9B   8  16   CMP #$36          ; All non-special candidates meet here. Compare the masked code to $36.
84:9A9D   8  16   BEQ $84:9AA4      ; Reject $36 without trying a higher point on the same side.
84:9A9F   8  16   SEP #$11          ; Set carry and restore byte indexes. Accepted values include $34 and $35 despite the preceding comparison.
84:9AA1   8   8   REP #$40          ; Clear V for an ordinary hit. This includes $3C at either of the two upper samples.
84:9AA3   8   8   RTL               ; Return with A equal to the masked code, C set, V clear.
```

### 84:9AA4

Reject this side without clearing the last probe ordinal.

```asm
; Source    M   X   Instruction       Interpretation
84:9AA4   8  16   SEP #$10          ; Narrow both indexes. There is no explicit V normalization on failure.
84:9AA6   8   8   CLC               ; Clear C for a failed side, including the $36 case.
84:9AA7   8   8   RTL
```

### 84:9AA8

Report a breakable lower contact.

```asm
; Source    M   X   Instruction       Interpretation
84:9AA8   8  16   SEP #$50          ; Set V and restore byte indexes. Carry remains set from the equal comparison with $3C at $84:9A6B.
84:9AAA   8   8   RTL               ; Return with A=$3C, C=1, V=1 and +$81 still zero.
```

### 84:9958

Before the two airborne calls, check head clearance at center, positive edge and negative edge.

```asm
; Source    M   X   Instruction       Interpretation
84:9958   8   8   REP #$10          ; Enter with byte A. Enable 16-bit indexes before loading +$20.
84:995A   8  16   LDX $20
84:995C   8  16   LDA $0006,X
84:995F   8  16   SEC
84:9960   8  16   SBC $0008,X
84:9963   8  16   SEC
84:9964   8  16   SBC #$02
84:9966   8  16   STA $2A           ; Set Y offset to descriptor[6] - descriptor[8] - 2, or -20 on $A552.
84:9968   8  16   LDA $0005,X
84:996B   8  16   STA $29           ; Start at the horizontal center.
84:996D   8  16   JSR $90A4         ; Read the center material and mask it to six bits.
84:9970   8  16   AND #$3F
84:9972   8  16   CMP #$34
84:9974   8  16   BCS $84:999C      ; Stop at the first code at or above $34.
84:9976   8  16   LDX $20
84:9978   8  16   LDA $0005,X
84:997B   8  16   CLC
84:997C   8  16   ADC $0007,X
84:997F   8  16   STA $29           ; Second sample uses center plus half width without the extra side-probe margin.
84:9981   8  16   JSR $90A4         ; Read the positive edge at the same height.
84:9984   8  16   AND #$3F
84:9986   8  16   CMP #$34
84:9988   8  16   BCS $84:999C      ; A candidate stops the search before the opposite edge.
84:998A   8  16   LDX $20
84:998C   8  16   LDA $0005,X
84:998F   8  16   SEC
84:9990   8  16   SBC $0007,X
84:9993   8  16   STA $29           ; Final sample uses center minus half width.
84:9995   8  16   JSR $90A4         ; Read the negative edge and apply the same unsigned threshold.
84:9998   8  16   AND #$3F
84:999A   8  16   CMP #$34
84:999C   8  16   SEP #$10          ; Restore byte indexes while retaining the comparison carry.
84:999E   8   8   BCC $84:99AE      ; No candidate means C clear for the caller.
84:99A0   8   8   CMP #$3C
84:99A2   8   8   BNE $84:99AD      ; A candidate other than $3C blocks the kick.
84:99A4   8   8   LDA $1F99
84:99A7   8   8   BIT #$01
84:99A9   8   8   BEQ $84:99AD      ; For $3C only, require bit zero of $1F99, the helmet flag.
84:99AB   8   8   CLC               ; The helmet exception clears carry. It does not remove a tile here.
84:99AC   8   8   RTL
```

### 84:99AD

Return a blocked headroom result or retain a prior clear carry.

```asm
; Source    M   X   Instruction       Interpretation
84:99AD   8   8   SEC               ; Set C for blocked headroom. The no-obstruction branch lands one instruction later.
84:99AE   8   8   RTL               ; Both callers test carry before entering the side helper.
```

### 81:856D

Falling controller can use a preexisting contact instead of probing terrain.

```asm
; Source    M   X   Instruction       Interpretation
81:856D   8   8   LDA $3B
81:856F   8   8   BIT #$80          ; Test bit 7 of the new input byte.
81:8571   8   8   BEQ $81:85B4      ; Without the jump edge, continue ordinary falling.
81:8573   8   8   LDA $2C
81:8575   8   8   BPL $81:8581      ; A clear sign bit on +$2C requires the normal headroom and wall tests.
81:8577   8   8   AND #$40          ; Otherwise extract direction from contact bit 6 and put it in Y.
81:8579   8   8   TAY
81:857A   8   8   STZ $81           ; Clear and increment sets the center ordinal one without reading a tile.
81:857C   8   8   INC $81
81:857E   8   8   JMP $9687         ; Jump directly to the kick request.
```

### 81:8581

Falling path uses C, the material byte and V in that order.

```asm
; Source    M   X   Instruction       Interpretation
81:8581   8   8   JSL $849958       ; Headroom test returns byte indexes.
81:8585   8   8   BCS $81:85B4      ; Blocked headroom skips the wall check.
81:8587   8   8   JSL $849A24       ; Call the two-sided terrain query.
81:858B   8   8   BCC $81:85AD      ; No qualifying side continues at the separate +$3C check.
81:858D   8   8   CMP #$3E
81:858F   8   8   BEQ $81:859F      ; Material $3E has a separate route controlled by +$8A.
81:8591   8   8   CMP #$3F
81:8593   8   8   BEQ $81:85A6      ; Material $3F has a second such route.
81:8595   8   8   BVC $81:859C      ; CMP leaves V unchanged. Only the lower $3C result enters the optional action.
81:8597   8   8   PHY               ; Preserve the selected side as a one-byte Y value.
81:8598   8   8   JSR $98F2         ; Call the optional boots helper. The request is not conditional on a successful break.
81:859B   8   8   PLY               ; Restore the original selected side.
81:859C   8   8   JMP $9687         ; Transfer to the kick request.
```

### 81:859F

Handle $3E when falling.

```asm
; Source    M   X   Instruction       Interpretation
81:859F   8   8   LDA $8A
81:85A1   8   8   BNE $81:859C      ; Nonzero +$8A still requests the kick.
81:85A3   8   8   JMP $967C         ; Zero uses the $0E request instead.
```

### 81:85A6

Handle $3F when falling.

```asm
; Source    M   X   Instruction       Interpretation
81:85A6   8   8   LDA $8A
81:85A8   8   8   BNE $81:859C      ; Nonzero +$8A still requests the kick.
81:85AA   8   8   JMP $96CB         ; Zero uses the $0C request instead.
```

### 81:87BC

An active kick can request another kick using a supplied contact.

```asm
; Source    M   X   Instruction       Interpretation
81:87BC   8   8   LDA $3B
81:87BE   8   8   BIT #$80
81:87C0   8   8   BEQ $81:87FC      ; No fresh jump resumes the current kick countdown.
81:87C2   8   8   LDA $2C
81:87C4   8   8   BPL $81:87D0      ; A nonnegative +$2C requires terrain tests.
81:87C6   8   8   AND #$40          ; Otherwise take bit 6 as the side.
81:87C8   8   8   TAY
81:87C9   8   8   STZ $81
81:87CB   8   8   INC $81           ; Use ordinal one for this contact path.
81:87CD   8   8   JMP $9687         ; Request the new kick without a wall lookup.
```

### 81:87D0

A repeated kick uses the same positive and negative probes.

```asm
; Source    M   X   Instruction       Interpretation
81:87D0   8   8   JSL $849958       ; Test headroom before the wall.
81:87D4   8   8   BCS $81:87FC      ; Blocked headroom goes to the existing kick countdown.
81:87D6   8   8   JSL $849A24       ; Query the two sides with M=8 and X=8.
81:87DA   8   8   BCC $81:87FC      ; A miss resumes the current kick.
81:87DC   8   8   CMP #$3E
81:87DE   8   8   BEQ $81:87EE      ; Handle $3E separately.
81:87E0   8   8   CMP #$3F
81:87E2   8   8   BEQ $81:87F5      ; Handle $3F separately.
81:87E4   8   8   BVC $81:87EB      ; V clear goes straight to the kick request.
81:87E6   8   8   PHY
81:87E7   8   8   JSR $98F2         ; Save and restore Y around the V-set helper.
81:87EA   8   8   PLY
81:87EB   8   8   JMP $9687         ; Use the selected side for the new request.
```

### 81:87EE

Handle $3E during a kick.

```asm
; Source    M   X   Instruction       Interpretation
81:87EE   8   8   LDA $8A
81:87F0   8   8   BNE $81:87EB      ; Nonzero +$8A allows another kick.
81:87F2   8   8   JMP $967C         ; Zero selects the alternate $0E request.
```

### 81:87F5

Handle $3F during a kick.

```asm
; Source    M   X   Instruction       Interpretation
81:87F5   8   8   LDA $8A
81:87F7   8   8   BNE $81:87EB      ; Nonzero +$8A allows another kick.
81:87F9   8   8   JMP $96CB         ; Zero selects the alternate $0C request.
```

### 81:88A6

Slide jumps retain the probe ordinal but ignore the returned flags and side.

```asm
; Source    M   X   Instruction       Interpretation
81:88A6   8   8   JSL $849A24       ; Call even though the slide path already selected its direction. This refreshes +$81 and the offsets.
81:88AA   8   8   LDA $2C
81:88AC   8   8   BIT #$03
81:88AE   8   8   BEQ $81:88B4      ; With neither low bit of +$2C set, leave the last attempted ordinal intact, even if C was clear.
81:88B0   8   8   LDA #$01
81:88B2   8   8   STA $81           ; Otherwise force the middle ordinal.
81:88B4   8   8   LDA $4E
81:88B6   8   8   EOR #$40          ; Use saved slide direction XOR $40 instead of the side returned by the helper.
81:88B8   8   8   TAY
81:88B9   8   8   JMP $9687         ; The shared request flips bit 6 again. Neither C nor V gates this jump.
```

### 81:9748

The command dash wall path consumes carry only.

```asm
; Source    M   X   Instruction       Interpretation
81:9748   8   8   LDA $2C
81:974A   8   8   BMI $81:9752      ; A supplied contact with bit 7 set bypasses the terrain query.
81:974C   8   8   JSL $849A24       ; Otherwise probe both sides for the eligible command states.
81:9750   8   8   BCC $81:9757      ; A miss continues the other dash checks.
81:9752   8   8   LDA #$0A
81:9754   8   8   STA $56           ; A hit writes ten to the wall buffer. This branch never examines V or Y.
81:9756   8   8   RTS
```

### 81:97AD

The button dash wall path uses the same carry convention.

```asm
; Source    M   X   Instruction       Interpretation
81:97AD   8   8   LDA $2C
81:97AF   8   8   BMI $81:97B7      ; Sign bit set also bypasses this query.
81:97B1   8   8   JSL $849A24       ; Test for a wall when no supplied contact overrides it.
81:97B5   8   8   BCC $81:97BC      ; Carry clear continues normal dash admission.
81:97B7   8   8   LDA #$0A
81:97B9   8   8   STA $56           ; Otherwise write ten to the same buffer.
81:97BB   8   8   RTS
```

### 81:9687

Turn the selected side into kick direction and request state $10.

```asm
; Source    M   X   Instruction       Interpretation
81:9687   8   8   SEP #$30
81:9689   8   8   STZ $55           ; Clear the two motion latches.
81:968B   8   8   STZ $6C
81:968D   8   8   TYA               ; Transfer the caller-supplied side to byte A.
81:968E   8   8   EOR #$40
81:9690   8   8   STA $4F           ; Store Y XOR $40. Positive probe success therefore leads to $40 and negative success to zero on the airborne paths.
81:9692   8   8   LDA #$10
81:9694   8   8   STA $02           ; Select main state $10.
81:9696   8   8   STZ $03           ; Request its initializer, preserving +$81.
81:9698   8   8   RTS
```

### 81:8729

The kick initializer copies the selected direction and asks for an effect.

```asm
; Source    M   X   Instruction       Interpretation
81:8729   8   8   LDA $4F
81:872B   8   8   STA $69           ; Install the direction saved by the kick request.
81:872D   8   8   STZ $79
81:872F   8   8   STZ $7A
81:8731   8   8   LDA $11
81:8733   8   8   AND #$3F
81:8735   8   8   ORA $69
81:8737   8   8   STA $11           ; Keep the lower six existing flags and merge the new orientation.
81:8739   8   8   JSR $9DBE         ; Call the effect allocator with byte A and indexes.
```

### 81:9DBE

Request one entry from the shared small-effect pool.

```asm
; Source    M   X   Instruction       Interpretation
81:9DBE   8   8   JSL $8282D3       ; The allocator returns Z set on success, with 8-bit A and 16-bit X on both exits.
```

### 81:9DC2

Convert the chosen probe ordinal to an effect position.

```asm
; Source    M   X   Instruction       Interpretation
81:9DC2   8  16   BNE $81:9E01      ; A full pool skips all effect writes.
81:9DC4   8  16   INC $0000,X       ; Increment the leading slot byte.
81:9DC7   8  16   LDA #$10
81:9DC9   8  16   STA $000A,X       ; Store effect type $10.
81:9DCC   8  16   LDA #$0E
81:9DCE   8  16   STA $000B,X       ; Store subtype $0E.
81:9DD1   8  16   LDA $11
81:9DD3   8  16   STA $0011,X       ; Copy the player orientation and flags.
81:9DD6   8  16   REP #$21          ; Widen A and clear C for the position addition.
81:9DD8  16  16   LDA #$FFF2
81:9DDB  16  16   BIT $68           ; The 16-bit BIT at +$68 exposes bit 6 of +$69 through V.
81:9DDD  16  16   BVC $81:9DE2      ; V clear keeps -14. Otherwise load +14.
81:9DDF  16  16   LDA #$000E
81:9DE2  16  16   ADC $05
81:9DE4  16  16   STA $0005,X       ; Store the integer X coordinate with this displacement. The terrain query used a different distance.
81:9DE7  16  16   LDA $81
81:9DE9  16  16   AND #$00FF        ; Discard the neighboring byte before transferring the ordinal to 16-bit Y.
81:9DEC  16  16   TAY
81:9DED  16  16   LDA $BACF,Y       ; Read a word at DB:$BACF plus the unscaled ordinal. Only the low byte survives.
81:9DF0  16  16   AND #$00FF
81:9DF3  16  16   BIT #$0080        ; Test the sign of the selected byte.
81:9DF6  16  16   BEQ $81:9DFB      ; Skip sign extension for nonnegative offsets.
81:9DF8  16  16   ORA #$FF00        ; Extend $F0 to $FFF0, or -16.
81:9DFB  16  16   CLC
81:9DFC  16  16   ADC $08
81:9DFE  16  16   STA $0008,X       ; Write integer player Y plus the selected offset. The three entries are +18, 0 and -16.
```

### 81:9E01

Restore byte mode after effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
81:9E01  16  16   SEP #$30          ; The shown widths are from the success path. Failure arrives with M=8 and X=16. Both exit with M=8 and X=8.
81:9E03   8   8   RTS
```

### 81:9E04

A player descriptor writer supplies a concrete record for the arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
81:9E04   8   8   REP #$20          ; Widen A for the pointer store.
81:9E06  16   8   LDA #$A552        ; The immediate word selects $A552 in the current data bank.
81:9E09  16   8   STA $20           ; Store both pointer bytes. With DB=$86 the five relevant bytes at +5 through +9 are 0, -1, 7, 17 and 8.
81:9E0B  16   8   SEP #$20          ; Return A to byte mode.
81:9E0D   8   8   RTS
```

## Sources

- `docs/parity/iceless/landing-fix/README.md`
- `docs/parity/iceless/wall-source.json`
- `tools/parity/extract_armor_source.py`
- `docs/parity/player-armor-source.json`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/X1DashPresentationEffectsTests.cs`
- `docs/parity/native-code/x1/x1-wall-contact.md`
- `docs/parity/native-code/x1/x1-dash-command.md`

## Open questions

- Static analysis of SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No live observation, second revision or managed test run. The descriptor and effect table reads assume DB=$86. The helper accepts the active descriptor, so the $A552 example is not universal.
- Player.X1WallProbeOffset uses a single side at 14 pixels and returns zero for a lower breakable tile. The native $A552 probe samples at 15 pixels, and lower $3C leaves ordinal zero at probe return. Ordinal zero would select +18 if retained until emission. The caller can override that byte, and the optional break path may change terrain. No claim of a reproduced gameplay divergence.
- X1WallKickProbesReadNativeCellBoundariesBeforeWorldOffset exercises two vertical boundaries at X=120 on the left. Both 120-14 and 120-15 fall in cell 6. To distinguish the two formulas, compare X=126 where 112 and 111 fall in cells 7 and 6. Also check simultaneous walls, a lower $36 over a valid center, upper versus lower $3C and a slide jump with both sides empty.
- The terrain service and optional boot action are shared routines. This note checks their call interfaces and flag use. It does not establish the active level map, whether a particular tile is replaced, the lifetime of every saved ordinal or the final rendered frame.
