# X1 — Chill Penguin slide setup, collision switch and rebounds

X1 USA v1.0, $81:B891 at headerless file offset $00B891. The first action visit saves speed ±1536/256, disables ordinary recoil and forces the collision response to zero. The contact pointer changes on visit 51. The first displacement on 52 uses reduced speed 1520/256. A terrain hit reverses the stored speed and facing after the move. The zero-speed visit 147 restores the ordinary response, then 148 draws an attack with 29 still on the clock.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Penguin direct page | +$03 | 1 | Slide substate offset. | `81:B884`, `81:B893`, `81:B8CE`, `81:B912` |
| Penguin direct page | +$0F | 1 | Low marker bits admit the next state. | `81:B8C6` |
| Penguin direct page | +$11 | 1 | Facing bit six, toggled on rebound. | `81:B8A9`, `81:B8DB`, `81:B90D` |
| Penguin direct page | +$1A | 2 | Signed VX in subpixels. | `81:B8B7`, `81:B8F1`, `81:B905` |
| Penguin direct page | +$1C | 2 | Vertical speed. | `81:B8B9` |
| Penguin direct page | +$1E | 1 | Vertical acceleration. | `81:B8A7` |
| Penguin direct page | +$1F | 1 | Magnitude of horizontal deceleration. | `81:B8A5` |
| Penguin direct page | +$2B | 1 | Side bits zero and one. | `81:B8F7` |
| Penguin direct page | +$2F | 1 | Cleared during preparation. | `81:B8A1` |
| Penguin direct page | +$34 | 1 | Recovery countdown. | `81:B920`, `81:B929` |
| Penguin direct page | +$38 | 1 | Ordinary recoil permission. | `81:B895`, `81:B91C` |
| Penguin direct page | +$39 | 1 | Force collision response zero while active. | `81:B8BF`, `81:B922` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:B889` | `91 B8` | `81` | `81:B891` | `81:B886` | Offset $00. Choose velocity. |
| `81:B88B` | `C2 B8` | `81` | `81:B8C2` | `81:B886` | Offset $02. Wait for a low marker. |
| `81:B88D` | `D7 B8` | `81` | `81:B8D7` | `81:B886` | Offset $04. Move and test walls. |
| `81:B88F` | `25 B9` | `81` | `81:B925` | `81:B886` | Offset $06. Immediate draw in the ordinary case. |
| `81:B898` | `9B AC 84` | encoded | `84:AC9B` | `81:B897` | Face player. |
| `81:B89E` | `07 8F 84` | encoded | `84:8F07` | `81:B89D` | Select windup. |
| `81:B8C3` | `EA 8E 84` | encoded | `84:8EEA` | `81:B8C2` | Advance the script. |
| `81:B8D3` | `A2 88 80` | encoded | `80:88A2` | `81:B8D2` | External command boundary. |
| `81:B8D8` | `EA 8E 84` | encoded | `84:8EEA` | `81:B8D7` | Continue stepping. |
| `81:B8E2` | `95 81 82` | encoded | `82:8195` | `81:B8E1` | Facing clear. |
| `81:B8E8` | `74 81 82` | encoded | `82:8174` | `81:B8E7` | Facing set. |
| `81:B8EC` | `BE 91 84` | encoded | `84:91BE` | `81:B8EB` | Resolve arena collision. |
| `81:B917` | `07 8F 84` | encoded | `84:8F07` | `81:B916` | Reset to idle. |
| `81:B926` | `EA 8E 84` | encoded | `84:8EEA` | `81:B925` | Step idle. |
| `81:B92E` | `0F C0` | `81` | `81:C00F` | `81:B92D` | Draw from the slide row. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:B884

Action $04 from $81:B62E. M8/X8, DBR $86, D on the boss and decimal mode off.

```asm
; Source    M   X   Instruction       Interpretation
81:B884   8   8   LDX $03           ; Read an even byte offset.
81:B886   8   8   JMP ($B889,X)     ; Tail dispatch in program bank $81. RTS returns to combat.
```

### 81:B891

Preparation. The sign of the slide follows the integer comparison in the facing helper.

```asm
; Source    M   X   Instruction       Interpretation
81:B891   8   8   LDA #$02
81:B893   8   8   STA $03           ; Select the wait state.
81:B895   8   8   STZ $38           ; Disable the ordinary recoil override.
81:B897   8   8   JSL $84AC9B       ; Set facing bit six if player integer X is at least boss integer X.
81:B89B   8   8   LDA #$02
81:B89D   8   8   JSL $848F07       ; Start script two.
81:B8A1   8   8   STZ $2F           ; Clear the airborne byte.
81:B8A3   8   8   LDA #$10
81:B8A5   8   8   STA $1F           ; Horizontal speed loss per motion step is 16.
81:B8A7   8   8   STZ $1E           ; No vertical acceleration.
81:B8A9   8   8   LDA $11
81:B8AB   8   8   ASL A
81:B8AC   8   8   ASL A             ; Facing bit six is now C. REP and LDA preserve it.
81:B8AD   8   8   REP #$20
81:B8AF  16   8   LDA #$0600
81:B8B2  16   8   BCS $81:B8B7      ; Take +1536 when C is set, otherwise −1536.
81:B8B4  16   8   LDA #$FA00
81:B8B7  16   8   STA $1A
81:B8B9  16   8   STZ $1C           ; Clear both vertical speed bytes.
81:B8BB  16   8   SEP #$20
81:B8BD   8   8   LDA #$01
81:B8BF   8   8   STA $39           ; Set the gate that overrides +$28 in the caller. RTS leaves low A one.
81:B8C1   8   8   RTS
```

### 81:B8C2

Wait for a low marker after stepping the script.

```asm
; Source    M   X   Instruction       Interpretation
81:B8C2   8   8   JSL $848EEA
81:B8C6   8   8   LDA $0F
81:B8C8   8   8   AND #$7F
81:B8CA   8   8   BEQ $81:B8D6      ; Ignore bit seven. Low bits first become nonzero at visit 51.
81:B8CC   8   8   LDA #$04
81:B8CE   8   8   STA $03           ; Set substate four. The caller already uses the slide contact record at this visit.
81:B8D0   8   8   LDA #$49
81:B8D2   8   8   JSL $8088A2       ; External command request. No integration here.
81:B8D6   8   8   RTS
```

### 81:B8D7

Motion with facing clear.

```asm
; Source    M   X   Instruction       Interpretation
81:B8D7   8   8   JSL $848EEA       ; Advance the same script.
81:B8DB   8   8   LDA $11
81:B8DD   8   8   ASL A
81:B8DE   8   8   ASL A
81:B8DF   8   8   BCS $81:B8E7      ; Select integration from facing bit six, independent of the stored speed sign.
81:B8E1   8   8   JSL $828195       ; Add +$1F to signed VX before moving left.
81:B8E5   8   8   BRA $81:B8EB      ; Both directions then resolve terrain.
```

### 81:B8E7

Motion with facing set, common terrain check and rebound.

```asm
; Source    M   X   Instruction       Interpretation
81:B8E7   8   8   JSL $828174       ; Subtract +$1F from signed VX before moving right.
81:B8EB   8   8   JSL $8491BE       ; Apply the arena contact result before inspecting speed.
81:B8EF   8   8   REP #$20
81:B8F1  16   8   LDA $1A           ; Read the whole speed word.
81:B8F3  16   8   SEP #$20
81:B8F5   8   8   BEQ $81:B910      ; SEP preserves Z from the word load. Zero takes priority over wall flags.
81:B8F7   8   8   LDA $2B
81:B8F9   8   8   AND #$03
81:B8FB   8   8   BEQ $81:B924      ; Return directly on no side hit.
81:B8FD   8   8   REP #$20
81:B8FF  16   8   LDA $1A
81:B901  16   8   EOR #$FFFF
81:B904  16   8   INC A
81:B905  16   8   STA $1A           ; Negate the already reduced VX.
81:B907  16   8   SEP #$20
81:B909   8   8   LDA $11
81:B90B   8   8   EOR #$40
81:B90D   8   8   STA $11           ; Toggle bit six for the next integration.
81:B90F   8   8   RTS
```

### 81:B910

Stopped slide.

```asm
; Source    M   X   Instruction       Interpretation
81:B910   8   8   LDA #$06
81:B912   8   8   STA $03           ; Select final recovery.
81:B914   8   8   LDA #$00
81:B916   8   8   JSL $848F07       ; Request idle immediately.
81:B91A   8   8   LDA #$01
81:B91C   8   8   STA $38           ; Allow ordinary recoil.
81:B91E   8   8   LDA #$1E
81:B920   8   8   STA $34           ; Initialize 30.
81:B922   8   8   STZ $39           ; The next response write on this same boss pass may now survive.
81:B924   8   8   RTS
```

### 81:B925

Recovery. The exceptional branch is on zero.

```asm
; Source    M   X   Instruction       Interpretation
81:B925   8   8   JSL $848EEA
81:B929   8   8   DEC $34           ; Decrement once.
81:B92B   8   8   BEQ $81:B930      ; With an input of one only, skip the draw. The following visit wraps zero to 255.
81:B92D   8   8   JSR $C00F         ; In the measured runs 30 becomes 29 here and the boss draws immediately.
81:B930   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-chill-penguin.md`
- `docs/parity/native-code/x1/x1-shared-81b536.md`
- `docs/parity/native-code/x1/x1-pool-f793-06.md`
- `tools/parity/test_x1_boss_victory.py`
- `tools/parity/test_x1_bank81_actors.py`
- `docs/parity/penguin-fight/README.md`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/ChillPenguin.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `tools/parity/test_x1_penguin_actions.py`

## Open questions

- Stage 08 reaches relative X 30 + 128/256 at visit 89 with post-bounce VX +928. The centered stage 0A control reaches relative X 225 + 80/256 on visit 70 with VX −1232. The control supplies player X equal to the boss integer X with the player fraction zero and boss fraction 48/256. It launches right. The world position of a naturally reached draw can differ.
- XSharp b92b4c05 calls Sprite.FaceToScreenCenter or Sprite.FaceToPlayer, which delegate to Entity.GetHorizontalDirection and compare full X values. The original uses only integer words. Test cases where the target is fractionally left within the same integer pixel. The C# branch is a source comparison. No managed facing call was executed.
- The controlled boss scans use the original foreground for stages 08 and 0A, supplied camera limits, initial fractions, resource keys and player coordinates. Only the first boss slot advances. Four successful ice requests at visits 245, 300, 355 and 410 precede the draw at 535. The test supplies the generator state for that draw. Action visit one is the next boss dispatch. The other actors, device work, live inputs and console timing remain outside this comparison.
