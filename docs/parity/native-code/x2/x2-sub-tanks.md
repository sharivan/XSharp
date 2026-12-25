# X2 — Sub-tank ownership, full-HP drops and pause transfer

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The persistent pickup mask and the four reserve bytes have distinct roles. Collection claims the first unowned byte. At full HP a small drop adds one unit, a large one adds at most two to that same slot, and excess is lost. Below capacity these drops instead offer two or eight HP. The pause menu consumes one step every second update, even after HP reaches capacity. Exactly 14 units buy 28 steps. The sum for repacking stops at the first ownership gap, then all four values are cleared before repacking. Entry widths follow byte-sized immediate fields, even offsets and the four-slot limit. All five X2 source-span digests and the normalized X2 trace digest match the repository records.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low RAM | $1FB6 | 4 | One byte per tank, stride one. Bit 7 indicates ownership. Valid owned values are $80 to $8E. Acquisition, field storage, transfer and display use different masks. | `01:DBFF`, `01:DC06`, `01:D5AD`, `01:D5BF`, `01:D5CC`, `00:C28B`, `00:C2AE`, `00:C2F2`, `00:C5DF`, `00:C5F9`, `00:C60E`, `00:C61B`, `00:C9F6` |
| Low RAM | $1FD0 | 1 | Placement mask tested before spawning and updated only when a reserve slot is granted. TSB preserves unrelated flags. | `01:DAAD`, `01:DC0B` |
| Low RAM | $09FF | 1 | Current HP. Low seven bits gate pickup and transfer admission. Field recovery sets bit seven. Pause drain uses the raw value. | `01:DBF6`, `01:D59A`, `01:D62A`, `01:D64D`, `00:C2A2`, `00:C2D9`, `00:C2E2` |
| Low RAM | $1FD1 | 1 | Current HP capacity in points. | `01:D59F`, `01:D63F`, `01:D648`, `00:C2A7`, `00:C2DC` |
| Low RAM | $0000 | 1 | Absolute scratch for the masked drop subtype or, separately, pooled reserve energy. Distinct from direct-page offset zero. | `01:D5A8`, `01:D5C6`, `00:C5DA`, `00:C5EA`, `00:C603`, `00:C616` |
| Low RAM | $1F25 | 7 | Seven gate bytes raised during acquisition or normal field healing and cleared on release. The full-HP storage path bypasses them. | `01:DC20`, `01:DC32`, `01:DC54`, `01:DC66`, `01:D5F4`, `01:D606`, `01:D65F`, `01:D671` |
| Low RAM | $1F4F | 1 | Set to six on the shown tank contact or $7F in normal field healing. Cleared at the respective exits. | `01:DBE3`, `01:DC76`, `01:D60E`, `01:D674` |
| Low RAM | $09E6 | 1 | Player-side byte set to one by both hold setups. Its reset is outside the shown writes. | `01:DC35`, `01:D609` |
| Sub-tank item direct page | +$0B | 1 | Placement bit mask, independent of the first-free slot chosen at collection. | `01:DAB0`, `01:DC09` |
| Sub-tank item direct page | +$01 | 1 | Phase offset into the three-word dispatch, zero for admission, two for active and four for retirement. | `01:DA9E`, `01:DABB`, `01:DC17`, `01:DC6B` |
| Sub-tank item direct page | +$02 | 1 | Active item state offset. Contact selects six. | `01:DAFA`, `01:DBDF` |
| Sub-tank item direct page | +$03 | 1 | Grant, hold and release use offsets zero, two and four. | `01:DBE1`, `01:DBEB`, `01:DC1C`, `01:DC51` |
| Sub-tank item direct page | +$27 | 1 | Unsigned 80-count hold, decremented once per visit to the hold handler. | `01:DC42`, `01:DC4B` |
| Health drop direct page | +$0B | 1 | Low seven bits select large when zero and small otherwise. Bit seven also distinguishes two alternate removal paths. | `01:D47C`, `01:D5A4`, `01:D61B` |
| Health drop direct page | +$03 | 1 | Offsets 0, 2, 4 and 6 route to admission, healing, release or a delayed notification. | `01:D584`, `01:D58D`, `01:D5D5`, `01:D5F0`, `01:D646`, `01:D65C` |
| Health drop direct page | +$26 | 1 | Countdown in handler visits. Starts at four for delayed reserve notification or for each normal healing point. | `01:D5D9`, `01:D617`, `01:D631`, `01:D637`, `01:D684` |
| Health drop direct page | +$27 | 1 | Normal field healing budget, eight or two HP. | `01:D623`, `01:D656` |
| Low RAM | $0A13 | 1 | Menu input byte. Directions in bits 0 through 3 take priority over activation in bit 6. | `00:C253`, `00:C256`, `00:C260`, `00:C271`, `00:C29E`, `00:C301` |
| Pause menu direct page | +$02 | 1 | Pane byte offset. Two selects the reserve pane. | `00:C1B4`, `00:C22D`, `00:C280`, `00:C324` |
| Pause menu direct page | +$03 | 1 | Input handler at zero, drain handler at two. | `00:C23A`, `00:C2C8`, `00:C2FE` |
| Pause menu direct page | +$0A | 1 | Cursor in two-byte steps. Values $16 to $1C select reserve slots zero to three. | `00:C22B`, `00:C24C`, `00:C295`, `00:C31B` |
| Pause menu direct page | +$28 | 1 | Saved return cursor when leaving the previous pane. | `00:C214`, `00:C225`, `00:C269`, `00:C308` |
| Pause menu direct page | +$2A | 1 | Countdown in transfer updates, initialized and reloaded to two. | `00:C2C2`, `00:C2CB`, `00:C2D1` |
| Pause menu direct page | +$2B | 1 | Remaining HP steps. Starts at the reserve amount or twenty-eight for a full slot. | `00:C2BE`, `00:C2E5`, `00:C2EB`, `00:C2F5` |
| Pause menu direct page | +$2C | 1 | Zero-based selected reserve slot, retained across updates. | `00:C2B5`, `00:C2F0` |
| Pause menu direct page | +$2D | 1 | Full mode is set only for exactly fourteen units and enables the alternating decrement. | `00:C2AC`, `00:C2BB`, `00:C2E7` |
| Pause menu direct page | +$34 | 1 | Transfer lock set to two while active and cleared after redistribution. | `00:C2C4`, `00:C2FC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:DAA7` | `AD DA` | `01` | `01:DAAD` | `01:DAA0` | Sub-tank duplicate guard. |
| `01:DAA9` | `EF DA` | `01` | `01:DAEF` | `01:DAA0` | Active sub-tank. |
| `01:DAAB` | `76 DC` | `01` | `01:DC76` | `01:DAA0` | Sub-tank retirement. |
| `01:DB05` | `EB DB` | `01` | `01:DBEB` | `01:DAFC` | Acquisition at offset six. |
| `01:DBF0` | `F6 DB` | `01` | `01:DBF6` | `01:DBED` | First free slot grant. |
| `01:DBF2` | `4B DC` | `01` | `01:DC4B` | `01:DBED` | Timed hold. |
| `01:DBF4` | `54 DC` | `01` | `01:DC54` | `01:DBED` | Release. |
| `01:D435` | `76 D4` | `01` | `01:D476` | `01:D42C` | Active drop. |
| `01:D437` | `91 D6` | `01` | `01:D691` | `01:D42C` | Retirement phase. |
| `01:D495` | `8D D5` | `01` | `01:D58D` | `01:D48C` | Recovery state at offset six. |
| `01:D592` | `9A D5` | `01` | `01:D59A` | `01:D58F` | HP test and reserve fill. |
| `01:D594` | `2A D6` | `01` | `01:D62A` | `01:D58F` | Normal HP ticks. |
| `01:D596` | `5F D6` | `01` | `01:D65F` | `01:D58F` | Release after HP ticks. |
| `01:D598` | `84 D6` | `01` | `01:D684` | `01:D58F` | Delayed second notification. |
| `00:C1BB` | `3A C2` | `00` | `00:C23A` | `00:C1B6` | Reserve pane at offset two. |
| `00:C1BD` | `01 C3` | `00` | `00:C301` | `00:C1B6` | Adjacent pane with reserve return. |
| `00:C248` | `4C C2` | `00` | `00:C24C` | `00:C23C` | Idle input at offset zero. |
| `00:C24A` | `CB C2` | `00` | `00:C2CB` | `00:C23C` | Active transfer at offset two. |
| `00:C2FA` | `DA C5` | `00` | `00:C5DA` | `00:C2F9` | Near call after the last step. |
| `00:C243` | `F4 C9` | `00` | `00:C9F4` | `00:C242` | Near call to the display value scan. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:DA9E

