# X1 — Stage 09 actor $66, encounter phases and the Arm Parts decision

On X1 USA 1.0, $80:F9BF selects $80:FBC5 and the long call to $88:D1B1. All 581 type 3 tuples from 13 event streams agree with the placement inventory. Its sole $66 row is stage $09 index 45, column 76 at $85:9E43, parameter $06 and integer position (2432,1424). The controller immediately replaces both coordinates. Parameter $06 runs a timed sequence when encounter state is zero. The same controller has distinct dynamic entries. The type 1 actor $41 can create $66/00 and actor $67 can request $66/08. Encounter state two overrides any of these with phase $0E. The latter compares the Arm Parts mask before choosing a window and checks it again 60 updates after the final sequence flag, granting the upgrade only when absent. The stage code separately coordinates actors $67 and $69 via $1F40, $1F42 and $1F7D. XSharp's BaseEngine routes X1 $66 to AddVile but passes only Origin to its entity. The subtype-dependent behavior here and the empty Vile subclass do not establish that character identification. A scripted encounter role is directly supported by control flow. The ordinary effect pass follows the body pass. The separate $41 producer is stage nine row 37 at $85:9E08, and the $67 partner is row 48 at $85:9E5B. The final $42 effect temporarily uses $66 as a search key instead of creating another actor.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $66 direct page, $40-byte record | +$00 | 1 | Activity byte. The walker skips zero. | `80:D508` |
| Actor $66 direct page, $40-byte record | +$01 | 1 | Outer offsets zero initialize, two active, four release. | `88:D1B1`, `88:D347`, `88:D364`, `88:D3B6`, `88:D7E8`, `82:827F` |
| Actor $66 direct page, $40-byte record | +$02 | 1 | Raw phase offset. Paths are 00 to 02 to 04, standalone 06, and 08 to 0A to 0C to 0E. State two of $1F7D forces 0E at initialization. | `88:D206`, `88:D211`, `88:D214`, `88:D277`, `88:D2FC`, `88:D41F`, `88:D528`, `88:D65C` |
| Actor $66 direct page, $40-byte record | +$03 | 1 | Inner byte offset. Each phase owns a different bank-local word table. | `88:D238`, `88:D280`, `88:D301`, `88:D352`, `88:D3C7`, `88:D424`, `88:D531`, `88:D672` |
| Actor $66 direct page, $40-byte record | +$05 | 2 | Integer X, forced to $0880 on entry, then $0A80 for placement, $0B60 for phase eight or $0BE4 in the last phase. | `80:D548`, `88:D1FB`, `88:D36D`, `88:D371`, `88:D3DD`, `88:D694` |
| Actor $66 direct page, $40-byte record | +$08 | 2 | Integer Y word. Phase-specific writes leave the fractional byte at +$07 outside the write. | `80:D54C`, `88:D200`, `88:D3E2`, `88:D48C`, `88:D699` |
| Actor $66 direct page, $40-byte record | +$0A | 1 | Type 3 selector $66. | `80:D556` |
| Actor $66 direct page, $40-byte record | +$0B | 1 | Unscaled phase parameter, observed as zero and eight from producers and six in the sole stage placement. | `88:D204` |
| Actor $66 direct page, $40-byte record | +$0E | 1 | The walker clears the upper marker bit before the camera submission service. | `80:D554`, `88:D223` |
| Actor $66 direct page, $40-byte record | +$0F | 1 | Bit seven is the sequence status gate. | `88:D271`, `88:D450`, `88:D78C` |
| Actor $66 direct page, $40-byte record | +$10 | 1 | Record key explicitly set to $51. | `88:D1CF` |
| Actor $66 direct page, $40-byte record | +$11 | 1 | Low six bits survive the common tail. The saved mask replaces the two upper bits. | `88:D1BA`, `88:D1C0` |
| Actor $66 direct page, $40-byte record | +$12 | 1 | Submission selector six. | `88:D1D5` |
| Actor $66 direct page, $40-byte record | +$1A | 2 | Signed 8.8 horizontal velocity. Integer four on departure, minus half on the jump, plus two in the later motion. | `88:D312`, `88:D316`, `88:D45D`, `88:D62E` |
| Actor $66 direct page, $40-byte record | +$1C | 2 | Signed upward velocity in 8.8 units. The jump tests the high byte after acceleration. | `88:D249`, `88:D24D`, `88:D462`, `88:D474`, `88:D633` |
| Actor $66 direct page, $40-byte record | +$1E | 2 | Low byte is subtracted from upward speed and the high byte from horizontal speed by $82:8174. | `88:D1F6`, `88:D467`, `88:D638` |
| Actor $66 direct page, $40-byte record | +$20 | 2 | Terrain descriptor pointer $86:D7BD under the default DBR. | `88:D1EC` |
| Actor $66 direct page, $40-byte record | +$22 | 2 | Previous integer X. | `80:D54A` |
| Actor $66 direct page, $40-byte record | +$24 | 2 | Previous integer Y. | `80:D54E` |
| Actor $66 direct page, $40-byte record | +$27 | 1 | Initial value $7F. These script phases do not branch on its depletion. | `88:D1E1` |
| Actor $66 direct page, $40-byte record | +$30 | 1 | Initialized to six together with +$12. | `88:D1D7` |
| Actor $66 direct page, $40-byte record | +$31 | 2 | Second pointer, $85:A96E. The conditional lookup at $84:8FFE uses a temporary DBR of $85. | `88:D1F1`, `88:D1B6` |
| Actor $66 direct page, $40-byte record | +$33 | 1 | Upper flag mask initialized to $40, cleared at phases eight and $0E. | `88:D1BE`, `88:D1DB`, `88:D3E6`, `88:D689` |
| Actor $66 direct page, $40-byte record | +$34 | 1 | Reused byte timer, with seeds 80, one then table delays, 120, 255, 192 and 60 in the respective phases. | `88:D31E`, `88:D37F`, `88:D3C0`, `88:D513`, `88:D552`, `88:D5CA`, `88:D79E` |
| Actor $66 direct page, $40-byte record | +$35 | 1 | Byte offset into timed pairs, even values zero to twenty including the sentinel. | `88:D373`, `88:D3AB`, `88:D3C2`, `88:D3C4` |
| Actor $66 direct page, $40-byte record | +$36 | 1 | Independent 180-visit timer used only by the stage-row sequence. | `88:D383`, `88:D39B`, `88:D39F` |
| Actor $66 direct page, $40-byte record | +$3B | 1 | Bit five disables the common terrain call during departure and the final phase. | `88:D1E3`, `88:D219`, `88:D31A`, `88:D68D` |
| Actor $66 direct page, $40-byte record | +$3C | 1 | Cached dialogue byte, compared against $1F3D before refresh. | `88:D292`, `88:D2D5`, `88:D497`, `88:D4E0`, `88:D727`, `88:D76C` |
| Actor $66 direct page, $40-byte record | +$3D | 1 | Ramp from one to 31 on even scheduler ticks. | `88:D5C3`, `88:D5D4`, `88:D5DA` |
| Ordinary data bank $86 | $D7C7 | 21 | Ten two-byte command and delay pairs followed by a single $FF sentinel at $D7DB. Only the first byte of the sentinel is read. | `88:D3AD`, `88:D3BD` |
| Shared low RAM | $0040 | 1 | Zero releases the group-job wait. | `88:D661`, `80:B09C` |
| Shared low RAM | $0B9C | 1 | Counter sampled through masks $1F and one. | `88:D555`, `88:D5CD`, `88:D643` |
| Shared low RAM | $0BAD | 2 | Integer player X. Tested against 2304 on the placed route and 3000 during the last phase. | `88:D38C`, `88:D6A6` |
| Shared low RAM | $0BD3 | 1 | Player ground bit two. | `88:D701` |
| Shared low RAM | $1E5E | 2 | Camera target compared with $1E56. | `88:D6F1`, `88:D719` |
| Shared low RAM | $1F08 | 1 | Group selector ten. | `88:D610` |
| Shared low RAM | $1F2C | 1 | Bit seven gates the waits following window creation. | `88:D2F5`, `88:D500`, `88:D7A3`, `83:F75D`, `83:F625`, `88:DBD9` |
| Shared low RAM | $1F3C | 1 | Dialogue phase. Two selects the close paths. Three then four control the encounter synchronization. | `88:D2BE`, `88:D3F6`, `88:D402`, `88:D4C9`, `88:D755` |
| Shared low RAM | $1F3D | 1 | Dialogue change byte cached at actor +$3C. | `88:D28F`, `88:D2D2`, `88:D494`, `88:D4DD`, `88:D724`, `88:D769` |
| Shared low RAM | $1F40 | 1 | Nonzero allows actor $66 to progress from phase eight. | `88:D418`, `83:EE3F` |
| Shared low RAM | $1F42 | 1 | Incremented on the group job gate before attempting $69. | `88:D66A`, `83:EE47` |
| Shared low RAM | $1F7D | 1 | Encounter marker. Zero permits the placed sequence, one shortcuts dynamic phase eight, two overrides initialization and three marks completion. | `88:D208`, `88:D35D`, `88:D3E8`, `88:D7FA`, `83:E7EC`, `83:E933`, `88:DB19`, `88:DBE4` |
| Shared low RAM | $1F81 | 1 | Separate completion byte set to two. | `88:D7FF` |
| Shared low RAM | $1F99 | 1 | Mask $02 denotes Arm Parts. Both selector choice and reward logic check it, then the grant sets it by TSB. | `88:D73F`, `88:D7B9`, `88:D7CE` |
| Effect $41 direct page, $20-byte record | +$01 | 1 | Zero through eight prepare the dynamic $66/00 request. State $0A follows it. | `88:E3DE`, `88:E430`, `88:E448`, `88:E479`, `88:E49F`, `88:E4E3` |
| Effect $41 direct page, $20-byte record | +$0A | 1 | The temporary $69 is used only for default lookup. The later $66 store at $88:E4C7 targets a separate actor slot. | `88:E424`, `88:E42C` |
| Effect $41 direct page, $20-byte record | +$0C | 1 | Producer waits four then sixty decrements. Each zero is recognized on a later visit because the test precedes the decrement. | `88:E47D`, `88:E4A3`, `88:E4B3`, `88:E4B7` |
| Type 3 slot selected by X16 | +$00 | 1 | Activity incremented on the $66/00, $66/08, $69 and $3C paths, respectively. The first of these lacks a failure branch. | `88:E4C2`, `83:EF25`, `88:D80E`, `88:D841` |
| Type 3 slot selected by X16 | +$0A | 1 | Separate identity stores for the two ways to create $66, its next actor and its dialogue companion. | `88:E4C7`, `83:EF2A`, `88:D813`, `88:D846` |
| Type 3 slot selected by X16 | +$0B | 1 | Zero for the $41 producer and eight for $67. Dialogue companion creation copies its own caller parameter. | `88:E4CA`, `83:EF2F`, `88:D84C` |
| Dialogue companion $3C direct page | +$02 | 1 | One-time activation flag, incremented once the shared dialogue state is nonzero. | `87:AD03`, `87:AD0D`, `87:AD2F`, `87:AD39` |
| Dialogue companion $3C direct page | +$0B | 1 | Parameter selects both the camera-relative origin and a code-table index. | `87:ABBC`, `87:ABF9` |
| Dialogue companion $3C direct page | +$33 | 1 | Subtype six snapshots the dialogue byte here. | `87:AD3E` |
| Window $2A short record addressed by X | +$06 | 1 | Window parameter copied from $0008. Actor $66 supplies $15, $14 or the Arm Parts choice $1C/$1D. | `83:F778`, `83:F77B` |
| Effect $42 direct page | +$0A | 1 | Temporary search key $66 is compared against all body IDs. The effect restores $42 before testing the result. | `88:D891`, `84:A1E2`, `88:D899` |
| Actor $66 direct page, $40-byte record | +$2B | 1 | Bit two of the terrain response gates the landing. The common active terrain call is later in the same dispatch. | `88:D25C`, `88:D260`, `88:D21F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `85:82D4` | `E8 9C` | `85` | `85:9CE8` | `80:DB9D` | Stage $09 event stream. DBR $85 is installed at $80:DB95 and X holds twice the stage index. |
| `80:F9BF` | `C5 FB` | `80` | `80:FBC5` | `80:D55A` | Type 3 ID $66 at byte offset CC hex, one word in the program bank. |
| `88:D1C3` | `C9 D1` | `88` | `88:D1C9` | `88:D1B3` | Outer state initialize at byte offset 00 hex, one word in the program bank. |
| `88:D1C5` | `14 D2` | `88` | `88:D214` | `88:D1B3` | Outer state active at byte offset 02 hex, one word in the program bank. |
| `88:D1C7` | `03 D8` | `88` | `88:D803` | `88:D1B3` | Outer state release at byte offset 04 hex, one word in the program bank. |
| `88:D228` | `38 D2` | `88` | `88:D238` | `88:D216` | Phase fall at byte offset 00 hex, one word in the program bank. |
| `88:D22A` | `80 D2` | `88` | `88:D280` | `88:D216` | Phase first window at byte offset 02 hex, one word in the program bank. |
| `88:D22C` | `01 D3` | `88` | `88:D301` | `88:D216` | Phase departure at byte offset 04 hex, one word in the program bank. |
| `88:D22E` | `52 D3` | `88` | `88:D352` | `88:D216` | Phase placed sequence at byte offset 06 hex, one word in the program bank. |
| `88:D230` | `C7 D3` | `88` | `88:D3C7` | `88:D216` | Phase wait for partner at byte offset 08 hex, one word in the program bank. |
| `88:D232` | `24 D4` | `88` | `88:D424` | `88:D216` | Phase jump and second window at byte offset 0A hex, one word in the program bank. |
| `88:D234` | `31 D5` | `88` | `88:D531` | `88:D216` | Phase group request at byte offset 0C hex, one word in the program bank. |
| `88:D236` | `72 D6` | `88` | `88:D672` | `88:D216` | Phase Arm Parts decision at byte offset 0E hex, one word in the program bank. |
| `88:D23D` | `43 D2` | `88` | `88:D243` | `88:D23A` | Fall at byte offset 00 hex, one word in the program bank. |
| `88:D23F` | `5C D2` | `88` | `88:D25C` | `88:D23A` | Fall at byte offset 02 hex, one word in the program bank. |
| `88:D241` | `71 D2` | `88` | `88:D271` | `88:D23A` | Fall at byte offset 04 hex, one word in the program bank. |
| `88:D285` | `8B D2` | `88` | `88:D28B` | `88:D282` | First dialogue at byte offset 00 hex, one word in the program bank. |
| `88:D287` | `BE D2` | `88` | `88:D2BE` | `88:D282` | First dialogue at byte offset 02 hex, one word in the program bank. |
| `88:D289` | `F5 D2` | `88` | `88:D2F5` | `88:D282` | First dialogue at byte offset 04 hex, one word in the program bank. |
| `88:D306` | `0C D3` | `88` | `88:D30C` | `88:D303` | Departure at byte offset 00 hex, one word in the program bank. |
| `88:D308` | `27 D3` | `88` | `88:D327` | `88:D303` | Departure at byte offset 02 hex, one word in the program bank. |
| `88:D30A` | `36 D3` | `88` | `88:D336` | `88:D303` | Departure at byte offset 04 hex, one word in the program bank. |
| `88:D357` | `5D D3` | `88` | `88:D35D` | `88:D354` | Placed route at byte offset 00 hex, one word in the program bank. |
| `88:D359` | `8A D3` | `88` | `88:D38A` | `88:D354` | Placed route at byte offset 02 hex, one word in the program bank. |
| `88:D35B` | `9B D3` | `88` | `88:D39B` | `88:D354` | Placed route at byte offset 04 hex, one word in the program bank. |
| `88:D3CC` | `D4 D3` | `88` | `88:D3D4` | `88:D3C9` | Partner synchronization at byte offset 00 hex, one word in the program bank. |
| `88:D3CE` | `F6 D3` | `88` | `88:D3F6` | `88:D3C9` | Partner synchronization at byte offset 02 hex, one word in the program bank. |
| `88:D3D0` | `02 D4` | `88` | `88:D402` | `88:D3C9` | Partner synchronization at byte offset 04 hex, one word in the program bank. |
| `88:D3D2` | `18 D4` | `88` | `88:D418` | `88:D3C9` | Partner synchronization at byte offset 06 hex, one word in the program bank. |
| `88:D429` | `37 D4` | `88` | `88:D437` | `88:D426` | Jump and second dialogue at byte offset 00 hex, one word in the program bank. |
| `88:D42B` | `50 D4` | `88` | `88:D450` | `88:D426` | Jump and second dialogue at byte offset 02 hex, one word in the program bank. |
| `88:D42D` | `70 D4` | `88` | `88:D470` | `88:D426` | Jump and second dialogue at byte offset 04 hex, one word in the program bank. |
| `88:D42F` | `83 D4` | `88` | `88:D483` | `88:D426` | Jump and second dialogue at byte offset 06 hex, one word in the program bank. |
| `88:D431` | `C9 D4` | `88` | `88:D4C9` | `88:D426` | Jump and second dialogue at byte offset 08 hex, one word in the program bank. |
| `88:D433` | `00 D5` | `88` | `88:D500` | `88:D426` | Jump and second dialogue at byte offset 0A hex, one word in the program bank. |
| `88:D435` | `22 D5` | `88` | `88:D522` | `88:D426` | Jump and second dialogue at byte offset 0C hex, one word in the program bank. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Ordinary body dispatch. |
| `80:FBC6` | `B1 D1 88` | encoded | `88:D1B1` | `80:FBC5` | Long-call bridge to the assigned actor. |
| `88:D1CA` | `7D 82 82` | encoded | `82:827D` | `88:D1C9` | Common defaults at byte index 2 times (ID minus 1). |
| `88:D1B7` | `CA 8F 84` | encoded | `84:8FCA` | `88:D1B6` | Shared post-state service. |
| `88:D220` | `BE 91 84` | encoded | `84:91BE` | `88:D21F` | Shared terrain solver unless +$3B bit five is set. |
| `88:D224` | `B4 80 82` | encoded | `82:80B4` | `88:D223` | Camera-relative submission. |
| `88:D26D` | `5D 82 82` | encoded | `82:825D` | `88:D26C` | Vertical integration without acceleration. |
| `88:D2B4` | `4A F7 83` | encoded | `83:F74A` | `88:D2B3` | First window allocation. |
| `88:D2BA` | `38 D8 88` | encoded | `88:D838` | `88:D2B9` | Companion request with parameter eight. |
| `88:D342` | `FE 9F 84` | encoded | `84:9FFE` | `88:D341` | Release scripted player state. |
| `88:D34A` | `3E 82 82` | encoded | `82:823E` | `88:D349` | Horizontal integration only. |
| `88:D386` | `E6 9F 84` | encoded | `84:9FE6` | `88:D385` | Install scripted player state. |
| `88:D3A4` | `FE 9F 84` | encoded | `84:9FFE` | `88:D3A3` | Player timer expiration. |
| `88:D3BA` | `A2 88 80` | encoded | `80:88A2` | `88:D3B9` | Register-preserving command service. |
| `88:D471` | `74 81 82` | encoded | `82:8174` | `88:D470` | Full motion integration. |
| `88:D4B9` | `4A F7 83` | encoded | `83:F74A` | `88:D4B8` | Second window allocation. |
| `88:D4BF` | `38 D8 88` | encoded | `88:D838` | `88:D4BE` | Companion request with parameter five. |
| `88:D536` | `44 D5` | `88` | `88:D544` | `88:D533` | Group phase at byte offset 00 hex, one word in the program bank. |
| `88:D538` | `55 D5` | `88` | `88:D555` | `88:D533` | Group phase at byte offset 02 hex, one word in the program bank. |
| `88:D53A` | `94 D5` | `88` | `88:D594` | `88:D533` | Group phase at byte offset 04 hex, one word in the program bank. |
| `88:D53C` | `CD D5` | `88` | `88:D5CD` | `88:D533` | Group phase at byte offset 06 hex, one word in the program bank. |
| `88:D53E` | `43 D6` | `88` | `88:D643` | `88:D533` | Group phase at byte offset 08 hex, one word in the program bank. |
| `88:D540` | `5A D6` | `88` | `88:D65A` | `88:D533` | Group phase at byte offset 0A hex, one word in the program bank. |
| `88:D542` | `61 D6` | `88` | `88:D661` | `88:D533` | Group phase at byte offset 0C hex, one word in the program bank. |
| `88:D677` | `85 D6` | `88` | `88:D685` | `88:D674` | Final phase at byte offset 00 hex, one word in the program bank. |
| `88:D679` | `A4 D6` | `88` | `88:D6A4` | `88:D674` | Final phase at byte offset 02 hex, one word in the program bank. |
| `88:D67B` | `01 D7` | `88` | `88:D701` | `88:D674` | Final phase at byte offset 04 hex, one word in the program bank. |
| `88:D67D` | `14 D7` | `88` | `88:D714` | `88:D674` | Final phase at byte offset 06 hex, one word in the program bank. |
| `88:D67F` | `55 D7` | `88` | `88:D755` | `88:D674` | Final phase at byte offset 08 hex, one word in the program bank. |
| `88:D681` | `8C D7` | `88` | `88:D78C` | `88:D674` | Final phase at byte offset 0A hex, one word in the program bank. |
| `88:D683` | `B5 D7` | `88` | `88:D7B5` | `88:D674` | Final phase at byte offset 0C hex, one word in the program bank. |
| `88:D5B4` | `FC AD` | `88` | `88:ADFC` | `88:D5B3` | Clear staging workspace, M16 and X16. |
| `88:D5C6` | `92 AD` | `88` | `88:AD92` | `88:D5C5` | Initial staging helper. |
| `88:D614` | `87 B0 80` | encoded | `80:B087` | `88:D613` | Request group ten. |
| `88:D61D` | `92 AD` | `88` | `88:AD92` | `88:D61C` | Return via the first staging helper. |
| `88:D63D` | `74 81 82` | encoded | `82:8174` | `88:D63C` | Both axes integrate with acceleration. |
| `88:D641` | `B9 AD` | `88` | `88:ADB9` | `88:D640` | Return via the second staging helper. |
| `88:D66E` | `08 D8 88` | encoded | `88:D808` | `88:D66D` | The group's single actor $69 request. |
| `88:D6B7` | `E6 9F 84` | encoded | `84:9FE6` | `88:D6B6` | Enter scripted player state $1E. |
| `88:D710` | `26 A0 84` | encoded | `84:A026` | `88:D70F` | Player state $3C after ground contact. |
| `88:D74B` | `4A F7 83` | encoded | `83:F74A` | `88:D74A` | Window selected by the current Arm Parts flag. |
| `88:D751` | `38 D8 88` | encoded | `88:D838` | `88:D750` | Companion parameter six. |
| `88:D7A1` | `27 D8` | `88` | `88:D827` | `88:D7A0` | Jump to the effect allocator without another return link. |
| `88:D7C1` | `FE 9F 84` | encoded | `84:9FFE` | `88:D7C0` | Release scripted state for an already-equipped player. |
| `88:D7E3` | `38 A0 84` | encoded | `84:A038` | `88:D7E2` | Player state $40 on grant. |
| `88:D804` | `98 83 82` | encoded | `82:8398` | `88:D803` | Actor release. |
| `88:D809` | `21 83 82` | encoded | `82:8321` | `88:D808` | Body allocator for $69. |
| `88:D828` | `D3 82 82` | encoded | `82:82D3` | `88:D827` | Short effect allocator for $42. |
| `88:D83C` | `21 83 82` | encoded | `82:8321` | `88:D83B` | Body allocator for $3C. |
| `80:F96B` | `F3 FA` | `80` | `80:FAF3` | `80:D55A` | Linked type 3 actor at byte offset 78 hex, one word in the program bank. |
| `80:F9C1` | `CA FB` | `80` | `80:FBCA` | `80:D55A` | Linked type 3 actor at byte offset CE hex, one word in the program bank. |
| `80:F9C5` | `D4 FB` | `80` | `80:FBD4` | `80:D55A` | Linked type 3 actor at byte offset D2 hex, one word in the program bank. |
| `80:F451` | `90 F5` | `80` | `80:F590` | `80:D36F` | Linked short effect at byte offset 82 hex, one word in the program bank. |
| `80:F453` | `95 F5` | `80` | `80:F595` | `80:D36F` | Linked short effect at byte offset 84 hex, one word in the program bank. |
| `88:E3FA` | `0A E4` | `88` | `88:E40A` | `88:E3E0` | Effect $41 state at byte offset 00 hex, one word in the program bank. |
| `88:E3FC` | `43 E4` | `88` | `88:E443` | `88:E3E0` | Effect $41 state at byte offset 02 hex, one word in the program bank. |
| `88:E3FE` | `63 E4` | `88` | `88:E463` | `88:E3E0` | Effect $41 state at byte offset 04 hex, one word in the program bank. |
| `88:E400` | `93 E4` | `88` | `88:E493` | `88:E3E0` | Effect $41 state at byte offset 06 hex, one word in the program bank. |
| `88:E402` | `B3 E4` | `88` | `88:E4B3` | `88:E3E0` | Effect $41 state at byte offset 08 hex, one word in the program bank. |
| `88:E404` | `EA E4` | `88` | `88:E4EA` | `88:E3E0` | Effect $41 state at byte offset 0A hex, one word in the program bank. |
| `88:E406` | `13 E5` | `88` | `88:E513` | `88:E3E0` | Effect $41 state at byte offset 0C hex, one word in the program bank. |
| `88:E408` | `32 E5` | `88` | `88:E532` | `88:E3E0` | Effect $41 state at byte offset 0E hex, one word in the program bank. |
| `83:E7E6` | `EC E7` | `83` | `83:E7EC` | `83:E7E3` | Partner $67 outer state at byte offset 00 hex, one word in the program bank. |
| `83:E7E8` | `5E E8` | `83` | `83:E85E` | `83:E7E3` | Partner $67 outer state at byte offset 02 hex, one word in the program bank. |
| `83:E7EA` | `51 EE` | `83` | `83:EE51` | `83:E7E3` | Partner $67 outer state at byte offset 04 hex, one word in the program bank. |
| `88:DAD8` | `E0 DA` | `88` | `88:DAE0` | `88:DAD5` | Actor $69 outer state at byte offset 00 hex, one word in the program bank. |
| `88:DADA` | `30 DB` | `88` | `88:DB30` | `88:DAD5` | Actor $69 outer state at byte offset 02 hex, one word in the program bank. |
| `88:DB3C` | `D9 DB` | `88` | `88:DBD9` | `88:DB32` | Actor $69 window wait at byte offset 06 hex, one word in the program bank. |
| `88:D857` | `5D D8` | `88` | `88:D85D` | `88:D854` | Effect $42 state at byte offset 00 hex, one word in the program bank. |
| `88:D859` | `7F D8` | `88` | `88:D87F` | `88:D854` | Effect $42 state at byte offset 02 hex, one word in the program bank. |
| `88:D85B` | `8F D8` | `88` | `88:D88F` | `88:D854` | Effect $42 state at byte offset 04 hex, one word in the program bank. |
| `87:ABA8` | `AE AB` | `87` | `87:ABAE` | `87:ABA5` | Companion $3C state at byte offset 00 hex, one word in the program bank. |
| `87:ABAA` | `F9 AB` | `87` | `87:ABF9` | `87:ABA5` | Companion $3C state at byte offset 02 hex, one word in the program bank. |
| `87:ABAC` | `CC AD` | `87` | `87:ADCC` | `87:ABA5` | Companion $3C state at byte offset 04 hex, one word in the program bank. |
| `87:AC0A` | `03 AD` | `87` | `87:AD03` | `87:ABFD` | Companion parameter at byte offset 0A hex, one word in the program bank. |
| `87:AC0C` | `2F AD` | `87` | `87:AD2F` | `87:ABFD` | Companion parameter at byte offset 0C hex, one word in the program bank. |
| `87:AC10` | `03 AD` | `87` | `87:AD03` | `87:ABFD` | Companion parameter at byte offset 10 hex, one word in the program bank. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Ordinary type 3 scan. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Later effect scan. |
| `80:F591` | `DE E3 88` | encoded | `88:E3DE` | `80:F590` | Effect $41 producer. |
| `88:E427` | `7D 82 82` | encoded | `82:827D` | `88:E426` | Common defaults using temporary ID $69. |
| `88:E4BF` | `21 83 82` | encoded | `82:8321` | `88:E4BE` | Request the slot for $66/00. |
| `80:FBCB` | `E1 E7 83` | encoded | `83:E7E1` | `80:FBCA` | Partner $67. |
| `83:E805` | `1F EF` | `83` | `83:EF1F` | `83:E804` | Re-entry request for $66/08. |
| `83:E808` | `08 D8 88` | encoded | `88:D808` | `83:E807` | Re-entry request for $69. |
| `83:E856` | `1F EF` | `83` | `83:EF1F` | `83:E855` | Ordinary request for $66/08. |
| `83:EF20` | `21 83 82` | encoded | `82:8321` | `83:EF1F` | Body allocator for partner creation. |
| `80:FBD5` | `D3 DA 88` | encoded | `88:DAD3` | `80:FBD4` | Dynamic actor $69. |
| `80:F596` | `52 D8 88` | encoded | `88:D852` | `80:F595` | Final effect $42. |
| `88:D894` | `D0 A1 84` | encoded | `84:A1D0` | `88:D893` | Temporary ID query. |
| `88:D89F` | `98 83 82` | encoded | `82:8398` | `88:D89E` | Effect release without matching actor. |
| `80:FAF4` | `A3 AB 87` | encoded | `87:ABA3` | `80:FAF3` | Dialogue companion $3C. |
| `83:F74B` | `D3 82 82` | encoded | `82:82D3` | `83:F74A` | Allocate the window as a short effect. |
| `80:B088` | `8B B0` | `80` | `80:B08B` | `80:B087` | Start the group job. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Startup establishes the ordinary data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load $86 on the byte path.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install DBR. This is the bank of ordinary absolute data references such as $D7C7, independent of the $88 program bank.
```

