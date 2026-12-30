# X3 — Stage completion, Stage Select confirmation and the next stage

Control flow review and bounded CPU tests on X3 USA header revision 00, SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. The stage-clear actor can open Stage Select, mark a weapon or set final progress. The later completion dispatcher handles the two-weapon and eight-weapon milestones before returning to main mode zero. The selection cursor is a nine-byte record offset, independent of the selected stage and its progression variant. Main mode handling uses byte registers and direct page zero. The selector temporarily installs $1E58. Reset code at $00:8038 loads DBR $06, consistent with the checked record bytes. The intervening screen accepts $00A9 masked by $D0 or $00A8 masked by $C0. Stage Select instead tests $00AD masked by $D0 before direction. Its all-eight zero-latch branch commits a map endpoint without selecting a stage. Map initialization can already set the latch before input, so a mandatory second confirmation cannot be inferred. Once a stage is committed, the exit requires one setup dispatch, sixteen alternating dispatches and thirty divider visits. The handoff then uses mode two to choose optional entry or direct preparation before mode four. The Stage Select setup at $00:C236 (file $004236) also produces both retained source intervals used by the optional stage 6 presentation. This is a statement about the measured access order for the reviewed menu path.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FD3 | 1 | Selector admission byte. The clear writer changes a zero value to one. Nonzero enables the selector on a fresh return to mode zero. A continuing substate skips this test. | `07:979F`, `07:97A6`, `00:9A1C` |
| Low WRAM | $1F36 | 1 | Transition status. The actor increments this byte and the milestone exit requires bit 7. | `07:97C3`, `00:9EDE` |
| Low WRAM | $1FB0 | 1 | Milestone flags. Bit 6 gates exactly two, bit 7 gates all eight. The latter path sets all three high bits. | `00:9DEC`, `00:9DFD`, `00:9E1C`, `00:9E2E` |
| Low WRAM | $1FBC | 1 | First of eight ownership bytes, stride two. The counter reads bit 6 independently of ammunition. | `07:97C0`, `00:A4A5` |
| Low WRAM | $00D1 | 1 | Main even mode offset. Zero reevaluates entry and six takes the final branch. | `00:99F9`, `00:9E05`, `00:9E38`, `00:9EF4` |
| Low WRAM | $00D2 | 1 | Mode substate. During stage operation $0A dispatches completion. | `00:9AD6`, `00:9E07`, `00:9EF6` |
| Low WRAM | $00D3 | 1 | Completion step as an even table offset. The two milestone chains preserve distinct values while sharing code. | `00:9D79`, `00:9DA7`, `00:9E21`, `00:9E33` |
| Low WRAM | $00D6 | 2 | Initially a byte countdown. The milestone setup overwrites it with a word position target. | `00:9DB0`, `00:9DB3`, `00:A565`, `00:9E77` |
| Low WRAM | $1FB2 | 1 | Bit 5 marks a previous first all-eight entry sequence, independently of the milestone flags in $1FB0. | `00:C428`, `00:C3A0` |
| Low WRAM | $1FAE | 1 | Event stage ID. Lower center can substitute $0E for $0B before saving the cursor. | `07:97AB`, `00:C4B4`, `00:C4E2`, `00:C4F2` |
| Low WRAM | $1FAF | 1 | Progress byte. Value five bypasses the ordinary return. The selector maps values zero to three additively and larger values to stage five. | `07:97B4`, `00:9DD8`, `00:C423`, `00:C4D4` |
| Low WRAM | $1FD6 | 1 | Saved nine-byte record offset, distinct from stage ID. Full ownership overrides it on entry. | `00:C2C7`, `00:C4FF` |
| Selector direct page $1E58 | +$01 | 1 | Even phase offset into the seven-word program-bank table. Phase ten processes input and twelve leaves the selector. | `00:C208`, `00:C2F4`, `00:C33C`, `00:C388`, `00:C416`, `00:C4F7` |
| Selector direct page $1E58 | +$02 | 2 | Two subordinate bytes reset on phase changes. The first indexes the nested word tables. | `00:C2FB`, `00:C343`, `00:C38F`, `00:C4F9`, `00:C4FB` |
| Selector direct page $1E58 | +$26 | 1 | Entry divider then optional phase countdown. Its four durations are 80, 60, 120 and 80 selector updates. | `00:C352`, `00:C359`, `00:C3A5`, `00:C3AC`, `00:C3B8`, `00:C3EA`, `00:C3F0`, `00:C403`, `00:C409`, `00:C410` |
| Selector direct page $1E58 | +$29 | 1 | Current cursor at $1E81, a byte offset in the ten-record table. Upper row $00 to $24, lower $2D to $51, stride nine. | `00:C2CA`, `00:C2DC`, `00:C46E`, `00:C4AD`, `00:C4FD` |
| Selector direct page $1E58 | +$2A | 1 | Previous accepted cursor. Seeded to $FF. Its unsigned relationship to a proposed $3F determines the pre-unlock skip direction. | `00:C2E6`, `00:C452`, `00:C462`, `00:C485` |
| Selector direct page $1E58 | +$2B | 1 | Upper middle toggle. The $80 record complements the whole byte between zero and $FF. | `00:C2EA`, `00:C4C2`, `00:C4C6` |
| Selector direct page $1E58 | +$2C | 1 | Count at $1E84 of the eight ownership flags, cached during initialization. | `03:8073`, `00:C41D`, `00:C456`, `00:C48E` |
| Low WRAM | $00AD | 1 | Selector input. The confirmation mask $D0 outranks directional masks $08, $04, $02 and $01 in that order. | `03:8000`, `03:8008` |
| Low WRAM | $00A9 | 1 | Separate input byte for the intervening screen and for a possible skip in the optional stage entry. | `00:EF94`, `00:BEEB` |
| Low WRAM | $1FD5 | 1 | Bypass flag set for stage zero, table-ineligible IDs and acquired stage weapons. A later completion also checks this flag. | `00:9A4B`, `00:9A55`, `00:9DC8` |
| Low WRAM | $1FB5 | 1 | Checkpoint selector. Milestone scenes use three or seven. Normal stage preparation writes zero or four according to $1FB3. | `00:A57D`, `00:A595`, `00:9A75`, `00:9A7F` |
| Low WRAM | $00B4 | 1 | Transition value. Entry publishes 1 through 15 and exit publishes 14 through zero. A milestone sequence independently checks the low nibble. | `00:C364`, `00:C599`, `00:9EB0` |
| Selector direct page $1E58 | +$27 | 1 | Exit pair count. Eight decrements require sixteen alternating step dispatches. | `00:C539`, `00:C568` |
| Selector direct page $1E58 | +$28 | 1 | Current transition value. Exit decrements it only on an expired two-call divider. | `00:C34E`, `00:C362`, `00:C368`, `00:C535`, `00:C597`, `00:C59D` |
| Map direct page $1E98 | +$01 | 1 | Even offset into five map handlers. A nonzero endpoint byte forces state eight before dispatch. | `00:C47E`, `03:8165`, `03:8167`, `03:81A5` |
| Map direct page $1E98 | +$08 | 2 | Internal position. The map publishes the low nine bits at $00B7. Endpoints $0200 and $0100 become zero and $0100. | `03:818E`, `03:81CF`, `03:81FC`, `03:8220`, `03:8227`, `03:816E` |
| Map direct page $1E98 | +$27 | 1 | Absolute $1EBF. Zero permits motion, one forces the ordinary endpoint and $FF forces the alternate endpoint. The controller can initialize it to one before the first input read. | `03:815F`, `03:8194`, `03:81DA`, `03:8207`, `00:C494`, `00:C4A5` |
| Map direct page $1E98 | +$29 | 1 | Absolute $1EC1. Movement sets it and endpoint completion or a zero-latch confirmation clears it. | `03:81B7`, `03:81D6`, `03:81E4`, `03:8203`, `00:C4A8` |
| Data bank $06 | $9C04 | 9 | Ten consecutive records. Four little-endian words hold primary X, primary Y, secondary X and secondary Y. The ninth byte gives 1, 2, $80, 3, 4 on the top row and 5, 6, $FF, 7, 8 on the lower row. | `03:80F6`, `03:80FB`, `03:8145`, `03:814A`, `03:813C`, `00:C4AF` |
| Data bank $06 | $891D | 1 | Eligibility byte indexed by the selected stage. The fifteen checked entries cover IDs zero through $0E. Only IDs one to eight have value one. | `00:9A5D` |
| Data bank $06 | $892C | 1 | Stage mask lookup indexed by stage ID. IDs one through eight use $02, $40, $20, $01, $04, $08, $80 and $10 respectively. | `00:9A68` |
| Low WRAM | $00B5 | 2 | The full-inventory setup writes the word $0100. A lower count leaves both bytes intact at this decision. | `00:C25D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA37` | `1B FB` | `00` | `00:FB1B` | `00:DD24` | Actor ID four at byte offset 08 hex, one word in the program bank. |
| `00:9993` | `F9 99` | `00` | `00:99F9` | `00:9989` | Main game dispatch at byte offset 02 hex, one word in the program bank. |
| `00:99FE` | `0A 9A` | `00` | `00:9A0A` | `00:99FB` | Game mode at byte offset 00 hex, one word in the program bank. |
| `00:9A00` | `40 9A` | `00` | `00:9A40` | `00:99FB` | Game mode at byte offset 02 hex, one word in the program bank. |
| `00:9A02` | `D6 9A` | `00` | `00:9AD6` | `00:99FB` | Game mode at byte offset 04 hex, one word in the program bank. |
| `00:9A04` | `78 A1` | `00` | `00:A178` | `00:99FB` | Game mode at byte offset 06 hex, one word in the program bank. |
| `00:9AE5` | `79 9D` | `00` | `00:9D79` | `00:9AD8` | Completion at byte offset 0A hex, one word in the program bank. |
| `00:9D7E` | `A2 9D` | `00` | `00:9DA2` | `00:9D7B` | Completion step at byte offset 00 hex, one word in the program bank. |
| `00:9D80` | `B3 9D` | `00` | `00:9DB3` | `00:9D7B` | Completion step at byte offset 02 hex, one word in the program bank. |
| `00:9D8A` | `6C 9E` | `00` | `00:9E6C` | `00:9D7B` | Completion step at byte offset 0C hex, one word in the program bank. |
| `00:9D8C` | `B0 9E` | `00` | `00:9EB0` | `00:9D7B` | Completion step at byte offset 0E hex, one word in the program bank. |
| `00:9D8E` | `CA 9E` | `00` | `00:9ECA` | `00:9D7B` | Completion step at byte offset 10 hex, one word in the program bank. |
| `00:9D96` | `6C 9E` | `00` | `00:9E6C` | `00:9D7B` | Completion step at byte offset 18 hex, one word in the program bank. |
| `00:9D98` | `B0 9E` | `00` | `00:9EB0` | `00:9D7B` | Completion step at byte offset 1A hex, one word in the program bank. |
| `00:9D9A` | `CA 9E` | `00` | `00:9ECA` | `00:9D7B` | Completion step at byte offset 1C hex, one word in the program bank. |
| `00:EF1F` | `27 EF` | `00` | `00:EF27` | `00:EEF8` | Intervening screen step at byte offset 00 hex, one word in the program bank. |
| `00:EF21` | `83 EF` | `00` | `00:EF83` | `00:EEF8` | Intervening screen step at byte offset 02 hex, one word in the program bank. |
| `00:EF23` | `94 EF` | `00` | `00:EF94` | `00:EEF8` | Intervening screen step at byte offset 04 hex, one word in the program bank. |
| `00:EF25` | `A7 EF` | `00` | `00:EFA7` | `00:EEF8` | Intervening screen step at byte offset 06 hex, one word in the program bank. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Actor update entry. |
| `00:FB1C` | `9F 97 07` | encoded | `07:979F` | `00:FB1B` | Stage-clear progress writer. |
| `07:97C7` | `28 D9 02` | encoded | `02:D928` | `07:97C6` | Actor removal. |
| `00:9DD3` | `C5 A5` | `00` | `00:A5C5` | `00:9DD2` | Optional stage sequence. |
| `00:9DE3` | `9D A4` | `00` | `00:A49D` | `00:9DE2` | Ownership mask and count. |
| `00:9DF4` | `9D A4` | `00` | `00:A49D` | `00:9DF3` | Second ownership test. |
| `00:9E03` | `EE EE` | `00` | `00:EEEE` | `00:9E02` | Intervening screen. |
| `00:9E10` | `8E A5` | `00` | `00:A58E` | `00:9E0F` | Two-weapon setup. |
| `00:9E2A` | `78 A5` | `00` | `00:A578` | `00:9E29` | Eight-weapon setup. |
| `00:A58C` | `4F A5` | `00` | `00:A54F` | `00:A58B` | Shared target setup. |
| `00:A5A4` | `4F A5` | `00` | `00:A54F` | `00:A5A3` | Shared target setup. |
| `00:9EF2` | `EE EE` | `00` | `00:EEEE` | `00:9EF1` | Milestone exit through the common screen. |
| `00:C228` | `36 C2` | `00` | `00:C236` | `00:C20A` | Selector phase at byte offset 00 hex, one word in the program bank. |
| `00:C22A` | `FB C2` | `00` | `00:C2FB` | `00:C20A` | Selector phase at byte offset 02 hex, one word in the program bank. |
| `00:C22C` | `43 C3` | `00` | `00:C343` | `00:C20A` | Selector phase at byte offset 04 hex, one word in the program bank. |
| `00:C22E` | `8F C3` | `00` | `00:C38F` | `00:C20A` | Selector phase at byte offset 06 hex, one word in the program bank. |
| `00:C230` | `33 C4` | `00` | `00:C433` | `00:C20A` | Selector phase at byte offset 08 hex, one word in the program bank. |
| `00:C232` | `34 C4` | `00` | `00:C434` | `00:C20A` | Selector phase at byte offset 0A hex, one word in the program bank. |
| `00:C234` | `10 C5` | `00` | `00:C510` | `00:C20A` | Selector phase at byte offset 0C hex, one word in the program bank. |
| `00:C300` | `04 C3` | `00` | `00:C304` | `00:C2FD` | Marker setup at byte offset 00 hex, one word in the program bank. |
| `00:C302` | `1A C3` | `00` | `00:C31A` | `00:C2FD` | Marker setup at byte offset 02 hex, one word in the program bank. |
| `00:C348` | `4C C3` | `00` | `00:C34C` | `00:C345` | Entry transition at byte offset 00 hex, one word in the program bank. |
| `00:C34A` | `59 C3` | `00` | `00:C359` | `00:C345` | Entry transition at byte offset 02 hex, one word in the program bank. |
| `00:C394` | `9E C3` | `00` | `00:C39E` | `00:C391` | First all-eight sequence at byte offset 00 hex, one word in the program bank. |
| `00:C396` | `AC C3` | `00` | `00:C3AC` | `00:C391` | First all-eight sequence at byte offset 02 hex, one word in the program bank. |
| `00:C398` | `BF C3` | `00` | `00:C3BF` | `00:C391` | First all-eight sequence at byte offset 04 hex, one word in the program bank. |
| `00:C39A` | `F7 C3` | `00` | `00:C3F7` | `00:C391` | First all-eight sequence at byte offset 06 hex, one word in the program bank. |
| `00:C39C` | `10 C4` | `00` | `00:C410` | `00:C391` | First all-eight sequence at byte offset 08 hex, one word in the program bank. |
| `00:9A14` | `41 88` | `00` | `00:8841` | `00:9A13` | Clear work records. |
| `00:9A3E` | `03 C2` | `00` | `00:C203` | `00:9A3D` | Stage Select wrapper. |
| `00:C23F` | `63 80 03` | encoded | `03:8063` | `00:C23E` | Ownership count in direct page zero. |
| `00:C2CD` | `63 80 03` | encoded | `03:8063` | `00:C2CC` | Ownership count in selector page. |
| `00:C30B` | `1D C4` | `00` | `00:C41D` | `00:C30A` | Check for a pending first presentation. |
| `00:C31B` | `93 A4 00` | encoded | `00:A493` | `00:C31A` | Mask provider switching to direct page zero. |
| `00:C37E` | `1D C4` | `00` | `00:C41D` | `00:C37D` | Determine whether phase six is required. |
| `00:C437` | `C8 80 03` | encoded | `03:80C8` | `00:C436` | Main cursor service. |
| `00:C43B` | `0B 81 03` | encoded | `03:810B` | `00:C43A` | Secondary cursor service. |
| `00:C43F` | `5A 81 03` | encoded | `03:815A` | `00:C43E` | Map service. |
| `00:C443` | `2D 82 03` | encoded | `03:822D` | `00:C442` | Dependent record service. |
| `00:C447` | `B1 84 03` | encoded | `03:84B1` | `00:C446` | Optional record service. |
| `00:C44B` | `00 80 03` | encoded | `03:8000` | `00:C44A` | Confirmation and movement reader. |
| `03:80D6` | `DA 80` | `03` | `03:80DA` | `03:80D1` | Main cursor at byte offset 00 hex, one word in the program bank. |
| `03:80D8` | `F1 80` | `03` | `03:80F1` | `03:80D1` | Main cursor at byte offset 02 hex, one word in the program bank. |
| `03:811E` | `22 81` | `03` | `03:8122` | `03:8119` | Secondary cursor at byte offset 00 hex, one word in the program bank. |
| `03:8120` | `39 81` | `03` | `03:8139` | `03:8119` | Secondary cursor at byte offset 02 hex, one word in the program bank. |
| `03:817A` | `84 81` | `03` | `03:8184` | `03:8169` | Map state at byte offset 00 hex, one word in the program bank. |
| `03:817C` | `A8 81` | `03` | `03:81A8` | `03:8169` | Map state at byte offset 02 hex, one word in the program bank. |
| `03:817E` | `B5 81` | `03` | `03:81B5` | `03:8169` | Map state at byte offset 04 hex, one word in the program bank. |
| `03:8180` | `E2 81` | `03` | `03:81E2` | `03:8169` | Map state at byte offset 06 hex, one word in the program bank. |
| `03:8182` | `13 82` | `03` | `03:8213` | `03:8169` | Map state at byte offset 08 hex, one word in the program bank. |
| `00:C525` | `2D C5` | `00` | `00:C52D` | `00:C522` | Selector exit at byte offset 00 hex, one word in the program bank. |
| `00:C527` | `4F C5` | `00` | `00:C54F` | `00:C522` | Selector exit at byte offset 02 hex, one word in the program bank. |
| `00:C529` | `5F C5` | `00` | `00:C55F` | `00:C522` | Selector exit at byte offset 04 hex, one word in the program bank. |
| `00:C52B` | `8E C5` | `00` | `00:C58E` | `00:C522` | Selector exit at byte offset 06 hex, one word in the program bank. |
| `00:9A45` | `4B 9A` | `00` | `00:9A4B` | `00:9A42` | Stage preparation at byte offset 00 hex, one word in the program bank. |
| `00:9A47` | `72 9A` | `00` | `00:9A72` | `00:9A42` | Stage preparation at byte offset 02 hex, one word in the program bank. |
| `00:9A49` | `75 9A` | `00` | `00:9A75` | `00:9A42` | Stage preparation at byte offset 04 hex, one word in the program bank. |
| `00:BF03` | `17 BF` | `00` | `00:BF17` | `00:BED6` | Optional stage entry at byte offset 00 hex, one word in the program bank. |
| `00:BF15` | `D6 C1` | `00` | `00:C1D6` | `00:BED6` | Optional stage entry at byte offset 12 hex, one word in the program bank. |
| `00:C511` | `C8 80 03` | encoded | `03:80C8` | `00:C510` | Retain main cursor during exit. |
| `00:C515` | `0B 81 03` | encoded | `03:810B` | `00:C514` | Retain second cursor during exit. |
| `00:C519` | `5A 81 03` | encoded | `03:815A` | `00:C518` | Service map during exit. |
| `00:9A63` | `9D A4` | `00` | `00:A49D` | `00:9A62` | Rebuild the mask before resolving the stage route. |
| `00:9A73` | `CE BE` | `00` | `00:BECE` | `00:9A72` | Optional stage sequence. |
| `00:BEDB` | `C0 DC` | `00` | `00:DCC0` | `00:BEDA` | Actor pool update. |
| `00:BEDE` | `07 DB` | `00` | `00:DB07` | `00:BEDD` | Secondary record pass. |
| `00:9A9E` | `41 88` | `00` | `00:8841` | `00:9A9D` | Clear work records before stage setup. |
| `00:9ACB` | `7A B4` | `00` | `00:B47A` | `00:9ACA` | Request group based on adjusted stage ID. |
| `00:C269` | `7A B4` | `00` | `00:B47A` | `00:C268` | Run the stage directory reader. |
| `00:C26C` | `62 81` | `00` | `00:8162` | `00:C26B` | Release the task between groups. |
| `00:C271` | `7A B4` | `00` | `00:B47A` | `00:C270` | Run the stage directory reader. |
| `00:C274` | `62 81` | `00` | `00:8162` | `00:C273` | Release the task between groups. |
| `00:C279` | `7A B4` | `00` | `00:B47A` | `00:C278` | Run the stage directory reader. |
| `00:C27C` | `62 81` | `00` | `00:8162` | `00:C27B` | Release the task between groups. |
| `00:C281` | `7A B4` | `00` | `00:B47A` | `00:C280` | Run the stage directory reader. |
| `00:C284` | `62 81` | `00` | `00:8162` | `00:C283` | Release the task between groups. |
| `00:C290` | `4A 80 01` | encoded | `01:804A` | `00:C28F` | Use the palette entry with the supplied X destination. |
| `00:C297` | `5B 80 01` | encoded | `01:805B` | `00:C296` | Use the auxiliary palette entry. |
| `00:C2A1` | `4A 80 01` | encoded | `01:804A` | `00:C2A0` | Use the palette entry with the supplied X destination. |
| `00:C2AB` | `4A 80 01` | encoded | `01:804A` | `00:C2AA` | Use the palette entry with the supplied X destination. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9C04` | `031C04` | `03:80F6`, `03:80FB`, `03:8145`, `03:814A`, `03:813C` | 2 | 9 | 2 + 2 + 2 + 2 + 1 | 18 | The main cursor consumes the first two words. With $1EBF set the second child checks the last byte and reads the other two words. DBR=$06, X=0 or 9. |
| `06:9C16` | `031C16` | `03:80F6`, `03:80FB` | 1 | 4 | 2 + 2 | 4 | Operand `06:9C04`, first byte index 18. Top centre. The first child still positions itself at (128,36) with X=18. |
| `06:9C1E` | `031C1E` | `03:813C` | 1 | 1 | 1 | 1 | Operand `06:9C0C`, first byte index 18. The second child sees $80 at the top centre and skips both coordinate reads. Leave the four intervening bytes outside this evidence. |
| `06:9C1F` | `031C1F` | `03:80F6`, `03:80FB`, `03:8145`, `03:814A`, `03:813C` | 7 | 9 | 2 + 2 + 2 + 2 + 1 | 63 | Operand `06:9C04`, first byte index 27. The lower centre row (X=63) passes the equality test with tag $FF and places the second child at (128,120). This differs from the preview sign test. The last supported cursor displacement is 81. |
| `06:9C42` | `031C42` | `00:C4AF` | 1 | 1 | 1 | 1 | Operand `06:9C0C`, first byte index 54. Record selector for stage six. |
| `06:9C4B` | `031C4B` | `00:C4AF` | 1 | 1 | 1 | 1 | Operand `06:9C0C`, first byte index 63. Record selector for the lower center. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC0

Ordinary actor pass leading to the progress writer.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; Start at $0D18, with 15 records at stride $40 through the exclusive bound $10D8.
00:DCC5  16   8   TCD               ; Install the record as direct page.
00:DCC6  16   8   SEP #$30          ; Set byte registers before the activity test.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Skip free records.
00:DCCC   8   8   JSR $DD10         ; Snapshot position and dispatch.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; Nonzero $1F27 takes the alternate continuation.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Advance one record.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; Repeat below the upper bound.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Dispatch by twice the actor ID.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save integer X at +$22.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save integer Y at +$24.
00:DD1A  16   8   SEP #$20          ; Return to byte accumulator.
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Remove bit 7 from +$0E.
00:DD20   8   8   LDA $0A           ; ID four gives offset eight.
00:DD22   8   8   ASL A
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; The word at $00:FA37 reaches the bank $07 stub.
```

