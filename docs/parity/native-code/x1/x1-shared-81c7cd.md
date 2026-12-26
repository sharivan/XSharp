# X1 — Launch Octopus escape, drain and captured player

X1 USA v1.0, $81:C7CD at headerless file offset $00C7CD. Holding step six follows the overlap and integer positioning path in x1-pool-f793-1d. A mapped press other than Start subtracts sixteen before the unconditional word decrement at $81:C7DA (file $00C7DA). Starting at sixteen with a press leaves $FFFF. Natural expiry on visit 481 follows fifteen possible drains, one every 32 visits. The boss can rise after expiry or a finishing hit. Only expiry subtracts eight from boss Y.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$03 | 1 | Boss whirlpool step. | `81:C85A` |
| Actor direct page | +$08 | 2 | Boss integer Y. Fraction +$07 untouched. | `81:C83D`, `81:C843` |
| Actor direct page | +$1C | 2 | Rise velocity. | `81:C854` |
| Actor direct page | +$27 | 1 | Boss health with high refresh bit. | `81:C800`, `81:C80C` |
| Actor direct page | +$34 | 2 | Escape duration. Starting value 481 at $81:C7A0. | `81:C7CD`, `81:C7D8`, `81:C7DA` |
| Actor direct page | +$3B | 1 | Drain clock, also used to suppress body contact while capturing. | `81:C7E0`, `81:C816`, `81:C84D` |
| Low WRAM | $0BCE | 1 | Damage submitted only for the finishing hit. | `81:C7EE` |
| Low WRAM | $0BCF | 1 | Player health with high refresh bit. | `81:C7E4`, `81:C7F9` |
| Low WRAM | $0BAA | 1 | Player action. | `81:829C` |
| Low WRAM | $0BAB | 1 | Player pose initialization latch. | `81:8B31`, `81:8B35` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:C7F2` | `2A 9F 84` | encoded | `84:9F2A` | `81:C7F1` | Prime hurt and apply damage. Even rounding two down to one kills a player with one HP. |
| `81:C7FD` | `14 9F 84` | encoded | `84:9F14` | `81:C7FC` | Reapply capture status and reset player action $16 to step zero. |
| `81:C811` | `CD 88 80` | encoded | `80:88CD` | `81:C810` | Queue CPU request $4F. |
| `81:C831` | `00 80 82` | encoded | `82:8000` | `81:C830` | Request with X=$0040 and Y a word offset. |
| `81:C838` | `79 9F 84` | encoded | `84:9F79` | `81:C837` | Release into player action eight. |
| `81:C84A` | `07 8F 84` | encoded | `84:8F07` | `81:C849` | Select group $76 pose eight. |
| `81:C865` | `00 80 82` | encoded | `82:8000` | `81:C864` | Request the base palette with byte A, word indexes. |
| `81:8B3A` | `07 8F 84` | encoded | `84:8F07` | `81:8B39` | Select player pose $45 without integrating either coordinate. |
| `81:8B3F` | `EA 8E 84` | encoded | `84:8EEA` | `81:8B3E` | Advance the pose. There is no player position write here. |
| `81:82B7` | `31 8B` | `81` | `81:8B31` | `81:829E` | Captured player pose. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:C7CD

D the boss, DBR $86, word A and byte indexes, binary arithmetic. The BEQ after $C7C9 REP keeps Z from ($0BE3 AND $EF) OR $0BE2.

```asm
; Source    M   X   Instruction       Interpretation
81:C7CD  16   8   LDA $34
81:C7CF  16   8   SEC
81:C7D0  16   8   SBC #$0010        ; One extra subtraction per nonzero mapped press word after masking, independent of button count.
81:C7D3  16   8   BCS $81:C7D8      ; No borrow includes equality. From sixteen store zero, allowing the next decrement to wrap.
81:C7D5  16   8   LDA #$0001        ; A borrow substitutes one for the intermediate value.
81:C7D8  16   8   STA $34
81:C7DA  16   8   DEC $34           ; The no-press route enters here directly. Decrement the full word.
81:C7DC  16   8   SEP #$20
81:C7DE   8   8   BEQ $81:C837      ; SEP preserves Z. Expiry takes priority over a drain due this visit.
```

### 81:C7E0

Only a remaining nonzero timer consumes a drain tick.

```asm
; Source    M   X   Instruction       Interpretation
81:C7E0   8   8   DEC $3B
81:C7E2   8   8   BNE $81:C818      ; Nonzero skips both HP writes.
81:C7E4   8   8   LDA $0BCF
81:C7E7   8   8   AND #$7F
81:C7E9   8   8   DEC A             ; For a live player, exactly one point selects the finishing hit.
81:C7EA   8   8   BNE $81:C7F7
81:C7EC   8   8   LDA #$02
81:C7EE   8   8   STA $0BCE         ; Pending damage two passes through the armor check.
81:C7F1   8   8   JSL $849F2A       ; Prime hurt and apply damage. Even rounding two down to one kills a player with one HP.
81:C7F5   8   8   BRA $81:C847      ; Skip healing and the eight-pixel boss lift.
```

### 81:C7F7

Surviving player.

```asm
; Source    M   X   Instruction       Interpretation
81:C7F7   8   8   ORA #$80
81:C7F9   8   8   STA $0BCF         ; Charge one point and mark for refresh. No armor division on this direct write.
81:C7FC   8   8   JSL $849F14       ; Reapply capture status and reset player action $16 to step zero.
81:C800   8   8   LDA $27
81:C802   8   8   AND #$7F
81:C804   8   8   INC A
81:C805   8   8   CMP #$21          ; For valid boss HP through 32, do not increase past 32.
81:C807   8   8   BCC $81:C80A
81:C809   8   8   DEC A
81:C80A   8   8   ORA #$80
81:C80C   8   8   STA $27           ; Mark for refresh even when already full.
81:C80E   8   8   LDA #$4F
81:C810   8   8   JSL $8088CD       ; Queue CPU request $4F.
81:C814   8   8   LDA #$20
81:C816   8   8   STA $3B           ; Restart the independent byte clock at 32.
```

### 81:C818

Ongoing hold, with or without a debit.

```asm
; Source    M   X   Instruction       Interpretation
81:C818   8   8   LDA $17
81:C81A   8   8   BPL $81:C836      ; Nonnegative image means no pending palette request.
81:C81C   8   8   AND #$7F
81:C81E   8   8   STA $17           ; Consume its sign bit.
81:C820   8   8   LDA $0F
81:C822   8   8   REP #$30
81:C824  16  16   AND #$007F        ; Use seven marker bits as an unsigned index, including on a negative marker.
81:C827  16  16   CLC
81:C828  16  16   ADC #$009F
81:C82B  16  16   ASL A             ; Double $009F plus that index for Y.
81:C82C  16  16   TAY
81:C82D  16  16   LDX #$0040
81:C830  16  16   JSL $828000       ; Request with X=$0040 and Y a word offset.
81:C834  16  16   SEP #$30
81:C836   8   8   RTS               ; Byte widths. Return through the attack dispatch for the weapon sweep.
```

### 81:C837

Timer expiry after the last integer position transfer.

```asm
; Source    M   X   Instruction       Interpretation
81:C837   8   8   JSL $849F79       ; Release into player action eight.
81:C83B   8   8   REP #$20
81:C83D  16   8   LDA $08
81:C83F  16   8   SEC
81:C840  16   8   SBC #$0008        ; Subtract eight pixels from the boss only. The player is still 32 below the pre-lift owner.
81:C843  16   8   STA $08
81:C845  16   8   SEP #$20
```

### 81:C847

Shared rise transition.

```asm
; Source    M   X   Instruction       Interpretation
81:C847   8   8   LDA #$08
81:C849   8   8   JSL $848F07       ; Select group $76 pose eight.
81:C84D   8   8   STZ $3B           ; Clear the capture clock before the calling body-contact decision.
81:C84F   8   8   REP #$20
81:C851  16   8   LDA #$0200
81:C854  16   8   STA $1C           ; Upward speed 512 subpixels per visit.
81:C856  16   8   SEP #$20
81:C858   8   8   LDA #$08
81:C85A   8   8   STA $03           ; Step eight. The extended collider remains until a later ceiling response.
81:C85C   8   8   REP #$10
81:C85E   8  16   LDY #$013E
81:C861   8  16   LDX #$0040
81:C864   8  16   JSL $828000       ; Request the base palette with byte A, word indexes.
81:C868   8  16   SEP #$10
81:C86A   8   8   RTS               ; Byte widths restored. $81:C539 still resolves the resistance row and tests weapons.
```

### 81:829C

Separate player visit. D=$0BA8 and DBR $86, byte widths.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02
81:829E   8   8   JMP ($82A1,X)     ; Action byte $16 selects the word at $81:82B7.
```

