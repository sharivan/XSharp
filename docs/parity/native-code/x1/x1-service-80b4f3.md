# X1 — Stage palette selection and restoration after capsule dialogue

The X1 splitter writes the selected nibble to $1F0A and requests the stage palette service. A second caller restores a stage-indexed list before reapplying the selected group when the capsule window retires. Under DBR $86, $80B4FD reads two successive offsets relative to $86A260. Stage 04 with Shotgun Ice or stage 06 with Storm Tornado adds five word entries. The deciding flag is bit 14 of a word, hence bit 6 of byte $1F96 or $1F90. Every nonterminal three-byte record requests sixteen words copied into the low WRAM palette buffer. The list ends with a $FFFF source offset and the service increments a word at $00A1. This static X1 USA review describes CPU control and list layout only.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F7A | 1 | Stage ordinal. It selects both the capsule restoration entry and the stage group table. | `83:F66A`, `80:B502`, `80:B534` |
| Low WRAM | $1F0A | 1 | Palette group number. Splitter requests are nibble values. The service reads all eight bits then multiplies by two. | `83:FE3C`, `80:B528`, `80:B52B`, `80:B52E` |
| Low WRAM | $1F8F | 2 | Storm Tornado inventory word. Bit 14 is byte $1F90 bit 6 and selects the alternate group set on stage 06. | `80:B512`, `80:B515` |
| Low WRAM | $1F95 | 2 | Shotgun Ice inventory word. Bit 14 is byte $1F96 bit 6 and selects the alternate group set on stage 04. | `80:B51E`, `80:B521` |
| Low WRAM | $00A1 | 2 | Pending palette update storage. The variable-count service sets the low byte to one. The stage service increments the whole word. | `82:8069`, `80:B57F` |
| Low WRAM | $0300 + X | 2 | Destination word at a byte offset of twice the destination index plus twice the word number within the record. | `82:805A`, `80:B56D` |
| Splitter direct page | +$0B | 1 | Packed group selector, forward in bits 0 through 3 and reverse in bits 4 through 7. | `83:FDE4`, `83:FE38`, `83:FE3A` |
| Capsule window direct page | +$02 | 1 | Even dispatch offset. Value six selects the cleanup routine from the fourth program-bank word. | `83:F5B8`, `83:F5BA` |
| Stage service with D = 0 | +$00 | 2 | Group displacement in bytes. The extra $0A selects the second five entries without changing the raw selector. | `80:B532`, `80:B540` |
| Stage service with D = 0 | +$02 | 2 | Initially zero or ten bytes of directory adjustment. Reused for the remaining word count of each record. | `80:B500`, `80:B51A`, `80:B526`, `80:B530`, `80:B566`, `80:B574` |
| Stage service with D = 0 | +$10 | 2 | Short pointer to source words. PLB supplies bank $85 for the indirect indexed read. | `80:B54F`, `80:B561`, `80:B56B` |
| Stage service with D = 0 | +$12 | 2 | Contains $0085 after preparing a record. The short indirect source instruction obtains the bank from DBR. | `80:B554`, `80:B56B` |
| ROM bank $86 | $A260 + 2 * stage | 2 | Stage directory of relative byte offsets. At stages 04 and 06 the offsets are $0038 and $0056. Both use the same $A260 base as the following lookup. | `80:B53A`, `80:B53C`, `80:B540`, `80:B543` |
| Stage 04 group table in bank $86 | $A298 | 20 | Ten words relative to $A260. Ordinary group 0 and 4 share the list at $A4FF. Their alternate forms use different lists at $A50F and $A531, with five and three records respectively. | `80:B526`, `80:B53C`, `80:B543` |
| Stage 06 group table in bank $86 | $A2B6 | 20 | Ten words relative to $A260. Ordinary group 0 and 4 share the list at $A38D. Their alternate forms select $A3B0 and $A3BB, each with three records. | `80:B51A`, `80:B53C`, `80:B543` |
| Stage list in bank $86 | +$00 | 2 | Source address in bank $85, or $FFFF to end the list. Each accepted record advances by three bytes. | `80:B547`, `80:B54A`, `80:B54F`, `80:B579`, `80:B57B` |
| Stage list in bank $86 | +$02 | 1 | Destination word index, doubled to obtain X. This field is absent from the two-byte terminator. | `80:B556`, `80:B559`, `80:B55C` |
| Capsule restoration with D = 0 | +$10 | 2 | Short list cursor fetched from DBR:$8133 + $60 + 2 * stage. Cursor advances by four after each nonzero count. | `83:F66F`, `82:8021`, `82:8029`, `82:8035`, `82:8053` |
| Capsule restoration with D = 0 | +$14 | 3 | Long source pointer with the low word supplied by the record and the bank byte set to $85. | `82:802D`, `82:8040`, `82:8058` |
| Capsule restoration with D = 0 | +$00 | 2 | Count in words. The record provides a byte, with a zero high byte kept in scratch. Zero terminates the list. | `82:802F`, `82:8035`, `82:8037`, `82:8039`, `82:8061` |
| Restoration list in bank $86 | +$00 | 4 | A nonzero word count byte, a little-endian address at +1 and a destination word index byte at +3. A single zero count is sufficient to terminate. | `82:8035`, `82:803E`, `82:8044`, `82:8050` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:F5C3` | `6A F6` | `83` | `83:F66A` | `83:F5BA` | Program-bank word at offset six in the four-entry capsule window dispatch. Cleanup requests restoration followed by the current stage group. |
| `83:FE32` | `E4 FD` | `83` | `83:FDE4` | `83:FE31` | Extract the reverse group. |
| `83:FE40` | `F3 B4 80` | encoded | `80:B4F3` | `83:FE3F` | Run the splitter palette request. |
| `83:F673` | `11 80 82` | encoded | `82:8011` | `83:F672` | Apply the variable-count restoration list. |
| `83:F677` | `F3 B4 80` | encoded | `80:B4F3` | `83:F676` | Reapply the current stage group after restoration. |
| `83:F67B` | `98 83 82` | encoded | `82:8398` | `83:F67A` | Tail transfer after both requests. |
| `80:B4F9` | `FD B4` | `80` | `80:B4FD` | `80:B4F8` | Enter the local service with D set to zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:FE2F

Select a palette group from the reverse splitter action.

```asm
; Source    M   X   Instruction       Interpretation
83:FE2F  16   8   SEP #$30          ; The action enters with word A and byte indexes. Narrow both before reading the packed selector.
83:FE31   8   8   JSR $FDE4         ; Extract the high nibble using the same helper as the other splitter actions.
83:FE34   8   8   BRA $83:FE3C      ; Join the forward action at the common store.
```

### 83:FDE4

Decode the high nibble of the packed splitter argument.

```asm
; Source    M   X   Instruction       Interpretation
83:FDE4   8   8   LDA $0B           ; Read the argument from the current direct page before the service switches to D = 0.
83:FDE6   8   8   AND #$F0          ; Keep the four high bits.
83:FDE8   8   8   LSR A
83:FDE9   8   8   LSR A
83:FDEA   8   8   LSR A
83:FDEB   8   8   LSR A             ; The fourth logical shift leaves a group number from 0 through 15.
83:FDEC   8   8   RTS
```

### 83:FE36

Select the forward group and run the common request.

```asm
; Source    M   X   Instruction       Interpretation
83:FE36  16   8   SEP #$30          ; Narrow both registers before extracting the low nibble.
83:FE38   8   8   LDA $0B
83:FE3A   8   8   AND #$0F          ; Keep the low four bits for the forward direction.
83:FE3C   8   8   STA $1F0A         ; Write either nibble to the same one-byte selector.
83:FE3F   8   8   JSL $80B4F3       ; Call even if the selector was already set. The long wrapper restores caller widths and D.
83:FE43   8   8   RTS               ; Return to the splitter action dispatcher.
```

### 83:F5B8

Recover the second caller from the capsule window dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:F5B8   8   8   LDX $02           ; The active window uses its +$02 byte as an even offset.
83:F5BA   8   8   JMP ($F5BD,X)     ; The fourth word at offset $06 selects the cleanup routine in the program bank.
```

