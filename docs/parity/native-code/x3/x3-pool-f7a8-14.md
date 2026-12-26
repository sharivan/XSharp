# X3 — Ray Splasher charged emitter and child ray allocation

The $80:F7A8 player weapon pool selects ID $14 through $80:F7D0 and $80:F858. There is no stage-placement family for this pool. Player selection $0A with charge 4 uses table entry $06:B39B, enters player action $70 and waits for a throw marker. The emitter rises 34.5 pixels over 24 updates, then has 22 opportunities to request child $1C during 180 hover updates. Only successful child allocations advance the direction index. The emitter, its rays and the smaller trail effects have distinct lifetimes.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $09D8 | +$02 | 1 | Current action $70 is required until release. | `04:B900`, `01:B81A` |
| Player direct page $09D8 | +$0F | 1 | Script bit 6 releases the orb. Bit 7 controls cast completion separately. | `01:B828`, `01:B82B`, `04:A28E` |
| Player direct page $09D8 | +$33 | 1 | Special-weapon selection $0A, halved to five for the player ID table. | `04:A418`, `04:A53A`, `04:A246` |
| Player direct page $09D8 | +$35 | 1 | Emitter occupancy count at $0A0D, compared against +$67. Child rays do not claim this count. | `04:A412`, `04:A474`, `01:B886` |
| Player direct page $09D8 | +$59 | 1 | Charge class. Value 4 enables the second energy debit and alternate ID row. | `04:A52D`, `04:A59F`, `04:A4C7` |
| Player direct page $09D8 | +$B8 | 1 | Pending action. The ID-plus-one mapping returns 4 and the dispatcher subtracts two. | `04:A4A1`, `04:A600`, `04:A609` |
| Charged emitter direct page | +$01 | 1 | Even mode byte. Three impact modes converge at $01:B87C. Mode $0A releases on a subsequent dispatch. | `01:B7B6`, `01:B7C9`, `01:B880`, `01:B886` |
| Charged emitter direct page | +$02 | 1 | Step 0 waits for release, 2 rises, 4 hovers. | `01:B80F`, `01:B82F`, `01:B84A` |
| Charged emitter direct page | +$07 | 3 | Screen Y with fractional byte at +$07 and integer word at +$08. Placement writes the integer only. | `01:8C9F`, `02:D7A7`, `02:D7BE` |
| Charged emitter direct page | +$0A | 1 | Pool-local ID $14. This slot is independent of any type 3 actor with the same numeric ID. | `04:A547`, `80:DBFF` |
| Charged emitter direct page | +$0E | 1 | Release sets 1. Submission can set $81 or clear the byte. Dispatch clears just bit 7 before the controller tests the remainder. | `01:B839`, `80:DBFD`, `01:B86F`, `01:B878` |
| Charged emitter direct page | +$11 | 1 | Copy player bits 4 through 6 and add $06. Bit 6 controls the release offset. Mask $C0 is cleared for the caps. | `01:B7E1`, `01:8CA7`, `01:B8B3` |
| Charged emitter direct page | +$1C | 2 | Signed upward velocity in units of 1/256 pixel per update. Initially $0300, reduced by $20 each rise call. | `01:B7F6`, `02:D7D9`, `01:B844`, `01:B846` |
| Charged emitter direct page | +$1E | 2 | Signed byte accelerations. Vertical $20 followed by horizontal zero. | `01:B7EB`, `01:B7E7`, `02:D7C6`, `02:D7DC` |
| Charged emitter direct page | +$20 | 2 | Descriptor word $BAC6 in bank $06, centered 32 by 16 collision area. | `01:B7FB` |
| Charged emitter direct page | +$37 | 1 | Hover update counter. Starts at zero, splits on 180 before attempting a ray. | `01:B84E`, `01:B858`, `01:B85C` |
| Charged emitter direct page | +$3D | 1 | Low-nibble cursor. Incremented and wrapped only on successful allocation. | `01:B7ED`, `01:B8FB`, `01:B900` |
| Child ray direct page | +$0B | 1 | Charged bit $80 plus the incremented pattern index. Charged headings are absolute. | `01:B904`, `01:A264`, `01:A277`, `01:A27A` |
| Child ray direct page | +$1A | 4 | Two signed velocity words in X then upward Y order from the four-byte vector table, scaled by eight. | `01:A289`, `01:A292` |
| Child ray direct page | +$37 | 1 | Retirement delay eight. Ring release and weapon slot release are separate dispatches. | `01:A31A`, `01:A31D` |
| Child ray direct page | +$38 | 1 | One-bit mask for reservation byte $1F64. | `01:A2AD`, `01:A327`, `01:A329` |
| Child ray direct page | +$39 | 2 | Bank $7F ring base word, $B800 + 128 times the first free bit index. | `01:A2BF`, `01:A3C3`, `01:A3AA` |
| Child ray direct page | +$3D | 1 | Byte offset in the 32-entry ring. Each coordinate pair advances it by four modulo $80. | `01:A2AF`, `01:A351`, `01:A366`, `01:A383` |
| Trail effect direct page | +$0C | 2 | Parent ray direct-page address. | `01:A3A6`, `01:A3A7` |
| Trail effect direct page | +$1A | 2 | Copy of the bank $7F ring base. | `01:A3AA`, `01:A3AC` |
| Shared low RAM | +$A55 | 1 | Secondary shared count incremented on initialization and decremented at retirement. | `01:B7CB`, `01:B889` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7D0` | `58 F8` | `80` | `80:F858` | `80:DC03` | Local ID $14 times two selects this veneer. The dispatch reads a 16-bit address in bank $80. |
| `80:F859` | `B6 B7 01` | encoded | `01:B7B6` | `80:F858` | 24-bit entry of the slot controller. |
| `80:D99D` | `C1 DB` | `80` | `80:DBC1` | `80:D99C` | Restricted player-weapon scan. |
| `80:D9A2` | `9F DB` | `80` | `80:DB9F` | `80:D9A1` | Ordinary player-weapon scan. |
| `04:A44B` | `C4 D8 02` | encoded | `02:D8C4` | `04:A44A` | Emitter allocation. |
| `04:A451` | `CA A4` | `04` | `04:A4CA` | `04:A450` | Resolve selected weapon and debit ammunition. |
| `04:A530` | `5A A5` | `04` | `04:A55A` | `04:A52F` | Energy-dependent offset selection. |
| `04:A610` | `F5 A7` | `04` | `04:A7F5` | `04:A60B` | Action 4 selects the charged throw. |
| `04:A7FA` | `00 B9` | `04` | `04:B900` | `04:A7F9` | Set player state. |
| `04:A251` | `6B A2` | `04` | `04:A26B` | `04:A24E` | Byte offset $00 in the program-bank table at $A251. Initialize throw. |
| `04:A253` | `8E A2` | `04` | `04:A28E` | `04:A24E` | Byte offset $02 in the program-bank table at $A251. Throw completion check. |
| `01:B7BB` | `C7 B7` | `01` | `01:B7C7` | `01:B7B8` | Byte offset $00 in the program-bank table at $B7BB. Initialize. |
| `01:B7BD` | `0F B8` | `01` | `01:B80F` | `01:B7B8` | Byte offset $02 in the program-bank table at $B7BB. Update. |
| `01:B7BF` | `7C B8` | `01` | `01:B87C` | `01:B7B8` | Byte offset $04 in the program-bank table at $B7BB. Split. |
| `01:B7C1` | `7C B8` | `01` | `01:B87C` | `01:B7B8` | Byte offset $06 in the program-bank table at $B7BB. Split on lethal hit. |
| `01:B7C3` | `7C B8` | `01` | `01:B87C` | `01:B7B8` | Byte offset $08 in the program-bank table at $B7BB. Split on surviving hit. |
| `01:B7C5` | `86 B8` | `01` | `01:B886` | `01:B7B8` | Byte offset $0A in the program-bank table at $B7BB. Release slot. |
| `01:B814` | `1A B8` | `01` | `01:B81A` | `01:B811` | Byte offset $00 in the program-bank table at $B814. Wait for release. |
| `01:B816` | `3C B8` | `01` | `01:B83C` | `01:B811` | Byte offset $02 in the program-bank table at $B814. Rise. |
| `01:B818` | `58 B8` | `01` | `01:B858` | `01:B811` | Byte offset $04 in the program-bank table at $B814. Hover. |
| `80:F7E0` | `80 F8` | `80` | `80:F880` | `80:DC03` | ID $1C at byte offset $38. |
| `80:F881` | `43 A2 01` | encoded | `01:A243` | `80:F880` | Ray child controller. |
| `01:A248` | `54 A2` | `01` | `01:A254` | `01:A245` | Byte offset $00 in the program-bank table at $A248. Initialize ray. |
| `01:A24A` | `CB A2` | `01` | `01:A2CB` | `01:A245` | Byte offset $02 in the program-bank table at $A248. Travel. |
| `01:A24C` | `E0 A2` | `01` | `01:A2E0` | `01:A245` | Byte offset $04 in the program-bank table at $A248. Impact. |
| `01:A24E` | `E0 A2` | `01` | `01:A2E0` | `01:A245` | Byte offset $06 in the program-bank table at $A248. Impact. |
| `01:A250` | `E0 A2` | `01` | `01:A2E0` | `01:A245` | Byte offset $08 in the program-bank table at $A248. Impact. |
| `01:A252` | `0A A3` | `01` | `01:A30A` | `01:A245` | Byte offset $0A in the program-bank table at $A248. Drain trail and release. |
| `01:B7E4` | `7C 8C 01` | encoded | `01:8C7C` | `01:B7E3` | Initial placement. |
| `01:B834` | `7C 8C 01` | encoded | `01:8C7C` | `01:B833` | Release placement. |
| `01:8C82` | `A4 8C 01` | encoded | `01:8CA4` | `01:8C81` | Sign the X offset. |
| `01:B841` | `C2 D7 02` | encoded | `02:D7C2` | `01:B840` | Accelerated rise. |
| `01:B8E6` | `C4 D8 02` | encoded | `02:D8C4` | `01:B8E5` | Ray allocation. |
| `01:B88D` | `33 D9 02` | encoded | `02:D933` | `01:B88C` | Emitter release. |
| `01:A32E` | `33 D9 02` | encoded | `02:D933` | `01:A32D` | Ray release. |
| `01:B867` | `E0 B8` | `01` | `01:B8E0` | `01:B866` | Attempt a child. |
| `01:B883` | `90 B8` | `01` | `01:B890` | `01:B882` | Call fragment builder. |
| `01:A2AB` | `31 A3` | `01` | `01:A331` | `01:A2AA` | Get trail reservation. |
| `01:A2C2` | `B7 A3` | `01` | `01:A3B7` | `01:A2C1` | Fill ring. |
| `01:A2C5` | `86 A3` | `01` | `01:A386` | `01:A2C4` | Create trail effects. |
| `01:A2DA` | `4B A3` | `01` | `01:A34B` | `01:A2D9` | Append sample. |
| `01:A322` | `69 A3` | `01` | `01:A369` | `01:A321` | Drain ring. |
| `01:B8A2` | `A8 D9 02` | encoded | `02:D9A8` | `01:B8A1` | Request one fragment in the separate effect pool. |
| `01:B8A6` | `A8 D9 02` | encoded | `02:D9A8` | `01:B8A5` | Request one fragment in the separate effect pool. |
| `01:B8AA` | `A8 D9 02` | encoded | `02:D9A8` | `01:B8A9` | Request one fragment in the separate effect pool. |
| `01:B8AE` | `A8 D9 02` | encoded | `02:D9A8` | `01:B8AD` | Request one fragment in the separate effect pool. |
| `01:B8C4` | `A8 D9 02` | encoded | `02:D9A8` | `01:B8C3` | Request one fragment in the separate effect pool. |
| `01:B8DB` | `A8 D9 02` | encoded | `02:D9A8` | `01:B8DA` | Request one fragment in the separate effect pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DBFF

Dispatch through $F7A8

```asm
; Source    M   X   Instruction       Interpretation
80:DBFF   8   8   LDA $0A           ; Use +$0A from the active slot in direct page. Eight-bit A and index registers select a word by doubling the local ID.
80:DC01   8   8   ASL A
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Index bank $80 words with the doubled byte. Index $14 selects the charged emitter, $1C selects a child ray.
```

### 80:F858

Veneer for local ID $14

```asm
; Source    M   X   Instruction       Interpretation
80:F858   8   8   JSL $01B7B6       ; Long call preserving the slot direct page.
80:F85C   8   8   RTS               ; The target returns long. Resume the pool caller with RTS.
```

### 80:D997

Player weapon scan gate

```asm
; Source    M   X   Instruction       Interpretation
80:D997   8   8   LDA $1F25         ; Nonzero $1F25 selects restricted processing.
80:D99A   8   8   BEQ $80:D9A1
80:D99C   8   8   JSR $DBC1         ; Call restricted scan.
80:D99F   8   8   BRA $80:D9A4
```

### 80:D9A1

Normal scan choice

```asm
; Source    M   X   Instruction       Interpretation
80:D9A1   8   8   JSR $DB9F         ; A clear gate calls the ordinary updater.
```

### 80:DB9F

Nine player-weapon slots

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; Start at $10D8.
80:DBA4  16   8   TCD               ; Set D and force 8-bit widths.
80:DBA5  16   8   SEP #$30
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE
80:DBAB   8   8   JSR $DBEF         ; Run occupied slots through the position backup.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; Gate can change within the scan.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Stride $40.
80:DBB9  16   8   CMP #$1318        ; Stop at $1318 exclusive.
80:DBBC  16   8   BCC $80:DBA4
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Restricted weapon updates

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC
80:DBCD   8   8   BPL $80:DBD4      ; Only negative status dispatches. A positive slot can be resubmitted.
80:DBCF   8   8   JSR $DBF9         ; Skip position backup.
80:DBD2   8   8   BRA $80:DBDC
```

