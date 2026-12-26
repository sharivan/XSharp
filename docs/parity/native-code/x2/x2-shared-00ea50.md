# X2 — Options initialization separates title templates, assignments and the last setting

Entry `$00:EA50` at file offset `$006A50` in the unheadered image. The short call at $00:923A enters $EA36. The reviewed prefix saves P and D, selects D=0, byte registers and clears two long-address bytes at $7E:FFC8..FFC9. With A.low=0, DBR=$06 and binary arithmetic this continuation clears the hold state, countdowns and cursor while preserving $7E:FFCA. Eight descending table entries append to the short inline queue. Later waits separate the six current assignments, two three-template groups, a selected label pair, a display list and a palette request. The final template depends on $7E:FFCA and is pending when the synchronous brightness routine starts.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7E | $FFC8 | 2 | Cleared while the adjacent setting survives. | `00:EA48`, `00:EA4C` |
| Bank $7E | $FF80 | 1 | Selected row initially zero. | `00:EA5C`, `00:EA7E` |
| Bank $7E | $FF84 | 3 | Hold phase, repeat timer and independent countdown. | `00:EA50`, `00:EA54`, `00:EA58` |
| Bank $7E | $FFCA | 1 | Current setting, compared with $F7. | `00:EAA4`, `00:EAA8` |
| D | $A3 | 1 | Three fill bits ORed into the existing flags. | `00:EA72`, `00:EA75` |
| D | $A5 | 1 | Queue end changed repeatedly by the producers. | `00:EA69`, `00:EA78`, `00:EA83`, `00:EA88`, `00:EAB2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:EA61` | `68 85` | `00` | `00:8568` | `00:EA60` | Clear display scroll shadows and program screen registers. |
| `00:EA6A` | `69 86` | `00` | `00:8669` | `00:EA69` | Append one template by selector. |
| `00:EA76` | `5F 81` | `00` | `00:815F` | `00:EA75` | Wait with all eight templates queued. |
| `00:EA79` | `69 EC` | `00` | `00:EC69` | `00:EA78` | Append the six assignment rows. |
| `00:EA7C` | `5F 81` | `00` | `00:815F` | `00:EA7B` | Wait after all six rows. |
| `00:EA7F` | `85 ED` | `00` | `00:ED85` | `00:EA7E` | Row zero requests two groups of three templates with waits. |
| `00:EA84` | `69 86` | `00` | `00:8669` | `00:EA83` | Append template $24. |
| `00:EA89` | `69 86` | `00` | `00:8669` | `00:EA88` | Append $16 without an intervening wait. |
| `00:EA8C` | `5F 81` | `00` | `00:815F` | `00:EA8B` | Wait with both pending. |
| `00:EA91` | `B6 AF` | `00` | `00:AFB6` | `00:EA90` | Submit display list $4E. |
| `00:EA94` | `5F 81` | `00` | `00:815F` | `00:EA93` | Wait before palette work. |
| `00:EA9C` | `11 80 01` | encoded | `01:8011` | `00:EA9B` | Call with X16 and Y=$0172. |
| `00:EAA2` | `5F 81` | `00` | `00:815F` | `00:EAA1` | Wait after restoring byte indexes. |
| `00:EAB3` | `69 86` | `00` | `00:8669` | `00:EAB2` | Append the final unselected template. |
| `00:EAB6` | `F7 85` | `00` | `00:85F7` | `00:EAB5` | Run the ordinary synchronous ramp. P and D remain on the stack. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B436` | `033436` | `00:EA66` | 8 | 1 | 1 | 8 | Unselected template IDs in row order. Initialization reads entries seven through zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:EA46

Clear local controls and submit the initial display groups.

```asm
; Source    M   X   Instruction       Interpretation
00:EA46   8   8   LDA #$00          ; Reuse the prior zero load.
00:EA48   8   8   STA $7EFFC8       ; Clear the two bytes immediately before the retained $FFCA.
00:EA4C   8   8   STA $7EFFC9
00:EA50   8   8   STA $7EFF84       ; Reset hold phase.
00:EA54   8   8   STA $7EFF85       ; Reset its count.
00:EA58   8   8   STA $7EFF86       ; Reset the independent countdown.
00:EA5C   8   8   STA $7EFF80       ; Start with row zero.
00:EA60   8   8   JSR $8568         ; Clear display scroll shadows and program screen registers.
00:EA63   8   8   LDX #$07
00:EA65   8   8   PHX               ; Save X around each producer.
00:EA66   8   8   LDA $B436,X       ; Read eight bytes in descending order at DBR:$B436.
00:EA69   8   8   JSR $8669         ; Append one template by selector.
00:EA6C   8   8   PLX
00:EA6D   8   8   DEX
00:EA6E   8   8   BPL $00:EA65      ; Repeat through index zero.
00:EA70   8   8   LDA #$07
00:EA72   8   8   TSB $00A3         ; Add three low fill requests to the existing mask.
00:EA75   8   8   JSR $815F         ; Wait with all eight templates queued.
00:EA78   8   8   JSR $EC69         ; Append the six assignment rows.
00:EA7B   8   8   JSR $815F         ; Wait after all six rows.
00:EA7E   8   8   JSR $ED85         ; Row zero requests two groups of three templates with waits.
00:EA81   8   8   LDA #$24
00:EA83   8   8   JSR $8669         ; Append template $24.
00:EA86   8   8   LDA #$16
00:EA88   8   8   JSR $8669         ; Append $16 without an intervening wait.
00:EA8B   8   8   JSR $815F         ; Wait with both pending.
00:EA8E   8   8   LDY #$4E
00:EA90   8   8   JSR $AFB6         ; Submit display list $4E.
00:EA93   8   8   JSR $815F         ; Wait before palette work.
00:EA96   8   8   REP #$10
00:EA98   8  16   LDY #$0172
00:EA9B   8  16   JSL $018011       ; Call with X16 and Y=$0172.
00:EA9F   8  16   SEP #$10
00:EAA1   8   8   JSR $815F         ; Wait after restoring byte indexes.
00:EAA4   8   8   LDA $7EFFCA       ; Read the retained setting only after setup.
00:EAA8   8   8   CMP #$F7
00:EAAA   8   8   BEQ $00:EAB0      ; Exact $F7 chooses $31.
00:EAAC   8   8   LDA #$33
00:EAAE   8   8   BRA $00:EAB2      ; Use $33 for all other values.
```

### 00:EAB0

Join the existing brightness path.

```asm
; Source    M   X   Instruction       Interpretation
00:EAB0   8   8   LDA #$31          ; Selector for the saved $F7 state.
00:EAB2   8   8   JSR $8669         ; Append the final unselected template.
00:EAB5   8   8   JSR $85F7         ; Run the ordinary synchronous ramp. P and D remain on the stack.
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
- `docs/parity/native-code/x2/x2-shared-0087fc.md`
- `tools/parity/test_x2_bank00_options.py`

## Open questions

- The two setup probes supply $F7 and $F8. The short queue ends at successive waits are 112,96,56,96,52,56,36,52,108,0,0. The first brightness wait has another 20 bytes pending and uses pointer $06:92D6 or $06:92F0. With initial brightness zero there are fifteen brightness writes. Sixteen-bit Y is required for palette list $0172. The test isolates the fill helper, resource-list execution and scheduler. Cursor resets between waits stand in for consumer progress.
- GamepadSettings.GamepadActions declares six actions. PauseSettings offers additional host controls and handles selection and capture through a separate settings HUD. Neither count by itself establishes the initial button assignments or the short transfer work. Trace the live $FFC0..FFC5 contents, display fill flags and actual NMI ordering at entry.
