# X3 — Alternate saber owner, marker timing and the two-byte refresh test

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Three verified bank $03 JMP operands converge on $BB11 with D=$0CC8. The owner tests the old marker before decrementing its duration. The $4B selector-zero and selector-$0E records have identical control timing. Counting visits after initial selection, $42 occurs only on visit 7. A failed blade allocation still runs the tick and consumes that opportunity. Marker $06 occupies visits 16 through 21. Action $10 increments its counter six times and action $12 clears a shared bit on each visit. The first negative marker arrives on visit 44. These paths immediately select a new family without ticking the old record. Refresh after a tick depends on the masked image and pointer low byte. Equal keys leave even a pending image untouched. The final JML returns through the original long-call bridge.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Owner D=$0CC8 | +$01 | 1 | Even action offset. Zero, $10 and $12 lead to the three supplied callers. | `03:A822`, `03:A824` |
| Owner D=$0CC8 | +$02 | 1 | Even substep. Swing offsets are $08, $0E and $08 in different tables. | `03:A83F`, `03:B373`, `03:B53D`, `03:A966`, `03:B49E`, `03:B68D` |
| Owner D=$0CC8 | +$0A | 1 | Owner selector one indexes the second word at $DA71. | `00:DA44`, `00:DA67` |
| Owner D=$0CC8 | +$0F | 1 | Old marker. Bit 7 takes priority over bit 6. Exact $06 has extra actions on the two ground paths. | `03:A92D`, `03:B458`, `03:B467`, `03:B645`, `03:B656`, `04:B9A4` |
| Owner D=$0CC8 | +$13 | 1 | Remaining visits. Decremented by the update entry only, reloaded by either entry. | `04:B94E`, `04:B99E` |
| Owner D=$0CC8 | +$14 | 2 | Record address. Bank $3F on advance. Duration, marker and image occupy three consecutive bytes. | `04:B958`, `04:B95A`, `04:B998` |
| Owner D=$0CC8 | +$16 | 1 | Assembly $4B during the swings, $4A after the terminal marker. | `03:BB3B`, `03:BB4D`, `04:B96E` |
| Owner D=$0CC8 | +$17 | 1 | Low seven image bits form the first comparison. Bit 7 is consumed only by the transfer helper. | `04:B9AD`, `03:BB1E`, `03:BB20`, `04:BCAB`, `04:BCB1` |
| Owner D=$0CC8 | +$31 | 2 | Transfer table address within bank $05. Only its low byte affects the comparison. | `03:BB3F`, `03:BB45`, `03:BB51`, `03:BB57`, `03:BB28`, `04:BCCF` |
| Owner D=$0CC8 | +$3C | 1 | Action $10 decrements the low timer byte to zero, then reuses it for the count of marker-six visits. | `03:B43B`, `03:B443`, `03:B508`, `03:B512` |
| Owner D=$0CC8 | +$44 | 1 | Saved low transfer byte at $0D0C. Family selection seeds it before comparison. | `03:BB41`, `03:BB53`, `03:BB2A`, `03:BB34` |
| Owner D=$0CC8 | +$45 | 1 | Saved image at $0D0D. A seed of $FF guarantees a mismatch on the first masked test. | `03:BAC0`, `03:BB22`, `03:BB24` |
| Allocated weapon X | +$0B | 1 | Subtype $82 supplies the high bit of the word read at +$0A, selecting anchor $0CC8. | `03:A943`, `03:B47B`, `03:B66A`, `01:8D91`, `01:8D9A` |
| Allocated weapon X | +$3C | 1 | Local blade family seven or zero. Distinct from the owner counter. | `03:A956`, `03:B48E`, `03:B67D` |
| Low WRAM | $1F44 | 2 | The owner writes one byte. The blade checks both. A nonzero $1F45 can select the nonzero table even with local family zero. | `03:A959`, `03:B491`, `03:B680`, `03:B3A3`, `03:B4C7`, `01:8DDF` |
| Low WRAM | $1F53 | 1 | Action $12 clears bit 1 on each exact $06 visit. | `03:B64D` |
| Low WRAM | $00A4 | 1 | Transfer queue byte cursor. Equal owner keys skip the producer completely. | `04:BCD4`, `04:BD49` |
| Bank $3F | $D0E8+2*s | 2 | Relative word for assembly $4B. Selector zero starts at $3F:D154 and $0E starts at $3F:D1A3. Markers $42, $06 and $8A occur at $D15A/$D166/$D172 and $D1A9/$D1B5/$D1C1 respectively. | `04:B994`, `04:B996` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:A827` | `3F A8` | `03` | `03:A83F` | `03:A824` | Owner action $00 selects this substep table. |
| `03:A837` | `73 B3` | `03` | `03:B373` | `03:A824` | Owner action $10 selects this substep table. |
| `03:A839` | `3D B5` | `03` | `03:B53D` | `03:A824` | Owner action $12 selects this substep table. |
| `03:A84A` | `0B A9` | `03` | `03:A90B` | `03:A841` | Enter the swing setup. |
| `03:A84C` | `26 A9` | `03` | `03:A926` | `03:A841` | Process old pose flags and attempt a weapon allocation. |
| `03:A84E` | `70 A9` | `03` | `03:A970` | `03:A841` | Continue after the terminal marker. |
| `03:B384` | `43 B4` | `03` | `03:B443` | `03:B375` | Enter the swing setup. |
| `03:B386` | `58 B4` | `03` | `03:B458` | `03:B375` | Process old pose flags and attempt a weapon allocation. |
| `03:B388` | `B7 B4` | `03` | `03:B4B7` | `03:B375` | Continue after the terminal marker. |
| `03:B548` | `25 B6` | `03` | `03:B625` | `03:B53F` | Enter the swing setup. |
| `03:B54A` | `45 B6` | `03` | `03:B645` | `03:B53F` | Process old pose flags and attempt a weapon allocation. |
| `03:B54C` | `A5 B6` | `03` | `03:B6A5` | `03:B53F` | Continue after the terminal marker. |
| `00:DA73` | `7A DA` | `00` | `00:DA7A` | `00:DA48` | Owner ID one doubles to offset two in the $DA71 table. |
| `00:DA73` | `7A DA` | `00` | `00:DA7A` | `00:DA6B` | Owner ID one doubles to offset two in the $DA71 table. |
| `3F:80DE` | `74 CC 3F` | encoded | `3F:CC74` | `04:B97C` | Assembly $4A directory entry. The bank comes from the companion load at $04:B984. |
| `3F:80E1` | `E8 D0 3F` | encoded | `3F:D0E8` | `04:B97C` | Assembly $4B directory entry. The bank comes from the companion load at $04:B984. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Example for priority four on the owner. This is a two-byte code address. |
| `00:F7AC` | `FE F7` | `00` | `00:F7FE` | `00:DC03` | Weapon ID two resolves to $F7FE. |
| `03:B378` | `8E B3` | `03` | `03:B38E` | `03:B375` | Entry substep for action $10. |
| `03:B38A` | `C7 B4` | `03` | `03:B4C7` | `03:B375` | Substep $12 has a counterpart to the entry increment of $1F45. |
| `03:BB14` | `4A B9 04` | encoded | `04:B94A` | `03:BB13` | Decrement the current duration. At zero this may replace the marker and raise the pending bit. |
| `03:BB18` | `1E BB` | `03` | `03:BB1E` | `03:BB17` | Call the local comparison after the duration step. |
| `03:BB1B` | `36 D6 02` | encoded | `02:D636` | `03:BB1A` | Three-byte JML to submission. The later RTL returns to the bridge. Carry belongs to submission, independent of the key comparison. |
| `03:BB07` | `67 B9 04` | encoded | `04:B967` | `03:BB06` | Load the first record immediately, without decrementing the selected duration. |
| `03:BB0B` | `1E BB` | `03` | `03:BB1E` | `03:BB0A` | Perform the same conditional refresh as $BB11. |
| `03:BB0E` | `36 D6 02` | encoded | `02:D636` | `03:BB0D` | Use the same final submission path. |
| `03:BB2F` | `A2 BC 04` | encoded | `04:BCA2` | `03:BB2E` | Call the zero-bias transfer producer. It independently checks the pending bit. |
| `03:A90C` | `F8 D6 02` | encoded | `02:D6F8` | `03:A90B` | Apply motion before the test. |
| `03:A914` | `11 BB` | `03` | `03:BB11` | `03:A913` | Otherwise run the existing script through the common update. |
| `03:A91F` | `49 BB` | `03` | `03:BB49` | `03:A91E` | Select family $4B. |
| `03:A924` | `04 BB` | `03` | `03:BB04` | `03:A923` | Load selector $0E through the immediate-selection entry. |
| `03:B44C` | `49 BB` | `03` | `03:BB49` | `03:B44B` | Select family $4B. |
| `03:B451` | `04 BB` | `03` | `03:BB04` | `03:B450` | Load selector zero. |
| `03:B456` | `11 BB` | `03` | `03:BB11` | `03:B455` | Run the current script and submit. |
| `03:B626` | `F6 BA` | `03` | `03:BAF6` | `03:B625` | Apply the vertical comparison before movement. |
| `03:B629` | `F8 D6 02` | encoded | `02:D6F8` | `03:B628` | Integrate the stored velocities. |
| `03:B62D` | `F7 C0 04` | encoded | `04:C0F7` | `03:B62C` | Update the contact information. |
| `03:B637` | `11 BB` | `03` | `03:BB11` | `03:B636` | Otherwise continue the current script. |
| `03:B63E` | `49 BB` | `03` | `03:BB49` | `03:B63D` | Select family $4B. |
| `03:B643` | `04 BB` | `03` | `03:BB04` | `03:B642` | Load selector zero as on the second path. |
| `00:DA63` | `36 D6 02` | encoded | `02:D636` | `00:DA62` | Submit without stepping the script or testing a blade marker. |
| `00:DA7B` | `22 A8 03` | encoded | `03:A822` | `00:DA7A` | Long-call the owner controller with D=$0CC8. |
| `03:A927` | `F8 D6 02` | encoded | `02:D6F8` | `03:A926` | Update velocity and position. |
| `03:A92B` | `F6 BA` | `03` | `03:BAF6` | `03:A92A` | Apply a separate vertical bound after moving. |
| `03:A934` | `C4 D8 02` | encoded | `02:D8C4` | `03:A933` | Search only for bit 6 set with bit 7 clear. The helper returns byte A and word X. |
| `03:B45F` | `08 B5` | `03` | `03:B508` | `03:B45E` | Call the owner counter and repeated-effect routine. |
| `03:B46C` | `C4 D8 02` | encoded | `02:D8C4` | `03:B46B` | Request a player weapon slot. |
| `03:B65B` | `C4 D8 02` | encoded | `02:D8C4` | `03:B65A` | Search the same weapon pool. |
| `03:A962` | `11 BB` | `03` | `03:BB11` | `03:A961` | Short JMP to $03:BB11 keeps the owner direct page. The next physical instruction belongs to the terminal branch. |
| `03:B49A` | `11 BB` | `03` | `03:BB11` | `03:B499` | Short JMP to $03:BB11 keeps the owner direct page. The next physical instruction belongs to the terminal branch. |
| `03:B689` | `11 BB` | `03` | `03:BB11` | `03:B688` | Short JMP to $03:BB11 keeps the owner direct page. The next physical instruction belongs to the terminal branch. |
| `03:A969` | `37 BB` | `03` | `03:BB37` | `03:A968` | Switch to family $4A. |
| `03:A96E` | `04 BB` | `03` | `03:BB04` | `03:A96D` | Select $55, bypassing the old duration update. |
| `03:B4A1` | `37 BB` | `03` | `03:BB37` | `03:B4A0` | Switch to family $4A. |
| `03:B4AF` | `2B 80 01` | encoded | `01:802B` | `03:B4AE` | Issue a separate control request. |
| `03:B4B5` | `04 BB` | `03` | `03:BB04` | `03:B4B4` | Select $66 and submit immediately. |
| `03:B690` | `37 BB` | `03` | `03:BB37` | `03:B68F` | Switch to family $4A. |
| `03:B6A3` | `04 BB` | `03` | `03:BB04` | `03:B6A2` | Select $51 and submit immediately. |
| `03:B50F` | `00 C4 02` | encoded | `02:C400` | `03:B50E` | Issue the initial service with byte A zero. |
| `03:B534` | `FB D6 04` | encoded | `04:D6FB` | `03:B533` | Call the service with word A and byte Y. The scratch words are initialized once outside this loop. |
| `01:8D8D` | `C2 8D` | `01` | `01:8DC2` | `01:8D8C` | Recompute the contact pointer before copying coordinates. |
| `01:8DAA` | `36 D6 02` | encoded | `02:D636` | `01:8DA9` | Submit the child independently. |
| `00:D97C` | `4E DA` | `00` | `00:DA4E` | `00:D97B` | Use the alternate pass otherwise. |
| `00:D981` | `3B DA` | `00` | `00:DA3B` | `00:D980` | Run the full owner before the weapon pass. |
| `00:D98C` | `00 80 04` | encoded | `04:8000` | `00:D98B` | Player processing may intervene. |
| `00:D99D` | `C1 DB` | `00` | `00:DBC1` | `00:D99C` | Otherwise run the alternate weapon pass. |
| `00:D9A2` | `9F DB` | `00` | `00:DB9F` | `00:D9A1` | A newly created blade can run later in the same object pass. |
| `00:DBAC` | `EF DB` | `00` | `00:DBEF` | `00:DBAB` | Call the regular dispatcher for a nonzero active byte. |
| `00:F7FF` | `C2 8C 01` | encoded | `01:8CC2` | `00:F7FE` | The long operand selects $01:8CC2. |
| `03:B39E` | `37 BB` | `03` | `03:BB37` | `03:B39D` | Select family $4A. |
| `03:B3A1` | `9D BA` | `03` | `03:BA9D` | `03:B3A0` | Reset the two refresh keys. |
| `03:B441` | `04 BB` | `03` | `03:BB04` | `03:B440` | Reach the selection helper with word A. Its SEP keeps selector $5C. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:BB11

Advance the existing script, test for a refresh and submit.

```asm
; Source    M   X   Instruction       Interpretation
03:BB11   8   8   SEP #$30          ; All three supplied JMP sites have already selected byte widths. This second SEP also admits callers with wider registers.
03:BB13   8   8   JSL $04B94A       ; Decrement the current duration. At zero this may replace the marker and raise the pending bit.
03:BB17   8   8   JSR $BB1E         ; Call the local comparison after the duration step.
03:BB1A   8   8   JML $02D636       ; Three-byte JML to submission. The later RTL returns to the bridge. Carry belongs to submission, independent of the key comparison.
```

### 03:BB04

Distinguish a newly selected script from the update entry.

```asm
; Source    M   X   Instruction       Interpretation
03:BB04   8   8   SEP #$30          ; Narrow modes, retaining the selector low byte. $B440 can also enter with word A.
03:BB06   8   8   JSL $04B967       ; Load the first record immediately, without decrementing the selected duration.
03:BB0A   8   8   JSR $BB1E         ; Perform the same conditional refresh as $BB11.
03:BB0D   8   8   JML $02D636       ; Use the same final submission path.
```

### 03:BB1E

Compare the low image bits and the transfer pointer low byte.

```asm
; Source    M   X   Instruction       Interpretation
03:BB1E   8   8   LDA $17
03:BB20   8   8   AND #$7F          ; Ignore pending bit 7 when comparing the image.
03:BB22   8   8   CMP $45           ; Compare against the saved image.
03:BB24   8   8   STA $45           ; Update the saved image before branching. STA preserves the comparison flags.
03:BB26   8   8   BNE $03:BB2E      ; A different image bypasses the pointer test.
03:BB28   8   8   LDA $31
03:BB2A   8   8   CMP $44           ; For an equal image compare only +$31 with the saved byte at +$44.
03:BB2C   8   8   BEQ $03:BB32      ; Equal keys skip the producer even when +$17 bit 7 is set.
03:BB2E   8   8   JSL $04BCA2       ; Call the zero-bias transfer producer. It independently checks the pending bit.
03:BB32   8   8   LDA $31           ; Read the low pointer byte again after either path.
03:BB34   8   8   STA $44           ; Cache that byte even when the producer skipped all writes.
03:BB36   8   8   RTS               ; Return byte A equal to +$31. Carry survives the decisive CMP because the producer restores P. It reports no queue outcome.
```

### 03:BB37

Select the post-swing family.

```asm
; Source    M   X   Instruction       Interpretation
03:BB37   8   8   SEP #$30
03:BB39   8   8   LDA #$4A
03:BB3B   8   8   STA $16           ; Set assembly $4A.
03:BB3D   8   8   LDA #$A8
03:BB3F   8   8   STA $31           ; Begin installing $D6A8.
03:BB41   8   8   STA $44           ; Seed the cached pointer low byte with the new value.
03:BB43   8   8   LDA #$D6
03:BB45   8   8   STA $32           ; Store the pointer high byte without comparing it.
03:BB47   8   8   BRA $03:BB59      ; Join the common field writes.
```

### 03:BB49

Select the alternate saber family.

```asm
; Source    M   X   Instruction       Interpretation
03:BB49   8   8   SEP #$30
03:BB4B   8   8   LDA #$4B
03:BB4D   8   8   STA $16           ; Set assembly $4B.
03:BB4F   8   8   LDA #$47
03:BB51   8   8   STA $31           ; Begin installing $DB47.
03:BB53   8   8   STA $44           ; Update the saved low byte immediately.
03:BB55   8   8   LDA #$DB
03:BB57   8   8   STA $32           ; Complete the transfer table pointer. The saved image is unchanged.
```

### 03:BB59

Set the shared owner parameters.

```asm
; Source    M   X   Instruction       Interpretation
03:BB59   8   8   LDA #$FF
03:BB5B   8   8   STA $10           ; Write $FF to the byte used for the indexed source base.
03:BB5D   8   8   LDA #$0E
03:BB5F   8   8   STA $20
03:BB61   8   8   LDA #$B4
03:BB63   8   8   STA $21           ; Complete the common $B40E word at +$20.
03:BB65   8   8   RTS
```

### 03:A822

Resolve the owner action table.

```asm
; Source    M   X   Instruction       Interpretation
03:A822   8   8   LDX $01           ; Offset +$01 is an even byte index, independent of the bridge selector.
03:A824   8   8   JMP ($A827,X)     ; Three action offsets lead to the supplied paths.
```

### 03:A83F

Resolve substeps of owner action $00.

```asm
; Source    M   X   Instruction       Interpretation
03:A83F   8   8   LDX $02
03:A841   8   8   JMP ($A844,X)     ; Read a bank $03 word from $A844 using +$02 without scaling.
```

### 03:B373

Resolve substeps of owner action $10.

```asm
; Source    M   X   Instruction       Interpretation
03:B373   8   8   LDX $02
03:B375   8   8   JMP ($B378,X)     ; Read a bank $03 word from $B378 using +$02 without scaling.
```

### 03:B53D

Resolve substeps of owner action $12.

```asm
; Source    M   X   Instruction       Interpretation
03:B53D   8   8   LDX $02
03:B53F   8   8   JMP ($B542,X)     ; Read a bank $03 word from $B542 using +$02 without scaling.
```

### 03:A90B

Hold the first path until the old marker is negative.

```asm
; Source    M   X   Instruction       Interpretation
03:A90B   8   8   JSL $02D6F8       ; Apply motion before the test.
03:A90F   8   8   LDA $0F
03:A911   8   8   BMI $03:A916      ; Bit 7 selects a new script.
03:A913   8   8   JMP $BB11         ; Otherwise run the existing script through the common update.
```

### 03:A916

Start the airborne swing.

```asm
; Source    M   X   Instruction       Interpretation
03:A916   8   8   INC $02
03:A918   8   8   INC $02           ; Advance to offset eight.
03:A91A   8   8   STZ $1A
03:A91C   8   8   STZ $1B           ; Finish clearing the X velocity.
03:A91E   8   8   JSR $BB49         ; Select family $4B.
03:A921   8   8   LDA #$0E
03:A923   8   8   JMP $BB04         ; Load selector $0E through the immediate-selection entry.
```

### 03:B443

Start the second swing after the timer expires.

```asm
; Source    M   X   Instruction       Interpretation
03:B443   8   8   DEC $3C
03:B445   8   8   BNE $03:B455      ; A nonzero count goes to $B455 without selecting a new script.
03:B447   8   8   INC $02
03:B449   8   8   INC $02           ; Advance to offset $0E.
03:B44B   8   8   JSR $BB49         ; Select family $4B.
03:B44E   8   8   LDA #$00
03:B450   8   8   JMP $BB04         ; Load selector zero.
```

### 03:B455

Continue waiting.

```asm
; Source    M   X   Instruction       Interpretation
03:B455   8   8   JMP $BB11         ; Run the current script and submit.
```

### 03:B625

Wait for the contact bit on the third path.

```asm
; Source    M   X   Instruction       Interpretation
03:B625   8   8   JSR $BAF6         ; Apply the vertical comparison before movement.
03:B628   8   8   JSL $02D6F8       ; Integrate the stored velocities.
03:B62C   8   8   JSL $04C0F7       ; Update the contact information.
03:B630   8   8   LDA $2B
03:B632   8   8   BIT #$04
03:B634   8   8   BNE $03:B639      ; A set bit 2 selects a fresh swing.
03:B636   8   8   JMP $BB11         ; Otherwise continue the current script.
```

### 03:B639

Start the third swing.

```asm
; Source    M   X   Instruction       Interpretation
03:B639   8   8   INC $02
03:B63B   8   8   INC $02           ; Advance to offset eight.
03:B63D   8   8   JSR $BB49         ; Select family $4B.
03:B640   8   8   LDA #$00
03:B642   8   8   JMP $BB04         ; Load selector zero as on the second path.
```

### 00:DA3B

Establish the fixed owner direct page for regular updates.

```asm
; Source    M   X   Instruction       Interpretation
00:DA3B   8   8   LDA $0CC8
00:DA3E   8   8   BEQ $00:DA4D      ; Skip the entire dispatch for a zero active byte.
00:DA40   8   8   PEA $0CC8
00:DA43   8   8   PLD               ; Select D=$0CC8, separate from the player and weapon records.
00:DA44   8   8   LDA $0A           ; Read the owner ID.
00:DA46   8   8   ASL A
00:DA47   8   8   TAX
00:DA48   8   8   JSR ($DA71,X)     ; Double the ID to select a bridge in the current program bank.
00:DA4B   8   8   SEP #$30          ; Ensure both modes are bytes after the bridge returns.
00:DA4D   8   8   RTS
```

### 00:DA4E

Check eligibility in the alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DA4E   8   8   LDA $0CC8
00:DA51   8   8   BEQ $00:DA4D      ; Skip an inactive owner.
00:DA53   8   8   PEA $0CC8
00:DA56   8   8   PLD               ; Use the same D.
00:DA57   8   8   LDA $00
00:DA59   8   8   BMI $00:DA67      ; A negative active byte still updates the owner.
00:DA5B   8   8   LDA $0CD3
00:DA5E   8   8   BIT #$04
00:DA60   8   8   BNE $00:DA66      ; Otherwise bit 2 of $0CD3 suppresses even submission.
00:DA62   8   8   JSL $02D636       ; Submit without stepping the script or testing a blade marker.
00:DA66   8   8   RTS
```