### 80:DBD4

Restricted scan continuation

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Require +$0E bit 7 for resubmission.
80:DBD8   8   8   JSL $02D636
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Test the gate again.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040        ; Same stride and bound.
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 80:DBEF

Weapon dispatch preparation

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Save old integer X.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Save old integer Y.
80:DBF9  16   8   SEP #$20          ; Restricted entry joins here.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear bit 7 of +$0E, preserving the low participation bit.
```

### 04:A412

Player admission checks

```asm
; Source    M   X   Instruction       Interpretation
04:A412   8   8   LDA $35
04:A414   8   8   CMP $67           ; Compare current emitter count against the stored limit before refreshing it.
04:A416   8   8   BCS $04:A402
04:A418   8   8   LDA $33
04:A41A   8   8   LSR A
04:A41B   8   8   TAX
04:A41C   8   8   LDA $B380,X       ; Player selection $0A halves to five. $06:B385 supplies limit 1.
04:A41F   8   8   STA $67
04:A421   8   8   LDA $1F1E
04:A424   8   8   BNE $04:A402      ; Reject a pending request.
04:A426   8   8   LDA $33
04:A428   8   8   BEQ $04:A43B
04:A42A   8   8   CMP #$12
04:A42C   8   8   BEQ $04:A43B
04:A42E   8   8   LDA $A5
04:A430   8   8   BIT #$04
04:A432   8   8   BNE $04:A402      ; For this special weapon reject bit 2 of +$A5.
04:A434   8   8   LDA $7D
04:A436   8   8   BEQ $04:A43B      ; Zero +$7D permits allocation.
04:A438   8   8   JMP $A4C5
```

### 04:A43B

Pre-allocation special case

```asm
; Source    M   X   Instruction       Interpretation
04:A43B   8   8   LDA $59
04:A43D   8   8   CMP #$20
04:A43F   8   8   BNE $04:A44A      ; Ordinary charged request 4 continues to the allocator. Value $20 uses a different action.
04:A441   8   8   STZ $59
04:A443   8   8   LDA #$08
04:A445   8   8   STA $B8
04:A447   8   8   JMP $A4C5
```

### 04:A44A

Request player weapon record

```asm
; Source    M   X   Instruction       Interpretation
04:A44A   8   8   JSL $02D8C4       ; The allocator returns with X 16-bit. It sets Z for a free slot.
```

### 04:A44E

Select, reserve and publish the charged request

```asm
; Source    M   X   Instruction       Interpretation
04:A44E   8  16   BNE $04:A4C5      ; Failure skips selection and the energy debit.
04:A450   8  16   JSR $A4CA         ; Return local ID in A, slot pointer in X.
04:A453   8  16   BEQ $04:A4C5      ; Reject zero.
04:A455   8  16   INC A
04:A456   8  16   STA $1F1E         ; Store ID plus one, $15 for the charged orb.
04:A459   8  16   JSR $B829         ; Shared request service restores 16-bit X.
04:A45C   8  16   BIT $87
04:A45E   8  16   BVC $04:A470
04:A460   8  16   LDA #$40
04:A462   8  16   TRB $87
04:A464   8  16   LDA $33
04:A466   8  16   CMP #$12
04:A468   8  16   BEQ $04:A470
04:A46A   8  16   LDA #$03
04:A46C   8  16   JSL $01802B
04:A470   8  16   LDA $3D
04:A472   8  16   BNE $04:A4C5      ; A nonzero +$3D bypasses the claim.
04:A474   8  16   INC $35           ; Increment player count $0A0D.
04:A476   8  16   INC $0000,X       ; Claim the slot.
04:A479   8  16   STZ $0018,X
04:A47C   8  16   LDA $59
04:A47E   8  16   BEQ $04:A485
04:A480   8  16   LDA $A9
04:A482   8  16   STA $0018,X
04:A485   8  16   LDY #$0000
04:A488   8  16   LDA $33
04:A48A   8  16   BNE $04:A48E
04:A48C   8  16   LDY $B6
04:A48E   8  16   TYA
04:A48F   8  16   STA $000B,X       ; Store subtype zero for this special weapon.
04:A492   8  16   LDA $1F1E
04:A495   8  16   AND #$FF
04:A497   8  16   TAY
04:A498   8  16   LDA $B3DB,Y       ; $06:B3DB + $15 = $06:B3F0 selects action 4.
04:A49B   8  16   BEQ $04:A4C5
04:A49D   8  16   CMP #$02
04:A49F   8  16   BCC $04:A4A5
04:A4A1   8  16   STA $B8           ; Pass the action to player +$B8.
04:A4A3   8  16   BRA $04:A4C5
```

### 04:A4C5

End admission

```asm
; Source    M   X   Instruction       Interpretation
04:A4C5   8  16   SEP #$10          ; Restore 8-bit indexes and clear the charge request.
04:A4C7   8   8   STZ $59
04:A4C9   8   8   RTS
```

### 04:A4CA

Preselection gate

```asm
; Source    M   X   Instruction       Interpretation
04:A4CA   8  16   LDA $59
04:A4CC   8  16   BEQ $04:A4F7
04:A4CE   8  16   CMP #$01
04:A4D0   8  16   BEQ $04:A4F7
04:A4D2   8  16   LDA $33           ; Nonzero weapon and charge above 1 enter the special checks.
04:A4D4   8  16   BEQ $04:A4F7
04:A4D6   8  16   CMP #$04
04:A4D8   8  16   BEQ $04:A4F0
04:A4DA   8  16   CMP #$10
04:A4DC   8  16   BEQ $04:A4F0
04:A4DE   8  16   CMP #$06
04:A4E0   8  16   BEQ $04:A4F3
04:A4E2   8  16   CMP #$12
04:A4E4   8  16   BEQ $04:A4F3
04:A4E6   8  16   LDA $35
04:A4E8   8  16   BNE $04:A4F0      ; For selection $0A reject an outstanding emitter.
04:A4EA   8  16   LDA $7D
04:A4EC   8  16   ORA $AA
04:A4EE   8  16   BEQ $04:A4F7      ; Also require +$7D and +$AA both zero.
04:A4F0   8  16   LDA #$00          ; Zero return aborts this request.
04:A4F2   8  16   RTS
```

### 04:A4F3

Resolve the special-weapon table index

```asm
; Source    M   X   Instruction       Interpretation
04:A4F3   8  16   LDA $3C
04:A4F5   8  16   BNE $04:A4F0
04:A4F7   8  16   TXY               ; Keep slot address in Y.
04:A4F8   8  16   LDA $B6
04:A4FA   8  16   ASL A
04:A4FB   8  16   ASL A
04:A4FC   8  16   STA $0006
04:A4FF   8  16   LDA $59
04:A501   8  16   LSR A
04:A502   8  16   CLC
04:A503   8  16   ADC $0006
04:A506   8  16   TAX
04:A507   8  16   LDA $B336,X
04:A50A   8  16   STA $000A,Y       ; Store provisional ID.
04:A50D   8  16   BNE $04:A51C
04:A50F   8  16   LDA $55
04:A511   8  16   BEQ $04:A51C
04:A513   8  16   LDA $63
04:A515   8  16   BNE $04:A51C
04:A517   8  16   LDA #$06
04:A519   8  16   STA $000A,Y
04:A51C   8  16   LDA #$00
04:A51E   8  16   STA $0012,Y
04:A521   8  16   LDA $33
04:A523   8  16   BEQ $04:A54A
04:A525   8  16   SEP #$20
04:A527   8  16   LDA $AC
04:A529   8  16   BIT #$08
04:A52B   8  16   BNE $04:A534      ; Bit 3 of +$AC bypasses normal charging. This review follows the ordinary debit path.
04:A52D   8  16   LDA $59
04:A52F   8  16   JSR $A55A         ; Pass +$59 as charge.
04:A532   8  16   BCS $04:A553      ; Insufficient starting energy returns carry set and Z set.
04:A534   8  16   LDA $33
04:A536   8  16   CMP #$12
04:A538   8  16   BEQ $04:A54A
04:A53A   8  16   LDA $33
04:A53C   8  16   LSR A
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004         ; Add the row offset to selection divided by two.
04:A541   8  16   TAX
04:A542   8  16   LDA $B38B,X       ; $06:B38B + 5 + 11 reads $14. With offset zero it reads the ordinary $0B.
04:A545   8  16   BMI $04:A553
04:A547   8  16   STA $000A,Y       ; Write the actual weapon ID.
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y
04:A54F   8  16   LDA $000A,Y
04:A552   8  16   TYX               ; Return the reserved pointer to X.
04:A553   8  16   SEP #$20
04:A555   8  16   RTS
```

### 04:A55A

Two energy debits and charged row index

```asm
; Source    M   X   Instruction       Interpretation
04:A55A   8  16   PHY               ; Preserve slot pointer and caller widths.
04:A55B   8  16   PHP
04:A55C   8  16   REP #$20
04:A55E  16  16   SEP #$10
04:A560  16   8   AND #$00FF
04:A563  16   8   STA $0006
04:A566  16   8   LDX $0A0B         ; Weapon selector $0A indexes words directly.
04:A569  16   8   BEQ $04:A5D0
04:A56B  16   8   LDA $B352,X       ; $06:B35C supplies 256 units.
04:A56E  16   8   STA $0002
04:A571  16   8   LDA $1FD1
04:A574  16   8   AND #$0005
04:A577  16   8   CMP #$0005
04:A57A  16   8   BNE $04:A57F
04:A57C  16   8   LSR $0002         ; Halve base cost when both $1FD1 bits 0 and 2 are set.
04:A57F  16   8   LDA $1FB9,X
04:A582  16   8   AND #$3FFF
04:A585  16   8   BEQ $04:A5D4      ; Reject zero masked energy.
04:A587  16   8   SEC
04:A588  16   8   SBC $0002
04:A58B  16   8   BPL $04:A590
04:A58D  16   8   LDA #$0000        ; Clamp negative remainder to zero.
04:A590  16   8   ORA #$C000
04:A593  16   8   STA $1FB9,X
04:A596  16   8   STZ $0004         ; Initialize row offset zero.
04:A599  16   8   LDA $0006
04:A59C  16   8   AND #$00FF
04:A59F  16   8   CMP #$0004
04:A5A2  16   8   BNE $04:A5D0      ; Only charge value 4 pays the additional cost.
04:A5A4  16   8   LDA $B368,X       ; $06:B372 supplies 384 extra units.
04:A5A7  16   8   STA $0002
04:A5AA  16   8   LDA $1FD1
04:A5AD  16   8   BIT #$0001
04:A5B0  16   8   BEQ $04:A5B5
04:A5B2  16   8   LSR $0002         ; Halve extra cost when bit 0 is set.
04:A5B5  16   8   LDA $1FB9,X
04:A5B8  16   8   AND #$3FFF
04:A5BB  16   8   SEC
04:A5BC  16   8   SBC $0002
04:A5BF  16   8   BPL $04:A5C4
04:A5C1  16   8   LDA #$0000
04:A5C4  16   8   ORA #$C000        ; Preserve the high marker bits by setting both again.
04:A5C7  16   8   STA $1FB9,X
04:A5CA  16   8   LDA #$000B
04:A5CD  16   8   STA $0004         ; Select the second eleven-byte ID row.
04:A5D0  16   8   PLP               ; Restore caller widths.
```

### 04:A5D1

Energy success

```asm
; Source    M   X   Instruction       Interpretation
04:A5D1   8  16   PLY               ; Restore the weapon pointer and clear carry.
04:A5D2   8  16   CLC
04:A5D3   8  16   RTS
```

### 04:A5D4

Energy failure restore

```asm
; Source    M   X   Instruction       Interpretation
04:A5D4  16   8   PLP               ; Restore saved status.
```

### 04:A5D5

Energy failure

```asm
; Source    M   X   Instruction       Interpretation
04:A5D5   8  16   PLY               ; Restore Y, force carry and Z set.
04:A5D6   8  16   SEP #$03
04:A5D8   8  16   RTS
```

### 04:A600

Pending action test

```asm
; Source    M   X   Instruction       Interpretation
04:A600   8   8   LDA $B8           ; Return immediately when the request is zero.
04:A602   8   8   BNE $04:A605
04:A604   8   8   RTS
```

### 04:A605

Use the pending action

```asm
; Source    M   X   Instruction       Interpretation
04:A605   8   8   SEC
04:A606   8   8   SBC #$02          ; Subtract two from the action. Action 4 selects offset 2.
04:A608   8   8   TAX
04:A609   8   8   STZ $B8           ; Consume it before dispatch.
04:A60B   8   8   JMP ($A60E,X)
```

### 04:A7F5

Choose the throw state

```asm
; Source    M   X   Instruction       Interpretation
04:A7F5   8   8   SEP #$30
04:A7F7   8   8   LDA #$70          ; Pass $70 for the charged throw.
04:A7F9   8   8   JSR $B900
04:A7FC   8   8   RTS
```

### 04:B900

Write player action

```asm
; Source    M   X   Instruction       Interpretation
04:B900   8   8   STA $02           ; Set player +$02 and clear +$03.
04:B902   8   8   STZ $03
04:B904   8   8   RTS
```

### 04:A246

Throw substep dispatch

```asm
; Source    M   X   Instruction       Interpretation
04:A246   8   8   LDA $33
04:A248   8   8   CMP #$0A          ; Require player weapon selector $0A.
04:A24A   8   8   BNE $04:A292
04:A24C   8   8   LDX $03
04:A24E   8   8   JMP ($A251,X)     ; Use the raw throw substep.
```

### 04:A26B

Choose cast by footing

```asm
; Source    M   X   Instruction       Interpretation
04:A26B   8   8   JSR $A68A
04:A26E   8   8   STZ $64
04:A270   8   8   INC $03           ; Advance the substep twice.
04:A272   8   8   INC $03
04:A274   8   8   LDA $5E
04:A276   8   8   BIT #$04
04:A278   8   8   BNE $04:A27E      ; Bit 2 of +$5E selects grounded selector $23.
04:A27A   8   8   LDA #$24          ; Otherwise use $24.
04:A27C   8   8   BRA $04:A280
```

### 04:A27E

Activate cast

```asm
; Source    M   X   Instruction       Interpretation
04:A27E   8   8   LDA #$23
04:A280   8   8   JSR $B8F4         ; Both selectors enter the same script service.
04:A283   8   8   LDA $0F
04:A285   8   8   BIT #$20          ; Bit 5 is a separate substep condition. The orb watches bit 6.
04:A287   8   8   BEQ $04:A28E
04:A289   8   8   INC $03
04:A28B   8   8   INC $03
04:A28D   8   8   RTS
```

### 04:A28E

Wait for player script completion

```asm
; Source    M   X   Instruction       Interpretation
04:A28E   8   8   LDA $0F
04:A290   8   8   BPL $04:A2A1      ; Bit 7 ends the throw script.
04:A292   8   8   LDA $5E
04:A294   8   8   BIT #$04
04:A296   8   8   BNE $04:A29E      ; Choose the grounded return path if appropriate.
04:A298   8   8   JSR $A75B
04:A29B   8   8   JMP $B8FB
```

### 04:A29E

Grounded throw return

```asm
; Source    M   X   Instruction       Interpretation
04:A29E   8   8   JSR $A6EA         ; Restore the grounded action.
04:A2A1   8   8   JMP $B8FB
```

### 01:B7B6

Emitter mode dispatch

```asm
; Source    M   X   Instruction       Interpretation
01:B7B6   8   8   LDX $01           ; Read +$01 as a raw even offset.
01:B7B8   8   8   JMP ($B7BB,X)     ; Six program-bank words. Three entries share a split handler.
```

### 01:B7C7

Initialize the charged orb

```asm
; Source    M   X   Instruction       Interpretation
01:B7C7   8   8   LDA #$02
01:B7C9   8   8   STA $01           ; Enter mode 2.
01:B7CB   8   8   INC $0A55         ; Increment shared $0A55.
01:B7CE   8   8   LDA #$FF
01:B7D0   8   8   STA $10
01:B7D2   8   8   STA $27
01:B7D4   8   8   STZ $18
01:B7D6   8   8   STZ $12
01:B7D8   8   8   STZ $30
01:B7DA   8   8   LDA $09E9
01:B7DD   8   8   AND #$70
01:B7DF   8   8   ORA #$06          ; Preserve player flag bits 4..6 and add $06.
01:B7E1   8   8   STA $11
01:B7E3   8   8   JSL $018C7C       ; Set initial hand position.
01:B7E7   8   8   STZ $1F
01:B7E9   8   8   LDA #$20
01:B7EB   8   8   STA $1E           ; Vertical deceleration 32. Horizontal acceleration is zero.
01:B7ED   8   8   STZ $3D           ; Start direction cursor at zero.
01:B7EF   8   8   REP #$20
01:B7F1  16   8   STZ $1A
01:B7F3  16   8   LDA #$0300
01:B7F6  16   8   STA $1C           ; Initial vertical velocity +768 subpixels in upward-positive convention.
01:B7F8  16   8   LDA #$BAC6
01:B7FB  16   8   STA $20           ; $06:BAC6 is centered with half-extents 16 and 8.
01:B7FD  16   8   LDA #$E2DC
01:B800  16   8   STA $31           ; Install $E2DC at +$31.
01:B802  16   8   SEP #$20
01:B804   8   8   LDA #$0D
01:B806   8   8   STA $16
01:B808   8   8   LDA #$00
01:B80A   8   8   JSL $04B967       ; Select animation 0.
01:B80E   8   8   RTL
```

### 01:B80F

Active emitter step

```asm
; Source    M   X   Instruction       Interpretation
01:B80F   8   8   LDX $02           ; Index by +$02, initially zero in a cleared slot.
01:B811   8   8   JMP ($B814,X)
```

### 01:B81A

Cancel an interrupted cast

```asm
; Source    M   X   Instruction       Interpretation
01:B81A   8   8   LDA $09DA
01:B81D   8   8   CMP #$70          ; Require player state $70 only while waiting.
01:B81F   8   8   BEQ $01:B828
01:B821   8   8   LDA #$0A
01:B823   8   8   STA $01           ; Schedule direct retirement without split effects.
01:B825   8   8   STZ $02
01:B827   8   8   RTL
```

### 01:B828

Release on the player marker

```asm
; Source    M   X   Instruction       Interpretation
01:B828   8   8   LDA $09E7
01:B82B   8   8   BIT #$40
01:B82D   8   8   BEQ $01:B83B      ; Wait while player +$0F bit 6 is clear.
01:B82F   8   8   INC $02           ; Advance the step by two.
01:B831   8   8   INC $02
01:B833   8   8   JSL $018C7C       ; Resample player position on release.
01:B837   8   8   LDA #$01
01:B839   8   8   STA $0E           ; Keep low participation bit 1. Motion starts next update.
01:B83B   8   8   RTL
```

### 01:8C7C

Compute release position

```asm
; Source    M   X   Instruction       Interpretation
01:8C7C   8   8   REP #$20
01:8C7E  16   8   LDA #$0002
01:8C81  16   8   JSL $018CA4       ; Sign the two-pixel X offset using emitter flags.
01:8C85  16   8   CLC
01:8C86  16   8   ADC $09DD
01:8C89  16   8   STA $05           ; Write integer X only.
01:8C8B  16   8   LDA $1FD1
01:8C8E  16   8   BIT #$0002        ; Equipment bit 1 distinguishes X3 arms.
01:8C91  16   8   BNE $01:8C98
01:8C93  16   8   LDA #$FFDC        ; Normal offset -36.
01:8C96  16   8   BRA $01:8C9B
```

### 01:8C98

Finish release position

```asm
; Source    M   X   Instruction       Interpretation
01:8C98  16   8   LDA #$FFD4        ; Arm offset -44.
01:8C9B  16   8   CLC
01:8C9C  16   8   ADC $09E0
01:8C9F  16   8   STA $08           ; Write integer Y only.
01:8CA1  16   8   SEP #$20
01:8CA3   8   8   RTL
```

### 01:8CA4

Mirror horizontal offset

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4  16   8   PHP
01:8CA5  16   8   REP #$20
01:8CA7  16   8   BIT $10           ; 16-bit BIT $10 reads V from +$11 bit 6.
01:8CA9  16   8   BVC $01:8CB1
01:8CAB  16   8   EOR #$FFFF        ; Set bit means negate to -2.
01:8CAE  16   8   INC A
01:8CAF  16   8   PLP
```

