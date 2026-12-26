# X3 — Vile transporter solid and its link to the stage event

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The pad has two distinct records. Stage event $1A admits the transfer and requests an auxiliary $19 at its integer position. The auxiliary handles the lower and upper solids for player and vehicle. Rider contact on the first solid contributes bit 2 to $0A03, the same bit checked by the event during landing. Ordinary scheduling visits this pool before event family zero, so a new slot waits for a subsequent pass. The assigned pool has no direct stage placements.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Solid DP, stride $40 | +$00 | 1 | Activity. Allocation increments zero to one. Setup adds bit 6. On alternate scans only a negative byte invokes the controller. | `01:F0CE`, `08:CB8F`, `80:DC87`, `02:D935` |
| Solid DP, stride $40 | +$01 | 1 | Even phase offset. Zero initializes, two runs, four releases, and six through ten in even steps recover to two. The allocator checks the whole header word. | `02:D8E3`, `08:CB73`, `08:CB8B`, `08:CBBD`, `02:D935` |
| Solid DP, stride $40 | +$05 | 2 | Integer X copied once from the event. No parent pointer is required for ordinary contact. | `01:F0DA`, `80:DCAB`, `02:D639` |
| Solid DP, stride $40 | +$08 | 2 | Integer Y copied from the event. No fractional byte is transferred. | `01:F0DF`, `80:DCAF`, `02:D648` |
| Solid DP, stride $40 | +$0A | 1 | ID $19 indexes the object table, independent of the event family-zero ID. | `01:F0D3`, `80:DCB9` |
| Solid DP, stride $40 | +$0E | 1 | Presentation state cleared outside the window and set to $81 before the queue-capacity check. | `80:DCB7`, `02:D658`, `02:D65F` |
| Solid DP, stride $40 | +$11 | 1 | Setup property read from $7F:83D6. | `08:CBA3`, `08:CBA7` |
| Solid DP, stride $40 | +$12 | 1 | Queue table offset four selects the 32-entry list at $07C0. | `08:CB87`, `02:D663`, `02:D6C5` |
| Solid DP, stride $40 | +$16 | 1 | Animation family $B7 with initial selector zero. | `08:CB93`, `08:CBB6` |
| Solid DP, stride $40 | +$18 | 1 | Second setup property read from $7F:82D6. | `08:CB9D`, `08:CBA1` |
| Solid DP, stride $40 | +$20 | 2 | Data-bank descriptor word. The first record is $D403, the temporary upper one is $D40D and the original word is restored before return. | `08:CBB0`, `08:CBE2`, `08:CBF7` |
| Solid DP, stride $40 | +$22 | 2 | Ordinary pass snapshot of integer X. | `80:DCAD` |
| Solid DP, stride $40 | +$24 | 2 | Ordinary pass snapshot of integer Y. | `80:DCB1` |
| Solid DP, stride $40 | +$28 | 1 | Allocator seed $03 before the caller activates the slot. Use beyond allocation is unresolved here. | `02:D8FC` |
| Solid DP, stride $40 | +$2C | 2 | Contact word. Byte writes reset its low byte to $80 for each region. The resolver sets bit 0 for a rider and reads bit 7 to suppress crush handling. Release clears the full word. | `08:CBC7`, `08:CBD1`, `08:CBE8`, `04:C021`, `04:C048`, `02:D93B` |
| Event DP, stride $30 | +$01 | 1 | Zero selects initialization, then the phase advances before the solid allocation. A failure leaves the phase advanced. | `01:ECEC`, `01:EBBC` |
| Event DP, stride $30 | +$02 | 1 | Transfer substate. The trigger sets two and a ground-bit sample advances it to four. | `01:ECF3`, `01:EC37`, `01:EC60` |
| Event DP, stride $30 | +$0A | 1 | Family-zero ID. Only $1A takes the creator path among the three aliases. | `80:DB00`, `01:EBC7`, `01:EBC9` |
| Event DP, stride $30 | +$20 | 2 | Narrow trigger descriptor used to center the player. It is independent of the two solid descriptors. | `01:EBC3`, `01:EC1F` |
| Contact target at $09D8 or $0CC8 | +$2C | 2 | Target-side flags. The resolver ORs in 1 or 2 for side contact, 4 for a rider or 8 underneath. Separate from both the solid contact word and the current player ground byte. | `04:C00E`, `04:C011`, `04:C077`, `04:C07A` |
| Shared RAM | $0A03 | 1 | Player +$2B. A rider on the first region contributes bit 2. The event landing test reads this shared value, so other ground sources can qualify too. | `08:CBD9`, `01:EC4C`, `01:EC4F` |
| Shared RAM | $0CE8 | 2 | Vehicle descriptor at $0CC8 + $20. Add five around the intersection and resolution calls, then subtract five. | `04:BF8A`, `04:BF91`, `04:BFA9` |
| Shared RAM | $1F26 | 1 | Mode of the eight-slot object pass. Read both before the pass and between slots. | `80:D9B1`, `80:DC68`, `80:DC96` |
| Shared RAM | $1F28 | 1 | Independent event pass mode. | `80:D9BE`, `80:DAAF` |
| Shared RAM | $1F5D | 1 | Admission clears bit 1. Successful landing for event $1A sets the bit again. | `01:EBEC`, `01:EC5B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F90A` | `B6 F9` | `80` | `80:F9B6` | `80:DCBD` | Object pool $F8D8, ID $19, word offset $32. |
| `80:F9B7` | `73 CB 08` | encoded | `08:CB73` | `80:F9B6` | Full long-call operand, including bank $08. |
| `08:CB79` | `85 CB` | `08` | `08:CB85` | `08:CB75` | Phase $00 sets up the solid. |
| `08:CB7B` | `C1 CB` | `08` | `08:CBC1` | `08:CB75` | Phase $02 handles the two contact regions. |
| `08:CB7D` | `FC CB` | `08` | `08:CBFC` | `08:CB75` | Phase $04 clears the slot. |
| `08:CB7F` | `BB CB` | `08` | `08:CBBB` | `08:CB75` | Phase $06 recovers directly into active handling. |
| `08:CB81` | `BB CB` | `08` | `08:CBBB` | `08:CB75` | Phase $08 shares the recovery path. |
| `08:CB83` | `BB CB` | `08` | `08:CBBB` | `08:CB75` | Phase $0A also recovers to active handling. |
| `80:F4CB` | `22 F5` | `80` | `80:F522` | `80:DB04` | Event-family ID $18 shares this bridge. |
| `80:F4CD` | `22 F5` | `80` | `80:F522` | `80:DB04` | Event-family ID $19 shares this bridge. |
| `80:F4CF` | `22 F5` | `80` | `80:F522` | `80:DB04` | Event-family ID $1A shares this bridge. |
| `80:F523` | `EC EC 01` | encoded | `01:ECEC` | `80:F522` | Long call to the event controller. |
| `01:ECF8` | `15 EC` | `01` | `01:EC15` | `01:ECF5` | Offset zero tests the trigger. |
| `01:ECFA` | `4C EC` | `01` | `01:EC4C` | `01:ECF5` | Offset two waits for the player ground bit. |
| `01:ECFC` | `72 EC` | `01` | `01:EC72` | `01:ECF5` | Offset four advances the oscillation counter. |
| `01:ECFE` | `00 ED` | `01` | `01:ED00` | `01:ECF5` | Offset six counts down before routing by the event parameter. |
| `04:BFC8` | `5C CC 04` | encoded | `04:CC5C` | `04:BFC7` | Player overlap calculation. |
| `04:BF97` | `5C CC 04` | encoded | `04:CC5C` | `04:BF96` | Vehicle overlap after shifting the target descriptor. |
| `04:BF9D` | `CF BF 04` | encoded | `04:BFCF` | `04:BF9C` | Nested resolver call saves a separate status. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Queue selector four uses this word in the $D66C table. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Alternate refresh. |
| `08:CBB7` | `67 B9 04` | encoded | `04:B967` | `08:CBB6` | Initialize selector zero. |
| `08:CBC2` | `36 D6 02` | encoded | `02:D636` | `08:CBC1` | Queue the solid. |
| `08:CBCA` | `AE BF 04` | encoded | `04:BFAE` | `08:CBC9` | Lower player contact. |
| `08:CBCE` | `72 BF 04` | encoded | `04:BF72` | `08:CBCD` | Lower vehicle contact. |
| `08:CBEB` | `AE BF 04` | encoded | `04:BFAE` | `08:CBEA` | Upper player contact. |
| `08:CBEF` | `72 BF 04` | encoded | `04:BF72` | `08:CBEE` | Upper vehicle contact. |
| `08:CBFD` | `33 D9 02` | encoded | `02:D933` | `08:CBFC` | Clear this object slot. |
| `01:EBE7` | `28 D9 02` | encoded | `02:D928` | `01:EBE6` | Reject the stage event. |
| `01:F0C7` | `DE D8 02` | encoded | `02:D8DE` | `01:F0C6` | Search the solid pool. |
| `01:EC20` | `5C CC 04` | encoded | `04:CC5C` | `01:EC1F` | Event trigger test. |
| `01:EC48` | `CA D1 04` | encoded | `04:D1CA` | `01:EC47` | Service after centering the player. |
| `01:EBF0` | `C5 F0` | `01` | `01:F0C5` | `01:EBEF` | Local solid writer. |
| `01:ECF1` | `BC EB` | `01` | `01:EBBC` | `01:ECF0` | Event initialization. |
| `01:EBD5` | `E6 F0` | `01` | `01:F0E6` | `01:EBD4` | Count weapon ownership flags. |
| `80:D9BC` | `59 DC` | `80` | `80:DC59` | `80:D9BB` | Ordinary solid scan. |
| `80:D9C9` | `A0 DA` | `80` | `80:DAA0` | `80:D9C8` | Ordinary event scan. |
| `08:CBAE` | `03 D4` | `06` | `06:D403` | `08:CBAD` | Default lower region, centered at (0, +27), half extents (17, 11). Word loaded as an immediate for +$20, resolved under DB=$06. |
| `08:CBE0` | `0D D4` | `06` | `06:D40D` | `08:CBDF` | Second region, centered at (0, -39), half extents (17, 15). Word loaded as an immediate for +$20, resolved under DB=$06. |
| `08:CBF5` | `03 D4` | `06` | `06:D403` | `08:CBF4` | Restore the lower descriptor after the upper pass. Word loaded as an immediate for +$20, resolved under DB=$06. |
| `01:EBC1` | `46 D8` | `06` | `06:D846` | `01:EBC0` | Separate event trigger centered at (0, 0), half extents (2, 20). Word loaded as an immediate for +$20, resolved under DB=$06. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D9B1