Sub-tank item state dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
01:DA9E   8   8   LDX $01
01:DAA0   8   8   JSR ($DAA7,X)     ; Use the phase as a byte offset into the three bank $01 words.
01:DAA3   8   8   JSR $DC7E         ; Invoke the common follow-up after the selected phase.
01:DAA6   8   8   RTL
```

### 01:DAAD

Retire a tank whose acquisition mask is already set.

```asm
; Source    M   X   Instruction       Interpretation
01:DAAD   8   8   LDA $1FD0
01:DAB0   8   8   AND $0B           ; Test this placement mask against the global byte.
01:DAB2   8   8   BEQ $01:DAB9      ; No intersection admits initialization.
01:DAB4   8   8   JSL $00DB5C       ; Clear the duplicate slot without touching the reserves.
01:DAB8   8   8   RTS
```

### 01:DAB9

Admit the unclaimed placement.

```asm
; Source    M   X   Instruction       Interpretation
01:DAB9   8   8   LDA #$02
01:DABB   8   8   STA $01           ; Enter phase $02. The remaining presentation setup is outside this slice.
```

### 01:DAEF

Gate the active sub-tank item.

```asm
; Source    M   X   Instruction       Interpretation
01:DAEF   8   8   JSL $00D813       ; Use the shared item check.
01:DAF3   8   8   BCC $01:DAFA      ; Carry clear enters the state table.
01:DAF5   8   8   JSL $00DB4B       ; Carry set takes the alternate removal helper.
01:DAF9   8   8   RTS
```

### 01:DAFA

Dispatch the active tank state.

```asm
; Source    M   X   Instruction       Interpretation
01:DAFA   8   8   LDX $02
01:DAFC   8   8   JMP ($DAFF,X)     ; State $06 selects the acquisition table. Movement states are omitted.
```

### 01:DBD7

One contact path into acquisition.

```asm
; Source    M   X   Instruction       Interpretation
01:DBD7   8   8   JSL $01D40B       ; Test item contact.
01:DBDB   8   8   BEQ $01:DBE6      ; Zero skips the transition.
01:DBDD   8   8   LDA #$06
01:DBDF   8   8   STA $02           ; Set active state $06.
01:DBE1   8   8   STZ $03           ; Start acquisition at substate zero.
01:DBE3   8   8   STA $1F4F         ; Publish six before the common continuation.
01:DBE6   8   8   JSL $08C673       ; Both outcomes run the same helper before returning.
01:DBEA   8   8   RTS
```

### 01:DBEB

Dispatch grant, hold and release.

```asm
; Source    M   X   Instruction       Interpretation
01:DBEB   8   8   LDX $03
01:DBED   8   8   JMP ($DBF0,X)     ; Offsets 0, 2 and 4 address three 16-bit entries in program bank $01.
```

### 01:DBF6

First free slot acquisition.

```asm
; Source    M   X   Instruction       Interpretation
01:DBF6   8   8   LDA $09FF
01:DBF9   8   8   AND #$7F          ; Ignore the HP flag in bit 7.
01:DBFB   8   8   BEQ $01:DC15      ; Zero HP exits through the phase $04 path.
01:DBFD   8   8   LDX #$00
01:DBFF   8   8   LDA $1FB6,X       ; Read slots in ascending order from zero.
01:DC02   8   8   BMI $01:DC10      ; Bit 7 marks an occupied slot even if it is empty.
01:DC04   8   8   LDA #$80
01:DC06   8   8   STA $1FB6,X       ; Write exactly $80, owned with zero reserve.
01:DC09   8   8   LDA $0B
01:DC0B   8   8   TSB $1FD0         ; Set the placement mask from +$0B while preserving unrelated bits.
01:DC0E   8   8   BRA $01:DC1A      ; Begin the timed hold only after a successful grant.
```

### 01:DC10

Bound the ownership scan.

```asm
; Source    M   X   Instruction       Interpretation
01:DC10   8   8   INX
01:DC11   8   8   CPX #$04
01:DC13   8   8   BNE $01:DBFF      ; Try the next byte until four have been checked.
01:DC15   8   8   LDA #$04
01:DC17   8   8   STA $01           ; All occupied or zero HP retires without updating the placement mask.
01:DC19   8   8   RTS
```

### 01:DC1A

Start the acquisition hold.

```asm
; Source    M   X   Instruction       Interpretation
01:DC1A   8   8   LDA #$02
01:DC1C   8   8   STA $03           ; Move to substate two.
01:DC1E   8   8   LDA #$01
01:DC20   8   8   STA $1F25         ; Set seven consecutive global gates through $1F2B to one.
01:DC23   8   8   STA $1F26
01:DC26   8   8   STA $1F27
01:DC29   8   8   STA $1F28
01:DC2C   8   8   STA $1F29
01:DC2F   8   8   STA $1F2A
01:DC32   8   8   STA $1F2B
01:DC35   8   8   STA $09E6         ; Set the player-side flag to one.
01:DC38   8   8   LDA #$80
01:DC3A   8   8   TSB $00           ; Set slot bit 7 while preserving the lower bits.
01:DC3C   8   8   JSL $08DC64       ; Call the shared setup service.
01:DC40   8   8   LDA #$50
01:DC42   8   8   STA $27           ; Arm the 80-update hold.
01:DC44   8   8   LDA #$19
01:DC46   8   8   JSL $008549       ; Notify the shared request service after setup.
01:DC4A   8   8   RTS
```

### 01:DC4B

Count calls to the hold handler.

```asm
; Source    M   X   Instruction       Interpretation
01:DC4B   8   8   DEC $27           ; Decrement once per call.
01:DC4D   8   8   BNE $01:DC53      ; Nonzero keeps the acquisition in substate two.
01:DC4F   8   8   LDA #$04
01:DC51   8   8   STA $03           ; Zero selects release on the next dispatch.
01:DC53   8   8   RTS
```

### 01:DC54

Release acquisition gates.

```asm
; Source    M   X   Instruction       Interpretation
01:DC54   8   8   STZ $1F25         ; Clear the seven gates through $1F2B.
01:DC57   8   8   STZ $1F26
01:DC5A   8   8   STZ $1F27
01:DC5D   8   8   STZ $1F28
01:DC60   8   8   STZ $1F29
01:DC63   8   8   STZ $1F2A
01:DC66   8   8   STZ $1F2B
01:DC69   8   8   LDA #$04
01:DC6B   8   8   STA $01           ; Select retirement phase four.
01:DC6D   8   8   LDA #$80
01:DC6F   8   8   TRB $00           ; Clear only bit 7 of the slot byte.
01:DC71   8   8   JSL $08DC9C       ; Run shared release.
01:DC75   8   8   RTS
```

### 01:DC76

Retire the acquired item.

```asm
; Source    M   X   Instruction       Interpretation
01:DC76   8   8   STZ $1F4F         ; Clear the global set on contact.
01:DC79   8   8   JSL $00DB5C       ; Clear this actor via the shared slot service.
01:DC7D   8   8   RTS
```

### 01:D42A

Dispatch a health drop.

```asm
; Source    M   X   Instruction       Interpretation
01:D42A   8   8   LDX $01
01:D42C   8   8   JSR ($D433,X)     ; Use the phase to choose a bank $01 word.
01:D42F   8   8   JSR $D3ED         ; The wrapper calls the local continuation after the phase.
01:D432   8   8   RTL
```

### 01:D476

Check the active health drop.

```asm
; Source    M   X   Instruction       Interpretation
01:D476   8   8   JSL $00D813       ; Invoke the same item check as the tank.
01:D47A   8   8   BCC $01:D48A      ; Carry clear permits the active table.
01:D47C   8   8   LDA $0B
01:D47E   8   8   BPL $01:D485      ; On carry set, a clear subtype high bit requests phase four.
01:D480   8   8   JSL $00DB4B       ; Otherwise run the alternate removal helper.
01:D484   8   8   RTS
```

### 01:D485

Request drop removal.

```asm
; Source    M   X   Instruction       Interpretation
01:D485   8   8   LDA #$04
01:D487   8   8   STA $01           ; Set the retirement phase.
01:D489   8   8   RTS
```

### 01:D48A

Choose the active drop state.

```asm
; Source    M   X   Instruction       Interpretation
01:D48A   8   8   LDX $02
01:D48C   8   8   JMP ($D48F,X)     ; State $06 resolves to the recovery substate table.
```

### 01:D57A

One health drop contact path.

```asm
; Source    M   X   Instruction       Interpretation
01:D57A   8   8   JSL $01D40B       ; Check contact.
01:D57E   8   8   BEQ $01:D588      ; Without contact skip the collection path.
01:D580   8   8   LDA #$06
01:D582   8   8   STA $02           ; Set the active state to six.
01:D584   8   8   STZ $03           ; Start with substate zero.
01:D586   8   8   BRA $01:D58D      ; Unlike the shown tank contact, dispatch recovery immediately.
```

### 01:D588

Continue without contact.

```asm
; Source    M   X   Instruction       Interpretation
01:D588   8   8   JSL $08C673       ; Use the common continuation without starting recovery.
01:D58C   8   8   RTS
```

### 01:D58D

Select the health drop recovery substate.

```asm
; Source    M   X   Instruction       Interpretation
01:D58D   8   8   LDX $03
01:D58F   8   8   JMP ($D592,X)     ; Offsets 0, 2, 4 and 6 select four bank $01 words.
```

### 01:D59A

Choose between normal HP recovery and reserve storage.

```asm
; Source    M   X   Instruction       Interpretation
01:D59A   8   8   LDA $09FF
01:D59D   8   8   AND #$7F
01:D59F   8   8   CMP $1FD1         ; Compare low seven HP bits with maximum HP.
01:D5A2   8   8   BNE $01:D5EE      ; Any unequal value enters normal recovery. Only equality allows storage.
01:D5A4   8   8   LDA $0B
01:D5A6   8   8   AND #$7F
01:D5A8   8   8   STA $0000         ; Save the low seven subtype bits in absolute scratch. Zero denotes a large pickup.
01:D5AB   8   8   LDX #$00
01:D5AD   8   8   LDA $1FB6,X       ; Read an entire slot byte.
01:D5B0   8   8   BPL $01:D5DC      ; A clear ownership bit skips that slot, including a hole.
01:D5B2   8   8   CMP #$8E
01:D5B4   8   8   BCS $01:D5DC      ; Skip bytes at or above $8E.
01:D5B6   8   8   PHA               ; Save the eligible value across the request call.
01:D5B7   8   8   LDA #$16
01:D5B9   8   8   JSL $008549       ; Issue the initial fill request.
01:D5BD   8   8   PLA
01:D5BE   8   8   INC A
01:D5BF   8   8   STA $1FB6,X       ; Commit one reserve unit immediately.
01:D5C2   8   8   CMP #$8E
01:D5C4   8   8   BEQ $01:D5E6      ; If now full, skip the second unit even for a large drop.
01:D5C6   8   8   LDY $0000
01:D5C9   8   8   BNE $01:D5E1      ; A nonzero small subtype exits after one unit.
01:D5CB   8   8   INC A
01:D5CC   8   8   STA $1FB6,X       ; Commit the second large-drop unit to the same slot.
01:D5CF   8   8   CMP #$8E
01:D5D1   8   8   BEQ $01:D5E6      ; A full result also bypasses the delayed request.
01:D5D3   8   8   LDA #$06
01:D5D5   8   8   STA $03           ; Select substate six only if two units were stored without reaching the cap.
01:D5D7   8   8   LDA #$04
01:D5D9   8   8   STA $26           ; Delay the follow-up by four visits. The units are already stored.
01:D5DB   8   8   RTS
```

### 01:D5DC

Scan at most four slots or retire.

```asm
; Source    M   X   Instruction       Interpretation
01:D5DC   8   8   INX
01:D5DD   8   8   CPX #$04
01:D5DF   8   8   BNE $01:D5AD      ; Advance across unowned and full slots until X reaches four.
01:D5E1   8   8   LDA #$04
01:D5E3   8   8   STA $01           ; Switch to retirement after a single-unit fill or an unsuccessful search.
01:D5E5   8   8   RTS
```

### 01:D5E6

Signal a newly full tank.

```asm
; Source    M   X   Instruction       Interpretation
01:D5E6   8   8   LDA #$17
01:D5E8   8   8   JSL $008549       ; Notify completion only on reaching $8E.
01:D5EC   8   8   BRA $01:D5E1      ; Retire without spilling excess into a later slot.
```

### 01:D5EE

Set up normal HP recovery instead of filling a reserve.

```asm
; Source    M   X   Instruction       Interpretation
01:D5EE   8   8   LDA #$02
01:D5F0   8   8   STA $03           ; Substate two applies HP.
01:D5F2   8   8   LDA #$01
01:D5F4   8   8   STA $1F25         ; Raise the seven shared gates.
01:D5F7   8   8   STA $1F26
01:D5FA   8   8   STA $1F27
01:D5FD   8   8   STA $1F28
01:D600   8   8   STA $1F29
01:D603   8   8   STA $1F2A
01:D606   8   8   STA $1F2B
01:D609   8   8   STA $09E6         ; Set the player flag.
01:D60C   8   8   LDA #$7F
01:D60E   8   8   STA $1F4F         ; Publish $7F in the shared byte.
01:D611   8   8   LDA #$80
01:D613   8   8   TSB $00           ; Mark the slot by setting bit 7.
01:D615   8   8   LDA #$04
01:D617   8   8   STA $26           ; Four calls per recovery tick.
01:D619   8   8   LDX #$08
01:D61B   8   8   LDA $0B
01:D61D   8   8   AND #$7F
01:D61F   8   8   BEQ $01:D623      ; Subtype low seven bits zero keep the eight-unit budget.
01:D621   8   8   LDX #$02
01:D623   8   8   STX $27           ; Store eight for large or two for small.
01:D625   8   8   JSL $08DC64       ; Invoke common setup.
01:D629   8   8   RTS
```

### 01:D62A

Recover field HP one unit at a time.

```asm
; Source    M   X   Instruction       Interpretation
01:D62A   8   8   LDA $09FF
01:D62D   8   8   AND #$7F
01:D62F   8   8   BEQ $01:D65A      ; Zero current HP requests release.
01:D631   8   8   DEC $26
01:D633   8   8   BNE $01:D65E      ; Skip until the countdown expires.
01:D635   8   8   LDA #$04
01:D637   8   8   STA $26           ; Reload four for the next tick.
01:D639   8   8   LDA $09FF
01:D63C   8   8   AND #$7F
01:D63E   8   8   INC A
01:D63F   8   8   CMP $1FD1
01:D642   8   8   BCC $01:D64B      ; Below capacity retain the increment.
01:D644   8   8   LDA #$04
01:D646   8   8   STA $03           ; Reaching capacity selects release even if budget remains.
01:D648   8   8   LDA $1FD1
01:D64B   8   8   ORA #$80          ; Set bit 7 on the HP result.
01:D64D   8   8   STA $09FF         ; Write the new HP. No unused budget enters reserve storage.
01:D650   8   8   LDA #$15
01:D652   8   8   JSL $008549       ; Issue the tick request.
01:D656   8   8   DEC $27           ; Spend one unit of the drop budget.
01:D658   8   8   BNE $01:D65E      ; Return when budget remains, preserving any already selected release.
01:D65A   8   8   LDA #$04
01:D65C   8   8   STA $03           ; Select release at zero budget.
01:D65E   8   8   RTS
```

### 01:D65F

Release after field healing.

```asm
; Source    M   X   Instruction       Interpretation
01:D65F   8   8   STZ $1F25         ; Clear all seven global gates.
01:D662   8   8   STZ $1F26
01:D665   8   8   STZ $1F27
01:D668   8   8   STZ $1F28
01:D66B   8   8   STZ $1F29
01:D66E   8   8   STZ $1F2A
01:D671   8   8   STZ $1F2B
01:D674   8   8   STZ $1F4F         ; Clear the shared field marker.
01:D677   8   8   LDA #$04
01:D679   8   8   STA $01           ; Select retirement.
01:D67B   8   8   LDA #$80
01:D67D   8   8   TRB $00           ; Remove the slot high bit.
01:D67F   8   8   JSL $08DC9C       ; Call the release helper.
01:D683   8   8   RTS
```

### 01:D684

Delayed notification after a large reserve fill.

```asm
; Source    M   X   Instruction       Interpretation
01:D684   8   8   DEC $26
01:D686   8   8   BNE $01:D690      ; Return while the count is nonzero.
01:D688   8   8   LDA #$16
01:D68A   8   8   JSL $008549       ; At zero issue the second request without another reserve write.
01:D68E   8   8   BRA $01:D691      ; Clear the actor directly.
```

### 01:D690

Leave the delay active.

```asm
; Source    M   X   Instruction       Interpretation
01:D690   8   8   RTS               ; Return to the wrapper.
```

### 01:D691

Health drop retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:D691   8   8   JSL $00DB5C       ; Clear the actor slot.
01:D695   8   8   RTS
```

