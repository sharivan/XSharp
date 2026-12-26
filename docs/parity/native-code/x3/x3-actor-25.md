# X3 — Six falling sections triggered in sequence

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The type 3 directory word for ID $25 points to $80:FBC0, which calls $07:E322. The stage 03 event records at $3C:DB70 and $3C:DB80 match package indices 92 and 94, both with subtype 6, at (5008,1472) and (5264,1504). These were the only such rows in the 15 streams. Each parent can generate six child slots, spaced 32 pixels apart. The first child waits for player X to pass its own X. Later children count down 48 active visits. Each release requests the next section from the parent and starts downward acceleration. The next phase applies a two-column foreground patch once and schedules retirement at an integer drop of at least 80 pixels under ordinary coordinates. Either a player or vehicle support result sends both coordinate pairs through the carry helpers.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Parent D, primary 64-byte slot | +$01 | 1 | Outer state. Common setup has already set it to 2 before the first allocation result is checked. | `07:E322`, `07:E334`, `07:E34D`, `07:E38A` |
| Parent D, primary 64-byte slot | +$02 | 1 | A zero byte means wait. A child stores 2 to request another section or final retirement. | `07:E338`, `07:E36E`, `07:E385`, `05:CCFE` |
| Parent D, primary 64-byte slot | +$05 | 2 | Integer X base. Section n, counting from zero, receives X + 32n. | `07:E3B8`, `07:E3BB` |
| Parent D, primary 64-byte slot | +$08 | 2 | Integer Y base. Spawned children start one pixel above this coordinate. | `07:E3C0`, `07:E3C3` |
| Parent D, primary 64-byte slot | +$0B | 1 | Original unsigned count. Both stage 03 records use 6. | `07:E33A`, `07:E3AC` |
| Parent D, primary 64-byte slot | +$34 | 2 | Horizontal accumulator in pixels. Starts at zero and advances after a successful allocation only. | `07:E340`, `07:E3BB`, `07:E3D3` |
| Parent D, primary 64-byte slot | +$36 | 1 | Number left before the next allocation. Copied to each child before decrement. | `07:E33C`, `07:E37E`, `07:E3B1`, `07:E3D7` |
| Parent D, primary 64-byte slot | +$3E | 2 | Final parent word cleared on setup. The owner link resides at this offset in the child, not in the parent. | `07:E342` |
| Child D, 64-byte slot at $1318 + $40 times index | +$00 | 2 | The allocator checks the occupancy and state bytes together. The producer increments the low byte. Initialization adds status bit 6. | `02:D8E3`, `07:E395`, `05:CC60` |
| Child D, 64-byte slot at $1318 + $40 times index | +$01 | 1 | Outer dispatch byte. Initialization selects 2. Expiry selects 4 for cleanup. | `05:CC42`, `05:CC64`, `05:CD21` |
| Child D, 64-byte slot at $1318 + $40 times index | +$02 | 1 | Phase 0 tests player X, phase 2 counts down and phase 4 patches the stage and monitors the fall. | `05:CC66`, `05:CC8B`, `05:CCAC`, `05:CD09` |
| Child D, 64-byte slot at $1318 + $40 times index | +$05 | 2 | Child integer X used for the initial player test and the patch anchor. | `07:E3BD`, `05:CCE9`, `05:CD40` |
| Child D, 64-byte slot at $1318 + $40 times index | +$08 | 2 | Child integer Y. The fractional byte at +7 remains outside the spawn stores. | `07:E3C6`, `05:CC70`, `05:CD2B`, `05:CD49` |
| Child D, 64-byte slot at $1318 + $40 times index | +$0A | 1 | ID $10 for the secondary table at $80:F8D8. This is independent of primary ID $10. | `07:E39A`, `80:DCB9` |
| Child D, 64-byte slot at $1318 + $40 times index | +$0B | 1 | Original parent subtype. The current child compares it with the retained ordinal to distinguish the first section. | `07:E3AE`, `05:CC85`, `05:CD59` |
| Child D, 64-byte slot at $1318 + $40 times index | +$1A | 2 | Horizontal velocity cleared during initialization. | `05:CC74` |
| Child D, 64-byte slot at $1318 + $40 times index | +$1C | 2 | Signed 8.8 vertical speed. Starts at zero, then falls by $0040 each active visit after release. Position subtracts the updated speed. | `05:CC76`, `05:CCC5` |
| Child D, 64-byte slot at $1318 + $40 times index | +$1E | 1 | Vertical acceleration initially zero, then $40 on release. With no external movement the offset after n motion visits is n(n+1)/8 pixels before integer truncation. At n=24 the drop is 75. At n=25 it is 81.25. The following phase test schedules cleanup but still integrates once. | `05:CC81`, `05:CD05`, `05:CCC5`, `05:CD31` |
| Child D, 64-byte slot at $1318 + $40 times index | +$20 | 2 | Contact descriptor offset $D2BD under inherited DBR $06. | `05:CC7B` |
| Child D, 64-byte slot at $1318 + $40 times index | +$22 | 2 | Pre-update integer X used by both carry helpers. | `80:DCAD`, `05:CCD3`, `05:CCD7` |
| Child D, 64-byte slot at $1318 + $40 times index | +$24 | 2 | Pre-update integer Y used by both carry helpers. | `80:DCB1`, `05:CCD3`, `05:CCD7` |
| Child D, 64-byte slot at $1318 + $40 times index | +$28 | 1 | Set to 3 by the allocator. The local interpretation was not established. | `02:D8FC` |
| Child D, 64-byte slot at $1318 + $40 times index | +$2C | 1 | Local contact byte reset to $80 independently for the player and vehicle. The movement tail tests bit 0 from each. | `05:CCB3`, `05:CCBF`, `05:CCC9` |
| Child D, 64-byte slot at $1318 + $40 times index | +$34 | 1 | Successor wait decremented until zero. The first section jumps past this decrement. | `05:CC6A`, `05:CCF4`, `05:CCF6` |
| Child D, 64-byte slot at $1318 + $40 times index | +$35 | 1 | Cached player contact byte, independent of the vehicle test. | `05:CCBB`, `05:CCCE` |
| Child D, 64-byte slot at $1318 + $40 times index | +$36 | 1 | Immutable count before the parent decrement. The sequence 6, 5, 4, 3, 2, 1 selects patch indices 0, 1, 1, 1, 1, 2. | `07:E3B3`, `05:CC83`, `05:CD57` |
| Child D, 64-byte slot at $1318 + $40 times index | +$37 | 2 | Starting integer Y used by the 80-pixel threshold. | `05:CC72`, `05:CD28` |
| Child D, 64-byte slot at $1318 + $40 times index | +$39 | 1 | Patch latch. A nonzero value suppresses duplicate requests on subsequent falling updates. | `05:CC6C`, `05:CD10`, `05:CD14` |
| Child D, 64-byte slot at $1318 + $40 times index | +$3E | 2 | Address of the primary parent in low WRAM. The child uses this directly as a sixteen-bit X register to write parent phase 2. | `07:E3CA`, `05:CCFA`, `05:CCFE` |
| Low WRAM | $09DD | 2 | Player integer X. The leading section tests the sign bit of section X minus this word. | `05:CCEC` |
| Low WRAM | $1F26 | 1 | Zero selects the ordinary child pass. | `80:D9B1`, `80:DC68` |
| Low WRAM | $1F27 | 1 | Zero selects the ordinary primary pass. | `80:D9CB` |
| Low WRAM | $1FAE | 1 | Stage number. Patch dispatch doubles the unsigned low byte. | `02:C426`, `02:C429` |
| Absolute low WRAM | $002C | 2 | Patch base X, current section X minus 8. This is not the child contact byte. | `05:CD46`, `02:C496` |
| Absolute low WRAM | $002E | 2 | Patch base Y, current section Y minus 24. | `05:CD4F`, `02:C49F` |
| Inherited bank $06 | $D2BD | 10 | Two consecutive five-byte descriptor records. Each has zero center offsets, horizontal extent 16 and vertical extent 32. | `05:CC7B`, `05:CCB5`, `05:CCC1` |
| Patch data bank $05 | $E73F | 2 | Stage 03 directory displacement $0042 relative to $E739. The three indexed command words begin at $E77B. | `02:C42F`, `02:C433` |
| Patch data bank $05 | $EAD5 | 48 | Three 16-byte records at $EAD5, $EAE5 and $EAF5. Each contains a foreground byte, two seven-byte vertical run descriptors and a zero terminator. Each command writes two columns of four map IDs. The first and last commands share the same two word streams. The middle command uses one stream twice. | `02:C433`, `02:C473`, `02:C486`, `02:C4A8`, `02:C4C2` |
| Patch stream D = 0 | +$24 | 2 | Record-relative displacement resolved into a bank-$05 pointer. First and last patches use $EB1C and $EB2C. Both middle columns use $EB24. All streams use a two-byte stride. | `02:C4AA`, `02:C4C2`, `02:C4CD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA79` | `C0 FB` | `80` | `80:FBC0` | `80:DD24` | Primary word at $FA2F + 2 times $25. |
| `80:F8F8` | `89 F9` | `80` | `80:F989` | `80:DCBD` | Child word at $F8D8 + 2 times $10. |
| `05:E77B` | `D5 EA` | `05` | `05:EAD5` | `02:C433` | Stage 03 first-section patch under DBR $05. |
| `05:E77D` | `E5 EA` | `05` | `05:EAE5` | `02:C433` | Stage 03 middle-section patch under DBR $05. |
| `05:E77F` | `F5 EA` | `05` | `05:EAF5` | `02:C433` | Stage 03 last-section patch under DBR $05. |
| `07:E328` | `34 E3` | `07` | `07:E334` | `07:E324` | State offset 0 selects the initialize path. |
| `07:E32A` | `6E E3` | `07` | `07:E36E` | `07:E324` | State offset 2 selects the active path. |
| `07:E32C` | `78 E3` | `07` | `07:E378` | `07:E324` | State offset 4 selects the retire path. |
| `07:E32E` | `50 E3` | `07` | `07:E350` | `07:E324` | State offset 6 selects the resume path. |
| `07:E330` | `63 E3` | `07` | `07:E363` | `07:E324` | State offset 8 selects the resume path. |
| `07:E332` | `69 E3` | `07` | `07:E369` | `07:E324` | State offset 10 selects the auxiliary path. |
| `07:E374` | `7D E3` | `07` | `07:E37D` | `07:E370` | State offset 0 selects the wait path. |
| `07:E376` | `7E E3` | `07` | `07:E37E` | `07:E370` | State offset 2 selects the request path. |
| `05:CC48` | `54 CC` | `05` | `05:CC54` | `05:CC44` | State offset 0 selects the initialize path. |
| `05:CC4A` | `AC CC` | `05` | `05:CCAC` | `05:CC44` | State offset 2 selects the active path. |
| `05:CC4C` | `E2 CC` | `05` | `05:CCE2` | `05:CC44` | State offset 4 selects the retire path. |
| `05:CC4E` | `94 CC` | `05` | `05:CC94` | `05:CC44` | State offset 6 selects the response path. |
| `05:CC50` | `A1 CC` | `05` | `05:CCA1` | `05:CC44` | State offset 8 selects the resume path. |
| `05:CC52` | `A7 CC` | `05` | `05:CCA7` | `05:CC44` | State offset 10 selects the auxiliary path. |
| `05:CCDC` | `E7 CC` | `05` | `05:CCE7` | `05:CCAE` | State offset 0 selects the threshold path. |
| `05:CCDE` | `F4 CC` | `05` | `05:CCF4` | `05:CCAE` | State offset 2 selects the countdown path. |
| `05:CCE0` | `0C CD` | `05` | `05:CD0C` | `05:CCAE` | State offset 4 selects the fall path. |
| `80:D9B7` | `7B DC` | `80` | `80:DC7B` | `80:D9B6` | The alternate pass does not run all occupied slot controllers. |
| `80:D9BC` | `59 DC` | `80` | `80:DC59` | `80:D9BB` | Process $1318..$1517 before the primary enemy pass. A child can signal its parent in time for this scheduler visit. |
| `80:D9C4` | `C2 DA` | `80` | `80:DAC2` | `80:D9C3` | Use its alternate route. |
| `80:D9C9` | `A0 DA` | `80` | `80:DAA0` | `80:D9C8` | Intervening normal route. Its internal work is outside this controller. |
| `80:D9D1` | `E2 DC` | `80` | `80:DCE2` | `80:D9D0` | Nonzero selects alternate handling. |
| `80:D9D6` | `C0 DC` | `80` | `80:DCC0` | `80:D9D5` | An ordinary parent dispatch can allocate the next section now. Its pool has already been scanned on this path. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Cache the pre-update coordinates and dispatch. |
| `80:FBC1` | `22 E3 07` | encoded | `07:E322` | `80:FBC0` | Long call to $07:E322. The following RTS returns to the primary loop. |
| `07:E335` | `5C E1 02` | encoded | `02:E15C` | `07:E334` | The common initializer indexes the five-byte row at $06:E28E + 5 * ($25 - 1) = $06:E342 under DBR $06. It stores outer state 2 at $02:E17D and returns A8, X8. |
| `07:E347` | `8D E3` | `07` | `07:E38D` | `07:E346` | Attempt allocation immediately, even if the input count was zero. |
| `07:E36A` | `F6 DD 02` | encoded | `02:DDF6` | `07:E369` | Call the shared routine. The ordinary production sequence does not select this state. |
| `07:E379` | `28 D9 02` | encoded | `02:D928` | `07:E378` | Slot cleanup clears words at +0, +2 and +$0E. It never rearms the source event marker at the link in +$0C. |
| `07:E383` | `8D E3` | `07` | `07:E38D` | `07:E382` | Otherwise attempt one new child. |
| `07:E390` | `DE D8 02` | encoded | `02:D8DE` | `07:E38F` | The allocator forces word widths, then returns A8 and X16 with Z set for a free slot. |
| `80:F98A` | `42 CC 05` | encoded | `05:CC42` | `80:F989` | The child pool veneer calls $05:CC42, then returns to the slot loop. |
| `05:CC90` | `67 B9 04` | encoded | `04:B967` | `05:CC8F` | Request selector zero using the inherited family. P and DBR are restored. |
| `05:CC9D` | `3F DB 02` | encoded | `02:DB3F` | `05:CC9C` | Otherwise call the shared response. |
| `05:CCA8` | `F6 DD 02` | encoded | `02:DDF6` | `05:CCA7` | The common service is separate from the ordinary fall sequence. |
| `05:CCB6` | `AE BF 04` | encoded | `04:BFAE` | `05:CCB5` | Run the player contact helper. It saves P, uses X16 for the target and restores caller widths. A top support result sets local bit 0. |
| `05:CCC2` | `72 BF 04` | encoded | `04:BF72` | `05:CCC1` | Check the live vehicle using its alternate descriptor and restore the original descriptor and flags on return. |
| `05:CCC6` | `C2 D7 02` | encoded | `02:D7C2` | `05:CCC5` | Integrate even during the stationary wait. The helper subtracts the signed +$1E acceleration from word speed before subtracting speed from fractional Y. |
| `05:CCD4` | `7F C0 04` | encoded | `04:C07F` | `05:CCD3` | Apply current minus cached integer X and Y to the player, preserving byte fractions. |
| `05:CCD8` | `9E C0 04` | encoded | `04:C09E` | `05:CCD7` | Apply the same integer deltas to the vehicle as well. The calls are consecutive, with no new target check. |
| `05:CCE3` | `33 D9 02` | encoded | `02:D933` | `05:CCE2` | The child cleanup clears words +0, +2, +$0E and +$2C, including the occupancy word. It does not clear the owner link. |
| `05:CD0D` | `36 D6 02` | encoded | `02:D636` | `05:CD0C` | Run the display eligibility check before movement. This phase does not branch on its result. |
| `05:CD17` | `3E CD` | `05` | `05:CD3E` | `05:CD16` | Request the stage-dependent section patch. |
| `05:CD1A` | `26 CD` | `05` | `05:CD26` | `05:CD19` | Compare against saved integer Y before this visit integrates. |
| `05:CD6C` | `11 C4 02` | encoded | `02:C411` | `05:CD6B` | The shared patch writer saves P, D and DBR. It uses stage $03 and the doubled command to select a record in data bank $05. |
| `02:C4C9` | `EF C4` | `02` | `02:C4EF` | `02:C4C8` | Update display work for the changed position. |
| `02:C4E6` | `5A C5` | `02` | `02:C55A` | `02:C4E5` | Submit any pending display work. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D9B1

