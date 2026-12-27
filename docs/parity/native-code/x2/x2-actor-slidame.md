# X2 — Slidame body ownership and the two attachment paths

X2 USA 637079014421563283CDED6AEAA0604597B2E33C. Body $01:AD40 starts at headerless file 0x00AD40. Enemy $04 claims a shared stage byte and reserves two small slots. Small $03 follows the body. Small $05 tests body phase $06 after the enemy pass and constructs both $06 sides. The $03 field uses a third pool. Bank $06 data is interpreted using the actor convention and checked against the existing placement and encounter packet. A one-sided trail allocation failure can be masked away by the body before field creation. SlidameSideDevice.cs retains a separate allocationStopped flag. The lethal hit requests the explosion and reserves fragments before a row-two drop draw. The smaller records consume their velocity draws on dispatch. Slidame.OnBreak skips the drop draw in the managed comparison.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Stage low RAM | $1F5E | 1 | Body claim. Zero allows a new owner, one is claimed, two signals release to both small attachments. | `01:AE26`, `01:AE30`, `01:AEF6`, `01:B017`, `01:E6BE`, `01:E817`, `01:B0B1` |
| Stage low RAM | $1F5D | 1 | Local to this encounter, reset after the claim and incremented on reservation failure or window exit. This use gives no cross-stage invariant. | `01:AE72`, `01:AEEF`, `01:B026` |
| Body | +$01 | 1 | Even phase offset $00 through $0E. Both departure and a separate health path can reach $0A. | `01:AD44`, `01:AD8E`, `01:AF81`, `01:B015`, `01:B024`, `01:B09B` |
| Body | +$0B | 1 | Placement subtype. The five known placements use values zero through four. There is no local bounds check before the anchor lookup. | `01:AE58`, `01:B053`, `01:B109`, `01:B1F4` |
| Body | +$27 | 1 | Set to one. The low seven bits must remain nonzero for either small attachment to keep following. | `01:AE3F`, `01:E707`, `01:E874`, `01:E8B4`, `01:AD58`, `01:ADF9` |
| Body | +$28 | 1 | Player weapon damage row three. The row-two pickup request is a separate immediate at $01:AD86. | `01:AE4B`, `01:AD4E`, `01:AD86` |
| Body | +$33 | 4 | Even absolute integer anchor words X and Y, read from bank $06 at stride four. | `01:AE66`, `01:AE6E`, `01:B0DA`, `01:B0EA` |
| Body | +$38 | 2 | Temporary direction word during approach. Its high byte shares storage with the later first side address. | `01:AF26`, `01:AF44`, `01:E8FC` |
| Body | +$39 | 2 | Left $06 side slot address written through the $05 owner link. | `01:E8FC`, `01:AF96`, `01:AD92` |
| Body | +$3B | 2 | Right $06 side slot address. Both body-side references are low RAM words. | `01:E92D`, `01:AF9B`, `01:AD97` |
| Body | +$3D | 1 | Byte cursor into the subtype reset list. Incremented five times per command. | `01:B020`, `01:B05A`, `01:B086`, `01:B08E` |
| Body | +$3E | 1 | Pair readiness counter. The body increments it when the phase AND equals four. Both sides test it for zero. | `01:AEE1`, `01:AFA6`, `01:B2D4` |
| Small $03 and $05 | +$1E | 2 | Body direct-page address, written with TDC. The owner checks use activity, ID and health. | `01:AEB2`, `01:AEDC`, `01:E6F9`, `01:E860`, `01:E8A0` |
| Small $05 | +$01 | 1 | Phase four excludes repeat side creation. The initial phase falls through to phase two. | `01:E812`, `01:E85C`, `01:E8D5` |
| Side $06 | +$33 | 2 | Body backlink copied from the small $05 owner word. | `01:E901`, `01:E932`, `01:B175`, `01:B2D2`, `01:B34C` |
| Side $06 | +$37 | 1 | Bit zero can be set on a failed small-slot request. The body clears both low flags if either is absent. | `01:B1EA`, `01:B252`, `01:AFAC`, `01:AFBF`, `01:AFC9` |
| Side $06 | +$02 | 1 | Outward interval counter, then waiting and return countdown. | `01:B26D`, `01:B267`, `01:B2DB`, `01:B2FC`, `01:B334` |
| Side $06 | +$03 | 1 | Number of accepted $07 children, consumed one at a time during the return. | `01:B27B`, `01:B294`, `01:B326`, `01:B330` |
| Side $06 | +$3B | 1 | Saved outward partial interval plus one. | `01:B263`, `01:B2F6` |
| Side $06 | +$0B | 1 | Byte offset zero for the left and two for the right. The outward speeds are -512 and +512 in units of 1/256 pixel per update, reversed at magnitude 128 on return. | `01:E8E3`, `01:E914`, `01:B20F`, `01:B2E9` |
| Side $06 | +$3D | 2 | Integer target X based on the body X and the subtype table. Of ten indexed offsets only variant two left (+16) and variant four right (-32) are nonzero. | `01:B200`, `01:B203`, `01:B206` |
| Small $07 | +$1E | 2 | The owning side address copied from D. The child's ordinal at +$03 follows the side count. | `01:B29C`, `01:B296` |
| Field $03 | +$1E | 2 | Side address, distinct from the body link. | `01:B400` |
| Field $03 | +$29 | 2 | Body address copied from the side backlink. | `01:B403`, `01:B405` |
| Field table | $06BF3D | 20 | Ten relative little-endian word offsets, one per variant and side. A count prefix precedes six-byte records with subtype, flags and signed X,Y offsets. Counts in left and right pairs are 3/3, 4/4, 5/5, 5/5 and 5/6. | `01:B3B4`, `01:B3B9`, `01:B3D6`, `01:B3DD`, `01:B3EA`, `01:B3F4` |
| Side $06 | +$3C | 1 | Countdown initialized from the field list length before the flag test. | `01:B3BC`, `01:B418` |
| Side $06 | +$38 | 1 | Dismantling counter. Low two bits gate the four-update cadence. Bit seven is set before final teardown. | `01:B1EC`, `01:B194`, `01:B19C`, `01:B1A8`, `01:EA18` |
| Side $06 | +$3A | 1 | Dismantling ordinal matched by the small $07 trail. The fourth-update comparison happens before INC. | `01:B1EE`, `01:B1A0`, `01:B1B8`, `01:E952` |
| Small $07 | +$03 | 1 | One-based creation ordinal for outward movement, return and dismantling. | `01:B296`, `01:E955`, `01:E9B7`, `01:E9F2`, `01:EA14` |
| Low RAM | $0A04 | 1 | Horizontal bits consumed by the body. With player phase two and ladder action $26, $28 or $2A either bit suffices. Otherwise both must be set. | `01:ADB0`, `01:ADCD` |
| Low RAM | $09FE | 1 | Raw request 50 sent to direct damage. HP at $09FF retains bit seven after the request. | `01:ADEC`, `01:ADEF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:AE16` | `26 AE` | `01` | `01:AE26` | `01:AD46` | Claim. |
| `01:AE18` | `FA AE` | `01` | `01:AEFA` | `01:AD46` | Wait. |
| `01:AE1A` | `41 AF` | `01` | `01:AF41` | `01:AD46` | Move. |
| `01:AE1C` | `86 AF` | `01` | `01:AF86` | `01:AD46` | Coordinate the pair. |
| `01:AE1E` | `02 B0` | `01` | `01:B002` | `01:AD46` | Depart. |
| `01:AE20` | `1B B0` | `01` | `01:B01B` | `01:AD46` | Check the window. |
| `01:AE22` | `51 B0` | `01` | `01:B051` | `01:AD46` | Consume the reset list. |
| `01:AE24` | `9E B0` | `01` | `01:B09E` | `01:AD46` | Retire. |
| `00:FB96` | `76 FC` | `00` | `00:FC76` | `00:D225` | Enemy $04 body. |
| `00:FC77` | `40 AD 01` | encoded | `01:AD40` | `00:FC76` | Enemy $04 body controller. |
| `00:FB9A` | `80 FC` | `00` | `00:FC80` | `00:D225` | Enemy $06 side. |
| `00:FC81` | `58 B1 01` | encoded | `01:B158` | `00:FC80` | Enemy $06 side controller. |
| `00:F659` | `EA F6` | `00` | `00:F6EA` | `00:D01C` | Small $03 follower. |
| `00:F6EB` | `BE E6 01` | encoded | `01:E6BE` | `00:F6EA` | Small $03 follower controller. |
| `00:F65D` | `F4 F6` | `00` | `00:F6F4` | `00:D01C` | Small $05 spawner. |
| `00:F6F5` | `12 E8 01` | encoded | `01:E812` | `00:F6F4` | Small $05 spawner controller. |
| `01:AE34` | `22 DA 00` | encoded | `00:DA22` | `01:AE33` | Initialize phase two. |
| `01:AE7C` | `97 DA 00` | encoded | `00:DA97` | `01:AE7B` | Request small slot one. |
| `01:AE88` | `97 DA 00` | encoded | `00:DA97` | `01:AE87` | Request small slot two. |
| `01:AEF3` | `4B DB 00` | encoded | `00:DB4B` | `01:AEF2` | Release on reservation failure. |
| `01:B0AE` | `4B DB 00` | encoded | `00:DB4B` | `01:B0AD` | Release after reset. |
| `01:AE2C` | `4B DB 00` | encoded | `00:DB4B` | `01:AE2B` | Reject a duplicate body. |
| `01:AF24` | `B5 B0` | `01` | `01:B0B5` | `01:AF23` | Initial direction. |
| `01:AF42` | `B5 B0` | `01` | `01:B0B5` | `01:AF41` | Direction during motion. |
| `01:AF64` | `D5 B0` | `01` | `01:B0D5` | `01:AF63` | Arrival test. |
| `01:AF84` | `1B B0` | `01` | `01:B01B` | `01:AF83` | Recheck after arrival. |
| `01:E6E1` | `E5 E6` | `01` | `01:E6E5` | `01:E6CA` | Initialize $03. |
| `01:E6E3` | `F7 E6` | `01` | `01:E6F7` | `01:E6CA` | Track the owner. |
| `01:E844` | `4A E8` | `01` | `01:E84A` | `01:E814` | Initialize $05. |
| `01:E846` | `5E E8` | `01` | `01:E85E` | `01:E814` | Wait for body phase six. |
| `01:E848` | `9A E8` | `01` | `01:E89A` | `01:E814` | Track without spawning again. |
| `01:E8D8` | `E5 DA 00` | encoded | `00:DAE5` | `01:E8D7` | Left slot. |
| `01:E907` | `E5 DA 00` | encoded | `00:DAE5` | `01:E906` | Right slot. |
| `01:E724` | `5C DB 00` | encoded | `00:DB5C` | `01:E723` | Clear $03. |
| `01:E93B` | `5C DB 00` | encoded | `00:DB5C` | `01:E93A` | Clear $05. |
| `01:E6C6` | `21 E7` | `01` | `01:E721` | `01:E6C5` | Pre-dispatch release. |
| `01:E81F` | `38 E9` | `01` | `01:E938` | `01:E81E` | Post-dispatch release. |
| `01:B01C` | `F8 B0` | `01` | `01:B0F8` | `01:B01B` | Return the window test in carry. |
| `01:B1D0` | `DE B1` | `01` | `01:B1DE` | `01:B15E` | Setup. |
| `01:B1D2` | `48 B2` | `01` | `01:B248` | `01:B15E` | Outward motion. |
| `01:B1D4` | `D0 B2` | `01` | `01:B2D0` | `01:B15E` | Wait. |
| `01:B1D6` | `06 B3` | `01` | `01:B306` | `01:B15E` | Return. |
| `01:B1D8` | `4A B3` | `01` | `01:B34A` | `01:B15E` | Await departure. |
| `01:B1DA` | `61 B3` | `01` | `01:B361` | `01:B15E` | Flag transfer. |
| `01:B1DC` | `70 B3` | `01` | `01:B370` | `01:B15E` | Final owner check. |
| `00:F661` | `FE F6` | `00` | `00:F6FE` | `00:D01C` | Small $07 dispatch. |
| `00:F6FF` | `40 E9 01` | encoded | `01:E940` | `00:F6FE` | Trail controller. |
| `01:B276` | `97 DA 00` | encoded | `00:DA97` | `01:B275` | Reserve an outward trail. |
| `01:B2FF` | `9B B3` | `01` | `01:B39B` | `01:B2FE` | Spawn field records. |
| `01:B3C4` | `7D DA 00` | encoded | `00:DA7D` | `01:B3C3` | Allocate a field. |
| `01:B397` | `5C DB 00` | encoded | `00:DB5C` | `01:B396` | Release the side. |
| `01:B409` | `1D B4` | `01` | `01:B41D` | `01:B408` | Round field X for this side. |
| `01:E977` | `90 E9` | `01` | `01:E990` | `01:E942` | Trail initialization. |
| `01:E979` | `A4 E9` | `01` | `01:E9A4` | `01:E942` | Trail follow test. |
| `00:CEEF` | `C1 D1` | `00` | `00:D1C1` | `00:CEEE` | Normal enemy pass. |
| `00:CF3A` | `08 D0` | `00` | `00:D008` | `00:CF39` | Normal small pass. |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Select active enemies. |
| `01:B1B1` | `2B B1 01` | encoded | `01:B12B` | `01:B1B0` | One subtype-seven request per dismantled side. |
| `01:B12F` | `97 DA 00` | encoded | `00:DA97` | `01:B12E` | Reserve one small fragment slot. |
| `01:E97B` | `CF E9` | `01` | `01:E9CF` | `01:E942` | Trail wait. |
| `01:E97D` | `EB E9` | `01` | `01:E9EB` | `01:E942` | Return queue. |
| `01:E97F` | `0D EA` | `01` | `01:EA0D` | `01:E942` | Inward travel. |
| `01:E981` | `83 E9` | `01` | `01:E983` | `01:E942` | Breaking phase. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:BB59` | `033B59` | `01:AFE7`, `01:AFEC`, `01:AFF1`, `01:AFF6` | 16 | 4 | 1 + 1 + 1 + 1 | 64 | Sixteen drift choices. Each row holds little-endian right and upward velocities in units of 1/256 pixel. |
| `06:BB99` | `033B99` | `01:B060` | 5 | 2 | 2 | 10 | Each variant adds its byte cursor to a directory-relative offset in DBR $06. |
| `06:BBA3` | `033BA3` | `01:B066`, `01:B06F`, `01:B075` | 16 | 5 | 1 + 2 + 2 | 80 | Operand `06:BB99`, first byte index 10. Variant 0 reset commands. Read the selector byte, absolute X and absolute Y. The first byte is read again at $01:B07D. |
| `06:BBF3` | `033BF3` | `01:B066` | 1 | 1 | 1 | 1 | Operand `06:BB99`, first byte index 90. Variant 0 terminator. The $FF branch skips both coordinate loads. |
| `06:BBF4` | `033BF4` | `01:B066`, `01:B06F`, `01:B075` | 33 | 5 | 1 + 2 + 2 | 165 | Operand `06:BB99`, first byte index 91. Variant 1 reset commands. Read the selector byte, absolute X and absolute Y. The first byte is read again at $01:B07D. |
| `06:BC99` | `033C99` | `01:B066` | 1 | 1 | 1 | 1 | Operand `06:BB99`, first byte index 256. Variant 1 terminator. The $FF branch skips both coordinate loads. |
| `06:BC9A` | `033C9A` | `01:B066`, `01:B06F`, `01:B075` | 40 | 5 | 1 + 2 + 2 | 200 | Operand `06:BB99`, first byte index 257. Variant 2 reset commands. Read the selector byte, absolute X and absolute Y. The first byte is read again at $01:B07D. |
| `06:BD62` | `033D62` | `01:B066` | 1 | 1 | 1 | 1 | Operand `06:BB99`, first byte index 457. Variant 2 terminator. The $FF branch skips both coordinate loads. |
| `06:BD63` | `033D63` | `01:B066`, `01:B06F`, `01:B075` | 40 | 5 | 1 + 2 + 2 | 200 | Operand `06:BB99`, first byte index 458. Variant 3 reset commands. Read the selector byte, absolute X and absolute Y. The first byte is read again at $01:B07D. |
| `06:BE2B` | `033E2B` | `01:B066` | 1 | 1 | 1 | 1 | Operand `06:BB99`, first byte index 658. Variant 3 terminator. The $FF branch skips both coordinate loads. |
| `06:BE2C` | `033E2C` | `01:B066`, `01:B06F`, `01:B075` | 40 | 5 | 1 + 2 + 2 | 200 | Operand `06:BB99`, first byte index 659. Variant 4 reset commands. Read the selector byte, absolute X and absolute Y. The first byte is read again at $01:B07D. |
| `06:BEF4` | `033EF4` | `01:B066` | 1 | 1 | 1 | 1 | Operand `06:BB99`, first byte index 859. Variant 4 terminator. The $FF branch skips both coordinate loads. |
| `06:BEF5` | `033EF5` | `01:AE60`, `01:AE68` | 5 | 4 | 2 + 2 | 20 | Five absolute X/Y anchor pairs. Each word loses bit zero before storage. |
| `06:BF09` | `033F09` | `01:B110` | 5 | 2 | 2 | 10 | Vertical margins V in the camera and player admission test. |
| `06:BF1D` | `033F1D` | `01:B211` | 2 | 2 | 2 | 4 | Left and right outward X velocities in 1/256 pixel units. |
| `06:BF21` | `033F21` | `01:B2EC`, `01:B2F1` | 2 | 2 | 1 + 1 | 4 | Return X velocities assembled from low and high bytes, +128 and -128. |
| `06:BF25` | `033F25` | `01:B200` | 10 | 2 | 2 | 20 | Signed endpoint adjustment by body subtype then left or right. |
| `06:BF39` | `033F39` | `01:B2A8` | 2 | 2 | 2 | 4 | Trail X offsets +8 and -6 before the side moves. |
| `06:BF3D` | `033F3D` | `01:B3B4` | 10 | 2 | 2 | 20 | Ten list starts in byte offsets relative to $06:BF3D, ordered by body variant then left/right. |
| `06:BF51` | `033F51` | `01:B3B9` | 1 | 1 | 1 | 1 | Operand `06:BF3D`, first byte index 20. Variant 0, left count 3. |
| `06:BF64` | `033F64` | `01:B3B9` | 1 | 1 | 1 | 1 | Operand `06:BF3D`, first byte index 39. Variant 0, right count 3. |
| `06:BF77` | `033F77` | `01:B3B9` | 1 | 1 | 1 | 1 | Operand `06:BF3D`, first byte index 58. Variant 1, left count 4. |
| `06:BF90` | `033F90` | `01:B3B9` | 1 | 1 | 1 | 1 | Operand `06:BF3D`, first byte index 83. Variant 1, right count 4. |
| `06:BFA9` | `033FA9` | `01:B3B9` | 1 | 1 | 1 | 1 | Operand `06:BF3D`, first byte index 108. Variant 2, left count 5. |
| `06:BFC8` | `033FC8` | `01:B3B9` | 1 | 1 | 1 | 1 | Operand `06:BF3D`, first byte index 139. Variant 2, right count 5. |
| `06:BFE7` | `033FE7` | `01:B3B9` | 1 | 1 | 1 | 1 | Operand `06:BF3D`, first byte index 170. Variant 3, left count 5. |
| `06:C006` | `034006` | `01:B3B9` | 1 | 1 | 1 | 1 | Operand `06:BF3D`, first byte index 201. Variant 3, right count 5. |
| `06:C025` | `034025` | `01:B3B9` | 1 | 1 | 1 | 1 | Operand `06:BF3D`, first byte index 232. Variant 4, left count 5. |
| `06:C044` | `034044` | `01:B3B9` | 1 | 1 | 1 | 1 | Operand `06:BF3D`, first byte index 263. Variant 4, right count 6. |
| `06:BF52` | `033F52` | `01:B3D6`, `01:B3DD`, `01:B3EA`, `01:B3F4` | 3 | 6 | 1 + 1 + 2 + 2 | 18 | Operand `06:BF3D`, first byte index 21. Y advances through `01:B3FE`. Variant 0, left. After the count the CPU reads one subtype, one flags byte and two little-endian position words per field. DBR $06, word Y. The test verifies each effective address. |
| `06:BF65` | `033F65` | `01:B3D6`, `01:B3DD`, `01:B3EA`, `01:B3F4` | 3 | 6 | 1 + 1 + 2 + 2 | 18 | Operand `06:BF3D`, first byte index 40. Y advances through `01:B3FE`. Variant 0, right. After the count the CPU reads one subtype, one flags byte and two little-endian position words per field. DBR $06, word Y. The test verifies each effective address. |
| `06:BF78` | `033F78` | `01:B3D6`, `01:B3DD`, `01:B3EA`, `01:B3F4` | 4 | 6 | 1 + 1 + 2 + 2 | 24 | Operand `06:BF3D`, first byte index 59. Y advances through `01:B3FE`. Variant 1, left. After the count the CPU reads one subtype, one flags byte and two little-endian position words per field. DBR $06, word Y. The test verifies each effective address. |
| `06:BF91` | `033F91` | `01:B3D6`, `01:B3DD`, `01:B3EA`, `01:B3F4` | 4 | 6 | 1 + 1 + 2 + 2 | 24 | Operand `06:BF3D`, first byte index 84. Y advances through `01:B3FE`. Variant 1, right. After the count the CPU reads one subtype, one flags byte and two little-endian position words per field. DBR $06, word Y. The test verifies each effective address. |
| `06:BFAA` | `033FAA` | `01:B3D6`, `01:B3DD`, `01:B3EA`, `01:B3F4` | 5 | 6 | 1 + 1 + 2 + 2 | 30 | Operand `06:BF3D`, first byte index 109. Y advances through `01:B3FE`. Variant 2, left. After the count the CPU reads one subtype, one flags byte and two little-endian position words per field. DBR $06, word Y. The test verifies each effective address. |
| `06:BFC9` | `033FC9` | `01:B3D6`, `01:B3DD`, `01:B3EA`, `01:B3F4` | 5 | 6 | 1 + 1 + 2 + 2 | 30 | Operand `06:BF3D`, first byte index 140. Y advances through `01:B3FE`. Variant 2, right. After the count the CPU reads one subtype, one flags byte and two little-endian position words per field. DBR $06, word Y. The test verifies each effective address. |
| `06:BFE8` | `033FE8` | `01:B3D6`, `01:B3DD`, `01:B3EA`, `01:B3F4` | 5 | 6 | 1 + 1 + 2 + 2 | 30 | Operand `06:BF3D`, first byte index 171. Y advances through `01:B3FE`. Variant 3, left. After the count the CPU reads one subtype, one flags byte and two little-endian position words per field. DBR $06, word Y. The test verifies each effective address. |
| `06:C007` | `034007` | `01:B3D6`, `01:B3DD`, `01:B3EA`, `01:B3F4` | 5 | 6 | 1 + 1 + 2 + 2 | 30 | Operand `06:BF3D`, first byte index 202. Y advances through `01:B3FE`. Variant 3, right. After the count the CPU reads one subtype, one flags byte and two little-endian position words per field. DBR $06, word Y. The test verifies each effective address. |
| `06:C026` | `034026` | `01:B3D6`, `01:B3DD`, `01:B3EA`, `01:B3F4` | 5 | 6 | 1 + 1 + 2 + 2 | 30 | Operand `06:BF3D`, first byte index 233. Y advances through `01:B3FE`. Variant 4, left. After the count the CPU reads one subtype, one flags byte and two little-endian position words per field. DBR $06, word Y. The test verifies each effective address. |
| `06:C045` | `034045` | `01:B3D6`, `01:B3DD`, `01:B3EA`, `01:B3F4` | 6 | 6 | 1 + 1 + 2 + 2 | 36 | Operand `06:BF3D`, first byte index 264. Y advances through `01:B3FE`. Variant 4, right. After the count the CPU reads one subtype, one flags byte and two little-endian position words per field. DBR $06, word Y. The test verifies each effective address. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:AD40

Body dispatch with an even phase byte.

```asm
; Source    M   X   Instruction       Interpretation
01:AD40   8   8   LDA $1F           ; DBR=$06 with M8/X8 at the outer type 3 scan. The test uses D=$0D18 for the body and $0D58/$0D98 for the two devices.
01:AD42   8   8   TSB $11           ; Restore the saved flag subset.
01:AD44   8   8   LDX $01
01:AD46   8   8   JSR ($AE16,X)     ; The index is already a byte offset. Recheck activity after dispatch.
01:AD49   8   8   LDA $00
01:AD4B   8   8   BNE $01:AD4E
```

### 01:AD4D

Inactive return after the entry dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
01:AD4D   8  16   RTL               ; On duplicate and reservation failure $00:DB4B leaves X16. The preceding activity test at $01:AD49 can therefore run with either index width.
```