### 00:FB1B

Stage-clear actor stub.

```asm
; Source    M   X   Instruction       Interpretation
00:FB1B   8   8   JSL $07979F       ; Call the progress writer.
00:FB1F   8   8   RTS
```

### 07:979F

First completion enables the selector gate.

```asm
; Source    M   X   Instruction       Interpretation
07:979F   8   8   LDA $1FD3
07:97A2   8   8   BNE $07:97AB      ; An already nonzero gate permits the stage-specific test.
07:97A4   8   8   LDA #$01
07:97A6   8   8   STA $1FD3         ; Enable Stage Select on fresh mode-zero entry.
07:97A9   8   8   BRA $07:97C3      ; Skip the inventory write.
```

### 07:97AB

Final-stage progress branch.

```asm
; Source    M   X   Instruction       Interpretation
07:97AB   8   8   LDA $1FAE
07:97AE   8   8   CMP #$0D
07:97B0   8   8   BNE $07:97B9      ; Stages other than $0D reach an unchecked table lookup.
07:97B2   8   8   LDA #$05
07:97B4   8   8   STA $1FAF         ; Set progress five, the later mode-six condition.
07:97B7   8   8   BRA $07:97C3      ; Join the common exit.
```

### 07:97B9

Translate stage to inventory and signal completion.

```asm
; Source    M   X   Instruction       Interpretation
07:97B9   8   8   TAX
07:97BA   8   8   LDA $BCBA,X       ; Stages 1 through 8 index bytes 2, 12, 10, 0, 4, 6, 14 and 8 at $06:BCBB..BCC2.
07:97BD   8   8   TAX
07:97BE   8   8   LDA #$FF
07:97C0   8   8   STA $1FBC,X       ; Write $FF to the selected high byte, including ownership bit 6.
07:97C3   8   8   INC $1F36         ; All three branches increment $1F36.
07:97C6   8   8   JML $02D928       ; Tail-call common actor removal.
```

