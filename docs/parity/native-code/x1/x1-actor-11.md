# X1 — Road Attacker slot relocation, shell ownership and damage phases

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 3 ID $11 controls the chassis. The three stage 00 placements all select subtype zero. A separate type 2 trigger starts the carrier that can issue subtype $80. Slot order matters. At $81:D66E a free record below the chassis receives only the first 32 bytes of the chassis and a reset phase. The source slot is retired, so an ascending ordinary sweep needs another pass for initialization. Only a higher free record becomes shell $12 immediately. The moving and stopped driverless phases share the same weapon box but use different physical decks. The turn case delays HP-driven phase changes. Final carrier credit depends on the previous weapon result retained across destruction. The 68 lowering samples, 34 launch offsets, 16 firing delays and four reachable stun offsets agree with the C# motion tables and formulas. It does not assert that every boundary occurred in a recording. The stage $00 linked-delivery probe now covers three requests by one carrier before the first projectile contact boundary. The $86:CB06 turn table and flight comparison belong to x1-actor-1a. In the isolated linked chassis test, a nonlethal pellet on either delivery phase pauses the table for four visits. The saved phase is the one after the motion update.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| ROM bank $85 | $855B | 7 | Stage 00 record 81, type 3 ID $11, subtype zero at (5880,388). The other defaults are record 82 at $85:8563 (6000,388) and record 84 at $85:8573 (6536,436). | `80:DB9D`, `80:DBBD` |
| Low WRAM | $0E68 | 960 | Fifteen $40-byte regular slots. Chassis, shell, carrier and clamp all consume this pool. | `80:D502`, `80:D512`, `80:D515` |
| Chassis $11 direct page | +$00 | 1 | Activity byte. Clearing the old slot after a move stops the common weapon path. | `81:D54A`, `81:D681` |
| Chassis $11 direct page | +$01 | 1 | Even main state offset from 0 through $0E. A relocated record resets to zero. | `81:D545`, `81:D57B`, `81:D585`, `81:D67E`, `81:DAAD`, `81:DADE`, `81:DC6B` |
| Chassis $11 direct page | +$05 | 2 | Integer X. The subpixel byte at +$04 is separate. | `81:D59C`, `81:D5D9`, `81:DA9F`, `81:DAC7`, `81:DC61` |
| Chassis $11 direct page | +$08 | 2 | Integer Y. The common retirement test treats this as unsigned. | `81:D5A9`, `81:DA9A`, `81:DAD0` |
| Chassis $11 direct page | +$0B | 1 | Nonnegative for all stage records. A carrier writes $80 to bypass admission by position and tile. | `81:D5D3`, `81:D5B0`, `81:D627`, `81:D6A6`, `88:9534` |
| Chassis $11 direct page | +$0C | 2 | Placement claim or raw carrier slot address, selected by subtype bit seven. | `88:953A`, `81:D6D9`, `81:DA94`, `81:DAC2` |
| Chassis $11 direct page | +$11 | 1 | Attributes. Bits 1..3 are saved at setup and cleared for a hit. Bit 6 indicates right facing. | `81:D543`, `81:D563`, `81:D631` |
| Chassis $11 direct page | +$12 | 1 | Ordering value. Use 6 unless a single peer already has 6, in which case choose 2. The companion receives 4 or 0 respectively. | `81:D602`, `81:D621`, `81:D6A3` |
| Chassis $11 direct page | +$20 | 2 | Current bounds pointer in bank $86, temporarily replaced for the weapon scan. | `81:D553`, `81:D58E`, `81:D691` |
| Chassis $11 direct page | +$26 | 1 | Initial contact value two. | `81:D64D` |
| Chassis $11 direct page | +$27 | 1 | Initial HP five. Only the low seven bits govern stun and stage changes. | `81:D565`, `81:D649` |
| Chassis $11 direct page | +$29 | 2 | Signed horizontal and vertical terrain offsets. Admission samples (0,16). | `81:D5E5`, `81:D5E7` |
| Chassis $11 direct page | +$31 | 1 | Current weapon result latch. A nonzero result sets it to one after state execution. | `81:D557`, `81:D55F` |
| Chassis $11 direct page | +$33 | 2 | Address of the upper shell, stored only when the allocator returns a higher slot. | `81:D68C`, `81:D6B0` |
| Shell $12 direct page | +$33 | 2 | Backlink to the chassis. Both pointers are low WRAM addresses. | `81:D689` |
| Chassis $11 direct page | +$35 | 1 | Lowering and launch index during delivery. Both phases start at zero. | `81:D62F`, `81:DAA3`, `81:DAAF`, `81:DAD4` |
| Chassis $11 direct page | +$38 | 2 | Weapon box address, initially $C8DF. Geometry remains independent of shell suspension. | `81:D551`, `81:D693` |
| Chassis $11 direct page | +$3B | 1 | Remaining hit-stun updates. Loaded with four or cleared immediately by a lethal result. | `81:D56D`, `81:D587`, `81:D5D1`, `81:DC4B` |
| Chassis $11 direct page | +$3C | 1 | Saved phase across stun. Additional hits do not replace it while in $0A. | `81:D577`, `81:D583`, `81:DC69` |
| Chassis $11 direct page | +$3D | 1 | Mask of the original attribute bits 1 through 3. | `81:D541`, `81:D635` |
| ROM bank $86 | $C913 | 4 | The four reachable signed shake bytes are read in reverse order. The net displacement is one pixel left. | `81:DC4F`, `81:DC61` |
| ROM bank $85 | $81F6 | 136 | 68 signed words. First value -23 yields a net offset of -43. Final value 40 yields +20. | `81:DA8C`, `81:DAA7` |
| ROM bank $85 | $827E | 68 | 34 signed horizontal offsets added to the current carrier X. No copy of its fractional byte. | `81:DABE`, `81:DAD8` |
| Clamp $1B direct page | +$0C | 2 | Copy of the carrier pointer used by the independent follow routine. | `81:D6DB`, `82:A174` |
| Clamp $1B direct page | +$20 | 2 | Second word populated with the chassis address by the spawner. Its later uses were not inferred from this store. | `81:D6D6` |
| Chassis $11 direct page | +$02 | 1 | Substate byte offset in pursuit, moving or stopped tables. Destruction treats it as an entry flag. | `81:D6E1`, `81:D805`, `81:D992`, `81:D9E1` |
| Chassis $11 direct page | +$03 | 1 | Pursuit entry latch. Transitions normally clear it so the new case can set timers and selectors. | `81:D6F3`, `81:D740`, `81:D772`, `81:D7FA` |
| Chassis $11 direct page | +$1A | 2 | Signed horizontal velocity in 8.8 units. Drive caps at magnitude 512 after movement. Driverless speed targets 384 or 256 after landing. | `81:DB11`, `81:DB1D`, `81:DB33`, `81:D85B`, `81:D8AE`, `81:D906`, `81:D981` |
| Chassis $11 direct page | +$1C | 2 | Signed upward velocity. Subtracted from position. Pursuit fall checks the -2048 limit after integration. | `81:D709`, `81:D713`, `81:D723`, `81:D725`, `81:D983` |
| Chassis $11 direct page | +$1E | 1 | Vertical decrement, 48 during ordinary falling. | `81:D6F9`, `81:D758`, `81:D8C4`, `81:D987` |
| Chassis $11 direct page | +$1F | 1 | Horizontal acceleration magnitude, 16 while enabled. The speed cap clears the combined word. | `81:D756`, `81:D7D2`, `81:DB1F`, `81:DB35` |
| Chassis $11 direct page | +$2B | 1 | Terrain contact mask. Bits 0 and 1 indicate sides. Bit 2 marks floor. The stopped setup branch tests the entire byte. | `81:D717`, `81:D8D0`, `81:D9D1`, `81:D9F9` |
| Chassis $11 direct page | +$2F | 1 | Airborne marker set to $FF on the drive fallback and cleared at landing. | `81:D727`, `81:D77F`, `81:D8C8`, `81:D964` |
| Chassis $11 direct page | +$35 | 1 | In pursuit, a 32-tick wait or 20-tick brake counter. In states 4 and 6, a 255-tick rider timeout. | `81:D797`, `81:D7D6`, `81:D82D`, `81:D831`, `81:D9A4`, `81:D9A8` |
| Chassis $11 direct page | +$36 | 1 | Shot cooldown measured in drive updates. Successful reloads produce 71, 91 or 101. An allocation miss reloads one. | `81:DC6E`, `81:DCB4`, `81:DCBD` |
| Chassis $11 direct page | +$37 | 1 | Pending horizontal direction in bit 6, consumed when entering drive. | `81:D746`, `81:D802` |
| Chassis $11 direct page | +$3A | 1 | Player-facing inhibit. Obstacle turns load 60. Only a drive call decrements it. | `81:D761`, `81:D765`, `81:DC2F` |
| Shell $12 direct page | +$2C | 1 | Shell rider indication sampled by the chassis before the later shell dispatch. | `81:D824`, `81:D99B` |
| Shell $12 direct page | +$37 | 1 | Spring impulse. A landing requests four pixels. | `81:D72F`, `81:D96C` |
| Shell $12 direct page | +$3B | 1 | Firing signal set only after a projectile allocation succeeds. | `81:DCB8` |
| Projectile $0A slot | +$05 | 2 | Projectile integer X receives car X plus or minus 24. No fraction write occurs. | `81:DC98` |
| Projectile $0A slot | +$08 | 2 | Projectile integer Y receives car Y minus twelve. | `81:DCA1` |
| ROM bank $86 | $C91B | 16 | Sixteen delay bytes indexed by the low nibble of one random result. The caller increments the selected value after storing it. | `81:DCAA`, `81:DCB1`, `81:DCBD` |
| Chassis $11 direct page | +$32 | 1 | Cause retained when low HP becomes zero at the stage check. Final delivery credit requires this byte to be nonzero. | `81:DB53`, `81:DA78` |
| Carrier $1A direct page | +$0E | 1 | Delivered vehicle destruction credit. The carrier checks for at least two before changing action. | `81:DA80`, `88:9461` |
| Chassis $11 direct page | +$35 | 1 | During final destruction this byte counts down from five for each subsequent burst. | `81:DA29`, `81:DA2F`, `81:DA37` |
| Chassis $11 direct page | +$36 | 1 | Remaining offset bursts, decremented from three before lookup. | `81:DA2D`, `81:DA33`, `81:DA39` |
| Small effect $0F slot | +$0C | 2 | The three groups all pass the chassis address to small class $0F. | `81:DB86`, `81:DBB8`, `81:DBEA` |
| ROM bank $86 | $C8F5 | 24 | Three contiguous lists of six, six and twelve single-byte selectors. Each starts at its own last entry. | `81:DB73`, `81:DBA5`, `81:DBD7` |
| ROM bank $86 | $C90D | 6 | Three signed word displacements indexed with remaining count times two. | `81:DA3B`, `81:DA45` |
| Shell $12 direct page | +$00 | 4 | Copy the first four chassis bytes after shell animation and suspension. The previous copy drives the next animation call. | `81:DCD7`, `81:DCF0`, `81:DCF3`, `81:DCF8`, `81:DCFC` |
| Shell $12 direct page | +$05 | 2 | Integer shell X copied from the chassis. | `81:DCC7`, `81:DE1B` |
| Shell $12 direct page | +$08 | 2 | Integer shell Y after adding the low byte of spring displacement plus the prior support latch. | `81:DCCC`, `81:DCEC`, `81:DE27` |
| Shell $12 direct page | +$20 | 2 | Physical deck pointer. Driver, rolling and stopped phases select different geometry. | `81:DD36`, `81:DD9F`, `81:DDB7` |
| Shell $12 direct page | +$22 | 4 | Prior integer X and Y captured by the normal slot dispatcher, before following the chassis. | `80:D54A`, `80:D54E`, `81:DE1E`, `81:DE2A` |
| Shell $12 direct page | +$2C | 1 | Prior support contributes to the deck displacement. The contact pass replaces it for a later update. | `81:DCE4`, `81:DE0C`, `81:DE35`, `81:DE7B` |
| Shell $12 direct page | +$35 | 1 | Current spring compression. Updates move one pixel toward the target. | `81:DCE1`, `81:DDF1`, `81:DDF5` |
| Shell $12 direct page | +$36 | 1 | Target compression resets to zero after reaching an impulse. | `81:DDDB`, `81:DDEB`, `81:DE05` |
| Shell $12 direct page | +$37 | 1 | Pending spring impulse. Landing requests four, first rider contact requests two. | `81:DDD0`, `81:DDDD`, `81:DE77` |
| Shell $12 direct page | +$39 | 1 | Spring divider. One update during compression and three during rebound. | `81:DDE1`, `81:DDE3`, `81:DDFD`, `81:DE09` |
| Shell $12 direct page | +$3A | 1 | Copy of the previous rider indication, distinguishing new from continuing support. | `81:DE0E`, `81:DE71` |
| Shell $12 direct page | +$3B | 1 | Firing signal consumed by the shell only in the drive case. | `81:DD21`, `81:DD61`, `81:DD65` |
| ROM bank $86 | $C92B | 12 | Three four-byte deck records in driver, rolling and stopped order. Center Y is 0, 2, 3 and half sizes are (29,9), (28,8), (28,7). | `81:DD33`, `81:DD9C`, `81:DDB4` |
| Carrier $1A direct page | +$02 | 1 | The active action byte steps through descent, steering, countdown and delivery. A value of ten exits this delivery cycle. | `88:9452`, `88:9467`, `88:94A7`, `88:94C2`, `88:94F1`, `88:9509` |
| Carrier $1A direct page | +$33 | 2 | Steering countdown. Expiry consumes the action without decrementing the delivery timer. | `88:94EB`, `88:94FA` |
| Carrier $1A direct page | +$35 | 2 | Word timer. Initialized to 120, decremented on eligible action-six updates only, and reloaded with a byte store of 240 at zero. | `88:94C7`, `88:9503`, `88:9551` |
| ROM bank $86 | $CB06 | 8 | Four little-endian steering intervals in index order of 200, 30, 100 and 60. | `88:94E4`, `88:94E8` |
| Chassis $11 direct page | +$28 | 1 | Common enemy setup selects response index three. Its scaled value selects the fourth word at $86:EF37. | `81:D623`, `84:9E1E`, `84:9E25` |
| Chassis $11 direct page | +$0E | 1 | Nonzero status required for weapon scanning after the high presentation bit was cleared. This differs from the carrier use of offset $0E. | `80:D554`, `84:9B51` |
| ROM bank $86 | $EFD7 | 30 | Row three begins at $EF37 plus $00A0. Reviewed columns 0 through 29 contain one zero at decimal 17. The code uses a relative offset and has no explicit thirty-column bound here. | `84:9E25`, `84:9E40`, `84:9E6E` |
| ROM bank $86 | $C8DF | 4 | Initial weapon receiver has center offset (0,-2) and half sizes (24,12). Terrain probes use further bytes from the same base. | `81:D68E`, `81:D691`, `81:D693` |
| ROM bank $86 | $C8E9 | 4 | Moving and stopped weapon receiver has offset (0,2) and half sizes (28,8). The separate stopped shell has a different height. | `81:D856`, `81:D9EB` |
| ROM bank $86 | $C8F1 | 4 | The rolling contact check uses the wheel offset (-21,5) and half sizes (12,1), with horizontal mirroring from facing. | `81:D80C`, `81:D80F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `85:82C2` | `E2 82` | `85` | `85:82E2` | `80:DB9D` | Stage 00 source stream. |
| `80:F915` | `1C FA` | `80` | `80:FA1C` | `80:D55A` | Regular ID $11. |
| `80:F5CC` | `3C F6` | `80` | `80:F63C` | `80:D3C1` | Type 2 ID $0E. |
| `80:F927` | `49 FA` | `80` | `80:FA49` | `80:D55A` | Regular ID $1A. |
| `80:F929` | `4E FA` | `80` | `80:FA4E` | `80:D55A` | Regular ID $1B. |
| `88:93AB` | `39 94` | `88` | `88:9439` | `88:93A6` | Carrier phase two. |
| `88:94A1` | `11 95` | `88` | `88:9511` | `88:9454` | Carrier action eight. |
| `82:A0E3` | `EB A0` | `82` | `82:A0EB` | `82:A0E0` | Clamp setup. |
| `81:D5C1` | `D1 D5` | `81` | `81:D5D1` | `81:D547` | Initialize and allocate. |
| `81:D5C3` | `E1 D6` | `81` | `81:D6E1` | `81:D547` | Pursuit. |
| `81:D5C5` | `05 D8` | `81` | `81:D805` | `81:D547` | Moving chassis. |
| `81:D5C7` | `92 D9` | `81` | `81:D992` | `81:D547` | Stopped chassis. |
| `81:D5C9` | `17 DA` | `81` | `81:DA17` | `81:D547` | Final destruction. |
| `81:D5CB` | `4B DC` | `81` | `81:DC4B` | `81:D547` | Hit stun. |
| `81:D5CD` | `86 DA` | `81` | `81:DA86` | `81:D547` | Lower from carrier. |
| `81:D5CF` | `B8 DA` | `81` | `81:DAB8` | `81:D547` | Launch from carrier. |
| `80:FA1D` | `41 D5 81` | encoded | `81:D541` | `80:FA1C` | Enter the chassis. |
| `80:F63D` | `2F FB 82` | encoded | `82:FB2F` | `80:F63C` | Arm the encounter. |
| `80:FA4A` | `A4 93 88` | encoded | `88:93A4` | `80:FA49` | Enter the carrier. |
| `80:FA4F` | `DE A0 82` | encoded | `82:A0DE` | `80:FA4E` | Enter the clamp. |
| `81:D5F2` | `D0 A1 84` | encoded | `84:A1D0` | `81:D5F1` | Search for peer chassis. |
| `81:D652` | `21 83 82` | encoded | `82:8321` | `81:D651` | Find a candidate for migration or the shell. |
| `81:D6AB` | `21 83 82` | encoded | `82:8321` | `81:D6AA` | Find a clamp slot. |
| `81:D55A` | `43 9B 84` | encoded | `84:9B43` | `81:D559` | Scan player weapons. |
| `81:D5B5` | `87 83 82` | encoded | `82:8387` | `81:D5B4` | Release a placement. |
| `81:D5B9` | `98 83 82` | encoded | `82:8398` | `81:D5B8` | Release an unclaimed record. |
| `82:FB5C` | `21 83 82` | encoded | `82:8321` | `82:FB5B` | Allocate the carrier. |
| `88:9516` | `D0 A1 84` | encoded | `84:A1D0` | `88:9515` | Scan from the carrier. |
| `88:9525` | `21 83 82` | encoded | `82:8321` | `88:9524` | Allocate a delivered chassis. |
| `82:A106` | `71 A1` | `82` | `82:A171` | `82:A105` | Track the carrier. |
| `81:D68F` | `DF C8` | `86` | `86:C8DF` | `81:D68E` | Initial bounds in the normal data bank. |
| `81:D6EB` | `F3 D6` | `81` | `81:D6F3` | `81:D6E3` | Fall. |
| `81:D6ED` | `3C D7` | `81` | `81:D73C` | `81:D6E3` | Drive and shoot. |
| `81:D6EF` | `8F D7` | `81` | `81:D78F` | `81:D6E3` | Wait. |
| `81:D6F1` | `CA D7` | `81` | `81:D7CA` | `81:D6E3` | Brake and reverse. |
| `81:D83A` | `44 D8` | `81` | `81:D844` | `81:D807` | Initialize rolling. |
| `81:D83C` | `7F D8` | `81` | `81:D87F` | `81:D807` | Accelerate. |
| `81:D83E` | `D7 D8` | `81` | `81:D8D7` | `81:D807` | Brake. |
| `81:D840` | `2F D9` | `81` | `81:D92F` | `81:D807` | Roll horizontally. |
| `81:D842` | `56 D9` | `81` | `81:D956` | `81:D807` | Fall until landing. |
| `81:D9B1` | `B7 D9` | `81` | `81:D9B7` | `81:D994` | Initialize stopped. |
| `81:D9B3` | `F3 D9` | `81` | `81:D9F3` | `81:D994` | Check support. |
| `81:D9B5` | `02 DA` | `81` | `81:DA02` | `81:D994` | Fall. |
| `81:D75B` | `05 DB` | `81` | `81:DB05` | `81:D75A` | Accelerate and limit. |
| `81:D76A` | `F2 DA` | `81` | `81:DAF2` | `81:D769` | Test facing. |
| `81:D775` | `F5 DB` | `81` | `81:DBF5` | `81:D774` | Probe obstacles after moving. |
| `81:D7AF` | `F5 DB` | `81` | `81:DBF5` | `81:D7AE` | Probe before moving in wait. |
| `81:D78D` | `6E DC` | `81` | `81:DC6E` | `81:D78C` | Finish driving through the shot routine. |
| `81:DC73` | `58 83 82` | encoded | `82:8358` | `81:DC72` | Projectile allocator. |
| `81:DCA7` | `86 90 84` | encoded | `84:9086` | `81:DCA6` | Sample a new interval only after success. |
| `81:D700` | `E8 81 82` | encoded | `82:81E8` | `81:D6FF` | Integrate with gravity. |
| `81:D704` | `BE 91 84` | encoded | `84:91BE` | `81:D703` | Resolve terrain. |
| `81:D814` | `03 9B 84` | encoded | `84:9B03` | `81:D813` | Check the front wheel. |
| `81:D930` | `3E 82 82` | encoded | `82:823E` | `81:D92F` | Move horizontally. |
| `81:D9AF` | `3A DB` | `81` | `81:DB3A` | `81:D9AE` | Check for destruction. |
| `81:D80D` | `F1 C8` | `86` | `86:C8F1` | `81:D80C` | Temporary wheel bounds. |
| `81:D857` | `E9 C8` | `86` | `86:C8E9` | `81:D856` | Rolling damage bounds. |
| `81:D9EC` | `E9 C8` | `86` | `86:C8E9` | `81:D9EB` | Stopped damage bounds. |
| `81:DB5D` | `63 DB` | `81` | `81:DB63` | `81:DB5A` | Old phase 2 selects the driver group. |
| `81:DB5F` | `95 DB` | `81` | `81:DB95` | `81:DB5A` | Old phase 4 selects the rolling group. |
| `81:DB61` | `C7 DB` | `81` | `81:DBC7` | `81:DB5A` | Old phase 6 selects the stopped group. |
| `81:DB47` | `56 DB` | `81` | `81:DB56` | `81:DB46` | Dispatch by pre-transition phase. |
| `81:DB66` | `D3 82 82` | encoded | `82:82D3` | `81:DB65` | Allocate small effects. |
| `81:DB91` | `AB A4 84` | encoded | `84:A4AB` | `81:DB90` | First centered effect. |
| `81:DBC3` | `AB A4 84` | encoded | `84:A4AB` | `81:DBC2` | Second centered effect. |
| `81:DA56` | `62 A4 84` | encoded | `84:A462` | `81:DA55` | Request an offset effect. |
| `81:DA66` | `7F A3 84` | encoded | `84:A37F` | `81:DA65` | Request a group-one pickup. |
| `81:DA75` | `98 83 82` | encoded | `82:8398` | `81:DA74` | Release the delivered slot only. |
| `80:F917` | `21 FA` | `80` | `80:FA21` | `80:D55A` | Regular ID $12. |
| `80:FA22` | `C0 DC 81` | encoded | `81:DCC0` | `80:FA21` | Run the shell through its own slot. |
| `81:DD0D` | `1D DD` | `81` | `81:DD1D` | `81:DCD9` | Shell initialization. |
| `81:DD0F` | `3B DD` | `81` | `81:DD3B` | `81:DCD9` | Pursuit subdispatch. |
| `81:DD11` | `90 DD` | `81` | `81:DD90` | `81:DCD9` | Rolling. |
| `81:DD13` | `A8 DD` | `81` | `81:DDA8` | `81:DCD9` | Stopped. |
| `81:DD15` | `C0 DD` | `81` | `81:DDC0` | `81:DCD9` | Destruction. |
| `81:DD17` | `3A DD` | `81` | `81:DD3A` | `81:DCD9` | Return during stun. |
| `81:DD19` | `CF DD` | `81` | `81:DDCF` | `81:DCD9` | Return during lowering. |
| `81:DD1B` | `CB DD` | `81` | `81:DDCB` | `81:DCD9` | Advance during launch. |
| `81:DD40` | `48 DD` | `81` | `81:DD48` | `81:DD3D` | Falling. |
| `81:DD42` | `57 DD` | `81` | `81:DD57` | `81:DD3D` | Drive and consume fire. |
| `81:DD44` | `72 DD` | `81` | `81:DD72` | `81:DD3D` | Wait. |
| `81:DD46` | `81 DD` | `81` | `81:DD81` | `81:DD3D` | Turn. |
| `81:DCDD` | `D0 DD` | `81` | `81:DDD0` | `81:DCDC` | Advance spring before the new support check. |
| `81:DD07` | `0C DE` | `81` | `81:DE0C` | `81:DD06` | Transfer then resolve contacts. |
| `81:DE3D` | `0E 9C 84` | encoded | `84:9C0E` | `81:DE3C` | Compare the shell with the player record. |
| `81:DD34` | `2B C9` | `86` | `86:C92B` | `81:DD33` | Initial deck. |
| `81:DD9D` | `2F C9` | `86` | `86:C92F` | `81:DD9C` | Rolling deck. |
| `81:DDB5` | `33 C9` | `86` | `86:C933` | `81:DDB4` | Stopped deck. |
| `88:93A9` | `AF 93` | `88` | `88:93AF` | `88:93A6` | Carrier phase zero. |
| `88:93B4` | `BA 93` | `88` | `88:93BA` | `88:93B1` | Install carrier state. |
| `88:93B6` | `FC 93` | `88` | `88:93FC` | `88:93B1` | First readiness flag. |
| `88:93B8` | `15 94` | `88` | `88:9415` | `88:93B1` | Second readiness flag. |
| `88:9499` | `A5 94` | `88` | `88:94A5` | `88:9454` | Prepare descent. |
| `88:949B` | `B3 94` | `88` | `88:94B3` | `88:9454` | Reach target Y. |
| `88:949D` | `CC 94` | `88` | `88:94CC` | `88:9454` | Choose heading. |
| `88:949F` | `F8 94` | `88` | `88:94F8` | `88:9454` | Count timer words. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | First overlapping weapon enters response handling. |
| `81:D6E7` | `03 9B 84` | encoded | `84:9B03` | `81:D6E6` | Actor contact follows the selected pursuit case. |
| `81:D739` | `3A DB` | `81` | `81:DB3A` | `81:D738` | Check HP after falling. |
| `81:D78A` | `3A DB` | `81` | `81:DB3A` | `81:D789` | Check HP after driving. |
| `81:D7C7` | `3A DB` | `81` | `81:DB3A` | `81:D7C6` | Check HP after waiting. |
| `81:DA8D` | `F6 81 85` | encoded | `85:81F6` | `81:DA8C` | Lowering displacement before subtracting 20 and adding integer carrier Y. |
| `81:DABF` | `7E 82 85` | encoded | `85:827E` | `81:DABE` | Launch displacement added to integer carrier X. |
| `81:DC50` | `13 C9` | `86` | `86:C913` | `81:DC4F` | Signed horizontal shake steps. Decrement the timer before the byte read. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `85:81F6` | `0281F6` | `81:DA8C` | 68 | 2 | 2 | 136 | Every signed Y word through $85:827D. The byte tick doubles before REP #$30. A second pass with a moving anchor checks both coordinate fractions independently of the carrier. |
| `85:827E` | `02827E` | `81:DABE` | 34 | 2 | 2 | 68 | All 34 signed X words through $85:82C1. REP #$31 clears carry before the addition. The last sample places the car at carrier X minus 32 and Y plus 20 before selecting pursuit. |
| `86:C913` | `034913` | `81:DC4F` | 4 | 1 | 1 | 4 | X8 descends from three to zero. N from the byte read survives REP #$20 and determines sign extension. Four visits freeze the delivery index while the cumulative integer X offset becomes −2, 0, −2 and −1. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3BD

Resolve the separate type 2 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Trigger ID $0E uses a different directory from regular enemies.
```

