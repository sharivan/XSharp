# X2 — Shoryuken directional prefix, expiry and action acceptance

Entry `$08:C52E` at file offset `$04452E` in the unheadered image. The $08:95FF JSR precedes the buster dispatcher. It uses D=$09D8, DBR=$06 and M8/X8. The byte at +$7F is a direct even offset in a four-word bank-$08 table. The prefix is forward alone, Down alone, then Down plus forward. The first and third comparisons sample +$69 bit $40 independently. Every accepted direction writes the next phase and reloads +$80 to twenty. Every noninitial phase decrements the timer first. A transition to zero clears the phase, yet the current comparison still runs. The final phase uses the previously reviewed press or release test and admission checks at $08:C592. A success installs action $42, sets +$7E bit zero and clears +$7F without clearing the residual timer.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at $09D8 | +$37 | 1 | Current high input byte. Low nibble is the direction mask. | `08:C546`, `08:C55E`, `08:C580`, `08:C59A` |
| Player at $09D8 | +$39 | 1 | Previous high input byte. | `08:C598`, `08:C59C` |
| Player at $09D8 | +$3B | 1 | Pressed high input byte, including synthesized inputs. | `08:C5A2`, `08:C5A4` |
| Player at $09D8 | +$69 | 1 | Direction bit $40, read separately on phases zero and four. | `08:C53D`, `08:C577` |
| Player at $09D8 | +$7E | 1 | Bit zero set on action acceptance. | `08:C5B4` |
| Player at $09D8 | +$7F | 1 | Byte offsets zero, two, four and six. | `08:C52E`, `08:C551`, `08:C55C`, `08:C568`, `08:C573`, `08:C58B`, `08:C596`, `08:C5B6` |
| Player at $09D8 | +$80 | 1 | Twenty eligible visits for each noninitial phase. | `08:C555`, `08:C558`, `08:C56C`, `08:C56F`, `08:C58F`, `08:C592` |
| Low WRAM | $0000 | 1 | Forward or diagonal mask for the current phase. | `08:C543`, `08:C54A`, `08:C57D`, `08:C584` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:C533` | `3B C5` | `08` | `08:C53B` | `08:C530` | Offset 0. Forward. |
| `08:C535` | `58 C5` | `08` | `08:C558` | `08:C530` | Offset 2. Down. |
| `08:C537` | `6F C5` | `08` | `08:C56F` | `08:C530` | Offset 4. Forward and Down. |
| `08:C539` | `92 C5` | `08` | `08:C592` | `08:C530` | Offset 6. Shot edge and eligibility. |
| `08:9600` | `2E C5` | `08` | `08:C52E` | `08:95FF` | Process one admitted command input. |
| `08:C5A9` | `B9 C5` | `08` | `08:C5B9` | `08:C5A8` | The original gate returns Z set when admitted. |
| `08:C5B0` | `64 C6` | `08` | `08:C664` | `08:C5AF` | Select action $42 and clear its phase. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:95FF

Before the $08:BBD1 weapon update.

```asm
; Source    M   X   Instruction       Interpretation
08:95FF   8   8   JSR $C52E         ; Process one admitted command input.
```

### 08:C52E

Short indexed dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:C52E   8   8   LDX $7F           ; Load the existing even phase offset.
08:C530   8   8   JMP ($C533,X)     ; Dispatch through the table in the program bank. No index validation here.
```

### 08:C53B

Phase zero. Only the four direction bits participate.

```asm
; Source    M   X   Instruction       Interpretation
08:C53B   8   8   LDA #$01
08:C53D   8   8   BIT $69           ; V reads facing from bit six.
08:C53F   8   8   BVS $08:C543
08:C541   8   8   LDA #$02          ; Use left mask two when V is clear.
08:C543   8   8   STA $0000         ; Hold the required direction in absolute scratch.
08:C546   8   8   LDA $37
08:C548   8   8   AND #$0F          ; Ignore all non-direction bits.
08:C54A   8   8   CMP $0000         ; Compare exactly. Extra directions fail.
08:C54D   8   8   BNE $08:C557
08:C54F   8   8   LDA #$02
08:C551   8   8   STA $7F           ; Set offset two.
08:C553   8   8   LDA #$14
08:C555   8   8   STA $80           ; Start the first twenty-update window.
08:C557   8   8   RTS
```