### 00:9987

Outer dispatch loop with direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
00:9987   8   8   LDX $D0
00:9989   8   8   JSR ($9991,X)     ; Selector two reads the second word at $00:9993.
00:998C   8   8   JSR $8162         ; Synchronize after dispatch returns.
00:998F   8   8   BRA $00:9987      ; Repeat at the outer selector.
```

### 00:99F9

Main mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:99F9   8   8   LDX $D1
00:99FB   8   8   JMP ($99FE,X)     ; Six words at $99FE..$9A09. Offsets 0, 2 and 4 select the return gate, preparation and stage operation.
```

### 00:9AD6

Dispatch the stage substate.

```asm
; Source    M   X   Instruction       Interpretation
00:9AD6   8   8   LDX $D2
00:9AD8   8   8   JMP ($9ADB,X)     ; Offset $0A reaches completion after preceding exit logic selects it.
```

### 00:9D79

Dispatch completion by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
00:9D79   8   8   LDX $D3
00:9D7B   8   8   JMP ($9D7E,X)     ; Entries $0C and $18 start sequences using the same three handlers. Only the reviewed offsets are listed.
```

### 00:9DA2

Initialize completion delay.

```asm
; Source    M   X   Instruction       Interpretation
00:9DA2   8   8   STZ $1FB6         ; Clear the transition byte.
00:9DA5   8   8   LDA #$02
00:9DA7   8   8   STA $D3           ; Next entry runs the delay.
00:9DA9   8   8   LDY #$02
00:9DAB   8   8   JSR $8561         ; Invoke the transition helper with Y equal to two.
00:9DAE   8   8   LDA #$3C
00:9DB0   8   8   STA $D6           ; Seed 60. The first decrement occurs on the next dispatch.
00:9DB2   8   8   RTS
```

### 00:9DB3

Optionally run the stage sequence and test progress.

```asm
; Source    M   X   Instruction       Interpretation
00:9DB3   8   8   DEC $D6
00:9DB5   8   8   BNE $00:9DB2      ; A nonzero remainder returns through the preceding RTS.
00:9DB7   8   8   LDA #$04
00:9DB9   8   8   STA $D3           ; Write provisional step four.
00:9DBB   8   8   LDA #$3C
00:9DBD   8   8   STA $D6           ; Restore the timer byte.
00:9DBF   8   8   JSR $8641         ; Run the transition helper.
00:9DC2   8   8   STZ $09D1         ; Clear the status byte.
00:9DC5   8   8   JSR $A52B         ; Reset the working scene.
00:9DC8   8   8   LDA $1FD5
00:9DCB   8   8   BNE $00:9DD5      ; Nonzero $1FD5 skips the optional sequence.
00:9DCD   8   8   LDA $1FAE
00:9DD0   8   8   BEQ $00:9DD5      ; Stage zero also skips it.
00:9DD2   8   8   JSR $A5C5         ; This sequence uses $0D18 as direct page and restores page zero at $00:A605.
00:9DD5   8   8   JSR $A52B         ; Run the reset path regardless.
00:9DD8   8   8   LDA $1FAF
00:9DDB   8   8   CMP #$05
00:9DDD   8   8   BNE $00:9DE2      ; Only progress five bypasses both inventory tests.
00:9DDF   8   8   JMP $9E36         ; Select mode six.
```

### 00:9DE2

Test the two-weapon milestone.

```asm
; Source    M   X   Instruction       Interpretation
00:9DE2   8   8   JSR $A49D         ; Build ownership mask and count.
00:9DE5   8   8   TAY
00:9DE6   8   8   LDA $01           ; Read the count, separate from the mask in Y.
00:9DE8   8   8   CMP #$02
00:9DEA   8   8   BNE $00:9DF3      ; Only exactly two acquisitions can take this branch.
00:9DEC   8   8   BIT $1FB0
00:9DEF   8   8   BVS $00:9DF3      ; V is bit 6 of $1FB0. Once set, skip this sequence.
00:9DF1   8   8   BRA $00:9E0A      ; Start the two-weapon sequence.
```

### 00:9DF3

Test all eight or enter an intervening screen.

```asm
; Source    M   X   Instruction       Interpretation
00:9DF3   8   8   JSR $A49D         ; Recompute the mask and compare with $FF.
00:9DF6   8   8   BNE $00:9E02      ; Any missing bit selects ordinary return.
00:9DF8   8   8   LDA $1FAF
00:9DFB   8   8   BNE $00:9E02      ; Nonzero progress also selects ordinary return.
00:9DFD   8   8   LDA $1FB0
00:9E00   8   8   BPL $00:9E24      ; All eight, progress zero and bit 7 clear start the second milestone.
00:9E02   8   8   JSR $EEEE         ; Run the intervening screen loop. Reset the main mode only after this call returns.
00:9E05   8   8   STZ $D1           ; Return to the main mode-zero gate.
00:9E07   8   8   STZ $D2           ; Force fresh entry.
00:9E09   8   8   RTS
```

### 00:9E0A

Schedule the two-weapon sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9E0A   8   8   LDA #$1B
00:9E0C   8   8   JSR $84CA         ; Issue the transition request.
00:9E0F   8   8   JSR $A58E         ; Load stage $0C, checkpoint selector seven.
00:9E12   8   8   LDY #$1C
00:9E14   8   8   JSR $B47A         ; Request the extra resource group.
00:9E17   8   8   JSR $8162         ; Synchronize.
00:9E1A   8   8   LDA #$40
00:9E1C   8   8   TSB $1FB0         ; Set bit 6 while retaining other flags.
00:9E1F   8   8   LDA #$0C
00:9E21   8   8   STA $D3           ; Choose the $0C, $0E, $10 chain.
00:9E23   8   8   RTS
```

### 00:9E24

Schedule the all-eight sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9E24   8   8   LDA #$21
00:9E26   8   8   JSR $84CA         ; Issue the transition request.
00:9E29   8   8   JSR $A578         ; Load stage zero, checkpoint selector three.
00:9E2C   8   8   LDA #$E0
00:9E2E   8   8   TSB $1FB0         ; Set $E0 in $1FB0. The selector later tests a separate bit in $1FB2.
00:9E31   8   8   LDA #$18
00:9E33   8   8   STA $D3           ; Choose the $18, $1A, $1C chain.
00:9E35   8   8   RTS
```

### 00:9E36

Progress five bypasses ordinary return.

```asm
; Source    M   X   Instruction       Interpretation
00:9E36   8   8   LDA #$06
00:9E38   8   8   STA $D1           ; Select mode six.
00:9E3A   8   8   STZ $D2           ; Clear four subordinate bytes through $D5.
00:9E3C   8   8   STZ $D3
00:9E3E   8   8   STZ $D4
00:9E40   8   8   STZ $D5
00:9E42   8   8   LDA #$01
00:9E44   8   8   STA $1FB3         ; Set $1FB3 to one.
00:9E47   8   8   RTS
```

### 00:A49D

Reconstruct the ownership mask and count.

```asm
; Source    M   X   Instruction       Interpretation
00:A49D   8   8   STZ $00           ; Clear the mask.
00:A49F   8   8   STZ $01           ; Clear the count.
00:A4A1   8   8   LDX #$0E          ; Start at offset 14 in eight two-byte records.
00:A4A3   8   8   ASL $00           ; Shift results toward the high end.
00:A4A5   8   8   BIT $1FBC,X       ; M8 BIT takes V from inventory bit 6.
00:A4A8   8   8   BVC $00:A4B0      ; A clear bit adds neither a mask bit nor a count.
00:A4AA   8   8   LDA #$01
00:A4AC   8   8   TSB $00           ; Set bit zero in the rolling mask.
00:A4AE   8   8   INC $01           ; Count the bit once.
00:A4B0   8   8   DEX
00:A4B1   8   8   DEX
00:A4B2   8   8   BPL $00:A4A3      ; Decrement twice until X wraps from zero to $FE.
00:A4B4   8   8   LDA $00
00:A4B6   8   8   CMP #$FF          ; Return the mask with Z set exactly when all eight are present.
00:A4B8   8   8   RTS
```

### 00:A578

Scene for all eight weapons.

```asm
; Source    M   X   Instruction       Interpretation
00:A578   8   8   STZ $1FAE         ; Use stage zero.
00:A57B   8   8   LDA #$03
00:A57D   8   8   STA $1FB5         ; Select checkpoint three.
00:A580   8   8   JSR $A52B         ; Reset the working scene.
00:A583   8   8   LDY #$0A
00:A585   8   8   JSR $B47A         ; Request the common group.
00:A588   8   8   JSR $8162         ; Synchronize.
00:A58B   8   8   JMP $A54F         ; Tail-call target setup.
```

### 00:A58E

Scene for two weapons.

```asm
; Source    M   X   Instruction       Interpretation
00:A58E   8   8   LDA #$0C
00:A590   8   8   STA $1FAE         ; Use stage $0C.
00:A593   8   8   LDA #$07
00:A595   8   8   STA $1FB5         ; Select checkpoint seven.
00:A598   8   8   JSR $A52B         ; Reset the working scene.
00:A59B   8   8   LDY #$0A
00:A59D   8   8   JSR $B47A         ; Request the common group.
00:A5A0   8   8   JSR $8162         ; Synchronize.
00:A5A3   8   8   JMP $A54F         ; Tail-call target setup.
```

### 00:A54F

Seed the shared target and initial position.

```asm
; Source    M   X   Instruction       Interpretation
00:A54F   8   8   JSR $DD5E         ; Run stage preparation.
00:A552   8   8   JSR $A1C9         ; Continue stage initialization.
00:A555   8   8   LDA #$04
00:A557   8   8   STA $1F23         ; Set $1F23 and $1F22 to four.
00:A55A   8   8   STA $1F22
00:A55D   8   8   JSR $8162         ; Synchronize before reading position.
00:A560   8   8   REP #$20
00:A562  16   8   LDA $1E60
00:A565  16   8   STA $D6           ; Save a word target, reusing the timer location.
00:A567  16   8   SEC
00:A568  16   8   SBC #$0100
00:A56B  16   8   STA $1E60         ; Begin $0100 below the target.
00:A56E  16   8   SEC
00:A56F  16   8   SBC #$0020
00:A572  16   8   STA $1E7C         ; Put the related word another $20 below the new value.
00:A575  16   8   SEP #$20
00:A577   8   8   RTS
```

### 00:9E6C

Advance by $20 until the target is exceeded.

```asm
; Source    M   X   Instruction       Interpretation
00:9E6C   8   8   REP #$21          ; Widen A and clear carry.
00:9E6E  16   8   LDA $1E60
00:9E71  16   8   ADC #$0020
00:9E74  16   8   STA $1E60         ; Apply the step before testing.
00:9E77  16   8   CMP $D6
00:9E79  16   8   BEQ $00:9E7D      ; Equality still continues.
00:9E7B  16   8   BPL $00:9E82      ; Within the seeded range only a positive difference reaches the clamp.
00:9E7D  16   8   SEP #$20
00:9E7F   8   8   JMP $DE3A         ; Continue on equality or a negative difference.
```

### 00:9E82

Clamp the target and advance the chain.

```asm
; Source    M   X   Instruction       Interpretation
00:9E82  16   8   LDA $D6
00:9E84  16   8   STA $1E60         ; Store the target in both position words.
00:9E87  16   8   STA $1E7C
00:9E8A  16   8   SEP #$20
00:9E8C   8   8   PHD
00:9E8D   8   8   PEA $09D8
00:9E90   8   8   PLD               ; Temporarily use player direct page $09D8.
00:9E91   8   8   JSL $00E5CC       ; Call the player helper before restoring direct page.
00:9E95   8   8   PLD
00:9E96   8   8   REP #$20
00:9E98  16   8   STZ $1E80         ; Initialize two pairs of limits to zero and $00E0.
00:9E9B  16   8   LDA #$00E0
00:9E9E  16   8   STA $1E82
00:9EA1  16   8   STZ $1E84
00:9EA4  16   8   STA $1E86
00:9EA7  16   8   SEP #$20
00:9EA9   8   8   INC $D3           ; Advance $D3 by two.
00:9EAB   8   8   INC $D3
00:9EAD   8   8   JMP $8669         ; Tail-call the transition helper.
```

### 00:9EB0

Wait for the low nibble of $B4 to reach fifteen.

```asm
; Source    M   X   Instruction       Interpretation
00:9EB0   8   8   LDA $B4
00:9EB2   8   8   AND #$0F
00:9EB4   8   8   CMP #$0F
00:9EB6   8   8   BNE $00:9EBC      ; A lower value keeps the state.
00:9EB8   8   8   INC $D3           ; Increment twice on the terminal value.
00:9EBA   8   8   INC $D3
00:9EBC   8   8   LDA #$01
00:9EBE   8   8   STA $1F45         ; Set both gates.
00:9EC1   8   8   STA $1F4F
00:9EC4   8   8   JSR $D957         ; Run the scene pass even when advancing.
00:9EC7   8   8   JMP $DD59         ; Tail-call the common update.
```

### 00:9ECA

Both milestones rejoin the ordinary return screen.

```asm
; Source    M   X   Instruction       Interpretation
00:9ECA   8   8   INC $09CC         ; Increment the scene counter.
00:9ECD   8   8   JSR $E49E         ; Call the scene controller.
00:9ED0   8   8   LDA #$01
00:9ED2   8   8   STA $1F45         ; Set both update gates.
00:9ED5   8   8   STA $1F4F
00:9ED8   8   8   JSR $D957         ; Run the scene pass.
00:9EDB   8   8   JSR $DD59         ; Finish the shared update before checking the sign.
00:9EDE   8   8   LDA $1F36
00:9EE1   8   8   BPL $00:9F1A      ; Bit 7 clear returns through $00:9F1A. A set sign allows cleanup.
00:9EE3   8   8   LDY #$02
00:9EE5   8   8   JSR $8561         ; Start cleanup.
00:9EE8   8   8   JSR $8641         ; Complete transition.
00:9EEB   8   8   STZ $09D1         ; Clear scene status.
00:9EEE   8   8   JSR $A52B         ; Reset the scene.
00:9EF1   8   8   JSR $EEEE         ; Enter the same screen as ordinary completion.
00:9EF4   8   8   STZ $D1           ; Return to mode zero.
00:9EF6   8   8   STZ $D2           ; Force fresh selector gate evaluation.
00:9EF8   8   8   RTS
```

### 00:9F1A

Wait for milestone exit.

```asm
; Source    M   X   Instruction       Interpretation
00:9F1A   8   8   RTS               ; Return without changing the main mode.
```

### 00:EEEE

Intervening screen before returning to mode zero.

```asm
; Source    M   X   Instruction       Interpretation
00:EEEE   8   8   PHP
00:EEEF   8   8   PHD
00:EEF0   8   8   SEP #$30          ; Use byte registers on every pass.
00:EEF2   8   8   PEA $1E58
00:EEF5   8   8   PLD               ; Use $1E58 as screen control record.
00:EEF6   8   8   LDX $01
00:EEF8   8   8   JSR ($EF1F,X)     ; Even offsets zero through six select four routines.
00:EEFB   8   8   LDA $00
00:EEFD   8   8   BEQ $00:EF12      ; Leave the loop when the active byte clears.
00:EEFF   8   8   PEA $0000
00:EF02   8   8   PLD               ; Use direct page zero for common helpers.
00:EF03   8   8   JSL $00F322       ; Run the first screen update.
00:EF07   8   8   JSR $F3E4         ; Run the second screen update.
00:EF0A   8   8   JSR $DD59         ; Finish the shared pass.
00:EF0D   8   8   JSR $8162         ; Synchronize before the next iteration.
00:EF10   8   8   BRA $00:EEF0      ; Reinstall the record and test its next state.
```

### 00:EF12

Finalize the screen with direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
00:EF12   8   8   PEA $0000
00:EF15   8   8   PLD               ; Install direct page zero.
00:EF16   8   8   JSR $DD59         ; Finish the update.
00:EF19   8   8   JSR $8162         ; Synchronize.
00:EF1C   8   8   PLD               ; Restore direct page.
00:EF1D   8   8   PLP               ; Restore incoming status.
```