Choose the child pass before the primary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26         ; Read the child pass selector as a byte.
80:D9B4   8   8   BEQ $80:D9BB      ; Zero selects regular processing.
80:D9B6   8   8   JSR $DC7B         ; The alternate pass does not run all occupied slot controllers.
80:D9B9   8   8   BRA $80:D9BE      ; Rejoin the scheduler.
```

### 80:D9BB

Process the regular child pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; Process $1318..$1517 before the primary enemy pass. A child can signal its parent in time for this scheduler visit.
80:D9BE   8   8   LDX $1F28
80:D9C1   8   8   BEQ $80:D9C8      ; An intervening subsystem has its own mode selection.
80:D9C3   8   8   JSR $DAC2         ; Use its alternate route.
80:D9C6   8   8   BRA $80:D9CB      ; Rejoin before checking the primary actor flag.
```

### 80:D9C8

Choose the primary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9C8   8   8   JSR $DAA0         ; Intervening normal route. Its internal work is outside this controller.
80:D9CB   8   8   LDA $1F27
80:D9CE   8   8   BEQ $80:D9D5      ; Zero $1F27 selects the full primary pass.
80:D9D0   8   8   JSR $DCE2         ; Nonzero selects alternate handling.
80:D9D3   8   8   BRA $80:D9D8      ; Skip the full pass.
```

### 80:D9D5

Run the parent pool after the child pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D5   8   8   JSR $DCC0         ; An ordinary parent dispatch can allocate the next section now. Its pool has already been scanned on this path.
```