### 83:F66A

Reapply the stage palette after the capsule window closes.

```asm
; Source    M   X   Instruction       Interpretation
83:F66A   8   8   LDA $1F7A         ; Start from the one-byte stage number.
83:F66D   8   8   ASL A
83:F66E   8   8   CLC
83:F66F   8   8   ADC #$60          ; In byte arithmetic the first directory offset is $60 + 2 * stage.
83:F671   8   8   TAY
83:F672   8   8   JSL $828011       ; Apply a variable-length list, preserving the incoming widths and direct page.
83:F676   8   8   JSL $80B4F3       ; Now use the current group at $1F0A. There is no selector replacement between the calls.
83:F67A   8   8   JML $828398       ; Tail transfer to the actor cleanup service after both requests.
```

### 80:B4F3

Enter the stage service with the caller direct page saved.

```asm
; Source    M   X   Instruction       Interpretation
80:B4F3   8   8   PHD               ; The splitter and window paths both call with M8 and X8.
80:B4F4   8   8   PEA $0000
80:B4F7   8   8   PLD               ; Install D = 0 from the immediate word pushed by PEA.
80:B4F8   8   8   JSR $B4FD         ; The local routine saves and restores status internally.
80:B4FB   8   8   PLD               ; Restore the original direct page. PLD also sets N and Z.
80:B4FC   8   8   RTL
```

