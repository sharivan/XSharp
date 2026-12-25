# X1 — Pause opening, cursor search and selection on close

Mega Man X USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The pause dispatcher installs direct page $1EC8 and uses two even byte offsets for main phase and active substate. The cursor starts at half the equipped weapon byte. An update crosses columns before applying Up or Down, compares only the final candidate and gives reserve use priority over Start. Closing compares the final cursor to the equipped row. Every different row triggers cleanup of selected slot fields before the weapon-range check, even when a reserve or Escape leaves the weapon unchanged. The implementation has separate cursor and preview fields. A separate arithmetic check of the decoded search rules matched all 252 retained X1 navigation transitions. This was a static review with existing fixtures.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Pause direct page $1EC8 | +$01 | 1 | Even main offset. Zero initializes, two fades, four operates and six closes. | `80:C433`, `80:C442`, `80:C4B2`, `80:C4EB`, `80:C734`, `80:C736`, `80:C56B` |
| Pause direct page $1EC8 | +$02 | 1 | Even active substate. Zero navigates and two transfers reserve energy. | `80:C436`, `80:C4F4`, `80:C6F9`, `80:C77D`, `80:C56D` |
| Pause direct page $1EC8 | +$05 | 2 | Saved stage X word. | `80:C475`, `80:C529` |
| Pause direct page $1EC8 | +$08 | 2 | Saved stage Y word. | `80:C47A`, `80:C531` |
| Pause direct page $1EC8 | +$0A | 1 | Committed cursor at $1ED2. Rows zero through eight are weapons, nine is Escape and 10 through 13 are reserves. | `80:C49E`, `80:C695`, `80:C6BC`, `80:C716`, `80:C747`, `80:C783`, `80:C786`, `80:CE42` |
| Pause direct page $1EC8 | +$0B | 1 | Working cursor at $1ED3. Crossing writes are visible to the vertical search on the same update. | `80:C697`, `80:C79D`, `80:C809`, `80:C80C`, `80:C869`, `80:C86C`, `80:C8D8`, `80:C6B6` |
| Pause direct page $1EC8 | +$0E | 1 | Initial right-column candidate for the crossing cycle guard. | `80:C7A6`, `80:C7BD` |
| Pause direct page $1EC8 | +$0F | 1 | Saved search candidate during availability tests. | `80:C7A8`, `80:C7CB`, `80:C807`, `80:C81B`, `80:C836`, `80:C84C`, `80:C867`, `80:C87B`, `80:C896`, `80:C8AC`, `80:C8D6` |
| Pause direct page $1EC8 | +$10 | 1 | Transfer countdown initialized and reloaded to four. | `80:C6FD`, `80:C739`, `80:C73F` |
| Pause direct page $1EC8 | +$11 | 1 | One or two HP per step, calculated at activation from the low nibble of the HP-indexed byte. | `80:C701`, `80:C70C`, `80:C758` |
| Pause direct page $1EC8 | +$21 | 1 | Pending exit flag. Cleared by word initialization and incremented only on accepted Escape. | `80:C464`, `80:C721`, `80:C50B`, `80:C564` |
| X1 low RAM | $0BE3 | 1 | Mapped high press byte. Masks $03, $08, $04, $40 and $10 govern crossing, Up, Down, reserve use and Start. | `80:9E8A`, `80:C699`, `80:C6A3`, `80:C6DC`, `80:C70F` |
| X1 low RAM | $0BDB | 1 | Equipped weapon as an even offset. Opening and transfer completion halve it. Closing doubles a changed weapon cursor. | `80:C49A`, `80:C77F`, `80:CE3E`, `80:CE50`, `80:CE85` |
| X1 low RAM | $0BCF | 1 | Player HP masked with $7F before comparison to capacity at $1F9A. | `80:9E83`, `80:C6E9`, `80:C74D`, `80:C762` |
| X1 low RAM | $1F83 | 4 | Reserve bytes indexed by cursor minus ten. Availability uses bit 7 and low six bits where tested. Debit changes the whole byte and completion tests the low nibble. The initial gain lookup may lie outside this array. | `80:C7E6`, `80:C7F6`, `80:C85A`, `80:C8BA`, `80:C8C9`, `80:C703`, `80:C76A`, `80:C770` |
| X1 low RAM | $1F88 | 16 | Eight entries at stride two. The first byte carries availability in bit 6. Escape uses the same bytes via $1F86 plus twice the stage. | `80:C7AD`, `80:C7D0`, `80:C820`, `80:C83F`, `80:C880`, `80:C89F`, `80:C95D` |
| X1 low RAM | $1F98 | 1 | Additional availability byte reached by the row-nine index. The stage-exit check is independent. | `80:951E`, `80:C7AD`, `80:C83F`, `80:C89F` |
| X1 low RAM | $1F24 | 1 | One on admission. Closing sets bit 7, preserves the pending exit bit in bit 0 and adds bit 6 on a weapon change. | `80:9E98`, `80:C568`, `80:CE80` |
| X1 low RAM | $1F3B | 1 | A nonzero byte suppresses the opening check. | `80:9E7E` |
| X1 low RAM | $0AA1 | 7 | First of seven saved records. The cursor pointer uses the word at +3 and bank $86 at +5, with another $86 at +6. | `80:C971`, `80:C97F`, `80:C4A0`, `80:C4A5`, `80:C4AA`, `80:C78F`, `80:C796`, `80:C799` |
| ROM bank $86 | $A03F | 28 | Fourteen little-endian words, indexed by twice the cursor. Reserve addresses are not in ascending cursor order. | `80:C78C`, `80:C78F`, `80:C796` |
| ROM bank $86 | $BAB8 | 9 | One parameter byte per accepted weapon row. | `80:CE70`, `80:CE72`, `80:CE75` |
| X1 low RAM | $0000 | 32 | Up to 16 record addresses in ascending order. The consumer traverses the words in reverse. | `84:AC86`, `80:CEA5` |
| Slot $1628 plus $30 times index 0 through 15 | +$0A | 1 | Type byte checked after a nonzero occupancy word. Types 1, 2, 4, 5 and $0B enter the list. | `84:AC72`, `84:AC77`, `84:AC7B`, `84:AC7F` |
| Slot from scratch list | +$28 | 1 | Cleared for each listed record on a differing cursor before the final weapon range check. | `80:CEA8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:C44C` | `54 C4` | `80` | `80:C454` | `80:C444` | Setup through the bank $80 phase table. |
| `80:C44E` | `DC C4` | `80` | `80:C4DC` | `80:C444` | Opening brightness ramp through the bank $80 phase table. |
| `80:C450` | `F1 C4` | `80` | `80:C4F1` | `80:C444` | Active page through the bank $80 phase table. |
| `80:C452` | `03 C5` | `80` | `80:C503` | `80:C444` | Stage restore and final selection through the bank $80 phase table. |
| `80:C4F9` | `FD C4` | `80` | `80:C4FD` | `80:C4F6` | Active substate zero selects ordinary input. |
| `80:C4FB` | `39 C7` | `80` | `80:C739` | `80:C4F6` | Active substate two selects reserve transfer. |
| `80:911D` | `7E 9E` | `80` | `80:9E7E` | `80:911C` | First pause admission call. |
| `80:9AA1` | `7E 9E` | `80` | `80:9E7E` | `80:9AA0` | Second pause admission call. |
| `80:917A` | `3A C4` | `80` | `80:C43A` | `80:9179` | First stage path into the page dispatcher. |
| `80:9B37` | `3A C4` | `80` | `80:C43A` | `80:9B36` | Second stage path into the same dispatcher. |
| `80:9EC0` | `31 C4` | `80` | `80:C431` | `80:9EBF` | Reset both phase bytes. |
| `80:C485` | `6E C9` | `80` | `80:C96E` | `80:C484` | Save the seven cursor records. |
| `80:C498` | `90 C5` | `80` | `80:C590` | `80:C497` | Blocking menu load. |
| `80:C4AE` | `86 C7` | `80` | `80:C786` | `80:C4AD` | Initial cursor record. |
| `80:C4E6` | `79 89` | `80` | `80:8979` | `80:C4E5` | Opening brightness service. |
| `80:C500` | `95 C6` | `80` | `80:C695` | `80:C4FF` | Active navigation and actions. |
| `80:C6A1` | `9D C7` | `80` | `80:C79D` | `80:C6A0` | Shared horizontal search. |
| `80:C6AF` | `0C C8` | `80` | `80:C80C` | `80:C6AE` | Up search takes priority. |
| `80:C6B4` | `6C C8` | `80` | `80:C86C` | `80:C6B3` | Down search with Up clear. |
| `80:C6CE` | `11 80 82` | encoded | `82:8011` | `80:C6CD` | Preview a changed weapon cursor. |
| `80:C6DA` | `86 C7` | `80` | `80:C786` | `80:C6D9` | Rebuild the final cursor record. |
| `80:C71D` | `52 C9` | `80` | `80:C952` | `80:C71C` | Test Escape eligibility. |
| `80:C576` | `3E CE` | `80` | `80:CE3E` | `80:C575` | Apply the choice during close. |
| `80:CE47` | `97 CE` | `80` | `80:CE97` | `80:CE46` | Run cleanup before checking the weapon range. |
| `80:CE91` | `11 80 82` | encoded | `82:8011` | `80:CE90` | Restore the equipped preview. |
| `80:CE98` | `63 AC 84` | encoded | `84:AC63` | `80:CE97` | Gather up to sixteen occupied record bases. |
| `86:A03F` | `5B A0` | `86` | `86:A05B` | `80:C78C` | Cursor 0 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |
| `86:A041` | `65 A0` | `86` | `86:A065` | `80:C78C` | Cursor 1 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |
| `86:A043` | `6F A0` | `86` | `86:A06F` | `80:C78C` | Cursor 2 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |
| `86:A045` | `79 A0` | `86` | `86:A079` | `80:C78C` | Cursor 3 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |
| `86:A047` | `83 A0` | `86` | `86:A083` | `80:C78C` | Cursor 4 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |
| `86:A049` | `8D A0` | `86` | `86:A08D` | `80:C78C` | Cursor 5 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |
| `86:A04B` | `97 A0` | `86` | `86:A097` | `80:C78C` | Cursor 6 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |
| `86:A04D` | `A1 A0` | `86` | `86:A0A1` | `80:C78C` | Cursor 7 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |
| `86:A04F` | `AB A0` | `86` | `86:A0AB` | `80:C78C` | Cursor 8 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |
| `86:A051` | `B5 A0` | `86` | `86:A0B5` | `80:C78C` | Cursor 9 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |
| `86:A053` | `BF A0` | `86` | `86:A0BF` | `80:C78C` | Cursor 10 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |
| `86:A055` | `D9 A0` | `86` | `86:A0D9` | `80:C78C` | Cursor 11 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |
| `86:A057` | `CC A0` | `86` | `86:A0CC` | `80:C78C` | Cursor 12 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |
| `86:A059` | `E6 A0` | `86` | `86:A0E6` | `80:C78C` | Cursor 13 selects this word. The service copies it to $0AA4 and supplies the bank at $80:C796. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:8979

