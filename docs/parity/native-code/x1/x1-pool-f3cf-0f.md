# X1 — Road Attacker fragments, allocation and alternating retirement

No type 1 ID $0F appears in the default X1 stage tuples. The Road Attacker controller in the enemy pool allocates these effects on transitions from vehicle phase 2 to 4, 4 to 6 and 6 to 8. It selects a group using the old phase and then advances, while RoadAttackerDebris.Group uses the resulting phase. All three reverse allocation sequences and all 19 nine-byte launch descriptors matched the managed definitions in a static comparison. The alternating display rule also gates retirement. test_x1_effect_tables executes all three dispatches at $81:DB56 with full and short capacities. The lists at $86:C8F5..C90C (file $0348F5..03490C) select 19 distinct descriptors at $86:DC76..DD20 (file $035C76..035D20). At $81:F36E Y is a short byte displacement of nine times the ordinal, bounded by $A2. REP widens Y for the four word reads, then SEP narrows it for the first byte. Separate receipts preserve those widths. Both paths read exactly the same records. The mirrored route uses $81:F37C, $81:F389, $81:F392 and $81:F39B and negates the two horizontal fields. The fixture moves the parent after allocation. Each child uses that later integer position via +$0C and keeps both seeded fractions. No launch visit submits a pose. Moving, opposite-parity pieces use $0B9C and the offscreen cohort disappears over two visits.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small effect, 32-byte slot | +$00 | 1 | Status 1 is set on creation. The restricted pass tests the sign bit before deciding whether to run the controller. | `81:DB6B`, `81:DB9D`, `81:DBCF`, `80:D363`, `80:D388`, `80:D38C` |
| Small effect, 32-byte slot | +$01 | 1 | Zero initializes. The first dispatch increments the phase and every nonzero phase runs motion. | `81:F35E`, `81:F360`, `81:F365` |
| Small effect, 32-byte slot | +$04 | 3 | World X with low fractional byte and integer word at +5. Initialization writes only that word. | `81:F387`, `81:F3A9`, `81:F3D3` |
| Small effect, 32-byte slot | +$07 | 3 | World Y with low fractional byte and integer word at +8. The vertical offset does not mirror. | `81:F390`, `81:F3B2`, `81:F3D3` |
| Small effect, 32-byte slot | +$0A | 1 | Small-effect directory ID $0F, independent of ID values in other slot families. | `81:DB70`, `81:DBA2`, `81:DBD4`, `80:D36B`, `80:D392` |
| Small effect, 32-byte slot | +$0B | 1 | Piece ordinal, used for both the nine-byte descriptor and tick parity. All three emitted lists use values in 0 through 18. | `81:DB76`, `81:DBA8`, `81:DBDA`, `81:F367`, `81:F36D`, `81:F3DE` |
| Small effect, 32-byte slot | +$0C | 2 | Parent direct-page address in low WRAM. Consulted only on initialization, without checking slot identity again. | `81:DB86`, `81:DBB8`, `81:DBEA`, `81:F372` |
| Small effect, 32-byte slot | +$0E | 1 | Presentation flag. A parity skip bypasses both visibility and retirement. The next eligible submitted update decides the lifetime. | `80:D369`, `82:80D6`, `82:80DD`, `81:F3E7`, `81:F3E9` |
| Small effect, 32-byte slot | +$11 | 1 | Vehicle flags copied on allocation. Bit 6 negates the X displacement and velocity for the mirrored launch. | `81:DB7B`, `81:DBAD`, `81:DBDF`, `81:F374`, `81:F376` |
| Small effect, 32-byte slot | +$12 | 1 | Presentation group index, cleared before the first animation setup. | `81:F3CA`, `82:80E1` |
| Small effect, 32-byte slot | +$16 | 1 | Local animation family selector $1F. The per-piece selection is passed separately in A. | `81:F3C2`, `81:F3CC`, `81:F3CF` |
| Small effect, 32-byte slot | +$18 | 1 | Placement byte copied from the parent. | `81:DB80`, `81:DBB2`, `81:DBE4` |
| Small effect, 32-byte slot | +$1A | 2 | Signed X speed in units of 1/256 pixel per update. | `81:F399`, `81:F3B7`, `81:F3D3` |
| Small effect, 32-byte slot | +$1C | 2 | Signed upward speed in 1/256 pixel units. Positive values move toward smaller Y. | `81:F39E`, `81:F3BC`, `82:81F1`, `82:81F7` |
| Small effect, 32-byte slot | +$1E | 1 | Gravity of 64 in 1/256 pixel units, applied before position integration. | `81:F3C6`, `82:81EC`, `82:81EE` |
| Road Attacker, 64-byte enemy slot | +$01 | 1 | Incoming phase used for group selection. Only afterward is it incremented twice and the subordinate state reset. | `81:D545`, `81:DB49`, `81:DB4B`, `81:DB56` |
| Road Attacker, 64-byte enemy slot | +$27 | 1 | Lower seven bits hold remaining HP. A nonzero result suppresses groups even if bit 7 is set. | `81:DB3A`, `81:DB3C`, `81:DB3E`, `81:D835`, `81:D9AC` |
| Road Attacker, 64-byte enemy slot | +$31 | 1 | Last response flag copied at the end of a damage transition. | `81:DB51`, `81:DB53` |
| Road Attacker, 64-byte enemy slot | +$32 | 1 | Saved flag gating the linked retirement callback on the sign-set subtype path. | `81:DB53`, `81:DA78`, `81:DA7A` |
| Road Attacker, 64-byte enemy slot | +$33 | 2 | Raw link to a related slot. Nonzero byte at linked +$2C holds the vehicle countdown at $FF. | `81:D822`, `81:D824`, `81:D999`, `81:D99B` |
| Bank $86 ordinal groups | $C8F5, $C8FB and $C901 | 1 | Three groups of 6, 6 and 12 byte ordinals. Y counts backward from 5, 5 and 11 respectively. On a partial allocation the earlier attempts in this reverse ordering survive. | `81:DB73`, `81:DBA5`, `81:DBD7`, `81:DB8B`, `81:DBBD`, `81:DBEF` |
| Bank $86 descriptor | $DC76 + 9 * ordinal | 1 | Leading selector. The 19 referenced records end at $DD20 inclusive. The code does not validate arbitrary larger ordinals. | `81:F36D`, `81:F36F`, `81:F3CC` |
| Bank $86 descriptor | +$01 | 2 | Signed integer X displacement from the parent. | `81:F37C`, `81:F384`, `81:F3A2`, `81:F3A6` |
| Bank $86 descriptor | +$03 | 2 | Signed integer Y displacement from the parent. | `81:F389`, `81:F38D`, `81:F3AB`, `81:F3AF` |
| Bank $86 descriptor | +$05 | 2 | Signed fixed-point X velocity before optional negation. | `81:F392`, `81:F395`, `81:F3B4` |
| Bank $86 descriptor | +$07 | 2 | Signed fixed-point initial upward velocity. | `81:F39B`, `81:F3B9` |
| Low WRAM | $0B9C | 1 | The low simulation-clock bit selects the opposite parity of piece ordinal for submission and retirement. | `81:F3DB`, `81:F3DE`, `81:F3E0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3ED` | `A2 F4` | `80` | `80:F4A2` | `80:D36F` | Word for small effect $0F, read by both normal and restricted dispatch. |
| `80:F915` | `1C FA` | `80` | `80:FA1C` | `80:D55A` | Enemy $11 resolves to the vehicle bridge. It is independent of the effect directory. |
| `81:D5C3` | `E1 D6` | `81` | `81:D6E1` | `81:D547` | Old phase 2 routes through the primary driving states. |
| `81:D5C5` | `05 D8` | `81` | `81:D805` | `81:D547` | Old phase 4 handles the first shell state. |
| `81:D5C7` | `92 D9` | `81` | `81:D992` | `81:D547` | Old phase 6 handles the second shell state. |
| `81:DB5D` | `63 DB` | `81` | `81:DB63` | `81:DB5A` | Offset $00 uses six entries before phase 4. |
| `81:DB5F` | `95 DB` | `81` | `81:DB95` | `81:DB5A` | Offset $02 uses six entries before phase 6. |
| `81:DB61` | `C7 DB` | `81` | `81:DBC7` | `81:DB5A` | Offset $04 uses twelve entries before phase 8. |
| `81:D6EB` | `F3 D6` | `81` | `81:D6F3` | `81:D6E3` | Driving substate zero reaches the same HP gate on airborne and landing updates. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Call presentation only. This route does not advance a debris trajectory or run its parity check. |
| `80:F4A3` | `5E F3 81` | encoded | `81:F35E` | `80:F4A2` | Call the bank $81 handler with byte registers. The slot remains in D. |
| `80:FA1D` | `41 D5 81` | encoded | `81:D541` | `80:FA1C` | Vehicle state dispatch is in bank $81. |
| `81:D6E7` | `03 9B 84` | encoded | `84:9B03` | `81:D6E6` | Continue with the player-contact service after the selected handler. |
| `81:D700` | `E8 81 82` | encoded | `82:81E8` | `81:D6FF` | Advance vehicle motion. |
| `81:D704` | `BE 91 84` | encoded | `84:91BE` | `81:D703` | Resolve terrain before checking HP. |
| `81:D735` | `EA 8E 84` | encoded | `84:8EEA` | `81:D734` | Advance vehicle animation. |
| `81:D739` | `3A DB` | `81` | `81:DB3A` | `81:D738` | Check the remaining HP before returning. |
| `81:D814` | `03 9B 84` | encoded | `84:9B03` | `81:D813` | Run player contact. |
| `81:D838` | `3A DB` | `81` | `81:DB3A` | `81:D837` | Tail-call the shared HP test. |
| `81:D9AF` | `3A DB` | `81` | `81:DB3A` | `81:D9AE` | Check whether to allocate the last group. |
| `81:DA75` | `98 83 82` | encoded | `82:8398` | `81:DA74` | The sign-set vehicle subtype path releases its slot without rearming a placement. |
| `81:DB43` | `A2 88 80` | encoded | `80:88A2` | `81:DB42` | Submit the shared command before requesting fragments. |
| `81:DB47` | `56 DB` | `81` | `81:DB56` | `81:DB46` | Use the old phase to choose a list. Exhaustion does not cancel the transition. |
| `81:DB66` | `D3 82 82` | encoded | `82:82D3` | `81:DB65` | Allocate one small-effect slot. First call enters with byte indexes, repeated calls with word indexes. REP in the allocator selects words on both paths. |
| `81:DB91` | `AB A4 84` | encoded | `84:A4AB` | `81:DB90` | This call follows both the normal loop exit and pool failure. |
| `81:DB98` | `D3 82 82` | encoded | `82:82D3` | `81:DB97` | Allocate one small-effect slot. First call enters with byte indexes, repeated calls with word indexes. REP in the allocator selects words on both paths. |
| `81:DBC3` | `AB A4 84` | encoded | `84:A4AB` | `81:DBC2` | This call follows both the normal loop exit and pool failure. |
| `81:DBCA` | `D3 82 82` | encoded | `82:82D3` | `81:DBC9` | Allocate one small-effect slot. First call enters with byte indexes, repeated calls with word indexes. REP in the allocator selects words on both paths. |
| `81:F363` | `D3 F3` | `81` | `81:F3D3` | `81:F362` | Any nonzero phase jumps directly to movement. |
| `81:F3D0` | `07 8F 84` | encoded | `84:8F07` | `81:F3CF` | Tail-call initialization. No motion, presentation or lifetime test occurs in this dispatch. |
| `81:F3D4` | `E8 81 82` | encoded | `82:81E8` | `81:F3D3` | Subtract gravity from upward speed before translating X and Y. |
| `81:F3D8` | `EA 8E 84` | encoded | `84:8EEA` | `81:F3D7` | Advance the animation even on parity-skipped updates. |
| `81:F3E4` | `B4 80 82` | encoded | `82:80B4` | `81:F3E3` | Different parity calls the current-scroll presentation helper. |
| `81:F3EC` | `98 83 82` | encoded | `82:8398` | `81:F3EB` | Zero releases this slot without treating the vehicle pointer as a placement link. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C8F5` | `0348F5` | `81:DB73` | 6 | 1 | 1 | 6 | First six-piece selection, traversed from index five down to zero. |
| `86:C8FB` | `0348FB` | `81:DBA5` | 6 | 1 | 1 | 6 | Second six-piece selection, also descending. |
| `86:C901` | `034901` | `81:DBD7` | 12 | 1 | 1 | 12 | Twelve-piece selection, descending from eleven. |
| `86:DC76` | `035C76` | `81:F3CC` | 1 | 1 | 1 | 1 | Piece 0 sequence selector. SEP restores short Y for this byte. |
| `86:DC77` | `035C77` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Piece 0 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DC7F` | `035C7F` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 9. Piece 1 sequence selector. SEP restores short Y for this byte. |
| `86:DC80` | `035C80` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 9. Piece 1 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DC88` | `035C88` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 18. Piece 2 sequence selector. SEP restores short Y for this byte. |
| `86:DC89` | `035C89` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 18. Piece 2 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DC91` | `035C91` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 27. Piece 3 sequence selector. SEP restores short Y for this byte. |
| `86:DC92` | `035C92` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 27. Piece 3 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DC9A` | `035C9A` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 36. Piece 4 sequence selector. SEP restores short Y for this byte. |
| `86:DC9B` | `035C9B` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 36. Piece 4 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DCA3` | `035CA3` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 45. Piece 5 sequence selector. SEP restores short Y for this byte. |
| `86:DCA4` | `035CA4` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 45. Piece 5 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DCAC` | `035CAC` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 54. Piece 6 sequence selector. SEP restores short Y for this byte. |
| `86:DCAD` | `035CAD` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 54. Piece 6 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DCB5` | `035CB5` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 63. Piece 7 sequence selector. SEP restores short Y for this byte. |
| `86:DCB6` | `035CB6` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 63. Piece 7 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DCBE` | `035CBE` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 72. Piece 8 sequence selector. SEP restores short Y for this byte. |
| `86:DCBF` | `035CBF` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 72. Piece 8 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DCC7` | `035CC7` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 81. Piece 9 sequence selector. SEP restores short Y for this byte. |
| `86:DCC8` | `035CC8` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 81. Piece 9 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DCD0` | `035CD0` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 90. Piece 10 sequence selector. SEP restores short Y for this byte. |
| `86:DCD1` | `035CD1` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 90. Piece 10 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DCD9` | `035CD9` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 99. Piece 11 sequence selector. SEP restores short Y for this byte. |
| `86:DCDA` | `035CDA` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 99. Piece 11 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DCE2` | `035CE2` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 108. Piece 12 sequence selector. SEP restores short Y for this byte. |
| `86:DCE3` | `035CE3` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 108. Piece 12 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DCEB` | `035CEB` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 117. Piece 13 sequence selector. SEP restores short Y for this byte. |
| `86:DCEC` | `035CEC` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 117. Piece 13 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DCF4` | `035CF4` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 126. Piece 14 sequence selector. SEP restores short Y for this byte. |
| `86:DCF5` | `035CF5` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 126. Piece 14 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DCFD` | `035CFD` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 135. Piece 15 sequence selector. SEP restores short Y for this byte. |
| `86:DCFE` | `035CFE` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 135. Piece 15 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DD06` | `035D06` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 144. Piece 16 sequence selector. SEP restores short Y for this byte. |
| `86:DD07` | `035D07` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 144. Piece 16 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DD0F` | `035D0F` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 153. Piece 17 sequence selector. SEP restores short Y for this byte. |
| `86:DD10` | `035D10` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 153. Piece 17 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |
| `86:DD18` | `035D18` | `81:F3CC` | 1 | 1 | 1 | 1 | Operand `86:DC76`, first byte index 162. Piece 18 sequence selector. SEP restores short Y for this byte. |
| `86:DD19` | `035D19` | `81:F3A2`, `81:F3AB`, `81:F3B4`, `81:F3B9` | 1 | 8 | 2 + 2 + 2 + 2 | 8 | Operand `86:DC77`, first byte index 162. Piece 18 integer origin offsets and 8.8 velocities on the unmirrored branch, with M16 and Y16. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Walk normal small-effect slots in address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20          ; Incoming widths are immaterial. REP selects word A and SEP selects byte registers before dispatch.
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; D starts at $1928 for the first slot.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; A zero status skips the slot.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of the prior submission flag before this update.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the local ID to a two-byte directory displacement.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Call the bank $80 bridge through $F3CF.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Step by $20 bytes with carry cleared.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Thirty-one records span $1928 through $1CE8.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Restricted pass through the same directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Use the same direct-page bases and stride as the normal loop.
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip an empty record.
80:D38C   8   8   BPL $80:D39B      ; Only negative status enters the controller. A newly allocated status 1 follows the presentation-only test.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear the previous submission bit before calling the controller.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Index the same word directory at twice the ID.
80:D399   8   8   BRA $80:D3A3      ; Go directly to the next slot.
```

### 80:D39B

Resubmit without advancing an ordinary slot during the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip if the saved bit 7 is clear.
80:D39F   8   8   JSL $8280B4       ; Call presentation only. This route does not advance a debris trajectory or run its parity check.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Visit the next effect record until $1D08.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:D556

Locate the parent in the separate enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Enemy pass uses a different direct page, $0E68 plus $40 times the slot number.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Double the enemy ID for the $F8F3 word directory.
```

