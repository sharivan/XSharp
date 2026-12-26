# X1 — Normal buster admission, reflection and deferred impact

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The $F6A5 family is the eight-record player weapon pool. Selector zero is an ordinary buster pellet, independent of any stage ID. The base request map writes $00, then TYX restores the nonzero slot address and leaves Z clear for the caller even though A is zero. Initialization selects a pose-relative integer origin without moving. Flight adds 64 subpixels to speed before displacement and caps stored speed afterward. Reflection consumes a setup call, reverses the horizontal word and clears both acceleration bytes. The common target hit routine requests phase 6 on a lethal hit or 8 on survival. Both request effect $09 on the next permitted weapon call. The lethal writer leaves the shot eligibility byte untouched, allowing another receiver to see the same shot before release. An ordinary camera exit skips the effect entirely.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D = $0BA8 | +$33 | 1 | Equipment selector. A zero byte keeps the base mapping and has no energy lookup here. | `81:93B6`, `81:94CE`, `81:9D3D` |
| Player D = $0BA8 | +$35 | 1 | Ordinary active shot count. Increment on commitment. Decrement absolute $0BDD on hit retirement or exit. | `81:93AB`, `81:93E6`, `81:9476`, `81:A2C0` |
| Player D = $0BA8 | +$67 | 1 | Exclusive admission limit for the current count, independent of actual pool occupancy. | `81:93AD`, `81:943F` |
| Player D = $0BA8 | +$59 | 1 | Fire request. The low two values bypass the charge gate and select the first mapping byte. Both callers clear the request on exit. | `81:8425`, `81:94A5`, `81:94B5`, `81:9428`, `81:94A2` |
| Player D = $0BA8 | +$55 | 1 | A nonzero byte enables a possible dash substitution for candidate zero. | `81:94C1` |
| Player D = $0BA8 | +$63 | 1 | The dash shot count must also be zero for the ID $06 substitution. | `81:94C5` |
| Player D = $0BA8 | +$7D | 1 | Charged ownership gate. Its early test is conditional on equipment. The mapper also reads it for requests above one. | `81:94AD`, `81:93BC` |
| Player D = $0BA8 | +$3D | 1 | Late commitment veto after the admission signal. A nonzero value leaves the reserved candidate inactive. | `81:93E2`, `81:9472` |
| Player D = $0BA8 | +$0F | 1 | Low marker nibble added to the saved base before sequence selection and sampled again to choose the gun pair on one caller path. | `81:9408`, `81:9415` |
| Player D = $0BA8 | +$13 | 1 | Player countdown saved across sequence selection and restored by the pose-adjusting caller. | `81:9402`, `81:9424` |
| Absolute WRAM mirror | $1F0D | 1 | ID plus one published on admission. One means a pellet request. Either caller checks the previous value before allocation. | `81:93B1`, `81:93CC`, `81:9443`, `81:945E` |
| Absolute WRAM mirror | $0BAD | 2 | Player integer X at weapon initialization. The prior player fraction is excluded. | `81:A595` |
| Absolute WRAM mirror | $0BB0 | 2 | Player integer Y used with the signed gun offset. | `81:A5A0` |
| Absolute WRAM mirror | $0BB9 | 1 | Player attributes. The pellet copies bits 4 through 6 and its effect copies only bits 4 and 5. | `81:A562`, `81:EFF9` |
| Player weapon D = $1228 + $40*n | +$00 | 1 | Occupied low byte. The allocator requires the whole first word to be zero. ID zero is valid in an occupied slot. | `82:8343`, `81:93E8`, `81:9478`, `80:D3FB`, `82:83A5` |
| Player weapon D = $1228 + $40*n | +$01 | 1 | Even phase byte indexing five words. Initialize at zero, fly at 2, reflect at 4 and request impact at 6 or 8. | `81:A21E`, `81:A54E`, `84:9EEE`, `84:9E9D`, `84:9E7F`, `81:A2B7` |
| Player weapon D = $1228 + $40*n | +$04 | 3 | X fraction followed by a little-endian integer. Gun placement overwrites only the integer. Integration updates all three bytes. | `81:A598`, `82:820D`, `82:8211`, `82:821E` |
| Player weapon D = $1228 + $40*n | +$07 | 3 | Y fraction followed by an integer. The integrator subtracts upward velocity and propagates the borrow. | `81:A5A7`, `82:8223`, `82:8227`, `82:823A` |
| Player weapon D = $1228 + $40*n | +$0A | 1 | Weapon ID written by the request mapper. The scanner doubles zero for the first word at $80:F6A5. | `81:94BC`, `81:94CB`, `81:952F`, `80:D449` |
| Player weapon D = $1228 + $40*n | +$0B | 1 | Parameter zero at admission. The damage lookup masks this adjacent byte out of the ID. | `81:93EB`, `81:947B`, `84:9E15` |
| Player weapon D = $1228 + $40*n | +$0E | 1 | Visibility marker. The sweep clears bit 7. The camera check writes zero or $81. A zero in flight retires without impact. | `80:D447`, `81:A28B`, `82:80D6`, `82:80DD` |
| Player weapon D = $1228 + $40*n | +$11 | 1 | Player attributes masked by $70 and ORed with 4. Bit 6 selects rightward motion, tested as V through byte BIT here or word BIT at +$10. | `81:A56A`, `81:A58C`, `81:A236`, `81:A25F` |
| Player weapon D = $1228 + $40*n | +$16 | 1 | Sequence set eight. The initialization call chooses sequence four. | `81:A256` |
| Player weapon D = $1228 + $40*n | +$18 | 1 | Cleared on common gun initialization. | `81:A550` |
| Player weapon D = $1228 + $40*n | +$1A | 2 | Signed horizontal speed in 1/256 pixel units. Starts at +/-1024 and caps at +/-1536 after movement. Reflection negates this word. | `81:A23D`, `81:A270`, `81:A283`, `81:A29C`, `82:8191`, `82:81AE` |
| Player weapon D = $1228 + $40*n | +$1C | 2 | Signed upward speed. Starts at zero, becomes $0300 on reflection and is subtracted from screen Y. | `81:A23F`, `81:A2A1`, `82:8225` |
| Player weapon D = $1228 + $40*n | +$1E | 1 | Vertical acceleration magnitude. Zero on this variant. The word clear on reflection also resets horizontal acceleration. | `81:A24E`, `81:A2A3`, `82:8178` |
| Player weapon D = $1228 + $40*n | +$1F | 1 | Horizontal acceleration magnitude $40. The sign is selected by the calling path. Helpers mask out the first descriptor byte. | `81:A24C`, `81:A2A3`, `82:8186`, `82:81A7` |
| Player weapon D = $1228 + $40*n | +$20 | 2 | Short shape pointer $BE1D in bank $86. Both signed offsets are zero and both radii are four. | `81:A244`, `84:A54F` |
| Player weapon D = $1228 + $40*n | +$22 | 2 | Previous integer X copied on the ordinary sweep before dispatch. | `80:D43D` |
| Player weapon D = $1228 + $40*n | +$24 | 2 | Previous integer Y copied by the same path. | `80:D441` |
| Player weapon D = $1228 + $40*n | +$2F | 1 | Byte cleared by pellet initialization separately from the exclusion gate. | `81:A248` |
| Player weapon D = $1228 + $40*n | +$30 | 1 | Exclusion from the common incoming-shot scan. Cleared at spawn. Reflection and survival increment it immediately. The lethal path waits until phase 6 runs. | `81:A56C`, `84:9B5F`, `84:9E8F`, `84:9EFB`, `81:A2B3`, `81:A2BA` |
| Player weapon D = $1228 + $40*n | +$33 | 2 | Integer hit X staged for a possible effect allocation. | `84:9ED3`, `84:A534` |
| Player weapon D = $1228 + $40*n | +$35 | 2 | Integer hit Y staged alongside hit X. | `84:9ED9`, `84:A539` |
| Player weapon D = $1228 + $40*n | +$3C | 1 | Pre-doubled byte offset into signed Y and unsigned X gun pairs. The two admission forms compute it differently. | `81:941E`, `81:9496`, `81:A56E` |
| Absolute WRAM mirror | $1F9D | 1 | Reflection copies a negative byte to $1F23. Nonnegative values skip the write. | `81:A2AB`, `81:A2B0` |
| Receiver D | +$27 | 1 | Low seven HP bits and a status high bit. The common scan clears that bit. The lethal branch sets it after zeroing HP. | `84:9B45`, `84:9E69`, `84:9E75`, `84:9E94`, `84:9EA2` |
| Receiver D | +$28 | 1 | Resistance selector, isolated from the high byte and doubled to look up the relative row offset. | `84:9E1E`, `84:9E20`, `84:9E25` |
| Receiver D | +$30 | 1 | Receiver cooldown tested before the common weapon scan. It belongs to the target record. | `84:9B4D` |
| Absolute WRAM mirror | $0000 | 2 | Contact X output. Choose a corrected target edge or the shot integer position. Gun setup separately reuses this scratch for the X magnitude. | `84:A596`, `84:A5C9`, `84:A5D7`, `84:9ED0`, `81:A573` |
| Absolute WRAM mirror | $0002 | 2 | Contact Y output, independent of the X decision. Gun setup also uses it for the signed Y offset. | `84:A613`, `84:A63D`, `84:A64A`, `84:9ED6`, `81:A57F`, `81:A584` |
| Absolute WRAM mirror | $0004 | 2 | Horizontal overlap depth. The byte comparison uses its low byte. The shallow case halves the word. | `84:A55A`, `84:A55F`, `84:A562` |
| Absolute WRAM mirror | $0006 | 2 | Vertical overlap depth, compared and halved like the horizontal depth. | `84:A5E0`, `84:A5E5`, `84:A5E8` |
| ROM bank $86 | $BA76 | 1 | Request mapping bytes beginning 0, 1, 2, 2, 3. The index is the request shifted right once. | `81:94B9` |
| ROM bank $86 | $BE39 | 2 | Gun pair indexed by the captured byte offset. Unsigned X magnitude followed by signed Y. The reviewed manifest covers 68 bytes. | `81:A570`, `81:A57C` |
| ROM bank $86 | $EF37 | 2 | Relative damage row offsets from the same base. Weapon ID zero picks the first response byte. Checked selectors 0 through 5 give $80, 2, 2, 1, 2 and 0. | `84:9E25`, `84:9E40`, `84:9E6E` |
| Effect D = $1928 + $20*n | +$00 | 1 | Short-slot occupancy. Set only after a zero-word allocation succeeds. | `82:82D8`, `84:A525`, `80:D363` |
| Effect D = $1928 + $20*n | +$01 | 1 | Zero enters setup and increments once. Any nonzero phase goes to sequence advance. | `81:EFF1`, `81:EFF5` |
| Effect D = $1928 + $20*n | +$05 | 2 | Staged hit X copied as an integer. Existing destination fraction survives. | `84:A536` |
| Effect D = $1928 + $20*n | +$08 | 2 | Staged hit Y copied as an integer. | `84:A53B` |
| Effect D = $1928 + $20*n | +$0A | 1 | Small effect ID $09 for the independent bank $80 dispatch table at $F3CF. | `84:A52A`, `80:D36B` |
| Effect D = $1928 + $20*n | +$0B | 1 | Positive variant 1. The low bits select the sequence and the clear sign bit bypasses alternate motion. | `84:A52F`, `81:F00E`, `81:F03F` |
| Effect D = $1928 + $20*n | +$0F | 1 | Marker must be negative to test the last duration tick. | `81:F043` |
| Effect D = $1928 + $20*n | +$13 | 1 | A duration of exactly one with a negative marker releases this variant. | `81:F047` |
| Effect D = $1928 + $20*n | +$1A | 2 | Source weapon slot address copied before release. This effect path does not follow the owner. | `84:A53E`, `84:A53F` |
| Effect D = $1928 + $20*n | +$1E | 1 | Initialized to $78. The nonnegative variant does not use this timer for termination. | `81:F00C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6A5` | `E1 F6` | `80` | `80:F6E1` | `80:D44D` | Player weapon ID $00, the first word of the $F6A5 directory. |
| `80:F6E2` | `1E A2 81` | encoded | `81:A21E` | `80:F6E1` | Full long address for the normal buster pellet. |
| `81:8432` | `A8 93` | `81` | `81:93A8` | `81:8431` | Pose-adjusting call with player D. |
| `81:8337` | `2B 94` | `81` | `81:942B` | `81:8336` | Alternate admission call with player D. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | First-free scan of the eight player slots. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | The alternate call uses the same scan. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Resolve the prepared request. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Resolve the alternate request. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Test whether a second slot is required. |
| `81:A224` | `2E A2` | `81` | `81:A22E` | `81:A220` | Phase 0. Initialize. |
| `81:A226` | `5F A2` | `81` | `81:A25F` | `81:A220` | Phase 2. Accelerate, move and cap. |
| `81:A228` | `94 A2` | `81` | `81:A294` | `81:A220` | Phase 4. Reverse at a deflecting target. |
| `81:A22A` | `BA A2` | `81` | `81:A2BA` | `81:A220` | Phase 6. Retire after lethal contact. |
| `81:A22C` | `BA A2` | `81` | `81:A2BA` | `81:A220` | Phase 8. Retire after surviving contact. |
| `81:A22F` | `4C A5` | `81` | `81:A54C` | `81:A22E` | Common initializer shared with the semi-charged path. |
| `81:A242` | `1D BE` | `86` | `86:BE1D` | `81:A241` | The 16-bit immediate is a DBR $86 descriptor word. Offsets are zero and radii are four. |
| `81:A264` | `74 81 82` | encoded | `82:8174` | `81:A263` | Signed movement for the left-facing branch. |
| `81:A277` | `95 81 82` | encoded | `82:8195` | `81:A276` | Signed movement for the right-facing branch. |
| `81:A288` | `B4 80 82` | encoded | `82:80B4` | `81:A287` | Refresh the visible status after integration. |
| `81:A2BD` | `1A A5 84` | encoded | `84:A51A` | `81:A2BC` | Actual impact allocator. The long operand occupies $81:A2BD..A2BF. |
| `81:A2C4` | `A3 83 82` | encoded | `82:83A3` | `81:A2C3` | Free the player shot on hit or outside retirement. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Test the target and projectile descriptors. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Resolve the shot which passed both eligibility and overlap tests. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Special response $80 sets reflection phase 4. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Special response $82 sets phase 8. This table entry need not be selected by a normal pellet. |
| `84:9ECA` | `44 A5 84` | encoded | `84:A544` | `84:9EC9` | Compute the contact point before deferring the effect. |
| `84:A520` | `D3 82 82` | encoded | `82:82D3` | `84:A51F` | Shared effect allocator with Z set on success. |
| `80:F3E1` | `84 F4` | `80` | `80:F484` | `80:D36F` | Small family table $F3CF + $12, in program bank $80. |
| `80:F485` | `F1 EF 81` | encoded | `81:EFF1` | `80:F484` | Independent impact controller. |
| `81:F054` | `98 83 82` | encoded | `82:8398` | `81:F053` | Retire the short record. |
| `81:F058` | `B4 80 82` | encoded | `82:80B4` | `81:F057` | Write the independent visibility byte. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Set the ordinary data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; DBR $86 supplies the absolute indexed tables and low WRAM mirror. The jump tables use PBR instead.
80:801D   8   8   PHA
80:801E   8   8   PLB
```

### 80:D233

Select the player weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D233   8   8   LDX $1F13         ; Read the weapon scheduler gate.
80:D236   8   8   BEQ $80:D23D      ; A zero value selects the ordinary pass.
80:D238   8   8   JSR $D410         ; A restricted pass can skip active positive shots.
80:D23B   8   8   BRA $80:D240
```

