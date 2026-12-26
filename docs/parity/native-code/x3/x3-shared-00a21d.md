# X3 — Checkpoint buffer geometry and the two helmet resource gates

$00:A21D (headerless file offset $00221D). D=0, DBR=$06, M=X=8 on the stage path. After list $20 in x3-shared-00b297, prepare a WRAM map, yield and choose either two special resources or at most one ordinary list. The first eligibility test uses $06:8935,Y. The later player service at $04:DC59 uses $06:8934,Y. Stage $08 and alternate stage $0E separate the two tests. The shared latch also creates a route that reads ordinary index zero before loading stage Y. The tests distinguish a resource request from an actual later player action.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $1FE1 | 1 | Bit 1 jumps to the ordinary test before stage Y is loaded. | `00:A223`, `00:A228` |
| WRAM | $1FAE | 1 | Raw stage indexes both reads unless the latch already diverted the call. | `00:A22A`, `00:A22F`, `00:A24F` |
| WRAM | $1FD1 | 1 | Bit 0 indicates helmet ownership here. | `00:A234`, `00:A237` |
| WRAM | $1F18 | 1 | Checkpoint object resource. A nonzero value disables the special pair. | `00:A23B`, `00:A23E` |
| Absolute | $0000 | 2 | Byte offset of the next row, $0300 at exit. | `00:A4CD`, `00:A4DC`, `00:A4F1` |
| Absolute | $0002 | 2 | Rows remaining from twelve through zero. | `00:A4D3`, `00:A4F5` |
| Long | $7F:D000 | 4096 | 2048 words initially $0200. Cells $2000..$208F occupy the 12 by 12 rectangle at the top left. | `00:A4C5`, `00:A4DF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A21E` | `BD A4` | `00` | `00:A4BD` | `00:A21D` | Prepare map before either gate. |
| `00:A221` | `62 81` | `00` | `00:8162` | `00:A220` | Yield with Y zero. |
| `00:A243` | `7A B4` | `00` | `00:B47A` | `00:A242` | List $98. |
| `00:A246` | `62 81` | `00` | `00:8162` | `00:A245` | Yield between special lists. |
| `00:A24B` | `7A B4` | `00` | `00:B47A` | `00:A24A` | List $CE. |
| `00:A256` | `7A B4` | `00` | `00:B47A` | `00:A255` | Ordinary list. |
| `00:A259` | `62 81` | `00` | `00:8162` | `00:A258` | Final grant after an actual request. |
| `00:A4BA` | `BD A4` | `00` | `00:A4BD` | `00:A4B9` | Near map call from the long wrapper. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:8936` | `030936` | `00:A22F` | 14 | 1 | 1 | 14 | Operand `06:8935`, first byte index 1. Stage indexes 1..14. The last selected byte is $06:8943, also ordinary index zero. |
| `06:8943` | `030943` | `00:A24F` | 15 | 1 | 1 | 15 | Ordinary selectors for all stage bytes 0..14 and the early latch fallback. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A21D

Two special lists or a branch to the ordinary path.

```asm
; Source    M   X   Instruction       Interpretation
00:A21D   8   8   JSR $A4BD         ; Build the buffer and return Y=0. The scheduler preserves this across the next wait.
00:A220   8   8   JSR $8162
00:A223   8   8   LDA $1FE1
00:A226   8   8   BIT #$02
00:A228   8   8   BNE $00:A24F      ; With bit 1 set, branch before LDY. The ordinary path reads index zero regardless of stage.
00:A22A   8   8   LDY $1FAE
00:A22D   8   8   BEQ $00:A24F      ; After loading the stage, zero follows the ordinary path.
00:A22F   8   8   LDA $8935,Y       ; Only test the byte for zero. The loaded value itself is not the resource key.
00:A232   8   8   BEQ $00:A24F
00:A234   8   8   LDA $1FD1
00:A237   8   8   BIT #$01          ; Require bit zero of the acquisition mask.
00:A239   8   8   BEQ $00:A24F
00:A23B   8   8   LDA $1F18
00:A23E   8   8   BNE $00:A24F      ; Require the object resource byte to be zero. This field is not the raw checkpoint number.
00:A240   8   8   LDY #$98
00:A242   8   8   JSR $B47A         ; Load list $98, then yield before list $CE. Both use bank $06.
00:A245   8   8   JSR $8162
00:A248   8   8   LDY #$CE
00:A24A   8   8   JSR $B47A
00:A24D   8   8   BRA $00:A258      ; Skip the ordinary read. Yield after the second call.
```

### 00:A24F

Ordinary list path and shared post-request yield.

```asm
; Source    M   X   Instruction       Interpretation
00:A24F   8   8   LDA $8943,Y       ; Read an undoubled selector from the second table using the current Y.
00:A252   8   8   BEQ $00:A25B      ; Zero bypasses the loader and the post-request yield.
00:A254   8   8   TAY
00:A255   8   8   JSR $B47A
00:A258   8   8   JSR $8162         ; Continue at $00:A25B after resumption. The later temporary $0E to $0B substitution does not apply to either selector above.
```

### 00:A4B9

Separate long-call wrapper, file $0024B9.

```asm
; Source    M   X   Instruction       Interpretation
00:A4B9   8   8   JSR $A4BD         ; Run the same setup with a near call, then return long. Executed in isolation without claiming a live caller.
00:A4BC   8   8   RTL
```

### 00:A4BD

Build the map at $7F:D000, file $0024BD.

```asm
; Source    M   X   Instruction       Interpretation
00:A4BD   8   8   REP #$30          ; Widen A and both indexes independently of the caller.
00:A4BF  16  16   LDA #$0200
00:A4C2  16  16   LDX #$0FFE
00:A4C5  16  16   STA $7FD000,X     ; Write 2048 words descending through offset zero. This is a WRAM buffer, not a PPU transfer.
00:A4C9  16  16   DEX
00:A4CA  16  16   DEX
00:A4CB  16  16   BPL $00:A4C5
00:A4CD  16  16   STZ $0000         ; Absolute $0000 and $0002 hold row offset and row count even for nonzero D.
00:A4D0  16  16   LDA #$000C
00:A4D3  16  16   STA $0002
00:A4D6  16  16   LDA #$2000        ; Twelve rows of twelve words start at $2000. The value increases continuously across row boundaries.
00:A4D9  16  16   LDY #$000C
00:A4DC  16  16   LDX $0000
00:A4DF  16  16   STA $7FD000,X     ; Overwrite the left twelve words only. The remaining twenty in each 32-word row keep $0200.
00:A4E3  16  16   INC A
00:A4E4  16  16   INX
00:A4E5  16  16   INX
00:A4E6  16  16   DEY
00:A4E7  16  16   BNE $00:A4DF
00:A4E9  16  16   PHA               ; Save the next cell value over the offset addition.
00:A4EA  16  16   CLC
00:A4EB  16  16   LDA $0000
00:A4EE  16  16   ADC #$0040        ; Advance 64 bytes per row.
00:A4F1  16  16   STA $0000
00:A4F4  16  16   PLA
00:A4F5  16  16   DEC $0002         ; The final decrement leaves Z set. Carry and V still reflect the last row-offset addition.
00:A4F8  16  16   BNE $00:A4D9
00:A4FA  16  16   SEP #$30          ; Force byte widths. Full B:A=$2090, low X=$D8, Y=0. Return by RTS.
00:A4FC   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00b297.md`
- `docs/parity/native-code/x3/x3-shared-00cc88.md`
- `docs/parity/native-code/x3/x3-shared-009b44.md`
- `docs/parity/native-code/x3/x3-shared-04a81c.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-14.md`
- `tools/parity/extract_armor_source.py`
- `tools/parity/test_x3_banks03_04.py`
- `tools/parity/test_x3_boot_tail.py`
- `XSharp/Engine/Demos/X3StageOpening.cs`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `XSharp/Engine/PlayerArmor.cs`

## Open questions

- Regression. test_x3_title_player.py checks both entry forms, all 4384 byte writes to the buffer and the two untouched boundary sentinels. A 120-case selector matrix intercepts resource calls and yields. With helmet, object zero and a clear latch, stages 1..7 and $0E select $98 then $CE. In the first fourteen entries this agrees with extract_armor_source.py. The fifteenth test crosses into $06:8943 and reads $66.
- In separate tests starting from $00:A1C9, the original checkpoint loader and scheduler run through $00:A25B. All request list $20 first. Stage 7 and $0E point zero with the helmet both add resources $A6 and $39, transferring 64 and 1056 bytes to VRAM word addresses $0080 and $6300. Stage $08 adds neither. Stage $0E point one has object selector four and adds neither. Stage seven with the latch instead loads list $66, resource $83, 736 bytes to word zero.
- Entering $04:A81C on the same checkpoint fields, without the intervening stage load, yields action $78 and a pending worker selector $A6 or $A8 for stages seven and eight. Stage $0E does not schedule that display task. The actor test and the resource test use different addresses. A successful resource load by itself does not prove the map becomes visible.
- XSharp. BizHawkStart.DecodeArmor assigns bit zero to the helmet. X3StageOpening.ReadRemaining models a Catfish checkpoint and later transfer boundaries. Those routines do not establish these earlier conditional lists, the alternate-stage alias or the separate action-$78 decision. A live comparison needs the original latch and object selector in addition to equipment and stage.
