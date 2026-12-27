# X2 — Vertical doors, hunter admission and the Wheel Gator handoff

The type 0 doors share code but differ in admission and patch selection. ID $07 uses the sign of $1FDD. ID $11 selects the first matching hunter status by stage and then checks its sign. Both open twice with a 12-byte parameter record and close with a six-byte stage record. The crossing integrates the player's X before testing exact scroll equality. Stage 8 parameter $8F leaves the enemy gate unchanged, starts arena work and writes the bit awaited by Wheel Gator. Stage 4 parameter $87 bypasses camera retirement after moving far away. All 29 raw rows agree with package events. The 21 ID $07 rows have boss_door entities with matching open and close map arrays and sign flags. None of the eight ID $11 coordinates have a matching boss_door. The X2 switch handles $07 and restricts the other ID to a different game. Stage/index and source address follow, with tuples in ID, parameter, X, Y order. $01/110 at $29:D95B ($11,$80,3832,679) | $01/150 at $29:DA8A ($07,$00,4856,1959) | $01/157 at $29:DABD ($07,$81,5112,1959) | $02/66 at $29:DCC0 ($11,$82,2808,1127) | $02/102 at $29:DDD6 ($07,$02,5880,135) | $02/105 at $29:DDED ($07,$83,6136,135) | $03/147 at $29:E24B ($07,$04,3576,663) | $03/154 at $29:E27E ($07,$85,3832,663) | $04/52 at $29:E418 ($11,$86,2040,1191) | $04/97 at $29:E561 ($07,$06,3064,407) | $04/102 at $29:E587 ($07,$87,3320,407) | $05/81 at $29:E7FE ($11,$08,5368,1719) | $05/93 at $29:E857 ($11,$89,5624,1719) | $05/111 at $29:E8E4 ($07,$08,7160,1463) | $05/117 at $29:E910 ($07,$89,7416,1463) | $06/31 at $29:EA0E ($11,$84,1784,551) | $06/121 at $29:ECAF ($07,$0A,5112,679) | $06/124 at $29:ECC6 ($07,$8B,5368,679) | $07/27 at $29:EDA6 ($11,$83,1272,4791) | $07/121 at $29:F07B ($07,$0C,7416,5047) | $08/93 at $29:F370 ($11,$85,2808,679) | $08/128 at $29:F477 ($07,$0E,3576,1383) | $08/139 at $29:F4C8 ($07,$8F,3832,1383) | $09/93 at $29:F7BD ($07,$10,2296,167) | $09/102 at $29:F7FF ($07,$90,2552,167) | $0A/59 at $29:F9CE ($07,$12,2296,359) | $0A/67 at $29:FA09 ($07,$93,2552,359) | $0B/99 at $29:FD02 ($07,$14,2808,3159) | $0B/103 at $29:FD20 ($07,$95,3064,3159).

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current slot direct page | +$00 | 1 | Occupancy. $FF continues full execution during restricted scanning even when the other doors cannot advance. | `80:CFA9`, `80:CFCF`, `01:E064` |
| Current slot direct page | +$01 | 1 | Even phase offset. 0 setup, 2 contact, 4 opening, 6 crossing, 8 closing, $0A retire and $0C inactive. | `01:DF49`, `01:DF4E`, `01:DF90`, `01:E077`, `01:E0B3`, `01:E0FE`, `01:E173`, `01:E18E` |
| Current slot direct page | +$05 | 2 | Integer door X. Repositioned to original +16 at equality, then advanced by another 1024 at completion. | `01:DFB6`, `01:E108`, `01:E159` |
| Current slot direct page | +$08 | 2 | Integer Y. Map rows sample this word minus 16, unchanged, and plus 16. | `01:E1BF`, `01:E1EA`, `01:E216` |
| Current slot direct page | +$0A | 1 | Type 0 local ID $07 or $11. Controls the stage gate, metadata and both table bases. | `80:D001`, `01:DF77`, `01:E197`, `01:E245` |
| Current slot direct page | +$0B | 1 | Full byte retained. Low seven bits select the opening record. Bit 7 controls requests and stage 8 handling. The camera exception tests equality with $87. | `01:DF54`, `01:DF56`, `01:E080`, `01:E114`, `01:E251`, `01:E313` |
| Current slot direct page | +$0C | 2 | Near pointer to a $7E event status. Camera rejection uses the release helper, ordinary completion bypasses it. | `01:DF60`, `01:DF65` |
| Current slot direct page | +$0E | 1 | Admission flag. The dispatch clears bit 7. The restricted resubmission path can use the earlier value. | `80:CFFF`, `80:CFD6`, `08:DEF4` |
| Current slot direct page | +$0F | 1 | Sequence status. A set sign bit ends the opening or closing wait after the sequence advance. | `01:E09D`, `01:E12A` |
| Current slot direct page | +$16 | 1 | Sequence family $1B or $4C, chosen before selector zero. | `01:DFA0`, `01:DFC3` |
| Current slot direct page | +$1A | 2 | Saved door X for limits and both map operations. Distinct from the player VX word under the temporary player direct page. | `01:DFB8`, `01:E0BD`, `01:E102`, `01:E1BA`, `01:E26A` |
| Current slot direct page | +$1C | 2 | Preserved player X velocity word. | `01:DFF7`, `01:E14E` |
| Current slot direct page | +$20 | 2 | Contact descriptor pointer in data bank $06 for the player overlap test. | `01:DFBD`, `01:DFE5` |
| Current slot direct page | +$27 | 2 | Computed near pointer in bank $06. Advance by two per opening cell or once per closing row. | `01:E1B3`, `01:E1E1`, `01:E263`, `01:E280` |
| Low WRAM mirror | $09F2 | 2 | Player VX. Use $0074 during transfer, then restore the saved word. | `01:DFF4`, `01:E0BA`, `01:E150` |
| Low WRAM mirror | $09DA | 1 | Player state byte. $58 prevents entry. | `01:DFC8`, `01:DFCB` |
| Low WRAM mirror | $0A7D | 1 | Bit 4 prevents touch activation. Completion clears bit 2. | `01:DFCF`, `01:DFD2`, `01:E168` |
| Low WRAM mirror | $1E5D | 2 | Integer camera X compared after advancing player X, including the update that reaches equality. | `01:E0EC`, `01:E0EF` |
| Low WRAM mirror | $1E6E | 4 | Two 16-bit requested horizontal limits. Both become saved X plus eight. | `01:E0C0`, `01:E0C3`, `01:E0C6` |
| Low WRAM mirror | $1F25 | 6 | Six scheduler gates. Five are always set on contact. The stage 8 exception omits the $1F27 write. Closing clears all six. | `01:E00E`, `01:E014`, `01:E020`, `01:E022`, `01:E13A`, `01:E149` |
| Low WRAM mirror | $1F62 | 1 | Arena-ready sign bit. A negative parameter on the stage 8 normal door writes $80. | `01:E187`, `03:B684` |
| Low WRAM mirror | $1FAD | 1 | Stage index. Used for hunter placement, sweep exceptions and closing table stride. | `04:BE70`, `01:E025`, `01:E1A3` |
| Low WRAM mirror | $1FD6 | 3 | Three hunter status bytes. First matching low nibble wins, then its high bit can veto entry. | `04:BE6B`, `04:BE76`, `04:BE81`, `01:DF89`, `01:DF8C` |
| Low WRAM mirror | $1FDD | 1 | Sign check for ID $07 because A still contains 7 at TAX. | `01:DF79`, `01:DF88`, `01:DF89` |
| ROM bank $06 | $E371 | 4 | Closed-door overlap descriptor with signed offsets 0 and 0, then extents 13 and 12. | `01:DFBA`, `01:DFE5` |
| ROM bank $06 | $E375 | 6 | ID $07 closing record stride. Add six times the stage to get three row words. | `01:E194`, `01:E1AD`, `01:E1B5` |
| ROM bank $06 | $E3BD | 6 | ID $11 alternative closing record base, same stage stride. | `01:E19D`, `01:E1B5` |
| ROM bank $06 | $E405 | 12 | ID $07 opening base. Six words per masked selector, first left and then right. | `01:E242`, `01:E25C`, `01:E265` |
| ROM bank $06 | $E519 | 12 | ID $11 opening base. Same selector mask and 12-byte stride. | `01:E24B`, `01:E253`, `01:E265` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5A8` | `EF F5` | `80` | `80:F5EF` | `80:D005` | Local ID $07 selects this bridge word through the $F59A table. The $80 bank mirrors $00. |
| `80:F5F0` | `49 DF 01` | encoded | `01:DF49` | `80:F5EF` | Call the handler in bank $01 with the active slot as direct page. |
| `80:F5BC` | `21 F6` | `80` | `80:F621` | `80:D005` | Local ID $11 selects this bridge word through the $F59A table. The $80 bank mirrors $00. |
| `80:F622` | `49 DF 01` | encoded | `01:DF49` | `80:F621` | Call the handler in bank $01 with the active slot as direct page. |
| `80:CFAE` | `F1 CF` | `80` | `80:CFF1` | `80:CFAD` | Snapshot and dispatch occupied slots. |
| `01:DF5B` | `13 D8 00` | encoded | `00:D813` | `01:DF5A` | Accept relative X in [-64,320) and Y in [-64,288) by unsigned biased comparisons. |
| `01:DF61` | `4B DB 00` | encoded | `00:DB4B` | `01:DF60` | Clear the status at the $7E marker pointer if present, then clear the slot. |
| `01:DF66` | `5C DB 00` | encoded | `00:DB5C` | `01:DF65` | Normal path is the branch at $DF52 after a phase write. This is also the raw table entry at offset $0A. |
| `01:DF69` | `77 DF` | `01` | `01:DF77` | `01:DF4B` | Bank $01 word at byte offset $00. Initialize. |
| `01:DF6B` | `C8 DF` | `01` | `01:DFC8` | `01:DF4B` | Bank $01 word at byte offset $02. Wait for player overlap. |
| `01:DF6D` | `99 E0` | `01` | `01:E099` | `01:DF4B` | Bank $01 word at byte offset $04. Advance the opening sequence. |
| `01:DF6F` | `E0 E0` | `01` | `01:E0E0` | `01:DF4B` | Bank $01 word at byte offset $06. Move player and await exact scroll match. |
| `01:DF71` | `26 E1` | `01` | `01:E126` | `01:DF4B` | Bank $01 word at byte offset $08. Advance closing sequence. |
| `01:DF73` | `65 DF` | `01` | `01:DF65` | `01:DF4B` | Bank $01 word at byte offset $0A. Direct cleanup tail. Normally reached by the post-call branch. |
| `01:DF75` | `91 E1` | `01` | `01:E191` | `01:DF4B` | Bank $01 word at byte offset $0C. Return immediately. Parameter $87 can remain here. |
| `01:DF7E` | `69 BE 04` | encoded | `04:BE69` | `01:DF7D` | Return the first matching index 0..2 or $FF. |
| `01:DFE6` | `65 D8 08` | encoded | `08:D865` | `01:DFE5` | Compare the actor and player rectangles in M8/X16. |
| `01:E09A` | `73 C6 08` | encoded | `08:C673` | `01:E099` | Advance the sequence for the current slot. |
| `01:E0A2` | `59 D8 00` | encoded | `00:D859` | `01:E0A1` | Otherwise submit the actor through the narrow camera service. |
| `01:E0E6` | `E3 D9 00` | encoded | `00:D9E3` | `01:E0E5` | Apply the player's horizontal velocity. |
| `01:E0F9` | `90 C6 08` | encoded | `08:C690` | `01:E0F8` | Install sequence 1. |
| `01:E10D` | `CC DC 08` | encoded | `08:DCCC` | `01:E10C` | Apply the shared scroll-state transition. |
| `01:E111` | `DD DC 08` | encoded | `08:DCDD` | `01:E110` | Call the player hold service. |
| `01:E11B` | `49 85 00` | encoded | `00:8549` | `01:E11A` | Forward control request $37. |
| `01:E122` | `49 85 00` | encoded | `00:8549` | `01:E121` | Nonnegative parameter forwards request $36. |
| `01:E127` | `73 C6 08` | encoded | `08:C673` | `01:E126` | Advance the second sequence. |
| `01:E12F` | `59 D8 00` | encoded | `00:D859` | `01:E12E` | Continue ordinary queue admission while waiting. |
| `80:CFD2` | `FB CF` | `80` | `80:CFFB` | `80:CFD1` | Bit 7 set permits full dispatch without refreshing the old position. |
| `80:CFDB` | `34 D8 00` | encoded | `00:D834` | `80:CFDA` | Resubmit through the wider camera service. |
| `01:DFC4` | `90 C6 08` | encoded | `08:C690` | `01:DFC3` | Initialize sequence zero and return without doing the overlap test yet. |
| `01:DFBB` | `71 E3` | `06` | `06:E371` | `01:DFBA` | Word stored in +$20 under gameplay DB $06. Zero offsets, half extents 13 and 12. |
| `01:DFEF` | `64 DC 08` | encoded | `08:DC64` | `01:DFEE` | Invoke the player-state preparation helper. |
| `01:E004` | `11 80 01` | encoded | `01:8011` | `01:E003` | Send that index in Y to the bank $01 setup service. |
| `01:E01E` | `06 E3` | `01` | `01:E306` | `01:E01D` | Test stage 8, ID 7 and a negative parameter. |
| `01:E03F` | `F6 DD 08` | encoded | `08:DDF6` | `01:E03E` | Clear selected words throughout the 15 type 3 slots. |
| `01:E043` | `05 DF 08` | encoded | `08:DF05` | `01:E042` | Clear the eight $40-byte records in [$1318,$1518) at word offsets 0, 2 and $0E. |
| `01:E047` | `21 DF 08` | encoded | `08:DF21` | `01:E046` | Clear the nine $40-byte records in [$10D8,$1318) at the same offsets, then check the lower pool. |
| `01:E05F` | `E9 DE 08` | encoded | `08:DEE9` | `01:E05E` | Otherwise clear the headers, action words and admission words of the type 0 pool, including this slot. |
| `01:E072` | `36 80 00` | encoded | `00:8036` | `01:E071` | The alternate path transfers to startup code with D zero. |
| `01:E07A` | `40 E2` | `01` | `01:E240` | `01:E079` | Write both columns using the low seven bits of the parameter. |
| `01:E07D` | `59 D8 00` | encoded | `00:D859` | `01:E07C` | Submit this slot for camera admission. |
| `01:E089` | `FB 84 00` | encoded | `00:84FB` | `01:E088` | Pass request $F6. |
| `01:E08F` | `FB 84 00` | encoded | `00:84FB` | `01:E08E` | Pass request $F1. |
| `01:E095` | `49 85 00` | encoded | `00:8549` | `01:E094` | Forward request $36 on both paths. |
| `01:E0A7` | `9C DC 08` | encoded | `08:DC9C` | `01:E0A6` | Publish a pending player mode from $0A42. |
| `01:E0AB` | `B1 DC 08` | encoded | `08:DCB1` | `01:E0AA` | Save the current player state for the transfer unless already in mode $1C. |
| `01:E0AF` | `40 E2` | `01` | `01:E240` | `01:E0AE` | Write the opening pattern for the second time. |
| `01:E0CC` | `06 E3` | `01` | `01:E306` | `01:E0CB` | Check the same stage 8 exception as during admission. |
| `01:E0D8` | `AC 81 00` | encoded | `00:81AC` | `01:E0D7` | Post the setup request with A low $71, hidden byte $93 and X=$50. |
| `01:E0DC` | `1D E3 01` | encoded | `01:E31D` | `01:E0DB` | Set the arena flag and initialize the shared stage work area. |
| `01:E134` | `92 E1` | `01` | `01:E192` | `01:E133` | Use the stage-indexed closing strip. |
| `01:E137` | `02 DD 08` | encoded | `08:DD02` | `01:E136` | Reset pending player state and release the hold. |
| `01:E195` | `75 E3` | `06` | `06:E375` | `01:E194` | Normal closing base. Immediate near pointer resolved in DB $06. |
| `01:E19E` | `BD E3` | `06` | `06:E3BD` | `01:E19D` | Alternative closing base. Immediate near pointer resolved in DB $06. |
| `01:E1C9` | `CD CB 08` | encoded | `08:CBCD` | `01:E1C8` | Write the world map word at saved X + 0, Y -16. |
| `01:E1CD` | `9A B6 00` | encoded | `00:B69A` | `01:E1CC` | Submit the same cell for conditional update after the WRAM write. |
| `01:E1DA` | `CD CB 08` | encoded | `08:CBCD` | `01:E1D9` | Write the world map word at saved X + 16, Y -16. |
| `01:E1DE` | `9A B6 00` | encoded | `00:B69A` | `01:E1DD` | Submit the same cell for conditional update after the WRAM write. |
| `01:E1F5` | `CD CB 08` | encoded | `08:CBCD` | `01:E1F4` | Write the world map word at saved X + 0, Y +0. |
| `01:E1F9` | `9A B6 00` | encoded | `00:B69A` | `01:E1F8` | Submit the same cell for conditional update after the WRAM write. |
| `01:E206` | `CD CB 08` | encoded | `08:CBCD` | `01:E205` | Write the world map word at saved X + 16, Y +0. |
| `01:E20A` | `9A B6 00` | encoded | `00:B69A` | `01:E209` | Submit the same cell for conditional update after the WRAM write. |
| `01:E225` | `CD CB 08` | encoded | `08:CBCD` | `01:E224` | Write the world map word at saved X + 0, Y +16. |
| `01:E229` | `9A B6 00` | encoded | `00:B69A` | `01:E228` | Submit the same cell for conditional update after the WRAM write. |
| `01:E236` | `CD CB 08` | encoded | `08:CBCD` | `01:E235` | Write the world map word at saved X + 16, Y +16. |
| `01:E23A` | `9A B6 00` | encoded | `00:B69A` | `01:E239` | Submit the same cell for conditional update after the WRAM write. |
| `01:E243` | `05 E4` | `06` | `06:E405` | `01:E242` | Normal opening base. Immediate near pointer resolved in DB $06. |
| `01:E24C` | `19 E5` | `06` | `06:E519` | `01:E24B` | Alternative base for the hunter door. Immediate near pointer resolved in DB $06. |
| `01:E279` | `CD CB 08` | encoded | `08:CBCD` | `01:E278` | Write the world map word at saved X + 0, Y -16. |
| `01:E27D` | `9A B6 00` | encoded | `00:B69A` | `01:E27C` | Submit the same cell for conditional update after the WRAM write. |
| `01:E28F` | `CD CB 08` | encoded | `08:CBCD` | `01:E28E` | Write the world map word at saved X + 0, Y +0. |
| `01:E293` | `9A B6 00` | encoded | `00:B69A` | `01:E292` | Submit the same cell for conditional update after the WRAM write. |
| `01:E2A9` | `CD CB 08` | encoded | `08:CBCD` | `01:E2A8` | Write the world map word at saved X + 0, Y +16. |
| `01:E2AD` | `9A B6 00` | encoded | `00:B69A` | `01:E2AC` | Submit the same cell for conditional update after the WRAM write. |
| `01:E2CC` | `CD CB 08` | encoded | `08:CBCD` | `01:E2CB` | Write the world map word at saved X + 16, Y -16. |
| `01:E2D0` | `9A B6 00` | encoded | `00:B69A` | `01:E2CF` | Submit the same cell for conditional update after the WRAM write. |
| `01:E2E2` | `CD CB 08` | encoded | `08:CBCD` | `01:E2E1` | Write the world map word at saved X + 16, Y +0. |
| `01:E2E6` | `9A B6 00` | encoded | `00:B69A` | `01:E2E5` | Submit the same cell for conditional update after the WRAM write. |
| `01:E2FC` | `CD CB 08` | encoded | `08:CBCD` | `01:E2FB` | Write the world map word at saved X + 16, Y +16. |
| `01:E300` | `9A B6 00` | encoded | `00:B69A` | `01:E2FF` | Submit the same cell for conditional update after the WRAM write. |
| `08:CBCE` | `D1 CB` | `08` | `08:CBD1` | `08:CBCD` | Use a status-preserving near routine. |
| `08:CBDA` | `3C CC` | `08` | `08:CC3C` | `08:CBD9` | Compute indexed world-map offset from X and Y. |
| `03:B67F` | `DF E2 08` | encoded | `08:E2DF` | `03:B67E` | Wheel Gator first checks the rematch stage. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F5EF

Bank-local bridge to the common controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F5EF   8   8   JSL $01DF49       ; Call the handler in bank $01 with the active slot as direct page.
80:F5F3   8   8   RTS               ; Return from the local bridge after the long call.
```

