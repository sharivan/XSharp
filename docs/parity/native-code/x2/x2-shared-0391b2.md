# X2 — Sea Canthller searchlight dispatch, exclusion boxes and rearming

Entry `$03:91B2` at file offset `$0191B2` in the unheadered image. The active child first copies the integer parent position at $03:9487. The $03:9169 JSR uses the offset installed from $06:CC60 plus eight times the subtype. Only subtype one receives action eight and enters this four-phase callback. D addresses the part, +$33 points into low WRAM at the parent, DBR=$06, A and indices are eight bits, decimal clear. Sweep phase 2 and narrow phase 4 both consult three exclusion rectangles, the global inhibit, the parent command sign and this part’s raw health byte. Only sweep checks both distances against 1024. Only narrow tests the player HP byte. Any failed test runs the existing shutdown path and enters phase 6.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Child type 3 ID $2A | $03 | 1 | Local even phase offset zero, two, four or six. | `03:91B2`, `03:91F6`, `03:9381` |
| Child type 3 ID $2A | $05 | 2 | Child integer X following the parent. | `03:94C3` |
| Child type 3 ID $2A | $08 | 2 | Child integer Y following the parent. | `03:94D4` |
| Child type 3 ID $2A | $1E | 2 | Signed turn low byte and heading high byte. | `03:91EE`, `03:91F2` |
| Child type 3 ID $2A | $27 | 1 | Current part HP checked as a raw byte. | `03:9213`, `03:92CB` |
| Child type 3 ID $2A | $33 | 2 | Parent link, used with a wide X index. | `03:9205`, `03:92BD` |
| Body type 3 ID $29 | $3B | 1 | Negative command suppresses both active phases. | `03:9207`, `03:92BF` |
| Low WRAM | $08ED | 1 | First indirect header enable byte. | `03:91BF` |
| Low WRAM | $08F4 | 1 | Second indirect header enable byte. | `03:91C2` |
| Low WRAM | $09DD | 2 | Integer player X for world-space comparisons. | `03:94BF`, `03:9567` |
| Low WRAM | $09E0 | 2 | Integer player Y for world-space comparisons. | `03:94D0`, `03:9574` |
| Low WRAM | $09FF | 1 | Player HP checked only in the capture phase here. | `03:92C6` |
| Low WRAM | $1F5D | 1 | Shared searchlight inhibit. | `03:91FE`, `03:92B6` |
| Low WRAM | $1FA8 | 4 | Initial values for the four window mirrors. | `03:91CB`, `03:91D1`, `03:91D9`, `03:91E1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:91A7` | `B1 91` | `03` | `03:91B1` | `03:9169` | Passive piece return. |
| `03:91AF` | `B2 91` | `03` | `03:91B2` | `03:9169` | Subtype-one searchlight. |
| `03:91B7` | `BF 91` | `03` | `03:91BF` | `03:91B4` | Initialize the wide sweep. |
| `03:91B9` | `F9 91` | `03` | `03:91F9` | `03:91B4` | Wide sweep. |
| `03:91BB` | `B1 92` | `03` | `03:92B1` | `03:91B4` | Narrow capture. |
| `03:91BD` | `75 93` | `03` | `03:9375` | `03:91B4` | Wait for range and exclusion clearance. |
| `03:91FA` | `61 95` | `03` | `03:9561` | `03:91F9` | Carry set indicates an exclusion rectangle. |
| `03:920F` | `BD 94` | `03` | `03:94BD` | `03:920E` | Return Z set for both distances strictly below 1024. |
| `03:92B2` | `61 95` | `03` | `03:9561` | `03:92B1` | Check the same world-coordinate exclusions first. |
| `03:9376` | `BD 94` | `03` | `03:94BD` | `03:9375` | Test both distances. |
| `03:937C` | `61 95` | `03` | `03:9561` | `03:937B` | Return carry set for an excluded player. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CD52` | `034D52` | `03:956A`, `03:956F`, `03:9577`, `03:957C` | 3 | 8 | 2 + 2 + 2 + 2 | 24 | Three absolute boxes. Left, right, top and bottom are unsigned words. X intervals [768,1152), [2112,2240), [2688,2944) pair with Y intervals [1216,1344), [1152,1664), [1152,1280). |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:9169

Existing part call site anchoring the two remaining action-table words.

```asm
; Source    M   X   Instruction       Interpretation
03:9169   8   8   JSR ($91A7,X)     ; Use the action offset as a byte index into bank $03. The other entries lead to the separately reviewed projectile handlers.
```

### 03:91B1

Passive parts.

```asm
; Source    M   X   Instruction       Interpretation
03:91B1   8   8   RTS               ; Subtypes zero, three, four, five and seven have no active attack callback here.
```

### 03:91B2

Action eight uses a second even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
03:91B2   8   8   LDX $03           ; Load the local phase.
03:91B4   8   8   JMP ($91B7,X)     ; Tail through a four-word table in this program bank.
```

