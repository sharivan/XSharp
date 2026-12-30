# X2 — B61. Morgun projectile position, contact eligibility and final movement

Entry $15:FA1F at file $0AFA1F, M8/X8 and DBR=$06, D at the projectile. ID $0E loads the direction selected by its parent. The first movement can publish the slot but cannot harm the player yet. A later visit may harm the player without a fresh submission. These tests use a real release from each facing, with controlled positions for the player and camera edges.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile | +$01 | 1 | Zero at reservation and one after initialization. | `15:FA1F`, `15:FA57` |
| Projectile | +$0B | 1 | Direction code used to index the pair of speed words. | `15:FA39`, `15:FA3D` |
| Projectile | +$0E | 1 | Submission marker and retained eligibility. | `00:D1B8`, `08:D758`, `00:D87B`, `00:D882` |
| Projectile | +$1A | 4 | Horizontal and upward velocity words. | `15:FA43`, `15:FA48`, `00:D9B4`, `00:D9CA` |
| Projectile | +$37 | 1 | Remaining movement lifetime including the final zero exit. | `15:FA37`, `15:FA60`, `15:FA70` |
| Absolute low WRAM | $09CC | 1 | Low bit controls late submission. | `15:FA76` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA53` | `DE FA` | `00` | `00:FADE` | `00:D1BE` | Projectile ID $0E. |
| `00:FADF` | `1F FA 15` | encoded | `15:FA1F` | `00:FADE` | Flame controller. |
| `15:FA5B` | `13 D8 00` | encoded | `00:D813` | `15:FA5A` | Range before movement. |
| `15:FA69` | `AF D9 00` | encoded | `00:D9AF` | `15:FA68` | Integrate. |
| `15:FA6D` | `52 D7 08` | encoded | `08:D752` | `15:FA6C` | Test player. |
| `15:FA7D` | `59 D8 00` | encoded | `00:D859` | `15:FA7C` | Submit after movement. |
| `15:FA81` | `67 DB 00` | encoded | `00:DB67` | `15:FA80` | Retire. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:F324` | `037324` | `15:FA40`, `15:FA45` | 32 | 4 | 2 + 2 | 128 | Two signed velocity words. The controlled codes span a complete rotation in 32 steps. |
| `06:DF25` | `035F25` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 57125. Projectile center adjustment and radii. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1AA

Dispatch the projectile after copying both integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:D1AA   8   8   REP #$20
00:D1AC  16   8   LDA $05
00:D1AE  16   8   STA $22           ; The projectile was reserved with whole X and Y only.
00:D1B0  16   8   LDA $08
00:D1B2  16   8   STA $24
00:D1B4  16   8   SEP #$20
00:D1B6   8   8   LDA #$80
00:D1B8   8   8   TRB $0E           ; Clear bit seven without removing retained bit zero.
00:D1BA   8   8   LDA $0A
00:D1BC   8   8   ASL A
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; ID $0E selects byte offset $1C.
```

### 00:FADE

Call the bank-$15 projectile controller.

```asm
; Source    M   X   Instruction       Interpretation
00:FADE   8   8   JSL $15FA1F       ; D remains at the projectile.
00:FAE2   8   8   RTS
```

### 15:FA1F

First visit after reservation.

```asm
; Source    M   X   Instruction       Interpretation
15:FA1F   8   8   LDA $01
15:FA21   8   8   BNE $15:FA5A      ; The phase byte begins at zero.
15:FA23   8   8   STZ $12
15:FA25   8   8   LDA $11
15:FA27   8   8   ORA #$30
15:FA29   8   8   STA $11           ; Retain the direction set by the parent.
15:FA2B   8   8   LDA #$03
15:FA2D   8   8   STA $26           ; Three damage.
15:FA2F   8   8   STA $27           ; Three HP.
15:FA31   8   8   STZ $30
15:FA33   8   8   STZ $28
15:FA35   8   8   LDA #$5A
15:FA37   8   8   STA $37           ; Ninety before the first decrement.
15:FA39   8   8   LDA $0B
15:FA3B   8   8   ASL A
15:FA3C   8   8   ASL A
15:FA3D   8   8   TAX               ; Byte index four times the direction code.
15:FA3E   8   8   REP #$20
15:FA40  16   8   LDA $F324,X       ; Horizontal speed from the first word.
15:FA43  16   8   STA $1A
15:FA45  16   8   LDA $F326,X       ; Upward speed from the second word.
15:FA48  16   8   STA $1C
15:FA4A  16   8   LDA #$DF25
15:FA4D  16   8   STA $20           ; Store $DF25, a horizontal displacement of magnitude one with radii four.
15:FA4F  16   8   SEP #$20
15:FA51   8   8   LDA #$05
15:FA53   8   8   JSL $08C690       ; Program five starts on frame 28 with three remaining.
15:FA57   8   8   INC $01
15:FA59   8   8   RTL               ; No player check or movement yet.
```

### 15:FA5A

Range check, decrement, move, player and optional submission.

```asm
; Source    M   X   Instruction       Interpretation
15:FA5A   8   8   JSL $00D813
15:FA5E   8   8   BCS $15:FA80      ; Outside the larger rectangle, retire without decrementing.
15:FA60   8   8   DEC $37           ; At age 90 the timer reaches zero.
15:FA62   8   8   BEQ $15:FA80
15:FA64   8   8   JSL $08C673
15:FA68   8   8   JSL $00D9AF       ; One through 89 integrate the signed pair.
15:FA6C   8   8   JSL $08D752       ; Player only. No weapon scan here.
15:FA70   8   8   LDA $37
15:FA72   8   8   CMP #$1E
15:FA74   8   8   BCS $15:FA7C      ; Thirty remaining still submits regardless of the phase.
15:FA76   8   8   LDA $09CC
15:FA79   8   8   LSR A
15:FA7A   8   8   BCC $15:FA59      ; Even late phases return with the previous low bit.
15:FA7C   8   8   JML $00D859       ; On 179 this call clears eligibility after the player check.
```

### 15:FA80

Retire on range failure or zero time.

```asm
; Source    M   X   Instruction       Interpretation
15:FA80   8   8   JML $00DB67       ; Both cases clear the leading word.
```

### 00:DB67

Retain the position bytes for possible reuse.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear occupancy and phase together.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E           ; Clear the submission and script marker pair.
00:DB6F  16   8   STZ $2C           ; The prior position and its fractions survive.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D813

Pre-movement range check.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Allow relative X -64 through 319.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Allow relative Y -64 through 287.
00:D831  16   8   SEP #$20          ; Preserve carry for $15:FA5E.
00:D833   8   8   RTL
```