Run the solid pool before the event pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26         ; A nonzero $1F26 selects the alternate object scan.
80:D9B4   8   8   BEQ $80:D9BB
80:D9B6   8   8   JSR $DC7B
80:D9B9   8   8   BRA $80:D9BE      ; Both paths rejoin at the separate family-zero scheduling decision.
```

### 80:D9BB

Ordinary object pass, then select the family-zero event pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; With unchanged normal mode the loop handles all active object slots before the next call.
80:D9BE   8   8   LDX $1F28         ; The event mode uses a different global flag.
80:D9C1   8   8   BEQ $80:D9C8
80:D9C3   8   8   JSR $DAC2         ; Select the alternate event pass when nonzero.
80:D9C6   8   8   BRA $80:D9CB
```

### 80:D9C8

Run the ordinary family-zero scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D9C8   8   8   JSR $DAA0         ; The admitted event creates its object after the ordinary solid scan has already completed.
```

### 80:DC59

Normal scan of eight object slots, each $40 bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Begin at $1318.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30          ; Narrow both registers at each slot.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; An empty activity byte skips dispatch.
80:DC65   8   8   JSR $DCA9         ; The normal path snapshots both coordinates before dispatch.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; Recheck the mode after servicing this slot. A change switches to the other stride path.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040
80:DC73  16   8   CMP #$1518        ; $1518 is exclusive. The last base is $14D8.
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Alternate object scan distinguishes negative and positive activity.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Empty slots bypass every handler.
80:DC87   8   8   BPL $80:DC8E      ; Positive activity, including $01 on allocation and $41 after setup, bypasses the controller.
80:DC89   8   8   JSR $DCB3         ; Negative activity reaches the common suffix without a coordinate snapshot.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Alternate presentation for positive active slots.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Only a set high bit of +$0E allows the presentation service. No solid interaction runs here.
80:DC92   8   8   JSL $02D636
```

