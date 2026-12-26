# X2 — Secondary mode eight uploads sixteen saved rows while maintaining a live camera

Entry `$00:E05F` at file offset `$00605F` in the unheadered image. The $00:DEDC dispatcher installs D=$1E98 with M16/X8, DBR=$06 and binary arithmetic. Mode eight selects $E037. Its initialization saves X and Y and clears displacement. Each later visit uploads a background row at saved X and saved Y plus displacement, calls the mode saved in +$03 through the same bank-zero table, then adds sixteen. When N from CMP #$0100 clears, the program restores the mode and clears the entire word at +$02. For the tested inputs this occurs on visit seventeen counting initialization as visit one. The outer dispatcher can still process ordinary strips and always publishes the current scroll words.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Secondary D | +$01 | 1 | Live camera selector. | `00:DEF0`, `00:E073` |
| Secondary D | +$02 | 2 | Substate and saved selector, cleared as one word at completion. | `00:E037`, `00:E04C`, `00:E05F`, `00:E071`, `00:E075` |
| Secondary D | +$0E | 4 | Saved X and Y for the queue. | `00:E044`, `00:E048`, `00:E04F`, `00:E055` |
| Secondary D | +$1C | 2 | Displacement from zero through 240 before upload, 256 after the last callback. | `00:E040`, `00:E057`, `00:E065`, `00:E06A` |
| Secondary D | +$05 | 2 | Live X read during initialization and rewritten by tracking. | `00:E042`, `00:DFBB`, `00:DFD3` |
| Secondary D | +$08 | 2 | Live Y, independent of the staged row. | `00:E046`, `00:DFC3` |
| Low WRAM | $0000 | 4 | Absolute staging words used by the row helper. | `00:E051`, `00:E059`, `00:E05C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:DF11` | `37 E0` | `00` | `00:E037` | `00:DEF2` | Offset eight selects this two-state program. |
| `00:E03C` | `40 E0` | `00` | `00:E040` | `00:E039` | Initialize displacement and snapshot. |
| `00:E03E` | `4F E0` | `00` | `00:E04F` | `00:E039` | Repeated row pass. |
| `00:DF0B` | `24 DF` | `00` | `00:DF24` | `00:E061` | Half both. |
| `00:DF0D` | `B5 DF` | `00` | `00:DFB5` | `00:E061` | Full both. |
| `00:DF13` | `78 E0` | `00` | `00:E078` | `00:E061` | Correct without updating. |
| `00:DF15` | `23 DF` | `00` | `00:DF23` | `00:E061` | Hold. |
| `00:DF17` | `C8 DF` | `00` | `00:DFC8` | `00:E061` | Half X. |
| `00:DF19` | `CD DF` | `00` | `00:DFCD` | `00:E061` | Half Y. |
| `00:E05D` | `83 B3` | `00` | `00:B383` | `00:E05C` | Queue the background row through the existing bank-preserving wrapper. |
| `00:DFC6` | `2A DF` | `00` | `00:DF2A` | `00:DFC5` | Correct both differences against previous values. |
| `00:DFC9` | `7B E0` | `00` | `00:E07B` | `00:DFC8` | Compute half X plus offset. |
| `00:DFD6` | `85 E0` | `00` | `00:E085` | `00:DFD5` | Compute half Y plus offset. |
| `00:DFD9` | `2A DF` | `00` | `00:DF2A` | `00:DFD8` | Apply the common correction. |
| `00:E079` | `2A DF` | `00` | `00:DF2A` | `00:E078` | Enter the correction directly. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DEF0

Reuse the existing outer selector.

```asm
; Source    M   X   Instruction       Interpretation
00:DEF0  16   8   LDX $01           ; Read +$01 as a byte offset with word A.
00:DEF2  16   8   JSR ($DF09,X)     ; Mode eight selects $E037.
```

### 00:E037

Two local substates.

```asm
; Source    M   X   Instruction       Interpretation
00:E037  16   8   LDX $02
00:E039  16   8   JMP ($E03C,X)     ; Offset zero saves position. Offset two repeats.
```

### 00:E040

Initialization consumes a complete call.

```asm
; Source    M   X   Instruction       Interpretation
00:E040  16   8   STZ $1C           ; Zero the 16-bit displacement.
00:E042  16   8   LDA $05
00:E044  16   8   STA $0E           ; Save integer X.
00:E046  16   8   LDA $08
00:E048  16   8   STA $10           ; Save integer Y.
00:E04A  16   8   LDX #$02
00:E04C  16   8   STX $02           ; Byte STX leaves the saved mode at +$03 intact.
00:E04E  16   8   RTS
```