### 80:F4A2

Enter the fragment handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F4A2   8   8   JSL $81F35E       ; Call the bank $81 handler with byte registers. The slot remains in D.
80:F4A6   8   8   RTS
```

### 80:FA1C

Enter the Road Attacker controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FA1C   8   8   JSL $81D541       ; Vehicle state dispatch is in bank $81.
80:FA20   8   8   RTS
```

### 81:D541

Read the vehicle phase before any fragment allocation.

```asm
; Source    M   X   Instruction       Interpretation
81:D541   8   8   LDA $3D
81:D543   8   8   TSB $11           ; Merge the saved vehicle flags. The allocator copies these to each child.
81:D545   8   8   LDX $01
81:D547   8   8   JSR ($D5C1,X)     ; The current phase selects a bank $81 handler before the HP gate can increment it.
```

### 81:D6E1

Dispatch the first driving states.

```asm
; Source    M   X   Instruction       Interpretation
81:D6E1   8   8   LDX $02
81:D6E3   8   8   JSR ($D6EB,X)     ; Some of the driving state tails use the shared zero-HP test.
81:D6E6   8   8   JSL $849B03       ; Continue with the player-contact service after the selected handler.
81:D6EA   8   8   RTS
```

### 81:D6F3

Link the airborne and landing updates to the first fragment group.

