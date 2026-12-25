# X2 — Weapon collision, resistance lookup and Wire Sponge defeat

Static X2 USA review, SHA-1 637079014421563283cded6aeaa0604597b2e33c. The first overlapping weapon ends the nine-slot scan, even on immunity. A zero numeric cell writes weapon state $08 and receiver bit 7 while returning zero. A control $80 cell instead writes weapon state $04 and bypasses the HP write. Wire Sponge accepts only nonzero results, uses masked HP to identify defeat, and saves the weapon column. Only lethal $0B takes the split route. Both routes share the $2A:BFCB phase machine and complete on the next poll after +$33 becomes $FF. The two 60-count waits surround an externally scheduled task. XSharp should distinguish the accepted-hit callback from the projectile side effects, and supply DefeatComplete only at the final poll.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Receiver direct page | +$30 | 1 | Nonzero inhibits the entire weapon scan. This is distinct from the Wire Sponge flash timer at +$37. | `08:D7A4` |
| Receiver direct page | +$0E | 1 | The weapon scan requires a nonzero value. | `08:D7A8` |
| Weapon array at $10D8 | +$00 | 1 | Nonzero marks a candidate slot. Base advances by $40 bytes, ending before $1318. | `08:D7B1`, `08:D7C7`, `08:D7CB` |
| Weapon array at $10D8 | +$30 | 1 | Zero permits testing. A surviving numeric hit increments this field except on weapon $0F. The $80 handler also exempts $04. | `08:D7B6`, `08:DB23`, `08:DB93` |
| Weapon slot indexed by X | +$0A | 1 | Column byte. It is added without scaling to the word selected by the receiver. Neither index is range checked here. | `08:DAA0`, `08:DABD`, `08:DB1C` |
| Weapon slot indexed by X | +$38 | 2 | For column $07 only, receives the current receiver direct-page address before row lookup. | `08:DAAE`, `08:DAAF` |
| Weapon slot indexed by X | +$01 | 1 | Response state. Numeric survivor writes $08, lethal writes $06 and control $80 writes $04. | `08:DB13`, `08:DB31`, `08:DB82` |
| Shared scratch | $0004 | 1 | Primary return byte. Zero for a zero numeric cell or control $80, one for positive surviving damage and $FF on lethal subtraction. | `08:DACE`, `08:DAE9`, `08:DB2C`, `08:DB96`, `08:DB54`, `08:DB77` |
| Shared scratch | $0005 | 1 | Secondary status, initially zero and incremented by control $80. Nonzero explicitly sets V before returning. | `08:DAC3`, `08:DB99`, `08:DB58`, `08:DB75` |
| Shared WRAM | $1F2D | 1 | Facing mask. Set to $40 if weapon X velocity is negative, or zero with weapon X at least receiver X. Otherwise zero. | `08:DB3A`, `08:DB46`, `04:9D25`, `04:9D42` |
| Shared WRAM | $1F2F | 1 | Published weapon column, later copied by the boss on a nonzero result. | `08:DAC9`, `04:9CF3`, `04:9D16` |
| Shared WRAM | $1F30 | 2 | Address of the selected weapon slot. | `08:DA9D` |
| Receiver direct page | +$27 | 1 | Bits 0 to 6 hold HP. The scan clears bit 7 before testing. Numeric hits set bit 7 even on a zero cell, while $80 response bypasses that write. | `08:D79C`, `08:D7A0`, `08:DAFD`, `08:DB09`, `08:DB28`, `08:DB36`, `04:9D0C` |
| Damage table at $06:F3A4 | +$0A | 2 | Selector 5 displacement $008C leads to $06:F430. Columns $0B and $14 are zero, $04 is eight and $07 is control $80. | `08:DAB9`, `08:DAD4`, `08:DB02` |
| Damage table at $06:F3A4 | +$12 | 2 | Selector 9 displacement $01BC leads to $06:F560. Columns $0B and $14 give 2 and 5, $04 gives 16 and $07 is control $80. | `08:DAB9`, `08:DAD4`, `08:DB02` |
| Wire Sponge direct page | +$01 | 1 | Primary byte offset. Setting $04 on the lethal update admits the defeat handler on the next dispatch. | `04:9A29`, `04:9D49` |
| Wire Sponge direct page | +$28 | 1 | Receiver selector, normally nine, or five during flash. Action $0A bypasses this rewrite. | `04:9CD5`, `04:9CDF`, `08:DAB2` |
| Wire Sponge direct page | +$37 | 1 | Flash count. Read before the scan, then decremented on surviving updates. A new hit stores 60 and ends the same update at 59. | `04:9CD9`, `04:9D14`, `04:A900` |
| Wire Sponge direct page | +$3D | 1 | Last accepted weapon column. Lethal $0B alone selects the split path. | `04:9CF6`, `04:A70C` |
| Wire Sponge direct page | +$3B | 1 | Even byte offset into the local defeat table. Zero initializes, two waits, four completes and six dispatches the split. | `04:9D4F`, `04:A6E5`, `04:A714`, `04:A719`, `04:A737` |
| Shared WRAM | $1FAD | 1 | Stage byte. Equality to $0C selects rematch completion. | `08:E2DF`, `08:E2E2` |
| Shared WRAM | $1FC5 | 1 | Ordinary Wire Sponge reward byte, overwritten with $FF on normal completion. | `04:A741` |
| Shared WRAM | $1FD9 | 1 | The rematch branch sets bit 1 while preserving all other bits. | `04:A752` |
| Wire Sponge direct page | +$3C | 1 | Even byte offset into the seven split handlers. The state becomes $0A before the optional fragment allocation. | `04:9D51`, `04:A757`, `04:A76C`, `04:A793`, `04:A7B9`, `04:A7DE`, `04:A863`, `04:A8C4` |
| Wire Sponge direct page | +$39 | 1 | Landing and drift countdown. Landing consumes 30 decrements. Fragment success reloads 60. Failure leaves the prior value for the next byte decrement. | `04:A7C3`, `04:A7D8`, `04:A8A5`, `04:A8B2` |
| Wire Sponge direct page | +$1A | 2 | Signed horizontal velocity, negated on split entry and later set to plus or minus 16 subpixels. | `04:A776`, `04:A77C`, `04:A879` |
| Defeated boss direct page | +$02 | 1 | Even outer offset into $2A:BFD5. Zero runs the opening wait, two manages the external task and four waits before completion. | `04:9D4B`, `2A:BFD0`, `2A:C006`, `2A:C060` |
| Defeated boss direct page | +$03 | 1 | Nested byte offset. The opening table has two entries, the task table three. Reset on either outer transition. | `04:9D4D`, `2A:BFDB`, `2A:BFF9`, `2A:C008`, `2A:C00B`, `2A:C023`, `2A:C043`, `2A:C062` |
| Defeated boss direct page | +$33 | 1 | Completion status cleared on Wire Sponge defeat. One marks external status five. The terminal value $FF is set only after the final countdown. | `04:A6F3`, `04:A722`, `2A:C03F`, `2A:C07F`, `04:A8D3` |
| Defeated boss direct page | +$34 | 1 | Separate 60-count waits reuse this field, initially on entry and again when external status bit 7 appears. | `2A:BFF5`, `2A:BFFC`, `2A:C05C`, `2A:C065` |
| Shared WRAM | $0058 | 1 | External task status. The polling state waits for exactly five, then a separate state requires bit 7. | `2A:C02C`, `2A:C02F`, `2A:C055` |
| Shared WRAM | $09FF | 1 | Raw player health. The final countdown masks the status bit before deciding whether to perform the word copies. | `04:9CC8`, `2A:C069`, `2A:C06C` |
| Damage table at $06:F3A4 | +$00 | 2 | Selector zero uses relative displacement $00B2. All 38 native cells at $06:F456 select handler $80. | `04:A507`, `08:DAB9`, `08:DAD4` |
| Defeated boss direct page | +$35 | 1 | Auxiliary effect countdown, initialized to one and reloaded using external status. | `2A:C027`, `2A:C12A`, `2A:C138` |
| Shared WRAM | $09CC | 1 | Low two bits must be clear for the shared effect to attempt a small-slot allocation. | `2A:C0DC`, `2A:C0DF`, `2A:C0E1` |
| Small slots starting at $1818 | +$00 | 2 | The allocation test reads a word every $20 bytes. The caller increments the first byte to claim a free entry. | `00:DA9C`, `00:DAA3`, `00:DAA7`, `2A:C0E9` |
| Effect data in bank $06 | $B581 | 5 | For status 0 through 4 the sampled countdown reloads are 10, 9, 8, 7 and 7. This assumes DBR $06. | `2A:C132`, `2A:C135`, `2A:C138` |
| Effect data in bank $06 | $B56D | 20 | Five pairs of little-endian words. The code duplicates each word to scratch in turn. This assumes DBR $06 and status below five. | `2A:C140`, `2A:C149` |
| Task slot with direct page zero | $0052 | 2 | Constructed task offset $93A8. The store uses $32 plus the task index $20. The low and high bytes are separate immediate operands. | `2A:C016`, `2A:C018`, `2A:C019`, `2A:C01B`, `00:81A3` |
| Task slot with direct page zero | $0050 | 2 | Two initial task bytes written as $0101 at $30 plus the task index $20. | `00:81A5`, `00:81A8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:81B2` | `A0 81` | `00` | `00:81A0` | `00:81B1` | Same-bank registration call with direct page temporarily zero. |
| `04:9A31` | `8C 9C` | `04` | `04:9C8C` | `04:9A2B` | Offset $02 of the primary dispatch table selects the combat routine. |
| `04:9A33` | `E5 A6` | `04` | `04:A6E5` | `04:9A2B` | Offset $04 selects the local defeat dispatcher. |
| `04:9CE8` | `9A D7 08` | encoded | `08:D79A` | `04:9CE7` | Long call to the shared weapon scan. |
| `04:9D37` | `ED A8` | `04` | `04:A8ED` | `04:9D36` | Flash update after resolution. |
| `04:9D67` | `F0 A4` | `04` | `04:A4F0` | `04:9CC1` | Action offset $0A selects the charge dispatcher. |
| `04:A4F5` | `01 A5` | `04` | `04:A501` | `04:A4F2` | Offset zero installs resistance row zero. |
| `04:A6EB` | `F3 A6` | `04` | `04:A6F3` | `04:A6E7` | Local defeat offset zero initializes the route. |
| `04:A6ED` | `22 A7` | `04` | `04:A722` | `04:A6E7` | Offset two polls ordinary defeat. |
| `04:A6EF` | `39 A7` | `04` | `04:A739` | `04:A6E7` | Offset four enters completion after the state write. |
| `04:A6F1` | `57 A7` | `04` | `04:A757` | `04:A6E7` | Offset six invokes the split dispatcher. |
| `04:A727` | `CB BF 2A` | encoded | `2A:BFCB` | `04:A726` | Long call to the shared defeat service. |
| `04:A73A` | `DF E2 08` | encoded | `08:E2DF` | `04:A739` | Long call distinguishing a rematch by stage number. |
| `04:A74D` | `F1 E2 08` | encoded | `08:E2F1` | `04:A74C` | Long call preparing the rematch exit. |
| `04:A75C` | `6A A7` | `04` | `04:A76A` | `04:A759` | Offset zero initializes the split. |
| `04:A75E` | `8D A7` | `04` | `04:A78D` | `04:A759` | Offset two polls the shared opening phase. |
| `04:A760` | `A1 A7` | `04` | `04:A7A1` | `04:A759` | Offset four applies gravity and terrain response. |
| `04:A762` | `D8 A7` | `04` | `04:A7D8` | `04:A759` | Offset six holds the landing and requests debris. |
| `04:A764` | `5D A8` | `04` | `04:A85D` | `04:A759` | Offset eight waits for the animation end and requests the detached actor. |
| `04:A766` | `B2 A8` | `04` | `04:A8B2` | `04:A759` | Offset $0A decrements the drift timer. |
| `04:A768` | `D3 A8` | `04` | `04:A8D3` | `04:A759` | Offset $0C waits for final completion. |
| `04:A79D` | `CB BF 2A` | encoded | `2A:BFCB` | `04:A79C` | Long call to the shared opening phase. |
| `04:A87E` | `97 DA 00` | encoded | `00:DA97` | `04:A87D` | The small-slot result controls whether the drift timer is written. |
| `04:A8D8` | `39 A7` | `04` | `04:A739` | `04:A8D7` | Direct transition to the final stage test without passing through the ordinary offset store. |
| `04:A8DB` | `CB BF 2A` | encoded | `2A:BFCB` | `04:A8DA` | Long call to resume shared defeat after separation. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Long call to the overlap test. Carry controls slot acceptance. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Same-bank jump to the resolver with X still selecting this weapon. |
| `08:DB5E` | `91 E1 08` | encoded | `08:E191` | `08:DB5D` | Long call after the direction and result have been prepared. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Program-bank handler for $80. Masking leaves byte offset zero in the two-byte entry table. |
| `2A:BFD5` | `DB BF` | `2A` | `2A:BFDB` | `2A:BFD2` | Outer offset zero starts the opening phase. |
| `2A:BFD7` | `0B C0` | `2A` | `2A:C00B` | `2A:BFD2` | Outer offset two enters the external task phase. |
| `2A:BFD9` | `65 C0` | `2A` | `2A:C065` | `2A:BFD2` | Outer offset four selects final countdown. |
| `2A:BFE3` | `E7 BF` | `2A` | `2A:BFE7` | `2A:BFDD` | Opening substate zero sets up the first wait. |
| `2A:BFE5` | `FC BF` | `2A` | `2A:BFFC` | `2A:BFDD` | Opening substate two decrements the counter. |
| `2A:C010` | `16 C0` | `2A` | `2A:C016` | `2A:C00D` | Task substate zero constructs the address and launches the task. |
| `2A:C012` | `2C C0` | `2A` | `2A:C02C` | `2A:C00D` | Task substate two polls for status five. |
| `2A:C014` | `55 C0` | `2A` | `2A:C055` | `2A:C00D` | Task substate four checks bit 7. |
| `2A:C01E` | `AC 81 00` | encoded | `00:81AC` | `2A:C01D` | Long call to register the task in slot $20. The address in A is assembled separately. |
| `2A:C050` | `DC C0` | `2A` | `2A:C0DC` | `2A:C04F` | Same-bank call for statuses below three. |
| `2A:C053` | `2A C1` | `2A` | `2A:C12A` | `2A:C052` | Same-bank jump to the auxiliary counter. |
| `2A:C0E4` | `97 DA 00` | encoded | `00:DA97` | `2A:C0E3` | Long call testing for a small actor slot. |
| `2A:C100` | `42 CB 08` | encoded | `08:CB42` | `2A:C0FF` | First draw after successful allocation, used for horizontal spread. |
| `2A:C114` | `42 CB 08` | encoded | `08:CB42` | `2A:C113` | Second draw, used for vertical spread. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:81A0

