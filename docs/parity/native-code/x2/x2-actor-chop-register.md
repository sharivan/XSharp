# X2 — Chop Register state, room limits and projected contacts

X2 USA 637079014421563283cded6aeaa0604597b2e33c. Stage 05 events/native.json index 47 is a type 3 record with ID $08, subtype zero and integer coordinates (3704,392). The controller indexes bank $29 tables in byte offsets. The normal dispatcher establishes byte A and indexes. Branches shown with word A come from REP or the stated entry path. An exact variant-byte test can replace the actor in place before dispatch. The ordinary attack loop uses three families and a separate rotation mode. It reuses the same enemy record for all seven contact positions and restores all six position bytes after the scan. The attack routines here have no independent hostile projectile or parent pointer. On death the controller restores only three saved limits and invokes a shared item selector before retirement.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 slot, stride $40 | +$0A | 1 | ID $08 at placement. Variant four writes $68 for a subsequent dispatch in the same record. | `00:D221`, `29:8009` |
| Type 3 slot, stride $40 | +$01 | 1 | Main state offset zero for the opening, two for combat and four for death. | `29:800C`, `29:8011`, `29:8166`, `29:86F1` |
| Type 3 slot, stride $40 | +$02 | 1 | Even opening or combat family selector. | `29:8024`, `29:8173`, `29:81B0` |
| Type 3 slot, stride $40 | +$03 | 1 | Nested combat substate. | `29:8186`, `29:81C8`, `29:828C`, `29:8340` |
| Low WRAM | $1FAE | 1 | Variant selector. Equality to four replaces the actor. | `29:8000` |
| Low WRAM | $089B | 1 | Attack choice counter. The third selection skips the random draw and resets it. | `29:80B1`, `29:819C`, `29:81B5` |
| Actor at D | +$00 | 1 | Active flag used by the fifteen-slot enemy pass. Cleared on the final update. | `00:D1C9`, `00:DB5E` |
| Actor at D | +$0B | 1 | Retained subtype zero in the observed placement. The replacement dispatch masks off bit seven. | `29:BA44`, `29:BA46` |
| Actor at D | +$04 | 3 | X in 16.8 units. Offset +$05 holds the integer word temporarily replaced at each sample. All three bytes are restored. | `29:8649`, `29:86BA`, `29:8711` |
| Actor at D | +$07 | 3 | Y in 16.8 units with integer word at +$08. Temporary samples preserve the fraction. | `29:8652`, `29:86C5`, `29:8702`, `29:8708` |
| Actor at D | +$0E | 1 | Nonzero enables receiver tests. Entry sets one. | `29:8071`, `00:DB62` |
| Actor at D | +$10 | 2 | Reference vertical offset subtracted from the transformed sample. | `29:85E8`, `29:86C3` |
| Actor at D | +$12 | 1 | Death timer loaded with 255 on a negative hub result and decremented after the shared effect call. | `29:86F5`, `29:83D4` |
| Actor at D | +$13 | 1 | Vertical and horizontal direction index. In the Cx4 approach family the same byte receives part of the heading result. | `29:81E1`, `29:81EE`, `29:823D`, `29:82B1`, `29:8717` |
| Actor at D | +$14 | 2 | Heading supplied to command $10. Horizontal directions use $0000 and $0100. | `29:8245`, `29:84F6`, `29:82C0`, `29:8321` |
| Actor at D | +$16 | 1 | Auxiliary rotation dispatcher. Zero does nothing, one accelerates spin, two drives the common aimed ramp. | `29:81DD`, `29:829F`, `29:8400` |
| Actor at D | +$17 | 1 | Countdown shared by opening and active combat. The trigger conditions govern whether an update spends a tick. | `29:80EB`, `29:8191`, `29:81F6`, `29:8313`, `29:8337`, `29:838C` |
| Actor at D | +$18 | 1 | Spin direction determined once from player X and current center. | `29:841F`, `29:8431`, `29:8449` |
| Actor at D | +$19 | 1 | Auxiliary subphase, zero for initialization and one for the ramp. | `29:81DF`, `29:82A1`, `29:8433`, `29:846C` |
| Actor at D | +$1A | 6 | Three little-endian angle accumulators. Their high bytes contribute to the combined rotation. | `29:8785`, `29:8787`, `29:8789`, `29:879B`, `29:87A2`, `29:87A9` |
| Actor at D | +$20 | 2 | Near descriptor pointer assembled from $FC and $C0. With DB $06 the four bytes encode center (0,0) and radii (6,6). | `29:8079`, `29:807D` |
| Actor at D | +$22 | 3 | Combined rotation bytes written by projection. The regular dispatcher first uses this area for a saved coordinate pair. | `00:D215`, `00:D219`, `29:853E`, `29:8548`, `29:8552`, `29:867E` |
| Actor at D | +$26 | 1 | Contact damage of two used for the outer section. | `29:8081`, `29:86D6` |
| Actor at D | +$27 | 1 | Initial health 32. The hub helper reports lethal damage via a negative result. | `29:8075`, `29:86E0`, `29:86ED` |
| Actor at D | +$28 | 1 | Response row zero for indices two through zero, row six for six through three. | `29:86D0`, `29:86DE` |
| Actor at D | +$29 | 2 | First angular velocity word. | `29:878B`, `29:8799` |
| Actor at D | +$2D | 2 | Second angular velocity word. Mode two increases it by six and sets readiness only above $0800. | `29:8468`, `29:8487`, `29:8490`, `29:87A0` |
| Actor at D | +$31 | 2 | Reference horizontal offset. | `29:85E3`, `29:86B8` |
| Actor at D | +$33 | 3 | Base angles as three bytes. The third receives signed incremental turns. | `29:80B6`, `29:84AA`, `29:84BA`, `29:84CA` |
| Actor at D | +$36 | 3 | Anchor X in 16.8 units. Clamping adjusts only the integer portion at +$37. | `29:80D3`, `29:8727`, `29:872E`, `29:8735`, `29:8802` |
| Actor at D | +$39 | 3 | Anchor Y in 16.8 units. Clamping adjusts only the integer portion at +$3A. | `29:80D7`, `29:873F`, `29:8744`, `29:874B`, `29:8819` |
| Actor at D | +$3C | 2 | Third angular velocity. The high-byte write $FA starts the opening at -1536 units. | `29:80FC`, `29:8120`, `29:8451`, `29:87A7` |
| Actor at D | +$3E | 1 | Ready latch cleared when approach starts and set on ramp overshoot. | `29:82A3`, `29:82AA`, `29:8496` |
| Low WRAM | $0880 | 4 | Two target integer words copied from the player. Approach compares against the saved X. | `29:84D3`, `29:84DF`, `29:82E6` |
| Low WRAM | $0884 | 2 | Approach speed in subpixels, increasing by 32 to 608. | `29:82B3`, `29:82D1`, `29:82D4` |
| Low WRAM | $0888 | 1 | Third signed turn increment, usually -4 or +4 during combat. | `29:813B`, `29:836F`, `29:852B`, `29:84C7` |
| Low WRAM | $088B | 1 | Third turn duration. The common tail can decrement it during the request update. | `29:8136`, `29:8387`, `29:84C1`, `29:8530` |
| Low WRAM | $088C | 2 | Unsigned spin magnitude limited to $0800. | `29:8425`, `29:8446` |
| Low WRAM | $088E | 6 | Requested bounds saved as maximum X, maximum Y and minimum Y words in that order. There is no saved minimum X here. | `29:8044`, `29:804A`, `29:8050`, `29:83DF`, `29:83E5`, `29:83EB` |
| Low WRAM | $0894 | 2 | Projection scale. The word is cleared before the byte ramp reaches $48. | `29:80CE`, `29:8112`, `29:8690`, `29:8696` |
| Low WRAM | $0897 | 1 | Descending index six through zero for seven samples. | `29:865D`, `29:8668`, `29:86C9`, `29:86FC` |
| Low WRAM | $089A | 1 | Thirty-update hub feedback timer. Cleared immediately on a lethal result. | `29:86E9`, `29:86F7`, `29:87B3` |
| Low WRAM | $1E6E | 2 | Requested minimum X forced to $0E00. No corresponding restore appears in the death exit. | `29:8056` |
| Low WRAM | $1E70 | 2 | Requested maximum X locked and restored. | `29:8059`, `29:83E2` |
| Low WRAM | $1E78 | 2 | Requested minimum Y locked and restored. | `29:805F`, `29:83EE` |
| Low WRAM | $1E7E | 2 | Requested maximum Y locked and restored. | `29:8062`, `29:83E8` |
| Low WRAM | $0A46 | 1 | Player +$6E control gate. The normal opening path writes $80 and release clears it. | `08:DCF5`, `08:DD0C` |
| Data bank $06 | $C0EE | 14 | Seven signed little-endian Z values in index order 64, 32, 0, -32, -64, -96, -128. The first tested sample is index six. | `29:866D` |
| Data bank $06 | $C101 | 16 | Direct byte lookup. Nibbles 0..4, 11 and 12 choose $02. Values 5..7 and 13 choose $04. All other nibbles choose $06. | `29:81AA`, `29:81AD` |
| Data bank $06 | $C111 | 36 | The first two word offsets are four and twenty, accessed by their low bytes. Each group has two eight-byte records with signed three-byte X and Y deltas at offsets zero and four. Vertical rows are -640 and +640 subpixels. Horizontal rows are +1024 and -1024. | `29:871D`, `29:8724`, `29:873A` |
| Data bank $06 | $C135 | 4 | Two heading words indexed by twice the horizontal direction. | `29:8242` |
| Data bank $06 | $C139 | 2 | Horizontal base-angle bytes $20 and $60. | `29:8260` |
| Data bank $06 | $C13B | 4 | Two slash angle and step pairs. $50 with signed -4, then $30 with +4. | `29:8367`, `29:836C` |
| Data bank $06 | $B2A8 | 4 | Bias 48 and unsigned threshold 96 in the approach check for X register zero. | `08:E535`, `08:E538` |
| Data bank $06 | $B09E | 8 | Row one weights 0, 60, 85, 50, 45, 16, 0, 0. They total 256 so each byte selects an allocation attempt. No equal-probability RNG assumption is needed. | `08:E000` |
| Low WRAM | $09CB | 1 | The turn cadence and death display bit use this counter. | `29:846F`, `29:83AB` |
| Low WRAM | $09CC | 1 | The shared death command and position gates read this other counter. | `08:E10E`, `08:E123` |
| Small object at X, stride $30 | +$0A | 1 | Terminal selector creates an item candidate of ID one, two or four if an empty slot is available. | `08:DFDB`, `08:E046`, `08:E06B` |
| Small object at X, stride $30 | +$0B | 1 | Subtypes for IDs one and two come from their weighted branches. ID four does not write this field here. | `08:DFE1`, `08:E04C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Pass the slot base in D. |
| `00:FB9E` | `8A FC` | `00` | `00:FC8A` | `00:D225` | Actor $08 veneer. |
| `00:FC5E` | `59 FE` | `00` | `00:FE59` | `00:D225` | Actor $68 replacement veneer. |
| `00:FC8B` | `00 80 29` | encoded | `29:8000` | `00:FC8A` | Pass the active enemy direct page to bank $29. |
| `00:FE5A` | `44 BA 29` | encoded | `29:BA44` | `00:FE59` | The next eligible dispatch enters a different bank-$29 controller. |
| `08:DFD1` | `7D DA 00` | encoded | `00:DA7D` | `08:DFD0` | Request a free record. |
| `08:DFFB` | `42 CB 08` | encoded | `08:CB42` | `08:DFFA` | Consume one random byte even after the final timed effect. |
| `08:E00D` | `35 E0` | `08` | `08:E035` | `08:E00A` | Terminal table index 0, weight 0 of 256 possible random byte values in row one. |
| `08:E00F` | `2A E0` | `08` | `08:E02A` | `08:E00A` | Terminal table index 1, weight 60 of 256 possible random byte values in row one. |
| `08:E011` | `26 E0` | `08` | `08:E026` | `08:E00A` | Terminal table index 2, weight 85 of 256 possible random byte values in row one. |
| `08:E013` | `21 E0` | `08` | `08:E021` | `08:E00A` | Terminal table index 3, weight 50 of 256 possible random byte values in row one. |
| `08:E015` | `1D E0` | `08` | `08:E01D` | `08:E00A` | Terminal table index 4, weight 45 of 256 possible random byte values in row one. |
| `08:E017` | `2F E0` | `08` | `08:E02F` | `08:E00A` | Terminal table index 5, weight 16 of 256 possible random byte values in row one. |
| `08:E019` | `32 E0` | `08` | `08:E032` | `08:E00A` | Terminal table index 6, weight 0 of 256 possible random byte values in row one. |
| `08:E01B` | `35 E0` | `08` | `08:E035` | `08:E00A` | Terminal table index 7, weight 0 of 256 possible random byte values in row one. |
| `08:E024` | `CB DF` | `08` | `08:DFCB` | `08:E023` | Both ID one branches use this allocator. |
| `08:E02D` | `36 E0` | `08` | `08:E036` | `08:E02C` | Both ID two branches use this allocator. |
| `08:E030` | `60 E0` | `08` | `08:E060` | `08:E02F` | Select the ID four path. |
| `08:E033` | `7F E0` | `08` | `08:E07F` | `08:E032` | This branch has zero weight for the reviewed row. |
| `08:E03C` | `7D DA 00` | encoded | `00:DA7D` | `08:E03B` | Request a free small record. |
| `08:E061` | `7D DA 00` | encoded | `00:DA7D` | `08:E060` | The allocator widens indexes and returns with byte A. |
| `08:E116` | `42 CB 08` | encoded | `08:CB42` | `08:E115` | One masked random draw before the independent position gate. |
| `08:E120` | `1E 85 00` | encoded | `00:851E` | `08:E11F` | Submit the resulting command. |
| `08:E12E` | `42 CB 08` | encoded | `08:CB42` | `08:E12D` | Draw for X, retaining word width on return. |
| `08:E145` | `42 CB 08` | encoded | `08:CB42` | `08:E144` | Draw again for Y. |
| `08:E162` | `BE E0 08` | encoded | `08:E0BE` | `08:E161` | Call the shared creation helper. |
| `29:8018` | `49 86` | `29` | `29:8649` | `29:8017` | Call contact processing for other states, including early returns from opening. |
| `29:801B` | `24 80` | `29` | `29:8024` | `29:800E` | Main state +$00, program-bank word. |
| `29:801D` | `73 81` | `29` | `29:8173` | `29:800E` | Main state +$02, program-bank word. |
| `29:801F` | `A1 83` | `29` | `29:83A1` | `29:800E` | Main state +$04, program-bank word. |
| `29:8029` | `37 80` | `29` | `29:8037` | `29:8026` | Opening +$00, program-bank word. |
| `29:802B` | `E3 80` | `29` | `29:80E3` | `29:8026` | Opening +$02, program-bank word. |
| `29:802D` | `F2 80` | `29` | `29:80F2` | `29:8026` | Opening +$04, program-bank word. |
| `29:802F` | `02 81` | `29` | `29:8102` | `29:8026` | Opening +$06, program-bank word. |
| `29:8031` | `18 81` | `29` | `29:8118` | `29:8026` | Opening +$08, program-bank word. |
| `29:8033` | `45 81` | `29` | `29:8145` | `29:8026` | Opening +$0A, program-bank word. |
| `29:8035` | `5C 81` | `29` | `29:815C` | `29:8026` | Opening +$0C, program-bank word. |
| `29:8068` | `DD DC 08` | encoded | `08:DCDD` | `29:8067` | Call the shared player control helper. |
| `29:80CA` | `83 87` | `29` | `29:8783` | `29:80C9` | Reset the three rotation accumulators and their velocities. |
| `29:80E6` | `07 87 00` | encoded | `00:8707` | `29:80E5` | The shared setup call precedes the countdown initialization. |
| `29:80FF` | `34 85` | `29` | `29:8534` | `29:80FE` | Refresh projections on the expiry update without the angular integration helper. |
| `29:8116` | `DA 87` | `29` | `29:87DA` | `29:8115` | Use the shared rotation and projection tail. |
| `29:8143` | `DA 87` | `29` | `29:87DA` | `29:8142` | Process the common tail on the same update. |
| `29:814F` | `83 87` | `29` | `29:8783` | `29:814E` | Clear rotation and angular velocities. |
| `29:815A` | `DA 87` | `29` | `29:87DA` | `29:8159` | Continue through the common tail. |
| `29:8161` | `02 DD 08` | encoded | `08:DD02` | `29:8160` | First shared call precedes the state change. |
| `29:816D` | `02 DD 08` | encoded | `08:DD02` | `29:816C` | Repeat the same shared call after changing state. |
| `29:8171` | `DA 87` | `29` | `29:87DA` | `29:8170` | Process the common tail. |
| `29:8179` | `AE 87` | `29` | `29:87AE` | `29:8178` | Update hit feedback after the primary attack. |
| `29:817C` | `DA 87` | `29` | `29:87DA` | `29:817B` | Tail transfer to the secondary update. |
| `29:817E` | `86 81` | `29` | `29:8186` | `29:8175` | Combat family +$00, program-bank word. |
| `29:8180` | `C8 81` | `29` | `29:81C8` | `29:8175` | Combat family +$02, program-bank word. |
| `29:8182` | `8C 82` | `29` | `29:828C` | `29:8175` | Combat family +$04, program-bank word. |
| `29:8184` | `40 83` | `29` | `29:8340` | `29:8175` | Combat family +$06, program-bank word. |
| `29:818B` | `8F 81` | `29` | `29:818F` | `29:8188` | Rest and choice +$00, program-bank word. |
| `29:818D` | `98 81` | `29` | `29:8198` | `29:8188` | Rest and choice +$02, program-bank word. |
| `29:81A7` | `42 CB 08` | encoded | `08:CB42` | `29:81A6` | Draw once. |
| `29:81CD` | `DB 81` | `29` | `29:81DB` | `29:81CA` | Vertical pass +$00, program-bank word. |
| `29:81CF` | `F9 81` | `29` | `29:81F9` | `29:81CA` | Vertical pass +$02, program-bank word. |
| `29:81D1` | `02 82` | `29` | `29:8202` | `29:81CA` | Vertical pass +$04, program-bank word. |
| `29:81D3` | `BF 81` | `29` | `29:81BF` | `29:81CA` | Vertical pass +$06, program-bank word. |
| `29:81D5` | `2D 82` | `29` | `29:822D` | `29:81CA` | Vertical pass +$08, program-bank word. |
| `29:81D7` | `51 82` | `29` | `29:8251` | `29:81CA` | Vertical pass +$0A, program-bank word. |
| `29:81D9` | `6A 82` | `29` | `29:826A` | `29:81CA` | Vertical pass +$0C, program-bank word. |
| `29:8205` | `17 87` | `29` | `29:8717` | `29:8204` | Select the vertical movement group using X zero. |
| `29:8208` | `EA 87` | `29` | `29:87EA` | `29:8207` | Clamp integer anchor coordinates. |
| `29:824A` | `FD 84` | `29` | `29:84FD` | `29:8249` | Compute turn toward that heading. |
| `29:826D` | `17 87` | `29` | `29:8717` | `29:826C` | Select the horizontal group with X two. |
| `29:8270` | `EA 87` | `29` | `29:87EA` | `29:826F` | Move horizontally and check crossing. |
| `29:8291` | `9D 82` | `29` | `29:829D` | `29:828E` | Aimed dash +$00, program-bank word. |
| `29:8293` | `AA 82` | `29` | `29:82AA` | `29:828E` | Aimed dash +$02, program-bank word. |
| `29:8295` | `BE 82` | `29` | `29:82BE` | `29:828E` | Aimed dash +$04, program-bank word. |
| `29:8297` | `BF 81` | `29` | `29:81BF` | `29:828E` | Aimed dash +$06, program-bank word. |
| `29:8299` | `05 83` | `29` | `29:8305` | `29:828E` | Aimed dash +$08, program-bank word. |
| `29:829B` | `1A 83` | `29` | `29:831A` | `29:828E` | Aimed dash +$0A, program-bank word. |
| `29:82AF` | `CD 84` | `29` | `29:84CD` | `29:82AE` | Sample target coordinates and heading. |
| `29:82DD` | `4E 87` | `29` | `29:874E` | `29:82DC` | Integrate both axes. |
| `29:82EF` | `EA 87` | `29` | `29:87EA` | `29:82EE` | Clamp only after recording the distance inputs. |
| `29:82F7` | `2D E5 08` | encoded | `08:E52D` | `29:82F6` | Otherwise perform the distance test on the earlier coordinates. |
| `29:830C` | `CD 84` | `29` | `29:84CD` | `29:830B` | Retarget the player. |
| `29:830F` | `FD 84` | `29` | `29:84FD` | `29:830E` | Set up the turn. |
| `29:832F` | `4E 87` | `29` | `29:874E` | `29:832E` | Integrate along the heading. |
| `29:8332` | `EA 87` | `29` | `29:87EA` | `29:8331` | Dash only after completing the turn. |
| `29:8345` | `9D 82` | `29` | `29:829D` | `29:8342` | Slash +$00, program-bank word. |
| `29:8347` | `AA 82` | `29` | `29:82AA` | `29:8342` | Slash +$02, program-bank word. |
| `29:8349` | `BE 82` | `29` | `29:82BE` | `29:8342` | Slash +$04, program-bank word. |
| `29:834B` | `BF 81` | `29` | `29:81BF` | `29:8342` | Slash +$06, program-bank word. |
| `29:834D` | `53 83` | `29` | `29:8353` | `29:8342` | Slash +$08, program-bank word. |
| `29:834F` | `7B 83` | `29` | `29:837B` | `29:8342` | Slash +$0A, program-bank word. |
| `29:8351` | `93 83` | `29` | `29:8393` | `29:8342` | Slash +$0C, program-bank word. |
| `29:8356` | `83 87` | `29` | `29:8783` | `29:8355` | Clear angular accumulators and velocities. |
| `29:8382` | `1E 85 00` | encoded | `00:851E` | `29:8381` | Shared command call, no projectile allocation. |
| `29:83A2` | `F1 85` | `29` | `29:85F1` | `29:83A1` | Call the controller-specific helper before sampling the frame flag. |
| `29:83D1` | `0B E1 08` | encoded | `08:E10B` | `29:83D0` | The shared helper observes counter $09CC before decrementing this timer. |
| `29:83F6` | `F5 DF 08` | encoded | `08:DFF5` | `29:83F5` | Select row one of the terminal item table. |
| `29:83FC` | `5C DB 00` | encoded | `00:DB5C` | `29:83FB` | Tail cleanup returns directly to the long-call veneer, bypassing the ordinary post-state test. |
| `29:8407` | `13 84` | `29` | `29:8413` | `29:8404` | Auxiliary rotation +$00, program-bank word. |
| `29:8409` | `14 84` | `29` | `29:8414` | `29:8404` | Auxiliary rotation +$02, program-bank word. |
| `29:840B` | `56 84` | `29` | `29:8456` | `29:8404` | Auxiliary rotation +$04, program-bank word. |
| `29:840D` | `13 84` | `29` | `29:8413` | `29:8404` | Auxiliary rotation +$06, program-bank word. |
| `29:840F` | `13 84` | `29` | `29:8413` | `29:8404` | Auxiliary rotation +$08, program-bank word. |
| `29:8411` | `13 84` | `29` | `29:8413` | `29:8404` | Auxiliary rotation +$0A, program-bank word. |
| `29:841B` | `1F 84` | `29` | `29:841F` | `29:8418` | Vertical spin +$00, program-bank word. |
| `29:841D` | `36 84` | `29` | `29:8436` | `29:8418` | Vertical spin +$02, program-bank word. |
| `29:845D` | `61 84` | `29` | `29:8461` | `29:845A` | Dash and slash roll +$00, program-bank word. |
| `29:845F` | `6F 84` | `29` | `29:846F` | `29:845A` | Dash and slash roll +$02, program-bank word. |
| `29:847B` | `CD 84` | `29` | `29:84CD` | `29:847A` | Read target and heading again. |
| `29:847E` | `FD 84` | `29` | `29:84FD` | `29:847D` | Choose a turn. |
| `29:84EE` | `83 26 7E` | encoded | `7E:2683` | `29:84ED` | Use command $1F. |
| `29:85CB` | `83 26 7E` | encoded | `7E:2683` | `29:85CA` | Command $2D returns offsets for the reference point. |
| `29:86AC` | `83 26 7E` | encoded | `7E:2683` | `29:86AB` | Use command $2D through WRAM. |
| `29:86D3` | `9A D7 08` | encoded | `08:D79A` | `29:86D2` | Run the shared weapon scan. |
| `29:86D7` | `52 D7 08` | encoded | `08:D752` | `29:86D6` | Only blade samples also run the player and ride contact helper. |
| `29:86E1` | `9A D7 08` | encoded | `08:D79A` | `29:86E0` | Scan eligible weapons. |
| `29:8715` | `60 86` | `29` | `29:8660` | `29:8714` | Return to command setup without pushing the coordinates again. |
| `29:8753` | `83 26 7E` | encoded | `7E:2683` | `29:8752` | Dispatch command $10 through WRAM. |
| `29:87DB` | `00 84` | `29` | `29:8400` | `29:87DA` | Process secondary rotation mode. |
| `29:87DE` | `9C 84` | `29` | `29:849C` | `29:87DD` | Apply the turn helper. |
| `29:87E1` | `94 87` | `29` | `29:8794` | `29:87E0` | Integrate angular velocities. |
| `29:87E4` | `34 85` | `29` | `29:8534` | `29:87E3` | Refresh projection. |
| `29:87E7` | `F1 85` | `29` | `29:85F1` | `29:87E6` | Set position-dependent display control flags. |
| `29:BA4D` | `4F BA` | `29` | `29:BA4F` | `29:BA49` | First replacement entry when the retained subtype is zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1C1

Regular type 3 update loop.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; Start at $0D18.
00:D1C6  16   8   TCD
00:D1C7  16   8   SEP #$30          ; Force both widths to eight for the slot.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Only nonzero active slots are dispatched.
00:D1CD   8   8   JSR $D211         ; Pass the slot base in D.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; The shared flag diverts to a different continuation.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance by $40 bytes.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; The exclusive end $10D8 gives fifteen slots.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Type 3 dispatcher saves the previous coordinates and doubles the selector.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save the previous X word.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save the previous Y word.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit seven at +$0E.
00:D221   8   8   LDA $0A           ; Read the actor ID, independent of its placement ordinal.
00:D223   8   8   ASL A             ; Multiply the byte by two.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Use program-bank $00 words at $FB8E.
```

