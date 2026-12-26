# X1 — Bee Blader hover reversal across four attack paths

X1 USA 449A00631208FBCC8D58209E66D0D488674B7FB1. Stage 00 type 3 $22 at $85:841A and $85:8459 matches package events 40 and 48, parameters 0 and 1 at (2804,320) and (3444,320). Four reachable same-bank calls at $B9B7, $BA0C, $BA3E and $BA86 share one oscillator. The first step tests trial integer Y against +$35. At distance 12 or greater, reversing velocity and integrating again holds the old position for that update. For landing fraction f in 0..255, the first reversal is call 89 + floor(f/64). Further reversals are 92 calls apart. Position and direction repeat after 184 calls with integer offsets -11 through +11. Arithmetic checks covered all 256 fractions. Attack selection, spawn attempts and allocation failures all retain the same step. BeeBladerMotion.Advance matches this order for in-range motion. BeeBlader.cs saves the muzzle before movement and creates the requested entity after Advance.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$01 | 1 | Even primary offset. Six, eight, ten and twelve all step hover. Fourteen leaves it. | `82:B899`, `82:B995`, `82:B9B3`, `82:BC7F` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$02 | 1 | Attack entry latch or even wreck substate. | `82:B9B5`, `82:B9C9`, `82:BA1A`, `82:BA4C`, `82:BA93` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$05 | 2 | Integer X used at launch before horizontal recoil. No horizontal displacement at $BBD1. | `82:B9EC`, `82:BC09`, `82:BC35`, `82:BD5F` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$07 | 3 | Y position modulo 2^24 in 1/256 pixel units. +$07 is the fraction, +$08..09 the unsigned integer. | `82:B951`, `82:B98F`, `82:8260`, `82:8265`, `82:8271`, `82:8279`, `82:BBD7` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$0A | 1 | Actor $22 temporarily replaced by $27 for both deployment scans. | `82:BA54`, `82:BA5C`, `82:BA6B`, `82:BA73`, `84:A1E2` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$0E | 1 | Display status set to $81 in range or cleared outside. | `82:80DD`, `82:80B1` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$11 | 1 | Flag byte merged from +$33 before dispatch. | `82:B891`, `82:BC77` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$12 | 1 | Display queue byte offset four. | `82:B91A`, `82:80E1` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$1C | 2 | Signed 8.8 upward speed. Hover flips between $0040 and $FFC0. | `82:B98D`, `82:8263`, `82:8269`, `82:BBE7`, `82:BBED` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$1E | 1 | Unsigned magnitude added on approach and subtracted during wreck. Ignored in hover. | `82:B955`, `82:81FF`, `82:BAB9`, `82:BB02`, `82:81EC` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$20 | 2 | Contact pointer $CC18 changes to $CC22 for the wreck. | `82:B92D`, `82:BAAF` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$27 | 1 | Health byte. Clear the high response marker before subtracting from saved health. | `82:B91E`, `82:BC4D`, `82:BC5D`, `82:BC67` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$2B | 1 | Contact bit two starts the oscillator and later indicates wreck landing. | `82:B97A`, `82:BD4C` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$31 | 2 | Saved second camera bound. | `82:B941`, `82:BC9F` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$33 | 1 | Mask of original flags restored before the window check. | `82:B916`, `82:B88F` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$34 | 1 | Predecrement countdown in eligible body visits. A failed request still consumes its visit. | `82:B999`, `82:B9A5`, `82:B9CB`, `82:BA29`, `82:BA65` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$35 | 2 | Integer pivot captured before the one-pixel lift. Remains fixed throughout all four hover consumers. | `82:B988`, `82:BBDA` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$39 | 2 | Small rotor address for distant retirement. | `82:B908`, `82:B8B5` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$3B | 2 | Saved first camera bound. | `82:B93C`, `82:BC9A` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$3D | 1 | Pre-contact health snapshot. | `82:BC4F`, `82:BC64` |
| Bee Blader direct page, $0E68 + 64*n, n=0..14 | +$3E | 1 | Horizontal recoil debt applied one pixel per odd clock before adding new debt. | `82:B8E3`, `82:BD5B`, `82:BD5F`, `82:BC73` |
| Projectile X = $1428 + 64*n | +$0C | 2 | Parent bound to the missile. Round setup does not make this write. | `82:BC1C` |
| WRAM | $0000 + Y | 2 | Matching regular actor address list. Y increases by two per peer and excludes self. | `84:A1E9`, `84:A1F3`, `84:A1F5` |
| Data bank $86 | $CBF8 | 32 | One-byte primary offsets selected by the five low bits of the draw. | `82:B9AD`, `82:B9B0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:BBD2` | `5D 82 82` | encoded | `82:825D` | `82:BBD1` | First full-width long operand. Integrate just Y without the X movement at $82:820A. |
| `82:BBF0` | `5D 82 82` | encoded | `82:825D` | `82:BBEF` | Second long operand reaches the identical PHP entry with M16 and C set. |
| `80:F937` | `71 FA` | `80` | `80:FA71` | `80:D55A` | Regular selector $22 uses $F8F3 plus $44. |
| `80:FA72` | `8F B8 82` | encoded | `82:B88F` | `80:FA71` | Bee Blader primary dispatcher. |
| `82:B8CC` | `DF B8` | `82` | `82:B8DF` | `82:B89B` | Offset 00 selects initialization. |
| `82:B8CE` | `5D B9` | `82` | `82:B95D` | `82:B89B` | Offset 02 selects waiting. |
| `82:B8D0` | `72 B9` | `82` | `82:B972` | `82:B89B` | Offset 04 selects descent. |
| `82:B8D2` | `A5 B9` | `82` | `82:B9A5` | `82:B89B` | Offset 06 selects hover and choice. |
| `82:B8D4` | `C1 B9` | `82` | `82:B9C1` | `82:B89B` | Offset 08 selects burst. |
| `82:B8D6` | `16 BA` | `82` | `82:BA16` | `82:B89B` | Offset 0A selects missiles. |
| `82:B8D8` | `48 BA` | `82` | `82:BA48` | `82:B89B` | Offset 0C selects deployment. |
| `82:B8DA` | `90 BA` | `82` | `82:BA90` | `82:B89B` | Offset 0E selects wreck. |
| `82:B9B8` | `D1 BB` | `82` | `82:BBD1` | `82:B9B7` | Hover uses a two-byte absolute operand in program bank $82. |
| `82:BA0D` | `D1 BB` | `82` | `82:BBD1` | `82:BA0C` | Burst uses a two-byte absolute operand in program bank $82. |
| `82:BA3F` | `D1 BB` | `82` | `82:BBD1` | `82:BA3E` | Missiles uses a two-byte absolute operand in program bank $82. |
| `82:BA87` | `D1 BB` | `82` | `82:BBD1` | `82:BA86` | Deployment uses a two-byte absolute operand in program bank $82. |
| `82:B9BF` | `4A BC` | `82` | `82:BC4A` | `82:B9BE` | Hover tail. |
| `82:BA14` | `4A BC` | `82` | `82:BC4A` | `82:BA13` | Burst tail. |
| `82:BA46` | `4A BC` | `82` | `82:BC4A` | `82:BA45` | Missile tail. |
| `82:BA8E` | `4A BC` | `82` | `82:BC4A` | `82:BA8D` | Deployment tail. |
| `82:B9DA` | `58 83 82` | encoded | `82:8358` | `82:B9D9` | Round allocation. |
| `82:BA21` | `F6 BB` | `82` | `82:BBF6` | `82:BA20` | First missile. |
| `82:BA2E` | `F6 BB` | `82` | `82:BBF6` | `82:BA2D` | Final missile. |
| `82:BBF7` | `58 83 82` | encoded | `82:8358` | `82:BBF6` | Missile allocation. |
| `82:BA57` | `D0 A1 84` | encoded | `84:A1D0` | `82:BA56` | Entry count. |
| `82:BA6E` | `D0 A1 84` | encoded | `84:A1D0` | `82:BA6D` | Final count. |
| `82:BA63` | `22 BC` | `82` | `82:BC22` | `82:BA62` | First regular deployment. |
| `82:BA7A` | `22 BC` | `82` | `82:BC22` | `82:BA79` | Last regular deployment. |
| `82:BC23` | `21 83 82` | encoded | `82:8321` | `82:BC22` | Regular slot search. |
| `82:B9BB` | `EA 8E 84` | encoded | `84:8EEA` | `82:B9BA` | Advance animation immediately after the displacement. |
| `82:BA10` | `EA 8E 84` | encoded | `84:8EEA` | `82:BA0F` | Advance animation immediately after the displacement. |
| `82:BA42` | `EA 8E 84` | encoded | `84:8EEA` | `82:BA41` | Advance animation immediately after the displacement. |
| `82:BA8A` | `EA 8E 84` | encoded | `84:8EEA` | `82:BA89` | Advance animation immediately after the displacement. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Queue offset four selects the body list. |
| `82:BA98` | `A0 BA` | `82` | `82:BAA0` | `82:BA95` | Offset 00 selects wreck setup. |
| `82:BA9A` | `C3 BA` | `82` | `82:BAC3` | `82:BA95` | Offset 02 selects first fall. |
| `82:BA9C` | `24 BB` | `82` | `82:BB24` | `82:BA95` | Offset 04 selects bounce. |
| `82:BA9E` | `4A BB` | `82` | `82:BB4A` | `82:BA95` | Offset 06 selects final fall. |
| `82:B894` | `6E 80 82` | encoded | `82:806E` | `82:B893` | Activation check. |
| `82:B8E0` | `7D 82 82` | encoded | `82:827D` | `82:B8DF` | Common regular initializer. |
| `82:B8F5` | `D3 82 82` | encoded | `82:82D3` | `82:B8F4` | Rotor allocation. |
| `82:B973` | `FB 81 82` | encoded | `82:81FB` | `82:B972` | Approach. |
| `82:BC4B` | `51 BD` | `82` | `82:BD51` | `82:BC4A` | Horizontal recoil. |
| `82:BC52` | `03 9B 84` | encoded | `84:9B03` | `82:BC51` | Player contact. |
| `82:BC56` | `43 9B 84` | encoded | `84:9B43` | `82:BC55` | Weapon test. |
| `82:BC84` | `8F 80 82` | encoded | `82:808F` | `82:BC83` | Display submission. |
| `82:BC8D` | `6E 80 82` | encoded | `82:806E` | `82:BC8C` | Second window check. |
| `82:BA91` | `51 BD` | `82` | `82:BD51` | `82:BA90` | Wreck recoil. |
| `82:BD3F` | `BC BB` | `82` | `82:BBBC` | `82:BD3E` | Adjacent fall helper. |
| `82:BBBD` | `E8 81 82` | encoded | `82:81E8` | `82:BBBC` | Wreck acceleration. |
| `82:BAC6` | `3B BD` | `82` | `82:BD3B` | `82:BAC5` | Wreck contact uses the fall step instead of hover. |
| `82:BB27` | `3B BD` | `82` | `82:BD3B` | `82:BB26` | Wreck contact uses the fall step instead of hover. |
| `82:BB4D` | `3B BD` | `82` | `82:BD3B` | `82:BB4C` | Wreck contact uses the fall step instead of hover. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:BBD1