### 00:DA67

Dispatch the alternate full update.

```asm
; Source    M   X   Instruction       Interpretation
00:DA67   8   8   LDA $0A
00:DA69   8   8   ASL A
00:DA6A   8   8   TAX
00:DA6B   8   8   JSR ($DA71,X)     ; Use the same owner word table.
00:DA6E   8   8   SEP #$30          ; Return to byte widths.
00:DA70   8   8   RTS
```

### 00:DA7A

Match the return convention of the two tail jumps.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7A   8   8   JSL $03A822       ; Long-call the owner controller with D=$0CC8.
00:DA7E   8   8   RTS               ; The RTL at the end of submission returns here. RTS then balances the indexed JSR.
```

### 03:A926

Test the existing air marker after movement.

```asm
; Source    M   X   Instruction       Interpretation
03:A926   8   8   JSL $02D6F8       ; Update velocity and position.
03:A92A   8   8   JSR $BAF6         ; Apply a separate vertical bound after moving.
03:A92D   8   8   BIT $0F           ; Read the current marker before the common duration decrement.
03:A92F   8   8   BMI $03:A964      ; Bit 7 takes priority over emission.
03:A931   8   8   BVC $03:A95F      ; If bit 6 is clear, skip allocation.
03:A933   8   8   JSL $02D8C4       ; Search only for bit 6 set with bit 7 clear. The helper returns byte A and word X.
```

### 03:A937

Read allocator Z with X still wide.

```asm
; Source    M   X   Instruction       Interpretation
03:A937   8  16   BNE $03:A95F      ; Z clear skips every child write and still ticks the owner.
```

### 03:B458

Perform a special operation for exact marker six on the second path.

```asm
; Source    M   X   Instruction       Interpretation
03:B458   8   8   LDA $0F
03:B45A   8   8   CMP #$06
03:B45C   8   8   BNE $03:B463      ; Any byte other than six receives the usual bit tests.
03:B45E   8   8   JSR $B508         ; Call the owner counter and repeated-effect routine.
03:B461   8   8   BRA $03:B497      ; Skip the blade allocator and join the same script tick.
```

### 03:B463

Test the remaining markers for the second path.

```asm
; Source    M   X   Instruction       Interpretation
03:B463   8   8   LDA $0F
03:B465   8   8   BMI $03:B49C      ; A negative marker selects the continuation script.
03:B467   8   8   BIT $0F
03:B469   8   8   BVC $03:B497      ; A clear bit 6 skips allocation.
03:B46B   8   8   JSL $02D8C4       ; Request a player weapon slot.
```

### 03:B46F

Read allocator Z with X still wide.

```asm
; Source    M   X   Instruction       Interpretation
03:B46F   8  16   BNE $03:B497      ; Allocation failure still runs the current script.
```

### 03:B645

Handle exact marker six separately on the third path.

```asm
; Source    M   X   Instruction       Interpretation
03:B645   8   8   LDA $0F
03:B647   8   8   CMP #$06
03:B649   8   8   BNE $03:B652      ; Other markers fall into the terminal and emission tests.
03:B64B   8   8   LDA #$02
03:B64D   8   8   TRB $1F53         ; Clear bit 1 of $1F53. This repeats while marker six remains current.
03:B650   8   8   BRA $03:B686      ; Join the normal duration step without an allocation.
```

### 03:B652

Process other markers for the third path.

```asm
; Source    M   X   Instruction       Interpretation
03:B652   8   8   LDA $0F
03:B654   8   8   BMI $03:B68B      ; Bit 7 takes the continuation path.
03:B656   8   8   BIT $0F
03:B658   8   8   BVC $03:B686      ; A clear bit 6 skips the allocator.
03:B65A   8   8   JSL $02D8C4       ; Search the same weapon pool.
```

### 03:B65E

Read allocator Z with X still wide.

```asm
; Source    M   X   Instruction       Interpretation
03:B65E   8  16   BNE $03:B686      ; No slot still leads to the owner duration step.
```

### 03:A939

Initialize the blade only after success on the $A961 path.

```asm
; Source    M   X   Instruction       Interpretation
03:A939   8  16   INC $0000,X       ; Activate the newly chosen record.
03:A93C   8  16   LDA #$02
03:A93E   8  16   STA $000A,X       ; Write ID two in the player weapon pool.
03:A941   8  16   LDA #$82
03:A943   8  16   STA $000B,X       ; Subtype $82 selects the alternate owner.
03:A946   8  16   LDA #$28
03:A948   8  16   STA $0018,X       ; Set +$18 to $28.
03:A94B   8  16   LDA $11
03:A94D   8  16   AND #$70
03:A94F   8  16   ORA #$0E
03:A951   8  16   STA $0011,X       ; Store (owner flags & $70) | $0E.
03:A954   8  16   LDA #$07
03:A956   8  16   STA $003C,X       ; Set the local family to 7.
03:A959   8  16   STA $1F44         ; Publish the same byte at $1F44.
03:A95C   8  16   STZ $0012,X       ; Clear the child submission priority.
```

### 03:A95F

Return to the shared update after the $A961 admission test.

```asm
; Source    M   X   Instruction       Interpretation
03:A95F   8  16   SEP #$30          ; Allocation returns word X. A bypass can arrive in byte mode. Normalize both here.
03:A961   8   8   JMP $BB11         ; Short JMP to $03:BB11 keeps the owner direct page. The next physical instruction belongs to the terminal branch.
```

### 03:B471

Initialize the blade only after success on the $B499 path.

```asm
; Source    M   X   Instruction       Interpretation
03:B471   8  16   INC $0000,X       ; Activate the newly chosen record.
03:B474   8  16   LDA #$02
03:B476   8  16   STA $000A,X       ; Write ID two in the player weapon pool.
03:B479   8  16   LDA #$82
03:B47B   8  16   STA $000B,X       ; Subtype $82 selects the alternate owner.
03:B47E   8  16   LDA #$28
03:B480   8  16   STA $0018,X       ; Set +$18 to $28.
03:B483   8  16   LDA $11
03:B485   8  16   AND #$70
03:B487   8  16   ORA #$0E
03:B489   8  16   STA $0011,X       ; Store (owner flags & $70) | $0E.
03:B48C   8  16   LDA #$00
03:B48E   8  16   STA $003C,X       ; Set the local family to 0.
03:B491   8  16   STA $1F44         ; Publish the same byte at $1F44.
03:B494   8  16   STZ $0012,X       ; Clear the child submission priority.
```

### 03:B497

Return to the shared update after the $B499 admission test.

```asm
; Source    M   X   Instruction       Interpretation
03:B497   8  16   SEP #$30          ; Allocation returns word X. A bypass can arrive in byte mode. Normalize both here.
03:B499   8   8   JMP $BB11         ; Short JMP to $03:BB11 keeps the owner direct page. The next physical instruction belongs to the terminal branch.
```

### 03:B660

Initialize the blade only after success on the $B688 path.

```asm
; Source    M   X   Instruction       Interpretation
03:B660   8  16   INC $0000,X       ; Activate the newly chosen record.
03:B663   8  16   LDA #$02
03:B665   8  16   STA $000A,X       ; Write ID two in the player weapon pool.
03:B668   8  16   LDA #$82
03:B66A   8  16   STA $000B,X       ; Subtype $82 selects the alternate owner.
03:B66D   8  16   LDA #$28
03:B66F   8  16   STA $0018,X       ; Set +$18 to $28.
03:B672   8  16   LDA $11
03:B674   8  16   AND #$70
03:B676   8  16   ORA #$0E
03:B678   8  16   STA $0011,X       ; Store (owner flags & $70) | $0E.
03:B67B   8  16   LDA #$00
03:B67D   8  16   STA $003C,X       ; Set the local family to 0.
03:B680   8  16   STA $1F44         ; Publish the same byte at $1F44.
03:B683   8  16   STZ $0012,X       ; Clear the child submission priority.
```

### 03:B686

Return to the shared update after the $B688 admission test.

```asm
; Source    M   X   Instruction       Interpretation
03:B686   8  16   SEP #$30          ; Allocation returns word X. A bypass can arrive in byte mode. Normalize both here.
03:B688   8   8   JMP $BB11         ; Short JMP to $03:BB11 keeps the owner direct page. The next physical instruction belongs to the terminal branch.
```

### 03:A964

Take the first end marker without decrementing it.

```asm
; Source    M   X   Instruction       Interpretation
03:A964   8   8   INC $02
03:A966   8   8   INC $02           ; Advance +$02 to $0A.
03:A968   8   8   JSR $BB37         ; Switch to family $4A.
03:A96B   8   8   LDA #$55
03:A96D   8   8   JMP $BB04         ; Select $55, bypassing the old duration update.
```

### 03:B49C

Take the second end marker.

```asm
; Source    M   X   Instruction       Interpretation
03:B49C   8   8   INC $02
03:B49E   8   8   INC $02           ; Advance +$02 to $10.
03:B4A0   8   8   JSR $BB37         ; Switch to family $4A.
03:B4A3   8   8   REP #$20
03:B4A5  16   8   LDA #$0375
03:B4A8  16   8   STA $1A           ; Set horizontal velocity to $0375.
03:B4AA  16   8   SEP #$20
03:B4AC   8   8   LDA #$0A
03:B4AE   8   8   JSL $01802B       ; Issue a separate control request.
03:B4B2   8   8   LDA #$66
03:B4B4   8   8   JMP $BB04         ; Select $66 and submit immediately.
```

### 03:B68B

Take the third end marker.

```asm
; Source    M   X   Instruction       Interpretation
03:B68B   8   8   INC $02
03:B68D   8   8   INC $02           ; Advance +$02 to $0A.
03:B68F   8   8   JSR $BB37         ; Switch to family $4A.
03:B692   8   8   REP #$20
03:B694  16   8   LDA #$FE88
03:B697  16   8   STA $1A           ; Set horizontal velocity to -376.
03:B699  16   8   LDA #$0553
03:B69C  16   8   STA $1C           ; Set vertical velocity to +1363.
03:B69E  16   8   SEP #$20
03:B6A0   8   8   LDA #$51
03:B6A2   8   8   JMP $BB04         ; Select $51 and submit immediately.
```

### 03:BAF6

Apply the vertical bound with the actual N flag.

```asm
; Source    M   X   Instruction       Interpretation
03:BAF6   8   8   REP #$20
03:BAF8  16   8   LDA #$FA80
03:BAFB  16   8   CMP $1C           ; Compare $FA80 (-1408) against the word at +$1C.
03:BAFD  16   8   BMI $03:BB01      ; If bit 15 of the wrapped difference is set, preserve the existing word.
03:BAFF  16   8   STA $1C           ; Otherwise store $FA80. X width stays unchanged.
03:BB01  16   8   SEP #$20
03:BB03   8   8   RTS
```

### 03:B508

Distinguish the one-time effect gate from the repeated work.

```asm
; Source    M   X   Instruction       Interpretation
03:B508   8   8   LDA $3C
03:B50A   8   8   BNE $03:B512      ; Only a zero +$3C reaches the first call.
03:B50C   8   8   LDA #$00
03:B50E   8   8   JSL $02C400       ; Issue the initial service with byte A zero.
03:B512   8   8   INC $3C           ; Increment the local count on every marker-six visit.
03:B514   8   8   REP #$20
03:B516  16   8   LDA #$001E
03:B519  16   8   STA $0000
03:B51C  16   8   LDA #$FFE8
03:B51F  16   8   STA $0002
03:B522  16   8   LDA #$000F
03:B525  16   8   STA $0004
03:B528  16   8   LDA #$003F
03:B52B  16   8   STA $0006
03:B52E  16   8   STZ $0008         ; Finish setting the scratch words 30, -24, 15, 63, 0.
03:B531  16   8   LDY #$08          ; Start the byte loop at eight.
03:B533  16   8   JSL $04D6FB       ; Call the service with word A and byte Y. The scratch words are initialized once outside this loop.
03:B537  16   8   DEY
03:B538  16   8   BNE $03:B533      ; Decrement Y until zero.
03:B53A  16   8   SEP #$30          ; Return with byte modes.
03:B53C   8   8   RTS
```

### 02:D8C4

Confirm the child allocation contract.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30
02:D8C6  16  16   LDX #$10D8        ; Search nine $40-byte records from $10D8.
02:D8C9  16  16   LDA $0000,X
02:D8CC  16  16   BEQ $02:D8C1      ; The first word must be zero.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Stop at $1318 exclusive.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Failure returns A=1 and Z clear with 16-bit indexes.
02:D8DD   8  16   RTL
```

