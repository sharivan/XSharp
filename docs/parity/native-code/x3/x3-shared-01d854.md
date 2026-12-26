# X3 — Full HP pickup requests around the reserve writes

$01:D854 (headerless file offset $00D854). Three command loads fill gaps in x3-sub-tanks. The following JSLs are repeated here to verify the operands against their common queue target. Item D, DBR $06, M8/X8. Dispatch $01:D820 uses +$03 as a byte offset into $01:D825. The exact low-seven HP equality branch at $01:D82D reaches the reserve scan only when $0A8E is zero. The full-HP path never enters the area hold used to restore player HP.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| CPU request | A low | 1 | $16 fill or delayed notification, $17 completion. The queue pairs each with zero and advances its cursor modulo 32. | `01:D854`, `01:D883`, `01:D925` |
| Reserve index | X | 1 | At the first call X is the slot offset 0..3. The delayed dispatch instead arrives with substate offset six. | `01:D856`, `01:D927` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:D857` | `2B 80 01` | encoded | `01:802B` | `01:D856` | Command ID $16 in A low. Return to $01:D85A. |
| `01:D886` | `2B 80 01` | encoded | `01:802B` | `01:D885` | Command ID $17 in A low. Return to $01:D889. |
| `01:D928` | `2B 80 01` | encoded | `01:802B` | `01:D927` | Command ID $16 in A low. Return to $01:D92B. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:D854

First request before changing reserve X.

```asm
; Source    M   X   Instruction       Interpretation
01:D854   8   8   LDA #$16          ; PHA at $D853 saved the eligible byte ($80..$8D). X still selects the first usable slot. Load $16 with N=Z=0.
01:D856   8   8   JSL $01802B       ; Queue before PLA, INC and the first STA $1FB7,X. The eligible slot survives the call.
```

### 01:D883

Completion after either store reaches $8E.

```asm
; Source    M   X   Instruction       Interpretation
01:D883   8   8   LDA #$17          ; Both BEQs at $D861 and $D86E test the stored byte. Reaching full on the first unit skips any second unit. Load $17 with N=Z=0.
01:D885   8   8   JSL $01802B       ; Follow the first request immediately, then branch to $D87E for +$01=4.
```

### 01:D925

Delayed request for a two-unit pickup with room left.

```asm
; Source    M   X   Instruction       Interpretation
01:D925   8   8   LDA #$16          ; D921 decremented +$26 to zero on the fourth later visit. The two reserve increments already occurred on contact. Load $16 with N=Z=0.
01:D927   8   8   JSL $01802B       ; Next branch goes straight to $D92E and $02:D928 for cleanup. No further reserve store.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-sub-tanks.md`
- `docs/parity/native-code/x1/x1-sub-tanks.md`
- `docs/parity/native-code/x2/x2-sub-tanks.md`
- `XSharp/Engine/SubTanks.cs`

## Open questions

- Regression. test_x3_life_successors admits X3/03 #15 at (1840,3360). After 14 player-free item passes it rests at Y=3353. At t0 supply a standing player with raw HP $90, capacity 16 and reserve $80. The queue gets $16, the reserve takes $81 then $82 and the actor sets +$03=6. Visits 1..3 do not change it. At t4 another $16 precedes slot cleanup. No player or device consumer is stepped.
- Comparison. Supply two holes, $8C and $80 in the four slots, cursor 30 and pickup parameter $80. X1 $82:E4DB, X2 $01:D59A and X3 $01:D820 wrap the cursor before the two stores to slot index two and then complete at offset zero. X1 uses IDs $0D/$2B, X2 and X3 use $16/$17. All three leave slot three intact. In X3 the low seven parameter bits choose one unit when nonzero. An initial $8D still produces both requests with one store. A blocked character or no usable slot skips both.
- XSharp. SubTanks.TryStoreSubTankHealth selects the first available reserve and clamps a combined sum. The generic path emits fill and conditional full notifications in that method. Compare the delayed non-full notification and actor retirement separately. This boundary checks CPU queue order only.
