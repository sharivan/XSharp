# X2 — Header-dependent delay and three holds around the startup input polls

Entry `$00:82B4` at file offset `$0002B4` in the unheadered image. Slot zero reads DBR $06, D=0 and M8/X8. $82A5 skips the first 30-count wait on an exact 32-byte header match. Both paths queue the setting at $7E:FFCA with a zero argument and yield. The request selector $11 and the $FE wrapper with Y=$FF precede another 30 counts. Starting at $82CD, the uninterrupted path requests 30 + 31×2 + 28 + 19 + 50 = 189 counts before $832B. Only the 31 ramp iterations and the six copies check the skip latch. An input persisting from the first 30-count wait reaches its first test after two more counts. One arriving only during the last 50 has no remaining test here.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $7E:FFCA | 1 | Setting supplied as the command byte. Its source depends on header matching. | `00:82B9`, `00:82BD` |
| Low WRAM | $00B4 | 1 | INIDISP shadow, 15 until the ending blank or another writer. | `00:82D4` |
| Low WRAM | $00CA | 1 | CGADSUB shadow, $BF then zero on the uninterrupted path. The relocated store at $7E:2106 publishes it. | `00:82D8`, `00:82F4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:82B7` | `6B 81` | `00` | `00:816B` | `00:82B6` | Additional 30 counts on that path only. |
| `00:82BE` | `07 85` | `00` | `00:8507` | `00:82BD` | Enqueue A with argument zero, advancing the write cursor modulo 32. |
| `00:82C1` | `5F 81` | `00` | `00:815F` | `00:82C0` | One scheduler count before the next selector. |
| `00:82C6` | `65 84` | `00` | `00:8465` | `00:82C5` | Issue selector $11. On return the adjacent $84E9 wrapper receives Y=$FF. |
| `00:82D0` | `6B 81` | `00` | `00:816B` | `00:82CF` | Thirty counts after the wrapper. |
| `00:82F9` | `6B 81` | `00` | `00:816B` | `00:82F8` | Hold for 28 counts before the six-entry loop. |
| `00:8329` | `6B 81` | `00` | `00:816B` | `00:8328` | No final input test. $832B restores color math on both early and ordinary arrivals. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:82B4

Post-comparison join and CPU commands.

```asm
; Source    M   X   Instruction       Interpretation
00:82B4   8   8   LDA #$1E          ; Reached after all 27 default bytes were copied on a mismatch.
00:82B6   8   8   JSR $816B         ; Additional 30 counts on that path only.
00:82B9   8   8   LDA $7EFFCA       ; The exact-match branch from $82A5 joins here. Reuse the preserved setting or the copied default.
00:82BD   8   8   JSR $8507         ; Enqueue A with argument zero, advancing the write cursor modulo 32.
00:82C0   8   8   JSR $815F         ; One scheduler count before the next selector.
00:82C3   8   8   LDA #$11
00:82C5   8   8   JSR $8465         ; Issue selector $11. On return the adjacent $84E9 wrapper receives Y=$FF.
```

### 00:82CD

Unconditional hold and first display state.

```asm
; Source    M   X   Instruction       Interpretation
00:82CD   8   8   LDA #$1E
00:82CF   8   8   JSR $816B         ; Thirty counts after the wrapper.
00:82D2   8   8   LDA #$0F
00:82D4   8   8   STA $B4           ; INIDISP shadow is now 15.
00:82D6   8   8   LDA #$BF
00:82D8   8   8   STA $CA           ; Enable subtractive color math for the first 31 iterations. The $82DC decrement reaches zero on the next visit.
```

### 00:82F4

Ramp completed without a skip.

```asm
; Source    M   X   Instruction       Interpretation
00:82F4   8   8   STZ $CA           ; Clear CGADSUB shadow. No input test before the first copy.
00:82F6   8   8   LDA #$1C
00:82F8   8   8   JSR $816B         ; Hold for 28 counts before the six-entry loop.
```

### 00:8326

All six copies completed without a skip.

```asm
; Source    M   X   Instruction       Interpretation
00:8326   8   8   LDA #$32          ; Load 50 after the saved Y underflows from zero.
00:8328   8   8   JSR $816B         ; No final input test. $832B restores color math on both early and ordinary arrivals.
```

## Sources

- `docs/parity/native-code/x2/x2-shared-00e56b.md`
- `docs/parity/native-code/x2/x2-service-008549.md`
- `docs/parity/native-code/x2/x2-service-008457.md`
- `docs/parity/native-code/x2/x2-shared-0084e3.md`
- `docs/parity/native-code/x2/x2-shared-0084f5.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `XSharp/Engine/Demos/Bk2MovieFile.cs`
- `tools/parity/test_x2_bank00_boot.py`

## Open questions

- Regression changes just the first header byte and starts the command cursor at $1E. The synthetic request selector leaves the ring untouched, exposing the wrap and the following pair. The real selector may reset the queue. Separate runs hold simulated input from wait calls 1, 32, 33, 39 and 40 of the second segment or supply no input.
- The six copy waits consume 5, 2, 4, 2, 5 and 1 counts. A copy skip reaches $832B with a byte still stacked. An uninterrupted pass restores S. This is CPU work between yields. A physical frame count requires resumed-task and interrupt traces, including input history across each hold.
- BizHawkStart.ReadyFrames delegates to X2StageOpening for an uninitialized X2 player. The startup holds here are gated by header comparison and input, with no player test. Measure the slot PC, cursor and skip latch before using a stage READY count as a startup timeline. Cross-game behavior remains open.
