# HDMA tables and display requests

These probes follow the CPU from the table producers to the writes that enable the channels. For indirect tables, the source bounds follow from the counts, mode, bank and addresses actually published. The line model covers 224 rows from zero. No display hardware or beam timing is emulated.

| USA image | SHA-1 | Distinct source bytes | Report |
| --- | --- | ---: | --- |
| X1 | `449a00631208fbcc8d58209e66d0d488674b7fb1` | 2,448 | [x1.json](x1.json) |
| X2 | `637079014421563283cded6aeaa0604597b2e33c` | 80 | [x2.json](x2.json) |
| X3 | `b226f7ec59283b05c1e276e2f433893f45027cac` | 80 | [x3.json](x3.json) |

The reports include byte counts, headerless file offsets, bus addresses and SHA-256 receipts. Some ranges overlap earlier reviews. Count their union only once. A receipt establishes a read or a bounded hardware source request. It cannot establish visual parity.

[Probe](../../../tools/parity/native_hdma_tables.py) · [Tests](../../../tools/parity/test_native_hdma_tables.py)

## X1 post-Sigma scene

Run [the countdown](../native-code/x1/x1-shared-80a1ca.md) at $80:A101 with D=$1E48, DBR=$86, M8/X8, phase two and one visit remaining. At zero, the scene reserves the first available slot. The ordinary path sets channel seven to direct mode zero for $2132. The [display dispatcher](../native-code/x1/x1-shared-808bcb.md) at $80:83D9 runs separately with D zero, DBR=$80, offset zero and the two pending bytes clear. It writes the enabled channels in descending order and publishes the mask at $80:840C. When the mask is nonzero it also copies 80 bytes from $0B22 to $0AD2.

Sample immediately after setup and once after each $80:A13A visit. Advance $0B9B by one per visit. The first pointer is installed twice, first during setup and then on the first multiple of four. The table below reports the resulting number of enabled publications for the four initial residues 0, 1, 2, 3. These measurements have no wall-clock units.

| Index | Word | List | Encoded rows | Static bytes | Bytes needed for 224 lines | Enabled publications |
| ---: | --- | --- | ---: | ---: | ---: | --- |
| 0 | 86:8988 | 86:89B0 | 210 | 9 | 9 | 8, 7, 6, 5 |
| 1 | 86:898A | 86:89B9 | 211 | 9 | 9 | 4, 4, 4, 4 |
| 2 | 86:898C | 86:89C2 | 216 | 19 | 19 | 4, 4, 4, 4 |
| 3 | 86:898E | 86:89D5 | 217 | 29 | 29 | 4, 4, 4, 4 |
| 4 | 86:8990 | 86:89F2 | 221 | 53 | 53 | 4, 4, 4, 4 |
| 5 | 86:8992 | 86:8A27 | 225 | 93 | 90 | 4, 4, 4, 4 |
| 6 | 86:8994 | 86:8A84 | 224 | 81 | 80 | 4, 4, 4, 4 |
| 7 | 86:8996 | 86:8AD5 | 226 | 75 | 74 | 4, 4, 4, 4 |
| 8 | 86:8998 | 86:8B20 | 248 | 61 | 54 | 4, 4, 4, 4 |
| 9 | 86:899A | 86:8B5D | 244 | 59 | 54 | 4, 4, 4, 4 |
| 10 | 86:899C | 86:8B98 | 248 | 55 | 52 | 4, 4, 4, 4 |
| 11 | 86:899E | 86:8BCF | 240 | 51 | 50 | 4, 4, 4, 4 |
| 12 | 86:89A0 | 86:8C02 | 240 | 47 | 46 | 4, 4, 4, 4 |
| 13 | 86:89A2 | 86:8C31 | 240 | 43 | 42 | 4, 4, 4, 4 |
| 14 | 86:89A4 | 86:8C5C | 240 | 39 | 38 | 4, 4, 4, 4 |
| 15 | 86:89A6 | 86:8C83 | 240 | 35 | 34 | 4, 4, 4, 4 |
| 16 | 86:89A8 | 86:8CA6 | 245 | 35 | 34 | 4, 4, 4, 4 |
| 17 | 86:89AA | 86:8CC9 | 229 | 29 | 28 | 4, 4, 4, 4 |
| 18 | 86:89AC | 86:8CE6 | 229 | 25 | 24 | 4, 4, 4, 4 |
| 19 | 86:89AE | 86:8CFF | 229 | 21 | 20 | 0, 0, 0, 0 |

