# X3 — Second ground arm shot, Jump priority and support-loss handoff

$04:94A9 (headerless file offset $0214A9). Complete the edge after $04:94A7 and substate two of player action $4C. At M8/X8, D = $09D8 and DBR $06, a new Jump wins even without support. Without that edge the floor bit decides whether to stay in the ground callback. Both air transfers save the low three animation bits and defer the $50 entry until another action dispatch. Supplied cases separate the input priority from release timing and a simultaneous terminal marker.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D | +$3B | 1 | Pressed buttons. Only bit seven participates here. | `04:94A9`, `04:94AB` |
| Player D | +$5E | 1 | Support flags. Only bit two matters after the Jump test. | `04:94B5`, `04:94B9` |
| Player D | +$1C | 2 | Upward speed in 1/256 pixel units. Zero after support loss without Jump. | `04:94BE`, `04:94C0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:9488` | `A9 94` | `04` | `04:94A9` | `04:9483` | Substate two for action $4C. Entry zero reaches the same address after clearing +$90. |
| `04:94B0` | `6B 98` | `04` | `04:986B` | `04:94AF` | Save the phase and install the jump parameters. |
| `04:94BC` | `6B 98` | `04` | `04:986B` | `04:94BB` | Save the phase and install the jump parameters. |
| `04:94B3` | `8F A8` | `04` | `04:A88F` | `04:94B2` | Select the second air action and return through its setter. |
| `04:94C3` | `8F A8` | `04` | `04:A88F` | `04:94C2` | Select the second air action and return through its setter. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:9481

Revisit the grounded second dispatch to distinguish direct entry and fallthrough.

```asm
; Source    M   X   Instruction       Interpretation
04:9481   8   8   LDX $03           ; D+$03 is a byte displacement. Zero initializes the marker before reaching $04:94A9.
04:9483   8   8   JMP ($9486,X)     ; Offset two starts directly at the input check with the existing marker.
```

### 04:94A9

Jump takes priority over support, the emission bit and the end bit.

```asm
; Source    M   X   Instruction       Interpretation
04:94A9   8   8   LDA $3B           ; New presses. Held Jump alone is outside this test.
04:94AB   8   8   BIT #$80          ; Immediate BIT changes Z. The following BEQ tests bit seven of the input, independent of the prior marker sign.
04:94AD   8   8   BEQ $04:94B5
04:94AF   8   8   JSR $986B         ; $04:986B writes +$90 = +$0F & 7, +$2F = 8, +$1E = $40, +$1C = $0553 and +$5C = $0178.
04:94B2   8   8   JMP $A88F         ; $04:A88F selects $50 and zeroes +$03 via $04:B900. A.low = $50 and N/Z clear on RTS. No movement or emission here.
```

### 04:94B5

Only when Jump was absent, keep the ground action or cancel the upward impulse.

```asm
; Source    M   X   Instruction       Interpretation
04:94B5   8   8   LDA $5E           ; Use the previous contact byte. A lone ceiling bit does not count as floor.
04:94B7   8   8   BIT #$04
04:94B9   8   8   BNE $04:94C5      ; Bit two set continues at $04:94C5, where BIT +$0F copies the emission bit into V.
04:94BB   8   8   JSR $986B         ; Use the same phase transfer as Jump.
04:94BE   8   8   STZ $1C           ; Cancel only the two bytes of vertical velocity. The remaining fields from $04:986B persist.
04:94C0   8   8   STZ $1D
04:94C2   8   8   JMP $A88F         ; Install $50/00. A later $04:99F4 dispatch consumes the saved phase.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-04a873.md`
- `docs/parity/native-code/x3/x3-service-04a63c.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-01.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-03.md`
- `XSharp/Engine/Players/SnesArmFiringControl.cs`
- `XSharp/Engine/Entities/PlayerArmFiring.cs`
- `XSharp/Engine/Console/NeonJumpSettings.cs`
- `XSharp.Tests/NeonJumpOptionTests.cs`

## Open questions

- Regression. test_x3_tail_dispatch supplies marker $C5. With support and no Jump, emission precedes exit. Every air transfer suppresses that allocation and carries phase five to selector $4E on the next entry. At substate zero, inherited animation group $33 with selector $36 yields phase three and resumes at $4C. The ordinary groups zero and $18 start at phase zero.
- XSharp. SnesArmFiringControl.Step checks Jump or lost support before emission. PlayerArmFiring supplies the Neon Jump setting to allow the unsupported impulse by default. Turning it off is an explicit managed option. The ROM branch here has no such additional check.
- The combined marker and input matrix are controlled states. The test does not establish that every combination occurs naturally. The X3 $50 phase mapping is distinct from first-shot action $4E. No X1 or X2 selector displacement is assumed.
