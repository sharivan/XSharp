# X1 — Chill Penguin lever aim at center, request and release

X1 USA v1.0, $81:B79D at headerless file offset $00B79D. At equal integer X, $1E60 plus 128 selects facing bit six set and aims ten pixels left of center. One pixel to the right selects the opposite side. The first movement shares visit 32 with the script marker. The boss reaches the anchor on 63, signals its linked slot on 87, releases on 117 and begins falling on 118. With the supplied fractions it lands on 148 and draws again on 190.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Penguin direct page | +$03 | 1 | Lever offsets 0, 2, 4, 6, 8, 10. | `81:B78C`, `81:B79F`, `81:B7F3`, `81:B826`, `81:B856`, `81:B86B` |
| Penguin direct page | +$05 | 2 | Integer X. Its fraction at +$04 survives the anchor snap. | `81:B7B9`, `81:B7CC`, `81:B811` |
| Penguin direct page | +$0C | 2 | Short link to the lever controller. | `81:B83F` |
| Penguin direct page | +$0F | 1 | The ascent uses the whole marker. The request and recovery each use its high bit. | `81:B7E5`, `81:B833`, `81:B865` |
| Penguin direct page | +$11 | 1 | Facing bit six selects the final anchor. | `81:B7D7`, `81:B7DA`, `81:B7FB` |
| Penguin direct page | +$1A | 2 | Signed horizontal velocity. | `81:B7D1`, `81:B815` |
| Penguin direct page | +$1C | 2 | Upward-positive vertical velocity. High byte used for the apex transition. | `81:B7B0`, `81:B7ED`, `81:B813` |
| Penguin direct page | +$1E | 1 | Downward acceleration in units of 1/256 pixel per visit squared. | `81:B7A9` |
| Penguin direct page | +$2B | 1 | Floor bit two on descent. | `81:B84E` |
| Penguin direct page | +$2F | 1 | Set to $FF during windup and cleared on landing. | `81:B7DE`, `81:B85E` |
| Penguin direct page | +$34 | 1 | Hold countdown followed by a separate recovery countdown. | `81:B819`, `81:B820`, `81:B839`, `81:B875`, `81:B87C` |
| Low WRAM | $1E60 | 2 | Camera limit used twice for the anchor. | `81:B7B2`, `81:B80E` |
| Lever direct page | +$1B | 1 | Pending request for the next eligible child visit. | `81:B83F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:B791` | `9D B7` | `81` | `81:B79D` | `81:B78E` | Offset $00. Choose side. |
| `81:B793` | `E1 B7` | `81` | `81:B7E1` | `81:B78E` | Offset $02. Windup and ascent. |
| `81:B795` | `1C B8` | `81` | `81:B81C` | `81:B78E` | Offset $04. Wait and signal. |
| `81:B797` | `42 B8` | `81` | `81:B842` | `81:B78E` | Offset $06. Descent. |
| `81:B799` | `61 B8` | `81` | `81:B861` | `81:B78E` | Offset $08. Landing. |
| `81:B79B` | `78 B8` | `81` | `81:B878` | `81:B78E` | Offset $0A. Recovery. |
| `81:B7A4` | `07 8F 84` | encoded | `84:8F07` | `81:B7A3` | Select windup. |
| `81:B7E2` | `EA 8E 84` | encoded | `84:8EEA` | `81:B7E1` | Advance the script. |
| `81:B7EA` | `E8 81 82` | encoded | `82:81E8` | `81:B7E9` | Apply gravity and both speeds. |
| `81:B7F8` | `07 8F 84` | encoded | `84:8F07` | `81:B7F7` | Select the hang script. |
| `81:B82B` | `07 8F 84` | encoded | `84:8F07` | `81:B82A` | Select the fall. |
| `81:B830` | `EA 8E 84` | encoded | `84:8EEA` | `81:B82F` | Step the hang script. |
| `81:B843` | `EA 8E 84` | encoded | `84:8EEA` | `81:B842` | Step the fall script. |
| `81:B847` | `E8 81 82` | encoded | `82:81E8` | `81:B846` | Integrate from rest. |
| `81:B84B` | `BE 91 84` | encoded | `84:91BE` | `81:B84A` | Sample terrain. |
| `81:B85B` | `07 8F 84` | encoded | `84:8F07` | `81:B85A` | Select landing. |
| `81:B862` | `EA 8E 84` | encoded | `84:8EEA` | `81:B861` | Advance landing. |
| `81:B870` | `07 8F 84` | encoded | `84:8F07` | `81:B86F` | Return to idle. |
| `81:B879` | `EA 8E 84` | encoded | `84:8EEA` | `81:B878` | Advance idle. |
| `81:B881` | `0F C0` | `81` | `81:C00F` | `81:B880` | Draw from the lever row. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:B78C

