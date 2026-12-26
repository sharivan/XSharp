# X3 — Charged Tornado Fang admission, failed reservation and pose recovery

$04:B7C5 (headerless file offset $0237C5). The X3 player prepass checks charged Tornado Fang after the charged Parasitic Bomb check, before primary phase dispatch. The drill requires a whole energy point. This entry spends no energy. A qualifying upward dash is cancelled before the slot search. Even a full pool reaches the same command, pose recovery and stock reset as a successful reservation. Pending code $EC independently calls $04:A7D0 (file $0227D0) without the stock reset tail. Both routes use D=$09D8, DBR=$06, M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player $09D8 | +$02 | 2 | Action and substate. $68 and $6A are cancelled before allocation succeeds or fails. | `04:B7C5`, `04:B7FD`, `04:B807` |
| Player $09D8 | +$33 | 1 | Selection $10 is Tornado Fang. | `04:B7CB`, `04:B7CD` |
| Player $09D8 | +$35 | 1 | General count. Requires zero and increments on success. | `04:B7D1`, `04:B812` |
| Player $09D8 | +$37 | 1 | Bit zero controls whether $1F71 is inspected. | `04:B7DF`, `04:B7E3` |
| Player $09D8 | +$58 | 1 | Charge phase must be nonzero. | `04:B7D5`, `04:B7D7` |
| Player $09D8 | +$5B | 1 | Blink level must equal one. | `04:B7D9`, `04:B7DB` |
| Player $09D8 | +$C4 | 1 | Drill count tested twice around the optional shared predicate. | `04:B7E8`, `04:B7F2`, `04:B814` |
| Resource word $1FC9 | +$01 | 1 | Whole energy in the low six bits. Neither byte is debited by this service. | `04:B7F6`, `04:B7F9` |
| Weapon record X | +$00 | 1 | Byte activation after a free word is found. | `04:B816` |
| Weapon record X | +$0A | 2 | Actor and argument bytes $17 and zero. | `04:B81B`, `04:B81E` |
| Player $09D8 | +$A3 | 1 | Pending code $EC can independently request the command and pose service. | `04:8213`, `04:821C`, `04:823A` |
| Player $09D8 | +$50 | 1 | Negative on entry to recovery, then set to sixteen. | `04:A7D6`, `04:A7DD` |
| Player $09D8 | +$6F | 1 | Bias removed from +$AD before the selector is reinstalled. | `04:A7E2`, `04:A7E5`, `04:A7EA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8052` | `C5 B7` | `04` | `04:B7C5` | `04:8051` | Charged drill. |
| `04:B7ED` | `63 B1 01` | encoded | `01:B163` | `04:B7EC` | Existing projectile predicate. |
| `04:B808` | `5B A7` | `04` | `04:A75B` | `04:B807` | Set ordinary airborne action. |
| `04:B80D` | `C4 D8 02` | encoded | `02:D8C4` | `04:B80C` | Word-header scan. |
| `04:B824` | `D0 A7` | `04` | `04:A7D0` | `04:B823` | Common completion. |
| `04:8218` | `D4 A6` | `04` | `04:A6D4` | `04:8217` | Pending code admission. |
| `04:8223` | `D0 A7` | `04` | `04:A7D0` | `04:8222` | Accepted $EC. |
| `04:A7D3` | `2B 80 01` | encoded | `01:802B` | `04:A7D2` | Command three. |
| `04:A7E0` | `3C A6` | `04` | `04:A63C` | `04:A7DF` | Ordinary family. |
| `04:A7E8` | `F4 B8` | `04` | `04:B8F4` | `04:A7E7` | Corrected animation selector. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:804E

Player prepass.

```asm
; Source    M   X   Instruction       Interpretation
04:804E   8   8   JSR $B753         ; The selection $04 procedure uses the same cancellation tail. Its separate actor and targeting review covers this call.
04:8051   8   8   JSR $B7C5         ; The selection $10 procedure runs before the primary dispatch.
04:8054   8   8   LDX $01
04:8056   8   8   JSR ($80BF,X)
```

### 04:B7C5

Eligibility, cancellation and reservation.

```asm
; Source    M   X   Instruction       Interpretation
04:B7C5   8   8   LDA $02
04:B7C7   8   8   CMP #$2C
04:B7C9   8   8   BEQ $04:B828      ; Action $2C vetoes all further work.
04:B7CB   8   8   LDA $33
04:B7CD   8   8   CMP #$10
04:B7CF   8   8   BNE $04:B828
04:B7D1   8   8   LDA $35
04:B7D3   8   8   BNE $04:B828      ; A nonzero general projectile count vetoes even the cancellation checks below.
04:B7D5   8   8   LDA $58
04:B7D7   8   8   BEQ $04:B828
04:B7D9   8   8   LDA $5B
04:B7DB   8   8   CMP #$01
04:B7DD   8   8   BNE $04:B828      ; Require a nonzero charge phase and a blink level exactly one.
04:B7DF   8   8   BIT $37           ; A is still one. BIT tests held bit zero for Z here. The independent $01:B117 predicate tests held bit six.
04:B7E1   8   8   BNE $04:B7E8
04:B7E3   8   8   LDA $1F71
04:B7E6   8   8   BNE $04:B7B6      ; A nonzero global with bit zero clear goes straight to the six clears at $B7B6, bypassing the pose and command helper.
04:B7E8   8   8   LDA $C4
04:B7EA   8   8   BEQ $04:B7F2
04:B7EC   8   8   JSL $01B163       ; Only a nonzero drill count enters this shared predicate. See x3-pool-f7a8-11 for the actual reset list.
04:B7F0   8   8   BEQ $04:B828      ; Return on Z. Action $3A with held bit six gives equality without the four-field reset. A released shot can instead cause the partial reset and command.
04:B7F2   8   8   LDA $C4           ; A Z-clear result still cannot allocate while this count remains nonzero.
04:B7F4   8   8   BNE $04:B828
04:B7F6   8   8   LDA $1FCA
04:B7F9   8   8   AND #$3F          ; Ignore both flags and the fractional byte. A whole point is sufficient.
04:B7FB   8   8   BEQ $04:B828
04:B7FD   8   8   LDA $02
04:B7FF   8   8   CMP #$68
04:B801   8   8   BEQ $04:B807
04:B803   8   8   CMP #$6A
04:B805   8   8   BNE $04:B80A
04:B807   8   8   JSR $A75B         ; Actions $68 and $6A become $08, clear the substate and store eight to +$2F before checking capacity.
04:B80A   8   8   REP #$10
04:B80C   8  16   JSL $02D8C4       ; Search nine $40-byte records at $10D8 through $12D8 by their entire header word. Return M8/X16, Z set on success.
```