Store the task word and enable the slot.

```asm
; Source    M   X   Instruction       Interpretation
00:81A0   8   8   PHP
00:81A1   8   8   REP #$20          ; Expose the full task address by restoring the 16-bit accumulator width.
00:81A3  16   8   STA $32,X         ; For X=$20 write $93A8 to $0052.
00:81A5  16   8   LDA #$0101
00:81A8  16   8   STA $30,X         ; Initialize the two leading task bytes at $0050 with $0101.
00:81AA  16   8   PLP               ; Restore A8 and X8 from the saved caller flags.
```

### 00:81AB

Return to the direct-page wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:81AB   8   8   RTS               ; Resume at the direct-page restoration.
```

### 00:81AC

Register the constructed task address with direct page temporarily zero.

```asm
; Source    M   X   Instruction       Interpretation
00:81AC   8   8   PHD               ; Save the defeated boss direct page.
00:81AD   8   8   PEA $0000
00:81B0   8   8   PLD               ; Set direct page to zero for the indexed stores.
00:81B1   8   8   JSR $81A0         ; Register using X=$20 and the two-byte accumulator contents.
00:81B4   8   8   PLD               ; Restore the boss direct page.
00:81B5   8   8   RTL
```

### 00:93A8

Initialize external status on task execution.

```asm
; Source    M   X   Instruction       Interpretation
00:93A8   8   8   STZ $0058         ; Clear $0058 at task entry, distinct from the registration writes.
```

### 00:DA97

Allocate by testing the two leading bytes of each small slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; Force 16-bit A and indexes, including when the caller enters in byte mode.
00:DA99  16  16   LDX #$1818        ; Start at $1818.
00:DA9C  16  16   LDA $0000,X       ; A free slot has a zero leading word.
00:DA9F  16  16   BEQ $00:DAFF      ; Return its address in X with Z set.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Try the next $20-byte slot.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; The upper limit $1D18 is exclusive, so the pool has forty slots.
00:DAAC  16  16   SEP #$20          ; Narrow A but retain X16.
00:DAAE   8  16   LDA #$01          ; Signal failure with A=1 and Z clear.
00:DAB0   8  16   RTL
```

