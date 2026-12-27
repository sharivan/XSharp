# X2 — Strike Chain restores the phase after dispatch and only offset six requests a drop

Entry `$01:A874` at file offset `$00A874` in the unheadered image. The charged contact paths converge at $01:A86C. D is the weapon record, DBR=$06, M8/X8, decimal clear. Routine offsets four and eight jump directly here. Offset six first calls the item service at $08:DFF5 with row seven. The common path restores +$02 from +$3F, clears +$30, subtracts a discounted sixteen-unit amount and immediately rejoins $A733. The ordinary debit uses 128 units and exits through its guard without a second phase update. Both paths mask energy to fourteen bits, floor an underflow at zero and set the two high flags.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon D | +$01 | 1 | Routine restored for the charged path or chosen by the ordinary contact outcome. | `01:A86E`, `01:99FB`, `01:9A01` |
| Weapon D | +$02 | 1 | Nested phase read again after dispatch and restored before the next one. | `01:A73F`, `01:A744`, `01:A872` |
| Weapon D | +$30 | 1 | Receiver suppression, cleared during charged recovery. | `01:A874`, `01:A899` |
| Weapon D | +$3F | 1 | Phase saved after the preceding handler. | `01:A746`, `01:A870` |
| Low WRAM | $0000 | 2 | Raw and discounted amount. | `01:9A08`, `01:9A0B`, `01:9A16`, `01:A87B`, `01:A87E`, `01:A889` |
| Low WRAM | $1FC4 | 2 | Fourteen-bit available energy and the two high flags. | `01:9A0F`, `01:9A21`, `01:A882`, `01:A894` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:A75B` | `65 A7` | `01` | `01:A765` | `01:A741` | Launch. |
| `01:A75D` | `A2 A7` | `01` | `01:A7A2` | `01:A741` | Extension. |
| `01:A75F` | `E5 A7` | `01` | `01:A7E5` | `01:A741` | Return. |
| `01:A761` | `FD A7` | `01` | `01:A7FD` | `01:A741` | Pull. |
| `01:A763` | `48 A8` | `01` | `01:A848` | `01:A741` | Carry. |
| `01:A869` | `F5 DF 08` | encoded | `08:DFF5` | `01:A868` | Run the drop service before the common recovery. |
| `01:A87F` | `BA E2 08` | encoded | `08:E2BA` | `01:A87E` | Use the armor-adjusted scratch amount. |
| `01:A89A` | `33 A7` | `01` | `01:A733` | `01:A899` | Tail-call the owner guard and nested handler. |
| `01:9A0C` | `BA E2 08` | encoded | `08:E2BA` | `01:9A0B` | Apply the same armor discount to the scratch word. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:A73F

Retain the existing phase store that controls the next contact.

```asm
; Source    M   X   Instruction       Interpretation
01:A73F   8   8   LDX $02           ; Read the phase entering the active handler.
01:A741   8   8   JSR ($A75B,X)     ; Dispatch a nested routine.
01:A744   8   8   LDA $02           ; Read the resulting phase after that call.
01:A746   8   8   STA $3F           ; Save the post-dispatch value for contact recovery.
```

### 01:A866

Complete the charged contact path between the existing prefix and active tail.

```asm
; Source    M   X   Instruction       Interpretation
01:A866   8   8   LDA #$07          ; Routine six alone selects item row seven. The final selector matters. Two lethal receivers in a controlled age-24 fork request one item. A surviving second receiver cancels the request by replacing 6 with 8 before this dispatch.
01:A868   8   8   JSL $08DFF5       ; Run the drop service before the common recovery.
01:A86C   8   8   LDA #$02          ; Routines four and eight enter here directly.
01:A86E   8   8   STA $01
01:A870   8   8   LDA $3F           ; Load the last post-dispatch phase.
01:A872   8   8   STA $02           ; Restore that phase before payment.
01:A874   8   8   STZ $30           ; Clear the receiver gate. On age 24 this clears +$30=1 after the plant took the second hit. The tip has not moved yet.
01:A876   8   8   REP #$20
01:A878  16   8   LDA #$0010        ; The basic charged debit is sixteen.
01:A87B  16   8   STA $0000
01:A87E  16   8   JSL $08E2BA       ; Use the armor-adjusted scratch amount.
01:A882  16   8   LDA $1FC4
01:A885  16   8   AND #$3FFF        ; Discard both old flag bits.
01:A888  16   8   SEC
01:A889  16   8   SBC $0000         ; Subtract with carry set.
01:A88C  16   8   BPL $01:A891      ; A nonnegative difference survives.
01:A88E  16   8   LDA #$0000        ; Clamp the negative difference to zero.
01:A891  16   8   ORA #$C000        ; Set both high flags.
01:A894  16   8   STA $1FC4         ; Commit the result before the new active visit.
01:A897  16   8   SEP #$20
01:A899   8   8   JMP $A733         ; Tail-call the owner guard and nested handler.
```

### 01:99F9

Ordinary offset six.

```asm
; Source    M   X   Instruction       Interpretation
01:99F9   8   8   LDA #$02          ; Select routine two for a later dispatch.
01:99FB   8   8   STA $01
01:99FD   8   8   BRA $01:9A03      ; Join the ordinary payment path.
```

### 01:99FF

Ordinary offsets four and eight request cleanup before payment.

```asm
; Source    M   X   Instruction       Interpretation
01:99FF   8   8   LDA #$0A          ; Select routine ten.
01:9A01   8   8   STA $01
01:9A03   8   8   REP #$20          ; Use word A for the common payment.
01:9A05  16   8   LDA #$0080        ; The ordinary cost is 128.
01:9A08  16   8   STA $0000
01:9A0B  16   8   JSL $08E2BA       ; Apply the same armor discount to the scratch word.
01:9A0F  16   8   LDA $1FC4
01:9A12  16   8   AND #$3FFF        ; Keep the low fourteen bits.
01:9A15  16   8   SEC
01:9A16  16   8   SBC $0000         ; Subtract the actual debit.
01:9A19  16   8   BPL $01:9A1E      ; Leave a nonnegative balance intact.
01:9A1B  16   8   LDA #$0000        ; Clamp a shortfall.
01:9A1E  16   8   ORA #$C000        ; Set both high flags.
01:9A21  16   8   STA $1FC4
01:9A24  16   8   SEP #$20          ; Restore byte A before the existing owner guard.
```

## Sources

- `docs/parity/native-code/x2/x2-service-01892b.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-pool-f90d-06.md`
- `docs/parity/native-code/x2/x2-service-019abf.md`
- `docs/parity/native-code/x2/x2-service-019bcf.md`
- `docs/parity/native-code/x2/x2-strike-chain.md`
- `docs/parity/native-code/x2/x2-shared-01d3ed.md`
- `docs/parity/native-code/x2/x2-actor-64.md`
- `docs/parity/x2-strike-chain/README.md`
- `XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs`
- `XSharp/Engine/Entities/Weapons/X2StrikeChainWeapon.cs`
- `XSharp/Engine/NativeStrikeChain.cs`
- `XSharp.Tests/X2StrikeChainTests.cs`
- `docs/parity/native-code/x2/x2-shared-08e07f.md`
- `docs/parity/native-code/x2/x2-pool-f90d-09.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `tools/parity/test_x2_bank08_objects.py`
- `tools/parity/test_x2_bank01_special.py`
- `tools/parity/test_x2_solar_chain.py`
- `tools/parity/native_solar_chain.py`
- `tools/parity/native_notes/x2-actor-sole-solar.json`
- `tools/parity/native_notes/x2-boss-damage.json`