### 00:DA7D

Small-object search used by each positive-weight terminal route.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8   8   REP #$30          ; Widen A and indexes.
00:DA7F  16  16   LDX #$1518        ; Start at $1518.
00:DA82  16  16   LDA $0000,X
00:DA85  16  16   BEQ $00:DAFF      ; A zero leading word takes the shared success return.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Advance by $30 bytes.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818
00:DA90  16  16   BCC $00:DA82      ; The exclusive limit $1818 gives sixteen records.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; A nonzero result signals exhaustion.
00:DA96   8  16   RTL
```

### 00:DAFF

Successful search.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and narrow A while preserving the sixteen-bit slot address in X.
00:DB01   8  16   RTL
```

### 00:DB5C

Local retirement after the terminal item request.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Use word clears.
00:DB5E  16   8   STZ $00           ; Clear the active and main state bytes.
00:DB60  16   8   STZ $02           ; Clear both nested states.
00:DB62  16   8   STZ $0E           ; Clear the receiver word.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL               ; Return to the original veneer after the caller removed its local return address.
```

### 00:FC8A

Type 3 veneer for event $08.

```asm
; Source    M   X   Instruction       Interpretation
00:FC8A   8   8   JSL $298000       ; Pass the active enemy direct page to bank $29.
00:FC8E   8   8   RTS               ; Return after the long-call handler.
```

### 00:FE59

Substitution veneer for selector $68.

```asm
; Source    M   X   Instruction       Interpretation
00:FE59   8   8   JSL $29BA44       ; The next eligible dispatch enters a different bank-$29 controller.
00:FE5D   8   8   RTS
```

### 08:DCDD

Player opening control helper.

```asm
; Source    M   X   Instruction       Interpretation
08:DCDD   8   8   LDA $09FF
08:DCE0   8   8   AND #$7F
08:DCE2   8   8   BEQ $08:DD01      ; Return unchanged if masked player health is zero.
08:DCE4   8   8   LDA $0A7D
08:DCE7   8   8   BIT #$10
08:DCE9   8   8   BNE $08:DCFC      ; Bit $10 in $0A7D redirects to a pending flag.
08:DCEB   8   8   LDA #$9E
08:DCED   8   8   STA $0A7B         ; Store $9E.
08:DCF0   8   8   LDA #$80
08:DCF2   8   8   TRB $0A7D         ; Clear bit seven.
08:DCF5   8   8   STA $0A46         ; Set player +$6E to $80.
08:DCF8   8   8   STZ $0A08         ; Clear player +$30.
08:DCFB   8   8   RTL
```

### 08:DCFC

Alternative opening flag.

```asm
; Source    M   X   Instruction       Interpretation
08:DCFC   8   8   LDA #$20
08:DCFE   8   8   TSB $0A7D         ; Set bit $20 in the existing flags. No write to +$6E on this path.
08:DD01   8   8   RTL
```

### 08:DD02

Release player control twice at the end of opening.

```asm
; Source    M   X   Instruction       Interpretation
08:DD02   8   8   LDA #$80
08:DD04   8   8   STA $0A7B         ; Write $80 to $0A7B.
08:DD07   8   8   LDA #$80
08:DD09   8   8   TRB $0A7D         ; Clear bit seven.
08:DD0C   8   8   STZ $0A46         ; Clear player +$6E.
08:DD0F   8   8   LDA #$20
08:DD11   8   8   TRB $0A7D         ; Clear bit $20.
08:DD14   8   8   RTL
```

### 08:DFCB

Try to allocate ID one in the shared small-object pool.

```asm
; Source    M   X   Instruction       Interpretation
08:DFCB   8   8   REP #$10
08:DFCD   8  16   STA $0000         ; Save the selected subtype.
08:DFD0   8  16   JSL $00DA7D       ; Request a free record.
08:DFD4   8  16   BNE $08:DFF2      ; Failure skips all record writes.
08:DFD6   8  16   INC $0000,X       ; Activate the allocated slot.
08:DFD9   8  16   LDA #$01
08:DFDB   8  16   STA $000A,X       ; Write ID one.
08:DFDE   8  16   LDA $0000
08:DFE1   8  16   STA $000B,X       ; Restore subtype zero or one.
08:DFE4   8  16   REP #$20
08:DFE6  16  16   LDA $05
08:DFE8  16  16   STA $0005,X       ; Copy integer X from the dying actor.
08:DFEB  16  16   LDA $08
08:DFED  16  16   STA $0008,X       ; Copy integer Y.
08:DFF0  16  16   SEP #$20
08:DFF2   8  16   SEP #$10          ; Narrow indexes on both success and failure.
08:DFF4   8   8   RTL
```

### 08:DFF5

Select a terminal action using an eight-byte weight row.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A             ; A is one on the Chop Register death exit. Multiply by eight.
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A             ; Subtract one because the loop increments before use.
08:DFF9   8   8   TAX
08:DFFA   8   8   JSL $08CB42       ; Consume one random byte even after the final timed effect.
08:DFFE   8   8   INX               ; Advance to the next weight, starting at $06:B09E for this caller.
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; Subtract the next weight with a fresh SEC.
08:E003   8   8   BCS $08:DFFE      ; A zero remainder still advances. Stop on borrow.
08:E005   8   8   TXA
08:E006   8   8   AND #$07          ; Mask away the row number.
08:E008   8   8   ASL A
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Jump through eight program-bank words by doubled relative index.
```