Bee Blader hover service. M is eight on entry. X can be eight or sixteen.

```asm
; Source    M   X   Instruction       Interpretation
82:BBD1   8   8   JSL $82825D       ; Subtract signed upward speed from the full position once, keeping its low fractional byte.
82:BBD5   8   8   REP #$20          ; Widen A only. No index instructions occur in this service or its two calls.
82:BBD7  16   8   LDA $08           ; Read trial integer Y from the upper two position bytes.
82:BBD9  16   8   SEC
82:BBDA  16   8   SBC $35           ; Subtract the integer pivot using SEC. The subsequent decision uses unsigned borrow.
82:BBDC  16   8   BCS $82:BBE2      ; If Y is at least the pivot, the difference is already nonnegative as an unsigned word.
82:BBDE  16   8   EOR #$FFFF        ; For a borrowed subtraction take the 16-bit two-complement magnitude.
82:BBE1  16   8   INC A
82:BBE2  16   8   CMP #$000C        ; Compare the integer magnitude to 12. No fractional rounding.
82:BBE5  16   8   BCC $82:BBF3      ; Distances 0 through 11 retain the trial position, speed and clear carry.
82:BBE7  16   8   LDA $1C
82:BBE9  16   8   EOR #$FFFF        ; Negate the speed modulo 65536 when the trial reaches or exceeds either boundary.
82:BBEC  16   8   INC A
82:BBED  16   8   STA $1C           ; Store the reversed velocity, leaving compare carry set.
82:BBEF  16   8   JSL $82825D       ; Apply the reversed step in the same call with M16. For ordinary speeds this restores the incoming position exactly, including the fraction.
82:BBF3  16   8   SEP #$20          ; Return M8 with C clear for an accepted step or set for reversal. No caller here branches on C.
82:BBF5   8   8   RTS               ; The caller uses the updated direct page. A low is the accepted distance or the high Y byte on reversal.
```

### 82:825D

Vertical integration, positive or zero speed path.