### 80:D500

Scan the fifteen regular enemy slots in address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Make this record the direct page.
80:D506  16   8   SEP #$30          ; Reset both register widths before the activity check.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Dispatch while the first byte is nonzero.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; The next address is 64 bytes higher.
80:D515  16   8   CMP #$1228        ; Stop before $1228. An earlier record cannot be visited again in this pass.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Snapshot the integer position before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save X then Y for terrain and rider transfer.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear only the high bit of the presentation byte.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use the doubled ID as a byte offset into the bank $80 word table.
```

### 80:DB90

Read stage event columns.

```asm
; Source    M   X   Instruction       Interpretation
80:DB90   8   8   SEP #$30
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Explicit data bank $85.
80:DB96   8   8   LDA $1F7A
80:DB99   8   8   ASL A
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Read one word at twice the stage index.
80:DBA0  16   8   STA $10
80:DBA2  16   8   LDA #$F800
80:DBA5  16   8   STA $14
80:DBA7  16   8   LDA #$FA02
80:DBAA  16   8   STA $18
80:DBAC  16   8   STZ $00
80:DBAE  16   8   DEC $00
80:DBB0  16   8   REP #$30
80:DBB2  16  16   LDA ($10)
80:DBB4  16  16   AND #$00FF
80:DBB7  16  16   STA $02
80:DBB9  16  16   INC $10
80:DBBB  16  16   CMP $00
80:DBBD  16  16   BEQ $80:DC2D      ; A repeated column terminates the stream. Re-reading all thirteen streams matched all 581 supplied type 3 tuples.
```

### 80:F63C

Call the stage 00 trigger.

```asm
; Source    M   X   Instruction       Interpretation
80:F63C   8   8   JSL $82FB2F       ; Stage 00 record 87 at $85:858B selects this controller.
80:F640   8   8   RTS
```

### 80:FA1C

Type 3 ID $11 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA1C   8   8   JSL $81D541       ; The bank $80 word points at this long call to the chassis.
80:FA20   8   8   RTS
```

### 80:FA21

Bridge to the linked upper shell.

```asm
; Source    M   X   Instruction       Interpretation
80:FA21   8   8   JSL $81DCC0       ; The chassis allocates this actor dynamically as ID $12.
80:FA25   8   8   RTS
```

### 80:FA49

Carrier veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FA49   8   8   JSL $8893A4       ; Call regular ID $1A.
80:FA4D   8   8   RTS
```

### 80:FA4E

Clamp veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FA4E   8   8   JSL $82A0DE       ; The clamp also occupies a regular slot.
80:FA52   8   8   RTS
```

### 81:D541

Run the primary chassis state.

```asm
; Source    M   X   Instruction       Interpretation
81:D541   8   8   LDA $3D
81:D543   8   8   TSB $11           ; Merge the palette mask into current attributes.
81:D545   8   8   LDX $01
81:D547   8   8   JSR ($D5C1,X)     ; The even state is already a byte offset. Eight words occupy $D5C1..$D5D0.
81:D54A   8   8   LDA $00           ; The listing shows M8/X8 for lowering. Launch returns M8/X16 here, including its last sample. The accumulator operations through $81:D559 have the same lengths on both paths.
81:D54C   8   8   BNE $81:D54F      ; Continue only if the selected state left this address active.
81:D54E   8   8   RTL               ; Both migration and explicit cancellation can return here.
```

### 81:D54F

Test weapons against the current damage box.

