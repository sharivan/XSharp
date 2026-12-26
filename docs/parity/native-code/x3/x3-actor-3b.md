# X3 — Crush Crawfish floor gate for the Vile route

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 3 selector $3B is a one-shot stage patch controller. The sole supplied placement is stage $06, zero-based event 50, subtype zero at (2944,1648). The stage directory word at $3C:CE57 selects $3C:E4BF. The seven-byte record at $3C:E63A matches events/native.json in 06.xlevel, including match zero and flags four. The controller counts eight stage-weapon ownership bits. With two through seven owned and neither $1FD8 bit in mask $30 set, it leaves the floor alone. In every other case it submits patch seven at fixed (3176,1736), writing map word $0097 across columns 198 through 201 of row 108. Either path queues phase four to free the slot on its next dispatch. No child or actor-to-actor link is created. This is the floor gate documented for Vile access, separate from the admission logic on a transporter. An independent parse of all 15 streams matched all 559 type 3 tuples. The package also retains this row as original_object ID 59. Its layouts/variants.json closes the same four cells from $0096 to $0097 under VileUnavailable. Stage six event 53 at $3C:E652 is the separate type 0 ID $1A transporter at (3144,1930). Both actors use byte-identical ownership counters in different locations. The transporter rejects precisely the cases that cause the floor patch here.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 actor direct page | +$00 | 1 | Nonzero status admits this actor to the ordinary scan. Cleanup clears it with the phase. | `80:DCC8`, `02:D92A` |
| Type 3 actor direct page | +$01 | 1 | Even phase offset into the six-word table in bank $01. The single decision writes four. The next admitted visit clears the record header. | `01:CD9B`, `01:CDC4`, `02:D92A` |
| Type 3 actor direct page | +$02 | 2 | State and substate word. No local timer or child state is installed. Cleanup clears both bytes. | `02:D92C` |
| Type 3 actor direct page | +$05 | 2 | Integer event X, 2944 in the supplied placement. The dispatcher snapshots it, but the patch uses a fixed X. | `80:DD12`, `80:DD14`, `01:CDE0` |
| Type 3 actor direct page | +$08 | 2 | Integer event Y, 1648 in the supplied placement. The patch uses a fixed Y instead of the snapshot. | `80:DD16`, `80:DD18`, `01:CDE6` |
| Type 3 actor direct page | +$0A | 1 | Event ID $3B selects the bridge. The adjacent subtype byte is zero in stage six and is never read by this decision. | `80:DD20`, `80:DD22`, `80:DD24` |
| Type 3 actor direct page | +$0E | 2 | Dispatch clears the low byte's high bit. Release clears both bytes. | `80:DD1E`, `02:D92E` |
| Low WRAM | $1FBC + 2*i | 2 | Eight weapon records for i from zero through seven. Only the low byte's bit 6 contributes to the count. X traverses the records in reverse. | `01:CDCE`, `01:CDD0`, `01:CDD3`, `01:CDD5`, `01:CDD8`, `01:F0EA` |
| Low WRAM | $1FD8 | 1 | Outcome flags, with mask $10 for Vile destruction and $20 for completion. Either set bit is sufficient for closure when the weapon count is two through seven. | `01:CDB8`, `01:CDBB`, `01:CDBD`, `01:EBDF`, `01:EBE2` |
| Low WRAM | $1FAE | 1 | Current stage. The patch lookup masks off the adjacent byte and multiplies by two before fetching the stage offset. | `02:C426`, `02:C429`, `02:C42C`, `02:C42F` |
| Low WRAM | $002C | 2 | Fixed horizontal world anchor $0C68, 232 pixels to the right of the event position. | `01:CDE0`, `02:C496` |
| Low WRAM | $002E | 2 | Fixed vertical world anchor $06C8, 88 pixels below the event position. | `01:CDE6`, `02:C49F` |
| Patch scratch with direct page zero | +$00 | 2 | Current cell center X, advanced in 16-pixel steps. | `02:C498`, `02:C4D3`, `02:C4D9` |
| Patch scratch with direct page zero | +$02 | 2 | Current cell center Y. Horizontal commands leave this word unchanged. | `02:C4A1`, `02:C470`, `02:C4D0` |
| Patch scratch with direct page zero | +$0A | 2 | Cells left in this command. The low seven command bits shifted right give the length, four in this case. | `02:C475`, `02:C47A`, `02:C488`, `02:C4DC` |
| Patch scratch with direct page zero | +$20 | 2 | Stream address $EC23 in DBR $05. Indirect reads are relative to this base. | `02:C436`, `02:C447`, `02:C473`, `02:C4A8` |
| Patch scratch with direct page zero | +$24 | 2 | Data cursor. Relative offset $007F plus $EC23 points at $ECA2. Advance by two bytes for each source word. | `02:C4AA`, `02:C4C2`, `02:C4CB`, `02:C4CD` |
| Patch scratch with direct page zero | +$28 | 2 | Foreground displacement zero. The alternate layer uses $7E00. | `02:C460`, `02:C4AF`, `02:C4BF` |
| Stage patch bank $05 | $E745 | 2 | Stage six list offset $004E relative to $E739. The next stage's $005E leaves eight address words, so selector seven is the last entry. | `02:C42F`, `02:C433` |
| Stage patch bank $05 | $EC23 | 1 | Stream header $01 takes the foreground branch. | `02:C447`, `02:C44E`, `02:C44F` |
| Stage patch bank $05 | $EC24 | 7 | One record with control byte $88, two zero word displacements and a word source offset of $007F. A zero byte at $EC2B ends the stream. | `02:C473`, `02:C493`, `02:C49C`, `02:C4A5`, `02:C478` |
| Stage patch bank $05 | $ECA2 | 8 | Four little-endian map entries with value $0097. The four source words span $ECA2 through $ECA9. | `02:C4C2`, `02:C4C4` |
| WRAM foreground map | $7E2800 + X | 2 | The patch writes each map word before performing the conditional update check. | `02:C4C4`, `02:C4C8` |
| Foreground scene lookup | $7EE800 + 32*row + column | 1 | Scene index from a 32-column WRAM grid. This patch uses column twelve and row six. The runtime index need not equal the package's expanded scene number. | `04:BF32`, `04:BF37`, `04:BF62`, `04:BF65`, `04:BF67` |
| Foreground scene lookup | +$06 | 2 | Scratch byte displacement within a scene. The high nibble of the low Y byte selects a 32-byte row. Each X cell adds two bytes. | `04:BF3B`, `04:BF49`, `04:BF4D`, `04:BF4F`, `04:BF6E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAA5` | `2E FC` | `80` | `80:FC2E` | `80:DD24` | Directory word at $80:FA2F + 2 * $3B selects the same-bank bridge. |
| `01:CDA1` | `AD CD` | `01` | `01:CDAD` | `01:CD9D` | Phase offset $00 enters the one-shot decision. |
| `01:CDA3` | `AD CD` | `01` | `01:CDAD` | `01:CD9D` | Phase offset $02 aliases the same decision. This entry is not written by the decision itself. |
| `01:CDA5` | `C7 CD` | `01` | `01:CDC7` | `01:CD9D` | Phase offset $04 selects cleanup. |
| `01:CDA7` | `AD CD` | `01` | `01:CDAD` | `01:CD9D` | Phase offset $06 aliases the same decision. This entry is not written by the decision itself. |
| `01:CDA9` | `AD CD` | `01` | `01:CDAD` | `01:CD9D` | Phase offset $08 aliases the same decision. This entry is not written by the decision itself. |
| `01:CDAB` | `AD CD` | `01` | `01:CDAD` | `01:CD9D` | Phase offset $0A aliases the same decision. This entry is not written by the decision itself. |
| `05:E795` | `23 EC` | `05` | `05:EC23` | `02:C433` | Last patch pointer for stage six, read at $E739 + $004E + 2 * 7 with DBR $05. |
| `80:DCCD` | `10 DD` | `80` | `80:DD10` | `80:DCCC` | Ordinary occupied-slot dispatch. |
| `80:FC2F` | `9B CD 01` | encoded | `01:CD9B` | `80:FC2E` | Long operand in the selector $3B bridge. The destination bank is explicitly $01. |
| `01:CDAE` | `CC CD` | `01` | `01:CDCC` | `01:CDAD` | Count weapon ownership bits. |
| `01:CDC0` | `DB CD` | `01` | `01:CDDB` | `01:CDBF` | Set fixed world coordinates and select patch seven. |
| `01:CDC8` | `28 D9 02` | encoded | `02:D928` | `01:CDC7` | Ordinary release on phase four. |
| `01:CDF1` | `11 C4 02` | encoded | `02:C411` | `01:CDF0` | Stage patch interpreter using byte A and absolute anchor words. |
| `02:C44C` | `EB C4` | `02` | `02:C4EB` | `02:C44B` | Empty stream exit restores caller context. |
| `02:C4B4` | `1B BF 04` | encoded | `04:BF1B` | `02:C4B3` | Foreground position to scene-relative map offset. |
| `04:BF1C` | `2F BF` | `04` | `04:BF2F` | `04:BF1B` | Compute the destination byte displacement. |
| `02:C4C9` | `EF C4` | `02` | `02:C4EF` | `02:C4C8` | Post-store cell visibility check. |
| `02:C4E6` | `5A C5` | `02` | `02:C55A` | `02:C4E5` | Conditional batch service after the last cell. |
| `02:C4E9` | `67 C4` | `02` | `02:C467` | `02:C4E8` | Advance to the next command or terminator. |
| `01:EBD5` | `E6 F0` | `01` | `01:F0E6` | `01:EBD4` | The type 0 transporter uses a separate ownership counter. |
| `01:EBE7` | `28 D9 02` | encoded | `02:D928` | `01:EBE6` | Rejected transporter jumps to actor cleanup. |
| `80:F523` | `EC EC 01` | encoded | `01:ECEC` | `80:F522` | Separate transporter bridge operand. The $3B controller does not call this one. |
| `01:ECF1` | `BC EB` | `01` | `01:EBBC` | `01:ECF0` | Transporter phase zero jumps to its own initializer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCC0