### 08:E01D

Weight index four.

```asm
; Source    M   X   Instruction       Interpretation
08:E01D   8   8   LDA #$00          ; Select subtype zero.
08:E01F   8   8   BRA $08:E023      ; Use the ID one allocation path.
```

### 08:E021

Weight index three and common ID one transfer.

```asm
; Source    M   X   Instruction       Interpretation
08:E021   8   8   LDA #$01          ; Select subtype one.
08:E023   8   8   JMP $DFCB         ; Both ID one branches use this allocator.
```

### 08:E026

Weight index two.

```asm
; Source    M   X   Instruction       Interpretation
08:E026   8   8   LDA #$00          ; Select subtype zero.
08:E028   8   8   BRA $08:E02C      ; Use the ID two path.
```

### 08:E02A

Weight index one and common ID two transfer.

```asm
; Source    M   X   Instruction       Interpretation
08:E02A   8   8   LDA #$02          ; Select subtype two.
08:E02C   8   8   JMP $E036         ; Both ID two branches use this allocator.
```

### 08:E02F

Weight index five.

```asm
; Source    M   X   Instruction       Interpretation
08:E02F   8   8   JMP $E060         ; Select the ID four path.
```

### 08:E032

Weight index six.

```asm
; Source    M   X   Instruction       Interpretation
08:E032   8   8   JMP $E07F         ; This branch has zero weight for the reviewed row.
```

### 08:E035

Empty return.

```asm
; Source    M   X   Instruction       Interpretation
08:E035   8   8   RTL               ; Both direct return entries have weight zero for row one.
```

### 08:E036

Try to allocate ID two.

```asm
; Source    M   X   Instruction       Interpretation
08:E036   8   8   REP #$10
08:E038   8  16   STA $0000         ; Save subtype zero or two.
08:E03B   8  16   JSL $00DA7D       ; Request a free small record.
08:E03F   8  16   BNE $08:E05D      ; On failure return without a retry.
08:E041   8  16   INC $0000,X       ; Activate the record.
08:E044   8  16   LDA #$02
08:E046   8  16   STA $000A,X       ; Write ID two.
08:E049   8  16   LDA $0000
08:E04C   8  16   STA $000B,X       ; Copy the saved subtype.
08:E04F   8  16   REP #$20
08:E051  16  16   LDA $05
08:E053  16  16   STA $0005,X       ; Copy the actor integer X.
08:E056  16  16   LDA $08
08:E058  16  16   STA $0008,X       ; Copy the actor integer Y.
08:E05B  16  16   SEP #$20
08:E05D   8  16   SEP #$10          ; Narrow indexes on either path.
08:E05F   8   8   RTL
```

### 08:E060

Try to allocate ID four.

```asm
; Source    M   X   Instruction       Interpretation
08:E060   8   8   JSL $00DA7D       ; The allocator widens indexes and returns with byte A.
```

### 08:E064