### 00:EF1E

Return to completion.

```asm
; Source    M   X   Instruction       Interpretation
00:EF1E   8   8   RTS               ; Both reviewed callers enter with byte registers.
```

### 00:EF27

Initial screen record.

```asm
; Source    M   X   Instruction       Interpretation
00:EF27   8   8   JSR $8841         ; Clear actor and screen records.
00:EF2A   8   8   INC $00           ; Mark this screen active.
00:EF2C   8   8   LDA #$04
00:EF2E   8   8   STA $07
00:EF30   8   8   STA $04
00:EF32   8   8   LDA #$02
00:EF34   8   8   STA $01           ; Select step two.
00:EF36   8   8   LDA #$04
00:EF38   8   8   STA $1F23         ; Set $1F23 and $1F22 to four.
00:EF3B   8   8   STA $1F22
00:EF3E   8   8   JSR $EFC9         ; Call the progress-data helper. Remaining setup is outside this review.
```

### 00:EF83

Advance to input.

```asm
; Source    M   X   Instruction       Interpretation
00:EF83   8   8   PHD
00:EF84   8   8   PEA $0000
00:EF87   8   8   PLD               ; Use direct page zero temporarily.
00:EF88   8   8   STZ $00B4         ; Clear transition value.
00:EF8B   8   8   JSR $861F         ; Call the transition helper.
00:EF8E   8   8   PLD
00:EF8F   8   8   LDA #$04
00:EF91   8   8   STA $01           ; Switch to state four.
00:EF93   8   8   RTS
```

### 00:EF94

Intervening screen acceptance test.

```asm
; Source    M   X   Instruction       Interpretation
00:EF94   8   8   LDA $00A9
00:EF97   8   8   AND #$D0
00:EF99   8   8   BNE $00:EFA2      ; Any $D0 bit in $00A9 advances to dismissal.
00:EF9B   8   8   LDA $00A8
00:EF9E   8   8   AND #$C0
00:EFA0   8   8   BEQ $00:EFA6      ; Otherwise require at least one $C0 bit in $00A8.
00:EFA2   8   8   LDA #$06
00:EFA4   8   8   STA $01           ; Advance to step six. Stage Select tests a different input byte.
00:EFA6   8   8   RTS
```

### 00:EFA7

Dismiss the intervening screen.

```asm
; Source    M   X   Instruction       Interpretation
00:EFA7   8   8   LDY #$04
00:EFA9   8   8   JSR $8561         ; Begin dismissal.
00:EFAC   8   8   PHD
00:EFAD   8   8   PEA $0000
00:EFB0   8   8   PLD               ; Use direct page zero.
00:EFB1   8   8   JSR $8641         ; Finish the transition.
00:EFB4   8   8   LDA #$07
00:EFB6   8   8   TSB $00A3         ; Set the low three bits of $00A3.
00:EFB9   8   8   JSR $8162         ; Synchronize.
00:EFBC   8   8   PLD               ; Restore screen direct page.
00:EFBD   8   8   STZ $00           ; Clear activity and all three state bytes.
00:EFBF   8   8   STZ $01
00:EFC1   8   8   STZ $02
00:EFC3   8   8   STZ $03
00:EFC5   8   8   JSR $A52B         ; Reset the working scene before leaving.
00:EFC8   8   8   RTS
```

### 00:9A0A

Enter Stage Select or bypass it on a fresh mode-zero pass.

```asm
; Source    M   X   Instruction       Interpretation
00:9A0A   8   8   LDX $D2
00:9A0C   8   8   BNE $00:9A3D      ; Existing substate skips setup and resumes Stage Select directly.
00:9A0E   8   8   INC $D2           ; Mark setup entered.
00:9A10   8   8   JSR $85C5         ; Reset display state.
00:9A13   8   8   JSR $8841         ; Clear actor and menu records below the progress fields.
00:9A16   8   8   JSR $8824         ; Call the next setup helper.
00:9A19   8   8   JSR $86F5         ; Complete setup before examining the selector gate.
00:9A1C   8   8   LDA $1FD3
00:9A1F   8   8   BNE $00:9A3D      ; Nonzero $1FD3 enters Stage Select from this fresh path.
00:9A21   8   8   STZ $1FAE         ; Otherwise force stage zero.
00:9A24   8   8   STZ $1FD1         ; Reset the associated progress byte.
00:9A27   8   8   LDA #$02
00:9A29   8   8   STA $D1           ; Skip straight to main mode two.
00:9A2B   8   8   STZ $D2           ; Clear four subordinate mode bytes.
00:9A2D   8   8   STZ $D3
00:9A2F   8   8   STZ $D4
00:9A31   8   8   STZ $D5
00:9A33   8   8   STZ $1E59         ; Clear all three selector state bytes.
00:9A36   8   8   STZ $1E5A
00:9A39   8   8   STZ $1E5B
00:9A3C   8   8   RTS
```

### 00:9A3D

Run the selector.

```asm
; Source    M   X   Instruction       Interpretation
00:9A3D   8   8   JMP $C203         ; Tail-call the selector wrapper.
```

### 00:8841

Reset work records while preserving permanent progress.

```asm
; Source    M   X   Instruction       Interpretation
00:8841   8   8   PHB
00:8842   8   8   PHP
00:8843   8   8   SEP #$30          ; Start in byte mode to install DBR zero.
00:8845   8   8   LDA #$00
00:8847   8   8   PHA
00:8848   8   8   PLB               ; The previous bank remains on the stack.
00:8849   8   8   REP #$30
00:884B  16  16   LDX #$09D8        ; Begin at $09D8.
00:884E  16  16   LDY #$0ACF        ; Count $0ACF words, through $1F75 inclusive.
00:8851  16  16   STZ $0000,X       ; Clear both selector and map records. Progress and the saved cursor lie above the end.
00:8854  16  16   INX
00:8855  16  16   INX
00:8856  16  16   DEY
00:8857  16  16   BNE $00:8851      ; Advance by two and repeat until the count expires.
00:8859  16  16   PLP               ; Restore incoming status.
```

### 00:885A

Restore data bank after clearing.

```asm
; Source    M   X   Instruction       Interpretation
00:885A   8   8   PLB               ; Byte-mode callers recover the incoming bank.
00:885B   8   8   RTS
```

### 00:C203

Install the selector record for one phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:C203   8   8   PHD
00:C204   8   8   PEA $1E58
00:C207   8   8   PLD               ; Direct page starts at $1E58.
00:C208   8   8   LDX $01
00:C20A   8   8   JSR ($C228,X)     ; Seven entries use even phase offsets from zero to $0C.
00:C20D   8   8   PLD               ; Restore caller direct page.
00:C20E   8   8   LDA #$08
00:C210   8   8   STA $1F22         ; Set $1F22 and reset the three scratch bytes at $E4..E6.
00:C213   8   8   STZ $00E4
00:C216   8   8   STZ $00E5
00:C219   8   8   STZ $00E6
00:C21C   8   8   PHD
00:C21D   8   8   PEA $0000
00:C220   8   8   PLD               ; Use direct page zero for the next pass.
00:C221   8   8   JSR $DB07         ; Update the $1818 record pool.
00:C224   8   8   PLD
00:C225   8   8   JMP $DD59         ; Tail-call the common end of the update.
```

### 00:C236

First count under direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
00:C236   8   8   JSR $8841         ; Reset selector and map work records.
00:C239   8   8   PHD
00:C23A   8   8   PEA $0000
00:C23D   8   8   PLD               ; Use direct page zero for the first ownership count.
00:C23E   8   8   JSL $038063       ; The count here lands at absolute $002C.
00:C242   8   8   LDY #$2E
00:C244   8   8   JSR $B47A         ; Request the first setup group.
00:C247   8   8   JSR $8162         ; Synchronize.
00:C24A   8   8   LDY #$72
00:C24C   8   8   JSR $B47A         ; Request the next group.
00:C24F   8   8   JSR $8162         ; Synchronize.
00:C252   8   8   LDA $2C
00:C254   8   8   CMP #$08
00:C256   8   8   BCC $00:C266      ; Choose a setup branch based on the temporary count. The selector counts again later.
```

### 00:C258

Use the alternate group for eight owned weapons.

```asm
; Source    M   X   Instruction       Interpretation
00:C258   8   8   REP #$20          ; Carry was set at $00:C254. Widen A only. The real count from $03:8063 is at most eight.
00:C25A  16   8   LDA #$0100
00:C25D  16   8   STA $00B5         ; Store $0100 at absolute $00B5, spanning both bytes even though Y will remain 8-bit.
00:C260  16   8   SEP #$20          ; Restore byte A.
00:C262   8   8   LDY #$E0          ; Directory displacement $E0, not the resource number.
00:C264   8   8   BRA $00:C268      ; Bypass the default selector without waiting.
```

### 00:C266

Choose the default otherwise. Both paths load the same three subsequent groups.

```asm
; Source    M   X   Instruction       Interpretation
00:C266   8   8   LDY #$40          ; Carry clear at the earlier comparison. Leave the $00B5 word alone and take displacement $40.
00:C268   8   8   JSR $B47A         ; Y=$40 gives $06:F403 to $06:F52F and $3E. Y=$E0 gives $06:F4A3 to $06:F72C and $C4.
00:C26B   8   8   JSR $8162         ; Yield after this group. Each call to the loader may itself yield before returning.
00:C26E   8   8   LDY #$00          ; Zero is a directory index here, selecting $06:F4A5 and resource $0A.
00:C270   8   8   JSR $B47A
00:C273   8   8   JSR $8162
00:C276   8   8   LDY #$20          ; $06:F3E3 to $06:F505 and resource $0F.
00:C278   8   8   JSR $B47A
00:C27B   8   8   JSR $8162
00:C27E   8   8   LDY #$7A          ; $06:F43D to $06:F605 and resource $5B.
00:C280   8   8   JSR $B47A
00:C283   8   8   JSR $8162         ; The next PLD at $00:C286 restores the selector record page.
```