### 80:F621

Bank-local bridge to the common controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F621   8   8   JSL $01DF49       ; Call the handler in bank $01 with the active slot as direct page.
80:F625   8   8   RTS               ; Return from the local bridge after the long call.
```

### 80:CFA1

Ordinary type 0 pass over sixteen slots.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20
80:CFA3  16   8   LDA #$1518        ; First slot at $1518.
80:CFA6  16   8   TCD
80:CFA7  16   8   SEP #$30          ; Normalize both widths on every slot.
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0
80:CFAD   8   8   JSR $CFF1         ; Snapshot and dispatch occupied slots.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE      ; A newly set $1F28 changes the scan mode even mid-pass.
80:CFB5   8   8   REP #$21
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030        ; Stride $30. Stop before $1818.
80:CFBB  16   8   CMP #$1818
80:CFBE  16   8   BCC $80:CFA6
80:CFC0  16   8   SEP #$30
80:CFC2   8   8   RTS
```

### 80:CFF1

Save positions, clear old admission bit and enter a same-bank bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Snapshot integer X.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24           ; Snapshot integer Y.
80:CFFB  16   8   SEP #$20
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Clear bit 7 of the previous +$0E.
80:D001   8   8   LDA $0A
80:D003   8   8   ASL A             ; Double the byte ID.
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; IDs $07 and $11 have separate bridges but share one bank $01 implementation.
```

### 01:DF49

Dispatch by even phase, then apply the common postcondition.

```asm
; Source    M   X   Instruction       Interpretation
01:DF49   8   8   LDX $01           ; Use the phase at entry.
01:DF4B   8   8   JSR ($DF69,X)     ; Indexed near call through seven words. A phase write affects the following postcheck immediately.
01:DF4E   8   8   LDA $01
01:DF50   8   8   CMP #$0A
01:DF52   8   8   BEQ $01:DF65      ; New phase $0A clears the slot without releasing the event latch.
01:DF54   8   8   LDA $0B
01:DF56   8   8   CMP #$87
01:DF58   8   8   BEQ $01:DF64      ; Only the complete parameter $87 bypasses the narrow camera check.
01:DF5A   8   8   JSL $00D813       ; Accept relative X in [-64,320) and Y in [-64,288) by unsigned biased comparisons.
01:DF5E   8   8   BCC $01:DF64      ; Carry clear returns without retiring.
```

### 01:DF60

Release on camera rejection.

```asm
; Source    M   X   Instruction       Interpretation
01:DF60   8   8   JML $00DB4B       ; Clear the status at the $7E marker pointer if present, then clear the slot.
```

### 01:DF64

Return to either bridge.

```asm
; Source    M   X   Instruction       Interpretation
01:DF64   8   8   RTL               ; No release on admission or on the $87 exception.
```

### 01:DF65

Retire without releasing the event marker.

```asm
; Source    M   X   Instruction       Interpretation
01:DF65   8   8   JML $00DB5C       ; Normal path is the branch at $DF52 after a phase write. This is also the raw table entry at offset $0A.
```

### 01:DF77

ID $11 first requires a stage match among three progression bytes.

```asm
; Source    M   X   Instruction       Interpretation
01:DF77   8   8   LDA $0A
01:DF79   8   8   CMP #$07
01:DF7B   8   8   BEQ $01:DF88      ; ID $07 skips the helper, retaining 7 in A for TAX.
01:DF7D   8   8   JSL $04BE69       ; Return the first matching index 0..2 or $FF.
01:DF81   8   8   BPL $01:DF88      ; Continue only on nonnegative return.
01:DF83   8   8   LDA #$0A
01:DF85   8   8   STA $01           ; Select phase $0A. The outer postcheck retires this update.
01:DF87   8   8   RTS
```

### 04:BE69

Match the low nibble of three X-Hunter statuses to the current stage.

```asm
; Source    M   X   Instruction       Interpretation
04:BE69   8   8   LDY #$00
04:BE6B   8   8   LDA $1FD6
04:BE6E   8   8   AND #$0F          ; Exclude the high state bits for this comparison.
04:BE70   8   8   CMP $1FAD
04:BE73   8   8   BEQ $04:BE8D      ; First match wins.
04:BE75   8   8   INY
04:BE76   8   8   LDA $1FD7
04:BE79   8   8   AND #$0F
04:BE7B   8   8   CMP $1FAD
04:BE7E   8   8   BEQ $04:BE8D      ; Index one has priority over index two.
04:BE80   8   8   INY
04:BE81   8   8   LDA $1FD8
04:BE84   8   8   AND #$0F
04:BE86   8   8   CMP $1FAD
04:BE89   8   8   BEQ $04:BE8D      ; The last comparison can return index two.
04:BE8B   8   8   LDY #$FF          ; No matching stage.
04:BE8D   8   8   TYA               ; TYA publishes the result and sign.
04:BE8E   8   8   RTL
```

### 01:DFC8

Reject ineligible contacts before testing both descriptors.

```asm
; Source    M   X   Instruction       Interpretation
01:DFC8   8   8   LDA $09DA
01:DFCB   8   8   CMP #$58
01:DFCD   8   8   BEQ $01:DFED      ; Skip player mode $58.
01:DFCF   8   8   LDA $0A7D
01:DFD2   8   8   BIT #$10
01:DFD4   8   8   BNE $01:DFED      ; Skip when player flag bit 4 is set.
01:DFD6   8   8   LDA $0A08
01:DFD9   8   8   BEQ $01:DFE0      ; With $0A08 zero, skip the exception test.
01:DFDB   8   8   LDA $0A43
01:DFDE   8   8   BEQ $01:DFED      ; Otherwise require nonzero $0A43.
01:DFE0   8   8   REP #$10
01:DFE2   8  16   LDX #$09D8        ; Pass the full player slot address.
01:DFE5   8  16   JSL $08D865       ; Compare the actor and player rectangles in M8/X16.
01:DFE9   8  16   SEP #$10
01:DFEB   8   8   BCS $01:DFEE      ; Carry set enters the transition. Restore X8 first.
01:DFED   8   8   RTS
```

### 01:E099

Wait for the opening end flag.

```asm
; Source    M   X   Instruction       Interpretation
01:E099   8   8   JSL $08C673       ; Advance the sequence for the current slot.
01:E09D   8   8   LDA $0F
01:E09F   8   8   BMI $01:E0A6      ; Bit 7 of +$0F advances to the transfer phase.
01:E0A1   8   8   JSL $00D859       ; Otherwise submit the actor through the narrow camera service.
01:E0A5   8   8   RTS
```

### 01:E0E0

Move the player until the horizontal camera word equals its target.

```asm
; Source    M   X   Instruction       Interpretation
01:E0E0   8   8   PHD
01:E0E1   8   8   PEA $09D8         ; Switch D to the player for one call.
01:E0E4   8   8   PLD
01:E0E5   8   8   JSL $00D9E3       ; Apply the player's horizontal velocity.
01:E0E9   8   8   PLD               ; Restore the slot direct page.
01:E0EA   8   8   REP #$20
01:E0EC  16   8   LDA $1E5D
01:E0EF  16   8   CMP $1E70         ; Equality is exact at integer resolution.
01:E0F2  16   8   SEP #$20
01:E0F4   8   8   BNE $01:E11E      ; Mismatch returns to try again on the next eligible update.
01:E0F6   8   8   LDA #$01
01:E0F8   8   8   JSL $08C690       ; Install sequence 1.
01:E0FC   8   8   LDA #$08
01:E0FE   8   8   STA $01           ; Set phase 8.
01:E100   8   8   REP #$20
01:E102  16   8   LDA $1A
01:E104  16   8   CLC
01:E105  16   8   ADC #$0010
01:E108  16   8   STA $05           ; Move the actor to the original X plus 16.
01:E10A  16   8   SEP #$20
01:E10C   8   8   JSL $08DCCC       ; Apply the shared scroll-state transition.
01:E110   8   8   JSL $08DCDD       ; Call the player hold service.
01:E114   8   8   LDA $0B
01:E116   8   8   BPL $01:E11F      ; The parameter sign chooses one of two requests.
01:E118   8   8   LDA #$37
01:E11A   8   8   JSL $008549       ; Forward control request $37.
01:E11E   8   8   RTS
```

### 01:E11F

Alternate request.

```asm
; Source    M   X   Instruction       Interpretation
01:E11F   8   8   LDA #$36
01:E121   8   8   JSL $008549       ; Nonnegative parameter forwards request $36.
01:E125   8   8   RTS
```

### 01:E126

Wait for the closing end flag.

```asm
; Source    M   X   Instruction       Interpretation
01:E126   8   8   JSL $08C673       ; Advance the second sequence.
01:E12A   8   8   LDA $0F
01:E12C   8   8   BMI $01:E133      ; A negative flag enters finalization.
01:E12E   8   8   JSL $00D859       ; Continue ordinary queue admission while waiting.
01:E132   8   8   RTS
```

### 80:CFC3

Restricted scan leaves the active transition moving.

```asm
; Source    M   X   Instruction       Interpretation
80:CFC3   8   8   REP #$20
80:CFC5  16   8   LDA #$1518
80:CFC8  16   8   TCD
80:CFC9  16   8   SEP #$30
80:CFCB   8   8   LDA $00
80:CFCD   8   8   BEQ $80:CFDE      ; Skip empty slots.
80:CFCF   8   8   BPL $80:CFD6      ; A positive header gets only the alternate admission path.
80:CFD1   8   8   JSR $CFFB         ; Bit 7 set permits full dispatch without refreshing the old position.
80:CFD4   8   8   BRA $80:CFDE      ; Recheck $1F28 at the loop tail.
```

### 80:CFD6

Restricted admission and return to the ordinary loop.

```asm
; Source    M   X   Instruction       Interpretation
80:CFD6   8   8   LDA $0E
80:CFD8   8   8   BPL $80:CFDE      ; Only previously admitted positive slots are passed on.
80:CFDA   8   8   JSL $00D834       ; Resubmit through the wider camera service.
80:CFDE   8   8   LDA $1F28
80:CFE1   8   8   BEQ $80:CFB0      ; A zero gate switches back to the ordinary tail.
80:CFE3   8   8   REP #$21
80:CFE5  16   8   TDC
80:CFE6  16   8   ADC #$0030        ; Use the same 48-byte stride.
80:CFE9  16   8   CMP #$1818
80:CFEC  16   8   BCC $80:CFC8
80:CFEE  16   8   SEP #$30
80:CFF0   8   8   RTS
```

### 01:DF88

Check the selected status, then initialize the shared door structure.

```asm
; Source    M   X   Instruction       Interpretation
01:DF88   8   8   TAX               ; X becomes 7 for ID $07 or the selected hunter index for $11.
01:DF89   8   8   LDA $1FD6,X       ; Read the complete status byte. With X=7 this is $1FDD, outside the three-byte hunter array.
01:DF8C   8   8   BMI $01:DF83      ; A negative status cancels either door. A negative first match does not search later hunters.
01:DF8E   8   8   LDA #$02
01:DF90   8   8   STA $01           ; Enter phase 2 on the next dispatch.
01:DF92   8   8   LDX #$19
01:DF94   8   8   LDY #$1B
01:DF96   8   8   LDA $0A
01:DF98   8   8   CMP #$07
01:DF9A   8   8   BEQ $01:DFA0
01:DF9C   8   8   LDX #$56
01:DF9E   8   8   LDY #$4C
01:DFA0   8   8   STY $16           ; Install family $1B for $07 or $4C for $11.
01:DFA2   8   8   LDA $7F8200,X
01:DFA6   8   8   STA $18
01:DFA8   8   8   LDA $7F8300,X
01:DFAC   8   8   ORA #$20
01:DFAE   8   8   STA $11           ; Set bit 5 of the dynamic attributes.
01:DFB0   8   8   LDA #$04
01:DFB2   8   8   STA $12           ; Queue selector four.
01:DFB4   8   8   REP #$20
01:DFB6  16   8   LDA $05
01:DFB8  16   8   STA $1A           ; Save the original X in the usual velocity word.
01:DFBA  16   8   LDA #$E371        ; Use $06:E371 as the shared overlap descriptor.
01:DFBD  16   8   STA $20           ; Save the near pointer.
01:DFBF  16   8   SEP #$20
01:DFC1   8   8   LDA #$00
01:DFC3   8   8   JSL $08C690       ; Initialize sequence zero and return without doing the overlap test yet.
01:DFC7   8   8   RTS
```

### 01:DFEE

Prepare player state and save its X velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:DFEE   8   8   JSL $08DC64       ; Invoke the player-state preparation helper.
01:DFF2   8   8   REP #$20
01:DFF4  16   8   LDA $09F2
01:DFF7  16   8   STA $1C           ; Save player VX in the door's +$1C before movement begins.
01:DFF9  16   8   REP #$30
01:DFFB  16  16   LDA $0A0B
01:DFFE  16  16   CLC
01:DFFF  16  16   ADC #$0100        ; Build a word index from the player field at $0A0B and $0100.
01:E002  16  16   TAY
01:E003  16  16   JSL $018011       ; Send that index in Y to the bank $01 setup service.
```