### 00:C1B4

Dispatch the active menu pane.

```asm
; Source    M   X   Instruction       Interpretation
00:C1B4   8   8   LDX $02
00:C1B6   8   8   JMP ($C1B9,X)     ; Offset two selects reserves and four selects the adjacent pane.
```

### 00:C20B

Enter the reserve pane from the first pane.

```asm
; Source    M   X   Instruction       Interpretation
00:C20B   8   8   BIT #$01
00:C20D   8   8   BEQ $00:C221      ; Without bit zero test the other direction.
00:C20F   8   8   LDA $1FB6
00:C212   8   8   BPL $00:C225      ; Only the first slot ownership bit gates this entry. Otherwise bypass the reserves.
00:C214   8   8   STX $28           ; Save the return cursor.
00:C216   8   8   LDX #$02
00:C218   8   8   JSR $C96C         ; Update the label using selector two.
00:C21B   8   8   LDX #$16          ; Choose the first tank cursor.
00:C21D   8   8   LDA #$02
00:C21F   8   8   BRA $00:C22B      ; Commit the reserve pane selector.
```

### 00:C221

Commit a change of pane.

```asm
; Source    M   X   Instruction       Interpretation
00:C221   8   8   BIT #$02
00:C223   8   8   BEQ $00:C237      ; No second direction skips this change.
00:C225   8   8   STX $28           ; Save the previous cursor for return.
00:C227   8   8   LDX #$1E
00:C229   8   8   LDA #$04
00:C22B   8   8   STX $0A           ; Write the chosen cursor value.
00:C22D   8   8   STA $02           ; Write pane two for reserves or four for its neighbor.
00:C22F   8   8   STZ $03           ; Clear the pane substate.
00:C231   8   8   LDA #$1C
00:C233   8   8   JSL $008549       ; Issue the navigation request.
00:C237   8   8   JMP $C65C         ; Tail-call the menu continuation.
```