### 02:D8C1

Signal allocation by Z rather than carry.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z while keeping the chosen address in word X.
02:D8C3   8  16   RTL
```

### 04:B94A

Verify the duration step used by $BB11.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13           ; Decrement the remaining byte first. Zero initially would wrap to $FF.
04:B950   8   8   BNE $04:B9AF      ; A nonzero result skips every record write.
04:B952   8   8   LDA #$3F
04:B954   8   8   PHA
04:B955   8   8   PLB               ; Load DBR $3F for script records.
04:B956   8   8   REP #$21
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003        ; Move three bytes past the current record.
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; A clear marker sign takes the sequential record.
04:B961  16   8   STA $14
04:B963  16   8   ADC ($14)         ; A negative old marker adds the relative loop displacement. The three owner paths intercept negative markers earlier.
04:B965  16   8   BRA $04:B998
```

### 04:B967

Locate the first record for $BB04.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP
04:B968   8   8   PHB
04:B969   8   8   REP #$30
04:B96B  16  16   STA $000E
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF        ; Mask the assembly ID before multiplying it by three.
04:B973  16  16   STA $000C
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C
04:B97B  16  16   TAX
04:B97C  16  16   LDA $3F8000,X     ; Read the directory word.
04:B980  16  16   STA $14
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X     ; Load its corresponding bank.
04:B988   8  16   PHA
04:B989   8  16   PLB
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF        ; Mask the requested selector, then double it.
04:B992  16  16   ASL A
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y       ; Load a relative word.
04:B996  16  16   ADC $14           ; Add it to the assembly base.
```

### 04:B998

Install one control record and set the pending bit.

```asm
; Source    M   X   Instruction       Interpretation
04:B998  16   8   STA $14           ; The advance path arrives with byte indexes and word A. Selection arrives with word indexes. Neither index is used before SEP.
04:B99A  16   8   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Duration comes first.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; The next byte sets the marker used on the next owner visit.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17           ; Update the image byte.
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Mark it pending even when its low seven bits are unchanged.
04:B9AF   8   8   PLB               ; Restore DBR on both paths.
04:B9B0   8   8   PLP               ; Restore entry width and flags, including carry.
```

### 04:B9B1

Return to either update tail.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; Both owner paths resume with byte modes.
```