### 04:B810

Reservation and common completion.

```asm
; Source    M   X   Instruction       Interpretation
04:B810   8  16   BNE $04:B821      ; A full pool skips both counts and every slot write, but still consumes the charge.
04:B812   8  16   INC $35
04:B814   8  16   INC $C4           ; Increment both counts only on success.
04:B816   8  16   INC $0000,X       ; The zero header guarantees byte activation one. Index X addresses the selected record.
04:B819   8  16   LDA #$17
04:B81B   8  16   STA $000A,X       ; Actor $17 with argument zero. The attachment and sustain paths are covered by x3-tornado-fang.
04:B81E   8  16   STZ $000B,X
04:B821   8  16   SEP #$10          ; Narrow both indexes before calling the command and pose helper.
04:B823   8   8   JSR $A7D0
04:B826   8   8   BRA $04:B7B6      ; Always clear +$8E, +$8F, +$B7, +$58, +$5B and +$5A via $B7B6. Its JMP $B6D6 returns to the player prepass with both widths narrow.
```

### 04:B828

Early return.

```asm
; Source    M   X   Instruction       Interpretation
04:B828   8   8   RTS               ; N/Z follow the last guard, including the $01:B163 result for a nonzero count. No register result is consumed by the caller.
```

### 04:8213

Independent pending-request caller.

```asm
; Source    M   X   Instruction       Interpretation
04:8213   8   8   LDA $A3
04:8215   8   8   BPL $04:823C
04:8217   8   8   JSR $A6D4         ; The x3-actor-01 predicate rejects $EC in actions $0C and $58, leaving it pending.
04:821A   8   8   BEQ $04:823C
04:821C   8   8   LDA $A3
04:821E   8   8   CMP #$EC
04:8220   8   8   BNE $04:8227      ; Other accepted codes install an action through the separate $8227 path.
04:8222   8   8   JSR $A7D0
04:8225   8   8   BRA $04:823A      ; On accepted $EC clear the request without the ordinary action store.
```

### 04:823A

Acknowledgement.

```asm
; Source    M   X   Instruction       Interpretation
04:823A   8   8   STZ $A3           ; Clear the accepted pending code before the next player service.
```

### 04:A7D0

Command on every admitted call.

```asm
; Source    M   X   Instruction       Interpretation
04:A7D0   8   8   LDA #$03
04:A7D2   8   8   JSL $01802B       ; Send command three before examining the pose byte.
04:A7D6   8   8   LDA $50
04:A7D8   8   8   BMI $04:A7DB
04:A7DA   8   8   RTS               ; For a nonnegative pose, RTS returns A low=pose and N/Z from the load.
```

### 04:A7DB

Negative pose recovery.

```asm
; Source    M   X   Instruction       Interpretation
04:A7DB   8   8   LDA #$10
04:A7DD   8   8   STA $50           ; Replace the signed marker with $10.
04:A7DF   8   8   JSR $A63C         ; Choose the ordinary animation family using the character and armor.
04:A7E2   8   8   LDA $AD
04:A7E4   8   8   SEC
04:A7E5   8   8   SBC $6F           ; Subtract the old pose bias in byte arithmetic with carry set.
04:A7E7   8   8   JSR $B8F4         ; Cache the corrected selector in +$AD and enter $04:B967. The animation setup preserves the subtraction flags with PHP and PLP.
04:A7EA   8   8   STZ $6F           ; Clear the bias only after setup. STZ preserves C, V, N and Z. A, X and Y are scratch, D and DBR preserved.
04:A7EC   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-01.md`
- `docs/parity/native-code/x3/x3-service-04a63c.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-11.md`
- `docs/parity/native-code/x3/x3-tornado-fang.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `XSharp/Engine/NativeTornadoFang.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `XSharp/Engine/Entities/PlayerSpecialWeaponCharge.cs`

## Open questions

- Regression. Vary the held bits independently, test flag-only and fractional energy, isolate the existing-count predicate, force each free index and then a full pool. Observe the command before cleanup. Exercise pending $EC in both rejected actions and inspect the accepted animation pointer.
- TornadoFangActivationCost returns zero for the charged drill, consistent with this admission path. UpdateChargedSpecialWeaponInput places CancelBusterCharge and upward dash cancellation inside successful TryFireSelectedWeapon. FireTornadoFang returns false without capacity. The native path already changed the action and clears the charge on that failure. Compare one exhausted-pool frame under matching equipment and input.
- With synthetic +$8E=1, +$58=8 and +$5B=1, the $04:804B shoulder pass selects the drill and reaches creation before the next phase dispatch. Changing +$8E alone to zero consumes the blink level and prevents creation. A live recording should check whether these fields coexist. In particular, a nonzero drill count with a zero general count needs a live trace before attributing a normal gameplay effect. Command arguments are intercepted at the CPU boundary.
