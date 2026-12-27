# X2 — Tiranos patrol, timed spawns and projectile ownership

The USA X2 enemy dispatch for $3F reaches $03:C796. Among 1,427 seven-byte records in the 13 event streams indexed by $29:D3D1, type 3 and ID $3F occur 13 times in stage $08 ($29:F0EF through $29:F3AD) and four times in $0B ($29:FAC1 through $29:FCEB). Parameters are $00 or $40, with respective counts 9 and 4 in $08, then 2 and 2 in $0B. A separate projectile-pool actor $2C can allocate a body with the same ID via $29:CF64 and seed a 378-tick counter. Ordinary dispatch scans shots before bodies and effects afterward. A successful shot links to the owner's slot and may independently allocate effect $22. A surviving shot moves 59 times including initialization. XSharp models that lifetime and the eight projectile slots when native limits are enabled. It still counts shot references on the individual owner, so reuse of a body slot can diverge. The optional effect at $03:CA4B remains separate work. The original also clears fractional X on several word-sized substate writes. The dispatch and data analysis is static. The scheduled death section also uses the existing Gator Capsule trace. The shot contributes only one pixel per axis to the inclusive contact test at $08:D865. Its descriptor bytes at +7 and +8 both read four, but the overlap code uses +2 and +3. The managed eight-by-eight box therefore merits a separate boundary test.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Producer $2C direct page | +$01 | 1 | Outer state byte, zero then two. | `29:CED2`, `29:CF0C` |
| Producer $2C direct page | +$02 | 1 | Phase, zero then two. | `29:CF10`, `29:CF13`, `29:CF49` |
| Producer $2C direct page | +$35 | 1 | First wait counts from 50 unless cut short. Second wait counts from 15. | `29:CF0A`, `29:CF41`, `29:CF47`, `29:CF4E` |
| Producer table, ordinary DBR $06 | $E1FE | 16 | Four rows of four bytes for selectors 0 through 3. Row IDs are $09, $3F, $19 and $58. Only the ID and one of the following two bytes are used here. The final byte has no demonstrated use in this routine. | `29:CF56`, `29:CF78`, `29:CF7C`, `29:CF8A` |
| Tiranos body direct page, $40-byte slot | +$00 | 1 | Nonzero active flag. The allocator tests it together with +$01 as a word. | `29:CF79`, `00:D1C9` |
| Tiranos body direct page, $40-byte slot | +$01 | 1 | Outer byte offset. Placement 0, active 2, death 4, passive 6. | `03:C796`, `03:C7B1`, `03:C829`, `03:C84B`, `03:C88F` |
| Tiranos body direct page, $40-byte slot | +$02 | 1 | Placement 0 or 2. Active 0 patrol, 2 turn, 4 stopped. | `03:C7A4`, `03:C7B5`, `03:C85F`, `03:C8BB`, `03:C8E5`, `03:CAA2` |
| Tiranos body direct page, $40-byte slot | +$03 | 1 | Stopped byte offsets 0 freeze, 2 watch, 4 face, 6 salvo, 8 resume, 10 drop. | `03:C91F`, `03:C932`, `03:C952`, `03:C982`, `03:C99C`, `03:C9B8` |
| Tiranos body direct page, $40-byte slot | +$04 | 1 | Low fractional X byte. A two-byte clear or store starting at +$03 resets it. At patrol speed 1.5 this can discard half a pixel. | `03:C8BD`, `03:C982`, `03:C99C` |
| Tiranos body direct page, $40-byte slot | +$05 | 2 | Integer X word copied by the producer and used for range tests. | `29:CF94`, `03:C8AB`, `03:C962` |
| Tiranos body direct page, $40-byte slot | +$08 | 2 | Integer Y word. Stopped firing needs a distance strictly below 22. | `29:CF99`, `03:C98A` |
| Tiranos body direct page, $40-byte slot | +$0A | 1 | ID $3F selects the enemy dispatcher and default row. | `29:CF7F`, `00:D221`, `00:DA2A` |
| Tiranos body direct page, $40-byte slot | +$0B | 1 | Upper two bits merge into body flags. Low nibble selects a conditional transfer row. | `29:CF8D`, `03:C7BD`, `03:CAF0` |
| Tiranos body direct page, $40-byte slot | +$0F | 1 | Bit 7 gates turn completion and resumption. | `03:C8F8`, `03:C9BF`, `03:CA9C` |
| Tiranos body direct page, $40-byte slot | +$11 | 1 | Direction is bit 6. A word BIT starting at +$10 tests this via V. Bits 1 through 3 are restored from +$33. | `03:C7C1`, `03:C85D`, `03:C906`, `03:C936`, `03:CAB6` |
| Tiranos body direct page, $40-byte slot | +$12 | 1 | Submission index four. | `03:C7D1` |
| Tiranos body direct page, $40-byte slot | +$1A | 2 | Signed 8.8 X increment. $FE80 or $0180 on first landing. | `03:C823`, `03:C916`, `03:C93A`, `03:CAA8` |
| Tiranos body direct page, $40-byte slot | +$1C | 2 | Upward-positive vertical speed, subtracted from Y. | `03:C801`, `03:C805`, `03:C813`, `03:CA8F` |
| Tiranos body direct page, $40-byte slot | +$1E | 1 | Unsigned gravity step $20, one eighth pixel per tick squared. | `03:C7E8`, `00:D991` |
| Tiranos body direct page, $40-byte slot | +$20 | 2 | Descriptor at $06:D4F9 for the usual data bank. The damage rectangle is centered with half-extents 12 by 12. The terrain half-extents are 13 by 16 with an 8-pixel vertical inset for side probes. The floor probes visit the center, then the left and right edges. | `03:C7DA` |
| Tiranos body direct page, $40-byte slot | +$26 | 1 | Contact damage two. | `03:C7C9` |
| Tiranos body direct page, $40-byte slot | +$27 | 1 | Health starts at ten. Both damage tails mask out bit seven. Row 1 of $06:F40A gives 3, 5, 8 and 5 damage for ordinary, semi-charged, charged and dash buster shots respectively. | `03:C7C5`, `03:C843`, `03:C887` |
| Tiranos body direct page, $40-byte slot | +$28 | 1 | Default three overridden to one at placement. | `00:DA28`, `03:C7CD` |
| Tiranos body direct page, $40-byte slot | +$29 | 1 | Signed forward displacement of eight in patrol and six while stopped. | `03:C8CB`, `03:C9A8` |
| Tiranos body direct page, $40-byte slot | +$2A | 1 | Signed probe displacement below body center, 24. | `03:C8CF`, `03:C9AC` |
| Tiranos body direct page, $40-byte slot | +$2B | 1 | Terrain output. Bits zero and one signal side contact, bit two signals ground. | `03:C80D`, `03:C8DD`, `03:CA89` |
| Tiranos body direct page, $40-byte slot | +$2F | 1 | Set to $FF on entry, then cleared on first landing. | `03:C7F2`, `03:C82D` |
| Tiranos body direct page, $40-byte slot | +$31 | 2 | Mode-gated countdown. The separate producer seeds $017A. This is not initialized by the Tiranos default path or modeled by TiranosMotion. | `29:CF9F`, `03:C86D` |
| Tiranos body direct page, $40-byte slot | +$33 | 1 | Saved +$11 mask $0E. | `03:C7BB`, `03:C7F4`, `03:C85B`, `03:CAD2` |
| Tiranos body direct page, $40-byte slot | +$34 | 1 | Saved flags at the stop, used to recover direction. | `03:C936`, `03:C96F`, `03:CAB4` |
| Tiranos body direct page, $40-byte slot | +$38 | 2 | Saved patrol speed, low then high byte. | `03:C93A`, `03:C93E`, `03:CAA6`, `03:CAAA` |
| Tiranos body direct page, $40-byte slot | +$3B | 3 | Optional long source pointer assembled as $05:C1A0 before indexing. The source offset is 32 times the parameter's low nibble. | `03:CAE0`, `03:CAE6`, `03:CB0B` |
| Game globals | $1F72 | 1 | The normal byte path stages on nonzero at placement. In active state positive values decrement the timer, negative values bypass the timer and select death. See the width caveat for a near transition. | `03:C7DE`, `03:C864`, `03:C869`, `03:C86D`, `2A:D124`, `2A:DCB4` |
| Game globals | $09DD | 2 | Player integer X. The separate producer compares only its low byte. | `29:CF82`, `03:C8A7`, `03:C95E` |
| Game globals | $09E0 | 2 | Player integer Y. | `03:C986` |
| Body or shot direct page | +$04 | 3 | Subpixel X followed by the integer word. Addition first updates the low word then propagates the sign and carry. | `00:D9B2`, `00:D9B6`, `00:D9C3` |
| Body or shot direct page | +$07 | 3 | Subpixel Y followed by integer Y. Gravity changes the velocity before the subtraction. | `00:D9C8`, `00:D9CC`, `00:D9DF` |
| Body or shot direct page | +$0E | 1 | An accepted submission stores $81. The walker removes bit seven on the subsequent pass. Rejection clears the byte. | `00:D21F`, `00:D1B8`, `00:D87B`, `00:D882` |
| Body direct page | +$0C | 2 | Optional word link. On release a nonzero value identifies a byte in bank $7E to clear. | `00:DB4F`, `00:DB58` |
| Tiranos body direct page, $40-byte slot | +$36 | 1 | Volley substate, zero for initialization and two for the repeated terminal test. | `03:C997`, `03:C9D8`, `03:C9E3` |
| Tiranos body direct page, $40-byte slot | +$37 | 1 | Eligible opportunities remaining, starts at four. Three attempts are followed by the transition back to watch. | `03:C997`, `03:C9E7`, `03:C9FF` |
| Tiranos body direct page, $40-byte slot | +$3A | 1 | Live projectile count. The body increments only when primary allocation succeeds. Retirement decrements through a slot pointer after checking activity and ID. | `03:C7D3`, `03:C9F6`, `03:CA2A`, `03:E299` |
| Projectile $1C direct page, $40-byte slot | +$01 | 1 | Lifecycle state zero initializes then falls through into state two. | `03:E220`, `03:E22C` |
| Projectile $1C direct page, $40-byte slot | +$05 | 2 | Body integer X on successful allocation. TiranosProjectile.Initialize keeps the old projectile slot fractions on both axes. | `03:CA30`, `00:D816` |
| Projectile $1C direct page, $40-byte slot | +$08 | 2 | Integer Y at launch is owner Y plus two. No fractional overwrite appears in this spawn path. | `03:CA38`, `00:D825` |
| Projectile $1C direct page, $40-byte slot | +$0A | 1 | Projectile pool ID $1C, distinct from effect and enemy IDs. | `03:CA1F`, `00:D1BA` |
| Projectile $1C direct page, $40-byte slot | +$0B | 1 | Subtype byte initialized to zero for the single visible entry at $03:E21E. | `03:CA22`, `03:E216` |
| Projectile $1C direct page, $40-byte slot | +$11 | 1 | Snapshot of the owner's facing. Initial setup changes only bits one through three. | `03:CA27`, `03:E23A`, `03:E258` |
| Projectile $1C direct page, $40-byte slot | +$12 | 1 | Submission index six. | `03:E23E`, `00:D886` |
| Projectile $1C direct page, $40-byte slot | +$1A | 2 | Signed horizontal velocity, $FD00 or $0300. No later retargeting appears in flight. | `03:E25F`, `00:D9B4` |
| Projectile $1C direct page, $40-byte slot | +$1C | 2 | Vertical velocity fixed to zero. | `03:E261`, `00:D9CA` |
| Projectile $1C direct page, $40-byte slot | +$20 | 2 | Bank-relative word $E122. Overlap extents in the normal data bank are one in both axes. | `03:E253`, `08:D866`, `08:D89E` |
| Projectile $1C direct page, $40-byte slot | +$26 | 1 | Contact strength two. | `03:E246` |
| Projectile $1C direct page, $40-byte slot | +$27 | 1 | Health two on initialization. | `03:E248`, `08:D754` |
| Projectile $1C direct page, $40-byte slot | +$37 | 2 | Original body direct-page address. There is no generation token. Managed Tiranos tracks object references instead. | `03:CA3C`, `03:E28B`, `03:E28D`, `03:E292` |
| Projectile $1C direct page, $40-byte slot | +$39 | 1 | Starts at 42, reaches zero for movement 43, then repeatedly underflows to $FF. | `03:E271`, `03:E2A7`, `03:E2AB`, `03:E2BF` |
| Projectile $1C direct page, $40-byte slot | +$3A | 1 | Shot tail timer, separate from the body count at the same offset. Sixteen decrements from movement 44 through 59. | `03:E275`, `03:E2AD`, `03:E2AF` |
| Effect $22 direct page, $20-byte slot | +$01 | 1 | Zero triggers one-time setup. Later dispatches continue until the terminal status bit is set. | `01:EF77`, `01:EF7B` |
| Effect $22 direct page, $20-byte slot | +$05 | 2 | Integer X shifted by 24 along body direction. | `03:CA6A`, `00:D837` |
| Effect $22 direct page, $20-byte slot | +$08 | 2 | Integer Y matches the body, distinct from shot Y plus two. | `03:CA6F`, `00:D846` |
| Effect $22 direct page, $20-byte slot | +$0A | 1 | ID $22 in the effect pool. | `03:CA52`, `00:D018` |
| Effect $22 direct page, $20-byte slot | +$0B | 1 | Zero selects the initial sequence. | `03:CA55`, `01:EF87` |
| Effect $22 direct page, $20-byte slot | +$0F | 1 | Bit seven triggers independent effect release. | `01:EF91`, `01:EF93` |
| Game globals | $09CC | 1 | Scheduler counter whose low bit gates the projectile tail's submission. | `00:CE8C`, `03:E2B5` |
| Game globals | $1E5D | 2 | Integer camera left for all three comparisons. | `00:D818`, `00:D85E`, `00:D839` |
| Game globals | $1E60 | 2 | Integer camera top for all three comparisons. | `00:D827`, `00:D86D`, `00:D848` |
| Paired collision descriptors in ordinary data bank $06 | +$02 | 1 | Horizontal extent summed across both actors. The value for shot $1C is one. | `08:D8A5`, `08:D8A9` |
| Paired collision descriptors in ordinary data bank $06 | +$03 | 1 | Vertical extent summed across both actors. The value for shot $1C is one. | `08:D8B0`, `08:D8B4` |
| Paired collision descriptors in ordinary data bank $06 | +$00 | 1 | Signed X center adjustment, mirrored with facing. Zero for the Tiranos shot. | `08:D8BD`, `08:D8D7` |
| Paired collision descriptors in ordinary data bank $06 | +$01 | 1 | Signed Y center adjustment. Zero for the Tiranos shot. | `08:D913`, `08:D925` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FC0C` | `95 FD` | `00` | `00:FD95` | `00:D225` | Tiranos body $3F at byte offset 7E hex, one word in the program bank. |
| `00:FA6F` | `24 FB` | `00` | `00:FB24` | `00:D1BE` | Projectile pool at byte offset 38 hex, one word in the program bank. |
| `00:FA8F` | `74 FB` | `00` | `00:FB74` | `00:D1BE` | Projectile pool at byte offset 58 hex, one word in the program bank. |
| `00:F697` | `81 F7` | `00` | `00:F781` | `00:D01C` | Optional effect $22 at byte offset 44 hex, one word in the program bank. |
| `29:CED8` | `DC CE` | `29` | `29:CEDC` | `29:CED4` | Producer state at byte offset 00 hex, one word in the program bank. |
| `29:CEDA` | `13 CF` | `29` | `29:CF13` | `29:CED4` | Producer state at byte offset 02 hex, one word in the program bank. |
| `29:CF21` | `25 CF` | `29` | `29:CF25` | `29:CF15` | Producer phase at byte offset 00 hex, one word in the program bank. |
| `29:CF23` | `4E CF` | `29` | `29:CF4E` | `29:CF15` | Producer phase at byte offset 02 hex, one word in the program bank. |
| `00:CED5` | `5A D1` | `00` | `00:D15A` | `00:CED4` | Ordinary projectile pass. |
| `00:CEEF` | `C1 D1` | `00` | `00:D1C1` | `00:CEEE` | Ordinary body pass. |
| `00:CF3A` | `08 D0` | `00` | `00:D008` | `00:CF39` | Ordinary effect pass. |
| `00:FD96` | `96 C7 03` | encoded | `03:C796` | `00:FD95` | Tiranos controller. |
| `00:FB25` | `16 E2 03` | encoded | `03:E216` | `00:FB24` | Tiranos projectile controller. |
| `00:FB75` | `D2 CE 29` | encoded | `29:CED2` | `00:FB74` | Separate producer controller. |
| `00:F782` | `77 EF 01` | encoded | `01:EF77` | `00:F781` | Optional effect controller. |
| `01:EF96` | `5C DB 00` | encoded | `00:DB5C` | `01:EF95` | Release a short record. |
| `29:CF59` | `64 CF` | `29` | `29:CF64` | `29:CF58` | Selection and allocation attempt. |
| `29:CF6D` | `E5 DA 00` | encoded | `00:DAE5` | `29:CF6C` | Scan the body pool. |
| `29:CF60` | `67 DB 00` | encoded | `00:DB67` | `29:CF5F` | Release the producer. |
| `03:C79C` | `A4 C7` | `03` | `03:C7A4` | `03:C798` | Tiranos outer state at byte offset 00 hex, one word in the program bank. |
| `03:C79E` | `5B C8` | `03` | `03:C85B` | `03:C798` | Tiranos outer state at byte offset 02 hex, one word in the program bank. |
| `03:C7A0` | `C3 CA` | `03` | `03:CAC3` | `03:C798` | Tiranos outer state at byte offset 04 hex, one word in the program bank. |
| `03:C7A2` | `D2 CA` | `03` | `03:CAD2` | `03:C798` | Tiranos outer state at byte offset 06 hex, one word in the program bank. |
| `03:C7A9` | `AD C7` | `03` | `03:C7AD` | `03:C7A6` | Placement phase at byte offset 00 hex, one word in the program bank. |
| `03:C7AB` | `F4 C7` | `03` | `03:C7F4` | `03:C7A6` | Placement phase at byte offset 02 hex, one word in the program bank. |
| `03:C89B` | `A1 C8` | `03` | `03:C8A1` | `03:C861` | Active phase at byte offset 00 hex, one word in the program bank. |
| `03:C89D` | `F8 C8` | `03` | `03:C8F8` | `03:C861` | Active phase at byte offset 02 hex, one word in the program bank. |
| `03:C89F` | `1F C9` | `03` | `03:C91F` | `03:C861` | Active phase at byte offset 04 hex, one word in the program bank. |
| `03:C924` | `30 C9` | `03` | `03:C930` | `03:C921` | Stopped phase at byte offset 00 hex, one word in the program bank. |
| `03:C926` | `4A C9` | `03` | `03:C94A` | `03:C921` | Stopped phase at byte offset 02 hex, one word in the program bank. |
| `03:C928` | `BF C9` | `03` | `03:C9BF` | `03:C921` | Stopped phase at byte offset 04 hex, one word in the program bank. |
| `03:C92A` | `D8 C9` | `03` | `03:C9D8` | `03:C921` | Stopped phase at byte offset 06 hex, one word in the program bank. |
| `03:C92C` | `9C CA` | `03` | `03:CA9C` | `03:C921` | Stopped phase at byte offset 08 hex, one word in the program bank. |
| `03:C92E` | `81 CA` | `03` | `03:CA81` | `03:C921` | Stopped phase at byte offset 0A hex, one word in the program bank. |
| `03:C7AE` | `22 DA 00` | encoded | `00:DA22` | `03:C7AD` | Common body defaults. |
| `03:C7E4` | `DB CA` | `03` | `03:CADB` | `03:C7E3` | Conditional staging when $1F72 is nonzero. |
| `03:C7F9` | `8D D9 00` | encoded | `00:D98D` | `03:C7F8` | Gravity integration on entry. |
| `03:C80A` | `5E CD 08` | encoded | `08:CD5E` | `03:C809` | Terrain solver after falling. |
| `03:C830` | `13 D8 00` | encoded | `00:D813` | `03:C82F` | Wide camera test. |
| `03:C836` | `52 D7 08` | encoded | `08:D752` | `03:C835` | Placement contact. |
| `03:C83A` | `9A D7 08` | encoded | `08:D79A` | `03:C839` | Attack response while entering. |
| `03:C84F` | `4B DB 00` | encoded | `00:DB4B` | `03:C84E` | Release a culled body. |
| `03:C8A2` | `AF D9 00` | encoded | `00:D9AF` | `03:C8A1` | Constant velocity integration. |
| `03:C8D2` | `5C CB 08` | encoded | `08:CB5C` | `03:C8D1` | Patrol material test. |
| `03:C8DA` | `5E CD 08` | encoded | `08:CD5E` | `03:C8D9` | Terrain solver after a nonempty probe. |
| `03:C8F4` | `73 C6 08` | encoded | `08:C673` | `03:C8F3` | Update that restores caller widths. |
| `03:C94B` | `25 F6 08` | encoded | `08:F625` | `03:C94A` | Direction test before stopped range. |
| `03:C9AF` | `5C CB 08` | encoded | `08:CB5C` | `03:C9AE` | Stopped material test. |
| `03:CA82` | `8D D9 00` | encoded | `00:D98D` | `03:CA81` | Gravity on the drop path. |
| `03:CAC4` | `F0 E0 08` | encoded | `08:E0F0` | `03:CAC3` | Death helper. |
| `03:CACA` | `F5 DF 08` | encoded | `08:DFF5` | `03:CAC9` | Secondary death helper with argument three. |
| `03:CACE` | `4B DB 00` | encoded | `00:DB4B` | `03:CACD` | Release after death. |
| `03:C9DD` | `E1 C9` | `03` | `03:C9E1` | `03:C9DA` | Firing phase at byte offset 00 hex, one word in the program bank. |
| `03:C9DF` | `EF C9` | `03` | `03:C9EF` | `03:C9DA` | Firing phase at byte offset 02 hex, one word in the program bank. |
| `03:E21E` | `20 E2` | `03` | `03:E220` | `03:E21B` | Projectile $1C subtype at byte offset 00 hex, one word in the program bank. |
| `03:E226` | `2A E2` | `03` | `03:E22A` | `03:E222` | Projectile $1C lifecycle at byte offset 00 hex, one word in the program bank. |
| `03:E228` | `77 E2` | `03` | `03:E277` | `03:E222` | Projectile $1C lifecycle at byte offset 02 hex, one word in the program bank. |
| `03:C9F4` | `7C CA` | `03` | `03:CA7C` | `03:C9F3` | Common update while awaiting a terminal flag. |
| `03:C9FD` | `7C CA` | `03` | `03:CA7C` | `03:C9FC` | Common update on a full owner count. |
| `03:CA15` | `1C DB 00` | encoded | `00:DB1C` | `03:CA14` | First-free $40-byte projectile record. |
| `03:CA48` | `97 DA 00` | encoded | `00:DA97` | `03:CA47` | Independent first-free $20-byte effect record. |
| `03:CA77` | `5E CD 08` | encoded | `08:CD5E` | `03:CA76` | Successful launch terrain refresh for the body. |
| `03:E278` | `AF D9 00` | encoded | `00:D9AF` | `03:E277` | Flight integrator without gravity. |
| `03:E27C` | `52 D7 08` | encoded | `08:D752` | `03:E27B` | Shared contact path before camera or expiry. |
| `03:E284` | `13 D8 00` | encoded | `00:D813` | `03:E283` | Wide lifetime camera window. |
| `03:E29F` | `67 DB 00` | encoded | `00:DB67` | `03:E29E` | Release after processing the owner link. |
| `03:E2BC` | `59 D8 00` | encoded | `00:D859` | `03:E2BB` | Submission window on visible ticks. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Paired overlap test with the player record. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CE8A

Counter advanced on the scheduler path.

```asm
; Source    M   X   Instruction       Interpretation
00:CE8A  16   8   SEP #$20          ; The preceding index mode is eight bits. This restores an eight-bit accumulator too.
00:CE8C   8   8   INC $09CC         ; The shot tail uses bit zero of this value.
```

### 00:CECA

Select the alternate projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CECA   8   8   LDA $1F26         ; Read the projectile pass flag.
00:CECD   8   8   BEQ $00:CED4
00:CECF   8   8   JSR $D17C         ; Nonzero selects a different walker.
00:CED2   8   8   BRA $00:CED7
```

