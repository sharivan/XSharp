# X1 — Action $30 latches the held player between grip requests

X1 USA 1.0. $81:8F41 maps to headerless file offset $008F41. Two actors request this action after the player has run. $83:D4FE in the $32 grip and $83:ED88 in the $67 grip both call $84:A061. The helper sets player +$02, +$30 and +$6E to $30, clears +$03 and leaves the displayed script untouched. Actor motion and marker-dependent attachment remain separate. The next player visit initializes the pose only when that latch is clear. $81:829C loads the action byte at +$02. The JMP at $81:829E reads a program-bank word without pushing a new address. D=$0BA8, DBR=$86, PBR=$81, M8, X8 and binary arithmetic. The player phase owns the RTS frame. Both widths are 8 on return. A, X, Y and arithmetic flags are scratch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$03 | 1 | Zero requests initialization. All nonzero values hold the current pose. | `81:8F41`, `81:8F45` |
| Player direct page $0BA8 | +$0F | 1 | First pose marker set indirectly by $84:8F07. Separate from the captor marker. | `81:8F49` |
| Player direct page $0BA8 | +$13 | 1 | Initial delay 8. Never decremented here. | `81:8F49` |
| Player direct page $0BA8 | +$14 | 2 | Cursor $CFC8 for both tested groups. | `81:8F49` |
| Player direct page $0BA8 | +$16 | 1 | Group inherited from $81:95AA when the recoil state reaches the saved floor. | `81:8F49` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82D1` | `41 8F` | `81` | `81:8F41` | `81:829E` | Player action $30. |
| `81:82CF` | `86 8E` | `81` | `81:8E86` | `81:829E` | Preceding action $2E. Its step 2 chooses the player group in x1-service-819588. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:829E

Link action $30 in the shared indexed jump.

```asm
; Source    M   X   Instruction       Interpretation
81:829E   8   8   JMP ($82A1,X)     ; For X=$30 the jump reads the word at $81:82D1.
```

### 81:8F41

Latch selector 2 once per request without advancing it.

```asm
; Source    M   X   Instruction       Interpretation
81:8F41   8   8   LDX $03           ; Byte X and N/Z come from the substate, independently of the actor marker.
81:8F43   8   8   BNE $81:8F4D      ; Nonzero returns immediately. No script tick even after the final grip request.
81:8F45   8   8   INC $03           ; Mark this entry consumed. A later actor visit may reset it in the same update.
81:8F47   8   8   LDA #$02          ; Choose the held pose of the existing group.
81:8F49   8   8   JSL $848F07       ; Initialize the first script record at $CFC8, delay 8 and marker $80.
81:8F4D   8   8   RTS               ; Return without calling $84:8EEA.
```

## Sources

- `docs/parity/native-code/x1/x1-player-states.md`
- `tools/parity/test_x1_rescue_poses.py`
- `XSharp/Engine/Entities/Player.cs`
- `docs/parity/native-code/x1/x1-actor-scrap-robo.md`
- `docs/parity/native-code/x1/x1-shared-84a026.md`
- `docs/parity/native-code/x1/x1-service-819588.md`
- `XSharp.Enemies.X1/Enemies/Functional/IntroPlayerControl.cs`
- `tools/parity/test_x1_bank03.py`
- `tools/parity/test_x1_bank83_riders.py`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorEncounter.cs`

## Open questions

- test_x1_rescue_poses supplies the terminal recoil marker, previous floor contact and actor positions. It does not replay the earlier hit. $81:95AA chooses $66 or $A4 from bit 0 of $1F99. The two controls supply different bit values. Both initialize the same pose record. The captor alone adjusts the attached position.
- Center actor $32 at X=544 with the player at X=512. Starting after $83:D48C selects its grip, visits 14..19 bear marker $40 and 20..25 bear $42. All twelve request the latch. Player visits 15..26 install the pose. $C2 on visit 26 selects the window because BIT at $83:D4CC sets N as well as V. Actor $67 requests on visits 136..147 of its independent $16 sequence. Player visits 137..148 initialize selector 2. It holds through visit 182, when $84:A026 selects $3C without changing the two lock bytes.
- IntroArmorEncounter advances capture before the combat step and requests Grip for step 6 images 33 or 32. IntroPlayerControl.AdvanceCapture loads the pose once per request, consistent with the interrupted latch. The same player routine serves the separate fortress actor $67. This does not establish that its caller shares the managed Intro path. Full hit-to-grip timing, presentation, and related actors on X2 and X3 remain outside this control.
