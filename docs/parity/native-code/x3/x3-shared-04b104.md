# X3 — Quarter-health selector bias and the idle recovery latch

$04:B104 (headerless file offset $023104). Before the pending player action, compare unmasked byte HP against floor(capacity / 4). Include equality and zero. A qualifying pass writes $25 to +$73 without resetting the action phase. The first recovery clears the bias, and only selected idle contexts reset +$03. D=$09D8, DBR=$06, M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FD2 | 1 | Unsigned capacity. | `04:B104` |
| Player $09D8 | +$27 | 1 | Raw HP. | `04:B109` |
| Player $09D8 | +$73 | 1 | Animation bias $25 or zero. | `04:B10F`, `04:B112`, `04:B124`, `04:82F2` |
| Player $09D8 | +$03 | 1 | Phase reset on a qualifying recovery edge. | `04:B116`, `04:B11A`, `04:B11E`, `04:B122` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8211` | `04 B1` | `04` | `04:B104` | `04:8210` | Quarter-health check. |
| `04:82F5` | `F4 B8` | `04` | `04:B8F4` | `04:82F4` | Select the animation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:820A

Player pre-dispatch sequence.

```asm
; Source    M   X   Instruction       Interpretation
04:820A   8   8   JSR $A8C8
04:820D   8   8   JSR $A994
04:8210   8   8   JSR $B104         ; Read the current action before handling any pending request.
```

### 04:B104

Compute inclusive threshold.

```asm
; Source    M   X   Instruction       Interpretation
04:B104   8   8   LDA $1FD2
04:B107   8   8   LSR A             ; Two logical right shifts truncate the unsigned capacity.
04:B108   8   8   LSR A
04:B109   8   8   CMP $27
04:B10B   8   8   BCC $04:B112      ; Branch for raw HP above the threshold. Bit seven is significant.
04:B10D   8   8   LDA #$25
04:B10F   8   8   STA $73           ; Install the bias even if already set.
04:B111   8   8   RTS               ; Low A=$25, C set, N/Z clear.
```

### 04:B112

Recovery edge.

```asm
; Source    M   X   Instruction       Interpretation
04:B112   8   8   LDA $73
04:B114   8   8   BEQ $04:B126      ; No previous bias leaves the phase untouched.
04:B116   8   8   LDA $02
04:B118   8   8   BEQ $04:B122      ; Action zero resets its phase regardless of +$6A.
04:B11A   8   8   CMP #$18
04:B11C   8   8   BNE $04:B124      ; Other than zero, only action $18 can reset.
04:B11E   8   8   LDA $6A
04:B120   8   8   BNE $04:B124      ; For $18 require +$6A zero.
04:B122   8   8   STZ $03
04:B124   8   8   STZ $73           ; Clear the previous bias in every recovery context.
04:B126   8   8   RTS               ; STZ leaves flags untouched. Return status depends on the decisive test. Indexes, B, V, D, DBR and widths survive.
```

### 04:82F2

Existing idle consumer.

```asm
; Source    M   X   Instruction       Interpretation
04:82F2   8   8   ADC $73           ; The byte adds to the animation selector.
04:82F4   8   8   JSR $B8F4
```

## Sources

- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerGunOrigin.cs`
- `XSharpShared/Engine/Consts.cs`

## Open questions

- Regression. Include capacities that divide evenly and unevenly by four, equality, zero, high-bit HP and a second normal pass. Vary action and +$6A at the recovery transition.
- Player.Tired uses inclusive integer quarter HP under StrictMegaManXPhysicsProfile. Its other path tests a strict ratio below 0.25, excluding exact quarters. PlayerGunOrigin uses an inclusive quarter for standing. Compare the two managed consumers at 8 of 32 HP and verify their profile and animation ownership before reporting a visible discrepancy.