### 80:DC96

Reevaluate mode and move to the next slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Return to the normal stride decision if the mode cleared.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518        ; The same exclusive endpoint applies in both modes.
80:DCA4  16   8   BCC $80:DC80
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Snapshot the previous integer X and Y words for the normal pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Copy X to +$22.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Copy Y to +$24 and fall through with M16 X8.
```

### 80:DCB3

Dispatch a local object ID after clearing the presentation high bit.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB3  16   8   SEP #$20          ; Normal fallthrough has M16 X8. The alternate call arrives at this SEP with M8 X8.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear bit 7 only.
80:DCB9   8   8   LDA $0A           ; Read the local ID and double it for a word table.
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; ID $19 selects byte offset $32 in program bank $80.
```

### 80:F9B6

Long-call bridge to the transporter solid.

```asm
; Source    M   X   Instruction       Interpretation
80:F9B6   8   8   JSL $08CB73       ; Call bank $08 and then return to the active slot loop.
80:F9BA   8   8   RTS
```

### 08:CB73

Use the phase byte as an even offset, then return through the bridge.

```asm
; Source    M   X   Instruction       Interpretation
08:CB73   8   8   LDX $01           ; A narrow index reads only +$01.
08:CB75   8   8   JSR ($CB79,X)     ; The table contains six bank-local words. No bounds check is present.
08:CB78   8   8   RTL               ; Each local subroutine returns here with RTS.
```

### 08:CB85

Initialize the presentation group and advance to the active phase.

```asm
; Source    M   X   Instruction       Interpretation
08:CB85   8   8   LDA #$04
08:CB87   8   8   STA $12           ; Store offset four for the presentation queue.
08:CB89   8   8   LDA #$02
08:CB8B   8   8   STA $01           ; Publish phase $02 before returning.
08:CB8D   8   8   LDA #$40
08:CB8F   8   8   TSB $00           ; Preserve the activity bits and set bit 6.
08:CB91   8   8   LDA #$B7
08:CB93   8   8   STA $16           ; Set the animation family to $B7.
```

### 08:CB95

Index two WRAM property arrays by $00D6.

```asm
; Source    M   X   Instruction       Interpretation
08:CB95   8   8   REP #$30          ; Widen both registers to load the constant index.
08:CB97  16  16   LDA #$00D6
08:CB9A  16  16   TAX
08:CB9B  16  16   SEP #$20          ; Read individual bytes with a word index.
08:CB9D   8  16   LDA $7F8200,X     ; Source $7F:82D6 supplies +$18.
08:CBA1   8  16   STA $18
08:CBA3   8  16   LDA $7F8300,X     ; Source $7F:83D6 supplies +$11.
08:CBA7   8  16   STA $11
08:CBA9   8  16   SEP #$10          ; Narrow X before the contact descriptor load.
```