```asm
; Source    M   X   Instruction       Interpretation
81:D6F3   8   8   LDA $03
81:D6F5   8   8   BNE $81:D6FF      ; Skip the initial vehicle gravity setup after the first visit.
81:D6F7   8   8   LDA #$30
81:D6F9   8   8   STA $1E           ; Set vehicle gravity 48. Fragment gravity is independently initialized to 64.
81:D6FB   8   8   STZ $1F
81:D6FD   8   8   INC $03
81:D6FF   8   8   JSL $8281E8       ; Advance vehicle motion.
81:D703   8   8   JSL $8491BE       ; Resolve terrain before checking HP.
81:D707   8   8   REP #$20
81:D709  16   8   LDA $1C
81:D70B  16   8   CMP #$F800
81:D70E  16   8   BPL $81:D715      ; Clamp downward speed at -2048 in signed 8.8 units.
81:D710  16   8   LDA #$F800
81:D713  16   8   STA $1C
81:D715  16   8   SEP #$20
81:D717   8   8   LDA $2B
81:D719   8   8   AND #$04
81:D71B   8   8   BEQ $81:D734      ; No floor skips the landing writes and proceeds to the shared animation and HP check.
81:D71D   8   8   LDA #$02
81:D71F   8   8   STA $02           ; Select driving substate 2 and reset the entry flag.
81:D721   8   8   STZ $03
81:D723   8   8   STZ $1C
81:D725   8   8   STZ $1D           ; Clear vertical speed on landing.
81:D727   8   8   STZ $2F
81:D729   8   8   REP #$10
81:D72B   8  16   LDX $33
81:D72D   8  16   LDA #$04
81:D72F   8  16   STA $0037,X       ; Notify the linked slot through byte +$37 before testing remaining HP.
81:D732   8  16   SEP #$10
```