### 01:AE26

Reject a second body.

```asm
; Source    M   X   Instruction       Interpretation
01:AE26   8   8   LDA $1F5E
01:AE29   8   8   BEQ $01:AE30      ; Only a zero stage byte reaches the claim. A duplicate takes the general slot release and never clears the existing claim.
01:AE2B   8   8   JSL $00DB4B
```

### 01:AE2F

Duplicate owner return.

```asm
; Source    M   X   Instruction       Interpretation
01:AE2F   8  16   RTS               ; $00:DB4B normalizes M8 and leaves X16 for RTS and the inactive body check.
```

### 01:AE30

Claim the stage and select the fixed destination.

```asm
; Source    M   X   Instruction       Interpretation
01:AE30   8   8   INC $1F5E         ; Set the shared byte to one before the first reservation.
01:AE33   8   8   JSL $00DA22
01:AE37   8   8   LDA $11
01:AE39   8   8   AND #$0E
01:AE3B   8   8   STA $1F
01:AE3D   8   8   LDA #$01
01:AE3F   8   8   STA $27
01:AE41   8   8   LDA #$02
01:AE43   8   8   STA $26
01:AE45   8   8   LDA #$04
01:AE47   8   8   STA $12           ; Set category $04.
01:AE49   8   8   LDA #$03
01:AE4B   8   8   STA $28           ; Set the damage row to three. $06:F3A4 plus its word at offset six plus weapon ID one gives $06:F4C9, damage five.
01:AE4D   8   8   STZ $04
01:AE4F   8   8   STZ $07
01:AE51   8   8   REP #$20
01:AE53  16   8   LDA #$BB45
01:AE56  16   8   STA $20
01:AE58  16   8   LDA $0B
01:AE5A  16   8   AND #$00FF
01:AE5D  16   8   ASL A
01:AE5E  16   8   ASL A
01:AE5F  16   8   TAX               ; The low subtype times four reaches the table through byte X.
01:AE60  16   8   LDA $BEF5,X       ; Bank $06 has absolute X,Y words from $06BEF5. The five placements resolve to (6528,410), (1408,3338), (896,2466), (640,1442) and (1920,258). Both words are masked to even pixels.
01:AE63  16   8   AND #$FFFE
01:AE66  16   8   STA $33
01:AE68  16   8   LDA $BEF7,X
01:AE6B  16   8   AND #$FFFE
01:AE6E  16   8   STA $35
01:AE70  16   8   SEP #$20
01:AE72   8   8   STZ $1F5D         ; Reset the companion transition byte.
01:AE75   8   8   LDA #$01
01:AE77   8   8   JSL $08C690
01:AE7B   8   8   JSL $00DA97       ; The allocator returns a word index with Z set for success.
```

