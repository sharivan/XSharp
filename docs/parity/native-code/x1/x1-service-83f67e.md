# X1 — Capsule window scanline tables and HDMA channel setup

The X1 USA capsule window writes two adjacent count and boundary tables for WH0 and WH1. Each starts with the upper outside band, then the window, then the lower outside band. With center (128,80) and half extents (88,48), the horizontal bounds are 40 through 216 inclusive over rows 32 through 127. The right table starts at $00:0ADB for half heights 0 through 16 and $00:0AD9 for 17 through 48 because the bottom run stops requiring a split. At height zero the middle count itself is zero, ending the table early. Closing rebuilds on the last decrement and can wait for resources only on a later visit. Two seven-byte descriptors connect the tables to channels 7 and 6. The scheduled copy from $0B22 to $0AD2 explains why the computed right pointer addresses a different base from the stores.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Window actor direct page | +$04 | 2 | Two unsigned center bytes, X then Y. The capsule arguments are 128 and 80 pixels. | `83:F680`, `83:F6AD`, `83:F6BA`, `83:F6E4`, `83:F70D`, `83:F71A` |
| Window actor direct page | +$1A | 2 | Byte half width and byte half height. These range from zero to 88 pixels and zero to 48 scanlines on the capsule path. The arithmetic is modulo 256. | `83:F605`, `83:F60E`, `83:F683`, `83:F69B`, `83:F6B0`, `83:F710` |
| Window actor direct page | +$02 | 1 | Even secondary dispatch offset. Closing at four writes six once neither axis changed and the resource queue is idle. | `83:F613`, `83:F618`, `83:F61C` |
| Shared low WRAM | $0000 | 1 | Absolute scratch. Counts zero to two changed extents before redraw. The split helper then reuses it for an outside boundary byte, $FF on the left or zero on the right. | `83:F5FB`, `83:F602`, `83:F60B`, `83:F610`, `83:F6C5`, `83:F723`, `83:F73D` |
| Shared low WRAM | $1F25 | 1 | Nonzero defers closing teardown only when both extents were already zero at entry. | `83:F615`, `83:F618` |
| Shared low WRAM | $1F7B | 1 | Color reset selector. Four skips the window and fixed-color resets without skipping the descriptor clears. | `83:F62D`, `83:F632`, `83:F65F`, `83:F662` |
| Shared low WRAM | $1F7A | 1 | Stage byte. Zero bypasses the two shared scene-byte resets. | `83:F654`, `83:F657`, `83:F659`, `83:F65C` |
| Shared low WRAM | $0AA1 | 49 | Seven records of seven bytes, mapped to channels 7 down to 1. Each holds active flag, transfer mode, destination register offset, table pointer low and high, table bank and indirect bank. $83:F5AE installs the first two records from $86:E017. Closing clears their flags only. | `83:F65F`, `83:F662`, `80:8289`, `80:8291`, `80:8297`, `80:829D`, `80:82A3`, `80:82A9`, `80:82AF`, `80:82BA`, `80:82BF` |
| Shared low WRAM | $0AAB | 2 | Address word at offset three of the second record, immediately followed by bank zero. The template starts with $0AD9. Each build replaces it with $0AD2 plus the encoded left-table length, including its terminator. | `83:F6D5`, `83:F6D8`, `83:F6DC`, `83:F6DF`, `80:829D`, `80:82A3` |
| Bank $00 low WRAM | $0B22 | 80 | Staging area for the whole block move. The capsule uses only the leading 14 or 18 bytes, two tables of count and boundary pairs followed by one zero each. A zero middle count can stop the HDMA read before the physically appended terminator. | `83:F691`, `83:F6AA`, `83:F6B2`, `83:F6D5`, `83:F6F3`, `83:F712`, `83:F733`, `80:8413`, `80:8419`, `80:841C` |
| Bank $00 low WRAM | $0AD2 | 80 | Live block copied from the staging area. Channel 7 reads the left table at its base. Channel 6 reads the right table at offset seven or nine for this capsule. | `83:F6DC`, `83:F6DF`, `80:8416`, `80:8419`, `80:841C` |
| Display-update direct page | +$C3 | 1 | HDMA enable byte. Seven shifts insert descriptor flags in order. A final shift inserts zero for channel zero. Bits 7 and 6 represent the first two records. | `80:8283`, `80:82B6`, `80:82C5`, `80:840A`, `80:840C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:F68F` | `37 F7` | `83` | `83:F737` | `83:F68E` | Bank $83 prefix writer for the left top band if the unsigned count reaches 128. |
| `83:F6A8` | `37 F7` | `83` | `83:F737` | `83:F6A7` | Bank $83 prefix writer for the left middle band if the unsigned count reaches 128. |
| `83:F6C9` | `37 F7` | `83` | `83:F737` | `83:F6C8` | Bank $83 prefix writer for the left bottom band if the unsigned count reaches 128. |
| `83:F6F1` | `37 F7` | `83` | `83:F737` | `83:F6F0` | Bank $83 prefix writer for the right top band if the unsigned count reaches 128. |
| `83:F708` | `37 F7` | `83` | `83:F737` | `83:F707` | Bank $83 prefix writer for the right middle band if the unsigned count reaches 128. |
| `83:F727` | `37 F7` | `83` | `83:F737` | `83:F726` | Bank $83 prefix writer for the right bottom band if the unsigned count reaches 128. |
| `83:F667` | `7E F6` | `83` | `83:F67E` | `83:F666` | Closing redraw calls the same scanline builder as initialization and opening. The word resolves in program bank $83. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:F5FB

