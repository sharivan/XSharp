# X1 — Chill Penguin jump aim, apex and post-motion speed limit

X1 USA v1.0, $81:B942 at headerless file offset $00B942. The boss saves integer aim on visit one. The first movement waits until 33, one visit later than the lever jump. The first negative upward speed is −2 on 66. At 94 gravity gives −1794, the boss moves down by 1794 subpixels, then the clamp stores −1792 and removes acceleration. The tests separate that order from a second difference in XSharp’s treatment of small downward speeds.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Penguin direct page | +$03 | 1 | Jump substate offset. | `81:B931`, `81:B948`, `81:B97C`, `81:B995`, `81:B9C6`, `81:B9D9` |
| Penguin direct page | +$05 | 2 | Boss integer X at aim time. | `81:B95C` |
| Penguin direct page | +$0F | 1 | Low marker at launch and sign bit on landing. | `81:B974`, `81:B9D3` |
| Penguin direct page | +$1A | 2 | Stored signed horizontal speed. | `81:B960` |
| Penguin direct page | +$1C | 2 | Stored vertical speed, positive upward. | `81:B965`, `81:B98D`, `81:B9AC`, `81:B9B6` |
| Penguin direct page | +$1E | 1 | Gravity in 1/256 units. | `81:B950`, `81:B9BA` |
| Penguin direct page | +$2B | 1 | Floor contact mask four. | `81:B9BE` |
| Penguin direct page | +$2F | 1 | Airborne byte. | `81:B954` |
| Penguin direct page | +$34 | 1 | Idle recovery timer. | `81:B9E3`, `81:B9EA` |
| Penguin direct page | +$38 | 1 | Ordinary recoil enable. | `81:B94C` |
| Low WRAM | $0BAD | 2 | Player integer X sampled before windup. | `81:B958` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:B936` | `42 B9` | `81` | `81:B942` | `81:B933` | Offset $00. Aim. |
| `81:B938` | `70 B9` | `81` | `81:B970` | `81:B933` | Offset $02. Wait. |
| `81:B93A` | `7F B9` | `81` | `81:B97F` | `81:B933` | Offset $04. Ascend. |
| `81:B93C` | `9E B9` | `81` | `81:B99E` | `81:B933` | Offset $06. Descend. |
| `81:B93E` | `CF B9` | `81` | `81:B9CF` | `81:B933` | Offset $08. Land. |
| `81:B940` | `E6 B9` | `81` | `81:B9E6` | `81:B933` | Offset $0A. Recover. |
| `81:B943` | `9B AC 84` | encoded | `84:AC9B` | `81:B942` | Face player. |
| `81:B96C` | `07 8F 84` | encoded | `84:8F07` | `81:B96B` | Select windup. |
| `81:B971` | `EA 8E 84` | encoded | `84:8EEA` | `81:B970` | Step the marker wait. |
| `81:B980` | `E8 81 82` | encoded | `82:81E8` | `81:B97F` | Accelerate and integrate. |
| `81:B984` | `BE 91 84` | encoded | `84:91BE` | `81:B983` | Resolve motion. |
| `81:B988` | `EA 8E 84` | encoded | `84:8EEA` | `81:B987` | Step ascent. |
| `81:B99A` | `07 8F 84` | encoded | `84:8F07` | `81:B999` | Select fall. |
| `81:B99F` | `E8 81 82` | encoded | `82:81E8` | `81:B99E` | Integrate before testing the speed limit. |
| `81:B9A3` | `BE 91 84` | encoded | `84:91BE` | `81:B9A2` | Resolve motion. |
| `81:B9A7` | `EA 8E 84` | encoded | `84:8EEA` | `81:B9A6` | Step fall. |
| `81:B9CB` | `07 8F 84` | encoded | `84:8F07` | `81:B9CA` | Select landing. |
| `81:B9D0` | `EA 8E 84` | encoded | `84:8EEA` | `81:B9CF` | Step landing. |
| `81:B9DE` | `07 8F 84` | encoded | `84:8F07` | `81:B9DD` | Select idle. |
| `81:B9E7` | `EA 8E 84` | encoded | `84:8EEA` | `81:B9E6` | Step idle. |
| `81:B9EF` | `0F C0` | `81` | `81:C00F` | `81:B9EE` | Next draw. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:B931

Action $06 from $81:B62E. M8/X8, D on the boss, DBR $86 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
81:B931   8   8   LDX $03           ; Use an even byte offset.
81:B933   8   8   JMP ($B936,X)     ; Dispatch through six words in the program bank.
```