### 00:DAFF

Report a free small slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force A8 and Z set. The caller remains responsible for claiming the slot in X.
00:DB01   8  16   RTL
```

### 04:9A29

Dispatch Wire Sponge by an even primary state offset.

```asm
; Source    M   X   Instruction       Interpretation
04:9A29   8   8   LDX $01           ; The boss convention uses byte-sized state indexes. The combat handler and the defeat handlers return in byte mode.
04:9A2B   8   8   JSR ($9A2F,X)     ; State $02 enters combat. State $04 enters defeat.
04:9A2E   8   8   RTL
```

### 04:9CBF

Run the selected action and player contact before selecting weapon resistance.

```asm
; Source    M   X   Instruction       Interpretation
04:9CBF   8   8   LDX $02
04:9CC1   8   8   JSR ($9D5D,X)     ; Run the current action using +$02 as a byte offset.
04:9CC4   8   8   JSL $08D752       ; Player contact runs before the weapon scan.
04:9CC8   8   8   LDA $09FF
04:9CCB   8   8   BNE $04:9CD1      ; A nonzero raw player health byte skips this local suppression write.
04:9CCD   8   8   LDA #$01
04:9CCF   8   8   STA $30           ; Inhibit weapon scanning if the raw player byte was zero.
04:9CD1   8   8   LDA $02
04:9CD3   8   8   CMP #$0A
04:9CD5   8   8   BEQ $04:9CE1      ; Action $0A preserves the row installed by the action.
04:9CD7   8   8   LDA #$09
04:9CD9   8   8   LDX $37
04:9CDB   8   8   BEQ $04:9CDF      ; When the flash counter is zero retain row 9, otherwise select row 5.
04:9CDD   8   8   LDA #$05
04:9CDF   8   8   STA $28           ; Publish the resistance selector before testing overlaps.
04:9CE1   8   8   LDA #$00
04:9CE3   8   8   STA $7FCD93       ; Clear the shared response byte for this update.
04:9CE7   8   8   JSL $08D79A       ; Call the weapon scanner, which returns with byte accumulator and indexes.
04:9CEB   8   8   BEQ $04:9D36      ; Zero result skips all boss hit reactions, even if a zero cell changed the weapon.
04:9CED   8   8   LDA #$21
04:9CEF   8   8   JSL $00851E       ; Request service $21 on any accepted hit.
04:9CF3   8   8   LDA $1F2F
04:9CF6   8   8   STA $3D           ; Save the winning column for later use by the defeat routine.
04:9CF8   8   8   LDA $7FCD94
04:9CFC   8   8   BNE $04:9D0C      ; Only a zero shared phase allows the low-health transition.
04:9CFE   8   8   LDA $27
04:9D00   8   8   AND #$7F
04:9D02   8   8   CMP #$0A
04:9D04   8   8   BPL $04:9D0C      ; Skip the phase change for ten or more remaining HP.
04:9D06   8   8   LDA #$03
04:9D08   8   8   STA $7FCD94       ; Set shared phase three before checking for defeat.
04:9D0C   8   8   LDA $27
04:9D0E   8   8   AND #$7F
04:9D10   8   8   BEQ $04:9D3E      ; Ignore the hit flag. Zero remaining HP selects defeat before checking weaknesses.
04:9D12   8   8   LDA #$3C
04:9D14   8   8   STA $37           ; Start a 60-count flash.
04:9D16   8   8   LDA $1F2F
04:9D19   8   8   CMP #$0B
04:9D1B   8   8   BEQ $04:9D21      ; Column $0B requests recoil on a surviving hit.
04:9D1D   8   8   CMP #$14
04:9D1F   8   8   BNE $04:9D36      ; Column $14 also requests recoil. Other columns go directly to the flash update.
04:9D21   8   8   LDA #$40
04:9D23   8   8   TRB $11           ; Remove old facing.
04:9D25   8   8   LDA $1F2D
04:9D28   8   8   TSB $11           ; Apply the resolver direction mask.
04:9D2A   8   8   LDA #$01
04:9D2C   8   8   STA $7FCD93       ; Publish the recoil indication.
04:9D30   8   8   LDA #$0C
04:9D32   8   8   STA $02           ; Set the action offset to $0C.
04:9D34   8   8   STZ $03           ; Reset the action substate.
04:9D36   8   8   JSR $A8ED         ; Advance flash on this very update, including when the counter was just set.
04:9D39   8   8   JSL $00D859       ; Call the common update before returning.
04:9D3D   8   8   RTS
```

### 04:9D3E

Prepare a clean defeat dispatch on the next boss update.

```asm
; Source    M   X   Instruction       Interpretation
04:9D3E   8   8   LDA #$40
04:9D40   8   8   TRB $11           ; Clear bit 6 of facing.
04:9D42   8   8   LDA $1F2D
04:9D45   8   8   TSB $11           ; Merge the hit direction.
04:9D47   8   8   LDA #$04
04:9D49   8   8   STA $01           ; Primary state becomes $04.
04:9D4B   8   8   STZ $02           ; Reset +$02 for use by the shared defeat sequence.
04:9D4D   8   8   STZ $03           ; Reset its nested substate.
04:9D4F   8   8   STZ $3B           ; Begin local defeat at offset zero.
04:9D51   8   8   STZ $3C           ; Begin the optional split path at offset zero.
04:9D53   8   8   LDA #$01
04:9D55   8   8   STA $1F1D         ; Set the shared flag at $1F1D.
04:9D58   8   8   JSL $00D859       ; Call the common update and return without running the defeat dispatcher yet.
04:9D5C   8   8   RTS
```

### 04:A4F0

Dispatch charge action by substate.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F0   8   8   LDX $03           ; Read the action substate after entering action $0A.
04:A4F2   8   8   JMP ($A4F5,X)     ; Select the charge phase from bank $04.
```

### 04:A501

Install the reflecting row on charge initialization.

