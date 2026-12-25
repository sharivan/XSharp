# X3 — Triad Thunder arc dispatch, link loss and launch

On the SHA1-checked X3 USA image, the weapon loop enters actor $1B with 8-bit A and indexes. Its routine and phase are already even byte offsets. A nonzero upper subtype nibble chooses outgoing initialization. Phases 0, 2 and 4 check three fixed link bytes before advancing. Phase 6 no longer checks them. The outgoing path sets velocity but leaves the record's contact pointer untouched until the first phase-4 update. The update that stores phase 6 still follows the player. Only the next dispatch can move by velocity. Selector 8 reaches flag $B4 with remaining counts 2 and 1 on updates 16 and 17, selecting $B964 and $BA18 respectively. This timing is derived from script data and agrees with the XSharp test expectations. No gameplay or test execution is implied.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $1B direct page | +$01 | 1 | Primary byte offset. Values $00, $02, $04, $06, $08 and $0A select six bank-$01 handlers. | `01:9CD3`, `01:9CE6`, `01:9E2A`, `01:9E87`, `01:9ECC`, `01:9ED5` |
| Actor $1B direct page | +$02 | 1 | Phase byte offset. Connecting phases use 0 and 2. Outgoing phases use 4 while attached and 6 in flight. | `01:9DA4`, `01:9D1B`, `01:9D52`, `01:9DEA`, `01:9E48` |
| Actor $1B direct page | +$05 | 2 | Integer X. Both placement paths leave the preceding fractional byte alone. | `01:9DD5`, `01:9E5F` |
| Actor $1B direct page | +$08 | 2 | Integer Y. The offset is signed and can be inverted before adding player Y. | `01:9DE2`, `01:9E6C` |
| Actor $1B direct page | +$0A | 1 | Actor ID $1B is doubled by the shared directory dispatch. | `80:DBFF`, `80:DC01`, `01:9ABA` |
| Actor $1B direct page | +$0B | 1 | Subtype. The producer supplies node 0, 1 or 2 and ORs $10 for outgoing arcs. The consumer tests the whole upper nibble. | `01:9B87`, `01:9AC5`, `01:9CFD`, `01:9D31`, `01:9D5E`, `01:9E50` |
| Actor $1B direct page | +$0E | 1 | Display state. Dispatch clears bit 7 first. Phase 6 tests the entire remaining byte for zero before movement. | `80:DBFD`, `01:9E79`, `01:9E7B` |
| Actor $1B direct page | +$0F | 1 | Animation flags. Connecting phases gate contact on any nonzero byte before advancement. Marker checks use bit 7 afterward. Contact formulas use the low seven bits or bits 4 and 5. | `01:9DB9`, `01:9E14`, `01:9E3C`, `01:9E94`, `01:9EA8`, `01:9EB5` |
| Actor $1B direct page | +$11 | 1 | Bit 6 mirrors horizontally. Bit 7 is the vertical flip. Outgoing initialization obtains bit 7 from absolute $10E9. | `01:9D2F`, `01:9D3F`, `01:9D6D`, `01:9D76`, `01:9D7D` |
| Actor $1B direct page | +$13 | 1 | Remaining animation count. One on a marked entry completes phase 2 or 4. Parity also selects the diagonal contact path. | `01:9E22`, `01:9E40`, `01:9EA1` |
| Actor $1B direct page | +$16 | 1 | Animation assembly ID $0B. | `01:9CF4` |
| Actor $1B direct page | +$17 | 1 | The low seven image bits index the scatter directory after subtracting ten. | `01:9ED9`, `01:9EDB`, `01:9EDF` |
| Actor $1B direct page | +$1A | 2 | Signed X speed word. The three node values are 0, -1636 and +1636 in units of 1/256 pixel per movement update. | `01:9D8D`, `01:9D93`, `01:9E7D` |
| Actor $1B direct page | +$1C | 2 | Signed Y speed word. Before flip the values are +2048, -1228 and -1228. Subtracting this word gives the screen-space displacement. | `01:9D95`, `01:9D9B`, `01:9D9F`, `01:9E7D` |
| Actor $1B direct page | +$20 | 2 | Contact record address in the expected bank $06. Connecting initialization assigns it immediately. Outgoing placement skips this write until the first phase-4 update. | `01:9D15`, `01:9DA1`, `01:9E39`, `01:9EC6` |
| Actor $1B direct page | +$30 | 1 | Contact inhibition counter. Connecting initialization increments it. A nonzero phase-0 flag clears it, while a nonzero phase-2 flag increments it again. Outgoing initialization clears it. | `01:9D29`, `01:9D58`, `01:9DBD`, `01:9E18` |
| Actor $1B direct page | +$38 | 1 | Connecting countdown. Begin at 30, decrement once per successful phase-0 update and switch animation on the zero result. | `01:9D27`, `01:9DBF`, `01:9DC1` |
| Actor $1B direct page | +$39 | 1 | Copy of the selected phase at initialization and transitions. Primary routine 6 dispatches +$02 directly. | `01:9D1D`, `01:9D54`, `01:9DEE`, `01:9E4C`, `01:9ECE` |
| Actor $1B direct page | +$3B | 2 | Scatter cursor. The initial directory byte is zero extended. Each attempted record advances by three. | `01:9EEA`, `01:9EEC`, `01:9EFD`, `01:9EFF`, `01:9F01` |
| Fixed node records at $10D8, $1118 and $1158 | +$3A | 1 | Bit 7 must be set in all three slots. These absolute checks do not test actor IDs. | `01:9C8D`, `01:9C92`, `01:9C97` |
| First node record at $10D8 | +$11 | 1 | Bit 7 supplies the outgoing arc vertical flip independently of the allocating node. | `01:9D78` |
| Weapon count | $0A0D | 1 | Increment on successful allocation and decrement on the shared retirement path. | `01:9AAF`, `01:9F99` |
| Direction table at $06:E18E | +4 * direction | 4 | Each entry is two signed little-endian words, X followed by Y. The direction indices for arcs come from $06:B980 and the two components are scaled by four. | `01:9D84`, `01:9D8D`, `01:9D95` |
| Outgoing position table at $06:B9B0 | +4 * node | 4 | Signed integer X and Y offsets. In node order these pairs are (0,-40), (-32,24), (+32,24) before vertical flip. | `01:9E58`, `01:9E61` |
| Scatter directory and records at $01:9FA0 | +image - 10 | 1 | For images 10 through 39 the directory contains offsets relative to its own base. Each run consists of three-byte records and ends with $FF. | `01:9EE3`, `01:9EEE`, `01:9EF5`, `01:9EFA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:9DB2` | `8B 9C` | `01` | `01:9C8B` | `01:9DB1` | Check all three links before phase 0. |
| `01:9DB7` | `D1 9E` | `01` | `01:9ED1` | `01:9DB6` | Phase 0 failure jumps to scatter. |
| `01:9E0D` | `8B 9C` | `01` | `01:9C8B` | `01:9E0C` | Check all three links before phase 2. |
| `01:9E12` | `D1 9E` | `01` | `01:9ED1` | `01:9E11` | Phase 2 failure jumps to scatter. |
| `01:9E2E` | `8B 9C` | `01` | `01:9C8B` | `01:9E2D` | Check all three links before phase 4. |
| `01:9E33` | `D1 9E` | `01` | `01:9ED1` | `01:9E32` | Phase 4 failure jumps to scatter. |
| `80:F7DE` | `7B F8` | `80` | `80:F87B` | `80:DC03` | Actor $1B at byte offset $36 in the program-bank weapon directory. |
| `01:9CD8` | `E4 9C` | `01` | `01:9CE4` | `01:9CD5` | Routine $00, initialize. |
| `01:9CDA` | `A4 9D` | `01` | `01:9DA4` | `01:9CD5` | Routine $02, dispatch phase. |
| `01:9CDC` | `D1 9E` | `01` | `01:9ED1` | `01:9CD5` | Routine $04, scatter. |
| `01:9CDE` | `CA 9E` | `01` | `01:9ECA` | `01:9CD5` | Routine $06, resume current phase. |
| `01:9CE0` | `D1 9E` | `01` | `01:9ED1` | `01:9CD5` | Routine $08, scatter through the same entry as routine 4. |
| `01:9CE2` | `97 9F` | `01` | `01:9F97` | `01:9CD5` | Routine $0A, retire. |
| `01:9DA9` | `B1 9D` | `01` | `01:9DB1` | `01:9DA6` | Phase 0, connecting countdown. |
| `01:9DAB` | `0C 9E` | `01` | `01:9E0C` | `01:9DA6` | Phase 2, closing connection. |
| `01:9DAD` | `2D 9E` | `01` | `01:9E2D` | `01:9DA6` | Phase 4, attached outgoing lightning. |
| `01:9DAF` | `72 9E` | `01` | `01:9E72` | `01:9DA6` | Phase 6, detached flight. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Normal slot dispatch. |
| `80:F87C` | `D3 9C 01` | encoded | `01:9CD3` | `80:F87B` | Arc actor entry. |
| `01:9B46` | `A1 9A` | `01` | `01:9AA1` | `01:9B45` | Allocate connecting arc. |
| `01:9B8A` | `A1 9A` | `01` | `01:9AA1` | `01:9B89` | Allocate outgoing arc. |
| `01:9AAA` | `C4 D8 02` | encoded | `02:D8C4` | `01:9AA9` | Weapon slot allocator. |
| `01:9D43` | `67 B9 04` | encoded | `04:B967` | `01:9D42` | Select connecting animation. |
| `01:9D71` | `67 B9 04` | encoded | `04:B967` | `01:9D70` | Select outgoing animation. |
| `01:9D9C` | `B3 8C 01` | encoded | `01:8CB3` | `01:9D9B` | Apply vertical sign to stored velocity. |
| `01:9DA2` | `4E 9E` | `01` | `01:9E4E` | `01:9DA1` | Initial outgoing placement bypasses the contact calculation. |
| `01:9E07` | `67 B9 04` | encoded | `04:B967` | `01:9E06` | Select closing animation. |
| `01:9E36` | `4A B9 04` | encoded | `04:B94A` | `01:9E35` | Advance the attached outgoing script. |
| `01:9E3A` | `8A 9E` | `01` | `01:9E8A` | `01:9E39` | First and subsequent attached contact updates. |
| `01:9E65` | `B3 8C 01` | encoded | `01:8CB3` | `01:9E64` | Apply vertical sign to the outgoing placement offset. |
| `01:9E73` | `4A B9 04` | encoded | `04:B94A` | `01:9E72` | Advance in free flight. |
| `01:9E77` | `8A 9E` | `01` | `01:9E8A` | `01:9E76` | Refresh the detached hitbox. |
| `01:9E7E` | `8E D7 02` | encoded | `02:D78E` | `01:9E7D` | Apply velocity. |
| `01:9E82` | `36 D6 02` | encoded | `02:D636` | `01:9E81` | Post-movement bounds service. |
| `01:9ECF` | `A4 9D` | `01` | `01:9DA4` | `01:9ECE` | Resume phase dispatch immediately. |
| `01:9EFB` | `08 9F` | `01` | `01:9F08` | `01:9EFA` | Request one scatter fragment. |
| `01:9F9D` | `33 D9 02` | encoded | `02:D933` | `01:9F9C` | Release this weapon record. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB9F