### 80:D23D

Run the ordinary weapon sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; This scan precedes the enemy and small-effect scans.
```

### 80:D267

Select the later enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15         ; The gate is separate from the weapon gate.
80:D26A   8   8   BEQ $80:D271      ; Zero permits the ordinary enemy loop and its possible receiver checks.
80:D26C   8   8   JSR $D51D
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Run ordinary enemies after weapon movement.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; A hit detected here can change a weapon phase after its own dispatch for this update.
```

### 80:D293

Select the effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; The small-slot gate is sampled after weapons and enemies.
80:D296   8   8   BEQ $80:D29D      ; A recent impact can receive its first call on the same sweep when enabled.
80:D298   8   8   JSR $D380
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Visit the ordinary small records.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; A successful pellet retirement can leave an independent effect for this pass.
```

### 80:D3F3

Scan eight player weapon records.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; Start at $1228.
80:D3F8  16   8   TCD
80:D3F9  16   8   SEP #$30          ; Use byte A and indices before dispatch.
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402
80:D3FF   8   8   JSR $D439         ; Call only occupied slots.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Advance $40 bytes.
80:D408  16   8   CMP #$1428        ; Stop before the hostile pool at $1428.
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Check restricted weapon scheduling.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; Skip empty slots.
80:D41C   8   8   BPL $80:D423      ; Positive occupancy bypasses controller dispatch.
80:D41E   8   8   JSR $D443         ; Negative activity reaches the shared dispatch tail without position copies.
80:D421   8   8   BRA $80:D42B
```