### 00:C289

Use word indices for the four ordered palette requests.

```asm
; Source    M   X   Instruction       Interpretation
00:C289   8  16   LDX #$0020        ; After PLD and REP at $00:C286 enter with D=$1E58, M=8, X=16 and DBR=$06.
00:C28C   8  16   LDY #$001C        ; X=$20, Y=$1C. The table at $06:819C points to $06:8385.
00:C28F   8  16   JSL $01804A       ; $01:804A takes the low X byte and doubles it for the destination index.
00:C293   8  16   LDY #$0018        ; Y=$18 uses $06:8198 to $06:83C6.
00:C296   8  16   JSL $01805B       ; $01:805B supplies a zero destination, independent of X left by the previous call.
00:C29A   8  16   LDX #$0040        ; Reestablish X=$40.
00:C29D   8  16   LDY #$00F6        ; Y=$F6 uses $06:8276 to $06:8592.
00:C2A0   8  16   JSL $01804A
00:C2A4   8  16   LDX #$0060        ; Reestablish X=$60.
00:C2A7   8  16   LDY #$0002        ; Y=2 uses $06:8182 to $06:838F.
00:C2AA   8  16   JSL $01804A       ; The following SEP narrows the indices before the later ownership count in the selector record.
```

### 00:C2C7

Restore the retained cursor and recalculate ownership in the selector record.

```asm
; Source    M   X   Instruction       Interpretation
00:C2C7   8   8   LDA $1FD6         ; The intervening setup restores selector direct page at $00:C286 and byte indexes at $00:C2AE.
00:C2CA   8   8   STA $29           ; Restore the prior byte offset before the inventory test.
00:C2CC   8   8   JSL $038063       ; This call writes $1E84, separate from $002C.
00:C2D0   8   8   BEQ $00:C2DA      ; Exactly eight flags override the saved cursor.
00:C2D2   8   8   LDA #$1D
00:C2D4   8   8   JSL $0084BC       ; Run the partial-inventory setup request.
00:C2D8   8   8   BRA $00:C2E4      ; Join cursor initialization.
```

### 00:C2DA

Override the cursor for full ownership and reset the selector phase.

```asm
; Source    M   X   Instruction       Interpretation
00:C2DA   8   8   LDA #$3F
00:C2DC   8   8   STA $29           ; Offset $3F identifies the lower center record.
00:C2DE   8   8   LDA #$23
00:C2E0   8   8   JSL $0084BC       ; Issue the full-inventory setup request.
00:C2E4   8   8   LDA #$FF
00:C2E6   8   8   STA $2A           ; Seed the previous cursor with $FF so the first comparison differs.
00:C2E8   8   8   STZ $2E
00:C2EA   8   8   STZ $2B           ; Initialize the upper center toggle to zero.
00:C2EC   8   8   STZ $1F57
00:C2EF   8   8   STZ $1F58
00:C2F2   8   8   LDA #$02
00:C2F4   8   8   STA $01           ; Advance to phase two.
00:C2F6   8   8   STZ $02           ; Clear both substate bytes.
00:C2F8   8   8   STZ $03
00:C2FA   8   8   RTS
```

### 03:8063

Count eight ownership bits in the current direct page.

```asm
; Source    M   X   Instruction       Interpretation
03:8063   8   8   SEP #$30          ; Set both widths to eight bits.
03:8065   8   8   LDA #$00
03:8067   8   8   LDX #$0E          ; The last of eight relevant high bytes lies at offset $0E.
03:8069   8   8   BIT $1FBC,X       ; V receives bit 6 of the inventory byte.
03:806C   8   8   BVC $03:806F      ; Skip the increment on a missing flag.
03:806E   8   8   INC A
03:806F   8   8   DEX
03:8070   8   8   DEX
03:8071   8   8   BPL $03:8069      ; Walk backward in two-byte strides including offset zero.
03:8073   8   8   STA $2C           ; Store the count under the caller direct page.
03:8075   8   8   CMP #$08          ; Return Z set only for all eight.
03:8077   8   8   RTL
```

### 00:C2FB

Phase two has two steps.

```asm
; Source    M   X   Instruction       Interpretation
00:C2FB   8   8   LDX $02
00:C2FD   8   8   JMP ($C300,X)     ; Use a byte offset in the setup table.
```

### 00:C304

Check the special sequence before normal preparation.

```asm
; Source    M   X   Instruction       Interpretation
00:C304   8   8   LDA $2C
00:C306   8   8   CMP #$08
00:C308   8   8   BCC $00:C315      ; Less than eight bypasses the extra call.
00:C30A   8   8   JSR $C41D         ; Test whether the first all-eight presentation is pending.
00:C30D   8   8   BCS $00:C315      ; If pending, defer this request until phase six.
00:C30F   8   8   LDA #$00
00:C311   8   8   JSL $03807D       ; Request index zero immediately otherwise.
00:C315   8   8   LDA #$02
00:C317   8   8   STA $02           ; Advance to substate two.
00:C319   8   8   RTS
```

### 00:C31A

Visit eight possible ownership markers.

```asm
; Source    M   X   Instruction       Interpretation
00:C31A   8   8   JSL $00A493       ; A wrapper switches to direct page zero and calls the mask builder.
00:C31E   8   8   LDX #$00
00:C320   8   8   BIT $9C76,X       ; Test the mask against a byte at $06:9C76 plus X.
00:C323   8   8   BEQ $00:C333      ; Skip absent entries.
00:C325   8   8   PHA
00:C326   8   8   PHX
00:C327   8   8   LDA $9C5E,X       ; Read the corresponding selector from $06:9C5E plus X.
00:C32A   8   8   JSL $03807D       ; Forward the selector while the mask and index remain stacked.
00:C32E   8   8   JSR $8162         ; Synchronize before restoring the loop state.
00:C331   8   8   PLX
00:C332   8   8   PLA
00:C333   8   8   CPX #$07
00:C335   8   8   BEQ $00:C33A      ; Stop after offset seven.
00:C337   8   8   INX
00:C338   8   8   BRA $00:C320      ; Read the next marker.
```

### 00:C33A

Start phase four.

```asm
; Source    M   X   Instruction       Interpretation
00:C33A   8   8   LDA #$04
00:C33C   8   8   STA $01           ; Select phase four and reset both subordinate bytes.
00:C33E   8   8   STZ $02
00:C340   8   8   STZ $03
00:C342   8   8   RTS
```

### 00:C343

Dispatch the entry transition.

```asm
; Source    M   X   Instruction       Interpretation
00:C343   8   8   LDX $02
00:C345   8   8   JMP ($C348,X)     ; Offsets zero and two initialize and advance the transition.
```

### 00:C34C

Initialize entry transition.

```asm
; Source    M   X   Instruction       Interpretation
00:C34C   8   8   LDA #$01
00:C34E   8   8   STA $28           ; Start at one.
00:C350   8   8   LDA #$02
00:C352   8   8   STA $26           ; Use a two-call divider.
00:C354   8   8   LDA #$02
00:C356   8   8   STA $02           ; Advance to step two.
00:C358   8   8   RTS
```

### 00:C359

Wait for the entry divider.

```asm
; Source    M   X   Instruction       Interpretation
00:C359   8   8   DEC $26
00:C35B   8   8   BEQ $00:C35E      ; Only zero permits the next value.
00:C35D   8   8   RTS
```

### 00:C35E

Publish entry values one through fifteen.

```asm
; Source    M   X   Instruction       Interpretation
00:C35E   8   8   LDA #$02
00:C360   8   8   STA $26           ; Reload the divider.
00:C362   8   8   LDA $28
00:C364   8   8   STA $00B4         ; Publish before incrementing.
00:C367   8   8   INC A
00:C368   8   8   STA $28           ; Retain the next value.
00:C36A   8   8   CMP #$10
00:C36C   8   8   BCS $00:C36F      ; After writing fifteen, the increment reaches sixteen and selects the next phase.
00:C36E   8   8   RTS
```

### 00:C36F

Determine whether the first all-eight sequence is pending.

```asm
; Source    M   X   Instruction       Interpretation
00:C36F   8   8   PHD
00:C370   8   8   PEA $0D98
00:C373   8   8   PLD               ; Temporarily address the record at $0D98.
00:C374   8   8   STZ $34           ; Clear one cursor comparison byte.
00:C376   8   8   LDA #$FF
00:C378   8   8   STA $35           ; Set its companion to $FF.
00:C37A   8   8   PLD
00:C37B   8   8   STZ $26           ; Reset the selector timer after restoring D.
00:C37D   8   8   JSR $C41D         ; Ask the three-condition gate.
00:C380   8   8   BCC $00:C386      ; Carry clear goes directly to active input.
00:C382   8   8   LDA #$06
00:C384   8   8   BRA $00:C388      ; Carry set picks phase six.
```

### 00:C386

Commit phase six or active phase $0A.

```asm
; Source    M   X   Instruction       Interpretation
00:C386   8   8   LDA #$0A
00:C388   8   8   STA $01           ; Write the chosen phase and clear both substate bytes.
00:C38A   8   8   STZ $02
00:C38C   8   8   STZ $03
00:C38E   8   8   RTS
```

### 00:C41D

Extra phase requires all eight, zero progress and no previous presentation.

```asm
; Source    M   X   Instruction       Interpretation
00:C41D   8   8   LDA $2C
00:C41F   8   8   CMP #$08
00:C421   8   8   BNE $00:C431      ; A count other than eight returns carry clear.
00:C423   8   8   LDA $1FAF
00:C426   8   8   BNE $00:C431      ; Nonzero $1FAF skips the sequence.
00:C428   8   8   LDA $1FB2
00:C42B   8   8   BIT #$20
00:C42D   8   8   BNE $00:C431      ; A set $20 in $1FB2 records an earlier visit.
00:C42F   8   8   SEC               ; Carry set identifies the first qualifying entry.
00:C430   8   8   RTS
```

### 00:C431

Reject the extra phase.

```asm
; Source    M   X   Instruction       Interpretation
00:C431   8   8   CLC               ; Clear carry for ordinary entry.
00:C432   8   8   RTS
```

### 00:C38F

Five timed steps precede active input on the first qualifying visit.

```asm
; Source    M   X   Instruction       Interpretation
00:C38F   8   8   LDX $02
00:C391   8   8   JMP ($C394,X)     ; Offsets 0, 2, 4, 6 and 8 select the five handlers.
```

### 00:C39E

Record the first qualifying visit and start its delay.

```asm
; Source    M   X   Instruction       Interpretation
00:C39E   8   8   LDA #$20
00:C3A0   8   8   TSB $1FB2         ; Set bit 5 of $1FB2, distinct from $1FB0 used after a stage.
00:C3A3   8   8   LDA #$50
00:C3A5   8   8   STA $26           ; Start at 80.
00:C3A7   8   8   LDA #$02
00:C3A9   8   8   STA $02           ; Select step two.
00:C3AB   8   8   RTS
```

### 00:C3AC

Count down 80 visits before changing steps.

```asm
; Source    M   X   Instruction       Interpretation
00:C3AC   8   8   DEC $26
00:C3AE   8   8   BNE $00:C3BE      ; Return until the timer reaches zero.
00:C3B0   8   8   LDA #$48
00:C3B2   8   8   JSL $01802B       ; Issue the transition request.
00:C3B6   8   8   LDA #$3C
00:C3B8   8   8   STA $26           ; Start at 60.
00:C3BA   8   8   LDA #$04
00:C3BC   8   8   STA $02           ; Select step four.
00:C3BE   8   8   RTS
```

### 00:C3BF

Step four alternates paired scroll words according to timer bit one.

```asm
; Source    M   X   Instruction       Interpretation
00:C3BF   8   8   LDA $26
00:C3C1   8   8   BIT #$02
00:C3C3   8   8   REP #$20
00:C3C5  16   8   BEQ $00:C3D2      ; REP changes M without changing the preceding BIT result.
00:C3C7  16   8   LDA #$0002
00:C3CA  16   8   STA $00B7         ; Set both words to two on the set-bit path.
00:C3CD  16   8   STA $00BB
00:C3D0  16   8   BRA $00:C3D8      ; Rejoin with word accumulator.
```

### 00:C3D2

Finish step four after 60 updates.

```asm
; Source    M   X   Instruction       Interpretation
00:C3D2  16   8   STZ $00B7         ; The clear-bit path writes zero to both words.
00:C3D5  16   8   STZ $00BB
00:C3D8  16   8   SEP #$20          ; Narrow A after both paths.
00:C3DA   8   8   LDA $26
00:C3DC   8   8   AND #$01
00:C3DE   8   8   BNE $00:C3EA      ; Odd values skip the two calls.
00:C3E0   8   8   LDA #$23
00:C3E2   8   8   JSL $01802B       ; Issue the event request.
00:C3E6   8   8   JSL $0386E9       ; Run the companion helper on even values.
00:C3EA   8   8   DEC $26
00:C3EC   8   8   BNE $00:C3F6      ; Wait for the decrement to reach zero.
00:C3EE   8   8   LDA #$78
00:C3F0   8   8   STA $26           ; Load 120.
00:C3F2   8   8   LDA #$06
00:C3F4   8   8   STA $02           ; Enter step six.
00:C3F6   8   8   RTS
```

