# X2 — B109. CF-0 role assembly under actor and small-slot pressure

Entry $08:C7B1 at file $0447B1, M8/X8 in the CF-0 role initializers. D points at the role, A selects a layout and +$16 is zero. Both the allocator and refresh reader install DBR $06, widen both registers and return with bank $06 and caller status. The enclosing owner enters mode $0A before testing the first vacancy. A failed group resets the vector cursor while leaving its role live. The same role later follows the old vector addresses for movement and commands.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Role | +$0C | 2 | Owner slot address. | `07:9418`, `07:A2DB` |
| Role | +$10 | 1 | Byte index of its first vector entry. Preserved on failure. | `08:C7E1`, `08:C85A`, `08:C88C`, `08:C8FF` |
| Role | +$16 | 1 | Family zero selects the first word. | `07:9A79`, `08:C7BF`, `08:C86F` |
| Low WRAM | $1F53 | 1 | Part completion bits read by the earlier owner slot. | `07:9556`, `07:9AF0` |
| Low WRAM | $1F65 | 2 | Vector cursor. Byte checks, word increments and word cleanup limit. | `08:C7F3`, `08:C841`, `08:C85C`, `08:C8DE` |
| WRAM | $7FBE00 | 64 | Up to 32 slot addresses shared among the roles. | `08:C84B`, `08:C897`, `08:C8E3`, `08:C905` |
| Child | +$00 | 2 | Occupancy and phase. Rewinding leaves subsequent fields intact. | `08:C7FA`, `08:C8E8` |
| Child | +$05 | 2 | Integer X at construction, refresh and movement. | `08:C82A`, `08:C8B5`, `08:C913` |
| Child | +$08 | 2 | Integer Y at construction, refresh and movement. | `08:C835`, `08:C8C0`, `08:C91F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:9AB0` | `F4 9A` | `07` | `07:9AF4` | `07:9A9D` | Action two selects the group-zero refresh path at step zero. |
| `07:93F1` | `D3 A2` | `07` | `07:A2D3` | `07:93F0` | Action two. |
| `07:93F9` | `E5 DA 00` | encoded | `00:DAE5` | `07:93F8` | Actor slot scan. |
| `07:941C` | `D4 E2 08` | encoded | `08:E2D4` | `07:941B` | Copy integer position. |
| `07:956A` | `D3 A2` | `07` | `07:A2D3` | `07:9569` | Action $16. |
| `07:9A7E` | `B1 C7 08` | encoded | `08:C7B1` | `07:9A7D` | Group zero. |
| `07:9AA6` | `D8 A2` | `07` | `07:A2D8` | `07:9AA5` | Owner movement. |
| `07:9AAB` | `F6 C8 08` | encoded | `08:C8F6` | `07:9AAA` | Four children. |
| `07:9B04` | `61 C8 08` | encoded | `08:C861` | `07:9B03` | Refresh with group zero. |
| `07:9B0A` | `05 C7 08` | encoded | `08:C705` | `07:9B09` | Distribute control. |
| `07:9ADE` | `DB C6 08` | encoded | `08:C6DB` | `07:9ADD` | Advance control. |
| `08:C7EE` | `70 DA 00` | encoded | `00:DA70` | `08:C7ED` | Select the pool. |
| `08:C858` | `D1 C8` | `08` | `08:C8D1` | `08:C857` | Group cleanup. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:A15D` | `03215D` | `08:C7C6` | 1 | 2 | 2 | 2 | Family zero. Offset two leads to the group directory. |
| `06:A15F` | `03215F` | `08:C7CE` | 8 | 2 | 2 | 16 | Operand `06:A15D`, first byte index 2. Eight offsets relative to $A15D. |
| `06:A16F` | `03216F` | `08:C7D2` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 18. Group 0. Count 4, high byte overlaps the first row. |
| `06:A170` | `032170` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 19. Group 0 row 0. Pool selector. High byte is the following ID. |
| `06:A171` | `032171` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 20. Y advances through `08:C831`. Group 0 row 0. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A179` | `032179` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 28. Group 0 row 1. Pool selector. High byte is the following ID. |
| `06:A17A` | `03217A` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 29. Y advances through `08:C831`. Group 0 row 1. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A182` | `032182` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 37. Group 0 row 2. Pool selector. High byte is the following ID. |
| `06:A183` | `032183` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 38. Y advances through `08:C831`. Group 0 row 2. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A18B` | `03218B` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 46. Group 0 row 3. Pool selector. High byte is the following ID. |
| `06:A18C` | `03218C` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 47. Y advances through `08:C831`. Group 0 row 3. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A194` | `032194` | `08:C7D2` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 55. Group 1. Count 4, high byte overlaps the first row. |
| `06:A195` | `032195` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 56. Group 1 row 0. Pool selector. High byte is the following ID. |
| `06:A196` | `032196` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 57. Y advances through `08:C831`. Group 1 row 0. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A19E` | `03219E` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 65. Group 1 row 1. Pool selector. High byte is the following ID. |
| `06:A19F` | `03219F` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 66. Y advances through `08:C831`. Group 1 row 1. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A1A7` | `0321A7` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 74. Group 1 row 2. Pool selector. High byte is the following ID. |
| `06:A1A8` | `0321A8` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 75. Y advances through `08:C831`. Group 1 row 2. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A1B0` | `0321B0` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 83. Group 1 row 3. Pool selector. High byte is the following ID. |
| `06:A1B1` | `0321B1` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 84. Y advances through `08:C831`. Group 1 row 3. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A1B9` | `0321B9` | `08:C7D2` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 92. Group 2. Count 5, high byte overlaps the first row. |
| `06:A1BA` | `0321BA` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 93. Group 2 row 0. Pool selector. High byte is the following ID. |
| `06:A1BB` | `0321BB` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 94. Y advances through `08:C831`. Group 2 row 0. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A1C3` | `0321C3` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 102. Group 2 row 1. Pool selector. High byte is the following ID. |
| `06:A1C4` | `0321C4` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 103. Y advances through `08:C831`. Group 2 row 1. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A1CC` | `0321CC` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 111. Group 2 row 2. Pool selector. High byte is the following ID. |
| `06:A1CD` | `0321CD` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 112. Y advances through `08:C831`. Group 2 row 2. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A1D5` | `0321D5` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 120. Group 2 row 3. Pool selector. High byte is the following ID. |
| `06:A1D6` | `0321D6` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 121. Y advances through `08:C831`. Group 2 row 3. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A1DE` | `0321DE` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 129. Group 2 row 4. Pool selector. High byte is the following ID. |
| `06:A1DF` | `0321DF` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 130. Y advances through `08:C831`. Group 2 row 4. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A1E7` | `0321E7` | `08:C7D2` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 138. Group 3. Count 5, high byte overlaps the first row. |
| `06:A1E8` | `0321E8` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 139. Group 3 row 0. Pool selector. High byte is the following ID. |
| `06:A1E9` | `0321E9` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 140. Y advances through `08:C831`. Group 3 row 0. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A1F1` | `0321F1` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 148. Group 3 row 1. Pool selector. High byte is the following ID. |
| `06:A1F2` | `0321F2` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 149. Y advances through `08:C831`. Group 3 row 1. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A1FA` | `0321FA` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 157. Group 3 row 2. Pool selector. High byte is the following ID. |
| `06:A1FB` | `0321FB` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 158. Y advances through `08:C831`. Group 3 row 2. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A203` | `032203` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 166. Group 3 row 3. Pool selector. High byte is the following ID. |
| `06:A204` | `032204` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 167. Y advances through `08:C831`. Group 3 row 3. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A20C` | `03220C` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 175. Group 3 row 4. Pool selector. High byte is the following ID. |
| `06:A20D` | `03220D` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 176. Y advances through `08:C831`. Group 3 row 4. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A215` | `032215` | `08:C7D2` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 184. Group 4. Count 2, high byte overlaps the first row. |
| `06:A216` | `032216` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 185. Group 4 row 0. Pool selector. High byte is the following ID. |
| `06:A217` | `032217` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 186. Y advances through `08:C831`. Group 4 row 0. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A21F` | `03221F` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 194. Group 4 row 1. Pool selector. High byte is the following ID. |
| `06:A220` | `032220` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 195. Y advances through `08:C831`. Group 4 row 1. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A228` | `032228` | `08:C7D2` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 203. Group 5. Count 4, high byte overlaps the first row. |
| `06:A229` | `032229` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 204. Group 5 row 0. Pool selector. High byte is the following ID. |
| `06:A22A` | `03222A` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 205. Y advances through `08:C831`. Group 5 row 0. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A232` | `032232` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 213. Group 5 row 1. Pool selector. High byte is the following ID. |
| `06:A233` | `032233` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 214. Y advances through `08:C831`. Group 5 row 1. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A23B` | `03223B` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 222. Group 5 row 2. Pool selector. High byte is the following ID. |
| `06:A23C` | `03223C` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 223. Y advances through `08:C831`. Group 5 row 2. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A244` | `032244` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 231. Group 5 row 3. Pool selector. High byte is the following ID. |
| `06:A245` | `032245` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 232. Y advances through `08:C831`. Group 5 row 3. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A24D` | `03224D` | `08:C7D2` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 240. Group 6. Count 5, high byte overlaps the first row. |
| `06:A24E` | `03224E` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 241. Group 6 row 0. Pool selector. High byte is the following ID. |
| `06:A24F` | `03224F` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 242. Y advances through `08:C831`. Group 6 row 0. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A257` | `032257` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 250. Group 6 row 1. Pool selector. High byte is the following ID. |
| `06:A258` | `032258` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 251. Y advances through `08:C831`. Group 6 row 1. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A260` | `032260` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 259. Group 6 row 2. Pool selector. High byte is the following ID. |
| `06:A261` | `032261` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 260. Y advances through `08:C831`. Group 6 row 2. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A269` | `032269` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 268. Group 6 row 3. Pool selector. High byte is the following ID. |
| `06:A26A` | `03226A` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 269. Y advances through `08:C831`. Group 6 row 3. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A272` | `032272` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 277. Group 6 row 4. Pool selector. High byte is the following ID. |
| `06:A273` | `032273` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 278. Y advances through `08:C831`. Group 6 row 4. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A27B` | `03227B` | `08:C7D2` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 286. Group 7. Count 5, high byte overlaps the first row. |
| `06:A27C` | `03227C` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 287. Group 7 row 0. Pool selector. High byte is the following ID. |
| `06:A27D` | `03227D` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 288. Y advances through `08:C831`. Group 7 row 0. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A285` | `032285` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 296. Group 7 row 1. Pool selector. High byte is the following ID. |
| `06:A286` | `032286` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 297. Y advances through `08:C831`. Group 7 row 1. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A28E` | `03228E` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 305. Group 7 row 2. Pool selector. High byte is the following ID. |
| `06:A28F` | `03228F` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 306. Y advances through `08:C831`. Group 7 row 2. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A297` | `032297` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 314. Group 7 row 3. Pool selector. High byte is the following ID. |
| `06:A298` | `032298` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 315. Y advances through `08:C831`. Group 7 row 3. ID, subtype, attributes, queue and two relative coordinate words. |
| `06:A2A0` | `0322A0` | `08:C7E5` | 1 | 2 | 2 | 2 | Operand `06:A15D`, first byte index 323. Group 7 row 4. Pool selector. High byte is the following ID. |
| `06:A2A1` | `0322A1` | `08:C802`, `08:C809`, `08:C810`, `08:C819`, `08:C822`, `08:C82D` | 1 | 8 | 1 + 1 + 1 + 1 + 2 + 2 | 8 | Operand `06:A15D`, first byte index 324. Y advances through `08:C831`. Group 7 row 4. ID, subtype, attributes, queue and two relative coordinate words. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:93EA

Commit owner state, then create up to six actors in descending role order.

```asm
; Source    M   X   Instruction       Interpretation
07:93EA   8   8   LDA #$0A
07:93EC   8   8   STA $01           ; Mode $0A is already committed when the first scan starts.
07:93EE   8   8   LDA #$02
07:93F0   8   8   JSR $A2D3         ; Action two, substep zero.
07:93F3   8   8   REP #$10
07:93F5   8  16   LDY #$0006
07:93F8   8  16   JSL $00DAE5       ; A vacancy has Z set.
07:93FC   8  16   BNE $07:9424      ; A miss keeps earlier reservations.
07:93FE   8  16   INC $0000,X
07:9401   8  16   LDA #$0E
07:9403   8  16   STA $000A,X
07:9406   8  16   TYA
07:9407   8  16   ASL A
07:9408   8  16   STA $000B,X       ; Roles $0C, $0A, $08, $06, $04 and $02.
07:940B   8  16   LDA $18
07:940D   8  16   STA $0018,X
07:9410   8  16   LDA $11
07:9412   8  16   STA $0011,X
07:9415   8  16   REP #$20
07:9417  16  16   TDC
07:9418  16  16   STA $000C,X       ; Back pointer in each role.
07:941B  16  16   JSL $08E2D4
07:941F  16  16   SEP #$20
07:9421   8  16   DEY
07:9422   8  16   BNE $07:93F8
07:9424   8  16   SEP #$10          ; Even an immediate miss proceeds through this tail.
07:9426   8   8   STZ $1F5B
07:9429   8   8   STZ $1F5A
07:942C   8   8   LDA #$02
07:942E   8   8   TSB $00C1
07:9431   8   8   STZ $1A
07:9433   8   8   STZ $1B
07:9435   8   8   STZ $36
07:9437   8   8   STZ $26
07:9439   8   8   LDA #$40
07:943B   8   8   STA $1E           ; Vertical acceleration 64 in 1/256 pixel units.
07:943D   8   8   STZ $27
07:943F   8   8   STZ $30
07:9441   8   8   LDA #$01
07:9443   8   8   STA $0E           ; The owner publishes even when no roles could be created.
07:9445   8   8   RTL
```

### 07:9551

Wait for both landing acknowledgements.

```asm
; Source    M   X   Instruction       Interpretation
07:9551   8   8   LDA #$83
07:9553   8   8   TSB $1F5B         ; Set the movement gate before testing completion.
07:9556   8   8   LDA $1F53
07:9559   8   8   AND #$0C
07:955B   8   8   CMP #$0C
07:955D   8   8   BNE $07:956F      ; Still waiting earlier in visit 176.
07:955F   8   8   LDA $1F5C
07:9562   8   8   BNE $07:956C
07:9564   8   8   INC $1F5C         ; Visit 177 first sees the two acknowledgements.
07:9567   8   8   LDA #$16
07:9569   8   8   JMP $A2D3         ; Install action $16.
```

### 07:9A73

Last role in the slot walk.

```asm
; Source    M   X   Instruction       Interpretation
07:9A73   8   8   LDA #$02
07:9A75   8   8   STA $01           ; Mode two remains set after an allocation failure.
07:9A77   8   8   STZ $12
07:9A79   8   8   STZ $16
07:9A7B   8   8   LDA #$00
07:9A7D   8   8   JML $08C7B1       ; Group zero needs one actor and three small slots.
```

### 07:9A8C

Acknowledge the command high bit before running the action.

```asm
; Source    M   X   Instruction       Interpretation
07:9A8C   8   8   LDA $1F56
07:9A8F   8   8   BPL $07:9A9B      ; Bit seven clear continues the previous action.
07:9A91   8   8   AND #$7F
07:9A93   8   8   JSR $A2D3
07:9A96   8   8   LDA #$80
07:9A98   8   8   TRB $1F56         ; On 121 retain action two in the low bits.
07:9A9B   8   8   LDX $02
07:9A9D   8   8   JSR ($9AAE,X)     ; Setup runs this visit.
07:9AA0   8   8   LDA $1F5B
07:9AA3   8   8   BMI $07:9AA8      ; Skip the owner delta when the high bit of $1F5B is set.
07:9AA5   8   8   JSR $A2D8
07:9AA8   8   8   LDA #$04
07:9AAA   8   8   JML $08C8F6       ; Four destinations even after group failure.
```

### 07:9AFD

Visit 121 reuses the construction layout.

```asm
; Source    M   X   Instruction       Interpretation
07:9AFD   8   8   LDA #$02
07:9AFF   8   8   STA $03
07:9B01   8   8   LDA #$00
07:9B03   8   8   JSL $08C861       ; Group zero supplies four coordinate pairs.
07:9B07   8   8   LDA #$00
07:9B09   8   8   JSL $08C705       ; Control selector zero follows in the same slot walk.
07:9B0D   8   8   RTS
```

### 07:9ADD

Advance before testing for completion.

```asm
; Source    M   X   Instruction       Interpretation
07:9ADD   8   8   JSL $08C6DB
07:9AE1   8   8   LDA $13
07:9AE3   8   8   CMP $19           ; Compare remaining dwell to the distributed tag.
07:9AE5   8   8   BNE $07:9AF3
07:9AE7   8   8   STZ $02
07:9AE9   8   8   STZ $03
07:9AEB   8   8   STZ $1F56
07:9AEE   8   8   LDA #$04
07:9AF0   8   8   TSB $1F53         ; On 176 change $08 to $0C.
07:9AF3   8   8   RTS
```

### 07:A2D3

Dispatch a new action at step zero.

```asm
; Source    M   X   Instruction       Interpretation
07:A2D3   8   8   STA $02
07:A2D5   8   8   STZ $03           ; The next lookup starts at the first step.
07:A2D7   8   8   RTS
```

### 07:A2D8

Apply one integer owner delta to a role.

```asm
; Source    M   X   Instruction       Interpretation
07:A2D8   8   8   PHP
07:A2D9   8   8   REP #$30
07:A2DB  16  16   LDX $0C           ; Owner slot address from assembly.
07:A2DD  16  16   LDA $0005,X
07:A2E0  16  16   SEC
07:A2E1  16  16   SBC $0022,X       ; Subtract the scheduler snapshot.
07:A2E4  16  16   CLC
07:A2E5  16  16   ADC $05
07:A2E7  16  16   STA $05
07:A2E9  16  16   LDA $0008,X
07:A2EC  16  16   SEC
07:A2ED  16  16   SBC $0024,X
07:A2F0  16  16   CLC
07:A2F1  16  16   ADC $08
07:A2F3  16  16   STA $08           ; Add the integer Y difference to this role.
07:A2F5  16  16   PLP
```

### 07:A2F6

Return with caller widths.

```asm
; Source    M   X   Instruction       Interpretation
07:A2F6   8   8   RTS               ; M8/X8 for the role under test.
```

### 08:C7B1

Resolve a family and group, then select the pool.

```asm
; Source    M   X   Instruction       Interpretation
08:C7B1   8   8   PHP
08:C7B2   8   8   PEA $0606         ; Two copies of bank six. Neither is the incoming bank.
08:C7B5   8   8   PLB
08:C7B6   8   8   REP #$30
08:C7B8  16  16   AND #$00FF        ; Discard incoming high A.
08:C7BB  16  16   ASL A
08:C7BC  16  16   STA $000E
08:C7BF  16  16   LDA $16
08:C7C1  16  16   AND #$00FF
08:C7C4  16  16   ASL A
08:C7C5  16  16   TAY
08:C7C6  16  16   LDA $A15D,Y       ; Family zero selects byte offset two.
08:C7C9  16  16   CLC
08:C7CA  16  16   ADC $000E
08:C7CD  16  16   TAY
08:C7CE  16  16   LDA $A15D,Y       ; Group word is relative to $A15D.
08:C7D1  16  16   TAY
08:C7D2  16  16   LDA $A15D,Y       ; Word overlaps the pool byte of the first child.
08:C7D5  16  16   INY
08:C7D6  16  16   AND #$00FF
08:C7D9  16  16   STA $0000
08:C7DC  16  16   SEP #$20
08:C7DE   8  16   LDA $1F65
08:C7E1   8  16   STA $10           ; Save a byte index before the first scan.
08:C7E3   8  16   REP #$20
08:C7E5  16  16   LDA $A15D,Y       ; Word overlaps the ID. Advance by one and retain only the pool selector.
08:C7E8  16  16   INY
08:C7E9  16  16   AND #$00FF
08:C7EC  16  16   TAX
08:C7ED  16  16   JSL $00DA70       ; Returns M8/X16 with Y still on the ID.
```

### 08:C7F1

Commit one slot and its vector entry only after both checks.

```asm
; Source    M   X   Instruction       Interpretation
08:C7F1   8  16   BNE $08:C857      ; Nonzero rejects the current group.
08:C7F3   8  16   LDA $1F65
08:C7F6   8  16   CMP #$40
08:C7F8   8  16   BCS $08:C857      ; A free candidate still needs room in the vector.
08:C7FA   8  16   INC $0000,X       ; Claim the slot.
08:C7FD   8  16   LDA $18
08:C7FF   8  16   STA $0018,X
08:C802   8  16   LDA $A15D,Y       ; ID, followed by subtype and two display fields.
08:C805   8  16   INY
08:C806   8  16   STA $000A,X
08:C809   8  16   LDA $A15D,Y
08:C80C   8  16   INY
08:C80D   8  16   STA $000B,X
08:C810   8  16   LDA $A15D,Y       ; Combine this attribute with the role byte.
08:C813   8  16   INY
08:C814   8  16   ORA $11
08:C816   8  16   STA $0011,X
08:C819   8  16   LDA $A15D,Y       ; Store the queue only during construction.
08:C81C   8  16   INY
08:C81D   8  16   STA $0012,X
08:C820   8  16   REP #$20
08:C822  16  16   LDA $A15D,Y       ; X displacement is a word.
08:C825  16  16   INY
08:C826  16  16   INY
08:C827  16  16   CLC
08:C828  16  16   ADC $05
08:C82A  16  16   STA $0005,X
08:C82D  16  16   LDA $A15D,Y       ; Y displacement ends the nine-byte row.
08:C830  16  16   INY
08:C831  16  16   INY
08:C832  16  16   CLC
08:C833  16  16   ADC $08
08:C835  16  16   STA $0008,X
08:C838  16  16   LDA $1F65
08:C83B  16  16   AND #$00FF
08:C83E  16  16   STA $0002
08:C841  16  16   INC $1F65         ; Two word increments advance the byte index by two. The high byte is zero in these controls.
08:C844  16  16   INC $1F65
08:C847  16  16   TXA
08:C848  16  16   LDX $0002
08:C84B  16  16   STA $7FBE00,X     ; Store the low-WRAM slot address including any intervening reservations.
08:C84F  16  16   DEC $0000
08:C852  16  16   BNE $08:C7E5
08:C854  16  16   PLB               ; Both exits consume the other copy of $06.
08:C855  16  16   PLP               ; Restore caller flags, including carry.
```

### 08:C856

Role receives its original flags.

```asm
; Source    M   X   Instruction       Interpretation
08:C856   8   8   RTL               ; No distinct return flag for success.
```

### 08:C857

Share cleanup for both failures.

```asm
; Source    M   X   Instruction       Interpretation
08:C857   8  16   JSR $C8D1         ; The helper returns M8/X8.
```

### 08:C85A

Return the cursor to this group start.

```asm
; Source    M   X   Instruction       Interpretation
08:C85A   8   8   LDA $10
08:C85C   8   8   STA $1F65         ; Next group can reuse these entries. No clearing of the vector.
08:C85F   8   8   BRA $08:C854      ; Common status restoration.
```

### 08:C861

Refresh coordinates and attribute through the role cursor.

```asm
; Source    M   X   Instruction       Interpretation
08:C861   8   8   PHP
08:C862   8   8   PEA $0606
08:C865   8   8   PLB
08:C866   8   8   REP #$30
08:C868  16  16   AND #$00FF
08:C86B  16  16   ASL A
08:C86C  16  16   STA $000E
08:C86F  16  16   LDA $16
08:C871  16  16   AND #$00FF
08:C874  16  16   ASL A
08:C875  16  16   TAY
08:C876  16  16   LDA $A15D,Y
08:C879  16  16   CLC
08:C87A  16  16   ADC $000E
08:C87D  16  16   TAY
08:C87E  16  16   LDA $A15D,Y       ; Second relative word resolves from the same base.
08:C881  16  16   TAY
08:C882  16  16   LDA $A15D,Y
08:C885  16  16   INY
08:C886  16  16   AND #$00FF
08:C889  16  16   STA $0000
08:C88C  16  16   LDA $10
08:C88E  16  16   AND #$00FF
08:C891  16  16   STA $0002
08:C894  16  16   LDX $0002
08:C897  16  16   LDA $7FBE00,X     ; Read an address without checking occupancy.
08:C89B  16  16   TAX
08:C89C  16  16   INY
08:C89D  16  16   INY
08:C89E  16  16   INY
08:C89F  16  16   SEP #$20
08:C8A1   8  16   LDA $A15D,Y       ; Skip the pool, ID and subtype.
08:C8A4   8  16   INY
08:C8A5   8  16   ORA $11
08:C8A7   8  16   STA $0011,X
08:C8AA   8  16   REP #$20
08:C8AC  16  16   INY               ; Skip the queue field.
08:C8AD  16  16   LDA $A15D,Y
08:C8B0  16  16   INY
08:C8B1  16  16   INY
08:C8B2  16  16   CLC
08:C8B3  16  16   ADC $05
08:C8B5  16  16   STA $0005,X       ; X fraction untouched.
08:C8B8  16  16   LDA $A15D,Y
08:C8BB  16  16   INY
08:C8BC  16  16   INY
08:C8BD  16  16   CLC
08:C8BE  16  16   ADC $08
08:C8C0  16  16   STA $0008,X       ; Y fraction untouched.
08:C8C3  16  16   INC $0002
08:C8C6  16  16   INC $0002
08:C8C9  16  16   DEC $0000
08:C8CC  16  16   BNE $08:C894      ; Refresh count comes from this layout.
08:C8CE  16  16   PLB
08:C8CF  16  16   PLP
```

### 08:C8D0

Return after refresh.

```asm
; Source    M   X   Instruction       Interpretation
08:C8D0   8   8   RTL               ; Restore byte widths for the next selector.
```

### 08:C8D1

Release only destinations already committed for this role.

```asm
; Source    M   X   Instruction       Interpretation
08:C8D1   8  16   REP #$30
08:C8D3  16  16   LDA $10
08:C8D5  16  16   AND #$00FF
08:C8D8  16  16   STA $0002
08:C8DB  16  16   LDX $0002
08:C8DE  16  16   CPX $1F65         ; Stop at the current end before dereferencing.
08:C8E1  16  16   BEQ $08:C8F3      ; A failure on the first record skips all clears.
08:C8E3  16  16   LDA $7FBE00,X
08:C8E7  16  16   TAX
08:C8E8  16  16   STZ $0000,X       ; Clear just the occupancy and phase word. Retain IDs, positions and vector entries.
08:C8EB  16  16   INC $0002
08:C8EE  16  16   INC $0002
08:C8F1  16  16   BRA $08:C8DB
```

### 08:C8F3

Return with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
08:C8F3  16  16   SEP #$30          ; Force M8/X8.
08:C8F5   8   8   RTS
```