```asm
; Source    M   X   Instruction       Interpretation
81:D54F   8   8   REP #$20
81:D551  16   8   LDA $38
81:D553  16   8   STA $20           ; Temporarily replace terrain geometry with the pointer at +$38.
81:D555  16   8   SEP #$20
81:D557   8   8   STZ $31           ; Clear the per-dispatch weapon result before scanning.
81:D559   8   8   JSL $849B43       ; The shared service masks old HP bit 7. It returns A8 X8 and a result byte. Even a zero-damage overlap can end the weapon search.
81:D55D   8   8   BEQ $81:D589      ; A zero result leaves the hit latch clear.
81:D55F   8   8   INC $31           ; A nonzero result records a hit for the next damage-stage check.
81:D561   8   8   LDA #$0E
81:D563   8   8   TRB $11
81:D565   8   8   LDA $27
81:D567   8   8   AND #$7F
81:D569   8   8   BEQ $81:D57F      ; Ignore HP bit 7 when deciding whether the hit was lethal.
81:D56B   8   8   LDA #$04
81:D56D   8   8   STA $3B           ; Refresh stun to four on each nonlethal hit. There is no delivery-state exclusion here.
81:D56F   8   8   LDA #$0A
81:D571   8   8   CMP $01
81:D573   8   8   BEQ $81:D589      ; Do not overwrite the saved state while already stunned.
81:D575   8   8   LDA $01
81:D577   8   8   STA $3C           ; Save the phase after the selected state returns. A pellet on lowering sample 67 saves $0E, one on launch sample 33 saves $02.
81:D579   8   8   LDA #$0A
81:D57B   8   8   STA $01           ; Select state $0A.
81:D57D   8   8   BRA $81:D589
```

### 81:D57F

Cancel stun on a lethal hit, then apply the retirement gate.

```asm
; Source    M   X   Instruction       Interpretation
81:D57F   8   8   LDA $3B
81:D581   8   8   BEQ $81:D589      ; With no outstanding stun, leave the current phase in place.
81:D583   8   8   LDA $3C
81:D585   8   8   STA $01           ; Restore the saved state immediately when HP reaches zero mid-stun.
81:D587   8   8   STZ $3B
81:D589   8   8   REP #$20
81:D58B  16   8   LDA #$C8DF
81:D58E  16   8   STA $20           ; Restore the shared chassis bounds.
81:D590  16   8   SEP #$20
81:D592   8   8   LDA $00
81:D594   8   8   BEQ $81:D5C0      ; An inactive record short-circuits retirement.
81:D596   8   8   REP #$20
81:D598  16   8   LDA $0BAD
81:D59B  16   8   SEC
81:D59C  16   8   SBC $05
81:D59E  16   8   BCS $81:D5A4      ; Use subtraction carry to select the absolute unsigned-word difference.
81:D5A0  16   8   EOR #$FFFF
81:D5A3  16   8   INC A
81:D5A4  16   8   CMP #$0180
81:D5A7  16   8   BCS $81:D5B0      ; Retire at horizontal separation 384 or greater.
81:D5A9  16   8   LDA $08
81:D5AB  16   8   CMP #$0300
81:D5AE  16   8   BCC $81:D5BC      ; Otherwise require unsigned world Y below 768.
81:D5B0  16   8   LDX $0B
81:D5B2  16   8   BMI $81:D5B8      ; Bit 7 in the subtype selects the unclaimed release.
81:D5B4  16   8   JML $828387       ; An ordinary chassis releases its placement claim through +$0C.
```

### 81:D5B8

Release a delivered chassis without awarding credit.

```asm
; Source    M   X   Instruction       Interpretation
81:D5B8  16   8   JML $828398       ; Do not clear the carrier address in +$0C.
```

### 81:D5BC

Submit the surviving chassis.

```asm
; Source    M   X   Instruction       Interpretation
81:D5BC  16   8   JML $8280B4       ; The narrower display check is separate from retirement.
```

### 81:D5C0

Return for an inactive slot.

```asm
; Source    M   X   Instruction       Interpretation
81:D5C0   8   8   RTL               ; No presentation request.
```

### 81:D5D1

Admit the ordinary placement or carrier delivery.

```asm
; Source    M   X   Instruction       Interpretation
81:D5D1   8   8   STZ $3B           ; Clear the stun counter.
81:D5D3   8   8   LDA $0B
81:D5D5   8   8   BMI $81:D5F1      ; Negative subtypes bypass both spatial tests. They still require fewer than two peer chassis.
81:D5D7   8   8   REP #$20
81:D5D9  16   8   LDA $05
81:D5DB  16   8   SEC
81:D5DC  16   8   SBC $0BAD
81:D5DF  16   8   SEP #$20
81:D5E1   8   8   BCC $81:D613      ; Reject a placement already left of the player. Equal integer X passes.
81:D5E3   8   8   LDA #$10
81:D5E5   8   8   STA $2A
81:D5E7   8   8   STZ $29
81:D5E9   8   8   JSL $8490A0       ; Sample the tile 16 pixels below the placement with zero X offset.
81:D5ED   8   8   CMP #$34
81:D5EF   8   8   BCC $81:D613      ; A value below $34 rejects the ordinary placement.
81:D5F1   8   8   JSL $84A1D0       ; Search occupied regular records for this ID. The service returns a byte count in Y and excludes the current direct page.
81:D5F5   8   8   CPY #$00
81:D5F7   8   8   BEQ $81:D60F
81:D5F9   8   8   CPY #$04
81:D5FB   8   8   BCS $81:D613      ; At least four bytes means two or more other chassis. Reject both delivery types.
81:D5FD   8   8   REP #$10
81:D5FF   8  16   LDX $0000
81:D602   8  16   LDA $0012,X       ; With one other chassis, inspect its ordering byte.
81:D605   8  16   CMP #$06
81:D607   8  16   SEP #$10
81:D609   8   8   BNE $81:D60F
81:D60B   8   8   LDA #$02
81:D60D   8   8   BRA $81:D621      ; Choose 2 only when that byte was 6.
```

### 81:D60F

Choose the first ordering pair.

```asm
; Source    M   X   Instruction       Interpretation
81:D60F   8   8   LDA #$06          ; Default chassis value 6 gives the shell 4.
81:D611   8   8   BRA $81:D621
```

### 81:D613

Reject a candidate without allocating companions.

```asm
; Source    M   X   Instruction       Interpretation
81:D613   8   8   LDA $0B
81:D615   8   8   BMI $81:D61C      ; A carrier address is not a placement claim.
81:D617   8   8   JSL $828387       ; Normal release can rearm the event. Returns with a wide index.
```

### 81:D61B

Return after placement release.

```asm
; Source    M   X   Instruction       Interpretation
81:D61B   8  16   RTS               ; The wrapper sees a zero active byte.
```

### 81:D61C

Cancel a delivered candidate.

```asm
; Source    M   X   Instruction       Interpretation
81:D61C   8   8   JSL $828398       ; Clear the chassis only.
81:D620   8   8   RTS
```

### 81:D621

Initialize the accepted chassis.

```asm
; Source    M   X   Instruction       Interpretation
81:D621   8   8   STA $12           ; Store the ordering byte selected by the peer check.
81:D623   8   8   JSL $82827D       ; Common setup selects state 2 and damage row 3. The ID pair at $86:A604 is $1F,$1D.
81:D627   8   8   LDA $0B
81:D629   8   8   BPL $81:D631
81:D62B   8   8   LDA #$0C
81:D62D   8   8   STA $01           ; Delivery instead enters state $0C, lowering.
81:D62F   8   8   STZ $35
81:D631   8   8   LDA $11
81:D633   8   8   AND #$0E
81:D635   8   8   STA $3D           ; Save attribute bits 1 through 3 for entry.
81:D637   8   8   LDA #$FF
81:D639   8   8   STA $2F           ; Initialize the airborne byte to $FF.
81:D63B   8   8   LDA #$64
81:D63D   8   8   STA $36           ; The first shot takes 100 eligible drive updates.
81:D63F   8   8   LDA #$06
81:D641   8   8   JSL $848F07
81:D645   8   8   STZ $37
81:D647   8   8   LDA #$05
81:D649   8   8   STA $27           ; Five driver HP.
81:D64B   8   8   LDA #$02
81:D64D   8   8   STA $26           ; Contact value two.
81:D64F   8   8   STZ $3A
81:D651   8   8   JSL $828321       ; The allocator searches from $0E68 for a zero leading word. It returns A8 X16, Z set for success.
```

### 81:D655

Abort when there is no shell slot.

```asm
; Source    M   X   Instruction       Interpretation
81:D655   8  16   BEQ $81:D665      ; Success branches to address comparison with X16.
81:D657   8  16   LDA $0B
81:D659   8  16   BMI $81:D660      ; Delivered and ordinary failures use distinct releases.
81:D65B   8  16   JSL $828387
81:D65F   8  16   RTS
```

### 81:D660

Cancel a delivery without a shell.

```asm
; Source    M   X   Instruction       Interpretation
81:D660   8  16   JSL $828398       ; The carrier remains live.
81:D664   8  16   RTS
```

### 81:D665

Move the chassis if the free slot precedes it.

```asm
; Source    M   X   Instruction       Interpretation
81:D665   8  16   REP #$20
81:D667  16  16   TDC
81:D668  16  16   STA $0000         ; Save the source direct page as a word in scratch.
81:D66B  16  16   CPX $0000
81:D66E  16  16   BCS $81:D688      ; Only an equal or higher index takes the normal pairing path. The current slot is occupied, so equality is normally impossible.
81:D670  16  16   TXY               ; For example, D=$0EA8 and first free X=$0E68 copy the chassis down one slot. Y is destination. X is then loaded with the original direct page.
81:D671  16  16   PHX
81:D672  16  16   LDX $0000
81:D675  16  16   LDA #$001F        ; MVN copies A plus one bytes, here $20.
81:D678  16  16   PHB
81:D679  16  16   MVN $00,$00       ; Copy bank $00 to bank $00 through the low WRAM mirror. Only offsets 0 through $1F migrate.
81:D67C  16  16   PLB               ; Restore DBR after the block move.
81:D67D  16  16   PLX               ; Recover the original destination address.
81:D67E  16  16   STZ $0001,X       ; A16 clears both phase and substate at the relocated address. The activity byte, placement or carrier word, and +$03 remain copied.
81:D681  16  16   JSL $828398       ; Release the old record. The new one re-enters setup on a later ascending sweep.
```

### 81:D685

Finish relocation without creating a shell.

```asm
; Source    M   X   Instruction       Interpretation
81:D685   8  16   SEP #$30          ; Restore narrow registers before the common active-byte test.
81:D687   8   8   RTS
```

### 81:D688

Pair the higher record with the chassis.

```asm
; Source    M   X   Instruction       Interpretation
81:D688  16  16   TDC
81:D689  16  16   STA $0033,X       ; Store the chassis address in the shell.
81:D68C  16  16   STX $33           ; Store the reciprocal word on the chassis.
81:D68E  16  16   LDA #$C8DF
81:D691  16  16   STA $20           ; Use $86:C8DF for both current geometry and the initial damage box.
81:D693  16  16   STA $38
81:D695  16  16   SEP #$20
81:D697   8  16   INC $0000,X
81:D69A   8  16   LDA #$12
81:D69C   8  16   STA $000A,X       ; Activate regular ID $12.
81:D69F   8  16   LDA $12
81:D6A1   8  16   DEC A
81:D6A2   8  16   DEC A
81:D6A3   8  16   STA $0012,X       ; The companion ordering byte is two less than the chassis value.
81:D6A6   8  16   LDA $0B
81:D6A8   8  16   BPL $81:D6DE      ; Ordinary placement needs no third record.
81:D6AA   8  16   JSL $828321       ; Delivered cars also require a clamp, allocated separately.
```

### 81:D6AE

Roll back both records when clamp allocation fails.

```asm
; Source    M   X   Instruction       Interpretation
81:D6AE   8  16   BEQ $81:D6C1
81:D6B0   8  16   LDX $33           ; Recover the shell address, not the failed allocator index.
81:D6B2   8  16   REP #$20
81:D6B4  16  16   STZ $0000,X       ; Zero its first two words.
81:D6B7  16  16   STZ $0002,X
81:D6BA  16  16   JSL $828398       ; Release the chassis without affecting the carrier.
```

### 81:D6BE

Return from the cancelled delivery.

```asm
; Source    M   X   Instruction       Interpretation
81:D6BE   8  16   SEP #$30          ; Narrow both widths.
81:D6C0   8   8   RTS
```

### 81:D6C1

Initialize the clamp and finish the group.

```asm
; Source    M   X   Instruction       Interpretation
81:D6C1   8  16   INC $0000,X
81:D6C4   8  16   LDA #$1B
81:D6C6   8  16   STA $000A,X       ; Claim regular ID $1B.
81:D6C9   8  16   REP #$20
81:D6CB  16  16   LDA $05
81:D6CD  16  16   STA $0005,X       ; Copy integer coordinates only.
81:D6D0  16  16   LDA $08
81:D6D2  16  16   STA $0008,X
81:D6D5  16  16   TDC
81:D6D6  16  16   STA $0020,X       ; The clamp receives a chassis word at +$20.
81:D6D9  16  16   LDA $0C
81:D6DB  16  16   STA $000C,X       ; It also receives the carrier word at +$0C.
81:D6DE  16  16   SEP #$30          ; Both ordinary and delivered success paths converge with X16.
81:D6E0   8   8   RTS
```

### 81:D6E1

Pursue in four substates and test contact.

```asm
; Source    M   X   Instruction       Interpretation
81:D6E1   8   8   LDX $02
81:D6E3   8   8   JSR ($D6EB,X)     ; Choose the pursuit substate before the common contact call.
81:D6E6   8   8   JSL $849B03       ; Run driver contact after the substate. The turn path returns here without calling the damage-stage routine.
81:D6EA   8   8   RTS
```

### 81:D6F3

Fall, probe terrain and land.

```asm
; Source    M   X   Instruction       Interpretation
81:D6F3   8   8   LDA $03
81:D6F5   8   8   BNE $81:D6FF
81:D6F7   8   8   LDA #$30
81:D6F9   8   8   STA $1E           ; Load vertical decrement $30 and clear horizontal acceleration on entry.
81:D6FB   8   8   STZ $1F
81:D6FD   8   8   INC $03
81:D6FF   8   8   JSL $8281E8       ; Subtract gravity from upward velocity and move both axes.
81:D703   8   8   JSL $8491BE       ; Refresh the contact byte using current geometry and the pre-update snapshot.
81:D707   8   8   REP #$20
81:D709  16   8   LDA $1C
81:D70B  16   8   CMP #$F800
81:D70E  16   8   BPL $81:D715      ; Apply the negative speed limit after movement using the sign of the comparison with $F800.
81:D710  16   8   LDA #$F800
81:D713  16   8   STA $1C
81:D715  16   8   SEP #$20
81:D717   8   8   LDA $2B
81:D719   8   8   AND #$04
81:D71B   8   8   BEQ $81:D734      ; Ground bit clear leaves the chassis falling.
81:D71D   8   8   LDA #$02
81:D71F   8   8   STA $02           ; State 2 starts on a later dispatch.
81:D721   8   8   STZ $03
81:D723   8   8   STZ $1C
81:D725   8   8   STZ $1D
81:D727   8   8   STZ $2F           ; Clear vertical speed and airborne status.
81:D729   8   8   REP #$10
81:D72B   8  16   LDX $33
81:D72D   8  16   LDA #$04
81:D72F   8  16   STA $0037,X       ; Request four pixels of spring compression from the linked shell.
81:D732   8  16   SEP #$10
81:D734   8   8   JSL $848EEA
81:D738   8   8   JSR $DB3A         ; Check low HP before returning.
81:D73B   8   8   RTS
```

### 81:D73C

Drive, react to the player and request shots.