Normal weapon loop initializes the first slot and tests occupancy.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20          ; Force A to 16 bits for the direct-page base. Entry widths here represent the normal byte-mode caller.
80:DBA1  16   8   LDA #$10D8
80:DBA4  16   8   TCD               ; Set direct page to the first weapon record at $10D8. Later iterations return to $DBA5.
80:DBA5  16   8   SEP #$30          ; Force 8-bit accumulator and index registers for the slot test and dispatch.
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip empty records.
80:DBAB   8   8   JSR $DBEF         ; Visit a nonzero slot through the position-saving entry.
```

### 80:DBEF

Preserve integer coordinates and index the weapon directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Save the current integer X word.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Save the current integer Y word.
80:DBF9  16   8   SEP #$20          ; Restore byte-wide A. The alternate loop enters here without saving coordinates.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear only bit 7. A previous in-bounds value of $81 becomes $01.
80:DBFF   8   8   LDA $0A           ; Read the weapon actor ID. The arc uses $1B.
80:DC01   8   8   ASL A             ; Double the ID for a two-byte directory entry.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Program bank $80 supplies the target bank. Offset $36 selects $80:F7DE.
```

### 80:F87B

Actor $1B wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:F87B   8   8   JSL $019CD3       ; Long call into bank $01 with M8/X8 still in effect.
80:F87F   8   8   RTS               ; Return to the original short-call slot loop.
```

### 01:9B3C

Ordinary node requests a connecting arc.

```asm
; Source    M   X   Instruction       Interpretation
01:9B3C   8   8   REP #$10          ; Widen indexes for the child allocation.
01:9B3E   8  16   LDA #$1B
01:9B40   8  16   STA $0000         ; Pass actor $1B in absolute scratch byte $0000.
01:9B43   8  16   LDA $0B           ; Use the node index as the child subtype.
01:9B45   8  16   JSR $9AA1         ; Attempt the allocation. The caller continues without testing carry.
```

### 01:9B7E

Ordinary node requests outgoing lightning.

```asm
; Source    M   X   Instruction       Interpretation
01:9B7E   8   8   STZ $3A           ; Broken-link entry clears the node's link byte. Normal expiry enters at $9B80.
01:9B80   8   8   LDA #$1B
01:9B82   8   8   STA $0000         ; Request the same actor $1B.
01:9B85   8   8   LDA $0B
01:9B87   8   8   ORA #$10          ; Add bit 4 to the node index for the outbound form.
01:9B89   8   8   JSR $9AA1         ; Pass that subtype to the same child allocation helper.
```

### 01:9AA1

Child creation shared by both arc forms.

```asm
; Source    M   X   Instruction       Interpretation
01:9AA1   8   8   PHP               ; Shown with the outgoing caller's widths. The connecting caller has X16 already. PHP and the following width changes support both.
01:9AA2   8   8   SEP #$20
01:9AA4   8   8   REP #$10
01:9AA6   8  16   STA $0001         ; Save the subtype in scratch byte $0001.
01:9AA9   8  16   JSL $02D8C4       ; Request a free weapon record.
01:9AAD   8  16   BNE $01:9ACE      ; On failure skip all child writes and go to the carry-set return.
01:9AAF   8  16   INC $0A0D         ; Increment the outstanding weapon count only on success.
01:9AB2   8  16   LDA #$48
01:9AB4   8  16   STA $0000,X       ; Initialize the occupied slot byte to $48.
01:9AB7   8  16   LDA $0000
01:9ABA   8  16   STA $000A,X       ; Copy the requested actor ID into child +$0A.
01:9ABD   8  16   LDA $11
01:9ABF   8  16   STA $0011,X       ; Copy the node's orientation byte.
01:9AC2   8  16   LDA $0001
01:9AC5   8  16   STA $000B,X       ; Store the saved subtype in child +$0B.
01:9AC8   8  16   STZ $0001,X       ; Set the child routine to zero for the first dispatch.
01:9ACB   8  16   PLP               ; Restore the caller's saved status.
```

### 01:9CD3

Primary actor dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:9CD3   8   8   LDX $01           ; Read the routine as a byte offset with no scaling.
01:9CD5   8   8   JMP ($9CD8,X)     ; Jump through six program-bank words. There is no local range check.
```