### 00:C3F7

Step six defers the earlier request.

```asm
; Source    M   X   Instruction       Interpretation
00:C3F7   8   8   LDA $26
00:C3F9   8   8   CMP #$74
00:C3FB   8   8   BNE $00:C403      ; Only the pre-decrement value 116 triggers this request.
00:C3FD   8   8   LDA #$00
00:C3FF   8   8   JSL $03807D       ; Pass index zero, deferred by the gate in phase two.
00:C403   8   8   DEC $26
00:C405   8   8   BNE $00:C40F      ; Wait until the timer expires.
00:C407   8   8   LDA #$50
00:C409   8   8   STA $26           ; Seed the last 80 updates.
00:C40B   8   8   LDA #$08
00:C40D   8   8   STA $02           ; Advance to step eight.
00:C40F   8   8   RTS
```

### 00:C410

Finish the optional phase.

```asm
; Source    M   X   Instruction       Interpretation
00:C410   8   8   DEC $26
00:C412   8   8   BNE $00:C41C      ; Return until the last delay expires.
00:C414   8   8   LDA #$0A
00:C416   8   8   STA $01           ; Select active phase $0A and clear both substates.
00:C418   8   8   STZ $02
00:C41A   8   8   STZ $03
00:C41C   8   8   RTS
```

### 00:C433

Phase-eight table entry.

```asm
; Source    M   X   Instruction       Interpretation
00:C433   8   8   RTS               ; Return without changing state. The observed paths select six or ten directly.
```

### 00:C434

Update the cursor and map before reading confirmation or direction.

```asm
; Source    M   X   Instruction       Interpretation
00:C434   8   8   SEP #$20          ; M8 is explicit. The first two helpers each start with SEP #$30.
00:C436   8   8   JSL $0380C8       ; Update main cursor using the existing selection.
00:C43A   8   8   JSL $03810B       ; Process the second cursor if the map latch permits.
00:C43E   8   8   JSL $03815A       ; Service the map, which can change $1EBF before the confirmation test.
00:C442   8   8   JSL $03822D       ; Update the $0D98 record.
00:C446   8   8   JSL $0384B1       ; Run the optional record update.
00:C44A   8   8   JSL $038000       ; Read selector input.
00:C44E   8   8   BNE $00:C48E      ; Z clear means confirmation and skips movement filtering.
00:C450   8   8   LDA $29
00:C452   8   8   CMP $2A
00:C454   8   8   BEQ $00:C487      ; An unchanged offset is simply republished.
00:C456   8   8   LDA $2C
00:C458   8   8   CMP #$08
00:C45A   8   8   BCS $00:C472      ; With eight flags use the map-state branch.
00:C45C   8   8   LDA $29
00:C45E   8   8   CMP #$3F
00:C460   8   8   BNE $00:C481      ; With fewer than eight, only $3F needs correction.
00:C462   8   8   CMP $2A
00:C464   8   8   BCS $00:C46B      ; Compare proposed and previous offsets independently of the direction bit.
00:C466   8   8   SEC
00:C467   8   8   SBC #$09          ; A lower proposal skips back to $36.
00:C469   8   8   BRA $00:C46E      ; Store the corrected offset.
```

### 00:C46B

Skip the unavailable lower center forward.

```asm
; Source    M   X   Instruction       Interpretation
00:C46B   8   8   CLC
00:C46C   8   8   ADC #$09          ; Advance from $3F to $48.
00:C46E   8   8   STA $29           ; Save either corrected offset.
00:C470   8   8   BRA $00:C481      ; Commit cursor change.
```

### 00:C472

Request a map state when all eight are present.

```asm
; Source    M   X   Instruction       Interpretation
00:C472   8   8   LDA $29
00:C474   8   8   CMP #$3F
00:C476   8   8   BNE $00:C47C      ; Offsets other than $3F request four.
00:C478   8   8   LDA #$02
00:C47A   8   8   BRA $00:C47E      ; At $3F request two.
```

### 00:C47C

Publish the accepted cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:C47C   8   8   LDA #$04
00:C47E   8   8   STA $1E99         ; Write map state at $1E98 plus one. The next map update can override this value.
00:C481   8   8   STZ $26           ; Reset selector timer.
00:C483   8   8   LDA $29
00:C485   8   8   STA $2A           ; Update prior accepted offset.
00:C487   8   8   STA $0DCC         ; Copy the offset to $0DCC and $0E0E, including when unchanged.
00:C48A   8   8   STA $0E0E
00:C48D   8   8   RTS
```

### 00:C48E

Check whether confirmation must first latch the map.

```asm
; Source    M   X   Instruction       Interpretation
00:C48E   8   8   LDA $2C
00:C490   8   8   CMP #$08
00:C492   8   8   BNE $00:C4AD      ; Counts other than eight reach the record lookup immediately.
00:C494   8   8   LDA $1EBF
00:C497   8   8   BNE $00:C4AD      ; A nonzero map latch also permits lookup on this input.
00:C499   8   8   LDA $29
00:C49B   8   8   CMP #$3F
00:C49D   8   8   BEQ $00:C4A3      ; Lower center requests the negative endpoint.
00:C49F   8   8   LDA #$01
00:C4A1   8   8   BRA $00:C4A5      ; Other positions request the positive endpoint.
```

### 00:C4A3

The zero-latch branch commits only an endpoint.

```asm
; Source    M   X   Instruction       Interpretation
00:C4A3   8   8   LDA #$FF
00:C4A5   8   8   STA $1EBF         ; Store $01 or $FF in the map record.
00:C4A8   8   8   STZ $1EC1         ; Clear its movement byte.
00:C4AB   8   8   BRA $00:C481      ; Return through cursor publication without writing a stage ID.
```

### 00:C4AD

Accept an ordinary stage record.

```asm
; Source    M   X   Instruction       Interpretation
00:C4AD   8   8   LDX $29
00:C4AF   8   8   LDA $9C0C,X       ; Read the ninth byte of the $06:9C04 record indexed by cursor byte offset.
00:C4B2   8   8   BMI $00:C4BE      ; Negative values select special records.
00:C4B4   8   8   STA $1FAE         ; Write direct stage ID.
00:C4B7   8   8   LDA #$01
00:C4B9   8   8   STA $1EBF         ; Latch the ordinary endpoint.
00:C4BC   8   8   BRA $00:C4F5      ; Commit the selected stage.
```

### 00:C4BE

Upper center toggles while lower center selects a route.

```asm
; Source    M   X   Instruction       Interpretation
00:C4BE   8   8   CMP #$FF
00:C4C0   8   8   BEQ $00:C4CF      ; Only $FF proceeds to progress mapping.
00:C4C2   8   8   LDA $2B
00:C4C4   8   8   EOR #$FF
00:C4C6   8   8   STA $2B           ; The $80 record complements the toggle and remains in phase $0A.
00:C4C8   8   8   LDA #$1F
00:C4CA   8   8   JSL $01802B       ; Issue the request without saving the cursor or changing the stage.
00:C4CE   8   8   RTS
```

### 00:C4CF

Resolve lower center from progression.

```asm
; Source    M   X   Instruction       Interpretation
00:C4CF   8   8   LDA #$FF
00:C4D1   8   8   STA $1EBF         ; Latch the negative endpoint.
00:C4D4   8   8   LDA $1FAF
00:C4D7   8   8   CMP #$04
00:C4D9   8   8   BCC $00:C4DF      ; Progress below four uses the additive route.
00:C4DB   8   8   LDA #$05
00:C4DD   8   8   BRA $00:C4E2      ; Larger values select stage five directly.
```

### 00:C4DF

Commit a stage separately from the saved cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:C4DF   8   8   CLC
00:C4E0   8   8   ADC #$0A          ; Progress zero through three selects $0A through $0D.
00:C4E2   8   8   STA $1FAE         ; Store the proposed stage.
00:C4E5   8   8   CMP #$0B
00:C4E7   8   8   BNE $00:C4F5      ; Only the $0B case checks the destruction flag.
00:C4E9   8   8   LDA $1FD8
00:C4EC   8   8   BIT #$10
00:C4EE   8   8   BNE $00:C4F5      ; A set $10 in $1FD8 preserves $0B.
00:C4F0   8   8   LDA #$0E
00:C4F2   8   8   STA $1FAE         ; Otherwise substitute event stream $0E.
00:C4F5   8   8   LDA #$0C
00:C4F7   8   8   STA $01           ; Select exit phase $0C.
00:C4F9   8   8   STZ $02           ; Reset both subordinate bytes.
00:C4FB   8   8   STZ $03
00:C4FD   8   8   LDA $29
00:C4FF   8   8   STA $1FD6         ; Retain the undecoded cursor offset for next visit.
00:C502   8   8   LDA #$1D
00:C504   8   8   JSL $01802B       ; Issue confirmation request after committing selection.
00:C508   8   8   RTS
```

### 00:8038