### 80:D423

Handle restricted positive slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Skip even the visibility update unless its old high bit was set.
80:D427   8   8   JSL $8280B4       ; Refresh visibility without moving or consuming a pending hit phase.
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Resolve the weapon ID before entering its phase table.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Cache the pre-dispatch integer position.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24
80:D443  16   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear only the visibility high bit.
80:D449   8   8   LDA $0A           ; Read the slot ID. Zero is valid because occupancy is separate.
80:D44B   8   8   ASL A             ; Double the ID for the word-table byte index.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Read from program bank $80.
```

### 80:F6E1

Enter the ordinary pellet controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F6E1   8   8   JSL $81A21E       ; The long operand selects $81:A21E with D still equal to the weapon address.
80:F6E5   8   8   RTS               ; The local scanner resumes through RTS.
```

### 81:8425

Example of the pose-adjusting fire call.

```asm
; Source    M   X   Instruction       Interpretation
81:8425   8   8   LDA $59
81:8427   8   8   BNE $81:842F      ; A nonzero request reaches the caller directly.
81:8429   8   8   LDA $3B
81:842B   8   8   BIT #$40
81:842D   8   8   BEQ $81:8434      ; Request zero also has a path when player +$3B bit 6 is set.
81:842F   8   8   LDA #$09          ; This caller supplies base selector 9.
81:8431   8   8   JSR $93A8         ; Use the form that samples a marker after changing the player sequence.
```

### 81:8327

Example of the alternate firing call.

```asm
; Source    M   X   Instruction       Interpretation
81:8327   8   8   LDA $59
81:8329   8   8   BNE $81:8331
81:832B   8   8   LDA $3B
81:832D   8   8   BIT #$40
81:832F   8   8   BEQ $81:8339      ; When the request is zero, bit 6 still permits this path.
81:8331   8   8   LDA #$00
81:8333   8   8   CLC
81:8334   8   8   ADC $73           ; This caller includes player +$73 in the selector.
81:8336   8   8   JSR $942B         ; The alternate form doubles the base selector directly.
```

### 81:93A8

Check the player count and current update gate.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; Save the caller selector in absolute scratch.
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Reject an occupied count at or above +$67.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; Only one nonzero $1F0D admission signal is allowed by this check.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; The extra charged-owner check here is for equipped selector 8.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; Search the weapon pool. The allocator returns A8 and X16.
```

### 81:93C4

Admit one slot and capture the pose after sequence selection.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; A full pool returns Z clear, so leave before publishing a shot.
81:93C6   8  16   JSR $94A5         ; Map the request into the selected record.
81:93C9   8  16   BEQ $81:9426      ; Observe the returned flags. A successful ID zero has Z clear after TYX.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Publish ID plus one. An ordinary pellet writes one.
81:93CF   8  16   JSR $9FFA         ; The cue-selection wrapper preserves the candidate slot in X.
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; A nonzero +$3D skips activation after the signal has been written.
81:93E6   8  16   INC $35           ; Increase player +$35, the ordinary weapon occupancy count.
81:93E8   8  16   INC $0000,X       ; Activate the zero first word. The phase remains zero.
81:93EB   8  16   STZ $000B,X       ; Clear the parameter byte.
81:93EE   8  16   JSR $9D3D         ; The auxiliary allocation requires another ID.
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y
81:93FA   8  16   BEQ $81:9426      ; For signal one the table byte at $86:BB20 is one, so continue.
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50
81:9400   8  16   STZ $6F
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001
81:9407   8  16   PHX               ; Preserve the word address while updating the player sequence.
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000
81:9410   8  16   JSL $848F07
81:9414   8  16   PLX
81:9415   8  16   LDA $0F           ; Read the new marker low nibble.
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A             ; Double the adjusted selector for an offset pair.
81:941E   8  16   STA $003C,X       ; Capture the pair index at weapon +$3C.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13           ; Restore the player sequence countdown.
81:9426   8  16   SEP #$10
81:9428   8   8   STZ $59           ; Clear the input request before returning.
81:942A   8   8   RTS
```

