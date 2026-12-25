# X1 — Camera lock placement aliases and edge requests

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The 165 placements and 165 physical directory words form different sets. Stage $01 subtypes $02 and $03 each appear twice. Stage $0B subtypes $0F and $10 have no placed event and share the final rectangle with stage $0C subtype zero. Placed rows reach all 163 distinct rectangles. Counts of placements with one, two, three and four selectors are 124, 39, 1 and 1 respectively. Every hit sets a two-pixel convergence step before applying its selectors. Only stage $0B subtype $09 has non-camera destinations. Only two distinct region pairs overlap within a stage, both in stage $03. Subtypes $04 and $0D intersect by 16 by 96 pixels. Subtypes $12 and $17 intersect by 32 by 63. Both pairs request different edges. All 165 packaged rectangles and requested world edges match the source as multisets within each stage after adding 256 or 224 to the respective maxima.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1E5E | 2 | Requested camera minimum X. Selected by 31 placements. The exporter adds the corresponding viewport dimension to a maximum. | `81:F708`, `80:E1CB` |
| Low WRAM | $1E60 | 2 | Requested camera maximum X. Selected by 30 placements. The exporter adds the corresponding viewport dimension to a maximum. | `81:F708`, `80:E20B` |
| Low WRAM | $1E68 | 2 | Requested camera minimum Y. Selected by 59 placements. The exporter adds the corresponding viewport dimension to a maximum. | `81:F708`, `80:E24B` |
| Low WRAM | $1E6E | 2 | Requested camera maximum Y. Selected by 87 placements. The exporter adds the corresponding viewport dimension to a maximum. | `81:F708`, `80:E28E` |
| Type 2 event at D | +$00 | 1 | Occupancy. One is active on the ordinary scan. The restricted scan requires bit 7. | `80:DDA0`, `80:D3B9`, `80:D3DA`, `82:839A` |
| Type 2 event at D | +$01 | 1 | Phase zero resolves the pointer and phase two reuses it. Allocation tests this alongside activity. | `82:830C`, `81:F69B`, `81:F6AA`, `82:839A` |
| Type 2 event at D | +$04 | 2 | Cached rectangle address. Its high byte aliases the old low placement X byte. | `80:DD96`, `81:F6CA`, `81:F6CE`, `81:F723` |
| Type 2 event at D | +$06 | 2 | Upper camera band limit. Initially scroll X plus 320, then scroll Y plus 320 on the vertical path. | `80:DD9D`, `81:F721`, `81:F744` |
| Type 2 event at D | +$08 | 2 | Placement Y is replaced by the low bound for each tested axis, scroll minus 64. | `80:DD7E`, `80:DD84`, `81:F71B`, `81:F73E` |
| Type 2 event at D | +$0A | 1 | ID used as a doubled index into the 35-word directory. | `80:DD8A`, `80:D3BD`, `80:D3DE` |
| Type 2 event at D | +$0B | 1 | Zero-based index into the stage list. This byte survives initialization. | `80:DD90`, `81:F6AE`, `81:F6B0` |
| Type 2 event at D | +$0C | 2 | Bank $7E link. A zero address suppresses the claim clear. | `80:DDA7`, `82:838B`, `82:838D`, `82:8394` |
| Low WRAM | $1F18 | 1 | Nonzero selects the restricted type 2 sweep. | `80:D2A0`, `80:D2A3` |
| Low WRAM | $1F19 | 1 | Nonzero bypasses the camera services in this loop. | `80:D285`, `80:D288` |
| Low WRAM | $1F7A | 1 | Stage number. The low byte is doubled for the first lookup. | `81:F6B7`, `81:F6BA`, `81:F6BD` |
| Low WRAM | $0000 | 2 | Absolute scratch holding twice the subtype independently of D. | `81:F6B4`, `81:F6C3` |
| ROM bank $86 | $E4E2 | 26 | Thirteen stage pointers. The following 330 bytes at $E4FC hold 165 region pointers, ending before the first rectangle at $E646. | `81:F6BF`, `81:F6C7` |
| Rectangle at DBR:X | +$00 | 2 | Right, exclusive for the player test. Units are integer world pixels. | `81:F6D3`, `81:F725` |
| Rectangle at DBR:X | +$02 | 2 | Left, inclusive for the player test. Units are integer world pixels. | `81:F6D8`, `81:F730` |
| Rectangle at DBR:X | +$04 | 2 | Bottom, exclusive for the player test. Units are integer world pixels. | `81:F6E0`, `81:F746` |
| Rectangle at DBR:X | +$06 | 2 | Top, inclusive for the player test. Units are integer world pixels. | `81:F6E5`, `81:F751` |
| Rectangle at DBR:X | +$08 onward | 1 | One-based selector stream ending with a zero byte. The 163 distinct rectangles are contiguous through $86:ECCF inclusive. | `81:F6F2`, `81:F6F5`, `81:F70C` |
| ROM bank $86 | $ECD0 | 280 | The 70 referenced selectors range from $01 through $46. Each record contains a destination word followed by its value. No local bound is enforced. | `81:F6FC`, `81:F701`, `81:F705`, `81:F708` |
| Low WRAM | $1E52 | 2 | Convergence step in pixels. Every lock hit writes two before applying its selectors. The same word feeds four camera calculations through D+$0A. | `81:F6ED`, `80:DDF8`, `80:E1D8`, `80:E218`, `80:E258`, `80:E29B` |
| Low WRAM | $00C0 | 2 | Stage $0B subtype $09 selector $3E writes $1517. The exporter recognizes this pair of video settings as the fortress blend hook. | `81:F701`, `81:F705`, `81:F708` |
| Low WRAM | $00C9 | 2 | Selector $3F writes $7F02 before the same program requests minimum X 1536 and maximum Y 768. | `81:F701`, `81:F705`, `81:F708` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5F7` | `9B F6 81` | encoded | `81:F69B` | `80:F5F6` | Type 2 ID $00 enters the lock controller in bank $81. |
| `81:F6A4` | `A8 F6` | `81` | `81:F6A8` | `81:F69D` | Phase zero resolves the address and applies the player test on the same visit. |
| `81:F6A6` | `CC F6` | `81` | `81:F6CC` | `81:F69D` | Phase two reuses the cached pointer. |
| `81:F6A1` | `12 F7` | `81` | `81:F712` | `81:F6A0` | Check camera retention after the phase call. |
| `81:F75E` | `87 83 82` | encoded | `82:8387` | `81:F75D` | The shared release path accepts a 16-bit placement link in bank $7E. |
| `80:D28B` | `F1 DD` | `80` | `80:DDF1` | `80:D28A` | Foreground camera update before the event sweep. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Restricted type 2 processing. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Ordinary type 2 processing. |
| `80:F5B0` | `F6 F5` | `80` | `80:F5F6` | `80:D3C1` | ID zero. The restricted pass reads the same word at $80:D3E2. |
| `80:DD67` | `AC 82 82` | encoded | `82:82AC` | `80:DD66` | Search for a vacant record in the selected pool. |
| `82:82B5` | `07 83` | `82` | `82:8307` | `82:82AE` | Select the 16-record event pool. |
| `80:DE13` | `CB E1` | `80` | `80:E1CB` | `80:DE12` | Advance the effective bounds using the step at camera D+$0A. |
| `86:E4E2` | `FC E4` | `86` | `86:E4FC` | `81:F6BF` | Stage $00. Physical pointer count 4. Matching placement count 4. |
| `86:E4E4` | `04 E5` | `86` | `86:E504` | `81:F6BF` | Stage $01. Physical pointer count 8. Matching placement count 10. |
| `86:E4E6` | `14 E5` | `86` | `86:E514` | `81:F6BF` | Stage $02. Physical pointer count 11. Matching placement count 11. |
| `86:E4E8` | `2A E5` | `86` | `86:E52A` | `81:F6BF` | Stage $03. Physical pointer count 25. Matching placement count 25. |
| `86:E4EA` | `5C E5` | `86` | `86:E55C` | `81:F6BF` | Stage $04. Physical pointer count 12. Matching placement count 12. |
| `86:E4EC` | `74 E5` | `86` | `86:E574` | `81:F6BF` | Stage $05. Physical pointer count 11. Matching placement count 11. |
| `86:E4EE` | `8A E5` | `86` | `86:E58A` | `81:F6BF` | Stage $06. Physical pointer count 17. Matching placement count 17. |
| `86:E4F0` | `AC E5` | `86` | `86:E5AC` | `81:F6BF` | Stage $07. Physical pointer count 14. Matching placement count 14. |
| `86:E4F2` | `C8 E5` | `86` | `86:E5C8` | `81:F6BF` | Stage $08. Physical pointer count 18. Matching placement count 18. |
| `86:E4F4` | `EC E5` | `86` | `86:E5EC` | `81:F6BF` | Stage $09. Physical pointer count 15. Matching placement count 15. |
| `86:E4F6` | `0A E6` | `86` | `86:E60A` | `81:F6BF` | Stage $0A. Physical pointer count 12. Matching placement count 12. |
| `86:E4F8` | `22 E6` | `86` | `86:E622` | `81:F6BF` | Stage $0B. Physical pointer count 17. Matching placement count 15. |
| `86:E4FA` | `44 E6` | `86` | `86:E644` | `81:F6BF` | Stage $0C. Physical pointer count 1. Matching placement count 1. |
| `86:E4FC` | `46 E6` | `86` | `86:E646` | `81:F6C7` | Stage $00 region $00. X [2496, 2559), Y [256, 400). Source $85:8402. Ordered selectors $01 ($1E6E = $0100). |
| `86:E4FE` | `50 E6` | `86` | `86:E650` | `81:F6C7` | Stage $00 region $01. X [2560, 2623), Y [256, 400). Source $85:840A. Ordered selectors $02 ($1E6E = $0200). |
| `86:E500` | `5A E6` | `86` | `86:E65A` | `81:F6C7` | Stage $00 region $02. X [3360, 3423), Y [256, 400). Source $85:8451. Ordered selectors $02 ($1E6E = $0200). |
| `86:E502` | `64 E6` | `86` | `86:E664` | `81:F6C7` | Stage $00 region $03. X [3424, 3487), Y [256, 400). Source $85:8461. Ordered selectors $01 ($1E6E = $0100). |
| `86:E504` | `6E E6` | `86` | `86:E66E` | `81:F6C7` | Stage $01 region $00. X [1344, 1407), Y [288, 416). Source $85:85F1. Ordered selectors $03 ($1E6E = $011F). |
| `86:E506` | `78 E6` | `86` | `86:E678` | `81:F6C7` | Stage $01 region $01. X [1408, 1471), Y [288, 416). Source $85:85F9. Ordered selectors $04 ($1E6E = $021F). |
| `86:E508` | `82 E6` | `86` | `86:E682` | `81:F6C7` | Stage $01 region $02. X [5376, 5600), Y [672, 719). Source $85:86E5, $85:86F4. Ordered selectors $04 ($1E6E = $021F). |
| `86:E50A` | `8C E6` | `86` | `86:E68C` | `81:F6C7` | Stage $01 region $03. X [5376, 5600), Y [720, 783). Source $85:86EC, $85:86FB. Ordered selectors $05 ($1E6E = $041F). |
| `86:E50C` | `96 E6` | `86` | `86:E696` | `81:F6C7` | Stage $01 region $04. X [6784, 6847), Y [416, 672). Source $85:875B. Ordered selectors $04 ($1E6E = $021F), $07 ($1E68 = $011F). |
| `86:E50E` | `A1 E6` | `86` | `86:E6A1` | `81:F6C7` | Stage $01 region $05. X [6848, 6912), Y [416, 672). Source $85:8763. Ordered selectors $02 ($1E6E = $0200), $06 ($1E68 = $0200). |
| `86:E510` | `AC E6` | `86` | `86:E6AC` | `81:F6C7` | Stage $01 region $06. X [6240, 6304), Y [1168, 1216). Source $85:8733. Ordered selectors $08 ($1E60 = $1800). |
| `86:E512` | `B6 E6` | `86` | `86:E6B6` | `81:F6C7` | Stage $01 region $07. X [6176, 6239), Y [1168, 1216). Source $85:872B. Ordered selectors $09 ($1E60 = $1B00). |
| `86:E514` | `C0 E6` | `86` | `86:E6C0` | `81:F6C7` | Stage $02 region $00. X [1184, 1247), Y [416, 608). Source $85:8812. Ordered selectors $02 ($1E6E = $0200), $06 ($1E68 = $0200). |
| `86:E516` | `CB E6` | `86` | `86:E6CB` | `81:F6C7` | Stage $02 region $01. X [1248, 1311), Y [416, 608). Source $85:8822. Ordered selectors $24 ($1E6E = $0210), $0C ($1E68 = $0100). |
| `86:E518` | `D6 E6` | `86` | `86:E6D6` | `81:F6C7` | Stage $02 region $02. X [1344, 1392), Y [640, 703). Source $85:882A. Ordered selectors $24 ($1E6E = $0210). |
| `86:E51A` | `E0 E6` | `86` | `86:E6E0` | `81:F6C7` | Stage $02 region $03. X [84, 1392), Y [704, 767). Source $85:8831. Ordered selectors $0A ($1E6E = $0300). |
| `86:E51C` | `EA E6` | `86` | `86:E6EA` | `81:F6C7` | Stage $02 region $04. X [1408, 1471), Y [608, 736). Source $85:8840. Ordered selectors $0C ($1E68 = $0100). |
| `86:E51E` | `F4 E6` | `86` | `86:E6F4` | `81:F6C7` | Stage $02 region $05. X [1472, 1535), Y [608, 736). Source $85:8865. Ordered selectors $06 ($1E68 = $0200). |
| `86:E520` | `FE E6` | `86` | `86:E6FE` | `81:F6C7` | Stage $02 region $06. X [3872, 3967), Y [400, 656). Source $85:88E4. Ordered selectors $06 ($1E68 = $0200). |
| `86:E522` | `08 E7` | `86` | `86:E708` | `81:F6C7` | Stage $02 region $07. X [3968, 4031), Y [400, 656). Source $85:88EC. Ordered selectors $0C ($1E68 = $0100). |
| `86:E524` | `12 E7` | `86` | `86:E712` | `81:F6C7` | Stage $02 region $08. X [4608, 4671), Y [128, 352). Source $85:891C. Ordered selectors $24 ($1E6E = $0210). |
| `86:E526` | `1C E7` | `86` | `86:E71C` | `81:F6C7` | Stage $02 region $09. X [4672, 4735), Y [128, 352). Source $85:8924. Ordered selectors $32 ($1E6E = $0110). |
| `86:E528` | `26 E7` | `86` | `86:E726` | `81:F6C7` | Stage $02 region $0A. X [7696, 7760), Y [384, 432). Source $85:89EB. Ordered selectors $01 ($1E6E = $0100). |
| `86:E52A` | `30 E7` | `86` | `86:E730` | `81:F6C7` | Stage $03 region $00. X [736, 799), Y [512, 640). Source $85:8A69. Ordered selectors $0C ($1E68 = $0100). |
| `86:E52C` | `3A E7` | `86` | `86:E73A` | `81:F6C7` | Stage $03 region $01. X [800, 863), Y [512, 640). Source $85:8A78. Ordered selectors $06 ($1E68 = $0200). |
| `86:E52E` | `44 E7` | `86` | `86:E744` | `81:F6C7` | Stage $03 region $02. X [2464, 2527), Y [512, 672). Source $85:8B50. Ordered selectors $02 ($1E6E = $0200). |
| `86:E530` | `4E E7` | `86` | `86:E74E` | `81:F6C7` | Stage $03 region $03. X [2528, 2592), Y [512, 672). Source $85:8B67. Ordered selectors $0A ($1E6E = $0300). |
| `86:E532` | `58 E7` | `86` | `86:E758` | `81:F6C7` | Stage $03 region $04. X [2784, 2847), Y [800, 896). Source $85:8BBA. Ordered selectors $06 ($1E68 = $0200). |
| `86:E534` | `62 E7` | `86` | `86:E762` | `81:F6C7` | Stage $03 region $05. X [2848, 2911), Y [800, 896). Source $85:8BD0. Ordered selectors $0B ($1E68 = $0300). |
| `86:E536` | `6C E7` | `86` | `86:E76C` | `81:F6C7` | Stage $03 region $06. X [4128, 4191), Y [800, 944). Source $85:8CBB. Ordered selectors $0A ($1E6E = $0300). |
| `86:E538` | `76 E7` | `86` | `86:E776` | `81:F6C7` | Stage $03 region $07. X [4192, 4255), Y [800, 944). Source $85:8CC3. Ordered selectors $0D ($1E6E = $0400). |
| `86:E53A` | `80 E7` | `86` | `86:E780` | `81:F6C7` | Stage $03 region $08. X [4512, 4575), Y [1040, 1168). Source $85:8D10. Ordered selectors $0B ($1E68 = $0300). |
| `86:E53C` | `8A E7` | `86` | `86:E78A` | `81:F6C7` | Stage $03 region $09. X [4576, 4639), Y [1040, 1168). Source $85:8D20. Ordered selectors $0E ($1E68 = $0400). |
| `86:E53E` | `94 E7` | `86` | `86:E794` | `81:F6C7` | Stage $03 region $0A. X [6176, 6240), Y [1024, 1184). Source $85:8DFA. Ordered selectors $13 ($1E6E = $0500). |
| `86:E540` | `9E E7` | `86` | `86:E79E` | `81:F6C7` | Stage $03 region $0B. X [448, 512), Y [2384, 2496). Source $85:8A42. Ordered selectors $10 ($1E60 = $1200). |
| `86:E542` | `A8 E7` | `86` | `86:E7A8` | `81:F6C7` | Stage $03 region $0C. X [2672, 2735), Y [800, 896). Source $85:8B9B. Ordered selectors $12 ($1E5E = $0A00). |
| `86:E544` | `B2 E7` | `86` | `86:E7B2` | `81:F6C7` | Stage $03 region $0D. X [2736, 2800), Y [800, 896). Source $85:8BAA. Ordered selectors $11 ($1E5E = $0000). |
| `86:E546` | `BC E7` | `86` | `86:E7BC` | `81:F6C7` | Stage $03 region $0E. X [6112, 6175), Y [1024, 1184). Source $85:8DEB. Ordered selectors $0D ($1E6E = $0400). |
| `86:E548` | `C6 E7` | `86` | `86:E7C6` | `81:F6C7` | Stage $03 region $0F. X [6240, 6303), Y [1296, 1440). Source $85:8E0A. Ordered selectors $0E ($1E68 = $0400). |
| `86:E54A` | `D0 E7` | `86` | `86:E7D0` | `81:F6C7` | Stage $03 region $10. X [6304, 6368), Y [1296, 1440). Source $85:8E1A. Ordered selectors $14 ($1E68 = $0500). |
| `86:E54C` | `DA E7` | `86` | `86:E7DA` | `81:F6C7` | Stage $03 region $11. X [7936, 7999), Y [1280, 1376). Source $85:8E97. Ordered selectors $13 ($1E6E = $0500). |
| `86:E54E` | `E4 E7` | `86` | `86:E7E4` | `81:F6C7` | Stage $03 region $12. X [8000, 8064), Y [1280, 1376). Source $85:8EA7. Ordered selectors $0F ($1E6E = $1F00). |
| `86:E550` | `EE E7` | `86` | `86:E7EE` | `81:F6C7` | Stage $03 region $13. X [272, 480), Y [2336, 2384). Source $85:8A23. Ordered selectors $15 ($1E6E = $0900), $16 ($1E68 = $0900), $17 ($1E60 = $0100). |
| `86:E552` | `FA E7` | `86` | `86:E7FA` | `81:F6C7` | Stage $03 region $14. X [3904, 3967), Y [2320, 2480). Source $85:8C78. Ordered selectors $15 ($1E6E = $0900). |
| `86:E554` | `04 E8` | `86` | `86:E804` | `81:F6C7` | Stage $03 region $15. X [3968, 4031), Y [2320, 2480). Source $85:8C8F. Ordered selectors $18 ($1E6E = $0A00). |
| `86:E556` | `0E E8` | `86` | `86:E80E` | `81:F6C7` | Stage $03 region $16. X [4896, 4960), Y [2624, 2688). Source $85:8D5D. Ordered selectors $19 ($1E68 = $0A00). |
| `86:E558` | `18 E8` | `86` | `86:E818` | `81:F6C7` | Stage $03 region $17. X [8032, 8096), Y [1312, 1375). Source $85:8EAF. Ordered selectors $11 ($1E5E = $0000). |
| `86:E55A` | `22 E8` | `86` | `86:E822` | `81:F6C7` | Stage $03 region $18. X [8032, 8096), Y [1376, 1440). Source $85:8EB6. Ordered selectors $1A ($1E5E = $1F00). |
| `86:E55C` | `2C E8` | `86` | `86:E82C` | `81:F6C7` | Stage $04 region $00. X [2048, 2079), Y [528, 672). Source $85:8F0F. Ordered selectors $04 ($1E6E = $021F). |
| `86:E55E` | `36 E8` | `86` | `86:E836` | `81:F6C7` | Stage $04 region $01. X [2080, 2111), Y [528, 672). Source $85:8F17. Ordered selectors $1B ($1E6E = $031F). |
| `86:E560` | `40 E8` | `86` | `86:E840` | `81:F6C7` | Stage $04 region $02. X [4000, 4031), Y [544, 672). Source $85:901B. Ordered selectors $06 ($1E68 = $0200). |
| `86:E562` | `4A E8` | `86` | `86:E84A` | `81:F6C7` | Stage $04 region $03. X [4032, 4063), Y [544, 672). Source $85:902A. Ordered selectors $0C ($1E68 = $0100). |
| `86:E564` | `54 E8` | `86` | `86:E854` | `81:F6C7` | Stage $04 region $04. X [4160, 4223), Y [384, 416). Source $85:9041. Ordered selectors $1B ($1E6E = $031F). |
| `86:E566` | `5E E8` | `86` | `86:E85E` | `81:F6C7` | Stage $04 region $05. X [4224, 4256), Y [256, 384). Source $85:9050. Ordered selectors $03 ($1E6E = $011F). |
| `86:E568` | `68 E8` | `86` | `86:E868` | `81:F6C7` | Stage $04 region $06. X [5472, 5503), Y [272, 416). Source $85:90A6. Ordered selectors $03 ($1E6E = $011F). |
| `86:E56A` | `72 E8` | `86` | `86:E872` | `81:F6C7` | Stage $04 region $07. X [5504, 5568), Y [416, 448). Source $85:90AE. Ordered selectors $04 ($1E6E = $021F). |
| `86:E56C` | `7C E8` | `86` | `86:E87C` | `81:F6C7` | Stage $04 region $08. X [5504, 5599), Y [624, 655). Source $85:90BC. Ordered selectors $0C ($1E68 = $0100). |
| `86:E56E` | `86 E8` | `86` | `86:E886` | `81:F6C7` | Stage $04 region $09. X [5504, 5599), Y [656, 688). Source $85:90C3. Ordered selectors $06 ($1E68 = $0200). |
| `86:E570` | `90 E8` | `86` | `86:E890` | `81:F6C7` | Stage $04 region $0A. X [7392, 7423), Y [624, 672). Source $85:9172. Ordered selectors $02 ($1E6E = $0200). |
| `86:E572` | `9A E8` | `86` | `86:E89A` | `81:F6C7` | Stage $04 region $0B. X [7360, 7391), Y [624, 672). Source $85:9163. Ordered selectors $04 ($1E6E = $021F). |
| `86:E574` | `A4 E8` | `86` | `86:E8A4` | `81:F6C7` | Stage $05 region $00. X [672, 736), Y [768, 960). Source $85:9230. Ordered selectors $1B ($1E6E = $031F). |
| `86:E576` | `AE E8` | `86` | `86:E8AE` | `81:F6C7` | Stage $05 region $01. X [608, 671), Y [768, 960). Source $85:9212. Ordered selectors $1E ($1E6E = $0600). |
| `86:E578` | `B8 E8` | `86` | `86:E8B8` | `81:F6C7` | Stage $05 region $02. X [96, 224), Y [1664, 1696). Source $85:91C6. Ordered selectors $1F ($1E68 = $0000). |
| `86:E57A` | `C2 E8` | `86` | `86:E8C2` | `81:F6C7` | Stage $05 region $03. X [4480, 4511), Y [80, 336). Source $85:9436. Ordered selectors $1B ($1E6E = $031F). |
| `86:E57C` | `CC E8` | `86` | `86:E8CC` | `81:F6C7` | Stage $05 region $04. X [4512, 4544), Y [80, 336). Source $85:943E. Ordered selectors $03 ($1E6E = $011F). |
| `86:E57E` | `D6 E8` | `86` | `86:E8D6` | `81:F6C7` | Stage $05 region $05. X [3808, 3839), Y [512, 576). Source $85:93C1. Ordered selectors $23 ($1E60 = $1900). |
| `86:E580` | `E0 E8` | `86` | `86:E8E0` | `81:F6C7` | Stage $05 region $06. X [3840, 3872), Y [512, 576). Source $85:93D0. Ordered selectors $22 ($1E60 = $0F00). |
| `86:E582` | `EA E8` | `86` | `86:E8EA` | `81:F6C7` | Stage $05 region $07. X [800, 831), Y [1088, 1152). Source $85:9263. Ordered selectors $23 ($1E60 = $1900). |
| `86:E584` | `F4 E8` | `86` | `86:E8F4` | `81:F6C7` | Stage $05 region $08. X [832, 863), Y [1088, 1152). Source $85:9279. Ordered selectors $46 ($1E60 = $0300). |
| `86:E586` | `FE E8` | `86` | `86:E8FE` | `81:F6C7` | Stage $05 region $09. X [3744, 3775), Y [528, 576). Source $85:93A3. Ordered selectors $1B ($1E6E = $031F). |
| `86:E588` | `08 E9` | `86` | `86:E908` | `81:F6C7` | Stage $05 region $0A. X [3776, 3808), Y [528, 576). Source $85:93B9. Ordered selectors $02 ($1E6E = $0200). |
| `86:E58A` | `12 E9` | `86` | `86:E912` | `81:F6C7` | Stage $06 region $00. X [96, 192), Y [880, 944). Source $85:94DC. Ordered selectors $06 ($1E68 = $0200). |
| `86:E58C` | `1C E9` | `86` | `86:E91C` | `81:F6C7` | Stage $06 region $01. X [1440, 1471), Y [528, 624). Source $85:957D. Ordered selectors $0A ($1E6E = $0300). |
| `86:E58E` | `26 E9` | `86` | `86:E926` | `81:F6C7` | Stage $06 region $02. X [1472, 1503), Y [528, 624). Source $85:9585. Ordered selectors $02 ($1E6E = $0200). |
| `86:E590` | `30 E9` | `86` | `86:E930` | `81:F6C7` | Stage $06 region $03. X [2944, 2975), Y [528, 704). Source $85:95FB. Ordered selectors $02 ($1E6E = $0200), $11 ($1E5E = $0000). |
| `86:E592` | `3B E9` | `86` | `86:E93B` | `81:F6C7` | Stage $06 region $04. X [2976, 3007), Y [528, 704). Source $85:9603. Ordered selectors $0A ($1E6E = $0300), $33 ($1E5E = $0B00). |
| `86:E594` | `46 E9` | `86` | `86:E946` | `81:F6C7` | Stage $06 region $05. X [2896, 2928), Y [800, 880). Source $85:95EC. Ordered selectors $34 ($1E60 = $0B00), $06 ($1E68 = $0200). |
| `86:E596` | `51 E9` | `86` | `86:E951` | `81:F6C7` | Stage $06 region $06. X [2848, 2895), Y [880, 912). Source $85:95E4. Ordered selectors $1C ($1E60 = $1500), $0B ($1E68 = $0300). |
| `86:E598` | `5C E9` | `86` | `86:E95C` | `81:F6C7` | Stage $06 region $07. X [3904, 3935), Y [800, 896). Source $85:9641. Ordered selectors $0A ($1E6E = $0300). |
| `86:E59A` | `66 E9` | `86` | `86:E966` | `81:F6C7` | Stage $06 region $08. X [3936, 3967), Y [800, 896). Source $85:9650. Ordered selectors $0D ($1E6E = $0400). |
| `86:E59C` | `70 E9` | `86` | `86:E970` | `81:F6C7` | Stage $06 region $09. X [5536, 5600), Y [976, 1007). Source $85:9702. Ordered selectors $33 ($1E5E = $0B00). |
| `86:E59E` | `7A E9` | `86` | `86:E97A` | `81:F6C7` | Stage $06 region $0A. X [5536, 5600), Y [1008, 1040). Source $85:9709. Ordered selectors $35 ($1E5E = $1500). |
| `86:E5A0` | `84 E9` | `86` | `86:E984` | `81:F6C7` | Stage $06 region $0B. X [5440, 5488), Y [1072, 1103). Source $85:96EC. Ordered selectors $1C ($1E60 = $1500), $0B ($1E68 = $0300). |
| `86:E5A2` | `8F E9` | `86` | `86:E98F` | `81:F6C7` | Stage $06 region $0C. X [5440, 5488), Y [1104, 1136). Source $85:96F3. Ordered selectors $36 ($1E60 = $1700), $0E ($1E68 = $0400). |
| `86:E5A4` | `9A E9` | `86` | `86:E99A` | `81:F6C7` | Stage $06 region $0D. X [6016, 6047), Y [1056, 1200). Source $85:9737. Ordered selectors $35 ($1E5E = $1500), $0E ($1E68 = $0400). |
| `86:E5A6` | `A5 E9` | `86` | `86:E9A5` | `81:F6C7` | Stage $06 region $0E. X [6048, 6080), Y [1056, 1200). Source $85:9746. Ordered selectors $37 ($1E5E = $1700), $0B ($1E68 = $0300). |
| `86:E5A8` | `B0 E9` | `86` | `86:E9B0` | `81:F6C7` | Stage $06 region $0F. X [5984, 6032), Y [928, 960). Source $85:972F. Ordered selectors $36 ($1E60 = $1700), $0D ($1E6E = $0400). |
| `86:E5AA` | `BB E9` | `86` | `86:E9BB` | `81:F6C7` | Stage $06 region $10. X [5984, 6032), Y [896, 927). Source $85:9728. Ordered selectors $09 ($1E60 = $1B00), $0A ($1E6E = $0300). |
| `86:E5AC` | `C6 E9` | `86` | `86:E9C6` | `81:F6C7` | Stage $07 region $00. X [96, 160), Y [6032, 6064). Source $85:97E4. Ordered selectors $25 ($1E68 = $1400). |
| `86:E5AE` | `D0 E9` | `86` | `86:E9D0` | `81:F6C7` | Stage $07 region $01. X [64, 95), Y [5152, 5216). Source $85:97BF. Ordered selectors $27 ($1E60 = $0000), $29 ($1E6E = $1700). |
| `86:E5B0` | `DB E9` | `86` | `86:E9DB` | `81:F6C7` | Stage $07 region $02. X [96, 128), Y [5152, 5216). Source $85:97D5. Ordered selectors $26 ($1E60 = $0400), $28 ($1E6E = $1400). |
| `86:E5B2` | `E6 E9` | `86` | `86:E9E6` | `81:F6C7` | Stage $07 region $03. X [1152, 1183), Y [5152, 5312). Source $85:9882. Ordered selectors $11 ($1E5E = $0000), $25 ($1E68 = $1400). |
| `86:E5B4` | `F1 E9` | `86` | `86:E9F1` | `81:F6C7` | Stage $07 region $04. X [1184, 1216), Y [5152, 5312). Source $85:9891. Ordered selectors $2A ($1E5E = $0400), $2B ($1E68 = $1100). |
| `86:E5B6` | `FC E9` | `86` | `86:E9FC` | `81:F6C7` | Stage $07 region $05. X [1120, 1151), Y [4384, 4448). Source $85:986C. Ordered selectors $26 ($1E60 = $0400), $28 ($1E6E = $1400). |
| `86:E5B8` | `07 EA` | `86` | `86:EA07` | `81:F6C7` | Stage $07 region $06. X [1152, 1183), Y [4384, 4448). Source $85:987B. Ordered selectors $2C ($1E60 = $0500), $2D ($1E6E = $1100). |
| `86:E5BA` | `12 EA` | `86` | `86:EA12` | `81:F6C7` | Stage $07 region $07. X [1536, 1696), Y [2688, 2752). Source $85:9997. Ordered selectors $1F ($1E68 = $0000), $2E ($1E5E = $0600). |
| `86:E5BC` | `1D EA` | `86` | `86:EA1D` | `81:F6C7` | Stage $07 region $08. X [1568, 1792), Y [1696, 1727). Source $85:99BD. Ordered selectors $2F ($1E5E = $0500). |
| `86:E5BE` | `27 EA` | `86` | `86:EA27` | `81:F6C7` | Stage $07 region $09. X [1568, 1792), Y [1728, 1759). Source $85:99C4. Ordered selectors $2E ($1E5E = $0600). |
| `86:E5C0` | `31 EA` | `86` | `86:EA31` | `81:F6C7` | Stage $07 region $0A. X [1392, 1424), Y [656, 800). Source $85:9900. Ordered selectors $30 ($1E60 = $0600). |
| `86:E5C2` | `3B EA` | `86` | `86:EA3B` | `81:F6C7` | Stage $07 region $0B. X [1360, 1391), Y [656, 800). Source $85:98E3. Ordered selectors $2C ($1E60 = $0500). |
| `86:E5C4` | `45 EA` | `86` | `86:EA45` | `81:F6C7` | Stage $07 region $0C. X [1376, 1407), Y [32, 112). Source $85:98CE. Ordered selectors $18 ($1E6E = $0A00). |
| `86:E5C6` | `4F EA` | `86` | `86:EA4F` | `81:F6C7` | Stage $07 region $0D. X [1408, 1440), Y [32, 112). Source $85:98F2. Ordered selectors $31 ($1E6E = $0000). |
| `86:E5C8` | `59 EA` | `86` | `86:EA59` | `81:F6C7` | Stage $08 region $00. X [1536, 1567), Y [1024, 1152). Source $85:9A77. Ordered selectors $0D ($1E6E = $0400). |
| `86:E5CA` | `63 EA` | `86` | `86:EA63` | `81:F6C7` | Stage $08 region $01. X [1568, 1599), Y [1024, 1152). Source $85:9A7F. Ordered selectors $13 ($1E6E = $0500). |
| `86:E5CC` | `6D EA` | `86` | `86:EA6D` | `81:F6C7` | Stage $08 region $02. X [2656, 2687), Y [1120, 1264). Source $85:9B31. Ordered selectors $06 ($1E68 = $0200), $20 ($1E5E = $0900). |
| `86:E5CE` | `78 EA` | `86` | `86:EA78` | `81:F6C7` | Stage $08 region $03. X [2688, 2719), Y [1120, 1264). Source $85:9B47. Ordered selectors $0E ($1E68 = $0400), $11 ($1E5E = $0000). |
| `86:E5D0` | `83 EA` | `86` | `86:EA83` | `81:F6C7` | Stage $08 region $04. X [2336, 2384), Y [736, 767). Source $85:9ACF. Ordered selectors $1D ($1E60 = $1C00). |
| `86:E5D2` | `8D EA` | `86` | `86:EA8D` | `81:F6C7` | Stage $08 region $05. X [2336, 2384), Y [768, 799). Source $85:9AD6. Ordered selectors $21 ($1E60 = $0A00). |
| `86:E5D4` | `97 EA` | `86` | `86:EA97` | `81:F6C7` | Stage $08 region $06. X [2608, 2639), Y [544, 688). Source $85:9B1B. Ordered selectors $13 ($1E6E = $0500). |
| `86:E5D6` | `A1 EA` | `86` | `86:EAA1` | `81:F6C7` | Stage $08 region $07. X [2640, 2671), Y [544, 688). Source $85:9B2A. Ordered selectors $02 ($1E6E = $0200). |
| `86:E5D8` | `AB EA` | `86` | `86:EAAB` | `81:F6C7` | Stage $08 region $08. X [3360, 3391), Y [512, 672). Source $85:9B7E. Ordered selectors $02 ($1E6E = $0200). |
| `86:E5DA` | `B5 EA` | `86` | `86:EAB5` | `81:F6C7` | Stage $08 region $09. X [3392, 3423), Y [512, 672). Source $85:9B8D. Ordered selectors $0A ($1E6E = $0300). |
| `86:E5DC` | `BF EA` | `86` | `86:EABF` | `81:F6C7` | Stage $08 region $0A. X [4000, 4031), Y [816, 928). Source $85:9BBD. Ordered selectors $06 ($1E68 = $0200). |
| `86:E5DE` | `C9 EA` | `86` | `86:EAC9` | `81:F6C7` | Stage $08 region $0B. X [4032, 4063), Y [816, 928). Source $85:9BC5. Ordered selectors $0B ($1E68 = $0300). |
| `86:E5E0` | `D3 EA` | `86` | `86:EAD3` | `81:F6C7` | Stage $08 region $0C. X [4544, 4575), Y [768, 928). Source $85:9BE5. Ordered selectors $0B ($1E68 = $0300). |
| `86:E5E2` | `DD EA` | `86` | `86:EADD` | `81:F6C7` | Stage $08 region $0D. X [4576, 4607), Y [768, 928). Source $85:9BED. Ordered selectors $0C ($1E68 = $0100). |
| `86:E5E4` | `E7 EA` | `86` | `86:EAE7` | `81:F6C7` | Stage $08 region $0E. X [5952, 5983), Y [512, 688). Source $85:9C4B. Ordered selectors $0A ($1E6E = $0300). |
| `86:E5E6` | `F1 EA` | `86` | `86:EAF1` | `81:F6C7` | Stage $08 region $0F. X [5984, 6015), Y [512, 688). Source $85:9C53. Ordered selectors $04 ($1E6E = $021F). |
| `86:E5E8` | `FB EA` | `86` | `86:EAFB` | `81:F6C7` | Stage $08 region $10. X [7264, 7295), Y [256, 400). Source $85:9CA2. Ordered selectors $04 ($1E6E = $021F). |
| `86:E5EA` | `05 EB` | `86` | `86:EB05` | `81:F6C7` | Stage $08 region $11. X [7296, 7327), Y [256, 400). Source $85:9CB1. Ordered selectors $01 ($1E6E = $0100). |
| `86:E5EC` | `0F EB` | `86` | `86:EB0F` | `81:F6C7` | Stage $09 region $00. X [64, 192), Y [2448, 2480). Source $85:9CF0. Ordered selectors $38 ($1E68 = $0700). |
| `86:E5EE` | `19 EB` | `86` | `86:EB19` | `81:F6C7` | Stage $09 region $01. X [1600, 1632), Y [1920, 1984). Source $85:9D65. Ordered selectors $30 ($1E60 = $0600). |
| `86:E5F0` | `23 EB` | `86` | `86:EB23` | `81:F6C7` | Stage $09 region $02. X [1632, 1664), Y [1920, 1984). Source $85:9D6D. Ordered selectors $39 ($1E60 = $0800). |
| `86:E5F2` | `2D EB` | `86` | `86:EB2D` | `81:F6C7` | Stage $09 region $03. X [1856, 1887), Y [1888, 1984). Source $85:9D94. Ordered selectors $15 ($1E6E = $0900). |
| `86:E5F4` | `37 EB` | `86` | `86:EB37` | `81:F6C7` | Stage $09 region $04. X [1888, 1920), Y [1888, 1984). Source $85:9D9C. Ordered selectors $3A ($1E6E = $0700). |
| `86:E5F6` | `41 EB` | `86` | `86:EB41` | `81:F6C7` | Stage $09 region $05. X [2176, 2207), Y [1888, 1984). Source $85:9DF8. Ordered selectors $11 ($1E5E = $0000), $38 ($1E68 = $0700). |
| `86:E5F8` | `4C EB` | `86` | `86:EB4C` | `81:F6C7` | Stage $09 region $06. X [2208, 2272), Y [1856, 1887). Source $85:9E16. Ordered selectors $14 ($1E68 = $0500), $3B ($1E5E = $0800). |
| `86:E5FA` | `57 EB` | `86` | `86:EB57` | `81:F6C7` | Stage $09 region $07. X [2080, 2128), Y [1456, 1488). Source $85:9DD2. Ordered selectors $3A ($1E6E = $0700). |
| `86:E5FC` | `61 EB` | `86` | `86:EB61` | `81:F6C7` | Stage $09 region $08. X [2080, 2128), Y [1424, 1455). Source $85:9DCB. Ordered selectors $13 ($1E6E = $0500). |
| `86:E5FE` | `6B EB` | `86` | `86:EB6B` | `81:F6C7` | Stage $09 region $09. X [3904, 3935), Y [1312, 1424). Source $85:9F21. Ordered selectors $14 ($1E68 = $0500). |
| `86:E600` | `75 EB` | `86` | `86:EB75` | `81:F6C7` | Stage $09 region $0A. X [3936, 3967), Y [1312, 1424). Source $85:9F37. Ordered selectors $0C ($1E68 = $0100). |
| `86:E602` | `7F EB` | `86` | `86:EB7F` | `81:F6C7` | Stage $09 region $0B. X [3968, 3991), Y [1312, 1392). Source $85:9F5B. Ordered selectors $12 ($1E5E = $0A00). |
| `86:E604` | `89 EB` | `86` | `86:EB89` | `81:F6C7` | Stage $09 region $0C. X [3992, 4032), Y [1312, 1392). Source $85:9F94. Ordered selectors $3C ($1E5E = $0F00). |
| `86:E606` | `93 EB` | `86` | `86:EB93` | `81:F6C7` | Stage $09 region $0D. X [3904, 3952), Y [368, 400). Source $85:9F0C. Ordered selectors $13 ($1E6E = $0500). |
| `86:E608` | `9D EB` | `86` | `86:EB9D` | `81:F6C7` | Stage $09 region $0E. X [3904, 3952), Y [336, 367). Source $85:9F05. Ordered selectors $01 ($1E6E = $0100). |
| `86:E60A` | `A7 EB` | `86` | `86:EBA7` | `81:F6C7` | Stage $0A region $00. X [1344, 1408), Y [1616, 1648). Source $85:A0F5. Ordered selectors $11 ($1E5E = $0000), $41 ($1E68 = $0600). |
| `86:E60C` | `B2 EB` | `86` | `86:EBB2` | `81:F6C7` | Stage $0A region $01. X [1344, 1408), Y [1584, 1615). Source $85:A0EE. Ordered selectors $42 ($1E5E = $04C0), $14 ($1E68 = $0500). |
| `86:E60E` | `BD EB` | `86` | `86:EBBD` | `81:F6C7` | Stage $0A region $02. X [1312, 1408), Y [1408, 1440). Source $85:A0E6. Ordered selectors $1E ($1E6E = $0600). |
| `86:E610` | `C7 EB` | `86` | `86:EBC7` | `81:F6C7` | Stage $0A region $03. X [1408, 1440), Y [1312, 1407). Source $85:A0FD. Ordered selectors $13 ($1E6E = $0500). |
| `86:E612` | `D1 EB` | `86` | `86:EBD1` | `81:F6C7` | Stage $0A region $04. X [3456, 3487), Y [1296, 1456). Source $85:A1ED. Ordered selectors $14 ($1E68 = $0500), $2E ($1E5E = $0600). |
| `86:E614` | `DC EB` | `86` | `86:EBDC` | `81:F6C7` | Stage $0A region $05. X [3488, 3520), Y [1296, 1456). Source $85:A1FC. Ordered selectors $06 ($1E68 = $0200), $43 ($1E5E = $0D00). |
| `86:E616` | `E7 EB` | `86` | `86:EBE7` | `81:F6C7` | Stage $0A region $06. X [3360, 3520), Y [608, 640). Source $85:A1D7. Ordered selectors $44 ($1E60 = $0D00), $13 ($1E6E = $0500). |
| `86:E618` | `F2 EB` | `86` | `86:EBF2` | `81:F6C7` | Stage $0A region $07. X [3360, 3520), Y [576, 607). Source $85:A1D0. Ordered selectors $10 ($1E60 = $1200), $02 ($1E6E = $0200). |
| `86:E61A` | `FD EB` | `86` | `86:EBFD` | `81:F6C7` | Stage $0A region $08. X [4736, 4767), Y [512, 656). Source $85:A266. Ordered selectors $06 ($1E68 = $0200), $43 ($1E5E = $0D00). |
| `86:E61C` | `08 EC` | `86` | `86:EC08` | `81:F6C7` | Stage $0A region $09. X [4768, 4800), Y [512, 656). Source $85:A26E. Ordered selectors $1F ($1E68 = $0000), $45 ($1E5E = $1200). |
| `86:E61E` | `13 EC` | `86` | `86:EC13` | `81:F6C7` | Stage $0A region $0A. X [4672, 4736), Y [128, 160). Source $85:A242. Ordered selectors $02 ($1E6E = $0200). |
| `86:E620` | `1D EC` | `86` | `86:EC1D` | `81:F6C7` | Stage $0A region $0B. X [4672, 4736), Y [96, 127). Source $85:A249. Ordered selectors $31 ($1E6E = $0000). |
| `86:E622` | `27 EC` | `86` | `86:EC27` | `81:F6C7` | Stage $0B region $00. X [96, 160), Y [928, 960). Source $85:A2C4. Ordered selectors $06 ($1E68 = $0200). |
| `86:E624` | `31 EC` | `86` | `86:EC31` | `81:F6C7` | Stage $0B region $01. X [224, 240), Y [640, 688). Source $85:A2E3. Ordered selectors $02 ($1E6E = $0200). |
| `86:E626` | `3B EC` | `86` | `86:EC3B` | `81:F6C7` | Stage $0B region $02. X [624, 656), Y [640, 688). Source $85:A337. Ordered selectors $3D ($1E5E = $0200). |
| `86:E628` | `45 EC` | `86` | `86:EC45` | `81:F6C7` | Stage $0B region $03. X [624, 656), Y [592, 624). Source $85:A330. Ordered selectors $0C ($1E68 = $0100). |
| `86:E62A` | `4F EC` | `86` | `86:EC4F` | `81:F6C7` | Stage $0B region $04. X [672, 688), Y [272, 432). Source $85:A33F. Ordered selectors $01 ($1E6E = $0100). |
| `86:E62C` | `59 EC` | `86` | `86:EC59` | `81:F6C7` | Stage $0B region $05. X [640, 671), Y [272, 432). Source $85:A322. Ordered selectors $02 ($1E6E = $0200). |
| `86:E62E` | `63 EC` | `86` | `86:EC63` | `81:F6C7` | Stage $0B region $06. X [1152, 1200), Y [384, 432). Source $85:A38D. Ordered selectors $2A ($1E5E = $0400), $02 ($1E6E = $0200). |
| `86:E630` | `6E EC` | `86` | `86:EC6E` | `81:F6C7` | Stage $0B region $07. X [1152, 1183), Y [656, 704). Source $85:A39B. Ordered selectors $0C ($1E68 = $0100). |
| `86:E632` | `78 EC` | `86` | `86:EC78` | `81:F6C7` | Stage $0B region $08. X [1184, 1216), Y [656, 704). Source $85:A3AA. Ordered selectors $06 ($1E68 = $0200). |
| `86:E634` | `82 EC` | `86` | `86:EC82` | `81:F6C7` | Stage $0B region $09. X [1664, 1712), Y [656, 704). Source $85:A400. Ordered selectors $3E ($00C0 = $1517), $3F ($00C9 = $7F02), $2E ($1E5E = $0600), $0A ($1E6E = $0300). |
| `86:E636` | `8F EC` | `86` | `86:EC8F` | `81:F6C7` | Stage $0B region $0A. X [1568, 1600), Y [784, 816). Source $85:A3E9. Ordered selectors $30 ($1E60 = $0600), $06 ($1E68 = $0200). |
| `86:E638` | `9A EC` | `86` | `86:EC9A` | `81:F6C7` | Stage $0B region $0B. X [1600, 1632), Y [816, 864). Source $85:A3F1. Ordered selectors $39 ($1E60 = $0800), $0B ($1E68 = $0300). |
| `86:E63A` | `A5 EC` | `86` | `86:ECA5` | `81:F6C7` | Stage $0B region $0C. X [2688, 2736), Y [896, 944). Source $85:A476. Ordered selectors $12 ($1E5E = $0A00), $06 ($1E68 = $0200). |
| `86:E63C` | `B0 EC` | `86` | `86:ECB0` | `81:F6C7` | Stage $0B region $0D. X [2640, 2688), Y [656, 688). Source $85:A467. Ordered selectors $0A ($1E6E = $0300), $21 ($1E60 = $0A00). |
| `86:E63E` | `BB EC` | `86` | `86:ECBB` | `81:F6C7` | Stage $0B region $0E. X [2688, 2720), Y [528, 656). Source $85:A46F. Ordered selectors $02 ($1E6E = $0200), $40 ($1E60 = $0D00). |
| `86:E640` | `C6 EC` | `86` | `86:ECC6` | `81:F6C7` | Stage $0B region $0F. X [96, 160), Y [1680, 1712). No matching placement. The final rectangle is shared with stage $0C. Ordered selectors $1F ($1E68 = $0000). |
| `86:E642` | `C6 EC` | `86` | `86:ECC6` | `81:F6C7` | Stage $0B region $10. X [96, 160), Y [1680, 1712). No matching placement. The final rectangle is shared with stage $0C. Ordered selectors $1F ($1E68 = $0000). |
| `86:E644` | `C6 EC` | `86` | `86:ECC6` | `81:F6C7` | Stage $0C region $00. X [96, 160), Y [1680, 1712). Source $85:A584. Ordered selectors $1F ($1E68 = $0000). |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F5F6

Bridge from the ID word table to the lock controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F5F6   8   8   JSL $81F69B       ; Both sweeps install the current slot as D and select byte modes before this long call.
80:F5FA   8   8   RTS               ; Return to the sweep. The retirement path may leave wide indices, which RTS ignores.
```