```asm
; Source    M   X   Instruction       Interpretation
82:825D   8   8   PHP               ; Save caller status including M, X and C. Both M8 and M16 are valid.
82:825E   8   8   REP #$20
82:8260  16   8   LDA $07           ; Read the fraction and low integer byte together.
82:8262  16   8   SEC
82:8263  16   8   SBC $1C           ; Subtract the complete signed 8.8 velocity as a low word.
82:8265  16   8   STA $07           ; Store both bytes and preserve borrow.
82:8267  16   8   SEP #$20
82:8269   8   8   BIT $1D           ; BIT tests the sign byte of velocity without changing carry.
82:826B   8   8   BMI $82:8275      ; Negative speed requires sign extension $FF.
82:826D   8   8   LDA $09
82:826F   8   8   SBC #$00          ; For nonnegative speed propagate just the borrow into the high Y byte.
82:8271   8   8   STA $09
82:8273   8   8   PLP               ; Restore status. The caller does not receive the integration carry.
```

### 82:8274

Nonnegative speed return.

```asm
; Source    M   X   Instruction       Interpretation
82:8274   8   8   RTL               ; Return with caller widths. The listed widths represent the first call.
```

### 82:8275

Negative speed high byte.

```asm
; Source    M   X   Instruction       Interpretation
82:8275   8   8   LDA $09
82:8277   8   8   SBC #$FF          ; Subtract $FF and the incoming borrow. This adds one when the low word subtraction had no borrow.
82:8279   8   8   STA $09           ; Finish the 24-bit Y displacement.
82:827B   8   8   PLP               ; Restore the saved flags and widths.
```

### 82:827C

Negative speed return.

```asm
; Source    M   X   Instruction       Interpretation
82:827C  16   8   RTL               ; On the second call the restored M is sixteen.
```

### 80:801B

Initial data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Startup installs DBR $86 used by the absolute $CBF8 action table.
```

### 80:D500

Regular actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Set D to the actor record.
80:D506  16   8   SEP #$30          ; Use byte widths at each visit.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Call only occupied slots.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stride $40 from $0E68 through $11E8 inclusive.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Family three dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save old integer X and Y words.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; Read the event selector $22, distinct from the later primary offsets.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Double the selector to index the $F8F3 word table.
```

### 80:FA71

Program bank for local calls.

```asm
; Source    M   X   Instruction       Interpretation
80:FA71   8   8   JSL $82B88F       ; The JSL bank byte is $82. Its short calls use this bank even though ROM bank $02 mirrors it.
80:FA75   8   8   RTS               ; Return from the controller to the sweep.
```

### 82:B88F

Primary state on a permitted update.

```asm
; Source    M   X   Instruction       Interpretation
82:B88F   8   8   LDA $33
82:B891   8   8   TSB $11           ; Merge the saved flag mask.
82:B893   8   8   JSL $82806E
82:B897   8   8   BCS $82:B89E      ; Outside the activation window take the distance branch.
82:B899   8   8   LDX $01           ; Read an even byte offset from +$01.
82:B89B   8   8   JMP ($B8CC,X)     ; The controller remains in bank $82.
```

### 82:B89E

Out-of-window handling.

```asm
; Source    M   X   Instruction       Interpretation
82:B89E   8   8   LDA $01
82:B8A0   8   8   CMP #$0E
82:B8A2   8   8   BEQ $82:B899      ; A wreck still dispatches.
82:B8A4   8   8   REP #$20
82:B8A6  16   8   LDA $0BAD
82:B8A9  16   8   SEC
82:B8AA  16   8   SBC $05
82:B8AC  16   8   BCC $82:B8CB      ; A player left of the body skips the update.
82:B8AE  16   8   CMP #$0200
82:B8B1  16   8   BCC $82:B8CB      ; Below 512 pixels to the right also skips without a hover step.
82:B8B3  16   8   REP #$30
82:B8B5  16  16   LDX $39
82:B8B7  16  16   STZ $0000,X       ; Clear the saved rotor record on distant retirement.
82:B8BA  16  16   STZ $0002,X
82:B8BD  16  16   LDA $3B
82:B8BF  16  16   STA $1E5E         ; Restore the two lock words.
82:B8C2  16  16   LDA $31
82:B8C4  16  16   STA $1E60
82:B8C7  16  16   JML $828387       ; Release the parent.
```

### 82:B8CB

Hold without motion.

```asm
; Source    M   X   Instruction       Interpretation
82:B8CB  16   8   RTL               ; No oscillator or timer advance on this route.
```

### 82:B8DC

Failed rotor reservation.

```asm
; Source    M   X   Instruction       Interpretation
82:B8DC   8  16   STZ $01           ; Restore primary zero for a later retry before anchor setup.
82:B8DE   8  16   RTL
```

### 82:B8DF

Actor admission.

```asm
; Source    M   X   Instruction       Interpretation
82:B8DF   8   8   JSL $82827D       ; Common setup writes primary two.
82:B8E3   8   8   STZ $3E           ; Reset horizontal recoil debt.
82:B8E5   8   8   REP #$20
82:B8E7  16   8   LDA $05
82:B8E9  16   8   CMP $0BAD
82:B8EC  16   8   SEP #$20
82:B8EE   8   8   BCS $82:B8F4      ; Proceed at or right of the player, otherwise retire.
82:B8F0   8   8   JML $828387
```

### 82:B8F4

Small rotor request.

```asm
; Source    M   X   Instruction       Interpretation
82:B8F4   8   8   JSL $8282D3       ; Return byte A and wide indexes with Z reporting availability.
```

### 82:B8F8

Initialize body motion after rotor admission.

