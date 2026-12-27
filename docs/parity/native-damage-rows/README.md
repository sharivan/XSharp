# Damage table reads after a weapon reaches a receiver

Each USA cartridge has two observed lookup instructions and a second read on numeric hits. The six files here separate controlled actor encounters from deliberately selected table indices. Only the JSON `ranges` come from the actor encounters. The control sweep alone does not demonstrate that an attack reaches an enemy in a stage.

| Game | Directory | Headerless offset | Matrix | Actor pairs | Actor bytes | Forced pairs only | Bytes in entire sweep | Bytes only in sweep |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.json) | `86:EF37` | `$036F37` | [20 × 30](x1.csv) | 56 | 72 | 544 | 610 | 538 |
| [X2](x2.json) | `06:F3A4` | `$0373A4` | [32 × 38](x2.csv) | 3 | 5 | 1213 | 1127 | 1122 |
| [X3](x3.json) | `06:E4A5` | `$0364A5` | [35 × 38](x3.csv) | 16 | 34 | 1314 | 1400 | 1366 |

## Traced stores and accepted hits

Each witness links the last observed CPU stores of D+$28 and X+$0A to the two word loads. Both selector bytes are masked with $00FF. The observation follows the physical WRAM byte, including mirrors and writes crossing it. Any subsequent fixture assignment, even the same value, invalidates the origin. The probe checks the actor, weapon slot, widths, DBR, read addresses and values of the directory word and response byte. It checks the subtraction separately. The recorded receiver after the hit can differ from the row used for lookup.

The visit count starts on the weapon admission pass. Health is the raw byte including bit 7. These setups fix selected initial conditions and skip parts of a full frame. They do not replay controller input from reset or measure the display.

### X1

Run each original stage 01–08 entrance up to its first weapon check using `test_x1_boss_victory._opening`. Aim from 16 pixels left and three below the measured hitbox center. Supply standing pose, right facing, health 24 for the receiver, one available shot, and $DC00 energy for a selected special. Submit the decimal request pair [+33h, +59h] to $81:93A8 without simulating the charge buildup. Run both weapon and trail passes and the actor update including the real overlap check. Stage 05 starts at its room event, the others use an admitted body at the original placement. The clocks follow the entrance test.

| Stage | Actor | Row | Store | ID 00 | 01 | 1D | 0D | 0E | 16 | 17 |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 01 | 07 | 0C | 81:C547 | 1 | 2 | 1 | 1 | 1 | 2 | 2 |
| 02 | 0A | 06 | 88:8739 | 1 | 1 | 1 | 3 | 1 | 4 | 2 |
| 03 | 14 | 0B | 83:B30B | 1 | 1 | 1 | 1 | 1 | 2 | 2 |
| 04 | 0C | 08 | 87:9314 | 1 | 1 | 1 | 1 | 1 | 2 | 2 |
| 05 | 52 | 07 | 87:D9B5 | 1 | 1 | 1 | 1 | 1 | 2 | 2 |
| 06 | 31 | 0A | 88:9D8D | 1 | 2 | 1 | 1 | 3 | 2 | 4 |
| 07 | 05 | 0D | 87:8C41 | 1 | 2 | 1 | 1 | 1 | 2 | 2 |
| 08 | 02 | 09 | 81:B639 | 1 | 2 | 1 | 1 | 1 | 2 | 2 |

The seven columns correspond to the ordinary and intermediate Buster, the upgraded [muzzle](../native-code/x1/x1-pool-f6a5-1d.md), ordinary Boomerang Cutter and Shotgun Ice, then the charged forms of those two weapons. Power four with selection zero leaves wave ID $02 in $1228, but the damage read comes from the additional ID $1D in $1268 written at $81:9D54. As a negative control, reserve the other seven slots only during admission and release them before the weapon pass. All eight actors then see no lookup on that visit, despite the live wave descriptor $BE7D. No conclusion about later wave contacts follows from this check.

### X2

Use the first Slidame marker in stage 00, variant zero. Replay 22 visits of `test_x2_slidame_exit` with initial clock 51 and the original map. Body $0D18 has one HP, position (6528,632) and row 03 from $01:AE4B. Supply rightward player pose at (6512,633) and a selection and charge pair to $08:B711. The store at $08:B86A precedes activation. Execute $00:CEAB through the enemy pass, stopping before $00:CEF1. IDs 00 and 01 read $06:F4C8 and $06:F4C9 for 3 and 5 respectively at (6528,630). The power-four ID 03 has no descriptor on visit one. It reads $06:F4CB for 8 on visit two. All three tests leave the body at $80 and the weapon in phase 6. X2BusterProfile in `XSharp/Engine/Players/BusterProfile.cs` also has 3, 5 and 8 as outgoing values. This one receiver cannot establish a universal rule.

### X3

Use the eight marker positions and controlled combat state in `test_x3_boss_defeat.prepare`. This includes a supplied body descriptor and 32 HP, with the original $02:E15C header routine setting +$28 at $02:E18C. Erase the prepared weapon slot. Position X at body (−25,+6), facing right. Submit Y or release a supplied charge word $044F at $0A2F. Run the player pass $00:9C40 up to $00:9C54 including weapon and actor passes. In these requests the first item is the selection, the second the decimal charge word. $04:A50A writes column zero or one. The ordinary pellet takes one HP on visit one. The second setup starts with no active hitbox and resolves on visit two. Seven receivers take one HP then. Their post-hit row 01 cannot be used to recover the preceding response.