### 81:F69B

Evaluate the player before testing camera retirement.

```asm
; Source    M   X   Instruction       Interpretation
81:F69B   8   8   LDX $01           ; Read the phase as a byte displacement into two program-bank words.
81:F69D   8   8   JSR ($F6A4,X)     ; Offset zero resolves a rectangle. Offset two uses the cached address.
81:F6A0   8   8   JSR $F712         ; The camera test runs after either player outcome.
81:F6A3   8   8   RTL               ; RTL is independent of the index width left by the retention decision.
```

### 81:F6A8

Cache the rectangle using two levels of bank-local pointers.

```asm
; Source    M   X   Instruction       Interpretation
81:F6A8   8   8   LDA #$02
81:F6AA   8   8   STA $01           ; Set phase two before the first lookup.
81:F6AC   8   8   REP #$30          ; Widen A and indices to read addresses and offsets.
81:F6AE  16  16   LDA $0B           ; The word contains the subtype and part of the placement link. Mask to the subtype byte.
81:F6B0  16  16   AND #$00FF
81:F6B3  16  16   ASL A             ; Scale by the two-byte pointer stride.
81:F6B4  16  16   STA $0000         ; Save the byte displacement in absolute scratch, independent of D.
81:F6B7  16  16   LDA $1F7A         ; The next mask isolates the stage byte.
81:F6BA  16  16   AND #$00FF
81:F6BD  16  16   ASL A             ; Double the stage for the directory word index.
81:F6BE  16  16   TAX
81:F6BF  16  16   LDA $E4E2,X       ; Read the address of the stage list under DBR $86.
81:F6C2  16  16   CLC
81:F6C3  16  16   ADC $0000         ; Add twice the zero-based subtype. This routine has no local bounds check.
81:F6C6  16  16   TAX
81:F6C7  16  16   LDA $0000,X       ; Read a rectangle address through X from the same data bank.
81:F6CA  16  16   STA $04           ; Store at +$04, overwriting the low placement X byte at +$05.
```