### 00:CED4

The ordinary projectile pass runs before the enemy walker.

```asm
; Source    M   X   Instruction       Interpretation
00:CED4   8   8   JSR $D15A         ; Scan the pool containing both $1C shots and potential $2C producers.
00:CED7   8   8   LDX $1F28         ; A separate flag selects the next pool pass.
00:CEDA   8   8   BEQ $00:CEE1
00:CEDC   8   8   JSR $CFC3
00:CEDF   8   8   BRA $00:CEE4
```

### 00:CEE1

Branch to the ordinary enemy pass when $1F27 is zero.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE1   8   8   JSR $CFA1
00:CEE4   8   8   LDA $1F27         ; Test the body pass flag.
00:CEE7   8   8   BEQ $00:CEEE
00:CEE9   8   8   JSR $D1E3         ; Alternate pass chosen.
00:CEEC   8   8   BRA $00:CEF1
```

### 00:CEEE

Ordinary body pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEEE   8   8   JSR $D1C1         ; Includes Tiranos after the projectile pass.
```

### 00:CF2F

Later scheduler decision for effects.

```asm
; Source    M   X   Instruction       Interpretation
00:CF2F   8   8   LDX $1F29         ; Read the effect pass flag.
00:CF32   8   8   BEQ $00:CF39
00:CF34   8   8   JSR $D02D         ; Alternate effect walker.
00:CF37   8   8   BRA $00:CF3C
```

