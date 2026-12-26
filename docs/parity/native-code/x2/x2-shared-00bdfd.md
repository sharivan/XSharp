# X2 — Stage Select raises brightness after the marker call and resets a separate page

Entry `$00:BDFD` at file offset `$003DFD` in the unheadered image. The phase-four caller installs D=$1E58, DBR=$06 and M8/X8. At $00:BDE7 it initializes the next brightness to one and the divider to two. In substate two the fixed parent at $0E18 runs before every decrement. Zero reloads the divider and enters this publication path. It copies the current value to $B4, increments and compares with sixteen. An unsigned result at least sixteen writes $00,$FF at $0DCB..0DCC through D=$0D98, restores the caller page and selects phase six. The parent has thirty opportunities to run between initialization and that transition.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Menu D | +$26 | 1 | Divider reloaded to two, then cleared on the terminal visit. | `00:BDED`, `00:BDF8`, `00:BDFF`, `00:BE1A` |
| Menu D | +$28 | 1 | Next brightness byte, left at sixteen after ordinary completion. | `00:BDE9`, `00:BE01`, `00:BE07` |
| Low WRAM | $00B4 | 1 | Brightness shadow. | `00:BE03` |
| Temporary D=$0D98 | +$33 | 2 | Two byte writes before the next menu phase. | `00:BE13`, `00:BE17` |
| Menu D | +$01 | 3 | Phase and nested offsets. | `00:BDDE`, `00:BDF1`, `00:BE1E`, `00:BE20`, `00:BE22` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:BDE3` | `E7 BD` | `00` | `00:BDE7` | `00:BDE0` | Initialize the divider. |
| `00:BDE5` | `F4 BD` | `00` | `00:BDF4` | `00:BDE0` | Repeated parent and divider. |
| `00:BDF5` | `75 B2 2A` | encoded | `2A:B275` | `00:BDF4` | Try the type $25 parent even on visits without a brightness change. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:BDDE

Substate dispatch in phase four.

```asm
; Source    M   X   Instruction       Interpretation
00:BDDE   8   8   LDX $02
00:BDE0   8   8   JMP ($BDE3,X)     ; Two program-bank word targets.
```

### 00:BDE7

Initial counter setup.

```asm
; Source    M   X   Instruction       Interpretation
00:BDE7   8   8   LDA #$01
00:BDE9   8   8   STA $28           ; First published value one.
00:BDEB   8   8   LDA #$02
00:BDED   8   8   STA $26           ; First change after two later visits.
00:BDEF   8   8   LDA #$02
00:BDF1   8   8   STA $02           ; Select the repeated handler.
00:BDF3   8   8   RTS
```

### 00:BDF4

Existing fixed parent call followed by the gate.

```asm
; Source    M   X   Instruction       Interpretation
00:BDF4   8   8   JSL $2AB275       ; Try the type $25 parent even on visits without a brightness change.
00:BDF8   8   8   DEC $26           ; The count is independent of allocation.
00:BDFA   8   8   BEQ $00:BDFD      ; Zero takes the publication branch.
00:BDFC   8   8   RTS
```

### 00:BDFD

Publish the old value and test the new value.

```asm
; Source    M   X   Instruction       Interpretation
00:BDFD   8   8   LDA #$02
00:BDFF   8   8   STA $26           ; Reload even on the terminal visit.
00:BE01   8   8   LDA $28
00:BE03   8   8   STA $00B4         ; Write the shadow, without masking.
00:BE06   8   8   INC A
00:BE07   8   8   STA $28           ; Retain incremented value in the menu record.
00:BE09   8   8   CMP #$10
00:BE0B   8   8   BCS $00:BE0E      ; Unsigned result at least sixteen ends this phase.
00:BE0D   8   8   RTS               ; RTS with carry clear.
```

### 00:BE0E

Temporary page switch followed by phase change.

```asm
; Source    M   X   Instruction       Interpretation
00:BE0E   8   8   PHD
00:BE0F   8   8   PEA $0D98
00:BE12   8   8   PLD               ; D now $0D98.
00:BE13   8   8   STZ $33           ; Clear $0DCB.
00:BE15   8   8   LDA #$FF
00:BE17   8   8   STA $34           ; Set $0DCC to $FF.
00:BE19   8   8   PLD               ; Restore menu D before zeroing the divider.
00:BE1A   8   8   STZ $26
00:BE1C   8   8   LDA #$06
00:BE1E   8   8   STA $01           ; Select offset six.
00:BE20   8   8   STZ $02
00:BE22   8   8   STZ $03
00:BE24   8   8   RTS               ; RTS with A.low=6, C=1 and N=Z=0.
```

## Sources

- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-hunter-rotation.md`
- `docs/parity/native-code/x2/x2-pool-f653-25.md`
- `docs/parity/native-code/x2/x2-pool-f653-3d.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `XSharp/Engine/Demos/X2StageOpening.cs`
- `tools/parity/test_x2_bank00_select.py`

## Open questions

- The integrated zero-variant case writes 1 on menu visit 9 then 15 on visit 37. Four extra groups shift both by four visits. The first three allocated effects are followed by eight type $25 slots at $1878..$1958 in steps of 32. With a forced full pool and an expiring divider, the helper reports failure and the brightness still changes. A forced zero divider decrements to $FF. A forced next value $FF is published and wraps to zero without completing.
- The increment has the same ordinary spacing as the X2StageOpening rise. Here it runs after the fixed parent, uses a separate two-visit divider and hands off to a Hunter phase on the last write. Reusing only the shared $85F7 brightness routine would lose the per-visit parent calls. Inspect actual scheduler yields and NMI publication to relate these visits to visible frames.