### 81:942B

Recognize the alternate shared admission guards.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; Save the alternate base selector.
81:942E   8   8   LDA $809E75
81:9432   8   8   CMP $81853A
81:9436   8   8   BEQ $81:943D
81:9438   8   8   LDA #$80
81:943A   8   8   TSB $1F9E
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; Test the same count limit.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; Reject a second admission signal.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0
81:9452   8   8   JSL $82833E       ; The allocator returns with word indices.
```

### 81:9456

Capture an alternate gun pair index.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; Pool failure skips all candidate writes.
81:9458   8  16   JSR $94A5         ; Both call forms use the same request mapping.
81:945B   8  16   BEQ $81:94A0
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Publish ID plus one.
81:9461   8  16   JSR $9FFA
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; The player gate can suppress activation after publication.
81:9476   8  16   INC $35           ; Increment the same player count.
81:9478   8  16   INC $0000,X       ; Activate the record.
81:947B   8  16   STZ $000B,X
81:947E   8  16   JSR $9D3D
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y
81:948A   8  16   BEQ $81:94A0
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000         ; Take the original base value, without adding the new marker nibble.
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; Store its doubled byte offset before selecting the sequence.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07
81:94A0   8  16   SEP #$10
81:94A2   8   8   STZ $59           ; Clear the request.
81:94A4   8   8   RTS
```

### 82:833E

Return an unoccupied word without activating it.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; First candidate is $1228.
82:8343  16  16   LDA $0000,X       ; Read activity and phase together as a word.
82:8346  16  16   BEQ $82:833B      ; A free word also leaves the hidden upper accumulator byte zero before the byte-mode mapper.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Advance 64 bytes.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; The final candidate is $13E8.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Signal failure by setting A to one.
82:8357   8  16   RTL
```

### 82:833B

Return a successful allocation candidate.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and accumulator byte mode. X stays a word.
82:833D   8  16   RTL
```

### 81:94A5

Gate charged ownership separately from the ordinary slot count.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4      ; Request zero bypasses the charged-owner test.
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4      ; Request one also bypasses it.
81:94AD   8  16   LDA $7D           ; Other requests can return Z set here.
81:94AF   8  16   BEQ $81:94B4
81:94B1   8  16   LDA #$00          ; Explicit admission failure.
81:94B3   8  16   RTS
```

### 81:94B4

Resolve the base request and dash override.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Preserve the full slot address in Y.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A             ; Shift the byte request once. The free first word left the hidden accumulator byte zero for TAX.
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X       ; $86:BA76 starts with zero. Requests zero and one initially choose pellet ID zero.
81:94BC   8  16   STA $000A,Y       ; Store the candidate ID before the final decision.
81:94BF   8  16   BNE $81:94CE      ; Only an initial zero checks the overrides below.
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE      ; Zero +$55 keeps the ordinary shot.
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE      ; Nonzero +$63 also keeps it.
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y       ; Otherwise substitute dash shot $06.
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; Zero equipped selector takes the base return. Other weapons have a separate energy path.
```

### 81:952F

Return with A equal to the ID and Z clear on the base path.

```asm
; Source    M   X   Instruction       Interpretation
81:952F   8  16   LDA $000A,Y       ; Load the selected ID. For a normal pellet A becomes zero.
81:9532   8  16   TYX               ; Transferring the nonzero address from Y to X refreshes N and Z.
81:9533   8  16   SEP #$20          ; SEP changes M and preserves the successful zero flag state.
81:9535   8  16   RTS
```

### 81:9D3D