```asm
; Source    M   X   Instruction       Interpretation
82:B8F8   8  16   BNE $82:B8DC      ; Failure skips the height and camera writes.
82:B8FA   8  16   INC $0000,X
82:B8FD   8  16   LDA #$1F
82:B8FF   8  16   STA $000A,X       ; Assign the separate small selector $1F.
82:B902   8  16   REP #$20
82:B904  16  16   TDC
82:B905  16  16   STA $000C,X       ; Store the body address in the child.
82:B908  16  16   STX $39           ; Save the child pointer in the body.
82:B90A  16  16   STZ $0005,X
82:B90D  16  16   STZ $0008,X
82:B910  16  16   SEP #$30
82:B912   8   8   LDA $11
82:B914   8   8   AND #$0E
82:B916   8   8   STA $33           ; Preserve the low flag mask.
82:B918   8   8   LDA #$04
82:B91A   8   8   STA $12
82:B91C   8   8   LDA #$20
82:B91E   8   8   STA $27           ; Start at 32 HP.
82:B920   8   8   LDA #$04
82:B922   8   8   STA $26
82:B924   8   8   LDA #$FF
82:B926   8   8   STA $2F
82:B928   8   8   REP #$20
82:B92A  16   8   LDA #$CC18
82:B92D  16   8   STA $20           ; Set the body geometry pointer to $CC18.
82:B92F  16   8   LDA #$FA00
82:B932  16   8   STA $1C           ; Store upward speed $FA00, initially six pixels downward.
82:B934  16   8   LDA #$00F0
82:B937  16   8   STA $08           ; Seed integer Y at 240 regardless of placement height.
82:B939  16   8   LDA $1E5E
82:B93C  16   8   STA $3B           ; Back up the two horizontal camera bounds.
82:B93E  16   8   LDA $1E60
82:B941  16   8   STA $31
82:B943  16   8   LDA $05
82:B945  16   8   SEC
82:B946  16   8   SBC #$00F0
82:B949  16   8   STA $1E5E         ; Fix the horizontal bounds to X minus 240.
82:B94C  16   8   STA $1E60
82:B94F  16   8   SEP #$20
82:B951   8   8   STZ $07           ; Clear the fraction on initial admission.
82:B953   8   8   LDA #$18
82:B955   8   8   STA $1E           ; Use +24 subpixels of upward velocity per descent update.
82:B957   8   8   LDA #$00
82:B959   8   8   JML $848F07
```

### 82:B95D

Waiting threshold.

```asm
; Source    M   X   Instruction       Interpretation
82:B95D   8   8   REP #$20
82:B95F  16   8   LDA $05
82:B961  16   8   SEC
82:B962  16   8   SBC #$0080
82:B965  16   8   SEC
82:B966  16   8   SBC $0BAD
82:B969  16   8   SEP #$20
82:B96B   8   8   BCS $82:B971      ; Stay while player X is at most body X minus 128.
82:B96D   8   8   LDA #$04
82:B96F   8   8   STA $01           ; Switch to descent for the next update.
82:B971   8   8   RTL
```

### 82:B972

Compute the hover anchor exactly once on contact.

```asm
; Source    M   X   Instruction       Interpretation
82:B972   8   8   JSL $8281FB       ; Apply descent acceleration and integrate.
82:B976   8   8   JSL $8491BE       ; Run the terrain probe before reading contact.
82:B97A   8   8   LDA $2B
82:B97C   8   8   AND #$04
82:B97E   8   8   BEQ $82:B99B      ; Without bit two only advance the marker and submit.
82:B980   8   8   REP #$20
82:B982  16   8   LDA $08
82:B984  16   8   SEC
82:B985  16   8   SBC #$000C
82:B988  16   8   STA $35           ; Capture the resolved integer Y minus 12 in +$35.
82:B98A  16   8   LDA #$0040
82:B98D  16   8   STA $1C           ; Replace vertical velocity with $0040 or one quarter pixel upward.
82:B98F  16   8   DEC $08           ; Decrement the integer Y word alone. Start at anchor plus eleven and the retained fraction.
82:B991  16   8   SEP #$20
82:B993   8   8   LDA #$06
82:B995   8   8   STA $01           ; Enter hover.
82:B997   8   8   LDA #$01
82:B999   8   8   STA $34           ; One makes the next predecrement choose immediately.
82:B99B   8   8   SEP #$20
82:B99D   8   8   JSL $848EEA
82:B9A1   8   8   JML $82808F       ; This update does not call $BBD1 yet.
```

### 82:B9A5

Hover and attack choice. First $BBD1 call site.

```asm
; Source    M   X   Instruction       Interpretation
82:B9A5   8   8   DEC $34           ; Predecrement the byte delay. An initial zero wraps to $FF.
82:B9A7   8   8   BNE $82:B9B7      ; A remaining delay skips the draw but still moves vertically.
82:B9A9   8   8   JSL $849086       ; Draw once on expiration.
82:B9AD   8   8   AND #$1F          ; Limit the byte index to 0..31.
82:B9AF   8   8   TAX
82:B9B0   8   8   LDA $CBF8,X       ; $86:CBF8 contains 14 copies of $08, seven of $0A and eleven of $0C.
82:B9B3   8   8   STA $01           ; Store the next primary directly. No new attack executes this visit.
82:B9B5   8   8   STZ $02           ; Clear the one-time entry latch.
82:B9B7   8   8   JSR $BBD1         ; Advance Y even on the choice tick.
82:B9BA   8   8   JSL $848EEA       ; Advance the marker without testing carry.
82:B9BE   8   8   JMP $BC4A         ; Tail jump to shared recoil, contact and submission.
```

### 82:B9C1

Burst countdown and slot request.

```asm
; Source    M   X   Instruction       Interpretation
82:B9C1   8   8   LDA $02
82:B9C3   8   8   BNE $82:B9CB      ; Only a zero latch initializes this attack.
82:B9C5   8   8   LDA #$F1
82:B9C7   8   8   STA $34           ; Load 241.
82:B9C9   8   8   INC $02
82:B9CB   8   8   DEC $34           ; Count down on the first visit as well.
82:B9CD   8   8   LDA $34
82:B9CF   8   8   AND #$03
82:B9D1   8   8   BNE $82:BA0C      ; Move directly to the common step unless the remaining count is divisible by four.
82:B9D3   8   8   LDA #$1D
82:B9D5   8   8   JSL $8088A2       ; Issue the command before checking space.
82:B9D9   8   8   JSL $828358       ; Reserve from the $1428 pool. Return byte A, wide X, Z set on success.
```

### 82:B9DD

Round creation uses coordinates before the hover step.

```asm
; Source    M   X   Instruction       Interpretation
82:B9DD   8  16   BNE $82:B9FE      ; A failed reservation still checks the timer.
82:B9DF   8  16   INC $0000,X
82:B9E2   8  16   LDA #$0D
82:B9E4   8  16   STA $000A,X       ; Projectile selector $0D.
82:B9E7   8  16   STZ $000B,X       ; Subtype zero is the round.
82:B9EA   8  16   REP #$20
82:B9EC  16  16   LDA $05
82:B9EE  16  16   SEC
82:B9EF  16  16   SBC #$0034
82:B9F2  16  16   STA $0005,X       ; Integer X minus 52.
82:B9F5  16  16   LDA $08
82:B9F7  16  16   CLC
82:B9F8  16  16   ADC #$001C
82:B9FB  16  16   STA $0008,X       ; Integer Y plus 28.
```

### 82:B9FE

Burst exit and second $BBD1 call site.

