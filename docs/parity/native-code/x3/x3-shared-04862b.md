# X3 — Hurt entry selects stock by weapon and exits into fall without a floor

$04:862B (headerless file offset $02062B). Action $0E/00 inspects player +$33, the current weapon. Hyper Charge clears the first stock irrespective of the arm guard. Other weapons clear it only when +$7E bit 0 is set. The second stock survives either route. On a negative marker the absence of floor bit 2 selects fall $08/02 with timer eight and pose $55.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D=$09D8 | +$33 | 1 | Equipped weapon ID. This byte and action $0E are independent. | `04:8620` |
| Player D=$09D8 | +$7E | 1 | Bit 0 controls non-Hyper invalidation and is cleared on entry. | `04:8626`, `04:9CF9` |
| Player D=$09D8 | +$8E | 2 | First and second arm stocks. All reads and writes above are byte-sized. | `04:862B`, `04:862F`, `04:8631` |
| Player D=$09D8 | +$B7 | 1 | Extra latch conditionally cleared. The test uses an independent nonzero sentinel. | `04:8635` |
| Player D=$09D8 | +$0F | 1 | Bit 7 ends the animation. | `04:868D` |
| Player D=$09D8 | +$6B | 1 | Post-hit timer initialized before the floor decision. | `04:8696` |
| Player D=$09D8 | +$5E | 1 | Floor bit 2. A missing floor goes directly to the falling pose. | `04:8698` |
| Player D=$09D8 | +$03 | 1 | Fall substate. The animation initializer preserves 2. | `04:86AC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8638` | `F7 9C` | `04` | `04:9CF7` | `04:8637` | Clear only the low arm guard bit. |
| `04:8692` | `FA 87` | `04` | `04:87FA` | `04:8691` | Barrier setup or release. |
| `04:86A8` | `5B A7` | `04` | `04:A75B` | `04:86A7` | Set up fall and its timer. |
| `04:86B1` | `F4 B8` | `04` | `04:B8F4` | `04:86B0` | Install the new player pose. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8620

Complete the non-Hyper branch at the prior passage trace. M8/X8, DBR $06, player D=$09D8.

```asm
; Source    M   X   Instruction       Interpretation
04:8620   8   8   LDA $33           ; Absolute WRAM $0A0B is the equipped weapon byte. Action at +$02 is already $0E.
04:8622   8   8   CMP #$12
04:8624   8   8   BEQ $04:862F      ; CMP equality sends weapon $12 to the independent stock test below.
04:8626   8   8   LDA $7E
04:8628   8   8   LSR A             ; Copy bit 0 to carry. This shift operates on A only.
04:8629   8   8   BCC $04:8637      ; C clear leaves both stocks and +$B7 untouched.
04:862B   8   8   STZ $8E           ; C set clears only the first byte of the pair.
04:862D   8   8   BRA $04:8637      ; Both cases rejoin at $8637, which calls $9CF7.
```

### 04:862F

Hyper Charge always consumes the first stock on entry to hurt.

```asm
; Source    M   X   Instruction       Interpretation
04:862F   8   8   STZ $8E           ; No test for an active shot or a particular charge level.
04:8631   8   8   LDA $8F           ; Read the second stock. Values 1 and 2 both preserve +$B7.
04:8633   8   8   BNE $04:8637
04:8635   8   8   STZ $B7           ; Clear the extra latch only when the second stock is zero.
04:8637   8   8   JSR $9CF7         ; Resume common reaction setup. x3-shared-009b44 follows the unarmored velocity path.
```

### 04:9CF7

Release the guard on either route.

```asm
; Source    M   X   Instruction       Interpretation
04:9CF7   8   8   LDA #$01
04:9CF9   8   8   TRB $7E           ; TRB clears bit 0 of +$7E without disturbing the other seven bits. Z tests the old bit.
04:9CFB   8   8   RTS
```

### 04:868D

On subsequent hurt visits the sign of the animation marker takes precedence over floor state.

```asm
; Source    M   X   Instruction       Interpretation
04:868D   8   8   LDA $0F
04:868F   8   8   BPL $04:86B3      ; N clear continues the animation at $86B3.
04:8691   8   8   JSR $87FA         ; Process the barrier first. In the free-slot control $1FFF changes from $80 to $C0.
04:8694   8   8   LDA #$3C
04:8696   8   8   STA $6B           ; Write sixty on both exit paths.
04:8698   8   8   LDA $5E
04:869A   8   8   BIT #$04
04:869C   8   8   BEQ $04:86A7      ; Z clear takes the documented grounded cue and $A6EA route. Z set skips both.
```

### 04:86A7

Select the falling recovery pose on this same visit.

```asm
; Source    M   X   Instruction       Interpretation
04:86A7   8   8   JSR $A75B         ; Select action $08 through $B900, then write +$2F=8.
04:86AA   8   8   LDA #$02
04:86AC   8   8   STA $03           ; Override substate to 2, bypassing ordinary fall entry.
04:86AE   8   8   LDA #$55
04:86B0   8   8   JMP $B8F4         ; Tail into the animation initializer with A=$55. The tested return is M8/X8 with D unchanged.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-009b44.md`
- `docs/parity/native-code/x3/x3-shared-04823f.md`
- `docs/parity/native-code/x3/x3-shared-04a873.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerX3HyperCharge.cs`
- `XSharp/Engine/Entities/PlayerArmFiring.cs`
- `XSharp/Engine/Players/SnesBusterChargeControl.cs`

## Open questions

- Regression. test_x3_bank04_successors.py sends 24 independent weapon, guard and second-stock combinations through $04:823F. All begin in $0E/00. The eight exit controls inject marker $80 after the first visit, so they establish branch order and fields but do not measure the animation duration or damage acceptance.
- With $1FD1 bit 2 clear, upward speed starts at $0200 and pose $7A. With it set the word is $0100 and pose $83. With a free barrier slot the supplied $1FFF values $00/$80/$A0/$C0 become $00/$C0/$E0/$40 before either grounded return or fall. An injected guard of $81 becomes $80 and neither stock test overwrites the second byte.
- XSharp OnTakeDamage calls DoHurtAnimationCore after any Hyper absorption and damage reduction. That method clears arm fall bookkeeping and enters knockback conditionally. Its body does not express the +$33/$7E branch in this dispatcher. Compare FirstStored and SecondStored after the first actual hurt visit, including any later arm-control cancellation, before inferring stock parity or a discrepancy.