Closing phase at $83:F5FB, reached through secondary byte offset four at $83:F5BA. The small-pool dispatch enters with both widths at eight bits.

```asm
; Source    M   X   Instruction       Interpretation
83:F5FB   8   8   STZ $0000         ; Reuse absolute address zero as a count of axes that shrink during this visit.
83:F5FE   8   8   LDA $1A
83:F600   8   8   BEQ $83:F607      ; Skip the width decrement when already zero.
83:F602   8   8   INC $0000         ; Count one changed axis.
83:F605   8   8   DEC $1A           ; Subtract one horizontal pixel from the half extent.
83:F607   8   8   LDA $1B
83:F609   8   8   BEQ $83:F610      ; Test height independently. A zero height never wraps.
83:F60B   8   8   INC $0000         ; Count this change, even if width also changed.
83:F60E   8   8   DEC $1B           ; Subtract one scanline from the vertical half extent.
83:F610   8   8   LDA $0000         ; Sample how many extents changed before the builder can overwrite this scratch byte.
83:F613   8   8   BNE $83:F666      ; Either change calls the builder, including the change from one to zero. No resource wait applies to this branch.
83:F615   8   8   LDA $1F25         ; Check the resource queue only after a visit with both extents initially zero.
83:F618   8   8   BNE $83:F669      ; Busy leaves the descriptors and closing state intact. Return without another build.
83:F61A   8   8   LDA #$06
83:F61C   8   8   STA $02           ; An idle queue allows secondary offset six for cleanup on a later visit.
83:F61E   8   8   LDA #$04
83:F620   8   8   TSB $00A2         ; Set bit 2 to request another BG3 tilemap clear.
83:F623   8   8   LDA #$80
83:F625   8   8   TRB $1F2C         ; Clear bit 7 of the printing flag without altering other bits.
83:F628   8   8   LDA #$09
83:F62A   8   8   STA $2105         ; Write $09 to the display mode register.
83:F62D   8   8   LDA $1F7B
83:F630   8   8   CMP #$04
83:F632   8   8   BEQ $83:F654      ; A selector of four bypasses the following window and color resets. This selector is distinct from the stage byte.
83:F634   8   8   STZ $2123         ; Clear the window selection register.
83:F637   8   8   STZ $00C6         ; Clear its mirror.
83:F63A   8   8   STZ $00C9         ; Clear the first color-control shadow byte.
83:F63D   8   8   STZ $00CA         ; Clear the second color-control shadow byte.
83:F640   8   8   LDA #$E0
83:F642   8   8   STA $2132         ; Reset the fixed color components together with $E0.
83:F645   8   8   LDA #$20
83:F647   8   8   STA $00CB         ; Prepare the first component shadow with $20.
83:F64A   8   8   LDA #$40
83:F64C   8   8   STA $00CC         ; Prepare the second component shadow with $40.
83:F64F   8   8   LDA #$80
83:F651   8   8   STA $00CD         ; Prepare the third component shadow with $80.
83:F654   8   8   LDA $1F7A
83:F657   8   8   BEQ $83:F65F      ; Stage zero keeps $1F3B and $1F31. Both HDMA descriptors are still disabled.
83:F659   8   8   STZ $1F3B         ; Release the byte previously set to the window actor ID.
83:F65C   8   8   STZ $1F31         ; Clear the companion scene byte on nonzero stages.
83:F65F   8   8   STZ $0AA1         ; Mark the first channel descriptor inactive.
83:F662   8   8   STZ $0AA8         ; Mark the second descriptor inactive. Table contents need not be erased.
83:F665   8   8   RTL
```