Action $02 from $81:B62E. D on Penguin, DBR $86, byte A and indexes, decimal mode off.

```asm
; Source    M   X   Instruction       Interpretation
81:B78C   8   8   LDX $03           ; Read the action substate as a byte displacement.
81:B78E   8   8   JMP ($B791,X)     ; Jump through one of six program-bank words. Each substate returns short to combat.
```

### 81:B79D

Select script five and compute the aim using integer positions. Coordinates use 8.8 subpixel velocities with positive Y upward.

```asm
; Source    M   X   Instruction       Interpretation
81:B79D   8   8   LDA #$02
81:B79F   8   8   STA $03           ; Advance to the marker wait.
81:B7A1   8   8   LDA #$05
81:B7A3   8   8   JSL $848F07       ; Load the same script as the ordinary jump.
81:B7A7   8   8   LDA #$40
81:B7A9   8   8   STA $1E           ; Subtract 64 from vertical speed on each integration.
81:B7AB   8   8   REP #$20
81:B7AD  16   8   LDA #$07DE
81:B7B0  16   8   STA $1C           ; Initial upward speed 2014.
81:B7B2  16   8   LDA $1E60         ; Use the requested maximum camera origin. The current camera X at $1E4D is not read here.
81:B7B5  16   8   CLC
81:B7B6  16   8   ADC #$0080
81:B7B9  16   8   CMP $05           ; Compare center against the boss integer X.
81:B7BB  16   8   BCC $81:B7C5      ; C clear means the boss lies strictly to the right.
81:B7BD  16   8   LDX #$40          ; Include equality here. X holds the facing mask even if the launch speed becomes negative.
81:B7BF  16   8   SEC
81:B7C0  16   8   SBC #$000A        ; Aim at center minus ten.
81:B7C3  16   8   BRA $81:B7CB
```

### 81:B7C5

Opposite side and common finish. Only the accumulator is wide.

```asm
; Source    M   X   Instruction       Interpretation
81:B7C5  16   8   LDX #$00          ; Clear the facing mask on the right side.
81:B7C7  16   8   CLC
81:B7C8  16   8   ADC #$000A        ; Aim at center plus ten.
81:B7CB  16   8   SEC
81:B7CC  16   8   SBC $05           ; Subtract the integer origin.
81:B7CE  16   8   ASL A
81:B7CF  16   8   ASL A
81:B7D0  16   8   ASL A
81:B7D1  16   8   STA $1A           ; Store eight times the difference, giving 32 movements to target.
81:B7D3  16   8   SEP #$20
81:B7D5   8   8   LDA #$40
81:B7D7   8   8   TRB $11           ; Replace only facing bit six.
81:B7D9   8   8   TXA
81:B7DA   8   8   TSB $11           ; A zero mask still leaves that bit cleared.
81:B7DC   8   8   LDA #$FF
81:B7DE   8   8   STA $2F           ; Set the airborne byte before any movement.
81:B7E0   8   8   RTS               ; Return M8/X8, low A $FF and N set.
```

### 81:B7E1

Advance through the windup. This state integrates immediately when the status byte becomes nonzero.

```asm
; Source    M   X   Instruction       Interpretation
81:B7E1   8   8   JSL $848EEA
81:B7E5   8   8   LDA $0F
81:B7E7   8   8   BEQ $81:B81B      ; Any nonzero marker admits motion, including $80.
81:B7E9   8   8   JSL $8281E8       ; Visit 32 subtracts 64 and moves upward by 1950 subpixels.
81:B7ED   8   8   LDA $1D
81:B7EF   8   8   BPL $81:B81B      ; Wait until the high byte of Y velocity is negative. Visit 62 retains +30.
81:B7F1   8   8   LDA #$04
81:B7F3   8   8   STA $03           ; Visit 63 follows a final move with −34.
81:B7F5   8   8   LDA #$09
81:B7F7   8   8   JSL $848F07       ; Start the hang script.
81:B7FB   8   8   LDA $11
81:B7FD   8   8   ASL A
81:B7FE   8   8   ASL A
81:B7FF   8   8   REP #$20
81:B801  16   8   LDA #$000A
81:B804  16   8   BCC $81:B809      ; Facing clear chooses +10. Facing set chooses −10.
81:B806  16   8   LDA #$FFF6
81:B809  16   8   CLC
81:B80A  16   8   ADC #$0080
81:B80D  16   8   CLC
81:B80E  16   8   ADC $1E60
81:B811  16   8   STA $05           ; Snap integer X using the current $1E60, retaining the actor fraction.
81:B813  16   8   STZ $1C           ; Zero both speeds.
81:B815  16   8   STZ $1A
81:B817  16   8   SEP #$20
81:B819   8   8   STZ $34           ; Clear the hold timer.
81:B81B   8   8   RTS
```