### 00:C23A

Route idle or transferring reserves and refresh afterward.

```asm
; Source    M   X   Instruction       Interpretation
00:C23A   8   8   LDX $03
00:C23C   8   8   JSR ($C248,X)     ; The substate is the byte offset of one of two words in bank $00.
00:C23F   8   8   JSR $CA79         ; Refresh the health display after the handler.
00:C242   8   8   JSR $C9F4         ; Read the reserve display values after the same handler.
00:C245   8   8   JMP $C65C         ; Tail-call the shared menu continuation.
```

### 00:C24C

Convert cursor to slot before testing navigation.

```asm
; Source    M   X   Instruction       Interpretation
00:C24C   8   8   LDA $0A
00:C24E   8   8   SEC
00:C24F   8   8   SBC #$16          ; Subtract the first cursor value $16.
00:C251   8   8   LSR A             ; Divide by two to map $16, $18, $1A and $1C to slots zero through three.
00:C252   8   8   TAX
00:C253   8   8   LDA $0A13         ; Read the input byte once. The subsequent BIT tests preserve it.
00:C256   8   8   BIT #$0C
00:C258   8   8   BEQ $00:C260      ; If neither vertical bit is set, try horizontal movement.
00:C25A   8   8   TXA
00:C25B   8   8   EOR #$02          ; Flip slot bit one to change rows.
00:C25D   8   8   TAX
00:C25E   8   8   BRA $00:C28B      ; Check ownership of the destination.
```