### 80:DB92

Event directory uses a separate data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Install $85 for event lookup.
80:DB96   8   8   LDA $1F7A         ; Read the stage selector.
80:DB99   8   8   ASL A             ; Double it for a two-byte entry.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; The word at $85:82D4 selects $85:9CE8 for stage nine.
80:DBA0  16   8   STA $10           ; Save the local address in page zero.
```

### 80:D500

Ordinary forward scan of fifteen actor records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Install direct page at the actor address.
80:D506  16   8   SEP #$30          ; Enter the activity test with byte widths.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip empty records.
80:D50C   8   8   JSR $D546         ; Dispatch the active actor.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Add $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Continue below $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Snapshot the current position and dispatch an ID through a bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the integer X word at +$22.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save Y at +$24.
80:D550  16   8   SEP #$20          ; Restore M8 before accessing the individual fields.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit seven of the per-pass marker.
80:D556   8   8   LDA $0A           ; $66 doubled in an eight-bit index gives $CC.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; $F8F3 plus $CC selects the bank-local bridge word. ID zero has its own entry.
```

### 80:FBC5

The assigned type 3 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC5   8   8   JSL $88D1B1       ; Call bank $88 with M8 and X8, preserving the direct-page actor context.
80:FBC9   8   8   RTS               ; Return to the short-call walker.
```

### 88:D1B1

Outer actor state is already a byte offset, unlike the doubled ID.

```asm
; Source    M   X   Instruction       Interpretation
88:D1B1   8   8   LDX $01
88:D1B3   8   8   JSR ($D1C3,X)     ; Select initialization, active handling or release from three words.
88:D1B6   8   8   JSL $848FCA       ; Call the post-state service even on release. The service checks +$17 bit seven before looking up the +$31 pointer.
88:D1BA   8   8   LDA $11
88:D1BC   8   8   AND #$3F          ; Discard the upper two live flag bits.
88:D1BE   8   8   ORA $33           ; Merge the saved mask from +$33.
88:D1C0   8   8   STA $11           ; Write the recombined byte after the service.
88:D1C2   8   8   RTL
```

### 88:D1C9

Initialize dimensions, fixed position and initial phase.

```asm
; Source    M   X   Instruction       Interpretation
88:D1C9   8   8   JSL $82827D       ; The shared default loader sets +$01 to two and resets the velocities.
88:D1CD   8   8   LDA #$51
88:D1CF   8   8   STA $10           ; Override the record key with $51.
88:D1D1   8   8   STZ $18
88:D1D3   8   8   LDA #$06
88:D1D5   8   8   STA $12           ; Store six at +$12 and +$30.
88:D1D7   8   8   STA $30
88:D1D9   8   8   LDA #$40
88:D1DB   8   8   STA $33           ; Save mask $40.
88:D1DD   8   8   STZ $2F
88:D1DF   8   8   LDA #$7F
88:D1E1   8   8   STA $27           ; Seed +$27 with $7F. The controller itself has no ordinary HP-driven state transition.
88:D1E3   8   8   STZ $3B           ; Clear the local terrain bypass flags.
88:D1E5   8   8   STZ $17
88:D1E7   8   8   REP #$20
88:D1E9  16   8   LDA #$D7BD
88:D1EC  16   8   STA $20           ; Store descriptor word $D7BD. The ordinary data bank is $86, so $88:D7BD is unrelated code.
88:D1EE  16   8   LDA #$A96E
88:D1F1  16   8   STA $31           ; Store $A96E at +$31. The conditional indirect access at $84:8FFE follows PEA $8685 and PLB, so DBR is $85 for the lookup.
88:D1F3  16   8   LDA #$0040
88:D1F6  16   8   STA $1E           ; Seed vertical acceleration $40 and horizontal acceleration zero.
88:D1F8  16   8   LDA #$0880
88:D1FB  16   8   STA $05           ; Force X to 2176 even for the stage row at 2432.
88:D1FD  16   8   LDA #$0500
88:D200  16   8   STA $08           ; Force Y to 1280.
88:D202  16   8   SEP #$20
88:D204   8   8   LDA $0B
88:D206   8   8   STA $02           ; Copy the parameter directly to the phase byte, with no doubling or range check.
88:D208   8   8   LDA $1F7D
88:D20B   8   8   CMP #$02
88:D20D   8   8   BNE $88:D213      ; Only encounter value two overrides the parameter.
88:D20F   8   8   LDA #$0E
88:D211   8   8   STA $02           ; Force the last phase, $0E. Even a newly placed $66/06 can take this route.
88:D213   8   8   RTS
```

### 88:D214

Dispatch an active phase before testing terrain.

```asm
; Source    M   X   Instruction       Interpretation
88:D214   8   8   LDX $02
88:D216   8   8   JSR ($D228,X)     ; Eight even byte offsets run from zero to $0E.
88:D219   8   8   LDA $3B
88:D21B   8   8   BIT #$20
88:D21D   8   8   BNE $88:D223      ; Skip terrain when bit five of +$3B is set.
88:D21F   8   8   JSL $8491BE       ; Resolve terrain after the phase. The initial fall reads the previously computed contact flags.
88:D223   8   8   JSL $8280B4       ; Always call the camera submission gate on this active tail.
88:D227   8   8   RTS
```

### 88:D238

Phase zero, the dynamic fall route.

```asm
; Source    M   X   Instruction       Interpretation
88:D238   8   8   LDX $03
88:D23A   8   8   JMP ($D23D,X)     ; Three substate words indexed by +$03.
```

### 88:D243

Begin a fixed-speed descent.

```asm
; Source    M   X   Instruction       Interpretation
88:D243   8   8   LDA #$02
88:D245   8   8   STA $03           ; Select substate two.
88:D247   8   8   LDA #$00
88:D249   8   8   STA $1C
88:D24B   8   8   LDA #$F8
88:D24D   8   8   STA $1D           ; Store $F800 across +$1C..1D, so subtracting it moves Y down eight pixels.
88:D24F   8   8   LDA #$0E
88:D251   8   8   JSL $8088A2
88:D255   8   8   LDA #$0E
88:D257   8   8   JSL $848F07       ; Select sequence $0E.
88:D25B   8   8   RTS
```

### 88:D25C

Test prior ground contact before one more vertical step.

```asm
; Source    M   X   Instruction       Interpretation
88:D25C   8   8   LDA $2B
88:D25E   8   8   BIT #$04
88:D260   8   8   BEQ $88:D26C      ; A clear bit two continues descending.
88:D262   8   8   LDA #$04
88:D264   8   8   STA $03           ; On contact enter substate four.
88:D266   8   8   LDA #$0D
88:D268   8   8   JSL $848F07       ; Start sequence $0D.
88:D26C   8   8   JSL $82825D       ; The call runs even on the contact transition. It subtracts +$1C from fractional Y.
88:D270   8   8   RTS
```

### 88:D271

Wait for the landing sequence flag.

```asm
; Source    M   X   Instruction       Interpretation
88:D271   8   8   LDA $0F
88:D273   8   8   BPL $88:D27B      ; Keep waiting while bit seven is clear.
88:D275   8   8   LDA #$02
88:D277   8   8   STA $02           ; Enter phase two.
88:D279   8   8   STZ $03           ; Reset the inner index.
88:D27B   8   8   JSL $848EEA       ; Tick the current sequence.
88:D27F   8   8   RTS
```

### 88:D280

Phase two, first dialogue.

```asm
; Source    M   X   Instruction       Interpretation
88:D280   8   8   LDX $03
88:D282   8   8   JMP ($D285,X)     ; Three word targets.
```

### 88:D28B

Start window $15 and request companion $3C/08.

```asm
; Source    M   X   Instruction       Interpretation
88:D28B   8   8   LDA #$02
88:D28D   8   8   STA $03           ; Select substate two before either allocation.
88:D28F   8   8   LDA $1F3D
88:D292   8   8   STA $3C           ; Cache the current dialogue byte.
88:D294   8   8   LDA #$02
88:D296   8   8   JSL $848F07       ; Select sequence two.
88:D29A   8   8   LDA #$80
88:D29C   8   8   STA $0000         ; Store byte arguments $80, $50, $58 and $30 in alternate low scratch bytes.
88:D29F   8   8   LDA #$50
88:D2A1   8   8   STA $0002
88:D2A4   8   8   LDA #$58
88:D2A6   8   8   STA $0004
88:D2A9   8   8   LDA #$30
88:D2AB   8   8   STA $0006
88:D2AE   8   8   LDA #$15
88:D2B0   8   8   STA $0008         ; Window selector $15.
88:D2B3   8   8   JSL $83F74A       ; Request effect $2A. A full pool skips its busy flag.
88:D2B7   8   8   LDA #$08
88:D2B9   8   8   JSL $88D838       ; Independently request a type 3 record with parameter eight.
88:D2BD   8   8   RTS
```

### 88:D2BE

Poll the first window state.

```asm
; Source    M   X   Instruction       Interpretation
88:D2BE   8   8   LDA $1F3C
88:D2C1   8   8   BEQ $88:D2EF      ; Zero only refreshes the cached byte.
88:D2C3   8   8   CMP #$02
88:D2C5   8   8   BNE $88:D2D2      ; Nonzero values other than two enter the transition test.
88:D2C7   8   8   LDA #$04
88:D2C9   8   8   STA $03           ; State two selects the close wait.
88:D2CB   8   8   LDA #$01
88:D2CD   8   8   JSL $848F07       ; Switch to sequence one.
88:D2D1   8   8   RTS
```

### 88:D2D2

The cached previous value controls the sequence change.

```asm
; Source    M   X   Instruction       Interpretation
88:D2D2   8   8   LDA $1F3D
88:D2D5   8   8   CMP $3C
88:D2D7   8   8   BEQ $88:D2EB      ; No change just advances the sequence.
88:D2D9   8   8   LDA $3C
88:D2DB   8   8   BNE $88:D2E5      ; A prior nonzero value selects two.
88:D2DD   8   8   LDA #$01
88:D2DF   8   8   JSL $848F07       ; A prior zero selects one.
88:D2E3   8   8   BRA $88:D2EB
```

### 88:D2E5

Continue and refresh the cached value after the first dialogue tick.

```asm
; Source    M   X   Instruction       Interpretation
88:D2E5   8   8   LDA #$02
88:D2E7   8   8   JSL $848F07       ; Select sequence two.
88:D2EB   8   8   JSL $848EEA       ; Advance the current sequence.
88:D2EF   8   8   LDA $1F3D
88:D2F2   8   8   STA $3C           ; Save the latest $1F3D.
88:D2F4   8   8   RTS
```

### 88:D2F5

Wait for window closure.

```asm
; Source    M   X   Instruction       Interpretation
88:D2F5   8   8   LDA $1F2C
88:D2F8   8   8   BMI $88:D300      ; Bit seven still set means wait.
88:D2FA   8   8   LDA #$04
88:D2FC   8   8   STA $02           ; Select phase four.
88:D2FE   8   8   STZ $03           ; Reset the inner index.
88:D300   8   8   RTS
```

### 88:D301

Phase four, delayed horizontal departure.

```asm
; Source    M   X   Instruction       Interpretation
88:D301   8   8   LDX $03
88:D303   8   8   JMP ($D306,X)     ; Three word targets.
```

### 88:D30C

Prepare the departure.

```asm
; Source    M   X   Instruction       Interpretation
88:D30C   8   8   LDA #$02
88:D30E   8   8   STA $03           ; Select countdown substate.
88:D310   8   8   LDA #$00
88:D312   8   8   STA $1A
88:D314   8   8   LDA #$04
88:D316   8   8   STA $1B           ; Store +$0400, four pixels per integration.
88:D318   8   8   LDA #$20
88:D31A   8   8   TSB $3B           ; Suppress terrain after this phase handler.
88:D31C   8   8   LDA #$50
88:D31E   8   8   STA $34           ; Seed 80 updates.
88:D320   8   8   LDA #$01
88:D322   8   8   JSL $848F07       ; Select sequence one.
88:D326   8   8   RTS
```

### 88:D327

Wait 80 handler visits.

```asm
; Source    M   X   Instruction       Interpretation
88:D327   8   8   DEC $34
88:D329   8   8   BNE $88:D335      ; Do nothing further while nonzero.
88:D32B   8   8   LDA #$04
88:D32D   8   8   STA $03           ; Select motion.
88:D32F   8   8   LDA #$00
88:D331   8   8   JSL $848F07       ; Start sequence zero.
88:D335   8   8   RTS
```

### 88:D336

Compare integer X before the horizontal step.

```asm
; Source    M   X   Instruction       Interpretation
88:D336   8   8   REP #$20
88:D338  16   8   LDA $05
88:D33A  16   8   CMP #$0910
88:D33D  16   8   SEP #$20
88:D33F   8   8   BCC $88:D349      ; Below $0910 skip the release request.
88:D341   8   8   JSL $849FFE       ; Clear the scripted player state.
88:D345   8   8   LDA #$04
88:D347   8   8   STA $01           ; Queue outer release.
88:D349   8   8   JSL $82823E       ; Add horizontal velocity even on the last pass.
88:D34D   8   8   JSL $848EEA       ; Advance the sequence.
88:D351   8   8   RTS
```

### 88:D352

Phase six, the sole direct placement parameter.

```asm
; Source    M   X   Instruction       Interpretation
88:D352   8   8   LDX $03
88:D354   8   8   JMP ($D357,X)     ; Three word targets.
```

### 88:D35D

Encounter state two already diverted at initialization. Other nonzero states take this exit.

```asm
; Source    M   X   Instruction       Interpretation
88:D35D   8   8   LDA $1F7D
88:D360   8   8   BEQ $88:D367      ; A zero state proceeds to the timed route.
88:D362   8   8   LDA #$04
88:D364   8   8   STA $01           ; A nonzero state here queues release.
88:D366   8   8   RTS
```

### 88:D367

Set up the stage-row sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:D367   8   8   LDA #$02
88:D369   8   8   STA $03           ; Select substate two.
88:D36B   8   8   LDA #$80
88:D36D   8   8   STA $05
88:D36F   8   8   LDA #$0A
88:D371   8   8   STA $06           ; Replace X with $0A80, leaving forced Y unchanged.
88:D373   8   8   STZ $35           ; Start the pair-table offset at zero.
88:D375   8   8   LDY #$02
88:D377   8   8   LDA #$F6
88:D379   8   8   JSL $80887F
88:D37D   8   8   LDA #$01
88:D37F   8   8   STA $34           ; First pair runs on the first timed pass.
88:D381   8   8   LDA #$B4
88:D383   8   8   STA $36           ; Independent 180-visit player timer.
88:D385   8   8   JSL $849FE6       ; Enter scripted player state $1E.
88:D389   8   8   RTS
```