### 81:D734

One phase 2 path into the shared HP check.

```asm
; Source    M   X   Instruction       Interpretation
81:D734   8   8   JSL $848EEA       ; Advance vehicle animation.
81:D738   8   8   JSR $DB3A         ; Check the remaining HP before returning.
81:D73B   8   8   RTS
```

### 81:D805

Inspect the linked slot in phase 4.

```asm
; Source    M   X   Instruction       Interpretation
81:D805   8   8   LDX $02
81:D807   8   8   JSR ($D83A,X)     ; Run the chosen shell substate.
81:D80A   8   8   REP #$20
81:D80C  16   8   LDA #$C8F1
81:D80F  16   8   STA $20           ; Install the first contact pointer.
81:D811  16   8   SEP #$20
81:D813   8   8   JSL $849B03       ; Run player contact.
81:D817   8   8   REP #$20
81:D819  16   8   LDA #$C8DF
81:D81C  16   8   STA $20           ; Restore the second descriptor.
81:D81E  16   8   SEP #$20
81:D820   8   8   REP #$10
81:D822   8  16   LDX $33           ; Follow the word at vehicle +$33.
81:D824   8  16   LDA $002C,X
81:D827   8  16   SEP #$10
81:D829   8   8   BEQ $81:D831      ; A zero byte in linked +$2C runs the shell countdown.
81:D82B   8   8   LDA #$FF
81:D82D   8   8   STA $35           ; Otherwise reload the byte timer to $FF.
81:D82F   8   8   BRA $81:D837      ; Join the HP gate.
```