### 00:C260

Try the previous column.

```asm
; Source    M   X   Instruction       Interpretation
00:C260   8   8   BIT #$02
00:C262   8   8   BEQ $00:C271      ; If bit one is clear try bit zero.
00:C264   8   8   DEX
00:C265   8   8   TXA
00:C266   8   8   LSR A
00:C267   8   8   BCC $00:C28B      ; An even decremented index remains inside the pane.
00:C269   8   8   LDA $28
00:C26B   8   8   STA $0A           ; Otherwise restore the saved cursor.
00:C26D   8   8   LDA #$00
00:C26F   8   8   BRA $00:C280      ; Leave for pane zero.
```

### 00:C271

Try the next column before activation.

```asm
; Source    M   X   Instruction       Interpretation
00:C271   8   8   BIT #$01
00:C273   8   8   BEQ $00:C29E      ; No directional bits remain. Test the activation bit using the original input byte.
00:C275   8   8   INX
00:C276   8   8   TXA
00:C277   8   8   LSR A
00:C278   8   8   BCS $00:C28B      ; An odd incremented index stays in the pane.
00:C27A   8   8   LDA #$1E
00:C27C   8   8   STA $0A           ; The other case selects the adjacent pane cursor.
00:C27E   8   8   LDA #$04
00:C280   8   8   STA $02           ; Commit the destination pane.
00:C282   8   8   STZ $03           ; Reset the pane substate.
00:C284   8   8   LDX #$00
00:C286   8   8   JSR $C96C         ; Update the label after leaving reserves.
00:C289   8   8   BRA $00:C297      ; Join navigation notification.
```