### 08:CBAB

Install the primary contact descriptor and initialize selector zero.

```asm
; Source    M   X   Instruction       Interpretation
08:CBAB   8   8   REP #$20
08:CBAD  16   8   LDA #$D403
08:CBB0  16   8   STA $20           ; Write a full descriptor word. The lower solid is the default.
08:CBB2  16   8   SEP #$20
08:CBB4   8   8   LDA #$00
08:CBB6   8   8   JSL $04B967       ; Initialize the sequence. The setup visit returns without a contact pass.
08:CBBA   8   8   RTS
```

### 08:CBBB

Recover any of the three upper phase offsets on the same visit.

```asm
; Source    M   X   Instruction       Interpretation
08:CBBB   8   8   LDA #$02
08:CBBD   8   8   STA $01           ; Restore phase $02.
08:CBBF   8   8   BRA $08:CBC1      ; A zero-displacement branch goes straight to the ordinary handler.
```

### 08:CBC1

Present the object, then try the lower solid against player and vehicle.

```asm
; Source    M   X   Instruction       Interpretation
08:CBC1   8   8   JSL $02D636       ; Presentation runs first. A cleared visibility byte does not skip either contact call here.
08:CBC5   8   8   LDA #$80
08:CBC7   8   8   STA $2C           ; Reset the low contact byte to $80, setting the suppression flag and clearing the prior rider bit.
08:CBC9   8   8   JSL $04BFAE       ; Test the player first.
08:CBCD   8   8   JSL $04BF72       ; Test the vehicle second without shifting or clearing the first result.
08:CBD1   8   8   LDA $2C
08:CBD3   8   8   AND #$01          ; Read bit 0 accumulated by either pass.
08:CBD5   8   8   BEQ $08:CBDD      ; With no rider, process the second region. Side or underside contact alone cannot take the early return.
08:CBD7   8   8   LDA #$04
08:CBD9   8   8   TSB $0A03         ; Set the player ground bit at $09D8 + $2B and skip the upper solid.
08:CBDC   8   8   RTS
```

### 08:CBDD

Try the upper solid only after the first pair failed to report a rider.

```asm
; Source    M   X   Instruction       Interpretation
08:CBDD   8   8   REP #$20
08:CBDF  16   8   LDA #$D40D
08:CBE2  16   8   STA $20           ; Temporarily replace the descriptor with $D40D.
08:CBE4  16   8   SEP #$20
08:CBE6   8   8   LDA #$80
08:CBE8   8   8   STA $2C           ; Reset the low contact byte again.
08:CBEA   8   8   JSL $04BFAE       ; The second pair sees any displacement already applied by the first pair.
08:CBEE   8   8   JSL $04BF72       ; The vehicle follows the player again.
```

### 08:CBF2

Restore the lower region unconditionally after the second pair.

```asm
; Source    M   X   Instruction       Interpretation
08:CBF2   8   8   REP #$20
08:CBF4  16   8   LDA #$D403
08:CBF7  16   8   STA $20           ; Restore $D403. The second result does not trigger the explicit $0A03 write.
08:CBF9  16   8   SEP #$20
08:CBFB   8   8   RTS
```

### 08:CBFC

Release only when phase $04 is selected.

```asm
; Source    M   X   Instruction       Interpretation
08:CBFC   8   8   JSL $02D933       ; The helper clears four words in the current slot.
08:CC00   8   8   RTS
```

### 02:D933

Clear activity, phase, secondary state, presentation and contact.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; In word mode the first store clears +$00 and +$01, freeing the header.
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E
02:D93B  16   8   STZ $2C           ; Also clear both contact bytes. The descriptor and positions are left in place.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 80:DAA0

The normal event scan uses another pool with a different stride.

```asm
; Source    M   X   Instruction       Interpretation
80:DAA0   8   8   REP #$20
80:DAA2  16   8   LDA #$1518        ; The first event base equals the exclusive end of the solid pool.
80:DAA5  16   8   TCD
80:DAA6  16   8   SEP #$30
80:DAA8   8   8   LDA $00
80:DAAA   8   8   BEQ $80:DAAF
80:DAAC   8   8   JSR $DAF0         ; Call the family-zero dispatcher for a nonempty event.
80:DAAF   8   8   LDA $1F28
80:DAB2   8   8   BNE $80:DADD
80:DAB4   8   8   REP #$21
80:DAB6  16   8   TDC
80:DAB7  16   8   ADC #$0030        ; Advance by $30 through sixteen records.
80:DABA  16   8   CMP #$1818        ; $1818 is the exclusive bound.
80:DABD  16   8   BCC $80:DAA5
80:DABF  16   8   SEP #$30
80:DAC1   8   8   RTS
```

### 80:DAF0

Normal event snapshot and dispatch through the family-zero table.