### 81:B942

Set both velocities before windup. A later player move cannot change this stored aim.

```asm
; Source    M   X   Instruction       Interpretation
81:B942   8   8   JSL $84AC9B       ; Face the player once.
81:B946   8   8   LDA #$02
81:B948   8   8   STA $03           ; Select marker wait.
81:B94A   8   8   LDA #$01
81:B94C   8   8   STA $38           ; Enable ordinary recoil.
81:B94E   8   8   LDA #$40
81:B950   8   8   STA $1E           ; Enable gravity 64.
81:B952   8   8   LDA #$FF
81:B954   8   8   STA $2F           ; Mark airborne.
81:B956   8   8   REP #$20
81:B958  16   8   LDA $0BAD
81:B95B  16   8   SEC
81:B95C  16   8   SBC $05           ; Subtract boss integer X from player integer X.
81:B95E  16   8   ASL A
81:B95F  16   8   ASL A
81:B960  16   8   STA $1A           ; Store four times the difference as signed 8.8 speed. The divisor in pixels per visit is 64.
81:B962  16   8   LDA #$087E
81:B965  16   8   STA $1C           ; Store +2174 subpixels upward.
81:B967  16   8   SEP #$20
81:B969   8   8   LDA #$05
81:B96B   8   8   JSL $848F07       ; Select the same script as lever windup.
81:B96F   8   8   RTS
```

### 81:B970

Script wait with no movement.

```asm
; Source    M   X   Instruction       Interpretation
81:B970   8   8   JSL $848EEA
81:B974   8   8   LDA $0F
81:B976   8   8   AND #$7F
81:B978   8   8   BEQ $81:B97E      ; Check only the low seven bits.
81:B97A   8   8   LDA #$04
81:B97C   8   8   STA $03           ; Visit 32 sets the ascent offset. Movement waits until the next dispatch.
81:B97E   8   8   RTS
```

### 81:B97F

Ascent and first descent step.

```asm
; Source    M   X   Instruction       Interpretation
81:B97F   8   8   JSL $8281E8       ; Apply gravity and move. First upward displacement 2110/256 pixel.
81:B983   8   8   JSL $8491BE       ; Resolve contact.
81:B987   8   8   JSL $848EEA       ; Step the script before the sign check.
81:B98B   8   8   REP #$20
81:B98D  16   8   LDA $1C
81:B98F  16   8   SEP #$20
81:B991   8   8   BPL $81:B99D      ; N is from the full 16-bit velocity load. Zero would stay in ascent.
81:B993   8   8   LDA #$06
81:B995   8   8   STA $03           ; The change from +62 to −2 on 66 selects falling.
81:B997   8   8   LDA #$07
81:B999   8   8   JSL $848F07       ; Replace the script on this same visit.
81:B99D   8   8   RTS
```

### 81:B99E

Continue descent. The cap applies to the stored result after movement.

```asm
; Source    M   X   Instruction       Interpretation
81:B99E   8   8   JSL $8281E8       ; Visit 94 subtracts 64 from −1730 and applies −1794 to position.
81:B9A2   8   8   JSL $8491BE       ; Resolve terrain before capping the stored speed.
81:B9A6   8   8   JSL $848EEA
81:B9AA   8   8   REP #$20          ; Widen the velocity comparison.
81:B9AC  16   8   LDA $1C
81:B9AE  16   8   CMP #$F900
81:B9B1  16   8   BPL $81:B9BC      ; Test N from the word difference against −1792. Equality bypasses both writes. Treat as a signed limit only in the observed speed range.
81:B9B3  16   8   LDA #$F900
81:B9B6  16   8   STA $1C           ; Store −1792.
81:B9B8  16   8   SEP #$20
81:B9BA   8   8   STZ $1E           ; Disable further gravity only after exceeding the limit.
81:B9BC   8   8   SEP #$20
81:B9BE   8   8   LDA $2B
81:B9C0   8   8   AND #$04
81:B9C2   8   8   BEQ $81:B9CE      ; No floor contact yet returns without changing state.
81:B9C4   8   8   LDA #$08
81:B9C6   8   8   STA $03           ; Enter landing after floor contact.
81:B9C8   8   8   LDA #$08
81:B9CA   8   8   JSL $848F07       ; Load script eight. Both measured rooms retain their last speed words.
81:B9CE   8   8   RTS
```