Ordinary type 3 slots occupy fifteen 64-byte records. The active byte controls dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Start at $0D18.
80:DCC5  16   8   TCD               ; Make this record the direct page.
80:DCC6  16   8   SEP #$30          ; Force byte A, X and Y before every slot.
80:DCC8   8   8   LDA $00           ; Test the status byte.
80:DCCA   8   8   BEQ $80:DCCF      ; Skip inactive slots.
80:DCCC   8   8   JSR $DD10         ; Enter the dispatcher in the current program bank.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; Leave this loop if the mode changes.
80:DCD4   8   8   REP #$21          ; Use word A and clear carry.
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Advance by one $40-byte record.
80:DCDA  16   8   CMP #$10D8        ; The exclusive upper bound is $10D8.
80:DCDD  16   8   BCC $80:DCC5      ; Repeat for an unsigned lower address.
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 80:DD10

The dispatcher preserves both integer coordinates before selecting a word from the program bank.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20          ; Use word A for the snapshot.
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save X at +$22.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save Y at +$24.
80:DD1A  16   8   SEP #$20          ; Return to byte A.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:DD20   8   8   LDA $0A           ; Read the selector at +$0A.
80:DD22   8   8   ASL A             ; Double $3B to get byte offset $76.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Read the word at $80:FAA5 and jump in bank $80.
```

### 80:FC2E

Type 3 selector $3B bridge in the bank-$80 LoROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:FC2E   8   8   JSL $01CD9B       ; The three-byte operand explicitly names bank $01 for the floor controller.
80:FC32   8   8   RTS               ; Return to the scan that called the dispatcher. The indexed jump did not push another return address.
```