```asm
; Source    M   X   Instruction       Interpretation
81:D73C   8   8   LDA $03
81:D73E   8   8   BNE $81:D75A
81:D740   8   8   INC $03
81:D742   8   8   LDA #$40
81:D744   8   8   TRB $11           ; Replace bit 6 from the pending facing mask on entry.
81:D746   8   8   LDA $37
81:D748   8   8   TSB $11
81:D74A   8   8   LDA #$07
81:D74C   8   8   JSL $848F07
81:D750   8   8   STZ $1C           ; This narrow store clears only the low byte of vertical velocity.
81:D752   8   8   SEP #$20
81:D754   8   8   LDA #$10
81:D756   8   8   STA $1F           ; Load horizontal acceleration 16 and zero gravity.
81:D758   8   8   STZ $1E
81:D75A   8   8   JSR $DB05         ; Integrate before limiting stored speed.
81:D75D   8   8   JSL $8491BE       ; The terrain result is available before choosing the next substate.
81:D761   8   8   LDA $3A
81:D763   8   8   BEQ $81:D769
81:D765   8   8   DEC $3A
81:D767   8   8   BNE $81:D774      ; A nonzero inhibit that decrements to zero permits comparison now.
81:D769   8   8   JSR $DAF2
81:D76C   8   8   BEQ $81:D774      ; A facing mismatch initially selects the wait state.
81:D76E   8   8   LDA #$04
81:D770   8   8   STA $02
81:D772   8   8   STZ $03
81:D774   8   8   JSR $DBF5         ; The obstacle probe still runs when the ground bit is clear.
81:D777   8   8   LDA $2B
81:D779   8   8   AND #$04
81:D77B   8   8   BNE $81:D785      ; Loss of support overrides the selected next state, but an obstacle can still have set the inhibit.
81:D77D   8   8   LDA #$FF
81:D77F   8   8   STA $2F
81:D781   8   8   STZ $02           ; Reset to falling and clear the entry latch.
81:D783   8   8   STZ $03
81:D785   8   8   JSL $848EEA
81:D789   8   8   JSR $DB3A         ; Resolve HP before entering the shot routine.
81:D78C   8   8   JMP $DC6E         ; The shot countdown runs on this dispatch even if a different next state was selected.
```

### 81:D78F

Wait before reversing direction.

```asm
; Source    M   X   Instruction       Interpretation
81:D78F   8   8   LDA $03
81:D791   8   8   BNE $81:D799
81:D793   8   8   INC $03
81:D795   8   8   LDA #$20
81:D797   8   8   STA $35           ; Load 32, including this dispatch.
81:D799   8   8   DEC $35
81:D79B   8   8   BNE $81:D7AE      ; Keep checking obstacles while waiting.
81:D79D   8   8   JSR $DAF2
81:D7A0   8   8   BEQ $81:D7A8      ; If the player is now on the facing side, return to drive. Otherwise select six.
81:D7A2   8   8   LDA #$06
81:D7A4   8   8   STA $02
81:D7A6   8   8   BRA $81:D7AC
```

### 81:D7A8

Probe from the pre-move origin during the wait.

```asm
; Source    M   X   Instruction       Interpretation
81:D7A8   8   8   LDA #$02
81:D7AA   8   8   STA $02
81:D7AC   8   8   STZ $03           ; Force entry logic on the selected next substate.
81:D7AE   8   8   JSR $DBF5         ; The obstacle check precedes movement here.
81:D7B1   8   8   JSR $DB05
81:D7B4   8   8   JSL $848EEA
81:D7B8   8   8   JSL $8491BE       ; Sample terrain after movement.
81:D7BC   8   8   LDA $2B
81:D7BE   8   8   AND #$04
81:D7C0   8   8   BNE $81:D7C6
81:D7C2   8   8   STZ $02           ; Unlike the driving path this fallback clears +$02 and +$03 without explicitly storing $FF to +$2F.
81:D7C4   8   8   STZ $03
81:D7C6   8   8   JSR $DB3A         ; A stage change can override the selected substate.
81:D7C9   8   8   RTS
```

### 81:D7CA

Brake the current rightward motion.

```asm
; Source    M   X   Instruction       Interpretation
81:D7CA   8   8   LDA $03
81:D7CC   8   8   BNE $81:D7DE
81:D7CE   8   8   INC $03
81:D7D0   8   8   LDA #$10
81:D7D2   8   8   STA $1F           ; Initialize acceleration 16.
81:D7D4   8   8   LDA #$14
81:D7D6   8   8   STA $35           ; Twenty total braking updates.
81:D7D8   8   8   LDA #$11
81:D7DA   8   8   JSL $848F07
81:D7DE   8   8   LDA $11
81:D7E0   8   8   AND #$40
81:D7E2   8   8   BEQ $81:D7EA      ; A clear facing bit takes the opposite mover.
81:D7E4   8   8   JSL $828174       ; Subtract acceleration from horizontal velocity and integrate.
81:D7E8   8   8   BRA $81:D7EE
```

### 81:D7EA

Complete braking and queue a facing change.

```asm
; Source    M   X   Instruction       Interpretation
81:D7EA   8   8   JSL $828195       ; Add acceleration for an initially left-facing chassis.
81:D7EE   8   8   JSL $8491BE       ; Probe terrain. No explicit HP transition call occurs in this substate.
81:D7F2   8   8   DEC $35
81:D7F4   8   8   BNE $81:D804      ; Decrement before testing for completion.
81:D7F6   8   8   LDA #$02
81:D7F8   8   8   STA $02
81:D7FA   8   8   STZ $03
81:D7FC   8   8   LDA $11
81:D7FE   8   8   AND #$40
81:D800   8   8   EOR #$40
81:D802   8   8   STA $37           ; Store the opposite facing for the next drive entry. The current bit is unchanged.
81:D804   8   8   RTS               ; Return directly to actor contact. Falling, driving and waiting call $DB3A, but this case skips the low-HP phase transition.
```

### 81:D805

Move the driverless chassis and test the wheel.

```asm
; Source    M   X   Instruction       Interpretation
81:D805   8   8   LDX $02
81:D807   8   8   JSR ($D83A,X)     ; Five even substate offsets span 0 through 8.
81:D80A   8   8   REP #$20
81:D80C  16   8   LDA #$C8F1
81:D80F  16   8   STA $20           ; Install the small wheel box $C8F1 for player damage.
81:D811  16   8   SEP #$20
81:D813   8   8   JSL $849B03       ; The shell deck has a separate solid-contact pass.
81:D817   8   8   REP #$20
81:D819  16   8   LDA #$C8DF
81:D81C  16   8   STA $20           ; Restore the chassis box.
81:D81E  16   8   SEP #$20
81:D820   8   8   REP #$10
81:D822   8  16   LDX $33
81:D824   8  16   LDA $002C,X       ; Read the previous shell rider latch through the reciprocal pointer.
81:D827   8  16   SEP #$10
81:D829   8   8   BEQ $81:D831
81:D82B   8   8   LDA #$FF
81:D82D   8   8   STA $35           ; Any nonzero value refreshes the timer to 255.
81:D82F   8   8   BRA $81:D837
```

### 81:D831

Expire the moving chassis.

```asm
; Source    M   X   Instruction       Interpretation
81:D831   8   8   DEC $35           ; Unoccupied updates decrement immediately, including initialization.
81:D833   8   8   BNE $81:D837
81:D835   8   8   STZ $27           ; Timeout clears HP before the stage transition check.
81:D837   8   8   JMP $DB3A
```

### 81:D844

Begin the moving chassis phase.

```asm
; Source    M   X   Instruction       Interpretation
81:D844   8   8   LDA #$04
81:D846   8   8   STA $27           ; Reset HP to four.
81:D848   8   8   LDA #$FF
81:D84A   8   8   STA $35           ; Initialize the rider timeout.
81:D84C   8   8   STZ $2F
81:D84E   8   8   LDA #$07
81:D850   8   8   JSL $848F07
81:D854   8   8   REP #$20
81:D856  16   8   LDA #$C8E9
81:D859  16   8   STA $38           ; Use $C8E9 as the new weapon receiver.
81:D85B  16   8   LDA $1A
81:D85D  16   8   BPL $81:D863      ; Compute the magnitude of signed horizontal velocity.
81:D85F  16   8   EOR #$FFFF
81:D862  16   8   INC A
81:D863  16   8   CMP #$0180
81:D866  16   8   SEP #$20
81:D868   8   8   BEQ $81:D870      ; Exact magnitude 384 starts the constant-speed branch.
81:D86A   8   8   BCC $81:D874      ; Smaller magnitudes accelerate. Larger ones brake.
81:D86C   8   8   LDA #$04
81:D86E   8   8   BRA $81:D876
```

### 81:D870

Choose constant speed on exact equality.

```asm
; Source    M   X   Instruction       Interpretation
81:D870   8   8   LDA #$06          ; Substate six requires no acceleration step.
81:D872   8   8   BRA $81:D876
```

### 81:D874

Commit the chosen speed substate.

```asm
; Source    M   X   Instruction       Interpretation
81:D874   8   8   LDA #$02
81:D876   8   8   STA $02           ; All three magnitude comparisons converge here.
81:D878   8   8   LDA #$10
81:D87A   8   8   STA $1F           ; Use horizontal acceleration 16 and vertical decrement zero.
81:D87C   8   8   STZ $1E
81:D87E   8   8   RTS
```

### 81:D87F

Accelerate rightward.

```asm
; Source    M   X   Instruction       Interpretation
81:D87F   8   8   LDA $11
81:D881   8   8   AND #$40
81:D883   8   8   BEQ $81:D88B      ; If facing left, use the subtractive mover.
81:D885   8   8   JSL $828195       ; Integrate positive acceleration first.
81:D889   8   8   BRA $81:D88F
```

### 81:D88B

Select a capped speed once magnitude reaches 384.

```asm
; Source    M   X   Instruction       Interpretation
81:D88B   8   8   JSL $828174       ; Left acceleration rejoins the same terrain pass.
81:D88F   8   8   JSL $8491BE
81:D893   8   8   REP #$20
81:D895  16   8   LDA $1A
81:D897  16   8   BPL $81:D89D
81:D899  16   8   EOR #$FFFF
81:D89C  16   8   INC A
81:D89D  16   8   CMP #$0180        ; Test absolute speed, even if motion opposes the facing.
81:D8A0  16   8   BCC $81:D8B6      ; Strictly below 384 retains acceleration.
81:D8A2  16   8   LDA $1A
81:D8A4  16   8   BMI $81:D8AB      ; Choose the cap sign from velocity itself.
81:D8A6  16   8   LDA #$0180
81:D8A9  16   8   BRA $81:D8AE
```

### 81:D8AB

Cap signed speed or move to a fall.

```asm
; Source    M   X   Instruction       Interpretation
81:D8AB  16   8   LDA #$FE80
81:D8AE  16   8   STA $1A           ; Store signed 384 after the movement.
81:D8B0  16   8   SEP #$20
81:D8B2   8   8   LDA #$06
81:D8B4   8   8   STA $02           ; Request constant speed.
81:D8B6   8   8   SEP #$20
81:D8B8   8   8   LDA $2B
81:D8BA   8   8   AND #$04
81:D8BC   8   8   BNE $81:D8CA      ; No floor overrides that selection.
81:D8BE   8   8   LDA #$08
81:D8C0   8   8   STA $02
81:D8C2   8   8   LDA #$30
81:D8C4   8   8   STA $1E           ; Prepare gravity 48 and an airborne latch.
81:D8C6   8   8   LDA #$FF
81:D8C8   8   8   STA $2F
81:D8CA   8   8   JSL $848EEA
81:D8CE   8   8   LDA $2B
81:D8D0   8   8   AND #$03
81:D8D2   8   8   BEQ $81:D8D6
81:D8D4   8   8   STZ $27           ; Either side bit clears HP.
81:D8D6   8   8   RTS
```

### 81:D8D7

Brake when facing right.

```asm
; Source    M   X   Instruction       Interpretation
81:D8D7   8   8   LDA $11
81:D8D9   8   8   AND #$40
81:D8DB   8   8   BEQ $81:D8E3      ; Branch by facing, independently of the speed magnitude.
81:D8DD   8   8   JSL $828174       ; Use subtractive acceleration.
81:D8E1   8   8   BRA $81:D8E7
```

### 81:D8E3

Brake until strictly below 384.

```asm
; Source    M   X   Instruction       Interpretation
81:D8E3   8   8   JSL $828195       ; Left-facing braking uses positive acceleration.
81:D8E7   8   8   JSL $8491BE
81:D8EB   8   8   REP #$20
81:D8ED  16   8   LDA $1A
81:D8EF  16   8   BPL $81:D8F5
81:D8F1  16   8   EOR #$FFFF
81:D8F4  16   8   INC A
81:D8F5  16   8   CMP #$0180
81:D8F8  16   8   BCS $81:D90E      ; Equality continues braking for another update.
81:D8FA  16   8   LDA $1A
81:D8FC  16   8   BMI $81:D903      ; Restore the sign of the actual velocity.
81:D8FE  16   8   LDA #$0180
81:D901  16   8   BRA $81:D906
```

### 81:D903

Finish braking and check terrain.

```asm
; Source    M   X   Instruction       Interpretation
81:D903  16   8   LDA #$FE80
81:D906  16   8   STA $1A           ; Return the velocity to magnitude 384 after the undershoot.
81:D908  16   8   SEP #$20
81:D90A   8   8   LDA #$06
81:D90C   8   8   STA $02           ; Substate six is the next default.
81:D90E   8   8   SEP #$20
81:D910   8   8   LDA $2B
81:D912   8   8   AND #$04
81:D914   8   8   BNE $81:D922      ; A missing floor overrides six.
81:D916   8   8   LDA #$08
81:D918   8   8   STA $02
81:D91A   8   8   LDA #$30
81:D91C   8   8   STA $1E
81:D91E   8   8   LDA #$FF
81:D920   8   8   STA $2F
81:D922   8   8   JSL $848EEA
81:D926   8   8   LDA $2B
81:D928   8   8   AND #$03
81:D92A   8   8   BEQ $81:D92E
81:D92C   8   8   STZ $27           ; Side contact requests a damage-stage transition.
81:D92E   8   8   RTS
```

### 81:D92F

Roll at constant speed.

```asm
; Source    M   X   Instruction       Interpretation
81:D92F   8   8   JSL $82823E       ; Apply horizontal motion only.
81:D933   8   8   JSL $8491BE
81:D937   8   8   LDA $2B
81:D939   8   8   AND #$04
81:D93B   8   8   BNE $81:D949      ; Loss of ground schedules a fall.
81:D93D   8   8   LDA #$08
81:D93F   8   8   STA $02
81:D941   8   8   LDA #$30
81:D943   8   8   STA $1E
81:D945   8   8   LDA #$FF
81:D947   8   8   STA $2F
81:D949   8   8   JSL $848EEA
81:D94D   8   8   LDA $2B
81:D94F   8   8   AND #$03
81:D951   8   8   BEQ $81:D955
81:D953   8   8   STZ $27           ; Side contact still clears health.
81:D955   8   8   RTS
```

### 81:D956

Fall and prepare right-facing landing.

```asm
; Source    M   X   Instruction       Interpretation
81:D956   8   8   JSL $8281E8       ; Integrate with gravity.
81:D95A   8   8   JSL $8491BE
81:D95E   8   8   LDA $2B
81:D960   8   8   AND #$04
81:D962   8   8   BEQ $81:D98D      ; No floor leaves this branch active.
81:D964   8   8   STZ $2F
81:D966   8   8   REP #$10
81:D968   8  16   LDX $33
81:D96A   8  16   LDA #$04
81:D96C   8  16   STA $0037,X       ; Signal the shell spring.
81:D96F   8  16   SEP #$10
81:D971   8   8   LDA $11
81:D973   8   8   AND #$40
81:D975   8   8   REP #$20
81:D977  16   8   BEQ $81:D97E
81:D979  16   8   LDA #$0100        ; Right landing starts at exactly one pixel per update.
81:D97C  16   8   BRA $81:D981
```

### 81:D97E

Resume constant-speed motion after landing.

```asm
; Source    M   X   Instruction       Interpretation
81:D97E  16   8   LDA #$FF00
81:D981  16   8   STA $1A           ; Store signed 256 based on facing.
81:D983  16   8   STZ $1C           ; Clear the entire upward velocity word.
81:D985  16   8   SEP #$20
81:D987   8   8   STZ $1E
81:D989   8   8   LDA #$06
81:D98B   8   8   STA $02           ; Enter constant motion directly, bypassing the 384-speed setup.
81:D98D   8   8   JSL $848EEA
81:D991   8   8   RTS
```