### 08:C8F6

Translate every destination using the role delta.

```asm
; Source    M   X   Instruction       Interpretation
08:C8F6   8   8   PHP
08:C8F7   8   8   REP #$30
08:C8F9  16  16   AND #$00FF        ; Caller supplies a fixed count even for failed groups.
08:C8FC  16  16   STA $0000
08:C8FF  16  16   LDA $10
08:C901  16  16   AND #$00FF
08:C904  16  16   TAX
08:C905  16  16   LDA $7FBE00,X     ; Neither cursor limit nor occupancy is checked.
08:C909  16  16   TAY
08:C90A  16  16   LDA $05
08:C90C  16  16   SEC
08:C90D  16  16   SBC $22
08:C90F  16  16   CLC
08:C910  16  16   ADC $0005,Y
08:C913  16  16   STA $0005,Y       ; Add the role X difference.
08:C916  16  16   LDA $08
08:C918  16  16   SEC
08:C919  16  16   SBC $24
08:C91B  16  16   CLC
08:C91C  16  16   ADC $0008,Y
08:C91F  16  16   STA $0008,Y       ; Three role visits can add the same Y difference to one destination.
08:C922  16  16   INX
08:C923  16  16   INX
08:C924  16  16   DEC $0000
08:C927  16  16   BNE $08:C905      ; Continue until the caller count is exhausted.
08:C929  16  16   PLP
```