### 01:AE7F

Reserve both small slots before publishing their links.

```asm
; Source    M   X   Instruction       Interpretation
01:AE7F   8  16   BNE $01:AEED
01:AE81   8  16   STX $0000
01:AE84   8  16   INC $0000,X       ; Occupy the first slot so the second search skips it.
01:AE87   8  16   JSL $00DA97
01:AE8B   8  16   BNE $01:AEE7
01:AE8D   8  16   STX $0002
01:AE90   8  16   LDX $0000
01:AE93   8  16   LDA #$03
01:AE95   8  16   STA $000A,X       ; Type $03 goes to the saved first slot.
01:AE98   8  16   STZ $000B,X
01:AE9B   8  16   LDA $11
01:AE9D   8  16   STA $0011,X
01:AEA0   8  16   LDA $18
01:AEA2   8  16   STA $0018,X
01:AEA5   8  16   REP #$20
01:AEA7  16  16   LDA $05
01:AEA9  16  16   STA $0005,X
01:AEAC  16  16   LDA $08
01:AEAE  16  16   STA $0008,X
01:AEB1  16  16   TDC
01:AEB2  16  16   STA $001E,X       ; Store D as the first owner word after copying integer coordinates.
01:AEB5  16  16   SEP #$20
01:AEB7   8  16   LDX $0002
01:AEBA   8  16   INC $0000,X
01:AEBD   8  16   LDA #$05
01:AEBF   8  16   STA $000A,X       ; Type $05 goes to the second slot.
01:AEC2   8  16   STZ $000B,X
01:AEC5   8  16   LDA $11
01:AEC7   8  16   STA $0011,X
01:AECA   8  16   LDA $18
01:AECC   8  16   STA $0018,X
01:AECF   8  16   REP #$20
01:AED1  16  16   LDA $05
01:AED3  16  16   STA $0005,X
01:AED6  16  16   LDA $08
01:AED8  16  16   STA $0008,X
01:AEDB  16  16   TDC
01:AEDC  16  16   STA $001E,X       ; Both small slots refer to the same body.
01:AEDF  16  16   SEP #$30
01:AEE1   8   8   STZ $3E
01:AEE3   8   8   STZ $1E
01:AEE5   8   8   BRA $01:AEFA      ; Run the wait condition immediately.
```

### 01:AEE7

Handle small allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
01:AEE7   8  16   LDX $0000
01:AEEA   8  16   DEC $0000,X       ; Undo the first reservation only when the second fails.
01:AEED   8  16   SEP #$10
01:AEEF   8   8   INC $1F5D         ; Both failures increment the transition byte, release the body and clear the claim.
01:AEF2   8   8   JSL $00DB4B
```

### 01:AEF6

Release the failed reservation claim.

```asm
; Source    M   X   Instruction       Interpretation
01:AEF6   8  16   STZ $1F5E         ; $00:DB4B has already cleared the header and left the index width at 16 bits.
01:AEF9   8  16   RTS
```

### 00:DA97

Search the forty small slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X       ; A zero header word identifies a free slot.
00:DA9F  16  16   BEQ $00:DAFF
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Step $20 from $1818 up to exclusive $1D18. Exhaustion returns A equal to one.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01
00:DAB0   8  16   RTL
```

### 00:DAE5

Search the fifteen enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30
00:DAE7  16  16   LDX #$0D18
00:DAEA  16  16   LDA $0000,X       ; Test the full header word at stride $40 from $0D18 to exclusive $10D8.
00:DAED  16  16   BEQ $00:DAFF
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01
00:DAFE   8  16   RTL
```

### 00:DAFF

Shared allocator success return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and narrow A. X still contains a sixteen-bit slot address.
00:DB01   8  16   RTL
```

### 00:DB4B

Body release can clear a separate occupancy byte.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C
00:DB51   8  16   BEQ $00:DB5C      ; If +$0C is zero, skip the bank $7E write.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB
00:DB58   8  16   STZ $0000,X       ; Clear one byte at the owner-supplied offset.
00:DB5B   8  16   PLB
```

### 00:DB5C

Clear slot header and status.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00           ; Clear three words. The owner link at +$1E survives. The routine preserves either incoming index width.
00:DB60  16  16   STZ $02
00:DB62  16  16   STZ $0E
00:DB64  16  16   SEP #$20
00:DB66   8  16   RTL
```

### 00:D008

Normal small-slot pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818
00:D00D  16   8   TCD               ; D identifies the active record.
00:D00E  16   8   SEP #$30
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Double the small type, then call the bank zero table.
```

### 00:D221

Enemy dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Double the enemy ID and jump through the separate word table.
```

### 00:FC76

Enemy $04 body entry.

```asm
; Source    M   X   Instruction       Interpretation
00:FC76   8   8   JSL $01AD40       ; Pass the selected slot in D to bank $01.
00:FC7A   8   8   RTS
```

### 00:FC80

Enemy $06 side entry.

```asm
; Source    M   X   Instruction       Interpretation
00:FC80   8   8   JSL $01B158       ; Pass the selected slot in D to bank $01.
00:FC84   8   8   RTS
```

### 00:F6EA

Small $03 follower entry.

```asm
; Source    M   X   Instruction       Interpretation
00:F6EA   8   8   JSL $01E6BE       ; Pass the selected slot in D to bank $01.
00:F6EE   8   8   RTS
```

### 00:F6F4

Small $05 spawner entry.

```asm
; Source    M   X   Instruction       Interpretation
00:F6F4   8   8   JSL $01E812       ; Pass the selected slot in D to bank $01.
00:F6F8   8   8   RTS
```

### 01:AEFA

Player proximity enables motion.

```asm
; Source    M   X   Instruction       Interpretation
01:AEFA   8   8   REP #$20
01:AEFC  16   8   LDA $09DD
01:AEFF  16   8   SEC
01:AF00  16   8   SBC $05
01:AF02  16   8   BPL $01:AF08
01:AF04  16   8   EOR #$FFFF
01:AF07  16   8   INC A
01:AF08  16   8   CMP #$0060
01:AF0B  16   8   BCS $01:AF38      ; Reject absolute integer X distance at least 96.
01:AF0D  16   8   LDA $09E0
01:AF10  16   8   SEC
01:AF11  16   8   SBC $08
01:AF13  16   8   BPL $01:AF19
01:AF15  16   8   EOR #$FFFF
01:AF18  16   8   INC A
01:AF19  16   8   CMP #$0040
01:AF1C  16   8   BCS $01:AF38      ; Reject absolute integer Y distance at least 64.
01:AF1E  16   8   LDA #$0001
01:AF21  16   8   STA $37
01:AF23  16   8   JSR $B0B5
01:AF26  16   8   STA $38           ; The direction word temporarily overlaps the future left pointer at +$39.
01:AF28  16   8   SEP #$20
01:AF2A   8   8   LDA #$02
01:AF2C   8   8   JSL $08C690
01:AF30   8   8   LDA #$4F
01:AF32   8   8   STA $20
01:AF34   8   8   LDA #$04
01:AF36   8   8   STA $01           ; Select motion state $04.
```

### 01:AF38

Wait continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:AF38  16   8   SEP #$20          ; Activation can fall through with M8 after the phase store. A failed proximity test branches here with M16. Both continue with byte A.
01:AF3A   8   8   JSL $08C673
01:AF3E   8   8   JMP $B01B         ; Check the encounter window even on the activation tick.
```

### 01:AF41

Moving body selects direction again.

```asm
; Source    M   X   Instruction       Interpretation
01:AF41   8   8   JSR $B0B5         ; The helper returns a word accumulator.
```

### 01:AF44

Move and test the destination.

```asm
; Source    M   X   Instruction       Interpretation
01:AF44  16   8   STA $38
01:AF46  16   8   ASL A
01:AF47  16   8   ASL A
01:AF48  16   8   TAX               ; Index a four-byte vector by direction, now in 0..15.
01:AF49  16   8   REP #$20
01:AF4B  16   8   LDA $BB59,X
01:AF4E  16   8   STA $1A
01:AF50  16   8   LDA $BB5B,X
01:AF53  16   8   STA $1C
01:AF55  16   8   SEP #$20
01:AF57   8   8   LDA #$1E
01:AF59   8   8   STA $37
01:AF5B   8   8   JSL $00D9AF       ; Integrate before checking for arrival.
01:AF5F   8   8   JSL $08C673
01:AF63   8   8   JSR $B0D5
01:AF66   8   8   BEQ $01:AF6B      ; Snap only on Z. Otherwise route to the same window check.
01:AF68   8   8   JMP $B01B
```

### 01:AF6B

Arrival precedes validation of the encounter window.

```asm
; Source    M   X   Instruction       Interpretation
01:AF6B   8   8   STZ $04           ; Zero both fractions and copy the stored integer destination.
01:AF6D   8   8   LDA $33
01:AF6F   8   8   STA $05
01:AF71   8   8   LDA $34
01:AF73   8   8   STA $06
01:AF75   8   8   STZ $07
01:AF77   8   8   LDA $35
01:AF79   8   8   STA $08
01:AF7B   8   8   LDA $36
01:AF7D   8   8   STA $09
01:AF7F   8   8   LDA #$06
01:AF81   8   8   STA $01           ; Phase $06 can still be replaced by $0C in the next routine.
01:AF83   8   8   JMP $B01B
```

### 01:B0B5

Select one of sixteen vectors.

```asm
; Source    M   X   Instruction       Interpretation
01:B0B5   8   8   REP #$20
01:B0B7  16   8   LDA $05
01:B0B9  16   8   STA $0000
01:B0BC  16   8   LDA $08
01:B0BE  16   8   STA $0002
01:B0C1  16   8   LDA $33
01:B0C3  16   8   STA $0004
01:B0C6  16   8   LDA $35
01:B0C8  16   8   STA $0006
01:B0CB  16   8   JSL $08DD85       ; Pass current and target X,Y pairs as four scratch words.
01:B0CF  16   8   INC A
01:B0D0  16   8   AND #$001F        ; Mask the incremented result to five bits then halve it.
01:B0D3  16   8   LSR A
01:B0D4  16   8   RTS
```

### 01:B0D5

Two-axis arrival test.

```asm
; Source    M   X   Instruction       Interpretation
01:B0D5   8   8   REP #$20
01:B0D7  16   8   LDA $05
01:B0D9  16   8   SEC
01:B0DA  16   8   SBC $33
01:B0DC  16   8   BPL $01:B0E2
01:B0DE  16   8   EOR #$FFFF
01:B0E1  16   8   INC A
01:B0E2  16   8   AND #$FFFC
01:B0E5  16   8   BNE $01:B0F5      ; Reject absolute X delta of four or more.
01:B0E7  16   8   LDA $08
01:B0E9  16   8   SEC
01:B0EA  16   8   SBC $35
01:B0EC  16   8   BPL $01:B0F2
01:B0EE  16   8   EOR #$FFFF
01:B0F1  16   8   INC A
01:B0F2  16   8   AND #$FFFC        ; For a near X, Z now reflects a Y delta below four. SEP preserves Z.
01:B0F5  16   8   SEP #$20
01:B0F7   8   8   RTS
```

### 01:B002

Moving away.

```asm
; Source    M   X   Instruction       Interpretation
01:B002   8   8   JSL $00D813
01:B006   8   8   BCS $01:B013      ; When carry is set, take the release signal path. When the Intro camera moves to X=6143 at visit 315 the screen test parks the owner first. $01:B01B sees the wider gate only on 316. Moving the camera on 314 takes the gate immediately.
01:B008   8   8   JSL $00D9AF
01:B00C   8   8   JSL $08C673
01:B010   8   8   JMP $B01B
```

### 01:B013

Signal the attachments.

```asm
; Source    M   X   Instruction       Interpretation
01:B013   8   8   LDA #$0A
01:B015   8   8   STA $01
01:B017   8   8   INC $1F5E         ; Advance a normal claim from one to two and enter state $0A.
01:B01A   8   8   RTS
```

### 01:B09E

Final motion.

```asm
; Source    M   X   Instruction       Interpretation
01:B09E   8   8   JSL $00D813
01:B0A2   8   8   BCS $01:B0AD      ; This carry test can retire the body.
01:B0A4   8   8   JSL $00D9AF
01:B0A8   8   8   JSL $08C673
01:B0AC   8   8   RTS
```

### 01:B0AD

Release the claim.

```asm
; Source    M   X   Instruction       Interpretation
01:B0AD   8   8   JSL $00DB4B       ; Release the owner record. The callee returns with M8/X16.
```

### 01:B0B1

Return the stage claim after disposal.

```asm
; Source    M   X   Instruction       Interpretation
01:B0B1   8  16   STZ $1F5E         ; Clear $1F5E after the slot release. The reset request in $1F5D is still one.
01:B0B4   8  16   RTS
```

### 01:ADF3

Body tail.

```asm
; Source    M   X   Instruction       Interpretation
01:ADF3   8  16   SEP #$10          ; The ordinary Intro tail arrives with X16. SEP normalizes X8 for the following checks. The accepted crush and the paired low-bit rejection reach this SEP in X8. The activity and ID failures arrive in X16.
01:ADF5   8   8   LDA $01
01:ADF7   8   8   BEQ $01:AE0E
01:ADF9   8   8   LDA $27
01:ADFB   8   8   AND #$7F
01:ADFD   8   8   BEQ $01:AE0E      ; The low seven health bits must be nonzero. A lethal hit leaves $80 in the HP byte. This branch then skips the final $01:AE0A submission.
01:ADFF   8   8   LDA $1F5E
01:AE02   8   8   CMP #$02
01:AE04   8   8   BEQ $01:AE0E      ; Suppress both tail services when the latch equals two.
01:AE06   8   8   JSL $08D752
01:AE0A   8   8   JML $00D859
```

### 01:AE0E

Return from the body.

```asm
; Source    M   X   Instruction       Interpretation
01:AE0E   8   8   RTL               ; Return before the later services.
```

### 01:B158

The side reads its own owner link.

```asm
; Source    M   X   Instruction       Interpretation
01:B158   8   8   LDA $39
01:B15A   8   8   STA $11
01:B15C   8   8   LDX $01
01:B15E   8   8   JSR ($B1D0,X)     ; Dispatch the side phase before owner checks. At the visit-221 exit both sides move before starting dismantling. The two movement requests are still present when $09CC=16.
01:B161   8   8   LDA $00
01:B163   8   8   BEQ $01:B1CF
01:B165   8   8   LDA $01
01:B167   8   8   CMP #$0C
01:B169   8   8   BEQ $01:B1CF
01:B16B   8   8   LDA $38
01:B16D   8   8   BNE $01:B194
01:B16F   8   8   LDA $11
01:B171   8   8   STA $39
01:B173   8   8   REP #$10
01:B175   8  16   LDX $33           ; Look up the body through the side word at +$33.
01:B177   8  16   LDA $0011,X
01:B17A   8  16   AND #$0E
01:B17C   8  16   TSB $11
01:B17E   8  16   LDA $0000,X
01:B181   8  16   BEQ $01:B194
01:B183   8  16   LDX $33
01:B185   8  16   LDA $0001,X
01:B188   8  16   CMP #$0A
01:B18A   8  16   BCS $01:B194      ; Owner phase $0A or higher takes the same path as an absent owner.
01:B18C   8  16   SEP #$10
01:B18E   8   8   LDA $00
01:B190   8   8   BEQ $01:B1CF
01:B192   8   8   BRA $01:B1BA
```

### 00:DA22

Enemy initialization.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Start the body at phase $02.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A             ; The setup index uses ID minus one, unlike the dispatch index.
00:DA2D   8   8   ASL A
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X
00:DA32   8   8   STA $16
00:DA34   8   8   LDA $A34E,X
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11
00:DA44   8   8   STZ $30
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Clear three words of movement data.
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E
00:DA4E  16   8   SEP #$20
00:DA50   8   8   RTL
```

