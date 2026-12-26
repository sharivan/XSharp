# X2 — Violen, detached victory weapon on alternating display visits

Entry `$29:AA97` at file offset `$14AA97` in the unheadered image. The outer phase-six entry at $29:AA6F initializes the attachment and checks the previous camera bounds through $00:D813. A clear carry at $29:AA91 enters this path. D points to the detached weapon, DBR=$06, byte registers. Gravity and motion run on both parities. LSR copies bit zero of the shared $09CC counter to carry. Only odd visits call the display submission helper. Both paths return long.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09CC | 1 | Global logic parity on the detached path. | `29:AA9B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:AA98` | `19 D9 00` | encoded | `00:D919` | `29:AA97` | Integrate acceleration and movement before the parity check. |
| `29:AAA2` | `59 D8 00` | encoded | `00:D859` | `29:AAA1` | Odd requests submission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:AA97

Move every admitted visit and submit on odd global parity

```asm
; Source    M   X   Instruction       Interpretation
29:AA97   8   8   JSL $00D919       ; Integrate acceleration and movement before the parity check.
29:AA9B   8   8   LDA $09CC         ; Read the low byte of the global logic clock.
29:AA9E   8   8   LSR A             ; Copy its low bit to carry.
29:AA9F   8   8   BCC $29:AAA5      ; Even skips display submission.
29:AAA1   8   8   JSL $00D859       ; Odd requests submission.
29:AAA5   8   8   RTL               ; Return to the actor scan.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-shared-29ae4b.md`
- `docs/parity/native-code/x2/x2-shared-08df87.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_bank29_weapon.py`

## Open questions

- The controlled camera-admitted branch starts at (100,100) with speeds (+512,+1280) in horizontal and upward subpixels and downward acceleration 64. Counter values 0, 1, 254 and 255 all give (102,95) and (+512,+1216). Only 1 and 255 execute $00:D859. This tests submission eligibility without checking OAM or visible pixels.
- X2BossesModule lacks the body. Retain the separate attachment until its camera check releases it. A display cadence based on its own lifetime could start on the wrong parity.