Establish the data bank used by stage and inventory lookup tables.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06          ; Load bank six at reset.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR $06. Indirect program dispatch still uses its code bank.
```

### 03:8000

Confirmation has priority over all movement bits.

```asm
; Source    M   X   Instruction       Interpretation
03:8000   8   8   LDA $00AD         ; Read the byte at $00AD from the selector direct page context.
03:8003   8   8   BIT #$D0
03:8005   8   8   BEQ $03:8008      ; Continue only when no $D0 bit is set.
03:8007   8   8   RTL               ; Return Z clear without changing the cursor.
```

### 03:8008

Process up first.

```asm
; Source    M   X   Instruction       Interpretation
03:8008   8   8   LDA $00AD
03:800B   8   8   BIT #$08
03:800D   8   8   BEQ $03:801B      ; No up bit permits the down test.
03:800F   8   8   LDA $29
03:8011   8   8   SEC
03:8012   8   8   SBC #$2D          ; Subtract one five-column row of nine-byte records.
03:8014   8   8   BPL $03:8058      ; Nonnegative result is already in range.
03:8016   8   8   CLC
03:8017   8   8   ADC #$5A          ; Wrap by the full 90-byte table length.
03:8019   8   8   BRA $03:8058      ; Store the new offset.
```

### 03:801B

Process down second.

```asm
; Source    M   X   Instruction       Interpretation
03:801B   8   8   BIT #$04
03:801D   8   8   BEQ $03:802C      ; With down clear test horizontal movement.
03:801F   8   8   LDA $29
03:8021   8   8   CLC
03:8022   8   8   ADC #$2D          ; Add one row.
03:8024   8   8   CMP #$5A
03:8026   8   8   BCC $03:8058      ; Keep the offset if below the end.
03:8028   8   8   SBC #$5A          ; Carry is set by CMP on the wrap path, so subtraction removes exactly $5A.
03:802A   8   8   BRA $03:8058      ; Join cursor update.
```

### 03:802C

Left takes precedence over right.

```asm
; Source    M   X   Instruction       Interpretation
03:802C   8   8   BIT #$02
03:802E   8   8   BEQ $03:8042      ; Test right only if left is clear.
03:8030   8   8   LDA $29
03:8032   8   8   BEQ $03:803D      ; At the first upper column use the wrap branch.
03:8034   8   8   CMP #$2D
03:8036   8   8   BEQ $03:803D      ; The first lower column also wraps.
03:8038   8   8   SEC
03:8039   8   8   SBC #$09          ; Move left one record.
03:803B   8   8   BRA $03:8058      ; Store the new offset.
```

### 03:803D

Wrap left within a row.

```asm
; Source    M   X   Instruction       Interpretation
03:803D   8   8   CLC
03:803E   8   8   ADC #$24          ; Add four columns to reach the last record in this row.
03:8040   8   8   BRA $03:8058      ; Join cursor update.
```

### 03:8042

Move right if no earlier bit won.

```asm
; Source    M   X   Instruction       Interpretation
03:8042   8   8   BIT #$01
03:8044   8   8   BEQ $03:8060      ; With no direction, return Z set without an event.
03:8046   8   8   LDA $29
03:8048   8   8   CMP #$24
03:804A   8   8   BEQ $03:8055      ; Wrap from the last upper record.
03:804C   8   8   CMP #$51
03:804E   8   8   BEQ $03:8055      ; Wrap from the last lower record.
03:8050   8   8   CLC
03:8051   8   8   ADC #$09          ; Move right by one record.
03:8053   8   8   BRA $03:8058      ; Store the new offset.
```

### 03:8055

Return a non-confirmation result.

```asm
; Source    M   X   Instruction       Interpretation
03:8055   8   8   SEC
03:8056   8   8   SBC #$24          ; Right-wrap subtracts four columns.
03:8058   8   8   STA $29           ; Write the proposed record offset before the caller applies its $3F filter.
03:805A   8   8   LDA #$1C
03:805C   8   8   JSL $01802B       ; Issue the movement request.
03:8060   8   8   SEP #$02          ; Explicitly set Z for movement and idle.
03:8062   8   8   RTL
```

### 03:80C8

Main cursor record wrapper.

```asm
; Source    M   X   Instruction       Interpretation
03:80C8   8   8   SEP #$30          ; Establish byte modes.
03:80CA   8   8   PHD
03:80CB   8   8   PEA $0D18
03:80CE   8   8   PLD               ; Direct page is $0D18 for this child.
03:80CF   8   8   LDX $01
03:80D1   8   8   JSR ($80D6,X)     ; Byte offset two selects its coordinate reader.
03:80D4   8   8   PLD               ; Restore selector direct page.
03:80D5   8   8   RTL
```

### 03:80F1

Main cursor coordinate lookup.

```asm
; Source    M   X   Instruction       Interpretation
03:80F1   8   8   LDX $1E81         ; Read the current cursor offset rather than a resolved stage number.
03:80F4   8   8   REP #$20
03:80F6  16   8   LDA $9C04,X       ; Read the first word at $06:9C04 plus the cursor offset.
03:80F9  16   8   STA $05           ; Write the first X coordinate.
03:80FB  16   8   LDA $9C06,X       ; Read the second word.
03:80FE  16   8   STA $08           ; Write the first Y coordinate.
03:8100  16   8   SEP #$20
03:8102   8   8   JSL $04B94A       ; Update the child sequence.
03:8106   8   8   JSL $02D636       ; Submit this cursor.
03:810A   8   8   RTS
```

### 03:810B

Second cursor record wrapper.

```asm
; Source    M   X   Instruction       Interpretation
03:810B   8   8   SEP #$30          ; Establish byte modes.
03:810D   8   8   PHD
03:810E   8   8   PEA $0D58
03:8111   8   8   PLD               ; Use child direct page $0D58.
03:8112   8   8   LDA $1EBF
03:8115   8   8   BEQ $03:811C      ; A zero endpoint latch skips this cursor.
03:8117   8   8   LDX $01
03:8119   8   8   JSR ($811E,X)     ; Offset two selects the second coordinate reader.
03:811C   8   8   PLD               ; Restore selector direct page.
03:811D   8   8   RTL
```

### 03:8139

Second cursor coordinate lookup.

```asm
; Source    M   X   Instruction       Interpretation
03:8139   8   8   LDX $1E81
03:813C   8   8   LDA $9C0C,X       ; Read the ninth byte before the coordinate words.
03:813F   8   8   CMP #$80
03:8141   8   8   BEQ $03:8159      ; Skip the upper center record with code $80.
03:8143   8   8   REP #$20
03:8145  16   8   LDA $9C08,X       ; Read the third word.
03:8148  16   8   STA $05           ; Write the second X coordinate.
03:814A  16   8   LDA $9C0A,X       ; Read the fourth word.
03:814D  16   8   STA $08           ; Write the second Y coordinate.
03:814F  16   8   SEP #$20
03:8151   8   8   JSL $04B94A       ; Update its sequence.
03:8155   8   8   JSL $02D636       ; Submit the secondary cursor.
03:8159   8   8   RTS
```

### 03:815A

Map service runs before the confirmation test.

```asm
; Source    M   X   Instruction       Interpretation
03:815A   8   8   PHD
03:815B   8   8   PEA $1E98
03:815E   8   8   PLD               ; Install map direct page $1E98.
03:815F   8   8   LDA $27
03:8161   8   8   BEQ $03:8167      ; A zero latch leaves the current phase untouched.
03:8163   8   8   LDA #$08
03:8165   8   8   STA $01           ; A nonzero latch forces state eight before dispatch.
03:8167   8   8   LDX $01
03:8169   8   8   JSR ($817A,X)     ; Five words cover offsets zero through eight.
03:816C   8   8   REP #$20
03:816E  16   8   LDA $08
03:8170  16   8   AND #$01FF        ; Restrict the position to its low nine bits.
03:8173  16   8   STA $00B7         ; Publish a scroll shadow at $00B7.
03:8176  16   8   SEP #$20
03:8178   8   8   PLD               ; Restore selector direct page.
03:8179   8   8   RTL
```

### 03:8184

Map initialization can satisfy the latch in the same update.

```asm
; Source    M   X   Instruction       Interpretation
03:8184   8   8   REP #$20
03:8186  16   8   STZ $00B7         ; Zero the published position.
03:8189  16   8   STZ $05
03:818B  16   8   LDA #$0200
03:818E  16   8   STA $08           ; Start at internal position $0200.
03:8190  16   8   SEP #$20
03:8192   8   8   LDA #$01
03:8194   8   8   STA $27           ; Set map +$27, absolute $1EBF, to one before the input reader.
03:8196   8   8   STZ $29           ; Clear movement and comparison bytes.
03:8198   8   8   STZ $2A
03:819A   8   8   STZ $2B
03:819C   8   8   LDA $1E84
03:819F   8   8   CMP #$08
03:81A1   8   8   BCC $03:81A3      ; The branch target equals fallthrough. Both results install the same next state.
03:81A3   8   8   LDA #$02
03:81A5   8   8   STA $01           ; Set state two.
03:81A7   8   8   RTS
```

### 03:81A8

Wait for lower center with zero latch.

```asm
; Source    M   X   Instruction       Interpretation
03:81A8   8   8   LDA $1E81
03:81AB   8   8   CMP #$3F
03:81AD   8   8   BEQ $03:81B0      ; Only offset $3F proceeds to a state change.
03:81AF   8   8   RTS
```

### 03:81B0

Request movement toward the alternate endpoint.

```asm
; Source    M   X   Instruction       Interpretation
03:81B0   8   8   LDA #$04
03:81B2   8   8   STA $01           ; Set map state four.
03:81B4   8   8   RTS
```

### 03:81B5

Decrease map position while lower center remains selected.

```asm
; Source    M   X   Instruction       Interpretation
03:81B5   8   8   LDA #$01
03:81B7   8   8   STA $29           ; Mark motion active.
03:81B9   8   8   LDA $2A
03:81BB   8   8   STA $2B           ; Save the previous comparison byte.
03:81BD   8   8   LDA $1E81
03:81C0   8   8   CMP #$3F
03:81C2   8   8   BNE $03:81DD      ; Leaving lower center selects the reverse direction.
03:81C4   8   8   REP #$20
03:81C6  16   8   LDA $08
03:81C8  16   8   CMP #$0100
03:81CB  16   8   BEQ $03:81D4      ; Equality at $0100 finishes movement before another subtraction.
03:81CD  16   8   DEC A
03:81CE  16   8   DEC A
03:81CF  16   8   STA $08           ; Decrease by two and return to byte mode.
03:81D1  16   8   SEP #$20
03:81D3   8   8   RTS
```

### 03:81D4

Finish at the alternate endpoint.

```asm
; Source    M   X   Instruction       Interpretation
03:81D4  16   8   SEP #$20
03:81D6   8   8   STZ $29           ; Clear movement.
03:81D8   8   8   LDA #$FF
03:81DA   8   8   STA $27           ; Store negative latch $FF.
03:81DC   8   8   RTS
```

### 03:81DD

Reverse toward the ordinary endpoint.

```asm
; Source    M   X   Instruction       Interpretation
03:81DD   8   8   LDA #$06
03:81DF   8   8   STA $01           ; Set map state six.
03:81E1   8   8   RTS
```

### 03:81E2

Increase map position unless the cursor returns to lower center.

```asm
; Source    M   X   Instruction       Interpretation
03:81E2   8   8   LDA #$01
03:81E4   8   8   STA $29           ; Mark motion active.
03:81E6   8   8   LDA $2A
03:81E8   8   8   STA $2B           ; Save the previous comparison byte.
03:81EA   8   8   LDA $1E81
03:81ED   8   8   CMP #$3F
03:81EF   8   8   BEQ $03:820E      ; Returning to lower center reverses direction.
03:81F1   8   8   REP #$20
03:81F3  16   8   LDA $08
03:81F5  16   8   CMP #$0200
03:81F8  16   8   BEQ $03:8201      ; Equality at $0200 ends movement.
03:81FA  16   8   INC A
03:81FB  16   8   INC A
03:81FC  16   8   STA $08           ; Increase by two.
03:81FE  16   8   SEP #$20
03:8200   8   8   RTS
```

### 03:8201

Finish at the ordinary endpoint.

```asm
; Source    M   X   Instruction       Interpretation
03:8201  16   8   SEP #$20
03:8203   8   8   STZ $29           ; Clear movement.
03:8205   8   8   LDA #$01
03:8207   8   8   STA $27           ; Store positive latch one.
03:8209   8   8   LDA #$02
03:820B   8   8   STA $01           ; Set map state two.
03:820D   8   8   RTS
```

### 03:820E

Reverse toward lower center.

```asm
; Source    M   X   Instruction       Interpretation
03:820E   8   8   LDA #$04
03:8210   8   8   STA $01           ; Set map state four.
03:8212   8   8   RTS
```

### 03:8213

Force the ordinary endpoint for a positive latch.

```asm
; Source    M   X   Instruction       Interpretation
03:8213   8   8   LDA #$FF
03:8215   8   8   STA $2B           ; Invalidate the prior comparison with $FF.
03:8217   8   8   LDA $27           ; The byte load supplies N. REP widens A without changing N.
03:8219   8   8   REP #$20
03:821B  16   8   BMI $03:8224      ; A negative latch selects the other endpoint.
03:821D  16   8   LDA #$0200
03:8220  16   8   STA $08           ; Positive latch gives $0200, published as zero after masking.
03:8222  16   8   BRA $03:8229      ; Join byte-mode return.
```

### 03:8224

Force the alternate endpoint for a negative latch.

```asm
; Source    M   X   Instruction       Interpretation
03:8224  16   8   LDA #$0100
03:8227  16   8   STA $08           ; Use $0100.
03:8229  16   8   SEP #$20          ; Restore byte A.
03:822B   8   8   RTS
```

### 00:C510

Exit phase keeps four record services and omits input.

```asm
; Source    M   X   Instruction       Interpretation
00:C510   8   8   JSL $0380C8       ; Update the main cursor.
00:C514   8   8   JSL $03810B       ; Service the secondary cursor.
00:C518   8   8   JSL $03815A       ; Update the map.
00:C51C   8   8   JSL $03822D       ; Update the dependent record.
00:C520   8   8   LDX $02
00:C522   8   8   JMP ($C525,X)     ; Four word entries select exit substates 0, 2, 4 and 6.
```

### 00:C52D

Initialize the exit sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:C52D   8   8   SEP #$30          ; Explicitly use byte registers.
00:C52F   8   8   LDA #$02
00:C531   8   8   STA $26           ; Seed a two-update divider.
00:C533   8   8   LDA #$0E
00:C535   8   8   STA $28           ; Initial descending value is 14.
00:C537   8   8   LDA #$08
00:C539   8   8   STA $27           ; Seed eight pairs of changes.
00:C53B   8   8   LDA #$17
00:C53D   8   8   STA $00C1         ; Set the control shadow and initialize $C9 and $CA.
00:C540   8   8   STZ $00C9
00:C543   8   8   LDA #$3F
00:C545   8   8   STA $00CA
00:C548   8   8   LDA #$02
00:C54A   8   8   STA $02           ; Advance to substate two.
00:C54C   8   8   STZ $03           ; Clear the next substate byte.
00:C54E   8   8   RTS
```

### 00:C54F

First update of each pair.

```asm
; Source    M   X   Instruction       Interpretation
00:C54F   8   8   LDA #$1F
00:C551   8   8   STA $00CB         ; Write $1F into the three consecutive shadow bytes.
00:C554   8   8   STA $00CC
00:C557   8   8   STA $00CD
00:C55A   8   8   LDA #$04
00:C55C   8   8   STA $02           ; Switch to step four.
00:C55E   8   8   RTS
```

### 00:C55F

Second update of each pair.

```asm
; Source    M   X   Instruction       Interpretation
00:C55F   8   8   STZ $00CB         ; Clear all three shadow bytes.
00:C562   8   8   STZ $00CC
00:C565   8   8   STZ $00CD
00:C568   8   8   DEC $27           ; Decrement only here, once per pair.
00:C56A   8   8   BEQ $00:C571      ; Exit the alternating loop on the eighth decrement.
00:C56C   8   8   LDA #$02
00:C56E   8   8   STA $02           ; Otherwise repeat from step two.
00:C570   8   8   RTS
```

### 00:C571

Switch from the eight pairs to the descending transition.

```asm
; Source    M   X   Instruction       Interpretation
00:C571   8   8   STZ $00C9         ; Reset the other two control bytes.
00:C574   8   8   STZ $00CA
00:C577   8   8   PEA $0000
00:C57A   8   8   PLD               ; Install direct page zero for the helper.
00:C57B   8   8   LDA #$08
00:C57D   8   8   JSR $81C0         ; Call with argument eight.
00:C580   8   8   PEA $1E58
00:C583   8   8   PLD               ; Restore selector direct page.
00:C584   8   8   LDY #$04
00:C586   8   8   JSR $8561         ; Begin the next transition with Y equal to four.
00:C589   8   8   LDA #$06
00:C58B   8   8   STA $02           ; Enter step six.
00:C58D   8   8   RTS
```

### 00:C58E

Throttle the last transition.

```asm
; Source    M   X   Instruction       Interpretation
00:C58E   8   8   DEC $26
00:C590   8   8   BEQ $00:C593      ; Only every second visit reaches the write.
00:C592   8   8   RTS
```