### 88:D38A

Wait for player X, without advancing either timer.

```asm
; Source    M   X   Instruction       Interpretation
88:D38A   8   8   REP #$20
88:D38C  16   8   LDA $0BAD
88:D38F  16   8   CMP #$0900        ; Compare unsigned X against 2304.
88:D392  16   8   SEP #$20
88:D394   8   8   BCC $88:D39A      ; A smaller X holds substate two.
88:D396   8   8   LDA #$04
88:D398   8   8   STA $03           ; Select substate four. Timers start on its next dispatch.
88:D39A   8   8   RTS
```

### 88:D39B

Run two independent byte countdowns.

```asm
; Source    M   X   Instruction       Interpretation
88:D39B   8   8   LDA $36
88:D39D   8   8   BEQ $88:D3A7      ; Zero permanently bypasses the player timer.
88:D39F   8   8   DEC $36
88:D3A1   8   8   BNE $88:D3A7      ; A nonzero result skips player-state clearing.
88:D3A3   8   8   JSL $849FFE       ; Clear it on the 180th timed visit.
88:D3A7   8   8   DEC $34           ; Decrement the inter-command delay on every visit.
88:D3A9   8   8   BNE $88:D3C6      ; Nonzero returns without advancing the table.
88:D3AB   8   8   LDX $35
88:D3AD   8   8   LDA $D7C7,X       ; Read the command from DBR $86, independent of the instruction at $88:D7C7.
88:D3B0   8   8   CMP #$FF
88:D3B2   8   8   BNE $88:D3B9      ; A value other than $FF consumes a pair.
88:D3B4   8   8   LDA #$04
88:D3B6   8   8   STA $01           ; The sentinel at $86:D7DB queues release without reading a delay.
88:D3B8   8   8   RTS
```