```asm
; Source    M   X   Instruction       Interpretation
04:A501   8   8   LDA #$02
04:A503   8   8   STA $03           ; Advance the charge substate.
04:A505   8   8   STZ $2F           ; Clear +$2F.
04:A507   8   8   STZ $28           ; Install row zero. All 38 reviewed cells at $06:F456 contain control $80.
04:A509   8   8   LDA #$10
04:A50B   8   8   JSL $08C690       ; Request selector $10. The rest of charge setup is outside this slice.
```

### 04:A6E5

Dispatch the local defeat path.

```asm
; Source    M   X   Instruction       Interpretation
04:A6E5   8   8   LDX $3B           ; Read +$3B as an even table offset.
04:A6E7   8   8   JSR ($A6EB,X)     ; Choose initialization, ordinary wait, completion or split.
04:A6EA   8   8   RTS
```

### 04:A6F3

Initialize defeat and choose the special branch only for column $0B.

```asm
; Source    M   X   Instruction       Interpretation
04:A6F3   8   8   STZ $33           ; Clear the shared completion field.
04:A6F5   8   8   STZ $3C           ; Reset the split substate.
04:A6F7   8   8   STZ $00CB         ; Clear the first of three adjacent shared bytes.
04:A6FA   8   8   STZ $00CC         ; Clear the second byte.
04:A6FD   8   8   STZ $00CD         ; Clear the third byte.
04:A700   8   8   LDA #$01
04:A702   8   8   STA $7FCD94       ; Set the shared phase to one.
04:A706   8   8   LDA #$01
04:A708   8   8   STA $7FCD93       ; Set the related response byte to one.
04:A70C   8   8   LDA $3D           ; Use the persisted column, independent of subsequent global scratch changes.
04:A70E   8   8   CMP #$0B
04:A710   8   8   BNE $04:A717      ; Every other lethal column, including $14, follows the ordinary sequence.
04:A712   8   8   LDA #$06
04:A714   8   8   STA $3B           ; Select the split dispatcher for a future update.
04:A716   8   8   RTS
```

### 04:A717

Initialize ordinary defeat.

```asm
; Source    M   X   Instruction       Interpretation
04:A717   8   8   LDA #$02
04:A719   8   8   STA $3B           ; Select the ordinary wait handler.
04:A71B   8   8   LDA #$12
04:A71D   8   8   JSL $08C690       ; Request animation selector $12.
04:A721   8   8   RTS
```

### 04:A722

Poll completion before advancing ordinary defeat.

```asm
; Source    M   X   Instruction       Interpretation
04:A722   8   8   LDA $33
04:A724   8   8   BMI $04:A735      ; Bit 7 of +$33 permits completion. The shared helper is skipped on that update.
04:A726   8   8   JSL $2ABFCB       ; Advance shared boss defeat.
04:A72A   8   8   JSL $08C673       ; Advance the animation script.
04:A72E   8   8   LDA $0E
04:A730   8   8   STA $7FCD94       ; Copy display byte +$0E to the shared phase location.
04:A734   8   8   RTS
```

### 04:A735

Complete the ordinary encounter or branch to the rematch exit.

```asm
; Source    M   X   Instruction       Interpretation
04:A735   8   8   LDA #$04
04:A737   8   8   STA $3B           ; Store completion state $04. The split path can enter directly at $A739.
04:A739   8   8   JSL $08E2DF       ; Compare the current stage to $0C.
04:A73D   8   8   BEQ $04:A74C      ; Stage $0C uses the rematch branch.
04:A73F   8   8   LDA #$FF
04:A741   8   8   STA $1FC5         ; Set the normal reward byte to $FF.
04:A744   8   8   INC $1F36         ; Increment the shared completion byte.
04:A747   8   8   JSL $00DB5C       ; Both routes call the same cleanup service.
04:A74B   8   8   RTS
```

### 04:A74C

Record the rematch clear bit.

```asm
; Source    M   X   Instruction       Interpretation
04:A74C   8   8   JSL $08E2F1       ; Run the rematch helper before modifying the bitset.
04:A750   8   8   LDA #$02
04:A752   8   8   TSB $1FD9         ; Set bit 1 without clearing the other victories.
04:A755   8   8   BRA $04:A747      ; Rejoin cleanup without normal reward writes.
```

### 04:A757

Select a split phase using the local offset at +$3C.

```asm
; Source    M   X   Instruction       Interpretation
04:A757   8   8   LDX $3C           ; The lethal transition clears this state before selecting the split.
04:A759   8   8   JMP ($A75C,X)     ; Jump through the seven contiguous bank $04 addresses.
```

### 04:A76A

Reverse the incoming velocity and share the ordinary opening wait.

```asm
; Source    M   X   Instruction       Interpretation
04:A76A   8   8   LDA #$02
04:A76C   8   8   STA $3C           ; Select the wait phase and continue into its first call.
04:A76E   8   8   LDA #$12
04:A770   8   8   JSL $08C690       ; Request selector $12.
04:A774   8   8   REP #$20
04:A776  16   8   LDA $1A
04:A778  16   8   EOR #$FFFF
04:A77B  16   8   INC A
04:A77C  16   8   STA $1A           ; Negate the complete horizontal velocity word.
04:A77E  16   8   STZ $1C           ; Clear the vertical velocity word.
04:A780  16   8   SEP #$20
04:A782   8   8   STZ $1F           ; Clear the high byte of the acceleration.
04:A784   8   8   LDA #$40
04:A786   8   8   STA $1E           ; Set acceleration to $0040.
04:A788   8   8   LDA #$01
04:A78A   8   8   STA $1F1D         ; Raise the shared flag.
04:A78D   8   8   LDA $02
04:A78F   8   8   BEQ $04:A79C      ; While the shared phase is zero, call the shared opening sequence and return.
04:A791   8   8   LDA #$04
04:A793   8   8   STA $3C           ; Move to local phase four once shared +$02 is nonzero.
04:A795   8   8   LDA #$01
04:A797   8   8   STA $1F1D         ; Raise the flag again.
04:A79A   8   8   BRA $04:A7A1      ; Branch directly into the first falling step on this invocation.
```

### 04:A79C

Advance only the shared opening phase.

```asm
; Source    M   X   Instruction       Interpretation
04:A79C   8   8   JSL $2ABFCB       ; The call which changes +$02 to two returns before the first falling step.
04:A7A0   8   8   RTS
```

### 04:A7A1

Apply gravity and terrain response before testing the landing hold.

```asm
; Source    M   X   Instruction       Interpretation
04:A7A1   8   8   LDA #$FF
04:A7A3   8   8   STA $2F           ; Set the probe byte to $FF.
04:A7A5   8   8   JSL $00D98D       ; Advance position with gravity.
04:A7A9   8   8   JSL $08CD5E       ; Update terrain contact flags.
04:A7AD   8   8   LDA $2B
04:A7AF   8   8   AND #$04
04:A7B1   8   8   BEQ $04:A7C5      ; Without floor contact skip landing setup.
04:A7B3   8   8   STZ $1C           ; Clear low vertical velocity.
04:A7B5   8   8   STZ $1D           ; Clear high vertical velocity.
04:A7B7   8   8   LDA #$06
04:A7B9   8   8   STA $3C           ; Select the landing hold.
04:A7BB   8   8   LDA #$00
04:A7BD   8   8   JSL $08C690       ; Request selector zero.
04:A7C1   8   8   LDA #$1E
04:A7C3   8   8   STA $39           ; Start the 30-count landing hold.
04:A7C5   8   8   LDA $2B
04:A7C7   8   8   AND #$03
04:A7C9   8   8   BEQ $04:A7CF      ; Only wall contact clears horizontal velocity.
04:A7CB   8   8   STZ $1A           ; Clear low horizontal velocity.
04:A7CD   8   8   STZ $1B           ; Clear high horizontal velocity.
04:A7CF   8   8   JSL $08C673       ; Advance animation.
04:A7D3   8   8   JSL $00D859       ; Run the common update.
04:A7D7   8   8   RTS
```