### 81:F6CC

Require the integer player position to lie in both half-open intervals.

```asm
; Source    M   X   Instruction       Interpretation
81:F6CC   8   8   REP #$30          ; Phase two enters narrow and phase zero falls through wide. REP makes both paths use word operations.
81:F6CE  16  16   LDX $04           ; Recover the pointer to the region, independently of its placement.
81:F6D0  16  16   LDA $0BAD         ; Read integer player X.
81:F6D3  16  16   CMP $0000,X
81:F6D6  16  16   BCS $81:F70F      ; Reject X equal to or beyond the right edge.
81:F6D8  16  16   CMP $0002,X
81:F6DB  16  16   BCC $81:F70F      ; Reject X below the left edge, admitting equality.
81:F6DD  16  16   LDA $0BB0         ; Read integer player Y.
81:F6E0  16  16   CMP $0004,X
81:F6E3  16  16   BCS $81:F70F      ; Reject Y equal to or beyond the bottom edge.
81:F6E5  16  16   CMP $0006,X
81:F6E8  16  16   BCC $81:F70F      ; Reject Y below the top edge, admitting equality.
81:F6EA  16  16   LDA #$0002
81:F6ED  16  16   STA $1E52         ; Set the camera limit convergence step to two pixels on each qualifying visit. Camera D = $1E48 makes this the arithmetic operand +$0A.
```

