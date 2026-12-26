# X2 — Three menu clear ranges and the forced return data bank

Entry `$00:92F2` at file offset `$0012F2` in the unheadered image. The consecutive calls at $00:9080, $9083 and $9086 clear $7F:8000..83FF, $7E:E800..EBFF and $7E:2800..A5FF respectively. All three loops walk backward by two while each word store writes its low byte first. The long-address helper at $00:ADD3 (file $002DD3) saves P and does not change DBR. The other two use PEA $067E then two PLB instructions. The low byte selects bank $7E for the stores. The high byte forces bank $06 afterward regardless of the incoming bank. They leave A intact, truncate X to $FE and Y to its low byte and force M8/X8. N=Z=0 from the second PLB. C and V survive. D is unused.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $7E:2800 | 32256 | Large descending clear, ending at $A5FF inclusive. | `00:92FB` |
| WRAM | $7E:E800 | 1024 | Second descending clear through $EBFF. | `00:930F` |
| WRAM | $7F:8000 | 1024 | Independent long-address clear through $83FF. | `00:ADDC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9081` | `D3 AD` | `00` | `00:ADD3` | `00:9080` | Clear $7F:8000..83FF. |
| `00:9084` | `06 93` | `00` | `00:9306` | `00:9083` | Clear $7E:E800..EBFF. |
| `00:9087` | `F2 92` | `00` | `00:92F2` | `00:9086` | Clear $7E:2800..A5FF. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9080

The three menu callers in order.

```asm
; Source    M   X   Instruction       Interpretation
00:9080   8   8   JSR $ADD3         ; Clear $7F:8000..83FF.
00:9083   8   8   JSR $9306         ; Clear $7E:E800..EBFF.
00:9086   8   8   JSR $92F2         ; Clear $7E:2800..A5FF.
```

### 00:92F2

Descending bank-$7E word clear.

```asm
; Source    M   X   Instruction       Interpretation
00:92F2   8   8   REP #$30          ; Force A16/X16 before loading X.
00:92F4  16  16   PEA $067E         ; Push two successive bank choices.
00:92F7  16  16   PLB               ; Pop $7E into DBR.
00:92F8  16  16   LDX #$7DFE        ; Start at offset $7DFE.
00:92FB  16  16   STZ $2800,X       ; Write the word at $2800+X.
00:92FE  16  16   DEX
00:92FF  16  16   DEX
00:9300  16  16   BPL $00:92FB      ; Continue through index zero. Underflow to $FFFE exits.
00:9302  16  16   PLB               ; Pop $06 into DBR with N and Z clear.
00:9303  16  16   SEP #$30          ; Force A8/X8 before RTS.
00:9305   8   8   RTS
```

### 00:9306

Descending bank-$7E word clear.

```asm
; Source    M   X   Instruction       Interpretation
00:9306   8   8   REP #$30          ; Force A16/X16 before loading X.
00:9308  16  16   PEA $067E         ; Push two successive bank choices.
00:930B  16  16   PLB               ; Pop $7E into DBR.
00:930C  16  16   LDX #$03FE        ; Start at offset $03FE.
00:930F  16  16   STZ $E800,X       ; Write the word at $E800+X.
00:9312  16  16   DEX
00:9313  16  16   DEX
00:9314  16  16   BPL $00:930F      ; Continue through index zero. Underflow to $FFFE exits.
00:9316  16  16   PLB               ; Pop $06 into DBR with N and Z clear.
00:9317  16  16   SEP #$30          ; Force A8/X8 before RTS.
00:9319   8   8   RTS
```

### 00:ADD3

Descending long-address word clear.

```asm
; Source    M   X   Instruction       Interpretation
00:ADD3   8   8   PHP               ; Save status including widths.
00:ADD4   8   8   REP #$30          ; Widen A and indexes.
00:ADD6  16  16   LDX #$03FE
00:ADD9  16  16   LDA #$0000        ; Clear all of B:A.
00:ADDC  16  16   STA $7F8000,X     ; Long addressing ignores DBR.
00:ADE0  16  16   DEX
00:ADE1  16  16   DEX
00:ADE2  16  16   BPL $00:ADDC      ; The final store begins at $7F:8000.
00:ADE4  16  16   PLP               ; Restore the incoming widths and flags.
```

### 00:ADE5

Near return in the reviewed byte context.

```asm
; Source    M   X   Instruction       Interpretation
00:ADE5   8   8   RTS               ; No additional flags are changed. The isolated width tests also execute this RTS with the other incoming widths.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-6c.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/native-code/x2/x2-shared-0087fc.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `tools/parity/native_notes/x2-shared-009248.json`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `tools/parity/test_x2_bank00_title.py`

## Open questions

- Regression checks every write address in order and guard bytes immediately beyond each range. An incoming bank $7F and D=$09D8 distinguish a forced return bank from an actual save and restore. All four M/X combinations on $ADD3 recover their entry widths and arithmetic flags.
- The end of the first long clear is adjacent to $7F:8400, the demo control byte. The $7E:2800 range begins beyond the copied control routines ending at $27CE. BizHawkStart extracts the first 8192 bytes for X2. That low-RAM image cannot verify retention or clearing in any of the three ranges. Confirm the intended lifetime of the high regions outside menu startup.
- These are WRAM stores. No graphics content, elapsed frame budget or user-visible change is inferred from the clear extents. The separate $00:9DA6 caller uses only the bank-$7F helper here.