### 01:9CE4

Common initialization and connecting box choice.

```asm
; Source    M   X   Instruction       Interpretation
01:9CE4   8   8   LDA #$02
01:9CE6   8   8   STA $01           ; Install routine 2, the phase dispatcher.
01:9CE8   8   8   LDA #$FF
01:9CEA   8   8   STA $10           ; Initialize +$10 to $FF.
01:9CEC   8   8   STA $27           ; Initialize +$27 to the same byte.
01:9CEE   8   8   STZ $18           ; Clear +$18.
01:9CF0   8   8   STZ $12           ; Clear +$12 for the common display service.
01:9CF2   8   8   LDA #$0B
01:9CF4   8   8   STA $16           ; Use assembly $0B.
01:9CF6   8   8   REP #$20
01:9CF8  16   8   LDA #$E076
01:9CFB  16   8   STA $31           ; Store the word $E076. Its consumer is outside this review.
01:9CFD  16   8   LDA $0B
01:9CFF  16   8   AND #$00F0        ; Keep only the subtype's high nibble, excluding the adjacent byte.
01:9D02  16   8   BNE $01:9D48      ; Any nonzero high nibble takes the outgoing path with M16/X8.
01:9D04  16   8   REP #$20
01:9D06  16   8   LDA $0B
01:9D08  16   8   AND #$000F
01:9D0B  16   8   BNE $01:9D12      ; Nonzero connecting node indexes use $B944.
01:9D0D  16   8   LDA #$B940        ; Node zero selects $B940.
01:9D10  16   8   BRA $01:9D15      ; Join the connecting box write.
```

