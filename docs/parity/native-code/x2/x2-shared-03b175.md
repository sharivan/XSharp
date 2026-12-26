# X2 — Morph Moth roof pairs, shared explosion slots and adult scheduling

Entry `$03:B175` at file offset `$01B175` in the unheadered image. X2 USA type 3 ID $3B with D at the cocoon, DBR=$06, M8, X8 and binary arithmetic on dispatch. This fills the command body between the two existing $03:B16C and $03:B218 excerpts. On each expiry the cocoon edits two vertical cells on the left, requests a small explosion, edits two cells on the right and requests another. The separate $23 command follows both attempts. On the eighth pair two shell requests enter the same pool. Later the $4B adult is a separate actor. The tests extend the existing split and loader traces through the first regular adult setup.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $3B | $1F | 1 | Coordinate row byte offset zero or eight. Any nonzero offset chooses the later command rows. | `03:B177`, `03:B1A1`, `03:B1D1`, `03:B1EA` |
| Type 3 ID $3B | $34 | 1 | Roof delay in body visits. | `03:B16C`, `03:B173` |
| Type 3 ID $3B | $36 | 1 | Zero-based pair number. | `03:B189`, `03:B19F`, `03:B1E8`, `03:B21E`, `03:B221` |
| Type 3 ID $3B | $38 | 2 | Pair number times sixteen, used on both sides. | `03:B192`, `03:B198`, `03:B1DB` |
| Low WRAM | $0000 | 2 | Left X temporary and later explosion X. | `03:B180`, `03:B194`, `03:B1B6`, `03:B1FF` |
| Low WRAM | $0002 | 2 | Explosion Y. | `03:B1C0`, `03:B209` |
| Low WRAM | $0004 | 2 | Explosion group and parameter, little endian. | `03:B1C6`, `03:B20F` |
| Low WRAM | $002C | 2 | Map command X coordinate. | `03:B19A`, `03:B1B3`, `03:B1DD`, `03:B1FC` |
| Low WRAM | $002E | 2 | Map command Y coordinate. | `03:B186`, `03:B1B9`, `03:B1E3`, `03:B202` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:B1AE` | `11 A8 2A` | encoded | `2A:A811` | `03:B1AD` | Execute the room-local command and update both foreground cells. |
| `03:B1CC` | `BE E0 08` | encoded | `08:E0BE` | `03:B1CB` | Attempt an ID $02 small effect after the left edit. |
| `03:B1F7` | `11 A8 2A` | encoded | `2A:A811` | `03:B1F6` | Update the two right cells even if the left allocation failed. |
| `03:B215` | `BE E0 08` | encoded | `08:E0BE` | `03:B214` | Attempt the second small effect before the shared command. |
| `03:B21B` | `1E 85 00` | encoded | `00:851E` | `03:B21A` | Queue command $23 regardless of effect allocation. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D380` | `035380` | `03:B17D`, `03:B183`, `03:B1D7`, `03:B1E0` | 2 | 8 | 2 + 2 + 2 + 2 | 16 | Two room origins as words for left X, left Y, right X and right Y. |
| `06:D360` | `035360` | `03:B1AA` | 8 | 1 | 1 | 8 | Left map command selectors, stage one. |
| `06:D370` | `035370` | `03:B1AA` | 8 | 1 | 1 | 8 | Operand `06:D360`, first byte index 16. Left map command selectors, rematch. |
| `06:D368` | `035368` | `03:B1F3` | 8 | 1 | 1 | 8 | Right map command selectors, stage one. |
| `06:D378` | `035378` | `03:B1F3` | 8 | 1 | 1 | 8 | Operand `06:D368`, first byte index 16. Right map command selectors, rematch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:B16C

Existing countdown and idle return.

```asm
; Source    M   X   Instruction       Interpretation
03:B16C   8   8   DEC $34           ; Delay starts at one and later reloads to four.
03:B16E   8   8   BEQ $03:B171      ; Only expiry issues the pair.
03:B170   8   8   RTS
```

### 03:B171

Left half of a roof pair and its own explosion.