### 00:CF39

Ordinary effect pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF39   8   8   JSR $D008         ; Effect $22 can receive a first update in the same scheduler pass that allocated it.
```

### 00:D1C1

Forward body scan from $0D18 up to $10D8 exclusive, 15 slots.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18
00:D1C6  16   8   TCD               ; Transfer the slot address into direct page.
00:D1C7  16   8   SEP #$30          ; Both widths are eight for the active test.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip inactive slots.
00:D1CD   8   8   JSR $D211         ; Dispatch one actor.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance by $40 bytes.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Stay below the end address.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Capture body coordinates before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save X at +$22.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save Y at +$24.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 for the new pass.
00:D221   8   8   LDA $0A           ; Load body ID.
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Twice $3F selects the program-bank word at $00:FC0C.
```

### 00:FD95

Body veneer for ID $3F.

```asm
; Source    M   X   Instruction       Interpretation
00:FD95   8   8   JSL $03C796       ; Enter the bank $03 controller with direct page on the enemy record.
00:FD99   8   8   RTS
```

### 00:D15A

Forward shot scan from $1318 up to $1518 exclusive, eight slots.

```asm
; Source    M   X   Instruction       Interpretation
00:D15A   8   8   REP #$20
00:D15C  16   8   LDA #$1318
00:D15F  16   8   TCD               ; Install each $40-byte slot as direct page.
00:D160  16   8   SEP #$30          ; Enter the byte test with both registers narrow.
00:D162   8   8   LDA $00
00:D164   8   8   BEQ $00:D169      ; Inactive slot.
00:D166   8   8   JSR $D1AA         ; Call the common shot dispatcher.
00:D169   8   8   LDA $1F26
00:D16C   8   8   BNE $00:D197
00:D16E   8   8   REP #$21
00:D170  16   8   TDC
00:D171  16   8   ADC #$0040        ; Add the stride.
00:D174  16   8   CMP #$1518
00:D177  16   8   BCC $00:D15F      ; Continue below $1518.
00:D179  16   8   SEP #$30
00:D17B   8   8   RTS
```

### 00:D1AA

Shot dispatch, also used by the separate producer.

```asm
; Source    M   X   Instruction       Interpretation
00:D1AA   8   8   REP #$20
00:D1AC  16   8   LDA $05
00:D1AE  16   8   STA $22           ; Save previous X.
00:D1B0  16   8   LDA $08
00:D1B2  16   8   STA $24           ; Save previous Y.
00:D1B4  16   8   SEP #$20
00:D1B6   8   8   LDA #$80
00:D1B8   8   8   TRB $0E           ; Reset flag bit 7.
00:D1BA   8   8   LDA $0A           ; Read ID.
00:D1BC   8   8   ASL A
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; Double the ID for the word table. Entries $1C and $2C are distinct.
```

### 00:FB24

Child veneer for projectile $1C.

```asm
; Source    M   X   Instruction       Interpretation
00:FB24   8   8   JSL $03E216       ; Run the Tiranos shot controller.
00:FB28   8   8   RTS
```

### 00:FB74

Producer veneer for projectile $2C.

```asm
; Source    M   X   Instruction       Interpretation
00:FB74   8   8   JSL $29CED2       ; This separate controller can instantiate a Tiranos body.
00:FB78   8   8   RTS
```

### 00:D008

Forward effect scan from $1818 up to $1D18 exclusive, 40 records.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818
00:D00D  16   8   TCD               ; Install the $20-byte record as direct page.
00:D00E  16   8   SEP #$30          ; Use byte widths.
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; Skip if inactive.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E           ; Clear the per-pass bit.
00:D018   8   8   LDA $0A           ; Read effect ID.
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Twice $22 indexes the program-bank word at $00:F697.
00:D01F   8   8   REP #$21
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020
00:D025  16   8   CMP #$1D18
00:D028  16   8   BCC $00:D00D
00:D02A  16   8   SEP #$30
00:D02C   8   8   RTS
```

### 00:F781

Veneer for effect $22.

```asm
; Source    M   X   Instruction       Interpretation
00:F781   8   8   JSL $01EF77       ; Enter the separate effect lifecycle.
00:F785   8   8   RTS
```

### 01:EF77

Effect $22 initializes once and checks the pose end bit on each tick.

```asm
; Source    M   X   Instruction       Interpretation
01:EF77   8   8   LDA $01
01:EF79   8   8   BNE $01:EF8D      ; A nonzero state skips initialization.
01:EF7B   8   8   INC $01           ; Advance the effect state by one.
01:EF7D   8   8   LDA #$34
01:EF7F   8   8   TSB $11           ; Set flags $34.
01:EF81   8   8   STZ $18
01:EF83   8   8   LDA #$17
01:EF85   8   8   STA $16           ; Select group $17.
01:EF87   8   8   LDA $0B
01:EF89   8   8   JSL $08C690       ; Initialize the sequence using +$0B, zero for this spawn.
01:EF8D   8   8   JSL $08C673       ; Tick on the first update too.
01:EF91   8   8   LDA $0F
01:EF93   8   8   BPL $01:EF99      ; Continue while bit 7 is clear.
01:EF95   8   8   JML $00DB5C       ; Release the effect independently of the shot.
```

### 01:EF99

Continuing effect.

```asm
; Source    M   X   Instruction       Interpretation
01:EF99   8   8   JML $00D834       ; Use the $00:D834 window. No Tiranos owner count is involved.
```

### 29:CED2

Outer dispatch for the separate producer.

```asm
; Source    M   X   Instruction       Interpretation
29:CED2   8   8   LDX $01
29:CED4   8   8   JSR ($CED8,X)     ; Two program-bank words, byte offsets zero and two.
29:CED7   8   8   RTL
```

### 29:CF08

Tail of producer initialization.

```asm
; Source    M   X   Instruction       Interpretation
29:CF08   8   8   LDA #$32
29:CF0A   8   8   STA $35           ; Seed 50 ticks.
29:CF0C   8   8   INC $01           ; Increment twice to select the active handler.
29:CF0E   8   8   INC $01
29:CF10   8   8   STZ $02           ; Enter the first phase.
29:CF12   8   8   RTS
```

### 29:CF13

Two producer phases.

```asm
; Source    M   X   Instruction       Interpretation
29:CF13   8   8   LDX $02
29:CF15   8   8   JSR ($CF21,X)     ; The countdown path can bypass both following calls.
29:CF18   8   8   JSL $00D859       ; Ordinary draw submission.
29:CF1C   8   8   JSL $08D752       ; Contact check.
29:CF20   8   8   RTS
```

### 29:CF3C

Enter the producer's final wait.

```asm
; Source    M   X   Instruction       Interpretation
29:CF3C   8   8   JSR $CFA9
29:CF3F   8   8   BNE $29:CF45      ; Nonzero return skips the initial timer test.
29:CF41   8   8   DEC $35           ; Otherwise wait for the initial countdown.
29:CF43   8   8   BNE $29:CF4D
29:CF45   8   8   LDA #$0F
29:CF47   8   8   STA $35           ; Seed 15 ticks.
29:CF49   8   8   INC $02           ; Advance phase by two.
29:CF4B   8   8   INC $02
29:CF4D   8   8   RTS
```

### 29:CF4E

Choose one of four records after the final wait.

```asm
; Source    M   X   Instruction       Interpretation
29:CF4E   8   8   DEC $35
29:CF50   8   8   BNE $29:CF63      ; Wait until zero.
29:CF52   8   8   JSL $08CB42
29:CF56   8   8   AND #$03          ; Mask the returned value to two bits.
29:CF58   8   8   JSR $CF64         ; Attempt exactly one allocation.
29:CF5B   8   8   PLA               ; Four byte pulls discard the two nested short return addresses.
29:CF5C   8   8   PLA
29:CF5D   8   8   PLA
29:CF5E   8   8   PLA
29:CF5F   8   8   JML $00DB67       ; Tail-release the producer even on rejection.
```

### 29:CF63

Producer wait continuation.

```asm
; Source    M   X   Instruction       Interpretation
29:CF63   8   8   RTS               ; No allocation this tick.
```

### 29:CF64

The producer checks the low seven bits of player HP before allocation.

```asm
; Source    M   X   Instruction       Interpretation
29:CF64   8   8   PHA               ; Stack the selector.
29:CF65   8   8   LDA $09FF
29:CF68   8   8   AND #$7F
29:CF6A   8   8   BEQ $29:CFA5      ; A zero masked value takes the rejection path.
29:CF6C   8   8   JSL $00DAE5       ; Body allocator returns with eight-bit A and sixteen-bit indices.
```

### 29:CF70

Populate one body. Index = selector times four, with a second choice between adjacent parameter bytes.

```asm
; Source    M   X   Instruction       Interpretation
29:CF70   8  16   BNE $29:CFA5      ; Exhaustion leaves the selector on the stack.
29:CF72   8  16   LDA #$00
29:CF74   8  16   XBA               ; Clear the hidden accumulator high byte before forming Y.
29:CF75   8  16   PLA
29:CF76   8  16   ASL A
29:CF77   8  16   ASL A
29:CF78   8  16   TAY               ; Transfer the four-byte row offset into Y.
29:CF79   8  16   INC $0000,X       ; Activate the chosen body slot.
29:CF7C   8  16   LDA $E1FE,Y       ; In the usual $06 data bank, selector one reads $3F from $06:E202.
29:CF7F   8  16   STA $000A,X       ; Set the body ID.
29:CF82   8  16   LDA $09DD
29:CF85   8  16   CMP $05           ; Only low X bytes participate in this comparison.
29:CF87   8  16   BCC $29:CF8A      ; Lower player byte selects parameter $00 for Tiranos. Equality or higher selects $40.
29:CF89   8  16   INY
29:CF8A   8  16   LDA $E1FF,Y
29:CF8D   8  16   STA $000B,X       ; Write the selected parameter.
29:CF90   8  16   REP #$20
29:CF92  16  16   LDA $05
29:CF94  16  16   STA $0005,X       ; Copy the producer's integer X.
29:CF97  16  16   LDA $08
29:CF99  16  16   STA $0008,X       ; Copy integer Y.
29:CF9C  16  16   LDA #$017A
29:CF9F  16  16   STA $0031,X       ; Seed word $017A at body +$31. Consumption depends on $1F72.
29:CFA2  16  16   SEP #$30          ; Restore both byte widths.
29:CFA4   8   8   RTS
```

### 29:CFA5

Unwind a rejected producer allocation.

```asm
; Source    M   X   Instruction       Interpretation
29:CFA5   8  16   PLA               ; Discard selector. Early rejection also arrives with eight-bit indices, with identical byte decoding.
29:CFA6   8  16   SEP #$30          ; Normalize both widths.
29:CFA8   8   8   RTS
```

### 00:DAE5

Find a free $40-byte body slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30
00:DAE7  16  16   LDX #$0D18
00:DAEA  16  16   LDA $0000,X       ; Test a whole word at slot +0.
00:DAED  16  16   BEQ $00:DAFF      ; Success reaches the shared zero-result exit.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by the body stride.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; Upper bound is exclusive.
00:DAF8  16  16   BCC $00:DAEA
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Exhaustion returns one.
00:DAFE   8  16   RTL
```

