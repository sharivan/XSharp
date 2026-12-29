# X3 — Head Gunner horizontal speed, steering and rising trail

$04:F66F (headerless file offset $02766F). The horizontal path of projectile $0B complements x3-actor-head-gunner and x3-actor-head-gunner-customer. The first owns the factory and the second covers common setup, mortar, collision and retirement. The projectile pass precedes the actor pass. A round created at t60 initializes at t61 and first moves at t62. Reinforcement changes speed from 624 to 880 subpixels per visit and permits a first vertical correction after move ten. Both paths request an effect every five unobstructed moves.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile at D, $1318..$14D8 in steps of $40 | +$01 | 1 | Even dispatch offset. 0, 2 and 4 initialize, move and retire. 6, 8 and 10 are separate control cases. | `04:F62D`, `04:F6CC` |
| Projectile at D, $1318..$14D8 in steps of $40 | +$05 / +$08 | 2 | Integer X and Y, each preceded by an independent fractional byte. | `04:F7A5`, `04:F7AE` |
| Projectile at D, $1318..$14D8 in steps of $40 | +$11 | 1 | Bit six selects rightward velocity and the opposite trail offset. | `04:F67D`, `04:F79B` |
| Projectile at D, $1318..$14D8 in steps of $40 | +$1A | 2 | Signed horizontal speed in 1/256 pixels. Later steering reads only its sign. | `04:F693`, `04:F70A` |
| Projectile at D, $1318..$14D8 in steps of $40 | +$1C | 2 | Positive-up speed. The creator clears this for a horizontal shot. | `04:F71E`, `04:F72A` |
| Projectile at D, $1318..$14D8 in steps of $40 | +$1E | 1 | Horizontal shot vertical acceleration, cleared on setup. | `04:F66F` |
| Projectile at D, $1318..$14D8 in steps of $40 | +$20 | 2 | Descriptor word in DBR $06. | `04:F698` |
| Projectile at D, $1318..$14D8 in steps of $40 | +$30 / +$33 | 1 | Offset-six timer and tag. A negative tag bypasses countdown. | `04:F6BD`, `04:F6C1` |
| Projectile at D, $1318..$14D8 in steps of $40 | +$34 | 1 | Aim delay. Ten eligible movements before first attempt, then one per attempt. | `04:F6F3`, `04:F6F7` |
| Projectile at D, $1318..$14D8 in steps of $40 | +$35 | 2 | Extra speed magnitude 0 or $0100. | `04:F671`, `04:F67B`, `04:F689`, `04:F691` |
| Projectile at D, $1318..$14D8 in steps of $40 | +$37 | 1 | Count of accepted corrections. Its word increment also spans +$38. | `04:F714`, `04:F725` |
| Projectile at D, $1318..$14D8 in steps of $40 | +$38 | 1 | Reinforcement copied by $07:C66A..C66C. A nonzero value enables steering. | `04:F675`, `04:F6EF` |
| Projectile at D, $1318..$14D8 in steps of $40 | +$39 | 1 | Trail countdown independent of aim delay and effect availability. | `04:F72E`, `04:F737` |
| Effect at X, $1818..$1CF8 in steps of $20 | +$00 | 4 | Status, mode, local state and step are $01, $01, $10 and zero. | `04:F771`, `04:F77B`, `04:F780`, `04:F783` |
| Effect at X, $1818..$1CF8 in steps of $20 | +$05 / +$08 | 2 | Integer positions. Both effect-slot fractions survive reuse. | `04:F7AB`, `04:F7B0` |
| Effect at X, $1818..$1CF8 in steps of $20 | +$0A | 1 | Effect family $10. | `04:F776` |
| Effect at X, $1818..$1CF8 in steps of $20 | +$1A / +$1C | 2 | X and Y speed words zero and $0050. | `04:F7B6`, `04:F7B9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:F637` | `BD F6` | `04` | `04:F6BD` | `04:F62D` | Mode six, timer or shared service. |
| `04:F639` | `CA F6` | `04` | `04:F6CA` | `04:F62D` | Mode eight, restore ordinary motion. |
| `04:F63B` | `D0 F6` | `04` | `04:F6D0` | `04:F62D` | Mode ten, drill service. |
| `04:F696` | `31 D2` | `06` | `06:D231` | `04:F695` | Data-bank collision descriptor for a horizontal round. |
| `04:F6C6` | `3F DB 02` | encoded | `02:DB3F` | `04:F6C5` | Shared indexed service using projectile +$33. |
| `04:F6D1` | `F6 DD 02` | encoded | `02:DDF6` | `04:F6D0` | Shared drill update. |
| `04:F6FA` | `08 D3 04` | encoded | `04:D308` | `04:F6F9` | Resolve a player bearing with the sparse octant table at $06:B42C. |
| `04:F733` | `68 F7` | `04` | `04:F768` | `04:F732` | Allocate one rising trail effect. |
| `04:F76C` | `59 D8 02` | encoded | `02:D859` | `04:F76B` | Search the separate 32-byte auxiliary slots. |
| `04:F7C4` | `67 B9 04` | encoded | `04:B967` | `04:F7C3` | Set up group $17 selector zero with D at the effect. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D245` | `035245` | `04:F7A8` | 2 | 2 | 2 | 4 | Signed X offsets +10 and -11 for leftward and rightward shots. |
| `06:E192` | `036192` | `04:F70C`, `04:F727` | 15 | 4 | 2 + 2 | 60 | Operand `06:E18E`, first byte index 4. Angles $01..0F, positive horizontal component. These records are reached across the two heading sweeps with matching X sign and no prior correction. The conditional $04:F71B reads the same Y words. |
| `06:E1D2` | `0361D2` | `04:F70C`, `04:F727` | 15 | 4 | 2 + 2 | 60 | Operand `06:E18E`, first byte index 68. Angles $11..1F, negative horizontal component. These records are reached across the two heading sweeps with matching X sign and no prior correction. The conditional $04:F71B reads the same Y words. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:F62D

Reference for the remaining three dispatch words

```asm
; Source    M   X   Instruction       Interpretation
04:F62D   8   8   JSR ($F631,X)     ; Reused from the common entry. X=+$01, M=X=8, DBR=$06, decimal clear. The indexed JSR reads PB=$04 and pushes $F62F. RTS resumes at the outer RTL. Offsets 0/2/4 already have entries in the mortar review.
```

### 04:F66F

Fall through after the +$0B=0 test

```asm
; Source    M   X   Instruction       Interpretation
04:F66F   8   8   STZ $1E           ; Zero vertical acceleration. The creator already cleared both vertical speed bytes at $07:C697 and the common setup cleared X acceleration.
04:F671   8   8   STZ $35           ; Initialize the 16-bit bonus through two byte stores.
04:F673   8   8   STZ $36
04:F675   8   8   LDA $38           ; Every nonzero copied reinforcement byte adds $0100, independent of the exact value.
04:F677   8   8   BEQ $04:F67D
04:F679   8   8   LDA #$01
04:F67B   8   8   STA $36
04:F67D   8   8   LDA $11
04:F67F   8   8   BIT #$40          ; Bit 6 of the shot flags selects right when set. REP widens A without changing Z.
04:F681   8   8   REP #$20
04:F683  16   8   BEQ $04:F68D
04:F685  16   8   LDA #$0270
04:F688  16   8   CLC
04:F689  16   8   ADC $35           ; Positive $0270 or $0370. CLC discards incoming carry.
04:F68B  16   8   BRA $04:F693      ; Join the left path at the velocity store.
```

### 04:F68D

Negative speed and common horizontal return

```asm
; Source    M   X   Instruction       Interpretation
04:F68D  16   8   LDA #$FD90        ; Start with -624 in a 16-bit word.
04:F690  16   8   SEC
04:F691  16   8   SBC $35           ; SEC supplies no borrow. Subtract zero or 256.
04:F693  16   8   STA $1A           ; Store signed X speed without changing the coordinate fractions.
04:F695  16   8   LDA #$D231
04:F698  16   8   STA $20           ; Use data-bank descriptor $06:D231. The alternative mortar uses $D23B.
04:F69A  16   8   SEP #$20
04:F69C   8   8   LDA #$07
04:F69E   8   8   BRA $04:F6B8      ; With byte A=7, branch to $04:F6B8 to set the animation, then return before movement.
```

### 04:F6BD

Supplied dispatch offset six

```asm
; Source    M   X   Instruction       Interpretation
04:F6BD   8   8   LDA $33
04:F6BF   8   8   BMI $04:F6C5      ; Skip the pre-decrement when +$33 is negative.
04:F6C1   8   8   DEC $30           ; Otherwise wrap +$30 as a byte. An initial zero gives 255.
04:F6C3   8   8   BNE $04:F6D5      ; While nonzero continue normal movement with +$01 still six.
04:F6C5   8   8   JSL $02DB3F       ; On sign or expiry the indexed service uses (+$33 & 7)-1. Use valid selector one in the controls. It replaces the flight update.
04:F6C9   8   8   RTS
```

### 04:F6CA

Supplied dispatch offset eight

```asm
; Source    M   X   Instruction       Interpretation
04:F6CA   8   8   LDA #$02
04:F6CC   8   8   STA $01           ; Write mode two before entering normal movement on this same pass.
04:F6CE   8   8   BRA $04:F6D5      ; Continue to the common integration and submission checks.
```

### 04:F6D0

Supplied dispatch offset ten

```asm
; Source    M   X   Instruction       Interpretation
04:F6D0   8   8   JSL $02DDF6       ; Delegate the update to the drill service. The normal steering, trail and lifetime tail is skipped.
04:F6D4   8   8   RTS
```

### 04:F6EF

Steering after integration, submission and successful terrain checks

```asm
; Source    M   X   Instruction       Interpretation
04:F6EF   8   8   LDA $38           ; Reached with +$0B=0, +$0E nonzero and (+$2B & 7)=0. A mortar branches directly to $04:F739.
04:F6F1   8   8   BEQ $04:F72C      ; Without reinforcement skip correction, retaining the initial +$34 value ten.
04:F6F3   8   8   DEC $34           ; Reinforced shots consume one count per eligible movement.
04:F6F5   8   8   BNE $04:F72C
04:F6F7   8   8   INC $34           ; On expiry immediately restore one. A rejected correction also retries on the next eligible move.
04:F6F9   8   8   JSL $04D308       ; Compute a 32-way bearing from current integer +$05/+$08 to $09DD/$09E0. D is restored, A low returns the angle, X and Y are scratch.
04:F6FD   8   8   CMP #$00
04:F6FF   8   8   BEQ $04:F72C      ; Skip angle zero. The vertical axis has no forward component.
04:F701   8   8   CMP #$10
04:F703   8   8   BEQ $04:F72C      ; Likewise skip angle $10.
04:F705   8   8   ASL A
04:F706   8   8   ASL A
04:F707   8   8   TAX               ; Byte index is four times the remaining angle, at most $7C.
04:F708   8   8   REP #$20
04:F70A  16   8   LDA $1A
04:F70C  16   8   EOR $E18E,X       ; XOR the current X speed with the proposed horizontal component. This code never copies that component.
04:F70F  16   8   BIT #$8000
04:F712  16   8   BNE $04:F72C      ; Reject opposite signs with Z clear after BIT #$8000.
04:F714  16   8   LDA $37
04:F716  16   8   BIT #$00FF        ; Although A is wide, test only +$37. The adjacent nonzero reinforcement flag must not count as a prior correction.
04:F719  16   8   BEQ $04:F725      ; A first correction ignores previous vertical sign.
04:F71B  16   8   LDA $E190,X       ; Read the proposed positive-up Y speed.
04:F71E  16   8   EOR $1C
04:F720  16   8   BIT #$8000
04:F723  16   8   BNE $04:F72C      ; After an accepted correction reject a vertical sign change. Zero has clear sign and can follow upward motion.
04:F725  16   8   INC $37           ; Increment the word spanning +$37 and +$38. Even a zero proposal counts. The low byte cannot wrap in an ordinary 48-move lifetime starting at zero.
04:F727  16   8   LDA $E190,X
04:F72A  16   8   STA $1C           ; Replace +$1C for the next move. Preserve +$1A and the current position.
```

### 04:F72C

Trail countdown and resume point

```asm
; Source    M   X   Instruction       Interpretation
04:F72C  16   8   SEP #$20          ; Normalize A to eight bits. Earlier skips can arrive with byte A, later tests with word A.
04:F72E   8   8   DEC $39           ; After motion, pre-decrement +$39. The common initialization loaded five.
04:F730   8   8   BNE $04:F739      ; Branch to the weapon scan while nonzero.
04:F732   8   8   JSR $F768         ; Attempt a single allocation before the weapon and body checks.
04:F735   8   8   LDA #$05
04:F737   8   8   STA $39           ; Reload five on either outcome. The shared $04:F739 tail can retire the shot on this same visit.
```

### 04:F768

Independent effect pool and position-only inheritance

```asm
; Source    M   X   Instruction       Interpretation
04:F768   8   8   PHP               ; Save P. Entry A must be byte-sized because REP only widens indexes.
04:F769   8   8   REP #$10
04:F76B   8  16   JSL $02D859       ; Find a zero status word in the 40-slot pool. Returns X16 pointing at a free record or one past the last, M=8.
04:F76F   8  16   BNE $04:F7C8      ; Failure A=1, Z=0 skips all record writes. The caller does not receive Z after PLP.
04:F771   8  16   INC $0000,X       ; Activate the low status byte. The upper byte will become mode one.
04:F774   8  16   LDA #$10
04:F776   8  16   STA $000A,X       ; Effect selector $10.
04:F779   8  16   LDA #$01
04:F77B   8  16   STA $0001,X       ; Install mode one.
04:F77E   8  16   LDA #$10
04:F780   8  16   STA $0002,X       ; Rising local state $10 with zero step.
04:F783   8  16   STZ $0003,X
04:F786   8  16   STZ $0018,X       ; Clear the effect byte at +$18.
04:F789   8  16   LDA #$24
04:F78B   8  16   STA $0011,X       ; Write effect flags $24, independently of the shot facing.
04:F78E   8  16   LDA #$17
04:F790   8  16   STA $0016,X       ; Use group $17 and priority byte two.
04:F793   8  16   LDA #$02
04:F795   8  16   STA $0012,X
04:F798   8  16   LDY #$0000
04:F79B   8  16   LDA $11
04:F79D   8  16   BIT #$40
04:F79F   8  16   BEQ $04:F7A3      ; The shot facing selects index zero for left and two for right.
04:F7A1   8  16   INY
04:F7A2   8  16   INY
04:F7A3   8  16   REP #$20
04:F7A5  16  16   LDA $05
04:F7A7  16  16   CLC
04:F7A8  16  16   ADC $D245,Y       ; Add the signed integer offset from $06:D245,Y, wrapping at 16 bits.
04:F7AB  16  16   STA $0005,X       ; Write integer X only. The effect keeps its own fraction.
04:F7AE  16  16   LDA $08
04:F7B0  16  16   STA $0008,X       ; Copy integer Y only, also keeping its own fraction.
04:F7B3  16  16   LDA #$0050
04:F7B6  16  16   STA $001C,X       ; Set positive-up Y speed to 80 subpixels per update.
04:F7B9  16  16   STZ $001A,X       ; Clear X speed.
04:F7BC  16  16   PHD               ; Preserve the projectile direct page before switching D to the new effect.
04:F7BD  16  16   TXA
04:F7BE  16  16   TCD
04:F7BF  16  16   SEP #$30          ; Return to byte registers for animation setup. X loses its high byte.
04:F7C1   8   8   LDA #$00
04:F7C3   8   8   JSL $04B967       ; Install selector zero on the effect itself.
04:F7C7   8   8   PLD               ; Restore projectile D. DBR stays $06. A, X and Y are volatile.
04:F7C8   8   8   PLP               ; Restore the incoming flags and widths on success and failure.
```

### 04:F7C9

Local return

```asm
; Source    M   X   Instruction       Interpretation
04:F7C9   8   8   RTS               ; Return to $04:F735 with caller status and balanced stack.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-head-gunner.md`
- `docs/parity/native-code/x3/x3-actor-head-gunner-customer.md`
- `docs/parity/native-code/x3/x3-service-02df64.md`
- `docs/parity/native-code/x3/x3-shared-02ddfe.md`
- `docs/parity/native-code/x3/x3-shared-13da22.md`
- `docs/parity/native-code/x3/x3-actor-37.md`
- `docs/enemies/native/review/X3-HeadGunner.md`
- `XSharp.Enemies.X3/Enemies/Functional/HeadGunner.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HeadGunnerShot.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3MovementTrail.cs`
- `XSharpShared/Engine/Enemies/Native/NativeAim32.cs`
- `XSharp.Tests/X3HeadGunnerReviewTests.cs`
- `tools/parity/test_x3_wall_effect_dispatch.py`
- `tools/parity/test_x3_catfish_wall_effects.py`
- `docs/parity/native-x3-catfish-wall-effects/README.md`

## Open questions

- Regression. Run test_x3_gunner_flight.py. Stage 5 event 57 starts at (1664,2480), camera (1456,2336), target (1500,2479), fixed t0 at actor initialization. With $1FBE bit six clear, move ten at t71 installs -124 vertical speed and t72 adds 124 downward subpixels. At t74 the wall corrects integer X to 1608, retaining fractions (80,116), and t75 releases. With bit six set the slower shot collides at t80, releases at t81 and leaves fractions (176,0) for the second round at t108. The walker segment excludes player movement and effect updates.
- The CPU controls cover 32 headings, two X signs and four previous-correction cases. X1 $84:A07C, X2 $08:DD6A and X3 $04:D308 agree on 47 supplied pairs each, including odd-eighth bin edges and 16-bit wrap. X1 reads $0BAD/$0BB0 and $86:BB5A. X2 and X3 read $09DD/$09E0 and different DBR-$06 tables. This does not establish equivalent projectile controllers.
- HeadGunnerShot.Steer and NativeAim32.Select agree by source inspection on the tested signs and strict ratio comparisons. The managed steered flag can represent the first-correction predicate through a normal lifetime. X3MovementTrail.Emit adds a global entity cap and depends on original-slot settings for retained fractions. No whole-stage ordering, managed execution or ordinary producer of projectile modes six, eight and ten was established here.
- P04. The 20 Begin admissions through $04:F776 account for 502 occupied states, including 22 holds. Position advances on the first effect pass. The shot initializes +$01 and bypasses $02:F26B. Six fresh records still have nonzero +$0B. Even a zero residue does not identify the producer, since wall dust starts at the same group $17 cursor $A98E.