### 80:DC59

Scan eight 64-byte child slots.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Begin at $1318.
80:DC5E  16   8   TCD               ; Install the child slot as direct page.
80:DC5F  16   8   SEP #$30          ; Enforce byte A and indices for the slot handler.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip unused slots.
80:DC65   8   8   JSR $DCA9         ; Cache the pre-update coordinates and dispatch.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; If the pass flag changes, leave the regular stride loop.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; REP cleared carry before adding 64.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; The exclusive limit is $1518.
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DCA9

Capture pre-movement coordinates and dispatch the child ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save integer X in child +$22.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save integer Y in child +$24.
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear draw bit 7 before processing.
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Double the ID in A8.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; For child ID $10, read a program-bank word from $80:F8F8. This table is distinct from the primary enemy table.
```

### 80:DD10

Resolve the primary ID through the X3 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save current integer X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save current integer Y.
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear draw bit 7.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; The primary loop sets byte indices. ID $25 doubles to $4A.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Read $FBC0 from $80:FA2F plus $4A using the program bank.
```

### 80:FBC0

Enter the parent controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC0   8   8   JSL $07E322       ; Long call to $07:E322. The following RTS returns to the primary loop.
80:FBC4   8   8   RTS
```

### 07:E322

Dispatch the parent state.

```asm
; Source    M   X   Instruction       Interpretation
07:E322   8   8   LDX $01           ; Take the byte offset from parent +1.
07:E324   8   8   JSR ($E328,X)     ; Six little-endian code offsets follow the RTL. No bounds check is made.
07:E327   8   8   RTL
```

### 07:E334

Initialize and try the first section immediately.

```asm
; Source    M   X   Instruction       Interpretation
07:E334   8   8   JSL $02E15C       ; The common initializer indexes the five-byte row at $06:E28E + 5 * ($25 - 1) = $06:E342 under DBR $06. It stores outer state 2 at $02:E17D and returns A8, X8.
07:E338   8   8   STZ $02           ; Set inner state 0, the no-op wait.
07:E33A   8   8   LDA $0B
07:E33C   8   8   STA $36           ; Copy the entire subtype byte, 6 at both verified placements.
07:E33E   8   8   REP #$20
07:E340  16   8   STZ $34           ; Zero the horizontal displacement as a word.
07:E342  16   8   STZ $3E           ; Clear the last parent word.
07:E344  16   8   SEP #$20
07:E346   8   8   JSR $E38D         ; Attempt allocation immediately, even if the input count was zero.
07:E349   8   8   BNE $07:E34F      ; Failure skips only the redundant state write. Common setup already selected state 2.
07:E34B   8   8   LDA #$02
07:E34D   8   8   STA $01           ; On success explicitly repeat the active state value.
07:E34F   8   8   RTS
```

### 07:E350

Resume active processing from outer state 6.

```asm
; Source    M   X   Instruction       Interpretation
07:E350   8   8   LDA #$02
07:E352   8   8   STA $01           ; Set outer state 2.
07:E354   8   8   BRA $07:E36E      ; Continue at $E36E. There is no fallthrough into the intervening bytes at $E356 and no state table entry for them.
```

### 07:E363

Resume active processing from outer state 8.

```asm
; Source    M   X   Instruction       Interpretation
07:E363   8   8   LDA #$02
07:E365   8   8   STA $01           ; Restore state 2.
07:E367   8   8   BRA $07:E36E      ; Continue at the inner dispatch.
```

### 07:E369

Delegate outer state $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:E369   8   8   JSL $02DDF6       ; Call the shared routine. The ordinary production sequence does not select this state.
07:E36D   8   8   RTS
```

