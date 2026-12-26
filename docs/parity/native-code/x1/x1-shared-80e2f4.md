# X1 — Candidate input recorder, absolute output bank and 63-visit split

X1 USA v1.0, $80:E2F4 at headerless file offset $0062F4. The initializer and updater write input pairs at offsets $0040 onward in the incoming DBR. Direct-page scratch and long-address global sources are separate. A changed full input word or the 63rd count closes the current run. This is conditional analysis. The observed attract caller at $80:E2D2 jumps past this code to a different dispatcher. No active caller or physical save destination is established.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Caller DBR | $0001 | 2 | Byte count. Initial clear also zeroes offset two. | `80:E343`, `80:E34F`, `80:E391`, `80:E3AF` |
| Caller DBR | $0004 | 2 | Unmasked last sample. | `80:E339`, `80:E35F`, `80:E3A2` |
| Caller DBR | $0006 | 2 | Initial random state. | `80:E340` |
| Caller DBR | $0008 | 2 | Current pair displacement in bytes. | `80:E346`, `80:E366`, `80:E3A9` |
| Caller DBR | $000A | 3 | Initial tick, stage and checkpoint. | `80:E2FB`, `80:E302`, `80:E309` |
| Caller DBR | $000D | 2 | Published byte length. | `80:E349`, `80:E3AC` |
| Caller DBR | $0010 | 25 | Progress fields in playback order. | `80:E4DB`, `80:E4F7`, `80:E505`, `80:E50E` |
| Caller DBR | $0040 | 2 | First pair. Repeat with two-byte stride. Bits six and seven of the second byte are independent of run length. | `80:E31C`, `80:E327`, `80:E330`, `80:E396`, `80:E399` |
| D | +$00 | 1 | Packing scratch, separate from DBR-relative fields. | `80:E312`, `80:E31A`, `80:E36F`, `80:E384` |
| WRAM bank $7F | $8400 | 1 | Long-address mode writes independent of DBR. | `80:E2EA`, `80:E3B9` |
| Low WRAM | $0BDE | 2 | Current mapped held input. | `80:E30C`, `80:E314`, `80:E335`, `80:E35B`, `80:E39E` |
| Low WRAM | $1F26 | 1 | Request gate. | `80:E2F0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:E2DF` | `BE E3` | `80` | `80:E3BE` | `80:E2DE` | Tail directly to playback. This excludes the following bytes from the ordinary fallthrough. |
| `80:E2F5` | `D7 E4` | `80` | `80:E4D7` | `80:E2F4` | Copy state into DBR-relative fields. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:E2D2