### 81:D992

Dispatch the stopped chassis and sample its shell.

```asm
; Source    M   X   Instruction       Interpretation
81:D992   8   8   LDX $02
81:D994   8   8   JSR ($D9B1,X)     ; Three word entries select setup, resting or falling.
81:D997   8   8   REP #$10
81:D999   8  16   LDX $33
81:D99B   8  16   LDA $002C,X       ; A rider refreshes the same timer as in state four.
81:D99E   8  16   SEP #$10
81:D9A0   8   8   BEQ $81:D9A8
81:D9A2   8   8   LDA #$FF
81:D9A4   8   8   STA $35           ; Reset it to 255.
81:D9A6   8   8   BRA $81:D9AE
```

### 81:D9A8

Expire the stopped chassis.

```asm
; Source    M   X   Instruction       Interpretation
81:D9A8   8   8   DEC $35
81:D9AA   8   8   BNE $81:D9AE
81:D9AC   8   8   STZ $27           ; No rider for the whole countdown requests destruction.
81:D9AE   8   8   JMP $DB3A         ; Evaluate HP in the current dispatch.
```

### 81:D9B7

Enter the stopped phase using the entire contact byte.

```asm
; Source    M   X   Instruction       Interpretation
81:D9B7   8   8   LDA #$02
81:D9B9   8   8   STA $02
81:D9BB   8   8   LDA #$03
81:D9BD   8   8   STA $27           ; Reset HP to three.
81:D9BF   8   8   LDA #$FF
81:D9C1   8   8   STA $35
81:D9C3   8   8   STZ $1A           ; Zero both horizontal velocity bytes.
81:D9C5   8   8   STZ $1B
81:D9C7   8   8   STZ $1F
81:D9C9   8   8   LDA #$30
81:D9CB   8   8   STA $1E           ; Prepare gravity 48 for later use.
81:D9CD   8   8   JSL $8491BE       ; Run terrain directly, without a motion call here.
81:D9D1   8   8   LDA $2B
81:D9D3   8   8   BEQ $81:D9DB      ; Any nonzero contact selects rest, including a side bit alone. Later tests use only bit 2.
81:D9D5   8   8   STZ $2F           ; Clear the airborne marker on this route.
81:D9D7   8   8   LDA #$02
81:D9D9   8   8   BRA $81:D9E1
```

### 81:D9DB

Finish stopped setup.

```asm
; Source    M   X   Instruction       Interpretation
81:D9DB   8   8   LDA #$FF
81:D9DD   8   8   STA $2F
81:D9DF   8   8   LDA #$04          ; A completely zero contact byte selects fall.
81:D9E1   8   8   STA $02           ; Set the initial substate.
81:D9E3   8   8   LDA #$06
81:D9E5   8   8   JSL $848F07
81:D9E9   8   8   REP #$20
81:D9EB  16   8   LDA #$C8E9
81:D9EE  16   8   STA $38           ; Retain the same damage box as in the rolling phase.
81:D9F0  16   8   SEP #$20
81:D9F2   8   8   RTS
```

### 81:D9F3

Probe a resting chassis without movement.

```asm
; Source    M   X   Instruction       Interpretation
81:D9F3   8   8   JSL $8491BE
81:D9F7   8   8   LDA $2B
81:D9F9   8   8   AND #$04          ; Only the floor bit counts here.
81:D9FB   8   8   BNE $81:DA01
81:D9FD   8   8   LDA #$04
81:D9FF   8   8   STA $02           ; If unsupported, enter falling on the next dispatch.
81:DA01   8   8   RTS
```

### 81:DA02

Fall after stopping.

```asm
; Source    M   X   Instruction       Interpretation
81:DA02   8   8   JSL $8281E8       ; Integrate gravity before terrain resolution.
81:DA06   8   8   JSL $8491BE
81:DA0A   8   8   LDA $2B
81:DA0C   8   8   AND #$04
81:DA0E   8   8   BEQ $81:DA16      ; Continue until floor bit 2 is set.
81:DA10   8   8   LDA #$02
81:DA12   8   8   STA $02
81:DA14   8   8   STZ $2F           ; Clear airborne status. There is no explicit velocity clear in this branch.
81:DA16   8   8   RTS
```

### 81:DA17

Count four destruction bursts and request a pickup.

```asm
; Source    M   X   Instruction       Interpretation
81:DA17   8   8   LDA $02
81:DA19   8   8   BNE $81:DA2F      ; Skip initialization after the first entry.
81:DA1B   8   8   INC $02
81:DA1D   8   8   LDA #$11
81:DA1F   8   8   JSL $848F07
81:DA23   8   8   JSL $84A4AB       ; Request a centered effect on update one.
81:DA27   8   8   LDA #$05
81:DA29   8   8   STA $35
81:DA2B   8   8   LDA #$03
81:DA2D   8   8   STA $36           ; Three remaining bursts at intervals of five.
81:DA2F   8   8   DEC $35           ; Decrement on the initialization update too.
81:DA31   8   8   BNE $81:DA83
81:DA33   8   8   DEC $36           ; Decrement the remaining count before doubling it.
81:DA35   8   8   LDA #$05
81:DA37   8   8   STA $35
81:DA39   8   8   LDA $36
81:DA3B   8   8   ASL A
81:DA3C   8   8   TAX
81:DA3D   8   8   REP #$20
81:DA3F  16   8   LDA #$0508
81:DA42  16   8   STA $0004
81:DA45  16   8   LDA $C90D,X       ; Reverse signed word order gives X offsets -16, +8 and -8 on updates 5, 10 and 15.
81:DA48  16   8   CLC
81:DA49  16   8   ADC $05
81:DA4B  16   8   STA $0000
81:DA4E  16   8   LDA $08
81:DA50  16   8   STA $0002
81:DA53  16   8   SEP #$20
81:DA55   8   8   JSL $84A462       ; Request the offset effect using scratch X and Y.
81:DA59   8   8   LDA #$23
81:DA5B   8   8   JSL $8088A2
81:DA5F   8   8   LDA $36
81:DA61   8   8   BNE $81:DA83      ; Nonzero count returns before any pickup or release.
81:DA63   8   8   LDA #$01
81:DA65   8   8   JSL $84A37F       ; Request drop group one at the original chassis position.
81:DA69   8   8   LDA $0B
81:DA6B   8   8   BMI $81:DA74      ; Use the separate delivered-car path for a negative subtype.
81:DA6D   8   8   JSL $828387       ; Ordinary destruction releases the placement and returns A8 X16.
```

### 81:DA71

Finish ordinary chassis destruction.

```asm
; Source    M   X   Instruction       Interpretation
81:DA71   8  16   SEP #$10          ; Restore narrow index registers.
81:DA73   8   8   RTS
```

### 81:DA74

Award carrier credit only for a latched weapon transition.

```asm
; Source    M   X   Instruction       Interpretation
81:DA74   8   8   JSL $828398       ; Release the delivered record without clearing its carrier pointer.
81:DA78   8   8   LDA $32
81:DA7A   8   8   BEQ $81:DA83      ; A zero +$32 bypasses the credit increment even after a full destruction sequence.
81:DA7C   8   8   REP #$10
81:DA7E   8  16   LDX $0C
81:DA80   8  16   INC $000E,X       ; Increment the original carrier byte at +$0E only for a nonzero saved cause.
81:DA83   8  16   SEP #$10          ; All remaining burst and credit outcomes converge here.
81:DA85   8   8   RTS
```

### 81:DA86

Lower the car for 68 updates.

```asm
; Source    M   X   Instruction       Interpretation
81:DA86   8   8   LDA $35
81:DA88   8   8   ASL A             ; Scale the tick by two for signed word offsets.
81:DA89   8   8   TAX
81:DA8A   8   8   REP #$30
81:DA8C  16  16   LDA $8581F6,X     ; Read 68 signed words. All positions agree with RoadAttackerMotion.AdvanceDelivery before adding the carrier anchor.
81:DA90  16  16   SEC
81:DA91  16  16   SBC #$0014        ; Subtract 20 before adding carrier Y.
81:DA94  16  16   LDX $0C
81:DA96  16  16   CLC
81:DA97  16  16   ADC $0008,X
81:DA9A  16  16   STA $08
81:DA9C  16  16   LDA $0005,X
81:DA9F  16  16   STA $05           ; Track the carrier integer X and preserve the car fraction.
81:DAA1  16  16   SEP #$30
81:DAA3   8   8   INC $35
81:DAA5   8   8   LDA $35
81:DAA7   8   8   CMP #$44
81:DAA9   8   8   BCC $81:DAB7      ; Indices 0 through 67. The final five entries hold Y at carrier Y plus 20.
81:DAAB   8   8   LDA #$0E
81:DAAD   8   8   STA $01           ; Begin launch next dispatch.
81:DAAF   8   8   STZ $35           ; Reset the tick index.
81:DAB1   8   8   LDA #$07
81:DAB3   8   8   JSL $848F07
81:DAB7   8   8   RTS
```

### 81:DAB8

Launch left over 34 updates.

```asm
; Source    M   X   Instruction       Interpretation
81:DAB8   8   8   LDA $35
81:DABA   8   8   ASL A
81:DABB   8   8   TAX
81:DABC   8   8   REP #$31          ; Widen both registers and clear carry for the X addition.
81:DABE  16  16   LDA $85827E,X     ; All 34 horizontal samples agree with RoadAttackerMotion.LaunchX, ranging from -1 to -32.
81:DAC2  16  16   LDX $0C
81:DAC4  16  16   ADC $0005,X
81:DAC7  16  16   STA $05
81:DAC9  16  16   LDA $0008,X
81:DACC  16  16   CLC
81:DACD  16  16   ADC #$0014        ; Track carrier Y plus 20.
81:DAD0  16  16   STA $08
81:DAD2  16  16   SEP #$20
81:DAD4   8  16   INC $35
81:DAD6   8  16   LDA $35
81:DAD8   8  16   CMP #$22
81:DADA   8  16   BCC $81:DAED      ; The 34th sample still updates the pose before leaving delivery.
81:DADC   8  16   LDA #$02
81:DADE   8  16   STA $01           ; Restore pursuit with a clear substate and entry latch.
81:DAE0   8  16   STZ $02
81:DAE2   8  16   STZ $03
81:DAE4   8  16   REP #$20
81:DAE6  16  16   LDA #$FDC6
81:DAE9  16  16   STA $1A           ; Initial horizontal speed $FDC6 equals -570 in signed 8.8 units.
81:DAEB  16  16   SEP #$20
81:DAED   8  16   JSL $848EEA       ; This branch calls the animation service with X16.
81:DAF1   8  16   RTS
```

### 81:DAF2

Compare unsigned player and chassis X.

```asm
; Source    M   X   Instruction       Interpretation
81:DAF2   8   8   REP #$20
81:DAF4  16   8   LDA $0BAD
81:DAF7  16   8   SEC
81:DAF8  16   8   SBC $05           ; Carry set includes equality.
81:DAFA  16   8   SEP #$20
81:DAFC   8   8   LDA #$00
81:DAFE   8   8   ROR A
81:DAFF   8   8   ROR A             ; Rotate the comparison into bit 6.
81:DB00   8   8   EOR $11
81:DB02   8   8   AND #$40          ; Zero means the facing is already correct.
81:DB04   8   8   RTS
```

### 81:DB05

Limit rightward speed after the integration step.

```asm
; Source    M   X   Instruction       Interpretation
81:DB05   8   8   LDA $11
81:DB07   8   8   AND #$40
81:DB09   8   8   BEQ $81:DB23      ; Clear bit 6 selects the leftward path.
81:DB0B   8   8   JSL $828195       ; Add the horizontal acceleration byte and update position.
81:DB0F   8   8   REP #$20
81:DB11  16   8   LDA $1A
81:DB13  16   8   CMP #$0200
81:DB16  16   8   BEQ $81:DB37      ; Equality leaves acceleration live. Only an overshoot reaches the cap.
81:DB18  16   8   BMI $81:DB37
81:DB1A  16   8   LDA #$0200
81:DB1D  16   8   STA $1A
81:DB1F  16   8   STZ $1E           ; The wide zero store clears both acceleration bytes.
81:DB21  16   8   BRA $81:DB37
```

### 81:DB23

Limit leftward speed after movement.

```asm
; Source    M   X   Instruction       Interpretation
81:DB23   8   8   JSL $828174       ; Subtract acceleration and update position.
81:DB27   8   8   REP #$20
81:DB29  16   8   LDA $1A
81:DB2B  16   8   CMP #$FE00
81:DB2E  16   8   BPL $81:DB37      ; A nonnegative difference from $FE00 retains the current speed.
81:DB30  16   8   LDA #$FE00
81:DB33  16   8   STA $1A           ; Clamp an overshoot to -512 subpixels per update.
81:DB35  16   8   STZ $1E
81:DB37  16   8   SEP #$30          ; Both paths return with byte registers.
81:DB39   8   8   RTS
```

### 81:DB3A

Transition on zero low HP after a substate.

```asm
; Source    M   X   Instruction       Interpretation
81:DB3A   8   8   LDA $27
81:DB3C   8   8   AND #$7F          ; Ignore the transient high hit bit.
81:DB3E   8   8   BNE $81:DB55      ; Live HP keeps the current phase.
81:DB40   8   8   LDA #$23
81:DB42   8   8   JSL $8088A2
81:DB46   8   8   JSR $DB56         ; Select debris using the old chassis phase.
81:DB49   8   8   INC $01           ; Advance by two through 2, 4, 6 and 8.
81:DB4B   8   8   INC $01
81:DB4D   8   8   STZ $02           ; Reset both substate and entry latch.
81:DB4F   8   8   STZ $03
81:DB51   8   8   LDA $31
81:DB53   8   8   STA $32           ; Remember the prior weapon result as the source of this transition. The common scan clears +$31 only later.
81:DB55   8   8   RTS
```

### 81:DB56

Index three fragment routines.

```asm
; Source    M   X   Instruction       Interpretation
81:DB56   8   8   LDX $01
81:DB58   8   8   DEX               ; Subtract two from phase to get offsets zero, two and four.
81:DB59   8   8   DEX
81:DB5A   8   8   JMP ($DB5D,X)     ; The selected routine returns directly to the caller of this dispatch.
```

### 81:DB63

Begin driver-loss fragments.

```asm
; Source    M   X   Instruction       Interpretation
81:DB63   8   8   LDY #$05          ; Six requests in descending index order.
81:DB65   8   8   JSL $8282D3       ; The small-slot allocator returns A8 X16 with Y preserved. Further iterations enter this call with X16.
```

### 81:DB69

Emit the first six-piece group.

```asm
; Source    M   X   Instruction       Interpretation
81:DB69   8  16   BNE $81:DB8E      ; A failed small-slot request ends this group.
81:DB6B   8  16   INC $0000,X
81:DB6E   8  16   LDA #$0F
81:DB70   8  16   STA $000A,X       ; Small-effect class $0F.
81:DB73   8  16   LDA $C8F5,Y       ; Read the group at $86:C8F5 in reverse.
81:DB76   8  16   STA $000B,X
81:DB79   8  16   LDA $11
81:DB7B   8  16   STA $0011,X
81:DB7E   8  16   LDA $18
81:DB80   8  16   STA $0018,X
81:DB83   8  16   REP #$20
81:DB85  16  16   TDC
81:DB86  16  16   STA $000C,X       ; Pass the chassis direct page as an owner word.
81:DB89  16  16   SEP #$20
81:DB8B   8  16   DEY
81:DB8C   8  16   BPL $81:DB65      ; Loop while the wide index is nonnegative.
81:DB8E   8  16   SEP #$10
81:DB90   8   8   JSL $84A4AB       ; The centered effect is still attempted after a failed fragment request.
81:DB94   8   8   RTS
```

### 81:DB95

Begin rolling-chassis fragments.