### 07:E36E

Dispatch the parent wait or request phase.

```asm
; Source    M   X   Instruction       Interpretation
07:E36E   8   8   LDX $02           ; Load +2 separately from the outer state.
07:E370   8   8   JSR ($E374,X)     ; The child writes byte offset 2. Offset 0 selects the empty wait.
07:E373   8   8   RTS
```

### 07:E378

Retire the parent independently of its last child.

```asm
; Source    M   X   Instruction       Interpretation
07:E378   8   8   JSL $02D928       ; Slot cleanup clears words at +0, +2 and +$0E. It never rearms the source event marker at the link in +$0C.
07:E37C   8   8   RTS
```

### 07:E37D

Remain idle.

```asm
; Source    M   X   Instruction       Interpretation
07:E37D   8   8   RTS               ; No timer or automatic allocation retry occurs in phase zero.
```

### 07:E37E

Consume a single child request.

```asm
; Source    M   X   Instruction       Interpretation
07:E37E   8   8   LDA $36
07:E380   8   8   BEQ $07:E388      ; When the remaining count is zero, select parent retirement.
07:E382   8   8   JSR $E38D         ; Otherwise attempt one new child.
07:E385   8   8   STZ $02           ; Clear the phase even on allocation failure. No further attempt occurs without another signal.
07:E387   8   8   RTS
```