Apply the opening brightness ramp in direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
80:8979   8   8   SEP #$30          ; Force byte accumulator and indices.
80:897B   8   8   LDA $B3
80:897D   8   8   CMP #$0F
80:897F   8   8   BEQ $80:8994      ; Brightness 15 returns. Below 15 the compare clears carry for the addition.
80:8981   8   8   TYA
80:8982   8   8   ADC $B3           ; Add Y, two on this path.
80:8984   8   8   AND #$7F          ; Remove the forced-blank bit.
80:8986   8   8   CMP #$0F
80:8988   8   8   BCC $80:898C      ; Keep values below 15.
80:898A   8   8   LDA #$0F          ; Clamp to 15.
80:898C   8   8   STA $B3           ; Publish the next brightness.
80:898E   8   8   TXA
80:898F   8   8   JSR $810C         ; Wait with the argument from X, one on this path.
80:8992   8   8   BRA $80:8979      ; Repeat until brightness reaches 15.
```

### 80:8994

Return from the completed ramp.

```asm
; Source    M   X   Instruction       Interpretation
80:8994   8   8   RTS               ; The caller restores the menu direct page.
```

### 80:911C

First gameplay admission site.

```asm
; Source    M   X   Instruction       Interpretation
80:911C   8   8   JSR $9E7E         ; Call the Start gate in the current program bank.
```

### 80:9179

First gameplay dispatch site.

```asm
; Source    M   X   Instruction       Interpretation
80:9179   8   8   JMP $C43A         ; Tail jump to the pause page dispatcher.
```

### 80:951C

Establish the extra availability byte for row nine.

```asm
; Source    M   X   Instruction       Interpretation
80:951C   8   8   LDA #$40          ; Load the availability mask.
80:951E   8   8   STA $1F98         ; Set $1F98 to $40. The independent Escape action check still applies.
```

### 80:9AA0

Second gameplay admission site.

```asm
; Source    M   X   Instruction       Interpretation
80:9AA0   8   8   JSR $9E7E         ; Use the same opening conditions.
```

### 80:9B36

Second gameplay dispatch site.

```asm
; Source    M   X   Instruction       Interpretation
80:9B36   8   8   JMP $C43A         ; Use the same menu record and dispatcher.
```

### 80:9E7E

Admit Start only when the pause gate is clear and the player has HP.

```asm
; Source    M   X   Instruction       Interpretation
80:9E7E   8   8   LDA $1F3B
80:9E81   8   8   BNE $80:9EC2      ; Any nonzero $1F3B vetoes opening.
80:9E83   8   8   LDA $0BCF
80:9E86   8   8   AND #$7F          ; Use the low seven bits of player HP.
80:9E88   8   8   BEQ $80:9EC2      ; Zero HP prevents opening.
80:9E8A   8   8   LDA $0BE3
80:9E8D   8   8   AND #$10          ; Test bit 4 of the mapped high byte.
80:9E8F   8   8   BEQ $80:9EC2      ; Reject an update without a new Start press.
80:9E91   8   8   LDA #$F1
80:9E93   8   8   JSR $888B         ; Issue the initial transition request.
80:9E96   8   8   LDA #$01
80:9E98   8   8   STA $1F24         ; Store $01 at $1F24 before the transition.
80:9E9B   8   8   JSR $9EC3         ; Run the context backup.
80:9E9E   8   8   JSR $D585         ; Call the common update service.
80:9EA1   8   8   LDA #$F1
80:9EA3   8   8   JSR $888B         ; Issue the transition request again.
80:9EA6   8   8   LDX #$01
80:9EA8   8   8   LDY #$02
80:9EAA   8   8   JSR $899B         ; Fade the stage with wait argument one and brightness step two.
80:9EAD   8   8   LDA #$42
80:9EAF   8   8   JSR $814E         ; Call the next setup service with A equal to $42.
80:9EB2   8   8   LDA $0BA1
80:9EB5   8   8   STA $D7           ; Save $0BA1 in direct-page scratch.
80:9EB7   8   8   STZ $0BA1         ; Clear the source byte for the menu context.
80:9EBA   8   8   LDY #$80
80:9EBC   8   8   JSR $8867         ; Run the transition service with Y equal to $80.
80:9EBF   8   8   JMP $C431         ; Reset both menu state bytes by tail jump. This admission call does not run the page initializer.
```

### 80:9EC2

Reject a pause request.

```asm
; Source    M   X   Instruction       Interpretation
80:9EC2   8   8   RTS               ; All three admission failures arrive before the transition writes.
```

### 80:C431

Prepare the pause record independently of the caller direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:C431   8   8   SEP #$30          ; Select byte widths.
80:C433   8   8   STZ $1EC9         ; Clear the main phase.
80:C436   8   8   STZ $1ECA         ; Clear the active substate.
80:C439   8   8   RTS               ; The next dispatcher call enters setup.
```

