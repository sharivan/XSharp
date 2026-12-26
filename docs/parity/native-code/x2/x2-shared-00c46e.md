# X2 — Pause close restores the window, reloads the foreground and waits on three bytes

Entry `$00:C46E` at file offset `$00446E` in the unheadered image. The ordinary close path calls this routine before publishing the pending return marker at $1F37. It saves DBR, D and P, selects D=0 and forces blank. The VRAM restore and foreground rebuild precede three independent byte checks at $F5, $40 and $50. Each check has an unconditional yield before its first read. The two task posts point to $00:AD38 and $00:B101. The 512-byte palette copy and three final resource calls follow the last observed completion. The normal caller supplies DBR=$06, D=$1ED8 and M8/X8 with decimal clear. The return restores D, DBR and the original widths, C and V. PLB sets N and Z from the restored bank.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00B4 | 1 | Brightness shadow cleared under forced blank. | `00:C481` |
| Low WRAM | $00F5 | 1 | First gate. The adjacent high byte is ignored here. | `00:C48D` |
| Low WRAM | $0040 | 4 | First task status, delay and near entry $AD38. | `00:C4AB`, `00:AD28`, `00:AD2D`, `00:AD30` |
| Low WRAM | $0050 | 4 | Second task status, delay and near entry $B101. | `00:C4B6`, `00:B0F1`, `00:B0F6`, `00:B0F9` |
| Low WRAM | $1FAD | 1 | Stage index doubled for the resource selector. | `00:C499` |
| Low WRAM | $0A0B | 1 | Equipped weapon offset. | `00:C4CF` |
| Low WRAM | $0300 | 512 | Working palette after the snapshot copy, before remaining overrides. | `00:C4C1`, `00:C4C7` |
| Bank $7F | $BC00 | 512 | Saved palette, copied in ascending order. | `00:C4BE`, `00:C4C7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:AD29` | `38 AD` | `00` | `00:AD38` | `00:AD28` | Entry address posted to slot 1. |
| `00:B0F2` | `01 B1` | `00` | `00:B101` | `00:B0F1` | Entry address posted to slot 2. |
| `00:C390` | `6E C4` | `00` | `00:C46E` | `00:C38F` | Resume at the marker publication only after all restore steps. |
| `00:C47F` | `43 CB` | `00` | `00:CB43` | `00:C47E` | Restore $1000 bytes from $7F:A400 to the VRAM window via channel zero. |
| `00:C485` | `5F 81` | `00` | `00:815F` | `00:C484` | Always suspend once before foreground generation. |
| `00:C488` | `47 B3` | `00` | `00:B347` | `00:C487` | Build sixteen foreground rows, including seven internal waits. |
| `00:C48B` | `5F 81` | `00` | `00:815F` | `00:C48A` | Wait after the last foreground pair even if $F5 is already zero. |
| `00:C494` | `13 87` | `00` | `00:8713` | `00:C493` | Append the transfer request selected by Y=0. |
| `00:C497` | `5F 81` | `00` | `00:815F` | `00:C496` | Yield before reading the current stage. |
| `00:C4A2` | `11 80 01` | encoded | `01:8011` | `00:C4A1` | Use Y=$60 + twice the stage, modulo 256. |
| `00:C4A6` | `1C AD` | `00` | `00:AD1C` | `00:C4A5` | Register the first reload task in slot one. |
| `00:C4A9` | `5F 81` | `00` | `00:815F` | `00:C4A8` | Wait once before every check of $40. |
| `00:C4B1` | `E5 B0` | `00` | `00:B0E5` | `00:C4B0` | Register the second reload task only after the first has cleared its status. |
| `00:C4B4` | `5F 81` | `00` | `00:815F` | `00:C4B3` | Wait once before every check of $50. |
| `00:C4D7` | `00 80 01` | encoded | `01:8000` | `00:C4D6` | First palette service receives X=$10 and Y=weapon offset+$40. |
| `00:C4DF` | `00 80 01` | encoded | `01:8000` | `00:C4DE` | Second call receives X=$20 and Y=$1C. |
| `00:C4E5` | `11 80 01` | encoded | `01:8011` | `00:C4E4` | Request the final resource with Y=$A0. |
| `00:AD31` | `A0 81` | `00` | `00:81A0` | `00:AD30` | Register the local address and status-delay word $0101. |
| `00:B0FA` | `A0 81` | `00` | `00:81A0` | `00:B0F9` | Register the local address and status-delay word $0101. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C38F

