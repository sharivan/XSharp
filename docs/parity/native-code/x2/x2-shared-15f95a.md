# X2 — Stage 03/5 HDMA producers and the nine-byte overlap with the command ring

Entry `$15:F95A` at file offset `$0AF95A` in the unheadered image. The second setup visit at $00:A3A1 installs a direct TM list on channel seven, fills fifteen fixed-color bytes at $15:F9C7 (file $0AF9C7), then stages an indirect COLDATA list on channel six at $15:F9A0 (file $0AF9A0). Later $00:A513 selects direct COLDATA at $15:F979 (file $0AF979). The callers use D=0, DBR=$06 and M8/X8. The copy routines save DBR, widen both registers, copy forward with A+1 as length, restore DBR via PLB and force M8/X8 for RTL. C and V survive. A ends $FFFF, X and Y retain the low bytes of the next source and destination. N and Z reflect the restored bank. For the fill, A.low=$E0, X=$FF, N=1 and Z=0. The direct replacement is 73 bytes long. Eighty bytes are published from $0952, leaving only 64 slots from $0962. The last nine writes land at $09A2..09AA with both ring cursors unchanged.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00C9 | 2 | CGWSEL and CGADSUB shadows. The corresponding writes are at relocated $7E:2101 and $7E:2106. | `15:F979`, `15:F97E`, `15:F9A0`, `15:F9A5` |
| Low WRAM | $08D1 | 7 | Channel seven enable byte and six register bytes in order DMAP, BBAD, A1TL, A1TH, A1B, DASB. | `15:F966` |
| Low WRAM | $08D8 | 7 | Same channel record layout for channel six, initially indirect and later direct. | `15:F98D`, `15:F9B4` |
| Low WRAM | $0952 | 9 | First direct list. Preserved during channel-six replacement. Also sits immediately after the 64 published bytes of channel six. | `15:F972`, `15:F999` |
| Low WRAM | $0962 | 64 | Second staging slot within the published area. The first setup uses 46 bytes. | `15:F999`, `15:F9C0` |
| Low WRAM | $09A2 | 9 | Remainder of the 73-byte copy overwrites four complete command pairs and the first byte of a fifth. | `15:F999` |
| WRAM bank $7F | $E200 | 15 | One separately addressable fixed-color command per indirect list element. | `15:F9CB`, `15:F9C0` |
| D=0 | $D5 | 1 | Switch from substate two to four after the replacement. | `00:A519` |
| D=0 | $E0 | 1 | Delay for the next gate. | `00:A511` |
| Player $09D8 | +$2B | 1 | Bit two admits the transition. | `00:A508`, `00:A50D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `06:DD20` | `02 09 00` | encoded | `00:0902` | `15:F966` | Published channel-seven table. |
| `06:DD27` | `12 09 00` | encoded | `00:0912` | `15:F98D` | Published channel-six direct table. |
| `06:DD2E` | `12 09 12` | encoded | `12:0912` | `15:F9B4` | Published channel-six indirect table, in a low-WRAM mirror. |
| `06:DD99` | `00 E2` | `7F` | `7F:E200` | `15:F9C0` | Indirect fixed-color source 0 for 56 lines. |
| `06:DD9C` | `01 E2` | `7F` | `7F:E201` | `15:F9C0` | Indirect fixed-color source 1 for 8 lines. |
| `06:DD9F` | `02 E2` | `7F` | `7F:E202` | `15:F9C0` | Indirect fixed-color source 2 for 8 lines. |
| `06:DDA2` | `03 E2` | `7F` | `7F:E203` | `15:F9C0` | Indirect fixed-color source 3 for 8 lines. |
| `06:DDA5` | `04 E2` | `7F` | `7F:E204` | `15:F9C0` | Indirect fixed-color source 4 for 8 lines. |
| `06:DDA8` | `05 E2` | `7F` | `7F:E205` | `15:F9C0` | Indirect fixed-color source 5 for 8 lines. |
| `06:DDAB` | `06 E2` | `7F` | `7F:E206` | `15:F9C0` | Indirect fixed-color source 6 for 8 lines. |
| `06:DDAE` | `07 E2` | `7F` | `7F:E207` | `15:F9C0` | Indirect fixed-color source 7 for 8 lines. |
| `06:DDB1` | `08 E2` | `7F` | `7F:E208` | `15:F9C0` | Indirect fixed-color source 8 for 8 lines. |
| `06:DDB4` | `09 E2` | `7F` | `7F:E209` | `15:F9C0` | Indirect fixed-color source 9 for 8 lines. |
| `06:DDB7` | `0A E2` | `7F` | `7F:E20A` | `15:F9C0` | Indirect fixed-color source 10 for 8 lines. |
| `06:DDBA` | `0B E2` | `7F` | `7F:E20B` | `15:F9C0` | Indirect fixed-color source 11 for 8 lines. |
| `06:DDBD` | `0C E2` | `7F` | `7F:E20C` | `15:F9C0` | Indirect fixed-color source 12 for 8 lines. |
| `06:DDC0` | `0D E2` | `7F` | `7F:E20D` | `15:F9C0` | Indirect fixed-color source 13 for 8 lines. |
| `06:DDC3` | `0E E2` | `7F` | `7F:E20E` | `15:F9C0` | Indirect fixed-color source 14 for 1 line. |
| `00:A3A2` | `5A F9 15` | encoded | `15:F95A` | `00:A3A1` | Install channel seven and the first table. |
| `00:A3A6` | `C7 F9 15` | encoded | `15:F9C7` | `00:A3A5` | Fill all fifteen indirect sources before publishing their pointers. |
| `00:A3AA` | `A0 F9 15` | encoded | `15:F9A0` | `00:A3A9` | Install the first channel-six configuration. |
| `00:A514` | `79 F9 15` | encoded | `15:F979` | `00:A513` | Overwrite channel six with the direct version. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DD1D` | `035D1D` | `15:F966` | 7 | 1 | 1 | 7 | Direct channel seven. |
| `06:DD24` | `035D24` | `15:F98D` | 7 | 1 | 1 | 7 | Direct channel six. |
| `06:DD2B` | `035D2B` | `15:F9B4` | 7 | 1 | 1 | 7 | Indirect channel six. |
| `06:DD46` | `035D46` | `15:F972` | 9 | 1 | 1 | 9 | Four direct masks and a terminator. |
| `06:DD4F` | `035D4F` | `15:F999` | 73 | 1 | 1 | 73 | Thirty-six pairs and one terminator. Includes the nine bytes beyond the published range. |
| `06:DD98` | `035D98` | `15:F9C0` | 46 | 1 | 1 | 46 | Fifteen count and pointer triples with a zero terminator. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A3A1

