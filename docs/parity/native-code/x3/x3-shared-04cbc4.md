# X3 — Actor overlap search with an explicit self exclusion

$04:CBC4 (headerless file offset $024BC4). At D=the source actor, clear its HP marker before any gate. Search the 15 actor slots in order. The first matching candidate returns its ID in A and its full address at $00:0000. The adjacent projectile search uses a different contract. The direct tests do not establish a natural X3 caller.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$27 | 1 | HP byte with the high bit always cleared on entry. | `04:CBC6`, `04:CBCA` |
| Actor at D | +$30 | 1 | Any nonzero value blocks this source. | `04:CBCE` |
| Actor at D | +$0E | 1 | Require a nonzero prior status. | `04:CBD2` |
| Candidate at X | +$00 | 1 | Active byte. No flag-$40 exclusion. | `04:CBE6` |
| Candidate at X | +$30 | 1 | Candidate-side receiver lock. | `04:CBEB` |
| Candidate at X | +$0A | 1 | Returned actor ID. | `04:CBF6` |
| Low WRAM | $0000 | 2 | Temporary source address and final hit pointer. Comparator scratch on some misses. | `04:CBDC`, `04:CBE1`, `04:CBF9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:CBF1` | `5C CC 04` | encoded | `04:CC5C` | `04:CBF0` | Descriptor intersection with D at source and X at candidate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:CBC4

Mask source HP, check the source locks and select the first slot.

```asm
; Source    M   X   Instruction       Interpretation
04:CBC4   8   8   REP #$10          ; The direct entry uses M8, D at the source and DBR=$06 for the comparator. Widen indexes. The initial accumulator width is essential.
04:CBC6   8  16   LDA $27
04:CBC8   8  16   AND #$7F
04:CBCA   8  16   STA $27           ; Persist only the low seven bits before checking for zero. This also runs on a locked or unsubmitted source.
04:CBCC   8  16   BEQ $04:CC0B
04:CBCE   8  16   LDA $30
04:CBD0   8  16   BNE $04:CC0B      ; Nonzero +$30 suppresses all candidates.
04:CBD2   8  16   LDA $0E
04:CBD4   8  16   BEQ $04:CC0B      ; Any nonzero byte at +$0E admits the scan.
04:CBD6   8  16   LDX #$0D18        ; First of 15 slots at $0D18 plus 64 times the index.
```

### 04:CBD9

Publish source D for CPX, then return the first matching candidate.

```asm
; Source    M   X   Instruction       Interpretation
04:CBD9   8  16   REP #$20
04:CBDB  16  16   TDC
04:CBDC  16  16   STA $0000         ; Use the low WRAM mirror. Restage D on every iteration because the comparator reuses this scratch.
04:CBDF  16  16   SEP #$20
04:CBE1   8  16   CPX $0000
04:CBE4   8  16   BEQ $04:CBFF      ; Skip the exact address of the source actor.
04:CBE6   8  16   LDA $0000,X
04:CBE9   8  16   BEQ $04:CBFF      ; An active candidate needs a nonzero first byte. Bit 6 is accepted.
04:CBEB   8  16   LDA $0030,X
04:CBEE   8  16   BNE $04:CBFF      ; Check the candidate receiver lock independently. Its previous submission byte and HP are not checked.
04:CBF0   8  16   JSL $04CC5C       ; Use the shared descriptor test. Carry clear skips a miss or absent descriptor.
04:CBF4   8  16   BCC $04:CBFF
04:CBF6   8  16   LDA $000A,X       ; Load the ID after carry is set. N and Z describe the ID, including the synthetic zero-ID case.
04:CBF9   8  16   STX $0000         ; Store the full pointer before SEP truncates X.
04:CBFC   8  16   SEP #$10
04:CBFE   8   8   RTL
```

### 04:CBFF

Advance by $40 without testing the exclusive boundary.

```asm
; Source    M   X   Instruction       Interpretation
04:CBFF   8  16   REP #$21          ; Widen A and clear C before adding the stride.
04:CC01  16  16   TXA
04:CC02  16  16   ADC #$0040
04:CC05  16  16   TAX
04:CC06  16  16   CMP #$10D8
04:CC09  16  16   BCC $04:CBD9      ; The last admissible base is $1098. The back edge enters with M16 and X16, then repeats REP.
```

### 04:CC0B

Return with Z set.

```asm
; Source    M   X   Instruction       Interpretation
04:CC0B  16  16   SEP #$32          ; SEP sets both byte widths and forces Z. A, N, C and the scratch pointer do not uniquely identify all failures.
04:CC0D   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x1/x1-actor-compressor.md`
- `docs/parity/native-code/x2/x2-actor-gas-pipe.md`
- `XSharp/Engine/Entities/INativeProjectileContact.cs`

## Open questions

- Regression in test_x3_frost_scan.py. A locked second slot and a third just outside the box let flag-$41 ID $A5 in the last slot return A=$A5, pointer $1098 and X=$98. Advancing the target by one pixel gives the full 15-iteration miss. A zero-ID control still writes the pointer but also sets Z.
- The same first-match and HP-mask controls pass at X1 $84:9B7E and X2 $08:D7D5. X1 starts its actor array at $0E68. In X3 neither long mirror appears in the image and there is no bank-$04 word $CBC4. An indirect or derived reference remains possible.
- XSharp IEnemyProjectile exposes filtering for a different scan. The actor helper has no destructive projectile-response logic. A gameplay comparison needs a demonstrated X3 caller and its use of the ID or pointer.
