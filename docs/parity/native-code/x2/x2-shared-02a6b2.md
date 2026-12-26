# X2 — Vehicle and Road Rider debris batches, slot exhaustion and random consumption

Entry `$02:A6B2` at file offset `$0126B2` in the unheadered image. The terminal vehicle and Road Rider paths share a bank-$02 subroutine with byte A and indices on entry. D remains the parent and DBR $06 maps low WRAM. A first descending loop requests up to three type 1 ID $2B records with subtypes $A4, $A3, $A2. A second loop requests up to sixteen more with subtype $A0 or $A1, consuming one random draw only after each successful allocation. The rider alone then requests three more with subtypes $F9 through $F7. None of these loops rolls back a partial batch.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle or Road Rider D | +$05 | 2 | Parent integer X, copied to each child at +$05. | `02:A6D5`, `02:A6D7`, `02:A70A`, `02:A70C`, `02:AA98` |
| Vehicle or Road Rider D | +$08 | 2 | Parent integer Y. Child +$07 is outside the write. | `02:A6DA`, `02:A6DC`, `02:A70F`, `02:A711`, `02:AA98` |
| Rider D | +$11 | 1 | Only the final rider-specific batch retains the upper nibble. | `02:AA8F`, `02:AA91`, `02:AA93` |
| Rider D | +$19 | 1 | Previously cached side flags. Mask $03 can invoke the entire break path independently of the hit result. | `02:A954`, `02:A956`, `02:A958` |
| Type 1 slot at X, stride $20 | +$00 | 2 | Allocation tests both bytes. Success increments only the low byte. | `02:A6B7`, `02:A6BD`, `02:A6ED`, `02:AA7E` |
| Type 1 slot at X, stride $20 | +$0A | 1 | Family one selector $2B for every request. | `02:A6C2`, `02:A6F2`, `02:AA83`, `80:D018` |
| Type 1 slot at X, stride $20 | +$0B | 1 | Descriptor index in bits 0..6. All three batches set bit 7 for randomized launch by the child. | `02:A6CB`, `02:A700`, `02:AA8C`, `01:F083`, `01:F085` |
| Type 1 slot at X, stride $20 | +$11 | 1 | Fixed $60 on the two common loops. The rider suffix stores owner attributes AND $F0. | `02:A6D0`, `02:A705`, `02:AA93` |
| Low WRAM | $09D6 | 2 | Shared seed. New high byte is the high byte of triple the old word. Add that byte to old low modulo 256 for the returned byte. | `02:A6F5`, `02:A6F9` |
| DBR $06 | $EBB8 | 20 | Five descriptors for subtypes $A0..$A4, all index $23, group $22, selector 5..9 and output zero. | `01:F073`, `01:F085`, `01:F089` |
| DBR $06 | $ED14 | 12 | Three suffix descriptors for $F7..$F9, all index $7A, group $78, selector 2..4 and output four. | `01:F073`, `01:F085`, `01:F089` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6A9` | `AE F7` | `80` | `80:F7AE` | `80:D01C` | Type 1 ID $2B at $F653+2*$2B. |
| `01:F074` | `38 EB` | `06` | `06:EB38` | `01:F073` | Default descriptor base. IDs $2B and $37 diverge before indexing. |
| `02:A271` | `B2 A6` | `02` | `02:A6B2` | `02:A270` | Create the two common batches before testing occupancy. |
| `02:A278` | `D6 A3` | `02` | `02:A3D6` | `02:A277` | Occupied vehicle takes the release path that can request weapon $25. |
| `02:A92D` | `9A D7 08` | encoded | `08:D79A` | `02:A92C` | The signed weapon result selects the damage route. |
| `02:A935` | `B2 A6` | `02` | `02:A6B2` | `02:A934` | Negative or a branch from the previous side-contact test requests the shared batches. |
| `02:A938` | `73 AA` | `02` | `02:AA73` | `02:A937` | Only the rider adds a third batch. |
| `02:A93D` | `F5 DF 08` | encoded | `08:DFF5` | `02:A93C` | Request the shared reward path with value three. |
| `02:A941` | `F0 E0 08` | encoded | `08:E0F0` | `02:A940` | Continue through the existing break helper. |
| `02:A945` | `4B DB 00` | encoded | `00:DB4B` | `02:A944` | Release the parent on the terminal route. |
| `02:A6B8` | `97 DA 00` | encoded | `00:DA97` | `02:A6B7` | Scan $1818..$1CF8 for a zero header word in $20-byte steps. |
| `02:A6E8` | `97 DA 00` | encoded | `00:DA97` | `02:A6E7` | Rescan from the first slot, regardless of the last X result. |
| `02:A6F6` | `42 CB 08` | encoded | `08:CB42` | `02:A6F5` | Consume exactly one draw for this admitted record. |
| `02:AA79` | `97 DA 00` | encoded | `00:DA97` | `02:AA78` | Request another type 1 record. Common debris already occupies earlier slots. |
| `02:AA99` | `D4 E2 08` | encoded | `08:E2D4` | `02:AA98` | Copy only the integer coordinates using word A and X. |
| `80:F7AF` | `68 F0 01` | encoded | `01:F068` | `80:F7AE` | Use $01:F068 for the new slot. The parent did not execute it during allocation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:A26A

Vehicle terminal substate zero. Mark the next state before creating debris.

```asm
; Source    M   X   Instruction       Interpretation
02:A26A   8   8   LDA #$02
02:A26C   8   8   STA $02           ; Next substate two handles the countdown.
02:A26E   8   8   STZ $0E           ; Clear the output byte.
02:A270   8   8   JSR $A6B2         ; Create the two common batches before testing occupancy.
02:A273   8   8   BIT $10           ; Observe bit 6 in V. No success flag is requested from the constructor.
02:A275   8   8   BVC $02:A27A
02:A277   8   8   JSR $A3D6         ; Occupied vehicle takes the release path that can request weapon $25.
```

### 02:A92C

Rider break path also receives the saved wall condition from $02:A958.

```asm
; Source    M   X   Instruction       Interpretation
02:A92C   8   8   JSL $08D79A       ; The signed weapon result selects the damage route.
02:A930   8   8   BEQ $02:A94C      ; Zero continues to contact handling.
02:A932   8   8   BPL $02:A948      ; Positive skips debris and reaches the attribute adjustment.
02:A934   8   8   JSR $A6B2         ; Negative or a branch from the previous side-contact test requests the shared batches.
02:A937   8   8   JSR $AA73         ; Only the rider adds a third batch.
02:A93A   8   8   LDA #$03
02:A93C   8   8   JSL $08DFF5       ; Request the shared reward path with value three.
02:A940   8   8   JSL $08E0F0       ; Continue through the existing break helper.
02:A944   8   8   JML $00DB4B       ; Release the parent on the terminal route.
```

### 02:A954

Cached terrain input after the current player and terrain calls.

```asm
; Source    M   X   Instruction       Interpretation
02:A954   8   8   LDA $19           ; Read the earlier terrain result from +$19.
02:A956   8   8   BIT #$03
02:A958   8   8   BNE $02:A934      ; Either lateral bit reaches the same two constructors.
```

### 02:A6B2

Three ordered requests share a first-free search. The allocator preserves Y and returns A8, X16, Y16.

```asm
; Source    M   X   Instruction       Interpretation
02:A6B2   8   8   REP #$10          ; Widen both indices. A remains eight bits for the header and subtype writes.
02:A6B4   8  16   LDY #$0002        ; Start with the largest subtype, counting down through zero.
02:A6B7   8  16   JSL $00DA97       ; Scan $1818..$1CF8 for a zero header word in $20-byte steps.
02:A6BB   8  16   BNE $02:A6E4      ; Z clear abandons this loop but still starts the second.
02:A6BD   8  16   INC $0000,X       ; A successful scan only located a slot. Claim its low byte now.
02:A6C0   8  16   LDA #$2B
02:A6C2   8  16   STA $000A,X       ; Write ID $2B. High header byte +$01 remains zero for initialization.
02:A6C5   8  16   TYA               ; Transfer the low byte of the remaining ordinal.
02:A6C6   8  16   CLC
02:A6C7   8  16   ADC #$22
02:A6C9   8  16   ORA #$80          ; Set the high launch bit after biasing by $22.
02:A6CB   8  16   STA $000B,X       ; Subtypes $A4, $A3 and $A2 in this order.
02:A6CE   8  16   LDA #$60
02:A6D0   8  16   STA $0011,X       ; Use fixed attributes $60.
02:A6D3   8  16   REP #$20          ; Widen A only for the coordinate words.
02:A6D5  16  16   LDA $05
02:A6D7  16  16   STA $0005,X       ; Copy integer X. The fractional byte is left alone.
02:A6DA  16  16   LDA $08
02:A6DC  16  16   STA $0008,X       ; Copy integer Y on the same terms.
02:A6DF  16  16   SEP #$20
02:A6E1   8  16   DEY
02:A6E2   8  16   BPL $02:A6B7      ; Repeat while Y is nonnegative.
```

### 02:A6E4

Randomized batch. $08:CB42 preserves P and both word indices. The constructor returns with byte widths.

```asm
; Source    M   X   Instruction       Interpretation
02:A6E4   8  16   LDY #$000F        ; Initialize a fresh loop of sixteen requests even if the first batch failed.
02:A6E7   8  16   JSL $00DA97       ; Rescan from the first slot, regardless of the last X result.
02:A6EB   8  16   BNE $02:A719      ; A full pool stops the batch before calling the random helper.
02:A6ED   8  16   INC $0000,X       ; Claim the successful slot.
02:A6F0   8  16   LDA #$2B
02:A6F2   8  16   STA $000A,X       ; Use the same scene selector.
02:A6F5   8  16   JSL $08CB42       ; Consume exactly one draw for this admitted record.
02:A6F9   8  16   AND #$01          ; Use bit zero of the new low seed byte.
02:A6FB   8  16   CLC
02:A6FC   8  16   ADC #$20
02:A6FE   8  16   ORA #$80
02:A700   8  16   STA $000B,X       ; The resulting subtype is $A0 or $A1.
02:A703   8  16   LDA #$60
02:A705   8  16   STA $0011,X       ; Use $60 again.
02:A708   8  16   REP #$20
02:A70A  16  16   LDA $05
02:A70C  16  16   STA $0005,X       ; Store the parent integer X.
02:A70F  16  16   LDA $08
02:A711  16  16   STA $0008,X       ; Store the parent integer Y.
02:A714  16  16   SEP #$20
02:A716   8  16   DEY
02:A717   8  16   BPL $02:A6E7      ; A complete second batch falls through with Y=$FFFF and N set.
02:A719   8  16   SEP #$10          ; Truncate indices. After exhaustion A=$01, X=$18 and N=Z=0. After all sixteen, Y=$FF, N=1 and Z=0.
02:A71B   8   8   RTS               ; The caller does not branch on this status. D and DBR are unchanged.
```

### 02:AA73

Rider-specific suffix. A failed search stops only this suffix.

```asm
; Source    M   X   Instruction       Interpretation
02:AA73   8   8   REP #$10
02:AA75   8  16   LDY #$0002        ; Again count down through zero.
02:AA78   8  16   JSL $00DA97       ; Request another type 1 record. Common debris already occupies earlier slots.
02:AA7C   8  16   BNE $02:AAA1      ; No space leaves previously claimed slots in place.
02:AA7E   8  16   INC $0000,X       ; Claim the header before writing the fragment fields.
02:AA81   8  16   LDA #$2B
02:AA83   8  16   STA $000A,X       ; ID $2B, the same controller as the first nineteen.
02:AA86   8  16   TYA
02:AA87   8  16   CLC
02:AA88   8  16   ADC #$77
02:AA8A   8  16   ORA #$80
02:AA8C   8  16   STA $000B,X       ; Bias by $77 and set bit 7, yielding $F9,$F8,$F7.
02:AA8F   8  16   LDA $11
02:AA91   8  16   AND #$F0          ; Keep the parent upper nibble in place of constant $60.
02:AA93   8  16   STA $0011,X
02:AA96   8  16   REP #$20          ; Widen A before the copy helper.
02:AA98  16  16   JSL $08E2D4       ; Copy only the integer coordinates using word A and X.
02:AA9C  16  16   SEP #$20
02:AA9E   8  16   DEY
02:AA9F   8  16   BPL $02:AA78
02:AAA1   8  16   SEP #$10          ; Return both indices to byte width.
02:AAA3   8   8   RTS
```

### 80:D018

Ordinary type 1 dispatch after the scheduler has bound D to a child.

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A           ; Read ID $2B and double for the bank-$80 table.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Selector $2B uses the word at $80:F6A9.
```