### 07:E388

Queue parent retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:E388   8   8   LDA #$04
07:E38A   8   8   STA $01           ; Set outer state 4. The cleanup service runs on the next eligible dispatch.
07:E38C   8   8   RTS
```

### 07:E38D

Create a section and publish its parent link.

```asm
; Source    M   X   Instruction       Interpretation
07:E38D   8   8   REP #$10
07:E38F   8  16   JSL $02D8DE       ; The allocator forces word widths, then returns A8 and X16 with Z set for a free slot.
07:E393   8  16   BNE $07:E3DB      ; A full pool skips both child writes and parent bookkeeping.
07:E395   8  16   INC $0000,X       ; Activate the selected record by incrementing only byte zero.
07:E398   8  16   LDA #$10
07:E39A   8  16   STA $000A,X       ; Set child ID $10 in the separate pool.
07:E39D   8  16   LDA $18
07:E39F   8  16   STA $0018,X       ; Inherit parent +$18.
07:E3A2   8  16   LDA $16
07:E3A4   8  16   STA $0016,X       ; Inherit parent +$16.
07:E3A7   8  16   LDA $11
07:E3A9   8  16   STA $0011,X       ; Inherit current attributes.
07:E3AC   8  16   LDA $0B
07:E3AE   8  16   STA $000B,X       ; Copy the original count to distinguish the first section.
07:E3B1   8  16   LDA $36
07:E3B3   8  16   STA $0036,X       ; Copy the remaining count before decrement, giving 6, 5, 4, 3, 2, 1 on a complete chain.
07:E3B6   8  16   REP #$20
07:E3B8  16  16   LDA $05
07:E3BA  16  16   CLC
07:E3BB  16  16   ADC $34           ; Add the accumulated horizontal offset to the source X.
07:E3BD  16  16   STA $0005,X       ; Write the integer X word only.
07:E3C0  16  16   LDA $08
07:E3C2  16  16   SEC
07:E3C3  16  16   SBC #$0001        ; Subtract one pixel from parent Y.
07:E3C6  16  16   STA $0008,X       ; Store integer Y without touching the fractional byte.
07:E3C9  16  16   TDC
07:E3CA  16  16   STA $003E,X       ; Write the parent D value to the final child word.
07:E3CD  16  16   LDA $34
07:E3CF  16  16   CLC
07:E3D0  16  16   ADC #$0020        ; Advance the next horizontal offset by 32 pixels.
07:E3D3  16  16   STA $34           ; Store the offset only after successful allocation.
07:E3D5  16  16   SEP #$30
07:E3D7   8   8   DEC $36           ; Decrement the byte count. A hypothetical zero input would wrap here.
07:E3D9   8   8   LDA #$00          ; Return Z set after success, independent of the decremented count.
07:E3DB   8   8   SEP #$10          ; SEP restores byte indices without altering the result flag.
07:E3DD   8   8   RTS
```

### 02:D8DE

Find the first free section record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Use word A and indices.
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; Both initial bytes must be zero to qualify.
02:D8E6  16  16   BEQ $02:D8F8      ; A free record branches to setup.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Add a 64-byte stride.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Search the eight addresses from $1318 through $14D8 in ascending order.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Exhaustion returns byte 1 with Z clear.
02:D8F7   8  16   RTL
```

### 02:D8F8

Return a child address.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Set +$28 to 3 before the producer claims the slot.
02:D8FF   8  16   SEP #$22          ; Set M and Z simultaneously. X remains a word.
02:D901   8  16   RTL
```

### 80:F989

Enter the child controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F989   8   8   JSL $05CC42       ; The child pool veneer calls $05:CC42, then returns to the slot loop.
80:F98D   8   8   RTS
```

### 05:CC42

Dispatch the section state.

```asm
; Source    M   X   Instruction       Interpretation
05:CC42   8   8   LDX $01           ; Load the child outer state as a byte.
05:CC44   8   8   JSR ($CC48,X)     ; Use the six-word table at $05:CC48.
05:CC47   8   8   RTL
```

### 05:CC54

Choose the player-triggered first section or a timed successor.