## Open questions

- Phase evidence. With pose two, player (100,100), right facing and an empty terrain fixture, the charged launch marker changes the nested state from zero to two on step twelve after initialization. $01:A746 commits two. Introducing receiver ID $64 at (142,94) before step thirteen makes its earlier pass enter $08:DB7D, which selects routine four and clears the nested state. The late weapon pass restores two, clears suppression and moves the hook to (131,94) with timer 17. Energy falls from 1024 to 1008. A receiver one pixel farther gives the same motion with no debit.
- The Strike Chain note and the weapon README distinguish reflection and item request from engine revision 4a500724. Receiver row $19 returns $80 for both chains at $06:F733 and $06:F73C. This goes through $08:DB7D, including spatial command $2A, and does not visit $A866. A synthetic numeric row-three receiver with one HP does select routine six via $08:DB2F. It runs $08:DFF5 with row seven, drawing once and allocating an item in the empty pool. Seeds zero and 128 produce first-slot ID/parameter pairs (2,2) and (1,1). Two HP selects routine eight with no such draw. These fixtures distinguish contact outcomes from command IDs.
- In the 62966228 and 4c9a5dc3 versions, Hit(true) selected 6. The charged launch saved phase 0 before the step-12 transition. A reflection right after that step left X=125, timer 18 and a request of 7. The ordinary form resumed on selector 2. Commit 4a500724 changes both selectors and the saved phase. In that revision and 3f93d11e, the immediate reflection controls match the CPU on all twelve fields. Both select 4, the ordinary form retires after payment, and the charged form restores 2 and reaches (131,94) with timer 17 and no recovery command.
- A separate limit concerns overlapping receivers. In test_x2_solar_chain.py one weapon reaches both the second Sole Solar seeker and its owner on age 24. A lethal first hit leaves +$30 clear and the second receiver can overwrite selector 6 with 8. The final selector decides the item request. In 4a500724 and 3f93d11e a one-point managed trial still closes CanDamage after the lethal hit and requests the item. The same tip reaches the body if the seeker is omitted. See native_solar_chain.py for the fixed contact centers, starting HP and independent amount control.
- The energy matrix covers both discount states and balances immediately below, equal to and above each debit. The discount requires armor bits zero and two. These tests measure producer order, contact, energy and allocation. A scene replay still needs to establish simultaneous object scheduling, collision placement frequency and the effect of host adapters.