### 04:A7D8

Count down the landing hold and independently request the two debris slots.

```asm
; Source    M   X   Instruction       Interpretation
04:A7D8   8   8   DEC $39           ; Decrement +$39. On expiry the byte is zero.
04:A7DA   8   8   BNE $04:A856      ; During the hold skip both requests and take the common update.
04:A7DC   8   8   LDA #$08
04:A7DE   8   8   STA $3C           ; Select phase eight.
04:A7E0   8   8   LDA #$18
04:A7E2   8   8   JSL $08C690       ; Request selector $18.
04:A7E6   8   8   REP #$10          ; Widen X/Y before requesting the first slot.
04:A7E8   8  16   JSL $00DA97       ; Find the first free small slot.
04:A7EC   8  16   BNE $04:A81F      ; A failed first request still reaches the second call.
04:A7EE   8  16   INC $0000,X       ; Claim the first slot.
04:A7F1   8  16   LDA #$2B
04:A7F3   8  16   STA $000A,X       ; Set type $2B.
04:A7F6   8  16   LDA #$52
04:A7F8   8  16   STA $000B,X       ; Set variant $52.
04:A7FB   8  16   REP #$20
04:A7FD  16  16   LDA $05
04:A7FF  16  16   STA $0005,X       ; Copy integer X.
04:A802  16  16   LDA $08
04:A804  16  16   STA $0008,X       ; Copy integer Y.
04:A807  16  16   STZ $001A,X       ; Start with zero horizontal velocity.
04:A80A  16  16   STZ $001C,X       ; Start with zero vertical velocity.
04:A80D  16  16   SEP #$20
04:A80F   8  16   STZ $001F,X       ; Clear acceleration high byte.
04:A812   8  16   LDA #$40
04:A814   8  16   STA $001E,X       ; Set acceleration low byte to $40.
04:A817   8  16   LDA $11
04:A819   8  16   STA $0011,X       ; Copy body flags.
04:A81C   8  16   STZ $000C,X       ; Clear child +$0C.
04:A81F   8  16   JSL $00DA97       ; Try for a second free slot independently.
04:A823   8  16   BNE $04:A856      ; Skip the second initialization on failure.
04:A825   8  16   INC $0000,X       ; Claim this slot.
04:A828   8  16   LDA #$2B
04:A82A   8  16   STA $000A,X       ; Set type $2B.
04:A82D   8  16   LDA #$53
04:A82F   8  16   STA $000B,X       ; Set variant $53.
04:A832   8  16   REP #$20
04:A834  16  16   LDA $05
04:A836  16  16   STA $0005,X       ; Copy integer X.
04:A839  16  16   LDA $08
04:A83B  16  16   STA $0008,X       ; Copy integer Y.
04:A83E  16  16   STZ $001A,X       ; Clear horizontal velocity.
04:A841  16  16   STZ $001C,X       ; Clear vertical velocity.
04:A844  16  16   SEP #$20
04:A846   8  16   STZ $001F,X       ; Clear acceleration high byte.
04:A849   8  16   LDA #$40
04:A84B   8  16   STA $001E,X       ; Set acceleration low byte to $40.
04:A84E   8  16   LDA $11
04:A850   8  16   STA $0011,X       ; Copy body flags.
04:A853   8  16   STZ $000C,X       ; Clear child +$0C.
04:A856   8  16   SEP #$10          ; Return to byte indexes, including on the hold path where they were already bytes.
04:A858   8   8   JSL $00D859       ; Run the common update.
04:A85C   8   8   RTS
```

### 04:A85D

Start the separating motion when the animation end bit is set.

```asm
; Source    M   X   Instruction       Interpretation
04:A85D   8   8   LDA $0F
04:A85F   8   8   BPL $04:A8A9      ; While the sign bit is clear jump to the animation update.
04:A861   8   8   LDA #$0A
04:A863   8   8   STA $3C           ; Commit the next phase before requesting a fragment slot.
04:A865   8   8   LDA #$1A
04:A867   8   8   JSL $08C690       ; Request selector $1A.
04:A86B   8   8   REP #$20
04:A86D  16   8   STZ $1C           ; Clear vertical velocity.
04:A86F  16   8   LDA #$0010
04:A872  16   8   BIT $10           ; A 16-bit BIT on +$10 takes V from bit 6 of +$11.
04:A874  16   8   BVC $04:A879      ; Keep +$0010 for a clear facing bit, otherwise choose -$0010.
04:A876  16   8   LDA #$FFF0
04:A879  16   8   STA $1A           ; Store horizontal speed in units of 1/256 pixel per update.
04:A87B  16   8   SEP #$20
04:A87D   8   8   JSL $00DA97       ; Allocate a small slot. The helper leaves indexes 16-bit on both returns.
```

### 04:A881

Initialize the detached half and reload drift time only on success.

```asm
; Source    M   X   Instruction       Interpretation
04:A881   8  16   BNE $04:A8A7      ; Failure bypasses the $3C timer load even though the phase has already advanced.
04:A883   8  16   INC $0000,X       ; Claim the slot.
04:A886   8  16   LDA #$1F
04:A888   8  16   STA $000A,X       ; Set actor type $1F.
04:A88B   8  16   LDA #$0E
04:A88D   8  16   STA $000B,X       ; Set variant $0E.
04:A890   8  16   REP #$20
04:A892  16  16   LDA $05
04:A894  16  16   STA $0005,X       ; Copy integer X.
04:A897  16  16   LDA $08
04:A899  16  16   STA $0008,X       ; Copy integer Y.
04:A89C  16  16   SEP #$20
04:A89E   8  16   LDA $11
04:A8A0   8  16   STA $0011,X       ; Copy body flags.
04:A8A3   8  16   LDA #$3C
04:A8A5   8  16   STA $39           ; Store 60 into the body timer only when the fragment was allocated.
04:A8A7   8  16   SEP #$10          ; Restore byte indexes before advancing animation.
```

### 04:A8A9