```asm
; Source    M   X   Instruction       Interpretation
82:B9FE  16  16   SEP #$30          ; Restore byte registers on success and failure.
82:BA00   8   8   LDA $34
82:BA02   8   8   BNE $82:BA0C      ; Timer zero is itself an emission opportunity. Values 240 through zero by fours give 61 requests.
82:BA04   8   8   LDA #$10
82:BA06   8   8   STA $34           ; Wait 16 calls before another choice.
82:BA08   8   8   LDA #$06
82:BA0A   8   8   STA $01           ; Restore hover even if the last reservation failed.
82:BA0C   8   8   JSR $BBD1         ; Step once on every burst update including the terminal one.
82:BA0F   8   8   JSL $848EEA       ; Advance the marker with no test of the returned flags.
82:BA13   8   8   JMP $BC4A         ; Rejoin the body tail.
```

### 82:BA16

Missile pair and third $BBD1 call site.

```asm
; Source    M   X   Instruction       Interpretation
82:BA16   8   8   LDA $02
82:BA18   8   8   BNE $82:BA29      ; Skip the first request when the latch is already set.
82:BA1A   8   8   INC $02
82:BA1C   8   8   LDA #$3C
82:BA1E   8   8   STA $34           ; Set the timer to 60 before decrement.
82:BA20   8   8   JSR $BBF6         ; Attempt the first missile immediately.
82:BA23   8   8   LDA #$1E
82:BA25   8   8   JSL $8088A2       ; Issue a command regardless of allocation.
82:BA29   8   8   DEC $34
82:BA2B   8   8   BNE $82:BA3E      ; Visits one through 59 skip the second request.
82:BA2D   8   8   JSR $BBF6         ; Try again on visit 60.
82:BA30   8   8   LDA #$1E
82:BA32   8   8   JSL $8088A2
82:BA36   8   8   LDA #$3C
82:BA38   8   8   STA $34           ; Set another 60 visits of hover delay.
82:BA3A   8   8   LDA #$06
82:BA3C   8   8   STA $01           ; Return to offset six.
82:BA3E   8   8   JSR $BBD1         ; Both missile requests use coordinates captured before this Y update.
82:BA41   8   8   JSL $848EEA       ; Advance the marker.
82:BA45   8   8   JMP $BC4A         ; Rejoin the body tail.
```

### 82:BA48

Regular deployment gate on entry.

```asm
; Source    M   X   Instruction       Interpretation
82:BA48   8   8   LDA $02
82:BA4A   8   8   BNE $82:BA65      ; Subsequent visits skip the first population check.
82:BA4C   8   8   INC $02
82:BA4E   8   8   LDA #$78
82:BA50   8   8   STA $34           ; The countdown starts at 120.
82:BA52   8   8   LDA #$27
82:BA54   8   8   STA $0A           ; Temporarily replace the body selector with $27.
82:BA56   8   8   JSL $84A1D0       ; Build a list of same-ID peers and return its byte length in Y.
82:BA5A   8   8   LDA #$22
82:BA5C   8   8   STA $0A           ; Restore $22 before any child is created.
82:BA5E   8   8   CPY #$03
82:BA60   8   8   BCS $82:BA65      ; Y is even. At least two peers give four or more and block this attempt.
82:BA62   8   8   JSR $BC22         ; Call only below the limit. This helper leaves X and Y wide.
```

### 82:BA65

Deployment recheck and fourth $BBD1 call site.

```asm
; Source    M   X   Instruction       Interpretation
82:BA65   8   8   DEC $34           ; Predecrement on the first visit. A prior constructor can leave X wide here.
82:BA67   8   8   BNE $82:BA86      ; Nonzero count always takes the common hover step.
82:BA69   8   8   LDA #$27
82:BA6B   8   8   STA $0A           ; Temporarily select $27 again at expiration.
82:BA6D   8   8   JSL $84A1D0       ; Count again after 120 visits including entry. This helper ends with SEP #$30.
82:BA71   8   8   LDA #$22
82:BA73   8   8   STA $0A           ; Restore the owner ID.
82:BA75   8   8   CPY #$03
82:BA77   8   8   BCS $82:BA7C      ; At two or more peers skip construction.
82:BA79   8   8   JSR $BC22         ; Attempt the second deployment if admitted.
82:BA7C   8   8   LDA #$06
82:BA7E   8   8   STA $01           ; Return to hover even if full.
82:BA80   8   8   STZ $02           ; Reset the latch.
82:BA82   8   8   LDA #$3C
82:BA84   8   8   STA $34           ; Load the 60-visit delay.
82:BA86   8   8   JSR $BBD1         ; M is eight. X remains wide on a path through $BC22, otherwise eight. The service uses neither index.
82:BA89   8   8   JSL $848EEA       ; Advance the marker. No carry branch.
82:BA8D   8   8   JMP $BC4A         ; Continue to recoil and contact.
```

### 82:BBF6

Missile slot request.

```asm
; Source    M   X   Instruction       Interpretation
82:BBF6   8   8   JSL $828358       ; Same projectile allocator as the round.
```

### 82:BBFA

Successful missile construction.

```asm
; Source    M   X   Instruction       Interpretation
82:BBFA   8  16   BNE $82:BC1F      ; On exhaustion skip every field write.
82:BBFC   8  16   INC $0000,X
82:BBFF   8  16   LDA #$0D
82:BC01   8  16   STA $000A,X       ; Projectile $0D.
82:BC04   8  16   STA $000B,X       ; Subtype $0D distinguishes the missile.
82:BC07   8  16   REP #$20
82:BC09  16  16   LDA $05
82:BC0B  16  16   SEC
82:BC0C  16  16   SBC #$0018
82:BC0F  16  16   STA $0005,X       ; Integer X minus 24.
82:BC12  16  16   LDA $08
82:BC14  16  16   CLC
82:BC15  16  16   ADC #$000B
82:BC18  16  16   STA $0008,X       ; Integer Y plus 11.
82:BC1B  16  16   TDC
82:BC1C  16  16   STA $000C,X       ; Record the body address at missile +$0C.
```

### 82:BC1F

Missile return.

```asm
; Source    M   X   Instruction       Interpretation
82:BC1F  16  16   SEP #$30          ; Restore byte A and indexes on both exits.
82:BC21   8   8   RTS
```

### 82:BC22