### 01:8CB0

Return mirrored offset

```asm
; Source    M   X   Instruction       Interpretation
01:8CB0  16   8   RTL               ; Return with caller widths.
```

### 01:8CB1

Keep positive offset

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16   8   PLP               ; Restore saved flags with A still +2.
```

### 01:8CB2

Return positive offset

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2  16   8   RTL               ; Return with caller widths.
```

### 01:B83C

Integrate ascent

```asm
; Source    M   X   Instruction       Interpretation
01:B83C   8   8   JSL $04B94A
01:B840   8   8   JSL $02D7C2       ; Subtract acceleration before integrating velocity.
01:B844   8   8   LDA $1C
01:B846   8   8   ORA $1D
01:B848   8   8   BNE $01:B856      ; Only exact zero enters hover.
01:B84A   8   8   INC $02
01:B84C   8   8   INC $02
01:B84E   8   8   STZ $37           ; Reset hover timer at the apex.
01:B850   8   8   LDA #$01
01:B852   8   8   JSL $04B967       ; Select animation 1.
01:B856   8   8   BRA $01:B86D
```

### 02:D7C2

Signed acceleration before motion

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF
02:D7CB  16   8   BIT #$0080        ; Sign-extend vertical acceleration byte.
02:D7CE  16   8   BEQ $02:D7D3
02:D7D0  16   8   ORA #$FF00
02:D7D3  16   8   SBC $1C
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; Store old vertical velocity minus acceleration.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF
02:D7E1  16   8   BIT #$0080        ; Repeat for horizontal acceleration.
02:D7E4  16   8   BEQ $02:D7E9
02:D7E6  16   8   ORA #$FF00
02:D7E9  16   8   SBC $1A
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A
02:D7F1  16   8   BRA $02:D78F      ; Join the integration path with P already saved.
```

### 02:D78F

Integrate the fractional and integer components

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Add signed horizontal velocity to X fraction and low integer byte.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Propagate the carry into high X.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract upward velocity from screen Y.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; Propagate the borrow into high Y.
02:D7C0   8   8   PLP               ; Restore status saved in the acceleration helper.
```