Complete ID four allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:E064   8  16   BNE $08:E07C      ; Failure bypasses initialization.
08:E066   8  16   INC $0000,X       ; Activate the slot.
08:E069   8  16   LDA #$04
08:E06B   8  16   STA $000A,X       ; Set object ID four.
08:E06E   8  16   REP #$20
08:E070  16  16   LDA $05
08:E072  16  16   STA $0005,X       ; Copy the actor integer X.
08:E075  16  16   LDA $08
08:E077  16  16   STA $0008,X       ; Copy integer Y.
08:E07A  16  16   SEP #$20
08:E07C   8  16   SEP #$10          ; Restore byte indexes.
08:E07E   8   8   RTL
```

### 08:E10B

Shared CPU-side death timing before the terminal selection.

```asm
; Source    M   X   Instruction       Interpretation
08:E10B   8   8   PHP               ; Preserve the caller status.
08:E10C   8   8   SEP #$30
08:E10E   8   8   LDA $09CC
08:E111   8   8   BIT #$0F
08:E113   8   8   BNE $08:E123      ; A nonzero low nibble skips the first draw.
08:E115   8   8   JSL $08CB42       ; One masked random draw before the independent position gate.
08:E119   8   8   AND #$01
08:E11B   8   8   TAX
08:E11C   8   8   LDA $B094,X
08:E11F   8   8   JSL $00851E       ; Submit the resulting command.
08:E123   8   8   LDA $09CC
08:E126   8   8   BIT $0008
08:E129   8   8   BNE $08:E165      ; Chop Register supplies mask seven. Skip the position draws unless the low three bits are zero.
08:E12B   8   8   REP #$20
08:E12D  16   8   JSL $08CB42       ; Draw for X, retaining word width on return.
08:E131  16   8   AND $0004         ; Mask by $20 for the two possible offsets.
08:E134  16   8   STA $0004
08:E137  16   8   LDA $05
08:E139  16   8   CLC
08:E13A  16   8   ADC $0000
08:E13D  16   8   CLC
08:E13E  16   8   ADC $0004
08:E141  16   8   STA $0000         ; Store actor X plus the chosen offset.
08:E144  16   8   JSL $08CB42       ; Draw again for Y.
08:E148  16   8   AND $0006
08:E14B  16   8   STA $0006
08:E14E  16   8   LDA $08
08:E150  16   8   CLC
08:E151  16   8   ADC $0002
08:E154  16   8   CLC
08:E155  16   8   ADC $0006
08:E158  16   8   STA $0002         ; Store actor Y plus the second offset.
08:E15B  16   8   LDA #$0508
08:E15E  16   8   STA $0004         ; Pass the paired selector bytes.
08:E161  16   8   JSL $08E0BE       ; Call the shared creation helper.
```

### 08:E165

Restore caller flags.

```asm
; Source    M   X   Instruction       Interpretation
08:E165   8   8   PLP               ; PLP restores the original register widths. The direct skip arrives with byte A.
```

### 08:E166

Return to the death timer.

```asm
; Source    M   X   Instruction       Interpretation
08:E166   8   8   RTL               ; The Chop Register caller used byte widths.
```

### 08:E52D

Approach check with inherited carry.

```asm
; Source    M   X   Instruction       Interpretation
08:E52D   8   8   REP #$20          ; REP clears M only. Carry comes from the earlier clamp comparison.
08:E52F  16   8   LDA $0000
08:E532  16   8   SBC $0002         ; Subtract target X and the incoming borrow.
08:E535  16   8   ADC $B2A8,X       ; Add $0030 plus subtraction carry at X zero.
08:E538  16   8   CMP $B2AA,X       ; Compare the biased word with $0060.
08:E53B  16   8   SEP #$20          ; Return the comparison carry intact.
08:E53D   8   8   RTL
```

### 29:8000

Check substitution before every main state.

```asm
; Source    M   X   Instruction       Interpretation
29:8000   8   8   LDA $1FAE
29:8003   8   8   CMP #$04
29:8005   8   8   BNE $29:800C      ; Only $1FAE equal to four substitutes another actor.
29:8007   8   8   LDA #$68
29:8009   8   8   STA $0A           ; Overwrite selector +$0A with $68 in the same slot. No child allocation or positioning occurs here.
29:800B   8   8   RTL               ; Skip this update of the ordinary controller.
```

### 29:800C

Main state and post-state sampling.

```asm
; Source    M   X   Instruction       Interpretation
29:800C   8   8   LDX $01           ; Use +$01 directly as a byte offset into three program-bank words.
29:800E   8   8   JSR ($801B,X)     ; Run opening, combat or death.
29:8011   8   8   LDA $01           ; Re-read state after the handler, including a transition made on this update.
29:8013   8   8   CMP #$04
29:8015   8   8   BEQ $29:801A      ; Death suppresses the ordinary seven-sample pass.
29:8017   8   8   JSR $8649         ; Call contact processing for other states, including early returns from opening.
29:801A   8   8   RTL
```

### 29:8021

Opening threshold rejection.

```asm
; Source    M   X   Instruction       Interpretation
29:8021  16   8   SEP #$20          ; Restore byte A after the player-X comparison. Return to the common post-state test.
29:8023   8   8   RTS
```

### 29:8024

Opening substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:8024   8   8   LDX $02
29:8026   8   8   JMP ($8029,X)     ; Use even +$02 directly in a seven-word table.
```

### 29:8037

Open the arena when player X reaches $0E20.

```asm
; Source    M   X   Instruction       Interpretation
29:8037   8   8   REP #$20
29:8039  16   8   LDA $09DD
29:803C  16   8   CMP #$0E20
29:803F  16   8   BCC $29:8021      ; An unsigned player X below 3616 bypasses initialization. No Y or relative distance test is performed.
29:8041  16   8   LDA $1E70
29:8044  16   8   STA $088E         ; Save only the requested maximum X. The prior minimum X is not saved here.
29:8047  16   8   LDA $1E7E
29:804A  16   8   STA $0890         ; Save requested maximum Y.
29:804D  16   8   LDA $1E78
29:8050  16   8   STA $0892         ; Save requested minimum Y.
29:8053  16   8   LDA #$0E00
29:8056  16   8   STA $1E6E         ; Clamp requested minimum X to $0E00.
29:8059  16   8   STA $1E70         ; Set the maximum X to the same value.
29:805C  16   8   LDA #$0118
29:805F  16   8   STA $1E78         ; Set requested minimum Y to $0118.
29:8062  16   8   STA $1E7E         ; Set maximum Y to the same value.
29:8065  16   8   SEP #$20
29:8067   8   8   JSL $08DCDD       ; Call the shared player control helper.
29:806B   8   8   STZ $02           ; Clear opening and nested substates before preparing the actor.
29:806D   8   8   STZ $03
29:806F   8   8   LDA #$01
29:8071   8   8   STA $0E           ; Mark the receiver active at +$0E.
29:8073   8   8   LDA #$20
29:8075   8   8   STA $27           ; Set hit points to 32.
29:8077   8   8   LDA #$FC
29:8079   8   8   STA $20           ; Write the low byte of descriptor $C0FC.
29:807B   8   8   LDA #$C0
29:807D   8   8   STA $21           ; The high byte completes the DB $06 pointer.
29:807F   8   8   LDA #$02
29:8081   8   8   STA $26           ; Set contact damage to two.
```

### 29:80AE

Initialize shared counters, angles, scale and integer anchor.

```asm
; Source    M   X   Instruction       Interpretation
29:80AE   8   8   STZ $089A         ; Clear the hit timer.
29:80B1   8   8   STZ $089B         ; Reset the choice counter.
29:80B4   8   8   LDA #$20
29:80B6   8   8   STA $33           ; Set the first base angle to $20. The next two start at zero.
29:80B8   8   8   STZ $34
29:80BA   8   8   STZ $35
29:80BC   8   8   STZ $16           ; Clear the auxiliary rotation mode.
29:80BE   8   8   STZ $19
29:80C0   8   8   STZ $0889
29:80C3   8   8   STZ $088A
29:80C6   8   8   STZ $088B         ; Clear the remaining turn counter.
29:80C9   8   8   JSR $8783         ; Reset the three rotation accumulators and their velocities.
29:80CC   8   8   REP #$20
29:80CE  16   8   STZ $0894         ; Clear scale as a word.
29:80D1  16   8   LDA $05
29:80D3  16   8   STA $37           ; Copy integer X to +$37, leaving the subpixel byte +$36 unchanged.
29:80D5  16   8   LDA $08
29:80D7  16   8   STA $3A           ; Copy integer Y to +$3A, leaving +$39 unchanged.
29:80D9  16   8   SEP #$20
29:80DB   8   8   INC $00A1         ; Increment the shared update byte.
29:80DE   8   8   INC $02
29:80E0   8   8   INC $02           ; Advance opening state to two.
29:80E2   8   8   RTS
```

### 29:80E3

Second opening setup.

```asm
; Source    M   X   Instruction       Interpretation
29:80E3   8   8   LDY #$A4
29:80E5   8   8   JSL $008707       ; The shared setup call precedes the countdown initialization.
```

### 29:80E9

Initialize the opening countdown after setup.

```asm
; Source    M   X   Instruction       Interpretation
29:80E9   8   8   LDA #$7E
29:80EB   8   8   STA $17           ; Set the local timer to $7E.
29:80ED   8   8   INC $02
29:80EF   8   8   INC $02           ; Advance the opening state by two.
29:80F1   8   8   RTS
```

### 29:80F2

Countdown before growth.

```asm
; Source    M   X   Instruction       Interpretation
29:80F2   8   8   DEC $17
29:80F4   8   8   BNE $29:8101      ; Nonzero remaining time returns without projection refresh here.
29:80F6   8   8   INC $02
29:80F8   8   8   INC $02           ; Select growth on expiry.
29:80FA   8   8   LDA #$FA
29:80FC   8   8   STA $3D           ; Write $FA to the spin-speed high byte. With the cleared low byte this gives -$0600.
29:80FE   8   8   JSR $8534         ; Refresh projections on the expiry update without the angular integration helper.
29:8101   8   8   RTS
```

### 29:8102

Increase scale up to 72.

```asm
; Source    M   X   Instruction       Interpretation
29:8102   8   8   CLC
29:8103   8   8   LDA $0894
29:8106   8   8   ADC #$01
29:8108   8   8   CMP #$48
29:810A   8   8   BCC $29:8112      ; Values below $48 stay in this substate.
29:810C   8   8   INC $02
29:810E   8   8   INC $02           ; Select braking at the cap.
29:8110   8   8   LDA #$48
29:8112   8   8   STA $0894         ; Store the clamped scale byte.
29:8115   8   8   JMP $87DA         ; Use the shared rotation and projection tail.
```

### 29:8118

Brake spin and derive the alignment countdown.

```asm
; Source    M   X   Instruction       Interpretation
29:8118   8   8   REP #$20
29:811A  16   8   CLC
29:811B  16   8   LDA $3C
29:811D  16   8   ADC #$0010
29:8120  16   8   STA $3C           ; Increase signed spin velocity by $0010.
29:8122  16   8   CMP #$FF00
29:8125  16   8   SEP #$20
29:8127   8   8   BCC $29:8142      ; Continue while the unsigned word is below $FF00.
29:8129   8   8   STZ $3C           ; Clear both velocity bytes at the threshold.
29:812B   8   8   STZ $3D
29:812D   8   8   CLC               ; Start the addition with carry clear.
29:812E   8   8   LDA $35
29:8130   8   8   ADC $1F
29:8132   8   8   SBC #$40          ; SBC uses carry from ADC, so subtract 65 when that addition did not overflow.
29:8134   8   8   AND #$7F
29:8136   8   8   STA $088B         ; Store only the low seven bits.
29:8139   8   8   LDA #$FF
29:813B   8   8   STA $0888         ; Turn by minus one unit per step.
29:813E   8   8   INC $02
29:8140   8   8   INC $02           ; Advance to the alignment state.
29:8142   8   8   JMP $87DA         ; Process the common tail on the same update.
```

### 29:8145

Wait for alignment and begin the hold.

```asm
; Source    M   X   Instruction       Interpretation
29:8145   8   8   LDA $088B
29:8148   8   8   BNE $29:8159      ; Keep integrating while turn ticks remain.
29:814A   8   8   LDA #$40
29:814C   8   8   STA $35           ; Fix the base angle at $40.
29:814E   8   8   JSR $8783         ; Clear rotation and angular velocities.
29:8151   8   8   LDA #$3F
29:8153   8   8   STA $17           ; Hold for $3F updates.
29:8155   8   8   INC $02
29:8157   8   8   INC $02           ; Select the hold state.
29:8159   8   8   JMP $87DA         ; Continue through the common tail.
```

### 29:815C

End opening and switch to combat.

```asm
; Source    M   X   Instruction       Interpretation
29:815C   8   8   DEC $17
29:815E   8   8   BNE $29:8170      ; While the timer is nonzero, only reach the common tail.
29:8160   8   8   JSL $08DD02       ; First shared call precedes the state change.
29:8164   8   8   INC $01
29:8166   8   8   INC $01           ; Set main state two by incrementing twice.
29:8168   8   8   STZ $02           ; Reset primary and nested combat selectors.
29:816A   8   8   STZ $03
29:816C   8   8   JSL $08DD02       ; Repeat the same shared call after changing state.
29:8170   8   8   JMP $87DA         ; Process the common tail.
```