### 80:C43A

Select a main phase by an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
80:C43A   8   8   PHP               ; Save incoming status.
80:C43B   8   8   PHD               ; Save the caller direct page.
80:C43C   8   8   SEP #$30          ; Force M8/X8 before reading the adjacent phase bytes.
80:C43E   8   8   PEA $1EC8         ; Push the pause record base.
80:C441   8   8   PLD               ; Install direct page $1EC8.
80:C442   8   8   LDX $01           ; Read the phase byte alone.
80:C444   8   8   JSR ($C44C,X)     ; Index four program-bank words by offsets 0, 2, 4 or 6 without an explicit range check.
80:C447   8   8   PLD               ; Restore the original direct page.
80:C448   8   8   PLP               ; Restore caller status before the fixed-width jump.
```

### 80:C449

Join the common return path.

```asm
; Source    M   X   Instruction       Interpretation
80:C449   8   8   JMP $D585         ; The jump encoding is independent of restored register widths. Byte-mode entry is shown.
```

### 80:C454

Save stage context and initialize the main page.

```asm
; Source    M   X   Instruction       Interpretation
80:C454   8   8   REP #$30          ; Use word counts and address registers for the block move.
80:C456  16  16   PHB               ; Save DBR.
80:C457  16  16   LDX #$0300
80:C45A  16  16   LDY #$C000
80:C45D  16  16   LDA #$00FF
80:C460  16  16   MVN $00,$7F       ; Copy 256 bytes from $00:0300 to $7F:C000. The encoded operand gives the destination bank first.
80:C463  16  16   PLB               ; Restore DBR.
80:C464  16  16   STZ $21           ; Clear the word starting at the pending exit byte.
80:C466  16  16   STZ $00B4         ; Clear four scroll words from $00B4 through $00BB.
80:C469  16  16   STZ $00B6
80:C46C  16  16   STZ $00B8
80:C46F  16  16   STZ $00BA
80:C472  16  16   LDA $1E4D
80:C475  16  16   STA $05           ; Preserve the X word from $1E4D.
80:C477  16  16   LDA $1E50
80:C47A  16  16   STA $08           ; Preserve the Y word from $1E50.
80:C47C  16  16   STZ $1E4D         ; Clear the original stage X and Y words.
80:C47F  16  16   STZ $1E50
80:C482  16  16   SEP #$30          ; Return to byte widths.
80:C484   8   8   JSR $C96E         ; Back up the records needed by the menu.
80:C487   8   8   JSR $C9AE         ; Save the next context fields.
80:C48A   8   8   LDA #$04
80:C48C   8   8   STA $1F11         ; Set both $1F11 and $1F12 to four.
80:C48F   8   8   STA $1F12
80:C492   8   8   LDA #$06
80:C494   8   8   STA $1F10         ; Set $1F10 to six.
80:C497   8   8   JSR $C590         ; Complete the blocking page load before selecting the cursor.
80:C49A   8   8   LDA $0BDB         ; Read the equipped weapon offset.
80:C49D   8   8   LSR A             ; Halve the offset to obtain the initial row.
80:C49E   8   8   STA $0A           ; Set the committed cursor at $1ED2.
80:C4A0   8   8   INC $0AA1         ; Increment the first record byte.
80:C4A3   8   8   LDA #$01
80:C4A5   8   8   STA $0AA2         ; Initialize $0AA2 to one.
80:C4A8   8   8   LDA #$26
80:C4AA   8   8   STA $0AA3         ; Set $0AA3 to $26.
80:C4AD   8   8   JSR $C786         ; Resolve the initial cursor record pointer.
80:C4B0   8   8   LDA #$02
80:C4B2   8   8   STA $01           ; Set phase two for the next call.
80:C4B4   8   8   PHB               ; Preserve DBR across the backup.
80:C4B5   8   8   REP #$30
80:C4B7  16  16   LDX #$1928
80:C4BA  16  16   LDY #$BB00
80:C4BD  16  16   LDA #$009F
80:C4C0  16  16   MVN $00,$7F       ; Save 160 bytes from $00:1928 at $7F:BB00.
80:C4C3  16  16   SEP #$30
80:C4C5   8   8   PLB               ; Restore DBR.
80:C4C6   8   8   LDY #$14
80:C4C8   8   8   JSL $808A7B       ; Invoke the setup service with Y equal to $14.
80:C4CC   8   8   STZ $1929         ; Clear four initialization bytes spaced $20 apart.
80:C4CF   8   8   STZ $1949
80:C4D2   8   8   STZ $1969
80:C4D5   8   8   STZ $1989
80:C4D8   8   8   JSR $C8DB         ; Update the menu records once.
80:C4DB   8   8   RTS               ; Return through the primary dispatcher.
```

### 80:C4DC

Finish the brightness ramp before processing commands.

```asm
; Source    M   X   Instruction       Interpretation
80:C4DC   8   8   PHD               ; Save the menu direct page.
80:C4DD   8   8   PEA $0000
80:C4E0   8   8   PLD               ; Use direct page zero for the brightness helper.
80:C4E1   8   8   LDX #$01
80:C4E3   8   8   LDY #$02
80:C4E5   8   8   JSR $8979         ; Run the blocking ramp with wait parameter one and increment two.
80:C4E8   8   8   PLD               ; Recover the menu direct page.
80:C4E9   8   8   LDA #$04
80:C4EB   8   8   STA $01           ; Make phase four active.
80:C4ED   8   8   JSR $C8DB         ; Update the menu records.
80:C4F0   8   8   RTS               ; Return without processing navigation on this call.
```

### 80:C4F1

Select navigation or transfer.

```asm
; Source    M   X   Instruction       Interpretation
80:C4F1   8   8   JSR $C8DB         ; Refresh the menu records first.
80:C4F4   8   8   LDX $02           ; Use the active substate as a byte offset.
80:C4F6   8   8   JMP ($C4F9,X)     ; Jump through the two words at $80:C4F9. The handler returns to the primary caller.
```

### 80:C4FD

Process active-page input.

```asm
; Source    M   X   Instruction       Interpretation
80:C4FD   8   8   SEP #$30          ; Normalize to M8/X8.
80:C4FF   8   8   JSR $C695         ; Resolve directional input and button priority.
80:C502   8   8   RTS               ; Return through the primary dispatcher.
```

### 80:C503

Choose the exit fade.

```asm
; Source    M   X   Instruction       Interpretation
80:C503   8   8   LDY #$FF
80:C505   8   8   LDA #$FE
80:C507   8   8   JSL $80887F       ; Issue the transition request.
80:C50B   8   8   LDA $21
80:C50D   8   8   BEQ $80:C51A      ; Zero pending exit selects normal resume.
80:C50F   8   8   PHD               ; Save the menu direct page.
80:C510   8   8   PEA $0000
80:C513   8   8   PLD               ; Switch to direct page zero.
80:C514   8   8   JSR $8995         ; Call the alternate fade entry for a stage exit.
80:C517   8   8   PLD               ; Recover the menu direct page.
80:C518   8   8   BRA $80:C527      ; Join the common restoration path.
```

### 80:C51A

Restore the stage and apply the final selection after resetting the phase bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:C51A   8   8   PHD               ; Save the menu direct page for normal resume.
80:C51B   8   8   PEA $0000
80:C51E   8   8   PLD               ; Install direct page zero.
80:C51F   8   8   LDX #$01
80:C521   8   8   LDY #$02
80:C523   8   8   JSR $899B         ; Run the ordinary fade with X equal to one and Y equal to two.
80:C526   8   8   PLD               ; Restore the menu direct page.
80:C527   8   8   REP #$20          ; Use word copies for coordinates.
80:C529  16   8   LDA $05
80:C52B  16   8   STA $1E4D         ; Restore X to the stage and its scroll mirror.
80:C52E  16   8   STA $00B4
80:C531  16   8   LDA $08
80:C533  16   8   STA $1E50         ; Restore Y to the stage and its scroll mirror.
80:C536  16   8   STA $00B6
80:C539  16   8   LDA $1E8D
80:C53C  16   8   STA $00B8         ; Restore the second X mirror.
80:C53F  16   8   LDA $1E90
80:C542  16   8   STA $00BA         ; Restore the second Y mirror.
80:C545  16   8   SEP #$20
80:C547   8   8   LDA #$04
80:C549   8   8   STA $1F11         ; Set both transition bytes to four.
80:C54C   8   8   STA $1F12
80:C54F   8   8   PHD
80:C550   8   8   PEA $0000
80:C553   8   8   PLD               ; Install direct page zero temporarily.
80:C554   8   8   JSR $D585         ; Call the common update.
80:C557   8   8   PLD               ; Recover the menu direct page.
80:C558   8   8   STZ $1F11         ; Clear the three transition bytes.
80:C55B   8   8   STZ $1F12
80:C55E   8   8   STZ $1F10
80:C561   8   8   JSR $C617         ; Restore stage resources.
80:C564   8   8   LDA $21
80:C566   8   8   ORA #$80
80:C568   8   8   STA $1F24         ; Publish bit 7 with the pending exit flag.
80:C56B   8   8   STZ $01           ; Clear the phase.
80:C56D   8   8   STZ $02           ; Clear the active substate while retaining the cursor.
80:C56F   8   8   JSR $C99B         ; Restore the backed-up records.
80:C572   8   8   JSR $CA31         ; Restore the remaining menu context.
80:C575   8   8   JSR $CE3E         ; Apply the final choice on both normal and Escape paths.
80:C578   8   8   LDA #$01
80:C57A   8   8   TSB $00A1         ; Set bit zero in $00A1.
80:C57D   8   8   PHB               ; Preserve DBR over the transfer.
80:C57E   8   8   REP #$30
80:C580  16  16   LDX #$BB00
80:C583  16  16   LDY #$1928
80:C586  16  16   LDA #$009F
80:C589  16  16   MVN $7F,$00       ; Copy 160 bytes from $7F:BB00 back to $00:1928.
80:C58C  16  16   SEP #$30
80:C58E   8   8   PLB               ; Restore DBR.
80:C58F   8   8   RTS               ; Return through the phase dispatcher.
```