Second visit to stage 03 checkpoint five.

```asm
; Source    M   X   Instruction       Interpretation
00:A3A1   8   8   JSL $15F95A       ; Install channel seven and the first table.
00:A3A5   8   8   JSL $15F9C7       ; Fill all fifteen indirect sources before publishing their pointers.
00:A3A9   8   8   JSL $15F9A0       ; Install the first channel-six configuration.
```

### 00:A508

Later scene gate after the vertical camera approach.

```asm
; Source    M   X   Instruction       Interpretation
00:A508   8   8   LDA $0A03         ; Player byte +$2B.
00:A50B   8   8   BIT #$04
00:A50D   8   8   BEQ $00:A51B      ; Wait for bit two.
00:A50F   8   8   LDA #$3C
00:A511   8   8   STA $E0           ; Seed 60 visits.
00:A513   8   8   JSL $15F979       ; Overwrite channel six with the direct version.
00:A517   8   8   LDA #$04
00:A519   8   8   STA $D5           ; Continue in phase four.
00:A51B   8   8   RTS
```

### 15:F95A

First channel record and direct main-screen layer masks.

```asm
; Source    M   X   Instruction       Interpretation
15:F95A   8   8   REP #$30          ; Widen A, X and Y.
15:F95C  16  16   PHB               ; Save caller DBR before either block move.
15:F95D  16  16   LDX #$DD1D
15:F960  16  16   LDY #$08D1
15:F963  16  16   LDA #$0006
15:F966  16  16   MVN $06,$00       ; Seven bytes at $08D1 set direct mode zero, TM and $00:0902.
15:F969  16  16   LDX #$DD46
15:F96C  16  16   LDY #$0952
15:F96F  16  16   LDA #$0008
15:F972  16  16   MVN $06,$00       ; Nine bytes at $0952. The NMI copy puts them at $0902.
15:F975  16  16   PLB               ; Restore the incoming bank.
15:F976  16  16   SEP #$30          ; Keep the low bytes of the incremented indexes.
15:F978   8   8   RTL
```