### 01:E6BE

Small $03 sees release before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:E6BE   8   8   LDA $1F5E
01:E6C1   8   8   CMP #$02
01:E6C3   8   8   BNE $01:E6C8
01:E6C5   8   8   JSR $E721         ; Release clears activity and phase. Execution still reaches the phase-zero handler.
01:E6C8   8   8   LDX $01
01:E6CA   8   8   JSR ($E6E1,X)
01:E6CD   8   8   REP #$10
01:E6CF   8  16   LDX $1E
01:E6D1   8  16   LDA $0011,X
01:E6D4   8  16   STA $11           ; Copy owner flags before checking this slot again.
01:E6D6   8  16   SEP #$10
01:E6D8   8   8   LDA $00
01:E6DA   8   8   BEQ $01:E6E0      ; Setting phase two alone does not reactivate a cleared slot.
01:E6DC   8   8   JML $00D859
```

### 01:E6E0

Small $03 inactive return.

```asm
; Source    M   X   Instruction       Interpretation
01:E6E0   8   8   RTL               ; No tail service.
```

### 01:E6E5

Small $03 initializes and falls through.

```asm
; Source    M   X   Instruction       Interpretation
01:E6E5   8   8   LDA #$04
01:E6E7   8   8   STA $12
01:E6E9   8   8   LDA #$02
01:E6EB   8   8   STA $16
01:E6ED   8   8   LDA #$00
01:E6EF   8   8   JSL $08C690
01:E6F3   8   8   LDA #$02
01:E6F5   8   8   STA $01           ; The first pass immediately reaches owner validation.
```

### 01:E6F7

Small $03 follows the body.

```asm
; Source    M   X   Instruction       Interpretation
01:E6F7   8   8   REP #$10
01:E6F9   8  16   LDX $1E
01:E6FB   8  16   LDA $0000,X
01:E6FE   8  16   BEQ $01:E721      ; The owner must still be active.
01:E700   8  16   LDA $000A,X
01:E703   8  16   CMP #$04
01:E705   8  16   BNE $01:E721      ; Require enemy ID $04.
01:E707   8  16   LDA $0027,X
01:E70A   8  16   AND #$7F
01:E70C   8  16   BEQ $01:E721      ; Also require nonzero health in bits 0 through 6.
01:E70E   8  16   REP #$20
01:E710  16  16   LDA $0005,X
01:E713  16  16   STA $05           ; Copy both integer coordinates. Fractions are excluded.
01:E715  16  16   LDA $0008,X
01:E718  16  16   STA $08
01:E71A  16  16   SEP #$30
01:E71C   8   8   JSL $08C673
01:E720   8   8   RTS
```

### 01:E721

Small $03 removal.

```asm
; Source    M   X   Instruction       Interpretation
01:E721   8  16   SEP #$10
01:E723   8   8   JSL $00DB5C       ; Enter the common header clear directly, skipping the occupancy write.
01:E727   8   8   RTS
```

### 01:E812

Small $05 handles release after dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:E812   8   8   LDX $01
01:E814   8   8   JSR ($E844,X)     ; Some states return with a word index. Until REP or SEP selects the index width, only byte A is used.
01:E817   8   8   LDA $1F5E
01:E81A   8   8   CMP #$02
01:E81C   8   8   BNE $01:E821
```

### 01:E81E

Consume the parked owner's release signal.

```asm
; Source    M   X   Instruction       Interpretation
01:E81E   8  16   JSR $E938         ; Test the stage signal after the state handler. After following a phase-$0A parked body, this cleanup executes with X16. $01:E938 normalizes X8 before releasing the current record.
```

### 01:E821

Check the attachment after cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:E821   8   8   LDA $00
01:E823   8   8   BEQ $01:E843
01:E825   8   8   REP #$10
01:E827   8  16   LDX $1E
01:E829   8  16   LDA $0011,X
01:E82C   8  16   STA $11
01:E82E   8  16   LDA $0001,X
01:E831   8  16   SEP #$10
01:E833   8   8   CMP #$04          ; The common tail is reached for owner phase $04 or unsigned phase at least $08.
01:E835   8   8   BEQ $01:E83D
01:E837   8   8   CMP #$08
01:E839   8   8   BCS $01:E83D
01:E83B   8   8   BRA $01:E843
```

### 01:E83D

Small $05 tail.

```asm
; Source    M   X   Instruction       Interpretation
01:E83D   8   8   SEP #$10
01:E83F   8   8   JML $00D859       ; Same service as small $03.
```

### 01:E843

Small $05 quiet return.

```asm
; Source    M   X   Instruction       Interpretation
01:E843   8   8   RTL               ; Inactive slots skip the tail.
```

### 01:E84A

Small $05 initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:E84A   8   8   LDA #$04
01:E84C   8   8   STA $12
01:E84E   8   8   LDA #$02
01:E850   8   8   STA $16
01:E852   8   8   LDA #$03
01:E854   8   8   JSL $08C690
01:E858   8   8   STZ $02           ; Clear the local phase marker then enter phase two.
01:E85A   8   8   LDA #$02
01:E85C   8   8   STA $01
```

### 01:E85E

Activity check.

```asm
; Source    M   X   Instruction       Interpretation
01:E85E   8   8   REP #$10
01:E860   8  16   LDX $1E
01:E862   8  16   LDA $0000,X
01:E865   8  16   BNE $01:E86A
01:E867   8  16   BRL $01:E938      ; On failure take the long branch to the shared $05 release.
```

### 01:E86A

Type $04 check.

```asm
; Source    M   X   Instruction       Interpretation
01:E86A   8  16   LDA $000A,X
01:E86D   8  16   CMP #$04
01:E86F   8  16   BEQ $01:E874
01:E871   8  16   BRL $01:E938      ; On failure take the long branch to the shared $05 release.
```

### 01:E874

Nonzero masked health check.

```asm
; Source    M   X   Instruction       Interpretation
01:E874   8  16   LDA $0027,X
01:E877   8  16   AND #$7F
01:E879   8  16   BNE $01:E87E
01:E87B   8  16   BRL $01:E938      ; On failure take the long branch to the shared $05 release.
```

### 01:E89A

Activity after spawning check.

```asm
; Source    M   X   Instruction       Interpretation
01:E89A   8   8   REP #$10
01:E89C   8  16   LDA #$01
01:E89E   8  16   STA $02
01:E8A0   8  16   LDX $1E
01:E8A2   8  16   LDA $0000,X
01:E8A5   8  16   BNE $01:E8AA
01:E8A7   8  16   BRL $01:E938      ; On failure take the long branch to the shared $05 release.
```

### 01:E8AA

Type after spawning check.

```asm
; Source    M   X   Instruction       Interpretation
01:E8AA   8  16   LDA $000A,X
01:E8AD   8  16   CMP #$04
01:E8AF   8  16   BEQ $01:E8B4
01:E8B1   8  16   BRL $01:E938      ; On failure take the long branch to the shared $05 release.
```

### 01:E8B4

Masked health after spawning check.

```asm
; Source    M   X   Instruction       Interpretation
01:E8B4   8  16   LDA $0027,X
01:E8B7   8  16   AND #$7F
01:E8B9   8  16   BNE $01:E8BE
01:E8BB   8  16   BRL $01:E938      ; On failure take the long branch to the shared $05 release.
```

### 01:E87E

Small $05 copies coordinates before deciding to spawn.

```asm
; Source    M   X   Instruction       Interpretation
01:E87E   8  16   REP #$20
01:E880  16  16   LDA $0005,X
01:E883  16  16   STA $05
01:E885  16  16   LDA $0008,X
01:E888  16  16   STA $08
01:E88A  16  16   SEP #$20
01:E88C   8  16   LDA $0001,X       ; Read the owner phase, distinct from the attachment phase.
01:E88F   8  16   CMP #$06
01:E891   8  16   BEQ $01:E8D1      ; Only phase $06 reaches the pair constructor.
01:E893   8  16   SEP #$10
01:E895   8   8   JSL $08C673
01:E899   8   8   RTS
```

### 01:E8BE

Small $05 continues following.

```asm
; Source    M   X   Instruction       Interpretation
01:E8BE   8  16   REP #$20
01:E8C0  16  16   LDA $0005,X
01:E8C3  16  16   STA $05           ; Phase four refreshes both coordinates without repeating either allocation.
01:E8C5  16  16   LDA $0008,X
01:E8C8  16  16   STA $08
01:E8CA  16  16   SEP #$20
01:E8CC   8  16   JSL $08C673
01:E8D0   8  16   RTS
```

### 01:E8D1

Latch the one-time side request.

```asm
; Source    M   X   Instruction       Interpretation
01:E8D1   8  16   SEP #$10
01:E8D3   8   8   LDA #$04
01:E8D5   8   8   STA $01           ; Move to phase four before calling the enemy allocator.
01:E8D7   8   8   JSL $00DAE5       ; With one free enemy slot only the first call returns a valid address. With no free enemy slots both return X=$10D8 and A=1, Z clear. Both constructor paths still run.
```

### 01:E8DB

Create the left side.

```asm
; Source    M   X   Instruction       Interpretation
01:E8DB   8  16   INC $0000,X       ; Increment the returned header without testing Z here. The increment can therefore reach the next pool. Two failures put 2 in $10D8, the last type/subtype is $06/02 and both body links equal $10D8.
01:E8DE   8  16   LDA #$06
01:E8E0   8  16   STA $000A,X
01:E8E3   8  16   STZ $000B,X
01:E8E6   8  16   REP #$21
01:E8E8  16  16   LDA $08
01:E8EA  16  16   ADC #$0005
01:E8ED  16  16   STA $0008,X
01:E8F0  16  16   LDA $05
01:E8F2  16  16   SEC
01:E8F3  16  16   SBC #$0010
01:E8F6  16  16   STA $0005,X       ; Place subtype zero at body X minus 16 and Y plus 5.
01:E8F9  16  16   TXA
01:E8FA  16  16   LDY $1E
01:E8FC  16  16   STA $0039,Y       ; Give the body its first side address and store the body address in the side.
01:E8FF  16  16   LDA $1E
01:E901  16  16   STA $0033,X
01:E904  16  16   SEP #$30
01:E906   8   8   JSL $00DAE5       ; Request another enemy slot.
```