```asm
; Source    M   X   Instruction       Interpretation
81:DB95   8   8   LDY #$05          ; Again start at index five.
81:DB97   8   8   JSL $8282D3       ; The first request widens X for the loop.
```

### 81:DB9B

Emit the second six-piece group.

```asm
; Source    M   X   Instruction       Interpretation
81:DB9B   8  16   BNE $81:DBC0      ; Abort the loop on exhaustion.
81:DB9D   8  16   INC $0000,X
81:DBA0   8  16   LDA #$0F
81:DBA2   8  16   STA $000A,X
81:DBA5   8  16   LDA $C8FB,Y       ; Read the adjacent list at $86:C8FB.
81:DBA8   8  16   STA $000B,X
81:DBAB   8  16   LDA $11
81:DBAD   8  16   STA $0011,X
81:DBB0   8  16   LDA $18
81:DBB2   8  16   STA $0018,X
81:DBB5   8  16   REP #$20
81:DBB7  16  16   TDC
81:DBB8  16  16   STA $000C,X       ; Use the same owner.
81:DBBB  16  16   SEP #$20
81:DBBD   8  16   DEY
81:DBBE   8  16   BPL $81:DB97
81:DBC0   8  16   SEP #$10
81:DBC2   8   8   JSL $84A4AB       ; Attempt the second centered effect regardless of loop completion.
81:DBC6   8   8   RTS
```

### 81:DBC7

Begin the last twelve-piece group.

```asm
; Source    M   X   Instruction       Interpretation
81:DBC7   8   8   LDY #$0B          ; The stopped chassis starts at index eleven.
81:DBC9   8   8   JSL $8282D3       ; Return A8 X16 on each call.
```

### 81:DBCD

Emit the final group before the destruction state.

```asm
; Source    M   X   Instruction       Interpretation
81:DBCD   8  16   BNE $81:DBF2      ; A failed request simply terminates this list.
81:DBCF   8  16   INC $0000,X
81:DBD2   8  16   LDA #$0F
81:DBD4   8  16   STA $000A,X
81:DBD7   8  16   LDA $C901,Y       ; Read the twelve selectors at $86:C901 in reverse.
81:DBDA   8  16   STA $000B,X
81:DBDD   8  16   LDA $11
81:DBDF   8  16   STA $0011,X
81:DBE2   8  16   LDA $18
81:DBE4   8  16   STA $0018,X
81:DBE7   8  16   REP #$20
81:DBE9  16  16   TDC
81:DBEA  16  16   STA $000C,X       ; Store the originating chassis pointer.
81:DBED  16  16   SEP #$20
81:DBEF   8  16   DEY
81:DBF0   8  16   BPL $81:DBC9
81:DBF2   8  16   SEP #$10
81:DBF4   8   8   RTS               ; Unlike the first two groups, no centered effect is issued by this branch.
```

### 81:DBF5

Choose the left far probe.

```asm
; Source    M   X   Instruction       Interpretation
81:DBF5   8   8   LDA $11
81:DBF7   8   8   AND #$40
81:DBF9   8   8   BNE $81:DBFF      ; Bit 6 selects direction.
81:DBFB   8   8   LDA #$C0          ; Signed offset -64.
81:DBFD   8   8   BRA $81:DC01
```

### 81:DBFF

Check the far tile first.

```asm
; Source    M   X   Instruction       Interpretation
81:DBFF   8   8   LDA #$40          ; Right far offset +64.
81:DC01   8   8   STA $29
81:DC03   8   8   STZ $2A
81:DC05   8   8   JSL $8490A0       ; Read the tile at the current integer Y.
81:DC09   8   8   CMP #$34
81:DC0B   8   8   BCC $81:DC32      ; Below $34 changes the rule for the near probe.
81:DC0D   8   8   LDA $11
81:DC0F   8   8   AND #$40
81:DC11   8   8   BNE $81:DC17
81:DC13   8   8   LDA #$E0          ; Left near offset -32.
81:DC15   8   8   BRA $81:DC19
```

### 81:DC17

Near rule when the far tile was at least $34.

```asm
; Source    M   X   Instruction       Interpretation
81:DC17   8   8   LDA #$20          ; Right near offset +32.
81:DC19   8   8   STA $29
81:DC1B   8   8   JSL $8490A0
81:DC1F   8   8   CMP #$00
81:DC21   8   8   BEQ $81:DC27      ; Zero forces a turn.
81:DC23   8   8   CMP #$0D
81:DC25   8   8   BCC $81:DC31      ; Only values 1 through 12 avoid turning in this branch.
81:DC27   8   8   LDA #$06
81:DC29   8   8   STA $02           ; Enter substate six with a fresh entry latch.
81:DC2B   8   8   STZ $03
81:DC2D   8   8   LDA #$3C
81:DC2F   8   8   STA $3A           ; Inhibit the player-side test for the next countdown.
81:DC31   8   8   RTS
```

### 81:DC32

Near offset for a low far tile.

```asm
; Source    M   X   Instruction       Interpretation
81:DC32   8   8   LDA $11
81:DC34   8   8   AND #$40
81:DC36   8   8   BNE $81:DC3C      ; Use the same facing convention.
81:DC38   8   8   LDA #$E0          ; Negative offset -32.
81:DC3A   8   8   BRA $81:DC3E
```

### 81:DC3C

Near rule when the far tile was below $34.

```asm
; Source    M   X   Instruction       Interpretation
81:DC3C   8   8   LDA #$20
81:DC3E   8   8   STA $29
81:DC40   8   8   STZ $2A
81:DC42   8   8   JSL $8490A0       ; Resample at plus or minus 32.
81:DC46   8   8   CMP #$34
81:DC48   8   8   BCS $81:DC27      ; Only a near value of $34 or higher enters the common turn branch.
81:DC4A   8   8   RTS
```

### 81:DC4B

Index the four-tick stun displacement.

```asm
; Source    M   X   Instruction       Interpretation
81:DC4B   8   8   DEC $3B           ; Decrement before reading. Only indices three down to zero are reached from a fresh hit.
81:DC4D   8   8   LDX $3B
81:DC4F   8   8   LDA $C913,X       ; All four reachable bytes match RoadAttackerMotion.Shake at the same indices.
81:DC52   8   8   REP #$20
81:DC54  16   8   BMI $81:DC5B      ; The byte load supplied N. REP changes width without changing the sign flag.
81:DC56  16   8   AND #$00FF        ; Positive values extend with zero.
81:DC59  16   8   BRA $81:DC5E
```

### 81:DC5B

Apply signed displacement and restore the previous state.

```asm
; Source    M   X   Instruction       Interpretation
81:DC5B  16   8   ORA #$FF00        ; Fill the high byte for a negative displacement.
81:DC5E  16   8   CLC
81:DC5F  16   8   ADC $05
81:DC61  16   8   STA $05           ; Change integer X by -2, +2, -2, +1 over an uninterrupted stun.
81:DC63  16   8   SEP #$20
81:DC65   8   8   LDA $3B
81:DC67   8   8   BNE $81:DC6D
81:DC69   8   8   LDA $3C
81:DC6B   8   8   STA $01           ; Restore the saved state after the fourth update.
81:DC6D   8   8   RTS
```

### 81:DC6E

Count drive calls and request a projectile.

```asm
; Source    M   X   Instruction       Interpretation
81:DC6E   8   8   DEC $36
81:DC70   8   8   BNE $81:DCBF      ; Only zero attempts a shot.
81:DC72   8   8   JSL $828358       ; Eight slots between $1428 and $1628, exclusive. Success returns Z set, A8 X16.
```

### 81:DC76

Initialize the projectile and choose a positive muzzle offset.

```asm
; Source    M   X   Instruction       Interpretation
81:DC76   8  16   BNE $81:DCBB      ; A full pool skips allocation, the random draw and the shell signal.
81:DC78   8  16   INC $0000,X
81:DC7B   8  16   LDA #$0A
81:DC7D   8  16   STA $000A,X       ; Projectile ID $0A uses subtype zero.
81:DC80   8  16   STZ $000B,X
81:DC83   8  16   LDA $11
81:DC85   8  16   STA $0011,X       ; Pass the current attributes to the projectile.
81:DC88   8  16   AND #$40
81:DC8A   8  16   REP #$21          ; Widen A and explicitly clear carry before the addition.
81:DC8C  16  16   BEQ $81:DC93
81:DC8E  16  16   LDA #$0018        ; Right muzzle is 24 pixels ahead.
81:DC91  16  16   BRA $81:DC96
```

### 81:DC93

Position the shot, schedule the next draw and flag the shell.

```asm
; Source    M   X   Instruction       Interpretation
81:DC93  16  16   LDA #$FFE8        ; Left muzzle offset -24.
81:DC96  16  16   ADC $05
81:DC98  16  16   STA $0005,X       ; Only integer X and Y words are stored.
81:DC9B  16  16   LDA $08
81:DC9D  16  16   CLC
81:DC9E  16  16   ADC #$FFF4        ; Use Y minus 12.
81:DCA1  16  16   STA $0008,X
81:DCA4  16  16   SEP #$20
81:DCA6   8  16   JSL $849086       ; The generator preserves the caller widths.
81:DCAA   8  16   AND #$0F
81:DCAC   8  16   XBA
81:DCAD   8  16   LDA #$00
81:DCAF   8  16   XBA               ; Zero the hidden high byte before the wide TAX.
81:DCB0   8  16   TAX
81:DCB1   8  16   LDA $C91B,X       ; The sixteen values at $86:C91B match RoadAttackerMotion.Delay in low-nibble order.
81:DCB4   8  16   STA $36
81:DCB6   8  16   LDX $33
81:DCB8   8  16   INC $003B,X       ; Increment the linked shell fire latch.
81:DCBB   8  16   SEP #$10
81:DCBD   8   8   INC $36           ; Success adds one to the sampled delay. Failure increments zero to one, retrying on the next drive update.
81:DCBF   8   8   RTS
```

### 81:DCC0

Use the old shell state for animation, then copy the fresh chassis state for contact.

```asm
; Source    M   X   Instruction       Interpretation
81:DCC0   8   8   REP #$30
81:DCC2  16  16   LDX $33           ; Follow the chassis word written at $D689.
81:DCC4  16  16   LDA $0005,X
81:DCC7  16  16   STA $05           ; Copy the two integer coordinates. Their fractional bytes belong to this shell slot.
81:DCC9  16  16   LDA $0008,X
81:DCCC  16  16   STA $08
81:DCCE  16  16   SEP #$20
81:DCD0   8  16   LDA $0011,X
81:DCD3   8  16   STA $11           ; Copy current attributes before any shell-specific setup.
81:DCD5   8  16   SEP #$10
81:DCD7   8   8   LDX $01
81:DCD9   8   8   JSR ($DD0D,X)     ; This dispatch reads the previous shell state. It precedes copying the new chassis state.
81:DCDC   8   8   JSR $DDD0         ; Apply a pending spring impulse and progress existing compression.
81:DCDF   8   8   REP #$30
81:DCE1  16  16   LDA $35
81:DCE3  16  16   CLC
81:DCE4  16  16   ADC $2C
81:DCE6  16  16   AND #$00FF        ; Keep the low byte of compression plus the previous support latch.
81:DCE9  16  16   CLC
81:DCEA  16  16   ADC $08
81:DCEC  16  16   STA $08           ; Apply this offset to the shell only.
81:DCEE  16  16   LDX $33
81:DCF0  16  16   LDA $0000,X
81:DCF3  16  16   STA $00           ; Copy chassis activity and phase together.
81:DCF5  16  16   LDA $0002,X
81:DCF8  16  16   STA $02           ; Also copy substate and its entry byte.
81:DCFA  16  16   SEP #$30
81:DCFC   8   8   LDA $01
81:DCFE   8   8   CMP #$04
81:DD00   8   8   BCC $81:DD09      ; New phases zero and two skip contact.
81:DD02   8   8   CMP #$0A
81:DD04   8   8   BEQ $81:DD09      ; Phase ten also skips it, retaining the previous latch.
81:DD06   8   8   JSR $DE0C         ; The other phases at least four, including 12 and 14, call the contact routine.
81:DD09   8   8   JML $8280B4       ; Run the display check independently of the chassis.
```

### 81:DD1D

Initialize shell geometry and local spring state.

```asm
; Source    M   X   Instruction       Interpretation
81:DD1D   8   8   JSL $82827D       ; Common enemy setup also resets shared actor fields.
81:DD21   8   8   STZ $3B           ; Clear the shot signal.
81:DD23   8   8   LDA #$03
81:DD25   8   8   JSL $848F07
81:DD29   8   8   STZ $36           ; Clear target compression, displacement, impulse and support.
81:DD2B   8   8   STZ $35
81:DD2D   8   8   STZ $37
81:DD2F   8   8   STZ $2C
81:DD31   8   8   REP #$20
81:DD33  16   8   LDA #$C92B
81:DD36  16   8   STA $20           ; Initial deck uses the data record at $86:C92B.
81:DD38  16   8   SEP #$20
81:DD3A   8   8   RTS               ; The phase-ten table entry also targets this bare return.
```

### 81:DD3B

Dispatch the copied pursuit substate.

```asm
; Source    M   X   Instruction       Interpretation
81:DD3B   8   8   LDX $02
81:DD3D   8   8   JMP ($DD40,X)     ; Tail-dispatch to four shell scripts using even offsets.
```

### 81:DD48

Follow pursuit fall.

```asm
; Source    M   X   Instruction       Interpretation
81:DD48   8   8   LDA $03
81:DD4A   8   8   BNE $81:DD52      ; Reset the shell script only on a fresh substate.
81:DD4C   8   8   LDA #$03
81:DD4E   8   8   JSL $848F07
81:DD52   8   8   JSL $848EEA       ; Advance on the entry tick too.
81:DD56   8   8   RTS
```

### 81:DD57

Use the firing signal during pursuit drive.

```asm
; Source    M   X   Instruction       Interpretation
81:DD57   8   8   LDA $03
81:DD59   8   8   BNE $81:DD61      ; Install the neutral shell selector only on entry.
81:DD5B   8   8   LDA #$03
81:DD5D   8   8   JSL $848F07
81:DD61   8   8   LDA $3B
81:DD63   8   8   BEQ $81:DD6D      ; No signal leaves the current selector alone.
81:DD65   8   8   STZ $3B           ; Consume the entire signal byte.
81:DD67   8   8   LDA #$05
81:DD69   8   8   JSL $848F07       ; Start selector five, then advance it.
81:DD6D   8   8   JSL $848EEA
81:DD71   8   8   RTS
```

### 81:DD72

Follow pursuit wait.

```asm
; Source    M   X   Instruction       Interpretation
81:DD72   8   8   LDA $03
81:DD74   8   8   BNE $81:DD7C      ; Only a new wait selects script four.
81:DD76   8   8   LDA #$04
81:DD78   8   8   JSL $848F07
81:DD7C   8   8   JSL $848EEA       ; Advance after optional initialization.
81:DD80   8   8   RTS
```

### 81:DD81

Follow the turn.

```asm
; Source    M   X   Instruction       Interpretation
81:DD81   8   8   LDA $03
81:DD83   8   8   BNE $81:DD8B
81:DD85   8   8   LDA #$10
81:DD87   8   8   JSL $848F07       ; Select script sixteen once.
81:DD8B   8   8   JSL $848EEA       ; Keep advancing during the turn.
81:DD8F   8   8   RTS
```

### 81:DD90

Change the deck on entering the rolling phase.

```asm
; Source    M   X   Instruction       Interpretation
81:DD90   8   8   LDX $02
81:DD92   8   8   BNE $81:DDA3      ; The shell still carries the prior copied substate.
81:DD94   8   8   LDA #$01
81:DD96   8   8   JSL $848F07
81:DD9A   8   8   REP #$20
81:DD9C  16   8   LDA #$C92F
81:DD9F  16   8   STA $20           ; Replace the deck only when that byte is zero. It can lag a chassis transition by one tick.
81:DDA1  16   8   SEP #$20
81:DDA3   8   8   JSL $848EEA
81:DDA7   8   8   RTS
```