### 04:BCA2

Check the independent pending gate on a changed key.

```asm
; Source    M   X   Instruction       Interpretation
04:BCA2   8   8   PHP
04:BCA3   8   8   SEP #$30
04:BCA5   8   8   STZ $0006
04:BCA8   8   8   STZ $0007         ; Set the destination bias word to zero.
04:BCAB   8   8   LDA $17
04:BCAD   8   8   BPL $04:BC93      ; No pending bit returns without touching the queue.
04:BCAF   8   8   AND #$7F
04:BCB1   8   8   STA $17           ; Consume the pending bit before examining list length.
04:BCB3   8   8   PEA $0605
04:BCB6   8   8   PLB               ; PEA then PLB selects DBR $05 and leaves $06 on the stack.
04:BCB7   8   8   REP #$30
04:BCB9  16  16   LDA $10
04:BCBB  16  16   AND #$00FF
04:BCBE  16  16   ASL A
04:BCBF  16  16   TAX
04:BCC0  16  16   LDA $7F8000,X
04:BCC4  16  16   STA $0000
04:BCC7  16  16   LDA $17
04:BCC9  16  16   AND #$00FF
04:BCCC  16  16   ASL A
04:BCCD  16  16   TAY
04:BCCE  16  16   CLC
04:BCCF  16  16   LDA ($31),Y       ; Read a relative list offset using the doubled image.
04:BCD1  16  16   ADC $31           ; Add the full pointer word.
04:BCD3  16  16   TAX
04:BCD4  16  16   LDA $00A4         ; Read the byte queue cursor and mask to eight bits.
04:BCD7  16  16   AND #$00FF
04:BCDA  16  16   TAY
04:BCDB  16  16   SEP #$20
04:BCDD   8  16   LDA $0000,X
04:BCE0   8  16   BEQ $04:BD4C      ; A zero initial length still consumes the pending bit.
```

