# X2 — Three direct HDMA tables for the point-five opening scene

Entry `$00:8A8D` at file offset `$000A8D` in the unheadered image. The JSR at $00:8A37 follows $00:A151 and precedes $00:A1F0. The three channel records address $00:0952, $00:0962 and $00:0972 themselves. The later conditional copy to $0902..$0951 does not rebase these pointers. Two mode-zero channels each carry a single byte to a BG register. A mode-three channel sends two bytes each to $2111 and $2112. All three use lengths 84, 84, 1, then a zero terminator. The first two four-byte scroll payloads are left untouched here. The existing $7E:2043 review identifies the optional writer for those exact holes. The caller has D=0, DBR=$06 and M8/X8. The producer uses absolute byte writes and no direct-page data.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $08E6 | 7 | Channel 4. Enable, mode, port, 24-bit table address and inherited indirect bank. | `00:8A8D`, `00:8A92`, `00:8A97`, `00:8A9C`, `00:8AA1`, `00:8B2C` |
| WRAM | $08ED | 7 | Channel 3 with the same layout. | `00:8AA4`, `00:8AA9`, `00:8AAE`, `00:8AB3`, `00:8AB8`, `00:8B2F` |
| WRAM | $08F4 | 7 | Channel 2 with the same layout. Mode 3 has a four-byte direct payload. | `00:8ABD`, `00:8AC2`, `00:8AC7`, `00:8ACC`, `00:8AD1`, `00:8B32` |
| Table bank $00 | $0952 | 7 | Three count and BG3SC byte pairs followed by zero. | `00:8AD6`, `00:8AD9`, `00:8ADE`, `00:8AE1`, `00:8AE6`, `00:8AE9`, `00:8AEE` |
| Table bank $00 | $0962 | 7 | Three count and BG34NBA byte pairs followed by zero. | `00:8AF3`, `00:8AF6`, `00:8AFB`, `00:8AFE`, `00:8B03`, `00:8B06`, `00:8B0B` |
| Table bank $00 | $0972 | 16 | Three five-byte records plus terminator. The first two payloads are inherited or conditionally overwritten. | `00:8B10`, `00:8B13`, `00:8B18`, `00:8B1B`, `00:8B1E`, `00:8B27`, `08:8147`, `08:814A`, `08:8150`, `08:8153` |
| WRAM | $1F75 | 1 | Nonzero requests duplication into the first two scroll records before hardware programming. | `08:813D`, `08:8140` |
| WRAM | $0992 | 4 | Horizontal and vertical source words in the same $50-byte interval. | `08:8144`, `08:814D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8A34` | `51 A1 00` | encoded | `00:A151` | `00:8A33` | Populate the $7F:D000 work buffer. |
| `00:8A38` | `8D 8A` | `00` | `00:8A8D` | `00:8A37` | Install the records below. |
| `00:8A3B` | `F0 A1` | `00` | `00:A1F0` | `00:8A3A` | Continue into the common checkpoint load. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8A33

Opening scene after the VRAM word clear.

```asm
; Source    M   X   Instruction       Interpretation
00:8A33   8   8   JSL $00A151       ; Populate the $7F:D000 work buffer.
00:8A37   8   8   JSR $8A8D         ; Install the records below.
00:8A3A   8   8   JSR $A1F0         ; Continue into the common checkpoint load.
```

### 00:8A8D

Construct the five active configuration bytes of three seven-byte descriptors. Their enable flags are written later.

```asm
; Source    M   X   Instruction       Interpretation
00:8A8D   8   8   STZ $08E7         ; Channel 4, direct mode 0.
00:8A90   8   8   LDA #$09
00:8A92   8   8   STA $08E8         ; Byte port $2109, BG3 screen layout.
00:8A95   8   8   LDA #$52
00:8A97   8   8   STA $08E9         ; Low address $52.
00:8A9A   8   8   LDA #$09
00:8A9C   8   8   STA $08EA         ; High address $09.
00:8A9F   8   8   LDA #$00
00:8AA1   8   8   STA $08EB         ; Table bank zero. Leave the indirect-bank field at $08EC unchanged.
00:8AA4   8   8   STZ $08EE         ; Channel 3, also direct mode 0.
00:8AA7   8   8   LDA #$0C
00:8AA9   8   8   STA $08EF         ; Byte port $210C, BG3 and BG4 character base.
00:8AAC   8   8   LDA #$62
00:8AAE   8   8   STA $08F0         ; Low address $62.
00:8AB1   8   8   LDA #$09
00:8AB3   8   8   STA $08F1
00:8AB6   8   8   LDA #$00
00:8AB8   8   8   STA $08F2         ; Complete $00:0962. Retain $08F3.
00:8ABB   8   8   LDA #$03
00:8ABD   8   8   STA $08F5         ; Channel 2, direct mode 3.
00:8AC0   8   8   LDA #$11
00:8AC2   8   8   STA $08F6         ; Start at $2111. The transfer order is $2111 twice then $2112 twice.
00:8AC5   8   8   LDA #$72
00:8AC7   8   8   STA $08F7         ; Low address $72.
00:8ACA   8   8   LDA #$09
00:8ACC   8   8   STA $08F8
00:8ACF   8   8   LDA #$00
00:8AD1   8   8   STA $08F9         ; Complete $00:0972. Retain $08FA.
```