### 01:E007

Set scheduling gates, clear selected pools, and make this actor eligible for restricted dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:E007  16  16   SEP #$30
01:E009   8   8   LDA #$01
01:E00B   8   8   TSB $09E6         ; Set bit 0 of player +$0E.
01:E00E   8   8   STA $1F25
01:E011   8   8   STA $1F26
01:E014   8   8   STA $1F28         ; Set the type 0 restriction to one along with $1F25, $1F26, $1F29 and $1F2A.
01:E017   8   8   STA $1F29
01:E01A   8   8   STA $1F2A
01:E01D   8   8   JSR $E306         ; Test stage 8, ID 7 and a negative parameter.
01:E020   8   8   BEQ $01:E025      ; Special case leaves $1F27 unchanged. It does not clear an existing gate.
01:E022   8   8   STA $1F27         ; Other cases set the type 3 restriction.
01:E025   8   8   LDA $1FAD
01:E028   8   8   CMP #$07
01:E02A   8   8   BEQ $01:E042
01:E02C   8   8   CMP #$08
01:E02E   8   8   BEQ $01:E042
01:E030   8   8   CMP #$04
01:E032   8   8   BEQ $01:E042      ; Stages 7, 8 and 4 skip the type 3 sweep.
01:E034   8   8   CMP #$02
01:E036   8   8   BNE $01:E03E
01:E038   8   8   LDA $0A
01:E03A   8   8   CMP #$07
01:E03C   8   8   BNE $01:E042      ; Stage 2 skips it for $11 only.
01:E03E   8   8   JSL $08DDF6       ; Clear selected words throughout the 15 type 3 slots.
01:E042   8   8   JSL $08DF05       ; Clear the eight $40-byte records in [$1318,$1518) at word offsets 0, 2 and $0E.
01:E046   8   8   JSL $08DF21       ; Clear the nine $40-byte records in [$10D8,$1318) at the same offsets, then check the lower pool.
01:E04A   8   8   LDA $0A0B
01:E04D   8   8   CMP #$06
01:E04F   8   8   BNE $01:E057      ; Only low byte six clears $0A30 and $0A33.
01:E051   8   8   STZ $0A30
01:E054   8   8   STZ $0A33
01:E057   8   8   LDA $1FAD
01:E05A   8   8   CMP #$08
01:E05C   8   8   BEQ $01:E062      ; Stage 8 retains the other type 0 slots.
01:E05E   8   8   JSL $08DEE9       ; Otherwise clear the headers, action words and admission words of the type 0 pool, including this slot.
01:E062   8   8   LDA #$FF
01:E064   8   8   STA $00           ; Set activity $FF. Its sign permits full dispatch during restriction.
01:E066   8   8   LDA $213F
01:E069   8   8   BIT #$10
01:E06B   8   8   BEQ $01:E075      ; The ordinary path requires status bit 4 clear.
01:E06D   8   8   PEA $0000
01:E070   8   8   PLD
01:E071   8   8   JML $008036       ; The alternate path transfers to startup code with D zero.
```

### 01:E075

Install opening state and the first six-cell map edit.

```asm
; Source    M   X   Instruction       Interpretation
01:E075   8   8   LDA #$04
01:E077   8   8   STA $01           ; Select phase 4.
01:E079   8   8   JSR $E240         ; Write both columns using the low seven bits of the parameter.
01:E07C   8   8   JSL $00D859       ; Submit this slot for camera admission.
01:E080   8   8   LDA $0B
01:E082   8   8   BPL $01:E092      ; Nonnegative parameters skip two extra control requests.
01:E084   8   8   LDY #$01
01:E086   8   8   LDA #$F6
01:E088   8   8   JSL $0084FB       ; Pass request $F6.
01:E08C   8   8   LDA #$F1
01:E08E   8   8   JSL $0084FB       ; Pass request $F1.
01:E092   8   8   LDA #$36
01:E094   8   8   JSL $008549       ; Forward request $36 on both paths.
01:E098   8   8   RTS
```

### 01:E0A6

Repeat the opening map write, force player VX and clamp horizontal scrolling.

```asm
; Source    M   X   Instruction       Interpretation
01:E0A6   8   8   JSL $08DC9C       ; Publish a pending player mode from $0A42.
01:E0AA   8   8   JSL $08DCB1       ; Save the current player state for the transfer unless already in mode $1C.
01:E0AE   8   8   JSR $E240         ; Write the opening pattern for the second time.
01:E0B1   8   8   LDA #$06
01:E0B3   8   8   STA $01           ; Enter phase 6.
01:E0B5   8   8   REP #$20
01:E0B7  16   8   LDA #$0074
01:E0BA  16   8   STA $09F2         ; Set the player's positive X velocity to 116/256 pixel per eligible update.
01:E0BD  16   8   LDA $1A
01:E0BF  16   8   CLC
01:E0C0  16   8   ADC #$0008
01:E0C3  16   8   STA $1E70         ; Both horizontal limit words receive original door X plus eight.
01:E0C6  16   8   STA $1E6E
01:E0C9  16   8   SEP #$20
01:E0CB   8   8   JSR $E306         ; Check the same stage 8 exception as during admission.
01:E0CE   8   8   BNE $01:E0DF      ; Skip arena work unless this is a stage 8 ID 7 with bit 7 of the parameter set.
01:E0D0   8   8   LDA #$93
01:E0D2   8   8   XBA
01:E0D3   8   8   LDA #$71
01:E0D5   8   8   LDX #$50
01:E0D7   8   8   JSL $0081AC       ; Post the setup request with A low $71, hidden byte $93 and X=$50.
01:E0DB   8   8   JSL $01E31D       ; Set the arena flag and initialize the shared stage work area.
01:E0DF   8   8   RTS
```

### 01:E133

Close both columns, release all six restrictions and restore player VX.

```asm
; Source    M   X   Instruction       Interpretation
01:E133   8   8   JSR $E192         ; Use the stage-indexed closing strip.
01:E136   8   8   JSL $08DD02       ; Reset pending player state and release the hold.
01:E13A   8   8   STZ $1F25
01:E13D   8   8   STZ $1F26
01:E140   8   8   STZ $1F27         ; Clear $1F27 even on the path that left it unchanged during entry.
01:E143   8   8   STZ $1F28
01:E146   8   8   STZ $1F29
01:E149   8   8   STZ $1F2A         ; Last of six consecutive gate clears.
01:E14C   8   8   REP #$20
01:E14E  16   8   LDA $1C
01:E150  16   8   STA $09F2         ; Restore the saved player VX.
01:E153  16   8   LDA $05
01:E155  16   8   CLC
01:E156  16   8   ADC #$0400
01:E159  16   8   STA $05           ; Add 1024 to the current door X, already original X plus 16.
01:E15B  16   8   SEP #$20
01:E15D   8   8   STZ $1F45
01:E160   8   8   STZ $1F64
01:E163   8   8   STZ $1F35
01:E166   8   8   LDA #$04
01:E168   8   8   TRB $0A7D         ; Clear player flag bit 2.
01:E16B   8   8   LDA $0A
01:E16D   8   8   CMP #$07
01:E16F   8   8   BEQ $01:E176      ; Only $07 has stage-specific closing behavior.
01:E171   8   8   LDA #$0A
01:E173   8   8   STA $01           ; Default phase $0A reaches immediate post-call cleanup.
01:E175   8   8   RTS
```

### 01:E176

Select the two special normal-door exits.

```asm
; Source    M   X   Instruction       Interpretation
01:E176   8   8   LDA $1FAD
01:E179   8   8   CMP #$04
01:E17B   8   8   BEQ $01:E18C      ; Stage 4 takes the inactive phase.
01:E17D   8   8   CMP #$08
01:E17F   8   8   BNE $01:E171
01:E181   8   8   LDA $0B
01:E183   8   8   BPL $01:E171      ; Only a negative parameter in stage 8 writes the arena byte.
01:E185   8   8   LDA #$80
01:E187   8   8   STA $1F62         ; Write $80 to $1F62. Wheel Gator tests this sign bit.
01:E18A   8   8   BRA $01:E171      ; Then use the normal cleanup path.
```

### 01:E18C

Stage 4 keeps phase $0C.

```asm
; Source    M   X   Instruction       Interpretation
01:E18C   8   8   LDA #$0C
01:E18E   8   8   STA $01           ; The first door still faces a camera test after its large X shift. Parameter $87 skips it.
01:E190   8   8   RTS
```

### 01:E191

Inactive action.

```asm
; Source    M   X   Instruction       Interpretation
01:E191   8   8   RTS               ; Return to the outer postcondition without modifying this slot.
```

### 01:E306

Distinguish the stage 8 second door.

```asm
; Source    M   X   Instruction       Interpretation
01:E306   8   8   LDA $1FAD
01:E309   8   8   CMP #$08
01:E30B   8   8   BNE $01:E31A      ; Require stage 8.
01:E30D   8   8   LDA $0A
01:E30F   8   8   CMP #$07
01:E311   8   8   BNE $01:E31A      ; Require ID $07.
01:E313   8   8   LDA $0B
01:E315   8   8   BPL $01:E31A      ; Require parameter bit 7.
01:E317   8   8   LDA #$00          ; Return zero. Consumers use both A and Z.
01:E319   8   8   RTS
```

### 01:E31A

Default predicate result.

```asm
; Source    M   X   Instruction       Interpretation
01:E31A   8   8   LDA #$01          ; Return one for all other inputs.
01:E31C   8   8   RTS
```

### 01:E31D

Special initialization on completing the opening action.

```asm
; Source    M   X   Instruction       Interpretation
01:E31D   8   8   LDA #$01
01:E31F   8   8   STA $1F6A         ; Set $1F6A to one.
01:E322   8   8   REP #$10
01:E324   8  16   LDX #$007F
01:E327   8  16   STZ $6B00,X       ; Clear 128 bytes starting at $6B00.
01:E32A   8  16   DEX
01:E32B   8  16   BPL $01:E327      ; Loop from index 127 through zero.
01:E32D   8  16   SEP #$10
```

### 01:E33B

Publish arena setup after the intervening transfer.

```asm
; Source    M   X   Instruction       Interpretation
01:E33B   8   8   STZ $1F6D         ; Clear $1F6D and $1F6E.
01:E33E   8   8   STZ $1F6E
01:E341   8   8   INC $1F6C         ; Increment $1F6C rather than assigning a fixed value.
01:E344   8   8   RTL
```

### 01:E192

Close in row-major order.

```asm
; Source    M   X   Instruction       Interpretation
01:E192   8   8   REP #$20
01:E194  16   8   LDA #$E375        ; Normal closing base.
01:E197  16   8   LDX $0A
01:E199  16   8   CPX #$07
01:E19B  16   8   BEQ $01:E1A0
01:E19D  16   8   LDA #$E3BD        ; Alternative closing base.
01:E1A0  16   8   STA $0000
01:E1A3  16   8   LDA $1FAD
01:E1A6  16   8   AND #$00FF        ; Mask the stage to one byte.
01:E1A9  16   8   ASL A
01:E1AA  16   8   STA $27
01:E1AC  16   8   ASL A
01:E1AD  16   8   ADC $27           ; Compute six times the stage. ASL has cleared carry.
01:E1AF  16   8   CLC
01:E1B0  16   8   ADC $0000
01:E1B3  16   8   STA $27           ; Use three words per stage, sharing each across the two columns.
01:E1B5  16   8   LDA ($27)
01:E1B7  16   8   STA $0008
01:E1BA  16   8   LDA $1A
01:E1BC  16   8   STA $0000
01:E1BF  16   8   LDA $08
01:E1C1  16   8   SEC
01:E1C2  16   8   SBC #$0010        ; First row is at Y minus 16.
01:E1C5  16   8   STA $0002
01:E1C8  16   8   JSL $08CBCD       ; Write the world map word at saved X + 0, Y -16.
01:E1CC  16   8   JSL $00B69A       ; Submit the same cell for conditional update after the WRAM write.
01:E1D0  16   8   LDA $1A
01:E1D2  16   8   CLC
01:E1D3  16   8   ADC #$0010
01:E1D6  16   8   STA $0000
01:E1D9  16   8   JSL $08CBCD       ; Write the world map word at saved X + 16, Y -16.
01:E1DD  16   8   JSL $00B69A       ; Submit the same cell for conditional update after the WRAM write.
01:E1E1  16   8   INC $27
01:E1E3  16   8   INC $27
01:E1E5  16   8   LDA $1A
01:E1E7  16   8   STA $0000
01:E1EA  16   8   LDA $08
01:E1EC  16   8   STA $0002
01:E1EF  16   8   LDA ($27)         ; Second row at Y.
01:E1F1  16   8   STA $0008
01:E1F4  16   8   JSL $08CBCD       ; Write the world map word at saved X + 0, Y +0.
01:E1F8  16   8   JSL $00B69A       ; Submit the same cell for conditional update after the WRAM write.
01:E1FC  16   8   LDA $1A
01:E1FE  16   8   CLC
01:E1FF  16   8   ADC #$0010
01:E202  16   8   STA $0000
01:E205  16   8   JSL $08CBCD       ; Write the world map word at saved X + 16, Y +0.
01:E209  16   8   JSL $00B69A       ; Submit the same cell for conditional update after the WRAM write.
01:E20D  16   8   INC $27
01:E20F  16   8   INC $27
01:E211  16   8   LDA $1A
01:E213  16   8   STA $0000
01:E216  16   8   LDA $08
01:E218  16   8   CLC
01:E219  16   8   ADC #$0010
01:E21C  16   8   STA $0002
01:E21F  16   8   LDA ($27)         ; Third row at Y plus 16.
01:E221  16   8   STA $0008
01:E224  16   8   JSL $08CBCD       ; Write the world map word at saved X + 0, Y +16.
01:E228  16   8   JSL $00B69A       ; Submit the same cell for conditional update after the WRAM write.
01:E22C  16   8   LDA $1A
01:E22E  16   8   CLC
01:E22F  16   8   ADC #$0010
01:E232  16   8   STA $0000
01:E235  16   8   JSL $08CBCD       ; Write the world map word at saved X + 16, Y +16.
01:E239  16   8   JSL $00B69A       ; Submit the same cell for conditional update after the WRAM write.
01:E23D  16   8   SEP #$20
01:E23F   8   8   RTS
```

### 01:E240

Open in column-major order.

```asm
; Source    M   X   Instruction       Interpretation
01:E240   8   8   REP #$20
01:E242  16   8   LDA #$E405        ; Normal opening base.
01:E245  16   8   LDX $0A
01:E247  16   8   CPX #$07
01:E249  16   8   BEQ $01:E24E
01:E24B  16   8   LDA #$E519        ; Alternative base for the hunter door.
01:E24E  16   8   STA $0002
01:E251  16   8   LDA $0B
01:E253  16   8   AND #$007F        ; Mask to the low seven parameter bits.
01:E256  16   8   ASL A
01:E257  16   8   ASL A
01:E258  16   8   STA $0000
01:E25B  16   8   ASL A
01:E25C  16   8   ADC $0000         ; Add four times the selector to eight times it. The shifts of a seven-bit number leave carry clear.
01:E25F  16   8   CLC
01:E260  16   8   ADC $0002
01:E263  16   8   STA $27           ; Final address is the base plus 12 times the masked parameter.
01:E265  16   8   LDA ($27)         ; Read the first of six distinct words in column order.
01:E267  16   8   STA $0008
01:E26A  16   8   LDA $1A
01:E26C  16   8   STA $0000
01:E26F  16   8   LDA $08
01:E271  16   8   SEC
01:E272  16   8   SBC #$0010
01:E275  16   8   STA $0002
01:E278  16   8   JSL $08CBCD       ; Write the world map word at saved X + 0, Y -16.
01:E27C  16   8   JSL $00B69A       ; Submit the same cell for conditional update after the WRAM write.
01:E280  16   8   INC $27
01:E282  16   8   INC $27
01:E284  16   8   LDA ($27)
01:E286  16   8   STA $0008
01:E289  16   8   LDA $08
01:E28B  16   8   STA $0002
01:E28E  16   8   JSL $08CBCD       ; Write the world map word at saved X + 0, Y +0.
01:E292  16   8   JSL $00B69A       ; Submit the same cell for conditional update after the WRAM write.
01:E296  16   8   INC $27
01:E298  16   8   INC $27
01:E29A  16   8   LDA ($27)
01:E29C  16   8   STA $0008
01:E29F  16   8   LDA $08
01:E2A1  16   8   CLC
01:E2A2  16   8   ADC #$0010
01:E2A5  16   8   STA $0002
01:E2A8  16   8   JSL $08CBCD       ; Write the world map word at saved X + 0, Y +16.
01:E2AC  16   8   JSL $00B69A       ; Submit the same cell for conditional update after the WRAM write.
01:E2B0  16   8   INC $27
01:E2B2  16   8   INC $27
01:E2B4  16   8   LDA ($27)
01:E2B6  16   8   STA $0008
01:E2B9  16   8   LDA $1A
01:E2BB  16   8   CLC
01:E2BC  16   8   ADC #$0010        ; Second column at saved X plus 16.
01:E2BF  16   8   STA $0000
01:E2C2  16   8   LDA $08
01:E2C4  16   8   SEC
01:E2C5  16   8   SBC #$0010
01:E2C8  16   8   STA $0002
01:E2CB  16   8   JSL $08CBCD       ; Write the world map word at saved X + 16, Y -16.
01:E2CF  16   8   JSL $00B69A       ; Submit the same cell for conditional update after the WRAM write.
01:E2D3  16   8   INC $27
01:E2D5  16   8   INC $27
01:E2D7  16   8   LDA ($27)
01:E2D9  16   8   STA $0008
01:E2DC  16   8   LDA $08
01:E2DE  16   8   STA $0002
01:E2E1  16   8   JSL $08CBCD       ; Write the world map word at saved X + 16, Y +0.
01:E2E5  16   8   JSL $00B69A       ; Submit the same cell for conditional update after the WRAM write.
01:E2E9  16   8   INC $27
01:E2EB  16   8   INC $27
01:E2ED  16   8   LDA ($27)
01:E2EF  16   8   STA $0008
01:E2F2  16   8   LDA $08
01:E2F4  16   8   CLC
01:E2F5  16   8   ADC #$0010
01:E2F8  16   8   STA $0002
01:E2FB  16   8   JSL $08CBCD       ; Write the world map word at saved X + 16, Y +16.
01:E2FF  16   8   JSL $00B69A       ; Submit the same cell for conditional update after the WRAM write.
01:E303  16   8   SEP #$20
01:E305   8   8   RTS
```

### 08:DEE9

Clear the current type 0 pool before reactivating this door.

```asm
; Source    M   X   Instruction       Interpretation
08:DEE9   8   8   REP #$30
08:DEEB  16  16   LDX #$1518        ; Start at $1518.
08:DEEE  16  16   STZ $0000,X       ; Activity and phase are zeroed together.
08:DEF1  16  16   STZ $0002,X       ; Clear the next word.
08:DEF4  16  16   STZ $000E,X       ; Also clear the admission and sequence flags.
08:DEF7  16  16   TXA
08:DEF8  16  16   CLC
08:DEF9  16  16   ADC #$0030        ; Advance by $30 without touching original position, saved velocity, ID or parameter.
08:DEFC  16  16   TAX
08:DEFD  16  16   CMP #$1818
08:DF00  16  16   BCC $08:DEEE      ; Stop at $1818.
08:DF02  16  16   SEP #$30          ; Return M8/X8.
08:DF04   8   8   RTL
```

### 08:CBCD

Entry for all six world-map cells.

```asm
; Source    M   X   Instruction       Interpretation
08:CBCD  16   8   JSR $CBD1         ; Use a status-preserving near routine.
08:CBD0  16   8   RTL
```

### 08:CBD1

Translate the scratch coordinates and commit a single map word.

```asm
; Source    M   X   Instruction       Interpretation
08:CBD1  16   8   PHP
08:CBD2  16   8   PHD
08:CBD3  16   8   REP #$30
08:CBD5  16  16   LDA #$0000
08:CBD8  16  16   TCD               ; D zero selects absolute scratch rather than the door structure.
08:CBD9  16  16   JSR $CC3C         ; Compute indexed world-map offset from X and Y.
08:CBDC  16  16   LDA $08
08:CBDE  16  16   STA $7E2800,X     ; Write one word from $0008 at $7E:2800 plus X.
08:CBE2  16  16   PLD
08:CBE3  16  16   PLP               ; Restore the incoming M16/X8 mode.
```

### 08:CBE4

Return to the long-call wrapper.

```asm
; Source    M   X   Instruction       Interpretation
08:CBE4  16   8   RTS               ; The caller keeps A wide while advancing the door table pointer.
```

### 00:D9E3

Transfer path with fixed positive player VX.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E3   8   8   PHP
00:D9E4   8   8   REP #$21          ; Widen A and clear carry.
00:D9E6  16   8   LDA $04
00:D9E8  16   8   ADC $1A           ; Add the velocity to the low word of the player position.
00:D9EA  16   8   STA $04
00:D9EC  16   8   SEP #$20
00:D9EE   8   8   BIT $1B
00:D9F0   8   8   BMI $00:D9FA      ; Negative speed uses an alternate high-byte adjustment.
00:D9F2   8   8   LDA $06
00:D9F4   8   8   ADC #$00          ; Add the carry to X high without sign extension for the positive crossing speed.
00:D9F6   8   8   STA $06
00:D9F8   8   8   PLP               ; Restore the caller's status.
```