### 80:F7AE

The $2B and $37 entries have the same target, with different descriptor bases.

```asm
; Source    M   X   Instruction       Interpretation
80:F7AE   8   8   JSL $01F068       ; Use $01:F068 for the new slot. The parent did not execute it during allocation.
80:F7B2   8   8   RTS
```

### 01:F071

Child-side descriptor choice on the later initialization visit. See x2-actor-crash-roader for the shared launch logic.

```asm
; Source    M   X   Instruction       Interpretation
01:F071   8   8   REP #$20
01:F073  16   8   LDA #$EB38        ; Default $06:EB38 is selected for ID $2B.
01:F076  16   8   LDX $0A
01:F078  16   8   CPX #$37          ; Only selector $37 replaces the base with $ED34.
01:F07A  16   8   BNE $01:F07F
01:F07C  16   8   LDA #$ED34
01:F07F  16   8   STA $0E           ; Install the selected near pointer in the child.
01:F081  16   8   REP #$10
01:F083  16  16   LDA $0B
01:F085  16  16   AND #$007F        ; Drop the launch bit from the lookup index.
01:F088  16  16   ASL A
01:F089  16  16   ASL A             ; Four bytes per row. $20..$24 and $77..$79 are separate ranges.
01:F08A  16  16   TAY
```