```asm
; Source    M   X   Instruction       Interpretation
05:CC54   8   8   SEP #$20
05:CC56   8   8   LDA #$04
05:CC58   8   8   STA $12           ; Select draw mode 4.
05:CC5A   8   8   LDA #$01
05:CC5C   8   8   STA $30           ; Initialize +$30 to 1.
05:CC5E   8   8   LDA #$40
05:CC60   8   8   TSB $00           ; Set status bit 6.
05:CC62   8   8   LDA #$02
05:CC64   8   8   STA $01           ; Select outer state 2.
05:CC66   8   8   STZ $02           ; Default to the horizontal player test.
05:CC68   8   8   LDA #$30
05:CC6A   8   8   STA $34           ; Load 48 into the successor delay. The first section bypasses this timer.
05:CC6C   8   8   STZ $39           ; Clear the one-shot patch latch.
05:CC6E   8   8   REP #$20
05:CC70  16   8   LDA $08
05:CC72  16   8   STA $37           ; Save the original integer Y before movement.
05:CC74  16   8   STZ $1A           ; Zero word X velocity.
05:CC76  16   8   STZ $1C           ; Zero word Y velocity.
05:CC78  16   8   LDA #$D2BD
05:CC7B  16   8   STA $20           ; Install the collision descriptor offset $D2BD.
05:CC7D  16   8   SEP #$20
05:CC7F   8   8   STZ $1F           ; Clear horizontal acceleration.
05:CC81   8   8   STZ $1E           ; Clear vertical acceleration.
05:CC83   8   8   LDA $36
05:CC85   8   8   CMP $0B
05:CC87   8   8   BEQ $05:CC8D      ; Matching remaining and original counts identify the first section.
05:CC89   8   8   LDA #$02
05:CC8B   8   8   STA $02           ; Every other child enters phase 2, the countdown.
05:CC8D   8   8   LDA #$00
05:CC8F   8   8   JSL $04B967       ; Request selector zero using the inherited family. P and DBR are restored.
05:CC93   8   8   RTS
```

### 05:CC94

Process auxiliary child state 6.

```asm
; Source    M   X   Instruction       Interpretation
05:CC94   8   8   LDA $33
05:CC96   8   8   BMI $05:CC9C      ; A negative flag byte bypasses the timer.
05:CC98   8   8   DEC $30
05:CC9A   8   8   BNE $05:CCAC      ; A nonzero remaining timer goes to the active update.
05:CC9C   8   8   JSL $02DB3F       ; Otherwise call the shared response.
05:CCA0   8   8   RTS
```

### 05:CCA1

Resume the active child.

```asm
; Source    M   X   Instruction       Interpretation
05:CCA1   8   8   LDA #$02
05:CCA3   8   8   STA $01           ; Set state 2.
05:CCA5   8   8   BRA $05:CCAC      ; Join the active handler immediately.
```

### 05:CCA7

Delegate auxiliary child state $0A.

```asm
; Source    M   X   Instruction       Interpretation
05:CCA7   8   8   JSL $02DDF6       ; The common service is separate from the ordinary fall sequence.
05:CCAB   8   8   RTS
```

### 05:CCAC

Resolve contacts, move and carry after every active phase.

```asm
; Source    M   X   Instruction       Interpretation
05:CCAC   8   8   LDX $02
05:CCAE   8   8   JSR ($CCDC,X)     ; Call the current phase first. A newly released child accelerates later in this same visit. A child selecting cleanup still runs this tail.
05:CCB1   8   8   LDA #$80
05:CCB3   8   8   STA $2C           ; Initialize the local contact byte to $80.
05:CCB5   8   8   JSL $04BFAE       ; Run the player contact helper. It saves P, uses X16 for the target and restores caller widths. A top support result sets local bit 0.
05:CCB9   8   8   LDA $2C
05:CCBB   8   8   STA $35           ; Preserve the first result before resetting +$2C.
05:CCBD   8   8   LDA #$80
05:CCBF   8   8   STA $2C           ; Reset to $80 for the independent vehicle probe.
05:CCC1   8   8   JSL $04BF72       ; Check the live vehicle using its alternate descriptor and restore the original descriptor and flags on return.
05:CCC5   8   8   JSL $02D7C2       ; Integrate even during the stationary wait. The helper subtracts the signed +$1E acceleration from word speed before subtracting speed from fractional Y.
05:CCC9   8   8   LDA $2C
05:CCCB   8   8   LSR A
05:CCCC   8   8   BCS $05:CCD3      ; Vehicle support bit 0 jumps directly to the shared carry path.
05:CCCE   8   8   LDA $35
05:CCD0   8   8   LSR A
05:CCD1   8   8   BCC $05:CCDB      ; Without vehicle support, require bit 0 from the cached player result.
05:CCD3   8   8   JSL $04C07F       ; Apply current minus cached integer X and Y to the player, preserving byte fractions.
05:CCD7   8   8   JSL $04C09E       ; Apply the same integer deltas to the vehicle as well. The calls are consecutive, with no new target check.
05:CCDB   8   8   RTS
```

### 05:CCE2

Release a section slot.

```asm
; Source    M   X   Instruction       Interpretation
05:CCE2   8   8   JSL $02D933       ; The child cleanup clears words +0, +2, +$0E and +$2C, including the occupancy word. It does not clear the owner link.
05:CCE6   8   8   RTS
```

### 05:CCE7

Release the first section when the player passes its X.