### 08:C92A

Return directly to the slot walk.

```asm
; Source    M   X   Instruction       Interpretation
08:C92A   8   8   RTL               ; M8/X8 restored.
```

## Sources

- `docs/parity/native-mechaniloid/README.md`
- `docs/parity/native-code/x2/x2-actor-0e.md`
- `docs/parity/native-code/x2/x2-shared-08c705.md`
- `docs/parity/native-code/x2/x2-shared-08c861.md`
- `tools/parity/test_x2_cf0_links.py`
- `tools/parity/test_x2_crab_rematch.py`
- `tools/parity/test_x2_solar_descent.py`

## Open questions

- Stage 00 event 72 at $29:D616 allocates type 3 ID $0E at (7296,864). In the CPU control the task byte clears on visit 4 and the owner assembles on 39. Without pressure the five role offsets are 0, 4, 14, 24 and 32 in a 40-byte vector. Five other actor reservations leave the final role allocated but omit all four children of its group. Releasing one before 39 restores them. Releasing one on 45 leaves only 32 bytes used through 121. The nominal activation evidence in XSharp 999a448e remains a separate control.
- At six available small slots three failed groups leave offsets 0, 4, 4, 4 and 12 with 12 bytes used. On 43 one pixel of owner travel becomes three pixels at each of five repeated destinations, including an inactive slot. This is a controlled pressure result. Neither the preceding vector contents nor the number of reservations is inferred from play.
- The eight group counts are 4, 4, 5, 5, 2, 4, 5 and 5. The first five allocate during assembly. The direct reader controls include the other three for byte-width verification. Refresh skips pool, ID, subtype and queue, replacing the attribute and both integer coordinates even for an inactive destination. A subsequent sequence write can replace the attributes again in the same visit.
- The normal first command pair is consumed on 121. On 176 the owner tests before the roles write $08 then $0C to $1F53. The transition to action $16 is on 177. A later group order on 348 produces $20, $22, $23, $2B, $2F on 411. The owner switches to action six on 412. The test uses two ordered CPU walks per visit with a controlled player, camera, task delay and presentation drains. It does not reproduce displayed fields.