Regular deployment allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:BC22   8   8   JSL $828321       ; Use the same regular pool as the body, not the projectile pool.
```

### 82:BC26

Deploy regular child.

```asm
; Source    M   X   Instruction       Interpretation
82:BC26   8  16   BNE $82:BC47      ; No free slot means no stores.
82:BC28   8  16   INC $0000,X
82:BC2B   8  16   LDA #$27
82:BC2D   8  16   STA $000A,X       ; Assign selector $27.
82:BC30   8  16   STZ $000B,X       ; Clear subtype.
82:BC33   8  16   REP #$20
82:BC35  16  16   LDA $05
82:BC37  16  16   CLC
82:BC38  16  16   ADC #$001D
82:BC3B  16  16   STA $0005,X       ; Integer X plus 29.
82:BC3E  16  16   LDA $08
82:BC40  16  16   CLC
82:BC41  16  16   ADC #$001B
82:BC44  16  16   STA $0008,X       ; Integer Y plus 27 before hover.
```

### 82:BC47

Deployment width difference.

```asm
; Source    M   X   Instruction       Interpretation
82:BC47  16  16   SEP #$20          ; Only SEP #$20, so X and Y are still 16-bit on either return path.
82:BC49   8  16   RTS
```

### 84:A1D0

Population test returns a byte length.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30
84:A1D2  16  16   LDY #$0000        ; Y starts at zero.
84:A1D5  16  16   LDX #$0E68
84:A1D8  16  16   LDA $0000,X
84:A1DB  16  16   BEQ $84:A1F7      ; Skip only zero activity and primary words.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare the slot selector byte to the temporarily substituted owner selector.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7      ; Skip mismatches with A already wide.
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Write the matching base to scratch before testing for self.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C         ; Save the owner address in absolute scratch $002C.
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; Do not count the current owner. Its scratch slot can be overwritten by the next peer.
84:A1F5  16  16   INY               ; Two increments per counted peer.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8      ; Iterate fifteen slots.
84:A202  16  16   SEP #$30          ; Return Y in bytes, narrowed along with X.
84:A204   8   8   RTL
```

### 82:82D3

Small pool allocator for the rotor.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero word returns through the shared success path.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Stride $20 over $1928 through $1CE8.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Nonzero A reports failure.
82:82EC   8  16   RTL
```

### 82:8321

Regular allocation for $27.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; Require a zero word.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; The end $1228 is exclusive.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Return Z clear on exhaustion.
82:833A   8  16   RTL
```

### 82:833B

Common allocator success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force Z set, narrow A and preserve the free address in wide X.
82:833D   8  16   RTL
```

### 82:8358

Projectile allocation for $0D.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; Reserve only an empty activity and primary word.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Eight slots from $1428 at stride $40.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Return Z clear and X=$1628 if full.
82:8371   8  16   RTL
```

### 82:BC4A

All four routes use this tail after the hover service.

```asm
; Source    M   X   Instruction       Interpretation
82:BC4A   8   8   JSR $BD51         ; Consume old recoil before checking new damage.
82:BC4D   8   8   LDA $27
82:BC4F   8   8   STA $3D           ; Save pre-contact health.
82:BC51   8   8   JSL $849B03       ; Run player contact.
82:BC55   8   8   JSL $849B43       ; Scan weapons at the new vertical position and recoil-adjusted X.
82:BC59   8   8   BEQ $82:BC83      ; Zero result goes directly to submission.
82:BC5B   8   8   LDA #$80
82:BC5D   8   8   TRB $27           ; Clear the receiver high bit.
82:BC5F   8   8   LDA #$01
82:BC61   8   8   STA $1F30         ; Set a global response request.
82:BC64   8   8   LDA $3D
82:BC66   8   8   SEC
82:BC67   8   8   SBC $27           ; Compute old health minus the masked current value.
82:BC69   8   8   STA $0000
82:BC6C   8   8   ASL A
82:BC6D   8   8   ADC $0000         ; Add the delta to its double. ASL supplies carry, clear for ordinary losses 0..32.
82:BC70   8   8   CLC
82:BC71   8   8   ADC $3E
82:BC73   8   8   STA $3E           ; Accumulate three times the normal loss as byte recoil debt.
82:BC75   8   8   LDA #$0E
82:BC77   8   8   TRB $11           ; Clear the saved flag mask bits for this result.
82:BC79   8   8   LDA $27
82:BC7B   8   8   BNE $82:BC83      ; Nonzero health leaves the next action intact.
82:BC7D   8   8   LDA #$0E
82:BC7F   8   8   STA $01           ; Zero health overrides any just-selected attack with wreck offset $0E.
82:BC81   8   8   STZ $02           ; Reset the wreck substate.
82:BC83   8   8   JSL $82808F       ; Run the wider display window.
82:BC87   8   8   LDA $1F7A
82:BC8A   8   8   BEQ $82:BCA8      ; Global zero skips the extra retirement test.
82:BC8C   8   8   JSL $82806E
82:BC90   8   8   BCC $82:BCA8      ; Stay while within the tighter window.
82:BC92   8   8   LDA $01
82:BC94   8   8   CMP #$0E
82:BC96   8   8   BEQ $82:BCA8      ; The wreck is exempt.
82:BC98   8   8   REP #$20
82:BC9A  16   8   LDA $3B
82:BC9C  16   8   STA $1E5E         ; Restore horizontal bounds.
82:BC9F  16   8   LDA $31
82:BCA1  16   8   STA $1E60
82:BCA4  16   8   JML $828387       ; Tail call release.
```

### 82:BCA8

Shared body return.

```asm
; Source    M   X   Instruction       Interpretation
82:BCA8   8   8   RTL               ; Return to the program-bank bridge.
```

### 82:BD51

Separate horizontal recoil.

```asm
; Source    M   X   Instruction       Interpretation
82:BD51   8   8   LDA $0B9C
82:BD54   8   8   LSR A
82:BD55   8   8   BCC $82:BD63      ; Even clock values skip the correction.
82:BD57   8   8   LDA $3E
82:BD59   8   8   BEQ $82:BD63      ; No debt means no X displacement.
82:BD5B   8   8   DEC $3E           ; Consume one byte unit.
82:BD5D   8   8   REP #$20
82:BD5F  16   8   DEC $05           ; Move the integer X word left one pixel, leaving its fraction intact.
82:BD61  16   8   SEP #$20
82:BD63   8   8   RTS
```

### 82:806E

Activation window used before state dispatch and after submission.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Reject unsigned horizontal difference plus 64 at 384 or above.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Carry remains set for vertical difference plus 64 at 352 or above.
82:808C  16   8   SEP #$20
82:808E   8   8   RTL
```

### 82:808F

Wider display window.

```asm
; Source    M   X   Instruction       Interpretation
82:808F   8   8   REP #$20
82:8091  16   8   SEC
82:8092  16   8   LDA $05
82:8094  16   8   SBC $1E4D
82:8097  16   8   CLC
82:8098  16   8   ADC #$0060
82:809B  16   8   CMP #$01C0
82:809E  16   8   BCS $82:80AF      ; Reject unsigned horizontal difference plus 96 at 448 or above.
82:80A0  16   8   SEC
82:80A1  16   8   LDA $08
82:80A3  16   8   SBC $1E50
82:80A6  16   8   CLC
82:80A7  16   8   ADC #$0050
82:80AA  16   8   CMP #$0180
82:80AD  16   8   BCC $82:80D9      ; Accept vertical difference plus 80 below 384.
82:80AF  16   8   SEP #$20
82:80B1   8   8   STZ $0E           ; Outside the display window clear the flag.
82:80B3   8   8   RTL
```

### 82:80D9

Display queue dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9   8   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 before testing queue capacity.
82:80DF   8   8   SEP #$30          ; Normalize both register widths.
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; The body setup uses offset four.
```