### 83:F666

Closing redraw and shared long return.

```asm
; Source    M   X   Instruction       Interpretation
83:F666   8   8   JSR $F67E         ; Regenerate both boundary tables after shrinking. The builder returns with byte widths.
83:F669   8   8   RTL               ; Return directly on a busy queue, or after the redraw.
```

### 83:F67E

Write the left boundary table and publish the right table address. All three callers use byte widths, including $83:F5B4 after SEP and $83:F5ED during opening.

```asm
; Source    M   X   Instruction       Interpretation
83:F67E   8   8   LDX #$00          ; X counts bytes in the staging buffer. Each ordinary entry consumes two.
83:F680   8   8   LDA $05           ; Fetch the window center Y from the current record.
83:F682   8   8   SEC
83:F683   8   8   SBC $1B           ; Top count is center Y minus current half height, in byte arithmetic.
83:F685   8   8   CMP #$80
83:F687   8   8   BCC $83:F691      ; For fewer than 128 lines omit the prefix entry. The capsule top count is 32 through 80.
83:F689   8   8   LDY #$FF
83:F68B   8   8   STY $0000         ; For an oversized top count use the outside left edge as the prefix value.
83:F68E   8   8   JSR $F737         ; Emit 127 lines and resume with the remaining count in A.
83:F691   8   8   STA $0B22,X       ; Append the upper outside count.
83:F694   8   8   LDA #$FF
83:F696   8   8   STA $0B23,X       ; Left edge $FF paired with right edge zero gives the outside band.
83:F699   8   8   INX
83:F69A   8   8   INX
83:F69B   8   8   LDA $1B
83:F69D   8   8   ASL A             ; Double the half height to form the interior count.
83:F69E   8   8   CMP #$80
83:F6A0   8   8   BCC $83:F6AA      ; Capsule heights give 0 through 96, bypassing this split.
83:F6A2   8   8   LDY #$FF
83:F6A4   8   8   STY $0000         ; The generic long middle path uses $FF, not the computed interior edge, for the prefix.
83:F6A7   8   8   JSR $F737         ; Write one outside prefix and reduce A by 127.
83:F6AA   8   8   STA $0B22,X       ; A zero count here terminates the table for HDMA. The CPU still writes the remaining entries.
83:F6AD   8   8   LDA $04
83:F6AF   8   8   SEC
83:F6B0   8   8   SBC $1A           ; Subtract the half width from center X.
83:F6B2   8   8   STA $0B23,X       ; The interior left boundary reaches 40 at full width.
83:F6B5   8   8   INX
83:F6B6   8   8   INX
83:F6B7   8   8   LDA #$E0          ; Start with the 224-line display height.
83:F6B9   8   8   SEC
83:F6BA   8   8   SBC $05           ; Subtract center Y.
83:F6BC   8   8   SEC
83:F6BD   8   8   SBC $1B           ; Subtract half height. The capsule bottom count is 144 minus half height.
83:F6BF   8   8   CMP #$80
83:F6C1   8   8   BCC $83:F6CB      ; For half heights of at least 17 the bottom count is 127 or less and fits in one entry.
83:F6C3   8   8   LDY #$FF
83:F6C5   8   8   STY $0000         ; Set the split fill to the outside left edge.
83:F6C8   8   8   JSR $F737         ; For half heights 0 through 16 output a 127-line prefix before the remaining 17 through 1 lines.
83:F6CB   8   8   STA $0B22,X       ; Write the remaining bottom count.
83:F6CE   8   8   LDA #$FF
83:F6D0   8   8   STA $0B23,X       ; Set the lower outside left edge.
83:F6D3   8   8   INX
83:F6D4   8   8   INX
83:F6D5   8   8   STZ $0B22,X       ; Terminate the left table with one zero byte.
83:F6D8   8   8   INX               ; X now equals the number of bytes emitted, seven or nine for the capsule.
83:F6D9   8   8   REP #$21          ; REP clears both M and carry. The index remains eight bits.
83:F6DB  16   8   TXA               ; Transfer the zero-extended byte cursor to word A.
83:F6DC  16   8   ADC #$0AD2        ; Add the destination buffer base, not the staging base.
83:F6DF  16   8   STA $0AAB         ; Update the address word of descriptor two to $0AD9 or $0ADB. Its bank remains zero.
83:F6E2  16   8   SEP #$20          ; Resume byte output at the same X offset.
```

### 83:F6E4

Append the right boundary table using exactly the same vertical counts.