### 81:D831

Apply the phase 4 timeout.

```asm
; Source    M   X   Instruction       Interpretation
81:D831   8   8   DEC $35
81:D833   8   8   BNE $81:D837      ; Leave HP unchanged while the countdown remains nonzero.
81:D835   8   8   STZ $27           ; Expiry clears HP.
81:D837   8   8   JMP $DB3A         ; Tail-call the shared HP test.
```

### 81:D992

Inspect the link again in phase 6.

```asm
; Source    M   X   Instruction       Interpretation
81:D992   8   8   LDX $02
81:D994   8   8   JSR ($D9B1,X)     ; Run the second shell substate.
81:D997   8   8   REP #$10
81:D999   8  16   LDX $33           ; Read the linked slot pointer.
81:D99B   8  16   LDA $002C,X
81:D99E   8  16   SEP #$10
81:D9A0   8   8   BEQ $81:D9A8      ; A zero linked flag runs the countdown.
81:D9A2   8   8   LDA #$FF
81:D9A4   8   8   STA $35           ; A nonzero flag reloads $FF.
81:D9A6   8   8   BRA $81:D9AE      ; Join the HP test.
```

### 81:D9A8

Apply the phase 6 timeout.

```asm
; Source    M   X   Instruction       Interpretation
81:D9A8   8   8   DEC $35
81:D9AA   8   8   BNE $81:D9AE      ; Wait until the byte decrements to zero.
81:D9AC   8   8   STZ $27           ; Clear HP at expiry.
81:D9AE   8   8   JMP $DB3A         ; Check whether to allocate the last group.
```

### 81:DA74

Connect the phase-change flag to carrier notification.

```asm
; Source    M   X   Instruction       Interpretation
81:DA74   8   8   JSL $828398       ; The sign-set vehicle subtype path releases its slot without rearming a placement.
81:DA78   8   8   LDA $32
81:DA7A   8   8   BEQ $81:DA83      ; A zero saved +$32 bypasses the notification.
81:DA7C   8   8   REP #$10
81:DA7E   8  16   LDX $0C           ; Read the linked carrier address from vehicle +$0C.
81:DA80   8  16   INC $000E,X       ; Increment the carrier byte at +$0E. This is unrelated to the effect submission byte with the same offset.
81:DA83   8  16   SEP #$10
81:DA85   8   8   RTS
```

### 81:DB3A

Allocate from the old phase and commit the transition afterward.