Ordinary close call after the HUD and display submission.

```asm
; Source    M   X   Instruction       Interpretation
00:C38F   8   8   JSR $C46E         ; Resume at the marker publication only after all restore steps.
```

### 00:C46E

Temporary system page and ordered restore work.

```asm
; Source    M   X   Instruction       Interpretation
00:C46E   8   8   PHB               ; Push the caller data bank, direct page and status.
00:C46F   8   8   PHD
00:C470   8   8   PHP
00:C471   8   8   REP #$20
00:C473  16   8   LDA #$0000
00:C476  16   8   TCD               ; Switch to D=0 without altering DBR.
00:C477  16   8   SEP #$20
00:C479   8   8   LDA #$80
00:C47B   8   8   STA $2100         ; Force blank directly at INIDISP.
00:C47E   8   8   JSR $CB43         ; Restore $1000 bytes from $7F:A400 to the VRAM window via channel zero.
00:C481   8   8   STZ $00B4         ; Set the brightness shadow to zero.
00:C484   8   8   JSR $815F         ; Always suspend once before foreground generation.
00:C487   8   8   JSR $B347         ; Build sixteen foreground rows, including seven internal waits.
00:C48A   8   8   JSR $815F         ; Wait after the last foreground pair even if $F5 is already zero.
00:C48D   8   8   LDA $F5           ; Read only the low byte of $F5. A nonzero $F6 cannot prolong this loop.
00:C48F   8   8   BNE $00:C48A
00:C491   8   8   LDY #$00
00:C493   8   8   JSR $8713         ; Append the transfer request selected by Y=0.
00:C496   8   8   JSR $815F         ; Yield before reading the current stage.
00:C499   8   8   LDA $1FAD
00:C49C   8   8   ASL A             ; Double the stage as a byte. CLC discards any outgoing bit.
00:C49D   8   8   CLC
00:C49E   8   8   ADC #$60
00:C4A0   8   8   TAY
00:C4A1   8   8   JSL $018011       ; Use Y=$60 + twice the stage, modulo 256.
00:C4A5   8   8   JSR $AD1C         ; Register the first reload task in slot one.
00:C4A8   8   8   JSR $815F         ; Wait once before every check of $40.
00:C4AB   8   8   LDA $0040         ; Observe status only, ignoring the delay at $41.
00:C4AE   8   8   BNE $00:C4A8
00:C4B0   8   8   JSR $B0E5         ; Register the second reload task only after the first has cleared its status.
00:C4B3   8   8   JSR $815F         ; Wait once before every check of $50.
00:C4B6   8   8   LDA $0050         ; Only the second task status byte must clear.
00:C4B9   8   8   BNE $00:C4B3
00:C4BB   8   8   REP #$30
00:C4BD  16  16   PHB               ; Save DBR across the long move.
00:C4BE  16  16   LDX #$BC00
00:C4C1  16  16   LDY #$0300
00:C4C4  16  16   LDA #$01FF
00:C4C7  16  16   MVN $7F,$00       ; Copy 512 bytes from $7F:BC00 to $00:0300, with DBR becoming zero.
00:C4CA  16  16   PLB               ; Restore DBR before the remaining calls.
00:C4CB  16  16   SEP #$30
00:C4CD   8   8   LDX #$10
00:C4CF   8   8   LDA $0A0B
00:C4D2   8   8   CLC
00:C4D3   8   8   ADC #$40
00:C4D5   8   8   TAY
00:C4D6   8   8   JSL $018000       ; First palette service receives X=$10 and Y=weapon offset+$40.
00:C4DA   8   8   LDX #$20
00:C4DC   8   8   LDY #$1C
00:C4DE   8   8   JSL $018000       ; Second call receives X=$20 and Y=$1C.
00:C4E2   8   8   LDY #$A0
00:C4E4   8   8   JSL $018011       ; Request the final resource with Y=$A0.
00:C4E8   8   8   PLP               ; Restore the original status, including register widths.
```

### 00:C4E9

Restore the pause context.