### 82:8135

Body queue.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA
82:8138   8   8   CMP #$20
82:813A   8   8   BCS $82:8149      ; At 32 records skip the write.
82:813C   8   8   ASL A
82:813D   8   8   TAX
82:813E   8   8   REP #$20
82:8140  16   8   TDC
82:8141  16   8   STA $09E0,X       ; Store D at twice the previous queue count.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA         ; Increment the count.
82:8149   8   8   RTL
```

### 82:8387

Body release.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C
82:838D   8  16   BEQ $82:8398      ; No event pointer bypasses the external clear.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB
82:8394   8  16   STZ $0000,X       ; Zero the event byte via bank $7E.
82:8397   8  16   PLB
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear body activity and primary together.
82:839C  16  16   STZ $02
82:839E  16  16   STZ $0E           ; Clear view and marker fields.
82:83A0  16  16   SEP #$20
82:83A2   8  16   RTL
```

### 84:8EEA

Marker tick preserves the caller flags.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP               ; Save status before normalizing widths.
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13
84:8EF0   8   8   BNE $84:8F4F      ; A nonzero decremented duration skips loading the next marker.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; Ordinary advance when the previous marker is nonnegative.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)
84:8F05  16   8   BRA $84:8F38
```

### 84:8F38

Marker changes and status return.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16   8   STA $14
84:8F3A  16   8   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Write duration.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Store marker flags.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; Restore DBR.
84:8F50   8   8   PLP               ; Restore saved status, including any incoming wide indexes.
```

### 84:8F51

Marker return.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Return to the local JMP. The recoil helper handles the clock independently of the oscillator carry.
```

### 82:827D

Common regular setup.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Write primary two.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Initialize receiver row three.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Initialize flags.
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear both velocity words and the acceleration pair.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 82:81FB

Approach helper before anchor setup.

```asm
; Source    M   X   Instruction       Interpretation
82:81FB   8   8   PHP               ; Save status for the shared exit.
82:81FC   8   8   REP #$20
82:81FE  16   8   CLC
82:81FF  16   8   LDA $1E
82:8201  16   8   AND #$00FF
82:8204  16   8   ADC $1C           ; Add unsigned +$1E to signed +$1C.
82:8206  16   8   STA $1C
82:8208  16   8   BRA $82:820B      ; Join full integration after PHP.
```

### 82:820A

Shared displacement used during approach and wreck.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP               ; Direct entry saves status. The acceleration wrappers enter at $820B.
82:820B   8   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Add horizontal speed to the fractional word.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Propagate sign and carry to high X.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C
82:8227  16   8   STA $07           ; Subtract upward velocity from the low Y word.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000         ; Use scratch $0000 for negative sign extension.
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Finish high Y with borrow.
82:823C   8   8   PLP               ; Restore the wrapper status.
```

### 82:823D

Full integration return.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Hover instead uses the independent vertical entry $825D without the X step or scratch write.
```

### 82:BA90

Wreck dispatch no longer calls the hover helper.

```asm
; Source    M   X   Instruction       Interpretation
82:BA90   8   8   JSR $BD51         ; Horizontal debt still applies.
82:BA93   8   8   LDX $02
82:BA95   8   8   JMP ($BA98,X)     ; Use +$02 as an even wreck substate, no longer an entry latch.
```

### 82:BAA0

Wreck setup replaces the hover velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:BAA0   8   8   LDA #$02
82:BAA2   8   8   STA $02           ; Select first fall.
82:BAA4   8   8   LDA #$21
82:BAA6   8   8   JSL $8088A2
82:BAAA   8   8   REP #$20
82:BAAC  16   8   LDA #$CC22
82:BAAF  16   8   STA $20           ; Replace the contact pointer.
82:BAB1  16   8   STZ $1A
82:BAB3  16   8   STZ $1C           ; Zero vertical velocity.
82:BAB5  16   8   SEP #$20
82:BAB7   8   8   LDA #$20
82:BAB9   8   8   STA $1E           ; Set downward acceleration magnitude 32 for the next movement.
82:BABB   8   8   JSL $84AB77
82:BABF   8   8   JML $82808F
```

### 82:BD3B

Wreck step selects the adjacent helper, not the oscillator.

```asm
; Source    M   X   Instruction       Interpretation
82:BD3B   8   8   JSR $BCA9
82:BD3E   8   8   JSR $BBBC         ; The target is $BBBC, immediately preceding $BBD1.
82:BD41   8   8   JSL $8491BE       ; Probe after movement.
82:BD45   8   8   JSL $84AB77
82:BD49   8   8   JSR $BCCD
82:BD4C   8   8   LDA $2B
82:BD4E   8   8   AND #$04          ; Return contact bit two to the wreck phase.
82:BD50   8   8   RTS
```

### 82:BBBC

Adjacent wreck fall service.

```asm
; Source    M   X   Instruction       Interpretation
82:BBBC   8   8   JSL $8281E8       ; Subtract the acceleration magnitude and displace first.
82:BBC0   8   8   REP #$20
82:BBC2  16   8   LDA $1C
82:BBC4  16   8   CMP #$FB00
82:BBC7  16   8   BPL $82:BBCE      ; For expected negative fall speeds, keep values no more negative than $FB00.
82:BBC9  16   8   LDA #$FB00
82:BBCC  16   8   STA $1C           ; Clamp stored velocity to minus five pixels only after displacement.
82:BBCE  16   8   SEP #$20
82:BBD0   8   8   RTS               ; RTS prevents fallthrough to the hover code.
```

### 82:81E8