```asm
; Source    M   X   Instruction       Interpretation
80:DAF0   8   8   REP #$20
80:DAF2  16   8   LDA $05
80:DAF4  16   8   STA $22
80:DAF6  16   8   LDA $08
80:DAF8  16   8   STA $24
80:DAFA  16   8   SEP #$20          ; The alternate pass can enter this SEP directly in byte mode.
80:DAFC   8   8   LDA #$80
80:DAFE   8   8   TRB $0E
80:DB00   8   8   LDA $0A           ; Read event ID, independent of the auxiliary slot.
80:DB02   8   8   ASL A
80:DB03   8   8   TAX
80:DB04   8   8   JMP ($F49B,X)     ; An event ID of $1A selects offset $34.
```

### 80:F522

Route the family-zero aliases to the transporter event.

```asm
; Source    M   X   Instruction       Interpretation
80:F522   8   8   JSL $01ECEC       ; This long call receives the event direct page. Only ID $1A takes the pad allocation branch.
80:F526   8   8   RTS
```

### 01:ECEC

Dispatch by initialization status on the event slot.

```asm
; Source    M   X   Instruction       Interpretation
01:ECEC   8   8   LDX $01
01:ECEE   8   8   BNE $01:ECF3      ; Any nonzero event phase bypasses allocation.
01:ECF0   8   8   JMP $EBBC         ; Enter the shared initializer by a bank-local jump.
```

### 01:EBBC

Admit the event before creating its solid.

```asm
; Source    M   X   Instruction       Interpretation
01:EBBC   8   8   INC $01           ; Advance the event phase before checking progress and before the allocation attempt.
01:EBBE   8   8   REP #$20
01:EBC0  16   8   LDA #$D846
01:EBC3  16   8   STA $20           ; The event trigger uses $D846, distinct from either physical region.
01:EBC5  16   8   SEP #$20
01:EBC7   8   8   LDA $0A
01:EBC9   8   8   CMP #$1A
01:EBCB   8   8   BNE $01:EBF3      ; The two other aliases branch away without requesting a solid.
01:EBCD   8   8   LDA $1FAE
01:EBD0   8   8   CMP #$09
01:EBD2   8   8   BEQ $01:EBEA      ; Stage $09 bypasses both progress checks.
01:EBD4   8   8   JSR $F0E6         ; Count bit 6 in eight ownership bytes.
01:EBD7   8   8   CMP #$02
01:EBD9   8   8   BMI $01:EBE6      ; Reject counts 0 and 1.
01:EBDB   8   8   CMP #$08
01:EBDD   8   8   BEQ $01:EBE6      ; Reject all eight, leaving counts 2 through 7.
01:EBDF   8   8   LDA $1FD8
01:EBE2   8   8   BIT #$30
01:EBE4   8   8   BEQ $01:EBEA      ; Both masked bits of $1FD8 must be clear.
01:EBE6   8   8   JML $02D928       ; Reject by tail-releasing the event, without an allocation.
```

### 01:EBEA

Request a solid for an admitted event.

```asm
; Source    M   X   Instruction       Interpretation
01:EBEA   8   8   LDA #$02
01:EBEC   8   8   TRB $1F5D         ; Clear bit 1 of $1F5D before allocation.
01:EBEF   8   8   JSR $F0C5         ; The call returns with caller flags restored. There is no test of an allocation result before RTL.
01:EBF2   8   8   RTL
```

### 01:F0E6

Bound the admission count by eight probes.

```asm
; Source    M   X   Instruction       Interpretation
01:F0E6   8   8   LDA #$00
01:F0E8   8   8   LDX #$0E
01:F0EA   8   8   BIT $1FBC,X       ; Read bit 6 at offsets $0E,$0C,...,$00 relative to $1FBC.
01:F0ED   8   8   BVC $01:F0F0
01:F0EF   8   8   INC A             ; Only a set bit increments A.
01:F0F0   8   8   DEX
01:F0F1   8   8   DEX
01:F0F2   8   8   BPL $01:F0EA
01:F0F4   8   8   RTS
```

### 01:F0C5

Preserve the event status and call the correct object allocator.

```asm
; Source    M   X   Instruction       Interpretation
01:F0C5   8   8   PHP
01:F0C6   8   8   JSL $02D8DE       ; The allocator returns M8 X16 and Z indicates success.
```

### 01:F0CA

Commit the child ID and copy only the integer event coordinates on success.

```asm
; Source    M   X   Instruction       Interpretation
01:F0CA   8  16   BNE $01:F0E4      ; Failure bypasses every write and reaches PLP with X16.
01:F0CC   8  16   REP #$10
01:F0CE   8  16   INC $0000,X       ; Claim the zero header by incrementing its low byte.
01:F0D1   8  16   LDA #$19
01:F0D3   8  16   STA $000A,X       ; This is the verified writer of object ID $19.
01:F0D6   8  16   REP #$20
01:F0D8  16  16   LDA $05
01:F0DA  16  16   STA $0005,X       ; Copy the event X word, without its fractional byte.
01:F0DD  16  16   LDA $08
01:F0DF  16  16   STA $0008,X       ; Copy Y. No parent pointer is written by this routine.
01:F0E2  16  16   SEP #$30
01:F0E4   8   8   PLP               ; Restore the event status on both outcomes. Its phase already advanced, so there is no creation retry on the ordinary path.
```

### 01:F0E5

Return after restoring the saved byte-register mode.