### 81:F6F0

Execute an ordered stream of one-based selectors.

```asm
; Source    M   X   Instruction       Interpretation
81:F6F0  16  16   SEP #$20          ; Keep the rectangle pointer wide and switch A to byte reads.
81:F6F2   8  16   LDA $0008,X       ; Fetch the next selector eight bytes beyond the moving rectangle cursor.
81:F6F5   8  16   BEQ $81:F70F      ; Zero ends the list. All 163 unique rectangles have at least one write.
81:F6F7   8  16   REP #$20          ; Use word A for offset arithmetic and the eventual store.
81:F6F9  16  16   AND #$00FF
81:F6FC  16  16   DEC A             ; Subtract one after clearing the high byte.
81:F6FD  16  16   ASL A
81:F6FE  16  16   ASL A
81:F6FF  16  16   TAY               ; Two shifts give an offset of four times the zero-based record number.
81:F700  16  16   PHX               ; Save the rectangle cursor while using X for the destination.
81:F701  16  16   LDA $ECD0,Y       ; Read the destination address at $86:ECD0 plus Y.
81:F704  16  16   TAX
81:F705  16  16   LDA $ECD2,Y       ; Read the adjacent value word at $86:ECD2 plus Y.
81:F708  16  16   STA $0000,X       ; Write both bytes to the low-RAM mirror. Only $86:EC82 selects destinations outside the four camera requests.
81:F70B  16  16   PLX               ; Restore the current rectangle address.
81:F70C  16  16   INX               ; Advance the selector cursor by one byte.
81:F70D  16  16   BRA $81:F6F0      ; Process subsequent selectors in their stored order.
```