```asm
; Source    M   X   Instruction       Interpretation
83:F6E4   8   8   LDA $05
83:F6E6   8   8   SEC
83:F6E7   8   8   SBC $1B           ; Compute the top band again from center Y and half height.
83:F6E9   8   8   CMP #$80
83:F6EB   8   8   BCC $83:F6F3      ; Only a count of 128 or more needs the extra entry.
83:F6ED   8   8   STZ $0000         ; A right-edge prefix uses zero.
83:F6F0   8   8   JSR $F737         ; Emit the right top prefix if required.
83:F6F3   8   8   STA $0B22,X       ; Append the upper outside count.
83:F6F6   8   8   LDA #$00
83:F6F8   8   8   STA $0B23,X       ; Store zero as the upper outside right edge.
83:F6FB   8   8   INX
83:F6FC   8   8   INX
83:F6FD   8   8   LDA $1B
83:F6FF   8   8   ASL A             ; The interior spans twice the half height.
83:F700   8   8   CMP #$80
83:F702   8   8   BCC $83:F70A      ; The standard capsule never takes the long middle case.
83:F704   8   8   STZ $0000         ; Zero is also the prefix fill for the generic middle overflow path.
83:F707   8   8   JSR $F737         ; Emit the optional 127-line prefix.
83:F70A   8   8   STA $0B22,X       ; Write the middle count, including zero for a flat window.
83:F70D   8   8   LDA $04
83:F70F   8   8   CLC
83:F710   8   8   ADC $1A           ; Add the half width to center X.
83:F712   8   8   STA $0B23,X       ; The full interior right edge is 216. Both horizontal endpoints are included.
83:F715   8   8   INX
83:F716   8   8   INX
83:F717   8   8   LDA #$E0
83:F719   8   8   SEC
83:F71A   8   8   SBC $05           ; Subtract center Y from 224.
83:F71C   8   8   SEC
83:F71D   8   8   SBC $1B           ; Subtract the current half height again for the bottom band.
83:F71F   8   8   CMP #$80
83:F721   8   8   BCC $83:F729      ; Only a lower band of at least 128 lines gets a prefix.
83:F723   8   8   STZ $0000         ; Prepare a zero right edge for the extra bottom entry.
83:F726   8   8   JSR $F737         ; Emit the optional prefix, advancing X by two.
83:F729   8   8   STA $0B22,X       ; Append the final bottom count.
83:F72C   8   8   LDA #$00
83:F72E   8   8   STA $0B23,X       ; Store zero for the outside right edge.
83:F731   8   8   INX
83:F732   8   8   INX
83:F733   8   8   STZ $0B22,X       ; Terminate the second table. Both tables together occupy 14 or 18 bytes for this caller.
83:F736   8   8   RTS               ; The return leaves both register widths at eight bits.
```

### 83:F737

Emit a single 127-line entry, preserving the count for subtraction and advancing the live byte cursor.

```asm
; Source    M   X   Instruction       Interpretation
83:F737   8   8   PHA               ; Save the unsigned count before writing the prefix.
83:F738   8   8   LDA #$7F
83:F73A   8   8   STA $0B22,X       ; Write the largest count below bit 7.
83:F73D   8   8   LDA $0000         ; Read the absolute scratch byte, separate from actor direct page +$00.
83:F740   8   8   STA $0B23,X       ; Write the caller-selected boundary after the count.
83:F743   8   8   INX
83:F744   8   8   INX               ; Two increments advance X to the next pair.
83:F745   8   8   PLA               ; Restore the original byte count.
83:F746   8   8   SEC
83:F747   8   8   SBC #$7F          ; Subtract 127 once. There is no loop for a second prefix.
83:F749   8   8   RTS               ; Return to the caller with the residual count in A.
```

### 80:8281

Read seven HDMA descriptors after the shadow register writes in $80:81E3. Its REP #$10 widened only the indexes before this SEP.

```asm
; Source    M   X   Instruction       Interpretation
80:8281   8  16   SEP #$30          ; Use byte A and byte indexes for the descriptor and port cursors.
80:8283   8   8   STZ $C3           ; Start a fresh channel-enable mask.
80:8285   8   8   LDX #$00          ; The first seven-byte record starts at $0AA1.
80:8287   8   8   LDY #$70          ; Start at $4370, the register block for channel 7.
80:8289   8   8   LDA $0AA1,X       ; Each leading flag controls whether this record is active.
80:828C   8   8   BNE $80:8291      ; Any nonzero flag takes the register programming path.
80:828E   8   8   CLC               ; An inactive record contributes a zero bit.
80:828F   8   8   BRA $80:82B6      ; Skip the register writes but still advance both cursors.
```