### 01:9D12

Initialize a connecting arc and follow immediately.

```asm
; Source    M   X   Instruction       Interpretation
01:9D12  16   8   LDA #$B944        ; Use the other connecting box for nodes 1 and 2.
01:9D15  16   8   STA $20           ; Write the contact word only on the connecting path.
01:9D17  16   8   SEP #$20
01:9D19   8   8   LDA #$00
01:9D1B   8   8   STA $02           ; Start phase zero.
01:9D1D   8   8   STA $39           ; Initialize the phase copy to zero as well.
01:9D1F   8   8   LDA #$3D
01:9D21   8   8   JSL $01802B       ; Queue request $3D.
01:9D25   8   8   LDA #$1E
01:9D27   8   8   STA $38           ; Seed 30 updates.
01:9D29   8   8   INC $30           ; Increment the contact inhibition byte. This is an increment, not an assignment.
01:9D2B   8   8   STZ $3A           ; Clear the arc's own link byte.
01:9D2D   8   8   LDA #$40
01:9D2F   8   8   TRB $11           ; Clear the horizontal mirror bit.
01:9D31   8   8   LDX $0B
01:9D33   8   8   LDA $B983,X       ; Read selectors $83, $05, $03 for node indexes 0 through 2 in the expected data bank $06.
01:9D36   8   8   BPL $01:9D42      ; A clear high bit skips mirroring.
01:9D38   8   8   AND #$7F
01:9D3A   8   8   TAX
01:9D3B   8   8   LDA $11
01:9D3D   8   8   EOR #$40
01:9D3F   8   8   STA $11           ; Toggle bit 6 after stripping selector bit 7.
01:9D41   8   8   TXA
01:9D42   8   8   JSL $04B967       ; Start the selected animation.
01:9D46   8   8   BRA $01:9DC7      ; Enter placement without decrementing the counter or checking links.
```

