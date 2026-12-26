# X1 — M-501 wingbeat gate before pursuit and vertical return

X1 USA v1.0, $87:A452 at headerless file offset $03A452. The $2D controller tests parameter bit 0 before both calls to $87:A452. An even parameter admits the check, then only the entire marker byte $01 requests positional command $43. The M-501 uses parameter zero in the reviewed placements. The 86 Bone records have odd parameters and bypass the helper. The check runs before testing the pursuit limits or moving upward. Its decision is independent of the aim timer and does not consume the marker.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Subphase selects pursuit at two or upward motion at zero. This value is still in X at the request. | `87:A1AD`, `87:A2BE` |
| Actor direct page | +$05 | 2 | Integer X at the instant the request is issued. | `80:88AA` |
| Actor direct page | +$0B | 1 | Variant byte. Bit zero suppresses this check for Bone, including parameter $81. | `87:A207`, `87:A2CA`, `87:A2D7` |
| Actor direct page | +$0F | 1 | Current marker. $41 and $81 both fail the equality test. | `87:A452`, `87:A454` |
| Low WRAM | $0BAD | 2 | Player integer X for the signed request parameter. | `80:88AD` |
| Low WRAM | $0BA3 | 1 | Even producer cursor before and after publication. | `80:88D6`, `80:88E5` |
| Low WRAM | $0B72 + cursor | 2 | Command then signed parameter. Two consecutive matching invocations enqueue two pairs. | `80:88D9`, `80:88DD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:A1B5` | `07 A2` | `87` | `87:A207` | `87:A1AF` | Pursuit phase two. |
| `87:A2C4` | `CA A2` | `87` | `87:A2CA` | `87:A2C0` | Ascent phase zero. |
| `87:A20E` | `52 A4` | `87` | `87:A452` | `87:A20D` | Local call from pursuit. |
| `87:A2D1` | `52 A4` | `87` | `87:A452` | `87:A2D0` | Local call from ascent. |
| `87:A2D4` | `5D 82 82` | encoded | `82:825D` | `87:A2D3` | Vertical integration after the optional request. |
| `87:A45B` | `A2 88 80` | encoded | `80:88A2` | `87:A45A` | Long call using D as the position owner. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:A1AD