### 80:8291

Program active channels and form the enable byte in descending channel order.

```asm
; Source    M   X   Instruction       Interpretation
80:8291   8   8   LDA $0AA2,X       ; Descriptor byte 1 specifies the transfer mode.
80:8294   8   8   STA $4300,Y       ; Both capsule descriptors select direct mode zero.
80:8297   8   8   LDA $0AA3,X       ; Read the destination register offset.
80:829A   8   8   STA $4301,Y       ; The first two records select $26 and $27 for WH0 and WH1.
80:829D   8   8   LDA $0AA4,X       ; Read the low byte of the live table pointer.
80:82A0   8   8   STA $4302,Y       ; Set the low byte of the channel table address.
80:82A3   8   8   LDA $0AA5,X       ; Read the high pointer byte.
80:82A6   8   8   STA $4303,Y       ; Set the high byte of the channel table address.
80:82A9   8   8   LDA $0AA6,X       ; Read the table bank. The capsule template uses bank zero.
80:82AC   8   8   STA $4304,Y       ; Set the table bank.
80:82AF   8   8   LDA $0AA7,X       ; Read the last field of the seven-byte descriptor.
80:82B2   8   8   STA $4307,Y       ; Write the indirect bank register, unused by the two direct capsule tables.
80:82B5   8   8   SEC               ; An active record contributes a one bit.
80:82B6   8   8   ROL $C3           ; Shift this channel into the enable mask from carry.
80:82B8   8   8   TXA
80:82B9   8   8   CLC
80:82BA   8   8   ADC #$07          ; Advance the descriptor cursor by seven bytes.
80:82BC   8   8   TAX
80:82BD   8   8   TYA
80:82BE   8   8   SEC
80:82BF   8   8   SBC #$10          ; Move one $10-byte hardware register block toward channel zero.
80:82C1   8   8   TAY
80:82C2   8   8   BNE $80:8289      ; Process offsets $70 through $10. Channel zero is excluded.
80:82C4   8   8   CLC               ; Supply a zero bit for the excluded channel.
80:82C5   8   8   ROL $C3           ; Move the first two flags into bits 7 and 6. If only the capsule records are active the mask is $C0.
80:82C7   8   8   RTS               ; Return to the display-update caller in byte mode.
```

### 80:840A

Publish the mask and transfer the whole staging buffer on the NMI path following the calls at $80:8404 and $80:8407. Their normal returns have byte widths.

```asm
; Source    M   X   Instruction       Interpretation
80:840A   8   8   LDA $C3           ; Read the collected mask after the resource transfer service.
80:840C   8   8   STA $420C         ; Write HDMAEN. The flags still reflect the preceding load.
80:840F   8   8   BEQ $80:8421      ; No enabled channel skips the block move. Earlier gates at $80:83FC through $80:8402 can bypass this entire path.
80:8411   8   8   REP #$30          ; Select word widths for the block move.
80:8413  16  16   LDX #$0B22        ; Read from the staging area at $00:0B22.
80:8416  16  16   LDY #$0AD2        ; Copy into the area referenced by the descriptor addresses at $00:0AD2.
80:8419  16  16   LDA #$004F        ; A holds byte count minus one, so $004F gives 80 bytes.
80:841C  16  16   MVN $00,$00       ; Move bank zero to bank zero. This transfers both tables at their original relative offsets.
80:841F  16  16   SEP #$30          ; Return to byte widths for the remaining display updates.
```

## Sources

- `docs/parity/native-code/x1/x1-capsule.md`
- `docs/parity/x1-capsule-acquisition.md`
- `XSharp/Engine/Players/X1CapsuleDialogueWindowControl.cs`
- `XSharp/Engine/Players/X1CapsuleDialogueCanvas.cs`

## Open questions

- This is a static analysis of the capsule caller with byte arguments from $88:A84A and the template copied at $83:F5AE. It does not establish the first visible scanline or frame, register priority, NMI timing or the effects of other active HDMA channels.
- X1CapsuleDialogueWindowControl passes geometry instead of serializing descriptors. X1CapsuleDialogueCanvas uses the same inclusive X and half-open Y bounds for the capsule. It does not simulate early termination by a zero count, descriptor timing, or the transfer itself. The generic closing signal also abstracts the native stage-zero exception to two shared byte clears.
- The one-step split is safe for the observed capsule heights. The middle overflow branches use the outside fill for the first 127 lines. No claim is made that arbitrary centers or wrapped extents describe a valid rectangle.