### 00:C28B

Accept an owned destination or leave the pane.

```asm
; Source    M   X   Instruction       Interpretation
00:C28B   8   8   LDA $1FB6,X
00:C28E   8   8   BPL $00:C27A      ; Unowned destinations go to cursor $1E.
00:C290   8   8   TXA
00:C291   8   8   ASL A
00:C292   8   8   CLC
00:C293   8   8   ADC #$16          ; Convert the slot to a cursor by doubling and adding $16.
00:C295   8   8   STA $0A           ; Commit the new cursor.
00:C297   8   8   LDA #$1C
00:C299   8   8   JSL $008549       ; Issue a navigation request.
00:C29D   8   8   RTS
```

### 00:C29E

Activate a nonempty selected reserve.

```asm
; Source    M   X   Instruction       Interpretation
00:C29E   8   8   BIT #$40
00:C2A0   8   8   BEQ $00:C2CA      ; Require bit $40 after the directional checks.
00:C2A2   8   8   LDA $09FF
00:C2A5   8   8   AND #$7F
00:C2A7   8   8   CMP $1FD1
00:C2AA   8   8   BEQ $00:C2CA      ; Reject equality between masked HP and capacity.
00:C2AC   8   8   STZ $2D           ; Clear full mode before the amount check.
00:C2AE   8   8   LDA $1FB6,X
00:C2B1   8   8   AND #$1F          ; Read five energy bits. This test does not recheck the ownership bit.
00:C2B3   8   8   BEQ $00:C2CA      ; Zero energy exits without starting a transfer.
00:C2B5   8   8   STX $2C           ; Remember the original slot across ticks.
00:C2B7   8   8   CMP #$0E
00:C2B9   8   8   BNE $00:C2BE      ; Only an amount exactly equal to fourteen gets the double budget.
00:C2BB   8   8   INC $2D           ; Set full mode.
00:C2BD   8   8   ASL A             ; Double fourteen to twenty-eight steps.
00:C2BE   8   8   STA $2B           ; Save the HP step budget.
00:C2C0   8   8   LDA #$02
00:C2C2   8   8   STA $2A           ; Two updates before the first step.
00:C2C4   8   8   STA $34           ; Set the transfer lock to two.
00:C2C6   8   8   LDA #$02
00:C2C8   8   8   STA $03           ; Select the drain handler.
00:C2CA   8   8   RTS
```