### 01:CD9B

The phase byte directly indexes six local words.

```asm
; Source    M   X   Instruction       Interpretation
01:CD9B   8   8   LDX $01           ; X is byte-sized on entry. It reads the phase, independently of the subtype.
01:CD9D   8   8   JSR ($CDA1,X)     ; Offsets zero, two, six, eight and ten share the gate. Four selects cleanup.
01:CDA0   8   8   RTL               ; The local routine returned with RTS. Return across banks to the bridge.
```

### 01:CDAD

The actor makes one admission decision. The available route skips the patch entirely.

```asm
; Source    M   X   Instruction       Interpretation
01:CDAD   8   8   JSR $CDCC         ; Count stage weapon ownership flags, yielding zero through eight in A.
01:CDB0   8   8   CMP #$02          ; Compare the byte count with two.
01:CDB2   8   8   BMI $01:CDBF      ; BMI tests N from the subtraction. For the actual range only zero and one branch to closure.
01:CDB4   8   8   CMP #$08          ; Test the maximum separately.
01:CDB6   8   8   BEQ $01:CDBF      ; Exactly eight also closes the route.
01:CDB8   8   8   LDA $1FD8         ; Only counts two through seven consult the live outcome flags.
01:CDBB   8   8   BIT #$30          ; Immediate BIT sets Z from A & $30, leaving A unchanged.
01:CDBD   8   8   BEQ $01:CDC2      ; When both bits are clear, jump over the patch request. There is no inverse write.
01:CDBF   8   8   JSR $CDDB         ; The unavailable route writes the floor through a stage-local command.
01:CDC2   8   8   LDA #$04          ; Both outcomes select phase four.
01:CDC4   8   8   STA $01           ; Queue cleanup without waiting for contact, camera or timer conditions.
01:CDC6   8   8   RTS               ; Return to the phase dispatcher.
```

