# X1 — Stage 01 successive segment carries and an unlinked flat support test

X1 USA v1.0, $82:C648 at headerless file offset $014648. A single enemy sweep can move X several times. With the player 16 pixels above the first follower, offset 14 to the right, the horizontal encounter carries X twice on visit 116. Offset 15 leaves only follower two. In the vertical encounter the same change replaces six carries with a one-pixel side correction. All use the curved test at $82:C533. The adjacent $82:C648 has a different width of support, writes the player contact word alone and shares the earlier RTS. Its caller is unknown. The flat cases enter it directly with the neighboring code’s word widths.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$05 | 2 | Object integer X. | `82:C648` |
| Actor direct page | +$08 | 2 | Object integer Y, used in both unsigned comparisons and as the flat support plane. | `82:C665`, `82:C670` |
| Actor direct page | +$2C | 2 | Only the curved path sets bit two. The caller tests the low byte after advancing the history. | `82:C643`, `82:C3EA` |
| Low WRAM | $0000 | 2 | Flat foot scratch. The horizontal rejection does not write here. | `82:C662`, `82:C66B`, `82:C672` |
| Low WRAM | $000A | 2 | Computed surface used only in the curved path. | `82:C633` |
| Low WRAM | $000E | 2 | Additional foot reach supplied to the direct call. | `82:C65F` |
| Low WRAM | $0BAD | 2 | Player integer X. The flat block only reads it. | `82:C64B` |
| Low WRAM | $0BB0 | 2 | Player integer Y at the current follower’s turn. | `82:C63A`, `82:C657`, `82:C67A` |
| Low WRAM | $0BD4 | 2 | Shared contact word. TSB preserves other contacts and the high byte. | `82:C640`, `82:C680` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:C3E5` | `33 C5` | `82` | `82:C533` | `82:C3E4` | Curved contact before motion. |
| `82:C3E8` | `B9 C6` | `82` | `82:C6B9` | `82:C3E7` | Apply the delayed position. |
| `82:C3EF` | `0E C7 82` | encoded | `82:C70E` | `82:C3EE` | Player displacement on local support. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:C3E0

Actual $24 follower path after testing its old position against the player. D is the current follower, DBR $86 and C reports rectangle overlap.

```asm
; Source    M   X   Instruction       Interpretation
82:C3E0   8  16   SEP #$10
82:C3E2   8   8   BCC $82:C3E7      ; A miss still advances the history sample.
82:C3E4   8   8   JSR $C533         ; The encoded target is the curved resolver. This call never falls through to $C648.
82:C3E7   8   8   JSR $C6B9         ; Replace the old position from the head history.
82:C3EA   8   8   LDA $2C           ; Each follower checks its own low byte. A previous follower may already have set player contact bit two.
82:C3EC   8   8   BEQ $82:C3F2
82:C3EE   8   8   JSL $82C70E       ; Add this sample’s displacement to the current player coordinates. The next follower receives the result.
```

### 82:C633

Curved support and common exit. The final RTS ends the ordinary path immediately before $C648.

```asm
; Source    M   X   Instruction       Interpretation
82:C633  16  16   LDA $000A         ; Use the curved surface computed at $C612.
82:C636  16  16   SEC
82:C637  16  16   SBC #$000F
82:C63A  16  16   STA $0BB0         ; Write surface Y minus 15 before reading the next history coordinates.
82:C63D  16  16   LDA #$0004
82:C640  16  16   TSB $0BD4         ; Set the shared player flag.
82:C643  16  16   TSB $2C           ; Only the curved sequence also marks the current object for transport.
82:C645  16  16   SEP #$30          ; All four exits from $C648 also reach this width reset. It truncates X and Y and preserves A including its hidden high byte.
82:C647   8   8   RTS               ; Return short. There is no fall-through edge into $C648.
```

### 82:C648

Isolated entry. Assume D on an object, DBR $86, M16/X16, binary arithmetic and no coordinate wrap unless stated. The first SEC makes incoming C immaterial.

```asm
; Source    M   X   Instruction       Interpretation
82:C648  16  16   LDA $05           ; Read object X. No HP, movement or overlap gate here.
82:C64A  16  16   SEC
82:C64B  16  16   SBC $0BAD         ; Subtract player X.
82:C64E  16  16   CLC
82:C64F  16  16   ADC #$0017
82:C652  16  16   CMP #$002E        ; Compare object X minus player X plus 23 as an unsigned word with 46.
82:C655  16  16   BCS $82:C645      ; Accept player minus object X from −22 to +23 inclusive. Outside this range C is set, and the foot scratch remains untouched.
```

### 82:C657

The caller would need to establish the word at $000E. The ordinary curved path sets zero or four at $C5EC depending on the low byte of $0BD7.

```asm
; Source    M   X   Instruction       Interpretation
82:C657  16  16   LDA $0BB0
82:C65A  16  16   CLC
82:C65B  16  16   ADC #$0010        ; Start with player Y plus 16.
82:C65E  16  16   CLC
82:C65F  16  16   ADC $000E         ; Add the supplied reach without incoming carry.
82:C662  16  16   STA $0000         ; Store the test foot even on subsequent rejection.
82:C665  16  16   LDA $08
82:C667  16  16   CLC
82:C668  16  16   ADC #$0010
82:C66B  16  16   CMP $0000
82:C66E  16  16   BCC $82:C645      ; Foot greater than object Y plus 16 returns with C clear.
82:C670  16  16   LDA $08
82:C672  16  16   CMP $0000
82:C675  16  16   BCS $82:C645      ; Foot less than or equal to object Y returns with C set. Exact equality therefore fails. Both comparisons use wrapped unsigned words.
```

### 82:C677

Flat acceptance covers foot offsets one through 16. X and Y here denote world coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:C677  16  16   ADC #$FFF1        ; The preceding BCS fell through, leaving C clear. Adding $FFF1 subtracts 15.
82:C67A  16  16   STA $0BB0         ; Write player Y relative to the object center.
82:C67D  16  16   LDA #$0004
82:C680  16  16   TSB $0BD4         ; A stays four. Z indicates that player bit two was clear before this TSB. C survives from ADC and is clear for object Y below 15.
82:C683  16  16   BRA $82:C645      ; The branch skips the local TSB at $C643. A pre-existing local flag survives unchanged.
```