### 80:B4FD

Enable the alternate directory on stage 06 when its inventory word has bit 14 set.

```asm
; Source    M   X   Instruction       Interpretation
80:B4FD   8   8   PHP               ; Save status before widening the accumulator and both indexes.
80:B4FE   8   8   REP #$30          ; All BIT operands and table loads below are words.
80:B500  16  16   STZ $02           ; Initialize the alternate-set byte offset to zero.
80:B502  16  16   LDA $1F7A
80:B505  16  16   AND #$00FF        ; Discard the adjacent byte of the stage word fetch.
80:B508  16  16   CMP #$0004
80:B50B  16  16   BEQ $80:B51E      ; Stage 04 uses a different inventory word.
80:B50D  16  16   CMP #$0006
80:B510  16  16   BNE $80:B528      ; Every other stage besides 06 keeps the zero offset.
80:B512  16  16   BIT $1F8F         ; BIT reads the word beginning at $1F8F. V receives bit 6 of its high byte at $1F90.
80:B515  16  16   BVC $80:B528      ; Skip the alternate set when that Storm Tornado ownership flag is clear.
80:B517  16  16   LDA #$000A
80:B51A  16  16   STA $02           ; Add ten bytes to the selector offset, equivalent to five words.
80:B51C  16  16   BRA $80:B528      ; Continue at the shared group calculation.
```

### 80:B51E

Apply the analogous stage 04 ownership gate.

```asm
; Source    M   X   Instruction       Interpretation
80:B51E  16  16   BIT $1F95         ; BIT reads the Shotgun Ice word at $1F95. Its bit 14 resides at $1F96 bit 6.
80:B521  16  16   BVC $80:B528      ; V clear leaves the initial zero offset. The weapon energy value is immaterial.
80:B523  16  16   LDA #$000A
80:B526  16  16   STA $02           ; Select the second set of five entries with a byte offset of ten.
```

### 80:B528

Resolve both byte offsets relative to the same directory base.

```asm
; Source    M   X   Instruction       Interpretation
80:B528  16  16   LDA $1F0A
80:B52B  16  16   AND #$00FF        ; Use the full low selector byte here. Only the splitter has already narrowed it to a nibble.
80:B52E  16  16   ASL A
80:B52F  16  16   CLC
80:B530  16  16   ADC $02
80:B532  16  16   STA $00           ; Save 2 * selector + alternateOffset. The selector itself remains unchanged.
80:B534  16  16   LDA $1F7A
80:B537  16  16   AND #$00FF
80:B53A  16  16   ASL A
80:B53B  16  16   TAY               ; Use twice the stage byte as an index into the first word table.
80:B53C  16  16   LDA $A260,Y       ; Read the stage-relative byte offset at DBR:$A260 + Y. Reset selects DBR $86.
80:B53F  16  16   CLC
80:B540  16  16   ADC $00           ; Add the group displacement without scaling the stage offset again.
80:B542  16  16   TAY
80:B543  16  16   LDA $A260,Y       ; Read the second relative byte offset from the same base plus the combined index.
80:B546  16  16   TAY               ; Y now locates a record list relative to $86A260. Its address may be odd.
```