### 00:E04F

Upload first, run the saved handler, then test the incremented displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:E04F  16   8   LDA $0E
00:E051  16   8   STA $0000         ; Absolute scratch X comes from the saved origin.
00:E054  16   8   CLC
00:E055  16   8   LDA $10
00:E057  16   8   ADC $1C           ; Add displacement to saved Y.
00:E059  16   8   STA $0002
00:E05C  16   8   JSR $B383         ; Queue the background row through the existing bank-preserving wrapper.
00:E05F  16   8   LDX $03           ; Load the saved selector after queueing.
00:E061  16   8   JSR ($DF09,X)     ; The same table as the outer dispatch. No local validation.
00:E064  16   8   CLC               ; Discard callback carry.
00:E065  16   8   LDA $1C
00:E067  16   8   ADC #$0010        ; Next 16-pixel row.
00:E06A  16   8   STA $1C
00:E06C  16   8   CMP #$0100
00:E06F  16   8   BMI $00:E077      ; Use the sign of the comparison result.
00:E071  16   8   LDX $03           ; Read the selector again before clearing its storage.
00:E073  16   8   STX $01           ; Restore the previous mode.
00:E075  16   8   STZ $02           ; Word STZ clears substate and saved selector together.
00:E077  16   8   RTS
```

### 00:DFB5

Full-speed camera and the shared Y tail.

```asm
; Source    M   X   Instruction       Interpretation
00:DFB5  16   8   LDA $1E5D         ; Read primary integer X.
00:DFB8  16   8   CLC
00:DFB9  16   8   ADC $0A
00:DFBB  16   8   STA $05           ; Store target X plus offset.
00:DFBD  16   8   LDA $1E60         ; Read primary Y unchanged.
00:DFC0  16   8   CLC
00:DFC1  16   8   ADC $0C
00:DFC3  16   8   STA $08
00:DFC5  16   8   JMP $DF2A         ; Correct both differences against previous values.
```

### 00:DFC8

Half X and full Y.

```asm
; Source    M   X   Instruction       Interpretation
00:DFC8  16   8   JSR $E07B         ; Compute half X plus offset.
00:DFCB  16   8   BRA $00:DFBD      ; Join the full-Y tail.
```

### 00:DFCD

Full X and half Y.

```asm
; Source    M   X   Instruction       Interpretation
00:DFCD  16   8   LDA $1E5D         ; Use primary X at full scale.
00:DFD0  16   8   CLC
00:DFD1  16   8   ADC $0A
00:DFD3  16   8   STA $05
00:DFD5  16   8   JSR $E085         ; Compute half Y plus offset.
00:DFD8  16   8   JMP $DF2A         ; Apply the common correction.
```

### 00:E078

Reuse coordinates without recalculating either target.

```asm
; Source    M   X   Instruction       Interpretation
00:E078  16   8   JMP $DF2A         ; Enter the correction directly.
```

## Sources

- `docs/parity/native-code/x2/x2-shared-00b441.md`
- `docs/parity/native-code/x2/x2-shared-00b3a9.md`
- `docs/parity/native-code/x2/x2-event-0c.md`
- `docs/parity/native-code/x2/x2-event-0d.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `tools/parity/native_checkpoints.py`
- `tools/parity/test_x2_bank00_services.py`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `XSharp.Tests/X2BackgroundTransitionTests.cs`
- `tools/parity/test_x2_bank00_select.py`

## Open questions

- No installed checkpoint control selects this mode in the three pinned physical directories. The regression injects the mode with six saved selectors and disables the independent strip gate. It verifies 16 complete rows at (200,300) through (200,540), returning to the supplied mode while both live coordinates can change. The tests reuse the artificial layout from x2-shared-00b441. A live producer of mode eight remains unconfirmed. A saved eight would recursively select the same handler.
- The 56 bytes starting at X1 $00:E055, X2 $00:E040 and X3 $00:E253 match except for the two short operands. Row calls use $B5C0, $B383 and $B855 respectively. Saved-mode dispatches index $DF1E, $DF09 and $E0F3. All three tables point mode eight to the two-entry dispatcher just before the matching block. The comparison checks bytes and directory words. Execution here covers X2.
- BackgroundFollow.Advance has the half, full, mixed-axis and hold controls used by the inner call. Its Track correction handles a 16-pixel step and 256-pixel page. It does not generate the saved-origin queue. The existing X2BackgroundTransitionTests exercise the separate page rise, where the camera itself steps vertically. Keep the displacement for this transfer pass distinct from live camera movement.