### 81:F70F

Join the player-test exits.

```asm
; Source    M   X   Instruction       Interpretation
81:F70F   8  16   SEP #$30          ; A terminator enters with byte A and a rejected coordinate with word A. Both leave in byte modes.
81:F711   8   8   RTS
```

### 81:F712

Check intersection with the 384-pixel bands of the current camera.

```asm
; Source    M   X   Instruction       Interpretation
81:F712   8   8   REP #$30          ; Comparisons branch on the sign of a 16-bit difference. The ordinary inequalities assume distances below half the word range.
81:F714  16  16   LDA $1E4D         ; Read horizontal camera scroll.
81:F717  16  16   SEC
81:F718  16  16   SBC #$0040
81:F71B  16  16   STA $08           ; Reuse placement Y for scroll X minus 64.
81:F71D  16  16   CLC
81:F71E  16  16   ADC #$0180
81:F721  16  16   STA $06           ; Store scroll X plus 320 at +$06, replacing the old high X byte.
81:F723  16  16   LDX $04           ; Read the cached region independently of either temporary bound.
81:F725  16  16   LDA $0000,X
81:F728  16  16   CMP $08
81:F72A  16  16   BMI $81:F75B      ; Retire if the right endpoint lies below the low limit. Equality survives despite being excluded by the player test.
81:F72C  16  16   CMP $06
81:F72E  16  16   BMI $81:F737      ; A right edge below the high limit after passing the low limit reaches the Y test.
81:F730  16  16   LDA $0002,X
81:F733  16  16   CMP $06
81:F735  16  16   BPL $81:F75B      ; Otherwise retire if the left edge is at or above the high limit.
81:F737  16  16   LDA $1E50         ; Read vertical camera scroll.
81:F73A  16  16   SEC
81:F73B  16  16   SBC #$0040
81:F73E  16  16   STA $08           ; Replace the temporary low edge with Y minus 64.
81:F740  16  16   CLC
81:F741  16  16   ADC #$0180
81:F744  16  16   STA $06           ; Replace the high edge with Y plus 320. The vertical span also uses 384.
81:F746  16  16   LDA $0004,X
81:F749  16  16   CMP $08
81:F74B  16  16   BMI $81:F75B      ; A bottom edge below the lower numerical bound retires the slot.
81:F74D  16  16   CMP $06
81:F74F  16  16   BMI $81:F758      ; A bottom edge below the upper bound now retains the slot.
81:F751  16  16   LDA $0006,X
81:F754  16  16   CMP $06
81:F756  16  16   BPL $81:F75B      ; Otherwise retire when the top edge is at or above the high bound.
81:F758  16  16   SEP #$30          ; The surviving slot keeps its cached address and phase.
81:F75A   8   8   RTS
```