## Sources

- `docs/parity/native-code/x2/x2-actor-road-rider.md`
- `docs/parity/native-code/x2/x2-pool-f90d-24.md`
- `docs/parity/native-code/x2/x2-pool-f90d-25.md`
- `docs/parity/native-dispatch/x2.md`
- `docs/enemies/native/review/X2-RoadRider.md`
- `XSharp.Enemies.X2/Enemies/Functional/RoadRider.cs`
- `XSharpShared/Engine/Parity/X2SceneMemory.cs`
- `XSharp.Tests/X2RoadRiderReviewTests.cs`
- `docs/parity/native-code/x2/x2-actor-crash-roader.md`
- `docs/parity/native-code/x2/x2-pool-fa37-22.md`
- `tools/parity/test_x2_shared_queue.py`

## Open questions

- With 0, 2, 3, 4 and 19 free two-byte headers, the first two loops claim 0, 2, 3, 4 and 19 slots and consume 0, 0, 0, 1 and 16 draws respectively. On failure in the first loop the second still scans once. With 22 free slots the rider can add all three final records. Preserve occupied headers even when their low byte alone is zero.
- Each incoming +$0B has bit 7 set. The later $01:F068 initializer masks the descriptor index, chooses gravity $30 and draws two more velocities for each admitted child. Do not charge those later draws to this constructor. The $2B handler also reads a threshold at +$0C on flight. Neither constructor sets it, and the examined $00:DB5C release does not clear it. Trace slot reuse before assuming zero.
- RoadRider.UpdateController calls Break on a cached crash. The reviewed host path and X2RoadRiderWallCrashUsesTheBreakPathWithoutShooting test cover one generic explosion and no EnemyShot. They do not produce or verify the three native fragment batches, their slot priority or their effect on the shared seed. These are scene records, separate from the companion’s projectile $1E.
- Counts assume no intervening allocator or external seed writes. Actual contention with the mandatory companion, other controllers and the later drop path remains a runtime question.