### 01:9D48

Initialize outgoing lightning and calculate stored velocities.

```asm
; Source    M   X   Instruction       Interpretation
01:9D48  16   8   SEP #$30          ; Force M8/X8 on entry from the high-nibble branch.
01:9D4A   8   8   LDA #$3E
01:9D4C   8   8   JSL $01802B       ; Queue request $3E.
01:9D50   8   8   LDA #$04
01:9D52   8   8   STA $02           ; Select attached outgoing phase 4.
01:9D54   8   8   STA $39           ; Copy phase 4 to +$39.
01:9D56   8   8   STZ $3A           ; Clear the arc link byte.
01:9D58   8   8   STZ $30           ; Clear contact inhibition.
01:9D5A   8   8   LDA #$40
01:9D5C   8   8   TRB $11           ; Clear mirror bit 6 before decoding the selector.
01:9D5E   8   8   LDA $0B
01:9D60   8   8   AND #$0F
01:9D62   8   8   TAX
01:9D63   8   8   LDA $B995,X       ; Index selectors $07, $88, $08 by the low nibble. Absolute data reads assume DBR=$06.
01:9D66   8   8   BPL $01:9D70      ; Only a negative selector requests horizontal mirroring.
01:9D68   8   8   AND #$7F
01:9D6A   8   8   TAX
01:9D6B   8   8   LDA #$40
01:9D6D   8   8   TSB $11           ; Set mirror bit 6 and pass a seven-bit selector.
01:9D6F   8   8   TXA
01:9D70   8   8   JSL $04B967       ; Start the outgoing animation.
01:9D74   8   8   LDA #$80
01:9D76   8   8   TRB $11           ; Clear the inherited vertical flip bit.
01:9D78   8   8   AND $10E9         ; Mask bit 7 from absolute $10E9, the first node slot's +$11.
01:9D7B   8   8   ORA $11
01:9D7D   8   8   STA $11           ; Merge that shared flip into the arc. Other bits come from the arc itself.
01:9D7F   8   8   LDA $0B
01:9D81   8   8   AND #$0F
01:9D83   8   8   TAX
01:9D84   8   8   LDA $06B980,X     ; Read direction indexes $00, $15, $0B from the explicit bank-$06 table. Multiply by four for the word pair.
01:9D88   8   8   ASL A
01:9D89   8   8   ASL A
01:9D8A   8   8   TAX
01:9D8B   8   8   REP #$20
01:9D8D  16   8   LDA $06E18E,X     ; Fetch the signed X component.
01:9D91  16   8   ASL A
01:9D92  16   8   ASL A
01:9D93  16   8   STA $1A           ; Store four times the component without applying the selector's mirror bit.
01:9D95  16   8   LDA $06E190,X     ; Fetch the signed vertical component.
01:9D99  16   8   ASL A
01:9D9A  16   8   ASL A
01:9D9B  16   8   JSL $018CB3       ; Apply the shared vertical flip to the scaled component.
01:9D9F  16   8   STA $1C           ; Store Y velocity. The displacement service subtracts this word.
01:9DA1  16   8   JMP $9E4E         ; Go straight to placement with M16/X8. No +$20 store or contact calculation precedes it on this path.
```

### 01:9DA4

Secondary dispatch for routine 2.

```asm
; Source    M   X   Instruction       Interpretation
01:9DA4   8   8   LDX $02           ; Read the phase byte without doubling it.
01:9DA6   8   8   JMP ($9DA9,X)     ; Dispatch through four bank-$01 words at offsets 0, 2, 4 and 6.
```

### 01:9C8B

Test all three fixed node slots.

```asm
; Source    M   X   Instruction       Interpretation
01:9C8B   8   8   SEP #$20
01:9C8D   8   8   BIT $1112         ; Check bit 7 of the first +$3A byte.
01:9C90   8   8   BPL $01:9C9C      ; A clear bit fails immediately.
01:9C92   8   8   BIT $1152         ; Check the corresponding byte one $40-byte slot later.
01:9C95   8   8   BPL $01:9C9C      ; A clear second bit also fails.
01:9C97   8   8   BIT $1192         ; Test the third slot.
01:9C9A   8   8   BMI $01:9C9E      ; Only the third bit being set after the other two reaches success.
01:9C9C   8   8   SEC               ; Return carry set to request interruption.
01:9C9D   8   8   RTS
```

### 01:9C9E

All links present.

```asm
; Source    M   X   Instruction       Interpretation
01:9C9E   8   8   CLC               ; Return carry clear.
01:9C9F   8   8   RTS
```

### 01:9DB1

Phase 0 checks links before animation.