### 81:DDA8

Change the deck on entering the stopped phase.

```asm
; Source    M   X   Instruction       Interpretation
81:DDA8   8   8   LDA $02
81:DDAA   8   8   BNE $81:DDBB      ; Skip replacement when already in a nonzero substate.
81:DDAC   8   8   LDA #$02
81:DDAE   8   8   JSL $848F07
81:DDB2   8   8   REP #$20
81:DDB4  16   8   LDA #$C933
81:DDB7  16   8   STA $20           ; Use the shorter box, independent of the common weapon receiver.
81:DDB9  16   8   SEP #$20
81:DDBB   8   8   JSL $848EEA
81:DDBF   8   8   RTS
```

### 81:DDC0

Freeze the destruction selector after setup.

```asm
; Source    M   X   Instruction       Interpretation
81:DDC0   8   8   LDA $02
81:DDC2   8   8   BNE $81:DDCA      ; Entry installs selector seventeen.
81:DDC4   8   8   LDA #$11
81:DDC6   8   8   JSL $848F07
81:DDCA   8   8   RTS               ; The subsequent destruction state returns unchanged.
```

### 81:DDCB

Advance on launch and skip animation when lowering.

```asm
; Source    M   X   Instruction       Interpretation
81:DDCB   8   8   JSL $848EEA       ; State fourteen advances the existing script.
81:DDCF   8   8   RTS               ; State twelve enters directly at this return.
```

### 81:DDD0

Check for spring work.

```asm
; Source    M   X   Instruction       Interpretation
81:DDD0   8   8   LDA $37
81:DDD2   8   8   BNE $81:DDDB      ; A pending impulse replaces the target immediately.
81:DDD4   8   8   LDA $36
81:DDD6   8   8   CMP $35
81:DDD8   8   8   BNE $81:DDE3      ; No pending impulse and equal target and displacement need no update.
81:DDDA   8   8   RTS
```

### 81:DDDB

Start or continue compression.

```asm
; Source    M   X   Instruction       Interpretation
81:DDDB   8   8   STA $36           ; Latch the requested target and clear the request.
81:DDDD   8   8   STZ $37
81:DDDF   8   8   LDA #$01
81:DDE1   8   8   STA $39           ; A fresh impulse starts at one, which decrements immediately.
81:DDE3   8   8   DEC $39
81:DDE5   8   8   BNE $81:DE0B      ; Wait for the divider to reach zero.
81:DDE7   8   8   LDA #$01
81:DDE9   8   8   STA $39
81:DDEB   8   8   LDA $36
81:DDED   8   8   CMP $35
81:DDEF   8   8   BCC $81:DDF5      ; Move the displacement one unit toward the target.
81:DDF1   8   8   INC $35           ; Compression advances every tick by default.
81:DDF3   8   8   BRA $81:DDF7
```

### 81:DDF5

Rebound and schedule the next spring tick.

```asm
; Source    M   X   Instruction       Interpretation
81:DDF5   8   8   DEC $35           ; Decrease compression when the target is smaller.
81:DDF7   8   8   LDA $36
81:DDF9   8   8   BNE $81:DDFF
81:DDFB   8   8   LDA #$03
81:DDFD   8   8   STA $39           ; A zero target spaces steps by three updates.
81:DDFF   8   8   LDA $35
81:DE01   8   8   CMP $36
81:DE03   8   8   BNE $81:DE0B
81:DE05   8   8   STZ $36           ; Reaching a target requests return to zero.
81:DE07   8   8   LDA #$03
81:DE09   8   8   STA $39           ; Also wait three updates before the first rebound step.
81:DE0B   8   8   RTS
```

### 81:DE0C

Transfer prior support before resolving the new contact.

```asm
; Source    M   X   Instruction       Interpretation
81:DE0C   8   8   LDA $2C
81:DE0E   8   8   STA $3A           ; Remember whether the shell previously supported the player.
81:DE10   8   8   BEQ $81:DE35
81:DE12   8   8   LDA $0BD4
81:DE15   8   8   AND #$04
81:DE17   8   8   BNE $81:DE35      ; Player flag bit 2 already set blocks transfer.
81:DE19   8   8   REP #$20
81:DE1B  16   8   LDA $05
81:DE1D  16   8   SEC
81:DE1E  16   8   SBC $22           ; Subtract the pre-dispatch integer shell X saved by the regular enemy dispatcher.
81:DE20  16   8   CLC
81:DE21  16   8   ADC $0BAD
81:DE24  16   8   STA $0BAD         ; Add the horizontal displacement to the player, preserving subpixels.
81:DE27  16   8   LDA $08
81:DE29  16   8   SEC
81:DE2A  16   8   SBC $24
81:DE2C  16   8   CLC
81:DE2D  16   8   ADC $0BB0
81:DE30  16   8   STA $0BB0         ; Apply vertical motion including the new spring offset.
81:DE33  16   8   SEP #$20
81:DE35   8   8   STZ $2C           ; Clear support only when this contact path runs.
81:DE37   8   8   REP #$10
81:DE39   8  16   LDX #$0BA8
81:DE3C   8  16   JSL $849C0E       ; Compare against the player record at $0BA8. Carry clear skips resolution.
81:DE40   8  16   BCC $81:DEA4
81:DE42   8  16   REP #$20
81:DE44  16  16   LDA $0004
81:DE47  16  16   CMP $0006
81:DE4A  16  16   BEQ $81:DE84      ; Equal penetration depths choose horizontal resolution.
81:DE4C  16  16   BCC $81:DE84      ; A smaller horizontal penetration also resolves sideways.
81:DE4E  16  16   LDA $0002
81:DE51  16  16   BPL $81:DE5C
81:DE53  16  16   INC A
81:DE54  16  16   INC A             ; Adjust a negative vertical correction by two before applying it.
81:DE55  16  16   CLC
81:DE56  16  16   ADC $0BB0
81:DE59  16  16   STA $0BB0
81:DE5C  16  16   SEP #$20
81:DE5E   8  16   LDA $0003
81:DE61   8  16   BMI $81:DE71      ; The sign byte of the vertical correction determines the support branch.
81:DE63   8  16   LDA $0BD3
81:DE66   8  16   ORA $0BD4
81:DE69   8  16   AND #$04
81:DE6B   8  16   BNE $81:DEA4      ; An existing current or prior floor flag blocks the opposite-side flag.
81:DE6D   8  16   LDA #$08
81:DE6F   8  16   BRA $81:DE7F
```

### 81:DE71

Mark the new support contact.

```asm
; Source    M   X   Instruction       Interpretation
81:DE71   8  16   LDA $3A
81:DE73   8  16   BNE $81:DE79      ; A continuing ride does not issue another impulse.
81:DE75   8  16   LDA #$02
81:DE77   8  16   STA $37           ; A new rider queues a two-pixel impulse for the next shell update.
81:DE79   8  16   LDA #$01
81:DE7B   8  16   STA $2C           ; Latch support for the next transfer and car timeout check.
81:DE7D   8  16   LDA #$04
81:DE7F   8  16   TSB $0BD4         ; Set the appropriate player contact bit.
81:DE82   8  16   BRA $81:DEA4
```

### 81:DE84

Resolve a nonnegative side correction.

```asm
; Source    M   X   Instruction       Interpretation
81:DE84  16  16   LDA $0000
81:DE87  16  16   BMI $81:DE8C      ; Choose the one-pixel adjustment by sign.
81:DE89  16  16   DEC A             ; Subtract one before applying the displacement.
81:DE8A  16  16   BRA $81:DE8D
```

### 81:DE8C

Resolve a negative side correction and set the directional flag.

```asm
; Source    M   X   Instruction       Interpretation
81:DE8C  16  16   INC A             ; Add one before applying the displacement.
81:DE8D  16  16   CLC
81:DE8E  16  16   ADC $0BAD
81:DE91  16  16   STA $0BAD         ; Write the corrected player integer X only.
81:DE94  16  16   SEP #$20
81:DE96   8  16   LDA $0001
81:DE99   8  16   BMI $81:DE9F      ; Read the original signed correction to select the side.
81:DE9B   8  16   LDA #$02
81:DE9D   8  16   BRA $81:DEA1
```

### 81:DE9F

Leave the contact pass.

```asm
; Source    M   X   Instruction       Interpretation
81:DE9F   8  16   LDA #$01
81:DEA1   8  16   TSB $0BD4         ; Merge the selected side flag into the player byte.
81:DEA4   8  16   SEP #$30          ; All exits narrow the registers, including no overlap.
81:DEA6   8   8   RTS
```

### 82:A0DE

Dispatch the clamp.

```asm
; Source    M   X   Instruction       Interpretation
82:A0DE   8   8   LDX $01
82:A0E0   8   8   JMP ($A0E3,X)     ; Its first state enters through $82:A0E3.
```

### 82:A0EB

Reset the clamp vertical offset.

```asm
; Source    M   X   Instruction       Interpretation
82:A0EB   8   8   JSL $82827D       ; Use common enemy setup.
82:A0EF   8   8   LDA #$06
82:A0F1   8   8   STA $12
82:A0F3   8   8   LDA #$00
82:A0F5   8   8   JSL $848F07
82:A0F9   8   8   LDA #$30
82:A0FB   8   8   STA $37           ; Initialize a 48-update counter.
82:A0FD   8   8   REP #$20
82:A0FF  16   8   STZ $33           ; Clear both working words.
82:A101  16   8   STZ $35
82:A103  16   8   SEP #$20
82:A105   8   8   JSR $A171         ; Resolve an initial position using the carrier.
82:A108   8   8   JML $8280B4
```

### 82:A171

Follow the carrier independently of the chassis.

```asm
; Source    M   X   Instruction       Interpretation
82:A171   8   8   PHP
82:A172   8   8   REP #$30
82:A174  16  16   LDX $0C           ; Use the +$0C pointer passed by the chassis.
82:A176  16  16   LDA $0005,X
82:A179  16  16   STA $05
82:A17B  16  16   LDA $0008,X
82:A17E  16  16   SEC
82:A17F  16  16   SBC #$0021        ; Base Y is carrier Y minus 33.
82:A182  16  16   CLC
82:A183  16  16   ADC $35           ; Apply the live clamp offset word.
82:A185  16  16   STA $08
82:A187  16  16   PLP
```

### 82:FB2F

Arm the encounter after the player reaches $1B60.

```asm
; Source    M   X   Instruction       Interpretation
82:FB2F   8   8   LDX $01
82:FB31   8   8   BNE $82:FB51
82:FB33   8   8   REP #$20
82:FB35  16   8   LDA $0BAD
82:FB38  16   8   CMP #$1B60
82:FB3B  16   8   BCC $82:FB50      ; Equality arms the trigger.
82:FB3D  16   8   LDA #$1B40
82:FB40  16   8   STA $1E5E         ; Install the first horizontal bound.
82:FB43  16   8   LDA #$1D00
82:FB46  16   8   STA $1E60         ; Install the second bound.
82:FB49  16   8   LDX #$02
82:FB4B  16   8   STX $1F81
82:FB4E  16   8   INC $01           ; A16 increments the word starting at the phase byte.
82:FB50  16   8   RTL
```

### 82:FB51

Wait for the camera threshold.

```asm
; Source    M   X   Instruction       Interpretation
82:FB51   8   8   REP #$10
82:FB53   8  16   LDX $1E4D
82:FB56   8  16   CPX #$1AE0        ; Admit at camera X $1AE0 or higher.
82:FB59   8  16   BCC $82:FB50
82:FB5B   8  16   JSL $828321       ; Try the regular enemy pool with a wide index.
```

### 82:FB5F

Create the carrier.

```asm
; Source    M   X   Instruction       Interpretation
82:FB5F   8  16   BNE $82:FB50      ; No slot leaves the trigger active for another attempt.
82:FB61   8  16   INC $0000,X
82:FB64   8  16   LDA #$1A
82:FB66   8  16   STA $000A,X       ; Set regular ID $1A.
82:FB69   8  16   JML $828398       ; Only successful allocation clears this trigger.
```

### 84:9B03

Distinguish the contact call from the chassis damage-stage check.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27           ; A zero raw HP byte takes the common zero-result return.
84:9B07   8  16   BEQ $84:9B79
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Inactive presentation suppresses contact.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; A nonzero global flag also suppresses contact. No phase increment occurs on these early exits.
84:9B12   8  16   LDA $0C32
```

### 84:9B3E

Return from a skipped actor contact.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10
84:9B40   8   8   LDA #$00          ; A skipped contact returns zero to the pursuit dispatcher.
84:9B42   8   8   RTL
```

### 84:9B43

Check the actual prerequisites of the chassis weapon call.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Remove the previous high hit bit before testing HP.
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Nonzero +$30 blocks the weapon scan.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; The actor must also have nonzero +$0E. There is no phase comparison in these gates.
84:9B55   8  16   LDX #$1228
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Ignore inactive weapon slots.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Ignore weapons already marked at +$30.
84:9B64   8  16   JSL $849C0E
84:9B68   8  16   BCC $84:9B6D
84:9B6A   8  16   JMP $9E10         ; The first geometric overlap exits the search.
```

### 84:9B6D

Move to the next weapon or return zero.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance by 64 bytes.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428        ; Stop before $1428, after eight weapon slots.
84:9B77  16  16   BCC $84:9B58
84:9B79  16  16   SEP #$30          ; A miss returns both registers narrow with a zero result.
84:9B7B   8   8   LDA #$00
84:9B7D   8   8   RTL
```

### 84:9E10

Resolve the chassis response row.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF        ; Use the low byte of the overlapping weapon ID.
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; For the standard chassis row 3, $86:EF3D contains $00A0.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the weapon ID to obtain the row-relative byte offset.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004         ; Default nonlethal result is one.
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y
84:9E43   8  16   BPL $84:9E53      ; All thirty checked entries for this row have bit 7 clear.
```

### 84:9E53

Evaluate an ordinary damage byte.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; The zero-damage column clears the return byte, yet the earlier overlap has ended the scan.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the indexed response from low HP.
84:9E71   8  16   BMI $84:9E94
84:9E73   8  16   BEQ $84:9E94      ; A zero or negative remainder takes the lethal branch.
84:9E75   8  16   STA $27           ; Store surviving HP.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; The weapon receives state eight on the ordinary surviving path.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Handle depletion and set the transient HP bit.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear the low HP bits.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Set result $FF and weapon phase six.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Set the transient high bit on both ordinary outcome paths.
```

### 84:9EDC

Return the saved result to the chassis.

```asm
; Source    M   X   Instruction       Interpretation
84:9EDC  16  16   SEP #$30          ; Narrow A and indices before recovering two saved bytes.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA               ; The final pop supplies the result and Z at the chassis branch.
84:9EE4   8   8   RTL
```

### 88:93A4

Locate the carrier active controller.

```asm
; Source    M   X   Instruction       Interpretation
88:93A4   8   8   LDX $01
88:93A6   8   8   JMP ($93A9,X)     ; Phase two reads $88:93AB.
```

### 88:93AF

Resolve the carrier startup substate.

```asm
; Source    M   X   Instruction       Interpretation
88:93AF   8   8   LDX $02
88:93B1   8   8   JMP ($93B4,X)     ; Even offsets zero, two and four precede active delivery.
```

### 88:93BA

Initialize the stage 00 carrier.