### 80:C695

Process crossing before vertical movement.

```asm
; Source    M   X   Instruction       Interpretation
80:C695   8   8   LDA $0A           ; Read the committed cursor.
80:C697   8   8   STA $0B           ; Initialize the working candidate.
80:C699   8   8   LDA $0BE3         ; Read the high byte of mapped presses.
80:C69C   8   8   BIT #$03
80:C69E   8   8   BEQ $80:C6A3      ; Skip crossing if neither horizontal bit is set.
80:C6A0   8   8   JSR $C79D         ; Left, Right and both together use one crossing operation.
80:C6A3   8   8   LDA $0BE3         ; Read the same input byte again.
80:C6A6   8   8   BIT #$0C
80:C6A8   8   8   BEQ $80:C6B6      ; No vertical input ends navigation.
80:C6AA   8   8   BIT #$08
80:C6AC   8   8   BEQ $80:C6B3      ; Without Up the remaining input must be Down.
80:C6AE   8   8   JSR $C80C         ; Up wins when both vertical bits are set.
80:C6B1   8   8   BRA $80:C6B6      ; Skip Down after Up.
```

### 80:C6B3

Publish the final row while retaining previews on nonweapon choices.

```asm
; Source    M   X   Instruction       Interpretation
80:C6B3   8   8   JSR $C86C         ; Apply Down after any crossing.
80:C6B6   8   8   LDA $0B
80:C6B8   8   8   CMP $0A           ; Compare the final candidate with the original cursor.
80:C6BA   8   8   BEQ $80:C6D9      ; An unchanged row skips preview replacement and movement notification.
80:C6BC   8   8   STA $0A           ; Publish the cursor before testing action buttons.
80:C6BE   8   8   CMP #$09
80:C6C0   8   8   BCS $80:C6D3      ; Rows 9 through 13 retain the previous preview.
80:C6C2   8   8   REP #$30          ; Widen A and Y for the request.
80:C6C4  16  16   AND #$00FF        ; Ignore the hidden high accumulator byte.
80:C6C7  16  16   ASL A
80:C6C8  16  16   CLC
80:C6C9  16  16   ADC #$0100        ; Form $0100 plus twice the cursor.
80:C6CC  16  16   TAY
80:C6CD  16  16   JSL $828011       ; Send the preview index in Y without modifying $0BDB.
80:C6D1  16  16   SEP #$30          ; Restore byte widths.
80:C6D3   8   8   LDA #$2C
80:C6D5   8   8   JSL $8088CD       ; Notify movement once for the final result.
80:C6D9   8   8   JSR $C786         ; Refresh the cursor pointer even if unchanged.
```

### 80:C6DC

Reserve activation takes priority over Start.

```asm
; Source    M   X   Instruction       Interpretation
80:C6DC   8   8   LDA $0BE3
80:C6DF   8   8   BIT #$40          ; Test bit 6 of the mapped high byte.
80:C6E1   8   8   BEQ $80:C70F      ; Without a use press, continue to Start.
80:C6E3   8   8   LDA $0A
80:C6E5   8   8   CMP #$0A
80:C6E7   8   8   BCC $80:C70F      ; Cursors below 10 cannot activate reserves.
80:C6E9   8   8   LDA $0BCF         ; Read player HP, replacing the cursor in A.
80:C6EC   8   8   AND #$7F          ; Discard the HP high bit.
80:C6EE   8   8   CMP $1F9A
80:C6F1   8   8   BEQ $80:C70F      ; Equality with capacity continues to Start. The comparison tests equality only.
80:C6F3   8   8   SEC
80:C6F4   8   8   SBC #$0A          ; Subtract ten from masked HP with byte wrap.
80:C6F6   8   8   TAX               ; Use this HP-derived index for the gain calculation.
80:C6F7   8   8   LDA #$02
80:C6F9   8   8   STA $02           ; Enter transfer substate two without rechecking the selected reserve.
80:C6FB   8   8   LDA #$04
80:C6FD   8   8   STA $10           ; Initialize the countdown to four.
80:C6FF   8   8   LDA #$01
80:C701   8   8   STA $11           ; Start with one HP per transfer step.
80:C703   8   8   LDA $1F83,X       ; Read $1F83 plus the HP-derived byte. HP below ten puts this address above $1FFF.
80:C706   8   8   AND #$0F
80:C708   8   8   CMP #$0E
80:C70A   8   8   BCC $80:C70E      ; A low nibble below 14 retains a one-HP step.
80:C70C   8   8   INC $11           ; A low nibble of 14 or 15 raises the gain to two.
80:C70E   8   8   RTS               ; A successful activation returns without testing Start.
```