### 29:8173

Combat ordering.

```asm
; Source    M   X   Instruction       Interpretation
29:8173   8   8   LDX $02
29:8175   8   8   JSR ($817E,X)     ; Call the selected primary attack family via +$02.
29:8178   8   8   JSR $87AE         ; Update the hit feedback timer after the primary attack.
29:817B   8   8   JMP $87DA         ; Tail transfer to the secondary update.
```

### 29:8186

Resting and choosing use their own substate.

```asm
; Source    M   X   Instruction       Interpretation
29:8186   8   8   LDX $03
29:8188   8   8   JMP ($818B,X)     ; Index the pair of local words with +$03.
```

### 29:818F

Start a 32-update rest.

```asm
; Source    M   X   Instruction       Interpretation
29:818F   8   8   LDA #$20
29:8191   8   8   STA $17           ; Initialize the local countdown.
29:8193   8   8   INC $03
29:8195   8   8   INC $03           ; Advance substate to two with two increments.
29:8197   8   8   RTS
```

### 29:8198

Select an attack unless this is choice three.

```asm
; Source    M   X   Instruction       Interpretation
29:8198   8   8   DEC $17
29:819A   8   8   BNE $29:81B4      ; An unexpired timer leaves all choices untouched.
29:819C   8   8   INC $089B         ; Increment the shared choice byte before testing it.
29:819F   8   8   LDA $089B
29:81A2   8   8   CMP #$03
29:81A4   8   8   BEQ $29:81B5      ; An exact value of three bypasses the random draw.
29:81A6   8   8   JSL $08CB42       ; Draw once.
29:81AA   8   8   AND #$0F          ; Mask to sixteen possible byte indexes.
29:81AC   8   8   TAX
29:81AD   8   8   LDA $C101,X       ; DB $06:C101 returns offsets $02, $04 or $06.
29:81B0   8   8   STA $02           ; Set the combat family directly.
29:81B2   8   8   STZ $03           ; Start at substate zero.
29:81B4   8   8   RTS
```

### 29:81B5

Force every third choice under a zero initial count.

```asm
; Source    M   X   Instruction       Interpretation
29:81B5   8   8   STZ $089B         ; Reset the shared choice byte.
29:81B8   8   8   LDA #$06
29:81BA   8   8   STA $02           ; Select the slash family without a draw.
29:81BC   8   8   STZ $03           ; Start at substate zero.
29:81BE   8   8   RTS
```

### 29:81BF

Shared pause counter.

```asm
; Source    M   X   Instruction       Interpretation
29:81BF   8   8   DEC $17
29:81C1   8   8   BNE $29:81C7      ; An unexpired countdown stays here.
29:81C3   8   8   INC $03
29:81C5   8   8   INC $03           ; Increment +$03 twice on expiry.
29:81C7   8   8   RTS
```

### 29:81C8

Vertical pass and horizontal charge dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:81C8   8   8   LDX $03
29:81CA   8   8   JMP ($81CD,X)     ; Seven words indexed by +$03.
```

### 29:81DB

Wind up the vertical attack.

```asm
; Source    M   X   Instruction       Interpretation
29:81DB   8   8   LDA #$01
29:81DD   8   8   STA $16           ; Select auxiliary spin mode one.
29:81DF   8   8   STZ $19
29:81E1   8   8   STZ $13           ; Default direction zero.
29:81E3   8   8   REP #$20
29:81E5  16   8   LDA $08
29:81E7  16   8   CMP $09E0         ; Use current projected Y against player integer Y.
29:81EA  16   8   SEP #$20
29:81EC   8   8   BCS $29:81F0      ; An equal or higher numerical actor Y keeps direction zero.
29:81EE   8   8   INC $13
29:81F0   8   8   INC $03
29:81F2   8   8   INC $03
29:81F4   8   8   LDA #$BD
29:81F6   8   8   STA $17           ; Wait 189 updates.
29:81F8   8   8   RTS
```

### 29:81F9

Complete windup.

```asm
; Source    M   X   Instruction       Interpretation
29:81F9   8   8   DEC $17
29:81FB   8   8   BNE $29:8201      ; Keep waiting until zero.
29:81FD   8   8   INC $03
29:81FF   8   8   INC $03           ; Advance to the vertical pass.
29:8201   8   8   RTS
```

### 29:8202

Integrate the vertical pass and test direction zero.

```asm
; Source    M   X   Instruction       Interpretation
29:8202   8   8   LDX #$00
29:8204   8   8   JSR $8717         ; Select the vertical movement group using X zero.
29:8207   8   8   JSR $87EA         ; Clamp integer anchor coordinates.
29:820A   8   8   BNE $29:8224      ; Any nonzero clamp count ends vertical movement.
29:820C   8   8   REP #$20
29:820E  16   8   LDA $09E0
29:8211  16   8   LDX $13
29:8213  16   8   BNE $29:821C      ; Direction one branches to the other comparison.
29:8215  16   8   CMP $3A
29:8217  16   8   SEP #$20
29:8219   8   8   BCS $29:8222      ; For direction zero stop at player Y greater than or equal to anchor Y.
29:821B   8   8   RTS
```

### 29:821C

Direction one and pause.

```asm
; Source    M   X   Instruction       Interpretation
29:821C  16   8   CMP $3A
29:821E  16   8   SEP #$20
29:8220   8   8   BCS $29:822C      ; Keep moving while player Y is greater than or equal to anchor Y. Equality is asymmetric.
29:8222   8   8   SEP #$20
29:8224   8   8   LDA #$14
29:8226   8   8   STA $17           ; Set the pause to 20.
29:8228   8   8   INC $03
29:822A   8   8   INC $03           ; Advance to shared pause.
29:822C   8   8   RTS
```

### 29:822D

Aim along the horizontal axis.

```asm
; Source    M   X   Instruction       Interpretation
29:822D   8   8   STZ $16           ; Disable secondary spin.
29:822F   8   8   REP #$20
29:8231  16   8   STZ $3C           ; Stop the third rotation velocity.
29:8233  16   8   LDX #$00
29:8235  16   8   LDA $09DD
29:8238  16   8   CMP $37
29:823A  16   8   BCS $29:823D      ; Player X equal to anchor X retains direction zero.
29:823C  16   8   INX
29:823D  16   8   STX $13           ; Save the direction as a byte.
29:823F  16   8   TXA
29:8240  16   8   ASL A
29:8241  16   8   TAX
29:8242  16   8   LDA $C135,X       ; Read one of the two word headings at DB $06:C135.
29:8245  16   8   STA $14
29:8247  16   8   SEP #$20
29:8249   8   8   JSR $84FD         ; Compute turn toward that heading.
29:824C   8   8   INC $03
29:824E   8   8   INC $03           ; Advance to turn wait.
29:8250   8   8   RTS
```

### 29:8251

Complete alignment.

```asm
; Source    M   X   Instruction       Interpretation
29:8251   8   8   LDA $088B
29:8254   8   8   BNE $29:8269      ; Wait until no turn ticks remain.
29:8256   8   8   STZ $1E           ; Clear the third accumulator and velocity byte pairs.
29:8258   8   8   STZ $1F
29:825A   8   8   STZ $3C
29:825C   8   8   STZ $3D
29:825E   8   8   LDX $13
29:8260   8   8   LDA $C139,X       ; Select the direction-specific base angle.
29:8263   8   8   STA $35
29:8265   8   8   INC $03
29:8267   8   8   INC $03           ; Advance to the horizontal pass.
29:8269   8   8   RTS
```

### 29:826A

Move horizontally and check crossing.

```asm
; Source    M   X   Instruction       Interpretation
29:826A   8   8   LDX #$02
29:826C   8   8   JSR $8717         ; Select the horizontal group with X two.
29:826F   8   8   JSR $87EA
29:8272   8   8   DEC A
29:8273   8   8   BEQ $29:8287      ; Only exactly one clamped axis is an immediate stop.
29:8275   8   8   REP #$20
29:8277  16   8   LDA $09DD
29:827A  16   8   CMP $37
29:827C  16   8   SEP #$20
29:827E   8   8   LDX $13
29:8280   8   8   BNE $29:8285      ; Branch on the stored direction while preserving comparison carry.
29:8282   8   8   BCC $29:8287      ; Rightward motion ends strictly beyond player X.
29:8284   8   8   RTS
```

### 29:8285

Leftward stop and reset.

```asm
; Source    M   X   Instruction       Interpretation
29:8285   8   8   BCC $29:828B      ; Leftward movement continues while player X is below anchor X.
29:8287   8   8   STZ $02           ; Reset the combat family and nested selector.
29:8289   8   8   STZ $03
29:828B   8   8   RTS
```

### 29:828C

Aimed dash substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:828C   8   8   LDX $03
29:828E   8   8   JMP ($8291,X)     ; Six words indexed by +$03.
```

### 29:829D

Start the common aimed approach.

```asm
; Source    M   X   Instruction       Interpretation
29:829D   8   8   LDA #$02
29:829F   8   8   STA $16           ; Set auxiliary mode two.
29:82A1   8   8   STZ $19
29:82A3   8   8   STZ $3E           ; Clear the ready latch.
29:82A5   8   8   INC $03
29:82A7   8   8   INC $03           ; Advance substate.
29:82A9   8   8   RTS
```

### 29:82AA

Latch the target when ready.

```asm
; Source    M   X   Instruction       Interpretation
29:82AA   8   8   LDA $3E
29:82AC   8   8   BEQ $29:82BD      ; Wait for +$3E.
29:82AE   8   8   JSR $84CD         ; Sample target coordinates and heading.
29:82B1   8   8   STA $13           ; Save the returned direction.
29:82B3   8   8   STZ $0884         ; Clear both approach-speed bytes.
29:82B6   8   8   STZ $0885
29:82B9   8   8   INC $03
29:82BB   8   8   INC $03           ; Advance substate.
29:82BD   8   8   RTS
```

### 29:82BE

Approach the latched X coordinate.

```asm
; Source    M   X   Instruction       Interpretation
29:82BE   8   8   REP #$20
29:82C0  16   8   LDA $14
29:82C2  16   8   STA $7F80         ; Supply the saved heading.
29:82C5  16   8   CLC
29:82C6  16   8   LDA $0884
29:82C9  16   8   ADC #$0020        ; Propose an increment of $20 subpixels.
29:82CC  16   8   CMP #$0280
29:82CF  16   8   BCS $29:82D4      ; Do not store a candidate reaching $0280. Starting at zero the largest stored value is $0260.
29:82D1  16   8   STA $0884
29:82D4  16   8   LDA $0884
29:82D7  16   8   STA $7F83         ; Supply the retained speed.
29:82DA  16   8   SEP #$20
29:82DC   8   8   JSR $874E         ; Integrate both axes.
29:82DF   8   8   REP #$20
29:82E1  16   8   LDA $37
29:82E3  16   8   STA $0000         ; Snapshot anchor X before the clamp.
29:82E6  16   8   LDA $0880
29:82E9  16   8   STA $0002         ; Pair it with the stored target X.
29:82EC  16   8   SEP #$20
29:82EE   8   8   JSR $87EA         ; Clamp only after recording the distance inputs.
29:82F1   8   8   DEC A
29:82F2   8   8   BEQ $29:82FC      ; Exactly one corrected axis ends the approach.
29:82F4   8   8   LDX #$00
29:82F6   8   8   JSL $08E52D       ; Otherwise perform the distance test on the earlier coordinates.
29:82FA   8   8   BCS $29:8304      ; Carry set keeps approaching.
29:82FC   8   8   LDA #$14
29:82FE   8   8   STA $17           ; Start a 20-update hold.
29:8300   8   8   INC $03
29:8302   8   8   INC $03           ; Select the shared timer.
29:8304   8   8   RTS
```

### 29:8305

Prepare a dash.