```asm
; Source    M   X   Instruction       Interpretation
81:DB3A   8   8   LDA $27
81:DB3C   8   8   AND #$7F
81:DB3E   8   8   BNE $81:DB55      ; Any nonzero low seven HP bits bypass the entire transition.
81:DB40   8   8   LDA #$23
81:DB42   8   8   JSL $8088A2       ; Submit the shared command before requesting fragments.
81:DB46   8   8   JSR $DB56         ; Use the old phase to choose a list. Exhaustion does not cancel the transition.
81:DB49   8   8   INC $01
81:DB4B   8   8   INC $01           ; Two increments now advance to the next even phase.
81:DB4D   8   8   STZ $02
81:DB4F   8   8   STZ $03           ; Reset both local substates.
81:DB51   8   8   LDA $31
81:DB53   8   8   STA $32           ; Copy the recent hit flag +$31 to +$32. This is also the notification gate read by the vehicle death path at $81:DA78.
81:DB55   8   8   RTS
```

### 81:DB56

Select one of three fragment groups.

```asm
; Source    M   X   Instruction       Interpretation
81:DB56   8   8   LDX $01           ; Use vehicle +$01 while it is still 2, 4 or 6.
81:DB58   8   8   DEX
81:DB59   8   8   DEX
81:DB5A   8   8   JMP ($DB5D,X)     ; Subtract two with two decrements. The resulting byte offset chooses a bank $81 entry without further scaling.
```

### 81:DB63

Request the phase 4 group in descending order.

```asm
; Source    M   X   Instruction       Interpretation
81:DB63   8   8   LDY #$05          ; Start with byte Y equal to 5.
81:DB65   8   8   JSL $8282D3       ; Allocate one small-effect slot. First call enters with byte indexes, repeated calls with word indexes. REP in the allocator selects words on both paths.
```

### 81:DB69

Fill each phase 4 child and repeat.

```asm
; Source    M   X   Instruction       Interpretation
81:DB69   8  16   BNE $81:DB8E      ; Stop at the first full-pool failure. Already created fragments remain active.
81:DB6B   8  16   INC $0000,X       ; Change a free status to one.
81:DB6E   8  16   LDA #$0F
81:DB70   8  16   STA $000A,X       ; Install small effect ID $0F.
81:DB73   8  16   LDA $C8F5,Y       ; Read the piece ordinal at $86:C8F5 plus word Y.
81:DB76   8  16   STA $000B,X       ; Store the ordinal in the child parameter.
81:DB79   8  16   LDA $11
81:DB7B   8  16   STA $0011,X       ; Copy vehicle flags, including facing bit 6.
81:DB7E   8  16   LDA $18
81:DB80   8  16   STA $0018,X       ; Copy the parent placement byte.
81:DB83   8  16   REP #$20
81:DB85  16  16   TDC
81:DB86  16  16   STA $000C,X       ; Store the parent direct-page address as a word. No coordinate is copied by this allocator.
81:DB89  16  16   SEP #$20
81:DB8B   8  16   DEY
81:DB8C   8  16   BPL $81:DB65      ; Repeat while the decremented word Y remains nonnegative.
81:DB8E   8  16   SEP #$10          ; Restore byte indexes after exhaustion or the final piece.
```

### 81:DB90

Request the extra effect even after a truncated group.

```asm
; Source    M   X   Instruction       Interpretation
81:DB90   8   8   JSL $84A4AB       ; This call follows both the normal loop exit and pool failure.
81:DB94   8   8   RTS
```

### 81:DB95

Request the phase 6 group in descending order.

```asm
; Source    M   X   Instruction       Interpretation
81:DB95   8   8   LDY #$05          ; Start with byte Y equal to 5.
81:DB97   8   8   JSL $8282D3       ; Allocate one small-effect slot. First call enters with byte indexes, repeated calls with word indexes. REP in the allocator selects words on both paths.
```

### 81:DB9B

Fill each phase 6 child and repeat.

```asm
; Source    M   X   Instruction       Interpretation
81:DB9B   8  16   BNE $81:DBC0      ; Stop at the first full-pool failure. Already created fragments remain active.
81:DB9D   8  16   INC $0000,X       ; Change a free status to one.
81:DBA0   8  16   LDA #$0F
81:DBA2   8  16   STA $000A,X       ; Install small effect ID $0F.
81:DBA5   8  16   LDA $C8FB,Y       ; Read the piece ordinal at $86:C8FB plus word Y.
81:DBA8   8  16   STA $000B,X       ; Store the ordinal in the child parameter.
81:DBAB   8  16   LDA $11
81:DBAD   8  16   STA $0011,X       ; Copy vehicle flags, including facing bit 6.
81:DBB0   8  16   LDA $18
81:DBB2   8  16   STA $0018,X       ; Copy the parent placement byte.
81:DBB5   8  16   REP #$20
81:DBB7  16  16   TDC
81:DBB8  16  16   STA $000C,X       ; Store the parent direct-page address as a word. No coordinate is copied by this allocator.
81:DBBB  16  16   SEP #$20
81:DBBD   8  16   DEY
81:DBBE   8  16   BPL $81:DB97      ; Repeat while the decremented word Y remains nonnegative.
81:DBC0   8  16   SEP #$10          ; Restore byte indexes after exhaustion or the final piece.
```

### 81:DBC2

Request the extra effect even after a truncated group.

```asm
; Source    M   X   Instruction       Interpretation
81:DBC2   8   8   JSL $84A4AB       ; This call follows both the normal loop exit and pool failure.
81:DBC6   8   8   RTS
```