### 00:DAFF

Shared successful allocator return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and eight-bit A, keeping a sixteen-bit slot address in X.
00:DB01   8  16   RTL
```

### 03:C796

Tiranos dispatch using the even byte in +$01.

```asm
; Source    M   X   Instruction       Interpretation
03:C796   8   8   LDX $01           ; The scheduler supplies eight-bit indices.
03:C798   8   8   JSR ($C79C,X)     ; Four words in bank $03 select initialization, active, death and passive paths.
03:C79B   8   8   RTL
```

### 03:C7A4

Initial placement or continued falling.

```asm
; Source    M   X   Instruction       Interpretation
03:C7A4   8   8   LDX $02
03:C7A6   8   8   JMP ($C7A9,X)     ; Two words at $03:C7A9. New bodies start with zero phase.
```

### 03:C7AD

Body initialization falls directly into the first motion update.

```asm
; Source    M   X   Instruction       Interpretation
03:C7AD   8   8   JSL $00DA22       ; Get defaults indexed by body ID minus one.
03:C7B1   8   8   STZ $01           ; Override the common state to remain in initial fall.
03:C7B3   8   8   LDA #$02
03:C7B5   8   8   STA $02           ; Advance to the continued fall handler.
03:C7B7   8   8   LDA $11
03:C7B9   8   8   AND #$0E
03:C7BB   8   8   STA $33           ; Save flag bits 1 through 3.
03:C7BD   8   8   LDA $0B
03:C7BF   8   8   AND #$C0
03:C7C1   8   8   TSB $11           ; Merge the upper two parameter bits.
03:C7C3   8   8   LDA #$0A
03:C7C5   8   8   STA $27           ; Ten HP.
03:C7C7   8   8   LDA #$02
03:C7C9   8   8   STA $26           ; Contact strength two.
03:C7CB   8   8   LDA #$01
03:C7CD   8   8   STA $28           ; Override the default response byte to one.
03:C7CF   8   8   LDA #$04
03:C7D1   8   8   STA $12           ; Submission index four.
03:C7D3   8   8   STZ $3A           ; Reset the live-shot count.
03:C7D5   8   8   REP #$20
03:C7D7  16   8   LDA #$D4F9
03:C7DA  16   8   STA $20           ; Record $D4F9, a bank-local descriptor.
03:C7DC  16   8   SEP #$20
03:C7DE   8   8   LDA $1F72
03:C7E1   8   8   BEQ $03:C7E6      ; Ordinary placements skip the conditional staging routine when the global is clear.
03:C7E3   8   8   JSR $CADB
03:C7E6   8   8   LDA #$20
03:C7E8   8   8   STA $1E           ; Gravity step is $20 in 8.8 units.
03:C7EA   8   8   LDA #$00
03:C7EC   8   8   JSL $08C690       ; Select walk.
03:C7F0   8   8   LDA #$FF
03:C7F2   8   8   STA $2F           ; Mark the initial fall with $FF.
```

### 00:DA22

Common body defaults, with ID $3F selecting row $7C bytes from $A34D.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A             ; Subtract one before doubling.
00:DA2D   8   8   ASL A
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; Group $75 at $06:A3C9 with the ordinary data bank.
00:DA32   8   8   STA $16
00:DA34   8   8   LDA $A34E,X       ; Key $76 supplies the runtime lookup index.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; The flags seeded here precede the parameter mask at $03:C7C1.
00:DA44   8   8   STZ $30
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Reset both velocities and the gravity word. There is no write to +$04 or +$31 here.
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E
00:DA4E  16   8   SEP #$20
00:DA50   8   8   RTL
```

### 03:CADB

Conditional staging controlled by $1F72 at initialization.

```asm
; Source    M   X   Instruction       Interpretation
03:CADB   8   8   REP #$20
03:CADD  16   8   LDA #$C1A0
03:CAE0  16   8   STA $3B           ; Store the low word of the source base.
03:CAE2  16   8   SEP #$20
03:CAE4   8   8   LDA #$05
03:CAE6   8   8   STA $3D           ; Store the source bank separately.
03:CAE8   8   8   REP #$30
03:CAEA  16  16   LDA #$0010
03:CAED  16  16   STA $0000         ; Sixteen word iterations.
03:CAF0  16  16   LDA $0B
03:CAF2  16  16   AND #$000F        ; The parameter low nibble chooses a 32-byte row. The 17 placements and producer row described here all select row zero.
03:CAF5  16  16   ASL A
03:CAF6  16  16   ASL A
03:CAF7  16  16   ASL A
03:CAF8  16  16   ASL A
03:CAF9  16  16   ASL A
03:CAFA  16  16   TAY               ; Y is the source offset.
03:CAFB  16  16   LDA $11
03:CAFD  16  16   LSR A
03:CAFE  16  16   AND #$0007
03:CB01  16  16   CLC
03:CB02  16  16   ADC #$0008        ; The destination group is eight plus bits 1 through 3 of +$11.
03:CB05  16  16   ASL A
03:CB06  16  16   ASL A
03:CB07  16  16   ASL A
03:CB08  16  16   ASL A
03:CB09  16  16   ASL A
03:CB0A  16  16   TAX               ; X is the byte offset for that group.
03:CB0B  16  16   LDA [$3B],Y       ; Read via the long pointer at +$3B.
03:CB0D  16  16   STA $0300,X       ; Write a word. Both indexes advance twice.
03:CB10  16  16   INX
03:CB11  16  16   INX
03:CB12  16  16   INY
03:CB13  16  16   INY
03:CB14  16  16   DEC $0000
03:CB17  16  16   BNE $03:CB0B      ; Repeat until the counter is zero.
03:CB19  16  16   SEP #$30          ; Return to byte widths.
03:CB1B   8   8   INC $00A1         ; Notify the transfer system by incrementing the pending byte.
03:CB1E   8   8   RTS
```

### 03:C7F4

Initial fall, landing, cull, contact and damage in that order.

```asm
; Source    M   X   Instruction       Interpretation
03:C7F4   8   8   LDA $33
03:C7F6   8   8   TSB $11
03:C7F8   8   8   JSL $00D98D       ; Integrate with gravity before the velocity limit.
03:C7FC   8   8   REP #$20
03:C7FE  16   8   LDA #$0800
03:C801  16   8   CMP $1C           ; Compute the flags of $0800 minus stored vertical velocity.
03:C803  16   8   BPL $03:C807
03:C805  16   8   STA $1C           ; For normal motion this caps upward speed, leaving a long downward fall uncapped.
03:C807  16   8   SEP #$20
03:C809   8   8   JSL $08CD5E       ; Resolve terrain.
03:C80D   8   8   LDA $2B
03:C80F   8   8   AND #$04
03:C811   8   8   BEQ $03:C82F      ; No ground flag leaves the placement phase unchanged.
03:C813   8   8   STZ $1C           ; Clear both vertical velocity bytes.
03:C815   8   8   STZ $1D
03:C817   8   8   REP #$20
03:C819  16   8   LDA #$FE80
03:C81C  16   8   BIT $10           ; With M16, V reflects bit 6 of +$11.
03:C81E  16   8   BVC $03:C823
03:C820  16   8   LDA #$0180
03:C823  16   8   STA $1A           ; Set horizontal velocity to minus or plus 1.5 pixels per tick.
03:C825  16   8   SEP #$20
03:C827   8   8   LDA #$02
03:C829   8   8   STA $01           ; Enter the active state.
03:C82B   8   8   STZ $02           ; Patrol starts on its next dispatch.
03:C82D   8   8   STZ $2F           ; Clear the initial fall marker.
03:C82F   8   8   JSL $00D813
03:C833   8   8   BCS $03:C84E      ; Outside the wide window, release before contact.
03:C835   8   8   JSL $08D752       ; Contact with the player or vehicle.
03:C839   8   8   JSL $08D79A       ; Check incoming attacks.
03:C83D   8   8   BEQ $03:C852      ; Zero skips the response.
03:C83F   8   8   LDA #$0E
03:C841   8   8   TRB $11           ; Temporarily clear the saved flag bits.
03:C843   8   8   LDA $27
03:C845   8   8   AND #$7F
03:C847   8   8   BNE $03:C852      ; Remaining low-seven-bit HP keeps this body alive.
03:C849   8   8   LDA #$04
03:C84B   8   8   STA $01           ; Queue death on the next dispatch.
03:C84D   8   8   RTS
```

### 03:C84E

Out-of-window release during initial fall.