### 01:E90A

Create the right side.

```asm
; Source    M   X   Instruction       Interpretation
01:E90A   8  16   INC $0000,X       ; Again no local allocation failure branch.
01:E90D   8  16   LDA #$06
01:E90F   8  16   STA $000A,X
01:E912   8  16   LDA #$02
01:E914   8  16   STA $000B,X
01:E917   8  16   REP #$21
01:E919  16  16   LDA $05
01:E91B  16  16   ADC #$000E
01:E91E  16  16   STA $0005,X       ; Place subtype two at body X plus 14 and Y plus 5.
01:E921  16  16   LDA $08
01:E923  16  16   CLC
01:E924  16  16   ADC #$0005
01:E927  16  16   STA $0008,X
01:E92A  16  16   TXA
01:E92B  16  16   LDY $1E
01:E92D  16  16   STA $003B,Y       ; Publish the second pointer and backlink.
01:E930  16  16   LDA $1E
01:E932  16  16   STA $0033,X
01:E935  16  16   SEP #$20          ; Return with A narrow and both indexes wide.
01:E937   8  16   RTS
```

### 01:E938

Small $05 removal.

```asm
; Source    M   X   Instruction       Interpretation
01:E938   8  16   SEP #$10
01:E93A   8   8   JSL $00DB5C       ; Clear the current header and status.
01:E93E   8   8   RTS
```

### 01:AF86

Anchored body combines side bytes.

```asm
; Source    M   X   Instruction       Interpretation
01:AF86   8   8   LDA $1E
01:AF88   8   8   CMP #$C0
01:AF8A   8   8   BNE $01:AF94
01:AF8C   8   8   LDA #$5D
01:AF8E   8   8   JSL $00851E       ; The ID $03 fields renew both bits on consecutive visits even after movement stops. At marker 3 there are 40 calls, against eight for each other marker.
01:AF92   8   8   STZ $1E
01:AF94   8   8   REP #$10
01:AF96   8  16   LDX $39
01:AF98   8  16   LDA $0001,X
01:AF9B   8  16   LDX $3B
01:AF9D   8  16   AND $0001,X
01:AFA0   8  16   SEP #$10
01:AFA2   8   8   CMP #$04          ; Increment +$3E when the bitwise AND of both side phases equals four.
01:AFA4   8   8   BNE $01:AFA8
01:AFA6   8   8   INC $3E           ; The two phase-four devices begin with 40 each. On the standard Intro path +$3E increments from zero to 40 on t140 through t179, before the side updates. Its nonzero test opens both countdowns on t140.
01:AFA8   8   8   REP #$10
01:AFAA   8  16   LDX $39
01:AFAC   8  16   LDA $0037,X
01:AFAF   8  16   LDX $3B
01:AFB1   8  16   AND $0037,X
01:AFB4   8  16   AND #$01
01:AFB6   8  16   BNE $01:AFCC      ; Keep both low flags only when both have bit zero set. A left/right pair of (0,1) is reduced to (0,0), even when the right flag signaled trail shortage.
01:AFB8   8  16   LDX $39
01:AFBA   8  16   LDA $0037,X
01:AFBD   8  16   AND #$FE
01:AFBF   8  16   STA $0037,X
01:AFC2   8  16   LDX $3B
01:AFC4   8  16   LDA $0037,X
01:AFC7   8  16   AND #$FE
01:AFC9   8  16   STA $0037,X       ; The single failed request at t138 with 17 free trail slots loses its stop bit here on t139. A second failure in the same pass would preserve both flags.
01:AFCC   8  16   LDX $39
01:AFCE   8  16   LDA $0001,X
01:AFD1   8  16   LDX $3B
01:AFD3   8  16   ORA $0001,X
01:AFD6   8  16   SEP #$10
01:AFD8   8   8   CMP #$08          ; Test the bitwise OR for exactly eight. Both (8,8) and (0,8) satisfy the expression. Reachability of mixed values is unproven.
01:AFDA   8   8   BNE $01:AFFB
01:AFDC   8   8   LDA #$08
01:AFDE   8   8   STA $01           ; Advance to phase eight and choose a departing vector.
01:AFE0   8   8   JSL $08CB42
01:AFE4   8   8   AND #$3C          ; With the prepared seeds 0, 4, ... 60 the low RNG result selects each of the 16 four-byte drift rows exactly once.
01:AFE6   8   8   TAX
01:AFE7   8   8   LDA $BB59,X
01:AFEA   8   8   STA $1A
01:AFEC   8   8   LDA $BB5A,X
01:AFEF   8   8   STA $1B
01:AFF1   8   8   LDA $BB5B,X
01:AFF4   8   8   STA $1C
01:AFF6   8   8   LDA $BB5C,X
01:AFF9   8   8   STA $1D
```

### 01:B01B

Reset decision before the spawner can see the final body phase.

```asm
; Source    M   X   Instruction       Interpretation
01:B01B   8   8   JSR $B0F8
01:B01E   8   8   BCC $01:B050
01:B020   8   8   STZ $3D
01:B022   8   8   LDA #$0C
01:B024   8   8   STA $01           ; Out of bounds selects $0C and clears the list cursor.
01:B026   8   8   INC $1F5D
01:B029   8   8   LDA $1B
01:B02B   8   8   ORA $1D
01:B02D   8   8   BNE $01:B050      ; Any nonzero high byte keeps the existing vector. Each positive subpixel component from 0 through 255 has a zero high byte. The tests distinguish 255 from 256 and from -1 in each component.
01:B02F   8   8   LDA #$02
01:B031   8   8   JSL $08C690
01:B035   8   8   JSL $08CB42
01:B039   8   8   AND #$3C
01:B03B   8   8   TAX
01:B03C   8   8   LDA $BB59,X
01:B03F   8   8   STA $1A
01:B041   8   8   LDA $BB5A,X
01:B044   8   8   STA $1B
01:B046   8   8   LDA $BB5B,X
01:B049   8   8   STA $1C
01:B04B   8   8   LDA $BB5C,X
01:B04E   8   8   STA $1D
01:B050   8   8   RTS
```

### 01:B0F8

Unsigned encounter-window comparisons.

```asm
; Source    M   X   Instruction       Interpretation
01:B0F8   8   8   REP #$20
01:B0FA  16   8   SEC
01:B0FB  16   8   LDA $33
01:B0FD  16   8   SBC $1E5D
01:B100  16   8   CLC
01:B101  16   8   ADC #$0080
01:B104  16   8   CMP #$0200
01:B107  16   8   BCS $01:B128      ; Compare the low word of anchor X minus camera X plus 128 with 512. Carry indicates exit.
01:B109  16   8   LDA $0B
01:B10B  16   8   ASL A
01:B10C  16   8   AND #$00FF
01:B10F  16   8   TAX
01:B110  16   8   LDA $BF09,X       ; Five documented subtypes use heights 528, 592, 656, 672 and 736.
01:B113  16   8   ASL A
01:B114  16   8   CLC
01:B115  16   8   ADC #$00E0
01:B118  16   8   STA $0000
01:B11B  16   8   SEC
01:B11C  16   8   LDA $35
01:B11E  16   8   SBC $09E0
01:B121  16   8   CLC
01:B122  16   8   ADC $BF09,X
01:B125  16   8   CMP $0000         ; Compare the low word of anchor Y minus player Y plus height with 224 plus twice the height.
01:B128  16   8   SEP #$20
01:B12A   8   8   RTS
```

### 01:AFFB

Continue after evaluating side flags.

```asm
; Source    M   X   Instruction       Interpretation
01:AFFB   8   8   JSL $08C673
01:AFFF   8   8   JMP $B01B         ; Check bounds whether departure was selected or not.
```

### 01:AD4E

A separate path can select $0A after the health check.

```asm
; Source    M   X   Instruction       Interpretation
01:AD4E   8   8   JSL $08D79A       ; After the phase update, test player weapons with A8, X8, DBR $06 and D at the body. An empty scan or a nonzero cooldown +$30 returns Z=1. The accepted type 1 overlaps here return Z=0.
01:AD52   8   8   BEQ $01:AD90
01:AD54   8   8   LDA #$0E
01:AD56   8   8   TRB $11           ; Clear bits one through three even on a surviving hit.
01:AD58   8   8   LDA $27
01:AD5A   8   8   AND #$7F
01:AD5C   8   8   BNE $01:AD90      ; Any nonzero masked health skips this sequence. With the test weapon HP six survives with one. HP five is lethal.
01:AD5E   8   8   JSL $08E0F0       ; Issue command $23 first. The ID $02 visual may consume the only free small slot.
01:AD62   8   8   LDY #$06
01:AD64   8   8   JSL $01B12B       ; A new subtype 6 reservation follows each LDY, including when the previous reservation failed.
01:AD68   8   8   LDY #$06
01:AD6A   8   8   JSL $01B12B
01:AD6E   8   8   LDY #$06
01:AD70   8   8   JSL $01B12B
01:AD74   8   8   LDA $01
01:AD76   8   8   CMP #$06
01:AD78   8   8   BEQ $01:AD86      ; An anchored body skips the last two helper calls. These are both subtype 7. The devices can request their own later bursts.
01:AD7A   8   8   LDY #$07
01:AD7C   8   8   JSL $01B12B
01:AD80   8   8   LDY #$07
01:AD82   8   8   JSL $01B12B
01:AD86   8   8   LDA #$02
01:AD88   8   8   JSL $08DFF5       ; Select row two at file 0x0330A6. The random draw precedes all debris velocity draws. Rolls 190..231 and 232..255 request health subtypes two and zero respectively in the field pool.
01:AD8C   8   8   LDA #$0A
01:AD8E   8   8   STA $01           ; Set phase $0A without incrementing $1F5E here. After a visit-298 hit both sides see the hidden body on the same scan. $1F5E remains one.
```

### 01:AD90

Body contact gate reads the pair.

```asm
; Source    M   X   Instruction       Interpretation
01:AD90   8   8   REP #$10
01:AD92   8  16   LDX $39
01:AD94   8  16   LDA $0000,X
01:AD97   8  16   LDX $3B
01:AD99   8  16   ORA $0000,X
01:AD9C   8  16   BEQ $01:ADF3      ; The OR need only be nonzero, but both records must still have ID $06. In the stale-record tests either header alone is sufficient while both ID bytes still equal six. The two ID comparisons are independent.
01:AD9E   8  16   LDX $39
01:ADA0   8  16   LDA $000A,X
01:ADA3   8  16   CMP #$06
01:ADA5   8  16   BNE $01:ADF3
01:ADA7   8  16   LDX $3B
01:ADA9   8  16   LDA $000A,X
01:ADAC   8  16   CMP #$06
01:ADAE   8  16   BNE $01:ADF3
01:ADB0   8  16   LDA $0A04         ; Test only the low two horizontal bits. A successful second overlap may also have set $80 or $C0.
01:ADB3   8  16   AND #$03
01:ADB5   8  16   BEQ $01:ADF3      ; At least one player contact bit is needed.
01:ADB7   8  16   LDA $09D9
01:ADBA   8  16   CMP #$02
01:ADBC   8  16   BNE $01:ADCD
01:ADBE   8  16   LDA $09DA
01:ADC1   8  16   CMP #$26
01:ADC3   8  16   BEQ $01:ADD6
01:ADC5   8  16   CMP #$28
01:ADC7   8  16   BEQ $01:ADD6
01:ADC9   8  16   CMP #$2A
01:ADCB   8  16   BEQ $01:ADD6      ; Player state $02 with substate $26, $28 or $2A can bypass the two-contact requirement. With the Intro player centered on visit 289 only the right contact arrives. Altering just these action bytes admits the ladder forms. States $02/$24, $02/$2C and $04/$26 stay out.
01:ADCD   8  16   LDA $0A04
01:ADD0   8  16   AND #$03
01:ADD2   8  16   CMP #$03
01:ADD4   8  16   BNE $01:ADF3      ; At visit 290 each center is 17 pixels away. Both one-unit overlap depths set their direction even with no resulting X motion.
01:ADD6   8  16   SEP #$20
01:ADD8   8  16   REP #$10
01:ADDA   8  16   LDX $39
01:ADDC   8  16   LDA $0037,X
01:ADDF   8  16   LDX $3B
01:ADE1   8  16   AND $0037,X
01:ADE4   8  16   SEP #$10
01:ADE6   8   8   AND #$01
01:ADE8   8   8   BNE $01:ADF3      ; Skip the final action if both side low flags are set. Visit 306 still admits damage with a one-sided stop. At 307 the two +$37 values are $81 and damage ceases.
01:ADEA   8   8   LDA #$32
01:ADEC   8   8   STA $09FE         ; Store 50 before reduction. The body armor bit in $1FD0 reduces working damage to 48 while the stored amount stays 50.
01:ADEF   8   8   JSL $08DBE4       ; Call direct player damage in A8/X8 after the final mask. The local +$8A immunity check used for ordinary terrain never runs here.
```

### 01:B051

Consume one terrain command per reset step.