### 81:B9CF

Landing animation.

```asm
; Source    M   X   Instruction       Interpretation
81:B9CF   8   8   JSL $848EEA
81:B9D3   8   8   LDA $0F
81:B9D5   8   8   BPL $81:B9E5      ; The high marker rises twelve visits after the floor write.
81:B9D7   8   8   LDA #$0A
81:B9D9   8   8   STA $03           ; Select final recovery.
81:B9DB   8   8   LDA #$00
81:B9DD   8   8   JSL $848F07       ; Switch to idle.
81:B9E1   8   8   LDA #$1E
81:B9E3   8   8   STA $34           ; Initialize 30 on visit 112.
81:B9E5   8   8   RTS
```

### 81:B9E6

Short recovery.

```asm
; Source    M   X   Instruction       Interpretation
81:B9E6   8   8   JSL $848EEA
81:B9EA   8   8   DEC $34
81:B9EC   8   8   BNE $81:B9F1      ; Skip while the decremented byte is nonzero.
81:B9EE   8   8   JSR $C00F         ; At 142 draw from the jump row.
81:B9F1   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-chill-penguin.md`
- `docs/parity/native-code/x1/x1-shared-81b536.md`
- `docs/parity/native-code/x1/x1-terrain-motion.md`
- `tools/parity/test_x1_boss_victory.py`
- `tools/parity/test_x1_bank81_actors.py`
- `docs/parity/penguin-fight/README.md`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/ChillPenguin.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharpShared/Engine/Consts.cs`
- `XSharp.Physics/VerticalPhysics.cs`
- `XSharpShared/Math/Fixed/FixedSingle.cs`
- `XSharpShared/Math/Fixed/FixedDouble.cs`
- `XSharpShared/Math/Fixed/RoundMode.cs`
- `XSharpShared/Math/Fixed/FixedStringFormat.cs`
- `tools/parity/native_stream_comparison.py`
- `tools/parity/test_x1_penguin_actions.py`

## Open questions

- The two jump trials move the player after visit one. VX remains −704 in stage 08 and +140 in the centered stage 0A control, even during the measured recovery. With downward positive, the isolated boundary cases move by 1792 and 1793. Both finish at speed 1792 but only the latter clears gravity.
- Run python -B tools/parity/test_x1_penguin_actions.py --compare-managed with .NET 9 to repeat the arithmetic comparison against XSharp. At b92b4c05, Sprite defaults NormalizeDownwardRemainder to true. VerticalPhysics.Step, given dry gravity 64, speed limit 1792 and no prior contacts, returns downward speed 64 on visit 67. The CPU retains 66. By visit 93 cumulative travel differs by 54 subpixels. On 94 the two stored speeds agree while the vertical positions differ by 56/256 pixel. Without normalization, travel agrees through 93 and differs by 2/256 pixel from 94 to 99 because the CPU applies the limit after moving. The test checks the real C# helper. It supplies the initial velocity, gravity and limit, bypasses the managed actor and geometry, and ends before the CPU floor correction on 100.
- The controlled boss scans use the original foreground for stages 08 and 0A, supplied camera limits, initial fractions, resource keys and player coordinates. Only the first boss slot advances. Four successful ice requests at visits 245, 300, 355 and 410 precede the draw at 535. The test supplies the generator state for that draw. Action visit one is the next boss dispatch. The other actors, device work, live inputs and console timing remain outside this comparison.