### 15:F979

Direct replacement at the later gate.

```asm
; Source    M   X   Instruction       Interpretation
15:F979   8   8   STZ $00C9         ; Clear the CGWSEL shadow.
15:F97C   8   8   LDA #$84
15:F97E   8   8   STA $00CA         ; Set the CGADSUB shadow to $84.
15:F981   8   8   REP #$30
15:F983  16  16   PHB
15:F984  16  16   LDX #$DD24
15:F987  16  16   LDY #$08D8
15:F98A  16  16   LDA #$0006
15:F98D  16  16   MVN $06,$00       ; Seven bytes at $08D8 select mode zero, COLDATA and $00:0912.
15:F990  16  16   LDX #$DD4F
15:F993  16  16   LDY #$0962
15:F996  16  16   LDA #$0048        ; Last index $48 gives 73 bytes.
15:F999  16  16   MVN $06,$00       ; Start at $0962. The first 64 fit in the publication. The tail reaches $09AA.
15:F99C  16  16   PLB               ; Undo the MVN bank change.
15:F99D  16  16   SEP #$30
15:F99F   8   8   RTL
```

### 15:F9A0

Indirect configuration used during the earlier fade.

```asm
; Source    M   X   Instruction       Interpretation
15:F9A0   8   8   STZ $00C9         ; Clear the CGWSEL shadow.
15:F9A3   8   8   LDA #$03
15:F9A5   8   8   STA $00CA         ; Set the CGADSUB shadow to three.
15:F9A8   8   8   REP #$30
15:F9AA  16  16   PHB
15:F9AB  16  16   LDX #$DD2B
15:F9AE  16  16   LDY #$08D8
15:F9B1  16  16   LDA #$0006
15:F9B4  16  16   MVN $06,$00       ; Descriptor at $08D8 sends to COLDATA via bank $7F. Table address is $12:0912.
15:F9B7  16  16   LDX #$DD98
15:F9BA  16  16   LDY #$0962
15:F9BD  16  16   LDA #$002D
15:F9C0  16  16   MVN $06,$00       ; Copy 46 bytes to $0962. The last byte terminates the list.
15:F9C3  16  16   PLB               ; Restore DBR.
15:F9C4  16  16   SEP #$30
15:F9C6   8   8   RTL
```

### 15:F9C7

Fill indirect targets from the last toward the first.

```asm
; Source    M   X   Instruction       Interpretation
15:F9C7   8   8   LDX #$0E          ; Index fourteen through zero.
15:F9C9   8   8   LDA #$E0          ; Select all three color components with intensity zero.
15:F9CB   8   8   STA $7FE200,X     ; One long indexed byte write per visit.
15:F9CF   8   8   DEX
15:F9D0   8   8   BPL $15:F9CB      ; Exit after X underflows to $FF.
15:F9D2   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-shared-00a6ed.md`
- `docs/parity/native-code/x2/x2-shared-00ea07.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `docs/parity/native-code/x2/x2-service-008549.md`
- `XSharpShared/Graphics/Snes/SnesHdmaTable.cs`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `tools/parity/test_x2_banks15_29.py`

## Open questions

- Regression runs reset relocation and the actual $7E:2156 and $7E:2314 publishers. Isolated channels seven and six set HDMAEN to $C0. Channel six changes from $12:0912, a low-WRAM mirror with indirect bank $7F, to $00:0912 direct. The indirect list has 56, thirteen times 8 and 1 line per entry, then zero. The TM list has spans 56, 104, 56 and 1, then zero.
- With the TM staging area intact, the live direct list begins with 32 descriptors totaling 213 lines through value $F8. Its next two bytes at $0952 are count 56 and value zero. The uncropped ROM list instead has count one and value $FA there. A zero COLDATA byte selects no RGB components. SnesHdmaTable.Decode would report a zero register byte if given the live stream. It neither resolves indirect pointers nor interprets component enables. Verify the actual display register and row boundaries before comparing pixels.
- Inject write/read offsets $0A/$04, a ready control port and an initial $AA sentinel in every ring byte. The copied tail changes the pair consumed by $7E:23C3 at offset four. The reader then advances to six. No cursor collision or visible effect in a live scene is assumed. X2NormalNmiWorkPlanner assumes HDMA disabled and accepts a separate pending-command input. Capture both cursors and the timing of the transfer at the scene change.