```asm
; Source    M   X   Instruction       Interpretation
03:B171   8   8   LDA #$04
03:B173   8   8   STA $34           ; Reload four before any map or allocation attempt.
03:B175   8   8   REP #$20
03:B177  16   8   LDA $1F
03:B179  16   8   AND #$00FF        ; Mask the stage-dependent byte offset from +$1F.
03:B17C  16   8   TAX
03:B17D  16   8   LDA $D380,X       ; Read the first left sample X for this room.
03:B180  16   8   STA $0000
03:B183  16   8   LDA $D382,X       ; Read the left top-cell Y.
03:B186  16   8   STA $002E
03:B189  16   8   LDA $36
03:B18B  16   8   AND #$00FF        ; Mask the current pair number.
03:B18E  16   8   ASL A
03:B18F  16   8   ASL A
03:B190  16   8   ASL A
03:B191  16   8   ASL A
03:B192  16   8   STA $38           ; Four shifts form a distance increment of sixteen pixels per pair.
03:B194  16   8   LDA $0000
03:B197  16   8   SEC
03:B198  16   8   SBC $38           ; Subtract that distance for the left half.
03:B19A  16   8   STA $002C         ; Set the X sample for the foreground command.
03:B19D  16   8   SEP #$20
03:B19F   8   8   LDX $36           ; Reload the pair number as a byte index.
03:B1A1   8   8   LDA $1F
03:B1A3   8   8   BEQ $03:B1AA
03:B1A5   8   8   TXA
03:B1A6   8   8   CLC
03:B1A7   8   8   ADC #$10          ; The rematch adds sixteen to the selector index.
03:B1A9   8   8   TAX
03:B1AA   8   8   LDA $D360,X       ; Read the left map command byte.
03:B1AD   8   8   JSL $2AA811       ; Execute the room-local command and update both foreground cells.
03:B1B1   8   8   REP #$20
03:B1B3  16   8   LDA $002C
03:B1B6  16   8   STA $0000
03:B1B9  16   8   LDA $002E
03:B1BC  16   8   CLC
03:B1BD  16   8   ADC #$0010        ; Add sixteen pixels to target the lower cell.
03:B1C0  16   8   STA $0002
03:B1C3  16   8   LDA #$0508
03:B1C6  16   8   STA $0004         ; Prepare group eight and parameter five.
03:B1C9  16   8   SEP #$20
03:B1CB   8   8   JSL $08E0BE       ; Attempt an ID $02 small effect after the left edit.
```

### 03:B1CF

Right half recomputes coordinates before its own request.

```asm
; Source    M   X   Instruction       Interpretation
03:B1CF   8   8   REP #$20
03:B1D1  16   8   LDA $1F
03:B1D3  16   8   AND #$00FF        ; Select the original or rematch coordinate row.
03:B1D6  16   8   TAX
03:B1D7  16   8   LDA $D384,X       ; Read the initial right sample X.
03:B1DA  16   8   CLC
03:B1DB  16   8   ADC $38           ; Add the saved distance for the opposite direction.
03:B1DD  16   8   STA $002C
03:B1E0  16   8   LDA $D386,X       ; Read the right top-cell Y.
03:B1E3  16   8   STA $002E
03:B1E6  16   8   SEP #$20
03:B1E8   8   8   LDX $36           ; Select the same pair number.
03:B1EA   8   8   LDA $1F
03:B1EC   8   8   BEQ $03:B1F3
03:B1EE   8   8   TXA
03:B1EF   8   8   CLC
03:B1F0   8   8   ADC #$10          ; The rematch again adds sixteen.
03:B1F2   8   8   TAX
03:B1F3   8   8   LDA $D368,X       ; Read from the right command column.
03:B1F6   8   8   JSL $2AA811       ; Update the two right cells even if the left allocation failed.
03:B1FA   8   8   REP #$20
03:B1FC  16   8   LDA $002C         ; Prepare right explosion X.
03:B1FF  16   8   STA $0000
03:B202  16   8   LDA $002E
03:B205  16   8   CLC
03:B206  16   8   ADC #$0010        ; Advance sixteen to the lower cell.
03:B209  16   8   STA $0002
03:B20C  16   8   LDA #$0508
03:B20F  16   8   STA $0004         ; Prepare the same group and parameter.
03:B212  16   8   SEP #$20
03:B214   8   8   JSL $08E0BE       ; Attempt the second small effect before the shared command.
```