### 80:B547

Process three-byte stage records and copy sixteen words per nonterminal record.

```asm
; Source    M   X   Instruction       Interpretation
80:B547  16  16   LDA $A260,Y       ; Read the source address word at the current list offset.
80:B54A  16  16   CMP #$FFFF
80:B54D  16  16   BEQ $80:B57F      ; A $FFFF word ends the list immediately. The destination byte is never needed for the terminator.
80:B54F  16  16   STA $10           ; Save the source address word for a short indirect indexed load.
80:B551  16  16   LDA #$0085
80:B554  16  16   STA $12           ; Write $0085 in scratch. The later ($10),Y uses DBR as its bank, independent of $12.
80:B556  16  16   LDA $A262,Y       ; Read at record offset two. Only the low byte is a destination index.
80:B559  16  16   AND #$00FF
80:B55C  16  16   ASL A
80:B55D  16  16   TAX               ; X = twice that byte, the destination byte offset into the WRAM buffer.
80:B55E  16  16   PEA $8685         ; Push $86 then $85. These supply the two PLB operations in reverse order.
80:B561  16  16   PLB               ; Set DBR to $85 for the source and its low-address WRAM mirror for the destination.
80:B562  16  16   PHY               ; Save the cursor while Y becomes a source byte offset.
80:B563  16  16   LDA #$0010
80:B566  16  16   STA $02           ; Reuse the earlier alternate-set scratch as a word counter initialized to 16.
80:B568  16  16   LDY #$0000
80:B56B  16  16   LDA ($10),Y       ; Read one word at DBR = $85 with a two-byte pointer and Y = 0, 2, ..., 30.
80:B56D  16  16   STA $0300,X       ; Store that word at $0300 + X. Two increments advance each byte index by two.
80:B570  16  16   INX
80:B571  16  16   INX
80:B572  16  16   INY
80:B573  16  16   INY
80:B574  16  16   DEC $02           ; Decrement a word, once per transfer.
80:B576  16  16   BNE $80:B56B      ; Repeat until sixteen words have been copied.
80:B578  16  16   PLY               ; Restore the list cursor. Three increments advance past two address bytes and one destination byte.
80:B579  16  16   INY
80:B57A  16  16   INY
80:B57B  16  16   INY
80:B57C  16  16   PLB               ; Pop the constant $86 as the next record bank.
80:B57D  16  16   BRA $80:B547      ; Check the next source word for the terminator.
```

### 80:B57F

Signal the stage update once per terminated list.

```asm
; Source    M   X   Instruction       Interpretation
80:B57F  16  16   INC $00A1         ; Increment a 16-bit value at $00A1 even if the very first source word ended the list.
80:B582  16  16   PLP               ; Restore the saved caller status including M and X.
```

### 80:B583