### 81:F75B

Release a region after the current visit.

```asm
; Source    M   X   Instruction       Interpretation
81:F75B  16  16   SEP #$30          ; Narrow A and both indices before calling the release path.
81:F75D   8   8   JSL $828387       ; Clear the linked claim and free the header without reverting the edge requests.
```

### 81:F761

Return from the release path.

```asm
; Source    M   X   Instruction       Interpretation
81:F761   8  16   RTS               ; The helper returns with wide X. RTS does not depend on register widths.
```

### 82:8387

Rearm the placement and clear the selected local words.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10          ; Read the entire link in X.
82:838B   8  16   LDX $0C
82:838D   8  16   BEQ $82:8398      ; A zero link goes straight to the local clears.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Select bank $7E while writing the placement record.
82:8394   8  16   STZ $0000,X       ; Clear only the linked activity byte.
82:8397   8  16   PLB               ; Restore DBR.
82:8398   8  16   REP #$20          ; Use word stores for the local record.
82:839A  16  16   STZ $00           ; Clear both occupancy and phase.
82:839C  16  16   STZ $02           ; Clear +$02 and +$03.
82:839E  16  16   STZ $0E           ; Clear the final two bytes. The old pointer and temporary bounds remain in the free slot.
82:83A0  16  16   SEP #$20          ; Narrow A alone before the long return.
82:83A2   8  16   RTL
```

### 80:D285

Order the optional camera update before the type 2 sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293      ; A nonzero $1F19 skips the three camera calls on this path.
80:D28A   8   8   JSR $DDF1         ; Run foreground motion and limit convergence before active locks request new bounds.
80:D28D   8   8   JSR $D55D         ; Run the dependent camera service.
80:D290   8   8   JSR $DEF1         ; Advance the background service.
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Zero selects ordinary processing of a different pool.
80:D298   8   8   JSR $D380         ; Run its restricted processing.
80:D29B   8   8   BRA $80:D2A0      ; Join the type 2 selection point.
```

