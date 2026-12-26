# X2 — Patterned VRAM rows and the 2848-word zero tail

Entry `$07:82C3` at file offset `$0382C3` in the unheadered image. The $00:8BBB caller uses M8/X8 and DBR=$06 after the Start gate. The wrapper at $07:82C3 returns long, while $07:82C7 returns near. The body sets VMAIN=$80 and VMADD=$7800, widens A and performs word stores to $2118 and $2119. Twenty rows contain two zero words on each side of 28 incrementing values. A second loop loads Y=32 once before twelve passes. Its outer branch returns to STZ without reloading Y. The first pass therefore requests 32 zero words and each later pass requests 256. Total word requests are 640 + 2848 = 3488. The final A is $2282 before SEP and the return retains this B:A. Both indexes are zero, M8/X8, C=N=V=0 and Z=1. D is unused.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| PPU | $2115 | 1 | VMAIN, increment by one word on the high port. | `07:82C9` |
| PPU | $2116 | 2 | VMADD, one initial word address. | `07:82D1` |
| PPU | $2118 | 2 | VMDATAL and VMDATAH, receiving 3488 word requests in all. | `07:82D9`, `07:82DC`, `07:82E1`, `07:82E8`, `07:82EB`, `07:82F9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:82C4` | `C7 82` | `07` | `07:82C7` | `07:82C3` | Run the word writer in this program bank. |
| `07:8306` | `09 83` | `07` | `07:8309` | `07:8305` | The request body at $8309 was reviewed with the earlier opening transform. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:82C3

Far entry for the bank-zero opening caller.

```asm
; Source    M   X   Instruction       Interpretation
07:82C3   8   8   JSR $82C7         ; Run the word writer in this program bank.
07:82C6   8   8   RTL               ; Return after M8 has been restored.
```

### 07:82C7

Set up word stores, then emit the patterned and all-zero regions.

```asm
; Source    M   X   Instruction       Interpretation
07:82C7   8   8   LDA #$80
07:82C9   8   8   STA $2115         ; Increment VRAM after the high byte.
07:82CC   8   8   REP #$20          ; A16, X8 and Y8. Both ports are written by each STZ or STA word.
07:82CE  16   8   LDA #$7800
07:82D1  16   8   STA $2116         ; Initial VMADD word $7800.
07:82D4  16   8   LDX #$14          ; Twenty patterned rows.
07:82D6  16   8   LDA #$2002        ; First nonzero word. Each new row starts 32 higher.
07:82D9  16   8   STZ $2118         ; Two zero words at the beginning of every row.
07:82DC  16   8   STZ $2118
07:82DF  16   8   LDY #$1C          ; Reload Y=28 for the inner patterned loop.
07:82E1  16   8   STA $2118         ; Store one word and increment its value.
07:82E4  16   8   INC A
07:82E5  16   8   DEY
07:82E6  16   8   BNE $07:82E1
07:82E8  16   8   STZ $2118         ; Two zero words at row end.
07:82EB  16   8   STZ $2118
07:82EE  16   8   CLC
07:82EF  16   8   ADC #$0004        ; Skip four values, discarding previous carry.
07:82F2  16   8   DEX
07:82F3  16   8   BNE $07:82D9
07:82F5  16   8   LDX #$0C          ; Twelve outer iterations in the tail.
07:82F7  16   8   LDY #$20          ; Load Y=32 only once.
07:82F9  16   8   STZ $2118         ; Both tail branches return here. The outer repeat enters with Y=0.
07:82FC  16   8   DEY               ; On subsequent passes, the first decrement wraps zero to $FF.
07:82FD  16   8   BNE $07:82F9
07:82FF  16   8   DEX
07:8300  16   8   BNE $07:82F9      ; Repeat the store without executing LDY.
07:8302  16   8   SEP #$20          ; Restore M8 after X reaches zero.
07:8304   8   8   RTS
```

### 07:8305

Adjacent far adapter for the following channel-one request.

```asm
; Source    M   X   Instruction       Interpretation
07:8305   8   8   JSR $8309         ; The request body at $8309 was reviewed with the earlier opening transform.
07:8308   8   8   RTL               ; Return to the interrupt-enable call at $00:8BC3.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-6c.md`
- `docs/parity/native-code/x2/x2-shared-008c80.md`
- `docs/parity/native-code/x2/x2-shared-00885b.md`
- `docs/parity/native-code/x2/x2-shared-078000.md`
- `docs/parity/native-code/x2/x2-shared-0087af.md`
- `docs/parity/native-code/x2/x2-shared-008707.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `XSharp.Gameplay.X2/X2SpriteGraphicsControl.cs`
- `tools/parity/test_x2_bank00_playback.py`

## Open questions

- Regression counts the stores separately from the loop tests and checks both bytes of every word. The 62 bytes at $07:82C7..8304 in X2 and $07:8325..8362 in X3 USA match. The X3 wrapper at $07:8321 targets its own offset and its $07:835E outer branch also returns to STZ at $07:8357. The cross-game test executes both copies with the matching revision available.
- The nominal word-address sequence from $7800 extends through $859F. On a 15-bit word map the last $5A0 words would wrap to the beginning. The probe traces CPU requests only. Verify physical writes, active display restrictions and later replacements before inferring which VRAM cells changed.
- X2SpriteGraphicsControl creates records for queued sprite transfers. These stores use a CPU loop with no such queue entry. X2NormalNmiWorkPlanner accepts upload lengths for NMI. Neither interface accounts for the 11 full byte-counter wraps in this out-of-interrupt path.
