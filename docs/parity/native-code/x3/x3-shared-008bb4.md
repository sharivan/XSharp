# X3 — Six opening scroll words and the two request bytes consumed by the alternate IRQ

$00:8BB4 (headerless file offset $000BB4). The bank-seven sequence sets up $7E:24AE, seeds scroll scratch and posts two independent requests. The outer step calls $00:8BB4 after $07:8186 and before yielding. The short form at $00:8BB8 (file $000BB8) also runs on the bank-zero route. It copies six unaligned words from records of four bytes each into contiguous scroll shadows. It performs no I/O or scheduling. The subsequent wait tests only $1FDD. Ordinary M8/X8, D zero and DBR=$06.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM bank $7F | $F100 | 3 | Three independent initialization bytes in increasing order. | `07:8028`, `07:802E`, `07:8034` |
| Low WRAM | $1FF8 | 3 | Low word of the IRQ jump changed to $24AE. Bank inherited. | `07:803A`, `07:803F` |
| Low WRAM | $1FDC | 1 | Interrupt alternation starts on the even branch. | `07:8052` |
| Low WRAM | $1FDD | 1 | Pending VRAM upload. Any nonzero value stalls the wait loop. | `07:8074`, `07:80E7`, `07:80F5`, `07:80F8` |
| Low WRAM | $00A1 | 1 | Pending palette upload. Independent of the blocking byte. | `07:809A` |
| Low WRAM | $0300 | 8 | First four palette words touched by this sequence. | `07:808C`, `07:808F`, `07:8092`, `07:8095` |
| WRAM bank $7E | $AF00 | 16 | Indexed initialization range below the later upload source $B000. | `07:809D`, `07:809F`, `07:80A2` |
| Low WRAM | $09D8 | 24 | Six records, each with a word at +1. Only that word is copied. | `07:8077`, `07:8080`, `07:8086`, `00:8BBA`, `00:8BC0`, `00:8BC6`, `00:8BCC`, `00:8BD2`, `00:8BD8` |
| Low WRAM | $00B5 | 12 | Six packed little-endian scroll shadows, both axes of BG1, BG2 and BG3 in that order. | `00:8BBD`, `00:8BC3`, `00:8BC9`, `00:8BCF`, `00:8BD5`, `00:8BDB` |
| Low WRAM | $00C1 | 2 | Main and sub masks after the first yield. | `07:80C1`, `07:80C4` |
| Low WRAM | $00CF | 1 | Mode shadow differs from the immediate write. | `07:805C`, `07:8071` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8875` | `00 80 07` | encoded | `07:8000` | `00:8874` | Bank-seven task. |
| `07:8078` | `78 8B 00` | encoded | `00:8B78` | `07:8077` | Clear scratch. |
| `07:80B7` | `AF 26 7E` | encoded | `7E:26AF` | `07:80B6` | Send command. |
| `07:80BC` | `79 88 00` | encoded | `00:8879` | `07:80BB` | Wait before masks. |
| `07:80EB` | `86 81` | `07` | `07:8186` | `07:80EA` | Advance step. |
| `07:80EE` | `B4 8B 00` | encoded | `00:8BB4` | `07:80ED` | Long copy. |
| `07:80F2` | `79 88 00` | encoded | `00:8879` | `07:80F1` | Pending loop. |
| `00:89C2` | `B8 8B` | `00` | `00:8BB8` | `00:89C1` | Near copy. |
| `00:8BB5` | `B8 8B` | `00` | `00:8BB8` | `00:8BB4` | Shared near body. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B102` | `033102` | `07:809F` | 16 | 1 | 1 | 16 | Descending X=15..0 load. No destination payload exported. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8874

Bank-zero task.

```asm
; Source    M   X   Instruction       Interpretation
00:8874   8   8   JSL $078000       ; Long call enters bank seven. The data bank remains $06.
00:8878   8   8   RTS
```

### 07:8000

