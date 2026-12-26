# X2 — Unchanged cursor redraws assigned controls but the final row can simply wait

Entry `$00:EBF7` at file offset `$006BF7` in the unheadered image. With D=0, DBR=$06 and M8/X8, the unchanged branch at $00:EB0E selects one of eight row addresses. Rows zero through five enter the binding editor. Both an idle visit at $EB8D and a completed assignment at $EBF3 reach $EBF7, which redraws all six labels before one yield. Row six uses its existing option-specific handler. Row seven has a separate confirm predicate. Without confirmation it reaches $00:EC63 (file $006C63) and waits once without refreshing the six labels.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7E | $FF80 | 1 | Cursor row doubled to index the table. | `00:EB54`, `00:EB58`, `00:EB5A` |
| D | $AC | 2 | Rising input word. The exit test accepts mask $5080. | `00:EC48`, `00:EC4A`, `00:EC4E`, `00:EC50` |
| D | $A5 | 1 | The assignment redraw appends six rows before the wait. | `00:EBF7`, `00:EBFA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:EB5D` | `6D EB` | `00` | `00:EB6D` | `00:EB5A` | Binding editor row 0. |
| `00:EB5F` | `6D EB` | `00` | `00:EB6D` | `00:EB5A` | Binding editor row 1. |
| `00:EB61` | `6D EB` | `00` | `00:EB6D` | `00:EB5A` | Binding editor row 2. |
| `00:EB63` | `6D EB` | `00` | `00:EB6D` | `00:EB5A` | Binding editor row 3. |
| `00:EB65` | `6D EB` | `00` | `00:EB6D` | `00:EB5A` | Binding editor row 4. |
| `00:EB67` | `6D EB` | `00` | `00:EB6D` | `00:EB5A` | Binding editor row 5. |
| `00:EB69` | `00 EC` | `00` | `00:EC00` | `00:EB5A` | Option toggle. |
| `00:EB6B` | `48 EC` | `00` | `00:EC48` | `00:EB5A` | Exit row. |
| `00:EBF8` | `69 EC` | `00` | `00:EC69` | `00:EBF7` | Append all six binding labels even after an idle visit. |
| `00:EBFB` | `5F 81` | `00` | `00:815F` | `00:EBFA` | Wait after the six rows. |
| `00:EBFE` | `B8 EA` | `00` | `00:EAB8` | `00:EBFD` | Take a new cursor snapshot. |
| `00:EC64` | `5F 81` | `00` | `00:815F` | `00:EC63` | Yield once without a binding redraw. |
| `00:EC67` | `B8 EA` | `00` | `00:EAB8` | `00:EC66` | Return to the options loop. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:EB54

Existing unchanged-row dispatch reused to bind the redraw and idle targets.

```asm
; Source    M   X   Instruction       Interpretation
00:EB54   8   8   LDA $7EFF80
00:EB58   8   8   ASL A             ; Double row to obtain a byte offset.
00:EB59   8   8   TAX
00:EB5A   8   8   JMP ($EB5D,X)     ; Read one of eight short pointers.
```

### 00:EBF7

Common assignment redraw.

```asm
; Source    M   X   Instruction       Interpretation
00:EBF7   8   8   JSR $EC69         ; Append all six binding labels even after an idle visit.
00:EBFA   8   8   JSR $815F         ; Wait after the six rows.
00:EBFD   8   8   JMP $EAB8         ; Take a new cursor snapshot.
```

### 00:EC48

Retain the preceding confirmation tests.

```asm
; Source    M   X   Instruction       Interpretation
00:EC48   8   8   LDA $AD
00:EC4A   8   8   AND #$50          ; Start or Y in the high byte.
00:EC4C   8   8   BNE $00:EC54      ; Either enters the existing confirmation sequence.
00:EC4E   8   8   LDA $AC
00:EC50   8   8   AND #$80          ; A in the low byte.
00:EC52   8   8   BEQ $00:EC63      ; No confirmation goes to the simple wait.
```

### 00:EC63

Final row without confirmation.

```asm
; Source    M   X   Instruction       Interpretation
00:EC63   8   8   JSR $815F         ; Yield once without a binding redraw.
00:EC66   8   8   JMP $EAB8         ; Return to the options loop.
```

## Sources

- `docs/parity/native-code/x2/x2-shared-00e56b.md`
- `docs/parity/native-code/x2/x2-shared-0084f5.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `tools/parity/test_x2_bank00_high.py`
- `tools/parity/test_x2_scene_services.py`
- `XSharp/Engine/GamepadSettings.cs`
- `XSharp/Engine/PauseSettings.cs`
- `XSharp/Engine/PauseEquipmentMenu.cs`
- `XSharp/Engine/Input/JoystickInputMapper.cs`
- `XSharp.Tests/GamepadSettingsTests.cs`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `tools/parity/test_x2_bank00_options.py`

## Open questions

- An idle visit to row zero and a conflict swap between the first two masks both publish 96 bytes and wait once. The idle final row publishes zero bytes. The exit test runs through the actual options setup and injects row seven on the last brightness wait. Each of the three tested confirmation masks causes ($F6,4), then ($F1,0), restores the original stack, D and saved C/V and reaches $8619.
- The existing edit and command tests cover assignment choice and the row-six argument. The new regression connects those boundaries to the redraw and wait paths. In PauseSettings the host handles Start before individual row actions. Here the confirm predicate is specific to the exit row and the other actions have separate paths. No equivalence of navigation or storage is implied.