```asm
; Source    M   X   Instruction       Interpretation
01:9DB1   8   8   JSR $9C8B         ; Read the three fixed link flags.
01:9DB4   8   8   BCC $01:9DB9      ; Carry clear continues into this phase's normal work.
01:9DB6   8   8   JMP $9ED1         ; A failed check transfers directly to scatter and scheduled retirement.
```

### 01:9E0C

Phase 2 checks links before animation.

```asm
; Source    M   X   Instruction       Interpretation
01:9E0C   8   8   JSR $9C8B         ; Read the three fixed link flags.
01:9E0F   8   8   BCC $01:9E14      ; Carry clear continues into this phase's normal work.
01:9E11   8   8   JMP $9ED1         ; A failed check transfers directly to scatter and scheduled retirement.
```

### 01:9E2D

Phase 4 checks links before animation.

```asm
; Source    M   X   Instruction       Interpretation
01:9E2D   8   8   JSR $9C8B         ; Read the three fixed link flags.
01:9E30   8   8   BCC $01:9E35      ; Carry clear continues into this phase's normal work.
01:9E32   8   8   JMP $9ED1         ; A failed check transfers directly to scatter and scheduled retirement.
```

### 01:9DB9

Phase 0 contact gate and countdown.

```asm
; Source    M   X   Instruction       Interpretation
01:9DB9   8   8   LDA $0F
01:9DBB   8   8   BEQ $01:9DBF      ; A zero flag skips the contact change.
01:9DBD   8   8   STZ $30           ; A nonzero pre-advance flag clears inhibition.
01:9DBF   8   8   DEC $38           ; Decrement the 30-update counter.
01:9DC1   8   8   BEQ $01:9DE8      ; On expiry change selectors immediately instead of advancing the old one.
01:9DC3   8   8   JSL $04B94A       ; Advance the current animation before placement.
```

### 01:9DC7

Shared placement for connecting phases.

```asm
; Source    M   X   Instruction       Interpretation
01:9DC7   8   8   LDA $0B
01:9DC9   8   8   ASL A
01:9DCA   8   8   ASL A             ; Scale the connecting subtype by four for two signed words per record.
01:9DCB   8   8   TAX
01:9DCC   8   8   REP #$20
01:9DCE  16   8   LDA $B989,X       ; Read X offsets -16, 0, +16 with DBR=$06.
01:9DD1  16   8   CLC
01:9DD2  16   8   ADC $09DD
01:9DD5  16   8   STA $05           ; Write player X plus offset, preserving the fraction at +$04.
01:9DD7  16   8   LDA $B98B,X       ; Read Y offsets -8, +24, -8.
01:9DDA  16   8   JSL $018CB3       ; Negate the offset if the arc's vertical flip bit is set.
01:9DDE  16   8   CLC
01:9DDF  16   8   ADC $09E0
01:9DE2  16   8   STA $08           ; Write player Y plus offset, preserving +$07.
01:9DE4  16   8   JML $02D636       ; Tail-call the shared bounds and display service.
```

### 01:9DE8

Switch to the closing connecting animation.

```asm
; Source    M   X   Instruction       Interpretation
01:9DE8   8   8   INC $02
01:9DEA   8   8   INC $02           ; The two increments change phase 0 to 2.
01:9DEC   8   8   LDA $02
01:9DEE   8   8   STA $39           ; Copy the resulting phase.
01:9DF0   8   8   LDA #$40
01:9DF2   8   8   TRB $11           ; Clear the previous horizontal mirror.
01:9DF4   8   8   LDA $0B
01:9DF6   8   8   AND #$0F
01:9DF8   8   8   TAX
01:9DF9   8   8   LDA $B986,X       ; Use closing selectors $84, $06, $04 with DBR=$06.
01:9DFC   8   8   BPL $01:9E06      ; Skip the mirror work for a nonnegative selector.
01:9DFE   8   8   AND #$7F
01:9E00   8   8   TAX
01:9E01   8   8   LDA #$40
01:9E03   8   8   TSB $11           ; Set bit 6 for a negative selector and use its low seven bits.
01:9E05   8   8   TXA
01:9E06   8   8   JSL $04B967       ; Start the closing script.
01:9E0A   8   8   BRA $01:9DC7      ; Follow the player on the transition update.
```

### 01:9E14

Phase 2 gates contact before advancing and tests completion afterward.

```asm
; Source    M   X   Instruction       Interpretation
01:9E14   8   8   LDA $0F
01:9E16   8   8   BEQ $01:9E1A      ; A zero pre-advance flag leaves inhibition untouched.
01:9E18   8   8   INC $30           ; Increment inhibition for every nonzero flag update.
01:9E1A   8   8   JSL $04B94A       ; Advance the closing animation.
01:9E1E   8   8   LDA $0F
01:9E20   8   8   BPL $01:9DC7      ; Keep following unless the new flag has bit 7.
01:9E22   8   8   LDA $13
01:9E24   8   8   CMP #$01
01:9E26   8   8   BNE $01:9DC7      ; A marker only finishes when its remaining count equals one.
01:9E28   8   8   LDA #$0A
01:9E2A   8   8   STA $01           ; Schedule routine $0A without invoking the interruption path.
01:9E2C   8   8   RTL
```