Return to the long wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:B583   8   8   RTS               ; For the two long callers the restored widths are both eight bits.
```

### 82:8011

Prepare the variable-count restoration service used before the stage reload.

```asm
; Source    M   X   Instruction       Interpretation
82:8011   8   8   PHP               ; Save status and D from the window caller.
82:8012   8   8   PHD
82:8013   8   8   SEP #$20
82:8015   8   8   REP #$10          ; With A still a byte, widen only X and Y for the directory access.
82:8017   8  16   STZ $0002         ; Clear the two bytes of the additional destination offset separately.
82:801A   8  16   STZ $0003
82:801D   8  16   PEA $0000
82:8020   8  16   PLD               ; Use D = 0 for the following pointer and counter scratch.
82:8021   8  16   LDA $8133,Y       ; Fetch the low address byte using the caller-supplied byte index Y.
82:8024   8  16   STA $10           ; Begin a two-byte pointer to the variable-length list.
82:8026   8  16   LDA $8134,Y
82:8029   8  16   STA $11           ; The high byte completes an absolute address interpreted in DBR $86.
82:802B   8  16   LDA #$85
82:802D   8  16   STA $16           ; Set the bank byte of the separate, long payload pointer to $85.
82:802F   8  16   STZ $01           ; Keep the high byte of the copy count zero.
```

### 82:8031

Read a byte count and process four-byte records until the count is zero.

```asm
; Source    M   X   Instruction       Interpretation
82:8031   8  16   SEP #$30          ; Force both widths to eight on every new record. Loop back from the word copy also enters here.
82:8033   8   8   LDY #$00
82:8035   8   8   LDA ($10),Y       ; Read the byte at the list cursor through a DBR-relative pointer.
82:8037   8   8   BEQ $82:8067      ; A zero count ends this list without reading an address.
82:8039   8   8   STA $00           ; Store the low byte of the positive word count.
82:803B   8   8   INY
82:803C   8   8   REP #$31          ; Select word A and indexes and clear carry. Y is now one.
82:803E  16  16   LDA ($10),Y
82:8040  16  16   STA $14           ; Complete the long source pointer from the record address word and the previously installed bank.
82:8042  16  16   INY
82:8043  16  16   INY
82:8044  16  16   LDA ($10),Y       ; At displacement three only the low byte of the word is retained.
82:8046  16  16   AND #$00FF
82:8049  16  16   ASL A
82:804A  16  16   CLC
82:804B  16  16   ADC $02           ; Add the zeroed byte displacement to the doubled destination index.
82:804D  16  16   TAX
82:804E  16  16   LDA $10
82:8050  16  16   ADC #$0004        ; The preceding addition of a doubled byte to zero leaves carry clear. Advance the cursor by four bytes.
82:8053  16  16   STA $10           ; Save the next record pointer before reusing Y.
82:8055  16  16   LDY #$0000
82:8058  16  16   LDA [$14],Y       ; This helper uses a long indirect load through $14 through $16 with Y as byte offset.
82:805A  16  16   STA $0300,X       ; Write a word into the same low WRAM buffer used by the stage service.
82:805D  16  16   INY
82:805E  16  16   INY
82:805F  16  16   INX
82:8060  16  16   INX
82:8061  16  16   DEC $00           ; Count down one word for each two-byte step of X and Y.
82:8063  16  16   BNE $82:8058      ; Repeat with the advanced source and destination indexes.
82:8065  16  16   BRA $82:8031      ; Fetch the next count under byte widths.
```

### 82:8067

Finish the variable-count request.

```asm
; Source    M   X   Instruction       Interpretation
82:8067   8   8   LDA #$01
82:8069   8   8   STA $A1           ; Write one byte equal to one at $A1. The subsequent stage service increments the full word.
82:806B   8   8   PLD               ; Restore the caller direct page.
82:806C   8   8   PLP               ; Restore the saved status including the original byte widths.
```

### 82:806D

Return to the capsule cleanup.

```asm
; Source    M   X   Instruction       Interpretation
82:806D   8   8   RTL               ; The next instruction on this path is the stage palette request at $83F676.
```

## Sources

- `docs/parity/native-code/x1/x1-camera-lock.md`
- `docs/parity/native-code/x1/x1-capsule.md`
- `docs/parity/native-code/x1/x1-stage-variant.md`
- `docs/parity/native-code/x1/x1-map-animation.md`
- `docs/levels/native-level-animation.md`
- `XSharp/Engine/IO/JsonLevelLoader.cs`

## Open questions

- The reset data bank and the fixed $86 left by each nonempty stage record support the $86 directory interpretation. Bank preservation through every caller and interrupt was not measured. A first-record terminator bypasses both PLB instructions.
- The directory supports ten consecutive entries at stages 04 and 06, with five ordinary and five alternate choices. The service accepts an entire selector byte. Validity of larger selectors on all routes, malformed list behavior and alternate ROM revisions were not tested.
- The level loader reads a weapon binding and alternate palette names. Native code updates only the listed spans, including repeated requests for identical selectors. Equivalence across arbitrary changes of selector, dialogue cleanup and resource aliases needs runtime checks.
- The pending word at $00A1 is written with different widths by the two helpers. Its downstream consumption, transfer timing and high-byte use are outside this review. No visual content or emulator output was inspected.