### 02:D7C1

Motion return

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Return with original 8-bit widths.
```

### 01:B858

Hover lifetime

```asm
; Source    M   X   Instruction       Interpretation
01:B858   8   8   INC $37           ; Preincrement hover count.
01:B85A   8   8   LDA $37
01:B85C   8   8   CMP #$B4
01:B85E   8   8   BCC $01:B862      ; Only counts below 180 can fire.
01:B860   8   8   BRA $01:B87C      ; At 180 jump directly to split.
```

### 01:B862

Fire cadence and participation check

```asm
; Source    M   X   Instruction       Interpretation
01:B862   8   8   AND #$07
01:B864   8   8   BNE $01:B869      ; Attempt a ray on multiples of eight from 8 to 176.
01:B866   8   8   JSR $B8E0
01:B869   8   8   JSL $04B94A       ; Advance the hover script even on allocation failure.
01:B86D   8   8   SEP #$20
01:B86F   8   8   LDA $0E           ; Rise and hover both check the previous submission result here.
01:B871   8   8   BNE $01:B878
01:B873   8   8   LDA #$0A
01:B875   8   8   STA $01           ; Zero schedules retirement without splitting.
01:B877   8   8   RTL
```

### 01:B878

Submit the orb

```asm
; Source    M   X   Instruction       Interpretation
01:B878   8   8   JML $02D636       ; The shared service can clear +$0E outside the camera margin.
```

### 01:B87C

Split on expiry or impact

```asm
; Source    M   X   Instruction       Interpretation
01:B87C   8   8   SEP #$20
01:B87E   8   8   LDA #$0A
01:B880   8   8   STA $01           ; Schedule mode $0A before requesting effects.
01:B882   8   8   JSR $B890         ; Request fragments, then return without freeing the slot.
01:B885   8   8   RTL
```

### 01:B886

Release emitter counts

```asm
; Source    M   X   Instruction       Interpretation
01:B886   8   8   DEC $0A0D         ; Decrement player +$35.
01:B889   8   8   DEC $0A55         ; Balance the shared count increment from initialization.
01:B88C   8   8   JML $02D933       ; Release slot words.
```

### 02:D933

Weapon slot release

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear words at +$00, +$02, +$0E and +$2C. Position and fraction bytes remain untouched.
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E
02:D93B  16   8   STZ $2C
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 01:B890

Six fragment allocation attempts

```asm
; Source    M   X   Instruction       Interpretation
01:B890   8   8   PHP
01:B891   8   8   SEP #$20
01:B893   8   8   REP #$10
01:B895   8  16   LDA $12
01:B897   8  16   STA $0000         ; Pass the emitter submission index in scratch byte zero.
01:B89A   8  16   LDA #$00
01:B89C   8  16   STA $0001
01:B89F   8  16   LDA #$08          ; Load subtype 8 once for the four centered calls. A successful call returns the subtype.
01:B8A1   8  16   JSL $02D9A8
01:B8A5   8  16   JSL $02D9A8
01:B8A9   8  16   JSL $02D9A8
01:B8AD   8  16   JSL $02D9A8
01:B8B1   8  16   LDA #$C0
01:B8B3   8  16   TRB $11           ; Clear flag bits 6 and 7.
01:B8B5   8  16   REP #$20
01:B8B7  16  16   LDA $05
01:B8B9  16  16   SEC
01:B8BA  16  16   SBC #$0008
01:B8BD  16  16   STA $05           ; First cap at X minus eight.
01:B8BF  16  16   SEP #$20
01:B8C1   8  16   LDA #$07
01:B8C3   8  16   JSL $02D9A8       ; Request subtype 7.
01:B8C7   8  16   LDA #$C0
01:B8C9   8  16   STA $0001         ; Flip both high orientation bits for the other cap.
01:B8CC   8  16   REP #$20
01:B8CE  16  16   LDA $05
01:B8D0  16  16   CLC
01:B8D1  16  16   ADC #$0010
01:B8D4  16  16   STA $05           ; Advance by 16 to the other side, leaving X eight pixels right of the initial center.
01:B8D6  16  16   SEP #$20
01:B8D8   8  16   LDA #$07
01:B8DA   8  16   JSL $02D9A8       ; Request the second cap.
01:B8DE   8  16   PLP
```

### 01:B8DF

Return after the split

```asm
; Source    M   X   Instruction       Interpretation
01:B8DF   8   8   RTS               ; Slot remains claimed until the release update.
```

### 02:D9A8

Fragment allocation service

```asm
; Source    M   X   Instruction       Interpretation
02:D9A8   8  16   PHP
02:D9A9   8  16   SEP #$20
02:D9AB   8  16   REP #$10
02:D9AD   8  16   STA $0002         ; Save requested subtype in scratch.
02:D9B0   8  16   LDA #$37
02:D9B2   8  16   STA $0003         ; Use effect ID $37.
02:D9B5   8  16   JSL $02D859       ; Allocate a $20-byte effect record from the separate forty-slot pool at $1818.
02:D9B9   8  16   BNE $02:DA18      ; Failure exits with carry set. The emitter ignores it.
02:D9BB   8  16   INC $0A82         ; Increment $0A82 on success.
02:D9BE   8  16   BRA $02:D9D3
```

### 02:D9D3

Initialize the fragment

```asm
; Source    M   X   Instruction       Interpretation
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X       ; Claim the slot.
02:D9D8   8  16   LDA $16
02:D9DA   8  16   STA $0016,X
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X
02:D9E2   8  16   LDA $0000
02:D9E5   8  16   STA $0012,X
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X       ; Save subtype.
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0
02:D9F9   8  16   EOR $11           ; XOR the orientation mask with parent flags.
02:D9FB   8  16   STA $0011,X
02:D9FE   8  16   REP #$20
02:DA00  16  16   STZ $000C
02:DA03  16  16   LDA $05
02:DA05  16  16   STA $0005,X       ; Copy adjusted integer X.
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002         ; Return subtype in A.
02:DA12   8  16   STX $0002         ; Return the slot address in scratch.
02:DA15   8  16   PLP
```

### 02:DA16

Successful fragment allocation

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8  16   CLC               ; Return carry clear.
02:DA17   8  16   RTL
```