Neon Tiger instead writes $0D at $13:DF02 before that later contact. The lookup reads $06:E668 = $80, preserves 32 HP and selects weapon phase four. The controlled row $19, column 01 uses $06:E856 = $01. `NeonTigerControl.Idle` selects $0D under guard and `NeonTigerContact.Response` distinguishes these two rows. The matching branches leave open the timing of player input, projectile admission and actor scheduling in the engine.

## Lookup instructions and boundaries

| Game | Entry | Relative word | Response | Numeric reread | Handler table | Stop before |
| --- | --- | --- | --- | --- | --- | --- |
| [X1](../native-code/x1/x1-pool-f793-06.md) | `84:9E10` | `84:9E25` | `84:9E40` | `84:9E6E` | `84:9EE5` | `84:9EA4` |
| [X2](../native-code/x2/x2-boss-damage.md) | `08:DA9B` | `08:DAB9` | `08:DAD4` | `08:DB02` | `08:DB79` | `08:DB38` |
| [X3](../native-code/x3/x3-pool-f7a8-04.md) | `04:CEDE` | `04:CEF3` | `04:CF0E` | `04:CF3D` | `04:CFE4` | `04:CFA3` |

M8, X16 on entry. D is the actor, X the weapon. DBR is $86 in X1 and $06 in X2 and X3. REP $20 precedes the two selector loads. The actor row times two indexes a little-endian displacement from the directory itself. Adding the unsigned weapon byte yields Y for the response load after SEP $20. The numeric route rereads the same address with SEC and SBC. The negative bit instead selects a handler via the low seven bits as a byte offset. The stop is a merge inside the routine, before subsequent feedback logic, with restored X, M8 and X16. JSL requests to the command interface are counted in the sweep only. Other systems and devices are outside the comparison.

The sweep supplies raw receiver HP 32, weapon phase 2, substate bytes $55 and $A3, and high-byte sentinels $AD and $CB on the two input words. It enters after filter and overlap tests. These inputs deliberately include skipped columns and implausible pairings. In particular X3 IDs $0C and $15 can end a scan before the table is reached. See `test_x3_victoroid_drop` for those gates and `test_x3_sigma_hits` for other receivers.

| Game | Positive survivor | Zero | Depletion | Reflect | Link | Extra reads |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 447 | 40 | 34 | 79 | 0 | 0 |
| X2 | 744 | 55 | 56 | 361 | 0 | 0 |
| X3 | 889 | 136 | 21 | 279 | 5 | 25 |

Numeric subtraction starts from the low seven HP bits. A positive remainder selects weapon phase 8 and clears +2 and +3 even for a zero response. Zero also clears the primary result. A zero or negative remainder selects phase 6, leaves +2 and +3 in place and sets result $FF. Both branches finish with LDA #$80 and TSB +$27. N remains set and Z is set because the previous HP byte had bit 7 clear. Response $80 leaves HP alone and sets secondary result one. Phase four records a reflection request, without asserting future motion.

X3 responses $82, $84 and $86 are five controlled column-08 cases. All dispatch to $04:D00E and form a bidirectional link. For surviving numeric column 04, $04:CF7E reads column 05 into actor +$33. This additional read is already in the cell set. No extra bytes are counted. See also the [Saber wave](../native-code/x3/x3-pool-f7a8-04.md) and [Blady](../native-code/x3/x3-actor-blady.md) studies.

## Physical byte accounting

The [weapon dispatch directories](../native-dispatch/README.md) bound the column counts. The row counts are explicit reviewed hypotheses. X1 includes row $13 from `test_x1_sigma_handoff` and X2 includes [Violen row $1F](../native-code/x2/x2-shared-29ae6d.md). In X3 the first response row starts immediately after 35 words. These limits do not assert that every row has a stage caller. The generator verifies every stored displacement and rejects a changed cartridge, directory, alias pattern, width or extent.

- X1 rows 01 and 02 alias. The 19 distinct rows occupy $86:EF7D..F1B6. The 30 bytes $86:EF5F..EF7C lack a pointer in this set and receive no credit.
- X2 rows 03, 04, 11, 12 and 13 alias. The 28 distinct bases cover $06:F40A..F830. Row 0B column 25 and row 0C column 00 both read $06:F5D1 = $80. The union counts that byte once. [Vehicle release](../native-code/x2/x2-pool-f90d-25.md) can create ID $25. No joint reachability of ID $25 and row 0B is assumed. $06:F3E4..F409 remains uncredited.
- X3 has 35 distinct bases, $06:E4EB..EA1C. No additional word beginning at $06:E4EB is inferred from the data there.

Each JSON `ranges` list contains only the verified actor selector words and response bytes. The separate `controls.syntheticRanges` list covers the whole forced sweep, including overlap with the actor paths. Counts are unions of headerless file offsets within each image. They cannot be added to other reports without a fresh union.

CSV row, column, address, value and handler are hexadecimal. Other numeric outputs are decimal. Result and secondary are bytes $0004 and $0005. Slot field suffixes are hexadecimal offsets. The last field indexes the JSON witness array from zero if both selectors were independently seen in an actor replay. The CSV result always describes the forced HP-32 run, even on those rows.

## Reproduction

Set the three XSHARP_TEST_ROM_X1, XSHARP_TEST_ROM_X2 and XSHARP_TEST_ROM_X3 paths privately. The default reruns all forced cases and checks the existing witness contracts and input hashes. Use --replay for fresh actor observations, or --write to replay and publish the seven files.

~~~sh
python -B tools/parity/native_damage_rows.py
python -B tools/parity/native_damage_rows.py --replay
python -B -m unittest discover -s tools/parity -p test_native_damage_rows.py
~~~