Advance animation regardless of fragment allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:A8A9   8   8   JSL $08C673       ; Run the script advance.
04:A8AD   8   8   JSL $00D859       ; Run the common update.
04:A8B1   8   8   RTS
```

### 04:A8B2

Drift until the byte timer decrements to zero.

```asm
; Source    M   X   Instruction       Interpretation
04:A8B2   8   8   DEC $39           ; If the previous zero survives a failed allocation, decrement wraps to $FF and expiry takes 256 calls.
04:A8B4   8   8   BNE $04:A8C6      ; Nonzero continues movement without changing state.
04:A8B6   8   8   LDA #$1B
04:A8B8   8   8   JSL $08C690       ; Request selector $1B at zero.
04:A8BC   8   8   LDA #$00
04:A8BE   8   8   STA $7FCD94       ; Clear the shared byte used by the detached half.
04:A8C2   8   8   LDA #$0C
04:A8C4   8   8   STA $3C           ; Select the final local phase.
04:A8C6   8   8   JSL $00D9AF       ; Integrate without gravity, including on expiry.
04:A8CA   8   8   JSL $08C673       ; Advance the animation script.
04:A8CE   8   8   JSL $00D859       ; Run the common update.
04:A8D2   8   8   RTS
```

### 04:A8D3

Poll the same completion field before the shared call.

```asm
; Source    M   X   Instruction       Interpretation
04:A8D3   8   8   LDA $33
04:A8D5   8   8   BPL $04:A8DA      ; While bit 7 is clear continue the effect.
04:A8D7   8   8   JMP $A739         ; A negative completion byte jumps directly to the normal versus rematch decision.
```

### 04:A8DA

Resume the shared task and retain the drift.

```asm
; Source    M   X   Instruction       Interpretation
04:A8DA   8   8   JSL $2ABFCB       ; The shared phase is already two after the opening pause. Resume at task registration.
04:A8DE   8   8   LDA $33
04:A8E0   8   8   STA $7FCD94       ; Mirror shared status +$33 to $7F:CD94.
04:A8E4   8   8   JSL $00D9AF       ; Continue horizontal motion.
04:A8E8   8   8   JSL $08C673       ; Advance the animation.
04:A8EC   8   8   RTS
```

### 04:A8ED

Sample flash before decrementing and restore the saved bits at zero.

```asm
; Source    M   X   Instruction       Interpretation
04:A8ED   8   8   LDA $37
04:A8EF   8   8   BEQ $04:A908      ; Return if inactive.
04:A8F1   8   8   LDA $38
04:A8F3   8   8   TSB $11           ; Merge saved bits into +$11.
04:A8F5   8   8   LDA $09CC
04:A8F8   8   8   LSR A
04:A8F9   8   8   LSR A
04:A8FA   8   8   BCC $04:A900      ; Test bit 1 of the shared counter.
04:A8FC   8   8   LDA #$0E
04:A8FE   8   8   TRB $11           ; Clear bits 1 through 3 when that counter bit was set.
04:A900   8   8   DEC $37           ; A just-loaded $3C becomes $3B.
04:A902   8   8   BNE $04:A908      ; Return while any flash remains.
04:A904   8   8   LDA $38
04:A906   8   8   TSB $11           ; Restore saved bits at expiration.
04:A908   8   8   RTS
```

### 08:D79A

Clear the previous hit flag and tail-call damage on the first weapon overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; The boss calls with 8-bit A and indexes. Clear V and widen X/Y for slot addresses.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Write the low seven bits of receiver HP even if the scan is about to be rejected.
08:D7A2   8  16   BEQ $08:D7D0      ; Reject zero HP.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Reject when the receiver scan inhibit byte is nonzero.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Require a nonzero receiver +$0E.
08:D7AC   8  16   LDX #$10D8        ; Start with the first of nine slots at $10D8.
08:D7AF   8  16   SEP #$20          ; Loop back here with A still wide after the stride comparison. Narrow before slot reads.
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip empty slots.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip a weapon whose own +$30 is nonzero.
08:D7BB   8  16   JSL $08D865       ; Test the candidate against the current receiver, with a 16-bit slot index.
08:D7BF   8  16   BCC $08:D7C4      ; Carry clear resumes the scan.
08:D7C1   8  16   JMP $DA9B         ; A carry-set overlap jumps directly to the resolver. Its RTL returns to the boss even for zero damage.
```

### 08:D7C4

Advance X by one 64-byte weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21          ; Widen A and clear carry before adding the stride.
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318        ; $1318 is exclusive. The final candidate starts at $12D8.
08:D7CE  16  16   BCC $08:D7AF      ; Repeat only below the upper bound.
```

### 08:D7D0

Return a zero result on rejection or exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0  16  16   SEP #$30          ; Early branches arrive with A8, exhaustion with A16. Force both widths to eight.
08:D7D2   8   8   LDA #$00          ; The caller consumes the resulting Z flag.
08:D7D4   8   8   RTL
```

### 08:DA9B

Resolve the weapon column through the receiver row and dispatch signed control values.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20          ; Widen the accumulator. X and Y are still 16-bit from the scan.
08:DA9D  16  16   STX $1F30         ; Retain the selected weapon slot address.
08:DAA0  16  16   LDA $000A,X       ; Read a word and keep only the weapon column byte.
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000         ; Temporarily save the zero-extended column for the row addition.
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Only column $07 records the receiver direct page in the weapon.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X       ; Store the full receiver address, not its resistance selector.
08:DAB2  16  16   LDA $28           ; Zero-extend receiver +$28 and double it to address a word entry.
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Read a byte displacement relative to $F3A4, assuming DBR $06. Entries +$12 and +$0A give $01BC and $008C.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the unscaled column to that displacement. The indexed byte read uses the same base again.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20          ; Narrow only A. Y still holds the complete relative index.
08:DAC3   8  16   STZ $0005         ; Clear secondary result.
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Publish the weapon column before changing scratch storage.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Default to primary result one.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA               ; Clear the hidden accumulator high byte for the later 16-bit TAX.
08:DAD4   8  16   LDA $F3A4,Y       ; Use DBR $06. Selector 9 yields $06:F560 and selector 5 yields $06:F430 before adding the column.
08:DAD7   8  16   BPL $08:DAE7      ; Bit 7 clear takes the numeric path, including zero.
08:DAD9   8  16   STX $0000         ; Reuse the column scratch word for X across the indirect call.
08:DADC   8  16   AND #$7F          ; The low seven bits are already a byte offset into the handler table.
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Read the handler address from program bank $08. Both reviewed rows use $80 at column $07.
08:DAE2   8  16   LDX $0000         ; Restore the weapon index after the handler.
08:DAE5   8  16   BRA $08:DB38      ; Skip numeric HP subtraction and the common HP flag write.
```

### 08:DAE7

Handle nonnegative cells, distinguishing the hit result from the projectile response.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC      ; A nonzero value keeps the default hit result.
08:DAE9   8  16   STZ $0004         ; A zero cell suppresses the primary result but still runs subtraction and the projectile writes below.
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7      ; Column $19 requests the extra service.
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD      ; Column $1A shares this path. Other columns skip the call.
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E       ; Request service $34 before applying damage.
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F          ; Remove the receiver flag before subtracting.
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the numeric table cell from the seven-bit HP.
08:DB05   8  16   BMI $08:DB28      ; Negative remainder enters the lethal path.
08:DB07   8  16   BEQ $08:DB28      ; Exact exhaustion also enters the lethal path.
08:DB09   8  16   STA $27           ; Save the positive remainder.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E       ; Request service $20 on the surviving path, including a zero cell.
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Set weapon state $08 even if the table cell was zero.
08:DB16   8  16   STZ $0002,X       ; Clear weapon +$02.
08:DB19   8  16   STZ $0003,X       ; Clear weapon +$03.
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34      ; Weapon $0F skips the slot inhibit increment.
08:DB23   8  16   INC $0030,X       ; Inhibit a subsequent scan of this weapon.
08:DB26   8  16   BRA $08:DB34      ; Join the numeric hit flag update.
```

### 08:DB28

Mark lethal damage, then choose the direction from signed weapon velocity.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clamp remaining HP to zero.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Set primary result to $FF.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set weapon state $06. The surviving path writes to +$02 and +$03 are bypassed.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Both numeric outcomes set bit 7. A lethal hit leaves raw HP $80.
08:DB38   8  16   LDA #$00
08:DB3A   8  16   STA $1F2D         ; Start with direction mask zero.
08:DB3D   8  16   LDY $001A,X       ; Read the full signed horizontal velocity.
08:DB40   8  16   BEQ $08:DB4B      ; Zero velocity falls back to position.
08:DB42   8  16   BPL $08:DB54      ; Positive velocity keeps the cleared mask.
```

### 08:DB44

Select the other direction.

```asm
; Source    M   X   Instruction       Interpretation
08:DB44   8  16   LDA #$40
08:DB46   8  16   STA $1F2D         ; Store bit 6 on negative velocity or a stationary weapon at or to the right of the receiver.
08:DB49   8  16   BRA $08:DB54      ; Join the result path.
```

### 08:DB4B

Resolve zero horizontal velocity by comparing X coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:DB4B   8  16   LDY $0005,X       ; Read weapon integer X.
08:DB4E   8  16   CPY $05           ; Compare against receiver integer X as unsigned words.
08:DB50   8  16   BCC $08:DB54      ; A smaller weapon X keeps mask zero.
08:DB52   8  16   BRA $08:DB44      ; Equality also selects $40.
```