### 02:DA18

Failed fragment allocation

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; Restore the status saved on entry.
```

### 02:DA19

Failure return

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8  16   SEC               ; Return carry set.
02:DA1A   8  16   RTL
```

### 01:B8E0

Request one $1C child ray

```asm
; Source    M   X   Instruction       Interpretation
01:B8E0   8   8   PHP
01:B8E1   8   8   SEP #$20
01:B8E3   8   8   REP #$10
01:B8E5   8  16   JSL $02D8C4       ; Use the player-weapon allocator again.
01:B8E9   8  16   BNE $01:B913      ; No slot means no direction advance or queuing.
01:B8EB   8  16   LDA #$1C
01:B8ED   8  16   STA $000A,X       ; Set child ID $1C.
01:B8F0   8  16   INC $0000,X
01:B8F3   8  16   STZ $0001,X       ; Initialize child mode zero.
01:B8F6   8  16   LDA $11
01:B8F8   8  16   STA $0011,X       ; Copy flags.
01:B8FB   8  16   LDA $3D
01:B8FD   8  16   INC A             ; Increment the cursor before passing it to the child.
01:B8FE   8  16   AND #$0F
01:B900   8  16   STA $3D           ; Keep the low nibble.
01:B902   8  16   ORA #$80
01:B904   8  16   STA $000B,X       ; Set bit 7 to signal the charged pattern.
01:B907   8  16   REP #$20
01:B909  16  16   LDA $05
01:B90B  16  16   STA $0005,X       ; Copy integer X.
01:B90E  16  16   LDA $08
01:B910  16  16   STA $0008,X       ; Copy integer Y. No parent pointer is installed.
01:B913  16  16   PLP
```