Opening setup through the first scheduler call.

```asm
; Source    M   X   Instruction       Interpretation
07:8000   8   8   LDA #$00
07:8002   8   8   XBA
07:8003   8   8   LDA #$00
07:8005   8   8   TCD               ; Clear all sixteen D bits, including the former B byte.
07:8006   8   8   LDA #$01
07:8008   8   8   STA $4200
07:800B   8   8   STZ $1FDE
07:800E   8   8   LDA $B11A         ; Parameters come from DBR=$06. See the opening phase note for the subsequent countdown.
07:8011   8   8   STA $0A58
07:8014   8   8   LDA $B11B
07:8017   8   8   STA $0A59
07:801A   8   8   LDA $B11C
07:801D   8   8   STA $0A5A
07:8020   8   8   STZ $0A5C
07:8023   8   8   STZ $0A5B
07:8026   8   8   LDA #$11
07:8028   8   8   STA $7FF100       ; Initialize three bytes at the explicit long address. Their consumer is not established by this store.
07:802C   8   8   LDA #$06
07:802E   8   8   STA $7FF101
07:8032   8   8   LDA #$00
07:8034   8   8   STA $7FF102
07:8038   8   8   LDA #$AE
07:803A   8   8   STA $1FF8         ; Retain the boot bank byte at $1FFA. With the normal template this selects $7E:24AE.
07:803D   8   8   LDA #$24
07:803F   8   8   STA $1FF9
07:8042   8   8   LDA #$FF
07:8044   8   8   STA $4207         ; First horizontal compare $00FF and first vertical compare $0020.
07:8047   8   8   STZ $4208
07:804A   8   8   LDA #$20
07:804C   8   8   STA $4209
07:804F   8   8   STZ $420A
07:8052   8   8   STZ $1FDC         ; The first raw alternation value is even.
07:8055   8   8   LDA #$31
07:8057   8   8   STA $4200         ; Enable both compare sources and automatic controller reads.
07:805A   8   8   LDA #$01
07:805C   8   8   STA $2105         ; Write mode one immediately. A different staged mode follows.
07:805F   8   8   STZ $2131
07:8062   8   8   STZ $00CA         ; Clear color math both in hardware and in the shadow.
07:8065   8   8   LDA #$06
07:8067   8   8   STA $00C7
07:806A   8   8   LDA #$78
07:806C   8   8   STA $00CE
07:806F   8   8   LDA #$09
07:8071   8   8   STA $00CF         ; The odd IRQ reads $09 including BG3 priority.
07:8074   8   8   INC $1FDD         ; Increment the pending transfer byte modulo 256. This does not set it to a constant.
07:8077   8   8   JSL $008B78       ; Zero $09D8..09EF.
07:807B   8   8   REP #$20
07:807D  16   8   LDA $B11D
07:8080  16   8   STA $09E9         ; Only the final pair of scroll coordinates receives initial words.
07:8083  16   8   LDA $B11F
07:8086  16   8   STA $09ED
07:8089  16   8   LDA #$2BEA
07:808C  16   8   STZ $0300         ; Clear the first palette word. The next three share one value.
07:808F  16   8   STA $0302
07:8092  16   8   STA $0304
07:8095  16   8   STA $0306
07:8098  16   8   SEP #$20          ; Return to byte A before posting the palette request.
07:809A   8   8   INC $00A1         ; An independent wrapping increment. The alternate IRQ clears this byte after triggering channel zero.
07:809D   8   8   LDX #$0F
07:809F   8   8   LDA $B102,X       ; Read sixteen bytes in descending order. The destination uses the same index.
07:80A2   8   8   STA $7EAF00,X
07:80A6   8   8   DEX
07:80A7   8   8   BPL $07:809F
07:80A9   8   8   STZ $7F4C         ; Short absolute store through DBR. Do not confuse with a long write to bank $7F.
07:80AC   8   8   LDA #$31
07:80AE   8   8   STA $4200
07:80B1   8   8   SEI
07:80B2   8   8   LDA #$05
07:80B4   8   8   LDX #$00
07:80B6   8   8   JSL $7E26AF       ; Send the opening device command with X zero. The command handler is reviewed separately.
07:80BA   8   8   CLI
07:80BB   8   8   JSL $008879       ; Yield before staging the two layer masks.
```