Wreck acceleration has the opposite sign from approach.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF
82:81F1  16   8   SBC $1C
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Store old speed minus unsigned +$1E.
82:81F9  16   8   BRA $82:820B      ; Join full integration, bypassing a second status push.
```

### 82:BAC3

First wreck fall check.

```asm
; Source    M   X   Instruction       Interpretation
82:BAC3   8   8   LDA #$03
82:BAC5   8   8   JSR $BD3B         ; Run the adjacent fall helper through $BD3B.
82:BAC8   8   8   BEQ $82:BB20      ; No contact only submits the body.
82:BACA   8   8   LDA #$22
82:BACC   8   8   JSL $8088CD
82:BAD0   8   8   LDA #$20
82:BAD2   8   8   LDX #$03
82:BAD4   8   8   LDY #$01
82:BAD6   8   8   JSL $84A33C
82:BADA   8   8   LDA $1F7A
82:BADD   8   8   BEQ $82:BAF3      ; Zero selects the next stage of the fall.
82:BADF   8   8   JSL $84A4AB
82:BAE3   8   8   REP #$20
82:BAE5  16   8   LDA $3B
82:BAE7  16   8   STA $1E5E         ; The other path restores the saved bounds and releases.
82:BAEA  16   8   LDA $31
82:BAEC  16   8   STA $1E60
82:BAEF  16   8   JML $828398
```

### 82:BAF3

Start rebound.

```asm
; Source    M   X   Instruction       Interpretation
82:BAF3   8   8   LDA #$04
82:BAF5   8   8   STA $02           ; Select offset four.
82:BAF7   8   8   REP #$20
82:BAF9  16   8   LDA #$0100
82:BAFC  16   8   STA $1C           ; Seed upward speed one.
82:BAFE  16   8   SEP #$20
82:BB00   8   8   LDA #$30
82:BB02   8   8   STA $1E           ; Use acceleration magnitude 48 from now on.
82:BB04   8   8   LDA #$0A
82:BB06   8   8   JSL $848F07
82:BB0A   8   8   JSL $8282B9       ; Attempt a separate effect reservation.
```

### 82:BB0E

Conditional effect setup.

```asm
; Source    M   X   Instruction       Interpretation
82:BB0E   8  16   BNE $82:BB20      ; On exhaustion skip construction.
82:BB10   8  16   INC $0000,X
82:BB13   8  16   LDA #$08
82:BB15   8  16   STA $000A,X
82:BB18   8  16   LDA $0B
82:BB1A   8  16   ASL A
82:BB1B   8  16   STA $000B,X
82:BB1E   8  16   STX $37           ; Save its address.
```

### 82:BB20

Submit wreck.

```asm
; Source    M   X   Instruction       Interpretation
82:BB20   8   8   JML $82808F       ; Exit without hover.
```

### 82:BB24

Bounce check.

```asm
; Source    M   X   Instruction       Interpretation
82:BB24   8   8   LDA #$07
82:BB26   8   8   JSR $BD3B         ; The next contact follows the same fall integration.
82:BB29   8   8   BEQ $82:BB46      ; No contact skips reset.
82:BB2B   8   8   REP #$20
82:BB2D  16   8   LDA #$0220
82:BB30  16   8   STA $1C           ; Set upward velocity $0220.
82:BB32  16   8   SEP #$20
82:BB34   8   8   LDA #$06
82:BB36   8   8   STA $02           ; Enter final fall.
82:BB38   8   8   LDA #$01
82:BB3A   8   8   JSL $848F07
82:BB3E   8   8   STZ $0000
82:BB41   8   8   LDY #$05
82:BB43   8   8   JSR $BD0A
82:BB46   8   8   JML $82808F
```

### 82:BB4A

Final fall contact.

```asm
; Source    M   X   Instruction       Interpretation
82:BB4A   8   8   LDA #$07
82:BB4C   8   8   JSR $BD3B         ; Check the final contact after displacement.
82:BB4F   8   8   BEQ $82:BBB4      ; While airborne continue display handling.
82:BB51   8   8   REP #$20
82:BB53  16   8   LDA $05
82:BB55  16   8   SEC
82:BB56  16   8   SBC #$0044
82:BB59  16   8   STA $002C
82:BB5C  16   8   LDA $08
82:BB5E  16   8   SEC
82:BB5F  16   8   SBC #$0020
82:BB62  16   8   STA $002E
82:BB65  16   8   SEP #$20
82:BB67   8   8   LDA #$02
82:BB69   8   8   STA $0001
82:BB6C   8   8   STZ $0000
82:BB6F   8   8   JSL $83FE75
82:BB73   8   8   JSL $8282D3       ; Attempt a small record after settlement.
```

### 82:BB77

Successful small effect path.

```asm
; Source    M   X   Instruction       Interpretation
82:BB77   8  16   BNE $82:BBA4      ; Failure goes to lock restoration.
82:BB79   8  16   INC $0000,X
82:BB7C   8  16   LDA #$22
82:BB7E   8  16   STA $000A,X       ; This $22 belongs to the small pool.
82:BB81   8  16   LDA #$04
82:BB83   8  16   STA $000B,X
82:BB86   8  16   STZ $0011,X
82:BB89   8  16   REP #$20
82:BB8B  16  16   LDA $05
82:BB8D  16  16   STA $0005,X
82:BB90  16  16   LDA $08
82:BB92  16  16   CLC
82:BB93  16  16   ADC #$0010
82:BB96  16  16   STA $0008,X       ; Write settled Y plus 16.
82:BB99  16  16   SEP #$20
82:BB9B   8  16   LDY #$0006
82:BB9E   8  16   STY $0000
82:BBA1   8  16   JSR $BD0A
```

### 82:BBA4

Wreck retirement.

```asm
; Source    M   X   Instruction       Interpretation
82:BBA4   8  16   REP #$20
82:BBA6  16  16   LDA $3B
82:BBA8  16  16   STA $1E5E         ; Restore both saved camera words.
82:BBAB  16  16   LDA $31
82:BBAD  16  16   STA $1E60
82:BBB0  16  16   JML $828398       ; Skip external event clear and release the slot.
```

### 82:BBB4

Final fall while airborne.

```asm
; Source    M   X   Instruction       Interpretation
82:BBB4   8   8   JSL $82808F       ; Submit the moving wreck.
82:BBB8   8   8   JML $84AB77
```

## Sources

- `docs/parity/native-dispatch/x1.md`
- `docs/parity/x1-intro/README.md`
- `docs/parity/native-code/x1/x1-event-1b.md`
- `tools/parity/native_placements.py`
- `XSharp.Bosses.X1/BeeBladerMotion.cs`
- `XSharp.Bosses.X1/BeeBlader.cs`
- `XSharp.Tests/IntroBeeBladerTests.cs`

## Open questions

- The native population Y is twice the peer count. CPY #3 blocks at two matching peers, while BeeBladerMotion.Attack admits two and IntroBeeBladerTests expects deployment with two. The managed live content filter also differs from the ROM slot-word test.
- The period assumes uninterrupted hover calls without coordinate wrap. Absolute differences compare unsigned words. Of all 65536 speed words only $8000 is nonzero and self-negating, causing two steps to add 256 pixels instead of restoring Y. Normal setup never uses it.
- Static ROM and formula checks only. No emulator or managed replay. Register widths listed at shared joins represent one incoming path, with alternate widths noted where relevant.