```asm
; Source    M   X   Instruction       Interpretation
01:B051   8   8   REP #$30
01:B053  16  16   LDA $0B
01:B055  16  16   AND #$00FF
01:B058  16  16   ASL A
01:B059  16  16   TAX
01:B05A  16  16   LDA $3D
01:B05C  16  16   AND #$00FF
01:B05F  16  16   CLC
01:B060  16  16   ADC $BB99,X       ; Five $06BB99-relative word offsets lead to $06BBA3, $06BBF4, $06BC9A, $06BD63 and $06BE2C with 16, 33, 40, 40 and 40 commands.
01:B063  16  16   TAX
01:B064  16  16   SEP #$20
01:B066   8  16   LDA $BB99,X
01:B069   8  16   CMP #$FF
01:B06B   8  16   BEQ $01:B099      ; The leading $FF ends the list without consuming a record.
01:B06D   8  16   REP #$20
01:B06F  16  16   LDA $BB9A,X
01:B072  16  16   STA $002C
01:B075  16  16   LDA $BB9C,X
01:B078  16  16   STA $002E
01:B07B  16  16   SEP #$20
01:B07D   8  16   LDA $BB99,X
01:B080   8  16   SEP #$10
01:B082   8   8   JSL $2AA811       ; Call with a byte and two little-endian coordinate words, then add five to the cursor. The command directory at file 0x033B99 precedes 169 ordered records and five one-byte terminators. All 2,200 resulting map stores across the five resets agree with the archived group-order hashes.
01:B086   8   8   INC $3D
01:B088   8   8   INC $3D
01:B08A   8   8   INC $3D
01:B08C   8   8   INC $3D
01:B08E   8   8   INC $3D
01:B090   8   8   JSL $00D9AF
01:B094   8   8   JSL $08C673
01:B098   8   8   RTS
```

### 01:B099

End the reset list.

```asm
; Source    M   X   Instruction       Interpretation
01:B099   8  16   LDA #$0E
01:B09B   8  16   STA $01           ; Switch to phase $0E. The terminator changes phase without applying another drift step. Removal on the next visit still depends on $00:D813.
01:B09D   8  16   RTS
```

### 01:B1DE

The side initializes from its owner.

```asm
; Source    M   X   Instruction       Interpretation
01:B1DE   8   8   JSL $00DA22
01:B1E2   8   8   LDA #$01
01:B1E4   8   8   STA $27
01:B1E6   8   8   LDA #$02
01:B1E8   8   8   STA $26
01:B1EA   8   8   STZ $37
01:B1EC   8   8   STZ $38
01:B1EE   8   8   STZ $3A
01:B1F0   8   8   REP #$30
01:B1F2  16  16   LDX $33
01:B1F4  16  16   LDA $000B,X       ; Take four times the body subtype plus the side subtype, then mask the index to eight bits.
01:B1F7  16  16   ASL A
01:B1F8  16  16   ASL A
01:B1F9  16  16   CLC
01:B1FA  16  16   ADC $0B
01:B1FC  16  16   AND #$00FF
01:B1FF  16  16   TAY
01:B200  16  16   LDA $BF25,Y       ; At body parameter two the left endpoint has a +16 adjustment. At parameter four the right endpoint has a -32 adjustment. The five marker runs all use the unadjusted origin on the other sides.
01:B203  16  16   ADC $0005,X       ; Add the body X word to the offset. This ADC also uses carry from the earlier index addition.
01:B206  16  16   STA $3D
01:B208  16  16   SEP #$10
01:B20A  16   8   LDA #$BF13
01:B20D  16   8   STA $20
01:B20F  16   8   LDX $0B
01:B211  16   8   LDA $BF1D,X       ; Subtype zero or two indexes a word of outward speed.
01:B214  16   8   STA $1A
01:B216  16   8   SEP #$20
01:B218   8   8   LDA $11
01:B21A   8   8   CPX #$00
01:B21C   8   8   BEQ $01:B220
01:B21E   8   8   ORA #$40
01:B220   8   8   STA $11
01:B222   8   8   STZ $1C
01:B224   8   8   STZ $1D
01:B226   8   8   LDA #$04
01:B228   8   8   STA $12
01:B22A   8   8   LDA #$02
01:B22C   8   8   STA $16
```

### 01:B248

Check for the normal stop condition.

```asm
; Source    M   X   Instruction       Interpretation
01:B248   8   8   JSL $08CB5C
01:B24C   8   8   CMP #$3B          ; Result $3B skips directly to the wait setup.
01:B24E   8   8   BNE $01:B26B
01:B250   8   8   BRA $01:B254
```

### 01:B252

Small-slot shortage stops outward motion early.

```asm
; Source    M   X   Instruction       Interpretation
01:B252   8  16   INC $37           ; Increment +$37 on trail shortage. A starting zero becomes one. The body can clear this bit on its next anchored update. The failed timer is four. Both sides then take the same wait path as a collision. The retained intermediate is five on failure and one on each of the measured terrain stops.
```

### 01:B254

Enter the waiting state.

```asm
; Source    M   X   Instruction       Interpretation
01:B254   8   8   SEP #$30
01:B256   8   8   LDA #$04
01:B258   8   8   STA $01
01:B25A   8   8   LDA #$06
01:B25C   8   8   JSL $08C690
01:B260   8   8   LDA $02
01:B262   8   8   INC A
01:B263   8   8   STA $3B           ; Save the partial interval plus one.
01:B265   8   8   LDA #$28
01:B267   8   8   STA $02           ; Set a forty-update hold.
01:B269   8   8   BRA $01:B2CB
```

### 01:B26B

Count outward steps.

```asm
; Source    M   X   Instruction       Interpretation
01:B26B   8   8   SEP #$10
01:B26D   8   8   INC $02
01:B26F   8   8   LDA $02
01:B271   8   8   CMP #$04
01:B273   8   8   BNE $01:B2C7      ; Every fourth applicable step requests a small slot.
01:B275   8   8   JSL $00DA97
```

### 01:B279

Create a type $07 record when space allows.

```asm
; Source    M   X   Instruction       Interpretation
01:B279   8  16   BNE $01:B252      ; Slot shortage goes to the early stop, without increasing the child count.
01:B27B   8  16   INC $03
01:B27D   8  16   INC $0000,X
01:B280   8  16   LDA #$07
01:B282   8  16   STA $000A,X
01:B285   8  16   LDA $0B
01:B287   8  16   STA $000B,X
01:B28A   8  16   LDA $11
01:B28C   8  16   STA $0011,X
01:B28F   8  16   LDA $18
01:B291   8  16   STA $0018,X
01:B294   8  16   LDA $03
01:B296   8  16   STA $0003,X       ; The new record receives the incremented ordinal.
```

### 01:B2D0

Wait until the pair is ready.

```asm
; Source    M   X   Instruction       Interpretation
01:B2D0   8   8   REP #$10
01:B2D2   8  16   LDX $33
01:B2D4   8  16   LDA $003E,X
01:B2D7   8  16   SEP #$10
01:B2D9   8   8   BEQ $01:B301      ; The body readiness byte must be nonzero before decrementing the hold.
01:B2DB   8   8   DEC $02
01:B2DD   8   8   BNE $01:B301
01:B2DF   8   8   LDA #$06
01:B2E1   8   8   STA $01           ; Switch to phase six and select the slower inward vector.
01:B2E3   8   8   LDA #$07
01:B2E5   8   8   JSL $08C690
01:B2E9   8   8   LDA $0B
01:B2EB   8   8   TAX
01:B2EC   8   8   LDA $BF21,X
01:B2EF   8   8   STA $1A
01:B2F1   8   8   LDA $BF22,X
01:B2F4   8   8   STA $1B
01:B2F6   8   8   LDA $3B
01:B2F8   8   8   ASL A
01:B2F9   8   8   ASL A
01:B2FA   8   8   STA $02
01:B2FC   8   8   INC $02           ; The initial return interval is four times the saved partial count plus one. This yields a 21-visit initial wait on allocation failure against five on the standard return.
01:B2FE   8   8   JSR $B39B         ; Invoke the field helper. The tail can enter with either index width.
01:B301   8   8   JSL $08C673
01:B305   8   8   RTS
```

### 01:B326

Process one inward step.

```asm
; Source    M   X   Instruction       Interpretation
01:B326   8   8   LDA $03
01:B328   8   8   BEQ $01:B33F      ; Zero outstanding records selects phase eight without another displacement.
01:B32A   8   8   DEC $02
01:B32C   8   8   LDA $02
01:B32E   8   8   BNE $01:B336
01:B330   8   8   DEC $03           ; When an interval expires, consume one record and reset the interval to sixteen.
01:B332   8   8   LDA #$10
01:B334   8   8   STA $02
01:B336   8   8   JSL $00D9AF       ; Even the last consuming step integrates motion.
01:B33A   8   8   JSL $08C673
01:B33E   8   8   RTS
```

### 01:B33F

Finish the return.

```asm
; Source    M   X   Instruction       Interpretation
01:B33F   8   8   LDA #$06
01:B341   8   8   JSL $08C690
01:B345   8   8   LDA #$08
01:B347   8   8   STA $01           ; The body combines this $08 phase with its peer.
01:B349   8   8   RTS
```

### 01:B34A

A finished side observes departure.

```asm
; Source    M   X   Instruction       Interpretation
01:B34A   8   8   REP #$10
01:B34C   8  16   LDX $33
01:B34E   8  16   LDA $0001,X
01:B351   8  16   SEP #$20
01:B353   8  16   CMP #$08
01:B355   8  16   BNE $01:B35C      ; Only owner phase $08 selects side phase $0C.
01:B357   8  16   LDA #$0C
01:B359   8  16   STA $01
01:B35B   8  16   RTS
```

### 01:B35C

Wait for owner departure.

```asm
; Source    M   X   Instruction       Interpretation
01:B35C   8  16   JSL $08C673       ; Keep phase eight.
01:B360   8  16   RTS
```

### 01:B361

Phase $0A flag transfer.

```asm
; Source    M   X   Instruction       Interpretation
01:B361   8   8   LDA $37
01:B363   8   8   AND #$80
01:B365   8   8   BEQ $01:B36B
01:B367   8   8   LDA #$01
01:B369   8   8   TSB $37           ; Propagate bit seven to bit zero when set.
01:B36B   8   8   JSL $08C673
01:B36F   8   8   RTS
```

### 01:B22E

Prime the outward cadence.

```asm
; Source    M   X   Instruction       Interpretation
01:B22E   8   8   LDA #$05
01:B230   8   8   JSL $08C690
01:B234   8   8   REP #$20
01:B236  16   8   LDA $05
01:B238  16   8   STA $35
01:B23A  16   8   LDA $08
01:B23C  16   8   STZ $29
01:B23E  16   8   STZ $2A
01:B240  16   8   SEP #$20
01:B242   8   8   LDA #$03
01:B244   8   8   STA $02           ; Start at three. The first unobstructed outward update requests a trail slot.
01:B246   8   8   STZ $03           ; Begin with zero accepted trails.
```

### 01:B299

Attach the small trail to its side.

```asm
; Source    M   X   Instruction       Interpretation
01:B299   8  16   REP #$20
01:B29B  16  16   TDC
01:B29C  16  16   STA $001E,X       ; The trail links directly to the side that created it.
01:B29F  16  16   STZ $0004,X       ; Clear both fractions with overlapping word stores and replace the integer positions.
01:B2A2  16  16   LDA $0B
01:B2A4  16  16   AND #$00FF
01:B2A7  16  16   TAY
01:B2A8  16  16   LDA $BF39,Y       ; Subtype zero adds eight pixels and subtype two subtracts six.
01:B2AB  16  16   CLC
01:B2AC  16  16   ADC $05
01:B2AE  16  16   STA $0005,X
01:B2B1  16  16   STZ $0007,X
01:B2B4  16  16   LDA $08
01:B2B6  16  16   STA $0008,X
01:B2B9  16  16   LDA $1A
01:B2BB  16  16   STA $001A,X       ; Copy the movement words and reset the side interval.
01:B2BE  16  16   LDA $1C
01:B2C0  16  16   STA $001C,X
01:B2C3  16  16   SEP #$20
01:B2C5   8  16   STZ $02
```

### 01:B2C7

Move one outward step.

```asm
; Source    M   X   Instruction       Interpretation
01:B2C7   8   8   JSL $00D9AF       ; The ordinary no-spawn path and successful trail creation both advance here.
```

### 01:B2CB

Outward tail.

```asm
; Source    M   X   Instruction       Interpretation
01:B2CB   8   8   JSL $08C673       ; Stopping skips the displacement. This common tail accepts either index width.
01:B2CF   8   8   RTS
```

### 01:B306

Return flag and clock test.

```asm
; Source    M   X   Instruction       Interpretation
01:B306   8   8   LDA $37
01:B308   8   8   AND #$01
01:B30A   8   8   BNE $01:B326      ; Bit zero bypasses the frame-based notification. Motion continues at $01B326.
01:B30C   8   8   LDA $09CC
01:B30F   8   8   AND #$0F
01:B311   8   8   BNE $01:B326
01:B313   8   8   LDA $1FAD
01:B316   8   8   BNE $01:B320
01:B318   8   8   LDA #$71
01:B31A   8   8   JSL $00851E
01:B31E   8   8   BRA $01:B326
```

### 01:B320

Alternate notification.

```asm
; Source    M   X   Instruction       Interpretation
01:B320   8   8   LDA #$72
01:B322   8   8   JSL $00851E       ; Rejoin the same inward step.
```

### 01:B370

Phase $0C can stay alive.