### 00:C2CB

Apply HP and drain a unit on the required parity.

```asm
; Source    M   X   Instruction       Interpretation
00:C2CB   8   8   DEC $2A
00:C2CD   8   8   BNE $00:C300      ; Return if the countdown is not yet zero.
00:C2CF   8   8   LDA #$02
00:C2D1   8   8   STA $2A           ; Reload two.
00:C2D3   8   8   LDA #$15
00:C2D5   8   8   JSL $008549       ; Issue a tick request even at maximum HP.
00:C2D9   8   8   LDA $09FF         ; Use the raw HP byte here, unlike activation.
00:C2DC   8   8   CMP $1FD1
00:C2DF   8   8   BEQ $00:C2E5      ; Equality skips only the increment. It does not end the transfer.
00:C2E1   8   8   INC A
00:C2E2   8   8   STA $09FF         ; Write one more HP.
00:C2E5   8   8   DEC $2B           ; Reduce remaining steps before testing parity.
00:C2E7   8   8   LDA $2D
00:C2E9   8   8   BEQ $00:C2F0      ; Partial mode always drains one unit per step.
00:C2EB   8   8   LDA $2B
00:C2ED   8   8   LSR A             ; Move bit zero of the new remainder to carry.
00:C2EE   8   8   BCC $00:C2F5      ; In full mode an even remainder skips the drain. The first step leaves 27 and drains.
00:C2F0   8   8   LDX $2C
00:C2F2   8   8   DEC $1FB6,X       ; Decrement the saved slot in place.
00:C2F5   8   8   LDA $2B
00:C2F7   8   8   BNE $00:C300      ; Any nonzero budget keeps the transfer active.
00:C2F9   8   8   JSR $C5DA         ; On the last step pool and redistribute immediately.
00:C2FC   8   8   STZ $34           ; Release the lock.
00:C2FE   8   8   STZ $03           ; Return to input handling. The countdown and full flag are not cleared here.
00:C300   8   8   RTS
```

### 00:C301

Return from the adjacent pane.

```asm
; Source    M   X   Instruction       Interpretation
00:C301   8   8   LDA $0A13
00:C304   8   8   BIT #$01
00:C306   8   8   BEQ $00:C310      ; When bit zero is clear, test the route toward reserves.
00:C308   8   8   LDA $28
00:C30A   8   8   STA $0A           ; Restore the saved cursor on the direct return.
00:C30C   8   8   LDA #$00
00:C30E   8   8   BRA $00:C324      ; Commit pane zero.
```

### 00:C310

Enter reserves from the adjacent pane.

```asm
; Source    M   X   Instruction       Interpretation
00:C310   8   8   BIT #$02
00:C312   8   8   BEQ $00:C32E      ; Require direction bit one.
00:C314   8   8   LDA $1FB6
00:C317   8   8   BPL $00:C308      ; If the first slot is absent, return to pane zero.
00:C319   8   8   LDA #$16
00:C31B   8   8   STA $0A           ; Select the first reserve.
00:C31D   8   8   LDX #$02
00:C31F   8   8   JSR $C96C         ; Refresh the label.
00:C322   8   8   LDA #$02
00:C324   8   8   STA $02           ; Store the destination pane.
00:C326   8   8   STZ $03           ; Reset the substate.
00:C328   8   8   LDA #$1C
00:C32A   8   8   JSL $008549       ; Issue a navigation request.
00:C32E   8   8   JMP $C65C         ; Tail-call the menu continuation.
```

