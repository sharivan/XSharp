# X2 — Gigantic Mechaniloid CF-0 linked countdowns and completion signals

Six JSL sites on five linked roles of X2 USA Gigantic Mechaniloid CF-0 use $08:C6DB with M8 X8. It decrements +$13 before inspecting a bank-$08 cursor and writes grouped records through a WRAM address list on expiry. All exits restore P and DBR. Completion is decided by the callers after the update, comparing +$13 to +$19 and publishing a bit in $1F53. One subtype-$08 path masks +$19 to four bits. The owner issues $90 to two roles. Their different streams first acknowledge after 111 uninterrupted countdown calls each, excluding setup. The owner then requires both bits.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Controller direct page | +$10 | 1 | Starting byte displacement in the shared word list. Both entry points zero-extend it and copy it without scaling. | `08:C6E9`, `08:C6EB`, `08:C70F`, `08:C714` |
| Controller direct page | +$12 | 1 | Unsigned base for the addition to row byte two. The result wraps to one byte. | `08:C77B`, `08:C77C`, `07:9A77`, `07:9B9E`, `07:9CC4`, `07:9E12`, `07:A21F` |
| Controller direct page | +$13 | 1 | Remaining count. An entry value of one triggers a parse and may be replaced by the next duration in this same call. | `08:C6E1`, `08:C6E3`, `08:C73E`, `07:9AE1`, `07:9C08`, `07:9D29`, `07:9E77`, `07:9EDF`, `07:A289` |
| Controller direct page | +$14 | 2 | Bank-$08 cursor. After a header of count n the cursor advances by 3 + 8*n. A zero marker first advances two bytes to a self-relative word. | `08:C6F1`, `08:C6F7`, `08:C6FB`, `08:C701`, `08:C738`, `08:C79E` |
| Controller direct page | +$16 | 1 | Group directory index doubled to select a bank-$08 base word. | `08:C717`, `08:C71C`, `08:C71E`, `07:9A79`, `07:9BA0`, `07:9CC6`, `07:9E14`, `07:A221` |
| Controller direct page | +$19 | 1 | Third header byte, also copied to every updated record. An early return leaves it unchanged. | `08:C74E`, `08:C762`, `08:C764`, `07:9AE3`, `07:9C0A`, `07:9D27`, `07:9E75`, `07:9EDB`, `07:9EDD`, `07:A28B` |
| Absolute low WRAM | $0000 | 2 | Remaining rows. The header supplies a byte and the service clears the high byte before looping. | `08:C746`, `08:C749`, `08:C7A9` |
| Absolute low WRAM | $000C | 2 | Link-list byte cursor. It advances two bytes per row and is reinitialized for each group. | `08:C6EB`, `08:C6EE`, `08:C714`, `08:C758`, `08:C7A3`, `08:C7A6` |
| Absolute low WRAM | $000E | 2 | Initialization scratch only. The selector is masked to one byte before it selects a word. | `08:C70C`, `08:C72C`, `08:C72F` |
| WRAM link list | $7F:BE00 + displacement | 2 | Little-endian low-RAM record address. The routine trusts the list without checking the target header. | `08:C758`, `08:C75B`, `08:C75F` |
| Record at X | +$10 | 1 | First row byte. | `08:C767`, `08:C769` |
| Record at X | +$11 | 1 | Fourth row byte. | `08:C782`, `08:C784` |
| Record at X | +$12 | 1 | Third row byte plus controller +$12, modulo 256. | `08:C779`, `08:C77C`, `08:C77E` |
| Record at X | +$17 | 1 | Second row byte, with $FF reserved to leave the prior value intact. | `08:C76F`, `08:C771`, `08:C775` |
| Record at X | +$19 | 1 | Common third header byte shared by every linked record in the group. | `08:C762`, `08:C764` |
| Record at X | +$1A | 2 | Little-endian row word at offset four. | `08:C791`, `08:C797` |
| Record at X | +$1C | 2 | Little-endian row word at offset six. | `08:C79A`, `08:C7A0` |
| Controller direct page | +$0B | 1 | Subtype used as an unscaled byte offset to select the role. It is distinct from the later action, phase and sequence selectors. | `07:9329`, `07:932B` |
| Controller direct page | +$02 | 1 | Role action. Some actions can share an initializer while selecting different sequences. Completion clears this byte. | `07:A278`, `07:A27A`, `07:9AE7`, `07:9C0E`, `07:9D2D`, `07:9E7B`, `07:9EE3`, `07:A28F` |
| Controller direct page | +$03 | 1 | Nested phase. The table branches use zero or two. The direct nonzero branches use a single increment at setup. | `07:9AC3`, `07:9ACE`, `07:9EC4`, `07:9EC8`, `07:A26A`, `07:A26E` |
| Low WRAM | $1F53 | 1 | TSB sets the corresponding completion bit. In subtype order $02, $04, $06, $08 and $0C the masks are $04, $08, $01, $02 and $20. | `07:9AF0`, `07:9C17`, `07:9D36`, `07:9E84`, `07:9EEC`, `07:A298`, `07:9711`, `07:971D`, `07:9720` |
| Low WRAM | $1F54 | 6 | Command bytes cleared on completion. Subtypes $02, $04, $06, $08 and $0C clear $1F56, $1F57, $1F54, $1F55 and $1F59 respectively. The intervening $1F58 uses another role. | `07:9AEB`, `07:9C12`, `07:9D31`, `07:9E7F`, `07:9EE7`, `07:A293`, `07:9716`, `07:9719` |
| Bank $08 | $85DF | 76 | Thirty-eight two-byte selector displacements from the common group-zero base. Selector $00 adds $004C, which places the first header immediately after this directory at $08:862B. Selectors through $25 are reviewed. | `08:C71E`, `08:C734`, `08:C736` |
| Bank $08 group header | +$00 | 3 | Duration byte, number of linked rows and comparison byte. For a positive duration and n linked rows, the next header starts at offset 3 + 8*n. A static walk of all 38 selectors found 95 headers. Counts 2, 4 and 5 occur 14, 40 and 41 times. Every final marker redirects to its own first header. | `08:C73C`, `08:C743`, `08:C74C`, `08:C756` |
| Bank $08 zero marker | +$02 | 2 | A displacement from the address of this word. Zero selects the early exit. A nonzero value wraps modulo 65536 in the same bank. For selector $1A the word at $08:8F5F is $FFA8, which resolves to $08:8F07. | `08:C6FB`, `08:C6FD`, `08:C6FF` |
| Bank $08 linked row | +$00 | 8 | Four single bytes followed by two little-endian words. The second byte supports the preserve sentinel $FF. This sentinel occurs in 357 of the 393 examined rows. | `08:C767`, `08:C76F`, `08:C779`, `08:C782`, `08:C791`, `08:C79A` |
| Low WRAM | $1F65 | 2 | Next free byte displacement in the shared address list. The builder checks its low byte against $40 and advances the word twice for each successful append. | `08:C7DE`, `08:C7F3`, `08:C7F6`, `08:C841`, `08:C844`, `08:C85C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:85DD` | `DF 85` | `08` | `08:85DF` | `08:C71E` | Group zero contains the sole base word before the selector directory. The 38 following words are relative displacements rather than absolute addresses. |
| `07:9330` | `68 9A` | `07` | `07:9A68` | `07:932B` | Subtype $02 role dispatch. |
| `07:9332` | `8D 9B` | `07` | `07:9B8D` | `07:932B` | Subtype $04 role dispatch. |
| `07:9334` | `B5 9C` | `07` | `07:9CB5` | `07:932B` | Subtype $06 role dispatch. |
| `07:9336` | `01 9E` | `07` | `07:9E01` | `07:932B` | Subtype $08 role dispatch. |
| `07:933A` | `0E A2` | `07` | `07:A20E` | `07:932B` | Subtype $0C role dispatch. |
| `07:9AC8` | `CC 9A` | `07` | `07:9ACC` | `07:9AC5` | At phase zero initialize selector $18. |
| `07:9ACA` | `DD 9A` | `07` | `07:9ADD` | `07:9AC5` | At phase two call the countdown service. |
| `07:9AD3` | `61 C8 08` | encoded | `08:C861` | `07:9AD2` | Position existing linked records before the first countdown header. |
| `07:9AD9` | `05 C7 08` | encoded | `08:C705` | `07:9AD8` | Initialize selector $18 for this action. |
| `07:9ADE` | `DB C6 08` | encoded | `08:C6DB` | `07:9ADD` | Countdown for subtype $02 with the full-byte comparison. |
| `07:9BEF` | `F3 9B` | `07` | `07:9BF3` | `07:9BEC` | At phase zero initialize selector $17. |
| `07:9BF1` | `04 9C` | `07` | `07:9C04` | `07:9BEC` | At phase two call the countdown service. |
| `07:9BFA` | `61 C8 08` | encoded | `08:C861` | `07:9BF9` | Position existing linked records before the first countdown header. |
| `07:9C00` | `05 C7 08` | encoded | `08:C705` | `07:9BFF` | Initialize selector $17 for this action. |
| `07:9C05` | `DB C6 08` | encoded | `08:C6DB` | `07:9C04` | Countdown for subtype $04 with the full-byte comparison. |
| `07:9D14` | `18 9D` | `07` | `07:9D18` | `07:9D11` | At phase zero initialize selector $25. |
| `07:9D16` | `23 9D` | `07` | `07:9D23` | `07:9D11` | At phase two call the countdown service. |
| `07:9D1F` | `05 C7 08` | encoded | `08:C705` | `07:9D1E` | Initialize selector $25 for this action. |
| `07:9D24` | `DB C6 08` | encoded | `08:C6DB` | `07:9D23` | Countdown for subtype $06 with the full-byte comparison. |
| `07:9E62` | `66 9E` | `07` | `07:9E66` | `07:9E5F` | At phase zero initialize selector $23. |
| `07:9E64` | `71 9E` | `07` | `07:9E71` | `07:9E5F` | At phase two call the countdown service. |
| `07:9E6D` | `05 C7 08` | encoded | `08:C705` | `07:9E6C` | Initialize selector $23 for this action. |
| `07:9E72` | `DB C6 08` | encoded | `08:C6DB` | `07:9E71` | Countdown for subtype $08 with the full-byte comparison. |
| `07:9ECD` | `61 C8 08` | encoded | `08:C861` | `07:9ECC` | Position existing linked records before the first countdown header. |
| `07:9ED3` | `05 C7 08` | encoded | `08:C705` | `07:9ED2` | Initialize selector $1A for this action. |
| `07:9ED8` | `DB C6 08` | encoded | `08:C6DB` | `07:9ED7` | Countdown for subtype $08 with the masked comparison. |
| `07:A273` | `61 C8 08` | encoded | `08:C861` | `07:A272` | Position existing linked records before the first countdown header. |
| `07:A281` | `05 C7 08` | encoded | `08:C705` | `07:A280` | Initialize selector $20 or $21 for this action. |
| `07:A286` | `DB C6 08` | encoded | `08:C6DB` | `07:A285` | Countdown for subtype $0C with the full-byte comparison. |
| `07:9A6D` | `73 9A` | `07` | `07:9A73` | `07:9A6A` | Initialization for subtype $02. |
| `07:9A7E` | `B1 C7 08` | encoded | `08:C7B1` | `07:9A7D` | Set up links for subtype $02. |
| `07:9B92` | `98 9B` | `07` | `07:9B98` | `07:9B8F` | Initialization for subtype $04. |
| `07:9BA5` | `B1 C7 08` | encoded | `08:C7B1` | `07:9BA4` | Set up links for subtype $04. |
| `07:9CBA` | `C0 9C` | `07` | `07:9CC0` | `07:9CB7` | Initialization for subtype $06. |
| `07:9CCB` | `B1 C7 08` | encoded | `08:C7B1` | `07:9CCA` | Set up links for subtype $06. |
| `07:9E06` | `0C 9E` | `07` | `07:9E0C` | `07:9E03` | Initialization for subtype $08. |
| `07:9E19` | `B1 C7 08` | encoded | `08:C7B1` | `07:9E18` | Set up links for subtype $08. |
| `07:A213` | `19 A2` | `07` | `07:A219` | `07:A210` | Initialization for subtype $0C. |
| `07:A226` | `B1 C7 08` | encoded | `08:C7B1` | `07:A225` | Set up links for subtype $0C. |
| `07:9ABA` | `C3 9A` | `07` | `07:9AC3` | `07:9A9D` | Subtype $02 action $0C selects sequence $18. |
| `07:9BE1` | `EA 9B` | `07` | `07:9BEA` | `07:9BC4` | Subtype $04 action $0C selects sequence $17. |
| `07:9D04` | `0F 9D` | `07` | `07:9D0F` | `07:9CEA` | Subtype $06 action $0E selects sequence $25. |
| `07:9E52` | `5D 9E` | `07` | `07:9E5D` | `07:9E38` | Subtype $08 action $0E selects sequence $23. |
| `07:9E54` | `C4 9E` | `07` | `07:9EC4` | `07:9E38` | Subtype $08 action $10 selects sequence $1A. |
| `07:A265` | `6A A2` | `07` | `07:A26A` | `07:A245` | Subtype $0C action $14 selects sequence $20. |
| `07:A267` | `6A A2` | `07` | `07:A26A` | `07:A245` | Subtype $0C action $16 selects sequence $21. |
| `07:9D06` | `90 9D` | `07` | `07:9D90` | `07:9CEA` | Subtype $06 action $10 selects sequence $19. |
| `07:9D95` | `99 9D` | `07` | `07:9D99` | `07:9D92` | Initial partner action. |
| `07:9D97` | `23 9D` | `07` | `07:9D23` | `07:9D92` | Repeated partner action. |
| `07:9DA0` | `61 C8 08` | encoded | `08:C861` | `07:9D9F` | Use positioning selector seven. |
| `07:9DA6` | `05 C7 08` | encoded | `08:C705` | `07:9DA5` | Use countdown selector $19. |
| `07:9D0A` | `54 9D` | `07` | `07:9D54` | `07:9CEA` | Action $14 selects sequence $1C. |
| `07:9D0C` | `54 9D` | `07` | `07:9D54` | `07:9CEA` | Action $16 selects sequence $1E. |
| `07:9D59` | `5D 9D` | `07` | `07:9D5D` | `07:9D56` | Shared setup. |
| `07:9D5B` | `23 9D` | `07` | `07:9D23` | `07:9D56` | Use full-byte equality. |
| `07:9D64` | `61 C8 08` | encoded | `08:C861` | `07:9D63` | Position the group. |
| `07:9D72` | `05 C7 08` | encoded | `08:C705` | `07:9D71` | Start repeating selector $1C or $1E. |
| `08:C7EE` | `70 DA 00` | encoded | `00:DA70` | `08:C7ED` | Search the requested pool. |
| `08:C858` | `D1 C8` | `08` | `08:C8D1` | `08:C857` | Clear the partial group. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:C6DB