### 81:B81C

Countdown after the single request.

```asm
; Source    M   X   Instruction       Interpretation
81:B81C   8   8   LDA $34
81:B81E   8   8   BEQ $81:B82F      ; While zero, poll the script below.
81:B820   8   8   DEC $34           ; Visit 88 is the first decrement.
81:B822   8   8   BNE $81:B841
81:B824   8   8   LDA #$06
81:B826   8   8   STA $03           ; Set the falling state at zero. Gravity waits until the next dispatch.
81:B828   8   8   LDA #$07
81:B82A   8   8   JSL $848F07       ; Select script seven.
81:B82E   8   8   RTS
```

### 81:B82F

Signal the child when the script reaches bit seven.

```asm
; Source    M   X   Instruction       Interpretation
81:B82F   8   8   JSL $848EEA
81:B833   8   8   LDA $0F
81:B835   8   8   BPL $81:B841      ; Wait through visit 86.
81:B837   8   8   LDA #$1E
81:B839   8   8   STA $34           ; Load 30 on visit 87.
81:B83B   8   8   LDY #$1B
81:B83D   8   8   LDA #$01
81:B83F   8   8   STA ($0C),Y       ; Store one at +$1B through the low-WRAM pointer in +$0C. No link validity check.
81:B841   8   8   RTS
```

### 81:B842

The fall has no local terminal-speed comparison.

```asm
; Source    M   X   Instruction       Interpretation
81:B842   8   8   JSL $848EEA
81:B846   8   8   JSL $8281E8       ; Continue with acceleration 64 from rest.
81:B84A   8   8   JSL $8491BE       ; Resolve terrain after integration.
81:B84E   8   8   LDA $2B
81:B850   8   8   AND #$04
81:B852   8   8   BEQ $81:B860      ; Check bit two of the resulting contact flags.
81:B854   8   8   LDA #$08
81:B856   8   8   STA $03           ; Advance to landing.
81:B858   8   8   LDA #$08
81:B85A   8   8   JSL $848F07       ; Load script eight.
81:B85E   8   8   STZ $2F           ; Clear the airborne flag. The tested vertical velocity stays at −1984.
81:B860   8   8   RTS
```

### 81:B861

Wait for the landing marker.

```asm
; Source    M   X   Instruction       Interpretation
81:B861   8   8   JSL $848EEA
81:B865   8   8   LDA $0F
81:B867   8   8   BPL $81:B877      ; Twelve visits after landing the sign bit becomes set.
81:B869   8   8   LDA #$0A
81:B86B   8   8   STA $03           ; Enter final recovery.
81:B86D   8   8   LDA #$00
81:B86F   8   8   JSL $848F07
81:B873   8   8   LDA #$1E
81:B875   8   8   STA $34           ; Store 30 at visit 160.
81:B877   8   8   RTS
```

### 81:B878

Final recovery.

```asm
; Source    M   X   Instruction       Interpretation
81:B878   8   8   JSL $848EEA
81:B87C   8   8   DEC $34           ; Predecrement once per visit.
81:B87E   8   8   BNE $81:B883
81:B880   8   8   JSR $C00F         ; Re-enter the selector on 190.
81:B883   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-chill-penguin.md`
- `docs/parity/native-code/x1/x1-shared-81b536.md`
- `docs/parity/native-code/x1/x1-pool-f336-12.md`
- `tools/parity/test_x1_boss_victory.py`
- `tools/parity/test_x1_bank81_actors.py`
- `docs/parity/penguin-fight/README.md`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/ChillPenguin.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `tools/parity/test_x1_penguin_actions.py`

## Open questions

- The stage 08 case starts at X 7888 and targets 7818. In stage 0A the test moves the boss to the exact center word 1664 with fraction 48/256. The facing bit is set but the horizontal speed is −80/256 and the target is 1654. The linked slot receives one at $1643 even though the test omits its subsequent scan.
- XSharp b92b4c05 calls Sprite.FaceToScreenCenter or Sprite.FaceToPlayer, which delegate to Entity.GetHorizontalDirection and compare full X values. The original uses only integer words. Test cases where the target is fractionally left within the same integer pixel. The C# branch is a source comparison. No managed facing call was executed.
- The controlled boss scans use the original foreground for stages 08 and 0A, supplied camera limits, initial fractions, resource keys and player coordinates. Only the first boss slot advances. Four successful ice requests at visits 245, 300, 355 and 410 precede the draw at 535. The test supplies the generator state for that draw. Action visit one is the next boss dispatch. The other actors, device work, live inputs and console timing remain outside this comparison.
