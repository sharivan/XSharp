# X1 contact descriptors with observed producers

23 existing cartridge tests connect 48 store sites to 48 distinct rectangles, covering 192 unique headerless file bytes in this catalog. Overlaps with other reports require a set union. A selected pointer alone gives no credit. The probe observes both its producer and the effective bank-$86 reads in the same test and slot.

## Evidence and limits

The ordinary caller enters [the rectangle comparator](../native-code/x1/x1-drop-motion.md) at `$84:9C0E` with byte A, word indices and the active object in D. Before switching to D=0, the routine reloads the peer pointer at `$84:9C44` and the local pointer at `$84:9C47`. In the table, X denotes the local object and Y the peer after those loads. A pair can therefore yield two observations. A game test supplies the initial state, including positions, marker bits or phase numbers. The observed instructions establish what each selected controller reads under those conditions.

A credited pointer last came from an executed word STA or STX at +$20. Most use a word immediate. Four actor paths use ADC, with zero net displacement from the immediate base in these trials. This proves the selected record only. The health path at `$82:E362` preloads $D8A5 into X, then either branches directly to the store or replaces X with $D89B. An overlapping fixture write invalidates the producer, including writes through a WRAM mirror and writes of the same value. A PLX and store restoring a saved pointer does not qualify as an immediate origin.

All 986 credited object observations fetched offsets +2 and +3 as half extents, and +0 and +1 together as a word. Each horizontal check uses the low byte as a signed center offset, reflected when bit six of +$11 is set. The carry test includes the coincident edge. The separate vertical center check executed 280 times. A horizontal miss skips it. The second byte still participates in the physical read, but the first word load masks it off. The following rows never reached that vertical check under their credited producer in the selected trials — `$C03A`, `$CB24`, `$CE79`, `$D643`, `$D64D`. An independent axis sweep uses injected pointers to test both edges, with no additional byte credit. X2 and X3 controls are described in the comparator note.

Each table row covers exactly four bytes. The producer column names the immediate load or addition followed by the final store. The center is shown with horizontal reflection clear. Calls and Y checks refer to this descriptor's role. The complete test IDs, slot addresses and per-instruction read counts are in [x1.json](x1.json).

