# X2 — Giga Crush outer and inner extent reset

Entry `$08:A20E` at file offset `$04220E` in the unheadered image. The outer reset runs before each $02, $04 and $0C draw. Its inner counterpart at $08:A222, file $042222, runs only in $0C. Both short entries accept byte registers with D=$09D8 and DBR=$06 in the player path. They address bank $7F through an explicit stack pair, independent of D. A descending 16-bit X clears offsets $FC, $FA down to $00 as words. That covers 254 bytes of each 256-byte area, leaving the final pair intact. Both routines return with DBR forced to $06, byte register widths, X=$FE, A and Y preserved, N=Z=0 from PLB, carry and overflow preserved.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7F | $BA00 | 254 | Outer extent scratch written as 127 descending words. | `08:A217` |
| Bank $7F | $CC40 | 254 | Inner extent scratch written as 127 descending words. | `08:A22B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:A075` | `0E A2` | `08` | `08:A20E` | `08:A074` | Clear outer scratch first. |
| `08:A078` | `22 A2` | `08` | `08:A222` | `08:A077` | Then clear the separate inner scratch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:A074

Phase $0C caller. Both clears precede both midpoint walks.

```asm
; Source    M   X   Instruction       Interpretation
08:A074   8   8   JSR $A20E         ; Clear outer scratch first.
08:A077   8   8   JSR $A222         ; Then clear the separate inner scratch.
```

### 08:A20E

Outer extent clear.

```asm
; Source    M   X   Instruction       Interpretation
08:A20E   8   8   REP #$30          ; Widen A and indexes. STZ follows accumulator width.
08:A210  16  16   PEA $067F         ; Push $06 then $7F. The first PLB selects WRAM.
08:A213  16  16   PLB
08:A214  16  16   LDX #$00FC        ; Highest word begins two bytes below the final pair.
08:A217  16  16   STZ $BA00,X       ; Clear both bytes at the current offset.
08:A21A  16  16   DEX
08:A21B  16  16   DEX
08:A21C  16  16   BPL $08:A217      ; After the word at zero, X=$FFFE and N=1.
08:A21E  16  16   PLB               ; Set bank $06, even if the incoming bank differed.
08:A21F  16  16   SEP #$30          ; Narrow X to $FE before RTS.
08:A221   8   8   RTS
```

### 08:A222

Inner extent clear.

```asm
; Source    M   X   Instruction       Interpretation
08:A222   8   8   REP #$30          ; Widen A and indexes. STZ follows accumulator width.
08:A224  16  16   PEA $067F         ; Push $06 then $7F. The first PLB selects WRAM.
08:A227  16  16   PLB
08:A228  16  16   LDX #$00FC        ; Highest word begins two bytes below the final pair.
08:A22B  16  16   STZ $CC40,X       ; Clear both bytes at the current offset.
08:A22E  16  16   DEX
08:A22F  16  16   DEX
08:A230  16  16   BPL $08:A22B      ; After the word at zero, X=$FFFE and N=1.
08:A232  16  16   PLB               ; Set bank $06, even if the incoming bank differed.
08:A233  16  16   SEP #$30          ; Narrow X to $FE before RTS.
08:A235   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f9ea-00.md`
- `docs/parity/native-code/x2/x2-pool-f90d-0f.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/x2-giga-crush-source.json`
- `XSharpShared/Engine/Players/X2/X2GigaWindowControl.cs`
- `XSharp.Tests/X2GigaWindowTests.cs`
- `tools/parity/test_x2_bank08_services.py`

## Open questions

- X2GigaWindowControl.Step uses 254-byte clears at $BA00 and $CC40. Seeding each whole region and its two neighbors confirms the exact descending writes, survival of offsets $FE and $FF and the forced DBR even on a synthetic entry with DBR zero.
- The two trailing bytes are outside the normal extent lookup. Preserve them in snapshots. Their purpose beyond this effect is unresolved. The test checks the CPU stores and leaves interrupt scheduling outside its scope.