```asm
; Source    M   X   Instruction       Interpretation
01:F0E5   8   8   RTS               ; The event caller immediately returns.
```

### 02:D8DE

Allocate by testing the two-byte header of each solid slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8   8   REP #$30
02:D8E0  16  16   LDX #$1318        ; Start at the same address as the normal object scan.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; Only a zero word qualifies. An empty activity byte alone is insufficient.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance by $40.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; No slot available. A becomes one and Z clears.
02:D8F7   8  16   RTL
```

### 02:D8F8

Seed a vacant slot and return with Z set.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Initialize byte +$28 to three before the caller claims the activity byte.
02:D8FF   8  16   SEP #$22          ; Force M and Z while retaining the 16-bit slot index.
02:D901   8  16   RTL
```

### 01:ECF3

The initialized event dispatches a separate transfer substate.

```asm
; Source    M   X   Instruction       Interpretation
01:ECF3   8   8   LDX $02
01:ECF5   8   8   JMP ($ECF8,X)     ; Even byte offsets select the trigger, landing, oscillation and transition handlers.
```

### 01:EC15

Enter the transfer landing wait through a separate player overlap test.

```asm
; Source    M   X   Instruction       Interpretation
01:EC15   8   8   LDA $0A60
01:EC18   8   8   BNE $01:EC4B      ; The block flag $0A60 must be clear.
01:EC1A   8   8   REP #$10
01:EC1C   8  16   LDX #$09D8        ; Use the player slot for this event test.
01:EC1F   8  16   JSL $04CC5C       ; Check the event trigger, without the solid displacement step.
01:EC23   8  16   SEP #$10
01:EC25   8   8   BCC $01:EC4B      ; Carry clear leaves the event waiting.
01:EC27   8   8   LDA $0A
01:EC29   8   8   CMP #$1A
01:EC2B   8   8   BNE $01:EC35
01:EC2D   8   8   LDA $0A8E
01:EC30   8   8   BNE $01:EC4B      ; An additional nonzero $0A8E rejects ID $1A.
01:EC32   8   8   INC $1F4F
01:EC35   8   8   LDA #$02
01:EC37   8   8   STA $02           ; Move to landing substate two.
01:EC39   8   8   REP #$20
01:EC3B  16   8   LDA $05
01:EC3D  16   8   STA $09DD         ; Center the player X on the event.
01:EC40  16   8   LDA $08
01:EC42  16   8   STA $09E0         ; Center Y as well.
01:EC45  16   8   SEP #$20
01:EC47   8   8   JSL $04D1CA
01:EC4B   8   8   RTL
```

### 01:EC4C

Consume the shared ground bit in the landing substate.

```asm
; Source    M   X   Instruction       Interpretation
01:EC4C   8   8   LDA $0A03         ; Read the same address that the lower solid can update.
01:EC4F   8   8   BIT #$04
01:EC51   8   8   BEQ $01:EC71      ; If bit 2 is clear remain in this substate.
01:EC53   8   8   LDA $0A
01:EC55   8   8   CMP #$1A
01:EC57   8   8   BNE $01:EC5E
01:EC59   8   8   LDA #$02
01:EC5B   8   8   TSB $1F5D         ; For event $1A restore bit 1 of $1F5D.
01:EC5E   8   8   LDA #$04
01:EC60   8   8   STA $02           ; Advance the transfer to substate four.
01:EC62   8   8   STZ $26           ; Reset the counter for the next substate.
01:EC64   8   8   REP #$20
01:EC66  16   8   LDA $1E5D
01:EC69  16   8   STA $1E6E
01:EC6C  16   8   STA $1E70
01:EC6F  16   8   SEP #$20
01:EC71   8   8   RTL
```

### 04:BFAE

Player contact path used for both transporter solids.

```asm
; Source    M   X   Instruction       Interpretation
04:BFAE   8   8   PHP               ; Save the caller status, including its widths.
04:BFAF   8   8   SEP #$20
04:BFB1   8   8   REP #$10
04:BFB3   8  16   BIT $0CD3
04:BFB6   8  16   BVS $04:BFCD      ; Vehicle state bit 6 skips the player pass.
04:BFB8   8  16   LDA $0A3C
04:BFBB   8  16   BNE $04:BFCD      ; A nonzero $0A3C also suppresses it.
04:BFBD   8  16   LDA $09FF
04:BFC0   8  16   AND #$7F
04:BFC2   8  16   BEQ $04:BFCD      ; Require a nonzero low-seven-bit player health value.
04:BFC4   8  16   LDX #$09D8        ; Select the player base.
04:BFC7   8  16   JSL $04CC5C       ; The overlap service returns M8 X16 with carry indicating contact.
04:BFCB   8  16   BCS $04:BFD0      ; On overlap enter the resolver after its PHP, using the status already saved here.
04:BFCD   8  16   PLP               ; Restore status on every no-contact path.
```

### 04:BFCE

No-contact player return.

```asm
; Source    M   X   Instruction       Interpretation
04:BFCE   8   8   RTL               ; Both transporter callers entered with narrow registers.
```

### 04:BF72

Vehicle contact path uses an adjacent five-byte target descriptor.