### 81:DBC7

Request the phase 8 group in descending order.

```asm
; Source    M   X   Instruction       Interpretation
81:DBC7   8   8   LDY #$0B          ; Start with byte Y equal to 11.
81:DBC9   8   8   JSL $8282D3       ; Allocate one small-effect slot. First call enters with byte indexes, repeated calls with word indexes. REP in the allocator selects words on both paths.
```

### 81:DBCD

Fill each phase 8 child and repeat.

```asm
; Source    M   X   Instruction       Interpretation
81:DBCD   8  16   BNE $81:DBF2      ; Stop at the first full-pool failure. Already created fragments remain active.
81:DBCF   8  16   INC $0000,X       ; Change a free status to one.
81:DBD2   8  16   LDA #$0F
81:DBD4   8  16   STA $000A,X       ; Install small effect ID $0F.
81:DBD7   8  16   LDA $C901,Y       ; Read the piece ordinal at $86:C901 plus word Y.
81:DBDA   8  16   STA $000B,X       ; Store the ordinal in the child parameter.
81:DBDD   8  16   LDA $11
81:DBDF   8  16   STA $0011,X       ; Copy vehicle flags, including facing bit 6.
81:DBE2   8  16   LDA $18
81:DBE4   8  16   STA $0018,X       ; Copy the parent placement byte.
81:DBE7   8  16   REP #$20
81:DBE9  16  16   TDC
81:DBEA  16  16   STA $000C,X       ; Store the parent direct-page address as a word. No coordinate is copied by this allocator.
81:DBED  16  16   SEP #$20
81:DBEF   8  16   DEY
81:DBF0   8  16   BPL $81:DBC9      ; Repeat while the decremented word Y remains nonnegative.
81:DBF2   8  16   SEP #$10          ; Restore byte indexes after exhaustion or the final piece.
```

### 81:DBF4

Finish the twelve-piece group.

```asm
; Source    M   X   Instruction       Interpretation
81:DBF4   8   8   RTS               ; The last group has no extra call at this exit.
```

### 81:F35E

Separate initialization from continuing flight.

```asm
; Source    M   X   Instruction       Interpretation
81:F35E   8   8   LDA $01
81:F360   8   8   BEQ $81:F365      ; Only phase zero reads the parent and launch table.
81:F362   8   8   JMP $F3D3         ; Any nonzero phase jumps directly to movement.
```

### 81:F365

Index the nine-byte descriptor and mirror horizontal components when facing right.

```asm
; Source    M   X   Instruction       Interpretation
81:F365   8   8   INC $01           ; Mark initialized before consuming the parent pointer.
81:F367   8   8   LDA $0B
81:F369   8   8   ASL A
81:F36A   8   8   ASL A
81:F36B   8   8   ASL A
81:F36C   8   8   CLC
81:F36D   8   8   ADC $0B           ; Three left shifts followed by adding the original ordinal produce 9 times the piece number in byte A.
81:F36F   8   8   TAY               ; Transfer into byte Y before widening indexes. The highest referenced ordinal is 18, so the displacement 162 fits.
81:F370   8   8   REP #$10
81:F372   8  16   LDX $0C           ; Load the saved 16-bit vehicle address.
81:F374   8  16   LDA $11
81:F376   8  16   AND #$40          ; Read bit 6 of the flags copied at allocation.
81:F378   8  16   REP #$20
81:F37A  16  16   BEQ $81:F3A2      ; REP widened A without changing Z. Clear bit 6 uses the unmirrored path.
81:F37C  16  16   LDA $DC77,Y       ; Read X displacement from descriptor +1 in DB=$86.
81:F37F  16  16   EOR #$FFFF
81:F382  16  16   INC A
81:F383  16  16   CLC
81:F384  16  16   ADC $0005,X
81:F387  16  16   STA $05           ; Subtract that displacement from parent integer X.
81:F389  16  16   LDA $DC79,Y
81:F38C  16  16   CLC
81:F38D  16  16   ADC $0008,X
81:F390  16  16   STA $08           ; Add Y displacement unchanged to parent integer Y.
81:F392  16  16   LDA $DC7B,Y
81:F395  16  16   EOR #$FFFF
81:F398  16  16   INC A
81:F399  16  16   STA $1A           ; Negate the horizontal speed word.
81:F39B  16  16   LDA $DC7D,Y
81:F39E  16  16   STA $1C           ; Keep the upward speed unchanged.
81:F3A0  16  16   BRA $81:F3BE      ; Join the common animation initialization.
```

### 81:F3A2

Use the signed launch values directly for left-facing vehicles.