## Sources

- `docs/parity/native-code/x1/x1-event-14.md`
- `docs/parity/native-code/x1/x1-shared-82c533.md`
- `docs/parity/native-code/x1/x1-shared-82c7ce.md`
- `tools/parity/test_x1_terminal_segment.py`
- `tools/parity/test_x1_control_transfers.py`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/IO/JsonLevelLoader.cs`
- `XSharp/Engine/Demos/X1PlacementState.cs`
- `tools/parity/test_x1_segment_support.py`

## Open questions

- The short word $C648 is absent from bank $82. The preceding RTS, the three backward conditional branches and the final BRA support this isolated decode. No path into it is established. Another bank, computed address or different index width remains possible.
- The marker tests use the camera and object set from test_x1_terminal_segment. Visit 116 follows 115 controlled sweeps and runs the enemy pass with supplied player coordinates. At marker 46, position (6050,1158) moves through (6048,1151) to (6047,1151). One pixel farther right ends at (6050,1149). At marker 52, (6414,756) ends at (6414,739) whereas (6415,756) reaches (6416,756). These are separate initial conditions. Player motion, scene timing and normal traversal remain open.
- XSharp b92b4c05 retains both type 2 $14 rows in events/native.json. The package check finds no entity origin at either marker and finds the four nearby $15 splitters. In MMXCoreLoader.LoadEventsToEngine the type 2 switch has no $14 case. In LevelEntityLoader the native pass reaches eventId minus $15, giving −1 and continuing. JsonLevelLoader’s stage 01 native display checks use type 1. X1PlacementState.ConsumedEnemies selects type 3. This source and package check identifies no $14 constructor through those paths. No managed gameplay run or check of alternative scripted creation is included.
