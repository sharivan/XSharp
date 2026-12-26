# X2 — Playback equipment header and two bank-relative clears

Entry `$00:E4D5` at file offset `$0064D5` in the unheadered image. The shared playback dispatcher selects DBR=$7F before $00:E394 calls this short initializer in M8/X8. It scatters 32 bytes from $7F:8410..842F into explicit bank-zero addresses. Four reserve bytes, capacity and armor precede four noncontiguous destinations. A final descending loop copies 22 inventory bytes. Both following STZ instructions are absolute, so their targets remain $7F:1FAE and $7F:1FB1. The corresponding low WRAM variant and status bytes survive. The helper does not use D or Y. It returns X=$FF, A from $7F:8416, N set and Z clear from DEX, with C and V unchanged.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7F | $8410 | 4 | Four reserve bytes to low $1FB6..1FB9. | `00:E4D5`, `00:E4D8`, `00:E4DC`, `00:E4DF`, `00:E4E3`, `00:E4E6`, `00:E4EA`, `00:E4ED` |
| Bank $7F | $8414 | 1 | Health capacity to low $1FD1. | `00:E4F1`, `00:E4F4` |
| Bank $7F | $8415 | 1 | Equipment mask to low $1FD0. | `00:E4F8`, `00:E4FB` |
| Bank $7F | $8416 | 22 | Inventory bytes to low $1FBA..1FCF in descending order. | `00:E51D`, `00:E520` |
| Bank $7F | $842C | 1 | Copied unmodified to low $1FD3. | `00:E4FF`, `00:E502` |
| Bank $7F | $842D | 3 | Copied unmodified to low $1FD6..1FD8. | `00:E506`, `00:E509`, `00:E50D`, `00:E510`, `00:E514`, `00:E517` |
| Bank $7F | $1FAE | 1 | Bank-relative clear. No low RAM alias. | `00:E527` |
| Bank $7F | $1FB1 | 1 | Second bank-relative clear. | `00:E52A` |
| Bank $7F | $8400 | 2 | State and duration. | `00:E391`, `00:E3B1` |
| Bank $7F | $8402 | 2 | RNG snapshot. | `00:E3E0` |
| Bank $7F | $8408 | 2 | Word cursor initialized to zero. | `00:E3E3` |
| Bank $7F | $840A | 3 | Clock, stage and checkpoint. | `00:E397`, `00:E39E`, `00:E3A5` |
| Bank $7F | $8440 | 2 | First packed input pair, with byte zero also used by the word load from $843F. | `00:E3AC`, `00:E3B4`, `00:E3BB`, `00:E3C8`, `00:E3CF`, `00:E3E6` |
| Low WRAM | $0A0E | 6 | Three controller words initially receive the same final value. | `00:E3C4`, `00:E3D6`, `00:E3EC`, `00:E3F0`, `00:E3F4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:E395` | `D5 E4` | `00` | `00:E4D5` | `00:E394` | Read the 32-byte header payload under DBR=$7F. Return with byte registers. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:E389