### 80:C70F

Choose a normal close or validate Escape.

```asm
; Source    M   X   Instruction       Interpretation
80:C70F   8   8   LDA $0BE3
80:C712   8   8   BIT #$10          ; Test Start.
80:C714   8   8   BEQ $80:C738      ; Without Start leave the phase unchanged.
80:C716   8   8   LDA $0A
80:C718   8   8   CMP #$09
80:C71A   8   8   BNE $80:C734      ; All rows other than nine request normal close, including reserves.
80:C71C   8   8   JSR $C952         ; Check the current stage and its completion bit.
80:C71F   8   8   BEQ $80:C738      ; Return on denied Escape without advancing the phase.
80:C721   8   8   INC $21           ; Set the pending stage-exit flag.
80:C723   8   8   LDA #$2D
80:C725   8   8   JSL $8088CD       ; Emit the accepted-exit notification.
80:C729   8   8   PHD               ; Save the menu direct page.
80:C72A   8   8   PEA $0000
80:C72D   8   8   PLD               ; Use direct page zero temporarily.
80:C72E   8   8   LDA #$3C
80:C730   8   8   JSR $810C         ; Wait with argument 60.
80:C733   8   8   PLD               ; Recover the menu record.
80:C734   8   8   INC $01           ; Two increments advance the main phase from four to six.
80:C736   8   8   INC $01
80:C738   8   8   RTS               ; Return to the dispatcher.
```

### 80:C739

Debit the selected reserve and restore the equipped row when its low nibble empties.

```asm
; Source    M   X   Instruction       Interpretation
80:C739   8   8   DEC $10           ; Count down one transfer update.
80:C73B   8   8   BNE $80:C785      ; Wait until the counter reaches zero.
80:C73D   8   8   LDA #$04
80:C73F   8   8   STA $10           ; Reload four.
80:C741   8   8   LDA #$0C
80:C743   8   8   JSL $8088CD       ; Issue the transfer notification.
80:C747   8   8   LDA $0A           ; Read the actual selected cursor for the debit.
80:C749   8   8   SEC
80:C74A   8   8   SBC #$0A          ; Subtract ten from the cursor, unlike the activation lookup.
80:C74C   8   8   TAX               ; X now indexes the selected reserve.
80:C74D   8   8   LDA $0BCF
80:C750   8   8   AND #$7F
80:C752   8   8   CMP $1F9A
80:C755   8   8   BEQ $80:C76A      ; At capacity skip the HP update but still debit the reserve.
80:C757   8   8   CLC
80:C758   8   8   ADC $11           ; Add the latched gain.
80:C75A   8   8   CMP $1F9A
80:C75D   8   8   BCC $80:C762      ; Keep results below capacity.
80:C75F   8   8   LDA $1F9A         ; Clamp other results to capacity.
80:C762   8   8   STA $0BCF         ; Store HP.
80:C765   8   8   PHX               ; Save X across the display update.
80:C766   8   8   JSR $CC56         ; Refresh the HP display.
80:C769   8   8   PLX
80:C76A   8   8   DEC $1F83,X       ; Decrement the full reserve byte. An owned empty $80 becomes $7F.
80:C76D   8   8   JSR $CD3D         ; Refresh the reserve entry.
80:C770   8   8   LDA $1F83,X
80:C773   8   8   AND #$0F
80:C775   8   8   BNE $80:C785      ; A nonzero low nibble keeps transfer active.
80:C777   8   8   JSR $CDB7         ; Run the post-transfer service.
80:C77A   8   8   JSR $CD2C         ; Refresh the reserve display.
80:C77D   8   8   STZ $02           ; Return to navigation.
80:C77F   8   8   LDA $0BDB         ; Read the equipped weapon instead of the preview.
80:C782   8   8   LSR A
80:C783   8   8   STA $0A           ; Reset the cursor without requesting a preview.
80:C785   8   8   RTS               ; Return to the main dispatcher.
```

### 80:C786

Construct the cursor record pointer.

```asm
; Source    M   X   Instruction       Interpretation
80:C786   8   8   LDA $0A           ; Read the committed cursor.
80:C788   8   8   ASL A             ; Double for a two-byte stride, yielding offsets $00 through $1A.
80:C789   8   8   TAX
80:C78A   8   8   REP #$20          ; Widen A while keeping X narrow.
80:C78C  16   8   LDA $A03F,X       ; Read a word from $86:A03F plus twice the row with DBR $86.
80:C78F  16   8   STA $0AA4         ; Save its low word in $0AA4..$0AA5.
80:C792  16   8   SEP #$20          ; Resume byte writes.
80:C794   8   8   LDA #$86
80:C796   8   8   STA $0AA6         ; Set the adjacent bank byte to $86.
80:C799   8   8   STA $0AA7         ; Repeat $86 at the end of the seven-byte record.
80:C79C   8   8   RTS               ; Return without committing a weapon.
```

### 80:C79D

Cross from left rows into the right column.

```asm
; Source    M   X   Instruction       Interpretation
80:C79D   8   8   LDA $0B           ; Read the working cursor.
80:C79F   8   8   CMP #$05
80:C7A1   8   8   BCS $80:C7C2      ; Rows five and above follow separate rules.
80:C7A3   8   8   CLC
80:C7A4   8   8   ADC #$05          ; Start at the corresponding right row.
80:C7A6   8   8   STA $0E           ; Remember the initial candidate to bound a cycle.
80:C7A8   8   8   STA $0F           ; Save the candidate while testing availability.
80:C7AA   8   8   DEC A
80:C7AB   8   8   ASL A             ; Index by twice the candidate minus two.
80:C7AC   8   8   TAX
80:C7AD   8   8   LDA $1F88,X       ; Candidate nine reads $1F98.
80:C7B0   8   8   ASL A
80:C7B1   8   8   ASL A             ; The second shift moves original bit 6 into carry.
80:C7B2   8   8   BCS $80:C807      ; Accept an available row.
80:C7B4   8   8   LDA $0F
80:C7B6   8   8   DEC A             ; Try the preceding row.
80:C7B7   8   8   CMP #$05
80:C7B9   8   8   BCS $80:C7BD      ; Remain within the right column.
80:C7BB   8   8   LDA #$09          ; Wrap below five to nine.
80:C7BD   8   8   CMP $0E
80:C7BF   8   8   BNE $80:C7A8      ; Stop after a full cycle.
80:C7C1   8   8   RTS               ; A failed search leaves the working cursor unchanged.
```

### 80:C7C2

Cross from the right to the left column.