Decrement the controller timer before consulting the cursor

```asm
; Source    M   X   Instruction       Interpretation
08:C6DB   8   8   PHP               ; Stack P and DBR. All six observed callers enter with M8 X8.
08:C6DC   8   8   PHB
08:C6DD   8   8   SEP #$20
08:C6DF   8   8   REP #$10          ; Use 16-bit indices while keeping the accumulator narrow.
08:C6E1   8  16   DEC $13           ; Decrement modulo 256. Zero on entry wraps to $FF.
08:C6E3   8  16   BNE $08:C6D8      ; Any nonzero result branches to the shared restore path with the cursor unchanged.
```

### 08:C6E5

Inspect the next bank-$08 record on expiry

```asm
; Source    M   X   Instruction       Interpretation
08:C6E5   8  16   LDA #$08
08:C6E7   8  16   PHA
08:C6E8   8  16   PLB               ; Select DBR $08 for the indirect stream reads.
08:C6E9   8  16   LDA $10
08:C6EB   8  16   STA $000C         ; Copy the byte displacement from +$10 to scratch $000C and zero its high byte.
08:C6EE   8  16   STZ $000D
08:C6F1   8  16   LDA ($14)
08:C6F3   8  16   BNE $08:C73A      ; A nonzero first byte selects the ordinary header path.
```