Only **819 bytes** of the direct tables receive credit. Stop at an earlier terminator or after the run containing the last requested row. The final list at $86:8CFF receives none. The controller writes its pointer at $80:A51A, then clears the flag at $80:A152 in the same visit. Sampling in between can expose that list only in the synthetic test with both $0B9D and $0BA0 clear. Either pending flag suppresses the ordinary update. The tests do not establish the interrupt phase required to display this final list.

The scene also uses channel zero. The last movement at $80:A1CA queues five rows. For each of the sixteen low armor nibbles, index `(armor & 1) | ((armor & 4) >> 1)` selects one of four 40-byte sources starting at $86:88E8. The [queue consumer](../native-code/x1/x1-service-8082c8.md) issues five eight-byte requests from consecutive addresses to VRAM words $5172, $5192, $51B2, $51D2 and $51F2. This step checks the channel start registers and drained cursor.

## X1 stage selection

Start at $80:BCF7 with D=$1E48. Stop at $80:BD33 and resume at $80:BDB4 after independent resource preparation. The stage order for bits $40 in the eight word slots starting at $1F88 maps to progress masks `01 80 04 08 10 40 20 02`. The [window builder](../native-code/x1/x1-shared-80c18d.md) runs before $80:BDC2 updates the modifier. The initial window therefore uses zero even on a cleared stage.

Check all 256 inventories against eight regular destinations at $80:BFCA. The 2,048 results include 1,024 with modifier $10 and 1,024 with zero. They produce 510 distinct rebuilt lists. The empty inventory cannot select a cleared destination and the full inventory cannot select an uncleared one. Each change is published through channel seven in mode $44, starting at $2126. The counts 16, 48, 48, 48, 48, 16 hold six four-byte requests from $86:9BA3 through $86:9BD6.

Four [additional channels](../native-code/x1/x1-shared-80c2ff.md) use the following indirect sources. Each group contains fourteen $90 runs. The data address resets on every run, so each group reads one 16-line pattern fourteen times.

| Step | Channels 6, 5, 4 to $210E, $2110, $2112 | Channel 3 to $2100 |
| ---: | --- | --- |
| 0 | 86:9EA2 × 32 bytes | 86:9FA2 × 16 bytes |
| 1 | 86:9EC2 × 32 bytes | 86:9FB2 × 16 bytes |
| 2 | 86:9EE2 × 32 bytes | 86:9FC2 × 16 bytes |
| 3 | 86:9F02 × 32 bytes | 86:9FD2 × 16 bytes |
| 4 | 86:9F22 × 32 bytes | 86:9FE2 × 16 bytes |
| 5 | 86:9F42 × 32 bytes | 86:9FF2 × 16 bytes |
| 6 | 86:9F62 × 32 bytes | 86:A002 × 16 bytes |
| 7 | 86:9F82 × 32 bytes | 86:A012 × 16 bytes |

Opening starts with step seven. The timer decrements before the test, expires every three visits and removes the four channels on visit 24. Closing starts at zero after $80:BF00. On visit 24 at $80:BF1F, the major state advances while step seven is still published. The controller probes supply the intervening exit condition directly.

### Board changes and channel zero

The same board update rebuilds the window while the [information panel](../native-code/x1/x1-shared-80c262.md) queues individual cells. The directional input sequences in x1.json visit all sixteen cells once per page. For every move, run $80:BCD1 through its return, including the [two sprite slots](../native-code/x1/x1-shared-818000.md). Between page routes use down, right, right to reach the next command cell. Run $80:BFE8 in isolation and service the channel requests at the explicit wait. This leaves the game scheduler outside the test.