### 80:D29D

Select a type 2 sweep from an independent gate.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Process the preceding pool through its ordinary path.
80:D2A0   8   8   LDX $1F18         ; Sample $1F18 after that pool has returned.
80:D2A3   8   8   BEQ $80:D2AA      ; A zero byte permits all active event records.
80:D2A5   8   8   JSR $D3D2         ; Otherwise process records with occupancy bit 7 set.
80:D2A8   8   8   BRA $80:D2AD      ; Skip the ordinary event pass.
```

### 80:D2AA

Enter the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Process sixteen records in increasing slot order.
```

### 80:D3B1

Install each slot as D before the event dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Begin at $1D08.
80:D3B6  16   8   TCD               ; Set D to the current slot.
80:D3B7  16   8   SEP #$30          ; Every event begins with A, X and Y narrow.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip a zero occupancy byte.
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A             ; Double the ID for a word offset.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; The first program-bank word selects the lock veneer.
80:D3C4   8   8   REP #$21          ; Select word A and clear carry after the event.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Advance by sixteen bytes.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Stop before $1E08.
80:D3CF  16   8   SEP #$30          ; Restore byte widths.
80:D3D1   8   8   RTS
```

### 80:D3D2

Run the alternate scan through the same pointer directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08        ; Begin at the same first slot.
80:D3D7  16   8   TCD
80:D3D8  16   8   SEP #$30          ; Force byte widths on each visit.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Skip every nonnegative byte, including fresh occupancy one.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Read the same ID word table.
80:D3E5   8   8   REP #$21          ; Reestablish word A and clear carry.
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Repeat through the record at $1DF8.
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:DD5D

Request a slot for an eligible source record.

```asm
; Source    M   X   Instruction       Interpretation
80:DD5D   8  16   REP #$20
80:DD5F  16  16   LDA ($18)         ; Read the header through the current placement pointer.
80:DD61  16  16   AND #$000F        ; All 165 lock headers have low nibble two.
80:DD64  16  16   ASL A             ; Double the pool number for a program-bank table word.
80:DD65  16  16   TAX
80:DD66  16  16   JSL $8282AC       ; The allocator reports success in Z and the selected address in X.
```

### 82:82AC

Dispatch the search in bank $82.

```asm
; Source    M   X   Instruction       Interpretation
82:82AC  16  16   REP #$30
82:82AE  16  16   JMP ($82B1,X)     ; Pool two uses byte displacement four.
```

### 82:8307

Require both occupancy and phase to be zero.

```asm
; Source    M   X   Instruction       Interpretation
82:8307  16  16   REP #$30
82:8309  16  16   LDX #$1D08        ; Begin at the first slot.
82:830C  16  16   LDA $0000,X       ; Read both header bytes together.
82:830F  16  16   BEQ $82:833B      ; Only a zero word reaches the free-slot exit.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Try the next sixteen-byte slot.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08
82:831A  16  16   BCC $82:830C      ; Continue below the exclusive end.
82:831C  16  16   SEP #$20
82:831E   8  16   LDA #$01          ; A full pool returns one with Z clear.
82:8320   8  16   RTL
```

### 82:833B

Signal a free slot without writing it.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together, retaining the wide slot address in X.
82:833D   8  16   RTL
```