### 88:D3B9

The command service preserves X for the adjacent delay read.

```asm
; Source    M   X   Instruction       Interpretation
88:D3B9   8   8   JSL $8088A2       ; Submit a command. PHX at $80:88A2 and PLX at $80:88EA preserve the pair offset for the following load.
88:D3BD   8   8   LDA $D7C8,X       ; Read the delay byte at pair offset plus one. Low values of $35 are offsets into DBR $86, not bank $88 code.
88:D3C0   8   8   STA $34           ; Reload the countdown. Ten delays sum to 289 visits.
88:D3C2   8   8   INC $35           ; Advance twice for a two-byte stride. Including the initial countdown of one, the sentinel is read on visit 290.
88:D3C4   8   8   INC $35
88:D3C6   8   8   RTS
```

### 88:D3C7

Phase eight, the parameter supplied by actor $67.

```asm
; Source    M   X   Instruction       Interpretation
88:D3C7   8   8   LDX $03
88:D3C9   8   8   JMP ($D3CC,X)     ; Four word targets.
```

### 88:D3D4

Reposition the dynamically created actor.

```asm
; Source    M   X   Instruction       Interpretation
88:D3D4   8   8   LDA #$02
88:D3D6   8   8   STA $03           ; Select the first synchronization state.
88:D3D8   8   8   REP #$20
88:D3DA  16   8   LDA #$0B60
88:D3DD  16   8   STA $05           ; Set integer X to 2912.
88:D3DF  16   8   LDA #$058E
88:D3E2  16   8   STA $08           ; Set integer Y to 1422.
88:D3E4  16   8   SEP #$20
88:D3E6   8   8   STZ $33           ; Clear the saved upper mask.
88:D3E8   8   8   LDA $1F7D
88:D3EB   8   8   CMP #$01
88:D3ED   8   8   BEQ $88:D409      ; Value one bypasses both dialogue-state waits and joins $D409.
88:D3EF   8   8   LDA #$11
88:D3F1   8   8   JSL $848F07       ; Otherwise select sequence $11.
88:D3F5   8   8   RTS
```

### 88:D3F6

First synchronization gate.

```asm
; Source    M   X   Instruction       Interpretation
88:D3F6   8   8   LDA $1F3C
88:D3F9   8   8   CMP #$03
88:D3FB   8   8   BNE $88:D401      ; Wait for $1F3C equal to three.
88:D3FD   8   8   LDA #$04
88:D3FF   8   8   STA $03           ; Advance to substate four.
88:D401   8   8   RTS
```

### 88:D402

Second synchronization gate.

```asm
; Source    M   X   Instruction       Interpretation
88:D402   8   8   LDA $1F3C
88:D405   8   8   CMP #$04
88:D407   8   8   BNE $88:D413      ; Continue ticking while the state differs from four.
88:D409   8   8   LDA #$06
88:D40B   8   8   STA $03           ; Select substate six, also on the phase-eight shortcut.
88:D40D   8   8   LDA #$11
88:D40F   8   8   JSL $848F07       ; Start sequence $11.
88:D413   8   8   JSL $848EEA       ; Tick.
88:D417   8   8   RTS
```

### 88:D418

Actor $67 signals the next action.

```asm
; Source    M   X   Instruction       Interpretation
88:D418   8   8   LDA $1F40
88:D41B   8   8   BEQ $88:D423      ; Keep waiting while $1F40 is zero.
88:D41D   8   8   LDA #$0A
88:D41F   8   8   STA $02           ; Enter phase $0A.
88:D421   8   8   STZ $03           ; Clear the inner state.
88:D423   8   8   RTS
```

### 88:D424

Phase $0A, jump, second dialogue and delay.

```asm
; Source    M   X   Instruction       Interpretation
88:D424   8   8   LDX $03
88:D426   8   8   JMP ($D429,X)     ; Seven substate offsets in steps of two.
```

### 88:D437

Prepare the jump.

```asm
; Source    M   X   Instruction       Interpretation
88:D437   8   8   LDA #$02
88:D439   8   8   STA $03           ; Select the sequence wait.
88:D43B   8   8   LDA #$88
88:D43D   8   8   STA $08
88:D43F   8   8   LDA #$05
88:D441   8   8   STA $09           ; Store Y $0588 as two bytes.
88:D443   8   8   LDA #$25
88:D445   8   8   JSL $8087A2
88:D449   8   8   LDA #$06
88:D44B   8   8   JSL $848F07       ; Start sequence six.
88:D44F   8   8   RTS
```

### 88:D450

Sequence completion arms the jump.

```asm
; Source    M   X   Instruction       Interpretation
88:D450   8   8   LDA $0F
88:D452   8   8   BPL $88:D46B      ; Continue ticking while the status is nonnegative.
88:D454   8   8   LDA #$04
88:D456   8   8   STA $03           ; Select the integration substate.
88:D458   8   8   REP #$20
88:D45A  16   8   LDA #$FF80
88:D45D  16   8   STA $1A           ; Initial X speed is minus half a pixel.
88:D45F  16   8   LDA #$0674
88:D462  16   8   STA $1C           ; Initial upward speed is $0674 in 8.8 units.
88:D464  16   8   LDA #$0040
88:D467  16   8   STA $1E           ; Set vertical acceleration to one quarter pixel and horizontal acceleration to zero.
88:D469  16   8   SEP #$20
88:D46B   8   8   JSL $848EEA       ; Advance the current sequence.
88:D46F   8   8   RTS
```

### 88:D470

Update until the stored upward velocity turns negative.

```asm
; Source    M   X   Instruction       Interpretation
88:D470   8   8   JSL $828174       ; Apply acceleration, then integrate position.
88:D474   8   8   LDA $1D
88:D476   8   8   BPL $88:D482      ; A nonnegative high byte keeps this substate.
88:D478   8   8   LDA #$06
88:D47A   8   8   STA $03           ; Start descent handling.
88:D47C   8   8   LDA #$07
88:D47E   8   8   JSL $848F07       ; Select sequence seven.
88:D482   8   8   RTS
```

### 88:D483