### 07:80BF

After admission.

```asm
; Source    M   X   Instruction       Interpretation
07:80BF   8   8   LDA #$05
07:80C1   8   8   STA $00C1         ; Both TM and TS select bits zero and two.
07:80C4   8   8   STA $00C2
07:80C7   8   8   LDA #$01
07:80C9   8   8   STA $0A5E         ; Enable the phase worker.
```

### 07:80E7

Existing normal iteration after device work.

```asm
; Source    M   X   Instruction       Interpretation
07:80E7   8   8   INC $1FDD         ; One more pending increment.
07:80EA   8   8   JSR $8186         ; May also clear pending on the final transition.
07:80ED   8   8   JSL $008BB4       ; Publish all coordinates before the first wait.
07:80F1   8   8   JSL $008879
07:80F5   8   8   LDA $1FDD
07:80F8   8   8   BNE $07:80F1      ; A repeated wait does not republish coordinates or repeat the phase worker.
```

### 00:89BE

Separate bank-zero opening loop.

```asm
; Source    M   X   Instruction       Interpretation
00:89BE   8   8   JSR $8A40
00:89C1   8   8   JSR $8BB8         ; This caller bypasses the long bridge but reaches the same copy.
00:89C4   8   8   JSL $008879
```

### 00:8BB4

Long bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:8BB4   8   8   JSR $8BB8         ; Use the short entry with unchanged D, DBR and indexes.
00:8BB7   8   8   RTL
```

### 00:8BB8

Gather horizontal and vertical scroll for three backgrounds.

```asm
; Source    M   X   Instruction       Interpretation
00:8BB8   8   8   REP #$20          ; Force a word accumulator only.
00:8BBA  16   8   LDA $09D9         ; Word at +1 of the first four-byte record.
00:8BBD  16   8   STA $00B5         ; BG1 X.
00:8BC0  16   8   LDA $09DD
00:8BC3  16   8   STA $00B7         ; BG1 Y.
00:8BC6  16   8   LDA $09E1
00:8BC9  16   8   STA $00B9         ; BG2 X.
00:8BCC  16   8   LDA $09E5
00:8BCF  16   8   STA $00BB         ; BG2 Y.
00:8BD2  16   8   LDA $09E9
00:8BD5  16   8   STA $00BD         ; BG3 X.
00:8BD8  16   8   LDA $09ED
00:8BDB  16   8   STA $00BF         ; BG3 Y ends at $C0. Leave masks at $C1 and $C2 alone.
00:8BDE  16   8   SEP #$20
00:8BE0   8   8   RTS               ; B:A and N/Z describe the last full word despite M8. C, V, X, Y, index width, D and DBR unchanged.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-0088a2.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00816e.md`
- `docs/parity/native-code/x3/x3-shared-008b7c.md`
- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-service-7e26a0.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `XSharp/Engine/Demos/X3StageOpening.cs`

## Open questions

- Regression. Run the real boot copies and command handler with a ready status and one intercepted scheduler call. Compare the initial modes, mask timing and both request bytes for initial 0, $FE and $FF. Supply distinct sentinels to all six records and compare the near and long calls including word N/Z and the final adjacent byte.
- X3StageOpening.ScrollOffset derives a single vertical fill offset for a particular stage-five transition. The bank-seven task instead publishes six coordinates on its own schedule. Compare the pre-game path independently before reusing that counter.
- These CPU tests supply readiness and do not time interrupts relative to individual stores. A partially updated coordinate set during an interrupt and an initial nonzero pending byte remain possibilities to measure in a live trace.