### 00:C593

Write the current value before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
00:C593   8   8   LDA #$02
00:C595   8   8   STA $26           ; Reload the divider.
00:C597   8   8   LDA $28
00:C599   8   8   STA $00B4         ; Publish 14 down to zero inclusive.
00:C59C   8   8   DEC A
00:C59D   8   8   STA $28           ; Keep the decremented byte.
00:C59F   8   8   BMI $00:C5A2      ; After publishing zero, the stored $FF reaches handoff on this very visit.
00:C5A1   8   8   RTS
```

### 00:C5A2

Leave Stage Select through main mode two.

```asm
; Source    M   X   Instruction       Interpretation
00:C5A2   8   8   SEP #$30          ; Use byte registers for each mode field.
00:C5A4   8   8   INC $00D1         ; Two increments move main mode from zero to two.
00:C5A7   8   8   INC $00D1
00:C5AA   8   8   STZ $00D2         ; Reset all four subordinate bytes through $D5.
00:C5AD   8   8   STZ $00D3
00:C5B0   8   8   STZ $00D4
00:C5B3   8   8   STZ $00D5
00:C5B6   8   8   LDA #$51
00:C5B8   8   8   STA $2107         ; Restore the register setting at $2107 before returning.
00:C5BB   8   8   RTS
```

### 00:9A40

Stage preparation uses a separate three-word dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:9A40   8   8   LDX $D2
00:9A42   8   8   JMP ($9A45,X)     ; Step zero checks inventory, two runs an optional sequence and four prepares the selected stage.
```

### 00:9A4B

Bypass the optional sequence for stage zero or a previously acquired stage weapon.

```asm
; Source    M   X   Instruction       Interpretation
00:9A4B   8   8   STZ $1FD5         ; Reset $1FD5 on each selection.
00:9A4E   8   8   LDX $1FAE
00:9A51   8   8   BNE $00:9A5D      ; Nonzero stage IDs require the table test.
00:9A53   8   8   LDA #$01
00:9A55   8   8   STA $1FD5         ; Set the flag that also skips the later stage-completion sequence.
00:9A58   8   8   LDA #$04
00:9A5A   8   8   STA $D2           ; Select step four directly.
00:9A5C   8   8   RTS
```

### 00:9A5D

First entries to eligible stages can take the optional route.

```asm
; Source    M   X   Instruction       Interpretation
00:9A5D   8   8   LDA $891D,X       ; The fifteen-byte table at $06:891D contains one only for stages one to eight.
00:9A60   8   8   BEQ $00:9A53      ; Zero returns to the bypass path.
00:9A62   8   8   JSR $A49D         ; Rebuild the inventory mask.
00:9A65   8   8   LDX $1FAE
00:9A68   8   8   AND $892C,X       ; AND with the byte at $06:892C plus stage ID.
00:9A6B   8   8   BNE $00:9A53      ; A set matching ownership bit bypasses the sequence.
00:9A6D   8   8   LDA #$02
00:9A6F   8   8   STA $D2           ; Otherwise select step two with $1FD5 still clear.
00:9A71   8   8   RTS
```

### 00:9A72

Run the optional stage entry.

```asm
; Source    M   X   Instruction       Interpretation
00:9A72   8   8   JMP $BECE         ; Tail-call its own controller.
```

### 00:BECE

Optional stage sequence checks input after updating two actor pools.

```asm
; Source    M   X   Instruction       Interpretation
00:BECE   8   8   PHD
00:BECF   8   8   PEA $0D18
00:BED2   8   8   PLD               ; Use record $0D18 as direct page.
00:BED3   8   8   LDX $00D3
00:BED6   8   8   JSR ($BF03,X)     ; Dispatch ten even steps through $12.
00:BED9   8   8   PLD               ; Restore the caller page.
00:BEDA   8   8   JSR $DCC0         ; Run the ordinary actor pass.
00:BEDD   8   8   JSR $DB07         ; Run the smaller record pass.
00:BEE0   8   8   LDA $00D3
00:BEE3   8   8   CMP #$04
00:BEE5   8   8   BCC $00:BEFC      ; Before step four, ignore the skip test.
00:BEE7   8   8   CMP #$12
00:BEE9   8   8   BCS $00:BEFC      ; Step $12 and above also ignore it.
00:BEEB   8   8   LDA $00A9
00:BEEE   8   8   AND #$D0
00:BEF0   8   8   BEQ $00:BEFC      ; During steps four through $10, require a $D0 bit in $00A9.
00:BEF2   8   8   LDA #$01
00:BEF4   8   8   STA $0D4D         ; Set the timer at $0D18 plus $35 to one.
00:BEF7   8   8   LDA #$12
00:BEF9   8   8   STA $00D3         ; Select the final step $12.
00:BEFC   8   8   PEA $0000
00:BEFF   8   8   PLD               ; Restore direct page zero.
00:BF00   8   8   JMP $DD59         ; Continue through the common pass.
```

### 00:C1D6

Optional entry returns to preparation step four.

```asm
; Source    M   X   Instruction       Interpretation
00:C1D6   8   8   DEC $35
00:C1D8   8   8   BNE $00:C1FE      ; Countdown still active continues through the child service.
00:C1DA   8   8   LDY #$04
00:C1DC   8   8   JSR $8561         ; Run the transition helper.
00:C1DF   8   8   PEA $0000
00:C1E2   8   8   PLD               ; Install direct page zero.
00:C1E3   8   8   JSR $8641         ; Complete the reset.
00:C1E6   8   8   PEA $0D18
00:C1E9   8   8   PLD               ; Restore the sequence record.
00:C1EA   8   8   LDA $0D3E
00:C1ED   8   8   STA $1FAE         ; Restore the stage ID from $0D3E.
00:C1F0   8   8   LDA #$04
00:C1F2   8   8   STA $00D2         ; Set the next preparation step to four.
00:C1F5   8   8   STZ $00D3         ; Clear $D3 through $D5.
00:C1F8   8   8   STZ $00D4
00:C1FB   8   8   STZ $00D5
00:C1FE   8   8   JSL $02D636       ; Service the record.
00:C202   8   8   RTS
```

### 00:9A75

Prepare the selected stage and enter main mode four.

```asm
; Source    M   X   Instruction       Interpretation
00:9A75   8   8   STZ $1FB5         ; Start checkpoint selector at zero.
00:9A78   8   8   LDA $1FB3
00:9A7B   8   8   BEQ $00:9A82      ; A zero $1FB3 preserves zero.
00:9A7D   8   8   LDA #$04
00:9A7F   8   8   STA $1FB5         ; Otherwise set the checkpoint selector to four.
00:9A82   8   8   JSR $A3BC         ; Run stage setup.
00:9A85   8   8   LDA #$09
00:9A87   8   8   STA $00CF         ; Set the mode control byte.
00:9A8A   8   8   LDA #$01
00:9A8C   8   8   STA $7EFFC6       ; Write the work RAM flag.
00:9A90   8   8   LDX #$00
00:9A92   8   8   JSR $87D7         ; Call the shared helper with X zero.
00:9A95   8   8   LDX #$01
00:9A97   8   8   JSR $87D7         ; Repeat the shared helper with X one.
00:9A9A   8   8   JSR $85C5         ; Initialize display state.
00:9A9D   8   8   JSR $8841         ; Clear work records.
00:9AA0   8   8   JSR $8824         ; Run the next setup helper.
00:9AA3   8   8   JSR $86F5         ; Finish shared setup.
00:9AA6   8   8   LDY #$12
00:9AA8   8   8   JSL $01805B       ; Request the common banked resource.
00:9AAC   8   8   JSR $8162         ; Synchronize.
00:9AAF   8   8   LDX #$01
00:9AB1   8   8   JSR $87D7         ; Select the second helper index.
00:9AB4   8   8   LDY #$20
00:9AB6   8   8   JSR $B47A         ; Prepare the common group.
00:9AB9   8   8   JSR $8162         ; Synchronize again.
00:9ABC   8   8   LDA $1FAE
00:9ABF   8   8   CMP #$0E
00:9AC1   8   8   BNE $00:9AC5      ; Only selected $0E needs local substitution.
00:9AC3   8   8   LDA #$0B          ; Use $0B for this argument alone. The stored event stage remains $0E.
00:9AC5   8   8   ASL A
00:9AC6   8   8   CLC
00:9AC7   8   8   ADC #$04
00:9AC9   8   8   TAY               ; Y receives twice the adjusted ID plus four.
00:9ACA   8   8   JSR $B47A         ; Request the stage-specific group.
00:9ACD   8   8   LDA #$04
00:9ACF   8   8   STA $D1           ; Select stage-operation mode four.
00:9AD1   8   8   STZ $D2           ; Clear both initial state bytes.
00:9AD3   8   8   STZ $D3
00:9AD5   8   8   RTS
```

## Sources

- `docs/levels/native-stage-variants.md`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `XSharp.Tests/NativeStageExitTests.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `docs/parity/native-code/x3/x3-doppler-route.md`
- `docs/parity/native-code/x3/x3-shared-03807d.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-resource-worker.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-69.md`
- `tools/parity/test_x3_cursor_sources.py`

## Open questions

- The arrival at Stage Select and the earlier stage clear remain static in this review. No emulator timing or XSharp runtime comparison. Object creation conditions, the intervening player rise and all alternate scene branches were not traced here. The increment of $1F36 alone does not guarantee that bit 7 becomes set.
- All counts refer to visits to a state under uninterrupted dispatch. The 47 exit visits and the optional 341 phase-six visits do not establish video-frame counts. The source and repeat behavior of $00AD and the reachability of every zero-latch case are unverified.
- The X3 permutation in NativeStageExitRules matches the one-based slots derived from both ownership tables. CampaignGameManager.CompleteStage records a completed level, while OnNativePauseMenuExit loads a configured selection level. Those methods alone do not establish equivalence to the ROM selector, optional sequences or timers.
- The optional presentation has separate reviews in x3-actor-69 and x3-shared-00bf32. These tests start in the menu mode with admission supplied. They do not establish a path through every preceding screen or model physical display timing and interrupts.
- Regression. test_x3_select_history.py starts the main task at $00:9987 with $D0=2, $D1=0, $1FD3=1, D=0 and DBR=$06. This selects the menu without simulating the earlier clear. Supply one scheduler grant g at each $00:8106, run the copied transfer list consumers between grants, omit decompression interruptions, supply CX4 port storage and intercept $00:83D5/$00:84CA. These are counts within the CPU model. $00AD edges are supplied at $00:C44A after cursor, map and dependent updates. $00A9 is supplied separately at the later skip check.
- With no weapons and saved cursor zero, the six groups begin at g2,4,6,8,10,12. Y=$2E,$72,$40,$00,$20,$7A gives $37,$61,$3E,$0A,$0F,$5B. At g6 D=0 and $002C holds the count. The $00:C256 decision leaves $00B5 alone below eight, or installs $0100 and selects Y=$E0 at eight. A separate count test supplies the opposite value in $1E84. At g14 D=$1E58 for the four palette calls with Y=$001C,$0018,$00F6,$0002. The later $03:8063 count now updates $1E84.
- Using $00AD=$01,$04,$10 on g48,49,50 moves the cursor from 0 to 9 to 54 and confirms stage six. The first visit of $03:80C8 initializes the cursor record. Its position reader first sees 9 at g49 and then 54 at g50, before the confirmation. The key at $06:9C42 equals 6. $1FD6 receives the offset 54. $00:C522 visits substate 0 at g51, eight pairs of 2/4 at g52..67 and thirty 6s at g68..97. The presentation load at g110 selects $0F/$05 via $00:BF6D. Inject $00A9=$10 at the first allowed post-dispatch check, g156. The stage ID is back to 6 at g188, before stage setup.
- Source provenance. Y=$2E at $00:C244 sends $06:F3F1 to $06:F529. Resource $37 uses $06:F845 to $20:B70D for $5CE0 bytes. At g2, $00:B7AC and $00:B7EB respectively write 40 and 24 bytes in $7F:14E0..151F, and 186 and 326 in $7F:2100..22FF. SHA-256 values are checked immediately after this group and at each later use. At g116 the last $5F request uses the first 64 retained bytes. At g117 resource $D2 replaces them. At g121 the last $D2 request uses the other 512 retained bytes. Both intervals are identified by producer and access order, without choosing filler values or storing graphics.
- Two optional --complete controls start with saved cursor 54. Supply $1FB2=$21 to exclude the separate all-eight presentation. With only the stage-six slot owned, the first confirmation at g49 still selects 6 and preparation resumes at g97. With all eight, the alternative group at g6 uses $C4. The cursor becomes 63, the map latch $1EBF already reads 1 before confirmation at g56, $06:9C4B selects the lower center and $1FAF=0 gives stage 10 at g104. A single confirmation suffices here. Both controls bypass the later presentation, leave the menu histories intact and set $1FD5=1.
- Tests isolate both readers on ten supported rows. They supply child state two and stop animation and sprite submission at the call boundary. They do not establish the endpoint latch for every transition or explain the skipped source pair under tag $80.