### 01:9E35

Phase 4 computes contact and arms free flight.

```asm
; Source    M   X   Instruction       Interpretation
01:9E35   8   8   JSL $04B94A       ; Advance before choosing the contact record.
01:9E39   8   8   JSR $9E8A         ; Calculate the pointer from the new flags and countdown.
01:9E3C   8   8   LDA $0F
01:9E3E   8   8   BPL $01:9E4E      ; No marker means the arc remains attached.
01:9E40   8   8   LDA $13
01:9E42   8   8   CMP #$01
01:9E44   8   8   BNE $01:9E4E      ; Wait for the marked entry to have one update remaining.
01:9E46   8   8   INC $02
01:9E48   8   8   INC $02           ; Two increments install phase 6.
01:9E4A   8   8   LDA $02
01:9E4C   8   8   STA $39           ; Copy phase 6 and fall through to player-relative placement one last time.
```

### 01:9E4E

Outgoing placement used on spawn and through the marker update.

```asm
; Source    M   X   Instruction       Interpretation
01:9E4E   8   8   REP #$30          ; Phase 4 normally enters M8/X8. Initialization jumps here M16/X8. REP normalizes both to M16/X16.
01:9E50  16  16   LDA $0B
01:9E52  16  16   AND #$000F        ; Use four bytes per low-nibble index.
01:9E55  16  16   ASL A
01:9E56  16  16   ASL A
01:9E57  16  16   TAX
01:9E58  16  16   LDA $B9B0,X       ; With DBR=$06 the X offsets are 0, -32 and +32.
01:9E5B  16  16   CLC
01:9E5C  16  16   ADC $09DD
01:9E5F  16  16   STA $05           ; Replace integer X with player X plus the selected offset.
01:9E61  16  16   LDA $B9B2,X       ; The corresponding Y offsets are -40, +24 and +24.
01:9E64  16  16   JSL $018CB3       ; Apply vertical flip to the offset.
01:9E68  16  16   CLC
01:9E69  16  16   ADC $09E0
01:9E6C  16  16   STA $08           ; Replace integer Y, leaving both position fractions unchanged.
01:9E6E  16  16   JML $02D636       ; Check bounds without applying velocity here.
```

### 01:9E72

Phase 6 free flight.

```asm
; Source    M   X   Instruction       Interpretation
01:9E72   8   8   JSL $04B94A       ; Advance animation without consulting link flags.
01:9E76   8   8   JSR $9E8A         ; Refresh contact before the visibility test.
01:9E79   8   8   LDA $0E
01:9E7B   8   8   BEQ $01:9E85      ; If +$0E is zero, retire before moving.
01:9E7D   8   8   JSL $02D78E       ; Apply the stored X velocity by addition and Y velocity by subtraction.
01:9E81   8   8   JML $02D636       ; Recheck bounds after movement.
```

### 01:9E85