```asm
; Source    M   X   Instruction       Interpretation
29:8305   8   8   STZ $16           ; Disable auxiliary mode.
29:8307   8   8   STZ $1A
29:8309   8   8   STZ $1B
29:830B   8   8   JSR $84CD         ; Retarget the player.
29:830E   8   8   JSR $84FD         ; Set up the turn.
29:8311   8   8   LDA #$16
29:8313   8   8   STA $17           ; Initialize the 22-step dash counter.
29:8315   8   8   INC $03
29:8317   8   8   INC $03           ; Advance substate.
29:8319   8   8   RTS
```

### 29:831A

Dash only after completing the turn.

```asm
; Source    M   X   Instruction       Interpretation
29:831A   8   8   LDA $088B
29:831D   8   8   BNE $29:833F      ; Waiting does not spend the movement timer.
29:831F   8   8   REP #$20
29:8321  16   8   LDA $14
29:8323  16   8   STA $7F80
29:8326  16   8   LDA #$0500
29:8329  16   8   STA $7F83         ; Use speed $0500.
29:832C  16   8   SEP #$20
29:832E   8   8   JSR $874E         ; Integrate along the heading.
29:8331   8   8   JSR $87EA
29:8334   8   8   DEC A
29:8335   8   8   BEQ $29:833B      ; Exactly one clamp returns to rest without decrementing the timer.
29:8337   8   8   DEC $17
29:8339   8   8   BNE $29:833F      ; Continue when time remains.
29:833B   8   8   STZ $02           ; Reset both selectors.
29:833D   8   8   STZ $03
29:833F   8   8   RTS
```

### 29:8340

Slash substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:8340   8   8   LDX $03
29:8342   8   8   JMP ($8345,X)     ; Seven entries. The first four coincide with those of the aimed dash.
```

### 29:8353

Select slash orientation.

```asm
; Source    M   X   Instruction       Interpretation
29:8353   8   8   STZ $16
29:8355   8   8   JSR $8783         ; Clear angular accumulators and velocities.
29:8358   8   8   REP #$20
29:835A  16   8   LDX #$00
29:835C  16   8   LDA $09DD
29:835F  16   8   CMP $05
29:8361  16   8   BCS $29:8365      ; Player X at or to the right of projected actor X selects row zero.
29:8363  16   8   LDX #$02
29:8365  16   8   SEP #$20
29:8367   8   8   LDA $C13B,X       ; The two rows at $06:C13B contain base angle and signed step.
29:836A   8   8   STA $35
29:836C   8   8   LDA $C13C,X
29:836F   8   8   STA $0888         ; Store step -4 or +4.
29:8372   8   8   LDA #$0F
29:8374   8   8   STA $17           ; Start a 15-update delay.
29:8376   8   8   INC $03
29:8378   8   8   INC $03           ; Advance substate.
29:837A   8   8   RTS
```

### 29:837B

Start the slash turn.

```asm
; Source    M   X   Instruction       Interpretation
29:837B   8   8   DEC $17
29:837D   8   8   BNE $29:8392      ; Wait for countdown zero.
29:837F   8   8   LDA #$74
29:8381   8   8   JSL $00851E       ; Shared command call, no projectile allocation.
29:8385   8   8   LDA #$18
29:8387   8   8   STA $088B         ; Schedule 24 turns. The common tail can consume the first immediately.
29:838A   8   8   LDA #$0F
29:838C   8   8   STA $17           ; Reload the timer with fifteen.
29:838E   8   8   INC $03
29:8390   8   8   INC $03           ; Advance substate.
29:8392   8   8   RTS
```

### 29:8393

Finish the slash.

```asm
; Source    M   X   Instruction       Interpretation
29:8393   8   8   LDA $088B
29:8396   8   8   BNE $29:83A0      ; Do not count down while turning.
29:8398   8   8   DEC $17
29:839A   8   8   BNE $29:83A0      ; End the attack only after all fifteen subsequent ticks.
29:839C   8   8   STZ $02           ; Reset the family and nested selector.
29:839E   8   8   STZ $03
29:83A0   8   8   RTS
```

### 29:83A1

Run the death update, then restore the room on expiry.

```asm
; Source    M   X   Instruction       Interpretation
29:83A1   8   8   JSR $85F1         ; Call the controller-specific helper before sampling the frame flag.
29:83A4   8   8   LDA $00C1
29:83A7   8   8   AND #$04
29:83A9   8   8   BEQ $29:83B7      ; Skip the conditional write when bit $04 is clear.
29:83AB   8   8   LDA $09CB
29:83AE   8   8   AND #$02
29:83B0   8   8   BEQ $29:83B7      ; Require global counter $09CB bit $02 for the write.
29:83B2   8   8   LDA #$13
29:83B4   8   8   STA $00C1         ; Write $13 to $00C1.
29:83B7   8   8   REP #$20
29:83B9  16   8   STZ $0000         ; Zero both word offsets for the shared effect helper.
29:83BC  16   8   STZ $0002
29:83BF  16   8   LDA #$0020
29:83C2  16   8   STA $0004         ; X random mask is $20, not a continuous range.
29:83C5  16   8   STA $0006         ; Use the same Y mask.
29:83C8  16   8   LDA #$0007
29:83CB  16   8   STA $0008         ; Supply low-byte cadence mask seven.
29:83CE  16   8   SEP #$20
29:83D0   8   8   JSL $08E10B       ; The shared helper observes counter $09CC before decrementing this timer.
29:83D4   8   8   DEC $12           ; Decrement the byte timer.
29:83D6   8   8   BNE $29:83FF      ; Return while nonzero.
29:83D8   8   8   LDA #$13
29:83DA   8   8   STA $00C1         ; Unconditionally write $13 on the last update.
29:83DD   8   8   REP #$20
29:83DF  16   8   LDA $088E
29:83E2  16   8   STA $1E70         ; Restore saved requested maximum X.
29:83E5  16   8   LDA $0890
29:83E8  16   8   STA $1E7E         ; Restore requested maximum Y.
29:83EB  16   8   LDA $0892
29:83EE  16   8   STA $1E78         ; Restore requested minimum Y.
29:83F1  16   8   SEP #$20
29:83F3   8   8   LDA #$01
29:83F5   8   8   JSL $08DFF5       ; Select row one of the terminal item table after the final shared effect update.
29:83F9   8   8   PLA               ; Discard both bytes of the bank-local indexed JSR return address.
29:83FA   8   8   PLA
29:83FB   8   8   JML $00DB5C       ; Tail cleanup returns directly to the long-call veneer, bypassing the ordinary post-state test.
```

### 29:83FF

Continue the dying state.

```asm
; Source    M   X   Instruction       Interpretation
29:83FF   8   8   RTS               ; Return to the main state recheck.
```

### 29:8400

Dispatch secondary rotation.

```asm
; Source    M   X   Instruction       Interpretation
29:8400   8   8   LDA $16
29:8402   8   8   ASL A             ; Double the mode byte.
29:8403   8   8   TAX
29:8404   8   8   JMP ($8407,X)     ; Modes zero through five have local entries.
```

### 29:8413

No secondary rotation work.

```asm
; Source    M   X   Instruction       Interpretation
29:8413   8   8   RTS               ; Return directly.
```

### 29:8414

Vertical attack spin dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
29:8414   8   8   LDA $19
29:8416   8   8   ASL A
29:8417   8   8   TAX
29:8418   8   8   JMP ($841B,X)     ; Subphase zero sets direction. One accelerates.
```

### 29:841F

Choose spin sign once.

```asm
; Source    M   X   Instruction       Interpretation
29:841F   8   8   STZ $18
29:8421   8   8   REP #$20
29:8423  16   8   STZ $3C           ; Clear spin speed and its ramp magnitude.
29:8425  16   8   STZ $088C
29:8428  16   8   LDA $09DD
29:842B  16   8   CMP $05           ; Compare player X with the projected center.
29:842D  16   8   SEP #$20
29:842F   8   8   BCS $29:8433      ; Keep zero for equal or right.
29:8431   8   8   INC $18           ; Left selects positive spin.
29:8433   8   8   INC $19           ; Advance the rotation subphase.
29:8435   8   8   RTS
```

### 29:8436

Ramp vertical-attack spin.

```asm
; Source    M   X   Instruction       Interpretation
29:8436   8   8   REP #$21
29:8438  16   8   LDA $088C
29:843B  16   8   ADC #$0008        ; Add eight per update.
29:843E  16   8   CMP #$0800
29:8441  16   8   BCC $29:8446      ; Cap at $0800.
29:8443  16   8   LDA #$0800
29:8446  16   8   STA $088C         ; Retain the unsigned magnitude.
29:8449  16   8   LDX $18
29:844B  16   8   BNE $29:8451      ; A nonzero sign selector keeps the magnitude positive.
29:844D  16   8   EOR #$FFFF
29:8450  16   8   INC A
29:8451  16   8   STA $3C           ; Store the signed velocity.
29:8453  16   8   SEP #$20
29:8455   8   8   RTS
```

### 29:8456