### 01:B914

Return after ray request

```asm
; Source    M   X   Instruction       Interpretation
01:B914   8   8   RTS               ; Restore the caller's 8-bit register widths via the preceding PLP.
```

### 02:D8C4

First-free player-weapon record

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8  16   REP #$30
02:D8C6  16  16   LDX #$10D8        ; Search from $10D8.
02:D8C9  16  16   LDA $0000,X
02:D8CC  16  16   BEQ $02:D8C1      ; A zero word at the slot base indicates success.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Add $40.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; End at $1318 exclusive.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Return A = 1 and Z clear on exhaustion.
02:D8DD   8  16   RTL
```

### 02:D8C1

Player-weapon allocation success

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and switch A to eight bits. X remains a 16-bit slot address.
02:D8C3   8  16   RTL
```

### 80:F880

Ray child veneer

```asm
; Source    M   X   Instruction       Interpretation
80:F880   8   8   JSL $01A243       ; Same weapon pool, local ID $1C.
80:F884   8   8   RTS
```

### 01:A243

Ray mode dispatch

```asm
; Source    M   X   Instruction       Interpretation
01:A243   8   8   LDX $01           ; The charged and ordinary emitters use the same child controller.
01:A245   8   8   JMP ($A248,X)
```

### 01:A254

Select the direction source

