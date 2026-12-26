# X2 — Four cursor positions insert six scheduler waits before label publication

Entry `$00:ED85` at file offset `$006D85` in the unheadered image. At initialization and after a cursor change the options UI calls this service with D=0, DBR=$06 and byte registers. The row at $7E:FF80 selects either an immediate return or two triplets. Rows zero and five use template bases $1A and $1D. Row six uses $17 and $20. Row seven uses $17 and $1D. The first triplet returns to the row-specific handler. A tail jump enters the second triplet with the original return address. Each template is followed by a scheduler wait.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7E | $FF80 | 1 | Current row selects the pair of triplets. | `00:ED85`, `00:ED89`, `00:ED8D`, `00:ED91`, `00:ED95` |
| D | $A5 | 1 | Short queue end after each template. | `00:EDBE`, `00:EDC1` |
| Task stack | S | 2 | The template and descending count remain saved through the wait. | `00:EDBC`, `00:EDBD`, `00:EDC1`, `00:EDC4`, `00:EDC5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:ED9D` | `B8 ED` | `00` | `00:EDB8` | `00:ED9C` | Append and wait for the three selectors from $1A. |
| `00:EDA2` | `B8 ED` | `00` | `00:EDB8` | `00:EDA1` | Tail into the triplet at $1D. |
| `00:EDA7` | `B8 ED` | `00` | `00:EDB8` | `00:EDA6` | Append and wait for the three selectors from $17. |
| `00:EDAC` | `B8 ED` | `00` | `00:EDB8` | `00:EDAB` | Tail into the triplet at $20. |
| `00:EDB1` | `B8 ED` | `00` | `00:EDB8` | `00:EDB0` | Append and wait for the three selectors from $17. |
| `00:EDB6` | `B8 ED` | `00` | `00:EDB8` | `00:EDB5` | Tail into the triplet at $1D. |
| `00:EDBF` | `69 86` | `00` | `00:8669` | `00:EDBE` | Append the selected template. |
| `00:EDC2` | `5F 81` | `00` | `00:815F` | `00:EDC1` | Yield before advancing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:ED85

Classify the current row.

```asm
; Source    M   X   Instruction       Interpretation
00:ED85   8   8   LDA $7EFF80
00:ED89   8   8   CMP #$00          ; Rows zero and five share one pair.
00:ED8B   8   8   BEQ $00:ED9A
00:ED8D   8   8   CMP #$05
00:ED8F   8   8   BEQ $00:ED9A
00:ED91   8   8   CMP #$06          ; Six and seven use distinct second bases.
00:ED93   8   8   BEQ $00:EDA4
00:ED95   8   8   CMP #$07
00:ED97   8   8   BEQ $00:EDAE
00:ED99   8   8   RTS               ; Rows one through four return with A.low equal to the row.
```

### 00:ED9A

Two triplets beginning at $1A and $1D.

```asm
; Source    M   X   Instruction       Interpretation
00:ED9A   8   8   LDA #$1A
00:ED9C   8   8   JSR $EDB8         ; Append and wait for the three selectors from $1A.
00:ED9F   8   8   LDA #$1D
00:EDA1   8   8   JMP $EDB8         ; Tail into the triplet at $1D.
```

### 00:EDA4

Two triplets beginning at $17 and $20.

```asm
; Source    M   X   Instruction       Interpretation
00:EDA4   8   8   LDA #$17
00:EDA6   8   8   JSR $EDB8         ; Append and wait for the three selectors from $17.
00:EDA9   8   8   LDA #$20
00:EDAB   8   8   JMP $EDB8         ; Tail into the triplet at $20.
```

### 00:EDAE

Two triplets beginning at $17 and $1D.

```asm
; Source    M   X   Instruction       Interpretation
00:EDAE   8   8   LDA #$17
00:EDB0   8   8   JSR $EDB8         ; Append and wait for the three selectors from $17.
00:EDB3   8   8   LDA #$1D
00:EDB5   8   8   JMP $EDB8         ; Tail into the triplet at $1D.
```

### 00:EDB8

A three-iteration byte loop.

```asm
; Source    M   X   Instruction       Interpretation
00:EDB8   8   8   SEP #$30          ; Force byte widths.
00:EDBA   8   8   LDX #$02          ; Start at two for a descending inclusive count.
00:EDBC   8   8   PHA               ; Preserve selector and count through both calls.
00:EDBD   8   8   PHX
00:EDBE   8   8   JSR $8669         ; Append the selected template.
00:EDC1   8   8   JSR $815F         ; Yield before advancing.
00:EDC4   8   8   PLX
00:EDC5   8   8   PLA
00:EDC6   8   8   INC A             ; Next consecutive selector.
00:EDC7   8   8   DEX
00:EDC8   8   8   BPL $00:EDBC      ; Stop at X=$FF.
00:EDCA   8   8   RTS               ; Return A.low=base+3, X=$FF, N set.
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

- A complete triplet publishes its base, base plus one and base plus two. With the queue end reset at every suspension, the measured byte ends are 56,96,52 then 56,36,52 in all four cases. The old and new selection labels are queued only after those six suspensions. Thus changing to rows zero, five, six or seven requests seven waits including the final label wait. Other row changes request one.
- The host pause settings move by indexing computed rows. Counting one input update for every requested wait would conflate the options visit and its suspensions. Verify when the signal reader runs between $815F calls and whether the queue is drained at each one. X2NormalNmiWorkPlanner models a different transfer path for the large inline queue.