### 04:BC93

Restore status when there is no pending request.

```asm
; Source    M   X   Instruction       Interpretation
04:BC93   8   8   PLP               ; This path leaves DBR alone.
```

### 04:BC94

Return without an upload.

```asm
; Source    M   X   Instruction       Interpretation
04:BC94   8   8   RTL               ; The owner still refreshes +$44.
```

### 04:BD44

Publish only after the last transfer descriptor.

```asm
; Source    M   X   Instruction       Interpretation
04:BD44  16  16   SEP #$20
04:BD46   8  16   TYA
04:BD47   8  16   ADC #$08          ; Advance by the size of an eight-byte descriptor.
04:BD49   8  16   STA $00A4         ; Commit the byte cursor.
04:BD4C   8  16   PLB               ; The empty list joins here. Pull $06 into DBR.
04:BD4D   8  16   PLP               ; Restore entry flags.
```

### 04:BD4E

Return to the key check.

```asm
; Source    M   X   Instruction       Interpretation
04:BD4E   8   8   RTL               ; No carry result describes transfer success.
```

### 02:D636

Identify the reject return reached through JML.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject unsigned (X - camera X + 32) modulo 65536 at least 320.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept only wrapped (Y - camera Y + 32) below 288.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear the visibility byte.
02:D65A   8   8   RTL               ; Return long to the outer bridge with carry set from the rejected comparison.
```

### 02:D65B

Trace the accepted submission path.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set status $81 before the list-capacity check.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; A negative priority falls back to offset $0A.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Use the raw priority as a program-bank word offset.
```