### 80:DD6A

Copy placement fields before the controller repurposes the coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:DD6A   8  16   BNE $80:DDAA      ; A failed search skips both claim and initialization.
80:DD6C   8  16   SEP #$20
80:DD6E   8  16   PHB
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB               ; Temporarily select bank $7E.
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Publish an occupied placement byte.
80:DD77   8  16   PLB               ; Restore the source data bank.
80:DD78   8  16   LDY #$0001
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Copy placement Y low.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Copy placement Y high.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Store ID zero for this handler.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Store the persistent subtype at +$0B.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Copy the low X byte.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Strip the three source flags from X high.
80:DD9D   8  16   STA $0006,X       ; Copy the five high coordinate bits.
80:DDA0   8  16   INC $0000,X       ; Increment the vacant low byte to one while leaving phase zero.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Save the pointer to the bank $7E placement state.
```

### 80:DDF1

Establish the camera direct page and call convergence.

```asm
; Source    M   X   Instruction       Interpretation
80:DDF1   8   8   PHP               ; Preserve the caller status.
80:DDF2   8   8   PHD
80:DDF3   8   8   REP #$20
80:DDF5  16   8   LDA #$1E48
80:DDF8  16   8   TCD               ; Select D = $1E48.
80:DDF9  16   8   LDX $01
80:DDFB  16   8   JSR ($DE29,X)     ; Run the current motion phase.
80:DDFE  16   8   LDA $30
80:DE00  16   8   BIT #$0001
80:DE03  16   8   BEQ $80:DE08      ; Skip horizontal shake if bit zero is clear.
80:DE05  16   8   JSR $E169         ; Run the optional horizontal update.
80:DE08  16   8   LDA $30
80:DE0A  16   8   BIT #$0002
80:DE0D  16   8   BEQ $80:DE12      ; Skip vertical shake if bit one is clear.
80:DE0F  16   8   JSR $E19A         ; Run the optional vertical update.
80:DE12  16   8   JSR $E1CB         ; Converge the limits using previously requested edges.
```

### 80:E1CB

Identify the minimum X step on the inward branch.

```asm
; Source    M   X   Instruction       Interpretation
80:E1CB  16   8   LDA $16           ; Read the requested minimum X at $1E5E.
80:E1CD  16   8   CMP $0E
80:E1CF  16   8   BEQ $80:E20B      ; Skip this edge if it already equals the effective limit.
80:E1D1  16   8   CMP $05
80:E1D3  16   8   BMI $80:E1E0      ; Branch to a separate path according to the sign of the difference against scroll.
80:E1D5  16   8   LDA $05
80:E1D7  16   8   CLC
80:E1D8  16   8   ADC $0A           ; Apply the word at $1E52 as a pixel step to the current coordinate.
80:E1DA  16   8   CMP $16
80:E1DC  16   8   BMI $80:E209      ; Choose the stepped coordinate or the requested edge.
```

### 80:E20B

Identify the maximum X step on the inward branch.

```asm
; Source    M   X   Instruction       Interpretation
80:E20B  16   8   LDA $18           ; Read the requested maximum X at $1E60.
80:E20D  16   8   CMP $10
80:E20F  16   8   BEQ $80:E24B      ; Skip this edge if it already equals the effective limit.
80:E211  16   8   CMP $05
80:E213  16   8   BPL $80:E220      ; Branch to a separate path according to the sign of the difference against scroll.
80:E215  16   8   LDA $05
80:E217  16   8   SEC
80:E218  16   8   SBC $0A           ; Apply the word at $1E52 as a pixel step to the current coordinate.
80:E21A  16   8   CMP $18
80:E21C  16   8   BPL $80:E249      ; Choose the stepped coordinate or the requested edge.
```

### 80:E24B

Identify the minimum Y step on the inward branch.

```asm
; Source    M   X   Instruction       Interpretation
80:E24B  16   8   LDA $20           ; Read the requested minimum Y at $1E68.
80:E24D  16   8   CMP $12
80:E24F  16   8   BEQ $80:E28E      ; Skip this edge if it already equals the effective limit.
80:E251  16   8   CMP $08
80:E253  16   8   BMI $80:E260      ; Branch to a separate path according to the sign of the difference against scroll.
80:E255  16   8   LDA $08
80:E257  16   8   CLC
80:E258  16   8   ADC $0A           ; Apply the word at $1E52 as a pixel step to the current coordinate.
80:E25A  16   8   CMP $20
80:E25C  16   8   BMI $80:E28C      ; Choose the stepped coordinate or the requested edge.
```

### 80:E28E

Identify the maximum Y step on the inward branch.

```asm
; Source    M   X   Instruction       Interpretation
80:E28E  16   8   LDA $26           ; Read the requested maximum Y at $1E6E.
80:E290  16   8   CMP $14
80:E292  16   8   BEQ $80:E2D1      ; Skip this edge if it already equals the effective limit.
80:E294  16   8   CMP $08
80:E296  16   8   BPL $80:E2A3      ; Branch to a separate path according to the sign of the difference against scroll.
80:E298  16   8   LDA $08
80:E29A  16   8   SEC
80:E29B  16   8   SBC $0A           ; Apply the word at $1E52 as a pixel step to the current coordinate.
80:E29D  16   8   CMP $26
80:E29F  16   8   BPL $80:E2CF      ; Choose the stepped coordinate or the requested edge.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `docs/parity/native-code/x1/x1-camera-lock.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp/Engine/Entities/Triggers/CameraLockTrigger.cs`
- `XSharp/Engine/Demos/X1IntroCameraLocks.cs`
- `XSharp.Tests/X1IntroCameraLockTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/11.xlevel`

## Open questions

- Only 133 of 165 placement markers equal the component-wise rounded-up rectangle midpoint. Three lie outside their rectangles at $85:A249, $85:A2C4 and $85:A467. Their stage and subtype pairs are $0A/$0B, $0B/$00 and $0B/$0D. A center-based reconstruction loses the original marker for 32 rows.
- LevelEntityLoader populates the native region map only for X1 stage zero. All four Intro markers match its midpoint rule. The X1 slot path in CameraEventSpawner requires X1RegionIndex and the X1 packages do not supply CameraEntryOffset. Matching geometry alone cannot establish native admission, contention or retirement on the other stages.
- Static review only. Physical placement does not establish player reachability. The analysis assumes standard DBR $86 for the handler, ordinary in-range coordinates for the signed band comparisons and unchanged source streams. Runtime phase ordering outside this loop, visual effects and complete gameplay equivalence were not measured.