Clamp on crossing Y $0570 and open the second dialogue.

```asm
; Source    M   X   Instruction       Interpretation
88:D483   8   8   REP #$20
88:D485  16   8   LDA #$0570
88:D488  16   8   CMP $08
88:D48A  16   8   BCS $88:D4C2      ; While current Y is at or above that height, go straight to integration.
88:D48C  16   8   STA $08           ; Clamp the integer Y only once it exceeds $0570.
88:D48E  16   8   SEP #$20
88:D490   8   8   LDA #$08
88:D492   8   8   STA $03           ; Select substate eight.
88:D494   8   8   LDA $1F3D
88:D497   8   8   STA $3C           ; Save $1F3D.
88:D499   8   8   LDA #$08
88:D49B   8   8   JSL $848F07       ; Select sequence eight.
88:D49F   8   8   LDA #$80
88:D4A1   8   8   STA $0000
88:D4A4   8   8   LDA #$50
88:D4A6   8   8   STA $0002
88:D4A9   8   8   LDA #$58
88:D4AB   8   8   STA $0004
88:D4AE   8   8   LDA #$30
88:D4B0   8   8   STA $0006
88:D4B3   8   8   LDA #$14
88:D4B5   8   8   STA $0008         ; Use the same four scratch arguments with window $14.
88:D4B8   8   8   JSL $83F74A       ; Request the window.
88:D4BC   8   8   LDA #$05
88:D4BE   8   8   JSL $88D838       ; Independently request $3C/05.
88:D4C2   8   8   SEP #$20          ; Restore M8 on both paths.
88:D4C4   8   8   JSL $828174       ; Integrate once more even after the clamp.
88:D4C8   8   8   RTS
```

### 88:D4C9

Second dialogue state.

```asm
; Source    M   X   Instruction       Interpretation
88:D4C9   8   8   LDA $1F3C
88:D4CC   8   8   BEQ $88:D4FA      ; Zero refreshes the cache.
88:D4CE   8   8   CMP #$02
88:D4D0   8   8   BNE $88:D4DD      ; A nonzero state other than two checks the cached dialogue byte.
88:D4D2   8   8   LDA #$0A
88:D4D4   8   8   STA $03           ; Two selects substate $0A.
88:D4D6   8   8   LDA #$0F
88:D4D8   8   8   JSL $848F07       ; Select sequence $0F.
88:D4DC   8   8   RTS
```

### 88:D4DD

Second dialogue change detection.

```asm
; Source    M   X   Instruction       Interpretation
88:D4DD   8   8   LDA $1F3D
88:D4E0   8   8   CMP $3C
88:D4E2   8   8   BEQ $88:D4F6      ; Unchanged values only tick.
88:D4E4   8   8   LDA $3C
88:D4E6   8   8   BNE $88:D4F0      ; A previous nonzero value selects eight.
88:D4E8   8   8   LDA #$0F
88:D4EA   8   8   JSL $848F07       ; A previous zero selects $0F.
88:D4EE   8   8   BRA $88:D4F6
```

### 88:D4F0

Second dialogue update.

```asm
; Source    M   X   Instruction       Interpretation
88:D4F0   8   8   LDA #$08
88:D4F2   8   8   JSL $848F07       ; Select sequence eight.
88:D4F6   8   8   JSL $848EEA       ; Tick.
88:D4FA   8   8   LDA $1F3D
88:D4FD   8   8   STA $3C           ; Refresh +$3C.
88:D4FF   8   8   RTS
```

### 88:D500

Require the closed-window flag before starting a 120-visit delay.

```asm
; Source    M   X   Instruction       Interpretation
88:D500   8   8   LDA $1F2C
88:D503   8   8   BMI $88:D521      ; Remain here while bit seven is set.
88:D505   8   8   LDA #$0C
88:D507   8   8   STA $03           ; Enter substate $0C.
88:D509   8   8   LDY #$03
88:D50B   8   8   LDA #$F6
88:D50D   8   8   JSL $80887F
88:D511   8   8   LDA #$78
88:D513   8   8   STA $34           ; Set the delay to 120.
88:D515   8   8   LDA #$03
88:D517   8   8   JSL $8088A2
88:D51B   8   8   LDA #$09
88:D51D   8   8   JSL $848F07       ; Start sequence nine.
88:D521   8   8   RTS
```

### 88:D522

End the second dialogue phase.

```asm
; Source    M   X   Instruction       Interpretation
88:D522   8   8   DEC $34
88:D524   8   8   BNE $88:D52C      ; Wait for zero.
88:D526   8   8   LDA #$0C
88:D528   8   8   STA $02           ; Select phase $0C.
88:D52A   8   8   STZ $03           ; Reset the substate.
88:D52C   8   8   JSL $848EEA       ; Advance the sequence on both paths.
88:D530   8   8   RTS
```

### 88:D531

Phase $0C, two countdowns, object-group request, actor $69 and transition.

```asm
; Source    M   X   Instruction       Interpretation
88:D531   8   8   LDX $03
88:D533   8   8   JMP ($D536,X)     ; Seven substate words. The code visits offsets zero, two, four, six, $0C, eight and $0A in that order.
```

### 88:D544

Start the first countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:D544   8   8   LDA #$02
88:D546   8   8   STA $03           ; Advance to two.
88:D548   8   8   LDY #$02
88:D54A   8   8   LDA #$F6
88:D54C   8   8   JSL $80887F
88:D550   8   8   LDA #$FF
88:D552   8   8   STA $34           ; Load 255 visits.
88:D554   8   8   RTS
```

### 88:D555

Timed activity tests the global update counter and then the local timer.

```asm
; Source    M   X   Instruction       Interpretation
88:D555   8   8   LDA $0B9C
88:D558   8   8   AND #$1F
88:D55A   8   8   BNE $88:D562      ; Every time the global low five bits are zero, request the extra operation.
88:D55C   8   8   LDA #$20
88:D55E   8   8   JSL $84A333
88:D562   8   8   DEC $34           ; Decrement on every visit.
88:D564   8   8   BNE $88:D56A
88:D566   8   8   LDA #$04
88:D568   8   8   STA $03           ; At zero select four without skipping this tick's calls.
88:D56A   8   8   REP #$20
88:D56C  16   8   LDA #$FFE0
88:D56F  16   8   STA $0000         ; Supply signed offsets minus 32 and minus 16 followed by masks $003F and $001F.
88:D572  16   8   LDA #$FFF0
88:D575  16   8   STA $0002
88:D578  16   8   LDA #$003F
88:D57B  16   8   STA $0004
88:D57E  16   8   LDA #$001F
88:D581  16   8   STA $0006
88:D584  16   8   SEP #$20
88:D586   8   8   LDA #$03
88:D588   8   8   STA $0008         ; Pass three in the last byte.
88:D58B   8   8   JSL $84A4C6       ; Per-visit service.
88:D58F   8   8   JSL $848EEA       ; Tick the sequence.
88:D593   8   8   RTS
```

### 88:D594

Set up the second countdown with a pair of fixed-length block moves.

```asm
; Source    M   X   Instruction       Interpretation
88:D594   8   8   LDA #$06
88:D596   8   8   STA $03           ; Select substate six.
88:D598   8   8   PHB               ; Preserve DBR across both moves.
88:D599   8   8   REP #$30
88:D59B  16  16   LDX #$D526
88:D59E  16  16   LDY #$0AA1
88:D5A1  16  16   LDA #$0006
88:D5A4  16  16   MVN $86,$00       ; MVN operands encode destination $00 and source $86. A starts at six, so seven bytes move to $0AA1.
88:D5A7  16  16   LDX #$D52D
88:D5AA  16  16   LDY #$0B22
88:D5AD  16  16   LDA #$0009
88:D5B0  16  16   MVN $86,$00       ; The second move transfers ten bytes to $0B22.
88:D5B3  16  16   JSR $ADFC         ; Clear the staging range with wide registers.
88:D5B6  16  16   SEP #$30
88:D5B8   8   8   PLB               ; Restore the data bank.
88:D5B9   8   8   LDA #$3F
88:D5BB   8   8   STA $00CA
88:D5BE   8   8   STZ $00CB
88:D5C1   8   8   LDA #$01
88:D5C3   8   8   STA $3D           ; Initialize the ramp at one.
88:D5C5   8   8   JSR $AD92         ; Use the first staging helper.
88:D5C8   8   8   LDA #$C0
88:D5CA   8   8   STA $34           ; Seed 192 visits.
88:D5CC   8   8   RTS
```

### 88:D5CD

Stage changes depend on both the old and new timer values.

```asm
; Source    M   X   Instruction       Interpretation
88:D5CD   8   8   LDA $0B9C
88:D5D0   8   8   AND #$01
88:D5D2   8   8   BNE $88:D5DC      ; Odd scheduler ticks bypass the ramp.
88:D5D4   8   8   LDA $3D
88:D5D6   8   8   CMP #$1F
88:D5D8   8   8   BEQ $88:D5DC      ; Stop incrementing at 31.
88:D5DA   8   8   INC $3D
88:D5DC   8   8   LDA $34
88:D5DE   8   8   CMP #$B0          ; Compare the pre-decrement value against 176.
88:D5E0   8   8   BNE $88:D5E8
88:D5E2   8   8   LDA #$21
88:D5E4   8   8   JSL $8088A2       ; The command is issued before decrementing from 176 to 175. The next motion branch sees the new value.
88:D5E8   8   8   DEC $34           ; Decrement the local timer.
88:D5EA   8   8   LDA $34
88:D5EC   8   8   BNE $88:D618      ; A nonzero result reaches the motion split.
88:D5EE   8   8   LDA #$0C
88:D5F0   8   8   STA $03           ; At zero, go to substate $0C, out of numeric order.
88:D5F2   8   8   LDA #$1F
88:D5F4   8   8   STA $00CB         ; Seed three global countdown bytes to 31.
88:D5F7   8   8   STA $00CC
88:D5FA   8   8   STA $00CD
88:D5FD   8   8   STZ $0AA1         ; Clear the first staging byte.
88:D600   8   8   LDA #$23
88:D602   8   8   JSL $8087A2
88:D606   8   8   LDY #$03
88:D608   8   8   LDA #$F5
88:D60A   8   8   JSL $80887F
88:D60E   8   8   LDA #$0A
88:D610   8   8   STA $1F08         ; Request decimal group ten.
88:D613   8   8   JSL $80B087       ; Start the group job. This precedes the $69 creation attempt and is distinct from the stage event $0C request.
88:D617   8   8   RTS
```

### 88:D618

Early part of the second countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:D618   8   8   CMP #$B0
88:D61A   8   8   BCC $88:D61F      ; Values below 176 reach the second motion path.
88:D61C   8   8   JMP $AD92         ; Tail-call the first staging helper, returning directly to the phase caller.
```

### 88:D61F

Start moving on the visit that leaves 175.

```asm
; Source    M   X   Instruction       Interpretation
88:D61F   8   8   CMP #$AF
88:D621   8   8   BNE $88:D63C      ; Other nonzero values below 176 skip initialization.
88:D623   8   8   LDA #$0B
88:D625   8   8   JSL $848F07       ; Start sequence $0B.
88:D629   8   8   REP #$20
88:D62B  16   8   LDA #$0200
88:D62E  16   8   STA $1A           ; Set horizontal velocity to two pixels.
88:D630  16   8   LDA #$0200
88:D633  16   8   STA $1C           ; Set upward velocity to two pixels.
88:D635  16   8   LDA #$0010
88:D638  16   8   STA $1E           ; Set vertical acceleration to one sixteenth pixel.
88:D63A  16   8   SEP #$20
88:D63C   8   8   JSL $828174       ; Integrate after acceleration.
88:D640   8   8   JMP $ADB9         ; Tail-call the second staging helper.
```

### 88:D643

After the group gate, lower three bytes on even scheduler ticks.

```asm
; Source    M   X   Instruction       Interpretation
88:D643   8   8   LDA $0B9C
88:D646   8   8   AND #$01
88:D648   8   8   BNE $88:D659      ; Odd ticks do nothing.
88:D64A   8   8   DEC $00CB         ; Decrement $CB, $CC and $CD in lockstep.
88:D64D   8   8   DEC $00CC
88:D650   8   8   DEC $00CD
88:D653   8   8   BNE $88:D659      ; The branch uses the last decrement, at $CD.
88:D655   8   8   LDA #$0A
88:D657   8   8   STA $03           ; Select $0A on the final even tick.
88:D659   8   8   RTS
```

### 88:D65A

Leave the group phase.

```asm
; Source    M   X   Instruction       Interpretation
88:D65A   8   8   LDA #$0E
88:D65C   8   8   STA $02           ; Enter phase $0E.
88:D65E   8   8   STZ $03           ; Reset substate.
88:D660   8   8   RTS
```

### 88:D661

Group completion selects substate eight and triggers a single $69 attempt.

```asm
; Source    M   X   Instruction       Interpretation
88:D661   8   8   LDA $0040
88:D664   8   8   BNE $88:D671      ; Stay here while $0040 is nonzero.
88:D666   8   8   LDA #$08
88:D668   8   8   STA $03           ; Advance before allocation.
88:D66A   8   8   INC $1F42         ; Increment the partner signal unconditionally.
88:D66D   8   8   JSL $88D808       ; A full pool does not undo this signal or rearm the attempt.
88:D671   8   8   RTS
```