### 01:CDC7

Phase four releases the actor on a later dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:CDC7   8   8   JSL $02D928       ; Clear the actor's core words via the ordinary release service.
01:CDCB   8   8   RTS               ; Return to the phase dispatcher.
```

### 01:CDCC

Count bit 6 in every other byte from $1FCA down to $1FBC.

```asm
; Source    M   X   Instruction       Interpretation
01:CDCC   8   8   LDA #$00          ; Start byte A at zero.
01:CDCE   8   8   LDX #$0E          ; Start byte X at fourteen for the last of eight records.
01:CDD0   8   8   BIT $1FBC,X       ; Memory BIT loads V from bit 6 of the indexed byte. A is unchanged.
01:CDD3   8   8   BVC $01:CDD6      ; BVC skips the increment when ownership is clear. Ammunition and the BIT zero result do not affect the branch.
01:CDD5   8   8   INC A             ; Count the present weapon exactly once.
01:CDD6   8   8   DEX               ; Decrement X twice for the two-byte record stride.
01:CDD7   8   8   DEX
01:CDD8   8   8   BPL $01:CDD0      ; BPL follows N from the second decrement. After zero the byte wraps to $FE and the scan ends.
01:CDDA   8   8   RTS               ; Return count zero through eight. The caller compares it explicitly.
```

### 01:CDDB

Prepare fixed absolute world coordinates for the stage patch interpreter.

```asm
; Source    M   X   Instruction       Interpretation
01:CDDB   8   8   REP #$20          ; Widen A only. The actor remains the direct page.
01:CDDD  16   8   LDA #$0C68        ; Use X = $0C68, or 3176.
01:CDE0  16   8   STA $002C         ; Write absolute low WRAM $002C. This is independent of the actor's +$2C.
01:CDE3  16   8   LDA #$06C8        ; Use Y = $06C8, or 1736.
01:CDE6  16   8   STA $002E         ; Write absolute low WRAM $002E.
01:CDE9  16   8   AND #$00FF        ; Clear the hidden high accumulator byte before narrowing.
01:CDEC  16   8   SEP #$20          ; Return to byte A.
01:CDEE   8   8   LDA #$07          ; Select stage-local patch seven.
01:CDF0   8   8   JSL $02C411       ; The interpreter saves the caller's direct page, data bank and flags before switching context.
01:CDF4   8   8   RTS               ; Return after the request.
```

### 02:D928

The ordinary release helper clears three words and restores byte A.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Widen the accumulator for word clears.
02:D92A  16   8   STZ $00           ; Reset both status and phase.
02:D92C  16   8   STZ $02           ; Reset the two lower state bytes.
02:D92E  16   8   STZ $0E           ; Reset +$0E and +$0F. The coordinates and ID are untouched.
02:D930  16   8   SEP #$20          ; Restore byte A.
02:D932   8   8   RTL               ; Return to the phase-four routine.
```