Detached retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:9E85   8   8   LDA #$0A
01:9E87   8   8   STA $01           ; Select routine $0A and return without movement or scatter.
01:9E89   8   8   RTL
```

### 01:9E8A

Outgoing hitbox for node zero.

```asm
; Source    M   X   Instruction       Interpretation
01:9E8A   8   8   PHP               ; Preserve the caller's M8/X8 status for the return.
01:9E8B   8   8   REP #$20
01:9E8D  16   8   LDA $0B
01:9E8F  16   8   AND #$000F
01:9E92  16   8   BNE $01:9EA1      ; Nonzero low nibble means a diagonal path.
01:9E94  16   8   LDA $0F
01:9E96  16   8   AND #$007F        ; Retain seven flag bits, excluding the marker.
01:9E99  16   8   ASL A
01:9E9A  16   8   ASL A
01:9E9B  16   8   CLC
01:9E9C  16   8   ADC #$B968        ; Node zero uses $B968 plus four times the masked flags.
01:9E9F  16   8   BRA $01:9EC6      ; Join the common pointer write.
```

### 01:9EA1

Diagonal default hitbox.

```asm
; Source    M   X   Instruction       Interpretation
01:9EA1  16   8   LDA $13
01:9EA3  16   8   AND #$0001
01:9EA6  16   8   BEQ $01:9EB5      ; Even remaining counts can take the alternate path.
01:9EA8  16   8   LDA $0F
01:9EAA  16   8   AND #$007F        ; Odd counts retain all seven low flag bits, including bits 4 and 5.
01:9EAD  16   8   ASL A
01:9EAE  16   8   ASL A
01:9EAF  16   8   CLC
01:9EB0  16   8   ADC #$B948        ; Add four times the flags to $B948. Masked $34 therefore selects $BA18.
01:9EB3  16   8   BRA $01:9EC6      ; Skip the alternate calculation.
```

### 01:9EB5

Diagonal even-count override.

```asm
; Source    M   X   Instruction       Interpretation
01:9EB5  16   8   LDA $0F
01:9EB7  16   8   AND #$0030        ; Isolate bits 4 and 5.
01:9EBA  16   8   BEQ $01:9EA8      ; When both are clear, return to the default diagonal formula.
01:9EBC  16   8   SEC
01:9EBD  16   8   SBC #$0010        ; Subtract $10 before shifting right twice.
01:9EC0  16   8   LSR A
01:9EC1  16   8   LSR A
01:9EC2  16   8   CLC
01:9EC3  16   8   ADC #$B95C        ; The three alternate words are $B95C, $B960 and $B964.
```

### 01:9EC6

Commit the computed box.

```asm
; Source    M   X   Instruction       Interpretation
01:9EC6  16   8   STA $20           ; Write the word to +$20.
01:9EC8  16   8   PLP               ; Restore the entry status.
```

### 01:9EC9

Return to the phase caller.

```asm
; Source    M   X   Instruction       Interpretation
01:9EC9   8   8   RTS               ; Both callers use M8/X8 after the restored status.
```

### 01:9ECA

Primary routine 6 re-enters active processing.

```asm
; Source    M   X   Instruction       Interpretation
01:9ECA   8   8   LDA #$02
01:9ECC   8   8   STA $01           ; Reset only +$01 to 2.
01:9ECE   8   8   JMP $9DA4         ; Dispatch the current +$02 in the same update. This route does not reload +$39.
```

### 01:9ED1

Shared interruption handler for routines 4 and 8 and failed link checks.

```asm
; Source    M   X   Instruction       Interpretation
01:9ED1   8   8   SEP #$20
01:9ED3   8   8   LDA #$0A
01:9ED5   8   8   STA $01           ; Schedule retirement before processing any fragments.
01:9ED7   8   8   REP #$30
01:9ED9  16  16   LDA $17
01:9EDB  16  16   AND #$007F        ; Strip the image update bit.
01:9EDE  16  16   SEC
01:9EDF  16  16   SBC #$000A        ; Subtract ten from the image number. No range test precedes the lookup.
01:9EE2  16  16   TAX
01:9EE3  16  16   LDA $019FA0,X     ; Fetch the relative offset byte from the image directory.
01:9EE7  16  16   AND #$00FF
01:9EEA  16  16   STA $3B           ; Keep the zero-extended cursor in +$3B.
01:9EEC  16  16   LDX $3B
01:9EEE  16  16   LDA $019FA0,X     ; Read the next record's direction byte using the same base.
01:9EF2  16  16   AND #$00FF
01:9EF5  16  16   CMP #$00FF
01:9EF8  16  16   BEQ $01:9F05      ; Stop on $FF.
01:9EFA  16  16   JSR $9F08         ; Request a fragment for the current triple.
01:9EFD  16  16   INC $3B
01:9EFF  16  16   INC $3B
01:9F01  16  16   INC $3B           ; Three increments advance to the next direction and offset pair.
01:9F03  16  16   BRA $01:9EEC      ; Continue until the sentinel.
```

### 01:9F05

End of fragment run.

```asm
; Source    M   X   Instruction       Interpretation
01:9F05  16  16   SEP #$20          ; Restore byte accumulator width before returning.
01:9F07   8  16   RTL
```

### 01:9F97

Routine $0A retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:9F97   8   8   STZ $0B           ; Clear the subtype.
01:9F99   8   8   DEC $0A0D         ; Decrement the outstanding weapon count.
01:9F9C   8   8   JML $02D933       ; Tail-call the common release service.
```

## Sources

- `docs/parity/x3-triad-thunder/README.md`
- `EnemyExtractor/PlayerWeaponExtractor.TriadThunder.cs`
- `XSharp/Engine/Players/X3TriadArc.cs`
- `XSharp.Tests/TriadThunderArcTests.cs`

## Open questions

- Absolute indexed reads of $B9xx assume DBR=$06, consistent with the local bank-$06 tables and the XSharp extractor. The bank setup upstream of the slot loop is outside these blocks.
- The fixed-slot link and flip checks do not establish how a fragmented allocation with unrelated occupants should map to a linked entity model. The code shown also does not establish the external causes of primary routines 4, 6 or 8.
- This is a static review of one revision. The contact consumer, fragment allocation success, release side effects, bounds behavior in other modes and exact frame parity in gameplay remain outside the result.