### 03:91BF

Initialize local sweep.

```asm
; Source    M   X   Instruction       Interpretation
03:91BF   8   8   STZ $08ED         ; Disable both indirect headers.
03:91C2   8   8   STZ $08F4
03:91C5   8   8   STZ $00C5         ; Clear the local color control.
03:91C8   8   8   STZ $212A         ; Reset both window logic ports and their mirrors.
03:91CB   8   8   STZ $1FAA
03:91CE   8   8   STZ $212B
03:91D1   8   8   STZ $1FAB
03:91D4   8   8   LDA #$17
03:91D6   8   8   STA $212E         ; Main and sub window masks receive $17 and $13.
03:91D9   8   8   STA $1FA8
03:91DC   8   8   LDA #$13
03:91DE   8   8   STA $212F
03:91E1   8   8   STA $1FA9
03:91E4   8   8   LDA #$FF
03:91E6   8   8   STA $2126         ; Set left to $FF and right to zero for the initial window.
03:91E9   8   8   STZ $2127
03:91EC   8   8   LDA #$E0
03:91EE   8   8   STA $1F           ; Begin at heading 224.
03:91F0   8   8   LDA #$FF
03:91F2   8   8   STA $1E           ; Turn by −1 each active sweep visit.
03:91F4   8   8   LDA #$02
03:91F6   8   8   STA $03           ; Enter phase two without advancing the angle yet.
03:91F8   8   8   RTS
```

### 03:91F9

Sweep eligibility before the parent sign test.

```asm
; Source    M   X   Instruction       Interpretation
03:91F9   8   8   JSR $9561         ; Carry set indicates an exclusion rectangle.
03:91FC   8   8   BCS $03:9217
03:91FE   8   8   LDA $1F5D
03:9201   8   8   BNE $03:9217      ; A nonzero global inhibit exits the phase.
03:9203   8   8   REP #$10
03:9205   8  16   LDX $33           ; Load the parent offset with wide X.
03:9207   8  16   LDA $003B,X       ; Fetch its current command byte.
```

### 03:920A

Sweep range and live-part gates.

```asm
; Source    M   X   Instruction       Interpretation
03:920A   8  16   SEP #$10          ; Restore byte indices while preserving N from the command.
03:920C   8   8   BMI $03:9217      ; Negative parent command inhibits the beam.
03:920E   8   8   JSR $94BD         ; Return Z set for both distances strictly below 1024.
03:9211   8   8   BNE $03:9217      ; Outside range selects the known $03:9219 shutdown.
03:9213   8   8   LDA $27
03:9215   8   8   BNE $03:9233      ; Any nonzero child HP proceeds to the wide path at $03:9233.
03:9217   8   8   SEP #$30          ; Normalize widths before shutdown.
```

### 03:92B1

Narrow phase eligibility precedes the existing $03:92CF shutdown or $03:92E9 draw.

```asm
; Source    M   X   Instruction       Interpretation
03:92B1   8   8   JSR $9561         ; Check the same world-coordinate exclusions first.
03:92B4   8   8   BCS $03:92CF
03:92B6   8   8   LDA $1F5D
03:92B9   8   8   BNE $03:92CF      ; The global inhibit still blocks a captured beam.
03:92BB   8   8   REP #$10
03:92BD   8  16   LDX $33           ; Fetch the linked body’s command.
03:92BF   8  16   LDA $003B,X
03:92C2   8  16   SEP #$10
03:92C4   8   8   BMI $03:92CF      ; A negative command shuts down before the player test.
03:92C6   8   8   LDA $09FF
03:92C9   8   8   BEQ $03:92CF      ; Test the raw player health byte for zero without masking its sign.
03:92CB   8   8   LDA $27
03:92CD   8   8   BNE $03:92E9      ; Only a nonzero part HP can continue to the active capture callback.
```

### 03:9375

Phase six waits for range first.

```asm
; Source    M   X   Instruction       Interpretation
03:9375   8   8   JSR $94BD         ; Test both distances.
03:9378   8   8   BEQ $03:937B      ; Z set permits the exclusion check.
03:937A   8   8   RTS
```

### 03:937B

Then wait for exclusion exit.

```asm
; Source    M   X   Instruction       Interpretation
03:937B   8   8   JSR $9561         ; Return carry set for an excluded player.
03:937E   8   8   BCC $03:9381      ; Carry clear selects the next initialization.
03:9380   8   8   RTS
```

### 03:9381

Rearm only.