```asm
; Source    M   X   Instruction       Interpretation
01:A254   8   8   INC $01           ; Advance initial mode to 2.
01:A256   8   8   INC $01
01:A258   8   8   STZ $02
01:A25A   8   8   LDA #$FF
01:A25C   8   8   STA $10
01:A25E   8   8   STZ $18
01:A260   8   8   STZ $12
01:A262   8   8   STZ $30
01:A264   8   8   LDA $0B
01:A266   8   8   BMI $01:A277      ; Bit 7 of the subtype selects the charged direction table.
01:A268   8   8   TAX
01:A269   8   8   LDA $B9C8,X       ; Only the ordinary pattern uses $06:B9C8.
01:A26C   8   8   BIT $11
01:A26E   8   8   BVS $01:A275
01:A270   8   8   CLC
01:A271   8   8   ADC #$10          ; Ordinary left-facing direction is rotated by 16 sectors.
01:A273   8   8   AND #$1F
01:A275   8   8   BRA $01:A27D
```

### 01:A277

Initialize the charged direction and trail ring

```asm
; Source    M   X   Instruction       Interpretation
01:A277   8   8   AND #$7F          ; Strip the charged marker.
01:A279   8   8   TAX
01:A27A   8   8   LDA $B9D0,X       ; Load an absolute direction from $06:B9D0. The first success uses index 1 and direction $14.
01:A27D   8   8   ASL A             ; Both paths multiply the direction by four.
01:A27E   8   8   ASL A
01:A27F   8   8   TAX
01:A280   8   8   REP #$20
01:A282  16   8   LDA $06E18E,X     ; Read X from the first signed component.
01:A286  16   8   ASL A
01:A287  16   8   ASL A
01:A288  16   8   ASL A
01:A289  16   8   STA $1A           ; Three shifts multiply it by eight.
01:A28B  16   8   LDA $06E190,X
01:A28F  16   8   ASL A
01:A290  16   8   ASL A
01:A291  16   8   ASL A
01:A292  16   8   STA $1C           ; Store the second component times eight in upward-positive convention.
01:A294  16   8   LDA #$B9C4
01:A297  16   8   STA $20           ; Collision descriptor $06:B9C4 has half-extents 8 and 8.
01:A299  16   8   LDA #$E2DC
01:A29C  16   8   STA $31
01:A29E  16   8   SEP #$20
01:A2A0   8   8   LDA #$0D
01:A2A2   8   8   STA $16
01:A2A4   8   8   LDA #$03
01:A2A6   8   8   JSL $04B967
01:A2AA   8   8   JSR $A331         ; Reserve a trail ring.
01:A2AD   8   8   STA $38           ; Remember the reservation mask.
01:A2AF   8   8   STZ $3D
01:A2B1   8   8   STZ $3E
01:A2B3   8   8   REP #$20
01:A2B5  16   8   TYA
01:A2B6  16   8   AND #$00FF
01:A2B9  16   8   XBA
01:A2BA  16   8   LSR A
01:A2BB  16   8   CLC
01:A2BC  16   8   ADC #$B800
01:A2BF  16   8   STA $39           ; Store $B800 + 128 times the ring index.
01:A2C1  16   8   JSR $A3B7         ; Initialize the ring and restore 8-bit A and indexes.
```

### 01:A2C4

Create trail effects and submit

```asm
; Source    M   X   Instruction       Interpretation
01:A2C4   8   8   JSR $A386         ; Attempt two effects independently of the weapon slot.
01:A2C7   8   8   JML $02D636       ; Submit the ray.
```

### 01:A2CB

Ray travel

```asm
; Source    M   X   Instruction       Interpretation
01:A2CB   8   8   LDA $0E
01:A2CD   8   8   BEQ $01:A2D5      ; If participation is clear skip movement and enter retirement.
01:A2CF   8   8   JSL $02D78E       ; Integrate signed velocity. There is no local terrain test.
01:A2D3   8   8   BRA $01:A2D9
```

### 01:A2D5

Travel tail

```asm
; Source    M   X   Instruction       Interpretation
01:A2D5   8   8   LDA #$0A
01:A2D7   8   8   STA $01           ; Missing participation schedules mode $0A.
01:A2D9   8   8   JSR $A34B         ; Both paths append an integer sample.
01:A2DC   8   8   JML $02D636       ; Submit after writing.
```

### 01:A2E0

Start ray impact

```asm
; Source    M   X   Instruction       Interpretation
01:A2E0   8   8   SEP #$20
01:A2E2   8   8   LDA $02
01:A2E4   8   8   BNE $01:A2F5      ; Nonzero step skips initialization.
01:A2E6   8   8   INC $02
01:A2E8   8   8   LDA #$06
01:A2EA   8   8   JSL $04B967       ; Select script 6 once.
01:A2EE   8   8   JSR $A369         ; Immediately append an invalid sample.
01:A2F1   8   8   JML $02D636
```

### 01:A2F5

Ray impact follow-up

```asm
; Source    M   X   Instruction       Interpretation
01:A2F5   8   8   JSL $04B94A
01:A2F9   8   8   LDA $0F
01:A2FB   8   8   BPL $01:A303      ; Wait for animation bit 7.
01:A2FD   8   8   LDA #$0A
01:A2FF   8   8   STA $01           ; Enter retirement and clear step.
01:A301   8   8   STZ $02
01:A303   8   8   JSR $A369         ; Invalidate another sample.
01:A306   8   8   JML $02D636
```

### 01:A30A

Retirement step dispatch

```asm
; Source    M   X   Instruction       Interpretation
01:A30A   8   8   LDA $02
01:A30C   8   8   BEQ $01:A314      ; Zero initializes the delay.
01:A30E   8   8   CMP #$02
01:A310   8   8   BNE $01:A31D
01:A312   8   8   BRA $01:A32D      ; Step 2 releases the slot.
```

### 01:A314

Initialize trail drain

```asm
; Source    M   X   Instruction       Interpretation
01:A314   8   8   INC $02
01:A316   8   8   INC $30           ; Increment the local hit marker.
01:A318   8   8   LDA #$08
01:A31A   8   8   STA $37           ; Delay eight.
01:A31C   8   8   RTL
```

### 01:A31D

Drain ring

```asm
; Source    M   X   Instruction       Interpretation
01:A31D   8   8   DEC $37
01:A31F   8   8   BEQ $01:A325      ; On the eighth decrement release the reservation.
01:A321   8   8   JSR $A369         ; Write invalid coordinates on the preceding seven decrements.
01:A324   8   8   RTL
```

### 01:A325

Release trail ring

```asm
; Source    M   X   Instruction       Interpretation
01:A325   8   8   INC $02           ; Set the final step.
01:A327   8   8   LDA $38
01:A329   8   8   TRB $1F64         ; TRB clears this ray's saved bit from $1F64.
01:A32C   8   8   RTL
```

### 01:A32D

Release ray slot

```asm
; Source    M   X   Instruction       Interpretation
01:A32D   8   8   JML $02D933       ; Clear the record one update after releasing the reservation.
```

### 01:A331

Find a ring index

```asm
; Source    M   X   Instruction       Interpretation
01:A331   8   8   LDA #$01
01:A333   8   8   STA $0000
01:A336   8   8   LDY #$00
01:A338   8   8   LDA $1F64         ; Read the mask of reserved rings.
01:A33B   8   8   LSR A
01:A33C   8   8   BCC $01:A344      ; Carry clear indicates the first available bit.
01:A33E   8   8   ASL $0000         ; Shift a one-byte mask while incrementing Y.
01:A341   8   8   INY
01:A342   8   8   BRA $01:A33B
```

### 01:A344

Claim ring

```asm
; Source    M   X   Instruction       Interpretation
01:A344   8   8   LDA $0000
01:A347   8   8   TSB $1F64         ; Set the bit and leave the mask in A.
01:A34A   8   8   RTS
```

### 01:A34B

Append trail coordinates