```asm
; Source    M   X   Instruction       Interpretation
03:C84E   8   8   JSL $00DB4B       ; The routine clears the slot then returns with a wide index. Execution falls through.
```

### 03:C852

Placement continuation.

```asm
; Source    M   X   Instruction       Interpretation
03:C852   8   8   JSL $08C673       ; Tick the sequence. The release path can also enter with X16, without changing the call encoding.
03:C856   8   8   JSL $00D859       ; Apply the narrower submission window.
03:C85A   8   8   RTS
```

### 03:C85B

Active dispatch by +$02.

```asm
; Source    M   X   Instruction       Interpretation
03:C85B   8   8   LDA $33
03:C85D   8   8   TSB $11           ; Restore the saved bit mask.
03:C85F   8   8   LDX $02
03:C861   8   8   JSR ($C89B,X)     ; Choose patrol, turning or the stopped subtree.
```

### 03:C864

Common active tail shown for the normal M8 return. The near patrol branch can return M16.

```asm
; Source    M   X   Instruction       Interpretation
03:C864   8   8   LDA $1F72         ; Test the mode after the chosen motion phase. A wide return also reads $1F73 until width normalization.
03:C867   8   8   BEQ $03:C873      ; Zero skips the countdown.
03:C869   8   8   BMI $03:C88D      ; In byte mode a negative flag requests immediate death.
03:C86B   8   8   REP #$20
03:C86D  16   8   DEC $31           ; Decrement the word at +$31 once on the active positive-mode path. Starting from zero wraps it to $FFFF.
03:C86F  16   8   SEP #$20
03:C871   8   8   BEQ $03:C88D      ; Trigger death at zero before checking the camera.
03:C873   8   8   JSL $00D813       ; The camera routine restores M8.
03:C877   8   8   BCS $03:C892      ; Cull before testing contact.
03:C879   8   8   JSL $08D752       ; Contact check.
03:C87D   8   8   JSL $08D79A       ; Incoming attack check.
03:C881   8   8   BEQ $03:C896      ; Skip reaction on zero.
03:C883   8   8   LDA #$0E
03:C885   8   8   TRB $11           ; Clear the transient mask.
03:C887   8   8   LDA $27
03:C889   8   8   AND #$7F
03:C88B   8   8   BNE $03:C896      ; Keep living on any nonzero low-seven-bit health.
03:C88D   8   8   LDA #$04
03:C88F   8   8   STA $01           ; Select state four without running it here.
03:C891   8   8   RTS
```

### 03:C892

Out-of-window active body.

```asm
; Source    M   X   Instruction       Interpretation
03:C892   8   8   JSL $00DB4B       ; Release and continue into the submission check.
```

### 03:C896

Active submission.

```asm
; Source    M   X   Instruction       Interpretation
03:C896   8   8   JSL $00D859       ; Ordinary continuation has X8. The preceding release may supply X16 and is already outside the narrower window.
03:C89A   8   8   RTS
```

### 03:C8A1

Patrol moves before checking horizontal separation.

```asm
; Source    M   X   Instruction       Interpretation
03:C8A1   8   8   JSL $00D9AF       ; Integrate stored velocity without gravity.
03:C8A5   8   8   REP #$20
03:C8A7  16   8   LDA $09DD
03:C8AA  16   8   SEC
03:C8AB  16   8   SBC $05           ; Subtract the integer body coordinate from player X.
03:C8AD  16   8   BPL $03:C8B3      ; Negate a negative delta.
03:C8AF  16   8   EOR #$FFFF
03:C8B2  16   8   INC A
03:C8B3  16   8   CMP #$0040
03:C8B6  16   8   BPL $03:C8C1      ; For ordinary stage coordinates, distances of 64 or more reach the terrain probe.
03:C8B8  16   8   LDA #$0004
03:C8BB  16   8   STA $02           ; Store the word $0004 across +$02 and +$03.
03:C8BD  16   8   STZ $03           ; M16 also clears the subpixel byte at +$04. The Y fraction is preserved.
03:C8BF  16   8   BRA $03:C8F3      ; Skip terrain on this branch. The accumulator remains wide for the common tick.
```

### 03:C8C1

Patrol checks support before terrain resolution. In Gator Capsule the body moving left at Y=735 reaches X=1067.5 with its leading probe inside the solid tile at X=1040 through 1055. $08:CF7D moves the probe to 1056, leaving the body at X=1069.5 for its turn.

```asm
; Source    M   X   Instruction       Interpretation
03:C8C1  16   8   SEP #$20          ; Restore byte accumulator.
03:C8C3   8   8   LDA #$F8
03:C8C5   8   8   BIT $11
03:C8C7   8   8   BVC $03:C8CB      ; Direction chooses minus eight or plus eight.
03:C8C9   8   8   LDA #$08
03:C8CB   8   8   STA $29           ; Store signed horizontal offset.
03:C8CD   8   8   LDA #$18
03:C8CF   8   8   STA $2A           ; Probe 24 pixels below.
03:C8D1   8   8   JSL $08CB5C       ; Read a material byte from the map.
03:C8D5   8   8   CMP #$00
03:C8D7   8   8   BEQ $03:C8E3      ; Exactly zero forces a turn before the terrain call.
03:C8D9   8   8   JSL $08CD5E       ; Nonzero material permits the full terrain solver.
03:C8DD   8   8   LDA $2B
03:C8DF   8   8   AND #$03
03:C8E1   8   8   BEQ $03:C8F3      ; Continue if neither side flag is set.
03:C8E3   8   8   LDA #$02
03:C8E5   8   8   STA $02           ; Select turn.
03:C8E7   8   8   STZ $03
03:C8E9   8   8   LDA #$01
03:C8EB   8   8   JSL $08C690       ; Start turn sequence one.
03:C8EF   8   8   STZ $1C           ; Clear the stored vertical word as two bytes.
03:C8F1   8   8   STZ $1D
```

### 03:C8F3

Common patrol tick, also entered with M16 for the near case.

```asm
; Source    M   X   Instruction       Interpretation
03:C8F3   8   8   JSL $08C673       ; The tick saves and restores processor status, so it preserves the incoming width.
03:C8F7   8   8   RTS
```

### 03:C8F8

Patrol turn waits for bit 7 of the sequence status.

```asm
; Source    M   X   Instruction       Interpretation
03:C8F8   8   8   BIT $0F
03:C8FA   8   8   BPL $03:C91A      ; Nonterminal turn keeps ticking.
03:C8FC   8   8   LDA #$00
03:C8FE   8   8   STA $02           ; Return to patrol.
03:C900   8   8   STZ $03
03:C902   8   8   LDA $11
03:C904   8   8   EOR #$40
03:C906   8   8   STA $11           ; Toggle direction bit 6.
03:C908   8   8   LDA #$00
03:C90A   8   8   JSL $08C690       ; Restart walk.
03:C90E   8   8   REP #$20
03:C910  16   8   LDA $1A
03:C912  16   8   EOR #$FFFF
03:C915  16   8   INC A
03:C916  16   8   STA $1A           ; Negate the full horizontal velocity.
03:C918  16   8   SEP #$20
03:C91A   8   8   JSL $08C673       ; Tick even on transition.
03:C91E   8   8   RTS
```

### 03:C91F