### 81:8B31

Player action $16, first visit or first visit after each debit.

```asm
; Source    M   X   Instruction       Interpretation
81:8B31   8   8   LDX $03
81:8B33   8   8   BNE $81:8B3E      ; An established pose advances instead.
81:8B35   8   8   INC $03           ; Mark initialization done.
81:8B37   8   8   LDA #$45
81:8B39   8   8   JSL $848F07       ; Select player pose $45 without integrating either coordinate.
81:8B3D   8   8   RTS
```

### 81:8B3E

Subsequent captured player visits.

```asm
; Source    M   X   Instruction       Interpretation
81:8B3E   8   8   JSL $848EEA       ; Advance the pose. There is no player position write here.
81:8B42   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f793-1d.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-service-80e596.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-launch-octopus.md`
- `XSharp.Bosses.X1/Controllers/LaunchOctopusControl.cs`
- `XSharp.Bosses.X1/Octopus.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `XSharp.Tests/X1LaunchOctopusControlTests.cs`
- `tools/parity/test_x1_bank81_actors.py`

## Open questions

- Regression case. After admission with 32 player HP and 25 boss HP, execute both handlers for 481 holds without input. The last debit at 480 leaves 17 and 32. With player fractions 17 and 233 and the boss at (128,112), positions through release are (32785,37097) player subpixels. The boss rises to integer Y=104. To reach the wrap boundary from 481, use 27 alternating non-Start presses followed by six neutral visits and another press.
- LaunchOctopusControl.Whirlpool agrees on timing, priority and lift. Octopus.OnThink passes integer Control.X and Control.Y + 32 to Player.SetCapturedPose, which assigns Origin. This would yield (32768,36864) subpixels for the same hold. The ROM writes only the integer parts at $0BAD and $0BB0, preserving the fractions at $0BAC and $0BAF. Compare the first free-fall update after releasing a player who entered with nonzero fractions.
- The probes isolate the player handler and boss with no active vortex child. Its last pull can separately change the X fraction. Verify ordering with the full projectile scan and compare physical host edges with mapped presses after remapping. Palette transfer, live stage timing and any equivalent X2 or X3 captures remain unverified.