### 88:D672

Phase $0E, player and camera gates followed by the Arm Parts decision.

```asm
; Source    M   X   Instruction       Interpretation
88:D672   8   8   LDX $03
88:D674   8   8   JMP ($D677,X)     ; Seven word targets. Encounter value two enters this phase without first going through the group request.
```

### 88:D685

Initialize the last phase.

```asm
; Source    M   X   Instruction       Interpretation
88:D685   8   8   LDA #$02
88:D687   8   8   STA $03           ; Select the player-X wait.
88:D689   8   8   STZ $33           ; Clear the upper flag mask.
88:D68B   8   8   LDA #$20
88:D68D   8   8   TSB $3B           ; Suppress terrain resolution.
88:D68F   8   8   REP #$20
88:D691  16   8   LDA #$0BE4
88:D694  16   8   STA $05           ; Force X to 3044.
88:D696  16   8   LDA #$05A7
88:D699  16   8   STA $08           ; Force Y to 1447.
88:D69B  16   8   SEP #$20
88:D69D   8   8   LDA #$0A
88:D69F   8   8   JSL $848F07       ; Select sequence ten.
88:D6A3   8   8   RTS
```

### 88:D6A4

Activate the scene when player X reaches 3000.

```asm
; Source    M   X   Instruction       Interpretation
88:D6A4   8   8   REP #$20
88:D6A6  16   8   LDA $0BAD
88:D6A9  16   8   CMP #$0BB8
88:D6AC  16   8   SEP #$20
88:D6AE   8   8   BCC $88:D6FC      ; A smaller unsigned X keeps ticking.
88:D6B0   8   8   LDA #$26
88:D6B2   8   8   JSL $8087A2
88:D6B6   8   8   JSL $849FE6       ; Enter scripted player state.
88:D6BA   8   8   LDA #$04
88:D6BC   8   8   STA $03           ; Select substate four.
88:D6BE   8   8   STA $1F31         ; Store four at $1F31, $1F3B and $1F49.
88:D6C1   8   8   STA $1F3B
88:D6C4   8   8   STA $1F49
88:D6C7   8   8   STZ $0BDB         ; Clear the player byte at $0BDB.
88:D6CA   8   8   LDA #$04
88:D6CC   8   8   STA $1F12
88:D6CF   8   8   LDA #$03
88:D6D1   8   8   STA $0C0F         ; Set $0C0F to three.
88:D6D4   8   8   LDX #$30
88:D6D6   8   8   LDY #$40
88:D6D8   8   8   JSL $828000       ; Pass X=$30 and Y=$40 to the first service.
88:D6DC   8   8   JSL $84A2A7       ; Call the shared cleanup service.
88:D6E0   8   8   LDA #$01
88:D6E2   8   8   STA $0BB6         ; Store one at $0BB6.
88:D6E5   8   8   REP #$10          ; Use word indices for the second service and camera target.
88:D6E7   8  16   LDY #$0100
88:D6EA   8  16   JSL $828011
88:D6EE   8  16   LDX #$0B38
88:D6F1   8  16   STX $1E5E         ; Store 2872 at $1E5E.
88:D6F4   8  16   SEP #$10          ; Restore byte indices.
88:D6F6   8   8   LDA #$0B
88:D6F8   8   8   JSL $848F07       ; Start sequence $0B.
88:D6FC   8   8   JSL $848EEA       ; Tick.
88:D700   8   8   RTS
```

### 88:D701

Require ground contact on the player record.

```asm
; Source    M   X   Instruction       Interpretation
88:D701   8   8   LDA $0BD3
88:D704   8   8   BIT #$04
88:D706   8   8   BEQ $88:D713      ; Wait for bit two of $0BD3.
88:D708   8   8   LDA #$06
88:D70A   8   8   STA $03           ; Select substate six.
88:D70C   8   8   STZ $1F49         ; Release $1F49.
88:D70F   8   8   JSL $84A026       ; Write player state $3C and clear its substate.
88:D713   8   8   RTS
```

### 88:D714

Wait for camera equality and choose the third window.

```asm
; Source    M   X   Instruction       Interpretation
88:D714   8   8   REP #$20
88:D716  16   8   LDA $1E56
88:D719  16   8   CMP $1E5E         ; Compare $1E56 and $1E5E as words.
88:D71C  16   8   SEP #$20
88:D71E   8   8   BNE $88:D754      ; Inequality keeps this substate.
88:D720   8   8   LDA #$08
88:D722   8   8   STA $03           ; Enter eight before issuing the requests.
88:D724   8   8   LDA $1F3D
88:D727   8   8   STA $3C           ; Cache $1F3D.
88:D729   8   8   LDA #$80
88:D72B   8   8   STA $0000         ; Use the previous window geometry arguments.
88:D72E   8   8   LDA #$50
88:D730   8   8   STA $0002
88:D733   8   8   LDA #$58
88:D735   8   8   STA $0004
88:D738   8   8   LDA #$30
88:D73A   8   8   STA $0006
88:D73D   8   8   LDX #$1C          ; Default to selector $1C.
88:D73F   8   8   LDA $1F99
88:D742   8   8   BIT #$02          ; Test Arm Parts bit one.
88:D744   8   8   BNE $88:D747      ; Existing ownership retains $1C.
88:D746   8   8   INX               ; Otherwise increment to $1D.
88:D747   8   8   STX $0008         ; Store the selected window parameter.
88:D74A   8   8   JSL $83F74A       ; Allocate window $2A.
88:D74E   8   8   LDA #$06
88:D750   8   8   JSL $88D838       ; Independently request actor $3C/06.
88:D754   8   8   RTS
```

### 88:D755

Last dialogue state.

```asm
; Source    M   X   Instruction       Interpretation
88:D755   8   8   LDA $1F3C
88:D758   8   8   BEQ $88:D786      ; Zero only refreshes the cache.
88:D75A   8   8   CMP #$02
88:D75C   8   8   BNE $88:D769      ; Other nonzero states check for a byte change.
88:D75E   8   8   LDA #$0A
88:D760   8   8   STA $03           ; Exactly two selects $0A.
88:D762   8   8   LDA #$0C
88:D764   8   8   JSL $848F07       ; Switch to sequence $0C.
88:D768   8   8   RTS
```

### 88:D769

Last dialogue change detection.

```asm
; Source    M   X   Instruction       Interpretation
88:D769   8   8   LDA $1F3D
88:D76C   8   8   CMP $3C
88:D76E   8   8   BEQ $88:D782      ; No change just ticks.
88:D770   8   8   LDA $3C
88:D772   8   8   BNE $88:D77C      ; A previous nonzero value selects sequence $0B.
88:D774   8   8   LDA #$0A
88:D776   8   8   JSL $848F07       ; A previous zero selects $0A.
88:D77A   8   8   BRA $88:D782
```

### 88:D77C

Last dialogue continuation.

```asm
; Source    M   X   Instruction       Interpretation
88:D77C   8   8   LDA #$0B
88:D77E   8   8   JSL $848F07       ; Start $0B.
88:D782   8   8   JSL $848EEA       ; Tick.
88:D786   8   8   LDA $1F3D
88:D789   8   8   STA $3C           ; Refresh cached $1F3D.
88:D78B   8   8   RTS
```

### 88:D78C

A terminal sequence flag has priority over the window busy check.

```asm
; Source    M   X   Instruction       Interpretation
88:D78C   8   8   LDA $0F
88:D78E   8   8   BPL $88:D7A3      ; Nonterminal enters the window test.
88:D790   8   8   LDA #$0C
88:D792   8   8   STA $03           ; Terminal selects $0C.
88:D794   8   8   LDY #$03
88:D796   8   8   LDA #$F6
88:D798   8   8   JSL $80887F
88:D79C   8   8   LDA #$3C
88:D79E   8   8   STA $34           ; Seed 60 visits.
88:D7A0   8   8   JMP $D827         ; Tail-call the optional $42 effect attempt. A failed allocation leaves the countdown active.
```

### 88:D7A3

Nonterminal final sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:D7A3   8   8   LDA $1F2C
88:D7A6   8   8   BMI $88:D7B4      ; Bit seven set prevents ticking here.
88:D7A8   8   8   LDA #$01
88:D7AA   8   8   STA $1F3B         ; Once clear, set $1F3B and $1F31 to one.
88:D7AD   8   8   STA $1F31
88:D7B0   8   8   JSL $848EEA       ; Advance the sequence.
88:D7B4   8   8   RTS
```

### 88:D7B5

Retest Arm Parts after the 60-visit delay.

```asm
; Source    M   X   Instruction       Interpretation
88:D7B5   8   8   DEC $34
88:D7B7   8   8   BNE $88:D802      ; Wait while nonzero.
88:D7B9   8   8   LDA $1F99
88:D7BC   8   8   BIT #$02          ; Ownership is sampled anew, independent of which message was selected.
88:D7BE   8   8   BEQ $88:D7CC      ; No Arm Parts yet takes the grant branch.
88:D7C0   8   8   JSL $849FFE       ; Existing ownership clears the scripted player state.
88:D7C4   8   8   STZ $1F31         ; Clear $1F31 and $1F3B only on this branch.
88:D7C7   8   8   STZ $1F3B
88:D7CA   8   8   BRA $88:D7E6      ; Join common completion.
```

### 88:D7CC

Conditional Arm Parts grant and shared completion.

```asm
; Source    M   X   Instruction       Interpretation
88:D7CC   8   8   LDA #$02
88:D7CE   8   8   TSB $1F99         ; Merge mask two into $1F99 without clearing other upgrades.
88:D7D1   8   8   INC $0C38         ; Increment $0C38 and reset $0C42, $0C43 and $0C39.
88:D7D4   8   8   STZ $0C42
88:D7D7   8   8   STZ $0C43
88:D7DA   8   8   STZ $0C39
88:D7DD   8   8   LDA #$5D
88:D7DF   8   8   STA $0C48         ; Store $5D in $0C48.
88:D7E2   8   8   JSL $84A038       ; Set player state $40.
88:D7E6   8   8   LDA #$04
88:D7E8   8   8   STA $01           ; Both outcomes queue outer release.
88:D7EA   8   8   LDA #$1A
88:D7EC   8   8   JSL $8087A2
88:D7F0   8   8   LDA #$03
88:D7F2   8   8   LDA #$F5          ; The preceding immediate three in A is overwritten before this call.
88:D7F4   8   8   JSL $80887F
88:D7F8   8   8   LDA #$03
88:D7FA   8   8   STA $1F7D         ; Set encounter state three, which suppresses actor $67 on re-entry.
88:D7FD   8   8   LDA #$02
88:D7FF   8   8   STA $1F81         ; Set the separate $1F81 byte to two.
88:D802   8   8   RTS
```

### 88:D803

Final outer state.

```asm
; Source    M   X   Instruction       Interpretation
88:D803   8   8   JSL $828398       ; Release the current slot. Return through the common post-state call and flag write.
88:D807   8   8   RTS
```

### 88:D808

Request the next encounter actor.

```asm
; Source    M   X   Instruction       Interpretation
88:D808   8   8   JSL $828321       ; The body allocator returns M8 and X16 with Z set on success.
```

### 88:D80C

Initialize actor $69 on success only.

```asm
; Source    M   X   Instruction       Interpretation
88:D80C   8  16   BNE $88:D824      ; Failure skips all child writes.
88:D80E   8  16   INC $0000,X       ; Activate the free slot.
88:D811   8  16   LDA #$69
88:D813   8  16   STA $000A,X       ; Set ID $69.
88:D816   8  16   REP #$20
88:D818  16  16   LDA #$0B30
88:D81B  16  16   STA $0005,X       ; Store integer X 2864.
88:D81E  16  16   LDA #$059B
88:D821  16  16   STA $0008,X       ; Store integer Y 1435. No +$0B or parent-pointer write occurs here.
88:D824  16  16   SEP #$30          ; Restore both byte widths.
88:D826   8   8   RTL
```

### 88:D827

Request the optional short effect.

```asm
; Source    M   X   Instruction       Interpretation
88:D827   8   8   JSL $8282D3       ; Scan the $20-byte pool with the same return convention.
```

### 88:D82B

Spawn $42 without installing an owner pointer.

```asm
; Source    M   X   Instruction       Interpretation
88:D82B   8  16   BNE $88:D835      ; Failure returns to the active phase tail.
88:D82D   8  16   INC $0000,X       ; Activate.
88:D830   8  16   LDA #$42
88:D832   8  16   STA $000A,X       ; Store effect ID $42.
88:D835   8  16   SEP #$10          ; Narrow indices.
88:D837   8   8   RTS
```

### 88:D838

Create a separate type 3 companion for each dialogue.

```asm
; Source    M   X   Instruction       Interpretation
88:D838   8   8   STA $0000         ; Save the parameter in absolute scratch, independent of the actor direct page.
88:D83B   8   8   JSL $828321       ; A successful allocation returns X16 and Z set.
```

### 88:D83F

Parameter-only companion setup.

```asm
; Source    M   X   Instruction       Interpretation
88:D83F   8  16   BNE $88:D84F      ; Failure skips the writes.
88:D841   8  16   INC $0000,X       ; Activate.
88:D844   8  16   LDA #$3C
88:D846   8  16   STA $000A,X       ; Store $3C.
88:D849   8  16   LDA $0000
88:D84C   8  16   STA $000B,X       ; Copy parameter eight, five or six. No explicit owner link or position is written.
88:D84F   8  16   SEP #$10          ; Restore X8.
88:D851   8   8   RTL
```

### 80:D267

First scheduler decision, ordinary actor pass when $1F15 is zero.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271
80:D26C   8   8   JSR $D51D         ; Otherwise request the alternate actor pass.
80:D26F   8   8   BRA $80:D274      ; Skip the ordinary pass.
```