```asm
; Source    M   X   Instruction       Interpretation
03:9381   8   8   STZ $03           ; The global inhibit and health are not retested on this visit.
03:9383   8   8   RTS
```

### 03:94BD

Absolute word differences in X then Y.

```asm
; Source    M   X   Instruction       Interpretation
03:94BD   8   8   REP #$20
03:94BF  16   8   LDA $09DD
03:94C2  16   8   SEC
03:94C3  16   8   SBC $05           ; Subtract child X from player X with binary word arithmetic.
03:94C5  16   8   BPL $03:94CB
03:94C7  16   8   EOR #$FFFF        ; Form magnitude for negative differences.
03:94CA  16   8   INC A
03:94CB  16   8   CMP #$0400
03:94CE  16   8   BCS $03:94E3      ; Unsigned magnitude 1024 is already outside.
03:94D0  16   8   LDA $09E0
03:94D3  16   8   SEC
03:94D4  16   8   SBC $08           ; Repeat for player minus child Y.
03:94D6  16   8   BPL $03:94DC
03:94D8  16   8   EOR #$FFFF
03:94DB  16   8   INC A
03:94DC  16   8   CMP #$0400
03:94DF  16   8   BCS $03:94E3      ; Both axes must pass.
03:94E1  16   8   BRA $03:9559      ; Tail to the shared Z-set return.
```

### 03:94E3

Distance rejection.

```asm
; Source    M   X   Instruction       Interpretation
03:94E3  16   8   BRL $03:955C      ; Tail to the common Z-clear return.
```

### 03:9561

Three eight-byte world-coordinate exclusion boxes.

```asm
; Source    M   X   Instruction       Interpretation
03:9561   8   8   SEP #$20
03:9563   8   8   LDX #$00          ; Begin with byte index zero.
03:9565   8   8   REP #$20
03:9567  16   8   LDA $09DD
03:956A  16   8   CMP $CD52,X       ; Compare player X to the inclusive left edge.
03:956D  16   8   BCC $03:9581
03:956F  16   8   CMP $CD54,X       ; The right edge is exclusive.
03:9572  16   8   BCS $03:9581
03:9574  16   8   LDA $09E0
03:9577  16   8   CMP $CD56,X       ; Compare player Y to the inclusive top edge.
03:957A  16   8   BCC $03:9581
03:957C  16   8   CMP $CD58,X       ; The bottom edge is exclusive.
03:957F  16   8   BCC $03:9593      ; Carry clear on this last comparison identifies membership.
03:9581  16   8   TXA
03:9582  16   8   CLC
03:9583  16   8   ADC #$0008        ; Advance by four words.
03:9586  16   8   AND #$00FF
03:9589  16   8   TAX
03:958A  16   8   CPX #$18          ; Offsets zero, eight and sixteen are visited.
03:958C  16   8   BCC $03:9567
03:958E  16   8   SEP #$20
03:9590   8   8   REP #$01          ; No match explicitly clears carry. X remains 24.
03:9592   8   8   RTS
```

### 03:9593

Matched row.

```asm
; Source    M   X   Instruction       Interpretation
03:9593  16   8   SEP #$21          ; Return with byte A and carry set, retaining X at the matching offset.
03:9595   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-sea-canthller.md`
- `docs/parity/native-code/x2/x2-shared-03963f.md`
- `docs/parity/native-code/x2/x2-shared-039671.md`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerSearchlight.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerPart.cs`
- `XSharp.Tests/SeaCanthllerSearchlightTests.cs`
- `XSharp.Tests/Fixtures/Enemies/sea-canthller-searchlight.csv`
- `docs/parity/native-code/x2/x2-pool-fa37-12.md`
- `docs/parity/native-code/x2/x2-pool-fa37-13.md`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerRoute.cs`
- `tools/parity/test_x2_bank03_sea_canthller.py`

## Open questions

- The test runs initialization for all eight child subtypes and observes the actual return site after their distinct callbacks. For the searchlight, probe the four boundary values around every X and Y edge. Each exclusion uses the half-open convention, absolute unsigned coordinates and no camera subtraction. Only the separate range test uses signed word differences. The rearm callback accepts ±1023 and rejects ±1024.
- Phase six checks range and exclusions alone. With the global inhibit still set the controlled sequence is 6 to 0, 0 to 2, then 2 to 6. No active beam request occurs on those three callbacks. The parent-wide teardown test at $03:9132 precedes this local machine.
- SeaCanthllerSearchlightControl.Advance represents the same three boxes relative to PlacementOffset. The tested original-stage case uses zero placement offset. Raw $09FF=$80 still passes the native narrow gate because the test is for zero. The C# caller supplies Alive and Health greater than zero. Reachability of that transient HP sign case in the scheduled encounter remains open.