### 08:DB54

Preserve the result while computing and storing two weapon words.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA               ; Save the primary status byte before the helper overwrites scratch.
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA               ; Save the secondary status separately.
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; Call the contact helper with X preserved on the stack.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X       ; Copy the first output word to the weapon.
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X       ; Copy the second output word to the weapon.
08:DB70  16  16   SEP #$30          ; Restore byte widths for the calling boss.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77      ; A zero secondary status skips the explicit overflow set.
08:DB75   8   8   SEP #$40          ; Force V when the secondary status is nonzero.
08:DB77   8   8   PLA               ; Restore the primary result last so the caller can branch on Z.
08:DB78   8   8   RTL
```

### 08:DB7D

Handle response $80 without subtracting HP.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000         ; Reload the weapon slot because X was the dispatch offset.
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Set weapon state $04.
08:DB85   8  16   STZ $0002,X       ; Reset its first substate.
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96      ; Column $04 bypasses the inhibit increment.
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96      ; Column $0F also bypasses it.
08:DB93   8  16   INC $0030,X       ; Increment +$30 for other weapon columns.
08:DB96   8  16   STZ $0004         ; Clear the result seen by the boss.
08:DB99   8  16   INC $0005         ; Set the secondary indication used by the return path.
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E       ; Request service $2A before returning to the resolver.
08:DBA2   8  16   RTS
```

### 08:E2DF

Compare the current stage to the rematch stage.

```asm
; Source    M   X   Instruction       Interpretation
08:E2DF   8   8   LDA $1FAD         ; Read the stage byte.
08:E2E2   8   8   CMP #$0C          ; Return Z set only for stage $0C.
08:E2E4   8   8   RTL
```

### 08:E2F1

Prepare the rematch return.

```asm
; Source    M   X   Instruction       Interpretation
08:E2F1   8   8   LDA $8846
08:E2F4   8   8   JSL $008457       ; Pass the byte at DBR:$8846 to the service.
08:E2F8   8   8   LDA #$01
08:E2FA   8   8   STA $1FB4         ; Write one to $1FB4.
08:E2FD   8   8   LDA #$80
08:E2FF   8   8   STA $1F36         ; Replace $1F36 with $80 on this route.
08:E302   8   8   RTL
```

### 2A:BFCB

Enter shared boss defeat with byte-sized states from the caller.

```asm
; Source    M   X   Instruction       Interpretation
2A:BFCB   8   8   LDA #$7F
2A:BFCD   8   8   STA $1F4F         ; Write $7F on every invocation.
2A:BFD0   8   8   LDX $02           ; The defeated boss lends its action byte to this dispatcher.
2A:BFD2   8   8   JMP ($BFD5,X)     ; Use offsets zero, two or four in the bank $2A word table.
```

### 2A:BFDB

Dispatch the opening phase and then join the common tail.

```asm
; Source    M   X   Instruction       Interpretation
2A:BFDB   8   8   LDX $03           ; Substate zero initializes, two counts.
2A:BFDD   8   8   JSR ($BFE3,X)     ; Use the two program-bank destinations at $BFE3.
2A:BFE0   8   8   JMP $C158         ; After either subroutine continue through the common tail.
```

### 2A:BFE7

Initialize the first 60-count wait.

```asm
; Source    M   X   Instruction       Interpretation
2A:BFE7   8   8   JSL $2AC082       ; Enter shared defeat setup.
2A:BFEB   8   8   LDA #$F6
2A:BFED   8   8   LDY #$03
2A:BFEF   8   8   JSL $0084FB       ; Request the service with A=$F6 and Y=3.
2A:BFF3   8   8   LDA #$3C
2A:BFF5   8   8   STA $34           ; Load the counter with 60. No decrement on this call.
2A:BFF7   8   8   LDA #$02
2A:BFF9   8   8   STA $03           ; Set opening substate two.
2A:BFFB   8   8   RTS
```

### 2A:BFFC

Count down the initial pause.

```asm
; Source    M   X   Instruction       Interpretation
2A:BFFC   8   8   DEC $34           ; Decrement once on each call.
2A:BFFE   8   8   BNE $2A:C00A      ; Return to the common tail while the counter is nonzero.
2A:C000   8   8   JSL $2AC0AE       ; Run the release helper on expiration.
2A:C004   8   8   LDA #$02
2A:C006   8   8   STA $02           ; Advance the outer state to two.
2A:C008   8   8   STZ $03           ; Reset the nested state so the task starts on the next shared call.
2A:C00A   8   8   RTS
```

### 2A:C00B

Dispatch task start, status polling and finish.

```asm
; Source    M   X   Instruction       Interpretation
2A:C00B   8   8   LDX $03           ; Index by even substate in +$03.
2A:C00D   8   8   JMP ($C010,X)     ; Use the three adjacent program-bank words.
```

### 2A:C016

Start the external task and prime the auxiliary counter.

```asm
; Source    M   X   Instruction       Interpretation
2A:C016   8   8   LDA #$93
2A:C018   8   8   XBA               ; Preserve $93 in the accumulator high byte.
2A:C019   8   8   LDA #$A8          ; Complete the constructed address $93A8.
2A:C01B   8   8   LDX #$20
2A:C01D   8   8   JSL $0081AC       ; Request task slot $20 with the constructed address.
2A:C021   8   8   LDA #$02
2A:C023   8   8   STA $03           ; Enter status polling.
2A:C025   8   8   LDA #$01
2A:C027   8   8   STA $35           ; The first eligible countdown expires immediately on decrement.
2A:C029   8   8   JMP $C158         ; Join the shared tail.
```

### 2A:C02C

Wait for status exactly five before signaling the intermediate phase.

```asm
; Source    M   X   Instruction       Interpretation
2A:C02C   8   8   LDA $0058
2A:C02F   8   8   CMP #$05
2A:C031   8   8   BNE $2A:C04B      ; Other values take the auxiliary effects path.
2A:C033   8   8   LDA $1EAA
2A:C036   8   8   BEQ $2A:C03D      ; When $1EAA is zero leave the flag at $00C1 untouched.
2A:C038   8   8   LDA #$02
2A:C03A   8   8   TRB $00C1         ; Clear bit 1 conditionally.
2A:C03D   8   8   LDA #$01
2A:C03F   8   8   STA $33           ; Publish positive status one. This does not satisfy the local sign-bit completion test.
2A:C041   8   8   LDA #$04
2A:C043   8   8   STA $03           ; Start waiting for a negative external status.
2A:C045   8   8   LDA #$29
2A:C047   8   8   JML $00851E       ; Tail-call service $29.
```

### 2A:C04B

Conditionally request a secondary effect while status differs from five.

```asm
; Source    M   X   Instruction       Interpretation
2A:C04B   8   8   CMP #$03
2A:C04D   8   8   BCS $2A:C052      ; Statuses three and above skip the small-slot request.
2A:C04F   8   8   JSR $C0DC         ; Below three, check the shared clock and free-slot availability.
2A:C052   8   8   JMP $C12A         ; Advance the auxiliary countdown.
```

### 2A:C055

Wait for the external status sign bit.