### 80:D271

Forward actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Actor $66 and its type 3 partners share this walker.
```

### 80:D293

Later decision for effects.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read $1F17.
80:D296   8   8   BEQ $80:D29D
80:D298   8   8   JSR $D380         ; Alternate effect pass.
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Forward effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Effects $41, $42 and window $2A are scanned later than the ordinary type 3 pass.
```

### 80:D35B

Short effect walker from $1928 to $1D08 exclusive.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; Install the slot direct page.
80:D361  16   8   SEP #$30          ; Dispatch in byte mode.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip empty slots.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E
80:D36B   8   8   LDA $0A           ; Read the effect ID.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; ID doubled into the bank $80 word table at $F3CF.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Add $20 to visit the next of 31 records.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:F590

Effect $41, stage nine row 37.

```asm
; Source    M   X   Instruction       Interpretation
80:F590   8   8   JSL $88E3DE       ; A separate type 1 controller provides the zero-parameter $66 creation path.
80:F594   8   8   RTS
```

### 88:E3DE

Effect $41 checks its removal conditions after its handler.

```asm
; Source    M   X   Instruction       Interpretation
88:E3DE   8   8   LDX $01
88:E3E0   8   8   JSR ($E3FA,X)     ; Eight substate entries in the program bank.
88:E3E3   8   8   LDA $1F7D
88:E3E6   8   8   BNE $88:E3F3      ; Nonzero encounter status jumps directly to release.
88:E3E8   8   8   REP #$20
88:E3EA  16   8   LDA $05
88:E3EC  16   8   CMP #$0900        ; Compare current effect X with 2304.
88:E3EF  16   8   BMI $88:E3F7      ; Ordinary smaller coordinates continue.
88:E3F1  16   8   SEP #$20
88:E3F3   8   8   JML $828398       ; Release through the shared clear.
```

### 88:E3F7

Continue effect $41.

```asm
; Source    M   X   Instruction       Interpretation
88:E3F7  16   8   SEP #$20          ; Restore byte mode and retain the slot.
88:E3F9   8   8   RTL
```

### 88:E40A

Conditions that start effect $41, whose row at $85:9E08 has coordinates (2251,1301).

```asm
; Source    M   X   Instruction       Interpretation
88:E40A   8   8   LDA $1F7D
88:E40D   8   8   BNE $88:E440      ; Encounter state must be zero.
88:E40F   8   8   REP #$20
88:E411  16   8   LDA $0BB0
88:E414  16   8   CMP #$059F
88:E417  16   8   BNE $88:E440      ; Wait for player Y $059F.
88:E419  16   8   SEP #$20
88:E41B   8   8   LDA $0BD3
88:E41E   8   8   AND #$04
88:E420   8   8   BEQ $88:E440      ; Require player ground bit two.
88:E422   8   8   LDA #$69
88:E424   8   8   STA $0A           ; Temporarily put $69 in this existing record.
88:E426   8   8   JSL $82827D       ; Load common defaults.
88:E42A   8   8   LDA #$41
88:E42C   8   8   STA $0A           ; Restore $41. No new $69 was allocated here.
88:E42E   8   8   LDA #$02
88:E430   8   8   STA $01           ; Select state two.
88:E432   8   8   JSL $849FE6       ; Set scripted player state.
88:E436   8   8   LDA #$01
88:E438   8   8   STA $1F49
88:E43B   8   8   LDA #$40
88:E43D   8   8   STA $0C11
88:E440   8   8   SEP #$20          ; Return in byte mode.
88:E442   8   8   RTS
```

### 88:E443

Prepare the producer's movement.

```asm
; Source    M   X   Instruction       Interpretation
88:E443   8   8   STZ $1F49
88:E446   8   8   LDA #$04
88:E448   8   8   STA $01           ; Select state four.
88:E44A   8   8   REP #$20
88:E44C  16   8   STZ $1C           ; Clear both velocities as words.
88:E44E  16   8   STZ $1A
88:E450  16   8   SEP #$20
88:E452   8   8   LDA #$40
88:E454   8   8   STA $1E           ; Set a $40 step.
88:E456   8   8   LDA #$03
88:E458   8   8   JSL $848F07       ; Start sequence three.
88:E45C   8   8   SEP #$20
88:E45E   8   8   JSL $8280B4
88:E462   8   8   RTS
```

### 88:E463

Advance to the short wait.

```asm
; Source    M   X   Instruction       Interpretation
88:E463   8   8   JSL $8281E8       ; Update motion.
88:E467   8   8   REP #$20
88:E469  16   8   LDA $08
88:E46B  16   8   CMP #$059F
88:E46E  16   8   BMI $88:E488      ; Continue while Y is below the threshold in coordinate value.
88:E470  16   8   LDA #$059B
88:E473  16   8   STA $08           ; Clamp to $059B.
88:E475  16   8   SEP #$20
88:E477   8   8   LDA #$06
88:E479   8   8   STA $01           ; Select state six.
88:E47B   8   8   LDA #$04
88:E47D   8   8   STA $0C           ; Seed four visits before the next transition.
88:E47F   8   8   LDA #$01
88:E481   8   8   JSL $848F07
88:E485   8   8   JMP $E48E         ; Join the submission path.
```

### 88:E488

Movement continuation.

```asm
; Source    M   X   Instruction       Interpretation
88:E488  16   8   SEP #$20          ; Reset M8.
88:E48A   8   8   JSL $848EEA
88:E48E   8   8   JSL $8280B4       ; Submit the producer.
88:E492   8   8   RTS
```

### 88:E493

Select the creation delay.

```asm
; Source    M   X   Instruction       Interpretation
88:E493   8   8   LDA $0C
88:E495   8   8   BNE $88:E4A8      ; Nonzero uses the countdown path.
88:E497   8   8   LDA #$00
88:E499   8   8   JSL $848F07
88:E49D   8   8   LDA #$08
88:E49F   8   8   STA $01           ; At zero enter state eight.
88:E4A1   8   8   LDA #$3C
88:E4A3   8   8   STA $0C           ; Set 60 visits before the creation check.
88:E4A5   8   8   JMP $E4AE
```

### 88:E4A8

Tick the short wait and submit.

```asm
; Source    M   X   Instruction       Interpretation
88:E4A8   8   8   DEC $0C           ; Decrement only after testing for zero.
88:E4AA   8   8   JSL $848EEA
88:E4AE   8   8   JSL $8280B4       ; Common submission.
88:E4B2   8   8   RTS
```

### 88:E4B3

Effect $41 tests the creation timer before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
88:E4B3   8   8   LDA $0C
88:E4B5   8   8   BEQ $88:E4BC      ; A previously zero timer enters the allocation path.
88:E4B7   8   8   DEC $0C           ; Otherwise decrement and defer the check to the next visit.
88:E4B9   8   8   JMP $E4E5
```

### 88:E4BC

Dynamic $66/00 producer. This differs from the checked $67 producer.

```asm
; Source    M   X   Instruction       Interpretation
88:E4BC   8   8   REP #$10
88:E4BE   8  16   JSL $828321       ; Request a $40-byte slot, already using X16.
88:E4C2   8  16   INC $0000,X       ; The code activates the returned slot without testing Z first. Availability of a free slot at runtime remains unverified.
88:E4C5   8  16   LDA #$66
88:E4C7   8  16   STA $000A,X       ; Store ID $66.
88:E4CA   8  16   STZ $000B,X       ; Force parameter zero.
88:E4CD   8  16   REP #$20
88:E4CF  16  16   LDA #$0882
88:E4D2  16  16   STA $0005,X       ; Set provisional X to $0882.
88:E4D5  16  16   LDA #$04F4
88:E4D8  16  16   STA $0008,X       ; Set provisional Y to $04F4. The $66 initializer will replace both coordinates.
88:E4DB  16  16   SEP #$30          ; Return to byte widths.
88:E4DD   8   8   LDA #$3C
88:E4DF   8   8   STA $0C
88:E4E1   8   8   LDA #$0A
88:E4E3   8   8   STA $01           ; Advance the producer to $0A.
88:E4E5   8   8   JSL $8280B4       ; Submit without another attempt.
88:E4E9   8   8   RTS
```

### 80:FBCA

Stage row 48 dispatch for type 3 ID $67.

```asm
; Source    M   X   Instruction       Interpretation
80:FBCA   8   8   JSL $83E7E1       ; This is the partner that requests parameter eight.
80:FBCE   8   8   RTS
```

### 83:E7E1

Partner $67 outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:E7E1   8   8   LDX $01
83:E7E3   8   8   JMP ($E7E6,X)     ; Offset zero selects its initialization gate.
```

### 83:E7EC

Partner re-entry cases.

```asm
; Source    M   X   Instruction       Interpretation
83:E7EC   8   8   LDA $1F7D
83:E7EF   8   8   CMP #$03
83:E7F1   8   8   BEQ $83:E80B      ; Encounter three releases the partner without spawning.
83:E7F3   8   8   CMP #$02
83:E7F5   8   8   BNE $83:E80F      ; Values other than two continue to ordinary initialization.
83:E7F7   8   8   REP #$20
83:E7F9  16   8   LDA #$0A80
83:E7FC  16   8   STA $1E5E         ; At two set both camera limits to $0A80.
83:E7FF  16   8   STA $1E60
83:E802  16   8   SEP #$20
83:E804   8   8   JSR $EF1F         ; Request $66/08. Its own initializer will force $0E while $1F7D remains two.
83:E807   8   8   JSL $88D808       ; Independently request $69.
83:E80B   8   8   JML $828398       ; Release the partner.
```

### 83:E855

Ordinary partner initialization also requests $66/08.

```asm
; Source    M   X   Instruction       Interpretation
83:E855   8   8   JSR $EF1F         ; The $66 request uses the same helper as re-entry.
83:E858   8   8   LDA #$02
83:E85A   8   8   JML $848F07       ; Tail-call the sequence service.
```

### 83:EF1F

Actor $67 attempts an allocation.

```asm
; Source    M   X   Instruction       Interpretation
83:EF1F   8   8   JSL $828321       ; The body allocator returns X16 with Z set on success.
```

### 83:EF23

Initialize the $66 child only after success.

```asm
; Source    M   X   Instruction       Interpretation
83:EF23   8  16   BNE $83:EF32      ; A full pool skips all stores.
83:EF25   8  16   INC $0000,X       ; Activate the body.
83:EF28   8  16   LDA #$66
83:EF2A   8  16   STA $000A,X       ; ID $66.
83:EF2D   8  16   LDA #$08
83:EF2F   8  16   STA $000B,X       ; Parameter eight. This path supplies neither a position nor an owner link.
83:EF32   8  16   SEP #$10          ; Restore byte indices.
83:EF34   8   8   RTS
```

### 83:E931

Encounter state one from the partner.

```asm
; Source    M   X   Instruction       Interpretation
83:E931   8   8   LDA #$01
83:E933   8   8   STA $1F7D         ; This value shortcuts phase eight when $66 samples it at $88:D3E8.
83:E936   8   8   STA $1F81         ; Mirror it in $1F81.
```

### 83:EE37

Actor $67 produces the signal watched at $88:D418.

```asm
; Source    M   X   Instruction       Interpretation
83:EE37   8   8   DEC $34
83:EE39   8   8   BNE $83:EE42      ; Wait for its private timer to reach zero.
83:EE3B   8   8   LDA #$10
83:EE3D   8   8   STA $03           ; Advance its own substate to $10.
83:EE3F   8   8   STA $1F40         ; Write the same nonzero value to $1F40.
83:EE42   8   8   JSL $848EEA       ; Tick.
83:EE46   8   8   RTS
```

### 83:EE47

Partner consumes the reciprocal signal from actor $66.

```asm
; Source    M   X   Instruction       Interpretation
83:EE47   8   8   LDA $1F42
83:EE4A   8   8   BEQ $83:EE50      ; A zero $1F42 keeps waiting.
83:EE4C   8   8   LDA #$04
83:EE4E   8   8   STA $01           ; Nonzero queues partner release, even if the $69 allocation failed.
83:EE50   8   8   RTS
```

### 80:FBD4

Type 3 ID $69 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FBD4   8   8   JSL $88DAD3       ; Dynamic actor requested by $66 after the group job or by $67 on re-entry.
80:FBD8   8   8   RTS
```

### 88:DAD3

Actor $69 outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:DAD3   8   8   LDX $01
88:DAD5   8   8   JMP ($DAD8,X)     ; Its first two words identify the initialization and active paths.
```

### 88:DB19

Actor $69 recognizes re-entry independently.

