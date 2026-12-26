# X2 — Options moves the cursor before consuming a row action

Entry `$00:EAC0` at file offset `$006AC0` in the unheadered image. The loop head at $00:EAB8 saves the previous cursor in $7E:FF81. D=0, DBR=$06, M8/X8 and binary arithmetic. The independent byte at $7E:FF86 decays towards zero. A Down edge wins over Up when both are new. Either edge bypasses the hold machine. After motion a negative byte wraps to seven and a nonnegative value at least eight becomes zero. Only an unchanged cursor dispatches the active row. A changed cursor first runs $ED85 for its new row and then queues the old and new templates together before yielding.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7E | $FF80 | 2 | Selected row followed by the saved previous value. | `00:EAB8`, `00:EABC`, `00:EAD6`, `00:EAE5`, `00:EB06`, `00:EB0A` |
| Bank $7E | $FF86 | 1 | Countdown that does not gate movement here. | `00:EAC0`, `00:EAC7` |
| D | $AD | 1 | Direction edge byte. Down $04 has priority over Up $08. | `00:EACB`, `00:EACD`, `00:EADC` |
| Bank $7E | $FFCA | 1 | Both old and new row-six labels use the retained setting. | `00:EB1F`, `00:EB3D` |
| D | $A5 | 1 | Short queue end after the two template requests. | `00:EB2D`, `00:EB4B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:EAEC` | `33 ED` | `00` | `00:ED33` | `00:EAEB` | Update the repeat state using current and previous raw held words. |
| `00:EB11` | `85 ED` | `00` | `00:ED85` | `00:EB10` | Run the new-row transfer groups before updating either label. |
| `00:EB2E` | `69 86` | `00` | `00:8669` | `00:EB2D` | Append the old label. |
| `00:EB4C` | `69 86` | `00` | `00:8669` | `00:EB4B` | Append the new label. |
| `00:EB4F` | `5F 81` | `00` | `00:815F` | `00:EB4E` | Wait after both labels. |
| `00:EB52` | `B8 EA` | `00` | `00:EAB8` | `00:EB51` | Restart the previous-row snapshot. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B436` | `033436` | `00:EB18` | 8 | 1 | 1 | 8 | Template for the former row, before the variant test. |
| `06:B436` | `033436` | `00:EB35` | 8 | 1 | 1 | 8 | The new row reads the same base then adds one before variant selection. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:EAB8

Snapshot, countdown and Down edge.

```asm
; Source    M   X   Instruction       Interpretation
00:EAB8   8   8   LDA $7EFF80       ; Copy the old row before any changes.
00:EABC   8   8   STA $7EFF81
00:EAC0   8   8   LDA $7EFF86       ; Read the trailing countdown.
00:EAC4   8   8   BEQ $00:EACB      ; Zero remains zero.
00:EAC6   8   8   DEC A
00:EAC7   8   8   STA $7EFF86       ; Store the decremented value.
00:EACB   8   8   LDA $AD           ; High byte of the raw rising-edge word.
00:EACD   8   8   BIT #$04
00:EACF   8   8   BEQ $00:EADC      ; Check Up only when Down was absent.
00:EAD1   8   8   LDA $7EFF80
00:EAD5   8   8   INC A
00:EAD6   8   8   STA $7EFF80       ; Increment the selected row.
00:EADA   8   8   BRA $00:EAEE      ; Skip the hold routine.
```

### 00:EADC

Up edge.

```asm
; Source    M   X   Instruction       Interpretation
00:EADC   8   8   BIT #$08          ; A retains the edge bits.
00:EADE   8   8   BEQ $00:EAEB      ; If both edges are clear, run the hold routine.
00:EAE0   8   8   LDA $7EFF80
00:EAE4   8   8   DEC A
00:EAE5   8   8   STA $7EFF80       ; Decrement the selected row.
00:EAE9   8   8   BRA $00:EAEE      ; Bypass the hold routine.
```

### 00:EAEB

Hold and negative wrap.

```asm
; Source    M   X   Instruction       Interpretation
00:EAEB   8   8   JSR $ED33         ; Update the repeat state using current and previous raw held words.
00:EAEE   8   8   LDA $7EFF80
00:EAF2   8   8   BPL $00:EAFC      ; Nonnegative needs a separate range check.
00:EAF4   8   8   LDA #$07
00:EAF6   8   8   STA $7EFF80       ; Every negative value becomes seven.
00:EAFA   8   8   BRA $00:EB06
```

### 00:EAFC

Positive wrap, unchanged gate and previous template.

```asm
; Source    M   X   Instruction       Interpretation
00:EAFC   8   8   CMP #$08
00:EAFE   8   8   BCC $00:EB06      ; Values zero through seven pass unchanged.
00:EB00   8   8   LDA #$00
00:EB02   8   8   STA $7EFF80       ; Reset a larger positive row to zero.
00:EB06   8   8   LDA $7EFF81
00:EB0A   8   8   CMP $7EFF80
00:EB0E   8   8   BEQ $00:EB54      ; An unchanged row enters the separate action table.
00:EB10   8   8   JSR $ED85         ; Run the new-row transfer groups before updating either label.
00:EB13   8   8   LDA $7EFF81
00:EB17   8   8   TAX
00:EB18   8   8   LDA $B436,X       ; Read the ordinary unselected template of the old row.
00:EB1B   8   8   CPX #$06
00:EB1D   8   8   BNE $00:EB2D      ; Only old row six needs its setting tested.
00:EB1F   8   8   LDA $7EFFCA
00:EB23   8   8   CMP #$F7
00:EB25   8   8   BEQ $00:EB2B      ; $F7 takes $31.
00:EB27   8   8   LDA #$33
00:EB29   8   8   BRA $00:EB2D      ; All other old settings use $33.
```

### 00:EB2B

Queue the old label then select the new label.

```asm
; Source    M   X   Instruction       Interpretation
00:EB2B   8   8   LDA #$31          ; Row six, $F7 variant.
00:EB2D   8   8   JSR $8669         ; Append the old label.
00:EB30   8   8   LDA $7EFF80
00:EB34   8   8   TAX
00:EB35   8   8   LDA $B436,X       ; Read the ordinary new label.
00:EB38   8   8   INC A             ; Active labels use the next selector.
00:EB39   8   8   CPX #$06
00:EB3B   8   8   BNE $00:EB4B      ; Override for new row six.
00:EB3D   8   8   LDA $7EFFCA
00:EB41   8   8   CMP #$F7
00:EB43   8   8   BEQ $00:EB49      ; $F7 takes $32.
00:EB45   8   8   LDA #$34
00:EB47   8   8   BRA $00:EB4B      ; All other settings use $34.
```

### 00:EB49

One wait for both labels.

```asm
; Source    M   X   Instruction       Interpretation
00:EB49   8   8   LDA #$32          ; Selected row six, $F7 variant.
00:EB4B   8   8   JSR $8669         ; Append the new label.
00:EB4E   8   8   JSR $815F         ; Wait after both labels.
00:EB51   8   8   JMP $EAB8         ; Restart the previous-row snapshot.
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

- Tests issue both directions from all eight rows with both retained variants and a simultaneous horizontal edge. The latter produces no option command on a change. The last two templates consume 12 bytes per row except rows three, four and six, which each consume 20. Consequently the final end can be 24, 32 or 40. The special row six uses $31/$32 for $F7 and $33/$34 otherwise. Tests check both directions of that transition.
- In the separate host pause settings UpdatePauseSettings chooses Up first when both direction flags arrive together and can process an action after moving the selection. The X2 title screen prioritizes Down on edges and defers row processing when the selection changes. These are different UI contexts. Compare input at the title path before applying a host change.
- A forced initial value two in $FF86 reaches zero after two visits and stays there. Both visits still process the cursor. No local consumer blocks motion on that byte. The test uses actual input sampling after the ready poll, with no asynchronous changes during a single loop iteration.