### 00:D9AF

Integrate with retained fractions.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; The first right-facing control adds 284 to X.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Extend the sign and carry to the upper byte.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward speed 425.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Extend the sign and borrow.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore the projectile status.
```

### 00:D9E2

Return in the restored widths.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; The probe enters with byte registers.
```

### 08:D752

Gate the player check using prior submission.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; On 97 the slot has moved but +$0E is zero.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8
08:D76E   8  16   JSL $08D865       ; On 98 compare after the second movement.
08:D772   8  16   BCC $08:D795
08:D774   8  16   JMP $D963         ; The ordinary unarmored player loses three.
```

### 08:D8A5

Add the shot and player radii.

```asm
; Source    M   X   Instruction       Interpretation
08:D8A5   8  16   LDA $0002,X       ; Shot horizontal radius four.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Player radius six.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; Shot vertical radius four.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Player vertical radius fourteen or eight.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
```

### 08:D8D7

Mirror the signed horizontal displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:D8D7  16  16   LDA $0000,X       ; The $DF25 X byte is -1. The following byte is the Y displacement.
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08
08:D8E7  16  16   BVC $08:D8ED      ; On a right-facing projectile negate -1 to +1.
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
```

### 08:D925

Apply the vertical displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:D925  16  16   LDA $0001,X       ; At $DF25 this byte is zero.
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
```

### 00:D859

Post-movement submission window.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Relative X -32 through 287.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Relative Y -16 through 239.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; The first rejection at marker 76 occurs on 179.
00:D87D   8   8   RTL
```

### 00:D87E

Publish in range.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Write $81. The next slot wrapper retains one.
```

## Sources

- `tools/parity/native_notes/x2-shared-02bb7d.json`
- `docs/parity/native-morgun/firing.md`
- `docs/parity/native-code/x2/x2-actor-morgun.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `XSharp.Enemies.X2/Enemies/Functional/Morgun.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `XSharpShared/Math/Fixed/Geometry/Box.cs`
- `tools/parity/test_x2_morgun_fire.py`
- `tools/parity/test_x2_morgun_flame.py`

## Open questions

- At marker 76 the slot reserved on 95 at (2659,273) initializes on 96 with speed (+284,+425) in native 1/256 pixels. On 97 it moves to (2660,271) with fractions (28,87), without player damage. On 98 a centered player loses three HP. At marker 71 the first isolated slot uses code 25 and speed (-501,+99). Both cases save the pre-move position, use program five and give the same setup and contact delay.
- The $DF25 descriptor offsets X by -1 or +1 according to facing. The normal player interval is X -11 through 9 against a left-facing shot and -9 through 11 against a right-facing one. Y is -17 through 19 for both. A dash changes Y to -17 through 7. A normal buster at the same center receives no projectile-side weapon test. In XSharp 999a448e MorgunFlame.GetHitbox at Morgun.cs:364-367 centers the box at (0,-1), leaving its X center unchanged under mirroring.
- In the marker 76 run the timer reaches 30 on 156. On 158 the even phase skips submission with 28 left, retains +$0E equal to one and can still issue player hurt. On 179 the player can be hit before the draw check rejects Y 135. This clears the gate for 180. The last movement on 185 reaches (2757,125) with fractions (188,63). On 186 decrement to zero precedes movement and clears the record. A fresh player position on each repeated visit avoids carrying an earlier hurt request.
- The controls test both camera rectangles and all 32 velocity records, including directions outside the ordinary aim fold. Changing retained fractions to (240,200) before initialization makes the first integer position (2661,272) at unchanged speed. Submission here means CPU eligibility and queue code, without an assertion of displayed frames or measured XSharp runtime order.