```asm
; Source    M   X   Instruction       Interpretation
81:F3A2  16  16   LDA $DC77,Y
81:F3A5  16  16   CLC
81:F3A6  16  16   ADC $0005,X
81:F3A9  16  16   STA $05           ; Add the signed X offset to the current parent X.
81:F3AB  16  16   LDA $DC79,Y
81:F3AE  16  16   CLC
81:F3AF  16  16   ADC $0008,X
81:F3B2  16  16   STA $08           ; Add the signed Y offset to current parent Y.
81:F3B4  16  16   LDA $DC7B,Y
81:F3B7  16  16   STA $1A           ; Copy horizontal velocity.
81:F3B9  16  16   LDA $DC7D,Y
81:F3BC  16  16   STA $1C           ; Copy upward velocity. Neither orientation copies the parent fractional bytes.
```

### 81:F3BE

Initialize common motion and animation without submission.

```asm
; Source    M   X   Instruction       Interpretation
81:F3BE  16  16   SEP #$30          ; Narrow both indexes and A. The byte displacement in Y still addresses the descriptor.
81:F3C0   8   8   LDA #$1F
81:F3C2   8   8   STA $16           ; Set the local assembly selector to $1F.
81:F3C4   8   8   LDA #$40
81:F3C6   8   8   STA $1E           ; Load gravity 64 in units of 1/256 pixel per update squared.
81:F3C8   8   8   STZ $1F           ; Clear the horizontal acceleration byte.
81:F3CA   8   8   STZ $12           ; Select presentation group zero.
81:F3CC   8   8   LDA $DC76,Y       ; Read the animation selector at descriptor +0.
81:F3CF   8   8   JML $848F07       ; Tail-call initialization. No motion, presentation or lifetime test occurs in this dispatch.
```

### 81:F3D3

Advance every active dispatch and test visibility on alternating ticks.

```asm
; Source    M   X   Instruction       Interpretation
81:F3D3   8   8   JSL $8281E8       ; Subtract gravity from upward speed before translating X and Y.
81:F3D7   8   8   JSL $848EEA       ; Advance the animation even on parity-skipped updates.
81:F3DB   8   8   LDA $0B9C
81:F3DE   8   8   EOR $0B           ; XOR simulation clock with the piece ordinal. The subsequent shift puts bit 0 in carry.
81:F3E0   8   8   LSR A
81:F3E1   8   8   BCC $81:F3EF      ; Equal parity skips both presentation and retirement.
81:F3E3   8   8   JSL $8280B4       ; Different parity calls the current-scroll presentation helper.
81:F3E7   8   8   LDA $0E
81:F3E9   8   8   BNE $81:F3EF      ; A nonzero result in +$0E retains the effect.
81:F3EB   8   8   JML $828398       ; Zero releases this slot without treating the vehicle pointer as a placement link.
```

### 81:F3EF

Return after a skipped or successful submission.

```asm
; Source    M   X   Instruction       Interpretation
81:F3EF   8   8   RTL               ; The slot remains active until a later failed submission.
```

### 82:80B4

Test the viewport only on eligible parity.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Unsigned X minus camera left plus 32 must be below 320.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Unsigned Y minus camera top plus 16 must be below 256. Both pass only within [-32,288) by [-16,240) camera-relative pixels.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear submission status on failure. The caller then removes this fragment.
82:80D8   8   8   RTL
```

### 82:80D9

Submit a visible effect.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 before the presentation dispatch.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7      ; A nonnegative +$12 supplies the presentation offset. The debris initializer set zero.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Jump into the shared presentation code, outside the local motion review.
```

### 82:81E8

Update the signed upward velocity before translation.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Read only the gravity byte.
82:81F1  16   8   SBC $1C
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; The subtract and negation yield old upward velocity minus gravity.
82:81F9  16   8   BRA $82:820B      ; The common integrator adds signed +$1A to the 24-bit X coordinate and subtracts +$1C from Y, then restores flags.
```

### 82:82D3

Find the first available small-effect record.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Force 16-bit registers without modifying the ordinal in Y.
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero header word reaches the shared success exit.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Test the last slot at $1CE8 before reaching $1D08.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return nonzero with word X on exhaustion.
82:82EC   8  16   RTL
```

### 82:833B

Report a vacant slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set byte A and the Z flag, retaining the word address in X and the list index in Y.
82:833D   8  16   RTL
```

## Sources

- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerDebris.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttacker.cs`
- `docs/parity/x1-intro/README.md`
- `EnemyExtractor/RomImage.cs`
- `XSharp.Tests/RoadAttackerSpawnTests.cs`
- `tools/parity/test_x1_effect_tables.py`

## Open questions

- X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The project references $81:F36E for a different revision. The verified directory in this image leads to $81:F35E. No emulator execution or movie comparison was performed.
- Neither allocator nor effect initialization explicitly resets fractional offsets +$04 and +$07 in the listed paths. RoadAttackerDebris.Launch starts from a floored origin. The history of reused slot bytes, engine pool retention and actual fractional values at dispatch were not reproduced here.
- Other ID $0F writes use distinct pools. For example $81:FB26 follows the $82:82B9 allocator at $1628 with stride $30. This is not evidence of another $F3CF producer. The vehicle paths are confirmed producers without a claim that every possible indirect producer has been found.
- Only the vehicle branches needed to establish group provenance, the phase change and linked retirement are traced. Separate driving, shell, hit-stun and rendering procedures are not fully mapped here.