### 00:8AD4

Screen layout stream. Bit seven is clear on every count.

```asm
; Source    M   X   Instruction       Interpretation
00:8AD4   8   8   LDA #$54
00:8AD6   8   8   STA $0952         ; First span of 84 lines.
00:8AD9   8   8   STA $0954         ; Second span of 84.
00:8ADC   8   8   LDA #$01
00:8ADE   8   8   STA $0956         ; One last transfer.
00:8AE1   8   8   STZ $0958         ; Terminate after those three records.
00:8AE4   8   8   LDA #$31
00:8AE6   8   8   STA $0953         ; Use $31 for both long spans.
00:8AE9   8   8   STA $0955
00:8AEC   8   8   LDA #$0A
00:8AEE   8   8   STA $0957         ; Final span writes $0A.
```

### 00:8AF1

Character base stream.

```asm
; Source    M   X   Instruction       Interpretation
00:8AF1   8   8   LDA #$54
00:8AF3   8   8   STA $0962         ; Same pair of 84-line spans.
00:8AF6   8   8   STA $0964
00:8AF9   8   8   LDA #$01
00:8AFB   8   8   STA $0966         ; Same single-line tail.
00:8AFE   8   8   STZ $0968         ; Zero terminator.
00:8B01   8   8   LDA #$01
00:8B03   8   8   STA $0963         ; Both long payloads are one.
00:8B06   8   8   STA $0965
00:8B09   8   8   LDA #$00
00:8B0B   8   8   STA $0967         ; Last payload is zero.
```

### 00:8B0E

BG3 scroll stream and final activation. There is no bulk clear of this table.

```asm
; Source    M   X   Instruction       Interpretation
00:8B0E   8   8   LDA #$54
00:8B10   8   8   STA $0972         ; First 84-line record retains $0973..$0976.
00:8B13   8   8   STA $0977         ; Second retains $0978..$097B.
00:8B16   8   8   LDA #$01
00:8B18   8   8   STA $097C         ; One trailing record of four bytes.
00:8B1B   8   8   STZ $0981         ; Set the terminator before writing the last payload.
00:8B1E   8   8   STZ $097D         ; Begin clearing only the final horizontal and vertical words.
00:8B21   8   8   STZ $097E
00:8B24   8   8   STZ $097F
00:8B27   8   8   STZ $0980         ; Fourth and last zero payload byte.
00:8B2A   8   8   LDA #$01
00:8B2C   8   8   STA $08E6         ; Enable channel 4.
00:8B2F   8   8   STA $08ED         ; Enable channel 3.
00:8B32   8   8   STA $08F4         ; Enable channel 2. The flags trigger programming when the interrupt processes work.
00:8B35   8   8   RTS               ; RTS leaves A low one, N and Z clear, B, C, V, X, Y, D and DBR unchanged. No hardware store or $C4 write here.
```

### 08:813D

Conditional payload replacement just before the existing seven-record programmer. D=0, byte A and word indexes on entry.

Executed from `7E:213D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:813D  7E:213D   8  16   LDA $1F75         ; Read the gate also incremented by actor $6D at $02:D4D0.
08:8140  7E:2140   8  16   BEQ $08:8156      ; Skip both copies when the gate is zero.
08:8142  7E:2142   8  16   REP #$20
08:8144  7E:2144  16  16   LDA $0992         ; Load the first word from the pair written at $04:CC1C and $04:CC2D.
08:8147  7E:2147  16  16   STA $0973         ; First span horizontal word.
08:814A  7E:214A  16  16   STA $0978         ; Second span horizontal word.
08:814D  7E:214D  16  16   LDA $0994
08:8150  7E:2150  16  16   STA $0975         ; First span vertical word.
08:8153  7E:2153  16  16   STA $097A         ; Second span vertical word.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-shared-0087fc.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `docs/parity/native-code/x2/x2-shared-04cb8e.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharpShared/Graphics/Snes/SnesHdmaTable.cs`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `tools/parity/test_x2_scene_services.py`

## Open questions

- SnesHdmaTable.Decode accepts widths one and four and retains the last value after the zero descriptor. It needs complete row bytes supplied by its caller. The two inherited payloads and the $1F75 gate are absent from that API. X2NormalNmiWorkPlanner explicitly assumes no HDMA. Verify the caller supplies the right table generation before assessing visual parity.
- Regression seeds every byte across the descriptor and staging areas, checks that the last three writes set only the activity flags and compares the untouched bytes. A second probe runs the real $8A30 sequence through $8A3A and the relocated ordinary interrupt with both values of the duplication gate. The channel addresses still reference the upper interval after the 80-byte copy.
- These CPU tests do not run an HDMA engine. Capture the first visible row, the final register state beyond the third record and the correlation between actor $6D, $1F75 and the two payloads on this exact scene. A compatible writer alone does not prove admission or exact scanline alignment.