```asm
; Source    M   X   Instruction       Interpretation
01:B370   8   8   LDA $37
01:B372   8   8   AND #$80
01:B374   8   8   BEQ $01:B37A
01:B376   8   8   LDA #$01
01:B378   8   8   TSB $37
01:B37A   8   8   REP #$10
01:B37C   8  16   LDX $33
01:B37E   8  16   LDA $000A,X
01:B381   8  16   CMP #$04
01:B383   8  16   BNE $01:B394      ; Retain the side only while its owner has ID four and remains active.
01:B385   8  16   LDA $0000,X
01:B388   8  16   BEQ $01:B394
01:B38A   8  16   LDA $0001,X
01:B38D   8  16   CMP #$0C
01:B38F   8  16   BEQ $01:B394      ; Owner reset phase $0C forces release.
01:B391   8  16   SEP #$10
01:B393   8   8   RTS
```

### 01:B394

Remove the side.

```asm
; Source    M   X   Instruction       Interpretation
01:B394   8  16   SEP #$10
01:B396   8   8   JSL $00DB5C       ; Clear the header without releasing an independent occupancy byte.
01:B39A   8   8   RTS
```

### 01:B39B

Start the independent field records.

```asm
; Source    M   X   Instruction       Interpretation
01:B39B   8   8   LDA $0B
01:B39D   8   8   LSR A
01:B39E   8   8   STA $0000
01:B3A1   8   8   REP #$10
01:B3A3   8  16   LDA #$00
01:B3A5   8  16   XBA
01:B3A6   8  16   LDX $33
01:B3A8   8  16   LDA $000B,X
01:B3AB   8  16   ASL A
01:B3AC   8  16   CLC
01:B3AD   8  16   ADC $0000
01:B3B0   8  16   REP #$20
01:B3B2  16  16   ASL A
01:B3B3  16  16   TAX
01:B3B4  16  16   LDY $BF3D,X       ; Load a relative word at $06BF3D indexed by twice the sum of double the body subtype and half the side subtype. The table starts at file 0x033F3D. The five marker replays cover ten distinct word indices and all 45 six-byte entries. Y stays 16-bit while A changes width.
01:B3B7  16  16   SEP #$20
01:B3B9   8  16   LDA $BF3D,Y
01:B3BC   8  16   STA $3C           ; The first list byte initializes the record count.
01:B3BE   8  16   INY
01:B3BF   8  16   LDA $37
01:B3C1   8  16   BNE $01:B41C      ; The current whole flag controls creation. A previously cleared shortage bit no longer blocks the loop.
01:B3C3   8  16   JSL $00DA7D
01:B3C7   8  16   INC $0000,X       ; The normal path increments the header immediately after the allocator. No failure test is visible here. If X=$1818 on failure the first small record receives this INC. The six attempts still decrement +$3C six times across the two Intro sides.
01:B3CA   8  16   LDA #$03
01:B3CC   8  16   STA $000A,X       ; This type $03 uses a different pool from the small $03 follower.
01:B3CF   8  16   LDA $7F8202
01:B3D3   8  16   STA $0018,X
01:B3D6   8  16   LDA $BF3D,Y       ; From Y immediately after the count, read subtype at displacement 0 and attributes at 1 as bytes, then signed X and Y offsets at 2 and 4 as words.
01:B3D9   8  16   STA $000B,X
01:B3DC   8  16   INY
01:B3DD   8  16   LDA $BF3D,Y
01:B3E0   8  16   ORA $7F8302
01:B3E4   8  16   STA $0011,X
01:B3E7   8  16   INY
01:B3E8   8  16   REP #$21
01:B3EA  16  16   LDA $BF3D,Y
01:B3ED  16  16   ADC $05
01:B3EF  16  16   STA $0005,X
01:B3F2  16  16   INY
01:B3F3  16  16   INY
01:B3F4  16  16   LDA $BF3D,Y
01:B3F7  16  16   CLC
01:B3F8  16  16   ADC $08
01:B3FA  16  16   STA $0008,X
01:B3FD  16  16   INY
01:B3FE  16  16   INY
01:B3FF  16  16   TDC
01:B400  16  16   STA $001E,X       ; Store the side address, followed by the separate body address at +$29.
01:B403  16  16   LDA $33
01:B405  16  16   STA $0029,X       ; With only five field slots available the final owner write is $0D18 into $1841..42, across the Y high byte and ID of the second small record.
01:B408  16  16   JSR $B41D
01:B40B  16  16   LDA $1A
01:B40D  16  16   STA $001A,X
```

### 00:F6FE

Small $07 entry.

```asm
; Source    M   X   Instruction       Interpretation
00:F6FE   8   8   JSL $01E940       ; Invoke the trail handler with D still pointing at the trail.
00:F702   8   8   RTS
```

### 01:B410

Consume the field count.

```asm
; Source    M   X   Instruction       Interpretation
01:B410  16  16   LDA #$0001
01:B413  16  16   STA $001C,X
01:B416  16  16   SEP #$20
01:B418   8  16   DEC $3C           ; An initially positive count allocates one record per iteration. None of the ten observed lists start at zero.
01:B41A   8  16   BNE $01:B3C3
01:B41C   8  16   RTS
```

### 01:B41D

Round field X down on the right side.

```asm
; Source    M   X   Instruction       Interpretation
01:B41D  16  16   PHP
01:B41E  16  16   REP #$20
01:B420  16  16   LDA $0B
01:B422  16  16   AND #$00FF
01:B425  16  16   BEQ $01:B432      ; For side subtype zero branch to upward rounding instead.
01:B427  16  16   LDA $0005,X
01:B42A  16  16   AND #$FFF0        ; Mask the low nibble for the right side.
01:B42D  16  16   STA $0005,X
01:B430  16  16   PLP
```

### 01:B431

Return after right alignment.

```asm
; Source    M   X   Instruction       Interpretation
01:B431  16  16   RTS               ; Caller status has been restored.
```

### 01:B432

Round field X up on the left side.

```asm
; Source    M   X   Instruction       Interpretation
01:B432  16  16   LDA $0005,X
01:B435  16  16   AND #$000F
01:B438  16  16   BEQ $01:B447      ; Already aligned positions skip the adjustment.
01:B43A  16  16   LDA $0005,X
01:B43D  16  16   CLC
01:B43E  16  16   ADC #$0010        ; Otherwise add sixteen and mask to the grid.
01:B441  16  16   AND #$FFF0
01:B444  16  16   STA $0005,X
```

### 00:DA7D

Search the sixteen field slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8  16   REP #$30
00:DA7F  16  16   LDX #$1518
00:DA82  16  16   LDA $0000,X       ; Test the header at stride $30 from $1518 up to exclusive $1818.
00:DA85  16  16   BEQ $00:DAFF
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818
00:DA90  16  16   BCC $00:DA82
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01
00:DA96   8  16   RTL
```

### 01:E940

The small $07 trail tracks its own ordinal.

```asm
; Source    M   X   Instruction       Interpretation
01:E940   8   8   LDX $01
01:E942   8   8   JSR ($E977,X)
01:E945   8   8   LDA $00
01:E947   8   8   BEQ $01:E971
01:E949   8   8   REP #$10
01:E94B   8  16   LDX $1E           ; Read the owning side through the trail backlink.
01:E94D   8  16   LDA $0000,X
01:E950   8  16   BEQ $01:E971
01:E952   8  16   LDA $003A,X
01:E955   8  16   CMP $03           ; Compare the side dismantling counter to the stored child ordinal.
01:E957   8  16   BNE $01:E96B
01:E959   8  16   SEP #$10
01:E95B   8   8   LDA #$23
01:E95D   8   8   JSL $00851E       ; During the visit-221 exit this request is reached twice per visit on offsets 3 through 26. The visit-299 exit reduces the interval to offsets 1 through 4.
01:E961   8   8   LDA #$0C
01:E963   8   8   JSL $08C690
```

### 01:E990

Small $07 first state and follow test.

```asm
; Source    M   X   Instruction       Interpretation
01:E990   8   8   LDA #$04
01:E992   8   8   STA $12
01:E994   8   8   LDA #$02
01:E996   8   8   STA $16
01:E998   8   8   LDA #$08
01:E99A   8   8   JSL $08C690
01:E99E   8   8   LDA #$02
01:E9A0   8   8   STA $01           ; Start at phase two and inspect the owner in the same call.
01:E9A2   8   8   LDA $05
01:E9A4   8   8   REP #$10
01:E9A6   8  16   LDX $1E
01:E9A8   8  16   LDA $0038,X
01:E9AB   8  16   BNE $01:E9CC
01:E9AD   8  16   LDA $0001,X
01:E9B0   8  16   CMP #$04
01:E9B2   8  16   BEQ $01:E9BB
01:E9B4   8  16   LDA $0003,X
01:E9B7   8  16   CMP $03           ; Compare the live child count to this ordinal unless the side has reached its wait.
01:E9B9   8  16   BEQ $01:E9C2
```

### 01:B447

Left alignment exit.

```asm
; Source    M   X   Instruction       Interpretation
01:B447  16  16   PLP               ; Restore caller flags.
```

### 01:B448

Return after left alignment.

```asm
; Source    M   X   Instruction       Interpretation
01:B448  16  16   RTS               ; Return to the field loop.
```

### 01:E967

Trail tail.

```asm
; Source    M   X   Instruction       Interpretation
01:E967   8   8   LDA #$0A
01:E969   8   8   STA $01           ; Matching the dismantling ordinal selects phase $0A.
01:E96B   8   8   SEP #$10          ; The unequal ordinal branch arrives with X16 and the fallthrough arrives with X8. Both continue to the same submitter in byte index mode.
01:E96D   8   8   JML $00D859
```

### 01:E971

Trail or owner inactive.

```asm
; Source    M   X   Instruction       Interpretation
01:E971   8  16   SEP #$10
01:E973   8   8   JML $00DB5C       ; Both failures clear this trail.
```

### 01:E9BB

Trail wait.

```asm
; Source    M   X   Instruction       Interpretation
01:E9BB   8  16   SEP #$10
01:E9BD   8   8   LDA #$04
01:E9BF   8   8   STA $01           ; Advance to phase four.
01:E9C1   8   8   RTS
```

### 01:E9C2

Trail displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:E9C2   8  16   SEP #$10
01:E9C4   8   8   JSL $00D9AF       ; Only the matching current child advances on this path.
01:E9C8   8   8   JSL $08C673
01:E9CC   8   8   SEP #$10
01:E9CE   8   8   RTS
```

### 00:CEE4

Select the enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE4   8   8   LDA $1F27
00:CEE7   8   8   BEQ $00:CEEE      ; Zero selects the ordinary pass.
00:CEE9   8   8   JSR $D1E3
00:CEEC   8   8   BRA $00:CEF1
```

### 00:CEEE

Normal enemy pass precedes the small pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEEE   8   8   JSR $D1C1         ; The body can reach $06 here, before the separate small-object pass executes.
00:CEF1   8   8   LDA $1F35
00:CEF4   8   8   BEQ $00:CF10      ; When zero continue at $00CF10.
```

### 00:CF10

Later select the small-slot pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF10   8   8   LDA #$80
00:CF12   8   8   STA $1F2E
00:CF15   8   8   LDX $1F2B
00:CF18   8   8   BNE $00:CF1E
00:CF1A   8   8   JSL $08C314
00:CF1E   8   8   STZ $1F2E
00:CF21   8   8   LDX $1F2B
00:CF24   8   8   BNE $00:CF2F
00:CF26   8   8   JSR $DDDC
00:CF29   8   8   JSR $D228
00:CF2C   8   8   JSR $DEDC
00:CF2F   8   8   LDX $1F29
00:CF32   8   8   BEQ $00:CF39      ; Zero selects the ordinary small-slot call.
00:CF34   8   8   JSR $D02D
00:CF37   8   8   BRA $00:CF3C
```

### 00:CF39

Dispatch the small records.

```asm
; Source    M   X   Instruction       Interpretation
00:CF39   8   8   JSR $D008         ; A newly created pair of enemies must await a later enemy pass.
```

### 00:D1C1

Visit enemy slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18
00:D1C6  16   8   TCD               ; Set D to the current slot. Each iteration then narrows the registers.
00:D1C7  16   8   SEP #$30
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0
00:D1CD   8   8   JSR $D211         ; Invoke the snapshot and dispatch helper only for active slots.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; The next slot is $40 bytes later.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Snapshot enemy coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Copy both integer words before dispatch.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E
```

### 01:B194

Begin dismantling a side.

```asm
; Source    M   X   Instruction       Interpretation
01:B194   8   8   INC $38           ; The first owner rejection can arrive with wide X. This entry uses no index operand. For a camera exit at 221 the two counters continue for nine visits after the owner slot is freed. At 299 the first reset pass reaches the near-target branch and shortens the delay. After a lethal phase-six hit at visit 193, both sides reach their explosion 35 visits later. At 298 the delay falls to three visits.
01:B196   8   8   LDA #$0A
01:B198   8   8   STA $01
01:B19A   8   8   LDA $38
01:B19C   8   8   AND #$03
01:B19E   8   8   BNE $01:B1BA      ; The first increment gives one, bypassing the ordinal comparison until a multiple of four.
```

### 01:B1A0

Advance the dismantling ordinal every fourth update.