```asm
; Source    M   X   Instruction       Interpretation
00:C4E9   8   8   PLD               ; Restore D=$1ED8 for the ordinary caller.
00:C4EA   8   8   PLB               ; PLB restores $06 and clears N and Z.
00:C4EB   8   8   RTS               ; Return to the caller at $C392.
```

### 00:AD1C

Register the first task. The task body runs separately.

```asm
; Source    M   X   Instruction       Interpretation
00:AD1C   8   8   PHX               ; Save both indexes at their incoming widths, P and D.
00:AD1D   8   8   PHY
00:AD1E   8   8   PHP
00:AD1F   8   8   PHD
00:AD20   8   8   REP #$20
00:AD22  16   8   SEP #$10
00:AD24  16   8   LDA #$0000
00:AD27  16   8   TCD               ; Select the system page.
00:AD28  16   8   LDA #$AD38        ; Load local task address $AD38.
00:AD2B  16   8   LDX #$10          ; The slot displacement is $10.
00:AD2D  16   8   STX $0040         ; Write a provisional status before the registration helper replaces both bytes.
00:AD30  16   8   JSR $81A0         ; Register the local address and status-delay word $0101.
00:AD33  16   8   PLD
00:AD34  16   8   PLP               ; Restore status before pulling the indexes.
```

### 00:AD35

Complete registration and return.

```asm
; Source    M   X   Instruction       Interpretation
00:AD35   8   8   PLY               ; Restore Y then X. No resource work is awaited inside this wrapper.
00:AD36   8   8   PLX
00:AD37   8   8   RTS               ; Return to the wait loop.
```

### 00:B0E5

Register the second task. The task body runs separately.

```asm
; Source    M   X   Instruction       Interpretation
00:B0E5   8   8   PHX               ; Save both indexes at their incoming widths, P and D.
00:B0E6   8   8   PHY
00:B0E7   8   8   PHP
00:B0E8   8   8   PHD
00:B0E9   8   8   REP #$20
00:B0EB  16   8   SEP #$10
00:B0ED  16   8   LDA #$0000
00:B0F0  16   8   TCD               ; Select the system page.
00:B0F1  16   8   LDA #$B101        ; Load local task address $B101.
00:B0F4  16   8   LDX #$20          ; The slot displacement is $20.
00:B0F6  16   8   STX $0050         ; Write a provisional status before the registration helper replaces both bytes.
00:B0F9  16   8   JSR $81A0         ; Register the local address and status-delay word $0101.
00:B0FC  16   8   PLD
00:B0FD  16   8   PLP               ; Restore status before pulling the indexes.
```

### 00:B0FE

Complete registration and return.

```asm
; Source    M   X   Instruction       Interpretation
00:B0FE   8   8   PLY               ; Restore Y then X. No resource work is awaited inside this wrapper.
00:B0FF   8   8   PLX
00:B100   8   8   RTS               ; Return to the wait loop.
```

## Sources

- `docs/parity/native-code/x2/x2-pause-return.md`
- `docs/parity/native-code/x2/x2-pause-open.md`
- `docs/parity/native-code/x2/x2-shared-00c4ec.md`
- `docs/parity/native-code/x2/x2-shared-00b347.md`
- `docs/parity/native-code/x2/x2-shared-008707.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/native-pause-menus.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharpShared/Engine/Menus/NativePauseMenuClock.cs`
- `XSharp.Tests/X2PauseMenuTests.cs`
- `tools/parity/test_x2_bank00_high.py`

## Open questions

- EnsureNativePauseClock selects resource-specific restore timing using the stage, ObjectTile and BackgroundTile plus the package revision. These host measurements account for workloads at a higher level. The CPU waits here observe individual status bytes and can repeat until each becomes zero. No fixed per-call delay follows from the loop bodies.
- The integrated regression calls from $C38F and uses a blank synthetic layout. It executes the real foreground builder and task posts, replacing $815F with controlled queue draining and low-byte completion on each second check. It observes seven internal row waits, a further wait with 320 bytes still pending, the three gate loops and the ascending palette copy. The high bytes remain nonzero at all three exits.
- A separate argument test intercepts the two resource services and task posts. Validate natural completion order, $F5 ownership, resource-trigger workload and the first resumed input against live timing. No asynchronous resource task or DMA completion is simulated.