```asm
; Source    M   X   Instruction       Interpretation
01:A34B   8   8   REP #$20
01:A34D  16   8   PEA $067F
01:A350  16   8   PLB               ; Use bank $7F for the indirect writes.
01:A351  16   8   LDY $3D
01:A353  16   8   LDA $05
01:A355  16   8   STA ($39),Y       ; Store integer X.
01:A357  16   8   INY
01:A358  16   8   INY
01:A359  16   8   LDA $08
01:A35B  16   8   STA ($39),Y       ; Store integer Y.
01:A35D  16   8   PLB               ; Restore bank $06.
01:A35E  16   8   SEP #$20
01:A360   8   8   TYA
01:A361   8   8   CLC
01:A362   8   8   ADC #$02
01:A364   8   8   AND #$7F
01:A366   8   8   STA $3D           ; Wrap the four-byte stride at 128 bytes.
01:A368   8   8   RTS
```

### 01:A369

Append an invalid sample

```asm
; Source    M   X   Instruction       Interpretation
01:A369   8   8   REP #$20
01:A36B  16   8   PEA $067F
01:A36E  16   8   PLB
01:A36F  16   8   LDY $3D
01:A371  16   8   LDA #$FFFF        ; Use $FFFF in each coordinate word.
01:A374  16   8   STA ($39),Y
01:A376  16   8   INY
01:A377  16   8   INY
01:A378  16   8   STA ($39),Y
01:A37A  16   8   PLB
01:A37B  16   8   SEP #$20
01:A37D   8   8   TYA
01:A37E   8   8   CLC
01:A37F   8   8   ADC #$02
01:A381   8   8   AND #$7F
01:A383   8   8   STA $3D           ; Advance with the same byte mask.
01:A385   8   8   RTS
```

### 01:A386

Attach two trail effects

```asm
; Source    M   X   Instruction       Interpretation
01:A386   8   8   REP #$10
01:A388   8  16   LDY #$0001        ; Attempt subtypes 1 then 0.
01:A38B   8  16   JSL $02D859
01:A38F   8  16   BNE $01:A3B4      ; Stop on the first failed allocation. Earlier success is retained.
01:A391   8  16   LDA #$0F
01:A393   8  16   STA $000A,X       ; Assign local effect ID $0F.
01:A396   8  16   LDA #$88
01:A398   8  16   STA $0000,X       ; Status $88 includes the restricted-update bit.
01:A39B   8  16   LDA $11
01:A39D   8  16   STA $0011,X
01:A3A0   8  16   TYA
01:A3A1   8  16   STA $000B,X
01:A3A4   8  16   REP #$20
01:A3A6  16  16   TDC
01:A3A7  16  16   STA $000C,X       ; Save the ray slot address at effect +$0C.
01:A3AA  16  16   LDA $39
01:A3AC  16  16   STA $001A,X       ; Copy the shared ring base to effect +$1A.
01:A3AF  16  16   SEP #$20
01:A3B1   8  16   DEY
01:A3B2   8  16   BPL $01:A38B
01:A3B4   8  16   SEP #$10
01:A3B6   8   8   RTS
```

### 01:A3B7

Initialize ring storage

```asm
; Source    M   X   Instruction       Interpretation
01:A3B7  16   8   REP #$30
01:A3B9  16  16   PEA $067F         ; Stack the two banks $06 and $7F.
01:A3BC  16  16   PLB
01:A3BD  16  16   LDY #$007E
01:A3C0  16  16   LDA #$7F00
01:A3C3  16  16   STA ($39),Y       ; Fill 64 words starting from byte offset $7E with $7F00.
01:A3C5  16  16   DEY
01:A3C6  16  16   DEY
01:A3C7  16  16   BPL $01:A3C3
01:A3C9  16  16   PLB
01:A3CA  16  16   SEP #$30          ; Return with 8-bit registers.
01:A3CC   8   8   RTS
```

### 04:CF38

Surviving target in the ordinary damage path

```asm
; Source    M   X   Instruction       Interpretation
04:CF38   8  16   LDA $27
04:CF3A   8  16   AND #$7F
04:CF3C   8  16   SEC
04:CF3D   8  16   SBC $E4A5,Y       ; Subtract damage from masked target HP.
04:CF40   8  16   BMI $04:CF5C      ; Negative or zero is lethal.
04:CF42   8  16   BEQ $04:CF5C
04:CF44   8  16   STA $27
04:CF46   8  16   LDA #$20
04:CF48   8  16   JSL $018000
04:CF4C   8  16   LDA #$08
04:CF4E   8  16   STA $0001,X       ; Set attacking weapon mode 8.
04:CF51   8  16   STZ $0002,X       ; Clear secondary state bytes.
04:CF54   8  16   STZ $0003,X
04:CF57   8  16   INC $0030,X       ; Increment weapon +$30.
04:CF5A   8  16   BRA $04:CF6A
```

### 04:CF5C

Lethal branch

```asm
; Source    M   X   Instruction       Interpretation
04:CF5C   8  16   STZ $27
04:CF5E   8  16   LDA #$06
04:CF60   8  16   STA $0001,X       ; Set weapon mode 6. Both 6 and 8 select the same emitter split or ray impact.
04:CF63   8  16   LDA #$FF
04:CF65   8  16   STA $0004
04:CF68   8  16   BRA $04:CF9F
```

### 02:D656

Rejected camera submission

```asm
; Source    M   X   Instruction       Interpretation
02:D656   8   8   SEP #$20
02:D658   8   8   STZ $0E           ; The camera service clears +$0E outside its integer window. The slot itself remains allocated.
02:D65A   8   8   RTL
```

### 02:D65B

Accepted camera submission

```asm
; Source    M   X   Instruction       Interpretation
02:D65B   8   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write $81. The next ordinary dispatch preserves bit zero when it clears bit seven.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Continue to the appropriate submission handler.
```

## Sources

- `docs/parity/x3-ray-splasher/README.md`
- `docs/levels/native-spatial-triggers.md`
- `XSharp/Engine/NativeRaySplasher.cs`
- `XSharp/Engine/Entities/Weapons/X3RaySplasherWeapon.cs`
- `XSharp/Engine/Entities/Weapons/X3WeaponArea.cs`
- `XSharp.Tests/RaySplasherTests.cs`
- `XSharp.Tests/RaySplasherInterruptionTests.cs`

## Open questions

- Static control flow and arithmetic on the supplied X3 revision. No emulator, gameplay tests or asset extraction. The existing RaySplasherUsesPlayerScriptMarkers expectations place the release marker at update 36 on ground or 25 in air. This review verifies the bit test and positioning independently of those timing fixtures.
- NativeRaySplasher checks for one active emitter and optionally reserves a player weapon slot for each ray. FireRay commits the charged cursor only on successful allocation. An uninterrupted run with sufficient capacity visits indexes 1..15,0,1..6. Capacity, child ordering, collision outcomes and actual timing of the last visible update were not measured.
- X3RaySplasherWeapon.Orb checks the current position with X3WeaponArea after motion. Native checks the prior low submission flag before calling $02:D636 to compute the next one. An out-of-range submission clears +$0E. On a later active call the emitter can update motion or attempt a ray before noticing zero. That branch schedules mode $0A, which releases on another slot update. Compare edge crossings and the next allowed shot.
- XSharp Burst emits fragments and calls Kill on the same managed update. The native split path sets mode $0A, requests effects and returns before the separate count decrements. Interruption tests exercise managed boarding and encounter control. Exact restricted-scan ordering, deallocation and whether any host scheduling cancels these differences remain unverified.
- The generic hit path documents modes 6 and 8. This review verifies that 4 also aliases the split handler without assigning every source of mode 4. It stops at the trail constructors and shared effect allocation rather than following the independent effect controllers.