Stopped subtree dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:C91F   8   8   LDX $03
03:C921   8   8   JMP ($C924,X)     ; Six word targets indexed by +$03, offsets zero to ten by twos.
```

### 03:C930

Freeze motion and immediately check facing on the first stopped tick.

```asm
; Source    M   X   Instruction       Interpretation
03:C930   8   8   LDA #$02
03:C932   8   8   STA $03           ; Select watch.
03:C934   8   8   LDA $11
03:C936   8   8   STA $34           ; Save old flags for direction restoration.
03:C938   8   8   LDA $1A
03:C93A   8   8   STA $38           ; Save both velocity bytes before clearing them.
03:C93C   8   8   LDA $1B
03:C93E   8   8   STA $39
03:C940   8   8   STZ $1A           ; Stop horizontal movement.
03:C942   8   8   STZ $1B
03:C944   8   8   LDA #$05
03:C946   8   8   JSL $08C690       ; Select standing sequence five.
03:C94A   8   8   JSL $08F625       ; Determine whether the player lies on the facing side.
03:C94E   8   8   BCS $03:C95C      ; Carry set permits the distance test. Equality belongs to the left side.
03:C950   8   8   LDA #$04
03:C952   8   8   STA $03           ; Otherwise face the player before evaluating range.
03:C954   8   8   LDA #$01
03:C956   8   8   JSL $08C690       ; Start turn.
03:C95A   8   8   BRA $03:C99E      ; Support is still checked on this tick.
```

### 03:C95C

A player beyond the horizontal window initiates resumption.

```asm
; Source    M   X   Instruction       Interpretation
03:C95C   8   8   REP #$20
03:C95E  16   8   LDA $09DD
03:C961  16   8   SEC
03:C962  16   8   SBC $05           ; Signed integer X delta.
03:C964  16   8   BPL $03:C96A
03:C966  16   8   EOR #$FFFF
03:C969  16   8   INC A
03:C96A  16   8   CMP #$0040
03:C96D  16   8   BMI $03:C986      ; Inside 64 pixels, test Y.
03:C96F  16   8   LDA $34
03:C971  16   8   EOR $11
03:C973  16   8   AND #$0040        ; Compare only saved and current direction bits.
03:C976  16   8   BEQ $03:C97F      ; Skip the turn sequence if they agree.
03:C978  16   8   LDA #$0001
03:C97B  16   8   JSL $08C690       ; Start turn if required.
03:C97F  16   8   LDA #$0008
03:C982  16   8   STA $03           ; Write state eight as a word, also resetting the X fraction.
03:C984  16   8   BRA $03:C99E      ; Continue to the final support check.
```

### 03:C986

A vertically aligned target can arm the salvo.

```asm
; Source    M   X   Instruction       Interpretation
03:C986  16   8   LDA $09E0
03:C989  16   8   SEC
03:C98A  16   8   SBC $08           ; Integer player Y minus body Y.
03:C98C  16   8   BPL $03:C992
03:C98E  16   8   EOR #$FFFF
03:C991  16   8   INC A
03:C992  16   8   CMP #$0016
03:C995  16   8   BPL $03:C99E      ; For ordinary coordinates, 22 or more pixels leaves watch unchanged.
03:C997  16   8   STZ $36           ; Clear both +$36 and +$37 before a new cycle.
03:C999  16   8   LDA #$0006
03:C99C  16   8   STA $03           ; Set state six and clear the X fraction with the high byte.
```

### 03:C99E

The stopped support result overrides earlier decisions.

```asm
; Source    M   X   Instruction       Interpretation
03:C99E  16   8   SEP #$20          ; Normalize M8 here, including branches already in byte mode.
03:C9A0   8   8   LDA #$06
03:C9A2   8   8   BIT $11
03:C9A4   8   8   BVS $03:C9A8      ; Direction selects plus or minus six.
03:C9A6   8   8   LDA #$FA
03:C9A8   8   8   STA $29
03:C9AA   8   8   LDA #$18
03:C9AC   8   8   STA $2A           ; Probe 24 pixels below.
03:C9AE   8   8   JSL $08CB5C       ; The same point lookup runs without full terrain resolution.
03:C9B2   8   8   CMP #$00
03:C9B4   8   8   BNE $03:C9BA      ; Keep the prior choice on nonzero material.
03:C9B6   8   8   LDA #$0A
03:C9B8   8   8   STA $03           ; Override with drop on zero, even after arming the salvo.
03:C9BA   8   8   JSL $08C673       ; Tick the current sequence.
03:C9BE   8   8   RTS
```

### 03:C9BF

Face the target without changing the saved patrol direction.

```asm
; Source    M   X   Instruction       Interpretation
03:C9BF   8   8   BIT $0F
03:C9C1   8   8   BPL $03:C9D3      ; Wait for the terminal flag.
03:C9C3   8   8   LDA #$02
03:C9C5   8   8   STA $03           ; Return to watch.
03:C9C7   8   8   LDA $11
03:C9C9   8   8   EOR #$40
03:C9CB   8   8   STA $11           ; Toggle the live direction bit.
03:C9CD   8   8   LDA #$05
03:C9CF   8   8   JSL $08C690       ; Select stand.
03:C9D3   8   8   JSL $08C673       ; Tick.
03:C9D7   8   8   RTS
```

### 03:CA81

Drop following lost support.

```asm
; Source    M   X   Instruction       Interpretation
03:CA81   8   8   JSL $00D98D       ; Integrate with gravity.
03:CA85   8   8   JSL $08CD5E       ; Resolve terrain.
03:CA89   8   8   LDA $2B
03:CA8B   8   8   AND #$04
03:CA8D   8   8   BEQ $03:CA97      ; Keep dropping until the ground bit is set.
03:CA8F   8   8   STZ $1C           ; Clear vertical speed.
03:CA91   8   8   STZ $1D
03:CA93   8   8   LDA #$08
03:CA95   8   8   STA $03           ; Landing chooses resume, not immediate patrol.
03:CA97   8   8   JSL $08C673       ; Tick.
03:CA9B   8   8   RTS
```

### 03:CA9C

Resume patrol only when the current sequence reaches its terminal flag.

```asm
; Source    M   X   Instruction       Interpretation
03:CA9C   8   8   BIT $0F
03:CA9E   8   8   BPL $03:CABE      ; Otherwise wait.
03:CAA0   8   8   LDA #$00
03:CAA2   8   8   STA $02           ; Select patrol.
03:CAA4   8   8   STZ $03
03:CAA6   8   8   LDA $38
03:CAA8   8   8   STA $1A           ; Restore the saved horizontal word in two byte stores.
03:CAAA   8   8   LDA $39
03:CAAC   8   8   STA $1B
03:CAAE   8   8   LDA #$40
03:CAB0   8   8   TRB $11           ; Clear current facing.
03:CAB2   8   8   LDA #$40
03:CAB4   8   8   AND $34
03:CAB6   8   8   TSB $11           ; Restore only the saved facing bit.
03:CAB8   8   8   LDA #$00
03:CABA   8   8   JSL $08C690       ; Start walk.
03:CABE   8   8   JSL $08C673       ; Tick.
03:CAC2   8   8   RTS
```

### 03:CAC3

The lethal hit changes the outer state to four without submitting the body. On the following visit the explosion precedes the drop roll. Row three at $06:B0AE assigns 0 through 219 to no item, 220 through 243 to small ammo and 244 through 255 to large ammo. In the Gator Capsule trace the first five Tiranos rolls select no item and the sixth selects small ammo. Its $1548 owner starts motion under $01:D3ED after $1518 was reserved by the stage scroll controller.


```asm
; Source    M   X   Instruction       Interpretation
03:CAC3   8   8   JSL $08E0F0       ; Call the common death handler.
03:CAC7   8   8   LDA #$03
03:CAC9   8   8   JSL $08DFF5       ; Draw from row three before searching for an available recovery slot.
03:CACD   8   8   JSL $00DB4B       ; Release the body. The routine leaves X16.
```

### 03:CAD1

Return from the released body.

```asm
; Source    M   X   Instruction       Interpretation
03:CAD1   8  16   RTS               ; Return to the outer short-call dispatch.
```

### 03:CAD2

Passive state at offset six.

```asm
; Source    M   X   Instruction       Interpretation
03:CAD2   8   8   LDA $33
03:CAD4   8   8   TSB $11           ; Restore the saved bits.
03:CAD6   8   8   JSL $00D859       ; Submit without updating movement or running the contact pair.
03:CADA   8   8   RTS
```

### 00:8036

Startup sets the ordinary data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Normalize register widths.
00:8038   8   8   LDA #$06          ; Push the value six.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR $06. Absolute data references below assume this ordinary context, independent of the code bank.
```

### 00:D98D

Falling motion entry for placement and drop.

```asm
; Source    M   X   Instruction       Interpretation
00:D98D   8   8   PHP
00:D98E   8   8   REP #$20
00:D990  16   8   SEC
00:D991  16   8   LDA $1E           ; Read the gravity step, masking out the following byte.
00:D993  16   8   AND #$00FF
00:D996  16   8   SBC $1C           ; Subtract the previous vertical speed then negate the result.
00:D998  16   8   EOR #$FFFF
00:D99B  16   8   INC A
00:D99C  16   8   STA $1C           ; Store old speed minus gravity.
00:D99E  16   8   BRA $00:D9B0      ; Join the common integrator with processor status saved.
```

### 00:D9AF

Constant motion entry used by patrol and projectile, with a common integration tail.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; Save caller status. The gravity path joins one byte later.
00:D9B0   8   8   REP #$21          ; Clear carry for the 16-bit addition and set M16.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Write X fraction and low integer together.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Propagate signed extension and carry into the upper X byte.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract the upward-positive speed.
00:D9CC  16   8   STA $07           ; Write fraction and integer low Y.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Commit high Y.
00:D9E1   8   8   PLP               ; Restore caller widths.
```

### 00:D9E2

Motion return.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Normal Tiranos callers have eight-bit registers.
```

### 08:F625

Facing helper uses the word at +$10 to test +$11 bit six.

```asm
; Source    M   X   Instruction       Interpretation
08:F625   8   8   PHP
08:F626   8   8   SEP #$10
08:F628   8   8   REP #$20
08:F62A  16   8   BIT $10
08:F62C  16   8   BVC $08:F637      ; Clear V denotes facing left.
08:F62E  16   8   LDA $05
08:F630  16   8   CMP $09DD         ; Compare body X with player X.
08:F633  16   8   BMI $08:F63E      ; A player strictly to the right satisfies the right-facing test.
08:F635  16   8   BRA $08:F641      ; Otherwise clear carry.
```

### 08:F637

Facing left includes equality.

```asm
; Source    M   X   Instruction       Interpretation
08:F637  16   8   LDA $05
08:F639  16   8   CMP $09DD
08:F63C  16   8   BMI $08:F641      ; A player to the right is a mismatch.
08:F63E  16   8   PLP               ; Restore caller status on a match.
```

### 08:F63F

Return matched.

```asm
; Source    M   X   Instruction       Interpretation
08:F63F   8   8   SEC               ; Carry reports the facing decision.
08:F640   8   8   RTL
```

### 08:F641

Restore status on mismatch.

```asm
; Source    M   X   Instruction       Interpretation
08:F641  16   8   PLP               ; Restore before returning the carry result.
```

### 08:F642

Return mismatched.

```asm
; Source    M   X   Instruction       Interpretation
08:F642   8   8   CLC               ; The caller selects the face-target phase.
08:F643   8   8   RTL
```

### 08:CB5C

Long-call entry for the Tiranos support probe.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5C   8   8   JSR $CB60         ; The inner routine preserves caller register widths.
08:CB5F   8   8   RTL
```

### 08:CB60

Install page-zero scratch and preserve the actor base in X.

```asm
; Source    M   X   Instruction       Interpretation
08:CB60   8   8   PHD
08:CB61   8   8   PHX
08:CB62   8   8   PHP
08:CB63   8   8   REP #$30          ; Use wide registers for the direct-page transfer.
08:CB65  16  16   TDC
08:CB66  16  16   TAX
08:CB67  16  16   LDA #$0000
08:CB6A  16  16   TCD
08:CB6B  16  16   SEP #$20          ; Return to byte arithmetic with wide indices.
08:CB6D   8  16   BRA $08:CB76      ; Enter the signed offset path.
```

### 08:CB76

Point-material lookup. Both $03:C8D5 in patrol and $03:C9B2 while stopped compare the material with zero. TiranosMotion takes the collision value directly. Its separate side and foot tests still require a solid block.

In the Gator Capsule capture, the patrol probe at Y=759 crosses the ladder top at (1072,752). The level 08 package gives material $13 on visits 567 through 576. Treating that cell as empty begins a turn at X=1094.5. The captured turn begins at 585 with X=1069.5, after the left side reaches the solid wall. The following semi-charged and dash hits occur at 588 and 589. The next enemy visit runs the drop at 590.

```asm
; Source    M   X   Instruction       Interpretation
08:CB76   8  16   STZ $01
08:CB78   8  16   LDA $29,X         ; Read signed horizontal probe offset.
08:CB7A   8  16   BPL $08:CB7E
08:CB7C   8  16   DEC $01           ; Sign extend when negative.
08:CB7E   8  16   CLC
08:CB7F   8  16   ADC $05,X         ; Add it to integer X, with the next byte taking the carry.
08:CB81   8  16   STA $00
08:CB83   8  16   LDA $06,X
08:CB85   8  16   ADC $01
08:CB87   8  16   STA $01
08:CB89   8  16   STZ $03
08:CB8B   8  16   LDA $2A,X         ; Read signed vertical offset.
08:CB8D   8  16   BPL $08:CB91
08:CB8F   8  16   DEC $03
08:CB91   8  16   CLC
08:CB92   8  16   ADC $08,X         ; Add it to integer Y.
08:CB94   8  16   STA $02
08:CB96   8  16   AND #$F0
08:CB98   8  16   STA $0A
08:CB9A   8  16   LDA $09,X
08:CB9C   8  16   ADC $03
08:CB9E   8  16   STA $03
08:CBA0   8  16   STA $0B
08:CBA2   8  16   LDA $00
08:CBA4   8  16   AND #$0F
08:CBA6   8  16   INC A
08:CBA7   8  16   STA $0C
08:CBA9   8  16   LDA $02
08:CBAB   8  16   AND #$0F
08:CBAD   8  16   INC A
08:CBAE   8  16   STA $0E
08:CBB0   8  16   REP #$20
08:CBB2  16  16   JSR $CC3C         ; Resolve the tile index.
08:CBB5  16  16   LDA $7E2800,X     ; Read the tile entry as a word.
08:CBB9  16  16   TAY
08:CBBA  16  16   LDA $09C2
08:CBBD  16  16   STA $10           ; Build the lookup pointer from $09C2 onward.
08:CBBF  16  16   LDA $09C4
08:CBC2  16  16   STA $12
08:CBC4  16  16   LDA [$10],Y       ; Read material through the long indirect pointer.
08:CBC6  16  16   AND #$00FF        ; Keep the low material byte for the zero test.
08:CBC9  16  16   PLP               ; Restore byte mode before returning to the caller.
```

### 08:CBCA

Finish restoring actor context.

```asm
; Source    M   X   Instruction       Interpretation
08:CBCA   8   8   PLX               ; Restore X at caller width.
08:CBCB   8   8   PLD               ; Restore the actor direct page.
08:CBCC   8   8   RTS
```

### 08:C673

Width preservation at the common sequence tick.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP               ; Save caller status, including M on the near patrol branch.
08:C674   8   8   PHB
08:C675   8   8   SEP #$30          ; Narrow both registers locally.
08:C677   8   8   DEC $13
08:C679   8   8   BNE $08:C6D8      ; A nonzero timer goes straight to the shared restore.
```