```asm
; Source    M   X   Instruction       Interpretation
01:B1A0   8   8   LDA $3A
01:B1A2   8   8   CMP $03           ; Compare before incrementing. Equality triggers teardown of the side itself.
01:B1A4   8   8   BNE $01:B1B8
01:B1A6   8   8   LDA #$80
01:B1A8   8   8   TSB $38
01:B1AA   8   8   JSL $08E0F0
01:B1AE   8   8   LDY #$07          ; On this path phase $0A has run with byte indexes. The earlier wide-X first step cannot reach this load.
01:B1B0   8   8   JSL $01B12B
01:B1B4   8   8   LDA #$0C
01:B1B6   8   8   STA $01
01:B1B8   8   8   INC $3A           ; Advance the ordinal on both paths.
```

### 01:B1BA

Side tail tests the current body phase.

```asm
; Source    M   X   Instruction       Interpretation
01:B1BA   8   8   REP #$10
01:B1BC   8  16   LDX $33
01:B1BE   8  16   LDA $0001,X
01:B1C1   8  16   SEP #$10
01:B1C3   8   8   CMP #$06
01:B1C5   8   8   BEQ $01:B1CB      ; The common tail accepts body phases six and ten.
01:B1C7   8   8   CMP #$0A
01:B1C9   8   8   BNE $01:B1CF
01:B1CB   8   8   JML $00D859
```

### 01:B1CF

Side return.

```asm
; Source    M   X   Instruction       Interpretation
01:B1CF   8   8   RTL               ; Exit without the tail.
```

### 01:B12B

Request a small fragment slot.

```asm
; Source    M   X   Instruction       Interpretation
01:B12B   8   8   PHP
01:B12C   8   8   SEP #$30
01:B12E   8   8   JSL $00DA97       ; Save status and invoke the small allocator.
```

### 01:B132

Publish the fragment on success.

```asm
; Source    M   X   Instruction       Interpretation
01:B132   8  16   BNE $01:B156      ; Failure skips every fragment store. The failed allocation leaves X16 and A8, with Z clear. The successful writer reaches PLP with X16 and A16.
01:B134   8  16   INC $0000,X
01:B137   8  16   LDA #$2B
01:B139   8  16   STA $000A,X
01:B13C   8  16   LDA $11
01:B13E   8  16   STA $0011,X
01:B141   8  16   TYA
01:B142   8  16   ORA #$80
01:B144   8  16   STA $000B,X       ; Type $2B receives the requested subtype with bit seven set.
01:B147   8  16   REP #$20
01:B149  16  16   STZ $000C,X
01:B14C  16  16   LDA $05
01:B14E  16  16   STA $0005,X       ; The fragment receives the integer body coordinates. Velocity waits for the small-object scan at $00:D008.
01:B151  16  16   LDA $08
01:B153  16  16   STA $0008,X
01:B156  16  16   PLP               ; Restore entry status on success and failure. The two observed incoming accumulator widths decode the same PLP. Each returns to this body with A8 and X8.
```

### 01:B157

Fragment helper return.

```asm
; Source    M   X   Instruction       Interpretation
01:B157   8   8   RTL               ; Return to the body or side.
```

### 01:E983

Trail breaking phase.

```asm
; Source    M   X   Instruction       Interpretation
01:E983   8   8   JSL $08C673
01:E987   8   8   LDA $0F
01:E989   8   8   BPL $01:E98F      ; Keep the record until bit seven of the event byte becomes set.
01:E98B   8   8   JSL $00DB5C
01:E98F   8   8   RTS
```

### 01:E9CF

Watch the side return.

```asm
; Source    M   X   Instruction       Interpretation
01:E9CF   8   8   REP #$10
01:E9D1   8  16   LDX $1E
01:E9D3   8  16   LDA $0001,X
01:E9D6   8  16   CMP #$06
01:E9D8   8  16   SEP #$10
01:E9DA   8   8   BNE $01:E9E6      ; Only side phase six moves this trail from waiting to the return queue.
01:E9DC   8   8   LDA #$09
01:E9DE   8   8   JSL $08C690
01:E9E2   8   8   LDA #$06
01:E9E4   8   8   STA $01
01:E9E6   8   8   JSL $08C673
01:E9EA   8   8   RTS
```

### 01:E9EB

Wait for the matching trail ordinal.

```asm
; Source    M   X   Instruction       Interpretation
01:E9EB   8   8   REP #$10
01:E9ED   8  16   LDX $1E
01:E9EF   8  16   LDA $0003,X
01:E9F2   8  16   CMP $03
01:E9F4   8  16   SEP #$10
01:E9F6   8   8   BNE $01:EA08      ; Only a count matching this ordinal selects movement.
01:E9F8   8   8   LDX $0B
01:E9FA   8   8   LDA $E7D5,X       ; Read signed 8.8 speed from $06E7D5, +128 for left and -128 for right.
01:E9FD   8   8   STA $1A
01:E9FF   8   8   LDA $E7D6,X
01:EA02   8   8   STA $1B
01:EA04   8   8   LDA #$08
01:EA06   8   8   STA $01
01:EA08   8   8   JSL $08C673
01:EA0C   8   8   RTS
```

### 01:EA0D

Advance the selected trail.

```asm
; Source    M   X   Instruction       Interpretation
01:EA0D   8   8   REP #$10
01:EA0F   8  16   LDX $1E
01:EA11   8  16   LDA $0003,X
01:EA14   8  16   CMP $03
01:EA16   8  16   BNE $01:EA28      ; Release when the live count differs.
01:EA18   8  16   LDA $0038,X
01:EA1B   8  16   SEP #$10
01:EA1D   8   8   BNE $01:EA27      ; A nonzero dismantling timer suppresses displacement.
01:EA1F   8   8   JSL $00D9AF
01:EA23   8   8   JSL $08C673
01:EA27   8   8   RTS
```

### 01:EA28

Release a consumed trail.

```asm
; Source    M   X   Instruction       Interpretation
01:EA28   8  16   SEP #$10
01:EA2A   8   8   JSL $00DB5C       ; Clear the slot header.
01:EA2E   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X2-Slidame.md`
- `docs/enemies/native/slidame-encounter-source.json`
- `XSharp.Enemies.X2/Enemies/Functional/Slidame.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SlidameSideDevice.cs`
- `XSharp.Tests/X2SlidameReviewTests.cs`
- `XSharp.Tests/SlidameControlTests.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `tools/parity/test_x2_slidame_pressure.py`
- `tools/parity/native_slidame_pressure.py`
- `tools/parity/test_x2_slidame_exit.py`
- `tools/parity/native_slidame_exit.py`
- `XSharp.Tests/SlidameExitMapsTests.cs`
- `MegaEDXCore/MegaEDX/Mmx2SlidameExitMaps.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SlidameTerrain.cs`
- `tools/parity/test_x2_slidame_defeat.py`
- `tools/parity/native_slidame_defeat.py`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/X2EnemyDebris.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `tools/parity/native_notes/x2-service-08d865.json`
- `tools/parity/native_notes/x2-shared-08e07f.json`
- `tools/parity/native_notes/x2-shared-01d205.json`
- `tools/parity/test_x2_slidame_contact.py`
- `XSharp.Tests/Fixtures/X2/slidame-field-contact.csv`
- `tools/bizhawk/MMX2_Slidame_Capture.lua`
- `XSharp.Tests/SlidameFieldContactTests.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SlidameFieldContact.cs`

## Open questions

- test_x2_slidame_pressure.py starts at the actual type 3 ID $04 events with the original foreground and fixed player position (X-64,Y-32). t0 is proximity acceptance. The CPU schedule takes the field and enemy passes followed by the small-object scan. It drains presentation cursors and supplies the low logic counter. Player movement, camera following, damage and hardware scheduling are outside this experiment. The complementary test_x2_slidame_exit.py covers motion, interrupted release and terrain reset. It holds the unspawned player at (X-73,Y) and moves camera X from X-128 to X-385.
- The five regular schedules and five Intro exit branches agree on 1,049 visits with matching clocks in native_slidame_exit.py. The comparisons include phase, body and side positions, side and field counts, movement and closure requests and the cumulative terrain digest. An intentionally late dispatcher in the managed test initializes its clock one visit before gate 221, reads 1 instead of 16 and suppresses the two movement requests without changing geometry. Neither clock is inferred from a full stage load.
- The unmodified Intro and stage 09 positions for variants 0 through 4 reach phase six on visits 105, 154, 175, 175 and 212. Both sides first move on the following visit, stop on material $3B at arrival+34 and launch at arrival+74. The left and right trail generations are 9/9 in all five rooms. Field counts are 3/3, 4/4, 5/5, 5/5 and 5/6. The tests compare Y indices, effective read addresses, attributes, slot order, grid rounding, velocities and both owner pointers for all 45 fields.
- The existing forced-position Intro trace records activation at 1877, arrival at 1982 and 105 moves. Both sides start at phase zero on 1982 at (6512,415) and (6542,415), enter phase two on 1983, wait on 2016, return on 2056 and finish on 2195. The six field slots match the 3/3 lists. No new live run was performed.
- With 17 free trail slots beyond the two attachments, only the right request fails at t138. The body clears bit zero at t139. Both devices start their wait with 40, then launch six fields on t179. With only one slot the right fails at t106, the left at t110. Both failures clear on the following body visits and six fields launch on t150. Simultaneous failures with zero or 16 slots leave both flags set and suppress the fields.
- native_slidame_pressure.py measures the same six availability budgets in the real managed controllers on a translated Intro fixture with original slot limits. SlidameSideDevice keeps allocationStopped independently from FieldStopped. The one-slot case yields zero managed fields and the 17-slot case yields three. With 0, 16, 18 or 38 free slots the counts agree. The managed sides are already initialized on t105, one pass earlier, and first move on t106 in both runs.
- The CPU rejects a duplicate owner without clearing $1F5E. One free attachment slot causes a 0 to 1 to 0 rollback of its header before the body relinquishes the claim. Slidame.cs creates the devices directly and has no equivalent pair of attachment records. An artificial +24 X displacement yields a late direction change and snaps to the original absolute anchor on t107. All five placed actors instead share X with their anchor. Slidame.cs uses a relative distance and vertical motion.
- The side and field constructors use the end cursor even when the respective allocator returns failure. The tests stop before dispatching the affected adjacent pool. ReleaseFields in SlidameSideDevice.cs stops on an exhausted field pool. The constrained cases model occupied headers only. No ordinary stage replay establishes these shortages or the consequences of the subsequent dispatch.
- No stage-wide initialization of the shared byte is assumed. The selected paths do not resolve all field behavior or ownership after slot reuse.
- test_x2_slidame_defeat.py starts from the Intro event with player (6455,688), camera (6400,560), clock 51 on admission and no other active enemies. After the field scan it supplies an active ID one shot in $10D8, descriptor $06:A153, and body +$0E=$81. At visit 22 the post-motion Y is 630. X offsets ±22 from 6528 are accepted and ±23 rejected. Cooldown one blocks the same centered shot. A hit at 193 or 298 uses the anchored Y=410. These are constructed overlaps, independent of player input.
- The field scan precedes the body. The visual and then the three or five ID $2B allocations precede the pickup request. With seed 188 and zero to six free small slots beyond the attachments, the body always issues one command, draws once to reach 702 and spawns one small health item at (6528,630) in $1518. Only slots after the visual receive fragments. Filling every field header suppresses the item while preserving that draw. $01:F0C5 and $01:F0D2 draw twice per admitted fragment during the subsequent small scan.
- The archived rising and anchored fragment batches begin at frames 1899 and 2071. Supplying their seeds 27942 and 8800 immediately before the small scan reproduces every velocity, integer origin and intermediate state. The later pair at 2106, with its own archived seed of 22685, follows 64 trail requests and uses no further body roll. These fragment inputs do not establish the RNG before damage.
- native_slidame_defeat.py instead sets the inputs before damage. Seed 27942 yields no pickup but the first signed X/up vector changes from (-256,1408) on CPU to (256,1024) in the managed fixture. Seed 8800 yields one ID $02 subtype two at $1638 and (512,1408), versus no item and (384,512). Slidame.OnBreak hides the owner and returns false, skipping Enemy.OnBroke and DropItems through Sprite.Break. One extra draw before the managed Hurt aligns every fragment and both final seeds. It still omits the second pickup. Managed damage is direct. Neither host contact geometry nor the global RNG schedule is established here.
- test_x2_slidame_contact.py uses the Intro field scan with a stationary standing descriptor at (6528,551) on each separate probe. The archived crush at frame 2178 aligns by centers (6514,6542) with visit 296. The two fields leave X=6527 and $0A04=$83, and HP 16 reaches zero. Centered probes before 290 and after 306 through 310 have no request. The 17 consecutive admissions are independent states, not one player surviving 17 hits. The ladder probes prepare action bytes without climbing.
- A nonzero $0A62 does not block this call. At HP 16 or 32, with or without body armor, the request becomes $8C. At the artificial exact limits 50 or 48 it does the same. One point above each limit yields $8E. $08:9611 installs action $0C or $0E respectively and consumes the request. At HP 60 the remaining ten and twelve agree with the direct subtraction in Slidame.ApplyCrush. No normal 60 HP state is assumed. Its AdvanceEncounter requires both side objects alive. Whether either inactive-header case with two retained IDs can occur in gameplay remains open.
- All 33 existing source-span hashes match the pinned image. The seven bytes immediately before the dispatch table at $01AE16 could clear the stage claim and jump to the body-release service. No covered edge reaches $01AE0F, so the fragment is excluded from the executable paths above.