```asm
; Source    M   X   Instruction       Interpretation
88:93BA   8   8   LDA #$02
88:93BC   8   8   STA $02           ; Select the first waiting state.
88:93BE   8   8   LDA #$FA
88:93C0   8   8   JSL $84A311
88:93C4   8   8   LDA #$18
88:93C6   8   8   JSL $8088A2
88:93CA   8   8   LDA #$11
88:93CC   8   8   STA $00C0
88:93CF   8   8   STZ $0E           ; Initialize the credit byte to zero.
88:93D1   8   8   LDA #$1E
88:93D3   8   8   STA $39
88:93D5   8   8   STZ $04           ; Clear both coordinate fractions on this actor.
88:93D7   8   8   STZ $07
88:93D9   8   8   REP #$20
88:93DB  16   8   LDA #$FFFF
88:93DE  16   8   STA $37           ; Initial bobbing increment is -1.
88:93E0  16   8   LDA #$1B80
88:93E3  16   8   STA $05           ; Start at world X $1B80.
88:93E5  16   8   LDA #$0100
88:93E8  16   8   STA $08           ; Initial Y is $0100.
88:93EA  16   8   LDA #$0B20
88:93ED  16   8   STA $12
88:93EF  16   8   LDA #$0150
88:93F2  16   8   STA $14
88:93F4  16   8   TDC
88:93F5  16   8   STA $1F2E         ; Publish a direct-page word identifying this carrier.
88:93F8  16   8   JML $80E02E
```

### 88:93FC

Wait for the active external operation.

```asm
; Source    M   X   Instruction       Interpretation
88:93FC   8   8   LDA $1F27
88:93FF   8   8   BEQ $88:9402      ; Only a zero flag advances.
88:9401   8   8   RTL
```

### 88:9402

Select the second waiting state.

```asm
; Source    M   X   Instruction       Interpretation
88:9402   8   8   LDA #$04
88:9404   8   8   STA $02           ; Set offset four.
88:9406   8   8   REP #$21
88:9408  16   8   LDA $1E8D
88:940B  16   8   ADC #$0100
88:940E  16   8   STA $1E8D         ; Add 256 before the next request.
88:9411  16   8   JML $80E02E
```

### 88:9415

Check the operation flag again.

```asm
; Source    M   X   Instruction       Interpretation
88:9415   8   8   LDA $1F27
88:9418   8   8   BEQ $88:941B      ; Only zero proceeds to the active controller.
88:941A   8   8   RTL
```

### 88:941B

Activate carrier phase two.

```asm
; Source    M   X   Instruction       Interpretation
88:941B   8   8   LDA #$02
88:941D   8   8   STA $01           ; The next dispatch targets $9439.
88:941F   8   8   STZ $02           ; Start active substate zero.
88:9421   8   8   REP #$21
88:9423  16   8   LDA $1E8D
88:9426  16   8   ADC #$FF00
88:9429  16   8   STA $1E8D         ; Remove the previously added offset.
88:942C  16   8   LDX #$13
88:942E  16   8   STX $00C0
88:9431  16   8   JSL $80E01E
```

### 88:9439

Reach the active subdispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:9439   8   8   DEC $39
88:943B   8   8   BNE $88:9452      ; The countdown can skip directly to substate selection.
88:943D   8   8   LDA #$1E
88:943F   8   8   STA $39
88:9441   8   8   REP #$20
88:9443  16   8   LDA $08
88:9445  16   8   CMP #$0100
88:9448  16   8   SEP #$20          ; Restore A8 for the height gate.
88:944A   8   8   BCC $88:9452      ; Below 256 also goes straight to substate selection.
88:944C   8   8   LDA #$19
88:944E   8   8   JSL $8088A2
```

### 88:9452

Run a carrier action and consume destruction credit.

```asm
; Source    M   X   Instruction       Interpretation
88:9452   8   8   LDX $02
88:9454   8   8   JSR ($9499,X)     ; Action eight dispatches the allocation test at $88:9511.
88:9457   8   8   SEP #$20          ; Individual actions may leave a wide accumulator.
88:9459   8   8   LDA $02
88:945B   8   8   CMP #$0A
88:945D   8   8   BEQ $88:946F      ; Do not restart action ten.
88:945F   8   8   LDA #$01
88:9461   8   8   CMP $0E
88:9463   8   8   BCS $88:946F      ; One or fewer credits leaves the next action alone.
88:9465   8   8   LDA #$0A
88:9467   8   8   STA $02           ; At least two select action ten and clear the substate and retained address.
88:9469   8   8   STZ $03
88:946B   8   8   STZ $3B
88:946D   8   8   STZ $3C
```

### 88:946F

Continue after the delivery-credit test.

```asm
; Source    M   X   Instruction       Interpretation
88:946F   8   8   REP #$20          ; Both the unchanged action and the action-ten transition resume here.
88:9471  16   8   JSR $9719         ; The rest of the carrier movement and encounter sequence lies outside the chassis review.
```

### 88:94A5

Prepare carrier descent.

```asm
; Source    M   X   Instruction       Interpretation
88:94A5   8   8   LDA #$02
88:94A7   8   8   STA $02           ; Select action two.
88:94A9   8   8   REP #$20
88:94AB  16   8   STZ $1A
88:94AD  16   8   LDA #$FF80
88:94B0  16   8   STA $1C           ; The signed vertical velocity is -128 in 8.8 units.
88:94B2  16   8   RTS
```

### 88:94B3

Descend to the active height.

```asm
; Source    M   X   Instruction       Interpretation
88:94B3   8   8   JSL $82825D       ; Subtract velocity from the vertical position.
88:94B7   8   8   REP #$20
88:94B9  16   8   LDA $08
88:94BB  16   8   CMP #$0140
88:94BE  16   8   BCC $88:94C9      ; Below Y 320 keep descending.
88:94C0  16   8   LDX #$04
88:94C2  16   8   STX $02
88:94C4  16   8   LDA #$0078
88:94C7  16   8   STA $35           ; Select steering and initialize the delivery timer word to 120.
88:94C9  16   8   SEP #$20
88:94CB   8   8   RTS
```

### 88:94CC

Choose a horizontal interval.

```asm
; Source    M   X   Instruction       Interpretation
88:94CC   8   8   REP #$31          ; Widen both registers and clear carry.
88:94CE  16  16   LDX #$0160
88:94D1  16  16   LDA $05
88:94D3  16  16   ADC #$FFA0
88:94D6  16  16   CMP $0BAD         ; Compare carrier X minus 96 to player X.
88:94D9  16  16   BCC $88:94DE
88:94DB  16  16   LDX #$FEA0
88:94DE  16  16   STX $1A           ; Select +352 if below the player coordinate, otherwise -352.
88:94E0  16  16   JSL $849086
88:94E4  16  16   AND #$0006        ; Select a word offset among 0, 2, 4 and 6.
88:94E7  16  16   TAX
88:94E8  16  16   LDA $CB06,X
88:94EB  16  16   STA $33           ; Store the interval word, then advance immediately.
88:94ED  16  16   SEP #$10
88:94EF  16   8   LDX #$06
88:94F1  16   8   STX $02           ; Action six counts eligible delivery ticks.
88:94F3  16   8   JSL $82823E
88:94F7  16   8   RTS
```

### 88:94F8

Give the steering timer priority.

```asm
; Source    M   X   Instruction       Interpretation
88:94F8   8   8   REP #$20
88:94FA  16   8   DEC $33           ; Decrement the word at +$33.
88:94FC  16   8   BNE $88:9503
88:94FE  16   8   LDX #$04
88:9500  16   8   STX $02           ; On zero select steering and return without decrementing +$35.
88:9502  16   8   RTS
```

### 88:9503

Schedule a delivery request.

```asm
; Source    M   X   Instruction       Interpretation
88:9503  16   8   DEC $35           ; Decrement +$35 as a word only while the heading interval remains active.
88:9505  16   8   BNE $88:950C
88:9507  16   8   LDX #$08
88:9509  16   8   STX $02           ; On zero select action eight, which runs on a later carrier dispatch.
88:950B  16   8   RTS
```

### 88:950C

Advance while both timers are live.

```asm
; Source    M   X   Instruction       Interpretation
88:950C  16   8   JSL $82823E       ; Move horizontally, keeping both timer updates.
88:9510  16   8   RTS
```

### 88:9511

Check chassis population at the carrier.

```asm
; Source    M   X   Instruction       Interpretation
88:9511   8   8   LDA #$11
88:9513   8   8   STA $0A           ; Temporarily use ID $11 across the same peer scan.
88:9515   8   8   JSL $84A1D0
88:9519   8   8   LDA #$1A
88:951B   8   8   STA $0A           ; Restore carrier ID $1A.
88:951D   8   8   CPY #$04
88:951F   8   8   BNE $88:9524      ; The carrier suppresses the request only at exactly two other cars. The chassis later rejects two or more.
88:9521   8   8   JMP $954D         ; Skip to the shared cooldown.
```

### 88:9524

Request a single chassis slot.

```asm
; Source    M   X   Instruction       Interpretation
88:9524   8   8   JSL $828321       ; This call does not reserve either companion.
```

### 88:9528

Create a delivered car or reload the cooldown.

```asm
; Source    M   X   Instruction       Interpretation
88:9528   8  16   BNE $88:954D      ; A full pool still consumes the attempt.
88:952A   8  16   INC $0000,X
88:952D   8  16   LDA #$11
88:952F   8  16   STA $000A,X       ; Install ID $11.
88:9532   8  16   LDA #$80
88:9534   8  16   STA $000B,X       ; Subtype $80 selects delivery.
88:9537   8  16   REP #$20
88:9539  16  16   TDC
88:953A  16  16   STA $000C,X       ; Pass the carrier direct page in +$0C.
88:953D  16  16   LDA $05
88:953F  16  16   STA $0005,X       ; Copy the integer X word only.
88:9542  16  16   LDA $08
88:9544  16  16   SEC
88:9545  16  16   SBC #$0030        ; The initial Y is carrier Y minus 48, preceding the lowering table.
88:9548  16  16   STA $0008,X
88:954B  16  16   SEP #$20
88:954D   8  16   SEP #$10
88:954F   8   8   LDA #$F0
88:9551   8   8   STA $35           ; Reload the low timer byte to 240 even on failure or population rejection.
88:9553   8   8   LDA #$06
88:9555   8   8   STA $02           ; Return to carrier action six.
88:9557   8   8   RTS
```

## Sources

- `docs/parity/x1-intro/README.md`
- `docs/parity/x1-intro/road-chassis.md`
- `docs/parity/x1-intro/road-attacker-shot.md`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttacker.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttacker.Import.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerCarrier.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerClamp.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerDebris.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerMotion.cs`
- `XSharp.Tests/IntroRoadAttackerTests.cs`
- `XSharp.Tests/RoadAttackerChassisTests.cs`
- `XSharp.Tests/RoadAttackerPairImportTests.cs`
- `XSharp.Tests/RoadAttackerSpawnTests.cs`
- `docs/levels/type2-runtime-coverage.md`
- `tools/parity/test_x1_road_readers.py`
- `tools/parity/test_x1_delivery_offsets.py`
- `tools/parity/test_x1_bank83_weapons.py`

## Open questions

- RoadAttacker.InitializeOriginalControl allocates a shell directly when space exists. The reviewed method has no lower-slot migration branch. On the ordinary path an unavailable slot can also skip shell creation without the explicit native abort. The actual engine allocation order and existing reservations need a paired trace.
- The Intro notes and several managed comments reference USA Rev 1. The instruction locations and probe here use the pinned USA 1.0 revision. The .NET flight comparison in x1-actor-1a stops at requests and leaves the chassis behavior unpaired.
- RoadAttackerCarrier.Emit checks for at least three free records before reserving the chassis. The source initially attempts one and allocates the shell and clamp inside the chassis state. Late failure effects on slot history need a trace.
- The stopped setup at $81:D9D3 branches on any contact. RoadAttackerMotion.Coast masks bit 2 of Move instead. A controlled side-only result would select rest in the ROM and falling in C#. No matching ordinary stage frame was established.
- During drive the ROM still performs the obstacle test before overriding the chosen state on loss of support. RoadAttackerMotion.Pursue skips Obstacle if Drive already changed Step to zero. A qualifying near obstacle can therefore leave a different +$3A value on a ledge.
- The final braking tick can leave the speed opposite the facing. The ROM driverless cap tests magnitude and chooses sign from the actual speed. The C# moving branches compare Horizontal times a facing sign. A paired reproduction of that combination remains open.
- RoadAttacker.OnDeath calls VehicleRetired for a carrier-owned car after fifteen destruction updates. The native $81:DA7A gate additionally requires a nonzero cause copied from +$31 before the transition. In particular, a stopped timeout with +$31 zero can finish all bursts without increasing +$0E. No trace here establishes how often this occurs.
- The new weapon trials run $81:D541 on a supplied carrier link, including actual shell and clamp allocation. At the first lowering step the ordinary pellet at $1228 overlaps through center distances 28 by 16, including the negative corner. One pixel beyond either limit misses. This places the player to launch directly at the measured receiver. It does not establish a route from the road surface, full input timing, companion updates or interference from other weapon targets.
- With five HP the first pellet writes $84 at +$27 and sets +$31 to one. The timer becomes four, phase $0A saves the post-motion phase, and the pellet enters state eight. At the lowering and launch handovers the saved phase and tick pairs are ($0E,0) and ($02,34). After recovery a remaining delivery uses the next sample against a newly supplied carrier position. Replacing the previous impact with a fresh pellet in the next visit is a separate control. With three initial HP this refreshes the timer and keeps the saved phase. With two it immediately restores that phase and clears the timer.
- RoadAttacker.UpdateCar calls CheckChassisWeapons during delivery. RoadAttackerMotion.Hit itself rejects stun in phases 12 and 14. An isolated .NET 9 call at b92b4c05 with remaining HP four leaves each of those phases in place with hurt zero. Phase two instead saves two and selects ten with hurt four, matching the last launch sample. With phase ten, previousPhase twelve and hurt three, Hit(0) leaves ten and three. The probe used RuntimeHelpers.GetUninitializedObject, set the specified fields, invoked Hit by reflection and verified source checksums against the matching portable symbols. It bypassed construction and managed collision admission. The CPU tests run independently of that build.
- The shell call at $81:DD06 includes the two delivery phases. RoadAttacker.HasSolidDeck explicitly covers only rolling, stopped and early destruction, and UpdateCar returns early during delivery. This difference in control flow does not prove a player can physically reach the lowered shell branch in normal play.
- The row above assumes the common initializer and standard DBR $86. The review stops at the collision and state response, without modeling all weapon creation, immunity, slot contention, alternate revisions or controller replays.
- A timing comparison must distinguish carrier action-six updates from rendered frames. Steering expiry leaves the delivery countdown untouched. Shell contact follows the copied new state, while its animation and box selection use the previous shell state.
- The turn case ends at $81:D804 without the low-HP transition call used after falling, driving and waiting. With phase 2, substate 6 already entered, timer two, raw HP zero and no retirement, the ROM takes two more turn updates, then changes phase on the next drive. RoadAttackerMotion.Advance checks HP after all Pursue cases and would leave phase 2 on the first of those updates. This is a constructed state comparison, not an observed playthrough.
- A comparable save-state test exists for the stopped reciprocal pair at $0EE8 and $0F28. RoadAttacker.Import.cs verifies both links and the stopped geometry before adopting those slots. That check does not exercise an earlier free slot during initialization.
- In test_x1_road_readers the ordinary pass makes the first two vehicle requests at visits 489 and 732 into $0EA8. The vehicle executes in that same sweep and creates $12 at $0EE8 and $1B at $0F28. At 622 the first vehicle has X 7243 and the player has X 7628. The linked distance exit at $81:D5B8 leaves carrier +$0E at zero. At 979 a second chassis is present, so the third request takes $0F28 with its companions in $0F68 and $0FA8. No second completion or forced handoff is assumed.
- Copies just before the first delivery vary 0–3 empty headers and 0–3 simulated peer vehicles. Only the real requester and its newly reserved chassis execute. The carrier resets the drop timer to 240 in every case. One vacancy gives a provisional chassis then cancellation at $81:D660, two create and roll back a shell at $81:D6B4. Three with zero or one peer let the chassis keep both companions. Two peers suppress the request at $88:951D. Three allow the provisional claim but the chassis rejects it at $81:D61C. The latter is an injected edge case.
- The examined RoadAttackerCarrier preflights at least three free slots and fewer than two peers. Its RoadAttacker.InitializeOriginalControl also requires two companion slots for delivery. A transient native reservation in an artificial rejected case is not proof that an extra managed vehicle survives or the visible scene differs.