### 00:C5DA

Sum the contiguous owned prefix, clear every amount and write the last partial slot.

```asm
; Source    M   X   Instruction       Interpretation
00:C5DA   8   8   STZ $0000         ; Start an unsigned byte total. Four valid full tanks sum to 56.
00:C5DD   8   8   LDX #$00
00:C5DF   8   8   LDA $1FB6,X
00:C5E2   8   8   BPL $00:C5F2      ; Stop adding at the first unowned byte. Empty owned bytes still participate.
00:C5E4   8   8   AND #$1F          ; Extract the same five bits used by activation.
00:C5E6   8   8   CLC
00:C5E7   8   8   ADC $0000
00:C5EA   8   8   STA $0000         ; Accumulate the units.
00:C5ED   8   8   INX
00:C5EE   8   8   CPX #$04
00:C5F0   8   8   BNE $00:C5DF      ; Bound summation to four slots.
00:C5F2   8   8   LDX #$00
00:C5F4   8   8   LDA #$80
00:C5F6   8   8   AND $1FB6,X       ; Retain only bit seven of each original slot.
00:C5F9   8   8   STA $1FB6,X       ; Clear every amount, including those beyond any ownership gap.
00:C5FC   8   8   INX
00:C5FD   8   8   CPX #$04
00:C5FF   8   8   BNE $00:C5F4      ; The clearing pass always processes four bytes.
00:C601   8   8   LDX #$00
00:C603   8   8   LDA $0000
00:C606   8   8   BEQ $00:C621      ; Stop when no energy remains.
00:C608   8   8   CMP #$0E
00:C60A   8   8   BCS $00:C613      ; At least fourteen units remain, so emit a full slot.
00:C60C   8   8   ORA #$80          ; Mark the last partial byte as owned.
00:C60E   8   8   STA $1FB6,X       ; Store one through thirteen units.
00:C611   8   8   BRA $00:C621      ; Return directly after the partial byte.
```

### 00:C613

Write another full reserve.

```asm
; Source    M   X   Instruction       Interpretation
00:C613   8   8   SEC
00:C614   8   8   SBC #$0E          ; Remove fourteen from the outstanding total.
00:C616   8   8   STA $0000         ; Keep the reduced amount in absolute scratch.
00:C619   8   8   LDA #$8E
00:C61B   8   8   STA $1FB6,X       ; Write the owned full byte $8E.
00:C61E   8   8   INX
00:C61F   8   8   BRA $00:C603      ; Iterate until the sum is exhausted. The bound relies on valid input amounts.
```

### 00:C621

Repacking complete.

```asm
; Source    M   X   Instruction       Interpretation
00:C621   8   8   RTS               ; Return to the same transfer update.
```

### 00:C9F4

Read the display values separately from the transfer math.

```asm
; Source    M   X   Instruction       Interpretation
00:C9F4   8   8   LDX #$00
00:C9F6   8   8   LDA $1FB6,X
00:C9F9   8   8   BPL $00:CA0D      ; Stop showing new slots at the first unowned byte.
00:C9FB   8   8   AND #$0F          ; Display uses four value bits rather than the five used in activation.
00:C9FD   8   8   CMP #$0F
00:C9FF   8   8   BCC $00:CA03      ; Display values below fifteen pass through.
00:CA01   8   8   LDA #$0E          ; Clamp the remaining display case to fourteen.
00:CA03   8   8   PHX
00:CA04   8   8   JSR $CA0E         ; Process this value while the slot index is saved.
00:CA07   8   8   PLX
00:CA08   8   8   INX
00:CA09   8   8   CPX #$04
00:CA0B   8   8   BNE $00:C9F6      ; Process at most four slots.
00:CA0D   8   8   RTS
```

## Sources

- `docs/objects/native-sub-tank-source.json`
- `docs/native-pause-menus.md`
- `docs/parity/pause-menus/native-reserve-transfers.json`
- `docs/parity/pause-menus/x2-reserve-transfer.csv`
- `XSharp/Engine/SubTanks.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Items/SubTankItem.cs`
- `tests/XSharp.LevelSmoke/SubTankSmoke.cs`

## Open questions

- An offline calculation from initial HP, the four starting bytes and selected index matched HP, all four reserve bytes, substate, countdown, remaining, full and lock in all 3456 retained X2 rows across 54 cases. This compares the transfer arithmetic against existing controlled menu captures. It does not exercise movement, item spawning or a live game.
- The ownership-gap trace is a forced layout. In that trace the owned fourth tank loses its three units when the second slot is absent. CompactSubTanks in XSharp/Engine/SubTanks.cs pools ordered owned IDs. The campaign representation does not establish support for raw unowned holes.
- SubTankItem.OnCollecting reaches StartSubTankAcquiring in BaseEngine.cs, where Freeze receives 84 and the callback is empty. The ROM loads an 80-count hold plus separate setup and release. A total frame difference or missing campaign grant cannot be inferred from those calls alone.
- The raw HP flag lifetime between field and menu is outside this slice. Activation masks bit 7, while the drain step compares the unmasked byte for equality. Acquisition mask assignment, collision internals, movement and auxiliary services remain untraced.