State zero context. DBR=$7F and D=0 from the playback dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:E389   8   8   LDA #$00
00:E38B   8   8   STA $001F39       ; Clear the low WRAM control byte using long addressing.
00:E38F   8   8   LDA #$02
00:E391   8   8   STA $8400         ; Select state two before copying the equipment.
00:E394   8   8   JSR $E4D5         ; Read the 32-byte header payload under DBR=$7F. Return with byte registers.
00:E397   8   8   LDA $840A
00:E39A   8   8   STA $0009CC       ; Restore the clock separately.
00:E39E   8   8   LDA $840B
00:E3A1   8   8   STA $001FAD       ; Restore the stage using the low WRAM mirror.
00:E3A5   8   8   LDA $840C
00:E3A8   8   8   STA $001FB4       ; Restore the checkpoint without reloading the low variant byte.
00:E3AC   8   8   LDA $8441
00:E3AF   8   8   AND #$3F
00:E3B1   8   8   STA $8401         ; Set the six-bit duration from the second byte of the first pair.
00:E3B4   8   8   LDA $8440
00:E3B7   8   8   AND #$CF
00:E3B9   8   8   STA $00
00:E3BB   8   8   LDA $8441
00:E3BE   8   8   LSR A
00:E3BF   8   8   LSR A
00:E3C0   8   8   AND #$10
00:E3C2   8   8   ORA $00
00:E3C4   8   8   STA $000A0F       ; Write the provisional unpacked high byte.
00:E3C8   8   8   LDA $8440
00:E3CB   8   8   AND #$30
00:E3CD   8   8   STA $00
00:E3CF   8   8   LDA $8441
00:E3D2   8   8   AND #$80
00:E3D4   8   8   ORA $00
00:E3D6   8   8   STA $000A0E       ; Write the provisional unpacked low byte.
00:E3DA   8   8   REP #$20
00:E3DC  16   8   LDA $0009D6
00:E3E0  16   8   STA $8402         ; Save the current RNG word for termination.
00:E3E3  16   8   STZ $8408         ; Reset the stream cursor as a word.
00:E3E6  16   8   LDA $843F         ; The high byte of this unaligned word is the first byte at $8440.
00:E3E9  16   8   AND #$FF00
00:E3EC  16   8   STA $000A0E       ; Replace the provisional held word with that byte shifted left eight.
00:E3F0  16   8   STA $000A10       ; Use the identical value as previous.
00:E3F4  16   8   STA $000A12       ; Initialize edges with the same value instead of computing a difference.
00:E3F8  16   8   RTS               ; Return M16/X8 to the dispatcher PLP.
```

### 00:E4D5

All ten fixed stores and 22 loop stores are long. The two final clears inherit the data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:E4D5   8   8   LDA $8410         ; Read $7F:8410 through DBR, independent of D.
00:E4D8   8   8   STA $001FB6       ; Write the first of four consecutive reserve bytes to bank zero.
00:E4DC   8   8   LDA $8411
00:E4DF   8   8   STA $001FB7
00:E4E3   8   8   LDA $8412
00:E4E6   8   8   STA $001FB8
00:E4EA   8   8   LDA $8413
00:E4ED   8   8   STA $001FB9       ; The fourth ends at $1FB9.
00:E4F1   8   8   LDA $8414
00:E4F4   8   8   STA $001FD1       ; Write capacity before armor despite the reversed destination order.
00:E4F8   8   8   LDA $8415
00:E4FB   8   8   STA $001FD0       ; Install armor and the remaining bit flags without filtering.
00:E4FF   8   8   LDA $842C
00:E502   8   8   STA $001FD3       ; The byte at $842C goes to $1FD3, leaving $1FD2 untouched.
00:E506   8   8   LDA $842D
00:E509   8   8   STA $001FD6       ; The last three source bytes start a separate destination run.
00:E50D   8   8   LDA $842E
00:E510   8   8   STA $001FD7
00:E514   8   8   LDA $842F
00:E517   8   8   STA $001FD8       ; The last destination of that run is $1FD8.
00:E51B   8   8   LDX #$15          ; Countdown from offset 21 through zero inclusive.
00:E51D   8   8   LDA $8416,X       ; Read the inventory section from $842B back to $8416.
00:E520   8   8   STA $001FBA,X     ; Populate $1FCF down to $1FBA using long,X.
00:E524   8   8   DEX
00:E525   8   8   BPL $00:E51D      ; The final underflow leaves X=$FF.
00:E527   8   8   STZ $1FAE         ; STZ uses DBR. Clear $7F:1FAE, leaving $00:1FAE untouched.
00:E52A   8   8   STZ $1FB1         ; Likewise clear $7F:1FB1.
00:E52D   8   8   RTS               ; A contains the last copied byte. The two STZ instructions leave N and Z unchanged.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-06.md`
- `docs/parity/native-code/x2/x2-shared-008fdb.md`
- `docs/parity/native-code/x2/x2-pause-open.md`
- `docs/parity/native-code/x2/x2-sub-tanks.md`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `XSharp/Engine/Demos/X2StageOpening.cs`
- `tools/parity/test_x2_bank00_high.py`

## Open questions

- BizHawkStart reads X2 armor at $1FD0 and capacity at $1FD1 directly from a low RAM snapshot. Here the header order is capacity then armor. X1 and X3 use different equipment offsets in the importer. X2StageOpening.ReadRemaining tests the variant byte at low $1FAE. Treating both final STZ instructions as low WRAM clears would change that input.
- Seed every source byte distinctly, preserve guard values in both banks and check all 34 writes in order. A second regression enters $E28B, confirms the resulting stage, checkpoint, equipment and RNG snapshot, then advances a synthetic first pair. On the first call the unpacked held word is overwritten by the raw first byte shifted left eight, which is also copied to previous and edges.
- This is an initialization contract for the already selected header. The input source and actual values for a given run must be verified separately. The state-two and state-four consumers are covered by x2-shared-008fdb.