| Bus | File | Center | Half extents | Role | Producer → store | Calls | Y checks | Listing |
|---|---|---|---|---|---|---:|---:|---|
| `86:BE1D` | `033E1D` | (0, 0) | (4, 4) | Y | `81:A241` → `81:A244` | 59 | 51 | [x1-pool-f6a5-00](../native-code/x1/x1-pool-f6a5-00.md) |
| `86:BE7D` | `033E7D` | (0, 0) | (9, 9) | Y | `83:89E8` → `83:89EB` | 3 | 2 | [x1-pool-f6a5-02](../native-code/x1/x1-pool-f6a5-02.md) |
| `86:BF68` | `033F68` | (0, 0) | (7, 7) | X | `82:83F1` → `82:83F4` | 2 | 2 | [x1-boomerang-cutter](../native-code/x1/x1-boomerang-cutter.md) |
| `86:C03A` | `03403A` | (0, 5) | (9, 9) | Y | `81:A5E1` → `81:A5E4` | 1 | 0 | [x1-actor-scrap-robo](../native-code/x1/x1-actor-scrap-robo.md) |
| `86:C046` | `034046` | (-6, 0) | (19, 9) | Y | `81:A656` → `81:A659` | 34 | 2 | [x1-shared-81a60e](../native-code/x1/x1-shared-81a60e.md) |
| `86:C111` | `034111` | (0, 2) | (5, 6) | X | `82:8C8A` → `82:8C8D` | 2 | 2 | [x1-actor-19](../native-code/x1/x1-actor-19.md) |
| `86:C11B` | `03411B` | (0, 0) | (10, 10) | X | `82:8D87` → `82:8D8A` | 2 | 2 | [x1-actor-19](../native-code/x1/x1-actor-19.md) |
| `86:C2D1` | `0342D1` | (0, 0) | (8, 8) | X | `81:B41F` → `81:B422` | 50 | 36 | [x1-shared-81b3f9](../native-code/x1/x1-shared-81b3f9.md) |
| `86:C3D7` | `0343D7` | (0, 0) | (8, 7) | X | `88:81B9` → `88:81BC` | 4 | 1 | [x1-bosspider](../native-code/x1/x1-bosspider.md) |
| `86:C437` | `034437` | (0, 2) | (10, 15) | X | `81:B651` → `81:B654` | 2 | 2 | [x1-chill-penguin](../native-code/x1/x1-chill-penguin.md) |
| `86:C701` | `034701` | (0, 0) | (18, 27) | X | `81:CC25` → `81:CC28` | 10 | 10 | [x1-shared-81cc0c](../native-code/x1/x1-shared-81cc0c.md) |
| `86:C70B` | `03470B` | (-3, 9) | (35, 13) | X | `81:CC14` → `81:CC17` | 11 | 11 | [x1-shared-81cc0c](../native-code/x1/x1-shared-81cc0c.md) |
| `86:C751` | `034751` | (0, 1) | (11, 14) | X | `88:872A` → `88:872D` | 2 | 2 | [x1-sting-chameleon](../native-code/x1/x1-sting-chameleon.md) |
| `86:C77B` | `03477B` | (-46, -2) | (33, 4) | X | `88:8EAA` → `88:8EAD` | 2 | 2 | [x1-shared-888ea4](../native-code/x1/x1-shared-888ea4.md) |
| `86:C79F` | `03479F` | (-29, 32) | (10, 22) | X | `88:8E55` → `88:8E58` | 8 | 2 | [x1-shared-888e4f](../native-code/x1/x1-shared-888e4f.md) |
| `86:C7A3` | `0347A3` | (-43, 24) | (18, 14) | X | `88:8E68` → `88:8E6B` | 6 | 2 | [x1-shared-888e4f](../native-code/x1/x1-shared-888e4f.md) |
| `86:C7A7` | `0347A7` | (-52, 11) | (30, 10) | X | `88:8E7B` → `88:8E7E` | 4 | 4 | [x1-shared-888e4f](../native-code/x1/x1-shared-888e4f.md) |
| `86:C7AB` | `0347AB` | (-52, -12) | (30, 8) | X | `88:8E8E` → `88:8E91` | 2 | 2 | [x1-shared-888e4f](../native-code/x1/x1-shared-888e4f.md) |
| `86:CAFA` | `034AFA` | (0, 0) | (7, 11) | X | `82:9FA4` → `82:9FA7` | 3 | 1 | [x1-actor-19](../native-code/x1/x1-actor-19.md) |
| `86:CB24` | `034B24` | (2, -4) | (7, 19) | X | `82:A1F4` → `82:A1F7` | 56 | 0 | [x1-actor-sea-attacker](../native-code/x1/x1-actor-sea-attacker.md) |
| `86:CB29` | `034B29` | (0, 0) | (8, 8) | X | `82:A27A` → `82:A27D` | 126 | 2 | [x1-actor-sea-attacker](../native-code/x1/x1-actor-sea-attacker.md) |
| `86:CBAA` | `034BAA` | (53, 9) | (46, 25) | X | `82:AE2C` → `82:AE2F` | 11 | 9 | [x1-actor-21](../native-code/x1/x1-actor-21.md) |
| `86:CC2C` | `034C2C` | (0, 10) | (40, 8) | X | `82:BCE0` → `82:BCE3` | 6 | 4 | [x1-shared-82bca9](../native-code/x1/x1-shared-82bca9.md) |
| `86:CCCC` | `034CCC` | (0, 0) | (16, 19) | X | `82:C3D4` → `82:C3D7` | 3 | 3 | [x1-shared-82c533](../native-code/x1/x1-shared-82c533.md) |
| `86:CE16` | `034E16` | (0, 4) | (12, 13) | X | `87:9C46` → `87:9C49` | 3 | 3 | [x1-event-1c](../native-code/x1/x1-event-1c.md) |
| `86:CE2A` | `034E2A` | (0, 3) | (16, 19) | X | `87:9C50` → `87:9C53` | 3 | 3 | [x1-event-1c](../native-code/x1/x1-event-1c.md) |
| `86:CE79` | `034E79` | (0, 5) | (27, 14) | X | `83:BFFA` → `83:BFFD` | 1 | 0 | [x1-actor-mole-borer](../native-code/x1/x1-actor-mole-borer.md) |
| `86:CE83` | `034E83` | (-44, 12) | (23, 9) | X | `83:BF8C` → `83:BF8F` | 2 | 2 | [x1-actor-mole-borer](../native-code/x1/x1-actor-mole-borer.md) |
| `86:CEFB` | `034EFB` | (0, 1) | (10, 13) | X | `87:A173` → `87:A176` | 43 | 1 | [x1-actor-batton-m501](../native-code/x1/x1-actor-batton-m501.md) |
| `86:CF05` | `034F05` | (0, 4) | (13, 11) | X | `87:A1E6` → `87:A1E9` | 29 | 1 | [x1-actor-batton-m501](../native-code/x1/x1-actor-batton-m501.md) |
| `86:CF0F` | `034F0F` | (0, -4) | (7, 12) | X | `87:A17B` → `87:A17E` | 28 | 1 | [x1-actor-batton-bone](../native-code/x1/x1-actor-batton-bone.md) |
| `86:CF19` | `034F19` | (0, -7) | (7, 10) | X | `87:A1EE` → `87:A1F1` | 46 | 1 | [x1-actor-batton-bone](../native-code/x1/x1-actor-batton-bone.md) |
| `86:CF3B` | `034F3B` | (1, -2) | (8, 36) | X | `83:CF9B` → `83:CF9E` | 44 | 2 | [x1-actor-scrap-robo](../native-code/x1/x1-actor-scrap-robo.md) |
| `86:CF94` | `034F94` | (-3, 3) | (15, 23) | X | `88:9D9E` → `88:9DA1` | 2 | 2 | [x1-spark-mandrill](../native-code/x1/x1-spark-mandrill.md) |
| `86:CFD6` | `034FD6` | (-24, -4) | (24, 7) | X | `88:A124` → `88:A127` | 50 | 30 | [x1-shared-88a068](../native-code/x1/x1-shared-88a068.md) |
| `86:D579` | `035579` | (0, 0) | (22, 88) | X | `88:B5AE` → `88:B5B1` | 48 | 24 | [x1-rangda-bangda](../native-code/x1/x1-rangda-bangda.md) |
| `86:D643` | `035643` | (0, 0) | (38, 16) | X | `88:BF80` → `88:BF83` | 1 | 0 | [x1-actor-62](../native-code/x1/x1-actor-62.md) |
| `86:D64D` | `03564D` | (0, 0) | (46, 16) | X | `88:C338` → `88:C33B` | 211 | 0 | [x1-actor-62](../native-code/x1/x1-actor-62.md) |
| `86:D652` | `035652` | (0, -10) | (26, 19) | X | `82:DBC1` → `82:DBC4` | 2 | 2 | [x1-shared-82de86](../native-code/x1/x1-shared-82de86.md) |
| `86:D79D` | `03579D` | (0, -23) | (10, 9) | X | `88:CBD3` → `88:CBD6` | 12 | 8 | [x1-actor-65](../native-code/x1/x1-actor-65.md) |
| `86:D820` | `035820` | (0, -2) | (14, 22) | X | `88:DB02` → `88:DB05` | 2 | 2 | [x1-pool-f793-2e](../native-code/x1/x1-pool-f793-2e.md) |
| `86:D89B` | `03589B` | (0, 0) | (4, 4) | X | `82:E36B` → `82:E36E` | 4 | 3 | [x1-shared-82e3ff](../native-code/x1/x1-shared-82e3ff.md) |
| `86:D8A5` | `0358A5` | (0, 0) | (6, 6) | X | `82:E362` → `82:E36E` | 4 | 3 | [x1-shared-82e3ff](../native-code/x1/x1-shared-82e3ff.md) |
| `86:D8BD` | `0358BD` | (0, 0) | (6, 8) | X | `81:E4EC` → `81:E4EF` | 4 | 3 | [x1-shared-81e4cd](../native-code/x1/x1-shared-81e4cd.md) |
| `86:DA55` | `035A55` | (0, 0) | (12, 28) | X | `82:E762` → `82:E765`, `82:E799` → `82:E79C` | 10 | 10 | [x1-pool-f336-09](../native-code/x1/x1-pool-f336-09.md) |
| `86:DA5A` | `035A5A` | (0, 2) | (20, 26) | X | `82:E7A2` → `82:E7A5` | 5 | 5 | [x1-pool-f336-09](../native-code/x1/x1-pool-f336-09.md) |
| `86:DA9F` | `035A9F` | (-5, -12) | (10, 12) | X | `82:EADE` → `82:EAE1` | 17 | 15 | [x1-pool-f336-0a](../native-code/x1/x1-pool-f336-0a.md) |
| `86:DAA3` | `035AA3` | (0, 0) | (6, 8) | X | `81:E9BB` → `81:E9BE` | 6 | 5 | [x1-shared-81e998](../native-code/x1/x1-shared-81e998.md) |

## Controls excluded from coverage

Only rows referenced by a credited descriptor contribute to `ranges`. A control may read the same physical address. Each control is listed by its own provenance, with zero credit. Inputs include explicit setup, records inherited before test entry and any pointer without a tracked qualifying writer. Unresolved stores include restorations from the stack. Counts are per role before the Y test.

| Provenance | Witness rows | Object observations | Distinct addresses |
|---|---:|---:|---:|
| input | 28 | 1270 | 17 |
| unresolved | 2 | 392 | 2 |

## Reproduce

Use the pinned X1 image and parity environment. The first command checks the recorded witnesses against the cartridge, canonical listings and the hashes of the selected test modules, probe and observer. The second repeats the named tests with the observer. Use the third to replace both files from a fresh replay.

```sh
python -B tools/parity/native_x1_contact_boxes.py
python -B tools/parity/native_x1_contact_boxes.py --replay
python -B tools/parity/native_x1_contact_boxes.py --write
```

The probe leaves the engine and ROM untouched. There is no estimate here of live actor frequency, contact damage, response timing or managed behavior. The Windows engine can reuse the centers and extents after checking the role and facing. Additional bytes after each rectangle, including terrain fields or damage selectors, require separate readers.