### 02:C411

Resolve patch seven. The helper converts the stage directory's relative byte offset to a bank-$05 address word.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP               ; Preserve the caller's status, including both widths.
02:C412   8   8   SEP #$30          ; Use byte registers to form the selector.
02:C414   8   8   XBA               ; Expose the hidden accumulator byte for clearing.
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double selector seven to $0E.
02:C419   8   8   TAY               ; Keep that byte index in Y.
02:C41A   8   8   PHD               ; Preserve the actor direct page.
02:C41B   8   8   PHB               ; Preserve the data bank.
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Install DBR $05 for the ROM table and stream reads.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Install direct page zero for the scratch words.
02:C424   8   8   REP #$31          ; Set word A and word indexes and clear carry.
02:C426  16  16   LDA $1FAE         ; Read the current stage from low WRAM.
02:C429  16  16   AND #$00FF        ; Discard the neighboring byte.
02:C42C  16  16   ASL A             ; Doubling stage six gives $0C and guarantees a clear carry.
02:C42D  16  16   TAX
02:C42E  16  16   TYA               ; Recover the doubled selector.
02:C42F  16  16   ADC $E739,X       ; Add $004E from $05:E745. It is a relative byte offset, not an absolute address.
02:C432  16  16   TAX               ; Use offset $005C in X. The next stage offset $005E bounds stage six at eight entries.
02:C433  16  16   LDA $E739,X       ; Read $EC23 at $05:E795. The interpreter now has the patch address in DBR $05.
02:C436  16  16   STA $20           ; Store the stream base in zero-page scratch.
02:C438  16  16   LDX #$5000
02:C43B  16  16   STX $1FE2         ; Start with the foreground destination setting.
02:C43E  16  16   LDX $09C5
02:C441  16  16   STX $1FEE         ; Keep the foreground layout argument.
02:C444  16  16   LDX #$0000        ; Default the layer displacement to zero.
02:C447  16  16   LDA ($20)         ; The first word is $8801. The low byte is the header and $88 is the first command.
02:C449  16  16   BNE $02:C44E      ; The nonzero stream takes the layer-selection branch.
02:C44B  16  16   JMP $C4EB         ; An empty stream would leave immediately.
```

### 02:C44E

Read one horizontal four-cell command. The terminator follows the seven-byte descriptor.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A             ; Shift the header's low bit into carry.
02:C44F  16  16   BCS $02:C460      ; Header $01 preserves the foreground settings and zero layer displacement.
02:C451  16  16   LDX #$5800
02:C454  16  16   STX $1FE2
02:C457  16  16   LDX $09C8
02:C45A  16  16   STX $1FEE
02:C45D  16  16   LDX #$7E00        ; The other layer would use $7E00 instead.
02:C460  16  16   STX $28           ; Record the selected layer displacement.
02:C462  16  16   LDY #$0001        ; Begin command decoding one byte after the stream base.
02:C465  16  16   REP #$20
02:C467  16  16   STZ $1FE6         ; Clear both command bookkeeping words for this run.
02:C46A  16  16   STZ $1FE4
02:C46D  16  16   LDX #$0020        ; Start with the horizontal value $20.
02:C470  16  16   STZ $1FEA         ; Select the X coordinate at scratch offset zero.
02:C473  16  16   LDA ($20),Y       ; Read the command at $05:EC24. After the first run, Y equals eight and $05:EC2B supplies the zero terminator.
02:C475  16  16   AND #$007F        ; Discard the following byte and command bit seven. $88 becomes eight.
02:C478  16  16   BEQ $02:C4EB      ; A zero low-seven-bit value ends the stream.
02:C47A  16  16   LSR A             ; Divide by two. The length is four and bit zero is clear.
02:C47B  16  16   BCC $02:C486      ; Horizontal selection skips the change to coordinate offset two.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA
02:C483  16  16   INC $1FEA
02:C486  16  16   STX $08           ; Save the run parameter.
02:C488  16  16   STA $0A           ; Store the count of four cells.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081        ; Retain bits seven and zero independently of the length.
02:C48F  16  16   STA $1FE8
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y       ; Read the relative X word, zero here.
02:C495  16  16   CLC
02:C496  16  16   ADC $2C           ; Add the caller's fixed X to make the first cell center.
02:C498  16  16   STA $00
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y       ; Read the relative Y word, also zero.
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E           ; Add the fixed Y for every cell in the run.
02:C4A1  16  16   STA $02
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y       ; Read the data offset $007F from $05:EC29.
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; Add the stream base, yielding $ECA2 in bank $05.
02:C4AA  16  16   STA $24           ; Keep the source word cursor separate from the next command index.
02:C4AC  16  16   INY
02:C4AD  16  16   INY
02:C4AE  16  16   PHY               ; Preserve Y at the next command while computing each map destination.
02:C4AF  16  16   LDA $28
02:C4B1  16  16   BNE $02:C4B9      ; A nonzero layer displacement would choose the other lookup.
02:C4B3  16  16   JSL $04BF1B       ; Resolve the current foreground position to a map byte offset.
02:C4B7  16  16   BRA $02:C4BD      ; Continue at the common cell write.
```