### 08:C558

Phase two. A matching Down can win on the expiry visit.

```asm
; Source    M   X   Instruction       Interpretation
08:C558   8   8   DEC $80           ; Consume one update.
08:C55A   8   8   BNE $08:C55E
08:C55C   8   8   STZ $7F           ; Expire to offset zero without returning.
08:C55E   8   8   LDA $37
08:C560   8   8   AND #$0F
08:C562   8   8   CMP #$04          ; Require Down alone.
08:C564   8   8   BNE $08:C56E
08:C566   8   8   LDA #$04
08:C568   8   8   STA $7F           ; Move to the diagonal phase.
08:C56A   8   8   LDA #$14
08:C56C   8   8   STA $80           ; Restart the timer at twenty.
08:C56E   8   8   RTS
```

### 08:C56F

Phase four. Facing is sampled again.

```asm
; Source    M   X   Instruction       Interpretation
08:C56F   8   8   DEC $80
08:C571   8   8   BNE $08:C575
08:C573   8   8   STZ $7F           ; Expiry likewise permits a final comparison.
08:C575   8   8   LDA #$05          ; Use Down and right when V is set.
08:C577   8   8   BIT $69
08:C579   8   8   BVS $08:C57D      ; Check V from the current facing byte.
08:C57B   8   8   LDA #$06          ; Use Down and left otherwise.
08:C57D   8   8   STA $0000
08:C580   8   8   LDA $37
08:C582   8   8   AND #$0F
08:C584   8   8   CMP $0000         ; Match the exact low nibble.
08:C587   8   8   BNE $08:C591
08:C589   8   8   LDA #$06
08:C58B   8   8   STA $7F           ; Enter the final input phase.
08:C58D   8   8   LDA #$14
08:C58F   8   8   STA $80           ; Allow twenty attack-edge visits.
08:C591   8   8   RTS
```

### 08:C592

Final phase from the existing weapon review.

```asm
; Source    M   X   Instruction       Interpretation
08:C592   8   8   DEC $80
08:C594   8   8   BNE $08:C598
08:C596   8   8   STZ $7F           ; Expiry still falls through to the edge check.
08:C598   8   8   LDA $39           ; Start with the previous held high byte.
08:C59A   8   8   EOR $37
08:C59C   8   8   AND $39           ; Compute previous AND NOT current.
08:C59E   8   8   BIT #$40
08:C5A0   8   8   BNE $08:C5A8      ; A shot release is sufficient.
08:C5A2   8   8   LDA $3B
08:C5A4   8   8   BIT #$40          ; Otherwise require the pressed bit.
08:C5A6   8   8   BEQ $08:C5B8
08:C5A8   8   8   JSR $C5B9         ; The original gate returns Z set when admitted.
08:C5AB   8   8   BNE $08:C5B8
08:C5AD   8   8   LDA #$42
08:C5AF   8   8   JSR $C664         ; Select action $42 and clear its phase.
08:C5B2   8   8   LDA #$01
08:C5B4   8   8   TSB $7E           ; Set the player marker bit.
08:C5B6   8   8   STZ $7F           ; Clear the command phase and retain the remaining time.
08:C5B8   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-pool-f90d-04.md`
- `XSharp/Engine/Players/FightingTechniqueCommandControl.cs`
- `XSharp/Engine/Entities/PlayerShoryuken.cs`
- `XSharp.Tests/FightingTechniqueCommandTests.cs`
- `tools/parity/test_x2_bank08_player.py`

## Open questions

- The existing FightingTechniqueCommandControl implements the X2 prefix separately from the X1 order of Down, Down plus forward, forward. The probe verifies all sixteen initial direction masks for each orientation. It also changes facing between the first and third accepted directions. The accepted match follows the later facing.
- Test all three transitions on the twentieth eligible visit, plus a press, a release and a held button without an edge. The real action selector accepts only $00, $02, $04, $0A and $14 among the even actions below $60, with raw HP $20, ownership bit $80 and all three inhibit bytes clear. A first-visit success retains nineteen at +$80.
- The host adapter derives native action, current ownership and inhibit flags from player and engine state. Verify actor ordering on a simultaneous weapon expiration and command edge. The test supplies those bytes directly and checks through the real action selection. It does not execute the subsequent uppercut motion.