```asm
; Source    M   X   Instruction       Interpretation
80:C7C2   8   8   CMP #$0A
80:C7C4   8   8   BCS $80:C7DE      ; Reserve rows begin at 10.
80:C7C6   8   8   SEC
80:C7C7   8   8   SBC #$05          ; Subtract five to find the opposite row.
80:C7C9   8   8   BEQ $80:C809      ; Row zero is always accepted.
80:C7CB   8   8   STA $0F           ; Save a nonzero candidate.
80:C7CD   8   8   DEC A
80:C7CE   8   8   ASL A
80:C7CF   8   8   TAX
80:C7D0   8   8   LDA $1F88,X       ; Read its weapon byte.
80:C7D3   8   8   ASL A
80:C7D4   8   8   ASL A
80:C7D5   8   8   BCS $80:C807      ; Accept original bit 6 set.
80:C7D7   8   8   LDA $0F
80:C7D9   8   8   DEC A
80:C7DA   8   8   BEQ $80:C809      ; If the preceding weapons are unavailable select the buster.
80:C7DC   8   8   BRA $80:C7CB      ; Continue toward zero.
```

### 80:C7DE

Cross within the upper reserve pair.

```asm
; Source    M   X   Instruction       Interpretation
80:C7DE   8   8   CMP #$0C
80:C7E0   8   8   BCS $80:C7F4      ; Rows 12 and 13 use the lower branch.
80:C7E2   8   8   CMP #$0A
80:C7E4   8   8   BNE $80:C7F1      ; Row 11 moves directly to 10.
80:C7E6   8   8   LDA $1F84         ; Row 10 tests the second reserve.
80:C7E9   8   8   BPL $80:C80B      ; Missing ownership blocks movement.
80:C7EB   8   8   AND #$3F
80:C7ED   8   8   BEQ $80:C80B      ; Empty low six bits also block movement.
80:C7EF   8   8   BRA $80:C803      ; An owned positive reserve selects row 11.
```

### 80:C7F1

Decrement odd reserve rows unconditionally.

```asm
; Source    M   X   Instruction       Interpretation
80:C7F1   8   8   DEC A             ; Rows 11 and 13 move to 10 and 12 without checking the destination.
80:C7F2   8   8   BRA $80:C809      ; Join the working cursor store.
```

### 80:C7F4

Cross within the lower reserve pair.

```asm
; Source    M   X   Instruction       Interpretation
80:C7F4   8   8   BNE $80:C7F1      ; Reuse the comparison against 12. Row 13 decrements directly.
80:C7F6   8   8   LDA $1F86         ; Row 12 tests the fourth reserve.
80:C7F9   8   8   BPL $80:C803      ; An unowned fourth reserve falls back to 11.
80:C7FB   8   8   AND #$3F
80:C7FD   8   8   BEQ $80:C803      ; An empty fourth reserve also selects 11 without checking it.
80:C7FF   8   8   LDA #$0D          ; Otherwise select 13.
80:C801   8   8   BRA $80:C809      ; Join the cursor store.
```

### 80:C803

Share the row-eleven result.

```asm
; Source    M   X   Instruction       Interpretation
80:C803   8   8   LDA #$0B          ; This may be a valid move from 10 or a fallback from 12.
80:C805   8   8   BRA $80:C809      ; Join the working store.
```

### 80:C807

Finish a crossing operation.

```asm
; Source    M   X   Instruction       Interpretation
80:C807   8   8   LDA $0F           ; Recover the saved candidate.
80:C809   8   8   STA $0B           ; Store the working cursor. A vertical request may still change it.
80:C80B   8   8   RTS               ; Return to input processing.
```

### 80:C80C

Begin Up in the left weapon column.

```asm
; Source    M   X   Instruction       Interpretation
80:C80C   8   8   LDA $0B
80:C80E   8   8   CMP #$05
80:C810   8   8   BCS $80:C82B      ; Separate right-column and reserve rows.
80:C812   8   8   DEC A             ; Move toward the preceding row.
80:C813   8   8   BEQ $80:C869      ; Accept row zero directly.
80:C815   8   8   BPL $80:C81B      ; Test a positive left row for ownership.
80:C817   8   8   LDA #$0C          ; Underflow from zero starts at reserve row 12.
80:C819   8   8   BRA $80:C84C      ; Test it before subtracting two.
```

### 80:C81B

Search left weapons upward.

```asm
; Source    M   X   Instruction       Interpretation
80:C81B   8   8   STA $0F           ; Cache the candidate.
80:C81D   8   8   DEC A
80:C81E   8   8   ASL A
80:C81F   8   8   TAX
80:C820   8   8   LDA $1F88,X       ; Read its weapon byte.
80:C823   8   8   AND #$40
80:C825   8   8   BNE $80:C867      ; Accept bit 6 set.
80:C827   8   8   LDA $0F
80:C829   8   8   BRA $80:C812      ; Continue toward zero.
```

### 80:C82B

Cycle upward through the right column.

```asm
; Source    M   X   Instruction       Interpretation
80:C82B   8   8   CMP #$0A
80:C82D   8   8   BCS $80:C84A      ; Reserves instead step by two.
80:C82F   8   8   DEC A
80:C830   8   8   CMP #$05
80:C832   8   8   BCS $80:C836      ; Results at least five stay in the column.
80:C834   8   8   LDA #$09          ; Wrap below five to nine.
80:C836   8   8   STA $0F           ; Cache the row.
80:C838   8   8   CMP $0B
80:C83A   8   8   BEQ $80:C86B      ; A full cycle returns unchanged.
80:C83C   8   8   DEC A
80:C83D   8   8   ASL A
80:C83E   8   8   TAX
80:C83F   8   8   LDA $1F88,X       ; Read the row availability byte.
80:C842   8   8   AND #$40
80:C844   8   8   BNE $80:C867      ; Accept bit 6 set.
80:C846   8   8   LDA $0F
80:C848   8   8   BRA $80:C82F      ; Continue the cycle.
```

### 80:C84A

Step upward through the reserve grid.

```asm
; Source    M   X   Instruction       Interpretation
80:C84A   8   8   DEC A             ; Decrement twice to keep the same reserve column.
80:C84B   8   8   DEC A
80:C84C   8   8   STA $0F           ; Save the candidate. Wrap from zero enters here at 12.
80:C84E   8   8   CMP #$0A
80:C850   8   8   BCS $80:C856      ; Rows at least 10 index the reserves.
80:C852   8   8   LDA #$04          ; Leaving the grid begins at left weapon four.
80:C854   8   8   BRA $80:C81B      ; Test its ownership.
```

### 80:C856

Test the reserve reached by Up.

```asm
; Source    M   X   Instruction       Interpretation
80:C856   8   8   SEC
80:C857   8   8   SBC #$0A          ; Convert the cursor to a byte offset.
80:C859   8   8   TAX
80:C85A   8   8   LDA $1F83,X       ; Read the reserve.
80:C85D   8   8   BPL $80:C863      ; Skip unowned entries.
80:C85F   8   8   AND #$3F
80:C861   8   8   BNE $80:C867      ; Accept a positive low-six-bit amount.
80:C863   8   8   LDA $0F
80:C865   8   8   BRA $80:C84A      ; Otherwise step upward by two.
```

### 80:C867

Complete Up.

```asm
; Source    M   X   Instruction       Interpretation
80:C867   8   8   LDA $0F           ; Recover the candidate.
80:C869   8   8   STA $0B           ; Store the working cursor.
80:C86B   8   8   RTS               ; A completed cycle can return without a write.
```

### 80:C86C

Begin Down in the left weapon column.