### 03:B218

Existing command and final-pair test.

```asm
; Source    M   X   Instruction       Interpretation
03:B218   8   8   LDA #$23
03:B21A   8   8   JSL $00851E       ; Queue command $23 regardless of effect allocation.
03:B21E   8   8   LDA $36
03:B220   8   8   INC A
03:B221   8   8   STA $36           ; Advance the pair count once for both halves.
03:B223   8   8   CMP #$08
03:B225   8   8   BCS $03:B228      ; The eighth pair proceeds immediately to the shell requests.
03:B227   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-morph-moth.md`
- `docs/parity/native-code/x2/x2-shared-03b364.md`
- `docs/parity/native-code/x2/x2-shared-03b4ac.md`
- `docs/parity/native-code/x2/x2-shared-03b650.md`
- `XSharp.Bosses.X2/MorphMoth.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothControl.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothThread.cs`
- `XSharp.Tests/X2MorphMothControlTests.cs`
- `tools/parity/test_x2_bank01_pickups.py`
- `docs/parity/native-code/x2/x2-actor-4b.md`
- `docs/parity/native-code/x2/x2-event-15.md`
- `docs/parity/native-code/x2/x2-pool-f653-02.md`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Bosses.X2/MorphMothShot.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothTerrain.cs`
- `XSharp.Tests/X2MorphMothTerrainTests.cs`
- `XSharp/Engine/World/Layout.cs`
- `XSharp/Engine/World/LayoutMapChanges.cs`
- `XSharp/Engine/World/Scene.cs`
- `tools/parity/test_x2_bank03_moth.py`

## Open questions

- roof_samples runs stages 1 and 12 with their original foregrounds and camera at the room top left. Count the first roof pair as visit 1. Other pairs occur on 5,9,13,17,21,25,29. The center X and top-cell Y are (5248,1800) or (1152,1288). Both sides move out by 8 + 16 × pair index. The last four map IDs are $285,$2AF,$161,$162 or $10D,$10E,$0EF,$10F. Each side requests ID $02, parameter five, group eight at the lower cell center. With zero or one free slot at the first pair both map edits and the command survive the failed requests.
- Start with all forty small slots free. Run $00:D008 after each of the first 28 roof visits with queue cursors reset. In both rooms the first two pairs retire at 23 and 27. The last two pairs reuse those addresses. Before scanning on visit 29, twelve explosions occupy $1818 through $1978. The two $37 parameter-two shell pieces then take $1998 and $19B8 with signed horizontal words −128 and +128. Other actors or a restricted scan can change these slots.
- MorphMothTerrain.OpenRoofPair has the same map writes for both rooms. MorphMoth.Handle forwards RoofPair to the thread and layout. Neither MorphMothThread.Handle nor the Layout.SetMapLocal path requests the two explosions. MorphMothShot.Launch reserves small slots for SplitShell. The difference is already present after the first pair in the ordinary room. Module.cs explicitly excludes the stage 12 placement pending teleporter admission, so the rematch comparison concerns the controller alone.
- In a separate type-three scan at split expiry, a retired destination seeded with +$04=$99 and +$07=$BB retains these fractions through both the integer transfer and adult setup. The old cocoon still calls $03:B364, $08:C673 and $00:D859. A replacement at $0D58 after $0D18 requests the loader on the same scan. Reversing those addresses delays the request one scan. $1F1F still points to the old slot while $0040 blocks $29:8854. On release the adult takes the pointer, creates wing $10/$21 and sets the room limits. The retained fractions are a slot-history control. Their frequency in play remains open.
- The loader test starts the real $00:AD18 request with index 15 or 1. It runs the scheduler, both $00:B25E tasks and the upload planner until $00:ADC6. At each scheduler poll the fixture supplies $09CE=1 and drains $A4 and $1F38. With no mid-decode interruption there are twelve polls in either room, with two source IDs $4B and $73. This is a controlled task count. It does not establish elapsed display frames, NMI timing or hardware output. MorphMothControl clears position fractions and MorphMoth.OnThink does not feed the native busy flag to Inputs.Loading.