```asm
; Source    M   X   Instruction       Interpretation
05:CCE7   8   8   REP #$20
05:CCE9  16   8   LDA $05           ; Use the section integer X in word arithmetic.
05:CCEB  16   8   SEC
05:CCEC  16   8   SBC $09DD         ; Subtract the player integer X with no borrow.
05:CCEF  16   8   SEP #$20          ; Return A to byte width without altering the subtraction sign flag.
05:CCF1   8   8   BMI $05:CCF8      ; Bit 15 set jumps past the timer to release. Within this stage that means player X strictly greater than section X. Equality waits.
05:CCF3   8   8   RTS               ; No vertical test or standing-contact requirement appears in this phase.
```

### 05:CCF4

Release successors and signal the parent.

```asm
; Source    M   X   Instruction       Interpretation
05:CCF4   8   8   DEC $34           ; Decrement the 48-visit timer before testing.
05:CCF6   8   8   BNE $05:CD0B      ; Nonzero returns to the contact and movement tail.
05:CCF8   8   8   REP #$10          ; The first section branches directly here. Widen indices for the owner address.
05:CCFA   8  16   LDX $3E           ; Fetch the final child word as a low WRAM offset.
05:CCFC   8  16   LDA #$02
05:CCFE   8  16   STA $0002,X       ; Write 2 to parent +2. No ID or generation check guards this link.
05:CD01   8  16   SEP #$10          ; Restore byte indices.
05:CD03   8   8   LDA #$40
05:CD05   8   8   STA $1E           ; Install vertical acceleration $40, one quarter pixel per visit squared under the signed 8.8 integrator.
05:CD07   8   8   LDA #$04
05:CD09   8   8   STA $02           ; Select falling phase 4. The map command waits until its next dispatch.
05:CD0B   8   8   RTS
```

### 05:CD0C

Issue one stage patch and check the integer drop.

```asm
; Source    M   X   Instruction       Interpretation
05:CD0C   8   8   JSL $02D636       ; Run the display eligibility check before movement. This phase does not branch on its result.
05:CD10   8   8   LDA $39
05:CD12   8   8   BNE $05:CD19      ; An existing latch skips the map command.
05:CD14   8   8   INC $39           ; Set the latch before calling the patch writer.
05:CD16   8   8   JSR $CD3E         ; Request the stage-dependent section patch.
05:CD19   8   8   JSR $CD26         ; Compare against saved integer Y before this visit integrates.
05:CD1C   8   8   BNE $05:CD1F      ; A nonzero result schedules cleanup. Otherwise return to the same active tail.
05:CD1E   8   8   RTS
```

### 05:CD1F

Schedule a final section cleanup.

```asm
; Source    M   X   Instruction       Interpretation
05:CD1F   8   8   LDA #$04
05:CD21   8   8   STA $01           ; Set outer state 4 for the next dispatch.
05:CD23   8   8   STA $02           ; Keep phase 4. The caller still performs contact, integration and possible carry on this visit.
05:CD25   8   8   RTS
```

### 05:CD26

Compute displacement in integer pixels.

```asm
; Source    M   X   Instruction       Interpretation
05:CD26   8   8   REP #$20
05:CD28  16   8   LDA $37           ; Read the stored starting Y.
05:CD2A  16   8   SEC
05:CD2B  16   8   SBC $08           ; Compute starting Y minus current Y as a word.
05:CD2D  16   8   EOR #$FFFF        ; Complement and increment to obtain current Y minus starting Y.
05:CD30  16   8   INC A
05:CD31  16   8   CMP #$0050        ; Subtract 80 for the comparison.
05:CD34  16   8   SEP #$20          ; Restore byte A while preserving the sign result.
05:CD36   8   8   BPL $05:CD3B      ; BPL tests bit 15 of the comparison difference. Near the origin of this fall the test accepts drops of 80 or more.
05:CD38   8   8   LDA #$00          ; Return zero while below the threshold.
05:CD3A   8   8   RTS
```

### 05:CD3B

Report a completed fall.

```asm
; Source    M   X   Instruction       Interpretation
05:CD3B   8   8   LDA #$01          ; Return byte 1 to the phase handler.
05:CD3D   8   8   RTS
```

### 05:CD3E

Prepare the patch origin and select the middle-section command.

```asm
; Source    M   X   Instruction       Interpretation
05:CD3E   8   8   REP #$21
05:CD40  16   8   LDA $05           ; Read the current X as a word.
05:CD42  16   8   CLC
05:CD43  16   8   ADC #$FFF8        ; Offset by -8 pixels.
05:CD46  16   8   STA $002C         ; Store the patch base in absolute scratch, distinct from the direct-page contact byte.
05:CD49  16   8   LDA $08
05:CD4B  16   8   CLC
05:CD4C  16   8   ADC #$FFE8        ; Offset current Y by -24 pixels.
05:CD4F  16   8   STA $002E         ; Store the patch Y base at absolute $002E.
05:CD52  16   8   AND #$00FF
05:CD55  16   8   SEP #$20
05:CD57   8   8   LDA $36           ; Read the immutable count copied at allocation.
05:CD59   8   8   CMP $0B
05:CD5B   8   8   BEQ $05:CD69      ; Equality with the subtype selects the first-section command. This test precedes the final-section test.
05:CD5D   8   8   CMP #$01
05:CD5F   8   8   BEQ $05:CD65      ; A remaining count of 1 selects the last section.
05:CD61   8   8   LDA #$01          ; All intermediate sections use command 1.
05:CD63   8   8   BRA $05:CD6B      ; Join the patch call.
```