### 02:D6B9

Check the priority-four return contract.

```asm
; Source    M   X   Instruction       Interpretation
02:D6B9   8   8   LDA $00EB
02:D6BC   8   8   CMP #$20
02:D6BE   8   8   BCS $02:D6CD      ; A count at least 32 returns with C set without appending.
02:D6C0   8   8   ASL A
02:D6C1   8   8   TAX
02:D6C2   8   8   REP #$20
02:D6C4  16   8   TDC
02:D6C5  16   8   STA $07C0,X       ; Store D as a word in the selected list.
02:D6C8  16   8   SEP #$20
02:D6CA   8   8   INC $00EB
02:D6CD   8   8   RTL               ; Return long to the bridge. Carry reflects list capacity on this path.
```

### 01:8D8C

Confirm which owner the spawned blade uses.

```asm
; Source    M   X   Instruction       Interpretation
01:8D8C   8   8   JSR $8DC2         ; Recompute the contact pointer before copying coordinates.
01:8D8F   8   8   REP #$30
01:8D91  16  16   LDA $0A
01:8D93  16  16   BMI $01:8D9A      ; The word sign comes from subtype bit 7 at +$0B.
01:8D95  16  16   LDX #$09D8        ; Only the nonnegative alternative follows $09D8.
01:8D98  16  16   BRA $01:8D9D
```