### 00:D9F9

Return to the door after the positive integration.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F9   8   8   RTL               ; Camera equality is tested only after this movement.
```

### 03:B67E

Consumer of the stage 8 completion bit.

```asm
; Source    M   X   Instruction       Interpretation
03:B67E   8   8   JSL $08E2DF       ; Wheel Gator first checks the rematch stage.
03:B682   8   8   BEQ $03:B691      ; Stage $0C can bypass this wait.
03:B684   8   8   BIT $1F62         ; Read bit 7 of $1F62, written by the final normal door.
03:B687   8   8   BPL $03:B6BA      ; A clear sign bit keeps the normal-stage encounter waiting.
```

## Sources

- `docs/levels/native-boss-doors.md`
- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `MegaEDXCore/Research/mmx2-wheel-gator.json`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/08.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/09.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/10.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`
- `tools/parity/test_x2_gator_wave.py`

## Open questions

- The stage 08 checkpoint-three CPU test adds a normal ID $07/$8F pass. Other variants, alternate slot orders and live video timing still need traces. Use test_x2_gator_wave.py with X2 USA, the decoded foreground, seed $634B and HP 16. The first $D2=4 pass is t0. Hold Right only on 20..97 inclusive until the door opens. Leave input neutral until the shoulder tests on 680. The task model supplies video consumption, NTSC status, idle coprocessor status and blank presentation output. It retains the CPU's own $6B00..$6B7F writes. No player, camera, actor or ring values are replaced during play.
- The normal ID $07 path reads $1FDD. This review does not identify its producer or establish how often bit 7 is set. The ID $11 stage match is conditional on progression.
- The raw phase $0A table entry tail-jumps to a long-return helper despite the indexed JSR. The ordinary paths select $0A during another phase and the outer branch cleans up before another dispatch. No independent preloaded $0A entry is established.
- The stage 4 $87 exception can persist in phase $0C. Subsequent pool sweeps or scene changes could remove it. Its lifetime and the consequences of the regional status branch remain unmeasured.
- Only the standard X2 ID $07 has a dedicated boss_door case in the inspected exporter switch. No general conclusion about other import routes or independent scripted replacements follows from that switch.
- At t97 the player reaches (3814,1391) with $1FDD=0. $1F25 stays one until release while $1F27 stays zero, so the placed arena and body can run during crossing. At 149 $01:E0BD..E0C6 lock both X limits to 3840 and the door posts $00:9371 before $01:E31D. $01:E0EF tests equality on 150..267. The camera reaches 3840 at the end of 266 and the close command follows on 267. On 349 $01:E133 restores the foreground, $01:E185 loads $80 and $01:E187 writes it to $1F62. $05:8639 then corrects the player before $03:B691 admits the body in that same pass. See x2-wheel-gator for the resulting Y difference and x2-shared-0081bd for the display task.
