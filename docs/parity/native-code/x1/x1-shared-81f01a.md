# X1 — Small effect nine, signed drift and one extra rightward visit

X1 USA v1.0, $81:F01A at headerless file offset $00F01A. The negative subtype branches away from stationary smoke. A zero direction byte chooses +192 subpixels per visit and any nonzero byte chooses -192. After integrating the old velocity, the left branch retires at zero and the right branch survives it. The horizontal distance is the same in magnitude, but the last rightward visit moves vertically by two additional pixels.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $17 at $AF:AE30 | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:AE40. Initial duration 6, marker $00 and image $03. | `81:F03B` |
| D = current $20-byte small effect | +$0B | 1 | Sign selects drift. The low bits select the initial pose in the shared setup. | `81:F016`, `81:F03F` |
| D = current $20-byte small effect | +$0C | 1 | Direction byte, zero for right. | `81:F01A` |
| D = current $20-byte small effect | +$11 | 1 | Horizontal mirror bit six. | `81:F020`, `81:F02B` |
| D = current $20-byte small effect | +$1A | 2 | Signed rightward rate, reduced toward zero. | `81:F032`, `81:F061`, `81:F073` |
| D = current $20-byte small effect | +$1C | 2 | Signed upward rate. | `81:F037` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3E1` | `84 F4` | `80` | `80:F484` | `80:D36F` | Small effect selector nine. |
| `80:F485` | `F1 EF 81` | encoded | `81:EFF1` | `80:F484` | The long call returns to RTS. |
| `81:F03C` | `EA 8E 84` | encoded | `84:8EEA` | `81:F03B` | Advance before integrating. |
| `81:F05C` | `0A 82 82` | encoded | `82:820A` | `81:F05B` | Integrate old horizontal and vertical rates including fractions. No acceleration. |
| `81:F078` | `B4 80 82` | encoded | `82:80B4` | `81:F077` | Present and return through the bridge frame. |
| `81:F07E` | `98 83 82` | encoded | `82:8398` | `81:F07D` | Clear three slot words, retaining final position and previous speed. No submission. |
| `AF:A045` | `30 AE AF` | encoded | `AF:AE30` | `81:F03B` | Group $17. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D36F

D = $1928 in the test, first $20-byte effect. DBR $86, byte registers, binary mode. X is twice the small selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D36F   8   8   JSR ($F3CF,X)     ; Selector nine indexes program-bank word $80:F3E1.
```

### 80:F484

Small-effect bridge, also used by stationary impacts.

```asm
; Source    M   X   Instruction       Interpretation
80:F484   8   8   JSL $81EFF1       ; The long call returns to RTS.
80:F488   8   8   RTS
```

### 81:F016

Common setup in x1-pool-f6a5-00 has already selected pose group $17, selector +$0B AND $7F.

```asm
; Source    M   X   Instruction       Interpretation
81:F016   8   8   LDA $0B
81:F018   8   8   BPL $81:F03B      ; A nonnegative subtype skips both direction alternatives.
81:F01A   8   8   LDA $0C           ; Zero selects right. Every other byte selects left.
81:F01C   8   8   BEQ $81:F029
81:F01E   8   8   LDA #$40
81:F020   8   8   TSB $11           ; Set the mirror bit. TSB's Z output is unused.
81:F022   8   8   REP #$20
81:F024  16   8   LDA #$FF40        ; Word -192.
81:F027  16   8   BRA $81:F032      ; Join the right branch with M16 and X8.
```

### 81:F029

Right branch, re-enter with a byte accumulator.

```asm
; Source    M   X   Instruction       Interpretation
81:F029   8   8   LDA #$40
81:F02B   8   8   TRB $11           ; Clear the mirror bit.
81:F02D   8   8   REP #$20
81:F02F  16   8   LDA #$00C0        ; Word +192.
```

### 81:F032

Both routes.

```asm
; Source    M   X   Instruction       Interpretation
81:F032  16   8   STA $1A           ; Horizontal rate.
81:F034  16   8   LDA #$0200
81:F037  16   8   STA $1C           ; Upward 512. The stored +$1E byte is not applied by the motion helper.
81:F039  16   8   SEP #$20
```

### 81:F03B

Common pose advancement from x1-pool-f6a5-00. Initial and subsequent visits.

```asm
; Source    M   X   Instruction       Interpretation
81:F03B   8   8   JSL $848EEA       ; Advance before integrating.
81:F03F   8   8   LDA $0B
81:F041   8   8   BMI $81:F05B      ; Negative subtypes skip the pose end and remaining-count tests.
```

### 81:F05B

Drifting branch including the nonnegative rate test.

```asm
; Source    M   X   Instruction       Interpretation
81:F05B   8   8   JSL $82820A       ; Integrate old horizontal and vertical rates including fractions. No acceleration.
81:F05F   8   8   REP #$20
81:F061  16   8   LDA $1A
81:F063  16   8   BMI $81:F06D      ; Use the sign of the stored word, not the original subtype.
81:F065  16   8   SEC
81:F066  16   8   SBC #$0006        ; Subtract six from the rightward rate.
81:F069  16   8   BMI $81:F07B      ; Negative result releases. Exactly zero is written back.
81:F06B  16   8   BRA $81:F073      ; Present the live effect.
```

### 81:F06D

Negative rate.

```asm
; Source    M   X   Instruction       Interpretation
81:F06D  16   8   CLC
81:F06E  16   8   ADC #$0006        ; Add six.
81:F071  16   8   BPL $81:F07B      ; Zero already releases on the left.
```

### 81:F073

Still active.

```asm
; Source    M   X   Instruction       Interpretation
81:F073  16   8   STA $1A           ; Save the new rate only when the effect survives.
81:F075  16   8   SEP #$20
81:F077   8   8   JML $8280B4       ; Present and return through the bridge frame.
```

### 81:F07B

Retirement.

```asm
; Source    M   X   Instruction       Interpretation
81:F07B  16   8   SEP #$20
81:F07D   8   8   JML $828398       ; Clear three slot words, retaining final position and previous speed. No submission.
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f6a5-00.md`
- `docs/parity/native-code/x1/x1-actor-17.md`
- `XSharp/Engine/Entities/Effects/X1BossSmoke.cs`
- `XSharp/Engine/Entities/Effects/X1ExpandingSmoke.cs`
- `XSharp.Tests/RoadAttackerSpawnTests.cs`
- `tools/parity/test_x1_bank81_effects.py`

## Open questions

- Regression case. Start both directions with subtype $80 and nonzero X and Y fractions. The displacement magnitude is 3,168 horizontal subpixels in either direction. Left retires on visit 32 with -6 retained. Right survives visit 32 at zero, then retires on 33 without moving horizontally. The saved gravity byte remains 120 throughout.
- X1BossSmoke.AdvanceSmoke and RoadAttackerSmokeIntegratesBeforeDecelerationAndRetiresOnSignChange agree on the two lifetimes and the displacement polynomial. The source comments point at other PCs for gravity and movement in this revision. The gravity store is $81:F00C and the movement call is $81:F05B. Compare retained velocity in a reused slot separately.
- Tests enter the ordinary small-effect sweep at $80:D367 with a prepared slot. Admission, random draws, offscreen presentation, same-frame allocation and equivalents in later titles are not inferred from the lifetime test.
