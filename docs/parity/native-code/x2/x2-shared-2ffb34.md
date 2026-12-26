# X2 — Type $6B role $0C, paired red additions and release

Entry `$2F:FB34` at file offset `$17FB34` in the unheadered image. The third request at $00:A2E6 in the stage five opening sequence passes $0C to $A6C6. On allocation, the type $6B wrapper at $00:FE68 reaches $2F:F887 with D at the actor, DBR=$06, M8/X8 and binary arithmetic. The role selects a three-state table. The first visit zeroes a word at +$33 and sets the countdown to one. Subsequent visits decrement before testing. Every expiry reloads 50 and applies two palette additions using n and floor(n/2) before incrementing n. The fifteen values 0..14 occupy only red bits. The table advances to release after n reaches 15. Release occurs on the following actor dispatch.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $6B | +$0B | 1 | Role byte displacement $0C from the checkpoint request. | `2F:F887`, `2F:F889` |
| Actor $6B | +$01 | 1 | Even phase byte, zero then two then four. | `2F:FB34`, `2F:FB49`, `2F:FB90` |
| Actor $6B | +$02 | 2 | Subordinate state bytes cleared on initialization. | `2F:FB4B`, `2F:FB4D` |
| Actor $6B | +$33 | 2 | Packed delta n prior to increment, 0..14 on the ordinary path. | `2F:FB3F`, `2F:FB41`, `2F:FB5A`, `2F:FB6B`, `2F:FB7F`, `2F:FB85` |
| Actor $6B | +$35 | 1 | Countdown seeded at one and reloaded to 50 on every expiry. | `2F:FB45`, `2F:FB50`, `2F:FB56` |
| Low WRAM | $0000 | 2 | Packed delta passed to $00:9541, independent of actor D. | `2F:FB5C`, `2F:FB6E` |
| Low WRAM | $0300 | 256 | First 128 colors, red increment n. | `2F:FB5F`, `2F:FB62`, `2F:FB65` |
| Low WRAM | $0420 | 32 | Sixteen colors, red increment floor(n/2). | `2F:FB73`, `2F:FB76`, `2F:FB79` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2F:F898` | `34 FB` | `2F` | `2F:FB34` | `2F:F889` | Role $0C selects the red-component sequence. |
| `2F:FB39` | `3F FB` | `2F` | `2F:FB3F` | `2F:FB36` | Initialize. |
| `2F:FB3B` | `50 FB` | `2F` | `2F:FB50` | `2F:FB36` | Decrement and apply an update on expiry. |
| `2F:FB3D` | `8D F9` | `2F` | `2F:F98D` | `2F:FB36` | Release through $00:DB5C. |
| `2F:FB66` | `41 95 00` | encoded | `00:9541` | `2F:FB65` | Apply n to $0300..03FF through the long adapter. It preserves actor D. |
| `2F:FB7A` | `41 95 00` | encoded | `00:9541` | `2F:FB79` | Apply the half value at offsets $0120..013F. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2F:F887

Existing role selector, repeated to identify the last table word.

```asm
; Source    M   X   Instruction       Interpretation
2F:F887   8   8   LDX $0B           ; Read the actor role as a byte displacement.
2F:F889   8   8   JMP ($F88C,X)     ; Tail transfer through a program-bank table.
```

### 2F:FB34

Secondary dispatch by the actor phase byte.

```asm
; Source    M   X   Instruction       Interpretation
2F:FB34   8   8   LDX $01           ; Even phase displacement.
2F:FB36   8   8   JMP ($FB39,X)     ; Index the three words in bank $2F.
```

### 2F:FB3F

Initialization visit.

```asm
; Source    M   X   Instruction       Interpretation
2F:FB3F   8   8   STZ $33           ; Zero the low and high bytes of the counter word.
2F:FB41   8   8   STZ $34
2F:FB43   8   8   LDA #$01
2F:FB45   8   8   STA $35           ; One decrement is required for the first step.
2F:FB47   8   8   LDA #$02
2F:FB49   8   8   STA $01           ; Select the active handler.
2F:FB4B   8   8   STZ $02           ; Clear both subordinate state bytes.
2F:FB4D   8   8   STZ $03
2F:FB4F   8   8   RTL               ; No color change on the initialization visit.
```

### 2F:FB50

Repeated additions in two different palette ranges.

```asm
; Source    M   X   Instruction       Interpretation
2F:FB50   8   8   DEC $35           ; Decrement before checking for zero.
2F:FB52   8   8   BNE $2F:FB92
2F:FB54   8   8   LDA #$32
2F:FB56   8   8   STA $35           ; Reload 50 even on the final active step.
2F:FB58   8   8   REP #$10          ; X16 and Y16, A8.
2F:FB5A   8  16   LDX $33           ; Read n as a word from the record.
2F:FB5C   8  16   STX $0000         ; Pass the full value at absolute $0000.
2F:FB5F   8  16   LDX #$0000
2F:FB62   8  16   LDY #$0100
2F:FB65   8  16   JSL $009541       ; Apply n to $0300..03FF through the long adapter. It preserves actor D.
2F:FB69   8  16   REP #$20
2F:FB6B  16  16   LDA $33
2F:FB6D  16  16   LSR A             ; Logical right shift computes floor(n/2).
2F:FB6E  16  16   STA $0000         ; Replace the packed delta.
2F:FB71  16  16   SEP #$20
2F:FB73   8  16   LDX #$0120
2F:FB76   8  16   LDY #$0140
2F:FB79   8  16   JSL $009541       ; Apply the half value at offsets $0120..013F.
2F:FB7D   8  16   REP #$20
2F:FB7F  16  16   LDA $33
2F:FB81  16  16   CLC               ; Clear carry before incrementing n as a word.
2F:FB82  16  16   ADC #$0001
2F:FB85  16  16   STA $33
2F:FB87  16  16   CMP #$000F        ; Compare against 15 after writing the incremented word.
2F:FB8A  16  16   SEP #$30          ; Restore byte widths while retaining the comparison flags.
2F:FB8C   8   8   BNE $2F:FB92
2F:FB8E   8   8   LDA #$04
2F:FB90   8   8   STA $01           ; The next dispatch releases the actor through displacement four.
2F:FB92   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-shared-00a702.md`
- `docs/parity/native-code/x2/x2-shared-2ff991.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-pool-f653-0a.md`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `XSharpShared/Graphics/Snes/SnesMasterBrightness.cs`
- `tools/parity/test_x2_bank00_defeat.py`

## Open questions

- Regression requests the actor through the real constructor with an empty pool. After initialization the 15 applications occur at updates 1, 51, …, 701. The next update dispatches to $2F:F98D and clears the record at $00:DB5C. Including initialization, this is 703 admitted visits. The probe runs both far additions for every expiry and checks all range boundaries with initially black colors.
- The first range is all 128 words at $0300. The second is only 16 words at $0420. Both accumulate changes using the live colors. PaletteAnimation represents a precached sequence with activation policies. Check the presence and update order of this actor and any competing palette writers before equating a fixed sequence with this live accumulation.
- The test isolates role $0C after successful allocation. Other roles, an occupied pool and the actual scene duration can prevent completion. In particular the checkpoint controller sets its own countdown independently. Do not infer 703 uninterrupted displayed frames.
