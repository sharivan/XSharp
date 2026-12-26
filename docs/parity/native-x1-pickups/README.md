# X1 placed pickups and sub-tank acquisition

X1 USA 1.0 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Per-visit traces](traces.json) cover all 29 type-zero placements with selectors 02, 05 and 0B, including entries with the same subtype in one stage. The CPU fixture uses each [native foreground](../native-placements/README.md) and keeps the camera at placement minus (128,112). There is no player in the placement sweep. Each visit is one slot dispatch. Two further visits follow the first transition to phase 4.

The initial coordinates are pixels. Final Y and stored downward speed are signed-axis measurements in 1/256 pixel units. Support records the first set floor bit. Phase 4 records the later transition. The stored speed can remain nonzero after displacement stops. The traces also retain both rates, visibility, phase and substate.

| Stage | ID | Parameter | X | Y | Support | Phase 4 | Final Y × 256 | Stored rate |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 00 | 02 | 80 | 2832 | 632 | 7 | 8 | 162160 | 275 |
| 00 | 02 | 82 | 2896 | 632 | 9 | 10 | 162619 | 385 |
| 01 | 02 | 80 | 4808 | 345 | 6 | 7 | 88413 | 220 |
| 01 | 0B | 80 | 6344 | 1204 | 4 | 5 | 309212 | 110 |
| 02 | 0B | 08 | 1647 | 890 | 4 | 5 | 227292 | 110 |
| 02 | 02 | 80 | 6128 | 313 | 6 | 7 | 80221 | 220 |
| 03 | 0B | 02 | 1226 | 2359 | 4 | 5 | 604124 | 110 |
| 03 | 05 | 20 | 2580 | 880 | 12 | 13 | 227080 | 550 |
| 03 | 02 | 80 | 3607 | 810 | 4 | 5 | 207324 | 110 |
| 03 | 02 | 80 | 3657 | 810 | 4 | 5 | 207324 | 110 |
| 03 | 02 | 80 | 4810 | 2410 | 4 | 5 | 616924 | 110 |
| 04 | 02 | 80 | 2160 | 665 | 6 | 7 | 170333 | 220 |
| 04 | 05 | 80 | 2874 | 630 | 7 | 8 | 161648 | 275 |
| 04 | 02 | 80 | 3470 | 636 | 4 | 5 | 162268 | 110 |
| 04 | 0B | 10 | 4024 | 983 | 7 | 8 | 252272 | 275 |
| 05 | 0B | 04 | 32 | 1392 | 9 | 10 | 358203 | 385 |
| 05 | 02 | 80 | 888 | 1144 | 7 | 8 | 293232 | 275 |
| 05 | 02 | 80 | 887 | 1383 | 16 | 17 | 358854 | 770 |
| 05 | 02 | 80 | 887 | 1645 | 14 | 15 | 424441 | 660 |
| 05 | 05 | 10 | 1872 | 648 | 4 | 5 | 165852 | 110 |
| 05 | 02 | 80 | 6384 | 359 | 8 | 9 | 92602 | 330 |
| 06 | 05 | 40 | 1072 | 920 | 4 | 5 | 235484 | 110 |
| 06 | 0B | 40 | 5590 | 828 | 4 | 5 | 210908 | 110 |
| 07 | 0B | 20 | 1618 | 874 | 4 | 5 | 223196 | 110 |
| 08 | 0B | 01 | 5260 | 692 | 4 | 5 | 178140 | 110 |
| 0B | 02 | 80 | 724 | 316 | 4 | 5 | 80348 | 110 |
| 0B | 02 | 80 | 1168 | 616 | 7 | 8 | 158064 | 275 |
| 0B | 02 | 80 | 2235 | 828 | 4 | 5 | 211420 | 110 |
| 0B | 02 | 80 | 3107 | 572 | 4 | 5 | 146396 | 110 |

## From overlap to persistent ownership

[Sub-tank assembly](../native-code/x1/x1-shared-81e4cd.md) and [heart tank](../native-code/x1/x1-shared-81e998.md). Use a separate flat platform (material 34 hex) starting at Y=128 and a sub-tank at (128,112) with parameter 20 hex. Put the standing player at the settled integer center (128,119) with 16 HP. Visit 14 has contact. Clone that state and vary only the condition for the next visit. A zero effective HP uses 80 hex. The outside case sets camera X to 193. The four full slots hold 81 through 84 hex.

| Point | Primary / phase / step | Mask $1F99 | $1F3B | Slots $1F83…86 | Locks $1F13…18 |
| --- | --- | --- | --- | --- | --- |
| Before | 02 04 01 | 00 | 00 | 00 00 00 00 | 00 00 00 00 00 00 |
| Contact | 02 06 00 | 00 | 06 | 00 00 00 00 | 00 00 00 00 00 00 |
| Next · same | 02 06 02 | 20 | 06 | 80 00 00 00 | 01 01 01 01 01 01 |
| Next · move | 02 06 02 | 20 | 06 | 80 00 00 00 | 01 01 01 01 01 01 |
| Next · zeroHp | 04 06 00 | 00 | 06 | 00 00 00 00 | 00 00 00 00 00 00 |
| Next · full | 04 06 00 | 00 | 06 | 81 82 83 84 | 00 00 00 00 00 00 |
| Next · outside | 00 00 00 | 00 | 06 | 00 00 00 00 | 00 00 00 00 00 00 |

## Managed contact

Invoke `Item.OnStartTouch` directly on a `SubTankItem` subclass. The test preloads a session key from the item helper, uses `LevelTestGameManager` and counts the callback without running sound, freeze or entity removal. Repeated means a second direct call, independent of any next simulation tick.

| Point | Collected | Session key owned | Sub-tanks | Callback count |
| --- | ---: | ---: | ---: | ---: |
| before | 0 | 0 | 0 | 0 |
| contact | 1 | 1 | 1 | 1 |
| repeated | 1 | 1 | 1 | 1 |

The native mask changes on the visit after contact when conditions still allow acquisition. Moving away does not repeat the overlap test. Check the timing of the persistent key, native slot allocation, lock bytes and eligibility separately. Keep heart tanks distinct because their reward starts during the contact visit.

## Verification

Run `python -B tools/parity/native_x1_pickups.py` with `XSHARP_TEST_ROM_X1` set. Add `--compare-managed` to rebuild the temporary .NET 9 fixture with the tracked enemy definition JSON files, without graphics, ROMs or other assets. Inspect the two sides before using `--compare-managed --write` to refresh the historical measurement.