### 01:8D9A

Follow subtype $82 back to the exact parent.

```asm
; Source    M   X   Instruction       Interpretation
01:8D9A  16  16   LDX #$0CC8        ; Select $0CC8 as the origin.
01:8D9D  16  16   LDA $0005,X
01:8DA0  16  16   STA $05           ; Copy integer X.
01:8DA2  16  16   LDA $0008,X
01:8DA5  16  16   STA $08           ; Copy integer Y.
01:8DA7  16  16   SEP #$30
01:8DA9   8   8   JML $02D636       ; Submit the child independently.
```

### 01:8DC2

Identify the alternate contact selector.

```asm
; Source    M   X   Instruction       Interpretation
01:8DC2   8   8   SEP #$20
01:8DC4   8   8   LDA $0F
01:8DC6   8   8   AND #$10
01:8DC8   8   8   STA $30
01:8DCA   8   8   BNE $01:8E05      ; A set bit 4 skips the hitbox update.
01:8DCC   8   8   LDA $0F
01:8DCE   8   8   REP #$20
01:8DD0  16   8   AND #$000F
01:8DD3  16   8   ASL A
01:8DD4  16   8   ASL A
01:8DD5  16   8   STA $0000         ; Multiply the low marker nibble by four.
01:8DD8  16   8   LDA $0B
01:8DDA  16   8   AND #$00FF
01:8DDD  16   8   BEQ $01:8DEE      ; Subtype $82 uses the nonzero branch.
01:8DDF  16   8   LDA $1F44         ; Read $1F44 and $1F45 together as a word.
01:8DE2  16   8   BNE $01:8DE9
01:8DE4  16   8   LDA #$B837        ; A zero word selects $B837.
01:8DE7  16   8   BRA $01:8DFD
```

### 01:8DE9

Select the other nonzero-subtype hitbox base.

```asm
; Source    M   X   Instruction       Interpretation
01:8DE9  16   8   LDA #$B84B        ; Any nonzero word selects $B84B.
01:8DEC  16   8   BRA $01:8DFD
```

### 01:8DFD