Page four first requests a ten-row clear with twenty bytes per row. Each subsequent ordinary stream byte reaches the NMI as a two-byte request from $00:0604. A row break advances to the next row without a write. The first end marker leaves the pointer in place. Count visits from the next update after clearing.

| Stage | Source | Bytes including end | Cells sent | Row breaks | First end visit |
| ---: | --- | ---: | ---: | ---: | ---: |
| 1 | 86:9C27 | 77 | 67 | 9 | 222 |
| 2 | 86:9C74 | 83 | 73 | 9 | 240 |
| 3 | 86:9CC7 | 81 | 71 | 9 | 234 |
| 4 | 86:9D18 | 77 | 67 | 9 | 222 |
| 5 | 86:9D65 | 73 | 63 | 9 | 210 |
| 6 | 86:9DAE | 81 | 71 | 9 | 234 |
| 7 | 86:9DFF | 82 | 72 | 9 | 237 |
| 8 | 86:9E51 | 75 | 65 | 9 | 216 |

The receipt for these streams stops at $86:9E9B. It leaves the next six bytes open. Only nine of the sixteen palette-selector positions at $86:9C07 have reader evidence. The ninth comes from the completed board, with all eight flags set. The pause controls exercise fourteen [direct mode-one windows](../native-code/x1/x1-shared-808bcb.md) and the five [armor selectors](../native-code/x1/x1-shared-80c8db.md) independently.

## X2 and X3 fixed color

The [X2 replacement](../native-code/x2/x2-shared-15f95a.md) and [X3 phase ten](../native-code/x3/x3-shared-07fdd6.md) stage byte-identical 73-byte direct lists. Run the reset relocation in both games. In X2, enter $00:A361 with $D4=1, stop at $00:85F7, then select $D5=2 and $0A03=4 before $00:A4EE. In X3, supply phase ten, bounds (0, 255, 1, 158) and clock 128. Enter $00:AD02 with only the scheduler wait replaced. Both tests run $7E:2156 and $7E:2314 through the publication ending immediately before $7E:232B.

| Game | Setup | Table | Enabled mask | Bytes staged | Bytes published | Rows covered | Adjacent count |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| X2 | 15:F979 | 06:DD4F | `C0` | 73 | 64 | 213 | 56 |
| X3 | 07:FDD6 | 06:D030 | `40` | 73 | 64 | 213 | 127 |

The CPU reads all 73 source bytes. Its 80-byte publication copies $0952..09A1 to $0902..0951. Channel six starts sixteen bytes into that block at $0912. The next descriptor after 213 rows therefore comes from $0952, where the existing staging data disables all three component selections. Each component keeps its previous setting. Interpreting the uncropped ROM list instead would change the result on rows **213–223** in both 224-row projections. Only a hardware trace can establish the visible outcome.

## XSharp checks and limits

[SnesHdmaTable.Decode](../../../XSharpShared/Graphics/Snes/SnesHdmaTable.cs) handles direct tables. [X1PauseMenuRaster](../../../XSharpShared/Engine/Menus/X1PauseMenuRaster.cs) uses it for the cursor. Indirect sources and partial component updates require the table bank, address reset and per-component retention described here. [SnesWindowColorFrame.Configure](../../../XSharpShared/Graphics/Snes/SnesWindowColorFrame.cs) accepts one fixed RGB triple per configuration. The controls here can change it within a frame. [GameManager](../../../XSharp/Engine/Games/GameManager.cs) can load a stage selection level, which alone does not establish the three-visit panel cadence. These are code comparisons. No managed rendering was measured.

Use `python -B tools/parity/native_hdma_tables.py` to check the files. Add `--write` to regenerate. The default isolates $80:C262 on unchanged panel visits. Use `--execute-all` to repeat the full $80:BCD1 controller between moves as well. Both modes must produce identical reports. No table payloads, tiles or colors are exported.