### 08:C6F5

Interpret a zero-duration marker

```asm
; Source    M   X   Instruction       Interpretation
08:C6F5   8  16   REP #$21          ; Widen A and clear carry before the two increments.
08:C6F7  16  16   INC $14
08:C6F9  16  16   INC $14
08:C6FB  16  16   LDA ($14)         ; Read the word two bytes past the marker. The second marker byte is skipped.
08:C6FD  16  16   BEQ $08:C6D8      ; Zero returns with +$13 still zero and the cursor left on the word. The previous +$19 survives.
08:C6FF  16  16   ADC $14           ; Add the word to its own address modulo $10000, retaining bank $08.
08:C701  16  16   STA $14
08:C703  16  16   BRA $08:C73A      ; Parse the destination directly, with no second marker test.
```

### 08:C6D8

Shared early return

```asm
; Source    M   X   Instruction       Interpretation
08:C6D8   8  16   PLB               ; Restore the incoming data bank. The timer path arrives M8 and the zero displacement path M16. Neither instruction depends on M.
08:C6D9   8  16   PLP               ; Restore the saved status, including carry and both width flags.
```

### 08:C6DA

Finish the early return

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Return to the long caller with its original status.
```

### 08:C705

Initialize the same stream from a selector

```asm
; Source    M   X   Instruction       Interpretation
08:C705   8   8   PHP
08:C706   8   8   PHB
08:C707   8   8   REP #$30          ; Widen A and both indices. Only the incoming low A byte is used as selector.
08:C709  16  16   STZ $000E
08:C70C  16  16   STA $000E         ; Save the accumulator word in absolute scratch $000E.
08:C70F  16  16   LDA $10
08:C711  16  16   AND #$00FF
08:C714  16  16   STA $000C         ; Initialize the list cursor from the low byte of +$10. No factor of two is applied here.
08:C717  16  16   LDA $16
08:C719  16  16   AND #$00FF
08:C71C  16  16   ASL A             ; Double the group byte for a two-byte base pointer.
08:C71D  16  16   TAX
08:C71E  16  16   LDA $0885DD,X     ; Read the group base from the long-address directory.
08:C722  16  16   STA $14
```

### 08:C724

Resolve the group-relative selector offset

```asm
; Source    M   X   Instruction       Interpretation
08:C724  16  16   SEP #$20
08:C726   8  16   LDA #$08
08:C728   8  16   PHA
08:C729   8  16   PLB               ; Use DBR $08 for the selected word and the following stream.
08:C72A   8  16   REP #$20
08:C72C  16  16   LDA $000E
08:C72F  16  16   AND #$00FF
08:C732  16  16   ASL A             ; Doubling the zero-extended selector clears carry. TAY and LDA preserve it.
08:C733  16  16   TAY
08:C734  16  16   LDA ($14),Y
08:C736  16  16   ADC $14           ; Add the displacement to the group base, with no bank adjustment.
08:C738  16  16   STA $14
```

### 08:C73A

Read the three-byte group header on initialization or expiry

```asm
; Source    M   X   Instruction       Interpretation
08:C73A  16  16   SEP #$20          ; Normalize to M8 for both direct and redirected headers. Indices remain wide.
08:C73C   8  16   LDA ($14)
08:C73E   8  16   STA $13           ; Commit byte zero as the next countdown.
08:C740   8  16   LDY #$0001
08:C743   8  16   LDA ($14),Y
08:C745   8  16   INY
08:C746   8  16   STA $0000         ; Store byte one as the low byte of a 16-bit loop counter.
08:C749   8  16   STZ $0001
08:C74C   8  16   LDA ($14),Y
08:C74E   8  16   STA $19           ; Commit byte two as the comparison value for the calling controller.
```

### 08:C750

Fetch one linked record address

```asm
; Source    M   X   Instruction       Interpretation
08:C750   8  16   REP #$20
08:C752  16  16   INC $14           ; Move the 16-bit controller cursor past the three-byte header.
08:C754  16  16   INC $14
08:C756  16  16   INC $14
08:C758  16  16   LDX $000C         ; The loop back edge returns here, skipping header consumption.
08:C75B  16  16   LDA $7FBE00,X     ; Read a word from $7F:BE00 plus the current byte displacement.
08:C75F  16  16   TAX               ; X now holds a low-RAM address. The direct page remains the controller.
```

### 08:C760

Apply the byte fields to one linked record

```asm
; Source    M   X   Instruction       Interpretation
08:C760  16  16   SEP #$20
08:C762   8  16   LDA $19
08:C764   8  16   STA $0019,X       ; Propagate the common comparison byte into the linked record.
08:C767   8  16   LDA ($14)
08:C769   8  16   STA $0010,X       ; Copy row byte zero into its +$10.
08:C76C   8  16   LDY #$0001
08:C76F   8  16   LDA ($14),Y
08:C771   8  16   CMP #$FF
08:C773   8  16   BEQ $08:C778      ; A row byte one of $FF preserves the existing +$17. Other values replace it.
08:C775   8  16   STA $0017,X
08:C778   8  16   INY
08:C779   8  16   LDA ($14),Y
08:C77B   8  16   CLC
08:C77C   8  16   ADC $12           ; Add the controller base byte +$12 to row byte two with carry cleared and store the low byte.
08:C77E   8  16   STA $0012,X
08:C781   8  16   INY
08:C782   8  16   LDA ($14),Y
08:C784   8  16   STA $0011,X       ; Copy row byte three into linked +$11.
```

### 08:C787

Copy both trailing words and advance the cursors

```asm
; Source    M   X   Instruction       Interpretation
08:C787   8  16   REP #$20
08:C789  16  16   INC $14           ; Skip the four byte fields of the current row.
08:C78B  16  16   INC $14
08:C78D  16  16   INC $14
08:C78F  16  16   INC $14
08:C791  16  16   LDA ($14)
08:C793  16  16   INC $14
08:C795  16  16   INC $14
08:C797  16  16   STA $001A,X       ; Write row bytes four and five as a little-endian word.
08:C79A  16  16   LDA ($14)
08:C79C  16  16   INC $14
08:C79E  16  16   INC $14
08:C7A0  16  16   STA $001C,X       ; Write bytes six and seven. The controller cursor now points past this row.
08:C7A3  16  16   INC $000C         ; Advance scratch $000C by two to the next address in the link array.
08:C7A6  16  16   INC $000C
08:C7A9  16  16   DEC $0000         ; The count is decremented after applying the row.
08:C7AC  16  16   BNE $08:C758      ; Repeat until the 16-bit count reaches zero.
```

### 08:C7AE

Restore after processing the final linked record

```asm
; Source    M   X   Instruction       Interpretation
08:C7AE  16  16   PLB               ; Restore the entry DBR after the final store.
08:C7AF  16  16   PLP               ; Restore all entry status flags. The service does not return completion in carry.
```

### 08:C7B0

Return from initialization or an applied header

```asm
; Source    M   X   Instruction       Interpretation
08:C7B0   8   8   RTL               ; The six callers inspect direct-page fields. A, X and Y are scratch on the update path.
```

### 07:9329

Identify controller roles in the $0E actor

```asm
; Source    M   X   Instruction       Interpretation
07:9329   8   8   LDX $0B           ; Use the subtype as an even byte offset. The original stage $00 event is type 3, ID $0E, parameter zero. The service callers belong to linked roles.
07:932B   8   8   JMP ($932E,X)     ; Offsets $02, $04, $06, $08 and $0C reach the five controllers shown here.
```

### 07:9AC3

One subtype $02 action uses two phase words

```asm
; Source    M   X   Instruction       Interpretation
07:9AC3   8   8   LDX $03           ; Read phase +$03 as a byte displacement.
07:9AC5   8   8   JMP ($9AC8,X)
```

### 07:9ACC

Subtype $02 setup for selector $18

```asm
; Source    M   X   Instruction       Interpretation
07:9ACC   8   8   LDA #$02          ; The phase will change to two before initialization.
07:9ACE   8   8   STA $03
07:9AD0   8   8   LDA #$05
07:9AD2   8   8   JSL $08C861       ; Position the linked records using a separate selector before starting the countdown.
07:9AD6   8   8   LDA #$18
07:9AD8   8   8   JSL $08C705       ; Selector $18 has two 32-count headers with four links each. The first match occurs after 63 update calls.
07:9ADC   8   8   RTS
```

### 07:9ADD

Subtype $02 full-byte comparison and acknowledgement

```asm
; Source    M   X   Instruction       Interpretation
07:9ADD   8   8   JSL $08C6DB       ; Advance with M8 X8. Reload the compared fields after RTL.
07:9AE1   8   8   LDA $13
07:9AE3   8   8   CMP $19
07:9AE5   8   8   BNE $07:9AF3      ; If unequal return without publishing completion.
07:9AE7   8   8   STZ $02
07:9AE9   8   8   STZ $03
07:9AEB   8   8   STZ $1F56         ; Clear the command at $1F56 after clearing both action bytes.
07:9AEE   8   8   LDA #$04
07:9AF0   8   8   TSB $1F53         ; Set bit $04 of the shared completion byte and preserve the other bits.
07:9AF3   8   8   RTS
```

### 07:9BEA

One subtype $04 action uses two phase words

```asm
; Source    M   X   Instruction       Interpretation
07:9BEA   8   8   LDX $03           ; Read phase +$03 as a byte displacement.
07:9BEC   8   8   JMP ($9BEF,X)
```

### 07:9BF3

Subtype $04 setup for selector $17

```asm
; Source    M   X   Instruction       Interpretation
07:9BF3   8   8   LDA #$02          ; The phase will change to two before initialization.
07:9BF5   8   8   STA $03
07:9BF7   8   8   LDA #$01
07:9BF9   8   8   JSL $08C861       ; Position the linked records using a separate selector before starting the countdown.
07:9BFD   8   8   LDA #$17
07:9BFF   8   8   JSL $08C705       ; Selector $17 has two 32-count headers with four links each. The first match occurs after 63 update calls.
07:9C03   8   8   RTS
```

### 07:9C04

Subtype $04 full-byte comparison and acknowledgement

```asm
; Source    M   X   Instruction       Interpretation
07:9C04   8   8   JSL $08C6DB       ; Advance with M8 X8. Reload the compared fields after RTL.
07:9C08   8   8   LDA $13
07:9C0A   8   8   CMP $19
07:9C0C   8   8   BNE $07:9C1A      ; If unequal return without publishing completion.
07:9C0E   8   8   STZ $02
07:9C10   8   8   STZ $03
07:9C12   8   8   STZ $1F57         ; Clear the command at $1F57 after clearing both action bytes.
07:9C15   8   8   LDA #$08
07:9C17   8   8   TSB $1F53         ; Set bit $08 of the shared completion byte and preserve the other bits.
07:9C1A   8   8   RTS
```

### 07:9D0F

One subtype $06 action uses two phase words

```asm
; Source    M   X   Instruction       Interpretation
07:9D0F   8   8   LDX $03           ; Read phase +$03 as a byte displacement.
07:9D11   8   8   JMP ($9D14,X)
```

### 07:9D18

Subtype $06 setup for selector $25

```asm
; Source    M   X   Instruction       Interpretation
07:9D18   8   8   LDA #$02          ; The phase will change to two before initialization.
07:9D1A   8   8   STA $03
07:9D1C   8   8   LDA #$25
07:9D1E   8   8   JSL $08C705       ; Selector $25 has one eight-count header with comparison one. Call seven matches.
07:9D22   8   8   RTS
```

### 07:9D23

Subtype $06 full-byte comparison and acknowledgement

```asm
; Source    M   X   Instruction       Interpretation
07:9D23   8   8   JSL $08C6DB       ; Advance with M8 X8. Reload the compared fields after RTL.
07:9D27   8   8   LDA $19
07:9D29   8   8   CMP $13
07:9D2B   8   8   BNE $07:9D39      ; If unequal return without publishing completion.
07:9D2D   8   8   STZ $02
07:9D2F   8   8   STZ $03
07:9D31   8   8   STZ $1F54         ; Clear the command at $1F54 after clearing both action bytes.
07:9D34   8   8   LDA #$01
07:9D36   8   8   TSB $1F53         ; Set bit $01 of the shared completion byte and preserve the other bits.
07:9D39   8   8   RTS
```

### 07:9E5D

One subtype $08 action uses two phase words

```asm
; Source    M   X   Instruction       Interpretation
07:9E5D   8   8   LDX $03           ; Read phase +$03 as a byte displacement.
07:9E5F   8   8   JMP ($9E62,X)
```

### 07:9E66

Subtype $08 setup for selector $23

```asm
; Source    M   X   Instruction       Interpretation
07:9E66   8   8   LDA #$02          ; The phase will change to two before initialization.
07:9E68   8   8   STA $03
07:9E6A   8   8   LDA #$23
07:9E6C   8   8   JSL $08C705       ; Selector $23 has one eight-count header with comparison one. Call seven matches.
07:9E70   8   8   RTS
```

### 07:9E71

Subtype $08 full-byte comparison and acknowledgement

```asm
; Source    M   X   Instruction       Interpretation
07:9E71   8   8   JSL $08C6DB       ; Advance with M8 X8. Reload the compared fields after RTL.
07:9E75   8   8   LDA $19
07:9E77   8   8   CMP $13
07:9E79   8   8   BNE $07:9E87      ; If unequal return without publishing completion.
07:9E7B   8   8   STZ $02
07:9E7D   8   8   STZ $03
07:9E7F   8   8   STZ $1F55         ; Clear the command at $1F55 after clearing both action bytes.
07:9E82   8   8   LDA #$02
07:9E84   8   8   TSB $1F53         ; Set bit $02 of the shared completion byte and preserve the other bits.
07:9E87   8   8   RTS
```

### 07:9EC4

Subtype $08 setup for selector $1A

```asm
; Source    M   X   Instruction       Interpretation
07:9EC4   8   8   LDX $03           ; Test +$03 for zero. A nonzero phase branches straight to the update call.
07:9EC6   8   8   BNE $07:9ED7
07:9EC8   8   8   INC $03
07:9ECA   8   8   LDA #$06
07:9ECC   8   8   JSL $08C861       ; Position the linked records using a separate selector before starting the countdown.
07:9ED0   8   8   LDA #$1A          ; Sequence $1A at $08:8F07 starts with 96 counts and comparison $80, then 16 counts and $81. The masked zero cannot match on expiry because the next duration is already loaded. The masked one matches at call 111.
07:9ED2   8   8   JSL $08C705       ; Load the first header for selector $1A and return before any decrement.
07:9ED6   8   8   RTS
```

### 07:9ED7

Subtype $08 masked comparison and acknowledgement

```asm
; Source    M   X   Instruction       Interpretation
07:9ED7   8   8   JSL $08C6DB       ; Advance with M8 X8. Reload the compared fields after RTL.
07:9EDB   8   8   LDA $19
07:9EDD   8   8   AND #$0F          ; Only this caller masks the comparison value. A header byte of $81 matches a remaining count of one.
07:9EDF   8   8   CMP $13
07:9EE1   8   8   BNE $07:9EEF      ; If unequal return without publishing completion.
07:9EE3   8   8   STZ $02
07:9EE5   8   8   STZ $03
07:9EE7   8   8   STZ $1F55         ; Clear the command at $1F55 after clearing both action bytes.
07:9EEA   8   8   LDA #$02
07:9EEC   8   8   TSB $1F53         ; Set bit $02 of the shared completion byte and preserve the other bits.
07:9EEF   8   8   RTS
```

### 07:A26A

Subtype $0C setup for selector $20 or $21

```asm
; Source    M   X   Instruction       Interpretation
07:A26A   8   8   LDX $03           ; Test +$03 for zero. A nonzero phase branches straight to the update call.
07:A26C   8   8   BNE $07:A285
07:A26E   8   8   INC $03
07:A270   8   8   LDA #$04
07:A272   8   8   JSL $08C861       ; Position the linked records using a separate selector before starting the countdown.
07:A276   8   8   LDA #$20
07:A278   8   8   LDX $02
07:A27A   8   8   CPX #$14
07:A27C   8   8   BEQ $07:A280      ; Action $14 keeps selector $20. The alternate action loads $21.
07:A27E   8   8   LDA #$21
07:A280   8   8   JSL $08C705       ; Selectors $20 and $21 both load four eight-count headers then a one-count header. The comparison succeeds immediately when the final duration is loaded, on call 32.
07:A284   8   8   RTS
```

### 07:A285

Subtype $0C full-byte comparison and acknowledgement

```asm
; Source    M   X   Instruction       Interpretation
07:A285   8   8   JSL $08C6DB       ; Advance with M8 X8. Reload the compared fields after RTL.
07:A289   8   8   LDA $13
07:A28B   8   8   CMP $19
07:A28D   8   8   BNE $07:A29B      ; If unequal return without publishing completion.
07:A28F   8   8   STZ $02
07:A291   8   8   STZ $03
07:A293   8   8   STZ $1F59         ; Clear the command at $1F59 after clearing both action bytes.
07:A296   8   8   LDA #$20
07:A298   8   8   TSB $1F53         ; Set bit $20 of the shared completion byte and preserve the other bits.
07:A29B   8   8   RTS
```

### 07:9A68

Subtype $02 lifecycle

```asm
; Source    M   X   Instruction       Interpretation
07:9A68   8   8   LDX $01           ; Read the lifecycle byte before selecting initialization or update.
07:9A6A   8   8   JMP ($9A6D,X)
```

### 07:9A73

Set controller base $00 and group zero

```asm
; Source    M   X   Instruction       Interpretation
07:9A73   8   8   LDA #$02
07:9A75   8   8   STA $01
07:9A77   8   8   STZ $12
07:9A79   8   8   STZ $16           ; Clear +$16 for directory entry zero.
07:9A7B   8   8   LDA #$00
07:9A7D   8   8   JML $08C7B1       ; Allocate using specification $00 in the separate bank-$06 layout table.
```

### 07:9A8C

Dispatch subtype $02 command

```asm
; Source    M   X   Instruction       Interpretation
07:9A8C   8   8   LDA $1F56         ; Bit 7 marks a new command. Otherwise retain the current action and phase.
07:9A8F   8   8   BPL $07:9A9B
07:9A91   8   8   AND #$7F
07:9A93   8   8   JSR $A2D3
07:9A96   8   8   LDA #$80
07:9A98   8   8   TRB $1F56
07:9A9B   8   8   LDX $02
07:9A9D   8   8   JSR ($9AAE,X)     ; Select a bank-$07 action by its stored byte offset.
```

### 07:9B8D

Subtype $04 lifecycle

```asm
; Source    M   X   Instruction       Interpretation
07:9B8D   8   8   LDX $01           ; Read the lifecycle byte before selecting initialization or update.
07:9B8F   8   8   JMP ($9B92,X)
```

### 07:9B98

Set controller base $04 and group zero

```asm
; Source    M   X   Instruction       Interpretation
07:9B98   8   8   LDA #$02
07:9B9A   8   8   STA $01
07:9B9C   8   8   LDA #$04
07:9B9E   8   8   STA $12
07:9BA0   8   8   STZ $16           ; Clear +$16 for directory entry zero.
07:9BA2   8   8   LDA #$01
07:9BA4   8   8   JML $08C7B1       ; Allocate using specification $01 in the separate bank-$06 layout table.
```

### 07:9BB3

Dispatch subtype $04 command

```asm
; Source    M   X   Instruction       Interpretation
07:9BB3   8   8   LDA $1F57         ; Bit 7 marks a new command. Otherwise retain the current action and phase.
07:9BB6   8   8   BPL $07:9BC2
07:9BB8   8   8   AND #$7F
07:9BBA   8   8   JSR $A2D3
07:9BBD   8   8   LDA #$80
07:9BBF   8   8   TRB $1F57
07:9BC2   8   8   LDX $02
07:9BC4   8   8   JSR ($9BD5,X)     ; Select a bank-$07 action by its stored byte offset.
```

### 07:9CB5

Subtype $06 lifecycle

```asm
; Source    M   X   Instruction       Interpretation
07:9CB5   8   8   LDX $01           ; Read the lifecycle byte before selecting initialization or update.
07:9CB7   8   8   JMP ($9CBA,X)
```

### 07:9CC0

Set controller base $00 and group zero

```asm
; Source    M   X   Instruction       Interpretation
07:9CC0   8   8   LDA #$02
07:9CC2   8   8   STA $01
07:9CC4   8   8   STZ $12
07:9CC6   8   8   STZ $16           ; Clear +$16 for directory entry zero.
07:9CC8   8   8   LDA #$02
07:9CCA   8   8   JML $08C7B1       ; Allocate using specification $02 in the separate bank-$06 layout table.
```

### 07:9CD9

Dispatch subtype $06 command

```asm
; Source    M   X   Instruction       Interpretation
07:9CD9   8   8   LDA $1F54         ; Bit 7 marks a new command. Otherwise retain the current action and phase.
07:9CDC   8   8   BPL $07:9CE8
07:9CDE   8   8   AND #$7F
07:9CE0   8   8   JSR $A2D3
07:9CE3   8   8   LDA #$80
07:9CE5   8   8   TRB $1F54
07:9CE8   8   8   LDX $02
07:9CEA   8   8   JSR ($9CF6,X)     ; Select a bank-$07 action by its stored byte offset.
```

### 07:9E01

Subtype $08 lifecycle

```asm
; Source    M   X   Instruction       Interpretation
07:9E01   8   8   LDX $01           ; Read the lifecycle byte before selecting initialization or update.
07:9E03   8   8   JMP ($9E06,X)
```

### 07:9E0C

Set controller base $04 and group zero

```asm
; Source    M   X   Instruction       Interpretation
07:9E0C   8   8   LDA #$02
07:9E0E   8   8   STA $01
07:9E10   8   8   LDA #$04
07:9E12   8   8   STA $12
07:9E14   8   8   STZ $16           ; Clear +$16 for directory entry zero.
07:9E16   8   8   LDA #$03
07:9E18   8   8   JML $08C7B1       ; Allocate using specification $03 in the separate bank-$06 layout table.
```

### 07:9E27

Dispatch subtype $08 command

```asm
; Source    M   X   Instruction       Interpretation
07:9E27   8   8   LDA $1F55         ; Bit 7 marks a new command. Otherwise retain the current action and phase.
07:9E2A   8   8   BPL $07:9E36
07:9E2C   8   8   AND #$7F
07:9E2E   8   8   JSR $A2D3
07:9E31   8   8   LDA #$80
07:9E33   8   8   TRB $1F55
07:9E36   8   8   LDX $02
07:9E38   8   8   JSR ($9E44,X)     ; Select a bank-$07 action by its stored byte offset.
```

### 07:A20E

Subtype $0C lifecycle

```asm
; Source    M   X   Instruction       Interpretation
07:A20E   8   8   LDX $01           ; Read the lifecycle byte before selecting initialization or update.
07:A210   8   8   JMP ($A213,X)
```

### 07:A219

Set controller base $04 and group zero

```asm
; Source    M   X   Instruction       Interpretation
07:A219   8   8   LDA #$02
07:A21B   8   8   STA $01
07:A21D   8   8   LDA #$04
07:A21F   8   8   STA $12
07:A221   8   8   STZ $16           ; Clear +$16 for directory entry zero.
07:A223   8   8   LDA #$04
07:A225   8   8   JML $08C7B1       ; Allocate using specification $04 in the separate bank-$06 layout table.
```

### 07:A234

Dispatch subtype $0C command

```asm
; Source    M   X   Instruction       Interpretation
07:A234   8   8   LDA $1F59         ; Bit 7 marks a new command. Otherwise retain the current action and phase.
07:A237   8   8   BPL $07:A243
07:A239   8   8   AND #$7F
07:A23B   8   8   JSR $A2D3
07:A23E   8   8   LDA #$80
07:A240   8   8   TRB $1F59
07:A243   8   8   LDX $02
07:A245   8   8   JSR ($A251,X)     ; Select a bank-$07 action by its stored byte offset.
```

### 07:A2D3

Install a new action

```asm
; Source    M   X   Instruction       Interpretation
07:A2D3   8   8   STA $02           ; Write the command with bit 7 removed.
07:A2D5   8   8   STZ $03           ; A new command restarts the phase at zero.
07:A2D7   8   8   RTS
```

### 07:970B

Start the paired command

```asm
; Source    M   X   Instruction       Interpretation
07:970B   8   8   LDX $03
07:970D   8   8   BNE $07:971D      ; Later visits poll the result.
07:970F   8   8   INC $03
07:9711   8   8   STZ $1F53         ; Reset the completion byte before posting both commands.
07:9714   8   8   LDA #$90          ; Bit 7 marks a new command. The action offset is $10.
07:9716   8   8   STA $1F55         ; Signal subtype $08.
07:9719   8   8   STA $1F54         ; Signal subtype $06.
07:971C   8   8   RTS
```

### 07:971D

Wait for both acknowledgements

```asm
; Source    M   X   Instruction       Interpretation
07:971D   8   8   LDA $1F53
07:9720   8   8   AND #$03          ; Ignore all bits except the two low acknowledgements.
07:9722   8   8   CMP #$03
07:9724   8   8   BNE $07:972B      ; Return while either bit is missing.
07:9726   8   8   LDA #$0C
07:9728   8   8   JMP $A2D3         ; Both set selects the next owner action $0C with phase zero.
```

### 07:972B

Return while a role is pending

```asm
; Source    M   X   Instruction       Interpretation
07:972B   8   8   RTS               ; The next visit will retest the mask.
```

### 07:9D90

Select the subtype $06 partner of the paired command

```asm
; Source    M   X   Instruction       Interpretation
07:9D90   8   8   LDX $03
07:9D92   8   8   JMP ($9D95,X)     ; Phase zero initializes. Phase two uses the full-byte comparison at $07:9D23.
```

### 07:9D99

Start sequence $19 for the full-byte comparison

```asm
; Source    M   X   Instruction       Interpretation
07:9D99   8   8   LDA #$02
07:9D9B   8   8   STA $03           ; Set phase two.
07:9D9D   8   8   LDA #$07
07:9D9F   8   8   JSL $08C861
07:9DA3   8   8   LDA #$19          ; Select $19 at $08:8DD6. Seven 16-count headers each update five links. The intermediate comparisons against $40 cannot match. The final comparison against one first succeeds at call 111.
07:9DA5   8   8   JSL $08C705
07:9DA9   8   8   RTS
```

### 07:9D54

Two subtype $06 actions share the full-byte comparison

```asm
; Source    M   X   Instruction       Interpretation
07:9D54   8   8   LDX $03
07:9D56   8   8   JMP ($9D59,X)     ; Select setup or the repeated service.
```

### 07:9D5D

Resolve a pair of repeating streams

```asm
; Source    M   X   Instruction       Interpretation
07:9D5D   8   8   LDA #$02
07:9D5F   8   8   STA $03
07:9D61   8   8   LDA #$02
07:9D63   8   8   JSL $08C861
07:9D67   8   8   LDA #$1C
07:9D69   8   8   LDX $02
07:9D6B   8   8   CPX #$14
07:9D6D   8   8   BEQ $07:9D71      ; Action $14 uses $1C, otherwise $1E.
07:9D6F   8   8   LDA #$1E
07:9D71   8   8   JSL $08C705       ; The high-bit comparison bytes in these sequences cannot match the unmasked countdown. Both redirect back to the first header.
07:9D75   8   8   RTS
```

### 08:C7B1

Build the list consumed by both countdown entries

```asm
; Source    M   X   Instruction       Interpretation
08:C7B1   8   8   PHP
08:C7B2   8   8   PEA $0606
08:C7B5   8   8   PLB               ; Use DBR $06 for the layout specifications.
08:C7B6   8   8   REP #$30
08:C7B8  16  16   AND #$00FF
08:C7BB  16  16   ASL A
08:C7BC  16  16   STA $000E
08:C7BF  16  16   LDA $16
08:C7C1  16  16   AND #$00FF
08:C7C4  16  16   ASL A
08:C7C5  16  16   TAY
08:C7C6  16  16   LDA $A15D,Y
08:C7C9  16  16   CLC
08:C7CA  16  16   ADC $000E
08:C7CD  16  16   TAY
08:C7CE  16  16   LDA $A15D,Y       ; Read a displacement for the requested layout.
08:C7D1  16  16   TAY
08:C7D2  16  16   LDA $A15D,Y
08:C7D5  16  16   INY
08:C7D6  16  16   AND #$00FF
08:C7D9  16  16   STA $0000         ; Store the count. Layouts zero through four supply 4, 4, 5, 5 and 2 links.
08:C7DC  16  16   SEP #$20
08:C7DE   8  16   LDA $1F65
08:C7E1   8  16   STA $10           ; Save the low byte of the starting list cursor in the controller.
08:C7E3   8  16   REP #$20
08:C7E5  16  16   LDA $A15D,Y
08:C7E8  16  16   INY
08:C7E9  16  16   AND #$00FF
08:C7EC  16  16   TAX
08:C7ED  16  16   JSL $00DA70       ; The pool search returns M8 X16.
```

### 08:C7F1

Enforce allocation and capacity checks

```asm
; Source    M   X   Instruction       Interpretation
08:C7F1   8  16   BNE $08:C857      ; Failed search branches to group rollback.
08:C7F3   8  16   LDA $1F65
08:C7F6   8  16   CMP #$40
08:C7F8   8  16   BCS $08:C857      ; Reject an offset of $40 or more before activation.
08:C7FA   8  16   INC $0000,X
08:C7FD   8  16   LDA $18
08:C7FF   8  16   STA $0018,X
08:C802   8  16   LDA $A15D,Y
08:C805   8  16   INY
08:C806   8  16   STA $000A,X       ; The ID comes from a separate nine-byte layout row.
08:C809   8  16   LDA $A15D,Y
08:C80C   8  16   INY
08:C80D   8  16   STA $000B,X
08:C810   8  16   LDA $A15D,Y
08:C813   8  16   INY
08:C814   8  16   ORA $11
08:C816   8  16   STA $0011,X
08:C819   8  16   LDA $A15D,Y
08:C81C   8  16   INY
08:C81D   8  16   STA $0012,X
```

### 08:C820

Populate and append the linked address

```asm
; Source    M   X   Instruction       Interpretation
08:C820   8  16   REP #$20
08:C822  16  16   LDA $A15D,Y
08:C825  16  16   INY
08:C826  16  16   INY
08:C827  16  16   CLC
08:C828  16  16   ADC $05
08:C82A  16  16   STA $0005,X       ; Set the initial integer X.
08:C82D  16  16   LDA $A15D,Y
08:C830  16  16   INY
08:C831  16  16   INY
08:C832  16  16   CLC
08:C833  16  16   ADC $08
08:C835  16  16   STA $0008,X       ; Set the initial integer Y.
08:C838  16  16   LDA $1F65
08:C83B  16  16   AND #$00FF
08:C83E  16  16   STA $0002
08:C841  16  16   INC $1F65         ; Advance the list end twice.
08:C844  16  16   INC $1F65
08:C847  16  16   TXA
08:C848  16  16   LDX $0002
08:C84B  16  16   STA $7FBE00,X     ; Publish the record address at the previous displacement.
08:C84F  16  16   DEC $0000
08:C852  16  16   BNE $08:C7E5      ; Continue with the next layout row.
08:C854  16  16   PLB
08:C855  16  16   PLP
```

### 08:C856

Return from group creation

```asm
; Source    M   X   Instruction       Interpretation
08:C856   8   8   RTL               ; The original widths are restored.
```

### 08:C857

Release partially allocated group

```asm
; Source    M   X   Instruction       Interpretation
08:C857   8  16   JSR $C8D1         ; Clear all headers from the saved base through the previous successful append.
```

### 08:C85A

Roll back the list end

```asm
; Source    M   X   Instruction       Interpretation
08:C85A   8   8   LDA $10
08:C85C   8   8   STA $1F65         ; Restore the low byte of $1F65 from the starting displacement.
08:C85F   8   8   BRA $08:C854
```

### 08:C8D1

Read the link list during rollback

```asm
; Source    M   X   Instruction       Interpretation
08:C8D1   8  16   REP #$30
08:C8D3  16  16   LDA $10
08:C8D5  16  16   AND #$00FF
08:C8D8  16  16   STA $0002
08:C8DB  16  16   LDX $0002
08:C8DE  16  16   CPX $1F65
08:C8E1  16  16   BEQ $08:C8F3      ; Stop at the current list end.
08:C8E3  16  16   LDA $7FBE00,X
08:C8E7  16  16   TAX
08:C8E8  16  16   STZ $0000,X       ; Clear the linked header word.
08:C8EB  16  16   INC $0002
08:C8EE  16  16   INC $0002         ; Advance by two bytes.
08:C8F1  16  16   BRA $08:C8DB
```

### 08:C8F3

Narrow the registers on rollback

```asm
; Source    M   X   Instruction       Interpretation
08:C8F3  16  16   SEP #$30          ; Restore M8 X8 before returning to the caller.
08:C8F5   8   8   RTS
```

## Sources

- `docs/bosses/X2.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-actor-sea-canthller.md`
- `docs/parity/native-code/x2/x2-morph-moth.md`

## Open questions

- This is a static controller trace. No runtime observation establishes call cadence, actual record availability or how frequently each branch is taken.
- For $1C the durations are 16, 16 and 1 with comparison bytes $80, $80 and $81. For $1E the durations are 16 and 16 with $80 and $81. These paths repeat every 33 and 32 update calls respectively if uninterrupted. A new role command or lifecycle change can replace the action. Local equality alone does not predict an encounter stall.
- The update assumes a valid link list and a positive row count. The allocation rollback clears headers, and the update does not test their occupation. No observed header in the 38 selectors has count zero.