```asm
; Source    M   X   Instruction       Interpretation
80:C86C   8   8   LDA $0B
80:C86E   8   8   CMP #$05
80:C870   8   8   BCS $80:C88B      ; Separate right and reserve rows.
80:C872   8   8   INC A             ; Advance one left row.
80:C873   8   8   CMP #$05
80:C875   8   8   BCC $80:C87B      ; Rows below five require an availability test.
80:C877   8   8   LDA #$0A          ; Beyond four begin with reserve row 10.
80:C879   8   8   BRA $80:C8AC      ; Test this entry before the next step.
```

### 80:C87B

Search left weapons downward.

```asm
; Source    M   X   Instruction       Interpretation
80:C87B   8   8   STA $0F           ; Save the candidate.
80:C87D   8   8   DEC A
80:C87E   8   8   ASL A
80:C87F   8   8   TAX
80:C880   8   8   LDA $1F88,X       ; Test the corresponding weapon byte.
80:C883   8   8   AND #$40
80:C885   8   8   BNE $80:C8D6      ; Accept bit 6 set.
80:C887   8   8   LDA $0F
80:C889   8   8   BRA $80:C872      ; Continue toward the reserve grid.
```

### 80:C88B

Cycle downward through the right column.

```asm
; Source    M   X   Instruction       Interpretation
80:C88B   8   8   CMP #$0A
80:C88D   8   8   BCS $80:C8AA      ; Reserves use the two-row step.
80:C88F   8   8   INC A
80:C890   8   8   CMP #$0A
80:C892   8   8   BCC $80:C896      ; Stay in rows five through nine.
80:C894   8   8   LDA #$05          ; Wrap beyond nine to five.
80:C896   8   8   STA $0F           ; Save the candidate.
80:C898   8   8   CMP $0B
80:C89A   8   8   BEQ $80:C8DA      ; Stop unchanged after a complete cycle.
80:C89C   8   8   DEC A
80:C89D   8   8   ASL A
80:C89E   8   8   TAX
80:C89F   8   8   LDA $1F88,X       ; Test the weapon byte or the row-nine sentinel.
80:C8A2   8   8   AND #$40
80:C8A4   8   8   BNE $80:C8D6      ; Accept bit 6 set.
80:C8A6   8   8   LDA $0F
80:C8A8   8   8   BRA $80:C88F      ; Continue cycling.
```

### 80:C8AA

Advance downward through reserves.

```asm
; Source    M   X   Instruction       Interpretation
80:C8AA   8   8   INC A             ; Increment twice to stay in the current column.
80:C8AB   8   8   INC A
80:C8AC   8   8   STA $0F           ; Save the candidate. Entry from row four starts here at 10.
80:C8AE   8   8   CMP #$0E
80:C8B0   8   8   BCC $80:C8B6      ; Only rows below 14 index a reserve.
80:C8B2   8   8   LDA #$00          ; Beyond the grid choose zero.
80:C8B4   8   8   BRA $80:C8D8      ; Store zero directly.
```

### 80:C8B6

Handle the special lower-right fallback.

```asm
; Source    M   X   Instruction       Interpretation
80:C8B6   8   8   SEC
80:C8B7   8   8   SBC #$0A          ; Convert to a byte offset.
80:C8B9   8   8   TAX
80:C8BA   8   8   LDA $1F83,X       ; Read the candidate reserve.
80:C8BD   8   8   BPL $80:C8C3      ; Reject missing ownership.
80:C8BF   8   8   AND #$3F
80:C8C1   8   8   BNE $80:C8D6      ; Accept a positive amount masked by $3F.
80:C8C3   8   8   LDA $0F
80:C8C5   8   8   CMP #$0D
80:C8C7   8   8   BNE $80:C8AA      ; Continue by two unless the rejected candidate was 13.
80:C8C9   8   8   LDA $1F85         ; After a failed 13 test 12 separately.
80:C8CC   8   8   BPL $80:C8B2      ; An unowned third reserve selects zero.
80:C8CE   8   8   AND #$3F
80:C8D0   8   8   BEQ $80:C8B2      ; An empty third reserve selects zero.
80:C8D2   8   8   LDA #$0C          ; Otherwise select 12.
80:C8D4   8   8   BRA $80:C8D8      ; Join the store.
```

### 80:C8D6

Complete Down.

```asm
; Source    M   X   Instruction       Interpretation
80:C8D6   8   8   LDA $0F           ; Recover the candidate.
80:C8D8   8   8   STA $0B           ; Publish the working cursor.
80:C8DA   8   8   RTS               ; A complete cycle can return unchanged.
```

### 80:C952

Validate the Escape request against stage completion.

```asm
; Source    M   X   Instruction       Interpretation
80:C952   8   8   LDA $1F7A
80:C955   8   8   BEQ $80:C965      ; Reject stage zero.
80:C957   8   8   CMP #$09
80:C959   8   8   BCS $80:C965      ; Reject stages nine and above.
80:C95B   8   8   ASL A             ; Double the one-based stage index.
80:C95C   8   8   TAX
80:C95D   8   8   LDA $1F86,X       ; Stages one through eight address even bytes $1F88 through $1F96.
80:C960   8   8   AND #$40
80:C962   8   8   BEQ $80:C965      ; Require bit 6.
80:C964   8   8   RTS               ; Return nonzero.
```

### 80:C965

Stay in the menu on denial.

```asm
; Source    M   X   Instruction       Interpretation
80:C965   8   8   LDA #$74
80:C967   8   8   JSL $8088CD       ; Issue the denied-action notification.
80:C96B   8   8   LDA #$00          ; Return zero explicitly.
80:C96D   8   8   RTS               ; The caller skips both exit and phase writes.
```

### 80:C96E

Preserve seven records before cursor setup.

```asm
; Source    M   X   Instruction       Interpretation
80:C96E   8   8   PHP               ; Save widths.
80:C96F   8   8   REP #$30          ; Use word counts and addresses.
80:C971  16  16   LDX #$0AA1        ; Begin at the first seven-byte record.
80:C974  16  16   LDY #$B600
80:C977  16  16   LDA #$0030        ; MVN copies 49 bytes for this count.
80:C97A  16  16   PHB               ; Save DBR.
80:C97B  16  16   MVN $00,$7F       ; Copy $00:0AA1 through $00:0AD1 to $7F:B600.
80:C97E  16  16   PLB               ; Restore DBR.
80:C97F  16  16   STZ $0AA1         ; Clear the leading word of each record.
80:C982  16  16   STZ $0AA8
80:C985  16  16   STZ $0AAF
80:C988  16  16   STZ $0AB6
80:C98B  16  16   STZ $0ABD
80:C98E  16  16   STZ $0AC4
80:C991  16  16   STZ $0ACB         ; The seventh starts at $0ACB.
80:C994  16  16   SEP #$20          ; Only A is narrowed here.
80:C996   8  16   STZ $420C         ; Disable HDMA via the channel mask.
80:C999   8  16   PLP               ; Recover saved status.
```

### 80:C99A

Return from the backup.

```asm
; Source    M   X   Instruction       Interpretation
80:C99A   8   8   RTS               ; The reviewed caller supplied M8/X8.
```

### 80:CE3E

Commit the weapon selection after the cleanup decision.