### 02:C4BD

The WRAM cell write happens before the separate visibility and update checks.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY               ; Recover the next command index.
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28           ; Add zero for the foreground layer.
02:C4C1  16  16   TAX               ; Use the computed byte displacement in X.
02:C4C2  16  16   LDA ($24)         ; Read one of four $0097 words at $05:ECA2 through $05:ECA8.
02:C4C4  16  16   STA $7E2800,X     ; Write the word to $7E:2800 plus X. This store precedes the following conditional work.
02:C4C8  16  16   JSR $C4EF         ; Perform the per-cell update check only after the foreground word is in memory.
02:C4CB  16  16   INC $24           ; Advance the source pointer twice for a two-byte word.
02:C4CD  16  16   INC $24
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; Offset zero selects X for this run.
02:C4D3  16  16   LDA $00,X         ; Read the selected coordinate.
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010        ; Move by sixteen pixels, giving centers 3176, 3192, 3208 and 3224.
02:C4D9  16  16   STA $00,X         ; Store the next center. Y remains 1736.
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A           ; Subtract one cell from the word count.
02:C4DE  16  16   BNE $02:C4AE      ; Repeat until all four writes have occurred.
02:C4E0  16  16   LDA $1FE4         ; Check the conditional update count.
02:C4E3  16  16   BEQ $02:C4E8      ; Skip the batch call when the count is zero.
02:C4E5  16  16   JSR $C55A
02:C4E8  16  16   JMP $C467         ; Read the next command, the terminator in this stream.
```

### 02:C4EB

Exit the interpreter through the saved execution context.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Restore the data bank.
02:C4EC  16  16   PLD               ; Reinstall the actor slot as direct page.
02:C4ED  16  16   PLP               ; Restore the saved status. The selector $3B caller regains byte A and byte indexes.
```

### 02:C4EE