Apply the marker displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:8DFD  16   8   CLC
01:8DFE  16   8   ADC $0000
01:8E01  16   8   STA $20           ; Store the hitbox pointer low word.
01:8E03  16   8   SEP #$20
01:8E05   8   8   RTS               ; The disabled branch joins this RTS in byte A mode.
```

### 00:D95B

Establish the owner modes and order in the object pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D95B  16   8   SEP #$10          ; Select byte indexes.
00:D95D  16   8   LDX $1F2B
00:D960  16   8   BNE $00:D96E
00:D962  16   8   LDA $09DD
00:D965  16   8   STA $09FA
00:D968  16   8   LDA $09E0
00:D96B  16   8   STA $09FC
00:D96E  16   8   SEP #$20          ; Select byte A.
00:D970   8   8   INC $09CC
00:D973   8   8   STZ $1F1E
00:D976   8   8   LDX $1F27
00:D979   8   8   BEQ $00:D980      ; A zero $1F27 selects the full owner update.
00:D97B   8   8   JSR $DA4E         ; Use the alternate pass otherwise.
00:D97E   8   8   BRA $00:D983
```

### 00:D980

Test scheduling gates after the owner has run.

```asm
; Source    M   X   Instruction       Interpretation
00:D980   8   8   JSR $DA3B         ; Run the full owner before the weapon pass.
00:D983   8   8   STZ $0CF4
00:D986   8   8   LDX $1F24
00:D989   8   8   BNE $00:D98F
00:D98B   8   8   JSL $048000       ; Player processing may intervene.
00:D98F   8   8   STZ $0A04
00:D992   8   8   LDA $1F35
00:D995   8   8   BNE $00:D9B1      ; Nonzero $1F35 skips the weapon pass.
00:D997   8   8   LDA $1F25
00:D99A   8   8   BEQ $00:D9A1      ; Zero $1F25 selects the regular pass.
00:D99C   8   8   JSR $DBC1         ; Otherwise run the alternate weapon pass.
```

### 00:D9A1

Enter the regular player weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D9A1   8   8   JSR $DB9F         ; A newly created blade can run later in the same object pass.
```

### 00:DB9F

Visit active weapon records.

```asm
; Source    M   X   Instruction       Interpretation
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA #$10D8
00:DBA4  16   8   TCD               ; Use the current weapon as D.
00:DBA5  16   8   SEP #$30
00:DBA7   8   8   LDA $00
00:DBA9   8   8   BEQ $00:DBAE
00:DBAB   8   8   JSR $DBEF         ; Call the regular dispatcher for a nonzero active byte.
```

### 00:DBEF

Match the child selector to its controller.

```asm
; Source    M   X   Instruction       Interpretation
00:DBEF   8   8   REP #$20
00:DBF1  16   8   LDA $05
00:DBF3  16   8   STA $22
00:DBF5  16   8   LDA $08
00:DBF7  16   8   STA $24
00:DBF9  16   8   SEP #$20
00:DBFB   8   8   LDA #$80
00:DBFD   8   8   TRB $0E
00:DBFF   8   8   LDA $0A           ; Read child +$0A.
00:DC01   8   8   ASL A
00:DC02   8   8   TAX
00:DC03   8   8   JMP ($F7A8,X)     ; Double the selector to index the bank-zero table, mirrored at $80:F7A8.
```

### 00:F7FE

Enter the independent blade controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F7FE   8   8   JSL $018CC2       ; The long operand selects $01:8CC2.
00:F802   8   8   RTS
```

### 03:B38E

Qualify action $10 initialization.

```asm
; Source    M   X   Instruction       Interpretation
03:B38E   8   8   LDA $09DA
03:B391   8   8   CMP #$66
03:B393   8   8   BNE $03:B39C      ; Require player action $66.
03:B395   8   8   LDA $09DB
03:B398   8   8   CMP #$08
03:B39A   8   8   BEQ $03:B39D      ; Require player substep eight.
03:B39C   8   8   RTL
```

### 03:B39D

Set up the owner and modify the neighbor of the family byte.

```asm
; Source    M   X   Instruction       Interpretation
03:B39D   8   8   JSR $BB37         ; Select family $4A.
03:B3A0   8   8   JSR $BA9D         ; Reset the two refresh keys.
03:B3A3   8   8   INC $1F45         ; Increment $1F45. This is also the high byte seen by the blade contact test.
03:B3A6   8   8   INC $1F4F
```

### 03:BAB5

Observe the initial cache values.

```asm
; Source    M   X   Instruction       Interpretation
03:BAB5   8  16   REP #$20
03:BAB7  16  16   LDA #$B40E
03:BABA  16  16   STA $20
03:BABC  16  16   SEP #$30
03:BABE   8   8   LDA #$FF
03:BAC0   8   8   STA $45           ; Seed the image key with $FF, outside the range of masked images.
03:BAC2   8   8   STZ $44           ; Clear the cached pointer byte.
03:BAC4   8   8   INC $02
03:BAC6   8   8   INC $02           ; Advance to the next substep.
03:BAC8   8   8   LDA #$30
03:BACA   8   8   STA $18
03:BACC   8   8   LDA #$2C
03:BACE   8   8   STA $11
03:BAD0   8   8   RTS
```

### 03:B4C7

Identify a later decrement in the same action.

```asm
; Source    M   X   Instruction       Interpretation
03:B4C7   8   8   DEC $1F45         ; Decrement $1F45 in a later substep.
```

### 03:B438

Seed the second-path wait.

```asm
; Source    M   X   Instruction       Interpretation
03:B438  16   8   LDA #$003C
03:B43B  16   8   STA $3C           ; Write $003C to the owner counter word.
03:B43D  16   8   LDA #$005C
03:B440  16   8   JMP $BB04         ; Reach the selection helper with word A. Its SEP keeps selector $5C.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x3/x3-z-saber.md`
- `docs/parity/native-code/x3/x3-service-04bca2.md`
- `docs/parity/native-code/x3/x3-service-04a63c.md`
- `XSharp/Engine/Players/X3SaberAnimation.cs`
- `XSharp/Engine/Players/X3SaberActionControl.cs`
- `XSharp/Engine/Players/X3SaberMeleeControl.cs`
- `XSharp.Tests/SaberControlTests.cs`

## Open questions

- X3SaberActionControl and X3SaberAnimation also test the old marker before advancing. SaberControlTests counts the ordinary player entry as an update. These owner counts exclude the selection pass. X3SaberMeleeControl uses the player anchor and $B817/$B827 contacts. Subtype $82 instead uses $0CC8 and $B837/$B84B. No parity claim follows for this owner.
- Action $10 increments $1F45 on entry and decrements it later. Intervening writers can change the word at $1F44. The resulting hitbox choice, actual slot occupancy, transfer acceptance and runtime event order were not measured.
- The owner runs before the regular weapon loop, permitting same-pass child initialization. Inhibit flags, alternate updates or intervening player work may alter that order. Marker visits count uninterrupted owner advances.