### 08:C6D8

Sequence tick restore.

```asm
; Source    M   X   Instruction       Interpretation
08:C6D8   8   8   PLB               ; Restore data bank.
08:C6D9   8   8   PLP               ; Restore incoming processor widths, including M16 when called after $03:C8BD.
```

### 08:C6DA

Sequence return.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Return encoding is identical for both accumulator widths.
```

### 00:D813

Wide lifetime gate used by both body and shot.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract integer camera left.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Reject X outside the half-open interval [-64,320) in camera coordinates.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract integer camera top.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Accept Y in [-64,288).
00:D831  16   8   SEP #$20          ; Restore M8 while preserving the carry result.
00:D833   8   8   RTL
```

### 00:D834

Independent effect $22 submission gate.

```asm
; Source    M   X   Instruction       Interpretation
00:D834   8   8   REP #$20
00:D836  16   8   SEC
00:D837  16   8   LDA $05
00:D839  16   8   SBC $1E5D
00:D83C  16   8   CLC
00:D83D  16   8   ADC #$0060
00:D840  16   8   CMP #$01C0
00:D843  16   8   BCS $00:D854      ; X must lie in [-96,352).
00:D845  16   8   SEC
00:D846  16   8   LDA $08
00:D848  16   8   SBC $1E60
00:D84B  16   8   CLC
00:D84C  16   8   ADC #$0050
00:D84F  16   8   CMP #$0180
00:D852  16   8   BCC $00:D87E      ; Y must lie in [-80,304) to enter the common submission path.
00:D854  16   8   SEP #$20
00:D856   8   8   STZ $0E           ; Clear the activity byte on rejection.
00:D858   8   8   RTL
```

### 00:D859

Body and projectile draw gate, separate from retention. These limits agree with X2ActorCulling.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; X must lie in [-32,288).
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Y must lie in [-16,240).
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; A rejection clears +$0E, which also gates the later contact helper.
00:D87D   8   8   RTL
```

### 00:D87E

Accepted draw window.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Store $81 in +$0E before the next dispatch clears bit seven.
00:D884   8   8   SEP #$30          ; Normalize register widths.
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Dispatch by the byte offset in +$12 or its fallback.
```

### 00:DB4B

Release a body slot and detach its optional event reference.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Widen X.
00:DB4F   8  16   LDX $0C           ; Fetch the record link.
00:DB51   8  16   BEQ $00:DB5C      ; No link skips the indirect clear.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Temporarily use bank $7E.
00:DB58   8  16   STZ $0000,X       ; Clear a byte at the linked address.
00:DB5B   8  16   PLB               ; Restore bank and fall through with X16.
```

### 00:DB5C

Shared release, shown for the direct effect call. Body release enters with X16 and keeps it.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear active flag and state together.
00:DB60  16   8   STZ $02           ; Clear both substates.
00:DB62  16   8   STZ $0E           ; Clear the two status bytes. Fractional position bytes survive this release.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 00:DB67

Projectile release used by $1C and the $2C producer.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear the active flag and outer state together.
00:DB6B  16   8   STZ $02           ; Clear phase bytes.
00:DB6D  16   8   STZ $0E           ; Clear the two status bytes.
00:DB6F  16   8   STZ $2C           ; Also clear +$2C and +$2D. This routine leaves +$04 and +$07 untouched.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 03:C9D8

Dispatch a stopped firing cycle by the byte in +$36.

```asm
; Source    M   X   Instruction       Interpretation
03:C9D8   8   8   LDX $36
03:C9DA   8   8   JMP ($C9DD,X)     ; Two bank-local words select windup and the repeated terminal test.
```

### 03:C9E1

Initialize one volley and immediately inspect the current sequence flag.

```asm
; Source    M   X   Instruction       Interpretation
03:C9E1   8   8   LDA #$02
03:C9E3   8   8   STA $36           ; State two keeps future ticks in the repeated test.
03:C9E5   8   8   LDA #$04
03:C9E7   8   8   STA $37           ; Four eligible decrements yield three attempts and a return to watch.
03:C9E9   8   8   LDA #$03
03:C9EB   8   8   JSL $08C690       ; Start windup sequence three.
03:C9EF   8   8   BIT $0F
03:C9F1   8   8   BMI $03:C9F6      ; Bit seven must be set to proceed.
03:C9F3   8   8   JMP $CA7C         ; Otherwise just update the sequence.
```

### 03:C9F6

The native owner cap uses exact equality.

```asm
; Source    M   X   Instruction       Interpretation
03:C9F6   8   8   LDA $3A
03:C9F8   8   8   CMP #$03
03:C9FA   8   8   BNE $03:C9FF      ; Any count other than three reaches the request decrement. TiranosMotion uses activeShots below three, which differs for an out-of-range count.
03:C9FC   8   8   JMP $CA7C         ; Exactly three stalls the sequence without consuming a request.
```

### 03:C9FF

Consume the request before trying allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:C9FF   8   8   DEC $37
03:CA01   8   8   BNE $03:CA0E      ; Nonzero after decrement permits a launch attempt.
03:CA03   8   8   LDA #$02
03:CA05   8   8   STA $03           ; Zero returns to watch.
03:CA07   8   8   LDA #$05
03:CA09   8   8   JSL $08C690       ; Restore stand.
03:CA0D   8   8   RTS               ; This exit bypasses the common sequence tick at $CA7C. TiranosMotion.Advance always runs its final timer update.
```

### 03:CA0E

Start recoil then request a projectile record.

```asm
; Source    M   X   Instruction       Interpretation
03:CA0E   8   8   LDA #$02
03:CA10   8   8   JSL $08C690       ; Select sequence two even if the allocation fails.
03:CA14   8   8   JSL $00DB1C       ; Return X16 with a slot address on success, Z clear on failure.
```

### 03:CA18

Primary shot initialization, linking only after successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:CA18   8  16   BNE $03:CA7A      ; Failure consumes the request but skips the live count increment, command, effect and terrain refresh.
03:CA1A   8  16   INC $0000,X       ; Activate the slot.
03:CA1D   8  16   LDA #$1C
03:CA1F   8  16   STA $000A,X       ; Projectile ID is $1C.
03:CA22   8  16   STZ $000B,X       ; Route its low nibble to zero.
03:CA25   8  16   LDA $11
03:CA27   8  16   STA $0011,X       ; Snapshot the owner's flag byte including facing.
03:CA2A   8  16   INC $3A           ; Count one additional live projectile.
03:CA2C   8  16   REP #$21          ; M16 and carry clear for the coordinate addition.
03:CA2E  16  16   LDA $05
03:CA30  16  16   STA $0005,X       ; Copy integer X, without writing +$04.
03:CA33  16  16   LDA $08
03:CA35  16  16   ADC #$0002        ; Add two to integer Y.
03:CA38  16  16   STA $0008,X       ; Copy Y plus two without writing +$07.
03:CA3B  16  16   TDC               ; Source pointer is the owner's direct-page address.
03:CA3C  16  16   STA $0037,X       ; Store the word at shot +$37.
03:CA3F  16  16   SEP #$20
03:CA41   8  16   LDA #$13
03:CA43   8  16   JSL $00851E       ; Queue command $13 once for the allocated shot. The managed Fire method creates only the primary projectile.
03:CA47   8  16   JSL $00DA97       ; Try a different pool for the optional effect.
```

### 03:CA4B

Independent $22 effect at the body center shifted 24 pixels along facing.

```asm
; Source    M   X   Instruction       Interpretation
03:CA4B   8  16   BNE $03:CA74      ; Failure leaves the primary shot intact and still leads to the terrain refresh.
03:CA4D   8  16   INC $0000,X       ; Activate a short record.
03:CA50   8  16   LDA #$22
03:CA52   8  16   STA $000A,X       ; Set ID $22.
03:CA55   8  16   STZ $000B,X       ; Zero the effect subtype.
03:CA58   8  16   STZ $0011,X       ; Clear effect flags. No owner link is installed.
03:CA5B   8  16   REP #$20
03:CA5D  16  16   LDA #$FFE8
03:CA60  16  16   BIT $10
03:CA62  16  16   BVC $03:CA67      ; Facing chooses -24 or +24.
03:CA64  16  16   LDA #$0018
03:CA67  16  16   CLC
03:CA68  16  16   ADC $05
03:CA6A  16  16   STA $0005,X       ; Store integer X with offset.
03:CA6D  16  16   LDA $08
03:CA6F  16  16   STA $0008,X       ; Store the unshifted body Y.
03:CA72  16  16   SEP #$20
03:CA74   8  16   SEP #$30          ; Normalize both widths on either secondary result.
```

### 03:CA76

Only a successful primary allocation reaches this terrain call.

```asm
; Source    M   X   Instruction       Interpretation
03:CA76   8   8   JSL $08CD5E       ; Refresh terrain for the body, whose direct page is still installed.
03:CA7A   8   8   SEP #$10          ; Primary failure joins directly here with X16, immediately reset to X8.
```

### 03:CA7C

Common salvo continuation.

```asm
; Source    M   X   Instruction       Interpretation
03:CA7C   8   8   JSL $08C673       ; Advances on a stalled cap or a failed attempt too.
03:CA80   8   8   RTS
```

### 00:DB1C

Physical shot capacity is shared among projectile IDs.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X       ; Scan the slot's first word for zero.
00:DB24  16  16   BEQ $00:DAFF      ; On success use the shared exit with Z set and X16.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance by $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Stop at $1518, eight slots total.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Exhaustion returns one. Tiranos.Fire instead checks a global engine threshold of MAX_ENTITIES minus eight.
00:DB35   8  16   RTL
```

### 00:DA97

Independent effect capacity.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X       ; Require a zero first word.
00:DA9F  16  16   BEQ $00:DAFF      ; The same allocator success convention applies.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by $20.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Stop before $1D18, forty slots total.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Failure returns one.
00:DAB0   8  16   RTL
```

### 03:E216

Projectile $1C masks the subtype without a bounds check.

```asm
; Source    M   X   Instruction       Interpretation
03:E216   8   8   LDA $0B
03:E218   8   8   AND #$0F          ; Keep only the low nibble as a raw byte offset.
03:E21A   8   8   TAX
03:E21B   8   8   JMP ($E21E,X)     ; The owner writes zero. Only one table word precedes code at $E220.
```

### 03:E220

Shot dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:E220   8   8   LDX $01
03:E222   8   8   JSR ($E226,X)     ; Use the even byte in +$01 to distinguish initialization and flight.
03:E225   8   8   RTL
```

### 03:E22A

Initialize a shot and immediately enter its first flight update.