The cross-bank return follows the caller-width restoration.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; Return to $01:CDF4.
```

### 04:BF1B

Resolve a foreground destination with word A and indexes.

```asm
; Source    M   X   Instruction       Interpretation
04:BF1B  16  16   JSR $BF2F         ; Use the current scratch center at $00 and $02.
04:BF1E  16  16   RTL               ; Return the calculated byte offset in A and X.
```

### 04:BF2F

Derive an address from a live 32-column scene grid, then add the in-scene displacement.

```asm
; Source    M   X   Instruction       Interpretation
04:BF2F  16  16   LDA #$E800
04:BF32  16  16   STA $10           ; Set the low word of the foreground scene map pointer to $E800.
04:BF34  16  16   LDA #$007E
04:BF37  16  16   STA $12           ; Set its bank to $7E.
04:BF39  16  16   LDA $02
04:BF3B  16  16   AND #$00F0        ; Take the in-scene pixel row nibble from Y.
04:BF3E  16  16   ASL A             ; Double to convert sixteen-pixel rows to 32 bytes.
04:BF3F  16  16   STA $04
04:BF41  16  16   LDA $00
04:BF43  16  16   AND #$00FF        ; Take X within the 256-pixel scene.
04:BF46  16  16   LSR A
04:BF47  16  16   LSR A
04:BF48  16  16   LSR A
04:BF49  16  16   AND #$FFFE        ; After three right shifts, clear the low bit. The result is twice the cell column.
04:BF4C  16  16   CLC
04:BF4D  16  16   ADC $04           ; Add the in-scene row offset.
04:BF4F  16  16   STA $06           ; For this patch, the four displacements are $018C, $018E, $0190 and $0192.
04:BF51  16  16   LDA $00
04:BF53  16  16   XBA
04:BF54  16  16   AND #$001F        ; Obtain the low five bits of the scene column, twelve here.
04:BF57  16  16   STA $04
04:BF59  16  16   LDA $02
04:BF5B  16  16   AND #$1F00        ; Extract the five scene row bits, six here.
04:BF5E  16  16   LSR A
04:BF5F  16  16   LSR A
04:BF60  16  16   LSR A
04:BF61  16  16   CLC
04:BF62  16  16   ADC $04           ; Add scene X after converting the row to a 32-entry pitch.
04:BF64  16  16   TAY
04:BF65  16  16   LDA [$10],Y       ; Read the live scene entry at $7E:E8CC for all four positions.
04:BF67  16  16   AND #$00FF        ; Keep only the byte scene identifier.
04:BF6A  16  16   TAY
04:BF6B  16  16   XBA               ; Shift the scene byte to the high byte.
04:BF6C  16  16   ASL A             ; Double to a $0200-byte scene stride in word arithmetic.
04:BF6D  16  16   CLC
04:BF6E  16  16   ADC $06           ; Add the local displacement. The caller adds the foreground base during the long indexed store.
04:BF70  16  16   TAX               ; Copy the byte offset to X while retaining A.
04:BF71  16  16   RTS               ; Return to the foreground lookup wrapper.
```

### 01:EBBC

Independent type 0 transporter initializer. The admission branch corroborates the route condition without sharing an actor.

```asm
; Source    M   X   Instruction       Interpretation
01:EBBC   8   8   INC $01           ; Advance the transporter's own phase.
01:EBBE   8   8   REP #$20
01:EBC0  16   8   LDA #$D846
01:EBC3  16   8   STA $20           ; Install its bounds pointer.
01:EBC5  16   8   SEP #$20          ; Restore byte A before reading the event ID.
01:EBC7   8   8   LDA $0A
01:EBC9   8   8   CMP #$1A          ; Only ID $1A uses this admission test.
01:EBCB   8   8   BNE $01:EBF3      ; Other transporters branch elsewhere.
01:EBCD   8   8   LDA $1FAE
01:EBD0   8   8   CMP #$09          ; Stage nine is the return route.
01:EBD2   8   8   BEQ $01:EBEA      ; That route bypasses the weapon and flag checks.
01:EBD4   8   8   JSR $F0E6         ; Call the separate weapon counter at $01:F0E6.
01:EBD7   8   8   CMP #$02
01:EBD9   8   8   BMI $01:EBE6      ; Reject counts below two.
01:EBDB   8   8   CMP #$08
01:EBDD   8   8   BEQ $01:EBE6      ; Reject eight.
01:EBDF   8   8   LDA $1FD8         ; Read the same outcome flags.
01:EBE2   8   8   BIT #$30          ; Check the same two bits.
01:EBE4   8   8   BEQ $01:EBEA      ; Admit only when both are clear.
01:EBE6   8   8   JML $02D928       ; Release the transporter when access is unavailable. No floor command occurs in this branch.
```

### 01:F0E6

Transporter weapon count, separate from the identical local count in selector $3B.

```asm
; Source    M   X   Instruction       Interpretation
01:F0E6   8   8   LDA #$00
01:F0E8   8   8   LDX #$0E          ; Start at the eighth ownership byte.
01:F0EA   8   8   BIT $1FBC,X       ; Read bit 6 through V.
01:F0ED   8   8   BVC $01:F0F0      ; Skip unowned weapons.
01:F0EF   8   8   INC A             ; Increment the count for an acquired weapon.
01:F0F0   8   8   DEX
01:F0F1   8   8   DEX
01:F0F2   8   8   BPL $01:F0EA      ; Repeat while the byte index stays nonnegative.
01:F0F4   8   8   RTS               ; Return to the transporter test.
```

### 80:F522

Separate type 0 transporter bridge used by the stage-six route.

```asm
; Source    M   X   Instruction       Interpretation
80:F522   8   8   JSL $01ECEC       ; Long-call the transporter. The stage's type 0 ID $1A is a distinct placement at (3144,1930).
80:F526   8   8   RTS               ; Return through the type 0 dispatcher.
```

### 01:ECEC

Transporter entry on initial state zero.

```asm
; Source    M   X   Instruction       Interpretation
01:ECEC   8   8   LDX $01           ; Read the transporter's own phase in byte X.
01:ECEE   8   8   BNE $01:ECF3      ; Later states branch past admission.
01:ECF0   8   8   JMP $EBBC         ; State zero enters the independent transporter initializer.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/native-stage-variants.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/06.xlevel`
- `docs/parity/native-code/x3/x3-doppler-route.md`
- `docs/parity/native-code/x3/x3-service-04be4f.md`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp/Engine/IO/JsonLevelLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Objects/VileTransporter.cs`
- `XSharp.Tests/LevelReaderTests.cs`
- `XSharp.Tests/X3VerticalLiftTests.cs`