```asm
; Source    M   X   Instruction       Interpretation
88:DB19   8   8   LDA $1F7D
88:DB1C   8   8   CMP #$02
88:DB1E   8   8   BNE $88:DB2B      ; Only state two bypasses phase zero.
88:DB20   8   8   LDA #$08
88:DB22   8   8   STA $02           ; Start in phase eight.
88:DB24   8   8   LDA #$2E
88:DB26   8   8   STA $0C           ; Seed $2E.
88:DB28   8   8   JMP $DB2F         ; Jump to the initializer return.
```

### 88:DB2B

Ordinary $69 start.

```asm
; Source    M   X   Instruction       Interpretation
88:DB2B   8   8   LDA #$00
88:DB2D   8   8   STA $02           ; Begin its own sequence at zero.
88:DB2F   8   8   RTL
```

### 88:DB30

Partner active dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:DB30   8   8   LDX $02
88:DB32   8   8   JSR ($DB36,X)     ; Offset six selects the encounter-state writer.
88:DB35   8   8   RTL
```

### 88:DBD9

The $69 window gate is the earlier writer of encounter state two.

```asm
; Source    M   X   Instruction       Interpretation
88:DBD9   8   8   LDA $1F2C
88:DBDC   8   8   BMI $88:DBE9      ; A busy window prevents the transition.
88:DBDE   8   8   LDA #$08
88:DBE0   8   8   STA $02           ; Advance this actor to phase eight.
88:DBE2   8   8   LDA #$02
88:DBE4   8   8   STA $1F7D         ; Set $1F7D to two. The $66 request itself did not set it.
88:DBE7   8   8   STZ $0C           ; Clear this actor's timer.
```

### 80:F595

Short effect $42 at the final countdown.

```asm
; Source    M   X   Instruction       Interpretation
80:F595   8   8   JSL $88D852       ; Call its independent lifecycle.
80:F599   8   8   RTS
```

### 88:D852

Effect $42 uses a three-word state table.

```asm
; Source    M   X   Instruction       Interpretation
88:D852   8   8   LDX $01
88:D854   8   8   JMP ($D857,X)     ; Its final state scans for a live $66 rather than following an address.
```

### 88:D85D

Effect $42 starts at the final actor position and waits for its sequence flag.

```asm
; Source    M   X   Instruction       Interpretation
88:D85D   8   8   LDA #$02
88:D85F   8   8   STA $01           ; Advance to two.
88:D861   8   8   STZ $18
88:D863   8   8   STZ $12
88:D865   8   8   STZ $11
88:D867   8   8   LDA #$AA
88:D869   8   8   STA $16
88:D86B   8   8   REP #$20
88:D86D  16   8   LDA #$0BE4
88:D870  16   8   STA $05           ; Fixed X $0BE4.
88:D872  16   8   LDA #$05A7
88:D875  16   8   STA $08           ; Fixed Y $05A7.
88:D877  16   8   SEP #$20
88:D879   8   8   LDA #$00
88:D87B   8   8   JSL $848F07
88:D87F   8   8   LDA $0F
88:D881   8   8   BPL $88:D887      ; Wait until the sequence flag is negative.
88:D883   8   8   LDA #$04
88:D885   8   8   STA $01           ; Select state four.
88:D887   8   8   JSL $848EEA
88:D88B   8   8   JML $8280B4       ; Submit through the shared service.
```

### 88:D88F

Link by pooled actor ID, without spawning a duplicate.

```asm
; Source    M   X   Instruction       Interpretation
88:D88F   8   8   LDA #$66
88:D891   8   8   STA $0A           ; Replace this effect's ID for the duration of a search.
88:D893   8   8   JSL $84A1D0       ; Search the type 3 pool for $66.
88:D897   8   8   LDA #$42
88:D899   8   8   STA $0A           ; Restore $42 immediately.
88:D89B   8   8   TYA
88:D89C   8   8   BNE $88:D887      ; A nonzero result keeps this effect ticking while any match remains.
88:D89E   8   8   JML $828398       ; No match releases the effect.
```

### 84:A1D0

ID lookup used by the final effect.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30
84:A1D2  16  16   LDY #$0000        ; Clear the output byte count in Y16.
84:A1D5  16  16   LDX #$0E68        ; Scan from $0E68.
84:A1D8  16  16   LDA $0000,X
84:A1DB  16  16   BEQ $84:A1F7      ; Skip a zero first word.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare slot ID with the temporary query byte.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Save the matching slot address in the result buffer.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; The caller itself does not contribute to the count.
84:A1F5  16  16   INY               ; Count in two-byte units.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040        ; Advance one actor stride.
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8      ; Stop before $1228.
84:A202  16  16   SEP #$30          ; Return byte indices, so TYA in the caller tests the low result.
84:A204   8   8   RTL
```

### 80:FAF3

Type 3 $3C dialogue companion.

```asm
; Source    M   X   Instruction       Interpretation
80:FAF3   8   8   JSL $87ABA3       ; Uses the parameter provided at $88:D84C.
80:FAF7   8   8   RTS
```

### 87:ABA3

Companion state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:ABA3   8   8   LDX $01
87:ABA5   8   8   JMP ($ABA8,X)     ; Initialization and continuation converge on a subtype-based jump.
```

### 87:ABBC

Companion positions itself relative to the camera.

```asm
; Source    M   X   Instruction       Interpretation
87:ABBC  16   8   LDA $0B
87:ABBE  16   8   AND #$00FF        ; Mask +$0B to one byte before doubling.
87:ABC1  16   8   ASL A
87:ABC2  16   8   TAX
87:ABC3  16   8   LDA $D176,X       ; Use a two-byte offset pair.
87:ABC6  16   8   AND #$00FF
87:ABC9  16   8   CLC
87:ABCA  16   8   ADC $1E4D         ; Add camera X.
87:ABCD  16   8   STA $05
87:ABCF  16   8   LDA $D177,X
87:ABD2  16   8   AND #$00FF
87:ABD5  16   8   CLC
87:ABD6  16   8   ADC $1E50         ; Add camera Y.
87:ABD9  16   8   STA $08
```

### 87:ABF9

Companion subtype dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:ABF9   8   8   LDA $0B
87:ABFB   8   8   ASL A             ; Double the subtype, unlike the raw byte offsets at $88:D216.
87:ABFC   8   8   TAX
87:ABFD   8   8   JMP ($AC00,X)     ; Parameters five and eight share a destination. Six selects the other relevant handler.
```

### 87:AD03

Companion subtypes five and eight await the window.

```asm
; Source    M   X   Instruction       Interpretation
87:AD03   8   8   LDX $02
87:AD05   8   8   BNE $87:AD18      ; A nonzero local state goes to the running check.
87:AD07   8   8   LDA $1F3C
87:AD0A   8   8   BNE $87:AD0D      ; A nonzero dialogue state enables initialization.
87:AD0C   8   8   RTL               ; Wait with no change.
```

### 87:AD0D

First companion activation.

```asm
; Source    M   X   Instruction       Interpretation
87:AD0D   8   8   INC $02           ; Mark active.
87:AD0F   8   8   LDA #$05
87:AD11   8   8   JSL $848F07       ; Select sequence five.
87:AD15   8   8   JMP $ADD0         ; Tail-jump to the shared companion continuation.
```

### 87:AD18

Running check for parameters five and eight.

```asm
; Source    M   X   Instruction       Interpretation
87:AD18   8   8   LDA $1F3C
87:AD1B   8   8   CMP #$02
87:AD1D   8   8   BNE $87:AD23      ; Other values continue.
87:AD1F   8   8   JML $828398       ; A dialogue state of two releases this companion.
```

### 87:AD2F

Companion subtype six uses its own initialization.

```asm
; Source    M   X   Instruction       Interpretation
87:AD2F   8   8   LDX $02
87:AD31   8   8   BNE $87:AD49      ; A nonzero local state goes to its running check.
87:AD33   8   8   LDA $1F3C
87:AD36   8   8   BNE $87:AD39      ; A nonzero dialogue state permits initialization.
87:AD38   8   8   RTL               ; Wait.
```

### 87:AD39

Subtype six caches the dialogue byte.

```asm
; Source    M   X   Instruction       Interpretation
87:AD39   8   8   INC $02           ; Advance state.
87:AD3B   8   8   LDA $1F3D
87:AD3E   8   8   STA $33           ; Cache $1F3D locally.
87:AD40   8   8   LDA #$07
87:AD42   8   8   JSL $848F07       ; Select sequence seven.
87:AD46   8   8   JMP $ADD0         ; Tail-jump to the shared companion continuation.
```

### 87:AD49

Running check for parameter six.

```asm
; Source    M   X   Instruction       Interpretation
87:AD49   8   8   LDA $1F3C
87:AD4C   8   8   CMP #$02
87:AD4E   8   8   BNE $87:AD54      ; Other values continue.
87:AD50   8   8   JML $828398       ; A dialogue state of two releases this companion.
```

### 82:827D

Default actor setup shared by $66 and the temporary ID in the $41 producer.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Select state two.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A             ; Subtract one, then double for a two-byte row.
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; ID $66 selects $86:A6AE, beginning with $53.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; The adjacent key is $51.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Store the flags before the controller's final upper-bit merge.
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Reset the velocities and acceleration as words.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 82:8321

Body allocation contract for all four producers and companions.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X       ; Find a zero first word.
82:8329  16  16   BEQ $82:833B      ; Success preserves the slot address in X16.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Stride $40.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Upper limit $1228 exclusive.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Return one on exhaustion, with X still wide.
82:833A   8  16   RTL
```

### 82:833B

Common allocator success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and narrow A, retaining X16.
82:833D   8  16   RTL
```

### 82:8398

Release clears three words rather than wiping the record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear activity and outer state.
82:839C  16   8   STZ $02           ; Clear both inner states.
82:839E  16   8   STZ $0E           ; Clear the per-pass and sequence status bytes. Coordinates and timers survive.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 83:F74A

Shared window allocator entry.

```asm
; Source    M   X   Instruction       Interpretation
83:F74A   8   8   JSL $8282D3       ; Attempt a separate $20-byte effect slot. Returns X16 and Z set on success.
```

### 83:F74E

Successful window setup is the source of the busy bit.

```asm
; Source    M   X   Instruction       Interpretation
83:F74E   8  16   BNE $83:F77E      ; Failure does not raise the bit or initialize a new window.
83:F750   8  16   INC $0000,X       ; Activate the short record.
83:F753   8  16   LDA #$2A
83:F755   8  16   STA $000A,X       ; Set ID $2A.
83:F758   8  16   STA $1F3B         ; Also write $2A to $1F3B.
83:F75B   8  16   LDA #$80
83:F75D   8  16   TSB $1F2C         ; Set $1F2C bit seven.
83:F760   8  16   LDA $0000
83:F763   8  16   STA $0004,X       ; Copy the four byte arguments to +$04, +$05, +$07 and +$08.
83:F766   8  16   LDA $0002
83:F769   8  16   STA $0005,X
83:F76C   8  16   LDA $0004
83:F76F   8  16   STA $0007,X
83:F772   8  16   LDA $0006
83:F775   8  16   STA $0008,X
83:F778   8  16   LDA $0008
83:F77B   8  16   STA $0006,X       ; Store the final window selector in +$06.
83:F77E   8  16   SEP #$10          ; Restore byte indices.
83:F780   8   8   RTL
```

### 83:F623

Window closure clears the flag used by $66 and $69.

```asm
; Source    M   X   Instruction       Interpretation
83:F623   8   8   LDA #$80
83:F625   8   8   TRB $1F2C         ; Clear bit seven while preserving the other bits.
```

### 80:B087

Actor $66 requests group ten through the long-call wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:B087   8   8   JSR $B08B         ; Call the job launcher in the same bank.
80:B08A   8   8   RTL
```

### 80:B09A

Job launch signal after REP $20 and SEP $10.

```asm
; Source    M   X   Instruction       Interpretation
80:B09A  16   8   LDX #$10          ; Load the byte-sized busy value.
80:B09C  16   8   STX $0040         ; Set $0040 to $10. The job exit at $80:B127 clears it.
```

## Sources

- `docs/levels/x1-09-event-writer.md`
- `docs/levels/x1-event-review.md`
- `tools/parity/test_x1_09_event_writer.py`
- `tools/parity/capture_x1_gunvolt.py`
- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/Vile.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/RideArmorVile.cs`
- `XSharp/Engine/Players/X1CapsuleDialogueWindowControl.cs`
- `XSharp.Enemies.X1/NPCs/Zero.cs`

## Open questions

- The dispatch, stage tuples and script transitions are static. They do not show which records are active together or establish a canonical character name. The XSharp Zero NPC exposes poses, without a binding to this entry in the inspected class.
- Trace both allocation results for the $41 producer. It does not test the returned zero flag. Whether the pool can actually be exhausted then is unknown. The $67 producer, dialogue, companion and effect cases explicitly test for failure.
- Observe timing with the real scheduler, terrain output, window state and object-group job. Logical countdowns below count visits to the corresponding handler. The shared window backend, presentations and external jobs are not expanded in full.
- The existing nonzero-stage X1CapsuleDialogueWindowControl constructor asks X1CapsuleHologramData for a stage message. No equivalent of the three actor-selected windows and their encounter coordination was verified in that path.