Shared dash and slash rotation dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
29:8456   8   8   LDA $19
29:8458   8   8   ASL A
29:8459   8   8   TAX
29:845A   8   8   JMP ($845D,X)     ; Subphase zero initializes, one accelerates.
```

### 29:8461

Initialize the roll.

```asm
; Source    M   X   Instruction       Interpretation
29:8461   8   8   REP #$20
29:8463  16   8   LDA #$1000
29:8466  16   8   STA $1A           ; Initialize the first rotation accumulator to $1000.
29:8468  16   8   STZ $2D           ; Reset signed roll velocity.
29:846A  16   8   SEP #$20
29:846C   8   8   INC $19           ; Advance the roll subphase.
29:846E   8   8   RTS
```

### 29:846F

Retarget periodically and detect ramp overflow.

```asm
; Source    M   X   Instruction       Interpretation
29:846F   8   8   LDA $09CB
29:8472   8   8   AND #$0F
29:8474   8   8   BNE $29:8480      ; Every sixteenth $09CB update can retarget.
29:8476   8   8   LDA $3E
29:8478   8   8   BNE $29:8480      ; A set ready latch blocks retargeting.
29:847A   8   8   JSR $84CD         ; Read target and heading again.
29:847D   8   8   JSR $84FD         ; Choose a turn.
29:8480   8   8   REP #$21
29:8482  16   8   LDA $2D
29:8484  16   8   ADC #$0006
29:8487  16   8   STA $2D           ; Store the previous roll speed plus six.
29:8489  16   8   LDA #$0800
29:848C  16   8   CMP $2D
29:848E  16   8   BCS $29:8499      ; At or below $0800 do not set readiness.
29:8490  16   8   STA $2D           ; Clamp only on overshoot.
29:8492  16   8   SEP #$20
29:8494   8   8   LDA #$01
29:8496   8   8   STA $3E           ; Signal the primary attack path.
29:8498   8   8   RTS
```

### 29:8499

Roll still accelerating.

```asm
; Source    M   X   Instruction       Interpretation
29:8499  16   8   SEP #$20          ; Restore byte A.
29:849B   8   8   RTS
```

### 29:849C

Update active base-angle turns once per common tail.

```asm
; Source    M   X   Instruction       Interpretation
29:849C   8   8   LDA $0889
29:849F   8   8   BEQ $29:84AC      ; Skip the first zero counter.
29:84A1   8   8   DEC $0889
29:84A4   8   8   CLC
29:84A5   8   8   LDA $33
29:84A7   8   8   ADC $0886
29:84AA   8   8   STA $33           ; Add its signed step after decrementing.
29:84AC   8   8   LDA $088A
29:84AF   8   8   BEQ $29:84BC      ; Repeat for axis two.
29:84B1   8   8   DEC $088A
29:84B4   8   8   CLC
29:84B5   8   8   LDA $34
29:84B7   8   8   ADC $0887
29:84BA   8   8   STA $34           ; Store the second base angle.
29:84BC   8   8   LDA $088B
29:84BF   8   8   BEQ $29:84CC      ; Skip axis three when no turns remain.
29:84C1   8   8   DEC $088B         ; Decrement before adding the current step.
29:84C4   8   8   CLC
29:84C5   8   8   LDA $35
29:84C7   8   8   ADC $0888
29:84CA   8   8   STA $35           ; Wrap the third base angle as a byte.
29:84CC   8   8   RTS
```

### 29:84CD

Latch the target and request a heading.

```asm
; Source    M   X   Instruction       Interpretation
29:84CD   8   8   REP #$20
29:84CF  16   8   SEC
29:84D0  16   8   LDA $09DD
29:84D3  16   8   STA $0880         ; Snapshot player X.
29:84D6  16   8   SBC $37
29:84D8  16   8   STA $7F80         ; Give command input the player minus anchor X.
29:84DB  16   8   SEC
29:84DC  16   8   LDA $09E0
29:84DF  16   8   STA $0882         ; Snapshot player Y.
29:84E2  16   8   SBC $3A
29:84E4  16   8   STA $7F83         ; Give the analogous Y difference.
29:84E7  16   8   SEP #$20
29:84E9   8   8   LDA #$02
29:84EB   8   8   LDY #$1F
29:84ED   8   8   JSL $7E2683       ; Use command $1F.
29:84F1   8   8   REP #$20
29:84F3  16   8   LDA $7F86
29:84F6  16   8   STA $14           ; Save the returned heading word.
29:84F8  16   8   LSR A
29:84F9  16   8   LSR A
29:84FA  16   8   SEP #$20
29:84FC   8   8   RTS
```

### 29:84FD

Choose the shorter 128-unit turn.

```asm
; Source    M   X   Instruction       Interpretation
29:84FD   8   8   REP #$20
29:84FF  16   8   LDA $14
29:8501  16   8   LSR A
29:8502  16   8   LSR A
29:8503  16   8   SEP #$20
29:8505   8   8   EOR #$FF
29:8507   8   8   CLC
29:8508   8   8   ADC #$20          ; Complement then add $20 to obtain 31 minus the quarter heading.
29:850A   8   8   AND #$7F
29:850C   8   8   STA $0000         ; Save the target modulo 128.
29:850F   8   8   SEC
29:8510   8   8   SBC $35
29:8512   8   8   AND #$7F
29:8514   8   8   STA $0002         ; Store forward distance modulo 128.
29:8517   8   8   SEC
29:8518   8   8   LDA $35
29:851A   8   8   SBC $0000         ; Compute the reverse distance.
29:851D   8   8   AND #$7F
29:851F   8   8   LDX #$FC
29:8521   8   8   CMP $0002
29:8524   8   8   BCC $29:852B      ; Only a strictly shorter reverse trip selects -4. Ties use +4.
29:8526   8   8   LDA $0002
29:8529   8   8   LDX #$04
29:852B   8   8   STX $0888         ; Commit the signed step.
29:852E   8   8   LSR A
29:852F   8   8   LSR A
29:8530   8   8   STA $088B         ; Divide distance by four with truncation.
29:8533   8   8   RTS
```

### 29:8534

Form the three angle bytes.

```asm
; Source    M   X   Instruction       Interpretation
29:8534   8   8   LDA #$00
29:8536   8   8   STA $1E28
29:8539   8   8   CLC
29:853A   8   8   LDA $33
29:853C   8   8   ADC $1B
29:853E   8   8   STA $22           ; First base angle plus the high byte of its accumulator.
29:8540   8   8   STA $1E29
29:8543   8   8   CLC
29:8544   8   8   LDA $34
29:8546   8   8   ADC $1D
29:8548   8   8   STA $23           ; Second base angle plus the high byte of its accumulator.
29:854A   8   8   STA $1E2A
29:854D   8   8   CLC
29:854E   8   8   LDA $35
29:8550   8   8   ADC $1F
29:8552   8   8   STA $24           ; Third base angle plus the high byte of its accumulator.
29:8554   8   8   STA $1E2B
```

### 29:857E

Set the reference depth and command inputs.

```asm
; Source    M   X   Instruction       Interpretation
29:857E   8   8   REP #$20
29:8580  16   8   LDA #$0000
29:8583  16   8   STA $7F81         ; Initialize the X component to zero.
29:8586  16   8   LDA #$0000
29:8589  16   8   STA $7F84         ; Initialize the Y component to zero.
29:858C  16   8   LDA #$FF80
29:858F  16   8   STA $7F87         ; Use reference depth -128.
29:8592  16   8   SEP #$20
29:8594   8   8   STZ $7F80
29:8597   8   8   STZ $7F83
29:859A   8   8   STZ $7F86
29:859D   8   8   LDA $22
29:859F   8   8   STA $7F89         ; Pass the first of the three combined angles.
29:85A2   8   8   LDA $23
29:85A4   8   8   STA $7F8A
29:85A7   8   8   LDA $24
29:85A9   8   8   STA $7F8B
29:85AC   8   8   STZ $7F8F
29:85AF   8   8   LDA $0894
29:85B2   8   8   STA $7F90         ; Pass the low scale byte.
29:85B5   8   8   LDA $0895
29:85B8   8   8   STA $7F91         ; Pass the high scale byte.
29:85BB   8   8   LDA #$10
29:85BD   8   8   STZ $7F8C
29:85C0   8   8   STA $7F8D         ; Store the middle parameter byte.
29:85C3   8   8   STZ $7F8E
```

### 29:85C6

Project the reference depth and calculate the current center.

```asm
; Source    M   X   Instruction       Interpretation
29:85C6   8   8   LDA #$02
29:85C8   8   8   LDY #$2D
29:85CA   8   8   JSL $7E2683       ; Command $2D returns offsets for the reference point.
29:85CE   8   8   REP #$20
29:85D0  16   8   SEC
29:85D1  16   8   LDA $37
29:85D3  16   8   SBC $7F80
29:85D6  16   8   STA $05           ; Center X is integer anchor X minus the reference offset.
29:85D8  16   8   SEC
29:85D9  16   8   LDA $3A
29:85DB  16   8   SBC $7F83
29:85DE  16   8   STA $08           ; Repeat for Y.
29:85E0  16   8   LDA $7F80
29:85E3  16   8   STA $31           ; Save reference X.
29:85E5  16   8   LDA $7F83
29:85E8  16   8   STA $10           ; Save reference Y.
29:85EA  16   8   SEP #$20
29:85EC   8   8   RTS
```

### 29:85F1

Position gate for the control byte.

```asm
; Source    M   X   Instruction       Interpretation
29:85F1   8   8   REP #$21
29:85F3  16   8   LDA $1E5D
29:85F6  16   8   ADC #$0080        ; Add 128 to current camera X.
29:85F9  16   8   SEC
29:85FA  16   8   SBC $05
29:85FC  16   8   CLC
29:85FD  16   8   ADC #$00E0
29:8600  16   8   CMP #$01C0        ; Compare the wrapped difference plus 224 against 448.
29:8603  16   8   BCS $29:8641      ; Outside the horizontal range select the alternate control value.
29:8605  16   8   LDA $1E60
29:8608  16   8   ADC #$0080
29:860B  16   8   SEC
29:860C  16   8   SBC $08
29:860E  16   8   CLC
29:860F  16   8   ADC #$00E0
29:8612  16   8   CMP #$01C0
29:8615  16   8   BCS $29:8641      ; Apply the same range test to Y.
29:8617  16   8   SEC
29:8618  16   8   LDA $05
29:861A  16   8   SBC $1E5D
29:861D  16   8   EOR #$FFFF
29:8620  16   8   INC A
29:8621  16   8   CLC
29:8622  16   8   ADC #$0030
29:8625  16   8   STA $00BD         ; Save camera X minus actor X plus 48.
29:8628  16   8   SEC
29:8629  16   8   LDA $08
29:862B  16   8   SBC $1E60
29:862E  16   8   EOR #$FFFF
29:8631  16   8   INC A
29:8632  16   8   CLC
29:8633  16   8   ADC #$0030
29:8636  16   8   STA $00BF         ; Save camera Y minus actor Y plus 48.
29:8639  16   8   SEP #$30
29:863B   8   8   LDA #$17
29:863D   8   8   STA $00C1         ; Select $17 for an accepted position.
29:8640   8   8   RTS
```

### 29:8641

Outside the display window.

```asm
; Source    M   X   Instruction       Interpretation
29:8641  16   8   SEP #$30
29:8643   8   8   LDA #$13
29:8645   8   8   STA $00C1         ; Select $13 on either rejected axis.
29:8648   8   8   RTS
```

### 29:8649

Save the actor position and visit the projected samples from six down to zero.

```asm
; Source    M   X   Instruction       Interpretation
29:8649   8   8   LDA $04
29:864B   8   8   PHA               ; Save the fractional X byte first. The following pushes preserve the rest of both coordinates.
29:864C   8   8   LDA $05
29:864E   8   8   PHA
29:864F   8   8   LDA $06
29:8651   8   8   PHA
29:8652   8   8   LDA $07
29:8654   8   8   PHA
29:8655   8   8   LDA $08
29:8657   8   8   PHA
29:8658   8   8   LDA $09
29:865A   8   8   PHA
29:865B   8   8   LDA #$06
29:865D   8   8   STA $0897         ; Initialize the shared sample index to six.
29:8660   8   8   REP #$20
29:8662  16   8   STZ $7F81
29:8665  16   8   STZ $7F84
29:8668  16   8   LDA $0897         ; A word read includes the adjacent byte. After doubling, eight-bit TAX uses only the low byte.
29:866B  16   8   ASL A
29:866C  16   8   TAX
29:866D  16   8   LDA $C0EE,X       ; DB $06:C0EE supplies seven signed depth words.
29:8670  16   8   STA $7F87         ; Supply the depth at the Z input.
29:8673  16   8   SEP #$20
29:8675   8   8   STZ $7F80
29:8678   8   8   STZ $7F83
29:867B   8   8   STZ $7F86
29:867E   8   8   LDA $22
29:8680   8   8   STA $7F89         ; Copy the three combined angle bytes.
29:8683   8   8   LDA $23
29:8685   8   8   STA $7F8A
29:8688   8   8   LDA $24
29:868A   8   8   STA $7F8B
29:868D   8   8   STZ $7F8F
29:8690   8   8   LDA $0894
29:8693   8   8   STA $7F90         ; Copy both scale bytes.
29:8696   8   8   LDA $0895
29:8699   8   8   STA $7F91
29:869C   8   8   LDA #$10
29:869E   8   8   STZ $7F8C
29:86A1   8   8   STA $7F8D
29:86A4   8   8   STZ $7F8E
29:86A7   8   8   LDA #$02
29:86A9   8   8   LDY #$2D
29:86AB   8   8   JSL $7E2683       ; Use command $2D through WRAM.
29:86AF   8   8   REP #$20
29:86B1  16   8   CLC
29:86B2  16   8   LDA $37
29:86B4  16   8   ADC $7F80
29:86B7  16   8   SEC
29:86B8  16   8   SBC $31
29:86BA  16   8   STA $05           ; Replace integer X for this sample, subtracting the reference offset.
29:86BC  16   8   CLC
29:86BD  16   8   LDA $3A
29:86BF  16   8   ADC $7F83
29:86C2  16   8   SEC
29:86C3  16   8   SBC $10
29:86C5  16   8   STA $08           ; Replace integer Y analogously.
29:86C7  16   8   SEP #$20
29:86C9   8   8   LDA $0897
29:86CC   8   8   CMP #$03
29:86CE   8   8   BCS $29:86DC      ; Indexes 3 through 6 take the hub path.
29:86D0   8   8   STZ $28           ; Blade samples use response selector zero.
29:86D2   8   8   JSL $08D79A       ; Run the shared weapon scan.
29:86D6   8   8   JSL $08D752       ; Only blade samples also run the player and ride contact helper.
29:86DA   8   8   BRA $29:86FC      ; Advance to the next sample.
```

### 29:86DC

Evaluate a hub hit while saving its exact result flags.

```asm
; Source    M   X   Instruction       Interpretation
29:86DC   8   8   LDA #$06
29:86DE   8   8   STA $28           ; Select weapon response row six.
29:86E0   8   8   JSL $08D79A       ; Scan eligible weapons.
29:86E4   8   8   BEQ $29:86FC      ; Zero skips feedback.
29:86E6   8   8   PHP               ; Preserve the negative flag from the scan.
29:86E7   8   8   LDA #$1E
29:86E9   8   8   STA $089A         ; Set the feedback counter to thirty.
29:86EC   8   8   PLP               ; Restore the flags overwritten by the timer load.
```

### 29:86ED

Negative hub result enters death.

```asm
; Source    M   X   Instruction       Interpretation
29:86ED   8   8   BPL $29:86FC      ; A nonnegative result continues sampling.
29:86EF   8   8   LDA #$04
29:86F1   8   8   STA $01           ; Set main state four.
29:86F3   8   8   LDA #$FF
29:86F5   8   8   STA $12           ; Set a 255-update death countdown.
29:86F7   8   8   STZ $089A         ; Suppress the hit timer.
29:86FA   8   8   BRA $29:8701      ; Leave the loop without processing lower sample indices.
```

### 29:86FC

Advance or restore the position.

```asm
; Source    M   X   Instruction       Interpretation
29:86FC   8   8   DEC $0897         ; Count down by one.
29:86FF   8   8   BPL $29:8714      ; Repeat while nonnegative.
29:8701   8   8   PLA
29:8702   8   8   STA $09           ; Restore all six coordinate bytes in reverse push order.
29:8704   8   8   PLA
29:8705   8   8   STA $08
29:8707   8   8   PLA
29:8708   8   8   STA $07
29:870A   8   8   PLA
29:870B   8   8   STA $06
29:870D   8   8   PLA
29:870E   8   8   STA $05
29:8710   8   8   PLA
29:8711   8   8   STA $04           ; Restore the original X fraction last.
29:8713   8   8   RTS
```

### 29:8714

Continue sampling.

```asm
; Source    M   X   Instruction       Interpretation
29:8714   8   8   JMP $8660         ; Return to command setup without pushing the coordinates again.
```

### 29:8717

Select signed movement vectors and integrate 16.8 coordinates.

```asm
; Source    M   X   Instruction       Interpretation
29:8717   8   8   LDA $13
29:8719   8   8   ASL A
29:871A   8   8   ASL A
29:871B   8   8   ASL A             ; Direction times eight gives a row offset.
29:871C   8   8   CLC
29:871D   8   8   ADC $C111,X       ; Add the indexed group base byte. X zero supplies four and X two supplies twenty.
29:8720   8   8   TAX
29:8721   8   8   CLC
29:8722   8   8   LDA $36
29:8724   8   8   ADC $C111,X       ; Add the horizontal fractional byte first.
29:8727   8   8   STA $36
29:8729   8   8   LDA $37
29:872B   8   8   ADC $C112,X
29:872E   8   8   STA $37           ; Carry propagates to the first integer byte.
29:8730   8   8   LDA $38
29:8732   8   8   ADC $C113,X
29:8735   8   8   STA $38           ; Store the final horizontal byte.
29:8737   8   8   CLC               ; Clear carry between axes.
29:8738   8   8   LDA $39
29:873A   8   8   ADC $C115,X       ; The vertical displacement begins four bytes after horizontal.
29:873D   8   8   STA $39
29:873F   8   8   LDA $3A
29:8741   8   8   ADC $C116,X
29:8744   8   8   STA $3A           ; Carry reaches integer Y.
29:8746   8   8   LDA $3B
29:8748   8   8   ADC $C117,X
29:874B   8   8   STA $3B           ; Complete the vertical sum.
29:874D   8   8   RTS
```

### 29:874E

Integrate command results into the anchor.

```asm
; Source    M   X   Instruction       Interpretation
29:874E   8   8   LDA #$02
29:8750   8   8   LDY #$10
29:8752   8   8   JSL $7E2683       ; Dispatch command $10 through WRAM.
29:8756   8   8   CLC
29:8757   8   8   LDA $36
29:8759   8   8   ADC $7F86
29:875C   8   8   STA $36           ; Start X at its fractional byte.
29:875E   8   8   LDA $37
29:8760   8   8   ADC $7F87
29:8763   8   8   STA $37
29:8765   8   8   LDA $38
29:8767   8   8   ADC $7F88
29:876A   8   8   STA $38           ; Finish X with propagated carry.
29:876C   8   8   CLC
29:876D   8   8   LDA $39
29:876F   8   8   ADC $7F89
29:8772   8   8   STA $39           ; Add Y directly in native screen coordinates.
29:8774   8   8   LDA $3A
29:8776   8   8   ADC $7F8A
29:8779   8   8   STA $3A
29:877B   8   8   LDA $3B
29:877D   8   8   ADC $7F8B
29:8780   8   8   STA $3B           ; Finish Y with propagated carry.
29:8782   8   8   RTS
```

### 29:8783

Reset angular state.

```asm
; Source    M   X   Instruction       Interpretation
29:8783   8   8   REP #$20
29:8785  16   8   STZ $1A           ; Clear all three word accumulators.
29:8787  16   8   STZ $1C
29:8789  16   8   STZ $1E
29:878B  16   8   STZ $29           ; Clear the corresponding three velocity words.
29:878D  16   8   STZ $2D
29:878F  16   8   STZ $3C
29:8791  16   8   SEP #$20          ; Restore byte A.
29:8793   8   8   RTS
```

### 29:8794

Accumulate three word angular velocities.

```asm
; Source    M   X   Instruction       Interpretation
29:8794   8   8   REP #$20
29:8796  16   8   CLC
29:8797  16   8   LDA $1A
29:8799  16   8   ADC $29
29:879B  16   8   STA $1A           ; Commit the first sum.
29:879D  16   8   CLC
29:879E  16   8   LDA $1C
29:87A0  16   8   ADC $2D
29:87A2  16   8   STA $1C           ; Commit the second sum with independent carry.
29:87A4  16   8   CLC
29:87A5  16   8   LDA $1E
29:87A7  16   8   ADC $3C
29:87A9  16   8   STA $1E           ; Commit the third sum with independent carry.
29:87AB  16   8   SEP #$20
29:87AD   8   8   RTS
```

### 29:87AE

Hit feedback counter in combat.

```asm
; Source    M   X   Instruction       Interpretation
29:87AE   8   8   LDA $089A
29:87B1   8   8   BEQ $29:87D9      ; Zero performs no update.
29:87B3   8   8   DEC $089A         ; Decrement before selecting the update row.
29:87B6   8   8   BNE $29:87B8      ; Both outcomes reach the same next instruction.
29:87B8   8   8   LDA $089A
29:87BB   8   8   AND #$02          ; Bit one controls a zero or eight byte offset.
29:87BD   8   8   ASL A
29:87BE   8   8   ASL A
29:87BF   8   8   TAX
29:87C0   8   8   REP #$20
29:87C2  16   8   LDA $C13F,X
29:87C5  16   8   STA $0302
29:87C8  16   8   LDA $C141,X
29:87CB  16   8   STA $0304
29:87CE  16   8   LDA $C143,X
29:87D1  16   8   STA $0306
29:87D4  16   8   SEP #$20
29:87D6   8   8   INC $00A1         ; Publish one update.
29:87D9   8   8   RTS
```

### 29:87DA

Ordered common combat tail.

```asm
; Source    M   X   Instruction       Interpretation
29:87DA   8   8   JSR $8400         ; Process secondary rotation mode.
29:87DD   8   8   JSR $849C         ; Apply the turn helper.
29:87E0   8   8   JSR $8794         ; Integrate angular velocities.
29:87E3   8   8   JSR $8534         ; Refresh projection.
29:87E6   8   8   JSR $85F1         ; Set position-dependent display control flags.
29:87E9   8   8   RTS
```

### 29:87EA

Clamp anchor X and count modified axes.

```asm
; Source    M   X   Instruction       Interpretation
29:87EA   8   8   LDX #$00          ; Start the count at zero.
29:87EC   8   8   REP #$20
29:87EE  16   8   LDA $37
29:87F0  16   8   CMP #$0E20
29:87F3  16   8   BCS $29:87FA      ; At or above $0E20 continue to the upper test. Equality survives.
29:87F5  16   8   LDA #$0E21
29:87F8  16   8   BRA $29:8802      ; Below the lower limit move one pixel inside, to $0E21.
```

### 29:87FA

Complete the horizontal bound and start Y.

```asm
; Source    M   X   Instruction       Interpretation
29:87FA  16   8   CMP #$0EE0
29:87FD  16   8   BCC $29:8805      ; X below $0EE0 avoids a write.
29:87FF  16   8   LDA #$0EDF
29:8802  16   8   STA $37           ; Write corrected integer X only.
29:8804  16   8   INX               ; Count one clamped axis.
29:8805  16   8   LDA $3A
29:8807  16   8   CMP #$0138
29:880A  16   8   BCS $29:8811      ; Y equality at $0138 survives.
29:880C  16   8   LDA #$0139
29:880F  16   8   BRA $29:8819      ; Below the lower bound select $0139.
```

### 29:8811

Return a count, not a boolean.

```asm
; Source    M   X   Instruction       Interpretation
29:8811  16   8   CMP #$01D8
29:8814  16   8   BCC $29:881C      ; Y below $01D8 avoids the upper clamp.
29:8816  16   8   LDA #$01D7
29:8819  16   8   STA $3A           ; Correct only the integer Y word.
29:881B  16   8   INX               ; Count a second clamped axis when appropriate.
29:881C  16   8   SEP #$20
29:881E   8   8   TXA               ; Return 0, 1 or 2 in A.
29:881F   8   8   RTS
```

### 29:BA44

Replacement controller dispatch only.

```asm
; Source    M   X   Instruction       Interpretation
29:BA44   8   8   LDA $0B
29:BA46   8   8   AND #$7F          ; Mask bit seven of +$0B. With unchanged subtype zero the first table entry applies.
29:BA48   8   8   TAX
29:BA49   8   8   JSR ($BA4D,X)     ; Do not conflate the replacement table with the original Chop Register state table.
29:BA4C   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X2-ChopRegister.md`
- `XSharp.Enemies.X2/Enemies/Functional/ChopRegisterMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/ChopRegister.cs`
- `XSharp.Enemies.X2/Assets/Enemies/ChopRegister.json`
- `XSharp.Tests/X2ChopRegisterReviewTests.cs`
- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`

