# X1 — Six button masks, remapping conflicts and weapon-switch edges

On the pinned X1 USA 1.0 image, $80:E596 accepts a nonzero binding when all its packed bits are held. Each of six masks is independent. The defaults at $86:EE20 are $40, $80, $20, $08, $04 and $01, mapping to Shot, Jump, Dash, previous weapon, next weapon and the $1000 menu bit. With those defaults the mapped word equals the filtered first-pad sample AND $DFB0. Directions pass through unchanged. The editor uses raw press edges, keeps the highest pressed bit and swaps a conflicting binding with the selected row's old mask. It can also disable a row by shifting the last bit out. The stage compares consecutive mapped words for presses. With switching enabled, holding both weapon directions selects the base weapon even if neither edge is new.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00A7 | 2 | Current filtered first-pad word. Raw bits 8 through 11 become the direction nibble. Raw bits 4 through 7, 14 through 15 and 12 through 13 form the packed byte. | `80:81BB`, `80:E563`, `80:E56B`, `80:E571`, `80:E57B` |
| Low WRAM | $00A9 | 2 | Preceding physical sample used to generate the raw edge word. | `80:81BE` |
| Low WRAM | $00AB | 2 | Raw press bits computed at input sampling. The editor uses this unmapped word even when the gameplay binding for a button has been disabled. | `80:81C2`, `80:EB5C`, `80:EB64`, `80:EB6A`, `80:EB78` |
| Mapper direct-page scratch | $02 | 1 | Packed physical holds. From bit 7 down to 0 the raw word masks are $8000, $4000, $0080, $0040, $0020, $0010, $2000 and $1000. | `80:E569`, `80:E56F`, `80:E579`, `80:E5A3`, `80:E5B4`, `80:E5C7`, `80:E5DC`, `80:E5EF`, `80:E600` |
| Shared direct-page scratch | $00 | 1 | Partial low result for rows 4 and 3 in gameplay. The menu reuses this address as the packed candidate from new button presses or a shifted old binding. | `80:E596`, `80:E5A9`, `80:E5BA`, `80:E5BC`, `80:EB62`, `80:EB89`, `80:EB91`, `80:EB95` |
| Shared direct-page scratch | $01 | 1 | Partial high result for rows 5 and 0 in gameplay. In the editor a separate pass shifts a single $80 bit down to obtain the selected mask or zero. | `80:E598`, `80:E5E2`, `80:E5E4`, `80:E5F5`, `80:EBA9`, `80:EBB2`, `80:EBE0` |
| Low WRAM | $0BDE | 2 | Mapped held word, player +$36/$37. Reachable low bits are $B0. The high byte merges $D0 action bits with $0F directions. | `80:E55B`, `80:E57F`, `80:E5D0`, `80:E609`, `80:E58D`, `81:99E1` |
| Low WRAM | $0BE0 | 2 | Previous mapped word saved before replacing either held byte. | `80:E55E`, `80:E587` |
| Low WRAM | $0BE2 | 2 | Mapped press word at mapper return, player +$3A/$3B. Current mapped input AND complement of the previous mapped input. | `80:E590`, `81:99E9`, `80:C70F` |
| ROM defaults | $86:EE20 | 6 | Six one-byte masks in row order. The initialization loop copies 23 option bytes in total. The bank $87 override copies just the first six. | `80:85F7`, `87:CDE1` |
| Live button masks at $7E:FFC0 | +$00 | 1 | Shot. Default $40 tests raw $4000 and produces $4000 in the mapped word. | `80:E5E6`, `80:E5F1`, `80:E5F5` |
| Live button masks at $7E:FFC0 | +$01 | 1 | Jump. Default $80 tests raw $8000 and produces $8000. | `80:E5F7`, `80:E602`, `80:E608` |
| Live button masks at $7E:FFC0 | +$02 | 1 | Dash. Default $20 tests raw $0080 and produces $0080. | `80:E5BE`, `80:E5C9`, `80:E5CF` |
| Live button masks at $7E:FFC0 | +$03 | 1 | Previous weapon. Default $08 tests raw $0020 and produces $0020. This edge initiates the descending selection scan. | `80:E5AB`, `80:E5B6`, `80:E5BA`, `81:99EB` |
| Live button masks at $7E:FFC0 | +$04 | 1 | Next weapon. Default $04 tests raw $0010 and produces $0010. This edge initiates the ascending selection scan. | `80:E59A`, `80:E5A5`, `80:E5A9`, `81:9A13` |
| Live button masks at $7E:FFC0 | +$05 | 1 | Menu action. Default $01 tests raw $1000 and produces $1000. Packed $02 and $10 are available to the editor but have no default row. | `80:E5D3`, `80:E5DE`, `80:E5E2`, `80:E609`, `80:C712` |
| Options state in WRAM | $7E:FF80 | 1 | Zero-based selected row, wrapped to 0 through 9. Rows 0 through 5 index the button mask array by single bytes. The dispatch table uses twice this index. | `80:EAA2`, `80:EAC4`, `80:EAD3`, `80:EAE4`, `80:EAF0`, `80:EB3F`, `80:EB7E`, `80:EBCD`, `80:EBDB` |
| Options state in WRAM | $7E:FF81 | 1 | Prior cursor value. The comparison permits the row handler to run on an unchanged selection. | `80:EAAA`, `80:EAF4` |
| Backup in WRAM | $7F:F008 | 6 | Temporary copy of the six live button masks. Both indexed loops use offsets five through zero. | `87:CDD8`, `87:CE14` |
| Player direct page $0BA8 | +$33 | 1 | Even weapon selection offset. The switches traverse $00 through $10 in steps of two, skipping unavailable weapons. Zero selects the base weapon. | `81:99EF`, `81:99F7`, `81:99F9`, `81:9A06`, `81:9A0A`, `81:9A1D`, `81:9A1F` |
| Low WRAM | $1F86 | 17 | Lookup span through $1F96 for the switch scans. The reviewed nonzero even indices $02 through $10 select eight candidate bytes at stride two. BIT reads availability from bit 6. Other bytes are outside the scan. | `81:99FD`, `81:9A23` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:9A73` | `59 E5` | `80` | `80:E559` | `80:9A72` | Stage path calls the held-word mapper when $1F7F is zero. |
| `80:E583` | `96 E5` | `80` | `80:E596` | `80:E582` | JSR uses a 16-bit target in the current program bank. The caller has just seeded the direction bits. |
| `80:EB48` | `5C EB` | `80` | `80:EB5C` | `80:EB45` | Options row 0 selects the common editor via program-bank word 0 of ten. The original cursor selects the live mask byte. |
| `80:EB4A` | `5C EB` | `80` | `80:EB5C` | `80:EB45` | Options row 1 selects the common editor via program-bank word 1 of ten. The original cursor selects the live mask byte. |
| `80:EB4C` | `5C EB` | `80` | `80:EB5C` | `80:EB45` | Options row 2 selects the common editor via program-bank word 2 of ten. The original cursor selects the live mask byte. |
| `80:EB4E` | `5C EB` | `80` | `80:EB5C` | `80:EB45` | Options row 3 selects the common editor via program-bank word 3 of ten. The original cursor selects the live mask byte. |
| `80:EB50` | `5C EB` | `80` | `80:EB5C` | `80:EB45` | Options row 4 selects the common editor via program-bank word 4 of ten. The original cursor selects the live mask byte. |
| `80:EB52` | `5C EB` | `80` | `80:EB5C` | `80:EB45` | Options row 5 selects the common editor via program-bank word 5 of ten. The original cursor selects the live mask byte. |
| `80:EBE7` | `FB EC` | `80` | `80:ECFB` | `80:EBE6` | Refresh the six binding rows after the edit or no-input path. |
| `80:EBED` | `A6 EA` | `80` | `80:EAA6` | `80:EBEC` | Loop to the navigation entry while preserving the current cursor. |
| `81:8180` | `C9 99` | `81` | `81:99C9` | `81:817F` | Player post-action call to the switch button handler. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:81BB

Publish raw held and newly pressed words on the input sampling path.

```asm
; Source    M   X   Instruction       Interpretation
80:81BB  16  16   STX $A7           ; Store the filtered first-pad sample. REP #$30 at $80:81A1 established 16-bit A and index registers.
80:81BD  16  16   TXA
80:81BE  16  16   EOR $A9           ; Compare with the preceding raw sample using exclusive OR.
80:81C0  16  16   AND $A7           ; Keep changed bits only where the current button is down.
80:81C2  16  16   STA $AB           ; Publish raw edges used by the options editor. Stage input has a separate edge calculation.
```

### 80:85DC

Check whether the option defaults need to be copied.

```asm
; Source    M   X   Instruction       Interpretation
80:85DC   8   8   LDX #$1F          ; Start with the last of 32 header bytes. The adjacent LDX and LDY instructions establish eight-bit index operands.
80:85DE   8   8   LDY #$00          ; Start a count of differing bytes.
80:85E0   8   8   LDA $80FFC0,X     ; Read one ROM header byte from the explicit bank $80.
80:85E4   8   8   CMP $7EFFA0,X     ; Compare with the saved WRAM byte at this offset.
80:85E8   8   8   STA $7EFFA0,X     ; Write the current byte back. STA preserves the comparison flags.
80:85EC   8   8   BEQ $80:85EF      ; An equal byte does not increment the mismatch count.
80:85EE   8   8   INY
80:85EF   8   8   DEX
80:85F0   8   8   BPL $80:85E0      ; Continue down to offset zero.
80:85F2   8   8   DEY               ; The count is between zero and 32. Only zero underflows into a negative byte.
80:85F3   8   8   BMI $80:8607      ; Skip the defaults copy when all bytes matched.
```

### 80:85F5

Copy the option defaults when the initialization branch is taken.

```asm
; Source    M   X   Instruction       Interpretation
80:85F5   8   8   LDX #$16          ; Start at byte offset $16. The two-byte LDX and the adjacent byte-mode loop use X=8.
80:85F7   8   8   LDA $86EE20,X     ; Fetch the current byte from the long-indexed ROM source. Its first six entries are the controller masks.
80:85FB   8   8   STA $7EFFC0,X     ; Write the corresponding byte to the live WRAM options area.
80:85FF   8   8   DEX
80:8600   8   8   BPL $80:85F7      ; DEX and BPL include index zero. The loop copies 23 bytes in descending order, only six of which are button mappings.
```

### 80:9A6A

Show the conditional stage mapping call.

```asm
; Source    M   X   Instruction       Interpretation
80:9A6A   8   8   INC $0B9C         ; Advance the stage counter independently of whether mapping runs.
80:9A6D   8   8   LDA $1F7F
80:9A70   8   8   BNE $80:9A75      ; A nonzero $1F7F bypasses the mapper at this call site.
80:9A72   8   8   JSR $E559         ; Call the stage mapper in bank $80.
```

### 80:C70F

Check the row 5 press in the menu handler.

```asm
; Source    M   X   Instruction       Interpretation
80:C70F   8   8   LDA $0BE3         ; Read the high mapped edge byte.
80:C712   8   8   BIT #$10          ; Test bit 4, the mapped word position $1000 populated by row 5.
80:C714   8   8   BEQ $80:C738      ; Skip this branch of menu processing if the action was not newly pressed.
```

### 80:E559

Pack physical input, call the six-mask translator and calculate mapped rising edges.

```asm
; Source    M   X   Instruction       Interpretation
80:E559   8   8   REP #$20          ; Select a word accumulator to copy both held bytes together.
80:E55B  16   8   LDA $0BDE         ; Read the mapped word from the preceding accepted update.
80:E55E  16   8   STA $0BE0         ; Retain the word for the edge calculation.
80:E561  16   8   SEP #$30          ; Select M=8 and X=8 before packing. The mask translator inherits these widths.
80:E563   8   8   LDA $A7
80:E565   8   8   LSR A
80:E566   8   8   LSR A
80:E567   8   8   AND #$3C          ; After two right shifts, retain raw low-byte bits 4 through 7 in packed positions 2 through 5.
80:E569   8   8   STA $02           ; Initialize the temporary packed byte.
80:E56B   8   8   LDA $A8
80:E56D   8   8   AND #$C0
80:E56F   8   8   TSB $02           ; Insert the top two bits of raw high byte $A8 in positions 6 and 7.
80:E571   8   8   LDA $A8
80:E573   8   8   LSR A
80:E574   8   8   LSR A
80:E575   8   8   LSR A
80:E576   8   8   LSR A
80:E577   8   8   AND #$03
80:E579   8   8   TSB $02           ; Insert raw high-byte bits 4 and 5 in packed positions 0 and 1.
80:E57B   8   8   LDA $A8
80:E57D   8   8   AND #$0F          ; The four direction bits bypass the mask table.
80:E57F   8   8   STA $0BDF         ; Seed the high output byte with directions only, clearing any previous upper bits.
80:E582   8   8   JSR $E596         ; Translate six independent masks against the packed byte $02.
80:E585   8   8   REP #$20          ; Recombine the two output bytes for the edge calculation.
80:E587  16   8   LDA $0BE0
80:E58A  16   8   EOR #$FFFF        ; Complement the saved mapped word.
80:E58D  16   8   AND $0BDE         ; AND with current mapped holds. A bit survives only if it has just become set.
80:E590  16   8   STA $0BE2         ; Publish the mapped edges at player +$3A and +$3B.
80:E593  16   8   SEP #$20          ; Restore byte operations before returning.
80:E595   8   8   RTS
```

### 80:E596

Initialize both result accumulators and reject a disabled row 4.

```asm
; Source    M   X   Instruction       Interpretation
80:E596   8   8   STZ $00           ; Clear the partial low result.
80:E598   8   8   STZ $01           ; Clear the partial high result.
80:E59A   8   8   LDA $7EFFC4       ; Row 4 begins the low-byte sequence. The long address fixes the bank at $7E.
80:E59E   8   8   BNE $80:E5A3      ; Only a nonzero mask enters the containment comparison.
80:E5A0   8   8   CLC               ; Zero means disabled. Explicitly clear carry to avoid accepting a vacuous match.
80:E5A1   8   8   BRA $80:E5A9      ; Feed that clear carry directly into the first rotate.
```

### 80:E5A3

Accumulate row 4, then test whether row 3 is enabled.

```asm
; Source    M   X   Instruction       Interpretation
80:E5A3   8   8   AND $02           ; Retain only requested bits present in the packed input.
80:E5A5   8   8   CMP $7EFFC4       ; The masked value cannot exceed the mask. With stable masks, CMP sets carry exactly when every requested bit is held.
80:E5A9   8   8   ROR $00           ; Insert row 4 at bit 7 of scratch $00. Three later shifts place it at mapped bit 4.
80:E5AB   8   8   LDA $7EFFC3       ; Load row 3.
80:E5AF   8   8   BNE $80:E5B4      ; A nonzero mask takes the comparison path.
80:E5B1   8   8   CLC               ; Disable this action by clearing carry.
80:E5B2   8   8   BRA $80:E5BA      ; Join at the second rotate.
```

### 80:E5B4

Insert row 3 and reserve an unused low-byte position.

```asm
; Source    M   X   Instruction       Interpretation
80:E5B4   8   8   AND $02
80:E5B6   8   8   CMP $7EFFC3       ; Compare the packed intersection with row 3.
80:E5BA   8   8   ROR $00           ; Insert row 3 above row 4.
80:E5BC   8   8   LSR $00           ; Shift in a zero that will finish at bit 6 of the low output byte.
80:E5BE   8   8   LDA $7EFFC2       ; Load the row 2 mask for dash.
80:E5C2   8   8   BNE $80:E5C7      ; A nonzero mask requires all its bits.
80:E5C4   8   8   CLC               ; A disabled dash mask clears carry.
80:E5C5   8   8   BRA $80:E5CD      ; Join at the final low-byte rotate.
```

### 80:E5C7

Write the complete low result and begin row 5.

```asm
; Source    M   X   Instruction       Interpretation
80:E5C7   8   8   AND $02
80:E5C9   8   8   CMP $7EFFC2       ; Test row 2 containment.
80:E5CD   8   8   LDA $00           ; Load the partial result without changing the comparison carry.
80:E5CF   8   8   ROR A             ; Insert row 2 at bit 7. Rows 3 and 4 finish at bits 5 and 4.
80:E5D0   8   8   STA $0BDE         ; Replace the low mapped byte in full. Only $80, $20 and $10 can be set.
80:E5D3   8   8   LDA $7EFFC5       ; Load row 5 for high-byte bit 4.
80:E5D7   8   8   BNE $80:E5DC      ; Take the compare path for a nonzero mask.
80:E5D9   8   8   CLC               ; A disabled row contributes zero.
80:E5DA   8   8   BRA $80:E5E2      ; Skip comparison while retaining clear carry.
```

### 80:E5DC

Insert row 5 and reserve the unused high-byte position.

```asm
; Source    M   X   Instruction       Interpretation
80:E5DC   8   8   AND $02
80:E5DE   8   8   CMP $7EFFC5       ; Compare the packed intersection with row 5.
80:E5E2   8   8   ROR $01           ; Rotate row 5 into scratch $01.
80:E5E4   8   8   LSR $01           ; Insert zero. It will finish at bit 5 of the high mapped byte.
80:E5E6   8   8   LDA $7EFFC0       ; Read row 0, the Shot binding.
80:E5EA   8   8   BNE $80:E5EF      ; Test containment only for a nonzero mask.
80:E5EC   8   8   CLC               ; Disabled Shot contributes zero.
80:E5ED   8   8   BRA $80:E5F5      ; Join the Shot rotate without a comparison.
```

### 80:E5EF

Accumulate Shot and check whether Jump is enabled.

```asm
; Source    M   X   Instruction       Interpretation
80:E5EF   8   8   AND $02
80:E5F1   8   8   CMP $7EFFC0       ; Set carry when every packed input bit required for Shot is present.
80:E5F5   8   8   ROR $01           ; Insert Shot at bit 7 of the partial high result.
80:E5F7   8   8   LDA $7EFFC1       ; Read row 1, the Jump binding.
80:E5FB   8   8   BNE $80:E600      ; Only a nonzero binding takes the comparison path.
80:E5FD   8   8   CLC               ; Clear carry for disabled Jump.
80:E5FE   8   8   BRA $80:E606      ; Join the final rotate without comparing zero.
```

### 80:E600

Merge the three high action bits with the unmodified directional nibble.

```asm
; Source    M   X   Instruction       Interpretation
80:E600   8   8   AND $02
80:E602   8   8   CMP $7EFFC1       ; Carry indicates that all bits required by Jump are held.
80:E606   8   8   LDA $01           ; Recover the partial high result without disturbing carry.
80:E608   8   8   ROR A             ; Place Jump at bit 7, Shot at bit 6 and row 5 at bit 4.
80:E609   8   8   TSB $0BDF         ; TSB merges these bits into the high output byte. The caller already removed stale actions at $80:E57F.
80:E60C   8   8   RTS               ; Return to the mapped edge calculation with M and X still eight bits.
```

### 80:EAA0

Initialize the option cursor and handle a new downward press.

```asm
; Source    M   X   Instruction       Interpretation
80:EAA0   8   8   LDA #$00
80:EAA2   8   8   STA $7EFF80       ; Start with row zero.
80:EAA6   8   8   LDA $7EFF80
80:EAAA   8   8   STA $7EFF81       ; Save the current row to detect a change later.
80:EAAE   8   8   LDA $7EFF86
80:EAB2   8   8   BEQ $80:EAB9      ; Only decrement the auxiliary countdown if nonzero.
80:EAB4   8   8   DEC A
80:EAB5   8   8   STA $7EFF86       ; Store the decremented countdown.
80:EAB9   8   8   LDA $AC           ; Read the raw high press byte rather than a player-mapped edge.
80:EABB   8   8   BIT #$04
80:EABD   8   8   BEQ $80:EACA      ; Without a Down edge, test Up.
80:EABF   8   8   LDA $7EFF80
80:EAC3   8   8   INC A
80:EAC4   8   8   STA $7EFF80       ; Advance the selection by one.
80:EAC8   8   8   BRA $80:EADC      ; Proceed to the wrap check.
```

### 80:EACA

Move the option cursor upward.

```asm
; Source    M   X   Instruction       Interpretation
80:EACA   8   8   BIT #$08
80:EACC   8   8   BEQ $80:EAD9      ; With neither vertical edge, try the auxiliary navigation routine.
80:EACE   8   8   LDA $7EFF80
80:EAD2   8   8   DEC A
80:EAD3   8   8   STA $7EFF80       ; Subtract one from the selection.
80:EAD7   8   8   BRA $80:EADC      ; Normalize the new row.
```

### 80:EAD9

Normalize the low side of the ten-row menu.

```asm
; Source    M   X   Instruction       Interpretation
80:EAD9   8   8   JSR $EE49         ; Use the auxiliary navigation path if no vertical edge was present.
80:EADC   8   8   LDA $7EFF80
80:EAE0   8   8   BPL $80:EAEA      ; Nonnegative values go to the upper bound check.
80:EAE2   8   8   LDA #$09
80:EAE4   8   8   STA $7EFF80       ; Wrap a negative selection to the last row, nine.
80:EAE8   8   8   BRA $80:EAF4      ; Proceed to the change test.
```

### 80:EAEA

Normalize the upper side and gate dispatch on cursor stability.

```asm
; Source    M   X   Instruction       Interpretation
80:EAEA   8   8   CMP #$0A
80:EAEC   8   8   BCC $80:EAF4      ; Values below ten are in range.
80:EAEE   8   8   LDA #$00
80:EAF0   8   8   STA $7EFF80       ; Wrap values ten and above on this branch to zero.
80:EAF4   8   8   LDA $7EFF81
80:EAF8   8   8   CMP $7EFF80       ; Compare the saved cursor with the normalized one.
80:EAFC   8   8   BEQ $80:EB3F      ; Only an unchanged row branches to the action dispatcher. Cursor-change handling is separate.
```

### 80:EB3F

Dispatch the options row as a word index.

```asm
; Source    M   X   Instruction       Interpretation
80:EB3F   8   8   LDA $7EFF80       ; Load the normalized zero-based cursor from long WRAM.
80:EB43   8   8   ASL A             ; Multiply by two for little-endian handler words.
80:EB44   8   8   TAX
80:EB45   8   8   JMP ($EB48,X)     ; Rows zero through five share $EB5C. The remaining four entries handle other options.
```

### 80:EB5C

Pack newly pressed physical buttons or shift the selected nonzero binding.

```asm
; Source    M   X   Instruction       Interpretation
80:EB5C   8   8   LDA $AB           ; Start with the raw press word at $AB/$AC. Gameplay at $E559 instead reads held input at $A7/$A8.
80:EB5E   8   8   AND #$F0
80:EB60   8   8   LSR A
80:EB61   8   8   LSR A
80:EB62   8   8   STA $00           ; Move low-byte bits 4 through 7 into the candidate at bits 2 through 5.
80:EB64   8   8   LDA $AC
80:EB66   8   8   AND #$C0
80:EB68   8   8   TSB $00           ; Add high-byte bits 6 and 7.
80:EB6A   8   8   LDA $AC
80:EB6C   8   8   LSR A
80:EB6D   8   8   LSR A
80:EB6E   8   8   LSR A
80:EB6F   8   8   LSR A
80:EB70   8   8   AND #$03
80:EB72   8   8   TSB $00           ; Add high-byte bits 4 and 5 as bits 0 and 1.
80:EB74   8   8   LDA $00
80:EB76   8   8   BNE $80:EBA7      ; A physical button press takes priority over horizontal cycling.
80:EB78   8   8   LDA $AC
80:EB7A   8   8   BIT #$03
80:EB7C   8   8   BEQ $80:EBE6      ; With no button and no horizontal edge, refresh without changing any binding.
80:EB7E   8   8   LDA $7EFF80       ; Reuse the cursor directly as a byte index, now restricted to rows zero through five.
80:EB82   8   8   TAX
80:EB83   8   8   LDA $7EFFC0,X     ; Read the current one-byte binding.
80:EB87   8   8   BEQ $80:EB99      ; An empty binding needs a starting endpoint.
80:EB89   8   8   STA $00           ; Copy the nonzero binding to the candidate.
80:EB8B   8   8   LDA $AC
80:EB8D   8   8   BIT #$02
80:EB8F   8   8   BEQ $80:EB95      ; Without Left, take the right-shift path.
80:EB91   8   8   ASL $00           ; Left doubles the mask. Shifting $80 out produces the disabled value zero.
80:EB93   8   8   BRA $80:EBA7      ; Normalize the resulting candidate.
```

### 80:EB95

Shift an existing binding to the right.

```asm
; Source    M   X   Instruction       Interpretation
80:EB95   8   8   LSR $00           ; Right halves the mask. Shifting $01 out produces zero.
80:EB97   8   8   BRA $80:EBA7      ; Join the candidate selection loop.
```

### 80:EB99

Cycle left from an empty binding.

```asm
; Source    M   X   Instruction       Interpretation
80:EB99   8   8   LDA $AC
80:EB9B   8   8   BIT #$02
80:EB9D   8   8   BEQ $80:EBA3      ; If no Left edge is present, choose the opposite endpoint.
80:EB9F   8   8   LDA #$01          ; Left on an empty slot seeds the lowest bit.
80:EBA1   8   8   BRA $80:EBA5      ; Store that seed.
```

### 80:EBA3

Cycle right from an empty binding.

```asm
; Source    M   X   Instruction       Interpretation
80:EBA3   8   8   LDA #$80          ; Right on an empty slot seeds the highest bit.
80:EBA5   8   8   STA $00           ; Commit the candidate for both empty-slot directions.
```

### 80:EBA7

Reduce any candidate to the highest set bit or zero.

```asm
; Source    M   X   Instruction       Interpretation
80:EBA7   8   8   LDA #$80
80:EBA9   8   8   STA $01           ; Initialize the result mask at $80.
80:EBAB   8   8   LDA $00
80:EBAD   8   8   LDX #$00          ; Count shifts with an eight-bit X. The following two-byte LDX and CPX delimit the width.
80:EBAF   8   8   ASL A             ; Shift the candidate toward carry, most significant bit first.
80:EBB0   8   8   BCS $80:EBBB      ; The first one wins even if several raw buttons arrived together.
80:EBB2   8   8   LSR $01           ; Advance the result mask in the opposite direction after each miss.
80:EBB4   8   8   INX
80:EBB5   8   8   CPX #$09
80:EBB7   8   8   BCS $80:EBBB      ; Exit at nine missed tests. After eight misses the result mask is already zero and remains so.
80:EBB9   8   8   BRA $80:EBAF      ; Try the next candidate bit.
```

### 80:EBBB

Search existing bindings for the selected mask in reverse row order.

```asm
; Source    M   X   Instruction       Interpretation
80:EBBB   8   8   LDX #$05          ; Start at the final valid binding index, five.
80:EBBD   8   8   LDA $7EFFC0,X     ; Read the live mask from the long WRAM table.
80:EBC1   8   8   BEQ $80:EBC7      ; Skip empty rows, so a zero candidate cannot displace another empty row.
80:EBC3   8   8   CMP $01
80:EBC5   8   8   BEQ $80:EBCC      ; An exact nonzero match transfers the selected row's prior binding to this owner.
80:EBC7   8   8   DEX
80:EBC8   8   8   BPL $80:EBBD      ; Test rows five through zero inclusively.
80:EBCA   8   8   BRA $80:EBDB      ; Without a matching owner, write the new binding directly.
```

### 80:EBCC

Exchange a conflicting binding, write the result and return to the menu loop.

```asm
; Source    M   X   Instruction       Interpretation
80:EBCC   8   8   PHX               ; Save the index of the matching owner.
80:EBCD   8   8   LDA $7EFF80       ; Fetch the selected row.
80:EBD1   8   8   TAX
80:EBD2   8   8   LDA $7EFFC0,X     ; Read its old binding, including zero.
80:EBD6   8   8   PLX               ; Restore the prior owner index.
80:EBD7   8   8   STA $7EFFC0,X     ; Give the prior owner the selected row's old binding.
80:EBDB   8   8   LDA $7EFF80       ; Reload the selected index on both conflict and no-conflict paths.
80:EBDF   8   8   TAX
80:EBE0   8   8   LDA $01
80:EBE2   8   8   STA $7EFFC0,X     ; Store the normalized one-bit mask or zero in the selected row.
80:EBE6   8   8   JSR $ECFB         ; Refresh the six binding rows, including when no edit was requested.
80:EBE9   8   8   JSR $8100         ; Call the menu update helper.
80:EBEC   8   8   JMP $EAA6         ; Iterate without resetting the selected row.
```

### 81:817F

Locate the player-side weapon-switch consumer.

```asm
; Source    M   X   Instruction       Interpretation
81:817F   8   8   JSR $99C9         ; Call the button handler after action dispatch. Player entry set D=$0BA8 and byte widths, matching the immediate comparisons in the handler.
```

### 81:99C8

Return through the common early exit.

```asm
; Source    M   X   Instruction       Interpretation
81:99C8   8   8   RTS               ; The eligibility tests branch backward here with no selection change.
```

### 81:99C9

Test switch eligibility, the two-button shortcut and the previous-weapon edge.

```asm
; Source    M   X   Instruction       Interpretation
81:99C9   8   8   LDA $1F23
81:99CC   8   8   BNE $81:99C8      ; Skip switching while $1F23 is nonzero.
81:99CE   8   8   LDA $35
81:99D0   8   8   BNE $81:99C8      ; Skip while player projectile ownership at +$35 is nonzero.
81:99D2   8   8   LDA $1F31
81:99D5   8   8   BNE $81:99C8      ; A nonzero $1F31 also bypasses the switch.
81:99D7   8   8   LDA $02
81:99D9   8   8   CMP #$18
81:99DB   8   8   BEQ $81:99C8      ; Action $18 is excluded.
81:99DD   8   8   CMP #$42
81:99DF   8   8   BEQ $81:99C8      ; Action $42 is excluded as well.
81:99E1   8   8   LDA $36           ; Read held input at player +$36, the mapped low byte.
81:99E3   8   8   AND #$30
81:99E5   8   8   CMP #$30
81:99E7   8   8   BEQ $81:9A0A      ; Both $20 and $10 held choose weapon zero without requiring an edge.
81:99E9   8   8   LDA $3A           ; Otherwise use the mapped low press byte at +$3A.
81:99EB   8   8   BIT #$20
81:99ED   8   8   BEQ $81:9A13      ; Without a fresh $20, check $10 instead.
81:99EF   8   8   LDA $33
81:99F1   8   8   BEQ $81:9A04      ; Cycling backward from zero starts the scan at $10.
81:99F3   8   8   CMP #$02
81:99F5   8   8   BEQ $81:9A0A      ; Stepping backward from $02 selects zero directly.
81:99F7   8   8   DEC $33           ; Subtract one from the even weapon offset.
81:99F9   8   8   DEC $33           ; Subtract a second unit to reach the previous entry.
81:99FB   8   8   LDX $33
81:99FD   8   8   BIT $1F86,X       ; Read bit 6 of the candidate entry into V.
81:9A00   8   8   BVS $81:9A28      ; Accept an entry when that bit is set.
81:9A02   8   8   BRA $81:99EF      ; Otherwise continue the backward scan.
```

### 81:9A04

Wrap the backward weapon search.

```asm
; Source    M   X   Instruction       Interpretation
81:9A04   8   8   LDA #$10
81:9A06   8   8   STA $33           ; Store the highest ordinary selection offset $10.
81:9A08   8   8   BRA $81:99FB      ; Test availability before accepting this wrapped candidate.
```

### 81:9A0A

Choose the base weapon directly.

```asm
; Source    M   X   Instruction       Interpretation
81:9A0A   8   8   STZ $33           ; Clear the current selection. This is also the path for both switch buttons held.
81:9A0C   8   8   LDA #$04
81:9A0E   8   8   STA $1F12         ; Set the associated global value to four.
81:9A11   8   8   BRA $81:9A3F      ; Join the weapon quota refresh at $81:9A3F.
```

### 81:9A13

Scan forward on a fresh $10 press.

```asm
; Source    M   X   Instruction       Interpretation
81:9A13   8   8   BIT #$10          ; The mapped edge byte is still in A.
81:9A15   8   8   BEQ $81:9A65      ; Without a fresh $10 press the handler returns.
81:9A17   8   8   LDA $33
81:9A19   8   8   CMP #$10
81:9A1B   8   8   BEQ $81:9A0A      ; Advancing beyond $10 selects the base weapon directly.
81:9A1D   8   8   INC $33           ; Increment the even selection offset.
81:9A1F   8   8   INC $33           ; Increment again to advance one two-byte step.
81:9A21   8   8   LDX $33
81:9A23   8   8   BIT $1F86,X       ; Test bit 6 of the candidate byte using the same indexed lookup.
81:9A26   8   8   BVC $81:9A17      ; Skip unavailable entries and repeat until an entry qualifies or the scan wraps.
```

### 81:9A65

Return with no switch edge.

```asm
; Source    M   X   Instruction       Interpretation
81:9A65   8   8   RTS               ; The no-edge path exits without modifying the selection.
```

### 87:CDD2

Save all six bindings before temporarily applying the defaults.

```asm
; Source    M   X   Instruction       Interpretation
87:CDD2   8   8   LDX #$05          ; The loop uses byte widths as shown by LDX #$05 and the adjacent byte immediates at $87:CDC8 and $87:CDCE.
87:CDD4   8   8   LDA $7EFFC0,X     ; Read the live mask at the selected byte offset.
87:CDD8   8   8   STA $7FF008,X     ; Copy to a separate backup in bank $7F.
87:CDDC   8   8   DEX
87:CDDD   8   8   BPL $87:CDD4      ; Preserve all six bytes in descending order.
87:CDDF   8   8   LDX #$05          ; Reset the same upper bound for the defaults loop.
87:CDE1   8   8   LDA $86EE20,X     ; Fetch one byte from the same ROM table used by boot initialization.
87:CDE5   8   8   STA $7EFFC0,X     ; Replace only one of the six binding slots.
87:CDE9   8   8   DEX
87:CDEA   8   8   BPL $87:CDE1      ; Repeat from index five down through zero.
87:CDEC   8   8   RTS
```

### 87:CE12

Restore the saved bindings on the later exit path.

```asm
; Source    M   X   Instruction       Interpretation
87:CE12   8   8   LDX #$05          ; Use the same six-slot bound. This path follows the $FF comparison at $87:CDFE and its untaken BNE.
87:CE14   8   8   LDA $7FF008,X     ; Read the saved byte from bank $7F.
87:CE18   8   8   STA $7EFFC0,X     ; Restore the corresponding live option byte in bank $7E.
87:CE1C   8   8   DEX
87:CE1D   8   8   BPL $87:CE14      ; Include index zero and then return.
87:CE1F   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-interrupts.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `docs/parity/native-code/x1/x1-dash-command.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/x1-charge-admission.md`
- `XSharp/Engine/Input/JoystickInputMapper.cs`
- `XSharp/Engine/Input/GamepadLayout.cs`
- `XSharp/Engine/Keys.cs`

## Open questions

- Static analysis only. No emulator, input device or XSharp replay was run. Addresses assume the ordinary game direct page for $00 through $AC and the low-WRAM mirror for absolute addresses. The player switch handler uses D=$0BA8 instead.
- A nonzero multi-bit mask is accepted by the reader if all bits match, assuming an unchanged binding during the load and compare. The reviewed editor normally produces a single bit or zero. No ordinary editor path creating a chord was established.
- The bank $87 loops prove a temporary replacement and restoration of six masks. The trigger, all early exits and persistence of options across resets were not traced. The full menu action after a $1000 press is outside the reviewed path.
- XSharp's JoystickInputMapper reads one button index per action and also translates the directional pad. Its Keys values differ from the native mapped word. This comparison covers the named input adapter only and does not establish how every replay or host preserves native binding swaps, disabled rows or edge timing.