Pursuit dispatch, main state four. D selects the current actor, M8/X8, ordinary DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
87:A1AD   8   8   LDX $02           ; Load the phase as a byte offset. The active phase supplies X = 2.
87:A1AF   8   8   JSR ($A1B3,X)     ; Phase two enters $A207. Phase zero opens the actor elsewhere.
87:A1B2   8   8   RTS
```

### 87:A207

On an active pursuit visit the parameter gate precedes the home-distance calculation.

```asm
; Source    M   X   Instruction       Interpretation
87:A207   8   8   LDA $0B
87:A209   8   8   AND #$01          ; Mask only the variant bit. Even values reach the helper with A low = 0.
87:A20B   8   8   BNE $87:A210      ; Odd values continue directly to the home thresholds.
87:A20D   8   8   JSR $A452         ; Test the existing marker before the range and timeout exits.
87:A210   8   8   REP #$20
87:A212  16   8   LDA #$0128        ; The first threshold replaces A. No branch uses the helper flags.
```

### 87:A2BE

Return dispatch, main state six.

```asm
; Source    M   X   Instruction       Interpretation
87:A2BE   8   8   LDX $02           ; X = 0 for ascent. The folding and cooldown phases use offsets two and four.
87:A2C0   8   8   JSR ($A2C4,X)     ; Select the local handler through the program bank.
87:A2C3   8   8   RTS
```

### 87:A2CA

Ascent. Movement follows the wingbeat test on either outcome.

```asm
; Source    M   X   Instruction       Interpretation
87:A2CA   8   8   LDA $0B
87:A2CC   8   8   AND #$01          ; Test the same variant bit.
87:A2CE   8   8   BNE $87:A2D3
87:A2D0   8   8   JSR $A452         ; A low = 0 again. The wingbeat can occur on the first upward update.
87:A2D3   8   8   JSL $82825D       ; Integrate Y only. This call precedes the Bone effect countdown.
87:A2D7   8   8   LDA $0B
87:A2D9   8   8   AND #$01
87:A2DB   8   8   BEQ $87:A2E8      ; Even variants bypass that separate countdown.
```

### 87:A452

Local marker test. No change to D, DBR or index values on either return.

```asm
; Source    M   X   Instruction       Interpretation
87:A452   8   8   LDA $0F           ; Read the current script marker without advancing the sequence.
87:A454   8   8   CMP #$01          ; Compare all eight bits with one. CMP preserves V.
87:A456   8   8   BNE $87:A45E      ; On mismatch return the marker in A low, Z clear, C = (marker >= 1) and N from the byte subtraction.
87:A458   8   8   LDA #$43          ; Exactly $01 selects $43. The load leaves C set.
87:A45A   8   8   JSL $8088A2       ; Queue once per matching invocation. The producer restores carry, V and widths, then PLX sets N/Z.
87:A45E   8   8   RTS               ; Matched path returns the next even cursor in A low. With X = 2 from pursuit Z clears, with X = 0 from ascent Z sets.
```

### 80:88AA

Inputs to the previously reviewed positional producer after it saves A, X, Y and P.

```asm
; Source    M   X   Instruction       Interpretation
80:88AA  16   8   LDA $05           ; Read actor integer X. The caller has not yet moved the actor.
80:88AC  16   8   SEC
80:88AD  16   8   SBC $0BAD         ; Use signed wrapped actor minus player X. The producer halves toward negative infinity and clamps to [-127,127].
```

### 80:88D4

Publish the pair after recovering the command. The full producer is in x1-shared-8088a2.

```asm
; Source    M   X   Instruction       Interpretation
80:88D4  16   8   SEP #$31          ; Select byte widths for the pair and cursor.
80:88D6   8   8   LDX $0BA3
80:88D9   8   8   STA $0B72,X       ; Write command $43 for this caller.
80:88DC   8   8   TYA
80:88DD   8   8   STA $0B73,X       ; Store the signed position byte in the adjacent slot.
80:88E0   8   8   INX
80:88E1   8   8   INX
80:88E2   8   8   TXA
80:88E3   8   8   AND #$1E          ; Advance by two modulo 32 without testing the consumer.
80:88E5   8   8   STA $0BA3
80:88E8   8   8   PLP               ; Restore saved widths and C before the index pulls.
```

### 80:88E9

Byte-index return to $87:A45E.

```asm
; Source    M   X   Instruction       Interpretation
80:88E9   8   8   PLY
80:88EA   8   8   PLX               ; PLX replaces the producer's N and Z with those of the original phase offset.
80:88EB   8   8   RTL               ; Long return into the short-call wrapper.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-batton-bone.md`
- `docs/parity/native-code/x1/x1-actor-batton-m501.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `docs/enemies/native/review/X1-BattonM501.md`
- `XSharp.Enemies.X1/Enemies/Functional/BattonControl.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp/Engine/NativeSounds.cs`
- `XSharp.Tests/X1BattonM501ReviewTests.cs`
- `tools/parity/test_x1_shared_queue.py`

## Open questions

- Regression case. Compare subtype $00 and $81 at both gates with marker $01, $41 and $81. With cursor $1E and actor X one pixel left of the player, expect one accepted pair $43,$FF followed by cursor zero. Repeating the same accepted marker queues again.
- BattonControl.AdvanceFlight calls PlayWingbeat at both matching points. It checks !Bone and OriginalAnimation.Flags == 1. Enemy.PlayNativeSound forwards the command with deduplication off by default. That API carries no actor X or native ring cursor. Compare positional parameters and scheduling separately.
- The gate is verified for the X1 producer. Marker duration on an actual pursuit, consumer timing and audible output have not been measured. No inference about the X2 or X3 actor variants follows from the name.