Exclude ordinary pellets from a companion request.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58      ; Equipped weapons return directly.
81:9D41   8  16   LDA $000A,X
81:9D44   8  16   CMP #$02          ; Only ID $02 can request a companion here.
81:9D46   8  16   BNE $81:9D58      ; ID zero returns without a second allocation.
```

### 81:9D58

Return from the companion check.

```asm
; Source    M   X   Instruction       Interpretation
81:9D58   8  16   RTS               ; X still identifies the originally selected slot on the ordinary path.
```

### 81:A21E

Dispatch normal pellet phase offsets.

```asm
; Source    M   X   Instruction       Interpretation
81:A21E   8   8   LDX $01           ; Phase is an even byte. This is a second index, independent of weapon ID zero.
81:A220   8   8   JSR ($A224,X)     ; JSR uses one of five words from program bank $81.
81:A223   8   8   RTL               ; Every local RTS rejoins this RTL.
```

### 81:A22E

Initialize a pellet without integrating movement.

```asm
; Source    M   X   Instruction       Interpretation
81:A22E   8   8   JSR $A54C         ; Install common attributes and integer origin.
81:A231   8   8   REP #$20
81:A233  16   8   LDA #$0400
81:A236  16   8   BIT $10           ; Word BIT at +$10 sees +$11 bit 6 as V.
81:A238  16   8   BVS $81:A23D      ; Keep +$0400 for right, otherwise use -$0400.
81:A23A  16   8   LDA #$FC00
81:A23D  16   8   STA $1A
81:A23F  16   8   STZ $1C           ; Start with zero upward velocity.
81:A241  16   8   LDA #$BE1D
81:A244  16   8   STA $20           ; Install the short collision pointer to $86:BE1D.
81:A246  16   8   SEP #$20
81:A248   8   8   STZ $2F           ; Clear +$2F separately from the ownership gate at +$30.
81:A24A   8   8   LDA #$40
81:A24C   8   8   STA $1F           ; Set the horizontal acceleration magnitude to 64.
81:A24E   8   8   STZ $1E           ; Zero the vertical acceleration byte.
81:A250   8   8   JSL $8280B4       ; Refresh visibility but do not branch on the result here.
81:A254   8   8   LDA #$08
81:A256   8   8   STA $16
81:A258   8   8   LDA #$04
81:A25A   8   8   JSL $848F07       ; Select sequence four from set eight.
81:A25E   8   8   RTS               ; No acceleration or position integration occurs until another dispatch.
```

### 81:A54C

Resolve the captured pair relative to the completed player coordinates.

```asm
; Source    M   X   Instruction       Interpretation
81:A54C   8   8   LDA #$02
81:A54E   8   8   STA $01           ; Arm phase 2 immediately.
81:A550   8   8   STZ $18
81:A552   8   8   LDY #$04
81:A554   8   8   LDA $0A
81:A556   8   8   CMP #$01          ; ID one has a different low attribute value and a later Y write.
81:A558   8   8   BNE $81:A55C
81:A55A   8   8   LDY #$06
81:A55C   8   8   STY $0000         ; Save value 4 for ordinary ID zero.
81:A55F   8   8   LDX $1F7A
81:A562   8   8   LDA $0BB9         ; Read the live player attribute byte at $0BB9.
81:A565   8   8   AND #$70          ; Retain bits 4 through 6, including facing.
81:A567   8   8   ORA $0000
81:A56A   8   8   STA $11           ; Merge the low attribute bits.
81:A56C   8   8   STZ $30           ; Clear the shot exclusion byte.
81:A56E   8   8   LDX $3C           ; Use +$3C directly as the offset in bytes, already doubled at admission.
81:A570   8   8   LDA $BE39,X       ; Read X magnitude from bank $86 and zero-extend.
81:A573   8   8   STA $0000
81:A576   8   8   STZ $0001
81:A579   8   8   STZ $0003
81:A57C   8   8   LDA $BE3A,X       ; Read the following signed Y byte.
81:A57F   8   8   STA $0002
81:A582   8   8   BPL $81:A587
81:A584   8   8   DEC $0003         ; Make the high Y byte $FF for a negative value.
81:A587   8   8   REP #$20
81:A589  16   8   LDA $0000
81:A58C  16   8   BIT $10           ; Test facing through bit 14 of a word.
81:A58E  16   8   BVS $81:A594
81:A590  16   8   EOR #$FFFF        ; Negate the X magnitude when facing left.
81:A593  16   8   INC A
81:A594  16   8   CLC
81:A595  16   8   ADC $0BAD
81:A598  16   8   STA $05           ; Write integer player X plus the directed offset, leaving the shot fraction untouched.
81:A59A  16   8   LDX $0A
81:A59C  16   8   CPX #$01
81:A59E  16   8   BEQ $81:A5A9      ; Only the semi-charged case bypasses the following Y calculation.
81:A5A0  16   8   LDA $0BB0
81:A5A3  16   8   CLC
81:A5A4  16   8   ADC $0002
81:A5A7  16   8   STA $08           ; Write integer player Y plus the signed offset.
81:A5A9  16   8   SEP #$20
81:A5AB   8   8   RTS
```

### 81:A25F

Move along the negative branch before capping stored speed.

```asm
; Source    M   X   Instruction       Interpretation
81:A25F   8   8   BIT $11           ; Byte BIT tests the same +$11 bit 6 as initialization.
81:A261   8   8   BVS $81:A276      ; Set bit selects the positive branch.
81:A263   8   8   JSL $828174       ; Subtract both unsigned acceleration magnitudes, then integrate.
81:A267   8   8   REP #$20
81:A269  16   8   LDA #$FA00
81:A26C  16   8   CMP $1A           ; Compare -1536 with the new signed VX after displacement.
81:A26E  16   8   BMI $81:A272      ; Do not overwrite a less negative value.
81:A270  16   8   STA $1A           ; Store -1536 at or below the cap on the ordinary negative path.
81:A272  16   8   SEP #$20
81:A274   8   8   BRA $81:A287
```

### 81:A276

Move along the positive branch and resolve visibility.

```asm
; Source    M   X   Instruction       Interpretation
81:A276   8   8   JSL $828195       ; Subtract vertical acceleration and add horizontal acceleration before integration.
81:A27A   8   8   REP #$20
81:A27C  16   8   LDA #$0600
81:A27F  16   8   CMP $1A           ; Compare +1536 with the new VX.
81:A281  16   8   BPL $81:A285
81:A283  16   8   STA $1A           ; The position already includes any excess above +1536.
81:A285  16   8   SEP #$20
81:A287   8   8   JSL $8280B4       ; Both directions refresh visibility after motion.
81:A28B   8   8   LDA $0E
81:A28D   8   8   BEQ $81:A2C0      ; A zero marker goes directly to the count decrement. This bypasses the impact request.
81:A28F   8   8   JSL $848EEA       ; Only visible flight advances the sequence.
81:A293   8   8   RTS
```

### 82:8174

Subtract both acceleration bytes from the velocity words.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; A word load spans both bytes. Retain only the low byte.
82:817D  16   8   SBC $1C           ; Compute AY minus VY, then negate to obtain VY minus AY.
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Keep only AX. The next byte begins the descriptor pointer.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Store VX minus AX.
82:8193  16   8   BRA $82:820B      ; Continue into position integration with word A.
```

### 82:8195

Subtract AY and add AX.

```asm
; Source    M   X   Instruction       Interpretation
82:8195   8   8   PHP
82:8196   8   8   REP #$20
82:8198  16   8   SEC
82:8199  16   8   LDA $1E
82:819B  16   8   AND #$00FF        ; The vertical magnitude is zero on this pellet.
82:819E  16   8   SBC $1C
82:81A0  16   8   EOR #$FFFF
82:81A3  16   8   INC A
82:81A4  16   8   STA $1C           ; Keep the resulting VY.
82:81A6  16   8   CLC
82:81A7  16   8   LDA $1F
82:81A9  16   8   AND #$00FF
82:81AC  16   8   ADC $1A           ; Add old VX to the magnitude.
82:81AE  16   8   STA $1A           ; Write the uncapped sum first.
82:81B0  16   8   BRA $82:820B      ; Use the same position adder.
```

### 82:820B

Integrate before the caller applies its speed cap.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04           ; Load the X fraction and low integer byte.
82:820F  16   8   ADC $1A           ; Add the full velocity word.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; Sign-extend VX into the remaining coordinate byte with carry.
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward-positive VY from screen Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Apply sign and borrow to the high Y byte.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore the flags pushed by either acceleration helper.
```

### 82:823D

Return to the stored speed comparison.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The pellet called with byte registers.
```

### 81:A294

Reflect without movement on this call.

```asm
; Source    M   X   Instruction       Interpretation
81:A294   8   8   REP #$20
81:A296  16   8   LDA $1A           ; Use stored velocity, already capped by the previous ordinary flight.
81:A298  16   8   EOR #$FFFF
81:A29B  16   8   INC A
81:A29C  16   8   STA $1A           ; Negate VX as a word.
81:A29E  16   8   LDA #$0300
81:A2A1  16   8   STA $1C           ; Set upward speed to three pixels per movement update.
81:A2A3  16   8   STZ $1E           ; A word clear at +$1E removes both AY and AX. No facing bit is changed here.
81:A2A5  16   8   SEP #$20
81:A2A7   8   8   JSL $8280B4       ; Update visibility at the unchanged position.
81:A2AB   8   8   LDA $1F9D
81:A2AE   8   8   BPL $81:A2B3      ; Only a negative global flag is copied to $1F23.
81:A2B0   8   8   STA $1F23
81:A2B3   8   8   INC $30           ; Increment the exclusion byte again after the reflection writer.
81:A2B5   8   8   LDA #$02
81:A2B7   8   8   STA $01           ; Return to phase two with constant velocity for ordinary in-range values.
81:A2B9   8   8   RTS
```

