# X1 — Action $1C gates animation during boss-door travel

X1 USA 1.0. $81:8B44 maps to headerless file offset $008B44. The item calls $84:9FC9 at $81:E78C. It saves the old action when changing to $1C, retaining the step and current script. Item +$01 becomes 6 and $81:E79C sets player VX to $0074. The player dispatch only checks one byte and may tick the animation. The later door visit exchanges D, calls $82:823E at $81:E7B3, restores D and compares the old camera left word with $1E60. This comparison includes movement on the equality visit. Terrain and camera follow both visits. $81:829C loads the action byte at +$02. The JMP at $81:829E reads a program-bank word without pushing a new address. D=$0BA8, DBR=$86, PBR=$81, M8, X8 and binary arithmetic. The player phase owns the RTS frame. Both widths are 8 on return. A, X, Y and arithmetic flags are scratch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$2F | 1 | Zero permits the animation tick. Tested separately from the item phase and velocity. | `81:8B44`, `81:8B46` |
| Player direct page $0BA8 | +$13 | 1 | Frame delay decremented only on the zero path through the animation service. | `81:8B48` |
| Player direct page $0BA8 | +$14 | 2 | Existing frame cursor. The action never chooses a replacement script directly. | `81:8B48` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82BD` | `44 8B` | `81` | `81:8B44` | `81:829E` | Player action $1C. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:829E

Link action $1C in the shared indexed jump.

```asm
; Source    M   X   Instruction       Interpretation
81:829E   8   8   JMP ($82A1,X)     ; For X=$1C the jump reads the word at $81:82BD.
```

### 81:8B44

Use the existing script only when +$2F is zero.

```asm
; Source    M   X   Instruction       Interpretation
81:8B44   8   8   LDA $2F           ; Load the full byte and set N/Z. X still contains the action displacement.
81:8B46   8   8   BNE $81:8B43      ; Any nonzero value returns through the previous RTS at $81:8B43. That byte belongs to x1-service-8196dc.
81:8B48   8   8   JSL $848EEA       ; Tick the current script. No selector reload or call to a movement helper.
81:8B4C   8   8   RTS               ; Return. The door item advances X after the player phase.
```

## Sources

- `docs/parity/native-code/x1/x1-player-states.md`
- `tools/parity/test_x1_door_player.py`
- `XSharp/Engine/Entities/Player.cs`
- `docs/parity/native-code/x1/x1-boss-door.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `tools/parity/test_x1_stage_admission.py`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`

## Open questions

- In test_x1_door_player the stage 01 checkpoint 2 entry runs the READY setup with presentation hooks, then selected player, item, terrain and camera passes on the native foreground. Placement 64 at $85:87A3 supplies item $07/$80 at (7416,679) in slot $1658. Hold Right from t32. At t104 X=7398+104/256 and Y=687, action $04 step 2 becomes $18 step 2. The animation holds at cursor $A3B0, delay 2. Opening requests a command at t146 and restores $04 step 2 at t156. This probe ends before $84:9FBF. No result of the cartridge access or uninterrupted transition to $1C is inferred.
- Independent control at $81:E78C seeds a different walking slot at (7404,687), step 2 with VX=376 and script 2, the item at $1628, saved VX, locks and CP2 camera. +$2F values 1, 8, $80 and $FF keep delay 4. Zero produces delay 3. In all five cases X is unchanged after the player and advances by 116 subpixels in the item pass. In the zero-gate run the camera reaches 7424 at the end of traversal visit 117. Visit 118 integrates once more, ending X=1909112 subpixels and selecting $1E. Closing visit 84 restores VX=376 and clears the item and player action.
- BossDoor.SetCrossingSpeed sets DoorMotion and Player places the crossing player in its own physics pass. For this X1 door compare positions before the item and at camera sampling, since the actor ordering differs. A matching travel endpoint would still leave the intermediate samples unverified. No managed run, emulator timing, horizontal gate or X2/X3 transfer is claimed.
