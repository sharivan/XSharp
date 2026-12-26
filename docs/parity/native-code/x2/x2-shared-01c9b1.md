# X2 — Pararoid S-38 final item, bounds release and 180-visit defeat clock

Entry `$01:C9B1` at file offset `$00C9B1` in the unheadered image. X2 stage one type 3 ID $12 uses $01:C31A. After the lethal visit selects major mode four and clears +$02, $01:C981 uses that byte as an even offset. Its first visit initializes 180 and immediately spends one count. The terminal visit restores three camera words, requests item row one and frees the actor. D is the actor, DBR=$06, M/X=8/8 on entry and return. The regression uses D=$0D18 with the second encounter coordinates (4000,1888), entering through $00:D211.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D | +$02 | 1 | Even offset zero on entry and two during the countdown. | `01:C981`, `01:C990` |
| Actor D | +$2C | 1 | Predecrement countdown. With time remaining, $01:C347 suppresses presentation on odd logic ticks. | `01:C98C`, `01:C9B1`, `01:C9B3` |
| WRAM | $7F:CDB1 | 6 | Three saved words in max X, min Y, max Y order. | `01:C9B7`, `01:C9BE`, `01:C9C5` |
| Low WRAM | $1E70 | 2 | Maximum X restored on the final visit. | `01:C9BB` |
| Low WRAM | $1E78 | 2 | Minimum Y restored on the final visit. | `01:C9C2` |
| Low WRAM | $1E7E | 2 | Maximum Y restored on the final visit. | `01:C9C9` |
| Low WRAM | $09D6 | 2 | Seed for the effect draws and the terminal row-one draw. | `01:C9AD`, `01:C9D0` |
| Low WRAM | $1518 + 48i | 48 | First free item slot among sixteen. Position words come from the actor before cleanup. | `01:C9D0`, `01:C9D4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:C986` | `8A C9` | `01` | `01:C98A` | `01:C983` | Load 180, select step two and join the common countdown. |
| `01:C988` | `92 C9` | `01` | `01:C992` | `01:C983` | Later visits skip initialization. |
| `01:C9AE` | `0B E1 08` | encoded | `08:E10B` | `01:C9AD` | The masked producer tests $09CC low nibble for command and position draws. It restores A8/X8. |
| `01:C9D1` | `F5 DF 08` | encoded | `08:DFF5` | `01:C9D0` | A8=1 selects the second row of eight weights at $06:B09E. This consumes a draw even if no item slot is free. |
| `01:C9D5` | `5C DB 00` | encoded | `00:DB5C` | `01:C9D4` | Clear words +$00,+$02,+$0E. The caller at $01:C323 can now observe mode zero and the final display test suppresses submission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:C981

Select the first or a later defeat visit.

```asm
; Source    M   X   Instruction       Interpretation
01:C981   8   8   LDX $02
01:C983   8   8   JMP ($C986,X)     ; Use +$02 directly as a byte displacement in bank $01.
```

### 01:C98A

Seed the byte counter once.

```asm
; Source    M   X   Instruction       Interpretation
01:C98A   8   8   LDA #$B4
01:C98C   8   8   STA $2C           ; Initialize +$2C to 180.
01:C98E   8   8   LDA #$02
01:C990   8   8   STA $02           ; The next dispatch enters at $C992. The current one falls through.
```

### 01:C992

Enter the previously reviewed $01:C994 argument setup.

```asm
; Source    M   X   Instruction       Interpretation
01:C992   8   8   REP #$20          ; A16 loads offset (−4,0) and mask $0010 on both axes. X remains eight bits.
```

### 01:C9AD

Count after the effect gate. Restore and select an item on zero.

```asm
; Source    M   X   Instruction       Interpretation
01:C9AD   8   8   JSL $08E10B       ; The masked producer tests $09CC low nibble for command and position draws. It restores A8/X8.
01:C9B1   8   8   DEC $2C           ; Decrement on every admitted visit, including the first and any without an effect.
01:C9B3   8   8   BNE $01:C9D8      ; Z clear returns to the outer actor code with the countdown still running.
01:C9B5   8   8   REP #$20
01:C9B7  16   8   LDA $7FCDB1       ; Load saved maximum X as a word. Leave $1E6E, the arena left limit, in place.
01:C9BB  16   8   STA $1E70
01:C9BE  16   8   LDA $7FCDB3       ; Restore the saved upper Y limit.
01:C9C2  16   8   STA $1E78
01:C9C5  16   8   LDA $7FCDB5       ; Restore the saved lower Y limit.
01:C9C9  16   8   STA $1E7E
01:C9CC  16   8   SEP #$20
01:C9CE   8   8   LDA #$01
01:C9D0   8   8   JSL $08DFF5       ; A8=1 selects the second row of eight weights at $06:B09E. This consumes a draw even if no item slot is free.
01:C9D4   8   8   JSL $00DB5C       ; Clear words +$00,+$02,+$0E. The caller at $01:C323 can now observe mode zero and the final display test suppresses submission.
01:C9D8   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-pool-f653-02.md`
- `docs/enemies/native/pararoid-s38-source.json`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Arena.cs`
- `XSharp.Tests/PararoidS38OpeningTests.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `tools/parity/test_x2_bank01_actors.py`

## Open questions

- The pararoid_defeat_samples test starts with seed $1234. Logic ticks 0..179 yield twelve effect gates consuming 36 draws. The final visit starts at $C6AB, takes draw 37 to $54FF and places ID four at $1518 with the actor coordinates. Ticks 13..192 put the final effect gate on the terminal visit. Its three draws precede the same item draw. The frozen room and isolated dispatch exclude unrelated RNG consumers.
- For all 256 low draw bytes, row one selects ID $02 subtype $02 at 0..59, $02/$00 at 60..144, $01/$01 at 145..194, $01/$00 at 195..239 and ID $04 at 240..255. That last producer leaves the existing subtype byte alone. A full sixteen-slot item pool still consumes the draw and retires the actor. A forced zero countdown wraps to 255 before the test.
- PararoidS38Arena.DefeatEffect and AdvanceDefeat use the matching cadence, duration and bounds policy. The source path through PararoidS38.OnBreak returns false after BeginDefeat. Sprite.Break then skips Enemy.OnBroke and its DropItems hook. AdvanceDefeat calls RestoreBounds and body.Kill without an explicit row-one transaction. Check the final seed and pickup in a live engine fight. This source comparison leaves other callbacks and X1/X3 defeat paths open.