### 81:A2BA

Separate hit retirement from a plain camera exit.

```asm
; Source    M   X   Instruction       Interpretation
81:A2BA   8   8   INC $30           ; Both impact phases increment the exclusion byte.
81:A2BC   8   8   JSL $84A51A       ; Request small effect $09 before returning the weapon slot. A failed reservation does not prevent retirement.
81:A2C0   8   8   DEC $0BDD         ; The outside branch starts here. Decrement only the ordinary count.
81:A2C3   8   8   JSL $8283A3       ; Clear the weapon header and auxiliary word. This call is not the effect allocator.
81:A2C7   8   8   RTS
```

### 82:83A3

Clear the player slot header.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Remove activity and phase together.
82:83A7  16   8   STZ $02
82:83A9  16   8   STZ $0E
82:83AB  16   8   STZ $2C           ; Also clear +$2C..2D. The position fractions survive for later reuse.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 82:80B4

Use the narrow camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020        ; An integer X offset from -32 through 287 passes this test.
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010        ; An integer Y offset from -16 through 239 passes.
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Both comparisons must be strictly below their unsigned bounds.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Outside status is zero.
82:80D8   8   8   RTL
```

### 82:80D9

Mark an in-range shot.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set +$0E to $81 before the queue operation.
82:80DF   8   8   SEP #$30
```

### 84:9B43

Check receiver gates before scanning player slots.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Keep the low seven bits of target HP.
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Skip a target with a nonzero local cooldown.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Require the incoming visibility byte.
84:9B55   8  16   LDX #$1228        ; Scan from the first player weapon.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Ignore a zero active byte.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Test shot +$30, not its phase, before overlap.
84:9B64   8  16   JSL $849C0E
84:9B68   8  16   BCC $84:9B6D      ; Carry clear advances to the next slot.
84:9B6A   8  16   JMP $9E10         ; The first successful overlap enters response lookup.
```

### 84:9B6D

Advance to the next candidate or return a miss.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance one 64-byte record.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; The next iteration resets the accumulator width.
84:9B79  16  16   SEP #$30
84:9B7B   8   8   LDA #$00          ; Return zero for a miss.
84:9B7D   8   8   RTL
```

### 84:9E10

Map target resistance and weapon ID to a response byte.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Record the shot slot address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF        ; Mask off the adjacent shot parameter.
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28           ; The target resistance selector is the low byte of this word load.
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Read the row offset at $86:EF37 + 2*resistance.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the weapon ID. Pellet zero reads the row start.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Save the incoming weapon ID.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA               ; Clear the hidden high byte before widening a byte result into X.
84:9E40   8  16   LDA $EF37,Y       ; Read the selected response from bank $86.
84:9E43   8  16   BPL $84:9E53      ; Nonnegative values are ordinary damage bytes.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F          ; Mask bit 7 for an even handler offset.
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; The $80 response selects the first special handler.
84:9E4E   8  16   LDX $0000         ; Restore the shot address after the special call.
84:9E51   8  16   BRA $84:9EA4
```

### 84:9EE9

Request reflection and exclude the pellet from subsequent scans.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000         ; Reload the weapon address saved before dispatch.
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Write phase 4 instead of changing motion immediately.
84:9EF1   8  16   STZ $0002,X
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE      ; Only ID $1D bypasses the next increment.
84:9EFB   8  16   INC $0030,X       ; Exclude a reflected pellet from a later receiver.
84:9EFE   8  16   STZ $0004         ; Set a zero main response and a separate secondary flag.
84:9F01   8  16   INC $0005
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2
84:9F0A   8  16   RTS
```

### 84:9F0B

Select phase 8 through the alternate special row.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; This short handler itself omits the exclusion increment.
84:9F13   8  16   RTS
```

### 84:9E53

Write the surviving-target response.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58      ; A zero damage byte clears the response result but does not skip the subtraction.
84:9E55   8  16   STZ $0004
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; Ordinary weapon zero proceeds to the HP calculation.
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the selected byte from the low-seven HP.
84:9E71   8  16   BMI $84:9E94      ; Negative and exact-zero results take the lethal branch.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27           ; Save surviving HP.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Schedule phase 8 and clear subordinate state bytes.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X       ; Raise the exclusion gate for the ordinary pellet before another receiver can scan it.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Write a lethal response without the exclusion increment.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Zero the target HP.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Set the main result to $FF.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Write phase 6. No shot +$30 store occurs before the shared tail.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Mark the receiver HP status bit.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X       ; Use the shot horizontal velocity word for direction.
84:9EAC   8  16   BEQ $84:9EB7      ; A zero velocity falls back to integer positions.
84:9EAE   8  16   BPL $84:9EC0
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Resolve a stationary hit direction.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05           ; Compare the shot and target integer X words.
84:9EBC   8  16   BCC $84:9EC0
84:9EBE   8  16   BRA $84:9EB0
```

### 84:9EC0