### 05:CD65

Select the last section.

```asm
; Source    M   X   Instruction       Interpretation
05:CD65   8   8   LDA #$02          ; Choose command 2 for the sixth child.
05:CD67   8   8   BRA $05:CD6B      ; Join the patch call.
```

### 05:CD69

Select the first section and apply the foreground patch.

```asm
; Source    M   X   Instruction       Interpretation
05:CD69   8   8   LDA #$00          ; Choose command 0 for the first child.
05:CD6B   8   8   JSL $02C411       ; The shared patch writer saves P, D and DBR. It uses stage $03 and the doubled command to select a record in data bank $05.
05:CD6F   8   8   RTS
```

### 02:C411

Resolve this stage’s three patch pointers.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP
02:C412   8   8   SEP #$30          ; Normalize the command in byte mode.
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double it before transferring to Y. The child supplies 0, 1 or 2.
02:C419   8   8   TAY
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Install DBR $05 for the directory and records.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Set D to zero for the absolute scratch inputs.
02:C424   8   8   REP #$31          ; Use word A and indices.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF        ; Retain the stage low byte.
02:C42C  16  16   ASL A             ; Double stage number. This clears carry for the following ADC.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add the stage-relative table displacement. Stage 03 uses $05:E73F = $0042, so the selector words start at $05:E77B.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Fetch the bank-$05 patch offset selected by the doubled command.
02:C436  16  16   STA $20           ; Save the little-endian record pointer. The next code initializes layout scratch.
```

### 02:C473

Decode the two vertical runs used by each stage 03 section.

```asm
; Source    M   X   Instruction       Interpretation
02:C473  16  16   LDA ($20),Y       ; Read the run descriptor from the record with Y initially one. The three selected records begin with foreground flag 1.
02:C475  16  16   AND #$007F
02:C478  16  16   BEQ $02:C4EB      ; A zero low seven-bit field terminates the record.
02:C47A  16  16   LSR A             ; For $89 the masked byte is 9. Shifting right yields four cells and carry set.
02:C47B  16  16   BCC $02:C486      ; A clear carry would bypass vertical setup. Both runs in each selected record have carry set.
02:C47D  16  16   LDX #$0001        ; Select a unit stride here. The coordinate selector advances twice to select Y.
02:C480  16  16   INC $1FEA
02:C483  16  16   INC $1FEA         ; The second increment leaves $1FEA = 2 for vertical progression.
02:C486  16  16   STX $08
02:C488  16  16   STA $0A           ; Store a count of four words per run.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8         ; Preserve bits 7 and 0 in separate patch scratch.
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C           ; Add the signed X displacement, 0 or 16 for these records.
02:C498  16  16   STA $00           ; Store current cell X.
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E           ; The two selected runs both use zero Y displacement from the patch base.
02:C4A1  16  16   STA $02           ; Store current cell Y.
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; Add the descriptor-relative word displacement to the selected record address.
02:C4AA  16  16   STA $24           ; Save the resulting bank-$05 map ID stream offset.
02:C4AC  16  16   INY
02:C4AD  16  16   INY               ; Y now points at the next run header, seven bytes after this one.
```

### 02:C4BD

Commit a foreground cell and advance the vertical run.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY               ; Restore the run cursor after the shared cell-address calculation. The foreground path calls $04:BF1B.
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28           ; Add the layout offset, zero on this foreground path.
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)         ; Read a map ID word through the bank-$05 stream offset.
02:C4C4  16  16   STA $7E2800,X     ; Write the map ID to the foreground data in bank $7E before any display-side gate.
02:C4C8  16  16   JSR $C4EF         ; Update display work for the changed position.
02:C4CB  16  16   INC $24
02:C4CD  16  16   INC $24           ; Advance the map pointer by two bytes total.
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; Read the axis selector. For these runs it is 2, selecting scratch Y at +2.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010        ; Advance one 16-pixel cell.
02:C4D9  16  16   STA $00,X         ; Save the next coordinate.
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A
02:C4DE  16  16   BNE $02:C4AE      ; Repeat while cells remain.
02:C4E0  16  16   LDA $1FE4
02:C4E3  16  16   BEQ $02:C4E8      ; Skip the display flush when its flag is clear.
02:C4E5  16  16   JSR $C55A         ; Submit any pending display work.
02:C4E8  16  16   JMP $C467         ; Reset per-run scratch and decode the next header.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/entity-proximity-activation.md`
- `docs/levels/native-spatial-triggers.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/03.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Enemies.X3/Roster.cs`

## Open questions

- This is a behavior description, with no inferred canonical enemy name. Static stream membership does not certify activation, camera reachability, collisions or exact frame timing in a live run. The ordinary pass order is conditional on the scheduler flags.
- The two package entities are original_object with decimal ID 37 and subid 6. MMXCoreLoader.cs preserves those values and LevelEntityLoader.cs routes them through AddObjectEvent. BaseEngine.cs tries registered content first and has no explicit X3 fallback for $25. A replacement via externally registered content is not ruled out.
- Pool exhaustion can leave the parent in its no-op phase. On initial failure the common setup already selected state 2. On a later failure the parent clears the request regardless of the result. No autonomous retry was found in the ordinary path. External writes, stage transitions or cleanup may change that outcome.
- The spawn helper copies integer positions but does not write the slot fractions. The first integer displacement can depend on prior contents. The 80-pixel test uses the sign bit of a 16-bit subtraction and is not an unrestricted signed comparison. No presentation timing, clip or full-scene comparison was performed.
