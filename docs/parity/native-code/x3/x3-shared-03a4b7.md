# X3 — Ride Armor warning reloads the old interval and reaches destruction on visit 494

$03:A4B7 (headerless file offset $01A4B7). With both timer bytes seeded to 30 and a continuous warning path, X3 Ride Armor flashes after 30, 30, 29, 28, …, 2 admitted visits. The first event occurs at 30, the next at 60 and the thirtieth at 494. The last reload stores one but the phase changes immediately. The active caller invokes the destruction dispatcher on that same visit. The managed countdown currently expires at 465. D=$0CC8, DBR=$06, M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle $0CC8 | +$0B | 1 | Bit seven enables this countdown. Other bits coexist with the warning. | `03:948B`, `03:A4B7`, `03:A4B9` |
| Vehicle $0CC8 | +$11 | 1 | Live attribute byte. Each expiration clears mask $0E. | `03:94AD`, `03:A4C1`, `03:9412` |
| Vehicle $0CC8 | +$27 | 1 | Remaining health sampled after contact. | `03:9485`, `03:9487` |
| Vehicle $0CC8 | +$32 | 1 | Countdown decremented before testing, then reloaded from the old interval. | `03:9496`, `03:A4BB`, `03:A4C5` |
| Vehicle $0CC8 | +$47 | 1 | Interval copied before decrement. | `03:9494`, `03:A4C3`, `03:A4C7` |
| Vehicle $0CC8 | +$4C | 1 | Damage request bit five, cleared at the end of the pass. | `03:947F`, `03:9481`, `03:940A` |
| Vehicle $0CC8 | +$3E | 1 | Destruction substate. Zero admits the ordinary pass, two enters destruction setup. | `03:94DC`, `03:A4CD`, `03:9510` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:949B` | `78 A6` | `03` | `03:A678` | `03:949A` | Response effect. |
| `03:94A0` | `2B 80 01` | encoded | `01:802B` | `03:949F` | Command. |
| `03:94FF` | `B7 A4` | `03` | `03:A4B7` | `03:94FE` | Warning tick. |
| `03:950D` | `11 D6 02` | encoded | `02:D611` | `03:950C` | Optional submission. |
| `03:9511` | `D0 A4` | `03` | `03:A4D0` | `03:9510` | Destruction dispatch. |
| `03:9514` | `4E A4` | `03` | `03:A44E` | `03:9513` | Late bounds. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:947F

Vehicle damage response after the existing $04:CE8F producer.

```asm
; Source    M   X   Instruction       Interpretation
03:947F   8   8   LDA $4C
03:9481   8   8   BIT #$20          ; Check the pending damage bit set by the contact service.
03:9483   8   8   BEQ $03:94AF
03:9485   8   8   LDA $27
03:9487   8   8   BNE $03:949A      ; With remaining health skip the warning seed but still request the response effect.
03:9489   8   8   LDA #$80
03:948B   8   8   TSB $0B           ; Zero health sets +$0B bit seven.
03:948D   8   8   LDA #$04
03:948F   8   8   TSB $1FE1         ; Set the global bit independently of remaining per-slot counters.
03:9492   8   8   LDA #$1E
03:9494   8   8   STA $47           ; Initial interval 30.
03:9496   8   8   STA $32           ; Initial countdown also 30.
03:9498   8   8   STZ $26           ; Clear the regular damage cooldown.
03:949A   8   8   JSR $A678         ; The existing linked-effect allocator runs on both damage paths.
03:949D   8   8   LDA #$0D
03:949F   8   8   JSL $01802B
03:94A3   8   8   LDA #$02
03:94A5   8   8   TSB $0B           ; Mark the response active and start recoil.
03:94A7   8   8   LDA #$02
03:94A9   8   8   STA $40
03:94AB   8   8   LDA #$0E
03:94AD   8   8   TRB $11           ; Mask bits one through three of the live attributes.
```

### 03:94DC

Later gate in the same pass.

```asm
; Source    M   X   Instruction       Interpretation
03:94DC   8   8   LDA $3E
03:94DE   8   8   BNE $03:9510      ; Any nonzero destruction phase jumps to $9510, bypassing the ordinary action, pilot blink and warning countdown.
```

### 03:94FE

The final warning tick can enter the next phase before returning.

```asm
; Source    M   X   Instruction       Interpretation
03:94FE   8   8   JSR $A4B7         ; This call updates +$3E while the earlier gate is already past.
03:9501   8   8   LDA $0B
03:9503   8   8   BIT #$04
03:9505   8   8   BNE $03:9510      ; Bit two and the parity test gate only the optional owner submission.
03:9507   8   8   LDA $26
03:9509   8   8   LSR A
03:950A   8   8   BCS $03:9510
03:950C   8   8   JSL $02D611
03:9510   8   8   JSR $A4D0         ; Dispatch the new +$3E value immediately.
03:9513   8   8   JMP $A44E         ; Boundary checks still follow.
```

### 03:A4B7

Warning timer and old-interval reload.

```asm
; Source    M   X   Instruction       Interpretation
03:A4B7   8   8   LDA $0B
03:A4B9   8   8   BPL $03:A4CF      ; Bit seven clear preserves both timer bytes and the phase.
03:A4BB   8   8   DEC $32           ; Decrement modulo 256. An initial zero would wrap to $FF.
03:A4BD   8   8   BNE $03:A4CF      ; On a waiting tick N/Z reflect the decremented countdown.
03:A4BF   8   8   LDA #$0E
03:A4C1   8   8   TRB $11           ; Only an expiration clears the three attribute bits here.
03:A4C3   8   8   LDA $47           ; Read the interval before reducing it.
03:A4C5   8   8   STA $32           ; Copy it to the next countdown. Both the initial and first reloaded intervals are 30.
03:A4C7   8   8   DEC $47           ; Reduce the separate interval. A nonterminal return leaves A low equal to the old interval and N/Z from this DEC.
03:A4C9   8   8   BNE $03:A4CF
03:A4CB   8   8   LDA #$02          ; After the old interval one, the next phase is already due.
03:A4CD   8   8   STA $3E           ; Phase two is a byte offset. It advances to four in the next dispatcher call.
03:A4CF   8   8   RTS               ; C/V, B, X, Y, D, DBR and widths preserved. A low is the flag byte without a reload or two on terminal expiry.
```

### 03:9408

End of the fixed vehicle update.

```asm
; Source    M   X   Instruction       Interpretation
03:9408   8   8   LDA #$20
03:940A   8   8   TRB $4C           ; Consume the damage request bit. Without a new request the warning does not reset next visit.
03:940C   8   8   LDA $11
03:940E   8   8   AND #$3F
03:9410   8   8   ORA $33
03:9412   8   8   STA $11           ; Recombine attributes with the saved orientation.
03:9414   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f7a8-19.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-trapper.md`
- `docs/parity/native-code/x3/x3-pool-f527-2c.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Combat.cs`

## Open questions

- Regression. Call $04:CE8F with a one-point source and a one-HP vehicle, then execute the fixed $03:93ED dispatcher without intercepted calls. In a stationary synthetic action $28 step one, verify all 30 reload visits, seven effect attempts at 494, main phase four at 524 and cleared activity at 525.
- ChimeraRideArmor.Combat.BeginOverheat initializes both counters to 30. UpdateWarning uses warningTicks = --warningInterval, yielding 30 + 29 + … + 1 = 465. Native $A4C5 precedes $A4C7, so the isolated countdown is 29 steps longer. Compare warning visibility and the pilot release against the same first admitted update.
- These are eligible vehicle updates. Terrain, new damage, suspension of the actor pass and earlier retirement could change a gameplay trace. The test supplies action, camera and contact conditions directly.