Observed stage caller, D zero and DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
80:E2D2   8   8   LDA $0BDE         ; Read held input.
80:E2D5   8   8   STA $0BE0
80:E2D8   8   8   LDA $0BDF
80:E2DB   8   8   STA $0BE1
80:E2DE   8   8   JMP $E3BE         ; Tail directly to playback. This excludes the following bytes from the ordinary fallthrough.
```

### 80:E2E8

Candidate initialization. M8/X8, binary mode. D zero and DBR $7F in the isolation fixture.

```asm
; Source    M   X   Instruction       Interpretation
80:E2E8   8   8   LDA #$02
80:E2EA   8   8   STA $7F8400       ; Write mode two to a fixed long address.
80:E2EE   8   8   LDA #$01
80:E2F0   8   8   STA $001F26       ; Set the request gate at a different long address.
80:E2F4   8   8   JSR $E4D7         ; Copy state into DBR-relative fields.
80:E2F7   8   8   LDA $000B9C
80:E2FB   8   8   STA $000A         ; Initial frame tick.
80:E2FE   8   8   LDA $001F7A
80:E302   8   8   STA $000B         ; Initial stage ID.
80:E305   8   8   LDA $001F81
80:E309   8   8   STA $000C         ; Checkpoint.
80:E30C   8   8   LDA $000BDF
80:E310   8   8   AND #$CF
80:E312   8   8   STA $00           ; D+$00 scratch starts from held high bits $CF.
80:E314   8   8   LDA $000BDE
80:E318   8   8   AND #$30
80:E31A   8   8   ORA $00
80:E31C   8   8   STA $0040         ; Output first byte = high AND $CF combined with low AND $30.
80:E31F   8   8   LDA $000BDF
80:E323   8   8   AND #$10
80:E325   8   8   ASL A
80:E326   8   8   ASL A
80:E327   8   8   STA $0041         ; Move high bit four to output bit six.
80:E32A   8   8   LDA $000BDE
80:E32E   8   8   AND #$80
80:E330   8   8   TSB $0041         ; Set output bit seven from low bit seven. Leave the six duration bits empty.
80:E333   8   8   REP #$20
80:E335  16   8   LDA $000BDE
80:E339  16   8   STA $0004         ; Preserve the full held word, including dropped bits.
80:E33C  16   8   LDA $000BA6
80:E340  16   8   STA $0006         ; Preserve random state.
80:E343  16   8   STZ $0001         ; Word clears at offsets one, eight and thirteen.
80:E346  16   8   STZ $0008
80:E349  16   8   STZ $000D
80:E34C  16   8   RTS               ; Short return with M16/X8, unchanged D and DBR. A holds the random word.
```

### 80:E4D7

Initializer's state copier. Long source references use bank zero, absolute destinations use caller DBR.

```asm
; Source    M   X   Instruction       Interpretation
80:E4D7   8   8   LDA $001F83
80:E4DB   8   8   STA $0010         ; Store $1F83..86 at offsets $10..13.
80:E4DE   8   8   LDA $001F84
80:E4E2   8   8   STA $0011
80:E4E5   8   8   LDA $001F85
80:E4E9   8   8   STA $0012
80:E4EC   8   8   LDA $001F86
80:E4F0   8   8   STA $0013
80:E4F3   8   8   LDA $001F9A
80:E4F7   8   8   STA $0014         ; Store $1F9A before $1F99.
80:E4FA   8   8   LDA $001F99
80:E4FE   8   8   STA $0015
80:E501   8   8   LDA $001F9C
80:E505   8   8   STA $0028         ; Place $1F9C after the following 18-byte range.
80:E508   8   8   LDX #$11          ; Last byte index $11.
80:E50A   8   8   LDA $001F87,X
80:E50E   8   8   STA $0016,X       ; Copy $1F87..98 into offsets $16..27 in descending order.
80:E511   8   8   DEX
80:E512   8   8   BPL $80:E50A      ; Loop through X zero.
80:E514   8   8   RTS               ; X=$FF with N set.
```

### 80:E34D

Candidate update. Separate M8 entry. The initializer does not fall through to it.

```asm
; Source    M   X   Instruction       Interpretation
80:E34D   8   8   REP #$10          ; Widen X and Y only.
80:E34F   8  16   INC $0001         ; Count this visit in one byte.
80:E352   8  16   LDA $0001
80:E355   8  16   CMP #$3F
80:E357   8  16   BEQ $80:E366      ; Exactly 63 forces publication even for unchanged input.
80:E359   8  16   REP #$20
80:E35B  16  16   LDA $000BDE
80:E35F  16  16   CMP $0004         ; Compare both currently held bytes against the previous full sample.
80:E362  16  16   SEP #$20
80:E364   8  16   BEQ $80:E3BD      ; No change and count below threshold leaves the existing pair open.
80:E366   8  16   LDX $0008         ; Cursor indexes the open pair in bytes.
80:E369   8  16   LDA $000BDF
80:E36D   8  16   AND #$CF
80:E36F   8  16   STA $00
80:E371   8  16   LDA $000BDE
80:E375   8  16   AND #$30
80:E377   8  16   ORA $00
80:E379   8  16   STA $0042,X       ; Write first byte of next pair at offset $42 plus cursor.
80:E37C   8  16   LDA $000BDF
80:E380   8  16   AND #$10
80:E382   8  16   ASL A
80:E383   8  16   ASL A
80:E384   8  16   STA $00
80:E386   8  16   LDA $000BDE
80:E38A   8  16   AND #$80
80:E38C   8  16   ORA $00
80:E38E   8  16   STA $0043,X       ; Second byte at offset $43 plus cursor. Duration initially zero.
80:E391   8  16   LDA $0001
80:E394   8  16   AND #$3F
80:E396   8  16   ORA $0041,X       ; OR the low six count bits into the preceding pair's second byte.
80:E399   8  16   STA $0041,X
80:E39C   8  16   REP #$20
80:E39E  16  16   LDA $000BDE
80:E3A2  16  16   STA $0004         ; Refresh the full comparison word.
80:E3A5  16  16   SEP #$20
80:E3A7   8  16   INX
80:E3A8   8  16   INX
80:E3A9   8  16   STX $0008         ; Advance the cursor by two.
80:E3AC   8  16   STX $000D         ; Set published byte length to that same cursor.
80:E3AF   8  16   STZ $0001         ; Reset duration.
80:E3B2   8  16   CPX #$1C00
80:E3B5   8  16   BNE $80:E3BD      ; Only exact equality with $1C00 sets mode four, after writing the next pair.
80:E3B7   8  16   LDA #$04
80:E3B9   8  16   STA $7F8400
80:E3BD   8  16   RTS               ; RTS with M8/X16. No local status restore.
```

## Sources

- `docs/parity/native-code/x1/x1-shared-8087a2.md`
- `docs/parity/native-code/x1/x1-service-80e596.md`
- `XSharp/Engine/Demos/DemoSession.cs`
- `XSharp/Engine/Demos/DemoMovie.cs`
- `tools/parity/native_notes/x1-shared-80e3df.json`
- `tools/parity/test_x1_bank80_returns.py`

## Open questions

- Regression case. With a deliberately separate scratch bank, hold $B6E1 for 63 visits. Confirm that the preceding count becomes 63 and the next pair is already initialized. Changing only bit zero closes a fresh one-visit run even though both encoded states are identical. Force the cursor to $1BFE and observe the final publication and mode change.
- DemoSession.TryResolveInput records one Keys value per accepted tick. DemoMovie also carries headers and optional state. Importing this candidate layout as a flat host movie would need an explicit mapping for the omitted bits, run boundaries and initial fields. The playback writer and reader have different bases.
- The words at $80:E2E2 look like candidate entries $E2E8, $E34D and $E3BD. There is no verified dispatcher use here, so they are not counted as resolved pointers. The test's DBR $7F isolates storage and does not prove a shipping recording mode, persistent memory, a replayable round trip or an equivalent X2/X3 feature.