```asm
; Source    M   X   Instruction       Interpretation
04:BF72   8   8   PHP
04:BF73   8   8   SEP #$20
04:BF75   8   8   REP #$10
04:BF77   8  16   LDA $0CC8
04:BF7A   8  16   AND #$FF
04:BF7C   8  16   BEQ $04:BFAC      ; Skip an inactive vehicle.
04:BF7E   8  16   LDA $0CEF
04:BF81   8  16   AND #$7F
04:BF83   8  16   BEQ $04:BFAC      ; Also skip zero low-seven-bit vehicle health.
04:BF85   8  16   LDX #$0CC8        ; Use vehicle base $0CC8.
04:BF88   8  16   REP #$20
04:BF8A  16  16   LDA $0CE8
04:BF8D  16  16   CLC
04:BF8E  16  16   ADC #$0005
04:BF91  16  16   STA $0CE8         ; Temporarily add five to the vehicle descriptor word. The solid descriptor is unchanged.
04:BF94  16  16   SEP #$20
04:BF96   8  16   JSL $04CC5C
04:BF9A   8  16   BCC $04:BFA0      ; On no overlap skip displacement but still restore the descriptor.
04:BF9C   8  16   JSL $04BFCF       ; The vehicle uses a separate JSL and its own resolver status save.
04:BFA0   8  16   REP #$20
04:BFA2  16  16   LDA $0CE8
04:BFA5  16  16   SEC
04:BFA6  16  16   SBC #$0005
04:BFA9  16  16   STA $0CE8         ; Restore the original vehicle pointer by subtraction.
04:BFAC  16  16   PLP               ; PLP accepts M16 X16 on the restoring path or M8 X16 on an early exit.
```

### 04:BFAD

Vehicle return after status restoration.

```asm
; Source    M   X   Instruction       Interpretation
04:BFAD   8   8   RTL               ; Return to the transporter with M8 X8.
```

### 04:BFCF

Vehicle-specific entry before the common resolution path.

```asm
; Source    M   X   Instruction       Interpretation
04:BFCF   8  16   PHP               ; Save M8 X16 for the nested call. The player branches directly to the following REP.
```

### 04:BFD0

Resolve deep vertical overlaps horizontally and leave the solid rider bit unchanged.

```asm
; Source    M   X   Instruction       Interpretation
04:BFD0   8  16   REP #$20
04:BFD2  16  16   STX $0010         ; Preserve the player or vehicle base in absolute scratch.
04:BFD5  16  16   TXY
04:BFD6  16  16   LDA $0005,Y
04:BFD9  16  16   SEC
04:BFDA  16  16   SBC $0022,Y
04:BFDD  16  16   STA $0008
04:BFE0  16  16   LDA $0006
04:BFE3  16  16   CMP #$0008        ; Use unsigned overlap depth in Y.
04:BFE6  16  16   BCC $04:C016      ; Depths 1 through 7 enter the vertical branch. At least eight selects side resolution.
04:BFE8  16  16   LDX #$0002
04:BFEB  16  16   LDA $0004
04:BFEE  16  16   CMP #$0008
04:BFF1  16  16   BCC $04:BFF6
04:BFF3  16  16   LDA #$0007
04:BFF6  16  16   DEC A             ; The horizontal magnitude is min(depth X, 7) minus one.
04:BFF7  16  16   LDY $0000
04:BFFA  16  16   BPL $04:C003      ; The signed X separation chooses the contact side.
04:BFFC  16  16   LDX #$0001
04:BFFF  16  16   EOR #$FFFF
04:C002  16  16   INC A
04:C003  16  16   LDY $0010
04:C006  16  16   CLC
04:C007  16  16   ADC $0005,Y
04:C00A  16  16   STA $0005,Y       ; Apply the bounded signed displacement to the target X word.
04:C00D  16  16   TXA
04:C00E  16  16   ORA $002C,Y
04:C011  16  16   STA $002C,Y       ; OR a side bit into target +$2C. No direct-page rider bit is set here.
04:C014  16  16   BRA $04:C07D
```

### 04:C016

Only shallow overlap on the top side marks a rider.

```asm
; Source    M   X   Instruction       Interpretation
04:C016  16  16   LDX #$0008
04:C019  16  16   LDY $0002         ; The signed Y overlap is in absolute scratch $0002.
04:C01C  16  16   BPL $04:C046      ; A nonnegative value takes the underside path.
04:C01E  16  16   LDA #$0001
04:C021  16  16   TSB $2C           ; Set bit 0 in the solid contact word for either target.
04:C023  16  16   LDA $0010
04:C026  16  16   CMP #$09D8
04:C029  16  16   BNE $04:C031      ; Only the player also clears the two following global words.
04:C02B  16  16   STZ $0A7F
04:C02E  16  16   STZ $0A8C
04:C031  16  16   LDX #$0004        ; Target contact bit 2 indicates ground.
04:C034  16  16   LDA $0006
04:C037  16  16   CMP #$0004
04:C03A  16  16   BCC $04:C03F
04:C03C  16  16   LDA #$0003
04:C03F  16  16   DEC A             ; Upward magnitude is min(depth Y, 3) minus one. Touching at depth one marks a rider even with zero displacement.
04:C040  16  16   EOR #$FFFF
04:C043  16  16   INC A
04:C044  16  16   BRA $04:C06C      ; Apply the negative displacement to the current target.
```