## Open questions

- The $1FAE test is for variant four exactly. It is insufficient to identify an already-cleared fight. The reviewed ChopRegister class has no substitution or room-limit writer. Any earlier stage-level substitution and actual player control timing remain unverified.
- No emulator playback or Cx4 rendering verification was performed. The WRAM call addresses are encoded long operands. The command internals and equivalence of the managed projection are outside this review.
- Terminal item and RNG disparity. ChopRegister.DropItems suppresses the normal drop while Dying. AdvanceDeath handles the periodic effects and calls Break on expiry. The reviewed host methods contain no matching final row-one draw. Native $29:83F5 always consumes an extra draw and attempts a small-object allocation before cleanup. With a free slot the byte ranges 0..59, 60..144, 145..194, 195..239 and 240..255 select ID/subtype $02/$02, $02/$00, $01/$01, $01/$00 and ID $04 respectively. No actual item outcome or subsequent RNG divergence was measured.
- The native approach saves integer X before clamping and passes the clamp comparison carry through DEC and LDX to $08:E52D. The helper uses SBC and ADC without normalizing carry. ChopRegisterMotion.Approaching clamps first and compares the resulting X using an absolute difference. With no clamping and ordinary in-room coordinates the predicates agree. A two-axis correction and surrounding values on the 48-pixel boundary warrant a separate comparison.
- The regular enemy dispatcher writes the previous integer position at +$22 and +$24 before calling the actor. Projection rewrites +$22..+$24 on updates that run it. The main controller still reaches the sample path following early opening returns. The managed class computes parts from its stored motion and enables shot acceptance at Loading. Actual pre-growth contact and off-screen handling require a frame trace.
- The native rotation cadence and death display test use $09CB, while the timed command and offsets use $09CC. The managed bridge uses Engine.FrameCounter for both. Their phase relationship and the behavior of an exhausted native small-object pool were not tested.