Stage the hit point for whichever response remains pending.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004         ; Preserve both response bytes while scratch is reused.
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Compute integer contact coordinates from the two descriptors.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Write contact X to the still-active shot.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Write contact Y. A later eligible target could replace both coordinates.
84:9EDC  16  16   SEP #$30          ; Restore byte registers.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40          ; A nonzero secondary flag sets V.
84:9EE3   8   8   PLA               ; The main result supplies the final N and Z flags.
84:9EE4   8   8   RTL
```

### 84:A544

Choose the contact X rule from overlap depth.

```asm
; Source    M   X   Instruction       Interpretation
84:A544   8  16   PHP
84:A545   8  16   SEP #$20
84:A547   8  16   JSL $849C0E       ; Recompute the signed corrections and overlap depths with D on the receiver.
84:A54B   8  16   STX $0010         ; Save the slot address before repurposing X and Y for descriptor words.
84:A54E   8  16   TXY
84:A54F   8  16   LDX $0020,Y       ; Load the shot descriptor into the index later copied to Y.
84:A552   8  16   TXY
84:A553   8  16   LDX $20           ; X now holds the target shape pointer.
84:A555   8  16   SEP #$20
84:A557   8  16   LDA $0002,Y
84:A55A   8  16   CMP $0004
84:A55D   8  16   BCC $84:A5CE      ; If the X depth exceeds the shot radius, use shot integer X unchanged. A pellet has radius four.
84:A55F   8  16   LSR $0005
84:A562   8  16   ROR $0004         ; Otherwise halve the unsigned depth word by shifting high then rotating low.
84:A565   8  16   LDA $0001
84:A568   8  16   BMI $84:A59B      ; Use the original horizontal correction sign to select the target edge.
84:A56A   8  16   LDA $0000,X
84:A56D   8  16   BIT $11           ; Mirror the target offset according to its own facing.
84:A56F   8  16   BVC $84:A574
84:A571   8  16   EOR #$FF
84:A573   8  16   INC A
84:A574   8  16   CMP #$00
84:A576   8  16   REP #$20
84:A578  16  16   BMI $84:A57F      ; Sign-extend the byte offset.
84:A57A  16  16   AND #$00FF
84:A57D  16  16   BRA $84:A582
```

### 84:A57F

Compute the contact at the positive X edge.

```asm
; Source    M   X   Instruction       Interpretation
84:A57F  16  16   ORA #$FF00
84:A582  16  16   CLC
84:A583  16  16   ADC $05           ; Add the adjusted shape offset to integer target X.
84:A585  16  16   STA $0008
84:A588  16  16   LDA $0002,X
84:A58B  16  16   AND #$00FF        ; Use only the target X radius.
84:A58E  16  16   CLC
84:A58F  16  16   ADC $0008
84:A592  16  16   SEC
84:A593  16  16   SBC $0004
84:A596  16  16   STA $0000         ; Store the edge position less half the overlap depth.
84:A599  16  16   BRA $84:A5DB
```

### 84:A59B

Prepare the negative X edge.

```asm
; Source    M   X   Instruction       Interpretation
84:A59B   8  16   LDA $0000,X
84:A59E   8  16   BIT $11
84:A5A0   8  16   BVC $84:A5A5      ; Mirror the target shape offset if bit 6 is set.
84:A5A2   8  16   EOR #$FF
84:A5A4   8  16   INC A
84:A5A5   8  16   CMP #$00
84:A5A7   8  16   REP #$20
84:A5A9  16  16   BMI $84:A5B0      ; The sign branch uses the comparison immediately before widening.
84:A5AB  16  16   AND #$00FF
84:A5AE  16  16   BRA $84:A5B3
```

### 84:A5B0

Compute contact at the negative X edge.

```asm
; Source    M   X   Instruction       Interpretation
84:A5B0  16  16   ORA #$FF00
84:A5B3  16  16   CLC
84:A5B4  16  16   ADC $05           ; Use the adjusted target center.
84:A5B6  16  16   PHA
84:A5B7  16  16   LDA $0002,X
84:A5BA  16  16   AND #$00FF
84:A5BD  16  16   STA $0008
84:A5C0  16  16   PLA
84:A5C1  16  16   SEC
84:A5C2  16  16   SBC $0008         ; Subtract the target radius.
84:A5C5  16  16   CLC
84:A5C6  16  16   ADC $0004
84:A5C9  16  16   STA $0000         ; Store the edge plus half the depth.
84:A5CC  16  16   BRA $84:A5DB
```

### 84:A5CE

Use the shot integer X for a deeper overlap.

```asm
; Source    M   X   Instruction       Interpretation
84:A5CE   8  16   REP #$20
84:A5D0  16  16   PHY
84:A5D1  16  16   LDY $0010         ; Recover the shot address temporarily.
84:A5D4  16  16   LDA $0005,Y
84:A5D7  16  16   STA $0000         ; Write the integer coordinate before restoring the descriptor index.
84:A5DA  16  16   PLY
```

### 84:A5DB

Select the Y rule independently.

```asm
; Source    M   X   Instruction       Interpretation
84:A5DB  16  16   SEP #$20
84:A5DD   8  16   LDA $0003,Y       ; Read the shot Y radius.
84:A5E0   8  16   CMP $0006
84:A5E3   8  16   BCC $84:A642      ; A deeper overlap selects the shot Y coordinate directly.
84:A5E5   8  16   LSR $0007
84:A5E8   8  16   ROR $0006         ; Halve the Y depth.
84:A5EB   8  16   LDA $0003
84:A5EE   8  16   BMI $84:A618      ; The signed correction selects which edge of the target to use.
84:A5F0   8  16   LDA $0001,X
84:A5F3   8  16   REP #$20
84:A5F5  16  16   BMI $84:A5FC
84:A5F7  16  16   AND #$00FF
84:A5FA  16  16   BRA $84:A5FF
```

### 84:A5FC

Compute contact at the positive Y edge.

```asm
; Source    M   X   Instruction       Interpretation
84:A5FC  16  16   ORA #$FF00
84:A5FF  16  16   CLC
84:A600  16  16   ADC $08           ; Use the signed vertical offset of the target shape.
84:A602  16  16   STA $0008
84:A605  16  16   LDA $0003,X
84:A608  16  16   AND #$00FF
84:A60B  16  16   CLC
84:A60C  16  16   ADC $0008
84:A60F  16  16   SEC
84:A610  16  16   SBC $0006
84:A613  16  16   STA $0002         ; Combine its center and radius, then subtract half the depth.
84:A616  16  16   BRA $84:A64D
```

### 84:A618

Read the vertical target offset for the other edge.

```asm
; Source    M   X   Instruction       Interpretation
84:A618   8  16   LDA $0001,X
84:A61B   8  16   REP #$20
84:A61D  16  16   BMI $84:A624      ; Widen the signed byte without applying horizontal mirroring.
84:A61F  16  16   AND #$00FF
84:A622  16  16   BRA $84:A627
```

### 84:A624

Compute contact at the negative Y edge.

```asm
; Source    M   X   Instruction       Interpretation
84:A624  16  16   ORA #$FF00
84:A627  16  16   CLC
84:A628  16  16   ADC $08           ; Start with the adjusted center.
84:A62A  16  16   PHA
84:A62B  16  16   LDA $0003,X
84:A62E  16  16   AND #$00FF
84:A631  16  16   STA $0008
84:A634  16  16   PLA
84:A635  16  16   SEC
84:A636  16  16   SBC $0008         ; Subtract the target radius.
84:A639  16  16   CLC
84:A63A  16  16   ADC $0006
84:A63D  16  16   STA $0002         ; Store the result plus half the overlap.
84:A640  16  16   BRA $84:A64D
```

### 84:A642

Preserve the shot Y coordinate for deep contact.

```asm
; Source    M   X   Instruction       Interpretation
84:A642   8  16   REP #$20
84:A644  16  16   LDY $0010
84:A647  16  16   LDA $0008,Y       ; Read the original weapon position through its saved slot address.
84:A64A  16  16   STA $0002
84:A64D  16  16   PLP               ; Restore caller status on every contact-point path.
```

### 84:A64E

Return the contact pair through scratch.

```asm
; Source    M   X   Instruction       Interpretation
84:A64E   8  16   RTL               ; The receiver copies the two words into shot +$33 and +$35.
```

### 84:A51A

Reserve an independent effect before freeing the shot.

```asm
; Source    M   X   Instruction       Interpretation
84:A51A   8   8   PHP
84:A51B   8   8   SEP #$20
84:A51D   8   8   REP #$10
84:A51F   8  16   JSL $8282D3       ; The small pool has 31 positions at stride $20.
84:A523   8  16   BNE $84:A542      ; On failure skip every child store and restore flags.
84:A525   8  16   INC $0000,X       ; Activate the zero first word.
84:A528   8  16   LDA #$09
84:A52A   8  16   STA $000A,X       ; Write small-effect ID $09.
84:A52D   8  16   LDA #$01
84:A52F   8  16   STA $000B,X       ; Variant 1 is nonnegative.
84:A532   8  16   REP #$20
84:A534  16  16   LDA $33
84:A536  16  16   STA $0005,X       ; Copy the staged integer hit X. Preserve the destination slot fraction.
84:A539  16  16   LDA $35
84:A53B  16  16   STA $0008,X       ; Copy integer hit Y the same way.
84:A53E  16  16   TDC               ; D still identifies the player shot, not the target.
84:A53F  16  16   STA $001A,X       ; Place the source word at effect +$1A. The shot can be released immediately afterward.
84:A542  16  16   PLP               ; Failure arrives in byte A and success in word A. PLP restores the caller in either case.
```

### 84:A543

Return on either allocation outcome.

```asm
; Source    M   X   Instruction       Interpretation
84:A543   8   8   RTL               ; The caller next decrements the ordinary shot count.
```

### 82:82D3

Locate the first free short record.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928        ; Begin at $1928.
82:82D8  16  16   LDA $0000,X       ; The zero-word test also guarantees an initial phase of zero.
82:82DB  16  16   BEQ $82:833B      ; Share the existing success return with the player slot allocator.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Use a 32-byte stride.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stop before $1D08.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

### 80:D35B

Dispatch the independent impact.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at the small pool.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; A positive newly allocated record is eligible on this ordinary pass.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double ID $09 to $12.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Indexed JSR instead of the weapon table jump.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020
80:D378  16   8   CMP #$1D08        ; The final record is $1CE8.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:F484

Enter the effect family.

```asm
; Source    M   X   Instruction       Interpretation
80:F484   8   8   JSL $81EFF1       ; This is small object $09 rather than a player weapon.
80:F488   8   8   RTS
```

### 81:EFF1

Initialize the nonnegative impact variant.

```asm
; Source    M   X   Instruction       Interpretation
81:EFF1   8   8   LDA $01
81:EFF3   8   8   BNE $81:F03B      ; Subsequent calls go directly to the advance service.
81:EFF5   8   8   INC $01           ; Mark the record initialized.
81:EFF7   8   8   STZ $18
81:EFF9   8   8   LDA $0BB9
81:EFFC   8   8   AND #$30
81:EFFE   8   8   ORA #$04          ; Combine player attribute bits with the low value four.
81:F000   8   8   STA $11
81:F002   8   8   LDA #$17
81:F004   8   8   STA $16
81:F006   8   8   LDA #$FF
81:F008   8   8   STA $12
81:F00A   8   8   LDA #$78
81:F00C   8   8   STA $1E           ; Store $78 for the alternate timer path.
81:F00E   8   8   LDA $0B
81:F010   8   8   AND #$7F          ; Select by the low seven parameter bits.
81:F012   8   8   JSL $848F07
81:F016   8   8   LDA $0B
81:F018   8   8   BPL $81:F03B      ; Variant 1 always jumps to $F03B, skipping the alternate moving variant.
```

### 81:F03B

Advance on both initial and subsequent effect calls.

```asm
; Source    M   X   Instruction       Interpretation
81:F03B   8   8   JSL $848EEA
81:F03F   8   8   LDA $0B
81:F041   8   8   BMI $81:F05B      ; The emitted variant has no sign bit.
81:F043   8   8   LDA $0F
81:F045   8   8   BPL $81:F057      ; Nonnegative marker leaves the effect active.
81:F047   8   8   LDA $13
81:F049   8   8   CMP #$01          ; A negative marker alone is insufficient. Remaining duration must also equal one.
81:F04B   8   8   BEQ $81:F053
81:F04D   8   8   BRA $81:F057      ; Other durations just refresh visibility.
```

### 81:F053

Retire the independent effect.

```asm
; Source    M   X   Instruction       Interpretation
81:F053   8   8   JML $828398       ; Use the header-only release. The shot was already freed.
```

### 81:F057

Refresh the impact visibility.

```asm
; Source    M   X   Instruction       Interpretation
81:F057   8   8   JML $8280B4       ; On this variant there is no motion through +$1A and no owner-health read.
```

## Sources

- `MegaEDXCore/Research/mmx1-basic-buster.json`
- `docs/parity/x1-basic-buster.md`
- `docs/parity/x1-charge-admission.md`
- `docs/parity/x1-charge-admission-source.json`
- `XSharp/Engine/Entities/Weapons/BusterLemon.cs`
- `XSharp/Engine/Entities/Effects/X1LemonImpact.cs`
- `XSharp/Engine/Players/BusterProfile.cs`
- `XSharpShared/Engine/Players/X1/X1ArmBusterControl.cs`
- `XSharp.Tests/X1BasicBusterMotionTests.cs`
- `XSharp.Tests/XSharp.Tests.csproj`
- `docs/parity/penguin-stage-begin/axemax-fix/projectile-follow-up.json`

## Open questions

- The XSharp research manifest and the corresponding HunterBaseStudio MMX1 manifest match byte for byte. Five reviewed SHA-256 receipts matched this image, covering normal and semi-charged code, gun placement, integration, small shapes and gun offsets. With offset $22, player integer position (165,1183) yields (192,1179) or (138,1179) before inherited weapon fractions. A horizontal player fraction of 0.78125 has no effect.
- The test project links its basic-buster-projectiles fixture to projectile-follow-up.json. The recorded movie identifies SHA-1 C65216760BA99178100A10D98457CF11496C2097, a different revision. All seven consecutive X and velocity changes in slot $1268 at steps 335 through 342 agree with the arithmetic here. X moves from 417.25 to 457.25 as stored speed rises from 4.75 to 6. Starting at 4, the first eight movements total 41 pixels. The ninth adds 6.25 despite a stored speed of 6. This comparison used historical rows only.
- The address comments in BusterLemon.cs and X1LemonImpact.cs merit correction. The impact JSL starts at $81:A2BC and targets $84:A51A. Address $81:A2C4 falls inside the later release JSL at $81:A2C3. Address $84:A524 is the displacement of the branch at $84:A523.
- BusterLemon.Reflect reverses an ordinary pellet immediately. OnShooting applies profile acceleration to reflected motion and clamps before motion. The native phase 4 path consumes a setup call, preserves facing and clears both accelerations. An incoming VX of +4.5 becomes -4.5. The next movement adds -4.5 to X and -3 to Y. Exact managed scheduling was not executed.
- BusterLemon.OnHit preserves subsequent hit eligibility on lethal dash hits. Ordinary Explode clears Damage. The common native lethal path schedules phase 6 without raising the exclusion byte. A second eligible receiver before the next weapon pass can replace the staged contact or phase. A positive-HP target with selector 5 still schedules phase 8 on zero damage. Target classes can have other paths. Reachability of special response $82 for an ordinary pellet is unresolved.
- Restricted scheduling, real pool contention, effect duration and repeated contacts in a live scene remain unmeasured. No new capture, executable test or emulator run was performed.