## Open questions

- The admission expression was checked over 256 ownership masks and 256 outcome bytes using the decoded branch conditions. Of 65,536 combinations, 49,792 request closure and 15,744 skip the write. These are truth-table counts, not probabilities or evidence that each combination occurs during play.
- JsonLevelLoader selects VileUnavailable using the inverse of VileStageAccessible. StageProgress allows an explicit stage variant override and counts a campaign defeat or native exit weapon once per stage in automatic mode. The ROM decision reads only the eight ownership bits and the two outcome bits on actor dispatch. A changed story state between loading and dispatch could distinguish these paths.
- JsonLevelLoader.ApplyForegroundVariants compares the underlying map by reference with the resolved From map ($0096 here) before applying each $0097. The native foreground store has no previous-word test. An edited source cell can therefore be preserved by that C# path while this ROM controller overwrites it. An open route skips the write and cannot undo an earlier closure by itself. The comparison is static and has not been exercised in a running level.
- The X3 VileFloor class registration in BaseEngine belongs to stage nine ID $39. It should not be used to identify this stage-six $3B event. Neither the X3 enemy roster nor that object switch supplies a dedicated $3B actor. The package variant is the corroborated floor change.
- The local controller does not test the camera, stage number, player position or subtype before the decision. The event scheduler controls when it is reached. No entry into the other phase aliases, live scene number, display timing, host scheduling equivalence or encounter completion has been established by this static review.