```asm
; Source    M   X   Instruction       Interpretation
80:CE3E   8   8   LDA $0BDB         ; Read the equipped even offset.
80:CE41   8   8   LSR A
80:CE42   8   8   CMP $0A           ; Compare its halved value to the final cursor.
80:CE44   8   8   BEQ $80:CE83      ; An unchanged row skips cleanup and the weapon write.
80:CE46   8   8   JSR $CE97         ; Cleanup precedes the weapon-range check. A different reserve or Escape row reaches this call too.
80:CE49   8   8   LDA $0A           ; Reload the cursor.
80:CE4B   8   8   CMP #$09
80:CE4D   8   8   BCS $80:CE83      ; Rows nine and above retain $0BDB and restore its preview.
80:CE4F   8   8   ASL A             ; Double the accepted weapon row.
80:CE50   8   8   STA $0BDB         ; Commit the selected weapon here.
80:CE53   8   8   CMP #$00
80:CE55   8   8   BEQ $80:CE5F      ; The buster skips the extra nonzero weapon service.
80:CE57   8   8   CLC
80:CE58   8   8   ADC #$3E
80:CE5A   8   8   TAY
80:CE5B   8   8   JSL $808A7B       ; Pass Y equal to the doubled row plus $3E.
80:CE5F   8   8   LDX #$30
80:CE61   8   8   LDA $0BDB
80:CE64   8   8   CLC
80:CE65   8   8   ADC #$40
80:CE67   8   8   TAY
80:CE68   8   8   JSL $828000       ; Pass Y equal to the doubled row plus $40 and X equal to $30.
80:CE6C   8   8   JSL $84A2A7       ; Call the player update service.
80:CE70   8   8   LDX $0A           ; Index by the undoubled cursor.
80:CE72   8   8   LDA $BAB8,X       ; Read $86:BAB8 plus the row.
80:CE75   8   8   STA $0C0F         ; Set the selected parameter at $0C0F.
80:CE78   8   8   STZ $0BDD         ; Clear $0BDD and $0C0B for a changed weapon.
80:CE7B   8   8   STZ $0C0B
80:CE7E   8   8   LDA #$40
80:CE80   8   8   TSB $1F24         ; Set bit 6 of the return flag without losing the other bits.
80:CE83   8   8   REP #$30          ; All branches finish with the equipped selection.
80:CE85  16  16   LDA $0BDB
80:CE88  16  16   AND #$00FF        ; Exclude the following byte.
80:CE8B  16  16   CLC
80:CE8C  16  16   ADC #$0100        ; Add $0100 to the already doubled weapon byte.
80:CE8F  16  16   TAY
80:CE90  16  16   JSL $828011       ; Restore the equipped preview independently of navigation.
80:CE94  16  16   SEP #$30          ; Restore byte mode.
80:CE96   8   8   RTS               ; Return to the closing phase.
```

### 80:CE97

Clear the indexed field in every listed record.

```asm
; Source    M   X   Instruction       Interpretation
80:CE97   8   8   JSL $84AC63       ; Request an address list at absolute low RAM $0000.
80:CE9B   8   8   CPY #$00          ; Test the byte count before widening indices.
80:CE9D   8   8   BEQ $80:CEAF      ; A zero count returns immediately.
80:CE9F   8   8   REP #$10          ; Use 16-bit Y offsets and X bases.
80:CEA1   8  16   DEY               ; Subtract the word stride before indexing in reverse order.
80:CEA2   8  16   DEY
80:CEA3   8  16   BMI $80:CEAD      ; A negative offset ends the loop.
80:CEA5   8  16   LDX $0000,Y       ; Read one little-endian address.
80:CEA8   8  16   STZ $0028,X       ; Clear one byte at that base plus $28 with M8.
80:CEAB   8  16   BRA $80:CEA1      ; Continue backwards.
```

### 80:CEAD

Return from the clearing loop.

```asm
; Source    M   X   Instruction       Interpretation
80:CEAD   8  16   SEP #$10          ; Narrow indices after the final word.
80:CEAF   8   8   RTS               ; Empty and nonempty results return to the row check.
```

### 84:AC63

Gather a bounded list of occupied records for cleanup.

```asm
; Source    M   X   Instruction       Interpretation
84:AC63   8   8   REP #$30          ; Widen A, X and Y.
84:AC65  16  16   LDY #$0000        ; Y counts list bytes.
84:AC68  16  16   LDX #$1628        ; Start at $1628.
84:AC6B  16  16   LDA $0000,X       ; Test the occupancy word.
84:AC6E  16  16   BEQ $84:AC8B      ; Skip a zero word.
84:AC70  16  16   SEP #$20          ; Read type +$0A in byte mode.
84:AC72   8  16   LDA $000A,X
84:AC75   8  16   BEQ $84:AC8B      ; Exclude zero.
84:AC77   8  16   CMP #$03
84:AC79   8  16   BEQ $84:AC8B      ; Exclude three.
84:AC7B   8  16   CMP #$06
84:AC7D   8  16   BCC $84:AC83      ; Other types below six qualify. These are 1, 2, 4 and 5.
84:AC7F   8  16   CMP #$0B
84:AC81   8  16   BNE $84:AC8B      ; At six and above only $0B qualifies.
84:AC83   8  16   REP #$20          ; Widen A for the base pointer.
84:AC85  16  16   TXA
84:AC86  16  16   STA $0000,Y       ; Append the record base to the list at absolute $0000.
84:AC89  16  16   INY
84:AC8A  16  16   INY               ; Second increment completes a two-byte stride.
84:AC8B  16  16   REP #$20          ; Normalize A for the address step. The rejected type path may arrive M8.
84:AC8D  16  16   TXA
84:AC8E  16  16   CLC
84:AC8F  16  16   ADC #$0030        ; Advance $30 bytes.
84:AC92  16  16   TAX
84:AC93  16  16   CMP #$1928
84:AC96  16  16   BCC $84:AC6B      ; The exclusive upper bound $1928 yields 16 slots and at most 32 bytes of addresses.
84:AC98  16  16   SEP #$30          ; Return to byte mode. The maximum byte count fits in Y.
84:AC9A   8   8   RTL               ; Return to the reverse clearing loop.
```

## Sources

- `docs/native-pause-menus.md`
- `docs/parity/pause-menus/native-clocks.json`
- `docs/parity/pause-menus/x1-base-timing.csv`
- `docs/parity/pause-menus/x1-full-timing.csv`
- `docs/parity/pause-menus/x1-navigation.csv`
- `docs/parity/pause-menus/native-exits.json`
- `docs/parity/pause-menus/x1-runtime.json`
- `docs/parity/pause-menus/x1-opening-input.csv`
- `XSharpShared/Engine/Menus/X1PauseMenuController.cs`
- `XSharp.Tests/X1PauseMenuTests.cs`
- `XSharp/Engine/NativePauseMenu.cs`

## Open questions

- This is the USA 1.0 ROM. Other X1 revisions were not studied. The broader role of the $1F3B admission guard and the gameplay meaning of slot +$28 remain unresolved.
- The retained opening traces show phase two on relative update 24, brightness ramp from 25, phase four on 33 and first menu command on 34. The static call graph and archived traces do not establish a scheduler for every stage load. No emulator or live menu test was run.
- X1PauseMenuController.Update uses HP below capacity for reserve activation. The native equality branch rejects exact capacity and would also admit an out-of-range HP above capacity. No reachable over-capacity input was established.
- The managed controller returns a close result for a nonweapon row without a replacement slot. This review does not establish whether every host reproduces the native cleanup of listed records for a differing nonweapon cursor. The 252 directional fixtures do not test that effect.
- The $86 data-bank interpretation follows the pinned X1 runtime manifest and the explicit bank write at $80:C796. The meanings of the cursor payloads, graphics transfer services and subsequent stage exit are outside this review.