### 04:C046

The transporter suppresses the optional underside crush branch.

```asm
; Source    M   X   Instruction       Interpretation
04:C046  16  16   SEP #$20
04:C048   8  16   LDA $2C
04:C04A   8  16   BMI $04:C05F      ; Both solid probes wrote $80 to +$2C before testing, so BMI skips the extra checks.
```

### 04:C05F

Limit underside displacement and merge vertical contact flags.

```asm
; Source    M   X   Instruction       Interpretation
04:C05F   8  16   REP #$20
04:C061  16  16   LDA $0006
04:C064  16  16   CMP #$0004
04:C067  16  16   BCC $04:C06C
04:C069  16  16   LDA #$0003        ; Underside pushes down by at most three.
04:C06C  16  16   LDY $0010         ; Rider displacement joins here with X=$0004 instead of $0008.
04:C06F  16  16   CLC
04:C070  16  16   ADC $0008,Y
04:C073  16  16   STA $0008,Y       ; Write only the integer Y word.
04:C076  16  16   TXA
04:C077  16  16   ORA $002C,Y
04:C07A  16  16   STA $002C,Y       ; OR the contact flag into the target record. This is distinct from DP +$2C on the solid.
04:C07D  16  16   PLP               ; Restore the status saved by the appropriate caller.
```

### 04:C07E

Common resolver exit shown for the player.

```asm
; Source    M   X   Instruction       Interpretation
04:C07E   8   8   RTL               ; Return with M8 X8 on the player branch or M8 X16 to the vehicle wrapper.
```

### 00:8036

Establish the default data bank for absolute descriptor reads.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Enter from the word-mode initialization loop and narrow both registers.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Load DB=$06 from the stack. Descriptor words below are interpreted with this bank, corroborated by the corresponding managed collision constants.
```

### 02:D636

Check the camera-relative window before setting presentation state.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Unsigned (X - camera X + 32) must be below 320.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Unsigned (Y - camera Y + 32) must be below 288.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Outside the window clear +$0E and return in byte mode. The transporter still proceeds with contact checks.
02:D65A   8   8   RTL
```

### 02:D65B

Choose a presentation queue for an in-range object.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Publish $81 before checking queue capacity.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; The solid initializes this offset to four.
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Select the bank-$02 pointer at $D670.
```

### 02:D6B9

Queue at most 32 direct-page addresses for offset four.

```asm
; Source    M   X   Instruction       Interpretation
02:D6B9   8   8   LDA $00EB
02:D6BC   8   8   CMP #$20
02:D6BE   8   8   BCS $02:D6CD      ; A full queue skips the write without retracting +$0E.
02:D6C0   8   8   ASL A
02:D6C1   8   8   TAX
02:D6C2   8   8   REP #$20
02:D6C4  16   8   TDC
02:D6C5  16   8   STA $07C0,X       ; Store the 16-bit slot base at $07C0 plus twice the counter.
02:D6C8  16   8   SEP #$20
02:D6CA   8   8   INC $00EB         ; Advance the byte count only on insertion.
02:D6CD   8   8   RTL
```

### 01:EBF3

Rule out the other two event IDs as creators on this shared initialization path.

```asm
; Source    M   X   Instruction       Interpretation
01:EBF3   8   8   LDX $0B
01:EBF5   8   8   LDA $D849,X       ; Index a separate mask by the event parameter.
01:EBF8   8   8   BIT $1FDA
01:EBFB   8   8   BNE $01:EBE6      ; An intersection with $1FDA rejects the event. Otherwise return without any allocation.
01:EBFD   8   8   RTL
```

## Sources

- `docs/parity/native-dispatch/x3.md`
- `docs/parity/native-code/x3/x3-doppler-route.md`
- `docs/parity/native-code/x3/x3-ride-dock.md`
- `XSharp/Engine/Entities/Objects/VileTransporter.cs`
- `XSharp/Engine/NativeStageEffects.cs`
- `XSharp/Engine/Players/X3CapsuleCollisionControl.cs`
- `XSharp.Tests/X3VerticalLiftTests.cs`
- `XSharpShared/Engine/Parity/X3VerticalLiftControl.cs`

## Open questions

- The placement inventory has one family-zero $1A event in each of stages $02, $05, $06 and $09. The first three use parameter zero and $09 uses one. The object is created at runtime. No external phase-$04 writer or global cleanup timing is established here.
- DB=$06 follows the boot setup, the checked descriptor bytes and X3VerticalLiftControl. The listing does not trace every intermediate bank save and restore. The bank-$80 scheduler and tables are mapped to the same physical ROM as their bank-$00 mirrors.
- X3VerticalLiftControl.TransportContact returns on any lower contact. The native solid skips its second pair only on a rider. For a single managed player the two vertical ranges are separated, so this difference alone does not establish a changed outcome. Vehicle participation, full-pool behavior and exact frame timing require separate runtime comparison.