```asm
; Source    M   X   Instruction       Interpretation
2A:C055   8   8   LDA $0058
2A:C058   8   8   BPL $2A:C064      ; Return immediately while bit 7 is clear.
2A:C05A   8   8   LDA #$3C
2A:C05C   8   8   STA $34           ; Start a separate 60-count wait.
2A:C05E   8   8   LDA #$04
2A:C060   8   8   STA $02           ; Move to final outer state four.
2A:C062   8   8   STZ $03           ; Clear the nested phase.
2A:C064   8   8   RTL
```

### 2A:C065

Signal final completion even when the player health test fails.

```asm
; Source    M   X   Instruction       Interpretation
2A:C065   8   8   DEC $34           ; Decrement the second 60-count wait.
2A:C067   8   8   BNE $2A:C081      ; Do nothing else until it expires.
2A:C069   8   8   LDA $09FF
2A:C06C   8   8   AND #$7F          ; Test only the low seven player health bits.
2A:C06E   8   8   BEQ $2A:C07D      ; Zero player HP skips the two word copies, but still reaches the completion store.
2A:C070   8   8   REP #$20
2A:C072  16   8   LDA $1E5D
2A:C075  16   8   STA $1E70         ; Copy $1E5D to $1E70 as a word.
2A:C078  16   8   STA $1E6E         ; Also copy it to $1E6E.
2A:C07B  16   8   SEP #$20
2A:C07D   8   8   LDA #$FF
2A:C07F   8   8   STA $33           ; Write $FF to the receiver completion field. A pre-call check sees it on the next update.
2A:C081   8   8   RTL
```

### 2A:C0DC

Gate the shared effect request by the low two clock bits.

```asm
; Source    M   X   Instruction       Interpretation
2A:C0DC   8   8   LDA $09CC
2A:C0DF   8   8   AND #$03          ; The call occurs only at external statuses below three.
2A:C0E1   8   8   BNE $2A:C129      ; If the clock is not divisible by four, skip allocation and both draws.
2A:C0E3   8   8   JSL $00DA97       ; The small-slot helper returns with 16-bit indexes and A8.
```

### 2A:C0E7

Spawn an auxiliary actor and consume two draws only if a slot exists.

```asm
; Source    M   X   Instruction       Interpretation
2A:C0E7   8  16   BNE $2A:C127      ; On failure restore byte mode without consuming the draws.
2A:C0E9   8  16   INC $0000,X       ; Claim the slot by incrementing its first byte.
2A:C0EC   8  16   LDA #$09
2A:C0EE   8  16   STA $000A,X       ; Write actor type $09.
2A:C0F1   8  16   LDA #$80
2A:C0F3   8  16   STA $000B,X       ; Write variant $80.
2A:C0F6   8  16   LDA $11
2A:C0F8   8  16   AND #$40
2A:C0FA   8  16   STA $000C,X       ; Copy only facing bit 6.
2A:C0FD   8  16   REP #$20
2A:C0FF  16  16   JSL $08CB42       ; Draw once for X. The helper preserves the caller widths.
2A:C103  16  16   AND #$001F
2A:C106  16  16   LSR A
2A:C107  16  16   BCC $2A:C10D      ; Bit zero chooses the sign. Bits 1 through 4 yield magnitude zero through fifteen.
2A:C109  16  16   EOR #$FFFF
2A:C10C  16  16   INC A
2A:C10D  16  16   CLC
2A:C10E  16  16   ADC $05
2A:C110  16  16   STA $0005,X       ; Store receiver integer X plus the signed offset.
2A:C113  16  16   JSL $08CB42       ; Use a separate draw for Y.
2A:C117  16  16   AND #$000F
2A:C11A  16  16   LSR A
2A:C11B  16  16   BCC $2A:C121      ; Bit zero chooses sign. Bits 1 through 3 give magnitude zero through seven.
2A:C11D  16  16   EOR #$FFFF
2A:C120  16  16   INC A
2A:C121  16  16   CLC
2A:C122  16  16   ADC $08
2A:C124  16  16   STA $0008,X       ; Store receiver integer Y plus that offset.
2A:C127  16  16   SEP #$30          ; Normalize widths after either allocation outcome.
2A:C129   8   8   RTS
```

### 2A:C12A

Advance an auxiliary interval and feed the status-indexed effect data.

```asm
; Source    M   X   Instruction       Interpretation
2A:C12A   8   8   DEC $35
2A:C12C   8   8   BNE $2A:C158      ; Continue at the common tail until the byte reaches zero.
2A:C12E   8   8   JSL $15F9D3       ; Call the preparation helper before resampling status.
2A:C132   8   8   LDX $0058         ; Index by the external status, with no local bounds check.
2A:C135   8   8   LDA $B581,X       ; Assuming DBR $06 and statuses 0 through 4, read 10, 9, 8, 7 or 7.
2A:C138   8   8   STA $35           ; Reload the interval in calls.
2A:C13A   8   8   TXA
2A:C13B   8   8   ASL A
2A:C13C   8   8   ASL A
2A:C13D   8   8   TAX               ; Use four bytes per status for the paired word table.
2A:C13E   8   8   REP #$20
2A:C140  16   8   LDA $B56D,X       ; Read the first word from DBR:$B56D plus four times the status.
2A:C143  16   8   STA $0000         ; Copy the first word.
2A:C146  16   8   STA $0002         ; Duplicate it in the next scratch word.
2A:C149  16   8   LDA $B56F,X       ; Fetch the second word of the pair.
2A:C14C  16   8   STA $0004         ; Copy it into the third scratch word.
2A:C14F  16   8   STA $0006         ; Duplicate it in the fourth scratch word.
2A:C152  16   8   SEP #$20
2A:C154   8   8   JSL $15F9E3       ; Consume the prepared values.
2A:C158   8   8   LDA $1F72
2A:C15B   8   8   BNE $2A:C16A      ; When $1F72 is nonzero, return directly.
2A:C15D   8   8   LDA $1EAA
2A:C160   8   8   BEQ $2A:C166      ; When $1EAA is zero take the alternate service.
2A:C162   8   8   JML $00E26D       ; Otherwise tail-call the primary service.
```

### 2A:C166

Alternate common return service.

```asm
; Source    M   X   Instruction       Interpretation
2A:C166   8   8   JML $00D859       ; Tail-call the same helper used by the boss update.
```

### 2A:C16A

Direct shared return.

```asm
; Source    M   X   Instruction       Interpretation
2A:C16A   8   8   RTL               ; Skip both common services.
```

## Sources

- `docs/parity/x2-buster-damage-source.json`
- `docs/bosses/review/wire-sponge/Contact.md`
- `MegaEDXCore/Research/mmx2-wire-sponge.json`
- `docs/bosses/review/X2-WireSponge.md`
- `docs/bosses/review/wire-sponge/Timing.md`
- `docs/bosses/review/flame-stag/Contact.md`
- `XSharp.Bosses.X2/Controllers/WireSpongeControl.cs`
- `XSharp.Bosses.X2/Controllers/WireSpongeContact.cs`
- `XSharp.Bosses.X2/Controllers/WireSpongeSplit.cs`

## Open questions

- The lookup and effect data use DBR $06 as in the local source receipts. The DBR establishment, general collision algorithm, contact point computation and unobserved control values are outside this review. The three reviewed rows use only $80 among negative cells.
- The external task is followed through registration and its initial status clear. Its scheduling, intermediate status timing, visual effects and the completion of other bosses are not measured here. Only callers that enter this shared dispatcher are covered.
- WireSpongeSplit.Advance has a separate Release return. The native transition at $04:A79A branches into the fall step immediately. Check the host call cadence before inferring a one-update discrepancy. A failed detached-slot request also skips the 60-count timer load. A 256-call drift follows if the prior zero is preserved, which needs a slot-exhaustion trace.
- No emulator or game playback was used. The findings do not establish full fight parity.