```asm
; Source    M   X   Instruction       Interpretation
03:E22A   8   8   LDA #$02
03:E22C   8   8   STA $01           ; Select state two for later passes.
03:E22E   8   8   LDA $7F8276
03:E232   8   8   STA $18
03:E234   8   8   LDA $11
03:E236   8   8   AND #$F1
03:E238   8   8   ORA #$04
03:E23A   8   8   STA $11           ; Replace bits 1 through 3 but retain the inherited facing.
03:E23C   8   8   LDA #$06
03:E23E   8   8   STA $12           ; Submission index six.
03:E240   8   8   LDA #$76
03:E242   8   8   STA $10
03:E244   8   8   LDA #$02
03:E246   8   8   STA $26           ; Contact damage two.
03:E248   8   8   STA $27           ; Health two.
03:E24A   8   8   STZ $28
03:E24C   8   8   STZ $30
03:E24E   8   8   REP #$20
03:E250  16   8   LDA #$E122
03:E253  16   8   STA $20           ; Point to the local $E122 descriptor.
03:E255  16   8   LDA #$FD00
03:E258  16   8   BIT $10           ; M16 tests bit six of +$11 via the high byte of this word.
03:E25A  16   8   BVC $03:E25F
03:E25C  16   8   LDA #$0300
03:E25F  16   8   STA $1A           ; Horizontal speed is -3 or +3 in 8.8 units.
03:E261  16   8   STZ $1C           ; No vertical speed.
03:E263  16   8   SEP #$20
03:E265   8   8   LDA #$75
03:E267   8   8   STA $16
03:E269   8   8   LDA #$04
03:E26B   8   8   JSL $08C690       ; Choose sequence four.
03:E26F   8   8   LDA #$2A
03:E271   8   8   STA $39           ; Set the initial countdown to 42.
03:E273   8   8   LDA #$10
03:E275   8   8   STA $3A           ; Set the tail countdown to 16. No return separates setup from movement.
```

### 03:E277

Move, contact, camera test and common retirement path.

```asm
; Source    M   X   Instruction       Interpretation
03:E277   8   8   JSL $00D9AF       ; The first movement is on the first shot dispatch. There is no terrain call here.
03:E27B   8   8   JSL $08D752       ; Contact runs before culling and lifetime accounting.
03:E27F   8   8   BEQ $03:E283      ; Zero advances to the camera test.
03:E281   8   8   BPL $03:E289      ; Positive nonzero retires immediately. Negative continues to the camera test.
03:E283   8   8   JSL $00D813
03:E287   8   8   BCC $03:E2A3      ; Carry clear reaches the lifetime tick.
03:E289   8   8   REP #$10
03:E28B   8  16   LDX $37           ; Load the linked body address using wide X.
03:E28D   8  16   LDA $0000,X
03:E290   8  16   BEQ $03:E29C      ; Inactive owner bypasses the decrement.
03:E292   8  16   LDA $000A,X
03:E295   8  16   CMP #$3F
03:E297   8  16   BNE $03:E29C      ; A different actor ID also bypasses it.
03:E299   8  16   DEC $003A,X       ; No generation or lower-bound check. A reused active $3F slot at zero can wrap to $FF here.
03:E29C   8  16   SEP #$10          ; Restore byte indices.
03:E29E   8   8   JSL $00DB67       ; Release the shot itself regardless of the link checks.
03:E2A2   8   8   RTS
```

### 03:E2A3

Surviving projectile lifetime and alternating submission. The three launches in the Gator Capsule trace occupy $1318, $1358 and $1398. All three retire after 59 movements. Their final 16 surviving visits use the low bit of $09CC.

```asm
; Source    M   X   Instruction       Interpretation
03:E2A3   8   8   JSL $08C673       ; Advance the sequence before the lifetime test.
03:E2A7   8   8   LDA $39
03:E2A9   8   8   BPL $03:E2B1      ; A nonnegative pre-decrement counter includes zero on movement 43.
03:E2AB   8   8   STZ $39           ; From movement 44 onward reset the underflow to zero each tick.
03:E2AD   8   8   DEC $3A           ; Decrement the 16-step tail.
03:E2AF   8   8   BEQ $03:E289      ; Movement 59 retires the shot before submission.
03:E2B1   8   8   LDA $39
03:E2B3   8   8   BNE $03:E2BB      ; The first 42 movements always request the draw-window test.
03:E2B5   8   8   LDA $09CC         ; From movement 43 use the scheduler counter, distinct from the managed engine frame counter.
03:E2B8   8   8   LSR A
03:E2B9   8   8   BCC $03:E2BF      ; Even ticks bypass submission.
03:E2BB   8   8   JSL $00D859       ; Apply the narrower window.
03:E2BF   8   8   DEC $39           ; At zero this produces $FF for the next update.
03:E2C1   8   8   RTS
```

### 08:D752

The shared contact helper uses the player path only after activity and mode checks.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10          ; Set X16 for the actor address and the descriptor offsets.
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Zero HP diverts to another response.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; A zero activity byte prevents testing even if current coordinates overlap.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; Global guard suppresses the test.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; Another mode can redirect to a different record.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8        ; Load player record $09D8.
08:D76E   8  16   JSL $08D865       ; Combine the two descriptors.
08:D772   8  16   BCC $08:D795      ; No overlap reaches the zero return.
08:D774   8  16   JMP $D963         ; Otherwise enter the shared player-contact response.
```

### 08:D795

No-contact result.

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10          ; Restore byte indices.
08:D797   8   8   LDA #$00          ; Return zero.
08:D799   8   8   RTL
```

### 08:D865

The current actor must have a descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; Load +$20 as a word into Y.
08:D868   8  16   BNE $08:D86D      ; Nonzero continues to the other descriptor.
08:D86A   8  16   PLY
08:D86B   8  16   CLC               ; Zero reports separation.
08:D86C   8  16   RTL
```

### 08:D86D

The other actor must also have a descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; Read the other actor's word pointer.
08:D870   8  16   BNE $08:D875      ; Both present.
08:D872   8  16   PLY
08:D873   8  16   CLC               ; Otherwise report separation.
08:D874   8  16   RTL
```

### 08:D875

Which descriptor bytes participate in overlap. TiranosProjectile.GetHitbox uses an eight-by-eight managed box.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX
08:D878  16  16   LDA $0005,X       ; Capture other actor integer coordinates.
08:D87B  16  16   STA $0004
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05           ; Capture current actor integer coordinates.
08:D886  16  16   STA $000C
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X       ; Capture orientation from the other actor.
08:D893   8  16   STA $0008
08:D896   8  16   LDA $11           ; Capture current orientation.
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X       ; Y indexes the other descriptor.
08:D89E   8  16   LDX $20           ; X indexes the current descriptor, $E122 for this shot.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; Install page-zero scratch.
08:D8A5   8  16   LDA $0002,X       ; Actor overlap uses descriptor +2. The $06:E122 shot contributes one, while $06:D4F9 contributes twelve.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Add the other descriptor's X extent.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; The Y contribution at +3 is also one for the shot.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Add the other Y extent. The two fours at shot descriptor +7 and +8 are not the operands here.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
```

### 08:D8BB

Horizontal contact uses signed center offsets and an inclusive radius sum.

```asm
; Source    M   X   Instruction       Interpretation
08:D8BB   8  16   REP #$21          ; Enter word mode with clear carry.
08:D8BD  16  16   LDA $0000,Y       ; Sign-extend the other descriptor's X center byte.
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB
08:D8C8  16  16   ORA #$FF00
08:D8CB  16  16   BIT $07
08:D8CD  16  16   BVC $08:D8D3      ; Negate the offset for the other facing direction.
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A
08:D8D5  16  16   STZ $10
08:D8D7  16  16   LDA $0000,X       ; Read this actor's center offset, zero for the shot.
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08
08:D8E7  16  16   BVC $08:D8ED      ; Apply the current facing.
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
08:D8ED  16  16   ADC $0C           ; Add the actor's integer X.
08:D8EF  16  16   SEC
08:D8F0  16  16   SBC $04
08:D8F2  16  16   SEC
08:D8F3  16  16   SBC $0A           ; Subtract the other adjusted center.
08:D8F5  16  16   BPL $08:D8FD      ; Negate a negative difference before comparison.
08:D8F7  16  16   DEC $10
08:D8F9  16  16   EOR #$FFFF
08:D8FC  16  16   INC A
08:D8FD  16  16   STA $04
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Subtract absolute distance from the sum of radii. Equality leaves carry set.
08:D904  16  16   INC A             ; Increment the recorded penetration without changing carry.
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; Reject only if the distance exceeds the sum.
```

### 08:D913

The vertical overlap result returns in carry.

```asm
; Source    M   X   Instruction       Interpretation
08:D913  16  16   LDA $0001,Y       ; Read the other signed Y center offset.
08:D916  16  16   AND #$00FF
08:D919  16  16   BIT #$0080
08:D91C  16  16   BEQ $08:D921
08:D91E  16  16   ORA #$FF00
08:D921  16  16   STA $0A
08:D923  16  16   STZ $10
08:D925  16  16   LDA $0001,X       ; Read the actor offset, zero for $06:E122.
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
08:D934  16  16   ADC $0E           ; Add actor Y.
08:D936  16  16   SEC
08:D937  16  16   SBC $06
08:D939  16  16   SEC
08:D93A  16  16   SBC $0A           ; Subtract the other adjusted center.
08:D93C  16  16   BPL $08:D944      ; Negate negative separation.
08:D93E  16  16   DEC $10
08:D940  16  16   EOR #$FFFF
08:D943  16  16   INC A
08:D944  16  16   STA $06
08:D946  16  16   LDA $02
08:D948  16  16   SEC
08:D949  16  16   SBC $06           ; Compare the radius sum with absolute vertical separation. An exact boundary match succeeds.
08:D94B  16  16   INC A             ; The penetration calculation preserves carry.
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20          ; Return with M8 and X16, including the horizontal failure path.
08:D95A   8  16   PLD               ; Restore the actor direct page.
08:D95B   8  16   PLX
08:D95C   8  16   PLY
08:D95D   8  16   RTL               ; The player caller branches on carry at $08:D772.
```

### 2A:D122

Example of a positive write to the conditional Tiranos mode.

```asm
; Source    M   X   Instruction       Interpretation
2A:D122   8   8   LDA #$01          ; Load one on the byte path.
2A:D124   8   8   STA $1F72         ; This value enables the active countdown, subject to the caller-width caveat.
```

### 2A:DCB2

Example of a negative write to the conditional mode.

```asm
; Source    M   X   Instruction       Interpretation
2A:DCB2   8   8   LDA #$FF          ; Load $FF.
2A:DCB4   8   8   STA $1F72         ; A byte-mode active Tiranos seeing this value schedules death after its motion dispatch.
2A:DCB7   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X2-Tiranos.md`
- `XSharp.Enemies.X2/Enemies/Functional/Tiranos.cs`
- `XSharp.Enemies.X2/Enemies/Functional/TiranosMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/TiranosProjectile.cs`
- `XSharp.Tests/X2TiranosReviewTests.cs`
- `XSharp.Tests/X2TiranosMaterialTests.cs`
- `XSharp.Enemies.X2/X2ActorCulling.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `EnemyExtractor/RomImage.cs`
- `XSharpShared/Math/Fixed/Geometry/Box.cs`

## Open questions

- Event records and the $2C factory establish possible creation paths. Whether each event loads, which selector wins and whether a free slot exists require a trace. The $1F72 sign and the stage that activates it are separate from the initial $017A store.
- Ordinary forward passes are traced. Alternate passes, pauses, preemption by an earlier actor and same-frame reuse require checking actual scheduler and pool state. The same-ID owner reuse hazard is a code path, not an observed failure.
- The near-player branch through $03:C8F3 can restore a wide accumulator into $03:C864. Capture processor status and $1F73 before interpreting the negative branch on this path. The demonstrated $01 and $FF stores to $1F72 establish possible values, with no proof of simultaneous producer activity.
- Compare the full foot and wall solver on slopes and one-way surfaces. Test a player whose center is exactly its radius plus one pixel from the shot, then one pixel farther, on each axis. Shared terrain resolution, reaction handlers and the final drop result are not fully expanded.
